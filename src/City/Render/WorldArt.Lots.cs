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
                        InteriorKind inside; int variant;
                        if (!EditMode && HasInterior(b, out inside, out variant))
                        {
                            Entrance door = new Entrance(); door.Kind = inside; door.Variant = variant; door.Bmp = s.Bmp; door.Sx = sx; door.Sy = sy;
                            door.Id = "enter:" + inside.ToString().ToLowerInvariant() + ":" + variant;
                            if (b.W >= 10)                                          // a long hall: the bubble stands over the middle of its roof
                            {
                                door.OnRoof = true; door.RoofX = g.X(b.I0 + b.W / 2, b.J0 + b.D / 2); door.RoofY = g.Y(b.I0 + b.W / 2, b.J0 + b.D / 2, H);
                            }
                            entrances.Add(door);
                        }
                        if (b.Kind == 29) AddLobbyCanopy(items, g, b);
                        AssetDef bas = BuildingAsset(b.Kind);
                        if (night && bas != null && bas.Lights.Count > 0)
                        {
                            int ox = g.X(b.I0, b.J0), oy = g.Y(b.I0, b.J0, 0), bseed = b.Seed; long bms = f.Ms; List<AssetLight> bl = bas.Lights;
                            items.Add(Mk(ItemKind.Glow, bb3, ox - 120, oy - 160, ox + 800, oy + 340, delegate(Px p) { DrawLights(p, bl, ox, oy, 0, false, bms, bseed, -1); }));
                        }
                        if (night)
                        {
                            Sprite ss = s;
                            items.Add(Mk(ItemKind.Glow, bb3, sx, sy, bsx1, bsy1, delegate(Px p) { foreach (int[] gl in ss.Glows) Halo(p, sx + gl[0], sy + gl[1], gl[2], gl[3], gl[4]); }));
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
                        if (!propSeen && pr.Kind != 11 && pr.Kind != 48 && pr.Kind != CityMap.ParkedCarKind)
                        {
                            CityProp pw = pr;
                            string wk = "p" + pr.Kind + "_" + PropVar(pr, f.Ms);
                            if (NearScreen(sx0 - bw, sy0 - bt, bwid, bh) && !sprites.ContainsKey(wk)) warm.Add(new KeyValuePair<double, Action>(FromView(sx0, sy0), delegate { GetSprite(wk, delegate { return MakeProp(pw.Kind, pw.Seed % PV(pw.Kind)); }); }));
                            continue;
                        }
                        if (pr.Kind == 48) { AddFootbridge(items, g, pr.I, pr.J); continue; }
                        if (!propSeen) continue;
                        if (pr.Kind == CityMap.ParkedCarKind)                                // a car that stands: the seed picks its kind and its colour
                        {
                            CityProp pk = pr;
                            int ck = new[] { 0, 1, 8, 9, 10, 7 }[pk.Seed % 6];
                            CityCar parked = new CityCar(); parked.Kind = ck; parked.Axis = 1; parked.Dir = -1; parked.Len = AssetLights.CarLen[ck] / 24.0; parked.Width = 0.62; parked.I = pk.I; parked.J = pk.J; parked.Style = pk.Seed / 3;
                            items.Add(MkBox(g, ItemKind.Car, CarBox(parked), delegate(Px p) { Vehicle(g, parked, f.Ms, true); }));
                            continue;
                        }
                        if (pr.Kind == 11) { AddPatrolCar(items, g, pr, f); continue; }    // the patrol car in front of the police station
                        CityProp pp = pr;
                        int var = PropVar(pr, f.Ms);
                        Sprite s = GetSprite("p" + pr.Kind + "_" + var, delegate { return MakeProp(pp.Kind, var); });
                        if (s == null) continue;
                        int sx = sx0 - s.Ax, sy = sy0 - s.Ay;
                        Box3 pb = PropBox(pr);
                        int psx1 = sx + s.Bmp.Width, psy1 = sy + s.Bmp.Height;
                        Item pit = Mk(PropItemKind(pr.Kind), pb, sx, sy, psx1, psy1, delegate(Px p) { p.G.DrawImageUnscaled(s.Bmp, sx, sy); });
                        items.Add(pit); NoteHit(pit, pr, s.Bmp, sx, sy);
                        if (pr.Kind >= 41 && pr.Kind <= 43 || pr.Kind >= CityMap.PirateKind && pr.Kind <= CityMap.HauntedKind)   // the moving parts of the funfair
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

        /// <summary>
        /// The patrol car: it stands before the station and, when the officers inside set out (<see cref="Patrol"/>, a function of the time of day), drives off to the
        /// street with its lamps flashing, fades out of sight and comes back the same way.
        /// </summary>
        static void AddPatrolCar(List<Item> items, Iso g, CityProp pr, AnimFrame f)
        {
            double away = EditMode ? 0 : Patrol.Away(f.Hour * 3600);
            if (away >= 0.999) return;
            CityCar car = new CityCar(); car.Kind = 4; car.Axis = 0; car.Dir = 1; car.Len = 1.4; car.Width = 0.62; car.I = pr.I + 3.0 * away * away; car.J = pr.J; car.Style = 4;
            double alpha = away < 0.65 ? 1 : (1 - away) / 0.35;
            long ms = f.Ms;
            items.Add(MkBox(g, ItemKind.Car, CarBox(car), delegate(Px p)
            {
                if (alpha >= 0.99) { Vehicle(g, car, ms, away <= 0); return; }
                int x = g.X(car.I, car.J) - 70, y = g.Y(car.I, car.J, 0) - 70;
                using (Bitmap picture = new Bitmap(140, 110, System.Drawing.Imaging.PixelFormat.Format32bppPArgb))
                {
                    using (Graphics tg = Graphics.FromImage(picture)) using (Px tp = new Px(tg)) Vehicle(new Iso(tp, g.Ox - x, g.Oy - y), car, ms, false);
                    using (System.Drawing.Imaging.ImageAttributes ia = new System.Drawing.Imaging.ImageAttributes())
                    {
                        System.Drawing.Imaging.ColorMatrix cm = new System.Drawing.Imaging.ColorMatrix(); cm.Matrix33 = (float)Math.Max(0, alpha);
                        ia.SetColorMatrix(cm);
                        p.G.DrawImage(picture, new Rectangle(x, y, 140, 110), 0, 0, 140, 110, GraphicsUnit.Pixel, ia);
                    }
                }
            }));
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
