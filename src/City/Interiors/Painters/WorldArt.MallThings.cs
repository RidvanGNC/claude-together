// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    // The furniture of the mall: the fountain, benches, stands and the ice cream cart, the shops with their shelves of goods, displays and signs, the food court with
    // its counters, the play corner, the cinema's booth and popcorn, and the games. Every thing is a picture of solids; its far corner on the floor is the origin
    // (u along i, v along j, in pixels).
    static partial class WorldArt
    {
        static readonly string[] TradeNames = { "FASHION", "SHOES", "JEWELS", "PHONES", "BAGS", "GLASSES", "GIFTS", "BOOKS", "TOYS", "BEAUTY", "SPORT", "HOME", "MUSIC", "SWEETS" };

        static Ramp TradeColour(int trade)
        {
            Ramp[] colours = { Ramp.Red, Ramp.Wood, Ramp.Slate, Ramp.Blue, Ramp.Terra, Ramp.Sea, Ramp.Orange, Ramp.Green, Ramp.Yellow, Ramp.Red, Ramp.Blue, Ramp.Wood, Ramp.Slate, Ramp.Orange };
            return colours[trade % colours.Length];
        }

        // one slice of an escalator, rising towards its left end from the height of its level
        static Sprite EscalatorSlice(RoomThing t, bool up, int level)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, rise = MallInterior.EscRise / 6.0, low = level * rise;
            RayScene s = new RayScene();
            RMat steel = RMat.Of(Ramp.Steel), shade = RMat.Of(Ramp.Slate), dark = RMat.Of(Ramp.Dark, 1), side = RMat.Of(up ? Ramp.Blue : Ramp.Orange);
            if (level == 0) s.Shadow(w / 2, v / 2 + 3, w / 2 + 2, v / 2);
            const int steps = 3;
            for (int k = 0; k < steps; k++)
            {
                double u0 = k * w / steps, u1 = (k + 1) * w / steps, z = low + (steps - k) * rise / steps;
                s.Box(Smooth(Ramp.Slate, -1), u0, u1, 3, v - 3, Math.Max(0, z - 6), z - 1);
                s.Box(Smooth(Ramp.Steel, k % 2 == 0 ? 0 : -1), u0, u1, 3, v - 3, z - 1, z);
            }
            // the two sides, rising with the steps
            foreach (double q in new[] { 0.0, v - 3 })
            {
                s.Hull(shade, 0, q, Math.Max(0, low + rise - 8), w, q, Math.Max(0, low - 8), 0, q + 3, Math.Max(0, low + rise - 8), w, q + 3, Math.Max(0, low - 8), 0, q, low + rise + 3, w, q, low + 3, 0, q + 3, low + rise + 3, w, q + 3, low + 3);
                s.Hull(side, 0, q + 0.4, low + rise + 1, w, q + 0.4, low + 1, 0, q + 2.6, low + rise + 1, w, q + 2.6, low + 1, 0, q + 0.4, low + rise + 2.4, w, q + 0.4, low + 2.4, 0, q + 2.6, low + rise + 2.4, w, q + 2.6, low + 2.4);
            }
            // the far hand rail
            s.Hull(dark, 0, 0.4, low + rise + 9, w, 0.4, low + 9, 0, 2, low + rise + 9, w, 2, low + 9, 0, 0.4, low + rise + 10.4, w, 0.4, low + 10.4, 0, 2, low + rise + 10.4, w, 2, low + 10.4);
            if (level % 2 == 0) { s.Box(steel, 1, 2.2, 0.6, 1.8, low + rise + 2, low + rise + 9.4); s.Box(shade, w / 2 - 1, w / 2 + 1, v / 2 - 1, v / 2 + 1, 0, Math.Max(0.5, low - 6)); }
            return s.Render(true);
        }

        // what lies on the shelves of a shop, along the front: a0..a1, from the wall d0 out to d1, standing at z
        static void Goods(RayScene s, Action<RMat, double, double, double, double, double, double> box, bool frontV, int trade, double a0, double a1, double deep, double z, int salt)
        {
            Func<int, int, Ramp> colour = delegate(int n, int k) { return Packets[City.Hash(n, salt + k, 394) % Packets.Length]; };
            Action<RMat, double, double, double, double> ball = delegate(RMat m, double a, double d, double up, double radius)
            {
                if (frontV) s.Sphere(m, a, d, up, radius); else s.Sphere(m, d, a, up, radius);
            };
            int n_ = 0;
            for (double a = a0; a < a1 - 4; n_++)
            {
                switch (trade)
                {
                    case 0:                                                      // clothes hanging side by side
                        box(Smooth(Ramp.Steel), a, a + 0.6, deep - 3, deep - 2, z + 6.4, z + 7); box(RMat.Of(colour(n_, 0)), a - 0.2, a + 2.4, deep - 4.4, deep - 1.2, z, z + 6.4); a += 3.2; break;
                    case 1:                                                      // pairs of shoes
                        box(RMat.Of(colour(n_, 1)), a, a + 2.4, deep - 4, deep - 0.8, z, z + 1.6); box(RMat.Of(colour(n_, 1)), a, a + 1.2, deep - 4, deep - 0.8, z + 1.6, z + 3); a += 3.8; break;
                    case 2:                                                      // little cases with gold and a stone
                        box(Smooth(Ramp.Dark, 1), a, a + 4, deep - 4, deep - 1, z, z + 1.4); box(Smooth(Ramp.Yellow, 1), a + 1, a + 3, deep - 3.2, deep - 1.8, z + 1.4, z + 2.6); ball(Smooth(n_ % 2 == 0 ? Ramp.Glass : Ramp.Red, 1), a + 2, deep - 2.4, z + 3.4, 0.8); a += 5.4; break;
                    case 3:                                                      // phones on stands, their screens lit
                        box(Smooth(Ramp.Dark, 1), a, a + 2.6, deep - 2.8, deep - 1.8, z + 0.6, z + 5.6); box(RMat.Lamp(n_ % 3 == 0 ? 0x7FE8C8 : (n_ % 3 == 1 ? 0x8CC8FF : 0xFFC0E0)), a + 0.4, a + 2.2, deep - 1.8, deep - 1.5, z + 1.2, z + 5); box(Smooth(Ramp.White), a, a + 2.6, deep - 3.4, deep - 1, z, z + 0.6); a += 5; break;
                    case 4:                                                      // bags with handles
                        box(RMat.Of(colour(n_, 4)), a, a + 4.4, deep - 4, deep - 1.2, z, z + 3.6); box(Smooth(Ramp.Dark, 1), a + 1, a + 1.5, deep - 2.8, deep - 2.2, z + 3.6, z + 5.4); box(Smooth(Ramp.Dark, 1), a + 2.9, a + 3.4, deep - 2.8, deep - 2.2, z + 3.6, z + 5.4); box(Smooth(Ramp.Dark, 1), a + 1, a + 3.4, deep - 2.8, deep - 2.2, z + 5.4, z + 5.8); a += 5.8; break;
                    case 5:                                                      // spectacles
                        box(Smooth(colour(n_, 5), -1), a, a + 1.8, deep - 2, deep - 1.2, z + 1, z + 2.6); box(Smooth(colour(n_, 5), -1), a + 2.4, a + 4.2, deep - 2, deep - 1.2, z + 1, z + 2.6); box(Smooth(Ramp.Dark, 1), a + 1.8, a + 2.4, deep - 1.8, deep - 1.4, z + 2, z + 2.4); a += 5.6; break;
                    case 6:                                                      // wrapped presents with ribbons
                        double high = 2.8 + City.Hash(n_, salt, 395) % 3; box(RMat.Of(colour(n_, 6)), a, a + 3.6, deep - 4.4, deep - 1, z, z + high); box(Smooth(Ramp.Yellow, 1), a + 1.5, a + 2.1, deep - 4.5, deep - 0.9, z, z + high + 0.3); box(Smooth(Ramp.Yellow, 1), a + 1, a + 2.6, deep - 3.2, deep - 2.2, z + high, z + high + 1.2); a += 5; break;
                    case 7:                                                      // books
                        box(Smooth(colour(n_, 7), City.Hash(n_, salt, 396) % 3 - 1), a, a + 1.5, deep - 4, deep - 1.2 - n_ % 2 * 0.3, z, z + 3.8 + City.Hash(n_, salt, 397) % 3); a += 1.7; break;
                    case 8:                                                      // balls, blocks and bears
                        if (n_ % 3 == 0) ball(RMat.Of(colour(n_, 8)), a + 2, deep - 2.6, z + 2.2, 2.2);
                        else if (n_ % 3 == 1) { box(RMat.Of(colour(n_, 8)), a, a + 2, deep - 4, deep - 2, z, z + 2); box(RMat.Of(colour(n_, 9)), a + 2.2, a + 4.2, deep - 3.4, deep - 1.4, z, z + 2); box(RMat.Of(colour(n_, 10)), a + 1.1, a + 3.1, deep - 3.6, deep - 1.6, z + 2, z + 4); }
                        else { ball(RMat.Of(Ramp.Sand), a + 2, deep - 2.8, z + 2, 2); ball(RMat.Of(Ramp.Sand), a + 2, deep - 2.8, z + 4.8, 1.4); ball(Smooth(Ramp.Sand, -1), a + 1, deep - 2.8, z + 6, 0.7); ball(Smooth(Ramp.Sand, -1), a + 3, deep - 2.8, z + 6, 0.7); }
                        a += 5.6; break;
                    case 9:                                                      // bottles and jars of creams
                        box(RMat.Of(colour(n_, 11)), a, a + 1.8, deep - 3.4, deep - 1.4, z, z + 3 + n_ % 3); box(Smooth(Ramp.Yellow, 1), a + 0.4, a + 1.4, deep - 3, deep - 1.8, z + 3 + n_ % 3, z + 4.4 + n_ % 3); a += 2.8; break;
                    case 10:                                                     // balls and boots
                        if (n_ % 2 == 0) ball(RMat.Of(n_ % 4 == 0 ? Ramp.Orange : Ramp.White), a + 2.4, deep - 2.8, z + 2.6, 2.6);
                        else { box(RMat.Of(colour(n_, 12)), a, a + 4.2, deep - 4, deep - 1.4, z, z + 2); box(Smooth(Ramp.White), a + 0.5, a + 3.5, deep - 1.4, deep - 1.1, z + 0.6, z + 1.2); }
                        a += 6; break;
                    case 11:                                                     // lamps and vases
                        if (n_ % 2 == 0) { box(Smooth(Ramp.Wood), a + 1.6, a + 2.2, deep - 2.8, deep - 2.2, z, z + 3); if (frontV) s.Frustum(RMat.Lamp(0xFFE0A0), 'z', a + 1.9, deep - 2.5, z + 3, 3, 2.4, 1.4, 8); else s.Frustum(RMat.Lamp(0xFFE0A0), 'z', deep - 2.5, a + 1.9, z + 3, 3, 2.4, 1.4, 8); }
                        else ball(RMat.Of(colour(n_, 13)), a + 2, deep - 2.8, z + 2.4, 2.2);
                        a += 5.6; break;
                    case 12:                                                     // guitars standing
                        ball(RMat.Of(n_ % 2 == 0 ? Ramp.Wood : Ramp.Red), a + 2, deep - 2.4, z + 2.2, 2.2); ball(RMat.Of(n_ % 2 == 0 ? Ramp.Wood : Ramp.Red), a + 2, deep - 2.4, z + 4.8, 1.5); box(Smooth(Ramp.Wood, -1), a + 1.6, a + 2.4, deep - 2.8, deep - 2, z + 5.8, z + 9); a += 6.4; break;
                    default:                                                     // jars of sweets
                        box(RMat.Glassy(1), a, a + 3.4, deep - 4.2, deep - 1, z, z + 4.4); for (int k = 0; k < 4; k++) ball(Smooth(colour(n_, k + 14)), a + 0.8 + k % 2 * 1.8, deep - 1.2, z + 1 + k / 2 * 1.8, 0.8); box(Smooth(Ramp.Red), a - 0.2, a + 3.6, deep - 4.4, deep - 0.8, z + 4.4, z + 5.2); a += 4.8; break;
                }
            }
        }

        static Sprite MakeMallThing(Interior room, RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            switch (t.Kind)
            {
                case MallThing.Void: return null;
                case MallThing.Plant: return MakeBankThing(Like(t, BankThing.Plant, t.Seed));
                case MallThing.Info: return MakeLobbyThing(Like(t, LobbyThing.Info, 0));
                case MallThing.Stool: return MakeLibraryThing(Like(t, LibraryThing.Stool, t.Seed));
            }
            RayScene s = new RayScene();
            RMat wood = RMat.Of(Ramp.Wood), woodDark = RMat.Of(Ramp.Wood, -1), woodLight = RMat.Of(Ramp.Wood, 1), steel = RMat.Of(Ramp.Steel), shade = RMat.Of(Ramp.Steel, -1),
                 dark = RMat.Of(Ramp.Dark, 1), white = RMat.Of(Ramp.White), gold = RMat.Of(Ramp.Yellow), blue = RMat.Of(Ramp.Blue), red = RMat.Of(Ramp.Red), stone = RMat.Of(Ramp.Stone),
                 slate = RMat.Of(Ramp.Slate), marble = RMat.Of(Ramp.Cream);
            switch (t.Kind)
            {
                case MallThing.Fountain:
                    {
                        double cu = w / 2, cv = v / 2;
                        s.Shadow(cu + 4, cv + 4, cu, cv);
                        // the great basin: a ring of stone round the water, a pillar with two bowls
                        for (int k = 0; k < 40; k++)
                        {
                            double a = k * Math.PI / 20, u = cu + Math.Cos(a) * (cu - 4), q = cv + Math.Sin(a) * (cv - 4);
                            s.Box(Smooth(Ramp.Cream, k % 2 == 0 ? 0 : -1), u - 4.4, u + 4.4, q - 3.6, q + 3.6, 0, 7);
                        }
                        s.Frustum(Smooth(Ramp.Water, 1), 'z', cu, cv, 1, 4.4, Math.Min(cu, cv) - 6, Math.Min(cu, cv) - 6, 24);
                        s.Frustum(marble, 'z', cu, cv, 0, 14, 7, 4.4, 12);
                        s.Frustum(marble, 'z', cu, cv, 14, 3, 7, 15, 16); s.Frustum(Smooth(Ramp.Water, 2), 'z', cu, cv, 17, 0.8, 13, 13, 16);
                        s.Frustum(marble, 'z', cu, cv, 17, 6, 3, 2.4, 10); s.Frustum(marble, 'z', cu, cv, 23, 2, 3, 7, 12); s.Sphere(gold, cu, cv, 27, 2);
                        break;
                    }
                case MallThing.Bench:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    foreach (double u in new[] { 2.0, w / 2 - 1, w - 4 }) s.Box(shade, u, u + 2, 1, v - 1, 0, 4.4);
                    for (double q = 0; q < v - 2; q += 4.4) s.Box(woodLight, 0, w, q, q + 3.6, 4.4, 6);
                    break;
                case MallThing.BenchBack:
                    foreach (double u in new[] { 2.0, w / 2 - 1, w - 4 }) s.Box(shade, u, u + 2, 0.4, v - 0.4, 0, 11);
                    s.Box(woodLight, 0, w, 0.2, v - 0.2, 7, 9.6); s.Box(woodLight, 0, w, 0.2, v - 0.2, 10.4, 13);
                    break;
                case MallThing.Stand:
                    {
                        Ramp[] cloth = { Ramp.Red, Ramp.Sea, Ramp.Green };
                        s.Shadow(w / 2 + 2, v / 2 + 2, w / 2, v / 2);
                        s.Box(wood, 2, w - 2, 2, v - 2, 0, 9); s.Box(RMat.Of(cloth[t.Seed % 3]), 0.5, w - 0.5, 0.5, v - 0.5, 9, 10.4);
                        for (double u = 3; u < w - 5; u += 5.4) for (double q = 3; q < v - 5; q += 5.4) s.Box(RMat.Of(Packet((int)u, (int)q, 398 + t.Seed)), u, u + 3.4, q, q + 3.4, 10.4, 12.4 + City.Hash((int)u, (int)q, 399) % 3);
                        foreach (double u in new[] { 1.0, w - 2.4 }) s.Box(steel, u, u + 1.4, 1, 2.4, 10.4, h);
                        s.Box(RMat.Of(cloth[t.Seed % 3]), -1, w + 1, -1, 5, h, h + 2); for (double u = 0; u < w; u += 8) s.Box(white, u, u + 4, -1.1, 5.1, h + 2, h + 2.5);
                        break;
                    }
                case MallThing.Cart:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 2, w / 2, v / 2);
                        foreach (double u in new[] { 5.0, w - 7 }) { s.Frustum(dark, 'v', u, 3.4, v - 3, 2, 3.4, 3.4, 12); s.Frustum(dark, 'v', u, 3.4, 1, 2, 3.4, 3.4, 12); }
                        s.Box(white, 1, w - 1, 2, v - 2, 4, 13); s.Box(RMat.Of(Ramp.Terra, 1), 1, w - 1, v - 2, v - 1.4, 6, 9);
                        for (int k = 0; k < 4; k++) { double u = 6 + k * 7.5; s.Frustum(steel, 'z', u, v / 2, 13, 0.8, 3, 3, 10); s.Sphere(RMat.Of(new[] { Ramp.Red, Ramp.Cream, Ramp.Green, Ramp.Wood }[k]), u, v / 2, 14, 2.4); }
                        s.Box(steel, w / 2 - 0.7, w / 2 + 0.7, 2, 3.4, 13, h);
                        for (int k = 0; k < 8; k++) { double a = k * Math.PI / 4, b = (k + 1) * Math.PI / 4; s.Hull(RMat.Of(k % 2 == 0 ? Ramp.Red : Ramp.White), w / 2, 3, h + 6, w / 2 + Math.Cos(a) * 16, 3 + Math.Sin(a) * 9, h, w / 2 + Math.Cos(b) * 16, 3 + Math.Sin(b) * 9, h, w / 2, 3, h + 4.4); }
                        break;
                    }
                case MallThing.Shelf:
                    {
                        bool frontV = w >= v;
                        double len = frontV ? w : v, deep = frontV ? v : w;
                        int trade = t.Seed % 14;
                        Action<RMat, double, double, double, double, double, double> box = delegate(RMat m, double a0, double a1, double d0, double d1, double z0, double z1)
                        {
                            if (frontV) s.Box(m, a0, a1, d0, d1, z0, z1); else s.Box(m, d0, d1, a0, a1, z0, z1);
                        };
                        Ramp tone = TradeColour(trade);
                        box(RMat.Of(tone, 1), 0, len, 0, 2, 0, h);
                        foreach (double a in new[] { 0.0, len / 2 - 0.8, len - 1.6 }) box(white, a, a + 1.6, 2, deep, 0, h);
                        for (int k = 0; k < 3; k++)
                        {
                            double z = 3 + k * 8.6;
                            box(trade == 2 || trade == 3 ? slate : white, 0, len, 2, deep, z - 1.2, z);
                            Goods(s, box, frontV, trade, 3, len / 2 - 1.4, deep, z, trade * 10 + k);
                            Goods(s, box, frontV, trade, len / 2 + 1.8, len - 2, deep, z, trade * 10 + k + 5);
                        }
                        box(RMat.Of(tone), -0.4, len + 0.4, 0, deep + 0.4, h - 1.2, h);
                        break;
                    }
                case MallThing.Partition:
                    s.Box(white, 0, w, 0, v, 0, h - 1.2); s.Box(slate, -0.3, w + 0.3, -0.3, v + 0.3, h - 1.2, h);
                    break;
                case MallThing.Display:
                    {
                        int trade = t.Seed % 100 % 14;
                        bool second = t.Seed >= 100;
                        s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                        s.Box(white, 1, w - 1, 1, v - 1, 0, 4); s.Box(RMat.Of(TradeColour(trade)), 0.4, w - 0.4, 0.4, v - 0.4, 4, 5);
                        if (trade == 0 || trade == 4 || trade == 10)
                        {
                            // a mannequin dressed for the window
                            RMat cloth = RMat.Of(Packet(t.Seed, 2, 401));
                            s.Box(steel, w / 2 - 0.6, w / 2 + 0.6, v / 2 - 0.6, v / 2 + 0.6, 5, 7);
                            s.Frustum(cloth, 'z', w / 2, v / 2, 7, 6.4, second ? 3.8 : 2.4, 2.8, 10);
                            s.Box(cloth, w / 2 - 3.6, w / 2 + 3.6, v / 2 - 0.9, v / 2 + 0.9, 11.4, 13.4);
                            s.Sphere(RMat.Of(Ramp.Cream, 1), w / 2, v / 2, 15.6, 2);
                        }
                        else
                        {
                            Action<RMat, double, double, double, double, double, double> box = delegate(RMat m, double a0, double a1, double d0, double d1, double z0, double z1) { s.Box(m, a0, a1, d0, d1, z0, z1); };
                            s.Box(white, 3, w - 3, 3, v - 3, 5, second ? 9 : 7);
                            Goods(s, box, true, trade, w / 2 - 3.4, w / 2 + 3.6, v / 2 + 2.6, second ? 9 : 7, t.Seed + 31);
                        }
                        break;
                    }
                case MallThing.ShopSign:
                    {
                        bool alongI = w > v;
                        double len = alongI ? w : v;
                        Ramp tone = TradeColour(t.Seed);
                        if (alongI) { s.Box(RMat.Of(tone, -1), 0, w, 0, v, t.Z0, h); s.Box(white, 1, w - 1, v, v + 0.3, t.Z0 + 0.6, t.Z0 + 1.6); }
                        else { s.Box(RMat.Of(tone, -1), 0, w, 0, v, t.Z0, h); s.Box(white, w, w + 0.3, 1, v - 1, t.Z0 + 0.6, t.Z0 + 1.6); }
                        Sprite sp = s.Render(true);
                        string name = Loc.T(TradeNames[t.Seed % TradeNames.Length]);
                        double half = PixelFont.Width(name);
                        if (alongI) FaceText(sp, name, len / 2 - half, v + 0.4, h - 1.6, 0xFFFFFF, 2, false);
                        else FaceText(sp, name, w + 0.4, len / 2 + half, h - 1.6, 0xFFFFFF, 2, true);
                        return sp;
                    }
                case MallThing.FoodCounter:
                    {
                        Ramp[] tones = { Ramp.Red, Ramp.Orange, Ramp.Green, Ramp.Slate, Ramp.Wood };
                        RMat paint = RMat.Of(tones[t.Seed % 5]), paintDark = RMat.Of(tones[t.Seed % 5], -1);
                        s.Shadow(w / 2, v / 2 + 3, w / 2, v / 2);
                        s.Box(paint, 0, w, 1, v - 1, 0, 10); for (double u = 3; u < w - 10; u += 14) s.Box(paintDark, u, u + 9, v - 1, v - 0.5, 1.6, 7.6);
                        s.Box(white, -0.6, w + 0.6, 0, v + 0.5, 10, 11.6);
                        for (double u = 5; u < w * 0.62; u += 7)
                        {
                            s.Box(steel, u - 0.6, u + 5.6, 3, v - 3, 11.6, 12.2);
                            int what = t.Seed;
                            for (double q = 4; q < v - 4; q += 3.2)
                                if (what == 0) s.Box(Smooth(Ramp.Wood, ((int)q) % 2 == 0 ? 0 : -1), u, u + 4.6, q, q + 2.2, 12.2, 13.6);
                                else if (what == 1) { s.Frustum(Smooth(Ramp.Sand), 'z', u + 2.4, q + 1, 12.2, 1, 2, 2, 10); s.Frustum(Smooth(Ramp.Wood, -1), 'z', u + 2.4, q + 1, 13.2, 0.8, 2.1, 2.1, 10); s.Frustum(Smooth(Ramp.Sand, 1), 'z', u + 2.4, q + 1, 14, 1.2, 2, 1, 10); }
                                else if (what == 2) { s.Frustum(Smooth(Ramp.Sand, 1), 'z', u + 2.4, q + 1, 12.2, 0.8, 2.4, 2.4, 12); s.Sphere(Smooth(Ramp.Red), u + 1.8, q + 0.8, 13.2, 0.7); s.Sphere(Smooth(Ramp.Leaf), u + 3.2, q + 1.4, 13.2, 0.6); }
                                else if (what == 3) { s.Box(Smooth(Ramp.Cream), u + 0.6, u + 4, q, q + 2.4, 12.2, 14); s.Sphere(Smooth(Ramp.Red), u + 2.3, q + 1.2, 14.6, 0.8); }
                                else { s.Sphere(Smooth(Ramp.Sand, -1), u + 2.4, q + 1, 13.4, 1.8); s.Box(Smooth(Ramp.Yellow, 1), u + 1.6, u + 3.2, q + 0.4, q + 1.6, 14.8, 15.6); }
                        }
                        s.Box(dark, w - 15, w - 6, 3, 8, 11.6, 15); s.Box(RMat.Lamp(0x9CE8C0), w - 13.6, w - 7.4, 8, 8.4, 12.6, 14);
                        for (int k = 0; k < 4; k++) s.Box(Smooth(Ramp.Red, k % 2 == 0 ? 0 : -1), w - 28, w - 19, 4, v - 4, 11.6 + k * 0.9, 12.5 + k * 0.9);
                        foreach (double u in new[] { 1.0, w * 0.64 }) s.Box(steel, u, u + 1, v - 1.8, v - 0.8, 11.6, 18);
                        s.Box(steel, 1, w * 0.64 + 1, v - 1.8, v - 0.8, 17.4, 18.2);
                        break;
                    }
                case MallThing.Kitchen:
                    {
                        s.Box(shade, 0, w, 0, v - 1, 0, 11); s.Box(steel, -0.4, w + 0.4, -0.4, v, 11, 12.2);
                        if (t.Seed == 0) { s.Frustum(dark, 'z', w * 0.25, v / 2, 12.2, 1.4, 4, 4, 10); s.Frustum(RMat.Of(Ramp.Wood), 'z', w * 0.25, v / 2, 13.6, 12, 4.4, 2.4, 12); s.Box(RMat.Lamp(0xFF8840), w * 0.25 - 6.4, w * 0.25 - 5.2, 2, v - 3, 14, 23); }
                        else if (t.Seed == 2) { s.Box(RMat.Of(Ramp.Brick), 6, 30, 0, v - 2, 12.2, 22); s.Box(RMat.Lamp(0xFFA040), 12, 24, v - 2, v - 1.6, 14, 18.4); }
                        else for (double u = 6; u < w * 0.5; u += 9) { s.Frustum(dark, 'z', u, v / 2, 12.2, 1, 3.4, 3.4, 10); s.Frustum(steel, 'z', u, v / 2, 13.2, 3.4, 3, 3.2, 10); }
                        for (double u = w * 0.58; u < w - 8; u += 8) { s.Box(white, u, u + 6, 2, v - 3, 12.2, 15.4); s.Box(Smooth(Packet((int)u, t.Seed, 402)), u + 1, u + 5, 3, v - 4, 15.4, 16.4); }
                        break;
                    }
                case MallThing.Table:
                    {
                        double m = w / 2, q = v / 2;
                        s.Shadow(m + 1, q + 1, m - 1, q - 1);
                        s.Frustum(shade, 'z', m, q, 0, 1, 4.4, 3.8, 10); s.Box(steel, m - 0.9, m + 0.9, q - 0.9, q + 0.9, 1, 8.8);
                        s.Frustum(RMat.Of(t.Seed % 3 == 0 ? Ramp.White : Ramp.Wood, 1), 'z', m, q, 8.8, 1.4, m - 0.6, m - 0.6, 16);
                        break;
                    }
                case MallThing.PlayFence:
                    {
                        bool alongU = t.Seed != 1;
                        double len = alongU ? w : v;
                        Action<RMat, double, double, double, double> bar = delegate(RMat m, double a0, double a1, double z0, double z1)
                        {
                            if (alongU) s.Box(m, a0, a1, 0.8, v - 0.8, z0, z1); else s.Box(m, 0.8, w - 0.8, a0, a1, z0, z1);
                        };
                        Ramp[] pickets = { Ramp.Red, Ramp.Yellow, Ramp.Blue, Ramp.Green };
                        int n = 0;
                        for (double a = 0; a < len - 2; a += 4.8, n++) bar(RMat.Of(pickets[n % 4]), a, a + 2.4, 0, h - (n % 2));
                        bar(white, 0, len, 4, 5.4);
                        break;
                    }
                case MallThing.Slide:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 2, w / 2, v / 2);
                        foreach (double q in new[] { 3.0, v - 4.4 }) { s.Box(blue, w - 5, w - 3.4, q, q + 1.4, 0, h); s.Box(blue, w - 12, w - 10.4, q, q + 1.4, 0, h - 5); }
                        for (double z = 3; z < h - 5; z += 3.4) s.Box(gold, w - 4.4, w - 3, 3, v - 3, z, z + 1);
                        s.Box(red, w - 13, w - 3, 3, v - 3, h - 6, h - 4.4);
                        s.Hull(RMat.Of(Ramp.Yellow), w - 13, 5, h - 6, 2, 5, 3, w - 13, v - 5, h - 6, 2, v - 5, 3, w - 13, 5, h - 4.4, 2, 5, 4.6, w - 13, v - 5, h - 4.4, 2, v - 5, 4.6);
                        foreach (double q in new[] { 4.0, v - 5.4 }) s.Hull(red, w - 13, q, h - 4.4, 2, q, 4.6, w - 13, q + 1.4, h - 4.4, 2, q + 1.4, 4.6, w - 13, q, h - 1.8, 2, q, 7, w - 13, q + 1.4, h - 1.8, 2, q + 1.4, 7);
                        break;
                    }
                case MallThing.BallPit:
                    {
                        s.Box(blue, 0, w, 0, 3, 0, h); s.Box(blue, 0, 3, 3, v, 0, h); s.Box(red, w - 3, w, 3, v, 0, h); s.Box(red, 3, w - 3, v - 3, v, 0, h);
                        int n = 0;
                        for (double q = 5; q < v - 4; q += 4) for (double u = 5; u < w - 4; u += 4, n++)
                            s.Sphere(Smooth(new[] { Ramp.Red, Ramp.Yellow, Ramp.Blue, Ramp.Green, Ramp.Orange }[City.Hash(n, 5, 403) % 5]), u + City.Hash(n, 1, 404) % 2, q, h - 2.4 + City.Hash(n, 2, 405) % 2, 2.2);
                        break;
                    }
                case MallThing.TicketBooth:
                    {
                        s.Shadow(w / 2, v / 2 + 3, w / 2 + 1, v / 2);
                        s.Box(RMat.Of(Ramp.Red, -1), 0, w, 1, v - 1, 0, 11); for (double u = 4; u < w - 4; u += 10) s.Box(gold, u, u + 2, v - 1, v - 0.6, 1, 10);
                        s.Box(woodDark, -0.6, w + 0.6, 0, v + 0.5, 11, 12.6);
                        foreach (double u in new[] { 0.4, w / 2 - 0.7, w - 1.8 }) s.Box(gold, u, u + 1.4, v - 2, v - 0.8, 12.6, h);
                        s.Box(gold, 0, w, v - 2, v - 0.8, h - 1.4, h);
                        foreach (double u in new[] { 10.0, w - 22 }) { s.Box(dark, u, u + 11, 3, 4.4, 14, 20); s.Box(RMat.Lamp(0xFFD890), u + 1, u + 10, 4.4, 4.7, 15, 19); }
                        Sprite sp = s.Render(true);
                        string label = Loc.T("COUNTER");
                        FaceText(sp, label, w / 2 - PixelFont.Width(label) / 2.0, v - 0.4, 8, 0xFFF4D0, 1, false);
                        return sp;
                    }
                case MallThing.Popcorn:
                    {
                        s.Shadow(w / 2, v / 2 + 3, w / 2 + 1, v / 2);
                        s.Box(white, 0, w, 1, v - 1, 0, 11); for (double u = 0; u < w - 4; u += 12) s.Box(red, u + 2, u + 8, v - 1, v - 0.6, 0, 11);
                        s.Box(gold, -0.6, w + 0.6, 0, v + 0.5, 11, 12.6);
                        // the machine: red posts, glass full of popcorn, a red roof
                        foreach (double u in new[] { 6.0, 28.0 }) s.Box(red, u, u + 1.4, 2, 3.4, 12.6, h - 2);
                        for (int n = 0; n < 60; n++) s.Sphere(Smooth(n % 3 == 0 ? Ramp.Cream : Ramp.Yellow, n % 3 == 0 ? 1 : 0), 9 + City.Hash(n, 1, 406) % 18, 5 + City.Hash(n, 2, 406) % 8, 13.6 + City.Hash(n, 3, 406) % 5, 1.3);
                        s.Box(red, 5, 31, 1, v - 4, h - 2, h);
                        for (int k = 0; k < 5; k++) { double u = 40 + k * 6.4; s.Frustum(RMat.Of(k % 2 == 0 ? Ramp.Red : Ramp.White), 'z', u, v / 2, 12.6, 4.4, 1.8, 2.6, 10); s.Sphere(Smooth(Ramp.Yellow, 1), u, v / 2, 17.4, 2); }
                        break;
                    }
                case MallThing.Arcade:
                    {
                        Ramp[] paint = { Ramp.Red, Ramp.Blue, Ramp.Green, Ramp.Orange, Ramp.Slate, Ramp.Sea, Ramp.Yellow };
                        RMat body = RMat.Of(paint[t.Seed % 7]);
                        s.Shadow(w / 2 + 2, v / 2 + 1, w / 2, v / 2);
                        s.Box(body, 0, w * 0.6, 1, v - 1, 0, h); s.Box(body, w * 0.6, w - 4, 1, v - 1, 0, 11);
                        s.Box(dark, w * 0.6, w * 0.6 + 0.4, 3, v - 3, 13, 23); s.Box(RMat.Lamp(new[] { 0x2A3A70, 0x1E5A4A, 0x5A2A5A }[t.Seed % 3]), w * 0.6 + 0.4, w * 0.6 + 0.8, 4, v - 4, 14, 22);
                        s.Box(dark, w * 0.6, w - 4, 2.4, v - 2.4, 11, 12); s.Box(red, w - 7, w - 6, 6, 7, 12, 14); s.Sphere(red, w - 6.5, 6.5, 14.6, 1); s.Sphere(Smooth(Ramp.Yellow), w - 6, 12, 12.6, 0.9); s.Sphere(Smooth(Ramp.Blue), w - 6, 15, 12.6, 0.9);
                        s.Box(RMat.Lamp(0xFFE070), w * 0.6, w * 0.6 + 0.4, 3, v - 3, h - 3.4, h - 1);
                        s.Box(dark, -0.3, w * 0.6 + 0.3, 0.7, v - 0.7, h, h + 1);
                        break;
                    }
                case MallThing.Claw:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 2, w / 2, v / 2);
                        s.Box(RMat.Of(Ramp.Sea), 0, w, 0, v, 0, 11); s.Box(gold, w / 2 - 3, w / 2 + 3, v, v + 0.4, 4, 7);
                        for (int n = 0; n < 24; n++) s.Sphere(Smooth(Packet(n, 7, 407)), 3 + City.Hash(n, 1, 408) % (int)(w - 6), 3 + City.Hash(n, 2, 408) % (int)(v - 6), 12 + City.Hash(n, 3, 408) % 3, 2);
                        foreach (double u in new[] { 0.0, w - 1.2 }) foreach (double q in new[] { 0.0, v - 1.2 }) s.Box(steel, u, u + 1.2, q, q + 1.2, 11, h - 3);
                        s.Box(RMat.Of(Ramp.Red), -0.5, w + 0.5, -0.5, v + 0.5, h - 3, h); s.Box(RMat.Lamp(0xFFE070), 2, w - 2, v + 0.5, v + 0.8, h - 2.2, h - 0.8);
                        break;
                    }
                case MallThing.Hockey:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 3, w / 2, v / 2);
                        foreach (double u in new[] { 3.0, w - 6 }) foreach (double q in new[] { 3.0, v - 6 }) s.Box(shade, u, u + 3, q, q + 3, 0, 6);
                        s.Box(blue, 0, w, 0, v, 6, 9);
                        s.Box(Smooth(Ramp.White), 2.4, w - 2.4, 2.4, v - 2.4, 9, 10);
                        s.Box(Smooth(Ramp.Red), w / 2 - 0.5, w / 2 + 0.5, 2.4, v - 2.4, 10, 10.2);
                        foreach (double u in new[] { 7.0, w - 7 }) { s.Frustum(RMat.Of(Ramp.Red), 'z', u, v / 2, 10, 1.4, 2.6, 2.6, 10); s.Frustum(RMat.Of(Ramp.Red, 1), 'z', u, v / 2, 11.4, 1.6, 1, 1, 8); }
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
