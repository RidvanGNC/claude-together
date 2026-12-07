// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// The central railway station (docs/rework/10, phase 15): the square on the map of transport with its taxis and travellers; the hall and the platforms inside; the trains; a morning and
// a night of life in them (nobody through a thing, nobody jumps, nobody stands for ever, trains are boarded and left).
static class StationTests
{
    static string Cap(string s) { return s.Length > 170 ? s.Substring(0, 170) + " ..." : s; }
    static string N(double v) { return v.ToString("0.0"); }

    public static void Run(Action<bool, string> Check0)
    {
        Action<bool, string> Check = delegate(bool ok, string text) { Check0(ok, Cap(text)); };
        Map(Check);
        Square(Check, 8 * 3600, 900);
        Square(Check, 86300, 300);
        Trains(Check);
        Plans(Check);
        Morning(Check);
        Night(Check);
    }

    static void Map(Action<bool, string> Check)
    {
        TransportSheet sheet = (TransportSheet)AnnexSheets.Get("transport");
        int halls = 0, towers = 0, canopies = 0, posts = 0; bool enter = true; string overlap = "", road = "";
        IList<AnnexThing> all = sheet.Things;
        for (int a = 0; a < all.Count; a++)
        {
            AnnexThing p = all[a];
            if (p.Kind == AnnexKind.StationHouse) { halls++; if (p.Enter != "station:0") enter = false; }
            if (p.Kind == AnnexKind.StationTower) towers++;
            if (p.Kind == AnnexKind.StationCanopy) canopies++;
            if (p.Kind == AnnexKind.CanopyPost) posts++;
            if (!p.Solid || p.J0 >= 34) continue;                       // the south half is the coach terminal's (CoachTests)
            AnnexGround g = sheet.GroundAt((int)p.CentreI, (int)p.CentreJ);
            if (g == AnnexGround.Road || g == AnnexGround.Asphalt || g == AnnexGround.Water) road += " " + p.Kind + "@" + N(p.I0) + "," + N(p.J0);
            for (int b = a + 1; b < all.Count; b++)
            {
                AnnexThing q = all[b];
                if (q.Solid && p.I0 < q.I1 - 1e-6 && q.I0 < p.I1 - 1e-6 && p.J0 < q.J1 - 1e-6 && q.J0 < p.J1 - 1e-6) overlap += " " + p.Kind + "@" + N(p.I0) + "," + N(p.J0) + "/" + q.Kind;
            }
        }
        Check(sheet.Title == "Transport" && halls == 1 && enter && towers == 1 && canopies == 1 && posts == 4, "station: one station that leads in, with its clock tower, canopy and posts");
        Check(overlap == "" && road == "", "station: nothing solid stands in anything else or on a road" + overlap + road);
        string stand = "";
        foreach (AnnexWalker w in sheet.Walkers)
            for (double t = 0; t < 200 && stand == ""; t += 0.5)
            {
                AnnexMover m = w.At(t);
                if (!sheet.CanStand(m.I, m.J)) stand = " " + N(m.I) + "," + N(m.J);
            }
        Check(stand == "", "station: the walkers keep to places one may stand" + stand);
    }

    static void CabBox(SiteCar c, out double i0, out double i1, out double j0, out double j1)
    {
        double half = AssetLights.CarLen[c.Kind] / 24.0 / 2, side = 7.45 / 24.0;
        i0 = c.I - half; i1 = c.I + half; j0 = c.J - side; j1 = c.J + side;
    }

    static void Square(Action<bool, string> Check, double start, int span)
    {
        TransportSheet sheet = (TransportSheet)AnnexSheets.Get("transport");
        string touch = "", jump = "", walk = "";
        HashSet<long> gone = new HashSet<long>();
        Dictionary<long, double> last = new Dictionary<long, double>();
        int rode = 0, goers = 0;
        for (double t = start; t < start + span; t += 0.1)
        {
            List<SiteCar> cabs = new List<SiteCar>();
            long first = TransportShow.FirstCab(t);
            for (long n = first - 1; n <= first + 5; n++)
            {
                SiteCar c = TransportShow.Cab(n, t);
                if (!c.Visible) continue;
                cabs.Add(c);
                double was;
                if (last.TryGetValue(n, out was) && (c.I < was - 1e-6 || c.I - was > 2.2) && jump == "") jump = " cab " + N(was) + " to " + N(c.I) + " @" + N(t);
                last[n] = c.I;
                if (c.I > TransportShow.Slot[0] + 5) gone.Add(n);
                double pi, pj;
                if (TransportShow.Passenger(n, t, out pi, out pj))
                {
                    rode++;
                    if (!sheet.CanStand(pi, pj) && walk == "") walk = " passenger " + N(pi) + "," + N(pj);
                    if (Math.Abs(c.I - TransportShow.Slot[0]) > 0.01 && walk == "") walk = " passenger with no taxi waiting @" + N(t);
                }
            }
            for (int a = 0; a < cabs.Count; a++)
                for (int b = a + 1; b < cabs.Count; b++)
                    if (Math.Abs(cabs[a].I - cabs[b].I) < AssetLights.CarLen[TransportShow.Taxi] / 24.0 + 0.1 && touch == "") touch = " " + N(cabs[a].I) + " and " + N(cabs[b].I) + " @" + N(t);
            for (int k = 0; k < TransportShow.Goers; k++)
            {
                double i, j, di, dj, walked; int style;
                if (!TransportShow.Goer(k, t, out i, out j, out di, out dj, out walked, out style)) continue;
                goers++;
                if (!sheet.CanStand(i, j) && walk == "") walk = " traveller " + k + " " + N(i) + "," + N(j);
                foreach (SiteCar c in cabs)
                {
                    double i0, i1, j0, j1; CabBox(c, out i0, out i1, out j0, out j1);
                    if (i > i0 && i < i1 && j > j0 && j < j1 && walk == "") walk = " traveller " + k + " in a taxi";
                }
            }
        }
        string name = "station: the square from " + (int)(start / 3600) + " h: ";
        Check(touch == "" && jump == "", name + "taxis never touch, never go back or jump" + touch + jump);
        Check(gone.Count >= span / (int)TransportShow.Period - 3, name + "the queue moves and taxis drive off (" + gone.Count + ")");
        Check(walk == "", name + "travellers never walk into a thing or a taxi" + walk);
        Check(rode > 0 && goers > 0, name + "passengers get into taxis and people use the doors");
    }

