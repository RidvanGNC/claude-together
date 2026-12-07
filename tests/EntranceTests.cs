// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// The entrance halls and landings of the blocks of flats: the stair and the lift in recesses of the far wall, a landing for every floor with the doors of its flats,
// the ways between the floors and out of the flats, and the people who climb, ride and come home.
static class EntranceTests
{
    static string Cap(string s) { return s.Length > 200 ? s.Substring(0, 200) + " ..." : s; }

    public static void Run(Action<bool, string> Check0)
    {
        Action<bool, string> Check = delegate(bool ok, string text) { Check0(ok, Cap(text)); };
        Floors(Check);
        Walls(Check);
        Days(Check);
    }

    static bool Meet(double a0, double a1, double b0, double b1) { return a0 < b1 - 1e-6 && b0 < a1 - 1e-6; }

    static void Floors(Action<bool, string> Check)
    {
        string doors = "", ways = "", noWay = "", overlap = "", recess = "", home = "", seeds = "";
        List<int> seen = new List<int>();
        int built = 0;
        foreach (ApartmentDesign d in Apartments.All)
        {
            int floors = HomeInterior.EntranceFloors(d.Id);
            List<int> units = new List<int>();
            for (int f = 0; f < floors; f++)
            {
                int variant = HomeInterior.EntranceKey(d.Id, f);
                Interior r = HomeInterior.Entrance(variant);
                built++;
                if (r.Variant != variant || HomeInterior.EntranceDesignOf(variant) != d.Id || HomeInterior.EntranceFloorOf(variant) != f) ways += " number " + variant;
                int seed = RoomLives.Seed(InteriorKind.Entrance, variant);
                if (seen.Contains(seed)) seeds += " " + variant;
                seen.Add(seed);

                // one door for every flat of the floor, and the flat behind it leads back to this landing
                foreach (int unit in HomeInterior.UnitsOn(d.Id, f))
                {
                    units.Add(unit);
                    int key = Apartments.Key(d.Id, unit);
                    if (r.Portals.FindAll(delegate(RoomPortal p) { return p.Wall != null && p.To == InteriorKind.Home && p.Variant == key; }).Count != 1) doors += " " + variant + ":" + unit;
                    if (HomeInterior.LandingOf(key) != variant) home += " " + key + "->" + HomeInterior.LandingOf(key) + "/" + variant;
                }

                // the stair goes one floor up and one down, the lift to the other end
                bool up = r.Portals.Exists(delegate(RoomPortal p) { return p.Thing != null && p.Thing.Kind == HomeThing.StairHitUp && p.Variant == variant + 100; });
                bool down = r.Portals.Exists(delegate(RoomPortal p) { return p.Thing != null && p.Thing.Kind == HomeThing.StairHitDown && p.Variant == variant - 100; });
                if (up != (f < floors - 1) || down != (f > 0)) ways += " stair " + variant;
                if (floors > 1 && !r.Portals.Exists(delegate(RoomPortal p) { return p.Thing != null && p.Thing.Kind == HomeThing.Lift && p.Variant == HomeInterior.EntranceKey(d.Id, f == 0 ? floors - 1 : 0); })) ways += " lift " + variant;
                if ((r.DoorTo > r.DoorFrom) != (f == 0)) ways += " street " + variant;

                foreach (RoomSpot s in r.Spots)
                    if (!r.Walkable(s.FromI, s.FromJ) || r.Path(r.InI, r.InJ, s.FromI, s.FromJ) == null) noWay += " " + variant + ":" + s.Group + s.Index;
                for (int a = 0; a < r.Things.Count; a++)
                {
                    RoomThing p = r.Things[a];
                    if (p.Solid && (p.I0 < -1e-6 || p.J0 < -1e-6 || p.I1 > r.W + 1e-6 || p.J1 > r.D + 1e-6)) overlap += " outside " + variant + ":" + p.Kind;
                    // whatever is behind the far wall is within the recess
                    if (p.J0 < -1e-6 && (p.I0 < HomeInterior.StairA - 1e-6 || p.I1 > HomeInterior.StairB + 1e-6 || p.J0 < -r.Behind - 1e-6)) recess += " " + variant + ":" + p.Kind;
                    for (int b = a + 1; b < r.Things.Count; b++)
                    {
                        RoomThing q = r.Things[b];
                        if (p.Solid && q.Solid && Meet(p.I0, p.I1, q.I0, q.I1) && Meet(p.J0, p.J1, q.J0, q.J1)) overlap += " " + variant + ":" + p.Kind + "/" + q.Kind;
                    }
                }
            }
            if (units.Count != d.Units) doors += " design " + d.Id + " has " + units.Count + " of " + d.Units + " flats";
        }
        Check(built >= 20 && doors == "", "entrance: every flat has one door on the landing of its floor (" + built + " floors)" + doors);
        Check(home == "", "entrance: the front door of a flat leads back to the landing of its floor" + home);
        Check(ways == "", "entrance: the stair leads a floor up and a floor down, the lift to the other end, the street door is on the ground" + ways);
        Check(noWay == "", "entrance: one can walk to every place of every floor" + noWay);
        Check(overlap == "", "entrance: nothing solid stands in anything else or outside" + overlap);
        Check(recess == "", "entrance: what stands behind the far wall is inside the recess of the stair" + recess);
        Check(seeds == "", "entrance: every floor of every block has a number of its own for its life" + seeds);
    }

