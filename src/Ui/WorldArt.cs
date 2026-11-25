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
            Rectangle clip = FloorArt.Building();
            w = (int)Math.Ceiling(clip.Width / Zoom); h = (int)Math.Ceiling(clip.Height / Zoom);
            x0 = -2 + (clip.Width - w) / 2; y0 = -2 + (clip.Height - h) / 2;
        }

        /// <summary>Keeps the view inside the ground that has been drawn.</summary>
        static void ClampPan()
        {
            int x0, y0, w, h;
            ViewOf(out x0, out y0, out w, out h);
            int minX = GroundOx - x0 + 4, maxX = GroundOx + GroundW - (x0 + w) - 4, minY = GroundOy - y0 + 4, maxY = GroundOy + GroundH - (y0 + h) - 4;
            PanX = Math.Max(minX, Math.Min(Math.Max(minX, maxX), PanX));
            PanY = Math.Max(minY, Math.Min(Math.Max(minY, maxY), PanY));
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
            Rectangle clip = FloorArt.Building();
            double zo = Zoom, zn = Zooms[ns], k = 1.0 / zo - 1.0 / zn;
            PanX += (int)Math.Round((at.X - (clip.X + clip.Width / 2.0)) * k);
            PanY += (int)Math.Round((at.Y - (clip.Y + clip.Height / 2.0)) * k);
            ZoomStep = ns;
            ClampPan();
        }

        public static void ResetPan() { PanX = 0; PanY = 0; ZoomStep = 1; dragRx = dragRy = 0; }

        /// <summary>A rectangle of the map as picture pixels.</summary>
        static Rectangle ToPicture(int mx, int my, int w, int h)
        {
            int x0, y0, bw, bh;
            ViewOf(out x0, out y0, out bw, out bh);
            Rectangle clip = FloorArt.Building();
            double z = Zoom;
            return new Rectangle(clip.X + (int)Math.Round((mx - x0) * z), clip.Y + (int)Math.Round((my - y0) * z), (int)Math.Round(w * z), (int)Math.Round(h * z));
        }

        static Bitmap ground;
        static int cacheStep = int.MinValue, groundStep = int.MinValue;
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
            for (int bi = -3; bi <= 6; bi++)
                for (int bj = -3; bj <= 5; bj++)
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
                        CityProp pp = pr; string k = "p" + pr.Kind + "_" + pr.Seed % 4;
                        if (seen.Add(k)) { ReadyTask rt = new ReadyTask(); rt.D = d; rt.Key = k; rt.Make = delegate { return MakeProp(pp.Kind, pp.Seed % 4); }; list.Add(rt); }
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
            if (ground == null || groundStep != cacheStep) { if (!StepGround(ms)) return; }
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
            if (ground == null) { while (!StepGround(long.MaxValue, true)) { } }
            else if (groundStep != cacheStep) StepGround(6);
            ClampPan();
            Rectangle clip = FloorArt.Building();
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
                bg.DrawImageUnscaled(ground, GroundOx - PanX, GroundOy - PanY);
                Iso g = new Iso(bp, CamX - PanX, CamY - PanY);
                List<Item> items = new List<Item>();
                AddLots(items, g, f);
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

        // The ground is drawn in pieces, a few milliseconds at a time, when the light changes (and while the office is on the screen), so that no picture
        // has to wait for the whole of it. The old ground stays on the screen until the new one is complete.
        sealed class GroundJob
        {
            public Bitmap Bmp; public Graphics Gr; public Px P; public Iso G;
            public int Step, J = -16, Phase, I = -12, Road;
        }

        static GroundJob gjob;

        static GroundJob BeginGround()
        {
            GroundJob jb = new GroundJob();
            jb.Step = cacheStep;
            jb.Bmp = new Bitmap(GroundW, GroundH, PixelFormat.Format32bppPArgb);
            jb.Gr = Graphics.FromImage(jb.Bmp);
            jb.P = new Px(jb.Gr);
            jb.G = new Iso(jb.P, CamX - GroundOx, CamY - GroundOy);
            return jb;
        }

        static void EndGround(GroundJob jb)
        {
            jb.P.Dispose(); jb.Gr.Dispose();
        }

        /// <summary>Draws more of the new ground for at most the given milliseconds of the picture; true when the ground is complete.</summary>
        static bool StepGround(long ms) { return StepGround(ms, false); }

        static bool StepGround(long ms, bool force)
        {
            if (gjob != null && gjob.Step != cacheStep) { EndGround(gjob); gjob.Bmp.Dispose(); gjob = null; }
            if (gjob == null) gjob = BeginGround();
            GroundJob jb = gjob;
            while (frameWatch.ElapsedMilliseconds < ms || (force && ground == null))
            {
                if (jb.Phase == 0)
                {
                    for (int j = jb.J; j < jb.J + 3 && j < 50; j++) GroundRow(jb, j);
                    jb.J += 3;
                    if (jb.J >= 50) jb.Phase = 1;
                }
                else if (jb.Phase == 1) { GroundLanes(jb); jb.Phase = 2; }
                else if (jb.Phase == 2)
                {
                    for (int i = jb.I; i < jb.I + 6 && i < 60; i++) GroundCrossings(jb, i);
                    jb.I += 6;
                    if (jb.I >= 60) jb.Phase = 3;
                }
                else
                {
                    EndGround(jb);
                    if (ground != null) ground.Dispose();
                    ground = jb.Bmp; groundStep = jb.Step; gjob = null;
                    return true;
                }
            }
            return false;
        }

        static void GroundRow(GroundJob jb, int j)
        {
            Px p = jb.P; Iso g = jb.G;
            for (int i = -12; i < 60; i++)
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
                        GrassTufts(p, cx, cy, seed);
                        for (int q = 0; q < 14; q++)
                        {
                            int fx = cx - 15 + City.Hash(seed, q, 7) % 30, fy = cy + 5 + City.Hash(seed, q, 8) % 14;
                            int col = Pal.Shift(new[] { Pal.Raw(Ramp.Red, 3), Pal.Raw(Ramp.Yellow, 3), 0xB58CF2, 0xF4F0E0, Pal.Raw(Ramp.Orange, 3), 0xF28CC8 }[City.Hash(seed, q, 9) % 6]);
                            p.R(fx, fy, 2, 2, col); p.P(fx, fy + 2, C(Ramp.Leaf, 2)); p.P(fx - 1, fy + 1, C(Ramp.Leaf, 1));
                        }
                        break;
                    default:
                        Tile(p, cx, cy, C(Ramp.Grass, 1 + seed % 2), -1, C(Ramp.Grass, 3), seed);
                        GrassTufts(p, cx, cy, seed);
                        break;
                }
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

        static void GroundLanes(GroundJob jb)
        {
            Iso g = jb.G;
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
        }

        static void GroundCrossings(GroundJob jb, int i)
        {
            Iso g = jb.G;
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
                        items.Add(new Item(tr.I + tr.J, delegate(Px p) { p.G.DrawImageUnscaled(s.Bmp, sx, sy); }));
                    }
                    foreach (CityProp pr in lot.Props)
                    {
                        int sx0 = g.X(pr.I, pr.J), sy0 = g.Y(pr.I, pr.J, 0);
                        bool propSeen = OnScreen(sx0 - 40, sy0 - 100, 80, 120);
                        if (!propSeen && pr.Kind != 11)
                        {
                            CityProp pw = pr;
                            string wk = "p" + pr.Kind + "_" + pr.Seed % 4;
                            if (NearScreen(sx0 - 40, sy0 - 100, 80, 120) && !sprites.ContainsKey(wk)) warm.Add(new KeyValuePair<double, Action>(FromView(sx0, sy0), delegate { GetSprite(wk, delegate { return MakeProp(pw.Kind, pw.Seed % 4); }); }));
                            continue;
                        }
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
                        Sprite s = GetSprite("p" + pr.Kind + "_" + pr.Seed % 4, delegate { return MakeProp(pp.Kind, pp.Seed % 4); });
                        if (s == null) continue;
                        int sx = sx0 - s.Ax, sy = sy0 - s.Ay;
                        items.Add(new Item(pr.I + pr.J + (pr.Kind == 2 || pr.Kind == 3 ? 0.4 : 0.1), delegate(Px p) { p.G.DrawImageUnscaled(s.Bmp, sx, sy); }));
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
                items.Add(new Item(c.I + c.J + 0.45 + (c.Kind == 5 ? 0.5 : 0), delegate(Px p) { Vehicle(g, cc, f.Ms); }));
            }
            foreach (CityWalker w in f.Flow.Walkers)
            {
                int sx = g.X(w.I, w.J), sy = g.Y(w.I, w.J, 0);
                if (!OnScreen(sx - 14, sy - 34, 28, 40)) continue;
                CityWalker ww = w;
                items.Add(new Item(w.I + w.J + 0.2, delegate(Px p)
                {
                    double di = ww.Axis == 0 ? ww.Dir : 0, dj = ww.Axis == 0 ? 0 : ww.Dir;
                    Citizen(p, ww.Style, 0, sx, sy, di, dj, ww.Walked, !ww.Waiting);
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
            // the bubbles are drawn on the picture itself, so they stay the same size whatever the zoom
            if (!OfficeRect.IsEmpty) BubbleOver(p, f, "office", Loc.T("Office"), OfficeRect.X + OfficeRect.Width / 2 - 8, OfficeRect.Y + 18);
            if (f.Truck == null || !f.Truck.Active || f.Truck.BinTilt < 0.2)
                BubbleOver(p, f, "bin", Loc.T("Dumpster"), BinRect.X + BinRect.Width / 2, BinRect.Y + 2);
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
