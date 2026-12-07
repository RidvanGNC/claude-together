// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// The blocks of flats: plans that are sound, a window outside for every window inside, flats one can walk through, residents with a day, the entrance of a block.
static class HomeTests
{
    static string Cap(string s) { return s.Length > 160 ? s.Substring(0, 160) + " ..." : s; }

    public static void Run(Action<bool, string> Check0)
    {
        Action<bool, string> Check = delegate(bool ok, string text) { Check0(ok, Cap(text)); };
        Plans(Check);
        Flats(Check);
        Days(Check);
        Entrances(Check);
    }

    static void Plans(Action<bool, string> Check)
    {
        string bad = "";
        foreach (ApartmentDesign d in Apartments.All) { string v = d.Plan.Validate(); if (v != "") bad += " " + d.Name + ": " + v; }
        Check(bad == "" && Apartments.All.Length == 4, "homes: the four designs of blocks of flats have sound plans" + bad);
        bool lots = true;
        foreach (ApartmentDesign d in Apartments.All) if (d.Plan.Floors < 4 || d.Plan.Windows.Count < d.Plan.Floors * 8 || d.Plan.Doors.Count < d.Plan.Floors * 10) lots = false;
        Check(lots, "homes: each block has its floors of flats with windows and doors");
        LivingSheet sheet = (LivingSheet)AnnexSheets.Get("living");
        int blocks = 0, enter = 0;
        bool apart = true;
        foreach (AnnexThing t in sheet.Things)
            if (t.Kind == AnnexKind.Apartment)
            {
                blocks++; if (t.Enter != null) enter++;
                ApartmentDesign d = Apartments.Get(t.Seed);
                if (Math.Abs(t.I1 - t.I0 - d.Plan.Width) > 1e-6 || Math.Abs(t.J1 - t.J0 - d.Plan.Depth) > 1e-6) apart = false;
                foreach (AnnexThing o in sheet.Things)
                    if (o != t && o.Kind == AnnexKind.Apartment && t.I0 < o.I1 + 2 && o.I0 < t.I1 + 2 && t.J0 < o.J1 + 2 && o.J0 < t.J1 + 2) apart = false;
                if (sheet.OnRoad((t.I0 + t.I1) / 2, (t.J0 + t.J1) / 2) || sheet.OnRoad(t.I0, t.J0) || sheet.OnRoad(t.I1, t.J1)) apart = false;
            }
        Check(blocks == 4 && enter == 4 && apart, "homes: the blocks stand on the map with the size of their plan, apart from each other and off the roads, each with a way in");
    }

    static int FarWindows(Interior r) { int n = 0; foreach (WallThing w in r.Walls) if (w.Kind == HomeThing.Window) n++; return n; }

    static void Flats(Action<bool, string> Check)
    {
        string noWay = "", overlap = "", windows = "", door = "";
        int flats = 0;
        foreach (ApartmentDesign d in Apartments.All)
            for (int unit = 0; unit < d.Units; unit++)
            {
                flats++;
                int key = Apartments.Key(d.Id, unit);
                Interior r = HomeInterior.Flat(key);
                if (!r.SideDoor) door += " " + key;
                else if (!r.Walkable(r.InI, r.InJ)) door += " blocked " + key;
                foreach (RoomSpot s in r.Spots)
                    if (!r.Walkable(s.FromI, s.FromJ) || r.Path(r.InI, r.InJ, s.FromI, s.FromJ) == null) noWay += " " + key + ":" + s.Group + s.Index;
                for (int a = 0; a < r.Things.Count; a++)
                    for (int b = a + 1; b < r.Things.Count; b++)
                    {
                        RoomThing p = r.Things[a], q = r.Things[b];
                        if (!p.Solid || !q.Solid || (p.Kind == HomeThing.Partition && q.Kind == HomeThing.Partition)) continue;
                        if (p.I0 < q.I1 - 1e-6 && q.I0 < p.I1 - 1e-6 && p.J0 < q.J1 - 1e-6 && q.J0 < p.J1 - 1e-6 && p.Z0 < q.Z1 - 1e-6 && q.Z0 < p.Z1 - 1e-6) overlap += " " + key + ":" + p.Kind + "/" + q.Kind;
                    }
                // the windows of the plan that look at the two far walls are the windows of the flat
                BuildingPlan plan = d.Plan;
                HomeLayout lay = (HomeLayout)r.Data;
                int expect = 0;
                foreach (PlanWindow w in plan.Windows)
                {
                    if (plan.Rooms[w.Room].Unit != unit) continue;
                    PlanFace f = w.Face;
                    if (lay.FlippedI) { if (f == PlanFace.MinusI) f = PlanFace.PlusI; else if (f == PlanFace.PlusI) f = PlanFace.MinusI; }
                    if (f == PlanFace.MinusJ || f == PlanFace.MinusI) expect++;
                }
                if (expect != FarWindows(r)) windows += " " + key + " " + expect + "/" + FarWindows(r);
                foreach (HomeRoom h in lay.Rooms) if (h.Kind == PlanRoomKind.Bedroom || h.Kind == PlanRoomKind.Living) { }
            }
        Check(flats == 2 * (5 + 4 + 9 + 6) && door == "", "homes: every flat has its front door in the right wall" + door);
        Check(noWay == "", "homes: from the front door one can walk to every place of every flat" + noWay);
        Check(overlap == "", "homes: nothing solid stands in anything else in any flat" + overlap);
        Check(windows == "", "homes: the windows of the far walls are exactly those the plan has on those faces" + windows);
        // every room that needs a window has one in the plan, and the furniture matches the rooms
        string missing = "";
        foreach (ApartmentDesign d in Apartments.All)
            for (int k = 0; k < d.Plan.Rooms.Count; k++) if (d.Plan.Rooms[k].Needs && d.Plan.WindowsOf(k).Count == 0) missing += " " + d.Name + ":" + k;
        Check(missing == "", "homes: every living room, kitchen and bedroom has a window" + missing);
        int beds = 0, sofas = 0, cookers = 0;
        for (int unit = 0; unit < 2; unit++)
        {
            Interior r = HomeInterior.Flat(Apartments.Key(0, unit));
            foreach (RoomThing t in r.Things) { if (t.Part != 0) continue; if (t.Kind == HomeThing.Bed || t.Kind == HomeThing.SingleBed) beds++; if (t.Kind == HomeThing.Sofa) sofas++; if (t.Kind == HomeThing.Stove) cookers++; }      // a piece is as many things as it has parts
        }
        Check(beds == 2 && sofas == 2 && cookers == 2, "homes: a flat has a bed, a sofa and a cooker");
    }

