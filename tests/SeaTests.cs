// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// The sea front (docs/rework/10, phase 17): the map with its quay, pier and lighthouse; the ferry that comes, makes fast, takes people off and on and leaves, never over the pier or
// the quay; the passengers on the pier and the gangway; the timetable; the hall inside and a morning, a midnight and a night of life in it.
static class SeaTests
{
    static string Cap(string s) { return s.Length > 170 ? s.Substring(0, 170) + " ..." : s; }
    static string N(double v) { return v.ToString("0.0"); }

    public static void Run(Action<bool, string> Check0)
    {
        Action<bool, string> Check = delegate(bool ok, string text) { Check0(ok, Cap(text)); };
        Map(Check);
        Boat(Check);
        People(Check, 8 * 3600);
        People(Check, 18 * 3600);
        Board(Check);
        Plan(Check);
        Day(Check, 8.0, "morning");
        Day(Check, 23.0, "late");
        Night(Check);
    }

    static void Map(Action<bool, string> Check)
    {
        SeaSheet sheet = (SeaSheet)AnnexSheets.Get("sea");
        int houses = 0, lights = 0, bollards = 0, stalls = 0, tables = 0, cats = 0; bool enter = true; string wrong = "", stand = "";
        IList<AnnexThing> all = sheet.Things;
        for (int a = 0; a < all.Count; a++)
        {
            AnnexThing p = all[a];
            if (p.Kind == AnnexKind.FerryHouse) { houses++; if (p.Enter != "pier:0") enter = false; }
            if (p.Kind == AnnexKind.Lighthouse) lights++;
            if (p.Kind == AnnexKind.Bollard) bollards++;
            if (p.Kind == AnnexKind.Stall) stalls++;
            if (p.Kind == AnnexKind.TableSet) tables++;
            if (p.Kind == AnnexKind.Cat) cats++;
            AnnexGround g = sheet.GroundAt((int)p.CentreI, (int)p.CentreJ);
            bool water = g == AnnexGround.Water;
            if ((g == AnnexGround.Road || water != (p.Kind == AnnexKind.Lighthouse)) && wrong == "") wrong = " " + p.Kind + "@" + N(p.I0) + "," + N(p.J0) + " on " + g;
            for (int b = a + 1; b < all.Count; b++)
            {
                AnnexThing q = all[b];
                if (p.Solid && q.Solid && p.I0 < q.I1 - 1e-6 && q.I0 < p.I1 - 1e-6 && p.J0 < q.J1 - 1e-6 && q.J0 < p.J1 - 1e-6 && wrong == "") wrong = " " + p.Kind + "@" + N(p.I0) + "," + N(p.J0) + " in " + q.Kind;
            }
        }
        Check(houses == 1 && enter && lights == 1 && bollards >= 3 && stalls == 2 && tables == 4 && cats == 2, "sea: a ferry house that leads in, bollards, a simit and a fish stall, tea tables, cats and a lighthouse");
        Check(wrong == "", "sea: everything stands on land or on the pier (the lighthouse in the water), nothing in anything else or on the road" + wrong);
        Check(!sheet.OnRoad(24.5, SeaSheet.Quay + 3) && sheet.OnRoad(24.5, 10) && sheet.GroundAt(-3, 60) == AnnexGround.Water && sheet.GroundAt(50, 80) == AnnexGround.Water, "sea: the road ends at the quay and beyond it there is only water");
        foreach (AnnexWalker w in sheet.Walkers)
            for (double t = 0; t < 300 && stand == ""; t += 0.5)
            {
                AnnexMover m = w.At(t);
                if (!sheet.CanStand(m.I, m.J)) stand = " " + N(m.I) + "," + N(m.J);
            }
        for (int k = 0; k < SeaShow.Anglers && stand == ""; k++)
        {
            double i, j, bite;
            SeaShow.Angler(k, 100, out i, out j, out bite);
            if (!sheet.CanStand(i, j)) stand = " angler " + N(i) + "," + N(j);
        }
        Check(stand == "", "sea: walkers and anglers keep to places one may stand" + stand);
        bool places = true;
        for (int k = 0; k < sheet.PlaceCount; k++) if (sheet.PlaceName(k) == "Ferry pier") places = false;        // the bubble over the house says that already
        Check(places && sheet.PlaceCount >= 2, "sea: signs over its places, none that repeats the bubble of the house");
    }

