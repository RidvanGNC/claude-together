// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The building sites at the edge of the city: machines (excavator, dump truck, bulldozer, concrete mixer, tower crane), containers, fences, heaps of sand, pipes,
    // cones, a site cabin, and the tower that is only a concrete frame. Built from a few solids like all other things of the city.
    static partial class WorldArt
    {
        static readonly Ramp[] ContainerCols = { Ramp.Red, Ramp.Blue, Ramp.Green, Ramp.Orange };

        static void SiteProp(RayScene s, int kind, int seed)
        {
            switch (kind)
            {
                case 29: Excavator(s, seed); break;
                case 30: DumpTruck(s); break;
                case 31: Bulldozer(s); break;
                case 32: TowerCrane(s); break;
                case 33: Container(s, seed); break;
                case 34: MixerTruck(s); break;
                case 35: SiteFence(s, seed); break;
                case 36: SandHeap(s, seed); break;
                case 37: PipeStack(s); break;
                case 38: Cones(s); break;
                case 39: SiteCabin(s); break;
            }
        }

        /// <summary>An excavator on tracks: a yellow cab, a boom, a stick and a bucket; the pose (0 to 3) moves the arm, so it seems to dig, lift, turn and tip.</summary>
        static void Excavator(RayScene s, int pose)
        {
            s.Xf = delegate(double u, double v, double z) { return new[] { v, u, z }; };               // the arm points to +j
            RMat track = RMat.Of(Ramp.Dark, 1), yellow = RMat.Of(Ramp.Yellow), dark = RMat.Of(Ramp.Dark, 2), glass = RMat.Glassy(0), steel = RMat.Of(Ramp.Steel);
            s.Shadow(0, 0, 22, 14);
            foreach (double v in new[] { -7.5, 7.5 }) { s.Box(track, -14, 14, v - 2.6, v + 2.6, 0, 6); s.Box(dark, -12, 12, v - 2.8, v + 2.8, 4.5, 5.2); }
            s.Box(yellow, -9, 7, -8, 8, 6, 9);                                                       // the turntable and the body
            s.Box(yellow, -10, 4, -7, 7, 9, 15);
            s.Box(RMat.Of(Ramp.Orange), -10, -5, -6, 6, 15, 17);                                    // the counterweight
            s.Box(yellow, 0, 8, -4.5, 4.5, 9, 22);                                                   // the cab
            s.Box(glass, 6.8, 8.6, -3.6, 3.6, 13, 20.5);
            s.Box(dark, -1, 9.5, -5, 5, 22, 23.2);
            double[][] poses = { new[] { 55.0, -35.0, -70.0 }, new[] { 38.0, -65.0, -20.0 }, new[] { 62.0, -10.0, 15.0 }, new[] { 46.0, -48.0, -45.0 } };
            double a1 = poses[pose][0] * Math.PI / 180, a2 = poses[pose][1] * Math.PI / 180, a3 = poses[pose][2] * Math.PI / 180;
            double px = 8, pz = 10, l1 = 22, l2 = 17, l3 = 8;
            double x1 = px + l1 * Math.Cos(a1), z1 = pz + l1 * Math.Sin(a1);
            double x2 = x1 + l2 * Math.Cos(a1 + a2), z2 = z1 + l2 * Math.Sin(a1 + a2);
            double x3 = x2 + l3 * Math.Cos(a1 + a2 + a3), z3 = z2 + l3 * Math.Sin(a1 + a2 + a3);
            Seg(s, yellow, px, pz, x1, z1, 3.4, 2.2); Seg(s, yellow, x1, z1, x2, z2, 2.4, 2.0); Seg(s, steel, x2, z2, x3, z3, 5.0, 3.2);
            s.Sphere(RMat.Of(Ramp.Dark, 1), px, 0, pz, 2.4);
        }

        /// <summary>A thick line in the plane of the arm of a machine (u forward, z up) between two points, as a solid piece.</summary>
        static void Seg(RayScene s, RMat m, double x0, double z0, double x1, double z1, double w, double th)
        {
            double dx = x1 - x0, dz = z1 - z0, len = Math.Sqrt(dx * dx + dz * dz);
            if (len < 0.1) return;
            double nx = -dz / len * th * 0.5, nz = dx / len * th * 0.5;
            s.Hull(m, x0 + nx, -w / 2, z0 + nz, x0 - nx, -w / 2, z0 - nz, x1 + nx, -w / 2, z1 + nz, x1 - nx, -w / 2, z1 - nz,
                   x0 + nx, w / 2, z0 + nz, x0 - nx, w / 2, z0 - nz, x1 + nx, w / 2, z1 + nz, x1 - nx, w / 2, z1 - nz);
        }

        static void Wheel(RayScene s, double u, double v, double r) { s.Frustum(RMat.Of(Ramp.Dark, 1), 'v', u, r, v - 2.2, 4.4, r, r, 10); s.Frustum(RMat.Of(Ramp.Steel, 1), 'v', u, r, v - 2.4, 4.8, r * 0.45, r * 0.45, 8); }

        /// <summary>A dump truck: an orange cab, a chassis, a tipping bed with a load of earth in it, six wheels. It looks along +i.</summary>
        static void DumpTruck(RayScene s)
        {
            RMat cab = RMat.Of(Ramp.Orange), bed = RMat.Of(Ramp.Yellow, -1), dark = RMat.Of(Ramp.Dark, 2);
            s.Shadow(0, 0, 30, 12);
            s.Box(dark, -26, 24, -6, 6, 4, 8);
            s.Box(cab, 12, 24, -7, 7, 6, 20); s.Box(RMat.Glassy(0), 22.6, 24.4, -5.5, 5.5, 12, 18.5); s.Box(cab, 10, 26, -7.5, 7.5, 20, 22);
            s.Hull(bed, -26, -7, 8, 9, -7, 8, -26, 7, 8, 9, 7, 8, -26, -7, 20, 9, -7, 15, -26, 7, 20, 9, 7, 15);
            s.Hull(RMat.Of(Ramp.Wood), -24, -5.6, 17, 6, -5.6, 13, -24, 5.6, 17, 6, 5.6, 13, -20, -3, 22, 0, -3, 21, -20, 3, 22, 0, 3, 21);
            foreach (double u in new[] { 17.0, -8.0, -20.0 }) foreach (double v in new[] { -7.0, 7.0 }) Wheel(s, u, v, 6.4);
        }

        static void Bulldozer(RayScene s)
        {
            RMat yel = RMat.Of(Ramp.Yellow), dark = RMat.Of(Ramp.Dark, 1);
            s.Shadow(0, 0, 22, 14);
            foreach (double v in new[] { -8.0, 8.0 }) { s.Box(dark, -14, 14, v - 3, v + 3, 0, 8); s.Box(RMat.Of(Ramp.Dark, 2), -12, 12, v - 3.2, v + 3.2, 6.5, 8.2); }
            s.Box(yel, -12, 8, -7, 7, 8, 15);
            s.Box(yel, -2, 8, -5.5, 5.5, 15, 25); s.Box(RMat.Glassy(0), 7, 8.8, -4.5, 4.5, 17, 24);
            foreach (double v in new[] { -5.0, 5.0 }) s.Box(dark, -3, -2, v - 0.5, v + 0.5, 25, 27.5);
            s.Box(dark, -3, 9, -6, 6, 25, 26.2);
            // the blade in front, a little tilted, with arms to the body
            s.Hull(RMat.Of(Ramp.Steel, 1), 20, -13, 2, 22, -13, 2, 20, 13, 2, 22, 13, 2, 17, -13, 16, 19.5, -13, 16, 17, 13, 16, 19.5, 13, 16);
            foreach (double v in new[] { -9.0, 9.0 }) s.Box(yel, 8, 18, v - 1, v + 1, 6, 9);
        }

        /// <summary>A tower crane: a lattice mast, a cab, a long jib with a trolley and hook, a short one with the counterweight. The jib points along +i.</summary>
        static void TowerCrane(RayScene s)
        {
            RMat yel = RMat.Of(Ramp.Yellow), lat = RMat.Of(Ramp.Yellow, -1), steel = RMat.Of(Ramp.Steel, 1);
            s.Shadow(2, 2, 14, 10);
            s.Box(RMat.Of(Ramp.Concrete), -9, 9, -9, 9, 0, 4);
            double h = 112;
            foreach (double u in new[] { -3.5, 3.5 }) foreach (double v in new[] { -3.5, 3.5 }) s.Box(lat, u - 0.8, u + 0.8, v - 0.8, v + 0.8, 4, h);
            for (double z = 8; z < h; z += 9)                                                           // the cross bars
            {
                s.Box(lat, -3.5, 3.5, -3.5, -2.7, z, z + 0.8); s.Box(lat, -3.5, 3.5, 2.7, 3.5, z, z + 0.8);
                s.Box(lat, -3.5, -2.7, -3.5, 3.5, z + 4, z + 4.8); s.Box(lat, 2.7, 3.5, -3.5, 3.5, z + 4, z + 4.8);
            }
            s.Box(yel, -5, 5, -5, 5, h, h + 4);
            s.Box(RMat.Of(Ramp.Orange), 1, 8, -3, 3, h + 4, h + 12);                                     // the cab
            s.Box(RMat.Glassy(0), 7.5, 8.4, -2.4, 2.4, h + 6, h + 11);
            s.Box(yel, -22, 66, -1.8, 1.8, h + 12, h + 15);                                              // the jib
            s.Box(lat, -22, 66, -0.8, 0.8, h + 15, h + 24);
            s.Hull(lat, 66, -0.8, h + 15, 66, 0.8, h + 15, -4, -0.8, h + 30, -4, 0.8, h + 30);
            s.Box(RMat.Of(Ramp.Concrete, -1), -22, -14, -3, 3, h + 6, h + 14);                          // the counterweight
            s.Box(steel, 38, 42, -1.2, 1.2, h + 9, h + 12);                                              // the trolley, the rope and the hook with a load
            s.Box(steel, 39.7, 40.3, -0.3, 0.3, h - 24, h + 9);
            s.Box(RMat.Of(Ramp.Red), 36, 44, -3, 3, h - 30, h - 24);
            s.Sphere(RMat.Lamp(Pal.NeonRed), -4, 0, h + 31, 1.4);
        }

        static void Container(RayScene s, int seed)
        {
            Ramp c = ContainerCols[seed % ContainerCols.Length];
            if (seed % 2 == 1) s.Xf = delegate(double u, double v, double z) { return new[] { v, u, z }; };
            RMat body = RMat.Of(c), rib = RMat.Of(c, -1);
            s.Shadow(0, 0, 22, 9);
            s.Box(body, -20, 20, -7, 7, 0, 15);
            for (double u = -18; u < 19; u += 3.6) s.Box(rib, u, u + 1.4, -7.5, 7.5, 1, 14);
            s.Box(RMat.Of(Ramp.Steel), -20, -19, -7.4, 7.4, 0, 15);
            if (seed % 3 == 0) s.Box(body, -14, 14, -6.5, 6.5, 15, 29);                                   // another on top
        }

        static void MixerTruck(RayScene s)
        {
            RMat cab = RMat.Of(Ramp.Orange), dark = RMat.Of(Ramp.Dark, 2), drum = RMat.Of(Ramp.White);
            s.Shadow(0, 0, 30, 11);
            s.Box(dark, -26, 22, -6, 6, 4, 8);
            s.Box(cab, 12, 24, -6.5, 6.5, 6, 19); s.Box(RMat.Glassy(0), 22.6, 24.4, -5, 5, 11, 17.5);
            s.Frustum(drum, 'u', 0, 17, -24, 34, 7.6, 3.0, 10);                                           // the drum, tilted: wider at the back
            s.Frustum(RMat.Of(Ramp.Orange), 'u', 0, 17, -24, 6, 7.9, 7.9, 10);
            s.Frustum(RMat.Of(Ramp.Orange), 'u', 0, 17, -12, 5, 6.6, 6.2, 10);
            s.Box(RMat.Of(Ramp.Steel), -34, -22, -1.2, 1.2, 10, 12);                                       // the chute
            foreach (double u in new[] { 17.0, -10.0, -19.0 }) foreach (double v in new[] { -6.5, 6.5 }) Wheel(s, u, v, 6.0);
        }

        /// <summary>A barrier round the site: red and white boards on posts, a mesh above; one tile long along i (the seed turns some the other way).</summary>
        static void SiteFence(RayScene s, int seed)
        {
            if (seed % 2 == 1) s.Xf = delegate(double u, double v, double z) { return new[] { v, u, z }; };          // variant 1 runs along j
            RMat post = RMat.Of(Ramp.Steel), red = RMat.Of(Ramp.Red), white = RMat.Of(Ramp.White), mesh = RMat.Of(Ramp.Orange);
            mesh.NoOutline = true;
            foreach (double u in new[] { -11.5, 0.0, 11.5 }) s.Box(post, u - 0.7, u + 0.7, -0.7, 0.7, 0, 15);
            for (int k = 0; k < 4; k++) s.Box(k % 2 == 0 ? red : white, -12, 12, -0.9, 0.9, 1 + k * 1.9, 2.9 + k * 1.9);
            for (double u = -11; u <= 11; u += 2.8) s.Box(mesh, u, u + 0.45, -0.3, 0.3, 9, 14.5);
            s.Box(mesh, -12, 12, -0.3, 0.3, 14, 14.8);
        }

        static void SandHeap(RayScene s, int seed)
        {
            s.Shadow(1, 1, 13, 9);
            Ramp r = seed % 2 == 0 ? Ramp.Sand : Ramp.Stone;
            s.Frustum(RMat.Of(r), 'z', 0, 0, 0, 5, 12, 9.5, 12);
            s.Frustum(RMat.Of(r), 'z', 0, 0, 4.5, 5.5, 9.6, 5.5, 12);
            s.Frustum(RMat.Of(r), 'z', 1, 0, 9.5, 3.5, 5.4, 1.2, 10);
        }

        static void PipeStack(RayScene s)
        {
            RMat pipe = RMat.Of(Ramp.Concrete);
            s.Shadow(0, 0, 19, 11);
            for (int row = 0; row < 3; row++)
                for (int k = 0; k < 3 - row; k++)
                    s.Frustum(pipe, 'u', -9 + row * 4.5 + k * 9 + 4.5 - 4.5 + 4.5, 5.2 + row * 8.2, -16, 32, 4.6, 4.6, 10);
        }

        static void Cones(RayScene s)
        {
            foreach (double[] c in new[] { new[] { -7.0, -3.0 }, new[] { 0.0, 3.0 }, new[] { 7.0, -2.0 } })
            {
                s.Box(RMat.Of(Ramp.Dark, 2), c[0] - 3, c[0] + 3, c[1] - 3, c[1] + 3, 0, 1);
                s.Frustum(RMat.Of(Ramp.Orange), 'z', c[0], c[1], 1, 8, 2.6, 0.9, 8);
                s.Frustum(RMat.Of(Ramp.White), 'z', c[0], c[1], 4, 1.6, 1.9, 1.7, 8);
            }
        }

        static void SiteCabin(RayScene s)
        {
            RMat wall = RMat.Of(Ramp.Steel, 1), roof = RMat.Of(Ramp.Steel, 2);
            s.Shadow(1, 1, 22, 13);
            s.Box(RMat.Of(Ramp.Dark, 2), -17, 17, -9, 9, 0, 3);
            s.Box(wall, -18, 18, -10, 10, 3, 20);
            s.Box(roof, -19, 19, -11, 11, 20, 22);
            s.Box(RMat.Glassy(0), -12, -4, 9.8, 10.6, 10, 17); s.Box(RMat.Glassy(0), 4, 12, 9.8, 10.6, 10, 17);
            s.Box(RMat.Of(Ramp.Blue), -2, 2, 9.8, 10.6, 3, 16);
            s.Box(RMat.Of(Ramp.White), -8, 0, -4, 4, 22, 26);                                              // the air conditioner
        }

        // ---------- the tower that is only a frame ----------

        /// <summary>
        /// A tower under construction: a concrete frame, floor after floor (columns and slabs, one can see through it), reinforcing bars sticking out of the top
        /// columns, scaffolding on the front with a green net over the lower floors.
        /// </summary>
        static void FrameTower(Iso g, CityBuilding b, double H)
        {
            int floors = b.Floors;
            double fh = b.FloorH;
            g.Box(b.I0 - 0.1, b.J0 - 0.1, 0, b.W + 0.2, b.D + 0.2, 3, Ramp.Concrete);                     // the foundation slab
            double cs = 0.14;                                                                              // the width of a column in tiles
            for (int f = 0; f < floors; f++)
            {
                double z0 = f * fh + (f == 0 ? 3 : 0), z1 = (f + 1) * fh - 2.5;
                for (int cj = 0; cj < 3; cj++)
                    for (int ci = 0; ci < 4; ci++)
                    {
                        double ci0 = b.I0 + 0.05 + ci * (b.W - 0.1 - cs) / 3.0, cj0 = b.J0 + 0.05 + cj * (b.D - 0.1 - cs) / 2.0;
                        g.Box(ci0, cj0, z0, cs, cs, (int)(z1 - z0), Ramp.Concrete);
                    }
                bool last = f == floors - 1;
                if (last && b.Seed % 2 == 0) g.Box(b.I0, b.J0, z1, b.W * 0.55, b.D, 2, Ramp.Concrete);       // the top slab is only half poured
                else g.Box(b.I0, b.J0, z1, b.W, b.D, 3, Ramp.Concrete);
            }
            // the bars that stick up out of the top columns
            int topZ = (int)(floors * fh - 2.5 + 3);
            for (int cj = 0; cj < 3; cj++)
                for (int ci = 0; ci < 4; ci++)
                {
                    double ci0 = b.I0 + 0.12 + ci * (b.W - 0.1 - cs) / 3.0, cj0 = b.J0 + 0.12 + cj * (b.D - 0.1 - cs) / 2.0;
                    int x = g.X(ci0, cj0), y = g.Y(ci0, cj0, topZ);
                    g.P.R(x, y - 8, 1, 8, C(Ramp.Steel, 1)); g.P.R(x + 1, y - 7, 1, 7, C(Ramp.Steel, 2));
                }
            // scaffolding on the front: poles, a plank at every floor, and a net over the lower floors
            double sj = b.J0 + b.D + 0.12;
            int lower = Math.Min(floors, 3);
            for (int k = 0; k <= 6; k++)
            {
                double si = b.I0 + b.W * k / 6.0;
                g.Box(si - 0.03, sj - 0.03, 0, 0.06, 0.06, (int)(floors * fh), Ramp.Steel);
            }
            for (int f = 1; f <= floors; f++) g.Box(b.I0, sj - 0.02, f * fh - 3, b.W, 0.1, 2, Ramp.Wood);
            int xW = g.X(b.I0, sj), yW = g.Y(b.I0, sj, 0), cols = (int)Math.Round(b.W * Iso.HW);
            for (int c = 0; c < cols; c++) g.P.RA(xW + c, yW + c / 2 - (int)(lower * fh), 1, (int)(lower * fh), Pal.Shift(0x3E8E4A), 95);
        }
    }
}
