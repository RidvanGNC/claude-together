// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// The houses of the zoo: the doors on the map, the five rooms (nothing overlaps, a way to every place) and a day in each (visitors, classes, the clinic's staff, the shop's
// sales, only a keeper at night, nobody through a thing and nobody who stays for ever).
static class ZooHouseTests
{
    static string Cap(string s) { return s.Length > 160 ? s.Substring(0, 160) + " ..." : s; }

    public static void Run(Action<bool, string> Check0)
    {
        Action<bool, string> Check = delegate(bool ok, string text) { Check0(ok, Cap(text)); };
        Doors(Check);
        Rooms(Check);
        for (int v = 0; v < ZooHouseInterior.Variants; v++) Day(v, Check);
    }

    static void Doors(Action<bool, string> Check)
    {
        ZooSheet sheet = (ZooSheet)AnnexSheets.Get("zoo");
        bool[] seen = new bool[ZooHouseInterior.Variants]; int houses = 0;
        foreach (AnnexThing t in sheet.Things)
        {
            if (t.Kind != AnnexKind.ZooHouse) continue;
            houses++;
            for (int k = 0; k < ZooHouseInterior.Variants; k++) if (t.Enter == "zoohouse:" + k) seen[k] = true;
        }
        Check(houses == ZooHouseInterior.Variants && Array.TrueForAll(seen, delegate(bool b) { return b; }), "zoo houses: every house on the map leads into its own room (" + houses + ")");
        int known = 0;
        foreach (InteriorPiece p in AssetInteriors.Pieces) if (p.Room == InteriorKind.ZooHouse) known++;
        Check(known == 24, "zoo houses: the furnishings are in the catalogue (" + known + ")");
    }

    static void Rooms(Action<bool, string> Check)
    {
        for (int v = 0; v < ZooHouseInterior.Variants; v++)
        {
            Interior r = ZooHouseInterior.Make(v);
            string noWay = "", overlap = "";
            if (!r.Walkable(r.InI, r.InJ)) noWay += " door";
            foreach (RoomSpot s in r.Spots) if (!r.Walkable(s.FromI, s.FromJ) || r.Path(r.InI, r.InJ, s.FromI, s.FromJ) == null) noWay += " " + s.Group + s.Index + "(" + s.FromI + "," + s.FromJ + ")";
            for (int a = 0; a < r.Things.Count; a++)
            {
                RoomThing p = r.Things[a];
                if (p.I0 < -1e-6 || p.J0 < -1e-6 || p.I1 > r.W + 1e-6 || p.J1 > r.D + 1e-6) overlap += " outside " + p.Kind + "@" + p.I0 + "," + p.J0;
                for (int b = a + 1; b < r.Things.Count; b++)
                {
                    RoomThing q = r.Things[b];
                    if (p.Solid && q.Solid && p.I0 < q.I1 - 1e-6 && q.I0 < p.I1 - 1e-6 && p.J0 < q.J1 - 1e-6 && q.J0 < p.J1 - 1e-6) overlap += " " + p.Kind + "@" + p.I0 + "," + p.J0 + "/" + q.Kind + "@" + q.I0 + "," + q.J0;
                }
            }
            string wall = "";
            foreach (WallThing w in r.Walls) if (w.A < 0 || w.B > (w.North ? r.W : r.D) + 1e-6 || w.B <= w.A) wall += " " + w.Kind + "@" + w.A;
            Check(noWay == "", "zoo house " + v + ": from the door one can walk to every place" + noWay);
            Check(overlap == "", "zoo house " + v + ": nothing stands in anything else or outside" + overlap);
            Check(wall == "", "zoo house " + v + ": what hangs on the walls hangs on them" + wall);
            if (v <= ZooHouseInterior.Aviary)
                Check(r.SpotsOf("look").Count >= 20 && r.SpotsOf("work").Count >= 3 && r.SpotsOf("lead0").Count == 1 && r.SpotsOf("lead1").Count == 1
                    && r.SpotsOf("group0").Count == ZooHouseInterior.ClassSize && r.SpotsOf("group1").Count == ZooHouseInterior.ClassSize, "zoo house " + v + ": places to look, to work and for a class (" + r.SpotsOf("look").Count + ")");
            else if (v == ZooHouseInterior.Clinic)
                Check(r.SpotsOf("vet").Count == 1 && r.SpotsOf("desk").Count == 1 && r.SpotsOf("help").Count == 3 && r.SpotsOf("food").Count == 2 && r.SpotsOf("work").Count == 4 && r.SpotsOf("look").Count >= 10, "zoo house 3: the clinic has its places");
            else
                Check(r.SpotsOf("cashier").Count == 1 && r.SpotsOf("till").Count == 3 && r.SpotsOf("barista").Count == 2 && r.SpotsOf("barq").Count == 3 && r.SpotsOf("seat").Count >= 12 && r.SpotsOf("browse").Count >= 8 && r.SpotsOf("work").Count >= 2,
                    "zoo house 4: the shop and the café have their places (" + r.SpotsOf("seat").Count + "/" + r.SpotsOf("browse").Count + "/" + r.SpotsOf("work").Count + ")");
        }
    }

