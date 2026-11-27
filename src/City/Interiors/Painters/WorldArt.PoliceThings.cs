// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    // The furniture of the police station: the mirrored wall, the table of the statement room, the chief's desk, the evidence shelves, the radio desk, the officers'
    // desks, the lockers, the duty counter, the benches, the bars of the cells and the dog. Every thing is a picture of solids; its far corner on the floor is the origin
    // (u along i, v along j, in pixels).
    static partial class WorldArt
    {
        // the same thing as one of another room (a chair of the library, a cabinet of the bank)
        static RoomThing Like(RoomThing t, int kind, int seed)
        {
            RoomThing like = new RoomThing(); like.Kind = kind; like.Seed = seed; like.I0 = t.I0; like.J0 = t.J0; like.I1 = t.I1; like.J1 = t.J1; like.Z0 = t.Z0; like.Z1 = t.Z1;
            return like;
        }

        static Sprite MakePoliceThing(RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            switch (t.Kind)
            {
                case PoliceThing.Seat: return MakeLibraryThing(Like(t, LibraryThing.Seat, 1));
                case PoliceThing.SeatBack: return MakeLibraryThing(Like(t, LibraryThing.SeatBack, 1));
                case PoliceThing.Cabinet: return MakeBankThing(Like(t, BankThing.SteelFiles, 3));
                case PoliceThing.Bookcase: return MakeLibraryThing(Like(t, LibraryThing.WallCase, 21));
                case PoliceThing.Printer: return MakeBankThing(Like(t, BankThing.Copier, 0));
                case PoliceThing.Water: return MakeBankThing(Like(t, BankThing.Water, 0));
                case PoliceThing.Plant: return MakeBankThing(Like(t, BankThing.Plant, t.Seed));
            }
            RayScene s = new RayScene();
            RMat wood = RMat.Of(Ramp.Wood), woodDark = RMat.Of(Ramp.Wood, -1), woodLight = RMat.Of(Ramp.Wood, 1), steel = RMat.Of(Ramp.Steel), shade = RMat.Of(Ramp.Steel, -1),
                 dark = RMat.Of(Ramp.Dark, 1), white = RMat.Of(Ramp.White), gold = RMat.Of(Ramp.Yellow), blue = RMat.Of(Ramp.Blue), blueDark = RMat.Of(Ramp.Blue, -1),
                 slate = RMat.Of(Ramp.Slate), stone = RMat.Of(Ramp.Stone), card = RMat.Of(Ramp.Sand), cardDark = RMat.Of(Ramp.Sand, -1), concrete = RMat.Of(Ramp.Concrete);
            switch (t.Kind)
            {
                case PoliceThing.MirrorWall:
                    {
                        s.Box(RMat.Of(Ramp.Slate, 1), 0, w, 0, v, 0, h - 1.2);
                        s.Box(blue, 0, w, v, v + 0.4, 0, 5);
                        s.Box(steel, 6, w - 14, v, v + 0.5, 8.4, 20.6);
                        s.Box(RMat.Of(Ramp.Glass, -1), 7.2, w - 15.2, v + 0.5, v + 0.8, 9.6, 19.4);
                        for (double u = 24; u < w - 20; u += 18) s.Box(steel, u, u + 1, v + 0.8, v + 1, 9.6, 19.4);
                        s.Box(slate, -0.4, w + 0.4, -0.4, v + 0.4, h - 1.2, h);
                        break;
                    }
                case PoliceThing.Table:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                        foreach (double u in new[] { 1.5, w - 3.5 }) foreach (double q in new[] { 1.5, v - 3.5 }) s.Box(shade, u, u + 2, q, q + 2, 0, 9.4);
                        s.Box(steel, -0.5, w + 0.5, -0.5, v + 0.5, 9.4, 11);
                        s.Box(dark, 6, 14, 6, 12, 11, 13.6); s.Box(RMat.Lamp(0xFF6A5A), 7, 8.4, 12, 12.4, 11.6, 12.8);                 // the recorder
                        s.Box(white, 18, 25, 8, 15, 11, 11.5); s.Box(Smooth(Ramp.Blue), 26.5, 27.5, 7, 14, 11, 11.8);
                        s.Frustum(RMat.Of(Ramp.Cream), 'z', w - 5, 5, 11, 3.4, 1.6, 1.8, 8);
                        break;
                    }
                case PoliceThing.ChiefDesk:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 2, w / 2 + 1, v / 2 + 2);
                        s.Box(woodDark, 0, w, 2, v - 1, 0, 10);
                        s.Box(wood, 4, w - 4, v - 1, v - 0.4, 2, 8); s.Box(gold, w / 2 - 7, w / 2 + 7, v - 0.4, v + 0.2, 5, 7.4);                  // the name plate
                        s.Box(woodLight, -1, w + 1, 0, v + 0.5, 10, 12.4);
                        s.Box(dark, 5, 16, 5, 6.6, 14, 21); s.Box(steel, 9.5, 11.5, 5.2, 6.4, 12.4, 14.4);
                        s.Box(white, 22, 29, 7, 14, 12.4, 13.2); s.Box(card, 31, 37, 4, 10, 12.4, 14);
                        s.Box(dark, w - 9, w - 3, 11, 15, 12.4, 14.4); s.Box(steel, w - 8, w - 4, 12, 14, 14.4, 15.2);
                        s.Frustum(gold, 'z', w - 6, 4, 12.4, 4, 0.8, 0.8, 8); s.Frustum(RMat.Of(Ramp.Green), 'z', w - 6, 4, 16, 2.6, 3.4, 1.6, 10);
                        break;
                    }
                case PoliceThing.Evidence:
                    {
                        s.Box(shade, 0, w, 0, 1.6, 0, h);
                        for (double u = 0; u <= w - 1.4; u += (w - 1.4) / 3) s.Box(steel, u, u + 1.4, 1.6, v, 0, h);
                        for (int k = 0; k < 4; k++)
                        {
                            double z = 1.6 + k * 7.4;
                            s.Box(steel, 0, w, 1.6, v, z - 1, z);
                            double u = 2.2;
                            for (int n = 0; u < w - 8; n++)
                            {
                                int roll = City.Hash(n, k, 361);
                                double wide = 6 + roll % 4, high = 3.4 + (roll >> 4) % 3;
                                if (roll % 7 == 0) { s.Box(Smooth(Ramp.Glass, 1), u, u + 5, 3, v - 1.6, z, z + 3.4); s.Box(Smooth(Ramp.Red), u + 1, u + 4, v - 1.6, v - 1.3, z + 2, z + 3); u += 7; continue; }
                                double end = Math.Min(w - 2, u + wide);
                                s.Box(roll % 2 == 0 ? card : cardDark, u, end, 2.4, v - 1, z, z + high);
                                s.Box(Smooth(Ramp.White), u + 1, Math.Min(end - 0.6, u + 4), v - 1, v - 0.7, z + 1, z + 2.4);
                                u = end + 1;
                            }
                        }
                        s.Box(steel, -0.5, w + 0.5, -0.4, v + 0.5, h, h + 1);
                        break;
                    }
                case PoliceThing.RadioDesk:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                        s.Box(slate, 0, w, 1, v - 4, 0, 9);
                        s.Box(shade, -0.6, w + 0.6, 0, v + 0.4, 9, 10.8);
                        for (int k = 0; k < 3; k++)
                        {
                            double u = 6 + k * 22;
                            s.Box(dark, u, u + 18, 1.5, 3.4, 13, 23);
                            s.Box(RMat.Lamp(k == 1 ? 0x58C890 : 0x4C90D8), u + 1.4, u + 16.6, 3.4, 3.8, 14.4, 21.6);
                            for (int line = 0; line < 3; line++) s.Box(Smooth(Ramp.White), u + 3, u + 8 + (line * 5 + k * 3) % 7, 3.8, 4, 15.6 + line * 2, 16.2 + line * 2);
                            s.Box(steel, u + 8, u + 10, 1.8, 3, 10.8, 13.4);
                        }
                        s.Box(dark, 74, 88, 3, 8, 10.8, 15); s.Box(RMat.Lamp(0xFFC040), 76, 79, 8, 8.4, 12, 13.6); s.Box(steel, 85.4, 86.2, 4, 4.8, 15, 25);          // the radio
                        foreach (double u in new[] { 10.0, 34.0 }) s.Box(dark, u, u + 12, 8, 11.5, 10.8, 11.6);
                        s.Box(dark, 55, 56.2, 8, 9.2, 10.8, 14.6); s.Sphere(Smooth(Ramp.Dark, 1), 55.6, 8.6, 15.4, 1.4);
                        break;
                    }
                case PoliceThing.Desk:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                        RMat body = t.Seed % 2 == 0 ? woodDark : slate, top = t.Seed % 2 == 0 ? woodLight : RMat.Of(Ramp.Slate, 1);
                        s.Box(body, 1, 3.4, 1.5, v - 1.5, 0, 9.4); s.Box(body, w - 11, w - 1, 1.5, v - 1.5, 0, 9.4);
                        for (int k = 0; k < 3; k++) s.Box(steel, w - 8, w - 4, v - 1.5, v - 1, 1.6 + k * 2.8, 2.4 + k * 2.8);
                        s.Box(body, 3.4, w - 11, v - 3.6, v - 2.4, 2, 9.4);
                        s.Box(top, -0.5, w + 0.5, 0, v + 0.4, 9.4, 11);
                        s.Box(dark, 7, 19, 8.4, 10, 12.6, 20); s.Box(steel, 12, 14, 8.6, 9.8, 11, 13); s.Box(blue, 11, 15, 10, 10.3, 15.4, 17.4);             // the back of the screen
                        s.Box(dark, 8, 18, 3, 6, 11, 11.7);
                        int seed = t.Seed;
                        s.Box(white, 24, 31, 4 + seed % 3, 11 + seed % 3, 11, 11.8); s.Box(Smooth(new[] { Ramp.Red, Ramp.Blue, Ramp.Yellow, Ramp.Green }[seed % 4]), w - 9, w - 3, 5, 10, 11, 13 + seed % 2);
                        s.Frustum(RMat.Of(seed % 2 == 0 ? Ramp.Cream : Ramp.Blue), 'z', 21.5, 12.5, 11, 3, 1.5, 1.7, 8);
                        if (seed == 2) { s.Box(card, 24, 30, 12, 17, 11, 13.4); }
                        break;
                    }
                case PoliceThing.Lockers:
                    {
                        s.Box(blueDark, 0, w - 1.4, 0, v, 0, h);
                        int count = 6;
                        double wide = v / count;
                        for (int k = 0; k < count; k++)
                        {
                            double q = k * wide;
                            if (k == 4)
                            {
                                // one left open: a vest hangs inside
                                s.Box(dark, w - 1.4, w - 1, q + 0.8, q + wide - 0.8, 1.5, h - 2);
                                s.Box(Smooth(Ramp.Yellow, 1), w - 1, w - 0.6, q + 2, q + wide - 2, 13, 22); s.Box(Smooth(Ramp.White), w - 0.6, w - 0.4, q + 2, q + wide - 2, 15.4, 16.6);
                                s.Box(blue, w - 1, w + 5, q + wide - 1.4, q + wide - 0.6, 1.5, h - 2);
                                continue;
                            }
                            s.Box(blue, w - 1.4, w, q + 0.6, q + wide - 0.6, 1.5, h - 1.5);
                            for (int n = 0; n < 3; n++) s.Box(blueDark, w, w + 0.3, q + 3, q + wide - 3, h - 6 - n * 1.8, h - 5.2 - n * 1.8);
                            s.Box(steel, w, w + 0.5, q + wide - 3, q + wide - 1.8, 13, 16.4);
                            s.Box(white, w, w + 0.4, q + 4, q + wide - 4, 20, 22);
                        }
                        s.Box(slate, -0.4, w + 0.4, -0.4, v + 0.4, h, h + 1.2);
                        break;
                    }
                case PoliceThing.Counter:
                    {
                        s.Shadow(w / 2, v / 2 + 3, w / 2 + 2, v / 2 + 2);
                        s.Box(blue, 0, w, 3, v - 1.5, 0, 10);
                        s.Box(white, 0, w, v - 1.5, v - 1, 6.8, 9.4);
                        for (double u = 4; u < w - 14; u += 26) s.Box(blueDark, u, u + 18, v - 1.5, v - 0.9, 1.5, 5.4);
                        s.Box(stone, -1, w + 1, 2, v + 1.4, 10, 12);
                        foreach (double wi in new[] { 4.5, 6.9 })
                        {
                            double u = (wi - t.I0) * 24;
                            s.Box(dark, u - 6, u + 6, 4, 5.6, 13.4, 19.4); s.Box(steel, u - 1, u + 1, 4.2, 5.4, 12, 13.8);
                            s.Box(white, u + 9, u + 15, 8, 14, 12, 12.8);
                        }
                        foreach (double u in new[] { 0.6, w / 3, w * 2 / 3, w - 0.6 }) s.Box(steel, u - 0.7, u + 0.7, v - 2.7, v - 1.3, 12, 25);
                        s.Box(steel, 0, w, v - 2.6, v - 1.4, 23, 24.4);
                        Sprite sp = s.Render(true);
                        string label = Loc.T("INQUIRIES");
                        FaceText(sp, label, w / 2 - PixelFont.Width(label) / 2.0, v - 0.9, 9, 0x182448, 1, false);
                        return sp;
                    }
                case PoliceThing.Bench:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    foreach (double u in new[] { 1.5, w / 2 - 0.8, w - 3 }) { s.Box(shade, u, u + 1.5, 1, 2.5, 0, 4.4); s.Box(shade, u, u + 1.5, v - 2.5, v - 1, 0, 4.4); }
                    for (double q = 0; q < v - 1; q += 3.4) s.Box(wood, 0, w, q, q + 2.8, 4.4, 6);
                    break;
                case PoliceThing.BenchBack:
                    foreach (double u in new[] { 1.5, w / 2 - 0.8, w - 3 }) s.Box(shade, u, u + 1.5, 0.6, v - 0.6, 0, 11);
                    s.Box(wood, 0, w, 0.4, v - 0.4, 7, 9.6); s.Box(wood, 0, w, 0.4, v - 0.4, 10.4, 13);
                    break;
                case PoliceThing.Bars:
                    {
                        bool alongU = t.Seed != 1;
                        double len = alongU ? w : v;
                        Action<RMat, double, double, double, double> bar = delegate(RMat m, double a0, double a1, double z0, double z1)
                        {
                            if (alongU) s.Box(m, a0, a1, 0.6, v - 0.6, z0, z1); else s.Box(m, 0.6, w - 0.6, a0, a1, z0, z1);
                        };
                        RMat iron = Smooth(Ramp.Steel, -1);
                        bar(shade, 0, len, 0, 1.4); bar(shade, 0, len, h - 1.4, h); bar(shade, 0, len, 13, 14.2);
                        for (double a = 0; a < len - 0.8; a += 6) bar(iron, a, a + 0.9, 1.4, h - 1.4);
                        if (t.Seed == 2) { bar(slate, 0, 1.8, 0, h); bar(slate, len - 1.8, len, 0, h); bar(dark, len - 6, len - 2, 10, 17); }          // the door with its lock
                        break;
                    }
                case PoliceThing.CellBench:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Box(concrete, 0, w, 0, v, 0, 5); s.Box(RMat.Of(Ramp.Slate, 1), 1, w - 1, 1, v - 1, 5, 6.4); s.Box(white, 2, 10, 2, v - 2, 6.4, 7.6);
                    break;
                case PoliceThing.Coffee:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 1, w / 2 + 1, v / 2);
                        s.Box(woodDark, 0, w, 0, v, 0, 10); s.Box(woodLight, -0.5, w + 0.5, -0.4, v + 0.4, 10, 11.4);
                        s.Box(dark, 2, w - 2, 2, 10, 11.4, 20); s.Box(RMat.Lamp(0xFF8060), w - 2, w - 1.6, 5, 7, 16, 17.4); s.Box(steel, 3, w - 3, 3, 9, 20, 20.8);
                        for (int k = 0; k < 3; k++) s.Frustum(RMat.Of(k == 1 ? Ramp.Blue : Ramp.White), 'z', w / 2, 13.5 + k * 3.4, 11.4, 2.8, 1.2, 1.4, 8);
                        break;
                    }
                case PoliceThing.Dog:
                    {
                        // a police dog asleep on its mat, its head on its paws towards the viewer
                        RMat coat = RMat.Of(Ramp.Wood), saddle = RMat.Of(Ramp.Dark, 1), tan = RMat.Of(Ramp.Sand);
                        s.Box(RMat.Of(Ramp.Blue, -1), 0, w, 0, v, 0, 1);
                        s.Box(RMat.Of(Ramp.Blue), 1.5, w - 1.5, 1.5, v - 1.5, 1, 1.4);
                        s.Sphere(coat, 9, 9, 4, 4.4); s.Sphere(coat, 14, 9.4, 4, 4.4); s.Sphere(saddle, 11.5, 8.4, 6, 3.6);
                        s.Sphere(tan, 18, 11.4, 4.4, 3.3);
                        s.Box(coat, 19, 24, 10, 14, 1.4, 4.4); s.Box(saddle, 24, 25.6, 11, 13, 1.8, 3.4);                      // the muzzle
                        s.Box(saddle, 17, 18.6, 8.6, 10, 6.6, 9.4); s.Box(saddle, 17, 18.6, 13, 14.4, 6.6, 9.4);               // the ears
                        s.Box(tan, 19, 23, 14, 16, 1.4, 2.6); s.Box(tan, 12, 17, 13, 15, 1.4, 2.8);                            // the paws
                        s.Box(Smooth(Ramp.Dark), 21.6, 22.4, 13.8, 14.2, 3.4, 4);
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
