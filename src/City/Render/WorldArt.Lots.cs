// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;

namespace ClaudeTogether
{
    // The lots: buildings, trees and things on the ground.
    static partial class WorldArt
    {
        // ---------- the lots: buildings, trees and things on the ground ----------

        static bool OnScreen(int x, int y, int w, int h)
        {
            return x + w > viewL - 6 && x < viewR + 6 && y + h > viewT - 6 && y < viewB + 6;
        }

        /// <summary>Not in view but close: its sprite is made in the time that is left over.</summary>
        static bool NearScreen(int x, int y, int w, int h)
        {
            const int m = 380;
            return x + w > viewL - m && x < viewR + m && y + h > viewT - m && y < viewB + m;
        }

        static double FromView(int x, int y) { double dx = x - (viewL + viewR) / 2.0, dy = y - (viewT + viewB) / 2.0; return dx * dx + dy * dy; }

        static void AddLots(List<Item> items, Iso g, AnimFrame f)
        {
            bool night = Pal.Night;
            for (int bi = CityMap.BiMin; bi <= CityMap.BiMax; bi++)
                for (int bj = CityMap.BjMin; bj <= CityMap.BeachBj; bj++)
                {
                    CityLot lot = City.Lot(bi, bj);
                    int n = 0;
                    foreach (CityBuilding b in lot.Buildings)
                    {
                        CityBuilding bb = b;
                        int idx = n++;
                        double H = b.Floors * b.FloorH;
                        int bx = g.X(b.I0, b.J0 + b.D) - 16, bw = g.X(b.I0 + b.W, b.J0) - bx + 16, by = g.Y(b.I0, b.J0, H + 150), bh = g.Y(b.I0 + b.W, b.J0 + b.D, 0) - by + 12;
                        string bk = "b" + bi + "_" + bj + "_" + idx;
                        if (!OnScreen(bx, by, bw, bh))
                        {
                            if (NearScreen(bx, by, bw, bh)) warm.Add(new KeyValuePair<double, Action>(FromView(bx + bw / 2, by + bh / 2), delegate { GetSprite(bk, delegate { return MakeBuilding(bb); }); }));
                            continue;
                        }
                        Sprite s = GetSprite(bk, delegate { return MakeBuilding(bb); });
                        if (s == null) continue;
                        int sx = g.X(b.I0, b.J0) - s.Ax, sy = g.Y(b.I0, b.J0, 0) - s.Ay;
                        if (b.Name == "office") OfficeRect = ToPicture(sx + 8, sy + 60, s.Bmp.Width - 16, s.Bmp.Height - 64);
                        double key = b.I0 + b.W + b.J0 + b.D - 0.6;
                        items.Add(new Item(key, delegate(Px p) { p.G.DrawImageUnscaled(s.Bmp, sx, sy); }));
                        if (night)
                        {
                            Sprite ss = s;
                            items.Add(new Item(900, delegate(Px p) { foreach (int[] gl in ss.Glows) Halo(p, sx + gl[0], sy + gl[1], gl[2], gl[3], gl[4]); }));
                        }
                    }
                    foreach (CityTree tr in lot.Trees)
                    {
                        int sx0 = g.X(tr.I, tr.J), sy0 = g.Y(tr.I, tr.J, 0);
                        CityTree tt = tr;
                        string tk = "t" + tr.Kind + "_" + tr.Seed % 3;
                        if (!OnScreen(sx0 - 46, sy0 - 112, 92, 126))
                        {
                            if (NearScreen(sx0 - 46, sy0 - 112, 92, 126) && !sprites.ContainsKey(tk)) warm.Add(new KeyValuePair<double, Action>(FromView(sx0, sy0), delegate { GetSprite(tk, delegate { return MakeTree(tt.Kind, tt.Seed % 3); }); }));
                            continue;
                        }
                        Sprite s = GetSprite(tk, delegate { return MakeTree(tt.Kind, tt.Seed % 3); });
                        if (s == null) continue;
                        int sx = sx0 - s.Ax, sy = sy0 - s.Ay;
                        items.Add(new Item(InFrontOf(lot, tr.I, tr.J, tr.I + tr.J), delegate(Px p) { p.G.DrawImageUnscaled(s.Bmp, sx, sy); }));
                    }
                    foreach (CityProp pr in lot.Props)
                    {
                        int sx0 = g.X(pr.I, pr.J), sy0 = g.Y(pr.I, pr.J, 0);
                        bool big = pr.Kind == 32 || (pr.Kind >= 41 && pr.Kind <= 48) || pr.Kind == 52;                 // cranes, the wheel, the coaster, the big top are tall and wide
                        int bw = big ? 110 : 40, bt = big ? 190 : 100, bwid = big ? 220 : 80, bh = big ? 220 : 120;
                        bool propSeen = OnScreen(sx0 - bw, sy0 - bt, bwid, bh);
                        if (!propSeen && pr.Kind != 11 && pr.Kind != 48)
                        {
                            CityProp pw = pr;
                            string wk = "p" + pr.Kind + "_" + PropVar(pr, f.Ms);
                            if (NearScreen(sx0 - bw, sy0 - bt, bwid, bh) && !sprites.ContainsKey(wk)) warm.Add(new KeyValuePair<double, Action>(FromView(sx0, sy0), delegate { GetSprite(wk, delegate { return MakeProp(pw.Kind, pw.Seed % PV(pw.Kind)); }); }));
                            continue;
                        }
                        if (pr.Kind == 48) { AddFootbridge(items, g, pr.I, pr.J); continue; }
                        if (!propSeen) continue;
                        if (pr.Kind == 11)                                                   // the patrol car in front of the police station
                        {
                            CityProp pp2 = pr;
                            items.Add(new Item(pr.I + pr.J + 0.45, delegate(Px p)
                            {
                                CityCar car = new CityCar(); car.Kind = 4; car.Axis = 0; car.Dir = 1; car.Len = 1.4; car.Width = 0.62; car.I = pp2.I; car.J = pp2.J; car.Style = 4;
                                Vehicle(g, car, f.Ms);
                            }));
                            continue;
                        }
                        CityProp pp = pr;
                        int var = PropVar(pr, f.Ms);
                        Sprite s = GetSprite("p" + pr.Kind + "_" + var, delegate { return MakeProp(pp.Kind, var); });
                        if (s == null) continue;
                        int sx = sx0 - s.Ax, sy = sy0 - s.Ay;
                        items.Add(new Item(InFrontOf(lot, pr.I, pr.J, pr.I + pr.J + (pr.Kind == 2 || pr.Kind == 3 ? 0.4 : 0.1)), delegate(Px p) { p.G.DrawImageUnscaled(s.Bmp, sx, sy); }));
                        if (pr.Kind >= 41 && pr.Kind <= 43)                                     // the moving parts of the funfair
                        {
                            double fi = pr.I, fj = pr.J; long fms = f.Ms; int fk = pr.Kind;
                            items.Add(new Item(pr.I + pr.J + 0.2, delegate(Px p) { FunMotion(p, g, fk, fi, fj, fms); }));
                        }
                        if (pr.Kind == 13)
                        {
                            double fi = pr.I, fj = pr.J; long fms = f.Ms;
                            items.Add(new Item(pr.I + pr.J + 0.15, delegate(Px p) { FountainSpray(p, g, fi, fj, fms); }));
                        }
                        if (pr.Kind == 1 && night)
                        {
                            int gx = g.X(pr.I + 0.47, pr.J), gy = g.Y(pr.I + 0.47, pr.J, 0);
                            items.Add(new Item(900, delegate(Px p)
                            {
                                Glow(p, gx, gy - 49, 6, Pal.LampLight, 150);
                                Glow(p, gx, gy - 49, 12, Pal.LampLight, 45);
                                for (int k = 0; k < 46; k += 3) p.RA(gx - 3 - k * 2 / 5, gy - 46 + k, 7 + k * 4 / 5, 3, Pal.LampLight, 6);        // a faint cone of light
                                Glow(p, gx, gy + 3, 38, Pal.LampLight, 13);                                                                    // and a small pool on the pavement
                                Glow(p, gx, gy + 3, 20, Pal.LampLight, 17);
                            }));
                        }
                    }
                }
        }

