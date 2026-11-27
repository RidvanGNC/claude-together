// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Drawing;

namespace ClaudeTogether
{
    static partial class FloorNpc
    {
        static readonly int[] SuitTops = { 0xF0626A, 0x3FB0A4, 0xFFC93C, 0x5AA9E6, 0xB36BD0, 0xFF8A4C, 0xF4F0E0, 0x7BC96F };
        static readonly int[] SuitShorts = { 0x1E5AA8, 0xD94A3A, 0x2A8F6A, 0xF2B632, 0x7A3FA0, 0x2F3A55, 0xE0617A };

        /// <summary>The look of somebody on the beach: swimwear in bright colours, bare feet; the same big head and round belly as everybody.</summary>
        static Look BeachLook(int style)
        {
            Look c = LookOf(style);
            c.Shirt = SuitTops[(style >> 4) % SuitTops.Length];
            c.ShirtDark = Darker(c.Shirt, 0.8);
            c.Pants = SuitShorts[(style >> 9) % SuitShorts.Length];
            c.Shoes = c.Skin;
            return c;
        }

        static Look Shifted(Look c)
        {
            c.Skin = Pal.Shift(c.Skin); c.Hair = Pal.Shift(c.Hair); c.Shirt = Pal.Shift(c.Shirt); c.ShirtDark = Pal.Shift(c.ShirtDark); c.Pants = Pal.Shift(c.Pants); c.Shoes = Pal.Shift(c.Shoes);
            return c;
        }

        /// <summary>Somebody on the beach, standing or walking (adult or child). (fx, fy) is the middle of the feet.</summary>
        public static void DrawBeacher(Px p, int style, bool kid, int fx, int fy, Facing face, int step)
        {
            Look c = Shifted(BeachLook(style));
            p.RA(fx - 4, fy - 2, 9, 3, 0x000000, 50);
            if (!kid)
            {
                Standing(p, c, fx, fy, face, step, Pose.Stand, 0);
                int top = fy - 8 - ((step == 1 || step == 3) ? 1 : 0);
                if (((style >> 13) & 3) == 0)                                             // a sun hat on some
                {
                    int hat = Pal.Shift(0xE8D08A);
                    p.R(fx - 5, top - 6, 10, 1, hat); p.R(fx - 3, top - 8, 6, 2, hat); p.R(fx - 3, top - 7, 6, 1, Pal.Shift(0xD9534F));
                }
                return;
            }
            Child(p, c, fx, fy, face, step);
        }

        /// <summary>A child standing or walking: shorter, a head as big as the body.</summary>
        static void Child(Px p, Look c, int fx, int fy, Facing face, int step)
        {
            int bob = (step == 1 || step == 3) ? 1 : 0, t = fy - 6 - bob;
            bool fb = face == Facing.Down || face == Facing.Up;
            if (fb)
            {
                int l = step == 1 ? 1 : 0, r = step == 3 ? 1 : 0;
                p.R(fx - 2, fy - 2 - l, 2, 2, c.Pants); p.R(fx + 1, fy - 2 - r, 2, 2, c.Pants);
                p.R(fx - 3, t, 7, 4, c.Shirt); p.R(fx - 3, t + 3, 7, 1, c.ShirtDark);
                p.R(fx - 4, t + 1 + (step == 1 ? 1 : 0), 1, 3, c.Skin); p.R(fx + 4, t + 1 + (step == 3 ? 1 : 0), 1, 3, c.Skin);
                p.R(fx - 3, t - 5, 7, 5, c.Skin); p.R(fx - 3, t - 5, 7, 2, c.Hair);
                if (face == Facing.Down) { p.P(fx - 1, t - 2, 0x20232C); p.P(fx + 2, t - 2, 0x20232C); }
            }
            else
            {
                int dir = face == Facing.Right ? 1 : -1, s1 = step == 1 ? -1 : (step == 3 ? 1 : 0);
                p.R(fx - 2 + s1, fy - 2, 2, 2, c.Pants); p.R(fx - s1, fy - 2, 2, 2, c.Pants);
                p.R(fx - 2, t, 5, 4, c.Shirt); p.R(fx - 2, t + 3, 5, 1, c.ShirtDark);
                p.R(fx - 3 + (dir > 0 ? 3 : 0), t + 1, 2, 3, c.Skin);
                p.R(fx - 3, t - 5, 6, 5, c.Skin); p.R(fx - 3, t - 5, 6, 2, c.Hair);
                p.P(dir > 0 ? fx + 1 : fx - 2, t - 2, 0x20232C);
            }
        }

