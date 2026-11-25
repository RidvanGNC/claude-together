// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;

namespace ClaudeTogether
{
    // Our corner of the street: the dumpster, the garbage truck, the cleaner with the bag.
    static partial class WorldArt
    {
        // ---------- the dumpster ----------

        static void AddDumpster(List<Item> items, Iso g, AnimFrame f)
        {
            TruckPose t = f.Truck != null && f.Truck.Active ? f.Truck : null;
            double di = t != null ? t.BinI : WorldScene.BinI, dj = t != null ? t.BinJ : WorldScene.BinJ;
            double tilt = t != null ? t.BinTilt : 0, zb = t != null ? t.BinZ : 0;
            double lid = Math.Max(f.BinLid, Math.Max(t != null ? t.Lid : 0, f.Trip != null && f.Trip.Shown ? f.Trip.Lid : 0));
            int bags = f.StreetBags;
            items.Add(MkAt(g, ItemKind.Dumpster, di, dj, delegate(Px p) { Dumpster(g, di, dj, zb, tilt, lid, bags, f); }));
            int bx = g.X(di, dj), by = g.Y(di, dj, zb);
            BinRect = ToPicture(bx - 20, by - 36, 40, 44);
            // the small bin beside it, and rubbish on the ground
            double ci = WorldScene.BinI - 0.75, cj = WorldScene.BinJ + 0.25;
            items.Add(MkAt(g, ItemKind.TrashCan, ci, cj, delegate(Px p) { TrashCan(g, ci, cj, bags); }));
            items.Add(MkAt(g, ItemKind.GroundDecal, WorldScene.BinI, WorldScene.BinJ, delegate(Px p) { Papers(g, WorldScene.BinI, WorldScene.BinJ, bags); }));
            if (f.Trip != null && f.Trip.Shown && f.Trip.Throwing)
            {
                TripPose tp = f.Trip;
                items.Add(MkAt(g, ItemKind.Floating, tp.BagI, tp.BagJ, delegate(Px p) { Bag(p, g.X(tp.BagI, tp.BagJ), g.Y(tp.BagI, tp.BagJ, tp.BagZ)); }));
            }
        }

        static void Bag(Px p, int x, int y)
        {
            p.E(x - 4, y - 4, 9, 9, C(Ramp.Dark, 1)); p.E(x - 3, y - 4, 7, 6, C(Ramp.Dark, 3)); p.R(x - 1, y - 6, 3, 2, C(Ramp.Dark, 1)); p.P(x - 2, y - 3, C(Ramp.Steel, 3));
        }

        static void Papers(Iso g, double ci, double cj, int bags)
        {
            double[][] at = { new[] { -0.4, 0.55 }, new[] { 0.55, 0.5 }, new[] { 0.1, -0.5 }, new[] { -0.6, 0.15 }, new[] { 0.9, 0.1 }, new[] { 0.0, 0.7 }, new[] { 0.7, -0.4 } };
            int n = Math.Min(at.Length, 3 + bags / 3);
            for (int k = 0; k < n; k++)
            {
                int x = g.X(ci + at[k][0], cj + at[k][1]), y = g.Y(ci + at[k][0], cj + at[k][1], 0);
                g.P.R(x - 2, y, 5, 1, C(Ramp.White, 3)); g.P.R(x - 1, y + 1, 5, 1, C(Ramp.White, 1)); g.P.P(x + 3, y, C(Ramp.White, 0));
            }
            g.P.R(g.X(ci + 1.2, cj + 0.4) - 1, g.Y(ci + 1.2, cj + 0.4, 0) - 2, 3, 3, C(Ramp.Glass, 3));
        }

