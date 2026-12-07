// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
// Checks of the people of the accounts when they are not at work: a home each, always exactly one place, no jumps, the walk home and the walk to the office.
using System;
using System.Collections.Generic;
using ClaudeTogether;

static class ResidentTests
{
    static readonly string[] Names = { "a", "b", "c", "d", "e", "f" };

    static Crowd Make(int seed, double hour, Dictionary<string, Presence> who, Dictionary<string, int> desks, Dictionary<string, string> saved)
    {
        Crowd c = new Crowd(FloorPlan.Build(), FloorPlan.BuildUpper(), seed);
        c.Now = new DateTime(2026, 12, 8, 0, 0, 0).AddHours(hour);
        c.AutoClock = true;
        c.OutingChance = 0.15;
        c.HomeLoad = delegate(string a) { string id; return saved.TryGetValue(a, out id) ? id : null; };
        c.HomeSave = delegate(string a, string id) { saved[a] = id; };
        c.MayCross = null;                    // everybody may cross (the tests of the long day below use the real lights)
        return c;
    }

    public static void Run(Action<bool, string> Check)
    {
        CityMap.Use(0);
        Dictionary<string, Presence> who = new Dictionary<string, Presence>();
        Dictionary<string, int> desks = new Dictionary<string, int>();
        for (int k = 0; k < Names.Length; k++) { who[Names[k]] = k % 2 == 0 ? Presence.Idle : Presence.Away; desks[Names[k]] = k; }

        // ---- homes ----
        Dictionary<string, string> saved = new Dictionary<string, string>();
        Crowd c = Make(5, 12, who, desks, saved);
        bool ok = true, same = true, flat = true;
        foreach (string n in Names)
        {
            HomeSpot h = c.HomeFor(n), again = c.HomeFor(n);
            if (h == null) { ok = false; continue; }
            if (again.Id != h.Id) same = false;
            if (h.Place.Building.Kind != 1 || h.Unit < 0 || h.Unit >= Apartments.All[h.Place.Variant].Units) flat = false;
        }
        Check(ok && same && flat && saved.Count == Names.Length, "residents: every account gets a flat in a block of flats of the city, the same every time, and it is saved (" + saved.Count + ")");
        Dictionary<string, string> broken = new Dictionary<string, string>(); broken["a"] = "99999,99999,3";
        Crowd cb = Make(5, 12, who, desks, broken);
        HomeSpot fixedHome = cb.HomeFor("a");
        Check(fixedHome != null && broken["a"] == fixedHome.Id && broken["a"] != "99999,99999,3", "residents: a saved home that is no longer there is replaced by a new one and saved");
        string before = saved["a"];
        Check(c.MoveHome("a") && saved["a"] != before, "residents: an account can be given another home");

        // ---- always exactly one place, no jumps, for a day and a half with the accounts opening and closing ----
        saved = new Dictionary<string, string>();
        Crowd d = Make(9, 16, who, desks, saved);
        Random rnd = new Random(77);
        Dictionary<string, Presence> now = new Dictionary<string, Presence>(who);
        double clock2 = 0;
        d.MayCross = delegate(int axis, double need) { return CityFlow.CrossAllowed(clock2, axis, need); };
        d.Update(0.05, now, desks, null);
        Dictionary<string, double[]> last = new Dictionary<string, double[]>();
        int lost = 0, twice = 0, jumps = 0, homeSeen = 0, placeSeen = 0, streetSeen = 0, officeSeen = 0, toggles = 0;
        for (int step = 0; step < 20 * 3600 * 32; step++)
        {
            if (step % (20 * 300) == 0 && rnd.NextDouble() < 0.7)                // an account opens or closes now and then
            {
                string who2 = Names[rnd.Next(Names.Length)];
                now[who2] = now[who2] == Presence.Away ? (rnd.Next(2) == 0 ? Presence.Idle : Presence.Busy) : Presence.Away;
                toggles++;
            }
            d.Update(0.05, now, desks, null);
            clock2 += 0.05;
            foreach (string n in Names)
            {
                int places = d.PlacesOf(n);
                if (places == 0) lost++;
                if (places > 1) twice++;
                Whereabouts w = d.WhereIs(n);
                if (w.Kind == WhereKind.Nowhere) lost++;
                if (w.Kind == WhereKind.Home) homeSeen++;
                if (w.Kind == WhereKind.Place) placeSeen++;
                if (w.Kind == WhereKind.Street) streetSeen++;
                if (w.Kind == WhereKind.Office) officeSeen++;
                double i, j;
                if (d.StreetPosition(n, out i, out j))
                {
                    double[] was;
                    if (last.TryGetValue(n, out was) && Math.Abs(i - was[0]) + Math.Abs(j - was[1]) > 0.25) jumps++;
                    last[n] = new[] { i, j };
                }
                else last.Remove(n);
            }
        }
        Check(lost == 0 && twice == 0, "residents: for a day and a half every account is in exactly one place at every moment (" + toggles + " openings and closings, lost " + lost + ", twice " + twice + ")");
        Check(jumps == 0, "residents: nobody jumps in the street while walking home, out, back or to the office (" + jumps + " jumps)");
        Check(homeSeen > 0 && placeSeen > 0 && streetSeen > 0 && officeSeen > 0, "residents: they are seen at home, in a building of the city, in the street and in the office (" + homeSeen + ", " + placeSeen + ", " + streetSeen + ", " + officeSeen + ")");

        // ---- an account closes: its person walks out of the office and home ----
        Dictionary<string, Presence> w1 = new Dictionary<string, Presence>(); w1["a"] = Presence.Idle;
        Dictionary<string, int> d1 = new Dictionary<string, int>(); d1["a"] = 0;
        Dictionary<string, string> s1 = new Dictionary<string, string>();
        Crowd e = Make(3, 17, w1, d1, s1);
        e.OutingChance = 0;
        e.Update(0.05, w1, d1, null);
        w1["a"] = Presence.Away;
        bool walked = false, athome = false;
        for (int k = 0; k < 20 * 900 && !athome; k++)
        {
            e.Update(0.05, w1, d1, null);
            Whereabouts w = e.WhereIs("a");
            if (w.Kind == WhereKind.Street) walked = true;
            if (w.Kind == WhereKind.Home) athome = true;
        }
        Check(walked && athome && e.Find("a") == null && e.ResidentCount == 1, "residents: a closed account's worker walks out of the office, through the street, and is at home");

        // ---- the account opens while its person sleeps: it walks to the office and sits down ----
        Crowd f = Make(4, 2.5, w1, d1, s1);
        f.OutingChance = 0;
        f.Update(0.05, w1, d1, null);
        bool asleepAtHome = f.WhereIs("a").Kind == WhereKind.Home;
        w1["a"] = Presence.Busy;
        int ticks = 0;
        bool onTheWay = false;
        while (ticks < 20 * 1800 && !(f.Find("a") != null && f.Find("a").Out == null && f.Find("a").At != null && f.Find("a").At.Desk == 0 && !f.Find("a").Walking)) { f.Update(0.05, w1, d1, null); ticks++; if (f.WhereIs("a").Kind == WhereKind.Street) onTheWay = true; }
        Check(asleepAtHome && onTheWay && ticks < 20 * 1500, "residents: when the account opens at night its person walks from home to the office and sits at its desk (" + ticks / 20 + " s)");

        // ---- the flat shows its person ----
        Crowd g = Make(6, 19, w1, d1, s1);
        w1["a"] = Presence.Away;
        g.Update(0.05, w1, d1, null);
        HomeSpot home = g.HomeFor("a");
        bool inFlat = false;
        for (int k = 0; k < 20 * 3000 && !inFlat; k++)
        {
            g.Update(0.05, w1, d1, null);
            if (g.WhereIs("a").Kind == WhereKind.Home) inFlat = g.GuestsAt(InteriorKind.Home, home.Key).Count == 1 && g.GuestsAt(InteriorKind.Home, home.Key + 1).Count == 0;
        }
        Check(inFlat, "residents: in the evening the person of a closed account is a visitor of its own flat, and of no other");

        // ---- during the night everybody is at home ----
        Dictionary<string, Presence> all = new Dictionary<string, Presence>(); Dictionary<string, int> dk = new Dictionary<string, int>();
        for (int k = 0; k < Names.Length; k++) { all[Names[k]] = Presence.Away; dk[Names[k]] = k; }
        Crowd night = Make(8, 22.0, all, dk, new Dictionary<string, string>());
        night.OutingChance = 0;
        int awake = 0;
        for (int k = 0; k < 20 * 3600 * 2; k++) night.Update(0.05, all, dk, null);       // up to 00:00
        for (int k = 0; k < 20 * 3600 * 3; k++)
        {
            night.Update(0.05, all, dk, null);
            if (k % 200 == 0) foreach (string n in Names) if (night.WhereIs(n).Kind != WhereKind.Home) awake++;
        }
        Check(awake == 0, "residents: between midnight and three in the morning everybody is at home (" + awake + " counts elsewhere)");
        Check(new Whereabouts { Kind = WhereKind.Home }.Text() != "" && new Whereabouts { Kind = WhereKind.Office, Level = 1 }.Text().Contains("2"), "residents: where somebody is can be said in words");
    }
}
