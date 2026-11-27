// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>What stands in a market and hangs on its walls (the numbers the painter knows).</summary>
    static class MarketThing
    {
        public const int BreadRack = 1, BreadCounter = 2, Fridge = 3, ChestFreezer = 4, Aisle = 5, Crates = 6, Island = 7, Scale = 8, DeliCounter = 9, DeliShelf = 10,
                         Checkout = 11, Chair = 12, Baskets = 13, Carts = 14, Promo = 15, Water = 16, Plant = 17;
        public const int Window = 101, Sign = 102, Board = 103, Clock = 104, Poster = 105, Depot = 106;
        // what a board on the wall says
        public const int DairyBoard = 0, BakeryBoard = 1, GreenBoard = 2;
    }

    /// <summary>
    /// The neighbourhood market (docs/rework/08-ic-mekanlar.md), 16 by 12 tiles. The way in is on the left of the front wall, the baskets and carts beside it; the bakery in
    /// the far left corner, the cold shelves along the far wall with the door to the store room, the greengrocer along the left wall, four rows of shelves in the middle,
    /// the butcher's counter on the right and three tills before the way out. Which building it is (the variant) decides the colours and the goods.
    /// </summary>
    static class MarketInterior
    {
        public const double DoorFrom = 1.0, DoorTo = 3.4;
        public const int Lanes = 3, Aisles = 4, Fridges = 8;
        public const double TillJ0 = 8.8, TillJ1 = 10.6;

        /// <summary>The left edge of the counter of a till.</summary>
        public static double TillI(int lane) { return 4.6 + lane * 2.3; }

        /// <summary>The left edge of a row of shelves.</summary>
        public static double AisleI(int k) { return 4.9 + k * 2.1; }

        public static Interior Make(int variant)
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.Market; r.Variant = variant; r.W = 16; r.D = 12; r.DoorFrom = DoorFrom; r.DoorTo = DoorTo;

            // the bakery: the rack of bread on the wall, the counter before it, the baker between them
            r.Add(MarketThing.BreadRack, 0.15, 0.05, 3.9, 0.9, 28);
            r.Add(MarketThing.BreadCounter, 0.8, 1.5, 3.2, 2.1, 13);
            r.Spot("baker", 2.0, 1.2, 2.0, 1.2, Heading.South, false);
            r.Spot("bakery", 1.5, 2.55, 1.5, 2.55, Heading.North, false);
            r.Spot("bakery", 2.5, 2.55, 2.5, 2.55, Heading.North, false);

            // milk and drinks along the far wall
            for (int k = 0; k < Fridges; k++) r.Add(MarketThing.Fridge, 4.4 + k, 0.05, 5.4 + k, 0.85, 34).Seed = k;
            for (int k = 0; k < 5; k++) r.Spot("fridge", 5.0 + k * 1.5, 1.35, 5.0 + k * 1.5, 1.35, Heading.North, false);

            // the freezers in the far right corner
            r.Add(MarketThing.ChestFreezer, 14.2, 0.1, 15.9, 1.0, 12);
            r.Add(MarketThing.ChestFreezer, 14.2, 1.9, 15.9, 2.8, 12).Seed = 1;
            r.Spot("freezer", 13.7, 2.35, 13.7, 2.35, Heading.East, false);
            r.Spot("freezer", 13.75, 1.45, 13.75, 1.45, Heading.East, false);
            r.Spot("depot", 13.3, 0.8, 13.3, 0.8, Heading.South, false);

            // the rows of shelves, each used from both sides
            for (int k = 0; k < Aisles; k++)
            {
                double i = AisleI(k);
                r.Add(MarketThing.Aisle, i, 2.6, i + 0.7, 7.2, 15).Seed = k;
                foreach (double j in new[] { 3.4, 4.9, 6.4 })
                {
                    r.Spot("shelf", i - 0.45, j, i - 0.45, j, Heading.East, false);
                    r.Spot("shelf", i + 1.15, j, i + 1.15, j, Heading.West, false);
                }
            }

            // the greengrocer: slanted crates along the left wall, two stands in the middle, the scales
            for (int k = 0; k < 4; k++) r.Add(MarketThing.Crates, 0.1, 2.9 + k * 1.25, 1.2, 3.9 + k * 1.25, 14).Seed = k;
            for (int k = 0; k < 2; k++) r.Add(MarketThing.Island, 2.2, 3.6 + k * 2.0, 3.4, 4.8 + k * 2.0, 12).Seed = k;
            foreach (double j in new[] { 3.4, 4.65, 5.9, 7.15 }) r.Spot("veg", 1.65, j, 1.65, j, Heading.West, false);
            foreach (double j in new[] { 4.2, 6.2 }) r.Spot("veg", 3.85, j, 3.85, j, Heading.West, false);
            r.Add(MarketThing.Scale, 2.4, 7.5, 3.1, 8.0, 12);
            r.Spot("scale", 2.75, 8.45, 2.75, 8.45, Heading.North, false);

            // the butcher: the glass counter, the wall of sausages behind it, two butchers between them
            r.Add(MarketThing.DeliCounter, 13.6, 4.0, 14.4, 8.0, 16);
            r.Add(MarketThing.DeliShelf, 15.45, 4.0, 15.95, 8.0, 30);
            foreach (double j in new[] { 4.7, 6.0, 7.3 })
            {
                r.Spot("butcher", 14.95, j, 14.95, j, Heading.West, false);
                r.Spot("deli", 13.1, j, 13.1, j, Heading.East, false);
            }

            // the tills: the customer on the left of the counter, the cashier seated on its right; two places to wait behind
            for (int k = 0; k < Lanes; k++)
            {
                double i = TillI(k);
                r.Add(MarketThing.Checkout, i, TillJ0, i + 0.8, TillJ1, 12).Seed = k;
                RoomThing chair = r.Add(MarketThing.Chair, i + 1.31, 9.55, i + 1.39, 9.85, 9); chair.Solid = false;
                r.Spot("pay", i - 0.45, 9.9, i - 0.45, 9.9, Heading.East, false);
                r.Spot("queue", i - 0.45, 8.6, i - 0.45, 8.6, Heading.South, false);
                r.Spot("queue", i - 0.45, 7.75, i - 0.45, 7.75, Heading.South, false);
                r.Spot("cashier", i + 1.15, 9.7, i + 1.15, 9.7, Heading.West, true);
            }

            // by the way in, and what stands before the butcher
            r.Add(MarketThing.Baskets, 0.25, 8.5, 0.8, 9.2, 13);
            r.Spot("basket", 1.35, 9.2, 1.35, 9.2, Heading.West, false);
            r.Add(MarketThing.Carts, 0.15, 9.5, 0.85, 11.3, 15);
            r.Add(MarketThing.Promo, 12.2, 9.9, 14.2, 10.7, 24);
            r.Spot("promo", 12.7, 9.4, 12.7, 9.4, Heading.South, false);
            r.Spot("promo", 13.7, 9.4, 13.7, 9.4, Heading.South, false);
            r.Add(MarketThing.Water, 14.6, 8.8, 15.8, 10.1, 16);
            r.Add(MarketThing.Plant, 15.3, 11.2, 15.85, 11.75, 22);

            // on the far wall: the bakery's board, the name, the dairy board, the clock, the door to the store; on the left wall: a poster, the greengrocer's board, windows
            r.Wall(MarketThing.Board, true, 0.7, 3.3, 33, 45);
            r.Walls[r.Walls.Count - 1].Seed = MarketThing.BakeryBoard;
            r.Wall(MarketThing.Sign, true, 5.2, 8.4, 37, 49);
            r.Wall(MarketThing.Board, true, 9.3, 11.0, 37, 47);
            r.Walls[r.Walls.Count - 1].Seed = MarketThing.DairyBoard;
            r.Wall(MarketThing.Clock, true, 11.45, 12.15, 36, 48);
            r.Wall(MarketThing.Depot, true, 12.7, 13.9, 0, 36);
            r.Wall(MarketThing.Poster, false, 1.2, 2.4, 18, 40);
            r.Wall(MarketThing.Board, false, 4.0, 6.8, 27, 39);
            r.Walls[r.Walls.Count - 1].Seed = MarketThing.GreenBoard;
            r.Wall(MarketThing.Window, false, 8.3, 9.7, 18, 44);
            r.Wall(MarketThing.Window, false, 10.1, 11.5, 18, 44);
            return r;
        }
    }
}