    static void Trains(Action<bool, string> Check)
    {
        for (int track = 0; track < 2; track++)
        {
            string bad = "";
            int visits = 0, lastRun = int.MinValue;
            StationTrain before = new StationTrain();
            for (double t = 0; t < 1200; t += 0.1)
            {
                StationTrain train = StationShow.Train(track, t, 12);
                if (train.Here && before.Here && train.Run == before.Run && Math.Abs(train.I - before.I) > 1.2 && bad == "") bad = " jumps @" + N(t);
                if (train.Here && train.Doors > 0.001 && Math.Abs(train.I - StationShow.StopI) > 0.01 && bad == "") bad = " doors open while moving @" + N(t);
                if (train.Boarding && train.Run != lastRun) { visits++; lastRun = train.Run; }
                before = train;
            }
            Check(bad == "" && visits >= 14, "station: track " + (track + 1) + ": trains come, stop, open and leave (" + visits + ")" + bad);
        }
        Check(!StationShow.Train(0, 20, 3).Here && !StationShow.Running(3) && StationShow.Running(12), "station: no trains in the small hours");
        bool doors = true;
        for (int n = 0; n < StationShow.Doors; n++) { double i = StationShow.DoorI(n); if (i < 1 || i > 33 || n > 0 && i - StationShow.DoorI(n - 1) < 1) doors = false; }
        Check(doors, "station: every door of a standing train is at the platform");
        List<StationRow> rows = new List<StationRow>();
        rows = StationShow.Board(100, 12, 3);
        bool sorted = rows.Count == 3;
        for (int k = 1; k < rows.Count; k++) if (rows[k].Wait < rows[k - 1].Wait) sorted = false;
        Check(sorted && StationShow.Clock(12, 0) == "12:00", "station: the departure board lists the next trains in order");
    }

    static void Plans(Action<bool, string> Check)
    {
        for (int f = 0; f < StationInterior.Floors; f++)
        {
            Interior r = StationInterior.Make(f);
            double fi = f == 0 ? r.InI : StationInterior.RunMouthI + 0.5, fj = f == 0 ? r.InJ : 9.0;
            string noWay = "", overlap = "", missing = "";
            if (!r.Walkable(fi, fj)) noWay += " start";
            foreach (RoomSpot s in r.Spots) if (!r.Walkable(s.FromI, s.FromJ) || r.Path(fi, fj, s.FromI, s.FromJ) == null) noWay += " " + s.Group + s.Index;
            for (int a = 0; a < r.Things.Count; a++)
            {
                RoomThing p = r.Things[a];
                if (p.I0 < -1e-6 || p.J0 < -1e-6 || p.I1 > r.W + 1e-6 || p.J1 > r.D + 1e-6) overlap += " outside " + p.Kind;
                for (int b = a + 1; b < r.Things.Count; b++)
                {
                    RoomThing q = r.Things[b];
                    if (p.Solid && q.Solid && p.I0 < q.I1 - 1e-6 && q.I0 < p.I1 - 1e-6 && p.J0 < q.J1 - 1e-6 && q.J0 < p.J1 - 1e-6) overlap += " " + p.Kind + "@" + N(p.I0) + "," + N(p.J0) + "/" + q.Kind;
                }
                if (AssetInteriors.IsStructure(InteriorKind.Station, p.Kind)) continue;
                if (!AssetInteriors.Pieces.Exists(delegate(InteriorPiece x) { return x.Room == InteriorKind.Station && x.Kind == p.Kind; }) && missing.IndexOf(" " + p.Kind) < 0) missing += " " + p.Kind;
            }
            string name = "station: floor " + f + ": ";
            Check(noWay == "", name + "one can walk to every place" + noWay);
            Check(overlap == "", name + "nothing stands in anything else or outside" + overlap);
            Check(missing == "", name + "every furnishing is in the catalogue" + missing);
            bool leads = r.Portals.Count >= 3;
            foreach (RoomPortal pt in r.Portals) if (pt.To != InteriorKind.Station || pt.Variant != 1 - f) leads = false;
            Check(leads, name + "the stairs lead to the other floor (" + r.Portals.Count + ")");
        }
        Interior hall = StationInterior.Make(0), low = StationInterior.Make(1);
        Check(hall.SpotsOf("counter").Count >= 4 && hall.SpotsOf("machine").Count >= 5 && hall.SpotsOf("bench").Count >= 6 && hall.SpotsOf("cafeseat").Count >= 8 && hall.SpotsOf("lift").Count == 6, "station: the hall has ticket windows, machines, benches, a café and six lifts");
        Check(low.SpotsOf("wait0").Count >= 10 && low.SpotsOf("wait1").Count >= 10 && low.SpotsOf("lift").Count == 6 && low.DoorTo <= low.DoorFrom, "station: the platforms have places to wait at both tracks, the lifts and no way into the street");
    }