        static void TrashCan(Iso g, double ci, double cj, int bags)
        {
            Px p = g.P;
            int x = g.X(ci, cj), y = g.Y(ci, cj, 0);
            Glow(p, x, y + 1, 8, 0x000000, 70);
            g.Box(ci - 0.12, cj - 0.12, 0, 0.24, 0.24, 12, Ramp.Steel);
            for (int k = 3; k < 12; k += 4) g.P.R(g.X(ci - 0.12, cj + 0.12) + 0, g.Y(ci - 0.12, cj + 0.12, k), 6, 1, C(Ramp.Steel, 0));
            g.Box(ci - 0.15, cj - 0.15, 12, 0.3, 0.3, 2, Ramp.Dark);
            if (bags > 5) { p.E(x - 4, y - 21, 8, 7, C(Ramp.Dark, 1)); p.P(x - 2, y - 20, C(Ramp.Steel, 3)); }
        }

        /// <summary>The dumpster: a green steel box with ribs, an orange and yellow striped lid hinged at the back, wheels; it can be tipped by the truck's arms.</summary>
        static void Dumpster(Iso g, double ci, double cj, double zBase, double tilt, double lid, int bags, AnimFrame f)
        {
            Px p = g.P;
            double dep = WorldScene.BinDep * Iso.HW, len = WorldScene.BinLen * Iso.HW, H = 15;
            int sx = g.X(ci, cj), sy = g.Y(ci, cj, 0);
            if (zBase < 3) Glow(p, sx, sy + 2, 21, 0x000000, 70);
            Iso.Turned t = new Iso.Turned();
            t.G = g; t.Ci = ci; t.Cj = cj; t.ZBase = zBase + 2; t.Tilt = tilt; t.Dep = dep; t.Len = len; t.Height = H;
            double hl = len / 2;
            // the box: the faces one can see from outside, and the inside of the open top
            t.Quad(new[] { new[] { 0.0, -hl, 0.0 }, new[] { 0.0, hl, 0.0 }, new[] { 0.0, hl, H }, new[] { 0.0, -hl, H } }, Ramp.Green, false, false);                  // front (towards the truck)
            t.Quad(new[] { new[] { dep, -hl, 0.0 }, new[] { dep, hl, 0.0 }, new[] { dep, hl, H }, new[] { dep, -hl, H } }, Ramp.Green, false, false);                  // back
            t.Quad(new[] { new[] { 0.0, hl, 0.0 }, new[] { dep, hl, 0.0 }, new[] { dep, hl, H }, new[] { 0.0, hl, H } }, Ramp.Green, false, false);                    // the side we see
            t.Quad(new[] { new[] { 0.0, -hl, 0.0 }, new[] { dep, -hl, 0.0 }, new[] { dep, -hl, H }, new[] { 0.0, -hl, H } }, Ramp.Green, false, false);
            t.Quad(new[] { new[] { 0.0, -hl, 0.0 }, new[] { dep, -hl, 0.0 }, new[] { dep, hl, 0.0 }, new[] { 0.0, hl, 0.0 } }, Ramp.Green, false, false);                 // the bottom
            t.Quad(new[] { new[] { 0.0, -hl, H }, new[] { dep, -hl, H }, new[] { dep, hl, H }, new[] { 0.0, hl, H } }, Ramp.Green, false, true);                         // the top: the inside
            // the ribs on the side and the label on the back, wheels
            foreach (double fr in new[] { 0.34, 0.68 })
                t.Quad(new[] { new[] { dep * fr, hl + 0.1, 1.0 }, new[] { dep * fr + 1, hl + 0.1, 1.0 }, new[] { dep * fr + 1, hl + 0.1, H - 1 }, new[] { dep * fr, hl + 0.1, H - 1 } }, Ramp.Green, false, true);
            t.Quad(new[] { new[] { 0.0, hl + 0.1, 0.0 }, new[] { dep, hl + 0.1, 0.0 }, new[] { dep, hl + 0.1, 2.0 }, new[] { 0.0, hl + 0.1, 2.0 } }, Ramp.Dark, false, false);
            t.Quad(new[] { new[] { dep + 0.1, -4.0, 6.0 }, new[] { dep + 0.1, 4.0, 6.0 }, new[] { dep + 0.1, 4.0, 11.0 }, new[] { dep + 0.1, -4.0, 11.0 } }, Ramp.White, false, false);
            if (tilt < 0.3)
            {
                Point w1 = t.At(dep - 2, hl, 1), w2 = t.At(2, hl, 1);
                p.E(w1.X - 2, w1.Y - 2, 5, 5, C(Ramp.Dark, 1)); p.E(w2.X - 2, w2.Y - 2, 5, 5, C(Ramp.Dark, 1));
            }
            // the bags inside, when one can see in
            double open = Math.Max(lid, bags >= 9 ? 0.45 : 0.0);
            if (open > 0.25 && bags > 0 && tilt < 1.0)
                for (int k = 0; k < Math.Min(bags, 8); k++)
                {
                    Point b = t.At(2 + (k % 2) * 6, -hl + 3 + (k / 2) * 4.5, H + 1);
                    Bag(p, b.X, b.Y);
                }
            // the lid: hinged at the back, striped, opens up towards the back
            double hu = dep + 0.8, hw = H + 2.5, lenLid = dep + 1.8, ang = -0.2 + open * 2.1;
            double fu = hu - lenLid * Math.Cos(ang), fw = hw + lenLid * Math.Sin(ang);
            int strips = 7;
            for (int k = 0; k < strips; k++)
            {
                double v0 = -hl - 0.8 + (len + 1.6) * k / strips, v1 = -hl - 0.8 + (len + 1.6) * (k + 1) / strips;
                t.Quad(new[] { new[] { hu, v0, hw }, new[] { hu, v1, hw }, new[] { fu, v1, fw }, new[] { fu, v0, fw } }, k % 2 == 0 ? Ramp.Orange : Ramp.Yellow, true, false);
            }
        }

