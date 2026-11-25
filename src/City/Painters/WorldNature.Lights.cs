// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ClaudeTogether
{
    // The traffic light poles.
    static partial class WorldArt
    {
        // ---------- traffic lights ----------

        const double LampZ0 = 33.2, LampStep = 3.7;

        /// <summary>
        /// A traffic light on a pole: a square housing with three lamps (red above, yellow, green) on the two faces one can see. The left face shows
        /// the light for the traffic along i, the right face the one for the traffic along j; <paramref name="along"/> and <paramref name="across"/>
        /// say which lamp is lit (0 green, 1 yellow, 2 red).
        /// </summary>
        static Sprite MakeLightPole(int along, int across)
        {
            RayScene s = new RayScene();
            RMat dark = RMat.Of(Ramp.Dark, 2);
            s.Shadow(1, 1, 5, 4);
            s.Frustum(RMat.Of(Ramp.Concrete), 'z', 0, 0, 0, 2.2, 2.4, 1.6, 6);
            s.Frustum(dark, 'z', 0, 0, 2, 31.5, 0.9, 0.75, 6);
            s.Box(RMat.Of(Ramp.Dark, 1), -1.9, 1.9, -1.9, 1.9, 31.5, 45.5);
            int[] lampRaw = { Pal.NeonGreen, Pal.NeonYellow, Pal.NeonRed };
            int[] deadRaw = { 0x1C4A32, 0x4A4018, 0x4A1C1C };
            for (int face = 0; face < 2; face++)
            {
                int state = face == 0 ? along : across;
                for (int k = 0; k < 3; k++)                                       // k = 0 red (top), 1 yellow, 2 green
                {
                    int lamp = 2 - k;
                    double zc = 42.4 - k * LampStep;
                    RMat m = state == lamp ? RMat.Lamp(lampRaw[lamp]) : RMat.Fix(deadRaw[lamp]);
                    if (face == 0) { s.Sphere(m, 0, 1.7, zc, 1.25); s.Box(dark, -1.5, 1.5, 1.6, 3.0, zc + 1.0, zc + 1.5); }
                    else { s.Sphere(m, 1.7, 0, zc, 1.25); s.Box(dark, 1.6, 3.0, -1.5, 1.5, zc + 1.0, zc + 1.5); }
                }
            }
            return s.Render(true);
        }

        /// <summary>Where a lamp of a traffic light is on its sprite (for the glow at night): face 0 or 1, k = 0 red, 1 yellow, 2 green.</summary>
        static Point LampSpot(Sprite sp, int face, int k)
        {
            double zc = 42.4 - k * LampStep, i = face == 0 ? 0 : 1.7, j = face == 0 ? 1.7 : 0;
            return new Point(sp.Ax + (int)Math.Round(i - j), sp.Ay + (int)Math.Round((i + j) * 0.5 - zc));
        }
    }
}