    static void Boat(Action<bool, string> Check)
    {
        string over = "", jump = "", order = "", two = "", meet = "";
        Ferry last = new Ferry(); long lastN = -1;
        int visits = 0, atPier = 0;
        const double dt = 0.1;
        for (double t = 7 * 3600; t < 7 * 3600 + 4 * FerryShow.Period; t += dt)
        {
            long n = FerryShow.Current(t);
            Ferry f = FerryShow.At(n, t);
            if (FerryShow.At(n - 1, t).Visible && f.Visible && two == "") two = " at " + N(t);
            if (n != lastN) { lastN = n; visits++; last = new Ferry(); }
            if (!f.Visible) { last = f; continue; }
            double i1 = f.I + FerryShow.Beam / 2, j0 = f.J - FerryShow.Long / 2;
            if ((i1 > SeaSheet.DeckI0 - 0.2 || j0 < SeaSheet.Quay + 1) && over == "") over = " " + N(f.I) + "," + N(f.J);
            if (last.Visible && Math.Abs(f.J - last.J) > f.Speed * dt + 0.6 && jump == "") jump = " " + N(last.J) + " to " + N(f.J);
            if (!last.Visible && f.J - FerryShow.Long / 2 < AnnexSheets.Get("sea").Size + 4 && jump == "") jump = " appears at " + N(f.J);
            if (f.Gangway > 0 && (!f.Moored || f.Ropes < 0.999 || Math.Abs(f.J - FerryShow.StopJ) > 1e-6) && order == "") order = " gangway " + N(f.Gangway) + " ropes " + N(f.Ropes) + " at " + N(t);
            if (f.Moored) atPier++;
            for (int k = 0; k < SeaShow.Boats; k++)
            {
                double bi, bj, bob;
                SeaShow.Boat(k, t, out bi, out bj, out bob);
                if (bi - 1.2 < f.I + FerryShow.Beam / 2 && bi + 1.2 > f.I - FerryShow.Beam / 2 && bj - 0.6 < f.J + FerryShow.Long / 2 && bj + 0.6 > f.J - FerryShow.Long / 2 && meet == "") meet = " boat " + k;
            }
            last = f;
        }
        Check(visits >= 4 && atPier > 4 * 50 / dt, "sea: a ferry calls every " + FerryShow.Period + " seconds and lies a while at the pier");
        Check(over == "", "sea: the ferry never lies over the pier or the quay" + over);
        Check(jump == "", "sea: it comes from beyond the map and moves without jumps" + jump);
        Check(order == "", "sea: the ropes are made fast before the gangway is laid, and it lies only at the berth" + order);
        Check(two == "", "sea: never two ferries at once" + two);
        Check(meet == "", "sea: it keeps clear of the little boats" + meet);
        bool night = !FerryShow.At(FerryShow.Current(3 * 3600), 3 * 3600 + 45).Visible && !FerryShow.At(FerryShow.Current(23.8 * 3600), 23.8 * 3600).Visible;
        Check(night, "sea: no boats in the middle of the night");
    }

