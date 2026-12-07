// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The house of the drive-through inside: a tiled kitchen with steel along the back and heat lamps over the prep table, the two windows towards the cars on the right, a red counter
    // with tills, and small tables on a checked floor. No words on the menu boards, only pictures made from blocks of colour.
    static partial class WorldArt
    {
        sealed class DriveStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return Ramp.Cream; }
            public override Ramp Panel(Interior r) { return Ramp.Red; }
            public override Ramp Rail(Interior r) { return Ramp.Yellow; }
            public override void Floor(Iso g, Interior r) { DriveFloor(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { DriveWallThing(g, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { DriveLive(p, g, (DriveLife)life, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeDriveThing(t); }
            public override int Look(RoomPerson q)
            {
                switch (q.Role)
                {
                    case DriveLife.Cook: return Casting.Cook;
                    case DriveLife.Packer: case DriveLife.Cashier: case DriveLife.PayWindow: case DriveLife.PickWindow: return Casting.Waiter;
                    case DriveLife.Manager: return Casting.Manager;
                    default: return 0;
                }
            }
            public override PoseKind Doing(RoomPerson q, long ms, out int frame)
            {
                if (q.Role == DriveLife.Cook && q.Posture == DriveLife.PostureStir && !q.Walking)
                {
                    frame = Posing.FrameAt(PoseKind.Stir, 0, (ms + q.Id * 230) / 1000.0);
                    return PoseKind.Stir;
                }
                if ((q.Role == DriveLife.PayWindow || q.Role == DriveLife.PickWindow) && q.Posture == DriveLife.PostureReach && !q.Walking)
                {
                    frame = 0;
                    return PoseKind.Carry;                       // both arms out through the window
                }
                return base.Doing(q, ms, out frame);
            }
        }

        static void DriveFloor(Iso g, Interior r)
        {
            Squares(g, 0, 0, r.W, r.D, 1.0, C(Ramp.White, 3), C(Ramp.Cream, 2), C(Ramp.Stone, 2));                  // checked tiles where one eats
            g.Top(0, 0, 0, r.W, 6.8, C(Ramp.Concrete, 2)); Squares(g, 0, 0, r.W, 6.8, 1.0, C(Ramp.Concrete, 2), C(Ramp.Stone, 2), C(Ramp.Stone, 1));     // the kitchen floor
            g.Top(0, 6.8, 0, r.W, 0.18, C(Ramp.Red, 2));
            g.Top(15.2, 0, 0, 2.8, 9.0, C(Ramp.Slate, 2));                                                            // the mat along the windows
            double doorW = r.DoorTo - r.DoorFrom;
            g.Top(r.DoorFrom, r.D - 0.85, 0, doorW, 0.85, C(Ramp.Dark, 1));
            g.Top(r.DoorFrom + 0.15, r.D - 0.72, 0, doorW - 0.3, 0.6, C(Ramp.Red, 2));
        }

        static void DriveWallThing(Iso g, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            switch (w.Kind)
            {
                case DriveThing.Window:
                    quad(w.A - 0.1, w.B + 0.1, w.Z0 - 2, w.Z1 + 2, C(Ramp.Red, 1));
                    quad(w.A + (w.B - w.A) / 2 - 0.04, w.A + (w.B - w.A) / 2 + 0.04, w.Z0, w.Z1, C(Ramp.Red, 1));
                    break;
                case DriveThing.Menu:
                    {
                        quad(w.A - 0.06, w.B + 0.06, w.Z0 - 1.5, w.Z1 + 1.5, C(Ramp.Dark, 2)); quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Dark, 1));
                        double cell = (w.B - w.A) / 3;
                        for (int k = 0; k < 3; k++)
                        {
                            double a = w.A + k * cell + 0.12, b = a + cell - 0.24;
                            Ramp food = (k + w.Seed) % 3 == 0 ? Ramp.Orange : ((k + w.Seed) % 3 == 1 ? Ramp.Red : Ramp.Green);
                            quad(a, b, w.Z1 - 9, w.Z1 - 3, C(food, 2)); quad(a + 0.08, b - 0.08, w.Z1 - 5, w.Z1 - 3, C(food, 3));
                            quad(a, b, w.Z0 + 5.5, w.Z0 + 7, C(Ramp.Cream, 3)); quad(a, b - 0.2, w.Z0 + 2.4, w.Z0 + 3.6, C(Ramp.Yellow, 2));
                        }
                        break;
                    }
                case DriveThing.Screen:
                    quad(w.A - 0.06, w.B + 0.06, w.Z0 - 1.5, w.Z1 + 1.5, C(Ramp.Steel, 1)); quad(w.A, w.B, w.Z0, w.Z1, 0x182030);
                    break;
                case DriveThing.Clock:
                    g.Poly(C(Ramp.Dark, 1), Round(g, w, (w.A + w.B) / 2, (w.Z0 + w.Z1) / 2, 6.0));
                    g.Poly(C(Ramp.White, 3), Round(g, w, (w.A + w.B) / 2, (w.Z0 + w.Z1) / 2, 4.8));
                    break;
                case DriveThing.Poster:
                    quad(w.A - 0.06, w.B + 0.06, w.Z0 - 1.5, w.Z1 + 1.5, C(Ramp.Yellow, 1)); quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Red, 2));
                    g.Poly(C(Ramp.Orange, 3), Round(g, w, (w.A + w.B) / 2, (w.Z0 + w.Z1) / 2 + 2, 6.5));                     // a bun
                    quad(w.A + 0.4, w.B - 0.4, (w.Z0 + w.Z1) / 2 - 1.5, (w.Z0 + w.Z1) / 2 + 1, C(Ramp.Brick, 1));
                    quad(w.A + 0.35, w.B - 0.35, (w.Z0 + w.Z1) / 2 + 1, (w.Z0 + w.Z1) / 2 + 2.4, C(Ramp.Green, 3));
                    break;
            }
        }

        // the windows show the hour, the order screen shows how many cars wait, the lamps keep the food warm
        static void DriveLive(Px p, Iso g, DriveLife life, AnimFrame f)
        {
            double hour = f.Hour;
            bool night = hour < 6 || hour >= 19.5;
            int orders = DriveShow.Open(hour) ? DriveShow.Waiting(hour * 3600.0) : 0;
            foreach (WallThing w in life.Room.Walls)
            {
                if (w.Kind == DriveThing.Window)
                {
                    Outlook(g, w, hour);
                    if (night) continue;
                    Glaze(p.G, 0xFFF4C8, 28, g.Pt(0.2, w.A + 0.2, 0), g.Pt(0.2, w.B + 0.2, 0), g.Pt(2.6, w.B + 0.7, 0), g.Pt(2.6, w.A + 0.7, 0));
                }
                else if (w.Kind == DriveThing.Screen)
                    for (int k = 0; k < Math.Min(4, orders); k++)
                        g.Poly(k == 0 ? 0x60E080 : 0xE8C850, WallQuad(g, w.North, w.A + 0.15, w.B - 0.15 - (k % 2) * 0.3, w.Z1 - 4 - k * 3.4, w.Z1 - 2.4 - k * 3.4));
            }
            foreach (RoomThing t in life.Room.Things)
                if (t.Kind == DriveThing.Prep || t.Kind == DriveThing.Counter) LampGlow(p.G, g.X((t.I0 + t.I1) / 2, t.J1), g.Y((t.I0 + t.I1) / 2, t.J1, 22), 66, night ? 52 : 28);
        }

        static Sprite MakeDriveThing(RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            RayScene s = new RayScene();
            RMat steel = RMat.Of(Ramp.Steel, 1), chrome = RMat.Of(Ramp.Steel, 3), dark = RMat.Of(Ramp.Dark, 1), white = RMat.Of(Ramp.White, 3), red = RMat.Of(Ramp.Red, 2), redDeep = RMat.Of(Ramp.Red, 1), yellow = RMat.Of(Ramp.Yellow, 2);
            s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
            switch (t.Kind)
            {
                case DriveThing.Fryer:
                    s.Box(steel, 0, w, 0, v, 0, h - 2); s.Box(chrome, -0.4, w + 0.4, -0.4, v + 0.4, h - 2, h - 1);
                    s.Box(RMat.Of(Ramp.Orange, 1), 3, w - 3, 4, v - 4, h - 1, h - 0.4);                                              // the oil
                    s.Box(RMat.Of(Ramp.Yellow, 3), 6, w - 8, 7, v - 8, h - 0.4, h + 1.4); s.Box(dark, w - 7, w - 4, v - 4, v + 4, h + 1, h + 2.4);   // a basket of chips and its handle
                    s.Box(RMat.Of(Ramp.Steel, 2), 1, w - 1, 0, v * 0.3, h + 4, h + 15);                                               // the hood
                    break;
                case DriveThing.Grill:
                    s.Box(steel, 0, w, 0, v, 0, h - 3); s.Box(RMat.Of(Ramp.Dark, 0), 2, w - 2, 2, v - 2, h - 3, h - 1.6);
                    for (double a = 6; a < w - 10; a += 13) { s.Frustum(RMat.Of(Ramp.Brick, 1), 'z', a + 3, v * 0.4, h - 1.6, 1.8, 3.6, 3.6, 8); s.Frustum(RMat.Of(Ramp.Brick, 2), 'z', a + 8, v * 0.68, h - 1.6, 1.6, 3.4, 3.4, 8); }
                    s.Box(RMat.Of(Ramp.Steel, 2), w * 0.05, w * 0.95, 0, v * 0.3, h + 4, h + 17);
                    break;
                case DriveThing.Fridge:
                    s.Box(RMat.Of(Ramp.Steel, 2), 0, w, 0, v, 0, h); s.Box(chrome, w - 3, w - 1.5, v - 1.0, v + 0.6, 8, h - 8); s.Box(dark, 1, w - 1, v - 0.4, v + 0.4, h * 0.5, h * 0.5 + 0.8);
                    break;
                case DriveThing.Drinks:
                    s.Box(redDeep, 0, w, 0, v, 0, h * 0.45); s.Box(chrome, -0.4, w + 0.4, -0.4, v + 3, h * 0.45, h * 0.45 + 1.4);
                    s.Box(red, 1, w - 1, 1, v * 0.6, h * 0.45 + 1.4, h);
                    for (int k = 0; k < 4; k++) { double a = 4 + k * (w - 8) / 4; s.Box(RMat.Lamp(k == 0 ? 0xE0503A : (k == 1 ? 0xF0A040 : (k == 2 ? 0x60C070 : 0x80B0E0))), a, a + 6, v * 0.6, v * 0.6 + 1.2, h - 10, h - 4); s.Box(dark, a + 2, a + 4, v * 0.6, v * 0.6 + 2.4, h - 14, h - 12); }
                    break;
                case DriveThing.Prep:
                    s.Box(steel, 0, w, 0, v, 0, h - 1.5); s.Box(chrome, -0.6, w + 0.6, -0.6, v + 0.6, h - 1.5, h);
                    for (double a = 8; a < w - 14; a += 24) { s.Frustum(RMat.Of(Ramp.Orange, 2), 'z', a + 3, v * 0.55, h, 3.6, 4, 2.6, 8); s.Box(yellow, a + 10, a + 14, v * 0.35, v * 0.75, h, h + 5); s.Box(red, a + 10, a + 14, v * 0.35, v * 0.75, h, h + 2); }   // burgers and cartons of chips
                    s.Box(dark, 1, w - 1, 1.5, 2.5, h + 12, h + 13.5);
                    foreach (double a in new[] { 2.0, w - 3.0 }) s.Box(chrome, a, a + 1, 1.5, 2.5, h, h + 12);
                    for (double a = 8; a < w - 10; a += 18) s.Box(RMat.Lamp(0xFFB050), a, a + 9, 1.8, 2.4, h + 11, h + 12);
                    break;
                case DriveThing.Hatch:
                    // a counter under the window with the frame of the window on it
                    s.Box(redDeep, 0, w, 0, v, 0, h - 1.6); s.Box(chrome, -1, w + 0.6, -0.6, v + 0.6, h - 1.6, h);
                    foreach (double b in new[] { 0.4, v - 2.4 }) s.Box(red, w - 5, w - 2, b, b + 2, h, h + 22);
                    s.Box(red, w - 5, w - 2, 0.4, v - 0.4, h + 22, h + 25);
                    s.Box(RMat.Lamp(t.Seed == 0 ? 0xFFD040 : 0x50E070), w - 5.8, w - 5, v * 0.3, v * 0.7, h + 22.4, h + 24.4);
                    if (t.Seed == 0) { s.Box(dark, 3, w - 9, 6, 14, h, h + 4); s.Box(RMat.Of(Ramp.Green, 2), w - 9.4, w - 8.6, 7, 13, h + 1, h + 3.4); }      // the till
                    else { s.Box(RMat.Of(Ramp.Sand, 2), 4, w - 9, 8, 16, h, h + 7); s.Box(RMat.Of(Ramp.Sand, 3), 4, w - 9, 22, 29, h, h + 5); }        // bags waiting
                    break;
                case DriveThing.Counter:
                    s.Box(red, 0, w, 0, v, 0, h - 1.8); s.Box(RMat.Of(Ramp.Cream, 3), -0.6, w + 0.6, -0.6, v + 0.6, h - 1.8, h);
                    s.Box(yellow, 0, w, v - 0.4, v + 0.5, h - 6, h - 4.4);
                    foreach (double a in new[] { 25.0, 149.0 }) { s.Box(dark, a, a + 9, v * 0.2, v * 0.2 + 6, h, h + 6); s.Box(RMat.Of(Ramp.Green, 2), a + 1, a + 8, v * 0.2 - 0.6, v * 0.2 + 0.4, h + 1.4, h + 5); }
                    s.Frustum(RMat.Of(Ramp.Yellow, 1), 'z', w * 0.5, v * 0.5, h, 4, 3, 3, 8);
                    break;
                case DriveThing.Table:
                    s.Box(RMat.Of(Ramp.Steel, 2), w / 2 - 1.4, w / 2 + 1.4, v / 2 - 1.4, v / 2 + 1.4, 0, 8.4);
                    s.Box(RMat.Of(Ramp.Steel, 2), w / 2 - 5, w / 2 + 5, v / 2 - 5, v / 2 + 5, 0, 1.2);
                    s.Box(white, 1, w - 1, 1, v - 1, 8.4, 10); s.Box(red, 1, w - 1, v - 1.6, v - 0.6, 8.4, 10); s.Box(red, w - 1.6, w - 0.6, 1, v - 1, 8.4, 10);
                    s.Frustum(RMat.Of(Ramp.Red, 3), 'z', w * 0.3, v * 0.35, 10, 3.4, 1.4, 1.6, 6); s.Frustum(RMat.Of(Ramp.Yellow, 3), 'z', w * 0.45, v * 0.3, 10, 3.4, 1.4, 1.6, 6);   // sauce bottles
                    break;
                case DriveThing.Chair:
                    foreach (double a in new[] { 1.0, w - 2.2 }) foreach (double b in new[] { 1.0, v - 2.2 }) s.Box(steel, a, a + 1.2, b, b + 1.2, 0, 4.6);
                    s.Box(Smooth(Ramp.Red, 2), 0.4, w - 0.4, 0.4, v - 0.4, 4.6, 6.4);
                    if (t.Seed == 0) s.Box(Smooth(Ramp.Red, 1), 0.2, 2.4, 0.6, v - 0.6, 6.4, 14);                    // the back of the chair that faces away from the viewer
                    break;
                case DriveThing.ChairBack:
                    s.Box(Smooth(Ramp.Red, 1), 0.2, w - 0.2, 0.4, v - 0.4, 0, h - 6.4);
                    break;
                case DriveThing.Bin:
                    s.Box(redDeep, 0, w, 0, v, 0, h - 3); s.Box(red, -0.6, w + 0.6, -0.6, v + 0.6, h - 3, h);
                    s.Box(dark, 4, w - 4, v - 0.4, v + 0.6, h - 8, h - 5);                                           // the flap
                    s.Box(RMat.Of(Ramp.Slate, 2), 1.5, w - 1.5, 1.5, v - 1.5, h, h + 1.4); s.Box(RMat.Of(Ramp.Slate, 3), 2.5, w - 2.5, 2.5, v - 2.5, h + 1.4, h + 2.2);   // stacked trays on top
                    break;
                case DriveThing.Plant:
                    s.Frustum(RMat.Of(Ramp.Terra, 2), 'z', w / 2, v / 2, 0, 8, 5.4, 4.2, 10);
                    for (int k = 0; k < 7; k++) { double a = k * 0.9 + t.Seed; s.Sphere(RMat.Of(Ramp.Green, k % 2 == 0 ? 2 : 3), w / 2 + Math.Cos(a) * 4.2, v / 2 + Math.Sin(a) * 4.2, 12 + (k * 3) % 12, 3.8); }
                    s.Sphere(RMat.Of(Ramp.Green, 3), w / 2, v / 2, h - 3, 4.4);
                    break;
                default:
                    s.Box(steel, 0, w, 0, v, 0, h);
                    break;
            }
            return s.Render(true);
        }
    }
}
