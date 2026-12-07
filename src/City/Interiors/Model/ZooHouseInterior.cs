// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    static class ZooThing
    {
        public const int Tank = 1, Bench = 2, Sign = 3, Plant = 4, Bin = 5, Pool = 6, Tree = 7, Rock = 8, Column = 9, ExamTable = 10, Pen = 11, Cabinet = 12, Desk = 13, FoodBench = 14,
            Shelf = 15, Rack = 16, Till = 17, Bar = 18, Table = 19, Chair = 20, ChairBack = 21, Toy = 22, Rail = 23, Perch = 24, Scale = 25;
    }

    static class ZooRoomWall
    {
        public const int Window = 1, Tank = 2, GreatTank = 3, Poster = 4, Board = 5, Door = 6, Shelves = 7, Clock = 8, Net = 9;
    }

    /// <summary>
    /// The houses of the zoo (docs/rework/10, phase 20b), one room each: 0 the reptile house with its terrariums, a crocodile pool and a tortoise pen; 1 the aquarium with the great
    /// window, small tanks, two round tanks and a touch pool; 2 the aviary one walks into, with trees, a pond with flamingos and birds in the air; 3 the clinic with its recovery
    /// pens, the examining table and the food kitchen, which visitors watch from behind a rail; 4 the shop and the café. Pure rules.
    /// </summary>
    static class ZooHouseInterior
    {
        public const int Reptiles = 0, Aquarium = 1, Aviary = 2, Clinic = 3, Shop = 4, Variants = 5;
        public const int Stations = 2, ClassSize = 6;

        public static Interior Make(int variant)
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.ZooHouse; r.Variant = Math.Max(0, Math.Min(Variants - 1, variant));
            r.W = 24; r.D = 16;
            r.DoorFrom = 10.5; r.DoorTo = 13.5;
            if (r.Variant == Reptiles) MakeReptiles(r);
            else if (r.Variant == Aquarium) MakeAquarium(r);
            else if (r.Variant == Aviary) MakeAviary(r);
            else if (r.Variant == Clinic) MakeClinic(r);
            else MakeShop(r);
            return r;
        }

        static RoomThing Add(Interior r, int kind, double i0, double j0, double i1, double j1, double height, int seed)
        {
            RoomThing t = r.Add(kind, i0, j0, i1, j1, height);
            t.Seed = seed;
            return t;
        }

        static void Look(Interior r, double i, double j, Heading face) { r.Spot("look", i, j, i, j, face, false); }

        static void Work(Interior r, double i, double j, Heading face) { r.Spot("work", i, j, i, j, face, false); }

        // a bench along i with its seats, looked from the side given
        static void Bench(Interior r, double i, double j, double wide, bool north)
        {
            Add(r, ZooThing.Bench, i, j, i + wide, j + 0.6, 9, north ? 0 : 1);
            for (double a = i + 0.45; a < i + wide - 0.3; a += 0.85)
                r.Spot("bench", a, j + 0.3, a, north ? j + 1.15 : j - 0.55, north ? Heading.North : Heading.South, true);
        }

        // where a class stands at a station: the teacher with its back to what is shown, the pupils in two rows facing it
        static void Station(Interior r, int station, double i, double j)
        {
            r.Spot("lead" + station, i + 1.9, j, i + 1.9, j, Heading.South, false);
            for (int k = 0; k < ClassSize; k++)
            {
                double a = i - 0.9 + (k % 3) * 0.9, b = j + 0.75 + (k / 3) * 0.7;
                r.Spot("group" + station, a, b, a, b, Heading.North, false);
            }
        }

        static void Corners(Interior r)
        {
            Add(r, ZooThing.Plant, 0.15, 15.15, 0.85, 15.85, 22, 0);
            Add(r, ZooThing.Plant, 23.15, 15.15, 23.85, 15.85, 22, 1);
            Add(r, ZooThing.Bin, 14.2, 15.3, 14.7, 15.8, 10, 0);
        }

        static void MakeReptiles(Interior r)
        {
            // terrariums in the two far walls
            for (int k = 0; k < 5; k++)
            {
                double a = 1.2 + k * 4.5;
                r.Wall(ZooRoomWall.Tank, true, a, a + 3.4, 11, 38).Seed = k;
                Look(r, a + 0.9, 0.9, Heading.North); Look(r, a + 2.4, 0.9, Heading.North);
            }
            for (int k = 0; k < 3; k++)
            {
                double a = 2.2 + k * 4.4;
                r.Wall(ZooRoomWall.Tank, false, a, a + 3.0, 11, 38).Seed = 5 + k;
                Look(r, 0.9, a + 1.5, Heading.West);
            }
            // the crocodile pool and the tortoise pen, with a rail of their own
            Add(r, ZooThing.Pool, 5.0, 4.2, 12.0, 7.8, 12, 0);
            for (double a = 6.2; a < 11.5; a += 1.7) { Look(r, a, 8.5, Heading.North); Look(r, a, 3.5, Heading.South); }
            Add(r, ZooThing.Pool, 15.5, 4.2, 20.5, 7.8, 12, 1);
            for (double a = 16.4; a < 20.0; a += 1.5) { Look(r, a, 8.5, Heading.North); Look(r, a, 3.5, Heading.South); }
            Work(r, 13.0, 6.0, Heading.West); Work(r, 14.5, 6.0, Heading.East); Work(r, 21.5, 6.0, Heading.West); Work(r, 3.9, 6.0, Heading.East);
            // two glass cases that stand free
            Add(r, ZooThing.Tank, 3.6, 11.0, 6.2, 12.2, 30, 0);
            Add(r, ZooThing.Tank, 17.4, 11.0, 20.0, 12.2, 30, 1);
            foreach (double a in new[] { 4.3, 5.5, 18.1, 19.3 }) { Look(r, a, 12.9, Heading.North); Look(r, a, 10.3, Heading.South); }
            Station(r, 0, 8.4, 8.9);
            Station(r, 1, 14.4, 10.6);
            Bench(r, 7.6, 14.6, 2.4, true);
            Add(r, ZooThing.Rock, 22.4, 11.0, 23.8, 12.4, 18, 0);
            Add(r, ZooThing.Sign, 13.4, 3.9, 13.8, 4.3, 18, 0);
            r.Wall(ZooRoomWall.Door, false, 14.4, 15.7, 0, 36);
            Corners(r);
        }

        static void MakeAquarium(Interior r)
        {
            // the great window across the far wall, with benches before it
            r.Wall(ZooRoomWall.GreatTank, true, 1.6, 22.4, 7, 47);
            for (double a = 2.6; a < 22; a += 1.9) Look(r, a, 0.9, Heading.North);
            Bench(r, 5.0, 3.6, 4.4, true);
            Bench(r, 14.6, 3.6, 4.4, true);
            for (int k = 0; k < 3; k++)
            {
                double a = 2.2 + k * 4.4;
                r.Wall(ZooRoomWall.Tank, false, a, a + 3.0, 12, 38).Seed = k;
                Look(r, 0.9, a + 1.0, Heading.West); Look(r, 0.9, a + 2.2, Heading.West);
            }
            // two round tanks one walks around, and a shallow pool to look down into
            for (int k = 0; k < 2; k++)
            {
                double a = k == 0 ? 5.4 : 17.0;
                Add(r, ZooThing.Column, a, 7.6, a + 1.6, 9.2, 44, k);
                Look(r, a + 0.8, 10.0, Heading.North); Look(r, a + 0.8, 6.8, Heading.South); Look(r, a - 0.8, 8.4, Heading.East); Look(r, a + 2.4, 8.4, Heading.West);
            }
            Add(r, ZooThing.Pool, 9.6, 11.0, 14.4, 12.8, 8, 2);
            for (double a = 10.3; a < 14.0; a += 1.1) { Look(r, a, 13.5, Heading.North); Look(r, a, 10.3, Heading.South); }
            Work(r, 8.6, 11.9, Heading.East); Work(r, 15.4, 11.9, Heading.West); Work(r, 22.6, 2.2, Heading.North); Work(r, 3.6, 14.2, Heading.West);
            Station(r, 0, 8.6, 1.8);
            Station(r, 1, 17.6, 11.4);
            Add(r, ZooThing.Sign, 11.8, 6.0, 12.2, 6.4, 18, 1);
            r.Wall(ZooRoomWall.Door, false, 14.4, 15.7, 0, 36);
            Corners(r);
        }

        static void MakeAviary(Interior r)
        {
            // net all round, trees, a pond with long legged birds, perches
            for (int k = 0; k < 6; k++) r.Wall(ZooRoomWall.Net, true, 0.2 + k * 4.0, 3.8 + k * 4.0, 2, 50).Seed = k;
            for (int k = 0; k < 4; k++) r.Wall(ZooRoomWall.Net, false, 0.2 + k * 3.5, 3.4 + k * 3.5, 2, 50).Seed = k + 6;
            Add(r, ZooThing.Pool, 8.0, 3.0, 16.0, 6.6, 6, 3);
            for (double a = 8.8; a < 15.6; a += 1.4) Look(r, a, 7.3, Heading.North);
            Look(r, 7.2, 4.0, Heading.East); Look(r, 7.2, 5.4, Heading.East); Look(r, 16.8, 4.0, Heading.West); Look(r, 16.8, 5.4, Heading.West);
            int tree = 0;
            foreach (double[] at in new[] { new[] { 1.6, 1.6 }, new[] { 4.6, 4.4 }, new[] { 19.0, 1.6 }, new[] { 21.2, 5.4 }, new[] { 2.0, 9.8 }, new[] { 20.6, 11.0 } })
            {
                Add(r, ZooThing.Tree, at[0], at[1], at[0] + 1.2, at[1] + 1.2, 46, tree++);
                Look(r, at[0] + 0.6, at[1] + 2.0, Heading.North);
            }
            Add(r, ZooThing.Perch, 6.0, 9.6, 7.8, 10.2, 22, 0);
            Add(r, ZooThing.Perch, 16.4, 9.0, 18.2, 9.6, 22, 1);
            Look(r, 17.9, 3.9, Heading.North); Look(r, 6.0, 3.1, Heading.North);          // the rocks
            foreach (double a in new[] { 6.4, 7.4 }) Look(r, a, 10.9, Heading.North);
            foreach (double a in new[] { 16.8, 17.8 }) Look(r, a, 10.3, Heading.North);
            Add(r, ZooThing.Rock, 17.4, 2.2, 18.4, 3.2, 12, 1);
            Add(r, ZooThing.Rock, 5.4, 1.4, 6.6, 2.4, 14, 2);
            Bench(r, 8.2, 13.4, 2.6, true);
            Bench(r, 14.0, 13.4, 2.6, true);
            Work(r, 12.0, 8.4, Heading.North); Work(r, 18.0, 6.8, Heading.North); Work(r, 4.0, 7.6, Heading.North); Work(r, 3.8, 13.0, Heading.West);
            Station(r, 0, 9.4, 9.0);
            Station(r, 1, 3.0, 11.6);
            Corners(r);
        }

        static void MakeClinic(Interior r)
        {
            // recovery pens along the far wall, each with somebody in it
            int pen = 0;
            foreach (double a in new[] { 0.8, 4.9, 15.4, 19.5 })
            {
                Add(r, ZooThing.Pen, a, 0.2, a + 3.4, 2.4, 14, pen++);
                Work(r, a + 1.7, 3.1, Heading.North);
            }
            r.Wall(ZooRoomWall.Window, true, 9.2, 11.4, 20, 42);
            r.Wall(ZooRoomWall.Board, true, 11.9, 14.6, 18, 44);
            r.Wall(ZooRoomWall.Clock, false, 1.0, 2.0, 30, 46);
            for (int k = 0; k < 3; k++) { double a = 3.4 + k * 2.0; Add(r, ZooThing.Cabinet, 0, a, 0.8, a + 1.7, 28, k); }
            Add(r, ZooThing.ExamTable, 9.2, 6.0, 11.6, 7.4, 16, 0);
            r.Spot("vet", 10.4, 5.4, 10.4, 5.4, Heading.South, false);
            r.Spot("help", 8.5, 6.7, 8.5, 6.7, Heading.East, false);
            r.Spot("help", 12.3, 6.7, 12.3, 6.7, Heading.West, false);
            Add(r, ZooThing.Scale, 14.4, 6.2, 15.8, 7.2, 8, 0);
            r.Spot("help", 15.1, 7.9, 15.1, 7.9, Heading.North, false);
            Add(r, ZooThing.Desk, 18.4, 8.4, 21.2, 9.4, 14, 0);
            r.Spot("desk", 19.8, 7.8, 19.8, 7.8, Heading.South, false);
            Add(r, ZooThing.FoodBench, 2.2, 9.8, 6.8, 10.8, 15, 0);
            r.Spot("food", 3.4, 9.2, 3.4, 9.2, Heading.South, false);
            r.Spot("food", 5.4, 9.2, 5.4, 9.2, Heading.South, false);
            // the rail between the staff and those who watch
            Add(r, ZooThing.Rail, 0.0, 12.4, 22.4, 12.6, 14, 0);
            for (double a = 1.8; a < 21.6; a += 1.5) Look(r, a, 13.2, Heading.North);
            Bench(r, 4.0, 14.6, 2.6, true);
            Bench(r, 16.4, 14.6, 2.6, true);
            r.Wall(ZooRoomWall.Door, false, 10.0, 11.3, 0, 36);
            Corners(r);
        }

        static void MakeShop(Interior r)
        {
            // the shop on the left: shelves, a great soft giraffe, cards and the till
            r.Wall(ZooRoomWall.Shelves, true, 0.8, 4.4, 14, 44).Seed = 0;
            r.Wall(ZooRoomWall.Shelves, true, 5.0, 8.6, 14, 44).Seed = 1;
            r.Wall(ZooRoomWall.Poster, true, 9.2, 10.8, 18, 42);
            for (int k = 0; k < 2; k++)
            {
                double a = 1.6 + k * 4.2;
                Add(r, ZooThing.Shelf, 0, a, 0.8, a + 3.2, 26, k);
                r.Spot("browse", 1.4, a + 0.9, 1.4, a + 0.9, Heading.West, false);
                r.Spot("browse", 1.4, a + 2.3, 1.4, a + 2.3, Heading.West, false);
            }
            for (int k = 0; k < 2; k++)
            {
                double b = 3.4 + k * 3.4;
                Add(r, ZooThing.Shelf, 4.0, b, 7.2, b + 0.8, 18, 2 + k);
                r.Spot("browse", 4.8, b + 1.4, 4.8, b + 1.4, Heading.North, false);
                r.Spot("browse", 6.4, b + 1.4, 6.4, b + 1.4, Heading.North, false);
            }
            Add(r, ZooThing.Toy, 9.0, 1.4, 10.0, 2.4, 44, 0);
            r.Spot("browse", 9.5, 3.1, 9.5, 3.1, Heading.North, false);
            Add(r, ZooThing.Rack, 8.8, 5.6, 9.4, 6.8, 22, 0);
            r.Spot("browse", 10.1, 6.2, 10.1, 6.2, Heading.West, false);
            Add(r, ZooThing.Till, 3.0, 12.0, 6.4, 12.8, 15, 0);
            r.Spot("cashier", 4.2, 11.3, 4.2, 11.3, Heading.South, false);
            for (int k = 0; k < 3; k++) r.Spot("till", 4.2 + k * 0.9, 13.5, 4.2 + k * 0.9, 13.5, Heading.North, false);
            // the café on the right
            Add(r, ZooThing.Bar, 15.6, 2.0, 22.4, 2.8, 17, 0);
            r.Spot("barista", 17.2, 1.3, 17.2, 1.3, Heading.South, false);
            r.Spot("barista", 20.8, 1.3, 20.8, 1.3, Heading.South, false);
            r.Wall(ZooRoomWall.Board, true, 16.0, 19.0, 20, 46);
            r.Wall(ZooRoomWall.Window, true, 20.0, 22.6, 18, 44);
            for (int k = 0; k < 3; k++) r.Spot("barq", 16.6 + k * 1.5, 3.5, 16.6 + k * 1.5, 3.5, Heading.North, false);
            int table = 0;
            foreach (double[] at in new[] { new[] { 14.8, 6.4 }, new[] { 18.4, 6.4 }, new[] { 22.0, 6.4 }, new[] { 14.8, 10.0 }, new[] { 18.4, 10.0 }, new[] { 22.0, 10.0 }, new[] { 18.4, 13.4 }, new[] { 22.0, 13.4 } })
            {
                double i = at[0], j = at[1];
                Add(r, ZooThing.Table, i - 0.35, j - 0.35, i + 0.35, j + 0.35, 11, table++);
                foreach (int side in new[] { -1, 1 })
                {
                    double ci = i + side * 0.75;
                    r.Add(ZooThing.Chair, ci - 0.2, j - 0.2, ci + 0.2, j + 0.2, 8).Solid = false;
                    RoomThing back = r.Add(ZooThing.ChairBack, ci + side * 0.2 - 0.04, j - 0.2, ci + side * 0.2 + 0.04, j + 0.2, 18);
                    back.Solid = false; back.Seed = side;
                    r.Spot("seat", ci, j, ci, j + 0.8, side < 0 ? Heading.East : Heading.West, true);
                }
            }
            Work(r, 12.0, 8.0, Heading.South); Work(r, 2.4, 14.2, Heading.East); Work(r, 12.4, 12.6, Heading.West); Work(r, 23.2, 4.4, Heading.North);
            Corners(r);
        }
    }
}