    static int Count(ZooHouseLife life, int role) { return life.People.FindAll(delegate(RoomPerson p) { return p.Role == role && !p.Leaving; }).Count; }

    static void Day(int v, Action<bool, string> Check)
    {
        ZooHouseLife life = new ZooHouseLife(v, 31 + v);
        string name = "zoo house " + v + ": ";
        string walk = "", behind = "";
        int maxVisitors = 0, pupilsMax = 0, nightLooks = 0, atNight = 0, keeperNight = 0, noonLooks = 0, staffed = 0;
        double longest = 0;
        Dictionary<int, double> first = new Dictionary<int, double>();
        for (double t = 0; t < 24 * 3600; t += 0.5)
        {
            double hour = t / 3600.0;
            life.Step(0.5, hour);
            maxVisitors = Math.Max(maxVisitors, life.Visitors);
            pupilsMax = Math.Max(pupilsMax, Count(life, ZooHouseLife.Pupil));
            if (hour >= 19.5 || (hour >= 0.2 && hour < 7.8))
            {
                nightLooks++;
                if (life.People.Exists(delegate(RoomPerson p) { return p.Role != ZooHouseLife.Keeper; })) atNight++;
                if (Count(life, ZooHouseLife.Keeper) == 1) keeperNight++;
            }
            if (hour >= 12 && hour < 12.2)
            {
                noonLooks++;
                bool ok = Count(life, ZooHouseLife.Keeper) == 1;
                if (v == ZooHouseInterior.Clinic) ok = ok && Count(life, ZooHouseLife.Vet) == 1 && Count(life, ZooHouseLife.Helper) == 2;
                if (v == ZooHouseInterior.Shop) ok = ok && Count(life, ZooHouseLife.Cashier) == 1 && Count(life, ZooHouseLife.Barista) == 2;
                if (ok) staffed++;
            }
            foreach (RoomPerson p in life.People)
            {
                if (p.Role == ZooHouseLife.Visitor || p.Role == ZooHouseLife.Pupil || p.Role == ZooHouseLife.Teacher)
                {
                    double since;
                    if (!first.TryGetValue(p.Id, out since)) first[p.Id] = t; else longest = Math.Max(longest, t - since);
                }
                if (p.Walking && !p.Leaving && p.Way.Count > 0 && !life.Room.Walkable(p.I, p.J) && p.Spot != null && Math.Abs(p.I - p.Spot.I) + Math.Abs(p.J - p.Spot.J) > 1.2 && walk.Length < 100) walk += " (" + p.I.ToString("0.0") + "," + p.J.ToString("0.0") + ")";
                if (v == ZooHouseInterior.Clinic && p.Role == ZooHouseLife.Visitor && p.J < 12.6 && behind.Length < 100) behind += " (" + p.I.ToString("0.0") + "," + p.J.ToString("0.0") + ")";
            }
        }
        Check(atNight == 0 && keeperNight > nightLooks * 0.95, name + "at night only the keeper is there (" + atNight + ")");
        Check(staffed > noonLooks * 0.9, name + "at noon the staff are at work (" + staffed + "/" + noonLooks + ")");
        Check(maxVisitors >= 6 && maxVisitors <= ZooHouseLife.Most && life.Rounds > 100, name + "visitors come (" + maxVisitors + " at most) and the keeper goes about (" + life.Rounds + ")");
        if (v <= ZooHouseInterior.Aviary)
            Check(life.Looks > 300 && life.Classes >= 20 && pupilsMax == ZooHouseInterior.ClassSize, name + "things are looked at (" + life.Looks + ") and classes come (" + life.Classes + ", " + pupilsMax + " children)");
        else if (v == ZooHouseInterior.Clinic)
            Check(life.Looks > 150 && life.Classes == 0 && behind == "", name + "people watch from behind the rail (" + life.Looks + ")" + behind);
        else
            Check(life.Sales > 40 && life.Drinks > 40, name + "things are sold (" + life.Sales + ") and drunk (" + life.Drinks + ")");
        Check(walk == "", name + "nobody walks through a thing" + walk);
        Check(longest > 20 && longest < 420, name + "nobody stays for ever (" + (int)longest + " s at most)");
        ZooHouseLife mid = new ZooHouseLife(v, 47 + v);
        mid.WarmUp(90, 12.0 - 90.0 / 3600);
        Check(mid.Visitors >= 4 && Count(mid, ZooHouseLife.Keeper) == 1, name + "looked at at noon it is not empty (" + mid.Visitors + ")");
        List<RoomGuest> here = new List<RoomGuest>(); RoomGuest g = new RoomGuest(); g.Name = "work"; g.Style = 5; g.Since = 20; here.Add(g);
        mid.SyncGuests(here);
        for (int k = 0; k < 120; k++) mid.Step(0.5, 12.0 + k * 0.5 / 3600);
        RoomPerson guest = mid.GuestNamed("work");
        Check(guest != null && !guest.Leaving && guest.Spot != null, name + "a worker who visits goes from place to place");
        Check(ZooHouseLife.Feeding(12 * 3600, 12) && !ZooHouseLife.Feeding(12 * 3600 + ZooHouseLife.FeedLong + 1, 12) && !ZooHouseLife.Feeding(3 * 3600, 3), name + "feeding time is a function of the clock");
    }
}
