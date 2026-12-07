// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The fuel stations of the map of trade and food: the shops, the pump islands, the see-through roofs with the brand along their edge, the car wash with its turning brushes, the price
    // signs and the chargers; the cars and their drivers (FuelShow, a pure function of the time). Both brands are made up (Brands).
    static partial class WorldArt
    {
        static Brand FuelBrand(bool small) { return Brands.Find(small ? "orvane" : "kalyra"); }
        static Ramp FuelRamp(bool small) { return small ? Ramp.Blue : Ramp.Green; }

        static bool FuelItem(List<Item> items, Iso g, AnnexThing t, double seconds, AnimFrame f)
        {
            AnnexThing thing = t;
            string night = Pal.Night ? "n" : "d";
            switch (t.Kind)
            {
                case AnnexKind.FuelShop:
                    items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("fuelshop" + t.Seed + night + Loc.Lang, delegate { return MakeFuelShop(thing); }), delegate(Px q)
                    {
                        if (Pal.Night) { Iso qg = new Iso(q, g.Ox, g.Oy); LampGlow(q.G, qg.X(thing.CentreI, thing.J1), qg.Y(thing.CentreI, thing.J1, 18), thing.Seed == 0 ? 44 : 80, 70); }
                    }));
                    return true;
                case AnnexKind.PumpIsland:
                    items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite("pumps" + t.Seed + night, delegate { return MakePumpIsland(thing); }), null));
                    return true;
                case AnnexKind.FuelRoof:
                    {
                        bool small = t.Seed == 1;
                        Sprite sp = AnnexSprite("fuelroof" + t.Seed + night, delegate { return MakeFuelRoof(thing); });
                        int x = g.X(t.I0, t.J0), y = g.Y(t.I0, t.J0, 0);
                        double z = t.Height - 4;
                        items.Add(Mk(ItemKind.Prop, new Box3(t.I0, t.I1, t.J0, t.J1, 26, t.Height), x - sp.Ax, y - sp.Ay, x - sp.Ax + sp.Bmp.Width, y - sp.Ay + sp.Bmp.Height, delegate(Px q)
                        {
                            Iso qg = new Iso(q, g.Ox, g.Oy);                                    // see-through, so that the pumps and the cars stay in sight
                            Glaze(q.G, Pal.Night ? 0x303A52 : 0xF2F4F6, Pal.Night ? 60 : 52, qg.Pt(thing.I0, thing.J0, z), qg.Pt(thing.I1, thing.J0, z), qg.Pt(thing.I1, thing.J1, z), qg.Pt(thing.I0, thing.J1, z));
                            Stamp(q, sp, x, y);
                            if (Pal.Night) for (double i = thing.I0 + 2; i < thing.I1; i += 4.5) LampGlow(q.G, qg.X(i, thing.CentreJ), qg.Y(i, thing.CentreJ, 8), 46, 44);
                        }));
                        return true;
                    }
                case AnnexKind.WashBack:
                case AnnexKind.WashFront:
                    {
                        bool front = t.Kind == AnnexKind.WashFront;
                        Sprite sp = AnnexSprite("wash" + (front ? "f" : "b") + night, delegate { return MakeWashWall(thing, front); });
                        double at;
                        bool washing = FuelShow.Washing(seconds, out at);
                        items.Add(Standing(g, ItemKind.Prop, t, sp, delegate(Px q)
                        {
                            Iso qg = new Iso(q, g.Ox, g.Oy);
                            double wall = front ? thing.I0 : thing.I1;
                            double j = washing ? Math.Max(thing.J0 + 0.8, Math.Min(thing.J1 - 0.8, at)) : thing.CentreJ;
                            WashBrush(q, qg.X(wall, j), qg.Y(wall, j, 0), washing ? seconds * 5 : 0, front ? Pal.Shift(0x2A7FD0) : Pal.Shift(0x1F5F9E));
                            if (washing) for (int k = 0; k < 14; k++)
                            {
                                double drop = (seconds * 1.7 + k * 0.37) % 1.0;
                                int x = qg.X(wall + (front ? -0.1 : 0.1), j + ((k * 7) % 13 - 6) * 0.12), y = qg.Y(wall, j + ((k * 7) % 13 - 6) * 0.12, 26 - drop * 22);
                                q.P(x, y, Pal.Shift(k % 3 == 0 ? 0xF4F8FF : 0x9FD0F0));
                            }
                        }));
                        if (front)
                        {
                            // the beams across the tunnel, above the cars
                            Sprite top = AnnexSprite("washtop" + night, delegate { return MakeWashTop(); });
                            int x = g.X(CommerceSheet.WashI0, CommerceSheet.WashJ0), y = g.Y(CommerceSheet.WashI0, CommerceSheet.WashJ0, 0);
                            items.Add(Mk(ItemKind.Prop, new Box3(CommerceSheet.WashI0, CommerceSheet.WashI1, CommerceSheet.WashJ0, CommerceSheet.WashJ1, 28, 40), x - top.Ax, y - top.Ay, x - top.Ax + top.Bmp.Width, y - top.Ay + top.Bmp.Height, delegate(Px q) { Stamp(q, top, x, y); }));
                        }
                        return true;
                    }
                case AnnexKind.PriceSign:
                    items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite("price" + t.Seed + night, delegate { return MakePriceSign(thing.Seed == 1); }), delegate(Px q)
                    {
                        if (Pal.Night) { Iso qg = new Iso(q, g.Ox, g.Oy); LampGlow(q.G, qg.X(thing.CentreI, thing.CentreJ), qg.Y(thing.CentreI, thing.CentreJ, thing.Height - 20), 34, 80); }
                    }));
                    return true;
                case AnnexKind.Charger:
                    {
                        bool charging = t.Seed < 2;
                        items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite("charger" + night, delegate { return MakeCharger(); }), delegate(Px q)
                        {
                            Iso qg = new Iso(q, g.Ox, g.Oy);
                            int x = qg.X(thing.CentreI, thing.J1), y = qg.Y(thing.CentreI, thing.J1, 13);
                            q.R(x - 2, y, 3, 2, charging ? (Math.Floor(seconds * 1.5 + thing.Seed) % 2 == 0 ? 0x60FF90 : 0x2AA858) : Pal.Shift(0x60A0E0));
                        }));
                        return true;
                    }
            }
            return false;
        }

        static void FuelCars(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            foreach (FuelStation s in new[] { FuelShow.Big, FuelShow.Small })
            {
                long from, to;
                FuelShow.Range(s, seconds, out from, out to);
                for (long n = from; n <= to; n++)
                {
                    SiteCar c = FuelShow.Car(s, n, seconds);
                    if (!c.Visible) continue;
                    SiteCarItem(items, g, c, f);
                    double i, j; bool walking, seen; int heading;
                    if (!FuelShow.Driver(s, n, seconds, out i, out j, out walking, out seen, out heading) || !seen) continue;
                    AnnexMover m = new AnnexMover();
                    m.I = i; m.J = j; m.Moving = walking; m.Walked = walking ? seconds * FuelShow.Walk : 0;
                    m.Di = Math.Cos(heading * Math.PI / 4); m.Dj = Math.Sin(heading * Math.PI / 4);
                    AnnexPerson(items, g, m, City.Hash((int)(n % 100000), (int)s.Period, 6211), Casting.Anybody);
                }
            }
        }

        // the lines of the lanes, the bays of the chargers
        static void FuelMarks(Iso g, Px p)
        {
            int white = Pal.Shift(0xE8E8E0), yellow = Pal.Shift(0xE8B83A);
            foreach (FuelStation s in new[] { FuelShow.Big, FuelShow.Small })
            {
                double a = s.Far > 50 ? 53.0 : 2.0, b = s.Far > 50 ? 96.0 : 19.0;
                for (double i = a; i < b - 0.8; i += 2.2) { g.Top(i, s.EntryJ - 0.05, 0, 1.0, 0.09, white); g.Top(i, s.ExitJ - 0.05, 0, 1.0, 0.09, white); }
                for (int k = 0; k < s.Lane.Length; k++)
                {
                    if (s.What[k] == 2) continue;
                    g.Top(s.Lane[k] - 0.6, s.PumpJ + 1.2, 0, 1.2, 0.1, s.What[k] == 1 ? yellow : white);
                }
                // where one crosses to the shop
                for (double i = s.DoorI - 0.8; i < s.DoorI + 0.8; i += 0.5) g.Top(i, s.WalkJ - 0.6, 0, 0.25, 0.5, white);
            }
            for (int k = 0; k < 4; k++) g.Top(52.8 + k * 3.2, 51.8, 0, 0.09, 3.4, yellow);
        }

        // ---------- the shops ----------

        static Sprite MakeFuelShop(AnnexThing t)
        {
            bool small = t.Seed == 0;
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24, face = d - 3, side = w - 3, top = small ? 30 : 40;
            Brand brand = FuelBrand(small);
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.White, 2), band = RMat.Of(FuelRamp(small), 1), edge = RMat.Of(small ? Ramp.Orange : Ramp.Yellow, 2), dark = RMat.Of(Ramp.Dark, 1), steel = RMat.Of(Ramp.Steel, 2);
            RMat lit = Pal.Night ? RMat.Lamp(Pal.WarmLight) : RMat.Glassy(0);
            s.Shadow(w / 2 + 6, d / 2 + 6, w / 2 + 4, d / 2 + 4);
            s.Box(RMat.Of(Ramp.Stone, 1), 0, w - 1, 0, d - 1, 0, 3);
            s.Box(wall, 3, side, 3, face, 3, top);
            s.Box(band, 2, side + 1, 2, face + 1.5, top - 11, top + 2);                           // the fascia in the brand's colour
            s.Box(edge, 2, side + 1.4, 2, face + 1.9, top - 13, top - 11);
            s.Box(RMat.Of(Ramp.Concrete, 1), 7, side - 4, 7, face - 4, top + 2, top + 3);
            double dm = ((small ? CommerceSheet.KioskDoor : CommerceSheet.ShopDoor) - t.I0) * 24;
            // glass all along the front, the door in it
            s.Box(dark, 10, side - 7, face - 0.4, face + 1.0, 5, top - 15);
            for (double u = 12; u < side - 24; u += 26)
            {
                if (u + 22 > dm - 14 && u < dm + 14) continue;
                s.Box(lit, u, u + 22, face + 0.2, face + 1.6, 7, top - 17);
            }
            s.Box(steel, dm - 13, dm + 13, face, face + 1.8, 3, top - 14);
            s.Box(lit, dm - 11, dm - 1, face + 1.0, face + 2.4, 5, top - 17); s.Box(lit, dm + 1, dm + 11, face + 1.0, face + 2.4, 5, top - 17);
            s.Box(steel, dm - 16, dm + 16, face + 1, face + 9, top - 14, top - 12);                    // a small roof over the door
            // windows at the side
            for (double v = 16; v < face - 24; v += 36) { s.Box(dark, side - 0.6, side + 0.6, v - 2, v + 24, 8, top - 16); s.Box(lit, side, side + 1.2, v, v + 22, 10, top - 18); }
            if (!small)
            {
                // a rack of gas bottles and an ice box beside the door
                for (int k = 0; k < 4; k++) s.Frustum(RMat.Of(Ramp.Red, 2), 'z', 24 + k * 9, face + 5, 3, 12, 3.6, 3.6, 8);
                s.Box(RMat.Of(Ramp.Steel, 3), dm + 24, dm + 50, face + 1, face + 9, 3, 16); s.Box(RMat.Of(Ramp.Blue, 2), dm + 26, dm + 48, face + 8.6, face + 9.4, 6, 13);
                s.Box(steel, 40, 90, 30, 74, top + 3, top + 12); s.Box(steel, side - 110, side - 66, 50, 100, top + 3, top + 10);
            }
            else s.Box(steel, 24, 52, 16, 40, top + 3, top + 9);
            string text = brand.Name.ToUpperInvariant();
            Sprite sp = s.Render(true);
            SignText(sp, text, small ? w / 2 : w * 0.3, face + 1.7, top - 1, small ? 0xFFF0D0 : brand.Accent);
            if (!small) SignText(sp, Loc.T("MARKET"), w * 0.74, face + 1.7, top - 1, 0xF6F6F0);
            return sp;
        }

        // ---------- the pumps ----------

        static Sprite MakePumpIsland(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            bool diesel = t.Seed == 1, small = t.Seed == 2;
            RayScene s = new RayScene();
            Ramp main = diesel ? Ramp.Yellow : FuelRamp(small);
            RMat body = RMat.Of(Ramp.White, 3), colour = RMat.Of(main, diesel ? 1 : 2), dark = RMat.Of(Ramp.Dark, 1), steel = RMat.Of(Ramp.Steel, 2);
            s.Shadow(w / 2 + 2, d / 2 + 3, w / 2 + 1, d / 2 + 2);
            s.Box(RMat.Of(Ramp.Concrete, 2), 1, w - 1, 0, d, 0, 2.4);
            s.Box(RMat.Of(Ramp.Yellow, 1), 1, w - 1, d - 1.6, d, 0, 2.6);
            foreach (double v in new[] { 2.0, d - 5.0 }) s.Frustum(RMat.Of(Ramp.Yellow, 2), 'z', w / 2, v + 1.5, 2.4, 9, 1.6, 1.6, 8);   // posts that keep the cars off
            double h = diesel ? 24 : 20;
            foreach (double v in new[] { d * 0.30, d * 0.62 })
            {
                s.Box(body, w * 0.25, w * 0.75, v, v + 12, 2.4, h);
                s.Box(colour, w * 0.23, w * 0.77, v - 0.6, v + 12.6, h - 5, h + 2);
                s.Box(dark, w * 0.75, w * 0.78, v + 2, v + 10, h - 12, h - 7);                                   // the screen, towards the viewer's side
                s.Box(Pal.Night ? RMat.Lamp(0x90E0B0) : RMat.Of(Ramp.Green, 3), w * 0.775, w * 0.8, v + 3, v + 9, h - 11, h - 8);
                s.Box(dark, w * 0.3, w * 0.7, v + 12, v + 13.2, 8, 13);                                          // the nozzle in its holder
                s.Box(steel, w * 0.2, w * 0.24, v + 5, v + 7, 4, 15);                                              // the hose
            }
            return s.Render(true);
        }

        // the roof: posts, the band round its edge in the brand's colour, the name on the front of the band
        static Sprite MakeFuelRoof(AnnexThing t)
        {
            bool small = t.Seed == 1;
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24, top = t.Height;
            Brand brand = FuelBrand(small);
            RayScene s = new RayScene();
            RMat steel = RMat.Of(Ramp.Steel, 2), band = RMat.Of(FuelRamp(small), 1), edge = RMat.Of(small ? Ramp.Orange : Ramp.Yellow, 2);
            foreach (double u in new[] { 1.0, w - 4.0 }) foreach (double v in new[] { 1.0, d - 4.0 }) s.Box(steel, u, u + 3, v, v + 3, 0, top - 8);
            // the band along the back and left edges (thin) and along the two edges one sees (deep)
            s.Box(band, 0, w, 0, 2.4, top - 8, top - 2); s.Box(band, 0, 2.4, 0, d, top - 8, top - 2);
            s.Box(band, 0, w + 1, d - 3, d + 1, top - 10, top); s.Box(band, w - 3, w + 1, 0, d + 1, top - 10, top);
            s.Box(edge, 0, w + 1.4, d + 0.4, d + 1.4, top - 10, top - 8.4); s.Box(edge, w + 0.4, w + 1.4, 0, d + 1.4, top - 10, top - 8.4);
            for (double u = 80; u < w - 40; u += 96) s.Box(steel, u, u + 2, 0, d, top - 6, top - 4);
            for (double u = 30; u < w - 20; u += 70) s.Box(RMat.Lamp(Pal.Night ? 0xFFF4D0 : 0xE8E4D8), u, u + 14, d / 2 - 2, d / 2 + 2, top - 7, top - 6);
            string text = brand.Name.ToUpperInvariant();
            Sprite sp = s.Render(true);
            SignText(sp, text, w / 2, d + 1.2, top - 1.4, small ? 0xFFF0D0 : brand.Accent);
            return sp;
        }

        // ---------- the wash ----------

        static Sprite MakeWashWall(AnnexThing t, bool front)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat blue = RMat.Of(Ramp.Blue, 1), steel = RMat.Of(Ramp.Steel, 2), glass = Pal.Night ? RMat.Lamp(0x6A90C0) : RMat.Glassy(0);
            s.Shadow(w / 2 + 2, d / 2 + 2, w / 2 + 1, d / 2 + 1);
            if (!front)
            {
                s.Box(steel, 0, w * 0.5, 0, d, 0, 30); s.Box(blue, 0, w * 0.6, 0, d, 30, 34); s.Box(blue, 0, w * 0.6, 0, d, 0, 5);
            }
            else
            {
                s.Box(blue, w * 0.4, w, 0, d, 0, 5); s.Box(blue, w * 0.4, w, 0, d, 28, 34);
                for (double v = 0; v < d - 3; v += (d - 3) / 4) s.Box(blue, w * 0.4, w, v, v + 3, 5, 28);
                for (double v = 6; v < d - 8; v += (d - 3) / 4) s.Box(glass, w * 0.7, w * 0.75, v, v + 4, 20, 28);              // only small panes: the car shows through the gaps
            }
            return s.Render(true);
        }

        static Sprite MakeWashTop()
        {
            double w = (CommerceSheet.WashI1 - CommerceSheet.WashI0) * 24, d = (CommerceSheet.WashJ1 - CommerceSheet.WashJ0) * 24;
            RayScene s = new RayScene();
            RMat blue = RMat.Of(Ramp.Blue, 1), steel = RMat.Of(Ramp.Steel, 2);
            foreach (double v in new[] { 0.0, d / 2 - 2, d - 5 }) s.Box(blue, 0, w, v, v + 5, 32, 37);
            s.Box(steel, w / 2 - 2, w / 2 + 2, 0, d, 35, 36);
            string text = Loc.T("CAR WASH");
            SignBoard(s, RMat.Of(Ramp.Dark, 1), text, w / 2, d + 0.5, 48);
            Sprite sp = s.Render(true);
            SignText(sp, text, w / 2, d + 0.5, 48, 0xCFEFFF);
            return sp;
        }

        // a tall brush of bristles that turns (phase) beside the car
        static void WashBrush(Px p, int x, int y, double phase, int colour)
        {
            int light = Pal.Shift(0xBFE4FF), shift = (int)phase % 6;
            p.R(x - 1, y - 30, 2, 4, Pal.Shift(0x5A6270));
            for (int k = 0; k < 24; k++)
            {
                int wide = 4 + ((k + shift) % 3 == 0 ? 2 : 0);
                p.R(x - wide, y - 26 + k, wide * 2, 1, (k + shift) % 6 < 2 ? light : colour);
            }
        }

        // ---------- the sign with the prices, a charger ----------

        static Sprite MakePriceSign(bool small)
        {
            Brand brand = FuelBrand(small);
            double top = small ? 66 : 92;
            RayScene s = new RayScene();
            s.Shadow(12, 12, 14, 14);
            s.Box(RMat.Of(Ramp.Stone, 1), 3, 22, 8, 17, 0, 5);
            s.Box(RMat.Of(Ramp.Steel, 2), 7, 10, 10, 14, 5, top - 40); s.Box(RMat.Of(Ramp.Steel, 2), 16, 19, 10, 14, 5, top - 40);
            s.Box(RMat.Of(Ramp.Dark, 1), -2, 28, 8, 15, top - 40, top - 12);
            // three rows: a colour for the sort of fuel and the price in lights
            Ramp[] sort = { Ramp.Green, Ramp.Red, Ramp.Yellow };
            for (int k = 0; k < 3; k++)
            {
                double z = top - 21 - k * 8.6;
                s.Box(RMat.Of(sort[k], 2), 0, 8, 15, 15.8, z, z + 5.6);
                for (int digit = 0; digit < 3; digit++) s.Box(RMat.Lamp(0xFFD870), 11 + digit * 5.4, 15 + digit * 5.4, 15, 15.8, z + 0.6, z + 5);
            }
            string text = brand.Name.ToUpperInvariant().Split(' ')[0];
            SignBoard(s, RMat.Of(FuelRamp(small), 1), text, 13, 16, top);
            Sprite sp = s.Render(true);
            SignText(sp, text, 13, 16, top, small ? 0xFFF0D0 : brand.Accent);
            return sp;
        }

        static Sprite MakeCharger()
        {
            RayScene s = new RayScene();
            s.Shadow(6, 8, 6, 8);
            s.Box(RMat.Of(Ramp.Concrete, 2), 0, 10, 2, 14, 0, 2);
            s.Box(RMat.Of(Ramp.White, 3), 2, 8, 4, 11, 2, 18);
            s.Box(RMat.Of(Ramp.Green, 2), 1.6, 8.4, 3.6, 11.4, 18, 20);
            s.Box(RMat.Of(Ramp.Dark, 1), 3, 7, 11, 11.6, 11, 16);
            s.Box(RMat.Of(Ramp.Dark, 2), 8, 9, 6, 8, 4, 12);                  // the cable
            return s.Render(true);
        }
    }
}
