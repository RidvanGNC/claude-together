// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ClaudeTogether
{
    // The blocks of flats of the city (building kind 1).
    static partial class WorldArt
    {
        static void Flats(Iso g, CityBuilding b, double H)
        {
            Ramp wall = WallRamp(b.Wall);
            Walls(g, b, H, wall, TexFor(wall), 4, 4);
            for (int f = 0; f < b.Floors; f++)
            {
                WindowsRow(g, b, true, f, 4, 10, 11, 6, false);
                WindowsRow(g, b, false, f, 4, 10, 11, 6, false);
                if (f > 0 && f % 2 == 1)                                                      // balconies under some windows
                {
                    int xW = g.X(b.I0, b.J0 + b.D), yW = g.Y(b.I0, b.J0 + b.D, 0);
                    for (int k = 0; k < 4; k++)
                    {
                        int c0 = (int)Math.Round(b.W * Iso.HW * (k + 0.5) / 4) - 8;
                        for (int c = 0; c < 16; c++) { g.P.R(xW + c0 + c, yW + (c0 + c) / 2 - (int)(f * b.FloorH + 4), 1, 2, C(Ramp.Concrete, 3)); g.P.R(xW + c0 + c, yW + (c0 + c) / 2 - (int)(f * b.FloorH + 3) + 2, 1, 1, C(Ramp.Steel, 1)); }
                    }
                }
            }
            DoorOnL(g, b, 14, 18, Ramp.Steel, true);
            Awning(g, b, (int)Math.Round((b.DoorI - b.I0) * Iso.HW) - 11, 22, 21, 4, Ramp.Blue, Ramp.White);
            FlatRoof(g, b, H, wall, true);
            Antenna(g, b.I0 + 0.5, b.J0 + 2.2, H, 26);
        }
    }
}
