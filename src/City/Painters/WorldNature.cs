// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    /// <summary>
    /// Trees, bushes, hedges, benches, lamps, signs, tables, flags and the traffic lights of the city. Every one is built from a few solids and spheres,
    /// drawn once as a sprite (see WorldRay.cs). Leaves are clusters: each ball of leaves is one tone band after the other (light, base, shade) with a
    /// dithered edge between them, and the roughness of the surface makes clumps of two or three pixels, not single dots.
    /// </summary>
    static partial class WorldArt
    {
        // ---------- trees ----------

        static Sprite MakeTree(int kind, int seed)
        {
            RayScene s = new RayScene();
            RMat bark = RMat.Of(Ramp.Wood);
            if (kind == 7) return MakePalm(seed);
            if (kind == 1) { Pine(s, seed); return s.Render(true); }
            if (kind == 4) { Poplar(s, seed); return s.Render(true); }
            if (kind == 5 || kind == 6) { Garden(s, kind == 5, seed); return s.Render(true); }
            Ramp lr = kind == 2 ? Ramp.Autumn : Ramp.Leaf;
            bool street = kind == 3;
            double sc = street ? 0.78 : 1.0 + (seed % 3) * 0.08;
            double th = (street ? 17 : 13) * sc;
            s.Shadow(3, 3, 16 * sc, 11 * sc);
            s.Frustum(bark, 'z', 0, 0, 0, 3, 3.0, 1.9, 6);
            s.Frustum(bark, 'z', 0, 0, 2, th + 8, 1.9, 1.3, 6);
            // a few balls of leaves, the big one in the middle and smaller ones round it
            double[][] balls =
            {
                new[] { 0.0, 0.0, 1.0, 11.0 }, new[] { -7.5, -3.0, -3.0, 8.0 }, new[] { 6.5, 5.5, -2.0, 8.5 }, new[] { 1.0, -7.0, 5.0, 7.5 },
                new[] { -3.0, 6.5, 6.0, 7.0 }, new[] { 4.0, -2.0, 9.5, 6.5 }
            };
            int[] order = { 0, 1, 2, 3, 4, 5 };
            double cz = th + 12 * sc;
            for (int k = 0; k < balls.Length; k++)
            {
                double[] b = balls[k];
                double jx = (seed % 3 - 1) * 1.2 * (k % 2 == 0 ? 1 : -1), jy = ((seed / 3) % 3 - 1) * 1.2;
                s.Sphere(RMat.Leaf(lr), (b[0] + jx) * sc, (b[1] + jy) * sc, cz + b[2] * sc, b[3] * sc);
            }
            if (kind == 0 && seed % 3 == 1)                                       // a tree with apples
                for (int k = 0; k < 5; k++)
                {
                    double an = k * 2.1 + 0.7, rr = 9.5 * sc;
                    s.Sphere(RMat.Of(Ramp.Red), Math.Cos(an) * rr, Math.Sin(an) * rr * 0.8 + 3, cz + (k % 3 - 1) * 4 * sc + 2, 1.3);
                }
            return s.Render(true);
        }

        /// <summary>A tall slender poplar: balls of leaves one above the other.</summary>
        static void Poplar(RayScene s, int seed)
        {
            s.Shadow(2, 3, 11, 8);
            s.Frustum(RMat.Of(Ramp.Wood), 'z', 0, 0, 0, 12, 1.8, 1.2, 6);
            double[][] b = { new[] { 0.0, 0.0, 16.0, 5.6 }, new[] { 0.6, -0.4, 22.0, 6.4 }, new[] { -0.5, 0.5, 29.0, 6.4 }, new[] { 0.4, 0.3, 36.0, 5.4 }, new[] { 0.0, 0.0, 42.0, 3.6 } };
            foreach (double[] k in b) s.Sphere(RMat.Leaf(Ramp.Leaf), k[0] + (seed % 2) * 0.6, k[1], k[2], k[3]);
        }

        /// <summary>A garden tree: a round crown on a short trunk; the flowering one is covered with blossom.</summary>
        static void Garden(RayScene s, bool blossom, int seed)
        {
            s.Shadow(2, 2, 13, 9);
            s.Frustum(RMat.Of(Ramp.Wood), 'z', 0, 0, 0, 11, 2.2, 1.5, 6);
            RMat leaf = RMat.Leaf(blossom ? Ramp.Leaf : Ramp.Grass);
            double[][] b = { new[] { 0.0, 0.0, 17.0, 8.0 }, new[] { -5.5, -2.0, 14.0, 6.0 }, new[] { 5.5, 3.0, 15.0, 6.2 }, new[] { 1.0, -4.5, 21.0, 5.6 } };
            foreach (double[] k in b) s.Sphere(leaf, k[0], k[1], k[2], k[3]);
            if (blossom)
            {
                int[] cols = { 0xF6A8C8, 0xFFD6E4, 0xF08CB4 };
                for (int k = 0; k < 22; k++)
                {
                    double an = k * 2.399, el = 0.2 + (k % 5) * 0.28, r = 8.6 + (k % 3);
                    s.Sphere(RMat.Fix(cols[k % 3]), Math.Cos(an) * Math.Cos(el) * r, Math.Sin(an) * Math.Cos(el) * r * 0.9, 17.0 + Math.Sin(el) * r * 0.85, 1.35);
                }
            }
        }

        static void Pine(RayScene s, int seed)
        {
            s.Shadow(2, 2, 14, 10);
            s.Frustum(RMat.Of(Ramp.Wood), 'z', 0, 0, 0, 8, 2.0, 1.6, 6);
            double[] r0 = { 13.5, 11.0, 8.5, 6.0 }, zs = { 6, 15, 24, 33 };
            for (int t = 0; t < 4; t++) s.Frustum(RMat.Leaf(Ramp.Pine), 'z', 0, 0, zs[t], 13.5, r0[t], 0.4, 9);
            s.Frustum(RMat.Of(Ramp.Pine, 1), 'z', 0, 0, 44, 5, 0.9, 0.2, 5);
        }
    }
}
