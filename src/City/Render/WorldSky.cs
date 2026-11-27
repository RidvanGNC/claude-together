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

        // ---------- the portals of the tunnels at the north and west edges ----------

        const double PortalCars = 32, PortalWalk = 22;             // the height of the opening (pixels): the tallest bus passes under it

        /// <summary>
        /// One mouth of a tunnel at the north or the west edge, standing out of the face of the cliff into the map: a rusticated stone pillar on each side of the way, an arch of wedge
        /// stones with a keystone over it, a cornice, a name stone on top and a lantern on each pillar. Along runs along the face, depth out of it (towards the viewer). Rendered as
        /// one picture and cut into three pieces (0 the first pillar, 1 the second, 2 everything above the opening), so each is sorted on its own with the cars between them.
        /// </summary>
        static Sprite[] MakePortal(double halfPx, bool west, bool forCars)
        {
            RayScene s = new RayScene();
            double H = forCars ? PortalCars : PortalWalk, h = halfPx;
            RMat stone = RMat.Of(Ramp.Stone), stone2 = RMat.Of(Ramp.Concrete), pale = RMat.Of(Ramp.Concrete, 1), dark = RMat.Of(Ramp.Dark, 1);
            RMat lamp = Pal.Night ? RMat.Lamp(Pal.WarmLight) : RMat.Of(Ramp.Cream, 1);
            Action<RMat, double, double, double, double, double, double> box = delegate(RMat m, double a0, double a1, double d0, double d1, double z0, double z1)
            {
                if (west) s.Box(m, d0, d1, a0, a1, z0, z1); else s.Box(m, a0, a1, d0, d1, z0, z1);
            };
            for (int side = 0; side < 2; side++)
            {
                s.BeginGroup(side);
                double sg = side == 0 ? -1 : 1;
                Func<double, double, double[]> span = delegate(double near, double far) { return sg < 0 ? new[] { -far, -near } : new[] { near, far }; };
                double[] shaft = span(h, h + 8), foot = span(h - 0.5, h + 9.5);
                box(dark, shaft[0] + 0.4, shaft[1] - 0.4, 0, 5.6, 0, H);                                         // the joints show between the blocks
                for (int n = 0; n * 6 + 5 < H; n++)                                                              // blocks of stone, every other one standing further out
                    box(n % 2 == 0 ? stone : stone2, shaft[0] - (n % 2 == 0 ? 0.6 : 0), shaft[1] + (n % 2 == 0 ? 0.6 : 0), 0, n % 2 == 0 ? 7.6 : 6.4, n * 6 + 5, Math.Min(H - 3, n * 6 + 10.2));
                box(pale, foot[0], foot[1], 0, 9.4, 0, 3); box(stone2, foot[0] + 0.7, foot[1] - 0.7, 0, 8.6, 3, 5);      // the plinth
                box(pale, foot[0], foot[1], 0, 9.4, H - 3, H);                                                    // the capital
                double at = sg * (h + 4);
                box(dark, at - 0.5, at + 0.5, 7.6, 10.2, H - 8, H - 7);                                          // the lantern on its bracket
                if (west) s.Sphere(lamp, 10.4, at, H - 10, 1.8); else s.Sphere(lamp, at, 10.4, H - 10, 1.8);
                box(dark, west ? at - 1.2 : at - 1.2, at + 1.2, 9.2, 11.6, H - 8.2, H - 7.4);
            }
            s.BeginGroup(2);
            // the arch: wedge stones side by side, each starting a little higher towards the middle
            int stones = (int)Math.Max(5, Math.Round(2 * (h + 8) / (forCars ? 7 : 5)));
            if (stones % 2 == 0) stones++;
            double w = 2 * (h + 8) / stones;
            for (int n = 0; n < stones; n++)
            {
                double a0 = -(h + 8) + n * w, a1 = a0 + w, mid = (a0 + a1) / 2, rel = Math.Min(1, Math.Abs(mid) / h);
                double low = H + (forCars ? 4.0 : 3.0) * (1 - rel * rel);
                bool key = n == stones / 2;
                box(dark, a0, a1, 0, 5.4, low, H + 9);
                box(key ? pale : (n % 2 == 0 ? stone : stone2), a0 + 0.35, a1 - 0.35, 0, key ? 9.6 : 7.2, key ? low - 1 : low, key ? H + 12 : H + 9);
            }
            box(pale, -(h + 10), h + 10, 0, 8.8, H + 9, H + 11);                                                  // the cornice
            box(stone2, -(h + 8.5), h + 8.5, 0, 6.6, H + 11, H + 12.5);
            double plate = Math.Min(h * 0.55, 14);
            box(stone, -plate - 1.5, plate + 1.5, 0, 6.0, H + 12.5, H + (forCars ? 19 : 17));                     // the name stone
            box(pale, -plate - 2.3, plate + 2.3, 0, 6.8, H + (forCars ? 19 : 17), H + (forCars ? 20.5 : 18.5));
            box(forCars ? RMat.Of(Ramp.Blue) : RMat.Of(Ramp.Green), -plate + 1, plate - 1, 6.0, 6.6, H + 13.8, H + (forCars ? 17.6 : 15.8));
            foreach (double sg in new[] { -1.0, 1.0 })                                                            // a ball of stone at each end of the cornice
                if (west) s.Sphere(pale, 4, sg * (h + 7), H + 14, 2.4); else s.Sphere(pale, sg * (h + 7), 4, H + 14, 2.4);
            return s.RenderGroups(true, 3);
        }

        static void AddPortals(List<Item> items, Iso g)
        {
            foreach (TunnelMouth m in MapGenerator.Current.Terrain.Mouths)
            {
                if (m.Edge == 2) continue;
                bool west = m.Edge == 1, cars = m.Kind == 2;
                double jm = (m.A0 + m.A1) / 2, half = cars ? (m.A1 - m.A0) / 2 : 11.0 / 24;
                double ci = west ? CityMap.IMin : jm, cj = west ? jm : CityMap.JMin;
                int ox = g.X(ci, cj), oy = g.Y(ci, cj, 0), reach = (int)(half * 24) + 30;
                if (!OnScreen(ox - reach * 2, oy - 90, reach * 4, 130)) continue;
                for (int part = 0; part < 3; part++)
                {
                    int pt = part; double hp = half * 24;
                    Sprite sp = GetSprite("portal" + (int)hp + (west ? "w" : "n") + (cars ? "c" : "w") + part, delegate { return MakePortal(hp, west, cars)[pt]; });
                    if (sp == null || sp.Bmp == null) continue;
                    double H = cars ? PortalCars : PortalWalk, e = 1.0 / 24;
                    double a0 = part == 0 ? jm - half - 10 * e : (part == 1 ? jm + half - 0.5 * e : jm - half - 10 * e);
                    double a1 = part == 0 ? jm - half + 0.5 * e : (part == 1 ? jm + half + 10 * e : jm + half + 10 * e);
                    double deep = (part == 2 ? 10 : 12) * e, z0 = part == 2 ? H : 0, z1 = part == 2 ? H + 22 : H;
                    Box3 box = west ? new Box3(CityMap.IMin + 0.001, CityMap.IMin + deep, a0, a1, z0, z1) : new Box3(a0, a1, CityMap.JMin + 0.001, CityMap.JMin + deep, z0, z1);
                    int sx = ox - sp.Ax, sy = oy - sp.Ay;
                    items.Add(Mk(ItemKind.Building, box, sx, sy, sx + sp.Bmp.Width, sy + sp.Bmp.Height, delegate(Px p) { p.G.DrawImageUnscaled(sp.Bmp, sx, sy); }));
                }
            }
        }

        // ---------- the tunnels at the east edge ----------

        /// <summary>
        /// The head of a tunnel at the east edge, seen from outside: a concrete hood over the road that reaches out of the map, a raised rim with warning stripes where the road goes in,
        /// ribs over the roof and a lamp. Its origin is on the edge of the map, in the middle of the street.
        /// </summary>
        static Sprite MakeEastPortal(double widthTiles, bool forCars)
        {
            RayScene s = new RayScene();
            double hv = widthTiles * Iso.HW / 2 + (forCars ? 6 : 3), d = TerrainModel.PortalDepth * Iso.HW, h = forCars ? PortalCars + 3 : PortalWalk + 1;
            RMat wall = RMat.Of(Ramp.Concrete), trim = RMat.Of(Ramp.Concrete, 1), dark = RMat.Of(Ramp.Dark, 1), warn = RMat.Of(Ramp.Yellow), steel = RMat.Of(Ramp.Steel);
            s.Shadow(d / 2, 0, d / 2 + 3, hv + 3);
            s.Box(wall, 0, d, -hv, hv, 0, h);                                                    // the hood
            s.Box(trim, 0, d + 1.5, hv - 1.0, hv + 1.5, 0, 4); s.Box(trim, 0, d + 1.5, -hv - 1.5, -hv + 1.0, 0, 4);       // its footings
            for (double u = 9; u < d; u += 9) s.Box(trim, u - 1.0, u + 1.0, -hv - 0.6, hv + 0.6, h, h + 1.6);              // ribs over the roof
            s.Box(wall, -2, 3, -hv - 2, hv + 2, 0, h + 7);                                       // the rim where the road goes in
            s.Box(trim, -2.6, 3.6, -hv - 2.6, hv + 2.6, h + 7, h + 9);
            for (double v = -hv - 1; v < hv; v += 8) { s.Box(warn, 3, 3.8, v, Math.Min(hv + 2, v + 4), h + 1, h + 6); s.Box(dark, 3, 3.8, v + 4, Math.Min(hv + 2, v + 8), h + 1, h + 6); }
            for (double z = 2; z < h; z += 8) { s.Box(warn, -1.4, 2.4, hv + 2, hv + 2.8, z, z + 4); s.Box(dark, -1.4, 2.4, hv + 2, hv + 2.8, z + 4, Math.Min(h, z + 8)); }
            RMat stone = RMat.Of(Ramp.Stone), pale = RMat.Of(Ramp.Concrete, 1);
            for (int n = 0; n * 6 + 5 < h - 4; n++)                                               // courses of stone along the side
                for (double u = 4 + (n % 2) * 4; u < d - 4; u += 9) s.Box(stone, u, Math.Min(d - 1, u + 7.6), hv, hv + (n % 2 == 0 ? 1.4 : 0.8), n * 6 + 5, n * 6 + 9.6);
            s.Box(pale, 3, d + 1.5, hv - 0.5, hv + 2.2, h - 2.5, h);                              // the cornice along it
            s.Box(pale, d - 3, d + 2.5, hv - 2, hv + 2.8, 0, h + 3);                             // a corner pier at the far end
            s.Sphere(pale, d - 0.2, hv + 0.4, h + 5, 2.2);
            s.Box(dark, d * 0.38, d * 0.68, hv + 1.3, hv + 1.9, 3, h * 0.5);                     // a service door in the side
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
                items.Add(Mk(ItemKind.Building, new Box3(CityMap.IMax + 0.001, CityMap.IMax + TerrainModel.PortalDepth, jm - half, jm + half, 0, cars ? 46 : 34), sx, sy, sx + sp.Bmp.Width, sy + sp.Bmp.Height,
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
