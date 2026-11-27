// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The road in front of the airport. The streets along j end there. A car that comes north turns right into the road and drives away to the east; cars of the eastbound lane turn
    // right into the streets and drive south. On the other lane, beside the forecourt, the buses stop to let people out and take people in, and some cars turn into the drop-off lane in
    // front of the lobby: they stop at the kerb, somebody gets out, and they drive back to the road. Nothing drives into the airport.
    sealed partial class CityFlow
    {
        const int MTurnN = 7, MTurnS = 8, MDropIn = 9, MDropStop = 10, MDropOut = 11, MDropWait = 12, MDropMerge = 13;
        const int DropDecided = 1 << 30;                       // a bit of CityCar.Passed: it has decided whether to turn into the drop-off lane
        public const double BusDwell = 9.0;

        double busTimer = 12;

        /// <summary>True for a street along j that ends in the road in front of the airport (the street at the river goes on to the north).</summary>
        public static bool EndsAtAirport(int m) { return m * City.P >= Airport.I0 && m * City.P < Airport.I1; }

        /// <summary>The middle of the eastbound and westbound lanes of the road in front of the airport.</summary>
        static double FrontEast { get { return LaneAcross(0, Forecourt.RoadK, 1); } }

        /// <summary>
        /// True for the lane a car on its way round a corner is turning into (also one that comes out of the car park): it counts as in that lane from the start, so that the cars behind
        /// wait before the junction instead of in it.
        /// </summary>
        static bool TurnsInto(CityCar o, int axis, int road, int lane)
        {
            if (o.Mode == MMerge) return axis == 0 && road == CityMap.CoastK && lane == 1;
            if (o.Mode == MDropMerge) return axis == 0 && road == Forecourt.RoadK && lane == 0;
            if (o.Mode == MTurnN) return axis == 0 && road == Forecourt.RoadK && lane == 1;
            return o.Mode == MTurnS && axis == 1 && road == o.Road && lane == 0;
        }

        /// <summary>How much further than usual (tiles) the room behind a junction must reach for an eastbound car: where the cars turning out of the north street come down.</summary>
        const double TurnLanding = 2.0;

        /// <summary>Does a car stand at the end of north street m, waiting to turn into the road in front of the airport?</summary>
        bool NorthWaiting(int m)
        {
            if (!EndsAtAirport(m) || !Active(1, m)) return false;
            foreach (CityCar o in Cars) if (!o.Free && o.Axis == 1 && o.Road == m && o.Lane == 1 && o.V < 0.05 && Math.Abs(o.S - NorthLine) < 0.3) return true;
            return false;
        }

        static bool Turning(CityCar o) { return o.Mode == MTurnN || o.Mode == MTurnS || o.Mode == MDropIn || o.Mode == MDropMerge; }

        /// <summary>True when the body of a turning car reaches into a lane (across: where the middle of that lane lies, width: of the cars there).</summary>
        static bool ReachesLane(CityCar o, int axis, double across, double width)
        {
            double reach = (o.Axis == axis ? o.Width : o.Len) / 2;
            return Math.Abs((axis == 0 ? o.J : o.I) - across) <= reach + width / 2 + 0.15;
        }

        /// <summary>True for a car of the lane the turning car is on its way into, ahead of it.</summary>
        static bool InTurnTarget(CityCar turner, CityCar o)
        {
            if (turner.Mode == MTurnN) return o.Axis == 0 && o.Road == Forecourt.RoadK && o.Lane == 1 && o.I > turner.I;
            if (turner.Mode == MDropMerge) return o.Axis == 0 && o.Road == Forecourt.RoadK && o.Lane == 0 && o.I < turner.I;
            return o.Axis == 1 && o.Road == turner.Road && o.Lane == 0 && o.J > turner.J;
        }

        /// <summary>Is the eastbound lane free where a car that turns right out of street m would come into it?</summary>
        bool NorthTurnClear(CityCar c)
        {
            double a, b; StripOf(0, c.Road, out a, out b);
            double x = LaneAcross(1, c.Road, 1), from = a - 1.28, to = x + 1.7 + c.Len + 0.4;    // from the stop line of that lane (a car already in the junction counts) to where the turn ends
            foreach (CityCar o in Cars)
            {
                if (o == c) continue;
                if (o.Free)
                {
                    if (o.Mode == MDropMerge && o.I > from - 1.0 && o.I < x + 8.0) return false;          // a car that comes out of the drop-off lane beside it: let it get away first
                    if (Math.Abs(o.J - FrontEast) < 2.6 && o.I > from - 1.2 && o.I < to + 1.0) return false;
                    continue;
                }
                if (o.Axis == 0 && o.Road == Forecourt.RoadK && o.Lane == 1 && o.S > from && o.S - o.Len < to) return false;
            }
            return true;
        }

        /// <summary>Is the first stretch of the southbound lane of street m free for a car that turns into it?</summary>
        bool SouthTurnClear(CityCar c, int m)
        {
            double x = LaneAcross(1, m, 0), from = FrontEast - 1.5, to = FrontEast + 2.3 + c.Len + 0.4;     // to where the turn ends: a queue further on is not in the way
            foreach (CityCar o in Cars)
            {
                if (o == c) continue;
                if (o.Free) { if (Math.Abs(o.I - x) < 2.4 && o.J > from - 1.0 && o.J < to) return false; continue; }
                if (o.Axis == 1 && o.Road == m && o.Lane == 0 && o.S > from && o.S - o.Len < to) return false;
            }
            return true;
        }

        /// <summary>The line before the road in front of the airport for a car that comes north.</summary>
        static double NorthLine { get { double a, b; StripOf(1, Forecourt.RoadK, out a, out b); return b + 1.3; } }

        /// <summary>The northbound cars of a street that ends at the airport turn right into the road when they reach it on green and there is room.</summary>
        void ConvertNorth(int road, List<CityCar> cars)
        {
            for (int k = cars.Count - 1; k >= 0; k--)
            {
                CityCar c = cars[k];
                if (c.S - NorthLine > 0.12 || c.S - NorthLine < -0.6) continue;
                int light = Light(Time, 1);
                if (light == 2 || !NorthTurnClear(c)) continue;
                double x = LaneAcross(1, road, 1);
                c.Path = new CarPath(0.9, new[] { x, c.J, x, FrontEast, x + 1.7 + c.Len / 2, FrontEast });
                c.Mode = MTurnN;
                LeaveLane(c, cars);
                PlaceOnPath(c);
            }
        }

        /// <summary>A car of the eastbound lane that comes to a street running south may turn into it (decided once at every street, on green).</summary>
        void ConvertSouth(List<CityCar> cars)
        {
            for (int k = cars.Count - 1; k >= 0; k--)
            {
                CityCar c = cars[k];
                for (int m = CityMap.MinKI; m <= CityMap.BiMax; m++)
                {
                    if (!EndsAtAirport(m) || !Active(1, m)) continue;
                    double a, b; StripOf(0, m, out a, out b);
                    double past = c.S - (a - 1.3);
                    if (past < -0.1 || past > 0.35) continue;
                    int bit = 1 << (m - CityMap.MinKI);
                    if ((c.Passed & bit) != 0 || Light(Time, 0) != 0) break;
                    c.Passed |= bit;
                    if (c.Kind == 5 || c.Kind == 12) break;                                      // buses and trucks cannot turn at the other end of the street
                    if (rng.NextDouble() > 0.45 || !SouthTurnClear(c, m)) break;
                    double x = LaneAcross(1, m, 0);
                    c.Path = new CarPath(0.9, new[] { c.I, FrontEast, x, FrontEast, x, FrontEast + 2.3 + c.Len / 2 });
                    c.Mode = MTurnS; c.Road = m;
                    LeaveLane(c, cars);
                    PlaceOnPath(c);
                    break;
                }
            }
        }

        /// <summary>A bus of the lane beside the forecourt that has not stopped yet: the room it has before the stop (it stands there a while, then drives on).</summary>
        double BusStopGap(CityCar c, double dt)
        {
            if (c.Kind != 5 || c.Served) return 99;
            double toStop = c.S - (Forecourt.BusStopI - c.Len / 2);                                // it runs towards -i: its front
            if (toStop < -0.35) { c.Served = true; return 99; }
            if (toStop < 0.06 && c.V < 0.08)
            {
                c.Dwell += dt;
                if (c.Dwell >= BusDwell) { c.Served = true; return 99; }
                return 0;
            }
            return Math.Max(0, toStop);
        }

        // ---------- the drop-off lane in front of the lobby ----------

        static bool OnDropLane(CityCar o) { return o.Free && o.Mode >= MDropIn && o.Mode <= MDropWait; }

        /// <summary>
        /// The kerb a car that comes in now would stop at: the westmost one that is free and east of every car already there (nobody passes another on the lane). Below zero when
        /// there is no room, or another car is still on its way in.
        /// </summary>
        int FreeDropSpot()
        {
            double eastmost = -1e9;
            foreach (CityCar o in Cars)
            {
                if (!OnDropLane(o)) continue;
                if (o.Mode == MDropIn && o.PathS < 5.0) return -1;                                      // the one before it has to be well on its way
                if (o.Mode == MDropIn) eastmost = Math.Max(eastmost, Forecourt.DropSpots[o.Spot]);
                else if (o.Mode == MDropStop) eastmost = Math.Max(eastmost, o.I);
                else eastmost = Math.Max(eastmost, o.I - 1.0);
            }
            for (int k = 0; k < Forecourt.DropSpots.Length; k++) if (Forecourt.DropSpots[k] > eastmost + 2.2) return k;
            return -1;
        }

        /// <summary>A car of the westbound lane that comes to the way in of the drop-off lane may turn into it (decided once, only when there is room for it).</summary>
        void ConvertDrop(List<CityCar> cars)
        {
            for (int k = cars.Count - 1; k >= 0; k--)
            {
                CityCar c = cars[k];
                double past = c.I - (Forecourt.DropInI + 2.3);
                if (past > 0.05 || past < -0.4 || (c.Passed & DropDecided) != 0) continue;
                c.Passed |= DropDecided;
                if (c.Kind == 5 || c.Kind == 12 || c.Kind == 2 && rng.Next(2) == 0 || c.Len > 1.8) continue;
                bool taxi = c.Kind == 3;
                if (rng.NextDouble() > (taxi ? 0.9 : 0.45)) continue;
                int spot = FreeDropSpot();
                if (spot < 0 || TurnerNear(Forecourt.DropInI - 5.0, Forecourt.DropInI + 3.0)) continue;      // not beside a car turning out of the north: they would wait for each other
                double lane = LaneAcross(0, Forecourt.RoadK, 0);
                c.Spot = spot;
                c.Path = new CarPath(0.9, new[] { c.I, lane, Forecourt.DropInI, lane, Forecourt.DropInI, Forecourt.DropLaneJ, Forecourt.DropSpots[spot], Forecourt.DropLaneJ });
                c.Mode = MDropIn;
                LeaveLane(c, cars);
                PlaceOnPath(c);
            }
        }

        /// <summary>Is a car from a north street turning into the road between these places along i?</summary>
        bool TurnerNear(double from, double to)
        {
            foreach (CityCar o in Cars) if (o.Free && o.Mode == MTurnN && o.I > from && o.I < to) return true;
            return false;
        }

        /// <summary>Is there room on the westbound lane where a car comes back out of the drop-off lane?</summary>
        bool DropMergeClear(CityCar c)
        {
            double x = Forecourt.DropOutI, from = x - 3.4, to = x + 4.8;
            foreach (CityCar o in Cars)
            {
                if (o == c) continue;
                if (o.Free)
                {
                    if (o.Mode == MDropMerge && Math.Abs(o.I - x) < 4) return false;
                    if (o.Mode == MTurnN && o.I < x + 1.0 && o.I > x - 8.0) return false;                 // a car that is turning into the road beside it: let it get away first
                    continue;
                }
                if (o.Axis == 0 && o.Road == Forecourt.RoadK && o.Lane == 0 && o.S + o.Len > from && o.S < to) return false;
            }
            return true;
        }

        /// <summary>A car at the kerb or at the way out. True when it still waits (then it is not moved along a path).</summary>
        bool WaitOnDropLane(CityCar c, double dt)
        {
            if (c.Mode == MDropStop)
            {
                c.V = 0; c.Braking = true; c.Dwell += dt;
                if (!c.Alighted && c.Dwell > 1.2) { c.Alighted = true; int n = 1 + rng.Next(2); for (int k = 0; k < n; k++) SpawnDropped(c.I + 0.35 * k - 0.2); }
                if (c.Dwell < 5.5) return true;
                foreach (CityCar o in Cars) if (o != c && OnDropLane(o) && o.I < c.I && o.Mode != MDropWait && c.I - o.I < 3.0) return true;           // the car in front is still there
                double lane = LaneAcross(0, Forecourt.RoadK, 0);
                c.Path = new CarPath(0.9, new[] { c.I, Forecourt.DropLaneJ, Forecourt.DropOutI, Forecourt.DropLaneJ, Forecourt.DropOutI, lane - 2.2 });
                c.PathS = 0; c.Mode = MDropOut;
                PlaceOnPath(c);
                return true;
            }
            if (c.Mode != MDropWait) return false;
            c.V = 0; c.Braking = true;
            if (!DropMergeClear(c)) return true;
            double l0 = LaneAcross(0, Forecourt.RoadK, 0);
            c.Path = new CarPath(0.9, new[] { Forecourt.DropOutI, c.J, Forecourt.DropOutI, l0, Forecourt.DropOutI - 2.4 - c.Len / 2, l0 });
            c.PathS = 0; c.Mode = MDropMerge;
            PlaceOnPath(c);
            return true;
        }

        /// <summary>True for a bus that stands at the stop with its doors open.</summary>
        public static bool BusAtStop(CityCar c) { return c.Kind == 5 && !c.Served && !c.Free && c.Dwell > 0.4 && c.Dwell < BusDwell - 1.0; }
    }
}
