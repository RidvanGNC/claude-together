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
            foreach (Sprite s in sprites.Values) s.Free();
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

        /// <summary>A building one can enter, where its picture was drawn (map pixels): set when the city is drawn.</summary>
        sealed class Entrance { public InteriorKind Kind; public int Variant; public string Id; public Bitmap Bmp; public int Sx, Sy; public bool OnRoof; public int RoofX, RoofY; }

        static readonly List<Entrance> entrances = new List<Entrance>();

        /// <summary>Which inside a building of the city has, if any: every bank looks the same inside, every market is its own.</summary>
        static bool HasInterior(CityBuilding b, out InteriorKind kind, out int variant)
        {
            variant = b.Kind == 3 ? b.Seed & 0x7fffffff : 0;
            switch (b.Kind)
            {
                case 3: kind = InteriorKind.Market; return true;
                case 5: kind = InteriorKind.Bank; return true;
                case 6: kind = InteriorKind.Mosque; return true;
                case 7: kind = InteriorKind.Police; return true;
                case 18: kind = InteriorKind.Library; return true;
                case 21: kind = InteriorKind.Gym; return true;
                case 29: kind = InteriorKind.Lobby; return true;
                case 26: kind = InteriorKind.Gates; return true;
                case 15: kind = InteriorKind.Mall; return true;
                default: kind = InteriorKind.Bank; return false;
            }
        }

        /// <summary>The thing under a point of the picture ("office", "bin", "enter:bank:0", "enter:market:" and the shop) or null.</summary>
        public static string HotAt(Point at)
        {
            if (BinRect.Contains(at)) return "bin";
            if (OfficeRect.Contains(at)) return "office";
            Rectangle clip = Area.IsEmpty ? FloorArt.Building() : Area;
            if (!clip.Contains(at)) return null;
            int x0, y0, bw, bh;
            ViewOf(out x0, out y0, out bw, out bh);
            int mx = x0 + (int)Math.Floor((at.X - clip.X) / Zoom), my = y0 + (int)Math.Floor((at.Y - clip.Y) / Zoom);
            for (int k = entrances.Count - 1; k >= 0; k--)
            {
                Entrance d = entrances[k];
                int x = mx - d.Sx, y = my - d.Sy;
                if (x >= 0 && y >= 0 && x < d.Bmp.Width && y < d.Bmp.Height && d.Bmp.GetPixel(x, y).A > 40) return d.Id;
            }
            return null;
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
                s.Free();
            }
            else if (!must && frameWatch.ElapsedMilliseconds > budget) return null;
            s = make();
            sprites[key] = s;
            return s;
        }

    }
}
