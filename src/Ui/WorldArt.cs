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
        /// <summary>Where the street is drawn in the picture: the picture of the street is as big as the window, so this is nearly all of it (empty: the size of the building).</summary>
        public static Rectangle Area = Rectangle.Empty;
        public static int PanX, PanY;                     // how far the map has been dragged (pixels of the map, whatever the zoom)

        static int SX(double i, double j) { return CamX - PanX + (int)Math.Round((i - j) * Iso.HW); }
        static int SY(double i, double j, double z) { return CamY - PanY + (int)Math.Round((i + j) * Iso.HH - z); }

        // The map can be seen at four zooms. The city is drawn into a bitmap that holds the part of the map one can see (a bigger part when zoomed
        // out, a smaller when zoomed in) and that bitmap is put on the picture whole-number times larger or smaller, so every pixel stays a pixel.
        static readonly double[] Zooms = { 0.5, 1.0, 2.0, 3.0 };
        public static int ZoomStep = 1;
        public static double Zoom { get { return Zooms[ZoomStep]; } }
        static double dragRx, dragRy;
        static Bitmap zbuf;

        /// <summary>The part of the map (in map pixels, the picture of the building being 0, 0 at its corner) that one can see at the zoom.</summary>
        static void ViewOf(out int x0, out int y0, out int w, out int h)
        {
            Rectangle clip = Area.IsEmpty ? FloorArt.Building() : Area;
            w = (int)Math.Ceiling(clip.Width / Zoom); h = (int)Math.Ceiling(clip.Height / Zoom);
            x0 = -2 + (clip.Width - w) / 2; y0 = -2 + (clip.Height - h) / 2;
        }

        /// <summary>Keeps the middle of the view on the map (the ground goes on a little beyond its edge).</summary>
        static void ClampPan()
        {
            int x0, y0, w, h;
            ViewOf(out x0, out y0, out w, out h);
            double u = PanX + x0 + w / 2.0 - CamX, v = PanY + y0 + h / 2.0 - CamY;          // the middle of the view: u = (i - j) * 24, v = (i + j) * 12
            double ci = (u / Iso.HW + v / Iso.HH) / 2, cj = (v / Iso.HH - u / Iso.HW) / 2;
            double ni = Math.Max(CityMap.IMin + 4, Math.Min(CityMap.IMax - 4, ci)), nj = Math.Max(CityMap.JMin + 4, Math.Min(CityMap.JMax - 6, cj));
            if (Math.Abs(ni - ci) < 1e-9 && Math.Abs(nj - cj) < 1e-9) return;
            PanX = (int)Math.Round((ni - nj) * Iso.HW - (x0 + w / 2.0 - CamX));
            PanY = (int)Math.Round((ni + nj) * Iso.HH - (y0 + h / 2.0 - CamY));
        }

        /// <summary>Drags the map by an amount of picture pixels (the map follows the mouse); it stops at the edges of what has been drawn.</summary>
        public static void Drag(int dx, int dy)
        {
            dragRx -= dx / Zoom; dragRy -= dy / Zoom;
            int wx = (int)dragRx, wy = (int)dragRy;
            dragRx -= wx; dragRy -= wy;
            PanX += wx; PanY += wy;
            ClampPan();
        }

        /// <summary>Zooms one step in (positive) or out (negative), keeping the place under the mouse where it is.</summary>
        public static void ZoomAt(int steps, Point at)
        {
            int ns = Math.Max(0, Math.Min(Zooms.Length - 1, ZoomStep + steps));
            if (ns == ZoomStep) return;
            Rectangle clip = Area.IsEmpty ? FloorArt.Building() : Area;
            double zo = Zoom, zn = Zooms[ns], k = 1.0 / zo - 1.0 / zn;
            PanX += (int)Math.Round((at.X - (clip.X + clip.Width / 2.0)) * k);
            PanY += (int)Math.Round((at.Y - (clip.Y + clip.Height / 2.0)) * k);
            ZoomStep = ns;
            ClampPan();
        }

        /// <summary>The city is another one: every ground chunk and every sprite made for the old one is thrown away.</summary>
        public static void NewMap()
        {
            foreach (Chunk c in chunks.Values) c.Bmp.Dispose();
            chunks.Clear();
            foreach (Sprite s in sprites.Values) s.Bmp.Dispose();
            sprites.Clear();
            readyList = null; readyStep = int.MinValue;
            ResetPan();
        }

        public static void ResetPan() { PanX = 0; PanY = 0; ZoomStep = 1; dragRx = dragRy = 0; }

        /// <summary>A rectangle of the map as picture pixels.</summary>
        static Rectangle ToPicture(int mx, int my, int w, int h)
        {
            int x0, y0, bw, bh;
            ViewOf(out x0, out y0, out bw, out bh);
            Rectangle clip = Area.IsEmpty ? FloorArt.Building() : Area;
            double z = Zoom;
            return new Rectangle(clip.X + (int)Math.Round((mx - x0) * z), clip.Y + (int)Math.Round((my - y0) * z), (int)Math.Round(w * z), (int)Math.Round(h * z));
        }

        static int cacheStep = int.MinValue;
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

        static readonly System.Diagnostics.Stopwatch frameWatch = new System.Diagnostics.Stopwatch();

        static Sprite GetSprite(string key, Func<Sprite> make) { return GetSprite(key, make, false); }

        /// <summary>
        /// The sprite for a key, made when it is not there yet. Making sprites takes time, so only a few milliseconds of every picture go to it: a
        /// sprite that is not ready yet is left out (null) and comes a few pictures later, and one that was drawn for an older light stays until
        /// there is time to make it again. Things that must always be seen (the cars) are made at once; they are small.
        /// </summary>
        static Sprite GetSprite(string key, Func<Sprite> make, bool must)
        {
            Sprite s;
            long budget = sprites.Count < 24 ? 900 : 9;
            if (sprites.TryGetValue(key, out s))
            {
                if (s.Step == cacheStep || frameWatch.ElapsedMilliseconds > budget) return s;          // a sprite for the old light stays until there is time to make it again
                s.Bmp.Dispose();
            }
            else if (!must && frameWatch.ElapsedMilliseconds > budget) return null;
            s = make();
            sprites[key] = s;
            return s;
        }

        // ---------- getting ready in the time that is left ----------

        sealed class ReadyTask { public double D; public string Key; public Func<Sprite> Make; }

        static List<ReadyTask> readyList;
        static int readyAt, readyStep = int.MinValue;

        static void BuildReadyList()
        {
            List<ReadyTask> list = new List<ReadyTask>();
            HashSet<string> seen = new HashSet<string>();
            for (int bi = CityMap.BiMin; bi <= CityMap.BiMax; bi++)
                for (int bj = CityMap.BjMin; bj <= CityMap.BeachBj; bj++)
                {
                    double d = (bi - 1) * (bi - 1) + (bj - 1) * (bj - 1);
                    CityLot lot = City.Lot(bi, bj);
                    int n = 0;
                    foreach (CityBuilding b in lot.Buildings)
                    {
                        CityBuilding bb = b;
                        ReadyTask rt = new ReadyTask(); rt.D = d; rt.Key = "b" + bi + "_" + bj + "_" + (n++); rt.Make = delegate { return MakeBuilding(bb); };
                        list.Add(rt);
                    }
                    foreach (CityTree tr in lot.Trees)
                    {
                        CityTree tt = tr; string k = "t" + tr.Kind + "_" + tr.Seed % 3;
                        if (seen.Add(k)) { ReadyTask rt = new ReadyTask(); rt.D = d; rt.Key = k; rt.Make = delegate { return MakeTree(tt.Kind, tt.Seed % 3); }; list.Add(rt); }
                    }
                    foreach (CityProp pr in lot.Props)
                    {
                        if (pr.Kind == 11) continue;
                        CityProp pp = pr; string k = "p" + pr.Kind + "_" + pr.Seed % PV(pr.Kind);
                        if (seen.Add(k)) { ReadyTask rt = new ReadyTask(); rt.D = d; rt.Key = k; rt.Make = delegate { return MakeProp(pp.Kind, pp.Seed % PV(pp.Kind)); }; list.Add(rt); }
                    }
                }
            for (int a0 = 0; a0 < 3; a0++)
                for (int a1 = 0; a1 < 3; a1++)
                {
                    int x0 = a0, x1 = a1;
                    ReadyTask rt = new ReadyTask(); rt.D = 0.1; rt.Key = "tl" + a0 + "_" + a1; rt.Make = delegate { return MakeLightPole(x0, x1); };
                    list.Add(rt);
                }
            { ReadyTask rt = new ReadyTask(); rt.D = 0.2; rt.Key = "truck"; rt.Make = delegate { return MakeTruckBody(); }; list.Add(rt); }
            for (int kind = 0; kind < CarLen.Length; kind++)
                for (int style = 0; style < StylesFor(kind); style++)
                    for (int axis = 0; axis < 2; axis++)
                        for (int dir = -1; dir <= 1; dir += 2)
                        {
                            int kk = kind, ss = style, aa = axis, dd = dir;
                            ReadyTask rt = new ReadyTask(); rt.D = 0.3 + kind; rt.Key = CarKey(kind, style, axis, dir, false, false); rt.Make = delegate { return MakeCar(kk, ss, aa, dd, false, false); };
                            list.Add(rt);
                        }
            list.Sort(delegate(ReadyTask x, ReadyTask y) { return x.D.CompareTo(y.D); });
            readyList = list;
        }

        /// <summary>
        /// Called now and then while the office is on the screen: gets the ground and the sprites of the city ready for the light of this time of day,
        /// a few milliseconds at a time, the nearest to our office first. Going out then shows the city at once, and the light changing every quarter
        /// of an hour costs no picture more than a few milliseconds.
        /// </summary>
        public static void GetReady(double hour, double level, double warmth, int ms)
        {
            Pal.Level = level; Pal.Warmth = warmth;
            int step = (int)(hour * 4.0);
            if (step != cacheStep) cacheStep = step;
            frameWatch.Reset(); frameWatch.Start();
            if (!EnsureChunks(ms, false, 1)) return;
            if (readyList == null) BuildReadyList();
            if (readyStep != cacheStep) { readyStep = cacheStep; readyAt = 0; }
            while (readyAt < readyList.Count && frameWatch.ElapsedMilliseconds < ms)
            {
                ReadyTask rt = readyList[readyAt++];
                GetSprite(rt.Key, rt.Make, true);
            }
        }

        // ---------- the picture ----------

        static int viewL, viewT, viewR, viewB;                    // the part of the map in view (map pixels)
        static readonly List<KeyValuePair<double, Action>> warm = new List<KeyValuePair<double, Action>>();

        public static void Draw(Px p, AnimFrame f)
        {
            int step = (int)(f.Hour * 4.0);
            Pal.Level = f.Level; Pal.Warmth = f.Warmth;
            if (step != cacheStep) cacheStep = step;
            frameWatch.Reset(); frameWatch.Start();
            ClampPan();
            EnsureChunks(6, false, 0);
            Rectangle clip = Area.IsEmpty ? FloorArt.Building() : Area;
            int bx0, by0, bw, bh;
            ViewOf(out bx0, out by0, out bw, out bh);
            viewL = bx0; viewT = by0; viewR = bx0 + bw; viewB = by0 + bh;
            double z = Zoom;
            warm.Clear();
            OfficeRect = Rectangle.Empty;
            p.G.SetClip(clip);
            if (zbuf == null || zbuf.Width != bw || zbuf.Height != bh) { if (zbuf != null) zbuf.Dispose(); zbuf = new Bitmap(bw, bh, PixelFormat.Format32bppPArgb); }
            using (Graphics bg = Graphics.FromImage(zbuf))
            using (Px bp = new Px(bg))
            {
                bg.Clear(Color.FromArgb(Pal.C(Ramp.Grass, 1) | unchecked((int)0xFF000000)));
                bg.TranslateTransform(-bx0, -by0);
                DrawChunks(bg, bx0, by0, bw, bh);
                Iso g = new Iso(bp, CamX - PanX, CamY - PanY);
                DrawSea(bp, g, f.Ms);
                List<Item> items = new List<Item>();
                AddLots(items, g, f);
                BuoyLine(items, g, f.Ms);
                AddEdges(items, g, f);
                AddMountains(items, g);
                AddFlow(items, g, f);
                AddLights(items, g, f);
                AddDumpster(items, g, f);
                AddTruck(items, g, f);
                AddCleaner(items, g, f);
                foreach (Item it in items.OrderBy(q => q.Key)) it.Draw(bp);
                bg.ResetTransform();
            }
            // the bitmap goes on the picture, every pixel of it a whole number of pixels large (or every other pixel when zoomed out)
            p.G.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            p.G.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
            p.G.DrawImage(zbuf, new Rectangle(clip.X, clip.Y, (int)Math.Round(bw * z), (int)Math.Round(bh * z)), 0, 0, bw, bh, GraphicsUnit.Pixel);
            Bubbles(p, f);
            Weather(p, f);
            p.G.ResetClip();
            // what is left of the time goes to sprites of things that are not in view yet, the nearest first, so that moving the map shows no gaps
            warm.Sort(delegate(KeyValuePair<double, Action> a, KeyValuePair<double, Action> b) { return a.Key.CompareTo(b.Key); });
            foreach (KeyValuePair<double, Action> w in warm) { if (frameWatch.ElapsedMilliseconds > 9) break; w.Value(); }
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

        /// <summary>Tufts of grass and a few clover flowers on a grass tile: short blades in groups, not single dots.</summary>
        static void GrassTufts(Px p, int cx, int cy, int seed)
        {
            for (int q = 0; q < 5; q++)
            {
                int x = cx - 16 + City.Hash(seed, q, 21) % 32, y = cy + 6 + City.Hash(seed, q, 22) % 14;
                int hgt = 2 + City.Hash(seed, q, 23) % 2;
                p.R(x, y - hgt, 1, hgt, C(Ramp.Grass, 3)); p.R(x + 1, y - hgt + 1, 1, hgt - 1, C(Ramp.Grass, 0)); p.R(x - 1, y - hgt + 1, 1, hgt - 1, C(Ramp.Grass, 0));
            }
            if (City.Hash(seed, 31, 24) % 5 == 0)
            {
                int x = cx - 10 + City.Hash(seed, 32, 25) % 20, y = cy + 8 + City.Hash(seed, 33, 26) % 10;
                p.R(x, y, 2, 2, Pal.Shift(City.Hash(seed, 34, 27) % 2 == 0 ? 0xF4F0E0 : 0xFFE060)); p.P(x, y + 2, C(Ramp.Leaf, 1));
            }
        }

        // ---------- the lots: buildings, trees and things on the ground ----------

        static bool OnScreen(int x, int y, int w, int h)
        {
            return x + w > viewL - 6 && x < viewR + 6 && y + h > viewT - 6 && y < viewB + 6;
        }

        /// <summary>Not in view but close: its sprite is made in the time that is left over.</summary>
        static bool NearScreen(int x, int y, int w, int h)
        {
            const int m = 380;
            return x + w > viewL - m && x < viewR + m && y + h > viewT - m && y < viewB + m;
        }

        static double FromView(int x, int y) { double dx = x - (viewL + viewR) / 2.0, dy = y - (viewT + viewB) / 2.0; return dx * dx + dy * dy; }

        static void AddLots(List<Item> items, Iso g, AnimFrame f)
        {
            bool night = Pal.Night;
            for (int bi = CityMap.BiMin; bi <= CityMap.BiMax; bi++)
                for (int bj = CityMap.BjMin; bj <= CityMap.BeachBj; bj++)
                {
                    CityLot lot = City.Lot(bi, bj);
                    int n = 0;
                    foreach (CityBuilding b in lot.Buildings)
                    {
                        CityBuilding bb = b;
                        int idx = n++;
                        double H = b.Floors * b.FloorH;
                        int bx = g.X(b.I0, b.J0 + b.D) - 16, bw = g.X(b.I0 + b.W, b.J0) - bx + 16, by = g.Y(b.I0, b.J0, H + 150), bh = g.Y(b.I0 + b.W, b.J0 + b.D, 0) - by + 12;
                        string bk = "b" + bi + "_" + bj + "_" + idx;
                        if (!OnScreen(bx, by, bw, bh))
                        {
                            if (NearScreen(bx, by, bw, bh)) warm.Add(new KeyValuePair<double, Action>(FromView(bx + bw / 2, by + bh / 2), delegate { GetSprite(bk, delegate { return MakeBuilding(bb); }); }));
                            continue;
                        }
                        Sprite s = GetSprite(bk, delegate { return MakeBuilding(bb); });
                        if (s == null) continue;
                        int sx = g.X(b.I0, b.J0) - s.Ax, sy = g.Y(b.I0, b.J0, 0) - s.Ay;
                        if (b.Name == "office") OfficeRect = ToPicture(sx + 8, sy + 60, s.Bmp.Width - 16, s.Bmp.Height - 64);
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
                        CityTree tt = tr;
                        string tk = "t" + tr.Kind + "_" + tr.Seed % 3;
                        if (!OnScreen(sx0 - 46, sy0 - 112, 92, 126))
                        {
                            if (NearScreen(sx0 - 46, sy0 - 112, 92, 126) && !sprites.ContainsKey(tk)) warm.Add(new KeyValuePair<double, Action>(FromView(sx0, sy0), delegate { GetSprite(tk, delegate { return MakeTree(tt.Kind, tt.Seed % 3); }); }));
                            continue;
                        }
                        Sprite s = GetSprite(tk, delegate { return MakeTree(tt.Kind, tt.Seed % 3); });
                        if (s == null) continue;
                        int sx = sx0 - s.Ax, sy = sy0 - s.Ay;
                        items.Add(new Item(InFrontOf(lot, tr.I, tr.J, tr.I + tr.J), delegate(Px p) { p.G.DrawImageUnscaled(s.Bmp, sx, sy); }));
                    }
                    foreach (CityProp pr in lot.Props)
                    {
                        int sx0 = g.X(pr.I, pr.J), sy0 = g.Y(pr.I, pr.J, 0);
                        bool big = pr.Kind == 32 || (pr.Kind >= 41 && pr.Kind <= 48) || pr.Kind == 52;                 // cranes, the wheel, the coaster, the big top are tall and wide
                        int bw = big ? 110 : 40, bt = big ? 190 : 100, bwid = big ? 220 : 80, bh = big ? 220 : 120;
                        bool propSeen = OnScreen(sx0 - bw, sy0 - bt, bwid, bh);
                        if (!propSeen && pr.Kind != 11 && pr.Kind != 48)
                        {
                            CityProp pw = pr;
                            string wk = "p" + pr.Kind + "_" + PropVar(pr, f.Ms);
                            if (NearScreen(sx0 - bw, sy0 - bt, bwid, bh) && !sprites.ContainsKey(wk)) warm.Add(new KeyValuePair<double, Action>(FromView(sx0, sy0), delegate { GetSprite(wk, delegate { return MakeProp(pw.Kind, pw.Seed % PV(pw.Kind)); }); }));
                            continue;
                        }
                        if (pr.Kind == 48) { AddFootbridge(items, g, pr.I, pr.J); continue; }
                        if (!propSeen) continue;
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
                        int var = PropVar(pr, f.Ms);
                        Sprite s = GetSprite("p" + pr.Kind + "_" + var, delegate { return MakeProp(pp.Kind, var); });
                        if (s == null) continue;
                        int sx = sx0 - s.Ax, sy = sy0 - s.Ay;
                        items.Add(new Item(InFrontOf(lot, pr.I, pr.J, pr.I + pr.J + (pr.Kind == 2 || pr.Kind == 3 ? 0.4 : 0.1)), delegate(Px p) { p.G.DrawImageUnscaled(s.Bmp, sx, sy); }));
                        if (pr.Kind >= 41 && pr.Kind <= 43)                                     // the moving parts of the funfair
                        {
                            double fi = pr.I, fj = pr.J; long fms = f.Ms; int fk = pr.Kind;
                            items.Add(new Item(pr.I + pr.J + 0.2, delegate(Px p) { FunMotion(p, g, fk, fi, fj, fms); }));
                        }
                        if (pr.Kind == 13)
                        {
                            double fi = pr.I, fj = pr.J; long fms = f.Ms;
                            items.Add(new Item(pr.I + pr.J + 0.15, delegate(Px p) { FountainSpray(p, g, fi, fj, fms); }));
                        }
                        if (pr.Kind == 1 && night)
                        {
                            int gx = g.X(pr.I + 0.47, pr.J), gy = g.Y(pr.I + 0.47, pr.J, 0);
                            items.Add(new Item(900, delegate(Px p)
                            {
                                Glow(p, gx, gy - 49, 6, Pal.LampLight, 150);
                                Glow(p, gx, gy - 49, 12, Pal.LampLight, 45);
                                for (int k = 0; k < 46; k += 3) p.RA(gx - 3 - k * 2 / 5, gy - 46 + k, 7 + k * 4 / 5, 3, Pal.LampLight, 6);        // a faint cone of light
                                Glow(p, gx, gy + 3, 38, Pal.LampLight, 13);                                                                    // and a small pool on the pavement
                                Glow(p, gx, gy + 3, 20, Pal.LampLight, 17);
                            }));
                        }
                    }
                }
        }

        /// <summary>
        /// The depth of a thing of a lot: a building is sorted by its front corner, which is right for things beside it but wrong for what stands in front of one of
        /// its long faces (a fire engine at the door): that is drawn after the building.
        /// </summary>
        static double InFrontOf(CityLot lot, double i, double j, double key)
        {
            foreach (CityBuilding b in lot.Buildings)
            {
                if (b.Kind == 13) continue;
                double bk = b.I0 + b.W + b.J0 + b.D - 0.6;
                bool south = j >= b.J0 + b.D - 0.1 && i > b.I0 - 0.5 && i < b.I0 + b.W + 0.5;
                bool east = i >= b.I0 + b.W - 0.1 && j > b.J0 - 0.5 && j < b.J0 + b.D + 0.5;
                if ((south || east) && key <= bk) key = bk + 0.05;
            }
            return key;
        }

        /// <summary>Which look of a prop is drawn now: the excavator has four poses that follow one another.</summary>
        static int PropVar(CityProp pr, long ms) { return pr.Kind == 29 ? (int)((ms / 420 + pr.Seed) % 4) : pr.Seed % PV(pr.Kind); }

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
            for (int ki = CityMap.BiMin; ki <= CityMap.BiMax; ki++)
                for (int kj = CityMap.BjMin; kj <= CityMap.CoastK; kj++)
                    foreach (double off in new[] { 2.3, -0.3 })
                    {
                        if (!CityMap.IsCarLine(1, ki) && !CityMap.IsCarLine(0, kj)) continue;
                        double pi = ki * City.P + off, pj = kj * City.P + off;
                        if (ki == CityFlow.TramStreet) pi = off < 0 ? CityFlow.TramStripA - 0.4 : CityFlow.TramStripB + 0.4;       // so do the poles of the tram street
                        if (kj == CityFlow.AvenueK) pj = off < 0 ? CityFlow.AvenueJ0 - 0.4 : CityFlow.AvenueJ1 + 0.4;          // the poles of the avenue stand on its pavements
                        int sx = g.X(pi, pj), sy = g.Y(pi, pj, 0);
                        if (!OnScreen(sx - 20, sy - 76, 40, 90)) continue;
                        string lk = "tl" + a0 + "_" + a1;
                        Sprite s = GetSprite(lk, delegate { return MakeLightPole(a0, a1); }, true);
                        items.Add(new Item(pi + pj + 0.3, delegate(Px p)
                        {
                            p.G.DrawImageUnscaled(s.Bmp, sx - s.Ax, sy - s.Ay);
                            if (Pal.Night)
                                for (int face = 0; face < 2; face++)
                                {
                                    int state = face == 0 ? a0 : a1;
                                    int k = 2 - state;
                                    Point lp = LampSpot(s, face, k);
                                    Glow(p, sx - s.Ax + lp.X, sy - s.Ay + lp.Y, 7, state == 0 ? Pal.NeonGreen : (state == 1 ? Pal.NeonYellow : Pal.NeonRed), 90);
                                }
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
                bool edge = NearEdge(c.I, c.J);
                items.Add(new Item(c.I + c.J + 0.45 + (c.Kind == 5 ? 0.5 : 0), delegate(Px p) { int lift = OnBridge(cc.I, cc.J); if (edge) ClipToMap(p, g); g.Oy -= lift; Vehicle(g, cc, f.Ms); g.Oy += lift; if (edge) p.G.ResetClip(); }));
            }
            foreach (CityWalker w in f.Flow.Walkers)
            {
                int sx = g.X(w.I, w.J), sy = g.Y(w.I, w.J, 0);
                if (!OnScreen(sx - 14, sy - 34, 28, 40)) continue;
                CityWalker ww = w;
                bool wedge = NearEdge(w.I, w.J);
                items.Add(new Item(w.I + w.J + 0.2, delegate(Px p)
                {
                    double di = ww.Axis == 0 ? ww.Dir : 0, dj = ww.Axis == 0 ? 0 : ww.Dir;
                    if (wedge) ClipToMap(p, g);
                    Citizen(p, ww.Style, 0, sx, sy - OnBridge(ww.I, ww.J), di, dj, ww.Walked, !ww.Waiting);
                    if (wedge) p.G.ResetClip();
                }));
            }
            AddBeach(items, g, f);
            AddTrams(items, g, f);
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
            BinRect = ToPicture(bx - 20, by - 36, 40, 44);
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
            Glow(p, x, y + 1, 8, 0x000000, 70);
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
            if (zBase < 3) Glow(p, sx, sy + 2, 21, 0x000000, 70);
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
                double di = face == Facing.Right ? 1 : (face == Facing.Left ? -1 : 0);
                Citizen(p, 7000 + id * 4133, 1, g.X(i, j), g.Y(i, j, 0), di, 0, f.Ms / 1000.0 * 1.4 + id, walk);
            }));
        }

        static void Truck(Iso g, TruckPose t, AnimFrame f)
        {
            Px p = g.P;
            VCar v = new VCar();
            v.G = g; v.Axis = 0; v.Dir = -1; v.L = WorldScene.TruckLength; v.W = WorldScene.TruckWidth;
            v.Ci = t.X + v.L / 2; v.Cj = WorldScene.LaneJ;
            double L = v.L, W = v.W;
            // the body is a sprite; what moves is drawn on top of it
            Sprite sp = GetSprite("truck", delegate { return MakeTruckBody(); }, true);
            p.G.DrawImageUnscaled(sp.Bmp, g.X(v.Ci, v.Cj) - sp.Ax, g.Y(v.Ci, v.Cj, 0) - sp.Ay);
            Point lp1 = v.S(0.0, W / 2 - 0.15 - 0.0, 21), lp2 = v.S(0.0, W / 2 + 0.15, 21);
            lp1 = v.S(0.0, 0.1 + 0.0, 21); lp2 = v.S(0.0, W - 0.1, 21);
            if (t.Brake) { p.RA(lp1.X - 4, lp1.Y - 4, 9, 10, 0xFF4030, 70); p.RA(lp2.X - 4, lp2.Y - 4, 9, 10, 0xFF4030, 70); p.R(lp1.X - 1, lp1.Y - 1, 3, 3, 0xFF4030); p.R(lp2.X - 1, lp2.Y - 1, 3, 3, 0xFF4030); }
            if (t.CabDoor > 0.4) v.Quad(C(Ramp.Dark, 2), new[] { new[] { 1.98, W, 12 }, new[] { 2.51, W, 12 }, new[] { 2.51, W, 29 }, new[] { 1.98, W, 29 } });
            Point mir = v.S(2.62, W + 0.02, 22); p.R(mir.X - 1, mir.Y - 3, 3, 6, C(Ramp.Dark, 2));
            bool beacon = t.Beacon && (f.Ms / 350) % 2 == 0;
            Point bc = v.S(2.2, W / 2, 33);
            p.R(bc.X - 3, bc.Y - 5, 7, 5, beacon ? 0xFFB020 : C(Ramp.Orange, 1));
            if (beacon) { Glow(p, bc.X, bc.Y - 3, 16, 0xFFB020, 110); Glow(p, bc.X, bc.Y - 3, 28, 0xFFB020, 40); }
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
                int cx = g.X(t.I, t.J), cy = g.Y(t.I, t.J, 0);
                Citizen(p, 424242, 2, cx, cy, t.Face == Facing.Right ? 1 : -1, 0, f.Ms / 1000.0 * 1.4, t.Walking);
                if (t.HasBag) Bag(p, cx + (t.Face == Facing.Right ? 6 : -6), cy - 4);
            }));
        }

        // ---------- weather ----------

        static void Weather(Px p, AnimFrame f)
        {
            Rectangle clip = Area.IsEmpty ? FloorArt.Building() : Area;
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
            // the bubbles are drawn on the picture itself, so they stay the same size whatever the zoom
            if (!OfficeRect.IsEmpty) BubbleOver(p, f, "office", Loc.T("Office"), OfficeRect.X + OfficeRect.Width / 2 - 8, OfficeRect.Y + 18);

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
