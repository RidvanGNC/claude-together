// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;

namespace ClaudeTogether
{
    /// <summary>
    /// The world outside, drawn in code as a small isometric city: roads with crossings and traffic lights, pavements, lots with houses, flats, offices,
    /// shops, a bank, a mosque, a police station, a doner place, a coffee house, parks, trees, lamps and signs, cars that stop at the lights and people
    /// who cross at the zebra crossings, our own office, the dumpster, the garbage truck and the cleaner with her bag. Things one can use have a speech
    /// bubble over them. The map can be dragged.
    /// </summary>
    static partial class WorldArt
    {
        public const int CamX = 188, CamY = -193;         // where i = 0, j = 0 lands on the picture when the map has not been dragged
        public const int GroundOx = -300, GroundOy = -220, GroundW = 1090, GroundH = 700;
        public static int PanX, PanY;                     // how far the map has been dragged (pixels)
        public const int PanLimitX = 290, PanLimitY = 210;

        static int SX(double i, double j) { return CamX - PanX + (int)Math.Round((i - j) * Iso.HW); }
        static int SY(double i, double j, double z) { return CamY - PanY + (int)Math.Round((i + j) * Iso.HH - z); }

        /// <summary>Drags the map by an amount of pixels (the map follows the mouse); it stops at the edges of what has been drawn.</summary>
        public static void Drag(int dx, int dy)
        {
            PanX = Math.Max(-PanLimitX, Math.Min(PanLimitX, PanX - dx));
            PanY = Math.Max(-PanLimitY, Math.Min(PanLimitY, PanY - dy));
        }

        public static void ResetPan() { PanX = 0; PanY = 0; }

        static Bitmap ground;
        static int cacheStep = int.MinValue, groundStep = int.MinValue;
        static int spriteBudget;
        static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();

        /// <summary>What can be pointed at, in picture pixels: set when the city is drawn.</summary>
        public static Rectangle OfficeRect, BinRect;

        /// <summary>The thing under a point of the picture ("office", "bin") or null.</summary>
        public static string HotAt(Point at)
        {
            if (BinRect.Contains(at)) return "bin";
            if (OfficeRect.Contains(at)) return "office";
            return null;
        }

        sealed class Item
        {
            public double Key;
            public Action<Px> Draw;
            public Item(double key, Action<Px> draw) { Key = key; Draw = draw; }
        }

        static Sprite GetSprite(string key, Func<Sprite> make)
        {
            Sprite s;
            if (sprites.TryGetValue(key, out s))
            {
                if (s.Step == cacheStep || spriteBudget <= 0) return s;       // drawn for an older light: the new one is made a few at a time
                s.Bmp.Dispose();
            }
            spriteBudget--;
            s = make();
            sprites[key] = s;
            return s;
        }

        // ---------- the picture ----------

        public static void Draw(Px p, AnimFrame f)
        {
            int ox = FloorArt.Ox, oy = FloorArt.Oy;
            int step = (int)(f.Hour * 4.0);
            Pal.Level = f.Level; Pal.Warmth = f.Warmth;
            if (step != cacheStep) cacheStep = step;
            spriteBudget = 6;
            if (ground == null || groundStep != cacheStep) { if (ground != null) ground.Dispose(); ground = MakeGround(); groundStep = cacheStep; }
            Rectangle clip = FloorArt.Building();
            p.G.SetClip(clip);
            p.G.TranslateTransform(ox, oy);
            p.G.DrawImageUnscaled(ground, GroundOx - PanX, GroundOy - PanY);
            Iso g = new Iso(p, CamX - PanX, CamY - PanY);

            List<Item> items = new List<Item>();
            AddLots(items, g, f);
            AddFlow(items, g, f);
            AddLights(items, g, f);
            AddDumpster(items, g, f);
            AddTruck(items, g, f);
            AddCleaner(items, g, f);
            foreach (Item it in items.OrderBy(q => q.Key)) it.Draw(p);

            Bubbles(p, f);
            p.G.ResetTransform();
            Weather(p, f);
            p.G.ResetClip();
        }

        // ---------- the ground ----------

        static void Tile(Px p, int cx, int cy, int rgb, int edge, int speckle, int seed)
        {
            for (int r = 0; r < Iso.HH * 2; r++)
            {
                int hw = r < Iso.HH ? 2 * r + 2 : 2 * (Iso.HH * 2 - 1 - r) + 2;
                p.R(cx - hw, cy + r, hw * 2, 1, rgb);
                if (edge >= 0) { p.P(cx - hw, cy + r, edge); p.P(cx + hw - 1, cy + r, edge); }
            }
            if (edge >= 0) { p.R(cx - 2, cy, 4, 1, edge); p.R(cx - 2, cy + Iso.HH * 2 - 1, 4, 1, edge); }
            if (speckle >= 0)
                for (int k = 0; k < 5; k++)
                {
                    int dx = City.Hash(seed, k, 5) % 30 - 15, dy = 7 + City.Hash(seed, k, 6) % 10;
                    p.P(cx + dx, cy + dy, speckle);
                }
        }

