// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The map of the church and the cemetery: a stone church with a bell tower (the bell swings when it rings), coloured geometric glass that glows at night, gravestones of
    // different shapes (shapes only, no names), cypresses, a fountain, a railed wall with a gate, a maintenance building, a car park, a funeral now and then, and the people.
    // Everything here is calm: the people show no feelings in bubbles.
    static partial class WorldArt
    {
        static readonly Ramp[] ChurchPanes = { Ramp.Blue, Ramp.Red, Ramp.Yellow, Ramp.Green, Ramp.Orange, Ramp.Sea };

        static void ChurchItems(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            ChurchSheet sheet = (ChurchSheet)annexSheet;
            string night = Pal.Night ? "n" : "d";
            foreach (AnnexThing t in sheet.Things)
            {
                AnnexThing thing = t;
                switch (t.Kind)
                {
                    case AnnexKind.SiteWall: SiteWallItems(items, g, t); break;
                    case AnnexKind.Church:
                        items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("church" + night, delegate { return MakeChurchBody(thing); }), null));
                        break;
                    case AnnexKind.BellTower:
                        items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("bell" + night, delegate { return MakeBellTower(thing); }), delegate(Px q) { BellLive(q, g, thing, seconds); }));
                        break;
                    case AnnexKind.CemeteryGate:
                        items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite("cgate" + night, delegate { return MakeCemeteryGate(thing); }), null));
                        break;
                    case AnnexKind.Maintenance:
                        items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("shed" + night, delegate { return MakeMaintenance(thing); }), null));
                        break;
                    case AnnexKind.Grave:
                        {
                            int look = City.Hash((int)(t.I0 * 10), (int)(t.J0 * 10), 311) % 6;
                            items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite("grave" + t.Seed + "_" + look, delegate { return MakeGrave(thing.Seed, look); }), null));
                            break;
                        }
                    case AnnexKind.Tree: case AnnexKind.Bench: case AnnexKind.Lamp: case AnnexKind.FlowerBed: case AnnexKind.Fountain: SquareThing(items, g, t, seconds, f); break;
                }
            }
            for (int k = 0; k < ChurchShow.RoadCars; k++) SiteCarItem(items, g, ChurchShow.RoadCar(k, seconds), f);
            for (int k = 0; k < 2; k++) { SiteCar c = ChurchShow.FuneralCar(k, seconds); if (c.Visible) SiteCarItem(items, g, c, f); }
            for (int k = 0; k < ChurchShow.Parked.Length; k++) ParkedCarItem(items, g, ChurchShow.Parked[k], k, f);
            for (int k = 0; k < ChurchShow.Mourners; k++)
            {
                Mourner m = ChurchShow.Mourn(k, seconds);
                if (m.Visible) AnnexPerson(items, g, m.At, m.Style, m.Kind);
            }
            AnnexWalkersOf(items, g, seconds, sheet.Walkers);
        }

        static void ParkedCarItem(List<Item> items, Iso g, double[] at, int k, AnimFrame f)
        {
            CityCar c = new CityCar();
            c.I = at[0]; c.J = at[1]; c.Axis = 1; c.Dir = k % 2 == 0 ? 1 : -1; c.Kind = new[] { 0, 1, 8, 9, 7, 0 }[k % 6]; c.Style = k * 7 + 3; c.Len = AssetLights.CarLen[c.Kind] / Iso.HW;
            items.Add(MkBox(g, ItemKind.Car, CarBox(c), delegate(Px q) { Vehicle(new Iso(q, g.Ox, g.Oy), c, f.Ms, true); }));
        }

        // ---------- the church ----------

        // a tall pointed window with coloured panes on the wall at u = pos (faces +i, runs along v) or v = pos (faces +j, runs along u)
        static void Lancet(RayScene s, bool onU, double pos, double a0, double a1, double z0, double z1, int variant)
        {
            Action<RMat, double, double, double, double, double, double> box = delegate(RMat m, double d0, double d1, double b0, double b1, double c0, double c1)
            {
                if (onU) s.Box(m, pos + d0, pos + d1, b0, b1, c0, c1); else s.Box(m, b0, b1, pos + d0, pos + d1, c0, c1);
            };
            RMat stone = RMat.Of(Ramp.Stone, 2), dark = RMat.Of(Ramp.Stone, -1);
            double mid = (a0 + a1) / 2, spring = Math.Max(z0 + 6, z1 - (a1 - a0) * 0.55);
            box(stone, -1.5, 0.9, a0 - 2, a1 + 2, z0 - 2, spring);
            box(stone, 0.2, 1.4, a0 - 2.4, a1 + 2.4, z0 - 3.4, z0 - 2);
            int cols = 3;
            double cw = (a1 - a0) / cols;
            for (int c = 0; c < cols; c++)
            {
                Ramp pane = ChurchPanes[City.Hash(variant, c, 77) % ChurchPanes.Length];
                RMat glass = Pal.Night ? RMat.Lamp(Pal.C(pane, 3)) : RMat.Of(pane, 1);
                box(glass, 0.2, 1.3, a0 + c * cw + 0.8, a0 + (c + 1) * cw - 0.8, z0, spring);
            }
            // the pointed head: the stone, and the coloured glass in it
            double[] h = new double[18];
            if (onU) { double[] p = { pos - 1.5, a0 - 2, spring, pos - 1.5, a1 + 2, spring, pos - 1.5, mid, z1 + 4, pos + 0.9, a0 - 2, spring, pos + 0.9, a1 + 2, spring, pos + 0.9, mid, z1 + 4 }; h = p; }
            else { double[] p = { a0 - 2, pos - 1.5, spring, a1 + 2, pos - 1.5, spring, mid, pos - 1.5, z1 + 4, a0 - 2, pos + 0.9, spring, a1 + 2, pos + 0.9, spring, mid, pos + 0.9, z1 + 4 }; h = p; }
            s.Hull(stone, h);
            Ramp top = ChurchPanes[City.Hash(variant, 9, 78) % ChurchPanes.Length];
            RMat tg = Pal.Night ? RMat.Lamp(Pal.C(top, 3)) : RMat.Of(top, 2);
            double[] g2;
            if (onU) { double[] p = { pos + 0.9, a0 + 0.6, spring, pos + 0.9, a1 - 0.6, spring, pos + 0.9, mid, z1 + 1.5, pos + 1.3, a0 + 0.6, spring, pos + 1.3, a1 - 0.6, spring, pos + 1.3, mid, z1 + 1.5 }; g2 = p; }
            else { double[] p = { a0 + 0.6, pos + 0.9, spring, a1 - 0.6, pos + 0.9, spring, mid, pos + 0.9, z1 + 1.5, a0 + 0.6, pos + 1.3, spring, a1 - 0.6, pos + 1.3, spring, mid, pos + 1.3, z1 + 1.5 }; g2 = p; }
            s.Hull(tg, g2);
            box(dark, 1.2, 1.5, mid - 0.4, mid + 0.4, z0, spring);                              // the bar between the panes
        }

        static void Rose(RayScene s, double u, double v, double z, double r)
        {
            RMat stone = RMat.Of(Ramp.Stone, 2);
            s.Frustum(stone, 'v', u, z, v - 1.5, 3.0, r + 3, r + 3, 18);
            for (int k = 0; k < 8; k++)
            {
                double a0 = k * Math.PI / 4, a1 = (k + 1) * Math.PI / 4;
                Ramp pane = ChurchPanes[(k * 5 + 1) % ChurchPanes.Length];
                RMat glass = Pal.Night ? RMat.Lamp(Pal.C(pane, 3)) : RMat.Of(pane, 1 + k % 2);
                double ax = Math.Cos(a0 + 0.04) * r, az = Math.Sin(a0 + 0.04) * r, bx = Math.Cos(a1 - 0.04) * r, bz = Math.Sin(a1 - 0.04) * r;
                s.Hull(glass, u, v + 0.6, z, u + ax, v + 0.6, z + az, u + bx, v + 0.6, z + bz, u, v + 1.6, z, u + ax, v + 1.6, z + az, u + bx, v + 1.6, z + bz);
            }
            s.Frustum(stone, 'v', u, z, v + 1.2, 1.2, r * 0.18, r * 0.18, 10);
            for (int k = 0; k < 8; k++) { double a = k * Math.PI / 4; s.Frustum(stone, 'v', u + Math.Cos(a) * r * 0.85, z + Math.Sin(a) * r * 0.85, v + 1.2, 0.9, 1.2, 1.2, 6); }
        }

        static Sprite MakeChurchBody(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.Stone, 1), trim = RMat.Of(Ramp.Stone, 2), plinth = RMat.Of(Ramp.Concrete, -1), slate = RMat.Of(Ramp.Slate, -1), dark = RMat.Of(Ramp.Dark, 1);
            double aisle = 72, aisleTop = 44, naveTop = 84, ridge = 64;
            s.Shadow(w / 2 + 10, d / 2 + 10, w / 2 + 8, d / 2 + 8);
            s.Box(plinth, 0, w, 0, d, 0, 4);
            s.Box(wall, 4, aisle, 4, d - 4, 4, aisleTop);                                        // the two aisles
            s.Box(wall, w - aisle, w - 4, 4, d - 4, 4, aisleTop);
            s.Box(wall, aisle, w - aisle, 4, d - 4, 4, naveTop);                                  // the nave
            s.Box(trim, 3, w - 3, 3, d - 3, 3.5, 6);                                              // a footing of lighter stone
            // the lean-to roofs of the aisles, rising to the foot of the high windows
            double rt = 64;
            s.Hull(slate, -6, -3, aisleTop - 2, aisle + 2, -3, rt, -6, d + 3, aisleTop - 2, aisle + 2, d + 3, rt, -6, -3, aisleTop + 1, aisle + 2, -3, rt + 3, -6, d + 3, aisleTop + 1, aisle + 2, d + 3, rt + 3);
            s.Hull(slate, w - aisle - 2, -3, rt, w + 6, -3, aisleTop - 2, w - aisle - 2, d + 3, rt, w + 6, d + 3, aisleTop - 2, w - aisle - 2, -3, rt + 3, w + 6, -3, aisleTop + 1, w - aisle - 2, d + 3, rt + 3, w + 6, d + 3, aisleTop + 1);
            // the high roof of the nave and its gable at the front
            double gz = naveTop;
            s.Hull(slate, aisle - 8, -3, gz, w - aisle + 8, -3, gz, aisle - 8, d - 6, gz, w - aisle + 8, d - 6, gz, w / 2, -3, gz + ridge, w / 2, d - 6, gz + ridge);
            s.Hull(wall, aisle, d - 6, gz, w - aisle, d - 6, gz, aisle, d - 2, gz, w - aisle, d - 2, gz, w / 2, d - 6, gz + ridge - 3, w / 2, d - 2, gz + ridge - 3);
            s.Box(trim, w / 2 - 1, w / 2 + 1, -3, d - 1, gz + ridge, gz + ridge + 2);               // the ridge
            Rose(s, w / 2, d - 2, gz + 22, 17);                                                      // the round window in the gable
            // windows: the tall ones of the aisles on the east wall, the small ones above them, the pair and the rose at the front
            for (int k = 0; k < 6; k++)
            {
                double v = 36 + k * 62;
                if (v + 14 > d - 10) break;
                Lancet(s, true, w - 4, v - 9, v + 9, 12, 38, k);
                s.Box(trim, w - 4, w + 4, v + 21, v + 29, 4, aisleTop + 3);                           // the buttress between two windows
                Lancet(s, true, w - aisle, v - 8, v + 8, 66, 80, k + 10);                             // the high window over it
            }
            Lancet(s, false, d - 4, w - aisle + 8, w - 8, 12, 36, 21);                                 // the right aisle's end
            Lancet(s, false, d - 4, aisle + 14, aisle + 40, 20, 62, 22);
            Lancet(s, false, d - 4, w - aisle - 40, w - aisle - 14, 20, 62, 23);
            // a small door at the end of the right aisle
            s.Box(RMat.Of(Ramp.Wood, -1), w - 40, w - 22, d - 3.2, d - 2.2, 4, 30);
            s.Box(trim, w - 43, w - 19, d - 4, d - 1.2, 30, 33);
            // the cross on the front gable: two plain bars
            RMat gold = RMat.Of(Ramp.Yellow, 1);
            s.Box(gold, w / 2 - 1.2, w / 2 + 1.2, d - 6, d - 4, gz + ridge - 2, gz + ridge + 26); s.Box(gold, w / 2 - 7, w / 2 + 7, d - 6, d - 4, gz + ridge + 14, gz + ridge + 17);
            // the east end behind: a small chapel
            return s.Render(true);
        }

        static Sprite MakeBellTower(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.Stone, 1), trim = RMat.Of(Ramp.Stone, 2), plinth = RMat.Of(Ramp.Concrete, -1), slate = RMat.Of(Ramp.Slate, -1), dark = RMat.Of(Ramp.Dark, 1), wood = RMat.Of(Ramp.Wood, -1);
            s.Shadow(w / 2 + 8, d / 2 + 8, w / 2 + 6, d / 2 + 6);
            s.Box(plinth, 0, w, 0, d, 0, 6);
            s.Box(wall, 4, w - 4, 4, d - 4, 6, 126);
            foreach (double z in new[] { 48.0, 92.0 }) s.Box(trim, 2.5, w - 2.5, 2.5, d - 2.5, z, z + 3);                 // belts of stone
            foreach (double a in new[] { 0.0, w - 9 }) foreach (double b in new[] { 0.0, d - 9 }) s.Box(trim, a, a + 9, b, b + 9, 0, 70);   // the corner buttresses
            // the way in: a pointed door in the front, with its stone surround and steps
            double dm = w / 2;
            s.Box(trim, dm - 17, dm + 17, d - 5.5, d - 1.5, 4, 40);
            s.Hull(trim, dm - 17, d - 5.5, 40, dm + 17, d - 5.5, 40, dm, d - 5.5, 56, dm - 17, d - 1.5, 40, dm + 17, d - 1.5, 40, dm, d - 1.5, 56);
            s.Box(RMat.Of(Ramp.Wood, 0), dm - 12, dm + 12, d - 2, d - 1.0, 5, 38);
            s.Hull(RMat.Of(Ramp.Wood, 0), dm - 12, d - 2, 38, dm + 12, d - 2, 38, dm, d - 2, 50, dm - 12, d - 1.0, 38, dm + 12, d - 1.0, 38, dm, d - 1.0, 50);
            s.Box(dark, dm - 0.5, dm + 0.5, d - 1.1, d - 0.4, 5, 46);
            s.Box(RMat.Lamp(Pal.WarmLightDeep), dm - 22, dm - 19, d - 1.4, d - 0.4, 24, 34); s.Box(RMat.Lamp(Pal.WarmLightDeep), dm + 19, dm + 22, d - 1.4, d - 0.4, 24, 34);
            s.Box(plinth, dm - 24, dm + 24, d - 1, d + 11, 0, 3); s.Box(plinth, dm - 20, dm + 20, d + 11, d + 20, 0, 1.5);
            // slit windows in the wall above the door and on the east wall
            Lancet(s, false, d - 4, dm - 7, dm + 7, 66, 92, 31);
            Lancet(s, true, w - 4, d * 0.5 - 7, d * 0.5 + 7, 60, 90, 32);
            // the belfry: two pointed openings on each face one sees, dark inside (the bell is drawn in them)
            s.Box(wall, 6, w - 6, 6, d - 6, 126, 160);
            s.Box(trim, 3.5, w - 3.5, 3.5, d - 3.5, 123, 127);
            foreach (double c in new[] { w * 0.27, w * 0.73 })
            {
                s.Box(dark, c - 11, c + 11, d - 6.6, d - 5.6, 130, 150);
                s.Hull(dark, c - 11, d - 6.6, 150, c + 11, d - 6.6, 150, c, d - 6.6, 160, c - 11, d - 5.6, 150, c + 11, d - 5.6, 150, c, d - 5.6, 160);
                s.Box(trim, c - 14, c - 11, d - 7, d - 5, 126, 152); s.Box(trim, c + 11, c + 14, d - 7, d - 5, 126, 152);
                s.Box(dark, w - 6.6, w - 5.6, c - 11, c + 11, 130, 150);
                s.Hull(dark, w - 6.6, c - 11, 150, w - 6.6, c + 11, 150, w - 6.6, c, 160, w - 5.6, c - 11, 150, w - 5.6, c + 11, 150, w - 5.6, c, 160);
                s.Box(trim, w - 7, w - 5, c - 14, c - 11, 126, 152); s.Box(trim, w - 7, w - 5, c + 11, c + 14, 126, 152);
            }
            s.Box(trim, 3, w - 3, 3, d - 3, 160, 166);                                                // the parapet
            foreach (double a in new[] { 6.0, w - 12 }) foreach (double b in new[] { 6.0, d - 12 }) s.Hull(trim, a, b, 166, a + 6, b, 166, a, b + 6, 166, a + 6, b + 6, 166, a + 3, b + 3, 190);   // four pinnacles
            // the spire
            s.Hull(slate, 14, 14, 166, w - 14, 14, 166, 14, d - 14, 166, w - 14, d - 14, 166, w / 2, d / 2, 232);
            RMat gold = RMat.Of(Ramp.Yellow, 1);
            s.Box(gold, w / 2 - 1.1, w / 2 + 1.1, d / 2 - 1.1, d / 2 + 1.1, 230, 252); s.Box(gold, w / 2 - 6, w / 2 + 6, d / 2 - 1.1, d / 2 + 1.1, 242, 245);
            return s.Render(true);
        }

        /// <summary>The bell in each opening of the belfry, swinging while it rings.</summary>
        static void BellLive(Px q, Iso g, AnnexThing t, double seconds)
        {
            double a = ChurchShow.BellAngle(seconds);
            double w = t.I1 - t.I0, d = t.J1 - t.J0;
            int body = C(Ramp.Yellow, 2), rim = C(Ramp.Yellow, 3), shade = C(Ramp.Yellow, 0);
            for (int face = 0; face < 2; face++)
                foreach (double c in new[] { 0.27, 0.73 })
                {
                    double ci = face == 0 ? t.I0 + w * c : t.I1 - 0.25, cj = face == 0 ? t.J1 - 0.25 : t.J0 + d * c;
                    double di = face == 0 ? 1 : 0, dj = face == 0 ? 0 : 1;
                    double swing = Math.Sin(a) * 0.42;
                    Func<double, double, Point> at = delegate(double along, double z) { return g.Pt(ci + di * along, cj + dj * along, z); };
                    q.G.FillPolygon(new SolidBrush(Color.FromArgb(shade)), new[] { at(-0.08, 150), at(0.08, 150), at(swing + 0.34, 132), at(swing - 0.34, 132) });
                    q.G.FillPolygon(new SolidBrush(Color.FromArgb(body)), new[] { at(-0.07, 150), at(0.05, 150), at(swing + 0.26, 132), at(swing - 0.30, 132) });
                    Point l = at(swing - 0.34, 132), r = at(swing + 0.34, 132);
                    q.G.DrawLine(new Pen(Color.FromArgb(rim)), l.X, l.Y, r.X, r.Y);
                    Point cl = at(swing * 1.4, 129); q.R(cl.X - 1, cl.Y - 1, 2, 2, C(Ramp.Dark, 2));
                }
        }

        // ---------- the gate, the maintenance building, the stones ----------

        static Sprite MakeCemeteryGate(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat stone = RMat.Of(Ramp.Stone, 1), cap = RMat.Of(Ramp.Stone, 3), iron = RMat.Of(Ramp.Dark, 1);
            foreach (double a in new[] { 0.0, w - 11 })
            {
                s.Box(stone, a, a + 11, 3, d - 3, 0, 46); s.Box(cap, a - 1, a + 12, 2, d - 2, 46, 50);
                s.Hull(cap, a + 1, 4, 50, a + 10, 4, 50, a + 1, d - 4, 50, a + 10, d - 4, 50, a + 5.5, d / 2, 58);
            }
            // the two leaves stand open, swung inwards: rails and bars
            foreach (double a in new[] { 11.5, w - 12.5 })
            {
                s.Box(iron, a, a + 1.2, -26, 3, 6, 8); s.Box(iron, a, a + 1.2, -26, 3, 38, 40);
                for (double v = -25; v < 3; v += 4.5) s.Box(iron, a, a + 1.2, v, v + 1.0, 6, 40);
            }
            // the arch over the way: a ring of iron
            for (int k = 0; k <= 12; k++)
            {
                double an = Math.PI * k / 12, u = w / 2 + Math.Cos(an) * (w / 2 - 12), z = 48 + Math.Sin(an) * 17;
                s.Box(iron, u - 1.2, u + 1.2, d / 2 - 1, d / 2 + 1, z - 1.2, z + 1.2);
            }
            s.Box(iron, w / 2 - 1.5, w / 2 + 1.5, d / 2 - 1, d / 2 + 1, 62, 70);
            s.Frustum(iron, 'v', w / 2, 72, d / 2 - 0.6, 1.2, 3, 3, 10);
            return s.Render(true);
        }

        static Sprite MakeMaintenance(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.Brick, 0), trim = RMat.Of(Ramp.Stone, 2), roof = RMat.Of(Ramp.Slate, -1), steel = RMat.Of(Ramp.Steel, 1), dark = RMat.Of(Ramp.Dark, 1);
            s.Shadow(w / 2 + 6, d / 2 + 6, w / 2 + 5, d / 2 + 5);
            s.Box(RMat.Of(Ramp.Concrete, 0), 0, w, 0, d, 0, 3);
            s.Box(wall, 2, w - 2, 2, d - 2, 3, 36);
            for (double z = 8; z < 34; z += 6) s.Box(RMat.Of(Ramp.Brick, -1), 1.6, w - 1.6, 1.6, d - 1.6, z, z + 0.7);
            s.Hull(roof, -6, -6, 36, w + 6, -6, 36, -6, d + 6, 36, w + 6, d + 6, 36, -6, d / 2, 54, w + 6, d / 2, 54);
            // the roller door and a door with a window on the front, a window on the east wall
            s.Box(steel, 30, 86, d - 2, d - 1.0, 3, 29);
            for (double z = 6; z < 29; z += 4) s.Box(RMat.Of(Ramp.Steel, -1), 30, 86, d - 1.1, d - 0.5, z, z + 0.7);
            s.Box(trim, 26, 90, d - 2.4, d - 1.0, 29, 32);
            s.Box(RMat.Of(Ramp.Wood, 0), 108, 124, d - 2, d - 1.0, 3, 28);
            s.Box(RMat.Glassy(0), 134, 156, d - 2, d - 1.0, 12, 26); s.Box(trim, 132, 158, d - 2.2, d - 0.8, 26, 28);
            s.Box(RMat.Glassy(0), w - 2, w - 1.0, 30, 54, 12, 26); s.Box(trim, w - 2.2, w - 0.8, 28, 56, 26, 28);
            s.Box(RMat.Of(Ramp.Wood, 0), w - 2, w - 1.0, 74, 90, 3, 28);
            s.Box(steel, 134, 138, -2, 6, 36, 62);                                               // a chimney pipe for the stove
            // tools by the door: a wheelbarrow, a spade, a stack of pots
            s.Box(RMat.Of(Ramp.Green, 0), 98, 120, d + 3, d + 15, 6, 11); s.Frustum(dark, 'u', d + 9, 3.5, 94, 3, 3.5, 3.5, 8);
            s.Box(RMat.Of(Ramp.Wood, 1), 92, 94, d + 8, d + 10, 6, 14); s.Box(RMat.Of(Ramp.Wood, 0), 128, 129.5, d + 2.5, d + 4, 3, 30); s.Box(steel, 126.5, 131, d + 2.4, d + 4.1, 3, 9);
            for (int k = 0; k < 3; k++) s.Frustum(RMat.Of(Ramp.Terra, 0), 'z', 150 + k * 7, d + 6, 3, 8, 3, 3.6, 8);
            return s.Render(true);
        }

        static Sprite MakeGrave(int kind, int look)
        {
            RayScene s = new RayScene();
            Ramp[] stones = { Ramp.Stone, Ramp.Concrete, Ramp.Slate, Ramp.White, Ramp.Stone, Ramp.Sand };
            RMat st = RMat.Of(stones[look % stones.Length], 1), st2 = RMat.Of(stones[look % stones.Length], 2);
            RMat grass = RMat.Of(Ramp.Leaf, -1), earth = RMat.Of(Ramp.Terra, -1);
            double w = 21.6, d = 43.2;
            if (kind != GraveKind.Fresh && kind != GraveKind.Ledger)
                s.Hull(grass, 1, 7, 0, w - 1, 7, 0, 1, d - 2, 0, w - 1, d - 2, 0, 3.5, 9, 3.2, w - 3.5, 9, 3.2, 3.5, d - 5, 3.2, w - 3.5, d - 5, 3.2);
            switch (kind)
            {
                case GraveKind.Rounded:
                    s.Box(st, 4, w - 4, 2, 6, 0, 10); s.Frustum(st, 'v', w / 2, 10, 2, 4, (w - 8) / 2, (w - 8) / 2, 14);
                    break;
                case GraveKind.Slab:
                    s.Box(st, 5, w - 5, 2, 6, 0, 14);
                    s.Box(st2, 4, w - 4, 1, 7, 0, 2);
                    break;
                case GraveKind.Obelisk:
                    s.Box(st2, 3, w - 3, 1, 8, 0, 4); s.Box(st, 5, w - 5, 2, 7, 4, 8);
                    s.Hull(st, 6.5, 2.8, 8, w - 6.5, 2.8, 8, 6.5, 6.2, 8, w - 6.5, 6.2, 8, w / 2, 4.5, 34);
                    break;
                case GraveKind.Ledger:
                    s.Box(st2, 2, w - 2, 5, d - 3, 0, 3.4); s.Box(st, 4, w - 4, 6.5, d - 5, 3.4, 4.6);
                    s.Box(st, 5, w - 5, 2, 5, 0, 7);
                    break;
                case GraveKind.Cross:
                    s.Box(st2, 4, w - 4, 1, 7, 0, 3); s.Box(st, w / 2 - 1.8, w / 2 + 1.8, 2.5, 5.5, 3, 24); s.Box(st, w / 2 - 6.5, w / 2 + 6.5, 2.5, 5.5, 15, 18.5);
                    break;
                case GraveKind.Double:
                    s.Box(st, 2.5, 9.5, 2, 5.5, 0, 14); s.Box(st, w - 9.5, w - 2.5, 2, 5.5, 0, 11);
                    s.Box(st2, 2, w - 2, 1, 6.5, 0, 2);
                    break;
                case GraveKind.Fresh:
                    s.Hull(earth, 1, 5, 0, w - 1, 5, 0, 1, d - 2, 0, w - 1, d - 2, 0, 3, 8, 6, w - 3, 8, 6, 3, d - 6, 5, w - 3, d - 6, 5);
                    s.Box(RMat.Of(Ramp.Wood, 0), w / 2 - 1.5, w / 2 + 1.5, 4, 5.4, 0, 9);                  // a plain wooden marker, nothing on it
                    for (int k = 0; k < 9; k++)
                    {
                        Ramp[] flowers = { Ramp.White, Ramp.Red, Ramp.Yellow, Ramp.Blue, Ramp.Orange };
                        s.Sphere(RMat.Of(flowers[(k * 3 + look) % flowers.Length], 1), 5 + (k % 3) * 5.5, 12 + (k / 3) * 7, 6.5, 2.0);
                    }
                    break;
                default:                                                                                  // Kerb: a stone frame round the plot with gravel and a pot
                    s.Box(st, 2, w - 2, 6, 8, 0, 4); s.Box(st, 2, w - 2, d - 4, d - 2, 0, 4); s.Box(st, 2, 4, 6, d - 2, 0, 4); s.Box(st, w - 4, w - 2, 6, d - 2, 0, 4);
                    s.Box(RMat.Of(Ramp.Sand, 0), 4, w - 4, 8, d - 4, 0, 2.2);
                    s.Box(st, 5, w - 5, 2, 5, 0, 8);
                    s.Frustum(RMat.Of(Ramp.Terra, 0), 'z', w / 2, 14, 2.2, 4, 2.4, 3.2, 8); s.Sphere(RMat.Of(look % 2 == 0 ? Ramp.Red : Ramp.Yellow, 1), w / 2, 14, 8, 3.0);
                    break;
            }
            if ((look == 1 || look == 4) && kind != GraveKind.Fresh && kind != GraveKind.Kerb)           // some have flowers laid on them
                for (int k = 0; k < 4; k++) s.Sphere(RMat.Of(new[] { Ramp.White, Ramp.Red, Ramp.Yellow, Ramp.Blue }[k % 4], 1), 8 + k * 2.2, 11 + (k % 2) * 3, 4.2, 1.6);
            return s.Render(true);
        }
    }
}
