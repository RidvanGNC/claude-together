// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The mosque inside: the carpet with a line for every row, the porch of stone, the tiled niche, the coloured windows, the painted panels and band (geometric and
    // flowing ornament only, no letters), and what is drawn anew in every picture (the furniture is in WorldArt.MosqueThings.cs).
    static partial class WorldArt
    {
        sealed class MosqueStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return Ramp.White; }
            public override Ramp Panel(Interior r) { return Ramp.Sea; }
            public override Ramp Rail(Interior r) { return Ramp.Sand; }
            public override void Floor(Iso g, Interior r) { MosqueFloor(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { MosqueWallThing(g, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { MosqueLive(p, g, life, f); }
            public override bool Moving(List<Item> items, Iso g, InteriorLife life, RoomThing t, Box3 box, AnimFrame f) { return MosqueThingItem(items, g, (MosqueLife)life, t, box, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeMosqueThing(t); }
            public override int Look(RoomPerson q) { return 0; }
            public override bool Figure(Px p, RoomPerson who, int fx, int fy, Facing face, int step, long ms)
            {
                FloorNpc.DrawWorshipper(p, who.Style, who.Role == InteriorLife.GuestRole ? MosqueLife.Man : who.Role, fx, fy, face, step, who.Walking ? Posture.None : (Posture)who.Posture, who.Socks, ms);
                return true;
            }
            public override void Held(Px p, RoomPerson who, int fx, int fy, Facing face) { }
        }

        // ---------- the floor ----------

        static void MosqueFloor(Iso g, Interior r)
        {
            const double end = 10.1;
            g.Top(0, 0, 0, r.W, end, C(Ramp.Red, 1));
            for (double j = 0.4; j < end - 0.1; j += 0.55) for (double i = 0.35; i < r.W - 0.2; i += 0.55) g.P.P(g.X(i, j), g.Y(i, j, 0), C(Ramp.Red, ((int)(i * 2) + (int)(j * 2)) % 2 == 0 ? 2 : 0));
            // a gold line before every row, and a small arch pointing the way for every place
            foreach (double j in MosqueInterior.RowJ)
            {
                double front = j - 0.45;
                g.Top(0, front, 0, r.W, 0.07, C(Ramp.Yellow, 1));
                for (int k = -10; k <= 10; k++)
                {
                    double i = MosqueInterior.MihrabI + k * 0.75;
                    if (i < 0.4 || i > r.W - 0.4) continue;
                    int col = C(Ramp.Red, 2);
                    Point a = g.Pt(i - 0.28, j + 0.35, 0), b = g.Pt(i - 0.28, j - 0.12, 0), top = g.Pt(i, j - 0.34, 0), c = g.Pt(i + 0.28, j - 0.12, 0), d = g.Pt(i + 0.28, j + 0.35, 0);
                    g.Line(a.X, a.Y, b.X, b.Y, col, 1); g.Line(b.X, b.Y, top.X, top.Y, col, 1); g.Line(top.X, top.Y, c.X, c.Y, col, 1); g.Line(c.X, c.Y, d.X, d.Y, col, 1);
                }
            }
            // the border of the carpet
            g.Top(0, 0, 0, r.W, 0.16, C(Ramp.Yellow, 0)); g.Top(0, 0, 0, 0.16, end, C(Ramp.Yellow, 0)); g.Top(0, end - 0.2, 0, r.W, 0.14, C(Ramp.Yellow, 1)); g.Top(r.W - 0.16, 0, 0, 0.16, end, C(Ramp.Yellow, 0));
            // the porch: stone slabs, a green mat at the way in and a runner up to the carpet
            Squares(g, 0, end, r.W, r.D - end, 0.8, C(Ramp.Stone, 3), C(Ramp.Stone, 2), C(Ramp.Stone, 1));
            g.Top(7.0, end, 0, 2.0, r.D - end - 0.9, C(Ramp.Green, 0)); g.Top(7.15, end, 0, 1.7, r.D - end - 1.0, C(Ramp.Green, 1));
            g.Top(r.DoorFrom, r.D - 0.85, 0, r.DoorTo - r.DoorFrom, 0.85, C(Ramp.Green, 0));
            g.Top(r.DoorFrom + 0.15, r.D - 0.72, 0, r.DoorTo - r.DoorFrom - 0.3, 0.6, C(Ramp.Green, 1));
        }

        // ---------- the far walls ----------

        // a point of a far wall: s along it, z up
        static Point OnFar(Iso g, WallThing w, double s, double z) { return w.North ? g.Pt(s, 0, z) : g.Pt(0, s, z); }

        // a round shape on a far wall, its radius in pixels
        static Point[] Round(Iso g, WallThing w, double s, double z, double radius)
        {
            Point[] pts = new Point[20];
            for (int k = 0; k < pts.Length; k++) { double t = k * Math.PI * 2 / pts.Length; pts[k] = OnFar(g, w, s + Math.Cos(t) * radius / 24.0, z + Math.Sin(t) * radius); }
            return pts;
        }

        static void MosqueWallThing(Iso g, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            double mid = (w.A + w.B) / 2;
            switch (w.Kind)
            {
                case MosqueThing.Mihrab:                                       // the niche: a frame of tiles, a deep arch with stepped corbels, a lamp hanging in it
                    {
                        quad(w.A - 0.1, w.B + 0.1, 0, w.Z1 + 1, C(Ramp.Yellow, 1));
                        quad(w.A, w.B, 0, w.Z1, C(Ramp.Sea, 1));
                        int n = 0;
                        for (double z = 3; z < w.Z1 - 2; z += 4.2) for (double s = w.A + 0.12; s < w.B - 0.05; s += 0.22, n++)
                        {
                            Point at = OnFar(g, w, s, z + (n % 2));
                            g.P.R(at.X, at.Y - 1, 2, 2, C(n % 3 == 0 ? Ramp.White : (n % 3 == 1 ? Ramp.Blue : Ramp.Sea), n % 3 == 2 ? 3 : 2));
                        }
                        g.Poly(C(Ramp.Yellow, 2), Arch(g, w, w.A + 0.36, w.B - 0.36, 0, 24, 35.5));
                        g.Poly(C(Ramp.Sea, 0), Arch(g, w, w.A + 0.44, w.B - 0.44, 0, 23.5, 34));
                        g.Poly(C(Ramp.Blue, 0), Arch(g, w, w.A + 0.6, w.B - 0.6, 0, 20, 28));
                        for (int k = 0; k < 4; k++) for (int side = -1; side <= 1; side += 2) quad(mid + side * (0.5 - k * 0.12) - 0.05, mid + side * (0.5 - k * 0.12) + 0.05, 23 + k * 2.4, 25.4 + k * 2.4, C(Ramp.Cream, 2));
                        Point hang = OnFar(g, w, mid, 33), lamp = OnFar(g, w, mid, 17);
                        g.Line(hang.X, hang.Y, lamp.X, lamp.Y, C(Ramp.Yellow, 1), 1);
                        g.P.R(lamp.X - 2, lamp.Y, 5, 3, C(Ramp.Yellow, 3)); g.P.R(lamp.X - 1, lamp.Y + 3, 3, 1, C(Ramp.Yellow, 1));
                        quad(mid - 0.32, mid + 0.32, 0, 2, C(Ramp.Yellow, 1));
                        break;
                    }
                case MosqueThing.Window:                                       // a coloured window: the stone frame; the glass is drawn every picture
                    g.Poly(C(Ramp.Stone, 3), Arch(g, w, w.A - 0.1, w.B + 0.1, w.Z0 - 1.5, w.Z1 - 7, w.Z1 + 1.5));
                    quad(w.A - 0.16, w.B + 0.16, w.Z0 - 3, w.Z0 - 1.5, C(Ramp.Stone, 2));
                    break;
                case MosqueThing.HighWindow:
                    g.Poly(C(Ramp.Stone, 3), Arch(g, w, w.A - 0.07, w.B + 0.07, w.Z0 - 1, w.Z1 - 4, w.Z1 + 1));
                    break;
                case MosqueThing.Medallion:                                    // a round panel: gold rings round a rosette of flowing strokes
                    {
                        double z = (w.Z0 + w.Z1) / 2, radius = (w.Z1 - w.Z0) / 2;
                        g.Poly(C(Ramp.Yellow, 1), Round(g, w, mid, z, radius));
                        g.Poly(C(Ramp.Pine, 0), Round(g, w, mid, z, radius - 1.6));
                        for (int k = 0; k < 150; k++)
                        {
                            double t = k * Math.PI * 2 / 150, rose = (radius - 3.2) * (0.55 + 0.45 * Math.Cos(8 * t)), inner = (radius - 3.2) * 0.4 * (1 + 0.35 * Math.Sin(5 * t));
                            Point a = OnFar(g, w, mid + Math.Cos(t) * rose / 24.0, z + Math.Sin(t) * rose), b = OnFar(g, w, mid + Math.Cos(t) * inner / 24.0, z + Math.Sin(t) * inner);
                            g.P.P(a.X, a.Y, C(Ramp.Yellow, 3)); g.P.P(b.X, b.Y, C(Ramp.Yellow, 2));
                        }
                        Point o = OnFar(g, w, mid, z);
                        g.P.R(o.X - 1, o.Y - 1, 2, 2, C(Ramp.Yellow, 3));
                        break;
                    }
                case MosqueThing.Band:                                         // a painted band under the ceiling: diamonds and dots
                    {
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Pine, 0));
                        quad(w.A, w.B, w.Z1 - 0.6, w.Z1, C(Ramp.Yellow, 1)); quad(w.A, w.B, w.Z0, w.Z0 + 0.6, C(Ramp.Yellow, 1));
                        double z = (w.Z0 + w.Z1) / 2;
                        for (double s = w.A + 0.25; s < w.B - 0.2; s += 0.5)
                        {
                            g.Poly(C(Ramp.Yellow, 2), OnFar(g, w, s - 0.1, z), OnFar(g, w, s, z + 1.6), OnFar(g, w, s + 0.1, z), OnFar(g, w, s, z - 1.6));
                            Point dot = OnFar(g, w, s + 0.25, z);
                            g.P.P(dot.X, dot.Y, C(Ramp.Red, 3));
                        }
                        break;
                    }
            }
        }

        static readonly Ramp[] Panes = { Ramp.Blue, Ramp.Red, Ramp.Yellow, Ramp.Green, Ramp.Sea };

        /// <summary>The coloured glass lit by the day (dim by night) and the colours it throws on the carpet.</summary>
        static void MosqueLive(Px p, Iso g, InteriorLife life, AnimFrame f)
        {
            double hour = f.Hour;
            bool night = hour < 6 || hour >= 19.5;
            int index = 0;
            foreach (WallThing w in life.Room.Walls)
            {
                bool high = w.Kind == MosqueThing.HighWindow;
                if (w.Kind != MosqueThing.Window && !high) continue;
                index++;
                double spring = w.Z1 - (high ? 4 : 7);
                g.Poly(night ? 0x18203C : 0xEAF4FA, Arch(g, w, w.A, w.B, w.Z0, spring, w.Z1));
                int cols = high ? 2 : 4, rows = high ? 2 : 5;
                double cw = (w.B - w.A) / cols, rh = (spring - w.Z0) / rows;
                for (int c = 0; c < cols; c++)
                    for (int rr = 0; rr < rows; rr++)
                    {
                        Ramp colour = Panes[City.Hash(index * 7 + c, rr, 341) % Panes.Length];
                        int tone = night ? 0 : 2 + City.Hash(index, c + rr * 5, 342) % 2;
                        int rgb = night ? Pal.Light(C(colour, 0), -0.45) : C(colour, tone);
                        g.Poly(rgb, WallQuad(g, w.North, w.A + c * cw + 0.03, w.A + (c + 1) * cw - 0.03, w.Z0 + rr * rh + 0.5, w.Z0 + (rr + 1) * rh - 0.5));
                    }
                // the rose in the arch
                Point o = OnFar(g, w, (w.A + w.B) / 2, spring + (w.Z1 - spring) * 0.4);
                p.R(o.X - 1, o.Y - 1, 3, 3, night ? 0x242C4C : C(Ramp.Yellow, 3));
                if (night || high) continue;
                for (int c = 0; c < 3; c++)
                {
                    Ramp colour = Panes[(index + c * 2) % Panes.Length];
                    double a = w.A + c * (w.B - w.A) / 3, b = a + (w.B - w.A) / 3;
                    if (w.North) Glaze(p.G, C(colour, 3), 40, g.Pt(a + 0.2, 0.6, 0), g.Pt(b + 0.2, 0.6, 0), g.Pt(b + 0.75, 2.0, 0), g.Pt(a + 0.75, 2.0, 0));
                    else if (w.Z0 < 20) Glaze(p.G, C(colour, 3), 40, g.Pt(0.6, a + 0.2, 0), g.Pt(0.6, b + 0.2, 0), g.Pt(2.0, b + 0.5, 0), g.Pt(2.0, a + 0.5, 0));
                }
            }
        }

        // ---------- the things that are drawn every picture ----------

        /// <summary>The shoes on the racks (a pair for everybody who has taken them off) and the light of the ring of lamps.</summary>
        static bool MosqueThingItem(List<Item> items, Iso g, MosqueLife mosque, RoomThing t, Box3 box, AnimFrame f)
        {
            if (t.Kind != MosqueThing.ShoeRack && t.Kind != MosqueThing.Chandelier && t.Kind != MosqueThing.Gallery) return false;
            RoomThing tt = t;
            Sprite s = RoomSprite("mosq" + t.Kind + "_" + t.Seed, delegate { return MakeMosqueThing(tt); });
            int sx = g.X(t.I0, t.J0) - s.Ax, sy = g.Y(t.I0, t.J0, 0) - s.Ay;
            bool lit = f.Level < 0.75;
            if (t.Kind == MosqueThing.Gallery)
            {
                // sorted as a block down to the floor and short of its posts, so those in the rows beside it never come between it and those on it
                items.Add(Mk(ItemKind.Prop, new Box3(t.I0, 2.1, t.J0, t.J1, 0, t.Z1), sx, sy, sx + s.Bmp.Width, sy + s.Bmp.Height, delegate(Px p) { p.G.DrawImageUnscaled(s.Bmp, sx, sy); }));
                return true;
            }
            // the ring of lamps hangs above everybody: it is drawn after them
            items.Add(Mk(t.Kind == MosqueThing.Chandelier ? ItemKind.Glow : ItemKind.Prop, box, sx - 30, sy - 16, sx + s.Bmp.Width + 30, sy + s.Bmp.Height + 30, delegate(Px p)
            {
                p.G.DrawImageUnscaled(s.Bmp, sx, sy);
                if (tt.Kind == MosqueThing.Chandelier)
                {
                    double ci = tt.CI, cj = tt.CJ;
                    for (int k = 0; k < 14; k++)
                    {
                        double a = k * Math.PI / 7;
                        int x = g.X(ci + Math.Cos(a) * 1.85, cj + Math.Sin(a) * 1.45), y = g.Y(ci + Math.Cos(a) * 1.85, cj + Math.Sin(a) * 1.45, 40.6);
                        if (lit) LampGlow(p.G, x, y + 1, 9, 110);
                        p.R(x - 1, y - 1, 2, 3, (f.Ms / 300 + k) % 9 == 0 ? 0xFFFFF0 : 0xFFE9A0);
                    }
                    if (lit) Glaze(p.G, 0xFFE0A0, 12, g.Pt(ci - 3.4, cj - 3, 0), g.Pt(ci + 3.4, cj - 3, 0), g.Pt(ci + 3.4, cj + 3, 0), g.Pt(ci - 3.4, cj + 3, 0));
                    return;
                }
                // the pairs on the two shelves of this rack
                int pairs = 0;
                foreach (RoomPerson q in mosque.People) if (q.Socks && q.Role != MosqueLife.Imam && q.Role != MosqueLife.Caller) pairs++;
                bool alongI = tt.I1 - tt.I0 > tt.J1 - tt.J0;
                double length = alongI ? tt.I1 - tt.I0 : tt.J1 - tt.J0;
                int fits = (int)(length / 0.36), shown = 0;
                for (int n = tt.Seed; n < pairs && shown < fits * 2; n += 3, shown++)                 // the racks fill in turn
                {
                    double along = 0.2 + (shown / 2) * 0.36 + City.Hash(shown, tt.Seed, 343) % 3 * 0.02, z = shown % 2 == 0 ? 12.2 : 6.4;
                    double i = alongI ? tt.I0 + along : tt.CI, j = alongI ? tt.CJ : tt.J0 + along;
                    int colour = C(new[] { Ramp.Dark, Ramp.Wood, Ramp.Slate, Ramp.Dark, Ramp.Terra, Ramp.White }[City.Hash(n, 7, 344) % 6], 1);
                    int x = g.X(i, j), y = g.Y(i, j, z);
                    p.R(x - 3, y - 2, 3, 2, colour); p.R(x + 1, y, 3, 2, colour);
                }
            }));
            return true;
        }
    }
}
