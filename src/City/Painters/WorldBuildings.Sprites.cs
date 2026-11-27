// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ClaudeTogether
{
    // Buildings: the sprites of the kinds of building.
    static partial class WorldArt
    {
        // ---------- the sprites ----------

        static Sprite MakeBuilding(CityBuilding b)
        {
            double H = b.Floors * b.FloorH;
            int extra = b.Kind == 6 ? 140 : (b.Kind == 4 ? 80 : (b.Kind == 5 ? 70 : (b.Kind == 0 ? 54 : (b.Kind == 11 ? 90 : (b.Kind == 13 ? 16 : (b.Kind == 14 ? 30 : (b.Kind == 15 ? 50 : (b.Kind == 25 || b.Kind == 20 ? 70 : (b.Kind == 23 ? 56 : (b.Kind == 29 ? 72 : 58))))))))));
            int left = -(int)(b.D * Iso.HW) - 14, right = (int)(b.W * Iso.HW) + 14, top = -(int)(H + extra), bottom = (int)((b.W + b.D) * Iso.HH) + 10;
            if (b.Kind == 6) return MakeMosque(b);
            if (b.Kind == 5) return MakeBank(b);
            Iso g; Graphics gr; Px p;
            Sprite s = NewSprite(left, top, right, bottom, out g, out gr, out p);
            g.Ox = s.Ax - (int)Math.Round((b.I0 - b.J0) * Iso.HW);
            g.Oy = s.Ay - (int)Math.Round((b.I0 + b.J0) * Iso.HH);
            switch (b.Kind)
            {
                case 0: House(g, b, H); break;
                case 1: Flats(g, b, H); break;
                case 2: OfficeBlock(g, b, H); break;
                case 3: ShopRow(g, b, H); break;
                case 7: Police(g, b, H); break;
                case 8: Doner(g, b, H); break;
                case 9: CoffeeHouse(g, b, H); break;
                case 10: Wing(g, b, H); break;
                case 11: Tower(g, b, H); break;
                case 12: Pavilion(g, b, H); break;
                case 13: SkyBridge(g, b); break;
                case 14: FrameTower(g, b, H); break;
                case 15: Mall(g, b, H); break;
                case 16: Garage(g, b, H); break;
                case 18: Library(g, b, H); break;
                case 20: School(g, b, H); break;
                case 21: Gym(g, b, H); break;
                case 22: FireStation(g, b, H); break;
                case 23: Hospital(g, b, H); break;
                case 24: PostOffice(g, b, H); break;
                case 25: TrainStation(g, b, H); break;
                case 26: AirportTerminal(g, b, H); break;
                case 27: AirportTower(g, b, H); break;
                case 28: AirportHangar(g, b, H); break;
                case 29: AirportLobby(g, b, H); break;
                case 30: AirportLink(g, b, H); break;
                case 31: Cafeteria(g, b, H); break;
                default: Ours(g, b, H); break;
            }
            FinishSprite(s, gr, p);
            return s;
        }

        /// <summary>A wall box with its texture, a dark foot where it meets the ground and floor lines.</summary>
        static void Walls(Iso g, CityBuilding b, double H, Ramp r, Func<Ramp, int, Func<int, int, int>> tex) { Walls(g, b, H, r, tex, 0, 0); }

        static void Walls(Iso g, CityBuilding b, double H, Ramp r, Func<Ramp, int, Func<int, int, int>> tex, int ribsL, int ribsR)
        {
            int hl = (int)H;
            g.FaceL(b.I0, b.J0 + b.D, 0, b.W, hl, C(r, 2), tex(r, 2));
            g.FaceR(b.I0 + b.W, b.J0 + b.D, 0, b.D, hl, C(r, 1), tex(r, 1));
            g.Top(b.I0, b.J0, H, b.W, b.D, C(r, 3));
            // a dark foot
            int xW = g.X(b.I0, b.J0 + b.D), yW = g.Y(b.I0, b.J0 + b.D, 0), colsL = (int)Math.Round(b.W * Iso.HW);
            for (int c = 0; c < colsL; c++) g.P.RA(xW + c, yW + c / 2 - 3, 1, 3, 0x000000, 50);
            int xS = g.X(b.I0 + b.W, b.J0 + b.D), yS = g.Y(b.I0 + b.W, b.J0 + b.D, 0), colsR = (int)Math.Round(b.D * Iso.HW);
            for (int c = 0; c < colsR; c++) g.P.RA(xS + c, yS - c / 2 - 3, 1, 3, 0x000000, 60);
            WallRelief(g, b, H, r, ribsL, ribsR, b.Kind != 0);
            // the line between floors
            for (int f = 1; f < b.Floors; f++)
            {
                int z = (int)(f * b.FloorH);
                for (int c = 0; c < colsL; c++) { g.P.P(xW + c, yW + c / 2 - z, C(r, 1)); g.P.P(xW + c, yW + c / 2 - z + 1, C(r, 3)); }
                for (int c = 0; c < colsR; c++) { g.P.P(xS + c, yS - c / 2 - z, C(r, 0)); g.P.P(xS + c, yS - c / 2 - z + 1, C(r, 2)); }
            }
        }

        static Ramp WallRamp(int rgb)
        {
            // the nearest ramp to a colour of the lot table
            Ramp[] ramps = { Ramp.Brick, Ramp.Cream, Ramp.Stone, Ramp.Yellow, Ramp.Terra, Ramp.Wood, Ramp.Blue, Ramp.Green, Ramp.White };
            Ramp best = Ramp.Cream; double bestD = 1e18;
            foreach (Ramp r in ramps)
            {
                int c = Pal.Raw(r, 2);
                double d = Math.Pow(((c >> 16) & 255) - ((rgb >> 16) & 255), 2) + Math.Pow(((c >> 8) & 255) - ((rgb >> 8) & 255), 2) + Math.Pow((c & 255) - (rgb & 255), 2);
                if (d < bestD) { bestD = d; best = r; }
            }
            return best;
        }

        static Func<Ramp, int, Func<int, int, int>> TexFor(Ramp r)
        {
            if (r == Ramp.Brick || r == Ramp.Terra) return delegate(Ramp rr, int tone) { return Bricks(C(rr, tone - 1), C(rr, Math.Min(3, tone + 1))); };
            if (r == Ramp.Stone) return delegate(Ramp rr, int tone) { return Blocks(C(rr, tone - 1), C(rr, Math.Min(3, tone + 1))); };
            if (r == Ramp.Cream || r == Ramp.Yellow || r == Ramp.Wood || r == Ramp.Green || r == Ramp.Blue) return delegate(Ramp rr, int tone) { return Siding(C(rr, tone - 1), C(rr, Math.Min(3, tone + 1))); };
            return delegate(Ramp rr, int tone) { return Stucco(C(rr, tone - 1), C(rr, Math.Min(3, tone + 1))); };
        }

        static void House(Iso g, CityBuilding b, double H)
        {
            Ramp wall = WallRamp(b.Wall);
            Walls(g, b, H, wall, TexFor(wall));
            Ramp roof = b.Roof == 0x4A4658 || b.Roof == 0x56506A ? Ramp.Slate : (b.Roof == 0x3F6B6B ? Ramp.Green : (b.Roof == 0x6B4A3A ? Ramp.Wood : Ramp.Terra));
            bool shutters = b.Seed % 3 == 0;
            for (int f = 0; f < b.Floors; f++)
            {
                for (int k = 0; k < 3; k++)
                {
                    if (f == 0 && k == 1) continue;
                    int c0 = (int)Math.Round(b.W * Iso.HW * (k * 2 + 1) / 6.0) - 5;
                    Window(g, b, true, c0, 10, (int)(f * b.FloorH + 8), 12, b.Seed + k + f * 3, shutters, false);
                }
                for (int k = 0; k < 2; k++) Window(g, b, false, (int)Math.Round(b.D * Iso.HW * (k * 2 + 1) / 4.0) - 5, 10, (int)(f * b.FloorH + 8), 12, b.Seed + 20 + k + f * 3, shutters, false);
            }
            DoorOnL(g, b, 11, 18, b.Seed % 2 == 0 ? Ramp.Wood : Ramp.Red, false);
            // a lamp by the door, flower boxes under the upper windows
            int fx = g.X(b.I0 + 0.15, b.J0 + b.D), fy = g.Y(b.I0 + 0.15, b.J0 + b.D, 0);
            for (int k = 0; k < 8; k++) g.P.R(fx - 1 + k, fy + k / 2 - (int)b.FloorH - 3, 1, 3, C(Ramp.Wood, 2));
            for (int k = 0; k < 7; k++) g.P.P(fx + k, fy + k / 2 - (int)b.FloorH - 4, k % 2 == 0 ? C(Ramp.Red, 3) : C(Ramp.Yellow, 3));
            GableRoof(g, b, H, roof, (int)(b.D * 9) + 2, b.RidgeAlongI);
        }

        static void Flats(Iso g, CityBuilding b, double H)
        {
            Ramp wall = WallRamp(b.Wall);
            Walls(g, b, H, wall, TexFor(wall), 4, 4);
            for (int f = 0; f < b.Floors; f++)
            {
                WindowsRow(g, b, true, f, 4, 10, 11, 6, false);
                WindowsRow(g, b, false, f, 4, 10, 11, 6, false);
                if (f > 0 && f % 2 == 1)                                                      // balconies under some windows
                {
                    int xW = g.X(b.I0, b.J0 + b.D), yW = g.Y(b.I0, b.J0 + b.D, 0);
                    for (int k = 0; k < 4; k++)
                    {
                        int c0 = (int)Math.Round(b.W * Iso.HW * (k + 0.5) / 4) - 8;
                        for (int c = 0; c < 16; c++) { g.P.R(xW + c0 + c, yW + (c0 + c) / 2 - (int)(f * b.FloorH + 4), 1, 2, C(Ramp.Concrete, 3)); g.P.R(xW + c0 + c, yW + (c0 + c) / 2 - (int)(f * b.FloorH + 3) + 2, 1, 1, C(Ramp.Steel, 1)); }
                    }
                }
            }
            DoorOnL(g, b, 14, 18, Ramp.Steel, true);
            Awning(g, b, (int)Math.Round((b.DoorI - b.I0) * Iso.HW) - 11, 22, 21, 4, Ramp.Blue, Ramp.White);
            FlatRoof(g, b, H, wall, true);
            Antenna(g, b.I0 + 0.5, b.J0 + 2.2, H, 26);
        }

        static void OfficeBlock(Iso g, CityBuilding b, double H)
        {
            Ramp wall = b.Wall == 0xC9C2B0 ? Ramp.Cream : (b.Wall == 0xA9B4A0 ? Ramp.Green : Ramp.Stone);
            Walls(g, b, H, wall, delegate(Ramp r, int tone) { return Stucco(C(r, tone - 1), C(r, Math.Min(3, tone + 1))); });
            for (int f = 0; f < b.Floors; f++)
            {
                int colsL = (int)Math.Round(b.W * Iso.HW), colsR = (int)Math.Round(b.D * Iso.HW);
                for (int c = 5; c < colsL - 9; c += 16) Window(g, b, true, c, 13, (int)(f * b.FloorH + 5), 11, b.Seed + c + f * 9, false, false);
                for (int c = 5; c < colsR - 9; c += 16) Window(g, b, false, c, 13, (int)(f * b.FloorH + 5), 11, b.Seed + c + f * 9 + 60, false, false);
            }
            DoorOnL(g, b, 16, 17, Ramp.Steel, true);
            Awning(g, b, (int)Math.Round((b.DoorI - b.I0) * Iso.HW) - 13, 26, 20, 3, Ramp.Steel, Ramp.White);
            FlatRoof(g, b, H, wall, false);
            Antenna(g, b.I0 + b.W - 0.6, b.J0 + 1.4, H, 30);
        }

        static void ShopRow(Iso g, CityBuilding b, double H)
        {
            Ramp wall = WallRamp(b.Wall);
            Walls(g, b, H, wall, TexFor(wall));
            Window(g, b, true, 6, 38, 4, 15, b.Seed + 1, false, false);
            Window(g, b, true, 54, 16, 4, 15, b.Seed + 2, false, false);
            Awning(g, b, 3, 46, 22, 5, Ramp.Green, Ramp.White);
            DoorOnL(g, b, 13, 17, Ramp.Steel, true);
            for (int f = 1; f < b.Floors; f++) WindowsRow(g, b, true, f, 4, 10, 11, 7, false);
            WindowsRow(g, b, false, 0, 2, 10, 11, 8, false);
            SignBoard(g, b, Loc.T("MARKET"), 10, 42, (int)b.FloorH * b.Floors - 12, 9, Ramp.Dark, Pal.NeonGreen, true);
            FlatRoof(g, b, H, wall, false);
        }

        static void Ours(Iso g, CityBuilding b, double H)
        {
            Walls(g, b, H, Ramp.Cream, delegate(Ramp r, int tone) { return Siding(C(r, tone - 1), C(r, Math.Min(3, tone + 1))); });
            g.FaceL(b.I0 - 0.05, b.J0 + b.D + 0.05, 0, b.W + 0.1, 4, C(Ramp.Stone, 2));                       // the plinth (its walls only: its top would cover the wall)
            g.FaceR(b.I0 + b.W + 0.05, b.J0 + b.D + 0.05, 0, b.D + 0.1, 4, C(Ramp.Stone, 1));
            for (int f = 0; f < b.Floors; f++)
                for (int k = 0; k < 5; k++)
                {
                    if (f == 0 && (k == 1 || k == 2)) continue;                                           // the door
                    int c0 = (int)Math.Round(b.W * Iso.HW * (k + 0.5) / 5) - 7;
                    Window(g, b, true, c0, 14, (int)(f * b.FloorH + 9), 14, b.Seed + k + f * 5, false, false);
                    // a window box under each window of the ground floor
                    if (f == 0) { int xW = g.X(b.I0, b.J0 + b.D), yW = g.Y(b.I0, b.J0 + b.D, 0); for (int c = 0; c < 14; c++) { g.P.R(xW + c0 + c, yW + (c0 + c) / 2 - 7, 1, 3, C(Ramp.Wood, 2)); if (c % 2 == 0) g.P.P(xW + c0 + c, yW + (c0 + c) / 2 - 8, C(Ramp.Red, 3)); else g.P.P(xW + c0 + c, yW + (c0 + c) / 2 - 8, C(Ramp.Leaf, 3)); } }
                }
            for (int f = 0; f < b.Floors; f++)
                for (int k = 0; k < 3; k++) Window(g, b, false, (int)Math.Round(b.D * Iso.HW * (k + 0.5) / 3) - 6, 12, (int)(f * b.FloorH + 9), 14, b.Seed + 30 + k + f * 5, false, false);
            DoorOnL(g, b, 20, 20, Ramp.Steel, true);
            Awning(g, b, (int)Math.Round((b.DoorI - b.I0) * Iso.HW) - 16, 32, 25, 5, Ramp.Red, Ramp.White);
            // a brass plaque beside the door
            {
                int px = g.X(b.DoorI + 0.7, b.J0 + b.D), py = g.Y(b.DoorI + 0.7, b.J0 + b.D, 0);
                g.P.R(px, py - 17, 5, 4, C(Ramp.Yellow, 2)); g.P.R(px, py - 17, 5, 1, C(Ramp.Yellow, 3));
            }
            // the roof: a parapet round a flat roof with a sign board standing on its front edge, a tank, a dish and an aerial
            FlatRoof(g, b, H, Ramp.Brick, true);
            {
                double si = b.I0 + 0.3, sj = b.J0 + b.D - 0.18, sw = b.W - 0.6;
                g.Box(si, sj, H + 3, sw, 0.1, 26, Ramp.Blue);
                g.Box(si - 0.05, sj, H + 3, 0.05, 0.1, 26, Ramp.Steel);
                g.Box(si + sw, sj, H + 3, 0.05, 0.1, 26, Ramp.Steel);
                int cols = (int)Math.Round(sw * Iso.HW);
                int tx = g.X(si, sj + 0.1), ty = g.Y(si, sj + 0.1, H + 3 + 26);
                // three lines, the letters lying in the face of the sign
                string[] lines = { "MY LITTLE", "AGENT", "UNIVERSE" };
                for (int k = 0; k < 3; k++)
                {
                    int tw = PixelFont.Width(lines[k]) * 2;
                    g.WallText(lines[k], tx, ty + 3 + k * 7, (cols - tw) / 2, Pal.NeonYellow, 2, false);
                }
                if (curGlows != null) curGlows.Add(new[] { tx, ty, cols, 28, Pal.NeonYellow });
            }
            int dx = g.X(b.I0 + 1.6, b.J0 + 0.8), dy = g.Y(b.I0 + 1.6, b.J0 + 0.8, H);
            g.P.E(dx - 8, dy - 18, 17, 14, C(Ramp.Steel, 3)); g.P.E(dx - 6, dy - 17, 13, 10, C(Ramp.White, 3)); g.P.R(dx, dy - 5, 2, 5, C(Ramp.Steel, 1));
            Antenna(g, b.I0 + 3.2, b.J0 + 0.8, H, 34);
        }

        /// <summary>A tall window with a frame and a rounded or pointed head, standing proud of a wall that faces +j (front) or +i, at the distance wf from the corner.</summary>
        static void ArchWin(RayScene s, bool front, double wf, double at, double z0, double w, double h, RMat frame, RMat glass, bool round)
        {
            for (int layer = 0; layer < 2; layer++)
            {
                double ww = layer == 0 ? w / 2 + 1.0 : w / 2, hh = layer == 0 ? h + 1.0 : h, z00 = layer == 0 ? z0 - 1.0 : z0;
                double d0 = layer == 0 ? 0.0 : 0.15, d1 = layer == 0 ? 0.9 : 1.1;
                List<double> f = new List<double>();
                for (int sd = 0; sd < 2; sd++)
                {
                    double d = wf + (sd == 0 ? d0 : d1);
                    List<double[]> pts = new List<double[]>();
                    pts.Add(new[] { at - ww, z00 }); pts.Add(new[] { at + ww, z00 }); pts.Add(new[] { at - ww, z0 + hh }); pts.Add(new[] { at + ww, z0 + hh });
                    if (round) for (int k = 1; k < 6; k++) { double an = Math.PI * k / 6.0; pts.Add(new[] { at + ww * Math.Cos(an), z0 + hh + ww * Math.Sin(an) }); }
                    else pts.Add(new[] { at, z0 + hh + ww * 0.9 });
                    foreach (double[] q in pts)
                    {
                        if (front) { f.Add(q[0]); f.Add(d); } else { f.Add(d); f.Add(q[0]); }
                        f.Add(q[1]);
                    }
                }
                s.Hull(layer == 0 ? frame : glass, f.ToArray());
            }
        }

        /// <summary>
        /// The bank: a stone building on a stepped podium. Two wings with tall arched windows between pilasters and a cornice; between them the grand
        /// entrance, a porch of six columns carrying an entablature with the name of the bank and a pediment with a coin; behind the columns, where
        /// the door is, the wall has no windows. A parapet and a skylight on the roof. Its walls are 38 high, the door 17, the columns 30.
        /// </summary>
        static Sprite MakeBank(CityBuilding b)
        {
            RayScene s = new RayScene();
            RMat stone = RMat.Of(Ramp.Concrete, 1), light = RMat.Of(Ramp.Cream), dark = RMat.Of(Ramp.Stone, 1), glass = RMat.Glassy(0), frame = RMat.Of(Ramp.White);
            RMat gold = RMat.Of(Ramp.Yellow), door = RMat.Of(Ramp.Wood), roof = RMat.Of(Ramp.Asphalt, 1);
            double wi0 = 6, wi1 = 99, wj0 = 4, wj1 = 50, zb = 3, zt = 38;
            s.Shadow(52, 38, 62, 44);
            // the podium and the steps in front of the porch
            s.Box(RMat.Of(Ramp.Concrete), 2, 103, 2, 72, 0, zb);
            for (int k = 0; k < 3; k++) s.Box(RMat.Of(Ramp.Concrete, k == 1 ? 0 : 1), 29 - k, 77 + k, 66, 66 + (3 - k) * 2.2, k, k + 1);
            // the body with its plinth, a band of stone under the windows and the cornice
            s.Box(stone, wi0, wi1, wj0, wj1, zb, zt);
            s.Box(dark, wi0 - 1, wi1 + 1, wj0 - 1, wj1 + 1, zb, zb + 3.5);
            s.Box(light, wi0 - 0.6, wi1 + 0.6, wj0 - 0.6, wj1 + 0.6, zb + 3.5, zb + 4.6);
            s.Box(light, wi0 - 0.8, wi1 + 0.8, wj0 - 0.8, wj1 + 0.8, 31.5, 33.0);
            s.Box(light, wi0 - 2.0, wi1 + 2.0, wj0 - 2.0, wj1 + 2.0, 35.2, 38.2);
            s.Box(light, wi0 - 3.2, wi1 + 3.2, wj0 - 3.2, wj1 + 3.2, 38.2, 40.0);
            // the roof inside the parapet and a skylight
            s.Box(roof, wi0 + 1, wi1 - 1, wj0 + 1, wj1 - 1, 38.2, 38.8);
            s.Box(light, wi0 - 2.0, wi1 + 2.0, wj1 - 0.5, wj1 + 2.0, 40.0, 43.0);
            s.Box(light, wi0 - 2.0, wi1 + 2.0, wj0 - 2.0, wj0, 40.0, 43.0);
            s.Box(light, wi0 - 2.0, wi0, wj0 - 2.0, wj1 + 2.0, 40.0, 43.0);
            s.Box(light, wi1, wi1 + 2.0, wj0 - 2.0, wj1 + 2.0, 40.0, 43.0);
            s.Hull(glass, 40, 14, 38.8, 66, 14, 38.8, 40, 34, 38.8, 66, 34, 38.8, 44, 18, 45, 62, 18, 45, 44, 30, 45, 62, 30, 45);
            s.Box(RMat.Of(Ramp.Steel), 14, 26, 36, 44, 38.8, 44);
            // pilasters and tall arched windows on the two wings (the front wall, j = 50) and on the right side (i = 99)
            foreach (double u in new[] { 8.5, 20.0, 32.0, 73.0, 85.0, 96.5 }) s.Box(light, u - 1.8, u + 1.8, wj1, wj1 + 1.5, zb + 4.6, 35.2);
            foreach (double u in new[] { 14.0, 26.0, 79.0, 91.0 }) ArchWin(s, true, wj1, u, 11, 8, 17, frame, glass, true);
            foreach (double u in new[] { 6.5, 21.0, 35.5, 49.0 }) s.Box(light, wi1, wi1 + 1.5, u - 1.8, u + 1.8, zb + 4.6, 35.2);
            foreach (double u in new[] { 13.5, 28.0, 42.5 }) ArchWin(s, false, wi1, u, 11, 8, 17, frame, glass, true);
            // the entrance: no windows behind the columns, a deep door with a stone frame and a lamp each side
            s.Box(dark, 44, 62, wj1, wj1 + 1.2, zb + 4.6, 24);
            s.Box(door, 46.5, 59.5, wj1 + 1.2, wj1 + 2.0, zb + 4.6, 21);
            s.Box(RMat.Of(Ramp.Wood, -1), 52.5, 53.5, wj1 + 2.0, wj1 + 2.4, zb + 4.6, 21);
            s.Box(gold, 51.0, 51.6, wj1 + 2.2, wj1 + 2.8, 12, 14); s.Box(gold, 54.4, 55.0, wj1 + 2.2, wj1 + 2.8, 12, 14);
            s.Box(light, 44, 62, wj1 + 1.2, wj1 + 2.4, 21, 23.5);
            foreach (double u in new[] { 42.5, 63.5 }) { s.Frustum(RMat.Of(Ramp.Steel), 'z', u, wj1 + 1.5, 12, 4, 0.5, 0.5, 5); s.Sphere(RMat.Lamp(Pal.Night ? Pal.WarmLight : 0xF4EEDC), u, wj1 + 1.5, 17.0, 1.5); }
            // the porch: six columns on bases, an entablature and a pediment
            double pj0 = 50, pj1 = 67, pi0 = 29, pi1 = 78;
            s.Box(RMat.Of(Ramp.Concrete), pi0 - 1, pi1 + 1, pj0, pj1 + 1.5, zb, zb + 1.0);
            for (int k = 0; k < 6; k++)
            {
                double cu = 33.5 + k * 8.4;
                s.Box(light, cu - 3.0, cu + 3.0, pj1 - 5.0, pj1 + 1.0, zb + 1.0, zb + 3.6);
                s.Frustum(light, 'z', cu, pj1 - 2.0, zb + 3.6, 28, 2.5, 2.1, 10);
                s.Box(light, cu - 3.0, cu + 3.0, pj1 - 5.0, pj1 + 1.0, zb + 31.6, zb + 33.6);
            }
            s.Box(light, pi0 - 1.5, pi1 + 1.5, pj0 - 0.5, pj1 + 1.8, 36.6, 41.4);
            s.Box(light, pi0 - 3.0, pi1 + 3.0, pj0 - 1.0, pj1 + 3.4, 41.4, 43.4);
            s.Hull(light, pi0 - 3.0, pj0 - 1.0, 43.4, pi1 + 3.0, pj0 - 1.0, 43.4, pi0 - 3.0, pj1 + 3.4, 43.4, pi1 + 3.0, pj1 + 3.4, 43.4,
                          (pi0 + pi1) / 2, pj0 - 1.0, 55.0, (pi0 + pi1) / 2, pj1 + 3.4, 55.0);
            s.Hull(RMat.Of(Ramp.Cream, 1), pi0 + 3.0, pj1 + 3.4, 43.9, pi1 - 3.0, pj1 + 3.4, 43.9, (pi0 + pi1) / 2, pj1 + 3.4, 52.6,
                                           pi0 + 3.0, pj1 + 3.0, 43.9, pi1 - 3.0, pj1 + 3.0, 43.9, (pi0 + pi1) / 2, pj1 + 3.0, 52.6);
            s.Frustum(gold, 'v', (pi0 + pi1) / 2, 47.6, pj1 + 3.4, 0.6, 3.6, 3.6, 12);
            s.Frustum(RMat.Of(Ramp.Yellow, 1), 'v', (pi0 + pi1) / 2, 47.6, pj1 + 3.4, 0.9, 2.4, 2.4, 12);
            s.Box(gold, pi0 - 1.0, pi0 + 1.5, pj1 + 1.0, pj1 + 3.0, 43.4, 46.5); s.Box(gold, pi1 - 1.5, pi1 + 1.0, pj1 + 1.0, pj1 + 3.0, 43.4, 46.5);
            Sprite sp = s.Render(true);
            string name = Loc.T("BANK");
            int tw = PixelFont.Width(name) * 2;
            FaceText(sp, name, (pi0 + pi1) / 2.0 - tw / 2.0, pj1 + 1.9, 40.2, Pal.Shift(0xF2C838), 2, false);
            return sp;
        }

        /// <summary>
        /// The mosque as one solid piece of architecture: a square prayer hall with pointed windows, an octagonal drum carrying the big dome, a small
        /// dome on each corner, a porch with columns and three little domes in front of the door, and a slender minaret with a balcony and a pointed
        /// cap. The scale is a person's height (14 pixels): the door is 12 high, the hall 26, the minaret 86.
        /// </summary>
        static Sprite MakeMosque(CityBuilding b)
        {
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.Cream), trim = RMat.Of(Ramp.Stone, 1), dome = RMat.Of(Ramp.Green), gold = RMat.Of(Ramp.Yellow), glass = RMat.Glassy(0);
            RMat frame = RMat.Of(Ramp.Stone, 0), dark = RMat.Of(Ramp.Dark, 1);
            double hi0 = 10, hi1 = 70, hj0 = 4, hj1 = 58, hz = 26, cx = 40, cy = 31;
            s.Shadow(48, 38, 66, 46);
            // the courtyard step and the hall
            s.Box(RMat.Of(Ramp.Concrete), 4, 92, 0, 76, 0, 1.4);
            s.Box(wall, hi0, hi1, hj0, hj1, 1.4, hz);
            s.Box(trim, hi0 - 1, hi1 + 1, hj0 - 1, hj1 + 1, hz, hz + 1.4);
            // the flat roof: a lead floor with standing seams, a parapet with raised blocks all round, a few vents
            RMat lead = RMat.Of(Ramp.Slate, 1), seamM = RMat.Of(Ramp.Slate, 3); seamM.NoOutline = true;
            s.Box(lead, hi0 + 0.6, hi1 - 0.6, hj0 + 0.6, hj1 - 0.6, hz + 1.4, hz + 2.0);
            for (double u = hi0 + 3.0; u < hi1 - 2; u += 4.0) s.Box(seamM, u, u + 0.8, hj0 + 1.0, hj1 - 1.0, hz + 2.0, hz + 2.7);
            s.Box(trim, hi0 - 1, hi1 + 1, hj1 - 0.6, hj1 + 1, hz + 1.4, hz + 3.6);
            s.Box(trim, hi0 - 1, hi1 + 1, hj0 - 1, hj0 + 0.6, hz + 1.4, hz + 3.6);
            s.Box(trim, hi0 - 1, hi0 + 0.6, hj0 - 1, hj1 + 1, hz + 1.4, hz + 3.6);
            s.Box(trim, hi1 - 0.6, hi1 + 1, hj0 - 1, hj1 + 1, hz + 1.4, hz + 3.6);
            for (double u = hi0 - 0.5; u < hi1 - 1; u += 6.4) { s.Box(wall, u, u + 3.2, hj1 - 0.6, hj1 + 1, hz + 3.6, hz + 5.4); s.Box(wall, u, u + 3.2, hj0 - 1, hj0 + 0.6, hz + 3.6, hz + 5.4); }
            for (double u = hj0 - 0.5; u < hj1 - 1; u += 6.4) { s.Box(wall, hi1 - 0.6, hi1 + 1, u, u + 3.2, hz + 3.6, hz + 5.4); s.Box(wall, hi0 - 1, hi0 + 0.6, u, u + 3.2, hz + 3.6, hz + 5.4); }
            s.Box(RMat.Of(Ramp.Steel), 56, 64, 8, 14, hz + 2.0, hz + 6.5);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', 22, 50, hz + 2.0, 4.5, 1.8, 1.8, 6);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', 60, 48, hz + 2.0, 4.5, 1.8, 1.8, 6);
            s.Box(trim, hi0 - 0.6, hi1 + 0.6, hj0 - 0.6, hj1 + 0.6, 1.4, 4.0);
            // pointed windows on the two walls one can see
            Action<bool, double, double, double, double> arch = delegate(bool front, double at, double z0, double w, double h)
            {
                double wf = front ? hj1 : hi1;
                double[][] ring = { new[] { w / 2 + 0.9, h + 0.9, 1.0 }, new[] { w / 2, h, 1.8 } };
                for (int layer = 0; layer < 2; layer++)
                {
                    double ww = layer == 0 ? w / 2 + 0.9 : w / 2, hh = layer == 0 ? h + 0.9 : h, d0 = layer == 0 ? 0.0 : 0.15, d1 = layer == 0 ? 0.9 : 1.1;
                    double z00 = layer == 0 ? z0 - 0.9 : z0, apex = z0 + hh + ww * 0.9;
                    RMat m = layer == 0 ? frame : glass;
                    if (front) s.Hull(m, at - ww, wf + d0, z00, at + ww, wf + d0, z00, at - ww, wf + d0, z0 + hh, at + ww, wf + d0, z0 + hh, at, wf + d0, apex,
                                          at - ww, wf + d1, z00, at + ww, wf + d1, z00, at - ww, wf + d1, z0 + hh, at + ww, wf + d1, z0 + hh, at, wf + d1, apex);
                    else s.Hull(m, wf + d0, at - ww, z00, wf + d0, at + ww, z00, wf + d0, at - ww, z0 + hh, wf + d0, at + ww, z0 + hh, wf + d0, at, apex,
                                   wf + d1, at - ww, z00, wf + d1, at + ww, z00, wf + d1, at - ww, z0 + hh, wf + d1, at + ww, z0 + hh, wf + d1, at, apex);
                }
            };
            foreach (double u in new[] { 17.0, 40.0, 63.0 }) arch(true, u, 8.0, 6.0, 7.0);
            foreach (double u in new[] { 18.0, 38.0 }) arch(false, u, 8.0, 6.0, 7.0);
            // the drum and the big dome
            s.Frustum(wall, 'z', cx, cy, hz + 1.4, 9.8, 17.0, 16.0, 8);
            s.Frustum(trim, 'z', cx, cy, hz + 10.6, 1.8, 17.8, 17.8, 8);
            for (int k = 0; k < 8; k++)
            {
                double an = k * Math.PI / 4 + Math.PI / 8;
                if (Math.Cos(an) + Math.Sin(an) < 0.3) continue;
                double px = cx + 16.6 * Math.Cos(an), py = cy + 16.6 * Math.Sin(an), tx = -Math.Sin(an) * 1.9, ty = Math.Cos(an) * 1.9, nx = Math.Cos(an) * 0.6, ny = Math.Sin(an) * 0.6;
                s.Hull(glass, px - tx, py - ty, hz + 4.2, px + tx, py + ty, hz + 4.2, px - tx, py - ty, hz + 8.6, px + tx, py + ty, hz + 8.6,
                              px - tx + nx, py - ty + ny, hz + 4.2, px + tx + nx, py + ty + ny, hz + 4.2, px - tx + nx, py - ty + ny, hz + 8.6, px + tx + nx, py + ty + ny, hz + 8.6);
            }
            double dz = hz + 12.4;
            s.Sphere(dome, cx, cy, dz, 18.0, dz);
            s.Frustum(gold, 'z', cx, cy, dz + 17.0, 7.0, 0.9, 0.5, 5);
            s.Sphere(gold, cx, cy, dz + 17.6, 1.7);
            // the four small domes on the corners of the roof
            foreach (double[] c in new[] { new[] { 15.0, 9.0 }, new[] { 65.0, 9.0 }, new[] { 15.0, 53.0 }, new[] { 65.0, 53.0 } })
            {
                s.Frustum(wall, 'z', c[0], c[1], hz + 1.4, 4.0, 5.6, 5.4, 8);
                s.Sphere(dome, c[0], c[1], hz + 5.4, 6.0, hz + 5.4);
                s.Sphere(gold, c[0], c[1], hz + 11.8, 0.9);
            }
            // the porch in front of the door: a roof on columns with three small domes
            double pj0 = 58, pj1 = 72, pi0 = 21, pi1 = 59, pz = 14;
            s.Box(RMat.Of(Ramp.Concrete), pi0 - 2, pi1 + 2, pj0, pj1 + 3, 1.4, 3.0);
            s.Box(frame, 33, 47, hj1, hj1 + 1.0, 3.0, 17);
            s.Hull(RMat.Of(Ramp.Wood), 35, hj1 + 1.0, 3.0, 45, hj1 + 1.0, 3.0, 35, hj1 + 1.6, 11, 45, hj1 + 1.6, 11, 40, hj1 + 1.0, 15, 40, hj1 + 1.6, 15);
            foreach (double u in new[] { 23.0, 31.5, 40.0, 48.5, 57.0 })
            {
                s.Frustum(RMat.Of(Ramp.White), 'z', u, pj1 - 1.5, 3.0, pz - 3.0, 1.5, 1.3, 8);
                s.Box(trim, u - 2.0, u + 2.0, pj1 - 3.5, pj1 + 0.5, pz - 0.2, pz + 0.3);
            }
            s.Box(trim, pi0, pi1, pj0 - 0.5, pj1 + 1.0, pz, pz + 1.4);
            s.Box(lead, pi0 + 0.6, pi1 - 0.6, pj0 - 0.2, pj1 + 0.4, pz + 1.4, pz + 2.0);
            s.Box(trim, pi0, pi1, pj1 + 0.2, pj1 + 1.0, pz + 1.4, pz + 3.6);
            s.Box(trim, pi0, pi0 + 0.8, pj0 - 0.5, pj1 + 1.0, pz + 1.4, pz + 3.6);
            s.Box(trim, pi1 - 0.8, pi1, pj0 - 0.5, pj1 + 1.0, pz + 1.4, pz + 3.6);
            for (double u = pi0 + 1.0; u < pi1 - 2; u += 5.0) s.Box(wall, u, u + 2.4, pj1 + 0.2, pj1 + 1.0, pz + 3.6, pz + 5.0);
            foreach (double u in new[] { 30.0, 40.0, 50.0 })
            {
                s.Frustum(wall, 'z', u, 64.5, pz + 1.4, 2.6, 4.4, 4.2, 8);
                s.Sphere(dome, u, 64.5, pz + 4.0, 4.6, pz + 4.0);
                s.Sphere(gold, u, 64.5, pz + 8.6, 0.8);
            }
            // the minaret
            double mx = 84, my = 62;
            s.Box(trim, mx - 5, mx + 5, my - 5, my + 5, 0, 6);
            s.Frustum(wall, 'z', mx, my, 6, 44, 4.0, 3.2, 8);
            s.Frustum(trim, 'z', mx, my, 49, 2.2, 6.4, 6.4, 8);
            s.Frustum(wall, 'z', mx, my, 51.2, 2.4, 5.6, 5.6, 8);
            s.Frustum(trim, 'z', mx, my, 53.6, 1.0, 6.0, 6.0, 8);
            s.Frustum(wall, 'z', mx, my, 54.6, 12, 2.8, 2.5, 8);
            s.Frustum(dome, 'z', mx, my, 66.6, 21, 3.6, 0.4, 8);
            s.Frustum(gold, 'z', mx, my, 87.2, 6, 0.6, 0.4, 5);
            s.Sphere(gold, mx, my, 88.0, 1.4);
            foreach (double zz in new[] { 16.0, 28.0, 40.0 }) s.Box(dark, mx - 0.7, mx + 0.7, my + 2.7, my + 3.7, zz, zz + 4.5);
            Sprite sp = s.Render(true);
            Crescent(sp, (int)Math.Round(cx - 0), (int)Math.Round(cy - 0), dz + 17.6 + 3.4);
            Crescent(sp, (int)Math.Round(mx), (int)Math.Round(my), 94.0);
            return sp;
        }

        /// <summary>A small gold crescent on a sprite above the point (i, j) of the building at the height z (pixels).</summary>
        static void Crescent(Sprite sp, int i, int j, double z)
        {
            int x = sp.Ax + (i - j), y = sp.Ay + (int)Math.Round((i + j) * 0.5 - z);
            Color gold = Px.Rgb(Pal.Shift(0xF2C838)), shade = Px.Rgb(Pal.Shift(0xB8901C));
            int[][] pts = { new[] { -2, -1 }, new[] { -2, 0 }, new[] { -1, 1 }, new[] { 0, 1 }, new[] { 1, 1 }, new[] { 2, 0 }, new[] { 2, -1 }, new[] { -1, -2 }, new[] { 1, -2 } };
            foreach (int[] q in pts)
            {
                int px = x + q[0], py = y + q[1] - 1;
                if (px >= 0 && py >= 0 && px < sp.Bmp.Width && py < sp.Bmp.Height) sp.Bmp.SetPixel(px, py, q[1] == 1 || q[0] == 0 ? shade : gold);
            }
        }

        static void Police(Iso g, CityBuilding b, double H)
        {
            Walls(g, b, H, Ramp.White, delegate(Ramp r, int tone) { return Stucco(C(r, tone - 1), C(r, Math.Min(3, tone + 1))); });
            int xW = g.X(b.I0, b.J0 + b.D), yW = g.Y(b.I0, b.J0 + b.D, 0), cols = (int)Math.Round(b.W * Iso.HW);
            for (int c = 0; c < cols; c++) { g.P.R(xW + c, yW + c / 2 - (int)b.FloorH - 6, 1, 8, C(Ramp.Blue, 2)); g.P.P(xW + c, yW + c / 2 - (int)b.FloorH - 6, C(Ramp.Blue, 3)); }
            int xS = g.X(b.I0 + b.W, b.J0 + b.D), yS = g.Y(b.I0 + b.W, b.J0 + b.D, 0), colsR = (int)Math.Round(b.D * Iso.HW);
            for (int c = 0; c < colsR; c++) g.P.R(xS + c, yS - c / 2 - (int)b.FloorH - 6, 1, 8, C(Ramp.Blue, 1));
            for (int f = 0; f < b.Floors; f++)
            {
                for (int k = 0; k < 4; k++)
                {
                    if (f == 0 && (k == 1 || k == 2)) continue;
                    Window(g, b, true, (int)Math.Round(b.W * Iso.HW * (k + 0.5) / 4) - 6, 12, (int)(f * b.FloorH + (f == 0 ? 8 : 9)), 11, b.Seed + k + f * 5, false, false);
                }
                for (int k = 0; k < 3; k++) Window(g, b, false, (int)Math.Round(b.D * Iso.HW * (k + 0.5) / 3) - 6, 12, (int)(f * b.FloorH + 9), 11, b.Seed + 30 + k + f * 5, false, false);
            }
            DoorOnL(g, b, 18, 19, Ramp.Blue, true);
            Awning(g, b, (int)Math.Round((b.DoorI - b.I0) * Iso.HW) - 14, 28, 22, 4, Ramp.Blue, Ramp.White);
            // the blue lamp over the door, and the sign
            int lx = g.X(b.DoorI, b.J0 + b.D), ly = g.Y(b.DoorI, b.J0 + b.D, 30);
            bool night = Pal.Night;
            g.P.E(lx - 3, ly - 3, 7, 7, night ? Pal.NeonBlue : C(Ramp.Blue, 2));
            if (curGlows != null) curGlows.Add(new[] { lx - 4, ly - 4, 9, 9, Pal.NeonBlue });
            SignBoard(g, b, Loc.T("POLICE"), (int)Math.Round((b.DoorI - b.I0) * Iso.HW) - 22, 44, (int)b.FloorH + 8, 8, Ramp.Blue, 0xFFFFFF, true);
            FlatRoof(g, b, H, Ramp.White, false);
            Antenna(g, b.I0 + b.W - 0.7, b.J0 + 1.2, H, 34);
        }

        static void Doner(Iso g, CityBuilding b, double H)
        {
            Walls(g, b, H, Ramp.Brick, TexFor(Ramp.Brick));
            Window(g, b, true, 5, 36, 6, 18, b.Seed + 1, false, false);
            // the rotating meat in the window: a brown cone on a spit, with a lit edge
            {
                int xW = g.X(b.I0, b.J0 + b.D), yW = g.Y(b.I0, b.J0 + b.D, 0);
                int sx = xW + 20, sy = yW + 10 - 8;
                for (int r = 0; r < 14; r++) { int hw = 2 + r / 3; g.P.R(sx - hw, sy - r, hw * 2, 1, r % 4 == 0 ? C(Ramp.Orange, 1) : C(Ramp.Wood, r % 2 == 0 ? 2 : 3)); }
                g.P.R(sx, sy - 18, 1, 18, C(Ramp.Steel, 2));
            }
            DoorOnL(g, b, 13, 18, Ramp.Steel, true);
            Awning(g, b, 2, 66, 25, 6, Ramp.Red, Ramp.White);
            string name = Loc.T("DONER");
            SignBoard(g, b, name, 8, 56, (int)b.FloorH + 3, 10, Ramp.Dark, Pal.NeonRed, true);
            Window(g, b, false, 12, 12, 8, 14, b.Seed + 3, false, false);
            Window(g, b, false, 30, 12, 8, 14, b.Seed + 4, false, false);
            FlatRoof(g, b, H, Ramp.Brick, false);
            // an extractor on the roof and a lit "open" star
            g.Box(b.I0 + 2.2, b.J0 + 0.6, H, 0.4, 0.4, 14, Ramp.Steel);
        }

        static void CoffeeHouse(Iso g, CityBuilding b, double H)
        {
            Walls(g, b, H, Ramp.Wood, delegate(Ramp r, int tone) { return Siding(C(r, tone - 1), C(r, Math.Min(3, tone + 1))); });
            Window(g, b, true, 6, 16, 6, 18, b.Seed + 1, false, true);
            Window(g, b, true, 58, 16, 6, 18, b.Seed + 2, false, true);
            DoorOnL(g, b, 14, 19, Ramp.Wood, true);
            Awning(g, b, 2, (int)Math.Round(b.W * Iso.HW) - 6, 25, 6, Ramp.Green, Ramp.Cream);
            SignBoard(g, b, Loc.T("COFFEE"), 14, 54, (int)b.FloorH + 3, 10, Ramp.Dark, Pal.NeonYellow, true);
            // a cup with steam on the sign
            int cx = g.X(b.I0 + 0.45, b.J0 + b.D), cy = g.Y(b.I0 + 0.45, b.J0 + b.D, (int)b.FloorH + 7);
            g.P.R(cx, cy, 5, 4, Pal.Night ? Pal.NeonWhite : C(Ramp.White, 2)); g.P.R(cx + 5, cy + 1, 2, 2, Pal.Night ? Pal.NeonWhite : C(Ramp.White, 2));
            g.P.P(cx + 1, cy - 2, C(Ramp.White, 3)); g.P.P(cx + 3, cy - 3, C(Ramp.White, 3));
            Window(g, b, false, 12, 12, 8, 14, b.Seed + 3, false, true);
            Window(g, b, false, 30, 12, 8, 14, b.Seed + 4, false, true);
            FlatRoof(g, b, H, Ramp.Wood, false);
        }
    }
}
