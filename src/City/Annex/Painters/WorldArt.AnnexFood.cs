// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The street of food: three restaurants (a dark hall with a gold sign, a timber sushi house with lanterns, a whitewashed lokanta with a red awning), five street stalls with their vendors
    // (the döner spit turns, grills smoke, the chestnut pot steams) and the lokanta's tables under a sunshade. Every name is made up (Brands).
    static partial class WorldArt
    {
        static bool FoodItem(List<Item> items, Iso g, AnnexThing t, double seconds, AnimFrame f)
        {
            string night = Pal.Night ? "n" : "d";
            AnnexThing thing = t;
            switch (t.Kind)
            {
                case AnnexKind.Restaurant:
                    {
                        int k = t.Seed;
                        items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("restaurant" + k + night, delegate { return MakeRestaurantBody(thing); }), delegate(Px q)
                        {
                            if (!Pal.Night) return;
                            Iso qg = new Iso(q, g.Ox, g.Oy);
                            LampGlow(q.G, qg.X(CommerceSheet.RestaurantDoor[k], thing.J1), qg.Y(CommerceSheet.RestaurantDoor[k], thing.J1, 20), 70, 70);
                        }));
                        return true;
                    }
                case AnnexKind.Stall: StallItem(items, g, t, seconds, f); return true;
                case AnnexKind.TableSet:
                    items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite("tableset" + night, delegate { return MakeTableSet(); }), null));
                    return true;
            }
            return false;
        }

        // ---------- the restaurants ----------

        static Sprite MakeRestaurantBody(AnnexThing t)
        {
            int design = t.Seed;
            string[] ids = { "aurelle", "hanabe", "sofra" };
            Brand brand = Brands.Find(ids[design]);
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24, top = design == 0 ? 76 : (design == 1 ? 64 : 56), face = d - 4;
            double dm = (CommerceSheet.RestaurantDoor[design] - t.I0) * 24;
            RayScene s = new RayScene();
            RMat wall = design == 0 ? RMat.Of(Ramp.Dark, 2) : (design == 1 ? RMat.Of(Ramp.Wood, 1) : RMat.Of(Ramp.Cream, 3));
            RMat wallShade = design == 0 ? RMat.Of(Ramp.Dark, 1) : (design == 1 ? RMat.Of(Ramp.Wood, 0) : RMat.Of(Ramp.Cream, 2));
            RMat trim = design == 0 ? RMat.Of(Ramp.Yellow, 2) : (design == 1 ? RMat.Of(Ramp.Dark, 1) : RMat.Of(Ramp.Red, 2));
            RMat plinth = RMat.Of(Ramp.Stone, 1), dark = RMat.Of(Ramp.Dark, 1), steel = RMat.Of(Ramp.Steel, 1);
            RMat lit = Pal.Night ? RMat.Lamp(Pal.WarmLightDeep) : RMat.Glassy(0);
            s.Shadow(w / 2 + 8, d / 2 + 8, w / 2 + 6, d / 2 + 6);
            s.Box(plinth, 0, w, 0, d - 2, 0, 4);
            s.Box(wall, 4, w - 4, 4, face, 4, top);
            if (design == 1) for (double u = 10; u < w - 8; u += 8) s.Box(wallShade, u, u + 1.4, face - 0.2, face + 0.6, 4, top);       // the timber slats
            s.Box(wallShade, w - 6, w - 4, 4, face, 4, top);
            // the roof: a parapet with a cornice (Aurelle), a deep tiled eave (Hanabe), a low parapet with a red band (Sofra)
            if (design == 1)
            {
                s.Hull(RMat.Of(Ramp.Slate, 1), -6, -6, top, w + 6, -6, top, -6, face + 12, top, w + 6, face + 12, top, 6, 8, top + 16, w - 6, 8, top + 16, 6, face - 4, top + 12, w - 6, face - 4, top + 12);
                s.Box(RMat.Of(Ramp.Dark, 1), -6, w + 6, face + 11, face + 13, top - 1, top + 2);
            }
            else
            {
                s.Box(RMat.Of(Ramp.Cream, 3), 2, w - 2, 2, face + 2, top, top + 4);
                s.Box(wallShade, 6, w - 6, 6, face - 2, top + 4, top + 10);
                s.Box(RMat.Of(Ramp.Concrete, 1), 8, w - 8, 8, face - 4, top + 4, top + 7);
                if (design == 2) s.Box(RMat.Of(Ramp.Red, 2), 2, w - 2, face - 0.6, face + 2.4, top - 6, top);
            }
            // the windows: tall ones with frames on both sides of the door
            double wh = design == 0 ? 50 : 42;
            foreach (double u0 in new[] { 14.0, dm + 26 })
            {
                double u1 = u0 + (u0 < dm ? dm - 26 - 14 : w - 14 - (dm + 26));
                if (u1 - u0 < 20) continue;
                s.Box(trim, u0 - 3, u1 + 3, face - 0.4, face + 1.4, 10, 12.4);
                s.Box(dark, u0 - 2, u1 + 2, face - 0.4, face + 1.2, 12, 12 + wh);
                s.Box(lit, u0, u1, face + 0.4, face + 1.8, 14, 10 + wh);
                for (double u = u0 + 14; u < u1 - 6; u += 16) s.Box(steel, u, u + 1.2, face + 1.2, face + 2.2, 14, 10 + wh);
                s.Box(trim, u0 - 3, u1 + 3, face - 0.4, face + 2.0, 12 + wh, 14.6 + wh);
            }
            // the door
            s.Box(trim, dm - 15, dm + 15, face - 0.5, face + 2.2, 4, 56);
            s.Box(dark, dm - 12, dm + 12, face - 0.4, face + 1.6, 4, 52);
            s.Box(lit, dm - 10, dm + 10, face + 0.6, face + 2.0, 18, 50);
            s.Box(RMat.Of(Ramp.Yellow, 1), dm + 7, dm + 8.4, face + 1.6, face + 3.0, 26, 34);
            s.Box(RMat.Of(Ramp.Stone, 2), dm - 18, dm + 18, face, face + 6, 4, 6);
            // what is special about each
            if (design == 0)
            {
                s.Box(RMat.Of(Ramp.Dark, 0), dm - 20, dm + 20, face + 2, face + 20, 58, 62);                                  // a black canopy over the door, gold edge
                s.Box(RMat.Of(Ramp.Yellow, 2), dm - 20, dm + 20, face + 19, face + 20.6, 57, 62);
                foreach (double u in new[] { dm - 26, dm + 26 }) { s.Frustum(RMat.Of(Ramp.Terra, 2), 'z', u, face + 10, 4, 7, 4.4, 3.4, 10); s.Sphere(RMat.Of(Ramp.Green, 3), u, face + 10, 15, 5.2); s.Sphere(RMat.Of(Ramp.Green, 2), u, face + 10, 21, 3.4); }
            }
            else if (design == 1)
            {
                for (int k = 0; k < 4; k++) { double u = dm - 12 + k * 8; s.Box(RMat.Of(Ramp.Dark, 0), u, u + 6.4, face + 2, face + 2.8, 34, 54); s.Box(RMat.Of(Ramp.Red, 2), u + 1.4, u + 5, face + 2.2, face + 3, 40, 50); }   // the curtain across the door
                foreach (double u in new[] { dm - 22, dm + 22, dm + 34 }) { s.Box(dark, u - 0.5, u + 0.5, face + 5.5, face + 6.5, 54, 58); s.Sphere(RMat.Lamp(0xFF4A2A), u, face + 6, 50, 4.4); }   // red lanterns
            }
            else
            {
                for (int k = 0; (k * 10) < 62; k++)                                                                           // a striped red and white awning over the door and windows
                {
                    double a = dm - 31 + k * 10, b = a + 10;
                    if (a < 4 || b > w - 4) continue;
                    RMat m = RMat.Of(k % 2 == 0 ? Ramp.Red : Ramp.White, k % 2 == 0 ? 1 : 3);
                    s.Hull(m, a, face + 0.5, 56, b, face + 0.5, 56, a, face + 20, 48, b, face + 20, 48, a, face + 0.5, 57.4, b, face + 0.5, 57.4);
                    s.Box(m, a, b, face + 20, face + 21.4, 42, 48.6);
                }
                s.Box(RMat.Of(Ramp.Dark, 1), w - 28, w - 12, face + 3, face + 4.2, 4, 26); s.Box(RMat.Of(Ramp.White, 2), w - 27, w - 13, face + 4, face + 4.6, 8, 24);        // the chalkboard
            }
            string text = brand.Name.ToUpperInvariant();
            double signZ = top + (design == 1 ? 0 : 3) - (design == 1 ? 10 : 0);
            SignBoard(s, design == 0 ? RMat.Of(Ramp.Dark, 0) : (design == 1 ? RMat.Of(Ramp.Dark, 0) : RMat.Of(Ramp.Red, 1)), text, w / 2, face + (design == 1 ? 13.5 : 3.0), signZ);
            s.Box(RMat.Of(Ramp.Steel, 1), w * 0.3, w * 0.3 + 26, 24, 54, top + 8, top + 20);                                  // a roof unit
            Sprite sp = s.Render(true);
            SignText(sp, text, w / 2, face + (design == 1 ? 13.5 : 3.0), signZ, brand.Accent);
            return sp;
        }

        // ---------- the tables of the lokanta under a sunshade ----------

        static Sprite MakeTableSet()
        {
            RayScene s = new RayScene();
            s.Shadow(22, 22, 20, 20);
            s.Frustum(RMat.Of(Ramp.Steel, 2), 'z', 22, 22, 0, 1.2, 8, 8, 10);
            s.Frustum(RMat.Of(Ramp.Steel, 2), 'z', 22, 22, 1.2, 28, 1.0, 1.0, 6);
            s.Frustum(RMat.Of(Ramp.Cream, 3), 'z', 22, 22, 28, 5, 24, 4, 12);                                              // the sunshade, a flat cone
            s.Frustum(RMat.Of(Ramp.Red, 2), 'z', 22, 22, 28.2, 4.8, 22, 3.5, 12);
            s.Frustum(RMat.Of(Ramp.Steel, 1), 'z', 22, 22, 0, 10, 1.8, 1.8, 8);
            s.Frustum(RMat.Of(Ramp.Cream, 3), 'z', 22, 22, 10, 1.6, 9, 9, 12);                                             // the table
            foreach (double[] c in new[] { new[] { 22.0, 8.0 }, new[] { 22.0, 36.0 }, new[] { 8.0, 22.0 }, new[] { 36.0, 22.0 } })
            { s.Frustum(RMat.Of(Ramp.Wood, 1), 'z', c[0], c[1], 0, 6, 2.0, 2.0, 6); s.Frustum(RMat.Of(Ramp.Red, 2), 'z', c[0], c[1], 6, 1.6, 4.2, 4.2, 10); }
            return s.Render(true);
        }

        // ---------- the street stalls ----------

        static readonly string[] stallNames = { "DONER", "SIMIT", "FISH", "GRILL", "CORN" };

        static void StallItem(List<Item> items, Iso g, AnnexThing t, double seconds, AnimFrame f)
        {
            int k = t.Seed; AnnexThing thing = t; string night = Pal.Night ? "n" : "d";
            Sprite back = AnnexSprite("stallb" + k + night, delegate { return MakeStallPart(thing, true); });
            Sprite front = AnnexSprite("stallf" + k + night, delegate { return MakeStallPart(thing, false); });
            double hour = (seconds / 3600.0) % 24.0;
            bool open = CommerceSheet.StallOpen(k, hour);
            int x = g.X(t.I0, t.J0), y = g.Y(t.I0, t.J0, 0);
            double ci = t.CentreI;
            items.Add(MovingItem(g, ItemKind.Prop, t.I0, t.I1, t.J0, t.J1, 0, 30, 40, delegate(Px q)
            {
                Stamp(q, back, x, y);
                int style = 9900 + k * 7;
                int sort = CommerceSheet.VendorSort(k);
                Iso qg = new Iso(q, g.Ox, g.Oy);
                if (k == 0) Spit(q, qg.X(ci, thing.J0 + 0.55), qg.Y(ci, thing.J0 + 0.55, 0), seconds, open);
                if (open)
                {
                    PoseKind pose = k == 1 ? PoseKind.Stand : PoseKind.Stir;
                    int frame = pose == PoseKind.Stand ? 0 : Posing.FrameAt(pose, 0, seconds + k * 0.37);
                    double vi = ci - (k == 0 ? 0.9 : 0.4), vj = thing.J0 + 1.15;
                    DrawFigure(q, Casting.Of(style, sort), pose, frame, Posing.Heading(0, 1), qg.X(vi, vj), qg.Y(vi, vj, 0), true);
                }
                Stamp(q, front, x, y);
                if (open) StallSmoke(q, qg.X(ci, thing.J0 + 0.9), qg.Y(ci, thing.J0 + 0.9, 18), k, seconds);
                if (Pal.Night && open) LampGlow(q.G, qg.X(ci, thing.J1), qg.Y(ci, thing.J1, 14), 44, 60);
            }));
        }

        // the spit of the döner turns: bands of meat slide sideways round a column
        static void Spit(Px p, int cx, int y0, double seconds, bool open)
        {
            int shift = open ? (int)(seconds * 6) % 12 : 0;
            int[] tone = { Pal.Shift(0x9A5230), Pal.Shift(0xB8683A), Pal.Shift(0x7A3E24) };
            for (int y = 6; y < 22; y++)
                for (int x = -4; x <= 3; x++)
                {
                    int band = (((x * 2 + shift + (y / 3) * 3) % 12) + 12) % 12;
                    int c = band < 4 ? 0 : (band < 8 ? 1 : 2);
                    int shade = x <= -3 ? 2 : (x >= 2 ? 2 : c);
                    p.P(cx + x, y0 - y, tone[shade]);
                }
            p.R(cx - 1, y0 - 24, 2, 2, Pal.Shift(0xD8D8D8));
            if (open && Pal.Night) LampGlow(p.G, cx, y0 - 10, 16, 50);
        }

        static void StallSmoke(Px p, int x, int y, int kind, double seconds)
        {
            if (kind == 0 || kind == 1) return;
            int n = 4;
            for (int k = 0; k < n; k++)
            {
                double age = ((seconds * 0.5 + k / (double)n + kind * 0.13) % 1.0);
                int px = x + (int)(Math.Sin(age * 6 + k + kind) * 3) + (kind == 4 ? 0 : 2), py = y - (int)(age * 22);
                int c = kind == 4 ? Pal.Shift(0xE8EEF2) : Pal.Shift(0xA8A8AC);
                int r = 1 + (int)(age * 2);
                p.R(px - r, py - r, r * 2, r * 2, c);
            }
        }

        // a stall is made in two parts so that the vendor can stand between them: the back (the equipment, the posts) and the front (the counter, the awning, the goods)
        static Sprite MakeStallPart(AnnexThing t, bool back)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            int k = t.Seed;
            Ramp[] cols = { Ramp.Red, Ramp.Blue, Ramp.Blue, Ramp.Brick, Ramp.Yellow };
            RMat awn = RMat.Of(cols[k], 1), awnLight = RMat.Of(Ramp.White, 3), counter = RMat.Of(k == 2 ? Ramp.Blue : Ramp.Wood, 1), top = RMat.Of(Ramp.Steel, 3), steel = RMat.Of(Ramp.Steel, 1), dark = RMat.Of(Ramp.Dark, 1);
            RayScene s = new RayScene();
            if (back)
            {
                s.Shadow(w / 2 + 2, d / 2 + 2, w / 2, d / 2);
                s.Box(RMat.Of(Ramp.Slate, 2), 2, w - 2, 2, 5, 0, 32);                                                    // a back panel
                switch (k)
                {
                    case 0: s.Box(steel, w / 2 - 14, w / 2 - 4, 6, 14, 0, 4); s.Box(RMat.Of(Ramp.Orange, 2), w / 2 - 12, w / 2 - 6, 6, 8, 4, 22); break;           // the heater behind the spit
                    case 1: s.Box(RMat.Of(Ramp.Wood, 2), 6, w - 6, 8, d - 14, 0, 6); break;
                    case 2: s.Box(dark, w - 22, w - 6, 8, 20, 0, 6); s.Box(RMat.Lamp(0xFF6A20), w - 20, w - 8, 9, 19, 6, 7); break;
                    case 3: s.Box(dark, 6, w - 6, 8, 20, 0, 6); s.Box(RMat.Lamp(0xFF6A20), 8, w - 8, 9, 19, 6, 7); break;
                    default: s.Box(dark, 8, 20, 8, 20, 0, 5); s.Frustum(RMat.Of(Ramp.Steel, 2), 'z', 14, 14, 5, 5, 6.5, 5.5, 12); break;
                }
                foreach (double u in new[] { 3.0, w - 5.0 }) s.Box(RMat.Of(Ramp.Wood, 1), u, u + 2, 3, 5, 0, 32);        // the posts
                return s.Render(true);
            }
            s.Box(counter, 2, w - 2, d - 14, d - 2, 0, 8); s.Box(top, 1, w - 1, d - 15, d - 1, 8, 9.2);
            if (k == 1) { for (double u = 6; u < w - 10; u += 7) { s.Frustum(RMat.Of(Ramp.Orange, 2), 'v', u + 3, 12.4, d - 12, 2.4, 3.2, 3.2, 10); s.Frustum(RMat.Of(Ramp.Terra, 2), 'v', u + 3, 12.6, d - 12.6, 1.6, 2.4, 2.4, 10); } s.Box(RMat.Glassy(0), 3, w - 3, d - 4, d - 3.4, 9, 17); }
            if (k == 2) { for (double u = 6; u < w - 12; u += 12) { s.Box(RMat.Of(Ramp.Cream, 2), u, u + 9, d - 11, d - 4, 9.2, 11); s.Box(RMat.Of(Ramp.Green, 2), u + 1, u + 8, d - 10, d - 5, 11, 11.6); } }
            if (k == 3) { for (double u = 5; u < w - 10; u += 8) s.Box(RMat.Of(Ramp.Brick, 1), u, u + 5, d - 10, d - 5, 9.2, 11); }
            if (k == 4) { for (double u = 6; u < w - 14; u += 8) s.Frustum(RMat.Of(Ramp.Yellow, 2), 'z', u + 3, d - 8, 9.2, 4, 2.2, 1.6, 8); }
            if (k == 0) { s.Box(RMat.Of(Ramp.Cream, 3), 4, 18, d - 11, d - 4, 9.2, 10.4); s.Box(RMat.Of(Ramp.Green, 2), 6, 16, d - 10, d - 5, 10.4, 11.4); }
            // the awning over it, striped, sloping forward
            for (int n = 0; n * 6 < w - 2; n++)
            {
                double a = 1 + n * 6, b = Math.Min(w - 1, a + 6);
                RMat m = n % 2 == 0 ? awn : awnLight;
                s.Hull(m, a, 3, 32, b, 3, 32, a, d - 20, 26, b, d - 20, 26, a, 3, 33.4, b, 3, 33.4);
                s.Box(m, a, b, d - 20, d - 18.6, 22.6, 26.8);
            }
            string text = stallNames[k];
            string label = Loc.T(text);
            SignBoard(s, RMat.Of(Ramp.Dark, 0), label, w / 2, d - 18.4, 31.5);
            Sprite sp = s.Render(true);
            SignText(sp, label, w / 2, d - 18.4, 31.5, k == 4 ? 0xF2E080 : 0xF4F0E0);
            return sp;
        }
    }
}
