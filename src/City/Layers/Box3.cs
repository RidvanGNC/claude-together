// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>The place a thing takes: along i and j in tiles, in height in pixels (the ground is 0).</summary>
    struct Box3
    {
        public double I0, I1, J0, J1, Z0, Z1;

        public Box3(double i0, double i1, double j0, double j1, double z0, double z1)
        {
            I0 = Math.Min(i0, i1); I1 = Math.Max(i0, i1); J0 = Math.Min(j0, j1); J1 = Math.Max(j0, j1); Z0 = Math.Min(z0, z1); Z1 = Math.Max(z0, z1);
        }

        public static Box3 Around(double i, double j, double halfI, double halfJ, double z0, double z1) { return new Box3(i - halfI, i + halfI, j - halfJ, j + halfJ, z0, z1); }

        /// <summary>The middle of the footprint seen along the camera (i + j).</summary>
        public double Depth { get { return (I0 + I1) / 2 + (J0 + J1) / 2; } }
    }
}
