// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// The fuel stations (docs/rework/10, phase 14a): both stations on the map; their cars (never into one another, other traffic or a thing; no jumps; only on asphalt and road) and drivers
// (never into a car or a thing, back before the car leaves); the two shops inside and a day in each.
static class FuelTests
{
    static string Cap(string s) { return s.Length > 170 ? s.Substring(0, 170) + " ..." : s; }
    static string N(double v) { return v.ToString("0.0"); }

    public static void Run(Action<bool, string> Check0)
    {
        Action<bool, string> Check = delegate(bool ok, string text) { Check0(ok, Cap(text)); };
        Map(Check);
        Motion(Check, 8 * 3600, 900);
        Motion(Check, 13 * 3600, 400);
        Motion(Check, 86300, 220);
        Plans(Check);
        Day(Check, 0);
        Day(Check, 1);
    }

    static void Map(Action<bool, string> Check)
    {
        CommerceSheet sheet = (CommerceSheet)AnnexSheets.Get("commerce");
        int islands = 0, roofs = 0, shops = 0, signs = 0, wash = 0, chargers = 0; bool enter = true;
        foreach (AnnexThing t in sheet.Things)
        {
            if (t.Kind == AnnexKind.PumpIsland) islands++;
            if (t.Kind == AnnexKind.FuelRoof) roofs++;
            if (t.Kind == AnnexKind.FuelShop) { shops++; if (t.Enter != "fuelshop:" + t.Seed) enter = false; }
            if (t.Kind == AnnexKind.PriceSign) signs++;
            if (t.Kind == AnnexKind.WashBack || t.Kind == AnnexKind.WashFront) wash++;
            if (t.Kind == AnnexKind.Charger) chargers++;
        }
        Check(shops == 2 && enter && islands == 5 && roofs == 2 && signs == 2 && wash == 2 && chargers == 3, "fuel: two stations with shops, pumps, roofs, price signs, a wash and chargers (" + islands + " islands)");
        int pumps = 0; foreach (int w in FuelShow.Big.What) if (w != 2) pumps++;
        Check(pumps == 7 && FuelShow.Small.Lane.Length == 2, "fuel: seven places to fill up at the big station (one for lorries), two at the small one");
        Check(Brands.Find("kalyra").Seen.Length > 0 && Brands.Find("orvane").Seen.Length > 0, "fuel: the made-up names were searched");
        Check(AnnexSheets.Get("commerce") != null && Math.Abs(86400 % FuelShow.Big.Period) < 1e-9 && (86400 / (int)FuelShow.Big.Period) % FuelShow.Big.Order.Length == 0 && 86400 % (int)FuelShow.Small.Period == 0 && (86400 / (int)FuelShow.Small.Period) % 2 == 0, "fuel: the rounds of cars close at midnight");
    }

    static void Box(SiteCar c, out double i0, out double i1, out double j0, out double j1)
    {
        double half = AssetLights.CarLen[c.Kind] / 24.0 / 2, side = (c.Kind == 12 ? 8.1 : 7.45) / 24.0;
        double a = c.Axis == 0 ? half : side, b = c.Axis == 0 ? side : half;
        i0 = c.I - a; i1 = c.I + a; j0 = c.J - b; j1 = c.J + b;
    }

    static bool Touch(SiteCar a, SiteCar b)
    {
        double ai0, ai1, aj0, aj1, bi0, bi1, bj0, bj1;
        Box(a, out ai0, out ai1, out aj0, out aj1); Box(b, out bi0, out bi1, out bj0, out bj1);
        return ai0 < bi1 - 0.02 && bi0 < ai1 - 0.02 && aj0 < bj1 - 0.02 && bj0 < aj1 - 0.02;
    }

