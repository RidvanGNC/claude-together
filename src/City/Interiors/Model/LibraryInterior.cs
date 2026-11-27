// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>What stands in the library and hangs on its walls (the numbers the painter knows).</summary>
    static class LibraryThing
    {
        public const int WallCase = 1, Stack = 2, Table = 3, Seat = 4, SeatBack = 5, Carrel = 6, Counter = 7, HoldShelf = 8, ReturnBox = 9, Catalog = 10, Magazines = 11,
                         ArmSeat = 12, ArmBack = 13, LowTable = 14, KidShelf = 15, KidTable = 16, Stool = 17, BeanBag = 18, Horse = 19, Globe = 20, FloorLamp = 21, Plant = 22;
        public const int Window = 101, Sign = 102, Clock = 103, Quiet = 104, Mural = 105;
    }

    /// <summary>
    /// The library (docs/rework/08-ic-mekanlar.md), 18 by 14 tiles. The way in is in the front wall with the loan desk and the return box beside it; tall bookcases along the
    /// two far walls and four rows of shelves on the left, reading tables with green lamps under the arched windows, study desks with side panels along the right wall, the
    /// catalogue computers, the magazine stand and two armchairs near the front, and the children's corner on the near left.
    /// </summary>
    static class LibraryInterior
    {
        public const double DoorFrom = 8.2, DoorTo = 10.4;
        public const int Rows = 4, Tables = 4, Carrels = 4;

        /// <summary>The far edge of a row of shelves.</summary>
        public static double RowJ(int k) { return 1.9 + k * 1.8; }

        public static double TableI(int k) { return 9.4 + (k % 2) * 3.6; }
        public static double TableJ(int k) { return 2.4 + (k / 2) * 3.6; }

        public static Interior Make()
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.Library; r.W = 18; r.D = 14; r.DoorFrom = DoorFrom; r.DoorTo = DoorTo;

            // tall bookcases on the far wall and on the left wall
            for (int k = 0; k < 5; k++) r.Add(LibraryThing.WallCase, 0.1 + k * 1.76, 0.05, 1.8 + k * 1.76, 0.55, 37).Seed = k;
            for (int k = 0; k < 4; k++) r.Add(LibraryThing.WallCase, 0.05, 0.8 + k * 1.5, 0.55, 2.25 + k * 1.5, 35).Seed = 10 + k;
            foreach (double i in new[] { 1.5, 3.5, 5.5, 7.5 }) r.Spot("case", i, 1.15, i, 1.15, Heading.North, false);
            foreach (double j in new[] { 3.2, 5.0, 6.8 }) r.Spot("case", 1.1, j, 1.1, j, Heading.West, false);

            // the rows of shelves, browsed from the side that faces the viewer
            for (int k = 0; k < Rows; k++)
            {
                double j = RowJ(k);
                r.Add(LibraryThing.Stack, 1.6, j, 7.6, j + 0.55, 20).Seed = k;
                foreach (double i in new[] { 2.4, 3.9, 5.4, 6.9 }) r.Spot("stack", i, j + 0.95, i, j + 0.95, Heading.North, false);
            }

            // the reading tables, two chairs on each long side
            for (int k = 0; k < Tables; k++)
            {
                double i0 = TableI(k), j0 = TableJ(k);
                r.Add(LibraryThing.Table, i0, j0, i0 + 2.4, j0 + 1.0, 11).Seed = k;
                foreach (double di in new[] { 0.65, 1.75 })
                {
                    double i = i0 + di;
                    Chair(r, i, j0 - 0.34, true);
                    r.Spot("table", i, j0 - 0.34, i, j0 - 0.95, Heading.South, true);
                    Chair(r, i, j0 + 1.34, false);
                    r.Spot("table", i, j0 + 1.34, i, j0 + 1.95, Heading.North, true);
                }
            }

            // the study desks along the right wall, a panel between each
            for (int k = 0; k < Carrels; k++)
            {
                double j = 1.8 + k * 1.8;
                r.Add(LibraryThing.Carrel, 16.55, j, 17.65, j + 1.2, 20).Seed = k;
                RoomThing seat = r.Add(LibraryThing.Seat, 16.0, j + 0.42, 16.48, j + 0.9, 6); seat.Solid = false; seat.Seed = 1;
                RoomThing back = r.Add(LibraryThing.SeatBack, 15.88, j + 0.42, 15.98, j + 0.9, 14); back.Solid = false; back.Seed = 1;
                r.Spot("carrel", 16.24, j + 0.66, 15.7, j + 0.66, Heading.East, true);
            }

            // the loan desk by the way in, the books held behind it, the box for returns
            r.Add(LibraryThing.HoldShelf, 4.6, 8.65, 7.0, 9.05, 13);
            r.Add(LibraryThing.Counter, 4.4, 10.5, 7.2, 11.2, 13);
            foreach (double i in new[] { 5.1, 6.5 })
            {
                r.Spot("desk", i, 10.05, i, 10.05, Heading.South, false);
                r.Spot("loan", i, 11.65, i, 11.65, Heading.North, false);
            }
            r.Add(LibraryThing.ReturnBox, 7.55, 10.6, 8.15, 11.2, 14);
            r.Spot("return", 7.85, 11.65, 7.85, 11.65, Heading.North, false);
            r.Spot("sorting", 7.85, 9.85, 7.85, 9.85, Heading.South, false);

            // the catalogue, the magazines and the two armchairs
            r.Add(LibraryThing.Catalog, 11.0, 10.2, 12.8, 10.8, 13);
            foreach (double i in new[] { 11.45, 12.35 }) r.Spot("catalog", i, 11.35, i, 11.35, Heading.North, false);
            r.Add(LibraryThing.Magazines, 13.6, 9.7, 15.4, 10.2, 18);
            foreach (double i in new[] { 14.05, 14.95 }) r.Spot("magazine", i, 10.75, i, 10.75, Heading.North, false);
            int chair = 0;
            foreach (double i in new[] { 14.1, 16.3 })
            {
                RoomThing back = r.Add(LibraryThing.ArmBack, i - 0.42, 11.85, i + 0.42, 12.05, 17); back.Seed = chair;
                RoomThing seat = r.Add(LibraryThing.ArmSeat, i - 0.42, 12.07, i + 0.42, 12.62, 6); seat.Seed = chair++;
                r.Spot("lounge", i, 12.36, i, 13.1, Heading.South, true);
            }
            r.Add(LibraryThing.LowTable, 14.85, 12.2, 15.55, 12.9, 7);
            r.Add(LibraryThing.FloorLamp, 17.2, 11.8, 17.55, 12.15, 27);
            r.Add(LibraryThing.Globe, 16.7, 9.3, 17.3, 9.9, 20);

            // the children's corner: low shelves, a table with stools, cushions to sink into, a rocking horse
            r.Add(LibraryThing.KidShelf, 0.05, 8.6, 0.6, 11.4, 12);
            r.Add(LibraryThing.KidTable, 1.6, 10.5, 2.8, 11.5, 7);
            int stool = 0;
            foreach (double[] s in new[] { new[] { 1.28, 11.0, 1.28, 11.75 }, new[] { 3.12, 11.0, 3.12, 11.75 }, new[] { 2.2, 10.18, 2.2, 9.7 }, new[] { 2.2, 11.86, 2.2, 12.4 } })
            {
                RoomThing seat = r.Add(LibraryThing.Stool, s[0] - 0.18, s[1] - 0.18, s[0] + 0.18, s[1] + 0.18, 5); seat.Solid = false; seat.Seed = stool;
                Heading face = stool == 0 ? Heading.East : (stool == 1 ? Heading.West : (stool == 2 ? Heading.South : Heading.North));
                r.Spot("kids", s[0], s[1], s[2], s[3], face, true);
                stool++;
            }
            int bag = 0;
            foreach (double[] s in new[] { new[] { 1.05, 12.9, 1.05, 12.25 }, new[] { 3.2, 12.95, 3.2, 12.3 } })
            {
                RoomThing seat = r.Add(LibraryThing.BeanBag, s[0] - 0.34, s[1] - 0.34, s[0] + 0.34, s[1] + 0.34, 5); seat.Solid = false; seat.Seed = bag++;
                r.Spot("kids", s[0], s[1], s[2], s[3], Heading.South, true);
            }
            r.Add(LibraryThing.Horse, 3.05, 9.15, 3.85, 9.65, 13);

            // plants
            r.Add(LibraryThing.Plant, 17.3, 0.15, 17.85, 0.7, 22);
            r.Add(LibraryThing.Plant, 0.1, 7.2, 0.65, 7.75, 22).Seed = 1;
            r.Add(LibraryThing.Plant, 10.75, 13.3, 11.25, 13.85, 22);

            // on the far wall: the name over the bookcases, the clock, three arched windows; on the left wall: the notice to be quiet, the children's painting, a window
            r.Wall(LibraryThing.Sign, true, 2.5, 6.6, 40, 50);
            r.Wall(LibraryThing.Clock, true, 8.9, 9.55, 33, 45);
            foreach (double i in new[] { 9.9, 12.7, 15.5 }) r.Wall(LibraryThing.Window, true, i, i + 1.4, 16, 47);
            r.Wall(LibraryThing.Quiet, false, 6.95, 8.55, 29, 39);
            r.Wall(LibraryThing.Mural, false, 9.0, 12.1, 18, 42);
            r.Wall(LibraryThing.Window, false, 12.4, 13.6, 16, 46);
            return r;
        }

        // a wooden chair at a table: the seat, and its back on the side away from the table
        static void Chair(Interior r, double i, double j, bool facingSouth)
        {
            double near = facingSouth ? -0.12 : -0.25, far = facingSouth ? 0.25 : 0.12;
            r.Add(LibraryThing.Seat, i - 0.26, j + near, i + 0.26, j + far, 6).Solid = false;
            if (facingSouth) r.Add(LibraryThing.SeatBack, i - 0.26, j - 0.25, i + 0.26, j - 0.14, 14).Solid = false;
            else r.Add(LibraryThing.SeatBack, i - 0.26, j + 0.14, i + 0.26, j + 0.25, 14).Solid = false;
        }
    }
}
