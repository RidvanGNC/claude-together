// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// The church and the cemetery: the map (nothing overlaps, nobody walks through a thing), the funeral and the bell as functions of the time, the inside of the church and
// its day (services in order, everybody in a seat, calm behaviour only).
static class ChurchTests
{
    static string Cap(string s) { return s.Length > 160 ? s.Substring(0, 160) + " ..." : s; }

    public static void Run(Action<bool, string> Check0)
    {
        Action<bool, string> Check = delegate(bool ok, string text) { Check0(ok, Cap(text)); };
        Map(Check);
        People(Check);
        Funeral(Check);
        Room(Check);
        Day(Check);
    }

    static ChurchSheet Sheet() { return (ChurchSheet)AnnexSheets.Get("church"); }

    static void Map(Action<bool, string> Check)
    {
        ChurchSheet sheet = Sheet();
        Check(sheet.Id == "church" && AnnexSheets.All.Count >= 4, "church: the map is in the list of maps");
        string bad = "";
        foreach (AnnexThing t in sheet.Things)
        {
            if (t.I0 < 0 || t.J0 < 0 || t.I1 > sheet.Size || t.J1 > sheet.Size) bad += " outside " + t.Kind + "@" + t.I0 + "," + t.J0;
            if (sheet.OnRoad(t.CentreI, t.CentreJ) || sheet.OnRoad(t.I0, t.J0) || sheet.OnRoad(t.I1, t.J1)) bad += " on a road " + t.Kind + "@" + t.I0 + "," + t.J0;
            AnnexGround g = sheet.GroundAt((int)t.CentreI, (int)t.CentreJ);
            if (t.Solid && (g == AnnexGround.Water || g == AnnexGround.Road || g == AnnexGround.Asphalt)) bad += " on " + g + " " + t.Kind + "@" + t.I0 + "," + t.J0;
        }
        Check(bad == "", "church: nothing stands off the map, on a road or on the water" + bad);
        string overlap = "";
        IList<AnnexThing> all = sheet.Things;
        for (int a = 0; a < all.Count; a++)
            for (int b = a + 1; b < all.Count; b++)
            {
                AnnexThing p = all[a], q = all[b];
                if (!p.Solid || !q.Solid || (p.Kind == AnnexKind.SiteWall && q.Kind == AnnexKind.SiteWall)) continue;      // two pieces of wall meet at a corner
                if (p.I0 < q.I1 - 1e-6 && q.I0 < p.I1 - 1e-6 && p.J0 < q.J1 - 1e-6 && q.J0 < p.J1 - 1e-6) overlap += " " + p.Kind + "@" + p.I0 + "," + p.J0 + "/" + q.Kind + "@" + q.I0 + "," + q.J0;
            }
        Check(overlap == "", "church: nothing solid stands in anything else" + overlap);
        int churches = 0, towers = 0, graves = 0, fresh = 0, cypress = 0, gates = 0, sheds = 0, kinds = 0;
        bool[] seen = new bool[GraveKind.Count];
        bool enter = true;
        foreach (AnnexThing t in all)
        {
            if (t.Kind == AnnexKind.Church) { churches++; if (t.Enter != "church:0") enter = false; }
            if (t.Kind == AnnexKind.BellTower) { towers++; if (t.Enter != "church:0") enter = false; }
            if (t.Kind == AnnexKind.Grave) { graves++; if (t.Seed == GraveKind.Fresh) fresh++; if (t.Seed >= 0 && t.Seed < GraveKind.Count) seen[t.Seed] = true; }
            if (t.Kind == AnnexKind.Tree && t.Seed == 4) cypress++;
            if (t.Kind == AnnexKind.CemeteryGate) gates++;
            if (t.Kind == AnnexKind.Maintenance) sheds++;
        }
        foreach (bool b in seen) if (b) kinds++;
        Check(churches == 1 && towers == 1 && enter, "church: one church with its bell tower, both lead in (" + churches + "/" + towers + ")");
        Check(graves >= 50 && fresh == 1 && kinds == GraveKind.Count && sheet.Graves == graves, "church: the cemetery has many graves of every shape and one fresh one (" + graves + ", " + kinds + " shapes)");
        Check(cypress >= 20 && gates == 1 && sheds == 1, "church: cypresses, one gate and a maintenance building (" + cypress + ")");
        // the way from the gate to the fountain is open: nothing solid on the main path or on the cross path
        string blocked = "";
        for (double j = 8.5; j < 28.9; j += 0.5) foreach (double i in new[] { 46.3, 47.0, 47.7 }) if (!sheet.CanStand(i, j)) blocked += " " + i + "," + j;
        for (double i = 37; i < 60; i += 0.5) if (!sheet.CanStand(i, 15.0)) blocked += " " + i + ",15";
        Check(blocked == "", "church: the paths of the cemetery are free" + blocked);
        // no stone is cut by the walls and none stands on a path
        string onPath = "";
        foreach (AnnexThing t in all) if (t.Kind == AnnexKind.Grave && sheet.GroundAt((int)t.CentreI, (int)t.CentreJ) != AnnexGround.Lawn) onPath += " " + t.I0 + "," + t.J0;
        Check(onPath == "", "church: every gravestone lies on the lawn" + onPath);
    }