        static Bitmap MakeGround()
        {
            Bitmap bmp = new Bitmap(GroundW, GroundH, PixelFormat.Format32bppPArgb);
            using (Graphics gr = Graphics.FromImage(bmp))
            using (Px p = new Px(gr))
            {
                Iso g = new Iso(p, CamX - GroundOx, CamY - GroundOy);
                for (int i = -12; i < 60; i++)
                    for (int j = -16; j < 50; j++)
                    {
                        int cx = g.X(i, j), cy = g.Y(i, j, 0);
                        if (cx < -30 || cx > GroundW + 30 || cy < -30 || cy > GroundH + 30) continue;
                        Ground k = City.GroundAt(i, j);
                        int seed = City.Hash(i, j, 9);
                        switch (k)
                        {
                            case Ground.Road:
                                Tile(p, cx, cy, C(Ramp.Asphalt, 2), -1, C(Ramp.Asphalt, seed % 3 == 0 ? 3 : 1), seed);
                                if (seed % 17 == 0) p.R(cx - 5, cy + 10, 10, 1, C(Ramp.Asphalt, 1));            // a crack
                                break;
                            case Ground.Sidewalk:
                                Tile(p, cx, cy, C(Ramp.Concrete, 2), C(Ramp.Concrete, 1), C(Ramp.Concrete, 3), seed);
                                break;
                            case Ground.Path: Tile(p, cx, cy, C(Ramp.Cream, 2), C(Ramp.Cream, 1), C(Ramp.Cream, 3), seed); break;
                            case Ground.Plaza: Tile(p, cx, cy, ((i + j) & 1) == 0 ? C(Ramp.Concrete, 2) : C(Ramp.Stone, 3), C(Ramp.Stone, 2), -1, seed); break;
                            case Ground.Water:
                                Tile(p, cx, cy, C(Ramp.Water, 2), -1, C(Ramp.Water, 3), seed);
                                p.R(cx - 8, cy + 9, 7, 1, C(Ramp.Water, 3)); p.R(cx + 3, cy + 14, 8, 1, C(Ramp.Water, 3));
                                break;
                            case Ground.Flowers:
                                Tile(p, cx, cy, C(Ramp.Grass, seed % 3), -1, -1, seed);
                                for (int q = 0; q < 9; q++)
                                    p.R(cx - 14 + City.Hash(seed, q, 7) % 28, cy + 6 + City.Hash(seed, q, 8) % 12, 2, 2, Pal.Shift(new[] { Pal.Raw(Ramp.Red, 3), Pal.Raw(Ramp.Yellow, 3), 0xB58CF2, 0xF4F0E0, Pal.Raw(Ramp.Orange, 3) }[City.Hash(seed, q, 9) % 5]));
                                break;
                            default:
                                Tile(p, cx, cy, C(Ramp.Grass, 1 + seed % 2), -1, C(Ramp.Grass, 3), seed);
                                if (seed % 4 == 0) { p.R(cx - 4, cy + 11, 1, 3, C(Ramp.Grass, 0)); p.R(cx - 2, cy + 12, 1, 2, C(Ramp.Grass, 0)); }
                                break;
                        }
                    }
                // lane lines, zebra crossings and stop lines
                for (int road = City.Block(-14) - 1; road <= City.Block(58) + 1; road++)
                {
                    double c = road * City.P + 1.0;
                    for (double s = -14; s < 58; s += 1.0)
                    {
                        if (City.Loc((int)Math.Floor(s)) < 2) continue;
                        double s2 = s + 0.5;
                        g.Line(g.X(s, c), g.Y(s, c, 0), g.X(s2, c), g.Y(s2, c, 0), C(Ramp.Yellow, 2), 1);
                        g.Line(g.X(c, s), g.Y(c, s, 0), g.X(c, s2), g.Y(c, s2, 0), C(Ramp.Yellow, 2), 1);
                    }
                }
                for (int i = -12; i < 60; i++)
                    for (int j = -16; j < 50; j++)
                    {
                        int li = City.Loc(i), lj = City.Loc(j);
                        if (li < 2 && (lj == 2 || lj == 8))
                            for (int k = 0; k < 5; k++) { double off = 0.1 + k * 0.2; g.Line(g.X(i, j + off), g.Y(i, j + off, 0), g.X(i + 1, j + off), g.Y(i + 1, j + off, 0), C(Ramp.White, 3), 1); }
                        if (lj < 2 && (li == 2 || li == 8))
                            for (int k = 0; k < 5; k++) { double off = 0.1 + k * 0.2; g.Line(g.X(i + off, j), g.Y(i + off, j, 0), g.X(i + off, j + 1), g.Y(i + off, j + 1, 0), C(Ramp.White, 3), 1); }
                        if (li < 2 && (lj == 8 || lj == 2))
                        {
                            double sj = lj == 8 ? j - 0.12 : j + 1.12;
                            g.Line(g.X(i, sj), g.Y(i, sj, 0), g.X(i + 1, sj), g.Y(i + 1, sj, 0), C(Ramp.White, 2), 1);
                        }
                        if (lj < 2 && (li == 8 || li == 2))
                        {
                            double si = li == 8 ? i - 0.12 : i + 1.12;
                            g.Line(g.X(si, j), g.Y(si, j, 0), g.X(si, j + 1), g.Y(si, j + 1, 0), C(Ramp.White, 2), 1);
                        }
                    }
            }
            return bmp;
        }

