// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;

namespace ClaudeTogether
{
    // Traffic lights, cars and people.
    static partial class WorldArt
    {
        // ---------- traffic lights ----------

        static void AddLights(List<Item> items, Iso g, AnimFrame f)
        {
            if (f.Flow == null) return;
            int a0 = CityFlow.Light(f.Flow.Time, 0), a1 = CityFlow.Light(f.Flow.Time, 1);
            // the poles come from the junctions of the map model: a pole only exists where it can stand (inside the map, on a pavement)
            foreach (MapJunction jn in MapGenerator.Current.Junctions)
                foreach (MapPole pole in jn.Poles)
                {
                    double pi = pole.I, pj = pole.J;
                    int sx = g.X(pi, pj), sy = g.Y(pi, pj, 0);
                    if (!OnScreen(sx - 20, sy - 76, 40, 90)) continue;
                    string lk = "tl" + a0 + "_" + a1;
                    Sprite s = GetSprite(lk, delegate { return MakeLightPole(a0, a1); }, true);
                    items.Add(MkAt(g, ItemKind.LightPole, pi, pj, delegate(Px p)
                    {
                        p.G.DrawImageUnscaled(s.Bmp, sx - s.Ax, sy - s.Ay);
                        if (Pal.Night)
                            for (int face = 0; face < 2; face++)
                            {
                                int state = face == 0 ? a0 : a1;
                                int k = 2 - state;
                                Point lp = LampSpot(s, face, k);
                                DrawLightAt(p, AssetLights.Signal, sx - s.Ax + lp.X, sy - s.Ay + lp.Y, ViewDir.PlusJ, state == 0 ? Pal.NeonGreen : (state == 1 ? Pal.NeonYellow : Pal.NeonRed), 1);
                            }
                    }));
                }
        }

        // ---------- cars and people ----------

        static void AddFlow(List<Item> items, Iso g, AnimFrame f)
        {
            if (f.Flow == null) return;
            foreach (CityCar c in f.Flow.Cars)
            {
                int sx = g.X(c.I, c.J), sy = g.Y(c.I, c.J, 0);
                if (!OnScreen(sx - 60, sy - 40, 120, 60)) continue;
                CityCar cc = c;
                Box3 cb = CarBox(c);
                if (CrossesEdge(cb) && (cb.I1 <= CityMap.IMin || cb.I0 >= CityMap.IMax || cb.J1 <= CityMap.JMin)) continue;
                items.Add(MkBox(g, c.Kind == 5 ? ItemKind.Bus : ItemKind.Car, InMap(cb), delegate(Px p)
                {
                    int lift = OnBridge(cc.I, cc.J);
                    System.Drawing.Drawing2D.GraphicsState was = null;
                    if (CrossesEdge(cb)) { was = p.G.Save(); if (!ClipToMap(p, g, cb)) { p.G.Restore(was); return; } }
                    g.Oy -= lift; Vehicle(g, cc, f.Ms); g.Oy += lift;
                    if (was != null) p.G.Restore(was);
                }));
            }
            cityHeads.Clear();
            foreach (CityWalker w in f.Flow.Walkers)
            {
                int sx = g.X(w.I, w.J), sy = g.Y(w.I, w.J, 0);
                if (!OnScreen(sx - 14, sy - 34, 28, 40)) continue;
                if (w.I < CityMap.IMin || w.I > CityMap.IMax || w.J < CityMap.JMin) continue;       // outside the map: in the tunnel or behind the hill
                CityWalker ww = w;
                int lift = OnBridge(w.I, w.J);
                if (w.Alpha >= 0.99) cityHeads.Add(new Head(w.Id, w.I, w.J, sx, sy - lift - 18));
                items.Add(MkBox(g, ItemKind.Walker, Box3.Around(w.I, w.J, 0.12, 0.12, lift, lift + 16), delegate(Px p)
                {
                    double di = ww.Axis == 0 ? ww.Dir : 0, dj = ww.Axis == 0 ? 0 : ww.Dir;
                    FadedCitizen(p, ww.Style, sx, sy - OnBridge(ww.I, ww.J), di, dj, ww.Walked, !ww.Waiting, ww.Alpha, false);
                }));
            }
            AddBeach(items, g, f);
            AddTrams(items, g, f);
        }
    }
}
