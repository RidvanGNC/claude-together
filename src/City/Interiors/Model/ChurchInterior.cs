// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>What stands in the church and hangs on its walls (the numbers the painter knows). The glass is geometric: no figures, no letters.</summary>
    static class ChurchThing
    {
        public const int Pew = 1, PewBack = 2, Altar = 3, Lectern = 4, Pulpit = 5, Organ = 6, OrganBench = 7, CandleStand = 8, Font = 9, Pillar = 10, Rail = 11,
                         Chandelier = 12, Flowers = 13, Votive = 14, Offering = 15, Step = 16, Cloth = 17;
        public const int Window = 101, Rose = 102, Band = 103, Door = 104;
    }

    /// <summary>
    /// The church (docs/rework/10, phase 7), 15 by 19 tiles: the sanctuary against the far wall (the altar under a round window, a lectern, a pulpit, the organ with its
    /// bench and tall candle stands, a rail with a gate), six rows of pews either side of the middle aisle with a side aisle at each wall, pillars between them, a stand of
    /// small candles, the font by the door. Calm: nothing here speaks, jokes or plays.
    /// </summary>
    static class ChurchInterior
    {
        public static readonly double[] RowJ = { 7.0, 8.5, 10.0, 11.5, 13.0, 14.5 };
        public const int Seats = 4;

        public static Interior Make()
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.Church; r.W = 15; r.D = 19; r.DoorFrom = 6.2; r.DoorTo = 8.8;

            // the sanctuary: the altar against the far wall with its cloth, the lectern, the pulpit, the organ, the candle stands and flowers
            r.Add(ChurchThing.Step, 3.0, 0.1, 12.0, 4.4, 3).Solid = false;
            RoomThing altar = r.Add(ChurchThing.Altar, 6.3, 0.5, 8.7, 1.4, 17); altar.Seed = 0;
            r.Add(ChurchThing.Lectern, 3.5, 1.5, 4.5, 2.1, 24);
            r.Add(ChurchThing.Pulpit, 10.4, 1.8, 11.6, 3.0, 20).Seed = 1;
            RoomThing organ = r.Add(ChurchThing.Organ, 11.4, 0.1, 14.8, 1.3, 50); organ.Seed = 0;
            r.Add(ChurchThing.OrganBench, 12.2, 1.7, 13.4, 2.3, 8);
            r.Add(ChurchThing.CandleStand, 5.2, 1.9, 5.6, 2.3, 28).Seed = 0;
            r.Add(ChurchThing.CandleStand, 9.4, 1.9, 9.8, 2.3, 28).Seed = 1;
            r.Add(ChurchThing.Flowers, 4.9, 3.2, 5.4, 3.7, 14).Seed = 0;
            r.Add(ChurchThing.Flowers, 9.6, 3.2, 10.1, 3.7, 14).Seed = 1;
            // the rail before the sanctuary, with a gate in the middle
            r.Add(ChurchThing.Rail, 2.8, 4.6, 6.3, 4.85, 10).Seed = 0;
            r.Add(ChurchThing.Rail, 8.7, 4.6, 12.2, 4.85, 10).Seed = 1;

            // the pews: six rows each side of the middle aisle; a back behind every one
            for (int k = 0; k < RowJ.Length; k++)
            {
                double j = RowJ[k];
                for (int side = 0; side < 2; side++)
                {
                    double i0 = side == 0 ? 2.5 : 8.7, i1 = i0 + 3.8;
                    RoomThing pew = r.Add(ChurchThing.Pew, i0, j, i1, j + 0.5, 8); pew.Seed = k * 2 + side;
                    RoomThing back = r.Add(ChurchThing.PewBack, i0, j + 0.5, i1, j + 0.62, 21); back.Z0 = 8; back.Solid = false; back.Seed = k * 2 + side;
                    for (int s = 0; s < Seats; s++)
                    {
                        double i = i0 + 0.5 + s * 0.9;
                        r.Spot("pew", i, j + 0.25, i, j - 0.25, Heading.North, true);
                    }
                }
            }
            // pillars between the side aisles and the pews
            foreach (double j in new[] { 7.75, 10.55, 13.35 })
            {
                r.Add(ChurchThing.Pillar, 1.85, j, 2.3, j + 0.45, 60);
                r.Add(ChurchThing.Pillar, 12.85, j, 13.3, j + 0.45, 60);
            }
            // the stand of small candles on the left, the font by the door, a box for gifts
            r.Add(ChurchThing.Votive, 0.4, 11.8, 1.3, 12.7, 24);
            r.Spot("candle", 1.3, 13.25, 1.3, 13.25, Heading.North, false);
            r.Add(ChurchThing.Font, 0.5, 16.0, 1.7, 17.2, 14);
            r.Spot("font", 2.25, 16.6, 2.25, 16.6, Heading.West, false);
            r.Add(ChurchThing.Offering, 12.4, 17.5, 12.9, 18.0, 20);
            r.Spot("offering", 12.2, 18.45, 12.2, 18.45, Heading.East, false);

            // where people stand or sit apart from the pews
            r.Spot("lectern", 4.0, 1.0, 4.0, 1.0, Heading.South, false);
            r.Spot("altar", 7.5, 2.4, 7.5, 2.4, Heading.North, false);
            r.Spot("bless", 7.5, 3.6, 7.5, 3.6, Heading.South, false);
            r.Spot("organist", 12.8, 2.0, 12.8, 2.9, Heading.North, true);
            r.Spot("tidy", 5.2, 4.2, 5.2, 4.2, Heading.North, false);
            r.Spot("tidy", 9.8, 4.2, 9.8, 4.2, Heading.North, false);
            r.Spot("tidy", 7.5, 5.5, 7.5, 5.5, Heading.South, false);
            r.Spot("door", 7.5, 17.2, 7.5, 17.2, Heading.South, false);

            // the great lamps over the aisle
            foreach (double j in new[] { 8.0, 13.0 }) { RoomThing lamp = r.Add(ChurchThing.Chandelier, 6.9, j, 8.1, j + 1.2, 74); lamp.Z0 = 36; lamp.Solid = false; lamp.Seed = (int)j; }

            // the walls: a round window over the altar and tall windows on both far walls, a painted band along the top
            r.Wall(ChurchThing.Rose, true, 6.45, 8.55, 30, 52);
            r.Wall(ChurchThing.Window, true, 1.1, 2.4, 14, 46);
            foreach (double j in new[] { 2.2, 5.2, 8.2, 11.2, 14.2 }) r.Wall(ChurchThing.Window, false, j, j + 1.3, 14, 46);
            r.Wall(ChurchThing.Band, true, 0.1, 14.9, 47, 50);
            r.Wall(ChurchThing.Band, false, 0.1, 18.9, 47, 50);
            return r;
        }
    }
}
