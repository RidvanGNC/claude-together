// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The sports hall inside: the floor with its lines, the scoreboard, windows, pennants and doors, and what moves: the ball, the rings, the net, the cheering
    // (the furniture is in WorldArt.GymThings.cs).
    static partial class WorldArt
    {
        sealed class GymStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return Ramp.Cream; }
            public override Ramp Panel(Interior r) { return Ramp.Blue; }
            public override Ramp Rail(Interior r) { return Ramp.Slate; }
            public override void Floor(Iso g, Interior r) { GymFloor(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { GymWallThing(g, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { GymLive(p, g, (GymLife)life, f); }
            public override bool Moving(List<Item> items, Iso g, InteriorLife life, RoomThing t, Box3 box, AnimFrame f) { return GymThingItem(items, g, (GymLife)life, t, box, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeGymThing(t); }
            public override int Look(RoomPerson q) { return q.Role == GymLife.TeamA ? 11 : (q.Role == GymLife.TeamB ? 12 : (q.Role == GymLife.Referee ? 13 : 0)); }
            // the pupils in the stands wear the scarf of their side; a worker of the office keeps its own clothes
            public override CharacterLook Cast(RoomPerson q) { return q.Guest == null && q.Role == GymLife.Spectator ? Casting.Pupil(q.Style, GymLife.Backs(q) == 0 ? 0xE8362C : 0x2F7AE8) : base.Cast(q); }
            public override PoseKind Doing(RoomPerson q, long ms, out int frame)
            {
                PoseKind pose;
                if (q.Sitting && (q.Role == GymLife.Spectator || q.Guest != null))
                    pose = q.Posture == GymLife.FanJumps ? PoseKind.Cheer : q.Posture == GymLife.FanClaps ? PoseKind.Clap : q.Posture == GymLife.FanScarf ? (q.Guest == null ? PoseKind.Scarf : PoseKind.Clap)
                        : q.Posture == GymLife.FanStands ? PoseKind.ArmsUp : PoseKind.Sit;
                else if (q.Posture == 1) pose = PoseKind.Cheer;                    // the winners
                else if (q.Posture == 2) pose = PoseKind.Whistle;
                else
                {
                    pose = base.Doing(q, ms, out frame);
                    bool running = pose == PoseKind.Walk && (q.Role == GymLife.TeamA || q.Role == GymLife.TeamB) && (q.State == "play" || q.State == "out" || q.State == "back");
                    if (running) { pose = PoseKind.Run; frame = Posing.FrameAt(pose, q.Walked, 0); }
                    return pose;
                }
                frame = Posing.FrameAt(pose, 0, (ms + q.Id * 90) / 1000.0);
                return pose;
            }
            // those who jump up stand on the plank before their seat
            public override int SeatLift(RoomPerson q, PoseKind pose, CharacterLook look) { return q.Sitting && !Posing.Seated(pose) ? 2 : base.SeatLift(q, pose, look); }
        }

        // ---------- the floor ----------

        static void GymRing(Iso g, double ci, double cj, double ri, double rj, double from, double to, int rgb)
        {
            Point last = g.Pt(ci + Math.Cos(from) * ri, cj + Math.Sin(from) * rj, 0);
            for (int k = 1; k <= 40; k++)
            {
                double a = from + (to - from) * k / 40;
                Point next = g.Pt(ci + Math.Cos(a) * ri, cj + Math.Sin(a) * rj, 0);
                g.Line(last.X, last.Y, next.X, next.Y, rgb, 1);
                last = next;
            }
        }

        static void GymBox(Iso g, double i0, double j0, double i1, double j1, int rgb)
        {
            Point a = g.Pt(i0, j0, 0), b = g.Pt(i1, j0, 0), c = g.Pt(i1, j1, 0), d = g.Pt(i0, j1, 0);
            g.Line(a.X, a.Y, b.X, b.Y, rgb, 1); g.Line(b.X, b.Y, c.X, c.Y, rgb, 1); g.Line(c.X, c.Y, d.X, d.Y, rgb, 1); g.Line(d.X, d.Y, a.X, a.Y, rgb, 1);
        }

        /// <summary>Boards of two tones, the painted court of the basketball with its lanes and arcs, the yellow lines of the volleyball over it.</summary>
        static void GymFloor(Iso g, Interior r)
        {
            g.Top(0, 0, 0, r.W, r.D, C(Ramp.Sand, 2));
            int pale = Pal.Light(C(Ramp.Sand, 2), 0.18), warm = Pal.Light(C(Ramp.Sand, 2), -0.09), joint = Pal.Light(C(Ramp.Sand, 2), -0.18);
            for (int b = 0; b * 0.35 < r.D; b++)
            {
                double j = b * 0.35, high = Math.Min(0.35, r.D - j);
                for (double i = -(City.Hash(b, 1, 371) % 24) / 10.0; i < r.W; i += 2.4)
                {
                    double a = Math.Max(0, i), z = Math.Min(r.W, i + 2.4);
                    if (z <= a) continue;
                    int tone = City.Hash(b, (int)(i * 10), 372) % 4;
                    if (tone == 0) g.Top(a, j, 0, z - a, high, pale); else if (tone == 1) g.Top(a, j, 0, z - a, high, warm);
                    g.Line(g.X(a, j), g.Y(a, j, 0), g.X(a, j + high), g.Y(a, j + high, 0), joint, 1);
                }
                g.Line(g.X(0, j), g.Y(0, j, 0), g.X(r.W, j), g.Y(r.W, j, 0), joint, 1);
            }
            double i0 = GymInterior.CourtI0, i1 = GymInterior.CourtI1, j0 = GymInterior.CourtJ0, j1 = GymInterior.CourtJ1, mi = GymInterior.MidI, mj = GymInterior.MidJ;
            // the painted lanes under the rings and the middle circle
            foreach (bool east in new[] { false, true })
            {
                double from = east ? i1 - 2.9 : i0;
                g.Top(from, mj - 1.25, 0, 2.9, 2.5, C(east ? Ramp.Blue : Ramp.Red, 2));
            }
            g.Poly(C(Ramp.Blue, 2), CircleOnFloor(g, mi, mj, 0.95));
            // the yellow lines of the volleyball
            int yellow = C(Ramp.Yellow, 2);
            GymBox(g, mi - 6.0, mj - 3.4, mi + 6.0, mj + 3.4, yellow);
            foreach (double i in new[] { mi - 2.0, mi + 2.0 }) g.Line(g.X(i, mj - 3.4), g.Y(i, mj - 3.4, 0), g.X(i, mj + 3.4), g.Y(i, mj + 3.4, 0), yellow, 1);
            // the white lines of the basketball
            int white = C(Ramp.White, 3);
            GymBox(g, i0, j0, i1, j1, white); GymBox(g, i0 + 0.04, j0 + 0.04, i1 - 0.04, j1 - 0.04, white);
            g.Line(g.X(mi, j0), g.Y(mi, j0, 0), g.X(mi, j1), g.Y(mi, j1, 0), white, 1);
            GymRing(g, mi, mj, 0.95, 0.95, 0, Math.PI * 2, white);
            foreach (bool east in new[] { false, true })
            {
                double end = east ? i1 : i0, inward = east ? -1 : 1, ring = east ? GymInterior.HoopEI : GymInterior.HoopWI;
                double from = east ? i1 - 2.9 : i0;
                GymBox(g, from, mj - 1.25, from + 2.9, mj + 1.25, white);
                GymRing(g, end + inward * 2.9, mj, 0.9, 0.9, east ? Math.PI / 2 : -Math.PI / 2, east ? Math.PI * 1.5 : Math.PI / 2, white);
                // the arc of the three points
                double radius = GymLife.ThreeLine, reach = Math.Asin(Math.Min(1, 3.2 / radius));
                GymRing(g, ring, mj, radius, radius, east ? Math.PI - reach : -reach, east ? Math.PI + reach : reach, white);
                double edge = ring + inward * Math.Cos(reach) * radius;
                foreach (double j in new[] { mj - 3.2, mj + 3.2 }) g.Line(g.X(end, j), g.Y(end, j, 0), g.X(edge, j), g.Y(edge, j, 0), white, 1);
            }
            g.Top(r.DoorFrom, r.D - 0.7, 0, r.DoorTo - r.DoorFrom, 0.7, C(Ramp.Slate, 0));
            g.Top(r.DoorFrom + 0.12, r.D - 0.58, 0, r.DoorTo - r.DoorFrom - 0.24, 0.46, C(Ramp.Slate, 1));
            g.Top(17.8, 11.4, 0, 2.2, 2.6, C(Ramp.Concrete, 2));
        }

        static Point[] CircleOnFloor(Iso g, double ci, double cj, double radius)
        {
            Point[] pts = new Point[32];
            for (int k = 0; k < pts.Length; k++) { double a = k * Math.PI / 16; pts[k] = g.Pt(ci + Math.Cos(a) * radius, cj + Math.Sin(a) * radius, 0); }
            return pts;
        }

        // ---------- the far walls ----------

        static void GymWallThing(Iso g, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            int cols = (int)Math.Round((w.B - w.A) * Iso.HW);
            switch (w.Kind)
            {
                case GymThing.Window:
                    quad(w.A - 0.08, w.B + 0.08, w.Z0 - 2, w.Z1 + 2, C(Ramp.White, 2));
                    quad(w.A - 0.12, w.B + 0.12, w.Z0 - 3.4, w.Z0 - 2, C(Ramp.White, 3));
                    break;
                case GymThing.Clock:
                    quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Slate, 0));
                    quad(w.A + 0.06, w.B - 0.06, w.Z0 + 1.5, w.Z1 - 1.5, C(Ramp.White, 3));
                    break;
                case GymThing.Pennants:                                          // a string of little flags in the colours of the school's teams
                    {
                        Ramp[] cloth = { Ramp.Red, Ramp.Yellow, Ramp.Blue, Ramp.Green, Ramp.Orange };
                        double last = w.A, lastZ = w.Z1;
                        for (int k = 0; k <= 8; k++)
                        {
                            double s = w.A + k * (w.B - w.A) / 8, z = w.Z1 - Math.Sin(Math.PI * k / 8.0) * 4;
                            if (k > 0)
                            {
                                Point a = OnFar(g, w, last, lastZ), b = OnFar(g, w, s, z);
                                g.Poly(C(cloth[k % cloth.Length], 2), a, b, OnFar(g, w, (last + s) / 2, (lastZ + z) / 2 - 8));
                                g.Line(a.X, a.Y, b.X, b.Y, C(Ramp.Dark, 2), 1);
                            }
                            last = s; lastZ = z;
                        }
                        break;
                    }
                case GymThing.Door:                                              // the doors of the changing rooms
                    {
                        quad(w.A - 0.07, w.B + 0.07, 0, w.Z1 + 1.5, C(Ramp.Steel, 0));
                        quad(w.A, w.B, 0, w.Z1, C(w.Seed == 0 ? Ramp.Red : Ramp.Blue, 2));
                        quad(w.A + 0.12, w.B - 0.12, 4, 14, C(w.Seed == 0 ? Ramp.Red : Ramp.Blue, 1));
                        quad(w.A + 0.25, w.B - 0.25, 19, 29, C(Ramp.Glass, 1));
                        quad(w.B - 0.22, w.B - 0.14, 15, 18, C(Ramp.Yellow, 3));
                        string label = (w.Seed + 1).ToString();
                        OnWall(g, w, label, (cols - PixelFont.Width(label)) / 2, 8, C(Ramp.White, 3), 1);
                        if (w.Seed == 0)
                        {
                            // one sign over both doors
                            WallThing both = new WallThing(); both.North = w.North; both.A = w.A; both.B = w.B + 1.35; both.Z0 = w.Z1 + 3; both.Z1 = w.Z1 + 11;
                            quad(both.A, both.B, both.Z0, both.Z1, C(Ramp.Slate, 0));
                            string text = Loc.T("CHANGING");
                            OnWall(g, both, text, ((int)Math.Round((both.B - both.A) * Iso.HW) - PixelFont.Width(text)) / 2, 2, C(Ramp.White, 3), 1);
                        }
                        break;
                    }
                case GymThing.Scoreboard:
                    quad(w.A - 0.12, w.B + 0.12, w.Z0 - 2, w.Z1 + 1.5, C(Ramp.Slate, 1));
                    quad(w.A, w.B, w.Z0, w.Z1, 0x0C0E16);
                    break;
            }
        }

        /// <summary>The windows and the clock, the scoreboard with the game, the score and the time left, and the shadow of the ball on the floor.</summary>
        static void GymLive(Px p, Iso g, GymLife hall, AnimFrame f)
        {
            foreach (WallThing w in hall.Room.Walls)
            {
                if (w.Kind == GymThing.Window) Outlook(g, w, f.Hour);
                else if (w.Kind == GymThing.Clock) ClockHands(p, g, w, f.Hour);
                else if (w.Kind == GymThing.Scoreboard)
                {
                    int cols = (int)Math.Round((w.B - w.A) * Iso.HW);
                    // the title: the game that is on, that it is over, or the break (in turns with the game that comes next)
                    Game shown = hall.Now == Game.Break ? hall.Next : hall.Now;
                    string name = Loc.T(shown == Game.Volleyball ? "VOLLEYBALL" : "BASKETBALL");
                    string title = hall.Now == Game.Practice ? Loc.T("PRACTICE") : hall.Ending > 0 ? Loc.T("FULL TIME") : hall.Now == Game.Break && (f.Ms / 2500) % 2 == 0 ? Loc.T("BREAK") : name;
                    if (hall.Ending <= 0 || (f.Ms / 350) % 3 != 0) OnWall(g, w, title, (cols - PixelFont.Width(title)) / 2, 2, hall.Ending > 0 ? Pal.NeonRed : Pal.NeonYellow, 1);
                    if (hall.Now == Game.Practice) continue;
                    string a = hall.Score[0].ToString("00"), b = hall.Score[1].ToString("00");
                    OnWall(g, w, a, 8, 10, Pal.NeonRed, 2);
                    OnWall(g, w, b, cols - 8 - PixelFont.Width(b) * 2, 10, Pal.NeonBlue, 2);
                    // the clock counts whole seconds still to go, so it shows nought exactly when the game ends
                    int left = (int)Math.Ceiling(Math.Max(0, hall.Left) - 0.001);
                    string time = (left / 60).ToString("0") + ":" + (left % 60).ToString("00");
                    OnWall(g, w, time, (cols - PixelFont.Width(time)) / 2, 12, hall.Ending > 0 ? Pal.NeonRed : hall.Now == Game.Break ? Pal.NeonGreen : 0xFFFFFF, 1);
                }
            }
            GymBall ball = hall.ball;
            int r = Math.Max(1, 4 - (int)(ball.Z / 12));
            p.RA(g.X(ball.I, ball.J) - r, g.Y(ball.I, ball.J, 0) - 1, r * 2, 2, 0x000000, 70);
        }

        // ---------- the things that are drawn every picture ----------

        static bool GymThingItem(List<Item> items, Iso g, GymLife hall, RoomThing t, Box3 box, AnimFrame f)
        {
            if (t.Kind == GymThing.Court)
            {
                // the ball is drawn where it is, sorted among the players
                GymBall b = hall.ball;
                int x = g.X(b.I, b.J), y = g.Y(b.I, b.J, b.Z);
                bool volley = hall.Now == Game.Volleyball || (hall.Now == Game.Break && hall.Next == Game.Volleyball);
                long spin = b.Flying ? f.Ms / 90 : 0;
                items.Add(Mk(ItemKind.Walker, new Box3(b.I - 0.1, b.I + 0.1, b.J - 0.05, b.J + 0.15, b.Z, b.Z + 5), x - 5, y - 8, x + 6, y + 3, delegate(Px p)
                {
                    int edge = C(Ramp.Dark, 1), body = volley ? C(Ramp.White, 3) : C(Ramp.Orange, 2);
                    p.R(x - 2, y - 6, 5, 7, edge); p.R(x - 3, y - 5, 7, 5, edge);
                    p.R(x - 2, y - 5, 5, 5, body);
                    if (volley)
                    {
                        if (spin % 2 == 0) { p.R(x - 2, y - 4, 5, 1, C(Ramp.Blue, 2)); p.R(x - 1, y - 2, 4, 1, C(Ramp.Yellow, 2)); }
                        else { p.R(x - 1, y - 5, 1, 5, C(Ramp.Blue, 2)); p.R(x + 1, y - 5, 1, 4, C(Ramp.Yellow, 2)); }
                    }
                    else
                    {
                        p.R(x - 2, y - 5, 2, 2, C(Ramp.Orange, 3));
                        if (spin % 2 == 0) p.R(x - 2, y - 3, 5, 1, C(Ramp.Wood, 0)); else p.R(x, y - 5, 1, 5, C(Ramp.Wood, 0));
                    }
                }));
                return true;
            }
            if (t.Kind == GymThing.Net)
            {
                if (!hall.NetUp) return true;
                RoomThing tt = t;
                items.Add(MkBox(g, ItemKind.Prop, box, delegate(Px p)
                {
                    double i = GymInterior.MidI, top = GymInterior.NetHigh, low = top - 10;
                    Glaze(p.G, C(Ramp.White, 3), 36, g.Pt(i, tt.J0, top), g.Pt(i, tt.J1, top), g.Pt(i, tt.J1, low), g.Pt(i, tt.J0, low));
                    for (double j = tt.J0; j < tt.J1; j += 0.24) g.Line(g.X(i, j), g.Y(i, j, top), g.X(i, j), g.Y(i, j, low), C(Ramp.Dark, 3), 1);
                    for (double z = low; z < top; z += 3.4) g.Line(g.X(i, tt.J0), g.Y(i, tt.J0, z), g.X(i, tt.J1), g.Y(i, tt.J1, z), C(Ramp.Dark, 3), 1);
                    g.Line(g.X(i, tt.J0), g.Y(i, tt.J0, top), g.X(i, tt.J1), g.Y(i, tt.J1, top), C(Ramp.White, 3), 2);
                }));
                return true;
            }
            if (t.Kind == GymThing.Rim)
            {
                RoomThing tt = t;
                items.Add(MkBox(g, ItemKind.Prop, box, delegate(Px p)
                {
                    double ci = tt.CI, cj = tt.CJ, high = GymInterior.RimHigh, ring = 0.2;
                    bool east = tt.Seed == 1;
                    g.Line(g.X(east ? ci + ring : ci - ring, cj), g.Y(east ? ci + ring : ci - ring, cj, high), g.X(east ? 16.75 : 3.25, cj), g.Y(east ? 16.75 : 3.25, cj, high), C(Ramp.Orange, 1), 2);
                    Point last = g.Pt(ci + ring, cj, high);
                    for (int k = 1; k <= 12; k++)
                    {
                        double a = k * Math.PI / 6;
                        Point next = g.Pt(ci + Math.Cos(a) * ring, cj + Math.Sin(a) * ring, high);
                        g.Line(last.X, last.Y, next.X, next.Y, C(Ramp.Orange, 2), 1);
                        if (k % 2 == 0) { Point low = g.Pt(ci + Math.Cos(a) * ring * 0.55, cj + Math.Sin(a) * ring * 0.55, high - 7); g.Line(next.X, next.Y, low.X, low.Y, C(Ramp.White, 2), 1); }
                        last = next;
                    }
                }));
                return true;
            }
            return false;
        }
    }
}
