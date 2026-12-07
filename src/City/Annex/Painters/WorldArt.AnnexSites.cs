// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The map of the gated sites: walls with piers, guard houses with a barrier that rises for a car, villas drawn from their plan, garages whose doors roll up,
    // pools whose water moves, loungers with sunbathers, tennis courts with a net and a ball, playgrounds, the cars of the roads and of the gates, and the people.
    static partial class WorldArt
    {
        static readonly Ramp[] SiteWalls = { Ramp.Cream, Ramp.Brick, Ramp.White };
        static readonly Ramp[] SitePiers = { Ramp.Stone, Ramp.Concrete, Ramp.Slate };

        static void SitesItems(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            SitesSheet sheet = (SitesSheet)annexSheet;
            string night = Pal.Night ? "n" : "d";
            foreach (AnnexThing t in sheet.Things)
            {
                AnnexThing thing = t;
                switch (t.Kind)
                {
                    case AnnexKind.SiteWall: SiteWallItems(items, g, t); break;
                    case AnnexKind.Gatehouse:
                        items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("gh" + t.Seed + night, delegate { return MakeGatehouse(thing); }), null));
                        break;
                    case AnnexKind.Barrier: items.Add(BarrierItem(g, t, seconds)); break;
                    case AnnexKind.Villa:
                        items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("villa" + t.Seed + night, delegate { return MakeVilla(thing); }), null));
                        break;
                    case AnnexKind.Apartment:
                        items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("apt" + t.Seed + night, delegate { return MakeApartment(thing); }), null));
                        break;
                    case AnnexKind.Garage: GarageItem(items, g, t, sheet, seconds); break;
                    case AnnexKind.PoolHouse:
                        items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("poolhouse" + night, delegate { return MakePoolHouse(thing); }), null));
                        break;
                    case AnnexKind.Umbrella:
                        Centred(items, g, ItemKind.Prop, t, AnnexSprite("umb" + (t.Seed % 3), delegate { return MakeUmbrella(thing.Seed); }));
                        break;
                    case AnnexKind.Court: CourtItems(items, g, t, sheet, seconds); break;
                    case AnnexKind.Playground: PlaygroundItems(items, g, t); break;
                    case AnnexKind.Tree: case AnnexKind.Bench: case AnnexKind.Lamp: case AnnexKind.FlowerBed: SquareThing(items, g, t, seconds, f); break;
                }
            }
            PoolLife(items, g, sheet, seconds, f);
            for (int k = 0; k < SiteShow.RoadCars; k++) SiteCarItem(items, g, SiteShow.RoadCar(k, seconds), f);
            for (int site = 0; site < 3; site++)
                for (int which = 0; which < 2; which++) { SiteCar c = SiteShow.SiteCarAt(site, which, seconds); if (c.Visible) SiteCarItem(items, g, c, f); }
            GuardsAtGates(items, g);
            AnnexWalkersOf(items, g, seconds, sheet.Walkers);
        }

        static void SiteCarItem(List<Item> items, Iso g, SiteCar a, AnimFrame f)
        {
            CityCar c = new CityCar();
            c.I = a.I; c.J = a.J; c.Axis = a.Axis; c.Dir = a.Dir; c.Kind = a.Kind; c.Style = a.Style; c.Len = AssetLights.CarLen[a.Kind] / Iso.HW;
            items.Add(MkBox(g, ItemKind.Car, CarBox(c), delegate(Px q) { Vehicle(new Iso(q, g.Ox, g.Oy), c, f.Ms, false); }));
        }

        static void AnnexWalkersOf(List<Item> items, Iso g, double seconds, IList<AnnexWalker> walkers)
        {
            if (walkers == null) return;
            foreach (AnnexWalker w in walkers)
                if (!w.Away(seconds)) AnnexPerson(items, g, w.At(seconds), w.Style, w.Kind);
        }

        // the guard of each gate stands by its house
        static void GuardsAtGates(List<Item> items, Iso g)
        {
            double[][] at = { new[] { 44.0, 24.15, 1.0 }, new[] { 52.0, 71.15, -1.0 }, new[] { 52.0, 26.15, -1.0 } };
            for (int k = 0; k < 3; k++)
            {
                double[] a = at[k];
                int style = 700 + k;
                items.Add(MkAt(g, ItemKind.Walker, a[0], a[1], delegate(Px q) { Walker(q, Casting.Of(style, Casting.Guard), g.X(a[0], a[1]), g.Y(a[0], a[1], 0), a[2], 0, 0, PoseKind.Stand); }));
            }
        }

        // ---------- walls and the gate ----------

        static void SiteWallItems(List<Item> items, Iso g, AnnexThing t)
        {
            bool alongJ = (t.Seed & 1) == 1;
            int site = t.Seed >> 1;
            double len = alongJ ? t.J1 - t.J0 : t.I1 - t.I0;
            int pieces = Math.Max(1, (int)Math.Ceiling(len / 6.0 - 1e-6));
            double each = len / pieces;
            for (int k = 0; k < pieces; k++)
            {
                AnnexThing piece = new AnnexThing();
                piece.Kind = t.Kind; piece.Seed = t.Seed; piece.Height = t.Height; piece.Solid = true;
                double a = (alongJ ? t.J0 : t.I0) + k * each;
                if (alongJ) { piece.I0 = t.I0; piece.I1 = t.I1; piece.J0 = a; piece.J1 = a + each; }
                else { piece.J0 = t.J0; piece.J1 = t.J1; piece.I0 = a; piece.I1 = a + each; }
                double px = Math.Round(each * 24);
                bool last = k == pieces - 1;
                string key = "wall" + site + (alongJ ? "j" : "i") + px + (last ? "e" : "");
                items.Add(Standing(g, ItemKind.Building, piece, AnnexSprite(key, delegate { return MakeSiteWall(site, alongJ, px, last); }), null));
            }
        }

        static Sprite MakeSiteWall(int site, bool alongJ, double lenPx, bool last)
        {
            RayScene s = new RayScene();
            if (alongJ) s.Xf = delegate(double u, double v, double z) { return new[] { v, u, z }; };       // written along u, laid along j
            RMat wall = RMat.Of(SiteWalls[site]), pier = RMat.Of(SitePiers[site]), cap = RMat.Of(Ramp.Stone, 1), groove = RMat.Of(SiteWalls[site], -1), iron = RMat.Of(Ramp.Dark, 1);
            double th = 12, top = 25;
            s.Box(wall, 0, lenPx, 0, th, 0, top);
            s.Box(groove, 0, lenPx, -0.4, th + 0.4, 9, 10.2);
            s.Box(groove, 0, lenPx, -0.4, th + 0.4, 17, 18.2);
            s.Box(cap, -0.5, lenPx + 0.5, -1.5, th + 1.5, top, top + 2.4);
            for (double p = 0; p <= lenPx + 0.1; p += 72)
            {
                if (p >= lenPx - 0.1 && !last) break;
                s.Box(pier, p - 3.5, p + 3.5, -1.5, th + 1.5, 0, top + 2.4);
                s.Box(cap, p - 4.5, p + 4.5, -2.5, th + 2.5, top + 2.4, top + 5);
                s.Box(RMat.Of(Ramp.Stone, 2), p - 2, p + 2, th / 2 - 2, th / 2 + 2, top + 5, top + 7);
            }
            if (site == 1)                                         // the brick wall of the residence carries an iron railing
                for (double p = 6; p < lenPx - 3; p += 3.2)
                    if (((int)(p / 3.2)) % 22 != 0) s.Box(iron, p, p + 0.8, th / 2 - 0.4, th / 2 + 0.4, top + 2.4, top + 11);
            if (site == 1) s.Box(iron, 0, lenPx, th / 2 - 0.5, th / 2 + 0.5, top + 10, top + 11.2);
            return s.Render(true);
        }

        static Sprite MakeGatehouse(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24, h = 28;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.Cream), trim = RMat.Of(Ramp.White), roof = RMat.Of(Ramp.Slate, -1), glass = Pal.Night ? RMat.Lamp(Pal.WarmLightDeep) : RMat.Glassy(0), dark = RMat.Of(Ramp.Dark, 1);
            s.Shadow(w / 2 + 3, d / 2 + 3, w / 2 + 2, d / 2 + 2);
            s.Box(RMat.Of(Ramp.Concrete, 1), 0, w, 0, d, 0, 3);
            s.Box(wall, 1.5, w - 1.5, 1.5, d - 1.5, 3, h);
            s.Box(glass, 6, w - 6, d - 2, d - 0.8, 9, h - 5);                                    // the window on the +j face, all along it
            s.Box(trim, 6, w - 6, d - 1.6, d - 0.6, 14.6, 15.6);
            s.Box(glass, w - 2, w - 0.8, 7, d - 7, 9, h - 5);                                    // and one on the +i face
            s.Box(trim, w - 1.6, w - 0.6, 7, d - 7, 14.6, 15.6);
            s.Box(dark, w - 14, w - 5, d - 1.6, d - 0.6, 3, 21);                                 // the door
            s.Box(roof, -3, w + 3, -3, d + 3, h, h + 3);
            s.Box(RMat.Of(Ramp.Red, 1), -3, w + 3, d + 3, d + 3.8, h, h + 3);
            s.Box(RMat.Of(Ramp.Steel), w / 2 - 0.6, w / 2 + 0.6, d / 2 - 0.6, d / 2 + 0.6, h + 3, h + 11);
            s.Box(dark, w / 2 - 3, w / 2 + 3, d / 2 - 1.5, d / 2 + 1.5, h + 11, h + 14);
            s.Box(RMat.Lamp(Pal.NeonRed), w / 2 + 3, w / 2 + 4, d / 2 - 0.5, d / 2 + 0.5, h + 12, h + 13);
            return s.Render(true);
        }

        /// <summary>The barrier: a post on one side of the gate and an arm striped red and white that rises when a car comes.</summary>
        static Item BarrierItem(Iso g, AnnexThing t, double seconds)
        {
            int site = t.Seed >> 1;
            double open = SiteShow.Barrier(site, seconds);
            double wi = (t.I0 + t.I1) / 2, j0 = t.J0, j1 = t.J1;
            return MovingItem(g, ItemKind.PropMotion, t.I0 - 0.1, t.I1 + 0.1, j0, j1 + 0.5, 0, 46, 8, delegate(Px q)
            {
                Iso h = new Iso(q, g.Ox, g.Oy);
                double angle = open * 1.35, len = j1 - j0 - 0.3;
                // the post at the j1 end, the arm hinged on it
                Point b0 = h.Pt(wi, j1 + 0.15, 0), b1 = h.Pt(wi, j1 + 0.15, 13);
                h.Line(b0.X, b0.Y, b1.X, b1.Y, Pal.C(Ramp.Steel, 2), 5);
                q.R(b1.X - 3, b1.Y - 2, 6, 3, Pal.C(Ramp.Red, 2));
                double tipJ = j1 - 0.1 - len * Math.Cos(angle), tipZ = 12 + len * 24 * Math.Sin(angle);
                for (int k = 0; k < 8; k++)
                {
                    double u0 = k / 8.0, u1 = (k + 1) / 8.0;
                    Point a = h.Pt(wi, j1 - 0.1 + (tipJ - (j1 - 0.1)) * u0, 12 + (tipZ - 12) * u0), c = h.Pt(wi, j1 - 0.1 + (tipJ - (j1 - 0.1)) * u1, 12 + (tipZ - 12) * u1);
                    h.Line(a.X, a.Y, c.X, c.Y, k % 2 == 0 ? Pal.C(Ramp.Red, 2) : Pal.C(Ramp.White, 3), 3);
                }
                if (Pal.Night) { Point m = h.Pt(wi, j1 - 0.1 + (tipJ - (j1 - 0.1)) * 0.5, 12 + (tipZ - 12) * 0.5); q.RA(m.X - 2, m.Y - 2, 5, 5, Pal.NeonRed, 160); }
            });
        }

        // ---------- the houses ----------

        static Sprite MakeVilla(AnnexThing t)
        {
            int style = t.Seed % 3;
            ApartmentDesign d = Apartments.Villas[style];
            BuildingPlan plan = d.Plan;
            double w = plan.Width * 24, dd = plan.Depth * 24, wh = 30, z0 = 3, top = z0 + wh;
            RayScene s = new RayScene();
            Ramp[] walls = { Ramp.White, Ramp.Cream, Ramp.White };
            RMat wall = RMat.Of(walls[style]), trim = RMat.Of(style == 1 ? Ramp.White : Ramp.Stone), plinth = RMat.Of(Ramp.Concrete, -1), frame = RMat.Of(Ramp.White), rail = RMat.Of(Ramp.Steel);
            s.Shadow(w / 2 + 8, dd / 2 + 8, w / 2 + 4, dd / 2 + 4);
            s.Box(plinth, 0, w, 0, dd, 0, z0);
            s.Box(wall, 2, w - 2, 2, dd - 2, z0, top);
            if (style == 0) { s.Box(RMat.Of(Ramp.Wood, -1), w * 0.45, w - 2, dd - 2.6, dd - 1.9, z0, top); s.Box(RMat.Of(Ramp.Slate), 2, w * 0.45, dd - 2.4, dd - 1.9, z0, top); }   // timber and dark plaster
            foreach (PlanFace face in new[] { PlanFace.PlusJ, PlanFace.PlusI })
                foreach (PlanWindow pw in plan.Facade(face, 0))
                {
                    PlanRoom room = plan.Rooms[pw.Room];
                    bool lit = City.Hash(room.Kind.GetHashCode() + 3, style, 77) % 3 != 0;
                    double a0 = (pw.Pos - pw.Width / 2) * 24, a1 = (pw.Pos + pw.Width / 2) * 24;
                    bool big = pw.Balcony;
                    double wz0 = z0 + (big ? 2 : 8), wz1 = z0 + wh - (big ? 5 : 8);
                    RMat glass = FlatWindow(lit);
                    if (face == PlanFace.PlusJ)
                    {
                        s.Box(frame, a0 - 1, a1 + 1, dd - 2, dd - 1.4, wz0 - 1, wz1 + 1);
                        s.Box(glass, a0, a1, dd - 2, dd - 1.0, wz0, wz1);
                        s.Box(frame, (a0 + a1) / 2 - 0.4, (a0 + a1) / 2 + 0.4, dd - 1.4, dd - 0.8, wz0, wz1);
                        if (!big) s.Box(trim, a0 - 2, a1 + 2, dd - 2, dd + 1.2, wz0 - 2.4, wz0 - 1);
                        if (style == 1) { s.Box(RMat.Of(Ramp.Green, -1), a0 - 7, a0 - 1.5, dd - 2, dd - 0.6, wz0, wz1); s.Box(RMat.Of(Ramp.Green, -1), a1 + 1.5, a1 + 7, dd - 2, dd - 0.6, wz0, wz1); }
                        if (style == 2) { s.Box(RMat.Of(Ramp.Blue, 0), a0 - 6, a0 - 1.5, dd - 2, dd - 0.6, wz0, wz1); s.Box(RMat.Of(Ramp.Blue, 0), a1 + 1.5, a1 + 6, dd - 2, dd - 0.6, wz0, wz1); }
                        if (big)                                                                    // the terrace of the living room
                        {
                            s.Box(RMat.Of(Ramp.Wood, 1), a0 - 8, a1 + 8, dd - 2, dd + 18, 0, z0 + 1);
                            s.Box(rail, a0 - 8, a1 + 8, dd + 17, dd + 17.8, z0 + 1, z0 + 8);
                        }
                    }
                    else
                    {
                        s.Box(frame, w - 2, w - 1.4, a0 - 1, a1 + 1, wz0 - 1, wz1 + 1);
                        s.Box(glass, w - 2, w - 1.0, a0, a1, wz0, wz1);
                        s.Box(trim, w - 2, w + 1.2, a0 - 2, a1 + 2, wz0 - 2.4, wz0 - 1);
                    }
                }
            // the front door, in the +i wall, at the hall: a porch with two posts
            double dpos = 6 * 24;
            s.Box(RMat.Of(style == 2 ? Ramp.Blue : Ramp.Wood, -1), w - 2, w - 1.0, dpos - 10, dpos + 10, z0, z0 + 25);
            s.Box(RMat.Lamp(Pal.WarmLight), w - 2, w - 0.8, dpos - 8, dpos - 2, z0 + 5, z0 + 22); s.Box(RMat.Lamp(Pal.WarmLight), w - 2, w - 0.8, dpos + 2, dpos + 8, z0 + 5, z0 + 22);
            s.Box(trim, w - 2, w + 14, dpos - 15, dpos + 15, z0 + 26, z0 + 28.4);
            s.Box(trim, w + 12, w + 14, dpos - 15, dpos - 13, z0, z0 + 26); s.Box(trim, w + 12, w + 14, dpos + 13, dpos + 15, z0, z0 + 26);
            s.Box(plinth, w, w + 12, dpos - 13, dpos + 13, 0, 2);
            // the roof, by the style
            if (style == 1)
            {
                s.Box(RMat.Of(Ramp.Wood, -1), 0, w, 0, dd, top, top + 2);
                s.Hull(RMat.Of(Ramp.Terra), -7, -7, top + 2, w + 7, -7, top + 2, -7, dd + 7, top + 2, w + 7, dd + 7, top + 2, w * 0.22, dd / 2, top + 26, w * 0.78, dd / 2, top + 26);
                s.Box(RMat.Of(Ramp.Brick, -1), w * 0.2, w * 0.2 + 8, dd * 0.3, dd * 0.3 + 8, top + 8, top + 34); s.Box(RMat.Of(Ramp.Dark, 1), w * 0.2 - 1, w * 0.2 + 9, dd * 0.3 - 1, dd * 0.3 + 9, top + 34, top + 36);
            }
            else if (style == 0)
            {
                s.Box(RMat.Of(Ramp.Dark, 1), -8, w + 8, -8, dd + 8, top, top + 3);                                   // a flat roof that reaches out
                s.Box(RMat.Of(Ramp.Concrete, 1), 0, w, 0, dd, top + 3, top + 4);
                for (double a = w * 0.12; a < w * 0.5; a += 14) s.Box(RMat.Of(Ramp.Glass, -1), a, a + 12, dd * 0.2, dd * 0.2 + 24, top + 4, top + 7);   // solar panels
                s.Box(RMat.Of(Ramp.Wood, 1), w * 0.55, w * 0.9, dd * 0.4, dd * 0.4 + 10, top + 4, top + 12);
            }
            else
            {
                s.Box(trim, 0, w, 0, dd, top, top + 5);                                                              // the parapet of a white house with a roof terrace
                s.Box(RMat.Of(Ramp.Sand, 1), 3, w - 3, 3, dd - 3, top + 3, top + 4.2);
                foreach (double a in new[] { w * 0.6, w * 0.6 + 40 }) foreach (double b in new[] { dd * 0.45, dd * 0.45 + 30 }) s.Box(RMat.Of(Ramp.Wood), a, a + 1.8, b, b + 1.8, top + 4, top + 22);
                for (double a = w * 0.6; a < w * 0.6 + 42; a += 6) s.Box(RMat.Of(Ramp.Wood, 1), a, a + 2, dd * 0.45, dd * 0.45 + 32, top + 22, top + 23.4);
                s.Box(RMat.Of(Ramp.Terra), 8, 14, dd - 8, dd - 3, z0, z0 + 7);                                       // pots by the wall
                s.Sphere(RMat.Of(Ramp.Leaf, 1), 11, dd - 5.5, z0 + 11, 4.5);
            }
            return s.Render(true);
        }

        // the garage: a facade with an opening for each bay (the door itself is drawn live so that it rolls up for a car)
        const double GarageDoor = 24;

        static void GarageItem(List<Item> items, Iso g, AnnexThing t, SitesSheet sheet, double seconds)
        {
            AnnexThing thing = t;
            int bays = Math.Max(1, t.Seed);
            string night = Pal.Night ? "n" : "d";
            double open = 0;
            for (int site = 0; site < 3; site++)
            {
                SiteRoute r = sheet.Routes[site];
                double[] end = r.In[r.In.Length - 1];
                if (end[0] >= t.I0 - 0.1 && end[0] <= t.I1 + 0.1 && Math.Abs(end[1] - t.J1) < 1.6) open = Math.Max(open, SiteShow.GarageOpen(site, seconds));
            }
            double o = open;
            items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("garage" + bays + "_" + (int)Math.Round(t.I1 - t.I0) + "_" + (int)Math.Round(t.J1 - t.J0) + night, delegate { return MakeGarage(thing); }), delegate(Px q)
            {
                Iso h = new Iso(q, g.Ox, g.Oy);
                double pier = 6.0, w = (thing.I1 - thing.I0) * 24, each = (w - pier * (bays + 1)) / bays;
                for (int b = 0; b < bays; b++)
                {
                    double a0 = (thing.I0 * 24 + pier + b * (each + pier)) / 24.0, a1 = a0 + each / 24.0;
                    double zt = GarageDoor, zb = GarageDoor * o;
                    if (zt - zb < 0.5) continue;
                    double jf = thing.J1 - 0.04;
                    h.Poly(Pal.C(Ramp.Steel, 2), h.Pt(a0, jf, zb), h.Pt(a1, jf, zb), h.Pt(a1, jf, zt), h.Pt(a0, jf, zt));
                    for (double z = zb + 3; z < zt; z += 3) { Point l = h.Pt(a0, jf, z), r = h.Pt(a1, jf, z); h.Line(l.X, l.Y, r.X, r.Y, Pal.C(Ramp.Steel, 1), 1); }
                    Point hp = h.Pt((a0 + a1) / 2, jf, zb + 3); q.R(hp.X - 2, hp.Y, 4, 1, Pal.C(Ramp.Dark, 2));
                }
            }));
        }

        static Sprite MakeGarage(AnnexThing t)
        {
            int bays = Math.Max(1, t.Seed);
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24, h = 32, pier = 6;
            double each = (w - pier * (bays + 1)) / bays;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(bays > 1 ? Ramp.Concrete : Ramp.Cream, 1), trim = RMat.Of(Ramp.White), roof = RMat.Of(Ramp.Slate, -1), dark = RMat.Of(Ramp.Dark, 1);
            s.Shadow(w / 2 + 4, d / 2 + 4, w / 2 + 2, d / 2 + 2);
            s.Box(RMat.Of(Ramp.Concrete, -1), 0, w, 0, d, 0, 2);
            s.Box(wall, 1, w - 1, 1, d - 1, 2, h);
            for (int b = 0; b < bays; b++)
            {
                double a0 = pier + b * (each + pier);
                s.Box(dark, a0, a0 + each, d - 8, d - 1.2, 2, GarageDoor);                                             // the dark inside, behind the door
                s.Box(RMat.Lamp(Pal.WarmLightDeep), a0 + each / 2 - 3, a0 + each / 2 + 3, d - 7.5, d - 6.5, GarageDoor - 2, GarageDoor - 1);
            }
            s.Box(trim, 0.5, w - 0.5, d - 1.6, d + 0.6, GarageDoor, GarageDoor + 2);                                    // the lintel and the frames
            for (int b = 0; b <= bays; b++) { double a = pier / 2 + b * (each + pier); s.Box(trim, a - 3.4, a + 3.4, d - 1.6, d + 0.6, 2, GarageDoor); }
            s.Box(roof, -2, w + 2, -2, d + 2, h, h + 3);
            s.Box(trim, -2, w + 2, d + 2, d + 2.8, h, h + 3);
            s.Box(RMat.Of(Ramp.Glass, -1), w * 0.3, w * 0.7, d * 0.25, d * 0.65, h + 3, h + 5);                          // a skylight
            double wy = d * 0.45;
            s.Box(RMat.Of(Ramp.White), w - 1.6, w - 0.4, wy - 7, wy + 7, 13, 25); s.Box(FlatWindow(false), w - 1.6, w - 0.2, wy - 6, wy + 6, 14, 24);
            Sprite sp = s.Render(true);
            FaceText(sp, bays > 1 ? "P" : "G", w / 2 - 2, d + 0.4, h - 4, Pal.C(Ramp.Dark, 1), 2, false);
            return sp;
        }

        static Sprite MakePoolHouse(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24, h = 34, veranda = 30;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.Cream), wood = RMat.Of(Ramp.Wood), trim = RMat.Of(Ramp.White), roof = RMat.Of(Ramp.Terra), glass = FlatWindow(true);
            s.Shadow(w / 2 + 5, d / 2 + 5, w / 2 + 3, d / 2 + 3);
            s.Box(RMat.Of(Ramp.Stone, 1), 0, w, 0, d, 0, 3);
            s.Box(wall, 2, w - 2, 2, d - veranda, 3, h);                                                              // the club room behind the veranda
            for (double a = 12; a < w - 30; a += 44) { s.Box(trim, a - 1, a + 25, d - veranda - 1.4, d - veranda - 0.2, 8, 28); s.Box(glass, a, a + 24, d - veranda - 1.4, d - veranda - 0.6, 9, 27); }
            s.Box(RMat.Of(Ramp.Dark, 1), w - 22, w - 12, d - veranda - 1.4, d - veranda - 0.2, 3, 26);
            s.Box(RMat.Of(Ramp.Wood, 1), 2, w - 2, d - veranda, d - 2, 3, 4);                                         // the veranda floor
            foreach (double a in new[] { 6.0, w * 0.33, w * 0.66, w - 6 }) s.Box(wood, a - 1.6, a + 1.6, d - 6, d - 2.4, 4, h + 2);
            s.Hull(roof, -6, -6, h, w + 6, -6, h, -6, d + 6, h, w + 6, d + 6, h, 0, d / 2, h + 20, w, d / 2, h + 20);
            s.Box(RMat.Of(Ramp.Brick, -1), w * 0.18, w * 0.18 + 8, d * 0.2, d * 0.2 + 8, h + 8, h + 28);
            // café tables under the veranda
            for (int k = 0; k < 3; k++)
            {
                double a = 22 + k * (w - 44) / 2.0;
                s.Frustum(RMat.Of(Ramp.White), 'z', a, d - 16, 4, 8, 1.0, 1.0, 6); s.Frustum(RMat.Of(Ramp.White, 1), 'z', a, d - 16, 12, 1.2, 6, 6, 10);
            }
            Sprite sp = s.Render(true);
            FaceText(sp, "POOL", w / 2 - PixelFont.Width("POOL") + 1, d - veranda - 1.2, h - 4, Pal.C(Ramp.Blue, 1), 2, false);
            return sp;
        }

        // ---------- the court ----------

        static void CourtItems(List<Item> items, Iso g, AnnexThing t, SitesSheet sheet, double seconds)
        {
            double w = t.I1 - t.I0, d = t.J1 - t.J0, th = 0.3;
            double[][] sides =
            {
                new[] { t.I0, t.J0, t.I1, t.J0 + th, 0 },                         // the far side along i
                new[] { t.I0, t.J0, t.I0 + th, t.J1, 1 },                         // the far side along j
                new[] { t.I0, t.J1 - th, t.I1, t.J1, 0 },                         // the near sides
                new[] { t.I1 - th, t.J0, t.I1, t.J1, 1 }
            };
            foreach (double[] sd in sides)
            {
                AnnexThing piece = new AnnexThing(); piece.Kind = t.Kind; piece.I0 = sd[0]; piece.J0 = sd[1]; piece.I1 = sd[2]; piece.J1 = sd[3]; piece.Height = 22; piece.Solid = false;
                bool alongJ = sd[4] == 1;
                double px = Math.Round((alongJ ? sd[3] - sd[1] : sd[2] - sd[0]) * 24);
                items.Add(Standing(g, ItemKind.Prop, piece, AnnexSprite("court" + (alongJ ? "j" : "i") + px, delegate { return MakeCourtSide(alongJ, px); }), null));
            }
            AnnexThing net = new AnnexThing(); net.Kind = t.Kind; net.I0 = t.I0 + 0.15; net.I1 = t.I1 - 0.15; net.J0 = (t.J0 + t.J1) / 2 - 0.1; net.J1 = (t.J0 + t.J1) / 2 + 0.1; net.Height = 16; net.Solid = false;
            double npx = Math.Round((net.I1 - net.I0) * 24);
            items.Add(Standing(g, ItemKind.Prop, net, AnnexSprite("net" + npx, delegate { return MakeNet(npx); }), null));
            // the ball, while somebody plays
            double hour = (seconds / 3600.0) % 24;
            if (SiteShow.Playing(hour))
            {
                double[] court = null;
                foreach (double[] c in sheet.Courts) if (Math.Abs(c[0] - t.I0) < 0.01 && Math.Abs(c[1] - t.J0) < 0.01) court = c;
                if (court != null)
                {
                    AnnexMover m = SiteShow.Ball(court, seconds);
                    items.Add(MkAt(g, ItemKind.Walker, m.I, m.J, delegate(Px q)
                    {
                        int x = g.X(m.I, m.J), y = g.Y(m.I, m.J, 0);
                        q.RA(x - 2, y - 1, 5, 2, 0x000000, 60);
                        q.R(x - 1, y - (int)m.Z - 2, 3, 3, Pal.Shift(0xE8F03A)); q.P(x, y - (int)m.Z - 2, Pal.Shift(0xFFFFFF));
                    }));
                }
            }
        }

        static Sprite MakeCourtSide(bool alongJ, double lenPx)
        {
            RayScene s = new RayScene();
            if (alongJ) s.Xf = delegate(double u, double v, double z) { return new[] { v, u, z }; };
            RMat post = RMat.Of(Ramp.Green, -1), rail = RMat.Of(Ramp.Green, 0);
            double th = 7;
            for (double p = 0; p <= lenPx + 0.1; p += Math.Max(24, lenPx / Math.Ceiling(lenPx / 48))) s.Box(post, p - 0.8, p + 0.8, th / 2 - 0.8, th / 2 + 0.8, 0, 22);
            s.Box(rail, 0, lenPx, th / 2 - 0.4, th / 2 + 0.4, 21, 22);
            s.Box(rail, 0, lenPx, th / 2 - 0.3, th / 2 + 0.3, 11, 11.6);
            s.Box(rail, 0, lenPx, th / 2 - 0.3, th / 2 + 0.3, 0.5, 1.4);
            return s.Render(true);
        }

        static Sprite MakeNet(double lenPx)
        {
            RayScene s = new RayScene();
            RMat post = RMat.Of(Ramp.Steel), band = RMat.Of(Ramp.Dark, 1), tape = RMat.Of(Ramp.White, 2);
            s.Box(post, -1.5, 0.3, 1, 4, 0, 16); s.Box(post, lenPx - 0.3, lenPx + 1.5, 1, 4, 0, 16);
            s.Box(band, 0, lenPx, 2.2, 2.9, 3, 14);
            s.Box(tape, 0, lenPx, 2.0, 3.1, 14, 15.4);
            return s.Render(true);
        }

        // ---------- the playground ----------

        static void PlaygroundItems(List<Item> items, Iso g, AnnexThing t)
        {
            double w = t.I1 - t.I0;
            Action<double, double, double, double, string, double> piece = delegate(double i0, double j0, double i1, double j1, string kind, double height)
            {
                AnnexThing p = new AnnexThing(); p.Kind = t.Kind; p.I0 = t.I0 + i0; p.I1 = t.I0 + i1; p.J0 = t.J0 + j0; p.J1 = t.J0 + j1; p.Height = height; p.Solid = false;
                string key = "play_" + kind;
                items.Add(Standing(g, ItemKind.Prop, p, AnnexSprite(key, delegate { return MakePlayPiece(kind); }), null));
            };
            piece(0.5, 0.4, 3.9, 1.6, "swing", 30);
            piece(4.4, 0.4, 5.8, 2.4, "slide", 28);
            piece(6.3, 0.5, 8.1, 2.3, "round", 8);
            piece(w - 1.7, 0.5, w - 0.1, 2.1, "sand", 5);
        }

        static Sprite MakePlayPiece(string kind)
        {
            RayScene s = new RayScene();
            RMat steel = RMat.Of(Ramp.Steel), red = RMat.Of(Ramp.Red, 1), yellow = RMat.Of(Ramp.Yellow, 1), blue = RMat.Of(Ramp.Blue, 1), wood = RMat.Of(Ramp.Wood), sand = RMat.Of(Ramp.Sand, 2);
            if (kind == "swing")
            {
                double w = 3.4 * 24, d = 1.2 * 24;
                s.Shadow(w / 2, d / 2, w / 2, d / 2);
                foreach (double a in new[] { 2.0, w - 2.0 }) { s.Box(red, a - 1.4, a + 1.4, 2, 4.4, 0, 28); s.Box(red, a - 1.4, a + 1.4, d - 4.4, d - 2, 0, 28); s.Box(red, a - 1.4, a + 1.4, 2, d - 2, 26, 28.5); }
                s.Box(steel, 0, w, d / 2 - 1, d / 2 + 1, 27, 29);
                foreach (double a in new[] { w * 0.3, w * 0.7 }) { s.Box(RMat.Of(Ramp.Dark, 1), a - 0.3, a + 0.3, d / 2 - 0.3, d / 2 + 0.3, 8, 27); s.Box(yellow, a - 4, a + 4, d / 2 - 2.5, d / 2 + 2.5, 7, 8.6); }
            }
            else if (kind == "slide")
            {
                double w = 1.4 * 24, d = 2.0 * 24;
                s.Shadow(w / 2, d / 2, w / 2, d / 2);
                s.Box(blue, 1, w - 1, 1, 8, 0, 3); s.Box(red, 1.5, 3.5, 1.5, 7, 3, 24); s.Box(red, w - 3.5, w - 1.5, 1.5, 7, 3, 24); s.Box(yellow, 1, w - 1, 1, 8, 22, 24);
                for (double z = 5; z < 22; z += 4) s.Box(steel, 2.5, w - 2.5, 3, 6, z, z + 1);
                s.Hull(yellow, 3, 8, 22, w - 3, 8, 22, 3, d - 2, 3, w - 3, d - 2, 3, 3, 8, 24, w - 3, 8, 24, 3, d - 2, 5, w - 3, d - 2, 5);
            }
            else if (kind == "round")
            {
                s.Shadow(24, 24, 22, 22);
                s.Frustum(steel, 'z', 22, 22, 0, 4, 1.2, 1.2, 8); s.Frustum(blue, 'z', 22, 22, 4, 2, 17, 17, 14);
                for (int k = 0; k < 4; k++) { double a = k * Math.PI / 2 + 0.4; s.Box(red, 22 + Math.Cos(a) * 9 - 1, 22 + Math.Cos(a) * 9 + 1, 22 + Math.Sin(a) * 9 - 1, 22 + Math.Sin(a) * 9 + 1, 6, 12); }
            }
            else
            {
                double w = 1.6 * 24, d = 1.6 * 24;
                s.Box(wood, 0, w, 0, d, 0, 5); s.Box(sand, 2, w - 2, 2, d - 2, 4, 5.5);
            }
            return s.Render(true);
        }

        // ---------- the umbrellas ----------

        static Sprite MakeUmbrella(int seed)
        {
            RayScene s = new RayScene();
            Ramp[] cols = { Ramp.Blue, Ramp.Red, Ramp.Yellow };
            s.Shadow(1, 4, 9, 6);
            s.Frustum(RMat.Of(Ramp.White), 'z', 0, 0, 0, 24, 0.8, 0.8, 6);
            s.Frustum(RMat.Of(cols[seed % 3], 1), 'z', 0, 0, 24, 5, 16, 3, 10);
            s.Frustum(RMat.Of(Ramp.White, 1), 'z', 0, 0, 24, 1.2, 16, 16, 10);
            s.Sphere(RMat.Of(Ramp.White, 2), 0, 0, 29.4, 1.2);
            return s.Render(true);
        }

        // ---------- the pools: the swimmers and the sunbathers ----------

        static void PoolLife(List<Item> items, Iso g, SitesSheet sheet, double seconds, AnimFrame f)
        {
            double hour = (seconds / 3600.0) % 24;
            foreach (SitePool p in sheet.Pools)
            {
                int n = SiteShow.Swimmers(p, hour);
                for (int k = 0; k < n; k++)
                {
                    AnnexMover m = SiteShow.Swimmer(p, k, seconds);
                    int style = City.Hash(p.Site * 31 + (int)p.I0, k, 6101), phase = k * 2;
                    bool kid = k % 4 == 3;
                    items.Add(MkAt(g, ItemKind.Walker, m.I, m.J, delegate(Px q) { Swimmer(q, Casting.Beach(style, kid), g.X(m.I, m.J), g.Y(m.I, m.J, 0), f.Ms, phase, m.Di, m.Dj); }));
                }
                for (int k = 0; k < p.Loungers.Count; k++)
                {
                    double[] l = p.Loungers[k];
                    AnnexThing box = new AnnexThing(); box.Kind = AnnexKind.Loungers; box.I0 = l[0] - 0.95; box.I1 = l[0] + 0.95; box.J0 = l[1] - 0.4; box.J1 = l[1] + 0.4; box.Height = 10; box.Solid = false;
                    int look = k % 3;
                    bool lying = SiteShow.Lying(p, k, hour);
                    int style = City.Hash(p.Site * 17 + k, (int)p.J0, 6203);
                    items.Add(Standing(g, ItemKind.Prop, box, AnnexSprite("lounger" + look, delegate { return MakeLounger(look); }), lying ? (Action<Px>)delegate(Px q)
                    {
                        DrawFigure(q, Casting.Beach(style, false), PoseKind.Lie, 0, 0, g.X(l[0], l[1]) - 1, g.Y(l[0], l[1], 7), false);
                    } : null));
                }
            }
        }

        static Sprite MakeLounger(int look)
        {
            Ramp[] cols = { Ramp.Blue, Ramp.Orange, Ramp.Green };
            double w = 1.9 * 24, d = 0.8 * 24;
            RayScene s = new RayScene();
            RMat frame = RMat.Of(Ramp.White), cushion = RMat.Of(cols[look % 3], 1), stripe = RMat.Of(Ramp.White, 1);
            s.Shadow(w / 2 + 1, d / 2 + 1, w / 2, d / 2);
            foreach (double a in new[] { 3.0, w - 5.0 }) foreach (double b in new[] { 2.0, d - 3.0 }) s.Box(frame, a, a + 1.6, b, b + 1.6, 0, 5);
            s.Box(frame, 1, w - 1, 1, d - 1, 5, 6);
            s.Box(cushion, 2, w * 0.68, 2, d - 2, 6, 8);
            s.Hull(cushion, w * 0.68, 2, 6, w - 2, 2, 6, w * 0.68, d - 2, 6, w - 2, d - 2, 6, w * 0.68 + 1, 2, 7.5, w - 6, 2, 12, w * 0.68 + 1, d - 2, 7.5, w - 6, d - 2, 12);   // the back rises towards the head
            for (double a = 6; a < w * 0.66; a += 9) s.Box(stripe, a, a + 2.2, 2.2, d - 2.2, 8, 8.4);
            return s.Render(true);
        }

        // ---------- the water, drawn over the ground every picture ----------

        static void SitesGroundLive(Px p, Iso g, double seconds, AnimFrame f)
        {
            SitesSheet sheet = (SitesSheet)annexSheet;
            foreach (SitePool pool in sheet.Pools)
            {
                int c0 = Pal.C(Ramp.Sea, 2), c1 = Pal.C(Ramp.Sea, 3), white = Pal.Shift(0xE6F6F8);
                // slow bands of light and shade that drift across the water
                for (double j = pool.J0; j < pool.J1; j += 0.5)
                {
                    double wave = Math.Sin(seconds * 0.7 + j * 1.9) * 0.5 + 0.5;
                    int alpha = 20 + (int)(wave * 34);
                    Point a = g.Pt(pool.I0, j, 0), b = g.Pt(pool.I1, j, 0);
                    using (Pen pen = new Pen(Color.FromArgb(alpha, Color.FromArgb(unchecked((int)0xFF000000) | c1)), 1)) p.G.DrawLine(pen, a.X, a.Y, b.X, b.Y);
                }
                for (int i = (int)pool.I0; i < (int)pool.I1; i++)
                    for (int j = (int)pool.J0; j < (int)pool.J1; j++)
                    {
                        int h = City.Hash(i, j, 6301);
                        for (int k = 0; k < 2; k++)
                        {
                            double ph = seconds * (0.9 + (h % 7) * 0.08) + (h / 7 + k * 5) * 0.37;
                            double u = Math.Sin(ph) * 0.5 + 0.5;
                            if (u < 0.55) continue;
                            double a = ((h >> (k * 3)) % 9) / 9.0, b = ((h >> (k * 3 + 4)) % 9) / 9.0;
                            p.RA(g.X(i + a, j + b) - 1, g.Y(i + a, j + b, 0), 3, 1, white, (int)((u - 0.55) * 340));
                        }
                    }
                if (Pal.Night)                                                                 // the lamps under the water
                    Glaze(p.G, 0x5FE8F0, 62, g.Pt(pool.I0, pool.J0, 0), g.Pt(pool.I1, pool.J0, 0), g.Pt(pool.I1, pool.J1, 0), g.Pt(pool.I0, pool.J1, 0));
            }
        }

        // what is painted on the ground of this map: the edges of the pools, the lines of the courts, the dashes of the drives
        static void SitesMarks(Iso g, Px p)
        {
            SitesSheet sheet = (SitesSheet)annexSheet;
            int white = Pal.C(Ramp.White, 2), coping = Pal.C(Ramp.Stone, 3), dark = Pal.C(Ramp.Sea, 0);
            Action<double, double, double, double, int> flat = delegate(double i0, double j0, double i1, double j1, int rgb)
            {
                g.Poly(rgb, g.Pt(i0, j0, 0), g.Pt(i1, j0, 0), g.Pt(i1, j1, 0), g.Pt(i0, j1, 0));
            };
            foreach (SitePool pool in sheet.Pools)
            {
                Point a = g.Pt(pool.I0, pool.J0, 0), b = g.Pt(pool.I1, pool.J0, 0), c = g.Pt(pool.I1, pool.J1, 0), d = g.Pt(pool.I0, pool.J1, 0);
                g.Line(a.X, a.Y, b.X, b.Y, coping, 2); g.Line(b.X, b.Y, c.X, c.Y, coping, 2); g.Line(c.X, c.Y, d.X, d.Y, coping, 2); g.Line(d.X, d.Y, a.X, a.Y, coping, 2);
                if (pool.I1 - pool.I0 >= 10)
                    for (double j = pool.J0 + 1.2; j < pool.J1 - 0.8; j += 1.6) flat(pool.I0 + 0.7, j, pool.I1 - 0.7, j + 0.1, dark);      // the lanes on the bottom
            }
            foreach (double[] ct in sheet.Courts)
            {
                double i0 = ct[0], j0 = ct[1], i1 = ct[2], j1 = ct[3], mid = (j0 + j1) / 2, th = 0.07;
                flat(i0 + 0.4, j0 + 0.6, i1 - 0.4, j0 + 0.6 + th, white); flat(i0 + 0.4, j1 - 0.6 - th, i1 - 0.4, j1 - 0.6, white);
                flat(i0 + 0.4, j0 + 0.6, i0 + 0.4 + th, j1 - 0.6, white); flat(i1 - 0.4 - th, j0 + 0.6, i1 - 0.4, j1 - 0.6, white);
                flat(i0 + 1.0, j0 + 0.6, i0 + 1.0 + th, j1 - 0.6, white); flat(i1 - 1.0 - th, j0 + 0.6, i1 - 1.0, j1 - 0.6, white);
                flat(i0 + 1.0, mid - 3.2, i1 - 1.0, mid - 3.2 + th, white); flat(i0 + 1.0, mid + 3.2 - th, i1 - 1.0, mid + 3.2, white);
                flat((i0 + i1) / 2 - th / 2, mid - 3.2, (i0 + i1) / 2 + th / 2, mid + 3.2, white);
            }
            // the dashes along the middle of each spine drive
            double[][] spines = { new[] { 6.0, 45.0, 23.0 }, new[] { 51.0, 90.0, 70.0 }, new[] { 51.0, 85.0, 25.0 } };
            foreach (double[] sp in spines)
                for (double i = sp[0]; i < sp[1]; i += 1.5) flat(i, sp[2] - 0.04, i + 0.7, sp[2] + 0.04, white);
        }
    }
}
