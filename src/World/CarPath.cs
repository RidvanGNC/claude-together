// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// A way for a car that leaves its lane: straight pieces joined by rounded corners (quarter circles). Built from the places it passes; a corner
    /// is rounded with a radius of at most half a tile (or the radius given). Pure geometry, tested.
    /// </summary>
    sealed class CarPath
    {
        sealed class Seg
        {
            public bool Arc;
            public double X0, Y0, DX, DY;               // a line: the start and the unit direction
            public double CX, CY, R, A0, Sweep;         // an arc: the centre, the radius, the start angle and the turn (+-pi/2)
            public double Len, From;                    // its length and where it starts along the path
        }

        readonly List<Seg> segs = new List<Seg>();
        public double Total;

        public CarPath(params double[] pts) : this(0.5, pts) { }

        /// <summary>Points as x, y, x, y, ...; every corner is rounded with the radius (smaller when the pieces next to it are short).</summary>
        public CarPath(double radius, double[] pts)
        {
            int n = pts.Length / 2;
            double cx = pts[0], cy = pts[1];                                         // where the current straight piece starts
            for (int k = 1; k < n; k++)
            {
                double px = pts[(k - 1) * 2], py = pts[(k - 1) * 2 + 1], x = pts[k * 2], y = pts[k * 2 + 1];
                double dx = x - px, dy = y - py, len = Math.Sqrt(dx * dx + dy * dy);
                if (len < 1e-9) continue;
                dx /= len; dy /= len;
                double ex = x, ey = y;
                bool corner = false;
                double ndx = 0, ndy = 0, r = 0;
                if (k < n - 1)
                {
                    double qx = pts[(k + 1) * 2] - x, qy = pts[(k + 1) * 2 + 1] - y, ql = Math.Sqrt(qx * qx + qy * qy);
                    if (ql > 1e-9)
                    {
                        ndx = qx / ql; ndy = qy / ql;
                        if (Math.Abs(dx * ndx + dy * ndy) < 0.5)                         // a real turn
                        {
                            corner = true;
                            r = Math.Min(radius, Math.Min(Dist(cx, cy, x, y) - 0.001, ql * 0.5 + 1e-6));
                            r = Math.Max(0.05, Math.Min(r, radius));
                            ex = x - dx * r; ey = y - dy * r;
                        }
                    }
                }
                double l2 = Dist(cx, cy, ex, ey);
                if (l2 > 1e-9) AddLine(cx, cy, dx, dy, l2);
                if (corner)
                {
                    double ox = x + ndx * r, oy = y + ndy * r;                           // where the arc ends
                    double acx = ex + ndx * r, acy = ey + ndy * r;                       // its centre
                    double a0 = Math.Atan2(ey - acy, ex - acx), a1 = Math.Atan2(oy - acy, ox - acx);
                    double sw = a1 - a0;
                    while (sw > Math.PI) sw -= 2 * Math.PI;
                    while (sw < -Math.PI) sw += 2 * Math.PI;
                    Seg s = new Seg(); s.Arc = true; s.CX = acx; s.CY = acy; s.R = r; s.A0 = a0; s.Sweep = sw; s.Len = Math.Abs(sw) * r; s.From = Total;
                    segs.Add(s); Total += s.Len;
                    cx = ox; cy = oy;
                }
                else { cx = x; cy = y; }
            }
        }

        static double Dist(double ax, double ay, double bx, double by) { double dx = bx - ax, dy = by - ay; return Math.Sqrt(dx * dx + dy * dy); }

        void AddLine(double x, double y, double dx, double dy, double len)
        {
            Seg s = new Seg(); s.X0 = x; s.Y0 = y; s.DX = dx; s.DY = dy; s.Len = len; s.From = Total;
            segs.Add(s); Total += len;
        }

        /// <summary>The place at a distance along the path, and the way it looks there (a unit vector).</summary>
        public void At(double s, out double x, out double y, out double hx, out double hy)
        {
            if (segs.Count == 0) { x = y = hx = 0; hy = 1; return; }
            s = Math.Max(0, Math.Min(Total, s));
            Seg sg = segs[segs.Count - 1];
            foreach (Seg q in segs) if (s <= q.From + q.Len + 1e-9) { sg = q; break; }
            double u = Math.Max(0, Math.Min(sg.Len, s - sg.From));
            if (!sg.Arc) { x = sg.X0 + sg.DX * u; y = sg.Y0 + sg.DY * u; hx = sg.DX; hy = sg.DY; return; }
            double a = sg.A0 + sg.Sweep * (u / sg.Len);
            x = sg.CX + Math.Cos(a) * sg.R; y = sg.CY + Math.Sin(a) * sg.R;
            double sgn = sg.Sweep >= 0 ? 1 : -1;
            hx = -Math.Sin(a) * sgn; hy = Math.Cos(a) * sgn;
        }

        /// <summary>Where the path is on a curve (not on a straight piece) at this distance.</summary>
        public bool InArc(double s)
        {
            foreach (Seg q in segs) if (s >= q.From && s <= q.From + q.Len) return q.Arc;
            return false;
        }
    }
}
