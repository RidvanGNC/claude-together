// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The school inside: parquet in the classrooms, white and green tiles in the lab and the infirmary, terrazzo in the corridor with a blue stripe, marble in the entrance hall,
    // carpet in the staff room and the library; green boards with chalk, a periodic chart, windows that show the sky of the hour, the clock in the corridor with moving hands, and the
    // burners of the lab that are lit while a class works there. The furniture is in WorldArt.SchoolThings.cs.
    static partial class WorldArt
    {
        sealed class SchoolStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return Ramp.Cream; }
            public override Ramp Panel(Interior r) { return Ramp.Green; }
            public override Ramp Rail(Interior r) { return Ramp.Wood; }
            public override void Floor(Iso g, Interior r) { SchoolFloor(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { SchoolWallThing(g, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { SchoolLive(p, g, life, f); }
            public override bool Moving(List<Item> items, Iso g, InteriorLife life, RoomThing t, Box3 box, AnimFrame f) { return SchoolMoving(items, g, (SchoolLife)life, t, box, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeSchoolThing(t); }
            public override int Look(RoomPerson q)
            {
                switch (q.Role)
                {
                    case SchoolLife.Teacher: case SchoolLife.Principal: return Casting.Manager;
                    case SchoolLife.Secretary: return Casting.Staff;
                    case SchoolLife.Nurse: return Casting.Nurse;
                    case SchoolLife.Librarian: return Casting.Assistant;
                    case SchoolLife.Cleaner: return Casting.Cleaner;
                    case SchoolLife.Caretaker: return Casting.Guard;
                    default: return 0;
                }
            }
        }

        // ---------- the floors ----------

        static void Planks(Iso g, double i0, double j0, double w, double d, Ramp ramp, int salt)
        {
            g.Top(i0, j0, 0, w, d, C(ramp, 3));
            for (double j = j0; j < j0 + d - 0.01; j += 0.5)
            {
                int b = (int)(j * 2);
                for (double i = i0 - (City.Hash(b, salt, 331) % 20) / 10.0; i < i0 + w; i += 2.1)
                {
                    int tone = City.Hash(b, (int)(i * 10), 332 + salt) % 5;
                    double a = Math.Max(i0, i), z = Math.Min(i0 + w, i + 2.1);
                    if (z <= a) continue;
                    if (tone == 0) g.Top(a, j, 0, z - a, Math.Min(0.5, j0 + d - j), C(ramp, 2));
                    g.Line(g.X(a, j), g.Y(a, j, 0), g.X(a, j + 0.5), g.Y(a, j + 0.5, 0), C(ramp, 1), 1);
                }
                g.Line(g.X(i0, j), g.Y(i0, j, 0), g.X(i0 + w, j), g.Y(i0 + w, j, 0), C(ramp, 1), 1);
            }
        }

        static void SchoolFloor(Iso g, Interior r)
        {
            g.Top(0, 0, 0, r.W, r.D, C(Ramp.Concrete, 3));
            for (int c = 0; c < SchoolInterior.Classes; c++) Planks(g, c * 9.0, 0, 9.0, 10.0, Ramp.Wood, c);
            Squares(g, 27, 0, 9, 10, 0.5, C(Ramp.Concrete, 3), C(Ramp.Sea, 3), C(Ramp.Sea, 2));                              // the lab
            Squares(g, 0, 10, r.W, 3, 1.0, C(Ramp.Stone, 3), C(Ramp.White, 3), C(Ramp.Stone, 2));                          // the corridor
            g.Top(0, 11.45, 0, r.W, 0.12, C(Ramp.Blue, 1));
            g.Top(0, 11.65, 0, r.W, 0.06, C(Ramp.Yellow, 2));
            g.Top(0, 9.9, 0, r.W, 0.1, C(Ramp.Stone, 1));
            g.Top(0, 13.0, 0, 16, 0.08, C(Ramp.Stone, 1)); g.Top(22, 13.0, 0, 14, 0.08, C(Ramp.Stone, 1));
            g.Top(0, 13, 0, 10, 9, C(Ramp.Cream, 3));                                                                       // the staff room: a carpet
            Rug(g, 1.6, 15.2, 7.8, 4.8, Ramp.Cream, Ramp.Terra);
            Squares(g, 10, 13, 6, 9, 0.5, C(Ramp.White, 3), C(Ramp.Green, 3), C(Ramp.Green, 2));                           // the infirmary
            Squares(g, 16, 13, 6, 9, 0.8, C(Ramp.Stone, 3), C(Ramp.White, 3), C(Ramp.Stone, 2));                           // the entrance hall
            Planks(g, 22, 13, 6, 9, Ramp.Wood, 9);                                                                          // the principal's office
            Rug(g, 23.2, 14.6, 3.6, 4.0, Ramp.Red, Ramp.Yellow);
            Planks(g, 28, 13, 8, 9, Ramp.Wood, 12);                                                                         // the library
            Rug(g, 28.9, 15.9, 6.2, 4.8, Ramp.Blue, Ramp.Cream);
            g.Top(r.DoorFrom, r.D - 0.85, 0, r.DoorTo - r.DoorFrom, 0.85, C(Ramp.Green, 0));
            g.Top(r.DoorFrom + 0.15, r.D - 0.72, 0, r.DoorTo - r.DoorFrom - 0.3, 0.6, C(Ramp.Green, 1));
        }

        // ---------- the far walls ----------

        static void SchoolWallThing(Iso g, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            double wd = w.B - w.A, ht = w.Z1 - w.Z0;
            switch (w.Kind)
            {
                case SchoolThing.Window:
                    quad(w.A - 0.1, w.B + 0.1, w.Z0 - 2, w.Z1 + 2, C(Ramp.White, 3));
                    quad(w.A - 0.16, w.B + 0.16, w.Z0 - 4, w.Z0 - 2, C(Ramp.Wood, 3));
                    break;
                case SchoolThing.Board:
                    {
                        quad(w.A - 0.08, w.B + 0.08, w.Z0 - 2.5, w.Z1 + 1.5, C(Ramp.Wood, 1));
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Pine, 1));
                        quad(w.A + 0.06, w.B - 0.06, w.Z0 + 1, w.Z1 - 1, C(Ramp.Pine, 2));
                        quad(w.A - 0.08, w.B + 0.08, w.Z0 - 2.5, w.Z0 - 1, C(Ramp.Wood, 3));                                 // the tray for the chalk
                        for (int k = 0; k < 5; k++)                                                                           // chalk: lines of writing, a sum, a drawing
                        {
                            int h = City.Hash(w.Seed, k, 611);
                            double zc = w.Z1 - 4 - k * 4.2, len = wd * (0.35 + (h % 40) / 100.0);
                            if (zc < w.Z0 + 2) break;
                            quad(w.A + 0.2, w.A + 0.2 + len, zc, zc + 1, C(Ramp.White, k % 2 == 0 ? 3 : 2));
                            if (h % 3 == 0) quad(w.A + 0.2 + len + 0.12, w.A + 0.2 + len + 0.3, zc, zc + 1, C(Ramp.Yellow, 3));
                        }
                        quad(w.B - 1.2, w.B - 0.3, w.Z0 + 3, w.Z0 + 4, C(Ramp.White, 3)); quad(w.B - 0.9, w.B - 0.8, w.Z0 + 3, w.Z0 + 11, C(Ramp.White, 3));
                        break;
                    }
                case SchoolThing.Clock:
                    g.Poly(C(Ramp.Dark, 1), Round(g, w, (w.A + w.B) / 2, (w.Z0 + w.Z1) / 2, ht / 2 + 1.5));
                    g.Poly(C(Ramp.White, 3), Round(g, w, (w.A + w.B) / 2, (w.Z0 + w.Z1) / 2, ht / 2));
                    break;
                case SchoolThing.Chart:                                              // a chart of squares in colours, like the table of elements
                    {
                        quad(w.A - 0.08, w.B + 0.08, w.Z0 - 1.5, w.Z1 + 1.5, C(Ramp.Wood, 1));
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.White, 3));
                        Ramp[] pal = { Ramp.Red, Ramp.Orange, Ramp.Yellow, Ramp.Green, Ramp.Sea, Ramp.Blue };
                        int cols = 10, rows = 5;
                        for (int row = 0; row < rows; row++)
                            for (int col = 0; col < cols; col++)
                            {
                                if (row < 2 && col > 0 && col < cols - 1 && !(row == 0 && col == 1)) continue;
                                double a0 = w.A + 0.05 + (wd - 0.1) * col / cols, a1 = w.A + 0.05 + (wd - 0.1) * (col + 1) / cols - 0.02;
                                double z0 = w.Z1 - 2 - (ht - 4) * (row + 1) / rows, z1 = w.Z1 - 2 - (ht - 4) * row / rows - 1;
                                quad(a0, a1, z0, z1, C(pal[(col * 2 + row) % pal.Length], 2));
                            }
                        break;
                    }
            }
        }

        // ---------- what is drawn every picture ----------

        static void SchoolLive(Px p, Iso g, InteriorLife life, AnimFrame f)
        {
            double hour = f.Hour;
            bool night = hour < 6 || hour >= 19.5, dusk = !night && (hour < 7.5 || hour >= 17.5);
            foreach (WallThing w in life.Room.Walls)
            {
                if (w.Kind == SchoolThing.Clock)
                {
                    double mid = (w.A + w.B) / 2, zc = (w.Z0 + w.Z1) / 2, rad = (w.Z1 - w.Z0) / 2;
                    double ma = (f.Hour * 60) % 60 / 60.0 * Math.PI * 2, ha = (f.Hour % 12) / 12.0 * Math.PI * 2;
                    Func<double, double, Point> at = delegate(double s, double z) { return w.North ? g.Pt(s, 0, z) : g.Pt(0, s, z); };
                    Point c = at(mid, zc);
                    Point mh = at(mid + Math.Sin(ma) * rad * 0.8 / 24.0, zc + Math.Cos(ma) * rad * 0.8);
                    Point hh = at(mid + Math.Sin(ha) * rad * 0.55 / 24.0, zc + Math.Cos(ha) * rad * 0.55);
                    g.Line(c.X, c.Y, mh.X, mh.Y, C(Ramp.Dark, 1), 1); g.Line(c.X, c.Y, hh.X, hh.Y, C(Ramp.Dark, 1), 1);
                    continue;
                }
                if (w.Kind != SchoolThing.Window) continue;
                Outlook(g, w, hour);
                if (night) continue;
                int shine = dusk ? 0xFFC080 : 0xFFF4C8, strength = dusk ? 24 : 32;
                if (w.North) Glaze(p.G, shine, strength, g.Pt(w.A + 0.2, 0.2, 0), g.Pt(w.B + 0.2, 0.2, 0), g.Pt(w.B + 0.9, 2.5, 0), g.Pt(w.A + 0.9, 2.5, 0));
                else Glaze(p.G, shine, strength, g.Pt(0.2, w.A + 0.2, 0), g.Pt(0.2, w.B + 0.2, 0), g.Pt(2.5, w.B + 0.7, 0), g.Pt(2.5, w.A + 0.7, 0));
            }
        }

        // the lab benches are drawn anew in every picture: a burner under a small flame while a class works there
        static bool SchoolMoving(List<Item> items, Iso g, SchoolLife school, RoomThing t, Box3 box, AnimFrame f)
        {
            if (t.Kind != SchoolThing.LabBench) return false;
            RoomThing tt = t;
            Sprite s = RoomSprite("sch" + t.Kind + "_" + t.Seed, delegate { return MakeSchoolThing(tt); });
            int sx = g.X(t.I0, t.J0) - s.Ax, sy = g.Y(t.I0, t.J0, 0) - s.Ay;
            bool busy = school.LabBusy;
            items.Add(Mk(ItemKind.Prop, box, sx - 6, sy - 24, sx + s.Bmp.Width + 6, sy + s.Bmp.Height + 6, delegate(Px p)
            {
                p.G.DrawImageUnscaled(s.Bmp, sx, sy);
                if (!busy) return;
                foreach (double a in new[] { 0.35, 0.85, 1.4, 1.95 })
                {
                    int x = g.X(tt.I0 + a, tt.J1 - 0.3), y = g.Y(tt.I0 + a, tt.J1 - 0.3, tt.Z1 + 4);
                    long ph = f.Ms / 110 + (long)(a * 13) + tt.Seed * 5;
                    int h = 2 + (int)(ph % 3);
                    p.R(x, y - h, 2, h, (ph % 2 == 0) ? 0xFFC030 : 0xFF9020);
                    p.P(x, y - h - 1, 0xFFE880);
                }
            }));
            return true;
        }
    }
}
