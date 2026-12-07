// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The map of transport: the central station, a stone hall under a ribbed glass vault with a great arched window in its gable, arcaded wings, a glass canopy on iron posts over the
    // doors and a clock tower that tells the real time; the taxis and the travellers (TransportShow). Everything is made up; no real station is copied.
    static partial class WorldArt
    {
        static void TransportItems(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            TransportSheet sheet = (TransportSheet)annexSheet;
            foreach (AnnexThing t in sheet.Things)
            {
                switch (t.Kind)
                {
                    case AnnexKind.Tree: case AnnexKind.Bench: case AnnexKind.Lamp: case AnnexKind.FlowerBed: case AnnexKind.Fountain: SquareThing(items, g, t, seconds, f); break;
                    default: if (!CoachItem(items, g, t, seconds, f)) TransportThing(items, g, t, seconds, f); break;
                }
            }
            for (int k = 0; k < TransportShow.RoadCars; k++) SiteCarItem(items, g, TransportShow.RoadCar(k, seconds), f);
            TransportLife(items, g, seconds, f);
            CoachLife(items, g, seconds, f);
            AnnexWalkersOf(items, g, seconds, sheet.Walkers);
        }

        static void TransportThing(List<Item> items, Iso g, AnnexThing t, double seconds, AnimFrame f)
        {
            AnnexThing thing = t;
            string night = Pal.Night ? "n" : "d";
            switch (t.Kind)
            {
                case AnnexKind.StationHouse:
                    items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("station" + night + Loc.Lang, delegate { return MakeStationHouse(thing); }), delegate(Px q)
                    {
                        if (Pal.Night) { Iso qg = new Iso(q, g.Ox, g.Oy); LampGlow(q.G, qg.X(thing.CentreI, thing.J1), qg.Y(thing.CentreI, thing.J1, 60), 120, 70); }
                    }));
                    break;
                case AnnexKind.StationTower:
                    items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("stationtower" + night, delegate { return MakeStationTower(thing); }), delegate(Px q)
                    {
                        Iso qg = new Iso(q, g.Ox, g.Oy);
                        TowerFace(qg, thing, true, f.Hour);
                        TowerFace(qg, thing, false, f.Hour);
                    }));
                    break;
                case AnnexKind.StationCanopy:
                    {
                        int x0 = g.X(t.I0, t.J1) - 4, y0 = g.Y(t.I0, t.J0, t.Height) - 4, x1 = g.X(t.I1, t.J0) + 4, y1 = g.Y(t.I1, t.J1, 26) + 4;
                        items.Add(Mk(ItemKind.Prop, new Box3(t.I0, t.I1, t.J0, t.J1, 29, t.Height), x0, y0, x1, y1, delegate(Px q)
                        {
                            Iso qg = new Iso(q, g.Ox, g.Oy);
                            Glaze(q.G, Pal.Night ? 0x405070 : 0xD8ECF8, 90, qg.Pt(thing.I0, thing.J0, 34), qg.Pt(thing.I1, thing.J0, 34), qg.Pt(thing.I1, thing.J1, 31), qg.Pt(thing.I0, thing.J1, 31));
                            int steel = Pal.C(Ramp.Steel, 1), edge = Pal.C(Ramp.Green, 1);
                            for (double i = thing.I0; i <= thing.I1 + 0.01; i += 1.5) qg.Line(qg.X(i, thing.J0), qg.Y(i, thing.J0, 34), qg.X(i, thing.J1), qg.Y(i, thing.J1, 31), steel, 1);
                            qg.Poly(edge, qg.Pt(thing.I0, thing.J1, 31), qg.Pt(thing.I1, thing.J1, 31), qg.Pt(thing.I1, thing.J1, 27), qg.Pt(thing.I0, thing.J1, 27));       // the valance
                            qg.Poly(Pal.C(Ramp.Green, 0), qg.Pt(thing.I1, thing.J0, 34), qg.Pt(thing.I1, thing.J1, 31), qg.Pt(thing.I1, thing.J1, 27), qg.Pt(thing.I1, thing.J0, 30));
                            for (double i = thing.I0 + 0.25; i < thing.I1 - 0.1; i += 0.5) qg.Top(i, thing.J1 - 0.02, 26, 0.2, 0.04, Pal.C(Ramp.Yellow, 2));
                            if (Pal.Night) for (double i = thing.I0 + 1.5; i < thing.I1; i += 3) LampGlow(q.G, qg.X(i, thing.J1 - 0.6), qg.Y(i, thing.J1 - 0.6, 20), 30, 60);
                        }));
                        break;
                    }
                case AnnexKind.CanopyPost:
                    items.Add(MovingItem(g, ItemKind.Prop, t.I0, t.I1, t.J0, t.J1, 0, 29, 8, delegate(Px q)
                    {
                        int x = g.X(thing.CentreI, thing.CentreJ), y = g.Y(thing.CentreI, thing.CentreJ, 0);
                        q.R(x - 2, y - 3, 5, 3, Pal.C(Ramp.Dark, 2));
                        q.R(x - 1, y - 29, 2, 26, Pal.C(Ramp.Green, 1)); q.R(x + 1, y - 29, 1, 26, Pal.C(Ramp.Green, 0));
                        q.R(x - 3, y - 29, 7, 2, Pal.C(Ramp.Green, 2));
                    }));
                    break;
                case AnnexKind.TaxiSign:
                    items.Add(MovingItem(g, ItemKind.Prop, t.I0, t.I1, t.J0, t.J1, 0, 36, 18, delegate(Px q)
                    {
                        int x = g.X(thing.CentreI, thing.CentreJ), y = g.Y(thing.CentreI, thing.CentreJ, 0);
                        q.R(x - 1, y - 26, 2, 26, Pal.C(Ramp.Steel, 1));
                        string word = Loc.T("TAXI");
                        int w = PixelFont.Width(word) + 6;
                        q.R(x - w / 2 - 1, y - 36, w + 2, 11, Pal.C(Ramp.Dark, 0));
                        q.R(x - w / 2, y - 35, w, 9, Pal.Night ? Pal.NeonYellow : Pal.C(Ramp.Yellow, 3));
                        PixelFont.Draw(q, word, x - w / 2 + 3, y - 33, 0x1B1B22);
                    }));
                    break;
            }
        }

        static void TransportLife(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            long first = TransportShow.FirstCab(seconds);
            for (long n = first; n <= first + 4; n++)
            {
                SiteCar c = TransportShow.Cab(n, seconds);
                if (c.Visible) SiteCarItem(items, g, c, f);
                double i, j;
                if (!TransportShow.Passenger(n, seconds, out i, out j)) continue;
                AnnexMover m = new AnnexMover();
                m.I = i; m.J = j; m.Moving = true; m.Walked = j * 1.0; m.Di = 0; m.Dj = 1;
                AnnexPerson(items, g, m, City.Hash((int)(n % 100000), 3, 9660), Casting.Anybody);
            }
            for (int k = 0; k < TransportShow.Goers; k++)
            {
                double i, j, di, dj, walked; int style;
                if (!TransportShow.Goer(k, seconds, out i, out j, out di, out dj, out walked, out style)) continue;
                AnnexMover m = new AnnexMover();
                m.I = i; m.J = j; m.Di = di; m.Dj = dj; m.Walked = walked; m.Moving = true;
                AnnexPerson(items, g, m, style, Casting.Anybody);
            }
        }

        // the face of the clock on the front (+j) or the side (+i) of the tower, with the hands at the real time
        static void TowerFace(Iso g, AnnexThing t, bool front, double hour)
        {
            const double z = 168, radius = 17;
            double mid = front ? (t.I0 + t.I1) / 2 : (t.J0 + t.J1) / 2;
            Func<double, double, Point> at = delegate(double s, double up) { return front ? g.Pt(mid + s / 24.0, t.J1 - 1.5 / 24, z + up) : g.Pt(t.I1 - 1.5 / 24, mid - s / 24.0, z + up); };
            Func<double, Point[]> disc = delegate(double r)
            {
                Point[] p = new Point[20];
                for (int k = 0; k < p.Length; k++) { double a = k * Math.PI * 2 / p.Length; p[k] = at(Math.Cos(a) * r, Math.Sin(a) * r); }
                return p;
            };
            g.Poly(Pal.C(Ramp.Dark, 1), disc(radius + 2));
            g.Poly(Pal.Night ? 0xF4E8B8 : Pal.C(Ramp.White, front ? 3 : 2), disc(radius));
            for (int k = 0; k < 12; k++)
            {
                double a = k * Math.PI / 6;
                Point o = at(Math.Sin(a) * (radius - 2), Math.Cos(a) * (radius - 2)), n = at(Math.Sin(a) * (radius - 5), Math.Cos(a) * (radius - 5));
                g.Line(o.X, o.Y, n.X, n.Y, 0x2A2A34, 1);
            }
            double h = (hour % 12) * Math.PI / 6, m = (hour * 60 % 60) * Math.PI / 30;
            Point c = at(0, 0), hp = at(Math.Sin(h) * 8, Math.Cos(h) * 8), mp = at(Math.Sin(m) * 13, Math.Cos(m) * 13);
            g.Line(c.X, c.Y, hp.X, hp.Y, 0x14141C, 2);
            g.Line(c.X, c.Y, mp.X, mp.Y, 0x14141C, 1);
        }

        // ---------- the station house ----------

        static Sprite MakeStationHouse(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24, face = d - 6;
            RayScene s = new RayScene();
            RMat stone = RMat.Of(Ramp.Cream, 2), stoneShade = RMat.Of(Ramp.Cream, 1), trim = RMat.Of(Ramp.Cream, 3), base_ = RMat.Of(Ramp.Stone, 1), dark = RMat.Of(Ramp.Dark, 1);
            RMat slate = RMat.Of(Ramp.Slate, 1), copper = RMat.Of(Ramp.Green, 1), rib = RMat.Of(Ramp.Green, 0), brick = RMat.Of(Ramp.Terra, 2);
            RMat lit = Pal.Night ? RMat.Lamp(Pal.WarmLight) : RMat.Glassy(0), litDim = Pal.Night ? RMat.Lamp(Pal.WarmLightDeep) : RMat.Glassy(1);
            double mid = w / 2, hallHalf = 120, wallTop = 92;
            s.Shadow(w / 2 + 10, d / 2 + 10, w / 2 + 8, d / 2 + 8);
            s.Box(base_, 0, w, 0, d - 2, 0, 4);

            // ----- the two wings: brick between stone piers, two rows of arched windows, a slate roof
            foreach (double[] wing in new[] { new[] { 4.0, mid - hallHalf }, new[] { mid + hallHalf, w - 4 } })
            {
                double a = wing[0], b = wing[1], wf = face - 14;
                s.Box(brick, a, b, 10, wf, 4, 70);
                s.Box(base_, a - 1, b + 1, 9, wf + 1.4, 4, 14);
                s.Box(trim, a - 2, b + 2, 8, wf + 2, 40, 44);
                s.Box(trim, a - 2, b + 2, 8, wf + 2, 68, 73);
                s.Box(slate, a + 4, b - 4, 16, wf - 6, 73, 82);
                s.Box(RMat.Of(Ramp.Slate, 2), a + 16, b - 16, 30, wf - 20, 82, 89);
                double span = (b - a) / 4;
                for (int k = 0; k < 4; k++)
                {
                    double c = a + span * (k + 0.5), half = Math.Min(15, span / 2 - 7);
                    Arched(s, trim, litDim, c, wf, half, 16, 28, false);
                    Arched(s, trim, lit, c, wf, half, 46, 54, false);
                    s.Box(trim, a + span * k - 2.5, a + span * k + 2.5, wf - 0.4, wf + 2.4, 4, 70);       // piers
                }
                s.Box(trim, b - 5, b, wf - 0.4, wf + 2.4, 4, 70);
                for (int k = 0; k < 2; k++) s.Box(brick, a + 24 + k * 56, a + 36 + k * 56, 30, 44, 82, 100);          // chimneys
            }
            // windows on the east end
            for (double v = 30; v < face - 60; v += 52)
            {
                s.Box(trim, w - 5.2, w - 3.0, v - 3, v + 23, 14, 60); s.Box(dark, w - 5.4, w - 2.4, v - 1, v + 21, 17, 57); s.Box(litDim, w - 4.6, w - 1.8, v + 1, v + 19, 19, 55);
            }

            // ----- the hall: stone walls and a ribbed vault of glass along its depth
            double h0 = mid - hallHalf, h1 = mid + hallHalf;
            s.Box(stone, h0, h1, 4, face, 4, wallTop);
            s.Box(base_, h0 - 1, h1 + 1, 3, face + 1.4, 4, 16);
            const int steps = 10;
            const double rise = 52;
            for (int k = 0; k < steps; k++)
            {
                double z0 = wallTop + rise * k / steps, z1 = wallTop + rise * (k + 1) / steps;
                double half = hallHalf * Math.Sqrt(Math.Max(0, 1 - Math.Pow((k + 0.35) / steps, 2)));
                s.Box(k % 2 == 0 ? copper : RMat.Glassy(1), mid - half, mid + half, 8, face - 8, z0, z1);
                for (double v = 30; v < face - 20; v += 44) s.Box(rib, mid - half - 1.2, mid + half + 1.2, v, v + 3, z0, z1 + 1);
                // the gable at the front, a stone arch round the great window
                s.Box(stone, mid - half - 3, mid + half + 3, face - 8, face, z0, z1);
                s.Box(trim, mid - half - 6, mid - half - 1, face - 9, face + 2, z0, z1 + 2);
                s.Box(trim, mid + half + 1, mid + half + 6, face - 9, face + 2, z0, z1 + 2);
            }
            s.Box(trim, mid - 26, mid + 26, face - 9, face + 2, wallTop + rise - 1, wallTop + rise + 5);
            s.Frustum(RMat.Of(Ramp.Yellow, 2), 'z', mid, face - 3, wallTop + rise + 5, 10, 3.4, 0.4, 8);

            // ----- the great window: a half circle of panes over the doors
            const double wz = 58, radius = 66;
            for (double z = wz; z < wz + radius; z += 6)
            {
                double half = Math.Sqrt(Math.Max(0, radius * radius - (z - wz) * (z - wz)));
                double outer = Math.Sqrt(Math.Max(0, (radius + 6) * (radius + 6) - (z - wz) * (z - wz)));
                s.Box(trim, mid - outer, mid + outer, face - 0.5, face + 1.6, z, z + 6);
                s.Box(lit, mid - half, mid + half, face + 0.6, face + 2.6, z, z + 6);
            }
            s.Box(trim, mid - 6, mid + 6, face - 0.5, face + 2.8, wz + radius, wz + radius + 6);
            s.Box(rib, mid - radius, mid + radius, face + 2.0, face + 3.4, wz - 2, wz + 1);
            for (double u = -44; u <= 44.1; u += 22) s.Box(rib, mid + u - 1, mid + u + 1, face + 2.0, face + 3.2, wz, wz + Math.Sqrt(radius * radius - u * u) - 1);
            for (double z = wz + 22; z < wz + 50; z += 22) { double half = Math.Sqrt(radius * radius - (z - wz) * (z - wz)); s.Box(rib, mid - half, mid + half, face + 2.0, face + 3.2, z, z + 2); }

            // ----- the pylons at the corners of the hall, with little domes
            foreach (double c in new[] { h0 + 10, h1 - 10 })
            {
                s.Box(stoneShade, c - 14, c + 14, face - 22, face + 5, 4, wallTop + 20);
                s.Box(trim, c - 16, c + 16, face - 24, face + 7, wallTop + 14, wallTop + 20);
                s.Box(trim, c - 16, c + 16, face - 24, face + 7, 54, 59);
                s.Box(dark, c - 5, c + 5, face + 4.4, face + 5.8, 64, wallTop + 6); s.Box(lit, c - 3, c + 3, face + 5.0, face + 6.4, 66, wallTop + 4);
                s.Sphere(copper, c, face - 8, wallTop + 20, 13);
                s.Frustum(RMat.Of(Ramp.Yellow, 2), 'z', c, face - 8, wallTop + 32, 10, 1.6, 0.2, 6);
            }

            // ----- the doors: three glass pairs between stone piers, a step, and the name over them
            for (int k = -1; k <= 1; k++)
            {
                double c = mid + k * 48;
                s.Box(trim, c - 20, c + 20, face - 0.5, face + 2.0, 4, 36);
                s.Box(dark, c - 16, c + 16, face - 0.4, face + 2.6, 4, 32);
                s.Box(lit, c - 14, c - 1, face + 1.4, face + 3.4, 6, 29); s.Box(lit, c + 1, c + 14, face + 1.4, face + 3.4, 6, 29);
            }
            foreach (double c in new[] { mid - 84, mid + 84 }) { s.Box(trim, c - 12, c + 12, face - 0.5, face + 2.0, 14, 36); s.Box(lit, c - 9, c + 9, face + 0.8, face + 2.8, 17, 33); }
            s.Box(RMat.Of(Ramp.Stone, 2), mid - 80, mid + 80, face, face + 6, 2, 4);
            string name = Loc.T("CENTRAL STATION");
            double board = PixelFont.Width(name) + 6;
            s.Box(RMat.Of(Ramp.Green, 0), mid - board, mid + board, face - 0.5, face + 4.0, 41, 53);

            Sprite sp = s.Render(true);
            FaceText(sp, name, mid - PixelFont.Width(name) + 1, face + 4.2, 51, 0xFFF0C0, 2, false);
            return sp;
        }

        // a window with a round head on a face that looks towards +v
        static void Arched(RayScene s, RMat trim, RMat glass, double c, double v, double half, double z0, double z1, bool tall)
        {
            s.Box(trim, c - half - 2, c + half + 2, v - 0.4, v + 1.2, z0 - 2, z0);
            s.Box(trim, c - half - 2, c + half + 2, v - 0.4, v + 1.0, z0, z1);
            s.Box(glass, c - half, c + half, v + 0.4, v + 1.8, z0, z1);
            for (int k = 0; k < 3; k++)
            {
                double inner = half * (k == 0 ? 0.93 : k == 1 ? 0.72 : 0.38);
                s.Box(trim, c - inner - 2, c + inner + 2, v - 0.4, v + 1.0, z1 + k * 3, z1 + k * 3 + 4.4);
                s.Box(glass, c - inner, c + inner, v + 0.4, v + 1.8, z1 + k * 3, z1 + k * 3 + 3);
            }
            s.Box(trim, c - 0.7, c + 0.7, v + 1.0, v + 2.4, z0, z1 + 9);
        }

        static Sprite MakeStationTower(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat stone = RMat.Of(Ramp.Cream, 2), trim = RMat.Of(Ramp.Cream, 3), brick = RMat.Of(Ramp.Terra, 2), base_ = RMat.Of(Ramp.Stone, 1), dark = RMat.Of(Ramp.Dark, 1);
            RMat copper = RMat.Of(Ramp.Green, 1), lit = Pal.Night ? RMat.Lamp(Pal.WarmLightDeep) : RMat.Glassy(0);
            s.Shadow(w / 2 + 6, d / 2 + 6, w / 2 + 4, d / 2 + 4);
            s.Box(base_, 0, w, 0, d, 0, 22);
            s.Box(brick, 4, w - 4, 4, d - 4, 22, 142);
            foreach (double u in new[] { 4.0, w - 10 }) { s.Box(stone, u, u + 6, d - 5, d - 2, 22, 142); s.Box(stone, w - 5, w - 2, u, u + 6, 22, 142); }
            foreach (double z in new[] { 22.0, 62.0, 102.0, 142.0 }) s.Box(trim, 1, w - 1, 1, d - 1, z, z + 4);
            foreach (double z in new[] { 34.0, 74.0, 112.0 })
            {
                s.Box(dark, w / 2 - 6, w / 2 + 6, d - 4.4, d - 2.8, z, z + 20); s.Box(lit, w / 2 - 4, w / 2 + 4, d - 3.4, d - 2.0, z + 2, z + 18);
                s.Box(dark, w - 4.4, w - 2.8, d / 2 - 6, d / 2 + 6, z, z + 20); s.Box(lit, w - 3.4, w - 2.0, d / 2 - 4, d / 2 + 4, z + 2, z + 18);
            }
            s.Box(stone, 2, w - 2, 2, d - 2, 146, 190);
            s.Box(trim, -2, w + 2, -2, d + 2, 190, 195);
            s.Frustum(copper, 'z', w / 2, d / 2, 195, 30, w * 0.56, 3, 4);
            s.Frustum(RMat.Of(Ramp.Yellow, 2), 'z', w / 2, d / 2, 224, 18, 2.2, 0.2, 6);
            s.Sphere(RMat.Of(Ramp.Yellow, 3), w / 2, d / 2, 230, 3.4);
            return s.Render(true);
        }
    }
}
