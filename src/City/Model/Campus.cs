// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>
    /// The school campus: a fenced ground of two by two blocks (the lots -1 and 0 along i and along j), with the walks between them inside it. The school (two blocks wide) stands in the
    /// south half, towards the sea; the sports hall and the cafeteria in the north half, the court and the playground between them. The only way in is in the south fence: the gate for
    /// people and the gate for cars side by side, with the guard between them. Pure rules.
    /// </summary>
    static class Campus
    {
        /// <summary>The campus in tiles: i from I0 up to I1 (not including), j from J0 up to J1 (not including).</summary>
        public const int I0 = -6, I1 = 8, J0 = -6, J1 = 8;
        /// <summary>Where the fence stands: just inside the edges of the campus.</summary>
        public const double FenceNorth = J0 + 0.1, FenceSouth = J1 - 0.1, FenceWest = I0 + 0.1, FenceEast = I1 - 0.1;
        /// <summary>The gate for people and the gate for cars in the south fence (from, to along i) and the guard house between them.</summary>
        public const double PedFrom = 0.0, PedTo = 1.5, CarFrom = 2.5, CarTo = 5.5, GuardI = 1.95;

        public static bool LotIn(int bi, int bj) { return bi >= -1 && bi <= 0 && bj >= -1 && bj <= 0; }

        public static bool Inside(double i, double j) { return i >= I0 && i < I1 && j >= J0 && j < J1; }

        /// <summary>The ground of a tile of the campus.</summary>
        public static Ground GroundAt(int i, int j)
        {
            if (j >= 5 && i >= 5 && i <= 6) return Ground.Parking;                                  // the cars of the teachers
            if (j >= 5 && i >= 3 && i <= 4) return Ground.Slab;                                     // the way in from the gate for cars
            if (i == 0 || i == 1) return Ground.Plaza;                                              // the main path from the gate to the north end
            if (j >= -1 && j <= 0 && i >= -5 && i <= -2) return Ground.Court;
            if (j == 0 && i >= 3 && i <= 6) return Ground.Sand;                                     // the playground
            if (j >= -2 && j <= -1 && i >= 2 && i <= 6) return Ground.Plaza;                        // the terrace of the cafeteria
            if (j >= 5 && j <= 6 && i >= -5 && i <= 2) return Ground.Plaza;                         // the front of the school
            if (j == -1 && i >= -5 && i <= -1) return Ground.Plaza;
            return Ground.Grass;
        }
    }
}
