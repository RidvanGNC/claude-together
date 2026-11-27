// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Drawing;

namespace ClaudeTogether
{
    static partial class FloorNpc
    {
        /// <summary>The clothes of people at work indoors: 4 staff in a blue shirt, 5 a manager in a dark suit.</summary>
        static void Uniform(Look c, int kind)
        {
            if (kind == 4) { c.Shirt = 0x2E6AAE; c.Pants = 0x2A2F44; }
            if (kind == 5) { c.Shirt = 0x2C303C; c.Pants = 0x22252E; c.Long = false; }
        }

        /// <summary>Somebody who sits (on a chair or a bench), their seat at (fx, fy). Facing up one sees the back; the chair draws its own back before or after.</summary>
        public static void DrawSeated(Px p, int style, int kind, int fx, int fy, Facing face, long ms)
        {
            Look c = LookOf(style);
            if (kind == 3) { c.Shirt = 0x2A3A6A; c.Pants = 0x1E2233; c.Hair = 0x2B2118; c.Long = false; }
            Uniform(c, kind);
            c.ShirtDark = Darker(c.Shirt, 0.78);
            c.Skin = Pal.Shift(c.Skin); c.Hair = Pal.Shift(c.Hair); c.Shirt = Pal.Shift(c.Shirt); c.ShirtDark = Pal.Shift(c.ShirtDark); c.Pants = Pal.Shift(c.Pants); c.Shoes = Pal.Shift(c.Shoes);
            int top = fy - 7;                                                   // the top of the body
            if (face == Facing.Up || face == Facing.Down)
            {
                p.R(fx - 4, top, 8, 6, c.Shirt); p.R(fx - 4, top + 5, 8, 1, c.ShirtDark);
                bool tap = face == Facing.Down && (ms / 600 + style) % 7 == 0;      // a hand moving on the desk now and then
                p.R(fx - 5, top + 1, 1, 4, c.ShirtDark); p.R(fx + 4, top + 1 - (tap ? 1 : 0), 1, 4, c.ShirtDark);
                if (face == Facing.Down) { p.R(fx - 3, top + 6, 6, 2, c.Pants); HeadFront(p, c, fx, top - 6); p.P(fx - 5, top + 5, c.Skin); p.P(fx + 4, top + 5 - (tap ? 1 : 0), c.Skin); }
                else HeadBack(p, c, fx, top - 6);
                if (kind == 5 && face == Facing.Down) { p.R(fx - 1, top, 2, 1, Pal.Shift(0xF4F4F0)); p.R(fx, top + 1, 1, 4, Pal.Shift(0xC0383E)); }
            }
            else
            {
                int dir = face == Facing.Right ? 1 : -1;
                p.R(fx - 3, top, 6, 6, c.Shirt); p.R(fx - 3, top + 5, 6, 1, c.ShirtDark);
                p.R(dir > 0 ? fx : fx - 5, top + 5, 5, 2, c.Pants);
                p.R(fx - 1 + dir, top + 1, 2, 4, c.ShirtDark);
                HeadSide(p, c, fx, top - 6, dir);
            }
        }
    }
}
