// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The tram of the main avenue and its stops.
    static partial class WorldArt
    {
        /// <summary>
        /// A tram of two cars joined by a bellows: red below and white above, a band of windows, dark doors, a windscreen and lamps at the front, a pantograph on the
        /// roof. dir 1 runs towards +i (the front is at +u), -1 towards -i. Its middle is the origin; it is 0.6 of a tile wide and 2.6 long.
        /// </summary>
        static Sprite MakeTram(int dir)
        {
            RayScene s = new RayScene();
            // dir: 0 towards +i, 1 towards -i, 2 towards +j, 3 towards -j
            if (dir == 0) s.Xf = delegate(double u, double v, double z) { return new[] { u, v, z }; };
            else if (dir == 1) s.Xf = delegate(double u, double v, double z) { return new[] { -u, v, z }; };
            else if (dir == 2) s.Xf = delegate(double u, double v, double z) { return new[] { v, u, z }; };
            else s.Xf = delegate(double u, double v, double z) { return new[] { v, -u, z }; };
            RMat red = RMat.Of(Ramp.Red), white = RMat.Of(Ramp.White), dark = RMat.Of(Ramp.Dark, 1), glass = RMat.Glassy(0), roof = RMat.Of(Ramp.Steel, 1), steel = RMat.Of(Ramp.Steel);
            s.Shadow(0, 0, 36, 9);
            foreach (double u0 in new[] { -31.0, 1.0 })
            {
                double u1 = u0 + 30;
                s.Box(red, u0, u1, -7, 7, 3, 11);
                s.Box(white, u0, u1, -7, 7, 11, 19);
                s.Box(roof, u0 + 1, u1 - 1, -6, 6, 19, 21);
            }
            s.Box(dark, -1, 1, -6, 6, 5, 19);                                                   // the bellows
            // the windows and doors of both sides (the side one sees is v > 0; the other one is painted too, for the view the other way)
            foreach (double sv in new[] { 7.0, -7.0 })
            {
                double v0 = sv > 0 ? 7.0 : -7.4, v1 = sv > 0 ? 7.4 : -7.0;
                foreach (double u in new[] { -27.0, -20.0, -11.0, 5.0, 12.0, 21.0 }) s.Box(glass, u, u + 6, v0, v1, 12.5, 18);
                foreach (double u in new[] { -16.0, 16.5 }) s.Box(dark, u, u + 3.4, v0, v1, 4, 18);
            }
            // the front: a windscreen and two lamps; the other end has a plain dark window
            s.Box(glass, 29.6, 31.4, -5.5, 5.5, 12.5, 18);
            s.Sphere(RMat.Lamp(0xFFF2C0), 31.2, -5, 7, 1.5); s.Sphere(RMat.Lamp(0xFFF2C0), 31.2, 5, 7, 1.5);
            s.Box(dark, -31.4, -29.6, -5.5, 5.5, 12.5, 18);
            s.Sphere(RMat.Lamp(0xFF5A4A), -31.2, -5, 7, 1.2); s.Sphere(RMat.Lamp(0xFF5A4A), -31.2, 5, 7, 1.2);
            // the pantograph
            s.Box(steel, -22, -21, -0.6, 0.6, 21, 26); s.Box(steel, -22, -12, -0.6, 0.6, 25.4, 26.4); s.Box(dark, -26, -17, -3, 3, 26.4, 27.2);
            // the wheels' dark skirts
            foreach (double u in new[] { -24.0, -8.0, 8.0, 24.0 }) s.Box(dark, u - 3, u + 3, -7.2, 7.2, 2, 5);
            return s.Render(true);
        }

        /// <summary>The platform in the middle of the avenue: a low island between the two tracks with yellow edges, a shelter with a bench at the west end, a pole with the sign of the tram.</summary>
        static void StopProp(RayScene s)
        {
            RMat conc = RMat.Of(Ramp.Concrete), yellow = RMat.Of(Ramp.Yellow), post = RMat.Of(Ramp.Steel), glass = RMat.Glassy(0);
            s.Shadow(20, 0, 66, 8);
            s.Box(conc, -44, 84, -6.4, 6.4, 0, 3);
            s.Box(yellow, -44, 84, -6.4, -5.2, 3, 3.4); s.Box(yellow, -44, 84, 5.2, 6.4, 3, 3.4);
            foreach (double u in new[] { -40.0, -14.0 }) foreach (double v in new[] { -4.5, 4.5 }) s.Box(post, u - 0.6, u + 0.6, v - 0.6, v + 0.6, 3, 24);
            s.Box(RMat.Of(Ramp.Blue), -42, -12, -6, 6, 24, 26);                                  // the roof of the shelter
            s.Box(glass, -40, -14, -5.2, -4.4, 8, 22);                                           // the back wall
            s.Box(RMat.Of(Ramp.Wood), -36, -20, -3.4, -1, 6, 8);                                 // a bench
            s.Box(RMat.Of(Ramp.Wood), -36, -20, -4.2, -3.4, 8, 13);
            s.Frustum(post, 'z', -8, 4, 3, 30, 0.6, 0.5, 5);                                     // the pole with the sign
            s.Box(RMat.Of(Ramp.Red), -10.4, -5.6, 3.6, 4.4, 28, 34);
            s.Box(RMat.Of(Ramp.White), -9.6, -6.4, 3.7, 4.6, 29.5, 32.5);
        }

        /// <summary>A person, with a suitcase for a traveller; one who is coming or going is drawn on its own and put on the picture a little see-through.</summary>
        static void FadedCitizen(Px p, int style, int x, int y, double di, double dj, double walked, bool moving, double alpha, bool bag)
        {
            if (alpha >= 0.99) { Citizen(p, style, 0, x, y, di, dj, walked, moving); if (bag) Suitcase(p, style, x, y, di - dj); return; }
            if (alpha <= 0.02) return;
            using (Bitmap tb = new Bitmap(40, 50, System.Drawing.Imaging.PixelFormat.Format32bppPArgb))
            {
                using (Graphics tg = Graphics.FromImage(tb)) using (Px tp = new Px(tg)) { Citizen(tp, style, 0, 20, 44, di, dj, walked, moving); if (bag) Suitcase(tp, style, 20, 44, di - dj); }
                System.Drawing.Imaging.ColorMatrix cmx = new System.Drawing.Imaging.ColorMatrix();
                cmx.Matrix33 = (float)alpha;
                using (System.Drawing.Imaging.ImageAttributes ia = new System.Drawing.Imaging.ImageAttributes())
                {
                    ia.SetColorMatrix(cmx);
                    p.G.DrawImage(tb, new Rectangle(x - 20, y - 44, 40, 50), 0, 0, 40, 50, GraphicsUnit.Pixel, ia);
                }
            }
        }

        /// <summary>A suitcase on wheels pulled behind a traveller (to the side one walks away from).</summary>
        static void Suitcase(Px p, int style, int x, int y, double heading)
        {
            int bx = heading >= 0 ? x - 9 : x + 5;
            Ramp[] cols = { Ramp.Red, Ramp.Blue, Ramp.Green, Ramp.Orange, Ramp.Dark };
            Ramp c = cols[(style >> 7) % cols.Length];
            p.R(bx + 1, y - 10, 2, 3, Pal.C(Ramp.Steel, 2));                    // the handle
            p.R(bx, y - 7, 4, 6, Pal.C(c, 2)); p.R(bx, y - 7, 4, 1, Pal.C(c, 3)); p.R(bx + 3, y - 6, 1, 5, Pal.C(c, 1));
            p.P(bx, y - 1, Pal.C(Ramp.Dark, 0)); p.P(bx + 3, y - 1, Pal.C(Ramp.Dark, 0));
        }

        static void AddTrams(List<Item> items, Iso g, AnimFrame f)
        {
            if (f.Flow == null) return;
            foreach (Commuter cm in f.Flow.Commuters)
            {
                int cx = g.X(cm.X, cm.Y), cy = g.Y(cm.X, cm.Y, cm.Z);
                if (!OnScreen(cx - 10, cy - 30, 20, 40)) continue;
                Commuter c2 = cm;
                items.Add(MkBox(g, ItemKind.Commuter, Box3.Around(cm.X, cm.Y, 0.12, 0.12, cm.Z + 0.5, cm.Z + 16), delegate(Px p)
                {
                    double di = c2.FaceI, dj = c2.FaceJ;
                    bool moving = !c2.Waiting;
                    double fi = Math.Abs(di) >= Math.Abs(dj) ? di : 0, fj = Math.Abs(di) >= Math.Abs(dj) ? 0 : dj;
                    FadedCitizen(p, c2.Style, cx, cy, fi, fj, c2.Walked, moving, c2.Alpha, c2.Bag);
                }));
            }
            foreach (Tram t in f.Flow.Trams)
            {
                double ci = t.Cx, cj = t.Cy;
                int sx0 = g.X(ci, cj), sy0 = g.Y(ci, cj, 0);
                if (!OnScreen(sx0 - 70, sy0 - 50, 140, 70)) continue;
                int dir = Math.Abs(t.Hx) >= Math.Abs(t.Hy) ? (t.Hx > 0 ? 0 : 1) : (t.Hy > 0 ? 2 : 3);
                Sprite sp = GetSprite("tram" + dir, delegate { return MakeTram(dir); }, true);
                Tram tt = t;
                double hx = dir < 2 ? (dir == 0 ? 1 : -1) : 0, hy = dir < 2 ? 0 : (dir == 2 ? 1 : -1);
                // the tram is long: drawn in two halves, each in the depth of its own place, so a car beside it is in front of the half it stands next to and behind the other
                double ai = ci - hx * 0.65, aj = cj - hy * 0.65, bi = ci + hx * 0.65, bj = cj + hy * 0.65;
                bool aLeft = g.X(ai, aj) < g.X(bi, bj);
                for (int half = 0; half < 2; half++)
                {
                    bool left = half == 0 ? aLeft : !aLeft;
                    double ki = half == 0 ? ai : bi, kj = half == 0 ? aj : bj;
                    Rectangle part = left ? new Rectangle(sx0 - 400, sy0 - 300, 400, 600) : new Rectangle(sx0, sy0 - 300, 400, 600);
                    bool alongI = Math.Abs(hx) > Math.Abs(hy);
                    Box3 whole = Box3.Around(ci, cj, alongI ? 1.3 : 0.3, alongI ? 0.3 : 1.3, 0, 28);
                    items.Add(MkBox(g, ItemKind.Tram, InMap(Box3.Around(ki, kj, alongI ? 0.65 : 0.3, alongI ? 0.3 : 0.65, 0, 28)), delegate(Px p)
                    {
                        System.Drawing.Drawing2D.GraphicsState was = p.G.Save();
                        p.G.IntersectClip(part);
                        if (CrossesEdge(whole) && !ClipToMap(p, g, whole)) { p.G.Restore(was); return; }
                        p.G.DrawImageUnscaled(sp.Bmp, sx0 - sp.Ax, sy0 - sp.Ay);
                        if (tt.Braking) { Point b1 = g.Pt3(ci * Iso.HW - hx * 31.6, cj * Iso.HW - hy * 31.6, 7); DrawLightAt(p, AssetLights.TramBrake, b1.X, b1.Y, TramDir(dir), -1, 1); }
                        if (Pal.Night) { Point hl = g.Pt3(ci * Iso.HW + hx * 33, cj * Iso.HW + hy * 33, 7); DrawLightAt(p, AssetLights.TramHeadGlow, hl.X, hl.Y, TramDir(dir), -1, 1); DrawLightAt(p, AssetLights.TramHeadCone, hl.X, hl.Y, TramDir(dir), -1, 1); }
                        if (tt.Doors > 0 && dir < 2)                                                                          // the doors stand open: two bright strips
                            foreach (double du in new[] { -16.0, 16.5 })
                            {
                                Point d1 = g.Pt3(ci * Iso.HW + du + 1.7, cj * Iso.HW + 7.2, 15);
                                p.R(d1.X - 1, d1.Y, 3, 12, Pal.Shift(0xF2D88A));
                            }
                        p.G.Restore(was);
                    }));
                }
            }
        }
    }
}
