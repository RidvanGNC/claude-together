// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>Somebody who walks a way of the new places round and round: strollers of the square, workers, guards, technicians.</summary>
    sealed class AnnexWalker
    {
        public double[][] Way;
        public double Speed, Offset;
        public int Style, Kind;                  // Kind: the clothes (0 anybody, 14 a soldier, 15 a technician, 16 a factory worker)
        public bool LeavesForLaunch;             // nobody stays near the pad when the engines are about to start
        public double From = 0, To = 24;         // the hours of the day somebody is about

        public bool Away(double seconds)
        {
            double hour = (seconds / 3600.0) % 24.0;
            if (hour < From || hour >= To) return true;
            if (!LeavesForLaunch) return false;
            double u = AnnexShow.Launch(seconds).Into;
            return u >= 160 && u < 264;
        }

        public AnnexMover At(double seconds) { return AnnexShow.Round(Way, Speed, Offset, seconds); }
    }

    /// <summary>The people of the new places and the pigeons of the square.</summary>
    static class AnnexPeople
    {
        static List<AnnexWalker> walkers;

        public static IList<AnnexWalker> Walkers { get { if (walkers == null) walkers = Build(); return walkers; } }

        static double[][] Way(params double[] flat)
        {
            double[][] w = new double[flat.Length / 2][];
            for (int k = 0; k < w.Length; k++) w[k] = new[] { flat[k * 2], flat[k * 2 + 1] };
            return w;
        }

        static void Walk(List<AnnexWalker> list, double[][] way, int count, double speed, int kind, int style, bool leaves)
        {
            double total = 0;
            for (int k = 0; k < way.Length; k++)
            {
                double[] a = way[k], b = way[(k + 1) % way.Length];
                total += Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1]));
            }
            for (int n = 0; n < count; n++)
            {
                AnnexWalker w = new AnnexWalker();
                w.Way = way; w.Kind = kind; w.Style = City.Hash(style, n, 4099);        // the bits of a style choose skin, hair and clothes: it must be a mixed number
                w.LeavesForLaunch = leaves;
                w.Speed = speed * (1 + 0.04 * (n % 3));
                w.Offset = total * n / count + n * 0.7;
                list.Add(w);
            }
        }

        static List<AnnexWalker> Build()
        {
            List<AnnexWalker> list = new List<AnnexWalker>();
            double ci = AnnexMap.ClockI, cj = AnnexMap.ClockJ;
            // the square
            Walk(list, AnnexShow.Ring(ci, cj, 2.55, 12, false), 3, 0.55, 0, 101, false);
            Walk(list, AnnexShow.Ring(ci, cj, 5.15, 16, true), 6, 0.7, 0, 211, false);
            Walk(list, Way(28.1, 27.7, 28.1, 37.0, 28.8, 37.0, 28.8, 27.7), 3, 0.6, 0, 307, false);
            Walk(list, Way(31.8, 28.2, 37.8, 28.2, 37.8, 28.9, 31.8, 28.9), 2, 0.65, 0, 401, false);
            Walk(list, Way(36.2, 42.1, 42.4, 42.1, 42.4, 29.8, 42.4, 42.1), 4, 0.6, 0, 503, false);
            // the station
            Walk(list, Way(10.6, 16.5, 13.2, 16.5, 13.2, 17.3, 10.6, 17.3), 2, 0.5, 15, 601, true);
            Walk(list, Way(16.8, 12.2, 16.8, 16.7, 19.4, 16.7, 19.4, 12.2), 2, 0.55, 15, 641, true);
            Walk(list, Way(0.8, 16.4, 9.0, 16.4, 9.0, 19.6, 0.8, 19.6), 2, 0.6, 15, 701, false);
            // the factories
            Walk(list, Way(2.0, 31.9, 10.0, 31.9, 10.0, 33.4, 2.0, 33.4), 3, 0.65, 16, 801, false);
            Walk(list, Way(10.0, 24.5, 10.0, 31.0, 10.4, 31.0, 10.4, 24.5), 2, 0.5, 16, 823, false);
            Walk(list, Way(1.0, 36.4, 9.9, 36.4, 9.9, 38.4, 1.0, 38.4), 2, 0.45, 16, 851, false);
            Walk(list, Way(10.8, 36.9, 17.0, 36.9, 17.0, 40.9, 10.8, 40.9), 2, 0.5, 16, 877, false);
            // the guards of the base
            Walk(list, Way(25.6, 2.9, 25.6, 17.0), 2, 0.55, 14, 901, false);
            Walk(list, Way(33.6, 1.9, 33.6, 8.6), 1, 0.5, 14, 931, false);
            Walk(list, Way(34.8, 18.4, 41.0, 18.4), 1, 0.55, 14, 947, false);
            return list;
        }

        public const int Pigeons = 16;

        /// <summary>A pigeon of the square: it pecks about its place, and while the bell begins it flies up, round the tower and down again.</summary>
        public static AnnexMover Pigeon(int k, double seconds)
        {
            double home = k * 2.39996, rad = 2.3 + (k % 4) * 0.22;
            double front = Math.PI / 4;                                        // the pigeons keep to the side of the square one looks at
            double an = front + Math.Sin(home) * 1.5;
            AnnexMover m = new AnnexMover();
            m.I = AnnexMap.ClockI + Math.Cos(an) * (rad + (k % 3) * 0.75);
            m.J = AnnexMap.ClockJ + Math.Sin(an) * (rad + (k % 3) * 0.75);
            double beat = Math.Floor(seconds / 1.7 + k * 0.37);
            m.I += (((int)beat * 7 + k) % 5 - 2) * 0.05; m.J += (((int)beat * 11 + k) % 5 - 2) * 0.05;
            m.Di = k % 2 == 0 ? 1 : -1;
            double t = AnnexShow.Pigeons(seconds);
            if (t >= 0)
            {
                double part = Math.Min(1, t / AnnexShow.FlightLong), lift = Math.Sin(part * Math.PI);
                double a = an + part * 2 * Math.PI, r = Math.Sqrt((m.I - AnnexMap.ClockI) * (m.I - AnnexMap.ClockI) + (m.J - AnnexMap.ClockJ) * (m.J - AnnexMap.ClockJ)) + lift * 1.8;
                m.I = AnnexMap.ClockI + Math.Cos(a) * r; m.J = AnnexMap.ClockJ + Math.Sin(a) * r;
                m.Z = lift * (70 + (k % 5) * 14);
                m.Di = -Math.Sin(a); m.Dj = Math.Cos(a);
                m.Moving = m.Z > 2;
            }
            return m;
        }
    }
}
