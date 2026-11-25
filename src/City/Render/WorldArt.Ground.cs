// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;

namespace ClaudeTogether
{
    // Helpers for painting a ground tile.
    static partial class WorldArt
    {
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
    }
}
