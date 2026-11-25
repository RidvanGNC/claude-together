// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace ClaudeTogether
{
    // The coast: sunshades, loungers, lifeguard chairs and huts, palms, a kiosk, a shower, a volleyball net, the signs of the car park, and the sea
    // with its waves. Everything standing is built from a few solids like the rest of the city (see WorldRay.cs); the sea is drawn every picture
    // from the clock (soft sine waves, foam, swells that roll in, sparkles), because it never stands still.
    static partial class WorldArt
    {
        // ---------- things on the sand ----------

        static void Turn(RayScene s, int o)
        {
            if (o == 0) s.Xf = delegate(double u, double v, double z) { return new[] { u, v, z }; };
            else if (o == 1) s.Xf = delegate(double u, double v, double z) { return new[] { u, -v, z }; };
            else if (o == 2) s.Xf = delegate(double u, double v, double z) { return new[] { v, u, z }; };
            else s.Xf = delegate(double u, double v, double z) { return new[] { -v, u, z }; };
        }

        static readonly Ramp[] BeachCols = { Ramp.Red, Ramp.Blue, Ramp.Yellow, Ramp.Orange, Ramp.Green };

        static void BeachProp(RayScene s, int kind, int seed)
        {
            switch (kind)
            {
                case 19: Sunshade(s, seed); break;
                case 20: Lounger(s, seed); break;
                case 21: LifeguardChair(s); break;
                case 22: LifeguardHut(s); break;
                case 24: Towel(s, seed); break;
                case 25: BeachShower(s); break;
                case 26: Kiosk(s, seed); break;
                case 27: VolleyNet(s); break;
                case 28: ParkSign(s); break;
            }
        }

        /// <summary>A beach sunshade: a pole in the sand and eight striped wedges that make the canopy.</summary>
        static void Sunshade(RayScene s, int seed)
        {
            Ramp cr = BeachCols[seed % BeachCols.Length];
            s.Shadow(2, 4, 18, 11);
            s.Frustum(RMat.Of(Ramp.Wood), 'z', 0, 0, 0, 33, 0.9, 0.7, 6);
            s.Frustum(RMat.Of(Ramp.Sand, 3), 'z', 0, 0, 0, 1.6, 3.4, 1.4, 8);
            double r = 18.0;
            for (int k = 0; k < 8; k++)
            {
                double a0 = k * Math.PI / 4, a1 = (k + 1) * Math.PI / 4;
                s.Hull(k % 2 == 0 ? RMat.Of(cr) : RMat.Of(Ramp.White), 0, 0, 38.5, Math.Cos(a0) * r, Math.Sin(a0) * r, 28.5, Math.Cos(a1) * r, Math.Sin(a1) * r, 28.5,
                       0, 0, 37.2, Math.Cos(a0) * (r - 0.6), Math.Sin(a0) * (r - 0.6), 27.6, Math.Cos(a1) * (r - 0.6), Math.Sin(a1) * (r - 0.6), 27.6);
            }
            s.Sphere(RMat.Of(Ramp.Yellow, 1), 0, 0, 39.0, 1.2);
        }

        /// <summary>A sun lounger with a raised back and a coloured cushion. The seed picks the colour; most look at the sea (+j).</summary>
        static void Lounger(RayScene s, int seed)
        {
            Turn(s, seed % 10 == 9 ? 1 : 0);
            Ramp cu = BeachCols[(seed / 2) % BeachCols.Length];
            RMat frame = RMat.Of(Ramp.White), cush = RMat.Of(cu), stripe = RMat.Of(Ramp.White, 1);
            s.Shadow(0, 1, 6.5, 11);
            foreach (double u in new[] { -3.8, 3.8 })
            {
                s.Box(frame, u - 0.5, u + 0.5, -1.0, 0.5, 0, 3.4); s.Box(frame, u - 0.5, u + 0.5, 8.5, 10.0, 0, 3.4);
                s.Box(frame, u - 0.5, u + 0.5, -2.0, 10.0, 3.0, 4.0);
            }
            s.Box(cush, -4.2, 4.2, -1.6, 9.8, 4.0, 5.6);
            s.Box(stripe, -4.2, 4.2, 3.0, 4.2, 5.6, 5.9);
            // the back, raised: a slab from the head end up and back
            s.Hull(cush, -4.2, -1.6, 4.0, 4.2, -1.6, 4.0, -4.2, -9.0, 10.2, 4.2, -9.0, 10.2, -4.2, -1.6, 5.6, 4.2, -1.6, 5.6, -4.2, -9.0, 11.8, 4.2, -9.0, 11.8);
            s.Box(frame, -4.6, -4.0, -2.0, -0.5, 3.0, 5.6); s.Box(frame, 4.0, 4.6, -2.0, -0.5, 3.0, 5.6);
            if (seed % 3 == 1) s.Sphere(RMat.Of(Ramp.White), 0, 2.5, 7.6, 1.8);                       // a rolled towel
        }

        /// <summary>A beach towel laid on the sand, in stripes.</summary>
        static void Towel(RayScene s, int seed)
        {
            Turn(s, seed % 2 == 0 ? 0 : 2);
            Ramp a = BeachCols[seed % BeachCols.Length];
            RMat m1 = RMat.Of(a), m2 = RMat.Of(Ramp.White, -1);
            m1.NoOutline = true; m2.NoOutline = true;
            for (int k = 0; k < 5; k++) s.Box(k % 2 == 0 ? m1 : m2, -6.5, 6.5, -11.0 + k * 4.4, -6.6 + k * 4.4, 0, 0.8);
        }

        /// <summary>The tall chair of the lifeguard: a platform on four legs, a back, a roof against the sun, a ladder, a ring buoy, a flag.</summary>
        static void LifeguardChair(RayScene s)
        {
            Turn(s, 0);
            RMat wood = RMat.Of(Ramp.White), red = RMat.Of(Ramp.Red), dark = RMat.Of(Ramp.Wood, -1);
            s.Shadow(2, 6, 13, 10);
            foreach (double[] l in new[] { new[] { -6.0, -5.0 }, new[] { 6.0, -5.0 }, new[] { -7.5, 6.0 }, new[] { 7.5, 6.0 } })
                s.Box(wood, l[0] - 0.8, l[0] + 0.8, l[1] - 0.8, l[1] + 0.8, 0, 24);
            foreach (double z in new[] { 8.0, 16.0 }) { s.Box(wood, -7.5, 7.5, 5.2, 6.8, z, z + 1.0); s.Box(wood, -6.0, 6.0, -5.8, -4.2, z, z + 1.0); }
            s.Box(wood, -8.5, 8.5, -7.0, 8.0, 24, 25.6);
            s.Box(red, -8.5, 8.5, 8.0, 8.8, 24, 25.6);
            s.Box(red, -5.0, 5.0, -4.0, 1.0, 25.6, 27.0);                                       // the seat
            s.Box(wood, -5.0, 5.0, -5.4, -4.0, 25.6, 36.0);                                     // the back
            for (int k = 0; k < 3; k++) s.Box(red, -5.0, 5.0, -5.5, -3.9, 28.0 + k * 3.2, 29.2 + k * 3.2);
            // the ladder on the sea side: two rails and rungs
            foreach (double u in new[] { -3.0, 3.0 }) s.Hull(wood, u - 0.5, 7.0, 25.0, u + 0.5, 7.0, 25.0, u - 0.5, 12.5, 0, u + 0.5, 12.5, 0, u - 0.5, 8.0, 25.0, u + 0.5, 8.0, 25.0, u - 0.5, 13.5, 0, u + 0.5, 13.5, 0);
            for (int k = 0; k < 5; k++) { double z = 4 + k * 4.4, v = 12.0 - (z / 25.0) * 5.0; s.Box(wood, -3.0, 3.0, v, v + 0.9, z, z + 0.9); }
            // the roof on two posts
            foreach (double u in new[] { -7.5, 7.5 }) s.Box(dark, u - 0.5, u + 0.5, -6.5, -5.5, 25.6, 44.0);
            s.Box(red, -10.0, 10.0, -9.0, 5.0, 44.0, 45.4);
            s.Box(RMat.Of(Ramp.White), -10.0, 10.0, -9.0, 5.0, 45.4, 46.2);
            // the ring buoy and a flag
            s.Frustum(RMat.Of(Ramp.Orange), 'v', 6.5, 17.0, 6.9, 1.6, 3.4, 3.4, 10);
            s.Frustum(RMat.Of(Ramp.White), 'v', 6.5, 17.0, 8.4, 0.5, 3.5, 3.5, 10);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', 8.0, -5.0, 25.6, 20, 0.4, 0.3, 4);
            for (int k = 0; k < 4; k++) s.Box(RMat.Of(Ramp.Red), 8.3 + k * 1.7, 10.0 + k * 1.7, -5.3, -4.7, 41.0 - k * 0.5, 45.0 - k * 0.5);
        }

        /// <summary>A lifeguard hut: a small white cabin with a red band, a gable roof, a porch with a rail, a red cross, a flagpole.</summary>
        static void LifeguardHut(RayScene s)
        {
            Turn(s, 0);
            RMat wall = RMat.Of(Ramp.White), red = RMat.Of(Ramp.Red), wood = RMat.Of(Ramp.Wood), dark = RMat.Of(Ramp.Dark, 1), glass = RMat.Glassy(0);
            s.Shadow(3, 4, 24, 17);
            s.Box(wood, -18.0, 18.0, -13.0, 19.0, 0, 3.0);                                      // the deck, with the porch in front
            s.Box(wall, -16.0, 16.0, -11.0, 11.0, 3.0, 24.0);
            s.Box(red, -16.3, 16.3, -11.3, 11.3, 3.0, 9.0);
            s.Box(red, -16.3, 16.3, -11.3, 11.3, 16.0, 18.0);
            s.Box(dark, -4.0, 4.0, 10.8, 11.6, 3.0, 17.0);                                      // the door
            s.Box(glass, -13.5, -7.0, 10.8, 11.5, 11.0, 18.0); s.Box(glass, 7.0, 13.5, 10.8, 11.5, 11.0, 18.0);
            // the roof: a gable with the ridge along i
            s.Hull(red, -19.0, -14.0, 24.0, 19.0, -14.0, 24.0, 19.0, 14.0, 24.0, -19.0, 14.0, 24.0, -19.0, 0.0, 33.0, 19.0, 0.0, 33.0);
            s.Hull(RMat.Of(Ramp.White), -19.2, -14.0, 23.6, 19.2, -14.0, 23.6, 19.2, 14.0, 23.6, -19.2, 14.0, 23.6, -19.2, 0.0, 32.0, 19.2, 0.0, 32.0);
            // the rail and the posts of the porch
            foreach (double u in new[] { -17.0, 17.0 }) { s.Box(wood, u - 0.6, u + 0.6, 17.4, 18.6, 3.0, 12.0); }
            s.Box(wood, -17.6, 17.6, 17.4, 18.6, 11.0, 12.2);
            // the cross, the flag
            s.Box(RMat.Of(Ramp.White), 8.0, 13.0, 11.0, 11.4, 19.0, 24.0);
            s.Box(RMat.Of(Ramp.Red), 9.9, 11.1, 11.4, 11.8, 19.5, 23.5); s.Box(RMat.Of(Ramp.Red), 8.5, 12.5, 11.4, 11.8, 20.9, 22.1);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', -15.0, 14.0, 3.0, 40.0, 0.5, 0.4, 5);
            for (int k = 0; k < 5; k++) s.Box(RMat.Of(Ramp.Red), -14.5 + k * 1.8, -12.8 + k * 1.8, 13.7, 14.3, 40.0 - k * 0.5, 45.0 - k * 0.5);
        }

        static void BeachShower(RayScene s)
        {
            Turn(s, 0);
            RMat steel = RMat.Of(Ramp.Steel);
            s.Shadow(0, 2, 6, 5);
            s.Box(RMat.Of(Ramp.Concrete), -5.0, 5.0, -5.0, 5.0, 0, 1.4);
            s.Frustum(steel, 'z', 0, 0, 1.4, 28.0, 0.9, 0.8, 6);
            s.Box(steel, -0.8, 5.5, -1.0, 1.0, 28.5, 30.5);
            s.Box(RMat.Of(Ramp.Blue), -0.8, 0.8, 1.0, 2.4, 14.0, 16.0);
            s.Box(RMat.Of(Ramp.Red), 1.5, 3.0, 1.0, 2.4, 14.0, 16.0);
        }

        /// <summary>A kiosk selling ice cream: a small hut with a hatch, a striped awning, a cone on the roof.</summary>
        static void Kiosk(RayScene s, int seed)
        {
            Turn(s, 0);
            Ramp body = seed % 2 == 0 ? Ramp.Cream : Ramp.Blue;
            RMat wall = RMat.Of(body), dark = RMat.Of(Ramp.Dark, 1);
            s.Shadow(2, 4, 19, 14);
            s.Box(RMat.Of(Ramp.Concrete), -15.0, 15.0, -10.0, 14.0, 0, 1.6);
            s.Box(wall, -13.0, 13.0, -8.0, 8.0, 1.6, 22.0);
            s.Box(RMat.Of(Ramp.White), -14.0, 14.0, -9.0, 9.0, 22.0, 24.0);
            s.Box(RMat.Glassy(0), -9.0, 9.0, 7.8, 8.6, 9.0, 18.0);                               // the hatch
            s.Box(RMat.Of(Ramp.Wood), -10.0, 10.0, 8.0, 12.0, 8.0, 9.4);                         // the counter
            for (int k = 0; k < 8; k++)                                                          // the awning: stripes sloping out over the counter
            {
                double u0 = -12.0 + k * 3.0, u1 = u0 + 3.0;
                s.Hull(k % 2 == 0 ? RMat.Of(Ramp.Red) : RMat.Of(Ramp.White), u0, 8.0, 23.0, u1, 8.0, 23.0, u0, 15.0, 19.0, u1, 15.0, 19.0, u0, 8.0, 21.8, u1, 8.0, 21.8, u0, 15.0, 17.8, u1, 15.0, 17.8);
            }
            // the cone on the roof: three scoops
            s.Frustum(RMat.Of(Ramp.Wood, 1), 'z', 0, 0, 24.0, 8.0, 0.3, 3.4, 8);
            s.Sphere(RMat.Of(Ramp.Red, 1), 0, 0, 33.8, 3.8); s.Sphere(RMat.Of(Ramp.Cream), 0, 0, 37.0, 3.2); s.Sphere(RMat.Of(Ramp.Green, 1), 0, 0, 39.4, 2.5);
            s.Box(dark, -14.0, 14.0, -9.0, 9.0, 24.0, 24.4);
        }

        static void VolleyNet(RayScene s)
        {
            Turn(s, 0);
            RMat post = RMat.Of(Ramp.Steel), net = RMat.Of(Ramp.White);
            net.NoOutline = true;
            s.Shadow(0, 1, 28, 3);
            foreach (double u in new[] { -26.0, 26.0 }) s.Frustum(post, 'z', u, 0, 0, 30, 0.9, 0.8, 5);
            s.Box(net, -26.0, 26.0, -0.4, 0.4, 25.0, 27.0);
            s.Box(net, -26.0, 26.0, -0.3, 0.3, 15.5, 16.3);
            for (double u = -24.0; u <= 24.0; u += 3.2) s.Box(net, u - 0.3, u + 0.3, -0.25, 0.25, 16.0, 25.5);
        }

        /// <summary>A blue sign with a white P on a pole, at the car park.</summary>
        static Sprite ParkSignSprite()
        {
            RayScene s = new RayScene();
            Turn(s, 0);
            s.Shadow(0, 0, 3, 2.5);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', 0, 0, 0, 30, 0.8, 0.7, 5);
            s.Box(RMat.Of(Ramp.Steel, -1), -6.2, 6.2, 0.2, 0.7, 24.0, 36.4);
            s.Box(RMat.Of(Ramp.Blue, 1), -6.0, 6.0, 0.6, 1.4, 24.2, 36.2);
            Sprite sp = s.Render(true);
            FaceText(sp, "P", -2.0, 1.5, 33.5, Pal.Shift(0xFFFFFF), 2, false);
            return sp;
        }

        static void ParkSign(RayScene s) { }

        // ---------- the palm ----------

        /// <summary>A palm: a trunk that leans and curves, a crown of arched fronds, a few coconuts. The seed says which way it leans.</summary>
        static Sprite MakePalm(int seed)
        {
            RayScene s = new RayScene();
            double lean = (seed % 3 - 1) * 0.55, lean2 = ((seed / 3) % 3 - 1) * 0.3;
            s.Shadow(3, 4, 16, 11);
            RMat bark = RMat.Of(Ramp.Wood, 1);
            double cu = 0, cv = 0;
            for (int k = 0; k < 8; k++)
            {
                double z = k * 6.0;
                s.Frustum(bark, 'z', cu, cv, z, 6.6, 2.4 - k * 0.12, 2.4 - (k + 1) * 0.12, 6);
                cu += lean * (0.4 + k * 0.12); cv += lean2 * (0.4 + k * 0.1);
            }
            double top = 48.0;
            for (int f = 0; f < 9; f++)
            {
                double an = f * 2 * Math.PI / 9 + seed * 0.4, ca = Math.Cos(an), sa = Math.Sin(an);
                double len = 17.0 + (f % 3) * 2.0, droop = 7.0 + (f % 2) * 3.0;
                double mu = cu + ca * len * 0.55, mv = cv + sa * len * 0.55, mz = top + 4.5;
                double tu = cu + ca * len, tv = cv + sa * len, tz = top + 4.5 - droop;
                double pu = -sa * 3.4, pv = ca * 3.4;
                s.Hull(RMat.Leaf(Ramp.Leaf), cu, cv, top + 1.5, mu + pu, mv + pv, mz, mu - pu, mv - pv, mz, tu, tv, tz,
                       cu, cv, top + 0.3, mu + pu * 0.8, mv + pv * 0.8, mz - 1.0, mu - pu * 0.8, mv - pv * 0.8, mz - 1.0, tu, tv, tz - 0.8);
            }
            s.Sphere(RMat.Of(Ramp.Wood, -1), cu + 1.2, cv, top - 0.5, 1.7); s.Sphere(RMat.Of(Ramp.Wood, -1), cu - 1.0, cv + 1.4, top - 0.8, 1.6);
            return s.Render(true);
        }

        // ---------- the sea ----------

        static double Shore(double i, double t)
        {
            return CityMap.ShoreJ - 0.8 + 0.62 * Math.Sin(i * 0.31 + t * 0.78) + 0.24 * Math.Sin(i * 0.83 - t * 1.31 + 1.7);
        }

        static void Band(Px p, Iso g, double iA, double iB, Func<double, double> j0, Func<double, double> j1, int rgb, int alpha)
        {
            List<Point> pts = new List<Point>();
            for (double i = iA; i <= iB + 1e-9; i += 0.5) pts.Add(g.Pt(i, j0(i), 0));
            for (double i = iB; i >= iA - 1e-9; i -= 0.5) pts.Add(g.Pt(i, j1(i), 0));
            if (pts.Count < 3) return;
            SmoothingMode old = p.G.SmoothingMode;
            p.G.SmoothingMode = SmoothingMode.None;
            using (SolidBrush b = new SolidBrush(Px.Rgba(rgb, alpha))) p.G.FillPolygon(b, pts.ToArray());
            p.G.SmoothingMode = old;
        }

        /// <summary>The moving sea, over the ground: the water sliding up the wet sand and back, a line of foam that breaks, swells that roll in, sparkles, and the swimming buoys.</summary>
        static void DrawSea(Px p, Iso g, long ms)
        {
            // where the sea is in view: the corners of the view as places on the map
            double[] ci = new double[4], cj = new double[4];
            int[] vx = { viewL, viewR, viewL, viewR }, vy = { viewT, viewT, viewB, viewB };
            double minI = 1e9, maxI = -1e9, maxJ = -1e9;
            for (int k = 0; k < 4; k++)
            {
                double u = (vx[k] - g.Ox) / (double)Iso.HW, v = (vy[k] - g.Oy) / (double)Iso.HH;
                ci[k] = (u + v) / 2; cj[k] = (v - u) / 2;
                minI = Math.Min(minI, ci[k]); maxI = Math.Max(maxI, ci[k]); maxJ = Math.Max(maxJ, cj[k]);
            }
            if (maxJ < CityMap.ShoreJ - 3) return;
            double t = ms / 1000.0;
            double iA = Math.Floor(Math.Max(minI - 3, CityMap.IMin - 12)), iB = Math.Ceiling(Math.Min(maxI + 3, CityMap.IMax + 12));
            int sea = Pal.C(Ramp.Sea, 3), deep = Pal.C(Ramp.Sea, 2), foam = Pal.Shift(0xFFFFFF), foam2 = Pal.Shift(0xE3F6F8);
            Func<double, double> front = delegate(double i) { return Shore(i, t); };
            Func<double, double> shoreEnd = delegate(double i) { return CityMap.ShoreJ + 0.4; };
            // the water on the wet sand: a sheet from the front of the wave down into the sea, a little clearer at its front
            Band(p, g, iA, iB, front, shoreEnd, sea, 150);
            Band(p, g, iA, iB, delegate(double i) { return Shore(i, t) + 0.0; }, delegate(double i) { return Shore(i, t) + 0.55; }, Pal.C(Ramp.Sea, 3), 70);
            // the wet shine left behind when the water goes back
            Band(p, g, iA, iB, delegate(double i) { return Shore(i, t - 1.2) - 0.35; }, delegate(double i) { return Shore(i, t) - 0.05; }, Pal.C(Ramp.Sand, 0), 38);
            // the foam: a bright edge, broken now and then, with a thinner line behind it
            Band(p, g, iA, iB, delegate(double i) { return Shore(i, t) - 0.07; }, delegate(double i) { return Shore(i, t) + 0.10; }, foam, 235);
            Band(p, g, iA, iB, delegate(double i) { return Shore(i, t - 0.9) + 0.35; }, delegate(double i) { return Shore(i, t - 0.9) + 0.45; }, foam2, 150);
            for (double i = iA; i < iB; i += 1.0)                                                                    // lace: little foam specks behind the front
            {
                int h = City.Hash((int)i, (int)(t * 0.9), 77);
                if (h % 3 == 0) continue;
                double j = Shore(i, t) + 0.2 + (h % 7) * 0.09;
                Point q = g.Pt(i + (h % 5) * 0.18, j, 0);
                p.RA(q.X, q.Y, 2, 1, foam, 190);
            }
            // swells: long soft lines that roll in from far out and fade where they reach the front
            for (int m = 0; m < 8; m++)
            {
                double phase = (t * 0.42 + m * 2.9) % 23.2;                                                       // the line moves from j = 94 towards the shore
                double jm = CityMap.ShoreJ + 21.0 - phase;
                if (jm < CityMap.ShoreJ + 1.4) continue;
                double fade = Math.Min(1.0, (jm - CityMap.ShoreJ - 1.4) / 3.0) * Math.Min(1.0, (CityMap.JMax + 4 - jm) / 6.0);
                double mm = m, tt = t;
                Func<double, double> w0 = delegate(double i) { return jm + 0.32 * Math.Sin(i * 0.47 + tt * 0.9 + mm * 2.0) + 0.14 * Math.Sin(i * 1.3 - tt * 1.1); };
                Band(p, g, iA, iB, w0, delegate(double i) { return w0(i) + 0.12; }, Pal.C(Ramp.Sea, 3), (int)(105 * fade));
                Band(p, g, iA, iB, delegate(double i) { return w0(i) + 0.12; }, delegate(double i) { return w0(i) + 0.24; }, Pal.C(Ramp.Sea, 0), (int)(46 * fade));
            }
            // sparkles of the sun on the water
            for (int k = 0; k < 70; k++)
            {
                long ph = ms / 230 + k * 13;
                int h = City.Hash((int)ph, k, 93);
                double i = iA + (h % 1000) / 1000.0 * (iB - iA), j = CityMap.ShoreJ + 1.5 + ((h >> 10) % 1000) / 1000.0 * 19.0;
                if (j > maxJ + 1) continue;
                Point q = g.Pt(i, j, 0);
                if ((ms / 80 + k) % 3 == 0) p.RA(q.X, q.Y, 2, 1, foam, 210); else p.RA(q.X, q.Y, 1, 1, foam, 230);
            }
        }

        /// <summary>The line of buoys that shows how far one may swim: orange balls on a rope, bobbing on the swells.</summary>
        static void BuoyLine(List<Item> items, Iso g, long ms)
        {
            double t = ms / 1000.0, jb = CityMap.BuoyJ;
            for (double i = CityMap.IMin + 2; i < CityMap.IMax; i += 3.0)
            {
                double bi = i, bob = Math.Sin(t * 1.3 + i * 0.7) * 1.2;
                int sx = g.X(bi, jb), sy = g.Y(bi, jb, 0);
                if (!OnScreen(sx - 8, sy - 14, 16, 22)) continue;
                items.Add(MkAt(g, ItemKind.Buoy, bi, jb, delegate(Px p)
                {
                    int by = sy - 2 + (int)Math.Round(bob);
                    p.RA(sx - 3, sy + 1, 7, 2, 0x000000, 40);
                    p.E(sx - 3, by - 4, 7, 8, Pal.C(Ramp.Orange, 2)); p.R(sx - 3, by - 1, 7, 2, Pal.C(Ramp.White, 3)); p.P(sx - 1, by - 3, Pal.C(Ramp.Orange, 3));
                    p.P(sx, by - 6, Pal.C(Ramp.Steel, 1)); p.P(sx, by - 5, Pal.C(Ramp.Steel, 1));
                }));
            }
            // the rope between them, a thin line on the water
            items.Add(MkAt(g, ItemKind.GroundDecal, CityMap.IMin + 2, jb, delegate(Px p)
            {
                double iA = CityMap.IMin + 2, iB = CityMap.IMax;
                Point prev = Point.Empty;
                for (double i = iA; i <= iB; i += 0.5)
                {
                    double sag = Math.Sin(t * 1.3 + i * 0.7) * 0.5;
                    Point q = g.Pt(i, jb, 0);
                    if (i > iA && OnScreen(q.X - 4, q.Y - 4, 8, 8)) p.RA(q.X, q.Y + (int)Math.Round(sag), 3, 1, Pal.C(Ramp.White, 3), 150);
                    prev = q;
                }
            }));
        }
    }
}
