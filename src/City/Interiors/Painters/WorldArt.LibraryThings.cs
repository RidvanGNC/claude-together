// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    // The furniture of the library: bookcases and rows of shelves full of books, reading tables with green lamps, study desks, the loan desk, the catalogue, the magazines,
    // armchairs and the things of the children's corner. Every thing is a picture of solids; its far corner on the floor is the origin (u along i, v along j, in pixels).
    static partial class WorldArt
    {
        static readonly Ramp[] BookCovers = { Ramp.Red, Ramp.Blue, Ramp.Green, Ramp.Yellow, Ramp.Orange, Ramp.Slate, Ramp.Terra, Ramp.Sea, Ramp.Cream, Ramp.Brick, Ramp.Pine, Ramp.White };

        /// <summary>
        /// A shelf of books from a0 to a1 along the front: each book a thin spine of its own colour and height, with a gold band on some, a few leaning or lying, a gap now
        /// and then. The box function takes (material, from, to along the front, from, to in depth, bottom, top).
        /// </summary>
        static void BookRow(Action<RMat, double, double, double, double, double, double> box, double a0, double a1, double back, double front, double z, double high, int salt)
        {
            double a = a0;
            for (int n = 0; a < a1 - 1.2; n++)
            {
                int h = City.Hash(n, salt, 311);
                if (h % 17 == 0) { a += 2.2; continue; }                                                   // a gap
                if (h % 13 == 0 && a < a1 - 6)                                                             // a few lying flat
                {
                    for (int k = 0; k < 3; k++) box(Smooth(BookCovers[City.Hash(n, salt + k, 312) % BookCovers.Length], k % 2 == 0 ? 0 : 1), a + 0.2 * k, a + 5.2 - 0.3 * k, back, front - 0.3, z + k * 1.3, z + (k + 1) * 1.3);
                    a += 6;
                    continue;
                }
                double wide = 1.4 + (h >> 5) % 3 * 0.45, tall = high - 0.4 - (h >> 8) % 3 * 0.9;
                Ramp c = BookCovers[(h >> 11) % BookCovers.Length];
                box(Smooth(c, (h >> 3) % 3 == 0 ? 1 : ((h >> 3) % 3 == 1 ? 0 : -1)), a, Math.Min(a1, a + wide), back, front - ((h >> 14) % 3) * 0.4, z, z + tall);
                if ((h >> 16) % 4 == 0) box(Smooth(Ramp.Yellow, 1), a + 0.1, Math.Min(a1, a + wide - 0.1), front - ((h >> 14) % 3) * 0.4, front - ((h >> 14) % 3) * 0.4 + 0.2, z + tall - 2, z + tall - 1.2);
                a += wide + 0.15;
            }
        }

        static Sprite MakeLibraryThing(RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            RayScene s = new RayScene();
            RMat wood = RMat.Of(Ramp.Wood), woodDark = RMat.Of(Ramp.Wood, -1), woodLight = RMat.Of(Ramp.Wood, 1), steel = RMat.Of(Ramp.Steel), dark = RMat.Of(Ramp.Dark, 1),
                 white = RMat.Of(Ramp.White), gold = RMat.Of(Ramp.Yellow), green = RMat.Of(Ramp.Pine), red = RMat.Of(Ramp.Red), cream = RMat.Of(Ramp.Cream, 1), stone = RMat.Of(Ramp.Stone);
            switch (t.Kind)
            {
                case LibraryThing.WallCase:
                    {
                        bool frontV = w >= v;
                        double len = frontV ? w : v, deep = frontV ? v : w;
                        Action<RMat, double, double, double, double, double, double> box = delegate(RMat m, double a0, double a1, double d0, double d1, double z0, double z1)
                        {
                            if (frontV) s.Box(m, a0, a1, d0, d1, z0, z1); else s.Box(m, d0, d1, a0, a1, z0, z1);
                        };
                        box(woodDark, 0, len, 0, 3, 0, h);
                        box(wood, 0, 1.6, 3, deep, 0, h); box(wood, len - 1.6, len, 3, deep, 0, h);
                        double step = (h - 3) / 4;
                        for (int k = 0; k < 4; k++)
                        {
                            double z = 2 + k * step;
                            box(wood, 1.6, len - 1.6, 3, deep, z - 1.2, z);
                            BookRow(box, 2.2, len - 2.2, 3, deep - 1, z, step - 1.4, t.Seed * 11 + k);
                        }
                        box(wood, -0.6, len + 0.6, -0.4, deep + 0.8, h - 1.6, h);
                        box(woodDark, 0, len, 0, deep - 0.4, h, h + 1);
                        break;
                    }
                case LibraryThing.Stack:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 3, w / 2 + 2, v / 2 + 1);
                        Action<RMat, double, double, double, double, double, double> box = delegate(RMat m, double a0, double a1, double d0, double d1, double z0, double z1) { s.Box(m, a0, a1, d0, d1, z0, z1); };
                        s.Box(woodDark, 0, w, 3.5, 6, 0, h);
                        for (double a = 0; a <= w - 1.6; a += (w - 1.6) / 4) s.Box(wood, a, a + 1.6, 0, v, 0, h);
                        for (int k = 0; k < 3; k++)
                        {
                            double z = 2 + k * 6.0;
                            s.Box(wood, 0, w, 0, v, z - 1.1, z);
                            for (int part = 0; part < 4; part++)
                            {
                                double a = part * (w - 1.6) / 4;
                                BookRow(box, a + 2.2, a + (w - 1.6) / 4 - 0.4, 6, v - 0.8, z, 4.9, t.Seed * 41 + k * 7 + part);
                            }
                        }
                        s.Box(wood, -0.8, w + 0.8, -0.6, v + 0.8, h - 1.4, h);
                        // the end of the row, with the number of its shelf mark
                        s.Box(woodDark, w - 0.4, w + 0.8, -0.2, v + 0.2, 0, h - 1.4);
                        s.Box(cream, w + 0.8, w + 1.1, 0.6, v - 0.6, 9, 17);
                        Sprite sp = s.Render(true);
                        FaceText(sp, new[] { "100", "300", "500", "800" }[t.Seed % 4], w + 1.2, v - 1.4, 15.5, 0x3A2418, 1, true);
                        return sp;
                    }
                case LibraryThing.Table:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 3, w / 2 + 1, v / 2 + 2);
                        foreach (double u in new[] { 1.5, w - 4 }) foreach (double q in new[] { 2.0, v - 4.5 }) s.Box(woodDark, u, u + 2.5, q, q + 2.5, 0, 9);
                        s.Box(wood, 3, w - 3, 3, v - 3, 7, 9);
                        s.Box(woodLight, -0.5, w + 0.5, -0.5, v + 0.5, 9, 10.6);
                        s.Box(Smooth(Ramp.Wood), 3, w - 3, 3, v - 3, 10.6, 11);
                        foreach (double di in new[] { 0.65, 1.75 })
                        {
                            double u = di * 24, q = v / 2;
                            // a banker's lamp: a brass foot and stem, a narrow green shade with the light under it
                            s.Box(gold, u - 1.6, u + 1.6, q - 1.1, q + 1.1, 11, 11.8);
                            s.Box(gold, u - 0.4, u + 0.4, q - 0.4, q + 0.4, 11.8, 16);
                            s.Box(RMat.Lamp(0xFFE9A8), u - 3, u + 3, q - 0.6, q + 1.8, 14.8, 15.7);
                            s.Frustum(green, 'u', q + 0.3, 16.6, u - 3.6, 7.2, 1.5, 1.5, 10);
                        }
                        int seed = t.Seed;
                        s.Box(Smooth(BookCovers[seed % 6]), w / 2 - 3, w / 2 + 3, 5, 10, 11, 12.6); s.Box(Smooth(BookCovers[(seed + 3) % 6]), w / 2 - 2.4, w / 2 + 2.8, 5.6, 9.6, 12.6, 14);
                        break;
                    }
                case LibraryThing.Seat:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                        foreach (double u in new[] { 0.8, w - 2 }) foreach (double q in new[] { 0.6, v - 1.8 }) s.Box(woodDark, u, u + 1.2, q, q + 1.2, 0, 4.4);
                        s.Box(wood, 0, w, 0, v, 4.4, 5.2);
                        s.Box(t.Seed == 1 ? RMat.Of(Ramp.Slate) : green, 0.8, w - 0.8, 0.8, v - 0.8, 5.2, 6);
                        break;
                    }
                case LibraryThing.SeatBack:
                    {
                        bool alongV = v > w;                                       // the back of a chair that faces +i or -i runs along j
                        Action<RMat, double, double, double, double> bar = delegate(RMat m, double a0, double a1, double z0, double z1)
                        {
                            if (alongV) s.Box(m, 0.4, w - 0.4, a0, a1, z0, z1); else s.Box(m, a0, a1, 0.4, v - 0.4, z0, z1);
                        };
                        double len = alongV ? v : w;
                        bar(woodDark, 0.6, 2, 0, 14); bar(woodDark, len - 2, len - 0.6, 0, 14);
                        bar(wood, 2, len - 2, 11.2, 13.8); bar(wood, len / 2 - 1.2, len / 2 + 1.2, 6, 11.2);
                        break;
                    }
                case LibraryThing.Carrel:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 1, w / 2 + 1, v / 2);
                        RMat panel = RMat.Of(Ramp.Slate, 1);
                        s.Box(panel, 0, w, 0, 2, 0, h); s.Box(woodDark, -0.3, w + 0.3, -0.3, 2.3, h, h + 1);
                        s.Box(panel, w - 2, w, 2, v, 0, h); s.Box(woodDark, w - 2.3, w + 0.3, 2, v + 0.3, h, h + 1);
                        s.Box(woodDark, 1, 2.5, v - 3, v - 1.5, 0, 9.4);
                        s.Box(woodLight, 0, w - 2, 2, v - 1, 9.4, 11);
                        s.Box(dark, w - 9, w - 5, 5, 9, 11, 11.8); s.Box(steel, w - 7.4, w - 6.4, 6.6, 7.4, 11.8, 15); s.Frustum(RMat.Lamp(0xFFF0C0), 'z', w - 7, 7.5, 14, 2.4, 2.6, 1.4, 8);
                        s.Box(Smooth(BookCovers[(t.Seed * 5 + 2) % BookCovers.Length]), w - 12, w - 6, v - 9, v - 4, 11, 13);
                        s.Box(white, 3, 8, v - 8, v - 4, 11, 11.4);
                        break;
                    }
                case LibraryThing.Counter:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 3, w / 2 + 2, v / 2 + 2);
                        s.Box(wood, 0, w, 1, v - 1.5, 0, 11);
                        foreach (double u in new[] { 0.8, w - 3.4 }) s.Box(woodDark, u, u + 2.6, v - 1.5, v - 0.9, 1.5, 9.5);
                        s.Box(cream, w / 2 - 29, w / 2 + 29, v - 1.5, v - 1, 2, 9.4);
                        s.Box(woodLight, -1, w + 1, 0, v + 0.5, 11, 12.8);
                        foreach (double u in new[] { 6.0, w - 20 }) { s.Box(dark, u, u + 9, 2, 3.4, 14, 20); s.Box(steel, u + 3.8, u + 5.2, 2.2, 3.2, 12.8, 14.4); s.Box(dark, u + 1, u + 8, 6, 9, 12.8, 13.4); }
                        for (int k = 0; k < 5; k++) s.Box(Smooth(BookCovers[(k * 5 + 1) % BookCovers.Length]), w - 9.5 + (k % 2) * 0.5, w - 2.5, 4, 10, 12.8 + k * 1.2, 14 + k * 1.2);
                        s.Frustum(RMat.Of(Ramp.Blue), 'z', 22, 7, 12.8, 4, 2, 2.4, 8); s.Box(Smooth(Ramp.Yellow), 21.4, 22, 6.4, 7, 16.8, 20); s.Box(Smooth(Ramp.Red), 22.6, 23.2, 7.2, 7.8, 16.8, 19);
                        s.Box(dark, w / 2 - 3, w / 2 + 2, 8, 11, 12.8, 13.6);
                        Sprite sp = s.Render(true);
                        string label = Loc.T("LOANS");
                        FaceText(sp, label, w / 2 - PixelFont.Width(label) / 2.0, v - 0.9, 8.2, 0x3A2418, 1, false);
                        return sp;
                    }
                case LibraryThing.HoldShelf:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2 + 1, v / 2);
                        Action<RMat, double, double, double, double, double, double> box = delegate(RMat m, double a0, double a1, double d0, double d1, double z0, double z1) { s.Box(m, a0, a1, d0, d1, z0, z1); };
                        s.Box(woodDark, 0, w, 0, 2.5, 0, h);
                        foreach (double u in new[] { 0.0, w / 2 - 0.8, w - 1.6 }) s.Box(wood, u, u + 1.6, 2.5, v, 0, h);
                        foreach (double z in new[] { 1.5, 7.5 }) { s.Box(wood, 0, w, 2.5, v, z - 1, z); BookRow(box, 2.2, w / 2 - 1.4, 2.5, v - 0.8, z, 5, (int)z); BookRow(box, w / 2 + 1.4, w - 2.2, 2.5, v - 0.8, z, 5, (int)z + 3); }
                        s.Box(woodLight, -0.6, w + 0.6, -0.4, v + 0.6, h - 1.2, h);
                        break;
                    }
                case LibraryThing.ReturnBox:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                        s.Box(dark, 0.5, w - 0.5, 0.5, v - 0.5, 0, 1.5);
                        s.Box(red, 0, w, 0, v, 1.5, h - 2);
                        s.Box(RMat.Of(Ramp.Red, -1), -0.5, w + 0.5, -0.5, v + 0.5, h - 2, h);
                        s.Box(dark, 3, w - 3, v, v + 0.5, h - 5.5, h - 4);
                        s.Box(Smooth(BookCovers[1]), 4, 10, 3, 8, h, h + 1.4); s.Box(white, 4.4, 9.6, 8, 8.2, h + 0.3, h + 1);
                        Sprite sp = s.Render(true);
                        string label = Loc.T("RETURNS");
                        FaceText(sp, label, w / 2 - PixelFont.Width(label) / 2.0, v + 0.4, 7.5, 0xFFF4F0, 1, false);
                        return sp;
                    }
                case LibraryThing.Catalog:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                        foreach (double u in new[] { 1.0, w / 2 - 1, w - 3 }) s.Box(steel, u, u + 2, 2, v - 4, 0, 9);
                        s.Box(woodLight, -0.5, w + 0.5, 0, v, 9, 10.6);
                        foreach (double u in new[] { 5.0, w - 17 })
                        {
                            s.Box(dark, u, u + 12, 2, 3.4, 12, 20.5);
                            s.Box(RMat.Lamp(0x7EC4F0), u + 1, u + 11, 3.4, 3.8, 13, 19.5);
                            s.Box(Smooth(Ramp.White), u + 2, u + 9, 3.8, 4, 17.2, 18); s.Box(Smooth(Ramp.White), u + 2, u + 7, 3.8, 4, 15.2, 16);
                            s.Box(steel, u + 5.2, u + 6.8, 2.2, 3.2, 10.6, 12.4);
                            s.Box(dark, u + 1.5, u + 10.5, 6.5, 10, 10.6, 11.4);
                        }
                        break;
                    }
                case LibraryThing.Magazines:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                        s.Box(woodDark, 0, w, 0, 2, 0, h);
                        s.Box(wood, 0, 1.4, 2, v, 0, h - 3); s.Box(wood, w - 1.4, w, 2, v, 0, h - 3);
                        for (int step = 0; step < 3; step++)
                        {
                            double z = 2 + step * 5.2, q = v - 2.4 - step * 2.6;
                            s.Box(wood, 1.4, w - 1.4, 2, q + 2, z - 1, z);
                            int n = 0;
                            for (double u = 3; u < w - 8; u += 8.2, n++)
                            {
                                Ramp c = BookCovers[City.Hash(n, step, 331) % BookCovers.Length];
                                s.Box(Smooth(c), u, u + 6.8, q, q + 1.2, z, z + 4.8);
                                s.Box(Smooth(Ramp.White), u + 0.8, u + 6, q + 1.2, q + 1.4, z + 3.2, z + 4);
                                s.Box(Smooth(Packet(n, step, 332)), u + 1.6, u + 5.2, q + 1.2, q + 1.4, z + 0.8, z + 2.4);
                            }
                        }
                        s.Box(wood, -0.5, w + 0.5, -0.4, 3, h, h + 1.2);
                        break;
                    }
                case LibraryThing.ArmSeat:
                    {
                        RMat cloth = t.Seed == 0 ? RMat.Of(Ramp.Green) : RMat.Of(Ramp.Orange), cloth2 = t.Seed == 0 ? RMat.Of(Ramp.Green, 1) : RMat.Of(Ramp.Orange, 1);
                        s.Shadow(w / 2 + 2, v / 2 + 1, w / 2 + 1, v / 2 + 1);
                        foreach (double u in new[] { 1.0, w - 3 }) s.Box(woodDark, u, u + 2, v - 3, v - 1, 0, 2);
                        s.Box(cloth, 0, w, 0, v, 2, 4.5);
                        s.Box(cloth2, 4, w - 4, 0, v - 0.5, 4.5, 6);
                        s.Box(cloth, 0, 4, 0, v, 4.5, 9.5); s.Box(cloth, w - 4, w, 0, v, 4.5, 9.5);
                        break;
                    }
                case LibraryThing.ArmBack:
                    {
                        RMat cloth = t.Seed == 0 ? RMat.Of(Ramp.Green) : RMat.Of(Ramp.Orange);
                        s.Box(cloth, 0, w, 0, v, 2, h - 2);
                        s.Frustum(cloth, 'u', v / 2, h - 2.4, 1, w - 2, v / 2, v / 2, 10);
                        break;
                    }
                case LibraryThing.LowTable:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                        s.Frustum(woodDark, 'z', w / 2, v / 2, 0, 1, 4.4, 4.4, 12); s.Box(woodDark, w / 2 - 1, w / 2 + 1, v / 2 - 1, v / 2 + 1, 1, 6);
                        s.Frustum(woodLight, 'z', w / 2, v / 2, 6, 1.4, 8, 8, 16);
                        s.Box(white, w / 2 - 6, w / 2 + 1, v / 2 - 3, v / 2 + 2, 7.4, 8); s.Box(Smooth(Ramp.Dark), w / 2 - 5, w / 2, v / 2 - 2, v / 2 - 1.2, 8, 8.2);
                        s.Frustum(RMat.Of(Ramp.Red), 'z', w / 2 + 4, v / 2 + 1, 7.4, 2.6, 1.5, 1.7, 8);
                        break;
                    }
                case LibraryThing.KidShelf:
                    {
                        Action<RMat, double, double, double, double, double, double> box = delegate(RMat m, double a0, double a1, double d0, double d1, double z0, double z1) { s.Box(m, d0, d1, a0, a1, z0, z1); };
                        s.Shadow(w / 2 + 3, v / 2 + 1, w / 2 + 1, v / 2);
                        s.Box(white, 0, 3, 0, v, 0, h);
                        Ramp[] sides = { Ramp.Red, Ramp.Yellow, Ramp.Blue, Ramp.Leaf };
                        for (int k = 0; k <= 4; k++) { double a = k * (v - 1.8) / 4; s.Box(RMat.Of(sides[k % 4]), 3, w, a, a + 1.8, 0, h); }
                        for (int k = 0; k < 4; k++)
                        {
                            double a = k * (v - 1.8) / 4;
                            s.Box(white, 3, w, a + 1.8, a + (v - 1.8) / 4, 5, 6);
                            BookRow(box, a + 2.4, a + (v - 1.8) / 4 - 0.4, 3, w - 0.8, 0.4, 4.4, 60 + k);
                            if (k % 2 == 0) BookRow(box, a + 2.4, a + (v - 1.8) / 4 - 0.4, 3, w - 0.8, 6, 5, 70 + k);
                            else { s.Sphere(Smooth(sides[(k + 2) % 4]), w - 4, a + (v - 1.8) / 8 + 1, 8.6, 2.6); }
                        }
                        s.Box(woodLight, -0.4, w + 0.6, -0.4, v + 0.4, h, h + 1.2);
                        break;
                    }
                case LibraryThing.KidTable:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                        foreach (double u in new[] { 2.0, w - 4 }) foreach (double q in new[] { 2.0, v - 4 }) s.Box(RMat.Of(Ramp.Blue), u, u + 2, q, q + 2, 0, 5.4);
                        s.Box(RMat.Of(Ramp.Yellow), 0, w, 0, v, 5.4, 7);
                        s.Box(white, 6, 13, 6, 12, 7, 7.4); s.Box(Smooth(Ramp.Red), 7, 11, 8, 9, 7.4, 7.6); s.Box(Smooth(Ramp.Blue), 8, 12, 10, 11, 7.4, 7.6);
                        for (int k = 0; k < 5; k++) s.Box(Smooth(new[] { Ramp.Red, Ramp.Blue, Ramp.Leaf, Ramp.Orange, Ramp.Slate }[k]), w - 12 + k * 1.8, w - 11 + k * 1.8, 5, 11, 7, 8);
                        s.Box(Smooth(Ramp.Green), 5, 12, v - 9, v - 4, 7, 8.4); s.Box(white, 12, 12.4, v - 8.6, v - 4.4, 7.3, 8);
                        break;
                    }
                case LibraryThing.Stool:
                    {
                        RMat m = RMat.Of(new[] { Ramp.Red, Ramp.Blue, Ramp.Leaf, Ramp.Orange }[t.Seed % 4]);
                        s.Frustum(RMat.Of(Ramp.Wood), 'z', w / 2, v / 2, 0, 3.4, 2.4, 2.4, 10);
                        s.Frustum(m, 'z', w / 2, v / 2, 3.4, 1.8, 4, 4, 12);
                        break;
                    }
                case LibraryThing.BeanBag:
                    {
                        Ramp c = t.Seed == 0 ? Ramp.Red : Ramp.Blue;
                        s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                        s.Frustum(RMat.Of(c), 'z', w / 2, v / 2, 0, 3, 7.6, 7.2, 12);
                        s.Frustum(RMat.Of(c), 'z', w / 2, v / 2, 3, 2, 7.2, 4.6, 12);
                        s.Sphere(Smooth(c, 1), w / 2 - 1, v / 2 - 4, 3.6, 3);
                        break;
                    }
                case LibraryThing.Horse:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2 - 1);
                        foreach (double q in new[] { 2.5, v - 4 }) { s.Box(red, 2, w - 2, q, q + 1.5, 0.8, 2); s.Box(red, 0.5, 3, q, q + 1.5, 1.8, 3); s.Box(red, w - 3, w - 0.5, q, q + 1.5, 1.8, 3); }
                        foreach (double u in new[] { 5.0, w - 7 }) foreach (double q in new[] { 3.0, v - 4.5 }) s.Box(woodLight, u, u + 1.5, q, q + 1.5, 2, 6);
                        s.Box(woodLight, 4, w - 4, 3, v - 3, 5.5, 8.5); s.Box(RMat.Of(Ramp.Blue), 7, w - 8, 2.6, v - 2.6, 8.5, 9.4);
                        s.Box(woodLight, w - 7, w - 4, 4, v - 4, 8, 13); s.Box(woodLight, w - 5, w - 1, 4, v - 4, 11, 13.5);
                        s.Box(woodDark, w - 7.6, w - 6.4, 4.4, v - 4.4, 8.5, 14); s.Box(woodDark, 2.5, 4, v / 2 - 1, v / 2 + 1, 4, 8);
                        s.Box(Smooth(Ramp.Dark), w - 3, w - 2.2, v - 4, v - 3.8, 12, 12.8);
                        break;
                    }
                case LibraryThing.Globe:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 2, 6, 5);
                        s.Frustum(woodDark, 'z', w / 2, v / 2, 0, 1.4, 5, 4.4, 12); s.Box(woodDark, w / 2 - 0.8, w / 2 + 0.8, v / 2 - 0.8, v / 2 + 0.8, 1.4, 9);
                        s.Sphere(RMat.Of(Ramp.Sea), w / 2, v / 2, 15, 6);
                        s.Sphere(Smooth(Ramp.Leaf), w / 2 + 2.6, v / 2 + 3.4, 16.4, 2.4); s.Sphere(Smooth(Ramp.Leaf), w / 2 + 4.2, v / 2 + 0.6, 12.8, 1.9); s.Sphere(Smooth(Ramp.Sand), w / 2 - 0.6, v / 2 + 4.6, 17.6, 1.6);
                        s.Box(gold, w / 2 - 0.5, w / 2 + 0.5, v / 2 - 0.5, v / 2 + 0.5, 20.6, 22);
                        break;
                    }
                case LibraryThing.FloorLamp:
                    s.Shadow(w / 2 + 1, v / 2 + 1, 4, 3.4);
                    s.Frustum(dark, 'z', w / 2, v / 2, 0, 1.2, 3.8, 3.4, 10);
                    s.Box(gold, w / 2 - 0.6, w / 2 + 0.6, v / 2 - 0.6, v / 2 + 0.6, 1.2, 20);
                    s.Frustum(RMat.Lamp(0xFFE2A0), 'z', w / 2, v / 2, 19.5, 7, 6, 3.4, 12);
                    s.Frustum(gold, 'z', w / 2, v / 2, 26.5, 1, 3.4, 3, 10);
                    break;
                case LibraryThing.Plant:
                    {
                        RoomThing like = new RoomThing(); like.Kind = BankThing.Plant; like.Seed = t.Seed; like.I0 = t.I0; like.J0 = t.J0; like.I1 = t.I1; like.J1 = t.J1; like.Z1 = t.Z1;
                        return MakeBankThing(like);
                    }
                default:
                    s.Box(stone, 0, w, 0, v, 0, Math.Max(2, h));
                    break;
            }
            return s.Render(true);
        }
    }
}
