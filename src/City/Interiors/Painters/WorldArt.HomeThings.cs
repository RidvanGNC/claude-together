// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    // The furniture of a flat and the things of an entrance: sofas, beds, tables, kitchen, bathroom, plants, the low walls between rooms, mailboxes, stair and lift.
    // Every thing is a picture of solids; its far corner on the floor is the origin (u along i, v along j, in pixels).
    static partial class WorldArt
    {
        static Sprite MakeHomeThing(Interior room, RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            RayScene s = new RayScene();
            Ramp fabric = HomeFabrics[Math.Abs(t.Seed) % HomeFabrics.Length];
            RMat wood = RMat.Of(Ramp.Wood), woodDark = RMat.Of(Ramp.Wood, -1), woodLight = RMat.Of(Ramp.Wood, 1), white = RMat.Of(Ramp.White), steel = RMat.Of(Ramp.Steel), dark = RMat.Of(Ramp.Dark, 1),
                 cloth = Smooth(fabric, 0), clothLight = Smooth(fabric, 1), clothDark = Smooth(fabric, -1), cream = RMat.Of(Ramp.Cream, 1), glassy = RMat.Glassy(0);
            switch (t.Kind)
            {
                case HomeThing.Partition:
                    {
                        Ramp[] wall = { Ramp.Cream, Ramp.Sand, Ramp.Stone, Ramp.Cream };
                        s.Box(RMat.Of(wall[t.Seed % wall.Length]), 0, w, 0, v, 0, h - 1.5);
                        s.Box(woodDark, -0.3, w + 0.3, -0.3, v + 0.3, h - 1.5, h);
                        break;
                    }
                case HomeThing.Sofa:                                     // its back is towards the viewer: it faces the television on the far wall
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2 + 1, v / 2);
                        s.Box(woodDark, 1, w - 1, 1, v - 1, 0, 3);
                        s.Box(cloth, 0, w, 0, v - 6.5, 3, 9);
                        s.Box(clothDark, 0, w, v - 6.5, v, 3, h);
                        s.Box(clothLight, 0, 4.4, 0, v - 6.5, 9, 13);
                        s.Box(clothLight, w - 4.4, w, 0, v - 6.5, 9, 13);
                        double half = (w - 8.8) / 2;
                        s.Box(clothLight, 4.4, 4.4 + half - 0.4, 0.8, v - 7, 9, 10.6);
                        s.Box(clothLight, 4.4 + half + 0.4, w - 4.4, 0.8, v - 7, 9, 10.6);
                        s.Box(Smooth(Ramp.Yellow, 1), 6, 12, v - 9, v - 6.5, 9, 15);
                        break;
                    }
                case HomeThing.Armchair:
                    s.Box(cloth, 0, w, 0, v, 0, 9);
                    s.Box(clothLight, 2, w - 2, 1.5, v - 1.5, 9, 11);
                    s.Box(clothDark, 0, 3, 0, v, 9, 12); s.Box(clothDark, w - 3, w, 0, v, 9, 12);
                    break;
                case HomeThing.ArmBack: s.Box(clothDark, 0, w, 0, v, 0, h); break;
                case HomeThing.Tv:
                    {
                        s.Box(wood, 0, w, 0, v, 0, 9); s.Box(woodDark, 1, w - 1, v - 1, v, 1.5, 7.5);
                        s.Box(dark, w / 2 - 1.2, w / 2 + 1.2, v / 2 - 2, v / 2 + 2, 9, 10.5);
                        s.Box(dark, 2, w - 2, v / 2 - 1.5, v / 2 + 0.5, 10, h - 1);
                        s.Box(RMat.Lamp(0x35508A), 3, w - 3, v / 2 + 0.5, v / 2 + 1.1, 11, h - 2);
                        break;
                    }
                case HomeThing.CoffeeTable:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(wood, 0, w, 0, v, 4, 6);
                    foreach (double a in new[] { 1.0, w - 2.0 }) foreach (double b in new[] { 1.0, v - 2.0 }) s.Box(woodDark, a, a + 1.2, b, b + 1.2, 0, 4);
                    s.Box(Smooth(Ramp.Red, 1), w * 0.3, w * 0.3 + 5, v * 0.3, v * 0.3 + 4, 6, 7);
                    break;
                case HomeThing.Dining:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(woodLight, 0, w, 0, v, 9, 11);
                    foreach (double a in new[] { 1.0, w - 2.2 }) foreach (double b in new[] { 1.0, v - 2.2 }) s.Box(woodDark, a, a + 1.2, b, b + 1.2, 0, 9);
                    s.Box(Smooth(Ramp.White, 0), w / 2 - 3, w / 2 + 3, v / 2 - 2, v / 2 + 2, 11, 11.8);
                    s.Box(Smooth(Ramp.Orange, 1), w / 2 - 1, w / 2 + 1, v / 2 - 1, v / 2 + 1, 11.8, 14);
                    break;
                case HomeThing.Chair: s.Box(wood, 0, w, 0, v, 5, 7); foreach (double a in new[] { 0.4, w - 1.2 }) foreach (double b in new[] { 0.4, v - 1.2 }) s.Box(woodDark, a, a + 0.8, b, b + 0.8, 0, 5); break;
                case HomeThing.ChairBack: s.Box(wood, 0, w, 0, v, 7, h); break;
                case HomeThing.Bed:
                    {
                        bool small = w < 28;
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2 + 1, v / 2);
                        s.Box(woodDark, 0, w, 0, v, 0, 5);
                        s.Box(cream, 1, w - 1, 1, v - 1, 5, 9);
                        s.Box(woodDark, -0.5, w + 0.5, -0.5, 2, 0, 16);
                        if (small) s.Box(white, 3, w - 3, 3, 9, 9, 11);
                        else { s.Box(white, 3, w / 2 - 1, 3, 10, 9, 11.4); s.Box(white, w / 2 + 1, w - 3, 3, 10, 9, 11.4); }
                        s.Box(cloth, 0.6, w - 0.6, v * 0.38, v - 0.6, 9, 10.6);
                        s.Box(clothLight, 0.6, w - 0.6, v * 0.38, v * 0.38 + 3, 10.6, 11.4);
                        break;
                    }
                case HomeThing.Crib:
                    s.Box(woodLight, 0, w, 0, v, 2, 4);
                    for (double a = 0; a < w; a += 3.5) { s.Box(wood, a, a + 0.8, 0, 0.8, 2, 12); s.Box(wood, a, a + 0.8, v - 0.8, v, 2, 12); }
                    for (double b = 0; b < v; b += 3.5) { s.Box(wood, 0, 0.8, b, b + 0.8, 2, 12); s.Box(wood, w - 0.8, w, b, b + 0.8, 2, 12); }
                    s.Box(Smooth(Ramp.Yellow, 2), 1, w - 1, 1, v - 1, 4, 5.5);
                    break;
                case HomeThing.Wardrobe:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(wood, 0, w, 0, v, 0, h);
                    s.Box(woodDark, w - 0.5, w, 1, v - 1, 3, h - 3);
                    s.Box(woodDark, 1, w - 1, v - 0.5, v, 3, h - 3);
                    s.Box(RMat.Of(Ramp.Yellow, 2), w - 0.7, w + 0.2, v / 2 - 0.8, v / 2 + 0.8, h / 2 - 1, h / 2 + 4);
                    s.Box(woodDark, -0.4, w + 0.4, -0.4, v + 0.4, h, h + 1);
                    break;
                case HomeThing.Nightstand:
                    s.Box(wood, 0, w, 0, v, 0, h); s.Box(woodDark, 1, w - 1, v - 0.5, v, 2, h - 2);
                    s.Frustum(white, 'z', w / 2, v / 2, h, 6, 3.2, 1.8, 6);
                    break;
                case HomeThing.Counter: s.Box(white, 0, w, 0, v, 0, h); s.Box(RMat.Of(Ramp.Stone, 1), -0.4, w + 0.4, -0.4, v + 0.4, h - 1.6, h); break;
                case HomeThing.Stove:
                    s.Box(white, 0, w, 0, v, 0, h); s.Box(dark, 1, w - 1, v - 6, v - 0.8, h - 0.4, h + 0.4);
                    foreach (double a in new[] { w * 0.3, w * 0.7 }) foreach (double b in new[] { v * 0.3, v * 0.65 }) s.Frustum(RMat.Of(Ramp.Dark, 2), 'z', a, b, h + 0.3, 0.8, 2.6, 2.6, 8);
                    s.Box(dark, 2, w - 2, v - 0.5, v, 3, 9);
                    s.Box(steel, w * 0.2, w * 0.8, v - 0.5, v, 10, 11);
                    break;
                case HomeThing.Sink:
                    s.Box(white, 0, w, 0, v, 0, h); s.Box(RMat.Of(Ramp.Stone, 1), -0.4, w + 0.4, -0.4, v + 0.4, h - 1.6, h);
                    s.Box(steel, w * 0.2, w * 0.8, v * 0.2, v * 0.8, h - 0.2, h + 0.2);
                    s.Box(steel, w / 2 - 0.5, w / 2 + 0.5, 1, 2, h, h + 5); s.Box(steel, w / 2 - 0.5, w / 2 + 0.5, 1, 4.5, h + 4, h + 5);
                    s.Box(RMat.Of(Ramp.Wood, 1), 1, w - 1, v - 0.5, v, 2, h - 3);
                    break;
                case HomeThing.Fridge:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(white, 0, w, 0, v, 0, h); s.Box(RMat.Of(Ramp.Steel, 1), 0.5, w - 0.5, v - 0.5, v, h * 0.62, h * 0.63);
                    s.Box(steel, 2, 3.2, v, v + 1, h * 0.65, h - 4); s.Box(steel, 2, 3.2, v, v + 1, 4, h * 0.58);
                    break;
                case HomeThing.Bath:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(white, 0, w, 0, v, 0, h);
                    s.Box(RMat.Of(Ramp.Glass, 2), 2, w - 2, 2, v - 2, h - 0.3, h + 0.1);
                    s.Box(steel, w - 4, w - 3, 3, 4, h, h + 5); s.Box(steel, w - 4, w - 1, 3, 4, h + 4, h + 5);
                    break;
                case HomeThing.Toilet:
                    s.Box(white, 0, w, 0, 5, 0, 15); s.Box(RMat.Of(Ramp.White, -1), 1, w - 1, 5, v - 1, 0, 8); s.Box(white, 0.6, w - 0.6, 5, v - 0.6, 8, 9.4);
                    s.Box(steel, w / 2 - 1, w / 2 + 1, 5.4, 6.4, 15, 16);
                    break;
                case HomeThing.Basin:
                    s.Box(white, 0, w, 0, v, 0, h - 5); s.Box(white, -0.5, w + 0.5, -0.5, v + 0.5, h - 5, h);
                    s.Box(RMat.Of(Ramp.Glass, 2), 1.4, w - 1.4, 1.4, v - 1.4, h - 0.2, h + 0.1);
                    s.Box(steel, w / 2 - 0.5, w / 2 + 0.5, 1, 2.2, h, h + 4);
                    s.Box(RMat.Of(Ramp.Glass, 3), 1, w - 1, -0.2, 0.1, h + 5, h + 20);
                    break;
                case HomeThing.Washer:
                    s.Box(white, 0, w, 0, v, 0, h); s.Box(RMat.Of(Ramp.Steel, 1), w / 2 - 4, w / 2 + 4, v - 0.5, v, 3, 11); s.Box(RMat.Lamp(0x7FB0E0), w / 2 - 3, w / 2 + 3, v - 0.2, v, 4, 10);
                    break;
                case HomeThing.Plant:
                    s.Box(RMat.Of(Ramp.Terra, 1), w / 2 - 4, w / 2 + 4, v / 2 - 4, v / 2 + 4, 0, 7);
                    s.Sphere(RMat.Of(Ramp.Leaf, 1), w / 2, v / 2, 13, 6.5); s.Sphere(RMat.Of(Ramp.Pine, 1), w / 2 - 2, v / 2 + 2, 19, 5); s.Sphere(RMat.Of(Ramp.Leaf, 2), w / 2 + 2, v / 2 - 1, 22, 4);
                    break;
                case HomeThing.Shelf:
                    s.Box(wood, 0, w, 0, v, 0, h);
                    for (int k = 0; k < 3; k++)
                    {
                        double z = 2 + k * (h - 4) / 3.0;
                        if (w >= v) s.Box(woodLight, 0.6, w - 0.6, 0.6, v - 0.4, z, z + 1);
                        BookRowSimple(s, w >= v, w, v, z + 1, (h - 4) / 3.0 - 2, t.Seed * 5 + k);
                    }
                    break;
                case HomeThing.Desk:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(woodLight, 0, w, 0, v, 9, 11);
                    foreach (double a in new[] { 0.6, w - 1.8 }) s.Box(woodDark, a, a + 1.2, 0.6, v - 0.6, 0, 9);
                    s.Box(dark, w / 2 - 4, w / 2 + 4, 2, 2.8, 11, 19); s.Box(RMat.Lamp(0x486AA8), w / 2 - 3.4, w / 2 + 3.4, 2.8, 3.3, 12, 18);
                    s.Box(Smooth(Ramp.Slate, 1), w / 2 - 3, w / 2 + 3, v - 7, v - 3, 11, 11.8);
                    break;
                case HomeThing.Lamp:
                    s.Box(steel, 0, 1.2, 0, 1.2, 0, h - 5); s.Frustum(RMat.Of(Ramp.Cream, 2), 'z', 0.6, 0.6, h - 6, 6, 3.4, 2, 8);
                    break;
                case HomeThing.Mailboxes:
                    {
                        s.Box(RMat.Of(Ramp.Steel, -1), 0, w, 0, v, 0, h);
                        for (double b = 1.2; b < v - 1.8; b += 4.6)
                            for (int k = 0; k < 4; k++)
                            {
                                double z = 3 + k * 4.6;
                                s.Box(steel, w - 0.3, w + 0.3, b, b + 3.9, z, z + 3.9);
                                s.Box(dark, w - 0.2, w + 0.5, b + 0.7, b + 3.2, z + 2.2, z + 2.8);
                                s.Box(RMat.Of(Ramp.Yellow, 2), w - 0.2, w + 0.5, b + 1.4, b + 2.5, z + 0.5, z + 1.2);
                            }
                        break;
                    }
                case HomeThing.Stairs:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                        int steps = 12;
                        double along = w - 4.4, deep = v;                 // the steps rise towards the far corner (low i) along i
                        s.Box(RMat.Of(Ramp.Concrete, -1), 0, w, 0, v, 0, 2);
                        for (int k = 0; k < steps; k++)
                        {
                            double a0 = w - 1 - (k + 1) * (w - 2) / steps, a1 = w - 1 - k * (w - 2) / steps;
                            s.Box(RMat.Of(Ramp.Stone, k % 2), a0, a1, 0.5, v - 3, 0, 2 + (k + 1) * (h - 2) / steps);
                        }
                        s.Box(RMat.Of(Ramp.Steel), 0, w, v - 2.4, v - 1.6, 2, 12);
                        s.Box(RMat.Of(Ramp.Wood, -1), 0, w, v - 2.6, v - 1.4, 11, 12.6);
                        break;
                    }
                case HomeThing.Lift:
                    s.Box(RMat.Of(Ramp.Steel, -1), 0, w, 0, v, 0, h);
                    s.Box(RMat.Of(Ramp.Steel, 1), 1.4, w - 1.4, v - 0.4, v, 1, h - 4);
                    s.Box(dark, w / 2 - 0.3, w / 2 + 0.3, v - 0.5, v + 0.1, 1, h - 4);
                    s.Box(RMat.Of(Ramp.Steel), -0.4, w + 0.4, -0.4, v + 0.4, h - 4, h - 2);
                    s.Box(RMat.Lamp(0xFFD070), w / 2 - 2, w / 2 + 2, v - 0.4, v + 0.2, h - 3.2, h - 2.4);
                    s.Box(dark, w - 3, w - 1.4, v - 0.4, v + 0.4, 14, 22); s.Box(RMat.Lamp(0xE86040), w - 2.6, w - 1.8, v - 0.5, v + 0.5, 16, 17);
                    break;
                case HomeThing.Reception:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(woodDark, 0, w, 0, v, 0, h); s.Box(wood, -0.6, w + 0.6, -0.6, v + 0.6, h, h + 2);
                    s.Box(dark, w - 9, w - 3, 1.2, 2.2, h + 2, h + 8); s.Box(RMat.Lamp(0x486AA8), w - 8.6, w - 3.4, 2.2, 2.7, h + 3, h + 7.4);
                    s.Box(Smooth(Ramp.Green, 1), 3, 7, v - 4, v - 1, h + 2, h + 3.4);
                    break;
                case HomeThing.Bench:
                    s.Box(wood, 0, w, 0, v, 5, 7); foreach (double a in new[] { 1.0, w - 2.2 }) s.Box(woodDark, a, a + 1.2, 1, v - 1, 0, 5);
                    s.Box(wood, 0, w, v - 2.4, v, 7, 15);
                    break;
                default:
                    s.Box(RMat.Of(Ramp.Stone), 0, w, 0, v, 0, Math.Max(1, h));
                    break;
            }
            return s.Render(true);
        }

        // a few rows of book spines
        static void BookRowSimple(RayScene s, bool alongI, double w, double v, double z, double high, int salt)
        {
            double len = alongI ? w : v;
            double a = 1.0;
            for (int n = 0; a < len - 1.6; n++)
            {
                int hh = City.Hash(n, salt, 331);
                double wide = 1.0 + hh % 3 * 0.4, tall = high - 0.5 - (hh >> 4) % 3 * 0.8;
                RMat m = Smooth(BookCovers[(hh >> 8) % BookCovers.Length], (hh >> 3) % 2);
                if (alongI) s.Box(m, a, Math.Min(len - 1, a + wide), 1.0, v - 0.6, z, z + tall); else s.Box(m, 1.0, w - 0.6, a, Math.Min(len - 1, a + wide), z, z + tall);
                a += wide + 0.1;
            }
        }
    }
}
