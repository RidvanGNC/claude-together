// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The museum inside: marble in the lobby, parquet in the great hall, sand-coloured stone in the hall of prehistory, a blue carpet for the paintings, slate behind the sculptures;
    // tall windows that show the sky of the hour and throw light on the floor, paintings and cave paintings on the walls (all made up, drawn in code), and the things that move:
    // the gears of the modern machine and the steam of the coffee machine. The furniture and the works are in WorldArt.MuseumThings.cs.
    static partial class WorldArt
    {
        sealed class MuseumStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return Ramp.Cream; }
            public override Ramp Panel(Interior r) { return Ramp.Stone; }
            public override Ramp Rail(Interior r) { return Ramp.Wood; }
            public override void Floor(Iso g, Interior r) { MuseumFloor(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { MuseumWallThing(g, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { MuseumLive(p, g, life, f); }
            public override bool Moving(List<Item> items, Iso g, InteriorLife life, RoomThing t, Box3 box, AnimFrame f) { return MuseumThingItem(items, g, (MuseumLife)life, t, box, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeMuseumThing(t); }
            public override int Look(RoomPerson q)
            {
                switch (q.Role)
                {
                    case MuseumLife.Clerk: case MuseumLife.Cloak: return Casting.Staff;
                    case MuseumLife.Seller: case MuseumLife.Barista: return Casting.Assistant;
                    case MuseumLife.Guard: return Casting.Guard;
                    case MuseumLife.Guide: return Casting.Manager;
                    default: return 0;
                }
            }
        }

        // ---------- the floor ----------

        static void MuseumFloor(Iso g, Interior r)
        {
            // boards for the great hall
            g.Top(0, 0, 0, r.W, r.D, C(Ramp.Wood, 3));
            for (int b = 0; b < r.D * 2; b++)
            {
                double j = b * 0.5;
                for (double i = -(City.Hash(b, 1, 331) % 20) / 10.0; i < r.W; i += 2.1)
                {
                    int tone = City.Hash(b, (int)(i * 10), 332) % 5;
                    double a = Math.Max(0, i), z = Math.Min(r.W, i + 2.1);
                    if (z <= a) continue;
                    if (tone == 0) g.Top(a, j, 0, z - a, 0.5, C(Ramp.Wood, 2));
                    else if (tone == 1) g.Top(a, j, 0, z - a, 0.5, C(Ramp.Sand, 1));
                    g.Line(g.X(a, j), g.Y(a, j, 0), g.X(a, j + 0.5), g.Y(a, j + 0.5, 0), C(Ramp.Wood, 1), 1);
                }
                g.Line(g.X(0, j), g.Y(0, j, 0), g.X(r.W, j), g.Y(r.W, j, 0), C(Ramp.Wood, 1), 1);
            }
            Squares(g, 0, 18.6, r.W, r.D - 18.6, 0.8, C(Ramp.Stone, 3), C(Ramp.White, 3), C(Ramp.Stone, 2));           // marble in the lobby
            g.Top(0, 18.45, 0, r.W, 0.15, C(Ramp.Yellow, 1));
            Squares(g, 0, 6.8, 11.4, 11.7, 0.6, C(Ramp.Sand, 2), C(Ramp.Sand, 3), C(Ramp.Terra, 2));                 // the hall of prehistory
            Squares(g, 0, 0, r.W, 6.8, 1.0, C(Ramp.Concrete, 2), C(Ramp.Concrete, 3), C(Ramp.Concrete, 1));           // the sculptures
            Rug(g, 21.4, 7.0, 10.2, 11.4, Ramp.Blue, Ramp.Yellow);                                                      // the paintings
            Rug(g, 11.0, 9.4, 10.2, 5.4, Ramp.Red, Ramp.Yellow);                                                        // under the skeleton
            Rug(g, 24.4, 0.5, 7.2, 6.2, Ramp.Slate, Ramp.Orange);                                                       // the modern corner
            g.Top(r.DoorFrom, r.D - 0.85, 0, r.DoorTo - r.DoorFrom, 0.85, C(Ramp.Red, 0));
            g.Top(r.DoorFrom + 0.15, r.D - 0.72, 0, r.DoorTo - r.DoorFrom - 0.3, 0.6, C(Ramp.Red, 1));
        }

        // ---------- the far walls ----------

        static readonly Ramp[][] museumPalettes =
        {
            new[] { Ramp.Blue, Ramp.Yellow, Ramp.Red, Ramp.Cream },
            new[] { Ramp.Green, Ramp.Orange, Ramp.White, Ramp.Slate },
            new[] { Ramp.Red, Ramp.Cream, Ramp.Pine, Ramp.Yellow },
            new[] { Ramp.Sea, Ramp.Orange, Ramp.Dark, Ramp.Cream }
        };

        // a made-up painting inside a rectangle of a far wall (a flat quad of each colour) or on a panel (the same drawn as thin boxes); style by the seed
        static void MuseumPainting(Iso g, WallThing w, double a, double b, double z0, double z1, int seed)
        {
            Action<double, double, double, double, int> quad = delegate(double s0, double s1, double c0, double c1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, s0, s1, c0, c1)); };
            Ramp[] pal = museumPalettes[seed & 3];
            int sort = (seed / 4) % 4;
            double wd = b - a, ht = z1 - z0;
            if (seed >= 20)                                                       // cave painting: ochre rock, red and black animals, hands
            {
                quad(a, b, z0, z1, C(Ramp.Terra, 1)); quad(a + 0.05, b - 0.05, z0 + 1.5, z1 - 1.5, C(Ramp.Sand, 1));
                for (int k = 0; k < 3; k++)
                {
                    double s = a + 0.18 + k * wd * 0.3, zc = z0 + ht * (0.35 + 0.18 * ((k + seed) % 2));
                    Ramp ink = k == 1 ? Ramp.Dark : Ramp.Red;
                    g.Poly(C(ink, 1), Round(g, w, s + 0.2, zc, 5.0));
                    g.Poly(C(ink, 1), Round(g, w, s + 0.42, zc + 3, 2.6));
                    quad(s + 0.04, s + 0.1, zc - 9, zc - 2, C(ink, 1)); quad(s + 0.3, s + 0.36, zc - 9, zc - 2, C(ink, 1));
                    quad(s + 0.1, s + 0.2, zc + 5, zc + 9, C(ink, 1));
                }
                for (int k = 0; k < 4; k++) g.Poly(C(Ramp.Cream, 2), Round(g, w, a + 0.35 + k * wd * 0.22, z1 - 6, 2.2));
                return;
            }
            quad(a - 0.08, b + 0.08, z0 - 1.5, z1 + 1.5, C(sort % 2 == 0 ? Ramp.Yellow : Ramp.Wood, 1));
            quad(a, b, z0, z1, C(pal[3], 3));
            switch (sort)
            {
                case 0:                                                           // a landscape: sky, a hill, a sun
                    quad(a, b, z0 + ht * 0.45, z1, C(pal[0], 2)); quad(a, b, z0, z0 + ht * 0.3, C(pal[1], 2));
                    quad(a + wd * 0.1, a + wd * 0.7, z0 + ht * 0.3, z0 + ht * 0.42, C(pal[1], 3));
                    g.Poly(C(Ramp.Yellow, 3), Round(g, w, b - wd * 0.22, z1 - ht * 0.2, ht * 0.14));
                    break;
                case 1:                                                           // coloured blocks
                    quad(a + wd * 0.08, a + wd * 0.45, z0 + ht * 0.12, z0 + ht * 0.62, C(pal[0], 2));
                    quad(a + wd * 0.5, a + wd * 0.92, z0 + ht * 0.4, z0 + ht * 0.88, C(pal[1], 2));
                    quad(a + wd * 0.18, a + wd * 0.6, z0 + ht * 0.66, z0 + ht * 0.88, C(pal[2], 2));
                    quad(a + wd * 0.55, a + wd * 0.9, z0 + ht * 0.1, z0 + ht * 0.34, C(pal[2], 3));
                    break;
                case 2:                                                           // circles
                    g.Poly(C(pal[0], 2), Round(g, w, (a + b) / 2, (z0 + z1) / 2, ht * 0.42));
                    g.Poly(C(pal[1], 2), Round(g, w, (a + b) / 2, (z0 + z1) / 2, ht * 0.28));
                    g.Poly(C(pal[2], 2), Round(g, w, (a + b) / 2, (z0 + z1) / 2, ht * 0.14));
                    break;
                default:                                                          // stripes
                    for (int k = 0; k < 6; k++) quad(a + wd * k / 6.0, a + wd * (k + 1) / 6.0 - 0.02, z0, z1, C(pal[k % 3], k % 2 == 0 ? 2 : 3));
                    break;
            }
        }

        static void MuseumWallThing(Iso g, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            int cols = (int)Math.Round((w.B - w.A) * Iso.HW);
            switch (w.Kind)
            {
                case MuseumThing.Window:
                    quad(w.A - 0.1, w.B + 0.1, w.Z0 - 2, w.Z1 + 2, C(Ramp.White, 2));
                    quad(w.A - 0.18, w.B + 0.18, w.Z0 - 4, w.Z0 - 2, C(Ramp.Stone, 3));
                    break;
                case MuseumThing.Painting:
                    MuseumPainting(g, w, w.A, w.B, w.Z0, w.Z1, w.Seed);
                    break;
                case MuseumThing.Banner:
                    {
                        string[] names = { "PREHISTORY", "SCULPTURE", "MODERN" };
                        string text = Loc.T(names[w.Seed % names.Length]);
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Slate, 1));
                        quad(w.A + 0.05, w.B - 0.05, w.Z0 + 0.8, w.Z1 - 0.8, C(Ramp.Slate, 2));
                        OnWall(g, w, text, Math.Max(0, (cols - PixelFont.Width(text)) / 2), 1, C(Ramp.White, 3), 1);
                        break;
                    }
            }
        }

        // ---------- what is drawn every picture ----------

        static void MuseumLive(Px p, Iso g, InteriorLife life, AnimFrame f)
        {
            double hour = f.Hour;
            bool night = hour < 6 || hour >= 19.5, dusk = !night && (hour < 7.5 || hour >= 17.5);
            foreach (WallThing w in life.Room.Walls)
            {
                if (w.Kind != MuseumThing.Window) continue;
                Outlook(g, w, hour);
                if (night) continue;
                int shine = dusk ? 0xFFC080 : 0xFFF4C8, strength = dusk ? 26 : 34;
                if (w.North) Glaze(p.G, shine, strength, g.Pt(w.A + 0.2, 0.2, 0), g.Pt(w.B + 0.2, 0.2, 0), g.Pt(w.B + 0.9, 2.6, 0), g.Pt(w.A + 0.9, 2.6, 0));
                else Glaze(p.G, shine, strength, g.Pt(0.2, w.A + 0.2, 0), g.Pt(0.2, w.B + 0.2, 0), g.Pt(2.6, w.B + 0.7, 0), g.Pt(2.6, w.A + 0.7, 0));
            }
        }

        static bool MuseumThingItem(List<Item> items, Iso g, MuseumLife museum, RoomThing t, Box3 box, AnimFrame f)
        {
            if (t.Kind != MuseumThing.Machine && t.Kind != MuseumThing.CafeCounter && t.Kind != MuseumThing.Case) return false;
            RoomThing tt = t;
            Sprite s = RoomSprite("mus" + t.Kind + "_" + t.Seed, delegate { return MakeMuseumThing(tt); });
            int sx = g.X(t.I0, t.J0) - s.Ax, sy = g.Y(t.I0, t.J0, 0) - s.Ay;
            bool dim = f.Level < 0.8 || f.Hour < 7 || f.Hour >= 18.5;
            items.Add(Mk(ItemKind.Prop, box, sx - 6, sy - 24, sx + s.Bmp.Width + 6, sy + s.Bmp.Height + 6, delegate(Px p)
            {
                p.G.DrawImageUnscaled(s.Bmp, sx, sy);
                if (tt.Kind == MuseumThing.Machine)
                {
                    double turn = f.Ms / 1000.0;
                    Gear(p, g, tt.I0 + 1.45, tt.J1 + 0.02, 30, 17, 12, turn * 0.7, Ramp.Orange);
                    Gear(p, g, tt.I0 + 2.55, tt.J1 + 0.02, 40, 10, 8, -turn * 1.2 + 0.2, Ramp.Yellow);
                    Gear(p, g, tt.I0 + 0.75, tt.J1 + 0.02, 44, 8, 8, -turn * 1.2 + 0.4, Ramp.Steel);
                    Gear(p, g, tt.I0 + 3.2, tt.J1 + 0.02, 22, 7, 7, turn * 1.7, Ramp.Steel);
                    int x = g.X(tt.I0 + 2.0, tt.J1), y = g.Y(tt.I0 + 2.0, tt.J1, 50);
                    p.R(x - 1, y - 1, 3, 3, (f.Ms / 400) % 2 == 0 ? C(Ramp.Red, 3) : C(Ramp.Red, 1));
                }
                else if (tt.Kind == MuseumThing.CafeCounter)
                {
                    foreach (double a in new[] { 0.9, 1.4 })
                    {
                        long ph = f.Ms / 150 + (long)(a * 10);
                        int x = g.X(tt.I0 + a, tt.J0 + 0.3), y = g.Y(tt.I0 + a, tt.J0 + 0.3, 26);
                        for (int k = 0; k < 3; k++) p.P(x + (int)((ph + k) % 3) - 1, y - 2 - k * 3, C(Ramp.White, 3));
                    }
                }
                else if (dim)
                {
                    int x = g.X(tt.CI, tt.CJ), y = g.Y(tt.CI, tt.CJ, 14);
                    LampGlow(p.G, x, y, 16, 90);
                }
            }));
            return true;
        }

        // a gear in the plane of the wall behind (facing +j), turned by an angle
        static void Gear(Px p, Iso g, double ci, double cj, double cz, double radius, int teeth, double angle, Ramp ramp)
        {
            List<Point> pts = new List<Point>();
            for (int k = 0; k < teeth * 4; k++)
            {
                double a = angle + k * Math.PI * 2 / (teeth * 4);
                double r = (k % 4 < 2) ? radius : radius * 0.8;
                pts.Add(g.Pt(ci + Math.Cos(a) * r / 24.0, cj, cz + Math.Sin(a) * r));
            }
            using (SolidBrush b = new SolidBrush(Color.FromArgb(C(ramp, 2)))) p.G.FillPolygon(b, pts.ToArray());
            List<Point> hub = new List<Point>();
            for (int k = 0; k < 10; k++) { double a = k * Math.PI / 5; hub.Add(g.Pt(ci + Math.Cos(a) * radius * 0.35 / 24.0, cj, cz + Math.Sin(a) * radius * 0.35)); }
            using (SolidBrush b = new SolidBrush(Color.FromArgb(C(Ramp.Dark, 1)))) p.G.FillPolygon(b, hub.ToArray());
            Point c0 = g.Pt(ci, cj, cz), c1 = g.Pt(ci + Math.Cos(angle) * radius * 0.8 / 24.0, cj, cz + Math.Sin(angle) * radius * 0.8);
            using (Pen pen = new Pen(Color.FromArgb(C(ramp, 3)))) p.G.DrawLine(pen, c0, c1);
        }
    }
}