        // ---------- the garbage truck ----------

        static void AddTruck(List<Item> items, Iso g, AnimFrame f)
        {
            TruckPose t = f.Truck;
            if (t == null || !t.Active) return;
            items.Add(MkBox(g, ItemKind.Truck, new Box3(t.X, t.X + WorldScene.TruckLength, WorldScene.LaneJ - 0.45, WorldScene.LaneJ + 0.45, 0, 34), delegate(Px p) { Truck(g, t, f); }));
            if (t.LoadersShown)
            {
                Loader(items, g, t.AI, t.AJ, t.AFace, t.AWalk, 1, f);
                Loader(items, g, t.BI, t.BJ, t.BFace, t.BWalk, 2, f);
            }
            if (t.Pouring)
                items.Add(MkAt(g, ItemKind.Floating, t.BinI, t.BinJ, delegate(Px p)
                {
                    double dep = WorldScene.BinDep * Iso.HW, len = WorldScene.BinLen * Iso.HW;
                    Iso.Turned tt = new Iso.Turned(); tt.G = g; tt.Ci = t.BinI; tt.Cj = t.BinJ; tt.ZBase = t.BinZ + 2; tt.Tilt = t.BinTilt; tt.Dep = dep; tt.Len = len; tt.Height = 15;
                    double[] mouth = tt.World(dep / 2, 0, 15);
                    double rearI = (t.X + WorldScene.TruckLength) * Iso.HW, lane = WorldScene.LaneJ * Iso.HW;
                    for (int k = 0; k < 5; k++)
                    {
                        double u = Math.Max(0.0, Math.Min(1.0, t.PourT * 1.5 - k * 0.14));
                        if (u <= 0 || u >= 1) continue;
                        double ip = mouth[0] + (rearI - 3 - mouth[0]) * u, jp = mouth[1] + (k - 2) * 2.0 * (1 - u) + (lane - mouth[1]) * u, z = mouth[2] + (36 - mouth[2]) * u * u + 8 * Math.Sin(Math.PI * u);
                        Point pt = g.Pt3(ip, jp, z);
                        Bag(p, pt.X, pt.Y);
                    }
                }));
        }

        static void Loader(List<Item> items, Iso g, double i, double j, Facing face, bool walk, int id, AnimFrame f)
        {
            items.Add(MkAt(g, ItemKind.Cleaner, i, j, delegate(Px p)
            {
                double di = face == Facing.Right ? 1 : (face == Facing.Left ? -1 : 0);
                Citizen(p, 7000 + id * 4133, 1, g.X(i, j), g.Y(i, j, 0), di, 0, f.Ms / 1000.0 * 1.4 + id, walk);
            }));
        }