    static void Days(Action<bool, string> Check)
    {
        string bad = "", asleep = "";
        int seen = 0;
        for (int key = 0; key < 8; key++)
        {
            int k2 = Apartments.Key(key % 4, key % 5);
            HomeLife life = new HomeLife(k2, 77 + key);
            double hour = 0;
            bool nightFull = false, dayEmpty = true;
            for (double t = 0; t < 24 * 3600; t += 0.5)
            {
                hour = (t / 3600.0);
                life.Step(0.5, hour);
                foreach (RoomPerson p in life.People)
                {
                    seen++;
                    if (p.Walking && !p.Leaving && p.Way.Count > 0 && !life.Room.Walkable(p.I, p.J) && p.Spot != null && Math.Abs(p.I - p.Spot.I) + Math.Abs(p.J - p.Spot.J) > 1.2) bad += " " + k2 + " at " + p.I.ToString("0.0") + "," + p.J.ToString("0.0") + " " + p.State;
                }
                if (Math.Abs(hour - 3.0) < 0.001) { int home = life.People.FindAll(delegate(RoomPerson p) { return !p.Leaving; }).Count; nightFull = home == life.Count; if (!nightFull) asleep += " " + k2 + ":" + home + "/" + life.Count; }
                if (Math.Abs(hour - 11.0) < 0.001 && life.Count < 4) dayEmpty = life.People.FindAll(delegate(RoomPerson p) { return p.Role != HomeLife.Elder && !p.Leaving; }).Count == 0;
            }
            if (!dayEmpty) bad += " somebody at work stays at home " + k2;
        }
        Check(seen > 1000 && bad == "", "homes: over a day nobody walks through the furniture and the working are away by day (" + seen + " looks)" + bad);
        Check(asleep == "", "homes: at three in the night everybody is at home" + asleep);
        // a flat first looked at in the evening already has its people at their places
        HomeLife eve = new HomeLife(Apartments.Key(1, 3), 5);
        eve.WarmUp(90, 20.0 - 90.0 / 3600);
        Check(eve.People.Count >= 1, "homes: a flat looked at in the evening is not empty");
    }

    static void Entrances(Action<bool, string> Check)
    {
        string noWay = "", portals = "";
        foreach (ApartmentDesign d in Apartments.All)
        {
            Interior r = HomeInterior.Entrance(d.Id);
            foreach (RoomSpot s in r.Spots) if (!r.Walkable(s.FromI, s.FromJ) || r.Path(r.InI, r.InJ, s.FromI, s.FromJ) == null) noWay += " " + d.Id + ":" + s.Group + s.Index;
            if (r.Portals.FindAll(delegate(RoomPortal p) { return p.To == InteriorKind.Home && p.Variant / 100 == d.Id; }).Count != HomeInterior.UnitsOn(d.Id, 0).Count) portals += " " + d.Id;
            for (int a = 0; a < r.Things.Count; a++)
                for (int b = a + 1; b < r.Things.Count; b++)
                {
                    RoomThing p = r.Things[a], q = r.Things[b];
                    if (p.Solid && q.Solid && p.I0 < q.I1 - 1e-6 && q.I0 < p.I1 - 1e-6 && p.J0 < q.J1 - 1e-6 && q.J0 < p.J1 - 1e-6) noWay += " overlap " + d.Id + ":" + p.Kind + "/" + q.Kind;
                }
        }
        Check(noWay == "", "homes: in an entrance one can walk to the mailboxes, the stair, the lift, the bench and the porter" + noWay);
        Check(portals == "", "homes: an entrance leads to the flats of the ground floor, by the stair and by the lift" + portals);
        CityBuilding flats = new CityBuilding(); flats.Kind = 1; flats.Seed = 12345;
        InteriorKind ik; int iv;
        Check(CityPlaces.InsideOf(flats, out ik, out iv) && ik == InteriorKind.Entrance && iv >= 0 && iv < Apartments.All.Length, "homes: the blocks of flats of the city lead into the same entrances");
        EntranceLife life = new EntranceLife(0, 3);
        string bad = "";
        for (double t = 0; t < 4 * 3600; t += 0.5)
        {
            life.Step(0.5, 7.0 + t / 3600.0);
            foreach (RoomPerson p in life.People)
                if (p.Walking && !p.Leaving && p.Way.Count > 0 && !life.Room.Walkable(p.I, p.J) && p.Spot != null && Math.Abs(p.I - p.Spot.I) + Math.Abs(p.J - p.Spot.J) > 1.2) bad += " " + p.I.ToString("0.0") + "," + p.J.ToString("0.0");
        }
        Check(bad == "" && life.Mails > 5, "homes: neighbours come to their mailboxes and go up, nobody walks through a thing (" + life.Mails + " visits)" + bad);
    }
}