    static void People(Action<bool, string> Check, double start)
    {
        SeaSheet sheet = (SeaSheet)AnnexSheets.Get("sea");
        string water = "", jump = "", through = "";
        long n = FerryShow.Current(start) + 1;
        int[] seen = new int[2];
        for (int which = 0; which < 2; which++)
            for (int k = 0; k < (which == 1 ? SeaShow.On : SeaShow.Off); k++)
            {
                bool was = false; double li = 0, lj = 0;
                for (double t = n * FerryShow.Period; t < (n + 1) * FerryShow.Period; t += 0.1)
                {
                    double i, j, di, dj, walked, lift;
                    if (!SeaShow.Passenger(n, k, which == 1, t, out i, out j, out di, out dj, out walked, out lift)) { was = false; continue; }
                    if (!was) seen[which]++;
                    if (was && Math.Abs(i - li) + Math.Abs(j - lj) > 0.3 && jump == "") jump = " " + N(li) + "," + N(lj) + " to " + N(i) + "," + N(j);
                    was = true; li = i; lj = j;
                    Ferry f = FerryShow.At(n, t);
                    bool onPier = i >= SeaSheet.DeckI0 && i < SeaSheet.DeckI1 && j >= SeaSheet.Quay && j < SeaSheet.DeckJ1;
                    bool onLand = j < SeaSheet.Quay;
                    // over the water only on the gangway, and only while it is laid
                    if (!onPier && !onLand && (f.Gangway < 0.999 || Math.Abs(j - FerryShow.StopJ) > 0.55 || i < FerryShow.BerthI + FerryShow.Beam / 2 - 0.3) && water == "") water = " " + N(i) + "," + N(j) + " at " + N(t % FerryShow.Period);
                    foreach (AnnexThing a in sheet.Things)
                        if (a.Solid && a.Kind != AnnexKind.FerryHouse && i > a.I0 && i < a.I1 && j > a.J0 && j < a.J1 && through == "") through = " " + a.Kind + "@" + N(a.I0) + "," + N(a.J0);
                }
            }
        string name = "sea: passengers at " + (start / 3600) + " o'clock: ";
        Check(seen[0] == SeaShow.Off && seen[1] == SeaShow.On, name + "all get off and all get on (" + seen[0] + ", " + seen[1] + ")");
        Check(water == "", name + "nobody walks on the water" + water);
        Check(jump == "", name + "nobody jumps" + jump);
        Check(through == "", name + "nobody walks through a thing" + through);
    }

    static void Board(Action<bool, string> Check)
    {
        bool good = true; string bad = "";
        for (double t = 6 * 3600; t < 24 * 3600 && good; t += 417)
        {
            List<FerryRow> rows = FerryShow.Board(t, 3);
            if (rows.Count != 3) { good = false; bad = " " + rows.Count + " rows at " + N(t / 3600); break; }
            double previous = t;
            foreach (FerryRow r in rows)
            {
                if (r.Leaves < previous || r.Line != FerryShow.LineOf(r.Number) || !FerryShow.Runs(r.Number)) { good = false; bad = " at " + N(t / 3600); }
                previous = r.Leaves;
            }
        }
        Check(good && FerryShow.Places.Length == FerryShow.Lines && FerryShow.Clock(45296) == "12:34", "sea: the board lists the next three sailings, soonest first, also late at night" + bad);
    }

    static void Plan(Action<bool, string> Check)
    {
        Interior r = PierInterior.Make();
        string noWay = "", overlap = "", missing = "";
        if (!r.Walkable(r.InI, r.InJ)) noWay += " door";
        if (!r.Walkable(PierInterior.BoardI, 0.8) || r.Path(r.InI, r.InJ, PierInterior.BoardI, 0.8) == null) noWay += " gangway";
        foreach (RoomSpot s in r.Spots) if (!r.Walkable(s.FromI, s.FromJ) || r.Path(r.InI, r.InJ, s.FromI, s.FromJ) == null) noWay += " " + s.Group + s.Index;
        for (int a = 0; a < r.Things.Count; a++)
        {
            RoomThing p = r.Things[a];
            if (p.I0 < -1e-6 || p.J0 < -1e-6 || p.I1 > r.W + 1e-6 || p.J1 > r.D + 1e-6) overlap += " outside " + p.Kind;
            for (int b = a + 1; b < r.Things.Count; b++)
            {
                RoomThing q = r.Things[b];
                if (p.Solid && q.Solid && p.I0 < q.I1 - 1e-6 && q.I0 < p.I1 - 1e-6 && p.J0 < q.J1 - 1e-6 && q.J0 < p.J1 - 1e-6) overlap += " " + p.Kind + "@" + N(p.I0) + "," + N(p.J0) + "/" + q.Kind;
            }
            if (AssetInteriors.IsStructure(InteriorKind.Pier, p.Kind)) continue;
            if (!AssetInteriors.Pieces.Exists(delegate(InteriorPiece x) { return x.Room == InteriorKind.Pier && x.Kind == p.Kind; }) && missing.IndexOf(" " + p.Kind) < 0) missing += " " + p.Kind;
        }
        Check(noWay == "", "sea: one can walk to every place of the pier hall and to the gangway" + noWay);
        Check(overlap == "", "sea: nothing in the hall stands in anything else or outside" + overlap);
        Check(missing == "", "sea: every furnishing of the hall is in the catalogue" + missing);
        Check(r.SpotsOf("window").Count >= 2 && r.SpotsOf("bench").Count >= 20 && r.SpotsOf("teaseat").Count >= 8 && r.SpotsOf("simit").Count >= 1 && r.SpotsOf("wc").Count == 1,
            "sea: token windows, benches, tea seats, a simit cart and toilets");
    }