    static void Walls(Action<bool, string> Check)
    {
        string openings = "", crowded = "", stairs = "";
        foreach (ApartmentDesign d in Apartments.All)
            for (int f = 0; f < HomeInterior.EntranceFloors(d.Id); f++)
            {
                Interior r = HomeInterior.Entrance(HomeInterior.EntranceKey(d.Id, f));
                for (int a = 0; a < r.Walls.Count; a++)
                {
                    WallThing w = r.Walls[a];
                    if (w.North && (Meet(w.A, w.B, HomeInterior.StairA, HomeInterior.StairB) || Meet(w.A, w.B, HomeInterior.LiftA, HomeInterior.LiftB))) openings += " " + r.Variant + ":" + w.Kind;
                    if (w.A < 0 || w.B > (w.North ? r.W : r.D)) openings += " off " + r.Variant + ":" + w.Kind;
                    for (int b = a + 1; b < r.Walls.Count; b++)
                    {
                        WallThing o = r.Walls[b];
                        if (w.North == o.North && Meet(w.A, w.B, o.A, o.B) && Meet(w.Z0, w.Z1, o.Z0, o.Z1)) crowded += " " + r.Variant + ":" + w.Kind + "/" + o.Kind;
                    }
                }
                // nothing that cannot be walked through stands before the stair or the lift
                foreach (RoomThing t in r.Things)
                    if (t.Solid && Meet(t.I0, t.I1, HomeInterior.StairA, HomeInterior.LiftB) && t.J0 < 1.0) stairs += " " + r.Variant + ":" + t.Kind;
            }
        Check(openings == "", "entrance: nothing hangs where the wall is open for the stair or the lift" + openings);
        Check(crowded == "", "entrance: no two things on a wall cover each other" + crowded);
        Check(stairs == "", "entrance: the way to the stair and the lift is clear" + stairs);
    }

    static void Days(Action<bool, string> Check)
    {
        string through = "", jumps = "", crowd = "", stuck = "", door = "", heights = "";
        int climbed = 0, rode = 0, came = 0, mails = 0, onStair = 0;
        foreach (ApartmentDesign d in Apartments.All)
        {
            int floors = HomeInterior.EntranceFloors(d.Id);
            foreach (int f in new[] { 0, 1, floors - 1 })
            {
                int variant = HomeInterior.EntranceKey(d.Id, f);
                EntranceLife life = (EntranceLife)RoomLives.Make(InteriorKind.Entrance, variant, RoomLives.Seed(InteriorKind.Entrance, variant));
                Dictionary<RoomPerson, double[]> was = new Dictionary<RoomPerson, double[]>();
                Dictionary<RoomPerson, double> since = new Dictionary<RoomPerson, double>();
                for (double t = 0; t < 2400; t += 0.1)
                {
                    life.Step(0.1, 7.5 + t / 3600.0);
                    double open = life.LiftOpen;
                    if (open < 0 || open > 1) door += " " + variant + ":" + open;
                    int neighbours = 0;
                    foreach (RoomPerson p in life.People)
                    {
                        double[] at;
                        if (was.TryGetValue(p, out at) && (Math.Abs(p.I - at[0]) + Math.Abs(p.J - at[1]) > 0.6 || Math.Abs(p.Lift - at[2]) > 8)) jumps += " " + variant + " " + p.State + " " + p.I.ToString("0.0") + "," + p.J.ToString("0.0");
                        was[p] = new[] { p.I, p.J, p.Lift };
                        if (p.Role == EntranceLife.Porter) continue;
                        neighbours++;
                        if (p.Lift > 6) onStair++;
                        if (p.Lift < -12 || p.Lift > HomeInterior.LandingZ + 3 * HomeInterior.SecondRise + 1) heights += " " + variant + ":" + p.Lift.ToString("0");
                        if (!since.ContainsKey(p)) since[p] = t;
                        else if (t - since[p] > 200) { stuck += " " + variant + " " + p.State; since[p] = t; }
                        if (p.Walking && !p.Leaving && p.Spot != null && p.J > 0 && !life.Room.Walkable(p.I, p.J) && Math.Abs(p.I - p.Spot.I) + Math.Abs(p.J - p.Spot.J) > 1.2) through += " " + variant + " " + p.I.ToString("0.0") + "," + p.J.ToString("0.0");
                    }
                    if (neighbours > 7) crowd += " " + variant + ":" + neighbours;
                }
                climbed += life.Climbed; rode += life.Rode; came += life.CameDown; mails += life.Mails;
            }
        }
        Check(through == "", "entrance: nobody walks through a thing" + through);
        Check(jumps == "", "entrance: nobody jumps from one place to another" + jumps);
        Check(crowd == "" && stuck == "", "entrance: the hall never fills up and nobody stays for good" + crowd + stuck);
        Check(door == "" && heights == "", "entrance: the lift doors and the heights on the stair stay within their limits" + door + heights);
        Check(climbed > 20 && rode > 20 && came > 20 && mails > 5 && onStair > 100, "entrance: people climb, ride, come down and look in their mailboxes (" + climbed + "/" + rode + "/" + came + "/" + mails + "/" + onStair + ")");
        // a landing first looked at is lived in at once
        EntranceLife seen = new EntranceLife(HomeInterior.EntranceKey(0, 2), 7);
        seen.WarmUp(90, 18.0 - 90.0 / 3600);
        Check(seen.Floor == 2 && seen.Floors == HomeInterior.EntranceFloors(0), "entrance: a landing knows which floor it is");
    }
}
