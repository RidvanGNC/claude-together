// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The furniture and the works of the museum, built from solids with the sprite renderer. Everything on show is made up: the animal, the finds, the sculptures, the paintings.
    static partial class WorldArt
    {
        static Sprite MakeMuseumThing(RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            RayScene s = new RayScene();
            RMat wood = RMat.Of(Ramp.Wood, 0), woodDark = RMat.Of(Ramp.Wood, -1), woodLight = RMat.Of(Ramp.Wood, 1), stone = RMat.Of(Ramp.Stone, 2), white = RMat.Of(Ramp.White, 3),
                 steel = RMat.Of(Ramp.Steel, 1), dark = RMat.Of(Ramp.Dark, 1), brass = RMat.Of(Ramp.Yellow, 1), glass = RMat.Glassy(0);
            switch (t.Kind)
            {
                case MuseumThing.Skeleton: Skeleton(s, w, v); break;
                case MuseumThing.Rope:
                    {
                        bool alongU = w > v;
                        double len = alongU ? w : v;
                        foreach (double a in new[] { 2.0, len - 2.0 })
                        {
                            double pu = alongU ? a : w / 2, pv = alongU ? v / 2 : a;
                            s.Frustum(brass, 'z', pu, pv, 0, 8, 1.7, 1.2, 8); s.Sphere(brass, pu, pv, 8.6, 1.8);
                            s.Frustum(dark, 'z', pu, pv, 0, 1.2, 3.0, 3.0, 8);
                        }
                        RMat rope = RMat.Of(Ramp.Red, 1);
                        for (int k = 0; k < 12; k++)
                        {
                            double a0 = 2 + (len - 4) * k / 12.0, a1 = 2 + (len - 4) * (k + 1) / 12.0, z = 7.2 - 1.6 * Math.Sin(Math.PI * (k + 0.5) / 12);
                            if (alongU) s.Box(rope, a0, a1, v / 2 - 0.6, v / 2 + 0.6, z - 0.6, z + 0.6); else s.Box(rope, w / 2 - 0.6, w / 2 + 0.6, a0, a1, z - 0.6, z + 0.6);
                        }
                        break;
                    }
                case MuseumThing.Case: Vitrine(s, w, v, t.Seed); break;
                case MuseumThing.Plinth: Plinth(s, w, v, t.Seed); break;
                case MuseumThing.Panel:
                    {
                        s.Box(woodDark, -6, w + 6, 8, v - 8, 0, 2.2);
                        s.Box(RMat.Of(Ramp.Dark, 0), 0, w, 0, v, 2, h);
                        foreach (int face in new[] { 0, 1 })
                        {
                            Ramp[] pal = museumPalettes[(t.Seed + face * 3) & 3];
                            double u0 = face == 0 ? -0.9 : w, u1 = face == 0 ? 0 : w + 0.9;
                            s.Box(RMat.Of(pal[3], 3), u0, u1, 3, v - 3, 4, h - 2);
                            int sort = (t.Seed * 2 + face) % 4;
                            if (sort == 0) { s.Box(RMat.Of(pal[0], 2), u0, u1, 3, v - 3, h * 0.55, h - 2); s.Box(RMat.Of(pal[1], 2), u0, u1, 3, v - 3, 4, h * 0.3); s.Sphere(RMat.Of(Ramp.Yellow, 3), (face == 0 ? -0.2 : w + 0.2), v * 0.7, h * 0.78, 5); }
                            else if (sort == 1) { s.Box(RMat.Of(pal[0], 2), u0, u1, v * 0.1, v * 0.45, 6, h * 0.62); s.Box(RMat.Of(pal[1], 2), u0, u1, v * 0.5, v * 0.9, h * 0.4, h - 4); s.Box(RMat.Of(pal[2], 2), u0, u1, v * 0.2, v * 0.6, h * 0.66, h - 4); }
                            else if (sort == 2) { for (int k = 0; k < 3; k++) s.Sphere(RMat.Of(pal[k], 2), face == 0 ? -0.1 : w + 0.1, v / 2, h / 2, 14 - k * 4.5); }
                            else { for (int k = 0; k < 6; k++) s.Box(RMat.Of(pal[k % 3], k % 2 == 0 ? 2 : 3), u0, u1, 3 + (v - 6) * k / 6.0, 3 + (v - 6) * (k + 1) / 6.0 - 0.6, 4, h - 2); }
                        }
                        break;
                    }
                case MuseumThing.Bench:
                    s.Box(RMat.Of(Ramp.Dark, 0), 1, w - 1, 1, v - 1, 4, 8); s.Box(RMat.Of(Ramp.Dark, 2), 2, w - 2, 2, v - 2, 8, 9);
                    foreach (double a in new[] { 4.0, w - 6 }) s.Box(steel, a, a + 2, 1, v - 1, 0, 4);
                    break;
                case MuseumThing.Desk:
                    {
                        s.Shadow(w / 2, v / 2, w / 2 + 3, v / 2 + 3);
                        s.Box(woodDark, 0, w, 0, v, 0, 14); s.Box(white, -1, w + 1, -1, v + 1, 14, 17);
                        for (int k = 0; k < 7; k++) s.Box(woodLight, 4 + k * (w - 8) / 7.0, 4 + k * (w - 8) / 7.0 + (w - 8) / 7.0 - 3, v - 0.6, v + 0.2, 3, 11);
                        foreach (double a in new[] { 14.2 - 12.5, 17.8 - 12.5 })
                        {
                            double u = a * 24;
                            s.Box(dark, u - 5, u + 5, 7, 15, 17, 24); s.Box(RMat.Lamp(0x9ED8FF), u - 4.2, u + 4.2, 14.8, 15.6, 18.5, 23);       // a screen facing the clerk
                            s.Box(RMat.Of(Ramp.Cream, 2), u + 8, u + 15, 8, 14, 17, 19);                                                             // the ticket printer
                        }
                        s.Box(RMat.Of(Ramp.Blue, 1), w / 2 - 6, w / 2 + 6, v - 5, v - 2, 17, 28); s.Box(white, w / 2 - 4.6, w / 2 + 4.6, v - 4.6, v - 2.4, 20, 26);   // a small standing sign
                        break;
                    }
                case MuseumThing.Cloak:
                    s.Box(woodDark, 0, w, 0, v, 0, 13); s.Box(white, -1, w + 1, -1, v + 1, 13, 16);
                    s.Frustum(brass, 'z', 10, v / 2, 16, 2, 2.4, 2.0, 8); s.Sphere(brass, 10, v / 2, 18.6, 1.8);                                     // a bell
                    for (int k = 0; k < 4; k++) s.Box(RMat.Of(Ramp.Cream, 2), w * 0.45 + k * 8, w * 0.45 + k * 8 + 5, v / 2 - 2.5, v / 2 + 2.5, 16, 17);   // numbered tags
                    break;
                case MuseumThing.Rack:
                    {
                        s.Box(steel, 0, 2, v / 2 - 1, v / 2 + 1, 0, h); s.Box(steel, w - 2, w, v / 2 - 1, v / 2 + 1, 0, h);
                        s.Box(steel, 0, w, v / 2 - 1, v / 2 + 1, h - 3, h - 1.2);
                        Ramp[] coats = { Ramp.Red, Ramp.Blue, Ramp.Dark, Ramp.Orange, Ramp.Green, Ramp.Slate, Ramp.Sand, Ramp.Blue };
                        for (int k = 0; k < 10; k++)
                        {
                            double u = 5 + k * (w - 10) / 10.0;
                            s.Box(RMat.Of(coats[(k * 3) % coats.Length], 1), u, u + 4.4, v / 2 - 2.2, v / 2 + 2.2, 11, h - 3.4);
                            s.Box(steel, u + 1.8, u + 2.6, v / 2 - 0.4, v / 2 + 0.4, h - 3.6, h - 1.2);
                        }
                        break;
                    }
                case MuseumThing.ShopShelf:
                    {
                        s.Box(woodDark, 0, w, 0, v, 0, h);
                        s.Box(woodLight, 0, w, 0, v, h - 1.5, h);
                        Ramp[] goods = { Ramp.Red, Ramp.Blue, Ramp.Yellow, Ramp.Green, Ramp.Orange, Ramp.Cream, Ramp.White };
                        for (int level = 0; level < 3; level++)
                        {
                            double z = 4 + level * 11.5;
                            s.Box(wood, w - 1.2, w + 0.4, 1, v - 1, z, z + 0.8);
                            for (int k = 0; k < 10; k++)
                            {
                                double a = 3 + k * (v - 6) / 10.0;
                                int pick = City.Hash(level, k, 333);
                                Ramp c = goods[pick % goods.Length];
                                if (pick % 3 == 0) s.Frustum(RMat.Of(c, 1), 'z', w - 0.6, a + 4, z + 0.8, 7, 2.4, 2.0, 8);                     // a mug or a jar
                                else s.Box(RMat.Of(c, 2), w - 1.6, w + 0.2, a, a + 5.4, z + 0.8, z + 6 + pick % 4);                              // a book
                            }
                        }
                        break;
                    }
                case MuseumThing.ShopTable:
                    {
                        s.Box(woodDark, 2, w - 2, 2, v - 2, 0, 11); s.Box(RMat.Of(t.Seed == 0 ? Ramp.Blue : Ramp.Red, 1), 0, w, 0, v, 11, 12.4);
                        Ramp[] goods = { Ramp.Cream, Ramp.Orange, Ramp.Green, Ramp.Yellow, Ramp.White };
                        for (int k = 0; k < 6; k++)
                        {
                            double a = 5 + (k % 3) * (w - 12) / 3.0, b = 4 + (k / 3) * (v - 12);
                            if (k % 2 == 0) { s.Box(RMat.Of(goods[(k + t.Seed) % goods.Length], 2), a, a + 7, b, b + 6, 12.4, 14.4 + k % 3); }
                            else s.Sphere(RMat.Of(goods[(k + t.Seed) % goods.Length], 1), a + 3, b + 3, 16.4, 3.2);
                        }
                        break;
                    }
                case MuseumThing.ShopCounter:
                    s.Shadow(w / 2, v / 2, w / 2 + 2, v / 2 + 2);
                    s.Box(woodDark, 0, w, 0, v, 0, 13); s.Box(white, -1, w + 1, -1, v + 1, 13, 16);
                    s.Box(dark, w * 0.2, w * 0.2 + 11, 4, 14, 16, 22); s.Box(RMat.Lamp(0x9ED8FF), w * 0.2 + 1.5, w * 0.2 + 9.5, 13.6, 14.4, 17.4, 21);
                    for (int k = 0; k < 3; k++) s.Box(RMat.Of(new[] { Ramp.Orange, Ramp.Green, Ramp.Blue }[k], 2), w * 0.62 + k * 8, w * 0.62 + k * 8 + 6, 4, 10, 16, 27 - k * 2);   // gift bags
                    break;
                case MuseumThing.CafeCounter:
                    {
                        s.Shadow(w / 2, v / 2, w / 2 + 3, v / 2 + 2);
                        s.Box(woodDark, 0, w, 0, v, 0, 13); s.Box(RMat.Of(Ramp.Cream, 3), -1, w + 1, -1, v + 1, 13, 16);
                        s.Box(dark, 12, 36, 2, 13, 16, 30); s.Box(steel, 13, 35, 2.5, 5, 28, 30.5);                                          // the coffee machine
                        s.Box(RMat.Of(Ramp.Red, 1), 15, 18, 10, 12.4, 22, 26); s.Box(RMat.Of(Ramp.Green, 1), 30, 33, 10, 12.4, 22, 26);
                        s.Box(glass, 60, 108, 3, v - 3, 16, 26); s.Box(steel, 59, 109, 2, v - 2, 25.5, 26.6);                                  // a glass case of cakes
                        for (int k = 0; k < 6; k++) s.Box(RMat.Of(new[] { Ramp.Orange, Ramp.Cream, Ramp.Red }[k % 3], 2), 63 + k * 7.5, 68 + k * 7.5, 5, 10, 16, 19.5);
                        for (int k = 0; k < 3; k++) s.Frustum(white, 'z', 120 + k * 6, v / 2, 16, 3.2, 1.5, 1.8, 8);                           // cups
                        break;
                    }
                case MuseumThing.CafeTable:
                    s.Frustum(RMat.Of(Ramp.Dark, 1), 'z', w / 2, v / 2, 0, 9, 1.4, 1.2, 8); s.Frustum(RMat.Of(Ramp.Dark, 1), 'z', w / 2, v / 2, 0, 1.2, 5, 5, 10);
                    s.Frustum(RMat.Of(t.Seed == 0 ? Ramp.Red : Ramp.Blue, 2), 'z', w / 2, v / 2, 9, 2, 10.5, 10.5, 16);
                    s.Frustum(white, 'z', w / 2 + 2, v / 2 - 1, 11, 2.6, 1.5, 1.8, 8);
                    break;
                case MuseumThing.Stool:
                    s.Frustum(RMat.Of(Ramp.Dark, 1), 'z', w / 2, v / 2, 0, 5, 0.9, 0.9, 6); s.Frustum(RMat.Of(t.Seed == 0 ? Ramp.Red : Ramp.Blue, 1), 'z', w / 2, v / 2, 5, 2.2, 4.4, 4.4, 10);
                    break;
                case MuseumThing.Machine: Machine(s, w, v); break;
                case MuseumThing.Plant:
                    s.Frustum(RMat.Of(Ramp.Terra, 0), 'z', w / 2, v / 2, 0, 8, 4.4, 5.6, 10);
                    for (int k = 0; k < 7; k++) s.Sphere(RMat.Of(t.Seed % 2 == 0 ? Ramp.Leaf : Ramp.Pine, k % 3), w / 2 + Math.Cos(k * 0.9) * 3.4, v / 2 + Math.Sin(k * 0.9) * 3.4, 12 + k * 2.4, 4.2 - k * 0.2);
                    break;
                default: s.Box(stone, 0, w, 0, v, 0, h); break;
            }
            return s.Render(true);
        }

        // the skeleton of an animal nobody has seen: a long neck and tail, a deep chest, four legs
        static void Skeleton(RayScene s, double w, double v)
        {
            RMat bone = RMat.Of(Ramp.Cream, 3), shade = RMat.Of(Ramp.Cream, 2), rod = RMat.Of(Ramp.Steel, 0);
            double mv = v / 2;
            s.Shadow(w / 2, mv, w / 2 + 4, mv + 4);
            s.Box(RMat.Of(Ramp.Wood, -1), 0, w, 0, v, 0, 4); s.Box(RMat.Of(Ramp.Stone, 3), 2, w - 2, 2, v - 2, 4, 6);
            for (int k = 0; k <= 22; k++)                                                      // the spine from the tail's tip to the head
            {
                double t = k / 22.0, u = 14 + t * 118;
                double z = t < 0.3 ? 20 + t / 0.3 * 28 : (t < 0.62 ? 48 + 4 * Math.Sin((t - 0.3) / 0.32 * Math.PI) : 52 + (t - 0.62) / 0.38 * 24);
                double r = t < 0.3 ? 0.9 + t / 0.3 * 1.4 : (t < 0.62 ? 2.4 : 2.4 - (t - 0.62) / 0.38 * 1.2);
                s.Sphere(k % 2 == 0 ? bone : shade, u, mv, z, r);
            }
            for (int k = 0; k < 9; k++)                                                        // ribs
            {
                double u = 46 + k * 6.6, big = 6 + 9 * Math.Sin(Math.PI * (k + 0.9) / 10.6);
                for (int side = -1; side <= 1; side += 2)
                    for (int a = 1; a <= 6; a++)
                    {
                        double ang = a / 6.0 * Math.PI * 0.82;
                        s.Sphere(a % 2 == 0 ? bone : shade, u, mv + side * Math.Sin(ang) * big * 0.82, 50 - (1 - Math.Cos(ang)) * big * 1.35, 1.0);
                    }
            }
            foreach (double u in new[] { 52.0, 98.0 })                                         // legs
                foreach (int side in new[] { -1, 1 })
                {
                    double lv = mv + side * 8;
                    s.Frustum(bone, 'z', u, lv, 6, 20, 2.6, 2.0, 8); s.Frustum(shade, 'z', u, lv, 26, 20, 2.0, 2.6, 8); s.Box(bone, u - 3.5, u + 5, lv - 3, lv + 3, 6, 8);
                    s.Sphere(bone, u, lv, 26, 2.8);
                }
            s.Box(bone, 134, 152, mv - 3.4, mv + 3.4, 72, 79); s.Box(shade, 144, 154, mv - 2.4, mv + 2.4, 70, 72.5);         // the skull and its jaw
            s.Sphere(RMat.Of(Ramp.Dark, 1), 146, mv - 3.5, 77, 1.1); s.Sphere(RMat.Of(Ramp.Dark, 1), 146, mv + 3.5, 77, 1.1);
            foreach (double u in new[] { 30.0, 74.0, 118.0 }) s.Box(rod, u - 0.6, u + 0.6, mv - 0.6, mv + 0.6, 6, 48);       // the supports
        }

        // a glass case on a low base, with finds inside (by the seed: shells, tools and pots, crystals, a skull)
        static void Vitrine(RayScene s, double w, double v, int seed)
        {
            s.Shadow(w / 2, v / 2, w / 2 + 2, v / 2 + 2);
            s.Box(RMat.Of(Ramp.Dark, 0), 0, w, 0, v, 0, 7); s.Box(RMat.Of(Ramp.Steel, 2), -0.5, w + 0.5, -0.5, v + 0.5, 7, 8);
            s.Box(RMat.Of(Ramp.Slate, 1), 1.5, w - 1.5, 1.5, v - 1.5, 8, 9);
            switch (seed % 4)
            {
                case 0:
                    for (int k = 0; k < 4; k++) { s.Sphere(RMat.Of(Ramp.Sand, 3), 9 + k * 11, v / 2, 12.5, 3.6 - k * 0.2); s.Sphere(RMat.Of(Ramp.Terra, 2), 9 + k * 11, v / 2 + 0.8, 12.5, 1.9); }
                    s.Hull(RMat.Of(Ramp.Cream, 3), 40, 4, 9, 46, 4, 9, 40, v - 4, 9, 46, v - 4, 9, 43, 8, 13, 43, v - 8, 13);
                    break;
                case 1:
                    s.Frustum(RMat.Of(Ramp.Terra, 1), 'z', 12, v / 2, 9, 7, 3.4, 4.6, 10); s.Frustum(RMat.Of(Ramp.Terra, 2), 'z', 12, v / 2, 16, 2, 3.4, 2.0, 10);
                    s.Frustum(RMat.Of(Ramp.Sand, 1), 'z', 28, v / 2, 9, 5, 3.0, 3.6, 10);
                    s.Hull(RMat.Of(Ramp.Slate, 2), 38, 6, 9, 50, 8, 9, 38, v - 6, 9, 50, v - 8, 9, 44, v / 2, 13);
                    break;
                case 2:
                    for (int k = 0; k < 6; k++)
                    {
                        Ramp c = new[] { Ramp.Blue, Ramp.Red, Ramp.Green, Ramp.Orange, Ramp.Blue, Ramp.Yellow }[k];
                        double u = 6 + k * 7.5, hh = 5 + (k * 5) % 7;
                        s.Hull(RMat.Of(c, 2), u, v / 2 - 2.6, 9, u + 5, v / 2 - 2.6, 9, u, v / 2 + 2.6, 9, u + 5, v / 2 + 2.6, 9, u + 2.5, v / 2, 9 + hh);
                    }
                    break;
                default:
                    s.Sphere(RMat.Of(Ramp.Cream, 3), 20, v / 2, 14, 5.2); s.Box(RMat.Of(Ramp.Cream, 2), 22, 33, v / 2 - 3, v / 2 + 3, 10.5, 14.5);
                    s.Sphere(RMat.Of(Ramp.Dark, 1), 22.5, v / 2 - 2.4, 15, 1.4); s.Sphere(RMat.Of(Ramp.Dark, 1), 22.5, v / 2 + 2.4, 15, 1.4);
                    s.Box(RMat.Of(Ramp.Cream, 2), 36, 48, v / 2 - 1.2, v / 2 + 1.2, 9, 11);
                    break;
            }
            s.Box(RMat.Glassy(0), 0.6, w - 0.6, 0.6, v - 0.6, 9, 21);
            foreach (double a in new[] { 0.0, w - 1.2 }) foreach (double b in new[] { 0.0, v - 1.2 }) s.Box(RMat.Of(Ramp.Steel, 2), a, a + 1.2, b, b + 1.2, 8, 21);
            s.Box(RMat.Of(Ramp.Steel, 2), 0, w, 0, v, 20.4, 21.4);
        }

        // a marble plinth and the work on it (all four are made up): stacked balls, an arch, a block with a hole, balanced cubes
        static void Plinth(RayScene s, double w, double v, int seed)
        {
            double cx = w / 2, cy = v / 2;
            s.Shadow(cx, cy, w / 2 + 3, v / 2 + 3);
            s.Box(RMat.Of(Ramp.Stone, 3), 0, w, 0, v, 0, 12); s.Box(RMat.Of(Ramp.White, 3), -1, w + 1, -1, v + 1, 12, 14);
            RMat bronze = RMat.Of(Ramp.Orange, 1), dull = RMat.Of(Ramp.Steel, 2), copper = RMat.Of(Ramp.Terra, 1);
            switch (seed % 4)
            {
                case 0:
                    s.Sphere(bronze, cx, cy, 19.5, 5.5); s.Sphere(bronze, cx, cy, 28.6, 4.0); s.Sphere(bronze, cx, cy, 35, 2.6);
                    break;
                case 1:
                    s.Box(dull, 3, 7, cy - 2.2, cy + 2.2, 14, 32); s.Box(dull, w - 7, w - 3, cy - 2.2, cy + 2.2, 14, 32);
                    for (int k = 0; k <= 8; k++) { double a = Math.PI * k / 8; s.Sphere(dull, w / 2 - Math.Cos(a) * (w / 2 - 5), cy, 32 + Math.Sin(a) * 9, 2.6); }
                    s.Sphere(RMat.Lamp(0xFFE0A0), cx, cy, 33, 1.8);
                    break;
                case 2:
                    s.Box(copper, 3, w - 3, 3, v - 3, 14, 24); s.Box(copper, 3, 8, 3, v - 3, 24, 38); s.Box(copper, w - 8, w - 3, 3, v - 3, 24, 38);
                    s.Box(copper, 3, w - 3, 3, v - 3, 38, 42); s.Sphere(RMat.Of(Ramp.Orange, 3), cx, cy, 31, 3.6);
                    break;
                default:
                    {
                        double[] pts = new double[24]; int n = 0;
                        for (int c = 0; c < 2; c++) for (int b = 0; b < 2; b++) for (int a = 0; a < 2; a++)
                        {
                            double x = (a == 0 ? -1 : 1) * 4.6, y = (b == 0 ? -1 : 1) * 4.6, z = c == 0 ? 0 : 9, rx = x * 0.7 - y * 0.7, ry = x * 0.7 + y * 0.7;
                            pts[n++] = cx + rx; pts[n++] = cy + ry; pts[n++] = 14 + z;
                        }
                        s.Hull(RMat.Of(Ramp.Blue, 2), pts);
                        double[] top = new double[24]; n = 0;
                        for (int c = 0; c < 2; c++) for (int b = 0; b < 2; b++) for (int a = 0; a < 2; a++)
                        {
                            double x = (a == 0 ? -1 : 1) * 3.4, y = (b == 0 ? -1 : 1) * 3.4, z = c == 0 ? 0 : 7;
                            top[n++] = cx + x; top[n++] = cy + y; top[n++] = 25 + z;
                        }
                        s.Hull(RMat.Of(Ramp.Red, 2), top);
                        s.Sphere(RMat.Of(Ramp.Yellow, 2), cx, cy, 38, 3.0);
                        break;
                    }
            }
        }

        // the base and frame of the modern machine (the gears that turn are drawn over it every picture)
        static void Machine(RayScene s, double w, double v)
        {
            RMat steel = RMat.Of(Ramp.Steel, 1), dark = RMat.Of(Ramp.Dark, 1), brass = RMat.Of(Ramp.Yellow, 1), red = RMat.Of(Ramp.Red, 1);
            s.Shadow(w / 2, v / 2, w / 2 + 4, v / 2 + 4);
            s.Box(RMat.Of(Ramp.Stone, 2), 0, w, 0, v, 0, 6); s.Box(RMat.Of(Ramp.Dark, 0), 4, w - 4, 4, v - 4, 6, 9);
            foreach (double a in new[] { 6.0, w - 9 }) s.Box(steel, a, a + 3, v - 12, v - 9, 9, 52);                        // uprights at the front
            s.Box(steel, 6, w - 6, v - 12, v - 9, 49, 52);
            s.Box(RMat.Of(Ramp.Slate, 1), 8, w - 8, v - 10, v - 8.6, 12, 50);                                              // the board the gears are mounted on
            for (int k = 0; k < 3; k++) s.Frustum(brass, 'z', 14 + k * 30, 12, 9, 22 + 8 * k, 2.4, 2.0, 8);                 // pipes at the back
            s.Frustum(brass, 'u', 16, 12, 38, 40, 2.4, 2.4, 8);
            s.Sphere(red, w - 14, 14, 36, 5); s.Box(dark, w - 22, w - 6, 8, 20, 9, 16);
            s.Box(RMat.Of(Ramp.Cream, 3), w / 2 - 6, w / 2 + 6, 8, 14, 52, 54);
            s.Frustum(steel, 'z', w / 2, 11, 54, 6, 1.2, 0.8, 6); s.Sphere(RMat.Lamp(0xFFB070), w / 2, 11, 60.5, 2.0);
        }
    }
}
