// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>What stands in the mosque and hangs on its walls (the numbers the painter knows).</summary>
    static class MosqueThing
    {
        public const int Pillar = 1, MinberStep = 2, MinberCap = 3, Pulpit = 4, Gallery = 5, GalleryPost = 6, GalleryRail = 7, Stair = 8, Muezzin = 9, Partition = 10,
                         ShoeRack = 11, QuranShelf = 12, BookStand = 13, Beads = 14, Chandelier = 15, StairRail = 16, MinberRail = 17;
        public const int Mihrab = 101, Window = 102, HighWindow = 103, Medallion = 104, Band = 105;
    }

    /// <summary>
    /// The mosque (docs/rework/08-ic-mekanlar.md), 16 by 14 tiles. The wall at j = 0 is the one towards which one prays: the tiled niche in its middle, the preacher's
    /// steps (minbar) to its right and the low pulpit to its left. The carpet has a line for every row; four piers carry the dome above a great ring of lamps. The
    /// women's gallery stands on posts along the left wall, from the wall of prayer to its own stair, the caller's platform on the near right; behind low partitions
    /// by the way in are the shoe racks.
    /// </summary>
    static class MosqueInterior
    {
        public const double DoorFrom = 6.6, DoorTo = 9.4;
        public const double MihrabI = 8.0;
        public static readonly double[] RowJ = { 3.0, 4.1, 5.2, 6.3, 7.4, 8.5 };
        public const int GalleryHigh = 20, PlatformHigh = 12;
        public const double GalleryFar = 0.05, GalleryEnd = 9.4;                        // the gallery runs from the wall of prayer to the head of its stair
        public const double MinberI = 10.25, MinberFoot = 3.0, MinberStepD = 0.4;
        public const double StairI = 0.55, StairFoot = 11.6, StairStepD = 0.44;
        public const int Steps = 5;

        /// <summary>How high one stands on a stair that rises towards the far wall from its foot: a step of four pixels at a time.</summary>
        public static double Height(double j, double foot, double step)
        {
            if (j >= foot) return 0;
            return 4 * Math.Min(Steps, Math.Ceiling((foot - j) / step - 0.001));
        }

        public static Interior Make()
        {
            Interior r = new Interior();
            r.Kind = InteriorKind.Mosque; r.W = 16; r.D = 14; r.DoorFrom = DoorFrom; r.DoorTo = DoorTo;

            // the four piers of the dome
            double[][] piers = { new[] { 3.35, 3.5 }, new[] { 12.1, 3.5 }, new[] { 3.35, 7.7 }, new[] { 12.1, 7.7 } };
            foreach (double[] at in piers) r.Add(MosqueThing.Pillar, at[0], at[1], at[0] + 0.55, at[1] + 0.55, 50);

            // the minbar: steps rising towards the wall, the platform with its pointed canopy; the low pulpit on the other side of the niche
            for (int k = 0; k < Steps; k++) r.Add(MosqueThing.MinberStep, MinberI - 0.45, MinberFoot - (k + 1) * MinberStepD, MinberI + 0.45, MinberFoot - k * MinberStepD, 4 * (k + 1)).Seed = k;
            r.Add(MosqueThing.MinberStep, MinberI - 0.45, 0.45, MinberI + 0.45, MinberFoot - Steps * MinberStepD, 4 * Steps).Seed = Steps;
            RoomThing cap = r.Add(MosqueThing.MinberCap, MinberI - 0.45, 0.45, MinberI + 0.45, 1.0, 66); cap.Z0 = 44; cap.Solid = false;
            r.Add(MosqueThing.Pulpit, 4.9, 0.7, 5.9, 1.6, 13);

            // the balustrades of the minbar, one along each side of every step and of the platform (Seed: 0 the far side, 1 the near side)
            for (int k = 0; k <= Steps; k++)
            {
                double j0 = k < Steps ? MinberFoot - (k + 1) * MinberStepD : 0.45, j1 = k < Steps ? MinberFoot - k * MinberStepD : MinberFoot - Steps * MinberStepD;
                int top = 4 * Math.Min(Steps, k + 1);
                for (int side = 0; side < 2; side++)
                {
                    double i0 = side == 0 ? MinberI - 0.45 : MinberI + 0.37;
                    RoomThing rail = r.Add(MosqueThing.MinberRail, i0, j0, i0 + 0.08, j1, top + (k < Steps ? 12 : 8));
                    rail.Z0 = top; rail.Solid = false; rail.Seed = side * 10 + k;
                }
            }

            // the women's gallery on its posts, its rail, and the stair up to it
            RoomThing floor = r.Add(MosqueThing.Gallery, 0.0, GalleryFar, 2.32, GalleryEnd, GalleryHigh); floor.Z0 = GalleryHigh - 3; floor.Solid = false;
            foreach (double j in new[] { 0.12, 2.38, 4.64, 6.9, 9.14 }) r.Add(MosqueThing.GalleryPost, 2.0, j, 2.18, j + 0.18, GalleryHigh - 3);          // wholly under the floor
            const int lengths = 8;
            double piece = (GalleryEnd - GalleryFar) / lengths;
            for (int k = 0; k < lengths; k++)
            {
                RoomThing rail = r.Add(MosqueThing.GalleryRail, 2.22, GalleryFar + k * piece, 2.32, GalleryFar + (k + 1) * piece, GalleryHigh + 8); rail.Z0 = GalleryHigh; rail.Solid = false; rail.Seed = 0;
            }
            RoomThing end = r.Add(MosqueThing.GalleryRail, 0.94, GalleryEnd - 0.1, 2.22, GalleryEnd, GalleryHigh + 8); end.Z0 = GalleryHigh; end.Solid = false; end.Seed = 1;
            for (int k = 0; k < Steps; k++) r.Add(MosqueThing.Stair, 0.1, StairFoot - (k + 1) * StairStepD, 0.94, StairFoot - k * StairStepD, 4 * (k + 1)).Seed = k;
            // the balustrade of the stair on its open side: one piece from the newel at the foot to the rail of the gallery
            r.Add(MosqueThing.StairRail, 0.94, GalleryEnd, 1.02, StairFoot, GalleryHigh + 12).Solid = false;

            // the caller's platform and the partitions of the last row's porch
            r.Add(MosqueThing.Muezzin, 12.9, 8.95, 15.2, 9.85, PlatformHigh);
            r.Add(MosqueThing.Partition, 2.6, 10.0, 6.0, 10.18, 9);
            r.Add(MosqueThing.Partition, 10.0, 10.0, 13.6, 10.18, 9).Seed = 1;

            // the shoe racks by the way in
            r.Add(MosqueThing.ShoeRack, 1.7, 13.2, 5.9, 13.65, 12);
            r.Add(MosqueThing.ShoeRack, 10.1, 13.2, 14.3, 13.65, 12).Seed = 1;
            r.Add(MosqueThing.ShoeRack, 15.45, 10.6, 15.9, 12.9, 12).Seed = 2;
            foreach (double i in new[] { 2.3, 3.8, 5.3, 10.7, 12.2, 13.7 }) r.Spot("shoes", i, 12.55, i, 12.55, Heading.South, false);
            foreach (double j in new[] { 11.2, 12.3 }) r.Spot("shoes", 14.85, j, 14.85, j, Heading.East, false);

            // the books and their stands by the right wall, the beads on a post
            r.Add(MosqueThing.QuranShelf, 13.4, 0.05, 15.9, 0.55, 12);
            int n = 0;
            foreach (double j in new[] { 1.6, 2.9 })
            {
                r.Add(MosqueThing.BookStand, 14.35, j - 0.22, 14.75, j + 0.22, 7).Seed = n++;
                r.Spot("reading", 13.85, j, 13.4, j, Heading.East, false);
            }
            r.Add(MosqueThing.Beads, 15.5, 4.2, 15.85, 4.55, 20);

            // the great ring of lamps under the dome
            RoomThing ring = r.Add(MosqueThing.Chandelier, 5.8, 4.2, 10.2, 7.8, 44); ring.Z0 = 37; ring.Solid = false;

            // where the imam prays and where he sits between the prayers; the caller on his platform
            r.Spot("mihrab", MihrabI, 1.75, MihrabI, 1.75, Heading.North, false);
            r.Spot("rest", 6.7, 1.5, 6.7, 1.5, Heading.South, false);
            r.Spot("caller", 13.6, 9.4, 13.6, 9.4, Heading.North, false);

            // the rows: filled from the front, in each from behind the imam outwards
            foreach (double j in RowJ)
            {
                List<double> places = new List<double>();
                for (int k = -7; k <= 9; k++)
                {
                    double i = MihrabI + k * 0.75;
                    if (i < 2.75 || i > 15.0 || Taken(r, i, j)) continue;
                    places.Add(i);
                }
                places.Sort(delegate(double a, double b) { return Math.Abs(a - MihrabI).CompareTo(Math.Abs(b - MihrabI)); });
                foreach (double i in places) r.Spot("row", i, j, i, j, Heading.North, false);
            }

            // places to sit quietly, by the piers and the walls
            foreach (double[] at in new[] { new[] { 2.9, 9.3 }, new[] { 4.6, 9.4 }, new[] { 11.0, 9.4 }, new[] { 14.6, 6.0 }, new[] { 14.7, 7.4 } })
                r.Spot("quiet", at[0], at[1], at[0], at[1], Heading.North, false);

            // the gallery
            foreach (double j in new[] { 0.65, 1.75, 2.85, 3.95, 5.05, 6.15, 7.25, 8.35 })
                foreach (double i in new[] { 0.65, 1.6 }) r.Spot("gallery", i, j, i, j, Heading.North, false);

            // on the wall of prayer: the niche, coloured windows below and small ones above, two round panels, a painted band; on the left wall windows over the gallery
            r.Wall(MosqueThing.Mihrab, true, 7.0, 9.0, 0, 42);
            r.Wall(MosqueThing.Window, true, 0.65, 1.75, 31, 46);                                                       // above the gallery
            foreach (double i in new[] { 2.9, 11.5, 13.2 }) r.Wall(MosqueThing.Window, true, i, i + 1.1, 13, 34);
            foreach (double i in new[] { 3.15, 11.75, 13.45 }) r.Wall(MosqueThing.HighWindow, true, i, i + 0.6, 38, 46);
            r.Wall(MosqueThing.Medallion, true, 5.45, 6.45, 24, 46);
            r.Wall(MosqueThing.Medallion, true, 14.7, 15.7, 24, 46);
            r.Wall(MosqueThing.Band, true, 0.1, 15.9, 47, 50);
            foreach (double j in new[] { 0.65, 3.0, 5.4, 7.8 }) r.Wall(MosqueThing.Window, false, j, j + 1.1, 31, 46);
            r.Wall(MosqueThing.Window, false, 11.8, 12.9, 13, 34);
            r.Wall(MosqueThing.Band, false, 0.1, 13.9, 47, 50);
            return r;
        }

        // is there something where somebody would pray at (i, j)?
        static bool Taken(Interior r, double i, double j)
        {
            if (i > 13.2 && j < 3.6) return true;                              // the corner of the books
            foreach (RoomThing t in r.Things)
                if (t.Solid && i > t.I0 - 0.3 && i < t.I1 + 0.3 && j > t.J0 - 0.3 && j < t.J1 + 0.3) return true;
            return false;
        }
    }
}
