// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The big places of the city: the mall, the multi-storey car park, the library, and the funfair (a big wheel, a carousel, a roller coaster, a big top, stalls and a
    // gate), with the parts of the funfair that move.
    static partial class WorldArt
    {
        // ---------- the mall ----------

        /// <summary>
        /// The mall: one big closed building of four floors over two by two blocks, shop windows below and bands of windows above, a glass atrium with an entrance in the middle of
        /// each side one can see, and a low roof that slopes to both sides with a long skylight of glass along its ridge, from end to end but for the corners.
        /// </summary>
        static void Mall(Iso g, CityBuilding b, double H)
        {
            int hl = (int)H, fh = (int)b.FloorH;
            Walls(g, b, H, Ramp.Stone, TexFor(Ramp.Stone), 6, 4);
            int colsL = (int)Math.Round(b.W * Iso.HW), colsR = (int)Math.Round(b.D * Iso.HW);
            Ramp[] shops = { Ramp.Red, Ramp.Blue, Ramp.Yellow, Ramp.Green, Ramp.Orange };
            for (int side = 0; side < 2; side++)
            {
                bool left = side == 0;
                int cols = left ? colsL : colsR, mid0 = (int)(cols * 0.37), mid1 = (int)(cols * 0.63);
                for (int c = 7; c + 26 < cols; c += 31)                                      // the shop windows of the ground floor, each with its own sign
                {
                    if (c + 24 > mid0 && c < mid1) continue;
                    Window(g, b, left, c, 24, 2, fh - 7, b.Seed + c + side * 50, false, false);
                    Strip(g, b, left, c - 2, 28, fh - 4, 3, C(shops[(c / 31 + side * 2) % shops.Length], left ? 2 : 1));
                    Strip(g, b, left, c - 2, 28, fh - 5, 1, C(shops[(c / 31 + side * 2) % shops.Length], 0));
                }
                for (int f = 1; f < b.Floors; f++)
                    for (int c = 8; c + 14 < cols; c += 19)
                        if (c + 14 <= mid0 || c >= mid1) Window(g, b, left, c, 13, f * fh + 3, fh - 6, b.Seed + c + f * 7 + side * 100, false, false);
                for (int f = 1; f < b.Floors; f++) { Strip(g, b, left, 0, mid0, f * fh, 1, C(Ramp.White, left ? 2 : 1)); Strip(g, b, left, mid1, cols - mid1, f * fh, 1, C(Ramp.White, left ? 2 : 1)); }
            }
            // the atriums: glass from the ground to the roof in the middle of both sides, framed in white
            g.FaceL(b.I0 + b.W * 0.37, b.J0 + b.D + 0.03, 0, b.W * 0.26, hl - 2, C(Ramp.Glass, 2), Curtain(b, true, hl - 2));
            g.FaceR(b.I0 + b.W + 0.03, b.J0 + b.D * 0.63, 0, b.D * 0.26, hl - 2, C(Ramp.Glass, 1), Curtain(b, false, hl - 2));
            foreach (double fr in new[] { 0.37, 0.63 })
            {
                g.Box(b.I0 + b.W * fr - 0.1, b.J0 + b.D - 0.02, 0, 0.2, 0.16, hl, Ramp.White);
                g.Box(b.I0 + b.W - 0.02, b.J0 + b.D * fr - 0.1, 0, 0.16, 0.2, hl, Ramp.White);
            }
            DoorOnL(g, b, 34, 18, Ramp.Steel, true);
            Awning(g, b, (int)Math.Round((b.DoorI - b.I0) * Iso.HW) - 30, 60, 23, 4, Ramp.Red, Ramp.White);
            double dj = b.J0 + b.D * 0.5;                                                       // the entrance on the other side: dark doors under a red canopy
            g.FaceR(b.I0 + b.W + 0.05, dj + 0.75, 0, 1.5, 17, C(Ramp.Dark, 2));
            for (int k = 0; k < 4; k++) { double jj = dj - 0.75 + k * 0.5; g.Line(g.X(b.I0 + b.W + 0.06, jj), g.Y(b.I0 + b.W + 0.06, jj, 0), g.X(b.I0 + b.W + 0.06, jj), g.Y(b.I0 + b.W + 0.06, jj, 17), C(Ramp.Steel, 2), 1); }
            g.Box(b.I0 + b.W, dj - 1.2, 20, 0.45, 2.4, 3, Ramp.Red);
            foreach (double fr in new[] { 0.31, 0.69 })                                         // banners beside the atrium
            {
                int bx = g.X(b.I0 + b.W * fr, b.J0 + b.D), by = g.Y(b.I0 + b.W * fr, b.J0 + b.D, 0);
                g.P.R(bx - 2, by - 44, 5, 24, C(fr < 0.5 ? Ramp.Blue : Ramp.Orange, 2)); g.P.R(bx - 2, by - 44, 5, 2, C(Ramp.White, 2)); g.P.R(bx - 1, by - 36, 3, 3, C(Ramp.White, 3));
            }
            MallRoof(g, b, H);
            BigSign(g, b, Loc.T("MALL"), colsL / 2, hl);                                          // standing on the front edge, before the roof
        }

        /// <summary>A board with big shining letters standing on the edge of the roof of the front, its middle at the column mid, its foot at the height z.</summary>
        static void BigSign(Iso g, CityBuilding b, string text, int mid, int z)
        {
            int xs = 4, ys = 3, tw = PixelFont.Width(text) * xs, cols = tw + 16, c0 = mid - cols / 2, h = 5 * ys + 8;
            Strip(g, b, true, c0 - 2, cols + 4, z - 1, h + 3, C(Ramp.Dark, 3));
            Strip(g, b, true, c0, cols, z, h, C(Ramp.Dark, 1));
            int rgb = Pal.Night ? Pal.NeonRed : Pal.Shift(Pal.NeonRed), under = C(Ramp.Red, 0);
            int xW = g.X(b.I0, b.J0 + b.D), yW = g.Y(b.I0, b.J0 + b.D, 0);
            PixelFont.Each(text, delegate(int tx, int ty)
            {
                for (int k = 0; k < xs; k++)
                {
                    int c = c0 + 8 + tx * xs + k, y = yW + c / 2 - z - h + 4 + ty * ys;
                    g.P.R(xW + c, y, 1, ys, rgb);
                    if (k == xs - 1) g.P.R(xW + c + 1, y + 1, 1, ys, under);
                }
            });
        }

        /// <summary>A strip of colour on a wall of a building: from the column c0 (cols wide), at the height z, h high.</summary>
        static void Strip(Iso g, CityBuilding b, bool left, int c0, int cols, int z, int h, int rgb)
        {
            int x0 = left ? g.X(b.I0, b.J0 + b.D) : g.X(b.I0 + b.W, b.J0 + b.D), y0 = left ? g.Y(b.I0, b.J0 + b.D, 0) : g.Y(b.I0 + b.W, b.J0 + b.D, 0);
            for (int c = c0; c < c0 + cols; c++) g.P.R(x0 + c, (left ? y0 + c / 2 : y0 - c / 2) - z - h, 1, h, rgb);
        }

        /// <summary>The roof of the mall: two flat slopes from the long sides up to a ridge along i, with seams, a skylight of glass along the ridge and plant rooms in the corners.</summary>
        static void MallRoof(Iso g, CityBuilding b, double H)
        {
            double i0 = b.I0, i1 = b.I0 + b.W, j0 = b.J0, j1 = b.J0 + b.D, jm = (j0 + j1) / 2, rise = 18, half = b.D / 2;
            Func<double, double> z = delegate(double j) { return H + rise * (1 - Math.Abs(j - jm) / half); };
            g.Poly(C(Ramp.Concrete, 3), g.Pt(i0, j0, H), g.Pt(i1, j0, H), g.Pt(i1, jm, H + rise), g.Pt(i0, jm, H + rise));        // the far slope, in the light
            g.Poly(C(Ramp.Concrete, 2), g.Pt(i0, jm, H + rise), g.Pt(i1, jm, H + rise), g.Pt(i1, j1, H), g.Pt(i0, j1, H));        // the near one
            g.Poly(C(Ramp.Stone, 1), g.Pt(i1, j0, H), g.Pt(i1, jm, H + rise), g.Pt(i1, j1, H));                                   // the gable one can see
            for (double i = i0 + 0.8; i < i1 - 0.2; i += 0.8)                                                                      // the seams of the sheets
            {
                g.Line(g.X(i, j0), g.Y(i, j0, H), g.X(i, jm), g.Y(i, jm, H + rise), C(Ramp.Concrete, 2), 1);
                g.Line(g.X(i, jm), g.Y(i, jm, H + rise), g.X(i, j1), g.Y(i, j1, H), C(Ramp.Concrete, 1), 1);
            }
            // the skylight along the ridge, from end to end but for the corners
            double a = i0 + 1.5, c = i1 - 1.5, wide = 2.3, far = jm - wide, near = jm + wide;
            int glassFar = Pal.Night ? Pal.WarmLight : C(Ramp.Glass, 3), glassNear = Pal.Night ? Pal.WarmLightDeep : C(Ramp.Glass, 2), bar = C(Ramp.Steel, 1);
            g.Poly(glassFar, g.Pt(a, far, z(far) + 1), g.Pt(c, far, z(far) + 1), g.Pt(c, jm, H + rise + 3), g.Pt(a, jm, H + rise + 3));
            g.Poly(glassNear, g.Pt(a, jm, H + rise + 3), g.Pt(c, jm, H + rise + 3), g.Pt(c, near, z(near) + 1), g.Pt(a, near, z(near) + 1));
            g.Poly(Pal.Night ? Pal.WarmLightDeep : C(Ramp.Glass, 1), g.Pt(c, far, z(far) + 1), g.Pt(c, jm, H + rise + 3), g.Pt(c, near, z(near) + 1));
            for (double i = a; i <= c + 0.01; i += (c - a) / 14)
            {
                g.Line(g.X(i, far), g.Y(i, far, z(far) + 1), g.X(i, jm), g.Y(i, jm, H + rise + 3), bar, 1);
                g.Line(g.X(i, jm), g.Y(i, jm, H + rise + 3), g.X(i, near), g.Y(i, near, z(near) + 1), bar, 1);
            }
            if (!Pal.Night)
                for (double i = a + 0.5; i < c - 1.2; i += 2.4) g.Line(g.X(i, near - 0.2), g.Y(i, near - 0.2, z(near - 0.2) + 1.5), g.X(i + 0.9, jm + 0.2), g.Y(i + 0.9, jm + 0.2, z(jm + 0.2) + 2.5), C(Ramp.White, 3), 1);        // glints
            foreach (double jj in new[] { far, jm - wide / 2, jm, jm + wide / 2, near })
            {
                double zz = jj == jm ? H + rise + 3 : (jj == far || jj == near ? z(jj) + 1 : (z(far) + H + rise + 4) / 2);
                g.Line(g.X(a, jj), g.Y(a, jj, zz), g.X(c, jj), g.Y(c, jj, zz), jj == jm ? C(Ramp.White, 3) : bar, jj == jm ? 2 : 1);
            }
            // the eaves and the edges of the gable
            g.Line(g.X(i0, j1), g.Y(i0, j1, H), g.X(i1, j1), g.Y(i1, j1, H), C(Ramp.White, 3), 2);
            g.Line(g.X(i0, j0), g.Y(i0, j0, H), g.X(i1, j0), g.Y(i1, j0, H), C(Ramp.White, 2), 2);
            g.Line(g.X(i0, j0), g.Y(i0, j0, H), g.X(i0, jm), g.Y(i0, jm, H + rise), C(Ramp.White, 2), 1); g.Line(g.X(i0, jm), g.Y(i0, jm, H + rise), g.X(i0, j1), g.Y(i0, j1, H), C(Ramp.White, 3), 1);
            g.Line(g.X(i1, j0), g.Y(i1, j0, H), g.X(i1, jm), g.Y(i1, jm, H + rise), C(Ramp.White, 2), 2); g.Line(g.X(i1, jm), g.Y(i1, jm, H + rise), g.X(i1, j1), g.Y(i1, j1, H), C(Ramp.White, 2), 2);
            // plant rooms and vents in the four corners
            foreach (double ci in new[] { i0 + 0.35, i1 - 1.15 })
                foreach (double cj in new[] { j0 + 0.8, j1 - 1.8 })
                {
                    g.Box(ci, cj, z(cj + 0.4) - 1, 0.8, 0.8, 8, Ramp.Steel);
                    g.Box(ci + 0.15, cj + 1.05, z(cj + 1.2) - 1, 0.35, 0.35, 5, Ramp.Concrete);
                }
        }

        // ---------- the car park ----------

        static readonly int[] CarPaint = { 0xD94A3A, 0x4C8DD6, 0xF0F0EC, 0x2A2F3A, 0xE0C060, 0x58B97B, 0x9AA5B8 };

        /// <summary>A multi-storey car park: open decks one above the other with a parapet, columns, cars standing on them, a ramp at the side, a blue P, lamps on the roof deck.</summary>
        static void Garage(Iso g, CityBuilding b, double H)
        {
            int hl = (int)H, fh = (int)b.FloorH;
            // the dark inside first, then deck after deck (a slab, a parapet at the front and the side, columns, cars)
            g.FaceL(b.I0, b.J0 + b.D, 0, b.W, hl, C(Ramp.Dark, 2));
            g.FaceR(b.I0 + b.W, b.J0 + b.D, 0, b.D, hl, C(Ramp.Dark, 1));
            for (int f = 0; f < b.Floors; f++)
            {
                int z = f * fh;
                if (f > 0) g.Box(b.I0, b.J0, z - 1, b.W, b.D, 2, Ramp.Concrete);
                // cars on this deck, seen between the parapet and the slab above
                if (f < b.Floors - 1 || true)
                    for (int k = 0; k < 5; k++)
                    {
                        if (City.Hash(b.Seed + k, f, 83) % 100 < 28) continue;
                        double ci = b.I0 + b.W * (k + 0.5) / 5.0, cj = b.J0 + b.D - 0.45;
                        int x = g.X(ci, cj), y = g.Y(ci, cj, z + 1);
                        int col = Pal.Shift(CarPaint[City.Hash(b.Seed + k, f, 84) % CarPaint.Length]);
                        g.P.R(x - 4, y - 4, 9, 3, col); g.P.R(x - 2, y - 6, 5, 2, Pal.Light(col, 0.35)); g.P.R(x - 4, y - 1, 2, 1, C(Ramp.Dark, 1)); g.P.R(x + 3, y - 1, 2, 1, C(Ramp.Dark, 1));
                    }
                for (int k = 0; k <= 5; k++) g.Box(b.I0 + b.W * k / 5.0 - 0.05, b.J0 + b.D - 0.14, z + 1, 0.1, 0.1, fh - 2, Ramp.Concrete);       // the columns in front
                g.Box(b.I0, b.J0 + b.D - 0.05, z, b.W, 0.12, 4, Ramp.Concrete);                                                                   // the parapet at the front
                g.Box(b.I0 + b.W - 0.1, b.J0, z, 0.12, b.D, 4, Ramp.Concrete);                                                                   // and at the side
            }
            // the roof deck: an open floor with a parapet, lamp posts and two cars
            g.Box(b.I0, b.J0, H - 1, b.W, b.D, 2, Ramp.Concrete);
            g.Top(b.I0, b.J0, H + 1, b.W, b.D, C(Ramp.Asphalt, 2));
            for (int k = 0; k < 4; k++) g.P.R(g.X(b.I0 + 0.3 + k * 1.2, b.J0 + 1.5), g.Y(b.I0 + 0.3 + k * 1.2, b.J0 + 1.5, H + 1), 1, 1, C(Ramp.White, 2));
            foreach (double fr in new[] { 0.2, 0.8 })
            {
                int lx = g.X(b.I0 + b.W * fr, b.J0 + 0.4), ly = g.Y(b.I0 + b.W * fr, b.J0 + 0.4, H + 1);
                g.P.R(lx, ly - 18, 1, 18, C(Ramp.Steel, 1)); g.P.R(lx - 2, ly - 19, 5, 1, C(Ramp.Steel, 2));
            }
            g.Box(b.I0, b.J0 + b.D - 0.05, H + 1, b.W, 0.1, 3, Ramp.Concrete); g.Box(b.I0 + b.W - 0.1, b.J0, H + 1, 0.1, b.D, 3, Ramp.Concrete);
            // the ramp up the side: slanted stripes on the side wall, and the sign at the entrance
            int xs = g.X(b.I0 + b.W, b.J0 + b.D), ys = g.Y(b.I0 + b.W, b.J0 + b.D, 0), colsR = (int)Math.Round(b.D * Iso.HW);
            for (int c = 0; c < colsR; c += 2) g.P.R(xs + c, ys - c / 2 - 8 - c / 4, 1, 2, C(Ramp.Yellow, 2));
            SignBoard(g, b, "P", 6, 12, 22, 12, Ramp.Blue, 0xFFFFFF, false);
        }

        // ---------- the library ----------

        /// <summary>The library: a cream stone building with tall arched windows, a portico with six columns and a pediment, steps, the name on the frieze, a lantern on the roof.</summary>
        static void Library(Iso g, CityBuilding b, double H)
        {
            int hl = (int)H;
            Walls(g, b, H, Ramp.Cream, TexFor(Ramp.Cream), 4, 3);
            int colsL = (int)Math.Round(b.W * Iso.HW);
            for (int k = 0; k < 4; k++) if (k != 1 && k != 2) Window(g, b, true, (int)Math.Round(colsL * (k + 0.5) / 4) - 6, 12, 8, 24, b.Seed + k, false, true);
            for (int k = 0; k < 3; k++) Window(g, b, false, (int)Math.Round(b.D * Iso.HW * (k + 0.5) / 3) - 6, 12, 8, 24, b.Seed + 9 + k, false, true);
            // the portico: steps, six columns, the beam with the name, a triangular pediment
            double pj = b.J0 + b.D, pw = b.W * 0.5, pi0 = b.I0 + (b.W - pw) / 2;
            g.Box(pi0 - 0.1, pj, 0, pw + 0.2, 0.55, 3, Ramp.Concrete);
            g.Box(pi0 - 0.05, pj, 3, pw + 0.1, 0.4, 3, Ramp.Concrete);
            for (int k = 0; k < 6; k++) g.Box(pi0 + 0.06 + k * (pw - 0.28) / 5.0, pj + 0.12, 6, 0.16, 0.16, 28, Ramp.White);
            g.Box(pi0 - 0.05, pj + 0.02, 34, pw + 0.1, 0.5, 6, Ramp.White);
            int fx = g.X(pi0, pj + 0.52), fy = g.Y(pi0, pj + 0.52, 40), fcols = (int)Math.Round(pw * Iso.HW);
            Point a1 = new Point(fx - 4, fy + 0), a2 = new Point(fx + fcols + 4, fy + fcols / 2), apex = new Point(fx + fcols / 2, fy - 12 + fcols / 4);
            g.Poly(C(Ramp.White, 2), a1, a2, apex);
            g.P.R(apex.X - 1, apex.Y + 4, 3, 3, C(Ramp.Cream, 1));
            g.WallText(Loc.T("LIBRARY"), g.X(pi0, pj + 0.5), g.Y(pi0, pj + 0.5, 0) - 38, (fcols - PixelFont.Width(Loc.T("LIBRARY"))) / 2, C(Ramp.Dark, 2), 1, false);
            DoorOnL(g, b, 14, 18, Ramp.Wood, false);
            FlatRoof(g, b, H, Ramp.Cream, false);
            g.Box(b.I0 + b.W * 0.4, b.J0 + b.D * 0.3, H, b.W * 0.2, b.D * 0.3, 8, Ramp.White);
        }

        // ---------- the funfair ----------

        static double[] CoasterAt(double t)
        {
            double a = t * 2 * Math.PI;
            return new[] { 44 * Math.Cos(a), 28 * Math.Sin(2 * a), 24 + 13 * Math.Sin(3 * a + 1) };
        }

        static void FunProp(RayScene s, int kind, int seed)
        {
            RMat steel = RMat.Of(Ramp.Steel), red = RMat.Of(Ramp.Red), white = RMat.Of(Ramp.White);
            switch (kind)
            {
                case 41:                                                    // the stand of the big wheel: two A-frames and the hub (the wheel itself moves, see FunMotion)
                    s.Shadow(0, 0, 40, 14);
                    foreach (double v in new[] { -6.0, 6.0 })
                    {
                        s.Hull(RMat.Of(Ramp.Blue), -26, v - 1.4, 0, -24, v + 1.4, 0, 0, v - 1.4, 62, 0, v + 1.4, 62, -26, v - 1.4, 3, -24, v + 1.4, 3, 2, v - 1.4, 62, 2, v + 1.4, 62);
                        s.Hull(RMat.Of(Ramp.Blue), 26, v - 1.4, 0, 24, v + 1.4, 0, 0, v - 1.4, 62, 0, v + 1.4, 62, 26, v - 1.4, 3, 24, v + 1.4, 3, -2, v - 1.4, 62, -2, v + 1.4, 62);
                    }
                    s.Box(RMat.Of(Ramp.Yellow), -3, 3, -8, 8, 58, 64);
                    s.Box(RMat.Of(Ramp.Orange), -8, 8, -3, 3, 0, 7);                                    // the boarding step
                    break;
                case 42:                                                    // the carousel: a round platform, a pole, a striped roof
                    s.Shadow(0, 0, 24, 14);
                    s.Frustum(RMat.Of(Ramp.Wood), 'z', 0, 0, 0, 3, 19, 19, 16);
                    s.Frustum(RMat.Of(Ramp.Yellow), 'z', 0, 0, 3, 1.2, 19.5, 19.5, 16);
                    s.Frustum(RMat.Of(Ramp.Steel), 'z', 0, 0, 3, 28, 1.8, 1.8, 8);
                    for (int k = 0; k < 8; k++)
                    {
                        double a0 = k * Math.PI / 4, a1 = (k + 1) * Math.PI / 4, r = 22;
                        s.Hull(k % 2 == 0 ? RMat.Of(Ramp.Red) : RMat.Of(Ramp.White), 0, 0, 40, Math.Cos(a0) * r, Math.Sin(a0) * r, 29, Math.Cos(a1) * r, Math.Sin(a1) * r, 29, 0, 0, 38.8, Math.Cos(a0) * (r - 0.5), Math.Sin(a0) * (r - 0.5), 28, Math.Cos(a1) * (r - 0.5), Math.Sin(a1) * (r - 0.5), 28);
                    }
                    s.Sphere(RMat.Of(Ramp.Yellow, 1), 0, 0, 41, 1.8);
                    break;
                case 43:                                                    // the roller coaster: a track of thin rails on thin supports (the cars move, see FunMotion)
                    {
                        int n = 56;
                        RMat rail = RMat.Of(Ramp.Red, 1), supp = RMat.Of(Ramp.White, -1);
                        s.Shadow(0, 0, 50, 30);
                        for (int k = 0; k < n; k++)
                        {
                            double[] p0 = CoasterAt((double)k / n), p1 = CoasterAt((double)(k + 1) / n);
                            s.Hull(rail, p0[0], p0[1] - 1.6, p0[2], p0[0], p0[1] + 1.6, p0[2], p1[0], p1[1] - 1.6, p1[2], p1[0], p1[1] + 1.6, p1[2],
                                   p0[0], p0[1] - 1.6, p0[2] + 1.6, p0[0], p0[1] + 1.6, p0[2] + 1.6, p1[0], p1[1] - 1.6, p1[2] + 1.6, p1[0], p1[1] + 1.6, p1[2] + 1.6);
                            if (k % 4 == 0) s.Box(supp, p0[0] - 0.7, p0[0] + 0.7, p0[1] - 0.7, p0[1] + 0.7, 0, p0[2]);
                        }
                        s.Box(RMat.Of(Ramp.Orange), -50, -38, -8, 8, 0, 4);                                  // the station
                        break;
                    }
                case 44:                                                    // a stall: a counter, a striped awning, a sign
                    {
                        Ramp ac = seed % 2 == 0 ? Ramp.Red : Ramp.Blue;
                        s.Shadow(1, 2, 17, 11);
                        s.Box(RMat.Of(Ramp.Wood), -14, 14, -8, 8, 0, 14);
                        s.Box(RMat.Of(Ramp.Wood, 1), -15, 15, 2, 10, 13, 15);
                        s.Box(RMat.Glassy(0), -10, 10, 7.8, 8.6, 15, 24);
                        for (int k = 0; k < 7; k++)
                        {
                            double u0 = -14 + k * 4, u1 = u0 + 4;
                            s.Hull(k % 2 == 0 ? RMat.Of(ac) : white, u0, -8, 28, u1, -8, 28, u0, 12, 22, u1, 12, 22, u0, -8, 26.8, u1, -8, 26.8, u0, 12, 20.8, u1, 12, 20.8);
                        }
                        s.Sphere(RMat.Lamp(Pal.WarmLight), -8, 11, 21, 1.1); s.Sphere(RMat.Lamp(Pal.WarmLight), 8, 11, 21, 1.1);
                        break;
                    }
                case 46:                                                    // the big top: a round tent with a striped roof, a pennant on top
                    {
                        s.Shadow(0, 0, 32, 20);
                        s.Frustum(RMat.Of(Ramp.White), 'z', 0, 0, 0, 14, 26, 26, 16);
                        for (int k = 0; k < 12; k++)
                        {
                            double a0 = k * Math.PI / 6, a1 = (k + 1) * Math.PI / 6, r = 28;
                            s.Hull(k % 2 == 0 ? RMat.Of(Ramp.Red) : white, 0, 0, 50, Math.Cos(a0) * r, Math.Sin(a0) * r, 14, Math.Cos(a1) * r, Math.Sin(a1) * r, 14, 0, 0, 48.6, Math.Cos(a0) * (r - 0.6), Math.Sin(a0) * (r - 0.6), 13, Math.Cos(a1) * (r - 0.6), Math.Sin(a1) * (r - 0.6), 13);
                        }
                        s.Frustum(RMat.Of(Ramp.Steel), 'z', 0, 0, 50, 10, 0.7, 0.5, 5);
                        for (int k = 0; k < 4; k++) s.Box(RMat.Of(Ramp.Yellow), 0.7 + k * 1.6, 2.3 + k * 1.6, -0.3, 0.3, 58 - k * 0.8, 61 - k * 0.8);
                        s.Box(RMat.Of(Ramp.Dark, 2), 24, 26.5, -5, 5, 0, 11);
                        break;
                    }
            }
        }

        /// <summary>The gate of the funfair: two towers with pointed roofs and an arch with lamps; along i or along j.</summary>
        static void FunGate(RayScene s, bool alongJ)
        {
            Action<RMat, double, double, double, double, double, double> box = delegate(RMat m, double a0, double a1, double d0, double d1, double z0, double z1)
            {
                if (alongJ) s.Box(m, d0, d1, a0, a1, z0, z1); else s.Box(m, a0, a1, d0, d1, z0, z1);
            };
            foreach (double u in new[] { -32.0, 32.0 })
            {
                box(RMat.Of(Ramp.Blue), u - 4, u + 4, -4, 4, 0, 40);
                box(RMat.Of(Ramp.Yellow), u - 5, u + 5, -5, 5, 40, 43);
                s.Frustum(RMat.Of(Ramp.Red), 'z', alongJ ? 0 : u, alongJ ? u : 0, 43, 10, 5.5, 0.5, 8);
            }
            box(RMat.Of(Ramp.Red), -28, 28, -2.5, 2.5, 30, 40);
            box(RMat.Of(Ramp.Yellow), -28, 28, -3, 3, 40, 42);
            for (int k = 0; k < 11; k++)
            {
                double u = -25 + k * 5;
                RMat bulb = RMat.Lamp(k % 2 == 0 ? Pal.NeonYellow : Pal.NeonRed);
                if (alongJ) s.Sphere(bulb, 2.9, u, 35, 1.2); else s.Sphere(bulb, u, 2.9, 35, 1.2);
            }
        }

        /// <summary>The moving parts of the funfair: the big wheel turns with its gondolas, the horses of the carousel go round and up and down, the cars run along the roller coaster.</summary>
        static void FunMotion(Px p, Iso g, int kind, double ci, double cj, long ms)
        {
            double t = ms / 1000.0, ox = ci * Iso.HW, oy = cj * Iso.HW;
            if (kind >= CityMap.PirateKind) { RideMotion(p, g, kind, ox, oy, ms); return; }
            if (kind == 41)
            {
                double hub = 60, r = 36, a0 = t * 0.32;
                int[] gcol = { 0xE0525A, 0xF2C94C, 0x4C8DD6, 0x58B97B, 0xF08A1E, 0xB58CF2 };
                foreach (double dv in new[] { -6.0, 6.0 })
                {
                    Point prev = Point.Empty;
                    for (int k = 0; k <= 28; k++)
                    {
                        double an = k * 2 * Math.PI / 28;
                        Point q = g.Pt3(ox + r * Math.Cos(an), oy + dv, hub + r * Math.Sin(an));
                        if (k > 0) g.Line(prev.X, prev.Y, q.X, q.Y, C(Ramp.White, 1), 1);
                        prev = q;
                    }
                    Point hb = g.Pt3(ox, oy + dv, hub);
                    for (int k = 0; k < 8; k++)
                    {
                        double an = a0 + k * Math.PI / 4;
                        Point q = g.Pt3(ox + r * Math.Cos(an), oy + dv, hub + r * Math.Sin(an));
                        g.Line(hb.X, hb.Y, q.X, q.Y, C(Ramp.Steel, 2), 1);
                    }
                }
                for (int k = 0; k < 12; k++)
                {
                    double an = a0 + k * Math.PI / 6;
                    Point q = g.Pt3(ox + r * Math.Cos(an), oy, hub + r * Math.Sin(an));
                    int col = Pal.Shift(gcol[k % gcol.Length]);
                    p.R(q.X - 3, q.Y, 7, 6, col); p.R(q.X - 3, q.Y, 7, 1, Pal.Light(col, 0.35)); p.R(q.X, q.Y - 2, 1, 2, C(Ramp.Steel, 1));
                    p.P(q.X - 1, q.Y + 2, Pal.Shift(0xF2C9A0));
                }
                Point h = g.Pt3(ox, oy, hub);
                p.R(h.X - 2, h.Y - 2, 5, 5, C(Ramp.Yellow, 2));
            }
            else if (kind == 42)
            {
                for (int k = 0; k < 8; k++)
                {
                    double an = t * 0.9 + k * Math.PI / 4, up = 6 + 4 * Math.Abs(Math.Sin(t * 2.2 + k));
                    Point q = g.Pt3(ox + 14 * Math.Cos(an), oy + 14 * Math.Sin(an), up);
                    int col = Pal.Shift(k % 2 == 0 ? 0xF4F0E0 : 0xE88CB4);
                    p.R(q.X, q.Y - 14, 1, 14, C(Ramp.Yellow, 1));
                    p.R(q.X - 3, q.Y - 4, 7, 4, col); p.R(q.X + 2, q.Y - 7, 3, 3, col); p.P(q.X + 4, q.Y - 6, 0x20232C);
                }
            }
            else if (kind == 43)
            {
                double tt = (t * 0.05) % 1.0;
                for (int c = 0; c < 3; c++)
                {
                    double[] q = CoasterAt((tt - c * 0.012 + 1.0) % 1.0);
                    Point pt = g.Pt3(ox + q[0], oy + q[1], q[2] + 3.5);
                    p.R(pt.X - 4, pt.Y - 3, 9, 4, c == 0 ? C(Ramp.Red, 3) : C(Ramp.Blue, 2)); p.R(pt.X - 3, pt.Y - 5, 3, 2, Pal.Shift(0xF2C9A0)); p.R(pt.X + 1, pt.Y - 5, 3, 2, Pal.Shift(0xE0A87C));
                }
            }
        }
    }
}
