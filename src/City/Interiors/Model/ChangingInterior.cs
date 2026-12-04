// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>What stands in the changing rooms and hangs on their walls (the numbers the painter knows).</summary>
    static class ChangingThing
    {
        public const int Locker = 1, Bench = 2, Partition = 3, Sinks = 4, Physio = 5, Towels = 6, KitBag = 7, Balls = 8, Water = 9, Laundry = 10;
        public const int Door = 101, Jerseys = 102, Shower = 103, Mirror = 104, Board = 105, Clock = 106;
    }

    /// <summary>
    /// The two changing rooms behind the doors of the sports hall, 10 by 8 tiles each and laid out differently. Variant 0, of the red side: a row of lockers on the
    /// far wall, the shirts on their hooks over a bench along the left wall, a second bench in the middle and an open shower corner behind a screen. Variant 1, of the
    /// blue side: the lockers along the left wall, a row of wash basins under a long mirror, three shower stalls, two benches and the table of the physiotherapist.
    /// The way out is the door on the far wall, back into the hall.
    /// </summary>
    static class ChangingInterior
    {
        public const int W = 10, D = 8;
        public const double ShowerI0 = 7.3, ShowerJ1 = 3.4;          // the tiled corner of the first room
        public const double StallI0 = 6.2, StallJ1 = 1.9;            // the stalls of the second
        public const double StallWide = 1.25;

        public static Interior Make(int side)
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.Changing; r.Variant = side == 1 ? 1 : 0; r.W = W; r.D = D;
            r.DoorFrom = r.DoorTo = W;                               // no way in from the street: the door is on the far wall
            if (r.Variant == 0) Home(r); else Away(r);
            return r;
        }

        static void Home(Interior r)
        {
            for (int k = 0; k < 7; k++) r.Add(ChangingThing.Locker, 0.1 + k * 0.7, 0.05, 0.8 + k * 0.7, 0.55, 30).Seed = k;
            foreach (double i in new[] { 1.15, 2.55, 3.95 }) r.Spot("locker", i, 1.0, i, 1.0, Heading.North, false);

            r.Add(ChangingThing.Bench, 0.15, 0.9, 0.7, 4.9, 6);
            foreach (double j in new[] { 1.4, 2.4, 3.4, 4.4 }) r.Spot("bench", 0.45, j, 1.15, j, Heading.East, true);
            r.Add(ChangingThing.Bench, 2.4, 3.4, 5.4, 3.9, 6).Seed = 1;
            foreach (double i in new[] { 2.9, 3.9, 4.9 }) r.Spot("bench", i, 3.65, i, 4.4, Heading.South, true);

            // the shower corner behind its screen, a basket for the washing beside it
            r.Add(ChangingThing.Partition, ShowerI0, 0.05, ShowerI0 + 0.14, 2.4, 28);
            r.Add(ChangingThing.Laundry, 7.6, 3.9, 8.2, 4.5, 11);
            r.Add(ChangingThing.Towels, 8.3, 4.2, 9.8, 4.7, 22);
            r.Add(ChangingThing.KitBag, 4.0, 5.4, 4.75, 5.8, 8);
            r.Add(ChangingThing.KitBag, 6.2, 6.8, 6.95, 7.2, 8).Seed = 1;
            r.Add(ChangingThing.Balls, 9.0, 6.9, 9.8, 7.6, 13);
            r.Add(ChangingThing.Water, 0.4, 7.2, 0.95, 7.75, 20);
            r.Spot("other", 1.4, 7.4, 1.4, 7.4, Heading.West, false);
            r.Spot("other", 1.3, 6.1, 1.3, 6.1, Heading.West, false);          // before the board of tactics

            Door(r, 5.15, 6.15);
            r.Wall(ChangingThing.Clock, true, 6.5, 7.05, 36, 48);
            foreach (double i in new[] { 7.9, 9.0 }) r.Wall(ChangingThing.Shower, true, i, i + 0.6, 14, 42);
            r.Wall(ChangingThing.Jerseys, false, 0.9, 4.9, 20, 40);
            r.Wall(ChangingThing.Board, false, 5.4, 6.9, 15, 37);
        }

        static void Away(Interior r)
        {
            for (int k = 0; k < 7; k++) r.Add(ChangingThing.Locker, 0.05, 0.1 + k * 0.7, 0.55, 0.8 + k * 0.7, 30).Seed = k;
            foreach (double j in new[] { 1.0, 2.9, 4.6 }) r.Spot("locker", 1.1, j, 1.1, j, Heading.West, false);

            // the wash basins under the long mirror
            r.Add(ChangingThing.Sinks, 0.9, 0.05, 3.9, 0.55, 14);
            foreach (double i in new[] { 1.5, 2.4, 3.3 }) r.Spot("other", i, 0.95, i, 0.95, Heading.North, false);

            r.Add(ChangingThing.Bench, 2.0, 2.0, 2.5, 5.0, 6);
            foreach (double j in new[] { 2.5, 3.5, 4.5 }) r.Spot("bench", 2.25, j, 1.6, j, Heading.West, true);
            r.Add(ChangingThing.Bench, 4.4, 2.0, 4.9, 5.0, 6).Seed = 1;
            foreach (double j in new[] { 2.5, 3.5, 4.5 }) r.Spot("bench", 4.65, j, 5.3, j, Heading.East, true);

            // three stalls
            for (int k = 0; k < 3; k++) r.Add(ChangingThing.Partition, StallI0 + k * StallWide, 0.05, StallI0 + k * StallWide + 0.12, 1.4, 28).Seed = k + 1;
            r.Add(ChangingThing.Physio, 6.9, 3.8, 9.0, 4.7, 12);
            r.Spot("other", 6.5, 4.25, 6.5, 4.25, Heading.East, false);
            r.Add(ChangingThing.Towels, 9.4, 2.4, 9.9, 3.8, 22).Seed = 1;
            r.Add(ChangingThing.Balls, 7.2, 6.8, 8.0, 7.5, 13).Seed = 1;
            r.Add(ChangingThing.KitBag, 5.8, 6.2, 6.55, 6.6, 8);
            r.Add(ChangingThing.KitBag, 2.9, 6.4, 3.65, 6.8, 8).Seed = 1;
            r.Add(ChangingThing.Laundry, 9.1, 6.9, 9.7, 7.5, 11).Seed = 1;
            r.Add(ChangingThing.Water, 0.4, 7.2, 0.95, 7.75, 20);
            r.Spot("other", 1.3, 6.2, 1.3, 6.2, Heading.West, false);

            Door(r, 4.45, 5.45);
            r.Wall(ChangingThing.Mirror, true, 1.0, 3.8, 19, 37);
            r.Wall(ChangingThing.Clock, true, 5.62, 6.1, 38, 48);
            for (int k = 0; k < 3; k++) r.Wall(ChangingThing.Shower, true, StallI0 + k * StallWide + 0.36, StallI0 + k * StallWide + 0.96, 14, 42);
            r.Wall(ChangingThing.Board, false, 5.5, 7.0, 15, 37);
            r.Wall(ChangingThing.Jerseys, false, 0.9, 4.2, 33, 49);
        }

        // the door back into the hall, and the place before it where one comes in and goes out
        static void Door(Interior r, double a, double b)
        {
            r.Wall(ChangingThing.Door, true, a, b, 0, 36);
            r.Portal(r.Walls[r.Walls.Count - 1], InteriorKind.Gym, 0);
            r.Spot("door", (a + b) / 2, 0.55, (a + b) / 2, 0.55, Heading.South, false);
        }
    }
}
