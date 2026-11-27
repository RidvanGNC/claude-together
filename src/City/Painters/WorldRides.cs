// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The funfair's newer things: the picket fence, the ticket booths, the pirate ship, the drop tower, the swing ride, the bumper cars, the teacups and the haunted house, with the
    // parts of them that move, and the visitors on its paths.
    static partial class WorldArt
    {
        /// <summary>One tile of a low fence of red and white pickets with a post and a golden ball at one end.</summary>
        static void PicketFence(RayScene s, bool alongJ)
        {
            RMat red = RMat.Of(Ramp.Red), white = RMat.Of(Ramp.White), gold = RMat.Of(Ramp.Yellow);
            Action<RMat, double, double, double, double, double, double> box = delegate(RMat m, double a0, double a1, double d0, double d1, double z0, double z1)
            {
                if (alongJ) s.Box(m, d0, d1, a0, a1, z0, z1); else s.Box(m, a0, a1, d0, d1, z0, z1);
            };
            int k = 0;
            for (double a = -9.4; a < 11; a += 3.2, k++) box(k % 2 == 0 ? red : white, a, a + 2.0, -0.6, 0.6, 1, 11 + (k % 2));
            box(white, -12, 12, -0.9, -0.4, 3.5, 4.6); box(white, -12, 12, -0.9, -0.4, 8.5, 9.6);
            box(white, -12.2, -10.4, -1.2, 1.2, 0, 13);
            if (alongJ) s.Sphere(gold, 0, -11.3, 14.5, 1.6); else s.Sphere(gold, -11.3, 0, 14.5, 1.6);
        }

        static Sprite MakeTicketBooth(int seed)
        {
            RayScene s = new RayScene();
            Ramp c = seed % 2 == 0 ? Ramp.Red : Ramp.Blue;
            RMat body = RMat.Of(c), white = RMat.Of(Ramp.White), gold = RMat.Of(Ramp.Yellow), glass = Pal.Night ? RMat.Lamp(Pal.WarmLightDeep) : RMat.Glassy(0);
            s.Shadow(0, 0, 11, 9);
            s.Box(body, -8, 8, -8, 8, 0, 10); s.Box(white, -8.6, 8.6, -8.6, 8.6, 10, 11.5);
            s.Box(glass, -6, 6, 6.6, 8.2, 12, 20); s.Box(glass, 6.6, 8.2, -6, 6, 12, 20);
            foreach (double u in new[] { -8.0, 6.6 }) foreach (double v in new[] { -8.0, 6.6 }) s.Box(white, u, u + 1.4, v, v + 1.4, 11.5, 22);
            s.Box(white, -8, -6.6, -8, 8, 11.5, 21);
            s.Box(gold, -9.5, 9.5, -9.5, 9.5, 21, 26);
            for (int k = 0; k < 4; k++) { double r = 10.5 - k * 2.6; s.Box(k % 2 == 0 ? body : white, -r, r, -r, r, 26 + k * 2.6, 28.6 + k * 2.6); }
            s.Sphere(RMat.Lamp(Pal.WarmLight), 0, 0, 38.2, 1.6);
            Sprite sp = s.Render(true);
            using (Graphics gr = Graphics.FromImage(sp.Bmp))
            using (Px p = new Px(gr))                                                    // a golden ticket painted on the front
                Picture(p, sp, 8.2, -6, 8.5, 0xFFD24A, "ooooooooooooo", "o###########o", ".o#o#o#o#o#o.", "o###########o", "ooooooooooooo");
            return sp;
        }

        /// <summary>The stand of the pirate ship: two tall A-frames and the beam it swings from, a platform below (the ship moves).</summary>
        static void PirateStand(RayScene s)
        {
            RMat frame = RMat.Of(Ramp.Yellow), wood = RMat.Of(Ramp.Wood), steel = RMat.Of(Ramp.Steel);
            s.Shadow(0, 0, 36, 14);
            s.Box(wood, -34, 34, -9, 9, 0, 3);
            foreach (double v in new[] { -9.0, 9.0 })
            {
                SlantBar(s, frame, -26, 0, v - 1.3, v + 1.3, 3, 60, 3);
                SlantBar(s, frame, 26, 0, v - 1.3, v + 1.3, 3, 60, 3);
            }
            s.Box(steel, -2.5, 2.5, -11, 11, 59, 63);
        }

        static void DropTower(RayScene s)
        {
            RMat steel = RMat.Of(Ramp.Steel, 1), red = RMat.Of(Ramp.Red), yellow = RMat.Of(Ramp.Yellow);
            s.Shadow(0, 0, 18, 14);
            s.Frustum(RMat.Of(Ramp.Wood), 'z', 0, 0, 0, 4, 15, 15, 8);
            foreach (double u in new[] { -4.0, 2.6 }) foreach (double v in new[] { -4.0, 2.6 }) s.Box(steel, u, u + 1.4, v, v + 1.4, 4, 132);
            for (int z = 12; z < 128; z += 12) { s.Box(yellow, -4, 4, 2.6, 4, z, z + 1.2); s.Box(yellow, 2.6, 4, -4, 4, z, z + 1.2); }
            s.Frustum(red, 'z', 0, 0, 132, 4, 8, 8, 8); s.Frustum(red, 'z', 0, 0, 136, 10, 6, 0.5, 8);
            s.Sphere(RMat.Lamp(Pal.NeonRed), 0, 0, 147, 1.5);
        }

        /// <summary>The swing ride: a tall painted pole with a striped round top that the seats fly round (the seats move).</summary>
        static void SwingRide(RayScene s)
        {
            RMat blue = RMat.Of(Ramp.Blue), yellow = RMat.Of(Ramp.Yellow), red = RMat.Of(Ramp.Red), white = RMat.Of(Ramp.White);
            s.Shadow(0, 0, 16, 12);
            s.Frustum(blue, 'z', 0, 0, 0, 5, 12, 12, 10);
            s.Frustum(white, 'z', 0, 0, 5, 50, 3.2, 3.2, 8);
            s.Frustum(red, 'z', 0, 0, 30, 4, 4.2, 4.2, 8);
            for (int k = 0; k < 10; k++)
            {
                double a0 = k * Math.PI / 5, a1 = (k + 1) * Math.PI / 5, r = 20;
                s.Hull(k % 2 == 0 ? blue : yellow, 0, 0, 68, Math.Cos(a0) * r, Math.Sin(a0) * r, 57, Math.Cos(a1) * r, Math.Sin(a1) * r, 57, 0, 0, 66.6, Math.Cos(a0) * (r - 0.5), Math.Sin(a0) * (r - 0.5), 55.8, Math.Cos(a1) * (r - 0.5), Math.Sin(a1) * (r - 0.5), 55.8);
            }
            s.Sphere(yellow, 0, 0, 70, 2.4);
        }

        /// <summary>The floor of the bumper cars: a steel floor with a padded rim and four posts with a lamp each (the cars move).</summary>
        static void BumperRing(RayScene s)
        {
            RMat floor = RMat.Of(Ramp.Steel, -1), rim = RMat.Of(Ramp.Red), post = RMat.Of(Ramp.Steel, 1);
            s.Box(floor, -32, 32, -24, 24, 0, 1.5);
            s.Box(rim, -34, 34, -26, -24, 0, 5); s.Box(rim, -34, 34, 24, 26, 0, 5); s.Box(rim, -34, -32, -24, 24, 0, 5); s.Box(rim, 32, 34, -24, 24, 0, 5);
            foreach (double u in new[] { -33.0, 33.0 }) foreach (double v in new[] { -25.0, 25.0 }) { s.Box(post, u - 0.8, u + 0.8, v - 0.8, v + 0.8, 5, 30); s.Sphere(RMat.Lamp(Pal.NeonYellow), u, v, 31, 1.6); }
        }

        static void TeacupFloor(RayScene s)
        {
            s.Shadow(0, 0, 28, 20);
            s.Frustum(RMat.Of(Ramp.Wood), 'z', 0, 0, 0, 2.5, 25, 25, 16);
            s.Frustum(RMat.Of(Ramp.White), 'z', 0, 0, 2.5, 0.8, 23, 23, 16);
            s.Frustum(RMat.Of(Ramp.Blue), 'z', 0, 0, 3.3, 9, 4, 3, 10);
            s.Sphere(RMat.Of(Ramp.Yellow), 0, 0, 14, 3.4);
        }

        static Sprite MakeHauntedHouse()
        {
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.Slate), trim = RMat.Of(Ramp.Dark, 2), roof = RMat.Of(Ramp.Dark, 1), door = RMat.Of(Ramp.Wood, -1);
            RMat window = RMat.Lamp(Pal.Night ? 0x8CFF7A : 0x4A9A52);
            s.Shadow(0, 0, 30, 18);
            s.Box(wall, -24, 24, -16, 14, 0, 30);
            s.Hull(roof, -26, -18, 30, 26, -18, 30, 26, 16, 30, -26, 16, 30, -20, -2, 47, 18, -2, 44);                     // a crooked roof
            s.Box(wall, 8, 20, -6, 8, 30, 52); s.Hull(roof, 6, -8, 52, 22, -8, 52, 22, 10, 52, 6, 10, 52, 17, 1, 66);     // the tower
            s.Box(window, 11, 17, 7.8, 8.6, 38, 46);
            s.Box(trim, -5, 5, 13.8, 14.8, 0, 16); s.Box(door, -3.6, 3.6, 14.4, 15.2, 0, 14.4);
            foreach (double u in new[] { -18.0, 11.0 }) { s.Box(trim, u - 0.8, u + 7.8, 13.8, 14.6, 8, 19); s.Box(window, u, u + 7, 14.2, 15, 9, 18); s.Box(trim, u + 3, u + 4, 14.6, 15.3, 8, 19); }
            foreach (double v in new[] { -9.0, 3.0 }) { s.Box(trim, 23.8, 24.6, v - 0.8, v + 6.8, 10, 21); s.Box(window, 24.2, 25, v, v + 6, 11, 20); }
            Sprite sp = s.Render(true);
            string name = Loc.T("HAUNTED");
            s = null;
            FaceText(sp, name, -PixelFont.Width(name) / 2.0, 15.6, 27, 0xC8FF8A, 1, false);
            return sp;
        }

        /// <summary>The moving parts of the newer rides.</summary>
        static void RideMotion(Px p, Iso g, int kind, double ox, double oy, long ms)
        {
            double t = ms / 1000.0;
            if (kind == CityMap.PirateKind)
            {
                double a = 0.85 * Math.Sin(t * 1.5);
                double[][] hullPts = { new[] { -22.0, -34.0 }, new[] { -18.0, -41.0 }, new[] { -8.0, -46.0 }, new[] { 8.0, -46.0 }, new[] { 18.0, -41.0 }, new[] { 22.0, -34.0 } };
                Func<double, double, double, Point> at = delegate(double u, double z, double v) { return g.Pt3(ox + u * Math.Cos(a) - z * Math.Sin(a), oy + v, 61 + u * Math.Sin(a) + z * Math.Cos(a)); };
                Point pivot = g.Pt3(ox, oy, 61);
                foreach (double u in new[] { -20.0, 20.0 }) { Point e = at(u, -34, 0); g.Line(pivot.X, pivot.Y, e.X, e.Y, C(Ramp.Steel, 2), 1); }
                foreach (double v in new[] { -5.0, 5.0 })
                {
                    Point[] side = new Point[hullPts.Length];
                    for (int k = 0; k < side.Length; k++) side[k] = at(hullPts[k][0], hullPts[k][1], v);
                    g.Poly(C(Ramp.Wood, v > 0 ? 2 : 0), side);
                    for (int k = 0; k + 1 < side.Length; k++) g.Line(side[k].X, side[k].Y, side[k + 1].X, side[k + 1].Y, C(Ramp.Wood, 0), 1);
                    g.Line(side[0].X, side[0].Y, side[side.Length - 1].X, side[side.Length - 1].Y, C(Ramp.Yellow, 3), 2);
                }
                for (int k = -2; k <= 2; k++) { Point h = at(k * 7, -31, 2); p.R(h.X - 2, h.Y - 3, 4, 4, Pal.Shift(k % 2 == 0 ? 0xF2C9A0 : 0xC68863)); p.R(h.X - 2, h.Y + 1, 4, 2, Pal.Shift(new[] { 0xE0525A, 0x4C8DD6, 0x58B97B }[(k + 5) % 3])); }
            }
            else if (kind == CityMap.DropTowerKind)
            {
                double c = t % 10.0, z = c < 6 ? 14 + 104 * c / 6 : (c < 7.2 ? 118 : (c < 8.0 ? 118 - 104 * (c - 7.2) / 0.8 : 14));
                Point q = g.Pt3(ox, oy, z);
                p.R(q.X - 12, q.Y - 2, 25, 6, C(Ramp.Blue, 2)); p.R(q.X - 12, q.Y - 2, 25, 1, C(Ramp.Blue, 3)); p.R(q.X - 12, q.Y + 3, 25, 1, C(Ramp.Blue, 0));
                for (int k = -2; k <= 2; k++) { if (k == 0) continue; p.R(q.X + k * 5 - 2, q.Y - 6, 4, 4, Pal.Shift(k % 2 == 0 ? 0xF2C9A0 : 0x8D5A3C)); p.R(q.X + k * 5 - 1, q.Y + 4, 2, 4, Pal.Shift(0x2A3A52)); }
            }
            else if (kind == CityMap.SwingRideKind)
            {
                for (int k = 0; k < 8; k++)
                {
                    double an = t * 1.1 + k * Math.PI / 4;
                    Point top = g.Pt3(ox + 18 * Math.Cos(an), oy + 18 * Math.Sin(an), 56), seat = g.Pt3(ox + 31 * Math.Cos(an - 0.15), oy + 31 * Math.Sin(an - 0.15), 24);
                    g.Line(top.X, top.Y, seat.X, seat.Y, C(Ramp.Steel, 2), 1);
                    p.R(seat.X - 2, seat.Y - 5, 4, 4, Pal.Shift(0xF2C9A0)); p.R(seat.X - 3, seat.Y - 1, 6, 3, Pal.Shift(new[] { 0xE0525A, 0xF2C94C, 0x4C8DD6, 0x58B97B }[k % 4]));
                }
            }
            else if (kind == CityMap.BumperKind)
            {
                int[] col = { 0xE0525A, 0xF2C94C, 0x4C8DD6, 0x58B97B, 0xB58CF2 };
                for (int k = 0; k < col.Length; k++)
                {
                    double u = 24 * Math.Sin(t * (0.5 + k * 0.11) + k * 1.7), v = 16 * Math.Sin(t * (0.8 - k * 0.07) + k * 2.3);
                    Point q = g.Pt3(ox + u, oy + v, 3);
                    int c = Pal.Shift(col[k]);
                    p.E(q.X - 6, q.Y - 4, 13, 8, C(Ramp.Dark, 1)); p.E(q.X - 5, q.Y - 6, 11, 8, c); p.R(q.X - 2, q.Y - 10, 4, 5, Pal.Shift(k % 2 == 0 ? 0xF2C9A0 : 0xC68863)); p.R(q.X + 3, q.Y - 15, 1, 11, C(Ramp.Steel, 2));
                }
            }
            else if (kind == CityMap.TeacupKind)
            {
                int[] col = { 0xE0525A, 0x4C8DD6, 0x58B97B, 0xF08A1E };
                List<double[]> cups = new List<double[]>();
                for (int k = 0; k < 4; k++) { double an = t * 0.8 + k * Math.PI / 2; cups.Add(new[] { 15 * Math.Cos(an), 15 * Math.Sin(an), k }); }
                cups.Sort(delegate(double[] x, double[] y) { return (x[0] + x[1]).CompareTo(y[0] + y[1]); });
                foreach (double[] q0 in cups)
                {
                    int k = (int)q0[2]; Point q = g.Pt3(ox + q0[0], oy + q0[1], 4);
                    int c = Pal.Shift(col[k]);
                    p.E(q.X - 8, q.Y - 3, 17, 7, C(Ramp.White, 2)); p.R(q.X - 6, q.Y - 9, 13, 7, c); p.E(q.X - 6, q.Y - 12, 13, 6, Pal.Light(c, 0.35)); p.E(q.X - 4, q.Y - 11, 9, 4, C(Ramp.Dark, 2));
                    int hx = (int)Math.Round(2 * Math.Cos(t * 2.4 + k));
                    p.R(q.X - 2 + hx, q.Y - 15, 4, 5, Pal.Shift(0xF2C9A0)); p.R(q.X + 7, q.Y - 8, 2, 4, c);
                }
            }
            else if (kind == CityMap.HauntedKind)
            {
                double c = t % 7.0;
                if (c < 1.6)                                                                    // a ghost looks out of the tower
                {
                    Point q = g.Pt3(ox + 14, oy + 10, 41 + 2 * Math.Sin(t * 9));
                    int white = 0xEAF6F0;
                    p.R(q.X - 3, q.Y - 5, 6, 8, white); p.R(q.X - 2, q.Y - 7, 4, 2, white); p.P(q.X - 1, q.Y - 3, 0x101418); p.P(q.X + 1, q.Y - 3, 0x101418);
                    p.P(q.X - 3, q.Y + 3, white); p.P(q.X, q.Y + 3, white); p.P(q.X + 2, q.Y + 3, white);
                }
            }
        }

        /// <summary>People who stroll along the two paths of the funfair, there and back, and stop now and then.</summary>
        static void AddFunVisitors(List<Item> items, Iso g, AnimFrame f)
        {
            double t = f.Ms / 1000.0;
            for (int k = 0; k < 16; k++)
            {
                bool alongI = k % 3 != 0;
                double from = alongI ? Funfair.I0 + 1.0 : Funfair.J0 + 1.0, to = alongI ? Funfair.I1 - 1.0 : Funfair.J1 - 1.0, span = to - from, speed = 0.32 + (k % 5) * 0.05;
                double phase = (t * speed + k * 7.3) % (2 * span), s = from + (phase < span ? phase : 2 * span - phase);
                double across = alongI ? 0.35 + (k % 4) * 0.4 : -22.65 + (k % 4) * 0.4;
                double i = alongI ? s : across, j = alongI ? across : s, dir = phase < span ? 1 : -1;
                int x = g.X(i, j), y = g.Y(i, j, 0);
                if (!OnScreen(x - 10, y - 24, 20, 28)) continue;
                int style = 311 + k * 977; double walked = s * 1.4 + k;
                items.Add(MkAt(g, ItemKind.Walker, i, j, delegate(Px p) { Citizen(p, style, 0, x, y, alongI ? dir : 0, alongI ? 0 : dir, walked, true); }));
            }
        }
    }
}
