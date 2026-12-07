// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ClaudeTogether
{
    // The cargo port: the edge of the quay, the great ships (a container ship, a bulk carrier, a tanker) that come, lie and go (PortShow), the tugs and the pilot's boat, the floodlights and
    // the arm that fills the tankers. Every shipping line is made up (Brands).
    static partial class WorldArt
    {
        // ---------- the quay ----------

        static void PortMarks(Iso g, Px p)
        {
            PortLaneMarks(g);
            double i0 = SeaSheet.PortI0, i1 = SeaSheet.PortI1, j1 = SeaSheet.PortJ1, q = SeaSheet.Quay;
            int wall = Pal.C(Ramp.Concrete, 1), joint = Pal.C(Ramp.Concrete, 0), coping = Pal.C(Ramp.Concrete, 3), yellow = Pal.C(Ramp.Yellow, 2), dark = Pal.C(Ramp.Dark, 1);
            // the two sides one can see
            g.Poly(wall, g.Pt(i0, j1, 0), g.Pt(i1, j1, 0), g.Pt(i1, j1, -10), g.Pt(i0, j1, -10));
            g.Poly(joint, g.Pt(i1, q, 0), g.Pt(i1, j1, 0), g.Pt(i1, j1, -10), g.Pt(i1, q, -10));
            for (double i = i0 + 1; i < i1; i += 2) g.Line(g.X(i, j1), g.Y(i, j1, 0), g.X(i, j1), g.Y(i, j1, -10), joint, 1);
            for (double j = q + 1; j < j1; j += 2) g.Poly(dark, g.Pt(i1, j - 0.2, -2), g.Pt(i1, j + 0.2, -2), g.Pt(i1, j + 0.2, -8), g.Pt(i1, j - 0.2, -8));
            g.Poly(coping, g.Pt(i0, j1 - 0.3, 0), g.Pt(i1, j1 - 0.3, 0), g.Pt(i1, j1, 0), g.Pt(i0, j1, 0));
            // the side the ships lie against: yellow and black along its edge
            for (double j = q; j < j1; j += 1.0) g.Poly(((int)j & 1) == 0 ? yellow : dark, g.Pt(i0, j, 0), g.Pt(i0 + 0.22, j, 0), g.Pt(i0 + 0.22, Math.Min(j1, j + 1), 0), g.Pt(i0, Math.Min(j1, j + 1), 0));
            // the rails the great cranes stand on, and the guideways of the carriers
            foreach (double i in new[] { PortYard.WaterRailI, PortYard.LandRailI })
            {
                g.Line(g.X(i, q + 1), g.Y(i, q + 1, 0), g.X(i, j1 - 1), g.Y(i, j1 - 1, 0), Pal.C(Ramp.Steel, 1), 1);
                g.Line(g.X(i + 0.18, q + 1), g.Y(i + 0.18, q + 1, 0), g.X(i + 0.18, j1 - 1), g.Y(i + 0.18, j1 - 1, 0), Pal.C(Ramp.Steel, 3), 1);
            }
            for (int k = 0; k < PortYard.Lanes; k++)
                foreach (double side in new[] { -1.95, 1.95 })
                {
                    double v = PortYard.LaneJ(k) + side;
                    g.Line(g.X(PortYard.LandI - 0.6, v), g.Y(PortYard.LandI - 0.6, v, 0), g.X(PortYard.TransferI + 0.6, v), g.Y(PortYard.TransferI + 0.6, v, 0), yellow, 1);
                    for (double i = PortYard.LandI + 0.4; i < PortYard.TransferI; i += 1.4) g.Poly(Pal.C(Ramp.White, 2), g.Pt(i, v - 0.06, 0), g.Pt(i + 0.14, v - 0.06, 0), g.Pt(i + 0.14, v + 0.06, 0), g.Pt(i, v + 0.06, 0));
                }
            // the row of the straddle carrier and its three places
            foreach (double i in new[] { PortYard.StraddleI - 0.85, PortYard.StraddleI + 0.85 })
                g.Line(g.X(i, q + 2), g.Y(i, q + 2, 0), g.X(i, j1 - 2), g.Y(i, j1 - 2, 0), Pal.C(Ramp.White, 2), 1);
            foreach (double v in PortYard.StraddleSpot)
                foreach (double end in new[] { v - PortYard.BoxDeep / 2 - 0.2, v + PortYard.BoxDeep / 2 + 0.2 })
                    g.Line(g.X(PortYard.StraddleI - 0.5, end), g.Y(PortYard.StraddleI - 0.5, end, 0), g.X(PortYard.StraddleI + 0.5, end), g.Y(PortYard.StraddleI + 0.5, end, 0), yellow, 1);
        }

        // ---------- the wakes ----------

        static void PortGroundLive(Px p, Iso g, double seconds)
        {
            int white = Pal.Shift(0xE8F4F8);
            Ship s = PortShow.At(seconds);
            double t = seconds - PortShow.Current(seconds) * PortShow.Period;
            if (s.Visible && s.Speed > 0.15) Wake(p, g, s.I, s.J, PortShow.Long, 2.6, t >= PortShow.Leave, Math.Min(1, s.Speed / 1.6), seconds, white);
            for (int k = 0; k < PortShow.Tugs; k++)
            {
                Tug u = PortShow.TugAt(k, seconds);
                if (u.Visible && u.Speed > 0.15 && u.Heading != 2) Wake(p, g, u.I, u.J, PortShow.TugLong, k == 2 ? 0.4 : 0.7, u.Heading == 1, Math.Min(1, u.Speed / 1.6), seconds, white);
            }
            // foam at the foot of the quay's south wall
            for (double i = SeaSheet.PortI0; i < SeaSheet.PortI1; i += 0.6)
            {
                double w = Math.Sin(seconds * 1.4 + i * 2.7);
                if (w > 0.2) p.RA(g.X(i, SeaSheet.PortJ1 + 0.12), g.Y(i, SeaSheet.PortJ1 + 0.12, -10), 6, 1, white, (int)(w * 170));
            }
        }

        // foam behind something that goes along j: behind its stern when it goes towards -j, before its bow end when it goes backwards or towards +j
        static void Wake(Px p, Iso g, double i, double j, double length, double half, bool towardsPlus, double strength, double seconds, int white)
        {
            double from = towardsPlus ? j - length / 2 : j + length / 2, way = towardsPlus ? -1 : 1;
            for (int k = 0; k < 22; k++)
            {
                double back = k * 0.45 + (seconds * 1.5) % 0.45, spread = half * 0.4 + back * 0.17;
                int alpha = (int)(strength * Math.Max(0, 180 - k * 8));
                if (alpha <= 6) continue;
                foreach (double side in new[] { -spread, spread, Math.Sin(k * 2.7 + seconds * 4) * half * 0.35 })
                {
                    double b = from + way * back;
                    if (b < SeaSheet.Quay + 0.2) continue;
                    p.RA(g.X(i + side, b) - 3, g.Y(i + side, b, 0), 7, 2, white, alpha);
                }
            }
        }

        // ---------- the ships, tugs and what stands on the quay ----------

        static bool PortItem(List<Item> items, Iso g, AnnexThing t, double seconds, AnimFrame f)
        {
            AnnexThing thing = t;
            string night = Pal.Night ? "n" : "d";
            if (PortLandItem(items, g, t, seconds, f)) return true;
            switch (t.Kind)
            {
                case AnnexKind.ContainerStack:
                    {
                        int seed = t.Seed;
                        double wide = t.I1 - t.I0;
                        items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite("stack" + seed + ":" + wide + (Pal.Night ? "n" : "d"), delegate { return MakeStack(seed, wide); }), null));
                        return true;
                    }
                case AnnexKind.FloodMast:
                    items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite("floodmast" + night, delegate { return MakeFloodMast(); }), delegate(Px q)
                    {
                        if (!Pal.Night) return;
                        Iso qg = new Iso(q, g.Ox, g.Oy);
                        int x = qg.X(thing.CentreI, thing.CentreJ), y = qg.Y(thing.CentreI, thing.CentreJ, 156);
                        LampGlow(q.G, x, y, 40, 130);
                        Glaze(q.G, 0xFFF0C0, 16, new Point(x - 6, y), new Point(x + 6, y), new Point(x + 90, y + 160), new Point(x - 90, y + 160));
                    }));
                    return true;
                case AnnexKind.LoadingArm:
                    {
                        Ship s = PortShow.At(seconds);
                        double t0 = seconds - PortShow.Current(seconds) * PortShow.Period;
                        double reach = s.Working && s.Kind == PortShow.Tanker ? Math.Min(1, Math.Min((t0 - PortShow.RopesDone) / 12.0, (PortShow.WorkEnd - t0) / 12.0)) : 0;
                        items.Add(MovingItem(g, ItemKind.Prop, thing.I0, thing.I1, thing.J0, thing.J1, 0, 74, 70, delegate(Px q)
                        {
                            Iso qg = new Iso(q, g.Ox, g.Oy);
                            double ci = thing.CentreI, cj = thing.CentreJ;
                            qg.Box(ci - 0.35, cj - 0.35, 0, 0.7, 0.7, 14, Ramp.Yellow);
                            Point foot = qg.Pt(ci, cj, 14), elbow = qg.Pt(ci + 0.3 - reach * 0.9, cj, 66 - reach * 6);
                            // folded: the outer pipe hangs straight down; out: it reaches over to the ship's manifold
                            Point folded = qg.Pt(ci + 0.35, cj, 26), over = qg.Pt(PortShow.BerthI + PortShow.Beam / 2 - 0.5, cj, 38);
                            Point end = new Point((int)Math.Round(folded.X + (over.X - folded.X) * reach), (int)Math.Round(folded.Y + (over.Y - folded.Y) * reach));
                            qg.Line(foot.X, foot.Y, elbow.X, elbow.Y, Pal.C(Ramp.Steel, 1), 3);
                            qg.Line(elbow.X, elbow.Y, end.X, end.Y, Pal.C(Ramp.Steel, 2), 3);
                            q.R(elbow.X - 2, elbow.Y - 2, 6, 6, Pal.C(Ramp.Red, 2));
                            q.R(end.X - 1, end.Y - 1, 5, 5, Pal.C(Ramp.Red, 1));
                        }));
                        return true;
                    }
            }
            return false;
        }

        static void PortItems(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            YardItems(items, g, seconds);
            PortLandItems(items, g, seconds, f);
            Ship s = PortShow.At(seconds);
            if (s.Visible) ShipItem(items, g, s, seconds);
            for (int k = 0; k < PortShow.Tugs; k++)
            {
                Tug u = PortShow.TugAt(k, seconds);
                if (!u.Visible) continue;
                bool pilot = k == 2;
                int heading = u.Heading;
                double length = pilot ? 2.0 : PortShow.TugLong, beam = pilot ? 1.1 : PortShow.TugBeam;
                double w = heading == 2 ? length : beam, d = heading == 2 ? beam : length;
                string key = (pilot ? "pilot" : "tug") + heading + (Pal.Night ? "n" : "d");
                Sprite sp = AnnexSprite(key, delegate { return MakeTug(pilot, heading); });
                double i0 = u.I - w / 2, j0 = u.J - d / 2;
                int x = g.X(i0, j0), y = g.Y(i0, j0, 0) + (int)Math.Round(Math.Sin(seconds * 2.1 + k) * 0.8);
                items.Add(Mk(ItemKind.Prop, new Box3(i0, i0 + w, j0, j0 + d, 0, 40), x - sp.Ax, y - sp.Ay - 1, x - sp.Ax + sp.Bmp.Width, y - sp.Ay + sp.Bmp.Height + 2, delegate(Px q) { Stamp(q, sp, x, y); }));
            }
        }

        static readonly Ramp[] lineRamps = { Ramp.Blue, Ramp.Red, Ramp.Green, Ramp.Orange };
        const int ShipBays = 5;
        static double ShipBayV(int bay) { return 96 + bay * 90; }

        static void ShipItem(List<Item> items, Iso g, Ship s, double seconds)
        {
            string night = Pal.Night ? "n" : "d";
            int kind = s.Kind, line = s.Line;
            bool open = kind == PortShow.Bulk && s.Working;
            Sprite hull = AnnexSprite("ship" + kind + line + (open ? "o" : "c") + night, delegate { return MakeShip(kind, line, open, false); });
            Sprite house = AnnexSprite("shiphouse" + line + night, delegate { return MakeShip(kind, line, false, true); });
            double i0 = s.I - PortShow.Beam / 2, j0 = s.J - PortShow.Long / 2;
            int x = g.X(i0, j0), y = g.Y(i0, j0, 0);
            // the containers on deck, bay by bay from the bow, a column for each row
            bool boxes = kind == PortShow.Container;
            Sprite[] columns = new Sprite[ShipBays * PortYard.ShipRows];
            if (boxes)
                for (int b = 0; b < ShipBays; b++)
                    for (int row = 0; row < PortYard.ShipRows; row++)
                    {
                        int[] code = { -1, -1, -1 };
                        for (int tier = 0; tier < PortYard.ShipTiers; tier++)
                        {
                            int index = tier * PortYard.ShipRows + row;
                            if (PortYard.ShipHas(seconds, b, index)) code[tier] = PortYard.ShipColour(seconds, b, index);
                        }
                        columns[b * PortYard.ShipRows + row] = ColumnSprite(code[0], code[1], code[2]);
                    }
            // what the great cranes hold over the deck
            Hoist[] hoists = new Hoist[PortYard.Lanes];
            for (int k = 0; k < PortYard.Lanes; k++) hoists[k] = PortYard.Crane(k, seconds);
            const int deckTop = PortYard.ShipDeck + PortYard.ShipTiers * PortYard.Tier;
            Ship ship = s;
            items.Add(Mk(ItemKind.Building, new Box3(i0, i0 + PortShow.Beam, j0, j0 + PortShow.Long, 0, 124), x - hull.Ax - 40, y - hull.Ay - 10, x - hull.Ax + hull.Bmp.Width + 60, y - hull.Ay + hull.Bmp.Height + 20, delegate(Px q)
            {
                Stamp(q, hull, x, y);
                Iso qg = new Iso(q, g.Ox, g.Oy);
                if (boxes)
                    for (int b = 0; b < ShipBays; b++)
                    {
                        // a moored ship lies exactly at the berth; while it moves the cranes hold nothing over it
                        double bj = ship.J - PortShow.Long / 2 + 4 + 3.75 * b + 0.02, bi = ship.I - PortShow.BerthI;
                        int k = b / 2;
                        bool low = b % 2 == 0 && ship.Moored && hoists[k].I < HoistOnShip && hoists[k].Z < deckTop;
                        bool drawn = false;
                        for (int row = 0; row < PortYard.ShipRows; row++)
                        {
                            double ci = PortYard.ShipRowI(row) + bi;
                            if (low && !drawn && ci > hoists[k].I + 0.05) { DrawHoist(q, qg, hoists[k], PortYard.LaneJ(k), PortYard.BoomZ - 4); drawn = true; }
                            StampColumn(q, qg, columns[b * PortYard.ShipRows + row], ci, bj, PortYard.ShipDeck);
                        }
                        if (low && !drawn) DrawHoist(q, qg, hoists[k], PortYard.LaneJ(k), PortYard.BoomZ - 4);
                    }
                if (boxes && ship.Moored)
                    for (int k = 0; k < PortYard.Lanes; k++)
                        if (hoists[k].I < HoistOnShip && hoists[k].Z >= deckTop) DrawHoist(q, qg, hoists[k], PortYard.LaneJ(k), PortYard.BoomZ - 4);
                Stamp(q, house, x, y);
                if (ship.Ropes > 0)
                    foreach (double v in new[] { 2.2, 8.0, PortShow.Long - 6.0, PortShow.Long - 1.4 })
                    {
                        double side = i0 + PortShow.Beam - 0.1, bj = j0 + v + (v < PortShow.Long / 2 ? -1.0 : 1.0);
                        Point a = qg.Pt(side, j0 + v, 30), b = qg.Pt(SeaSheet.PortI0 + 0.4, bj, 8);
                        Point end = new Point(a.X + (int)Math.Round((b.X - a.X) * ship.Ropes), a.Y + (int)Math.Round((b.Y - a.Y) * ship.Ropes));
                        qg.Line(a.X, a.Y, (a.X + end.X) / 2, (a.Y + end.Y) / 2 + 4, Pal.C(Ramp.Cream, 1), 1);
                        qg.Line((a.X + end.X) / 2, (a.Y + end.Y) / 2 + 4, end.X, end.Y, Pal.C(Ramp.Cream, 1), 1);
                    }
                if (Pal.Night)
                {
                    LampGlow(q.G, qg.X(i0 + PortShow.Beam / 2, j0 + 2), qg.Y(i0 + PortShow.Beam / 2, j0 + 2, 70), 18, 120);
                    LampGlow(q.G, qg.X(i0 + PortShow.Beam / 2, j0 + 25), qg.Y(i0 + PortShow.Beam / 2, j0 + 25, 118), 22, 120);
                }
            }));
            if (!s.Moored)
            {
                double fi = s.I, fj = j0 + 654.0 / 24;
                items.Add(Over(g, fi, fj, 150, 110, delegate(Px q)
                {
                    for (int k = 0; k < 8; k++)
                    {
                        double age = (seconds * 0.3 + k / 8.0) % 1.0;
                        Puff(q, g.X(fi, fj) + (int)(age * 46), g.Y(fi, fj, 122) - (int)(age * 54), 4 + (int)(age * 11), 0x80868E, (int)(140 * (1 - age)));
                    }
                }));
            }
        }

        // the hull and the deck, or (part) the house with its funnel and boats
        static Sprite MakeShip(int kind, int line, bool open, bool part)
        {
            double w = PortShow.Beam * 24, d = PortShow.Long * 24;
            RayScene s = new RayScene();
            RMat keel = RMat.Of(Ramp.Red, 1), white = RMat.Of(Ramp.White, 3), whiteShade = RMat.Of(Ramp.White, 2), dark = RMat.Of(Ramp.Dark, 1), steel = RMat.Of(Ramp.Steel, 2), steelDark = RMat.Of(Ramp.Steel, 1);
            RMat band = RMat.Of(lineRamps[line], 2);
            RMat body = kind == PortShow.Container ? RMat.Of(lineRamps[line], 1) : (kind == PortShow.Bulk ? RMat.Of(Ramp.Dark, 2) : RMat.Of(Ramp.Slate, 1));
            RMat deck = kind == PortShow.Tanker ? RMat.Of(Ramp.Red, 1) : RMat.Of(Ramp.Terra, 1);
            RMat lit = Pal.Night ? RMat.Lamp(Pal.WarmLight) : RMat.Glassy(0);
            Action<RMat, double, double, double> hull = delegate(RMat m, double z0, double z1, double inset)
            {
                double[] us = { w / 2, w - 38 - inset, w - inset, w - inset, w - 18 - inset, 18 + inset, inset, inset, 38 + inset };
                double[] vs = { inset, 40, 110, d - 28, d - 2 - inset, d - 2 - inset, d - 28, 110, 40 };
                double[] flat = new double[us.Length * 6];
                for (int k = 0; k < us.Length; k++)
                {
                    flat[k * 6] = us[k]; flat[k * 6 + 1] = vs[k]; flat[k * 6 + 2] = z0;
                    flat[k * 6 + 3] = us[k]; flat[k * 6 + 4] = vs[k]; flat[k * 6 + 5] = z1;
                }
                s.Hull(m, flat);
            };
            if (!part)
            {
                hull(keel, 0, 9, 3);
                hull(body, 9, 28, 0);
                hull(white, 28, 29, 0);
                hull(deck, 29, 32, 4);
                // the forecastle with its winches and mast
                s.Hull(body, w / 2, 4, 30, w - 36, 42, 30, w - 6, 92, 30, 6, 92, 30, 36, 42, 30, w / 2, 4, 42, w - 36, 42, 42, w - 6, 92, 42, 6, 92, 42, 36, 42, 42);
                s.Box(steelDark, w / 2 - 26, w / 2 - 12, 56, 70, 42, 50); s.Box(steelDark, w / 2 + 12, w / 2 + 26, 56, 70, 42, 50);
                s.Box(steel, w / 2 - 1.4, w / 2 + 1.4, 44, 47, 42, 78);
                s.Box(steel, w / 2 - 12, w / 2 + 12, 44.6, 46.4, 66, 68);
                s.Sphere(RMat.Lamp(Pal.Night ? Pal.NeonWhite : 0xE0E0E0), w / 2, 45.5, 80, 2.4);
                // what is on the main deck
                if (kind == PortShow.Container)
                {
                    for (int b = 0; b <= ShipBays; b++) { double v = ShipBayV(b) - 3; s.Box(steelDark, 8, w - 8, v - 0.6, v + 1.2, 32, 34); }
                }
                else if (kind == PortShow.Bulk)
                {
                    for (int b = 0; b < 5; b++)
                    {
                        double v0 = 100 + b * 90, v1 = v0 + 74;
                        s.Box(steelDark, 30, w - 30, v0, v1, 32, 40);
                        if (open)
                        {
                            s.Box(dark, 36, w - 36, v0 + 6, v1 - 6, 40, 40.6);
                            s.Hull(RMat.Of(b % 2 == 0 ? Ramp.Terra : Ramp.Sand, 1), 44, v0 + 12, 40, w - 44, v0 + 12, 40, 44, v1 - 12, 40, w - 44, v1 - 12, 40, w / 2, (v0 + v1) / 2 - 8, 52, w / 2, (v0 + v1) / 2 + 8, 52);
                            s.Box(band, 8, 26, v0 + 2, v1 - 2, 32, 46);                          // the cover, slid to one side
                        }
                        else
                        {
                            s.Box(band, 32, w - 32, v0 + 2, v1 - 2, 40, 45);
                            for (double v = v0 + 18; v < v1 - 8; v += 18) s.Box(steel, 32, w - 32, v, v + 1.4, 45, 46);
                        }
                    }
                }
                else
                {
                    foreach (double u in new[] { w / 2 - 20, w / 2, w / 2 + 20 }) { s.Frustum(steel, 'v', u, 40, 100, 430, 3.4, 3.4, 8); for (double v = 120; v < 520; v += 50) s.Box(steelDark, u - 2, u + 2, v, v + 4, 32, 38); }
                    for (int b = 0; b < 4; b++) foreach (double u in new[] { 36.0, w - 36 }) { double v = 150 + b * 105; s.Sphere(RMat.Of(Ramp.Cream, 2), u, v, 30, 18, 32); s.Box(whiteShade, u - 4, u + 4, v - 4, v + 4, 46, 51); }
                    s.Box(RMat.Of(Ramp.Yellow, 2), w / 2 - 10, w - 6, 386, 402, 36, 40);                     // the manifold the arm couples to
                    for (double v = 388; v < 400; v += 6) s.Frustum(steelDark, 'u', v, 40, w - 8, 8, 2.6, 2.6, 8);
                    s.Box(steel, w / 2 - 6, w / 2 + 6, 120, 540, 44, 45.4);                                  // the walkway over the pipes
                }
                // the rail along the side towards the quay
                for (double v = 116; v < d - 40; v += 20) s.Box(steel, w - 3.4, w - 2.2, v, v + 1.4, 32, 41);
                s.Box(steel, w - 3.4, w - 2.4, 112, d - 40, 40, 41.2);
            }
            // the house aft: four floors, the bridge on top with its wings, the funnel behind
            double a0 = 566, a1 = 632;
            if (part)
            {
                s.Box(white, 32, w - 32, a0, a1, 32, 100);
                for (int floor = 0; floor < 4; floor++)
                {
                    double z = 38 + floor * 15;
                    s.Box(whiteShade, 28, w - 28, a0 - 2, a1 + 3, z + 10, z + 12);
                    for (double u = 40; u < w - 46; u += 15) s.Box(lit, u, u + 8, a1, a1 + 1.4, z, z + 7);
                    for (double v = a0 + 8; v < a1 - 8; v += 14) s.Box(lit, w - 32.4, w - 30.8, v, v + 7, z, z + 7);
                }
                s.Box(white, 8, w - 8, a0 + 6, a1 - 8, 100, 103);
                s.Box(dark, 20, w - 20, a0 + 10, a1 - 14, 103, 112);
                s.Box(lit, 22, w - 22, a1 - 14.6, a1 - 13, 104.4, 110.6);
                s.Box(lit, w - 20.6, w - 19, a0 + 12, a1 - 18, 104.4, 110.6);
                for (double u = 34; u < w - 26; u += 14) s.Box(white, u, u + 1.6, a1 - 14.8, a1 - 12.6, 103, 112);
                s.Box(white, 16, w - 16, a0 + 6, a1 - 10, 112, 115);
                s.Box(steel, w / 2 - 1.4, w / 2 + 1.4, a0 + 20, a0 + 23, 115, 140);
                s.Box(steel, w / 2 - 16, w / 2 + 16, a0 + 20.6, a0 + 22.4, 128, 130);
                s.Box(whiteShade, w / 2 - 9, w / 2 + 9, a0 + 19, a0 + 24, 136, 139);
                s.Sphere(RMat.Lamp(Pal.NeonRed), 10, a1 - 16, 106, 2.4); s.Sphere(RMat.Lamp(Pal.NeonGreen), w - 10, a1 - 16, 106, 2.4);
                s.Box(white, w / 2 - 24, w / 2 + 24, 640, 664, 32, 72);
                s.Box(band, w / 2 - 22, w / 2 + 22, 642, 662, 72, 104);
                s.Box(white, w / 2 - 22.6, w / 2 + 22.6, 641.4, 662.6, 86, 92);
                s.Box(dark, w / 2 - 20, w / 2 + 20, 644, 660, 104, 120);
                // lifeboats beside the house
                foreach (double z in new[] { 52.0, 82.0 }) s.Hull(RMat.Of(Ramp.Orange, 2), w - 30, a0 + 8, z, w - 16, a0 + 16, z, w - 16, a0 + 44, z, w - 30, a0 + 52, z, w - 34, a0 + 16, z, w - 34, a0 + 44, z, w - 23, a0 + 18, z - 8, w - 23, a0 + 42, z - 8);
            }
            Sprite sp = s.Render(true);
            if (part) return sp;
            Brand brand = Brands.Find(PortShow.Line[line]);
            string name = brand.Name.ToUpperInvariant();
            FaceText(sp, name, w, 440 + PixelFont.Width(name), 26, 0xF4F1E6, 2, true);
            return sp;
        }

        static Sprite MakeTug(bool pilot, int heading)
        {
            double len = (pilot ? 2.0 : PortShow.TugLong) * 24, beam = (pilot ? 1.1 : PortShow.TugBeam) * 24;
            RayScene s = new RayScene();
            // the boat is built along u with its bow at the high end, then turned
            if (heading == 0) s.Xf = delegate(double u, double v, double z) { return new[] { v, len - u, z }; };
            else if (heading == 1) s.Xf = delegate(double u, double v, double z) { return new[] { beam - v, u, z }; };
            RMat side = pilot ? RMat.Of(Ramp.Orange, 2) : RMat.Of(Ramp.Dark, 1), deck = RMat.Of(Ramp.Wood, 1), white = RMat.Of(Ramp.White, 3), red = RMat.Of(Ramp.Red, 2), tyre = RMat.Of(Ramp.Dark, 0), steel = RMat.Of(Ramp.Steel, 2);
            RMat lit = Pal.Night ? RMat.Lamp(Pal.WarmLight) : RMat.Glassy(0);
            double bow = len - 1, half = beam / 2;
            s.Hull(side, 3, 3, 0, 3, beam - 3, 0, len - 20, 4, 0, len - 20, beam - 4, 0, bow - 4, half, 0, 1, 1, 10, 1, beam - 1, 10, len - 18, 1, 10, len - 18, beam - 1, 10, bow, half, 11);
            s.Box(deck, 3, len - 18, 3, beam - 3, 10, 11);
            if (!pilot)
            {
                s.Box(red, 2, len - 18, 1, beam - 1, 6, 8);
                for (double u = 6; u < len - 22; u += 11) { s.Sphere(tyre, u, beam, 7, 3.2); s.Sphere(tyre, u, 0, 7, 3.2); }
                s.Sphere(tyre, bow - 2, half, 8, 5);
                s.Box(white, len * 0.36, len * 0.66, 7, beam - 7, 11, 21);
                s.Box(steel, len * 0.42, len * 0.62, 9, beam - 9, 21, 22);
                s.Box(white, len * 0.45, len * 0.60, 10, beam - 10, 22, 30);
                s.Box(lit, len * 0.60 - 0.4, len * 0.60 + 1.0, 11, beam - 11, 23.5, 28.5);
                s.Box(lit, len * 0.47, len * 0.58, beam - 10.4, beam - 9, 23.5, 28.5);
                s.Box(red, len * 0.43, len * 0.62, 9, beam - 9, 30, 32);
                s.Frustum(red, 'z', len * 0.27, half, 11, 20, 5.4, 4.6, 10);
                s.Frustum(tyre, 'z', len * 0.27, half, 31, 5, 4.8, 4.6, 10);
                s.Box(steel, len * 0.52 - 0.6, len * 0.52 + 0.6, half - 0.6, half + 0.6, 32, 42);
            }
            else
            {
                s.Box(white, len * 0.3, len * 0.62, 5, beam - 5, 11, 20);
                s.Box(lit, len * 0.62 - 0.4, len * 0.62 + 1.0, 6.4, beam - 6.4, 13.5, 18);
                s.Box(lit, len * 0.34, len * 0.56, beam - 5.4, beam - 4, 13.5, 18);
                s.Box(steel, len * 0.4, len * 0.4 + 1.2, half - 0.6, half + 0.6, 20, 30);
            }
            s.Sphere(RMat.Lamp(Pal.NeonYellow), len * (pilot ? 0.4 : 0.52), half, pilot ? 31 : 43, 1.8);
            return s.Render(true);
        }

        static Sprite MakeFloodMast()
        {
            RayScene s = new RayScene();
            RMat steel = RMat.Of(Ramp.Steel, 2), dark = RMat.Of(Ramp.Dark, 1), lamp = Pal.Night ? RMat.Lamp(Pal.LampLight) : RMat.Of(Ramp.White, 2);
            s.Shadow(7, 7, 10, 10);
            s.Box(RMat.Of(Ramp.Concrete, 2), 2, 13, 2, 13, 0, 6);
            s.Frustum(steel, 'z', 7.2, 7.2, 6, 148, 2.8, 1.8, 8);
            s.Box(dark, -3, 17, 5, 9, 152, 155);
            for (double u = -2; u < 16; u += 6) { s.Box(dark, u, u + 4.4, 8, 11, 154, 160); s.Box(lamp, u + 0.6, u + 3.8, 10.4, 11.8, 155, 159); }
            return s.Render(true);
        }
    }
}