        // ---------- the lots: buildings, trees and things on the ground ----------

        static bool OnScreen(int x, int y, int w, int h)
        {
            return x + w > -6 && x < 490 && y + h > -6 && y < 268;
        }

        static void AddLots(List<Item> items, Iso g, AnimFrame f)
        {
            bool night = Pal.Night;
            for (int bi = -3; bi <= 6; bi++)
                for (int bj = -3; bj <= 5; bj++)
                {
                    CityLot lot = City.Lot(bi, bj);
                    int n = 0;
                    foreach (CityBuilding b in lot.Buildings)
                    {
                        CityBuilding bb = b;
                        int idx = n++;
                        double H = b.Floors * b.FloorH;
                        int bx = g.X(b.I0, b.J0 + b.D) - 16, bw = g.X(b.I0 + b.W, b.J0) - bx + 16, by = g.Y(b.I0, b.J0, H + 150), bh = g.Y(b.I0 + b.W, b.J0 + b.D, 0) - by + 12;
                        if (!OnScreen(bx, by, bw, bh)) continue;
                        Sprite s = GetSprite("b" + bi + "_" + bj + "_" + idx, delegate { return MakeBuilding(bb); });
                        int sx = g.X(b.I0, b.J0) - s.Ax, sy = g.Y(b.I0, b.J0, 0) - s.Ay;
                        if (b.Name == "office") OfficeRect = new Rectangle(FloorArt.Ox + sx + 8, FloorArt.Oy + sy + 60, s.Bmp.Width - 16, s.Bmp.Height - 64);
                        double key = b.I0 + b.W + b.J0 + b.D - 0.6;
                        items.Add(new Item(key, delegate(Px p) { p.G.DrawImageUnscaled(s.Bmp, sx, sy); }));
                        if (night)
                        {
                            Sprite ss = s;
                            items.Add(new Item(900, delegate(Px p) { foreach (int[] gl in ss.Glows) Halo(p, sx + gl[0], sy + gl[1], gl[2], gl[3], gl[4]); }));
                        }
                    }
                    foreach (CityTree tr in lot.Trees)
                    {
                        int sx0 = g.X(tr.I, tr.J), sy0 = g.Y(tr.I, tr.J, 0);
                        if (!OnScreen(sx0 - 46, sy0 - 112, 92, 126)) continue;
                        CityTree tt = tr;
                        Sprite s = GetSprite("t" + tr.Kind + "_" + tr.Seed % 3, delegate { return MakeTree(tt.Kind, tt.Seed % 3); });
                        int sx = sx0 - s.Ax, sy = sy0 - s.Ay;
                        items.Add(new Item(tr.I + tr.J, delegate(Px p) { p.G.DrawImageUnscaled(s.Bmp, sx, sy); }));
                    }
                    foreach (CityProp pr in lot.Props)
                    {
                        int sx0 = g.X(pr.I, pr.J), sy0 = g.Y(pr.I, pr.J, 0);
                        if (!OnScreen(sx0 - 40, sy0 - 100, 80, 120)) continue;
                        if (pr.Kind == 11)                                                   // the patrol car in front of the police station
                        {
                            CityProp pp2 = pr;
                            items.Add(new Item(pr.I + pr.J + 0.45, delegate(Px p)
                            {
                                CityCar car = new CityCar(); car.Kind = 4; car.Axis = 0; car.Dir = 1; car.Len = 1.4; car.Width = 0.62; car.I = pp2.I; car.J = pp2.J; car.Style = 4;
                                Vehicle(g, car, f.Ms);
                            }));
                            continue;
                        }
                        CityProp pp = pr;
                        Sprite s = GetSprite("p" + pr.Kind + "_" + pr.Seed % 4, delegate { return MakeProp(pp.Kind, pp.Seed % 4); });
                        int sx = sx0 - s.Ax, sy = sy0 - s.Ay;
                        items.Add(new Item(pr.I + pr.J + (pr.Kind == 2 || pr.Kind == 3 ? 0.4 : 0.1), delegate(Px p) { p.G.DrawImageUnscaled(s.Bmp, sx, sy); }));
                        if (pr.Kind == 1 && night)
                        {
                            int gx = g.X(pr.I + 0.47, pr.J), gy = g.Y(pr.I + 0.47, pr.J, 0);
                            items.Add(new Item(900, delegate(Px p)
                            {
                                Glow(p, gx, gy - 49, 10, Pal.LampLight, 150);
                                Glow(p, gx, gy - 49, 20, Pal.LampLight, 60);
                                Glow(p, gx, gy - 49, 34, Pal.LampLight, 26);
                                for (int k = 0; k < 46; k += 2) p.RA(gx - 3 - k * 2 / 5, gy - 46 + k, 7 + k * 4 / 5, 2, Pal.LampLight, 13);        // the cone of light
                                Glow(p, gx, gy + 3, 78, Pal.LampLight, 22);                                                                    // and the pool on the pavement
                                Glow(p, gx, gy + 3, 54, Pal.LampLight, 26);
                                Glow(p, gx, gy + 3, 32, Pal.LampLight, 30);
                            }));
                        }
                    }
                }
        }

