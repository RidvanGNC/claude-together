// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>
    /// The shopping mall: one closed building of four floors that fills two by two blocks east of the library street (the lots 3 and 4 along i, -1 and 0 along j), the walks between
    /// them under its roof, up to the pavement of the tram street. Pure rules.
    /// </summary>
    static class Mall
    {
        /// <summary>The ground of the mall in tiles: i from I0 up to I1 (not including), j from J0 up to J1 (not including).</summary>
        public const int I0 = 30, I1 = 43, J0 = -6, J1 = 8;
        /// <summary>Where the building stands.</summary>
        public const double BuildI0 = 30.3, BuildJ0 = -5.6, BuildW = 12.4, BuildD = 13.2;
        public const int Floors = 4;
        public const double FloorH = 14;

        public static bool LotIn(int bi, int bj) { return bi >= 3 && bi <= 4 && bj >= -1 && bj <= 0; }

        public static bool Inside(double i, double j) { return i >= I0 && i < I1 && j >= J0 && j < J1; }
    }
}
