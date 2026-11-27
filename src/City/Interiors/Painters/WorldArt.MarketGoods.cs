// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    // The furniture of the market and the goods on it: bread, cold shelves, shelves of packets and tins, crates of fruit and vegetables, the butcher's counter, the tills.
    // Every thing is a picture of solids; its far corner on the floor is the origin (u along i, v along j, in pixels).
    static partial class WorldArt
    {
        static readonly Ramp[] Packets = { Ramp.Red, Ramp.Blue, Ramp.Green, Ramp.Yellow, Ramp.Orange, Ramp.White, Ramp.Terra, Ramp.Sea, Ramp.Cream, Ramp.Leaf };

        static Ramp Packet(int a, int b, int salt) { return Packets[City.Hash(a, b, salt) % Packets.Length]; }

        static RMat Smooth(Ramp r) { return Smooth(r, 0); }
        static RMat Smooth(Ramp r, int shift) { RMat m = RMat.Of(r, shift); m.NoOutline = true; return m; }

        static Sprite MakeMarketThing(Interior room, RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            int shop = room.Variant;
            Ramp accent = MarketAccent(shop);
            RayScene s = new RayScene();
            RMat wood = RMat.Of(Ramp.Wood), woodDark = RMat.Of(Ramp.Wood, -1), steel = RMat.Of(Ramp.Steel), shade = RMat.Of(Ramp.Steel, -1), dark = RMat.Of(Ramp.Dark, 1),
                 white = RMat.Of(Ramp.White), stone = RMat.Of(Ramp.Stone), paint = RMat.Of(accent), paintDark = RMat.Of(accent, -1), gold = RMat.Of(Ramp.Yellow);
            switch (t.Kind)
            {
                case MarketThing.BreadRack:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2 + 1, v / 2);
                        s.Box(woodDark, 0, w, 0, 2, 0, h);
                        for (double u = 0; u <= w - 1.6; u += (w - 1.6) / 4) s.Box(wood, u, u + 1.6, 2, v - 1, 0, h);
                        foreach (double z in new[] { 5.0, 13.0, 21.0 }) { s.Box(wood, 0, w, 2, v, z - 1.2, z); s.Box(gold, 0, w, v - 0.5, v, z - 1.2, z - 0.5); }
                        for (double u = 4; u < w - 4; u += 6.2) s.Sphere(Smooth(Ramp.Sand, City.Hash((int)u, 1, shop) % 2 == 0 ? 0 : -1), u, v - 6, 6.4, 3);            // loaves
                        for (double u = 3.4; u < w - 4; u += 3.6) s.Box(Smooth(Ramp.Wood, City.Hash((int)u, 2, shop) % 3 == 0 ? 0 : 1), u, u + 2.2, 5, v - 2, 13, 15.4);      // long loaves
                        for (double u = 4.5; u < w - 4; u += 6.4) { s.Frustum(Smooth(Ramp.Terra), 'v', u, 24, v - 5, 1.6, 3, 3, 10); s.Frustum(Smooth(Ramp.Wood, -1), 'v', u, 24, v - 3.4, 0.4, 1.1, 1.1, 8); }
                        s.Box(paint, -0.4, w + 0.4, 0, v, h, h + 2);
                        break;
                    }
                case MarketThing.BreadCounter:
                    {
                        s.Shadow(w / 2, v / 2 + 2, w / 2 + 1, v / 2 + 2);
                        s.Box(wood, 0, w, 1, v - 1, 0, 8);
                        for (double u = 3; u < w - 8; u += 10) s.Box(woodDark, u, u + 7, v - 1, v - 0.4, 1.5, 6.5);
                        s.Box(paint, 0, w, v - 1, v - 0.2, 6.8, 8);
                        s.Box(stone, -0.8, w + 0.8, 0, v + 0.8, 8, 9.4);
                        for (double u = 3; u < w * 0.62; u += 6.5)
                        {
                            s.Box(white, u - 0.5, u + 5, 3, v - 2, 9.4, 10);
                            int kind = City.Hash((int)u, 4, shop) % 3;
                            for (double q = 4; q < v - 4; q += 3.4)
                            {
                                if (kind == 0) s.Sphere(Smooth(Ramp.Sand), u + 2, q + 1, 11, 1.7);
                                else if (kind == 1) { s.Box(Smooth(Ramp.Cream), u + 0.5, u + 3.5, q, q + 2.4, 10, 12); s.Sphere(Smooth(Ramp.Red), u + 2, q + 1.2, 12.6, 0.8); }
                                else s.Box(Smooth(Ramp.Wood), u, u + 4, q, q + 2.2, 10, 11.6);
                            }
                        }
                        s.Box(dark, w - 14, w - 5, 3.5, v - 4, 9.4, 12.4); s.Box(RMat.Lamp(0x9CE8C0), w - 12.5, w - 7, v - 4, v - 3.6, 10.2, 11.6);        // the till of the bakery
                        foreach (double u in new[] { 1.0, w * 0.62 }) s.Box(steel, u, u + 0.9, v - 1.8, v - 0.9, 9.4, 15);
                        s.Box(steel, 1, w * 0.62 + 0.9, v - 1.8, v - 0.9, 14.4, 15.2);
                        break;
                    }
                case MarketThing.Fridge:
                    {
                        bool dairy = t.Seed < 4;
                        s.Box(white, 0, w, 0, 3, 0, h);
                        s.Box(shade, 0, 1.5, 3, v, 0, h); s.Box(shade, w - 1.5, w, 3, v, 0, h);
                        s.Box(steel, 1.5, w - 1.5, 3, v, 0, 4);
                        for (double u = 4; u < w - 4; u += 3) s.Box(dark, u, u + 1.4, v, v + 0.4, 1, 2.8);
                        s.Box(white, 1.5, w - 1.5, 3, v, 29.5, h);
                        s.Box(RMat.Lamp(dairy ? 0xBCE4FF : 0xFFE9B0), 1.5, w - 1.5, v, v + 0.4, 30.4, h - 1);
                        for (int shelf = 0; shelf < 3; shelf++)
                        {
                            double z = 4 + shelf * 8.5;
                            if (shelf > 0) s.Box(steel, 1.5, w - 1.5, 3, v - 1, z - 0.8, z);
                            int n = 0;
                            for (double u = 3.2; u < w - 3.4; u += 3.8, n++)
                            {
                                Ramp c = Packet(shop + t.Seed, shelf * 9 + n / 2, 201);
                                if (dairy && shelf < 2) { s.Box(Smooth(Ramp.White), u - 1.4, u + 1.6, v - 8, v - 4, z, z + 5); s.Box(Smooth(c), u - 1.5, u + 1.7, v - 8.1, v - 3.9, z + 1.2, z + 2.8); s.Box(Smooth(Ramp.White, -1), u - 0.9, u + 1.1, v - 7, v - 5, z + 5, z + 6.2); }
                                else if (dairy) { s.Frustum(Smooth(c), 'z', u, v - 6, z, 3.6, 1.7, 1.5, 8); s.Frustum(Smooth(Ramp.White), 'z', u, v - 6, z + 3.6, 0.8, 1.7, 1.7, 8); }
                                else
                                {
                                    s.Frustum(Smooth(c), 'z', u, v - 6, z, 4.4, 1.5, 1.5, 8); s.Frustum(Smooth(c, 1), 'z', u, v - 6, z + 4.4, 1.6, 1.5, 0.6, 8); s.Frustum(Smooth(Ramp.White), 'z', u, v - 6, z + 6, 0.8, 0.7, 0.7, 6);
                                    s.Frustum(Smooth(Ramp.Cream), 'z', u, v - 6, z + 1.4, 1.6, 1.62, 1.62, 8);
                                }
                            }
                        }
                        s.Box(paint, -0.2, w + 0.2, 0, v + 0.2, h, h + 1.5);
                        break;
                    }
                case MarketThing.ChestFreezer:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                        s.Box(shade, 0.5, w - 0.5, 0.5, v - 0.5, 0, 2);
                        s.Box(white, 0, w, 0, 2, 2, 11); s.Box(white, 0, w, v - 2, v, 2, 11); s.Box(white, 0, 2, 2, v - 2, 2, 11); s.Box(white, w - 2, w, 2, v - 2, 2, 11);
                        s.Box(paint, -0.2, w + 0.2, v - 0.2, v + 0.3, 4, 6.5); s.Box(paint, w - 0.2, w + 0.3, -0.2, v + 0.2, 4, 6.5);
                        s.Box(RMat.Of(Ramp.Glass), 2, w - 2, 2, v - 2, 2, 6);
                        int n = 0;
                        for (double u = 3.5; u < w - 7; u += 6)
                            for (double q = 3.5; q < v - 6; q += 5, n++)
                            {
                                Ramp c = t.Seed == 1 ? new[] { Ramp.Cream, Ramp.Terra, Ramp.Red, Ramp.Sand }[City.Hash(n, shop, 203) % 4] : Packet(shop, n, 202);
                                s.Box(RMat.Of(c), u, u + 5, q, q + 4, 6, 8 + City.Hash(n, 3, shop) % 3);
                                s.Box(Smooth(Ramp.White), u + 1.2, u + 3.8, q + 1, q + 3, 8 + City.Hash(n, 3, shop) % 3, 8.3 + City.Hash(n, 3, shop) % 3);
                            }
                        s.Box(steel, -0.3, w + 0.3, -0.3, 1, 11, 12); s.Box(steel, -0.3, w + 0.3, v - 1, v + 0.3, 11, 12); s.Box(steel, -0.3, 1, 1, v - 1, 11, 12); s.Box(steel, w - 1, w + 0.3, 1, v - 1, 11, 12);
                        break;
                    }
                case MarketThing.Aisle:
                    {
                        s.Shadow(w / 2 + 3, v / 2 + 2, w / 2 + 2, v / 2 + 1);
                        s.Box(shade, 6.5, 8.5, 0, v - 1.5, 0, h);                                     // the spine between the two sides
                        foreach (double z in new[] { 1.8, 8.8 }) { s.Box(steel, 0.4, w - 0.4, 0, v - 1.5, z - 1.4, z); s.Box(Smooth(Ramp.White), w - 0.4, w, 0, v - 1.5, z - 1.4, z - 0.4); }
                        for (double q = 8; q < v - 6; q += 11) s.Box(Smooth(Ramp.Yellow), w, w + 0.3, q, q + 2.4, 0.6 + 7 * (City.Hash((int)q, t.Seed, 204) % 2), 1.5 + 7 * (City.Hash((int)q, t.Seed, 204) % 2));      // price labels
                        // goods: each shelf is filled with runs of one kind
                        for (int shelf = 0; shelf < 2; shelf++)
                        {
                            double z = 1.8 + shelf * 7.0, top = shelf == 1 ? 5.8 : 5.0;
                            double q = 1;
                            for (int run = 0; q < v - 5; run++)
                            {
                                int salt = t.Seed * 31 + shelf * 7 + shop;
                                int form = City.Hash(run, salt, 205) % 4;
                                Ramp c = Packet(run, salt, 206), c2 = Packet(run, salt, 207);
                                double len = 8 + City.Hash(run, salt, 208) % 10;
                                double end = Math.Min(v - 2.5, q + len);
                                if (form == 0) for (; q < end - 2.4; q += 3.4) { double high = top - City.Hash(run, salt, 209) % 2; s.Box(RMat.Of(c), w - 5.5, w - 1.4, q, q + 2.8, z, z + high); s.Box(Smooth(c2, 1), w - 1.4, w - 1.1, q + 0.5, q + 2.3, z + 1.4, z + high - 1.2); }          // boxes
                                else if (form == 1) for (; q < end - 2.2; q += 3.1) { s.Frustum(RMat.Of(c), 'z', w - 3.2, q + 1.4, z, 3.6, 1.5, 1.5, 8); s.Frustum(Smooth(Ramp.Steel, 1), 'z', w - 3.2, q + 1.4, z + 3.6, 0.5, 1.5, 1.5, 8); s.Frustum(Smooth(Ramp.White), 'z', w - 3.2, q + 1.4, z + 1.2, 1.2, 1.56, 1.56, 8); }     // tins
                                else if (form == 2) for (; q < end - 3.4; q += 4.4) { s.Box(RMat.Of(c), w - 5, w - 1.2, q, q + 3.6, z, z + 3.4); s.Box(Smooth(c, 1), w - 4.4, w - 1.8, q + 0.8, q + 2.8, z + 3.4, z + top - 0.4); }          // bags
                                else for (; q < end - 1.8; q += 2.5) { s.Frustum(RMat.Of(c), 'z', w - 3, q + 1, z, 3.2, 1.1, 1.1, 8); s.Frustum(Smooth(c, 1), 'z', w - 3, q + 1, z + 3.2, 1.4, 1.1, 0.4, 8); s.Frustum(Smooth(c2), 'z', w - 3, q + 1, z + 4.6, 0.7, 0.5, 0.5, 6); }          // bottles
                                q = end + 0.8;
                            }
                        }
                        // the end of the row with its number
                        s.Box(paint, 0, w, v - 1.5, v, 0, h + 1.5);
                        s.Box(white, 2.5, w - 2.5, v, v + 0.4, 4, 9); s.Box(paint, 3.5, w - 3.5, v + 0.4, v + 0.6, 5, 8);
                        s.Box(dark, 5, w - 5, v - 1.5, v, h + 1.5, h + 9);
                        Sprite sp = s.Render(true);
                        FaceText(sp, (t.Seed + 1).ToString(), w / 2 - 1.5, v + 0.2, h + 8, 0xFFF4D0, 1, false);
                        return sp;
                    }
                case MarketThing.Crates:
                case MarketThing.Island:
                    {
                        bool island = t.Kind == MarketThing.Island;
                        s.Shadow(w / 2 + 2, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                        foreach (double u in new[] { 1.0, w - 3 }) foreach (double q in new[] { 1.0, v - 3 }) s.Box(woodDark, u, u + 2, q, q + 2, 0, 5);
                        if (!island)
                        {
                            Ramp[] first = { Ramp.Red, Ramp.Orange, Ramp.Leaf, Ramp.Yellow }, second = { Ramp.Leaf, Ramp.Yellow, Ramp.Pine, Ramp.Red };
                            // three steps, the one at the wall the highest, so everything is seen
                            for (int step = 0; step < 3; step++)
                            {
                                double u0 = step * w / 3, u1 = (step + 1) * w / 3, z = 9.5 - step * 2.6;
                                s.Box(wood, u0, u1, 0.5, v - 0.5, 3, z - 1.2);
                                s.Box(woodDark, u1 - 0.8, u1, 0, v, z - 1.2, z + 0.6); s.Box(woodDark, u0, u1, v - 1, v, z - 1.2, z + 0.6); s.Box(woodDark, u0, u1, 0, 1, z - 1.2, z + 0.6);
                                Ramp c = step == 1 ? second[t.Seed % 4] : first[(t.Seed + step) % 4];
                                for (double q = 3; q < v - 2; q += 3.7)
                                    for (double u = u0 + 2.2; u < u1 - 1; u += 3.6)
                                        s.Sphere(Smooth(c, City.Hash((int)(u * 3), (int)(q * 3), shop + t.Seed) % 3 == 0 ? 1 : 0), u + City.Hash((int)u, (int)q, 212) % 2 * 0.5, q, z + 0.4, 2.1);
                            }
                            s.Box(white, w, w + 0.5, v / 2 - 4, v / 2 + 4, 0.8, 4.6); s.Box(Smooth(Ramp.Red), w + 0.5, w + 0.8, v / 2 - 2.4, v / 2 + 2.4, 1.8, 3.4);
                        }
                        else
                        {
                            s.Box(wood, 0, w, 0, v, 4, 7);
                            s.Box(woodDark, -0.6, w + 0.6, v - 1, v + 0.6, 7, 9); s.Box(woodDark, w - 1, w + 0.6, -0.6, v - 1, 7, 9); s.Box(woodDark, -0.6, 1, -0.6, v - 1, 7, 9); s.Box(woodDark, 1, w - 1, -0.6, 1, 7, 9);
                            if (t.Seed == 0)
                            {
                                for (int layer = 0; layer < 3; layer++)
                                    for (double q = 4 + layer * 3.4; q < v - 3 - layer * 3.4; q += 4.4)
                                        for (double u = 4 + layer * 3.4; u < w - 3 - layer * 3.4; u += 4.4)
                                            s.Sphere(Smooth(u < w / 2 ? Ramp.Red : Ramp.Orange, City.Hash((int)u, (int)q + layer, 213) % 3 == 0 ? 1 : 0), u, q, 8.4 + layer * 3, 2.5);
                            }
                            else
                            {
                                foreach (double[] m in new[] { new[] { 7.5, 7.5, 10.5, 5.2 }, new[] { 18.5, 8.5, 10, 4.8 }, new[] { 8.5, 19.5, 10, 4.8 }, new[] { 13, 13.5, 15, 4.2 } })
                                {
                                    s.Sphere(RMat.Of(Ramp.Pine), m[0], m[1], m[2], m[3]);
                                    for (int k = -1; k <= 1; k++) s.Box(Smooth(Ramp.Leaf), m[0] + k * 2.4 - 0.4, m[0] + k * 2.4 + 0.4, m[1] - 1, m[1] + 1, m[2] + m[3] - 0.9 - Math.Abs(k) * 0.8, m[2] + m[3] + 0.1 - Math.Abs(k) * 0.8);
                                }
                                for (double q = 16; q < v - 3; q += 4) for (double u = 17; u < w - 3; u += 4) s.Sphere(Smooth(Ramp.Yellow), u, q, 9, 2.3);
                            }
                            s.Box(steel, w - 3, w - 2, 2, 3, 9, 17); s.Box(white, w - 7, w, 2, 3.2, 14, 19);
                            Sprite sp = s.Render(true);
                            FaceText(sp, t.Seed == 0 ? "12" : "9", w - 6, 3.3, 18.5, 0xC0302C, 1, false);
                            return sp;
                        }
                        break;
                    }
                case MarketThing.Scale:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 1, w / 2 + 1, v / 2 + 1);
                        foreach (double u in new[] { 1.0, w - 2.4 }) foreach (double q in new[] { 1.0, v - 2.4 }) s.Box(steel, u, u + 1.4, q, q + 1.4, 0, 8);
                        s.Box(stone, 0, w, 0, v, 8, 9.4);
                        s.Box(shade, 3, w - 5, 2, v - 2, 9.4, 11.4); s.Box(steel, 2.4, w - 4.4, 1.4, v - 1.4, 11.4, 12);
                        s.Box(shade, w - 4, w - 2.6, 1.5, 3, 9.4, 18); s.Box(dark, w - 8, w - 1, 1, 2.6, 17, 22); s.Box(RMat.Lamp(0x9CE8C0), w - 7, w - 2, 2.6, 3, 18.4, 20.8);
                        break;
                    }
                case MarketThing.DeliCounter:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 1, w / 2 + 2, v / 2 + 1);
                        s.Box(white, 1, w - 1, 0.5, v - 0.5, 0, 9);
                        for (double q = 4; q < v - 10; q += 12) s.Box(stone, w - 1, w - 0.4, q, q + 9, 1.5, 7);
                        s.Box(paint, w - 1, w, 0, v, 7.4, 9); s.Box(paint, 1, w - 1, v - 0.5, v, 7.4, 9);
                        s.Box(steel, -0.4, w + 0.4, -0.2, v + 0.2, 9, 10.2);
                        int n = 0;
                        for (double q = 3; q < v - 9; q += 10.4, n++)
                        {
                            s.Box(Smooth(Ramp.White), 1.5, w - 3.5, q - 0.5, q + 9, 10.2, 10.8);
                            int what = (n + City.Hash(shop, 3, 214)) % 4;
                            if (what == 0) for (double a = q + 0.5; a < q + 7; a += 3) { s.Box(Smooth(Ramp.Red), 3, w - 6, a, a + 2.4, 10.8, 12.6); s.Box(Smooth(Ramp.Cream), 3, 4.6, a + 0.6, a + 1.6, 12.6, 12.9); }
                            else if (what == 1) for (double a = q + 1.5; a < q + 8; a += 2.5) s.Frustum(Smooth(Ramp.Terra, (int)a % 2 == 0 ? 0 : -1), 'u', a, 12, 3, w - 9, 1.2, 1.2, 8);
                            else if (what == 2) { for (double a = q + 0.5; a < q + 6; a += 3.6) s.Box(Smooth(Ramp.Yellow, a > q + 3 ? 1 : 0), 3, w - 7, a, a + 3, 10.8, 13.4); s.Frustum(Smooth(Ramp.Yellow, -1), 'z', w - 6, q + 7, 10.8, 2.4, 2, 2, 10); }
                            else for (double a = q + 1.4; a < q + 8; a += 2.8) for (double u = 3.6; u < w - 5; u += 2.8) s.Sphere(Smooth((int)(a + u) % 3 == 0 ? Ramp.Pine : Ramp.Wood, -1), u, a, 11.8, 1.2);
                            s.Box(Smooth(Ramp.Leaf), 1.8, w - 4, q + 9, q + 9.8, 10.8, 11.8);
                        }
                        // the board of the butcher on two posts at the far end
                        s.Box(steel, 1.5, 2.5, 1, 2, 10.2, 25); s.Box(steel, w - 3.5, w - 2.5, 1, 2, 10.2, 25);
                        string label = Loc.T("BUTCHER");
                        double half = PixelFont.Width(label);                                      // the letters are two pixels wide
                        s.Box(RMat.Of(Ramp.Red, -1), w / 2 - half - 2.5, w / 2 + half + 2.5, 0.8, 2.2, 24, 33);
                        Sprite sp = s.Render(true);
                        FaceText(sp, label, w / 2 - half, 2.3, 31, 0xFFF4F0, 2, false);
                        return sp;
                    }
                case MarketThing.DeliShelf:
                    {
                        // a low work table behind the butchers, so they are seen over it
                        s.Shadow(w / 2 + 2, v / 2 + 1, w / 2 + 1, v / 2 + 1);
                        s.Box(shade, 0.5, w - 0.5, 0.5, v - 0.5, 0, 8.5);
                        for (double q = 3; q < v - 12; q += 14) { s.Box(steel, w - 0.5, w, q, q + 11, 1, 7.5); s.Box(dark, w, w + 0.4, q + 4, q + 7, 5.6, 6.4); }
                        s.Box(steel, 0, w, 0, v, 8.5, 10);
                        s.Box(RMat.Of(Ramp.Wood, 1), 1.5, w - 2, 8, 20, 10, 11.6); s.Box(Smooth(Ramp.Red), 3, w - 4, 11, 17, 11.6, 13); s.Box(dark, w - 3.4, w - 2.4, 9, 15, 11.6, 12.2);
                        s.Box(shade, 2, w - 2, 36, 48, 10, 13); s.Frustum(steel, 'u', 42, 16.5, 4, 2, 4.4, 4.4, 14); s.Box(dark, 3, w - 3, 46, 48, 13, 15);          // the slicer
                        s.Frustum(RMat.Of(Ramp.Cream), 'v', w / 2, 12.6, 62, 9, 2.6, 2.6, 10); s.Box(steel, w / 2 - 0.6, w / 2 + 0.6, 61, 62, 10, 12.6);
                        s.Box(RMat.Of(Ramp.Wood, 1), 1.5, w - 2, 78, 90, 10, 11.4); s.Frustum(Smooth(Ramp.Terra), 'u', 82, 12.6, 3, w - 7, 1.2, 1.2, 8); s.Frustum(Smooth(Ramp.Terra, -1), 'u', 86, 12.6, 3, w - 7, 1.2, 1.2, 8);
                        break;
                    }
                case MarketThing.Checkout:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 1, w / 2 + 1, v / 2 + 1);
                        s.Box(paintDark, 1.5, w - 1.5, 0.5, v - 0.5, 0, 2);
                        s.Box(paint, 0.5, w - 0.5, 0, v, 2, 8.5);
                        s.Box(white, w - 0.5, w, 3, v - 3, 4.2, 5.6);
                        s.Box(steel, -0.3, w + 0.3, -0.3, v + 0.3, 8.5, 9.8);
                        s.Box(dark, 4, w - 4, 2, 25, 9.8, 10.5);                                     // the belt
                        for (double q = 5; q < 23; q += 4) s.Box(RMat.Of(Ramp.Dark, 2), 4.4, w - 4.4, q, q + 0.7, 10.5, 10.7);
                        s.Box(shade, 3, w - 3, 25.5, 29.5, 9.8, 10.6); s.Box(RMat.Lamp(0xFF9090), w / 2 - 3, w / 2 + 3, 27, 28, 10.6, 10.9);        // the scanner
                        s.Box(steel, w - 3.4, w - 2.2, 31, 32.2, 9.8, 15); s.Box(dark, w - 4.4, w - 2.4, 28.5, 35, 14, 19.5); s.Box(RMat.Lamp(0x9CD8FF), w - 2.4, w - 2, 29.5, 34, 15, 18.6);          // the screen
                        s.Box(shade, 2, 7, 31, 34, 9.8, 12); s.Box(RMat.Lamp(0x9CE8C0), 2.6, 6.4, 34, 34.4, 10.4, 11.4);                 // the card reader
                        s.Box(shade, 2, w - 2, 36, v - 1, 9.8, 10.4); s.Box(RMat.Of(Ramp.Sand), 4, 10, 37.5, v - 2.5, 10.4, 15);        // the packing end with a bag
                        s.Box(steel, 3, 4.4, 2, 3.4, 9.8, 27); s.Box(white, 0.4, 7, 1.4, 4, 24, 32);
                        Sprite sp = s.Render(true);
                        FaceText(sp, (t.Seed + 1).ToString(), 2.2, 4.2, 30.5, 0x20242E, 1, false);
                        return sp;
                    }
                case MarketThing.Chair:
                    {
                        // the cashier's stool seen from behind: its foot and a low back, so the one on it is seen
                        double mid = v / 2;
                        s.Box(dark, -4, 2, mid - 3, mid + 3, 0, 1.2);
                        s.Box(steel, -1, 0.4, mid - 0.8, mid + 0.8, 1.2, 6);
                        s.Box(dark, 0, w, 0.5, v - 0.5, 5.5, h);
                        break;
                    }
                case MarketThing.Baskets:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 1, w / 2 + 1, v / 2 + 1);
                        for (int k = 0; k < 5; k++)
                        {
                            double z = k * 2.3, in_ = k % 2 == 0 ? 0 : 0.7;
                            s.Box(RMat.Of(Ramp.Red, -1), in_ + 0.6, w - in_ - 0.6, in_ + 0.6, v - in_ - 0.6, z, z + 1.4);
                            s.Box(RMat.Of(Ramp.Red), in_, w - in_, in_, v - in_, z + 1.4, z + 2.3);
                        }
                        foreach (double q in new[] { 3.0, v - 4 }) s.Box(dark, 2, w - 2, q, q + 1, 11.5, 13);
                        break;
                    }
                case MarketThing.Carts:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 1, w / 2 + 1, v / 2 + 1);
                        for (int k = 0; k < 3; k++)
                        {
                            double q = k * 10, q1 = q + 20;
                            foreach (double u in new[] { 2.0, w - 3.4 }) foreach (double a in new[] { q + 2, q1 - 3 }) { s.Box(dark, u, u + 1.4, a, a + 1.4, 0, 2); s.Box(steel, u + 0.3, u + 1.1, a + 0.3, a + 1.1, 2, 6); }
                            s.Box(steel, 2, w - 2, q + 1, q1 - 1, 6, 7);
                            foreach (double u in new[] { 1.0, w - 1.7 }) { s.Box(steel, u, u + 0.7, q, q1, 13, 13.8); for (double a = q + 0.4; a < q1; a += 3.2) s.Box(shade, u, u + 0.7, a, a + 0.6, 7, 13); }
                            s.Box(steel, 1, w - 1, q1 - 0.7, q1, 13, 13.8);
                            for (double u = 3; u < w - 3; u += 3.2) s.Box(shade, u, u + 0.6, q1 - 0.7, q1, 7, 13);
                        }
                        s.Box(paint, 0.5, w - 0.5, v - 2, v - 0.4, 14, 15.4);
                        foreach (double u in new[] { 1.0, w - 2 }) s.Box(steel, u, u + 0.8, v - 3, v - 1.4, 12, 15);
                        break;
                    }
                case MarketThing.Promo:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                        s.Box(paint, 0, w, 0, v, 0, 6); s.Box(white, -0.5, w + 0.5, -0.5, v + 0.5, 6, 7);
                        for (int layer = 0; layer < 3; layer++)
                            for (double q = 4 + layer * 2.4; q < v - 3 - layer * 2.4; q += 5)
                                for (double u = 17 + layer * 2.6; u < w - 3 - layer * 2.6; u += 5.2)
                                {
                                    double z = 7 + layer * 4.6;
                                    s.Frustum(RMat.Of(Ramp.Red), 'z', u, q, z, 4.4, 2.2, 2.2, 8); s.Frustum(Smooth(Ramp.White), 'z', u, q, z + 1.5, 1.4, 2.28, 2.28, 8); s.Frustum(Smooth(Ramp.Steel, 1), 'z', u, q, z + 4.4, 0.4, 2.2, 2.2, 8);
                                }
                        for (double u = 2.5; u < 14; u += 5.5) for (double q = 3; q < v - 4; q += 6) { s.Box(RMat.Of(Packet(shop, (int)(u + q), 215)), u, u + 4.4, q, q + 4.4, 7, 12); s.Box(Smooth(Ramp.White), u + 4.4, u + 4.7, q + 0.8, q + 3.6, 8.4, 10.6); }
                        s.Box(steel, 7, 8, v - 3, v - 2, 12, 18); s.Box(RMat.Of(Ramp.Yellow, 1), 0.5, 15, v - 3.2, v - 1.8, 17, 24);
                        Sprite sp = s.Render(true);
                        FaceText(sp, "-%20", 1.2, v - 1.7, 22.5, 0xC0302C, 1, false);
                        return sp;
                    }
                case MarketThing.Water:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                        s.Box(woodDark, 0, w, 0, v, 0, 1); for (double u = 0; u < w - 3; u += 6) s.Box(wood, u, u + 4.4, 0, v, 1, 2.6);
                        for (int layer = 0; layer < 2; layer++)
                            for (double u = 1.5 + layer * 3; u < w - 11 - layer * 3; u += 13)
                                for (double q = 1.5 + layer * 2; q < v - 12 - layer * 2; q += 13)
                                {
                                    double z = 2.6 + layer * 7.4;
                                    for (int a = 0; a < 3; a++) for (int b = 0; b < 3; b++)
                                    {
                                        double bu = u + 2 + a * 4, bq = q + 2 + b * 4;
                                        s.Frustum(RMat.Of(Ramp.Glass, (a + b) % 2 == 0 ? 0 : 1), 'z', bu, bq, z, 5.2, 1.9, 1.7, 8); s.Frustum(Smooth(Ramp.White), 'z', bu, bq, z + 5.2, 1, 0.9, 0.9, 6);
                                    }
                                    s.Box(Smooth(Ramp.Blue), u - 0.2, u + 12.2, q + 11.6, q + 12.2, z + 1.4, z + 3.4); s.Box(Smooth(Ramp.Blue), u + 11.6, u + 12.2, q - 0.2, q + 11.6, z + 1.4, z + 3.4);
                                }
                        break;
                    }
                case MarketThing.Plant:
                    {
                        RoomThing like = new RoomThing(); like.Kind = BankThing.Plant; like.Seed = City.Hash(shop, 1, 216) % 2; like.I0 = t.I0; like.J0 = t.J0; like.I1 = t.I1; like.J1 = t.J1; like.Z1 = t.Z1;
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
