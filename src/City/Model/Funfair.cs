// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>
    /// The funfair: its own fenced ground of three by two blocks (the lots -4 to -2 along i, -1 and 0 along j) west of the campus, with the walks between them inside it. A gate with
    /// ticket booths on each of its four sides, two broad paths that cross in the middle, and the rides in the four quarters between them. Pure rules.
    /// </summary>
    static class Funfair
    {
        /// <summary>The ground in tiles: i from I0 up to I1 (not including), j from J0 up to J1 (not including).</summary>
        public const int I0 = -33, I1 = -10, J0 = -6, J1 = 8;
        public const double FenceNorth = J0 + 0.1, FenceSouth = J1 - 0.1, FenceWest = I0 + 0.1, FenceEast = I1 - 0.1;
        /// <summary>The middle of the gates along i (north and south) and along j (west and east), and half the width of the opening.</summary>
        public const double GateI = -21.5, GateJ = 1.0, GateHalf = 1.5;

        public static bool LotIn(int bi, int bj) { return bi >= -4 && bi <= -2 && bj >= -1 && bj <= 0; }

        public static bool Inside(double i, double j) { return i >= I0 && i < I1 && j >= J0 && j < J1; }

        public static Ground GroundAt(int i, int j)
        {
            if (i == -23 || i == -22 || j == 0 || j == 1) return Ground.Plaza;                      // the two paths from gate to gate
            if (i == I0 || i == I1 - 1 || j == J0 || j == J1 - 1) return Ground.Grass;               // a green strip along the fence
            return ((i + j) & 1) == 0 ? Ground.Path : Ground.Sidewalk;
        }
    }
}
