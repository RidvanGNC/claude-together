// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace ClaudeTogether
{
    // The mountains round the map, painted pixel by pixel like pixel art: a height field seen from the isometric camera, each cell painted as a column in the order
    // from the back to the front. The ground is grass and brown earth in clusters, with dithered edges between them and the grey rock of the steep slopes; on it lie
    // pebbles, bushes, tufts, a few flowers and small trees, each put on the picture in the turn of its cell so that what stands behind a bump is hidden by it.
    static partial class WorldArt
    {
        const int MtnPeriod = 648;                                        // the shape of a piece of the wall repeats after three pieces (pixels along the edge)

        static double Rnd(int x, int y, int s) { return (City.Hash(x, y, s) & 0x7FFF) / 32767.0; }
        static double Smooth(double t) { return t * t * (3 - 2 * t); }

        /// <summary>Value noise along an edge that repeats every <see cref="MtnPeriod"/> pixels (cs must divide it): the pieces of the wall fit together.</summary>
        static double PNoise(double a, double b, double cs, int seed)
        {
            int nx = (int)Math.Round(MtnPeriod / cs);
            double x = a / cs, y = b / cs;
            int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y);
            double fx = Smooth(x - ix), fy = Smooth(y - iy);
            int x0 = ((ix % nx) + nx) % nx, x1 = (x0 + 1) % nx;
            double v00 = Rnd(x0, iy, seed), v10 = Rnd(x1, iy, seed), v01 = Rnd(x0, iy + 1, seed), v11 = Rnd(x1, iy + 1, seed);
            return (v00 * (1 - fx) + v10 * fx) * (1 - fy) + (v01 * (1 - fx) + v11 * fx) * fy;
        }

        static double PFbm(double a, double b, double cs, int seed) { return PNoise(a, b, cs, seed) * 0.55 + PNoise(a, b, cs / 2, seed + 1) * 0.3 + PNoise(a, b, cs / 4, seed + 2) * 0.15; }

        static readonly double[] Bayer = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
        static double Dither(int x, int y) { return (Bayer[(y & 3) * 4 + (x & 3)] + 0.5) / 16.0; }

        sealed class TerrainBuf
        {
            public int W, H, Ax, Ay;
            public int[] Pix;
            public TerrainBuf(int minX, int maxX, int minY, int maxY) { Ax = -minX + 2; Ay = -minY + 2; W = maxX - minX + 5; H = maxY - minY + 5; Pix = new int[W * H]; }
            public void Set(int sx, int sy, int rgb)
            {
                int x = sx + Ax, y = sy + Ay;
                if (x < 0 || y < 0 || x >= W || y >= H) return;
                Pix[y * W + x] = unchecked((int)0xFF000000) | rgb;
            }
            public Sprite ToSprite()
            {
                Sprite sp = new Sprite();
                sp.Bmp = new Bitmap(W, H, PixelFormat.Format32bppPArgb);
                BitmapData bd = sp.Bmp.LockBits(new Rectangle(0, 0, W, H), ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
                Marshal.Copy(Pix, 0, bd.Scan0, Pix.Length);
                sp.Bmp.UnlockBits(bd);
                sp.Ax = Ax; sp.Ay = Ay;
                sp.Step = CacheStep;
                return sp;
            }
        }

        delegate double HeightFn(int a, int b);

        /// <summary>How a piece of terrain is painted.</summary>
        sealed class TerrainStyle
        {
            public int Seed;
            public double AOff;                // the place of the piece along the edge (pixels), so that the noise and the details run on from piece to piece
            public double HMax = 200;          // an upper bound of the heights (for the size of the picture)
            public double Haze;                // 0 to 1: far mountains are paler and bluer
            public double Density = 1;         // of the details
            public int FaceTone = 2;           // how bright a cliff that looks towards the camera is (tone of its rock)
            public int Arch, Orient;           // the tunnel in the face of the cliff: 0 none, 1 a gate for people, 2 an arch for cars; the edge it is on
            public double RoadV0, RoadW;
        }

        static int Haze(int rgb, double f)
        {
            if (f <= 0) return rgb;
            int r = (rgb >> 16) & 255, g = (rgb >> 8) & 255, b = rgb & 255;
            int tr = 0x86, tg = 0x9E, tb = 0xB8;
            r = (int)(r + (tr - r) * f); g = (int)(g + (tg - g) * f); b = (int)(b + (tb - b) * f);
            return (r << 16) | (g << 8) | b;
        }

        static int Tone(Ramp r, int t, TerrainStyle st) { return Haze(Pal.C(r, Math.Max(0, Math.Min(3, t))), st.Haze); }

        /// <summary>Paints a height field of L x D pixels (along the edge, away from its face) and returns it as a sprite whose origin is the corner of the piece.</summary>
        static Sprite PaintTerrain(int orient, int D, int L, HeightFn hf, TerrainStyle st)
        {
            int ai0 = -1, bi0 = -1;
            double[,] hg = new double[L + 2, D + 2];
            for (int a = -1; a <= L; a++)
                for (int b = -1; b <= D; b++)
                    hg[a + 1, b + 1] = b < 0 ? 0 : hf(a, b);
            // the way a cell of the piece (a along the edge, b away from the face) lies on the ground (iw, jw: pixels along i and j)
            Func<int, int, int> iwOf = delegate(int a, int b) { return orient == 1 ? a : (orient == 0 ? D - b : b); };
            Func<int, int, int> jwOf = delegate(int a, int b) { return orient == 1 ? D - b : a; };
            int minX = int.MaxValue, maxX = int.MinValue, minY = int.MaxValue, maxY = int.MinValue;
            foreach (int a in new[] { 0, L }) foreach (int b in new[] { 0, D }) foreach (double z in new[] { 0.0, st.HMax })
            {
                int iw = iwOf(a, b), jw = jwOf(a, b);
                minX = Math.Min(minX, iw - jw); maxX = Math.Max(maxX, iw - jw);
                minY = Math.Min(minY, (int)Math.Floor((iw + jw) / 2.0 - z)); maxY = Math.Max(maxY, (iw + jw) / 2 + 2);
            }
            TerrainBuf buf = new TerrainBuf(minX, maxX, minY, maxY);
            int iwMin = Math.Min(iwOf(0, 0), Math.Min(iwOf(L, 0), Math.Min(iwOf(0, D), iwOf(L, D)))), iwMax = Math.Max(iwOf(0, 0), Math.Max(iwOf(L, 0), Math.Max(iwOf(0, D), iwOf(L, D))));
            int jwMin = Math.Min(jwOf(0, 0), Math.Min(jwOf(L, 0), Math.Min(jwOf(0, D), jwOf(L, D)))), jwMax = Math.Max(jwOf(0, 0), Math.Max(jwOf(L, 0), Math.Max(jwOf(0, D), jwOf(L, D))));
            Func<int, int, double> hAt = delegate(int iw, int jw)
            {
                int a, b;
                if (orient == 1) { a = iw; b = D - jw; } else if (orient == 0) { b = D - iw; a = jw; } else { b = iw; a = jw; }
                if (a < -1) a = -1; if (a > L) a = L; if (b < -1) b = -1; if (b > D) b = D;
                return hg[a + 1, b + 1];
            };
            double hRef = Math.Max(60, st.HMax - 30);
            for (int s = iwMin + jwMin; s <= iwMax + jwMax; s++)
                for (int iw = Math.Max(iwMin, s - jwMax); iw <= Math.Min(iwMax, s - jwMin); iw++)
                {
                    int jw = s - iw, a, b;
                    if (orient == 1) { a = iw; b = D - jw; } else if (orient == 0) { b = D - iw; a = jw; } else { b = iw; a = jw; }
                    if (a < 0 || a >= L || b < 0 || b >= D) continue;
                    double h = hg[a + 1, b + 1];
                    double gi = (hAt(iw + 1, jw) - hAt(iw - 1, jw)) / 2, gj = (hAt(iw, jw + 1) - hAt(iw, jw - 1)) / 2;
                    double drop = h - Math.Min(hAt(iw + 1, jw), hAt(iw, jw + 1));
                    double slope = Math.Sqrt(gi * gi + gj * gj);
                    double len = Math.Sqrt(gi * gi + gj * gj + 1);
                    double light = (-gi * 0.15 - gj * 0.65 + 0.75) / len;
                    int x = iw - jw, yBase = (iw + jw) >> 1, ytop = yBase - (int)Math.Round(h);
                    double aAbs = st.AOff + a;
                    double dth = Dither(x, yBase);
                    int tone = (int)Math.Floor((light - 0.32) * 6.2 + (dth - 0.5) * 0.9);
                    // what the ground is made of: grass in the lowlands and in the moist places, brown earth in patches, grey rock where it is steep and high
                    double zr = h / hRef, mois = PFbm(aAbs, b, 54, st.Seed + 7);
                    double score = slope * 0.5 + zr * 0.45 + (mois - 0.5) * 0.55 + (dth - 0.5) * 0.14;
                    int kind = score > 1.0 ? 2 : (score > 0.62 ? 1 : 0);                                        // 0 grass, 1 earth, 2 rock
                    if (kind == 0 && PNoise(aAbs, b, 27, st.Seed + 11) > 0.7 && slope < 1.3) kind = 1;       // patches of bare earth in the grass
                    bool lush = PNoise(aAbs, b, 36, st.Seed + 13) > 0.58;
                    int top, steepRows = drop > 5.5 ? 2 : 1000;
                    switch (kind)
                    {
                        case 0: top = Tone(lush ? Ramp.Leaf : Ramp.Grass, tone, st); break;
                        case 1: top = Tone(Ramp.Wood, tone, st); break;
                        default:
                            {
                                double cl = PNoise(aAbs, b, 9, st.Seed + 17);                                              // clusters of lighter and darker stone, and crevices
                                int rt = tone + (cl > 0.62 ? 1 : (cl < 0.3 ? -1 : 0));
                                if (Rnd(a >> 1, b >> 1, st.Seed + 19) < 0.07) rt = 0;
                                top = Tone(Ramp.Stone, rt, st);
                                break;
                            }
                    }
                    int yFoot = yBase + 1;
                    for (int y = ytop; y <= yFoot; y++)
                    {
                        int k = y - ytop;
                        if (k < steepRows) { buf.Set(x, y, top); continue; }
                        buf.Set(x, y, FaceColour(aAbs, h - k, x, st));
                    }
                    // the things that lie on it
                    if (slope < 1.7) Details(buf, x, ytop, a, b, aAbs, h, hRef, kind, lush, slope, st);
                }
            if (st.Arch > 0 && st.Orient != 2) PaintTunnel(buf, orient, D, st);
            return buf.ToSprite();
        }

        /// <summary>The face of a cliff: strata of grey stone and brown earth, a ledge now and then, dark cracks, a little moss.</summary>
        static int FaceColour(double aAbs, double z, int x, TerrainStyle st)
        {
            int band = (int)Math.Floor(z / 4.5 + PNoise(aAbs, 0, 36, st.Seed + 21) * 2.2);
            bool earth = (band & 3) == 1;
            int t = ((band & 3) == 0 ? st.FaceTone : ((band & 3) == 2 ? st.FaceTone - 1 : st.FaceTone));
            int ax = (int)aAbs;
            double r = Rnd(ax / 2, (int)Math.Floor(z / 2), st.Seed + 23);
            if (Rnd(ax / 3, 7, st.Seed + 25) < 0.1 && r < 0.8) t = 0;                       // a crack
            else if (r < 0.06) t++;                                                          // a lighter chip
            else if (r > 0.95) return Tone(Ramp.Leaf, 1, st);                                // moss
            if ((band & 1) == 0 && Rnd(ax, (int)Math.Floor(z / 4.5), st.Seed + 27) < 0.35) t--;     // the shadow under a ledge
            return Tone(earth ? Ramp.Wood : Ramp.Stone, t, st);
        }

        // ---------- details ----------

        static void Details(TerrainBuf buf, int x, int ytop, int a, int b, double aAbs, double h, double hRef, int kind, bool lush, double slope, TerrainStyle st)
        {
            double r = Rnd((int)aAbs, b, st.Seed + 31), d = st.Density, zr = h / hRef;
            if (kind == 0)
            {
                if (r < 0.0035 * d) { if (zr > 0.3 || Rnd((int)aAbs, b, 5) < 0.5) Pine(buf, x, ytop, 9 + (int)(Rnd(a, b, 3) * 7), st); else RoundTree(buf, x, ytop, st); }
                else if (r < 0.012 * d) Bush(buf, x, ytop, lush, st);
                else if (r < 0.02) { int[] cols = { 0xF2C94C, 0xFFFFFF, 0xE46B8A, 0xF2C94C }; buf.Set(x, ytop - 1, Haze(Pal.Shift(cols[(a + b) & 3]), st.Haze)); }
                else if (r < 0.075) { buf.Set(x, ytop - 1, Tone(Ramp.Grass, 3, st)); buf.Set(x, ytop - 2, Tone(Ramp.Grass, 3, st)); if ((a & 1) == 0) buf.Set(x + 1, ytop - 1, Tone(Ramp.Grass, 3, st)); }
            }
            else if (kind == 1)
            {
                if (r < 0.03) Pebbles(buf, x, ytop, st);
                else if (r < 0.04 * d) Bush(buf, x, ytop, false, st);
                else if (r < 0.08) { buf.Set(x, ytop - 1, Tone(Ramp.Sand, 1, st)); buf.Set(x + 1, ytop - 1, Tone(Ramp.Wood, 3, st)); }
            }
            else
            {
                if (r < 0.04) Pebbles(buf, x, ytop, st);
                else if (r < 0.048 * d) Bush(buf, x, ytop, false, st);
            }
        }

        static void Pebbles(TerrainBuf buf, int x, int y, TerrainStyle st)
        {
            buf.Set(x, y - 1, Tone(Ramp.Stone, 3, st)); buf.Set(x + 1, y - 1, Tone(Ramp.Stone, 2, st)); buf.Set(x, y, Tone(Ramp.Stone, 0, st)); buf.Set(x + 1, y, Tone(Ramp.Stone, 0, st));
        }

        static void Bush(TerrainBuf buf, int x, int y, bool lush, TerrainStyle st)
        {
            Ramp r = lush ? Ramp.Leaf : Ramp.Pine;
            for (int dx = -1; dx <= 1; dx++) buf.Set(x + dx, y, Tone(r, 0, st));                       // the shadow under it
            for (int dx = -2; dx <= 2; dx++) { buf.Set(x + dx, y - 1, Tone(r, dx < 0 ? 2 : 1, st)); }
            for (int dx = -1; dx <= 1; dx++) buf.Set(x + dx, y - 2, Tone(r, dx < 0 ? 3 : 2, st));
            buf.Set(x - 1, y - 3, Tone(r, 3, st)); buf.Set(x, y - 3, Tone(r, 2, st));
            buf.Set(x - 1, y - 2, Tone(Ramp.Leaf, 3, st));
        }

        static void Pine(TerrainBuf buf, int x, int y, int hp, TerrainStyle st)
        {
            buf.Set(x, y, Tone(Ramp.Wood, 0, st)); buf.Set(x, y - 1, Tone(Ramp.Wood, 1, st));
            for (int row = 0; row < hp - 2; row++)
            {
                int half = (int)((hp - 3 - row) * 0.36) + (row == hp - 3 ? 0 : 1) - (row % 4 == 3 ? 1 : 0);
                if (half < 0) half = 0;
                for (int dx = -half; dx <= half; dx++)
                {
                    int t = dx < -half / 2 ? 2 : (dx > half / 2 ? 0 : 1);
                    if (row % 4 == 0 && dx > 0) t = Math.Max(0, t - 1);
                    if (row > hp - 6) t = Math.Min(3, t + 1);
                    buf.Set(x + dx, y - 2 - row, Tone(Ramp.Pine, t, st));
                }
            }
        }

        static void RoundTree(TerrainBuf buf, int x, int y, TerrainStyle st)
        {
            buf.Set(x, y, Tone(Ramp.Wood, 0, st)); buf.Set(x, y - 1, Tone(Ramp.Wood, 1, st)); buf.Set(x, y - 2, Tone(Ramp.Wood, 1, st));
            int[] half = { 1, 2, 3, 3, 3, 2, 1 };
            for (int row = 0; row < half.Length; row++)
                for (int dx = -half[row]; dx <= half[row]; dx++)
                {
                    int t = (dx < 0 && row < 4) ? 3 : (dx > 0 && row > 2 ? 1 : 2);
                    if (Dither(x + dx, row) > 0.8) t = Math.Max(0, t - 1);
                    buf.Set(x + dx, y - 3 - row, Tone(Ramp.Leaf, t, st));
                }
        }

        // ---------- the tunnel in the face of the cliff ----------

        /// <summary>The mouth of a tunnel painted flat on the face of the cliff: a concrete frame, a dark opening, two warm lamps.</summary>
        static void PaintTunnel(TerrainBuf buf, int orient, int D, TerrainStyle st)
        {
            double c = st.RoadV0 + st.RoadW / 2;
            int half = st.Arch == 1 ? 11 : (int)(st.RoadW / 2), ah = st.Arch == 2 ? 29 : 20;
            int v0 = (int)c - half, v1 = (int)c + half;
            for (int a = v0 - 5; a < v1 + 5; a++)
            {
                int x = orient == 1 ? a - D : D - a;
                int yFoot = ((a + D) >> 1) + 1;
                for (int y = yFoot - ah - 8; y <= yFoot; y++)
                {
                    if (TunnelInside(a, y, yFoot, v0, v1, ah)) { buf.Set(x, y, y < yFoot - ah + 4 ? 0x1A1C24 : 0x0C0E14); continue; }
                    int side = 0;
                    for (int k = 1; k <= 3 && side == 0; k++)
                    {
                        if (TunnelInside(a + k, y, ((a + k + D) >> 1) + 1, v0, v1, ah)) side = 2;                  // the post on the left of the opening
                        else if (TunnelInside(a - k, y, ((a - k + D) >> 1) + 1, v0, v1, ah)) side = 1;
                        else if (TunnelInside(a, y + k, yFoot, v0, v1, ah)) side = 3;                              // the lintel above it
                    }
                    if (side > 0) buf.Set(x, y, Pal.C(Ramp.Concrete, side));
                }
            }
            int lampX1 = orient == 1 ? v0 - 2 - D : D - (v0 - 2), lampX2 = orient == 1 ? v1 + 1 - D : D - (v1 + 1);
            buf.Set(lampX1, ((v0 - 2 + D) >> 1) - ah / 2, Pal.WarmLight); buf.Set(lampX2, ((v1 + 1 + D) >> 1) - ah / 2, Pal.WarmLight);
        }

        static bool TunnelInside(int a, int y, int yFoot, int v0, int v1, int ah)
        {
            if (a < v0 || a >= v1) return false;
            int e = Math.Min(a - v0, v1 - 1 - a), drop = e >= 4 ? 0 : (4 - e) * (4 - e) / 4;                  // the top corners are rounded
            return y >= yFoot - ah + drop && y <= yFoot;
        }

        // ---------- the pieces ----------

        /// <summary>The height of the wall at the edge at a place: a cliff at the face, then the ground rises in rolling hills with a peak here and there.</summary>
        static double WallHeight(double aAbs, double b, int seed, double k)
        {
            double cliff = 26 * k;
            double t = Math.Min(1.0, b / 150.0), rise = Smooth(t);
            double m = PFbm(aAbs, b, 72, seed);
            double h = cliff + rise * (52 + 96 * m) * k;
            // peaks on a lattice (the cells repeat with the period of the edge)
            int ia = (int)Math.Floor(aAbs / 108.0), ib = (int)Math.Floor(b / 108.0);
            for (int da = -1; da <= 1; da++)
                for (int db = -1; db <= 1; db++)
                {
                    int ca = ia + da, cb = ib + db;
                    int wa = ((ca % 6) + 6) % 6;
                    double px = ca * 108.0 + 20 + Rnd(wa, cb, seed + 41) * 68, py = cb * 108.0 + 20 + Rnd(wa, cb, seed + 42) * 68;
                    double pr = 56 + Rnd(wa, cb, seed + 43) * 36, ph = 30 + Rnd(wa, cb, seed + 44) * 70;
                    if (py < 24) continue;                                                    // none at the very face
                    double d = Math.Sqrt((aAbs - px) * (aAbs - px) + (b - py) * (b - py)) / pr;
                    if (d < 1) h += ph * k * Math.Pow(1 - d, 1.4) * Smooth(Math.Min(1.0, b / 70.0));
                }
            h += 5 * k * PFbm(aAbs, b, 18, seed + 5) * t;
            return h;
        }

        /// <summary>One piece (nine tiles) of the mountain wall of the edge (see <see cref="Wall"/>); <paramref name="shape"/> 0 to 2.</summary>
        static Sprite MakeEdgeWall(int orient, int arch, double roadV0, double roadW, int shape)
        {
            double k = orient == 2 ? 0.55 : 1.0;
            TerrainStyle st = new TerrainStyle();
            st.Seed = 17 + orient * 5; st.AOff = shape * WallLen; st.HMax = 26 * k + 52 * k + 96 * k + 100 * k + 14;
            st.Arch = arch; st.Orient = orient; st.RoadV0 = roadV0; st.RoadW = roadW;
            st.FaceTone = orient == 1 ? 2 : 1; st.Density = orient == 2 ? 0.6 : 1.0;
            int sd = st.Seed; double off = st.AOff;
            return PaintTerrain(orient, WallDepth, WallLen, delegate(int a, int b) { return WallHeight(off + a, b, sd, k); }, st);
        }

        /// <summary>A mountain behind the wall: a high peak with a second peak and a shoulder, paler and bluer than what is near.</summary>
        static Sprite MakeMountain(int v, int pct)
        {
            double k = pct / 100.0, R = 78 * (0.6 + 0.4 * k), H = (120 + (v % 3) * 26) * k;
            int size = (int)(R * 2);
            TerrainStyle st = new TerrainStyle();
            st.Seed = 100 + v; st.AOff = (v % 3) * 216; st.HMax = H + 40; st.Haze = 0.18; st.Density = 0.8; st.FaceTone = 2;
            double c = R, off = st.AOff; int sd = st.Seed;
            double c2a = R * (0.7 + 0.2 * Rnd(v, 1, 3)), c2b = R * (1.1 + 0.3 * Rnd(v, 2, 3));
            return PaintTerrain(2, size, size, delegate(int a, int b)
            {
                double d1 = Math.Sqrt((a - c) * (a - c) + (b - c) * (b - c)) / R;
                double d2 = Math.Sqrt((a - c2a) * (a - c2a) + (b - c2b) * (b - c2b)) / (R * 0.62);
                double s1 = d1 < 1 ? Math.Pow(1 - d1, 1.2) : 0, s2 = d2 < 1 ? Math.Pow(1 - d2, 1.2) * 0.62 : 0;
                double lump = 0.75 + 0.5 * PFbm(off + a, b, 36, sd);
                double h = H * Math.Max(s1, s2) * lump + 10 * PFbm(off + a, b, 18, sd + 3) * Math.Max(s1, s2);
                return h;
            }, st);
        }
    }
}
