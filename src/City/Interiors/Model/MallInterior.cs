// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>What stands in the mall and hangs on its walls (the numbers the painter knows).</summary>
    static class MallThing
    {
        public const int Fountain = 1, Bench = 2, BenchBack = 3, Plant = 4, Info = 5, Stand = 6, Cart = 7, EscUp = 8, EscDown = 9, Lift = 10, Void = 11, Rail = 12,
                         Shelf = 13, ShopGlass = 14, Partition = 15, Display = 16, ShopSign = 17, FoodCounter = 18, Kitchen = 19, Table = 20, Stool = 21, PlayFence = 22,
                         Slide = 23, BallPit = 24, TicketBooth = 25, Popcorn = 26, Arcade = 27, Claw = 28, Hockey = 29;
        public const int HallDoor = 101, Poster = 102, Menu = 103, Banner = 104, Window = 105;
    }

    /// <summary>
    /// The four floors of the shopping mall (docs/rework/08-ic-mekanlar.md), 22 by 18 tiles each. Every floor goes round an atrium: on the ground floor a fountain, above
    /// it a void with a railing through which one sees below. Two escalators on the right join a floor with the one above, and a glass lift stands near the far right.
    /// Floor 0: shops along the two far walls, information, stands and an ice cream cart. Floor 1: more shops. Floor 2: the food court and a play corner. Floor 3: the
    /// cinema with its ticket booth, popcorn and three halls, and the games.
    /// </summary>
    static class MallInterior
    {
        public const int Floors = 4, NorthShops = 4, WestShops = 3, Counters = 5, Halls = 3, Machines = 7;
        public const double DoorFrom = 9.4, DoorTo = 12.4;
        public const double VoidI0 = 8.0, VoidI1 = 13.6, VoidJ0 = 6.2, VoidJ1 = 10.4;
        // the escalators rise towards the far left: they are boarded at their right end (the foot) and left at their left end, above
        public const double EscFoot = 18.6, EscLow = 18.0, EscHigh = 14.4, EscExit = 13.9, EscUpJ = 11.3, EscDownJ = 12.9, EscRise = 40;
        public const double LiftI0 = 18.8, LiftI1 = 20.6, LiftJ0 = 3.6, LiftJ1 = 5.4, LiftDoorI = 19.7, LiftDoorJ = 5.95;

        /// <summary>The left end of a shop on the far wall, and the far end of a shop on the left wall.</summary>
        public static double NorthI(int k) { return 2.9 + k * 4.7; }
        public static double WestJ(int k) { return 3.2 + k * 4.9; }
        public static double CounterI(int k) { return 2.6 + k * 3.7; }
        public static double HallI(int k) { return 12.0 + k * 2.6; }

        /// <summary>What a shop sells: 0 clothes, 1 shoes, 2 jewellery, 3 phones, 4 bags, 5 glasses, 6 gifts (ground floor); 7 books, 8 toys, 9 beauty, 10 sport, 11 home, 12 music, 13 sweets (first).</summary>
        public static int Trade(int floor, bool north, int k) { return floor * 7 + (north ? k : NorthShops + k); }

        public static Interior Make(int floor)
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.Mall; r.Variant = floor; r.W = 22; r.D = 18;
            if (floor == 0) { r.DoorFrom = DoorFrom; r.DoorTo = DoorTo; } else { r.DoorFrom = r.DoorTo = r.W; }

            // the lift
            RoomThing lift = r.Add(MallThing.Lift, LiftI0, LiftJ0, LiftI1, LiftJ1, 50);
            r.Portal(lift, InteriorKind.Mall, (floor + 1) % Floors);
            r.Spot("liftwait", 19.2, 6.2, 19.2, 6.2, Heading.North, false);
            r.Spot("liftwait", 20.3, 6.2, 20.3, 6.2, Heading.North, false);
            r.Spot("liftwait", 19.75, 7.0, 19.75, 7.0, Heading.North, false);

            // the escalators to the floor above; on the top floor the well they come up through
            if (floor < Floors - 1)
            {
                RoomThing up = r.Add(MallThing.EscUp, EscHigh, 10.8, EscLow, 11.8, 42);
                RoomThing down = r.Add(MallThing.EscDown, EscHigh, 12.4, EscLow, 13.4, 42);
                r.Portal(up, InteriorKind.Mall, floor + 1);
                r.Portal(down, InteriorKind.Mall, floor > 0 ? floor - 1 : floor + 1);
            }
            else
            {
                r.Add(MallThing.Void, EscHigh, 10.9, EscLow - 0.1, 13.3, 0).Seed = 1;
                Rail(r, EscHigh, 10.8, EscLow, 10.9); Rail(r, EscHigh, 13.3, EscLow, 13.4); Rail(r, EscLow - 0.1, 10.9, EscLow, 13.3);
                r.Portal(r.Things[r.Things.Count - 4], InteriorKind.Mall, floor - 1);
            }

            // the atrium
            if (floor == 0) r.Add(MallThing.Fountain, 8.4, 6.5, 13.2, 10.1, 14);
            else
            {
                r.Add(MallThing.Void, VoidI0 + 0.1, VoidJ0 + 0.1, VoidI1 - 0.1, VoidJ1 - 0.1, 0);
                Rail(r, VoidI0, VoidJ0, VoidI1, VoidJ0 + 0.1); Rail(r, VoidI0, VoidJ1 - 0.1, VoidI1, VoidJ1);
                Rail(r, VoidI0, VoidJ0 + 0.1, VoidI0 + 0.1, VoidJ1 - 0.1); Rail(r, VoidI1 - 0.1, VoidJ0 + 0.1, VoidI1, VoidJ1 - 0.1);
                foreach (double i in new[] { 9.4, 11.8 }) r.Spot("rail", i, 10.9, i, 10.9, Heading.North, false);
                r.Spot("rail", 7.5, 8.3, 7.5, 8.3, Heading.East, false);
            }
            // benches on both sides of the atrium
            r.Add(MallThing.Bench, 9.2, 4.6, 12.4, 5.15, 6);
            RoomThing back = r.Add(MallThing.BenchBack, 9.2, 4.47, 12.4, 4.58, 13); back.Solid = false;
            foreach (double i in new[] { 9.7, 10.8, 11.9 }) r.Spot("bench", i, 4.9, i, 5.65, Heading.South, true);
            r.Add(MallThing.Bench, 9.2, 11.6, 12.4, 12.15, 6).Seed = 1;
            RoomThing back2 = r.Add(MallThing.BenchBack, 9.2, 12.17, 12.4, 12.28, 13); back2.Solid = false;
            foreach (double i in new[] { 9.7, 10.8, 11.9 }) r.Spot("bench", i, 11.85, i, 11.2, Heading.North, true);
            r.Add(MallThing.Plant, 7.1, 4.6, 7.65, 5.15, 22);
            r.Add(MallThing.Plant, 14.0, 4.6, 14.55, 5.15, 22).Seed = 1;
            r.Add(MallThing.Plant, 7.1, 11.6, 7.65, 12.15, 22).Seed = 1;
            r.Add(MallThing.Plant, 21.3, 17.2, 21.85, 17.75, 22);

            if (floor <= 1) Shops(r, floor);
            if (floor == 0)
            {
                r.Add(MallThing.Info, 4.6, 13.4, 6.4, 14.1, 13);
                r.Spot("clerk", 5.5, 13.0, 5.5, 13.0, Heading.South, false);
                r.Spot("info", 5.5, 14.6, 5.5, 14.6, Heading.North, false);
                r.Add(MallThing.Stand, 4.2, 8.4, 5.6, 9.4, 20);
                r.Spot("stand", 4.9, 9.95, 4.9, 9.95, Heading.North, false);
                r.Add(MallThing.Cart, 18.8, 14.8, 20.3, 15.6, 24);
                r.Spot("clerk", 19.55, 14.4, 19.55, 14.4, Heading.South, false);
                r.Spot("cart", 19.55, 16.15, 19.55, 16.15, Heading.North, false);
                r.Add(MallThing.Bench, 15.2, 16.2, 17.8, 16.75, 6);
                RoomThing seatBack = r.Add(MallThing.BenchBack, 15.2, 16.77, 17.8, 16.88, 13); seatBack.Solid = false;
                foreach (double i in new[] { 15.8, 17.2 }) r.Spot("bench", i, 16.45, i, 15.75, Heading.North, true);
                r.Spot("door", 10.9, 17.5, 10.9, 17.5, Heading.South, false);
            }
            else if (floor == 1)
            {
                r.Add(MallThing.Stand, 4.2, 12.6, 5.6, 13.6, 20).Seed = 1;
                r.Spot("stand", 4.9, 14.15, 4.9, 14.15, Heading.North, false);
                r.Add(MallThing.Stand, 17.4, 15.0, 18.8, 16.0, 20).Seed = 2;
                r.Spot("stand", 18.1, 16.55, 18.1, 16.55, Heading.North, false);
            }
            else if (floor == 2) FoodCourt(r);
            else Cinema(r);

            // banners on the far wall of the upper floors, a window over the left one
            if (floor >= 2) r.Wall(MallThing.Window, false, 15.2, 17.4, 16, 44);
            return r;
        }

        static void Rail(Interior r, double i0, double j0, double i1, double j1) { r.Add(MallThing.Rail, i0, j0, i1, j1, 12); }

        // shops along the two far walls: shelves at the back, a glass front with its door, a display on either side of it, a sign over it
        static void Shops(Interior r, int floor)
        {
            for (int k = 0; k < NorthShops; k++)
            {
                double i = NorthI(k);
                int trade = Trade(floor, true, k);
                r.Add(MallThing.Partition, i - 0.25, 0.1, i - 0.1, 2.3, 24);
                r.Add(MallThing.Shelf, i + 0.15, 0.1, i + 4.05, 0.65, 28).Seed = trade;
                r.Add(MallThing.ShopGlass, i, 2.15, i + 1.4, 2.3, 22);
                r.Add(MallThing.ShopGlass, i + 2.8, 2.15, i + 4.2, 2.3, 22);
                r.Add(MallThing.Display, i + 0.2, 1.45, i + 0.85, 1.95, 18).Seed = trade;
                r.Add(MallThing.Display, i + 3.35, 1.45, i + 4.0, 1.95, 18).Seed = trade + 100;
                RoomThing sign = r.Add(MallThing.ShopSign, i, 2.15, i + 4.2, 2.3, 32); sign.Z0 = 23; sign.Solid = false; sign.Seed = trade;
                r.Spot("assistant", i + 1.3, 1.0, i + 1.3, 1.0, Heading.South, false);
                r.Spot("browse", i + 1.6, 1.15, i + 1.6, 1.15, Heading.North, false);
                r.Spot("browse", i + 2.7, 1.15, i + 2.7, 1.15, Heading.North, false);
                r.Spot("window", i + 0.7, 2.75, i + 0.7, 2.75, Heading.North, false);
                r.Spot("window", i + 3.5, 2.75, i + 3.5, 2.75, Heading.North, false);
            }
            for (int k = 0; k < WestShops; k++)
            {
                double j = WestJ(k);
                int trade = Trade(floor, false, k);
                r.Add(MallThing.Partition, 0.1, j - 0.25, 2.3, j - 0.1, 24).Seed = 1;
                r.Add(MallThing.Shelf, 0.1, j + 0.15, 0.65, j + 4.05, 28).Seed = trade;
                r.Add(MallThing.ShopGlass, 2.15, j, 2.3, j + 1.4, 22).Seed = 1;
                r.Add(MallThing.ShopGlass, 2.15, j + 2.8, 2.3, j + 4.2, 22).Seed = 1;
                r.Add(MallThing.Display, 1.45, j + 0.2, 1.95, j + 0.85, 18).Seed = trade;
                r.Add(MallThing.Display, 1.45, j + 3.35, 1.95, j + 4.0, 18).Seed = trade + 100;
                RoomThing sign = r.Add(MallThing.ShopSign, 2.15, j, 2.3, j + 4.2, 32); sign.Z0 = 23; sign.Solid = false; sign.Seed = trade;
                r.Spot("assistant", 1.0, j + 1.3, 1.0, j + 1.3, Heading.East, false);
                r.Spot("browse", 1.15, j + 1.6, 1.15, j + 1.6, Heading.West, false);
                r.Spot("browse", 1.15, j + 2.7, 1.15, j + 2.7, Heading.West, false);
                r.Spot("window", 2.75, j + 0.7, 2.75, j + 0.7, Heading.West, false);
                r.Spot("window", 2.75, j + 3.5, 2.75, j + 3.5, Heading.West, false);
            }
        }

        static void FoodCourt(Interior r)
        {
            for (int k = 0; k < Counters; k++)
            {
                double i = CounterI(k);
                r.Add(MallThing.Kitchen, i + 0.1, 0.1, i + 3.1, 0.55, 17).Seed = k;
                r.Add(MallThing.FoodCounter, i, 1.55, i + 3.2, 2.2, 14).Seed = k;
                r.Spot("cook", i + 1.6, 1.05, i + 1.6, 1.05, Heading.South, false);
                r.Spot("food", i + 1.6, 2.75, i + 1.6, 2.75, Heading.North, false);
                r.Spot("foodq", i + 1.6, 3.35, i + 1.6, 3.35, Heading.North, false);
                r.Wall(MallThing.Menu, true, i + 0.2, i + 3.0, 26, 46);
                r.Walls[r.Walls.Count - 1].Seed = k;
            }
            double[][] tables = { new[] { 2.2, 6.2 }, new[] { 5.0, 6.2 }, new[] { 2.2, 8.9 }, new[] { 5.0, 8.9 }, new[] { 2.2, 11.6 }, new[] { 5.0, 11.6 }, new[] { 2.2, 14.3 }, new[] { 5.0, 14.3 },
                                  new[] { 8.2, 14.6 }, new[] { 11.4, 14.6 }, new[] { 14.4, 15.6 }, new[] { 16.2, 7.6 } };
            for (int n = 0; n < tables.Length; n++)
            {
                double ci = tables[n][0], cj = tables[n][1];
                r.Add(MallThing.Table, ci - 0.38, cj - 0.38, ci + 0.38, cj + 0.38, 10).Seed = n;
                double[][] around = { new[] { -0.75, 0.0 }, new[] { 0.75, 0.0 }, new[] { 0.0, -0.75 }, new[] { 0.0, 0.75 } };
                Heading[] facing = { Heading.East, Heading.West, Heading.South, Heading.North };
                for (int s = 0; s < 4; s++)
                {
                    double i = ci + around[s][0], j = cj + around[s][1];
                    RoomThing stool = r.Add(MallThing.Stool, i - 0.17, j - 0.17, i + 0.17, j + 0.17, 5); stool.Solid = false; stool.Seed = (n + s) % 4;
                    r.Spot("table", i, j, ci + around[s][0] * 1.7, cj + around[s][1] * 1.7, facing[s], true);
                }
            }
            // the children's corner: a low fence with its way in, a slide, a pool of balls
            r.Add(MallThing.PlayFence, 18.6, 13.9, 22.0, 14.05, 9);
            r.Add(MallThing.PlayFence, 18.6, 14.05, 18.75, 14.9, 9).Seed = 1;
            r.Add(MallThing.PlayFence, 18.6, 16.0, 18.75, 18.0, 9).Seed = 1;
            r.Add(MallThing.Slide, 20.5, 14.4, 21.8, 15.5, 22);
            r.Add(MallThing.BallPit, 19.6, 15.9, 21.2, 17.2, 5);
            r.Spot("play", 19.4, 14.6, 19.4, 14.6, Heading.East, false);
            r.Spot("play", 19.35, 15.45, 19.35, 15.45, Heading.East, false);
            r.Spot("play", 20.4, 16.55, 19.2, 16.4, Heading.South, true);
            r.Spot("play", 19.2, 17.35, 19.2, 17.35, Heading.East, false);
        }

        static void Cinema(Interior r)
        {
            r.Add(MallThing.TicketBooth, 2.6, 1.2, 6.4, 1.9, 24);
            r.Add(MallThing.Popcorn, 7.2, 1.2, 10.4, 1.9, 24);
            foreach (double i in new[] { 3.6, 5.4 })
            {
                r.Spot("cashier", i, 0.65, i, 0.65, Heading.South, false);
                r.Spot("ticket", i, 2.45, i, 2.45, Heading.North, false);
            }
            r.Spot("cashier", 8.8, 0.65, 8.8, 0.65, Heading.South, false);
            r.Spot("popcorn", 8.8, 2.45, 8.8, 2.45, Heading.North, false);
            for (int k = 0; k < Halls; k++)
            {
                double c = HallI(k) + 0.9;
                r.Wall(MallThing.HallDoor, true, HallI(k), HallI(k) + 1.8, 0, 38);
                r.Walls[r.Walls.Count - 1].Seed = k;
                foreach (double j in new[] { 1.2, 2.2 }) foreach (double di in new[] { -0.45, 0.45 }) r.Spot("hall" + k, c + di, j, c + di, j, Heading.North, false);
            }
            r.Wall(MallThing.Poster, true, 10.75, 11.75, 18, 42);
            r.Wall(MallThing.Poster, true, 20.0, 21.6, 18, 42);
            r.Walls[r.Walls.Count - 1].Seed = 1;
            r.Wall(MallThing.Banner, true, 3.0, 6.0, 34, 46);
            r.Wall(MallThing.Banner, true, 7.4, 10.2, 34, 46);
            r.Walls[r.Walls.Count - 1].Seed = 1;
            for (int k = 0; k < Machines; k++)
            {
                double j = 4.0 + k * 1.3;
                r.Add(MallThing.Arcade, 0.1, j, 0.95, j + 0.9, 27).Seed = k;
                r.Spot("arcade", 1.45, j + 0.45, 1.45, j + 0.45, Heading.West, false);
            }
            r.Add(MallThing.Claw, 3.6, 9.3, 4.5, 10.2, 29);
            r.Spot("claw", 4.05, 10.75, 4.05, 10.75, Heading.North, false);
            r.Add(MallThing.Hockey, 3.4, 12.6, 5.4, 13.8, 10);
            r.Spot("hockey", 2.9, 13.2, 2.9, 13.2, Heading.East, false);
            r.Spot("hockey", 5.9, 13.2, 5.9, 13.2, Heading.West, false);
        }
    }
}
