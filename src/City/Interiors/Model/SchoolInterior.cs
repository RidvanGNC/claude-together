// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>What stands in the school and hangs on its walls (the numbers the painter knows).</summary>
    static class SchoolThing
    {
        public const int Desk = 1, Chair = 2, TeacherDesk = 3, Cupboard = 4, Locker = 5, Bench = 6, Table = 7, LabBench = 8, Stool = 9, Shelf = 10, Stack = 11, Counter = 12,
                         Couch = 13, Plant = 14, Fountain = 15, Partition = 16, Coffee = 17, Trophy = 18, Bin = 19, Scale = 20, DemoBench = 21, ReturnBox = 22;
        public const int Window = 101, Board = 102, Clock = 103, Chart = 104;
    }

    /// <summary>
    /// The school (docs/rework/10, phase 10), 36 by 22 tiles. A corridor runs along the whole building (j 10 to 13). North of it: three classrooms (nine tiles each) and the science lab,
    /// every classroom with a board on the outer wall, eighteen seats in double desks, the teacher's desk and cupboards. South of it: the teachers' room, the infirmary, the open
    /// entrance hall with the secretary's counter (the way in is in the middle of the front wall), the principal's office and the library. Lockers line the corridor.
    /// </summary>
    static class SchoolInterior
    {
        public const int Classes = 3;
        const double Wall = 34, Gap = 0.8, Thin = 0.06;

        static RoomThing Add(Interior r, int kind, double i0, double j0, double i1, double j1, double h, int seed, bool solid)
        {
            RoomThing t = r.Add(kind, i0, j0, i1, j1, h); t.Seed = seed; t.Solid = solid; return t;
        }

        // a wall along i at j = line from a to b, with a gap at each door
        static void RunI(Interior r, double line, double a, double b, params double[] doors)
        {
            double at = a;
            List<double> sorted = new List<double>(doors); sorted.Sort();
            foreach (double d in sorted)
            {
                if (d - Gap > at + 0.05) Add(r, SchoolThing.Partition, at, line - Thin, d - Gap, line + Thin, Wall, 0, true);
                at = d + Gap;
            }
            if (b > at + 0.05) Add(r, SchoolThing.Partition, at, line - Thin, b, line + Thin, Wall, 0, true);
        }

        static void RunJ(Interior r, double line, double a, double b) { Add(r, SchoolThing.Partition, line - Thin, a, line + Thin, b, Wall, 0, true); }

        public static Interior Make()
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.School; r.W = 36; r.D = 22; r.DoorFrom = 17.5; r.DoorTo = 20.5;

            // the walls: the corridor's two long walls with a gap at each door, the walls between the rooms
            RunI(r, 10, 0, 36, 4.5, 13.5, 22.5, 31.5);
            RunI(r, 13, 0, 16, 5, 13);
            RunI(r, 13, 22, 36, 25, 32);
            foreach (double i in new[] { 9.0, 18.0, 27.0 }) RunJ(r, i, 0, 10);
            foreach (double i in new[] { 10.0, 16.0, 22.0, 28.0 }) RunJ(r, i, 13, 22);

            for (int c = 0; c < Classes; c++) Classroom(r, c, c * 9.0);
            Lab(r);
            Corridor(r);
            Hall(r);
            Staffroom(r);
            Infirmary(r);
            Principal(r);
            Library(r);
            return r;
        }

        // ---------- a classroom: the board on the outer wall, the teacher before it, eighteen seats in nine double desks ----------

        static void Classroom(Interior r, int c, double i0)
        {
            string seat = "seat" + c;
            double[] cols = { 1.7, 4.5, 7.3 };
            double[] rows = { 3.2, 5.0, 6.8 };
            for (int rowIndex = 0; rowIndex < rows.Length; rowIndex++)
                for (int col = 0; col < cols.Length; col++)
                {
                    double ci = i0 + cols[col], dj = rows[rowIndex];
                    Add(r, SchoolThing.Desk, ci - 0.8, dj, ci + 0.8, dj + 0.7, 13, c * 9 + rowIndex * 3 + col, true);
                    for (int side = 0; side < 2; side++)
                    {
                        double si = ci + (side == 0 ? -0.42 : 0.42), sj = dj + 1.1;
                        Add(r, SchoolThing.Chair, si - 0.2, sj - 0.2, si + 0.2, sj + 0.2, 9, (int)Heading.North, false);
                        double from = side == 0 ? ci - 1.1 : ci + 1.1;
                        if (col == 0 && side == 0) from = i0 + 0.55;
                        if (col == 2 && side == 1) from = i0 + 8.45;
                        r.Spot(seat, si, sj, from, sj, Heading.North, true);
                    }
                }
            Add(r, SchoolThing.TeacherDesk, i0 + 7.0, 0.55, i0 + 8.6, 1.35, 15, c, true);
            foreach (double i in new[] { 2.4, 4.4, 5.8 }) r.Spot("teach" + c, i0 + i, 1.9, i0 + i, 2.2, Heading.South, false);
            r.Spot("board" + c, i0 + 3.3, 1.2, i0 + 3.3, 1.8, Heading.North, false);
            Add(r, SchoolThing.Cupboard, i0 + 0.3, 9.0, i0 + 2.1, 9.7, 38, c, true);
            Add(r, SchoolThing.Cupboard, i0 + 6.9, 9.0, i0 + 8.7, 9.7, 38, c + 3, true);
            Add(r, SchoolThing.Plant, i0 + 8.1, 8.2, i0 + 8.7, 8.8, 24, c, true);
            Add(r, SchoolThing.Bin, i0 + 0.25, 8.2, i0 + 0.7, 8.65, 9, c, true);
            r.Wall(SchoolThing.Board, true, i0 + 2.25, i0 + 6.75, 10, 36).Seed = c;
            r.Wall(SchoolThing.Clock, true, i0 + 4.0, i0 + 5.0, 40, 50);
            r.Wall(SchoolThing.Window, true, i0 + 0.45, i0 + 1.55, 14, 44);
            r.Wall(SchoolThing.Window, true, i0 + 7.45, i0 + 8.55, 14, 44);
            if (c == 0)
            {
                r.Wall(SchoolThing.Window, false, 3.0, 4.4, 14, 44);
                r.Wall(SchoolThing.Window, false, 6.0, 7.4, 14, 44);
            }
        }

        // ---------- the science lab: two rows of benches, a demonstration bench before the chart ----------

        static void Lab(Interior r)
        {
            double i0 = 27;
            double[] benchI = { 28.0, 32.4 };
            double[] benchJ = { 3.4, 6.1 };
            for (int row = 0; row < 2; row++)
                for (int b = 0; b < 2; b++)
                {
                    Add(r, SchoolThing.LabBench, benchI[b], benchJ[row], benchI[b] + 2.6, benchJ[row] + 0.9, 15, row * 2 + b, true);
                    for (int k = 0; k < 3; k++)
                    {
                        double si = benchI[b] + 0.45 + k * 0.85, sj = benchJ[row] + 1.35;
                        Add(r, SchoolThing.Stool, si - 0.18, sj - 0.18, si + 0.18, sj + 0.18, 8, 0, false);
                        r.Spot("labseat", si, sj, si, row == 0 ? 5.4 : 8.3, Heading.North, true);
                    }
                }
            Add(r, SchoolThing.DemoBench, 29.0, 0.6, 34.0, 1.4, 16, 0, true);
            r.Spot("labteach", 31.5, 2.2, 31.5, 2.5, Heading.South, false);
            r.Spot("labteach", 29.4, 2.2, 29.4, 2.5, Heading.South, false);
            Add(r, SchoolThing.Cupboard, 27.2, 1.5, 27.8, 4.5, 38, 1, true);
            Add(r, SchoolThing.Cupboard, 27.2, 6.0, 27.8, 9.0, 38, 2, true);
            Add(r, SchoolThing.Plant, 35.1, 8.4, 35.7, 9.0, 24, 1, true);
            r.Wall(SchoolThing.Chart, true, 29.6, 33.4, 14, 42);
            r.Wall(SchoolThing.Window, true, i0 + 0.5, i0 + 1.6, 14, 44);
            r.Wall(SchoolThing.Window, true, 34.5, 35.6, 14, 44);
        }

        // ---------- the corridor: lockers along the classrooms, benches and a drinking fountain along the south wall ----------

        static void Corridor(Interior r)
        {
            double[][] lockers = { new[] { 0.3, 3.6 }, new[] { 5.4, 12.6 }, new[] { 14.4, 21.6 }, new[] { 23.4, 30.6 }, new[] { 32.4, 35.8 } };
            int n = 0;
            foreach (double[] l in lockers)
            {
                Add(r, SchoolThing.Locker, l[0], 10.15, l[1], 10.7, 34, n++, true);
                for (double x = l[0] + 0.6; x < l[1] - 0.3; x += 1.8) r.Spot("locker", x, 11.15, x, 11.45, Heading.North, false);
            }
            double[][] benches = { new[] { 6.6, 9.0 }, new[] { 26.4, 28.8 } };
            foreach (double[] b in benches)
            {
                Add(r, SchoolThing.Bench, b[0], 12.2, b[1], 12.85, 8, 0, true);
                r.Spot("bench", b[0] + 0.6, 12.2, b[0] + 0.6, 11.6, Heading.North, true);
                r.Spot("bench", b[0] + 1.8, 12.2, b[0] + 1.8, 11.6, Heading.North, true);
            }
            Add(r, SchoolThing.Fountain, 10.4, 12.3, 11.0, 12.86, 18, 0, true);
            r.Spot("drink", 10.7, 11.95, 10.7, 11.7, Heading.South, false);
            r.Wall(SchoolThing.Clock, false, 11.0, 12.0, 30, 40);
            // where pupils stand and talk in the breaks, and where the cleaner mops
            int k = 0;
            for (double x = 1.5; x < 35; x += 2.3)
                foreach (double j in new[] { 11.55, 12.35 })
                {
                    if (!r.Walkable(x, j) || r.SpotsOf("bench").Exists(delegate(RoomSpot s) { return Math.Abs(s.I - x) < 1.0 && Math.Abs(s.J - j) < 0.8; })) continue;
                    if (x > 10 && x < 11.6 && j > 12) continue;
                    r.Spot("hall", x, j, x, j, (k++ % 2 == 0) ? Heading.South : Heading.North, false);
                }
            for (double x = 2.0; x < 35; x += 4.0) r.Spot("mop", x, 11.9, x, 11.9, Heading.East, false);
        }

        // ---------- the entrance hall: the secretary's counter, a bench for those who wait, a case of cups ----------

        static void Hall(Interior r)
        {
            Add(r, SchoolThing.Counter, 17.6, 15.2, 20.4, 15.9, 16, 0, true);
            r.Spot("secretary", 19.0, 14.6, 20.8, 14.6, Heading.South, false);
            r.Spot("visit", 19.0, 16.55, 19.0, 16.55, Heading.North, false);
            r.Spot("visit", 18.2, 16.55, 18.2, 16.55, Heading.North, false);
            Add(r, SchoolThing.Trophy, 16.2, 17.6, 16.8, 20.2, 36, 0, true);
            Add(r, SchoolThing.Bench, 21.2, 17.6, 21.8, 19.6, 8, 1, true);
            r.Spot("hallwait", 21.5, 18.1, 20.6, 18.1, Heading.West, true);
            r.Spot("hallwait", 21.5, 19.1, 20.6, 19.1, Heading.West, true);
            Add(r, SchoolThing.Plant, 21.1, 13.5, 21.7, 14.1, 24, 2, true);
            Add(r, SchoolThing.Plant, 16.2, 13.5, 16.8, 14.1, 24, 3, true);
            r.Spot("gate", 21.1, 20.9, 20.6, 20.9, Heading.West, false);
            r.Spot("gate", 16.9, 20.9, 17.4, 20.9, Heading.East, false);
        }

        // ---------- the teachers' room: a long table, a coffee corner, pigeonholes along the wall ----------

        static void Staffroom(Interior r)
        {
            Add(r, SchoolThing.Table, 3.0, 16.6, 7.2, 18.0, 12, 0, true);
            for (int k = 0; k < 3; k++)
            {
                double si = 3.8 + k * 1.4;
                Add(r, SchoolThing.Chair, si - 0.2, 16.0 - 0.2, si + 0.2, 16.0 + 0.2, 9, (int)Heading.South, false);
                Add(r, SchoolThing.Chair, si - 0.2, 18.6 - 0.2, si + 0.2, 18.6 + 0.2, 9, (int)Heading.North, false);
                r.Spot("staff", si, 16.0, si, 15.4, Heading.South, true);
                r.Spot("staff", si, 18.6, si, 19.3, Heading.North, true);
            }
            Add(r, SchoolThing.Coffee, 7.4, 13.3, 9.6, 14.0, 17, 0, true);
            r.Spot("coffee", 8.5, 14.6, 8.5, 14.6, Heading.North, false);
            Add(r, SchoolThing.Cupboard, 0.3, 14.6, 1.1, 20.0, 38, 4, true);
            Add(r, SchoolThing.Plant, 9.0, 20.6, 9.6, 21.2, 24, 4, true);
            r.Wall(SchoolThing.Window, false, 14.4, 15.8, 14, 44);
            r.Wall(SchoolThing.Window, false, 17.8, 19.2, 14, 44);
        }

        // ---------- the infirmary: the nurse's desk, a couch, a cabinet, chairs for the sick ----------

        static void Infirmary(Interior r)
        {
            Add(r, SchoolThing.Counter, 14.2, 14.2, 15.9, 14.9, 15, 1, true);
            r.Spot("nurse", 15.05, 15.5, 14.0, 15.5, Heading.North, false);
            Add(r, SchoolThing.Couch, 10.3, 17.2, 11.1, 19.4, 10, 0, true);
            Add(r, SchoolThing.Cupboard, 10.3, 14.0, 10.9, 16.2, 38, 5, true);
            Add(r, SchoolThing.Scale, 14.9, 19.0, 15.5, 19.6, 20, 0, true);
            foreach (double j in new[] { 15.9, 16.9 })
            {
                Add(r, SchoolThing.Chair, 12.3 - 0.2, j - 0.2, 12.3 + 0.2, j + 0.2, 9, (int)Heading.South, false);
                r.Spot("sick", 12.3, j, 12.3, j + 0.55, Heading.South, true);
            }
            Add(r, SchoolThing.Plant, 14.9, 20.6, 15.5, 21.2, 24, 5, true);
        }

        // ---------- the principal's office ----------

        static void Principal(Interior r)
        {
            Add(r, SchoolThing.TeacherDesk, 23.8, 16.4, 26.4, 17.2, 15, 9, true);
            Add(r, SchoolThing.Chair, 25.1 - 0.2, 17.9 - 0.2, 25.1 + 0.2, 17.9 + 0.2, 9, (int)Heading.North, false);
            r.Spot("principal", 25.1, 17.9, 26.9, 17.9, Heading.North, true);
            foreach (double i in new[] { 24.3, 25.9 })
            {
                Add(r, SchoolThing.Chair, i - 0.2, 15.5 - 0.2, i + 0.2, 15.5 + 0.2, 9, (int)Heading.South, false);
                r.Spot("pvisit", i, 15.5, i, 14.9, Heading.South, true);
            }
            Add(r, SchoolThing.Cupboard, 27.3, 14.0, 27.9, 17.5, 38, 6, true);
            Add(r, SchoolThing.Cupboard, 22.2, 14.0, 22.8, 18.5, 38, 7, true);
            Add(r, SchoolThing.Plant, 26.8, 20.6, 27.4, 21.2, 24, 6, true);
        }

        // ---------- the library: shelves along the walls, two stacks, two reading tables of twelve seats, the loan desk ----------

        static void Library(Interior r)
        {
            Add(r, SchoolThing.Shelf, 28.2, 13.8, 28.8, 21.5, 42, 0, true);
            Add(r, SchoolThing.Shelf, 29.0, 13.2, 31.0, 13.8, 42, 2, true);
            Add(r, SchoolThing.Shelf, 33.0, 13.2, 35.8, 13.8, 42, 3, true);
            Add(r, SchoolThing.Stack, 29.6, 20.2, 32.2, 20.8, 40, 0, true);
            Add(r, SchoolThing.Stack, 32.8, 20.2, 35.0, 20.8, 40, 1, true);
            double[] tableI = { 29.2, 32.6 };
            foreach (double ti in tableI)
            {
                Add(r, SchoolThing.Table, ti, 18.0, ti + 2.4, 19.0, 12, 1, true);
                for (int k = 0; k < 3; k++)
                {
                    double si = ti + 0.4 + k * 0.8;
                    Add(r, SchoolThing.Chair, si - 0.2, 17.5 - 0.2, si + 0.2, 17.5 + 0.2, 9, (int)Heading.South, false);
                    Add(r, SchoolThing.Chair, si - 0.2, 19.5 - 0.2, si + 0.2, 19.5 + 0.2, 9, (int)Heading.North, false);
                    r.Spot("readseat", si, 17.5, si, 16.9, Heading.South, true);
                    r.Spot("readseat", si, 19.5, si, 19.8, Heading.North, true);
                }
            }
            Add(r, SchoolThing.Counter, 33.4, 14.9, 35.2, 15.6, 16, 2, true);
            Add(r, SchoolThing.ReturnBox, 32.9, 14.0, 33.3, 14.5, 12, 0, true);
            r.Spot("librarian", 34.3, 16.3, 33.0, 16.3, Heading.North, false);
            r.Spot("loan", 34.3, 14.3, 34.3, 14.3, Heading.South, false);
            r.Spot("libteach", 31.0, 15.4, 31.0, 15.4, Heading.South, false);
            foreach (double j in new[] { 14.6, 16.1, 17.1 }) r.Spot("shelf", 29.3, j, 29.3, j, Heading.West, false);
            foreach (double i in new[] { 30.4, 31.6, 33.4, 34.6 }) r.Spot("shelf", i, 21.3, i, 21.3, Heading.North, false);
            Add(r, SchoolThing.Plant, 35.2, 20.9, 35.8, 21.5, 24, 7, true);
        }
    }
}
