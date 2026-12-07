// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>What stands in the museum and hangs on its walls (the numbers the painter knows). Every work shown is made up and drawn in code.</summary>
    static class MuseumThing
    {
        public const int Skeleton = 1, Rope = 2, Case = 3, Plinth = 4, Panel = 5, Bench = 6, Desk = 7, Cloak = 8, Rack = 9, ShopShelf = 10, ShopTable = 11, ShopCounter = 12,
                         CafeCounter = 13, CafeTable = 14, Stool = 15, Machine = 16, Plant = 17;
        public const int Window = 101, Painting = 102, Banner = 103;
    }

    /// <summary>
    /// The museum (docs/rework/10, phase 8), 32 by 26 tiles. By the way in: the ticket desk and the cloakroom, the shop on the left and a café on the right. Behind them the
    /// great hall with the skeleton of a made-up animal in a ring of ropes; to its left the hall of prehistory (cases and cave paintings), to its right the hall of painting
    /// (boards painted on both sides); along the back the hall of sculpture (works on plinths) and, in the corner, a machine of the modern hall that moves.
    /// </summary>
    static class MuseumInterior
    {
        public static Interior Make()
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.Museum; r.W = 32; r.D = 26; r.DoorFrom = 14.0; r.DoorTo = 18.0;

            // the lobby: the ticket desk (two clerks behind it), the cloakroom beside it with its rack, plants
            r.Add(MuseumThing.Desk, 12.5, 21.4, 19.5, 22.4, 17);
            foreach (double i in new[] { 14.2, 17.8 })
            {
                r.Spot("ticket", i, 23.0, i, 23.0, Heading.North, false);
                r.Spot("clerk", i, 20.9, i, 20.9, Heading.South, false);
            }
            r.Add(MuseumThing.Cloak, 20.3, 21.4, 23.5, 22.2, 16);
            r.Add(MuseumThing.Rack, 20.5, 19.6, 23.4, 20.3, 42);
            r.Spot("cloak", 21.9, 23.0, 21.9, 23.0, Heading.North, false);
            r.Spot("cloakstaff", 21.9, 20.85, 21.9, 20.85, Heading.South, false);
            r.Add(MuseumThing.Plant, 9.9, 18.4, 10.5, 19.0, 26).Seed = 0;
            r.Add(MuseumThing.Plant, 21.6, 18.4, 22.2, 19.0, 26).Seed = 1;
            r.Add(MuseumThing.Plant, 31.0, 18.0, 31.6, 18.6, 26).Seed = 2;

            // the shop on the left: shelves along the wall, two tables of goods, the counter
            r.Add(MuseumThing.ShopShelf, 0.3, 19.5, 1.0, 25.5, 38);
            r.Add(MuseumThing.ShopTable, 2.6, 20.4, 4.4, 21.6, 12).Seed = 0;
            r.Add(MuseumThing.ShopTable, 2.6, 23.2, 4.4, 24.4, 12).Seed = 1;
            r.Add(MuseumThing.ShopCounter, 6.0, 22.6, 9.0, 23.4, 16);
            r.Spot("pay", 7.5, 21.8, 7.5, 21.8, Heading.South, false);
            r.Spot("seller", 7.5, 24.0, 7.5, 24.0, Heading.North, false);
            foreach (double j in new[] { 20.4, 22.4, 24.4 }) r.Spot("browse", 1.75, j, 1.75, j, Heading.West, false);
            foreach (double j in new[] { 21.0, 23.8 }) r.Spot("browse", 5.1, j, 5.1, j, Heading.West, false);

            // the café on the right: a counter along the front, two tables with a stool at each side
            r.Add(MuseumThing.CafeCounter, 25.0, 24.3, 31.0, 25.0, 17);
            r.Spot("order", 27.0, 23.5, 27.0, 23.5, Heading.South, false);
            r.Spot("order", 29.5, 23.5, 29.5, 23.5, Heading.South, false);
            r.Spot("barista", 28.0, 25.5, 28.0, 25.5, Heading.North, false);
            double[][] tables = { new[] { 25.6, 21.8 }, new[] { 29.0, 21.8 } };
            for (int k = 0; k < tables.Length; k++)
            {
                double ti = tables[k][0], tj = tables[k][1];
                r.Add(MuseumThing.CafeTable, ti - 0.45, tj - 0.45, ti + 0.45, tj + 0.45, 11).Seed = k;
                for (int side = 0; side < 2; side++)
                {
                    double si = ti + (side == 0 ? -0.85 : 0.85);
                    RoomThing stool = r.Add(MuseumThing.Stool, si - 0.2, tj - 0.2, si + 0.2, tj + 0.2, 7); stool.Solid = false; stool.Seed = k;
                    r.Spot("cafe", si, tj, si, tj + 1.1, side == 0 ? Heading.East : Heading.West, true);
                }
            }

            // the great hall: the skeleton in a ring of ropes, benches in front of it
            r.Add(MuseumThing.Skeleton, 12.8, 11.2, 19.2, 13.0, 78);
            r.Add(MuseumThing.Rope, 12.05, 10.3, 19.95, 10.45, 9).Seed = 0;
            r.Add(MuseumThing.Rope, 12.05, 13.75, 19.95, 13.9, 9).Seed = 1;
            r.Add(MuseumThing.Rope, 11.9, 10.3, 12.05, 13.9, 9).Seed = 2;
            r.Add(MuseumThing.Rope, 19.95, 10.3, 20.1, 13.9, 9).Seed = 3;
            foreach (double i in new[] { 13.5, 16.0, 18.5 }) r.Spot("skeleton", i, 9.85, i, 9.85, Heading.South, false);
            r.Spot("skeleton", 20.65, 12.1, 20.65, 12.1, Heading.West, false);
            r.Spot("skeleton", 11.35, 11.0, 11.35, 11.0, Heading.East, false);
            r.Add(MuseumThing.Bench, 12.6, 15.7, 15.0, 16.3, 9).Seed = 0;
            r.Add(MuseumThing.Bench, 17.0, 15.7, 19.4, 16.3, 9).Seed = 1;
            foreach (double i in new[] { 13.2, 14.4, 17.6, 18.8 }) r.Spot("bench", i, 16.0, i, 17.0, Heading.North, true);
            // where a school group stands to listen, and the teacher before them
            for (int k = 0; k < 7; k++) r.Spot("groupA", 12.8 + k * 1.1, 14.45, 12.8 + k * 1.1, 14.45, Heading.North, false);
            r.Spot("guide", 11.2, 13.4, 11.2, 13.4, Heading.East, false);

            // the hall of prehistory (west): four cases of finds, cave paintings on the wall
            double[][] cases = { new[] { 3.0, 9.6 }, new[] { 7.0, 9.6 }, new[] { 3.0, 13.6 }, new[] { 7.0, 13.6 } };
            for (int k = 0; k < cases.Length; k++)
            {
                r.Add(MuseumThing.Case, cases[k][0], cases[k][1], cases[k][0] + 2.2, cases[k][1] + 0.9, 20).Seed = k;
                r.Spot("case", cases[k][0] + 1.1, cases[k][1] + 1.5, cases[k][0] + 1.1, cases[k][1] + 1.5, Heading.North, false);
            }
            foreach (double j in new[] { 8.4, 12.6, 16.6 }) r.Spot("art", 1.4, j, 1.4, j, Heading.West, false);
            r.Wall(MuseumThing.Painting, false, 7.5, 9.3, 18, 40).Seed = 20;
            r.Wall(MuseumThing.Painting, false, 11.7, 13.5, 18, 40).Seed = 21;
            r.Wall(MuseumThing.Painting, false, 15.7, 17.5, 18, 40).Seed = 22;
            r.Wall(MuseumThing.Window, false, 9.9, 11.1, 14, 46);
            r.Wall(MuseumThing.Window, false, 14.0, 15.2, 14, 46);
            r.Wall(MuseumThing.Banner, false, 7.4, 15.4, 43, 50).Seed = 0;

            // the hall of painting (east): boards painted on both faces
            double[][] panels = { new[] { 23.9, 7.6 }, new[] { 23.9, 11.6 }, new[] { 27.9, 7.6 }, new[] { 27.9, 11.6 } };
            for (int k = 0; k < panels.Length; k++)
            {
                r.Add(MuseumThing.Panel, panels[k][0], panels[k][1], panels[k][0] + 0.2, panels[k][1] + 3.0, 40).Seed = k;
                double mj = panels[k][1] + 1.5;
                r.Spot("art", panels[k][0] - 0.65, mj, panels[k][0] - 0.65, mj, Heading.East, false);
                r.Spot("art", panels[k][0] + 0.85, mj, panels[k][0] + 0.85, mj, Heading.West, false);
            }

            // the hall of sculpture along the back: works on plinths, paintings and tall windows on the wall behind them
            double[] plinths = { 5.0, 9.5, 14.0, 18.5 };
            for (int k = 0; k < plinths.Length; k++)
            {
                r.Add(MuseumThing.Plinth, plinths[k] - 0.45, 2.55, plinths[k] + 0.45, 3.45, 44).Seed = k;
                r.Spot("plinth", plinths[k], 4.35, plinths[k], 4.35, Heading.North, false);
            }
            foreach (double i in new[] { 2.5, 8.1, 13.9, 19.5 }) r.Spot("art", i, 1.5, i, 1.5, Heading.North, false);
            double[][] northArt = { new[] { 1.6, 3.4 }, new[] { 7.2, 9.0 }, new[] { 13.0, 14.8 }, new[] { 18.6, 20.4 } };
            for (int k = 0; k < northArt.Length; k++) r.Wall(MuseumThing.Painting, true, northArt[k][0], northArt[k][1], 18, 42).Seed = k;
            foreach (double i in new[] { 4.6, 10.3, 16.0, 21.6 }) r.Wall(MuseumThing.Window, true, i, i + 1.4, 14, 46);
            r.Wall(MuseumThing.Banner, true, 5.5, 13.5, 43, 50).Seed = 1;
            for (int k = 0; k < 7; k++) r.Spot("groupB", 6.4 + k * 1.1, 5.7, 6.4 + k * 1.1, 5.7, Heading.North, false);
            r.Spot("guideB", 5.2, 5.6, 5.2, 5.6, Heading.East, false);

            // the modern hall in the north east corner: a machine of gears that turns on its own
            r.Add(MuseumThing.Machine, 25.5, 1.8, 29.5, 4.6, 56);
            r.Spot("machine", 24.4, 3.2, 24.4, 3.2, Heading.East, false);
            r.Spot("machine", 27.5, 5.4, 27.5, 5.4, Heading.North, false);
            r.Spot("machine", 30.6, 3.2, 30.6, 3.2, Heading.West, false);
            r.Wall(MuseumThing.Banner, true, 24.0, 30.0, 43, 50).Seed = 2;
            r.Wall(MuseumThing.Window, true, 22.4, 23.8, 14, 46);
            r.Wall(MuseumThing.Window, false, 1.8, 3.2, 14, 46);
            r.Wall(MuseumThing.Window, false, 4.2, 5.6, 14, 46);

            // where the guards stand in their rounds
            r.Spot("guard", 10.8, 13.5, 10.8, 13.5, Heading.East, false);
            r.Spot("guard", 21.2, 13.5, 21.2, 13.5, Heading.West, false);
            r.Spot("guard", 16.0, 8.0, 16.0, 8.0, Heading.South, false);
            r.Spot("guard", 16.0, 17.4, 16.0, 17.4, Heading.North, false);
            r.Spot("guard", 30.6, 12.5, 30.6, 12.5, Heading.West, false);
            return r;
        }
    }
}
