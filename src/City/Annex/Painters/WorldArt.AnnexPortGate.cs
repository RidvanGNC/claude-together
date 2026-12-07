// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The landward side of the port (PortGate): the lorries' lanes, the fence, the warehouses, the offices, the control tower, the gate booths, the customs scanner, the lorries and the
    // forklift at the dock, and the people who stand at their posts.
    static partial class WorldArt
    {
        static void PortLaneMarks(Iso g)
        {
            int road = Pal.C(Ramp.Asphalt, 2), edge = Pal.C(Ramp.White, 2), steel = Pal.C(Ramp.Steel, 1), yellow = Pal.C(Ramp.Yellow, 2);
            double i1 = SeaSheet.PortI1, turn = PortGate.TurnI, a = PortGate.InJ, b = PortGate.OutJ, h = 0.62;
            g.Poly(road, g.Pt(turn - h, a - h, 0), g.Pt(i1, a - h, 0), g.Pt(i1, a + h, 0), g.Pt(turn - h, a + h, 0));
            g.Poly(road, g.Pt(turn - h, a + h, 0), g.Pt(turn + h, a + h, 0), g.Pt(turn + h, b - h, 0), g.Pt(turn - h, b - h, 0));
            g.Poly(road, g.Pt(turn - h, b - h, 0), g.Pt(i1, b - h, 0), g.Pt(i1, b + h, 0), g.Pt(turn - h, b + h, 0));
            foreach (double[] line in new[] { new[] { turn - h, a - h, i1, a - h }, new[] { turn + h, a + h, i1, a + h }, new[] { turn + h, a + h, turn + h, b - h }, new[] { turn + h, b - h, i1, b - h }, new[] { turn - h, a - h, turn - h, b + h }, new[] { turn - h, b + h, i1, b + h } })
                g.Line(g.X(line[0], line[1]), g.Y(line[0], line[1], 0), g.X(line[2], line[3]), g.Y(line[2], line[3], 0), edge, 1);
            // the weighbridge: a steel plate in a yellow frame
            g.Poly(yellow, g.Pt(65.9, a - 0.56, 0), g.Pt(71.7, a - 0.56, 0), g.Pt(71.7, a + 0.56, 0), g.Pt(65.9, a + 0.56, 0));
            g.Poly(steel, g.Pt(66.1, a - 0.46, 0), g.Pt(71.5, a - 0.46, 0), g.Pt(71.5, a + 0.46, 0), g.Pt(66.1, a + 0.46, 0));
            for (double i = 66.8; i < 71.4; i += 0.9) g.Line(g.X(i, a - 0.46), g.Y(i, a - 0.46, 0), g.X(i, a + 0.46), g.Y(i, a + 0.46, 0), Pal.C(Ramp.Steel, 0), 1);
            // stop lines before the barriers, and the bay at the dock
            g.Line(g.X(PortGate.GateI + 0.4, a - h), g.Y(PortGate.GateI + 0.4, a - h, 0), g.X(PortGate.GateI + 0.4, a + h), g.Y(PortGate.GateI + 0.4, a + h, 0), edge, 2);
            g.Line(g.X(PortGate.ExitI - 0.5, b - h), g.Y(PortGate.ExitI - 0.5, b - h, 0), g.X(PortGate.ExitI - 0.5, b + h), g.Y(PortGate.ExitI - 0.5, b + h, 0), edge, 2);
            foreach (double v in new[] { PortGate.DockJ - 0.45, PortGate.DockJ + 0.45 })
                g.Line(g.X(64.6, v), g.Y(64.6, v, 0), g.X(73.4, v), g.Y(73.4, v, 0), yellow, 1);
        }

        static bool PortLandItem(List<Item> items, Iso g, AnnexThing t, double seconds, AnimFrame f)
        {
            AnnexThing thing = t;
            string night = Pal.Night ? "n" : "d";
            switch (t.Kind)
            {
                case AnnexKind.PortFence:
                    items.Add(MovingItem(g, ItemKind.Prop, t.I0, t.I1, t.J0, t.J1, 0, t.Height, 4, delegate(Px q)
                    {
                        Iso qg = new Iso(q, g.Ox, g.Oy);
                        bool alongI = thing.Seed == 0;
                        double length = alongI ? thing.I1 - thing.I0 : thing.J1 - thing.J0;
                        Func<double, int, Point> at = delegate(double d, int z) { return alongI ? qg.Pt(thing.I0 + d, thing.CentreJ, z) : qg.Pt(thing.CentreI, thing.J0 + d, z); };
                        int post = Pal.C(Ramp.Steel, 1), wire = Pal.C(Ramp.Steel, 2);
                        foreach (int z in new[] { 6, 12, 18 }) { Point a = at(0, z), b = at(length, z); qg.Line(a.X, a.Y, b.X, b.Y, wire, 1); }
                        for (double d = 0; d <= length + 0.01; d += 1) { Point a = at(d, 0), b = at(d, 21); qg.Line(a.X, a.Y, b.X, b.Y, post, 1); }
                    }));
                    return true;
                case AnnexKind.PortWarehouse:
                    items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("portshed" + t.Seed + night, delegate { return MakeShed(thing); }), delegate(Px q)
                    {
                        if (!Pal.Night) return;
                        Iso qg = new Iso(q, g.Ox, g.Oy);
                        for (double i = thing.I0 + 1.6; i < thing.I1 - 1; i += 3) LampGlow(q.G, qg.X(i, thing.J1 + 0.1), qg.Y(i, thing.J1 + 0.1, 30), 16, 110);
                    }));
                    return true;
                case AnnexKind.PortOffice:
                    items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("portoffice" + t.Seed + night + Loc.Lang, delegate { return MakePortOffice(thing); }), null));
                    return true;
                case AnnexKind.PortTower:
                    items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("porttower" + night, delegate { return MakeControlTower(thing); }), delegate(Px q)
                    {
                        Iso qg = new Iso(q, g.Ox, g.Oy);
                        // the radar on the roof turns
                        double a = seconds * 1.7;
                        double ci = thing.CentreI, cj = thing.CentreJ;
                        Point p0 = qg.Pt(ci - Math.Cos(a) * 0.6, cj - Math.Sin(a) * 0.6, 176), p1 = qg.Pt(ci + Math.Cos(a) * 0.6, cj + Math.Sin(a) * 0.6, 176);
                        qg.Line(p0.X, p0.Y, p1.X, p1.Y, Pal.C(Ramp.White, 3), 3);
                        if (Pal.Night) { LampGlow(q.G, qg.X(ci, cj), qg.Y(ci, cj, 150), 34, 90); if ((seconds % 2) < 1) LampGlow(q.G, qg.X(ci, cj), qg.Y(ci, cj, 186), 9, 170); }
                    }));
                    return true;
                case AnnexKind.PortBooth:
                    items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite("portbooth" + t.Seed + night, delegate { return MakePortBooth(thing); }), null));
                    return true;
                case AnnexKind.PortScanner:
                    items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite("scanpost" + night, delegate { return MakeScanPost(thing); }), null));
                    return true;
                case AnnexKind.Pallets:
                    items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite("pallets" + t.Seed + night, delegate { return MakePallets(thing); }), null));
                    return true;
            }
            return false;
        }

        static void PortLandItems(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            // the lorries
            for (int age = 0; age < PortGate.Stations; age++)
            {
                PortLorry l = PortGate.Lorry(age, seconds);
                if (!l.Visible) continue;
                CabItem(items, g, l);
                TrailerItem(items, g, l);
            }
            Barrier(items, g, PortGate.GateI, PortGate.InJ, PortGate.InBarrier(seconds));
            Barrier(items, g, PortGate.ExitI, PortGate.OutJ, PortGate.OutBarrier(seconds));

            // the beam of the customs scanner over the way south
            double sj = PortGate.ScannerJ;
            items.Add(MovingItem(g, ItemKind.Prop, 59.6, 62.4, sj - 0.2, sj + 0.2, 46, 58, 6, delegate(Px q)
            {
                Iso qg = new Iso(q, g.Ox, g.Oy);
                qg.Box(59.7, sj - 0.18, 46, 2.6, 0.36, 10, Ramp.White);
                qg.Box(59.7, sj - 0.19, 49, 2.6, 0.38, 3, Ramp.Blue);
                bool busy = false;
                for (int age = 0; age < PortGate.Stations; age++)
                {
                    PortLorry l = PortGate.Lorry(age, seconds);
                    if (l.Visible && Math.Abs(l.TrailerI - PortGate.TurnI) < 0.5 && Math.Abs(l.TrailerJ - sj) < 2) busy = true;
                }
                q.R(qg.X(61, sj + 0.2) - 2, qg.Y(61, sj + 0.2, 45) - 2, 5, 4, busy && (seconds % 1) < 0.6 ? Pal.NeonRed : Pal.NeonGreen);
                if (busy) Glaze(q.G, 0x70E8FF, 36, qg.Pt(60.5, sj, 46), qg.Pt(61.5, sj, 46), qg.Pt(61.5, sj, 2), qg.Pt(60.5, sj, 2));
            }));

            // the forklift between the pallets and the lorry at the dock
            double fi; int way; bool loaded;
            PortGate.Forklift(seconds, out fi, out way, out loaded);
            ForkliftItem(items, g, fi, way, loaded);

            // the people at their posts
            PortPost(items, g, 80.0, 29.0, Casting.Guard, 3, -0.2, 1);
            PortPost(items, g, 88.0, 40.7, Casting.Guard, 8, -1, -0.3);
            PortPost(items, g, 59.9, 37.9, Casting.Manager, 5, 0.4, -1);
            PortPost(items, g, 75.4, 37.6, Casting.Docker, 12, -1, 0.1);
        }

        static void PortPost(List<Item> items, Iso g, double i, double j, int sort, int style, double di, double dj)
        {
            items.Add(MkAt(g, ItemKind.Walker, i, j, delegate(Px q)
            {
                Iso qg = new Iso(q, g.Ox, g.Oy);
                DrawFigure(q, Casting.Of(style, sort), PoseKind.Stand, 0, Posing.Heading(di, dj), qg.X(i, j), qg.Y(i, j, 0), true);
            }));
        }

        // a striped arm on a post at the near side of a lane; `up` 0 across the lane, 1 raised
        static void Barrier(List<Item> items, Iso g, double i, double lane, double up)
        {
            double j = lane - 0.7, angle = up * 78 * Math.PI / 180, reach = 1.4;
            double endJ = j + reach * Math.Cos(angle), endZ = 14 + reach * 24 * Math.Sin(angle);
            items.Add(MovingItem(g, ItemKind.Prop, i - 0.12, i + 0.12, j - 0.14, Math.Max(j + 0.14, endJ), 0, Math.Max(18, endZ), 8, delegate(Px q)
            {
                Iso qg = new Iso(q, g.Ox, g.Oy);
                qg.Box(i - 0.12, j - 0.14, 0, 0.24, 0.28, 17, Ramp.Yellow);
                for (int k = 0; k < 6; k++)
                {
                    Point a = qg.Pt(i, j + (endJ - j) * k / 6, 14 + (endZ - 14) * k / 6), b = qg.Pt(i, j + (endJ - j) * (k + 1) / 6, 14 + (endZ - 14) * (k + 1) / 6);
                    qg.Line(a.X, a.Y, b.X, b.Y, Pal.C(k % 2 == 0 ? Ramp.Red : Ramp.White, 2), 3);
                }
                q.R(qg.X(i, j) - 1, qg.Y(i, j, 20) - 1, 3, 3, up > 0.9 ? Pal.NeonGreen : Pal.NeonRed);
            }));
        }

        // a model built along u (forward) turned to a heading: 0 towards -i, 1 towards +j, 2 towards +i
        static void Turned(RayScene s, int heading, double length, double wide)
        {
            if (heading == 0) s.Xf = delegate(double u, double v, double z) { return new[] { length - u, wide - v, z }; };
            else if (heading == 1) s.Xf = delegate(double u, double v, double z) { return new[] { wide - v, u, z }; };
        }

        static void LorryPart(List<Item> items, Iso g, Sprite s, double i, double j, int heading, double length, int height)
        {
            double[] at = PortGate.Footprint(i, j, heading, length);
            int x = g.X(at[0], at[2]), y = g.Y(at[0], at[2], 0);
            items.Add(Mk(ItemKind.Car, new Box3(at[0], at[1], at[2], at[3], 0, height), x - s.Ax, y - s.Ay, x - s.Ax + s.Bmp.Width, y - s.Ay + s.Bmp.Height, delegate(Px q) { Stamp(q, s, x, y); }));
        }

        static void CabItem(List<Item> items, Iso g, PortLorry l)
        {
            int heading = l.Heading, paint = (l.Colour + 3) % 4;
            Sprite s = AnnexSprite("lorrycab" + heading + paint + (Pal.Night ? "n" : "d"), delegate { return MakeCab(heading, paint); });
            LorryPart(items, g, s, l.I, l.J, heading, PortGate.CabLong, 34);
        }

        static void TrailerItem(List<Item> items, Iso g, PortLorry l)
        {
            int heading = l.TrailerHeading, colour = l.Container ? l.Colour : -1;
            Sprite s = AnnexSprite("lorrytrailer" + heading + ":" + colour + (Pal.Night ? "n" : "d"), delegate { return MakeTrailer(heading, colour); });
            LorryPart(items, g, s, l.TrailerI, l.TrailerJ, heading, PortGate.TrailerLong, 34);
        }

        static Sprite MakeCab(int heading, int paint)
        {
            double len = PortGate.CabLong * 24, wide = PortGate.Wide * 24;
            RayScene s = new RayScene();
            Turned(s, heading, len, wide);
            Ramp[] paints = { Ramp.White, Ramp.Red, Ramp.Blue, Ramp.Yellow };
            RMat body = RMat.Of(paints[paint], 2), dark = RMat.Of(Ramp.Dark, 1), wheel = RMat.Of(Ramp.Dark, 0), glass = RMat.Glassy(0), lamp = Pal.Night ? RMat.Lamp(Pal.WarmLight) : RMat.Of(Ramp.White, 3);
            s.Shadow(len / 2, wide / 2, len / 2 + 3, wide / 2 + 3);
            foreach (double u in new[] { 6.0, len - 6 }) foreach (double v in new[] { 0.6, wide - 4.6 }) s.Frustum(wheel, 'v', u, 5, v, 4, 5, 5, 10);
            s.Box(dark, -3, len - 2, 4, wide - 4, 6, 10);                       // the frame, reaching back under the trailer
            s.Box(body, len - 15, len, 1, wide - 1, 9, 30);
            s.Box(glass, len - 0.4, len + 0.8, 3, wide - 3, 19, 27);
            s.Box(glass, len - 12, len - 3, wide - 1.4, wide, 19, 27);
            s.Box(glass, len - 12, len - 3, 0, 1.4, 19, 27);
            s.Box(dark, len - 1, len + 1, 2, wide - 2, 8, 12);
            s.Box(lamp, len + 0.6, len + 1.6, 3, 6, 11, 14);
            s.Box(lamp, len + 0.6, len + 1.6, wide - 6, wide - 3, 11, 14);
            s.Box(body, len - 14, len - 5, 2, wide - 2, 30, 33);
            return s.Render(true);
        }

        static Sprite MakeTrailer(int heading, int colour)
        {
            double len = PortGate.TrailerLong * 24, wide = PortGate.Wide * 24;
            RayScene s = new RayScene();
            Turned(s, heading, len, wide);
            RMat dark = RMat.Of(Ramp.Dark, 1), wheel = RMat.Of(Ramp.Dark, 0), steel = RMat.Of(Ramp.Steel, 1);
            RMat body = colour >= 0 ? RMat.Of(boxRamps[colour], 2) : RMat.Of(Ramp.White, 2), rib = colour >= 0 ? RMat.Of(boxRamps[colour], 0) : RMat.Of(Ramp.Steel, 2);
            s.Shadow(len / 2, wide / 2, len / 2 + 3, wide / 2 + 3);
            foreach (double u in new[] { 8.0, 19.0, 30.0 }) foreach (double v in new[] { 0.8, wide - 4.4 }) s.Frustum(wheel, 'v', u, 4.4, v, 3.6, 4.4, 4.4, 10);
            s.Box(dark, 1, len - 1, 3, wide - 3, 7, 11);
            foreach (double v in new[] { 3.0, wide - 5 }) s.Box(steel, len - 24, len - 22, v, v + 2, 0, 7);
            int top = colour >= 0 ? 29 : 33;
            s.Box(body, 0, len, 1.2, wide - 1.2, 11, top);
            for (double u = 5; u < len - 3; u += colour >= 0 ? 6.5 : 22)
            {
                s.Box(rib, u, u + 1.4, wide - 1.4, wide - 0.8, 13, top - 2);
                s.Box(rib, u, u + 1.4, 0.8, 1.4, 13, top - 2);
            }
            s.Box(rib, -0.6, 0.2, wide / 2 - 0.6, wide / 2 + 0.6, 12, top - 1);      // the doors at the back
            s.Box(RMat.Lamp(Pal.NeonRed), -0.8, 0, 2, 5, 8, 10);
            s.Box(RMat.Lamp(Pal.NeonRed), -0.8, 0, wide - 5, wide - 2, 8, 10);
            return s.Render(true);
        }

        static void ForkliftItem(List<Item> items, Iso g, double i, int way, bool loaded)
        {
            double j = PortGate.DockJ;
            items.Add(MovingItem(g, ItemKind.Car, i - 0.75, i + 0.75, j - 0.32, j + 0.32, 0, 30, 10, delegate(Px q)
            {
                Iso qg = new Iso(q, g.Ox, g.Oy);
                double front = i + way * 0.3, back = i - way * 0.3;
                Action mast = delegate
                {
                    foreach (double v in new[] { j - 0.22, j + 0.16 }) qg.Box(front - 0.03, v, 2, 0.06, 0.06, 26, Ramp.Dark);
                    double tip = front + way * 0.42;
                    qg.Box(Math.Min(front, tip), j - 0.26, 3, Math.Abs(tip - front), 0.52, 2, Ramp.Steel);
                    if (loaded)
                    {
                        qg.Box(Math.Min(front, tip) + 0.02, j - 0.28, 5, 0.38, 0.56, 3, Ramp.Wood);
                        qg.Box(Math.Min(front, tip) + 0.05, j - 0.24, 8, 0.32, 0.48, 10, Ramp.Sand);
                    }
                };
                if (way < 0) mast();
                foreach (double u in new[] { i - 0.26, i + 0.2 })
                {
                    int x = qg.X(u, j + 0.28), y = qg.Y(u, j + 0.28, 3);
                    q.R(x - 3, y - 3, 6, 6, Pal.C(Ramp.Dark, 0));
                }
                qg.Box(i - 0.34, j - 0.28, 3, 0.68, 0.56, 10, Ramp.Orange);
                qg.Box(back - 0.1, j - 0.26, 13, 0.2, 0.52, 4, Ramp.Dark);
                foreach (double u in new[] { i - 0.2, i + 0.14 }) foreach (double v in new[] { j - 0.24, j + 0.2 }) qg.Box(u, v, 13, 0.04, 0.04, 13, Ramp.Dark);
                DrawFigure(q, Casting.Of(31, Casting.Docker), PoseKind.Stand, 0, Posing.Heading(way, 0), qg.X(i, j), qg.Y(i, j, 12), false);
                qg.Box(i - 0.24, j - 0.26, 26, 0.46, 0.52, 2, Ramp.Dark);
                if (way > 0) mast();
            }));
        }

        static Sprite MakeShed(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(t.Seed == 1 ? Ramp.Cream : Ramp.Stone, 2), rib = RMat.Of(t.Seed == 1 ? Ramp.Cream : Ramp.Stone, 1), roof = RMat.Of(t.Seed == 1 ? Ramp.Terra : Ramp.Slate, 2),
                door = RMat.Of(Ramp.Steel, 2), slat = RMat.Of(Ramp.Steel, 1), plinth = RMat.Of(Ramp.Concrete, 1), lamp = Pal.Night ? RMat.Lamp(Pal.WarmLight) : RMat.Glassy(0), yellow = RMat.Of(Ramp.Yellow, 2);
            s.Box(plinth, 0, w, 0, d, 0, 5);
            s.Box(wall, 1, w - 1, 1, d - 1, 5, 44);
            for (double u = 8; u < w - 4; u += 9) s.Box(rib, u, u + 1.4, d - 1.2, d - 0.4, 5, 44);
            for (double v = 8; v < d - 4; v += 9) s.Box(rib, w - 1.2, w - 0.4, v, v + 1.4, 5, 44);
            s.Hull(roof, -3, -2, 43, w + 3, -2, 43, -3, d + 3, 43, w + 3, d + 3, 43, -3, d / 2, 62, w + 3, d / 2, 62);
            for (double u = 24; u < w - 20; u += 40) s.Box(RMat.Glassy(1), u, u + 12, d * 0.62, d * 0.74, 52, 57);
            for (double u = 26; u + 34 < w; u += 66)
            {
                s.Box(door, u, u + 34, d - 1, d + 0.4, 0, 32);
                for (double z = 5; z < 30; z += 5) s.Box(slat, u, u + 34, d + 0.2, d + 0.8, z, z + 1);
                s.Box(yellow, u - 3, u, d - 1, d + 1.4, 0, 12);
                s.Box(yellow, u + 34, u + 37, d - 1, d + 1.4, 0, 12);
                s.Box(lamp, u + 13, u + 21, d - 0.6, d + 1, 35, 39);
            }
            s.Box(door, w - 1, w + 0.4, d / 2 - 12, d / 2 + 12, 0, 30);
            s.Box(RMat.Of(Ramp.White, 3), 5, 19, d - 0.6, d + 1, 31, 43);                 // the plate with the shed's number
            Sprite sp = s.Render(true);
            FaceText(sp, t.Seed.ToString(), 9, d + 1.2, 41, 0x1E2A44, 2, false);
            return sp;
        }

        static Sprite MakePortOffice(AnnexThing t)
        {
            bool customs = t.Seed == 1;
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24, high = t.Height - 8;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(customs ? Ramp.Stone : Ramp.White, 2), trim = RMat.Of(customs ? Ramp.Green : Ramp.Blue, 2), roof = RMat.Of(Ramp.Slate, 1), lit = Pal.Night ? RMat.Lamp(Pal.WarmLight) : RMat.Glassy(0), door = RMat.Of(Ramp.Wood, 1);
            s.Box(wall, 0, w, 0, d, 0, high);
            int floors = customs ? 2 : 3;
            for (int floor = 0; floor < floors; floor++)
            {
                double z = 7 + floor * (high - 8) / floors;
                for (double u = 8; u + 9 < w - 3; u += 15) s.Box(lit, u, u + 9, d - 0.6, d + 0.8, z, z + 9);
                for (double v = 8; v + 9 < d - 3; v += 15) s.Box(lit, w - 0.6, w + 0.8, v, v + 9, z, z + 9);
            }
            s.Box(trim, -1, w + 1, -1, d + 1, high, high + 5);
            s.Box(roof, 3, w - 3, 3, d - 3, high + 5, high + 6);
            s.Box(RMat.Of(Ramp.Steel, 2), w * 0.2, w * 0.2 + 12, d * 0.3, d * 0.3 + 10, high + 6, high + 12);
            s.Box(door, w / 2 - 6, w / 2 + 6, d - 0.4, d + 1, 0, 18);
            Sprite sp = s.Render(true);
            string name = Loc.T(customs ? "CUSTOMS" : "PORT OFFICE");
            FaceText(sp, name, (w - PixelFont.Width(name) * 2) / 2, d + 1, high + 6, 0xFFF4D8, 2, false);
            return sp;
        }

        static Sprite MakeControlTower(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, m = w / 2;
            RayScene s = new RayScene();
            RMat shaft = RMat.Of(Ramp.Concrete, 2), band = RMat.Of(Ramp.Red, 2), steel = RMat.Of(Ramp.Steel, 2), white = RMat.Of(Ramp.White, 3), roof = RMat.Of(Ramp.Slate, 1),
                glass = Pal.Night ? RMat.Lamp(0xBFE4FF) : RMat.Glassy(0), win = Pal.Night ? RMat.Lamp(Pal.WarmLight) : RMat.Glassy(0);
            s.Box(shaft, m - 20, m + 20, m - 20, m + 20, 0, 16);
            s.Box(shaft, m - 13, m + 13, m - 13, m + 13, 16, 124);
            foreach (double z in new[] { 46.0, 86.0 }) s.Box(band, m - 13.6, m + 13.6, m - 13.6, m + 13.6, z, z + 8);
            for (double z = 24; z < 116; z += 20) { s.Box(win, m - 3, m + 3, m + 12.6, m + 13.8, z, z + 8); s.Box(win, m + 12.6, m + 13.8, m - 3, m + 3, z, z + 8); }
            s.Box(white, m - 26, m + 26, m - 26, m + 26, 124, 132);
            s.Box(glass, m - 22, m + 22, m - 22, m + 22, 132, 156);
            for (double u = -22; u <= 22; u += 11)
            {
                s.Box(steel, m + u - 0.8, m + u + 0.8, m + 21.4, m + 22.8, 132, 156);
                s.Box(steel, m + 21.4, m + 22.8, m + u - 0.8, m + u + 0.8, 132, 156);
            }
            s.Box(white, m - 27, m + 27, m - 27, m + 27, 156, 161);
            s.Box(roof, m - 16, m + 16, m - 16, m + 16, 161, 166);
            s.Box(steel, m - 1.2, m + 1.2, m - 1.2, m + 1.2, 166, 186);
            s.Sphere(RMat.Lamp(Pal.NeonRed), m, m, 188, 2.6);
            return s.Render(true);
        }

        static Sprite MakePortBooth(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(t.Seed == 1 ? Ramp.Sand : Ramp.White, 2), roof = RMat.Of(t.Seed == 1 ? Ramp.Blue : Ramp.Red, 2), lit = Pal.Night ? RMat.Lamp(Pal.WarmLight) : RMat.Glassy(0);
            s.Box(wall, 2, w - 2, 2, d - 2, 0, 28);
            s.Box(lit, 5, w - 5, d - 2.6, d - 1, 12, 23);
            s.Box(lit, w - 2.6, w - 1, 5, d - 5, 12, 23);
            s.Box(roof, -1, w + 1, -1, d + 1, 28, 32);
            if (t.Seed == 1) s.Box(RMat.Lamp(Pal.NeonGreen), 8, w - 8, d - 2, d - 0.6, 5, 9);        // the weight, in figures too small to read
            return s.Render(true);
        }

        static Sprite MakeScanPost(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            s.Box(RMat.Of(Ramp.Concrete, 1), 0, w, 0, d, 0, 5);
            s.Box(RMat.Of(Ramp.White, 2), 1, w - 1, 2, d - 2, 5, 52);
            s.Box(RMat.Of(Ramp.Blue, 2), 0.6, w - 0.6, 1.6, d - 1.6, 20, 26);
            s.Box(RMat.Of(Ramp.Yellow, 2), 0.6, w - 0.6, 1.6, d - 1.6, 5, 10);
            return s.Render(true);
        }

        static Sprite MakePallets(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24;
            RayScene s = new RayScene();
            RMat wood = RMat.Of(Ramp.Wood, 2), box = RMat.Of(Ramp.Sand, 2), tape = RMat.Of(Ramp.Wood, 0);
            s.Shadow(w / 2, w / 2, w / 2 + 2, w / 2 + 2);
            s.Box(wood, 1, w - 1, 1, w - 1, 0, 3);
            s.Box(box, 2, w / 2, 2, w / 2, 3, 13);
            s.Box(box, w / 2 + 1, w - 2, 2, w / 2, 3, 13);
            s.Box(box, 2, w / 2, w / 2 + 1, w - 2, 3, 13);
            s.Box(tape, w / 2 - 6, w / 2 - 4.6, w / 2 + 0.8, w - 1.6, 3, 13.4);
            if (t.Seed == 0) { s.Box(box, 5, w / 2 + 4, 5, w / 2 + 4, 13, 21); s.Box(tape, 10, 11.4, 4.8, w / 2 + 4.2, 13, 21.4); }
            return s.Render(true);
        }
    }
}
