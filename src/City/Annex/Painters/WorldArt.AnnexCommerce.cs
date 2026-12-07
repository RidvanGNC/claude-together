// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The map of trade and food, the shopping street: a brick barber's shop with a striped awning and a pole that turns, and a car gallery with a glass front, a canopy and a tall sign,
    // its forecourt full of cars for sale. Every name is made up (Brands); nothing copies a real shop.
    static partial class WorldArt
    {
        static void CommerceItems(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            CommerceSheet sheet = (CommerceSheet)annexSheet;
            string night = Pal.Night ? "n" : "d";
            foreach (AnnexThing t in sheet.Things)
            {
                AnnexThing thing = t;
                switch (t.Kind)
                {
                    case AnnexKind.Barber:
                        items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("barber" + night, delegate { return MakeBarberBody(thing); }), delegate(Px q)
                        {
                            if (Pal.Night) { Iso qg = new Iso(q, g.Ox, g.Oy); LampGlow(q.G, qg.X(thing.CentreI, thing.J1), qg.Y(thing.CentreI, thing.J1, 18), 46, 80); }
                        }));
                        break;
                    case AnnexKind.BarberPole:
                        {
                            double phase = CommerceShow.Pole(seconds);
                            items.Add(MovingItem(g, ItemKind.Prop, t.I0, t.I1, t.J0, t.J1, 0, 40, 14, delegate(Px q) { BarberPole(q, g.X(thing.CentreI, thing.CentreJ), g.Y(thing.CentreI, thing.CentreJ, 0), phase); }));
                            break;
                        }
                    case AnnexKind.Gallery:
                        items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("gallery" + night, delegate { return MakeGalleryBody(thing); }), delegate(Px q)
                        {
                            Iso qg = new Iso(q, g.Ox, g.Oy);
                            double jf = thing.J1 - 4.0 / 24, jb = thing.J0 + 14.0 / 24, ie = thing.I1 - 4.0 / 24, ib = thing.I0 + 14.0 / 24;
                            int tone = Pal.Night ? 0x2A4468 : 0xCFE4F4, alpha = Pal.Night ? 56 : 52;
                            Glaze(q.G, tone, alpha, qg.Pt(ib, jf, 5), qg.Pt(ie, jf, 5), qg.Pt(ie, jf, 61), qg.Pt(ib, jf, 61));       // the glass front
                            Glaze(q.G, tone, alpha, qg.Pt(ie, jb, 5), qg.Pt(ie, jf, 5), qg.Pt(ie, jf, 61), qg.Pt(ie, jb, 61));       // and the glass side
                            if (Pal.Night) LampGlow(q.G, qg.X(thing.CentreI, thing.J1), qg.Y(thing.CentreI, thing.J1, 24), 120, 70);
                        }));
                        break;
                    case AnnexKind.Pylon:
                        items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite("pylon" + night, delegate { return MakePylon(); }), null));
                        break;
                    case AnnexKind.ShowCar:
                        {
                            CityCar c = new CityCar();
                            c.I = t.CentreI; c.J = t.CentreJ; c.Axis = 1; c.Dir = t.Seed % 2 == 0 ? 1 : -1; c.Kind = new[] { 0, 7, 8, 9, 1, 10 }[t.Seed % 6]; c.Style = t.Seed * 7 + 3; c.Len = AssetLights.CarLen[c.Kind] / Iso.HW;
                            items.Add(MkBox(g, ItemKind.Car, CarBox(c), delegate(Px q) { Vehicle(new Iso(q, g.Ox, g.Oy), c, f.Ms, true); }));
                            break;
                        }
                    case AnnexKind.Tree: case AnnexKind.Bench: case AnnexKind.Lamp: case AnnexKind.FlowerBed: case AnnexKind.Fountain: case AnnexKind.Cafe: SquareThing(items, g, t, seconds, f); break;
                    default: CommerceMore(items, g, t, seconds, f); break;
                }
            }
            for (int k = 0; k < CommerceShow.RoadCars; k++) SiteCarItem(items, g, CommerceShow.RoadCar(k, seconds), f);
            CommerceLife(items, g, seconds, f);
            AnnexWalkersOf(items, g, seconds, sheet.Walkers);
        }

        // later phases of the map paint their things here
        static void CommerceMore(List<Item> items, Iso g, AnnexThing t, double seconds, AnimFrame f)
        {
            if (FoodItem(items, g, t, seconds, f)) return;
            if (DriveItem(items, g, t, seconds, f)) return;
            if (FuelItem(items, g, t, seconds, f)) return;
            if (TowerItem(items, g, t, seconds, f)) return;
        }

        // what moves besides the road cars and the walkers
        static void CommerceLife(List<Item> items, Iso g, double seconds, AnimFrame f) { DriveCars(items, g, seconds, f); FuelCars(items, g, seconds, f); }

        // ---------- the pole ----------

        // a glass cylinder with red, white and blue stripes that wind round and seem to climb, between two brass caps
        static void BarberPole(Px p, int cx, int y0, double phase)
        {
            int shift = (int)(phase * 12) % 12;
            int[] stripe = { Pal.Shift(0xC8283A), Pal.Shift(0xF4F4EE), Pal.Shift(0x2A4CA0) };
            int[] shade = { Pal.Shift(0x8E1B29), Pal.Shift(0xC8C8C2), Pal.Shift(0x1C3470) };
            p.R(cx - 4, y0 - 3, 8, 3, Pal.Shift(0x8A6A2A)); p.R(cx - 3, y0 - 4, 6, 1, Pal.Shift(0xC8A24A));        // the foot, brass
            for (int y = 4; y < 30; y++)
                for (int x = -3; x <= 2; x++)
                {
                    int s = (((y + x + shift) % 12) + 12) % 12;
                    int c = s < 4 ? 0 : (s < 8 ? 1 : 2);
                    p.P(cx + x, y0 - y, x >= 1 ? shade[c] : stripe[c]);
                }
            p.R(cx - 4, y0 - 32, 8, 2, Pal.Shift(0x8A6A2A)); p.R(cx - 3, y0 - 33, 6, 1, Pal.Shift(0xC8A24A));        // the cap
            p.R(cx - 2, y0 - 36, 4, 3, Pal.Shift(0xD8B450)); p.P(cx - 1, y0 - 37, Pal.Shift(0xE8CC7A));              // a small ball on it
            if (Pal.Night) LampGlow(p.G, cx, y0 - 18, 16, 60);
        }

        // ---------- a little car for the sprites (the showroom): a body, a cabin, four wheels ----------

        static void MiniCar(RayScene s, double u, double v, double z, bool alongU, Ramp ramp, int tone)
        {
            RMat body = RMat.Of(ramp, tone), cab = RMat.Of(ramp, tone > 1 ? tone - 1 : tone), glass = RMat.Glassy(0), tyre = RMat.Of(Ramp.Dark, 0);
            double l = 17, w = 7.4;                                                 // half length and half width
            double a0 = alongU ? u - l : u - w, a1 = alongU ? u + l : u + w, b0 = alongU ? v - w : v - l, b1 = alongU ? v + w : v + l;
            s.Box(body, a0, a1, b0, b1, z + 3, z + 8.5);
            if (alongU) { s.Box(glass, u - 8, u + 8, v - w + 0.8, v + w - 0.8, z + 8.5, z + 14); s.Box(cab, u - 8.5, u + 8.5, v - w + 1, v + w - 1, z + 14, z + 15); }
            else { s.Box(glass, u - w + 0.8, u + w - 0.8, v - 8, v + 8, z + 8.5, z + 14); s.Box(cab, u - w + 1, u + w - 1, v - 8.5, v + 8.5, z + 14, z + 15); }
            foreach (double along in new[] { -10.5, 10.5 })
                foreach (double side in new[] { -w + 0.5, w - 0.5 })
                {
                    if (alongU) s.Frustum(tyre, 'v', u + along, z + 3.2, v + side - 1.0, 2.0, 3.2, 3.2, 8);
                    else s.Frustum(tyre, 'u', v + along, z + 3.2, u + side - 1.0, 2.0, 3.2, 3.2, 8);
                }
        }

        // ---------- the barber's shop ----------

        static Sprite MakeBarberBody(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24, top = 72, face = d - 4;
            Brand brand = Brands.Find("valtessa");
            RayScene s = new RayScene();
            RMat brick = RMat.Of(Ramp.Brick, 2), brickShade = RMat.Of(Ramp.Brick, 1), trim = RMat.Of(Ramp.Cream, 3), plinth = RMat.Of(Ramp.Stone, 1), dark = RMat.Of(Ramp.Dark, 1), steel = RMat.Of(Ramp.Steel, 1);
            RMat lit = Pal.Night ? RMat.Lamp(Pal.WarmLightDeep) : RMat.Glassy(0);
            s.Shadow(w / 2 + 8, d / 2 + 8, w / 2 + 6, d / 2 + 6);
            s.Box(plinth, 0, w, 0, d - 2, 0, 4);
            s.Box(brick, 4, w - 4, 4, face, 4, top);
            s.Box(trim, 2, w - 2, 2, face + 2, top, top + 4);                                     // the cornice
            s.Box(brickShade, 6, w - 6, 6, face - 2, top + 4, top + 12);                           // a low parapet round the flat roof
            s.Box(RMat.Of(Ramp.Concrete, 1), 8, w - 8, 8, face - 4, top + 4, top + 7);
            double dm = (CommerceSheet.BarberDoor - t.I0) * 24;
            // the shop windows: two big ones with a plank below and a dark frame
            foreach (double u0 in new[] { 16.0, dm + 24 })
            {
                double u1 = u0 + (u0 < dm ? dm - 24 - 16 : w - 16 - (dm + 24));
                s.Box(trim, u0 - 3, u1 + 3, face - 0.4, face + 1.4, 12, 14);
                s.Box(dark, u0 - 2, u1 + 2, face - 0.4, face + 1.2, 14, 52);
                s.Box(lit, u0, u1, face + 0.4, face + 1.8, 16, 50);
                s.Box(steel, (u0 + u1) / 2 - 0.7, (u0 + u1) / 2 + 0.7, face + 1.2, face + 2.2, 16, 50);
                s.Box(trim, u0 - 3, u1 + 3, face - 0.4, face + 2.0, 50, 53);
                s.Box(RMat.Of(Ramp.Stone, 2), u0 - 2, u1 + 2, face - 0.4, face + 1.6, 4, 12);
            }
            // the door with a glass pane and a brass handle
            s.Box(trim, dm - 15, dm + 15, face - 0.5, face + 2.2, 4, 56);
            s.Box(dark, dm - 12, dm + 12, face - 0.4, face + 1.6, 4, 52);
            s.Box(lit, dm - 10, dm + 10, face + 0.6, face + 2.0, 20, 50);
            s.Box(RMat.Of(Ramp.Yellow, 1), dm + 7, dm + 8.4, face + 1.6, face + 3.0, 26, 34);
            s.Box(RMat.Of(Ramp.Stone, 2), dm - 18, dm + 18, face, face + 6, 4, 6);                 // the step
            // the awning: red and white stripes, a scalloped front
            for (int k = 0; k * 10 < w - 8; k++)
            {
                double a = 4 + k * 10, b = Math.Min(w - 4, a + 10);
                RMat m = RMat.Of(k % 2 == 0 ? Ramp.Red : Ramp.White, k % 2 == 0 ? 1 : 3);
                s.Hull(m, a, face + 0.5, 58, b, face + 0.5, 58, a, face + 24, 50, b, face + 24, 50, a, face + 0.5, 59.5, b, face + 0.5, 59.5);
                s.Box(m, a, b, face + 24, face + 25.4, 44, 50.6);
            }
            // the sign over the awning, a lamp over it at night; a window on the +i side too
            string text = brand.Name.ToUpperInvariant() + " " + Loc.T("BARBER");
            SignBoard(s, RMat.Of(Ramp.Dark, 1), text, w / 2, face + 3.0, 70);
            foreach (double v0 in new[] { 30.0, 80.0, 130.0 })
            {
                double v1 = v0 + 34;
                s.Box(trim, w - 5.4, w - 3.4, v0 - 3, v1 + 3, 18, 56); s.Box(dark, w - 5.6, w - 3.8, v0 - 1.4, v1 + 1.4, 20, 54); s.Box(lit, w - 4.6, w - 3.0, v0, v1, 22, 52);
            }
            s.Box(RMat.Of(Ramp.Steel, 1), w * 0.3, w * 0.3 + 30, 40, 70, top + 7, top + 22);       // a roof unit
            s.Frustum(RMat.Of(Ramp.Dark, 1), 'z', w * 0.7, 60, top + 7, 14, 4, 4, 8);               // and a chimney
            Sprite sp = s.Render(true);
            SignText(sp, text, w / 2, face + 3.0, 70, brand.Accent);
            return sp;
        }

        // ---------- the car gallery ----------

        static Sprite MakeGalleryBody(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24, roof = 66, face = d - 4;
            Brand brand = Brands.Find("dorvane");
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.Concrete, 3), wallShade = RMat.Of(Ramp.Concrete, 2), floor = RMat.Of(Ramp.Stone, 3), steel = RMat.Of(Ramp.Steel, 2), dark = RMat.Of(Ramp.Dark, 1);
            RMat mainCol = RMat.Of(Ramp.Blue, 0), accent = RMat.Of(Ramp.Steel, 3);
            RMat lamp = RMat.Lamp(Pal.WarmLight);
            s.Shadow(w / 2 + 10, d / 2 + 10, w / 2 + 8, d / 2 + 8);
            s.Box(RMat.Of(Ramp.Stone, 1), 0, w, 0, d - 2, 0, 4);
            s.Box(floor, 6, w - 6, 6, face, 4, 5.4);                                               // the polished floor inside
            s.Box(wall, 4, w - 4, 4, 14, 5, roof);                                                 // the back wall
            s.Box(wallShade, 4, 14, 14, face, 5, roof);                                            // the west wall
            // the posts of the glass front and of the glass side, every 66 pixels, and the beam along the top
            for (double u = 14; u <= w - 4; u += 66) s.Box(steel, u, u + 6, face - 8, face, 5, roof - 2);
            for (double v = 14; v < face - 6; v += 56) s.Box(steel, w - 14, w - 4, v, v + 6, 5, roof - 2);
            s.Box(steel, 4, w - 4, face - 8, face, roof - 8, roof - 2); s.Box(steel, w - 14, w - 4, 14, face, roof - 8, roof - 2);
            s.Box(steel, 4, w - 4, face - 8, face, 5, 8);
            // the roof, a canopy that reaches out over the forecourt, with the name along its edge
            s.Box(RMat.Of(Ramp.Concrete, 1), 0, w, 0, face, roof - 2, roof + 4);
            s.Box(mainCol, -2, w + 2, face, face + 30, roof - 10, roof + 4);
            s.Box(accent, -2, w + 2, face + 29, face + 31, roof - 10, roof + 4);
            s.Box(accent, -2, w + 2, face, face + 31, roof - 10, roof - 8.6);
            s.Box(RMat.Of(Ramp.Steel, 1), 30, 90, 30, 80, roof + 4, roof + 14); s.Box(RMat.Of(Ramp.Steel, 1), w - 100, w - 40, 40, 90, roof + 4, roof + 14);
            // lamps under the roof (they shine at night)
            for (double u = 40; u < w - 20; u += 90) for (double v = 40; v < face - 20; v += 80) s.Box(lamp, u, u + 18, v, v + 4, roof - 5, roof - 3);
            // the cars inside, near the front where one sees them through the glass: a row on the left, one on the right, and the one on the turntable
            double tm = (GalleryDoorU(t)), tv = d - 104;
            s.Frustum(RMat.Of(Ramp.Steel, 1), 'z', tm, tv, 5.4, 3.0, 34, 34, 20);                  // the turntable, a low round plate
            s.Frustum(RMat.Of(Ramp.Slate, 1), 'z', tm, tv, 8.4, 0.8, 31, 31, 20);
            MiniCar(s, tm, tv, 9.0, false, Ramp.Red, 2);
            MiniCar(s, 90, d - 56, 5.4, true, Ramp.Blue, 2); MiniCar(s, 160, d - 100, 5.4, true, Ramp.Cream, 3);
            MiniCar(s, w - 120, d - 70, 5.4, true, Ramp.Green, 2); MiniCar(s, w - 70, d - 130, 5.4, false, Ramp.Orange, 2);
            // a small desk and a plant at the back for the look of it
            s.Box(RMat.Of(Ramp.Wood, 2), w - 80, w - 24, 20, 38, 5.4, 22); s.Box(dark, w - 70, w - 60, 22, 24, 22, 30);
            Sprite sp = s.Render(true);
            string text = brand.Name.ToUpperInvariant();
            SignText(sp, text, w / 2, face + 31.2, roof + 2, brand.Accent);
            return sp;
        }

        static double GalleryDoorU(AnnexThing t) { return (CommerceSheet.GalleryDoor - t.I0) * 24; }

        // a tall sign beside the forecourt
        static Sprite MakePylon()
        {
            Brand brand = Brands.Find("dorvane");
            RayScene s = new RayScene();
            s.Shadow(10, 10, 12, 12);
            s.Box(RMat.Of(Ramp.Stone, 1), 4, 16, 4, 16, 0, 6);
            s.Box(RMat.Of(Ramp.Steel, 2), 8.5, 11.5, 8.5, 11.5, 6, 66);
            string text = brand.Name.ToUpperInvariant();
            SignBoard(s, RMat.Of(Ramp.Blue, 0), text, 10, 18, 84);
            Sprite sp = s.Render(true);
            SignText(sp, text, 10, 18, 84, brand.Accent);
            return sp;
        }
    }
}
