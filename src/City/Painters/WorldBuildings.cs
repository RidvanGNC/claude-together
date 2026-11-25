// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ClaudeTogether
{
    static partial class WorldArt
    {
        internal static int CacheStep { get { return cacheStep; } }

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
    }
}
