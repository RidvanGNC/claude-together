// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// The museum: the map (nothing overlaps, nobody walks through a thing), the school bus as a function of the time, the inside of the museum and its day (staff, tickets, works looked at,
// classes, a café and a shop, a guard at night).
static class MuseumTests
{
    static string Cap(string s) { return s.Length > 160 ? s.Substring(0, 160) + " ..." : s; }

    public static void Run(Action<bool, string> Check0)
    {
        Action<bool, string> Check = delegate(bool ok, string text) { Check0(ok, Cap(text)); };
        Map(Check);
        People(Check);
        Visit(Check);
        Room(Check);
        Day(Check);
    }

    static CivicSheet Sheet() { return (CivicSheet)AnnexSheets.Get("civic"); }

    static void Map(Action<bool, string> Check)
    {
        CivicSheet sheet = Sheet();
        Check(sheet.Id == "civic" && AnnexSheets.All.Count >= 5, "museum: the map is in the list of maps");
        string bad = "";
        foreach (AnnexThing t in sheet.Things)
        {
            if (t.I0 < 0 || t.J0 < 0 || t.I1 > sheet.Size || t.J1 > sheet.Size) bad += " outside " + t.Kind + "@" + t.I0 + "," + t.J0;
            if (sheet.OnRoad(t.CentreI, t.CentreJ) || sheet.OnRoad(t.I0, t.J0) || sheet.OnRoad(t.I1, t.J1)) bad += " on a road " + t.Kind + "@" + t.I0 + "," + t.J0;
            AnnexGround g = sheet.GroundAt((int)t.CentreI, (int)t.CentreJ);
            if (t.Solid && t.Kind != AnnexKind.ParkedCar && (g == AnnexGround.Water || g == AnnexGround.Road || g == AnnexGround.Asphalt)) bad += " on " + g + " " + t.Kind + "@" + t.I0 + "," + t.J0;
        }
        Check(bad == "", "museum: nothing stands off the map, on a road or on the water" + bad);
        string overlap = "";
        IList<AnnexThing> all = sheet.Things;
        for (int a = 0; a < all.Count; a++)
            for (int b = a + 1; b < all.Count; b++)
            {
                AnnexThing p = all[a], q = all[b];
                if (!p.Solid || !q.Solid) continue;
                if (p.I0 < q.I1 - 1e-6 && q.I0 < p.I1 - 1e-6 && p.J0 < q.J1 - 1e-6 && q.J0 < p.J1 - 1e-6) overlap += " " + p.Kind + "@" + p.I0 + "," + p.J0 + "/" + q.Kind + "@" + q.I0 + "," + q.J0;
            }
        Check(overlap == "", "museum: nothing solid stands in anything else" + overlap);
        int museums = 0, sculptures = 0, fountains = 0, cafes = 0, water = 0, trees = 0, kinds = 0;
        bool enter = true; bool[] seen = new bool[6];
        foreach (AnnexThing t in all)
        {
            if (t.Kind == AnnexKind.Museum) { museums++; if (t.Enter != "museum:0") enter = false; }
            if (t.Kind == AnnexKind.Sculpture) { sculptures++; if (t.Seed >= 0 && t.Seed < 6) seen[t.Seed] = true; }
            if (t.Kind == AnnexKind.Fountain) fountains++;
            if (t.Kind == AnnexKind.Cafe) cafes++;
            if (t.Kind == AnnexKind.Tree) trees++;
        }
        foreach (bool b in seen) if (b) kinds++;
        for (int i = 0; i < sheet.Size; i++) for (int j = 0; j < sheet.Size; j++) if (sheet.GroundAt(i, j) == AnnexGround.Water) water++;
        Check(museums == 1 && enter && sculptures == 6 && kinds == 6 && fountains >= 3 && cafes >= 3 && water > 100 && trees > 60, "museum: one museum that leads in, six different sculptures, fountains, a café terrace, a pond (" + sculptures + "/" + fountains + "/" + water + ")");
        // the walk from the street to the museum is free
        string blocked = "";
        for (double j = 25.0; j < 45.9; j += 0.5) foreach (double i in new[] { 20.6, 22.0, 23.4 }) if (!sheet.CanStand(i, j)) blocked += " " + i + "," + j;
        Check(blocked == "", "museum: the walk from the street to the museum is free" + blocked);
        // the museum and the lawn kept for the hospital
        Check(sheet.GroundAt(70, 60) == AnnexGround.Lawn && sheet.GroundAt(70, 48) == AnnexGround.Road && sheet.GroundAt(18, 65) == AnnexGround.Water && sheet.GroundAt(23, 65) == AnnexGround.Deck, "museum: the east half is a lawn, the road runs through, the pond has a causeway");
    }

