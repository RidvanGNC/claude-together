// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Drawing;

namespace ClaudeTogether
{
    static partial class FloorNpc
    {
        /// <summary>
        /// One of the little workers for the city outside: the same figure as in the office, in the colours of the time of day. kind: 0 a citizen
        /// (the look comes from the style number), 1 a refuse collector in an orange shirt, 2 the cleaner, 3 a guard. (fx, fy) is the middle of the feet.
        /// </summary>
        public static void DrawCitizen(Px p, int style, int kind, int fx, int fy, Facing face, int step)
        {
            Look c = LookOf(style);
            if (kind == 1) { c.Shirt = 0xF08A1E; c.Pants = 0x2A3A52; c.Hair = 0x2B2118; c.Long = false; }
            if (kind == 2) CleanerLook(c);
            if (kind == 3) { c.Shirt = 0x2A3A6A; c.Pants = 0x1E2233; c.Hair = 0x2B2118; c.Long = false; }
            Uniform(c, kind);
            c.ShirtDark = Darker(c.Shirt, 0.78);
            c.Skin = Pal.Shift(c.Skin); c.Hair = Pal.Shift(c.Hair); c.Shirt = Pal.Shift(c.Shirt); c.ShirtDark = Pal.Shift(c.ShirtDark); c.Pants = Pal.Shift(c.Pants); c.Shoes = Pal.Shift(c.Shoes);
            p.RA(fx - 4, fy - 2, 9, 3, 0x000000, 55);
            Standing(p, c, fx, fy, face, step, Pose.Stand, 0);
            int top = fy - 8 - ((step == 1 || step == 3) ? 1 : 0);
            if (kind == 2)                                                           // the cleaner's apron
            {
                int ap = Pal.Shift(0xEFE8D8);
                if (face == Facing.Up || face == Facing.Down) p.R(fx - 3, top + 2, 6, 4, ap); else p.R(fx - 2, top + 2, 4, 4, ap);
            }
            WorkWear(p, kind, fx, top, face);
            if (kind == 1) p.R(fx - 4, top + 3, 8, 1, Pal.Shift(0xF4F0D0));          // the reflective stripe of the vest
            if (kind == 3) { p.R(fx - 4, top - 6, 8, 2, Pal.Shift(0x1C2A55)); p.R(fx - 3, top - 7, 6, 1, Pal.Shift(0x1C2A55)); p.R(fx - 1, top + 2, 2, 1, Pal.Shift(0xFFD24A)); }        // the cap and the badge of a guard
        }
    }
}
