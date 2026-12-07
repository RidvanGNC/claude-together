// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The barber's shop inside: a black and white floor, green panels, a mirror over every station, the pole's colours on the signs, windows that show the street of the hour,
    // the steam that rises from the towel cabinet and the tea stand. The furniture is in WorldArt.BarberThings.cs.
    static partial class WorldArt
    {
        sealed class BarberStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return Ramp.Cream; }
            public override Ramp Panel(Interior r) { return Ramp.Pine; }
            public override Ramp Rail(Interior r) { return Ramp.Wood; }
            public override void Floor(Iso g, Interior r) { BarberFloor(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { BarberWallThing(g, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { BarberLive(p, g, life, f); }
            public override bool Moving(List<Item> items, Iso g, InteriorLife life, RoomThing t, Box3 box, AnimFrame f) { return BarberMoving(items, g, t, box, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeBarberThing(t); }
            public override int Look(RoomPerson q)
            {
                switch (q.Role)
                {
                    case BarberLife.Barber: return Casting.Barber;
                    case BarberLife.Apprentice: return Casting.Assistant;
                    case BarberLife.Owner: return Casting.Manager;
                    default: return 0;
                }
            }
            public override PoseKind Doing(RoomPerson q, long ms, out int frame)
            {
                if ((q.Role == BarberLife.Barber || q.Role == BarberLife.Apprentice) && q.Posture > 0 && !q.Walking)
                {
                    PoseKind pose = q.Posture == BarberLife.PostureCut ? PoseKind.Scissors : (q.Posture == BarberLife.PostureRazor ? PoseKind.Razor : PoseKind.Towel);
                    frame = Posing.FrameAt(pose, 0, (ms + q.Id * 230) / 1000.0);
                    return pose;
                }
                return base.Doing(q, ms, out frame);
            }
        }

        static void BarberFloor(Iso g, Interior r)
        {
            Squares(g, 0, 0, r.W, r.D, 1.0, C(Ramp.White, 3), C(Ramp.Dark, 2), C(Ramp.Stone, 2));                     // the black and white floor of the old shops
            Rug(g, 8.0, 4.2, 3.0, 5.6, Ramp.Red, Ramp.Cream);                                                            // a runner from the door to the chairs
            Rug(g, 14.2, 2.6, 3.4, 1.8, Ramp.Pine, Ramp.Cream);                                                          // under the waiting corner
            g.Top(r.DoorFrom, r.D - 0.85, 0, r.DoorTo - r.DoorFrom, 0.85, C(Ramp.Dark, 1));
            g.Top(r.DoorFrom + 0.15, r.D - 0.72, 0, r.DoorTo - r.DoorFrom - 0.3, 0.6, C(Ramp.Dark, 2));
        }

        // ---------- the far walls ----------

        static void BarberWallThing(Iso g, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            int cols = (int)Math.Round((w.B - w.A) * Iso.HW);
            switch (w.Kind)
            {
                case BarberThing.Mirror:
                    quad(w.A - 0.08, w.B + 0.08, w.Z0 - 2, w.Z1 + 2, C(Ramp.Wood, 1));                                  // the frame
                    quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Glass, 3));
                    quad(w.A, w.B, w.Z0, w.Z0 + (w.Z1 - w.Z0) * 0.5, C(Ramp.Glass, 2));
                    quad(w.A + 0.15, w.A + 0.38, w.Z0 + 2, w.Z1 - 2, C(Ramp.White, 3));                                  // two streaks of light
                    quad(w.A + 0.5, w.A + 0.58, w.Z0 + 2, w.Z1 - 6, C(Ramp.White, 3));
                    quad(w.A - 0.12, w.B + 0.12, w.Z0 - 4, w.Z0 - 2, C(Ramp.Yellow, 1));
                    break;
                case BarberThing.Window:
                    quad(w.A - 0.1, w.B + 0.1, w.Z0 - 2, w.Z1 + 2, C(Ramp.White, 2));
                    quad(w.A - 0.18, w.B + 0.18, w.Z0 - 4, w.Z0 - 2, C(Ramp.Stone, 3));
                    break;
                case BarberThing.Shelf:
                    {
                        double z = w.Z0;
                        for (int row = 0; row < 2; row++, z += 11)
                        {
                            quad(w.A, w.B, z, z + 1.2, C(Ramp.Wood, 2));
                            for (double s = w.A + 0.12; s < w.B - 0.2; s += 0.3)
                            {
                                int h = City.Hash((int)(s * 10), row, 811);
                                Ramp[] cols0 = { Ramp.Red, Ramp.Blue, Ramp.Green, Ramp.Yellow, Ramp.Cream, Ramp.Orange };
                                double ht = 5 + h % 5;
                                quad(s, s + 0.17, z + 1.2, z + 1.2 + ht, C(cols0[(h >> 3) % cols0.Length], 2));
                                quad(s + 0.05, s + 0.12, z + 1.2 + ht, z + 2.4 + ht, C(Ramp.Dark, 2));
                            }
                        }
                        break;
                    }
                case BarberThing.Price:
                    {
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Dark, 1)); quad(w.A + 0.04, w.B - 0.04, w.Z0 + 1, w.Z1 - 1, C(Ramp.Dark, 2));
                        string[] lines = { Loc.T("CUT"), Loc.T("SHAVE"), Loc.T("BEARD") };
                        for (int k = 0; k < 3; k++) OnWall(g, w, lines[k], 2, 4 + k * 7, C(Ramp.Yellow, 3), 1);
                        break;
                    }
                case BarberThing.Clock:
                    {
                        g.Poly(C(Ramp.Wood, 1), Round(g, w, (w.A + w.B) / 2, (w.Z0 + w.Z1) / 2, 6.2));
                        g.Poly(C(Ramp.White, 3), Round(g, w, (w.A + w.B) / 2, (w.Z0 + w.Z1) / 2, 5.0));
                        break;
                    }
                case BarberThing.Sign:
                    {
                        Brand b = Brands.Find("valtessa");
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Dark, 1)); quad(w.A + 0.05, w.B - 0.05, w.Z0 + 1, w.Z1 - 1, C(Ramp.Red, 1));
                        string name = b.Name.ToUpperInvariant(), sub = Loc.T("BARBER");
                        OnWall(g, w, name, Math.Max(0, (cols - PixelFont.Width(name)) / 2), 3, C(Ramp.Cream, 3), 1);
                        OnWall(g, w, sub, Math.Max(0, (cols - PixelFont.Width(sub)) / 2), 10, C(Ramp.Yellow, 3), 1);
                        break;
                    }
                case BarberThing.Poster:
                    {
                        quad(w.A - 0.06, w.B + 0.06, w.Z0 - 1.5, w.Z1 + 1.5, C(Ramp.Wood, 1)); quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Cream, 3));
                        // three heads in profile, made of a few shapes: face, hair, a beard on the last one
                        for (int k = 0; k < 3; k++)
                        {
                            double s = w.A + 0.16 + k * (w.B - w.A - 0.2) / 3.0, z = w.Z0 + 14;
                            g.Poly(C(Ramp.Orange, 3), Round(g, w, s + 0.12, z, 4.5));
                            g.Poly(C(k == 0 ? Ramp.Dark : (k == 1 ? Ramp.Wood : Ramp.Red), 1), Round(g, w, s + 0.12, z + 2.4, 4.6));
                            if (k == 2) g.Poly(C(Ramp.Dark, 2), Round(g, w, s + 0.12, z - 3.0, 3.0));
                        }
                        break;
                    }
            }
        }

        // ---------- what is drawn every picture ----------

        static void BarberLive(Px p, Iso g, InteriorLife life, AnimFrame f)
        {
            double hour = f.Hour;
            bool night = hour < 6 || hour >= 19.5, dusk = !night && (hour < 7.5 || hour >= 17.5);
            foreach (WallThing w in life.Room.Walls)
            {
                if (w.Kind == BarberThing.Window)
                {
                    Outlook(g, w, hour);
                    if (!night) Glaze(p.G, dusk ? 0xFFC080 : 0xFFF4C8, dusk ? 26 : 34, g.Pt(0.2, w.A + 0.2, 0), g.Pt(0.2, w.B + 0.2, 0), g.Pt(2.6, w.B + 0.7, 0), g.Pt(2.6, w.A + 0.7, 0));
                }
                else if (w.Kind == BarberThing.Mirror && f.Level < 0.95)
                    Glaze(p.G, 0xFFF0C0, 18, g.Pt(w.A, 0.1, 18), g.Pt(w.B, 0.1, 18), g.Pt(w.B, 0.1, 46), g.Pt(w.A, 0.1, 46));
            }
            if (night || f.Level < 0.8)
                foreach (double ci in BarberInterior.StationI) LampGlow(p.G, g.X(ci, 3.0), g.Y(ci, 3.0, 34), 64, 70);
        }

        static bool BarberMoving(List<Item> items, Iso g, RoomThing t, Box3 box, AnimFrame f)
        {
            if (t.Kind != BarberThing.Steamer && t.Kind != BarberThing.TeaStand) return false;
            RoomThing tt = t;
            Sprite s = RoomSprite("bar" + t.Kind + "_" + t.Seed, delegate { return MakeBarberThing(tt); });
            int sx = g.X(t.I0, t.J0) - s.Ax, sy = g.Y(t.I0, t.J0, 0) - s.Ay;
            items.Add(Mk(ItemKind.Prop, box, sx - 6, sy - 40, sx + s.Bmp.Width + 6, sy + s.Bmp.Height + 6, delegate(Px p)
            {
                p.G.DrawImageUnscaled(s.Bmp, sx, sy);
                double top = tt.Kind == BarberThing.Steamer ? 30 : 26;
                for (int k = 0; k < 3; k++)
                {
                    long ph = f.Ms / 170 + k * 3;
                    int x = g.X(tt.CI, tt.CJ) + (int)((ph + k) % 3) - 1 + (k - 1) * 2, y = g.Y(tt.CI, tt.CJ, top) - 2 - (int)(ph % 6) * 2 - k * 2;
                    p.RA(x, y, 2, 2, C(Ramp.White, 3), 150 - (int)(ph % 6) * 18);
                }
            }));
            return true;
        }
    }
}