        /// <summary>A soft round light: rows of a flattened circle, strongest in the middle.</summary>
        static void Glow(Px p, int cx, int cy, int r, int rgb, int alpha)
        {
            int ry = Math.Max(1, r / 2);
            for (int dy = -ry; dy <= ry; dy++)
            {
                double u = Math.Abs(dy) / (double)ry;
                int half = (int)(r * Math.Sqrt(Math.Max(0.0, 1.0 - u * u)));
                if (half > 0) p.RA(cx - half, cy + dy, half * 2, 1, rgb, (int)(alpha * (1.0 - u * 0.7)));
            }
        }

        /// <summary>The light round a lit sign or window: a few frames of fading light.</summary>
        static void Halo(Px p, int x, int y, int w, int h, int rgb)
        {
            for (int k = 3; k >= 1; k--) p.RA(x - k, y - k, w + k * 2, h + k * 2, rgb, 11);
        }

        // ---------- traffic lights ----------

        static void AddLights(List<Item> items, Iso g, AnimFrame f)
        {
            if (f.Flow == null) return;
            int a0 = CityFlow.Light(f.Flow.Time, 0), a1 = CityFlow.Light(f.Flow.Time, 1);
            for (int ki = -2; ki <= 5; ki++)
                for (int kj = -2; kj <= 4; kj++)
                    foreach (double off in new[] { 2.3, -0.3 })
                    {
                        double pi = ki * City.P + off, pj = kj * City.P + off;
                        int sx = g.X(pi, pj), sy = g.Y(pi, pj, 0);
                        if (!OnScreen(sx - 20, sy - 76, 40, 90)) continue;
                        Sprite s = GetSprite("p13", delegate { return MakeLightPole(); });
                        items.Add(new Item(pi + pj + 0.3, delegate(Px p)
                        {
                            p.G.DrawImageUnscaled(s.Bmp, sx - s.Ax, sy - s.Ay);
                            LightLamps(p, sx, sy, a0, a1);
                        }));
                    }
        }

        // ---------- cars and people ----------

        static void AddFlow(List<Item> items, Iso g, AnimFrame f)
        {
            if (f.Flow == null) return;
            foreach (CityCar c in f.Flow.Cars)
            {
                int sx = g.X(c.I, c.J), sy = g.Y(c.I, c.J, 0);
                if (!OnScreen(sx - 60, sy - 40, 120, 60)) continue;
                CityCar cc = c;
                items.Add(new Item(c.I + c.J + 0.45 + (c.Kind == 5 ? 0.5 : 0), delegate(Px p) { Vehicle(g, cc, f.Ms); }));
            }
            foreach (CityWalker w in f.Flow.Walkers)
            {
                int sx = g.X(w.I, w.J), sy = g.Y(w.I, w.J, 0);
                if (!OnScreen(sx - 14, sy - 34, 28, 40)) continue;
                CityWalker ww = w;
                items.Add(new Item(w.I + w.J + 0.2, delegate(Px p)
                {
                    bool right = ww.Axis == 0 ? ww.Dir > 0 : ww.Dir < 0;
                    Person(p, sx, sy, LookOf(ww.Style), right, !ww.Waiting, ww.Walked, false);
                }));
            }
        }

        // ---------- the dumpster ----------

        static void AddDumpster(List<Item> items, Iso g, AnimFrame f)
        {
            TruckPose t = f.Truck != null && f.Truck.Active ? f.Truck : null;
            double di = t != null ? t.BinI : WorldScene.BinI, dj = t != null ? t.BinJ : WorldScene.BinJ;
            double tilt = t != null ? t.BinTilt : 0, zb = t != null ? t.BinZ : 0;
            double lid = Math.Max(f.BinLid, Math.Max(t != null ? t.Lid : 0, f.Trip != null && f.Trip.Shown ? f.Trip.Lid : 0));
            int bags = f.StreetBags;
            items.Add(new Item(di + dj + 0.5 + (tilt > 0.1 ? 3 : 0), delegate(Px p) { Dumpster(g, di, dj, zb, tilt, lid, bags, f); }));
            int bx = g.X(di, dj), by = g.Y(di, dj, zb);
            BinRect = new Rectangle(FloorArt.Ox + bx - 20, FloorArt.Oy + by - 36, 40, 44);
            // the small bin beside it, and rubbish on the ground
            double ci = WorldScene.BinI - 0.75, cj = WorldScene.BinJ + 0.25;
            items.Add(new Item(ci + cj, delegate(Px p) { TrashCan(g, ci, cj, bags); }));
            items.Add(new Item(0.1, delegate(Px p) { Papers(g, WorldScene.BinI, WorldScene.BinJ, bags); }));
            if (f.Trip != null && f.Trip.Shown && f.Trip.Throwing)
            {
                TripPose tp = f.Trip;
                items.Add(new Item(900, delegate(Px p) { Bag(p, g.X(tp.BagI, tp.BagJ), g.Y(tp.BagI, tp.BagJ, tp.BagZ)); }));
            }
        }

        static void Bag(Px p, int x, int y)
        {
            p.E(x - 4, y - 4, 9, 9, C(Ramp.Dark, 1)); p.E(x - 3, y - 4, 7, 6, C(Ramp.Dark, 3)); p.R(x - 1, y - 6, 3, 2, C(Ramp.Dark, 1)); p.P(x - 2, y - 3, C(Ramp.Steel, 3));
        }

