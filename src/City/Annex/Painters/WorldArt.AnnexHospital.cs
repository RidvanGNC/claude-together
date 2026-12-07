// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The city hospital seen from outside: the main building read from its plan (the windows of the rooms behind), two wards behind it joined by glass links, the emergency bay with
    // its canopy and the ambulance that comes and goes, the helicopter pad, a car park, a parked lot, taxis at the front door and a garden. Nothing copies a real building.
    static partial class WorldArt
    {
        static void HospitalThings(List<Item> items, Iso g, AnnexThing t, double seconds, AnimFrame f)
        {
            AnnexThing thing = t;
            string night = Pal.Night ? "n" : "d";
            switch (t.Kind)
            {
                case AnnexKind.Hospital:
                    items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("hosp" + night, delegate { return MakeHospitalBody(thing); }), null));
                    break;
                case AnnexKind.Wing:
                    items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("hwing" + t.Seed + night, delegate { return MakeHospitalWing(thing); }), null));
                    break;
                case AnnexKind.Canopy:
                    {
                        // only the roof of the canopy is in its box, so that the ambulance under it is drawn below it
                        Sprite sp = AnnexSprite("hcanopy" + night, delegate { return MakeErCanopy(thing); });
                        int x = g.X(t.I0, t.J0), y = g.Y(t.I0, t.J0, 0);
                        items.Add(Mk(ItemKind.Prop, new Box3(t.I0, t.I1, t.J0, t.J1, 22, t.Height), x - sp.Ax, y - sp.Ay, x - sp.Ax + sp.Bmp.Width, y - sp.Ay + sp.Bmp.Height, delegate(Px q)
                        {
                            Stamp(q, sp, x, y);
                            Iso qg = new Iso(q, g.Ox, g.Oy);                                              // the roof is glass: what stands under it stays in sight
                            Glaze(q.G, Pal.Night ? 0x8090B0 : 0xE4F0FA, Pal.Night ? 80 : 96, qg.Pt(thing.I0 - 1, thing.J0, 26), qg.Pt(thing.I1, thing.J0, 26), qg.Pt(thing.I1, thing.J1, 26), qg.Pt(thing.I0 - 1, thing.J1, 26));
                        }));
                        break;
                    }
                case AnnexKind.CarPark:
                    items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("hpark" + night, delegate { return MakeHospitalCarPark(thing); }), null));
                    break;
                case AnnexKind.ParkedCar:
                    {
                        CityCar c = new CityCar();
                        c.I = t.CentreI; c.J = t.CentreJ; c.Axis = 1; c.Dir = t.Seed % 2 == 0 ? 1 : -1; c.Kind = new[] { 0, 1, 8, 9, 7, 10, 0 }[t.Seed % 7]; c.Style = t.Seed * 5 + 2; c.Len = AssetLights.CarLen[c.Kind] / Iso.HW;
                        items.Add(MkBox(g, ItemKind.Car, CarBox(c), delegate(Px q) { Vehicle(new Iso(q, g.Ox, g.Oy), c, f.Ms, true); }));
                        break;
                    }
            }
        }

        // what moves: the ambulance, the taxis, those who walk from them to the doors, and the rescue helicopter
        static void HospitalShowItems(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            SiteCar amb = HospitalShow.Ambulance(seconds);
            if (amb.Visible)
            {
                CityCar c = new CityCar();
                c.I = amb.I; c.J = amb.J; c.Axis = amb.Axis; c.Dir = amb.Dir; c.Kind = 11; c.Style = amb.Style; c.Len = AssetLights.CarLen[11] / Iso.HW;
                bool quiet = !HospitalShow.Flashing(seconds);
                items.Add(MkBox(g, ItemKind.Car, CarBox(c), delegate(Px q) { Vehicle(new Iso(q, g.Ox, g.Oy), c, f.Ms, quiet); }));
            }
            SiteCar taxi = HospitalShow.Taxi(seconds);
            if (taxi.Visible) SiteCarItem(items, g, taxi, f);
            for (int k = 0; k < 3; k++)
            {
                Excursionist m = HospitalShow.Crew(k, seconds);
                if (m.Visible) AnnexPerson(items, g, m.At, m.Style, m.Kind);
            }
            Excursionist pax = HospitalShow.Passenger(seconds);
            if (pax.Visible) AnnexPerson(items, g, pax.At, pax.Style, pax.Kind);
            // the helicopter
            double rotor; bool vis;
            AnnexMover heli = HospitalShow.Heli(seconds, out rotor, out vis);
            if (!vis) return;
            int turn = ((int)Math.Round(Math.Atan2(heli.Dj, heli.Di) / (Math.PI / 8)) + 32) % 16;
            Sprite sp = AnnexSprite("rescue" + turn, delegate { return MakeHeli(turn * Math.PI / 8, true); });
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

        // ---------- the ground: the pad, the bays and the markings of the bay ----------

        static void CivicMarks(Iso g, Px p)
        {
            Action<double, double, double, double, int> flat = delegate(double i0, double j0, double i1, double j1, int rgb)
            {
                g.Poly(rgb, g.Pt(i0, j0, 0), g.Pt(i1, j0, 0), g.Pt(i1, j1, 0), g.Pt(i0, j1, 0));
            };
            int white = Pal.C(Ramp.White, 2), yellow = Pal.C(Ramp.Yellow, 2), blue = Pal.C(Ramp.Blue, 1);
            // the pad: a ring, an H
            double ci = CivicSheet_PadI, cj = CivicSheet_PadJ;
            for (int k = 0; k < 40; k++)
            {
                double a0 = k * Math.PI * 2 / 40, a1 = (k + 1) * Math.PI * 2 / 40;
                Point[] quad =
                {
                    g.Pt(ci + Math.Cos(a0) * 3.5, cj + Math.Sin(a0) * 3.5, 0), g.Pt(ci + Math.Cos(a1) * 3.5, cj + Math.Sin(a1) * 3.5, 0),
                    g.Pt(ci + Math.Cos(a1) * 3.15, cj + Math.Sin(a1) * 3.15, 0), g.Pt(ci + Math.Cos(a0) * 3.15, cj + Math.Sin(a0) * 3.15, 0)
                };
                g.Poly(k % 2 == 0 ? yellow : white, quad);
            }
            flat(ci - 1.2, cj - 1.5, ci - 0.8, cj + 1.5, white); flat(ci + 0.8, cj - 1.5, ci + 1.2, cj + 1.5, white); flat(ci - 0.8, cj - 0.2, ci + 0.8, cj + 0.2, white);
            // the bay of the ambulances: a yellow hatch where nobody parks, a stop line at the door
            for (double j = 22.5; j < 27.2; j += 1.3) flat(88.6, j, 93.2, j + 0.18, yellow);
            flat(88.4, 15.4, 93.6, 15.6, yellow);
            flat(90.4, 28.0, 94.6, 28.15, white);
            // the lines of the surface lot: a bay is 2.5 wide, the cars stand along j
            for (double i = 79.0; i < 89.5; i += 2.5) { flat(i - 0.04, 38.2, i + 0.04, 40.8, white); flat(i - 0.04, 42.2, i + 0.04, 44.8, white); }
            // the walk to the front door: a crossing over the drive, a blue stripe along the plaza's front edge
        }

        const double CivicSheet_PadI = 90.0, CivicSheet_PadJ = 8.0;

        // ---------- windows ----------

        static RMat HospitalGlass(bool lit) { return Pal.Night && lit ? RMat.Lamp(Pal.WarmLightDeep) : RMat.Glassy(0); }

        // a window with a white frame and a concrete hood on a wall that faces +j (onU: it lies along u at v = pos) or +i (it lies along v at u = pos)
        static void HospitalWindow(RayScene s, bool onU, double pos, double a, double b, double z0, double z1, bool lit)
        {
            RMat frame = RMat.Of(Ramp.White, 3), hood = RMat.Of(Ramp.Concrete, 3), mull = RMat.Of(Ramp.White, 2);
            Action<RMat, double, double, double, double, double, double> box = delegate(RMat m, double d0, double d1, double a0, double a1, double c0, double c1)
            {
                if (onU) s.Box(m, a0, a1, pos + d0, pos + d1, c0, c1); else s.Box(m, pos + d0, pos + d1, a0, a1, c0, c1);
            };
            box(frame, -0.2, 1.0, a - 1.6, b + 1.6, z0 - 1.6, z1 + 1.6);
            box(HospitalGlass(lit), 0.5, 1.5, a, b, z0, z1);
            box(mull, 0.9, 1.8, (a + b) / 2 - 0.5, (a + b) / 2 + 0.5, z0, z1);
            box(hood, -0.2, 3.4, a - 2.4, b + 2.4, z1 + 1.6, z1 + 3.4);
            box(hood, -0.2, 2.2, a - 2.4, b + 2.4, z0 - 3.0, z0 - 1.6);
        }

        // ---------- the main building ----------

        static Sprite MakeHospitalBody(AnnexThing t)
        {
            BuildingPlan plan = HospitalPlan.Plan;
            double w = plan.Width * 24, d = plan.Depth * 24, fh = plan.FloorHeight, top = plan.Floors * fh + 4;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.White, 2), wallShade = RMat.Of(Ramp.Cream, 2), band = RMat.Of(Ramp.Blue, 1), trim = RMat.Of(Ramp.Concrete, 3), plinth = RMat.Of(Ramp.Concrete, 0), dark = RMat.Of(Ramp.Dark, 1);
            s.Shadow(w / 2 + 10, d / 2 + 10, w / 2 + 6, d / 2 + 6);
            s.Box(plinth, 0, w, 0, d, 0, 4);
            s.Box(wall, 2, w - 2, 2, d - 2, 4, top);
            s.Box(wallShade, 2, w - 2, 2, 100, top, top + 3);
            s.Box(trim, 0, w, 0, d, top, top + 4);                                        // the cornice and the parapet
            s.Box(RMat.Of(Ramp.Concrete, 1), 4, w - 4, 4, d - 4, top + 4, top + 6);                                            // the roof, with a parapet round it
            s.Box(wall, 1, w - 1, 1, 4, top + 4, top + 9); s.Box(wall, 1, w - 1, d - 4, d - 1, top + 4, top + 9);
            s.Box(wall, 1, 4, 1, d - 1, top + 4, top + 9); s.Box(wall, w - 4, w - 1, 1, d - 1, top + 4, top + 9);
            for (int fl = 0; fl < plan.Floors; fl++)
            {
                double z0 = 4 + fl * fh;
                if (fl > 0) s.Box(band, 1.2, w - 1.2, 1.2, d - 1.2, z0 - 2.4, z0 + 0.6);   // a blue belt between the floors
                foreach (PlanFace face in new[] { PlanFace.PlusJ, PlanFace.PlusI })
                    foreach (PlanWindow pw in plan.Facade(face, fl))
                    {
                        PlanRoom room = plan.Rooms[pw.Room];
                        bool lit = City.Hash(pw.Room, fl, 417) % 3 != 0;
                        double a0 = (pw.Pos - pw.Width / 2) * 24, a1 = (pw.Pos + pw.Width / 2) * 24;
                        bool lobby = room.Kind == PlanRoomKind.Lobby && fl == 0;
                        double wz0 = z0 + (lobby ? 6 : 11), wz1 = z0 + (lobby ? 32 : 30);
                        if (face == PlanFace.PlusJ) HospitalWindow(s, true, d - 2, a0, a1, wz0, wz1, lit);
                        else HospitalWindow(s, false, w - 2, a0, a1, wz0, wz1, lit);
                    }
            }
            // the front door: a canopy on two pillars, glass doors, steps and a ramp, a lit sign
            double dm = 16 * 24;
            s.Box(RMat.Of(Ramp.Dark, 0), dm - 28, dm + 28, d - 3.2, d - 1.0, 4, 34);
            s.Box(HospitalGlass(true), dm - 25, dm + 25, d - 2.2, d - 0.6, 4.6, 33);
            foreach (double a in new[] { dm - 25, dm - 8, dm + 8, dm + 25 }) s.Box(RMat.Of(Ramp.Steel, 2), a - 0.8, a + 0.8, d - 2.6, d - 0.2, 4.6, 33);
            s.Box(trim, dm - 44, dm + 44, d - 3, d + 24, 36, 40);                           // the canopy
            s.Box(band, dm - 44, dm + 44, d + 22.5, d + 24, 34.5, 40);
            foreach (double a in new[] { dm - 40, dm + 40 }) s.Box(trim, a - 2, a + 2, d + 18, d + 22, 4, 36);
            s.Box(trim, dm - 46, dm + 46, d, d + 5, 4, 5.4); s.Box(trim, dm - 50, dm + 50, d + 4, d + 9, 4, 4.7);
            s.Box(RMat.Of(Ramp.Steel, 1), dm + 50, dm + 51, d, d + 22, 5, 11);              // a rail for the ramp
            double lx = dm + 62;
            s.Box(RMat.Of(Ramp.Concrete, 2), lx, lx + 30, d - 4, d + 12, 4, 6);
            // the board with the name over the entrance, and two green crosses on the front
            SignBoard(s, RMat.Of(Ramp.Blue, 0), Loc.T("HOSPITAL"), dm, d + 0.6, 88);
            foreach (double a in new[] { 100.0, w - 100 })
            {
                s.Box(RMat.Of(Ramp.White, 3), a - 12, a + 12, d - 2.2, d - 1.2, 80, 104);
                s.Box(RMat.Of(Ramp.Green, 1), a - 8, a + 8, d - 1.2, d - 0.2, 88, 96); s.Box(RMat.Of(Ramp.Green, 1), a - 4, a + 4, d - 1.2, d - 0.2, 82, 102);
            }
            // the emergency door on the +i face: wide glass, a lit sign over it
            double ev = HospitalPlan.ErDoor * 24;
            s.Box(RMat.Of(Ramp.Dark, 0), w - 3.2, w - 1.0, ev - 24, ev + 24, 4, 36);
            s.Box(HospitalGlass(true), w - 2.4, w - 0.6, ev - 21, ev + 21, 4.6, 35);
            s.Box(RMat.Of(Ramp.Steel, 2), w - 2.8, w - 0.2, ev - 0.8, ev + 0.8, 4.6, 35);
            s.Box(RMat.Of(Ramp.Orange, 1), w - 2.6, w + 0.6, ev - 44, ev + 44, 38, 49);
            s.Box(RMat.Of(Ramp.White, 3), w - 2.6, w + 0.7, ev - 42.5, ev + 42.5, 47.5, 48.4);
            // the roof: the stair house, the lift house, two air units, a small flat garden
            s.Box(wallShade, 216, 312, 40, 180, top + 6, top + 30); s.Box(trim, 214, 314, 38, 182, top + 30, top + 33);
            s.Box(RMat.Of(Ramp.Steel, 1), 500, 570, 300, 360, top + 6, top + 20); s.Box(RMat.Of(Ramp.Steel, 1), 600, 670, 300, 360, top + 6, top + 20);
            foreach (double u in new[] { 520.0, 550.0, 620.0, 650.0 }) s.Frustum(dark, 'z', u, 330, top + 20, 2.2, 8, 8, 10);
            s.Box(RMat.Of(Ramp.Green, 1), 400, 480, 120, 200, top + 6, top + 8);
            for (int k = 0; k < 5; k++) s.Sphere(RMat.Of(Ramp.Green, 3), 412 + k * 16, 140 + (k % 2) * 40, top + 11, 5);
            Sprite sp = s.Render(true);
            SignText(sp, Loc.T("HOSPITAL"), dm, d + 0.6, 88, Pal.C(Ramp.White, 3));
            string alarm = Loc.T("EMERGENCY");
            FaceText(sp, alarm, w + 0.8, ev + PixelFont.Width(alarm) - 1, 47, Pal.C(Ramp.White, 3), 2, true);
            return sp;
        }

        // ---------- the wards ----------

        static Sprite MakeHospitalWing(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24, fh = 40, top = 2 * fh + 4;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.Cream, 3), band = RMat.Of(Ramp.Blue, 1), trim = RMat.Of(Ramp.Concrete, 3), plinth = RMat.Of(Ramp.Concrete, 0);
            s.Shadow(w / 2 + 8, d / 2 + 8, w / 2 + 5, d / 2 + 5);
            s.Box(plinth, 0, w, 0, d, 0, 4);
            s.Box(wall, 2, w - 2, 2, d - 2, 4, top);
            s.Box(trim, 0, w, 0, d, top, top + 4); s.Box(RMat.Of(Ramp.Concrete, 1), 4, w - 4, 4, d - 4, top + 4, top + 6);
            s.Box(wall, 1, w - 1, 1, 4, top + 4, top + 8); s.Box(wall, 1, w - 1, d - 4, d - 1, top + 4, top + 8); s.Box(wall, 1, 4, 1, d - 1, top + 4, top + 8); s.Box(wall, w - 4, w - 1, 1, d - 1, top + 4, top + 8);
            s.Box(band, 1.2, w - 1.2, 1.2, d - 1.2, 4 + fh - 2.4, 4 + fh + 0.6);
            for (int fl = 0; fl < 2; fl++)
            {
                double z0 = 4 + fl * fh;
                for (double a = 20; a + 26 < w - 8; a += 48) HospitalWindow(s, true, d - 2, a, a + 26, z0 + 11, z0 + 30, City.Hash((int)a, fl, t.Seed + 419) % 3 != 0);
                for (double a = 20; a + 26 < d - 8; a += 48) HospitalWindow(s, false, w - 2, a, a + 26, z0 + 11, z0 + 30, City.Hash((int)a, fl, t.Seed + 423) % 3 != 0);
            }
            // the glass link to the main building: a low corridor along j
            double lm = w / 2;
            s.Box(RMat.Of(Ramp.Steel, 1), lm - 26, lm + 26, d, d + 48, 4, 8);
            s.Box(HospitalGlass(true), lm - 25, lm + 25, d, d + 48, 8, 30);
            foreach (double a in new[] { lm - 26, lm + 24 }) s.Box(RMat.Of(Ramp.White, 3), a, a + 2, d, d + 48, 4, 32);
            s.Box(trim, lm - 28, lm + 28, d, d + 48, 30, 34);
            // the roof: two air units and a stack
            s.Box(RMat.Of(Ramp.Steel, 1), 40, 100, 40, 90, top + 6, top + 18); s.Box(RMat.Of(Ramp.Steel, 1), w - 100, w - 40, 40, 90, top + 6, top + 18);
            s.Frustum(RMat.Of(Ramp.Concrete, 1), 'z', w / 2, 60, top + 8, 20, 6, 5, 10);
            return s.Render(true);
        }

        // ---------- the canopy over the emergency bay ----------

        static Sprite MakeErCanopy(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat trim = RMat.Of(Ramp.White, 2), edge = RMat.Of(Ramp.Orange, 1), steel = RMat.Of(Ramp.Steel, 1);
            s.Box(trim, -24, w, 0, 2.4, 24, 28); s.Box(trim, -24, w, d - 2.4, d, 24, 28);                    // the frame of a glass roof, joined to the wall of the building
            s.Box(trim, w - 2.4, w, 0, d, 24, 28); s.Box(trim, -24, -21.6, 0, d, 24, 28);
            for (double v = d / 4; v < d - 1; v += d / 4) s.Box(steel, -24, w, v - 1, v + 1, 24.5, 27);
            s.Box(edge, -24, w, d - 2.4, d, 22, 24); s.Box(edge, w - 2.4, w, 0, d, 22, 24);
            foreach (double v in new[] { 14.0, d / 2, d - 14 }) s.Frustum(steel, 'z', w - 6, v, 0, 24, 2.6, 2.6, 8);
            for (double v = 30; v < d - 20; v += 56) s.Frustum(Pal.Night ? RMat.Lamp(Pal.WarmLightDeep) : RMat.Of(Ramp.White, 3), 'z', w / 2 + 20, v, 20.4, 1.6, 4, 4, 8);
            return s.Render(true);
        }

        // ---------- the car park ----------

        static Sprite MakeHospitalCarPark(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat slab = RMat.Of(Ramp.Concrete, 3), pier = RMat.Of(Ramp.Concrete, 2), rail = RMat.Of(Ramp.Concrete, 1), band = RMat.Of(Ramp.Blue, 1);
            s.Shadow(w / 2 + 8, d / 2 + 8, w / 2 + 5, d / 2 + 5);
            s.Box(RMat.Of(Ramp.Asphalt, 1), 0, w, 0, d, 0, 2);
            double[] levels = { 3, 25, 47 };
            foreach (double z in levels)
            {
                s.Box(slab, 0, w, 0, d, z, z + 3);
                s.Box(rail, 0, w, d - 3, d, z + 3, z + 9);                                  // the parapet of the faces one sees
                s.Box(rail, w - 3, w, 0, d, z + 3, z + 9);
                s.Box(band, 0, w, d - 3.6, d, z + 9, z + 10.4);
            }
            for (double u = 6; u < w; u += (w - 12) / 3) for (double v = 6; v < d; v += (d - 12) / 3)
                s.Box(pier, u - 3, u + 3, v - 3, v + 3, 3, 50);
            s.Box(slab, 0, w, 0, d, 50, 53); s.Box(rail, 0, w, d - 3, d, 53, 57); s.Box(rail, w - 3, w, 0, d, 53, 57);
            // the cars on the levels: boxes of many colours
            Ramp[] colours = { Ramp.Red, Ramp.Blue, Ramp.White, Ramp.Slate, Ramp.Green, Ramp.Cream, Ramp.Dark, Ramp.Orange };
            for (int lv = 0; lv < 3; lv++)
                for (int k = 0; k < 6; k++)
                {
                    if (City.Hash(lv, k, 431) % 4 == 0) continue;
                    double u = 16 + k * 32, z = levels[lv] + 3;
                    s.Box(RMat.Of(colours[City.Hash(lv, k, 433) % colours.Length], 2), u, u + 15, d - 38, d - 8, z, z + 8);
                    s.Box(RMat.Of(Ramp.Glass, 1), u + 3, u + 12, d - 30, d - 16, z + 8, z + 12);
                }
            SignBoard(s, RMat.Of(Ramp.White, 3), "P", w / 2, d + 0.6, 66);
            Sprite sp = s.Render(true);
            SignText(sp, "P", w / 2, d + 0.6, 66, Pal.C(Ramp.Blue, 1));
            return sp;
        }
    }
}
