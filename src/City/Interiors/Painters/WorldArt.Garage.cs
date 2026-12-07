// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The inside of a garage: a concrete floor with painted bays and oil stains, cars, a workbench with a vice, a tool trolley, steel shelves, a washing machine and a freezer,
    // a bicycle and a lawn mower; a pegboard of tools on the wall. Windows and the clock are those of a flat.
    static partial class WorldArt
    {
        sealed class GarageStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return Ramp.Concrete; }
            public override Ramp Panel(Interior r) { return Ramp.Steel; }
            public override Ramp Rail(Interior r) { return Ramp.Dark; }
            public override void Floor(Iso g, Interior r) { GarageFloor(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { GarageWallThing(g, r, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { HomeLive(p, g, life, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeGarageThing(r, t); }
            public override int Look(RoomPerson q) { return 0; }
        }

        static void GarageFloor(Iso g, Interior r)
        {
            GarageLayout lay = (GarageLayout)r.Data;
            g.Top(0, 0, 0, r.W, r.D, C(Ramp.Concrete, 2));
            for (int i = 0; i < r.W; i += 3) g.Line(g.X(i, 0), g.Y(i, 0, 0), g.X(i, r.D), g.Y(i, r.D, 0), C(Ramp.Concrete, 1), 1);
            for (int j = 0; j < r.D; j += 3) g.Line(g.X(0, j), g.Y(0, j, 0), g.X(r.W, j), g.Y(r.W, j, 0), C(Ramp.Concrete, 1), 1);
            foreach (double ci in lay.CarI)                                                  // the painted bay of each car
            {
                double i0 = ci - 0.85, i1 = ci + 0.85, j0 = 1.05, j1 = 3.6, th = 0.06;
                Action<double, double, double, double> bar = delegate(double a, double b, double c, double d) { g.Poly(C(Ramp.Yellow, 2), g.Pt(a, b, 0), g.Pt(c, b, 0), g.Pt(c, d, 0), g.Pt(a, d, 0)); };
                bar(i0, j0, i0 + th, j1); bar(i1 - th, j0, i1, j1); bar(i0, j1 - th, i1, j1);
                g.Top(ci - 0.3, 2.05, 0, 0.55, 0.5, C(Ramp.Dark, 3));                         // the oil stain under the engine
            }
            g.Top(r.W / 2.0 - 0.45, r.D / 2.0 + 0.5, 0, 0.9, 0.9, C(Ramp.Steel, 1));         // the drain
            for (double a = 0; a < 0.9; a += 0.2) g.Line(g.X(r.W / 2.0 - 0.45 + a, r.D / 2.0 + 0.5), g.Y(r.W / 2.0 - 0.45 + a, r.D / 2.0 + 0.5, 0), g.X(r.W / 2.0 - 0.45 + a, r.D / 2.0 + 1.4), g.Y(r.W / 2.0 - 0.45 + a, r.D / 2.0 + 1.4, 0), C(Ramp.Dark, 2), 1);
            g.Top(r.DoorFrom, r.D - 0.7, 0, r.DoorTo - r.DoorFrom, 0.7, C(Ramp.Dark, 2));       // the apron in front of the door
        }

        static void GarageWallThing(Iso g, Interior r, WallThing w)
        {
            if (w.Kind != GarageThing.Pegboard) { HomeWallThing(g, r, w); return; }
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            quad(w.A - 0.06, w.B + 0.06, w.Z0 - 1, w.Z1 + 1, C(Ramp.Wood, 0));
            quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Wood, 2));
            for (double z = w.Z0 + 3; z < w.Z1 - 1; z += 4) for (double a = w.A + 0.1; a < w.B - 0.05; a += 0.22) quad(a, a + 0.04, z, z + 0.8, C(Ramp.Wood, 0));
            // the tools hung on it: a saw, a hammer, two spanners, a pair of pliers
            int steel = C(Ramp.Steel, 3), red = C(Ramp.Red, 2), dark = C(Ramp.Dark, 1);
            double span = w.B - w.A;
            quad(w.A + span * 0.1, w.A + span * 0.42, w.Z1 - 9, w.Z1 - 5, steel); quad(w.A + span * 0.38, w.A + span * 0.46, w.Z1 - 10, w.Z1 - 4, red);
            quad(w.A + span * 0.55, w.A + span * 0.6, w.Z1 - 15, w.Z1 - 4, dark); quad(w.A + span * 0.5, w.A + span * 0.66, w.Z1 - 7, w.Z1 - 4, steel);
            quad(w.A + span * 0.15, w.A + span * 0.2, w.Z0 + 3, w.Z0 + 11, steel); quad(w.A + span * 0.28, w.A + span * 0.33, w.Z0 + 3, w.Z0 + 10, steel);
            quad(w.A + span * 0.6, w.A + span * 0.66, w.Z0 + 4, w.Z0 + 11, red); quad(w.A + span * 0.72, w.A + span * 0.8, w.Z0 + 3, w.Z0 + 6, dark);
        }

        static Sprite MakeGarageThing(Interior room, RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            RayScene s = new RayScene();
            RMat steel = RMat.Of(Ramp.Steel), dark = RMat.Of(Ramp.Dark, 1), wood = RMat.Of(Ramp.Wood), woodDark = RMat.Of(Ramp.Wood, -1), white = RMat.Of(Ramp.White), red = RMat.Of(Ramp.Red, 1);
            switch (t.Kind)
            {
                case GarageThing.Car:
                    {
                        Ramp[] paint = { Ramp.Blue, Ramp.Red, Ramp.Steel, Ramp.Green };
                        RMat body = RMat.Of(paint[t.Seed % paint.Length]);
                        s.Shadow(w / 2 + 1, v / 2 + 1, w / 2 + 2, v / 2 + 2);
                        // the car stands with its nose to the far wall: long along j
                        s.Box(body, 1.5, w - 1.5, 3, v - 3, 4, 10);
                        s.Hull(body, 3, v * 0.28, 10, w - 3, v * 0.28, 10, 3, v * 0.7, 10, w - 3, v * 0.7, 10, 4.2, v * 0.35, 15.5, w - 4.2, v * 0.35, 15.5, 4.2, v * 0.62, 15.5, w - 4.2, v * 0.62, 15.5);
                        s.Box(RMat.Glassy(0), 3.4, w - 3.4, v * 0.30, v * 0.31, 10.4, 14.4);
                        s.Box(RMat.Glassy(0), 3.4, w - 3.4, v * 0.69, v * 0.70, 10.4, 14.4);
                        foreach (double a in new[] { 0.5, w - 2.7 }) foreach (double b in new[] { v * 0.18, v * 0.74 }) s.Box(dark, a, a + 2.2, b, b + 7, 0, 5.5);
                        s.Box(RMat.Lamp(Pal.WarmLight), 3, 6.5, 2.4, 3.2, 5.5, 7.5); s.Box(RMat.Lamp(Pal.WarmLight), w - 6.5, w - 3, 2.4, 3.2, 5.5, 7.5);
                        break;
                    }
                case GarageThing.Bench:
                    {
                        s.Shadow(w / 2, v / 2 + 1, w / 2, v / 2);
                        s.Box(wood, 0, w, 0, v, 9, 11);
                        for (double a = 1.5; a < w - 12; a += 14) { s.Box(woodDark, a, a + 12, 1, v - 1, 0, 9); s.Box(steel, a + 4, a + 8, v - 1.4, v - 0.8, 4, 5.4); }
                        s.Box(dark, w - 12, w - 3, v * 0.3, v * 0.3 + 6, 11, 16); s.Box(steel, w - 9, w - 6, v * 0.3 + 6, v * 0.3 + 10, 12, 14);    // the vice
                        s.Box(red, 6, 12, v * 0.5, v * 0.5 + 3, 11, 13); s.Box(steel, 18, 26, v * 0.3, v * 0.3 + 2, 11, 12);
                        break;
                    }
                case GarageThing.Shelf:
                    {
                        s.Box(steel, 0, w, 0.5, 1.5, 0, h); s.Box(steel, 0, w, v - 1.5, v - 0.5, 0, h);
                        for (double z = 3; z < h; z += 11)
                        {
                            s.Box(steel, 0, w, 0, v, z, z + 1);
                            for (double b = 3; b < v - 8; b += 12 + (int)z % 5) s.Box(RMat.Of(z > 20 ? Ramp.Sand : Ramp.Terra, (int)(b / 12) % 2), 1.2, w - 1.2, b, b + 9, z + 1, z + 7);
                        }
                        break;
                    }
                case GarageThing.Chest:
                    s.Box(red, 0, w, 0, v, 3, h - 2); s.Box(RMat.Of(Ramp.Red, 2), -0.5, w + 0.5, -0.5, v + 0.5, h - 2, h);
                    for (double z = 6; z < h - 3; z += 4) s.Box(dark, 1, w - 1, v - 0.5, v + 0.2, z, z + 0.7);
                    foreach (double a in new[] { 1.0, w - 3.0 }) foreach (double b in new[] { 1.0, v - 3.0 }) s.Box(dark, a, a + 2, b, b + 2, 0, 3);
                    break;
                case GarageThing.Boxes:
                    s.Box(RMat.Of(Ramp.Terra, 1), 0, w, 0, v, 0, 7); s.Box(RMat.Of(Ramp.Sand, 1), 1, w * 0.7, 1, v * 0.7, 7, 13); s.Box(RMat.Of(Ramp.Terra), 3, w * 0.45, 2, v * 0.45, 13, 17);
                    break;
                case GarageThing.Barrel:
                    s.Frustum(RMat.Of(Ramp.Blue, -1), 'z', w / 2, v / 2, 0, h, w / 2, w / 2, 10); s.Frustum(steel, 'z', w / 2, v / 2, h * 0.5, 1, w / 2 + 0.3, w / 2 + 0.3, 10);
                    break;
                case GarageThing.Washer:
                    s.Box(white, 0, w, 0, v, 0, h); s.Box(dark, w * 0.15, w * 0.85, v - 1, v, h - 4, h - 1); s.Frustum(RMat.Glassy(0), 'y', w / 2, v, h * 0.4, 0.8, w * 0.28, w * 0.28, 10);
                    break;
                case GarageThing.Freezer:
                    s.Box(white, 0, w, 0, v, 0, h - 3); s.Box(RMat.Of(Ramp.White, 1), -0.5, w + 0.5, -0.5, v + 0.5, h - 3, h); s.Box(steel, w * 0.35, w * 0.65, v - 1, v + 0.4, h - 9, h - 7);
                    break;
                case GarageThing.Mower:
                    s.Shadow(w / 2, v / 2, w / 2, v / 2);
                    s.Box(RMat.Of(Ramp.Green, 1), 2, w - 2, 3, v - 6, 3, 8); s.Box(dark, 3, 7, 1, 4, 0, 4); s.Box(dark, w - 7, w - 3, 1, 4, 0, 4); s.Box(dark, 3, 7, v - 8, v - 4, 0, 4); s.Box(dark, w - 7, w - 3, v - 8, v - 4, 0, 4);
                    s.Box(steel, w / 2 - 0.5, w / 2 + 0.5, v - 6, v - 1, 8, 15); s.Box(dark, w / 2 - 5, w / 2 + 5, v - 1.5, v - 0.5, 14, 15.4);
                    break;
                case GarageThing.Bike:
                    {
                        s.Shadow(w / 2, v / 2, w / 2, v / 2);
                        foreach (double a in new[] { 3.5, w - 3.5 }) s.Frustum(dark, 'y', a, v / 2 + 0.8, 3.6, 1.6, 3.4, 3.4, 12);
                        s.Box(RMat.Of(Ramp.Red, 1), 4, w - 4, v / 2 - 0.4, v / 2 + 0.4, 6, 7.2); s.Box(RMat.Of(Ramp.Red, 1), w * 0.45, w * 0.45 + 1.2, v / 2 - 0.4, v / 2 + 0.4, 3.6, 11);
                        s.Box(dark, w * 0.4, w * 0.4 + 5, v / 2 - 0.8, v / 2 + 0.8, 11, 12.4); s.Box(dark, w - 6, w - 5, v / 2 - 3, v / 2 + 3, 11, 12);
                        break;
                    }
                default: s.Box(steel, 0, w, 0, v, 0, h); break;
            }
            return s.Render(true);
        }
    }
}
