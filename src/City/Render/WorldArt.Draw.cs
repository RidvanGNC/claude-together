// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;

namespace ClaudeTogether
{
    // The picture of the city: the order of drawing, the zoomed bitmap, the overlays.
    static partial class WorldArt
    {
        // ---------- the picture ----------

        static readonly List<SortItem> sortIn = new List<SortItem>(), sortOut = new List<SortItem>();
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
            entrances.Clear();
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
                if (!EditMode) AddFunVisitors(items, g, f);
                if (!EditMode) AddAircraft(items, g, f);
                AddAirfieldLights(items, g, f);
                BuoyLine(items, g, f.Ms);
                AddTerrain(items, g);
                AddEastPortals(items, g);
                AddPortals(items, g);
                if (!EditMode) AddFlow(items, g, f);
                AddLights(items, g, f);
                AddDumpster(items, g, f);
                if (!EditMode) { AddTruck(items, g, f); AddCleaner(items, g, f); AddOutings(items, g, f); }
                sortIn.Clear();
                foreach (Item it in items) sortIn.Add(it);
                DepthSorter.Order(sortIn, sortOut);
                foreach (SortItem it in sortOut) ((Item)it).Draw(bp);
                NoteOrder();
                if (EditMode && EditHook != null) EditHook(bp, g);
                bg.ResetTransform();
            }
            // the bitmap goes on the picture, every pixel of it a whole number of pixels large (or every other pixel when zoomed out)
            p.G.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            p.G.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
            p.G.DrawImage(zbuf, new Rectangle(clip.X, clip.Y, (int)Math.Round(bw * z), (int)Math.Round(bh * z)), 0, 0, bw, bh, GraphicsUnit.Pixel);
            if (!EditMode) Bubbles(p, f);
            Weather(p, f);
            p.G.ResetClip();
            // what is left of the time goes to sprites of things that are not in view yet, the nearest first, so that moving the map shows no gaps
            warm.Sort(delegate(KeyValuePair<double, Action> a, KeyValuePair<double, Action> b) { return a.Key.CompareTo(b.Key); });
            foreach (KeyValuePair<double, Action> w in warm) { if (frameWatch.ElapsedMilliseconds > 9) break; w.Value(); }
        }
    }
}
