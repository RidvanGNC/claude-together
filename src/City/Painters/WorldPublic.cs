// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The public buildings of the city: the school with its yard and gym, the fire station, the hospital, the post office, the train station; and what stands round them.
    static partial class WorldArt
    {
        /// <summary>The school: three floors of red brick with rows of windows, a doorway with a canopy, a clock tower with a pyramid roof on the roof, a flag.</summary>
        static void School(Iso g, CityBuilding b, double H)
        {
            Walls(g, b, H, Ramp.Brick, TexFor(Ramp.Brick), 5, 3);
            for (int f = 0; f < b.Floors; f++)
            {
                WindowsRow(g, b, true, f, 5, 10, 11, 6, false);
                WindowsRow(g, b, false, f, 3, 10, 11, 6, false);
            }
            DoorOnL(g, b, 16, 18, Ramp.Wood, false);
            Awning(g, b, (int)Math.Round((b.DoorI - b.I0) * Iso.HW) - 12, 24, 22, 4, Ramp.Blue, Ramp.White);
            SignBoard(g, b, Loc.T("SCHOOL"), 36, 42, (int)H - 11, 8, Ramp.Dark, Pal.NeonYellow, false);
            FlatRoof(g, b, H, Ramp.Brick, false);
            // the clock tower in the middle of the roof
            double ti = b.I0 + b.W / 2 - 0.5, tj = b.J0 + b.D / 2 - 0.5;
            g.Box(ti, tj, H, 1.0, 1.0, 14, Ramp.Brick);
            int cx = g.X(ti, tj + 1.0) + 12, cy = g.Y(ti, tj + 1.0, H + 8);
            g.P.E(cx - 4, cy - 4, 9, 9, C(Ramp.White, 3)); g.P.R(cx, cy - 3, 1, 4, C(Ramp.Dark, 1)); g.P.R(cx, cy, 3, 1, C(Ramp.Dark, 1));
            Point[] roof = { g.Pt(ti - 0.1, tj + 1.1, H + 14), g.Pt(ti + 1.1, tj + 1.1, H + 14), g.Pt(ti + 1.1, tj - 0.1, H + 14), g.Pt(ti - 0.1, tj - 0.1, H + 14) };
            Point apex = g.Pt(ti + 0.5, tj + 0.5, H + 30);
            g.Poly(C(Ramp.Slate, 2), roof[1], roof[0], apex); g.Poly(C(Ramp.Slate, 1), roof[1], roof[2], apex);
            g.P.R(apex.X, apex.Y - 6, 1, 6, C(Ramp.Steel, 1));
        }

        /// <summary>An indoor sports hall: one big hall with a barrel roof, a band of high windows, a glass entrance with a canopy, the sign.</summary>
        static void Gym(Iso g, CityBuilding b, double H)
        {
            int hl = (int)H;
            Walls(g, b, H - 6, Ramp.Stone, TexFor(Ramp.Stone), 6, 5);
            int colsL = (int)Math.Round(b.W * Iso.HW), colsR = (int)Math.Round(b.D * Iso.HW);
            for (int c = 8; c < colsL - 14; c += 14) Window(g, b, true, c, 9, hl - 18, 8, b.Seed + c, false, false);          // high windows under the roof
            for (int c = 8; c < colsR - 14; c += 14) Window(g, b, false, c, 9, hl - 18, 8, b.Seed + c + 40, false, false);
            DoorOnL(g, b, 24, 18, Ramp.Steel, true);
            Awning(g, b, (int)Math.Round((b.DoorI - b.I0) * Iso.HW) - 18, 36, 21, 4, Ramp.Blue, Ramp.White);
            SignBoard(g, b, Loc.T("GYM"), 24, colsL - 48, hl - 40, 10, Ramp.Blue, 0xFFFFFF, false);
            // the barrel roof: a long arched shape along i made of slanting steps, light in the middle
            for (int k = 0; k < 6; k++)
            {
                double inset = 0.05 + k * 0.07, z0 = H - 6 + k * 3.6;
                g.Box(b.I0, b.J0 + inset, z0, b.W, b.D - inset * 2, 4, k % 2 == 0 ? Ramp.Blue : Ramp.Steel);
            }
            g.Top(b.I0 + 0.1, b.J0 + 0.4, H - 6 + 6 * 3.6 + 4, b.W - 0.2, b.D - 0.8, C(Ramp.Blue, 3));
        }

        /// <summary>The fire station: a red brick house with two big doors (one open, a light inside), a tall hose tower, the name, a flag.</summary>
        static void FireStation(Iso g, CityBuilding b, double H)
        {
            Walls(g, b, H, Ramp.Terra, TexFor(Ramp.Terra), 4, 3);
            int colsL = (int)Math.Round(b.W * Iso.HW);
            int xW = g.X(b.I0, b.J0 + b.D), yW = g.Y(b.I0, b.J0 + b.D, 0);
            for (int d = 0; d < 2; d++)                                                           // the two big doors of the engine bay
            {
                int c0 = 10 + d * 40;
                for (int c = 0; c < 32; c++)
                {
                    int x = xW + c0 + c, yb = yW + (c0 + c) / 2;
                    bool frame = c < 2 || c > 29;
                    g.P.R(x, yb - 20, 1, 20, frame ? C(Ramp.White, 2) : (d == 0 ? C(Ramp.Dark, 2) : (c % 4 < 2 ? C(Ramp.Steel, 2) : C(Ramp.Steel, 1))));
                    if (!frame && d == 0 && c % 6 == 3) g.P.R(x, yb - 12, 1, 10, Pal.Shift(0xE04030));        // the truck inside, in the dark
                }
                g.P.R(xW + c0 + 6, yW + (c0 + 6) / 2 - 22, 20, 2, C(Ramp.Red, 3));
            }
            WindowsRow(g, b, true, 1, 4, 10, 8, 4, false);
            WindowsRow(g, b, false, 0, 3, 10, 10, 6, false); WindowsRow(g, b, false, 1, 3, 10, 10, 4, false);
            SignBoard(g, b, Loc.T("FIRE"), 10, 70, 24, 6, Ramp.Dark, Pal.NeonRed, true);
            FlatRoof(g, b, H, Ramp.Terra, false);
            double ti = b.I0 + b.W - 1.0, tj = b.J0 + 0.2;                                         // the hose tower
            g.Box(ti, tj, H, 0.8, 0.8, 16, Ramp.Terra);
            g.Box(ti - 0.05, tj - 0.05, H + 16, 0.9, 0.9, 3, Ramp.Stone);
        }

        /// <summary>The hospital: five floors of white wall with tight rows of windows, a red cross on the front, an entrance with a canopy for ambulances, a helipad on the roof.</summary>
        static void Hospital(Iso g, CityBuilding b, double H)
        {
            Walls(g, b, H, Ramp.White, delegate(Ramp r, int tone) { return Stucco(C(r, tone - 1), C(r, Math.Min(3, tone + 1))); }, 6, 4);
            for (int f = 0; f < b.Floors; f++)
            {
                if (f > 0) WindowsRow(g, b, true, f, 6, 10, 11, 4, false);
                else for (int k = 0; k < 6; k++) if (k != 2 && k != 3) Window(g, b, true, (int)Math.Round(b.W * Iso.HW * (k + 0.5) / 6) - 5, 10, 4, 11, b.Seed + k, false, false);
                WindowsRow(g, b, false, f, 4, 10, 11, 4, false);
            }
            DoorOnL(g, b, 22, 17, Ramp.Steel, true);
            Awning(g, b, (int)Math.Round((b.DoorI - b.I0) * Iso.HW) - 20, 40, 20, 4, Ramp.White, Ramp.Red);
            // the red cross high on the front
            int xW = g.X(b.I0, b.J0 + b.D), yW = g.Y(b.I0, b.J0 + b.D, 0), cc = (int)Math.Round((b.DoorI - b.I0) * Iso.HW);
            int cx = xW + cc, cy = yW + cc / 2 - (int)H + 8;
            g.P.R(cx - 8, cy - 2, 17, 5, C(Ramp.Red, 2)); g.P.R(cx - 2, cy - 8, 5, 17, C(Ramp.Red, 2));
            FlatRoof(g, b, H, Ramp.White, false);
            // the helipad: a dark square with a yellow circle and an H
            double hi = b.I0 + b.W - 1.9, hj = b.J0 + 0.5;
            g.Top(hi, hj, H + 1, 1.5, 1.5, C(Ramp.Dark, 2));
            int hx = g.X(hi + 0.75, hj + 0.75), hy = g.Y(hi + 0.75, hj + 0.75, H + 1);
            g.P.G.DrawEllipse(new Pen(Px.Rgb(C(Ramp.Yellow, 2)), 1f), hx - 12, hy - 5, 24, 11);
            PixelFont.Draw(g.P, "H", hx - 1, hy - 3, C(Ramp.Yellow, 3));
            SignBoard(g, b, Loc.T("HOSPITAL"), 20, 80, (int)H - 11, 8, Ramp.Dark, Pal.NeonRed, true);
        }

        /// <summary>The post office: a small cream building with a yellow band and the name, a red canopy, a flag, a mailbox in front.</summary>
        static void PostOffice(Iso g, CityBuilding b, double H)
        {
            Walls(g, b, H, Ramp.Cream, TexFor(Ramp.Cream), 4, 3);
            for (int f = 0; f < b.Floors; f++)
            {
                if (f > 0) WindowsRow(g, b, true, f, 3, 10, 10, 5, false);
                WindowsRow(g, b, false, f, 3, 10, 10, 5, false);
            }
            Window(g, b, true, 8, 14, 5, 12, b.Seed + 1, false, false); Window(g, b, true, (int)Math.Round(b.W * Iso.HW) - 22, 14, 5, 12, b.Seed + 2, false, false);
            DoorOnL(g, b, 14, 17, Ramp.Steel, true);
            Awning(g, b, (int)Math.Round((b.DoorI - b.I0) * Iso.HW) - 14, 28, 20, 4, Ramp.Red, Ramp.Yellow);
            SignBoard(g, b, Loc.T("POST"), 10, (int)Math.Round(b.W * Iso.HW) - 20, 24, 8, Ramp.Yellow, 0xB02030, false);
            FlatRoof(g, b, H, Ramp.Cream, false);
        }

        /// <summary>The train station: a long stone hall with tall arched windows and an arched entrance, a clock tower in the middle, a canopy. The lines run below the city (not shown).</summary>
        static void TrainStation(Iso g, CityBuilding b, double H)
        {
            Walls(g, b, H, Ramp.Stone, TexFor(Ramp.Stone), 6, 4);
            int colsL = (int)Math.Round(b.W * Iso.HW);
            for (int k = 0; k < 5; k++) if (k != 2) Window(g, b, true, (int)Math.Round(colsL * (k + 0.5) / 5) - 6, 12, 6, 20, b.Seed + k, false, true);
            for (int k = 0; k < 4; k++) Window(g, b, false, (int)Math.Round(b.D * Iso.HW * (k + 0.5) / 4) - 6, 12, 6, 20, b.Seed + 9 + k, false, true);
            DoorOnL(g, b, 18, 22, Ramp.Steel, true);
            Awning(g, b, (int)Math.Round((b.DoorI - b.I0) * Iso.HW) - 22, 44, 25, 5, Ramp.Blue, Ramp.White);
            SignBoard(g, b, Loc.T("STATION"), 30, colsL - 60, 26, 7, Ramp.Dark, 0xFFFFFF, true);
            FlatRoof(g, b, H, Ramp.Stone, false);
            double ti = b.I0 + b.W / 2 - 0.6, tj = b.J0 + b.D * 0.35;
            g.Box(ti, tj, H, 1.2, 1.2, 22, Ramp.Stone);
            int cx = g.X(ti, tj + 1.2) + 14, cy = g.Y(ti, tj + 1.2, H + 14);
            g.P.E(cx - 5, cy - 5, 11, 11, C(Ramp.White, 3)); g.P.R(cx, cy - 4, 1, 5, C(Ramp.Dark, 1)); g.P.R(cx, cy, 3, 1, C(Ramp.Dark, 1));
            Point apex = g.Pt(ti + 0.6, tj + 0.6, H + 40);
            g.Poly(C(Ramp.Slate, 2), g.Pt(ti + 1.3, tj + 1.3, H + 22), g.Pt(ti - 0.1, tj + 1.3, H + 22), apex);
            g.Poly(C(Ramp.Slate, 1), g.Pt(ti + 1.3, tj + 1.3, H + 22), g.Pt(ti + 1.3, tj - 0.1, H + 22), apex);
            // the glass roof of the platform hall behind the front hall
            g.Box(b.I0 + 0.3, b.J0 + 0.3, H, b.W - 0.6, b.D * 0.28, 5, Ramp.Glass);
        }

        // ---------- props ----------

        static void PublicProp(RayScene s, int kind, int seed)
        {
            RMat steel = RMat.Of(Ramp.Steel), white = RMat.Of(Ramp.White);
            switch (kind)
            {
                case 49:                                                    // a basketball hoop: a pole, a board, a ring
                    s.Shadow(2, 2, 7, 4);
                    s.Frustum(steel, 'z', 0, 0, 0, 30, 1.0, 0.8, 6);
                    s.Box(white, -5, 5, 0.6, 1.4, 28, 38);
                    s.Frustum(RMat.Of(Ramp.Orange), 'z', 0, 4.5, 28, 0.8, 3, 3, 8);
                    break;
                case 50:                                                    // a climbing frame with a slide
                    s.Shadow(0, 0, 18, 10);
                    foreach (double u in new[] { -8.0, 8.0 }) foreach (double v in new[] { -6.0, 6.0 }) s.Box(RMat.Of(Ramp.Blue), u - 0.8, u + 0.8, v - 0.8, v + 0.8, 0, 22);
                    s.Box(RMat.Of(Ramp.Yellow), -9, 9, -7, 7, 20, 22);
                    s.Box(RMat.Of(Ramp.Red), -9, 9, -7, -6, 22, 27); s.Box(RMat.Of(Ramp.Red), -9, 9, 6, 7, 22, 27);
                    s.Hull(RMat.Of(Ramp.Orange), 9, -3, 20, 9, 3, 20, 26, -3, 2, 26, 3, 2, 9, -3, 21.5, 9, 3, 21.5, 26, -3, 3.5, 26, 3, 3.5);
                    break;
                case 51:                                                    // a swing set: two posts, a bar, two swings
                    s.Shadow(0, 0, 16, 8);
                    foreach (double u in new[] { -13.0, 13.0 }) { s.Hull(steel, u - 1, -6, 0, u + 1, -6, 0, u, 0, 26, u + 1, 0, 26, u - 1, 6, 0, u + 1, 6, 0); }
                    s.Box(steel, -13, 13, -0.6, 0.6, 25, 27);
                    foreach (double u in new[] { -5.0, 5.0 }) { s.Box(steel, u - 0.3, u + 0.3, -0.3, 0.3, 8, 25); s.Box(RMat.Of(Ramp.Red), u - 2.5, u + 2.5, -1.5, 1.5, 6, 8); }
                    break;
                case 52:                                                    // a fire engine (seed 0) or an ambulance (seed 1), looking along +i
                    {
                        bool amb = seed == 1;
                        RMat body = RMat.Of(amb ? Ramp.White : Ramp.Red), dark = RMat.Of(Ramp.Dark, 2);
                        s.Shadow(0, 0, 30, 11);
                        s.Box(dark, -26, 24, -6, 6, 3, 7);
                        s.Box(body, 6, 24, -7, 7, 6, 19); s.Box(RMat.Glassy(0), 22.6, 24.4, -5.5, 5.5, 11, 17.5);
                        s.Box(body, -26, 6, -7, 7, 6, amb ? 22 : 17);
                        if (amb) { s.Box(RMat.Of(Ramp.Red), -26, 6, -7.4, 7.4, 11, 13); s.Sphere(RMat.Lamp(0xFF4030), 14, -3, 20.5, 1.6); s.Sphere(RMat.Lamp(0x4080FF), 14, 3, 20.5, 1.6); }
                        else
                        {
                            s.Box(white, -26, 6, -7.4, 7.4, 10, 11.5);                                   // a white stripe
                            s.Box(RMat.Of(Ramp.Steel, 1), -24, 4, -2, 2, 17, 19);                          // the ladder on the roof
                            for (double u = -23; u < 4; u += 3) s.Box(RMat.Of(Ramp.Steel, 2), u, u + 0.7, -3, 3, 19, 20);
                            s.Sphere(RMat.Lamp(0xFF4030), 16, 0, 20.5, 1.8);
                        }
                        foreach (double u in new[] { 16.0, -14.0 }) foreach (double v in new[] { -7.0, 7.0 }) Wheel(s, u, v, 5.8);
                        break;
                    }
                case 53:                                                    // a red mailbox on a post
                    s.Shadow(0, 0, 5, 3);
                    s.Box(RMat.Of(Ramp.Steel, -1), -0.7, 0.7, -0.7, 0.7, 0, 8);
                    s.Box(RMat.Of(Ramp.Red), -4, 4, -3, 3, 8, 17); s.Box(RMat.Of(Ramp.Red, 1), -4.4, 4.4, -3.4, 3.4, 15, 17.4);
                    s.Box(RMat.Of(Ramp.Dark, 1), -2.5, 2.5, 3.0, 3.5, 12, 13.2);
                    break;
            }
        }
    }
}
