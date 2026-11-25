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

        // ---------- small things on the ground ----------

        static Sprite MakeProp(int kind, int seed)
        {
            RayScene s = new RayScene();
            switch (kind)
            {
                case 0: Bench(s, seed); break;
                case 1: Lamp(s); break;
                case 2: Hedge(s, true); break;
                case 3: Hedge(s, false); break;
                case 4: Bush(s, seed); break;
                case 5: Bin(s); break;
                case 6: Tub(s, seed); break;
                case 7: return SignSprite(0, seed);
                case 8: TableUmbrella(s, seed); break;
                case 9: return SignSprite(1, seed);
                case 10: return SignSprite(2, seed);
                case 12: Flag(s, seed); break;
                case 13: Fountain(s); break;
                case 14: FlowerBed(s, seed); break;
                case 16: ShrubRow(s, seed); break;
                case 17: FlowerShrub(s, seed); break;
                case 18: Reeds(s, seed); break;
                case 28: return ParkSignSprite();
                case 40: BridgeRail(s); break;
                case 47: StopProp(s); break;
                case 48: break;                                              // drawn in pieces by AddFootbridge
                default: if (kind >= 29 && kind <= 39) SiteProp(s, kind, seed); else if (kind >= 41 && kind <= 46) FunProp(s, kind, seed); else if (kind >= 49 && kind <= 53) PublicProp(s, kind, seed); else if (kind >= 19) BeachProp(s, kind, seed); break;
            }
            return s.Render(true);
        }

        /// <summary>How many looks a kind of prop has (the seed of a prop is taken modulo this).</summary>
        static int PV(int kind) { return kind == 19 ? 5 : (kind == 20 || kind == 24 ? 10 : (kind == 26 || kind == 35 || kind == 36 || kind == 44 ? 2 : (kind == 29 || kind == 33 ? 4 : (kind == 52 ? 2 : (kind >= 30 && kind <= 53 ? 1 : 4))))); }

        /// <summary>A bench. The seed turns it: 0 faces +j (the usual view), 1 faces -j, 2 faces +i, 3 faces -i.</summary>
        static void Bench(RayScene s, int o)
        {
            if (o == 0) s.Xf = delegate(double u, double v, double z) { return new[] { u, v, z }; };
            else if (o == 1) s.Xf = delegate(double u, double v, double z) { return new[] { u, -v, z }; };
            else if (o == 2) s.Xf = delegate(double u, double v, double z) { return new[] { v, u, z }; };
            else s.Xf = delegate(double u, double v, double z) { return new[] { -v, u, z }; };
            RMat wood = RMat.Of(Ramp.Wood), dark = RMat.Of(Ramp.Dark, 1);
            s.Shadow(0, 0, 11, 5.5);
            foreach (double x in new[] { -7.0, 7.0 }) s.Box(dark, x - 0.5, x + 0.5, -2.8, 2.8, 0, 5.2);
            for (int k = 0; k < 3; k++) s.Box(wood, -9, 9, -2.8 + k * 1.95, -1.4 + k * 1.95, 5.0, 6.4);
            s.Box(wood, -9, 9, -3.2, -2.4, 7.2, 9.0); s.Box(wood, -9, 9, -3.4, -2.6, 9.6, 11.4);
            foreach (double x in new[] { -8.2, 8.2 }) s.Box(dark, x - 0.5, x + 0.5, -3.4, -2.4, 5.0, 11.4);
        }

        /// <summary>
        /// The fountain of the park: a round stone basin with a scalloped rim and water in it, a pedestal with a big bowl, a stem and a small bowl, a stone
        /// finial with a gold ball, a ring of flowers round it. The water that moves is drawn over it every picture (see <see cref="FountainSpray"/>).
        /// </summary>
        /// <summary>A flat ring (a rim) between two radii, made of short solid pieces so that the inside stays open.</summary>
        static void Ring(RayScene s, RMat m, double cx, double cy, double r0, double r1, double z0, double z1, int segs)
        {
            for (int k = 0; k < segs; k++)
            {
                double a0 = k * 2 * Math.PI / segs, a1 = (k + 1) * 2 * Math.PI / segs + 0.02;
                s.Hull(m, cx + Math.Cos(a0) * r0, cy + Math.Sin(a0) * r0, z0, cx + Math.Cos(a1) * r0, cy + Math.Sin(a1) * r0, z0, cx + Math.Cos(a0) * r1, cy + Math.Sin(a0) * r1, z0, cx + Math.Cos(a1) * r1, cy + Math.Sin(a1) * r1, z0,
                          cx + Math.Cos(a0) * r0, cy + Math.Sin(a0) * r0, z1, cx + Math.Cos(a1) * r0, cy + Math.Sin(a1) * r0, z1, cx + Math.Cos(a0) * r1, cy + Math.Sin(a0) * r1, z1, cx + Math.Cos(a1) * r1, cy + Math.Sin(a1) * r1, z1);
            }
        }

        static void Fountain(RayScene s)
        {
            RMat stone = RMat.Of(Ramp.Stone), pale = RMat.Of(Ramp.Stone, 1), water = RMat.Of(Ramp.Water, 1), gold = RMat.Of(Ramp.Yellow);
            s.Shadow(3, 3, 25, 17);
            s.Frustum(RMat.Of(Ramp.Concrete), 'z', 0, 0, 0, 1.4, 20.5, 20.5, 14);
            // the basin: a wall, the water, a rim round the water with a scalloped edge
            s.Frustum(stone, 'z', 0, 0, 1.4, 5.0, 17.2, 16.6, 14);
            s.Frustum(water, 'z', 0, 0, 5.8, 0.8, 16.2, 16.2, 14);
            Ring(s, pale, 0, 0, 15.8, 18.2, 6.0, 7.8, 14);
            for (int k = 0; k < 14; k++)
            {
                double an = k * 2 * Math.PI / 14;
                s.Sphere(pale, Math.Cos(an) * 17.8, Math.Sin(an) * 17.8, 8.2, 1.3);
            }
            // the pedestal and the big bowl
            s.Frustum(stone, 'z', 0, 0, 5.8, 4.4, 4.6, 3.2, 10);
            s.Frustum(pale, 'z', 0, 0, 9.8, 0.9, 4.2, 4.2, 10);
            s.Frustum(stone, 'z', 0, 0, 10.7, 2.4, 3.6, 9.4, 14);
            s.Frustum(water, 'z', 0, 0, 12.6, 0.6, 8.4, 8.4, 14);
            Ring(s, pale, 0, 0, 8.2, 10.2, 12.6, 13.6, 12);
            // the stem and the small bowl
            s.Frustum(stone, 'z', 0, 0, 12.8, 5.0, 2.2, 1.6, 8);
            s.Frustum(pale, 'z', 0, 0, 16.4, 1.0, 3.0, 3.0, 8);
            s.Frustum(stone, 'z', 0, 0, 17.4, 2.0, 2.0, 6.0, 12);
            s.Frustum(water, 'z', 0, 0, 19.2, 0.5, 5.2, 5.2, 12);
            Ring(s, pale, 0, 0, 5.0, 6.6, 19.0, 20.0, 10);
            // the finial
            s.Frustum(stone, 'z', 0, 0, 19.6, 5.6, 1.3, 0.9, 8);
            s.Sphere(gold, 0, 0, 25.8, 1.7);
            // the spouts on the rim and a ring of flowers
            for (int k = 0; k < 8; k++)
            {
                double an = k * Math.PI / 4 + Math.PI / 8;
                s.Sphere(gold, Math.Cos(an) * 17.2, Math.Sin(an) * 17.2, 8.7, 1.1);
            }
            Ramp[] fl = { Ramp.Red, Ramp.Yellow, Ramp.White, Ramp.Orange };
            for (int k = 0; k < 16; k++)
            {
                double an = k * 2 * Math.PI / 16 + 0.2, r = 22.2;
                s.Sphere(RMat.Leaf(Ramp.Leaf), Math.Cos(an) * r, Math.Sin(an) * r, 1.6, 2.1);
                s.Sphere(RMat.Of(fl[k % 4]), Math.Cos(an) * r, Math.Sin(an) * r, 3.7, 1.15);
            }
        }

        static readonly int[] DropTone = { 0xBFE4FA, 0xE6F6FF, 0xFFFFFF };

        /// <summary>The moving water of the fountain, over its sprite: a jet from the finial, sheets over the rims of the bowls, little arcs from the spouts, rings on the water.</summary>
        static void FountainSpray(Px p, Iso g, double ci, double cj, long ms)
        {
            double t = ms / 1000.0;
            double ox = ci * Iso.HW, oy = cj * Iso.HW;
            Action<double, double, double, int> drop = delegate(double r, double an, double z, int tone)
            {
                Point q = g.Pt3(ox + Math.Cos(an) * r, oy + Math.Sin(an) * r, z);
                p.R(q.X, q.Y, 1, tone == 2 ? 2 : 1, Pal.Shift(DropTone[tone]));
            };
            // the jet: drops go up from the finial and fall back into the small bowl
            for (int k = 0; k < 9; k++)
            {
                double u = (t * 0.85 + k / 9.0) % 1.0, an = k * 2.4;
                drop(u * 4.5, an, 26.5 + 10.0 * 4 * u * (1 - u) * 0.9 - 6.0 * u, k % 3);
            }
            // over the rim of the small bowl into the big bowl
            for (int s2 = 0; s2 < 8; s2++)
                for (int k = 0; k < 2; k++)
                {
                    double u = (t * 1.3 + k * 0.5 + s2 * 0.13) % 1.0, an = s2 * Math.PI / 4;
                    drop(6.6 + 2.4 * u, an, 19.8 - 6.6 * u * u, 1);
                }
            // over the rim of the big bowl into the basin
            for (int s2 = 0; s2 < 10; s2++)
                for (int k = 0; k < 2; k++)
                {
                    double u = (t * 1.5 + k * 0.5 + s2 * 0.11) % 1.0, an = s2 * 2 * Math.PI / 10 + 0.2;
                    drop(10.4 + 3.2 * u, an, 13.4 - 6.8 * u * u, 0);
                }
            // the spouts on the rim throw an arc into the basin
            for (int s2 = 0; s2 < 8; s2++)
                for (int k = 0; k < 3; k++)
                {
                    double u = (t * 0.9 + k / 3.0 + s2 * 0.17) % 1.0, an = s2 * Math.PI / 4 + Math.PI / 8;
                    drop(17.0 - 6.0 * u, an, 8.6 + 4.0 * 4 * u * (1 - u) - 2.2 * u, 2 - k % 3);
                }
            // rings spreading on the water where the water lands
            for (int s2 = 0; s2 < 7; s2++)
            {
                double u = (t * 0.7 + s2 / 7.0) % 1.0, an = s2 * 2 * Math.PI / 7 + 0.4, rr = 12.5 + (s2 % 2) * 1.8;
                double cx = Math.Cos(an) * rr, cy = Math.Sin(an) * rr, rad = 1.0 + u * 3.6;
                int alpha = (int)(150 * (1 - u));
                for (int k = 0; k < 10; k++)
                {
                    double a2 = k * Math.PI / 5;
                    Point q = g.Pt3(ox + cx + Math.Cos(a2) * rad, oy + cy + Math.Sin(a2) * rad, 6.7);
                    p.RA(q.X, q.Y, 1, 1, 0xE6F6FF, alpha);
                }
            }
            // sparkles on the water
            for (int k = 0; k < 9; k++)
            {
                long ph = ms / 260 + k * 7;
                int h = City.Hash((int)ph, k, 91);
                double an = (h % 628) / 100.0, rr = 11 + (h / 7 % 100) * 0.045;
                Point q = g.Pt3(ox + Math.Cos(an) * rr, oy + Math.Sin(an) * rr, 6.7);
                p.P(q.X, q.Y, Pal.Shift(0xFFFFFF));
            }
        }

        static void Lamp(RayScene s)
        {
            RMat steel = RMat.Of(Ramp.Dark, 2);
            s.Frustum(RMat.Of(Ramp.Concrete), 'z', 0, 0, 0, 3.0, 2.6, 2.0, 6);
            s.Frustum(steel, 'z', 0, 0, 3, 43, 1.1, 0.8, 6);
            s.Hull(steel, 0, -0.5, 44, 0, 0.5, 44, 0, -0.5, 46.6, 0, 0.5, 46.6, 10.5, -0.5, 48.4, 10.5, 0.5, 48.4, 10.5, -0.5, 49.8, 10.5, 0.5, 49.8);
            s.Box(RMat.Of(Ramp.Steel), 8.2, 14.6, -2.3, 2.3, 47.6, 49.8);
            s.Box(RMat.Lamp(Pal.Night ? Pal.LampLight : 0xF2F2E4), 8.8, 14.0, -1.7, 1.7, 47.0, 47.7);
        }

        static void Hedge(RayScene s, bool alongI)
        {
            if (alongI) s.Xf = delegate(double u, double v, double z) { return new[] { u, v, z }; };
            else s.Xf = delegate(double u, double v, double z) { return new[] { v, u, z }; };
            RMat leaf = RMat.Leaf(Ramp.Leaf);
            s.Hull(leaf, -12, -4.4, 0, 12, -4.4, 0, -12, 4.4, 0, 12, 4.4, 0, -11.4, -3.6, 9.4, 11.4, -3.6, 9.4, -11.4, 3.6, 9.4, 11.4, 3.6, 9.4,
                         -12, -4.4, 6, 12, -4.4, 6, -12, 4.4, 6, 12, 4.4, 6);
        }

        static void Bush(RayScene s, int seed)
        {
            RMat leaf = RMat.Leaf(Ramp.Leaf);
            s.Shadow(0, 1, 10, 7);
            s.Sphere(leaf, -4, 0, 5, 5.2); s.Sphere(leaf, 4, 1.5, 4.6, 4.8); s.Sphere(leaf, 0.5, -3, 6.4, 5.0); s.Sphere(leaf, 0, 3.5, 4.2, 4.2);
            if (seed % 2 == 0)
            {
                s.Sphere(RMat.Of(Ramp.Red), -4.5, 3.5, 7.0, 1.2); s.Sphere(RMat.Of(Ramp.Yellow), 5.5, 2.5, 7.0, 1.2); s.Sphere(RMat.Of(Ramp.Red), 1, -3, 11.2, 1.2);
                s.Sphere(RMat.Of(Ramp.White), 2.5, 4, 5.6, 1.1);
            }
        }

        static readonly int[][] FlowerSets =
        {
            new[] { 0xE2525A, 0xF8DE68 }, new[] { 0xB58CF2, 0xF4F0E0 }, new[] { 0xF28CC8, 0xFFE0EC }, new[] { 0xF69C44, 0xF8DE68 }
        };

        /// <summary>A flower bed along a path: a low border of stones, soil, and rows of flowers in two colours with leaves between them.</summary>
        static void FlowerBed(RayScene s, int seed)
        {
            int[] cols = FlowerSets[seed % 4];
            s.Shadow(0, 0, 14, 6);
            s.Box(RMat.Of(Ramp.Stone), -12.5, 12.5, -5, 5, 0, 2.6);
            s.Box(RMat.Of(Ramp.Wood, -1), -11.2, 11.2, -3.8, 3.8, 2.6, 3.0);
            for (int row = 0; row < 3; row++)
                for (int k = 0; k < 8; k++)
                {
                    double u = -10 + k * 2.9 + (row % 2) * 1.4, v = -2.6 + row * 2.6;
                    s.Sphere(RMat.Leaf(Ramp.Leaf), u, v, 3.8, 1.9);
                    s.Sphere(RMat.Fix(cols[(k + row) % 2]), u, v, 5.4, 1.35);
                }
        }

        /// <summary>A row of three round shrubs.</summary>
        static void ShrubRow(RayScene s, int seed)
        {
            s.Shadow(0, 1, 15, 6);
            double[] u = { -8, 0, 8 };
            for (int k = 0; k < 3; k++) s.Sphere(RMat.Leaf(seed % 2 == 0 ? Ramp.Leaf : Ramp.Grass), u[k], 0, 4.6 + (k % 2) * 0.8, 5.0);
        }

        /// <summary>A shrub covered with flowers.</summary>
        static void FlowerShrub(RayScene s, int seed)
        {
            int[] cols = FlowerSets[seed % 4];
            RMat leaf = RMat.Leaf(Ramp.Leaf);
            s.Shadow(0, 1, 10, 7);
            s.Sphere(leaf, -3.5, 0, 5, 5.0); s.Sphere(leaf, 3.5, 1, 4.6, 4.6); s.Sphere(leaf, 0, -2.5, 6.4, 4.8);
            for (int k = 0; k < 16; k++)
            {
                double an = k * 2.399, el = 0.25 + (k % 4) * 0.32;
                s.Sphere(RMat.Fix(cols[k % 2]), Math.Cos(an) * 6.2 * Math.Cos(el), Math.Sin(an) * 5.2 * Math.Cos(el), 5.5 + Math.Sin(el) * 5.0, 1.15);
            }
        }

        /// <summary>Reeds and tall grass: slim leaves of different heights, a few with brown heads.</summary>
        static void Reeds(RayScene s, int seed)
        {
            s.Shadow(0, 0, 8, 5);
            for (int k = 0; k < 12; k++)
            {
                double an = k * 2.1 + seed, r = 1.5 + (k % 4) * 1.6, h = 8 + (k * 7 + seed * 3) % 7;
                double x = Math.Cos(an) * r, y = Math.Sin(an) * r;
                s.Frustum(RMat.Of(k % 3 == 0 ? Ramp.Grass : Ramp.Leaf), 'z', x, y, 0, h, 0.9, 0.2, 4);
                if (k % 4 == 1) s.Frustum(RMat.Of(Ramp.Wood), 'z', x, y, h - 4, 3.6, 0.8, 0.8, 5);
            }
        }

        static void Bin(RayScene s)
        {
            s.Shadow(0, 0, 5, 4);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', 0, 0, 0, 9, 2.9, 3.3, 8);
            s.Frustum(RMat.Of(Ramp.Dark, 1), 'z', 0, 0, 9, 1.6, 3.6, 3.6, 8);
            s.Frustum(RMat.Of(Ramp.Steel, -1), 'z', 0, 0, 3.5, 0.7, 3.1, 3.1, 8);
        }

        static void Tub(RayScene s, int seed)
        {
            s.Shadow(0, 0, 8, 6);
            s.Frustum(RMat.Of(Ramp.Wood), 'z', 0, 0, 0, 6.5, 4.4, 5.0, 10);
            s.Frustum(RMat.Of(Ramp.Wood, -1), 'z', 0, 0, 6.5, 0.8, 5.2, 5.2, 10);
            RMat leaf = RMat.Leaf(Ramp.Leaf);
            s.Sphere(leaf, -1.5, 0, 8.5, 3.4); s.Sphere(leaf, 2, 1.2, 8.2, 3.2); s.Sphere(leaf, 0, -2, 8.8, 3.0);
            Ramp[] fl = { Ramp.Red, Ramp.Yellow, Ramp.Blue, Ramp.White };
            for (int k = 0; k < 6; k++)
            {
                double an = k * 1.1 + seed, rr = 2.6 + (k % 2);
                s.Sphere(RMat.Of(fl[(seed + k) % 4]), Math.Cos(an) * rr, Math.Sin(an) * rr, 10.6 + (k % 3) * 0.7, 1.15);
            }
        }

        // ---------- traffic signs ----------

        /// <summary>
        /// A traffic sign on a pole. It faces the cars it is for: the seed says which way (0 towards +j, 1 towards -j, 2 towards +i, 3 towards -i); from the
        /// other side one sees the plain grey back of it. kind: 0 a stop sign, 1 a speed limit, 2 a crossing.
        /// </summary>
        static Sprite SignSprite(int kind, int o)
        {
            RayScene s = new RayScene();
            if (o == 0) s.Xf = delegate(double u, double v, double z) { return new[] { u, v, z }; };
            else if (o == 1) s.Xf = delegate(double u, double v, double z) { return new[] { u, -v, z }; };
            else if (o == 2) s.Xf = delegate(double u, double v, double z) { return new[] { v, u, z }; };
            else s.Xf = delegate(double u, double v, double z) { return new[] { -v, u, z }; };
            RMat pole = RMat.Of(Ramp.Steel), back = RMat.Of(Ramp.Steel, -1);
            s.Shadow(0, 0, 3, 2.5);
            s.Frustum(pole, 'z', 0, 0, 0, 33, 0.8, 0.7, 5);
            double zc = 32;
            if (kind == 0)
            {
                s.Frustum(back, 'v', 0, zc, 0.2, 0.4, 6.6, 6.6, 8);
                s.Frustum(RMat.Of(Ramp.White), 'v', 0, zc, 0.5, 0.8, 6.8, 6.8, 8);
                s.Frustum(RMat.Of(Ramp.Red, 1), 'v', 0, zc, 0.5, 1.2, 5.8, 5.8, 8);
                s.Box(RMat.Of(Ramp.White, 1), -3.6, 3.6, 1.5, 1.9, zc - 0.8, zc + 0.9);
            }
            else if (kind == 1)
            {
                s.Frustum(back, 'v', 0, zc, 0.2, 0.4, 6.6, 6.6, 12);
                s.Frustum(RMat.Of(Ramp.Red), 'v', 0, zc, 0.5, 0.8, 6.8, 6.8, 12);
                s.Frustum(RMat.Of(Ramp.White), 'v', 0, zc, 0.5, 1.2, 5.0, 5.0, 12);
            }
            else
            {
                s.Box(back, -5.8, 5.8, 0.2, 0.6, zc - 5.8, zc + 5.8);
                s.Box(RMat.Of(Ramp.Blue, 1), -6, 6, 0.5, 1.3, zc - 6, zc + 6);
                s.Hull(RMat.Of(Ramp.White), -4.6, 1.3, zc - 4.6, 4.6, 1.3, zc - 4.6, 0, 1.3, zc + 4.6, -4.6, 1.8, zc - 4.6, 4.6, 1.8, zc - 4.6, 0, 1.8, zc + 4.6);
                s.Hull(RMat.Fix(0x1B1B22), -3.3, 1.8, zc - 3.6, 3.3, 1.8, zc - 3.6, 0, 1.8, zc + 3.2, -3.3, 2.2, zc - 3.6, 3.3, 2.2, zc - 3.6, 0, 2.2, zc + 3.2);
                s.Box(RMat.Of(Ramp.White), -0.7, 0.7, 2.2, 2.6, zc - 2.6, zc + 1.4);
            }
            Sprite sp = s.Render(true);
            if (kind == 1 && o == 0) FaceText(sp, "30", -3.5, 1.9, zc + 2.5, Pal.Shift(0x1B1B22), 1, false);
            if (kind == 1 && o == 2) FaceText(sp, "30", 1.9, 3.5, zc + 2.5, Pal.Shift(0x1B1B22), 1, true);
            return sp;
        }

        /// <summary>
        /// Writes text on a sprite, lying on a face: faceRight false for a face towards +j (the text reads along +i), true for a face towards +i
        /// (it reads along -j). (i, j) is where the text starts, z the height of its top; one text pixel is xs pixels wide.
        /// </summary>
        static void FaceText(Sprite sp, string text, double i, double j, double z, int rgb, int xs, bool faceRight)
        {
            int x0 = sp.Ax + (int)Math.Round(i - j), y0 = sp.Ay + (int)Math.Round((i + j) * 0.5 - z);
            using (Graphics g = Graphics.FromImage(sp.Bmp))
            using (Px p = new Px(g))
                PixelFont.Each(text, delegate(int tx, int ty)
                {
                    for (int k = 0; k < xs; k++)
                    {
                        int c = tx * xs + k;
                        p.P(x0 + c, y0 + ty + (faceRight ? -(c / 2) : c / 2), rgb);
                    }
                });
        }

        static void TableUmbrella(RayScene s, int seed)
        {
            Ramp[] cols = { Ramp.Red, Ramp.Green, Ramp.Blue, Ramp.Orange };
            Ramp cr = cols[seed % 4];
            s.Shadow(2, 1, 18, 12);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', 0, 0, 0, 35, 0.7, 0.6, 6);
            s.Frustum(RMat.Of(Ramp.White), 'z', 0, 0, 11, 1.4, 6.6, 6.6, 10);
            foreach (double[] st in new[] { new[] { -11.0, 5.0 }, new[] { 10.0, -7.0 } })
            {
                s.Frustum(RMat.Of(Ramp.Wood), 'z', st[0], st[1], 0, 6.5, 2.6, 2.8, 8);
                s.Frustum(RMat.Of(Ramp.Dark, 1), 'z', st[0], st[1], 6.5, 1.4, 3.6, 3.6, 8);
            }
            for (int k = 0; k < 8; k++)
            {
                double a0 = k * Math.PI / 4, a1 = (k + 1) * Math.PI / 4, r = 17.0;
                s.Hull(k % 2 == 0 ? RMat.Of(cr, 0) : RMat.Of(Ramp.White), 0, 0, 37.5, Math.Cos(a0) * r, Math.Sin(a0) * r, 29.5, Math.Cos(a1) * r, Math.Sin(a1) * r, 29.5,
                       0, 0, 36.2, Math.Cos(a0) * (r - 0.5), Math.Sin(a0) * (r - 0.5), 28.6, Math.Cos(a1) * (r - 0.5), Math.Sin(a1) * (r - 0.5), 28.6);
            }
        }

        static void Flag(RayScene s, int seed)
        {
            s.Shadow(0, 0, 3, 2.5);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', 0, 0, 0, 82, 0.9, 0.6, 6);
            s.Sphere(RMat.Of(Ramp.Yellow, 1), 0, 0, 83.5, 1.4);
            Ramp a = seed % 2 == 0 ? Ramp.Red : Ramp.Blue;
            for (int k = 0; k < 9; k++)
            {
                double u0 = 1.0 + k * 3.0, wave = Math.Sin(k * 0.6) * 1.5, zt = 78 + wave;
                s.Box(RMat.Of(a), u0, u0 + 3.0, -0.3, 0.3, zt, zt + 2.8);
                s.Box(RMat.Of(Ramp.White, 1), u0, u0 + 3.0, -0.3, 0.3, zt - 2.7, zt);
                s.Box(RMat.Of(a), u0, u0 + 3.0, -0.3, 0.3, zt - 5.4, zt - 2.7);
            }
        }

        // ---------- traffic lights ----------

        const double LampZ0 = 33.2, LampStep = 3.7;

        /// <summary>
        /// A traffic light on a pole: a square housing with three lamps (red above, yellow, green) on the two faces one can see. The left face shows
        /// the light for the traffic along i, the right face the one for the traffic along j; <paramref name="along"/> and <paramref name="across"/>
        /// say which lamp is lit (0 green, 1 yellow, 2 red).
        /// </summary>
        static Sprite MakeLightPole(int along, int across)
        {
            RayScene s = new RayScene();
            RMat dark = RMat.Of(Ramp.Dark, 2);
            s.Shadow(1, 1, 5, 4);
            s.Frustum(RMat.Of(Ramp.Concrete), 'z', 0, 0, 0, 2.2, 2.4, 1.6, 6);
            s.Frustum(dark, 'z', 0, 0, 2, 31.5, 0.9, 0.75, 6);
            s.Box(RMat.Of(Ramp.Dark, 1), -1.9, 1.9, -1.9, 1.9, 31.5, 45.5);
            int[] lampRaw = { Pal.NeonGreen, Pal.NeonYellow, Pal.NeonRed };
            int[] deadRaw = { 0x1C4A32, 0x4A4018, 0x4A1C1C };
            for (int face = 0; face < 2; face++)
            {
                int state = face == 0 ? along : across;
                for (int k = 0; k < 3; k++)                                       // k = 0 red (top), 1 yellow, 2 green
                {
                    int lamp = 2 - k;
                    double zc = 42.4 - k * LampStep;
                    RMat m = state == lamp ? RMat.Lamp(lampRaw[lamp]) : RMat.Fix(deadRaw[lamp]);
                    if (face == 0) { s.Sphere(m, 0, 1.7, zc, 1.25); s.Box(dark, -1.5, 1.5, 1.6, 3.0, zc + 1.0, zc + 1.5); }
                    else { s.Sphere(m, 1.7, 0, zc, 1.25); s.Box(dark, 1.6, 3.0, -1.5, 1.5, zc + 1.0, zc + 1.5); }
                }
            }
            return s.Render(true);
        }

        /// <summary>Where a lamp of a traffic light is on its sprite (for the glow at night): face 0 or 1, k = 0 red, 1 yellow, 2 green.</summary>
        static Point LampSpot(Sprite sp, int face, int k)
        {
            double zc = 42.4 - k * LampStep, i = face == 0 ? 0 : 1.7, j = face == 0 ? 1.7 : 0;
            return new Point(sp.Ax + (int)Math.Round(i - j), sp.Ay + (int)Math.Round((i + j) * 0.5 - zc));
        }

        // ---------- people ----------

        /// <summary>
        /// A person of the city: the very same little worker as in the office (big head, round belly, short legs), seen from the side while walking
        /// toward the street and from behind while walking away. (fx, fy) is the middle of the feet. kind: 0 a citizen, 1 a refuse collector, 2 the cleaner.
        /// </summary>
        static void Citizen(Px p, int style, int kind, int fx, int fy, double di, double dj, double walked, bool walking)
        {
            Facing face;
            if (di < 0 || dj < 0) face = Facing.Up;
            else face = di > 0 ? Facing.Right : Facing.Left;
            if (di == 0 && dj == 0) face = Facing.Down;
            FloorNpc.DrawCitizen(p, style, kind, fx, fy, face, walking ? (int)(walked * 2.6) % 4 : 0);
        }
    }
}
