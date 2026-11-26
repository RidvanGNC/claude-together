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

        static AssetDef[] buildingAssets; static int buildingAssetsVersion = -1;

        /// <summary>The asset of a kind of building (its lights are drawn at night), or null.</summary>
        static AssetDef BuildingAsset(int kind)
        {
            AssetRegistry reg = AssetRegistry.Current;
            if (buildingAssetsVersion != reg.Version) { buildingAssets = new AssetDef[64]; for (int k = 0; k < 64; k++) buildingAssets[k] = reg.ByLegacy("building", k); buildingAssetsVersion = reg.Version; }
            return kind >= 0 && kind < 64 ? buildingAssets[kind] : null;
        }

        static double FromView(int x, int y) { double dx = x - (viewL + viewR) / 2.0, dy = y - (viewT + viewB) / 2.0; return dx * dx + dy * dy; }

        static void AddLots(List<Item> items, Iso g, AnimFrame f)
        {
            bool night = Pal.Night;
            for (int bi = CityMap.BiMin; bi <= CityMap.BiMax; bi++)
                for (int bj = CityMap.BjMin; bj <= CityMap.BeachBj; bj++)
                {
                    CityLot lot = City.Lot(bi, bj);
                    foreach (CityBuilding b in lot.Buildings)
                    {
                        CityBuilding bb = b;
                        double H = b.Floors * b.FloorH;
                        int bx = g.X(b.I0, b.J0 + b.D) - 16, bw = g.X(b.I0 + b.W, b.J0) - bx + 16, by = g.Y(b.I0, b.J0, H + 150), bh = g.Y(b.I0 + b.W, b.J0 + b.D, 0) - by + 12;
                        string bk = BuildingKey(b);
                        if (!OnScreen(bx, by, bw, bh))
                        {
                            if (NearScreen(bx, by, bw, bh)) warm.Add(new KeyValuePair<double, Action>(FromView(bx + bw / 2, by + bh / 2), delegate { GetSprite(bk, delegate { return MakeBuilding(bb); }); }));
                            continue;
                        }
                        Sprite s = GetSprite(bk, delegate { return MakeBuilding(bb); });
                        if (s == null) continue;
                        int sx = g.X(b.I0, b.J0) - s.Ax, sy = g.Y(b.I0, b.J0, 0) - s.Ay;
                        if (b.Name == "office") OfficeRect = ToPicture(sx + 8, sy + 60, s.Bmp.Width - 16, s.Bmp.Height - 64);
                        Box3 bb3 = new Box3(b.I0, b.I0 + b.W, b.J0, b.J0 + b.D, 0, H);
                        int bsx1 = sx + s.Bmp.Width, bsy1 = sy + s.Bmp.Height;
                        Item bit = Mk(ItemKind.Building, bb3, sx, sy, bsx1, bsy1, delegate(Px p) { p.G.DrawImageUnscaled(s.Bmp, sx, sy); });
                        items.Add(bit); NoteHit(bit, bb, s.Bmp, sx, sy);
                        AssetDef bas = BuildingAsset(b.Kind);
                        if (night && bas != null && bas.Lights.Count > 0)
                        {
                            int ox = g.X(b.I0, b.J0), oy = g.Y(b.I0, b.J0, 0), bseed = b.Seed; long bms = f.Ms; List<AssetLight> bl = bas.Lights;
                            items.Add(Mk(ItemKind.Glow, bb3, ox - 120, oy - 160, ox + 800, oy + 340, delegate(Px p) { DrawLights(p, bl, ox, oy, 0, false, bms, bseed, -1); }));
                        }
                        if (night)
                        {
                            Sprite ss = s;
                            if (ss.Glows.Count > 0) items.Add(Mk(ItemKind.Glow, bb3, sx - 4, sy - 4, bsx1 + 4, bsy1 + 4, delegate(Px p) { DrawHalos(p, ss, sx, sy); }));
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
                        Item tit = Mk(ItemKind.Tree, TreeBox(tr), sx, sy, sx + s.Bmp.Width, sy + s.Bmp.Height, delegate(Px p) { p.G.DrawImageUnscaled(s.Bmp, sx, sy); });
                        items.Add(tit); NoteHit(tit, tr, s.Bmp, sx, sy);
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
                            items.Add(MkAt(g, ItemKind.Car, pr.I, pr.J, delegate(Px p)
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
                        Box3 pb = PropBox(pr);
                        int psx1 = sx + s.Bmp.Width, psy1 = sy + s.Bmp.Height;
                        Item pit = Mk(PropItemKind(pr.Kind), pb, sx, sy, psx1, psy1, delegate(Px p) { p.G.DrawImageUnscaled(s.Bmp, sx, sy); });
                        items.Add(pit); NoteHit(pit, pr, s.Bmp, sx, sy);
                        if (pr.Kind == CityMap.EntranceKind) AddEntranceParts(items, g, pr);
                        if (pr.Kind >= 41 && pr.Kind <= 43)                                     // the moving parts of the funfair
                        {
                            double fi = pr.I, fj = pr.J; long fms = f.Ms; int fk = pr.Kind;
                            items.Add(Mk(ItemKind.PropMotion, pb, sx, sy, psx1, psy1, delegate(Px p) { FunMotion(p, g, fk, fi, fj, fms); }));
                        }
                        if (pr.Kind == 13)
                        {
                            double fi = pr.I, fj = pr.J; long fms = f.Ms;
                            items.Add(Mk(ItemKind.PropMotion, pb, sx, sy, psx1, psy1, delegate(Px p) { FountainSpray(p, g, fi, fj, fms); }));
                        }
                        AssetDef lightAsset = AssetRegistry.Current.Prop(pr.Kind);
                        if (night && lightAsset != null && lightAsset.Lights.Count > 0)
                        {
                            int lx = sx0, ly = sy0, lseed = pr.Seed; List<AssetLight> pl = lightAsset.Lights; long lms = f.Ms;
                            items.Add(Mk(ItemKind.Glow, pb, lx - 120, ly - 130, lx + 120, ly + 70, delegate(Px p) { DrawLights(p, pl, lx, ly, 0, false, lms, lseed, -1); }));
                        }
                    }
                }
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

        /// <summary>
        /// The light round the lit signs and windows of a sprite: a few frames of fading light round each, slanting with its wall (a square frame round a slanting sign would lie on the
        /// roof). Made once for a sprite and kept with it.
        /// </summary>
        static void DrawHalos(Px p, Sprite s, int sx, int sy)
        {
            if (s.Halo == null)
            {
                int x0 = int.MaxValue, y0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue;
                foreach (int[] gl in s.Glows)
                {
                    int slope = gl.Length > 5 ? gl[5] : 0, run = slope * ((gl[2] + 6) / 2);
                    x0 = Math.Min(x0, gl[0] - 4); x1 = Math.Max(x1, gl[0] + gl[2] + 4);
                    y0 = Math.Min(y0, gl[1] - 5 + Math.Min(0, run)); y1 = Math.Max(y1, gl[1] + gl[3] + 5 + Math.Max(0, run));
                }
                Bitmap bmp = new Bitmap(Math.Max(1, x1 - x0), Math.Max(1, y1 - y0), PixelFormat.Format32bppPArgb);
                using (Graphics gr = Graphics.FromImage(bmp))
                using (Px hp = new Px(gr))
                    foreach (int[] gl in s.Glows)
                    {
                        int slope = gl.Length > 5 ? gl[5] : 0;
                        for (int k = 3; k >= 1; k--)
                        {
                            if (slope == 0) { hp.RA(gl[0] - k - x0, gl[1] - k - y0, gl[2] + k * 2, gl[3] + k * 2, gl[4], 11); continue; }
                            for (int c = -k; c < gl[2] + k; c++) hp.RA(gl[0] + c - x0, gl[1] + slope * (c >= 0 ? c / 2 : -((1 - c) / 2)) - k - y0, 1, gl[3] + k * 2, gl[4], 11);
                        }
                    }
                s.Halo = bmp; s.HaloX = x0; s.HaloY = y0;
            }
            p.G.DrawImageUnscaled(s.Halo, sx + s.HaloX, sy + s.HaloY);
        }
    }
}
