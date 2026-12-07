// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The coach terminal of the map of transport: the long hall with the offices of the companies along its platform side, the covered platform with its numbered bays, the coaches in the
    // colours of their companies with the doors and luggage holds open, passengers with their cases, the depot and its wash. Every company is made up (Brands).
    static partial class WorldArt
    {
        static Brand CoachBrand(int company) { return Brands.Find(CoachShow.Brand[((company % CoachShow.Companies) + CoachShow.Companies) % CoachShow.Companies]); }

        static bool CoachItem(List<Item> items, Iso g, AnnexThing t, double seconds, AnimFrame f)
        {
            AnnexThing thing = t;
            string night = Pal.Night ? "n" : "d";
            switch (t.Kind)
            {
                case AnnexKind.CoachTerminal:
                    items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("coachhall" + night + Loc.Lang, delegate { return MakeCoachHall(thing); }), delegate(Px q)
                    {
                        if (Pal.Night) { Iso qg = new Iso(q, g.Ox, g.Oy); for (double i = thing.I0 + 4; i < thing.I1; i += 8) LampGlow(q.G, qg.X(i, thing.J1), qg.Y(i, thing.J1, 18), 60, 56); }
                    }));
                    return true;
                case AnnexKind.CoachCanopy:
                    {
                        int x0 = g.X(t.I0, t.J1) - 4, y0 = g.Y(t.I0, t.J0, t.Height) - 4, x1 = g.X(t.I1, t.J0) + 4, y1 = g.Y(t.I1, t.J1, 30) + 4;
                        items.Add(Mk(ItemKind.Prop, new Box3(t.I0, t.I1, t.J0, t.J1, 34, t.Height + 2), x0, y0, x1, y1, delegate(Px q)
                        {
                            Iso qg = new Iso(q, g.Ox, g.Oy);
                            Glaze(q.G, Pal.Night ? 0x384668 : 0xE4F0F8, 84, qg.Pt(thing.I0, thing.J0, 40), qg.Pt(thing.I1, thing.J0, 40), qg.Pt(thing.I1, thing.J1, 37), qg.Pt(thing.I0, thing.J1, 37));
                            for (double i = thing.I0; i <= thing.I1 + 0.01; i += 1.2) qg.Line(qg.X(i, thing.J0), qg.Y(i, thing.J0, 40), qg.X(i, thing.J1), qg.Y(i, thing.J1, 37), Pal.C(Ramp.Steel, 1), 1);
                            qg.Poly(Pal.C(Ramp.Blue, 1), qg.Pt(thing.I0, thing.J1, 38), qg.Pt(thing.I1, thing.J1, 38), qg.Pt(thing.I1, thing.J1, 34), qg.Pt(thing.I0, thing.J1, 34));
                            qg.Poly(Pal.C(Ramp.Blue, 0), qg.Pt(thing.I1, thing.J0, 40), qg.Pt(thing.I1, thing.J1, 38), qg.Pt(thing.I1, thing.J1, 34), qg.Pt(thing.I1, thing.J0, 36));
                            if (Pal.Night) for (int k = 0; k < CoachShow.Bays; k++) LampGlow(q.G, qg.X(CoachShow.BayI(k), thing.J1 - 0.8), qg.Y(CoachShow.BayI(k), thing.J1 - 0.8, 24), 28, 54);
                        }));
                        return true;
                    }
                case AnnexKind.CoachPost:
                    items.Add(MovingItem(g, ItemKind.Prop, t.I0, t.I1, t.J0, t.J1, 0, 34, 12, delegate(Px q)
                    {
                        int x = g.X(thing.CentreI, thing.CentreJ), y = g.Y(thing.CentreI, thing.CentreJ, 0);
                        q.R(x - 1, y - 34, 2, 34, Pal.C(Ramp.Steel, 2)); q.R(x + 1, y - 34, 1, 34, Pal.C(Ramp.Steel, 0));
                        if (thing.Seed >= CoachShow.Bays) return;
                        string number = (thing.Seed + 1).ToString();
                        int w = PixelFont.Width(number) + 6;
                        q.R(x - w / 2 - 1, y - 28, w + 2, 11, Pal.C(Ramp.Dark, 0));
                        q.R(x - w / 2, y - 27, w, 9, Pal.C(Ramp.Yellow, 3));
                        PixelFont.Draw(q, number, x - w / 2 + 3, y - 25, 0x1B1B22);
                    }));
                    return true;
                case AnnexKind.CoachDepot:
                    items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("coachdepot" + night + Loc.Lang, delegate { return MakeCoachDepot(thing); }), null));
                    return true;
                case AnnexKind.ParkedCoach:
                    {
                        Sprite sp = CoachSprite(t.Seed, 1, -1, false);
                        CoachPicture(items, g, sp, t.CentreI, t.CentreJ, 1);
                        return true;
                    }
                case AnnexKind.ShowCar:
                    {
                        CityCar c = new CityCar();
                        bool taxi = t.Seed >= 30;
                        c.I = t.CentreI; c.J = t.CentreJ; c.Axis = taxi ? 0 : 1; c.Dir = taxi ? 1 : -1; c.Kind = taxi ? 3 : 2; c.Style = t.Seed; c.Len = AssetLights.CarLen[c.Kind] / Iso.HW;
                        items.Add(MkBox(g, ItemKind.Car, CarBox(c), delegate(Px q) { Vehicle(new Iso(q, g.Ox, g.Oy), c, f.Ms, true); }));
                        return true;
                    }
            }
            return false;
        }

        static void CoachLife(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            long from, to;
            CoachShow.Range(seconds, out from, out to);
            for (long n = from; n <= to; n++)
            {
                Coach c = CoachShow.At(n, seconds);
                if (c.Visible) CoachPicture(items, g, CoachSprite(c.Company, c.Axis, c.Dir, c.Parked), c.I, c.J, c.Axis);
                double i, j;
                if (CoachShow.Attendant(n, seconds, out i, out j))
                {
                    double ai = i, aj = j;
                    int style = City.Hash((int)(n % 100000), 11, 9710);
                    items.Add(MkAt(g, ItemKind.Walker, ai, aj, delegate(Px q) { Walker(q, Casting.Of(style, Casting.Staff), g.X(ai, aj), g.Y(ai, aj, 0), -1, 0, 0, PoseKind.Stand); }));
                }
                for (int boards = 0; boards < 2; boards++)
                    for (int k = 0; k < (boards == 1 ? CoachShow.Boarding : CoachShow.Getting); k++)
                    {
                        double di, dj, walked; bool bag;
                        if (!CoachShow.Passenger(n, k, boards == 1, seconds, out i, out j, out di, out dj, out walked, out bag)) continue;
                        AnnexMover m = new AnnexMover();
                        m.I = i; m.J = j; m.Di = di; m.Dj = dj; m.Walked = walked; m.Moving = true;
                        int style = City.Hash((int)(n % 100000), k * 2 + boards, 9711);
                        AnnexPerson(items, g, m, style, Casting.Anybody);
                        if (!bag) continue;
                        // a case pulled along behind
                        double ci = i - di * 0.28 + (di == 0 ? 0.16 : 0), cj = j - dj * 0.28 + (dj == 0 ? 0.16 : 0);
                        Ramp colour = new[] { Ramp.Red, Ramp.Blue, Ramp.Dark, Ramp.Green }[style % 4];
                        items.Add(MkAt(g, ItemKind.Walker, ci, cj, delegate(Px q)
                        {
                            int x = g.X(ci, cj), y = g.Y(ci, cj, 0);
                            q.R(x - 3, y - 8, 6, 7, Pal.C(colour, 1)); q.R(x - 3, y - 8, 6, 1, Pal.C(colour, 3)); q.R(x - 2, y - 11, 1, 3, Pal.C(Ramp.Dark, 2)); q.R(x + 1, y - 11, 1, 3, Pal.C(Ramp.Dark, 2));
                            q.P(x - 2, y - 1, 0x14141C); q.P(x + 2, y - 1, 0x14141C);
                        }));
                    }
            }
        }

        // ---------- the coaches ----------

        static Sprite CoachSprite(int company, int axis, int dir, bool open)
        {
            int c = ((company % CoachShow.Companies) + CoachShow.Companies) % CoachShow.Companies;
            string key = "coach" + c + axis + (dir > 0 ? "+" : "-") + (open ? "o" : "c") + (Pal.Night ? "n" : "d");
            return AnnexSprite(key, delegate { return MakeCoach(c, axis, dir, open); });
        }

        static void CoachPicture(List<Item> items, Iso g, Sprite sp, double i, double j, int axis)
        {
            double half = CoachShow.Long / 2, side = 8.5 / 24.0;
            double i0 = i - (axis == 0 ? half : side), i1 = i + (axis == 0 ? half : side), j0 = j - (axis == 0 ? side : half), j1 = j + (axis == 0 ? side : half);
            int x = g.X(i0, j0), y = g.Y(i0, j0, 0);
            items.Add(Mk(ItemKind.Car, new Box3(i0, i1, j0, j1, 0, 32), x - sp.Ax, y - sp.Ay, x - sp.Ax + sp.Bmp.Width, y - sp.Ay + sp.Bmp.Height, delegate(Px q) { Stamp(q, sp, x, y); }));
        }

        // a tall coach: wheels, a body in the company's colour, a long band of dark windows, a white roof, a windscreen at the nose; the door and the open luggage hold on the side one sees
        static Sprite MakeCoach(int company, int axis, int dir, bool open)
        {
            Brand brand = CoachBrand(company);
            double len = CoachShow.Long * 24, wide = 17;
            RayScene s = new RayScene();
            Ramp main = new[] { Ramp.Sea, Ramp.Red, Ramp.White, Ramp.Green }[company], stripe = new[] { Ramp.White, Ramp.Yellow, Ramp.Orange, Ramp.White }[company];
            RMat body = RMat.Of(main, main == Ramp.White ? 2 : 1), band = RMat.Of(stripe, 2), dark = RMat.Of(Ramp.Dark, 0), glass = RMat.Glassy(1), roof = RMat.Of(Ramp.White, 3), tyre = RMat.Of(Ramp.Dark, 0), hub = RMat.Of(Ramp.Steel, 3);
            // a box given along the coach (f from the back to the nose) and across it (a from the side one does not see to the side one does)
            Action<RMat, double, double, double, double, double, double> put = delegate(RMat m, double f0, double f1, double a0, double a1, double z0, double z1)
            {
                if (dir < 0) { double t0 = len - f1, t1 = len - f0; f0 = t0; f1 = t1; }
                if (axis == 0) s.Box(m, f0, f1, a0, a1, z0, z1); else s.Box(m, a0, a1, f0, f1, z0, z1);
            };
            s.Shadow(axis == 0 ? len / 2 + 2 : wide / 2 + 3, axis == 0 ? wide / 2 + 3 : len / 2 + 2, axis == 0 ? len / 2 + 1 : wide / 2 + 2, axis == 0 ? wide / 2 + 2 : len / 2 + 1);
            foreach (double along in new[] { 14.0, 24.0, len - 15 })
                foreach (double across in new[] { 0.2, wide - 2.4 })
                {
                    double at = dir < 0 ? len - along : along;
                    if (axis == 0) { s.Frustum(tyre, 'v', at, 4.2, across, 2.4, 4.2, 4.2, 10); s.Frustum(hub, 'v', at, 4.2, across + (across > 5 ? 2.4 : -0.3), 0.3, 1.6, 1.6, 8); }
                    else { s.Frustum(tyre, 'u', at, 4.2, across, 2.4, 4.2, 4.2, 10); s.Frustum(hub, 'u', at, 4.2, across + (across > 5 ? 2.4 : -0.3), 0.3, 1.6, 1.6, 8); }
                }
            put(body, 0, len, 1, wide - 1, 5, 17);
            put(band, 0, len, 0.7, wide - 0.7, 12.4, 14.4);
            put(dark, 1.5, len - 1, 0.8, wide - 0.8, 17, 26);                          // the window band
            for (double at = 5; at < len - 14; at += 9.5) put(glass, at, at + 7.6, 0.5, wide - 0.5, 18.4, 24.8);
            put(body, 0, 3, 0.8, wide - 0.8, 17, 26);
            put(roof, 0, len - 2, 1, wide - 1, 26, 29);
            put(RMat.Of(Ramp.Concrete, 2), 14, len - 26, 4, wide - 4, 29, 31);          // the cooling on the roof
            put(glass, len - 1.2, len + 0.6, 2, wide - 2, 13, 26);                      // the windscreen
            put(body, len - 1.6, len, 1, wide - 1, 26, 28);
            put(RMat.Lamp(0xFFF2C0), len - 0.4, len + 0.8, 2.4, 5, 7, 9.4); put(RMat.Lamp(0xFFF2C0), len - 0.4, len + 0.8, wide - 5, wide - 2.4, 7, 9.4);
            put(RMat.Lamp(0xE04038), -0.8, 0.4, 2.4, 4.4, 8, 12); put(RMat.Lamp(0xE04038), -0.8, 0.4, wide - 4.4, wide - 2.4, 8, 12);
            // the door near the nose, on the side one sees
            put(dark, len - 14, len - 6, wide - 1.4, wide - 0.4, 6, 25);
            if (open) put(RMat.Lamp(0xF2E0A8), len - 13, len - 7, wide - 1.0, wide - 0.2, 7, 24);
            else put(glass, len - 13, len - 7, wide - 1.0, wide - 0.2, 10, 24);
            put(RMat.Of(Ramp.Dark, 1), len - 1, len + 2.2, wide - 1, wide + 1.6, 17, 22);          // the mirrors
            if (open)
            {
                // the hold stands open, its flap raised, cases inside
                put(dark, 30, 56, wide - 1.4, wide - 0.6, 5, 11.6);
                put(body, 30, 56, wide - 0.6, wide + 4.4, 11.4, 12.6);
                put(RMat.Of(Ramp.Red, 2), 33, 39, wide - 1.0, wide - 0.2, 5.4, 10);
                put(RMat.Of(Ramp.Blue, 2), 41, 46, wide - 1.0, wide - 0.2, 5.4, 9);
                put(RMat.Of(Ramp.Sand, 2), 48, 53, wide - 1.0, wide - 0.2, 5.4, 10.4);
            }
            Sprite sp = s.Render(true);
            string name = brand.Name.ToUpperInvariant();
            double text = PixelFont.Width(name), mid = len / 2 - 4;
            if (axis == 0) FaceText(sp, name, mid - text / 2, wide - 0.4, open ? 17 : 11, main == Ramp.White ? 0x14424C : 0xF8F4E0, 1, false);
            else FaceText(sp, name, wide - 0.4, mid + text / 2, open ? 17 : 11, main == Ramp.White ? 0x14424C : 0xF8F4E0, 1, true);
            return sp;
        }

        // ---------- the buildings ----------

        static Sprite MakeCoachHall(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24, face = d - 4, top = 54;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.Concrete, 3), trim = RMat.Of(Ramp.White, 3), base_ = RMat.Of(Ramp.Stone, 1), dark = RMat.Of(Ramp.Dark, 1), steel = RMat.Of(Ramp.Steel, 2), blue = RMat.Of(Ramp.Blue, 1);
            RMat lit = Pal.Night ? RMat.Lamp(Pal.WarmLight) : RMat.Glassy(0), roof = RMat.Of(Ramp.Slate, 2);
            s.Shadow(w / 2 + 8, d / 2 + 8, w / 2 + 6, d / 2 + 6);
            s.Box(base_, 0, w, 0, d - 2, 0, 4);
            s.Box(wall, 3, w - 3, 3, face, 4, top);
            s.Box(blue, 1, w - 1, 1, face + 2, top, top + 7);                          // the eaves
            s.Box(trim, 1, w - 1, 1, face + 2.4, top + 7, top + 9);
            s.Box(roof, 8, w - 8, 8, face - 6, top + 9, top + 13);
            for (double u = 40; u < w - 60; u += 70) { s.Box(trim, u, u + 40, 30, face - 34, top + 13, top + 18); s.Box(lit, u + 3, u + 37, 33, face - 37, top + 18, top + 20); }       // skylights
            // the platform side: for each door a glass door, between them the four offices with their lit windows and coloured boards
            foreach (double door in TransportSheet.CoachDoorI)
            {
                double c = (door - t.I0) * 24;
                s.Box(steel, c - 15, c + 15, face - 0.4, face + 1.6, 4, 34);
                s.Box(lit, c - 13, c - 1, face + 0.8, face + 2.6, 5, 31); s.Box(lit, c + 1, c + 13, face + 0.8, face + 2.6, 5, 31);
                s.Box(blue, c - 17, c + 17, face - 0.4, face + 2.4, 34, 37);
            }
            for (int k = 0; k < CoachShow.Companies; k++)
            {
                double c = ((TransportSheet.CoachDoorI[k] + TransportSheet.CoachDoorI[k + 1]) / 2 - t.I0) * 24;
                Ramp colour = new[] { Ramp.Sea, Ramp.Red, Ramp.Orange, Ramp.Green }[k];
                s.Box(dark, c - 38, c + 38, face - 0.4, face + 1.0, 9, 32);
                for (double u = c - 36; u < c + 20; u += 25) s.Box(lit, u, u + 22, face + 0.2, face + 1.8, 11, 30);
                s.Box(RMat.Of(colour, 1), c - 40, c + 40, face - 0.4, face + 3.4, 35, 47);
                s.Box(RMat.Of(colour, 2), c - 38, c + 38, face + 1, face + 9, 31, 33);
            }
            // the east end: the way in from the street, a clock and the great sign on the roof
            s.Box(steel, w - 4.4, w - 2.0, d / 2 - 30, d / 2 + 30, 4, 40);
            s.Box(lit, w - 3.4, w - 1.2, d / 2 - 27, d / 2 - 2, 5, 37); s.Box(lit, w - 3.4, w - 1.2, d / 2 + 2, d / 2 + 27, 5, 37);
            s.Box(blue, w - 6, w + 8, d / 2 - 36, d / 2 + 36, 40, 45);
            for (double v = 14; v < face - 20; v += 28) { if (Math.Abs(v + 10 - d / 2) < 45) continue; s.Box(lit, w - 3.4, w - 1.8, v, v + 20, 12, 36); }
            string sign = Loc.T("COACH TERMINAL");
            double half = PixelFont.Width(sign) + 6, mid = w / 2;
            foreach (double u in new[] { mid - half + 4, mid + half - 8 }) s.Box(steel, u, u + 4, face - 12, face - 8, top + 9, top + 14);
            s.Box(RMat.Of(Ramp.Blue, 0), mid - half, mid + half, face - 12, face - 8, top + 13, top + 25);
            Sprite sp = s.Render(true);
            FaceText(sp, sign, mid - PixelFont.Width(sign) + 1, face - 7.8, top + 23, 0xFFE890, 2, false);
            for (int k = 0; k < CoachShow.Companies; k++)
            {
                Brand b = CoachBrand(k);
                double c = ((TransportSheet.CoachDoorI[k] + TransportSheet.CoachDoorI[k + 1]) / 2 - t.I0) * 24;
                string name = b.Name.ToUpperInvariant();
                SignText(sp, name, c, face + 3.4, 45, 0xFFF8E0);
            }
            return sp;
        }

        static Sprite MakeCoachDepot(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24, face = d - 4, top = 46;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.Steel, 2), rib = RMat.Of(Ramp.Steel, 1), base_ = RMat.Of(Ramp.Concrete, 1), dark = RMat.Of(Ramp.Dark, 0), door = RMat.Of(Ramp.Blue, 1), yellow = RMat.Of(Ramp.Yellow, 2);
            s.Shadow(w / 2 + 8, d / 2 + 8, w / 2 + 6, d / 2 + 6);
            s.Box(base_, 0, w, 0, d - 2, 0, 3);
            s.Box(wall, 3, w - 3, 3, face, 3, top);
            for (double u = 6; u < w - 6; u += 12) s.Box(rib, u, u + 2, face, face + 0.8, 3, top);
            s.Box(RMat.Of(Ramp.Slate, 1), 0, w, 0, face + 2, top, top + 5);
            s.Box(RMat.Of(Ramp.Slate, 2), 14, w - 14, 18, face - 20, top + 5, top + 12);
            // two great doors, one raised half way on a coach inside, and the wash with its brushes
            for (int k = 0; k < 2; k++)
            {
                double u = 18 + k * 82;
                s.Box(yellow, u - 4, u + 70, face - 0.4, face + 1.4, 3, 38);
                s.Box(dark, u, u + 66, face + 0.4, face + 2.0, 3, 34);
                s.Box(door, u, u + 66, face + 1.2, face + 3.0, k == 0 ? 22 : 3, 34);
                for (double z = (k == 0 ? 25 : 6); z < 33; z += 4) s.Box(RMat.Of(Ramp.Blue, 0), u, u + 66, face + 2.6, face + 3.2, z, z + 1);
                if (k == 0) { s.Box(RMat.Of(Ramp.Red, 1), u + 14, u + 52, face + 0.8, face + 2.4, 5, 20); s.Box(RMat.Glassy(1), u + 18, u + 48, face + 1.6, face + 2.8, 13, 19); }
            }
            double wash = w - 56;
            s.Box(dark, wash, wash + 46, face + 0.2, face + 1.8, 3, 36);
            foreach (double u in new[] { wash + 6, wash + 34 }) { s.Frustum(RMat.Of(Ramp.Blue, 2), 'z', u + 3, face + 5, 4, 28, 5, 5, 10); s.Frustum(RMat.Of(Ramp.Steel, 3), 'z', u + 3, face + 5, 32, 4, 1.2, 1.2, 6); }
            string text = Loc.T("DEPOT");
            SignBoard(s, RMat.Of(Ramp.Dark, 1), text, w / 2 - 20, face + 3.4, 45);
            Sprite sp = s.Render(true);
            SignText(sp, text, w / 2 - 20, face + 3.4, 45, 0xFFE890);
            return sp;
        }

        // the lines of the bays and of the lane where coaches turn
        static void CoachMarks(Iso g, Px p)
        {
            int white = Pal.Shift(0xE8E8E0), yellow = Pal.Shift(0xE8B83A);
            for (int k = 0; k <= CoachShow.Bays; k++)
            {
                double i = CoachShow.BayI(0) - CoachShow.BayWide / 2 + k * CoachShow.BayWide;
                g.Top(i - 0.05, TransportSheet.PlatformJ1 + 0.2, 0, 0.1, 4.0, white);
            }
            for (int k = 0; k < CoachShow.Bays; k++)
            {
                double i = CoachShow.BayI(k);
                g.Top(i - 0.7, TransportSheet.PlatformJ1 + 0.1, 0, 1.4, 0.14, yellow);                // where the nose stops
                g.Top(i + 0.55, TransportSheet.PlatformJ1 + 0.4, 0, 0.35, 0.5, Pal.Shift(0xB8BEC8));       // a step down to the door
            }
            g.Top(1.0, TransportSheet.PlatformJ1 - 0.04, 0, 28.8, 0.12, yellow);
            for (double i = 1.5; i < 62; i += 2.4)
            {
                if (i > 28.5 && i < 35) continue;
                g.Top(i, CoachShow.LaneJ - 1.4, 0, 1.1, 0.09, white); g.Top(i, CoachShow.LaneJ + 1.2, 0, 1.1, 0.09, white);
            }
            for (int k = 0; k <= 4; k++) g.Top(38.5 + k * 3.0 - 0.05, 56.0, 0, 0.09, 4.0, white);
        }
    }
}
