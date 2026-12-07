// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // What stands in the houses of the zoo: pools and glass cases with their animals, the birds of the aviary, the clinic's pens and table, the shop's and the café's furniture.
    static partial class WorldArt
    {
        // adds the picture of a thing, with something drawn over it every picture
        static void ZooRoomItem(List<Item> items, Iso g, Interior r, RoomThing t, Box3 box, int above, Action<Px> over)
        {
            RoomThing tt = t;
            Sprite s = RoomSprite("t" + (int)r.Kind + "_" + r.Variant + "_" + t.Kind + "_" + t.Seed + "_" + (int)((t.I1 - t.I0) * 100) + "x" + (int)((t.J1 - t.J0) * 100) + "x" + (int)t.Z1, delegate { return MakeZooRoomThing(r, tt); });
            int sx = g.X(t.I0, t.J0) - s.Ax, sy = g.Y(t.I0, t.J0, 0) - s.Ay;
            items.Add(Mk(ItemKind.Prop, box, sx, sy - above, sx + s.Bmp.Width, sy + s.Bmp.Height, delegate(Px p) { p.G.DrawImageUnscaled(s.Bmp, sx, sy); if (over != null) over(p); }));
        }

        static bool ZooRoomMoving(List<Item> items, Iso g, ZooHouseLife life, RoomThing t, Box3 box, AnimFrame f)
        {
            Interior r = life.Room;
            double time = f.Ms / 1000.0;
            switch (t.Kind)
            {
                case ZooThing.Pool:
                    ZooRoomItem(items, g, r, t, box, 40, delegate(Px p) { PoolLife(p, new Iso(p, g.Ox, g.Oy), t, time); });
                    return true;
                case ZooThing.Tank:
                    ZooRoomItem(items, g, r, t, box, 10, delegate(Px p) { CaseLife(p, new Iso(p, g.Ox, g.Oy), t, time); });
                    return true;
                case ZooThing.Column:
                    ZooRoomItem(items, g, r, t, box, 10, delegate(Px p) { ColumnLife(p, new Iso(p, g.Ox, g.Oy), t, time); });
                    return true;
                case ZooThing.ExamTable:
                    ZooRoomItem(items, g, r, t, box, 40, delegate(Px p)
                    {
                        // somebody new on the table every minute and a half
                        int turn = (int)(life.Now / 90) % 4;
                        AnimalKind kind = turn == 0 ? AnimalKind.Monkey : turn == 1 ? AnimalKind.Penguin : turn == 2 ? AnimalKind.Deer : AnimalKind.Tortoise;
                        AnimalPose pose = kind == AnimalKind.Monkey ? AnimalPose.Sit : kind == AnimalKind.Deer ? AnimalPose.Sleep : AnimalPose.Stand;
                        if (life.Now < ZooHouseLife.OpenFrom * 3600 || life.Now >= ZooHouseLife.OpenTo * 3600) return;
                        Iso on = new Iso(p, g.Ox, g.Oy);
                        DrawAnimal(p, AnimalLook.Of(kind, 3 + turn, false, true), pose, AnimalMotion.FrameAt(kind, pose, 0, time), 1, on.X(t.CI, t.CJ), on.Y(t.CI, t.CJ, t.Z1), false);
                    });
                    return true;
                case ZooThing.Pen:
                    ZooRoomItem(items, g, r, t, box, 40, delegate(Px p) { PenLife(p, new Iso(p, g.Ox, g.Oy), t, time, life.Now); });
                    return true;
                case ZooThing.Toy:
                    ZooRoomItem(items, g, r, t, box, 50, delegate(Px p)
                    {
                        Iso on = new Iso(p, g.Ox, g.Oy);
                        DrawAnimal(p, AnimalLook.Of(AnimalKind.Giraffe, 5, false, true), AnimalPose.Stand, 0, 1, on.X(t.CI, t.CJ), on.Y(t.CI, t.CJ, 4), false);
                    });
                    return true;
                case ZooThing.Tree:
                    {
                        ZooRoomItem(items, g, r, t, box, 0, null);
                        if (life.Now >= 20 * 3600 || life.Now < 6 * 3600) return true;
                        // two birds that circle each tree
                        for (int k = 0; k < 2; k++)
                        {
                            double a = time * (0.55 + 0.13 * ((t.Seed + k) % 3)) * (k == 0 ? 1 : -1) + t.Seed * 1.7 + k * 2.9;
                            double i = t.CI + Math.Cos(a) * (1.6 + k * 0.5), j = t.CJ + Math.Sin(a) * (1.1 + k * 0.3), z = 40 + k * 9 + Math.Sin(a * 2.3) * 5;
                            i = Math.Max(0.4, Math.Min(r.W - 0.4, i)); j = Math.Max(0.4, Math.Min(r.D - 0.4, j));
                            int colour = (t.Seed * 2 + k) % 4, x = g.X(i, j), y = g.Y(i, j, z);
                            bool up = ((int)(time * 8 + t.Seed + k) & 1) == 0;
                            items.Add(Mk(ItemKind.Prop, new Box3(i - 0.1, i + 0.1, j - 0.1, j + 0.1, z, z + 5), x - 7, y - 5, x + 8, y + 5, delegate(Px p) { ZooBird(p, x, y, colour, up, true); }));
                        }
                        return true;
                    }
                case ZooThing.Perch:
                    ZooRoomItem(items, g, r, t, box, 12, delegate(Px p)
                    {
                        Iso on = new Iso(p, g.Ox, g.Oy);
                        for (int k = 0; k < 3; k++)
                        {
                            double i = t.I0 + 0.35 + k * 0.55;
                            bool bob = (time + k * 1.3 + t.Seed) % 5 < 0.5;
                            ZooBird(p, on.X(i, t.CJ), on.Y(i, t.CJ, t.Z1 + (bob ? 3 : 2)), (t.Seed + k) % 4, false, false);
                        }
                    });
                    return true;
            }
            return false;
        }

        static void ZooBird(Px p, int x, int y, int colour, bool up, bool flying)
        {
            Ramp body = colour == 0 ? Ramp.Red : colour == 1 ? Ramp.Blue : colour == 2 ? Ramp.Yellow : Ramp.Green;
            if (flying)
            {
                p.R(x - 2, y - 1, 5, 3, C(body, 2)); p.R(x + 3, y - 2, 2, 2, C(body, 3)); p.P(x + 5, y - 1, C(Ramp.Orange, 2));
                p.R(x - 5, y, 3, 1, C(body, 1));
                p.R(x - 2, up ? y - 4 : y + 2, 3, 3, C(body, 1));
            }
            else
            {
                p.R(x - 2, y - 4, 4, 5, C(body, 2)); p.R(x - 1, y - 7, 3, 3, C(body, 3)); p.P(x + 2, y - 6, C(Ramp.Orange, 2)); p.P(x + 1, y - 6, 0x101018);
                p.R(x - 2, y + 1, 1, 3, C(body, 1)); p.R(x - 2, y - 3, 2, 3, C(body, 1));
            }
        }

        // who lives in a pool: crocodiles, tortoises, small fish, flamingos
        static void PoolLife(Px p, Iso g, RoomThing t, double time)
        {
            if (t.Seed == 2)
            {
                for (int k = 0; k < 5; k++)
                {
                    double i = t.I0 + 0.6 + (k * 0.9 + Math.Sin(time * 0.6 + k * 2) * 0.35), j = t.CJ + Math.Sin(time * 0.43 + k * 1.4) * 0.5;
                    int x = g.X(i, j), y = g.Y(i, j, t.Z1 - 1);
                    p.R(x - 2, y, 4, 2, C(k % 2 == 0 ? Ramp.Orange : Ramp.Yellow, 2)); p.P(x - 3, y + 1, C(Ramp.Orange, 1));
                }
                return;
            }
            AnimalKind kind = t.Seed == 0 ? AnimalKind.Crocodile : t.Seed == 1 ? AnimalKind.Tortoise : AnimalKind.Flamingo;
            if (t.Seed != 1)
                for (int k = 0; k < 14; k++)
                {
                    // short lines of light that drift over the water
                    double from = t.Seed == 0 ? t.I0 + (t.I1 - t.I0) * 0.42 : t.I0 + 0.4, wide = t.I1 - 0.7 - from;
                    double i = from + (City.Hash(k, 9, 255) % 100 / 100.0 * wide + time * 0.12) % wide, j = t.J0 + 0.4 + City.Hash(k, 10, 255) % 100 / 100.0 * (t.J1 - t.J0 - 0.8);
                    if ((time * 0.7 + k * 0.37) % 2 < 1.3) g.Line(g.X(i, j), g.Y(i, j, 2), g.X(i + 0.28, j), g.Y(i + 0.28, j, 2), C(Ramp.Sea, 3), 1);
                }
            int count = t.Seed == 0 ? 2 : t.Seed == 1 ? 3 : 4;
            // from the far one to the near one, so that the nearer covers the farther
            for (int k = 0; k < count; k++)
            {
                double share = (t.I1 - t.I0 - 1.2) / count, home = t.I0 + 0.6 + share * (k + 0.5);
                double j = t.J0 + 1.2 + (k % 2) * (t.J1 - t.J0 - 2.2);
                double speed = t.Seed == 1 ? 0.07 : t.Seed == 0 ? 0.05 : 0.11, sway = t.Seed == 2 ? 0.4 : Math.Max(0.1, share * 0.2);
                double phase = time * speed / sway + k * 2.1, i = home + Math.Sin(phase) * sway;
                bool resting = Math.Abs(Math.Cos(phase)) < 0.45;
                AnimalPose pose = t.Seed == 0 ? (resting ? AnimalPose.Sleep : AnimalPose.Walk) : resting ? AnimalPose.Eat : AnimalPose.Walk;
                int heading = Posing.Heading(Math.Cos(phase) >= 0 ? 1 : -1, 0.25);
                DrawAnimal(p, AnimalLook.Of(kind, 7 + k * 5, k % 2 == 0, t.Seed == 1 && k == 2), pose, AnimalMotion.FrameAt(kind, pose, (i - home) + phase * 0.2, time + k), heading, g.X(i, j), g.Y(i, j, 2), false);
            }
        }

        // the snake or the lizard of a glass case, and the glass over it
        static void CaseLife(Px p, Iso g, RoomThing t, double time)
        {
            int colour = C(t.Seed == 0 ? Ramp.Yellow : Ramp.Red, 2), mark = C(t.Seed == 0 ? Ramp.Wood : Ramp.Dark, 1);
            Point last = g.Pt(t.I0 + 0.4, t.CJ, 15);
            for (int k = 1; k <= 20; k++)
            {
                double i = t.I0 + 0.4 + k * (t.I1 - t.I0 - 0.9) / 20, j = t.CJ + Math.Sin(k * 0.6 + time * 0.35 + t.Seed) * 0.28;
                Point next = g.Pt(i, j, 15 + (k > 17 ? (k - 17) * 1.4 : 0));
                g.Line(last.X, last.Y, next.X, next.Y, k % 4 < 1 ? mark : colour, 3);
                last = next;
            }
            p.R(last.X - 1, last.Y - 2, 4, 3, colour); p.P(last.X + 1, last.Y - 2, 0x101018);
            Point a = g.Pt(t.I0, t.J1, 13), b = g.Pt(t.I1, t.J1, 13), c = g.Pt(t.I1, t.J1, t.Z1 - 1), d = g.Pt(t.I0, t.J1, t.Z1 - 1);
            Glaze(p.G, 0xCFEFFF, 40, a, b, c, d);
            Glaze(p.G, 0xCFEFFF, 40, b, g.Pt(t.I1, t.J0, 13), g.Pt(t.I1, t.J0, t.Z1 - 1), c);
        }

        // fish that circle in a round tank, higher and lower ones, behind its glass
        static void ColumnLife(Px p, Iso g, RoomThing t, double time)
        {
            for (int k = 0; k < 14; k++)
            {
                double a = time * (0.5 + (k % 3) * 0.12) * (t.Seed == 0 ? 1 : -1) + k * 0.9, rad = 0.32 + (k % 4) * 0.08;
                double i = t.CI + Math.Cos(a) * rad, j = t.CJ + Math.Sin(a) * rad, z = 14 + (k * 7) % 24 + Math.Sin(time + k) * 1.5;
                int x = g.X(i, j), y = g.Y(i, j, z), way = -Math.Sin(a) * (t.Seed == 0 ? 1 : -1) >= 0 ? 1 : -1;
                Ramp body = t.Seed == 0 ? (k % 3 == 0 ? Ramp.Orange : Ramp.Yellow) : (k % 3 == 0 ? Ramp.White : Ramp.Steel);
                p.R(x - 2, y - 1, 5, 3, C(body, 2)); p.R(x - way * 4, y - 1, 2, 3, C(body, 1)); p.P(x + way * 2, y, 0x101018);
            }
            // a glint down the glass
            Point top = g.Pt(t.I0 + 0.25, t.J1 - 0.15, t.Z1 - 4), low = g.Pt(t.I0 + 0.25, t.J1 - 0.15, 12);
            p.RA(top.X, top.Y, 3, Math.Max(1, low.Y - top.Y), 0xFFFFFF, 70);
        }

        // somebody who gets better in a pen, behind the bars of its front
        static void PenLife(Px p, Iso g, RoomThing t, double time, double now)
        {
            AnimalKind kind = t.Seed == 0 ? AnimalKind.Deer : t.Seed == 1 ? AnimalKind.Monkey : t.Seed == 2 ? AnimalKind.Penguin : AnimalKind.Tortoise;
            double clock = now % 86400;
            bool night = clock >= 20 * 3600 || clock < 6 * 3600;
            int what = (int)(time / 11 + t.Seed * 3) % 3;
            AnimalPose pose = night || what == 0 ? AnimalPose.Sleep : what == 1 ? AnimalPose.Stand : AnimalPose.Eat;
            DrawAnimal(p, AnimalLook.Of(kind, 11 + t.Seed, false, true), pose, AnimalMotion.FrameAt(kind, pose, 0, time), t.Seed % 2 == 0 ? 0 : 2, g.X(t.CI, t.CJ), g.Y(t.CI, t.CJ, 2), true);
            int bar = C(Ramp.Steel, 2);
            for (double i = t.I0; i <= t.I1 + 0.01; i += (t.I1 - t.I0) / 8) { Point a = g.Pt(i, t.J1, 0), b = g.Pt(i, t.J1, t.Z1); g.Line(a.X, a.Y, b.X, b.Y, bar, 1); }
            Point c = g.Pt(t.I0, t.J1, t.Z1), d = g.Pt(t.I1, t.J1, t.Z1);
            g.Line(c.X, c.Y, d.X, d.Y, C(Ramp.Steel, 3), 2);
        }

        static Sprite MakeZooRoomThing(Interior r, RoomThing t)
        {
            switch (t.Kind)
            {
                case ZooThing.Plant: return AsStationThing(t, RailThing.Plant);
                case ZooThing.Bin: return AsStationThing(t, RailThing.Bin);
                case ZooThing.Table: return AsStationThing(t, RailThing.Table);
                case ZooThing.Chair: return AsStationThing(t, RailThing.Chair);
                case ZooThing.ChairBack: return AsStationThing(t, RailThing.ChairBack);
                case ZooThing.Bar: return AsStationThing(t, RailThing.CafeBar);
            }
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            RayScene s = new RayScene();
            RMat steel = RMat.Of(Ramp.Steel, 2), wood = RMat.Of(Ramp.Wood, 2), dwood = RMat.Of(Ramp.Wood, 0), white = RMat.Of(Ramp.White, 3), stone = RMat.Of(Ramp.Stone, 2), dark = RMat.Of(Ramp.Dark, 1);
            switch (t.Kind)
            {
                case ZooThing.Bench:
                    s.Box(wood, 0, w, 1, v - 1, 5, 7.4);
                    for (double a = 3; a < w - 3; a += Math.Max(8, (w - 8) / 3)) s.Box(dark, a, a + 2, 3, v - 3, 0, 5);
                    s.Box(RMat.Of(Ramp.Wood, 1), 0, w, t.Seed == 0 ? v - 2 : 0.4, t.Seed == 0 ? v - 0.4 : 2, 7.4, h + 4);
                    break;
                case ZooThing.Sign:
                    s.Box(dwood, w / 2 - 1, w / 2 + 1, v / 2 - 1, v / 2 + 1, 0, h - 6);
                    s.Box(RMat.Of(Ramp.Pine, 1), 0, w, v / 2 - 1.2, v / 2 + 1.2, h - 8, h);
                    s.Box(white, 1.5, w - 1.5, v / 2 + 1.0, v / 2 + 1.6, h - 4, h - 2.6); s.Box(white, 1.5, w - 3.5, v / 2 + 1.0, v / 2 + 1.6, h - 6.6, h - 5.4);
                    break;
                case ZooThing.Pool:
                    {
                        // a low wall round water or earth, with what each one's keeper has put into it
                        bool flat = t.Seed == 3;
                        RMat rim = flat ? stone : t.Seed == 2 ? RMat.Of(Ramp.Blue, 2) : t.Seed == 1 ? wood : RMat.Of(Ramp.Slate, 2);
                        double high = flat ? 3 : t.Seed == 2 ? h : 6;
                        s.Box(RMat.Of(t.Seed == 1 ? Ramp.Sand : Ramp.Sea, t.Seed == 0 ? 1 : 2), 3, w - 3, 3, v - 3, 0, t.Seed == 2 ? h - 2 : 1.6);
                        if (t.Seed == 0)
                        {
                            // the bank with its rocks, reeds and a log half in the water
                            s.Box(RMat.Of(Ramp.Sand, 1), 3, w * 0.34, 3, v - 3, 0, 2.2);
                            s.Box(RMat.Of(Ramp.Sand, 0), w * 0.34, w * 0.38, 3, v - 3, 0, 1.9);
                            s.Sphere(RMat.Of(Ramp.Slate, 1), w * 0.08, v * 0.2, 1, 9, 0); s.Sphere(RMat.Of(Ramp.Stone, 1), w * 0.14, v * 0.16, 1, 6, 0); s.Sphere(RMat.Of(Ramp.Slate, 2), w * 0.9, v * 0.2, 0, 7, 0);
                            s.Frustum(RMat.Of(Ramp.Wood, 1), 'u', v * 0.78, 3.4, w * 0.24, w * 0.24, 3.4, 2.6, 8);
                            for (int k = 0; k < 16; k++)
                            {
                                double a = k < 9 ? 5 + City.Hash(k, 11, 247) % 26 : w - 26 + City.Hash(k, 12, 247) % 20, c = 5 + City.Hash(k, 13, 247) % 12;
                                s.Box(RMat.Of(k % 3 == 0 ? Ramp.Pine : Ramp.Leaf, 2), a, a + 1.2, c, c + 1.2, 2, 8 + City.Hash(k, 14, 247) % 9);
                            }
                            for (int k = 0; k < 6; k++) s.Sphere(RMat.Of(Ramp.Leaf, 2), w * 0.45 + City.Hash(k, 15, 249) % (int)(w * 0.45), 8 + City.Hash(k, 16, 249) % (int)(v - 16), 1.2, 3.2, 1.9);
                        }
                        if (t.Seed == 1)
                        {
                            // sand, a shelter of stones, a log, grass, lettuce and a water dish
                            for (int k = 0; k < 40; k++) s.Sphere(RMat.Of(k % 2 == 0 ? Ramp.Sand : Ramp.Wood, k % 2 == 0 ? 1 : 2), 6 + City.Hash(k, 5, 251) % (int)(w - 12), 6 + City.Hash(k, 6, 251) % (int)(v - 12), 1.2, 1.2 + k % 3 * 0.5);
                            s.Sphere(RMat.Of(Ramp.Slate, 2), w * 0.84, v * 0.26, 0, 11, 0); s.Sphere(RMat.Of(Ramp.Stone, 1), w * 0.74, v * 0.2, 0, 8, 0);
                            s.Frustum(RMat.Of(Ramp.Wood, 0), 'u', v * 0.18, 4, w * 0.1, w * 0.28, 3.4, 2.8, 8);
                            for (int k = 0; k < 9; k++)
                            {
                                double a = 8 + City.Hash(k, 7, 253) % (int)(w - 20), c = 8 + City.Hash(k, 8, 253) % (int)(v - 18);
                                for (int blade = 0; blade < 4; blade++) s.Box(RMat.Of(Ramp.Grass, blade % 2 == 0 ? 1 : 2), a + blade * 1.6, a + blade * 1.6 + 1, c + blade % 2, c + blade % 2 + 1, 1.6, 4 + blade % 3 * 1.6);
                            }
                            for (int k = 0; k < 5; k++) s.Sphere(RMat.Of(Ramp.Leaf, 3), w * 0.18 + k * 3.4, v * 0.74 + k % 2 * 3, 2, 3, 1.6);
                            s.Frustum(RMat.Of(Ramp.Stone, 1), 'z', w * 0.62, v * 0.72, 1.6, 2, 9, 9, 12); s.Frustum(RMat.Of(Ramp.Sea, 2), 'z', w * 0.62, v * 0.72, 3.4, 0.4, 7, 7, 12);
                        }
                        if (t.Seed == 2) for (int k = 0; k < 9; k++) s.Sphere(RMat.Of(k % 3 == 0 ? Ramp.Red : k % 3 == 1 ? Ramp.Orange : Ramp.Stone, 2), 8 + City.Hash(k, 3, 229) % (int)(w - 16), 6 + City.Hash(k, 4, 229) % (int)(v - 12), h - 3, 2.4);
                        s.Box(rim, 0, w, 0, 3, 0, high); s.Box(rim, 0, 3, 3, v - 3, 0, high); s.Box(rim, w - 3, w, 3, v - 3, 0, high); s.Box(rim, 0, w, v - 3, v, 0, high);
                        if (t.Seed == 1) for (double a = 2; a < w - 2; a += 14) { s.Box(dwood, a, a + 3, -0.4, 3.4, 0, high + 2); s.Box(dwood, a, a + 3, v - 3.4, v + 0.4, 0, high + 2); }
                        if (t.Seed == 0) for (int k = 0; k < 30; k++) s.Sphere(RMat.Of(k % 2 == 0 ? Ramp.Slate : Ramp.Stone, 1 + k % 2), k * w / 29.0, k % 3 == 0 ? 2 : v - 2, high - 1, 2.8);
                        if (flat) for (int k = 0; k < 18; k++) s.Sphere(RMat.Of(Ramp.Stone, k % 3), k * w / 17.0, k % 2 == 0 ? 1.5 : v - 1.5, 1, 3.4);
                        if (t.Seed == 0)
                        {
                            // a rail all round: they are crocodiles
                            for (double a = 1; a < w; a += (w - 2) / 8) { s.Box(steel, a - 0.6, a + 0.6, 0.8, 2.0, high, h + 4); s.Box(steel, a - 0.6, a + 0.6, v - 2.0, v - 0.8, high, h + 4); }
                            s.Box(steel, 0, w, 0.9, 1.9, h + 3, h + 4.4); s.Box(steel, 0, w, v - 1.9, v - 0.9, h + 3, h + 4.4);
                        }
                        return s.Render(true);
                    }
                case ZooThing.Tank:
                    s.Box(dwood, 0, w, 0, v, 0, 11); s.Box(wood, -0.8, w + 0.8, -0.8, v + 0.8, 11, 13);
                    s.Box(RMat.Of(Ramp.Sand, 2), 2, w - 2, 2, v - 2, 13, 14);
                    s.Sphere(RMat.Of(Ramp.Slate, 1), w * 0.24, v * 0.4, 14, 5, 14);
                    s.Box(dwood, w * 0.45, w * 0.8, v * 0.35, v * 0.45, 14, 16);
                    foreach (double a in new[] { 0.0, w - 1.4 }) foreach (double b in new[] { 0.0, v - 1.4 }) s.Box(steel, a, a + 1.4, b, b + 1.4, 13, h);
                    s.Box(dark, 0, w, 0, 1.2, h - 2, h); s.Box(dark, 0, 1.2, 0, v, h - 2, h); s.Box(dark, 0, w, v - 1.2, v, h - 2, h); s.Box(dark, w - 1.2, w, 0, v, h - 2, h);
                    break;
                case ZooThing.Column:
                    {
                        double c = w / 2, cv = v / 2, rad = w / 2 - 2;
                        s.Frustum(RMat.Of(Ramp.Slate, 1), 'z', c, cv, 0, 10, rad + 2, rad + 1, 20);
                        s.Frustum(RMat.Of(Ramp.Sea, 2), 'z', c, cv, 10, h - 16, rad, rad, 20);
                        s.Frustum(RMat.Of(Ramp.Slate, 1), 'z', c, cv, h - 6, 6, rad + 1.5, rad + 1.5, 20);
                        break;
                    }
                case ZooThing.Rock:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Sphere(RMat.Of(Ramp.Slate, 2), w * 0.45, v * 0.5, h * 0.25, w * 0.38, 0);
                    s.Sphere(RMat.Of(Ramp.Stone, 1), w * 0.65, v * 0.6, h * 0.2, w * 0.28, 0);
                    s.Sphere(RMat.Of(Ramp.Stone, 2), w * 0.42, v * 0.4, h * 0.65, w * 0.24);
                    break;
                case ZooThing.Tree:
                    {
                        double c = w / 2, cv = v / 2;
                        s.Shadow(c + 2, cv + 2, 14, 14);
                        s.Frustum(dwood, 'z', c, cv, 0, 28, 3.2, 2.0, 7);
                        s.Hull(dwood, c - 1, cv - 1, 20, c + 1, cv + 1, 20, c - 10, cv + 2, 31, c - 9, cv + 3, 31);
                        Ramp leaf = t.Seed % 3 == 0 ? Ramp.Pine : Ramp.Leaf;
                        s.Sphere(RMat.Of(leaf, 1), c, cv, 36, 11); s.Sphere(RMat.Of(leaf, 2), c - 8, cv + 3, 31, 7); s.Sphere(RMat.Of(Ramp.Grass, 2), c + 7, cv - 3, 33, 8); s.Sphere(RMat.Of(leaf, 2), c + 2, cv + 5, 43, 6);
                        for (int k = 0; k < 5; k++) s.Sphere(RMat.Of(t.Seed % 2 == 0 ? Ramp.Orange : Ramp.Red, 3), c - 9 + City.Hash(k, t.Seed, 231) % 19, cv + 6 + k % 3, 28 + City.Hash(t.Seed, k, 233) % 14, 1.4);
                        break;
                    }
                case ZooThing.Perch:
                    foreach (double a in new[] { 2.0, w - 4.0 }) s.Box(dwood, a, a + 2, v / 2 - 1, v / 2 + 1, 0, h);
                    s.Box(wood, 0, w, v / 2 - 1.2, v / 2 + 1.2, h - 2, h);
                    s.Box(dwood, w / 2 - 1, w / 2 + 1, v / 2 - 1, v / 2 + 1, 0, h - 2);
                    break;
                case ZooThing.ExamTable:
                    foreach (double a in new[] { 3.0, w - 5.0 }) foreach (double b in new[] { 3.0, v - 5.0 }) s.Box(steel, a, a + 2, b, b + 2, 0, h - 3);
                    s.Box(steel, 0, w, 0, v, h - 3, h); s.Box(RMat.Of(Ramp.Green, 3), 3, w - 3, 3, v - 3, h, h + 0.8);
                    s.Box(RMat.Of(Ramp.Steel, 1), 6, w - 6, 6, v - 6, 6, 7.4);
                    s.Frustum(steel, 'z', w - 3, 3, h, 18, 0.9, 0.9, 6); s.Sphere(RMat.Of(Ramp.Yellow, 3), w - 6, 5, h + 18, 3.4);
                    break;
                case ZooThing.Scale:
                    s.Box(dark, 0, w, 0, v, 0, 3); s.Box(steel, 1.5, w - 1.5, 1.5, v - 1.5, 3, 4.6);
                    s.Box(steel, 1, 2.6, 1, 2.6, 4, h + 12); s.Box(dark, 0.4, 8, 0.4, 3, h + 10, h + 16); s.Box(RMat.Lamp(Pal.NeonGreen), 2, 6.4, 2.8, 3.4, h + 11.5, h + 14.5);
                    break;
                case ZooThing.Pen:
                    {
                        s.Box(RMat.Of(Ramp.Yellow, 1), 2, w - 2, 2, v - 2, 0, 1.6);                                      // straw
                        for (int k = 0; k < 14; k++) s.Box(RMat.Of(Ramp.Yellow, 3), 4 + City.Hash(k, t.Seed, 235) % (int)(w - 12), 4 + City.Hash(t.Seed, k, 237) % (int)(v - 9), 4 + City.Hash(t.Seed, k, 237) % (int)(v - 9) + 1.2, 1.6, 2.2, 2.6);
                        s.Box(white, 0, w, 0, 2, 0, h + 8);
                        s.Box(steel, 0, 1.6, 2, v, 0, h); s.Box(steel, w - 1.6, w, 2, v, 0, h);
                        s.Box(RMat.Of(Ramp.Blue, 2), w - 10, w - 4, v - 9, v - 4, 1.6, 3.4);                              // the water bowl
                        s.Box(white, 4, 10, 1.8, 2.6, h, h + 6); s.Box(RMat.Of(Ramp.Red, 2), 5, 9, 2.4, 3.0, h + 2.4, h + 3.6);
                        return s.Render(true);
                    }
                case ZooThing.Cabinet:
                    s.Box(white, 0, w, 0, v, 0, h);
                    for (double b = 2; b < v - 8; b += (v - 4) / 3) { s.Box(RMat.Of(Ramp.Glass, 2), w - 0.4, w + 0.8, b, b + (v - 4) / 3 - 2, h - 13, h - 3); s.Box(steel, w, w + 1.4, b + 2, b + 3.4, 8, 11); }
                    for (double b = 4; b < v - 5; b += 7) s.Box(RMat.Of(City.Hash((int)b, t.Seed, 239) % 2 == 0 ? Ramp.Orange : Ramp.Blue, 2), 5, 10, b, b + 3.4, h, h + 6);
                    break;
                case ZooThing.Desk:
                    s.Box(wood, 0, w, 0, v, h - 3, h); s.Box(dwood, 2, 5, 2, v - 2, 0, h - 3); s.Box(dwood, w - 18, w - 2, 2, v - 2, 0, h - 3);
                    s.Box(dark, w * 0.28, w * 0.5, 4, 6, h + 3, h + 15); s.Box(RMat.Of(Ramp.Glass, 3), w * 0.29, w * 0.49, 3.4, 4.2, h + 4.4, h + 13.6);
                    s.Box(dark, w * 0.36, w * 0.42, 5, 8, h, h + 4);
                    s.Box(white, w * 0.62, w * 0.72, 8, 16, h, h + 1.2); s.Box(RMat.Of(Ramp.Red, 2), w * 0.8, w * 0.84, 8, 12, h, h + 5);
                    break;
                case ZooThing.FoodBench:
                    s.Box(steel, 0, w, 0, v, h - 3, h);
                    foreach (double a in new[] { 2.0, w / 2 - 1, w - 4.0 }) s.Box(RMat.Of(Ramp.Steel, 1), a, a + 2, 3, v - 3, 0, h - 3);
                    s.Box(RMat.Of(Ramp.Steel, 1), 2, w - 2, 3, v - 3, 5, 6.4);
                    // trays of fruit, fish and greens
                    for (int k = 0; k < 14; k++) s.Sphere(RMat.Of(k % 3 == 0 ? Ramp.Red : k % 3 == 1 ? Ramp.Yellow : Ramp.Orange, 2), 8 + (k % 7) * 4.2, 7 + (k / 7) * 6, h + 2, 2.4);
                    s.Box(dark, w * 0.4, w * 0.62, 3, v - 3, h, h + 1.6); for (int k = 0; k < 5; k++) s.Box(RMat.Of(Ramp.Steel, 3), w * 0.42 + k * 4, w * 0.42 + k * 4 + 2.4, 5, v - 6, h + 1.6, h + 2.8);
                    for (int k = 0; k < 8; k++) s.Sphere(RMat.Of(Ramp.Leaf, 2), w * 0.7 + (k % 4) * 6, 7 + (k / 4) * 8, h + 2, 3.2);
                    break;
                case ZooThing.Rail:
                    for (double a = 1; a < w; a += 22) s.Box(steel, a - 0.8, a + 0.8, v / 2 - 0.8, v / 2 + 0.8, 0, h);
                    s.Box(wood, 0, w, v / 2 - 1.6, v / 2 + 1.6, h - 2, h);
                    s.Box(steel, 0, w, v / 2 - 0.6, v / 2 + 0.6, h * 0.45, h * 0.45 + 1.2);
                    break;
                case ZooThing.Shelf:
                    {
                        // shelves of soft animals, cups and boxes
                        bool deep = v > w;
                        s.Box(dwood, 0, w, 0, v, 0, 4);
                        double len = deep ? v : w;
                        for (double z = 4; z < h; z += 11)
                        {
                            s.Box(wood, 0, w, 0, v, z, z + 1.4);
                            for (double a = 5; a < len - 4; a += 9)
                            {
                                int k = City.Hash((int)a, (int)z + t.Seed * 31, 241);
                                Ramp toy = k % 6 == 0 ? Ramp.Orange : k % 6 == 1 ? Ramp.Yellow : k % 6 == 2 ? Ramp.Sea : k % 6 == 3 ? Ramp.White : k % 6 == 4 ? Ramp.Wood : Ramp.Red;
                                double u = deep ? w / 2 + 2 : a, q = deep ? a : v / 2 + 2;
                                s.Sphere(RMat.Of(toy, 2), u, q, z + 4.6, 3.4); s.Sphere(RMat.Of(toy, 2), u, q, z + 8.6, 2.4);
                                s.Sphere(RMat.Of(toy, 1), u - 1.8, q, z + 10.2, 1.0); s.Sphere(RMat.Of(toy, 1), u + 1.8, q, z + 10.2, 1.0);
                            }
                        }
                        s.Box(dwood, 0, 1.6, 0, 1.6, 0, h); s.Box(dwood, w - 1.6, w, 0, 1.6, 0, h); s.Box(dwood, 0, 1.6, v - 1.6, v, 0, h);
                        break;
                    }
                case ZooThing.Rack:
                    s.Box(dark, w / 2 - 5, w / 2 + 5, v / 2 - 5, v / 2 + 5, 0, 2);
                    s.Box(steel, w / 2 - 1, w / 2 + 1, v / 2 - 1, v / 2 + 1, 0, h);
                    for (double z = 7; z < h - 2; z += 6)
                        for (double b = 4; b < v - 6; b += 7) s.Box(RMat.Of(City.Hash((int)b, (int)z, 243) % 3 == 0 ? Ramp.Blue : City.Hash((int)b, (int)z, 243) % 3 == 1 ? Ramp.Yellow : Ramp.Green, 3), w / 2 + 1, w / 2 + 2, b, b + 5, z, z + 4.4);
                    break;
                case ZooThing.Till:
                    s.Box(RMat.Of(Ramp.Green, 1), 0, w, 0, v, 0, h - 3); s.Box(wood, -0.8, w + 0.8, -0.8, v + 0.8, h - 3, h);
                    s.Box(dark, w * 0.18, w * 0.34, 4, v - 5, h, h + 5); s.Box(RMat.Of(Ramp.Glass, 3), w * 0.2, w * 0.32, v - 5.2, v - 4.4, h + 5, h + 10);
                    for (int k = 0; k < 4; k++) { s.Sphere(RMat.Of(k % 2 == 0 ? Ramp.Orange : Ramp.White, 2), w * 0.55 + k * 8, v / 2, h + 3, 3); s.Sphere(RMat.Of(k % 2 == 0 ? Ramp.Orange : Ramp.White, 2), w * 0.55 + k * 8, v / 2, h + 6.4, 2); }
                    break;
                case ZooThing.Toy:
                    s.Box(RMat.Of(Ramp.Red, 2), 0, w, 0, v, 0, 4);
                    return s.Render(true);
                default:
                    s.Box(steel, 0, w, 0, v, 0, Math.Max(2, h));
                    break;
            }
            return s.Render(true);
        }
    }
}