    static void People(Action<bool, string> Check)
    {
        ChurchSheet sheet = Sheet();
        IList<AnnexWalker> w = sheet.Walkers;
        string bad = ""; int looks = 0;
        for (double t = 0; t < 86400; t += 20)
            foreach (AnnexWalker k in w)
            {
                if (k.Away(t)) continue;
                AnnexMover m = k.At(t); looks++;
                if (!sheet.CanStand(m.I, m.J) && bad.Length < 100) bad += " (" + m.I.ToString("0.0") + "," + m.J.ToString("0.0") + ")@" + (int)(t / 3600);
            }
        Check(w.Count >= 25 && looks > 20000 && bad == "", "church: " + w.Count + " people walk the paths and nobody through a thing, a road or the water (" + looks + " looks)" + bad);
        // nobody is about at night, and people go to the door before each service
        int night = 0; foreach (AnnexWalker k in w) if (!k.Away(2 * 3600.0)) night++;
        int atDoor = 0, later = 0;
        foreach (AnnexWalker k in w)
        {
            bool toDoor = false; foreach (double[] pt in k.Way) if (Math.Abs(pt[0] - ChurchSheet.TowerI) < 0.01 && Math.Abs(pt[1] - (ChurchSheet.TowerJ + 0.4)) < 0.01) toDoor = true;
            if (!toDoor) continue;
            if (!k.Away(8.7 * 3600)) atDoor++;
            if (!k.Away(14 * 3600.0)) later++;
        }
        Check(night == 0 && atDoor >= 5 && later == 0, "church: nobody is out at two at night; people go to the door before the nine o'clock service and not in the afternoon (" + atDoor + "/" + later + ")");
    }

    static void Funeral(Action<bool, string> Check)
    {
        ChurchSheet sheet = Sheet();
        // a funeral is held only in the day hours, now and then, and lasts four and a half minutes
        int starts = 0, nightly = 0, longest = 0, run = 0;
        for (double t = 0; t < 86400; t += 1)
        {
            double u = ChurchShow.Funeral(t);
            if (u >= 0) { run++; if (u < 0.99) starts++; if (t < 9.5 * 3600 || t >= 16.5 * 3600) nightly++; longest = Math.Max(longest, run); }
            else run = 0;
        }
        Check(starts >= 6 && starts <= 12 && nightly == 0 && longest <= ChurchShow.FuneralLong + 1, "church: funerals now and then in the day hours only (" + starts + ", the longest " + longest + " seconds)");
        // the hearse comes in, stops before the gate and goes; the two cars never touch
        string touch = ""; double stopped = -1; bool started = false, left = false;
        double t0 = 10 * 3600 + ChurchShow.FuneralStart - 10 * 3600 % ChurchShow.Cycle;
        for (double t = 0; t < ChurchShow.FuneralLong + 20; t += 0.25)
        {
            double at = Math.Floor((10 * 3600.0) / ChurchShow.Cycle) * ChurchShow.Cycle + ChurchShow.Cycle + ChurchShow.FuneralStart + t;
            SiteCar a = ChurchShow.FuneralCar(0, at), b = ChurchShow.FuneralCar(1, at);
            if (a.Visible && b.Visible && Math.Abs(a.I - b.I) < 2.2) touch += " " + t;
            if (a.Visible && Math.Abs(a.I - 47.8) < 0.01) stopped = Math.Max(stopped, t);
            if (a.Visible && a.I > 70) started = true;
            if (a.Visible && a.I < 0) left = true;
        }
        Check(touch == "" && stopped > 100 && started && left, "church: the hearse comes from the east, stands at the gate and leaves, the car of the family behind it" + touch);
        // the mourners: six, in dark clothes of a formal sort, they walk (small steps, no jumps), stand beside the fresh grave and go back
        string jump = ""; int maxSeen = 0, stood = 0; bool ontoPath = true;
        double[] last = new double[ChurchShow.Mourners * 2]; bool[] had = new bool[ChurchShow.Mourners];
        for (double t = 0; t < ChurchShow.FuneralLong; t += 0.25)
        {
            double at = Math.Floor((10 * 3600.0) / ChurchShow.Cycle) * ChurchShow.Cycle + ChurchShow.Cycle + ChurchShow.FuneralStart + t;
            int vis = 0;
            for (int k = 0; k < ChurchShow.Mourners; k++)
            {
                Mourner m = ChurchShow.Mourn(k, at);
                if (!m.Visible) { had[k] = false; continue; }
                vis++;
                if (!sheet.CanStand(m.At.I, m.At.J)) ontoPath = false;
                if (had[k] && Math.Abs(m.At.I - last[k * 2]) + Math.Abs(m.At.J - last[k * 2 + 1]) > 0.6) jump += " " + k + "@" + t;
                had[k] = true; last[k * 2] = m.At.I; last[k * 2 + 1] = m.At.J;
                if (!m.At.Moving && Math.Abs(m.At.I - (ChurchSheet.PathI + 0.3)) < 0.01) stood++;
            }
            maxSeen = Math.Max(maxSeen, vis);
        }
        Check(maxSeen == ChurchShow.Mourners && stood > 1000 && jump == "" && ontoPath, "church: six mourners walk, stand beside the fresh grave and go back without a jump" + jump);
        // before and after the funeral nobody is there
        Mourner none = ChurchShow.Mourn(0, 10 * 3600 + 100);
        Check(!none.Visible && !ChurchShow.FuneralCar(0, 3 * 3600).Visible, "church: no hearse and no mourners at night or between funerals");
        // the ordinary cars of the road never share the lane of the funeral
        bool lanes = true;
        for (int k = 0; k < ChurchShow.RoadCars; k++) for (double t = 0; t < 3000; t += 7) { SiteCar c = ChurchShow.RoadCar(k, t); if (Math.Abs(c.J - ChurchShow.RoadLaneJ) < 0.6 || !sheet.OnRoad(c.I < 0 ? 40 : c.I, c.J)) lanes = false; }
        Check(lanes, "church: the cars of the road keep to their own lane");
        // the bell: still at night, swinging before the services and at the hours of the day
        double night = ChurchShow.Bell(3 * 3600.0), before = ChurchShow.Bell(8.97 * 3600), hourly = ChurchShow.Bell(14 * 3600 + 6), after = ChurchShow.Bell(14.5 * 3600);
        double maxAngle = 0;
        for (double t = 0; t < 86400; t += 0.5) maxAngle = Math.Max(maxAngle, Math.Abs(ChurchShow.BellAngle(t)));
        Check(night == 0 && before > 0.5 && hourly > 0.5 && after == 0 && maxAngle > 0.3 && maxAngle <= 0.56, "church: the bell rings before each service and on the hour, never at night (" + maxAngle.ToString("0.00") + ")");
    }