    static void People(Action<bool, string> Check)
    {
        CivicSheet sheet = Sheet();
        IList<AnnexWalker> w = sheet.Walkers;
        string bad = ""; int looks = 0;
        for (double t = 0; t < 86400; t += 20)
            foreach (AnnexWalker k in w)
            {
                if (k.Away(t)) continue;
                AnnexMover m = k.At(t); looks++;
                if (!sheet.CanStand(m.I, m.J) && bad.Length < 100) bad += " (" + m.I.ToString("0.0") + "," + m.J.ToString("0.0") + ")@" + (int)(t / 3600);
            }
        Check(w.Count >= 25 && looks > 20000 && bad == "", "museum: " + w.Count + " people walk the paths and nobody through a thing, a road or the water (" + looks + " looks)" + bad);
        int night = 0; foreach (AnnexWalker k in w) if (!k.Away(2 * 3600.0)) night++;
        Check(night == 0, "museum: nobody is out at two at night");
    }

    static void Visit(Action<bool, string> Check)
    {
        CivicSheet sheet = Sheet();
        int starts = 0, nightly = 0, longest = 0, run = 0;
        for (double t = 0; t < 86400; t += 1)
        {
            double u = CivicShow.Visit(t);
            if (u >= 0) { run++; if (u < 0.99) starts++; if (t < 9.5 * 3600 || t >= 16.0 * 3600) nightly++; longest = Math.Max(longest, run); }
            else run = 0;
        }
        Check(starts >= 8 && nightly == 0 && longest <= CivicShow.Long + 1, "museum: a class comes by bus now and then, in the day hours only (" + starts + ")");
        double t0 = Math.Floor((11 * 3600.0) / CivicShow.Cycle) * CivicShow.Cycle + CivicShow.Cycle + CivicShow.Start;
        double stopped = 0; bool came = false, left = false; string lane = "";
        for (double t = 0; t < CivicShow.Long + 10; t += 0.25)
        {
            SiteCar b = CivicShow.Bus(t0 + t);
            if (!b.Visible) continue;
            if (Math.Abs(b.I - CivicShow.StopI) < 0.01) stopped += 0.25;
            if (b.I > 80) came = true;
            if (b.I < 0) left = true;
            if (Math.Abs(b.J - CivicShow.LaneJ) > 0.01) lane += " " + t;
        }
        Check(stopped > 150 && came && left && lane == "", "museum: the school bus comes from the east, stands by the walk and leaves");
        // the cars of the road never meet the bus: other lane, and the bus's lane is the one next to the museum
        bool lanes = true;
        for (int k = 0; k < CivicShow.RoadCars; k++) for (double t = 0; t < 3000; t += 7) { SiteCar c = CivicShow.RoadCar(k, t); if (Math.Abs(c.J - CivicShow.LaneJ) < 0.6 || !sheet.OnRoad(c.I < 0 ? 40 : c.I, c.J)) lanes = false; }
        Check(lanes, "museum: the cars of the road keep to the other lane");
        // the class: seven walk (the teacher and six children), no jumps, only where one may stand, the children are children
        string jump = ""; int maxSeen = 0, inside = 0; bool onGround = true; int kids = 0;
        double[] last = new double[CivicShow.Pupils * 2]; bool[] had = new bool[CivicShow.Pupils];
        for (double t = 0; t < CivicShow.Long; t += 0.25)
        {
            int vis = 0;
            for (int k = 0; k < CivicShow.Pupils; k++)
            {
                Excursionist m = CivicShow.Pupil(k, t0 + t);
                if (!m.Visible) { if (had[k]) inside++; had[k] = false; continue; }
                vis++;
                if (m.Kind == Casting.Kid) kids++;
                if (!sheet.CanStand(m.At.I, m.At.J)) onGround = false;
                if (had[k] && Math.Abs(m.At.I - last[k * 2]) + Math.Abs(m.At.J - last[k * 2 + 1]) > 0.5) jump += " " + k + "@" + t;
                had[k] = true; last[k * 2] = m.At.I; last[k * 2 + 1] = m.At.J;
            }
            maxSeen = Math.Max(maxSeen, vis);
        }
        Check(maxSeen >= 6 && inside >= CivicShow.Pupils && jump == "" && onGround && kids > 500, "museum: the class walks from the bus to the door and back without a jump (" + maxSeen + ")" + jump);
        Check(!CivicShow.Pupil(1, 3 * 3600.0).Visible && !CivicShow.Bus(3 * 3600.0).Visible, "museum: no bus and no class at night");
    }

