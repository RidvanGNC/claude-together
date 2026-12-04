// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>What the clothes of a person make of the parts of the body: the colour of each part (-1 is bare skin) and what else they need.</summary>
    sealed class Dressing
    {
        public int Thigh = -1, Shin = -1, Shoe = -1, Seat = -1, Body = -1, UpperArm = -1, ForeArm = -1;
        public double LegRoom = 1.0;                // wide trousers are thicker than the leg
        public bool HidesHair;                      // a scarf or a helmet
        public bool CoversCrown;                    // a cap or a hat: nothing of the hair stands up
    }

    /// <summary>The clothes hung on the joints: how they colour the body and which solids they add.</summary>
    static partial class FigureBuilder
    {
        const int Inner = 0xE8E8E4, Gold = 0xF0C850, Reflect = 0xF0F0D8, WorkShirt = 0x6C7890;

        static int Tint(int rgb, double f)
        {
            int r = (int)Math.Min(255, ((rgb >> 16) & 255) * f), g = (int)Math.Min(255, ((rgb >> 8) & 255) * f), b = (int)Math.Min(255, (rgb & 255) * f);
            return (r << 16) | (g << 8) | b;
        }

        static Dressing DressingOf(CharacterLook look)
        {
            Dressing d = new Dressing();
            int c = look.BottomColour;
            switch (look.Bottom)
            {
                case BottomKind.Trousers: case BottomKind.Jeans: case BottomKind.Track:
                    d.Seat = d.Thigh = d.Shin = c; d.LegRoom = 1.1; break;
                case BottomKind.Shorts: d.Seat = d.Thigh = c; d.LegRoom = 1.12; break;
                case BottomKind.Skirt: case BottomKind.LongSkirt: case BottomKind.Swim: d.Seat = c; break;
            }
            c = look.TopColour;
            switch (look.Top)
            {
                case TopKind.Tee: case TopKind.Striped: d.Body = d.UpperArm = c; break;
                case TopKind.Shirt: case TopKind.Sweater: case TopKind.Hoodie: case TopKind.Jacket: case TopKind.Coat: case TopKind.Uniform:
                    d.Body = d.UpperArm = d.ForeArm = c; break;
                case TopKind.Jersey: d.Body = c; break;
                case TopKind.HiVis: d.Body = c; d.UpperArm = d.ForeArm = WorkShirt; break;
                case TopKind.Apron: d.Body = d.UpperArm = Inner; break;
                case TopKind.Dress: d.Body = d.UpperArm = d.Seat = c; d.Thigh = d.Shin = -1; d.LegRoom = 1.0; break;
                case TopKind.Abaya: case TopKind.Robe: d.Body = d.UpperArm = d.ForeArm = d.Seat = d.Thigh = c; d.LegRoom = 1.0; break;
                case TopKind.Swimsuit: d.Body = d.Seat = c; d.Thigh = d.Shin = -1; d.LegRoom = 1.0; break;
            }
            switch (look.Shoes)
            {
                case ShoeKind.Sneakers: case ShoeKind.Formal: case ShoeKind.Boots: case ShoeKind.Socks: d.Shoe = look.ShoeColour; break;
            }
            d.HidesHair = look.Head == HeadGear.Headscarf || look.Head == HeadGear.Helmet;
            d.CoversCrown = look.Head == HeadGear.ChefHat || look.Head == HeadGear.Turban || look.Head == HeadGear.Cap || look.Head == HeadGear.Beanie || look.Head == HeadGear.Hat || look.Head == HeadGear.HardHat || look.Head == HeadGear.PeakCap;
            return d;
        }

        // a flat thing on the front (side 1) or the back (-1) of the trunk, between two parts of the way from the waist to the shoulders
        static void OnTrunk(Figure f, BodyShape b, Skeleton k, string part, int rgb, int side, double from, double to, double v, double halfWide, double thick)
        {
            P3 waist = k.Pelvis + (k.Chest - k.Pelvis) * 0.38, up = k.Chest - waist;
            P3 low = waist + up * from, high = waist + up * to;
            double u = side * b.Depth * 1.02;
            f.Slab(part, rgb, low + new P3(u, v, 0), thick, halfWide, high + new P3(u, v, 0), thick, halfWide);
        }

        // a ring round the trunk at a part of the way from the waist to the shoulders
        static void Band(Figure f, BodyShape b, Skeleton k, string part, int rgb, double at, double high, double wide)
        {
            P3 waist = k.Pelvis + (k.Chest - k.Pelvis) * 0.38, m = waist + (k.Chest - waist) * at;
            double w = (b.Waist + (b.Shoulder - b.Waist) * Math.Max(0, Math.Min(1, at))) * wide;
            f.Slab(part, rgb, m, b.Depth * 1.1, w, m + new P3(0, 0, high), b.Depth * 1.1, w);
        }

        // a skirt or the tail of a coat: from the waist down along each leg to a part of the way from hip to ankle (1 is the knee, 2 the ankle)
        static void Skirt(Figure f, BodyShape b, Skeleton k, string part, int rgb, double reach, double flare)
        {
            if (k.InWater) return;
            bool was = f.OnLegs;
            f.OnLegs = true;                                    // a skirt stays with the legs when the upper body is tipped
            P3 waist = k.Pelvis + (k.Chest - k.Pelvis) * 0.36;
            List<double> p = new List<double>();
            double[][] ring = { new[] { 1, 0.55 }, new[] { 0.55, 1 }, new[] { -0.55, 1 }, new[] { -1, 0.55 }, new[] { -1, -0.55 }, new[] { -0.55, -1 }, new[] { 0.55, -1 }, new[] { 1, -0.55 } };
            foreach (double[] c in ring) { p.Add(waist.U + c[0] * b.Depth * 1.08); p.Add(waist.V + c[1] * b.Waist * 1.1); p.Add(waist.Z); }
            for (int s = 0; s < 2; s++)
            {
                double side = s == 0 ? -1 : 1;
                P3 end = reach <= 1 ? k.Hip[s] + (k.Knee[s] - k.Hip[s]) * reach : k.Knee[s] + (k.Ankle[s] - k.Knee[s]) * (reach - 1);
                if (reach > 1)
                {
                    Corners(p, k.Knee[s], b.Leg * 1.2, side, b.Hip * 0.32);
                    end.U = k.Knee[s].U + (end.U - k.Knee[s].U) * 0.45;          // long cloth hangs: it does not spread as far as the feet of a long step
                }
                Corners(p, end, b.Leg * 1.15 * flare, side, b.Hip * (flare - 0.75));
                Corners(p, k.Hip[s], b.Depth * 0.95, side, b.Hip * 0.35);
            }
            f.Hull(part, rgb, p.ToArray());
            f.OnLegs = was;
        }

        static void Corners(List<double> p, P3 at, double r, double side, double outward)
        {
            double v = at.V + side * outward;
            p.Add(at.U + r); p.Add(v); p.Add(at.Z);
            p.Add(at.U - r); p.Add(v); p.Add(at.Z);
            p.Add(at.U); p.Add(v + side * r); p.Add(at.Z);
            p.Add(at.U); p.Add(v - side * r); p.Add(at.Z);
        }

        static void WearTop(Figure f, BodyShape b, Skeleton k, CharacterLook look)
        {
            int c = look.TopColour;
            switch (look.Top)
            {
                case TopKind.Shirt:
                    OnTrunk(f, b, k, "placket", Tint(c, c > 0xC00000 ? 0.8 : 1.35), 1, 0.05, 0.95, 0, 0.2, 0.12);
                    Band(f, b, k, "collar", Tint(c, 1.18), 0.93, 0.35, 0.62);
                    break;
                case TopKind.Sweater:
                    Band(f, b, k, "collar", Tint(c, 0.72), 0.9, 0.35, 0.66);
                    Band(f, b, k, "hem", Tint(c, 0.72), 0.02, 0.45, 1.06);
                    break;
                case TopKind.Hoodie:
                    f.Ball("hood", Tint(c, 0.82), k.Chest + new P3(-b.Depth * 1.0, 0, 0.1), b.Head * 0.58);
                    OnTrunk(f, b, k, "pocket", Tint(c, 0.74), 1, 0.05, 0.35, 0, b.Waist * 0.62, 0.15);
                    break;
                case TopKind.Jacket:
                    OnTrunk(f, b, k, "shirtfront", Inner, 1, 0.12, 0.96, 0, 0.42, 0.14);
                    break;
                case TopKind.Coat:
                    OnTrunk(f, b, k, "placket", Tint(c, 0.62), 1, 0.0, 0.92, 0, 0.18, 0.13);
                    Skirt(f, b, k, "coattail", c, 0.72, 1.0);
                    Band(f, b, k, "belt", Tint(c, 0.7), 0.04, 0.4, 1.12);
                    break;
                case TopKind.Jersey:
                    OnTrunk(f, b, k, "number", Reflect, 1, 0.3, 0.68, 0, 0.45, 0.14);
                    OnTrunk(f, b, k, "number", Reflect, -1, 0.3, 0.72, 0, 0.55, 0.14);
                    break;
                case TopKind.Uniform:
                    Band(f, b, k, "belt", 0x26262E, 0.0, 0.45, 1.1);
                    f.Ball("badge", Gold, k.Pelvis + (k.Chest - k.Pelvis) * 0.74 + new P3(b.Depth * 1.0, -b.Shoulder * 0.45, 0), 0.42);
                    for (int s = -1; s <= 1; s += 2) f.Ball("epaulette", look.Trim >= 0 ? look.Trim : Tint(c, 0.65), k.Chest + new P3(0, s * b.Shoulder * 0.78, 0.1), 0.45);
                    break;
                case TopKind.HiVis:
                    Band(f, b, k, "stripe", Reflect, 0.3, 0.5, 1.07);
                    break;
                case TopKind.Apron:
                {
                    P3 chest = k.Pelvis + (k.Chest - k.Pelvis) * 0.7, knees = (k.Knee[0] + k.Knee[1]) * 0.5;
                    double u = b.Depth * 1.08;
                    f.Slab("apron", c, k.Pelvis + new P3(u, 0, -0.2), 0.22, b.Hip * 0.88, chest + new P3(u, 0, 0), 0.22, b.Waist * 0.72);
                    f.OnLegs = true;
                    f.Slab("apron", c, knees + new P3(b.Leg * 1.15, 0, 0.25), 0.2, b.Hip * 0.9, k.Pelvis + new P3(u, 0, 0), 0.22, b.Hip * 0.88);
                    f.OnLegs = false;
                    break;
                }
                case TopKind.Dress:
                    Skirt(f, b, k, "skirt", c, 0.98, 1.3);
                    Band(f, b, k, "sash", Tint(c, 0.7), 0.04, 0.35, 1.08);
                    break;
                case TopKind.Striped:
                    for (int s = -1; s <= 1; s++)
                        foreach (int side in new[] { -1, 1 }) OnTrunk(f, b, k, "bar", 0x22242C, side, 0.05, 0.92, s * b.Waist * 0.62, 0.22, 0.12);
                    break;
                case TopKind.Robe:
                    Skirt(f, b, k, "gown", c, 1.86, 1.1);
                    OnTrunk(f, b, k, "seam", Tint(c, 1.5), 1, 0.0, 0.92, 0, 0.16, 0.12);
                    break;
                case TopKind.Abaya:
                    Skirt(f, b, k, "gown", c, 1.9, 1.12);
                    OnTrunk(f, b, k, "seam", Tint(c, 1.4), 1, 0.0, 0.9, 0, 0.14, 0.12);
                    break;
            }
        }

        static void WearBottom(Figure f, BodyShape b, Skeleton k, CharacterLook look)
        {
            if (look.Top == TopKind.Dress || look.Top == TopKind.Abaya || look.Top == TopKind.Robe || look.Top == TopKind.Swimsuit) return;
            int c = look.BottomColour;
            switch (look.Bottom)
            {
                case BottomKind.Skirt: Skirt(f, b, k, "skirt", c, 0.9, 1.28); break;
                case BottomKind.LongSkirt: Skirt(f, b, k, "skirt", c, 1.82, 1.14); break;
                case BottomKind.Track:
                    for (int s = 0; s < 2; s++)
                    {
                        P3 off = new P3(0, (s == 0 ? -1 : 1) * b.Leg * 0.82, 0);
                        f.Limb("stripe", Reflect, k.Hip[s] + off, k.Knee[s] + off, 0.32, 0.32);
                        f.Limb("stripe", Reflect, k.Knee[s] + off, k.Ankle[s] + off * 0.9, 0.32, 0.3);
                    }
                    break;
                case BottomKind.Jeans:
                    for (int s = 0; s < 2; s++) f.Ball("cuff", Tint(c, 1.35), k.Ankle[s] + new P3(0, 0, 0.35), b.Leg * 0.86);
                    break;
                case BottomKind.Trousers:
                    Band(f, b, k, "belt", Tint(c, 0.55), -0.05, 0.3, 1.04);
                    break;
            }
        }

        static void WearShoes(Figure f, BodyShape b, Skeleton k, CharacterLook look)
        {
            int c = look.ShoeColour;
            for (int s = 0; s < 2; s++)
            {
                P3 a = k.Ankle[s];
                double low = a.Z - b.Foot;
                if (look.Shoes == ShoeKind.Sneakers) f.Slab("sole", Wardrobe.White, new P3(a.U + 0.36, a.V, low), b.Leg * 1.45, b.Leg * 1.0, new P3(a.U + 0.36, a.V, low + 0.28), b.Leg * 1.4, b.Leg * 0.98);
                else if (look.Shoes == ShoeKind.Sandals)
                {
                    f.Slab("sole", Wardrobe.Brown, new P3(a.U + 0.36, a.V, low), b.Leg * 1.45, b.Leg * 1.02, new P3(a.U + 0.36, a.V, low + 0.3), b.Leg * 1.4, b.Leg);
                    f.Ball("strap", c, new P3(a.U + 0.55, a.V, low + b.Foot * 0.85), b.Leg * 0.62);
                }
                else if (look.Shoes == ShoeKind.Boots) f.Limb("boot", c, a, a + (k.Knee[s] - a) * 0.5, b.Leg * 1.06, b.Leg * 1.08);
            }
        }

        static void WearHead(Figure f, BodyShape b, Skeleton k, CharacterLook look)
        {
            P3 h = k.Head;
            double r = b.Head;
            int c = look.HeadColour;
            switch (look.Head)
            {
                case HeadGear.Cap:
                    f.Ball("cap", c, h + new P3(-r * 0.08, 0, r * 0.32), r * 1.07).Under = h.Z + r * 0.6;
                    f.Slab("brim", Tint(c, 0.8), h + new P3(r * 0.96, 0, r * 0.64), r * 0.38, r * 0.6, h + new P3(r * 0.92, 0, r * 0.82), r * 0.34, r * 0.56);
                    break;
                case HeadGear.Beanie:
                    f.Ball("beanie", c, h + new P3(-r * 0.14, 0, r * 0.26), r * 1.1).Under = h.Z + r * 0.48;
                    f.Ball("bobble", Tint(c, 1.45), h + new P3(-r * 0.2, 0, r * 1.42), r * 0.34);
                    break;
                case HeadGear.Hat:
                    f.Slab("brim", c, h + new P3(-r * 0.08, 0, r * 0.72), r * 1.18, r * 1.22, h + new P3(-r * 0.08, 0, r * 0.85), r * 1.16, r * 1.2);
                    f.Slab("crown", c, h + new P3(-r * 0.1, 0, r * 0.82), r * 0.84, r * 0.86, h + new P3(-r * 0.12, 0, r * 1.52), r * 0.66, r * 0.68);
                    f.Slab("hatband", Tint(c, 0.55), h + new P3(-r * 0.1, 0, r * 0.84), r * 0.87, r * 0.89, h + new P3(-r * 0.1, 0, r * 1.04), r * 0.84, r * 0.86);
                    break;
                case HeadGear.Headphones:
                {
                    P3 top = h + new P3(0, 0, r * 1.1);
                    for (int s = -1; s <= 1; s += 2)
                    {
                        P3 ear = h + new P3(-r * 0.08, s * r * 0.86, -r * 0.05);
                        f.Ball("earcup", c, ear, r * 0.4);
                        f.Limb("headband", c, ear + new P3(0, s * 0.08, r * 0.3), h + new P3(-r * 0.08, s * r * 0.62, r * 0.84), 0.28, 0.28);
                        f.Limb("headband", c, h + new P3(-r * 0.08, s * r * 0.62, r * 0.84), top, 0.28, 0.28);
                    }
                    break;
                }
                case HeadGear.Headscarf:
                    f.Ball("scarf", c, h + new P3(-r * 0.3, 0, r * 0.08), r * 1.14);
                    f.Ball("scarf", c, h + new P3(r * 0.04, 0, r * 0.36), r * 0.95).Under = h.Z + r * 0.62;
                    f.Slab("drape", Tint(c, 0.9), k.Chest + new P3(-0.2, 0, -b.Torso * 0.22), b.Depth * 1.1, b.Shoulder * 0.9, h + new P3(-r * 0.45, 0, -r * 0.72), r * 0.64, r * 0.92);
                    break;
                case HeadGear.ChefHat:
                    f.Slab("chefhat", c, h + new P3(-r * 0.08, 0, r * 0.7), r * 0.78, r * 0.8, h + new P3(-r * 0.08, 0, r * 1.3), r * 0.74, r * 0.76);
                    f.Ball("chefhat", c, h + new P3(-r * 0.1, 0, r * 1.45), r * 0.86);
                    break;
                case HeadGear.Turban:
                    f.Ball("turban", c, h + new P3(-r * 0.14, 0, r * 0.42), r * 1.1).Under = h.Z + r * 0.58;
                    f.Slab("turban", Tint(c, 0.86), h + new P3(-r * 0.12, 0, r * 0.62), r * 1.1, r * 1.14, h + new P3(-r * 0.12, 0, r * 0.88), r * 1.06, r * 1.1);
                    f.Ball("crown", 0xB89A4A, h + new P3(-r * 0.2, 0, r * 1.35), r * 0.5);
                    break;
                case HeadGear.Taqiyah:
                    f.Ball("taqiyah", c, h + new P3(-r * 0.08, 0, r * 0.2), r * 1.03).Under = h.Z + r * 0.68;
                    break;
                case HeadGear.HardHat:
                    f.Ball("hardhat", c, h + new P3(-r * 0.1, 0, r * 0.32), r * 1.1).Under = h.Z + r * 0.64;
                    f.Slab("brim", c, h + new P3(-r * 0.04, 0, r * 0.6), r * 1.22, r * 1.16, h + new P3(-r * 0.06, 0, r * 0.76), r * 1.18, r * 1.12);
                    break;
                case HeadGear.Helmet:
                    f.Ball("helmet", c, h + new P3(-r * 0.18, 0, r * 0.22), r * 1.18).Under = h.Z + r * 0.42;
                    f.Ball("helmet", c, h + new P3(-r * 0.34, 0, 0), r * 1.05).Under = h.Z - r * 0.35;
                    break;
                case HeadGear.PeakCap:
                    f.Slab("peakcap", c, h + new P3(-r * 0.12, 0, r * 0.7), r * 0.9, r * 0.94, h + new P3(-r * 0.06, 0, r * 1.32), r * 1.06, r * 1.1);
                    f.Slab("visor", 0x1E1E24, h + new P3(r * 0.9, 0, r * 0.66), r * 0.32, r * 0.62, h + new P3(r * 0.86, 0, r * 0.8), r * 0.3, r * 0.58);
                    f.Ball("badge", Gold, h + new P3(r * 0.9, 0, r * 1.06), r * 0.2);
                    break;
            }
        }
    }
}