        static void Papers(Iso g, double ci, double cj, int bags)
        {
            double[][] at = { new[] { -0.4, 0.55 }, new[] { 0.55, 0.5 }, new[] { 0.1, -0.5 }, new[] { -0.6, 0.15 }, new[] { 0.9, 0.1 }, new[] { 0.0, 0.7 }, new[] { 0.7, -0.4 } };
            int n = Math.Min(at.Length, 3 + bags / 3);
            for (int k = 0; k < n; k++)
            {
                int x = g.X(ci + at[k][0], cj + at[k][1]), y = g.Y(ci + at[k][0], cj + at[k][1], 0);
                g.P.R(x - 2, y, 5, 1, C(Ramp.White, 3)); g.P.R(x - 1, y + 1, 5, 1, C(Ramp.White, 1)); g.P.P(x + 3, y, C(Ramp.White, 0));
            }
            g.P.R(g.X(ci + 1.2, cj + 0.4) - 1, g.Y(ci + 1.2, cj + 0.4, 0) - 2, 3, 3, C(Ramp.Glass, 3));
        }

        static void TrashCan(Iso g, double ci, double cj, int bags)
        {
            Px p = g.P;
            int x = g.X(ci, cj), y = g.Y(ci, cj, 0);
            p.RA(x - 7, y - 2, 15, 5, 0x000000, 50);
            g.Box(ci - 0.12, cj - 0.12, 0, 0.24, 0.24, 12, Ramp.Steel);
            for (int k = 3; k < 12; k += 4) g.P.R(g.X(ci - 0.12, cj + 0.12) + 0, g.Y(ci - 0.12, cj + 0.12, k), 6, 1, C(Ramp.Steel, 0));
            g.Box(ci - 0.15, cj - 0.15, 12, 0.3, 0.3, 2, Ramp.Dark);
            if (bags > 5) { p.E(x - 4, y - 21, 8, 7, C(Ramp.Dark, 1)); p.P(x - 2, y - 20, C(Ramp.Steel, 3)); }
        }

        /// <summary>The dumpster: a green steel box with ribs, an orange and yellow striped lid hinged at the back, wheels; it can be tipped by the truck's arms.</summary>
        static void Dumpster(Iso g, double ci, double cj, double zBase, double tilt, double lid, int bags, AnimFrame f)
        {
            Px p = g.P;
            double dep = WorldScene.BinDep * Iso.HW, len = WorldScene.BinLen * Iso.HW, H = 15;
            int sx = g.X(ci, cj), sy = g.Y(ci, cj, 0);
            if (zBase < 3) p.RA(sx - 18, sy - 3, 38, 11, 0x000000, 55);
            Iso.Turned t = new Iso.Turned();
            t.G = g; t.Ci = ci; t.Cj = cj; t.ZBase = zBase + 2; t.Tilt = tilt; t.Dep = dep; t.Len = len; t.Height = H;
            double hl = len / 2;
            // the box: the faces one can see from outside, and the inside of the open top
            t.Quad(new[] { new[] { 0.0, -hl, 0.0 }, new[] { 0.0, hl, 0.0 }, new[] { 0.0, hl, H }, new[] { 0.0, -hl, H } }, Ramp.Green, false, false);                  // front (towards the truck)
            t.Quad(new[] { new[] { dep, -hl, 0.0 }, new[] { dep, hl, 0.0 }, new[] { dep, hl, H }, new[] { dep, -hl, H } }, Ramp.Green, false, false);                  // back
            t.Quad(new[] { new[] { 0.0, hl, 0.0 }, new[] { dep, hl, 0.0 }, new[] { dep, hl, H }, new[] { 0.0, hl, H } }, Ramp.Green, false, false);                    // the side we see
            t.Quad(new[] { new[] { 0.0, -hl, 0.0 }, new[] { dep, -hl, 0.0 }, new[] { dep, -hl, H }, new[] { 0.0, -hl, H } }, Ramp.Green, false, false);
            t.Quad(new[] { new[] { 0.0, -hl, 0.0 }, new[] { dep, -hl, 0.0 }, new[] { dep, hl, 0.0 }, new[] { 0.0, hl, 0.0 } }, Ramp.Green, false, false);                 // the bottom
            t.Quad(new[] { new[] { 0.0, -hl, H }, new[] { dep, -hl, H }, new[] { dep, hl, H }, new[] { 0.0, hl, H } }, Ramp.Green, false, true);                         // the top: the inside
            // the ribs on the side and the label on the back, wheels
            foreach (double fr in new[] { 0.34, 0.68 })
                t.Quad(new[] { new[] { dep * fr, hl + 0.1, 1.0 }, new[] { dep * fr + 1, hl + 0.1, 1.0 }, new[] { dep * fr + 1, hl + 0.1, H - 1 }, new[] { dep * fr, hl + 0.1, H - 1 } }, Ramp.Green, false, true);
            t.Quad(new[] { new[] { 0.0, hl + 0.1, 0.0 }, new[] { dep, hl + 0.1, 0.0 }, new[] { dep, hl + 0.1, 2.0 }, new[] { 0.0, hl + 0.1, 2.0 } }, Ramp.Dark, false, false);
            t.Quad(new[] { new[] { dep + 0.1, -4.0, 6.0 }, new[] { dep + 0.1, 4.0, 6.0 }, new[] { dep + 0.1, 4.0, 11.0 }, new[] { dep + 0.1, -4.0, 11.0 } }, Ramp.White, false, false);
            if (tilt < 0.3)
            {
                Point w1 = t.At(dep - 2, hl, 1), w2 = t.At(2, hl, 1);
                p.E(w1.X - 2, w1.Y - 2, 5, 5, C(Ramp.Dark, 1)); p.E(w2.X - 2, w2.Y - 2, 5, 5, C(Ramp.Dark, 1));
            }
            // the bags inside, when one can see in
            double open = Math.Max(lid, bags >= 9 ? 0.45 : 0.0);
            if (open > 0.25 && bags > 0 && tilt < 1.0)
                for (int k = 0; k < Math.Min(bags, 8); k++)
                {
                    Point b = t.At(2 + (k % 2) * 6, -hl + 3 + (k / 2) * 4.5, H + 1);
                    Bag(p, b.X, b.Y);
                }
            // the lid: hinged at the back, striped, opens up towards the back
            double hu = dep + 0.8, hw = H + 2.5, lenLid = dep + 1.8, ang = -0.2 + open * 2.1;
            double fu = hu - lenLid * Math.Cos(ang), fw = hw + lenLid * Math.Sin(ang);
            int strips = 7;
            for (int k = 0; k < strips; k++)
            {
                double v0 = -hl - 0.8 + (len + 1.6) * k / strips, v1 = -hl - 0.8 + (len + 1.6) * (k + 1) / strips;
                t.Quad(new[] { new[] { hu, v0, hw }, new[] { hu, v1, hw }, new[] { fu, v1, fw }, new[] { fu, v0, fw } }, k % 2 == 0 ? Ramp.Orange : Ramp.Yellow, true, false);
            }
        }

