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

    }
}
