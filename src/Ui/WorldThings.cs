// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    /// <summary>The parts the garbage truck is still built from (the cars and everything else are sprites, see WorldCars.cs and WorldNature.cs).</summary>
    static partial class WorldArt
    {
        // ---------- vehicles ----------

        sealed class VCar
        {
            public Iso G;
            public double Ci, Cj, L, W;
            public int Axis, Dir;

            /// <summary>A place on the vehicle (u forward along its way, v across to the side we see, z up) as a pixel of the picture.</summary>
            public Point S(double u, double v, double z)
            {
                double along = Dir * (u - L / 2), across = v - W / 2;
                double i = Axis == 0 ? Ci + along : Ci + across, j = Axis == 0 ? Cj + across : Cj + along;
                return G.Pt(i, j, z);
            }

            public void Quad(int rgb, double[][] pts)
            {
                Point[] q = new Point[pts.Length];
                for (int k = 0; k < pts.Length; k++) q[k] = S(pts[k][0], pts[k][1], pts[k][2]);
                G.Poly(rgb, q);
            }

            public double UVis { get { return Dir > 0 ? L : 0; } }          // the end of the vehicle one can see
            public int SideTone { get { return Axis == 0 ? 2 : 1; } }
            public int EndTone { get { return Axis == 0 ? 1 : 2; } }

            /// <summary>A box: the side and the end one can see, and the top.</summary>
            public void Box(double u0, double u1, double v0, double v1, double z0, double z1, Ramp r)
            {
                double ue = Dir > 0 ? u1 : u0;
                Quad(C(r, SideTone), new[] { new[] { u0, v1, z0 }, new[] { u1, v1, z0 }, new[] { u1, v1, z1 }, new[] { u0, v1, z1 } });
                Quad(C(r, EndTone), new[] { new[] { ue, v0, z0 }, new[] { ue, v1, z0 }, new[] { ue, v1, z1 }, new[] { ue, v0, z1 } });
                Quad(C(r, 3), new[] { new[] { u0, v0, z1 }, new[] { u1, v0, z1 }, new[] { u1, v1, z1 }, new[] { u0, v1, z1 } });
            }
        }

    }
}
