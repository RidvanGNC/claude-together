// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    sealed class CityCar
    {
        public int Id, Axis, Dir, Road, Lane;
        public int Kind;                 // 0 saloon, 1 hatchback, 2 van, 3 taxi, 4 police, 5 bus, 6 pickup, 7 coupe, 8 SUV, 9 estate, 10 mini, 11 ambulance, 12 delivery truck
        public int Style;                // the colour
        public double S, V, Len, Width = 0.6;     // S: the front of the car along its road, V: tiles per second
        public double I, J;              // the middle of the car
        public bool Braking;
        // a car that has left its lane (turning at the coast road, driving in the car park) follows a path instead
        public bool Free, Reverse, Checked;
        public CarPath Path;
        public double PathS, Pause, Stuck;
        public int Mode;
        public Bay Bay;
        public CityCar WhyCar;
        public double WhyI, WhyJ;
        public string Why;               // what holds a free car back (for tests)
        public int Passed;               // bits of the junctions on the coast road or on the road in front of the airport where it has already decided whether to turn
        public double Dwell;             // a bus: how long it has stood at the stop in front of the airport
        public bool Served, Alighted;    // a bus: it has been at the stop; its passengers (or those of a car at the kerb of the airport) have got out
        public int Spot;                 // the kerb of the drop-off lane it drives to
        public bool OffDuty { get { return Free && (Mode >= 1 && Mode <= 5 || Mode >= 9); } }   // in the car park or on the drop-off lane (no emergency lamps there)
    }

    sealed class CityWalker
    {
        public int Id, Axis, Dir, Road, Side, Style;
        public double S, I, J, Walked;
        public bool Waiting;
        public double Alpha = 1;         // people fade in and out where a street ends in front of the airport
    }

    /// <summary>
    /// The traffic of the city, simulated: cars drive along their lane, keep a distance to the car in front, stop at the stop line when their light
    /// is red (or yellow and they can still stop), wait in a queue, and drive off when it turns green; people walk along the pavements and
    /// cross a road only while the cars of that road are held by a red light. The lights alternate with a pause in which both are red.
    /// It only moves forward (<see cref="Step"/>); a new one is run for a while before it is first looked at so that the streets are busy.
    /// </summary>
    sealed partial class CityFlow
    {
        public const double Cycle = 22.0;                 // seconds for both ways to have their turn
        public const double GreenEnd = 6.5, YellowEnd = 8.0;
        public const double MaxSpeed = 1.7, Accel = 1.3, Comfort = 2.5, MinGap = 0.4;
        public const int FirstRoad = -6, LastRoad = 6, Roads = 13;
        /// <summary>Where the lanes of a street begin and end (axis 0 runs along i, axis 1 along j).</summary>
        public static double Lo(int axis) { return axis == 0 ? CityMap.IMin - 2 : CityMap.JMin - 2; }          // the lanes begin and end inside the tunnels at the edge of the map
        public static double Hi(int axis) { return axis == 0 ? CityMap.IMax + 3 : 47; }
        /// <summary>Where people walk on a street: the same, but along j they go on to the boardwalk.</summary>
        public static double WalkHi(int axis) { return axis == 0 ? CityMap.IMax + 2 : 56; }
        /// <summary>People come out of the clouds at the edge of the map.</summary>
        public static double WalkLo(int axis) { return axis == 0 ? CityMap.IMin - 1 : CityMap.JMin - 1; }
        /// <summary>Where the people of a street that ends in front of the airport come and go: the pavement beside the forecourt.</summary>
        public const double WalkNorthEnd = Forecourt.J1 - 0.5;
        /// <summary>True for a street that carries cars and exists in this map (the others are walks, or not there).</summary>
        /// <summary>Would this walker be on a fenced ground at the place s along its street?</summary>
        static bool Fenced(CityWalker w, double s)
        {
            double across = w.Axis == 0 ? w.J : w.I;
            if (across == 0) across = w.Road * City.P + (CityMap.IsCarLine(w.Axis, w.Road) ? (w.Side == 0 ? 2.3 : 8.7) : 0.5 + w.Side);          // not placed yet
            return w.Axis == 0 ? Campus.Inside(s, across) : Campus.Inside(across, s);
        }

        public static bool Active(int axis, int road) { return CityMap.IsCarLine(axis, road) && road >= (axis == 0 ? Forecourt.RoadK : CityMap.MinKI) && road <= (axis == 0 ? CityMap.CoastK : CityMap.BiMax); }
        public const double WalkSpeed = 0.55, CrossSpeed = 0.85;

        public double Time;
        public readonly List<CityCar> Cars = new List<CityCar>();
        public readonly List<CityWalker> Walkers = new List<CityWalker>();
        // the garbage truck, when it stands in the lane in front of our office, is an obstacle there (in tiles along i)
        public bool TruckOn;
        public double TruckS0, TruckS1;

        readonly Random rng;
        readonly double[] laneTimer = new double[2 * Roads * 2], walkTimer = new double[2 * Roads * 2];
        int nextId = 1;

        /// <summary>How many tenths of a second of life are still to be run before the streets are busy (see <see cref="WarmUp"/>).</summary>
        public int WarmLeft;

        public CityFlow(int seed) : this(seed, 3000) { }

        /// <summary>
        /// A city with traffic. The streets are busy only after a few minutes of life; <paramref name="warm"/> tenths of a second of it are run at once (the rest,
        /// <see cref="WarmLeft"/>, can be run later in small pieces with <see cref="WarmUp"/>, so that a window does not wait for them).
        /// </summary>
        public CityFlow(int seed, int warm)
        {
            rng = new Random(seed);
            for (int k = 0; k < laneTimer.Length; k++) { laneTimer[k] = rng.NextDouble() * 6; walkTimer[k] = rng.NextDouble() * 14; }
            Beach = new BeachLife(seed);
            WarmLeft = 3000;
            WarmUp(warm);
        }

        /// <summary>Runs some of the life that is still to be run before the city is first looked at.</summary>
        public void WarmUp(int steps)
        {
            while (steps-- > 0 && WarmLeft > 0) { Step(0.1); WarmLeft--; }
        }


        // ---------- the strips of the streets (the main avenue is wider than the others) ----------

        /// <summary>The main avenue is the street along i with index 2: it takes the rows j = 17 to 20 (two lanes for cars and, between them, the tracks of the tram).</summary>
        public const int AvenueK = 2;
        public const double AvenueJ0 = 17, AvenueJ1 = 21;

        /// <summary>Where the middle of a lane is across its street (j for the streets along i, i for the streets along j).</summary>
        public static double LaneAcross(int axis, int road, int lane)
        {
            if (axis == 0 && road == AvenueK) return AvenueJ0 + 0.5 + lane * 3.0;
            if (axis == 1 && road == TramStreet) return TramStripA + 0.5 + lane * 3.0;                // as wide as the avenue: a lane for cars, the two tracks of the tram, a lane
            return road * City.P + 0.5 + lane;
        }

        /// <summary>Where the strip of the street k lies (the junction) when one travels along the other axis: the streets along i are crossed when travelling along j.</summary>
        public static void StripOf(int travelAxis, int k, out double a, out double b)
        {
            if (travelAxis == 1 && k == AvenueK) { a = AvenueJ0; b = AvenueJ1; }
            else if (travelAxis == 0 && k == TramStreet) { a = TramStripA; b = TramStripB; }
            else { a = k * City.P; b = a + 2; }
        }

        /// <summary>The strip a position is in (true) or the nearest strip ahead (false) in the direction of travel: its street, its edges.</summary>
        public static bool StripNear(int travelAxis, double s, int dir, out int k, out double a, out double b)
        {
            int k0 = (int)Math.Floor(s / City.P);
            k = k0; a = b = 0;
            for (int q = k0 - 1; q <= k0 + 2; q++)
            {
                double qa, qb; StripOf(travelAxis, q, out qa, out qb);
                if (s >= qa && s < qb) { k = q; a = qa; b = qb; return true; }
            }
            double best = 1e9;
            for (int q = k0 - 2; q <= k0 + 3; q++)
            {
                double qa, qb; StripOf(travelAxis, q, out qa, out qb);
                double d = dir > 0 ? qa - s : s - qb;
                if (d >= -1e-9 && d < best) { best = d; k = q; a = qa; b = qb; }
            }
            return false;
        }

        /// <summary>The next junction ahead of a car: where it must stop (its front) and where the room it needs behind the junction begins.</summary>
        static void NextJunction(int axis, double s, int dir, out double stopLine, out double zoneExit)
        {
            if (dir > 0)
            {
                for (int q = (int)Math.Floor(s / City.P) - 2; q <= (int)Math.Floor(s / City.P) + 4; q++)
                {
                    double a, b; StripOf(axis, q, out a, out b);
                    if (a - 1.3 >= s - 0.05) { stopLine = a - 1.3; zoneExit = b + 1.1; return; }
                }
            }
            else
            {
                for (int q = (int)Math.Floor(s / City.P) + 3; q >= (int)Math.Floor(s / City.P) - 4; q--)
                {
                    double a, b; StripOf(axis, q, out a, out b);
                    if (b + 1.3 <= s + 0.05) { stopLine = b + 1.3; zoneExit = a - 1.1; return; }
                }
            }
            stopLine = dir > 0 ? 1e9 : -1e9; zoneExit = stopLine;
        }

        // ---------- the lights ----------

        /// <summary>The phase (0 to Cycle) of the light for traffic along an axis (0 along i, 1 along j).</summary>
        public static double Phase(double t, int axis)
        {
            double c = t - Math.Floor(t / Cycle) * Cycle;
            if (axis == 1) c = (c + Cycle / 2) % Cycle;
            return c;
        }

        /// <summary>0 green, 1 yellow, 2 red.</summary>
        public static int Light(double t, int axis)
        {
            double c = Phase(t, axis);
            return c < GreenEnd ? 0 : (c < YellowEnd ? 1 : 2);
        }

        /// <summary>True when cars on the road along an axis are held and their junction has cleared, for at least <paramref name="need"/> more seconds: a person can cross it.</summary>
        public static bool CrossAllowed(double t, int carAxis, double need)
        {
            double c = Phase(t, carAxis);
            return c >= YellowEnd + 3.4 && c + need <= Cycle - 0.6;
        }

        public static int LaneDir(int axis, int lane) { return axis == 0 ? (lane == 0 ? -1 : 1) : (lane == 0 ? 1 : -1); }

        static int Index(int axis, int road, int lane) { return (axis * Roads + (road - FirstRoad)) * 2 + lane; }

        // ---------- stepping ----------

        /// <summary>Lets time pass in small steps.</summary>
        public void Advance(double seconds)
        {
            while (seconds > 1e-9) { double d = Math.Min(0.1, seconds); Step(d); seconds -= d; }
        }

        public void Step(double dt)
        {
            Time += dt;
            for (int axis = 0; axis < 2; axis++)
                for (int road = FirstRoad; road <= LastRoad; road++)
                    for (int lane = 0; lane < 2; lane++)
                        if (Active(axis, road)) StepLane(axis, road, lane, dt);
            StepWalkers(dt);
            StepFree(dt);
            StepTrams(dt);
            Beach.Step(dt);
        }

        List<CityCar> Lane(int axis, int road, int lane)
        {
            List<CityCar> list = new List<CityCar>();
            foreach (CityCar c in Cars) if (!c.Free && c.Axis == axis && c.Road == road && c.Lane == lane) list.Add(c);
            return list;
        }

        void StepLane(int axis, int road, int lane, double dt)
        {
            int dir = LaneDir(axis, lane);
            List<CityCar> cars = Lane(axis, road, lane);
            cars.Sort(delegate(CityCar a, CityCar b) { return dir > 0 ? b.S.CompareTo(a.S) : a.S.CompareTo(b.S); });      // the car in front first
            bool truckLane = axis == 0 && road == 2 && lane == 0;
            if (truckLane && TruckOn) cars.RemoveAll(delegate(CityCar c) { if (c.S + c.Len > TruckS0 - 0.5 && c.S - c.Len < TruckS1 + 0.5) { Cars.Remove(c); return true; } return false; });
            for (int k = 0; k < cars.Count; k++)
            {
                CityCar c = cars[k];
                double gap = 99, leadV = MaxSpeed;
                if (k > 0)
                {
                    CityCar lead = cars[k - 1];
                    gap = dir > 0 ? (lead.S - lead.Len) - c.S : c.S - (lead.S + lead.Len);
                    leadV = lead.V;
                }
                else if (truckLane && TruckOn && c.S > TruckS1 - 0.2) { gap = c.S - TruckS1; leadV = 0; }
                double laneGap = gap;
                FreeLead(c, axis, road, lane, dir, ref gap, ref leadV);              // a car that has left its lane but is still in this one (turning, merging) is in front of the cars behind it
                bool behindTurner = (road == Forecourt.RoadK || axis == 1 && EndsAtAirport(road)) && gap < laneGap;
                double stopGap = 99;
                double sl, zoneExit;
                NextJunction(axis, c.S, dir, out sl, out zoneExit);
                double toLine = dir > 0 ? sl - c.S : c.S - sl;
                if (toLine > -0.05)
                {
                    int light = Light(Time, axis);
                    bool avenueAhead = (axis == 1 && (Math.Abs(sl - (AvenueJ0 - 1.3)) < 1e-6 || Math.Abs(sl - (AvenueJ1 + 1.3)) < 1e-6)) || (axis == 0 && (Math.Abs(sl - (TramStripA - 1.3)) < 1e-6 || Math.Abs(sl - (TramStripB + 1.3)) < 1e-6));        // the avenue and the tram street are wide: it takes longer to cross
                    if (avenueAhead && light == 0 && Phase(Time, axis) > GreenEnd - 1.4) light = 1;
                    bool canStop = toLine > c.V * c.V / (2 * Comfort) + (avenueAhead ? -0.04 : 0.2);
                    // never drive into a junction that one cannot leave: there must be room for the whole car (and the crossing) on the other side
                    double rearAhead = 1e9;
                    if (dir > 0)
                    {
                        if (k > 0) rearAhead = cars[k - 1].S - cars[k - 1].Len;
                    }
                    else
                    {
                        if (k > 0) rearAhead = -(cars[k - 1].S + cars[k - 1].Len);
                        else if (truckLane && TruckOn && c.S > TruckS1 - 0.2) rearAhead = -TruckS1;
                    }
                    double fr = FreeRear(c, axis, road, lane, dir);                                       // a car on a path in front of it counts too
                    if (fr < 1e8) rearAhead = dir > 0 ? Math.Min(rearAhead, fr) : Math.Min(rearAhead, -fr);
                    double room = dir > 0 ? rearAhead - zoneExit : rearAhead + zoneExit;
                    bool blocked = room < c.Len + 1.2;
                    // on the road in front of the airport the cars from the north land just behind the junction: while one waits there, a queue further on must not reach back to where it
                    // comes down, or it would wait for ever
                    int mAhead = (int)Math.Round((sl + 1.3) / City.P);
                    if (axis == 0 && road == Forecourt.RoadK && lane == 1 && room < c.Len + 1.2 + TurnLanding && NorthWaiting(mAhead)) blocked = true;
                    bool coastBlock = false;
                    bool tramBlock = axis == 0 && road == AvenueK && lane == 0 && Math.Abs(sl - (TramStripB + 1.3)) < 1e-6 && TramTurning();         // the tram turns across this lane
                    bool turnsHere = axis == 1 && lane == 1 && EndsAtAirport(road) && Math.Abs(sl - NorthLine) < 1e-6;               // it turns right here: it waits for green and for room round the corner
                    if (turnsHere) blocked = !NorthTurnClear(c);
                    if (axis == 1 && road == TramStreet && lane == 0 && Math.Abs(sl - (AvenueJ0 - 1.3)) < 1e-6 && TramComingDown()) tramBlock = true;      // the tram turns across this lane
                    if (light == 2 || (light == 1 && canStop) || blocked || coastBlock || tramBlock) stopGap = Math.Max(0, toLine - 0.05);
                }
                if (axis == 0 && road == Forecourt.RoadK && lane == 0) stopGap = Math.Min(stopGap, BusStopGap(c, dt));
                double allowedLead = Math.Sqrt(leadV * leadV + 2 * Comfort * Math.Max(0.0, gap - MinGap));
                double allowedStop = Math.Sqrt(2 * Comfort * stopGap);
                double target = Math.Min(MaxSpeed, Math.Min(allowedLead, allowedStop));
                double was = c.V;
                if (target > c.V) c.V = Math.Min(target, c.V + Accel * dt);
                else c.V = Math.Max(target, c.V - 3.2 * dt);
                if (stopGap < 0.03) c.V = 0;
                if (behindTurner && c.V * dt > Math.Max(0.0, gap - 0.02)) c.V = Math.Max(0.0, gap - 0.02) / dt;      // a turner may stop short: never into it
                c.Braking = c.V < was - 0.5 * dt || c.V < 0.05;
                c.S += dir * c.V * dt;
                if (k > 0)                                                                   // never into the car in front
                {
                    CityCar lead = cars[k - 1];
                    double minS = dir > 0 ? lead.S - lead.Len - 0.05 : 0, maxS = dir > 0 ? 0 : lead.S + lead.Len + 0.05;
                    if (dir > 0 && c.S > minS) { c.S = minS; c.V = Math.Min(c.V, lead.V); }
                    if (dir < 0 && c.S < maxS) { c.S = maxS; c.V = Math.Min(c.V, lead.V); }
                }
                Place(c);
            }
            if (axis == 1) { ConvertAtCoast(axis, road, lane, cars); if (lane == 1 && EndsAtAirport(road)) ConvertNorth(road, cars); }
            else if (road == CityMap.CoastK && lane == 1) ConvertAtPark(cars);
            else if (road == Forecourt.RoadK && lane == 1) ConvertSouth(cars);
            else if (road == Forecourt.RoadK && lane == 0) ConvertDrop(cars);
            // cars leave at the far end and come in at the near end
            for (int k = cars.Count - 1; k >= 0; k--)
            {
                CityCar c = cars[k];
                if ((dir > 0 && c.S - c.Len > Hi(axis)) || (dir < 0 && c.S + c.Len < Lo(axis))) { Cars.Remove(c); cars.RemoveAt(k); }
            }
            if (axis == 1 && lane == 1) return;                                       // the streets end in the coast road: their cars come from it
            if (axis == 1 && EndsAtAirport(road)) return;                             // and in the road in front of the airport: their cars turn into them from there
            bool busLane = axis == 0 && road == Forecourt.RoadK && lane == 0;
            if (busLane) busTimer -= dt;
            int ti = Index(axis, road, lane);
            laneTimer[ti] -= dt;
            if (laneTimer[ti] > 0) return;
            double entry = dir > 0 ? Lo(axis) - 1 : Hi(axis) + 1;
            bool free = true;
            foreach (CityCar c in cars) if (Math.Abs(c.S - entry) < c.Len + 3.5) free = false;
            double across = LaneAcross(axis, road, lane);
            foreach (CityCar o in Cars) if (o.Free && Math.Abs((axis == 0 ? o.J : o.I) - across) < 1.6 && Math.Abs((axis == 0 ? o.I : o.J) - entry) < o.Len + 3.5) free = false;     // nor onto a car that turns there
            if (!free) { laneTimer[ti] = 0.8; return; }
            laneTimer[ti] = (2.5 + rng.NextDouble() * 9.0) * (axis == 0 && road == CityMap.CoastK ? 2.4 : 1.0);       // the coast road is quieter than the streets of the city
            CityCar n = NewCar(axis, road, lane, dir, entry);
            if (busLane && busTimer <= 0) { MakeBus(n); busTimer = 30 + rng.NextDouble() * 35; }
            Cars.Add(n);
        }

        static void Place(CityCar c)
        {
            double across = LaneAcross(c.Axis, c.Road, c.Lane), centre = c.S - c.Dir * c.Len / 2;
            if (c.Axis == 0) { c.I = centre; c.J = across; } else { c.I = across; c.J = centre; }
        }

        CityCar NewCar(int axis, int road, int lane, int dir, double entry)
        {
            CityCar n = new CityCar();
            n.Id = nextId++;
            n.Axis = axis; n.Road = road; n.Lane = lane; n.Dir = dir;
            int roll = rng.Next(100);
            n.Kind = roll < 20 ? 0 : roll < 33 ? 1 : roll < 41 ? 7 : roll < 49 ? 8 : roll < 56 ? 9 : roll < 62 ? 10 : roll < 68 ? 2 : roll < 76 ? 3 : roll < 82 ? 6 : roll < 85 ? 4 : roll < 88 ? 11 : roll < 92 ? 12 : (roll < 97 ? 0 : 5);
            if (axis == 1 && lane == 0 && (n.Kind == 5 || n.Kind == 12)) n.Kind = 0;          // buses and trucks cannot turn at the coast road: none on the streets that end there
            SetKind(n, n.Kind);
            n.Style = rng.Next(24);
            n.S = entry;
            n.V = MaxSpeed * 0.8;
            Place(n);
            return n;
        }

        static void SetKind(CityCar n, int kind)
        {
            double[] lens = { 1.35, 1.2, 1.5, 1.35, 1.4, 3.0, 1.75, 1.25, 1.42, 1.5, 1.04, 1.5, 2.08 };
            n.Kind = kind; n.Len = lens[kind];
            n.Width = kind == 5 ? 0.72 : (kind == 12 ? 0.68 : 0.62);
        }

        void MakeBus(CityCar n) { SetKind(n, 5); Place(n); }

        // ---------- people ----------

        /// <summary>
        /// A car that is where the person would step next, or just about to be (a car in motion claims a little space in front of it): the person waits,
        /// unless the car is itself waiting for people (people go first, so never both wait).
        /// </summary>
        bool CarInTheWay(CityWalker w, double step)
        {
            double ni = w.Axis == 0 ? w.S + w.Dir * (step + 0.35) : w.I, nj = w.Axis == 0 ? w.J : w.S + w.Dir * (step + 0.35);
            foreach (CityCar o in Cars)
            {
                if (!o.Free)
                {
                    if (o.V > 0.05) continue;                                                              // a car of a lane that stands where one would step: the person waits for it to go
                    double lw = o.Axis == 0 ? o.Len / 2 : o.Width / 2, ld = o.Axis == 0 ? o.Width / 2 : o.Len / 2;
                    if (Math.Abs(ni - o.I) < lw + 0.2 && Math.Abs(nj - o.J) < ld + 0.2) return true;
                    continue;
                }
                double hw = o.Axis == 0 ? o.Len / 2 : o.Width / 2, hd = o.Axis == 0 ? o.Width / 2 : o.Len / 2;
                double mh = o.Reverse ? -o.Dir : o.Dir, hx = o.Axis == 0 ? mh : 0, hy = o.Axis == 0 ? 0 : mh;
                double ahead = (ni - o.I) * hx + (nj - o.J) * hy;
                if ((o.Why == "walker" || o.Why == "person") && o.V < 0.05) continue;                    // it waits for people: they go first, so that never both wait for each other
                double ex = o.V > 0.05 ? 0.8 : 0.0;                                                        // a car that moves claims the space in front of it
                double i0 = o.I - hw - 0.2 - (hx < 0 ? ex : 0), i1 = o.I + hw + 0.2 + (hx > 0 ? ex : 0), j0 = o.J - hd - 0.2 - (hy < 0 ? ex : 0), j1 = o.J + hd + 0.2 + (hy > 0 ? ex : 0);
                if (ni > i0 && ni < i1 && nj > j0 && nj < j1) return true;
            }
            return false;
        }

        /// <summary>Cars that are on a path (turning, merging, backing out) but overlap this lane count as cars in front of the car: it keeps its distance to them.</summary>
        void FreeLead(CityCar c, int axis, int road, int lane, int dir, ref double gap, ref double leadV)
        {
            double across = LaneAcross(axis, road, lane);
            foreach (CityCar o in Cars)
            {
                if (!o.Free) continue;
                double oa = axis == 0 ? o.J : o.I, oal = axis == 0 ? o.I : o.J;                                  // across and along the lane
                double ha = Math.Max(o.Len, o.Width) / 2, hl = ha;                                              // a car that turns is counted as a square, so that nothing jumps when its picture turns
                bool coming = TurnsInto(o, axis, road, lane);                                                  // a car turning into this lane counts from the start
                if (!coming && Math.Abs(oa - across) > Math.Min(ha, 1.2) + c.Width / 2 + 0.45) continue;          // a little early: the cars behind brake before the car is in their lane
                if (!coming && Turning(o) && !ReachesLane(o, axis, across, c.Width)) continue;      // a right turn keeps to its corner: the lane beside it drives on
                double g2 = dir > 0 ? (oal - hl) - c.S : c.S - (oal + hl);
                if (g2 < -0.05 || g2 >= gap) continue;
                gap = g2; leadV = (Turning(o) || o.Mode == MMerge) && o.Axis != axis ? 0 : o.V;          // a car still turning the corner does not move along the lane
            }
        }

        /// <summary>The rear (along the lane) of the nearest car on a path that overlaps this lane in front of the car; 1e9 when there is none.</summary>
        double FreeRear(CityCar c, int axis, int road, int lane, int dir)
        {
            double across = LaneAcross(axis, road, lane), best = 1e9;
            foreach (CityCar o in Cars)
            {
                if (!o.Free) continue;
                double oa = axis == 0 ? o.J : o.I, oal = axis == 0 ? o.I : o.J, h = Math.Max(o.Len, o.Width) / 2;
                bool coming = TurnsInto(o, axis, road, lane);
                if (!coming && Math.Abs(oa - across) > Math.Min(h, 1.2) + c.Width / 2 + 0.45) continue;
                if (!coming && Turning(o) && !ReachesLane(o, axis, across, c.Width)) continue;
                double rear = dir > 0 ? oal - h : oal + h;
                if (dir > 0 ? rear < c.S - 0.05 : rear > c.S + 0.05) continue;
                best = dir > 0 ? Math.Min(best, rear) : Math.Min(best, rear);
            }
            return best;
        }

        void StepWalkers(double dt)
        {
            for (int axis = 0; axis < 2; axis++)
                for (int road = FirstRoad; road <= LastRoad; road++)
                    for (int side = 0; side < 2; side++)
                    {
                        int ti = (axis * Roads + (road - FirstRoad)) * 2 + side;
                        if (road > (axis == 0 ? CityMap.CoastK : CityMap.BiMax) || road < (axis == 0 ? Forecourt.Bj : CityMap.MinKI)) continue;
                        if (axis == 0 && road == Forecourt.Bj && side == 0) continue;        // the pavement along the wall is for those who go to the airport (see the commuters)
                        if (axis == 0 && road == CityMap.CoastK && side == 1) continue;       // the coast road has a pavement on the city side only; the other side is the car park
                        walkTimer[ti] -= dt;
                        if (walkTimer[ti] > 0) continue;
                        walkTimer[ti] = 9 + rng.NextDouble() * 24;
                        CityWalker w = new CityWalker();
                        w.Id = nextId++; w.Axis = axis; w.Road = road; w.Side = side;
                        w.Dir = rng.Next(2) == 0 ? 1 : -1;
                        w.Style = rng.Next(1 << 20);
                        bool short_ = axis == 1 && EndsAtAirport(road);
                        w.S = w.Dir > 0 ? (short_ ? WalkNorthEnd : WalkLo(axis)) : WalkHi(axis);
                        if (short_ && w.Dir > 0) w.Alpha = 0;
                        Walkers.Add(w);
                    }
            for (int k = Walkers.Count - 1; k >= 0; k--)
            {
                CityWalker w = Walkers[k];
                if (Fenced(w, w.S)) { Walkers.RemoveAt(k); continue; }                  // came into being behind a fence: not seen
                int crossRoad; double sa, sb;
                bool inside = StripNear(w.Axis, w.S, w.Dir, out crossRoad, out sa, out sb);     // inside a street that it crosses, or the next street ahead
                double toRoad = inside ? 99 : (w.Dir > 0 ? sa - w.S : w.S - sb);                  // the distance to the edge of the next street, in the direction of walking
                double speed = inside ? CrossSpeed : WalkSpeed;
                w.Waiting = false;
                if (!inside && toRoad < 1.0)
                {
                    bool nothing = w.Axis == 0 && w.Road == Forecourt.Bj && crossRoad != TramStreet && EndsAtAirport(crossRoad);         // no street goes on beyond the road there, only the tram
                    bool go = nothing || !CityMap.IsCarLine(1 - w.Axis, crossRoad) || CrossAllowed(Time, 1 - w.Axis, (sb - sa) / CrossSpeed + 1.2);
                    if (!go)
                    {
                        speed = WalkSpeed * Math.Max(0.0, Math.Min(1.0, (toRoad - 0.12) / 0.8));
                        if (toRoad <= 0.15) { speed = 0; w.Waiting = true; }
                    }
                    else if (toRoad <= 0.15) speed = CrossSpeed;
                }
                if (speed > 0 && CarInTheWay(w, speed * dt)) { speed = 0; w.Waiting = true; }
                // nobody walks into a fenced ground: one turns back before the street in front of it (or at the fence)
                if (!inside && toRoad < 1.0 && Fenced(w, w.Dir > 0 ? sb + 1.2 : sa - 1.2)) { w.Dir = -w.Dir; continue; }
                if (Fenced(w, w.S + w.Dir * 0.4)) { w.Dir = -w.Dir; continue; }
                w.S += w.Dir * speed * dt;
                w.Walked += speed * dt;
                double across = w.Road * City.P + (CityMap.IsCarLine(w.Axis, w.Road) ? (w.Side == 0 ? 2.3 : 8.7) : 0.5 + w.Side);
                if (w.Axis == 0 && w.Road == Forecourt.Bj) across = Forecourt.J1 - 0.4;                              // the pavement of the road in front of the airport
                if (w.Axis == 0 && w.Road == AvenueK - 1 && w.Side == 1) across = AvenueJ0 - 0.5;                    // the pavements of the avenue are the rows beside it
                if (w.Axis == 0 && w.Road == AvenueK && w.Side == 0) across = AvenueJ1 + 0.5;
                if (w.Axis == 1 && CityMap.IsCarLine(1, w.Road) && ((w.Road == TramStreet - 1 && w.Side == 1) || (w.Road == TramStreet && w.Side == 0)))      // the pavements of the tram street are the columns beside it (and go back to the usual ones at the coast, where the car park is); a walk keeps to itself
                {
                    double beside = w.Road == TramStreet ? TramStripB + 0.5 : TramStripA - 0.5, t = Math.Max(0.0, Math.Min(1.0, (w.S - (CityMap.PavJ - 3.0)) / 2.5));
                    across = beside * (1 - t) + across * t;
                }
                if (w.Axis == 0) { w.I = w.S; w.J = across; } else { w.I = across; w.J = w.S; }
                bool ends = w.Axis == 1 && EndsAtAirport(w.Road);
                if (ends) w.Alpha = Math.Max(0, Math.Min(1, (w.S - WalkNorthEnd) / 0.6));
                if (ends && w.Dir < 0 && w.S <= WalkNorthEnd + 0.02) { Walkers.RemoveAt(k); continue; }
                if (w.S < WalkLo(w.Axis) - 2 || w.S > WalkHi(w.Axis) + 2) Walkers.RemoveAt(k);
            }
        }
    }
}