    static bool Carried(RoomPerson p) { return p.State == "ride" || p.State == "ride-to" || p.State == "stairs" || p.State == "landing" || p.State == "stairsend" || p.State == "board" || p.State == "off"; }

    static void Morning(Action<bool, string> Check)
    {
        StationBuilding b = new StationBuilding(11);
        string walk = "", jump = "", stuck = "";
        int most = 0;
        // by the person, not by a number: somebody who changes floor is a new entry there
        Dictionary<RoomPerson, double[]>[] last = { new Dictionary<RoomPerson, double[]>(), new Dictionary<RoomPerson, double[]>() };
        Dictionary<RoomPerson, double>[] since = { new Dictionary<RoomPerson, double>(), new Dictionary<RoomPerson, double>() };
        const int steps = 36000;                 // an hour in tenths of a second
        for (int k = 0; k < steps; k++)
        {
            double hour = 7.5 + k * 0.1 / 3600.0;
            b.Step(0.1, hour);
            most = Math.Max(most, b.Travellers);
            foreach (StationFloor f in b.Floors)
                foreach (RoomPerson p in f.People)
                {
                    double[] at;
                    if (last[f.Level].TryGetValue(p, out at) && at[2] == k - 1 && jump == "" && Math.Abs(at[0] - p.I) + Math.Abs(at[1] - p.J) > 1.0) jump = " " + p.State + " " + N(at[0]) + "," + N(at[1]) + " to " + N(p.I) + "," + N(p.J);
                    last[f.Level][p] = new[] { p.I, p.J, (double)k };
                    if (p.Walking && walk == "" && p.Way.Count > 1 && p.Lift == 0 && !Carried(p) && !f.Room.Walkable(p.I, p.J)) walk = " floor " + f.Level + " " + p.State + " at " + N(p.I) + "," + N(p.J);
                    if (p.Role != StationFloor.Traveller) continue;
                    if (!since[f.Level].ContainsKey(p)) since[f.Level][p] = b.Time;
                    else if (b.Time - since[f.Level][p] > 420 && stuck == "") stuck = " floor " + f.Level + " " + p.State + " at " + N(p.I) + "," + N(p.J);
                }
        }
        Check(walk == "", "station: nobody walks through a thing" + walk);
        Check(jump == "", "station: nobody jumps" + jump);
        Check(stuck == "", "station: nobody stays on a floor for ever" + stuck);
        Check(b.Tickets >= 200 && b.Gated >= 300 && b.Rode >= 250 && b.Lifted >= 40, "station: tickets, turnstiles, stairs and lifts are used (" + b.Tickets + ", " + b.Gated + ", " + b.Rode + ", " + b.Lifted + ")");
        Check(b.Boarded >= 200 && b.Alighted >= 150 && b.Home >= 120 && b.Coffees >= 15, "station: trains are boarded and left, people go home, coffee is had (" + b.Boarded + ", " + b.Alighted + ", " + b.Home + ", " + b.Coffees + ")");
        Check(most >= 20 && most <= StationBuilding.MaxTravellers + 10, "station: busy in the morning but not crowded without end (most " + most + ")");
    }

    static void Night(Action<bool, string> Check)
    {
        StationBuilding b = new StationBuilding(12);
        for (int k = 0; k < 6000; k++) b.Step(0.1, 18.0 + k * 0.1 / 3600.0);
        for (int k = 0; k < 9000; k++) b.Step(0.1, 2.0 + k * 0.1 / 3600.0);
        int staff = 0, left = 0;
        foreach (StationFloor f in b.Floors) foreach (RoomPerson p in f.People) { if (p.Role == StationFloor.Traveller) left++; else staff++; }
        Check(left + b.Elsewhere.Count == 0 && staff >= 3, "station: at night the travellers are gone and a few staff remain (" + left + " left, " + staff + " staff)");
    }
}
