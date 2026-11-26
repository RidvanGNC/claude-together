// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The road in front of the airport. The streets along j end there: nothing drives into the forecourt or the airport. A car that comes north turns right into the road and drives away
    // to the east; cars of the eastbound lane turn right into the streets and drive south. The buses stop on the other lane, beside the forecourt, to let people out and take people in.
    sealed partial class CityFlow
    {
        const int MTurnN = 7, MTurnS = 8;
        public const double BusDwell = 9.0;

        double busTimer = 12;

        /// <summary>True for a street along j that ends in the road in front of the airport (the street at the river goes on to the north).</summary>
        public static bool EndsAtAirport(int m) { return m >= CityMap.MinKI && m * City.P < Airport.I1; }

        /// <summary>The middle of the eastbound and westbound lanes of the road in front of the airport.</summary>
        static double FrontEast { get { return LaneAcross(0, Forecourt.RoadK, 1); } }

        /// <summary>
        /// True for the lane a car on its way round a corner is turning into (also one that comes out of the car park): it counts as in that lane from the start, so that the cars behind
        /// wait before the junction instead of in it.
        /// </summary>
        static bool TurnsInto(CityCar o, int axis, int road, int lane)
        {
            if (o.Mode == MMerge) return axis == 0 && road == CityMap.CoastK && lane == 1;
            if (o.Mode == MTurnN) return axis == 0 && road == Forecourt.RoadK && lane == 1;
            return o.Mode == MTurnS && axis == 1 && road == o.Road && lane == 0;
        }

        static bool Turning(CityCar o) { return o.Mode == MTurnN || o.Mode == MTurnS; }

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
            return o.Axis == 1 && o.Road == turner.Road && o.Lane == 0 && o.J > turner.J;
        }

        /// <summary>Is the eastbound lane free where a car that turns right out of street m would come into it?</summary>
        bool NorthTurnClear(CityCar c)
        {
            double a, b; StripOf(0, c.Road, out a, out b);
            double x = LaneAcross(1, c.Road, 1), from = a - 1.28, to = x + c.Len + 3.4;          // from the stop line of that lane: a car that is already in the junction counts
            foreach (CityCar o in Cars)
            {
                if (o == c) continue;
                if (o.Free) { if (Math.Abs(o.J - FrontEast) < 2.6 && o.I > from - 1.2 && o.I < to + 1.0) return false; continue; }
                if (o.Axis == 0 && o.Road == Forecourt.RoadK && o.Lane == 1 && o.S > from && o.S - o.Len < to) return false;
            }
            return true;
        }

        /// <summary>Is the first stretch of the southbound lane of street m free for a car that turns into it?</summary>
        bool SouthTurnClear(CityCar c, int m)
        {
            double x = LaneAcross(1, m, 0), from = FrontEast - 1.5, to = FrontEast + 6.0 + c.Len;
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
                for (int m = CityMap.MinKI; EndsAtAirport(m); m++)
                {
                    if (!Active(1, m)) continue;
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

        /// <summary>True for a bus that stands at the stop with its doors open.</summary>
        public static bool BusAtStop(CityCar c) { return c.Kind == 5 && !c.Served && !c.Free && c.Dwell > 0.4 && c.Dwell < BusDwell - 1.0; }
    }
}
