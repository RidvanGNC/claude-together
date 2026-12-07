// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // Beds, the cot and the bedside table (the sizes, parts and places are in Homes/Model/HomePieces.Beds.cs). Painters work in
    // centimetres in the frame of the piece; see WorldArt.HomeKit.cs. The cached picture of a piece depends on Seed % 16 only, so nothing here looks at more of it.
    static partial class WorldArt
    {
        static void PaintBeds(HomeBrush b)
        {
            if (b.Piece.Kind == HomeThing.Nightstand) { BedsideTable(b); return; }
            if (b.Piece.Kind == HomeThing.Crib) { BedCot(b); return; }
            if (b.Piece.Kind == HomeThing.BunkBed) { BedBunk(b); return; }
            if (b.Piece.Kind == HomeThing.KidBed) { BedForChild(b); return; }
            BedGrownUp(b);
        }

        // ---------- the double and the single bed ----------

        static void BedGrownUp(HomeBrush b)
        {
            double top = b.Piece.Kind == HomeThing.Bed ? 52 : 50;
            double pelvis = b.Piece.Places[0].V, from = pelvis - 54;
            int look = b.Style % 6, pattern = BedPattern(b);
            if (b.Is("headboard")) { BedHead(b, look); return; }
            if (b.Is("footboard")) { BedFoot(b, look, top, pattern); return; }
            if (b.Is("frame"))
            {
                b.Shadow();
                BedBase(b, look, 10, b.D - 8);
                BedMattress(b, 3, b.W - 3, 10, b.D - 8, 34, top);
                for (int k = 0; k < b.Piece.Places.Count; k++)
                    BedPillowAt(b, b.Piece.Places[k].U, 24, top, b.Piece.Places.Count > 1 ? 76 : 74, (b.State & (1 << k)) != 0, look == 0 || look == 2 || look == 4, pattern);
                return;
            }
            List<double> lying = new List<double>();
            for (int k = 0; k < b.Piece.Places.Count; k++) if ((b.State & (1 << k)) != 0) lying.Add(b.Piece.Places[k].U);
            BedBlanket(b, top, from, b.D - 8, 0, b.W, lying, pelvis, pattern, 16);
        }

        static int BedPattern(HomeBrush b) { int s = b.Seed % 16; return (s + s / 6) % 6; }

        // the cloth of the blanket at a place: plain with a band, stripes, a stitched satin quilt, plaid, patchwork or small flowers
        static RMat BedCloth(HomeBrush b, int pattern, double u, double v, double u0, double u1, double from, double to)
        {
            Ramp main = b.Colors.Fabric, second = b.Colors.Accent;
            if (second == main) second = Ramp.White;
            switch (pattern)
            {
                case 1:
                    {
                        double s = (v - from - 20) % 30;
                        if (s < 0) s += 30;
                        return s < 7 ? RMat.Of(second) : s < 19 ? RMat.Of(main) : RMat.Of(main, -1);
                    }
                case 2:
                    if (u < u0 + 17 || u > u1 - 17 || v > to - 24) return RMat.Of(second);
                    if (u < u0 + 23 || u > u1 - 23 || v > to - 30) return RMat.Of(main, -1);
                    return RMat.Of(main);
                case 3:
                    {
                        double a = (u - u0) % 36, c = (v - from) % 36;
                        if ((a >= 22 && a < 29) || (c >= 22 && c < 29)) return RMat.Of(second);
                        return a < 13 || c < 13 ? RMat.Of(main, -1) : RMat.Of(main);
                    }
                case 4:
                    {
                        int a = (int)Math.Floor((u - u0) / 25), c = (int)Math.Floor((v - from - 18) / 25);
                        int pick = (((a * 5 + c * 3 + a * c * 3 + c * c + b.Seed % 16) % 4) + 4) % 4;
                        return pick == 0 ? RMat.Of(main) : pick == 1 ? RMat.Of(second) : pick == 2 ? RMat.Of(Ramp.Cream) : RMat.Of(main, -1);
                    }
                default:
                    if (pattern == 0 && v > to - 58 && v < to - 44) return RMat.Of(second);
                    return RMat.Of(main);
            }
        }

        static double BedLine(double x, double[] at, double[] val)
        {
            if (x <= at[0]) return val[0];
            for (int k = 1; k < at.Length; k++)
                if (x <= at[k]) return val[k - 1] + (val[k] - val[k - 1]) * (x - at[k - 1]) / (at[k] - at[k - 1]);
            return val[val.Length - 1];
        }

        static void BedBreak(List<double> list, double x, double lo, double hi) { if (x > lo + 1 && x < hi - 1) list.Add(x); }

        static List<double> BedSorted(List<double> list, double lo, double hi)
        {
            list.Add(lo); list.Add(hi);
            list.Sort();
            List<double> r = new List<double>();
            foreach (double x in list) if (r.Count == 0 || x - r[r.Count - 1] > 1.5) r.Add(x);
            r[r.Count - 1] = hi;
            return r;
        }

        // The blanket from the turned back sheet at 'from' to 'to', between u0 and u1 (it hangs down 'hang' cm at both long sides). Where somebody lies (their middle
        // across the bed in 'lying', their pelvis at 'pelvis' along it) it rises over shoulders, hips, knees and feet; empty it is smooth.
        static void BedBlanket(HomeBrush b, double top, double from, double to, double u0, double u1, List<double> lying, double pelvis, int pattern, double hang, bool small = false)
        {
            double flat = top + 7, rise = 33;
            double[] alongAt = { from, pelvis - 42, pelvis + 8, pelvis + 32, pelvis + 50, pelvis + 63, pelvis + 74, pelvis + 86 };
            double[] alongIs = { 0.58, 1.0, 1.0, 0.7, 0.66, 0.9, 0.5, 0.0 };
            double[] acrossAt = { 0, 30, 42, 56 };
            double[] acrossIs = { 1.0, 0.94, 0.7, 0.0 };
            Func<double, double, double> height = delegate(double u, double v)
            {
                double h = flat;
                foreach (double c in lying)
                {
                    double a = BedLine(Math.Abs(u - c), acrossAt, acrossIs), l = BedLine(v, alongAt, alongIs);
                    h = Math.Max(h, flat + rise * Math.Min(a, l));
                }
                if (u <= u0 + 0.5 || u >= u1 - 0.5) h = Math.Min(h, flat - 4) ;
                return h;
            };
            List<double> us = new List<double>(), vs = new List<double>();
            BedBreak(us, u0 + 4, u0, u1); BedBreak(us, u1 - 4, u0, u1);
            foreach (double c in lying)
                foreach (double d in new[] { -56.0, -42.0, -30.0, -15.0, 0.0, 15.0, 30.0, 42.0, 56.0 }) BedBreak(us, c + d, u0 + 4, u1 - 4);
            if (pattern == 2) foreach (double d in new[] { 17.0, 23.0 }) { BedBreak(us, u0 + d, u0, u1); BedBreak(us, u1 - d, u0, u1); BedBreak(vs, to - d - 7, from, to); }
            if (pattern == 3) for (double d = u0; d < u1; d += 36) { BedBreak(us, d, u0, u1); BedBreak(us, d + 13, u0, u1); BedBreak(us, d + 22, u0, u1); BedBreak(us, d + 29, u0, u1); }
            if (pattern == 4) for (double d = u0 + 25; d < u1; d += 25) BedBreak(us, d, u0, u1);
            if (pattern == 0) { BedBreak(vs, to - 58, from, to); BedBreak(vs, to - 44, from, to); }
            if (pattern == 1) for (double d = from + 20; d < to; d += 30) { BedBreak(vs, d, from, to); BedBreak(vs, d + 7, from, to); BedBreak(vs, d + 19, from, to); }
            if (pattern == 3) for (double d = from; d < to; d += 36) { BedBreak(vs, d, from, to); BedBreak(vs, d + 13, from, to); BedBreak(vs, d + 22, from, to); BedBreak(vs, d + 29, from, to); }
            if (pattern == 4) for (double d = from + 18; d < to; d += 25) BedBreak(vs, d, from, to);
            BedBreak(vs, from + 14, from, to); BedBreak(vs, from + 19, from, to);
            if (lying.Count > 0) foreach (double a in alongAt) BedBreak(vs, a, from + 19, to);
            us = BedSorted(us, u0, u1); vs = BedSorted(vs, from, to);

            for (int i = 0; i + 1 < us.Count; i++)
                for (int j = 0; j + 1 < vs.Count; j++)
                {
                    double a = us[i], c = us[i + 1], d = vs[j], e = vs[j + 1], mu = (a + c) / 2, mv = (d + e) / 2;
                    bool side = mu < u0 + 4 || mu > u1 - 4;
                    double low = side ? top - hang : top - 2;
                    double lift = mv < from + 14 ? 3 : 0;                            // the sheet turned back over the blanket
                    RMat m = mv < from + 14 ? b.Of(Ramp.White) : mv < from + 19 ? b.Of(b.Colors.Fabric, -2) : BedCloth(b, pattern, mu, mv, u0, u1, from, to);
                    if (lying.Count > 0)
                    {
                        // the shape under the blanket: its top stays in the light, the right flank and the flat cloth round it are a tone darker
                        double fall = height(c, mv) - height(a, mv), rest = (height(mu, mv) - flat) / rise;
                        if (rest < 0.3 || fall < -5) m.Bias -= 1;
                    }
                    b.Hull(m, a, d, low, c, d, low, a, e, low, c, e, low,
                              a, d, height(a, d) + lift, c, d, height(c, d) + lift, a, e, height(a, e) + lift, c, e, height(c, e) + lift);
                }

            // The sleeper is drawn before the blanket. Where the head is nearer to the viewer than the cloth, the cloth is left out, so the face stays on top.
            foreach (double c in lying)
                foreach (double v in small ? new[] { pelvis - 82, pelvis - 74, pelvis - 62 } : new[] { pelvis - 82, pelvis - 74 })
                    b.Ball(RMat.Cut(), c, v, top + 17, 28);

            Ramp main = b.Colors.Fabric;
            // the stitched edge of the sheet
            for (double u = u0 + 7; u < u1 - 4; u += 7) b.Dot(Pal.C(Ramp.White, 1), u, from + 10, height(u, from + 10) + 3.5);
            if (pattern == 2)
            {
                // diamonds stitched into the satin and a medallion in the middle of each place
                int row = 0;
                for (double v = from + 32; v < to - 34; v += 19, row++)
                    for (double u = u0 + 32 + (row % 2) * 17; u < u1 - 28; u += 34)
                    {
                        // a small cross of stitches where the seams of the diamonds meet
                        b.Dot(Pal.C(main, 1), u, v, height(u, v) + 0.6);
                        b.Dot(Pal.C(main, 2), u - 7, v, height(u - 7, v) + 0.6); b.Dot(Pal.C(main, 2), u + 7, v, height(u + 7, v) + 0.6);
                        b.Dot(Pal.C(main, 2), u, v - 7, height(u, v - 7) + 0.6); b.Dot(Pal.C(main, 2), u, v + 7, height(u, v + 7) + 0.6);
                    }
                double mid = (from + to) / 2 + 4;
                if (lying.Count == 0)
                    foreach (double[] k in new[] { new[] { 0.0, 0 }, new[] { -9.0, 0 }, new[] { 9.0, 0 }, new[] { 0.0, -9 }, new[] { 0.0, 9 }, new[] { -5.0, -5 }, new[] { 5.0, -5 }, new[] { -5.0, 5 }, new[] { 5.0, 5 } })
                        b.Dot(Pal.C(b.Colors.Accent == main ? Ramp.White : b.Colors.Accent, 3), (u0 + u1) / 2 + k[0], mid + k[1], height((u0 + u1) / 2 + k[0], mid + k[1]) + 0.8);
            }
            if (pattern == 5)
            {
                int n = 0;
                for (double v = from + 36; v < to - 10; v += 31)
                {
                    n++;
                    for (double u = u0 + 16 + (n % 2) * 18; u < u1 - 12; u += 37)
                    {
                        double z = height(u, v) + 0.8;
                        b.Dot(Pal.C(Ramp.White, 3), u - 6, v, z); b.Dot(Pal.C(Ramp.White, 3), u + 6, v, z);
                        b.Dot(Pal.C(Ramp.White, 3), u, v - 6, z); b.Dot(Pal.C(Ramp.White, 3), u, v + 6, z);
                        b.Dot(Pal.C(Ramp.Yellow, 2), u, v, z);
                        b.Dot(Pal.C(Ramp.Leaf, 3), u + 11, v + 9, height(u + 11, v + 9) + 0.8); b.Dot(Pal.C(Ramp.Leaf, 2), u + 15, v + 12, height(u + 15, v + 12) + 0.8);
                    }
                }
            }
            // the hem of what hangs down the sides
            for (double v = from + 4; v < to; v += 6.5)
            {
                b.Dot(Pal.C(main, 0), u1 + 0.3, v, top - hang + 3);
                b.Dot(Pal.C(main, 0), u0 - 0.3, v, top - hang + 3);
            }
            foreach (double c in lying)
            {
                // the long fold at each side of the sleeper, in shadow, and a few creases running out of it
                for (double v = from + 22; v < pelvis + 74; v += 5)
                {
                    double r = c + 43 + (v > pelvis + 20 ? -6 : 0);
                    b.Dot(Pal.C(main, 1), r, v, height(r, v) + 0.8);
                    if (v > pelvis - 20 && v < pelvis + 40) { double l = c - 43; b.Dot(Pal.C(main, 1), l, v, height(l, v) + 0.8); }
                }
                for (int k = 0; k < 6; k++)
                {
                    double u = c + 43 + k * 3, v = pelvis - 10 + k * 5;
                    if (u < u1 - 4) b.Dot(Pal.C(main, 1), u, v, height(u, v) + 0.8);
                    u = c - 43 - k * 3; v = pelvis + 30 + k * 4;
                    if (u > u0 + 4 && v < to) b.Dot(Pal.C(main, 1), u, v, height(u, v) + 0.8);
                }
                // the crest of the rise catches the light
                for (double v = pelvis - 30; v < pelvis + 30; v += 6) b.Dot(Pal.Light(Pal.C(main, 3), 0.3), c - 6, v, height(c - 6, v) + 0.8);
            }
            if (pattern == 0 && lying.Count == 0)
            {
                // a throw folded across the foot, with fringes at both ends
                Ramp t = b.Colors.Accent == main ? Ramp.Cream : b.Colors.Accent;
                b.Hull(b.Of(t, -1), u0, to - 40, flat - 1, u1, to - 40, flat - 1, u0, to - 14, flat - 1, u1, to - 14, flat - 1, u0 + 1, to - 38, flat + 5, u1 - 1, to - 38, flat + 5, u0 + 1, to - 16, flat + 5, u1 - 1, to - 16, flat + 5);
                b.Box(b.Of(t, -1), u1 - 3, u1 + 0.5, to - 40, to - 14, top - 10, flat);
                b.Box(b.Of(t, -1), u0 - 0.5, u0 + 3, to - 40, to - 14, top - 10, flat);
                b.Box(b.Of(Ramp.White, -1), u0 + 1, u1 - 1, to - 28, to - 22, flat + 5, flat + 6.5);
                for (double v = to - 38; v < to - 14; v += 7) { b.Dot(Pal.C(t, 2), u1 + 0.6, v, top - 14); b.Dot(Pal.C(t, 2), u0 - 0.6, v, top - 14); }
            }
        }

        // a mattress with rounded edges and a seam round it
        static void BedMattress(HomeBrush b, double u0, double u1, double v0, double v1, double z0, double top)
        {
            b.Box(b.Of(Ramp.White, -1), u0, u1, v0, v1, z0, top - 5);
            b.Hull(b.Of(Ramp.White), u0, v0, top - 5, u1, v0, top - 5, u0, v1, top - 5, u1, v1, top - 5, u0 + 3, v0, top, u1 - 3, v0, top, u0 + 3, v1 - 3, top, u1 - 3, v1 - 3, top);
            for (double v = v0 + 3; v < v1; v += 4)
            {
                b.Dot(Pal.C(Ramp.Stone, 2), u1 + 0.3, v, top - 8);
                b.Dot(Pal.C(Ramp.Stone, 2), u0 - 0.3, v, top - 8);
            }
        }

        // a soft cushion with its corners cut: wide in the middle of its height, narrower below and above
        static void BedSoft(HomeBrush b, RMat m, double u0, double u1, double v0, double v1, double z, double high)
        {
            List<double> p = new List<double>();
            double[][] layers = { new[] { 3.0, z }, new[] { 0.0, z + high * 0.5 }, new[] { 6.0, z + high } };
            foreach (double[] l in layers)
            {
                double a = u0 + l[0], c = u1 - l[0], d = v0 + l[0] * 0.8, e = v1 - l[0] * 0.8, cut = 6;
                p.AddRange(new[] { a + cut, d, l[1], c - cut, d, l[1], c, d + cut, l[1], c, e - cut, l[1], c - cut, e, l[1], a + cut, e, l[1], a, e - cut, l[1], a, d + cut, l[1] });
            }
            b.Hull(m, p.ToArray());
        }

        // a pillow with its case and, on a made bed, a small cushion leaning on it
        static void BedPillowAt(HomeBrush b, double u, double v, double top, double wide, bool used, bool cushion, int pattern)
        {
            double a = u - wide / 2 + 3, c = u + wide / 2 - 3;
            b.Box(b.Of(Ramp.Stone, 1), a - 1, c + 4, v + 3, v + 57, top - 1, top + 0.8);
            BedSoft(b, b.Of(b.Colors.Linen == Ramp.White ? Ramp.White : Ramp.Cream), a, c, v, v + 52, top - 1, used ? 11 : 15);
            // the seam of the case and a dent in the middle
            Ramp trim = b.Colors.Accent == Ramp.White || b.Colors.Accent == Ramp.Cream ? b.Colors.Fabric : b.Colors.Accent;
            for (double x = a + 9; x <= c - 9; x += 5.5) b.Dot(Pal.C(trim, 2), x, v + 42, top + (used ? 10.5 : 14.5));
            b.Dot(Pal.C(Ramp.Stone, 3), u - 6, v + 25, top + (used ? 11 : 15)); b.Dot(Pal.C(Ramp.Stone, 3), u, v + 27, top + (used ? 11 : 15)); b.Dot(Pal.C(Ramp.Stone, 3), u + 6, v + 25, top + (used ? 11 : 15));
            if (used || !cushion) return;
            Ramp r = pattern % 2 == 0 ? b.Colors.Fabric : trim;
            b.Hull(b.Of(r, -1), u - 20, v + 44, top, u + 20, v + 44, top, u - 20, v + 57, top, u + 20, v + 57, top,
                             u - 17, v + 43, top + 22, u + 17, v + 43, top + 22, u - 17, v + 49, top + 23, u + 17, v + 49, top + 23);
            b.Dot(Pal.C(r, 3), u, v + 55, top + 11); b.Dot(Pal.C(r, 3), u - 6, v + 55, top + 11); b.Dot(Pal.C(r, 3), u + 6, v + 55, top + 11);
        }

        // what the mattress rests on, from the head board to the foot board
        static void BedBase(HomeBrush b, int look, double v0, double v1)
        {
            double w = b.W;
            if (look == 0)
            {
                // a low platform on a plinth set back, so that a dark gap runs under it
                b.Box(b.Of(Ramp.Dark), 10, w - 10, v0, v1 - 10, 0, 12);
                b.Box(b.Wood, 0, w, v0, v1, 12, 34);
                b.Box(b.WoodLight, 0, w, v0, v1, 29, 34);
                b.Box(b.WoodDark, -0.2, w + 0.2, v0, v1, 20, 22);
            }
            else if (look == 1)
            {
                b.Box(b.Of(Ramp.Dark, -1), 8, w - 8, v0, v1, 20, 34);
                foreach (double u in new[] { 0.0, w - 8 })
                {
                    b.Box(b.Wood, u, u + 8, v0, v1, 16, 38);
                    b.Box(b.WoodLight, u - 0.3, u + 8.3, v0, v1, 33, 38);
                    b.Box(b.WoodDark, u - 0.3, u + 8.3, v0, v1, 16, 21);
                }
            }
            else if (look == 2)
            {
                // a thin frame on slanting legs: one sees the floor under it
                b.Box(b.WoodLight, 1, w - 1, v0, v1, 25, 34);
                b.Box(b.WoodDark, 2, w - 2, v0, v1, 22, 25);
                foreach (double v in new[] { v0 + 12, v1 - 18 })
                {
                    BedLeg(b, b.WoodDark, 7, v, -5, 25);
                    BedLeg(b, b.WoodDark, w - 7, v, 5, 25);
                }
            }
            else if (look == 3)
            {
                RMat iron = b.Metal;
                foreach (double u in new[] { 0.0, w - 7 }) b.Box(iron, u, u + 7, v0, v1, 27, 35);
                for (double v = v0 + 20; v < v1; v += 34) b.Box(b.Of(b.Colors.Metal, -1), 7, w - 7, v, v + 8, 28, 33);
                foreach (double v in new[] { v0 + 4, v1 - 14 }) { b.Box(b.Of(b.Colors.Metal, -1), 1, 8, v, v + 7, 0, 28); b.Box(b.Of(b.Colors.Metal, -1), w - 8, w - 1, v, v + 7, 0, 28); }
            }
            else if (look == 4)
            {
                // an upholstered base on short wooden feet, with a piped edge
                b.Box(b.Fabric, 1, w - 1, v0, v1, 8, 34);
                b.Box(b.FabricDark, 0, w, v0, v1, 30, 34);
                for (double v = v0 + 44; v < v1 - 10; v += 48) { b.Box(b.FabricDark, 0.5, w - 0.5, v, v + 3, 9, 30); }
                foreach (double v in new[] { v0 + 6, v1 - 16 }) { b.Box(b.WoodDark, 2, 10, v, v + 9, 0, 8); b.Box(b.WoodDark, w - 10, w - 2, v, v + 9, 0, 8); }
            }
            else
            {
                // a storage base with two drawers in each long side
                b.Box(b.Of(Ramp.Dark), 5, w - 5, v0, v1, 0, 5);
                b.Box(b.WoodDark, 2, w - 2, v0, v1, 5, 34);
                double len = (v1 - v0 - 16) / 2;
                foreach (double u in new[] { 0.0, w - 3 })
                    for (int k = 0; k < 2; k++)
                    {
                        double a = v0 + 5 + k * (len + 6);
                        b.Box(b.Wood, u, u + 3, a, a + len, 9, 29);
                        b.Box(b.Metal, u - 0.5, u + 3.5, a + len / 2 - 12, a + len / 2 + 12, 20, 25);
                    }
                b.Box(b.WoodLight, 0, w, v0, v1, 31, 34);
            }
        }

        // a tapered leg that leans outward ('lean' cm at the floor)
        static void BedLeg(HomeBrush b, RMat m, double u, double v, double lean, double high)
        {
            double x = u + lean;
            b.Hull(m, x - 2.5, v - 2.5, 0, x + 2.5, v - 2.5, 0, x - 2.5, v + 4.5, 0, x + 2.5, v + 4.5, 0, u - 4.5, v - 4, high, u + 4.5, v - 4, high, u - 4.5, v + 5, high, u + 4.5, v + 5, high);
        }

        // a bar from one point to another in the plane of an end of a bed (u and z), between v0 and v1
        static void BedBar(HomeBrush b, RMat m, double ua, double za, double ub, double zb, double thick, double v0, double v1)
        {
            b.Hull(m, ua, v0, za, ua, v1, za, ua, v0, za + thick, ua, v1, za + thick, ub, v0, zb, ub, v1, zb, ub, v0, zb + thick, ub, v1, zb + thick);
        }

        // a head board that stands towards the viewer is cut low, as the near walls are, so that the sleeper can be seen over it
        static void BedCutLow(HomeBrush b, double by)
        {
            if (b.SeesFront) return;
            Func<double, double, double, double[]> whole = b.S.Xf;
            b.S.Xf = delegate(double u, double v, double z) { return whole(u, v, z * by); };
        }

        // Towards the viewer the head board is two posts and a low rail between them. It stays clearly the higher and heavier end (the foot board at the far end
        // is low), and the heads are seen over the rail and between the posts.
        static void BedHeadNear(HomeBrush b, int look)
        {
            double w = b.W;
            bool cloth = look == 0 || look == 4, iron = look == 3, open = look == 2 || look == 3;
            RMat post = cloth ? b.Fabric : iron ? b.Of(b.Colors.Metal, -1) : b.Wood;
            RMat cap = cloth ? b.FabricDark : iron ? b.Metal : b.WoodLight;
            RMat rail = cloth ? b.Fabric : iron ? b.Metal : b.Wood;
            foreach (double u in new[] { 0.0, w - 13 })
            {
                b.Box(post, u, u + 13, 0, 10, 0, 82);
                if (cloth || iron) b.Ball(cap, u + 6.5, 5, 84, 8);
                else { b.Box(cap, u - 0.6, u + 13.6, -0.4, 10.4, 81, 88); if (look == 1) b.Ball(cap, u + 6.5, 5, 92, 5); }
            }
            if (open)
            {
                b.Box(rail, 13, w - 13, 2, 8, 57, 65);
                b.Box(rail, 13, w - 13, 2, 8, 24, 32);
                for (double u = 38; u < w - 30; u += 36) b.Box(post, u, u + 7, 3, 7, 31, 58);
            }
            else
            {
                b.Box(rail, 13, w - 13, 2, 8, 16, 60);
                b.Box(cap, 13, w - 13, 0.5, 9.5, 58, 66);
                b.Box(cloth ? b.FabricDark : b.WoodDark, w / 2 - 3, w / 2 + 3, 0.5, 2, 20, 56);
                if (look == 4) for (double u = 20; u < w - 18; u += 12) b.Dot(Pal.C(Ramp.Yellow, 3), u, 0.2, 52);
                if (look == 5) b.Box(b.WoodDark, 18, w - 18, 0.5, 2, 36, 40);
            }
        }

        static void BedHead(HomeBrush b, int look)
        {
            if (!b.SeesFront) { BedHeadNear(b, look); return; }
            double w = b.W;
            if (look == 0)
            {
                // upholstered in tall channels
                b.Box(b.WoodDark, 0, w, 1, 5, 14, 110);
                b.Box(b.Of(Ramp.Dark), 4, 10, 1, 8, 0, 14); b.Box(b.Of(Ramp.Dark), w - 10, w - 4, 1, 8, 0, 14);
                int n = Math.Max(4, (int)Math.Round(w / 24));
                double each = w / n;
                for (int k = 0; k < n; k++)
                {
                    double a = k * each, c = a + each;
                    RMat m = k % 2 == 0 ? b.Fabric : b.FabricDark;
                    b.Hull(m, a + 0.5, 5, 40, c - 0.5, 5, 40, a + 0.5, 5, 112, c - 0.5, 5, 112, a + 4, 5, 118, c - 4, 5, 118,
                              a + 3.5, 10, 42, c - 3.5, 10, 42, a + 3.5, 10, 110, c - 3.5, 10, 110, a + 6, 8, 116, c - 6, 8, 116);
                    b.Dot(Pal.C(b.Colors.Fabric, 0), c, 10, 66);
                }
                // the back, seen when the head is towards the viewer: a framed panel
                b.Box(b.Wood, 6, w - 6, 0, 1.5, 30, 100);
                b.Box(b.WoodDark, w / 2 - 3, w / 2 + 3, -0.2, 1.5, 30, 100);
                return;
            }
            if (look == 1)
            {
                // carved wood: two posts with knobs, sunk panels and an arched crest
                foreach (double u in new[] { 0.0, w - 10 })
                {
                    b.Box(b.Wood, u, u + 10, 0, 10, 0, 103);
                    b.Box(b.WoodLight, u - 0.5, u + 10.5, -0.2, 10.3, 100, 105);
                    b.Ball(b.WoodLight, u + 5, 5, 111, 7);
                }
                b.Box(b.WoodDark, 10, w - 10, 2, 6, 28, 94);
                foreach (double[] z in new[] { new[] { 28.0, 48 }, new[] { 86.0, 94 } }) b.Box(b.Wood, 10, w - 10, 2, 8, z[0], z[1]);
                int n = w > 130 ? 3 : 2;
                double each = (w - 20) / n;
                for (int k = 0; k <= n; k++) b.Box(b.Wood, 10 + k * each - 3, 10 + k * each + 3, 2, 8, 48, 86);
                for (int k = 0; k < n; k++) b.Box(b.WoodLight, 10 + k * each + 9, 10 + (k + 1) * each - 9, 6, 8, 56, 78);
                b.Hull(b.WoodLight, 10, 2, 94, w - 10, 2, 94, 10, 8, 94, w - 10, 8, 94, w * 0.32, 2, 108, w * 0.68, 2, 108, w * 0.32, 8, 108, w * 0.68, 8, 108,
                                    w * 0.45, 2, 114, w * 0.55, 2, 114, w * 0.45, 8, 114, w * 0.55, 8, 114);
                b.Dot(Pal.C(b.Colors.Wood, 0), w / 2, 8.2, 102); b.Dot(Pal.C(b.Colors.Wood, 0), w / 2 - 7, 8.2, 99); b.Dot(Pal.C(b.Colors.Wood, 0), w / 2 + 7, 8.2, 99);
                b.Box(b.WoodDark, 14, w - 14, 0.5, 2, 40, 44); b.Box(b.WoodDark, 14, w - 14, 0.5, 2, 78, 82);
                return;
            }
            if (look == 2)
            {
                // an open head board of slats
                foreach (double u in new[] { 0.0, w - 8 })
                {
                    b.Box(b.Wood, u, u + 8, 1, 9, 0, 100);
                    b.Box(b.WoodLight, u - 0.3, u + 8.3, 0.7, 9.3, 96, 102);
                }
                b.Box(b.WoodLight, 8, w - 8, 2, 8, 90, 101);
                b.Box(b.Wood, 8, w - 8, 2, 8, 52, 60);
                b.Box(b.WoodDark, 8, w - 8, 3, 7, 26, 36);
                int n = (int)Math.Floor((w - 16) / 22);
                double gap = (w - 16 - n * 7) / (n + 1);
                for (int k = 0; k < n; k++)
                {
                    double a = 8 + gap + k * (7 + gap);
                    b.Box(b.Wood, a, a + 7, 3, 7, 60, 90);
                }
                return;
            }
            if (look == 3)
            {
                // wrought metal: posts with balls, an arch, bars and a ring in the middle
                RMat m = b.Metal, d = b.Of(b.Colors.Metal, -1);
                foreach (double u in new[] { 0.0, w - 8 })
                {
                    b.Box(d, u, u + 8, 1, 9, 0, 102);
                    b.Ball(m, u + 4, 5, 108, 7);
                }
                double[] au = { 6, w * 0.18, w * 0.34, w / 2, w * 0.66, w * 0.82, w - 6 };
                double[] az = { 86, 98, 107, 110, 107, 98, 86 };
                for (int k = 0; k + 1 < au.Length; k++) BedBar(b, m, au[k], az[k], au[k + 1], az[k + 1], 7, 2, 8);
                b.Box(m, 8, w - 8, 2, 8, 56, 63);
                for (double u = 20; u < w - 18; u += 22)
                {
                    if (Math.Abs(u + 3 - w / 2) < 14) continue;
                    b.Box(m, u, u + 6, 3, 7, 62, BedLine(u + 3, au, az) + 2);
                    b.Ball(d, u + 3, 5, 76, 4.5);
                }
                foreach (double[] k in new[] { new[] { 0.0, 12 }, new[] { 0.0, -12 }, new[] { 12.0, 0 }, new[] { -12.0, 0 }, new[] { 8.5, 8.5 }, new[] { -8.5, 8.5 }, new[] { 8.5, -8.5 }, new[] { -8.5, -8.5 } })
                    b.Ball(m, w / 2 + k[0], 5, 86 + k[1], 4);
                b.Box(m, w / 2 - 3, w / 2 + 3, 3, 7, 60, 74); b.Box(m, w / 2 - 3, w / 2 + 3, 3, 7, 97, 111);
                b.Ball(d, w / 2, 5, 86, 4.5);
                return;
            }
            if (look == 4)
            {
                // deeply buttoned upholstery with a round top
                b.Box(b.Of(Ramp.Dark), 4, 11, 2, 8, 0, 16); b.Box(b.Of(Ramp.Dark), w - 11, w - 4, 2, 8, 0, 16);
                b.Hull(b.FabricDark, 0, 1, 14, w, 1, 14, 0, 8, 14, w, 8, 14, 0, 1, 98, w, 1, 98, 0, 8, 98, w, 8, 98,
                                     w * 0.08, 1, 110, w * 0.92, 1, 110, w * 0.08, 8, 110, w * 0.92, 8, 110, w * 0.24, 1, 118, w * 0.76, 1, 118, w * 0.24, 8, 118, w * 0.76, 8, 118);
                b.Hull(b.Fabric, 9, 6, 40, w - 9, 6, 40, 9, 10, 44, w - 9, 10, 44, 9, 6, 98, w - 9, 6, 98, 9, 10, 94, w - 9, 10, 94, w * 0.26, 6, 111, w * 0.74, 6, 111, w * 0.28, 10, 107, w * 0.72, 10, 107);
                int row = 0;
                for (double z = 66; z <= 100; z += 16, row++)
                    for (double u = 22 + (row % 2) * 12; u <= w - 20; u += 24)
                    {
                        b.Dot(Pal.C(b.Colors.Fabric, 0), u, 10.2, z);
                        b.Dot(Pal.C(b.Colors.Fabric, 1), u - 6, 10.2, z + 5); b.Dot(Pal.C(b.Colors.Fabric, 1), u + 6, 10.2, z + 5);
                        b.Dot(Pal.C(b.Colors.Fabric, 1), u - 6, 10.2, z - 5); b.Dot(Pal.C(b.Colors.Fabric, 1), u + 6, 10.2, z - 5);
                        b.Dot(Pal.C(b.Colors.Fabric, 3), u + 4, 10.2, z + 8);
                    }
                // brass nails round the edge
                for (double z = 52; z <= 96; z += 8) { b.Dot(Pal.C(Ramp.Yellow, 3), 5, 8.3, z); b.Dot(Pal.C(Ramp.Yellow, 3), w - 5, 8.3, z); }
                for (double u = w * 0.26; u <= w * 0.74; u += 9) b.Dot(Pal.C(Ramp.Yellow, 3), u, 8.3, 114);
                b.Box(b.FabricDark, w / 2 - 3, w / 2 + 3, 0, 1.5, 18, 114);
                return;
            }
            // a head board with open shelves in it: books, a clock and a small plant
            b.Box(b.WoodDark, 0, w, 1, 3, 0, 110);
            foreach (double u in new[] { 0.0, w - 7 }) b.Box(b.Wood, u, u + 7, 1, 10, 0, 105);
            b.Box(b.Wood, 7, w - 7, 1, 10, 0, 68);
            b.Box(b.Of(b.Colors.Wood, -2), 7, w - 7, 3, 4, 68, 100);
            b.Box(b.Wood, 7, w - 7, 1, 10, 100, 105);
            b.Box(b.WoodLight, 0, w, 0.5, 10.3, 105, 110);
            b.Box(b.Wood, w * 0.34, w * 0.34 + 5, 1, 10, 68, 100); b.Box(b.Wood, w * 0.66, w * 0.66 + 5, 1, 10, 68, 100);
            Ramp[] books = { Ramp.Red, Ramp.Blue, Ramp.Green, Ramp.Cream, Ramp.Orange };
            double at = 12;
            for (int k = 0; k < 5 && at < w * 0.34 - 8; k++) { b.Box(b.Of(books[(k + b.Seed % 16) % 5]), at, at + 6.5, 4, 9, 68, 86 + (k * 5 + b.Seed % 16) % 12); at += 7; }
            b.Ball(b.Of(Ramp.Steel), w / 2, 6.5, 80, 10); b.Ball(b.Of(Ramp.White), w / 2, 9, 80, 7); b.Dot(Pal.C(Ramp.Dark, 0), w / 2, 17, 80); b.Dot(Pal.C(Ramp.Dark, 0), w / 2, 17, 84);
            b.Post(b.Of(Ramp.Terra), w * 0.83, 6, 68, 12, 5, 7);
            b.Ball(RMat.Leaf(Ramp.Leaf), w * 0.83, 6, 87, 9);
            b.Box(b.Wood, w * 0.5 - 3, w * 0.5 + 3, 0, 1.2, 8, 100);
        }

        // the end of the blanket hanging down the foot of the bed
        static void BedFootDrape(HomeBrush b, double top, int pattern, double from, double to, double hang)
        {
            double a = 0;
            while (a < b.W - 0.5)
            {
                double c = Math.Min(b.W, a + 8.5);
                if (b.W - c < 4) c = b.W;
                RMat m = BedCloth(b, pattern, (a + c) / 2, to - 1, 0, b.W, from, to);
                b.Hull(m, a, to, top - hang, c, to, top - hang, a, to + 5, top - hang, c, to + 5, top - hang, a, to, top + 7, c, to, top + 7, a, to + 5, top + 2, c, to + 5, top + 2);
                a = c;
            }
            for (double u = 4; u < b.W; u += 6.5) b.Dot(Pal.C(b.Colors.Fabric, 0), u, to + 5.3, top - hang + 3);
        }

        static void BedFoot(HomeBrush b, int look, double top, int pattern)
        {
            double w = b.W, f = b.D - 8, d = b.D, from = b.Piece.Places[0].V - 54;
            if (look == 1 || look == 3) BedCutLow(b, 0.62);          // at the far end it is the low one
            if (look == 0)
            {
                b.Box(b.Of(Ramp.Dark), 10, w - 10, f - 10, f, 0, 12);
                b.Box(b.Wood, 0, w, f, d - 2, 12, 34);
                b.Box(b.WoodLight, 0, w, f, d - 2, 29, 34);
                BedFootDrape(b, top, pattern, from, f, 16);
                return;
            }
            if (look == 1)
            {
                foreach (double u in new[] { 0.0, w - 10 })
                {
                    b.Box(b.Wood, u, u + 10, f, d, 0, 66);
                    b.Box(b.WoodLight, u - 0.3, u + 10.3, f - 0.2, d + 0.2, 63, 68);
                    b.Ball(b.WoodLight, u + 5, d - 4, 73, 6);
                }
                b.Box(b.WoodDark, 10, w - 10, f + 1, d - 3, 18, 62);
                b.Box(b.Wood, 10, w - 10, f, d - 1, 18, 28);
                b.Box(b.WoodLight, 10, w - 10, f, d, 57, 64);
                int n = w > 130 ? 3 : 2;
                double each = (w - 20) / n;
                for (int k = 0; k <= n; k++) b.Box(b.Wood, 10 + k * each - 3, 10 + k * each + 3, f, d - 1, 28, 57);
                for (int k = 0; k < n; k++) b.Box(b.WoodLight, 10 + k * each + 9, 10 + (k + 1) * each - 9, d - 3, d - 1.5, 35, 50);
                return;
            }
            if (look == 2)
            {
                b.Box(b.WoodLight, 1, w - 1, f, d - 2, 25, 34);
                BedLeg(b, b.WoodDark, 7, f - 1, -5, 25);
                BedLeg(b, b.WoodDark, w - 7, f - 1, 5, 25);
                BedFootDrape(b, top, pattern, from, f, 16);
                return;
            }
            if (look == 3)
            {
                RMat m = b.Metal, dk = b.Of(b.Colors.Metal, -1);
                foreach (double u in new[] { 0.0, w - 8 })
                {
                    b.Box(dk, u, u + 8, f, d, 0, 68);
                    b.Ball(m, u + 4, d - 4, 73, 6.5);
                }
                b.Box(m, 8, w - 8, f + 1, d - 1, 62, 69);
                b.Box(m, 8, w - 8, f + 1, d - 1, 28, 35);
                for (double u = 20; u < w - 18; u += 18) { b.Box(m, u, u + 6, f + 2, d - 2, 34, 63); b.Ball(dk, u + 3, d - 4, 48, 4.5); }
                return;
            }
            if (look == 4)
            {
                b.Box(b.WoodDark, 2, 10, f - 8, d - 2, 0, 8); b.Box(b.WoodDark, w - 10, w - 2, f - 8, d - 2, 0, 8);
                b.Box(b.Fabric, 1, w - 1, f, d - 2, 8, 34);
                b.Box(b.FabricDark, 0, w, f, d - 1, 30, 34);
                for (double u = 40; u < w - 20; u += 45) b.Box(b.FabricDark, u, u + 3, f, d - 1, 9, 30);
                BedFootDrape(b, top, pattern, from, f, 15);
                return;
            }
            b.Box(b.Of(Ramp.Dark), 5, w - 5, f - 8, f, 0, 5);
            b.Box(b.WoodDark, 0, w, f, d - 3, 5, 34);
            double half = (w - 15) / 2;
            for (int k = 0; k < 2; k++)
            {
                double u = 5 + k * (half + 5);
                b.Box(b.Wood, u, u + half, d - 3, d - 1, 9, 29);
                b.Box(b.Metal, u + half / 2 - 10, u + half / 2 + 10, d - 1.5, d, 20, 25);
            }
            b.Box(b.WoodLight, 0, w, f, d, 31, 34);
            BedFootDrape(b, top, pattern, from, f, 14);
        }

        // ---------- the bunk bed ----------

        static void BedBunk(HomeBrush b)
        {
            int look = b.Style % 4;
            // pine, painted metal tubes, dark wood with a lamp and a shelf, and a painted one for children
            RMat post = look == 1 ? b.Of(b.Colors.Fabric, -1) : look == 3 ? b.Front_ : look == 2 ? b.WoodDark : b.Wood;
            RMat rail = look == 1 ? b.Of(b.Colors.Fabric) : look == 3 ? b.Of(b.Colors.Accent) : look == 2 ? b.Wood : b.WoodLight;
            double w = b.W, d = b.D, thick = look == 1 ? 6 : 8, f = d - 9, pelvis = b.Piece.Places[0].V, from = pelvis - 54;
            RMat edge = look == 3 ? post : rail;          // the painted one keeps its second colour for the top rail only
            int pattern = (BedPattern(b) + 1) % 6;
            if (b.Is("headboard"))
            {
                foreach (double u in new[] { 0.0, w - thick })
                {
                    b.Box(post, u, u + thick, 0, 9, 0, 172);
                    if (look == 1) b.Ball(rail, u + thick / 2, 4.5, 174, 5); else b.Box(rail, u - 0.5, u + thick + 0.5, -0.3, 9.3, 170, 176);
                }
                foreach (double z in new[] { 0.0, 100 })
                {
                    double lo = z == 0 ? 30 : 128, hi = z == 0 ? 80 : 172;
                    if (!b.SeesFront) hi = lo + 22;                       // towards the viewer only a low board, so the sleeper is seen over it
                    if (look == 1)
                    {
                        b.Box(rail, thick, w - thick, 2, 8, hi - 8, hi - 2);
                        b.Box(rail, thick, w - thick, 2, 8, lo, lo + 6);
                        b.Box(post, w / 2 - 3, w / 2 + 3, 3, 7, lo + 5, hi - 7);
                    }
                    else
                    {
                        b.Box(post, thick, w - thick, 2, 6, lo, hi - 8);
                        b.Box(edge, thick, w - thick, 1, 8, hi - 10, hi - 2);
                        if (look == 3)
                        {
                            // one star on the board
                            double zz = (lo + hi) / 2 - 5;
                            for (int k = -1; k <= 1; k++) { b.Dot(Pal.C(Ramp.Yellow, 3), w / 2 + k * 6, 6.3, zz); b.Dot(Pal.C(Ramp.Yellow, 3), w / 2, 6.3, zz + k * 6); }
                        }
                    }
                }
                if (look == 2 && b.SeesFront)
                {
                    // a reading lamp and a little shelf with a book over the lower bed
                    b.Box(b.WoodLight, w * 0.52, w - thick, 5, 9, 72, 76);
                    b.Box(b.Of(Ramp.Red), w * 0.58, w * 0.68, 6, 9, 76, 90);
                    b.Box(b.Of(Ramp.Blue), w * 0.69, w * 0.75, 6, 9, 76, 87);
                    b.Ball(b.Night ? RMat.Lamp(Pal.WarmLight) : b.Of(Ramp.Yellow), w * 0.82, 8, 84, 7);
                }
                return;
            }
            if (b.Is("footboard"))
            {
                foreach (double u in new[] { 0.0, w - thick })
                {
                    b.Box(post, u, u + thick, f, d, 0, 172);
                    if (look == 1) b.Ball(rail, u + thick / 2, d - 4.5, 174, 5); else b.Box(rail, u - 0.5, u + thick + 0.5, f - 0.3, d + 0.3, 170, 176);
                }
                b.Box(edge, thick, w - thick, f + 1, d - 3, 24, 34);
                b.Box(post, thick, w - thick, f + 1, d - 3, 114, 126);
                b.Box(rail, thick, 52, f + 1, d - 3, 159, 167);
                // the ladder: two long sides and three rungs, in front of the foot end
                RMat ladder = look == 1 ? b.Of(b.Colors.Metal) : rail;
                foreach (double u in new[] { 52.0, 90 }) b.Box(ladder, u, u + 7, d - 6, d, 0, look == 1 ? 168 : 160);
                for (double z = 30; z < 120; z += 38) b.Box(ladder, 59, 90, d - 5, d - 1, z, z + 7);
                return;
            }
            if (b.Is("lower"))
            {
                b.Shadow();
                foreach (double u in new[] { 0.0, w - 5 })
                {
                    b.Box(post, u, u + 5, 9, f, 18, 33);
                    b.Box(edge, u - 0.3, u + 5.3, 9, f, 28, 33);
                }
                b.Box(b.Of(Ramp.Dark, -1), 5, w - 5, 9, f, 22, 28);
                BedMattress(b, 4, w - 4, 9, f, 28, 40);
                BedPillowAt(b, b.Piece.Places[0].U, 24, 40, 70, (b.State & 1) != 0, false, pattern);
                return;
            }
            if (b.Is("upper"))
            {
                b.Box(b.WoodDark, 4, w - 4, 9, f, 112, 118);
                foreach (double u in new[] { 0.0, w - 6 })
                {
                    b.Box(post, u, u + 6, 9, f, 112, 126);
                    b.Box(edge, u - 0.3, u + 6.3, 9, f, 121, 126);
                }
                BedMattress(b, 5, w - 5, 9, f, 118, 132);
                BedPillowAt(b, b.Piece.Places[1].U, 24, 132, 70, (b.State & 2) != 0, false, pattern);
                return;
            }
            if (b.Is("rail-left") || b.Is("rail-right"))
            {
                // one top rail on two supports
                double u = b.Is("rail-left") ? 1 : w - 7;
                b.Box(rail, u, u + 6, 9, f, 159, 167);
                foreach (double v in new[] { 80.0, 156 }) b.Box(post, u, u + 6, v, v + 7, 126, 160);
                return;
            }
            bool up = b.Is("upper-blanket");
            List<double> lying = new List<double>();
            int place = up ? 1 : 0;
            if ((b.State & (1 << place)) != 0) lying.Add(b.Piece.Places[place].U);
            BedBlanket(b, up ? 132 : 40, from, f, up ? 6 : 4, up ? w - 6 : w - 4, lying, pelvis, up ? (pattern + 2) % 6 : pattern, 8);
        }

        // ---------- the bed of a child ----------

        static void BedForChild(HomeBrush b)
        {
            int look = b.Style % 4;
            double w = b.W, d = b.D, f = d - 8, top = 38, pelvis = b.Piece.Places[0].V, from = pelvis - 46;
            int[] cloths = { 5, 1, 4, 3 };
            int pattern = cloths[(b.Seed % 16 + b.Seed % 16 / 4) % 4];
            Ramp paint = look == 1 ? (b.Colors.Fabric == Ramp.Blue || b.Colors.Fabric == Ramp.Sea ? Ramp.Blue : Ramp.Red) : b.Colors.Front;
            if (b.Is("roof"))
            {
                if (look != 0) return;
                // the ridge and the two eaves, heavy beams, so that the house is read at a glance
                b.Box(b.Of(BedRoofColour(b)), w / 2 - 7, w / 2 + 7, 9, f, 149, 163);
                b.Box(b.Of(Ramp.White), 0, 11, 9, f, 120, 132);
                b.Box(b.Of(Ramp.White), w - 11, w, 9, f, 120, 132);
                return;
            }
            if (b.Is("headboard"))
            {
                if (look == 0)
                {
                    BedHouseEnd(b, 0, 9, b.SeesFront, false);
                    double high = b.SeesFront ? 70 : 52;
                    b.Box(b.Fabric, 11, w - 11, 3, 7, 22, high);
                    b.Box(b.Of(Ramp.White), 11, w - 11, 2, 8, high, high + 7);
                    return;
                }
                BedCutLow(b, 0.72);
                if (look == 1)
                {
                    b.Hull(b.Of(paint), 0, 0, 8, w, 0, 8, 0, 9, 8, w, 9, 8, 0, 0, 62, w, 0, 62, 0, 9, 62, w, 9, 62, w * 0.18, 1, 78, w * 0.82, 1, 78, w * 0.18, 8, 78, w * 0.82, 8, 78);
                    b.Box(b.Of(Ramp.White), w * 0.42, w * 0.58, 8, 9.6, 56, 77);
                    // the wing on two stays
                    b.Box(b.Of(Ramp.Dark), w * 0.2, w * 0.2 + 6, 2, 7, 76, 90); b.Box(b.Of(Ramp.Dark), w * 0.8 - 6, w * 0.8, 2, 7, 76, 90);
                    b.Box(b.Of(paint, -1), 2, w - 2, 0, 9, 88, 96);
                    return;
                }
                if (look == 2)
                {
                    b.Hull(b.Front_, 0, 1, 0, w, 1, 0, 0, 8, 0, w, 8, 0, 0, 1, 66, w, 1, 66, 0, 8, 66, w, 8, 66, w * 0.12, 1, 84, w * 0.88, 1, 84, w * 0.12, 8, 84, w * 0.88, 8, 84,
                                       w * 0.32, 1, 92, w * 0.68, 1, 92, w * 0.32, 8, 92, w * 0.68, 8, 92);
                    foreach (double[] s in new[] { new[] { 0.28, 66.0 }, new[] { 0.52, 78.0 }, new[] { 0.74, 62.0 } })
                    {
                        double u = w * s[0], z = s[1];
                        for (int k = -1; k <= 1; k++) { b.Dot(Pal.C(Ramp.Yellow, 3), u + k * 6, 8.3, z); b.Dot(Pal.C(Ramp.Yellow, 2), u, 8.3, z + k * 6); }
                    }
                    return;
                }
                // a cloud
                b.Box(b.Of(Ramp.Blue, 0), 2, w - 2, 2, 6, 0, 70);
                RMat white = b.Of(Ramp.White);
                b.Ball(white, w * 0.2, 4.5, 68, 17); b.Ball(white, w * 0.45, 4.5, 80, 24); b.Ball(white, w * 0.72, 4.5, 73, 20); b.Ball(white, w * 0.88, 4.5, 60, 12);
                b.Box(white, 6, w - 6, 3, 8, 50, 66);
                b.Dot(Pal.C(Ramp.Dark, 1), w * 0.4, 30, 76); b.Dot(Pal.C(Ramp.Dark, 1), w * 0.56, 30, 76);
                return;
            }
            if (b.Is("footboard"))
            {
                if (look == 0)
                {
                    BedHouseEnd(b, f, d, !b.SeesFront, true);
                    b.Box(b.Of(Ramp.White), 11, w - 11, f + 1, d - 1, 20, 32);
                    BedFootDrape(b, top, pattern, from, f - 2, 12);
                    return;
                }
                if (!b.SeesFront) BedCutLow(b, 0.8);
                if (look == 1)
                {
                    // the nose of the car: lamps, a grille and a number plate
                    b.Hull(b.Of(paint), 0, f, 8, w, f, 8, 4, d, 8, w - 4, d, 8, 0, f, 52, w, f, 52, 6, d, 42, w - 6, d, 42);
                    foreach (double u in new[] { w * 0.16, w * 0.84 }) b.Ball(b.Night ? RMat.Lamp(Pal.WarmLight) : b.Of(Ramp.Yellow), u, d - 3, 32, 7);
                    b.Box(b.Of(Ramp.Dark), w * 0.34, w * 0.66, d - 3, d + 0.8, 20, 34);
                    for (double u = w * 0.38; u < w * 0.64; u += 8) b.Dot(Pal.C(Ramp.Steel, 3), u, d + 1, 27);
                    b.Box(b.Of(Ramp.Steel), 6, w - 6, d - 4, d + 0.5, 8, 15);
                    return;
                }
                if (look == 2)
                {
                    b.Hull(b.Front_, 0, f, 0, w, f, 0, 0, d, 0, w, d, 0, 0, f, 46, w, f, 46, 0, d, 46, w, d, 46, w * 0.2, f, 58, w * 0.8, f, 58, w * 0.2, d, 58, w * 0.8, d, 58);
                    b.Box(b.Of(b.Colors.Accent), 8, w - 8, d - 2, d + 0.6, 12, 36);
                    b.Dot(Pal.C(Ramp.Yellow, 3), w / 2, d + 1, 46); b.Dot(Pal.C(Ramp.Yellow, 3), w / 2 - 6, d + 1, 46); b.Dot(Pal.C(Ramp.Yellow, 3), w / 2 + 6, d + 1, 46); b.Dot(Pal.C(Ramp.Yellow, 3), w / 2, d + 1, 52);
                    return;
                }
                b.Box(b.Of(Ramp.Blue), 0, w, f, d - 2, 8, 44);
                RMat cloud = b.Of(Ramp.White);
                b.Ball(cloud, w * 0.24, d - 5, 42, 9); b.Ball(cloud, w * 0.5, d - 5, 46, 12); b.Ball(cloud, w * 0.76, d - 5, 42, 9);
                b.Box(b.Of(Ramp.Blue, -1), 2, 10, f, d - 2, 0, 8); b.Box(b.Of(Ramp.Blue, -1), w - 10, w - 2, f, d - 2, 0, 8);
                return;
            }
            if (b.Is("frame"))
            {
                b.Shadow();
                if (look == 1)
                {
                    foreach (double u in new[] { 0.0, w - 7 })
                    {
                        b.Box(b.Of(paint), u, u + 7, 9, f, 10, 46);
                        b.Box(b.Of(Ramp.White), u - 0.3, u + 7.3, 9, f, 30, 36);
                        foreach (double v in new[] { 38.0, d - 37 })
                        {
                            b.Rod(b.Of(Ramp.Dark), 'u', u - 1, 9, v, 17, 17);
                            b.Rod(b.Of(Ramp.Steel), 'u', u - 2, 11, v, 17, 7);
                        }
                    }
                    BedMattress(b, 7, w - 7, 9, f, 24, top);
                }
                else
                {
                    RMat side = look == 0 ? b.Wood : look == 2 ? b.Front_ : b.Of(Ramp.Blue);
                    b.Box(side, 0, w, 9, f, look == 2 ? 4 : 14, 28);
                    if (look == 2)
                    {
                        for (int k = 0; k < 2; k++)
                        {
                            double a = 20 + k * 86;
                            foreach (double u in new[] { -0.4, w - 2.6 })
                            {
                                b.Box(b.Of(b.Colors.Accent), u, u + 3, a, a + 74, 8, 24);
                                b.Box(b.Of(Ramp.White), u - 0.3, u + 3.3, a + 28, a + 46, 15, 19);
                            }
                        }
                    }
                    else
                    {
                        foreach (double v in new[] { 12.0, f - 12 }) { b.Box(b.Of(Ramp.Dark), 1, 8, v, v + 8, 0, 14); b.Box(b.Of(Ramp.Dark), w - 8, w - 1, v, v + 8, 0, 14); }
                    }
                    BedMattress(b, 3, w - 3, 9, f, 28, top);
                }
                BedPillowAt(b, b.Piece.Places[0].U, 28, top, 66, (b.State & 1) != 0, false, pattern);
                if ((b.State & 1) == 0)
                {
                    // a teddy bear sitting by the pillow
                    double u = w * 0.74, v = 50;
                    RMat fur = b.Of(Ramp.Orange, -1), snout = b.Of(Ramp.Cream);
                    b.Ball(fur, u, v, top + 13, 14); b.Ball(fur, u, v + 2, top + 33, 12);
                    b.Ball(fur, u - 10, v + 2, top + 43, 5); b.Ball(fur, u + 10, v + 2, top + 43, 5);
                    b.Ball(fur, u - 9, v + 12, top + 5, 6); b.Ball(fur, u + 9, v + 12, top + 5, 6);
                    b.Ball(snout, u, v + 11, top + 30, 5);
                    b.Dot(Pal.C(Ramp.Dark, 0), u - 5, v + 14, top + 37); b.Dot(Pal.C(Ramp.Dark, 0), u + 5, v + 14, top + 37);
                    b.Box(b.Of(Ramp.Red), u - 7, u + 7, v + 9, v + 13, top + 21, top + 25);
                }
                return;
            }
            List<double> lying = new List<double>();
            if ((b.State & 1) != 0) lying.Add(b.Piece.Places[0].U);
            BedBlanket(b, top, from, f, look == 1 ? 7 : 0, look == 1 ? w - 7 : w, lying, pelvis, pattern, look == 1 ? 6 : 10, true);
        }

        static Ramp BedRoofColour(HomeBrush b)
        {
            Ramp a = b.Colors.Accent;
            return a == Ramp.White || a == Ramp.Cream || a == Ramp.Dark || a == Ramp.Sand || a == b.Colors.Fabric ? Ramp.Red : a;
        }

        // one end of the house frame: two posts and the two rafters. The end that stands at the far side gets its gable boarded, with a round window.
        static void BedHouseEnd(HomeBrush b, double v0, double v1, bool boarded, bool foot)
        {
            double w = b.W;
            foreach (double u in new[] { 0.0, w - 11 }) b.Box(b.Of(Ramp.White), u, u + 11, v0, v1, 0, 130);
            if (boarded)
            {
                b.Hull(b.Fabric, 8, v0 + 2, 92, w - 8, v0 + 2, 92, 8, v0 + 2, 124, w - 8, v0 + 2, 124, w / 2, v0 + 2, 150,
                                 8, v1 - 2, 92, w - 8, v1 - 2, 92, 8, v1 - 2, 124, w - 8, v1 - 2, 124, w / 2, v1 - 2, 150);
                // a window with a cross in it, on the face towards the bed
                double near = foot ? v0 : v1 - 3;
                b.Box(b.Of(Ramp.White), w / 2 - 15, w / 2 + 15, near, near + 3, 99, 127);
                double glass = foot ? v0 - 0.8 : v1 - 2.2;
                b.Box(b.Night ? RMat.Lamp(Pal.WarmLight) : b.Of(Ramp.Glass), w / 2 - 10, w / 2 + 10, glass, glass + 3, 104, 122);
                double bars = foot ? v0 - 1.6 : v1 + 1.4;
                BedStitch(b, Pal.C(Ramp.White, 2), w / 2 - 9, bars, w / 2 + 9, bars, 113);
                for (double zz = 105; zz <= 121; zz += 4) b.Dot(Pal.C(Ramp.White, 2), w / 2, bars, zz);
            }
            BedBar(b, b.Of(BedRoofColour(b)), -3, 120, w / 2, 150, 14, v0, v1);
            BedBar(b, b.Of(BedRoofColour(b)), w / 2, 150, w + 3, 120, 14, v0, v1);
        }

        // ---------- the cot ----------

        static void BedCot(HomeBrush b)
        {
            int look = b.Style % 4;
            double w = b.W, d = b.D;
            Ramp cloth = b.Colors.Fabric, second = b.Colors.Accent == cloth ? Ramp.White : b.Colors.Accent;
            b.Shadow();
            double mattress = 44;
            if (look == 0 || look == 1)
            {
                // barred sides; the painted one on castors, the wooden one on rockers
                RMat m = look == 0 ? b.Of(Ramp.White) : b.Wood, cap = look == 0 ? b.Of(Ramp.White) : b.WoodLight;
                double foot = look == 0 ? 8 : 14;
                if (look == 1)
                {
                    foreach (double v in new[] { 16.0, d - 24 })
                    {
                        BedBar(b, b.WoodDark, -2, 12, w * 0.2, 2, 6, v, v + 8); BedBar(b, b.WoodDark, w * 0.2, 2, w * 0.8, 2, 6, v, v + 8); BedBar(b, b.WoodDark, w * 0.8, 2, w + 2, 12, 6, v, v + 8);
                    }
                }
                foreach (double u in new[] { 0.0, w - 7 })
                    foreach (double v in new[] { 0.0, d - 7 })
                    {
                        b.Box(m, u, u + 7, v, v + 7, foot - 4, 92);
                        b.Ball(cap, u + 3.5, v + 3.5, 94, 5);
                        if (look == 0) b.Ball(b.Of(Ramp.Dark), u + 3.5, v + 3.5, 4, 4.5);
                    }
                foreach (double u in new[] { 0.0, w - 6 })
                {
                    b.Box(cap, u, u + 6, 7, d - 7, 82, 89);
                    b.Box(m, u, u + 6, 7, d - 7, 26, 34);
                    for (double v = 22; v < d - 14; v += 24) b.Box(m, u + 0.5, u + 5.5, v, v + 6, 34, 82);
                }
                foreach (double v in new[] { 0.0, d - 6 })
                {
                    b.Box(cap, 7, w - 7, v, v + 6, 82, 89);
                    b.Box(m, 7, w - 7, v, v + 6, 26, 34);
                    for (double u = 24; u < w - 16; u += 22) b.Box(m, u, u + 6, v + 0.5, v + 5.5, 34, 82);
                }
                b.Box(b.Of(Ramp.White, -1), 5, w - 5, 5, d - 5, 30, mattress);
            }
            else if (look == 2)
            {
                // a wicker basket on crossed legs with a hood
                RMat wick = b.Of(Ramp.Sand, -1), rim = b.Of(Ramp.Wood, 0);
                foreach (double v in new[] { 22.0, d - 28 })
                {
                    BedBar(b, rim, 0, 0, w - 16, 42, 10, v, v + 8); BedBar(b, rim, w - 8, 0, 8, 42, 10, v, v + 8);
                    b.Box(rim, 12, w - 12, v, v + 8, 32, 37);
                }
                b.Box(rim, w / 2 - 3, w / 2 + 3, 25, d - 25, 17, 23);
                b.Hull(wick, 12, 14, 36, w - 12, 14, 36, 12, d - 14, 36, w - 12, d - 14, 36, 2, 4, 68, w - 2, 4, 68, 2, d - 4, 68, w - 2, d - 4, 68);
                b.Box(rim, 0, w, 2, 8, 66, 72); b.Box(rim, 0, w, d - 8, d - 2, 66, 72); b.Box(rim, 0, 6, 8, d - 8, 66, 72); b.Box(rim, w - 6, w, 8, d - 8, 66, 72);
                for (double z = 44; z < 66; z += 8)
                    for (double v = 14 + (z % 16 == 4 ? 6 : 0); v < d - 14; v += 12) b.Dot(Pal.C(Ramp.Wood, 3), w - 2 - (68 - z) * 0.31 + 0.5, v, z);
                for (double u = 12; u < w - 8; u += 12) b.Dot(Pal.C(Ramp.Wood, 3), u, d - 4 - (68 - 52) * 0.31 + 0.5, 52);
                b.Box(b.Of(Ramp.White), 6, w - 6, 8, d - 8, 68, 74);
                mattress = 74;
                // the hood over the head end
                b.Hull(b.Of(cloth), 1, 2, 68, w - 1, 2, 68, 1, 36, 70, w - 1, 36, 70, 4, 2, 96, w - 4, 2, 96, 4, 22, 100, w - 4, 22, 100, 14, 2, 106, w - 14, 2, 106, 14, 20, 108, w - 14, 20, 108);
                for (double u = 8; u < w - 4; u += 8) b.Dot(Pal.C(Ramp.White, 3), u, 36.5, 71 + (((int)u / 8) % 2) * 3);
            }
            else
            {
                // a painted wooden cradle with a bar to rock it and a lace cover
                RMat m = b.Of(Ramp.Terra, 0), trim = b.Of(Ramp.Yellow, 0);
                foreach (double v in new[] { 6.0, d - 14 })
                {
                    BedBar(b, b.WoodDark, 0, 14, w * 0.25, 1, 8, v, v + 8); BedBar(b, b.WoodDark, w * 0.25, 1, w * 0.75, 1, 8, v, v + 8); BedBar(b, b.WoodDark, w * 0.75, 1, w, 14, 8, v, v + 8);
                    b.Box(b.WoodDark, w / 2 - 6, w / 2 + 6, v, v + 8, 8, 28);
                }
                b.Hull(m, 10, 4, 26, w - 10, 4, 26, 10, d - 4, 26, w - 10, d - 4, 26, 3, 2, 56, w - 3, 2, 56, 3, d - 2, 56, w - 3, d - 2, 56);
                b.Box(trim, 2, w - 2, 1, d - 1, 54, 58);
                for (double v = 16; v < d - 10; v += 22)
                {
                    b.Dot(Pal.C(Ramp.Yellow, 3), w - 4, v, 44); b.Dot(Pal.C(Ramp.Green, 3), w - 5, v + 6, 40); b.Dot(Pal.C(Ramp.Green, 3), w - 5, v - 6, 40); b.Dot(Pal.C(Ramp.White, 3), w - 6, v, 36);
                }
                foreach (double v in new[] { 0.0, d - 7 }) { b.Box(m, w / 2 - 12, w / 2 + 12, v, v + 7, 56, 96); b.Ball(trim, w / 2, v + 3.5, 100, 7); }
                b.Rod(trim, 'v', 4, d - 8, w / 2, 92, 4);
                b.Box(b.Of(Ramp.White, -1), 5, w - 5, 8, d - 8, 56, 62);
                mattress = 62;
            }
            // pillow, a small quilt with a turned edge, and a toy rabbit or bear
            double pv = look == 2 ? 34 : look == 3 ? 12 : 9;
            BedSoft(b, b.Of(Ramp.White), w * 0.24, w * 0.76, pv, pv + 26, mattress, 9);
            double q0 = pv + 38, q1 = d - (look >= 2 ? 12 : 8);
            b.Box(b.Of(cloth), 7, w - 7, q0, q1, mattress, mattress + 7);
            b.Box(b.Of(Ramp.White), 7, w - 7, q0, q0 + 9, mattress + 7, mattress + 9);
            b.Box(b.Of(second), 7, w - 7, q1 - 18, q1 - 10, mattress + 7, mattress + 8);
            for (double u = 16; u < w - 10; u += 15) for (double v = q0 + 18; v < q1 - 22; v += 18) b.Dot(Pal.C(Ramp.White, 3), u + ((int)(v / 18) % 2) * 6, v, mattress + 8);
            double tu = w * 0.34, tv = q0 - 2;
            RMat toy = b.Seed % 2 == 0 ? b.Of(Ramp.Sand, -1) : b.Of(Ramp.Stone);
            b.Ball(toy, tu, tv, mattress + 11, 8); b.Ball(toy, tu, tv, mattress + 22, 6.5);
            b.Ball(toy, tu - 5, tv, mattress + 28, 3); b.Ball(toy, tu + 5, tv, mattress + 28, 3);
            if (b.Seed % 2 != 0) { b.Box(toy, tu - 6, tu - 2, tv - 2, tv + 2, mattress + 26, mattress + 38); b.Box(toy, tu + 2, tu + 6, tv - 2, tv + 2, mattress + 26, mattress + 38); }
            b.Dot(Pal.C(Ramp.Dark, 0), tu - 2, tv + 9, mattress + 24); b.Dot(Pal.C(Ramp.Dark, 0), tu + 2, tv + 9, mattress + 24);
            // the mobile: an arm from a corner of the head end with three little things on threads
            double mz = 122;
            RMat arm = look == 0 ? b.Of(Ramp.White) : b.WoodLight;
            b.Box(arm, 1, 7, pv - 2, pv + 4, look == 2 ? 100 : 86, mz);
            BedBar(b, arm, 4, mz - 5, w / 2 + 6, mz - 5, 6, pv - 2, pv + 4);
            b.Box(arm, w / 2 - 3, w / 2 + 3, pv, pv + 30, mz - 5, mz + 1);
            Ramp[] colours = { Ramp.Yellow, Ramp.Red, Ramp.Blue };
            double[][] hang = { new[] { w / 2 - 10, pv + 3.0 }, new[] { w / 2 + 10, pv + 14.0 }, new[] { w / 2 - 2, pv + 30.0 } };
            for (int k = 0; k < 3; k++)
            {
                b.Dot(Pal.C(Ramp.Steel, 1), hang[k][0], hang[k][1], mz - 10);
                b.Dot(Pal.C(Ramp.Steel, 1), hang[k][0], hang[k][1], mz - 14);
                b.Ball(b.Of(colours[(k + b.Seed % 16) % 3]), hang[k][0], hang[k][1], mz - 21 - (k % 2) * 5, 6);
            }
        }

        // ---------- the bedside table with its lamp ----------

        // a straight row of single pixels: a seam or a handle that stays one pixel thin at any angle
        static void BedStitch(HomeBrush b, int rgb, double u0, double v0, double u1, double v1, double z)
        {
            double len = Math.Max(Math.Abs(u1 - u0), Math.Abs(v1 - v0));
            int n = Math.Max(1, (int)Math.Ceiling(len / 3.0));
            for (int k = 0; k <= n; k++) b.Dot(rgb, u0 + (u1 - u0) * k / n, v0 + (v1 - v0) * k / n, z);
        }

        // a drawer front that stands out of the body, with a dark line round it and a handle
        static void BedDrawer(HomeBrush b, RMat face, int line, double u0, double u1, double front, double z0, double z1, bool knob)
        {
            b.Box(face, u0, u1, front, front + 2.5, z0, z1);
            double v = front + 3, mid = (u0 + u1) / 2, h = (z0 + z1) / 2;
            BedStitch(b, line, u0, v, u1, v, z0 - 1);
            BedStitch(b, line, u0, v, u1, v, z1 + 1);
            // a short brass handle: a long dark one read as a pair of eyes
            if (knob) b.Ball(b.Of(Ramp.White), mid, front + 3, h, 4);
            else BedStitch(b, Pal.C(Ramp.Yellow, 1), mid - 4, v + 0.5, mid + 4, v + 0.5, h);
        }

        static void BedsideTable(HomeBrush b)
        {
            int look = b.Style % 6, seed = b.Seed % 16;
            double w = b.W, d = b.D, top = 55;
            // painted in the colour of the cabinet fronts: a body in the wood of the floor is only an outline on it
            Ramp wood = b.Colors.Wood;
            Ramp paint = look == 5 ? Ramp.White : b.Colors.Front == wood || b.Colors.Front == Ramp.Wood ? Ramp.Cream : b.Colors.Front;
            bool light = paint == Ramp.White || paint == Ramp.Cream || paint == Ramp.Stone || paint == Ramp.Yellow;
            Ramp playful = b.Colors.Accent == Ramp.White || b.Colors.Accent == Ramp.Dark || b.Colors.Accent == b.Colors.Fabric ? Ramp.Yellow : b.Colors.Accent;
            int line = Pal.C(paint, 0);
            RMat body = b.Of(paint);
            RMat face = look == 5 ? b.Of(b.Colors.Fabric) : b.Of(paint, 1);
            double front = d - 5;
            b.Shadow();
            if (look == 0 || look == 5)
            {
                // two drawers on a plinth set back; the one for children has a colour on each and round knobs
                b.Box(b.Of(Ramp.Dark), 4, w - 4, 3, d - 8, 0, 6);
                b.Box(body, 1, w - 1, 0, front, 6, top - 5);
                BedDrawer(b, face, line, 5, w - 5, front, 10, 27, look == 5);
                BedDrawer(b, look == 5 ? b.Of(playful) : face, line, 5, w - 5, front, 31, 46, look == 5);
            }
            else if (look == 1)
            {
                // on slanting legs: a drawer above an open niche with a book in it
                BedLeg(b, b.WoodDark, 8, 8, -4, 20); BedLeg(b, b.WoodDark, w - 8, 8, 4, 20); BedLeg(b, b.WoodDark, 8, d - 11, -4, 20); BedLeg(b, b.WoodDark, w - 8, d - 11, 4, 20);
                b.Box(body, 0, w, 0, front, 18, 23);
                b.Box(b.Of(paint, -2), 1, w - 1, 0, 4, 23, 35);
                b.Box(body, 0, 6, 0, front, 23, 35); b.Box(body, w - 6, w, 0, front, 23, 35);
                b.Box(b.Of(seed % 2 == 0 ? Ramp.Red : Ramp.Blue), 12, w - 14, 10, front - 2, 23, 30);
                b.Box(b.Of(Ramp.White), 13, w - 15, front - 2, front - 1, 24.5, 28.5);
                b.Box(body, 0, w, 0, front, 35, top - 5);
                BedDrawer(b, face, line, 4, w - 4, front, 37, 47, false);
            }
            else if (look == 2)
            {
                // old style: curved legs, a shaped apron and brass handles
                foreach (double u in new[] { 2.0, w - 10 })
                    foreach (double v in new[] { 1.0, d - 12 })
                    {
                        double outwards = u < w / 2 ? -3 : 3;
                        b.Hull(b.WoodDark, u + outwards, v, 0, u + 6 + outwards, v, 0, u + outwards, v + 6, 0, u + 6 + outwards, v + 6, 0, u - outwards * 0.6, v, 8, u + 7 - outwards * 0.6, v + 7, 8, u, v, 16, u + 8, v + 8, 16, u + 8, v, 16, u, v + 8, 16);
                    }
                b.Box(body, 2, w - 2, 1, front, 15, top - 5);
                b.Hull(b.WoodDark, 9, front, 15, w - 9, front, 15, 9, front + 1.5, 15, w - 9, front + 1.5, 15, w * 0.4, front, 9, w * 0.6, front, 9, w * 0.4, front + 1.5, 9, w * 0.6, front + 1.5, 9);
                for (int k = 0; k < 2; k++)
                {
                    double z = 18 + k * 16;
                    b.Box(face, 6, w - 6, front, front + 2.5, z, z + 13);
                    BedStitch(b, line, 6, front + 3, w - 6, front + 3, z - 1.5);
                    BedStitch(b, Pal.C(Ramp.Yellow, 1), w / 2 - 4, front + 3.5, w / 2 + 4, front + 3.5, z + 7);
                }
            }
            else if (look == 3)
            {
                // two drawers in a box hung on the wall
                b.Box(body, 0, w, 0, front, 18, top - 5);
                b.Box(b.WoodDark, -0.4, w + 0.4, -0.4, front + 0.4, 15, 20);
                BedDrawer(b, face, line, 4, w - 4, front, 23, 33, false);
                BedDrawer(b, face, line, 4, w - 4, front, 37, 47, false);
            }
            else if (look == 4)
            {
                // an open table on four straight legs: a basket on the shelf below, a shallow drawer under the top
                foreach (double u in new[] { 1.0, w - 8 })
                    foreach (double v in new[] { 1.0, d - 10 }) b.Box(b.Of(paint, -1), u, u + 8, v, v + 8, 0, top - 5);
                b.Box(body, 4, w - 4, 4, d - 6, 14, 19);
                b.Box(b.Of(Ramp.Sand, -1), 14, w - 14, 10, d - 12, 19, 32);
                b.Box(b.Of(Ramp.Sand, 1), 12, w - 12, 8, d - 10, 29, 33);
                for (double u = 17; u < w - 14; u += 7) b.Dot(Pal.C(Ramp.Wood, 1), u, d - 11.5, 23 + ((int)(u / 7) % 2) * 3);
                b.Box(body, 2, w - 2, 2, front - 1, 39, top - 5);
                BedDrawer(b, face, line, 10, w - 10, front - 1, 41, 47, false);
            }
            if (look != 4)
            {
                // a seam round the two sides and the back, so that no face that can be seen is bare
                double z = look == 1 ? 42 : 29, at = look == 2 ? 2 : look == 0 || look == 5 ? 1 : 0;
                BedStitch(b, line, at - 0.5, 6, at - 0.5, front - 6, z);
                BedStitch(b, line, w - at + 0.5, 6, w - at + 0.5, front - 6, z);
                BedStitch(b, line, 7, -0.5, w - 7, -0.5, z);
            }
            // the top, a little wider than the body, with a dark line under its edge
            b.Box(b.Of(paint, -2), 0, w, 0, d - 2, top - 6, top - 3);
            b.Box(look == 5 ? b.Of(playful) : b.Of(paint, 1), -0.6, w + 0.6, -0.4, d - 0.6, top - 3, top);
            // the shade never in the colour of the body under it
            Ramp shade = Ramp.Cream;
            if (light)
            {
                shade = b.Colors.Fabric;
                if (shade == paint || shade == Ramp.White || shade == Ramp.Cream || shade == Ramp.Sand || shade == Ramp.Stone || shade == wood) shade = Ramp.Red;
            }
            if (look == 5) shade = b.Colors.Fabric == Ramp.White ? Ramp.Red : b.Colors.Fabric;
            BedLamp(b, 20, 20, top, (seed + look) % 4, shade);
            // what lies beside the lamp: an alarm clock, a book with glasses on it, a glass of water or a telephone
            int thing = (seed + look / 2) % 4;
            double u0 = w - 12, v0 = d - 14;
            if (thing == 0)
            {
                b.Ball(b.Of(Ramp.Red), u0, v0, top + 8, 7.5);
                b.Ball(b.Of(Ramp.White), u0 + 1, v0 + 3.5, top + 8, 5.2);
                b.Ball(b.Of(Ramp.Steel), u0 - 5, v0, top + 16, 3); b.Ball(b.Of(Ramp.Steel), u0 + 5, v0, top + 16, 3);
                b.Dot(Pal.C(Ramp.Dark, 0), u0 + 5, v0 + 8, top + 9);
            }
            else if (thing == 1)
            {
                b.Box(b.Of(Ramp.Blue), u0 - 10, u0 + 9, v0 - 8, v0 + 8, top, top + 6);
                b.Box(b.Of(Ramp.White), u0 - 8, u0 + 10, v0 - 7, v0 + 9, top + 1.5, top + 4.5);
                b.Box(b.Of(Ramp.Blue), u0 - 10, u0 + 9, v0 - 8, v0 + 7, top + 6, top + 7);
                b.Dot(Pal.C(Ramp.Dark, 0), u0 - 5, v0, top + 8); b.Dot(Pal.C(Ramp.Dark, 0), u0 + 3, v0, top + 8);
            }
            else if (thing == 2)
            {
                b.Post(b.Of(Ramp.Glass, 1), u0, v0, top, 15, 5, 6.5);
                b.Post(b.Of(Ramp.White), u0, v0, top + 10, 2, 6.7, 6.7);
            }
            else
            {
                b.Box(b.Of(Ramp.Dark), u0 - 5, u0 + 5, v0 - 8, v0 + 10, top, top + 4);
                b.Box(b.Night ? RMat.Lamp(0x6CC8FF) : b.Of(Ramp.Glass), u0 - 3.5, u0 + 3.5, v0 - 6, v0 + 8, top + 3, top + 4.5);
            }
        }

        // four lamps, each a thin stem and a shade that widens downwards (never a ball on a drum, which reads as a head on a body)
        static void BedLamp(HomeBrush b, double u, double v, double z, int kind, Ramp shade)
        {
            RMat cloth = b.Night ? RMat.Lamp(Pal.LampLight) : b.Of(shade);
            RMat stem = kind % 2 == 0 ? b.Of(Ramp.Dark) : b.Of(Ramp.Yellow, -1);
            b.Post(stem, u, v, z, 3.5, kind == 3 ? 10 : 8, kind == 3 ? 6 : 7);
            b.Post(stem, u, v, z + 3, 27, 3.8, 3.8);
            if (kind == 2) b.Ball(stem, u, v, z + 11, 5.5);
            double low = z + 28, high = kind == 1 ? 29 : 26, wide = kind == 3 ? 25 : 23, narrow = kind == 1 ? 9 : kind == 3 ? 13 : 11;
            b.Post(cloth, u, v, low, high, wide, narrow);
            // the binding of the shade, in a darker tone
            b.Post(b.Night ? RMat.Lamp(Pal.WarmLight) : b.Of(shade, -1), u, v, low, 3.5, wide + 0.5, wide - (wide - narrow) * 3.5 / high + 0.5);
            if (b.Night)
                for (int k = 0; k < 8; k++)
                {
                    double a = k * Math.PI / 4;
                    b.Dot(Pal.WarmLightDeep, u + Math.Cos(a) * 15, v + Math.Sin(a) * 15, z + 0.5);
                }
        }
    }
}
