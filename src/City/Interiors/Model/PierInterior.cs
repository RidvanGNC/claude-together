// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    static class PierThing
    {
        public const int Counter = 1, Rail = 2, Post = 3, Machine = 4, Bench = 5, BenchBack = 6, Bar = 7, Table = 8, Chair = 9, ChairBack = 10, Kiosk = 11, Plant = 12, Bin = 13, Lifebuoy = 14, Cat = 15, Simit = 16;
    }

    static class PierWall
    {
        public const int Window = 1, Departures = 2, Gate = 3, Tokens = 4, Clock = 5, WcDoor = 6, Poster = 7;
    }

    /// <summary>
    /// The hall of the ferry pier (docs/rework/10, phase 17): on the left the token windows and machines, a row of turnstiles, and beyond it the waiting hall whose great windows
    /// look at the water, a tea bar with tables, a simit stand, a newsstand, benches, and the door to the gangway.
    /// </summary>
    static class PierInterior
    {
        public const double GateI = 10.0;                 // the row of turnstiles
        public const double BoardI = 26.4;                // the middle of the door to the gangway
        public static readonly double[] Gaps = { 5.0, 6.5, 8.0, 9.5, 11.0 };

        public static Interior Make()
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.Pier; r.W = 28; r.D = 17;
            r.DoorFrom = 3.4; r.DoorTo = 6.8;

            // the token windows along the left wall
            r.Add(PierThing.Counter, 1.7, 2.4, 2.4, 8.6, 25);
            r.Wall(PierWall.Tokens, false, 3.0, 8.0, 30, 46);
            foreach (double j in new[] { 3.9, 7.0 })
            {
                r.Spot("clerk", 0.9, j, 0.9, j, Heading.East, false);
                r.Spot("window", 3.0, j, 3.0, j, Heading.West, false);
                r.Spot("queue", 4.1, j, 4.1, j, Heading.West, false);
                r.Spot("queue", 5.2, j, 5.2, j, Heading.West, false);
            }
            for (int k = 0; k < 3; k++)
            {
                double j = 10.2 + k * 1.2;
                r.Add(PierThing.Machine, 0, j, 0.7, j + 0.9, 24).Seed = k;
                r.Spot("machine", 1.3, j + 0.45, 1.3, j + 0.45, Heading.West, false);
            }

            // the turnstiles, with a rail on both sides of them up to the walls
            r.Add(PierThing.Rail, GateI - 0.1, 0, GateI + 0.1, Gaps[0] - 0.75, 16);
            r.Add(PierThing.Rail, GateI - 0.1, Gaps[Gaps.Length - 1] + 0.75, GateI + 0.1, r.D, 16);
            for (int k = 0; k <= Gaps.Length; k++)
            {
                double j = k == Gaps.Length ? Gaps[Gaps.Length - 1] + 0.63 : Gaps[k] - 0.75;
                r.Add(PierThing.Post, GateI - 0.45, j, GateI + 0.45, j + 0.12, 15).Seed = k;
            }
            r.Spot("guard", 8.4, 3.2, 8.4, 3.2, Heading.South, false);
            r.Spot("guard", 8.4, 13.4, 8.4, 13.4, Heading.North, false);

            // the far wall: the board, the windows on the water and the door to the gangway
            r.Wall(PierWall.Departures, true, 1.2, 8.2, 22, 49);
            r.Wall(PierWall.Clock, true, 8.7, 9.7, 30, 46);
            for (int k = 0; k < 4; k++) r.Wall(PierWall.Window, true, 11.0 + k * 3.4, 13.9 + k * 3.4, 12, 46).Seed = k;
            r.Wall(PierWall.Gate, true, BoardI - 1.1, BoardI + 1.1, 0, 36);
            for (int k = 0; k < 6; k++) r.Spot("look", 11.6 + k * 2.2, 1.1, 11.6 + k * 2.2, 1.1, Heading.North, false);
            r.Add(PierThing.Lifebuoy, 24.4, 0, 25.0, 0.4, 22);

            // benches facing the water
            foreach (double j in new[] { 4.6, 7.4 })
                foreach (double i0 in new[] { 12.4, 17.0 })
                {
                    r.Add(PierThing.Bench, i0, j - 0.45, i0 + 3.2, j, 9);
                    r.Add(PierThing.BenchBack, i0, j, i0 + 3.2, j + 0.14, 18);
                    r.Add(PierThing.Bench, i0, j + 0.14, i0 + 3.2, j + 0.59, 9);
                    for (int k = 0; k < 4; k++)
                    {
                        double i = i0 + 0.4 + k * 0.8;
                        r.Spot("bench", i, j - 0.22, i, j - 0.85, Heading.North, true);
                        r.Spot("bench", i, j + 0.36, i, j + 1.0, Heading.South, true);
                    }
                }

            // the tea bar and its tables
            r.Add(PierThing.Bar, 20.6, 11.2, 26.2, 11.9, 17);
            r.Spot("barista", 22.0, 10.6, 22.0, 10.6, Heading.South, false);
            r.Spot("barista", 24.8, 10.6, 24.8, 10.6, Heading.South, false);
            for (int k = 0; k < 3; k++) r.Spot("teaq", 21.6 + k * 1.6, 12.5, 21.6 + k * 1.6, 12.5, Heading.North, false);
            int table = 0;
            foreach (double[] at in new[] { new[] { 13.0, 11.6 }, new[] { 16.4, 11.6 }, new[] { 12.8, 14.8 }, new[] { 16.2, 14.8 }, new[] { 19.8, 14.6 }, new[] { 23.4, 14.8 } })
            {
                double i = at[0], j = at[1];
                r.Add(PierThing.Table, i - 0.35, j - 0.35, i + 0.35, j + 0.35, 11).Seed = table++;
                foreach (int side in new[] { -1, 1 })
                {
                    double ci = i + side * 0.75;
                    r.Add(PierThing.Chair, ci - 0.2, j - 0.2, ci + 0.2, j + 0.2, 8).Solid = false;
                    RoomThing back = r.Add(PierThing.ChairBack, ci + side * 0.2 - 0.04, j - 0.2, ci + side * 0.2 + 0.04, j + 0.2, 18);
                    back.Solid = false; back.Seed = side;
                    r.Spot("teaseat", ci, j, ci, j + 0.75, side < 0 ? Heading.East : Heading.West, true);
                }
            }

            // simit, newspapers, toilets and little things
            r.Add(PierThing.Simit, 11.2, 1.8, 12.4, 2.6, 22);
            r.Spot("simitman", 10.7, 2.2, 10.7, 2.2, Heading.East, false);
            r.Spot("simit", 13.0, 2.2, 13.0, 2.2, Heading.West, false);
            r.Add(PierThing.Kiosk, 22.6, 5.2, 25.4, 6.0, 34);
            r.Spot("seller", 24.0, 4.6, 24.0, 4.6, Heading.South, false);
            r.Spot("kiosk", 23.2, 6.6, 23.2, 6.6, Heading.North, false);
            r.Spot("kiosk", 24.8, 6.6, 24.8, 6.6, Heading.North, false);
            r.Wall(PierWall.WcDoor, false, 14.2, 15.6, 0, 34);
            r.Spot("wc", 0.6, 14.9, 0.6, 14.9, Heading.West, false);
            r.Wall(PierWall.Poster, false, 0.4, 2.0, 14, 40);
            foreach (double[] at in new[] { new[] { 10.6, 15.8 }, new[] { 27.0, 8.4 }, new[] { 27.0, 15.8 } }) r.Add(PierThing.Plant, at[0], at[1], at[0] + 0.6, at[1] + 0.6, 20);
            r.Add(PierThing.Bin, 21.0, 8.6, 21.5, 9.1, 10);
            r.Add(PierThing.Cat, 26.8, 11.4, 27.5, 12.0, 7).Solid = false;
            return r;
        }
    }
}
