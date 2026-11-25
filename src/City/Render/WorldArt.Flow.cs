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
            for (int ki = CityMap.BiMin; ki <= CityMap.BiMax; ki++)
                for (int kj = CityMap.BjMin; kj <= CityMap.CoastK; kj++)
                    foreach (double off in new[] { 2.3, -0.3 })
                    {
                        if (!CityMap.IsCarLine(1, ki) && !CityMap.IsCarLine(0, kj)) continue;
                        double pi = ki * City.P + off, pj = kj * City.P + off;
                        if (ki == CityFlow.TramStreet) pi = off < 0 ? CityFlow.TramStripA - 0.4 : CityFlow.TramStripB + 0.4;       // so do the poles of the tram street
                        if (kj == CityFlow.AvenueK) pj = off < 0 ? CityFlow.AvenueJ0 - 0.4 : CityFlow.AvenueJ1 + 0.4;          // the poles of the avenue stand on its pavements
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
                                    Glow(p, sx - s.Ax + lp.X, sy - s.Ay + lp.Y, 7, state == 0 ? Pal.NeonGreen : (state == 1 ? Pal.NeonYellow : Pal.NeonRed), 90);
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
                bool edge = NearEdge(c.I, c.J);
                items.Add(MkBox(g, c.Kind == 5 ? ItemKind.Bus : ItemKind.Car, CarBox(c), delegate(Px p) { int lift = OnBridge(cc.I, cc.J); if (edge) ClipToMap(p, g); g.Oy -= lift; Vehicle(g, cc, f.Ms); g.Oy += lift; if (edge) p.G.ResetClip(); }));
            }
            foreach (CityWalker w in f.Flow.Walkers)
            {
                int sx = g.X(w.I, w.J), sy = g.Y(w.I, w.J, 0);
                if (!OnScreen(sx - 14, sy - 34, 28, 40)) continue;
                CityWalker ww = w;
                bool wedge = NearEdge(w.I, w.J);
                int lift = OnBridge(w.I, w.J);
                items.Add(MkBox(g, ItemKind.Walker, Box3.Around(w.I, w.J, 0.12, 0.12, lift, lift + 16), delegate(Px p)
                {
                    double di = ww.Axis == 0 ? ww.Dir : 0, dj = ww.Axis == 0 ? 0 : ww.Dir;
                    if (wedge) ClipToMap(p, g);
                    Citizen(p, ww.Style, 0, sx, sy - OnBridge(ww.I, ww.J), di, dj, ww.Walked, !ww.Waiting);
                    if (wedge) p.G.ResetClip();
                }));
            }
            AddBeach(items, g, f);
            AddTrams(items, g, f);
        }
    }
}
