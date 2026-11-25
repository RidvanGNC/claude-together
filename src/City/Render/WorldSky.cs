// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The edge of the map: mountains outside it, tunnels through which the cars come in and go out, and the bridges over the river.
    static partial class WorldArt
    {
        const int WallDepth = 168;                          // how deep the rock wall at the edge is (pixels, seven tiles)
        const int WallLen = 216;                            // and how long one piece of it is (nine tiles, the period of the streets)

        // ---------- the rock wall at the edge, with the tunnels ----------

        /// <summary>Puts the pieces of the wall along the north, west and east edges, with the tunnel of every street in its place.</summary>
        static void AddEdges(List<Item> items, Iso g, AnimFrame f)
        {
            double pxPerTile = Iso.HW;
            // north: the pieces start three tiles before a street (m * 9 - 3), the face is at j = JMin
            for (int m = CityMap.MinKI - 3; m <= CityMap.BiMax + 3; m++)
            {
                bool inRange = m >= CityMap.MinKI && m <= CityMap.BiMax;
                int arch = !inRange ? 0 : (CityMap.IsCarLine(1, m) ? 2 : 1);
                bool wideN = m == CityFlow.TramStreet;
                Wall(items, g, 1, m * 9 - 3, CityMap.JMin - WallDepth / pxPerTile, arch, wideN ? 2 * pxPerTile : 3 * pxPerTile, wideN ? 4 * pxPerTile : 2 * pxPerTile, m);
            }
            // west and east: pieces along j, the avenue has a wide tunnel
            for (int k = CityMap.MinKJ - 3; k <= 11; k++)
            {
                bool inRange = k >= CityMap.MinKJ && k <= CityMap.CoastK;
                bool wide = k == CityFlow.AvenueK;
                int arch = !inRange ? 0 : (CityMap.IsCarLine(0, k) ? 2 : 1);
                double v0 = wide ? 2 * pxPerTile : 3 * pxPerTile, w = wide ? 4 * pxPerTile : 2 * pxPerTile;
                Wall(items, g, 0, k * 9 - 3, CityMap.IMin - WallDepth / pxPerTile, arch, v0, w, k + 100);
                Wall(items, g, 2, k * 9 - 3, CityMap.IMax, arch, v0, w, k + 200);
            }
        }

        /// <summary>One piece of the wall: orient 1 is the north edge (along i from <paramref name="start"/>), 0 the west edge and 2 the east edge (along j).</summary>
        static void Wall(List<Item> items, Iso g, int orient, double start, double across, int arch, double roadV0, double roadW, int seed)
        {
            double ai = orient == 1 ? start : across, aj = orient == 1 ? across : start;
            int sx0 = g.X(ai, aj), sy0 = g.Y(ai, aj, 0);
            if (!OnScreen(sx0 - 480, sy0 - 300, 900, 520)) return;
            int o = orient, a = arch, sd = ((seed % 3) + 3) % 3;
            double rv = roadV0, rw = roadW;
            Sprite sp = GetSprite("wall" + o + "_" + a + "_" + (int)rv + "_" + (int)rw + "_" + sd, delegate { return MakeEdgeWall(o, a, rv, rw, sd); });
            if (sp == null) return;
            items.Add(Mk(ItemKind.EdgeWall, Box3.Around(ai, aj, 0, 0, 0, 0), sx0 - sp.Ax, sy0 - sp.Ay, sx0 - sp.Ax + sp.Bmp.Width, sy0 - sp.Ay + sp.Bmp.Height, delegate(Px p) { p.G.DrawImageUnscaled(sp.Bmp, sx0 - sp.Ax, sy0 - sp.Ay); }));
        }

        // ---------- the bridge rails ----------

        /// <summary>The parapet of a bridge over the river: a low concrete wall with a rail on top, one tile long (along i).</summary>
        static void BridgeRail(RayScene s)
        {
            RMat wall = RMat.Of(Ramp.Concrete), rail = RMat.Of(Ramp.Steel);
            s.Shadow(12, 1, 13, 2);
            s.Box(wall, 0, 24, -1.2, 1.2, 0, 6);
            for (int k = 0; k < 4; k++) s.Box(rail, 2 + k * 6.6, 3.4 + k * 6.6, -0.5, 0.5, 6, 12);
            s.Box(rail, 0, 24, -0.7, 0.7, 12, 13.4);
        }

        // ---------- the edge of the map ----------

        /// <summary>True near or beyond the edge of the map: things drawn there are cut off at the edge (cars come out of the tunnels, nobody stands on the rock outside).</summary>
        static bool NearEdge(double i, double j) { return i < CityMap.IMin + 2.5 || i > CityMap.IMax - 2.5 || j < CityMap.JMin + 2.5 || j > CityMap.JMax - 2.5; }

        /// <summary>Cuts the drawing at the edge of the map (the diamond of its ground).</summary>
        static void ClipToMap(Px p, Iso g)
        {
            using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                path.AddPolygon(new[] { g.Pt(CityMap.IMin, CityMap.JMin, 0), g.Pt(CityMap.IMax, CityMap.JMin, 0), g.Pt(CityMap.IMax, CityMap.JMax, 0), g.Pt(CityMap.IMin, CityMap.JMax, 0) });
                p.G.SetClip(path);
            }
        }

        // ---------- the mountains ----------

        /// <summary>The places of the mountains round the map (tile coordinates of the middle of each, its shape and size); made once from the size of the map.</summary>
        static List<double[]> mountainSites;

        static void MakeMountainSites()
        {
            mountainSites = new List<double[]>();
            // north and west: two rows of tall mountains behind the rock wall of the edge (which is seven tiles deep); the corners are covered by both sides
            for (int row = 0; row < 2; row++)
            {
                for (double a = CityMap.IMin - 36 + (row % 2) * 3; a < CityMap.IMax + 20; a += 6.5)
                {
                    int h = City.Hash((int)a, row, 811);
                    mountainSites.Add(new[] { a + (h % 40) / 10.0 - 2, CityMap.JMin - 11.0 - row * 6.0 - ((h >> 6) % 20) / 10.0, h % 6, 100 });
                }
                for (double a = CityMap.JMin - 30 + (row % 2) * 3; a < CityMap.JMax + 4; a += 6.5)
                {
                    int h = City.Hash((int)a, row, 823);
                    mountainSites.Add(new[] { CityMap.IMin - 11.0 - row * 6.0 - ((h >> 6) % 20) / 10.0, a + (h % 40) / 10.0 - 2, h % 6, 100 });
                }
            }
        }

        /// <summary>Puts the high mountains behind the wall of the edge; they are drawn first, before the wall and everything on the map.</summary>
        static void AddMountains(List<Item> items, Iso g)
        {
            if (mountainSites == null) MakeMountainSites();
            foreach (double[] m in mountainSites)
            {
                int v = (int)m[2], pct = (int)m[3];
                double R = 78 * (0.6 + 0.4 * pct / 100.0), ai = m[0] - R / Iso.HW, aj = m[1] - R / Iso.HW;           // the sprite starts at a corner of the square it is painted in
                int sx = g.X(ai, aj), sy = g.Y(ai, aj, 0);
                if (!OnScreen(sx - 200, sy - 260, 400, 400)) continue;
                Sprite sp = GetSprite("mtn" + v + "_" + pct, delegate { return MakeMountain(v, pct); });
                if (sp == null) continue;
                items.Add(Mk(ItemKind.Mountain, Box3.Around(m[0], m[1], 0, 0, 0, 0), sx - sp.Ax, sy - sp.Ay, sx - sp.Ax + sp.Bmp.Width, sy - sp.Ay + sp.Bmp.Height, delegate(Px p) { p.G.DrawImageUnscaled(sp.Bmp, sx - sp.Ax, sy - sp.Ay); }));
            }
        }
    }
}
