// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ClaudeTogether
{
    // The container yard of the port (PortYard): the great cranes between ship and quay, the automatic carriers, the yard cranes on tyres, the straddle carrier, the reach stacker and the
    // stacks. Containers are small pictures made once for each column; the cranes are cut into pieces, each with its own box, so that what is carried passes between them.
    static partial class WorldArt
    {
        static readonly Ramp[] boxRamps = { Ramp.Blue, Ramp.Red, Ramp.Green, Ramp.Orange, Ramp.Slate, Ramp.Terra, Ramp.Cream, Ramp.Sea };

        // ---------- containers ----------

        // a steel box with its ribs and the doors at its near end
        static void Container(Iso g, double i, double j, double z, double w, double d, int h, Ramp r)
        {
            g.Box(i, j, z, w, d, h, Pal.C(r, 2), Pal.C(r, 1), Pal.C(r, 3));
            int rib = Pal.C(r, 0);
            for (double b = 0.3; b < d - 0.15; b += 0.3) g.Line(g.X(i + w, j + b), g.Y(i + w, j + b, z + 2), g.X(i + w, j + b), g.Y(i + w, j + b, z + h - 2), rib, 1);
            g.Line(g.X(i + w / 2, j + d), g.Y(i + w / 2, j + d, z + 1), g.X(i + w / 2, j + d), g.Y(i + w / 2, j + d, z + h - 1), rib, 1);
            g.Line(g.X(i, j + d), g.Y(i, j + d, z), g.X(i + w, j + d), g.Y(i + w, j + d, z), rib, 1);
            g.Line(g.X(i + w, j + d), g.Y(i + w, j + d, z), g.X(i + w, j), g.Y(i + w, j, z), rib, 1);
        }

        // containers one on another; a code below 0 is a gap
        static Sprite ColumnSprite(int c0, int c1, int c2)
        {
            return AnnexSprite("boxes:" + c0 + "," + c1 + "," + c2 + (Pal.Night ? "n" : "d"), delegate
            {
                int[] codes = { c0, c1, c2 };
                const double w = PortYard.BoxWide, d = PortYard.BoxDeep;
                const int tier = PortYard.Tier;
                Sprite sp = new Sprite();
                sp.Bmp = new Bitmap((int)((w + d) * Iso.HW) + 4, (int)((w + d) * Iso.HH) + 3 * tier + 6, PixelFormat.Format32bppPArgb);
                sp.Ax = (int)(d * Iso.HW) + 2; sp.Ay = 3 * tier + 3;
                using (Graphics gr = Graphics.FromImage(sp.Bmp))
                using (Px p = new Px(gr))
                {
                    Iso g = new Iso(p, sp.Ax, sp.Ay);
                    for (int k = 0; k < 3; k++)
                        if (codes[k] >= 0) Container(g, 0, 0, k * tier, w, d, tier - 1, boxRamps[codes[k]]);
                }
                sp.Step = cacheStep;
                return sp;
            });
        }

        // a column with its middle at i, its far end at j and its foot at z
        static void StampColumn(Px q, Iso g, Sprite s, double i, double j, double z) { Stamp(q, s, g.X(i - PortYard.BoxWide / 2, j), g.Y(i - PortYard.BoxWide / 2, j, z)); }

        static Item ColumnItem(Iso g, Sprite s, double i, double j, double z0, double z1)
        {
            double a = i - PortYard.BoxWide / 2, b = i + PortYard.BoxWide / 2;
            return MovingItem(g, ItemKind.Prop, a, b, j, j + PortYard.BoxDeep, z0, z1, 6, delegate(Px q) { StampColumn(q, new Iso(q, g.Ox, g.Oy), s, i, j, z0); });
        }

        // ---------- what hangs from a crane ----------

        // the container if it holds one, the spreader on top of it and the ropes up to the trolley at `top`
        static void DrawHoist(Px q, Iso g, Hoist h, double cj, double top)
        {
            double j = cj - PortYard.BoxDeep / 2, i0 = h.I - PortYard.BoxWide / 2;
            if (h.Loaded) StampColumn(q, g, ColumnSprite(h.Colour, -1, -1), h.I, j, h.Z);
            double z = h.Z + PortYard.Tier - 1;
            foreach (double v in new[] { j + 0.4, j + PortYard.BoxDeep - 0.4 })
                g.Line(g.X(h.I, v), g.Y(h.I, v, z + 3), g.X(h.I, v), g.Y(h.I, v, top), Pal.C(Ramp.Dark, 1), 1);
            g.Box(i0, j + 0.05, z, PortYard.BoxWide, PortYard.BoxDeep - 0.1, 3, Ramp.Yellow);
        }

        static Item HoistItem(Iso g, Hoist h, double cj, double top)
        {
            double j = cj - PortYard.BoxDeep / 2, z0 = h.Loaded ? h.Z : h.Z + PortYard.Tier - 1;
            Box3 box = new Box3(h.I - PortYard.BoxWide / 2, h.I + PortYard.BoxWide / 2, j, j + PortYard.BoxDeep, z0, h.Z + PortYard.Tier + 3);
            return Mk(ItemKind.Prop, box, g.X(h.I, j + PortYard.BoxDeep) - 24, g.Y(h.I, j, top) - 4, g.X(h.I, j) + 24, g.Y(h.I, j + PortYard.BoxDeep, h.Z) + 20,
                delegate(Px q) { DrawHoist(q, new Iso(q, g.Ox, g.Oy), h, cj, top); });
        }

        // ---------- the great cranes ----------

        const double HoistOnShip = 56.08;                   // a load whose middle is west of this is drawn with the ship

        // a sprite whose origin is the point (i, j) on the ground, standing in the box given
        static Item Piece(Iso g, Sprite s, double i, double j, double i0, double i1, double j0, double j1, double z0, double z1)
        {
            int x = g.X(i, j), y = g.Y(i, j, 0);
            return Mk(ItemKind.Prop, new Box3(i0, i1, j0, j1, z0, z1), x - s.Ax, y - s.Ay, x - s.Ax + s.Bmp.Width, y - s.Ay + s.Bmp.Height, delegate(Px q) { Stamp(q, s, x, y); });
        }

        static void GreatCrane(List<Item> items, Iso g, int k, double seconds)
        {
            string night = Pal.Night ? "n" : "d";
            double cj = PortYard.LaneJ(k), water = PortYard.WaterRailI, land = PortYard.LandRailI;
            Sprite leg = AnnexSprite("stsleg" + night, delegate { return MakeStsLeg(); });
            Sprite beam = AnnexSprite("stsbeam" + night, delegate { return MakeStsBeam(); });
            Sprite tie = AnnexSprite("ststie" + night, delegate { return MakeStsTie(); });
            foreach (double i in new[] { water, land })
            {
                foreach (double j in new[] { cj - 2.3, cj + 2.3 }) items.Add(Piece(g, leg, i, j, i - 0.13, i + 0.13, j - 0.14, j + 0.14, 0, 126));
                items.Add(Piece(g, beam, i, cj - 2.3, i - 0.13, i + 0.13, cj - 2.44, cj + 2.44, 126, 136));
            }
            foreach (double j in new[] { cj - 2.3, cj + 2.3 }) items.Add(Piece(g, tie, water, j, water + 0.14, land - 0.14, j - 0.1, j + 0.1, 62, 126));

            double down = PortYard.BoomDown(seconds);
            int step = (int)Math.Round(down * 8);
            Sprite top = AnnexSprite("ststop" + step + night, delegate { return MakeStsTop(step); });
            Hoist h = PortYard.Crane(k, seconds);
            double origin = cj - 2.3;
            int x = g.X(water, origin), y = g.Y(water, origin, 0);
            Box3 box = new Box3(49.4, land + 1.6, cj - 2.44, cj + 2.44, PortYard.BoomZ - 1, 200);
            items.Add(Mk(ItemKind.Prop, box, x - top.Ax - 4, y - top.Ay - 4, x - top.Ax + top.Bmp.Width + 4, y - top.Ay + top.Bmp.Height + 4, delegate(Px q)
            {
                Iso qg = new Iso(q, g.Ox, g.Oy);
                Stamp(q, top, x, y);
                // the stays from the apex to the boom and to its back end
                double angle = (8 - step) / 8.0 * 76 * Math.PI / 180, along = 150;
                double bi = water - (4 + along * Math.Cos(angle)) / 24, bz = 142 + along * Math.Sin(angle);
                foreach (double v in new[] { origin + 31 / 24.0, origin + 79 / 24.0 })
                {
                    Point apex = qg.Pt(water + 1.0, v, 195);
                    Point a = qg.Pt(bi, v, bz), b = qg.Pt(water + 152 / 24.0, v, 147);
                    qg.Line(apex.X, apex.Y, a.X, a.Y, Pal.C(Ramp.Steel, 1), 1);
                    qg.Line(apex.X, apex.Y, b.X, b.Y, Pal.C(Ramp.Steel, 1), 1);
                }
                // the trolley under the boom and the driver's cab that rides with it
                qg.Box(h.I - 0.42, cj - 1.2, PortYard.BoomZ - 6, 0.84, 2.4, 6, Ramp.Dark);
                qg.Box(h.I + 0.1, cj + 1.35, PortYard.BoomZ - 14, 0.5, 0.6, 10, Ramp.White);
                qg.Box(h.I + 0.1, cj + 1.95, PortYard.BoomZ - 12, 0.5, 0.04, 6, Ramp.Glass);
                if (Pal.Night)
                {
                    LampGlow(q.G, qg.X(h.I, cj), qg.Y(h.I, cj, PortYard.BoomZ - 8), 26, 120);
                    LampGlow(q.G, qg.X(water + 1.0, cj), qg.Y(water + 1.0, cj, 200), 10, 150);
                    if (down > 0.9) Glaze(q.G, 0xFFF0C0, 14, qg.Pt(h.I - 0.2, cj, PortYard.BoomZ - 8), qg.Pt(h.I + 0.2, cj, PortYard.BoomZ - 8), qg.Pt(h.I + 2.2, cj + 1, 0), qg.Pt(h.I - 2.2, cj - 1, 0));
                }
            }));
            if (h.I >= HoistOnShip) items.Add(HoistItem(g, h, cj, PortYard.BoomZ - 4));
        }

        static Sprite MakeStsLeg()
        {
            RayScene s = new RayScene();
            RMat red = RMat.Of(Ramp.Red, 2), dark = RMat.Of(Ramp.Dark, 1), wheel = RMat.Of(Ramp.Dark, 0), yellow = RMat.Of(Ramp.Yellow, 2);
            s.Shadow(0, 0, 6, 10);
            foreach (double v in new[] { -5.0, 5.0 }) s.Frustum(wheel, 'u', v, 3.4, -3, 6, 3.4, 3.4, 8);
            s.Box(dark, -3, 3, -8, 8, 5, 9);
            s.Box(yellow, -3.4, 3.4, -3.4, 3.4, 9, 16);
            s.Box(red, -3, 3, -3, 3, 16, 126);
            return s.Render(true);
        }

        // across the two legs of one rail
        static Sprite MakeStsBeam()
        {
            RayScene s = new RayScene();
            RMat red = RMat.Of(Ramp.Red, 2), dark = RMat.Of(Ramp.Red, 1);
            s.Box(red, -3, 3, -3, 4.6 * 24 + 3, 126, 136);
            s.Box(dark, -3.4, 3.4, -3, 4.6 * 24 + 3, 129, 131);
            return s.Render(true);
        }

        // from the water legs to the land legs, with its brace
        static Sprite MakeStsTie()
        {
            RayScene s = new RayScene();
            RMat red = RMat.Of(Ramp.Red, 2), shade = RMat.Of(Ramp.Red, 1);
            double u1 = (PortYard.LandRailI - PortYard.WaterRailI) * 24 - 3;
            s.Box(red, 3, u1, -2, 2, 62, 70);
            s.Hull(shade, 3, -1.4, 70, 3, 1.4, 70, 3, -1.4, 76, 3, 1.4, 76, u1, -1.4, 120, u1, 1.4, 120, u1, -1.4, 126, u1, 1.4, 126);
            return s.Render(true);
        }

        // the boom (raised by 76 degrees at step 0, over the ship at step 8), the apex and the machine house
        static Sprite MakeStsTop(int step)
        {
            RayScene s = new RayScene();
            RMat red = RMat.Of(Ramp.Red, 2), shade = RMat.Of(Ramp.Red, 1), white = RMat.Of(Ramp.White, 3), grey = RMat.Of(Ramp.Steel, 1), lamp = Pal.Night ? RMat.Lamp(Pal.WarmLight) : RMat.Glassy(0);
            double angle = (8 - step) / 8.0 * 76 * Math.PI / 180, cos = Math.Cos(angle), sin = Math.Sin(angle), reach = 188;
            foreach (double v in new[] { 28.0, 76.0 })
            {
                s.Box(red, -4, 154, v, v + 6, 138, 146);
                // the part that lifts, turning about its end at the water legs
                double[] flat = new double[8 * 3];
                int n = 0;
                foreach (double along in new[] { 0.0, reach })
                    foreach (double across in new[] { -4.0, 4.0 })
                        foreach (double side in new[] { v, v + 6 })
                        {
                            flat[n++] = -4 - along * cos + across * sin;
                            flat[n++] = side;
                            flat[n++] = 142 + along * sin + across * cos;
                        }
                s.Hull(red, flat);
                // the legs of the apex
                s.Hull(shade, -2, v + 1, 146, 4, v + 1, 146, -2, v + 5, 146, 4, v + 5, 146, 21, v + 1, 196, 27, v + 1, 196, 21, v + 5, 196, 27, v + 5, 196);
                s.Hull(shade, 88, v + 1, 146, 94, v + 1, 146, 88, v + 5, 146, 94, v + 5, 146, 21, v + 1, 192, 27, v + 1, 192, 21, v + 5, 192, 27, v + 5, 192);
            }
            s.Box(red, 21, 27, 28, 82, 192, 197);
            s.Box(red, 148, 154, 28, 82, 140, 146);
            s.Sphere(RMat.Lamp(Pal.NeonRed), 24, 55, 201, 2.8);
            s.Box(white, 92, 146, 20, 90, 146, 164);
            s.Box(grey, 90, 148, 18, 92, 164, 167);
            for (double u = 98; u < 138; u += 12) s.Box(lamp, u, u + 7, 90, 91.4, 152, 159);
            for (double v = 30; v < 80; v += 14) s.Box(lamp, 146, 147.4, v, v + 7, 152, 159);
            return s.Render(true);
        }

        // ---------- carriers and yard cranes ----------

        static void CarrierItem(List<Item> items, Iso g, int k, double seconds)
        {
            Carrier c = PortYard.Shuttle(k, seconds);
            double j = PortYard.LaneJ(k) - PortYard.BoxDeep / 2;
            Sprite s = AnnexSprite("agv" + (Pal.Night ? "n" : "d"), delegate { return MakeAgv(); });
            Sprite load = c.Loaded ? ColumnSprite(c.Colour, -1, -1) : null;
            int x = g.X(c.I - 0.45, j - 0.06), y = g.Y(c.I - 0.45, j - 0.06, 0);
            Box3 box = new Box3(c.I - 0.45, c.I + 0.45, j - 0.06, j + PortYard.BoxDeep + 0.06, 0, c.Loaded ? PortYard.Deck + PortYard.Tier - 1 : PortYard.Deck);
            items.Add(Mk(ItemKind.Car, box, x - s.Ax, y - s.Ay - 30, x - s.Ax + s.Bmp.Width, y - s.Ay + s.Bmp.Height, delegate(Px q)
            {
                Stamp(q, s, x, y);
                if (load != null) StampColumn(q, new Iso(q, g.Ox, g.Oy), load, c.I, j, PortYard.Deck);
            }));
        }

        static Sprite MakeAgv()
        {
            RayScene s = new RayScene();
            double w = 0.9 * 24, d = (PortYard.BoxDeep + 0.12) * 24;
            RMat body = RMat.Of(Ramp.Glass, 2), dark = RMat.Of(Ramp.Dark, 1), wheel = RMat.Of(Ramp.Dark, 0), deck = RMat.Of(Ramp.Steel, 1), lamp = RMat.Lamp(Pal.NeonYellow);
            s.Shadow(w / 2, d / 2, w / 2 + 3, d / 2 + 2);
            foreach (double v in new[] { 8.0, 22.0, d - 22, d - 8 }) { s.Sphere(wheel, w - 1, v, 3.4, 3.6); s.Sphere(wheel, 1, v, 3.4, 3.6); }
            s.Box(body, 0, w, 0, d, 4, 8);
            s.Box(deck, 1.5, w - 1.5, 1.5, d - 1.5, 8, 10);
            s.Box(dark, -0.6, w + 0.6, -0.6, 2, 3, 7);
            s.Box(dark, -0.6, w + 0.6, d - 2, d + 0.6, 3, 7);
            s.Box(lamp, w - 5, w - 2, d + 0.4, d + 1.4, 5, 7);
            s.Box(lamp, 2, 5, d + 0.4, d + 1.4, 5, 7);
            return s.Render(true);
        }

        static void YardCrane(List<Item> items, Iso g, int k, double seconds)
        {
            string night = Pal.Night ? "n" : "d";
            double cj = PortYard.LaneJ(k), west = PortYard.YardWestI, east = PortYard.YardEastI;
            Sprite leg = AnnexSprite("rtgleg" + night, delegate { return MakeRtgLeg(); });
            Sprite girder = AnnexSprite("rtggirder" + night, delegate { return MakeRtgGirder(); });
            foreach (double j in new[] { cj - 2.3, cj + 2.3 })
            {
                foreach (double i in new[] { west, east }) items.Add(Piece(g, leg, i, j, i - 0.13, i + 0.13, j - 0.14, j + 0.14, 0, 90));
                items.Add(Piece(g, girder, west, j, west - 0.13, east + 0.13, j - 0.14, j + 0.14, 90, 98));
            }
            // the stack under it, a column for each row
            double far = cj - PortYard.BoxDeep / 2;
            for (int row = 0; row < PortYard.Rows; row++)
            {
                int height = PortYard.YardHeight(seconds, k, row);
                if (height <= 0) continue;
                Sprite column = ColumnSprite(PortYard.YardColour(seconds, k, row, 0), height > 1 ? PortYard.YardColour(seconds, k, row, 1) : -1, height > 2 ? PortYard.YardColour(seconds, k, row, 2) : -1);
                items.Add(ColumnItem(g, column, PortYard.YardRowI(row), far, 0, height * PortYard.Tier - 1));
            }
            Hoist h = PortYard.YardCrane(k, seconds);
            items.Add(HoistItem(g, h, cj, 98));
            items.Add(MovingItem(g, ItemKind.Prop, h.I - 0.4, h.I + 0.4, cj - 2.15, cj + 2.15, 99, 112, 8, delegate(Px q)
            {
                Iso qg = new Iso(q, g.Ox, g.Oy);
                qg.Box(h.I - 0.4, cj - 2.3, 98, 0.8, 4.6, 5, Ramp.Dark);
                qg.Box(h.I - 0.35, cj - 0.6, 103, 0.7, 1.2, 9, Ramp.White);
                qg.Box(h.I - 0.3, cj + 0.6, 104, 0.6, 0.04, 6, Ramp.Glass);
                if (Pal.Night) { LampGlow(q.G, qg.X(h.I, cj), qg.Y(h.I, cj, 96), 20, 110); LampGlow(q.G, qg.X(h.I, cj), qg.Y(h.I, cj, 0), 44, 60); }
            }));
        }

        static Sprite MakeRtgLeg()
        {
            RayScene s = new RayScene();
            RMat yellow = RMat.Of(Ramp.Yellow, 2), dark = RMat.Of(Ramp.Dark, 1), wheel = RMat.Of(Ramp.Dark, 0), hub = RMat.Of(Ramp.Steel, 2);
            s.Shadow(0, 0, 6, 9);
            s.Frustum(wheel, 'u', 0, 6.4, -3.6, 7.2, 6.2, 6.2, 10);
            s.Frustum(hub, 'u', 0, 6.4, 3.6, 0.8, 2.4, 2.4, 8);
            s.Box(dark, -3.4, 3.4, -4, 4, 12, 17);
            s.Box(yellow, -2.8, 2.8, -2.8, 2.8, 17, 90);
            return s.Render(true);
        }

        static Sprite MakeRtgGirder()
        {
            RayScene s = new RayScene();
            RMat yellow = RMat.Of(Ramp.Yellow, 2), dark = RMat.Of(Ramp.Dark, 1);
            double u1 = (PortYard.YardEastI - PortYard.YardWestI) * 24 + 3;
            s.Box(yellow, -3, u1, -3, 3, 90, 98);
            for (double u = 8; u < u1 - 10; u += 22) s.Box(dark, u, u + 9, 2.6, 3.4, 92, 96);
            return s.Render(true);
        }

        // ---------- the straddle carrier ----------

        static void StraddleItems(List<Item> items, Iso g, double seconds)
        {
            string night = Pal.Night ? "n" : "d";
            Lifter m = PortYard.Straddle(seconds);
            double i = PortYard.StraddleI, jc = m.At, far = jc - PortYard.BoxDeep / 2;
            Sprite side = AnnexSprite("straddleside" + night, delegate { return MakeStraddleSide(); });
            foreach (double u in new[] { i - 0.65, i + 0.65 }) items.Add(Piece(g, side, u, jc, u - 0.12, u + 0.12, jc - 2.2, jc + 2.2, 0, 52));
            Sprite top = AnnexSprite("straddletop" + night, delegate { return MakeStraddleTop(); });
            items.Add(Piece(g, top, i, jc, i - 0.8, i + 0.8, jc - 2.2, jc + 2.2, 52, 70));
            Hoist h = new Hoist();
            h.I = i; h.Z = m.Z; h.Loaded = m.Loaded; h.Colour = m.Colour;
            items.Add(HoistItem(g, h, jc, 50));
            for (int spot = 0; spot < PortYard.StraddleSpot.Length; spot++)
            {
                int colour = PortYard.StraddleGround(seconds, spot);
                if (colour >= 0) items.Add(ColumnItem(g, ColumnSprite(colour, -1, -1), i, PortYard.StraddleSpot[spot] - PortYard.BoxDeep / 2, 0, PortYard.Tier - 1));
            }
        }

        static Sprite MakeStraddleSide()
        {
            RayScene s = new RayScene();
            RMat body = RMat.Of(Ramp.Orange, 2), dark = RMat.Of(Ramp.Dark, 1), wheel = RMat.Of(Ramp.Dark, 0), hub = RMat.Of(Ramp.Steel, 2);
            s.Shadow(0, 0, 5, 54);
            foreach (double v in new[] { -44.0, -22.0, 22.0, 44.0 }) { s.Frustum(wheel, 'u', v, 5.4, -3, 6, 5.4, 5.4, 10); s.Frustum(hub, 'u', v, 5.4, 3, 0.8, 2, 2, 8); }
            s.Box(dark, -2.6, 2.6, -52, 52, 8, 13);
            foreach (double v in new[] { -48.0, 42.0 }) s.Box(body, -2.4, 2.4, v, v + 6, 13, 46);
            s.Box(body, -2.4, 2.4, -50, 50, 46, 52);
            return s.Render(true);
        }

        static Sprite MakeStraddleTop()
        {
            RayScene s = new RayScene();
            RMat body = RMat.Of(Ramp.Orange, 2), white = RMat.Of(Ramp.White, 3), dark = RMat.Of(Ramp.Dark, 1), glass = Pal.Night ? RMat.Lamp(Pal.WarmLight) : RMat.Glassy(0);
            foreach (double v in new[] { -50.0, -3.0, 44.0 }) s.Box(body, -18, 18, v, v + 6, 52, 56);
            s.Box(dark, -12, 12, -44, -24, 56, 62);
            s.Box(white, 2, 18, 36, 52, 56, 68);
            s.Box(glass, 4, 16, 52, 53.2, 59, 65);
            s.Box(glass, 18, 19.2, 39, 50, 59, 65);
            s.Sphere(RMat.Lamp(Pal.NeonYellow), 10, 42, 71, 2);
            return s.Render(true);
        }

        // ---------- the reach stacker ----------

        static void StackerItems(List<Item> items, Iso g, double seconds)
        {
            string night = Pal.Night ? "n" : "d";
            Lifter m = PortYard.Stacker(seconds);
            double x = m.At, jc = PortYard.StackerJ, far = jc - PortYard.BoxDeep / 2;
            Sprite body = AnnexSprite("reachstacker" + night, delegate { return MakeReachStacker(); });
            items.Add(Piece(g, body, x - 1.0, jc - 0.75, x - 1.0, x + 1.4, jc - 0.75, jc + 0.75, 0, 40));
            double ci = x - PortYard.StackerReach;
            Hoist h = new Hoist();
            h.I = ci; h.Z = m.Z; h.Loaded = m.Loaded; h.Colour = m.Colour;
            items.Add(HoistItem(g, h, jc, h.Z + PortYard.Tier + 2));
            double tip = m.Z + PortYard.Tier + 6;
            items.Add(MovingItem(g, ItemKind.Prop, ci - 0.1, x + 1.1, jc - 0.1, jc + 0.1, 62, 72, 60, delegate(Px q)
            {
                Iso qg = new Iso(q, g.Ox, g.Oy);
                Point foot = qg.Pt(x + 1.0, jc, 34), head = qg.Pt(ci, jc, tip), mid = qg.Pt(x - 0.2, jc, 34 + (tip - 34) * 0.55);
                qg.Line(foot.X, foot.Y, mid.X, mid.Y, Pal.C(Ramp.Dark, 1), 7);
                qg.Line(foot.X, foot.Y, mid.X, mid.Y, Pal.C(Ramp.Red, 2), 5);
                qg.Line(mid.X, mid.Y, head.X, head.Y, Pal.C(Ramp.Steel, 1), 4);
                // the piece that holds the spreader
                qg.Line(head.X, head.Y, head.X, qg.Y(ci, jc, tip - 5), Pal.C(Ramp.Dark, 1), 3);
                Point ram = qg.Pt(x - 0.4, jc, 22);
                qg.Line(ram.X, ram.Y, mid.X, mid.Y, Pal.C(Ramp.Steel, 3), 2);
            }));
            // the stack it works at, and the place before it
            int under = City.Hash(71, 5, 613) % PortYard.Colours;
            bool onStack = PortYard.StackerOnStack(seconds);
            items.Add(ColumnItem(g, ColumnSprite(under, onStack ? PortYard.StackerColour : -1, -1), PortYard.StackerAtStack - PortYard.StackerReach, far, 0, onStack ? 2 * PortYard.Tier - 1 : PortYard.Tier - 1));
            if (PortYard.StackerOnGround(seconds)) items.Add(ColumnItem(g, ColumnSprite(PortYard.StackerColour, -1, -1), PortYard.StackerAtGround - PortYard.StackerReach, far, 0, PortYard.Tier - 1));
        }

        // heading towards -i: forks and boom at the low end, the counterweight at the high end
        static Sprite MakeReachStacker()
        {
            RayScene s = new RayScene();
            RMat body = RMat.Of(Ramp.Red, 2), dark = RMat.Of(Ramp.Dark, 1), wheel = RMat.Of(Ramp.Dark, 0), hub = RMat.Of(Ramp.Steel, 2), glass = Pal.Night ? RMat.Lamp(Pal.WarmLight) : RMat.Glassy(0), white = RMat.Of(Ramp.White, 3);
            double len = 2.4 * 24, wide = 1.5 * 24;
            s.Shadow(len / 2, wide / 2, len / 2 + 3, wide / 2 + 3);
            foreach (double v in new[] { 1.0, wide - 8 }) { s.Frustum(wheel, 'v', 9, 7, v, 7, 7, 7, 10); s.Frustum(wheel, 'v', len - 11, 6, v, 7, 6, 6, 10); }
            s.Frustum(hub, 'v', 9, 7, wide - 1, 0.8, 2.6, 2.6, 8);
            s.Frustum(hub, 'v', len - 11, 6, wide - 1, 0.8, 2.2, 2.2, 8);
            s.Box(body, 2, len - 2, 7, wide - 7, 8, 18);
            s.Box(body, 0, 18, 2, wide - 2, 14, 18);
            s.Box(dark, len - 16, len, 3, wide - 3, 12, 30);
            s.Box(white, 22, 36, wide - 16, wide - 3, 18, 36);
            s.Box(glass, 24, 34, wide - 3.4, wide - 2, 24, 33);
            s.Box(glass, 21, 22.4, wide - 14, wide - 5, 24, 33);
            s.Box(body, len - 18, len - 8, wide / 2 - 4, wide / 2 + 4, 30, 36);
            s.Sphere(RMat.Lamp(Pal.NeonYellow), 29, wide - 9, 39, 2);
            return s.Render(true);
        }

        // ---------- the waiting stacks ----------

        static Sprite MakeStack(int seed, double wide)
        {
            int rows = (int)Math.Round(wide / 0.8);
            const double d = PortYard.BoxDeep;
            const int tier = PortYard.Tier;
            Sprite sp = new Sprite();
            sp.Bmp = new Bitmap((int)((wide + d) * Iso.HW) + 4, (int)((wide + d) * Iso.HH) + 3 * tier + 6, PixelFormat.Format32bppPArgb);
            sp.Ax = (int)(d * Iso.HW) + 2; sp.Ay = 3 * tier + 3;
            using (Graphics gr = Graphics.FromImage(sp.Bmp))
            using (Px p = new Px(gr))
            {
                Iso g = new Iso(p, sp.Ax, sp.Ay);
                for (int row = 0; row < rows; row++)
                    for (int k = 0; k < PortYard.StackHeight(seed, row); k++)
                        Container(g, row * 0.8 + 0.04, 0.02, k * tier, PortYard.BoxWide, d, tier - 1, boxRamps[PortYard.StackColour(seed, row, k)]);
            }
            sp.Step = cacheStep;
            return sp;
        }

        static void YardItems(List<Item> items, Iso g, double seconds)
        {
            for (int k = 0; k < PortYard.Lanes; k++)
            {
                GreatCrane(items, g, k, seconds);
                CarrierItem(items, g, k, seconds);
                YardCrane(items, g, k, seconds);
            }
            StraddleItems(items, g, seconds);
            StackerItems(items, g, seconds);
        }
    }
}