        // ---------- the garbage truck ----------

        static void AddTruck(List<Item> items, Iso g, AnimFrame f)
        {
            TruckPose t = f.Truck;
            if (t == null || !t.Active) return;
            items.Add(new Item(t.X + WorldScene.TruckLength + WorldScene.LaneJ + 0.2, delegate(Px p) { Truck(g, t, f); }));
            if (t.LoadersShown)
            {
                Loader(items, g, t.AI, t.AJ, t.AFace, t.AWalk, 1, f);
                Loader(items, g, t.BI, t.BJ, t.BFace, t.BWalk, 2, f);
            }
            if (t.Pouring)
                items.Add(new Item(950, delegate(Px p)
                {
                    double dep = WorldScene.BinDep * Iso.HW, len = WorldScene.BinLen * Iso.HW;
                    Iso.Turned tt = new Iso.Turned(); tt.G = g; tt.Ci = t.BinI; tt.Cj = t.BinJ; tt.ZBase = t.BinZ + 2; tt.Tilt = t.BinTilt; tt.Dep = dep; tt.Len = len; tt.Height = 15;
                    double[] mouth = tt.World(dep / 2, 0, 15);
                    double rearI = (t.X + WorldScene.TruckLength) * Iso.HW, lane = WorldScene.LaneJ * Iso.HW;
                    for (int k = 0; k < 5; k++)
                    {
                        double u = Math.Max(0.0, Math.Min(1.0, t.PourT * 1.5 - k * 0.14));
                        if (u <= 0 || u >= 1) continue;
                        double ip = mouth[0] + (rearI - 3 - mouth[0]) * u, jp = mouth[1] + (k - 2) * 2.0 * (1 - u) + (lane - mouth[1]) * u, z = mouth[2] + (36 - mouth[2]) * u * u + 8 * Math.Sin(Math.PI * u);
                        Point pt = g.Pt3(ip, jp, z);
                        Bag(p, pt.X, pt.Y);
                    }
                }));
        }

        static void Loader(List<Item> items, Iso g, double i, double j, Facing face, bool walk, int id, AnimFrame f)
        {
            items.Add(new Item(i + j + 0.5, delegate(Px p)
            {
                Look l = LookOf(7000 + id * 4133);
                l.Vest = true; l.Hat = -1; l.Long = false; l.Pants = 0x2A3A52; l.Shirt = 0x808890;
                Person(p, g.X(i, j), g.Y(i, j, 0), l, face == Facing.Right, walk, f.Ms / 1000.0 * 1.4 + id, false);
            }));
        }