    static void Room(Action<bool, string> Check)
    {
        Interior r = MuseumInterior.Make();
        string noWay = "", overlap = "";
        if (!r.Walkable(r.InI, r.InJ)) noWay += " door";
        foreach (RoomSpot s in r.Spots) if (!r.Walkable(s.FromI, s.FromJ) || r.Path(r.InI, r.InJ, s.FromI, s.FromJ) == null) noWay += " " + s.Group + s.Index;
        for (int a = 0; a < r.Things.Count; a++)
        {
            RoomThing p = r.Things[a];
            if (p.I0 < -1e-6 || p.J0 < -1e-6 || p.I1 > r.W + 1e-6 || p.J1 > r.D + 1e-6) overlap += " outside " + p.Kind;
            for (int b = a + 1; b < r.Things.Count; b++)
            {
                RoomThing q = r.Things[b];
                if (p.Solid && q.Solid && p.I0 < q.I1 - 1e-6 && q.I0 < p.I1 - 1e-6 && p.J0 < q.J1 - 1e-6 && q.J0 < p.J1 - 1e-6) overlap += " " + p.Kind + "/" + q.Kind;
            }
        }
        Check(noWay == "", "museum: from the door one can walk to every place" + noWay);
        Check(overlap == "", "museum: nothing stands in anything else or outside" + overlap);
        int cases = 0, plinths = 0, panels = 0, skeletons = 0, ropes = 0, windows = 0, paintings = 0, banners = 0, machines = 0;
        foreach (RoomThing t in r.Things)
        {
            if (t.Kind == MuseumThing.Case) cases++; if (t.Kind == MuseumThing.Plinth) plinths++; if (t.Kind == MuseumThing.Panel) panels++;
            if (t.Kind == MuseumThing.Skeleton) skeletons++; if (t.Kind == MuseumThing.Rope) ropes++; if (t.Kind == MuseumThing.Machine) machines++;
        }
        foreach (WallThing w in r.Walls) { if (w.Kind == MuseumThing.Window) windows++; if (w.Kind == MuseumThing.Painting) paintings++; if (w.Kind == MuseumThing.Banner) banners++; }
        Check(cases == 4 && plinths == 4 && panels == 4 && skeletons == 1 && ropes == 4 && machines == 1 && windows >= 8 && paintings >= 7 && banners == 3, "museum: cases, plinths, painted boards, the skeleton in its ropes, the machine, windows, paintings and three banners");
        Check(r.SpotsOf("ticket").Count == 2 && r.SpotsOf("clerk").Count == 2 && r.SpotsOf("cloak").Count == 1 && r.SpotsOf("cloakstaff").Count == 1 && r.SpotsOf("seller").Count == 1 && r.SpotsOf("barista").Count == 1
            && r.SpotsOf("order").Count == 2 && r.SpotsOf("cafe").Count == 4 && r.SpotsOf("browse").Count == 5 && r.SpotsOf("pay").Count == 1 && r.SpotsOf("guard").Count == 5
            && r.SpotsOf("groupA").Count == 7 && r.SpotsOf("groupB").Count == 7 && r.SpotsOf("guide").Count == 1 && r.SpotsOf("guideB").Count == 1 && r.SpotsOf("art").Count == 15 && r.SpotsOf("bench").Count == 4,
            "museum: the places of the staff, the visitors, the class and the guards are there");
        bool sit = true; foreach (RoomSpot s in r.SpotsOf("cafe")) if (!s.Sit) sit = false; foreach (RoomSpot s in r.SpotsOf("bench")) if (!s.Sit) sit = false;
        Check(sit, "museum: the café stools and the benches are seats");
        int known = 0;
        foreach (InteriorPiece p in AssetInteriors.Pieces) if (p.Room == InteriorKind.Museum) known++;
        Check(known == 17, "museum: the furnishings are in the catalogue (" + known + ")");
    }

    static int Count(MuseumLife life, int role) { return life.People.FindAll(delegate(RoomPerson p) { return p.Role == role && !p.Leaving; }).Count; }

