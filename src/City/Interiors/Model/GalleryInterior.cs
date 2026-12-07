// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>What stands in the car gallery and hangs on its walls (the numbers the painter knows).</summary>
    static class GalleryThing
    {
        public const int Turntable = 1, Car = 2, Price = 3, Desk = 4, Chair = 5, Reception = 6, Bench = 7, Hoist = 8, Tools = 9, Rack = 10, Plant = 11, Coffee = 12;
        public const int Window = 101, Screen = 102, Poster = 103, Board = 104, Clock = 105;
    }

    /// <summary>
    /// The car gallery (docs/rework/10, phase 11), 28 by 18 tiles, a showroom behind a wall of glass. Four cars stand along the back wall, each with a stand that gives its price;
    /// in the middle a car on a turntable that turns slowly and can be looked at from four sides; in the north east corner the sales office (a desk and two chairs for the client);
    /// by the door the reception desk; a coffee machine and a leather bench; and in the south west corner the service corner, a car on a hoist and a tool chest.
    /// </summary>
    static class GalleryInterior
    {
        public static readonly double[] CarI = { 4.2, 8.6, 19.4, 23.8 };
        public const double TurnI = 14.0, TurnJ = 8.4;

        public static Interior Make()
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.Gallery; r.W = 28; r.D = 18; r.DoorFrom = 12.0; r.DoorTo = 16.0;

            // the cars along the back wall, a price stand beside each
            for (int k = 0; k < CarI.Length; k++)
            {
                double ci = CarI[k];
                r.Add(GalleryThing.Car, ci - 0.85, 1.6, ci + 0.85, 2.6, 16).Seed = k;
                r.Add(GalleryThing.Price, ci + 1.15, 1.9, ci + 1.65, 2.1, 22).Seed = k;
                r.Spot("look", ci - 0.2, 3.7, ci - 0.2, 4.4, Heading.North, false);
                r.Spot("sales", ci + 0.9, 3.7, ci + 0.9, 4.4, Heading.West, false);
                r.Spot("read", ci + 1.4, 3.1, ci + 1.4, 3.8, Heading.North, false);
            }

            // the car on the turntable, to be looked at from four sides
            r.Add(GalleryThing.Turntable, TurnI - 1.4, TurnJ - 1.4, TurnI + 1.4, TurnJ + 1.4, 22);
            r.Spot("look", TurnI, 5.9, TurnI, 5.3, Heading.South, false); r.Spot("sales", TurnI + 1.3, 5.9, TurnI + 1.3, 5.3, Heading.West, false);
            r.Spot("look", TurnI - 2.5, TurnJ, TurnI - 3.3, TurnJ, Heading.East, false); r.Spot("sales", TurnI - 2.5, TurnJ + 1.3, TurnI - 3.3, TurnJ + 1.3, Heading.North, false);
            r.Spot("look", TurnI + 2.5, TurnJ, TurnI + 3.3, TurnJ, Heading.West, false); r.Spot("sales", TurnI + 2.5, TurnJ + 1.3, TurnI + 3.3, TurnJ + 1.3, Heading.North, false);
            r.Spot("look", TurnI, 11.0, TurnI, 11.7, Heading.North, false); r.Spot("sales", TurnI + 1.3, 11.0, TurnI + 1.3, 11.7, Heading.West, false);
            r.Add(GalleryThing.Price, 17.7, 7.6, 18.2, 7.8, 22).Seed = 4;
            r.Spot("read", 17.95, 8.6, 17.95, 9.3, Heading.North, false);

            // the sales office in the north east corner
            r.Add(GalleryThing.Desk, 23.6, 6.0, 26.6, 7.0, 17);
            RoomThing seller = r.Add(GalleryThing.Chair, 24.8, 4.9, 25.4, 5.5, 9); seller.Solid = false; seller.Seed = 0;
            r.Spot("salesdesk", 25.1, 5.2, 25.1, 4.4, Heading.South, true);
            foreach (double i in new[] { 24.2, 26.0 })
            {
                RoomThing c = r.Add(GalleryThing.Chair, i - 0.3, 7.6, i + 0.3, 8.2, 9); c.Solid = false; c.Seed = 1;
                r.Spot("client", i, 7.9, i, 8.8, Heading.North, true);
            }
            r.Add(GalleryThing.Rack, 27.1, 9.2, 27.7, 10.4, 24);

            // reception by the door, coffee and a bench to wait on
            r.Add(GalleryThing.Reception, 17.4, 14.2, 20.4, 15.1, 17);
            r.Spot("receptstaff", 18.9, 15.8, 18.9, 15.8, Heading.North, false);
            r.Spot("recept", 18.9, 13.3, 18.9, 13.3, Heading.South, false);
            r.Add(GalleryThing.Coffee, 24.0, 14.0, 26.0, 15.0, 24);
            r.Spot("coffee", 24.5, 13.3, 24.5, 13.3, Heading.South, false); r.Spot("coffee", 25.5, 13.3, 25.5, 13.3, Heading.South, false);
            r.Add(GalleryThing.Bench, 1.0, 14.0, 4.0, 14.7, 10);
            foreach (double i in new[] { 1.6, 2.5, 3.4 }) r.Spot("lounge", i, 14.35, i, 15.3, Heading.North, true);
            r.Spot("sfloor", 12.4, 13.0, 12.4, 13.0, Heading.South, false);
            r.Spot("sfloor", 15.6, 13.0, 15.6, 13.0, Heading.South, false);

            // the service corner: a car on a hoist and a chest of tools
            r.Add(GalleryThing.Hoist, 2.0, 9.4, 5.6, 11.8, 30);
            r.Add(GalleryThing.Tools, 6.4, 9.8, 7.8, 10.8, 20);
            r.Spot("mech", 3.8, 12.7, 3.8, 12.7, Heading.North, false);
            r.Spot("tools", 7.1, 11.7, 7.1, 11.7, Heading.North, false);
            r.Add(GalleryThing.Plant, 0.4, 16.6, 1.0, 17.2, 26).Seed = 0;
            r.Add(GalleryThing.Plant, 26.8, 16.6, 27.4, 17.2, 26).Seed = 1;

            // the walls: windows and banners at the back, windows and a clock on the side
            r.Wall(GalleryThing.Window, true, 0.6, 2.6, 12, 54);
            r.Wall(GalleryThing.Board, true, 6.0, 8.0, 22, 50);
            r.Wall(GalleryThing.Screen, true, 10.4, 17.6, 20, 54).Seed = 0;
            r.Wall(GalleryThing.Poster, true, 20.0, 21.8, 22, 50).Seed = 1;
            r.Wall(GalleryThing.Window, true, 25.2, 27.4, 12, 54);
            r.Wall(GalleryThing.Window, false, 2.0, 4.6, 12, 54);
            r.Wall(GalleryThing.Clock, false, 7.0, 8.0, 40, 50);
            r.Wall(GalleryThing.Poster, false, 9.0, 10.8, 22, 50).Seed = 0;
            r.Wall(GalleryThing.Window, false, 12.4, 15.0, 12, 54);
            return r;
        }
    }
}