        static void Truck(Iso g, TruckPose t, AnimFrame f)
        {
            Px p = g.P;
            VCar v = new VCar();
            v.G = g; v.Axis = 0; v.Dir = -1; v.L = WorldScene.TruckLength; v.W = WorldScene.TruckWidth;
            v.Ci = t.X + v.L / 2; v.Cj = WorldScene.LaneJ;
            double L = v.L, W = v.W;
            Point mid = v.S(L / 2, W / 2, 0);
            p.RA(mid.X - 40, mid.Y - 3, 84, 14, 0x000000, 55);
            v.Box(0.0, L, 0.05, W - 0.05, 4, 8, Ramp.Dark);                                                   // the chassis
            // the body with the rubbish, behind the cab
            v.Box(0.0, 1.78, 0.0, W, 8, 36, Ramp.Green);
            v.Quad(C(Ramp.Yellow, 2), new[] { new[] { 0.0, W, 13 }, new[] { 1.78, W, 13 }, new[] { 1.78, W, 16 }, new[] { 0.0, W, 16 } });
            v.Quad(C(Ramp.Green, 1), new[] { new[] { 0.5, W, 8 }, new[] { 0.52, W, 8 }, new[] { 0.52, W, 36 }, new[] { 0.5, W, 36 } });
            v.Quad(C(Ramp.Green, 1), new[] { new[] { 1.1, W, 8 }, new[] { 1.12, W, 8 }, new[] { 1.12, W, 36 }, new[] { 1.1, W, 36 } });
            v.Quad(C(Ramp.White, 3), new[] { new[] { 0.55, W, 22 }, new[] { 1.05, W, 22 }, new[] { 1.05, W, 29 }, new[] { 0.55, W, 29 } });
            Point cityPt = v.S(1.02, W, 28);
            g.ShearText("CITY", cityPt.X + 1, cityPt.Y + 1, Pal.Shift(Pal.Raw(Ramp.Green, 1)));
            // the rear: the hopper (dark, with a yellow and black stripe), lights, the plate
            v.Quad(C(Ramp.Dark, 1), new[] { new[] { 0.0, 0.08, 18 }, new[] { 0.0, W - 0.08, 18 }, new[] { 0.0, W - 0.08, 34 }, new[] { 0.0, 0.08, 34 } });
            v.Quad(C(Ramp.Steel, 1), new[] { new[] { 0.0, 0.08, 14 }, new[] { 0.0, W - 0.08, 14 }, new[] { 0.0, W - 0.08, 18 }, new[] { 0.0, 0.08, 18 } });
            for (int k = 0; k < 6; k++)
                v.Quad(k % 2 == 0 ? C(Ramp.Yellow, 3) : C(Ramp.Dark, 2), new[] { new[] { 0.0, 0.08 + k * (W - 0.16) / 6, 10 }, new[] { 0.0, 0.08 + (k + 1) * (W - 0.16) / 6, 10 }, new[] { 0.0, 0.08 + (k + 1) * (W - 0.16) / 6, 13 }, new[] { 0.0, 0.08 + k * (W - 0.16) / 6, 13 } });
            v.Box(0.0, 0.5, 0.05, W - 0.05, 34, 41, Ramp.Steel);                                              // the rim of the hopper, on top
            v.Quad(C(Ramp.Dark, 0), new[] { new[] { 0.04, 0.12, 41.2 }, new[] { 0.46, 0.12, 41.2 }, new[] { 0.46, W - 0.12, 41.2 }, new[] { 0.04, W - 0.12, 41.2 } });
            Point lp1 = v.S(0.0, 0.1, 21), lp2 = v.S(0.0, W - 0.1, 21);
            int red = t.Brake ? 0xFF4030 : Pal.Shift(Pal.Raw(Ramp.Red, 1));
            p.R(lp1.X - 1, lp1.Y - 1, 3, 4, red); p.R(lp2.X - 1, lp2.Y - 1, 3, 4, red);
            if (t.Brake) { p.RA(lp1.X - 4, lp1.Y - 4, 9, 10, 0xFF4030, 70); p.RA(lp2.X - 4, lp2.Y - 4, 9, 10, 0xFF4030, 70); }
            Point plt = v.S(0.0, W / 2, 12); p.R(plt.X - 3, plt.Y - 1, 7, 3, C(Ramp.White, 3));
            // the cab: orange, with a window and a door, a mirror, the amber light
            v.Box(1.82, L, 0.0, W, 8, 30, Ramp.Orange);
            v.Quad(C(Ramp.Glass, 2), new[] { new[] { 2.0, W, 18 }, new[] { 2.48, W, 18 }, new[] { 2.4, W, 28 }, new[] { 2.0, W, 28 } });
            v.Quad(C(Ramp.Orange, 1), new[] { new[] { 1.96, W, 8 }, new[] { 1.97, W, 8 }, new[] { 1.97, W, 30 }, new[] { 1.96, W, 30 } });
            v.Quad(C(Ramp.Orange, 1), new[] { new[] { 2.52, W, 8 }, new[] { 2.53, W, 8 }, new[] { 2.53, W, 30 }, new[] { 2.52, W, 30 } });
            if (t.CabDoor > 0.4) v.Quad(C(Ramp.Dark, 2), new[] { new[] { 1.98, W, 9 }, new[] { 2.51, W, 9 }, new[] { 2.51, W, 29 }, new[] { 1.98, W, 29 } });
            Point mir = v.S(2.62, W + 0.02, 22); p.R(mir.X - 1, mir.Y - 3, 3, 6, C(Ramp.Dark, 2));
            bool beacon = t.Beacon && (f.Ms / 350) % 2 == 0;
            Point bc = v.S(2.2, W / 2, 33);
            p.R(bc.X - 3, bc.Y - 5, 7, 5, beacon ? 0xFFB020 : C(Ramp.Orange, 1));
            if (beacon) { Glow(p, bc.X, bc.Y - 3, 16, 0xFFB020, 110); Glow(p, bc.X, bc.Y - 3, 28, 0xFFB020, 40); }
            // wheels
            foreach (double wu in new[] { 0.5, 1.7, 2.35 }) Wheel(p, v.S(wu, W, 6), 6);
            // the arms that hold the dumpster
            if (t.Arms > 0.02)
            {
                double dep = WorldScene.BinDep * Iso.HW, len = WorldScene.BinLen * Iso.HW;
                Iso.Turned tt = new Iso.Turned(); tt.G = g; tt.Ci = t.BinI; tt.Cj = t.BinJ; tt.ZBase = t.BinZ + 2; tt.Tilt = t.BinTilt; tt.Dep = dep; tt.Len = len; tt.Height = 15;
                foreach (double vv in new[] { -len / 2 + 2, len / 2 - 2 })
                {
                    Point a = v.S(0.06, W / 2 + vv / Iso.HW, 22), b = tt.At(0, vv, 15);
                    g.Line(a.X, a.Y, b.X, b.Y, C(Ramp.Yellow, 2), 2);
                    p.R(a.X - 2, a.Y - 2, 4, 4, C(Ramp.Steel, 2));
                }
            }
        }

