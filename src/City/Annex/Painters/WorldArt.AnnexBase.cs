// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The military zone: the wire fence with its watchtowers and the gate with a barrier, barracks, the command house, the round hangar, the radar with its turning
    // dish under and beside a white dome, trucks and jeeps in their bays, a helicopter that flies its round and a squad at drill. No flags and no portraits.
    static partial class WorldArt
    {
        const double BarrierPivot = AnnexMap.GateI - 0.95;
        static readonly AssetLight SearchLight = PoolOfLight(0xF4F8FF, 18, 56, 0.42), PadLight = PoolOfLight(0xFFE070, 2, 12, 0.7);

        static void BaseThing(List<Item> items, Iso g, AnnexThing t, double seconds, AnimFrame f)
        {
            AnnexThing thing = t;
            double ci = t.CentreI, cj = t.CentreJ;
            string key = "m" + t.Kind + "." + t.Seed;
            switch (t.Kind)
            {
                case AnnexKind.Fence:
                {
                    int tenths = (int)Math.Round(Math.Max(t.I1 - t.I0, t.J1 - t.J0) * 10);
                    items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite("fence" + t.Seed + "." + tenths, delegate { return MakeFence(tenths / 10.0, thing.Seed == 1); }), null));
                    break;
                }
                case AnnexKind.Gate:
                {
                    foreach (double at in new[] { t.I0, t.I1 - 0.14 })
                    {
                        Sprite post = AnnexSprite("gatepost", MakeGatePost);
                        int x = g.X(at, t.J0), y = g.Y(at, t.J0, 0);
                        items.Add(Mk(ItemKind.Prop, new Box3(at, at + 0.14, t.J0, t.J0 + 0.14, 0, 20), x - post.Ax, y - post.Ay, x - post.Ax + post.Bmp.Width, y - post.Ay + post.Bmp.Height, delegate(Px q) { Stamp(q, post, x, y); }));
                    }
                    double barrier;
                    AnnexShow.GateTruck(seconds, out barrier);
                    double angle = barrier * 1.32, end = BarrierPivot + Math.Cos(angle) * 1.9, up = 11 + Math.Sin(angle) * 44, j = AnnexMap.FenceJ + 0.2;
                    items.Add(MovingItem(g, ItemKind.BridgePiece, BarrierPivot, Math.Max(BarrierPivot + 0.2, end), j - 0.05, j + 0.05, 8, up + 4, 8, delegate(Px q)
                    {
                        Iso qg = new Iso(q, g.Ox, g.Oy);
                        Point a = qg.Pt(BarrierPivot, j, 11), b = qg.Pt(end, j, up);
                        q.R(a.X - 2, a.Y - 1, 5, 13, Pal.C(Ramp.Stone, 1)); q.R(a.X - 3, a.Y - 3, 7, 5, Pal.C(Ramp.Yellow, 2));
                        for (int k = 0; k < 8; k++)
                        {
                            int x0 = a.X + (b.X - a.X) * k / 8, y0 = a.Y + (b.Y - a.Y) * k / 8, x1 = a.X + (b.X - a.X) * (k + 1) / 8, y1 = a.Y + (b.Y - a.Y) * (k + 1) / 8;
                            qg.Line(x0, y0, x1, y1, Pal.C(k % 2 == 0 ? Ramp.Red : Ramp.White, 2), 3);
                        }
                        if (Pal.Night) { int c = barrier > 0.95 ? Pal.NeonGreen : Pal.NeonRed; q.R(a.X - 1, a.Y - 6, 3, 3, c); q.RA(a.X - 4, a.Y - 9, 9, 9, c, 60); }
                    }));
                    break;
                }
                case AnnexKind.Watchtower:
                {
                    Centred(items, g, ItemKind.Building, t, AnnexSprite("tower" + (Pal.Night ? "n" : "d"), MakeWatchtower));
                    if (Pal.Night)
                    {
                        double bi, bj;
                        Beam(thing, seconds, out bi, out bj);
                        int x = g.X(ci, cj), y = g.Y(ci, cj, 60), tx = g.X(bi, bj), ty = g.Y(bi, bj, 0);
                        items.Add(Mk(ItemKind.Floating, Box3.Around(ci, cj, 0.1, 0.1, 60, 61), Math.Min(x, tx) - 30, Math.Min(y, ty) - 16, Math.Max(x, tx) + 30, Math.Max(y, ty) + 16, delegate(Px q)
                        {
                            using (SolidBrush brush = new SolidBrush(Color.FromArgb(24, 244, 248, 255)))
                                q.G.FillPolygon(brush, new[] { new Point(x, y), new Point(tx - 24, ty), new Point(tx, ty + 11), new Point(tx + 24, ty) });
                            q.R(x - 2, y - 2, 4, 4, 0xFFFFFF); q.RA(x - 5, y - 5, 10, 10, 0xF4F8FF, 70);
                        }));
                    }
                    break;
                }
                case AnnexKind.Barracks: items.Add(Standing(g, ItemKind.Building, t, AnnexSprite(key, delegate { return MakeBarracks(thing); }), null)); break;
                case AnnexKind.Command:
                    items.Add(Standing(g, ItemKind.Building, t, AnnexSprite(key, delegate { return MakeCommand(thing); }), delegate(Px q)
                    {
                        RedLamp(q, g.X(thing.I0 + 0.5, thing.J0 + 0.5), g.Y(thing.I0 + 0.5, thing.J0 + 0.5, 70), f.Ms, 300);
                    }));
                    break;
                case AnnexKind.Hangar: items.Add(Standing(g, ItemKind.Building, t, AnnexSprite(key, delegate { return MakeHangar(thing); }), null)); break;
                case AnnexKind.Radome: Centred(items, g, ItemKind.Building, t, AnnexSprite(key, MakeRadome)); break;
                case AnnexKind.RadarHut:
                {
                    int turn = ((int)Math.Round(AnnexShow.Radar(seconds) / (Math.PI / 8))) % 16;
                    Sprite dish = AnnexSprite("dish" + turn, delegate { return MakeDish(turn * Math.PI / 8); });
                    int x = g.X(ci, cj), y = g.Y(ci, cj, 44);
                    items.Add(Standing(g, ItemKind.Building, t, AnnexSprite(key, delegate { return MakeRadarHut(thing); }), delegate(Px q) { Stamp(q, dish, x, y); }));
                    break;
                }
                case AnnexKind.ArmyTruck:
                {
                    int seed = t.Seed;
                    Centred(items, g, ItemKind.Car, t, AnnexSprite("atruck" + seed, delegate { return MakeArmyTruck(0, 1, seed == 2); }));
                    break;
                }
                case AnnexKind.Jeep: Centred(items, g, ItemKind.Car, t, AnnexSprite("jeep" + t.Seed, delegate { return MakeJeep(thing.Seed); })); break;
                case AnnexKind.SentryBox: items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("sentry" + (Pal.Night ? "n" : "d"), MakeSentryBox), null)); break;
                case AnnexKind.Sandbags: items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite("sandbags", MakeSandbags), null)); break;
            }
        }

        // where the searchlight of a tower falls
        static void Beam(AnnexThing tower, double seconds, out double i, out double j)
        {
            double mid = (AnnexMap.FenceI0 + AnnexMap.FenceI1) / 2, midJ = (AnnexMap.FenceJ0 + AnnexMap.FenceJ) / 2;
            double towards = Math.Atan2(midJ - tower.CentreJ, mid - tower.CentreI) + Math.Sin(seconds * 0.5 + tower.Seed * 1.9) * 0.9;
            double far = 4.2 + Math.Sin(seconds * 0.31 + tower.Seed) * 1.4;
            i = tower.CentreI + Math.Cos(towards) * far; j = tower.CentreJ + Math.Sin(towards) * far;
        }

        /// <summary>What moves on the ground itself: the shadow of the helicopter, the dust it raises, and at night the searchlights and the lamps of its landing place.</summary>
        static void AnnexGroundLive(Px p, Iso g, double seconds, AnimFrame f)
        {
            double rotor;
            AnnexMover heli = AnnexShow.Heli(seconds, out rotor);
            if (heli.Z > 0.5)
            {
                int x = g.X(heli.I, heli.J), y = g.Y(heli.I, heli.J, 0), w = 34 - (int)(heli.Z / 8);
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(70, 0, 0, 0))) p.G.FillEllipse(brush, x - w / 2, y - w / 4, w, w / 2);
            }
            if (rotor > 0.4 && heli.Z < 30)
            {
                for (int k = 0; k < 20; k++)
                {
                    double life = (seconds * 1.3 + k / 20.0) % 1.0, a = k * 2.4;
                    double di = heli.I + Math.Cos(a) * (0.9 + life * 1.6), dj = heli.J + Math.Sin(a) * (0.9 + life * 1.6);
                    Puff(p, g.X(di, dj), g.Y(di, dj, 1 + life * 5), 1 + (int)(life * 4), 0xD8D0BC, (int)(120 * (1 - life) * rotor * (1 - heli.Z / 30)));
                }
            }
            if (!Pal.Night) return;
            foreach (AnnexThing t in AnnexMap.Things)
            {
                if (t.Kind != AnnexKind.Watchtower) continue;
                double bi, bj;
                Beam(t, seconds, out bi, out bj);
                DrawLightAt(p, SearchLight, g.X(bi, bj), g.Y(bi, bj, 0), ViewDir.PlusI, -1, 1);
            }
            for (int k = 0; k < 12; k++)
            {
                double a = k * Math.PI / 6, i = AnnexMap.HeliI + Math.Cos(a) * AnnexMap.HeliR, j = AnnexMap.HeliJ + Math.Sin(a) * AnnexMap.HeliR;
                int x = g.X(i, j), y = g.Y(i, j, 0);
                p.R(x - 1, y - 1, 2, 2, Pal.WarmLight);
                DrawLightAt(p, PadLight, x, y, ViewDir.PlusI, -1, 1);
            }
        }

        static void BaseLife(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            // the squad at drill
            for (int k = 0; k < AnnexShow.Soldiers; k++) AnnexPerson(items, g, AnnexShow.Soldier(k, seconds), City.Hash(k, 7, 911), 14);
            // the truck that goes out to the gate and comes back
            double barrier;
            AnnexMover truck = AnnexShow.GateTruck(seconds, out barrier);
            Sprite body = AnnexSprite("gatetruck", delegate { return MakeArmyTruck(1, 0, false); });
            int tx = g.X(truck.I, truck.J), ty = g.Y(truck.I, truck.J, 0);
            items.Add(Mk(ItemKind.Car, Box3.Around(truck.I, truck.J, 0.45, 0.9, 0, 24), tx - body.Ax, ty - body.Ay, tx - body.Ax + body.Bmp.Width, ty - body.Ay + body.Bmp.Height, delegate(Px q)
            {
                Stamp(q, body, tx, ty);
                if (Pal.Night) { q.RA(tx - 34, ty + 8, 26, 12, 0xFFF0C0, 46); q.R(tx - 23, ty + 4, 2, 2, 0xFFF4C8); q.R(tx - 10, ty + 11, 2, 2, 0xFFF4C8); }
            }));
            // the helicopter
            double rotor;
            AnnexMover heli = AnnexShow.Heli(seconds, out rotor);
            int turn = ((int)Math.Round(Math.Atan2(heli.Dj, heli.Di) / (Math.PI / 8)) + 32) % 16;
            Sprite sp = AnnexSprite("heli" + turn, delegate { return MakeHeli(turn * Math.PI / 8); });
            int hx = g.X(heli.I, heli.J), hy = g.Y(heli.I, heli.J, heli.Z);
            AnnexMover h = heli; double spin = rotor;
            items.Add(MovingItem(g, heli.Z > 30 ? ItemKind.Floating : ItemKind.Car, heli.I - 0.8, heli.I + 0.8, heli.J - 0.8, heli.J + 0.8, heli.Z, heli.Z + 30, 30, delegate(Px q)
            {
                Iso qg = new Iso(q, g.Ox, g.Oy);
                Stamp(q, sp, hx, hy);
                double at = spin <= 0 ? 0.7 : seconds * (3 + spin * 19);
                if (spin > 0.6) using (SolidBrush disc = new SolidBrush(Color.FromArgb((int)(46 * spin), 200, 208, 216))) q.G.FillEllipse(disc, hx - 41, hy - 24 - 21, 82, 42);
                for (int b = 0; b < (spin > 0.6 ? 2 : 4); b++)
                {
                    double a = at + b * (spin > 0.6 ? Math.PI : Math.PI / 2);
                    Point tip = qg.Pt(h.I + Math.Cos(a) * 1.25, h.J + Math.Sin(a) * 1.25, h.Z + 24);
                    qg.Line(hx, hy - 24, tip.X, tip.Y, Pal.C(Ramp.Dark, 2), spin > 0.6 ? 1 : 2);
                }
                double tail = Math.Atan2(h.Dj, h.Di) + Math.PI;
                Point hub = qg.Pt(h.I + Math.Cos(tail) * 1.15, h.J + Math.Sin(tail) * 1.15, h.Z + 14);
                double ta = spin <= 0 ? 0.4 : seconds * 31;
                qg.Line(hub.X - (int)(Math.Cos(ta) * 6), hub.Y - (int)(Math.Sin(ta) * 6), hub.X + (int)(Math.Cos(ta) * 6), hub.Y + (int)(Math.Sin(ta) * 6), Pal.C(Ramp.Dark, 3), 1);
                if (spin > 0) RedLamp(q, hx, hy - 27, f.Ms, 0);
            }));
        }

        // ---------- the fence and the gate ----------

        static Sprite MakeFence(double length, bool alongJ)
        {
            double len = length * 24;
            RayScene s = new RayScene();
            if (alongJ) s.Xf = delegate(double u, double v, double z) { return new[] { v, u, z }; };
            RMat post = RMat.Of(Ramp.Wood, -1), wire = RMat.Of(Ramp.Steel), coil = RMat.Of(Ramp.Steel, -1);
            s.Box(post, 0, 2.2, 0.2, 2.2, 0, 15);
            if (len > 18) s.Box(post, len / 2 - 1.1, len / 2 + 1.1, 0.2, 2.2, 0, 15);
            foreach (double z in new[] { 4.0, 8.0, 12.0 }) s.Box(wire, 0, len, 0.8, 1.6, z, z + 0.9);
            for (double a = 4.5; a < len; a += 4.5) s.Box(wire, a, a + 0.8, 0.9, 1.5, 2, 13);
            for (double a = 0; a < len - 1; a += 3.2)
            {
                double z = ((int)(a / 3.2)) % 2 == 0 ? 15 : 16.6;
                s.Box(coil, a, Math.Min(len, a + 3.4), 0.5, 1.9, z, z + 1.1);
            }
            return s.Render(true);
        }

        static Sprite MakeGatePost()
        {
            RayScene s = new RayScene();
            s.Box(RMat.Of(Ramp.Concrete), 0, 3.4, 0, 3.4, 0, 18);
            s.Box(RMat.Of(Ramp.Yellow), -0.6, 4, -0.6, 4, 18, 20);
            return s.Render(true);
        }

        static Sprite MakeWatchtower()
        {
            RayScene s = new RayScene();
            RMat wood = RMat.Of(Ramp.Wood), dark = RMat.Of(Ramp.Wood, -1), roof = RMat.Of(Ramp.Slate);
            s.Shadow(6, 6, 17, 16);
            foreach (double u in new[] { -11.0, 11.0 }) foreach (double v in new[] { -11.0, 11.0 }) s.Hull(wood, u - 1.4, v - 1.4, 0, u + 1.4, v - 1.4, 0, u - 1.4, v + 1.4, 0, u + 1.4, v + 1.4, 0, u * 0.74 - 1.2, v * 0.74 - 1.2, 52, u * 0.74 + 1.2, v * 0.74 - 1.2, 52, u * 0.74 - 1.2, v * 0.74 + 1.2, 52, u * 0.74 + 1.2, v * 0.74 + 1.2, 52);
            // braces across the two sides one sees
            foreach (double z in new[] { 2.0, 19.0, 36.0 })
            {
                double a = 11 - z * 0.055, b = 11 - (z + 14) * 0.055;
                s.Hull(dark, -a, a, z, -a, a, z + 1.6, b, b, z + 14, b, b, z + 15.6, -a, a + 0.9, z, b, b + 0.9, z + 15.6);
                s.Hull(dark, a, -a, z, a, -a, z + 1.6, b, b, z + 14, b, b, z + 15.6, a + 0.9, -a, z, b + 0.9, b, z + 15.6);
            }
            s.Box(dark, -12, 12, -12, 12, 52, 55);
            s.Box(wood, -10.4, 10.4, -10.4, 10.4, 55, 61);
            RMat glass = Window(Pal.WarmLightDeep);
            s.Box(glass, -9.4, 9.4, -9.4, 9.4, 61, 69);
            foreach (double u in new[] { -10.0, -0.8, 8.4 }) { s.Box(wood, u, u + 1.6, 9, 10.2, 61, 69); s.Box(wood, 9, 10.2, u, u + 1.6, 61, 69); }
            s.Box(dark, -12.6, 12.6, -12.6, 12.6, 69, 71);
            s.Hull(roof, -13, -13, 71, 13, -13, 71, -13, 13, 71, 13, 13, 71, 0, 0, 82);
            s.Frustum(RMat.Of(Ramp.Dark, 2), 'z', 0, 0, 81, 5, 0.8, 0.8, 5);
            s.Box(RMat.Of(Ramp.Stone, -1), 8, 14, 3, 8, 55, 58.4);
            return s.Render(true);
        }

        // ---------- the houses ----------

        static Sprite MakeBarracks(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.Sand), roof = t.Seed == 0 ? RMat.Of(Ramp.Pine) : RMat.Of(Ramp.Leaf, -1), frame = RMat.Of(Ramp.Cream), wood = RMat.Of(Ramp.Wood, -1);
            s.Shadow(w / 2 + 5, d / 2 + 5, w / 2 + 3, d / 2 + 3);
            s.Box(RMat.Of(Ramp.Concrete, -1), 0, w, 0, d, 0, 3);
            s.Box(wall, 2, w - 2, 2, d - 2, 3, 20);
            for (double a = 9; a < w - 14; a += 15) { s.Box(frame, a - 1, a + 8, d - 2, d - 1.5, 7, 16); s.Box(Window(Pal.WarmLightDeep), a, a + 7, d - 2, d - 1.2, 8, 15); s.Box(frame, a + 3.1, a + 3.9, d - 1.5, d - 1.0, 8, 15); }
            s.Box(wood, w - 2, w - 1.1, d / 2 - 6, d / 2 + 6, 3, 17);
            s.Box(RMat.Of(Ramp.Concrete), w - 2, w + 3, d / 2 - 8, d / 2 + 8, 0, 3);
            s.Box(frame, w - 2, w + 2.4, d / 2 - 8, d / 2 + 8, 18, 19.4);
            s.Box(RMat.Of(Ramp.Wood, -1), 0, w, 0, d, 20, 21.4);
            s.Hull(roof, -1, -1, 21, w + 1, -1, 21, -1, d + 1, 21, w + 1, d + 1, 21, -1, d / 2, 32, w + 1, d / 2, 32);
            s.Hull(wall, w - 2, 5, 21.4, w + 1.3, 5, 21.4, w - 2, d - 5, 21.4, w + 1.3, d - 5, 21.4, w - 2, d / 2, 29, w + 1.3, d / 2, 29);
            foreach (double a in new[] { w * 0.25, w * 0.7 }) { s.Box(RMat.Of(Ramp.Steel), a, a + 4, d / 2 - 2, d / 2 + 2, 28, 37); s.Box(RMat.Of(Ramp.Dark, 2), a - 1, a + 5, d / 2 - 3, d / 2 + 3, 37, 38.4); }
            Sprite sp = s.Render(true);
            FaceText(sp, t.Seed == 0 ? "1" : "2", w - 5, d - 1.0, 18, Pal.C(Ramp.Dark, 1), 1, false);
            return sp;
        }

        static Sprite MakeCommand(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.Sand), trim = RMat.Of(Ramp.Pine), frame = RMat.Of(Ramp.Cream);
            s.Shadow(w / 2 + 7, d / 2 + 7, w / 2 + 4, d / 2 + 4);
            s.Box(RMat.Of(Ramp.Concrete, -1), 0, w, 0, d, 0, 3);
            s.Box(wall, 2, w - 2, 2, d - 2, 3, 40);
            s.Box(trim, 1.4, w - 1.4, 1.4, d - 1.4, 21, 23.4);
            double door = w / 2 - 7;
            foreach (double z in new[] { 7.0, 27.0 })
            {
                for (double a = 8; a < w - 14; a += 15)
                {
                    if (z < 10 && a > door - 12 && a < door + 14) continue;
                    s.Box(frame, a - 1, a + 10, d - 2, d - 1.5, z - 1, z + 10); s.Box(Window(Pal.WarmLight), a, a + 9, d - 2, d - 1.2, z, z + 9);
                }
                for (double b = 9; b < d - 14; b += 17) { s.Box(frame, w - 2, w - 1.5, b - 1, b + 11, z - 1, z + 10); s.Box(Window(Pal.WarmLight), w - 2, w - 1.2, b, b + 10, z, z + 9); }
            }
            s.Box(RMat.Of(Ramp.Wood, -1), door, door + 14, d - 2, d - 1.1, 3, 18);
            s.Box(RMat.Of(Ramp.Dark, 1), door + 6.6, door + 7.4, d - 1.4, d - 0.8, 3, 18);
            s.Box(trim, door - 5, door + 19, d - 2, d + 5, 18.4, 20.4);
            s.Box(trim, 0.5, w - 0.5, 0.5, d - 0.5, 40, 44);
            s.Box(RMat.Of(Ramp.Stone), 3, w - 3, 3, d - 3, 43.6, 44.4);
            s.Box(RMat.Of(Ramp.Steel), w - 28, w - 14, 10, 22, 44, 51);
            s.Frustum(RMat.Of(Ramp.Dark, 2), 'z', 12, 12, 44, 25, 0.9, 0.7, 5);
            foreach (double z in new[] { 55.0, 62.0 }) s.Box(RMat.Of(Ramp.Dark, 2), 7, 17, 11.6, 12.4, z, z + 0.8);
            s.Frustum(RMat.Of(Ramp.White), 'u', 34, 50, 22, 2.4, 6, 6, 10);
            s.Box(RMat.Of(Ramp.Stone, -1), 23, 25, 33, 35, 44, 48);
            SignBoard(s, RMat.Of(Ramp.Dark, 1), Loc.T("HQ"), w / 2, d + 0.6, 45);
            Sprite sp = s.Render(true);
            SignText(sp, Loc.T("HQ"), w / 2, d + 0.6, 45, Pal.C(Ramp.White, 3));
            return sp;
        }

        static Sprite MakeHangar(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24, half = w / 2;
            RayScene s = new RayScene();
            s.Shadow(half + 8, d / 2 + 8, half + 5, d / 2 + 4);
            Func<double, double, double, double, double[]> arch = delegate(double r, double high, double v0, double v1)
            {
                List<double> pts = new List<double>();
                for (int k = 0; k <= 12; k++)
                {
                    double an = k * Math.PI / 12, u = half - Math.Cos(an) * r, z = Math.Sin(an) * high;
                    pts.AddRange(new[] { u, v0, z, u, v1, z });
                }
                return pts.ToArray();
            };
            s.Hull(RMat.Of(Ramp.Pine), arch(half - 1.5, 54, 2, d - 2));
            for (double v = 2; v < d - 4; v += (d - 7) / 5) s.Hull(RMat.Of(Ramp.Pine, 1), arch(half - 0.4, 55.4, v, v + 3));
            s.Hull(RMat.Of(Ramp.Concrete), arch(half, 56, d - 3, d - 1.4));
            // the open front: the dark inside, the two halves of the door pushed aside and the nose of a helicopter in the shade
            s.Hull(Pal.Night ? RMat.Lamp(0x7A6840) : RMat.Of(Ramp.Dark), arch(half - 12, 43, d - 2.4, d - 0.9));
            s.Box(RMat.Of(Ramp.Steel, -1), 14, 34, d - 1.4, d - 0.2, 0, 29);
            s.Box(RMat.Of(Ramp.Steel, -1), w - 34, w - 14, d - 1.4, d - 0.2, 0, 29);
            foreach (double a in new[] { 19.0, 24.0, 29.0, w - 29, w - 24, w - 19 }) s.Box(RMat.Of(Ramp.Stone, -1), a, a + 0.9, d - 0.6, d + 0.2, 0, 29);
            s.Box(RMat.Of(Ramp.Yellow, -1), 34, w - 34, d - 1.4, d - 0.4, 0, 1.4);
            RMat shade = RMat.Of(Ramp.Leaf, -1);
            s.Sphere(shade, half, d - 3.5, 12, 8.6);
            s.Sphere(RMat.Of(Ramp.Glass, -1), half - 1, d + 0.6, 13.4, 4.4);
            s.Box(RMat.Of(Ramp.Dark, 3), half - 28, half + 28, d - 0.4, d + 0.6, 22.6, 23.8);
            s.Box(RMat.Of(Ramp.Dark, 2), half - 11, half - 9.4, d - 0.4, d + 0.6, 0, 6);
            s.Box(RMat.Of(Ramp.Dark, 2), half + 9.4, half + 11, d - 0.4, d + 0.6, 0, 6);
            SignBoard(s, RMat.Of(Ramp.Dark, 1), Loc.T("HANGAR"), half, d + 0.2, 53);
            Sprite sp = s.Render(true);
            SignText(sp, Loc.T("HANGAR"), half, d + 0.2, 53, Pal.C(Ramp.White, 3));
            return sp;
        }

        // ---------- the radar ----------

        static Sprite MakeRadome()
        {
            RayScene s = new RayScene();
            s.Shadow(9, 9, 28, 26);
            s.Frustum(RMat.Of(Ramp.Concrete), 'z', 0, 0, 0, 18, 22, 20, 14);
            s.Box(RMat.Of(Ramp.Wood, -1), -5, 5, 18, 22.4, 0, 12);
            s.Frustum(RMat.Of(Ramp.Pine), 'z', 0, 0, 18, 4, 23, 23, 14);
            s.Sphere(RMat.Of(Ramp.White), 0, 0, 42, 24, 22);
            Ring(s, RMat.Of(Ramp.Stone), 0, 0, 23.2, 24.4, 41, 42, 18);
            s.Frustum(RMat.Of(Ramp.Red), 'z', 0, 0, 65, 4, 1.4, 1.4, 5);
            return s.Render(true);
        }

        static Sprite MakeRadarHut(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            s.Shadow(w / 2 + 5, d / 2 + 5, w / 2 + 2, d / 2 + 2);
            s.Box(RMat.Of(Ramp.Sand), 1, w - 1, 1, d - 1, 0, 22);
            s.Box(RMat.Of(Ramp.Pine), 0, w, 0, d, 22, 25);
            s.Box(RMat.Of(Ramp.Wood, -1), 6, 15, d - 1, d - 0.2, 0, 15);
            s.Box(Window(Pal.NeonGreen), 20, w - 6, d - 1, d - 0.2, 8, 15);
            s.Box(Window(Pal.NeonGreen), w - 1, w - 0.2, 8, d - 8, 8, 15);
            s.Frustum(RMat.Of(Ramp.Stone, -1), 'z', w / 2, d / 2, 25, 15, 5, 3, 8);
            s.Box(RMat.Of(Ramp.Steel), w / 2 - 4, w / 2 + 4, d / 2 - 4, d / 2 + 4, 39, 42);
            return s.Render(true);
        }

        static Sprite MakeDish(double angle)
        {
            RayScene s = new RayScene();
            double c = Math.Cos(angle), n = Math.Sin(angle);
            s.Xf = delegate(double u, double v, double z) { return new[] { u * c - v * n, u * n + v * c, z }; };
            RMat dish = RMat.Of(Ramp.White), back = RMat.Of(Ramp.Stone), steel = RMat.Of(Ramp.Dark, 2);
            s.Box(back, -6, -2, -2.4, 2.4, -2, 5);
            // a round dish: the back of the bowl, its pale face, the rim and the horn held out in front of it
            s.Frustum(back, 'u', 0, 6, -3, 2.6, 8, 14, 16);
            s.Frustum(dish, 'u', 0, 6, -0.4, 1.4, 14, 14.6, 16);
            s.Frustum(RMat.Of(Ramp.Steel), 'u', 0, 6, 1.0, 0.5, 9, 9, 14);
            s.Frustum(dish, 'u', 0, 6, 1.5, 0.5, 4, 4, 10);
            s.Box(steel, 1, 12, -0.5, 0.5, 5.5, 6.5);
            s.Box(steel, 1, 10, -0.4, 0.4, -4, -3.2); s.Box(steel, 9.4, 10.2, -0.4, 0.4, -4, 6);
            s.Box(RMat.Of(Ramp.Red), 11, 13.4, -1.4, 1.4, 4.8, 7.2);
            return s.Render(true);
        }

        // ---------- the vehicles ----------

        /// <summary>A lorry of the army, its middle at the origin, facing along +i (di 1) or +j (dj 1). open: without the cover over the back.</summary>
        static Sprite MakeArmyTruck(int dj, int di, bool open)
        {
            RayScene s = new RayScene();
            if (dj != 0) s.Xf = delegate(double u, double v, double z) { return new[] { v, u, z }; };
            RMat body = RMat.Fix(0x6E7A40), canvas = RMat.Fix(0x8E8A5C), dark = RMat.Of(Ramp.Dark, 1), hub = RMat.Of(Ramp.Stone);
            if (Pal.Night) { body = RMat.Fix(0x3C4430); canvas = RMat.Fix(0x4E4C3C); }
            s.Shadow(2, 2, 23, 12);
            foreach (double u in new[] { -14.0, -4.0, 14.0 })
                foreach (double v in new[] { -8.4, 8.4 })
                {
                    s.Frustum(dark, 'v', u, 4.4, v - 2, 4, 4.4, 4.4, 10);
                    s.Frustum(hub, 'v', u, 4.4, v > 0 ? v + 1.8 : v - 2.2, 0.5, 1.7, 1.7, 8);
                }
            s.Box(dark, -20, 19, -6.4, 6.4, 5, 8);
            // the back with its boards, and the cover on its hoops
            s.Box(body, -21, 4, -9, 9, 8, 13);
            if (!open)
            {
                s.Hull(canvas, -21, -9, 13, 4, -9, 13, -21, 9, 13, 4, 9, 13, -21, -8.6, 19, 4, -8.6, 19, -21, 8.6, 19, 4, 8.6, 19, -21, -5, 23, 4, -5, 23, -21, 5, 23, 4, 5, 23);
                foreach (double u in new[] { -15.0, -7.0, 1.0 }) s.Box(body, u, u + 0.9, -9.3, 9.3, 13, 19);
                s.Box(dark, -21.4, -20.6, -6, 6, 13, 20);
            }
            else
            {
                s.Box(RMat.Of(Ramp.Wood), -18, -10, -6, 1, 13, 18);
                s.Box(RMat.Of(Ramp.Wood, -1), -8, 0, -2, 7, 13, 17);
            }
            // the cab and the bonnet
            s.Box(body, 6, 15, -9, 9, 8, 15);
            s.Hull(Window(0x8AA0B0), 6.4, -8.4, 15, 15.2, -8.4, 15, 6.4, 8.4, 15, 15.2, 8.4, 15, 6.4, -8.4, 20, 13, -8.4, 20, 6.4, 8.4, 20, 13, 8.4, 20);
            foreach (double v in new[] { -8.8, -0.5, 7.8 }) s.Box(body, 14, 15.4, v, v + 1, 15, 19.6);
            s.Box(body, 6, 8, -9.1, 9.1, 15, 20);
            s.Box(body, 5.6, 13.8, -9.2, 9.2, 20, 22);
            s.Box(body, 15, 21, -7.6, 7.6, 8, 13.4);
            s.Box(dark, 20.6, 22, -9, 9, 6, 9);
            foreach (double v in new[] { -6.0, 4.0 }) s.Box(RMat.Lamp(Pal.Night ? 0xFFF4C8 : 0xD8DCC8), 20.8, 21.6, v, v + 2, 9.6, 11.8);
            return s.Render(true);
        }

        static Sprite MakeJeep(int seed)
        {
            RayScene s = new RayScene();
            RMat body = RMat.Fix(seed == 0 ? 0x74804A : 0x8A8458), dark = RMat.Of(Ramp.Dark, 1), hub = RMat.Of(Ramp.Stone);
            if (Pal.Night) body = RMat.Fix(0x424A34);
            s.Shadow(1, 1, 16, 9);
            foreach (double u in new[] { -9.0, 9.0 })
                foreach (double v in new[] { -6.2, 6.2 })
                {
                    s.Frustum(dark, 'v', u, 3.8, v - 1.6, 3.2, 3.8, 3.8, 10);
                    s.Frustum(hub, 'v', u, 3.8, v > 0 ? v + 1.4 : v - 1.8, 0.5, 1.5, 1.5, 8);
                }
            s.Box(body, -14, 13, -6.4, 6.4, 4, 9.4);
            s.Box(body, 5, 14, -6, 6, 9, 11);
            s.Box(RMat.Of(Ramp.Dark, 2), -12, 3, -5, 5, 9.4, 10);
            foreach (double v in new[] { -4.4, 1.4 }) s.Box(RMat.Of(Ramp.Wood, -1), -5, -2.4, v, v + 3, 10, 14.6);
            foreach (double v in new[] { -6.2, -0.4, 5.4 }) s.Box(dark, 3.6, 4.6, v, v + 0.9, 11, 16);
            s.Box(dark, 3.6, 4.6, -6.2, 6.3, 15.4, 16.4);
            s.Box(dark, -13, -12, -6.2, -5.2, 10, 17); s.Box(dark, -13, -12, 5.2, 6.2, 10, 17); s.Box(dark, -13, -12, -6.2, 6.2, 16, 17);
            s.Frustum(dark, 'u', 0, 8, -16.4, 2.4, 3.4, 3.4, 10);
            foreach (double v in new[] { -5.0, 3.2 }) s.Box(RMat.Lamp(Pal.Night ? 0xFFF4C8 : 0xD8DCC8), 13.8, 14.6, v, v + 1.8, 6.6, 8.6);
            return s.Render(true);
        }

        static Sprite MakeSentryBox()
        {
            RayScene s = new RayScene();
            s.Shadow(11, 11, 10, 10);
            s.Box(RMat.Of(Ramp.Sand), 1.4, 15.4, 1.4, 15.4, 0, 22);
            s.Box(RMat.Of(Ramp.Dark, 1), 4, 12, 15.4, 16, 0, 18);
            s.Box(Window(Pal.WarmLight), 15.4, 16, 4, 13, 11, 18);
            s.Box(RMat.Of(Ramp.Red), 1, 15.8, 1, 15.8, 5, 7);
            s.Hull(RMat.Of(Ramp.Pine), -0.6, -0.6, 22, 17.4, -0.6, 22, -0.6, 17.4, 22, 17.4, 17.4, 22, 8.4, 8.4, 28);
            return s.Render(true);
        }

        static Sprite MakeSandbags()
        {
            RayScene s = new RayScene();
            s.Shadow(17, 8, 19, 7);
            for (int row = 0; row < 3; row++)
                for (double a = row * 3.4; a < 29 - row * 3.4 - 4; a += 7)
                {
                    RMat bag = RMat.Of(Ramp.Sand, (row + (int)(a / 7)) % 2 == 0 ? 0 : -1);
                    double z = row * 3;
                    s.Hull(bag, a, 3, z, a + 6.6, 3, z, a, 9.6, z, a + 6.6, 9.6, z, a + 0.8, 3.8, z + 3, a + 5.8, 3.8, z + 3, a + 0.8, 8.8, z + 3, a + 5.8, 8.8, z + 3);
                }
            return s.Render(true);
        }

        // ---------- the helicopter ----------

        static Sprite MakeHeli(double angle) { return MakeHeli(angle, false); }

        static Sprite MakeHeli(double angle, bool rescue)
        {
            RayScene s = new RayScene();
            double c = Math.Cos(angle), n = Math.Sin(angle);
            s.Xf = delegate(double u, double v, double z) { return new[] { u * c - v * n, u * n + v * c, z }; };
            RMat body = rescue ? RMat.Fix(Pal.Night ? 0x8C9096 : 0xF0F0EC) : RMat.Fix(Pal.Night ? 0x3A4430 : 0x66743E), tailMat = rescue ? RMat.Fix(Pal.Night ? 0x6A2820 : 0xD84A2A) : body, dark = RMat.Of(Ramp.Dark, 2), glass = RMat.Glassy(0);
            foreach (double v in new[] { -7.0, 7.0 })
            {
                s.Box(dark, -9, 12, v - 0.8, v + 0.8, 0, 1.6);
                foreach (double u in new[] { -5.0, 6.0 }) s.Box(dark, u, u + 1.2, v * 0.82 - 0.7, v * 0.82 + 0.7, 1.4, 7);
            }
            s.Hull(body, -9, -5, 7, 8, -5.6, 7, -9, 5, 7, 8, 5.6, 7, -9, -5.6, 14, 8, -6, 13, -9, 5.6, 14, 8, 6, 13, -5, -3.6, 18, 5, -3.6, 18, -5, 3.6, 18, 5, 3.6, 18, 15, -2.4, 9, 15, 2.4, 9);
            s.Sphere(glass, 9.6, 0, 11.6, 5.4);
            foreach (double v in new[] { -6.2, 5.4 }) s.Box(glass, -3, 4, v, v + 0.8, 10, 15);
            s.Frustum(tailMat, 'u', 0, 13, -28, 20, 1.3, 3.4, 8);
            s.Hull(tailMat, -29, -0.7, 12, -24, -0.7, 12, -29, 0.7, 12, -24, 0.7, 12, -31, -0.7, 22, -28.4, -0.7, 22, -31, 0.7, 22, -28.4, 0.7, 22);
            s.Box(body, -23, -20, -7, 7, 12.4, 13.4);
            s.Frustum(dark, 'z', 0, 0, 18, 6.4, 1.2, 1.2, 6);
            s.Frustum(RMat.Of(Ramp.Stone, -1), 'z', 0, 0, 23, 1.6, 2.4, 2.4, 8);
            return s.Render(true);
        }
    }
}
