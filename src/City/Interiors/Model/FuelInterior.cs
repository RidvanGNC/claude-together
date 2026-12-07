// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>What stands in a shop of a fuel station and hangs on its walls (the numbers the painter knows).</summary>
    static class FuelThing
    {
        public const int Counter = 1, Shelf = 2, Fridge = 3, Coffee = 4, Table = 5, Chair = 6, ChairBack = 7, Rack = 8, Plant = 9, HotFood = 10, CafeBar = 11;
        public const int Window = 101, WcDoor = 102, Board = 103, Clock = 104, Poster = 105;
    }

    /// <summary>
    /// The shops of the fuel stations (docs/rework/10, phase 14a). Variant 0, the kiosk of the small station (14 x 10): cold drinks, one shelf, a coffee machine and the till. Variant 1, the big
    /// shop (24 x 15): a market with three shelf rows and a wall of fridges, two tills with a hot-food case, a café with its bar and three tables, and the door of the toilets.
    /// Spots: "till" (behind the counter), "pay", "shelf", "fridge", "coffee", "barista", "seat", "wc".
    /// </summary>
    static class FuelInterior
    {
        public const int Variants = 2;

        public static Interior Make(int variant)
        {
            variant = variant == 0 ? 0 : 1;
            Interior r = new Interior();
            r.Kind = InteriorKind.FuelShop; r.Variant = variant;
            if (variant == 0)
            {
                r.W = 14; r.D = 10; r.DoorFrom = 5.8; r.DoorTo = 8.4;
                for (int k = 0; k < 3; k++) { r.Add(FuelThing.Fridge, 0.6 + k * 2.4, 0.2, 2.8 + k * 2.4, 1.3, 32).Seed = k; r.Spot("fridge", 1.7 + k * 2.4, 2.1, 1.7 + k * 2.4, 2.1, Heading.North, false); }
                r.Add(FuelThing.Shelf, 2.0, 4.2, 6.0, 5.1, 18);
                foreach (double i in new[] { 2.8, 4.9 }) { r.Spot("shelf", i, 3.4, i, 3.4, Heading.South, false); r.Spot("shelf", i, 5.9, i, 5.9, Heading.North, false); }
                r.Add(FuelThing.Coffee, 9.4, 0.2, 11.0, 1.2, 28);
                r.Spot("coffee", 10.2, 2.0, 10.2, 2.0, Heading.North, false);
                r.Add(FuelThing.Counter, 9.0, 5.4, 12.8, 6.3, 16);
                r.Spot("till", 10.6, 4.6, 10.6, 4.6, Heading.South, false);
                r.Spot("pay", 10.0, 7.2, 10.0, 7.2, Heading.North, false);
                r.Spot("pay", 11.6, 7.2, 11.6, 7.2, Heading.North, false);
                r.Add(FuelThing.Rack, 12.6, 1.8, 13.5, 3.6, 20);
                r.Add(FuelThing.Plant, 0.3, 8.8, 1.0, 9.5, 26);
                r.Wall(FuelThing.Window, false, 3.0, 5.4, 12, 44);
                r.Wall(FuelThing.Window, false, 6.2, 8.6, 12, 44);
                r.Wall(FuelThing.Board, true, 11.4, 13.4, 24, 44);
                r.Wall(FuelThing.Clock, true, 8.0, 9.0, 36, 46);
                return r;
            }
            r.W = 24; r.D = 15; r.DoorFrom = 10.6; r.DoorTo = 13.8;
            for (int k = 0; k < 4; k++) { r.Add(FuelThing.Fridge, 0.8 + k * 3.1, 0.2, 3.7 + k * 3.1, 1.3, 32).Seed = k; r.Spot("fridge", 2.2 + k * 3.1, 2.1, 2.2 + k * 3.1, 2.1, Heading.North, false); }
            for (int row = 0; row < 3; row++)
            {
                double j = 3.8 + row * 3.2;
                r.Add(FuelThing.Shelf, 2.4, j, 9.0, j + 0.9, 18).Seed = row;
                foreach (double i in new[] { 3.6, 5.8, 7.8 }) r.Spot("shelf", i, j + 1.7, i, j + 1.7, Heading.North, false);
            }
            // the café
            r.Add(FuelThing.CafeBar, 17.0, 2.6, 22.4, 3.5, 17);
            r.Add(FuelThing.Coffee, 18.0, 0.2, 19.6, 1.2, 28);
            r.Spot("barista", 20.0, 1.8, 20.0, 1.8, Heading.South, false);
            r.Spot("coffee", 18.4, 4.3, 18.4, 4.3, Heading.North, false);
            r.Spot("coffee", 20.8, 4.3, 20.8, 4.3, Heading.North, false);
            double[] tables = { 15.6, 6.0, 19.0, 6.0, 22.2, 6.0 };
            for (int k = 0; k < 3; k++) AddTable(r, tables[k * 2], tables[k * 2 + 1]);
            // the tills
            r.Add(FuelThing.Counter, 15.6, 9.4, 20.8, 10.3, 16);
            r.Add(FuelThing.HotFood, 21.0, 9.4, 22.8, 10.3, 18);
            r.Spot("till", 16.8, 8.6, 16.8, 8.6, Heading.South, false);
            r.Spot("till", 19.4, 8.6, 19.4, 8.6, Heading.South, false);
            r.Spot("pay", 16.8, 11.2, 16.8, 11.2, Heading.North, false);
            r.Spot("pay", 19.4, 11.2, 19.4, 11.2, Heading.North, false);
            r.Spot("wc", 0.8, 13.0, 0.8, 13.0, Heading.West, false);
            r.Add(FuelThing.Rack, 11.2, 3.6, 12.2, 5.8, 20);
            r.Add(FuelThing.Rack, 11.2, 7.0, 12.2, 9.2, 20).Seed = 1;
            r.Add(FuelThing.Plant, 23.0, 0.4, 23.7, 1.1, 26);
            r.Add(FuelThing.Plant, 23.0, 13.8, 23.7, 14.5, 26).Seed = 1;
            r.Wall(FuelThing.WcDoor, false, 12.2, 13.8, 0, 40);
            r.Wall(FuelThing.Window, false, 3.0, 5.6, 12, 44);
            r.Wall(FuelThing.Window, false, 7.0, 9.6, 12, 44);
            r.Wall(FuelThing.Board, true, 13.6, 16.8, 22, 46);
            r.Wall(FuelThing.Board, true, 20.4, 22.6, 24, 46).Seed = 1;
            r.Wall(FuelThing.Clock, true, 23.0, 23.8, 36, 46);
            r.Wall(FuelThing.Poster, false, 0.8, 2.2, 18, 42);
            return r;
        }

        static void AddTable(Interior r, double ci, double cj)
        {
            r.Add(FuelThing.Table, ci - 0.5, cj - 0.5, ci + 0.5, cj + 0.5, 10);
            for (int s = 0; s < 2; s++)
            {
                double si = ci + (s == 0 ? -0.95 : 0.95);
                RoomThing chair = r.Add(FuelThing.Chair, si - 0.27, cj - 0.27, si + 0.27, cj + 0.27, 6); chair.Solid = false; chair.Seed = s;
                r.Spot("seat", si, cj, si, cj + 0.8, s == 0 ? Heading.East : Heading.West, true);
                if (s == 1) { RoomThing back = r.Add(FuelThing.ChairBack, si + 0.27, cj - 0.27, si + 0.43, cj + 0.27, 14); back.Solid = false; back.Seed = 1; }
            }
        }
    }
}
