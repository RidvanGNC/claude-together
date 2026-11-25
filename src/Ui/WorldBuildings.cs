// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ClaudeTogether
{
    static partial class WorldArt
    {
        sealed class Sprite
        {
            public Bitmap Bmp;
            public int Ax, Ay;                 // where the reference point lies in the bitmap
            public int Step;                   // the light it was drawn for
            public List<int[]> Glows = new List<int[]>();     // lit signs and windows: x, y, width, height, colour (relative to the bitmap)
        }

        static int C(Ramp r, int tone) { return Pal.C(r, tone); }

        static List<int[]> curGlows;                           // collected while a sprite is being drawn

        static Sprite NewSprite(int left, int top, int right, int bottom, out Iso g, out Graphics gr, out Px px)
        {
            Sprite s = new Sprite();
            s.Bmp = new Bitmap(Math.Max(1, right - left), Math.Max(1, bottom - top), PixelFormat.Format32bppPArgb);
            s.Ax = -left; s.Ay = -top;
            gr = Graphics.FromImage(s.Bmp);
            px = new Px(gr);
            g = new Iso(px, 0, 0);
            curGlows = s.Glows;
            return s;
        }

        static void FinishSprite(Sprite s, Graphics gr, Px p) { p.Dispose(); gr.Dispose(); curGlows = null; s.Step = cacheStep; }

        // ---------- wall textures ----------

        static Func<int, int, int> Bricks(int mortar, int light)
        {
            return delegate(int c, int r)
            {
                if (r % 4 == 3) return mortar;
                if ((c + ((r / 4) % 2) * 5) % 10 == 0) return mortar;
                if ((c * 7 + r * 13) % 11 == 0) return light;
                return -1;
            };
        }

        static Func<int, int, int> Siding(int dark, int light)
        {
            return delegate(int c, int r) { return r % 5 == 4 ? dark : (r % 5 == 0 ? light : -1); };
        }

        static Func<int, int, int> Stucco(int speck, int speck2)
        {
            return delegate(int c, int r) { int h = (c * 31 + r * 17) % 23; return h == 0 ? speck : (h == 7 ? speck2 : -1); };
        }

        static Func<int, int, int> Blocks(int mortar, int light)
        {
            return delegate(int c, int r)
            {
                if (r % 8 == 7) return mortar;
                if ((c + ((r / 8) % 2) * 9) % 18 == 0) return mortar;
                if ((c * 5 + r * 3) % 17 == 0) return light;
                return -1;
            };
        }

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
            if (lit && curGlows != null) curGlows.Add(new[] { xBase + c0, yBase + dyStep * (c0 / 2) - z0 - hh, ww, hh, Pal.WarmLight });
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
            g.ShearText(text, xW + c0 + (cols - tw) / 2, yW + (c0 + (cols - tw) / 2) / 2 - z - h + (h - 6) / 2, rgb);
            if (glows && curGlows != null) curGlows.Add(new[] { xW + c0, yW + c0 / 2 - z - h, cols, h + 2, letter });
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

        /// <summary>A round dish or dome: rows of a half circle, light on the left and dark on the right.</summary>
        static void Dome(Iso g, double i, double j, double z, int radius, Ramp ramp, bool rib)
        {
            int cx = g.X(i, j), cy = g.Y(i, j, z);
            for (int r = 0; r <= radius; r++)
            {
                int hw = (int)Math.Round(Math.Sqrt((double)radius * radius - (double)r * r) * 1.0);
                int y = cy - (int)Math.Round(r * 0.92);
                if (hw <= 0) continue;
                g.P.R(cx - hw, y, hw * 2, 1, C(ramp, 2));
                g.P.R(cx - hw, y, Math.Max(1, hw * 6 / 10), 1, C(ramp, 3));
                g.P.R(cx + hw * 4 / 10, y, hw - hw * 4 / 10, 1, C(ramp, 1));
                if (hw > 2) g.P.P(cx + hw - 1, y, C(ramp, 0));
                if (rib && r % 6 == 3) g.P.R(cx - hw, y, hw * 2, 1, C(ramp, 1));
            }
            g.P.R(cx - radius, cy, radius * 2, 2, C(ramp, 1));
            g.P.R(cx - radius + 2, cy + 1, radius * 2 - 4, 2, C(ramp, 0));
        }

        // ---------- the sprites ----------

        static Sprite MakeBuilding(CityBuilding b)
        {
            double H = b.Floors * b.FloorH;
            int extra = b.Kind == 6 ? 140 : (b.Kind == 4 ? 80 : (b.Kind == 5 ? 70 : (b.Kind == 0 ? 54 : 58)));
            int left = -(int)(b.D * Iso.HW) - 14, right = (int)(b.W * Iso.HW) + 14, top = -(int)(H + extra), bottom = (int)((b.W + b.D) * Iso.HH) + 10;
            Iso g; Graphics gr; Px p;
            Sprite s = NewSprite(left, top, right, bottom, out g, out gr, out p);
            g.Ox = s.Ax - (int)Math.Round((b.I0 - b.J0) * Iso.HW);
            g.Oy = s.Ay - (int)Math.Round((b.I0 + b.J0) * Iso.HH);
            switch (b.Kind)
            {
                case 0: House(g, b, H); break;
                case 1: Flats(g, b, H); break;
                case 2: OfficeBlock(g, b, H); break;
                case 3: ShopRow(g, b, H); break;
                case 5: Bank(g, b, H); break;
                case 6: Mosque(g, b, H); break;
                case 7: Police(g, b, H); break;
                case 8: Doner(g, b, H); break;
                case 9: CoffeeHouse(g, b, H); break;
                default: Ours(g, b, H); break;
            }
            FinishSprite(s, gr, p);
            return s;
        }

        /// <summary>A wall box with its texture, a dark foot where it meets the ground and floor lines.</summary>
        static void Walls(Iso g, CityBuilding b, double H, Ramp r, Func<Ramp, int, Func<int, int, int>> tex)
        {
            int hl = (int)H;
            g.FaceL(b.I0, b.J0 + b.D, 0, b.W, hl, C(r, 2), tex(r, 2));
            g.FaceR(b.I0 + b.W, b.J0 + b.D, 0, b.D, hl, C(r, 1), tex(r, 1));
            g.Top(b.I0, b.J0, H, b.W, b.D, C(r, 3));
            // a dark foot
            int xW = g.X(b.I0, b.J0 + b.D), yW = g.Y(b.I0, b.J0 + b.D, 0), colsL = (int)Math.Round(b.W * Iso.HW);
            for (int c = 0; c < colsL; c++) g.P.RA(xW + c, yW + c / 2 - 3, 1, 3, 0x000000, 50);
            int xS = g.X(b.I0 + b.W, b.J0 + b.D), yS = g.Y(b.I0 + b.W, b.J0 + b.D, 0), colsR = (int)Math.Round(b.D * Iso.HW);
            for (int c = 0; c < colsR; c++) g.P.RA(xS + c, yS - c / 2 - 3, 1, 3, 0x000000, 60);
            // the line between floors
            for (int f = 1; f < b.Floors; f++)
            {
                int z = (int)(f * b.FloorH);
                for (int c = 0; c < colsL; c++) { g.P.P(xW + c, yW + c / 2 - z, C(r, 1)); g.P.P(xW + c, yW + c / 2 - z + 1, C(r, 3)); }
                for (int c = 0; c < colsR; c++) { g.P.P(xS + c, yS - c / 2 - z, C(r, 0)); g.P.P(xS + c, yS - c / 2 - z + 1, C(r, 2)); }
            }
        }

        static Ramp WallRamp(int rgb)
        {
            // the nearest ramp to a colour of the lot table
            Ramp[] ramps = { Ramp.Brick, Ramp.Cream, Ramp.Stone, Ramp.Yellow, Ramp.Terra, Ramp.Wood, Ramp.Blue, Ramp.Green, Ramp.White };
            Ramp best = Ramp.Cream; double bestD = 1e18;
            foreach (Ramp r in ramps)
            {
                int c = Pal.Raw(r, 2);
                double d = Math.Pow(((c >> 16) & 255) - ((rgb >> 16) & 255), 2) + Math.Pow(((c >> 8) & 255) - ((rgb >> 8) & 255), 2) + Math.Pow((c & 255) - (rgb & 255), 2);
                if (d < bestD) { bestD = d; best = r; }
            }
            return best;
        }

        static Func<Ramp, int, Func<int, int, int>> TexFor(Ramp r)
        {
            if (r == Ramp.Brick || r == Ramp.Terra) return delegate(Ramp rr, int tone) { return Bricks(C(rr, tone - 1), C(rr, Math.Min(3, tone + 1))); };
            if (r == Ramp.Stone) return delegate(Ramp rr, int tone) { return Blocks(C(rr, tone - 1), C(rr, Math.Min(3, tone + 1))); };
            if (r == Ramp.Cream || r == Ramp.Yellow || r == Ramp.Wood || r == Ramp.Green || r == Ramp.Blue) return delegate(Ramp rr, int tone) { return Siding(C(rr, tone - 1), C(rr, Math.Min(3, tone + 1))); };
            return delegate(Ramp rr, int tone) { return Stucco(C(rr, tone - 1), C(rr, Math.Min(3, tone + 1))); };
        }

        static void House(Iso g, CityBuilding b, double H)
        {
            Ramp wall = WallRamp(b.Wall);
            Walls(g, b, H, wall, TexFor(wall));
            Ramp roof = b.Roof == 0x4A4658 || b.Roof == 0x56506A ? Ramp.Slate : (b.Roof == 0x3F6B6B ? Ramp.Green : (b.Roof == 0x6B4A3A ? Ramp.Wood : Ramp.Terra));
            bool shutters = b.Seed % 3 == 0;
            for (int f = 0; f < b.Floors; f++)
            {
                for (int k = 0; k < 3; k++)
                {
                    if (f == 0 && k == 1) continue;
                    int c0 = (int)Math.Round(b.W * Iso.HW * (k * 2 + 1) / 6.0) - 5;
                    Window(g, b, true, c0, 10, (int)(f * b.FloorH + 8), 12, b.Seed + k + f * 3, shutters, false);
                }
                for (int k = 0; k < 2; k++) Window(g, b, false, (int)Math.Round(b.D * Iso.HW * (k * 2 + 1) / 4.0) - 5, 10, (int)(f * b.FloorH + 8), 12, b.Seed + 20 + k + f * 3, shutters, false);
            }
            DoorOnL(g, b, 11, 18, b.Seed % 2 == 0 ? Ramp.Wood : Ramp.Red, false);
            // a lamp by the door, flower boxes under the upper windows
            int fx = g.X(b.I0 + 0.15, b.J0 + b.D), fy = g.Y(b.I0 + 0.15, b.J0 + b.D, 0);
            for (int k = 0; k < 8; k++) g.P.R(fx - 1 + k, fy + k / 2 - (int)b.FloorH - 3, 1, 3, C(Ramp.Wood, 2));
            for (int k = 0; k < 7; k++) g.P.P(fx + k, fy + k / 2 - (int)b.FloorH - 4, k % 2 == 0 ? C(Ramp.Red, 3) : C(Ramp.Yellow, 3));
            GableRoof(g, b, H, roof, (int)(b.D * 9) + 2, b.RidgeAlongI);
        }

        static void Flats(Iso g, CityBuilding b, double H)
        {
            Ramp wall = WallRamp(b.Wall);
            Walls(g, b, H, wall, TexFor(wall));
            for (int f = 0; f < b.Floors; f++)
            {
                WindowsRow(g, b, true, f, 4, 10, 11, 6, false);
                WindowsRow(g, b, false, f, 4, 10, 11, 6, false);
                if (f > 0 && f % 2 == 1)                                                      // balconies under some windows
                {
                    int xW = g.X(b.I0, b.J0 + b.D), yW = g.Y(b.I0, b.J0 + b.D, 0);
                    for (int k = 0; k < 4; k++)
                    {
                        int c0 = (int)Math.Round(b.W * Iso.HW * (k + 0.5) / 4) - 8;
                        for (int c = 0; c < 16; c++) { g.P.R(xW + c0 + c, yW + (c0 + c) / 2 - (int)(f * b.FloorH + 4), 1, 2, C(Ramp.Concrete, 3)); g.P.R(xW + c0 + c, yW + (c0 + c) / 2 - (int)(f * b.FloorH + 3) + 2, 1, 1, C(Ramp.Steel, 1)); }
                    }
                }
            }
            DoorOnL(g, b, 14, 18, Ramp.Steel, true);
            Awning(g, b, (int)Math.Round((b.DoorI - b.I0) * Iso.HW) - 11, 22, 21, 4, Ramp.Blue, Ramp.White);
            FlatRoof(g, b, H, wall, true);
            Antenna(g, b.I0 + 0.5, b.J0 + 2.2, H, 26);
        }

        static void OfficeBlock(Iso g, CityBuilding b, double H)
        {
            Ramp wall = b.Wall == 0xC9C2B0 ? Ramp.Cream : (b.Wall == 0xA9B4A0 ? Ramp.Green : Ramp.Stone);
            Walls(g, b, H, wall, delegate(Ramp r, int tone) { return Stucco(C(r, tone - 1), C(r, Math.Min(3, tone + 1))); });
            for (int f = 0; f < b.Floors; f++)
            {
                int colsL = (int)Math.Round(b.W * Iso.HW), colsR = (int)Math.Round(b.D * Iso.HW);
                for (int c = 5; c < colsL - 9; c += 16) Window(g, b, true, c, 13, (int)(f * b.FloorH + 5), 11, b.Seed + c + f * 9, false, false);
                for (int c = 5; c < colsR - 9; c += 16) Window(g, b, false, c, 13, (int)(f * b.FloorH + 5), 11, b.Seed + c + f * 9 + 60, false, false);
            }
            DoorOnL(g, b, 16, 17, Ramp.Steel, true);
            Awning(g, b, (int)Math.Round((b.DoorI - b.I0) * Iso.HW) - 13, 26, 20, 3, Ramp.Steel, Ramp.White);
            FlatRoof(g, b, H, wall, false);
            Antenna(g, b.I0 + b.W - 0.6, b.J0 + 1.4, H, 30);
        }

        static void ShopRow(Iso g, CityBuilding b, double H)
        {
            Ramp wall = WallRamp(b.Wall);
            Walls(g, b, H, wall, TexFor(wall));
            Window(g, b, true, 6, 38, 4, 15, b.Seed + 1, false, false);
            Window(g, b, true, 54, 16, 4, 15, b.Seed + 2, false, false);
            Awning(g, b, 3, 46, 22, 5, Ramp.Green, Ramp.White);
            DoorOnL(g, b, 13, 17, Ramp.Steel, true);
            for (int f = 1; f < b.Floors; f++) WindowsRow(g, b, true, f, 4, 10, 11, 7, false);
            WindowsRow(g, b, false, 0, 2, 10, 11, 8, false);
            SignBoard(g, b, Loc.T("MARKET"), 10, 42, (int)b.FloorH * b.Floors - 12, 9, Ramp.Dark, Pal.NeonGreen, true);
            FlatRoof(g, b, H, wall, false);
        }

        static void Ours(Iso g, CityBuilding b, double H)
        {
            Walls(g, b, H, Ramp.Cream, delegate(Ramp r, int tone) { return Siding(C(r, tone - 1), C(r, Math.Min(3, tone + 1))); });
            g.FaceL(b.I0 - 0.05, b.J0 + b.D + 0.05, 0, b.W + 0.1, 4, C(Ramp.Stone, 2));                       // the plinth (its walls only: its top would cover the wall)
            g.FaceR(b.I0 + b.W + 0.05, b.J0 + b.D + 0.05, 0, b.D + 0.1, 4, C(Ramp.Stone, 1));
            for (int f = 0; f < b.Floors; f++)
                for (int k = 0; k < 5; k++)
                {
                    if (f == 0 && (k == 1 || k == 2)) continue;                                           // the door
                    int c0 = (int)Math.Round(b.W * Iso.HW * (k + 0.5) / 5) - 7;
                    Window(g, b, true, c0, 14, (int)(f * b.FloorH + 9), 14, b.Seed + k + f * 5, false, false);
                    // a window box under each window of the ground floor
                    if (f == 0) { int xW = g.X(b.I0, b.J0 + b.D), yW = g.Y(b.I0, b.J0 + b.D, 0); for (int c = 0; c < 14; c++) { g.P.R(xW + c0 + c, yW + (c0 + c) / 2 - 7, 1, 3, C(Ramp.Wood, 2)); if (c % 2 == 0) g.P.P(xW + c0 + c, yW + (c0 + c) / 2 - 8, C(Ramp.Red, 3)); else g.P.P(xW + c0 + c, yW + (c0 + c) / 2 - 8, C(Ramp.Leaf, 3)); } }
                }
            for (int f = 0; f < b.Floors; f++)
                for (int k = 0; k < 3; k++) Window(g, b, false, (int)Math.Round(b.D * Iso.HW * (k + 0.5) / 3) - 6, 12, (int)(f * b.FloorH + 9), 14, b.Seed + 30 + k + f * 5, false, false);
            DoorOnL(g, b, 20, 20, Ramp.Steel, true);
            Awning(g, b, (int)Math.Round((b.DoorI - b.I0) * Iso.HW) - 16, 32, 25, 5, Ramp.Red, Ramp.White);
            // a brass plaque beside the door
            {
                int px = g.X(b.DoorI + 0.7, b.J0 + b.D), py = g.Y(b.DoorI + 0.7, b.J0 + b.D, 0);
                g.P.R(px, py - 17, 5, 4, C(Ramp.Yellow, 2)); g.P.R(px, py - 17, 5, 1, C(Ramp.Yellow, 3));
            }
            // the roof: a parapet round a flat roof with a sign board standing on its front edge, a tank, a dish and an aerial
            FlatRoof(g, b, H, Ramp.Brick, true);
            {
                double si = b.I0 + 0.3, sj = b.J0 + b.D - 0.18, sw = b.W - 0.6;
                g.Box(si, sj, H + 3, sw, 0.1, 22, Ramp.Blue);
                g.Box(si - 0.05, sj, H + 3, 0.05, 0.1, 22, Ramp.Steel);
                g.Box(si + sw, sj, H + 3, 0.05, 0.1, 22, Ramp.Steel);
                int cols = (int)Math.Round(sw * Iso.HW);
                int tx = g.X(si, sj + 0.1), ty = g.Y(si, sj + 0.1, H + 3 + 20);
                string l1 = "MY LITTLE", l2 = "AGENT UNIVERSE";
                int o1 = (cols - PixelFont.Width(l1)) / 2, o2 = (cols - PixelFont.Width(l2)) / 2;
                g.ShearText(l1, tx + o1, ty + o1 / 2, Pal.NeonYellow);
                g.ShearText(l2, tx + o2, ty + 9 + o2 / 2, Pal.NeonYellow);
                if (curGlows != null) curGlows.Add(new[] { tx, ty, cols, 24, Pal.NeonYellow });
            }
            int dx = g.X(b.I0 + 1.6, b.J0 + 0.8), dy = g.Y(b.I0 + 1.6, b.J0 + 0.8, H);
            g.P.E(dx - 8, dy - 18, 17, 14, C(Ramp.Steel, 3)); g.P.E(dx - 6, dy - 17, 13, 10, C(Ramp.White, 3)); g.P.R(dx, dy - 5, 2, 5, C(Ramp.Steel, 1));
            Antenna(g, b.I0 + 3.2, b.J0 + 0.8, H, 34);
        }

        static void Bank(Iso g, CityBuilding b, double H)
        {
            double portico = 0.45;
            CityBuilding main = new CityBuilding();
            main.I0 = b.I0; main.J0 = b.J0; main.W = b.W; main.D = b.D - portico; main.Floors = b.Floors; main.FloorH = b.FloorH; main.Seed = b.Seed; main.DoorI = b.DoorI;
            Walls(g, main, H, Ramp.Stone, delegate(Ramp r, int tone) { return Blocks(C(r, tone - 1), C(r, Math.Min(3, tone + 1))); });
            for (int f = 0; f < b.Floors; f++)
            {
                for (int k = 0; k < 2; k++) Window(g, main, true, (int)Math.Round(main.W * Iso.HW * (k == 0 ? 0.08 : 0.82)), 14, (int)(f * b.FloorH + 10), 18, b.Seed + k + f * 5, false, true);
                for (int k = 0; k < 3; k++) Window(g, main, false, (int)Math.Round(main.D * Iso.HW * (k + 0.5) / 3) - 6, 12, (int)(f * b.FloorH + 10), 18, b.Seed + 30 + k + f * 5, false, true);
            }
            // the porch: steps, six columns, a beam, a pediment with a sign on it
            double pj = b.J0 + b.D - portico, pi0 = b.I0 + 0.5, pw = b.W - 1.0;
            g.Box(pi0 - 0.1, pj - 0.02, 0, pw + 0.2, portico + 0.14, 3, Ramp.Concrete);
            g.Box(pi0 - 0.05, pj + 0.0, 3, pw + 0.1, portico + 0.06, 3, Ramp.Concrete);
            DoorOnL(g, main, 20, 24, Ramp.Wood, false);
            for (int k = 0; k < 6; k++)
            {
                double ci = pi0 + 0.07 + k * ((pw - 0.3) / 5.0);
                g.Box(ci, pj + portico - 0.18, 6, 0.17, 0.17, 38, Ramp.White);
                g.Box(ci - 0.02, pj + portico - 0.2, 6, 0.21, 0.21, 2, Ramp.White);
                g.Box(ci - 0.02, pj + portico - 0.2, 42, 0.21, 0.21, 2, Ramp.White);
            }
            g.Box(pi0 - 0.05, pj, 44, pw + 0.1, portico + 0.06, 7, Ramp.Cream);
            double zb = 51, apex = 69;
            g.Poly(C(Ramp.Cream, 2), g.Pt(pi0 - 0.08, pj + portico + 0.05, zb), g.Pt(pi0 + pw + 0.08, pj + portico + 0.05, zb), g.Pt(pi0 + pw / 2, pj + portico + 0.05, apex));
            g.Poly(C(Ramp.Cream, 3), g.Pt(pi0 + 0.15, pj + portico + 0.05, zb + 2), g.Pt(pi0 + pw - 0.15, pj + portico + 0.05, zb + 2), g.Pt(pi0 + pw / 2, pj + portico + 0.05, apex - 4));
            int cx = g.X(pi0 + pw / 2, pj + portico + 0.05), cy = g.Y(pi0 + pw / 2, pj + portico + 0.05, zb + 4);
            g.P.E(cx - 5, cy - 2, 10, 10, C(Ramp.Yellow, 2)); g.P.E(cx - 3, cy, 6, 6, C(Ramp.Yellow, 3));
            g.ShearText(Loc.T("BANK"), g.X(pi0 + 0.55, pj + portico + 0.06) + 2, g.Y(pi0 + 0.55, pj + portico + 0.06, 49) - 2, Pal.Shift(Pal.Raw(Ramp.Yellow, 1)));
            g.Top(main.I0, main.J0, H, main.W, main.D, C(Ramp.Slate, 2));
            g.Top(main.I0 + 0.1, main.J0 + 0.1, H, main.W - 0.2, main.D - 0.2, C(Ramp.Asphalt, 2));
            g.Box(b.I0 + 2.5, b.J0 + 0.6, H, 0.8, 0.7, 8, Ramp.Steel);
        }

        static void Mosque(Iso g, CityBuilding b, double H)
        {
            CityBuilding hall = new CityBuilding();
            hall.I0 = b.I0; hall.J0 = b.J0; hall.W = 3.0; hall.D = b.D; hall.Floors = 1; hall.FloorH = H; hall.Seed = b.Seed; hall.DoorI = b.I0 + 1.5;
            Walls(g, hall, H, Ramp.Cream, delegate(Ramp r, int tone) { return Stucco(C(r, tone - 1), C(r, Math.Min(3, tone + 1))); });
            for (int k = 0; k < 3; k++) Window(g, hall, true, (int)Math.Round(hall.W * Iso.HW * (k + 0.5) / 3) - 5 + (k == 1 ? 0 : 0), 10, 8, 14, b.Seed + k, false, true);
            for (int k = 0; k < 2; k++) Window(g, hall, false, (int)Math.Round(hall.D * Iso.HW * (k + 0.5) / 2) - 5, 10, 8, 14, b.Seed + 9 + k, false, true);
            // the entrance: a deep arch
            {
                int cols0 = (int)Math.Round(1.5 * Iso.HW) - 8;
                int xW = g.X(hall.I0, hall.J0 + hall.D), yW = g.Y(hall.I0, hall.J0 + hall.D, 0);
                for (int c = 0; c < 16; c++)
                {
                    int x = xW + cols0 + c, yb = yW + (cols0 + c) / 2;
                    int hh = 20 - (c < 3 ? 3 - c : 0) * 2 - (c > 12 ? c - 12 : 0) * 2;
                    g.P.R(x, yb - hh, 1, hh, C(Ramp.Dark, 2));
                    g.P.R(x, yb - hh - 1, 1, 1, C(Ramp.Stone, 3));
                    if (c > 2 && c < 13) g.P.R(x, yb - hh + 2, 1, hh - 3, c % 4 < 2 ? C(Ramp.Wood, 1) : C(Ramp.Wood, 2));
                }
            }
            g.Box(hall.I0 + 0.5, hall.J0 + hall.D, 0, 2.0, 0.2, 3, Ramp.Concrete);
            // the roof: a low roof with small domes at the corners and the big dome on a drum
            g.Top(hall.I0, hall.J0, H, hall.W, hall.D, C(Ramp.Stone, 2));
            g.FaceL(hall.I0, hall.J0 + hall.D, H, hall.W, 3, C(Ramp.Cream, 3));
            g.FaceR(hall.I0 + hall.W, hall.J0 + hall.D, H, hall.D, 3, C(Ramp.Cream, 2));
            g.Box(hall.I0 + 0.5, hall.J0 + 0.5, H, 2.0, 2.0, 12, Ramp.Cream);
            for (int k = 0; k < 3; k++) Window(g, new CityBuilding { I0 = hall.I0 + 0.5, J0 = hall.J0 + 0.5, W = 2.0, D = 2.0, Seed = b.Seed + 5 }, true, 6 + k * 14, 8, (int)(H + 3), 7, b.Seed + 40 + k, false, true);
            double zd = H + 12;
            Dome(g, hall.I0 + 1.5, hall.J0 + 1.5, zd, 28, Ramp.Green, true);
            int fx = g.X(hall.I0 + 1.5, hall.J0 + 1.5), fy = g.Y(hall.I0 + 1.5, hall.J0 + 1.5, zd) - 28;
            g.P.R(fx, fy - 9, 1, 9, C(Ramp.Yellow, 2));
            g.P.E(fx - 3, fy - 15, 7, 7, C(Ramp.Yellow, 3)); g.P.E(fx - 1, fy - 15, 6, 6, C(Ramp.Green, 1)); g.P.R(fx + 2, fy - 13, 2, 2, C(Ramp.Yellow, 3));
            foreach (double[] pt in new[] { new[] { 0.3, 0.3 }, new[] { 2.7, 0.3 }, new[] { 0.3, 2.7 }, new[] { 2.7, 2.7 } })
                Dome(g, hall.I0 + pt[0], hall.J0 + pt[1], H + 3, 7, Ramp.Green, false);
            // the minaret: slender, with a balcony and a pointed cap and a crescent
            double mi = b.I0 + 3.4, mj = b.J0 + 2.3;
            g.Box(mi, mj, 0, 0.5, 0.5, 66, Ramp.Cream);
            g.Box(mi - 0.06, mj - 0.06, 66, 0.62, 0.62, 5, Ramp.Stone);
            g.Box(mi + 0.07, mj + 0.07, 71, 0.36, 0.36, 24, Ramp.Cream);
            g.Box(mi + 0.03, mj + 0.03, 95, 0.44, 0.44, 3, Ramp.Stone);
            int mx = g.X(mi + 0.25, mj + 0.25), my = g.Y(mi + 0.25, mj + 0.25, 98);
            for (int r = 0; r < 24; r++) { int hw = (23 - r) / 3; g.P.R(mx - hw, my - r, hw * 2 + 1, 1, C(Ramp.Green, r < 10 ? 2 : 1)); g.P.P(mx - hw, my - r, C(Ramp.Green, 3)); }
            g.P.R(mx, my - 31, 1, 8, C(Ramp.Yellow, 2));
            g.P.E(mx - 2, my - 34, 5, 5, C(Ramp.Yellow, 3));
            for (int k = 0; k < 3; k++) { int wy = g.Y(mi, mj + 0.5, 22 + k * 20); g.P.R(g.X(mi, mj + 0.5) + 7, wy - 2 + 3, 2, 6, C(Ramp.Dark, 2)); }
        }

        static void Police(Iso g, CityBuilding b, double H)
        {
            Walls(g, b, H, Ramp.White, delegate(Ramp r, int tone) { return Stucco(C(r, tone - 1), C(r, Math.Min(3, tone + 1))); });
            int xW = g.X(b.I0, b.J0 + b.D), yW = g.Y(b.I0, b.J0 + b.D, 0), cols = (int)Math.Round(b.W * Iso.HW);
            for (int c = 0; c < cols; c++) { g.P.R(xW + c, yW + c / 2 - (int)b.FloorH - 6, 1, 8, C(Ramp.Blue, 2)); g.P.P(xW + c, yW + c / 2 - (int)b.FloorH - 6, C(Ramp.Blue, 3)); }
            int xS = g.X(b.I0 + b.W, b.J0 + b.D), yS = g.Y(b.I0 + b.W, b.J0 + b.D, 0), colsR = (int)Math.Round(b.D * Iso.HW);
            for (int c = 0; c < colsR; c++) g.P.R(xS + c, yS - c / 2 - (int)b.FloorH - 6, 1, 8, C(Ramp.Blue, 1));
            for (int f = 0; f < b.Floors; f++)
            {
                for (int k = 0; k < 4; k++)
                {
                    if (f == 0 && (k == 1 || k == 2)) continue;
                    Window(g, b, true, (int)Math.Round(b.W * Iso.HW * (k + 0.5) / 4) - 6, 12, (int)(f * b.FloorH + (f == 0 ? 8 : 9)), 11, b.Seed + k + f * 5, false, false);
                }
                for (int k = 0; k < 3; k++) Window(g, b, false, (int)Math.Round(b.D * Iso.HW * (k + 0.5) / 3) - 6, 12, (int)(f * b.FloorH + 9), 11, b.Seed + 30 + k + f * 5, false, false);
            }
            DoorOnL(g, b, 18, 19, Ramp.Blue, true);
            Awning(g, b, (int)Math.Round((b.DoorI - b.I0) * Iso.HW) - 14, 28, 22, 4, Ramp.Blue, Ramp.White);
            // the blue lamp over the door, and the sign
            int lx = g.X(b.DoorI, b.J0 + b.D), ly = g.Y(b.DoorI, b.J0 + b.D, 30);
            bool night = Pal.Night;
            g.P.E(lx - 3, ly - 3, 7, 7, night ? Pal.NeonBlue : C(Ramp.Blue, 2));
            if (curGlows != null) curGlows.Add(new[] { lx - 4, ly - 4, 9, 9, Pal.NeonBlue });
            SignBoard(g, b, Loc.T("POLICE"), (int)Math.Round((b.DoorI - b.I0) * Iso.HW) - 22, 44, (int)b.FloorH + 8, 8, Ramp.Blue, 0xFFFFFF, true);
            FlatRoof(g, b, H, Ramp.White, false);
            Antenna(g, b.I0 + b.W - 0.7, b.J0 + 1.2, H, 34);
        }

        static void Doner(Iso g, CityBuilding b, double H)
        {
            Walls(g, b, H, Ramp.Brick, TexFor(Ramp.Brick));
            Window(g, b, true, 5, 36, 6, 18, b.Seed + 1, false, false);
            // the rotating meat in the window: a brown cone on a spit, with a lit edge
            {
                int xW = g.X(b.I0, b.J0 + b.D), yW = g.Y(b.I0, b.J0 + b.D, 0);
                int sx = xW + 20, sy = yW + 10 - 8;
                for (int r = 0; r < 14; r++) { int hw = 2 + r / 3; g.P.R(sx - hw, sy - r, hw * 2, 1, r % 4 == 0 ? C(Ramp.Orange, 1) : C(Ramp.Wood, r % 2 == 0 ? 2 : 3)); }
                g.P.R(sx, sy - 18, 1, 18, C(Ramp.Steel, 2));
            }
            DoorOnL(g, b, 13, 18, Ramp.Steel, true);
            Awning(g, b, 2, 66, 25, 6, Ramp.Red, Ramp.White);
            string name = Loc.T("DONER");
            SignBoard(g, b, name, 8, 56, (int)b.FloorH + 3, 10, Ramp.Dark, Pal.NeonRed, true);
            Window(g, b, false, 12, 12, 8, 14, b.Seed + 3, false, false);
            Window(g, b, false, 30, 12, 8, 14, b.Seed + 4, false, false);
            FlatRoof(g, b, H, Ramp.Brick, false);
            // an extractor on the roof and a lit "open" star
            g.Box(b.I0 + 2.2, b.J0 + 0.6, H, 0.4, 0.4, 14, Ramp.Steel);
        }

        static void CoffeeHouse(Iso g, CityBuilding b, double H)
        {
            Walls(g, b, H, Ramp.Wood, delegate(Ramp r, int tone) { return Siding(C(r, tone - 1), C(r, Math.Min(3, tone + 1))); });
            Window(g, b, true, 6, 16, 6, 18, b.Seed + 1, false, true);
            Window(g, b, true, 58, 16, 6, 18, b.Seed + 2, false, true);
            DoorOnL(g, b, 14, 19, Ramp.Wood, true);
            Awning(g, b, 2, (int)Math.Round(b.W * Iso.HW) - 6, 25, 6, Ramp.Green, Ramp.Cream);
            SignBoard(g, b, Loc.T("COFFEE"), 14, 54, (int)b.FloorH + 3, 10, Ramp.Dark, Pal.NeonYellow, true);
            // a cup with steam on the sign
            int cx = g.X(b.I0 + 0.45, b.J0 + b.D), cy = g.Y(b.I0 + 0.45, b.J0 + b.D, (int)b.FloorH + 7);
            g.P.R(cx, cy, 5, 4, Pal.Night ? Pal.NeonWhite : C(Ramp.White, 2)); g.P.R(cx + 5, cy + 1, 2, 2, Pal.Night ? Pal.NeonWhite : C(Ramp.White, 2));
            g.P.P(cx + 1, cy - 2, C(Ramp.White, 3)); g.P.P(cx + 3, cy - 3, C(Ramp.White, 3));
            Window(g, b, false, 12, 12, 8, 14, b.Seed + 3, false, true);
            Window(g, b, false, 30, 12, 8, 14, b.Seed + 4, false, true);
            FlatRoof(g, b, H, Ramp.Wood, false);
        }
    }
}
