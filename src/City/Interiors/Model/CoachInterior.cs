// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    static class CoachThing
    {
        public const int Counter = 1, Bench = 2, BenchBack = 3, Bar = 4, Table = 5, Chair = 6, ChairBack = 7, Kiosk = 8, Info = 9, Plant = 10, Bin = 11, Luggage = 12, Shelves = 13, Machine = 14, Vending = 15, Cases = 16;
    }

    static class CoachWall
    {
        public const int Company = 1, Departures = 2, WcDoor = 3, PrayerDoor = 4, Clock = 5, Window = 6, Luggage = 7;
    }

    /// <summary>
    /// The hall of the coach terminal (docs/rework/10, phase 16): the ticket offices of the four made-up companies along the far wall, the board of departures, left luggage, the doors
    /// of the toilets and of the prayer room, rows of benches, a tea bar with tables, a newsstand and information. The front door leads out to the platforms.
    /// </summary>
    static class CoachInterior
    {
        public static readonly double[] CounterI = { 4.5, 11.0, 17.5, 24.0 };

        public static Interior Make()
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.CoachHall; r.W = 30; r.D = 19;
            r.DoorFrom = 13.2; r.DoorTo = 16.8;

            // the four ticket offices
            for (int k = 0; k < CounterI.Length; k++)
            {
                double c = CounterI[k];
                r.Add(CoachThing.Counter, c - 2.2, 1.7, c + 2.2, 2.4, 25).Seed = k;
                r.Wall(CoachWall.Company, true, c - 2.3, c + 2.3, 30, 47).Seed = k;
                for (int side = 0; side < 2; side++)
                {
                    double i = c + (side == 0 ? -0.9 : 0.9);
                    r.Spot("clerk", i, 0.9, i, 0.9, Heading.South, false);
                    r.Spot("counter", i, 3.0, i, 3.0, Heading.North, false);
                }
                r.Spot("queue", c, 4.1, c, 4.1, Heading.North, false);
                r.Spot("queue", c, 5.1, c, 5.1, Heading.North, false);
            }

            // along the left wall: the departures, left luggage, the toilets and the prayer room
            r.Wall(CoachWall.Departures, false, 3.0, 9.6, 22, 49);
            r.Add(CoachThing.Luggage, 1.4, 5.4, 2.1, 8.4, 15);
            r.Wall(CoachWall.Luggage, false, 5.6, 8.2, 3, 18);
            r.Spot("keeper", 0.8, 6.9, 0.8, 6.9, Heading.East, false);
            r.Spot("luggage", 2.6, 6.2, 2.6, 6.2, Heading.West, false);
            r.Spot("luggage", 2.6, 7.6, 2.6, 7.6, Heading.West, false);
            r.Wall(CoachWall.Clock, false, 10.0, 11.2, 30, 46);
            r.Wall(CoachWall.WcDoor, false, 11.8, 13.2, 0, 34);
            r.Spot("wc", 0.6, 12.5, 0.6, 12.5, Heading.West, false);
            r.Wall(CoachWall.PrayerDoor, false, 14.4, 15.8, 0, 34);
            r.Spot("prayer", 0.6, 15.1, 0.6, 15.1, Heading.West, false);
            r.Add(CoachThing.Shelves, 0, 17.0, 1.0, 18.6, 28);

            // rows of benches, back to back
            foreach (double j in new[] { 8.4, 11.8 })
                foreach (double i0 in new[] { 6.4, 11.0, 15.6 })
                {
                    r.Add(CoachThing.Bench, i0, j - 0.45, i0 + 3.2, j, 9);
                    r.Add(CoachThing.BenchBack, i0, j, i0 + 3.2, j + 0.14, 18);
                    r.Add(CoachThing.Bench, i0, j + 0.14, i0 + 3.2, j + 0.59, 9);
                    for (int k = 0; k < 4; k++)
                    {
                        double i = i0 + 0.4 + k * 0.8;
                        r.Spot("bench", i, j - 0.22, i, j - 0.85, Heading.North, true);
                        r.Spot("bench", i, j + 0.36, i, j + 1.0, Heading.South, true);
                    }
                }

            // the tea bar and its tables on the right
            r.Add(CoachThing.Bar, 23.6, 6.4, 29.2, 7.1, 17);
            r.Spot("barista", 25.0, 5.8, 25.0, 5.8, Heading.South, false);
            r.Spot("barista", 27.8, 5.8, 27.8, 5.8, Heading.South, false);
            for (int k = 0; k < 3; k++) r.Spot("teaq", 24.6 + k * 1.6, 7.7, 24.6 + k * 1.6, 7.7, Heading.North, false);
            int table = 0;
            foreach (double[] at in new[] { new[] { 21.8, 9.4 }, new[] { 25.0, 9.6 }, new[] { 28.2, 9.4 }, new[] { 22.0, 12.4 }, new[] { 25.4, 12.6 }, new[] { 28.2, 12.4 } })
            {
                double i = at[0], j = at[1];
                r.Add(CoachThing.Table, i - 0.35, j - 0.35, i + 0.35, j + 0.35, 11).Seed = table++;
                foreach (int side in new[] { -1, 1 })
                {
                    double ci = i + side * 0.75;
                    r.Add(CoachThing.Chair, ci - 0.2, j - 0.2, ci + 0.2, j + 0.2, 8).Solid = false;
                    RoomThing back = r.Add(CoachThing.ChairBack, ci + side * 0.2 - 0.04, j - 0.2, ci + side * 0.2 + 0.04, j + 0.2, 18);
                    back.Solid = false; back.Seed = side;
                    r.Spot("teaseat", ci, j, ci, j + 0.75, side < 0 ? Heading.East : Heading.West, true);
                }
            }

            // information, ticket machines, the newsstand and little things
            r.Add(CoachThing.Info, 8.6, 15.0, 11.0, 15.8, 16);
            r.Spot("info", 9.8, 14.5, 9.8, 14.5, Heading.South, false);
            r.Spot("ask", 9.8, 16.4, 9.8, 16.4, Heading.North, false);
            for (int k = 0; k < 3; k++)
            {
                double i = 3.4 + k * 1.15;
                r.Add(CoachThing.Machine, i - 0.4, 15.0, i + 0.4, 15.7, 24).Seed = k;
                r.Spot("machine", i, 16.2, i, 16.2, Heading.North, false);
            }
            r.Add(CoachThing.Kiosk, 24.4, 16.2, 27.2, 17.0, 34);
            r.Spot("seller", 25.8, 17.6, 25.8, 17.6, Heading.North, false);
            r.Spot("kiosk", 25.0, 15.6, 25.0, 15.6, Heading.South, false);
            r.Spot("kiosk", 26.6, 15.6, 26.6, 15.6, Heading.South, false);
            r.Add(CoachThing.Vending, 29.2, 14.0, 29.9, 15.2, 30);
            r.Spot("vending", 28.6, 14.6, 28.6, 14.6, Heading.East, false);
            r.Add(CoachThing.Cases, 19.8, 15.4, 21.0, 16.2, 12);
            foreach (double[] at in new[] { new[] { 11.8, 17.8 }, new[] { 18.0, 17.8 }, new[] { 20.4, 6.4 }, new[] { 29.2, 2.8 } }) r.Add(CoachThing.Plant, at[0], at[1], at[0] + 0.6, at[1] + 0.6, 20);
            r.Add(CoachThing.Bin, 19.8, 10.0, 20.3, 10.5, 10);
            r.Add(CoachThing.Bin, 5.2, 10.0, 5.7, 10.5, 10);
            r.Wall(CoachWall.Window, true, 27.0, 29.6, 14, 44);
            r.Spot("guard", 12.4, 17.0, 12.4, 17.0, Heading.East, false);
            r.Spot("guard", 17.4, 14.0, 17.4, 14.0, Heading.South, false);
            r.Spot("guard", 20.4, 4.6, 20.4, 4.6, Heading.West, false);
            return r;
        }
    }
}
