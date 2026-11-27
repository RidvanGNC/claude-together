// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ClaudeTogether
{
    static partial class WorldArt
    {
        // The ground of the whole map is drawn in chunks of 384 x 256 pixels (in the picture the ground would make when it has not been dragged).
        // A chunk is drawn when it comes near the view, a few milliseconds at a time, and again when the light has changed (the old one stays on the
        // screen until the new one is ready); chunks far from the view are given up, so the memory stays small however big the map is.
        const int ChunkW = 384, ChunkH = 256, MaxChunks = 60;

        sealed class Chunk { public Bitmap Bmp; public int Step; public long Used; }

        static readonly Dictionary<long, Chunk> chunks = new Dictionary<long, Chunk>();
        static long usedCounter;

        static long CKey(int cx, int cy) { return ((long)cx << 32) ^ (uint)cy; }
        static int FloorDiv(int a, int b) { return a >= 0 ? a / b : -((-a + b - 1) / b); }

        /// <summary>The chunks that touch a part of the ground (ground pixels, the picture of the map with the pan left out).</summary>
        static void ChunkRange(int gx0, int gy0, int gx1, int gy1, out int c0, out int r0, out int c1, out int r1)
        {
            c0 = FloorDiv(gx0, ChunkW); c1 = FloorDiv(gx1 - 1, ChunkW);
            r0 = FloorDiv(gy0, ChunkH); r1 = FloorDiv(gy1 - 1, ChunkH);
        }

        /// <summary>
        /// Draws the chunks that are missing or out of date, nearest to the view first, for at most the given milliseconds of the picture; the ones
        /// in view are always drawn when they are missing (a hole cannot be shown) when force is set. True when everything wanted is there.
        /// </summary>
        static bool EnsureChunks(long ms, bool force, int margin)
        {
            int x0, y0, w, h;
            ViewOf(out x0, out y0, out w, out h);
            int vx0 = x0 + PanX, vy0 = y0 + PanY, vx1 = vx0 + w, vy1 = vy0 + h;
            int c0, r0, c1, r1;
            ChunkRange(vx0 - margin * ChunkW, vy0 - margin * ChunkH, vx1 + margin * ChunkW, vy1 + margin * ChunkH, out c0, out r0, out c1, out r1);
            double mx = (vx0 + vx1) / 2.0, my = (vy0 + vy1) / 2.0;
            List<long> want = new List<long>();
            List<double> dist = new List<double>();
            for (int r = r0; r <= r1; r++)
                for (int c = c0; c <= c1; c++)
                {
                    double dx = (c + 0.5) * ChunkW - mx, dy = (r + 0.5) * ChunkH - my;
                    want.Add(CKey(c, r)); dist.Add(dx * dx + dy * dy);
                }
            int[] order = new int[want.Count];
            for (int k = 0; k < order.Length; k++) order[k] = k;
            Array.Sort(order, delegate(int a, int b) { return dist[a].CompareTo(dist[b]); });
            bool all = true;
            foreach (int k in order)
            {
                long key = want[k];
                int c = (int)(key >> 32), r = (int)(uint)key;
                Chunk ch;
                bool have = chunks.TryGetValue(key, out ch);
                if (have && ch.Step == cacheStep) { ch.Used = ++usedCounter; continue; }
                bool inView = (c + 1) * ChunkW > vx0 && c * ChunkW < vx1 && (r + 1) * ChunkH > vy0 && r * ChunkH < vy1;
                bool must = force && inView && !have;
                if (!must && frameWatch.ElapsedMilliseconds >= ms) { all = false; continue; }
                DrawChunk(c, r, have ? ch : null);
            }
            if (chunks.Count > MaxChunks) Evict(mx, my);
            return all;
        }

        static void Evict(double mx, double my)
        {
            List<KeyValuePair<long, Chunk>> list = new List<KeyValuePair<long, Chunk>>(chunks);
            list.Sort(delegate(KeyValuePair<long, Chunk> a, KeyValuePair<long, Chunk> b) { return a.Value.Used.CompareTo(b.Value.Used); });
            for (int k = 0; k < list.Count && chunks.Count > MaxChunks - 8; k++) { list[k].Value.Bmp.Dispose(); chunks.Remove(list[k].Key); }
        }

        /// <summary>Puts the chunks that are in view on the picture of the map.</summary>
        static void DrawChunks(Graphics bg, int bx0, int by0, int bw, int bh)
        {
            int vx0 = bx0 + PanX, vy0 = by0 + PanY;
            int c0, r0, c1, r1;
            ChunkRange(vx0, vy0, vx0 + bw, vy0 + bh, out c0, out r0, out c1, out r1);
            for (int r = r0; r <= r1; r++)
                for (int c = c0; c <= c1; c++)
                {
                    Chunk ch;
                    if (!chunks.TryGetValue(CKey(c, r), out ch)) { DrawChunk(c, r, null); ch = chunks[CKey(c, r)]; }
                    ch.Used = ++usedCounter;
                    bg.DrawImageUnscaled(ch.Bmp, c * ChunkW - PanX, r * ChunkH - PanY);
                }
        }

        static void DrawChunk(int c, int r, Chunk old)
        {
            Chunk ch = old ?? new Chunk();
            if (ch.Bmp == null) ch.Bmp = new Bitmap(ChunkW, ChunkH, PixelFormat.Format32bppPArgb);
            ch.Step = cacheStep; ch.Used = ++usedCounter;
            int x0 = c * ChunkW, y0 = r * ChunkH, x1 = x0 + ChunkW, y1 = y0 + ChunkH;
            using (Graphics gr = Graphics.FromImage(ch.Bmp))
            using (Px p = new Px(gr))
            {
                gr.Clear(Color.Transparent);
                Iso g = new Iso(p, CamX - x0, CamY - y0);
                // the tiles that touch the chunk: i - j from the x range, i + j from the y range
                double dmin = (x0 - CamX - 26) / (double)Iso.HW, dmax = (x1 - CamX + 26) / (double)Iso.HW, smin = (y0 - CamY - 26) / (double)Iso.HH, smax = (y1 - CamY) / (double)Iso.HH;
                int i0 = (int)Math.Floor((dmin + smin) / 2) - 1, i1 = (int)Math.Ceiling((dmax + smax) / 2) + 1;
                int j0 = (int)Math.Floor((smin - dmax) / 2) - 1, j1 = (int)Math.Ceiling((smax - dmin) / 2) + 1;
                i0 = Math.Max(i0, CityMap.IMin - 14); i1 = Math.Min(i1, CityMap.IMax + 14);
                j0 = Math.Max(j0, CityMap.JMin - 14); j1 = Math.Min(j1, CityMap.JMax + 12);
                for (int j = j0; j <= j1; j++)
                    for (int i = i0; i <= i1; i++)
                    {
                        int cx = g.X(i, j), cy = g.Y(i, j, 0);
                        if (cx < -26 || cx > ChunkW + 26 || cy < -26 || cy > ChunkH) continue;
                        PaintTile(p, g, i, j, cx, cy);
                    }
            }
            chunks[CKey(c, r)] = ch;
        }

        // ---------- the tiles ----------

        static void PaintTile(Px p, Iso g, int i, int j, int cx, int cy)
        {
            Ground k = City.GroundAt(i, j);
            // a bridge over the river: water below, the deck a little higher with a concrete edge
            if (BridgeTile(i, j, k))
            {
                Tile(p, cx, cy, C(Ramp.Water, 2), -1, C(Ramp.Water, 3), City.Hash(i, j, 9));
                Tile(p, cx, cy, C(Ramp.Concrete, 1), -1, -1, 0);
                g.Oy -= 3;
                PaintTileKind(p, g, i, j, k, cx, cy - 3);
                g.Oy += 3;
                return;
            }
            PaintTileKind(p, g, i, j, k, cx, cy);
            ConnectPass(p, i, j, cx, cy);
            if (!Airport.Inside(i, j)) RouteRails(g, i, j);
        }

        static void PaintTileKind(Px p, Iso g, int i, int j, Ground k, int cx, int cy)
        {
            int seed = City.Hash(i, j, 9);
            switch (k)
            {
                case Ground.Rock:
                    {
                        // the foot of the mountains round the map: brown earth and grass in patches, pebbles, tufts, now and then a small pine
                        bool grassy = City.Hash(i / 4, j / 4, 77) % 5 < 3;
                        Tile(p, cx, cy, C(grassy ? Ramp.Grass : Ramp.Wood, seed % 5 == 0 ? 2 : 1), -1, -1, seed);
                        for (int q = 0; q < 7; q++)
                        {
                            int px = cx - 16 + City.Hash(seed, q, 51) % 32, py = cy + 4 + City.Hash(seed, q, 52) % 16;
                            if (q % 3 == 0) { p.R(px, py, 2, 1, C(Ramp.Stone, 3)); p.R(px, py + 1, 2, 1, C(Ramp.Stone, 0)); }
                            else p.R(px, py, 1, 2, grassy ? C(Ramp.Grass, 3) : C(Ramp.Sand, 1));
                        }
                        if (seed % 6 == 0) { int gx = cx - 8 + seed % 12, gy = cy + 8 + (seed >> 4) % 6; p.E(gx, gy, 10, 5, C(Ramp.Leaf, 1)); p.E(gx + 2, gy + 1, 6, 3, C(Ramp.Leaf, 2)); p.R(gx + 3, gy + 1, 2, 1, C(Ramp.Leaf, 3)); }
                        if (seed % 11 == 3) { int tx = cx - 3 + (seed >> 3) % 6, ty = cy + 14; p.R(tx + 1, ty - 8, 2, 8, C(Ramp.Wood, 0)); p.E(tx - 3, ty - 18, 9, 12, C(Ramp.Pine, 1)); p.E(tx - 2, ty - 20, 7, 9, C(Ramp.Pine, 2)); }
                        break;
                    }
                case Ground.Tram:
                    // the median of the avenue: gravel with the two rails of each track and sleepers
                    Tile(p, cx, cy, C(Ramp.Stone, 1), -1, C(Ramp.Stone, 2), seed);
                    for (int q = 0; q < 3; q++) p.P(cx - 12 + City.Hash(seed, q, 71) % 24, cy + 6 + City.Hash(seed, q, 72) % 12, C(Ramp.Stone, 0));
                    TramRails(g, i, j);
                    break;
                case Ground.Court:
                    // the school yard: rubber court in two oranges, with white lines along its edges
                    Tile(p, cx, cy, Pal.Shift(((i + j) & 1) == 0 ? 0xC4673E : 0xB85C36), -1, -1, seed);
                    if (City.GroundAt(i - 1, j) != Ground.Court) g.Line(g.X(i + 0.06, j), g.Y(i + 0.06, j, 0), g.X(i + 0.06, j + 1), g.Y(i + 0.06, j + 1, 0), C(Ramp.White, 3), 1);
                    if (City.GroundAt(i + 1, j) != Ground.Court) g.Line(g.X(i + 0.94, j), g.Y(i + 0.94, j, 0), g.X(i + 0.94, j + 1), g.Y(i + 0.94, j + 1, 0), C(Ramp.White, 3), 1);
                    if (City.GroundAt(i, j - 1) != Ground.Court) g.Line(g.X(i, j + 0.06), g.Y(i, j + 0.06, 0), g.X(i + 1, j + 0.06), g.Y(i + 1, j + 0.06, 0), C(Ramp.White, 3), 1);
                    if (City.GroundAt(i, j + 1) != Ground.Court) g.Line(g.X(i, j + 0.94), g.Y(i, j + 0.94, 0), g.X(i + 1, j + 0.94), g.Y(i + 1, j + 0.94, 0), C(Ramp.White, 3), 1);
                    break;
                case Ground.Dirt:
                    Tile(p, cx, cy, Pal.Shift(((i + j) & 1) == 0 ? 0x8E6C48 : 0x86643F), -1, -1, seed);
                    for (int q = 0; q < 6; q++) p.R(cx - 16 + City.Hash(seed, q, 61) % 32, cy + 5 + City.Hash(seed, q, 62) % 15, 2 + q % 2, 1, Pal.Shift(q % 3 == 0 ? 0xAE8860 : 0x6C4E32));
                    if (seed % 5 == 0) g.Line(g.X(i + 0.2, j), g.Y(i + 0.2, j, 0), g.X(i + 0.2, j + 1), g.Y(i + 0.2, j + 1, 0), Pal.Shift(0x70522F), 1);          // the track of a machine
                    if (seed % 5 == 1) g.Line(g.X(i + 0.6, j), g.Y(i + 0.6, j, 0), g.X(i + 0.6, j + 1), g.Y(i + 0.6, j + 1, 0), Pal.Shift(0x70522F), 1);
                    break;
                case Ground.Pit:
                    Tile(p, cx, cy, Pal.Shift(0x7A5A3C), -1, -1, seed);
                    for (int r = 4; r < 20; r++)                                          // a smaller, darker diamond inside: the floor of the pit, with the steps of its walls
                    {
                        int hw = (r < 12 ? 2 * (r - 4) + 2 : 2 * (19 - r) + 2);
                        p.R(cx - hw, cy + r, hw * 2, 1, Pal.Shift(r < 7 ? 0x4E3926 : 0x5C432C));
                    }
                    for (int q = 0; q < 3; q++) p.P(cx - 8 + City.Hash(seed, q, 63) % 16, cy + 9 + City.Hash(seed, q, 64) % 6, Pal.Shift(0x38281A));
                    break;
                case Ground.Slab:
                    if (Airport.Inside(i, j)) { Tile(p, cx, cy, C(Ramp.Concrete, 2), -1, C(Ramp.Concrete, 1), seed); break; }
                    Tile(p, cx, cy, C(Ramp.Concrete, ((i + j) & 1) == 0 ? 2 : 1), C(Ramp.Concrete, 0), -1, seed);
                    for (int q = 0; q < 4; q++) p.P(cx - 12 + q * 8, cy + 12, C(Ramp.Steel, 1));                                    // the ends of the reinforcing bars
                    break;
                case Ground.Runway: case Ground.Taxiway: case Ground.Apron:
                    PaintAirTile(p, g, i, j, k, cx, cy, seed);
                    break;
                case Ground.Road:
                    Tile(p, cx, cy, C(Ramp.Asphalt, 2), -1, C(Ramp.Asphalt, seed % 3 == 0 ? 3 : 1), seed);
                    if (seed % 17 == 0) p.R(cx - 5, cy + 10, 10, 1, C(Ramp.Asphalt, 1));            // a crack
                    RoadMarks(g, i, j);
                    if (j < Forecourt.J1) ForecourtMarks(g, i, j);
                    break;
                case Ground.Sidewalk:
                    Tile(p, cx, cy, C(Ramp.Concrete, 2), C(Ramp.Concrete, 1), C(Ramp.Concrete, 3), seed);
                    break;
                case Ground.Path: Tile(p, cx, cy, C(Ramp.Cream, 2), C(Ramp.Cream, 1), C(Ramp.Cream, 3), seed); break;
                case Ground.Plaza: Tile(p, cx, cy, ((i + j) & 1) == 0 ? C(Ramp.Concrete, 2) : C(Ramp.Stone, 3), C(Ramp.Stone, 2), -1, seed); break;
                case Ground.Walk:
                    // a street for people only: light paving stones in a pattern, a darker border strip at the sides
                    Tile(p, cx, cy, ((i + j) & 1) == 0 ? C(Ramp.Cream, 3) : C(Ramp.Concrete, 3), C(Ramp.Concrete, 2), -1, seed);
                    g.Line(g.X(i, j + 0.5), g.Y(i, j + 0.5, 0), g.X(i + 1, j + 0.5), g.Y(i + 1, j + 0.5, 0), C(Ramp.Concrete, 2), 1);
                    g.Line(g.X(i + 0.5, j), g.Y(i + 0.5, j, 0), g.X(i + 0.5, j + 1), g.Y(i + 0.5, j + 1, 0), C(Ramp.Concrete, 2), 1);
                    RoadMarks(g, i, j);
                    break;
                case Ground.Water:
                    Tile(p, cx, cy, C(Ramp.Water, 2), -1, C(Ramp.Water, 3), seed);
                    p.R(cx - 8, cy + 9, 7, 1, C(Ramp.Water, 3)); p.R(cx + 3, cy + 14, 8, 1, C(Ramp.Water, 3));
                    break;
                case Ground.Flowers:
                    Tile(p, cx, cy, C(Ramp.Grass, seed % 3), -1, -1, seed);
                    GrassTufts(p, cx, cy, seed);
                    for (int q = 0; q < 14; q++)
                    {
                        int fx = cx - 15 + City.Hash(seed, q, 7) % 30, fy = cy + 5 + City.Hash(seed, q, 8) % 14;
                        int col = Pal.Shift(new[] { Pal.Raw(Ramp.Red, 3), Pal.Raw(Ramp.Yellow, 3), 0xB58CF2, 0xF4F0E0, Pal.Raw(Ramp.Orange, 3), 0xF28CC8 }[City.Hash(seed, q, 9) % 6]);
                        p.R(fx, fy, 2, 2, col); p.P(fx, fy + 2, C(Ramp.Leaf, 2)); p.P(fx - 1, fy + 1, C(Ramp.Leaf, 1));
                    }
                    break;
                case Ground.Parking:
                    Tile(p, cx, cy, C(Ramp.Asphalt, 2), -1, C(Ramp.Asphalt, seed % 3 == 0 ? 3 : 1), seed);
                    // the lines of the bays: a white line along j at the left edge of every bay and one across at the back
                    g.Line(g.X(i, j), g.Y(i, j, 0), g.X(i, j + 1), g.Y(i, j + 1, 0), C(Ramp.White, 2), 1);
                    if (j == CityMap.BayAJ) g.Line(g.X(i, j + 0.04), g.Y(i, j + 0.04, 0), g.X(i + 1, j + 0.04), g.Y(i + 1, j + 0.04, 0), C(Ramp.White, 1), 1);
                    if (j == CityMap.BayBJ + 1) g.Line(g.X(i, j + 0.96), g.Y(i, j + 0.96, 0), g.X(i + 1, j + 0.96), g.Y(i + 1, j + 0.96, 0), C(Ramp.White, 1), 1);
                    if (City.Loc(i) == 7) g.Line(g.X(i + 1, j), g.Y(i + 1, j, 0), g.X(i + 1, j + 1), g.Y(i + 1, j + 1, 0), C(Ramp.White, 2), 1);
                    break;
                case Ground.Boardwalk:
                    {
                        Tile(p, cx, cy, C(Ramp.Wood, 3), -1, -1, seed);
                        for (int q = 1; q < 4; q++) g.Line(g.X(i, j + q * 0.25), g.Y(i, j + q * 0.25, 0), g.X(i + 1, j + q * 0.25), g.Y(i + 1, j + q * 0.25, 0), C(Ramp.Wood, 2), 1);
                        int gx = cx - 14 + seed % 28, gy = cy + 6 + (seed >> 5) % 12;
                        p.R(gx, gy, 3, 1, C(Ramp.Wood, 1));
                        break;
                    }
                case Ground.Sand:
                    Tile(p, cx, cy, C(Ramp.Sand, 2), -1, C(Ramp.Sand, 3), seed);
                    for (int q = 0; q < 3; q++) p.P(cx - 16 + City.Hash(seed, q, 41) % 32, cy + 5 + City.Hash(seed, q, 42) % 14, C(Ramp.Sand, 1));
                    if (seed % 23 == 0) { int sx = cx - 8 + seed % 16, sy = cy + 8 + (seed >> 4) % 8; p.R(sx, sy, 2, 1, C(Ramp.White, 3)); p.P(sx + 1, sy + 1, C(Ramp.Orange, 3)); }       // a shell
                    break;
                case Ground.WetSand:
                    Tile(p, cx, cy, C(Ramp.Sand, 1), -1, C(Ramp.Sand, 0), seed);
                    p.R(cx - 8 + seed % 12, cy + 8 + (seed >> 4) % 6, 5, 1, C(Ramp.Sand, 2));
                    break;
                case Ground.Sea:
                    {
                        int d = j - (int)CityMap.ShoreJ;                                        // how deep: bands from the pale shallows to the dark deep, with a dithered edge between them
                        int tone = d < 2 ? 3 : (d < 5 ? 2 : (d < 10 ? 1 : 0));
                        Tile(p, cx, cy, C(Ramp.Sea, tone), -1, C(Ramp.Sea, Math.Min(3, tone + 1)), seed);
                        if ((d == 1 || d == 4 || d == 9) && tone > 0) DitherToward(p, cx, cy, C(Ramp.Sea, tone - 1));
                        break;
                    }
                default:
                    Tile(p, cx, cy, C(Ramp.Grass, 1 + seed % 2), -1, C(Ramp.Grass, 3), seed);
                    GrassTufts(p, cx, cy, seed);
                    break;
            }
        }

        /// <summary>The half of a tile nearest its edge towards +j gets every other pixel in the colour of the next band, so one band melts into the next.</summary>
        static void DitherToward(Px p, int cx, int cy, int rgb)
        {
            for (int r = 0; r < Iso.HH * 2; r++)
            {
                int hw = r < Iso.HH ? 2 * r + 2 : 2 * (Iso.HH * 2 - 1 - r) + 2;
                for (int x = cx - hw; x < cx + hw; x++)
                {
                    double b = ((r + 0.5) / Iso.HH - (x - cx + 0.5) / Iso.HW) / 2;
                    if (b >= 0.5 && ((x + r) & 1) == 0) p.P(x, cy + r, rgb);
                }
            }
        }

        // ---------- what is painted on the road: lane dashes, crossings, stop lines ----------

        static bool Car0(int bj) { return CityMap.IsCarLine(0, bj); }
        static bool Car1(int bi) { return CityMap.IsCarLine(1, bi); }

        /// <summary>The rails of the tram in a row of the median (row 18 carries the track towards -i, row 19 the one towards +i).</summary>
        /// <summary>The rails of the tram where the line leaves the avenue: the two curves in the junction, the two straight tracks in the gravel of the tram street, the U-turn at its end.</summary>
        static void RouteRails(Iso g, int i, int j)
        {
            if (j < Forecourt.J0 || j > 21) return;
            bool forecourt = j < Forecourt.J1 && i >= (int)Forecourt.TrackEndI - 1 && i <= 47;
            if (i >= 44 && i <= 47 && j >= 16 || forecourt) { SampleRails(g, i, j); return; }
            if ((i != 45 && i != 46) || j > 15 || j < Forecourt.J1) return;
            double c = i == 45 ? 0.4 : 0.6;                                                   // the straight tracks, like those of the avenue turned round
            for (int q = 0; q < 2; q++) { double o = i + c + (q == 0 ? -0.13 : 0.13); g.Line(g.X(o, j), g.Y(o, j, 0), g.X(o, j + 1), g.Y(o, j + 1, 0), C(Ramp.Steel, 3), 1); }
            for (int q = 0; q < 2; q++) { double jj = j + 0.2 + q * 0.5; g.Line(g.X(i + c - 0.2, jj), g.Y(i + c - 0.2, jj, 0), g.X(i + c + 0.2, jj), g.Y(i + c + 0.2, jj, 0), C(Ramp.Wood, 0), 1); }
        }

        /// <summary>Rails along the route where it is not straight in a tile of the avenue or of the street: two rails and sleepers, followed along the path.</summary>
        static void SampleRails(Iso g, int i, int j)
        {
            for (int track = 0; track < 2; track++) SampleTrack(g, i, j, CityFlow.RoutePath(track));
        }

        static void SampleTrack(Iso g, int i, int j, CarPath path)
        {
            double sx, sy, hx, hy, ex, ey, ux, uy, wood = 0;
            double s0 = 0;
            if (j >= 16) s0 = Math.Max(0, path.Total * 0.0);
            for (double s = s0; s < path.Total; s += 0.12)
            {
                path.At(s, out sx, out sy, out hx, out hy);
                if (sx >= 48.0 || sy < Forecourt.J0 || sy > 22.0) continue;
                if ((int)Math.Floor(sx) != i || (int)Math.Floor(sy) != j) continue;
                path.At(s + 0.14, out ex, out ey, out ux, out uy);
                for (int q = 0; q < 2; q++)
                {
                    double o = q == 0 ? -0.13 : 0.13;
                    g.Line(g.X(sx - hy * o, sy + hx * o), g.Y(sx - hy * o, sy + hx * o, 0), g.X(ex - uy * o, ey + ux * o), g.Y(ex - uy * o, ey + ux * o, 0), C(Ramp.Steel, 3), 1);
                }
                wood += 0.12;
                if (wood >= 0.5)
                {
                    wood = 0;
                    g.Line(g.X(sx + hy * 0.2, sy - hx * 0.2), g.Y(sx + hy * 0.2, sy - hx * 0.2, 0), g.X(sx - hy * 0.2, sy + hx * 0.2), g.Y(sx - hy * 0.2, sy + hx * 0.2, 0), C(Ramp.Wood, 0), 1);
                }
            }
        }

        static void TramRails(Iso g, int i, int j)
        {
            if (j != 18 && j != 19) return;
            if (i >= 44) return;                                              // from here the rails follow the routes (RouteRails)
            double c = j == 18 ? 0.4 : 0.6;
            for (int q = 0; q < 2; q++) { double o = j + c + (q == 0 ? -0.13 : 0.13); g.Line(g.X(i, o), g.Y(i, o, 0), g.X(i + 1, o), g.Y(i + 1, o, 0), C(Ramp.Steel, 3), 1); }
            for (int q = 0; q < 2; q++) { double ii = i + 0.2 + q * 0.5; g.Line(g.X(ii, j + c - 0.2), g.Y(ii, j + c - 0.2, 0), g.X(ii, j + c + 0.2), g.Y(ii, j + c + 0.2, 0), C(Ramp.Wood, 0), 1); }
        }

        static void RoadMarks(Iso g, int i, int j)
        {
            if (j >= CityMap.PavJ) { ParkMarks(g, i, j); return; }
            if (CityMap.AvenueRow(j) && (j == 18 || j == 19)) TramRails(g, i, j);
            int li = City.Loc(i), lj = City.Loc(j), bi = City.Block(i), bj = City.Block(j);
            Px p = g.P;
            // the dashed line in the middle of a street with cars (not in the junctions)
            if (lj == 0 && li >= 2 && Car0(bj) && !CityMap.AvenueRow(j)) g.Line(g.X(i, j + 1.0), g.Y(i, j + 1.0, 0), g.X(i + 0.5, j + 1.0), g.Y(i + 0.5, j + 1.0, 0), C(Ramp.Yellow, 2), 1);
            if (li == 0 && lj >= 2 && Car1(bi) && bi != CityFlow.TramStreet) g.Line(g.X(i + 1.0, j), g.Y(i + 1.0, j, 0), g.X(i + 1.0, j + 0.5), g.Y(i + 1.0, j + 0.5, 0), C(Ramp.Yellow, 2), 1);
            // the crossings: stripes where people cross a street with cars, and a stop line on each side
            bool tramCol = i >= CityFlow.TramStripA && i < CityFlow.TramStripB;
            if ((li < 2 && bi != CityFlow.TramStreet && Car1(bi)) || tramCol)                      // the street along j (the strip at i): people walking along i cross it on the rows where they walk
            {
                bool north = false, south = false;
                if (!CityMap.AvenueRow(j))
                {
                    if (lj == 2 && Car0(bj)) south = true;                      // the pavement just after the street along i
                    if (lj == 8 && Car0(bj + 1)) north = true;                  // the pavement just before the next one
                    if (lj == 0 && !Car0(bj)) north = true;                     // the two rows of a walk
                    if (lj == 1 && !Car0(bj)) south = true;
                }
                if (j == 16) north = true;                                  // the rows beside the avenue
                if (j == 21) south = true;
                if ((north || south) && !Campus.Inside(i - li - 2, j) && !Campus.Inside(i - li + 3, j))         // no crossing into a fence
                {
                    for (int k = 0; k < 5; k++) { double off = 0.1 + k * 0.2; g.Line(g.X(i, j + off), g.Y(i, j + off, 0), g.X(i + 1, j + off), g.Y(i + 1, j + off, 0), C(Ramp.White, 3), 1); }
                    double sj = north ? j - 0.12 : j + 1.12;
                    g.Line(g.X(i, sj), g.Y(i, sj, 0), g.X(i + 1, sj), g.Y(i + 1, sj, 0), C(Ramp.White, 2), 1);
                }
            }
            int kk = CityMap.AvenueRow(j) ? CityFlow.AvenueK : bj;
            if ((CityMap.AvenueRow(j) || lj < 2) && Car0(kk))                      // the street along i: people walking along j cross it
            {
                bool west = false, east = false;
                if (li == 2 && Car1(bi) && bi != CityFlow.TramStreet) east = true;
                if (li == 8 && Car1(bi + 1) && bi + 1 != CityFlow.TramStreet) west = true;
                if (i == CityFlow.TramStripA - 1) west = true;                                         // the pavements of the tram street
                if (i == CityFlow.TramStripB) east = true;
                if (li == 0 && !Car1(bi)) west = true;
                if (li == 1 && !Car1(bi)) east = true;
                if ((west || east) && !Campus.Inside(i, j - lj - 2) && !Campus.Inside(i, j - lj + 3))
                {
                    for (int k = 0; k < 5; k++) { double off = 0.1 + k * 0.2; g.Line(g.X(i + off, j), g.Y(i + off, j, 0), g.X(i + off, j + 1), g.Y(i + off, j + 1, 0), C(Ramp.White, 3), 1); }
                    double si = west ? i - 0.12 : i + 1.12;
                    g.Line(g.X(si, j), g.Y(si, j, 0), g.X(si, j + 1), g.Y(si, j + 1, 0), C(Ramp.White, 2), 1);
                }
            }
        }

        /// <summary>The marks of the car park: the aisle and where the walks cross it.</summary>
        static void ParkMarks(Iso g, int i, int j)
        {
            int li = City.Loc(i);
            if (j >= CityMap.AisleJ && j < CityMap.BayBJ && li >= 3 && li <= 7)
            {
                // the middle of the aisle: a dashed white line and an arrow at the start of each block
                if (j == CityMap.AisleJ + 1) g.Line(g.X(i, j), g.Y(i, j, 0), g.X(i + 0.5, j), g.Y(i + 0.5, j, 0), C(Ramp.White, 2), 1);
            }
            if (j >= CityMap.AisleJ && j < CityMap.BayBJ && (li == 0 || li == 1 || li == 2 || li == 8) && City.Block(i) >= CityMap.ParkBi0 && City.Block(i) <= CityMap.ParkBi1 + 1)
                for (int k = 0; k < 5; k++) { double off = 0.1 + k * 0.2; g.Line(g.X(i + off, j), g.Y(i + off, j, 0), g.X(i + off, j + 1), g.Y(i + off, j + 1, 0), C(Ramp.White, 3), 1); }      // the walk crosses the aisle
        }
    }
}
