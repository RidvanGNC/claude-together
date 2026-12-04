// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
// Checks of the workers who go out into the city: a way over the pavements to every place, a whole outing there and back, the call of the work, and the visitor inside the room.
using System;
using System.Collections.Generic;
using System.Linq;
using ClaudeTogether;

static class OutingTests
{
    static readonly InteriorKind[] Goals = { InteriorKind.Market, InteriorKind.Library, InteriorKind.Mall, InteriorKind.Gym, InteriorKind.Bank, InteriorKind.Mosque };

    static int Tile(double v) { return (int)Math.Floor(v); }

    // what is wrong with a way, or nothing
    static string Walkable(List<double[]> way)
    {
        for (int k = 0; k + 2 < way.Count; k++)                      // the last point is the doorstep itself
        {
            int ai = Tile(way[k][0]), aj = Tile(way[k][1]), bi = Tile(way[k + 1][0]), bj = Tile(way[k + 1][1]);
            if (Math.Abs(ai - bi) + Math.Abs(aj - bj) > 1) return " a jump at " + ai + "," + aj;
            Ground g = City.GroundAt(bi, bj);
            if (g == Ground.Water || g == Ground.Sea || g == Ground.Rock || g == Ground.Pit) return " " + g + " at " + bi + "," + bj;
            bool alongJ = ai == bi;
            if (CityRoute.Street(bi, bj) && !CityRoute.Crossing(bi, bj, alongJ)) return " in the road at " + bi + "," + bj;
            if (Campus.Inside(ai + 0.5, aj + 0.5) != Campus.Inside(bi + 0.5, bj + 0.5) && !(alongJ && bi + 0.5 < Campus.PedTo && bi + 0.5 > Campus.PedFrom)) return " over the campus fence at " + bi + "," + bj;
        }
        return "";
    }