    static void Day(Action<bool, string> Check)
    {
        MuseumLife life = new MuseumLife(7);
        int atNight = 0, clerksNoon = 0, noonLooks = 0, maxVisitors = 0, pupilsMax = 0, seen = 0, guardsNight = 0, nightLooks = 0, closedVisitors = 0, sitters = 0, cafeSitters = 0;
        string walk = "";
        for (double t = 0; t < 24 * 3600; t += 0.5)
        {
            double hour = t / 3600.0;
            life.Step(0.5, hour);
            if (hour >= 12 && hour < 12.2) { noonLooks++; if (Count(life, MuseumLife.Clerk) == 2 && Count(life, MuseumLife.Seller) == 1 && Count(life, MuseumLife.Barista) == 1 && Count(life, MuseumLife.Cloak) == 1) clerksNoon++; }
            if ((hour >= 19 && hour < 24) || (hour >= 0.2 && hour < 8.5))
            {
                nightLooks++;
                if (life.People.Exists(delegate(RoomPerson p) { return p.Role != MuseumLife.Guard; })) atNight++;
                if (Count(life, MuseumLife.Guard) == 1) guardsNight++;
            }
            if (hour >= 18.6 && hour < 19) closedVisitors += Count(life, MuseumLife.Visitor);
            maxVisitors = Math.Max(maxVisitors, Count(life, MuseumLife.Visitor));
            pupilsMax = Math.Max(pupilsMax, Count(life, MuseumLife.Pupil));
            foreach (RoomPerson p in life.People)
            {
                seen++;
                if (p.Sitting && p.Arrived && p.Spot != null && p.Spot.Group == "bench") sitters++;
                if (p.Sitting && p.Arrived && p.Spot != null && p.Spot.Group == "cafe") cafeSitters++;
                if (p.Walking && !p.Leaving && p.Way.Count > 0 && !life.Room.Walkable(p.I, p.J) && p.Spot != null && Math.Abs(p.I - p.Spot.I) + Math.Abs(p.J - p.Spot.J) > 1.2) walk += " (" + p.I.ToString("0.0") + "," + p.J.ToString("0.0") + ")";
            }
        }
        Check(clerksNoon > noonLooks * 0.9, "museum: at noon two clerks, the cloakroom, the shop and the café are staffed (" + clerksNoon + "/" + noonLooks + ")");
        Check(atNight == 0 && guardsNight > nightLooks * 0.95, "museum: at night the doors are shut and one guard is alone in the halls (" + atNight + ")");
        Check(closedVisitors == 0, "museum: no visitor stays after closing time");
        Check(life.Tickets > 60 && life.Views > 150 && maxVisitors >= 8, "museum: visitors buy tickets (" + life.Tickets + "), look at works (" + life.Views + ") and fill the halls (" + maxVisitors + ")");
        Check(life.Coffees > 8 && life.Gifts > 4 && cafeSitters > 500, "museum: some have a coffee (" + life.Coffees + ") and some buy a gift (" + life.Gifts + ")");
        Check(sitters > 500, "museum: now and then somebody rests on a bench");
        Check(life.Classes >= 2 && pupilsMax == 7, "museum: classes come with their teacher and go (" + life.Classes + ", " + pupilsMax + " children at most)");
        Check(walk == "" && seen > 10000, "museum: nobody walks through a thing" + walk);
        // looked at at noon, the room is not empty
        MuseumLife mid = new MuseumLife(8);
        mid.WarmUp(90, 12.0 - 90.0 / 3600);
        Check(Count(mid, MuseumLife.Visitor) >= 4 && Count(mid, MuseumLife.Clerk) == 2 && Count(mid, MuseumLife.Guard) == 2, "museum: looked at at noon, the visitors and the staff are in place (" + Count(mid, MuseumLife.Visitor) + ")");
        // a worker of the office who visits looks at a work
        MuseumLife visit = new MuseumLife(9);
        visit.WarmUp(90, 11.0 - 90.0 / 3600);
        List<RoomGuest> here = new List<RoomGuest>(); RoomGuest g = new RoomGuest(); g.Name = "work"; g.Style = 5; g.Since = 20; here.Add(g);
        visit.SyncGuests(here);
        for (int k = 0; k < 120; k++) visit.Step(0.5, 11.0 + k * 0.5 / 3600);
        RoomPerson guest = visit.GuestNamed("work");
        Check(guest != null && !guest.Leaving && guest.Spot != null, "museum: a worker who visits goes from work to work");
    }
}
