// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The edge of the map: mountains outside it, tunnels through which the cars come in and go out, and the bridges over the river.
    static partial class WorldArt
    {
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

        // ---------- the tunnels at the east edge ----------

        /// <summary>
        /// The head of a tunnel at the east edge, seen from outside: a concrete hood over the road that reaches out of the map, a raised rim with warning stripes where the road goes in,
        /// ribs over the roof and a lamp. Its origin is on the edge of the map, in the middle of the street.
        /// </summary>
        static Sprite MakeEastPortal(double widthTiles, bool forCars)
        {
            RayScene s = new RayScene();
            double hv = widthTiles * Iso.HW / 2 + (forCars ? 6 : 3), d = TerrainModel.PortalDepth * Iso.HW, h = forCars ? 27 : 20;
            RMat wall = RMat.Of(Ramp.Concrete), trim = RMat.Of(Ramp.Concrete, 1), dark = RMat.Of(Ramp.Dark, 1), warn = RMat.Of(Ramp.Yellow), steel = RMat.Of(Ramp.Steel);
            s.Shadow(d / 2, 0, d / 2 + 3, hv + 3);
            s.Box(wall, 0, d, -hv, hv, 0, h);                                                    // the hood
            s.Box(trim, 0, d + 1.5, hv - 1.0, hv + 1.5, 0, 4); s.Box(trim, 0, d + 1.5, -hv - 1.5, -hv + 1.0, 0, 4);       // its footings
            for (double u = 9; u < d; u += 9) s.Box(trim, u - 1.0, u + 1.0, -hv - 0.6, hv + 0.6, h, h + 1.6);              // ribs over the roof
            s.Box(wall, -2, 3, -hv - 2, hv + 2, 0, h + 7);                                       // the rim where the road goes in
            s.Box(trim, -2.6, 3.6, -hv - 2.6, hv + 2.6, h + 7, h + 9);
            for (double v = -hv - 1; v < hv; v += 8) { s.Box(warn, 3, 3.8, v, Math.Min(hv + 2, v + 4), h + 1, h + 6); s.Box(dark, 3, 3.8, v + 4, Math.Min(hv + 2, v + 8), h + 1, h + 6); }
            for (double z = 2; z < h; z += 8) { s.Box(warn, -1.4, 2.4, hv + 2, hv + 2.8, z, z + 4); s.Box(dark, -1.4, 2.4, hv + 2, hv + 2.8, z + 4, Math.Min(h, z + 8)); }
            s.Box(dark, d * 0.35, d * 0.75, hv, hv + 0.5, h * 0.35, h * 0.65);                  // a service door in the side
            s.Box(steel, d - 6, d - 4, -2, 2, h, h + 6);                                         // a vent
            s.Sphere(RMat.Lamp(Pal.Night ? Pal.WarmLight : 0xF4EEDC), 0.5, hv + 2.6, h + 3, 1.6);
            return s.Render(true);
        }

        static void AddEastPortals(List<Item> items, Iso g)
        {
            foreach (TunnelMouth m in MapGenerator.Current.Terrain.Mouths)
            {
                if (m.Edge != 2) continue;
                double jm = (m.A0 + m.A1) / 2, wd = m.Kind == 2 ? m.A1 - m.A0 : 1.0;
                int ox = g.X(CityMap.IMax, jm), oy = g.Y(CityMap.IMax, jm, 0);
                if (!OnScreen(ox - 110, oy - 70, 220, 130)) continue;
                bool cars = m.Kind == 2;
                Sprite sp = GetSprite("eportal" + wd.ToString("0.#") + (cars ? "c" : "w"), delegate { return MakeEastPortal(wd, cars); });
                if (sp == null) continue;
                int sx = ox - sp.Ax, sy = oy - sp.Ay;
                double half = wd / 2 + (cars ? 0.35 : 0.2);
                items.Add(Mk(ItemKind.Building, new Box3(CityMap.IMax + 0.001, CityMap.IMax + TerrainModel.PortalDepth, jm - half, jm + half, 0, cars ? 36 : 29), sx, sy, sx + sp.Bmp.Width, sy + sp.Bmp.Height,
                    delegate(Px p) { p.G.DrawImageUnscaled(sp.Bmp, sx, sy); }));
            }
        }

        // ---------- the edge of the map ----------

        /// <summary>True when a thing reaches beyond the edge of the map: only then is its picture cut (cars come out of the tunnels, nobody stands on the rock outside).</summary>
        static bool CrossesEdge(Box3 b) { return b.I0 < CityMap.IMin || b.I1 > CityMap.IMax || b.J0 < CityMap.JMin || b.J1 > CityMap.JMax; }

        /// <summary>The part of a box that lies inside the map: what the thing is sorted by, so that whatever stands at the edge (a tunnel head, the hill in the east) is in front of it.</summary>
        static Box3 InMap(Box3 b)
        {
            return new Box3(Math.Min(Math.Max(b.I0, CityMap.IMin), CityMap.IMax), Math.Min(Math.Max(b.I1, CityMap.IMin), CityMap.IMax), Math.Max(b.J0, CityMap.JMin), Math.Max(b.J1, CityMap.JMin), b.Z0, b.Z1);
        }

        /// <summary>
        /// Cuts the drawing of a thing that crosses the edge of the map: what stays is the picture of the part of its box that lies inside the map (the box is made a little wider and
        /// taller on the sides that stay inside, so wheels and mirrors are not shaved). The cut is made in space, not on the ground: the roof of a car near the edge is not lost.
        /// False when nothing of it is inside the map.
        /// </summary>
        static bool ClipToMap(Px p, Iso g, Box3 b)
        {
            if (b.I1 <= CityMap.IMin || b.I0 >= CityMap.IMax || b.J1 <= CityMap.JMin || b.J0 >= CityMap.JMax) return false;       // all of it is outside
            const double m = 0.7;
            double i0 = b.I0 < CityMap.IMin ? CityMap.IMin : b.I0 - m, i1 = b.I1 > CityMap.IMax ? CityMap.IMax : b.I1 + m;
            double j0 = b.J0 < CityMap.JMin ? CityMap.JMin : b.J0 - m, j1 = b.J1 > CityMap.JMax ? CityMap.JMax : b.J1 + m;
            double z0 = b.Z0 - 8, z1 = b.Z1 + 12;
            // the outline of a box in this view: the far corner on top, then round by the right and the near corner at the bottom to the left
            using (System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                path.AddPolygon(new[] { g.Pt(i0, j0, z1), g.Pt(i1, j0, z1), g.Pt(i1, j0, z0), g.Pt(i1, j1, z0), g.Pt(i0, j1, z0), g.Pt(i0, j1, z1) });
                p.G.SetClip(path, System.Drawing.Drawing2D.CombineMode.Intersect);
            }
            return true;
        }
    }
}
