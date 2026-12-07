// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>One ferry at a moment.</summary>
    struct Ferry
    {
        public bool Visible, Moored;
        public double I, J;                            // its middle; its bow points towards -j, the quay
        public double Speed;                           // tiles a second, for the wake
        public double Ropes, Gangway;                  // 0 not there .. 1 made fast, or laid across
        public int Line;                               // which of the made-up lines it serves
    }

    /// <summary>
    /// The ferry of the pier (docs/rework/10, phase 17), a pure function of the seconds of the day. Every <see cref="Period"/> seconds one boat comes in from the south, slows, lies
    /// along the west side of the pier, makes fast, lays the gangway, lets its passengers off and the waiting ones on, takes the gangway in and backs out to sea. It lies on the far
    /// side of the pier from the viewer, so the people on the pier are never hidden by it. One boat is gone before the next one shows.
    /// </summary>
    static class FerryShow
    {
        public const double Period = 120, Long = 11.0, Beam = 3.0;
        public const double BerthI = 11.0, StopJ = 47.6;
        public const double From = 124;
        public const double Arrive = 30, RopesDone = 33, GangwayDown = 36, OffEnd = 56, BoardEnd = 84, GangwayUp = 87, Leave = 90, Gone = 28;
        public const int Lines = 4;
        public static readonly string[] Places = { "THE ISLANDS", "FAR SHORE", "BEACON POINT", "PLANE TREE BAY" };

        static double Mod(double a, double m) { double r = a % m; return r < 0 ? r + m : r; }
        static long Index(long n) { long day = (long)(86400 / Period); return ((n % day) + day) % day; }

        /// <summary>Boats run from six in the morning to half past eleven at night.</summary>
        public static bool Runs(long n)
        {
            double hour = Index(n) * Period / 3600.0;
            return hour >= 6.0 && hour < 23.5;
        }

        public static int LineOf(long n) { return (int)(Index(n) % Lines); }

        public static Ferry At(long n, double seconds)
        {
            Ferry f = new Ferry();
            f.Line = LineOf(n);
            if (!Runs(n)) return f;
            double t = seconds - n * Period;
            if (t < 0 || t >= Leave + Gone) return f;
            f.Visible = true;
            f.I = BerthI;
            double d = From - StopJ;
            if (t < Arrive)
            {
                // slowing evenly to a stand at the pier
                double u = 1 - t / Arrive;
                f.J = StopJ + d * u * u;
                f.Speed = 2 * d * u / Arrive;
            }
            else if (t < Leave) { f.J = StopJ; f.Moored = true; }
            else
            {
                double u = (t - Leave) / Gone;
                f.J = StopJ + d * u * u;
                f.Speed = 2 * d * u / Gone;
            }
            f.Ropes = t < Arrive || t >= Leave ? 0 : Math.Min(1, Math.Min((t - Arrive) / (RopesDone - Arrive), (Leave - t) / (Leave - GangwayUp)));
            f.Gangway = t < RopesDone || t >= GangwayUp ? 0 : Math.Min(1, Math.Min((t - RopesDone) / (GangwayDown - RopesDone), (GangwayUp - t) / (GangwayUp - BoardEnd)));
            return f;
        }

        public static long Current(double seconds) { return (long)Math.Floor(seconds / Period); }

        /// <summary>The next sailings at a moment, soonest first: when the boat leaves and where to.</summary>
        public static List<FerryRow> Board(double seconds, int rows)
        {
            List<FerryRow> list = new List<FerryRow>();
            for (long n = Current(seconds) - 1; list.Count < rows && n < Current(seconds) + 800; n++)
            {
                double leaves = n * Period + Leave;
                if (leaves < seconds || !Runs(n)) continue;
                FerryRow row = new FerryRow();
                row.Number = n; row.Leaves = leaves; row.Line = LineOf(n);
                list.Add(row);
            }
            return list;
        }

        public static string Clock(double seconds)
        {
            int minutes = (int)Math.Floor(Mod(seconds, 86400) / 60.0);
            return (minutes / 60).ToString("00") + ":" + (minutes % 60).ToString("00");
        }
    }

    struct FerryRow
    {
        public long Number;
        public double Leaves;
        public int Line;
    }
}
