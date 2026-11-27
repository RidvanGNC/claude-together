// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace ClaudeTogether
{
    // The mountains round the map, painted pixel by pixel like pixel art. The land is one height field of the whole world (TerrainModel); it is cut into chunks of 8 x 8 tiles only
    // to be painted and kept, and a chunk is painted from the heights of the world (a cell asks for its neighbours, also across the edge of the chunk), so chunks fit without a seam.
    // Every cell is a column drawn from the back to the front; the colour comes from the light (dithered), the slope, the height and noise: grass in the lowlands, brown earth in
    // patches, grey rock only where it is steep and high, and a cliff of grey and brown strata at the edge of the map. Pebbles, tufts, flowers, bushes and trees lie on it, each
    // put on the picture in the turn of its cell, so what stands behind a bump is hidden by it. The tunnels are painted on the cliff.
    static partial class WorldArt
    {
        public const int ChunkTiles = 8;
        const int ChunkPx = ChunkTiles * 24;

        static double Rnd(int x, int y, int s) { return (City.Hash(x, y, s) & 0x7FFF) / 32767.0; }
        static double Smooth(double t) { return t * t * (3 - 2 * t); }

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
            /// <summary>The sprite, cut down to the part that has been painted.</summary>
            public Sprite ToSprite()
            {
                int x0 = W, y0 = H, x1 = -1, y1 = -1;
                for (int y = 0; y < H; y++)
                    for (int x = 0; x < W; x++)
                        if ((Pix[y * W + x] >> 24) != 0) { if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; }
                if (x1 < 0) { x0 = y0 = 0; x1 = y1 = 0; }
                int w = x1 - x0 + 1, h = y1 - y0 + 1;
                int[] part = new int[w * h];
                for (int y = 0; y < h; y++) Array.Copy(Pix, (y + y0) * W + x0, part, y * w, w);
                Sprite sp = new Sprite();
                sp.Bmp = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
                BitmapData bd = sp.Bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
                Marshal.Copy(part, 0, bd.Scan0, part.Length);
                sp.Bmp.UnlockBits(bd);
                sp.Ax = Ax - x0; sp.Ay = Ay - y0;
                sp.Step = CacheStep;
                return sp;
            }
        }

        /// <summary>How a piece of terrain is painted.</summary>
        sealed class TerrainStyle
        {
            public int Seed;
            public double HMax = 200;          // an upper bound of the heights (for the size of the picture)
            public double Haze;                // 0 to 1: far mountains are paler and bluer
            public double Density = 1;         // of the details
            public int FaceTone = 2;           // how bright a cliff is (tone of its rock)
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

        // ---------- painting a chunk ----------

        /// <summary>
        /// Paints the chunk (ci, cj) of the land: the sprite has its origin at the corner of the chunk (tile ci * 8, cj * 8). Null when the chunk has no land.
        /// </summary>
        static Sprite PaintChunk(TerrainModel t, int ci, int cj)
        {
            int iw0 = ci * ChunkPx, jw0 = cj * ChunkPx, n = ChunkPx;
            double[,] hg = new double[n + 2, n + 2];
            double maxH = 0;
            bool any = false;
            for (int a = -1; a <= n; a++)
                for (int b = -1; b <= n; b++)
                {
                    double h = t.Height(iw0 + a, jw0 + b);
                    hg[a + 1, b + 1] = h;
                    if (h > maxH) maxH = h;
                    if (h >= 0 && a >= 0 && b >= 0 && a < n && b < n) any = true;
                }
            if (!any) return null;
            TerrainStyle st = new TerrainStyle();
            st.Seed = t.Seed * 7 + 17; st.HMax = maxH + 12;
            int minX = int.MaxValue, maxX = int.MinValue, minY = int.MaxValue, maxY = int.MinValue;
            foreach (int a in new[] { 0, n }) foreach (int b in new[] { 0, n }) foreach (double z in new[] { 0.0, st.HMax })
            {
                minX = Math.Min(minX, a - b); maxX = Math.Max(maxX, a - b);
                minY = Math.Min(minY, (int)Math.Floor((a + b) / 2.0 - z)); maxY = Math.Max(maxY, (a + b) / 2 + 2);
            }
            TerrainBuf buf = new TerrainBuf(minX, maxX, minY, maxY);
            Func<int, int, double> hAt = delegate(int a, int b)
            {
                if (a < -1) a = -1; if (a > n) a = n; if (b < -1) b = -1; if (b > n) b = n;
                double h = hg[a + 1, b + 1];
                return h < 0 ? 0 : h;                                                      // no land (inside the map): the ground
            };
            double hRef = Math.Max(60, st.HMax - 30);
            for (int s = 0; s <= 2 * (n - 1); s++)
                for (int a = Math.Max(0, s - (n - 1)); a <= Math.Min(n - 1, s); a++)
                {
                    int b = s - a;
                    double h = hg[a + 1, b + 1];
                    if (h < 0) continue;
                    int iw = iw0 + a, jw = jw0 + b;
                    double gi = (hAt(a + 1, b) - hAt(a - 1, b)) / 2, gj = (hAt(a, b + 1) - hAt(a, b - 1)) / 2;
                    double drop = h - Math.Min(hAt(a + 1, b), hAt(a, b + 1));
                    double slope = Math.Sqrt(gi * gi + gj * gj), len = Math.Sqrt(gi * gi + gj * gj + 1);
                    double light = (-gi * 0.15 - gj * 0.65 + 0.75) / len;
                    int x = a - b, yBase = (a + b) >> 1, ytop = yBase - (int)Math.Round(h);
                    double dth = Dither(x, yBase);
                    int tone = (int)Math.Floor((light - 0.32) * 6.2 + (dth - 0.5) * 0.9);
                    // what the ground is made of: grass in the lowlands and the moist places, brown earth in patches, grey rock where it is steep and high
                    double zr = h / hRef, mois = TerrainModel.FbmNoise(iw, jw, 54, st.Seed + 7);
                    double score = slope * 0.5 + zr * 0.45 + (mois - 0.5) * 0.55 + (dth - 0.5) * 0.14;
                    int kind = score > 1.0 ? 2 : (score > 0.62 ? 1 : 0);                                       // 0 grass, 1 earth, 2 rock
                    if (kind == 0 && TerrainModel.Noise(iw, jw, 27, st.Seed + 11) > 0.7 && slope < 1.3) kind = 1;     // patches of bare earth in the grass
                    bool lush = TerrainModel.Noise(iw, jw, 36, st.Seed + 13) > 0.58;
                    int top, steepRows = drop > 5.5 ? 2 : 1000;
                    switch (kind)
                    {
                        case 0: top = Tone(lush ? Ramp.Leaf : Ramp.Grass, tone, st); break;
                        case 1: top = Tone(Ramp.Wood, tone, st); break;
                        default:
                            {
                                double cl = TerrainModel.Noise(iw, jw, 9, st.Seed + 17);                          // clusters of lighter and darker stone, and crevices
                                int rt = tone + (cl > 0.62 ? 1 : (cl < 0.3 ? -1 : 0));
                                if (Rnd(iw >> 1, jw >> 1, st.Seed + 19) < 0.07) rt = 0;
                                top = Tone(Ramp.Stone, rt, st);
                                break;
                            }
                    }
                    double along = Math.Abs(gi) > Math.Abs(gj) ? jw : iw;                                       // a cliff that faces i runs along j, and the other way round
                    int yFoot = yBase + 1;
                    for (int y = ytop; y <= yFoot; y++)
                    {
                        int k = y - ytop;
                        if (k < steepRows) { buf.Set(x, y, top); continue; }
                        buf.Set(x, y, FaceColour(along, h - k, st));
                    }
                    if (slope < 1.7) Details(buf, x, ytop, iw, jw, h, hRef, kind, lush, st);
                }
            PaintMouths(buf, t, iw0, jw0);
            return buf.ToSprite();
        }

        /// <summary>The face of a cliff: strata of grey stone and brown earth, a ledge now and then, dark cracks, a little moss.</summary>
        static int FaceColour(double along, double z, TerrainStyle st)
        {
            int band = (int)Math.Floor(z / 4.5 + TerrainModel.Noise(along, 0, 36, st.Seed + 21) * 2.2);
            bool earth = (band & 3) == 1;
            int t = (band & 3) == 0 ? st.FaceTone : ((band & 3) == 2 ? st.FaceTone - 1 : st.FaceTone);
            int ax = (int)along;
            double r = Rnd(ax / 2, (int)Math.Floor(z / 2), st.Seed + 23);
            if (Rnd(ax / 3, 7, st.Seed + 25) < 0.1 && r < 0.8) t = 0;                       // a crack
            else if (r < 0.06) t++;                                                          // a lighter chip
            else if (r > 0.95) return Tone(Ramp.Leaf, 1, st);                                // moss
            if ((band & 1) == 0 && Rnd(ax, (int)Math.Floor(z / 4.5), st.Seed + 27) < 0.35) t--;     // the shadow under a ledge
            return Tone(earth ? Ramp.Wood : Ramp.Stone, t, st);
        }

        // ---------- details ----------

        static void Details(TerrainBuf buf, int x, int ytop, int iw, int jw, double h, double hRef, int kind, bool lush, TerrainStyle st)
        {
            double r = Rnd(iw, jw, st.Seed + 31), d = st.Density, zr = h / hRef;
            if (kind == 0)
            {
                if (r < 0.0035 * d) { if (zr > 0.3 || Rnd(iw, jw, 5) < 0.5) Pine(buf, x, ytop, 9 + (int)(Rnd(iw, jw, 3) * 7), st); else RoundTree(buf, x, ytop, st); }
                else if (r < 0.012 * d) Bush(buf, x, ytop, lush, st);
                else if (r < 0.02) { int[] cols = { 0xF2C94C, 0xFFFFFF, 0xE46B8A, 0xF2C94C }; buf.Set(x, ytop - 1, Haze(Pal.Shift(cols[(iw + jw) & 3]), st.Haze)); }
                else if (r < 0.075) { buf.Set(x, ytop - 1, Tone(Ramp.Grass, 3, st)); buf.Set(x, ytop - 2, Tone(Ramp.Grass, 3, st)); if ((iw & 1) == 0) buf.Set(x + 1, ytop - 1, Tone(Ramp.Grass, 3, st)); }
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
            for (int dx = -1; dx <= 1; dx++) buf.Set(x + dx, y, Tone(r, 0, st));
            for (int dx = -2; dx <= 2; dx++) buf.Set(x + dx, y - 1, Tone(r, dx < 0 ? 2 : 1, st));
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
                    int tn = dx < -half / 2 ? 2 : (dx > half / 2 ? 0 : 1);
                    if (row % 4 == 0 && dx > 0) tn = Math.Max(0, tn - 1);
                    if (row > hp - 6) tn = Math.Min(3, tn + 1);
                    buf.Set(x + dx, y - 2 - row, Tone(Ramp.Pine, tn, st));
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
                    int tn = (dx < 0 && row < 4) ? 3 : (dx > 0 && row > 2 ? 1 : 2);
                    if (Dither(x + dx, row) > 0.8) tn = Math.Max(0, tn - 1);
                    buf.Set(x + dx, y - 3 - row, Tone(Ramp.Leaf, tn, st));
                }
        }

        // ---------- the tunnels, painted on the cliff ----------

        static bool TunnelInside(int a, int y, int yFoot, int v0, int v1, int ah)
        {
            if (a < v0 || a >= v1) return false;
            int e = Math.Min(a - v0, v1 - 1 - a), drop = e >= 4 ? 0 : (4 - e) * (4 - e) / 4;                  // the top corners are rounded
            return y >= yFoot - ah + drop && y <= yFoot;
        }

        /// <summary>
        /// The mouths of the tunnels that lie on this chunk: painted flat on the face of the cliff at the north and west edges (a concrete frame, a dark rounded opening, a lamp at each
        /// side). Those at the east edge look away from the camera and are not seen.
        /// </summary>
        static void PaintMouths(TerrainBuf buf, TerrainModel t, int iw0, int jw0)
        {
            foreach (TunnelMouth m in t.Mouths)
            {
                if (m.Edge == 2) continue;
                bool north = m.Edge == 0;
                int plane = (north ? CityMap.JMin : CityMap.IMin) * 24;              // the face of the cliff is the plane j or i = this; the land starts one pixel outside
                int faceCell = plane - 1;
                int cellLo = north ? jw0 : iw0;
                if (faceCell < cellLo || faceCell >= cellLo + ChunkPx) continue;       // the face is not in this chunk
                int ah = (int)(m.Kind == 2 ? PortalCars + 5 : PortalWalk + 4), half = m.Kind == 2 ? (int)((m.A1 - m.A0) * 12) : 11, c = (int)((m.A0 + m.A1) * 12);
                int v0 = c - half, v1 = c + half;
                int lo = north ? iw0 : jw0, hi = lo + ChunkPx;
                for (int a = v0 - 5; a < v1 + 5; a++)
                {
                    if (a < lo || a >= hi) continue;
                    int x, yFoot;
                    if (north) { x = (a - iw0) - (faceCell - jw0); yFoot = (((a - iw0) + (faceCell - jw0)) >> 1) + 1; }
                    else { x = (faceCell - iw0) - (a - jw0); yFoot = (((faceCell - iw0) + (a - jw0)) >> 1) + 1; }
                    for (int y = yFoot - ah - 8; y <= yFoot; y++)
                    {
                        if (TunnelInside(a, y, yFoot, v0, v1, ah)) { buf.Set(x, y, y < yFoot - ah + 4 ? 0x1A1C24 : 0x0C0E14); continue; }
                        int side = 0;
                        for (int k = 1; k <= 3 && side == 0; k++)
                        {
                            if (TunnelInside(a + k, y, yFoot, v0, v1, ah)) side = 2;
                            else if (TunnelInside(a - k, y, yFoot, v0, v1, ah)) side = 1;
                            else if (TunnelInside(a, y + k, yFoot, v0, v1, ah)) side = 3;
                        }
                        if (side > 0) buf.Set(x, y, Pal.C(Ramp.Concrete, side));
                    }
                }
            }
        }

        // ---------- putting the chunks in the picture ----------

        static TerrainModel TerrainOf() { return MapGenerator.Current.Terrain; }

        /// <summary>
        /// A chunk whose land lies east of the map stands in front of the city on the screen: it is sorted with the things of the world (by the part of it outside the map), the others
        /// lie behind everything. The chunk that holds the first strip of the eastern cliff also covers a piece of the map, so only its rows beside the map count.
        /// </summary>
        static bool EastChunk(int ci, int cj) { return ci * ChunkTiles >= CityMap.IMax || ((ci + 1) * ChunkTiles > CityMap.IMax && cj * ChunkTiles >= CityMap.JMin); }

        /// <summary>Puts the chunks of the land that are in view among the things to draw.</summary>
        static void AddTerrain(List<Item> items, Iso g)
        {
            TerrainModel t = TerrainOf();
            int c0 = (int)Math.Floor(t.I0 / (double)ChunkTiles), c1 = (int)Math.Floor((CityMap.IMax + TerrainModel.Ring) / (double)ChunkTiles);
            int r0 = (int)Math.Floor(t.J0 / (double)ChunkTiles), r1 = (int)Math.Floor((CityMap.ShoreJ + 6) / (double)ChunkTiles);
            for (int cj = r0; cj <= r1; cj++)
                for (int ci = c0; ci <= c1; ci++)
                {
                    int i0 = ci * ChunkTiles, j0 = cj * ChunkTiles, i1 = i0 + ChunkTiles, j1 = j0 + ChunkTiles;
                    if (i0 >= CityMap.IMin && i1 <= CityMap.IMax && j0 >= CityMap.JMin && j1 <= CityMap.JMax + 40) continue;        // inside the map
                    double top = 0;
                    for (int a = 0; a <= 4; a++) for (int b = 0; b <= 4; b++) top = Math.Max(top, t.Macro(i0 + a * ChunkTiles / 4.0, j0 + b * ChunkTiles / 4.0));
                    if (top < 1) continue;                                                                                      // sunk into the sea
                    int x0 = g.X(i0, j1) - 4, x1 = g.X(i1, j0) + 4, y0 = g.Y(i0, j0, top + 24), y1 = g.Y(i1, j1, 0) + 4;
                    int cci = ci, ccj = cj;
                    string tk = "terr" + ci + "_" + cj;
                    if (!OnScreen(x0, y0, x1 - x0, y1 - y0))
                    {
                        // not in view but near: made in the time that is left over, so dragging the map towards the edge shows no hold-up
                        if (NearScreen(x0, y0, x1 - x0, y1 - y0) && !sprites.ContainsKey(tk)) warm.Add(new KeyValuePair<double, Action>(FromView((x0 + x1) / 2, (y0 + y1) / 2), delegate { GetSprite(tk, delegate { return PaintChunk(t, cci, ccj); }); }));
                        continue;
                    }
                    Sprite sp = GetSprite(tk, delegate { return PaintChunk(t, cci, ccj); });
                    if (sp == null) continue;
                    int sx = g.X(i0, j0) - sp.Ax, sy = g.Y(i0, j0, 0) - sp.Ay;
                    bool east = EastChunk(ci, cj);
                    items.Add(Mk(east ? ItemKind.TerrainFront : ItemKind.Mountain, east ? new Box3(Math.Max(i0, CityMap.IMax), i1, j0, j1, 0, top + 12) : Box3.Around((i0 + i1) / 2.0, (j0 + j1) / 2.0, 0, 0, 0, 0),
                        sx, sy, sx + sp.Bmp.Width, sy + sp.Bmp.Height, delegate(Px p) { p.G.DrawImageUnscaled(sp.Bmp, sx, sy); }));
                }
        }
    }
}
