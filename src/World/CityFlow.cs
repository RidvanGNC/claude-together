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
    }

    sealed class CityWalker
    {
        public int Id, Axis, Dir, Road, Side, Style;
        public double S, I, J, Walked;
        public bool Waiting;
    }

    /// <summary>
    /// The traffic of the city, simulated: cars drive along their lane, keep a distance to the car in front, stop at the stop line when their light
    /// is red (or yellow and they can still stop), wait in a queue, and drive off when it turns green; people walk along the pavements and
    /// cross a road only while the cars of that road are held by a red light. The lights alternate with a pause in which both are red.
    /// It only moves forward (<see cref="Step"/>); a new one is run for a while before it is first looked at so that the streets are busy.
    /// </summary>
    sealed class CityFlow
    {
        public const double Cycle = 22.0;                 // seconds for both ways to have their turn
        public const double GreenEnd = 6.5, YellowEnd = 8.0;
        public const double MaxSpeed = 1.7, Accel = 1.3, Comfort = 2.5, MinGap = 0.4;
        public const int FirstRoad = -2, LastRoad = 5, Roads = 8;
        public const double LaneMin = -22, LaneMax = 64;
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

        public CityFlow(int seed)
        {
            rng = new Random(seed);
            for (int k = 0; k < laneTimer.Length; k++) { laneTimer[k] = rng.NextDouble() * 6; walkTimer[k] = rng.NextDouble() * 14; }
            for (int k = 0; k < 1500; k++) Step(0.1);          // two and a half minutes of life before anybody looks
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
                        StepLane(axis, road, lane, dt);
            StepWalkers(dt);
        }

        List<CityCar> Lane(int axis, int road, int lane)
        {
            List<CityCar> list = new List<CityCar>();
            foreach (CityCar c in Cars) if (c.Axis == axis && c.Road == road && c.Lane == lane) list.Add(c);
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
                double stopGap = 99;
                double sl = dir > 0 ? 9.0 * Math.Ceiling((c.S + 1.3 - 0.05) / 9.0) - 1.3 : 9.0 * Math.Floor((c.S - 3.3 + 0.05) / 9.0) + 3.3;
                double toLine = dir > 0 ? sl - c.S : c.S - sl;
                if (toLine > -0.05)
                {
                    int light = Light(Time, axis);
                    bool canStop = toLine > c.V * c.V / (2 * Comfort) + 0.2;
                    // never drive into a junction that one cannot leave: there must be room for the whole car (and the crossing) on the other side
                    double rearAhead = 1e9, zoneExit;
                    if (dir > 0)
                    {
                        zoneExit = 9.0 * Math.Ceiling((c.S + 1.3 - 0.05) / 9.0) + 2.0;
                        if (k > 0) rearAhead = cars[k - 1].S - cars[k - 1].Len;
                    }
                    else
                    {
                        zoneExit = 9.0 * Math.Floor((c.S - 3.3 + 0.05) / 9.0);
                        if (k > 0) rearAhead = -(cars[k - 1].S + cars[k - 1].Len);
                        else if (truckLane && TruckOn && c.S > TruckS1 - 0.2) rearAhead = -TruckS1;
                    }
                    double room = dir > 0 ? rearAhead - zoneExit : rearAhead + zoneExit;
                    bool blocked = room < c.Len + 1.2;
                    if (light == 2 || (light == 1 && canStop) || blocked) stopGap = Math.Max(0, toLine - 0.05);
                }
                double allowedLead = Math.Sqrt(leadV * leadV + 2 * Comfort * Math.Max(0.0, gap - MinGap));
                double allowedStop = Math.Sqrt(2 * Comfort * stopGap);
                double target = Math.Min(MaxSpeed, Math.Min(allowedLead, allowedStop));
                double was = c.V;
                if (target > c.V) c.V = Math.Min(target, c.V + Accel * dt);
                else c.V = Math.Max(target, c.V - 3.2 * dt);
                if (stopGap < 0.03) c.V = 0;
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
            // cars leave at the far end and come in at the near end
            for (int k = cars.Count - 1; k >= 0; k--)
            {
                CityCar c = cars[k];
                if ((dir > 0 && c.S - c.Len > LaneMax) || (dir < 0 && c.S + c.Len < LaneMin)) { Cars.Remove(c); cars.RemoveAt(k); }
            }
            int ti = Index(axis, road, lane);
            laneTimer[ti] -= dt;
            if (laneTimer[ti] > 0) return;
            double entry = dir > 0 ? LaneMin - 1 : LaneMax + 1;
            bool free = true;
            foreach (CityCar c in cars) if (Math.Abs(c.S - entry) < c.Len + 3.5) free = false;
            if (!free) { laneTimer[ti] = 0.8; return; }
            laneTimer[ti] = 2.5 + rng.NextDouble() * 9.0;
            CityCar n = NewCar(axis, road, lane, dir, entry);
            Cars.Add(n);
        }

        static void Place(CityCar c)
        {
            double across = c.Road * City.P + 0.5 + c.Lane, centre = c.S - c.Dir * c.Len / 2;
            if (c.Axis == 0) { c.I = centre; c.J = across; } else { c.I = across; c.J = centre; }
        }

        CityCar NewCar(int axis, int road, int lane, int dir, double entry)
        {
            CityCar n = new CityCar();
            n.Id = nextId++;
            n.Axis = axis; n.Road = road; n.Lane = lane; n.Dir = dir;
            int roll = rng.Next(100);
            n.Kind = roll < 20 ? 0 : roll < 33 ? 1 : roll < 41 ? 7 : roll < 49 ? 8 : roll < 56 ? 9 : roll < 62 ? 10 : roll < 68 ? 2 : roll < 76 ? 3 : roll < 82 ? 6 : roll < 85 ? 4 : roll < 88 ? 11 : roll < 92 ? 12 : (roll < 97 ? 0 : 5);
            double[] lens = { 1.35, 1.2, 1.5, 1.35, 1.4, 3.0, 1.75, 1.25, 1.42, 1.5, 1.04, 1.5, 2.08 };
            n.Len = lens[n.Kind];
            n.Width = n.Kind == 5 ? 0.72 : (n.Kind == 12 ? 0.68 : 0.62);
            n.Style = rng.Next(24);
            n.S = entry;
            n.V = MaxSpeed * 0.8;
            Place(n);
            return n;
        }

        // ---------- people ----------

        void StepWalkers(double dt)
        {
            for (int axis = 0; axis < 2; axis++)
                for (int road = FirstRoad; road <= LastRoad; road++)
                    for (int side = 0; side < 2; side++)
                    {
                        int ti = (axis * Roads + (road - FirstRoad)) * 2 + side;
                        walkTimer[ti] -= dt;
                        if (walkTimer[ti] > 0) continue;
                        walkTimer[ti] = 9 + rng.NextDouble() * 24;
                        CityWalker w = new CityWalker();
                        w.Id = nextId++; w.Axis = axis; w.Road = road; w.Side = side;
                        w.Dir = rng.Next(2) == 0 ? 1 : -1;
                        w.Style = rng.Next(1 << 20);
                        w.S = w.Dir > 0 ? LaneMin : LaneMax;
                        Walkers.Add(w);
                    }
            for (int k = Walkers.Count - 1; k >= 0; k--)
            {
                CityWalker w = Walkers[k];
                double blk = Math.Floor(w.S / 9.0), rel = w.S - 9.0 * blk;                        // where in the block, and the road is the first two tiles of it
                bool inside = rel < 2.0 && rel > 0.0;
                double toRoad = w.Dir > 0 ? 9.0 - rel : rel - 2.0;                                 // the distance to the edge of the next road, in the direction of walking
                if (inside) toRoad = 99;
                double speed = inside ? CrossSpeed : WalkSpeed;
                w.Waiting = false;
                if (!inside && toRoad < 1.0)
                {
                    bool go = CrossAllowed(Time, 1 - w.Axis, 2.0 / CrossSpeed + 0.5);
                    if (!go)
                    {
                        speed = WalkSpeed * Math.Max(0.0, Math.Min(1.0, (toRoad - 0.12) / 0.8));
                        if (toRoad <= 0.15) { speed = 0; w.Waiting = true; }
                    }
                    else if (toRoad <= 0.15) speed = CrossSpeed;
                }
                w.S += w.Dir * speed * dt;
                w.Walked += speed * dt;
                double across = w.Road * City.P + (w.Side == 0 ? 2.3 : 8.7);
                if (w.Axis == 0) { w.I = w.S; w.J = across; } else { w.I = across; w.J = w.S; }
                if (w.S < LaneMin - 2 || w.S > LaneMax + 2) Walkers.RemoveAt(k);
            }
        }
    }
}