    static void Motion(Action<bool, string> Check, double start, int span)
    {
        CommerceSheet sheet = (CommerceSheet)AnnexSheets.Get("commerce");
        string name = "fuel: from " + start + " s: ";
        string touch = "", jump = "", off = "", thing = "", hit = "", wall = "", late = "";
        int came = 0, walkedIn = 0, washed = 0;
        FuelStation[] stations = { FuelShow.Big, FuelShow.Small };
        Dictionary<string, double[]> last = new Dictionary<string, double[]>(), lastCar = new Dictionary<string, double[]>();
        HashSet<string> seenCars = new HashSet<string>(), inside = new HashSet<string>();
        for (double s = start; s < start + span; s += 0.1)
        {
            List<SiteCar> all = new List<SiteCar>();
            List<string> keys = new List<string>();
            double day = s % 86400;
            for (int k = 0; k < 2; k++)
            {
                FuelStation f = stations[k];
                long from, to;
                FuelShow.Range(f, day, out from, out to);
                for (long n = from; n <= to; n++)
                {
                    SiteCar c = FuelShow.Car(f, n, day);
                    if (!c.Visible) continue;
                    long whole = n + (long)(s / 86400) * (long)(86400 / f.Period);
                    string key = k + ":" + whole;
                    all.Add(c); keys.Add(key);
                    if (seenCars.Add(key))
                    {
                        came++;
                        if (s > start + 1 && jump == "" && c.I > 0 && c.I < 96) jump = " appears at " + N(c.I) + "," + N(c.J);
                        double arrive, leave; FuelShow.Stay(f, n, out arrive, out leave);
                        if (f.What[FuelShow.LaneOf(f, n)] == 0 && FuelShow.BackAt(f, n) > leave - 0.5) late = " station " + k + " lane " + FuelShow.LaneOf(f, n) + " back " + N(FuelShow.BackAt(f, n) - leave) + " s after leaving";
                        if (f.What[FuelShow.LaneOf(f, n)] == 2) washed++;
                    }
                    double[] p;
                    if (lastCar.TryGetValue(key, out p) && jump == "" && Math.Abs(p[0] - c.I) + Math.Abs(p[1] - c.J) > 0.7) jump = " car " + N(p[0]) + "," + N(p[1]) + " to " + N(c.I) + "," + N(c.J);
                    lastCar[key] = new[] { c.I, c.J };

                    double i, j; bool walking, seen; int heading;
                    if (FuelShow.Driver(f, n, day, out i, out j, out walking, out seen, out heading))
                    {
                        if (!seen) { if (inside.Add(key)) walkedIn++; last.Remove(key); continue; }
                        double[] q;
                        if (last.TryGetValue(key, out q) && jump == "" && Math.Abs(q[0] - i) + Math.Abs(q[1] - j) > 0.4) jump = " driver " + N(q[0]) + "," + N(q[1]) + " to " + N(i) + "," + N(j);
                        last[key] = new[] { i, j };
                        if (thing == "" && !sheet.CanStand(i, j) && j > f.DoorJ + 0.1) thing = " driver in a thing at " + N(i) + "," + N(j);
                    }
                    else last.Remove(key);
                }
            }
            List<SiteCar> others = DriveShow.Cars(day);
            for (int k = 0; k < CommerceShow.RoadCars; k++) others.Add(CommerceShow.RoadCar(k, day));
            for (int a = 0; a < all.Count; a++)
            {
                SiteCar c = all[a];
                for (int b = a + 1; b < all.Count; b++) if (touch == "" && Touch(c, all[b])) touch = " at " + N(s) + ": " + N(c.I) + "," + N(c.J) + " and " + N(all[b].I) + "," + N(all[b].J);
                foreach (SiteCar o in others) if (touch == "" && Touch(c, o)) touch = " other traffic at " + N(c.I) + "," + N(c.J);
                if (c.I >= 0 && c.I < 96)
                {
                    AnnexGround g = sheet.GroundAt((int)c.I, (int)c.J);
                    if (off == "" && g != AnnexGround.Asphalt && g != AnnexGround.Road) off = " " + N(c.I) + "," + N(c.J) + " on " + g;
                }
                double i0, i1, j0, j1; Box(c, out i0, out i1, out j0, out j1);
                foreach (AnnexThing t in sheet.Things)
                    if (wall == "" && t.Solid && i0 < t.I1 - 0.02 && i1 > t.I0 + 0.02 && j0 < t.J1 - 0.02 && j1 > t.J0 + 0.02) wall = " car at " + N(c.I) + "," + N(c.J) + " in thing " + t.Kind + " at " + N(t.I0) + "," + N(t.J0);
                foreach (KeyValuePair<string, double[]> d in last)
                    if (hit == "" && d.Value[0] > i0 - 0.1 && d.Value[0] < i1 + 0.1 && d.Value[1] > j0 - 0.1 && d.Value[1] < j1 + 0.1) hit = " at " + N(s) + ": driver " + N(d.Value[0]) + "," + N(d.Value[1]) + " car " + N(c.I) + "," + N(c.J);
            }
        }
        Check(touch == "", name + "no car ever touches another" + touch);
        Check(jump == "", name + "nothing jumps, appears or vanishes on the map" + jump);
        Check(off == "" && wall == "", name + "cars keep to the asphalt and out of the things" + off + wall);
        Check(thing == "" && hit == "", name + "drivers walk into no thing and no car" + thing + hit);
        Check(late == "", name + "every driver is back before the car leaves" + late);
        if (span >= 400) Check(came >= 20 && walkedIn >= 8 && washed >= 1, name + "cars come, drivers pay in the shop, some are washed (" + came + ", " + walkedIn + ", " + washed + ")");
    }

