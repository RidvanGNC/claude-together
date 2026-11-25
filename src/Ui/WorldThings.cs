// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    /// <summary>Trees, things on the pavement (lamps, signs, benches, tables), the traffic lights, the vehicles and the people of the city.</summary>
    static partial class WorldArt
    {
        // ---------- trees ----------

        static Sprite MakeTree(int kind, int seed)
        {
            Iso g; Graphics gr; Px p;
            Sprite s = NewSprite(-44, -112, 44, 12, out g, out gr, out p);
            int cx = s.Ax, by = s.Ay;
            p.RA(cx - 20, by - 5, 44, 12, 0x000000, 50);
            p.RA(cx - 14, by - 4, 32, 8, 0x000000, 35);
            if (kind == 1)                                                   // a pine: tiers of needles
            {
                p.R(cx - 2, by - 18, 5, 18, C(Ramp.Wood, 1)); p.R(cx - 2, by - 18, 2, 18, C(Ramp.Wood, 2));
                for (int t = 0; t < 5; t++)
                {
                    int w = 28 - t * 5, y = by - 16 - t * 13;
                    for (int r = 0; r < 17; r++)
                    {
                        int half = (r * w) / 34 + 1;
                        Ramp rp = Ramp.Pine;
                        int tone = r < 5 ? 3 : (r < 11 ? 2 : 1);
                        p.R(cx - half, y - 17 + r, half * 2, 1, C(rp, tone));
                        p.R(cx + half / 2, y - 17 + r, half - half / 2, 1, C(rp, Math.Max(0, tone - 1)));
                        if (r % 5 == 4) p.R(cx - half, y - 17 + r, half * 2, 1, C(rp, 0));
                    }
                }
                p.R(cx, by - 92, 1, 4, C(Ramp.Pine, 3));
            }
            else
            {
                Ramp lr = kind == 2 ? Ramp.Autumn : Ramp.Leaf;
                double sc = kind == 3 ? 0.72 : 1.0 + (seed % 3) * 0.07;
                int th = (int)(20 * sc);
                p.R(cx - 2, by - th, 5, th, C(Ramp.Wood, 1)); p.R(cx - 2, by - th, 2, th, C(Ramp.Wood, 2)); p.R(cx - 4, by - 3, 9, 3, C(Ramp.Wood, 1));
                p.R(cx + 2, by - th + 4, 4, 2, C(Ramp.Wood, 1)); p.R(cx - 6, by - th + 8, 4, 2, C(Ramp.Wood, 2));
                int[][] blobs = { new[] { -22, -48, 30, 26 }, new[] { 0, -52, 32, 28 }, new[] { -9, -72, 32, 28 }, new[] { 10, -42, 26, 24 }, new[] { -28, -64, 26, 24 }, new[] { 8, -66, 26, 24 } };
                foreach (int[] bl in blobs)
                {
                    int x = cx + (int)(bl[0] * sc), y = by + (int)((bl[1] + 12) * sc) - (int)(8 * sc), w = (int)(bl[2] * sc), h = (int)(bl[3] * sc);
                    p.E(x, y + 2, w, h, C(lr, 0));
                    p.E(x, y, w, h, C(lr, 1));
                    p.E(x + 1, y, w - 4, h - 5, C(lr, 2));
                    p.E(x + 3, y + 1, w / 2, h / 3, C(lr, 3));
                }
                for (int k = 0; k < 26; k++)
                {
                    int dx = (int)((City.Hash(seed, k, 3) % 56 - 28) * sc), dy = (int)(-(City.Hash(seed, k, 4) % 56 + 16) * sc);
                    p.R(cx + dx, by + dy, 2, 2, C(lr, k % 3 == 0 ? 3 : 0));
                }
                if (kind == 0 && seed % 3 == 1) for (int k = 0; k < 6; k++) p.P(cx - 14 + City.Hash(seed, k, 9) % 30, by - 40 - City.Hash(seed, k, 8) % 30, C(Ramp.Red, 3));
            }
            FinishSprite(s, gr, p);
            return s;
        }

        // ---------- small things on the ground ----------

        static Sprite MakeProp(int kind, int seed)
        {
            Iso g; Graphics gr; Px p;
            Sprite s = NewSprite(-34, -100, 34, 16, out g, out gr, out p);
            g.Ox = s.Ax; g.Oy = s.Ay;
            switch (kind)
            {
                case 0: Bench(g, p); break;
                case 1: Lamp(g, p); break;
                case 2: case 3: Hedge(g, p, kind == 2, seed); break;
                case 4: Bush(g, p, s, seed); break;
                case 5: g.Box(-0.13, -0.13, 0, 0.26, 0.26, 11, Ramp.Steel); g.Box(-0.15, -0.15, 11, 0.3, 0.3, 2, Ramp.Dark); break;
                case 6: Tub(g, p, s, seed); break;
                case 7: StopSign(g, p); break;
                case 8: TableUmbrella(g, p, seed); break;
                case 9: SpeedSign(g, p); break;
                case 10: CrossingSign(g, p); break;
                case 12: Flag(g, p, seed); break;
                default: break;
            }
            FinishSprite(s, gr, p);
            return s;
        }

        static void Bench(Iso g, Px p)
        {
            g.Box(-0.34, -0.1, 0, 0.07, 0.2, 5, Ramp.Dark); g.Box(0.27, -0.1, 0, 0.07, 0.2, 5, Ramp.Dark);
            for (int k = 0; k < 3; k++) g.Box(-0.4, -0.17 + k * 0.1, 5, 0.8, 0.09, 2, Ramp.Wood);
            g.Box(-0.4, -0.2, 7, 0.8, 0.05, 3, Ramp.Wood); g.Box(-0.4, -0.2, 11, 0.8, 0.05, 3, Ramp.Wood);
            g.Box(-0.4, -0.2, 7, 0.05, 0.05, 7, Ramp.Dark); g.Box(0.35, -0.2, 7, 0.05, 0.05, 7, Ramp.Dark);
        }

        static void Lamp(Iso g, Px p)
        {
            g.Box(-0.2, -0.2, 0, 0.4, 0.4, 3, Ramp.Concrete);
            g.Box(-0.05, -0.05, 3, 0.1, 0.1, 54, Ramp.Dark);
            g.Box(-0.05, -0.05, 55, 0.5, 0.08, 3, Ramp.Dark);                        // the arm reaches along i
            g.Box(0.32, -0.12, 51, 0.3, 0.26, 4, Ramp.Steel);
            int hx = g.X(0.47, 0.0), hy = g.Y(0.47, 0.0, 51);
            bool on = Pal.Night;
            g.P.R(hx - 3, hy + 2, 7, 2, on ? Pal.LampLight : C(Ramp.White, 3));
            g.P.R(hx - 2, hy + 4, 5, 1, on ? Pal.LampLight : C(Ramp.White, 2));
        }

        static void Hedge(Iso g, Px p, bool alongI, int seed)
        {
            if (alongI) g.Box(-0.5, -0.18, 0, 1.0, 0.36, 11, Ramp.Leaf); else g.Box(-0.18, -0.5, 0, 0.36, 1.0, 11, Ramp.Leaf);
            for (int k = 0; k < 16; k++) p.P(g.Ox - 18 + City.Hash(seed, k, 1) % 36, g.Oy - 3 - City.Hash(seed, k, 2) % 12, C(Ramp.Leaf, k % 3 == 0 ? 3 : 0));
        }

        static void Bush(Iso g, Px p, Sprite s, int seed)
        {
            int cx = s.Ax, by = s.Ay;
            p.RA(cx - 11, by - 3, 24, 8, 0x000000, 45);
            p.E(cx - 11, by - 14, 22, 15, C(Ramp.Leaf, 0)); p.E(cx - 11, by - 15, 22, 14, C(Ramp.Leaf, 1));
            p.E(cx - 8, by - 18, 16, 12, C(Ramp.Leaf, 2)); p.E(cx - 4, by - 19, 9, 6, C(Ramp.Leaf, 3));
            if (seed % 2 == 0) { p.R(cx - 6, by - 11, 2, 2, C(Ramp.Red, 3)); p.R(cx + 4, by - 9, 2, 2, C(Ramp.Yellow, 3)); p.R(cx, by - 14, 2, 2, C(Ramp.Red, 3)); }
        }

        static void Tub(Iso g, Px p, Sprite s, int seed)
        {
            g.Box(-0.22, -0.22, 0, 0.44, 0.44, 7, Ramp.Wood);
            int[] fl = { Pal.Raw(Ramp.Red, 3), Pal.Raw(Ramp.Yellow, 3), Pal.Raw(Ramp.Blue, 3), Pal.Raw(Ramp.White, 3) };
            for (int k = 0; k < 9; k++) { int x = s.Ax - 9 + City.Hash(seed, k, 5) % 18, y = s.Ay - 11 - City.Hash(seed, k, 6) % 7; p.R(x, y, 2, 2, Pal.Shift(fl[City.Hash(seed, k, 7) % 4])); p.P(x, y + 2, C(Ramp.Leaf, 2)); }
        }

        // ---------- traffic signs ----------

        static void Plate(Iso g, double i, double j, int z, int w, int h, Func<int, int, int> tex, int rgb)
        {
            g.FaceL(i - w / 48.0, j, z, w / 24.0, h, rgb, tex);
        }

        static void StopSign(Iso g, Px p)
        {
            g.Box(-0.04, -0.04, 0, 0.08, 0.08, 40, Ramp.Steel);
            Plate(g, 0.0, 0.05, 28, 16, 16, delegate(int c, int r) { int e = Math.Min(Math.Min(c, 15 - c), Math.Min(r, 15 - r)); return (Math.Min(c, 15 - c) + Math.Min(r, 15 - r) < 4) ? -2 : (e == 0 ? Pal.Shift(0xFFFFFF) : -1); }, C(Ramp.Red, 3));
            g.ShearText("STOP", g.X(-0.33, 0.05) + 1, g.Y(-0.33, 0.05, 28) - 11, Pal.Shift(0xFFFFFF));
        }

        static void SpeedSign(Iso g, Px p)
        {
            g.Box(-0.04, -0.04, 0, 0.08, 0.08, 40, Ramp.Steel);
            Plate(g, 0.0, 0.05, 28, 16, 16, delegate(int c, int r)
            {
                double dx = c - 7.5, dy = r - 7.5, d = Math.Sqrt(dx * dx + dy * dy);
                if (d > 8.2) return -2;
                if (d > 6.2) return Pal.Shift(Pal.Raw(Ramp.Red, 3));
                return Pal.Shift(0xFFFFFF);
            }, C(Ramp.White, 3));
            g.ShearText("30", g.X(-0.31, 0.05) + 3, g.Y(-0.31, 0.05, 28) - 11, Pal.Shift(0x1B1B22));
        }

        static void CrossingSign(Iso g, Px p)
        {
            g.Box(-0.04, -0.04, 0, 0.08, 0.08, 40, Ramp.Steel);
            Plate(g, 0.0, 0.05, 28, 16, 16, delegate(int c, int r)
            {
                if (c == 0 || r == 0 || c == 15 || r == 15) return Pal.Shift(0xFFFFFF);
                bool tri = (r >= 3 && r <= 12) && Math.Abs(c - 7.5) <= (r - 2) * 0.55 + 0.3;
                if (tri && (Math.Abs(c - 7.5) >= (r - 2) * 0.55 - 0.9 || r == 12)) return Pal.Shift(0x1B1B22);
                if (c == 7 && r >= 6 && r <= 10) return Pal.Shift(0x1B1B22);
                if (r == 7 && c >= 5 && c <= 9) return Pal.Shift(0x1B1B22);
                return -1;
            }, C(Ramp.Blue, 3));
        }

        static void TableUmbrella(Iso g, Px p, int seed)
        {
            Ramp[] cols = { Ramp.Red, Ramp.Green, Ramp.Blue, Ramp.Orange };
            Ramp cr = cols[seed % 4];
            g.Box(-0.03, -0.03, 0, 0.06, 0.06, 26, Ramp.Steel);
            g.Box(-0.2, -0.2, 11, 0.4, 0.4, 2, Ramp.White);                          // the table top
            g.Box(-0.34, 0.1, 0, 0.16, 0.16, 8, Ramp.Wood); g.Box(0.2, -0.3, 0, 0.16, 0.16, 8, Ramp.Wood);        // two stools
            g.Box(-0.34, 0.1, 8, 0.16, 0.16, 2, Ramp.Dark); g.Box(0.2, -0.3, 8, 0.16, 0.16, 2, Ramp.Dark);
            // the sunshade: a flat cone of stripes
            Point apex = g.Pt(0, 0, 36);
            for (int k = 0; k < 8; k++)
            {
                double a0 = k * Math.PI / 4, a1 = (k + 1) * Math.PI / 4;
                Point q0 = g.Pt(0.62 * Math.Cos(a0), 0.62 * Math.Sin(a0), 26), q1 = g.Pt(0.62 * Math.Cos(a1), 0.62 * Math.Sin(a1), 26);
                g.Poly(k % 2 == 0 ? C(cr, 2) : C(Ramp.White, 2), apex, q0, q1);
            }
        }

        static void Flag(Iso g, Px p, int seed)
        {
            g.Box(-0.03, -0.03, 0, 0.06, 0.06, 92, Ramp.Steel);
            int x = g.X(0, 0), y = g.Y(0, 0, 88);
            Ramp a = seed % 2 == 0 ? Ramp.Red : Ramp.Blue;
            for (int c = 0; c < 26; c++)
            {
                int wave = (int)Math.Round(Math.Sin(c * 0.45) * 2);
                p.R(x + 2 + c, y + wave, 1, 7, C(a, 2));
                p.R(x + 2 + c, y + wave + 3, 1, 2, C(Ramp.White, 3));
                p.P(x + 2 + c, y + wave, C(a, 3));
            }
        }

        // ---------- traffic lights ----------

        static Sprite MakeLightPole()
        {
            Iso g; Graphics gr; Px p;
            Sprite s = NewSprite(-18, -76, 18, 10, out g, out gr, out p);
            g.Ox = s.Ax; g.Oy = s.Ay;
            g.Box(-0.07, -0.07, 0, 0.14, 0.14, 3, Ramp.Concrete);
            g.Box(-0.04, -0.04, 3, 0.08, 0.08, 40, Ramp.Dark);
            // an upright housing with three lamps, one above the other, on both walls one can see
            g.Box(-0.12, -0.12, 38, 0.24, 0.24, 30, Ramp.Dark);
            g.Box(-0.14, -0.14, 67, 0.28, 0.28, 2, Ramp.Dark);
            FinishSprite(s, gr, p);
            return s;
        }

        /// <summary>The three lamps of a traffic light on a pole at the pixel (x, y) of the ground: red above, yellow, green below; the lit one shines.</summary>
        static void LightLamps(Px p, int x, int y, int lightAlong, int lightAcross)
        {
            int[] lampRaw = { Pal.NeonGreen, Pal.NeonYellow, Pal.NeonRed };
            int[] deadRaw = { 0x1C4A32, 0x4A4018, 0x4A1C1C };
            // the left wall of the housing shows the light for traffic along i, the right wall the light for traffic along j
            for (int side = 0; side < 2; side++)
            {
                int state = side == 0 ? lightAlong : lightAcross;
                int bx = side == 0 ? x - 6 : x + 1;
                for (int k = 0; k < 3; k++)                  // k = 0 red (top), 1 yellow, 2 green
                {
                    int lamp = 2 - k;                        // index into lampRaw: 2 red, 1 yellow, 0 green
                    int ly = y - 65 + k * 9 - (side == 0 ? 0 : 0) + (side == 0 ? 3 : 0) - (side == 0 ? 3 : 0);
                    bool on = state == lamp;
                    p.R(bx, ly + (side == 0 ? 0 : 0), 5, 6, 0x0A0B0E);
                    p.R(bx + 1, ly + 1, 3, 4, on ? lampRaw[lamp] : Pal.Shift(deadRaw[lamp]));
                    if (on) { p.P(bx + 1, ly + 1, 0xFFFFFF); if (Pal.Night) p.RA(bx - 3, ly - 2, 11, 10, lampRaw[lamp], 70); }
                }
            }
        }

        // ---------- vehicles ----------

        sealed class VCar
        {
            public Iso G;
            public double Ci, Cj, L, W;
            public int Axis, Dir;

            /// <summary>A place on the vehicle (u forward along its way, v across to the side we see, z up) as a pixel of the picture.</summary>
            public Point S(double u, double v, double z)
            {
                double along = Dir * (u - L / 2), across = v - W / 2;
                double i = Axis == 0 ? Ci + along : Ci + across, j = Axis == 0 ? Cj + across : Cj + along;
                return G.Pt(i, j, z);
            }

            public void Quad(int rgb, double[][] pts)
            {
                Point[] q = new Point[pts.Length];
                for (int k = 0; k < pts.Length; k++) q[k] = S(pts[k][0], pts[k][1], pts[k][2]);
                G.Poly(rgb, q);
            }

            public double UVis { get { return Dir > 0 ? L : 0; } }          // the end of the vehicle one can see
            public int SideTone { get { return Axis == 0 ? 2 : 1; } }
            public int EndTone { get { return Axis == 0 ? 1 : 2; } }

            /// <summary>A box: the side and the end one can see, and the top.</summary>
            public void Box(double u0, double u1, double v0, double v1, double z0, double z1, Ramp r)
            {
                double ue = Dir > 0 ? u1 : u0;
                Quad(C(r, SideTone), new[] { new[] { u0, v1, z0 }, new[] { u1, v1, z0 }, new[] { u1, v1, z1 }, new[] { u0, v1, z1 } });
                Quad(C(r, EndTone), new[] { new[] { ue, v0, z0 }, new[] { ue, v1, z0 }, new[] { ue, v1, z1 }, new[] { ue, v0, z1 } });
                Quad(C(r, 3), new[] { new[] { u0, v0, z1 }, new[] { u1, v0, z1 }, new[] { u1, v1, z1 }, new[] { u0, v1, z1 } });
            }

            /// <summary>A window on the side we see.</summary>
            public void SideGlass(double u0, double u1, double z0, double z1, double slopeFront, double slopeRear, bool lit)
            {
                int rgb = lit ? Pal.WarmLight : C(Ramp.Glass, 2);
                // slopes shorten the glass at the top: the front (larger u) and the rear
                Quad(rgb, new[] { new[] { u0, W, z0 }, new[] { u1, W, z0 }, new[] { u1 - slopeFront, W, z1 }, new[] { u0 + slopeRear, W, z1 } });
            }
        }

        static void Wheel(Px p, Point c, int r)
        {
            p.E(c.X - r - 1, c.Y - r - 1, r * 2 + 3, r * 2 + 3, C(Ramp.Dark, 0));
            p.E(c.X - r, c.Y - r, r * 2 + 1, r * 2 + 1, C(Ramp.Dark, 2));
            p.E(c.X - r / 2, c.Y - r / 2, r + 1, r + 1, C(Ramp.Steel, 3));
            p.P(c.X, c.Y, C(Ramp.Steel, 1));
        }

        static readonly Ramp[] CarRamps = { Ramp.Red, Ramp.Blue, Ramp.Yellow, Ramp.Green, Ramp.White, Ramp.Steel, Ramp.Orange, Ramp.Dark };

        static void Vehicle(Iso g, CityCar c, long ms)
        {
            Px p = g.P;
            VCar v = new VCar();
            v.G = g; v.Ci = c.I; v.Cj = c.J; v.Axis = c.Axis; v.Dir = c.Dir;
            // sizes in tile fractions along the vehicle (u) and across it (v); heights in pixels
            double L = c.Len, W = c.Width;
            v.L = L; v.W = W;
            Ramp col = c.Kind == 3 ? Ramp.Yellow : (c.Kind == 4 ? Ramp.White : (c.Kind == 5 ? new[] { Ramp.Orange, Ramp.Blue, Ramp.Red, Ramp.Green }[c.Style % 4] : CarRamps[c.Style % 8]));
            Point ctr = v.S(L / 2, W / 2, 0);
            // the shadow on the road
            p.RA(ctr.X - (int)(L * 22), ctr.Y - 2, (int)(L * 44) + 4, 9, 0x000000, 55);
            double uvis = v.UVis;
            bool frontVisible = c.Dir > 0;
            if (c.Kind == 5)                                              // a bus
            {
                v.Box(0, L, 0, W, 4, 26, col);
                // a band of windows along the side, a front window, doors, a stripe
                for (double u = 0.15; u < L - 0.3; u += 0.4) v.Quad(C(Ramp.Glass, 2), new[] { new[] { u, W, 15 }, new[] { u + 0.34, W, 15 }, new[] { u + 0.34, W, 23 }, new[] { u, W, 23 } });
                v.Quad(C(Ramp.White, 3), new[] { new[] { 0.0, W, 11 }, new[] { L, W, 11 }, new[] { L, W, 13 }, new[] { 0.0, W, 13 } });
                double du = 0.42 * L;
                v.Quad(C(Ramp.Glass, 1), new[] { new[] { du, W, 4 }, new[] { du + 0.3, W, 4 }, new[] { du + 0.3, W, 22 }, new[] { du, W, 22 } });
                v.Quad(C(Ramp.Glass, 2), new[] { new[] { uvis, 0.06, 13 }, new[] { uvis, W - 0.06, 13 }, new[] { uvis, W - 0.06, 24 }, new[] { uvis, 0.06, 24 } });
                v.Quad(C(Ramp.Dark, 1), new[] { new[] { uvis, 0.12, 24.5 }, new[] { uvis, W - 0.12, 24.5 }, new[] { uvis, W - 0.12, 26 }, new[] { uvis, 0.12, 26 } });
                foreach (double wu in new[] { 0.3, L - 0.35, L - 0.8 }) { if (wu < 0.2 || wu > L - 0.1) continue; Wheel(p, v.S(wu, W, 5), 5); }
            }
            else if (c.Kind == 2)                                         // a van
            {
                v.Box(0, L, 0.01, W, 4, 11, col);
                v.Box(0.0, L * 0.78, 0.0, W, 11, 26, col);
                v.Quad(C(Ramp.Glass, 2), new[] { new[] { L * 0.78, 0.05, 14 }, new[] { L * 0.78, W - 0.05, 14 }, new[] { L * 0.9, W - 0.05, 12 }, new[] { L * 0.9, 0.05, 12 } });
                v.Quad(C(Ramp.Glass, 2), new[] { new[] { L * 0.62, W, 16 }, new[] { L * 0.76, W, 16 }, new[] { L * 0.76, W, 24 }, new[] { L * 0.62, W, 24 } });
                v.Quad(C(col, 1), new[] { new[] { L * 0.3, W, 6 }, new[] { L * 0.31, W, 6 }, new[] { L * 0.31, W, 24 }, new[] { L * 0.3, W, 24 } });
                foreach (double wu in new[] { 0.28, L - 0.3 }) Wheel(p, v.S(wu, W, 5), 5);
            }
            else if (c.Kind == 6)                                         // a pickup with an open bed
            {
                v.Box(0, L, 0.01, W, 4, 12, col);
                v.Box(L * 0.58, L * 0.95, 0.04, W - 0.04, 12, 21, col);
                v.SideGlass(L * 0.6, L * 0.93, 12.5, 20, 0.07, 0.04, false);
                v.Quad(C(Ramp.Glass, 2), new[] { new[] { L * 0.95, 0.07, 12 }, new[] { L * 0.95, W - 0.07, 12 }, new[] { L * 0.95, W - 0.07, 20 }, new[] { L * 0.95, 0.07, 20 } });
                v.Quad(C(Ramp.Dark, 1), new[] { new[] { 0.0, 0.05, 12.2 }, new[] { L * 0.55, 0.05, 12.2 }, new[] { L * 0.55, W - 0.05, 12.2 }, new[] { 0.0, W - 0.05, 12.2 } });
                v.Quad(C(col, 2), new[] { new[] { 0.0, W, 12 }, new[] { L * 0.55, W, 12 }, new[] { L * 0.55, W, 17 }, new[] { 0.0, W, 17 } });
                foreach (double wu in new[] { 0.26, L - 0.28 }) Wheel(p, v.S(wu, W, 5), 5);
            }
            else                                                          // a saloon, a hatchback, a taxi, a police car
            {
                bool hatch = c.Kind == 1;
                v.Box(0, L, 0, W, 4, 12, col);
                // a darker line under the doors and a lighter edge on the bonnet
                v.Quad(C(col, 1), new[] { new[] { 0.0, W, 4 }, new[] { L, W, 4 }, new[] { L, W, 6 }, new[] { 0.0, W, 6 } });
                double cu0 = hatch ? 0.14 * L : 0.2 * L, cu1 = 0.66 * L, rise = 21;
                // the cabin: a roof, a glass side with pillars, a windscreen and a rear window
                double fs = 0.1 * L + 0.04, rs = hatch ? 0.05 : 0.09 * L + 0.04;
                v.Quad(C(col, 3), new[] { new[] { cu0 + rs, 0.07, rise }, new[] { cu1 - fs, 0.07, rise }, new[] { cu1 - fs, W - 0.07, rise }, new[] { cu0 + rs, W - 0.07, rise } });
                v.Quad(C(col, c.Dir > 0 ? 1 : 2), new[] { new[] { cu0, W - 0.01, 12 }, new[] { cu1, W - 0.01, 12 }, new[] { cu1 - fs, W - 0.01, rise }, new[] { cu0 + rs, W - 0.01, rise } });
                double mid = (cu0 + cu1) / 2;
                v.Quad(C(Ramp.Glass, 2), new[] { new[] { cu0 + 0.07, W, 13 }, new[] { mid - 0.03, W, 13 }, new[] { mid - 0.03, W, rise - 1.5 }, new[] { cu0 + rs + 0.06, W, rise - 1.5 } });
                v.Quad(C(Ramp.Glass, 2), new[] { new[] { mid + 0.03, W, 13 }, new[] { cu1 - 0.06, W, 13 }, new[] { cu1 - fs - 0.04, W, rise - 1.5 }, new[] { mid + 0.03, W, rise - 1.5 } });
                // the windscreen and the rear window (the end one cannot see is skipped)
                if (c.Dir > 0) v.Quad(C(Ramp.Glass, 3), new[] { new[] { cu1, 0.06, 12 }, new[] { cu1, W - 0.06, 12 }, new[] { cu1 - fs, W - 0.06, rise }, new[] { cu1 - fs, 0.06, rise } });
                else v.Quad(C(Ramp.Glass, 1), new[] { new[] { cu0, 0.06, 12 }, new[] { cu0, W - 0.06, 12 }, new[] { cu0 + rs, W - 0.06, rise }, new[] { cu0 + rs, 0.06, rise } });
                if (c.Kind == 3)                                          // the taxi sign on the roof
                {
                    v.Box(mid - 0.12, mid + 0.12, W / 2 - 0.12, W / 2 + 0.12, rise, rise + 4, Ramp.Yellow);
                    if (curGlows == null && Pal.Night) { Point t = v.S(mid, W / 2, rise + 2); p.RA(t.X - 5, t.Y - 3, 10, 6, Pal.NeonYellow, 90); }
                }
                if (c.Kind == 4)                                          // the police car: a blue stripe and a flashing light bar
                {
                    v.Quad(C(Ramp.Blue, 2), new[] { new[] { 0.0, W, 6 }, new[] { L, W, 6 }, new[] { L, W, 10 }, new[] { 0.0, W, 10 } });
                    bool a = (ms / 220) % 2 == 0;
                    v.Box(mid - 0.14, mid, W / 2 - 0.16, W / 2 + 0.16, rise, rise + 3, a ? Ramp.Red : Ramp.Blue);
                    v.Box(mid, mid + 0.14, W / 2 - 0.16, W / 2 + 0.16, rise, rise + 3, a ? Ramp.Blue : Ramp.Red);
                    Point t = v.S(mid, W / 2, rise + 2);
                    p.RA(t.X - 8, t.Y - 5, 16, 8, a ? Pal.NeonRed : Pal.NeonBlue, Pal.Night ? 110 : 60);
                }
                foreach (double wu in new[] { 0.26, L - 0.28 }) Wheel(p, v.S(wu, W, 5), 4);
            }
            // lights at the end one can see: white at the front, red at the back (brighter when braking), and a number plate
            Point e0 = v.S(uvis, 0.1, 7), e1 = v.S(uvis, W - 0.1, 7);
            if (frontVisible) { p.R(e0.X - 1, e0.Y - 1, 3, 3, Pal.Night ? 0xFFF3B0 : C(Ramp.White, 3)); p.R(e1.X - 1, e1.Y - 1, 3, 3, Pal.Night ? 0xFFF3B0 : C(Ramp.White, 3)); }
            else
            {
                int red = c.Braking ? 0xFF4030 : Pal.Shift(Pal.Raw(Ramp.Red, 2));
                p.R(e0.X - 1, e0.Y - 1, 3, 3, red); p.R(e1.X - 1, e1.Y - 1, 3, 3, red);
                if (c.Braking) { p.RA(e0.X - 4, e0.Y - 4, 9, 8, 0xFF4030, 70); p.RA(e1.X - 4, e1.Y - 4, 9, 8, 0xFF4030, 70); }
            }
            Point pl = v.S(uvis, W / 2, 5);
            p.R(pl.X - 2, pl.Y - 1, 5, 2, C(Ramp.White, 3));
            // the lights of the side we see: a small lens at the front and at the back
            Point sf = v.S(c.Dir > 0 ? L - 0.03 : 0.03, W, 7), sb = v.S(c.Dir > 0 ? 0.03 : L - 0.03, W, 7);
            p.R(sf.X - 1, sf.Y - 1, 2, 2, Pal.Night ? 0xFFF3B0 : C(Ramp.White, 3));
            p.R(sb.X - 1, sb.Y - 1, 2, 2, c.Braking ? 0xFF4030 : Pal.Shift(Pal.Raw(Ramp.Red, 2)));
            if (Pal.Night)                                                // headlights on the road ahead
            {
                for (int k = 1; k <= 6; k++)
                {
                    Point h = v.S(c.Dir > 0 ? L + k * 0.35 : -k * 0.35, W / 2, 0);
                    p.RA(h.X - 6, h.Y - 2, 12, 4, 0xFFF3B0, 80 - k * 11);
                }
            }
        }

        // ---------- people ----------

        sealed class Look
        {
            public int Skin, Hair, Shirt, ShirtDark, Pants, Hat = -1, Extra;
            public bool Long, Vest, Apron;
        }

        static readonly int[] Skins = { 0xF2C9A0, 0xE0A87C, 0xB97A57, 0x8A5A3C };
        static readonly int[] Hairs = { 0x2B2118, 0x5A3A1E, 0xA8652B, 0xD9B25B, 0x1C1C24, 0x8C3B2E };
        static readonly int[] Shirts = { 0xD97757, 0x4C8DD6, 0x58B97B, 0xB58CF2, 0xE0C060, 0xE0617A, 0x6BB5C9, 0x9AA5B8 };
        static readonly int[] PantsC = { 0x2F3A55, 0x3C3C46, 0x5A4632, 0x2C4A3E };

        static Look LookOf(int style)
        {
            Look l = new Look();
            l.Skin = Skins[(style >> 3) % 4]; l.Hair = Hairs[(style >> 6) % 6]; l.Shirt = Shirts[(style >> 10) % 8]; l.Pants = PantsC[(style >> 14) % 4];
            l.ShirtDark = Pal.Shade(l.Shirt, 0.25); l.Long = ((style >> 17) & 1) == 1;
            if (((style >> 18) & 7) == 0) l.Hat = Shirts[(style >> 3) % 8];
            return l;
        }

        /// <summary>
        /// A person about 24 pixels tall seen from the side (walking) or from the front (waiting): head with hair and an eye, a shirt, arms that swing,
        /// two legs and shoes, a shadow. (x, y) is the middle of the feet; <paramref name="walked"/> is how far they have gone (for the legs).
        /// </summary>
        static void Person(Px p, int x, int y, Look l, bool right, bool walking, double walked, bool bag)
        {
            int step = walking ? (int)(walked * 3.2) % 4 : 0;
            int dir = right ? 1 : -1;
            int bob = (step == 1 || step == 3) ? 1 : 0;
            int skin = Pal.Shift(l.Skin), hair = Pal.Shift(l.Hair), shirt = Pal.Shift(l.Shirt), shirtD = Pal.Shift(l.ShirtDark), pants = Pal.Shift(l.Pants), shoes = Pal.Shift(0x1B1B22);
            p.RA(x - 6, y - 2, 13, 5, 0x000000, 55);
            if (walking)
            {
                int a = step == 0 ? 2 : (step == 2 ? -2 : 0);
                // legs
                p.R(x - 3 + a, y - 9, 3, 8, pants); p.R(x + 1 - a, y - 9, 3, 8, Pal.Shade(l.Pants, 0.2) == 0 ? pants : Pal.Shift(Pal.Shade(l.Pants, 0.2)));
                p.R(x - 3 + a + (a > 0 ? dir : 0), y - 1, 4, 2, shoes); p.R(x + 1 - a + (a < 0 ? dir : 0), y - 1, 4, 2, shoes);
            }
            else { p.R(x - 4, y - 9, 3, 8, pants); p.R(x + 1, y - 9, 3, 8, pants); p.R(x - 4, y - 1, 4, 2, shoes); p.R(x + 1, y - 1, 4, 2, shoes); }
            // body
            int ty = y - 19 - bob;
            p.R(x - 4, ty, 9, 11, shirt); p.R(x - 4, ty, 9, 1, Pal.Shift(Pal.Light(l.Shirt, 0.25))); p.R(x + 2, ty + 1, 3, 10, shirtD);
            if (l.Vest) { p.R(x - 4, ty, 9, 11, Pal.Shift(0xF08A1E)); p.R(x - 4, ty + 5, 9, 2, Pal.Shift(0xF4F0D0)); p.R(x - 4, ty, 2, 11, Pal.Shift(0xD0700E)); }
            if (l.Apron) { p.R(x - 3, ty + 3, 7, 8, Pal.Shift(0xF4F2EA)); p.R(x - 3, ty + 3, 7, 1, Pal.Shift(0xD0D0C8)); }
            // arms
            if (walking)
            {
                int sw = step == 0 ? 2 : (step == 2 ? -2 : 0);
                p.R(x - 6 + sw, ty + 2, 2, 8, shirtD); p.R(x + 5 - sw, ty + 2, 2, 8, shirt);
                p.R(x - 6 + sw, ty + 9, 2, 2, skin); p.R(x + 5 - sw, ty + 9, 2, 2, skin);
            }
            else { p.R(x - 6, ty + 2, 2, 8, shirtD); p.R(x + 5, ty + 2, 2, 8, shirt); p.R(x - 6, ty + 9, 2, 2, skin); p.R(x + 5, ty + 9, 2, 2, skin); }
            // head
            int hy = ty - 8;
            p.R(x - 3, hy, 7, 8, skin); p.R(x - 3, hy + 7, 7, 1, Pal.Shift(Pal.Shade(l.Skin, 0.2)));
            p.R(x - 3, hy - 1, 7, 3, hair);
            if (l.Long) { p.R(x - 4, hy, 2, 9, hair); p.R(x + 3, hy, 2, 7, hair); }
            if (walking) { p.P(x + (right ? 2 : -2), hy + 3, 0x20232C); p.P(x + (right ? 3 : -3), hy + 5, Pal.Shift(Pal.Shade(l.Skin, 0.12))); }
            else { p.P(x - 2, hy + 3, 0x20232C); p.P(x + 2, hy + 3, 0x20232C); p.R(x - 1, hy + 5, 3, 1, Pal.Shift(Pal.Shade(l.Skin, 0.25))); }
            if (l.Hat >= 0) { int hat = Pal.Shift(l.Hat); p.R(x - 4, hy - 2, 9, 2, hat); p.R(x - 3, hy - 3, 7, 1, hat); }
            if (l.Vest) { p.R(x - 4, hy - 2, 9, 2, Pal.Shift(0xF2C030)); p.R(x - 3, hy - 3, 7, 1, Pal.Shift(0xF2C030)); }
            if (bag) { p.E(x + (right ? 6 : -12), ty + 9, 7, 8, 0x1E2026); p.P(x + (right ? 8 : -10), ty + 10, 0x8A929C); }
        }
    }
}