    static void Day(Action<bool, string> Check, double from, string when)
    {
        PierLife life = new PierLife(31);
        string walk = "", jump = "", stuck = "";
        int most = 0;
        Dictionary<RoomPerson, double[]> last = new Dictionary<RoomPerson, double[]>();
        Dictionary<RoomPerson, double> since = new Dictionary<RoomPerson, double>();
        const int steps = 36000;                 // an hour in tenths of a second
        for (int k = 0; k < steps; k++)
        {
            double hour = (from + k * 0.1 / 3600.0) % 24;
            life.Step(0.1, hour);
            most = Math.Max(most, life.Travellers);
            foreach (RoomPerson p in life.People)
            {
                double[] at;
                if (last.TryGetValue(p, out at) && at[2] == k - 1 && jump == "" && Math.Abs(at[0] - p.I) + Math.Abs(at[1] - p.J) > 1.0) jump = " " + p.State + " " + N(at[0]) + "," + N(at[1]) + " to " + N(p.I) + "," + N(p.J);
                last[p] = new[] { p.I, p.J, (double)k };
                if (p.Walking && walk == "" && p.Way.Count > 1 && !life.Room.Walkable(p.I, p.J)) walk = " " + p.State + " at " + N(p.I) + "," + N(p.J);
                if (p.Role != PierLife.Traveller) continue;
                if (!since.ContainsKey(p)) since[p] = k * 0.1;
                else if (k * 0.1 - since[p] > 600 && stuck == "") stuck = " " + p.State + " at " + N(p.I) + "," + N(p.J);
            }
        }
        string name = "sea: the hall " + (when == "late" ? "late at night: " : "in the morning: ");
        Check(walk == "", name + "nobody walks through a thing" + walk);
        Check(jump == "", name + "nobody jumps" + jump);
        Check(stuck == "", name + "nobody stays for ever" + stuck);
        if (when != "morning") return;
        Check(life.Tokens >= 150 && life.Boarded >= 150 && life.Landed >= 150, name + "tokens are bought, people go aboard and others come off the boat (" + life.Tokens + ", " + life.Boarded + ", " + life.Landed + ")");
        Check(life.Teas >= 20 && life.Simits >= 5 && life.Looked >= 10, name + "tea, simit and a look at the sea (" + life.Teas + ", " + life.Simits + ", " + life.Looked + ")");
        Check(most >= 12 && most <= 40, name + "busy but not crowded without end (most " + most + ")");
    }

    static void Night(Action<bool, string> Check)
    {
        PierLife life = new PierLife(32);
        for (int k = 0; k < 6000; k++) life.Step(0.1, 18.0 + k * 0.1 / 3600.0);
        for (int k = 0; k < 9000; k++) life.Step(0.1, 2.0 + k * 0.1 / 3600.0);
        int staff = 0;
        foreach (RoomPerson p in life.People) if (p.Role != PierLife.Traveller) staff++;
        Check(life.Travellers == 0 && staff >= 4, "sea: at night nobody waits for a boat and the staff stay (" + life.Travellers + ", " + staff + ")");
    }
}
