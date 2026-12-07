// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ClaudeTogether
{
    // The houses of the city (building kind 0).
    static partial class WorldArt
    {
        static void House(Iso g, CityBuilding b, double H)
        {
            Ramp wall = WallRamp(b.Wall);
            Walls(g, b, H, wall, TexFor(wall));
            Ramp roof = b.Roof == 0x4A4658 || b.Roof == 0x56506A ? Ramp.Slate : (b.Roof == 0x3F6B6B ? Ramp.Green : (b.Roof == 0x6B4A3A ? Ramp.Wood : Ramp.Terra));
            bool shutters = b.Seed % 3 == 0;
            for (int f = 0; f < b.Floors; f++)
            {
                for (int k = 0; k < 3; k++)
                {
                    if (f == 0 && k == 1) continue;
                    int c0 = (int)Math.Round(b.W * Iso.HW * (k * 2 + 1) / 6.0) - 5;
                    Window(g, b, true, c0, 10, (int)(f * b.FloorH + 8), 12, b.Seed + k + f * 3, shutters, false);
                }
                for (int k = 0; k < 2; k++) Window(g, b, false, (int)Math.Round(b.D * Iso.HW * (k * 2 + 1) / 4.0) - 5, 10, (int)(f * b.FloorH + 8), 12, b.Seed + 20 + k + f * 3, shutters, false);
            }
            DoorOnL(g, b, 11, 18, b.Seed % 2 == 0 ? Ramp.Wood : Ramp.Red, false);
            // a lamp by the door, flower boxes under the upper windows
            int fx = g.X(b.I0 + 0.15, b.J0 + b.D), fy = g.Y(b.I0 + 0.15, b.J0 + b.D, 0);
            for (int k = 0; k < 8; k++) g.P.R(fx - 1 + k, fy + k / 2 - (int)b.FloorH - 3, 1, 3, C(Ramp.Wood, 2));
            for (int k = 0; k < 7; k++) g.P.P(fx + k, fy + k / 2 - (int)b.FloorH - 4, k % 2 == 0 ? C(Ramp.Red, 3) : C(Ramp.Yellow, 3));
            GableRoof(g, b, H, roof, (int)(b.D * 9) + 2, b.RidgeAlongI);
        }
    }
}
