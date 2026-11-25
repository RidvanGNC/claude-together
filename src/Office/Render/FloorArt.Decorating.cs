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
    // The art of the office: decorating helpers and the pictures for the panel.
    static partial class FloorArt
    {
        // ---------- decorating ----------

        /// <summary>
        /// Helps the player while decorating: dots at the tile corners of the office floor, red stripes where nothing may
        /// stand (in front of the doors) and grey stripes on the last row, which stays empty.
        /// </summary>
        public static void DrawEditOverlay(Px p, Layout l)
        {
            for (int ty = 0; ty < FloorPlan.Rows; ty++)
                for (int tx = 0; tx < FloorPlan.Cols; tx++)
                {
                    Room room = l.RoomAt(tx, ty);
                    if (room == null || OfficeStyles.RoomIndex(room.Kind) < 0) continue;      // a toilet cabin is not decorated
                    bool back = false;
                    foreach (TileRect b in l.BackRows) if (b.Contains(tx, ty)) back = true;
                    foreach (TileRect e in l.LastRows) if (e.Contains(tx, ty)) back = true;
                    if (!back) p.RA(X(tx), Y(ty), 1, 1, 0xFFFFFF, 90);
                }
            foreach (TileRect z in l.KeepClear) Stripes(p, X(z.X), Y(z.Y), z.W * 16, z.H * 16, 0xF25F5C, 28, 85);
            foreach (TileRect last in l.LastRows)
                Stripes(p, X(last.X), Y(last.Y), last.W * 16, Y(last.Y + 1) - Y(last.Y), 0xBFC5CF, 18, 60);
        }

        static void Stripes(Px p, int x0, int y0, int w, int h, int rgb, int fill, int line)
        {
            p.RA(x0, y0, w, h, rgb, fill);
            for (int yy = 0; yy < h; yy += 3) p.RA(x0, y0 + yy, w, 1, rgb, line);
        }

        /// <summary>Draws one catalogue item with its footprint's top left on tile (tx, ty).</summary>
        public static void DrawKindAt(Px p, DecorKind k, int tx, int ty) { DrawKindAt(p, k, tx, ty, 0); }

        public static void DrawKindAt(Px p, DecorKind k, int tx, int ty, int rot)
        {
            Prop pr = new Prop();
            pr.Kind = k.Kind; pr.Variant = k.Variant; pr.W = k.Wid(rot); pr.H = k.Hei(rot); pr.Blocks = k.Blocks; pr.OnWall = k.OnWall; pr.Rot = rot & 1;
            DrawPropAt(p, pr, X(tx), Y(ty));
        }

        // ---------- pictures for the decorating panel ----------

        /// <summary>A small picture of one thing from the catalogue (transparent background; wall items on a strip of wall).</summary>
        public static Bitmap Icon(DecorKind k)
        {
            int w = k.W * 16 + 8, h = k.H * 16 + 20;
            Bitmap bmp = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Px p = new Px(g))
            {
                if (k.OnWall) p.R(0, 0, w, 24, 0xE4D2AC);
                Prop pr = new Prop();
                pr.Kind = k.Kind; pr.Variant = k.Variant; pr.W = k.W; pr.H = k.H; pr.Blocks = k.Blocks; pr.OnWall = k.OnWall;
                DrawPropAt(p, pr, 4, k.OnWall ? 4 : 14);
            }
            return bmp;
        }

        public static Bitmap FloorSwatch(string style)
        {
            Bitmap bmp = new Bitmap(24, 24, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Px p = new Px(g)) OfficeFloor(p, 0, 0, 24, 24, style);
            return bmp;
        }

        public static Bitmap WallSwatch(string style)
        {
            Bitmap bmp = new Bitmap(24, 16, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Px p = new Px(g)) OfficeWall(p, 0, 0, 24, style);
            return bmp;
        }
    }
}