        // ---------- the cleaner with the bag ----------

        static void AddCleaner(List<Item> items, Iso g, AnimFrame f)
        {
            TripPose t = f.Trip;
            if (t == null || !t.Shown) return;
            items.Add(new Item(t.I + t.J + 0.4, delegate(Px p)
            {
                Look l = LookOf(424242);
                l.Shirt = 0x3FA39A; l.ShirtDark = Pal.Shade(l.Shirt, 0.25); l.Pants = 0x2F3A55; l.Hair = 0x5B3F7A; l.Long = true; l.Apron = true; l.Hat = -1;
                Person(p, g.X(t.I, t.J), g.Y(t.I, t.J, 0), l, t.Face == Facing.Right, t.Walking, f.Ms / 1000.0 * 1.4, t.HasBag);
            }));
        }

        // ---------- weather ----------

        static void Weather(Px p, AnimFrame f)
        {
            Rectangle clip = FloorArt.Building();
            switch (f.Sky)
            {
                case Sky.Cloudy: p.RA(clip.X, clip.Y, clip.Width, clip.Height, 0x8A93A0, 36); break;
                case Sky.Fog: p.RA(clip.X, clip.Y, clip.Width, clip.Height, 0xE0E6EA, 80); break;
                case Sky.Rain: p.RA(clip.X, clip.Y, clip.Width, clip.Height, 0x5A6678, 52); break;
                case Sky.Snow: p.RA(clip.X, clip.Y, clip.Width, clip.Height, 0xE6EEF4, 48); break;
                case Sky.Storm: p.RA(clip.X, clip.Y, clip.Width, clip.Height, 0x2C3444, 90); break;
            }
            FloorAnim.WeatherParticles(p, clip.X, clip.Y, clip.Width, clip.Height, f);
        }

        // ---------- the speech bubbles ----------

        static void Bubbles(Px p, AnimFrame f)
        {
            int ox = FloorArt.Ox, oy = FloorArt.Oy;
            BubbleOver(p, f, "office", Loc.T("Office"), OfficeRect.X - ox + OfficeRect.Width / 2 - 8, OfficeRect.Y - oy + 18);
            if (f.Truck == null || !f.Truck.Active || f.Truck.BinTilt < 0.2)
                BubbleOver(p, f, "bin", Loc.T("Dumpster"), BinRect.X - ox + BinRect.Width / 2, BinRect.Y - oy + 2);
        }

        /// <summary>
        /// A white speech bubble with a black border and a pointed tail, over something one can use; it bobs a little, and turns gold when the mouse is
        /// over the thing. The tail points at the middle of the thing, straight down.
        /// </summary>
        static void BubbleOver(Px p, AnimFrame f, string id, string text, int cx, int bottom)
        {
            bool hover = f.Hover == id;
            int tw = PixelFont.Width(text) + 1, w = tw + 10, h = 13;
            int bob = ((f.Ms / 450) % 2 == 0 ? 0 : 1) - (hover ? 2 : 0);
            int x = cx - w / 2, y = bottom - h - 5 + bob;
            int edge = hover ? 0xB87800 : 0x000000, fill = hover ? 0xFFF6D6 : 0xFFFFFF;
            p.R(x + 1, y, w - 2, 1, edge); p.R(x + 1, y + h - 1, w - 2, 1, edge);
            p.R(x, y + 1, 1, h - 2, edge); p.R(x + w - 1, y + 1, 1, h - 2, edge);
            p.R(x + 1, y + 1, w - 2, h - 2, fill);
            p.R(cx - 1, y + h - 1, 3, 1, fill);                                   // the opening of the tail
            p.P(cx - 2, y + h, edge); p.P(cx + 2, y + h, edge); p.R(cx - 1, y + h, 3, 1, fill);
            p.P(cx - 1, y + h + 1, edge); p.P(cx + 1, y + h + 1, edge); p.P(cx, y + h + 1, fill);
            p.P(cx, y + h + 2, edge);
            PixelUi.Text(p, text, x + 5, y + (h - PixelUi.TextH) / 2, 0x1B1B22);
        }
    }
}
