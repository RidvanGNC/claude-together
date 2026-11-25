// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The edge of the map: clouds that hide what lies outside, tunnels through which the cars come in and go out, and the bridges over the river.
    static partial class WorldArt
    {
        const int PortalLen = 120;                          // the mound of a tunnel is five tiles long (pixels)

        // ---------- tunnels ----------

        /// <summary>
        /// The mouth of a tunnel: a rocky hill with grass and trees on it and an arch with a dark opening in front, drawn for a road two tiles wide. u runs along the
        /// road to the opening, v across it. orient: 0 opening towards +i (the west end), 1 towards +j (the north end), 2 towards -i (the east end: one sees the
        /// back of the hill, the cars go into it).
        /// </summary>
        static Sprite MakePortal(int orient, bool wide)
        {
            double w = wide ? 96 : 48;
            RayScene s = new RayScene();
            if (orient == 0) s.Xf = delegate(double u, double v, double z) { return new[] { u, v, z }; };
            else if (orient == 1) s.Xf = delegate(double u, double v, double z) { return new[] { v, u, z }; };
            else s.Xf = delegate(double u, double v, double z) { return new[] { PortalLen - u, v, z }; };
            RMat rock = RMat.Of(Ramp.Stone, -1), rock2 = RMat.Of(Ramp.Stone), grass = RMat.Leaf(Ramp.Grass), frame = RMat.Of(Ramp.Concrete), dark = RMat.Fix(0x0C0E14), lamp = RMat.Lamp(Pal.WarmLight);
            s.Shadow(60, w / 2, 70, w / 2 + 16);
            s.Box(rock, 0, PortalLen, -14, w + 14, 0, 22);
            s.Box(rock2, 0, PortalLen - 8, -8, w + 8, 22, 40);
            s.Hull(grass, 0, -6, 40, PortalLen - 14, -6, 40, 0, w + 6, 40, PortalLen - 14, w + 6, 40, 14, 4, 56, PortalLen - 28, 4, 56, 14, w - 4, 56, PortalLen - 28, w - 4, 56);
            // the arch: a frame, a dark opening, two lamps
            s.Box(frame, PortalLen - 3, PortalLen + 1.5, -5, w + 5, 0, 34);
            s.Box(dark, PortalLen - 2, PortalLen + 2.2, 2, w - 2, 0, 27);
            s.Box(frame, PortalLen - 3, PortalLen + 2.6, -7, w + 7, 34, 38);
            s.Sphere(lamp, PortalLen + 2.6, 8, 30, 1.6); s.Sphere(lamp, PortalLen + 2.6, w - 8, 30, 1.6);
            // trees on the hill
            s.Frustum(RMat.Of(Ramp.Wood), 'z', 30, 10, 38, 6, 1.6, 1.2, 5); s.Sphere(RMat.Leaf(Ramp.Leaf), 30, 10, 50, 9);
            s.Frustum(RMat.Of(Ramp.Wood), 'z', 62, w - 8, 38, 5, 1.6, 1.2, 5); s.Sphere(RMat.Leaf(Ramp.Pine), 62, w - 8, 48, 8);
            return s.Render(true);
        }

        /// <summary>Puts the tunnel mouths at both ends of every street with cars.</summary>
        static void AddEdges(List<Item> items, Iso g, AnimFrame f)
        {
            int pw = CityMap.IMax, mw = CityMap.IMin - 5;
            for (int k = -4; k <= CityMap.CoastK; k++)
            {
                if (!CityMap.IsCarLine(0, k)) continue;
                double jy = k * City.P;
                bool wide = k == CityFlow.AvenueK;
                if (wide) jy = CityFlow.AvenueJ0;
                Portal(items, g, wide ? "portalWw" : "portalW", 0, mw, jy, mw + 5 + jy + (wide ? 2.0 : 1.0) - 0.3, wide);
                Portal(items, g, wide ? "portalEw" : "portalE", 2, pw, jy, pw + jy + (wide ? 2.0 : 1.0) + 3.0, wide);
            }
            for (int m = -1; m <= CityMap.BiMax; m++)
            {
                if (!CityMap.IsCarLine(1, m)) continue;
                double ix = m * City.P;
                Portal(items, g, "portalN", 1, ix, CityMap.JMin - 5, ix + 1.0 + CityMap.JMin - 0.3, false);
            }
        }

        static void Portal(List<Item> items, Iso g, string key, int orient, double i, double j, double sortKey, bool wide)
        {
            int sx0 = g.X(i, j), sy0 = g.Y(i, j, 0);
            if (!OnScreen(sx0 - 130, sy0 - 80, 330, 220)) return;
            int o = orient;
            Sprite sp = GetSprite(key, delegate { return MakePortal(o, wide); });
            if (sp == null) return;
            items.Add(new Item(sortKey, delegate(Px p) { p.G.DrawImageUnscaled(sp.Bmp, sx0 - sp.Ax, sy0 - sp.Ay); }));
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

        // ---------- the clouds ----------

        /// <summary>Clouds drift round the edge of the map and soften it: white puffs, a darker underside, moving slowly along the edge.</summary>
        static void DrawClouds(Px p, Iso g, long ms)
        {
            double t = ms / 1000.0;
            int sides = 4;
            for (int side = 0; side < sides; side++)
            {
                double lo = side < 2 ? CityMap.JMin : CityMap.IMin, hi = side < 2 ? CityMap.JMax : CityMap.IMax, len = hi - lo;
                for (int k = 0; k < 26; k++)
                {
                    int h = City.Hash(side, k, 301);
                    double along = lo + (((h % 1000) / 1000.0) * len + t * (0.12 + (h >> 10) % 5 * 0.03)) % len;
                    double off = -1.0 + ((h >> 4) % 70) / 10.0;                                         // from a little inside the map to a few tiles outside
                    double bi, bj;
                    if (side == 0) { bi = CityMap.IMin - off; bj = along; }
                    else if (side == 1) { bi = CityMap.IMax + off; bj = along; }
                    else if (side == 2) { bi = along; bj = CityMap.JMin - off; }
                    else { bi = along; bj = CityMap.JMax + off; }
                    int sx = g.X(bi, bj), sy = g.Y(bi, bj, 6 + (h >> 8) % 16);
                    int w = 40 + (h >> 12) % 40;
                    if (!OnScreen(sx - w, sy - w / 3, w * 2, w)) continue;
                    int a = off < 0.5 ? 120 : 190;
                    p.RA(sx - w / 2, sy + w / 8, w, w / 3, Pal.Shift(0xAFC3DA), a / 2);
                    p.E(sx - w / 2 - 2, sy - w / 8, w + 4, w / 2 + 2, Pal.Shift(0xFFFFFF));
                    p.E(sx - w / 3, sy - w / 4, w * 2 / 3, w / 2, Pal.Shift(0xF4F9FE));
                    p.E(sx - 4, sy - w / 6, w / 2, w / 2 - 2, Pal.Shift(0xFFFFFF));
                }
            }
        }
    }
}