    static void Room(Action<bool, string> Check)
    {
        Interior r = ChurchInterior.Make();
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
        Check(noWay == "", "church: from the door one can walk to every place" + noWay);
        Check(overlap == "", "church: nothing stands in anything else or outside" + overlap);
        int pews = 0, backs = 0, windows = 0, roses = 0;
        foreach (RoomThing t in r.Things) { if (t.Kind == ChurchThing.Pew) pews++; if (t.Kind == ChurchThing.PewBack) backs++; }
        foreach (WallThing w in r.Walls) { if (w.Kind == ChurchThing.Window) windows++; if (w.Kind == ChurchThing.Rose) roses++; }
        Check(pews == 12 && backs == 12 && r.SpotsOf("pew").Count == 48 && windows >= 6 && roses == 1, "church: twelve pews with a back each and 48 seats, tall windows and a round one (" + pews + "/" + windows + ")");
        bool seats = true; foreach (RoomSpot s in r.SpotsOf("pew")) if (!s.Sit || s.Face != Heading.North) seats = false;
        Check(seats && r.SpotsOf("lectern").Count == 1 && r.SpotsOf("altar").Count == 1 && r.SpotsOf("organist").Count == 1 && r.SpotsOf("candle").Count >= 1 && r.SpotsOf("font").Count >= 1 && r.SpotsOf("tidy").Count >= 2, "church: seats face the altar; the priest, organist, candle, font and tidying places are there");
        int known = 0;
        foreach (InteriorPiece p in AssetInteriors.Pieces) if (p.Room == InteriorKind.Church) known++;
        Check(known == 14, "church: the furnishings are in the catalogue (" + known + ")");
    }

    static int Count(ChurchLife life, int role) { return life.People.FindAll(delegate(RoomPerson p) { return p.Role == role && !p.Leaving; }).Count; }

