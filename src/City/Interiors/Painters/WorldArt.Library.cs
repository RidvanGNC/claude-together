// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The library inside: its floor and carpets, the arched windows and notices on its far walls, the light and what moves in it (the furniture is in WorldArt.LibraryThings.cs).
    static partial class WorldArt
    {
        sealed class LibraryStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return Ramp.Cream; }
            public override Ramp Panel(Interior r) { return Ramp.Wood; }
            public override Ramp Rail(Interior r) { return Ramp.Wood; }
            public override void Floor(Iso g, Interior r) { LibraryFloor(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { LibraryWallThing(g, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { LibraryLive(p, g, life, f); }
            public override bool Moving(List<Item> items, Iso g, InteriorLife life, RoomThing t, Box3 box, AnimFrame f) { return LibraryThingItem(items, g, (LibraryLife)life, t, box, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeLibraryThing(t); }
            public override int Look(RoomPerson q) { return q.Role == LibraryLife.Librarian ? 5 : (q.Role == LibraryLife.Shelver ? 4 : 0); }
            public override void Held(Px p, RoomPerson who, int fx, int fy, Facing face)
            {
                if (who.Carry == 0) return;
                if (!who.Sitting) { Carried(p, who.Carry, fx, fy, face, who.Style); return; }
                if (who.Spot == null || (who.Spot.Group != "lounge" && who.Spot.Group != "kids")) return;          // at a desk the book lies on it
                if (who.Carry == LibraryLife.Paper)                                     // an open newspaper held up
                {
                    p.R(fx - 7, fy - 9, 14, 7, C(Ramp.White, 3)); p.R(fx, fy - 9, 1, 7, C(Ramp.Stone, 1));
                    for (int k = 0; k < 3; k++) { p.R(fx - 6, fy - 8 + k * 2, 5, 1, C(Ramp.Stone, 0)); p.R(fx + 2, fy - 8 + k * 2, 4, 1, C(Ramp.Stone, 0)); }
                }
                else
                {
                    int dy = who.Kid ? 2 : 0;
                    Ramp cover = new[] { Ramp.Red, Ramp.Blue, Ramp.Green, Ramp.Orange }[(who.Style >> 5) & 3];
                    p.R(fx - 5, fy - 7 + dy, 10, 5, C(cover, 2)); p.R(fx - 4, fy - 7 + dy, 4, 4, C(Ramp.White, 3)); p.R(fx + 1, fy - 7 + dy, 3, 4, C(Ramp.Cream, 3));
                }
            }
        }

        // ---------- the floor ----------

        /// <summary>A parquet of warm boards, a green carpet under the reading tables with its border, a bright rug for the children, one before the armchairs, the mat at the door.</summary>
        static void LibraryFloor(Iso g, Interior r)
        {
            g.Top(0, 0, 0, r.W, r.D, C(Ramp.Wood, 3));
            for (int b = 0; b < r.D * 2; b++)
            {
                double j = b * 0.5;
                for (double i = -(City.Hash(b, 1, 301) % 20) / 10.0; i < r.W; i += 1.9)
                {
                    int tone = City.Hash(b, (int)(i * 10), 302) % 5;
                    double a = Math.Max(0, i), z = Math.Min(r.W, i + 1.9);
                    if (z <= a) continue;
                    if (tone == 0) g.Top(a, j, 0, z - a, 0.5, C(Ramp.Wood, 2));
                    else if (tone == 1) g.Top(a, j, 0, z - a, 0.5, C(Ramp.Sand, 1));
                    g.Line(g.X(a, j), g.Y(a, j, 0), g.X(a, j + 0.5), g.Y(a, j + 0.5, 0), C(Ramp.Wood, 1), 1);
                }
                g.Line(g.X(0, j), g.Y(0, j, 0), g.X(r.W, j), g.Y(r.W, j, 0), C(Ramp.Wood, 1), 1);
            }
            // the reading carpet
            Rug(g, 8.8, 1.3, 7.2, 7.3, Ramp.Pine, Ramp.Yellow);
            Rug(g, 13.4, 11.2, 3.9, 2.4, Ramp.Terra, Ramp.Cream);
            // the children's rug: squares of bright colours
            Ramp[] bright = { Ramp.Red, Ramp.Blue, Ramp.Yellow, Ramp.Leaf, Ramp.Orange };
            for (int b = 0; b < 6; b++)
                for (int a = 0; a < 5; a++)
                    g.Top(0.65 + a * 0.68, 9.2 + b * 0.73, 0, 0.68, 0.73, C(bright[(a * 2 + b) % bright.Length], (a + b) % 2 == 0 ? 2 : 3));
            g.Top(r.DoorFrom, r.D - 0.85, 0, r.DoorTo - r.DoorFrom, 0.85, C(Ramp.Red, 0));
            g.Top(r.DoorFrom + 0.15, r.D - 0.72, 0, r.DoorTo - r.DoorFrom - 0.3, 0.6, C(Ramp.Red, 1));
        }

        static void Rug(Iso g, double i, double j, double w, double d, Ramp ground, Ramp border)
        {
            g.Top(i, j, 0, w, d, C(ground, 0));
            g.Top(i + 0.12, j + 0.12, 0, w - 0.24, d - 0.24, C(border, 1));
            g.Top(i + 0.22, j + 0.22, 0, w - 0.44, d - 0.44, C(ground, 1));
            for (double a = i + 0.55; a < i + w - 0.4; a += 0.6) for (double b = j + 0.55; b < j + d - 0.4; b += 0.6) g.P.P(g.X(a, b), g.Y(a, b, 0), C(ground, 2));
        }

        // ---------- the far walls ----------

        static void LibraryWallThing(Iso g, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            int cols = (int)Math.Round((w.B - w.A) * Iso.HW);
            switch (w.Kind)
            {
                case LibraryThing.Window:                                        // a tall arched window: its stone frame and sill; the view is drawn every picture
                    g.Poly(C(Ramp.Stone, 3), Arch(g, w, w.A - 0.12, w.B + 0.12, w.Z0 - 2, w.Z1 - 9, w.Z1 + 2));
                    quad(w.A - 0.2, w.B + 0.2, w.Z0 - 4, w.Z0 - 2, C(Ramp.Stone, 2));
                    break;
                case LibraryThing.Sign:
                    {
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Yellow, 1));
                        quad(w.A + 0.06, w.B - 0.06, w.Z0 + 1, w.Z1 - 1, C(Ramp.Wood, 0));
                        string text = Loc.T("LIBRARY");
                        OnWall(g, w, text, (cols - PixelFont.Width(text) * 2) / 2, 3, C(Ramp.Yellow, 3), 2);
                        break;
                    }
                case LibraryThing.Clock:
                    quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Wood, 0));
                    quad(w.A + 0.06, w.B - 0.06, w.Z0 + 1.5, w.Z1 - 1.5, C(Ramp.White, 3));
                    break;
                case LibraryThing.Quiet:
                    {
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.White, 3));
                        quad(w.A + 0.05, w.B - 0.05, w.Z0 + 1, w.Z1 - 1, C(Ramp.Blue, 0));
                        string text = Loc.T("QUIET");
                        OnWall(g, w, text, (cols - PixelFont.Width(text)) / 2, 3, C(Ramp.White, 3), 1);
                        break;
                    }
                case LibraryThing.Mural:                                         // the children's painting: sky, a hill, a sun, a tree, balloons
                    {
                        quad(w.A - 0.08, w.B + 0.08, w.Z0 - 1.5, w.Z1 + 1.5, C(Ramp.Wood, 1));
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Glass, 3));
                        quad(w.A, w.B, w.Z0, w.Z0 + 7, C(Ramp.Leaf, 2));
                        quad(w.A + 0.3, w.A + 1.2, w.Z0 + 7, w.Z0 + 10, C(Ramp.Leaf, 2));
                        double s = w.B - 0.55;
                        g.Poly(C(Ramp.Yellow, 3), WallDisc(g, s, w.Z1 - 6, 4));
                        quad(w.A + 0.62, w.A + 0.76, w.Z0 + 8, w.Z0 + 13, C(Ramp.Wood, 0));
                        g.Poly(C(Ramp.Pine, 2), WallDisc(g, w.A + 0.69, w.Z0 + 15, 5));
                        Ramp[] balloon = { Ramp.Red, Ramp.Blue, Ramp.Orange };
                        for (int k = 0; k < 3; k++)
                        {
                            double a = w.A + 1.4 + k * 0.38, z = w.Z0 + 14 + (k % 2) * 4;
                            g.Poly(C(balloon[k], 2), WallDisc(g, a, z, 3.2));
                            g.Line(g.X(0, a), g.Y(0, a, z - 3.2), g.X(0, a + 0.1), g.Y(0, a + 0.1, w.Z0 + 6), C(Ramp.Dark, 2), 1);
                        }
                        OnWall(g, w, "ABC", cols - 16, (int)(w.Z1 - w.Z0) - 7, C(Ramp.White, 3), 1);
                        break;
                    }
            }
        }

        // the outline of an arched opening on a far wall: straight up to the spring, round to the top
        static Point[] Arch(Iso g, WallThing w, double a, double b, double z0, double spring, double top)
        {
            List<Point> pts = new List<Point>();
            Func<double, double, Point> at = delegate(double s, double z) { return w.North ? g.Pt(s, 0, z) : g.Pt(0, s, z); };
            pts.Add(at(a, z0)); pts.Add(at(a, spring));
            for (int k = 1; k < 12; k++)
            {
                double t = k * Math.PI / 12;
                pts.Add(at((a + b) / 2 - Math.Cos(t) * (b - a) / 2, spring + Math.Sin(t) * (top - spring)));
            }
            pts.Add(at(b, spring)); pts.Add(at(b, z0));
            return pts.ToArray();
        }

        // a round shape on the left wall
        static Point[] WallDisc(Iso g, double j, double z, double radius)
        {
            Point[] pts = new Point[12];
            for (int k = 0; k < 12; k++) { double t = k * Math.PI / 6; pts[k] = g.Pt(0, j + Math.Cos(t) * radius / 24.0, z + Math.Sin(t) * radius); }
            return pts;
        }

        /// <summary>The sky and the city through the arched windows, the daylight they throw on the floor, the clock.</summary>
        static void LibraryLive(Px p, Iso g, InteriorLife life, AnimFrame f)
        {
            double hour = f.Hour;
            bool night = hour < 6 || hour >= 19.5, dusk = !night && (hour < 7.5 || hour >= 17.5);
            foreach (WallThing w in life.Room.Walls)
            {
                if (w.Kind == LibraryThing.Clock) { ClockHands(p, g, w, hour); continue; }
                if (w.Kind != LibraryThing.Window) continue;
                double spring = w.Z1 - 9;
                WallThing low = new WallThing(); low.North = w.North; low.A = w.A; low.B = w.B; low.Z0 = w.Z0; low.Z1 = spring;
                g.Poly(night ? 0x1A2448 : (dusk ? 0xF0A060 : 0x8CC8F0), Arch(g, w, w.A, w.B, spring - 1, spring, w.Z1));
                Outlook(g, low, hour);
                double mid = (w.A + w.B) / 2;
                Point foot = w.North ? g.Pt(mid, 0, spring) : g.Pt(0, mid, spring), head = w.North ? g.Pt(mid, 0, w.Z1) : g.Pt(0, mid, w.Z1);
                g.Line(foot.X, foot.Y, head.X, head.Y, C(Ramp.White, 2), 1);
                Point l = w.North ? g.Pt(w.A, 0, spring) : g.Pt(0, w.A, spring), m = w.North ? g.Pt(w.B, 0, spring) : g.Pt(0, w.B, spring);
                g.Line(l.X, l.Y, m.X, m.Y, C(Ramp.White, 2), 1);
                if (night) continue;
                int shine = dusk ? 0xFFC080 : 0xFFF4C8, strength = dusk ? 30 : 38;
                if (w.North) Glaze(p.G, shine, strength, g.Pt(w.A + 0.2, 0.7, 0), g.Pt(w.B + 0.2, 0.7, 0), g.Pt(w.B + 0.85, 2.3, 0), g.Pt(w.A + 0.85, 2.3, 0));
                else Glaze(p.G, shine, strength, g.Pt(0.7, w.A + 0.2, 0), g.Pt(0.7, w.B + 0.2, 0), g.Pt(2.2, w.B + 0.6, 0), g.Pt(2.2, w.A + 0.6, 0));
            }
        }

        // ---------- the things that are drawn every picture ----------

        // a soft round light: a few rings on top of one another
        static void LampGlow(Graphics gr, int x, int y, int radius, int strength)
        {
            for (int k = 3; k >= 1; k--)
            {
                int r = radius * k / 3;
                using (SolidBrush b = new SolidBrush(Color.FromArgb(strength / 3, 0xFF, 0xE0, 0x90))) gr.FillEllipse(b, x - r, y - r / 2, r * 2, r);
            }
        }

        /// <summary>The open books of those who read at a table or a study desk, the glow of the lamps, the stamp at the loan desk, the screens of the catalogue.</summary>
        static bool LibraryThingItem(List<Item> items, Iso g, LibraryLife library, RoomThing t, Box3 box, AnimFrame f)
        {
            if (t.Kind != LibraryThing.Table && t.Kind != LibraryThing.Carrel && t.Kind != LibraryThing.Counter && t.Kind != LibraryThing.FloorLamp) return false;
            RoomThing tt = t;
            Sprite s = RoomSprite("lib" + t.Kind + "_" + t.Seed, delegate { return MakeLibraryThing(tt); });
            int sx = g.X(t.I0, t.J0) - s.Ax, sy = g.Y(t.I0, t.J0, 0) - s.Ay;
            bool lit = f.Level < 0.75;
            items.Add(Mk(ItemKind.Prop, box, sx - 14, sy - 6, sx + s.Bmp.Width + 14, sy + s.Bmp.Height + 6, delegate(Px p)
            {
                p.G.DrawImageUnscaled(s.Bmp, sx, sy);
                if (tt.Kind == LibraryThing.Table || tt.Kind == LibraryThing.Carrel)
                {
                    foreach (RoomPerson q in library.People)
                    {
                        if (!q.Arrived || q.Spot == null || q.Leaving) continue;
                        if (tt.Kind == LibraryThing.Table && q.Spot.Group == "table" && q.I > tt.I0 && q.I < tt.I1 && Math.Abs(q.J - tt.CJ) < 1.0)
                            OpenBook(p, g, q.I, q.J < tt.CJ ? tt.J0 + 0.22 : tt.J1 - 0.22, 11.4, q.Style, f.Ms);
                        else if (tt.Kind == LibraryThing.Carrel && q.Spot.Group == "carrel" && q.J > tt.J0 && q.J < tt.J1)
                            OpenBook(p, g, tt.I0 + 0.32, q.J, 12, q.Style, f.Ms);
                    }
                    if (lit)
                    {
                        if (tt.Kind == LibraryThing.Table) foreach (double di in new[] { 0.65, 1.75 }) LampGlow(p.G, g.X(tt.I0 + di, tt.CJ + 0.1), g.Y(tt.I0 + di, tt.CJ + 0.1, 12), 18, 130);
                        else LampGlow(p.G, g.X(tt.I1 - 0.3, tt.J0 + 0.35), g.Y(tt.I1 - 0.3, tt.J0 + 0.35, 14), 14, 80);
                    }
                }
                else if (tt.Kind == LibraryThing.Counter)
                {
                    foreach (RoomPerson q in library.People)
                    {
                        if (!q.Arrived || q.Spot == null || q.Leaving || q.Spot.Group != "loan") continue;
                        bool down = (f.Ms / 350) % 3 == 0;                                              // the stamp comes down on the card
                        int x = g.X(q.I - 0.1, tt.CJ), y = g.Y(q.I - 0.1, tt.CJ, 14);
                        p.R(x - 4, y, 8, 3, C(Ramp.White, 3));
                        p.R(x - 1, y - (down ? 2 : 6), 3, 3, C(Ramp.Wood, 1)); p.R(x - 2, y - (down ? 0 : 4), 5, 1, C(Ramp.Dark, 1));
                    }
                }
                else if (lit) LampGlow(p.G, g.X(tt.CI, tt.CJ), g.Y(tt.CI, tt.CJ, 22), 30, 100);
            }));
            return true;
        }

        // an open book lying on a desk; now and then a page is turned
        static void OpenBook(Px p, Iso g, double i, double j, double z, int style, long ms)
        {
            Ramp cover = new[] { Ramp.Red, Ramp.Blue, Ramp.Green, Ramp.Orange }[(style >> 5) & 3];
            g.Top(i - 0.24, j - 0.14, z, 0.48, 0.28, C(cover, 1));
            g.Top(i - 0.2, j - 0.11, z + 0.8, 0.19, 0.22, C(Ramp.White, 3));
            g.Top(i + 0.01, j - 0.11, z + 0.8, 0.19, 0.22, C(Ramp.Cream, 3));
            if ((ms / 220 + style) % 23 == 0) g.Poly(C(Ramp.White, 2), g.Pt(i, j - 0.11, z + 1), g.Pt(i + 0.04, j - 0.11, z + 6), g.Pt(i + 0.04, j + 0.11, z + 6), g.Pt(i, j + 0.11, z + 1));
        }
    }
}
