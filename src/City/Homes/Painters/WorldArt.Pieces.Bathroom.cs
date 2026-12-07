// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // Bath, shower, toilet, washbasin, washing machine, laundry basket, bath mat and cabinet, and the mirror, towels and shelf on the far walls (the sizes, parts and
    // places are in Homes/Model/HomePieces.Bathroom.cs). Painters work in centimetres in the frame of the piece; see WorldArt.HomeKit.cs. Water, spray and foam show only
    // while a thing is used: an empty bath or basin is dry white porcelain with a plug hole.
    static partial class WorldArt
    {
        // ---------- cutting a piece into parts ----------

        /// <summary>
        /// A piece of several parts is built whole for every part: what belongs to another part is put in as a ghost, which hides and bounds but is not painted. So the
        /// parts, drawn one after the other (with a bather between them), join without a seam. See-through solids of other parts are left out (they hide nothing).
        /// </summary>
        sealed class BathCut
        {
            public HomeBrush B;
            public Func<double, double, string> Owner;      // which part a place (u, v) belongs to
            public double[] Us = new double[0], Vs = new double[0];
            static readonly RMat ghost = MakeGhost();
            static RMat MakeGhost() { RMat m = RMat.Fix(0); m.Ghost = true; return m; }

            public RMat Pick(RMat m, string owner) { return B.Part == owner ? m : (m.Alpha > 0 ? null : ghost); }

            public void Box(RMat m, double u0, double u1, double v0, double v1, double z0, double z1)
            {
                List<double> us = Cuts(u0, u1, Us), vs = Cuts(v0, v1, Vs);
                for (int a = 0; a + 1 < us.Count; a++)
                    for (int c = 0; c + 1 < vs.Count; c++)
                    {
                        RMat x = Pick(m, Owner((us[a] + us[a + 1]) / 2, (vs[c] + vs[c + 1]) / 2));
                        if (x != null) B.Box(x, us[a], us[a + 1], vs[c], vs[c + 1], z0, z1);
                    }
            }

            static List<double> Cuts(double a, double b, double[] at)
            {
                List<double> l = new List<double>(); l.Add(a);
                foreach (double c in at) if (c > a + 0.5 && c < b - 0.5) l.Add(c);
                l.Add(b);
                return l;
            }

            public void Hull(RMat m, string owner, params double[] p) { RMat x = Pick(m, owner); if (x != null) B.Hull(x, p); }
            public void Ball(RMat m, string owner, double u, double v, double z, double r) { RMat x = Pick(m, owner); if (x != null) B.Ball(x, u, v, z, r); }
            public void Post(RMat m, string owner, double u, double v, double z, double high, double r0, double r1) { RMat x = Pick(m, owner); if (x != null) B.Post(x, u, v, z, high, r0, r1); }
            public void Rod(RMat m, string owner, char axis, double start, double len, double a, double c, double r) { RMat x = Pick(m, owner); if (x != null) B.Rod(x, axis, start, len, a, c, r); }

            /// <summary>A wall between two outlines with the same number of corners, from z0 to z1; the outer outline is drawn in by taper at the bottom.</summary>
            public void Ring(RMat m, double[] outer, double[] inner, double z0, double z1, double taper)
            {
                int n = outer.Length / 2;
                double cu = 0, cv = 0;
                for (int k = 0; k < n; k++) { cu += outer[k * 2] / n; cv += outer[k * 2 + 1] / n; }
                for (int k = 0; k < n; k++)
                {
                    int q = (k + 1) % n;
                    double au = outer[k * 2], av = outer[k * 2 + 1], bu = outer[q * 2], bv = outer[q * 2 + 1];
                    double iu = inner[k * 2], iv = inner[k * 2 + 1], ju = inner[q * 2], jv = inner[q * 2 + 1];
                    // a straight side is cut where parts meet, so that each stretch goes to its own part
                    List<double> ts = new List<double>(); ts.Add(0);
                    if (Math.Abs(av - bv) < 0.01) foreach (double c in Us) { double t = (c - au) / (bu - au); if (t > 0.02 && t < 0.98) ts.Add(t); }
                    if (Math.Abs(au - bu) < 0.01) foreach (double c in Vs) { double t = (c - av) / (bv - av); if (t > 0.02 && t < 0.98) ts.Add(t); }
                    ts.Add(1); ts.Sort();
                    for (int s = 0; s + 1 < ts.Count; s++)
                    {
                        double t0 = ts[s], t1 = ts[s + 1];
                        double x0 = au + (bu - au) * t0, y0 = av + (bv - av) * t0, x1 = au + (bu - au) * t1, y1 = av + (bv - av) * t1;
                        double w0 = iu + (ju - iu) * t0, h0 = iv + (jv - iv) * t0, w1 = iu + (ju - iu) * t1, h1 = iv + (jv - iv) * t1;
                        string own = Owner((x0 + x1 + w0 + w1) / 4, (y0 + y1 + h0 + h1) / 4);
                        Hull(m, own, Drawn(x0, w0, cu, taper), Drawn(y0, h0, cv, taper), z0, Drawn(x1, w1, cu, taper), Drawn(y1, h1, cv, taper), z0, w1, h1, z0, w0, h0, z0,
                             x0, y0, z1, x1, y1, z1, w1, h1, z1, w0, h0, z1);
                    }
                }
            }

            // the foot of a side drawn in towards the middle, never past the inner face (it would stick into the hollow)
            static double Drawn(double x, double inner, double middle, double by)
            {
                if (by <= 0) return x;
                double d = x > middle ? Math.Max(middle, x - by) : Math.Min(middle, x + by);
                return x > inner ? Math.Max(d, inner) : Math.Min(d, inner);
            }

            /// <summary>A flat sheet filling an outline (the floor of a tub, the water in a bowl), laid in narrow strips so that it can be shared among the parts.</summary>
            public void Fill(RMat m, double[] outline, double z0, double z1)
            {
                double v0 = 1e9, v1 = -1e9;
                for (int k = 1; k < outline.Length; k += 2) { v0 = Math.Min(v0, outline[k]); v1 = Math.Max(v1, outline[k]); }
                for (double v = v0; v < v1 - 0.01; v += 4)
                {
                    double a, c;
                    if (BathAcross(outline, Math.Min(v1 - 0.1, v + 2), out a, out c)) Box(m, a, c, v, Math.Min(v1, v + 4), z0, z1);
                }
            }
        }

        // where an outline (convex) starts and ends along u at a depth v
        static bool BathAcross(double[] outline, double v, out double a, out double b)
        {
            a = 1e9; b = -1e9;
            int n = outline.Length / 2;
            for (int k = 0; k < n; k++)
            {
                int q = (k + 1) % n;
                double av = outline[k * 2 + 1], bv = outline[q * 2 + 1];
                if (Math.Abs(av - bv) < 0.01 || v < Math.Min(av, bv) || v > Math.Max(av, bv)) continue;
                double u = outline[k * 2] + (outline[q * 2] - outline[k * 2]) * (v - av) / (bv - av);
                a = Math.Min(a, u); b = Math.Max(b, u);
            }
            return b > a;
        }

        // a rectangle with its corners cut off (eight corners), as u, v pairs
        static double[] BathEight(double u0, double u1, double v0, double v1, double c)
        {
            return new[] { u0 + c, v0, u1 - c, v0, u1, v0 + c, u1, v1 - c, u1 - c, v1, u0 + c, v1, u0, v1 - c, u0, v0 + c };
        }

        // an oval, as u, v pairs
        static double[] BathOval(double cu, double cv, double ru, double rv, int sides)
        {
            double[] p = new double[sides * 2];
            for (int k = 0; k < sides; k++) { double a = (k + 0.5) * 2 * Math.PI / sides; p[k * 2] = cu + ru * Math.Cos(a); p[k * 2 + 1] = cv + rv * Math.Sin(a); }
            return p;
        }

        // the solid between two outlines of the same number of corners at two heights
        static double[] BathBetween(double[] below, double z0, double[] above, double z1)
        {
            int n = below.Length / 2;
            double[] p = new double[n * 6];
            for (int k = 0; k < n; k++)
            {
                p[k * 6] = below[k * 2]; p[k * 6 + 1] = below[k * 2 + 1]; p[k * 6 + 2] = z0;
                p[k * 6 + 3] = above[k * 2]; p[k * 6 + 4] = above[k * 2 + 1]; p[k * 6 + 5] = z1;
            }
            return p;
        }

        static RMat BathGlass(Ramp r, int bias, int alpha) { RMat m = RMat.Of(r, bias); m.Alpha = alpha; m.NoOutline = true; return m; }
        static RMat BathBare(Ramp r, int bias) { RMat m = RMat.Of(r, bias); m.NoOutline = true; return m; }

        // ---------- who bathes ----------

        // Somebody in the bath or under the shower is bare-headed, barefoot and in swimwear (bare shoulders); who they are stays. Used by HomeStyle.Cast.
        static CharacterLook Bathing(RoomPerson q, CharacterLook look)
        {
            if (!q.Arrived || q.Spot == null || (q.Spot.Group != "bath" && q.Spot.Group != "shower")) return look;
            CharacterLook l = look.Copy();
            int[] swim = { Wardrobe.Navy, Wardrobe.Teal, Wardrobe.Red, Wardrobe.Green, Wardrobe.Blue };
            l.Head = HeadGear.None; l.Scarf = -1; l.Pack = -1; l.Shoes = ShoeKind.None;
            l.Bottom = BottomKind.Swim; l.BottomColour = swim[(q.Style & 0x7FFFFFFF) % swim.Length];
            l.Top = l.Body == BodyKind.Man ? TopKind.None : TopKind.Swimsuit; l.TopColour = l.BottomColour;
            return l;
        }

        // the way towards the viewer, in the frame of a piece: +1 or -1 along u and along v
        static void BathViewer(HomeBrush b, out double su, out double sv)
        {
            double i0, j0, i1, j1, i2, j2;
            HomePieces.Turn(b.Front, b.W, b.D, 0, 0, out i0, out j0);
            HomePieces.Turn(b.Front, b.W, b.D, 10, 0, out i1, out j1);
            HomePieces.Turn(b.Front, b.W, b.D, 0, 10, out i2, out j2);
            su = Math.Sign(i1 + j1 - i0 - j0); sv = Math.Sign(i2 + j2 - i0 - j0);
        }

        // ---------- the far walls: mirror, towels, shelf ----------

        static bool BathroomWall(Iso g, Interior r, WallThing w)
        {
            if (w.Kind != HomeThing.WallMirror && w.Kind != HomeThing.TowelRail && w.Kind != HomeThing.BathShelf) return false;
            HomeLayout lay = r.Data as HomeLayout;
            HomePalette colors = HomePalette.All[(lay == null ? 0 : Math.Abs(lay.Theme)) % HomePalette.All.Length];
            int look = Math.Abs(w.Seed);
            if (w.Kind == HomeThing.WallMirror) BathMirrorOn(g, w, colors, look % 4);
            else if (w.Kind == HomeThing.TowelRail) BathTowelsOn(g, w, colors, look % 4);
            else BathShelfOn(g, w, colors, look % 3);
            return true;
        }

        // a place before a far wall: s along it (tiles), d out into the room (tiles), z up
        static Point BathAt(Iso g, WallThing w, double s, double d, double z) { return w.North ? g.Pt(s, d, z) : g.Pt(d, s, z); }

        // a flat shape on (or just before) a far wall, given as s, z pairs
        static void BathFlat(Iso g, WallThing w, double d, int rgb, params double[] sz)
        {
            Point[] p = new Point[sz.Length / 2];
            for (int k = 0; k < p.Length; k++) p[k] = BathAt(g, w, sz[k * 2], d, sz[k * 2 + 1]);
            g.Poly(rgb, p);
        }

        static void BathStroke(Iso g, WallThing w, double d, double s0, double z0, double s1, double z1, int rgb)
        {
            Point a = BathAt(g, w, s0, d, z0), b = BathAt(g, w, s1, d, z1);
            g.Line(a.X, a.Y, b.X, b.Y, rgb, 1);
        }

        // a box that stands out from a far wall: its front, its top and the end one can see, in the tones of a ramp
        static void BathWallBox(Iso g, WallThing w, double s0, double s1, double deep, double z0, double z1, Ramp r)
        {
            int front = C(r, w.North ? 2 : 1), end = C(r, w.North ? 1 : 2);
            BathFlat(g, w, deep, front, s0, z0, s1, z0, s1, z1, s0, z1);
            g.Poly(C(r, 3), BathAt(g, w, s0, 0, z1), BathAt(g, w, s1, 0, z1), BathAt(g, w, s1, deep, z1), BathAt(g, w, s0, deep, z1));
            g.Poly(end, BathAt(g, w, s1, 0, z0), BathAt(g, w, s1, deep, z0), BathAt(g, w, s1, deep, z1), BathAt(g, w, s1, 0, z1));
        }

        // an oval on a far wall
        static void BathWallOval(Iso g, WallThing w, double d, double s, double z, double rs, double rz, int rgb)
        {
            double[] p = new double[32];
            for (int k = 0; k < 16; k++) { double a = (k + 0.5) * Math.PI / 8; p[k * 2] = s + rs * Math.Cos(a); p[k * 2 + 1] = z + rz * Math.Sin(a); }
            BathFlat(g, w, d, rgb, p);
        }

        // the two slanting bands of light that tell a mirror from a pane of water
        static void BathGleam(Iso g, WallThing w, double d, double a, double b, double z0, double z1)
        {
            double wide = b - a, high = z1 - z0;
            BathStroke(g, w, d, a + wide * 0.12, z0 + high * 0.42, a + wide * 0.55, z0 + high * 0.9, C(Ramp.White, 3));
            BathStroke(g, w, d, a + wide * 0.2, z0 + high * 0.36, a + wide * 0.63, z0 + high * 0.84, C(Ramp.White, 3));
            BathStroke(g, w, d, a + wide * 0.55, z0 + high * 0.18, a + wide * 0.84, z0 + high * 0.5, C(Ramp.White, 2));
        }

        static void BathMirrorOn(Iso g, WallThing w, HomePalette colors, int look)
        {
            double a = w.A, b = w.B, z0 = w.Z0, z1 = w.Z1, mid = (a + b) / 2, wide = b - a;
            int glass = C(Ramp.Glass, 3), shade = C(Ramp.Stone, 1);
            if (look == 0)
            {
                // a bevelled mirror with a lamp bar over it
                BathFlat(g, w, 0, shade, a + 0.03, z0 - 1, b + 0.03, z0 - 1, b + 0.03, z1 - 5, a + 0.03, z1 - 5);
                BathFlat(g, w, 0, C(Ramp.White, 2), a, z0, b, z0, b, z1 - 4, a, z1 - 4);
                BathFlat(g, w, 0, glass, a + 0.04, z0 + 1, b - 0.04, z0 + 1, b - 0.04, z1 - 5, a + 0.04, z1 - 5);
                BathGleam(g, w, 0, a + 0.04, b - 0.04, z0 + 1, z1 - 5);
                BathWallBox(g, w, a + wide * 0.18, b - wide * 0.18, 0.07, z1 - 2, z1, colors.Metal);
                BathFlat(g, w, 0.07, Pal.WarmLight, a + wide * 0.22, z1 - 3, b - wide * 0.22, z1 - 3, b - wide * 0.22, z1 - 2, a + wide * 0.22, z1 - 2);
            }
            else if (look == 1)
            {
                // a round mirror in a metal frame, hung by a strap
                double rz = Math.Min((z1 - z0) / 2 - 1, wide * 13), rs = rz / 26.0, mz = z0 + rz + 1;
                BathStroke(g, w, 0, mid - rs * 0.5, mz + rz * 0.8, mid, z1, C(colors.Wood, 1));
                BathStroke(g, w, 0, mid + rs * 0.5, mz + rz * 0.8, mid, z1, C(colors.Wood, 1));
                BathWallOval(g, w, 0, mid + 0.025, mz - 1, rs + 0.04, rz + 1, shade);
                BathWallOval(g, w, 0, mid, mz, rs + 0.04, rz + 1, C(colors.Metal, 2));
                BathWallOval(g, w, 0, mid, mz, rs, rz - 0.4, glass);
                BathGleam(g, w, 0, mid - rs * 0.8, mid + rs * 0.8, mz - rz * 0.8, mz + rz * 0.8);
            }
            else if (look == 2)
            {
                // a mirrored cabinet: two doors, little knobs, a few bottles on the shelf under it
                double bottom = z0 + 4;
                BathWallBox(g, w, a, b, 0.09, bottom, z1, colors.Front);
                BathFlat(g, w, 0.09, glass, a + 0.03, bottom + 1, mid - 0.015, bottom + 1, mid - 0.015, z1 - 1.5, a + 0.03, z1 - 1.5);
                BathFlat(g, w, 0.09, C(Ramp.Glass, 2), mid + 0.015, bottom + 1, b - 0.03, bottom + 1, b - 0.03, z1 - 1.5, mid + 0.015, z1 - 1.5);
                BathGleam(g, w, 0.09, a + 0.03, mid - 0.015, bottom + 1, z1 - 1.5);
                BathStroke(g, w, 0.09, mid - 0.04, bottom + 1.5, mid - 0.04, bottom + 3, C(Ramp.Stone, 1));
                BathStroke(g, w, 0.09, mid + 0.04, bottom + 1.5, mid + 0.04, bottom + 3, C(Ramp.Stone, 1));
                BathWallBox(g, w, a, b, 0.09, z0, z0 + 1, colors.Wood);
                Ramp[] bottles = { colors.Accent, Ramp.White, colors.Fabric, Ramp.Terra };
                for (int k = 0; k < 4; k++)
                {
                    double s = a + 0.07 + k * (wide - 0.16) / 3.4;
                    BathWallBox(g, w, s, s + 0.05, 0.06, z0 + 1, z0 + (k % 2 == 0 ? 4 : 3), bottles[(k + Math.Abs(w.Seed / 4)) % 4]);
                }
            }
            else
            {
                // an arched mirror in a wooden frame with a little ledge
                double rs = wide / 2, top = z1 - Math.Min(9, rs * 24);
                BathWallOval(g, w, 0, mid + 0.025, top - 1, rs, z1 - top, shade);
                BathFlat(g, w, 0, shade, a + 0.025, z0 - 1, b + 0.025, z0 - 1, b + 0.025, top - 1, a + 0.025, top - 1);
                BathWallOval(g, w, 0, mid, top, rs, z1 - top, C(colors.Wood, 2));
                BathFlat(g, w, 0, C(colors.Wood, 2), a, z0, b, z0, b, top, a, top);
                BathWallOval(g, w, 0, mid, top, rs - 0.04, z1 - top - 1, glass);
                BathFlat(g, w, 0, glass, a + 0.04, z0 + 1.5, b - 0.04, z0 + 1.5, b - 0.04, top, a + 0.04, top);
                BathGleam(g, w, 0, a + 0.05, b - 0.05, z0 + 1.5, z1 - 3);
                BathWallBox(g, w, a - 0.02, b + 0.02, 0.07, z0 - 1, z0 + 0.5, colors.Wood);
            }
        }

        // a towel hanging over a bar: the front fold longer than the back one, a woven stripe near the hem, a fold line and a dark edge
        static void BathTowel(Iso g, WallThing w, double s0, double s1, double bar, double drop, Ramp cloth, Ramp stripe)
        {
            double d = 0.08, low = bar - drop;
            BathFlat(g, w, d * 0.5, C(cloth, 0), s0 + 0.035, low + 4, s1 + 0.035, low + 4, s1 + 0.035, bar - 1, s0 + 0.035, bar - 1);
            BathFlat(g, w, d, C(cloth, w.North ? 2 : 1), s0, low, s1, low, s1, bar + 0.5, s0, bar + 0.5);
            BathFlat(g, w, d, C(cloth, 3), s0, bar - 1, s1, bar - 1, s1, bar + 1, s0, bar + 1);
            BathFlat(g, w, d, C(stripe, stripe == Ramp.White ? 3 : 2), s0, low + 2, s1, low + 2, s1, low + 3.6, s0, low + 3.6);
            BathStroke(g, w, d, s0 + (s1 - s0) * 0.64, low + 5, s0 + (s1 - s0) * 0.64, bar - 2, C(cloth, w.North ? 1 : 0));
            int edge = C(cloth, 0);
            BathStroke(g, w, d, s0, low, s1, low, edge);
            BathStroke(g, w, d, s0, low, s0, bar, edge);
            BathStroke(g, w, d, s1, low, s1, bar, edge);
        }

        static void BathBar(Iso g, WallThing w, double a, double b, double z, Ramp metal)
        {
            foreach (double s in new[] { a + 0.01, b - 0.01 }) BathWallBox(g, w, s - 0.01, s + 0.01, 0.08, z - 0.5, z + 1, metal);
            BathStroke(g, w, 0.08, a, z + 1, b, z + 1, C(metal, 3));
            BathStroke(g, w, 0.08, a, z, b, z, C(metal, 0));
        }

        static void BathTowelsOn(Iso g, WallThing w, HomePalette colors, int look)
        {
            double a = w.A, b = w.B, z0 = w.Z0, z1 = w.Z1, wide = b - a, bar = z1 - 1;
            Ramp cloth = colors.Fabric == Ramp.Cream || colors.Fabric == Ramp.Sand ? colors.Accent : colors.Fabric;
            if (look == 0)
            {
                BathBar(g, w, a, b, bar, colors.Metal);
                BathTowel(g, w, a + wide * 0.12, b - wide * 0.12, bar, bar - z0 + 3, cloth, Ramp.White);
            }
            else if (look == 1)
            {
                BathBar(g, w, a, b, bar, colors.Metal);
                BathTowel(g, w, a + wide * 0.07, a + wide * 0.49, bar, bar - z0 + 3, Ramp.White, colors.Accent);
                BathTowel(g, w, a + wide * 0.57, b - wide * 0.07, bar, bar - z0 - 1, colors.Accent, Ramp.White);
            }
            else if (look == 2)
            {
                // a bathrobe on a hook (down to the knees) and a hand towel on a ring
                double mid = a + wide * 0.32, top = z1 + 1, low = z0 - 7, waist = (top + low) / 2;
                int body = C(cloth, w.North ? 2 : 1), edge = C(cloth, 0);
                BathWallBox(g, w, mid - 0.012, mid + 0.012, 0.08, top - 0.5, top + 1.5, colors.Metal);
                double[] robe = { mid - 0.04, top, mid + 0.04, top, mid + wide * 0.3, top - 4, mid + wide * 0.27, waist - 1, mid + wide * 0.18, waist, mid + wide * 0.22, low,
                                  mid - wide * 0.22, low, mid - wide * 0.18, waist, mid - wide * 0.27, waist - 1, mid - wide * 0.3, top - 4 };
                BathFlat(g, w, 0.07, body, robe);
                for (int k = 0; k < robe.Length; k += 2) BathStroke(g, w, 0.07, robe[k], robe[k + 1], robe[(k + 2) % robe.Length], robe[(k + 3) % robe.Length], edge);
                BathStroke(g, w, 0.075, mid - 0.04, top - 1, mid, top - 6, C(Ramp.White, 3));
                BathStroke(g, w, 0.075, mid + 0.04, top - 1, mid, top - 6, C(Ramp.White, 3));
                BathStroke(g, w, 0.08, mid - wide * 0.18, waist, mid + wide * 0.18, waist, C(Ramp.White, 3));
                BathStroke(g, w, 0.08, mid + 0.02, waist - 1, mid + 0.045, waist - 4, C(Ramp.White, 2));
                double ring = a + wide * 0.82;
                BathWallOval(g, w, 0.04, ring, z1 - 1, 0.06, 2, C(colors.Metal, 1));
                BathWallOval(g, w, 0.045, ring, z1 - 1, 0.032, 1, C(Ramp.Cream, 3));
                BathTowel(g, w, ring - wide * 0.15, ring + wide * 0.15, z1 - 2.5, z1 - z0 - 2, Ramp.White, colors.Accent);
            }
            else
            {
                // a heated ladder rail with a towel over one of its rungs
                double low = z0 - 5, top = z1 + 2;
                foreach (double s in new[] { a + 0.02, b - 0.02 })
                {
                    BathStroke(g, w, 0.06, s, low, s, top, C(colors.Metal, 1));
                    BathStroke(g, w, 0.06, s + (s < (a + b) / 2 ? 0.015 : -0.015), low, s + (s < (a + b) / 2 ? 0.015 : -0.015), top, C(colors.Metal, 3));
                }
                for (double z = low + 1; z <= top - 1; z += 3.5)
                {
                    BathStroke(g, w, 0.06, a + 0.02, z, b - 0.02, z, C(colors.Metal, 2));
                }
                BathTowel(g, w, a + wide * 0.18, a + wide * 0.72, z1 - 2, z1 - z0 - 1, cloth, Ramp.White);
            }
        }

        static void BathShelfOn(Iso g, WallThing w, HomePalette colors, int look)
        {
            double a = w.A, b = w.B, z0 = w.Z0, z1 = w.Z1, wide = b - a;
            Ramp[] things = { colors.Accent, Ramp.White, colors.Fabric, Ramp.Terra, Ramp.Sand };
            int seed = Math.Abs(w.Seed / 3);
            if (look == 2)
            {
                // a box of cubbies with rolled towels
                z0 -= 2; z1 += 2;
                BathWallBox(g, w, a, b, 0.11, z0, z1, colors.Wood);
                for (int k = 0; k < 2; k++)
                {
                    double s0 = a + 0.03 + k * (wide / 2 - 0.012), s1 = s0 + wide / 2 - 0.048;
                    BathFlat(g, w, 0.11, C(colors.Wood, 0), s0, z0 + 1.2, s1, z0 + 1.2, s1, z1 - 1.2, s0, z1 - 1.2);
                    double mid = (s0 + s1) / 2, r = Math.Min((z1 - z0 - 2.5) / 2, (s1 - s0) * 13);
                    Ramp cloth = k == 0 ? Ramp.White : colors.Accent;
                    BathWallOval(g, w, 0.12, mid, z0 + 1.2 + r, r / 24, r, C(cloth, 2));
                    BathWallOval(g, w, 0.125, mid, z0 + 1.2 + r, r / 52, r / 2, C(cloth, 0));
                    BathWallOval(g, w, 0.13, mid, z0 + 1.2 + r, r / 150, r / 6, C(cloth, 3));
                }
                return;
            }
            for (int shelf = 0; shelf < (look == 1 ? 2 : 1); shelf++)
            {
                double z = look == 0 ? z0 + 1 : shelf == 0 ? z0 - 3 : z0 + 4;
                if (look == 0)
                {
                    // a wooden board on two brackets
                    foreach (double s2 in new[] { a + 0.06, b - 0.06 }) BathWallBox(g, w, s2 - 0.012, s2 + 0.012, 0.07, z - 3, z - 1, colors.Metal);
                    BathWallBox(g, w, a, b, 0.11, z - 1, z, colors.Wood);
                }
                else
                {
                    // a thin pane of glass held at its two ends
                    g.Poly(C(Ramp.Glass, 3), BathAt(g, w, a, 0, z), BathAt(g, w, b, 0, z), BathAt(g, w, b, 0.09, z), BathAt(g, w, a, 0.09, z));
                    BathStroke(g, w, 0.09, a, z - 0.5, b, z - 0.5, C(Ramp.Glass, 1));
                    foreach (double s2 in new[] { a + 0.01, b - 0.01 }) BathWallBox(g, w, s2 - 0.01, s2 + 0.01, 0.09, z - 1, z + 1, colors.Metal);
                }
                double s = a + 0.05;
                for (int k = 0; s < b - 0.1; k++)
                {
                    int what = (seed + k + shelf * 2) % 4;
                    Ramp r = things[(seed + k * 3 + shelf) % things.Length];
                    double room = look == 1 ? 5 : z1 - z + 1;
                    if (what == 0) { BathWallBox(g, w, s, s + 0.06, 0.07, z, z + Math.Min(room, 5), r); BathWallBox(g, w, s + 0.015, s + 0.045, 0.06, z + Math.Min(room, 5), z + Math.Min(room, 6.5), Ramp.Dark); s += 0.1; }
                    else if (what == 1) { BathWallBox(g, w, s, s + 0.09, 0.08, z, z + Math.Min(room, 3), r); BathWallBox(g, w, s, s + 0.09, 0.08, z + Math.Min(room, 3), z + Math.Min(room, 3.8), Ramp.Wood); s += 0.13; }
                    else if (what == 2) { BathWallBox(g, w, s, s + 0.09, 0.08, z, z + 3, Ramp.Terra); BathWallOval(g, w, 0.08, s + 0.03, z + 4.5, 0.06, 2, C(Ramp.Leaf, 1)); BathWallOval(g, w, 0.085, s + 0.07, z + 5, 0.05, 1.8, C(Ramp.Leaf, 3)); s += 0.14; }
                    else { BathWallBox(g, w, s, s + 0.04, 0.06, z, z + Math.Min(room, 4), r); s += 0.08; }
                }
            }
        }

        static void BathroomLive(Px p, Iso g, InteriorLife life, AnimFrame f) { }

        // ---------- what stands on the floor ----------

        static void PaintBathroom(HomeBrush b)
        {
            int kind = b.Piece.Kind;
            if (kind == HomeThing.Bath || kind == HomeThing.CurtainBath) PaintBathTub(b);
            else if (kind == HomeThing.Shower) PaintBathShower(b);
            else if (kind == HomeThing.Toilet) PaintBathToilet(b);
            else if (kind == HomeThing.Basin) PaintBathBasin(b);
            else if (kind == HomeThing.Washer) PaintBathWasher(b);
            else if (kind == HomeThing.Hamper) PaintBathHamper(b);
            else if (kind == HomeThing.BathMat) PaintBathMat(b);
            else PaintBathCabinet(b);
        }

        // ---------- the bath ----------

        const double BathWater = 41;                  // how high the water stands (cm): well below the rim, so the white sides show

        // is a place on the water behind the bather (seen from the viewer)? Then it is drawn before them, else after them, over their legs
        static bool BathBehind(HomeBrush b, double u, double v, double high)
        {
            double pi, pj, ci, cj;
            HomePieces.Turn(b.Front, b.W, b.D, u, v, out pi, out pj);
            HomePieces.Turn(b.Front, b.W, b.D, HomePieces.BathSeatU, HomePieces.BathSeatV, out ci, out cj);
            double t = Math.Max(0, Math.Min(high, ((ci - pi) + (cj - pj)) / 2));           // along the line of sight from the water towards the viewer
            double di = pi + t - ci, dj = pj + t - cj;
            return di * di + dj * dj < 19 * 19;                                              // about as wide as the body that stands out of the water
        }

        static void PaintBathTub(HomeBrush b)
        {
            BathCut c = new BathCut(); c.B = b;
            double u0 = HomePieces.BathSeatU - HomePieces.BathHalf, u1 = HomePieces.BathSeatU + HomePieces.BathHalf;
            double v0 = HomePieces.BathSeatV - HomePieces.BathHalf, v1 = HomePieces.BathSeatV + HomePieces.BathHalf;
            c.Us = new[] { u0, u1 }; c.Vs = new[] { v0, v1 };
            c.Owner = delegate(double u, double v) { return v < v0 ? "back" : v >= v1 ? "front" : u < u0 ? "head" : u >= u1 ? "foot" : "floor"; };
            bool curtain = b.Piece.Kind == HomeThing.CurtainBath;
            int style = curtain ? (b.Style == 1 ? 2 : 0) : b.Style;                 // a curtain hangs round a built-in or an oval bath
            bool used = (b.State & 1) != 0;
            double W = b.W, D = b.D, floor = 22, top = HomePieces.BathHigh;
            RMat white = b.Of(Ramp.White);
            RMat inside = b.Of(Ramp.White, -1);
            if (b.Is("back")) b.S.Shadow(W / 2 * HomeScale.PxPerCm + 1, D / 2 * HomeScale.PxPerCm + 1.5, W / 2 * HomeScale.PxPerCm + 0.5, D / 2 * HomeScale.PxPerCm + 0.5);

            double[] hole;                       // the outline of the inside of the tub
            if (style == 1)
            {
                // free-standing on four brass feet, with a rolled rim
                hole = BathEight(15, W - 20, 11, D - 11, 18);
                Ramp tone = b.Colors.Accent;
                if (tone == Ramp.Dark || tone == Ramp.White || tone == Ramp.Yellow || tone == Ramp.Orange) tone = b.Colors.Fabric;
                RMat paint = b.Of((b.Seed % 16) % 3 == 0 ? Ramp.White : tone);
                c.Ring(paint, BathEight(6, W - 6, 5, D - 5, 20), BathGrown(hole, 3), 15, top - 6, 7);
                c.Ring(b.Of(Ramp.White, -1), BathGrown(hole, 3), hole, floor, top - 6, 0);                       // white enamel inside
                c.Ring(white, BathEight(2, W - 2, 1, D - 1, 22), BathEight(13, W - 17, 10, D - 10, 18), top - 6, top, 0);
                RMat brass = b.Of(Ramp.Yellow);
                foreach (double u in new[] { 22.0, W - 26 })
                    foreach (double v in new[] { 12.0, D - 12 })
                    {
                        string own = c.Owner(u, v);
                        c.Post(brass, own, u, v, 4, 15, 3.5, 7);
                        c.Ball(brass, own, u + (u < W / 2 ? -3 : 3), v + (v < D / 2 ? -3 : 3), 4, 4.5);
                    }
            }
            else if (style == 2)
            {
                // a modern free-standing oval: one smooth white shell drawn in towards the floor
                hole = BathEight(11, W - 16, 9, D - 9, 24);
                c.Ring(white, BathEight(1, W - 1, 1, D - 1, 28), BathGrown(hole, 3), 0, top - 3, 9);
                c.Ring(b.Of(Ramp.White, -1), BathGrown(hole, 3), hole, floor, top - 3, 0);                       // the shaded inside, so that the hollow is read
                c.Ring(b.Of(Ramp.White), BathEight(1, W - 1, 1, D - 1, 28), BathEight(9, W - 14, 7, D - 7, 24), top - 3, top, 0);
                c.Ring(b.Of(Ramp.Stone, 0), BathEight(11, W - 11, 11, D - 11, 22), BathEight(16, W - 20, 16, D - 16, 18), 0, 3, 0);
            }
            else
            {
                // built in: a straight white tub behind a front of tiles
                hole = BathEight(9, W - 16, 9, D - 9, 14);
                c.Ring(white, BathEight(1.5, W - 1.5, 1.5, D - 1.5, 2), hole, 0, top - 5, 0);
                c.Ring(white, BathEight(0, W, 0, D, 2), BathEight(8, W - 15, 8, D - 8, 14), top - 5, top, 0);
                Ramp tile = b.Colors.Front == Ramp.White || b.Colors.Front == Ramp.Cream ? (b.Colors.Fabric == Ramp.Sand ? Ramp.Stone : b.Colors.Fabric) : b.Colors.Front;
                RMat t0 = b.Of(tile), t1 = b.Of(tile == Ramp.Wood ? Ramp.Sand : tile, (b.Seed % 16) % 2 == 0 ? 0 : -1);
                for (int k = 0; k * 22 < W - 6; k++)                           // two rows of tiles on the front and the back, then on the ends
                    for (int row = 0; row < 2; row++)
                    {
                        double a = 3 + k * 22, e = Math.Min(W - 3, a + 20);
                        RMat m = (k + row) % 2 == 0 ? t0 : t1;
                        c.Box(m, a, e, D - 1.5, D, 6 + row * 25, 29 + row * 25);
                        c.Box(m, a, e, 0, 1.5, 6 + row * 25, 29 + row * 25);
                    }
                for (int k = 0; k * 20 < D - 8; k++)
                    for (int row = 0; row < 2; row++)
                    {
                        double a = 3 + k * 20, e = Math.Min(D - 3, a + 18);
                        RMat m = (k + row) % 2 == 0 ? t0 : t1;
                        c.Box(m, W - 1.5, W, a, e, 6 + row * 25, 29 + row * 25);
                        c.Box(m, 0, 1.5, a, e, 6 + row * 25, 29 + row * 25);
                    }
            }
            c.Fill(inside, BathGrown(hole, 2), floor - 8, floor);

            // the plug hole on the far side of the floor (so that it is seen), and the overflow under the tap
            double farV = b.SeesFront ? 26 : D - 26;
            double i0, j0, i1, j1;
            HomePieces.Turn(b.Front, W, D, 0, 0, out i0, out j0);
            HomePieces.Turn(b.Front, W, D, W, 0, out i1, out j1);
            double pu = i1 + j1 > i0 + j0 + 1 ? W * 0.5 : W - 52;                     // never hidden behind an end that is near the viewer
            c.Post(b.Of(Ramp.Steel, -1), c.Owner(pu, farV), pu, farV, floor, 1.4, 7, 7);
            c.Post(b.Of(Ramp.Dark), c.Owner(pu, farV), pu, farV, floor + 1.4, 0.6, 4, 4);
            c.Ball(b.Of(Ramp.Steel), c.Owner(W - 20, D / 2), W - 18, D / 2, 44, 4);

            // the tap at the far end: a column, a spout over the tub, two handles, and a hand shower in its cradle
            RMat metal = b.Metal;
            double tu = W - 9;
            if (style == 1) tu = W - 11;
            c.Rod(metal, c.Owner(tu, D / 2), 'u', tu - 5, 10, D / 2, top + 1, 4);
            c.Post(metal, c.Owner(tu, D / 2), tu, D / 2, top - 1, 17, 3.5, 3.5);
            c.Box(metal, tu - 19, tu + 3, D / 2 - 3, D / 2 + 3, top + 12, top + 18);
            c.Box(metal, tu - 19, tu - 13, D / 2 - 3, D / 2 + 3, top + 8, top + 12);
            c.Ball(b.Of(Ramp.Red), c.Owner(tu, D / 2 - 14), tu, D / 2 - 14, top + 5, 4.5);
            c.Ball(b.Of(Ramp.Blue), c.Owner(tu, D / 2 + 14), tu, D / 2 + 14, top + 5, 4.5);
            string hand = c.Owner(tu - 4, D - 6);
            c.Post(metal, hand, tu - 2, D - 6, top - 1, 8, 3, 3);
            c.Rod(metal, hand, 'u', tu - 18, 18, D - 6, top + 10, 3);
            c.Ball(metal, hand, tu - 19, D - 6, top + 10, 5);
            for (int k = 0; k < 5; k++) c.Ball(b.Of(Ramp.Steel, -1), c.Owner(tu + 3, D - 7 - k * 6), tu + 2 + (k == 2 ? 2 : 0), D - 7 - k * 6, top + 2 - (k == 2 ? 2 : 0), 2.4);

            // soap and bottles on the rim at the head end
            Ramp[] soap = { b.Colors.Accent == Ramp.Dark ? Ramp.Sand : b.Colors.Accent, Ramp.Terra, b.Colors.Fabric };
            for (int k = 0; k < 2; k++)
            {
                double u = (style == 0 ? 14 : 30) + k * 10, v = 5;
                RMat bottle = b.Of(soap[(b.Seed % 16 + k) % 3]);
                c.Post(bottle, c.Owner(u, v), u, v, top, k == 0 ? 14 : 11, 3.8, 3.8);
                c.Post(b.Of(Ramp.Dark, 1), c.Owner(u, v), u, v, top + (k == 0 ? 14 : 11), 3, 2, 2);
            }
            double su = style == 0 ? 36 : 52;
            c.Box(b.Of(Ramp.Yellow), su, su + 10, 2, 8, top, top + 4);

            if (used)
            {
                // the water, in strips; what lies behind the bather is drawn before them, the rest after
                RMat water = BathBare(Ramp.Water, 0);
                double[] wet = BathGrown(hole, 1);
                double du = HomePieces.BathSeatU - 44, dv = HomePieces.BathSeatV - 41;          // the foam lies round the bather
                for (double v = wet[1]; v < D - wet[1] - 0.1; v += 6)
                {
                    double a, e;
                    if (!BathAcross(wet, v + 3, out a, out e)) continue;
                    double from = a; bool behind = BathBehind(b, a + 3, v + 3, 90);
                    for (double u = a + 6; u <= e + 5.9; u += 6)
                    {
                        bool now = u < e && BathBehind(b, u + 3, v + 3, 90);
                        if (u < e && now == behind) continue;
                        RMat x = c.Pick(water, behind ? "floor" : "water");
                        if (x != null) b.Box(x, from, Math.Min(u, e), v, Math.Min(D - wet[1], v + 6), BathWater - 3, BathWater);
                        from = u; behind = now;
                    }
                }
                // ripples and a drift of foam round the bather; it keeps off the sides, so that the white walls above the water stay in sight
                RMat foam = BathBare(Ramp.White, 0), ripple = BathBare(Ramp.Water, 1);
                double[] at =
                {
                    28, 30, 7,   36, 54, 7,   55, 26, 8,   66, 33, 7,   70, 45, 9,   63, 54, 8,   48, 58, 7,   30, 48, 7,
                    80, 40, 6,   78, 52, 6,   62, 41, 7,   44, 28, 6,   92, 34, 4,   122, 32, 4
                };
                for (int k = 0; k < at.Length; k += 3)
                {
                    double u = at[k] + du, v = at[k + 1] + dv, r = at[k + 2];
                    c.Ball(foam, BathBehind(b, u, v, 90) ? "floor" : "water", u, v, BathWater + r * 0.2, r);
                }
                // and a heap of it before the bather, up to the chest
                double su0, sv0;
                BathViewer(b, out su0, out sv0);
                double[] heap = { 11, 0, 48, 10,   9, 10, 46, 8.5,   9, -10, 46, 8.5,   15, 4, 43, 8,   15, -5, 43, 7 };       // towards the viewer, aside, height, size
                for (int k = 0; k < heap.Length; k += 4)
                    c.Ball(foam, "water", HomePieces.BathSeatU + (su0 * heap[k] - sv0 * heap[k + 1]) * 0.75, HomePieces.BathSeatV + (sv0 * heap[k] + su0 * heap[k + 1]) * 0.75, heap[k + 2], heap[k + 3]);
                double[] waves = { 108, 40, 14, 128, 62, 12, 148, 44, 9 };
                for (int k = 0; k < waves.Length; k += 3)
                {
                    RMat x = c.Pick(ripple, BathBehind(b, waves[k], waves[k + 1], 90) ? "floor" : "water");
                    if (x != null) b.Box(x, waves[k], waves[k] + waves[k + 2], waves[k + 1], waves[k + 1] + 4, BathWater - 2, BathWater + 0.5);
                }
                // a yellow duck keeps the bather company
                string duck = BathBehind(b, 120, 56, 90) ? "floor" : "water";
                c.Ball(b.Of(Ramp.Yellow), duck, 120, 56, BathWater + 3, 6.5);
                c.Ball(b.Of(Ramp.Yellow), duck, 124, 56, BathWater + 10, 4.5);
                c.Box(b.Of(Ramp.Orange), 127, 132, 54, 58, BathWater + 8, BathWater + 11);
                // the tap runs a little
                RMat x2 = c.Pick(BathGlass(Ramp.Water, 1, 190), c.Owner(tu - 16, D / 2));
                if (x2 != null) b.Box(x2, tu - 18, tu - 13, D / 2 - 2.5, D / 2 + 2.5, BathWater, top + 8);
            }

            if (curtain) BathShowerCurtain(c, b, used);
        }

        // the outline drawn out from its middle by some centimetres
        static double[] BathGrown(double[] outline, double by)
        {
            int n = outline.Length / 2;
            double cu = 0, cv = 0;
            for (int k = 0; k < n; k++) { cu += outline[k * 2] / n; cv += outline[k * 2 + 1] / n; }
            double[] p = new double[outline.Length];
            for (int k = 0; k < n; k++)
            {
                p[k * 2] = outline[k * 2] + Math.Sign(outline[k * 2] - cu) * by;
                p[k * 2 + 1] = outline[k * 2 + 1] + Math.Sign(outline[k * 2 + 1] - cv) * by;
            }
            return p;
        }

        // a rail on two posts along the front of the bath, and a curtain that is gathered at the tap end until somebody draws it
        static void BathShowerCurtain(BathCut c, HomeBrush b, bool used)
        {
            double W = b.W, D = b.D;
            RMat metal = b.Metal;
            c.Box(metal, 0, 4, D - 4, D, HomePieces.BathHigh, 198);
            c.Box(metal, W - 4, W, D - 4, D, HomePieces.BathHigh, 198);
            c.Box(metal, 0, W, D - 4, D, 194, 198);
            // the shower on the wall of the tap end
            c.Box(metal, W - 5, W - 1, 1, 5, HomePieces.BathHigh, 188);
            c.Box(metal, W - 26, W - 1, 1, 5, 184, 188);
            c.Post(metal, c.Owner(W - 24, 6), W - 24, 8, 176, 8, 9, 4);
            Ramp cloth = b.Colors.Accent == Ramp.Dark ? Ramp.Blue : b.Colors.Accent;
            double from = used ? 108 : 146, step = used ? 8 : 6;                          // drawn only so far that the bather is still seen
            int n = 0;
            for (double u = from; u < W - 5; u += step, n++)
            {
                double e = Math.Min(W - 4, u + step), deep = n % 2 == 0 ? 0 : 3;
                RMat fold = b.Of(cloth, n % 2 == 0 ? 0 : -1);
                c.Box(fold, u, e, D - 5 - deep, D - 1 - deep, HomePieces.BathHigh, 192);        // its foot hangs inside the bath, out of sight
                c.Box(b.Of(Ramp.White, n % 2 == 0 ? 0 : -1), u, e, D - 5 - deep, D - 0.4 - deep, 76, 86);
                c.Box(b.Of(Ramp.Steel, 1), u + 1, u + 4, D - 4 - deep, D - deep, 192, 195);
            }
        }

        // ---------- the shower ----------

        static void PaintBathShower(HomeBrush b)
        {
            BathCut c = new BathCut(); c.B = b;
            double S = b.W, a = S / 2 - HomePieces.ShowerHalf, z = S / 2 + HomePieces.ShowerHalf;
            c.Us = new[] { a, z }; c.Vs = new[] { a, z };
            c.Owner = delegate(double u, double v) { return v < a ? "back" : v >= z ? "front" : u < a ? "left" : u >= z ? "right" : "tray"; };
            bool used = (b.State & 1) != 0;
            // which sides are far from the viewer: a far side that is not the way in is a tiled wall, every other one is glass (or a curtain)
            bool farBack = b.Front == Heading.South || b.Front == Heading.East, farLeft = b.Front == Heading.South || b.Front == Heading.West;
            bool[] tiled = { farBack, false, farLeft, !farLeft };              // back, front, left, right
            int style = b.Style;
            RMat metal = b.Metal, white = b.Of(Ramp.White);
            if (b.Is("back")) b.Shadow();

            // the tray with a raised edge, a plug hole and grips
            double[] outer = BathEight(1, S - 1, 1, S - 1, 3);
            c.Ring(white, outer, BathEight(8, S - 8, 8, S - 8, 6), 0, 9, 0);
            c.Fill(b.Of(Ramp.White, -1), BathEight(7, S - 7, 7, S - 7, 6), 0, 4);
            for (int k = 0; k < 4; k++) for (int q = 0; q < 4; q++) if ((k + q) % 2 == 0) c.Box(b.Of(Ramp.Stone, 1), 20 + k * 16, 24 + k * 16, 20 + q * 16, 24 + q * 16, 3, 4.6);
            double du = farLeft ? 24 : S - 24, dv = farBack ? 24 : S - 24;
            c.Post(b.Of(Ramp.Steel, -1), c.Owner(du, dv), du, dv, 4, 1.4, 7, 7);
            c.Post(b.Of(Ramp.Dark), c.Owner(du, dv), du, dv, 5.4, 0.6, 3.5, 3.5);

            // the tiled walls: grout behind, tiles a little before it
            Ramp tile = style == 0 ? Ramp.White : style == 1 ? (b.Colors.Fabric == Ramp.Dark || b.Colors.Fabric == Ramp.Sand ? Ramp.Sand : b.Colors.Fabric) : Ramp.Water;
            double high = 200, step = style == 2 ? 22 : 32;
            for (int side = 0; side < 4; side++)
            {
                if (!tiled[side]) continue;
                bool alongU = side < 2;
                int which = side;
                double at = which == 0 ? 0 : which == 2 ? 0 : S - 3;
                RMat grout = b.Of(Ramp.Stone, 0);
                if (alongU) c.Box(grout, 0, S, at, at + 3, 6, high); else c.Box(grout, at, at + 3, 0, S, 6, high);
                // the tiles stand only a hair before the grout: the tops of thicker ones showed as single light points, like drops of water on a dry wall
                double face = which == 3 ? at - 0.5 : at + 3;
                for (int row = 0; row * step < high - 8; row++)
                    for (double s = 3; s < S - 3; s += step)
                    {
                        double e = Math.Min(S - 2, s + step - 2.5), z0 = 8 + row * step, z1 = Math.Min(high - 1, z0 + step - 2.5);
                        int bias = style == 0 ? (row % 3 == 1 ? -1 : 0) : ((int)(s / step) + row) % 3 == 0 ? -1 : 0;
                        RMat m = row == 3 && style != 2 ? b.Of(b.Colors.Fabric == Ramp.White ? Ramp.Sea : b.Colors.Fabric) : b.Of(tile, bias);
                        if (alongU) c.Box(m, s, e, face, face + 0.5, z0, z1); else c.Box(m, face, face + 0.5, s, e, z0, z1);
                    }
                // a shelf in the wall with two bottles
                double su = alongU ? S * 0.76 : (which == 2 ? 5 : S - 12), sv = alongU ? 5 : S * 0.6;
                c.Box(metal, su - (alongU ? 11 : 0), su + (alongU ? 11 : 7), sv - (alongU ? 0 : 11), sv + (alongU ? 7 : 11), 104, 108);
                for (int k = 0; k < 2; k++)
                {
                    double bu = alongU ? su - 5 + k * 10 : su + 3.5, bv = alongU ? sv + 3.5 : sv - 5 + k * 10;
                    c.Post(b.Of(k == 0 ? Ramp.Terra : b.Colors.Accent == Ramp.Dark ? Ramp.Sand : b.Colors.Accent), c.Owner(bu, bv), bu, bv, 108, 15 - k * 4, 3.6, 3.6);
                }
            }

            // the pipe on the back with its mixer
            double pv = tiled[0] ? 7 : 3;
            c.Box(metal, S / 2 - 3, S / 2 + 3, pv - 3, pv + 3, 96, 199);
            c.Box(metal, S / 2 - 9, S / 2 + 9, pv - 3, pv + 5, 102, 110);
            c.Ball(b.Of(Ramp.Red), "back", S / 2 - 11, pv + 3, 106, 3.6);
            c.Ball(b.Of(Ramp.Blue), "back", S / 2 + 11, pv + 3, 106, 3.6);

            // the near sides: glass in a frame, or a curtain
            double cut = style == 1 ? 32 : 0;
            for (int side = 0; side < 4; side++)
            {
                if (tiled[side]) continue;
                if (style == 2) { BathCurtainSide(c, b, side, used, farBack, farLeft); continue; }
                // frosted at the height of the body on the sides before the bather, clear behind them
                bool before = side == (farBack ? 1 : 0) || side == (farLeft ? 3 : 2);
                BathGlassSide(c, b, side, cut, tiled, before, used);
            }
            if (style != 2)
            {
                if (cut > 0) BathCutCorner(c, b, cut, tiled);
                foreach (double u in new[] { 0.0, S - 4 })
                    foreach (double v in new[] { 0.0, S - 4 })
                    {
                        bool edgeU = u < 1 ? !tiled[2] : !tiled[3], edgeV = v < 1 ? !tiled[0] : !tiled[1];
                        if (!edgeU && !edgeV) continue;
                        if (cut > 0 && edgeU && edgeV) continue;                    // the rounded corner has no post
                        if ((u < 1) != farLeft && (v < 1) != farBack) continue;     // nor the corner towards the viewer: a line right across the bather
                        c.Box(metal, u, u + 4, v, v + 4, 8, 196);
                    }
            }
            else
            {
                RMat rail = used ? BathGlass(Ramp.White, 0, 130) : metal;          // pale while somebody showers, so that no dark line crosses the face
                foreach (int side in new[] { 0, 1, 2, 3 })
                {
                    if (tiled[side]) continue;
                    if (side < 2) c.Box(rail, 0, S, side == 0 ? 0 : S - 3, side == 0 ? 3 : S, 192, 196); else c.Box(rail, side == 2 ? 0 : S - 3, side == 2 ? 3 : S, 0, S, 192, 196);
                }
            }

            // over the bather: the arm and the broad head of the shower, and while it is used the water and the steam
            c.Box(metal, S / 2 - 2.5, S / 2 + 2.5, pv, S / 2, 195, 200);
            RMat x = c.Pick(metal, "spray");
            if (x != null) { b.Post(x, S / 2, S / 2, 189, 6, 14, 9); b.Post(b.Of(Ramp.Steel, -1), S / 2, S / 2, 187, 2, 13, 14); }
            if (!used) return;
            // a few clear threads of water fanning out from the head: two beside the bather, the others behind them (so that the bather is seen well)
            double wu, wv;
            BathViewer(b, out wu, out wv);
            string behind = farBack ? "back" : "front";
            double[] threads = { 0, 25,  0, -25,  -17, 14,  -17, -14,  -23, 0 };                  // towards the viewer, aside (cm, at the floor)
            for (int k = 0; k < 5; k++)
            {
                double au = wu * threads[k * 2] - wv * threads[k * 2 + 1], av = wv * threads[k * 2] + wu * threads[k * 2 + 1];
                au *= 0.75; av *= 0.75;
                RMat thread = c.Pick(BathGlass(Ramp.Water, 1, 215), k < 2 ? "spray" : behind);
                double tu = S / 2 + au * 0.35, tv = S / 2 + av * 0.35, fu = S / 2 + au, fv = S / 2 + av, r = 2.4;
                if (thread != null)
                    b.Hull(thread, tu - r, tv - r, 188, tu + r, tv - r, 188, tu + r, tv + r, 188, tu - r, tv + r, 188, fu - r, fv - r, 11, fu + r, fv - r, 11, fu + r, fv + r, 11, fu - r, fv + r, 11);
                c.Ball(BathGlass(Ramp.White, 0, 210), k < 2 ? "spray" : behind, fu, fv, 11, 3.5);
            }
        }

        // one open side of the shower: very light glass, a frosted band at the height of the body on the sides before the bather, a pale edge on top
        static void BathGlassSide(BathCut c, HomeBrush b, int side, double cut, bool[] tiled, bool frost, bool used)
        {
            double S = b.W;
            bool alongU = side < 2;
            double at = side == 0 || side == 2 ? 1 : S - 3;
            // where this side meets the other near side, the rounded cabin stops short
            double from = 3, to = S - 3;
            if (cut > 0)
            {
                if (alongU) { if (!tiled[2]) from = cut; if (!tiled[3]) to = S - cut; }
                else { if (!tiled[0]) from = cut; if (!tiled[1]) to = S - cut; }
            }
            BathPane(c, b, alongU, at, from, to, frost, !used);
            if (side == 1) c.Box(b.Metal, S * 0.7, S * 0.7 + 4, S - 1, S + 2, 76, 106);          // the handle of the door
        }

        const double BathFrostLow = 52, BathFrostHigh = 112;

        static void BathPane(BathCut c, HomeBrush b, bool alongU, double at, double from, double to, bool frost, bool glint)
        {
            RMat clear = BathGlass(Ramp.Glass, 1, 30), misted = BathGlass(Ramp.White, -1, 165);
            Action<RMat, double, double, double, double> pane = delegate(RMat m, double s0, double s1, double z0, double z1)
            {
                if (alongU) c.Box(m, s0, s1, at, at + 2, z0, z1); else c.Box(m, at, at + 2, s0, s1, z0, z1);
            };
            if (frost)
            {
                pane(clear, from, to, 9, BathFrostLow);
                pane(misted, from, to, BathFrostLow, BathFrostHigh);
                pane(clear, from, to, BathFrostHigh, 192);
            }
            else pane(clear, from, to, 9, 192);
            // one short glint up the dry glass, in steps
            if (glint)
                for (int k = 0; k < 4; k++)
                {
                    double s = from + 9 + k * 4.5;
                    if (s + 4 < to) pane(BathGlass(Ramp.White, 0, 190), s, s + 4, 142 + k * 7, 149 + k * 7);
                }
            pane(BathGlass(Ramp.White, 0, 105), from, to, 192, 196);              // only the pale edge of the glass: a metal rail would cross the face
        }

        // the corner between the two near sides, cut slantwise (the rounded cabin)
        static void BathCutCorner(BathCut c, HomeBrush b, double cut, bool[] tiled)
        {
            double S = b.W;
            bool left = !tiled[2], back = !tiled[0];
            if ((tiled[2] && tiled[3]) || (tiled[0] && tiled[1])) return;
            double u = left ? 2 : S - 2, v = back ? 2 : S - 2, du = left ? 1 : -1, dv = back ? 1 : -1;
            // is it the corner towards the viewer? Only then is it frosted
            double su, sv;
            BathViewer(b, out su, out sv);
            bool near = (left ? -1 : 1) == su && (back ? -1 : 1) == sv;
            int steps = 10;
            RMat clear = BathGlass(Ramp.Glass, 2, 36), misted = BathGlass(Ramp.White, 0, 165);
            for (int k = 0; k < steps; k++)
            {
                double a0 = (double)k / steps, a1 = (k + 1.0) / steps;
                double p0u = u + du * cut * a0, p0v = v + dv * cut * (1 - a0), p1u = u + du * cut * a1, p1v = v + dv * cut * (1 - a1);
                string own = c.Owner((p0u + p1u) / 2 - du * 6, v);
                Action<RMat, double, double> strip = delegate(RMat m, double z0, double z1)
                {
                    c.Hull(m, own, p0u, p0v, z0, p1u, p1v, z0, p0u + du * 2, p0v + dv * 2, z0, p1u + du * 2, p1v + dv * 2, z0,
                           p0u, p0v, z1, p1u, p1v, z1, p0u + du * 2, p0v + dv * 2, z1, p1u + du * 2, p1v + dv * 2, z1);
                };
                if (near) { strip(clear, 9, BathFrostLow); strip(misted, BathFrostLow, BathFrostHigh); strip(clear, BathFrostHigh, 192); }
                else strip(clear, 9, 192);
                strip(BathGlass(Ramp.White, 0, 105), 192, 196);
            }
        }

        // The curtain of the shower hangs from the rail almost to the floor. While somebody showers it is drawn half-way: from the far ends towards the corner at the
        // viewer, which stays open. Else it is gathered into one bundle at an end of the way in, tied in the middle.
        static void BathCurtainSide(BathCut c, HomeBrush b, int side, bool used, bool farBack, bool farLeft)
        {
            double S = b.W;
            bool alongU = side < 2;
            double at = side == 0 || side == 2 ? 1 : S - 5;
            Ramp cloth = b.Colors.Accent == Ramp.Dark ? Ramp.Sea : b.Colors.Accent;
            if (used)
            {
                bool before = side == (farBack ? 1 : 0) || side == (farLeft ? 3 : 2);
                bool nearAtEnd = alongU ? farLeft : farBack;                       // the corner towards the viewer is at the high end of this side
                double from = !before ? 3 : nearAtEnd ? 3 : S * 0.54, to = !before ? S - 3 : nearAtEnd ? S * 0.46 : S - 3;
                BathFolds(c, b, cloth, alongU, at, from, to, 13, 190, 8);
                return;
            }
            if (side != 1) return;
            double a = farLeft ? 3 : S - 27;
            BathFolds(c, b, cloth, alongU, at, a, a + 24, 100, 190, 4.8);                          // gathered folds under the rail
            BathFolds(c, b, cloth, alongU, at, a + 5, a + 19, 84, 100, 4.8);                       // drawn together
            c.Box(b.Of(Ramp.White), a + 3, a + 21, at - 1, at + 8, 86, 96);                        // by its tie
            BathFolds(c, b, cloth, alongU, at, a + 1, a + 23, 13, 84, 4.8);
        }

        static void BathFolds(BathCut c, HomeBrush b, Ramp cloth, bool alongU, double at, double from, double to, double z0, double z1, double step)
        {
            int n = 0;
            for (double s = from; s < to - 0.5; s += step, n++)
            {
                double e = Math.Min(to, s + step), deep = n % 2 == 0 ? 0 : 3;
                RMat fold = b.Of(cloth, n % 2 == 0 ? 0 : -1);
                if (alongU) c.Box(fold, s, e, at + deep, at + deep + 3, z0, z1); else c.Box(fold, at + deep, at + deep + 3, s, e, z0, z1);
                if (z1 < 189) continue;
                RMat ring = b.Of(Ramp.Steel, 1);
                if (n % 2 == 0) { if (alongU) c.Box(ring, s + 1, s + 4, at, at + 4, z1, z1 + 3); else c.Box(ring, at, at + 4, s + 1, s + 4, z1, z1 + 3); }
            }
        }

        // ---------- the toilet ----------

        static void PaintBathToilet(HomeBrush b)
        {
            BathCut c = new BathCut(); c.B = b;
            double tv = HomePieces.ToiletTankV, su = HomePieces.ToiletSideU, cu = HomePieces.ToiletBowlU;
            c.Us = new[] { su }; c.Vs = new[] { tv };
            c.Owner = delegate(double u, double v) { return v < tv ? "tank" : u < su ? "side" : "bowl"; };
            bool used = (b.State & 1) != 0;
            int style = b.Style;
            RMat white = b.Of(Ramp.White), metal = b.Metal;
            RMat seat = style == 2 ? b.Of(Ramp.Brick, -1) : b.Of(Ramp.White);        // mahogany, not the wood of the floor
            if (b.Is("tank")) b.S.Shadow(cu * HomeScale.PxPerCm + 0.5, 38 * HomeScale.PxPerCm + 1, 18 * HomeScale.PxPerCm, 30 * HomeScale.PxPerCm);

            if (style == 1)
            {
                // wall hung: a boxed-in cistern with a ledge, a flush plate on it, and a bowl that stands free of the floor
                c.Box(b.Front_, 14, b.W, 1.5, 17, 0, 76);
                c.Box(b.Of(Ramp.Stone, 0), 17, b.W - 3, 0, 1.5, 5, 9);                     // its back, seen when it stands before a near wall: a rail and a hatch
                c.Box(b.Of(Ramp.Stone, 1), 22, b.W - 8, 0, 1.5, 32, 58);
                c.Box(b.Of(Ramp.Stone, 0), 12.5, b.W, 0, 20, 76, 80);
                c.Box(metal, cu - 11, cu + 11, 17, 19, 56, 69);
                c.Box(b.Of(Ramp.Steel, -1), cu - 9, cu - 1, 19, 20, 58, 67);
                c.Box(b.Of(Ramp.Steel, 1), cu + 1, cu + 9, 19, 20, 58, 67);
                c.Post(b.Of(Ramp.Terra), "tank", 20, 9, 80, 8, 4, 5.5);
                c.Ball(RMat.Leaf(Ramp.Leaf), "tank", 20, 9, 92, 6);
                c.Hull(white, "bowl", BathBetween(BathOval(cu, 37, 11, 15, 10), 14, BathOval(cu, 46, 21, 24, 10), 30));
                c.Box(white, cu - 13, cu + 13, 17, 30, 18, 36);
            }
            else
            {
                // a foot on the floor that widens into the bowl, and the neck back to the wall
                c.Hull(white, "bowl", BathBetween(BathOval(cu, 42, 13, 17, 10), 0, BathOval(cu, 42, 10, 13, 10), 12));
                c.Hull(white, "bowl", BathBetween(BathOval(cu, 42, 10, 13, 10), 12, BathOval(cu, 46, 21, 24, 10), 30));
                c.Box(white, cu - 12, cu + 12, 10, 34, 0, 32);
                c.Post(b.Of(Ramp.Stone, 0), "bowl", cu - 7, 52, 0, 4, 2.6, 2.6);
                if (style == 0)
                {
                    // the cistern sits on the neck, its lid a little broader, a push button on top
                    c.Box(white, cu - 15, cu + 15, 4, 20, 30, 42);
                    c.Hull(white, "tank", BathBetween(BathEight(cu - 21, cu + 21, 1, 18, 3), 42, BathEight(cu - 22, cu + 22, 1, 19, 3), 74));
                    c.Hull(white, "tank", BathBetween(BathEight(cu - 24, cu + 24, 0, 22, 4), 74, BathEight(cu - 23, cu + 23, 1, 21, 4), 80));
                    c.Post(metal, "tank", cu, 10, 80, 2.5, 5, 5);
                    c.Box(b.Of(Ramp.Stone, 0), cu - 21, cu + 21, 18, 19.4, 72, 74);
                }
                else
                {
                    // old fashioned: a rounded cistern on a brass pipe, with a lever
                    RMat brass = b.Of(Ramp.Yellow);
                    c.Box(brass, cu - 6, cu + 6, 9, 18, 30, 50);
                    c.Hull(white, "tank", BathBetween(BathEight(cu - 19, cu + 19, 1, 19, 8), 48, BathEight(cu - 23, cu + 23, 0, 21, 8), 74));
                    c.Hull(b.Of(Ramp.Brick, -1), "tank", BathBetween(BathEight(cu - 24, cu + 24, 0, 22, 8), 74, BathEight(cu - 21, cu + 21, 2, 19, 8), 80));
                    c.Box(brass, cu + 11, cu + 22, 21, 24, 64, 68);
                    c.Ball(brass, "tank", cu + 22, 23, 66, 3.5);
                }
            }

            // the bowl: an oval wall round a dry inside, the seat on it
            c.Ring(white, BathOval(cu, 47, 22, 24, 12), BathOval(cu, 48, 15, 17, 12), 28, 38, 2);
            c.Post(b.Of(Ramp.Stone, 1), "bowl", cu, 48, 26, 4, 16, 17);
            c.Post(b.Of(Ramp.Stone, -1), "bowl", cu, 43, 30, 1, 5, 5);
            c.Ring(seat, BathOval(cu, 48, 23, 25, 12), BathOval(cu, 49, 13, 15.5, 12), 38, 42, 0);
            bool open = used || (b.Seed % 16) % 3 == 1;
            if (open)
            {
                // the lid up, leaning back against the cistern
                double[] lid = new double[12 * 6];
                for (int k = 0; k < 12; k++)
                {
                    double an = (k + 0.5) * Math.PI / 6, u = cu + 20 * Math.Cos(an), z = 59 + 18 * Math.Sin(an), v = 21 + (z < 59 ? (59 - z) * 0.1 : 0);
                    lid[k * 6] = u; lid[k * 6 + 1] = v; lid[k * 6 + 2] = z; lid[k * 6 + 3] = u; lid[k * 6 + 4] = v + 4; lid[k * 6 + 5] = z;
                }
                c.Hull(seat, "tank", lid);
                c.Box(b.Of(style == 2 ? Ramp.Brick : Ramp.Stone, 0), cu - 11, cu + 11, 25, 26, 52, 55);
            }
            else
            {
                c.Hull(seat, "bowl", BathBetween(BathOval(cu, 48, 22.5, 24.5, 12), 42, BathOval(cu, 48, 20, 22, 12), 46));
                c.Hull(style == 2 ? b.Of(Ramp.Brick, 0) : b.Of(Ramp.White), "bowl", BathBetween(BathOval(cu, 49, 13, 15, 12), 46, BathOval(cu, 49, 11, 13, 12), 47.4));
            }
            c.Box(metal, cu - 14, cu - 7, 23, 27, 40, 45);
            c.Box(metal, cu + 7, cu + 14, 23, 27, 40, 45);

            // beside it: the roll on its stand and the brush in its pot
            c.Post(metal, "side", 6, 38, 0, 2.5, 6, 6);
            c.Box(metal, 4, 8, 36, 40, 2, 62);
            c.Rod(white, "side", 'v', 38, 13, 5.5, 58, 6.5);
            c.Rod(b.Of(Ramp.Sand), "side", 'v', 49, 3, 5.5, 58, 3);
            c.Box(white, 8, 10, 40, 49, 44, 58);
            c.Post(b.Of(style == 2 ? Ramp.Terra : b.Colors.Accent == Ramp.Dark ? Ramp.Slate : b.Colors.Accent), "side", 5.5, 60, 0, 17, 5, 5.5);
            c.Box(white, 3.5, 7.5, 58, 62, 17, 34);
            c.Ball(b.Of(Ramp.Stone, 0), "side", 5.5, 60, 35, 3.2);
        }

        // ---------- the washbasin ----------

        static void PaintBathBasin(HomeBrush b)
        {
            b.Shadow();
            bool used = (b.State & 1) != 0;
            int style = b.Style;
            BathCut c = new BathCut(); c.B = b; c.Owner = delegate(double u, double v) { return "body"; };
            RMat white = b.Of(Ramp.White), inside = b.Of(Ramp.White, -1), metal = b.Metal;
            // the numbers below are for a basin 66 wide and 50 deep; it is laid out over the whole of the piece, larger beside the big-headed people
            Func<double, double, double, double[]> flat = b.S.Xf;
            double across = b.W / 66, deep = b.D / 50;
            b.S.Xf = delegate(double u, double v, double z) { return flat(u * across, v * deep, z); };
            double W = 66, rim = 84, bottom = 66;
            double[] hole;
            double back = 7;                       // where the tap stands
            double deck = rim;                     // what the tap and the cup stand on
            bool lightFront = b.Colors.Front == Ramp.White || b.Colors.Front == Ramp.Cream || b.Colors.Front == Ramp.Sand || b.Colors.Front == Ramp.Stone;
            if (style == 0)
            {
                // a broad square basin with a deep curved underside on a stout column, with a ledge and a low back rim for the tap
                c.Hull(white, "body", BathBetween(BathOval(33, 20, 18, 15, 10), 0, BathOval(33, 20, 13, 11, 10), 12));
                c.Hull(white, "body", BathBetween(BathOval(33, 20, 13, 11, 10), 12, BathOval(33, 21, 15, 13, 10), 52));
                c.Hull(white, "body", BathBetween(BathOval(33, 23, 18, 15, 8), 50, BathEight(2, W - 2, 2, 47, 7), 66));
                hole = BathEight(7, W - 7, 14, 44, 9);
                c.Ring(white, BathEight(0, W, 0, 50, 7), hole, 65, rim, 0);
                c.Fill(inside, BathGrown(hole, 1), 61, bottom);
                c.Box(white, 3, W - 3, 0, 12, rim - 4, rim + 3);
                c.Box(white, 3, W - 3, 0, 4, rim, rim + 9);
                deck = rim + 3;
            }
            else if (style == 1)
            {
                // a vanity unit: a drawer over two framed doors with long handles, dark seams between them, a counter of another tone with the basin let into it
                Ramp body = lightFront ? b.Colors.Wood : b.Colors.Front;
                bool lightBody = body == Ramp.White || body == Ramp.Cream || body == Ramp.Sand || body == Ramp.Stone;
                RMat face = b.Of(body, lightFront ? b.Colors.WoodBias : 0), shade = b.Of(body, (lightFront ? b.Colors.WoodBias : 0) - 1), pale = b.Of(body, (lightFront ? b.Colors.WoodBias : 0) + 1);
                c.Box(shade, 5, W - 5, 4, 40, 0, 8);
                c.Box(face, 1, W - 1, 1, 44, 8, 62);
                c.Box(shade, 8, W - 8, 0, 1, 15, 55);                                       // a panel in its back, seen before a near wall
                hole = BathEight(9, W - 9, 14, 43, 10);
                c.Box(face, 1, W - 1, 1, 12, 62, 77);
                c.Box(face, 1, 8, 12, 44, 62, 77);
                c.Box(face, W - 8, W - 1, 12, 44, 62, 77);
                c.Box(face, 8, W - 8, 43.8, 44, 62, 77);
                c.Ring(white, BathGrown(hole, 0.8), hole, 62, 77, 0);                          // the bowl itself, white down to its floor
                c.Box(shade, 2, W - 2, 44, 44.8, 9, 76);                                     // what shows between the fronts
                RMat seam = b.Of(body, (lightFront ? b.Colors.WoodBias : 0) - 2);
                c.Box(seam, 3, W - 3, 44.8, 47, 56, 61);                                     // the line under the drawer
                c.Box(seam, W / 2 - 3, W / 2 + 2.5, 44.8, 47, 11, 56);                       // and between the doors
                RMat handle = lightBody ? b.Of(Ramp.Dark, 1) : b.Of(Ramp.White, 0);
                c.Box(face, 3, W - 3, 44.8, 47, 61, 75);                                    // the drawer
                c.Box(handle, W / 2 - 14, W / 2 + 14, 47, 50, 66, 71);
                foreach (double u in new[] { 3.0, W / 2 + 2.5 })    // two doors, 27.5 wide each
                {
                    c.Box(face, u, u == 3.0 ? W / 2 - 3 : W - 3, 44.8, 47, 11, 56);
                    c.Box(pale, u + 6, u + 21.5, 47, 47.8, 18, 49);
                }
                c.Box(handle, W / 2 - 8, W / 2 - 3, 47, 50.5, 30, 52);
                c.Box(handle, W / 2 + 4, W / 2 + 9, 47, 50.5, 30, 52);
                RMat top = b.Of(lightBody ? Ramp.Slate : Ramp.Stone, lightBody ? 0 : 1);
                c.Box(top, 0, 8, 0, 49, 77, 84); c.Box(top, W - 8, W, 0, 49, 77, 84);
                c.Box(top, 8, W - 8, 0, 13, 77, 84); c.Box(top, 8, W - 8, 44, 49, 77, 84);
                c.Ring(white, BathEight(5, W - 5, 10, 47, 12), hole, 77, 87, 0);
                c.Fill(inside, BathGrown(hole, 1), 62, bottom);
                c.Box(top, 0, W, 0, 2.5, 84, 93);
                deck = 84;
            }
            else if (style == 2)
            {
                // a washstand: solid sides, a drawer, rolled towels in the niche under it, a stone top and a large round bowl standing on it
                foreach (double u in new[] { 0.0, W - 6 }) c.Box(b.Wood, u, u + 6, 2, 47, 0, 66);
                c.Box(b.WoodDark, 6, W - 6, 2, 6, 8, 66);
                c.Box(b.Wood, 6, W - 6, 6, 47, 8, 14);
                c.Box(b.Wood, 6, W - 6, 6, 45, 44, 66);
                c.Box(b.WoodLight, 9, W - 9, 45, 47, 48, 62);
                c.Box(metal, W / 2 - 8, W / 2 + 8, 47, 49.5, 53, 57);
                Ramp[] cloth = { Ramp.White, b.Colors.Fabric, b.Colors.Accent == Ramp.Dark ? Ramp.Sand : b.Colors.Accent };
                for (int k = 0; k < 3; k++)
                {
                    double u = 16 + k * 17, z = 24;
                    RMat t = b.Of(cloth[(b.Seed % 16 + k) % 3]);
                    c.Rod(t, "body", 'v', 10, 34, u, z, 8.5);
                    c.Rod(b.Of(cloth[(b.Seed % 16 + k) % 3], -1), "body", 'v', 44, 1.2, u, z, 5);
                    c.Rod(t, "body", 'v', 45.2, 1, u, z, 2.2);
                }
                c.Box(b.Of(Ramp.Stone, 1), -1, W + 1, 0, 49, 66, 72);
                hole = BathOval(33, 28, 23, 17, 14);
                c.Ring(white, BathOval(33, 28, 29, 22, 14), hole, 72, 89, 8);
                c.Fill(inside, BathGrown(hole, 1), 72, 75);
                bottom = 75; rim = 89; deck = 72; back = 4;
            }
            else
            {
                // a deep wall-hung basin before a tiled pipe casing (so it does not float where the wall is low), with its chrome trap and a bar for the towel
                c.Box(b.Of(Ramp.Stone, 1), 8, W - 8, 0, 7, 0, 63);
                foreach (double z in new[] { 21.0, 42.0 }) { c.Box(b.Of(Ramp.Stone, -1), 9, W - 9, 7, 7.6, z, z + 2); c.Box(b.Of(Ramp.Stone, -1), 9, W - 9, -0.8, 0, z, z + 2); }
                c.Box(b.Of(Ramp.Stone, -1), W / 2 - 1, W / 2 + 1, -0.8, 0, 1, 62);
                c.Box(b.Of(Ramp.Stone, -1), W / 2 - 1, W / 2 + 1, 7, 7.6, 1, 62);
                hole = BathEight(7, W - 7, 14, 43, 6);
                c.Ring(white, BathEight(0, W, 0, 49, 4), hole, 63, rim, 0);
                c.Fill(inside, BathGrown(hole, 1), 63, bottom);
                c.Post(metal, "body", 33, 20, 40, 23, 4, 4);
                c.Post(metal, "body", 33, 20, 34, 8, 6, 6);
                c.Rod(metal, "body", 'v', 7, 13, 33, 40, 3.5);
                c.Box(metal, 8, 11, 49, 53, 66, 72); c.Box(metal, W - 11, W - 8, 49, 53, 66, 72);
                c.Box(metal, 8, W - 8, 50, 53, 66, 70);
                c.Box(b.Fabric, 16, 42, 49.5, 54, 40, 71);
                c.Box(b.Of(Ramp.White), 16, 42, 54, 55, 46, 52);
                c.Box(b.FabricDark, 32, 34, 54, 55, 53, 66);
            }

            // the plug hole, on the half of the floor of the bowl that the near rim does not hide
            double pv = b.SeesFront ? 23 : 34;
            c.Post(b.Of(Ramp.Steel, -1), "body", 33, pv, bottom, 1.2, 4.5, 4.5);
            c.Post(b.Of(Ramp.Dark), "body", 33, pv, bottom + 1.2, 0.5, 2.2, 2.2);

            // the mixer tap with its two handles, the soap and the cup with the toothbrushes
            double spout = rim + 14;
            c.Post(metal, "body", 33, back, deck, spout - deck - 3, 3.5, 3);
            c.Box(metal, 30, 36, back - 3, back + 14, spout - 5, spout);
            c.Box(metal, 30.5, 35.5, back + 9, back + 14, spout - 8, spout - 5);
            c.Ball(metal, "body", 21, back, deck + 3, 3.8);
            c.Ball(metal, "body", 45, back, deck + 3, 3.8);
            c.Box(b.Of(Ramp.Terra), W - 12, W - 3, 4, 10, deck, deck + 4);
            c.Post(b.Of(b.Colors.Accent == Ramp.Dark ? Ramp.Sea : b.Colors.Accent), "body", 8, 7, deck, 9, 4, 4.5);
            c.Box(b.Of(Ramp.Red), 4, 7, 6, 8, deck + 9, deck + 10);
            c.Box(b.Of(Ramp.Blue), 9, 11.5, 7, 9, deck + 9, deck + 10);
            b.Dot(Pal.C(Ramp.White, 3), 5, 6, deck + 10.5);

            if (used)
            {
                // a thin thread from the tap and a little water round the plug; the white sides of the bowl stay in sight
                c.Fill(BathBare(Ramp.Water, 0), BathOval(33, pv < 28 ? 25 : 30, 10, 8, 12), bottom + 0.4, bottom + 2.4);
                c.Box(BathGlass(Ramp.Water, 1, 215), 31.2, 34.8, back + 10, back + 13.6, bottom + 2.4, spout - 8);
                c.Ball(BathBare(Ramp.White, 0), "body", 33, back + 12, bottom + 3, 2.6);
            }
        }

        // ---------- the washing machine ----------

        static void PaintBathWasher(HomeBrush b)
        {
            b.Shadow();
            bool used = (b.State & 1) != 0;
            int style = b.Style;
            double W = b.W, D = b.D, front = D - 3, top = 78;
            Ramp body = style == 1 ? Ramp.Steel : Ramp.White;
            RMat shell = b.Of(body), line = b.Of(body, -1), metal = b.Of(Ramp.Steel), dark = b.Of(Ramp.Dark, 1);
            foreach (double u in new[] { 3.0, W - 9 }) foreach (double v in new[] { 3.0, D - 11 }) b.Box(dark, u, u + 6, v, v + 6, 0, 5);
            b.Box(shell, 1, W - 1, 2, front, 4, top);
            // the front: a kick plate, a seam, and the strip of controls
            b.Box(line, 3, W - 3, front, front + 0.8, 6, 15);
            b.Box(dark, 6, 15, front + 0.8, front + 1.4, 8, 13);
            b.Box(b.Of(Ramp.Stone, 0), 1, W - 1, front, front + 0.8, 63, 65);
            b.Box(style == 1 ? b.Of(Ramp.Slate) : b.Of(Ramp.Stone, 1), 1, W - 1, front, front + 1.5, 65, top);
            b.Box(shell, 4, 22, front + 1.5, front + 3, 67, 76);                 // the drawer for the powder
            b.Box(b.Of(Ramp.Stone, 0), 7, 19, front + 3, front + 3.6, 68, 70);
            b.Rod(metal, 'v', front + 1.5, 2.5, 32, 71.5, 5.5);                  // the dial
            b.Rod(dark, 'v', front + 4, 0.6, 32, 71.5, 2);
            b.Dot(Pal.C(Ramp.White, 3), 33, front + 4.8, 74);
            b.Box(used ? RMat.Lamp(0x7CF0A0) : dark, 42, 57, front + 1.5, front + 2.4, 69, 75);
            if (used) b.Dot(0x1E5A38, 47, front + 2.8, 72);
            // the round door: a chrome ring, dark glass, and the washing going round behind it
            double cu = W / 2 - 1, cz = 39;
            b.S.Frustum(metal, 'v', cu * HomeScale.PxPerCm, cz * HomeScale.PxPerCm, front * HomeScale.PxPerCm, 3 * HomeScale.PxPerCm, 22 * HomeScale.PxPerCm, 20 * HomeScale.PxPerCm, 16);
            RMat glass = used ? BathBare(Ramp.Water, -1) : BathBare(Ramp.Slate, -1);
            b.S.Frustum(glass, 'v', cu * HomeScale.PxPerCm, cz * HomeScale.PxPerCm, front * HomeScale.PxPerCm, 4 * HomeScale.PxPerCm, 15 * HomeScale.PxPerCm, 14 * HomeScale.PxPerCm, 16);
            if (used)
            {
                RMat[] washing = { BathBare(b.Colors.Accent == Ramp.Dark ? Ramp.Red : b.Colors.Accent, 0), BathBare(Ramp.White, 0), BathBare(b.Colors.Fabric == Ramp.Dark ? Ramp.Terra : b.Colors.Fabric, 0) };
                b.Box(washing[0], cu - 10, cu + 2, front + 3.5, front + 4.8, cz - 10, cz - 1);
                b.Box(washing[2], cu - 1, cu + 10, front + 3.5, front + 4.8, cz - 6, cz + 5);
                b.Box(washing[1], cu - 7, cu + 3, front + 3.5, front + 4.8, cz + 2, cz + 8);
                b.Rod(BathBare(Ramp.White, 0), 'v', front + 4, 1.2, cu + 5, cz + 8, 2.6);
                b.Rod(BathBare(Ramp.White, 0), 'v', front + 4, 1.2, cu - 6, cz - 9, 2.2);
            }
            else
            {
                b.Box(BathBare(Ramp.Slate, 1), cu - 8, cu - 3, front + 3.5, front + 4.4, cz + 3, cz + 8);
                b.Box(BathBare(Ramp.White, 0), cu - 7, cu - 4, front + 3.8, front + 4.8, cz + 6, cz + 9);
            }
            b.Box(metal, cu + 17, cu + 22, front + 2, front + 4.5, cz - 7, cz + 7);       // the catch

            // the back, should it be seen: a darker plate, the hose and the cable
            b.Box(b.Of(body, -1), 6, W - 6, 1, 2, 12, 66);
            b.Box(dark, 10, 16, 0, 1.5, 48, 54);
            b.Box(b.Of(Ramp.Stone, 0), 11, 15, 0, 1.2, 8, 48);
            b.Box(dark, 44, 48, 0, 1.2, 4, 60);

            // the top and what lies on it
            if (style == 2)
            {
                b.Box(b.Of(Ramp.Slate, 0), 0, W, 0, D, top, 82);                  // a stone worktop (wood would merge with the floor behind it)
                b.Box(b.Of(Ramp.Sand), 34, 56, 10, 34, 82, 89);
                b.Box(b.Of(Ramp.Sand, -1), 34, 56, 34, 35, 86, 87.5);
                b.Box(b.Linen, 37, 52, 13, 30, 88, 90);
                b.Post(b.Of(Ramp.Blue), 15, 18, 82, 6, 5, 4);
            }
            else
            {
                b.Box(shell, 0, W, 0, D - 1, top, 82);
                if (style == 0)
                {
                    b.Box(b.Of(b.Colors.Accent == Ramp.Dark ? Ramp.Blue : b.Colors.Accent), 8, 20, 10, 22, 82, 88);
                    b.Box(b.Of(Ramp.Red), 11, 17, 13, 19, 88, 90);
                    b.Post(b.Of(Ramp.Sea), 29, 16, 82, 6, 4.5, 4);
                }
                else
                {
                    b.Box(b.Fabric, 26, 54, 12, 42, 82, 85);
                    b.Box(b.Linen, 28, 52, 14, 40, 85, 88);
                    b.Box(b.Accent, 30, 50, 16, 38, 88, 90);
                }
            }
        }

        // ---------- the laundry basket, the mat and the cabinet ----------

        static void PaintBathHamper(HomeBrush b)
        {
            b.Shadow();
            // drawn on a plan of 44 x 36 cm, stretched to the size of the piece
            double across = b.W / 44, deep = b.D / 36;
            Func<double, double, double, double[]> place = b.S.Xf;
            b.S.Xf = delegate(double u, double v, double z) { return place(u * across, v * deep, z); };
            BathCut c = new BathCut(); c.B = b; c.Owner = delegate(double u, double v) { return "body"; };
            Ramp cloth = b.Colors.Accent == Ramp.Dark ? Ramp.Red : b.Colors.Accent;
            if (b.Style == 0)
            {
                // wicker: bands of two tones, a rim, the lid a little askew with a sleeve hanging out
                for (int k = 0; k < 8; k++)
                {
                    double z = k * 6.5, ru = 17 + k * 0.5, rv = 13.5 + k * 0.4;
                    c.Hull(b.Of(Ramp.Sand, k % 2 == 0 ? 0 : -1), "body", BathBetween(BathOval(22, 18, ru, rv, 12), z, BathOval(22, 18, ru + 0.4, rv + 0.3, 12), z + 6.5));
                }
                for (int k = 0; k < 5; k++) c.Box(b.Of(Ramp.Wood, 0), 8 + k * 7, 10.5 + k * 7, 29 + (k == 2 ? 2 : k == 1 || k == 3 ? 1.5 : -1), 32 + (k == 2 ? 2 : k == 1 || k == 3 ? 1.5 : -1), 4, 50);
                c.Hull(b.Of(Ramp.Wood), "body", BathBetween(BathOval(22, 18, 22, 18, 12), 52, BathOval(22, 18, 22, 18, 12), 56));
                c.Box(b.Of(cloth), 26, 36, 31, 36, 38, 56);
                c.Box(b.Of(cloth, -1), 26, 36, 31, 36, 38, 42);
                c.Hull(b.Of(Ramp.Sand), "body", BathBetween(BathOval(20, 17, 19, 15, 12), 57, BathOval(20, 17, 15, 12, 12), 64));
                c.Ball(b.Of(Ramp.Wood), "body", 20, 17, 65, 3.5);
            }
            else if (b.Style == 1)
            {
                // an open plastic basket in a colour of the home, with slots to let the air in and the washing heaped over its rim
                Ramp body = b.Colors.Accent == Ramp.Dark || b.Colors.Accent == Ramp.White ? b.Colors.Fabric : b.Colors.Accent;
                c.Hull(b.Of(body), "body", BathBetween(BathEight(6, 38, 5, 31, 5), 0, BathEight(2, 42, 2, 34, 5), 50));
                for (int k = 0; k < 4; k++)
                {
                    c.Box(b.Of(body, -2), 9 + k * 7.5, 13 + k * 7.5, 30, 34.5, 14, 40);
                    c.Box(b.Of(body, -2), 38, 42.5, 6.5 + k * 6.5, 10 + k * 6.5, 14, 40);
                    c.Box(b.Of(body, -2), 9 + k * 7.5, 13 + k * 7.5, 1.5, 6, 14, 40);
                    c.Box(b.Of(body, -2), 1.5, 6, 6.5 + k * 6.5, 10 + k * 6.5, 14, 40);
                }
                c.Box(b.Of(body, 1), 0, 44, 0, 4, 48, 54); c.Box(b.Of(body, 1), 0, 44, 32, 36, 48, 54);
                c.Box(b.Of(body, 1), 0, 4, 4, 32, 48, 54); c.Box(b.Of(body, 1), 40, 44, 4, 32, 48, 54);
                c.Ball(b.Of(Ramp.White), "body", 15, 15, 53, 10);
                c.Ball(b.Of(Ramp.Red), "body", 29, 13, 52, 9);
                c.Ball(b.Of(Ramp.Sand), "body", 28, 24, 54, 10);
                c.Ball(b.Of(Ramp.Slate), "body", 16, 25, 52, 8);
                c.Ball(b.Of(Ramp.White), "body", 22, 19, 62, 7);
                c.Box(b.Of(Ramp.White), 9, 19, 34, 37.5, 28, 56);
                c.Box(b.Of(Ramp.Red), 9, 19, 34, 38, 28, 34);
            }
            else
            {
                // a linen bag on a crossed metal frame, heaped with washing
                for (int side = 0; side < 2; side++)
                {
                    double v = side == 0 ? 3 : 29;
                    c.Hull(b.Metal, "body", 1, v, 0, 5, v, 0, 39, v, 60, 43, v, 60, 1, v + 4, 0, 5, v + 4, 0, 39, v + 4, 60, 43, v + 4, 60);
                    c.Hull(b.Metal, "body", 39, v, 0, 43, v, 0, 1, v, 60, 5, v, 60, 39, v + 4, 0, 43, v + 4, 0, 1, v + 4, 60, 5, v + 4, 60);
                }
                c.Hull(b.Linen, "body", BathBetween(BathEight(7, 37, 5, 31, 6), 8, BathEight(1, 43, 3, 33, 6), 55));
                c.Hull(b.Fabric, "body", BathBetween(BathEight(3.4, 40.6, 3.2, 33.4, 6), 34, BathEight(2.8, 41.2, 2.8, 34, 6), 42));
                c.Box(b.Metal, 0, 44, 0, 4, 58, 62); c.Box(b.Metal, 0, 44, 32, 36, 58, 62);
                c.Ball(b.Of(cloth), "body", 14, 15, 56, 9);
                c.Ball(b.Of(Ramp.White), "body", 29, 20, 57, 10);
                c.Ball(b.Fabric, "body", 20, 23, 61, 8);
                c.Box(b.Fabric, 17, 26, 30, 36.5, 44, 63);
            }
        }

        static void PaintBathMat(HomeBrush b)
        {
            BathCut c = new BathCut(); c.B = b; c.Owner = delegate(double u, double v) { return "body"; };
            double W = b.W, D = b.D;
            Ramp main = b.Colors.Fabric == Ramp.Dark ? Ramp.Slate : b.Colors.Fabric, other = b.Colors.Accent == Ramp.Dark ? Ramp.Sand : b.Colors.Accent;
            RMat a = BathBare(main, 0), o = BathBare(other, 0), w = BathBare(Ramp.White, 0);
            if (b.Style == 0)
            {
                // woven, with a border and a fringe on the short ends
                c.Box(a, 4, W - 4, 0, D, 0, 3.5);
                c.Box(w, 8, W - 8, 4, D - 4, 0, 4);
                c.Box(a, 12, W - 12, 8, D - 8, 0, 4.4);
                for (int k = 0; k < 5; k++) c.Box(o, 20 + k * 7, 25 + k * 7, D / 2 - (k == 2 ? 8 : k == 1 || k == 3 ? 5 : 2), D / 2 + (k == 2 ? 8 : k == 1 || k == 3 ? 5 : 2), 0, 4.8);
                for (double v = 2; v < D - 2; v += 8) { c.Box(w, 0, 4, v, v + 4, 0, 2); c.Box(w, W - 4, W, v, v + 4, 0, 2); }
            }
            else if (b.Style == 1)
            {
                // stripes across
                for (int k = 0; k < 7; k++) c.Box(k % 2 == 0 ? a : k == 3 ? o : w, k * W / 7, (k + 1) * W / 7, 0, D, 0, 3.5);
            }
            else
            {
                // an oval of thick pile
                c.Hull(a, "body", BathBetween(BathOval(W / 2, D / 2, W / 2, D / 2, 14), 0, BathOval(W / 2, D / 2, W / 2 - 1, D / 2 - 1, 14), 3));
                c.Hull(BathBare(main, -1), "body", BathBetween(BathOval(W / 2, D / 2, W / 2 - 8, D / 2 - 7, 14), 0, BathOval(W / 2, D / 2, W / 2 - 9, D / 2 - 8, 14), 3.6));
                c.Hull(a, "body", BathBetween(BathOval(W / 2, D / 2, W / 2 - 14, D / 2 - 12, 14), 0, BathOval(W / 2, D / 2, W / 2 - 15, D / 2 - 13, 14), 4.2));
                for (int k = 0; k < 18; k++) c.Box(BathBare(main, 1), 14 + (k * 17) % 42, 17 + (k * 17) % 42, 10 + (k * 11) % 24, 13 + (k * 11) % 24, 0, 4.6);
            }
        }

        static void PaintBathCabinet(HomeBrush b)
        {
            b.Shadow();
            // drawn on a plan of 44 x 34 cm, stretched to the size of the piece
            double across = b.W / 44, deep = b.D / 34;
            Func<double, double, double, double[]> place = b.S.Xf;
            b.S.Xf = delegate(double u, double v, double z) { return place(u * across, v * deep, z); };
            BathCut c = new BathCut(); c.B = b; c.Owner = delegate(double u, double v) { return "body"; };
            double W = 44, D = 34;
            Ramp cloth = b.Colors.Accent == Ramp.Dark ? Ramp.Sand : b.Colors.Accent;
            if (b.Style == 1)
            {
                // open shelves on four posts, so that what stands on them is seen from every side: a basket, folded towels, rolled ones, bottles
                foreach (double u in new[] { 0.0, W - 4 })
                    foreach (double v in new[] { 0.0, D - 4 }) c.Box(b.WoodDark, u, u + 4, v, v + 4, 0, 172);
                foreach (double z in new[] { 8.0, 48, 88, 128, 166 })
                {
                    c.Box(b.WoodLight, 0, W, 0, D, z, z + 3);
                    c.Box(b.WoodDark, 0, W, 0, D, z - 3, z);
                }
                c.Box(b.Of(Ramp.Sand), 7, W - 7, 5, D - 5, 11, 36);
                for (int k = 0; k < 3; k++) c.Box(b.Of(Ramp.Sand, -1), 6.4, W - 6.4, 4.4, D - 4.4, 14 + k * 7, 17 + k * 7);
                for (int k = 0; k < 3; k++) c.Box(b.Of(k == 1 ? Ramp.White : cloth), 7, W - 8, 6, D - 6, 51 + k * 8, 58 + k * 8);
                foreach (double u in new[] { 13.0, 31.0 })
                {
                    RMat roll = b.Of(u < 20 ? Ramp.White : b.Colors.Fabric);
                    c.Rod(roll, "body", 'v', 4, D - 8, u, 100, 8.5);
                    c.Rod(b.Of(u < 20 ? Ramp.White : b.Colors.Fabric, -1), "body", 'v', D - 4, 1.2, u, 100, 5);
                    c.Rod(roll, "body", 'v', D - 2.8, 1, u, 100, 2.2);
                }
                Ramp[] bottles = { Ramp.Terra, Ramp.White, cloth };
                for (int k = 0; k < 3; k++)
                {
                    c.Post(b.Of(bottles[(b.Seed % 16 + k) % 3]), "body", 11 + k * 11, D / 2, 131, 22 - k * 5, 4.5, 4.5);
                    c.Post(b.Of(Ramp.Dark, 1), "body", 11 + k * 11, D / 2, 153 - k * 5, 4, 2.5, 2.5);
                }
                c.Box(b.Of(Ramp.White), 8, 26, 8, D - 8, 169, 178);
                return;
            }
            // closed: painted in a colour of the home (bare wood would be lost against a wooden floor); two doors, or a glazed door over a drawer
            bool glazed = b.Style == 2;
            Ramp body = glazed ? (b.Colors.Fabric == Ramp.Dark || b.Colors.Fabric == Ramp.White ? Ramp.Slate : b.Colors.Fabric) : b.Colors.Front;
            RMat shell = b.Of(body), panel = b.Of(body, -1), gap = b.Of(Ramp.Dark, 1), knob = b.Of(glazed || body == Ramp.White || body == Ramp.Cream ? Ramp.Yellow : Ramp.White);
            c.Box(gap, 4, W - 4, 4, D - 6, 0, 8);
            double side = D - 4;
            if (!glazed)
            {
                // an open niche with folded towels between the two doors
                c.Box(shell, 1.5, W - 1.5, 1.5, side, 8, 82);
                c.Box(shell, 1.5, W - 1.5, 1.5, side, 114, 164);
                c.Box(shell, 1.5, 5, 1.5, D - 1.5, 82, 114); c.Box(shell, W - 5, W - 1.5, 1.5, D - 1.5, 82, 114);
                c.Box(b.WoodDark, 5, W - 5, 1.5, 5, 82, 114);
                c.Box(b.WoodLight, 5, W - 5, 5, D - 1.5, 82, 86);
                for (int k = 0; k < 3; k++) c.Box(b.Of(k == 1 ? Ramp.White : cloth), 8, W - 10, 8, D - 3, 86 + k * 7, 92 + k * 7);
                c.Post(b.Of(Ramp.Terra), "body", W - 9, D - 8, 86, 17, 3.5, 3.5);
            }
            else
            {
                // the upper part is open behind its glass door
                c.Box(shell, 1.5, W - 1.5, 1.5, side, 8, 92);
                c.Box(shell, 1.5, 5, 1.5, side, 92, 164); c.Box(shell, W - 5, W - 1.5, 1.5, side, 92, 164);
                c.Box(b.Of(Ramp.White, -1), 5, W - 5, 1.5, 5, 92, 164);
                c.Box(shell, 5, W - 5, 5, side, 160, 164);
                c.Box(shell, 5, W - 5, 5, D - 7, 126, 130);
                for (int k = 0; k < 3; k++) c.Box(b.Of(k == 1 ? cloth : Ramp.White), 8, W - 16, 8, D - 7, 92 + k * 7, 98 + k * 7);
                c.Post(b.Of(Ramp.Terra), "body", W - 11, D / 2, 92, 18, 4, 4);
                c.Post(b.Of(cloth), "body", 12, D / 2, 130, 17, 5, 4);
                c.Post(b.Of(Ramp.White), "body", 24, D / 2 + 3, 130, 12, 5, 5);
                c.Post(b.Of(Ramp.Sea), "body", 34, D / 2, 130, 21, 3.5, 3.5);
            }
            // the sides and the back are framed too
            foreach (double z in new[] { 14.0, 94 })
            {
                double high = z < 50 ? 68 : 64;
                if (!(glazed && z > 50))
                {
                    c.Box(panel, 0.3, 1.5, 7, side - 6, z, z + high);
                    c.Box(panel, W - 1.5, W - 0.3, 7, side - 6, z, z + high);
                }
                c.Box(panel, 7, W - 7, 0.3, 1.5, z, z + high);
            }
            c.Box(shell, 0, W, 0, D, 164, 170);
            c.Box(panel, 2, W - 2, 2, D - 2, 170, 172);
            if (!glazed)
            {
                foreach (double z in new[] { 10.0, 114 })
                {
                    double high = z < 50 ? 72 : 50;
                    c.Box(shell, 1.5, W - 1.5, side, D - 1.5, z, z + high);
                    c.Box(panel, 8, W - 8, D - 1.5, D - 0.5, z + 8, z + high - 8);
                    c.Box(knob, W - 12, W - 6, D - 1.5, D + 1.5, z < 50 ? z + 46 : z + 8, z < 50 ? z + 62 : z + 24);
                }
            }
            else
            {
                // a glazed door above, a drawer and a door below
                c.Box(shell, 1.5, 8, side, D - 1.5, 94, 162); c.Box(shell, W - 8, W - 1.5, side, D - 1.5, 94, 162);
                c.Box(shell, 8, W - 8, side, D - 1.5, 94, 101); c.Box(shell, 8, W - 8, side, D - 1.5, 155, 162);
                c.Box(BathGlass(Ramp.Glass, 1, 70), 8, W - 8, D - 3, D - 2, 101, 155);
                for (int k = 0; k < 4; k++) c.Box(BathGlass(Ramp.White, 0, 190), 12 + k * 3.5, 16 + k * 3.5, D - 2, D - 1.2, 128 + k * 5, 134 + k * 5);
                c.Box(knob, W - 8, W - 4, D - 1.5, D + 1.5, 114, 132);
                c.Box(shell, 1.5, W - 1.5, side, D - 1.5, 66, 88);
                c.Box(knob, W / 2 - 9, W / 2 + 9, D - 1.5, D + 1.5, 74, 80);
                c.Box(gap, 2, W - 2, side, D - 2, 60, 66);
                c.Box(shell, 1.5, W - 1.5, side, D - 1.5, 10, 60);
                c.Box(panel, 9, W - 9, D - 1.5, D - 0.5, 18, 52);
                c.Box(knob, W - 12, W - 6, D - 1.5, D + 1.5, 36, 52);
            }
        }
    }
}