        static void Truck(Iso g, TruckPose t, AnimFrame f)
        {
            Px p = g.P;
            VCar v = new VCar();
            v.G = g; v.Axis = 0; v.Dir = -1; v.L = WorldScene.TruckLength; v.W = WorldScene.TruckWidth;
            v.Ci = t.X + v.L / 2; v.Cj = WorldScene.LaneJ;
            double L = v.L, W = v.W;
            // the body is a sprite; what moves is drawn on top of it
            Sprite sp = GetSprite("truck", delegate { return MakeTruckBody(); }, true);
            p.G.DrawImageUnscaled(sp.Bmp, g.X(v.Ci, v.Cj) - sp.Ax, g.Y(v.Ci, v.Cj, 0) - sp.Ay);
            Point lp1 = v.S(0.0, W / 2 - 0.15 - 0.0, 21), lp2 = v.S(0.0, W / 2 + 0.15, 21);
            lp1 = v.S(0.0, 0.1 + 0.0, 21); lp2 = v.S(0.0, W - 0.1, 21);
            if (t.Brake) { p.RA(lp1.X - 4, lp1.Y - 4, 9, 10, 0xFF4030, 70); p.RA(lp2.X - 4, lp2.Y - 4, 9, 10, 0xFF4030, 70); p.R(lp1.X - 1, lp1.Y - 1, 3, 3, 0xFF4030); p.R(lp2.X - 1, lp2.Y - 1, 3, 3, 0xFF4030); }
            if (t.CabDoor > 0.4) v.Quad(C(Ramp.Dark, 2), new[] { new[] { 1.98, W, 12 }, new[] { 2.51, W, 12 }, new[] { 2.51, W, 29 }, new[] { 1.98, W, 29 } });
            Point mir = v.S(2.62, W + 0.02, 22); p.R(mir.X - 1, mir.Y - 3, 3, 6, C(Ramp.Dark, 2));
            bool beacon = t.Beacon && (f.Ms / 350) % 2 == 0;
            Point bc = v.S(2.2, W / 2, 33);
            p.R(bc.X - 3, bc.Y - 5, 7, 5, beacon ? 0xFFB020 : C(Ramp.Orange, 1));
            if (beacon) { Glow(p, bc.X, bc.Y - 3, 16, 0xFFB020, 110); Glow(p, bc.X, bc.Y - 3, 28, 0xFFB020, 40); }
            // the arms that hold the dumpster
            if (t.Arms > 0.02)
            {
                double dep = WorldScene.BinDep * Iso.HW, len = WorldScene.BinLen * Iso.HW;
                Iso.Turned tt = new Iso.Turned(); tt.G = g; tt.Ci = t.BinI; tt.Cj = t.BinJ; tt.ZBase = t.BinZ + 2; tt.Tilt = t.BinTilt; tt.Dep = dep; tt.Len = len; tt.Height = 15;
                foreach (double vv in new[] { -len / 2 + 2, len / 2 - 2 })
                {
                    Point a = v.S(0.06, W / 2 + vv / Iso.HW, 22), b = tt.At(0, vv, 15);
                    g.Line(a.X, a.Y, b.X, b.Y, C(Ramp.Yellow, 2), 2);
                    p.R(a.X - 2, a.Y - 2, 4, 4, C(Ramp.Steel, 2));
                }
            }
        }

        // ---------- the cleaner with the bag ----------

        static void AddCleaner(List<Item> items, Iso g, AnimFrame f)
        {
            TripPose t = f.Trip;
            if (t == null || !t.Shown) return;
            items.Add(MkAt(g, ItemKind.Cleaner, t.I, t.J, delegate(Px p)
            {
                int cx = g.X(t.I, t.J), cy = g.Y(t.I, t.J, 0);
                Citizen(p, 424242, 2, cx, cy, t.Face == Facing.Right ? 1 : -1, 0, f.Ms / 1000.0 * 1.4, t.Walking);
                if (t.HasBag) Bag(p, cx + (t.Face == Facing.Right ? 6 : -6), cy - 4);
            }));
        }
    }
}
