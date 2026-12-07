// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    // The furniture of the school, built from solids with the sprite renderer. Every thing has its far corner on the floor as the origin (u along i, v along j, in pixels, 24 to a tile).
    static partial class WorldArt
    {
        static readonly Ramp[] SchoolSeat = { Ramp.Orange, Ramp.Blue, Ramp.Green, Ramp.Red };
        static readonly Ramp[] BookColours = { Ramp.Red, Ramp.Blue, Ramp.Green, Ramp.Yellow, Ramp.Orange, Ramp.Cream, Ramp.Slate, Ramp.Terra, Ramp.Sea };

        // a run of books standing on a shelf, along i (the spines look at +j) or along j (the spines look at +i)
        static void Books(RayScene s, double a0, double a1, double z, double top, bool alongI, double face, int salt)
        {
            double a = a0;
            int n = 0;
            while (a < a1 - 1)
            {
                int h = City.Hash(salt, n++, 733);
                double width = 1.2 + (h % 3) * 0.7, height = 5 + (h >> 3) % 4;
                if (z + height > top) height = top - z;
                if (a + width > a1) break;
                RMat m = RMat.Of(BookColours[(h >> 6) % BookColours.Length], 2);
                if (alongI) s.Box(m, a, a + width, face - 1.4, face + 0.3, z, z + height);
                else s.Box(m, face - 1.4, face + 0.3, a, a + width, z, z + height);
                a += width + (h % 5 == 0 ? 1.4 : 0.1);
            }
        }

        static Sprite MakeSchoolThing(RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            RayScene s = new RayScene();
            RMat white = RMat.Of(Ramp.White, 3), cream = RMat.Of(Ramp.Cream, 2), steel = RMat.Of(Ramp.Steel, 1), steelLight = RMat.Of(Ramp.Steel, 2), dark = RMat.Of(Ramp.Dark, 1),
                 wood = RMat.Of(Ramp.Wood, 1), woodLight = RMat.Of(Ramp.Wood, 2), woodDark = RMat.Of(Ramp.Wood, -1);
            switch (t.Kind)
            {
                case SchoolThing.Partition:
                    s.Box(RMat.Of(Ramp.Cream, 3), 0, w, 0, v, 0, h - 1.5);
                    s.Box(RMat.Of(Ramp.Green, 1), -0.2, w + 0.2, -0.2, v + 0.2, 0, 3);
                    s.Box(RMat.Of(Ramp.Stone, 2), -0.3, w + 0.3, -0.3, v + 0.3, h - 1.5, h);
                    break;
                case SchoolThing.Desk:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    foreach (double a in new[] { 1.5, w - 3.0 }) foreach (double b in new[] { 1.5, v - 3.0 }) s.Box(steel, a, a + 1.5, b, b + 1.5, 0, h - 1.5);
                    s.Box(woodLight, 0, w, 0, v, h - 1.6, h);
                    s.Box(woodDark, 1, w - 1, 1, v - 1, h - 5, h - 1.6);                                                       // the drawer box under the top
                    s.Box(RMat.Of(Ramp.Cream, 1), 3 + (t.Seed % 3) * 3, 3 + (t.Seed % 3) * 3 + 6, 3, 8, h, h + 0.7);          // an exercise book
                    if (t.Seed % 2 == 0) s.Box(RMat.Of(Ramp.Blue, 2), w - 11, w - 4, v - 7, v - 2, h, h + 1.2);
                    break;
                case SchoolThing.Chair:
                    {
                        int face = Math.Abs(t.Seed) & 3, colour = ((int)(t.I0 * 7 + t.J0 * 3)) & 3;
                        RMat seat = Smooth(SchoolSeat[colour], 1), back = Smooth(SchoolSeat[colour], 0);
                        s.Box(steel, 1.2, w - 1.2, 1.2, v - 1.2, 0, 4); s.Box(seat, 0, w, 0, v, 4, 6.5);
                        if (face == (int)Heading.South) s.Box(back, 0, w, 0, 1.6, 6.5, 14);
                        else if (face == (int)Heading.North) s.Box(back, 0, w, v - 1.6, v, 6.5, 14);
                        else if (face == (int)Heading.East) s.Box(back, 0, 1.6, 0, v, 6.5, 14);
                        else s.Box(back, w - 1.6, w, 0, v, 6.5, 14);
                        break;
                    }
                case SchoolThing.TeacherDesk:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(wood, 0, w, 0, v, 0, h - 1.8); s.Box(woodLight, -0.6, w + 0.6, -0.6, v + 0.6, h - 1.8, h);
                    s.Box(woodDark, 2, w * 0.4, v - 1.4, v + 0.1, 2, h - 3); s.Box(woodDark, w * 0.6, w - 2, v - 1.4, v + 0.1, 2, h - 3);
                    s.Box(RMat.Of(Ramp.Cream, 1), w * 0.15, w * 0.15 + 8, v * 0.2, v * 0.2 + 6, h, h + 1.2);                   // a pile of papers
                    s.Box(dark, w * 0.55, w * 0.55 + 7, v * 0.25, v * 0.25 + 1, h, h + 5); s.Box(RMat.Of(Ramp.Dark, 2), w * 0.55, w * 0.55 + 7, v * 0.25 - 4, v * 0.25, h, h + 0.8);       // a screen
                    s.Frustum(RMat.Of(Ramp.Sea, 2), 'z', w * 0.85, v * 0.5, h, 3, 3.4, 3.4, 10);                                // a small globe
                    break;
                case SchoolThing.Cupboard:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                        s.Box(wood, 0, w, 0, v, 0, h); s.Box(woodLight, -0.5, w + 0.5, -0.5, v + 0.5, h - 1.5, h);
                        bool alongI = w > v;
                        double len = alongI ? w : v;
                        int doors = Math.Max(1, (int)(len / 11));
                        for (int d = 0; d < doors; d++)
                        {
                            double a = 1 + d * (len - 2) / doors, b = 1 + (d + 1) * (len - 2) / doors - 0.8;
                            if (alongI) { s.Box(woodLight, a, b, v - 0.8, v + 0.2, 2, h - 3); s.Box(steelLight, b - 2, b - 1.2, v + 0.2, v + 0.8, h / 2 - 3, h / 2 + 3); }
                            else { s.Box(woodLight, w - 0.8, w + 0.2, a, b, 2, h - 3); s.Box(steelLight, w + 0.2, w + 0.8, b - 2, b - 1.2, h / 2 - 3, h / 2 + 3); }
                        }
                        break;
                    }
                case SchoolThing.Locker:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                        s.Box(RMat.Of(Ramp.Steel, -1), 0, w, 0, v, 0, h);
                        int doors = Math.Max(1, (int)(w / 11));
                        for (int d = 0; d < doors; d++)
                        {
                            double a = 0.6 + d * (w - 1.2) / doors, b = 0.6 + (d + 1) * (w - 1.2) / doors - 0.5;
                            Ramp c = (d + t.Seed) % 3 == 0 ? Ramp.Green : ((d + t.Seed) % 3 == 1 ? Ramp.Blue : Ramp.Sea);
                            s.Box(RMat.Of(c, 1), a, b, v - 0.7, v + 0.3, 1.5, h - 1.5);
                            for (int q = 0; q < 3; q++) s.Box(dark, a + 1.5, b - 1.5, v + 0.3, v + 0.6, h - 6 - q * 1.6, h - 5.4 - q * 1.6);           // the slits at the top
                            s.Box(steelLight, b - 2.2, b - 1.2, v + 0.3, v + 0.9, h * 0.45, h * 0.45 + 4);
                        }
                        break;
                    }
                case SchoolThing.Bench:
                    s.Box(steel, 1, w - 1, 1, v - 1, 0, 5); s.Box(woodLight, 0, w, 0, v, 5, 7);
                    for (double a = 2; a < w - 2; a += 4) s.Box(woodDark, a, a + 0.4, 0, v, 6.8, 7);
                    break;
                case SchoolThing.Table:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    foreach (double a in new[] { 1.5, w - 3.0 }) foreach (double b in new[] { 1.5, v - 3.0 }) s.Box(woodDark, a, a + 1.6, b, b + 1.6, 0, h - 1.6);
                    s.Box(woodLight, 0, w, 0, v, h - 1.6, h);
                    s.Box(RMat.Of(Ramp.Cream, 1), w * 0.2, w * 0.2 + 7, v * 0.3, v * 0.3 + 5, h, h + 0.8); s.Box(RMat.Of(Ramp.Red, 2), w * 0.6, w * 0.6 + 6, v * 0.35, v * 0.35 + 5, h, h + 1.2);
                    break;
                case SchoolThing.LabBench:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                        s.Box(RMat.Of(Ramp.Concrete, 2), 0, w, 0, v, 0, h - 2); s.Box(RMat.Of(Ramp.Sea, 1), -0.5, w + 0.5, -0.5, v + 0.5, h - 2, h);
                        for (int k = 0; k < 4; k++)                                                                                             // the burners
                        {
                            double a = (0.35 + k * 0.5 + (k >= 2 ? 0.05 : 0)) * 24;
                            s.Frustum(dark, 'z', a, v - 7.2, h, 3, 1.5, 1.2, 8); s.Box(steelLight, a - 0.3, a + 0.3, v - 7.5, v - 6.9, h + 3, h + 4);
                        }
                        s.Frustum(RMat.Glassy(0), 'z', w * 0.2, v * 0.3, h, 7, 1.6, 1.6, 8); s.Frustum(RMat.Of(Ramp.Orange, 2), 'z', w * 0.2 + 5, v * 0.3, h, 5, 1.4, 1.4, 8);
                        s.Box(steel, w - 11, w - 4, v * 0.3 - 3, v * 0.3 + 3, h, h + 7); s.Frustum(dark, 'z', w - 8, v * 0.3, h + 7, 3, 1.4, 1.4, 8);     // a microscope
                        s.Box(steel, w * 0.45, w * 0.45 + 1.2, 1.0, 2.2, h, h + 6); s.Box(steelLight, w * 0.45 - 1.5, w * 0.45 + 3, 1.0, 2.2, h + 5, h + 6);   // a tap
                        break;
                    }
                case SchoolThing.Stool:
                    s.Frustum(steel, 'z', w / 2, v / 2, 0, 5, 1.0, 1.0, 8); s.Frustum(Smooth(Ramp.Sea, 1), 'z', w / 2, v / 2, 5, 3, w / 2, w / 2, 14);
                    break;
                case SchoolThing.Shelf:
                    {
                        s.Box(wood, 0, w, 0, v, 0, h);
                        bool faceI = w < v;                                  // along j: the books look at +i; along i: at +j
                        double len = faceI ? v : w, face = faceI ? w : v;
                        for (int lv = 0; lv < 5; lv++)
                        {
                            double z = 3 + lv * (h - 4) / 5.0;
                            Books(s, 1.5, len - 1.5, z + 0.4, z + (h - 4) / 5.0 - 1, !faceI, face, t.Seed * 17 + lv);
                            if (faceI) s.Box(woodLight, w - 1.6, w + 0.3, 0, v, z - 0.5, z); else s.Box(woodLight, 0, w, v - 1.6, v + 0.3, z - 0.5, z);
                        }
                        break;
                    }
                case SchoolThing.Stack:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                        s.Box(wood, 0, w, 0, v, 0, h); s.Box(woodLight, -0.4, w + 0.4, -0.4, v + 0.4, h - 1.2, h);
                        for (int lv = 0; lv < 4; lv++)
                        {
                            double z = 3 + lv * (h - 6) / 4.0;
                            Books(s, 1.5, w - 1.5, z + 0.4, z + (h - 6) / 4.0 - 1, true, v, t.Seed * 29 + lv);
                            s.Box(woodLight, 0, w, v - 1.6, v + 0.3, z - 0.5, z);
                        }
                        break;
                    }
                case SchoolThing.Counter:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(wood, 0, w, 0, v, 0, h - 1.6); s.Box(woodLight, -0.6, w + 0.6, -0.6, v + 0.6, h - 1.6, h);
                    for (double a = 5; a < w - 5; a += 14) s.Box(woodDark, a, a + 9, v - 0.6, v + 0.1, 3, h - 5);
                    s.Box(RMat.Of(Ramp.Cream, 1), w * 0.2, w * 0.2 + 7, v * 0.2, v * 0.2 + 5, h, h + 0.8);
                    s.Box(dark, w * 0.6, w * 0.6 + 6, v * 0.25, v * 0.25 + 1, h, h + 4);
                    break;
                case SchoolThing.Couch:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(steel, 2, w - 2, 2, v - 2, 0, 5); s.Box(RMat.Of(Ramp.Green, 3), 0, w, 0, v, 5, 9); s.Box(RMat.Of(Ramp.White, 2), 1, w - 1, 0.6, 8, 9, 10.4);
                    s.Box(RMat.Of(Ramp.Blue, 2), 1.4, w - 1.4, v - 7, v - 1, 9, 10);
                    break;
                case SchoolThing.Plant:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Frustum(RMat.Of(Ramp.Terra, 1), 'z', w / 2, v / 2, 0, 8, 6, 5, 12);
                    for (int k = 0; k < 7; k++) { double a = k * 0.9; s.Sphere(RMat.Of(Ramp.Green, 2 + (k % 2)), w / 2 + Math.Cos(a) * 4.5, v / 2 + Math.Sin(a) * 4.5, 13 + (k % 3) * 4, 4.5); }
                    break;
                case SchoolThing.Fountain:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Box(RMat.Of(Ramp.Steel, 0), 1, w - 1, 1, v - 1, 0, h - 4); s.Box(steelLight, 0, w, 0, v, h - 4, h);
                    s.Box(RMat.Of(Ramp.Sea, 2), 2, w - 2, 2, v - 2, h - 0.6, h + 0.1);
                    s.Box(steel, w / 2 - 0.6, w / 2 + 0.6, 1.5, 3, h, h + 4); s.Box(steelLight, w / 2 - 1.2, w / 2 + 1.2, 1.5, 4.2, h + 3.4, h + 4.4);
                    break;
                case SchoolThing.Coffee:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(wood, 0, w, 0, v, 0, h - 1.6); s.Box(white, -0.6, w + 0.6, -0.6, v + 0.6, h - 1.6, h);
                    s.Box(RMat.Of(Ramp.Red, 1), 4, 14, 2, 10, h, h + 12); s.Box(dark, 5.5, 12.5, 9.8, 10.2, h + 4, h + 10); s.Frustum(RMat.Of(Ramp.White, 3), 'z', 28, v * 0.5, h, 4, 2.4, 2.0, 8);
                    s.Frustum(RMat.Of(Ramp.Cream, 3), 'z', 36, v * 0.5, h, 6, 4.4, 4.4, 10); s.Frustum(steel, 'z', 44, v * 0.5, h, 6, 2.2, 2.2, 8);                  // cups and a kettle
                    break;
                case SchoolThing.Trophy:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                        s.Box(wood, 0, w, 0, v, 0, h); s.Box(RMat.Of(Ramp.Slate, 1), 1, w - 1, 1, v - 1, 4, h - 2);
                        bool faceI = w < v;
                        for (int lv = 0; lv < 3; lv++)
                        {
                            double z = 6 + lv * (h - 10) / 3.0;
                            int n = (int)((faceI ? v : w) / 7);
                            for (int k = 0; k < n; k++)
                            {
                                double a = 4 + k * 7.0;
                                double cx = faceI ? w - 3 : a, cy = faceI ? a : v - 3;
                                s.Frustum(RMat.Of(Ramp.Yellow, 3), 'z', cx, cy, z, 4 + (k % 2) * 2, 1.0, 2.0, 8);
                                s.Box(RMat.Of(Ramp.Wood, 0), cx - 1.2, cx + 1.2, cy - 1.2, cy + 1.2, z - 0.8, z);
                            }
                            if (faceI) s.Box(RMat.Glassy(0), w - 0.5, w + 0.2, 0.5, v - 0.5, 4, h - 2); else s.Box(RMat.Glassy(0), 0.5, w - 0.5, v - 0.5, v + 0.2, 4, h - 2);
                        }
                        break;
                    }
                case SchoolThing.Bin:
                    s.Frustum(RMat.Of(Ramp.Steel, 0), 'z', w / 2, v / 2, 0, h, w / 2, w / 2 + 1, 12);
                    break;
                case SchoolThing.Scale:
                    s.Box(RMat.Of(Ramp.White, 2), 0, w, 0, v, 0, 3); s.Box(steelLight, w * 0.5 - 0.6, w * 0.5 + 0.6, v - 3, v - 1.4, 3, h);
                    for (double z = 6; z < h - 1; z += 3) s.Box(dark, w * 0.5 - 1, w * 0.5 + 1, v - 3.2, v - 3, z, z + 0.4);
                    break;
                case SchoolThing.DemoBench:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(RMat.Of(Ramp.Concrete, 2), 0, w, 0, v, 0, h - 2); s.Box(RMat.Of(Ramp.Sea, 1), -0.5, w + 0.5, -0.5, v + 0.5, h - 2, h);
                    for (int k = 0; k < 5; k++) s.Frustum(k % 2 == 0 ? RMat.Glassy(0) : RMat.Of(Ramp.Orange, 2), 'z', 6 + k * (w - 12) / 5.0, v * 0.5, h, 6, 1.6, 1.6, 8);
                    s.Frustum(RMat.Of(Ramp.Sea, 2), 'z', w - 10, v * 0.5, h, 4, 3, 3, 10);                                                                          // a flask
                    break;
                case SchoolThing.ReturnBox:
                    s.Box(RMat.Of(Ramp.Blue, 1), 0, w, 0, v, 0, h); s.Box(dark, 1.5, w - 1.5, v - 0.6, v + 0.2, h - 3, h - 1.5); s.Box(steelLight, -0.3, w + 0.3, -0.3, v + 0.3, h - 0.8, h);
                    break;
                default:
                    s.Box(RMat.Of(Ramp.Stone), 0, w, 0, v, 0, Math.Max(1, h));
                    break;
            }
            return s.Render(true);
        }
    }
}
