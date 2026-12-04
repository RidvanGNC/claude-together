// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    // The furniture of the mosque: the piers, the minbar with its steps and pointed canopy, the low pulpit, the women's gallery with its lattice and stair, the caller's
    // platform, partitions, shoe racks, the books and their stands, the beads and the great ring of lamps. Every thing is a picture of solids; its far corner on the
    // floor is the origin (u along i, v along j, in pixels); heights are those above the floor.
    static partial class WorldArt
    {
        static Sprite MakeMosqueThing(RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            RayScene s = new RayScene();
            RMat marble = RMat.Of(Ramp.White), marbleDim = RMat.Of(Ramp.Cream), stone = RMat.Of(Ramp.Stone), wood = RMat.Of(Ramp.Wood), woodDark = RMat.Of(Ramp.Wood, -1),
                 woodLight = RMat.Of(Ramp.Wood, 1), gold = RMat.Of(Ramp.Yellow), tile = RMat.Of(Ramp.Sea), green = RMat.Of(Ramp.Pine), red = RMat.Of(Ramp.Red), dark = RMat.Of(Ramp.Dark, 1);
            switch (t.Kind)
            {
                case MosqueThing.Pillar:
                    {
                        double m = w / 2;
                        s.Shadow(m + 3, m + 3, m + 3, m + 2);
                        s.Box(stone, -1.5, w + 1.5, -1.5, v + 1.5, 0, 4);
                        s.Box(marble, -0.4, w + 0.4, -0.4, v + 0.4, 4, 6);
                        s.Frustum(marble, 'z', m, m, 6, h - 14, m, m - 0.6, 8);
                        s.Box(tile, -0.2, w + 0.2, -0.2, v + 0.2, 11, 13.5); s.Box(gold, -0.4, w + 0.4, -0.4, v + 0.4, 13.5, 14.2);
                        s.Box(gold, -0.2, w + 0.2, -0.2, v + 0.2, h - 9, h - 8);
                        s.Frustum(marbleDim, 'z', m, m, h - 8, 4, m - 0.4, m + 1.6, 8);
                        s.Box(marble, -1.8, w + 1.8, -1.8, v + 1.8, h - 4, h - 1.6); s.Box(gold, -2, w + 2, -2, v + 2, h - 1.6, h - 0.8); s.Box(marbleDim, -0.6, w + 0.6, -0.6, v + 0.6, h - 0.8, h);
                        break;
                    }
                case MosqueThing.MinberStep:
                    {
                        if (t.Seed < MosqueInterior.Steps)
                        {
                            s.Box(marble, 0, w, 0, v, 0, h - 0.8); s.Box(red, 4, w - 4, 0, v, h - 0.8, h);
                            s.Box(gold, w, w + 0.4, 1.5, v - 1.5, Math.Max(1, h - 4), h - 2.6);
                        }
                        else
                        {
                            // the platform: carved sides, a dark doorway under it, four slender posts at the corners
                            s.Box(marble, 0, w, 0, v, 0, h - 0.8); s.Box(red, 3, w - 3, 0, v, h - 0.8, h);
                            s.Box(dark, w, w + 0.3, 3, v - 3, 0, 11); s.Box(gold, w, w + 0.5, 2.2, v - 2.2, 11, 12.2); s.Box(tile, w, w + 0.4, 2, v - 2, 13.6, 17);
                            foreach (double u in new[] { 0.2, w - 1.2 }) { s.Box(marble, u, u + 1, 0.2, 1.2, h, 44.5); s.Box(marble, u, u + 1, 12, 13, h, 44.5); }
                        }
                        break;
                    }
                case MosqueThing.MinberCap:
                    {
                        double m = w / 2, q = v / 2;
                        s.Box(marble, -1, w + 1, -0.5, v + 0.5, 44, 46.5);
                        s.Box(gold, -1.4, w + 1.4, -0.9, v + 0.9, 46.5, 47.3);
                        s.Frustum(green, 'z', m, q, 47.3, 13, w / 2 - 1.4, 1.2, 8);
                        s.Frustum(gold, 'z', m, q, 60.3, 2.4, 1.2, 1.2, 8);
                        s.Box(gold, m - 0.4, m + 0.4, q - 0.4, q + 0.4, 62.5, 66);
                        break;
                    }
                case MosqueThing.Pulpit:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 3, w / 2 + 2, v / 2 + 1);
                        foreach (double u in new[] { 1.0, w - 3 }) foreach (double q in new[] { 1.0, v - 7 }) s.Box(woodDark, u, u + 2, q, q + 2, 0, 8);
                        s.Box(wood, 0, w, 0, v - 4, 8, 10); s.Box(red, 3, w - 3, 3, v - 7, 10, 12);
                        s.Box(wood, 0, w, 0, 1.4, 10, 19); s.Box(gold, 3, w - 3, 1.4, 1.8, 14, 17);
                        foreach (double u in new[] { 0.0, w - 1.4 }) s.Box(wood, u, u + 1.4, 1.4, v - 4, 14, 15.2);
                        for (int k = 0; k < 2; k++) s.Box(woodLight, 5, w - 5, v - 4 + k * 2.6, v - 1.4 + k * 2.6, 0, 5.4 - k * 2.6);
                        break;
                    }
                case MosqueThing.Gallery:
                    {
                        s.Box(woodDark, 0, w, 0, v, h - 3, h - 1.2);
                        s.Box(RMat.Of(Ramp.Red, -1), 0, w - 1.5, 0.6, v - 0.6, h - 1.2, h - 0.4);
                        for (double q = 22; q < v - 6; q += 26) s.Box(Smooth(Ramp.Yellow, -1), 2, w - 3, q, q + 1, h - 0.4, h - 0.2);                  // the lines of its rows
                        s.Box(gold, w - 0.6, w + 0.4, 0, v, h - 2.4, h - 1.6);
                        for (double q = 8; q < v; q += 12) s.Box(wood, w - 8, w + 0.3, q, q + 1.6, h - 4.6, h - 3);
                        for (double q = 10; q < v - 8; q += 15) s.Box(gold, w - 0.4, w + 0.5, q, q + 2.2, h - 2.8, h - 1.2);
                        break;
                    }
                case MosqueThing.GalleryPost:
                    s.Shadow(w / 2 + 2, v / 2 + 2, 4, 3.4);
                    s.Box(stone, -0.6, w + 0.6, -0.6, v + 0.6, 0, 2.4);
                    s.Frustum(woodLight, 'z', w / 2, v / 2, 2.4, h - 3.8, 1.7, 1.5, 8);
                    s.Box(wood, -0.4, w + 0.4, -0.4, v + 0.4, h - 1.4, h);                       // a small collar that stays under the floor
                    break;
                case MosqueThing.GalleryRail:
                    {
                        // a lattice one sees through: slender upright bars between two rails
                        bool alongU = t.Seed == 1;
                        double len = alongU ? w : v, lo = MosqueInterior.GalleryHigh;
                        Action<RMat, double, double, double, double> bar = delegate(RMat m, double a0, double a1, double z0, double z1)
                        {
                            if (alongU) s.Box(m, a0, a1, 0.6, v - 0.6, z0, z1); else s.Box(m, 0.6, w - 0.6, a0, a1, z0, z1);
                        };
                        bar(woodDark, 0, len, lo, lo + 1);
                        bar(wood, 0, len, h - 1.2, h);
                        for (double a = 0; a < len - 0.8; a += 3.6) bar(Smooth(Ramp.Wood, 1), a, a + 0.8, lo + 1, h - 1.2);
                        bar(wood, 0, 1.4, lo, h + 1.2);
                        break;
                    }
                case MosqueThing.Stair:
                    s.Box(wood, 0, w, 0, v, 0, h - 1); s.Box(red, 3, w - 3, 0, v, h - 1, h);
                    s.Box(woodLight, 0, w, v - 0.8, v, h - 1.4, h - 0.6);                          // the nosing of the step
                    break;
                case MosqueThing.StairRail:
                    {
                        // from the foot (v = the length) up to the gallery (v = 0): a stringer along the steps, close upright bars and one sloping handrail
                        double step = v / MosqueInterior.Steps, low = 9, high = MosqueInterior.GalleryHigh + 9;
                        Func<double, double> tread = delegate(double a) { return 4 * Math.Min(MosqueInterior.Steps, Math.Floor((v - a) / step) + 1); };
                        Func<double, double> top = delegate(double a) { return high - (high - low) * a / v; };
                        for (double a = 0; a < v - 0.01; a += 1)
                        {
                            double b = Math.Min(v, a + 1.05), mid = (a + b) / 2;
                            s.Box(woodDark, 0, w, a, b, tread(mid) - 1.6, tread(mid) + 0.4);
                            s.Box(woodLight, -0.2, w + 0.2, a, b, top(mid) - 1.3, top(mid));
                        }
                        for (double a = 2.2; a < v - 2; a += 3.3) s.Box(Smooth(Ramp.Wood, 1), 0.3, w - 0.3, a, a + 0.9, tread(a + 0.45), top(a + 0.45) - 1);
                        // the newels at the foot and at the head, each with a brass knob
                        s.Box(wood, -0.4, w + 0.4, v - 1.8, v + 0.2, 0, low + 2); s.Sphere(gold, w / 2, v - 0.8, low + 3.2, 1.4);
                        s.Box(wood, -0.4, w + 0.4, -0.2, 1.6, MosqueInterior.GalleryHigh - 3, high + 1); s.Sphere(gold, w / 2, 0.7, high + 2.2, 1.4);
                        break;
                    }
                case MosqueThing.MinberRail:
                    {
                        // a pierced marble balustrade: a plinth on the step, slender uprights with a pointed opening between them and a sloping coping with a gold line
                        int k = t.Seed % 10;
                        bool flat = k == MosqueInterior.Steps;
                        double rise = flat ? 0 : 4.0 * v / (MosqueInterior.MinberStepD * 24), low = t.Z0, near = flat ? 7 : 6;           // v = 0 is towards the wall, the higher end
                        Func<double, double> cap = delegate(double a) { return low + near + rise * (1 - a / v); };
                        s.Box(marbleDim, 0, w, 0, v, low, low + 1.2);
                        for (double a = 0; a < v - 0.01; a += 1)
                        {
                            double b = Math.Min(v, a + 1.05), mid = (a + b) / 2;
                            s.Box(marble, -0.2, w + 0.2, a, b, cap(mid) - 1.6, cap(mid));
                            s.Box(gold, -0.35, w + 0.35, a, b, cap(mid) - 2.2, cap(mid) - 1.6);
                        }
                        for (double a = 0.2; a < v - 0.6; a += 3.1)
                        {
                            s.Box(marble, 0.1, w - 0.1, a, a + 1, low + 1.2, cap(a + 0.5) - 2);
                            double head = cap(Math.Min(v, a + 2)) - 3.4;
                            if (a + 3.1 < v) { s.Box(marbleDim, 0.2, w - 0.2, a + 1, a + 1.5, head, head + 1.4); s.Box(marbleDim, 0.2, w - 0.2, a + 2.6, a + 3.1, head, head + 1.4); }
                        }
                        if (k == 0) { s.Box(marble, -0.5, w + 0.5, v - 2, v + 0.2, 0, cap(v) + 1.5); s.Sphere(gold, w / 2, v - 0.9, cap(v) + 2.8, 1.5); }          // the newel at the foot
                        break;
                    }
                case MosqueThing.Muezzin:
                    {
                        s.Shadow(w / 2 + 3, v / 2 + 3, w / 2 + 1, v / 2 + 1);
                        foreach (double u in new[] { 1.0, w / 2 - 1, w - 3 }) foreach (double q in new[] { 1.0, v - 3 }) s.Box(marbleDim, u, u + 2, q, q + 2, 0, h - 3);
                        s.Box(marble, -0.5, w + 0.5, -0.5, v + 0.5, h - 3, h - 1);
                        s.Box(green, 1, w - 1, 1, v - 1, h - 1, h);
                        s.Box(gold, -0.8, w + 0.8, v + 0.5, v + 0.8, h - 2.4, h - 1.6);
                        s.Box(wood, 0, w, 0, 1, h + 5, h + 6); for (double u = 0; u < w; u += 6) s.Box(wood, u, u + 1, 0, 1, h, h + 5);                 // the rail on the far side
                        foreach (double u in new[] { 0.0, w - 1.2 }) s.Box(gold, u, u + 1.2, v - 1.2, v, h, h + 5);
                        break;
                    }
                case MosqueThing.Partition:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2 + 1, v / 2);
                    s.Box(woodDark, 0, w, 0, v, 0, 1.6);
                    for (double u = 0; u <= w - 1.4; u += 5.4) s.Box(Smooth(Ramp.Wood), u, u + 1.4, 1, v - 1, 1.6, h - 1.4);
                    s.Box(wood, -0.6, w + 0.6, -0.2, v + 0.2, h - 1.4, h);
                    foreach (double u in new[] { 0.0, w - 2 }) s.Box(gold, u, u + 2, 0.4, v - 0.4, h, h + 2);
                    break;
                case MosqueThing.ShoeRack:
                    {
                        bool alongU = w > v;
                        double len = alongU ? w : v;
                        s.Shadow(w / 2 + 2, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                        Action<RMat, double, double, double, double> board = delegate(RMat m, double a0, double a1, double z0, double z1)
                        {
                            if (alongU) s.Box(m, a0, a1, 0, v, z0, z1); else s.Box(m, 0, w, a0, a1, z0, z1);
                        };
                        for (double a = 0; a <= len - 1.4; a += (len - 1.4) / 4) board(woodDark, a, a + 1.4, 0, h);
                        board(wood, 0, len, 2.4, 3.4); board(wood, 0, len, 8.2, 9.2); board(woodLight, -0.5, len + 0.5, h - 1, h);
                        break;
                    }
                case MosqueThing.QuranShelf:
                    {
                        Action<RMat, double, double, double, double, double, double> box = delegate(RMat m, double a0, double a1, double d0, double d1, double z0, double z1) { s.Box(m, a0, a1, d0, d1, z0, z1); };
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2 + 1, v / 2);
                        s.Box(woodDark, 0, w, 0, 2, 0, h);
                        foreach (double u in new[] { 0.0, w / 2 - 0.8, w - 1.6 }) s.Box(wood, u, u + 1.6, 2, v, 0, h);
                        foreach (double z in new[] { 1.4, 6.8 })
                        {
                            s.Box(wood, 0, w, 2, v, z - 1, z);
                            double a = 2.4;
                            for (int n = 0; a < w - 4; n++)
                            {
                                if (a > w / 2 - 3.4 && a < w / 2 + 1.6) a = w / 2 + 1.6;
                                box(Smooth(new[] { Ramp.Pine, Ramp.Green, Ramp.Red, Ramp.Pine, Ramp.Blue }[City.Hash(n, (int)z, 345) % 5]), a, a + 1.7, 2, v - 1, z, z + 4.4);
                                box(Smooth(Ramp.Yellow, 1), a + 0.3, a + 1.4, v - 1, v - 0.8, z + 2.6, z + 3.4);
                                a += 2.1;
                            }
                        }
                        s.Box(woodLight, -0.6, w + 0.6, -0.4, v + 0.6, h - 1.2, h);
                        break;
                    }
                case MosqueThing.BookStand:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2 - 1);
                        foreach (double q in new[] { 2.0, v - 3.4 })
                        {
                            s.Box(woodDark, 1, 3, q, q + 1.4, 0, 3); s.Box(woodDark, w - 3, w - 1, q, q + 1.4, 0, 3);
                            s.Box(wood, 3, w - 3, q, q + 1.4, 2, 4.6);
                        }
                        s.Box(woodLight, 0.6, w - 0.6, 1, v - 1, 4.6, 5.6);
                        s.Box(green, 1.4, w - 1.4, 1.6, v - 1.6, 5.6, 6.2); s.Box(Smooth(Ramp.White), 2, w - 2, 2.2, v / 2 - 0.3, 6.2, 7); s.Box(Smooth(Ramp.White), 2, w - 2, v / 2 + 0.3, v - 2.2, 6.2, 7);
                        break;
                    }
                case MosqueThing.Beads:
                    {
                        double m = w / 2, q = v / 2;
                        s.Shadow(m + 1, q + 1, 4, 3.4);
                        s.Frustum(woodDark, 'z', m, q, 0, 1.4, 4, 3.4, 10); s.Box(wood, m - 0.8, m + 0.8, q - 0.8, q + 0.8, 1.4, h - 1);
                        s.Box(gold, m - 3.6, m + 3.6, q - 0.6, q + 0.6, h - 2, h - 1); s.Box(gold, m - 0.6, m + 0.6, q - 3.6, q + 3.6, h - 2, h - 1);
                        Ramp[] strings = { Ramp.Green, Ramp.Red, Ramp.Sea, Ramp.Dark };
                        for (int k = 0; k < 4; k++)
                        {
                            double u = k < 2 ? m + (k == 0 ? -3.4 : 3.4) : m, vv = k < 2 ? q : q + (k == 2 ? -3.4 : 3.4);
                            for (double z = h - 3.4; z > h - 12 - k; z -= 1.8) s.Sphere(Smooth(strings[k]), u, vv, z, 0.9);
                        }
                        break;
                    }
                case MosqueThing.Chandelier:
                    {
                        double ci = w / 2, cj = v / 2;
                        // the ring of brass in short pieces, small cups on it, four chains up to the dome
                        for (int k = 0; k < 56; k++)
                        {
                            double a = k * Math.PI / 28, u = ci + Math.Cos(a) * 44.4, q = cj + Math.Sin(a) * 34.8;
                            s.Box(Smooth(Ramp.Yellow, k % 2 == 0 ? 0 : -1), u - 2.4, u + 2.4, q - 2, q + 2, 37, 38.4);
                        }
                        for (int k = 0; k < 14; k++)
                        {
                            double a = k * Math.PI / 7, u = ci + Math.Cos(a) * 44.4, q = cj + Math.Sin(a) * 34.8;
                            s.Frustum(Smooth(Ramp.Yellow, 1), 'z', u, q, 38.4, 1.6, 1, 1.8, 8);
                        }
                        // drops of glass under the ring, so it is seen to hang
                        for (int k = 0; k < 14; k++)
                        {
                            double a = k * Math.PI / 7 + Math.PI / 14, u = ci + Math.Cos(a) * 44.4, q = cj + Math.Sin(a) * 34.8;
                            s.Box(Smooth(Ramp.Steel, -1), u - 0.4, u + 0.4, q - 0.4, q + 0.4, 34, 37);
                            s.Sphere(Smooth(Ramp.Glass, 1), u, q, 33, 1.2);
                        }
                        for (int k = 0; k < 6; k++)
                        {
                            double a = k * Math.PI / 3 + Math.PI / 6, u = ci + Math.Cos(a) * 44.4, q = cj + Math.Sin(a) * 34.8;
                            for (int n = 1; n < 44; n++)
                            {
                                double f = n / 44.0;
                                s.Box(Smooth(Ramp.Steel, n % 3 == 0 ? 1 : -1), u + (ci - u) * f - 0.45, u + (ci - u) * f + 0.45, q + (cj - q) * f - 0.45, q + (cj - q) * f + 0.45, 38.4 + 40 * f, 38.4 + 40 * f + 1.1);
                            }
                        }
                        s.Sphere(gold, ci, cj, 79.5, 2.6);
                        s.Box(Smooth(Ramp.Steel, -1), ci - 0.6, ci + 0.6, cj - 0.6, cj + 0.6, 82, 96);
                        break;
                    }
                default:
                    s.Box(stone, 0, w, 0, v, 0, Math.Max(2, h));
                    break;
            }
            return s.Render(true);
        }
    }
}
