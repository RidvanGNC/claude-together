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
            if (dir > 0) s.Xf = delegate(double u, double v, double z) { return new[] { u, v, z }; };
            else s.Xf = delegate(double u, double v, double z) { return new[] { -u, v, z }; };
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
            s.Shadow(16, 0, 62, 8);
            s.Box(conc, -44, 76, -6.4, 6.4, 0, 3);
            s.Box(yellow, -44, 76, -6.4, -5.2, 3, 3.4); s.Box(yellow, -44, 76, 5.2, 6.4, 3, 3.4);
            foreach (double u in new[] { -40.0, -14.0 }) foreach (double v in new[] { -4.5, 4.5 }) s.Box(post, u - 0.6, u + 0.6, v - 0.6, v + 0.6, 3, 24);
            s.Box(RMat.Of(Ramp.Blue), -42, -12, -6, 6, 24, 26);                                  // the roof of the shelter
            s.Box(glass, -40, -14, -5.2, -4.4, 8, 22);                                           // the back wall
            s.Box(RMat.Of(Ramp.Wood), -36, -20, -3.4, -1, 6, 8);                                 // a bench
            s.Box(RMat.Of(Ramp.Wood), -36, -20, -4.2, -3.4, 8, 13);
            s.Frustum(post, 'z', -8, 4, 3, 30, 0.6, 0.5, 5);                                     // the pole with the sign
            s.Box(RMat.Of(Ramp.Red), -10.4, -5.6, 3.6, 4.4, 28, 34);
            s.Box(RMat.Of(Ramp.White), -9.6, -6.4, 3.7, 4.6, 29.5, 32.5);
        }

        /// <summary>
        /// The footbridge over the avenue at a stop: a deck at the height of a first floor over the two lanes and the tracks, with rails, two pillars, stairs down along
        /// the two pavements, and a stair from the middle of the deck down onto the platform. u runs along i, v along j; the middle of the deck is the origin.
        /// </summary>
        static void Footbridge(RayScene s)
        {
            RMat deck = RMat.Of(Ramp.Concrete), rail = RMat.Of(Ramp.Steel), step = RMat.Of(Ramp.Concrete, 1), post = RMat.Of(Ramp.Steel, -1);
            s.Shadow(0, 0, 18, 70);
            s.Box(deck, -9, 9, -66, 66, 24, 27);
            foreach (double u in new[] { -8.6, 8.6 }) s.Box(rail, u - 0.6, u + 0.6, -66, 66, 27, 38);
            s.Box(rail, -9, 9, -66.6, -65.4, 27, 38); s.Box(rail, -9, 9, 65.4, 66.6, 27, 38);
            foreach (double v in new[] { -48.0, 48.0 }) { s.Box(post, -4, 4, v - 2, v + 2, 0, 24); s.Box(deck, -7, 7, v - 3, v + 3, 21, 24); }
            for (int k = 0; k < 12; k++)                                                          // the stair on the north pavement, down towards -i
                s.Box(step, -9 - 6 * (k + 1), -9 - 6 * k, -70, -58, 0, 24 - 2 * (k + 1) + 1);
            for (int k = 0; k < 12; k++)                                                          // and on the south pavement, down towards +i
                s.Box(step, 9 + 6 * k, 9 + 6 * (k + 1), 58, 70, 0, 24 - 2 * (k + 1) + 1);
            for (int k = 0; k < 11; k++)                                                          // the middle one, down to the platform
                s.Box(step, 9 + 5.4 * k, 9 + 5.4 * (k + 1), -4.5, 4.5, 0, 24 - 1.95 * (k + 1) + 1);
            foreach (double v in new[] { -70.0, -58.0 }) s.Hull(rail, -9, v - 0.5, 38, -9, v + 0.5, 38, -81, v - 0.5, 14, -81, v + 0.5, 14, -9, v - 0.5, 36, -9, v + 0.5, 36, -81, v - 0.5, 12, -81, v + 0.5, 12);
            foreach (double v in new[] { 58.0, 70.0 }) s.Hull(rail, 9, v - 0.5, 38, 9, v + 0.5, 38, 81, v - 0.5, 14, 81, v + 0.5, 14, 9, v - 0.5, 36, 9, v + 0.5, 36, 81, v - 0.5, 12, 81, v + 0.5, 12);
        }

        static void AddTrams(List<Item> items, Iso g, AnimFrame f)
        {
            if (f.Flow == null) return;
            foreach (Commuter cm in f.Flow.Commuters)
            {
                int cx = g.X(cm.X, cm.Y), cy = g.Y(cm.X, cm.Y, cm.Z);
                if (!OnScreen(cx - 10, cy - 30, 20, 40)) continue;
                Commuter c2 = cm;
                double key = cm.X + cm.Y + 0.3;
                if (cm.Z > 12) key = Math.Max(key, CityFlow.BridgeI(c2.Stop) + 19.0 + 0.12);
                items.Add(new Item(key, delegate(Px p)
                {
                    double di = c2.FaceI, dj = c2.FaceJ;
                    bool moving = !c2.Waiting;
                    Citizen(p, c2.Style, 0, cx, cy, Math.Abs(di) >= Math.Abs(dj) ? di : 0, Math.Abs(di) >= Math.Abs(dj) ? 0 : dj, c2.Walked, moving);
                }));
            }
            foreach (Tram t in f.Flow.Trams)
            {
                double ci = t.Centre, cj = CityFlow.TrackJ(t.Dir);
                int sx0 = g.X(ci, cj), sy0 = g.Y(ci, cj, 0);
                if (!OnScreen(sx0 - 70, sy0 - 50, 140, 70)) continue;
                int dir = t.Dir;
                Sprite sp = GetSprite("tram" + (dir > 0 ? "P" : "M"), delegate { return MakeTram(dir); }, true);
                Tram tt = t;
                items.Add(new Item(ci + cj + 0.4, delegate(Px p)
                {
                    p.G.DrawImageUnscaled(sp.Bmp, sx0 - sp.Ax, sy0 - sp.Ay);
                    if (tt.Braking) { Point b1 = g.Pt3(ci * Iso.HW - tt.Dir * 31.6, cj * Iso.HW - 5, 7); p.RA(b1.X - 2, b1.Y - 2, 5, 5, 0xFF5A4A, 90); }
                    if (Pal.Night) { Point hl = g.Pt3(ci * Iso.HW + tt.Dir * 33, cj * Iso.HW, 7); Glow(p, hl.X, hl.Y, 14, 0xFFF2C0, 90); }
                    if (tt.Doors > 0)                                                                                    // the doors stand open: two bright strips
                        foreach (double du in new[] { -16.0, 16.5 })
                        {
                            Point d1 = g.Pt3(ci * Iso.HW + du + 1.7, cj * Iso.HW + 7.2, 15);
                            p.R(d1.X - 1, d1.Y, 3, 12, Pal.Shift(0xF2D88A));
                        }
                }));
            }
        }
    }
}
