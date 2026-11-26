// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The main lobby of the airport (tickets, check-in, security): the biggest and highest building of it, a glass hall under one great vaulted metal roof, linked to the hall of the
    // waiting passengers behind it, with a flat canopy on iron columns over the way in along its whole front. Also the painted marks of the forecourt's roads.
    static partial class WorldArt
    {
        const double LobbyRise = 42;                                            // how high the vault rises above the walls
        const double LobbyEave = 0.45;                                          // how far the roof reaches over the end walls (tiles)

        /// <summary>The height of the vault above the walls at a place across the depth of the lobby (0 at the back, 1 at the front).</summary>
        static double Vault(double t) { return LobbyRise * Math.Sin(Math.PI * Math.Max(0, Math.Min(1, t))); }

        /// <summary>The colour of a pane of the lobby's glass: lighter towards the sky by day, warm at night.</summary>
        static int PaneColour(bool left, double up, bool night, int column)
        {
            if (night) return Pal.Shift(up > 0.66 ? 0xB8864A : (up > 0.33 ? 0xE0AC5C : 0xF4CE7C));
            bool shine = column % 11 == 4 || column % 11 == 5;
            int rgb = up > 0.66 ? 0xA9D4F0 : (up > 0.33 ? 0x7FB4DE : 0x4F86B8);
            if (shine) rgb = Pal.Light(rgb, 0.18);
            if (!left) rgb = Pal.Light(rgb, -0.18);
            return Pal.Shift(rgb);
        }

        static void AirportLobby(Iso g, CityBuilding b, double H)
        {
            bool night = Pal.Night;
            int h = (int)H, colsL = (int)Math.Round(b.W * Iso.HW), colsR = (int)Math.Round(b.D * Iso.HW);
            double i1 = b.I0 + b.W, j1 = b.J0 + b.D;
            int frame = C(Ramp.White, 2), frameDim = C(Ramp.White, 1), steel = C(Ramp.Steel, 1);
            // the front: a wall of glass in a white grid
            int xW = g.X(b.I0, j1), yW = g.Y(b.I0, j1, 0);
            for (int c = 0; c < colsL; c++)
            {
                int x = xW + c, yb = yW + c / 2;
                bool post = c % 24 < 2 || c >= colsL - 3;
                g.P.R(x, yb - h, 1, h, frame);
                if (post) continue;
                for (int z = 3; z < h - 3; z++)
                {
                    if (z == 30 || z == 31 || z == 47) continue;                       // the rails of the grid
                    g.P.P(x, yb - z, PaneColour(true, z / H, night, c / 3));
                }
                g.P.P(x, yb - 1, steel); g.P.P(x, yb - 2, steel);
            }
            // doors along the front, a pair every four tiles
            for (int c0 = 40; c0 + 40 < colsL; c0 += 96)
                for (int c = 0; c < 34; c++)
                {
                    int x = xW + c0 + c, yb = yW + (c0 + c) / 2;
                    bool edge = c < 2 || c >= 32 || c == 16 || c == 17;
                    g.P.R(x, yb - 28, 1, 28, edge ? C(Ramp.Steel, 2) : (night ? Pal.WarmLight : Pal.Shift(c % 7 < 2 ? 0xD8EEFA : 0xA9D4F0)));
                    g.P.R(x, yb - 29, 1, 2, C(Ramp.Steel, 3));
                    if (c == 13 || c == 20) g.P.R(x, yb - 17, 1, 6, C(Ramp.Yellow, 3));
                }
            // the end wall (it faces +i): glass up to the eaves and the great arched window above it, under the vault
            int xS = g.X(i1, j1), yS = g.Y(i1, j1, 0);
            for (int c = 0; c < colsR; c++)
            {
                int x = xS + c, yb = yS - c / 2;
                double t = 1.0 - (c + 0.5) / colsR;
                int top = h + (int)Math.Round(Vault(t));
                bool post = c % 24 < 2 || c >= colsR - 2;
                g.P.R(x, yb - top, 1, top, frameDim);
                if (post) continue;
                for (int z = 3; z < top - 3; z++)
                {
                    if (z == 30 || z == 31 || z == 47 || z == h - 2 || z == h - 1) continue;
                    g.P.P(x, yb - z, PaneColour(false, z / (H + LobbyRise), night, c / 3));
                }
            }
            // the roof: one great vault of metal from the back to the front, painted in slices from the far one to the near one
            const int slices = 30;
            double ia = b.I0 - LobbyEave, ib = i1 + LobbyEave;
            for (int k = 0; k < slices; k++)
            {
                double t0 = k / (double)slices, t1 = (k + 1) / (double)slices, ja = b.J0 + t0 * b.D, jb = b.J0 + t1 * b.D;
                double z0 = H + Vault(t0), z1 = H + Vault(t1), slope = z1 - z0;
                int tone = slope > 2.6 ? 1 : (slope > 0.8 ? 2 : (slope > -2.6 ? 3 : 2));
                int rgb = C(Ramp.Steel, tone);
                if (slope <= -4.0) rgb = C(Ramp.Steel, 1);
                g.Poly(rgb, g.Pt(ia, ja, z0), g.Pt(ib, ja, z0), g.Pt(ib, jb, z1), g.Pt(ia, jb, z1));
            }
            // the skylight along the crown, and the seams of the metal sheets that follow the curve
            for (int k = slices * 44 / 100; k < slices * 58 / 100; k++)
            {
                double t0 = k / (double)slices, t1 = (k + 1) / (double)slices, ja = b.J0 + t0 * b.D, jb = b.J0 + t1 * b.D, z0 = H + Vault(t0) + 0.5, z1 = H + Vault(t1) + 0.5;
                for (double i = b.I0 + 1.0; i + 1.4 < i1 - 0.6; i += 2.0)
                    g.Poly(night ? Pal.Shift(k % 2 == 0 ? 0xD8A050 : 0xB8864A) : Pal.Shift(k % 2 == 0 ? 0xA9D4F0 : 0x7FB4DE), g.Pt(i, ja, z0), g.Pt(i + 1.4, ja, z0), g.Pt(i + 1.4, jb, z1), g.Pt(i, jb, z1));
            }
            for (double i = ia + 1.6; i < ib - 0.4; i += 2.0)
                for (int k = 0; k < slices; k++)
                {
                    if (k >= slices * 44 / 100 && k < slices * 58 / 100) continue;
                    double t0 = k / (double)slices, t1 = (k + 1) / (double)slices;
                    g.Line(g.X(i, b.J0 + t0 * b.D), g.Y(i, b.J0 + t0 * b.D, H + Vault(t0)), g.X(i, b.J0 + t1 * b.D), g.Y(i, b.J0 + t1 * b.D, H + Vault(t1)), C(Ramp.Steel, 1), 1);
                }
            // the rims: a white edge along the arch at the near end and along the front eave
            for (int k = 0; k < slices; k++)
            {
                double t0 = k / (double)slices, t1 = (k + 1) / (double)slices, ja = b.J0 + t0 * b.D, jb = b.J0 + t1 * b.D, z0 = H + Vault(t0), z1 = H + Vault(t1);
                g.Poly(C(Ramp.White, 2), g.Pt(ib, ja, z0), g.Pt(ib, jb, z1), g.Pt(ib, jb, z1 - 4), g.Pt(ib, ja, z0 - 4));
                g.Line(g.X(ib, ja), g.Y(ib, ja, z0), g.X(ib, jb), g.Y(ib, jb, z1), C(Ramp.White, 3), 2);
            }
            g.Poly(C(Ramp.White, 2), g.Pt(ia, j1 + 0.12, H + 2), g.Pt(ib, j1 + 0.12, H + 2), g.Pt(ib, j1 + 0.12, H - 4), g.Pt(ia, j1 + 0.12, H - 4));
            g.Line(g.X(ia, j1 + 0.12), g.Y(ia, j1 + 0.12, H + 2), g.X(ib, j1 + 0.12), g.Y(ib, j1 + 0.12, H + 2), C(Ramp.White, 3), 1);
            // the departures sign on the glass under the eave, at both ends
            string dep = Loc.T("DEPARTURES");
            int wide = PixelFont.Width(dep) * 2 + 8;
            int glows = curGlows != null ? curGlows.Count : 0;
            SignBoard(g, b, dep, 30, wide, h - 13, 9, Ramp.Dark, Pal.NeonYellow, true);
            SignBoard(g, b, dep, colsL - 30 - wide, wide, h - 13, 9, Ramp.Dark, Pal.NeonYellow, true);
            if (curGlows != null) curGlows.RemoveRange(glows, curGlows.Count - glows);        // the letters shine by themselves: a square glow round a long slanting board would lie beside it
        }

        /// <summary>The short glass hall that joins the lobby to the hall of the waiting passengers.</summary>
        static void AirportLink(Iso g, CityBuilding b, double H)
        {
            bool night = Pal.Night;
            Walls(g, b, H, Ramp.White, TexFor(Ramp.White), 0, 0);
            int h = (int)H, colsL = (int)Math.Round(b.W * Iso.HW), colsR = (int)Math.Round(b.D * Iso.HW);
            int xW = g.X(b.I0, b.J0 + b.D), yW = g.Y(b.I0, b.J0 + b.D, 0), xS = g.X(b.I0 + b.W, b.J0 + b.D), yS = g.Y(b.I0 + b.W, b.J0 + b.D, 0);
            for (int c = 3; c < colsL - 3; c++) if (c % 12 > 1) for (int z = 5; z < h - 4; z++) g.P.P(xW + c, yW + c / 2 - z, PaneColour(true, z / H, night, c / 3));
            for (int c = 3; c < colsR - 3; c++) if (c % 12 > 1) for (int z = 5; z < h - 4; z++) g.P.P(xS + c, yS - c / 2 - z, PaneColour(false, z / H, night, c / 3));
            FlatRoof(g, b, H, Ramp.White, false);
        }

        // ---------- the canopy over the way in ----------

        const double CanopyDepth = 36, CanopyZ = 50, CanopyTop = 54;          // pixels: how far it reaches out, how high it hangs (high enough that the doors are seen under it)

        /// <summary>The flat canopy along the front of the lobby with the name of the airport standing on its edge. Its origin is the middle of the lobby's front on the ground.</summary>
        static Sprite MakeLobbyCanopy(double halfWidth)
        {
            RayScene s = new RayScene();
            bool night = Pal.Night;
            double hw = halfWidth, end = CanopyDepth;
            RMat top = RMat.Of(Ramp.White, -1), blue = RMat.Of(Ramp.Blue, 1), steel = RMat.Of(Ramp.Steel), board = RMat.Of(Ramp.Blue, -1), edge = RMat.Of(Ramp.White);
            s.Box(top, -hw, hw, 1, end, CanopyZ + 1.4, CanopyTop);
            s.Box(steel, -hw + 2, hw - 2, 1, end - 1, CanopyZ, CanopyZ + 1.4);
            s.Box(blue, -hw - 0.6, hw + 0.6, end, end + 1.4, CanopyZ - 0.8, CanopyTop + 0.8);               // the front edge
            s.Box(blue, hw, hw + 1.4, 1, end + 1.4, CanopyZ - 0.8, CanopyTop + 0.8);                        // the end edge
            for (double u = -hw + 24; u < hw - 12; u += 24) s.Box(steel, u - 0.4, u + 0.4, 1, end, CanopyTop, CanopyTop + 0.5);      // the seams
            for (double u = -hw + 36; u < hw - 12; u += 48) s.Sphere(RMat.Lamp(night ? Pal.WarmLight : 0xF4EEDC), u, end - 5, CanopyZ - 0.4, 1.5);
            string name = Loc.T("AIRPORT");
            int w = PixelFont.Width(name) * 3;
            double bw = w / 2.0 + 7;
            s.Box(board, -bw, bw, end - 3, end - 1, CanopyTop, CanopyTop + 17);
            s.Box(edge, -bw, bw, end - 3, end - 1, CanopyTop + 17, CanopyTop + 18.4);
            Sprite sp = s.Render(true);
            BigFaceText(sp, name, -w / 2.0, end - 0.8, CanopyTop + 14, night ? Pal.NeonWhite : Pal.Shift(0xF6F4EE), 3, 2);
            return sp;
        }

        /// <summary>Large letters on a face that looks towards +j: every pixel of the small letters is xs wide and ys high, the line slants with the face.</summary>
        static void BigFaceText(Sprite sp, string text, double i, double j, double z, int rgb, int xs, int ys)
        {
            int x0 = sp.Ax + (int)Math.Round(i - j), y0 = sp.Ay + (int)Math.Round((i + j) * 0.5 - z);
            using (Graphics gr = Graphics.FromImage(sp.Bmp))
            using (Px p = new Px(gr))
                PixelFont.Each(text, delegate(int tx, int ty)
                {
                    for (int k = 0; k < xs; k++)
                    {
                        int c = tx * xs + k;
                        p.R(x0 + c, y0 + ty * ys + c / 2, 1, ys, rgb);
                    }
                });
        }

        /// <summary>One of the iron columns that carry the canopy: a base plate, the round post and its head. Its origin is the foot of the column.</summary>
        static Sprite MakeLobbyColumn()
        {
            RayScene s = new RayScene();
            RMat iron = RMat.Of(Ramp.Dark, 1), plate = RMat.Of(Ramp.Steel, -1);
            s.Shadow(0, 0, 4, 3.5);
            s.Box(plate, -3, 3, -3, 3, 0, 1.6);
            s.Frustum(iron, 'z', 0, 0, 1.6, CanopyZ - 3.6, 1.9, 1.9, 8);
            s.Frustum(plate, 'z', 0, 0, 5, 1.4, 2.5, 2.5, 8);
            s.Box(plate, -3.2, 3.2, -3.2, 3.2, CanopyZ - 2.2, CanopyZ - 0.8);
            return s.Render(true);
        }

        /// <summary>The columns of the canopy stand at these places along i (tiles).</summary>
        static IEnumerable<double> LobbyColumns(CityBuilding b)
        {
            for (double i = b.I0 + 0.8; i < b.I0 + b.W; i += (b.W - 1.6) / 6.0) yield return i;
        }

        /// <summary>The canopy and its columns, things of their own beside the lobby: the canopy lies above the people, the columns stand among them.</summary>
        static void AddLobbyCanopy(List<Item> items, Iso g, CityBuilding b)
        {
            double ci = b.I0 + b.W / 2, face = b.J0 + b.D, t = Iso.HW, half = b.W * t / 2 - 8;
            int ox = g.X(ci, face), oy = g.Y(ci, face, 0);
            if (!OnScreen(ox - (int)half - 60, oy - 200, (int)half * 2 + 120, 400)) return;
            Sprite canopy = GetSprite("lobbycanopy" + b.W.ToString("0.#"), delegate { return MakeLobbyCanopy(half); }), column = GetSprite("lobbycolumn", MakeLobbyColumn);
            if (canopy != null)
            {
                int x = ox - canopy.Ax, y = oy - canopy.Ay;
                items.Add(Mk(ItemKind.Prop, new Box3(ci - (half + 1.5) / t, ci + (half + 1.5) / t, face + 0.03, face + (CanopyDepth + 1.4) / t, CanopyZ - 0.8, CanopyTop + 19),
                    x, y, x + canopy.Bmp.Width, y + canopy.Bmp.Height, delegate(Px p) { p.G.DrawImageUnscaled(canopy.Bmp, x, y); }));
            }
            if (column != null)
                foreach (double i in LobbyColumns(b))
                {
                    double j = face + (CanopyDepth - 3) / t;
                    int x = g.X(i, j) - column.Ax, y = g.Y(i, j, 0) - column.Ay;
                    items.Add(Mk(ItemKind.Prop, Box3.Around(i, j, 0.12, 0.12, 0, CanopyZ - 0.9), x, y, x + column.Bmp.Width, y + column.Bmp.Height, delegate(Px p) { p.G.DrawImageUnscaled(column.Bmp, x, y); }));
                }
        }

        // ---------- the marks on the roads of the forecourt ----------

        /// <summary>The painted marks of the forecourt's roads: arrows and a zebra on the drop-off lane, a middle line and a stop line before the barrier on the hangar roads.</summary>
        static void ForecourtMarks(Iso g, int i, int j)
        {
            int white = C(Ramp.White, 3), yellow = C(Ramp.Yellow, 2);
            if (j == Forecourt.J1 - 1 && (i == (int)Forecourt.DropInI || i == (int)Forecourt.DropOutI))                  // the people of the pavement cross the ways in and out
                for (int k = 0; k < 4; k++) { double o = j + 0.14 + k * 0.24; g.Line(g.X(i, o), g.Y(i, o, 0), g.X(i + 1, o), g.Y(i + 1, o, 0), white, 1); }
            foreach (int r in Forecourt.HangarRoadI)
            {
                if (i != r - 1 && i != r) continue;
                if (j >= Airport.LandJ0 && j < Forecourt.J1)
                {
                    if (i == r) g.Line(g.X(r, j + 0.1), g.Y(r, j + 0.1, 0), g.X(r, j + 0.6), g.Y(r, j + 0.6, 0), yellow, 1);
                    if (j == (int)Math.Floor(Forecourt.BarrierJ + 1.0)) for (int k = 0; k < 2; k++) g.Line(g.X(i, j + 0.15 + k * 0.12), g.Y(i, j + 0.15 + k * 0.12, 0), g.X(i + 1, j + 0.15 + k * 0.12), g.Y(i + 1, j + 0.15 + k * 0.12, 0), white, 1);
                }
            }
            if (j == -25 && i >= (int)Forecourt.DropOutI && i <= (int)Forecourt.DropInI)
            {
                g.Line(g.X(i, j + 0.08), g.Y(i, j + 0.08, 0), g.X(i + 1, j + 0.08), g.Y(i + 1, j + 0.08, 0), yellow, 2);          // the kerb: no parking
                if (i == (int)Forecourt.BusWalkI - 1 || i == (int)Forecourt.BusWalkI)
                    for (int k = 0; k < 3; k++) { double o = i + 0.15 + k * 0.33; g.Line(g.X(o, j + 0.2), g.Y(o, j + 0.2, 0), g.X(o, j + 0.95), g.Y(o, j + 0.95, 0), white, 2); }
                if (i == 18 || i == 26)                                                                                            // an arrow: the lane runs towards the west
                {
                    g.Line(g.X(i + 0.1, j + 0.55), g.Y(i + 0.1, j + 0.55, 0), g.X(i + 0.9, j + 0.55), g.Y(i + 0.9, j + 0.55, 0), white, 1);
                    g.Line(g.X(i + 0.1, j + 0.55), g.Y(i + 0.1, j + 0.55, 0), g.X(i + 0.4, j + 0.35), g.Y(i + 0.4, j + 0.35, 0), white, 1);
                    g.Line(g.X(i + 0.1, j + 0.55), g.Y(i + 0.1, j + 0.55, 0), g.X(i + 0.4, j + 0.75), g.Y(i + 0.4, j + 0.75, 0), white, 1);
                }
            }
        }
    }
}
