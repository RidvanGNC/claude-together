// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ClaudeTogether
{
    // Buildings: windows, doors, roofs.
    static partial class WorldArt
    {
        // ---------- windows, doors, roofs ----------

        static bool LitWindow(CityBuilding b, int floor, int k)
        {
            return Pal.Level < 0.7 && City.Hash(b.Seed + k * 7, floor, 55) % 100 < 22 + (int)(70 * (1.0 - Pal.Level));
        }

        /// <summary>
        /// A window on a wall. c0: its first column from the near end of the wall; the sill is at z0 and the window hh high. Glass catches the sky
        /// (lighter at the top, a diagonal glint), some have a curtain, and at night some are lit.
        /// </summary>
        static void Window(Iso g, CityBuilding b, bool left, int c0, int ww, int z0, int hh, int seed, bool shutters, bool arched)
        {
            int xBase, yBase, dyStep;
            if (left) { xBase = g.X(b.I0, b.J0 + b.D); yBase = g.Y(b.I0, b.J0 + b.D, 0); dyStep = 1; }
            else { xBase = g.X(b.I0 + b.W, b.J0 + b.D); yBase = g.Y(b.I0 + b.W, b.J0 + b.D, 0); dyStep = -1; }
            int frame = left ? C(Ramp.White, 2) : C(Ramp.White, 1);
            int frameDark = left ? C(Ramp.White, 1) : C(Ramp.White, 0);
            bool lit = LitWindow(b, z0 / 12, seed);
            bool curtain = !lit && City.Hash(seed, z0, 17) % 4 == 0;
            for (int c = -1; c <= ww; c++)
            {
                int x = xBase + c0 + c;
                int yb = yBase + dyStep * ((c0 + c) / 2);
                int top = yb - z0 - hh;
                bool edge = c <= 0 || c >= ww - 1;
                if (c < 0 || c >= ww) { if (shutters) g.P.R(x, top, 1, hh, c < 0 ? C(Ramp.Green, left ? 2 : 1) : C(Ramp.Green, left ? 2 : 1)); continue; }
                g.P.R(x, yb - z0, 1, 1, frame);                                                          // the sill
                if (edge) { g.P.R(x, top, 1, hh, frame); continue; }
                int arch = arched && (c == 1 || c == ww - 2) ? 2 : 0;
                g.P.R(x, top + arch, 1, 1, frame);
                for (int r = 1 + arch; r < hh - 1; r++)
                {
                    int rgb;
                    if (lit) rgb = r > hh / 2 ? Pal.WarmLightDeep : Pal.WarmLight;
                    else
                    {
                        rgb = r < hh / 3 ? C(Ramp.Glass, left ? 3 : 2) : (r < hh * 2 / 3 ? C(Ramp.Glass, left ? 2 : 1) : C(Ramp.Glass, left ? 1 : 0));
                        if (((c + r) % 9 == 0) && r > 1 && r < hh - 3) rgb = Pal.Light(rgb, 0.35);
                        if (curtain && r < hh / 3 + 1) rgb = C(Ramp.Cream, left ? 3 : 2);
                    }
                    if (c == ww / 2 || r == hh / 2) rgb = frame;                                             // the bars
                    g.P.P(x, top + r, rgb);
                }
                g.P.P(x, top + hh - 1, frameDark);
            }
            if (lit && curGlows != null) curGlows.Add(new[] { xBase + c0, yBase + dyStep * (c0 / 2) - z0 - hh, ww, hh, Pal.WarmLight, dyStep });
            int fw = ww, fh = hh;
            bool fl = left;
            BlitRelief(g, "wf" + (left ? "L" : "R") + ww + "_" + hh, delegate { return MakeWindowFrame(fl, fw, fh); }, xBase + c0, yBase + dyStep * (c0 / 2) - z0);
        }

        static void WindowsRow(Iso g, CityBuilding b, bool left, int floor, int n, int ww, int hh, int sill, bool shutters)
        {
            int cols = (int)Math.Round((left ? b.W : b.D) * Iso.HW);
            for (int k = 0; k < n; k++)
            {
                int c0 = (int)Math.Round(cols * (k + 0.5) / n) - ww / 2;
                Window(g, b, left, c0, ww, (int)(floor * b.FloorH + sill), hh, b.Seed + k + (left ? 0 : 50) + floor * 3, shutters, false);
            }
        }

        /// <summary>A door on the front wall at the building's door position: frame, panels, a handle, a lamp over it, a step.</summary>
        static void DoorOnL(Iso g, CityBuilding b, int ww, int hh, Ramp door, bool glass)
        {
            int cols0 = (int)Math.Round((b.DoorI - b.I0) * Iso.HW) - ww / 2;
            int xW = g.X(b.I0, b.J0 + b.D), yW = g.Y(b.I0, b.J0 + b.D, 0);
            for (int c = -1; c <= ww; c++)
            {
                int x = xW + cols0 + c, yb = yW + (cols0 + c) / 2;
                bool edge = c < 0 || c >= ww;
                if (edge) { g.P.R(x, yb - hh - 1, 1, hh + 1, C(Ramp.White, 2)); continue; }
                g.P.R(x, yb - hh, 1, hh, glass ? C(Ramp.Glass, 2) : C(door, 2));
                g.P.P(x, yb - hh, C(Ramp.White, 3));
                if (glass)
                {
                    g.P.R(x, yb - hh + 1, 1, hh - 2, c % 6 < 5 ? C(Ramp.Glass, (c * 5) % 3 == 0 ? 3 : 2) : C(Ramp.Steel, 2));
                    if (c == ww / 2 || c == ww / 2 - 1) g.P.R(x, yb - hh, 1, hh, C(Ramp.Steel, 2));
                }
                else
                {
                    if (c % 5 == 2) g.P.R(x, yb - hh + 3, 1, hh - 6, C(door, 1));
                    if (c == ww - 3) g.P.R(x, yb - hh / 2, 1, 2, C(Ramp.Yellow, 3));
                }
            }
            g.Box(b.DoorI - ww / 48.0 - 0.07, b.J0 + b.D, 0, ww / 24.0 + 0.14, 0.12, 2, Ramp.Concrete);
            int dw = ww, dh = hh;
            BlitRelief(g, "df" + ww + "_" + hh, delegate { return MakeDoorFrame(dw, dh); }, xW + cols0, yW + cols0 / 2);
        }

        /// <summary>A striped awning over the front wall: stripes in two colours, a scalloped edge, a shadow on the wall.</summary>
        static void Awning(Iso g, CityBuilding b, int c0, int cols, int z, int h, Ramp a, Ramp bb)
        {
            int xW = g.X(b.I0, b.J0 + b.D), yW = g.Y(b.I0, b.J0 + b.D, 0);
            for (int c = 0; c < cols; c++)
            {
                int x = xW + c0 + c, yb = yW + (c0 + c) / 2;
                bool one = (c / 4) % 2 == 0;
                Ramp rr = one ? a : bb;
                int top = yb - z - h;
                g.P.R(x, top, 1, h, C(rr, 2)); g.P.P(x, top, C(rr, 3));
                g.P.P(x, top + h, C(rr, 1)); if (c % 4 == 1 || c % 4 == 2) g.P.P(x, top + h + 1, C(rr, 1));
                g.P.RA(x, top + h + 2, 1, 5, 0x000000, 40);
            }
        }

        /// <summary>A sign board on the front wall with letters that give light at night (food places, shops); the glow is noted for the scene.</summary>
        static void SignBoard(Iso g, CityBuilding b, string text, int c0, int cols, int z, int h, Ramp board, int letter, bool glows)
        {
            int xW = g.X(b.I0, b.J0 + b.D), yW = g.Y(b.I0, b.J0 + b.D, 0);
            for (int c = -1; c <= cols; c++)
            {
                int x = xW + c0 + c, yb = yW + (c0 + c) / 2, top = yb - z - h;
                bool edge = c < 0 || c >= cols;
                g.P.R(x, top - 1, 1, h + 2, edge ? C(Ramp.Dark, 3) : C(board, 1));
                if (!edge) { g.P.P(x, top, C(board, 2)); g.P.P(x, top + h - 1, C(board, 0)); }
            }
            int tw = PixelFont.Width(text);
            bool on = glows && Pal.Night;
            int rgb = on ? letter : Pal.Shift(letter);
            int xs = tw * 2 <= cols - 4 ? 2 : 1;
            g.WallText(text, xW, yW - z - h + (h - 5) / 2, c0 + (cols - tw * xs) / 2, rgb, xs, false);
            if (glows && curGlows != null) curGlows.Add(new[] { xW + c0, yW + c0 / 2 - z - h, cols, h + 2, letter, 1 });
        }

        /// <summary>A gable roof with tile rows, a ridge cap and a shadow under the eaves; the ridge runs along i or along j.</summary>
        static void GableRoof(Iso g, CityBuilding b, double H, Ramp roof, int rh, bool ridgeAlongI)
        {
            int dark = C(roof, 0), shade = C(roof, 1), baseC = C(roof, 2), light = C(roof, 3);
            double ov = 0.07;
            if (ridgeAlongI)
            {
                double jm = b.J0 + b.D / 2;
                g.Poly(C(Ramp.Cream, 1), g.Pt(b.I0 + b.W, b.J0, H), g.Pt(b.I0 + b.W, b.J0 + b.D, H), g.Pt(b.I0 + b.W, jm, H + rh));      // the gable end
                g.Poly(baseC, g.Pt(b.I0 - ov, b.J0 + b.D + ov, H - 1), g.Pt(b.I0 + b.W + ov, b.J0 + b.D + ov, H - 1), g.Pt(b.I0 + b.W + ov, jm, H + rh + 1), g.Pt(b.I0 - ov, jm, H + rh + 1));
                for (int k = 0; k < 7; k++)
                {
                    double t = (k + 0.5) / 7.0;
                    g.Line(g.X(b.I0 - ov, jm + (b.D / 2 + ov) * t), g.Y(b.I0 - ov, jm + (b.D / 2 + ov) * t, H + rh + 1 - (rh + 2) * t), g.X(b.I0 + b.W + ov, jm + (b.D / 2 + ov) * t), g.Y(b.I0 + b.W + ov, jm + (b.D / 2 + ov) * t, H + rh + 1 - (rh + 2) * t), k % 2 == 0 ? shade : baseC, 1);
                }
                g.Line(g.X(b.I0 - ov, b.J0 + b.D + ov), g.Y(b.I0 - ov, b.J0 + b.D + ov, H - 1), g.X(b.I0 + b.W + ov, b.J0 + b.D + ov), g.Y(b.I0 + b.W + ov, b.J0 + b.D + ov, H - 1), dark, 1);
                g.Line(g.X(b.I0 - ov, jm), g.Y(b.I0 - ov, jm, H + rh + 1), g.X(b.I0 + b.W + ov, jm), g.Y(b.I0 + b.W + ov, jm, H + rh + 1), light, 2);
                Chimney(g, b.I0 + b.W * 0.72, jm - 0.28, H + rh * 0.5);
            }
            else
            {
                double im = b.I0 + b.W / 2;
                g.Poly(C(Ramp.Cream, 2), g.Pt(b.I0, b.J0 + b.D, H), g.Pt(b.I0 + b.W, b.J0 + b.D, H), g.Pt(im, b.J0 + b.D, H + rh));
                g.Poly(shade, g.Pt(b.I0 + b.W + ov, b.J0 - ov, H - 1), g.Pt(b.I0 + b.W + ov, b.J0 + b.D + ov, H - 1), g.Pt(im, b.J0 + b.D + ov, H + rh + 1), g.Pt(im, b.J0 - ov, H + rh + 1));
                for (int k = 0; k < 7; k++)
                {
                    double t = (k + 0.5) / 7.0;
                    g.Line(g.X(im + (b.W / 2 + ov) * t, b.J0 - ov), g.Y(im + (b.W / 2 + ov) * t, b.J0 - ov, H + rh + 1 - (rh + 2) * t), g.X(im + (b.W / 2 + ov) * t, b.J0 + b.D + ov), g.Y(im + (b.W / 2 + ov) * t, b.J0 + b.D + ov, H + rh + 1 - (rh + 2) * t), k % 2 == 0 ? dark : shade, 1);
                }
                g.Line(g.X(im, b.J0 - ov), g.Y(im, b.J0 - ov, H + rh + 1), g.X(im, b.J0 + b.D + ov), g.Y(im, b.J0 + b.D + ov, H + rh + 1), light, 2);
                Chimney(g, im - 0.4, b.J0 + b.D * 0.28, H + rh * 0.5);
            }
        }

        static void Chimney(Iso g, double i, double j, double z)
        {
            g.Box(i, j, z, 0.26, 0.26, 16, Ramp.Brick);
            g.Box(i - 0.03, j - 0.03, z + 16, 0.32, 0.32, 3, Ramp.Stone);
        }

        /// <summary>A flat roof: a parapet round the edge, gravel inside, and some boxes, vents and a tank on it.</summary>
        static void FlatRoof(Iso g, CityBuilding b, double H, Ramp wall, bool tank)
        {
            g.Top(b.I0, b.J0, H, b.W, b.D, C(wall, 3));
            g.Top(b.I0 + 0.09, b.J0 + 0.09, H, b.W - 0.18, b.D - 0.18, C(Ramp.Asphalt, 2));
            for (int k = 0; k < 40; k++)
            {
                double i = b.I0 + 0.2 + (City.Hash(b.Seed, k, 71) % 1000) / 1000.0 * (b.W - 0.4), j = b.J0 + 0.2 + (City.Hash(b.Seed, k, 72) % 1000) / 1000.0 * (b.D - 0.4);
                g.P.P(g.X(i, j), g.Y(i, j, H), C(Ramp.Asphalt, k % 2 == 0 ? 3 : 1));
            }
            // the front and the right parapet seen from the side: a thin wall edge
            g.FaceL(b.I0, b.J0 + b.D, H, b.W, 3, C(wall, 2));
            g.FaceR(b.I0 + b.W, b.J0 + b.D, H, b.D, 3, C(wall, 1));
            g.Box(b.I0 + b.W * 0.15, b.J0 + b.D * 0.2, H, 0.7, 0.6, 9, Ramp.Steel);
            for (int k = 0; k < 3; k++) g.P.R(g.X(b.I0 + b.W * 0.15 + 0.1 + k * 0.2, b.J0 + b.D * 0.2 + 0.6), g.Y(b.I0 + b.W * 0.15 + 0.1 + k * 0.2, b.J0 + b.D * 0.2 + 0.6, H + 2), 3, 5, C(Ramp.Steel, 0));
            g.Box(b.I0 + b.W * 0.55, b.J0 + b.D * 0.5, H, 0.5, 0.5, 6, Ramp.Steel);
            if (tank)
            {
                g.Box(b.I0 + b.W - 1.0, b.J0 + 0.25, H, 0.5, 0.5, 15, Ramp.Wood);
                g.Box(b.I0 + b.W - 1.04, b.J0 + 0.21, H + 15, 0.58, 0.58, 3, Ramp.Wood);
                g.P.R(g.X(b.I0 + b.W - 0.75, b.J0 + 0.25), g.Y(b.I0 + b.W - 0.75, b.J0 + 0.25, H + 20) - 6, 1, 6, C(Ramp.Steel, 1));
            }
        }

        static void Antenna(Iso g, double i, double j, double z, int h)
        {
            int x = g.X(i, j), y = g.Y(i, j, z);
            g.P.R(x, y - h, 1, h, C(Ramp.Steel, 1));
            for (int k = 0; k < 3; k++) g.P.R(x - 3 + k, y - h + 4 + k * 4, 7 - 2 * k, 1, C(Ramp.Steel, 2));
        }
    }
}
