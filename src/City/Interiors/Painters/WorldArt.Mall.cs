// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace ClaudeTogether
{
    // The mall inside: the floor of each storey (with the void of the atrium through which the floor below is seen), what hangs on the far walls, and what moves: the
    // fountain, the escalators, the glass lift, the glass of the shops and railings, the games (the furniture is in WorldArt.MallThings.cs).
    static partial class WorldArt
    {
        sealed class MallStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return r.Variant == 3 ? Ramp.Slate : (r.Variant == 1 ? Ramp.White : Ramp.Cream); }
            public override Ramp Panel(Interior r) { return new[] { Ramp.Stone, Ramp.Wood, Ramp.Orange, Ramp.Red }[r.Variant]; }
            public override Ramp Rail(Interior r) { return Ramp.Steel; }
            public override void Floor(Iso g, Interior r) { MallFloorPaint(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { MallWallThing(g, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { MallLive(p, g, (MallFloor)life, f); }
            public override bool Moving(List<Item> items, Iso g, InteriorLife life, RoomThing t, Box3 box, AnimFrame f) { return MallThingItem(items, g, (MallFloor)life, t, box, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeMallThing(r, t); }
            public override int Look(RoomPerson q) { return q.Role == MallFloor.Assistant ? 4 : (q.Role == MallFloor.Cook ? 7 : (q.Role == MallFloor.Clerk ? 6 : 0)); }
        }

        const int Storey = 34;                          // how far below the floor beneath lies in the picture of the void

        // ---------- the floors ----------

        static void MallFloorPaint(Iso g, Interior r)
        {
            switch (r.Variant)
            {
                case 0:
                    Squares(g, 0, 0, r.W, r.D, 1.0, C(Ramp.Cream, 3), C(Ramp.Stone, 3), C(Ramp.Stone, 2));
                    g.Poly(C(Ramp.Stone, 1), CircleOnFloor(g, 10.8, 8.3, 3.3)); g.Poly(C(Ramp.Cream, 2), CircleOnFloor(g, 10.8, 8.3, 3.05)); g.Poly(C(Ramp.Sea, 2), CircleOnFloor(g, 10.8, 8.3, 2.75)); g.Poly(C(Ramp.Cream, 3), CircleOnFloor(g, 10.8, 8.3, 2.55));
                    break;
                case 1:
                    Squares(g, 0, 0, r.W, r.D, 0.9, C(Ramp.Sand, 3), C(Ramp.Sand, 2), C(Ramp.Sand, 1));
                    break;
                case 2:
                    Squares(g, 0, 0, r.W, r.D, 0.8, C(Ramp.Cream, 3), C(Ramp.Terra, 3), C(Ramp.Cream, 1));
                    Squares(g, 18.6, 13.9, 3.4, 4.1, 0.68, C(Ramp.Blue, 3), C(Ramp.Yellow, 3), C(Ramp.White, 2));
                    break;
                default:
                    g.Top(0, 0, 0, r.W, r.D, C(Ramp.Slate, 1));
                    for (int k = 0; k < 360; k++)
                    {
                        double i = City.Hash(k, 1, 391) % 2150 / 100.0 + 0.2, j = City.Hash(k, 2, 391) % 1750 / 100.0 + 0.2;
                        int colour = C(new[] { Ramp.Red, Ramp.Yellow, Ramp.Blue, Ramp.Slate }[k % 4], k % 4 == 3 ? 2 : 1);
                        g.P.P(g.X(i, j), g.Y(i, j, 0), colour); g.P.P(g.X(i, j) + 1, g.Y(i, j, 0), colour);
                    }
                    g.Top(2.2, 1.9, 0, 17.6, 2.0, C(Ramp.Red, 1)); g.Top(2.2, 1.9, 0, 17.6, 0.15, C(Ramp.Yellow, 1)); g.Top(2.2, 3.75, 0, 17.6, 0.15, C(Ramp.Yellow, 1));
                    break;
            }
            if (r.Variant <= 1)
            {
                // the floors of the shops
                for (int k = 0; k < MallInterior.NorthShops; k++) { Ramp c = TradeColour(MallInterior.Trade(r.Variant, true, k)); g.Top(MallInterior.NorthI(k) - 0.1, 0, 0, 4.3, 2.2, C(c, 3)); g.Top(MallInterior.NorthI(k) + 0.5, 0.8, 0, 3.1, 1.1, C(c, 2)); }
                for (int k = 0; k < MallInterior.WestShops; k++) { Ramp c = TradeColour(MallInterior.Trade(r.Variant, false, k)); g.Top(0, MallInterior.WestJ(k) - 0.1, 0, 2.2, 4.3, C(c, 3)); g.Top(0.8, MallInterior.WestJ(k) + 0.5, 0, 1.1, 3.1, C(c, 2)); }
            }
            if (r.Variant == 0) { g.Top(r.DoorFrom, r.D - 0.85, 0, r.DoorTo - r.DoorFrom, 0.85, C(Ramp.Red, 0)); g.Top(r.DoorFrom + 0.15, r.D - 0.72, 0, r.DoorTo - r.DoorFrom - 0.3, 0.6, C(Ramp.Red, 1)); }
            if (r.Variant > 0)
            {
                Well(g, MallInterior.VoidI0, MallInterior.VoidJ0, MallInterior.VoidI1, MallInterior.VoidJ1, r.Variant - 1);
                if (r.Variant == 3) Well(g, MallInterior.EscHigh, 10.85, MallInterior.EscLow - 0.05, 13.35, -1);
            }
        }

        // the opening in a floor: its dark edge and, deep below, the floor beneath with its fountain
        static void Well(Iso g, double i0, double j0, double i1, double j1, int below)
        {
            Point[] mouth = { g.Pt(i0, j0, 0), g.Pt(i1, j0, 0), g.Pt(i1, j1, 0), g.Pt(i0, j1, 0) };
            g.Poly(C(Ramp.Dark, 2), mouth);
            if (below < 0) return;
            GraphicsState keep = g.P.G.Save();
            using (GraphicsPath hole = new GraphicsPath())
            {
                hole.AddPolygon(mouth);
                g.P.G.SetClip(hole, CombineMode.Intersect);
                // the floor below, seen from above
                g.Poly(C(below == 0 ? Ramp.Cream : (below == 1 ? Ramp.Sand : Ramp.Terra), 1), g.Pt(i0 - 1, j0 - 1, -Storey), g.Pt(i1 + 3, j0 - 1, -Storey), g.Pt(i1 + 3, j1 + 3, -Storey), g.Pt(i0 - 1, j1 + 3, -Storey));
                for (double i = i0 - 1; i < i1 + 3; i += 1.0) g.Line(g.X(i, j0 - 1), g.Y(i, j0 - 1, -Storey), g.X(i, j1 + 3), g.Y(i, j1 + 3, -Storey), C(Ramp.Stone, 0), 1);
                for (double j = j0 - 1; j < j1 + 3; j += 1.0) g.Line(g.X(i0 - 1, j), g.Y(i0 - 1, j, -Storey), g.X(i1 + 3, j), g.Y(i1 + 3, j, -Storey), C(Ramp.Stone, 0), 1);
                if (below == 0)
                {
                    Point c = g.Pt(10.8, 8.3, -Storey);
                    using (SolidBrush stone = new SolidBrush(Color.FromArgb(255, 0x9A, 0xA0, 0xAC))) g.P.G.FillEllipse(stone, c.X - 54, c.Y - 27, 108, 54);
                    using (SolidBrush water = new SolidBrush(Color.FromArgb(255, 0x4A, 0x90, 0xC0))) g.P.G.FillEllipse(water, c.X - 47, c.Y - 23, 94, 46);
                    g.P.R(c.X - 3, c.Y - 14, 6, 14, C(Ramp.White, 2));
                }
                // the side of the floor one stands on
                g.Poly(C(Ramp.Slate, 1), g.Pt(i0, j0, 0), g.Pt(i1, j0, 0), g.Pt(i1, j0, -9), g.Pt(i0, j0, -9));
                g.Poly(C(Ramp.Slate, 0), g.Pt(i0, j0, 0), g.Pt(i0, j1, 0), g.Pt(i0, j1, -9), g.Pt(i0, j0, -9));
            }
            g.P.G.Restore(keep);
            g.Line(mouth[0].X, mouth[0].Y, mouth[1].X, mouth[1].Y, C(Ramp.Steel, 0), 1); g.Line(mouth[1].X, mouth[1].Y, mouth[2].X, mouth[2].Y, C(Ramp.Steel, 2), 1);
            g.Line(mouth[2].X, mouth[2].Y, mouth[3].X, mouth[3].Y, C(Ramp.Steel, 2), 1); g.Line(mouth[3].X, mouth[3].Y, mouth[0].X, mouth[0].Y, C(Ramp.Steel, 0), 1);
        }

        // ---------- the far walls ----------

        static void MallWallThing(Iso g, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            int cols = (int)Math.Round((w.B - w.A) * Iso.HW);
            switch (w.Kind)
            {
                case MallThing.Window:
                    quad(w.A - 0.08, w.B + 0.08, w.Z0 - 2, w.Z1 + 2, C(Ramp.White, 2));
                    break;
                case MallThing.HallDoor:                                            // the two leaves of a cinema hall, its number over them
                    {
                        quad(w.A - 0.12, w.B + 0.12, 0, w.Z1 + 1, C(Ramp.Yellow, 0));
                        quad(w.A, w.B, 0, w.Z1 - 1, C(Ramp.Red, 0));
                        double mid = (w.A + w.B) / 2;
                        quad(w.A + 0.08, mid - 0.04, 2, w.Z1 - 4, C(Ramp.Red, 1)); quad(mid + 0.04, w.B - 0.08, 2, w.Z1 - 4, C(Ramp.Red, 1));
                        quad(mid - 0.18, mid - 0.1, 14, 19, C(Ramp.Yellow, 3)); quad(mid + 0.1, mid + 0.18, 14, 19, C(Ramp.Yellow, 3));
                        quad(w.A, w.B, w.Z1 + 2, w.Z1 + 11, 0x14101C);
                        string name = Loc.T("HALL") + " " + (w.Seed + 1);
                        OnWall(g, w, name, (cols - PixelFont.Width(name)) / 2, -9, Pal.NeonYellow, 1);
                        break;
                    }
                case MallThing.Poster:                                              // a film's poster: a night sky or a sunset, a figure, the title as a bar
                    {
                        quad(w.A - 0.08, w.B + 0.08, w.Z0 - 1.5, w.Z1 + 1.5, C(Ramp.Yellow, 2));
                        bool night = w.Seed == 0;
                        quad(w.A, w.B, w.Z0, w.Z1, C(night ? Ramp.Blue : Ramp.Orange, 0));
                        double mid = (w.A + w.B) / 2;
                        g.Poly(C(night ? Ramp.White : Ramp.Yellow, 3), Round(g, w, mid + 0.15, w.Z1 - 7, 3.5));
                        quad(w.A, w.B, w.Z0, w.Z0 + 8, C(night ? Ramp.Dark : Ramp.Red, 1));
                        quad(mid - 0.14, mid + 0.06, w.Z0 + 8, w.Z0 + 15, 0x14101C); g.Poly(0x14101C, Round(g, w, mid - 0.04, w.Z0 + 16.6, 2));
                        quad(w.A + 0.1, w.B - 0.1, w.Z0 + 2.4, w.Z0 + 4.4, C(Ramp.White, 3));
                        break;
                    }
                case MallThing.Menu:
                    {
                        string[] names = { "DONER", "BURGER", "PIZZA", "DESSERT", "POTATOES" };
                        Ramp[] ground = { Ramp.Red, Ramp.Orange, Ramp.Green, Ramp.Slate, Ramp.Wood };
                        quad(w.A, w.B, w.Z0, w.Z1, C(ground[w.Seed], 0));
                        quad(w.A + 0.05, w.B - 0.05, w.Z1 - 9, w.Z1 - 1, C(ground[w.Seed], 2));
                        string title = Loc.T(names[w.Seed]);
                        OnWall(g, w, title, (cols - PixelFont.Width(title)) / 2, 3, C(Ramp.White, 3), 1);
                        for (int k = 0; k < 3; k++)
                        {
                            double z = w.Z0 + 2 + k * 3;
                            quad(w.A + 0.15, w.A + 1.3 + City.Hash(w.Seed, k, 392) % 5 / 10.0, z, z + 1.4, C(Ramp.Cream, 2));
                            quad(w.B - 0.55, w.B - 0.15, z, z + 1.4, C(Ramp.Yellow, 3));
                        }
                        break;
                    }
                case MallThing.Banner:
                    {
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Dark, 1));
                        for (double s = w.A + 0.12; s < w.B - 0.1; s += 0.35) { Point a = OnFar(g, w, s, w.Z1 - 1.4), b = OnFar(g, w, s, w.Z0 + 1.4); g.P.P(a.X, a.Y, Pal.NeonYellow); g.P.P(b.X, b.Y, Pal.NeonYellow); }
                        string text = Loc.T(w.Seed == 0 ? "CINEMA" : "POPCORN");
                        int xs = PixelFont.Width(text) * 2 <= cols - 6 ? 2 : 1;
                        OnWall(g, w, text, (cols - PixelFont.Width(text) * xs) / 2, 4, w.Seed == 0 ? Pal.NeonRed : Pal.NeonYellow, xs);
                        break;
                    }
            }
        }

        static void MallLive(Px p, Iso g, MallFloor floor, AnimFrame f)
        {
            foreach (WallThing w in floor.Room.Walls)
            {
                if (w.Kind == MallThing.Window) Outlook(g, w, f.Hour);
                else if (w.Kind == MallThing.HallDoor && floor.Mall.HallOpen(w.Seed))
                {
                    // the doors stand open: dark inside, the light of the screen
                    double mid = (w.A + w.B) / 2;
                    g.Poly(0x0A0812, WallQuad(g, w.North, mid - 0.45, mid + 0.45, 0, w.Z1 - 4));
                    g.Poly((f.Ms / 240) % 3 == 0 ? 0xB8D0F0 : 0x8CA8D8, WallQuad(g, w.North, mid - 0.2, mid + 0.2, 12, 22));
                }
            }
            if (floor.Level == 0) return;
            // the people of the floor below, seen through the void
            Interior r = floor.Room;
            Point[] mouth = { g.Pt(MallInterior.VoidI0, MallInterior.VoidJ0, 0), g.Pt(MallInterior.VoidI1, MallInterior.VoidJ0, 0), g.Pt(MallInterior.VoidI1, MallInterior.VoidJ1, 0), g.Pt(MallInterior.VoidI0, MallInterior.VoidJ1, 0) };
            GraphicsState keep = p.G.Save();
            using (GraphicsPath hole = new GraphicsPath())
            {
                hole.AddPolygon(mouth);
                p.G.SetClip(hole, CombineMode.Intersect);
                foreach (RoomPerson q in floor.Mall.Floors[floor.Level - 1].People)
                {
                    int x = g.X(q.I, q.J), y = g.Y(q.I, q.J, -Storey);
                    if (!hole.IsVisible(x, y - 4)) continue;
                    int shirt = Pal.Shift(new[] { 0xD97757, 0x4C8DD6, 0x58B97B, 0xB58CF2, 0xE0C060, 0xE0617A, 0x6BB5C9, 0x9AA5B8 }[(q.Style >> 10) % 8]);
                    p.R(x - 2, y - 6, 5, 5, shirt); p.R(x - 1, y - 9, 3, 3, Pal.Shift(0x3A2A20)); p.R(x - 2, y - 1, 5, 1, 0x20222C);
                }
                if (floor.Level == 1)
                    for (int k = 0; k < 14; k++)
                    {
                        double t = (f.Ms / 650.0 + k * 0.137) % 1.0, a = k * Math.PI / 7;
                        Point c = g.Pt(10.8, 8.3, -Storey);
                        p.R(c.X + (int)(Math.Cos(a) * 30 * t), c.Y + (int)(Math.Sin(a) * 15 * t) - 14 - (int)(14 * Math.Sin(Math.PI * t)) + (int)(12 * t), 2, 2, 0xD8F0FF);
                    }
            }
            p.G.Restore(keep);
        }

        // ---------- the things that are drawn every picture ----------

        static bool MallThingItem(List<Item> items, Iso g, MallFloor floor, RoomThing t, Box3 box, AnimFrame f)
        {
            if (t.Kind == MallThing.EscUp || t.Kind == MallThing.EscDown) { Escalator(items, g, t, f); return true; }
            if (t.Kind == MallThing.Lift) { GlassLift(items, g, floor, t, box, f); return true; }
            if (t.Kind == MallThing.Rail || t.Kind == MallThing.ShopGlass)
            {
                bool rail = t.Kind == MallThing.Rail;
                bool alongI = t.I1 - t.I0 > t.J1 - t.J0;
                double from = alongI ? t.I0 : t.J0, to = alongI ? t.I1 : t.J1, across = alongI ? t.CJ : t.CI, high = t.Z1;
                for (double a = from; a < to - 0.01; a += 1.4)
                {
                    double s0 = a, s1 = Math.Min(to, a + 1.4);
                    Box3 piece = alongI ? new Box3(s0, s1, t.J0, t.J1, 0, high) : new Box3(t.I0, t.I1, s0, s1, 0, high);
                    items.Add(MkBox(g, ItemKind.Prop, piece, delegate(Px p)
                    {
                        Func<double, double, Point> at = delegate(double s, double z) { return alongI ? g.Pt(s, across, z) : g.Pt(across, s, z); };
                        Glaze(p.G, C(Ramp.Glass, 3), rail ? 54 : 34, at(s0, high - 1), at(s1, high - 1), at(s1, rail ? 1 : 3), at(s0, rail ? 1 : 3));
                        foreach (double s in new[] { s0, s1 }) g.Line(at(s, 0).X, at(s, 0).Y, at(s, high).X, at(s, high).Y, C(Ramp.Steel, 2), 1);
                        g.Line(at(s0, high).X, at(s0, high).Y, at(s1, high).X, at(s1, high).Y, C(Ramp.Steel, 3), rail ? 2 : 1);
                        if (!rail) g.Line(at(s0, 2).X, at(s0, 2).Y, at(s1, 2).X, at(s1, 2).Y, C(Ramp.Steel, 1), 2);
                        g.Line(at(s0 + 0.2, high - 3).X, at(s0 + 0.2, high - 3).Y, at(s0 + 0.45, high / 2).X, at(s0 + 0.45, high / 2).Y, Pal.Light(C(Ramp.Glass, 3), 0.5), 1);
                    }));
                }
                return true;
            }
            if (t.Kind != MallThing.Fountain && t.Kind != MallThing.Table && t.Kind != MallThing.Arcade && t.Kind != MallThing.Claw && t.Kind != MallThing.Hockey) return false;
            RoomThing tt = t;
            Interior r = floor.Room;
            Sprite sp = RoomSprite("mall" + t.Kind + "_" + t.Seed, delegate { return MakeMallThing(r, tt); });
            int sx = g.X(t.I0, t.J0) - sp.Ax, sy = g.Y(t.I0, t.J0, 0) - sp.Ay;
            items.Add(Mk(ItemKind.Prop, box, sx - 6, sy - 30, sx + sp.Bmp.Width + 6, sy + sp.Bmp.Height + 4, delegate(Px p)
            {
                p.G.DrawImageUnscaled(sp.Bmp, sx, sy);
                if (tt.Kind == MallThing.Fountain)
                {
                    Point c = g.Pt(tt.CI, tt.CJ, 24);
                    for (int k = 0; k < 40; k++)
                    {
                        // arcs of water from the crown into the basin, and the jet rising over it
                        double u = (f.Ms / 700.0 + k * 0.0731) % 1.0, a = k % 10 * Math.PI / 5;
                        double reach = k < 30 ? 34 * u : 4 * Math.Sin(k), high = k < 30 ? 10 * Math.Sin(Math.PI * u) - 15 * u * u : 20 * Math.Sin(Math.PI * u);
                        int x = c.X + (int)(Math.Cos(a) * reach), y = c.Y + (int)(Math.Sin(a) * reach / 2 - high);
                        p.R(x, y, 1, 2, k % 3 == 0 ? 0xFFFFFF : 0xB8E4FF);
                    }
                    for (int k = 0; k < 10; k++)
                    {
                        double a = k * Math.PI / 5 + 0.3;
                        if ((f.Ms / 260 + k) % 3 == 0) p.R(c.X + (int)(Math.Cos(a) * 38) - 2, c.Y + (int)(Math.Sin(a) * 19) + 14, 4, 1, 0xD8F0FF);
                    }
                }
                else if (tt.Kind == MallThing.Table)
                {
                    // the plates of those who eat here
                    foreach (RoomPerson q in floor.People)
                    {
                        if (q.State != "eat" || !q.Arrived || Math.Abs(q.I - tt.CI) > 0.9 || Math.Abs(q.J - tt.CJ) > 0.9) continue;
                        double i = tt.CI + (q.I - tt.CI) * 0.35, j = tt.CJ + (q.J - tt.CJ) * 0.35;
                        g.Top(i - 0.13, j - 0.1, 10.4, 0.26, 0.2, C(Ramp.Slate, 2));
                        g.Box(i - 0.07, j - 0.05, 10.4, 0.14, 0.1, 2, new[] { Ramp.Orange, Ramp.Red, Ramp.Yellow, Ramp.Leaf }[(q.Style >> 4) & 3]);
                    }
                }
                else if (tt.Kind == MallThing.Arcade)
                {
                    long beat = f.Ms / 170 + tt.Seed * 7;
                    for (int k = 0; k < 5; k++)
                    {
                        int h = City.Hash((int)beat + k, tt.Seed, 393);
                        int x = g.X(tt.I1, tt.J0 + 0.22 + h % 46 / 100.0), y = g.Y(tt.I1, tt.J0 + 0.22 + h % 46 / 100.0, 14 + (h >> 6) % 8);
                        p.R(x, y, 2, 1, new[] { 0xFF6A5A, 0x7FFFB0, 0xFFE060, 0x80C0FF }[(h >> 9) & 3]);
                    }
                }
                else if (tt.Kind == MallThing.Claw)
                {
                    double swing = Math.Sin(f.Ms / 900.0) * 0.28, drop = Math.Max(0, Math.Sin(f.Ms / 700.0)) * 7;
                    Point top = g.Pt(tt.CI + swing, tt.CJ, 25), low = g.Pt(tt.CI + swing, tt.CJ, 22 - drop);
                    g.Line(top.X, top.Y, low.X, low.Y, C(Ramp.Steel, 3), 1);
                    p.R(low.X - 2, low.Y, 5, 1, C(Ramp.Steel, 3)); p.R(low.X - 2, low.Y + 1, 1, 2, C(Ramp.Steel, 2)); p.R(low.X + 2, low.Y + 1, 1, 2, C(Ramp.Steel, 2));
                    Glaze(p.G, C(Ramp.Glass, 3), 36, g.Pt(tt.I0, tt.J1, 26), g.Pt(tt.I1, tt.J1, 26), g.Pt(tt.I1, tt.J1, 11), g.Pt(tt.I0, tt.J1, 11));
                    Glaze(p.G, C(Ramp.Glass, 3), 24, g.Pt(tt.I1, tt.J0, 26), g.Pt(tt.I1, tt.J1, 26), g.Pt(tt.I1, tt.J1, 11), g.Pt(tt.I1, tt.J0, 11));
                }
                else
                {
                    int players = 0;
                    foreach (RoomPerson q in floor.People) if (q.State == "hockey" && q.Arrived) players++;
                    double u = (f.Ms % 1400) / 1400.0, along = u < 0.5 ? u * 2 : 2 - u * 2, across = Math.Abs((f.Ms % 900) / 450.0 - 1);
                    if (players == 0) { along = 0.5; across = 0.5; }
                    Point puck = g.Pt(tt.I0 + 0.25 + along * (tt.I1 - tt.I0 - 0.5), tt.J0 + 0.25 + across * (tt.J1 - tt.J0 - 0.5), 10.6);
                    p.R(puck.X - 1, puck.Y - 1, 3, 2, C(Ramp.Red, 2));
                }
            }));
            return true;
        }

        // an escalator: slices each sorted by itself, so those on it stand between its sides; its steps and the hand rail run
        static void Escalator(List<Item> items, Iso g, RoomThing t, AnimFrame f)
        {
            bool up = t.Kind == MallThing.EscUp;
            const int slices = 6;
            double wide = (t.I1 - t.I0) / slices, rise = MallInterior.EscRise;
            for (int k = 0; k < slices; k++)
            {
                RoomThing piece = new RoomThing(); piece.Kind = t.Kind; piece.Seed = k; piece.I0 = t.I0 + k * wide; piece.I1 = t.I0 + (k + 1) * wide; piece.J0 = t.J0; piece.J1 = t.J1; piece.Z1 = rise * (k + 1) / slices;
                RoomThing pp = piece;
                int level = slices - 1 - k;                                     // the highest slice is the one at the left
                Sprite s = RoomSprite("esc" + t.Kind + "_" + k, delegate { return EscalatorSlice(pp, up, level); });
                int sx = g.X(piece.I0, piece.J0) - s.Ax, sy = g.Y(piece.I0, piece.J0, 0) - s.Ay;
                items.Add(Mk(ItemKind.Prop, new Box3(piece.I0, piece.I1, t.J0, t.J1, 0, rise * level / slices), sx, sy - 14, sx + s.Bmp.Width, sy + s.Bmp.Height, delegate(Px p)
                {
                    p.G.DrawImageUnscaled(s.Bmp, sx, sy);
                    double low = rise * level / slices, top = rise * (level + 1) / slices, j = pp.J1 - 0.05;
                    // the running steps: up towards the left, or down towards the right
                    double phase = (f.Ms % 600) / 600.0;
                    if (!up) phase = 1 - phase;
                    for (int n = 0; n < 2; n++)
                    {
                        double u = (phase + n * 0.5) % 1.0, i = pp.I1 - u * (pp.I1 - pp.I0), z = low + u * (top - low) + 1.4;
                        g.Line(g.X(i, pp.J0 + 0.18), g.Y(i, pp.J0 + 0.18, z), g.X(i, pp.J1 - 0.18), g.Y(i, pp.J1 - 0.18, z), C(Ramp.Yellow, 2), 1);
                    }
                    Glaze(p.G, C(Ramp.Glass, 3), 46, g.Pt(pp.I0, j, top + 10), g.Pt(pp.I1, j, low + 10), g.Pt(pp.I1, j, low + 2), g.Pt(pp.I0, j, top + 2));
                    g.Line(g.X(pp.I0, j), g.Y(pp.I0, j, top + 10), g.X(pp.I1, j), g.Y(pp.I1, j, low + 10), C(Ramp.Dark, 1), 2);
                }));
            }
        }

        // the glass lift: its shaft, and the cabin where it is now (partly in sight while it passes)
        static void GlassLift(List<Item> items, Iso g, MallFloor floor, RoomThing t, Box3 box, AnimFrame f)
        {
            bool open;
            double at = floor.Mall.LiftAt(out open);
            bool here = open && Math.Abs(at - floor.Level) < 0.01;
            double z = (at - floor.Level) * 52;
            items.Add(MkBox(g, ItemKind.Prop, box, delegate(Px p)
            {
                double i0 = t.I0, i1 = t.I1, j0 = t.J0, j1 = t.J1, high = 52;
                // the back panes of the shaft
                Glaze(p.G, C(Ramp.Glass, 2), 90, g.Pt(i0, j0, high), g.Pt(i1, j0, high), g.Pt(i1, j0, 0), g.Pt(i0, j0, 0));
                Glaze(p.G, C(Ramp.Glass, 1), 90, g.Pt(i0, j0, high), g.Pt(i0, j1, high), g.Pt(i0, j1, 0), g.Pt(i0, j0, 0));
                g.Top(i0, j0, 0.5, i1 - i0, j1 - j0, C(Ramp.Dark, 1));
                if (z > -40 && z < 48)
                {
                    double low = Math.Max(0, z), top = Math.Min(high, z + 36);
                    if (top > low + 2)
                    {
                        // the cabin: lit, with its rail and those riding in it
                        g.Poly(0xE8DCB8, g.Pt(i0 + 0.15, j0 + 0.15, top), g.Pt(i1 - 0.15, j0 + 0.15, top), g.Pt(i1 - 0.15, j0 + 0.15, low), g.Pt(i0 + 0.15, j0 + 0.15, low));
                        g.Poly(0xC8BC98, g.Pt(i0 + 0.15, j0 + 0.15, top), g.Pt(i0 + 0.15, j1 - 0.15, top), g.Pt(i0 + 0.15, j1 - 0.15, low), g.Pt(i0 + 0.15, j0 + 0.15, low));
                        if (z >= 0) g.Top(i0 + 0.15, j0 + 0.15, low, i1 - i0 - 0.3, j1 - j0 - 0.3, C(Ramp.Slate, 2));
                        int riders = 0;
                        foreach (Away a in floor.Mall.Elsewhere)
                        {
                            if (!a.Lift || riders >= 3) continue;
                            Point q = g.Pt(i0 + 0.55 + riders * 0.4, j0 + 0.8 + (riders % 2) * 0.35, Math.Max(0, z) + 1);
                            if (z >= 0 && z + 16 < high) DrawFigure(p, mallStyle.Cast(a.Person), PoseKind.Stand, 0, 1, q.X, q.Y, false);
                            riders++;
                        }
                        if (top >= z + 35) g.Top(i0 + 0.15, j0 + 0.15, top, i1 - i0 - 0.3, j1 - j0 - 0.3, C(Ramp.Steel, 2));
                    }
                }
                // the glass and the frame in front, the doors on the near side
                Glaze(p.G, C(Ramp.Glass, 3), 40, g.Pt(i1, j0, high - 1), g.Pt(i1, j1, high - 1), g.Pt(i1, j1, 1), g.Pt(i1, j0, 1));
                double gap = here ? 0.55 : 0.0, mid = (i0 + i1) / 2;
                Glaze(p.G, C(Ramp.Glass, 3), 46, g.Pt(i0, j1, high - 1), g.Pt(mid - gap, j1, high - 1), g.Pt(mid - gap, j1, 1), g.Pt(i0, j1, 1));
                Glaze(p.G, C(Ramp.Glass, 3), 46, g.Pt(mid + gap, j1, high - 1), g.Pt(i1, j1, high - 1), g.Pt(i1, j1, 1), g.Pt(mid + gap, j1, 1));
                foreach (double s in new[] { mid - gap, mid + gap }) g.Line(g.X(s, j1), g.Y(s, j1, 0), g.X(s, j1), g.Y(s, j1, 30), C(Ramp.Steel, 2), 1);
                foreach (double[] post in new[] { new[] { i0, j0 }, new[] { i1, j0 }, new[] { i0, j1 }, new[] { i1, j1 } }) g.Line(g.X(post[0], post[1]), g.Y(post[0], post[1], 0), g.X(post[0], post[1]), g.Y(post[0], post[1], high), C(Ramp.Steel, 3), 2);
                foreach (double h in new[] { 31.0, high })
                {
                    g.Line(g.X(i0, j1), g.Y(i0, j1, h), g.X(i1, j1), g.Y(i1, j1, h), C(Ramp.Steel, 3), 1); g.Line(g.X(i1, j0), g.Y(i1, j0, h), g.X(i1, j1), g.Y(i1, j1, h), C(Ramp.Steel, 2), 1);
                    if (h == high) { g.Line(g.X(i0, j0), g.Y(i0, j0, h), g.X(i1, j0), g.Y(i1, j0, h), C(Ramp.Steel, 2), 1); g.Line(g.X(i0, j0), g.Y(i0, j0, h), g.X(i0, j1), g.Y(i0, j1, h), C(Ramp.Steel, 2), 1); }
                }
                // the floor shown over the door
                Point sign = g.Pt(mid, j1, 40);
                p.R(sign.X - 5, sign.Y - 4, 11, 8, 0x14101C);
                PixelFont.Draw(p, ((int)Math.Round(at)).ToString(), sign.X - 1, sign.Y - 2, here ? Pal.NeonGreen : Pal.NeonYellow);
            }));
        }
    }
}
