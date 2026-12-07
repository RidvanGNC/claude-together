// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>What stands in the barber's shop and hangs on its walls (the numbers the painter knows).</summary>
    static class BarberThing
    {
        public const int Counter = 1, Chair = 2, ChairBack = 3, Basin = 4, WashChair = 5, Sofa = 6, Table = 7, Desk = 8, Steamer = 9, TeaStand = 10, Stool = 11, Plant = 12, Bin = 13, Rack = 14;
        public const int Mirror = 101, Window = 102, Shelf = 103, Price = 104, Clock = 105, Sign = 106, Poster = 107;
    }

    /// <summary>
    /// The barber's shop (docs/rework/10, phase 11), 18 by 15 tiles. Three stations along the back wall, each a mirror over a shelf of combs, scissors and bottles and a leather
    /// chair that turns; a basin with a reclining seat to wash the hair at; a steamer cabinet for hot towels; a sofa, two stools and a low table for those who wait (tea comes on a
    /// tray); the owner's desk by the door with the money; a tea stand in the corner.
    /// </summary>
    static class BarberInterior
    {
        public const int Stations = 3;
        public static readonly double[] StationI = { 2.6, 6.6, 10.6 };

        public static Interior Make()
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.Barber; r.W = 18; r.D = 15; r.DoorFrom = 8.0; r.DoorTo = 11.0;

            // the three stations: a shelf under a mirror, a chair that faces it, the barber's place at its side
            for (int k = 0; k < Stations; k++)
            {
                double ci = StationI[k];
                r.Add(BarberThing.Counter, ci - 1.3, 0.15, ci + 1.3, 0.85, 17).Seed = k;
                r.Wall(BarberThing.Mirror, true, ci - 1.15, ci + 1.15, 18, 46).Seed = k;
                RoomThing chair = r.Add(BarberThing.Chair, ci - 0.55, 1.9, ci + 0.55, 3.0, 15); chair.Solid = false; chair.Seed = k;
                RoomThing back = r.Add(BarberThing.ChairBack, ci - 0.5, 3.0, ci + 0.5, 3.25, 42); back.Solid = false; back.Seed = k;
                r.Spot("chair" + k, ci, 2.45, ci, 3.9, Heading.North, true);
                r.Spot("barber" + k, ci - 1.1, 2.9, ci - 1.1, 2.9, Heading.East, false);
            }

            // the basin on the west wall, with the seat that leans back, and the one who washes
            r.Add(BarberThing.Basin, 0.2, 7.0, 1.5, 8.6, 20);
            RoomThing wash = r.Add(BarberThing.WashChair, 1.8, 7.2, 2.9, 8.4, 14); wash.Solid = false;
            r.Spot("wash", 2.35, 7.8, 3.7, 7.8, Heading.West, true);
            r.Spot("washer", 2.4, 9.3, 2.4, 9.3, Heading.North, false);
            r.Wall(BarberThing.Shelf, false, 0.5, 3.6, 22, 38);
            r.Wall(BarberThing.Price, false, 5.8, 7.0, 24, 48);
            r.Wall(BarberThing.Window, false, 9.8, 12.2, 12, 44);

            // the steamer cabinet for the hot towels, the clock above it
            r.Add(BarberThing.Steamer, 12.5, 0.2, 13.5, 1.1, 30);
            r.Wall(BarberThing.Clock, true, 12.5, 13.5, 38, 48);
            r.Wall(BarberThing.Sign, true, 14.3, 17.7, 30, 46);

            // where they wait: a sofa against the back wall, two stools along the east side, a low table; the tea is brought to the corner by the sofa
            r.Add(BarberThing.Sofa, 14.4, 0.2, 17.6, 1.5, 15);
            foreach (double i in new[] { 14.95, 16.0, 17.05 }) r.Spot("wait", i, 0.95, i, 2.3, Heading.South, true);
            r.Add(BarberThing.Table, 15.2, 2.9, 16.8, 3.7, 9);
            r.Spot("teaserve", 13.7, 2.3, 13.7, 2.3, Heading.East, false);
            foreach (double j in new[] { 5.6, 7.2 })
            {
                RoomThing stool = r.Add(BarberThing.Stool, 17.0, j, 17.5, j + 0.5, 9); stool.Solid = false;
                r.Spot("wait", 17.25, j + 0.25, 16.2, j + 0.25, Heading.West, true);
            }
            r.Add(BarberThing.Rack, 17.2, 9.4, 17.8, 10.6, 24);
            r.Add(BarberThing.Plant, 17.0, 11.4, 17.6, 12.0, 26).Seed = 0;

            // the owner's desk beside the door, the tea stand in the corner
            r.Add(BarberThing.Desk, 3.4, 11.8, 6.4, 12.7, 17);
            r.Spot("owner", 4.9, 13.4, 4.9, 13.4, Heading.North, false);
            r.Spot("pay", 4.2, 11.0, 4.2, 11.0, Heading.South, false);
            r.Spot("pay", 5.6, 11.0, 5.6, 11.0, Heading.South, false);
            r.Add(BarberThing.TeaStand, 14.8, 12.4, 16.2, 13.4, 22);
            r.Spot("teamaker", 15.5, 14.3, 15.5, 14.3, Heading.North, false);
            r.Add(BarberThing.Plant, 0.4, 13.2, 1.0, 13.8, 26).Seed = 1;
            r.Add(BarberThing.Bin, 12.4, 13.2, 12.9, 13.7, 10);
            r.Wall(BarberThing.Poster, false, 4.0, 5.5, 22, 44).Seed = 0;
            r.Wall(BarberThing.Poster, false, 12.7, 14.2, 22, 44).Seed = 1;
            return r;
        }
    }
}
