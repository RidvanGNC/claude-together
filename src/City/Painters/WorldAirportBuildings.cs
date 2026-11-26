// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The buildings and things of the airport: the terminal, the control tower, the hangars, the windsock, the fuel tanks, the jet bridges, the baggage train.
    static partial class WorldArt
    {
        /// <summary>The terminal: a long low hall of white wall with a curtain of glass along the front (the landside, towards the city), a canopy over the entrance, the name, vents on the roof.</summary>
        static void AirportTerminal(Iso g, CityBuilding b, double H)
        {
            Walls(g, b, H, Ramp.White, TexFor(Ramp.White), 0, 0);
            int cols = (int)Math.Round(b.W * Iso.HW);
            int xW = g.X(b.I0, b.J0 + b.D), yW = g.Y(b.I0, b.J0 + b.D, 0);
            bool night = Pal.Night;
            for (int c = 8; c < cols - 8; c++)                                                        // the curtain wall of glass: panels, mullions, a lighter strip now and then
            {
                int x = xW + c, yb = yW + c / 2;
                bool mull = c % 14 == 0, shine = (c / 3) % 9 == 4;
                int top = night ? 0xF0C878 : (shine ? 0xA8D0EC : 0x7FB4DE), low = night ? 0xD8A050 : (shine ? 0x78A8D0 : 0x4F86B8);
                int h = (int)H - 5;
                if (mull) g.P.R(x, yb - h - 2, 1, h, C(Ramp.White, 2));
                else { g.P.R(x, yb - h - 2, 1, h / 2, Pal.Shift(top)); g.P.R(x, yb - h - 2 + h / 2, 1, h - h / 2, Pal.Shift(low)); }
            }
            g.P.R(xW + 8, yW + 4 - (int)H + 1, 1, 1, 0);                                              // (keeps the first column's row defined)
            if (night && curGlows != null) curGlows.Add(new[] { xW + 8, yW + 4 - (int)H + 1, cols - 16, (int)H - 4, Pal.WarmLightDeep });
            WindowsRow(g, b, false, 0, 2, 12, 9, 5, false);                                            // the end wall
            int mid = cols / 2;
            Awning(g, b, mid - 30, 60, (int)H - 6, 4, Ramp.Steel, Ramp.White);
            SignBoard(g, b, Loc.T("AIRPORT"), mid - 26, 52, (int)H - 3, 6, Ramp.Dark, Pal.NeonBlue, true);
            DoorOnL(g, b, 30, 14, Ramp.Steel, true);
            FlatRoof(g, b, H, Ramp.White, false);
            for (int k = 0; k < 6; k++) g.Box(b.I0 + 2.5 + k * 4.2, b.J0 + 1.0, H, 1.4, 0.9, 3, Ramp.Steel);
        }

        /// <summary>The control tower: a base, a slender white shaft, a wide cab of dark glass with a roof that overhangs, a mast and a red lamp.</summary>
        static void AirportTower(Iso g, CityBuilding b, double H)
        {
            double ci = b.I0 + b.W / 2, cj = b.J0 + b.D / 2;
            g.Box(b.I0, b.J0, 0, b.W, b.D, 14, Ramp.Concrete);
            g.Box(b.I0 + 0.1, b.J0 + 0.1, 14, b.W - 0.2, b.D - 0.2, 3, Ramp.Stone);
            int shaft = (int)H - 14 - 17 - 3;
            g.Box(ci - 0.4, cj - 0.4, 17, 0.8, 0.8, shaft, Ramp.White);
            double cab = 0.95;                                                                          // half the width of the cab
            int cz = 17 + shaft, glassL = Pal.Shift(Pal.Night ? 0xF0C878 : 0x4F86B8), glassR = Pal.Shift(Pal.Night ? 0xD8A050 : 0x3C6A92);
            g.Box(ci - cab, cj - cab, cz, cab * 2, cab * 2, 9, glassL, glassR, C(Ramp.White, 3));
            g.Box(ci - cab - 0.12, cj - cab - 0.12, cz + 9, cab * 2 + 0.24, cab * 2 + 0.24, 2, Ramp.Steel);
            g.Box(ci - 0.05, cj - 0.05, cz + 11, 0.1, 0.1, 12, Ramp.Dark);
            int lx = g.X(ci, cj), ly = g.Y(ci, cj, cz + 23);
            g.P.R(lx - 1, ly - 1, 3, 3, Pal.Night ? Pal.NeonRed : Pal.Shift(0xE0504A));
            if (Pal.Night && curGlows != null) { curGlows.Add(new[] { lx - 2, ly - 2, 5, 5, Pal.NeonRed }); curGlows.Add(new[] { lx - 14, g.Y(ci, cj, cz + 8) - 9, 29, 9, Pal.WarmLightDeep }); }
        }

        /// <summary>A hangar: a wide steel shed with a big sliding door on the front, a yellow and black band over it, a flat roof.</summary>
        static void AirportHangar(Iso g, CityBuilding b, double H)
        {
            Walls(g, b, H, Ramp.Steel, TexFor(Ramp.Steel), 0, 0);
            int cols = (int)Math.Round(b.W * Iso.HW);
            int xW = g.X(b.I0, b.J0 + b.D), yW = g.Y(b.I0, b.J0 + b.D, 0);
            for (int c = 8; c < cols - 8; c++)
            {
                int x = xW + c, yb = yW + c / 2;
                bool seam = c % 12 == 0;
                g.P.R(x, yb - (int)H + 5, 1, (int)H - 5, seam ? C(Ramp.Dark, 3) : C(Ramp.Steel, c % 24 < 12 ? 2 : 1));
                g.P.R(x, yb - (int)H + 2, 1, 3, ((c / 3) % 2 == 0) ? C(Ramp.Yellow, 3) : C(Ramp.Dark, 1));
            }
            WindowsRow(g, b, false, 0, 2, 10, 8, 6, false);
            SignBoard(g, b, Loc.T("HANGAR"), cols / 2 - 22, 44, (int)H - 9, 6, Ramp.Dark, Pal.NeonYellow, false);
            FlatRoof(g, b, H, Ramp.Steel, false);
        }

        // ---------- the small things ----------

        /// <summary>A windsock: a pole with a bent sleeve of orange and white rings.</summary>
        static void Windsock(RayScene s, int seed)
        {
            RMat pole = RMat.Of(Ramp.White), org = RMat.Of(Ramp.Orange), wht = RMat.Of(Ramp.White);
            s.Shadow(0, 0, 8, 4);
            s.Box(RMat.Of(Ramp.Concrete), -2.5, 2.5, -2.5, 2.5, 0, 2);
            s.Frustum(pole, 'z', 0, 0, 2, 40, 0.8, 0.6, 6);
            for (int k = 0; k < 6; k++)
            {
                double u = 1 + k * 3.4, r = 3.3 - k * 0.45, drop = k * k * 0.18;
                s.Box(k % 2 == 0 ? org : wht, u, u + 3.4, -r, r, 40 - drop - r, 40 - drop + r);
            }
        }

        /// <summary>A fuel tank: a tall white cylinder with a red band and a ladder.</summary>
        static void FuelTank(RayScene s)
        {
            s.Shadow(0, 2, 18, 8);
            s.Frustum(RMat.Of(Ramp.White), 'z', 0, 0, 0, 24, 14, 14, 14);
            s.Frustum(RMat.Of(Ramp.Red), 'z', 0, 0, 10, 14, 14.4, 14.4, 14);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', 0, 0, 24, 26, 12, 8, 14);
            s.Box(RMat.Of(Ramp.Steel), 13, 14.2, -1.5, 1.5, 0, 24);
        }

        /// <summary>A jet bridge: a column, a corridor along -j towards the aircraft and a round cab at its end. It leaves the back of the terminal (the origin) towards the apron.</summary>
        static void JetBridge(RayScene s)
        {
            RMat wall = RMat.Of(Ramp.White), roof = RMat.Of(Ramp.Steel), glass = RMat.Of(Ramp.Water, 1);
            s.Shadow(0, -32, 8, 30);
            s.Box(wall, -4.5, 4.5, -3, 0, 4, 17);                                                   // the rotunda at the terminal
            s.Box(wall, -3.4, 3.4, -52, -3, 8, 15.5);                                                 // the corridor
            s.Box(glass, -3.5, 3.5, -50, -8, 10.5, 13.5);
            s.Box(roof, -3.7, 3.7, -52.5, -3, 15.5, 16.5);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', 0, -46, 0, 9, 1.4, 1.2, 6);                           // the column with the wheels
            s.Box(RMat.Of(Ramp.Dark, 1), -3, 3, -48, -44, 0, 1.5);
            s.Frustum(wall, 'z', 0, -55, 6, 18, 5.0, 5.0, 12);                                         // the cab at the end
            s.Frustum(roof, 'z', 0, -55, 18, 19, 5.2, 5.2, 12);
        }

        /// <summary>A baggage train: a small tug with three carts of cases.</summary>
        static void BaggageTrain(RayScene s)
        {
            RMat yellow = RMat.Of(Ramp.Yellow), dark = RMat.Of(Ramp.Dark, 1), steel = RMat.Of(Ramp.Steel);
            s.Shadow(24, 0, 34, 6);
            s.Box(yellow, 38, 52, -4.5, 4.5, 3, 9); s.Box(yellow, 41, 47, -4, 4, 9, 14); s.Box(RMat.Of(Ramp.Water, 1), 41.3, 46.7, -3.6, 3.6, 10, 13);
            foreach (double wx in new[] { 40.0, 50.0 }) { s.Box(dark, wx - 2.2, wx + 2.2, -5.2, -4.2, 0, 4.4); s.Box(dark, wx - 2.2, wx + 2.2, 4.2, 5.2, 0, 4.4); }
            for (int k = 0; k < 3; k++)
            {
                double u0 = k * 12.5;
                s.Box(steel, u0, u0 + 10, -4, 4, 2.5, 4);
                s.Box(RMat.Of(k == 1 ? Ramp.Blue : Ramp.Wood), u0 + 1, u0 + 9, -3.4, 3.4, 4, 9 + k % 2 * 3);
                s.Box(dark, u0 + 1.5, u0 + 4, -4.4, -3.8, 0, 3); s.Box(dark, u0 + 6.5, u0 + 9, -4.4, -3.8, 0, 3);
            }
        }
    }
}
