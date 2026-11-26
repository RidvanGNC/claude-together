// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The airport's ground (runway, taxiways, apron, with their markings) and the lamps of the airfield. Its wall is made of props (WorldForecourt.cs).
    static partial class WorldArt
    {
        /// <summary>One painted mark on the ground, inside one tile (marks that cross tile edges are cut at them): a rectangle in tile coordinates and its colour.</summary>
        sealed class GMark { public Ramp R; public int T; public double I0, I1, J0, J1; }

        static Dictionary<long, List<GMark>> airMarks;

        static long AirKey(int i, int j) { return ((long)i << 32) ^ (uint)j; }

        static void AddMark(Ramp r, int tone, double i0, double i1, double j0, double j1)
        {
            for (int j = (int)Math.Floor(j0 + 1e-9); j < j1 - 1e-9; j++)
                for (int i = (int)Math.Floor(i0 + 1e-9); i < i1 - 1e-9; i++)
                {
                    GMark m = new GMark();
                    m.R = r; m.T = tone; m.I0 = Math.Max(i0, i); m.I1 = Math.Min(i1, i + 1); m.J0 = Math.Max(j0, j); m.J1 = Math.Min(j1, j + 1);
                    if (m.I1 <= m.I0 || m.J1 <= m.J0) continue;
                    List<GMark> l; long key = AirKey(i, j);
                    if (!airMarks.TryGetValue(key, out l)) { l = new List<GMark>(); airMarks[key] = l; }
                    l.Add(m);
                }
        }

        /// <summary>Letters painted on the ground. Up and right are directions along i or j (+1 or -1 on one of the axes): the top of the letters points up, the text reads towards right.</summary>
        static void AddGroundText(Ramp r, int tone, string text, double baseI, double baseJ, int upI, int upJ, int rightI, int rightJ, double cell)
        {
            PixelFont.Each(text, delegate(int col, int row)
            {
                double u = col * cell, v = (4 - row) * cell;                                   // across, up (from the bottom of the letters)
                double ci = baseI + rightI * u + upI * v, cj = baseJ + rightJ * u + upJ * v;
                double ci2 = ci + (rightI + upI) * cell, cj2 = cj + (rightJ + upJ) * cell;
                AddMark(r, tone, Math.Min(ci, ci2), Math.Max(ci, ci2), Math.Min(cj, cj2), Math.Max(cj, cj2));
            });
        }

        static void BuildAirMarks()
        {
            airMarks = new Dictionary<long, List<GMark>>();
            double rI0 = Airport.RunwayI0, rI1 = Airport.RunwayI1 + 1, rJ0 = Airport.RunwayJ0, rJ1 = Airport.RunwayJ1 + 1, cj = (rJ0 + rJ1) / 2;
            // the edges of the runway, the centre line in dashes
            AddMark(Ramp.White, 3, rI0, rI1, rJ0 + 0.1, rJ0 + 0.22);
            AddMark(Ramp.White, 3, rI0, rI1, rJ1 - 0.22, rJ1 - 0.1);
            for (double x = rI0 + 12; x + 0.9 < rI1 - 12; x += 1.6) AddMark(Ramp.White, 3, x, x + 0.9, cj - 0.07, cj + 0.07);
            foreach (int end in new[] { 0, 1 })
            {
                double sgn = end == 0 ? 1 : -1, e0 = end == 0 ? rI0 : rI1;                  // from the end into the runway
                // the threshold: eight bars across the runway
                foreach (double o in new[] { -1.2, -0.9, -0.6, -0.3, 0.3, 0.6, 0.9, 1.2 })
                {
                    double a = e0 + sgn * 0.25, b = e0 + sgn * 1.45;
                    AddMark(Ramp.White, 3, Math.Min(a, b), Math.Max(a, b), cj + o - 0.07, cj + o + 0.07);
                }
                // the centre line near the ends: shorter dashes
                for (double d = 4.0; d < 12; d += 1.6) { double a = e0 + sgn * d, b = e0 + sgn * (d + 0.9); AddMark(Ramp.White, 3, Math.Min(a, b), Math.Max(a, b), cj - 0.07, cj + 0.07); }
                // the touchdown zone: pairs of bars, then the big blocks of the aiming point
                foreach (double d in new[] { 4.6, 6.2, 7.8 })
                    foreach (double o in new[] { -1.0, 1.0 })
                    {
                        double a = e0 + sgn * d, b = e0 + sgn * (d + 0.7);
                        AddMark(Ramp.White, 3, Math.Min(a, b), Math.Max(a, b), cj + o - 0.12, cj + o + 0.12);
                    }
                foreach (double o in new[] { -0.75, 0.75 })
                {
                    double a = e0 + sgn * 10.0, b = e0 + sgn * 11.7;
                    AddMark(Ramp.White, 3, Math.Min(a, b), Math.Max(a, b), cj + o - 0.22, cj + o + 0.22);
                }
            }
            // the numbers: 09 at the west end (read by a pilot landing towards +i: the top of the letters points down the runway, the text reads towards +j), 27 at the east end
            double cell = 0.27, half = 7 * cell / 2;
            AddGroundText(Ramp.White, 3, "09", rI0 + 1.75, cj - half, 1, 0, 0, 1, cell);
            AddGroundText(Ramp.White, 3, "27", rI1 - 1.75, cj + half, -1, 0, 0, -1, cell);
            // the taxiways: a yellow line down the middle, the exits join it; holding lines before the runway
            double tyc = (Airport.TaxiJ0 + Airport.TaxiJ1 + 1) / 2.0;
            AddMark(Ramp.Yellow, 3, Airport.TaxiI0, Airport.TaxiI1 + 1, tyc - 0.05, tyc + 0.05);
            for (int k = 0; k < Airport.ExitI.Length; k += 2)
            {
                double x = Airport.ExitI[k] + 1.0;
                AddMark(Ramp.Yellow, 3, x - 0.05, x + 0.05, Airport.ConnectJ, tyc);
                double xa = Airport.ExitI[k], xb = Airport.ExitI[k] + 2;
                AddMark(Ramp.Yellow, 3, xa, xb, Airport.ConnectJ + 0.3, Airport.ConnectJ + 0.38);
                for (double d = xa; d < xb; d += 0.6) AddMark(Ramp.Yellow, 3, d, Math.Min(xb, d + 0.3), Airport.ConnectJ + 0.52, Airport.ConnectJ + 0.6);
            }
            // the stands of the apron: a line to the stop bar and the number
            int[] stands = Airport.StandColumns;
            for (int s = 0; s < stands.Length; s++)
            {
                double x = stands[s] + 0.5;
                AddMark(Ramp.Yellow, 3, x - 0.05, x + 0.05, Airport.ApronJ0, Airport.ApronJ1 - 0.1);
                AddMark(Ramp.Yellow, 3, x - 0.7, x + 0.7, Airport.ApronJ1 - 0.1, Airport.ApronJ1);
                AddMark(Ramp.Yellow, 3, x - 0.5, x + 0.5, Airport.ApronJ1 - 1.7, Airport.ApronJ1 - 1.6);
                AddGroundText(Ramp.Yellow, 3, (s + 1).ToString(), x + 0.35, Airport.ApronJ0 + 0.55, 0, 1, 1, 0, 0.2);
            }
        }

        /// <summary>Fills a rectangle of the ground (tile coordinates) with one colour: the four corners are the corners of a diamond.</summary>
        static void FillGroundQuad(Px p, Iso g, double i0, double i1, double j0, double j1, int rgb)
        {
            Point T = new Point(g.X(i0, j0), g.Y(i0, j0, 0)), R = new Point(g.X(i1, j0), g.Y(i1, j0, 0)), B = new Point(g.X(i1, j1), g.Y(i1, j1, 0)), L = new Point(g.X(i0, j1), g.Y(i0, j1, 0));
            for (int y = T.Y; y <= B.Y; y++)
            {
                double xl = y <= L.Y ? QLerp(T, L, y) : QLerp(L, B, y), xr = y <= R.Y ? QLerp(T, R, y) : QLerp(R, B, y);
                int x0 = (int)Math.Round(Math.Min(xl, xr)), x1 = (int)Math.Round(Math.Max(xl, xr));
                p.R(x0, y, Math.Max(1, x1 - x0), 1, rgb);
            }
        }

        static double QLerp(Point a, Point b, int y) { return b.Y == a.Y ? a.X : a.X + (b.X - a.X) * (y - a.Y) / (double)(b.Y - a.Y); }

        /// <summary>The tiles of the airfield: asphalt for the runway and the taxiways, concrete for the apron, and the painted marks.</summary>
        static void PaintAirTile(Px p, Iso g, int i, int j, Ground k, int cx, int cy, int seed)
        {
            if (k == Ground.Runway) Tile(p, cx, cy, C(Ramp.Asphalt, 1), -1, C(Ramp.Asphalt, 2), seed);
            else if (k == Ground.Taxiway) Tile(p, cx, cy, C(Ramp.Asphalt, 2), -1, C(Ramp.Asphalt, 3), seed);
            else
            {
                Tile(p, cx, cy, C(Ramp.Concrete, 2), -1, C(Ramp.Concrete, 1), seed);
                int joint = C(Ramp.Concrete, 1);
                if ((i & 1) == 0) g.Line(g.X(i, j), g.Y(i, j, 0), g.X(i, j + 1), g.Y(i, j + 1, 0), joint, 1);
                if ((j & 1) == 0) g.Line(g.X(i, j), g.Y(i, j, 0), g.X(i + 1, j), g.Y(i + 1, j, 0), joint, 1);
            }
            if (airMarks == null) BuildAirMarks();
            List<GMark> l;
            if (airMarks.TryGetValue(AirKey(i, j), out l)) foreach (GMark m in l) FillGroundQuad(p, g, m.I0, m.I1, m.J0, m.J1, C(m.R, m.T));
        }

        /// <summary>The lights of the runway and the taxiways at night, all in one thing drawn over the airfield (only the ones in view).</summary>
        static void AddAirfieldLights(List<Item> items, Iso g, AnimFrame f)
        {
            if (!Pal.Night) return;
            int x0 = g.X(Airport.I0, Airport.J1), x1 = g.X(Airport.I1, Airport.J0), y0 = g.Y(Airport.I0, Airport.J0, 10), y1 = g.Y(Airport.I1, Airport.J1, 0);
            if (!OnScreen(x0, y0, x1 - x0, y1 - y0)) return;
            double mult = AirTraffic.RunwayInUse(f.Hour * 3600.0) ? 1.0 : 0.65;
            items.Add(Mk(ItemKind.Glow, new Box3(Airport.I0, Airport.I1, Airport.J0, Airport.J1, 0, 2), x0, y0, x1, y1, delegate(Px p)
            {
                foreach (Airport.Lamp l in Airport.Lamps())
                {
                    int sx = g.X(l.I, l.J), sy = g.Y(l.I, l.J, 0);
                    if (!OnScreen(sx - 8, sy - 8, 16, 16)) continue;
                    AssetLight al = AssetLights.AirfieldLamps[l.Kind];
                    DrawLightAt(p, al, sx, sy - (int)al.SourceZ, ViewDir.PlusI, -1, l.Kind == 3 || l.Kind == 5 ? mult * 0.8 : mult);
                    p.R(sx, sy - (int)al.SourceZ, 1, 1, l.Kind == 1 ? Pal.NeonGreen : (l.Kind == 2 ? Pal.NeonRed : (l.Kind == 4 ? Pal.NeonBlue : Pal.NeonWhite)));
                }
            }));
        }
    }
}
