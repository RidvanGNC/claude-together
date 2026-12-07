// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>A car of a site or of the roads outside: where it is, which way it goes and what it looks like.</summary>
    struct SiteCar
    {
        public double I, J;
        public int Axis, Dir, Kind, Style;
        public bool Visible;
    }

    /// <summary>
    /// What moves on the map of the gated sites, all of it a pure function of the seconds of the day: the cars on the two roads, the car that drives into each site and the one that
    /// drives out, the barrier of the gate (it rises for a car that comes near it), the swimmers in the pools, the sunbathers on the loungers, and the ball of the tennis court.
    /// </summary>
    static class SiteShow
    {
        public const double CarSpeed = 2.6;
        public const double Cycle = 96;                 // seconds: a car comes in, later one goes out
        const double Lane = 0.5;                        // how far a car keeps to the right of the middle of its way

        static double Mod(double a, double m) { double r = a % m; return r < 0 ? r + m : r; }
        static double Smooth(double t) { t = Math.Max(0, Math.Min(1, t)); return t * t * (3 - 2 * t); }

        // ---------- the roads outside ----------

        public const int RoadCars = 3;
        static readonly int[] roadKinds = { 0, 1, 8, 3, 9, 2 };

        public static SiteCar RoadCar(int k, double seconds)
        {
            SiteCar c = new SiteCar();
            c.Visible = true; c.Axis = 0; c.Dir = k % 2 == 0 ? 1 : -1;
            int lo = -5, hi = SitesSheet.Dim + 5;
            double lap = hi - lo + 8, s = Mod(seconds * CarSpeed + k * 31.7, lap);
            double along = c.Dir > 0 ? lo + s : hi - s;
            double a = 47, b = 49;
            if (c.Axis == 0) { c.I = along; c.J = c.Dir > 0 ? b - 0.5 : a + 0.5; }
            else { c.J = along; c.I = c.Dir > 0 ? a + 0.5 : b - 0.5; }
            c.Kind = roadKinds[k]; c.Style = k * 5 + 2;
            return c;
        }

        // ---------- the car that drives into a site and the one that drives out ----------

        /// <summary>The way of a car, its middle line moved to the right by a lane: corners are the meeting of the two lines moved.</summary>
        public static double[][] Laned(double[][] way, bool reversed)
        {
            int n = way.Length;
            double[][] w = new double[n][];
            for (int k = 0; k < n; k++) w[k] = way[reversed ? n - 1 - k : k];
            double[][] o = new double[n][];
            for (int k = 0; k < n; k++)
            {
                double x = 0, y = 0;
                if (k > 0) { double[] d = Dir(w[k - 1], w[k]); x += -d[1] * Lane; y += d[0] * Lane; }
                if (k < n - 1) { double[] d = Dir(w[k], w[k + 1]); x += -d[1] * Lane; y += d[0] * Lane; }
                if (k > 0 && k < n - 1) { }
                o[k] = new[] { w[k][0] + x, w[k][1] + y };
            }
            return o;
        }

        static double[] Dir(double[] a, double[] b)
        {
            double dx = b[0] - a[0], dy = b[1] - a[1], l = Math.Sqrt(dx * dx + dy * dy);
            return l < 1e-9 ? new[] { 0.0, 0.0 } : new[] { dx / l, dy / l };
        }

        public static double Length(double[][] way)
        {
            double t = 0;
            for (int k = 1; k < way.Length; k++) t += Math.Sqrt((way[k][0] - way[k - 1][0]) * (way[k][0] - way[k - 1][0]) + (way[k][1] - way[k - 1][1]) * (way[k][1] - way[k - 1][1]));
            return t;
        }

        /// <summary>How far along the way of a site its gate is (tiles): where the way crosses the line of the gate.</summary>
        public static double GateAt(SiteRoute r)
        {
            double t = 0;
            for (int k = 1; k < r.In.Length; k++)
            {
                double[] a = r.In[k - 1], b = r.In[k];
                double len = Math.Sqrt((b[0] - a[0]) * (b[0] - a[0]) + (b[1] - a[1]) * (b[1] - a[1]));
                double lo = Math.Min(a[0], b[0]), hi = Math.Max(a[0], b[0]);
                if (Math.Abs(a[1] - b[1]) < 1e-9 && r.GateI >= lo && r.GateI <= hi) return t + Math.Abs(r.GateI - a[0]);
                t += len;
            }
            return t * 0.5;
        }

        /// <summary>How far along its way each car of a site is, in tiles (negative: not yet there, beyond the length: inside the garage), for the arriving one (0) and the leaving one (1).</summary>
        public static double Progress(int site, int which, double seconds)
        {
            SiteRoute r = ((SitesSheet)AnnexSheets.Get("sites")).Routes[site];
            // six slots in one cycle, sixteen seconds apart: the cars of all the sites share the road and never meet on it
            double[][] slot = { new[] { 0.0, 48.0 }, new[] { 64.0, 80.0 }, new[] { 32.0, 16.0 } };
            double u = Mod(seconds + slot[site][which], Cycle);
            return u * CarSpeed - 8;
        }

        public static SiteCar SiteCarAt(int site, int which, double seconds)
        {
            SitesSheet sheet = (SitesSheet)AnnexSheets.Get("sites");
            SiteRoute r = sheet.Routes[site];
            double len = Length(r.In), s = Progress(site, which, seconds);
            SiteCar c = new SiteCar();
            c.Visible = s >= 0 && s <= len + 0.6;
            double[][] way = Laned(r.In, which == 1);
            AnnexMover m = AnnexShow.Along(way, Math.Max(0, Math.Min(len, s)) / len);
            c.I = m.I; c.J = m.J;
            c.Axis = Math.Abs(m.Di) > Math.Abs(m.Dj) ? 0 : 1;
            c.Dir = (c.Axis == 0 ? m.Di : m.Dj) >= 0 ? 1 : -1;
            c.Kind = which == 0 ? (site == 1 ? 0 : 8) : (site == 2 ? 1 : 9);
            c.Style = site * 7 + which * 3 + 4;
            return c;
        }

        /// <summary>How open the barrier of a site is, 0 shut and 1 up: it rises when a car of the site is near the gate and comes down behind it.</summary>
        public static double Barrier(int site, double seconds)
        {
            SitesSheet sheet = (SitesSheet)AnnexSheets.Get("sites");
            SiteRoute r = sheet.Routes[site];
            double gate = GateAt(r), best = 0, len = Length(r.In);
            for (int which = 0; which < 2; which++)
            {
                double s = Progress(site, which, seconds);
                if (s < 0 || s > len) continue;
                double s2 = which == 1 ? len - s : s;                 // the leaving car goes the way the other came, backwards
                best = Math.Max(best, Smooth((5.5 - Math.Abs(s2 - gate)) / 2.0));
            }
            return best;
        }

        /// <summary>How far the roller door of a site's garage is open, 0 shut and 1 open: it rises before a car comes and falls after it.</summary>
        public static double GarageOpen(int site, double seconds)
        {
            SiteRoute r = ((SitesSheet)AnnexSheets.Get("sites")).Routes[site];
            double len = Length(r.In), best = 0;
            for (int which = 0; which < 2; which++)
            {
                double s = Progress(site, which, seconds);
                double o;
                if (which == 0 && s > len) { double after = (s - len) / CarSpeed; o = 1 - Smooth((after - 0.8) / 1.2); }
                else { double dist = which == 0 ? len - s : s; o = dist < 0 ? 1 : Smooth((7 - dist) / 2.0); }
                if (which == 1 && s > len) o = 0;
                best = Math.Max(best, o);
            }
            return best;
        }

        // ---------- the water ----------

        /// <summary>A swimmer: it swims lengths of the pool.</summary>
        public static AnnexMover Swimmer(SitePool p, int k, double seconds)
        {
            double w = p.I1 - p.I0, d = p.J1 - p.J0;
            bool alongI = w >= d;
            double len = (alongI ? w : d) - 1.6, across = (alongI ? d : w);
            double lane = 0.8 + (k % 3) * Math.Max(0.4, (across - 1.6) / 2.0 - 0.001);
            lane = Math.Min(lane, across - 0.8);
            double speed = 0.5 + 0.12 * (k % 3), lap = len * 2;
            double s = Mod(seconds * speed + k * 4.3, lap);
            bool back = s > len;
            double x = 0.8 + (back ? lap - s : s);
            AnnexMover m = new AnnexMover();
            if (alongI) { m.I = p.I0 + x; m.J = p.J0 + lane; m.Di = back ? -1 : 1; m.Dj = 0; }
            else { m.J = p.J0 + x; m.I = p.I0 + lane; m.Dj = back ? -1 : 1; m.Di = 0; }
            m.Moving = true; m.Walked = seconds * speed;
            return m;
        }

        public static int Swimmers(SitePool p, double hour)
        {
            if (hour < 9 || hour >= 20) return 0;
            int n = (int)Math.Min(4, (p.I1 - p.I0) * (p.J1 - p.J0) / 14);
            if (hour < 11 || hour >= 18) n = Math.Max(0, n - 2);
            return Math.Max(1, n);
        }

        /// <summary>True when somebody lies on a lounger of a pool at an hour.</summary>
        public static bool Lying(SitePool p, int k, double hour)
        {
            if (hour < 10 || hour >= 19) return false;
            return City.Hash(p.Site, k, 4411 + (int)hour / 3) % 3 != 0;
        }

        // ---------- the court ----------

        /// <summary>The ball of a tennis court: it flies from one player to the other and back; z is its height (pixels).</summary>
        public static AnnexMover Ball(double[] court, double seconds)
        {
            double a = Mod(seconds / 1.4, 2.0);
            bool second = a >= 1;
            double t = a - (second ? 1 : 0);
            bool alongJ = court[3] - court[1] > court[2] - court[0];
            double i0 = court[0] + 1.0, i1 = court[2] - 1.0, j0 = court[1] + 1.5, j1 = court[3] - 1.5;
            AnnexMover m = new AnnexMover();
            double from = second ? 1 : 0;
            double p = second ? 1 - t : t;
            m.I = i0 + (i1 - i0) * (0.5 + 0.35 * Math.Sin(seconds * 0.9));
            m.J = j0 + (j1 - j0) * p;
            m.Z = 3 + Math.Sin(t * Math.PI) * 15;
            m.Moving = true;
            return m;
        }

        public static bool Playing(double hour) { return hour >= 8 && hour < 21; }
    }

    sealed partial class SitesSheet
    {
        List<AnnexWalker> walkers;

        public override IList<AnnexWalker> Walkers { get { if (walkers == null) walkers = MakeWalkers(); return walkers; } }

        static double[][] Way(params double[] flat)
        {
            double[][] w = new double[flat.Length / 2][];
            for (int k = 0; k < w.Length; k++) w[k] = new[] { flat[k * 2], flat[k * 2 + 1] };
            return w;
        }

        static void Walk(List<AnnexWalker> list, double[][] way, int count, double speed, int kind, int style, double from, double to)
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
                w.Way = way; w.Kind = kind; w.Style = City.Hash(style, n, 4099);
                w.Speed = speed * (1 + 0.04 * (n % 3));
                w.Offset = total * n / count + n * 0.7;
                w.From = from; w.To = to;
                list.Add(w);
            }
        }

        List<AnnexWalker> MakeWalkers()
        {
            Build();
            List<AnnexWalker> l = new List<AnnexWalker>();
            // the villa park: a guard round the pool house, neighbours round the pool, the gardener along the lawn, children at the playground, two players on the court
            Walk(l, Way(27, 26.3, 40, 26.3, 40, 38.5, 27, 38.5), 1, 0.55, Casting.Guard, 1101, 0, 24);
            Walk(l, Way(8, 26.4, 26.7, 26.4, 26.7, 39, 8, 39), 3, 0.5, Casting.Anybody, 1201, 8, 21);
            Walk(l, Way(8.5, 5.9, 37, 5.9), 1, 0.45, Casting.Factory, 1301, 7, 17);
            Walk(l, Way(32.5, 42.8, 39.5, 42.8), 2, 0.45, Casting.Anybody, 1401, 9, 19);
            Walk(l, Way(40.2, 9, 42.8, 9), 1, 1.1, Casting.Anybody, 1501, 8, 21);
            Walk(l, Way(40.2, 17, 42.8, 17), 1, 1.1, Casting.Anybody, 1601, 8, 21);
            // the garden residence
            Walk(l, Way(55, 65.5, 89, 65.5, 89, 67.8, 55, 67.8), 4, 0.55, Casting.Anybody, 2101, 7, 22);
            Walk(l, Way(59.6, 72.5, 73.7, 72.5, 73.7, 84.5, 59.6, 84.5), 2, 0.5, Casting.Anybody, 2201, 8, 21);
            Walk(l, Way(59.6, 72.2, 73.7, 72.2, 73.7, 84.8, 59.6, 84.8), 1, 0.6, Casting.Guard, 2301, 0, 24);
            Walk(l, Way(54, 77, 57, 77), 1, 1.1, Casting.Anybody, 2401, 8, 21);
            Walk(l, Way(54, 84, 57, 84), 1, 1.1, Casting.Anybody, 2501, 8, 21);
            Walk(l, Way(62, 89.2, 70, 89.2), 3, 0.45, Casting.Anybody, 2601, 9, 19);
            // the townhouse court
            Walk(l, Way(56, 27.3, 83, 27.3, 83, 28.4, 56, 28.4), 3, 0.55, Casting.Anybody, 3101, 7, 22);
            Walk(l, Way(53.6, 29.2, 69.2, 29.2, 69.2, 39.2, 53.6, 39.2), 3, 0.5, Casting.Anybody, 3201, 8, 21);
            Walk(l, Way(53.6, 28.9, 69.2, 28.9, 69.2, 39.6, 53.6, 39.6), 1, 0.6, Casting.Guard, 3301, 0, 24);
            Walk(l, Way(56, 43.2, 64, 43.2), 2, 0.45, Casting.Anybody, 3401, 9, 19);
            return l;
        }
    }
}
