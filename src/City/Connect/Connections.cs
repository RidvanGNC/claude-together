// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>One connection rule: material <see cref="Over"/> rounds into material <see cref="Under"/> with the radius <see cref="R"/> (tiles).</summary>
    sealed class ConnectRule
    {
        public Ground Over, Under;
        public double R;
        public ConnectRule(Ground over, Ground under, double r) { Over = over; Under = under; R = r; }
    }

    /// <summary>
    /// Who owns the pixels where materials meet. A corner is the point shared by four tiles (NW, NE, SW, SE: i-1/i and j-1/j). Near it (a place given in tiles from the corner, u along i, v along j)
    /// the owner is the material of the tile the place lies in, except where a rule rounds one material into another: a material that holds one quarter round the corner loses the point of
    /// that corner (its convex corner is rounded off) and a material that holds three quarters gains a fillet in the fourth (its concave corner is filled), the radius of the rule. Rules go from
    /// a higher priority to a lower one, so two materials never round into each other. The result is always one of the four materials, so there is no gap and no overlap.
    /// </summary>
    static class Connections
    {
        public static readonly List<ConnectRule> Rules = new List<ConnectRule>();
        static readonly int[] priority = new int[64];
        static readonly double[,] radius = new double[64, 64];
        public static double MaxRadius;

        static Connections()
        {
            Set(Ground.Water, 100); Set(Ground.Flowers, 62); Set(Ground.Grass, 60); Set(Ground.Path, 50); Set(Ground.Plaza, 48); Set(Ground.Walk, 47); Set(Ground.Sidewalk, 40); Set(Ground.Road, 10);
            foreach (Ground u in new[] { Ground.Grass, Ground.Flowers, Ground.Path, Ground.Sidewalk, Ground.Plaza }) Add(Ground.Water, u, 0.45);
            foreach (Ground u in new[] { Ground.Sidewalk, Ground.Path, Ground.Plaza }) { Add(Ground.Grass, u, 0.32); Add(Ground.Flowers, u, 0.32); }
            Add(Ground.Sidewalk, Ground.Road, 0.25);
        }

        static void Set(Ground g, int p) { priority[(int)g] = p; }

        static void Add(Ground over, Ground under, double r)
        {
            Rules.Add(new ConnectRule(over, under, r));
            radius[(int)over, (int)under] = r;
            if (r > MaxRadius) MaxRadius = r;
        }

        public static int Priority(Ground g) { return priority[(int)g]; }

        /// <summary>The radius (tiles) with which a material rounds into another; 0 when there is no rule.</summary>
        public static double Radius(Ground over, Ground under) { return radius[(int)over, (int)under]; }

        /// <summary>True when the material takes part in any rule.</summary>
        public static bool Takes(Ground g) { foreach (ConnectRule r in Rules) if (r.Over == g || r.Under == g) return true; return false; }

        /// <summary>True when two materials meeting need the pass (a rule in either direction).</summary>
        public static bool Meet(Ground a, Ground b) { return a != b && (Radius(a, b) > 0 || Radius(b, a) > 0); }

        static bool Convex(double au, double av, double r) { return au < r && av < r && (r - au) * (r - au) + (r - av) * (r - av) > r * r; }

        /// <summary>
        /// The material that owns the place (u, v) near a corner: u and v in tiles from the corner (negative towards -i and -j), the four tiles round it as given.
        /// </summary>
        public static Ground Owner(Ground nw, Ground ne, Ground sw, Ground se, double u, double v)
        {
            Ground[] q = { nw, ne, sw, se };
            int qa = u < 0 ? 0 : 1, qb = v < 0 ? 0 : 1, me = qb * 2 + qa;
            Ground baseG = q[me];
            double au = Math.Abs(u), av = Math.Abs(v);
            if (au >= MaxRadius || av >= MaxRadius) return baseG;
            // the materials round this corner, the strongest first
            Ground[] mats = new Ground[4]; int n = 0;
            for (int k = 0; k < 4; k++) { bool seen = false; for (int x = 0; x < n; x++) if (mats[x] == q[k]) seen = true; if (!seen) mats[n++] = q[k]; }
            for (int x = 1; x < n; x++) { Ground t = mats[x]; int y = x - 1; while (y >= 0 && (priority[(int)mats[y]] < priority[(int)t] || (priority[(int)mats[y]] == priority[(int)t] && (int)mats[y] < (int)t))) { mats[y + 1] = mats[y]; y--; } mats[y + 1] = t; }
            for (int x = 0; x < n; x++)
            {
                Ground m = mats[x];
                int count = 0; for (int k = 0; k < 4; k++) if (q[k] == m) count++;
                bool mine = q[me] == m;
                if (count == 1 && mine)
                {
                    // the one quarter of this material round the corner: its point at the corner is rounded off, the nearer neighbour gets the piece
                    int across = au < av ? (me ^ 1) : (av < au ? (me ^ 2) : (me ^ 3));
                    Ground rec = q[across];
                    double r = Radius(m, rec);
                    if (r > 0 && Convex(au, av, r)) return rec;
                }
                else if (count == 3 && !mine)
                {
                    double r = Radius(m, q[me]);
                    if (r > 0 && Convex(au, av, r)) return m;
                }
            }
            return baseG;
        }

        /// <summary>The owner of a place given in tile coordinates (a along i, b along j), read from a function that gives the ground of a tile.</summary>
        public static Ground OwnerAt(Func<int, int, Ground> at, double a, double b)
        {
            int ci = (int)Math.Round(a, MidpointRounding.AwayFromZero), cj = (int)Math.Round(b, MidpointRounding.AwayFromZero);
            return Owner(at(ci - 1, cj - 1), at(ci, cj - 1), at(ci - 1, cj), at(ci, cj), a - ci, b - cj);
        }
    }
}