    public static void Run(Action<bool, string> Check)
    {
        foreach (int seed in new[] { 0, 7, 1234 })
        {
            CityMap.Use(seed);
            string bad = ""; int longest = 0;
            foreach (InteriorKind kind in Goals)
            {
                List<CityPlace> places = CityPlaces.Of(kind);
                if (places.Count == 0) { if (kind != InteriorKind.Market) bad += " no " + kind; continue; }      // the shops lie where the seed puts them; a map may have none
                for (int k = 0; k < Math.Min(3, places.Count); k++)
                {
                    List<double[]> there = CityRoute.Find(CityPlaces.OfficeI, CityPlaces.OfficeJ, places[k].DoorI, places[k].DoorJ);
                    List<double[]> back = there == null ? null : CityRoute.Find(places[k].DoorI, places[k].DoorJ, CityPlaces.OfficeI, CityPlaces.OfficeJ + 0.9);
                    if (there == null || back == null) { bad += " no way to " + kind + k; continue; }
                    string w = Walkable(there) + Walkable(back);
                    if (w != "") bad += " " + kind + k + w;
                    longest = Math.Max(longest, there.Count);
                }
            }
            Check(bad == "" && longest < 220, "outing: on map " + seed + " there is a way over the pavements and crossings from the office to every kind of place and back (the longest " + longest + " tiles)" + bad);
        }
        CityMap.Use(0);

        Layout office = FloorPlan.Build(), up = FloorPlan.BuildUpper();
        Dictionary<string, Presence> who = new Dictionary<string, Presence>();
        who["a"] = Presence.Idle; who["b"] = Presence.Busy;
        Dictionary<string, int> desks = new Dictionary<string, int>();
        desks["a"] = 0; desks["b"] = 1;

        // ---- there and back ----
        Crowd c = new Crowd(office, up, 11);
        c.Now = new DateTime(2026, 11, 24, 11, 0, 0);
        c.OutingChance = 0;
        c.Update(0.05, who, desks, null);
        bool sent = c.SendOut("a", InteriorKind.Market);
        Npc a = c.Find("a");
        bool left = false, inside = false, home = false, jumped = false, onRoadAtGreen = false;
        double clock = 0, lastI = 0, lastJ = 0; bool had = false;
        c.MayCross = delegate(int axis, double need) { return CityFlow.CrossAllowed(clock, axis, need); };
        bool wasStreet = false; int crossings = 0;
        for (int i = 0; i < 20 * 900 && !home; i++)
        {
            c.Update(0.05, who, desks, null);
            clock += 0.05;
            Outing o = a.Out;
            if (o != null && (o.Phase == Outing.Going || o.Phase == Outing.Returning))
            {
                left = true;
                if (!a.Outside || !c.IsHidden(a)) jumped = true;
                if (had && Math.Abs(o.Walk.I - lastI) + Math.Abs(o.Walk.J - lastJ) > 0.2) jumped = true;
                bool street = CityRoute.Street(Tile(o.Walk.I), Tile(o.Walk.J));
                if (street && !wasStreet)
                {
                    crossings++;
                    bool alongJ = Math.Abs(o.Walk.Dj) > Math.Abs(o.Walk.Di);
                    if (CityFlow.Light(clock, alongJ ? 0 : 1) != 2) onRoadAtGreen = true;
                }
                wasStreet = street; lastI = o.Walk.I; lastJ = o.Walk.J; had = true;
            }
            else had = false;
            if (o != null && o.Phase == Outing.There) { inside = true; if (c.GuestsAt(InteriorKind.Market, o.Place.Variant).Count != 1) jumped = true; }
            if (inside && o == null && !a.Outside) home = true;
        }
        Check(sent && left && inside && home && !jumped, "outing: a free worker leaves by the front door, walks to the market without a jump, is a while inside and comes back");
        Check(crossings >= 1 && !onRoadAtGreen, "outing: it steps onto a street only while the cars of that street are held (" + crossings + " crossings)");
        Check(a.X < 4 && a.Y < 2 && a.Level == 0, "outing: it comes back in by the front door");

        // ---- the work calls ----
        Crowd d = new Crowd(office, up, 12);
        d.Now = new DateTime(2026, 11, 24, 11, 0, 0);
        d.OutingChance = 0;
        d.Update(0.05, who, desks, null);
        d.SendOut("a", InteriorKind.Library);
        Npc n = d.Find("a");
        for (int i = 0; i < 20 * 600 && !(n.Out != null && n.Out.Phase == Outing.There); i++) d.Update(0.05, who, desks, null);
        bool was = n.Out != null && n.Out.Phase == Outing.There;
        who["a"] = Presence.Busy;
        int ticks = 0;
        while (ticks < 20 * 300 && !(n.Out == null && !n.Walking && n.At != null && n.At.Desk == 0)) { d.Update(0.05, who, desks, null); ticks++; }
        Check(was && ticks < 20 * 120, "outing: when the account gets busy the worker runs back and sits down at its desk (" + ticks / 20 + " s)");
        who["a"] = Presence.Idle;

        // ---- the account closes while its worker is out ----
        Crowd e = new Crowd(office, up, 13);
        e.Now = new DateTime(2026, 11, 24, 11, 0, 0);
        e.OutingChance = 0;
        e.Update(0.05, who, desks, null);
        e.SendOut("a", InteriorKind.Bank);
        for (int i = 0; i < 20 * 600 && !(e.Find("a").Outside); i++) e.Update(0.05, who, desks, null);
        who["a"] = Presence.Away;
        for (int i = 0; i < 20 * 20; i++) e.Update(0.05, who, desks, null);
        Check(e.Find("a") == null && e.OutCount == 0, "outing: when the account closes while its worker is out, the worker does not come back");
        who["a"] = Presence.Idle;

        // ---- by itself, over a day ----
        Dictionary<string, Presence> free = new Dictionary<string, Presence>();
        Dictionary<string, int> six = new Dictionary<string, int>();
        for (int i = 0; i < 6; i++) { free["w" + i] = Presence.Idle; six["w" + i] = i; }
        Crowd f = new Crowd(office, up, 14);
        f.Now = new DateTime(2026, 11, 24, 13, 30, 0);
        f.AutoClock = true;
        int most = 0; HashSet<InteriorKind> seen = new HashSet<InteriorKind>();
        for (int i = 0; i < 20 * 3600; i++)
        {
            f.Update(0.05, free, six, null);
            most = Math.Max(most, f.OutCount);
            foreach (Npc x in f.Npcs) if (x.Out != null && x.Out.Phase == Outing.There) seen.Add(x.Out.Place.Kind);
        }
        Check(f.OutingsMade >= 3 && f.OutingsMade <= 30 && most <= f.MaxOutings && seen.Count >= 2, "outing: in an hour a few of six free workers go out by themselves, never more than two at once (" + f.OutingsMade + " outings, " + seen.Count + " kinds of place)");
        Crowd night = new Crowd(office, up, 15);
        night.Now = new DateTime(2026, 11, 24, 23, 0, 0);
        for (int i = 0; i < 20 * 1200; i++) night.Update(0.05, free, six, null);
        Check(night.OutingsMade == 0, "outing: late at night everybody stays in");
        Crowd none = new Crowd(office, 16);
        none.Now = new DateTime(2026, 11, 24, 13, 0, 0);
        for (int i = 0; i < 20 * 1200; i++) none.Update(0.05, free, six, null);
        Check(none.OutingsMade == 0, "outing: an office without the floor above keeps everybody in, as before");

        // ---- the visitor inside ----
        string trouble = "";
        MallBuilding mall = new MallBuilding(3);
        InteriorLife[] rooms = { new MarketLife(5, 9), new LibraryLife(9), new BankLife(9), new GymLife(9), new MosqueLife(9), mall.Floors[0] };
        foreach (InteriorLife room in rooms)
        {
            room.WarmUp(60, 14);
            RoomGuest g = new RoomGuest(); g.Name = "a"; g.Style = Crowd.StyleOf("a");
            List<RoomGuest> here = new List<RoomGuest>(); here.Add(g);
            HashSet<RoomSpot> places = new HashSet<RoomSpot>();
            bool lost = false;
            for (int i = 0; i < 3000; i++)
            {
                g.Since = i / 10.0;
                room.SyncGuests(here);
                room.Step(0.1, 14);
                RoomPerson p = room.GuestNamed("a");
                if (p == null) { lost = true; continue; }
                if (p.Arrived) places.Add(p.Spot);
            }
            int guests = room.People.Count(x => x.Guest != null);
            for (int i = 0; i < 900; i++) { room.SyncGuests(new List<RoomGuest>()); room.Step(0.1, 14); }
            if (lost || guests != 1 || places.Count < 2 || room.People.Any(x => x.Guest != null)) trouble += " " + room.Room.Kind + " (lost " + lost + ", " + guests + " there, " + places.Count + " places, " + room.People.Count(x => x.Guest != null) + " left)";
            g.Since = 100; room.SyncGuests(here);
            RoomPerson back = room.GuestNamed("a");
            if (back == null || !back.Arrived) trouble += " " + room.Room.Kind + " not at a place when looked in later";
        }
        Check(trouble == "", "outing: a visitor from the office is in the room while it is out there, goes from place to place and leaves when it goes" + trouble);

        // ---- at a prayer in the mosque of the city ----
        MosqueLife m = new MosqueLife(4);
        m.Times = new[] { 5.5, 13.0, 15.5, 18.0, 19.5 };
        RoomGuest man = new RoomGuest(); man.Name = "a"; man.Style = 5;
        List<RoomGuest> at = new List<RoomGuest>(); at.Add(man);
        double hour = 13.0 - 300.0 / 3600;
        bool inRow = false, bowed = false;
        for (int i = 0; i < 6000; i++)
        {
            man.Since = i / 10.0;
            m.SyncGuests(at); m.Step(0.1, hour); hour += 0.1 / 3600;
            RoomPerson p = m.GuestNamed("a");
            if (p != null && m.Together && p.Arrived && p.Spot.Group == "row") { inRow = true; if (p.Posture == (int)Posture.Prostrate) bowed = true; }
        }
        Check(inRow && bowed, "outing: at a prayer time the visitor takes a place in the rows and prays with everybody");

        // ---- a woman from the office prays in the gallery ----
        MosqueLife house = new MosqueLife(4);
        house.Times = new[] { 5.5, 13.0, 15.5, 18.0, 19.5 };
        RoomGuest woman = new RoomGuest(); woman.Name = "b"; woman.Style = 9; woman.Woman = true;
        List<RoomGuest> hers = new List<RoomGuest>(); hers.Add(woman);
        hour = 13.0 - 300.0 / 3600;
        bool above = false, prayed = false, downstairs = false;
        for (int i = 0; i < 6000; i++)
        {
            woman.Since = i / 10.0;
            house.SyncGuests(hers); house.Step(0.1, hour); hour += 0.1 / 3600;
            RoomPerson p = house.GuestNamed("b");
            if (p == null) continue;
            if (p.Spot != null && p.Spot.Group == "row") downstairs = true;
            if (p.Arrived && p.Lift > 0) { above = true; if (p.Posture == (int)Posture.Prostrate) prayed = true; }
        }
        for (int i = 0; i < 1800; i++) { house.SyncGuests(new List<RoomGuest>()); house.Step(0.1, hour); hour += 0.1 / 3600; }
        Check(above && prayed && !downstairs && house.GuestNamed("b") == null, "outing: a woman from the office climbs to the gallery, prays there with the imam, comes down and leaves (up " + above + ", prayed " + prayed + ", " + (house.GuestNamed("b") == null ? "gone" : "still there") + ")");
    }
}
