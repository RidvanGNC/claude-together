// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>A tunnel where a street meets the cliff at the edge of the map: which edge, and the stretch of the edge it covers (tiles along the edge).</summary>
    sealed class TunnelMouth
    {
        /// <summary>0 the north edge (j = JMin), 1 the west edge (i = IMin), 2 the east edge (i = IMax).</summary>
        public int Edge;
        public double A0, A1;
        /// <summary>2 an arch for cars, 1 a gate for people.</summary>
        public int Kind;
    }

    /// <summary>
    /// The land outside the map: a ring of mountains to the north, west and east, as one height field of the whole world (so there are no pieces and no seams). The shape is sampled every
    /// quarter of a tile when the map is made and kept (a map file holds these numbers); the painter asks <see cref="Height"/> for any pixel and gets the sampled shape (smoothly
    /// interpolated) plus a little fine noise. The map is a hole in the field: a cliff stands at its edge, the land rises behind it, and in the south it sinks into the sea.
    /// </summary>
    sealed class TerrainModel
    {
        public const double Step = 0.5;
        public const int Ring = 36;                       // how many tiles of land are made outside the map
        public const double CliffHeight = 34;

        public int Seed;
        public int I0, J0, Wide, High;                    // the first sample (tiles) and the number of samples along i and j
        public short[] Data;                              // heights in half pixels
        public readonly List<TunnelMouth> Mouths = new List<TunnelMouth>();

        // ---------- the shape ----------

        static double Smooth(double t) { t = Math.Max(0, Math.Min(1, t)); return t * t * (3 - 2 * t); }

        static double Rnd(int x, int y, int s) { return (City.Hash(x, y, s) & 0x7FFF) / 32767.0; }

        /// <summary>Value noise (0 to 1) of a place (any unit) with features of the size <paramref name="cs"/>.</summary>
        public static double Noise(double x, double y, double cs, int seed) { return Value(x / cs, y / cs, seed); }

        /// <summary>Three octaves of value noise (0 to 1) with features of the size <paramref name="cs"/> and smaller.</summary>
        public static double FbmNoise(double x, double y, double cs, int seed) { return Fbm(x / cs, y / cs, seed); }

        static double Value(double x, double y, int seed)
        {
            int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y);
            double fx = Smooth(x - ix), fy = Smooth(y - iy);
            return (Rnd(ix, iy, seed) * (1 - fx) + Rnd(ix + 1, iy, seed) * fx) * (1 - fy) + (Rnd(ix, iy + 1, seed) * (1 - fx) + Rnd(ix + 1, iy + 1, seed) * fx) * fy;
        }

        static double Fbm(double x, double y, int seed) { return Value(x, y, seed) * 0.55 + Value(x * 2.1, y * 2.1, seed + 1) * 0.3 + Value(x * 4.3, y * 4.3, seed + 2) * 0.15; }

        /// <summary>How far outside the map a place lies (tiles), 0 inside it; the corners are rounded.</summary>
        public static double Outside(double i, double j)
        {
            double dx = Math.Max(Math.Max(CityMap.IMin - i, i - CityMap.IMax), 0), dy = Math.Max(CityMap.JMin - j, 0);
            return Math.Sqrt(dx * dx + dy * dy);
        }

        /// <summary>The land fades into the sea in the south: 1 up to the coast road, 0 at the shore.</summary>
        public static double Land(double j) { return 1 - Smooth((j - (CityMap.PavJ + 2)) / (CityMap.ShoreJ - (CityMap.PavJ + 2))); }

        /// <summary>The height (pixels) of the land at a place (tiles), from the rules; at the edge of the map it is the height of the cliff.</summary>
        public static double Shape(double i, double j, int seed)
        {
            double d = Outside(i, j), land = Land(j);
            double cliff = CliffHeight * Smooth((land - 0.3) / 0.7);
            double rise = Smooth(d / 7.0);
            double amp = 85 + 90 * Smooth(d / 30.0);
            double mass = Fbm(i / 9.0 + seed * 0.37, j / 9.0 - seed * 0.21, seed + 3);
            double east = 1 - 0.62 * Smooth((i - CityMap.IMax + 3) / 6.0);                  // the east stands in front of the city on the screen: kept low
            double h = rise * amp * (0.45 + 0.95 * mass);
            // peaks on a lattice of cells of 10 tiles: a round bump with a jittered place, radius and height; none near the cliff
            int ci = (int)Math.Floor(i / 10.0), cj = (int)Math.Floor(j / 10.0);
            for (int a = -1; a <= 1; a++)
                for (int b = -1; b <= 1; b++)
                {
                    int x = ci + a, y = cj + b;
                    double px = x * 10.0 + 1 + Rnd(x, y, seed + 41) * 8, py = y * 10.0 + 1 + Rnd(x, y, seed + 42) * 8, pr = 5 + Rnd(x, y, seed + 43) * 4, ph = 50 + Rnd(x, y, seed + 44) * 80;
                    double dd = Math.Sqrt((i - px) * (i - px) + (j - py) * (j - py)) / pr;
                    if (dd < 1) h += ph * Math.Pow(1 - dd, 1.5) * Smooth((d - 1.0) / 5.0);
                }
            return cliff * (1 - 0.5 * (1 - east) / 0.62) + h * land * east;
        }

        // ---------- making it ----------

        public static TerrainModel Build(int seed)
        {
            TerrainModel t = new TerrainModel();
            t.Seed = seed;
            t.I0 = CityMap.IMin - Ring; t.J0 = CityMap.JMin - Ring;
            int i1 = CityMap.IMax + Ring; double j1 = CityMap.ShoreJ + 6;
            t.Wide = (int)Math.Round((i1 - t.I0) / Step) + 2; t.High = (int)Math.Round((j1 - t.J0) / Step) + 2;
            t.Data = new short[t.Wide * t.High];
            for (int y = 0; y < t.High; y++)
                for (int x = 0; x < t.Wide; x++)
                    t.Data[y * t.Wide + x] = (short)Math.Max(0, Math.Min(32000, Math.Round(Shape(t.I0 + x * Step, t.J0 + y * Step, seed) * 2)));
            MakeMouths(t);
            CarveEastMouths(t);
            return t;
        }

        /// <summary>How far a tunnel at the east edge reaches out of the map (tiles): its concrete head stands on that stretch.</summary>
        public const double PortalDepth = 1.1;

        /// <summary>
        /// The tunnels at the east edge look away from the camera, so each has a concrete head standing out of the map (see the painter). The hill just behind and beside it is cut low,
        /// so the head is seen and the hill does not cover it.
        /// </summary>
        static void CarveEastMouths(TerrainModel t)
        {
            foreach (TunnelMouth m in t.Mouths)
            {
                if (m.Edge != 2) continue;
                for (int y = 0; y < t.High; y++)
                    for (int x = 0; x < t.Wide; x++)
                    {
                        double i = t.I0 + x * Step, j = t.J0 + y * Step;
                        if (i < CityMap.IMax || i > CityMap.IMax + 3.0 || j < m.A0 - 1.0 || j > m.A1 + 1.5) continue;
                        double far = Smooth((i - CityMap.IMax - PortalDepth) / 2.0);              // low next to the head, up again further out
                        short cap = (short)Math.Round(2 * (3 + 22 * far));
                        if (t.Data[y * t.Wide + x] > cap) t.Data[y * t.Wide + x] = cap;
                    }
            }
        }

        /// <summary>A tunnel for every street that reaches the edge of the map (the north and the west and east edges; the streets end in the sea in the south).</summary>
        static void MakeMouths(TerrainModel t)
        {
            for (int m = CityMap.MinKI; m <= CityMap.BiMax; m++)
            {
                if (m * 9 >= Airport.I0 && m * 9 < Airport.I1) continue;                // the airport fills the north edge there: no street reaches it
                double a, b; CityFlow.StripOf(0, m, out a, out b);
                TunnelMouth x = new TunnelMouth(); x.Edge = 0; x.A0 = a; x.A1 = b; x.Kind = CityMap.IsCarLine(1, m) ? 2 : 1;
                t.Mouths.Add(x);
            }
            for (int k = CityMap.MinKJ; k <= CityMap.CoastK; k++)
            {
                if (k * 9 < Forecourt.J1) continue;                                     // nor the west and east edges beside the airport and its forecourt
                double a, b; CityFlow.StripOf(1, k, out a, out b);
                int kind = CityMap.IsCarLine(0, k) ? 2 : 1;
                foreach (int edge in new[] { 1, 2 })
                {
                    TunnelMouth x = new TunnelMouth(); x.Edge = edge; x.A0 = a; x.A1 = b; x.Kind = kind;
                    t.Mouths.Add(x);
                }
            }
        }

        // ---------- reading it ----------

        /// <summary>The macro shape (pixels) at a place (tiles): the samples, interpolated.</summary>
        public double Macro(double i, double j)
        {
            double fx = (i - I0) / Step, fy = (j - J0) / Step;
            int x = (int)Math.Floor(fx), y = (int)Math.Floor(fy);
            if (x < 0 || y < 0 || x >= Wide - 1 || y >= High - 1) return 0;
            double tx = fx - x, ty = fy - y;
            double a = Data[y * Wide + x], b = Data[y * Wide + x + 1], c = Data[(y + 1) * Wide + x], d = Data[(y + 1) * Wide + x + 1];
            return ((a * (1 - tx) + b * tx) * (1 - ty) + (c * (1 - tx) + d * tx) * ty) * 0.5;
        }

        /// <summary>
        /// The height (pixels) of the land at a pixel of the world (iw and jw in pixels: 24 to a tile), or -1 where there is no land: inside the map, and where the land has sunk into the sea.
        /// The first pixel outside the map is the top of the cliff, so the cliff face is the column under it.
        /// </summary>
        public double Height(double iw, double jw)
        {
            double i = iw / 24.0, j = jw / 24.0;
            if (i >= CityMap.IMin && i < CityMap.IMax && j >= CityMap.JMin && j < CityMap.JMax + 40) return -1;     // the map (and the sea south of it)
            if (i < I0 || j < J0) return -1;
            double h = Macro(i, j);
            if (h < 0.5) return -1;
            // fine noise, a few pixels, only away from the cliff
            double d = Outside(i, j);
            h += (Fbm(iw / 13.0, jw / 13.0, Seed + 9) - 0.5) * 6 * Smooth(d / 3.0);
            return Math.Max(0.5, h);
        }
    }
}
