// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>What stands in the police station and hangs on its walls (the numbers the painter knows).</summary>
    static class PoliceThing
    {
        public const int MirrorWall = 1, Glass = 2, Table = 3, Seat = 4, SeatBack = 5, ChiefDesk = 6, Cabinet = 7, Bookcase = 8, Evidence = 9, RadioDesk = 10, Desk = 11,
                         Lockers = 12, Counter = 13, Bench = 14, BenchBack = 15, Bars = 16, CellBench = 17, Coffee = 18, Printer = 19, Water = 20, Plant = 21, Dog = 22;
        public const int Padding = 101, Sign = 102, Map = 103, Screen = 104, Board = 105, Window = 106, Clock = 107;
        public const int ChiefSign = 0, EvidenceSign = 1, PoliceSign = 2;
    }

    /// <summary>
    /// The police station (docs/rework/08-ic-mekanlar.md), 18 by 13 tiles. The way in is in the front wall; waiting benches and the glass duty counter on the left, the
    /// lockers along the left wall; at the back a room for statements behind a mirrored wall and the chief's office behind glass, the evidence shelves, and the radio desk
    /// under the screens; the officers' desks in the middle; two holding cells (empty) in the near right corner.
    /// </summary>
    static class PoliceInterior
    {
        public const double DoorFrom = 7.0, DoorTo = 9.4;
        public const int Desks = 4;
        public const double CellI0 = 12.2, CellMid = 14.8, CellI1 = 17.4, CellJ0 = 9.2, CellJ1 = 12.4;     // each bar wall covers a row of the walking grid

        public static double DeskI(int k) { return 9.8 + (k % 2) * 2.8; }
        public static double DeskJ(int k) { return 3.0 + (k / 2) * 2.4; }

        public static Interior Make()
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.Police; r.W = 18; r.D = 13; r.DoorFrom = DoorFrom; r.DoorTo = DoorTo;

            // the room for statements: a wall with a one-way mirror in front, glass at the side; its door at the right end of the front wall
            r.Add(PoliceThing.MirrorWall, 0.0, 3.8, 3.0, 3.95, 24);
            for (int k = 0; k < 3; k++) r.Add(PoliceThing.Glass, 4.2, k * 1.25, 4.35, k * 1.25 + (k == 2 ? 1.45 : 1.25), 22).Seed = 1;
            r.Add(PoliceThing.Table, 1.4, 1.6, 2.8, 2.4, 11);
            Chair(r, 2.1, 1.28, true); Chair(r, 2.1, 2.75, false);
            r.Spot("witness", 2.1, 1.28, 3.5, 1.2, Heading.South, true);
            r.Spot("asker", 2.1, 2.75, 3.4, 3.15, Heading.North, true);

            // the chief's office behind glass, its door at the left end of the front wall
            r.Add(PoliceThing.Glass, 5.6, 3.8, 7.1, 3.95, 22); r.Add(PoliceThing.Glass, 7.1, 3.8, 8.6, 3.95, 22);
            for (int k = 0; k < 3; k++) r.Add(PoliceThing.Glass, 8.6, k * 1.25, 8.75, k * 1.25 + (k == 2 ? 1.45 : 1.25), 22).Seed = 1;
            r.Add(PoliceThing.Cabinet, 4.5, 0.05, 5.3, 0.55, 26);
            r.Add(PoliceThing.Bookcase, 7.5, 0.05, 8.5, 0.55, 28);
            r.Add(PoliceThing.ChiefDesk, 5.4, 1.5, 7.4, 2.3, 13);
            Chair(r, 6.4, 1.15, true); Chair(r, 5.9, 2.65, false); Chair(r, 6.9, 2.65, false);
            r.Spot("chief", 6.4, 1.15, 8.0, 1.0, Heading.South, true);
            r.Spot("report", 8.0, 2.9, 8.0, 2.9, Heading.West, false);

            // the evidence shelves and the radio desk under the screens
            r.Add(PoliceThing.Evidence, 9.0, 0.05, 12.0, 0.55, 31);
            r.Spot("evidence", 9.9, 1.05, 9.9, 1.05, Heading.North, false);
            r.Spot("evidence", 11.2, 1.05, 11.2, 1.05, Heading.North, false);
            r.Add(PoliceThing.RadioDesk, 12.8, 0.8, 16.8, 1.5, 13);
            Chair(r, 15.4, 1.9, false);
            r.Spot("radio", 15.4, 1.9, 15.4, 2.5, Heading.North, true);

            // the officers' desks, each with its chair on the far side
            for (int k = 0; k < Desks; k++)
            {
                double i = DeskI(k), j = DeskJ(k);
                r.Add(PoliceThing.Desk, i, j, i + 1.6, j + 0.8, 12).Seed = k;
                Chair(r, i + 0.8, j - 0.32, true);
                r.Spot("desk", i + 0.8, j - 0.32, i + 0.8, j - 0.9, Heading.South, true);
            }
            r.Add(PoliceThing.Coffee, 17.3, 3.7, 17.9, 4.6, 20);
            r.Spot("coffee", 16.75, 4.15, 16.75, 4.15, Heading.East, false);
            r.Add(PoliceThing.Printer, 17.3, 5.5, 17.9, 6.4, 16);
            r.Spot("printer", 16.75, 5.95, 16.75, 5.95, Heading.East, false);

            // the lockers along the left wall, where the two of the patrol get ready
            r.Add(PoliceThing.Lockers, 0.05, 4.4, 0.6, 7.9, 31);
            r.Spot("ready", 1.35, 5.2, 1.35, 5.2, Heading.West, false);
            r.Spot("ready", 1.35, 6.5, 1.35, 6.5, Heading.East, false);

            // the duty counter and the benches before it
            r.Add(PoliceThing.Counter, 3.4, 6.6, 8.2, 7.4, 24);
            foreach (double i in new[] { 4.5, 6.9 })
            {
                r.Spot("duty", i, 6.15, i, 5.6, Heading.South, false);
                r.Spot("counter", i, 8.0, i, 8.0, Heading.North, false);
            }
            for (int row = 0; row < 2; row++)
            {
                double j = 9.5 + row * 1.6;
                r.Add(PoliceThing.Bench, 1.2, j, 4.8, j + 0.42, 6).Seed = row;
                r.Add(PoliceThing.BenchBack, 1.2, j + 0.44, 4.8, j + 0.56, 13).Seed = row;
                foreach (double i in new[] { 1.8, 3.0, 4.2 }) r.Spot("bench", i, j + 0.22, i, j - 0.45, Heading.North, true);
            }

            // the two cells: bars on every side, a bench in each; nobody in them
            for (double i = CellI0; i < CellI1 - 0.1; i += (CellMid - CellI0))
            {
                r.Add(PoliceThing.Bars, i, CellJ0, i + (CellMid - CellI0) / 2, CellJ0 + 0.1, 28);
                r.Add(PoliceThing.Bars, i + (CellMid - CellI0) / 2, CellJ0, i + (CellMid - CellI0), CellJ0 + 0.1, 28).Seed = 2;          // the door of the cell
                r.Add(PoliceThing.Bars, i, CellJ1 - 0.1, i + (CellMid - CellI0) / 2, CellJ1, 28);
                r.Add(PoliceThing.Bars, i + (CellMid - CellI0) / 2, CellJ1 - 0.1, i + (CellMid - CellI0), CellJ1, 28);
                r.Spot("cell", i + 1.35, 8.55, i + 1.35, 8.55, Heading.South, false);
            }
            foreach (double i in new[] { CellI0, CellMid - 0.05, CellI1 - 0.1 })
            {
                r.Add(PoliceThing.Bars, i, CellJ0 + 0.1, i + 0.1, (CellJ0 + CellJ1) / 2, 28).Seed = 1;
                r.Add(PoliceThing.Bars, i, (CellJ0 + CellJ1) / 2, i + 0.1, CellJ1 - 0.1, 28).Seed = 1;
            }
            r.Add(PoliceThing.CellBench, CellI0 + 0.25, 11.6, CellI0 + 2.1, 12.15, 7);
            r.Add(PoliceThing.CellBench, CellMid + 0.25, 11.6, CellMid + 2.1, 12.15, 7);

            // by the way in, and a dog asleep on its mat
            r.Add(PoliceThing.Water, 9.9, 12.2, 10.4, 12.7, 20);
            r.Add(PoliceThing.Plant, 0.15, 12.2, 0.7, 12.75, 22);
            r.Add(PoliceThing.Plant, 5.9, 12.3, 6.4, 12.85, 22).Seed = 1;
            r.Add(PoliceThing.Dog, 10.3, 7.4, 11.5, 8.2, 9).Solid = false;
            r.Spot("door", 8.2, 12.6, 8.2, 12.6, Heading.South, false);

            // on the far wall: the padding of the statement room, the chief's sign and map, the evidence sign, the screens; on the left wall: a clock, the name, the notices, windows
            r.Wall(PoliceThing.Padding, true, 0.3, 3.9, 14, 42);
            r.Wall(PoliceThing.Sign, true, 5.2, 7.2, 40, 49);
            r.Walls[r.Walls.Count - 1].Seed = PoliceThing.ChiefSign;
            r.Wall(PoliceThing.Map, true, 5.5, 7.3, 19, 36);
            r.Wall(PoliceThing.Sign, true, 9.4, 11.6, 38, 47);
            r.Walls[r.Walls.Count - 1].Seed = PoliceThing.EvidenceSign;
            r.Wall(PoliceThing.Screen, true, 12.9, 16.7, 23, 47);
            r.Wall(PoliceThing.Clock, false, 2.9, 3.6, 30, 43);
            r.Wall(PoliceThing.Sign, false, 4.9, 7.4, 38, 49);
            r.Walls[r.Walls.Count - 1].Seed = PoliceThing.PoliceSign;
            r.Wall(PoliceThing.Board, false, 8.5, 10.6, 16, 40);
            r.Wall(PoliceThing.Window, false, 11.1, 12.5, 16, 42);
            return r;
        }

        // a chair at a desk or a table: the seat, and its back on the side away from it
        static void Chair(Interior r, double i, double j, bool facingSouth)
        {
            double near = facingSouth ? -0.12 : -0.25, far = facingSouth ? 0.25 : 0.12;
            r.Add(PoliceThing.Seat, i - 0.26, j + near, i + 0.26, j + far, 6).Solid = false;
            if (facingSouth) r.Add(PoliceThing.SeatBack, i - 0.26, j - 0.25, i + 0.26, j - 0.14, 14).Solid = false;
            else r.Add(PoliceThing.SeatBack, i - 0.26, j + 0.14, i + 0.26, j + 0.25, 14).Solid = false;
        }
    }
}