        /// <summary>A child sitting in the sand and building a castle: legs out in front, a bucket beside it, arms moving as it digs.</summary>
        public static void DrawBuilder(Px p, int style, int fx, int fy, long ms)
        {
            Look c = Shifted(BeachLook(style));
            p.RA(fx - 6, fy - 2, 13, 4, 0x000000, 40);
            int dig = (int)((ms / 260) % 2);
            p.R(fx - 5, fy - 3, 5, 2, c.Pants); p.R(fx - 5, fy - 1, 3, 1, c.Skin);        // the legs, out in front
            p.R(fx - 1, fy - 6, 5, 4, c.Shirt); p.R(fx - 1, fy - 3, 5, 1, c.ShirtDark);
            p.R(fx + 3, fy - 5 + dig, 3, 2, c.Skin);                                       // an arm in the sand
            p.R(fx - 1, fy - 11, 6, 5, c.Skin); p.R(fx - 1, fy - 11, 6, 2, c.Hair);
            p.P(fx + 3, fy - 8, 0x20232C);
            int bk = Pal.Shift(0xE8603A);
            p.R(fx + 7, fy - 3, 3, 3, bk); p.R(fx + 7, fy - 4, 3, 1, Pal.Shift(0xF2C14E)); p.P(fx + 8, fy - 5, Pal.Shift(0xB0B0B0));   // the pail
        }

        /// <summary>Swimming: only the head and the arms are above the water, the arms take turns; a ripple round it.</summary>
        public static void DrawSwimmer(Px p, int style, bool kid, int fx, int fy, long ms, double phase, double dirI, double dirJ)
        {
            Look c = Shifted(BeachLook(style));
            int bob = (int)Math.Round(Math.Sin(ms / 420.0 + phase));
            int w = (int)((ms / 320 + (int)(phase * 3)) % 4);
            int sea = Pal.C(Ramp.Sea, 3), foam = Pal.Shift(0xE6F6F8);
            int sz = kid ? 4 : 5;
            // the body under the water: a pale shape
            p.RA(fx - 5, fy - 1, 11, 4, Pal.C(Ramp.Sea, 0), 90);
            p.R(fx - sz / 2 - 1, fy - 5 + bob, sz + 2, 3, c.Shirt);                       // the shoulders
            p.R(fx - sz / 2, fy - 5 - sz + bob, sz, sz, c.Skin);                           // the head
            p.R(fx - sz / 2, fy - 5 - sz + bob, sz, 2, c.Hair);
            if (((style >> 15) & 3) == 0) p.R(fx - sz / 2, fy - 5 - sz + bob, sz, 3, Pal.C(Ramp.Red, 2));   // a swimming cap
            // the arms: one stretched ahead, one coming back
            int ax = (w < 2 ? 1 : -1);
            p.R(fx + ax * (sz / 2 + 2), fy - 5 + bob - (w % 2), 2, 1, c.Skin);
            p.R(fx - ax * (sz / 2 + 2), fy - 4 + bob + (w % 2), 2, 1, c.Skin);
            // water over the lower part and a ripple
            p.RA(fx - 6, fy - 3, 13, 3, sea, 150);
            double u = (ms / 900.0 + phase) % 1.0;
            int rw = 6 + (int)(u * 6), rh = 2 + (int)(u * 3);
            p.RA(fx - rw, fy - rh / 2 + 1, rw * 2, 1, foam, (int)(150 * (1 - u)));
            p.RA(fx - rw + 2, fy + rh / 2 + 1, rw * 2 - 4, 1, foam, (int)(110 * (1 - u)));
        }

        /// <summary>Somebody lying on a lounger or a towel, along i or along j (the head to the north-east or north-west), or sitting up. (fx, fy) is the middle of the body.</summary>
        public static void DrawLying(Px p, int style, bool kid, int fx, int fy, bool alongJ, bool sitUp, long ms)
        {
            Look c = Shifted(BeachLook(style));
            int len = kid ? 11 : 14;
            int hx = alongJ ? 1 : -1;                                                      // which way the head is: along j the head is up and to the right, along i up and to the left
            Func<int, Point> at = delegate(int u)                                          // u from the head (0) to the feet (len)
            {
                int x = fx + hx * (len / 2 - u), y = fy - len / 4 + u / 2;
                return new Point(x, y);
            };
            p.RA(fx - 9, fy - 1, 18, 5, 0x000000, 34);
            bool glasses = ((style >> 12) & 1) == 0;
            for (int u = len; u >= 0; u--)
            {
                Point q = at(u);
                int part = u < 3 ? 0 : (u < 8 ? 1 : (u < 10 ? 2 : 3));                     // head, chest, shorts, legs
                if (kid) part = u < 3 ? 0 : (u < 6 ? 1 : (u < 8 ? 2 : 3));
                int rgb = part == 0 ? c.Skin : (part == 1 ? c.Shirt : (part == 2 ? c.Pants : c.Skin));
                int h = part == 0 ? 4 : 3;
                int lift = sitUp && part <= 1 ? 3 : 0;
                p.R(q.X, q.Y - h - lift, 1, h, rgb);
                if (part == 1) p.P(q.X, q.Y - h - lift, Pal.Light(rgb, 0.18));
                if (part == 0) p.P(q.X, q.Y - h - lift, c.Hair);
                if (part == 3) p.P(q.X, q.Y - 1, Darker(c.Skin, 0.86));
            }
            Point hd = at(1);
            if (glasses) p.P(hd.X - hx, hd.Y - 3 - (sitUp ? 3 : 0), 0x20232C);
            if (sitUp) { Point sh = at(4); p.R(sh.X, sh.Y - 3, 1, 3, c.Shirt); }           // the back, held up
        }
    }
}
