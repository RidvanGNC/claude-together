// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>What stands in the drive-through's house and hangs on its walls (the numbers the painter knows).</summary>
    static class DriveThing
    {
        public const int Fryer = 1, Grill = 2, Fridge = 3, Drinks = 4, Prep = 5, Hatch = 6, Counter = 7, Table = 8, Chair = 9, ChairBack = 10, Bin = 11, Plant = 12;
        public const int Window = 101, Menu = 102, Clock = 103, Screen = 104, Poster = 105;
    }

    /// <summary>
    /// The house of the drive-through (docs/rework/10, phase 13), 18 x 14: the kitchen along the back (fryers, the grill, the fridge, the drinks machine) with a prep table under heat lamps
    /// between the cooks and the packer; the pay window and the pickup window on the right, where the cars pass outside; a counter with two tills for those who walk in, and four small
    /// tables by the door. Spots: "cook", "pack", "serve", "paywin", "pickwin", "boss", "till", "order", "queue", "wait", "t0".."t3" (two seats each), "bin".
    /// </summary>
    static class DriveInterior
    {
        public const int Tables = 4;
        static readonly double[] tableAt = { 2.6, 11.7, 5.8, 11.7, 13.0, 11.7, 13.0, 9.4 };

        public static Interior Make()
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.DriveThru; r.W = 18; r.D = 14; r.DoorFrom = 8.2; r.DoorTo = 10.8;

            // the kitchen
            for (int k = 0; k < 3; k++) r.Add(DriveThing.Fryer, 1.0 + k * 1.5, 0.2, 2.3 + k * 1.5, 1.3, 17).Seed = k;
            r.Add(DriveThing.Grill, 6.2, 0.2, 9.8, 1.3, 17);
            r.Add(DriveThing.Fridge, 10.6, 0.2, 12.0, 1.4, 34);
            r.Add(DriveThing.Drinks, 14.4, 0.2, 16.4, 1.2, 30);
            r.Add(DriveThing.Prep, 2.0, 3.6, 10.0, 4.4, 15);
            r.Spot("cook", 2.4, 2.4, 2.4, 2.4, Heading.North, false);
            r.Spot("cook", 5.0, 2.4, 5.0, 2.4, Heading.North, false);
            r.Spot("cook", 8.0, 2.4, 8.0, 2.4, Heading.North, false);
            r.Spot("pack", 4.4, 5.2, 4.4, 5.2, Heading.North, false);
            r.Spot("serve", 6.6, 5.9, 6.6, 5.9, Heading.South, false);
            r.Spot("boss", 12.4, 3.0, 12.4, 3.0, Heading.South, false);

            // the two windows towards the cars
            r.Add(DriveThing.Hatch, 17.0, 3.0, 17.8, 4.6, 14).Seed = 0;
            r.Add(DriveThing.Hatch, 17.0, 6.4, 17.8, 8.0, 14).Seed = 1;
            r.Spot("paywin", 16.3, 3.8, 16.3, 3.8, Heading.East, false);
            r.Spot("pickwin", 16.3, 7.2, 16.3, 7.2, Heading.East, false);

            // the counter for those who walk in
            r.Add(DriveThing.Counter, 2.6, 6.8, 10.6, 7.7, 15);
            r.Spot("till", 3.8, 6.1, 3.8, 6.1, Heading.South, false);
            r.Spot("till", 9.0, 6.1, 9.0, 6.1, Heading.South, false);
            r.Spot("order", 3.8, 8.4, 3.8, 8.4, Heading.North, false);
            r.Spot("order", 9.0, 8.4, 9.0, 8.4, Heading.North, false);
            r.Spot("queue", 3.8, 9.6, 3.8, 9.6, Heading.North, false);
            r.Spot("queue", 9.0, 9.6, 9.0, 9.6, Heading.North, false);
            r.Spot("wait", 6.4, 8.6, 6.4, 8.6, Heading.North, false);
            r.Spot("wait", 11.6, 7.6, 11.6, 7.6, Heading.North, false);
            r.Spot("wait", 11.6, 9.0, 11.6, 9.0, Heading.West, false);

            for (int k = 0; k < Tables; k++) AddTable(r, k, tableAt[k * 2], tableAt[k * 2 + 1]);

            r.Add(DriveThing.Bin, 15.8, 12.2, 16.6, 13.0, 16);
            r.Spot("bin", 16.2, 11.6, 16.2, 11.6, Heading.South, false);
            r.Add(DriveThing.Plant, 0.3, 13.0, 1.0, 13.7, 28);
            r.Add(DriveThing.Plant, 17.0, 0.4, 17.7, 1.1, 28).Seed = 1;

            r.Wall(DriveThing.Menu, true, 3.0, 6.0, 30, 50).Seed = 0;
            r.Wall(DriveThing.Menu, true, 6.4, 9.4, 30, 50).Seed = 1;
            r.Wall(DriveThing.Screen, true, 12.4, 14.0, 28, 44);
            r.Wall(DriveThing.Clock, true, 16.6, 17.6, 36, 46);
            r.Wall(DriveThing.Window, false, 8.4, 10.4, 12, 46);
            r.Wall(DriveThing.Window, false, 11.2, 13.2, 12, 46);
            r.Wall(DriveThing.Poster, false, 4.8, 6.6, 18, 42);
            return r;
        }

        // a small table with a chair on the left and one on the right
        static void AddTable(Interior r, int k, double ci, double cj)
        {
            r.Add(DriveThing.Table, ci - 0.55, cj - 0.55, ci + 0.55, cj + 0.55, 10).Seed = k;
            for (int s = 0; s < 2; s++)
            {
                double si = ci + (s == 0 ? -1.05 : 1.05);
                RoomThing chair = r.Add(DriveThing.Chair, si - 0.28, cj - 0.28, si + 0.28, cj + 0.28, 6); chair.Solid = false; chair.Seed = s;
                r.Spot("t" + k, si, cj, si, cj + 0.85, s == 0 ? Heading.East : Heading.West, true);
                if (s == 1) { RoomThing back = r.Add(DriveThing.ChairBack, si + 0.28, cj - 0.28, si + 0.46, cj + 0.28, 14); back.Solid = false; back.Seed = 1; }
            }
        }
    }
}
