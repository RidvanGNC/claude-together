// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>What stands in the railway station.</summary>
    static class RailThing
    {
        public const int Barrier = 1, GatePost = 2, Counter = 3, Machine = 4, Info = 5, Bench = 6, BenchBack = 7, CafeBar = 8, Table = 9, Chair = 10, ChairBack = 11, Kiosk = 12,
            Arch = 13, Scanner = 14, Plant = 15, Bin = 16, EscDown = 17, EscUp = 18, Stair = 19, LiftShaft = 20, Track = 21, Board = 22, Vending = 23, Help = 24;
    }

    /// <summary>What hangs on the two far walls of the station.</summary>
    static class RailWall
    {
        public const int LiftDoor = 1, StairSign = 2, Departures = 3, WcDoor = 4, Clock = 5, Poster = 6, Window = 7, TrackSign = 8, Tunnel = 9;
    }

    /// <summary>
    /// The railway station inside: the ground floor (variant 0) with the way in, the security arch, ticket windows and machines, the departure board, a café, a kiosk and the
    /// turnstiles, and behind them the way down; and the platforms below (variant 1) with an island platform between two tracks. The way down is laid out two, one, two:
    /// two escalators on the left, a wide stair in the middle, two escalators on the right, with three lifts on each side of it.
    /// </summary>
    static class StationInterior
    {
        public const int Floors = 2;

        // ground floor
        public const double GateJ = 7.5;                                     // the line of the turnstiles
        public static readonly double[] GateI = { 9.2, 11.1, 13.0, 15.2, 17.4, 19.3, 21.2 };    // the middle of every way through; the middle one is wide
        public const double PitJ = 3.6, MouthJ = 4.1, Deep = 22;             // the stairs and escalators go from the far wall to PitJ; one steps onto them at MouthJ
        public static readonly double[] EscI = { 7.9, 9.6, 20.4, 22.1 };     // left: down, up; right: up, down
        public static readonly bool[] EscDownWay = { true, false, false, true };
        public const double StairI0 = 11.0, StairI1 = 19.0;
        public static readonly double[] LiftI = { 1.6, 3.4, 5.2, 24.8, 26.6, 28.4 };

        // platforms
        public const double TrackAJ0 = 1.0, TrackAJ1 = 4.4, TrackBJ0 = 13.6, TrackBJ1 = 17.0, RunI = 3.6, RunMouthI = 4.1;
        public static readonly double[] RunJ = { 6.45, 7.55, 10.45, 11.55 };   // the escalators on the platform: they climb towards the left wall
        public const double StairJ0 = 8.25, StairJ1 = 9.75;
        public static readonly double[] ShaftI = { 4.6, 6.4, 8.2 };
        public const double ShaftTopJ = 4.9, ShaftLowJ = 12.1;

        public static Interior Make(int floor) { return floor == 0 ? Hall() : Platforms(); }

        // where one stands before lift k, on each floor
        public static void LiftSpot(int floor, int k, out double i, out double j)
        {
            if (floor == 0) { i = LiftI[k]; j = 0.75; return; }
            i = ShaftI[k % 3] + 0.6;
            j = k < 3 ? ShaftTopJ + 1.0 + 0.45 : ShaftLowJ - 0.45;
        }

        static Interior Hall()
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.Station; r.Variant = 0; r.W = 30; r.D = 20;
            r.DoorFrom = 13.2; r.DoorTo = 16.8;

            // the way down: pits along the far wall, each its own thing (a click on one goes down)
            for (int k = 0; k < 4; k++)
            {
                RoomThing t = r.Add(EscDownWay[k] ? RailThing.EscDown : RailThing.EscUp, EscI[k] - 0.7, 0, EscI[k] + 0.7, PitJ, 10);
                t.Seed = k;
                r.Portal(t, InteriorKind.Station, 1);
            }
            r.Portal(r.Add(RailThing.Stair, StairI0, 0, StairI1, PitJ, 10), InteriorKind.Station, 1);
            r.Wall(RailWall.StairSign, true, 11.5, 18.5, 30, 47);
            for (int k = 0; k < LiftI.Length; k++)
            {
                r.Wall(RailWall.LiftDoor, true, LiftI[k] - 0.65, LiftI[k] + 0.65, 0, 36).Seed = k;
                double i, j; LiftSpot(0, k, out i, out j);
                r.Spot("lift", i, j, i, j, Heading.North, false);
            }

            // the turnstiles: a rail from wall to wall with seven ways through, a low post on each side of each
            double from = 0;
            for (int k = 0; k <= GateI.Length; k++)
            {
                double half = k == 3 ? 0.7 : 0.45;
                double to = k < GateI.Length ? GateI[k] - half - 0.12 : r.W;
                double begin = k == 0 ? 0 : from + 0.12;                        // the rail runs from post to post
                if (to - begin > 0.05) r.Add(RailThing.Barrier, begin, GateJ - 0.09, to, GateJ + 0.09, 13);
                if (k == GateI.Length) break;
                r.Add(RailThing.GatePost, GateI[k] - half - 0.12, GateJ - 0.45, GateI[k] - half, GateJ + 0.45, 14);
                from = GateI[k] + half;
                r.Add(RailThing.GatePost, from, GateJ - 0.45, from + 0.12, GateJ + 0.45, 14);
            }

            // ticket windows along the left wall, the clerks behind them, a queue before them
            r.Add(RailThing.Counter, 1.5, 9.0, 2.2, 16.2, 17);
            for (int k = 0; k < 4; k++)
            {
                double j = 9.9 + k * 1.8;
                r.Spot("clerk", 0.85, j, 0.85, j, Heading.East, true);
                r.Spot("counter", 2.65, j, 2.65, j, Heading.West, false);
            }
            for (int k = 0; k < 7; k++) r.Spot("queue", 3.9 + k * 0.1, 9.6 + k * 1.0, 3.9 + k * 0.1, 9.6 + k * 1.0, Heading.West, false);
            r.Wall(RailWall.Departures, false, 9.4, 15.8, 26, 49);

            // ticket machines in a row
            for (int k = 0; k < 5; k++)
            {
                double i = 6.2 + k * 1.15;
                r.Add(RailThing.Machine, i - 0.4, 9.4, i + 0.4, 10.1, 24).Seed = k;
                r.Spot("machine", i, 10.6, i, 10.6, Heading.North, false);
            }

            // the information desk in the middle
            r.Add(RailThing.Info, 14.0, 11.4, 16.4, 12.2, 16);
            r.Spot("info", 15.2, 10.9, 15.2, 10.9, Heading.South, false);
            r.Spot("ask", 15.2, 12.8, 15.2, 12.8, Heading.North, false);

            // benches back to back, waiting
            for (int row = 0; row < 2; row++)
            {
                double i0 = 5.6 + row * 4.6, j = 14.4;
                r.Add(RailThing.Bench, i0, j - 0.45, i0 + 3.2, j, 9);
                r.Add(RailThing.BenchBack, i0, j, i0 + 3.2, j + 0.14, 18);
                r.Add(RailThing.Bench, i0, j + 0.14, i0 + 3.2, j + 0.59, 9);
                for (int k = 0; k < 4; k++)
                {
                    double i = i0 + 0.4 + k * 0.8;
                    r.Spot("bench", i, j - 0.22, i, j - 0.85, Heading.North, true);
                    r.Spot("bench", i, j + 0.36, i, j + 1.0, Heading.South, true);
                }
            }

            // the café on the right
            r.Add(RailThing.CafeBar, 24.4, 9.2, 29.0, 9.9, 17);
            r.Spot("barista", 25.6, 8.6, 25.6, 8.6, Heading.South, false);
            r.Spot("barista", 27.8, 8.6, 27.8, 8.6, Heading.South, false);
            for (int k = 0; k < 3; k++) r.Spot("cafeq", 25.2 + k * 1.4, 10.5, 25.2 + k * 1.4, 10.5, Heading.North, false);
            int table = 0;
            foreach (double[] at in new[] { new[] { 22.4, 12.0 }, new[] { 25.6, 12.4 }, new[] { 28.2, 12.2 }, new[] { 23.4, 14.8 }, new[] { 26.8, 15.0 } })
            {
                double i = at[0], j = at[1];
                r.Add(RailThing.Table, i - 0.35, j - 0.35, i + 0.35, j + 0.35, 11).Seed = table++;
                foreach (int side in new[] { -1, 1 })
                {
                    double ci = i + side * 0.75;
                    r.Add(RailThing.Chair, ci - 0.2, j - 0.2, ci + 0.2, j + 0.2, 8).Solid = false;
                    RoomThing back = r.Add(RailThing.ChairBack, ci + side * 0.2 - 0.04, j - 0.2, ci + side * 0.2 + 0.04, j + 0.2, 18);
                    back.Solid = false; back.Seed = side;
                    r.Spot("cafeseat", ci, j, ci, j + 0.75, side < 0 ? Heading.East : Heading.West, true);
                }
            }

            // the kiosk with papers and sweets
            r.Add(RailThing.Kiosk, 26.6, 16.6, 29.4, 17.4, 34);
            r.Spot("seller", 28.0, 18.0, 28.0, 18.0, Heading.North, false);
            r.Spot("kiosk", 27.2, 16.0, 27.2, 16.0, Heading.South, false);
            r.Spot("kiosk", 28.8, 16.0, 28.8, 16.0, Heading.South, false);

            // the security arch at the way in and the machine that looks into bags
            r.Add(RailThing.Arch, 13.9, 17.2, 14.15, 17.7, 28);
            r.Add(RailThing.Arch, 15.85, 17.2, 16.1, 17.7, 28).Seed = 1;
            r.Add(RailThing.Scanner, 11.2, 17.0, 13.4, 18.0, 16);
            r.Spot("arch", 15.0, 17.45, 15.0, 17.45, Heading.North, false);
            r.Spot("guard", 17.0, 17.2, 17.0, 17.2, Heading.West, false);

            foreach (double[] at in new[] { new[] { 0.5, 18.9 }, new[] { 21.0, 18.9 }, new[] { 6.3, 4.9 }, new[] { 23.9, 4.9 } }) r.Add(RailThing.Plant, at[0], at[1], at[0] + 0.6, at[1] + 0.6, 20);
            r.Add(RailThing.Bin, 19.4, 13.0, 19.9, 13.5, 10);
            r.Add(RailThing.Bin, 4.6, 17.6, 5.1, 18.1, 10);
            r.Wall(RailWall.Clock, false, 5.4, 6.8, 30, 46);
            r.Wall(RailWall.WcDoor, false, 17.4, 18.8, 0, 34);
            r.Wall(RailWall.Window, false, 1.0, 4.4, 14, 44);
            return r;
        }

        static Interior Platforms()
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.Station; r.Variant = 1; r.W = 34; r.D = 18;
            r.DoorFrom = 0; r.DoorTo = 0;

            // the two tracks: nobody walks there; the ground of the room paints them
            r.Add(RailThing.Track, 0, TrackAJ0, r.W, TrackAJ1 - 0.12, 0);
            r.Add(RailThing.Track, 0, TrackBJ0 + 0.12, r.W, TrackBJ1, 0).Seed = 1;

            // the way up at the left end: two escalators, the wide stair, two escalators
            for (int k = 0; k < 4; k++)
            {
                RoomThing t = r.Add(EscDownWay[k] ? RailThing.EscDown : RailThing.EscUp, 0, RunJ[k] - 0.45, RunI, RunJ[k] + 0.45, Deep + 12);
                t.Seed = k;
                r.Portal(t, InteriorKind.Station, 0);
            }
            r.Portal(r.Add(RailThing.Stair, 0, StairJ0, RunI, StairJ1, Deep + 8), InteriorKind.Station, 0);
            // three lifts on each side
            for (int k = 0; k < 6; k++)
            {
                double i0 = ShaftI[k % 3], j0 = k < 3 ? ShaftTopJ : ShaftLowJ;
                r.Add(RailThing.LiftShaft, i0, j0, i0 + 1.2, j0 + 1.0, 44).Seed = k;
                double i, j; LiftSpot(1, k, out i, out j);
                r.Spot("lift", i, j, i, j, k < 3 ? Heading.North : Heading.South, false);
            }

            // places to wait at the edge of each track, well behind the yellow line
            for (double i = 10.8; i < 32.5; i += 1.15)
            {
                r.Spot("wait0", i, TrackAJ1 + 1.05, i, TrackAJ1 + 1.05, Heading.North, false);
                r.Spot("wait1", i, TrackBJ0 - 1.05, i, TrackBJ0 - 1.05, Heading.South, false);
            }
            // benches back to back along the middle
            foreach (double i0 in new[] { 11.2, 18.2, 25.2 })
            {
                double j = 8.8;
                r.Add(RailThing.Bench, i0, j - 0.45, i0 + 2.8, j, 9);
                r.Add(RailThing.BenchBack, i0, j, i0 + 2.8, j + 0.14, 18);
                r.Add(RailThing.Bench, i0, j + 0.14, i0 + 2.8, j + 0.59, 9);
                for (int k = 0; k < 3; k++)
                {
                    double i = i0 + 0.5 + k * 0.9;
                    r.Spot("bench", i, j - 0.22, i, j - 0.85, Heading.North, true);
                    r.Spot("bench", i, j + 0.36, i, j + 1.0, Heading.South, true);
                }
            }
            r.Add(RailThing.Board, 15.4, 8.7, 15.6, 9.3, 46);
            r.Add(RailThing.Board, 23.0, 8.7, 23.2, 9.3, 46).Seed = 1;
            r.Add(RailThing.Vending, 29.4, 8.5, 30.4, 9.2, 28);
            r.Add(RailThing.Vending, 30.6, 8.5, 31.6, 9.2, 28).Seed = 1;
            r.Add(RailThing.Help, 32.6, 8.7, 33.1, 9.2, 24);
            r.Add(RailThing.Bin, 14.4, 9.0, 14.9, 9.5, 10);
            r.Add(RailThing.Bin, 28.4, 9.0, 28.9, 9.5, 10);
            for (int k = 0; k < 5; k++) r.Spot("edge", 11.0 + k * 5.4, k % 2 == 0 ? TrackAJ1 + 0.75 : TrackBJ0 - 0.75, 11.0 + k * 5.4, k % 2 == 0 ? TrackAJ1 + 0.75 : TrackBJ0 - 0.75, Heading.South, false);

            r.Wall(RailWall.Tunnel, false, TrackAJ0, TrackAJ1, 0, 44);
            r.Wall(RailWall.Tunnel, false, TrackBJ0, TrackBJ1, 0, 44).Seed = 1;
            for (int k = 0; k < 4; k++) r.Wall(RailWall.Poster, true, 4.0 + k * 8.0, 6.6 + k * 8.0, 14, 38).Seed = k;
            r.Wall(RailWall.TrackSign, true, 10.0, 11.2, 30, 46);
            r.Wall(RailWall.TrackSign, true, 26.0, 27.2, 30, 46).Seed = 0;
            r.Wall(RailWall.Departures, true, 15.0, 19.4, 26, 49);
            r.Wall(RailWall.Clock, true, 31.4, 32.8, 30, 46);
            return r;
        }
    }
}
