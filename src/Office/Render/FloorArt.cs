// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;

namespace ClaudeTogether
{
    /// <summary>All the pixel art of the office floor, drawn in code. Nothing here is loaded from a file.</summary>
    static partial class FloorArt
    {
        // The picture is 496 x 304 pixels: the header (28 pixels), then the 30 x 17 tile floor with a thin transparent margin around the walls.
        public const int Hud = 28;                       // the header above the office (logo, name, buttons)
        public const int Ox = FloorPlan.PixelOx, Oy = Hud + 8;
        public const int W = FloorPlan.Cols * 16 + 16;
        // The last row of the building is the empty strip along the bottom walls of the office and the game room.
        // It keeps its place in the tile grid but is drawn only 4 pixels tall (a quarter of a tile).
        public const int StripPixels = 4;
        public const int H = Oy + FloorPlan.Rows * 16 - (16 - StripPixels) + 8;

        internal static int X(int tx) { return Ox + tx * 16; }
        /// <summary>Set while the floor is drawn for a turned picture: then the last row is a whole tile like the others.</summary>
        static bool noStrip;

        internal static int Y(int ty) { return Oy + ty * 16 - (ty >= FloorPlan.Rows && !noStrip ? 16 - StripPixels : 0); }

        /// <summary>A colour made lighter (positive) or darker (negative) by the same amount in every channel: the lit and the shaded side of something that stands out.</summary>
        internal static int Tone(int rgb, int d)
        {
            int r = Math.Max(0, Math.Min(255, ((rgb >> 16) & 255) + d)), g = Math.Max(0, Math.Min(255, ((rgb >> 8) & 255) + d)), b = Math.Max(0, Math.Min(255, (rgb & 255) + d));
            return (r << 16) | (g << 8) | b;
        }

