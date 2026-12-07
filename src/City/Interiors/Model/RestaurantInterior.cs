// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>What stands in a restaurant and hangs on its walls (the numbers the painter knows).</summary>
    static class RestaurantThing
    {
        public const int Table = 1, Chair = 2, ChairBack = 3, Bar = 4, Stool = 5, Pass = 6, Stove = 7, Fridge = 8, Host = 9, Piano = 10, Plant = 11, Cashier = 12, Sushi = 13, Grill = 14, Wine = 15, PianoBench = 16;
        public const int Window = 101, Painting = 102, Menu = 103, Shelf = 104, Clock = 105, Sconce = 106, Banner = 107;
    }

    /// <summary>
    /// The three restaurants of the street of food (docs/rework/10, phase 12). Variant 0 "Aurelle", a fine-dining hall (26 x 19): an open kitchen with a pass along the back, eight tables of
    /// four under candles, a bar with five stools, a grand piano and a host's stand at the door. Variant 1 "Hanabe" (22 x 16): a long sushi counter with the chefs behind it and six stools in
    /// front, five tables and a host's stand. Variant 2 "Sofra" (22 x 14), a lokanta: a grill, a display counter with the pans, eight tables and a cashier by the door.
    /// A table has four seats (group "t" and its number: 0 north, 1 east, 2 south, 3 west) and a place at its corner where the waiter stands (group "svc" and its number).
    /// </summary>
    static class RestaurantInterior
    {
        public const int Variants = 3;
        public const double Reach = 1.4;                                   // from the middle of a table to the middle of a chair

        public static int TableCount(int variant) { return Tables(variant).Length / 2; }

        static double[] Tables(int variant)
        {
            switch (variant)
            {
                case 0: return new[] { 4.0, 9.2, 8.0, 9.2, 12.0, 9.2, 16.0, 9.2, 4.0, 13.2, 8.0, 13.2, 12.0, 13.2, 16.0, 13.2 };
                case 1: return new[] { 3.8, 10.8, 7.8, 10.8, 11.8, 10.8, 15.8, 10.8, 18.4, 5.6 };
                default: return new[] { 3.2, 6.8, 7.6, 6.8, 12.0, 6.8, 16.4, 6.8, 3.2, 10.4, 7.6, 10.4, 12.0, 10.4, 16.4, 10.4 };
            }
        }

        public static Interior Make(int variant)
        {
            variant = Math.Max(0, Math.Min(Variants - 1, variant));
            Interior r = new Interior();
            r.Kind = InteriorKind.Restaurant; r.Variant = variant;
            if (variant == 0) { r.W = 26; r.D = 19; r.DoorFrom = 11.0; r.DoorTo = 14.0; }
            else if (variant == 1) { r.W = 22; r.D = 16; r.DoorFrom = 9.0; r.DoorTo = 12.0; }
            else { r.W = 22; r.D = 14; r.DoorFrom = 9.0; r.DoorTo = 12.0; }

            double[] t = Tables(variant);
            for (int k = 0; k < t.Length / 2; k++) AddTable(r, k, t[k * 2], t[k * 2 + 1]);

            if (variant == 0)
            {
                // the open kitchen: stoves on the back wall, a pass with a heat lamp, the cooks between them
                for (int k = 0; k < 3; k++) r.Add(RestaurantThing.Stove, 2.0 + k * 3.0, 0.2, 4.6 + k * 3.0, 1.2, 18).Seed = k;
                r.Add(RestaurantThing.Fridge, 11.4, 0.2, 12.8, 1.4, 34);
                r.Add(RestaurantThing.Pass, 2.0, 3.8, 12.0, 4.6, 17);
                for (int k = 0; k < 3; k++) r.Spot("cook", 3.3 + k * 3.0, 2.6, 3.3 + k * 3.0, 2.6, Heading.North, false);
                r.Spot("chef", 12.8, 3.0, 12.8, 3.0, Heading.South, false);
                r.Spot("pass", 4.0, 5.5, 4.0, 5.5, Heading.North, false); r.Spot("pass", 8.0, 5.5, 8.0, 5.5, Heading.North, false);
                r.Spot("waiter", 15.0, 5.6, 15.0, 5.6, Heading.South, false); r.Spot("waiter", 16.4, 5.6, 16.4, 5.6, Heading.South, false);
                // the bar on the east side and its barman
                r.Add(RestaurantThing.Bar, 22.2, 6.4, 23.4, 14.6, 17);
                for (int k = 0; k < 5; k++) { double j = 7.4 + k * 1.6; RoomThing s = r.Add(RestaurantThing.Stool, 20.9, j - 0.3, 21.5, j + 0.3, 9); s.Solid = false; r.Spot("bar", 21.2, j, 19.9, j, Heading.East, true); }
                r.Spot("barman", 24.6, 10.5, 24.6, 10.5, Heading.West, false);
                r.Wall(RestaurantThing.Shelf, false, 6.5, 14.0, 20, 44);
                // the piano and the pianist's bench
                r.Add(RestaurantThing.Piano, 21.6, 15.4, 24.6, 17.4, 20);
                RoomThing bench = r.Add(RestaurantThing.PianoBench, 22.4, 17.5, 23.8, 18.2, 8); bench.Solid = false;
                r.Spot("music", 23.1, 17.85, 23.1, 18.7, Heading.North, true);
                r.Add(RestaurantThing.Host, 8.4, 16.4, 9.8, 17.2, 17);
                r.Spot("host", 10.2, 16.8, 10.2, 16.8, Heading.East, false);
                r.Add(RestaurantThing.Plant, 0.4, 17.0, 1.1, 17.7, 28).Seed = 0;
                r.Add(RestaurantThing.Plant, 24.9, 1.2, 25.6, 1.9, 28).Seed = 1;
                r.Wall(RestaurantThing.Menu, true, 14.6, 17.0, 16, 44);
                r.Wall(RestaurantThing.Painting, true, 19.0, 21.4, 20, 46).Seed = 0;
                r.Wall(RestaurantThing.Clock, true, 13.4, 14.4, 38, 48);
                r.Wall(RestaurantThing.Window, false, 6.0, 8.6, 12, 46); r.Wall(RestaurantThing.Window, false, 10.4, 13.0, 12, 46); r.Wall(RestaurantThing.Window, false, 14.8, 17.4, 12, 46);
                r.Wall(RestaurantThing.Painting, false, 2.6, 4.4, 20, 44).Seed = 1;
                r.Wall(RestaurantThing.Sconce, true, 1.2, 1.6, 26, 36); r.Wall(RestaurantThing.Sconce, true, 17.8, 18.2, 26, 36); r.Wall(RestaurantThing.Sconce, true, 23.4, 23.8, 26, 36);
            }
            else if (variant == 1)
            {
                // the sushi counter with a glass case, the chefs behind it, the stools in front
                r.Add(RestaurantThing.Sushi, 3.0, 4.2, 13.4, 5.2, 14);
                for (int k = 0; k < 3; k++) r.Spot("cook", 4.4 + k * 3.4, 3.2, 4.4 + k * 3.4, 3.2, Heading.South, false);
                r.Spot("barman", 14.2, 3.4, 14.2, 3.4, Heading.South, false);
                r.Spot("chef", 1.8, 3.2, 1.8, 3.2, Heading.East, false);
                for (int k = 0; k < 6; k++) { double i = 4.0 + k * 1.8; RoomThing s = r.Add(RestaurantThing.Stool, i - 0.3, 6.0, i + 0.3, 6.6, 9); s.Solid = false; r.Spot("bar", i, 6.3, i, 7.5, Heading.North, true); }
                r.Add(RestaurantThing.Fridge, 15.0, 0.2, 16.4, 1.4, 34);
                r.Add(RestaurantThing.Stove, 3.4, 0.2, 6.2, 1.2, 18).Seed = 0;
                r.Add(RestaurantThing.Wine, 18.4, 0.2, 21.4, 1.2, 40);
                r.Spot("pass", 14.2, 5.0, 14.2, 5.0, Heading.West, false); r.Spot("pass", 14.2, 6.4, 14.2, 6.4, Heading.West, false);
                r.Spot("waiter", 17.0, 2.6, 17.0, 2.6, Heading.South, false); r.Spot("waiter", 18.4, 2.6, 18.4, 2.6, Heading.South, false);
                r.Add(RestaurantThing.Host, 7.0, 13.2, 8.2, 14.0, 17);
                r.Spot("host", 8.7, 13.6, 8.7, 13.6, Heading.East, false);
                r.Add(RestaurantThing.Plant, 0.4, 13.8, 1.1, 14.5, 28).Seed = 0;
                r.Add(RestaurantThing.Plant, 20.8, 13.8, 21.5, 14.5, 28).Seed = 1;
                r.Wall(RestaurantThing.Banner, true, 4.6, 8.6, 18, 52); r.Wall(RestaurantThing.Banner, true, 9.0, 13.0, 18, 52).Seed = 1;
                r.Wall(RestaurantThing.Menu, true, 14.8, 16.8, 16, 44);
                r.Wall(RestaurantThing.Clock, true, 17.6, 18.6, 38, 48);
                r.Wall(RestaurantThing.Window, false, 3.0, 5.6, 12, 46); r.Wall(RestaurantThing.Window, false, 7.0, 9.6, 12, 46); r.Wall(RestaurantThing.Window, false, 11.0, 13.6, 12, 46);
                r.Wall(RestaurantThing.Sconce, false, 1.6, 2.0, 26, 36); r.Wall(RestaurantThing.Sconce, false, 5.8, 6.2, 26, 36);
            }
            else
            {
                // the lokanta: a grill with two cooks on the back wall, a counter with the pans, the cashier by the door
                r.Add(RestaurantThing.Grill, 2.0, 0.2, 8.6, 1.5, 17);
                for (int k = 0; k < 2; k++) r.Spot("cook", 3.4 + k * 3.0, 2.6, 3.4 + k * 3.0, 2.6, Heading.North, false);
                r.Spot("chef", 6.9, 3.0, 6.9, 3.0, Heading.West, false);
                r.Add(RestaurantThing.Fridge, 9.4, 0.2, 10.8, 1.4, 34);
                r.Add(RestaurantThing.Pass, 10.2, 2.6, 17.2, 3.6, 17);
                r.Spot("pass", 12.0, 4.5, 12.0, 4.5, Heading.North, false); r.Spot("pass", 15.0, 4.5, 15.0, 4.5, Heading.North, false);
                r.Spot("waiter", 18.6, 4.2, 18.6, 4.2, Heading.South, false);
                r.Add(RestaurantThing.Cashier, 18.4, 11.6, 20.8, 12.5, 17);
                r.Spot("host", 19.6, 13.2, 19.6, 13.2, Heading.North, false);
                r.Add(RestaurantThing.Plant, 0.4, 12.4, 1.1, 13.1, 28).Seed = 0;
                r.Add(RestaurantThing.Plant, 20.6, 1.2, 21.3, 1.9, 28).Seed = 1;
                r.Wall(RestaurantThing.Menu, true, 10.4, 13.4, 18, 46);
                r.Wall(RestaurantThing.Clock, true, 14.2, 15.2, 38, 48);
                r.Wall(RestaurantThing.Shelf, true, 17.4, 21.0, 20, 40);
                r.Wall(RestaurantThing.Painting, true, 0.6, 1.8, 24, 42).Seed = 0;
                r.Wall(RestaurantThing.Window, false, 3.0, 5.6, 12, 46); r.Wall(RestaurantThing.Window, false, 7.0, 9.6, 12, 46);
                r.Wall(RestaurantThing.Painting, false, 10.6, 12.4, 22, 44).Seed = 1;
            }
            return r;
        }

        // a table with four chairs round it; the backs of the chairs that turn towards the viewer are their own boxes so they cover who sits
        static void AddTable(Interior r, int k, double ci, double cj)
        {
            RoomThing table = r.Add(RestaurantThing.Table, ci - 0.8, cj - 0.8, ci + 0.8, cj + 0.8, 11); table.Seed = k;
            double[][] seat = { new[] { 0.0, -Reach }, new[] { Reach, 0.0 }, new[] { 0.0, Reach }, new[] { -Reach, 0.0 } };
            Heading[] face = { Heading.South, Heading.West, Heading.North, Heading.East };
            for (int s = 0; s < 4; s++)
            {
                double si = ci + seat[s][0], sj = cj + seat[s][1];
                RoomThing chair = r.Add(RestaurantThing.Chair, si - 0.3, sj - 0.3, si + 0.3, sj + 0.3, 6); chair.Solid = false; chair.Seed = s;
                r.Spot("t" + k, si, sj, si + seat[s][0] * 0.5 + (s == 2 ? 0 : 0), sj + seat[s][1] * 0.5, face[s], true);
                if (s == 2) { RoomThing back = r.Add(RestaurantThing.ChairBack, si - 0.3, sj + 0.3, si + 0.3, sj + 0.5, 15); back.Solid = false; back.Seed = 0; }
                if (s == 1) { RoomThing back = r.Add(RestaurantThing.ChairBack, si + 0.3, sj - 0.3, si + 0.5, sj + 0.3, 15); back.Solid = false; back.Seed = 1; }
            }
            r.Spot("svc" + k, ci + 1.15, cj + 1.15, ci + 1.15, cj + 1.15, Heading.West, false);
        }
    }
}