        /// <summary>
        /// The depth of a thing of a lot: a building is sorted by its front corner, which is right for things beside it but wrong for what stands in front of one of
        /// its long faces (a fire engine at the door): that is drawn after the building.
        /// </summary>
        static double InFrontOf(CityLot lot, double i, double j, double key)
        {
            foreach (CityBuilding b in lot.Buildings)
            {
                if (b.Kind == 13) continue;
                double bk = b.I0 + b.W + b.J0 + b.D - 0.6;
                bool south = j >= b.J0 + b.D - 0.1 && i > b.I0 - 0.5 && i < b.I0 + b.W + 0.5;
                bool east = i >= b.I0 + b.W - 0.1 && j > b.J0 - 0.5 && j < b.J0 + b.D + 0.5;
                if ((south || east) && key <= bk) key = bk + 0.05;
            }
            return key;
        }

        /// <summary>Which look of a prop is drawn now: the excavator has four poses that follow one another.</summary>
        static int PropVar(CityProp pr, long ms) { return pr.Kind == 29 ? (int)((ms / 420 + pr.Seed) % 4) : pr.Seed % PV(pr.Kind); }

        /// <summary>A soft round light: rows of a flattened circle, strongest in the middle.</summary>
        static void Glow(Px p, int cx, int cy, int r, int rgb, int alpha)
        {
            int ry = Math.Max(1, r / 2);
            for (int dy = -ry; dy <= ry; dy++)
            {
                double u = Math.Abs(dy) / (double)ry;
                int half = (int)(r * Math.Sqrt(Math.Max(0.0, 1.0 - u * u)));
                if (half > 0) p.RA(cx - half, cy + dy, half * 2, 1, rgb, (int)(alpha * (1.0 - u * 0.7)));
            }
        }

        /// <summary>The light round a lit sign or window: a few frames of fading light.</summary>
        static void Halo(Px p, int x, int y, int w, int h, int rgb)
        {
            for (int k = 3; k >= 1; k--) p.RA(x - k, y - k, w + k * 2, h + k * 2, rgb, 11);
        }
    }
}