    static void Plans(Action<bool, string> Check)
    {
        for (int v = 0; v < FuelInterior.Variants; v++)
        {
            Interior r = FuelInterior.Make(v);
            string name = "fuel: shop " + v + ": ";
            string noWay = "", overlap = "", stuck = "", missing = "";
            if (!r.Walkable(r.InI, r.InJ)) noWay += " door";
            foreach (RoomSpot s in r.Spots) if (!r.Walkable(s.FromI, s.FromJ) || r.Path(r.InI, r.InJ, s.FromI, s.FromJ) == null) noWay += " " + s.Group + s.Index;
            for (int a = 0; a < r.Things.Count; a++)
            {
                RoomThing p = r.Things[a];
                if (p.I0 < -1e-6 || p.J0 < -1e-6 || p.I1 > r.W + 1e-6 || p.J1 > r.D + 1e-6) overlap += " outside " + p.Kind + "@" + p.I0 + "," + p.J0;
                for (int c = a + 1; c < r.Things.Count; c++)
                {
                    RoomThing q = r.Things[c];
                    if (p.Solid && q.Solid && p.I0 < q.I1 - 1e-6 && q.I0 < p.I1 - 1e-6 && p.J0 < q.J1 - 1e-6 && q.J0 < p.J1 - 1e-6) overlap += " " + p.Kind + "@" + p.I0 + "," + p.J0 + "/" + q.Kind + "@" + q.I0 + "," + q.J0;
                }
            }
            foreach (RoomSpot s in r.Spots) if (!s.Sit && !r.Walkable(s.I, s.J)) stuck += " " + s.Group + s.Index;
            foreach (RoomThing t in r.Things)
            {
                if (AssetInteriors.IsStructure(InteriorKind.FuelShop, t.Kind)) continue;
                if (!AssetInteriors.Pieces.Exists(delegate(InteriorPiece p) { return p.Room == InteriorKind.FuelShop && p.Kind == t.Kind; })) missing += " " + t.Kind;
            }
            Check(noWay == "", name + "from the door one can walk to every place" + noWay);
            Check(overlap == "" && stuck == "", name + "nothing stands in anything else or outside, places are free floor" + overlap + stuck);
            Check(missing == "", name + "every thing in the plan is in the catalogue" + missing);
        }
        Check(FuelInterior.Make(1).SpotsOf("seat").Count == 6 && FuelInterior.Make(1).SpotsOf("wc").Count == 1 && FuelInterior.Make(1).SpotsOf("till").Count == 2 && FuelInterior.Make(0).SpotsOf("till").Count == 1, "fuel: the big shop has a café and toilets, the small one a till");
    }

    static void Day(Action<bool, string> Check, int variant)
    {
        string name = "fuel: shop " + variant + ": ";
        FuelLife life = new FuelLife(variant, 9);
        string walk = "", jump = "";
        int most = 0;
        Dictionary<int, double[]> last = new Dictionary<int, double[]>();
        for (int k = 0; k < 12000; k++)
        {
            life.Step(0.1, 10.0 + k * 0.1 / 3600.0);
            most = Math.Max(most, life.People.FindAll(delegate(RoomPerson p) { return p.Role == FuelLife.Customer && !p.Leaving; }).Count);
            foreach (RoomPerson p in life.People)
            {
                double[] at;
                if (last.TryGetValue(p.Id, out at) && jump == "" && Math.Abs(at[0] - p.I) + Math.Abs(at[1] - p.J) > 1.5) jump = " " + p.Role + " " + N(at[0]) + "," + N(at[1]) + " to " + N(p.I) + "," + N(p.J);
                last[p.Id] = new[] { p.I, p.J };
                if (p.Walking && walk == "" && p.Way.Count > 1 && !life.Room.Walkable(p.I, p.J)) walk = " role " + p.Role + " at " + N(p.I) + "," + N(p.J);
            }
        }
        Check(walk == "" && jump == "", name + "a day: nobody walks through a thing or jumps" + walk + jump);
        Check(life.Payments >= (variant == 0 ? 25 : 60) && most >= (variant == 0 ? 2 : 5) && most <= life.Most + 6, name + "a day: people shop and pay (" + life.Payments + ", most " + most + ")");
        if (variant == 1) Check(life.Coffees >= 10 && life.Toilets >= 4 && life.Stocked >= 8, name + "a day: coffee, the toilets, shelves filled (" + life.Coffees + ", " + life.Toilets + ", " + life.Stocked + ")");
        for (int k = 0; k < 9000; k++) life.Step(0.1, 3.0);
        int staff = life.People.FindAll(delegate(RoomPerson p) { return p.Role == FuelLife.Cashier && !p.Leaving; }).Count;
        Check(staff == 1 && life.People.Count <= 5, name + "a day: at night one at the till and few others (" + life.People.Count + ")");
    }
}
