// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Drawing;

namespace ClaudeTogether
{
    // The follow camera in the street, and the mark over the one who is followed.
    static partial class WorldArt
    {
        static double followX, followY;
        const double FollowRate = 3.2;                 // how quickly the view slides to the person (a fraction of the way a second)

        /// <summary>
        /// Slides the view of the street so that the point of the map is in its middle (the zoom stays). The first time (or when the map has been dragged or reset
        /// since) it keeps where the map is and slides from there.
        /// </summary>
        public static void FollowPoint(double i, double j, double seconds)
        {
            int x0, y0, w, h;
            ViewOf(out x0, out y0, out w, out h);
            double aimX = (i - j) * Iso.HW - (x0 + w / 2.0 - CamX), aimY = (i + j) * Iso.HH - (y0 + h / 2.0 - CamY);
            if (Math.Abs(followX - PanX) > 1.5) followX = PanX;
            if (Math.Abs(followY - PanY) > 1.5) followY = PanY;
            followX = FollowCam.Smooth(followX, aimX, seconds, FollowRate);
            followY = FollowCam.Smooth(followY, aimY, seconds, FollowRate);
            int nx = (int)Math.Round(followX), ny = (int)Math.Round(followY);
            if (nx == PanX && ny == PanY) return;
            PanX = nx; PanY = ny;
            ClampPan();
            followX = PanX; followY = PanY;
        }

        /// <summary>
        /// A small gold arrow that bobs over somebody the camera follows: <paramref name="tipY"/> is the point of the arrow.
        /// </summary>
        public static void FollowMark(Px p, int cx, int tipY, long ms)
        {
            int bob = (ms / 300) % 2 == 0 ? 0 : 1, y = tipY - 5 + bob;
            int edge = 0x2A1C08, fill = 0xFFC83C;
            p.R(cx - 3, y, 7, 1, edge); p.R(cx - 2, y + 1, 5, 1, edge); p.R(cx - 1, y + 2, 3, 1, edge); p.R(cx, y + 3, 1, 1, edge);
            p.R(cx - 2, y + 1, 5, 1, fill); p.R(cx - 1, y + 2, 3, 1, fill); p.R(cx, y + 3, 1, 1, fill);
            p.R(cx - 3, y, 7, 1, fill); p.R(cx - 3, y - 1, 7, 1, edge); p.P(cx - 4, y, edge); p.P(cx + 4, y, edge);
            p.R(cx - 2, y, 5, 1, fill);
        }
    }
}