    static void Day(Action<bool, string> Check)
    {
        ChurchLife life = new ChurchLife(7);
        int standing = 0, sitting = 0, kneeling = 0, atNight = 0, seen = 0, bubbles = 0, atHymn = 0, atSermon = 0, atPrayer = 0, organists = 0, atTwo = 0, maxMembers = 0, priestAtLectern = 0, priestAtAltar = 0;
        string walk = "";
        for (double t = 0; t < 24 * 3600; t += 0.5)
        {
            double hour = t / 3600.0;
            life.Step(0.5, hour);
            if ((hour < 6.5 || hour >= 20.5) && life.People.Exists(delegate(RoomPerson p) { return p.Role != ChurchLife.Priest; })) atNight++;
            if (hour >= 13.4 && hour < 13.9 && life.Service < 0) atTwo += Count(life, ChurchLife.Member);
            if (life.Service == 0)
            {
                int members = Count(life, ChurchLife.Member); maxMembers = Math.Max(maxMembers, members);
                double since = life.Since;
                if (since >= 20 && since < 45) { atHymn++; foreach (RoomPerson p in life.People) if (p.Role == ChurchLife.Member && p.Arrived && p.Posture == (int)Posture.Standing && !p.Sitting) standing++; }
                if (since >= 160 && since < 320) { atSermon++; foreach (RoomPerson p in life.People) if (p.Role == ChurchLife.Member && p.Arrived && p.Sitting) sitting++; }
                if (since >= 340 && since < 380) { atPrayer++; foreach (RoomPerson p in life.People) if (p.Role == ChurchLife.Member && p.Arrived && p.Posture == (int)Posture.Kneeling) kneeling++; }
                if (since >= 100 && since < 320 && life.People.Exists(delegate(RoomPerson p) { return p.Role == ChurchLife.Priest && p.Arrived && p.Spot != null && p.Spot.Group == "lectern"; })) priestAtLectern++;
                if (since >= 345 && since < 385 && life.People.Exists(delegate(RoomPerson p) { return p.Role == ChurchLife.Priest && p.Arrived && p.Spot != null && p.Spot.Group == "altar"; })) priestAtAltar++;
                if (since > -200 && since < 400 && Count(life, ChurchLife.Organist) > 0) organists++;
            }
            foreach (RoomPerson p in life.People)
            {
                seen++;
                if (p.Showing != Emote.None) bubbles++;
                if (p.Walking && !p.Leaving && p.Way.Count > 0 && !life.Room.Walkable(p.I, p.J) && p.Spot != null && Math.Abs(p.I - p.Spot.I) + Math.Abs(p.J - p.Spot.J) > 1.2) walk += " (" + p.I.ToString("0.0") + "," + p.J.ToString("0.0") + ")";
            }
        }
        Check(life.Held == 3, "church: three services are held in a day (" + life.Held + ")");
        Check(maxMembers >= 10 && atNight == 0, "church: the parish fills the pews (" + maxMembers + ") and nobody but the priest is there at night (" + atNight + ")");
        Check(atHymn > 0 && standing >= atHymn * 8 && atSermon > 0 && sitting >= atSermon * 8 && atPrayer > 0 && kneeling >= atPrayer * 8, "church: they stand to sing, sit to listen and kneel to pray (" + standing + "/" + sitting + "/" + kneeling + ")");
        Check(priestAtLectern > 100 && priestAtAltar > 20, "church: the priest speaks at the lectern and prays at the altar (" + priestAtLectern + "/" + priestAtAltar + ")");
        Check(organists > 100, "church: the organist plays before and during a service (" + organists + ")");
        Check(life.Candles > 5 && life.Sat > 5, "church: visitors light candles (" + life.Candles + ") and sit quietly (" + life.Sat + ")");
        Check(bubbles == 0 && seen > 5000, "church: calm behaviour only, no feelings in bubbles (" + seen + " looks)");
        Check(walk == "", "church: nobody walks through a thing" + walk);
        // looked at in the middle of a service, the room is not empty
        ChurchLife mid = new ChurchLife(8);
        mid.WarmUp(90, 9.0 + 200.0 / 3600 - 90.0 / 3600);
        int midMembers = Count(mid, ChurchLife.Member);
        Check(midMembers >= 8 && Count(mid, ChurchLife.Organist) == 1, "church: looked at during a service, the parish is in its seats (" + midMembers + ")");
        Check(atTwo == 0, "church: nobody of the parish sits in the church between the services");
        // a worker of the office who visits sits in a pew and follows the service
        ChurchLife visit = new ChurchLife(9);
        visit.WarmUp(90, 9.0 + 200.0 / 3600 - 90.0 / 3600);
        List<RoomGuest> here = new List<RoomGuest>(); RoomGuest g = new RoomGuest(); g.Name = "work"; g.Style = 5; g.Since = 20; here.Add(g);
        visit.SyncGuests(here);
        for (int k = 0; k < 120; k++) visit.Step(0.5, 9.0 + (200.0 + k * 0.5) / 3600);
        RoomPerson guest = visit.GuestNamed("work");
        Check(guest != null && guest.Arrived && guest.Spot != null && guest.Spot.Group == "pew" && guest.Sitting, "church: a worker who visits takes a pew during the service");
    }
}
