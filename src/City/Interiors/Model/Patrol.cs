// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>
    /// The rounds of the patrol car, one function of the time of day, so the street and the station agree: it stands before the station, now and then drives off with two
    /// officers and comes back some minutes later.
    /// </summary>
    static class Patrol
    {
        public const double Cycle = 420;                 // seconds from one departure to the next
        public const double Leaves = 240, Gone = 248, Returns = 400, Back = 408;
        public const double Gather = 18;                 // the officers set out for the door this long before it leaves

        /// <summary>Seconds into the round.</summary>
        public static double Phase(double clock) { double t = clock % Cycle; return t < 0 ? t + Cycle : t; }

        /// <summary>How far the car is from its place: 0 standing there, 1 out of sight; in between it is driving.</summary>
        public static double Away(double clock)
        {
            double t = Phase(clock);
            if (t < Leaves || t >= Back) return 0;
            if (t < Gone) return (t - Leaves) / (Gone - Leaves);
            if (t < Returns) return 1;
            return 1 - (t - Returns) / (Back - Returns);
        }

        /// <summary>True while the car drives off or comes back.</summary>
        public static bool Driving(double clock) { double a = Away(clock); return a > 0 && a < 1; }

        /// <summary>True while the two officers are out with the car (or on their way to it).</summary>
        public static bool Out(double clock) { double t = Phase(clock); return t >= Leaves - Gather && t < Back; }
    }
}
