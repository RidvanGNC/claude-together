// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The big buildings: the wings of the long complexes of flats, the sky bridges between them, glass towers with a glass pavilion at their foot.
    static partial class WorldArt
    {
        /// <summary>A wing of a long complex of flats: a slab with a window in every bay and a balcony on every other floor, a lobby canopy, a roof terrace.</summary>
        static void Wing(Iso g, CityBuilding b, double H)
        {
            Ramp wall = WallRamp(b.Wall);
            int nL = Math.Max(3, (int)Math.Round(b.W * 1.1)), nR = Math.Max(2, (int)Math.Round(b.D * 1.1));
            Walls(g, b, H, wall, TexFor(wall), nL, nR);
            for (int f = 0; f < b.Floors; f++)
            {
                if (f > 0) WindowsRow(g, b, true, f, nL, 10, 11, 6, false);
                else for (int k = 0; k < nL; k++) if (k != nL / 2) Window(g, b, true, (int)Math.Round(b.W * Iso.HW * (k + 0.5) / nL) - 5, 10, 6, 11, b.Seed + k, false, false);
                WindowsRow(g, b, false, f, nR, 10, 11, 6, false);
                if (f > 0 && f % 2 == 1)                                                     // a balcony in front of every window of every other floor
                    for (int k = 0; k < nL; k++)
                    {
                        double bi = b.I0 + b.W * (k + 0.5) / nL - 0.27;
                        g.Box(bi, b.J0 + b.D, f * b.FloorH + 3, 0.54, 0.2, 2, Ramp.Concrete);
                        g.Box(bi, b.J0 + b.D + 0.18, f * b.FloorH + 5, 0.54, 0.03, 4, Ramp.Steel);
                    }
            }
            DoorOnL(g, b, 14, 18, Ramp.Steel, true);
            Awning(g, b, (int)Math.Round((b.DoorI - b.I0) * Iso.HW) - 12, 24, 21, 4, Ramp.Steel, Ramp.White);
            FlatRoof(g, b, H, wall, true);
            Antenna(g, b.I0 + b.W * 0.8, b.J0 + b.D * 0.5, H, 24);
        }

        /// <summary>A glass curtain wall: a grid of panes between mullions, a darker band at the foot of every floor, slanting reflections, some panes lit at night.</summary>
        static Func<int, int, int> Curtain(CityBuilding b, bool left, int hl)
        {
            int fh = (int)b.FloorH;
            return delegate(int c, int r)
            {
                int fromBottom = hl - 1 - r, floor = fromBottom / fh, inF = fromBottom % fh;
                if (fromBottom < 3) return C(Ramp.Slate, left ? 2 : 1);
                bool mullion = c % 7 == 0;
                if (inF >= fh - 2 || inF < 2) return C(Ramp.Steel, left ? 2 : 1);                    // the slab at every floor
                if (mullion) return C(Ramp.Steel, left ? 3 : 2);
                if (Pal.Level < 0.7 && City.Hash(b.Seed + (c / 7) * 5 + (left ? 0 : 100), floor, 57) % 100 < 18 + (int)(60 * (1.0 - Pal.Level)))
                    return inF > fh / 2 ? Pal.WarmLightDeep : Pal.WarmLight;
                int tone = (inF * 3 / fh) == 2 ? (left ? 3 : 2) : ((inF * 3 / fh) == 1 ? (left ? 2 : 1) : (left ? 1 : 0));
                int rgb = C(Ramp.Glass, tone);
                if ((c + 2 * r) % 31 < 3 && inF > 3) rgb = Pal.Light(rgb, 0.3);                       // a slanting reflection
                return rgb;
            };
        }

        static void GlassWalls(Iso g, CityBuilding b, double H)
        {
            int hl = (int)H;
            g.FaceL(b.I0, b.J0 + b.D, 0, b.W, hl, C(Ramp.Glass, 2), Curtain(b, true, hl));
            g.FaceR(b.I0 + b.W, b.J0 + b.D, 0, b.D, hl, C(Ramp.Glass, 1), Curtain(b, false, hl));
            g.Top(b.I0, b.J0, H, b.W, b.D, C(Ramp.Steel, 3));
            int xW = g.X(b.I0, b.J0 + b.D), yW = g.Y(b.I0, b.J0 + b.D, 0), colsL = (int)Math.Round(b.W * Iso.HW);
            for (int c = 0; c < colsL; c++) g.P.RA(xW + c, yW + c / 2 - 3, 1, 3, 0x000000, 50);
            int xS = g.X(b.I0 + b.W, b.J0 + b.D), yS = g.Y(b.I0 + b.W, b.J0 + b.D, 0), colsR = (int)Math.Round(b.D * Iso.HW);
            for (int c = 0; c < colsR; c++) g.P.RA(xS + c, yS - c / 2 - 3, 1, 3, 0x000000, 60);
        }

        /// <summary>A glass tower: a curtain wall all round, a setback with a plant room on the roof, a mast with a red light.</summary>
        static void Tower(Iso g, CityBuilding b, double H)
        {
            GlassWalls(g, b, H);
            // a parapet and a setback on the roof, a plant room, a mast
            g.Box(b.I0 + 0.12, b.J0 + 0.12, H, b.W - 0.24, b.D - 0.24, 3, Ramp.Steel);
            g.Top(b.I0 + 0.2, b.J0 + 0.2, H + 1, b.W - 0.4, b.D - 0.4, C(Ramp.Asphalt, 2));
            g.Box(b.I0 + b.W * 0.22, b.J0 + b.D * 0.22, H + 1, b.W * 0.56, b.D * 0.56, 10, Ramp.Steel);
            g.Box(b.I0 + b.W * 0.3, b.J0 + b.D * 0.3, H + 11, b.W * 0.4, b.D * 0.4, 4, Ramp.White);
            int mx = g.X(b.I0 + b.W * 0.5, b.J0 + b.D * 0.5), my = g.Y(b.I0 + b.W * 0.5, b.J0 + b.D * 0.5, H + 15);
            g.P.R(mx, my - 30, 1, 30, C(Ramp.Steel, 1));
            g.P.R(mx - 2, my - 18, 5, 1, C(Ramp.Steel, 2));
            int lamp = Pal.Night ? Pal.NeonRed : Pal.Shift(0xE0504A);
            g.P.R(mx - 1, my - 32, 3, 3, lamp);
            if (curGlows != null && Pal.Night) curGlows.Add(new[] { mx - 1, my - 32, 3, 3, Pal.NeonRed });
        }

        /// <summary>A low glass pavilion: a storefront all round, a canopy over the door, a sign.</summary>
        static void Pavilion(Iso g, CityBuilding b, double H)
        {
            GlassWalls(g, b, H);
            g.Box(b.I0 - 0.05, b.J0 - 0.05, H, b.W + 0.1, b.D + 0.1, 2, Ramp.White);
            DoorOnL(g, b, 14, 17, Ramp.Steel, true);
            Awning(g, b, Math.Max(0, (int)Math.Round((b.DoorI - b.I0) * Iso.HW) - 13), 26, 19, 3, Ramp.Steel, Ramp.White);
            SignBoard(g, b, Loc.T("PLAZA"), 6, 26, (int)H - 8, 7, Ramp.Dark, Pal.NeonBlue, true);
            g.Box(b.I0 + b.W * 0.3, b.J0 + b.D * 0.3, H + 2, b.W * 0.4, b.D * 0.4, 3, Ramp.Steel);
        }

        /// <summary>A sky bridge between two wings: a glass tube on the height of the third floor, with a frame, hung between the walls over the walk.</summary>
        static void SkyBridge(Iso g, CityBuilding b)
        {
            int z0 = (int)b.Z0, h = (int)(b.FloorH - b.Z0);
            int hl = h;
            Func<int, int, int> glass = delegate(int c, int r)
            {
                if (r < 2 || r >= hl - 2) return C(Ramp.Steel, 2);
                if (c % 9 == 0) return C(Ramp.Steel, 3);
                int rgb = C(Ramp.Glass, r < hl / 2 ? 3 : 2);
                if ((c + 2 * r) % 23 < 2) rgb = Pal.Light(rgb, 0.3);
                return rgb;
            };
            g.FaceL(b.I0, b.J0 + b.D, z0, b.W, hl, C(Ramp.Glass, 2), glass);
            g.FaceR(b.I0 + b.W, b.J0 + b.D, z0, b.D, hl, C(Ramp.Glass, 1), glass);
            g.Top(b.I0, b.J0, z0 + hl, b.W, b.D, C(Ramp.Steel, 3));
            // a shadow on the walk under it
            int sx = g.X(b.I0 + b.W / 2, b.J0 + b.D / 2), sy = g.Y(b.I0 + b.W / 2, b.J0 + b.D / 2, 0);
            g.P.RA(sx - (int)(b.W * 10), sy - 2, (int)(b.W * 20), 5, 0x000000, 34);
        }
    }
}