        static int Hash(int x, int y)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263;
                h = (h ^ (h >> 13)) * 1274126177;
                return (h ^ (h >> 16)) & 0x7fffffff;
            }
        }

        // ---------- the fixed picture ----------

        public static Bitmap RenderStatic(Layout l, OfficeState office)
        {
            Bitmap bmp = new Bitmap(W, H, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Px p = new Px(g))
            {
                foreach (Room r in l.Rooms)
                    if (!r.Hidden) foreach (TileRect t in r.Parts) FloorOf(p, r.Kind, t, office.FloorFor(r.Kind));
                foreach (TileRect b in l.BackRows) BackWall(p, l, b, office);
                WallShadows(p, l);
                foreach (Prop pr in l.Props) if (pr.Kind == PropKind.Rug) DrawProp(p, pr);
                foreach (Prop pr in l.Props) if (pr.OnWall)
                    {
                        if (pr.Kind != PropKind.Window && pr.Kind != PropKind.Elevator && pr.Kind != PropKind.DoorSign) p.RA(X(pr.X) + 1, Y(pr.Y) + 2, pr.W * 16 - 1, 12, 0x000000, 34);          // what hangs on a wall throws a faint shadow on it
                        DrawProp(p, pr);
                    }
                foreach (Prop pr in l.Props.Where(q => !q.OnWall && q.Kind != PropKind.Rug).OrderBy(q => q.Y + q.H).ThenBy(q => q.X).ThenBy(q => q.Top ? 1 : 0)) DrawProp(p, pr);
                foreach (Room r in l.Rooms) if (r.Kind == RoomKind.Cabin) Cabin(p, r.Parts[0]);
                Walls(p, l);
            }
            return bmp;
        }

        /// <summary>The building seen from above: the outer edge of its walls. Everything outside it stays transparent.</summary>
        public static Rectangle Building() { return new Rectangle(Ox - 2, Oy - 2, FloorPlan.Cols * 16 + 4, Y(FloorPlan.Rows) - Oy + 4); }

        /// <summary>The floor of the main office in one of the styles the player can choose.</summary>
        static void OfficeFloor(Px p, int x0, int y0, int w, int h, string style)
        {
            switch (style)
            {
                case "lightwood": Planks(p, x0, y0, w, h, 0xD9B98A, 0xC49F6F, 0xE6CCA2); break;
                case "darkwood": Planks(p, x0, y0, w, h, 0x7A5233, 0x5F3E25, 0x8A6040); break;
                case "tiles": Checker(p, x0, y0, w, h, 0xCDD1D6, 0xBDC2C9, 0xA0A6AE); break;
                case "carpetblue": Carpet(p, x0, y0, w, h, 0x3E5A8A, 0x4A689C); break;
                case "carpetgreen": Carpet(p, x0, y0, w, h, 0x3F7A58, 0x4A8A66); break;
                case "kitchen": Checker(p, x0, y0, w, h, 0xF1EBDC, 0xDDD4BF, 0xC9BFA8); break;
                case "hall": Checker(p, x0, y0, w, h, 0xD3E6EB, 0xC0D8DF, 0xA9C4CD); break;
                case "purple": Carpet(p, x0, y0, w, h, 0x4A3760, 0x57426F); break;
                default: Planks(p, x0, y0, w, h, 0xB88A56, 0xA47745, 0xC99F6B); break;
            }
        }

        /// <summary>Floor boards: every board a little different in tone, a lit top edge and a dark seam below, grain, joints with nail heads.</summary>
        static void Planks(Px p, int x0, int y0, int w, int h, int baseColor, int seam, int speck)
        {
            for (int by = 0; by < h; by += 4)
            {
                int row = by / 4, off = (row * 7) % 24, rh = Math.Min(4, h - by);
                for (int xx = 0; xx < w; xx++)
                {
                    int segIndex = (xx + 24 - off) / 24, v = Hash(segIndex, row + 40) % 5 - 2;
                    int tone = Tone(baseColor, v * 3);
                    p.R(x0 + xx, y0 + by, 1, rh, tone);
                    p.P(x0 + xx, y0 + by, Tone(tone, 11));                                                     // the lit edge of the board
                    if (rh > 3) p.P(x0 + xx, y0 + by + 3, seam);
                    if (Hash(x0 + xx, y0 + by + segIndex) % 23 == 0 && rh > 2) p.R(x0 + xx, y0 + by + 1 + Hash(xx, row) % 2, Math.Min(4, w - xx), 1, Tone(tone, -9));   // grain
                }
                for (int bx = off; bx < w; bx += 24)
                {
                    if (rh > 2) p.R(x0 + bx, y0 + by, 1, 3, seam);
                    if (bx + 3 < w && rh > 2) { p.P(x0 + bx + 2, y0 + by + 1, Tone(seam, -12)); p.P(x0 + bx + 3, y0 + by + 1, Tone(baseColor, 30)); }      // a nail
                }
            }
            for (int yy = 0; yy < h; yy++)
                for (int xx = 0; xx < w; xx++)
                    if (Hash(x0 + xx, y0 + yy) % 31 == 0) p.P(x0 + xx, y0 + yy, speck);
        }

        /// <summary>Carpet: rows of tufts, a second pattern of darker flecks, a few lighter ones.</summary>
        static void Carpet(Px p, int x0, int y0, int w, int h, int baseColor, int dot)
        {
            p.R(x0, y0, w, h, baseColor);
            for (int yy = 0; yy < h; yy += 2)
                for (int xx = (yy / 2 % 2) * 2; xx < w; xx += 4)
                {
                    p.P(x0 + xx, y0 + yy, dot);
                    if (xx + 1 < w && yy + 1 < h) p.P(x0 + xx + 1, y0 + yy + 1, Tone(baseColor, -12));
                }
            for (int yy = 0; yy < h; yy++)
                for (int xx = 0; xx < w; xx++)
                    if (Hash(x0 + xx, y0 + yy + 7) % 41 == 0) p.P(x0 + xx, y0 + yy, Tone(dot, 14));
        }

        /// <summary>The floor of a room: in the style the player chose for it (null for a room of the floor above, which has its own).</summary>
        static void FloorOf(Px p, RoomKind kind, TileRect t, string style)
        {
            int x0 = X(t.X), y0 = Y(t.Y), w = t.W * 16, h = Y(t.Y + t.H) - Y(t.Y);
            if (style != null) OfficeFloor(p, x0, y0, w, h, style);
            else UpperFloor(p, kind, x0, y0, w, h);
        }

        /// <summary>Tiles of 8 pixels: grout round them, every tile raised a little (lit top and left, shaded bottom and right), a few flecks.</summary>
        static void Checker(Px p, int x0, int y0, int w, int h, int a, int b, int grout)
        {
            for (int cy = 0; cy < h; cy += 8)
                for (int cx = 0; cx < w; cx += 8)
                {
                    int tone = ((cx + cy) / 8) % 2 == 0 ? a : b;
                    int tw = Math.Min(8, w - cx), th = Math.Min(8, h - cy);
                    p.R(x0 + cx, y0 + cy, tw, th, tone);
                    p.R(x0 + cx, y0 + cy, tw, 1, grout);
                    p.R(x0 + cx, y0 + cy, 1, th, grout);
                    if (tw > 2 && th > 2) { p.R(x0 + cx + 1, y0 + cy + 1, tw - 1, 1, Tone(tone, 12)); p.R(x0 + cx + 1, y0 + cy + 1, 1, th - 1, Tone(tone, 8)); }
                    if (tw > 2 && th > 2) { p.R(x0 + cx + 2, y0 + cy + th - 1, tw - 2, 1, Tone(tone, -10)); }
                    if (Hash(x0 + cx, y0 + cy) % 5 == 0 && tw > 5 && th > 5) p.P(x0 + cx + 3 + Hash(cx, cy) % 3, y0 + cy + 3 + Hash(cy, cx) % 3, Tone(tone, -14));
                }
        }

        /// <summary>The back wall of the main office (16 pixels high) in one of the wallpapers the player can choose.</summary>
        static void OfficeWall(Px p, int x0, int y0, int w, string style)
        {
            if (style == "mint")                  // the kitchen: pale green above, white tiles below
            {
                p.R(x0, y0, w, 16, 0xCFE5DA);
                p.R(x0, y0 + 2, w, 1, 0xE6F3EC);
                p.R(x0, y0 + 9, w, 7, 0xF4F1E8);
                for (int i = 0; i < w; i += 4) p.R(x0 + i, y0 + 9, 1, 7, 0xD5D0C0);
                for (int j = 9; j < 16; j += 4) p.R(x0, y0 + j, w, 1, 0xD5D0C0);
                Crown(p, x0, y0, w, 0xCFE5DA, 0xE6F3EC); TileBevel(p, x0, y0 + 9, w, 7, 0xF4F1E8);
                return;
            }
            if (style == "hall")                  // the hall: pale blue above, blue tiles below
            {
                p.R(x0, y0, w, 16, 0xC9DDE4);
                p.R(x0, y0 + 2, w, 1, 0xDDEBF1);
                p.R(x0, y0 + 9, w, 7, 0xAFC8D1);
                for (int i = 0; i < w; i += 4) p.R(x0 + i, y0 + 9, 1, 7, 0x9DB8C2);
                for (int j = 9; j < 16; j += 4) p.R(x0, y0 + j, w, 1, 0x9DB8C2);
                Crown(p, x0, y0, w, 0xC9DDE4, 0xDDEBF1); TileBevel(p, x0, y0 + 9, w, 7, 0xAFC8D1);
                return;
            }
            if (style == "neon")                  // the game room: dark violet with a pink neon line
            {
                p.R(x0, y0, w, 16, 0x3A2B52);
                p.R(x0, y0 + 11, w, 5, 0x261A38);
                p.R(x0, y0 + 8, w, 1, 0xFF4FA3);
                p.RA(x0, y0 + 9, w, 1, 0xFF4FA3, 90);
                for (int i = 3; i < w; i += 11) p.P(x0 + i, y0 + 4, 0x5A4678);
                Crown(p, x0, y0, w, 0x3A2B52, 0x5A4678);
                return;
            }
            int wall, light, rail, panel, seam;
            switch (style)
            {
                case "sage": wall = 0xB7CDB0; light = 0xCFE0C9; rail = 0x4F6A4A; panel = 0x6E8A68; seam = 0x5E7A58; break;
                case "sky": wall = 0xB5D0E8; light = 0xCCE1F2; rail = 0x4F6F92; panel = 0x6C8DB0; seam = 0x5D7DA0; break;
                case "brick": wall = 0xB5654A; light = 0xCB7C60; rail = 0x4A2A1E; panel = 0x6A3A2A; seam = 0x5A3022; break;
                case "stripes": wall = 0xEFE3CF; light = 0xFAF2E2; rail = 0x26324A; panel = 0x3B4A66; seam = 0x2F3C56; break;
                default: wall = 0xE4D2AC; light = 0xF3E7C9; rail = 0x6E4526; panel = 0x8E5F39; seam = 0x7A4F2D; break;
            }
            p.R(x0, y0, w, 16, wall);
            if (style == "brick")
            {
                for (int j = 0; j < 10; j += 3)
                {
                    p.R(x0, y0 + j + 2, w, 1, 0xD9B8A0);
                    for (int i = ((j / 3) % 2) * 4; i < w; i += 8) p.R(x0 + i, y0 + j, 1, 3, 0xD9B8A0);
                }
                for (int j = 0; j < 9; j += 3)                                                       // every brick has a lit top edge and a dark underside
                    for (int i = ((j / 3) % 2) * 4 + 1; i < w - 2; i += 8) { int bw = Math.Min(7, w - i); p.R(x0 + i, y0 + j, bw, 1, 0xDB8A6E); p.R(x0 + i, y0 + j + 1, bw, 1, Tone(wall, -22)); }
            }
            else if (style == "stripes")
            {
                for (int i = 0; i < w; i += 6) { p.R(x0 + i, y0, 2, 10, 0xD8B98F); p.P(x0 + i, y0 + 5, 0xE8CDA6); }
            }
            else
            {
                for (int i = 0; i < w; i += 5) p.P(x0 + i + (i / 5) % 3, y0 + 4 + (i / 5) % 4, light);          // a little texture in the paper
            }
            WallRelief(p, x0, y0, w, wall, light, rail, panel, seam, style == "brick");
        }

        /// <summary>
        /// The mouldings of a wall, standing out of it: a crown with a lit top and a shaded underside that throws a shadow on the wall, a chair rail with a lit edge and a shadow below it, raised panels
        /// under it (lit on the top and left, dark on the bottom and right) and a baseboard. The 16 rows of the wall are used as: 0-2 crown, 3 its shadow, 9-10 rail, 11 its shadow, 11-14 panels, 15 base.
        /// </summary>
        static void WallRelief(Px p, int x0, int y0, int w, int wall, int light, int rail, int panel, int seam, bool brick)
        {
            p.R(x0, y0, w, 1, Tone(light, 16));
            p.R(x0, y0 + 1, w, 1, light);
            p.R(x0, y0 + 2, w, 1, Tone(wall, -30));
            p.RA(x0, y0 + 3, w, 1, 0x000000, 42);
            p.R(x0, y0 + 9, w, 1, Tone(rail, 46));
            p.R(x0, y0 + 10, w, 1, rail);
            p.RA(x0, y0 + 11, w, 1, 0x000000, 70);
            p.R(x0, y0 + 11, w, 4, seam);                                                           // the frame the panels sit in
            for (int i = 1; i + 14 <= w; i += 16)
            {
                int px = x0 + i;
                p.R(px, y0 + 11, 14, 4, panel);
                p.R(px, y0 + 11, 14, 1, Tone(panel, 34));                                           // lit top
                p.R(px, y0 + 11, 1, 4, Tone(panel, 22));                                            // lit left
                p.R(px, y0 + 14, 14, 1, Tone(panel, -34));                                          // shaded bottom
                p.R(px + 13, y0 + 11, 1, 4, Tone(panel, -26));                                      // shaded right
                p.R(px + 3, y0 + 12, 8, 2, Tone(panel, -10));                                       // the sunk middle of the panel
                p.R(px + 3, y0 + 12, 8, 1, Tone(panel, -26));
            }
            p.R(x0, y0 + 14, w, 1, Tone(seam, -18));                                                // the top of the baseboard
            if (w >= 48) { Pilaster(p, x0, y0, wall, seam); Pilaster(p, x0 + w - 5, y0, wall, seam); }
        }

        /// <summary>A pilaster at the end of a wall: a flat column that stands a little out of it, with a capital and a base, lit on its left and in shade on its right, and a shadow beside it.</summary>
        static void Pilaster(Px p, int x, int y0, int wall, int seam)
        {
            p.RA(x + 4, y0 + 4, 2, 10, 0x000000, 30);
            p.R(x, y0 + 3, 4, 11, Tone(wall, 6));
            p.R(x, y0 + 3, 1, 11, Tone(wall, 30)); p.R(x + 3, y0 + 3, 1, 11, Tone(wall, -34));
            p.R(x - 1, y0 + 2, 6, 1, Tone(wall, 24)); p.R(x - 1, y0 + 3, 6, 1, Tone(wall, -18));     // the capital
            p.R(x - 1, y0 + 13, 6, 2, Tone(seam, 14)); p.R(x - 1, y0 + 13, 6, 1, Tone(seam, 40));      // the base
        }

        /// <summary>The wall tiles of a kitchen or a hall: every one lit on its top and shaded below.</summary>
        static void TileBevel(Px p, int x0, int y0, int w, int h, int tile)
        {
            for (int j = 0; j < h; j += 4)
                for (int i = 0; i < w; i += 4)
                {
                    int tw = Math.Min(3, w - i), th = Math.Min(3, h - j);
                    if (tw > 0 && th > 0) { p.R(x0 + i + 1, y0 + j + 1, tw, 1, Tone(tile, 16)); p.R(x0 + i + 1, y0 + j + th, tw, 1, Tone(tile, -12)); }
                }
        }

        /// <summary>A crown moulding for the tiled walls of the kitchen and the hall: a lit top, a shaded underside, a shadow below it, and a baseboard.</summary>
        static void Crown(Px p, int x0, int y0, int w, int wall, int light)
        {
            p.R(x0, y0, w, 1, Tone(light, 18)); p.R(x0, y0 + 1, w, 1, light); p.R(x0, y0 + 2, w, 1, Tone(wall, -30));
            p.RA(x0, y0 + 3, w, 1, 0x000000, 38);
            p.R(x0, y0 + 14, w, 1, Tone(wall, -26));
        }

        /// <summary>The shadow a wall throws on the floor at its foot: three rows, darkest next to the wall.</summary>
        static void WallFootShadow(Px p, int x0, int y, int w)
        {
            p.RA(x0, y, w, 1, 0x000000, 74);
            p.RA(x0, y + 1, w, 1, 0x000000, 46);
            p.RA(x0, y + 2, w, 1, 0x000000, 22);
        }

        /// <summary>The walls of the upper floor get the same mouldings as the ground floor, as see-through light and shade over their own colours: a crown, a lit rail, raised panels, a baseboard.</summary>
        static void UpperWallRelief(Px p, int x0, int y0, int w)
        {
            p.RA(x0, y0, w, 1, 0xFFFFFF, 70); p.RA(x0, y0 + 2, w, 1, 0x000000, 46); p.RA(x0, y0 + 3, w, 1, 0x000000, 34);
            p.RA(x0, y0 + 10, w, 1, 0xFFFFFF, 60); p.RA(x0, y0 + 11, w, 1, 0x000000, 70);
            for (int i = 1; i + 14 <= w; i += 16)
            {
                int px = x0 + i;
                p.RA(px, y0 + 11, 14, 1, 0xFFFFFF, 44); p.RA(px, y0 + 11, 1, 4, 0xFFFFFF, 30);
                p.RA(px, y0 + 14, 14, 1, 0x000000, 52); p.RA(px + 13, y0 + 11, 1, 4, 0x000000, 40);
            }
            p.RA(x0, y0 + 14, w, 1, 0x000000, 40);
        }

        /// <summary>
        /// Framed pictures on the stretches of back wall where nothing else hangs (three tiles or more): a wooden frame lit on its top and left, a mat, a small painting, a shadow behind it.
        /// What is on the picture and how wide it is depends on the place, so the walls differ.
        /// </summary>
        static void WallPictures(Px p, Layout l, TileRect b, int x0, int y0, int w, RoomKind kind)
        {
            if (kind == RoomKind.Cabin || w < 48) return;
            bool[] taken = new bool[b.W];
            foreach (Prop pr in l.Props)
            {
                if (!pr.OnWall || pr.Y != b.Y) continue;
                for (int t = pr.X; t < pr.X + pr.W; t++) if (t >= b.X && t < b.X + b.W) taken[t - b.X] = true;
            }
            for (int t = 0; t < b.W; t++)
            {
                if (taken[t]) continue;
                int e = t;
                while (e < b.W && !taken[e]) e++;
                if (e - t >= 3)
                {
                    int tiles = e - t, seed = Hash(b.X + t, b.Y * 7 + kind.GetHashCode());
                    int pw = tiles >= 5 ? 20 : 14, ph = 8, px = x0 + t * 16 + (tiles * 16 - pw) / 2, py = y0 + 3;
                    if (seed % 3 != 0 || tiles >= 5) WallPicture(p, px, py, pw, ph, seed);
                }
                t = e;
            }
        }

        static void WallPicture(Px p, int x, int y, int w, int h, int seed)
        {
            int frame = new[] { 0x6E4526, 0x2F2A26, 0xC9A24A, 0xE8E4DC }[seed % 4];
            p.RA(x + 2, y + 2, w, h, 0x000000, 46);                                                       // the shadow on the wall
            p.R(x, y, w, h, frame);
            p.R(x, y, w, 1, Tone(frame, 40)); p.R(x, y, 1, h, Tone(frame, 26)); p.R(x, y + h - 1, w, 1, Tone(frame, -40)); p.R(x + w - 1, y, 1, h, Tone(frame, -30));
            p.R(x + 2, y + 2, w - 4, h - 4, 0xF4F1E8);                                                     // the mat
            int ix = x + 3, iy = y + 3, iw = w - 6, ih = h - 6;
            switch ((seed >> 3) % 4)
            {
                case 0: p.R(ix, iy, iw, ih, 0x8EC5E8); p.R(ix, iy + ih - 2, iw, 2, 0x4F9A52); for (int k = 1; k < iw - 1; k += 3) p.P(ix + k, iy + ih - 3 - k % 2, 0x3E8E41); break;      // a landscape
                case 1: p.R(ix, iy, iw, ih, 0xF0956E); p.R(ix, iy + ih - 2, iw, 2, 0x3A2750); p.R(ix + iw / 2 - 1, iy + 1, 3, 2, 0xFFE9A0); break;                                      // a sunset
                case 2: for (int k = 0; k < iw; k += 2) p.R(ix + k, iy, 2, ih, k % 4 == 0 ? 0x3E6AA8 : 0xE8B04A); break;                                                                // stripes
                default: p.R(ix, iy, iw, ih, 0x2F5D7A); p.R(ix + 1, iy + 1, iw - 2, 1, 0x6FA8C4); p.P(ix + iw - 2, iy + ih - 1, 0xE8B04A); break;                                       // a night sea
            }
            p.R(ix, iy, iw, 1, Tone(0x8EC5E8, -60) & 0xFFFFFF); p.RA(ix, iy, iw, 1, 0x000000, 70);       // the mat's edge casts a thin shade on the picture
        }

        static void BackWall(Px p, Layout l, TileRect b, OfficeState office)
        {
            Room room = l.RoomAt(b.X, b.Y);
            int x0 = X(b.X), y0 = Y(b.Y), w = b.W * 16;
            string style = office.WallFor(room.Kind);
            if (style == null && UpperWall(p, room.Kind, x0, y0, w)) { UpperWallRelief(p, x0, y0, w); p.R(x0, y0 + 15, w, 1, 0x3A2E26); WallFootShadow(p, x0, y0 + 16, w); WallPictures(p, l, b, x0, y0, w, room.Kind); return; }
            OfficeWall(p, x0, y0, w, style ?? "hall");
            p.R(x0, y0 + 15, w, 1, 0x3A2E26);
            WallFootShadow(p, x0, y0 + 16, w);
            if (style != "neon") WallPictures(p, l, b, x0, y0, w, room.Kind);
        }

        /// <summary>The walls as sets of tile edges (key (x << 8) | y: a horizontal edge from (x,y) to (x+1,y); a vertical one from (x,y) to (x,y+1)) and as runs of them: (fixed, from, to).</summary>
        static void WallRuns(Layout l, out HashSet<int> h, out HashSet<int> v, out List<int[]> hRuns, out List<int[]> vRuns)
        {
            h = new HashSet<int>(); v = new HashSet<int>();
            foreach (Wall wall in l.Walls)
            {
                if (l.Level == 0 && wall.Horizontal && wall.Y1 == 7 && wall.X1 == 18 && wall.X2 == 24) continue;   // the cabin fronts are the cabins' own panels
                if (wall.Horizontal) for (int x = wall.X1; x < wall.X2; x++) h.Add((x << 8) | wall.Y1);
                else for (int y = wall.Y1; y < wall.Y2; y++) v.Add((wall.X1 << 8) | y);
            }
            hRuns = new List<int[]>(); vRuns = new List<int[]>();
            for (int y = 0; y <= FloorPlan.Rows; y++)
                for (int x = 0; x < FloorPlan.Cols; x++)
                {
                    if (!h.Contains((x << 8) | y)) continue;
                    int xe = x;
                    while (h.Contains(((xe + 1) << 8) | y)) xe++;
                    hRuns.Add(new[] { y, x, xe + 1 });
                    x = xe;
                }
            for (int x = 0; x <= FloorPlan.Cols; x++)
                for (int y = 0; y < FloorPlan.Rows; y++)
                {
                    if (!v.Contains((x << 8) | y)) continue;
                    int ye = y;
                    while (v.Contains((x << 8) | (ye + 1))) ye++;
                    vRuns.Add(new[] { x, y, ye + 1 });
                    y = ye;
                }
        }

        /// <summary>The shadow the thin walls throw on the floor: below a horizontal wall and to the right of a vertical one, three pixels fading.</summary>
        static void WallShadows(Px p, Layout l)
        {
            HashSet<int> h, v; List<int[]> hRuns, vRuns;
            WallRuns(l, out h, out v, out hRuns, out vRuns);
            foreach (int[] r in hRuns)
                if (r[0] < FloorPlan.Rows) for (int k = 0; k < 3; k++) p.RA(X(r[1]) - 2, Y(r[0]) + 2 + k, (r[2] - r[1]) * 16 + 4, 1, 0x000000, 56 - k * 20);
            foreach (int[] r in vRuns)
                if (r[0] < FloorPlan.Cols) for (int k = 0; k < 3; k++) p.RA(X(r[0]) + 2 + k, Y(r[1]) - 2, 1, Y(r[2]) - Y(r[1]) + 4, 0x000000, 46 - k * 16);
        }

        /// <summary>
        /// The thin walls, drawn as long bars that join: one body colour, a lit edge on top and on the left, a shaded edge below and on the
        /// right, and at a corner or a T the edges stop where the other wall begins, so the joint looks like one piece. A wall runs on
        /// across a doorway (the door is drawn under it, like a lintel).
        /// </summary>
        static void Walls(Px p, Layout l)
        {
            const int body = 0x4A3B33, light = 0x6B5848, dark = 0x2E2420;
            HashSet<int> h, v;
            List<int[]> hRuns, vRuns;
            WallRuns(l, out h, out v, out hRuns, out vRuns);
            foreach (int[] r in hRuns) p.R(X(r[1]) - 2, Y(r[0]) - 2, (r[2] - r[1]) * 16 + 4, 4, body);
            foreach (int[] r in vRuns) p.R(X(r[0]) - 2, Y(r[1]) - 2, 4, Y(r[2]) - Y(r[1]) + 4, body);
            // the lit and shaded edges, left out where another wall crosses or ends
            foreach (int[] r in hRuns)
            {
                int y = r[0];
                for (int px = X(r[1]) - 2; px < X(r[2]) + 2; px++)
                {
                    bool joined = false;
                    for (int vx = r[1]; vx <= r[2] && !joined; vx++)
                        if (px >= X(vx) - 2 && px < X(vx) + 2 && (v.Contains((vx << 8) | (y - 1)) || v.Contains((vx << 8) | y))) joined = true;
                    if (joined) continue;
                    p.P(px, Y(y) - 2, light);
                    p.P(px, Y(y) + 1, dark);
                }
            }
            foreach (int[] r in vRuns)
            {
                int x = r[0];
                for (int py = Y(r[1]) - 2; py < Y(r[2]) + 2; py++)
                {
                    bool joined = false;
                    for (int vy = r[1]; vy <= r[2] && !joined; vy++)
                        if (py >= Y(vy) - 2 && py < Y(vy) + 2 && (h.Contains(((x - 1) << 8) | vy) || h.Contains((x << 8) | vy))) joined = true;
                    if (joined) continue;
                    p.P(X(x) - 2, py, light);
                    p.P(X(x) + 1, py, dark);
                }
            }
        }

        /// <summary>
        /// A toilet cabin seen from outside: a ceiling over it (so the inside is never shown), a plain front with the door on
        /// the right tile. Nothing is written on the cabins.
        /// </summary>
        static void Cabin(Px p, TileRect t)
        {
            int x = X(t.X), y = Y(t.Y);
            p.R(x, y, 32, 14, 0xC6CDD5);                              // the ceiling: panels with a lit edge
            p.R(x, y, 32, 1, 0xE9EDF1);
            p.R(x + 15, y + 1, 1, 13, 0xAAB3BD);
            p.R(x, y + 7, 32, 1, 0xB4BCC6);
            p.R(x + 4, y + 3, 8, 3, 0x9AA4AF);                        // a vent grille in each half
            for (int i = 3; i < 6; i += 1) p.R(x + 4, y + i, 8, 1, i == 4 ? 0x7E8995 : 0x9AA4AF);
            p.R(x + 20, y + 9, 8, 3, 0x9AA4AF);
            for (int i = 9; i < 12; i += 1) p.R(x + 20, y + i, 8, 1, i == 10 ? 0x7E8995 : 0x9AA4AF);
            p.R(x, y + 14, 32, 3, 0x8C97A6);                          // the edge of the roof over the front
            p.R(x, y + 14, 32, 1, 0xA9B3C0);
            p.R(x, y + 16, 32, 1, 0x5E6876);
            p.R(x, y + 17, 32, 15, 0xDADFE4);                         // the front
            p.R(x, y + 17, 32, 1, 0xF2F5F7);
            p.R(x, y + 27, 32, 5, 0xB6BEC7);
            p.R(x + 18, y + 19, 12, 12, 0x6E4526);                    // the door, on the right tile
            p.R(x + 19, y + 20, 10, 11, 0xA07B52);
            for (int i = 22; i < 28; i += 2) p.R(x + 21, y + i, 6, 1, 0x8A6542);
            p.R(x + 20, y + 26, 2, 2, 0xE0C060);
        }

        // ---------- windows (the street outside is drawn by FloorAnim; this is the fixed daytime picture) ----------

        static void DrawWindow(Px p, Prop pr, int px, int py)
        {
            int w = pr.W * 16;
            int frame = pr.Variant == 0 ? 0x6A4A2B : 0xE8E4DC;
            p.R(px + 2, py + 1, w - 4, 13, frame);
            p.R(px + 2, py + 1, w - 4, 1, Tone(frame, 28)); p.R(px + 2, py + 1, 1, 13, Tone(frame, 18)); p.R(px + w - 3, py + 2, 1, 12, Tone(frame, -34));        // the casing: lit on top and left, in shade on the right
            for (int gx = 0; gx < w - 6; gx++)
                for (int gy = 0; gy < 11; gy++) p.P(px + 3 + gx, py + 2 + gy, Outdoor.Pixel(px + 3 + gx, gy, 1.0, 0.0));
            p.R(px + w / 2 - 1, py + 2, 1, 11, frame);
            p.RA(px + 5, py + 3, 1, 4, 0xFFFFFF, 90);
            p.RA(px + 6, py + 4, 1, 3, 0xFFFFFF, 60);
            int sill = pr.Variant == 0 ? 0x8A6641 : 0xF4F1E8;
            p.R(px + 1, py + 13, w - 2, 2, sill);
            p.R(px + 1, py + 13, w - 2, 1, Tone(sill, 26)); p.R(px + 1, py + 14, w - 2, 1, Tone(sill, -30));                    // the sill stands out of the wall: a lit top, a shaded edge
            p.RA(px + 2, py + 15, w - 2, 1, 0x000000, 58);                                                                         // and throws a shadow on the wall
        }
    }
}
