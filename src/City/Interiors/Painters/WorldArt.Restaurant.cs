// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The restaurants inside: a marble hall with a red runner and candles (Aurelle), a slate floor with dark wood and red lanterns (Hanabe), red and cream tiles with checked cloths (Sofra).
    // The plates on a table follow the party: menus and water, the meal, empty plates and the bill. Furniture is in WorldArt.RestaurantThings.cs.
    static partial class WorldArt
    {
        sealed class RestaurantStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return r.Variant == 0 ? Ramp.Cream : (r.Variant == 1 ? Ramp.Dark : Ramp.Cream); }
            public override Ramp Panel(Interior r) { return r.Variant == 0 ? Ramp.Brick : (r.Variant == 1 ? Ramp.Wood : Ramp.Red); }
            public override Ramp Rail(Interior r) { return r.Variant == 1 ? Ramp.Dark : Ramp.Wood; }
            public override void Floor(Iso g, Interior r) { RestaurantFloor(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { RestaurantWallThing(g, r.Variant, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { RestaurantLive(p, g, (RestaurantLife)life, f); }
            public override bool Moving(List<Item> items, Iso g, InteriorLife life, RoomThing t, Box3 box, AnimFrame f) { return RestaurantMoving(items, g, (RestaurantLife)life, t, box, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeRestaurantThing(r.Variant, t); }
            public override int Look(RoomPerson q)
            {
                switch (q.Role)
                {
                    case RestaurantLife.Cook: case RestaurantLife.Chef: return Casting.Cook;
                    case RestaurantLife.Waiter: case RestaurantLife.Barman: return Casting.Waiter;
                    case RestaurantLife.Host: case RestaurantLife.Musician: return Casting.Manager;
                    default: return 0;
                }
            }
            public override PoseKind Doing(RoomPerson q, long ms, out int frame)
            {
                if ((q.Role == RestaurantLife.Cook || q.Role == RestaurantLife.Chef) && q.Posture == RestaurantLife.PostureStir && !q.Walking)
                {
                    frame = Posing.FrameAt(PoseKind.Stir, 0, (ms + q.Id * 230) / 1000.0);
                    return PoseKind.Stir;
                }
                return base.Doing(q, ms, out frame);
            }
        }

        static void RestaurantFloor(Iso g, Interior r)
        {
            double doorW = r.DoorTo - r.DoorFrom;
            if (r.Variant == 0)
            {
                Squares(g, 0, 0, r.W, r.D, 2.0, C(Ramp.White, 3), C(Ramp.Stone, 2), C(Ramp.Stone, 1));                       // a marble floor
                Rug(g, r.DoorFrom + 0.2, 5.6, doorW - 0.4, r.D - 5.6, Ramp.Brick, Ramp.Cream);                                 // a runner from the door to the kitchen
                g.Top(0, 0, 0, r.W, 5.2, C(Ramp.Dark, 2)); Squares(g, 0, 0, r.W, 5.2, 1.0, C(Ramp.Dark, 2), C(Ramp.Slate, 1), C(Ramp.Dark, 1));     // the kitchen floor
            }
            else if (r.Variant == 1)
            {
                Squares(g, 0, 0, r.W, r.D, 1.0, C(Ramp.Slate, 1), C(Ramp.Slate, 2), C(Ramp.Dark, 1));                         // slate
                Rug(g, 2.2, 9.2, r.W - 4.4, 3.2, Ramp.Wood, Ramp.Cream);                                                     // a strip of boards under the tables
                g.Top(0, 0, 0, r.W, 3.9, C(Ramp.Dark, 2));
            }
            else
            {
                Squares(g, 0, 0, r.W, r.D, 1.0, C(Ramp.Red, 2), C(Ramp.Cream, 3), C(Ramp.Stone, 2));                         // red and cream tiles
                g.Top(0, 0, 0, r.W, 4.2, C(Ramp.Concrete, 2)); Squares(g, 0, 0, r.W, 4.2, 1.0, C(Ramp.Concrete, 2), C(Ramp.Stone, 2), C(Ramp.Stone, 1));
            }
            g.Top(r.DoorFrom, r.D - 0.85, 0, doorW, 0.85, C(Ramp.Dark, 1));
            g.Top(r.DoorFrom + 0.15, r.D - 0.72, 0, doorW - 0.3, 0.6, C(Ramp.Wood, 2));
        }

        // ---------- the far walls ----------

        static void RestaurantWallThing(Iso g, int variant, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            int cols = (int)Math.Round((w.B - w.A) * Iso.HW);
            Ramp frame = variant == 1 ? Ramp.Dark : Ramp.Wood;
            switch (w.Kind)
            {
                case RestaurantThing.Window:
                    quad(w.A - 0.1, w.B + 0.1, w.Z0 - 2, w.Z1 + 2, C(frame, 2));
                    quad(w.A + (w.B - w.A) / 2 - 0.04, w.A + (w.B - w.A) / 2 + 0.04, w.Z0, w.Z1, C(frame, 2));
                    break;
                case RestaurantThing.Painting:
                    {
                        quad(w.A - 0.06, w.B + 0.06, w.Z0 - 1.5, w.Z1 + 1.5, C(Ramp.Yellow, 1)); quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Cream, 3));
                        double m = (w.A + w.B) / 2, h = (w.Z0 + w.Z1) / 2;
                        // abstract blocks of colour, nothing copied from any work
                        if (w.Seed == 0) { quad(w.A + 0.1, m, w.Z0 + 2, h, C(Ramp.Blue, 2)); quad(m, w.B - 0.1, h, w.Z1 - 2, C(Ramp.Red, 2)); quad(w.A + 0.1, m - 0.05, h + 1, w.Z1 - 2, C(Ramp.Yellow, 2)); }
                        else { quad(w.A + 0.08, w.B - 0.08, w.Z0 + 2, h - 1, C(Ramp.Pine, 2)); quad(w.A + 0.08, m + 0.1, h, w.Z1 - 2, C(Ramp.Slate, 2)); quad(m + 0.15, w.B - 0.08, h, w.Z1 - 2, C(Ramp.Orange, 2)); }
                        break;
                    }
                case RestaurantThing.Menu:
                    quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Wood, 1)); quad(w.A + 0.05, w.B - 0.05, w.Z0 + 1.2, w.Z1 - 1.2, C(Ramp.Dark, 1));
                    OnWall(g, w, Loc.T("MENU"), Math.Max(0, (cols - PixelFont.Width(Loc.T("MENU")) * 1) / 2), 4, C(Ramp.White, 3), 1);
                    for (int k = 0; k < 4; k++) quad(w.A + 0.12, w.B - 0.12 - (k % 2) * 0.3, w.Z1 - 12 - k * 4.6, w.Z1 - 10.6 - k * 4.6, C(Ramp.Cream, 2));
                    break;
                case RestaurantThing.Shelf:
                    {
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Wood, 1));
                        for (int row = 0; row < 2; row++)
                        {
                            double z = w.Z0 + 3 + row * 10;
                            quad(w.A, w.B, z, z + 1.2, C(Ramp.Wood, 3));
                            for (double a = w.A + 0.2; a < w.B - 0.2; a += 0.38)
                            {
                                int k = (int)(a * 10 + row * 3) % 5;
                                Ramp ramp = k == 0 ? Ramp.Green : (k == 1 ? Ramp.Red : (k == 2 ? Ramp.Yellow : (k == 3 ? Ramp.Blue : Ramp.Brick)));
                                quad(a, a + 0.2, z + 1.2, z + 7.2, C(ramp, 2));
                            }
                        }
                        break;
                    }
                case RestaurantThing.Clock:
                    g.Poly(C(Ramp.Dark, 1), Round(g, w, (w.A + w.B) / 2, (w.Z0 + w.Z1) / 2, 6.0));
                    g.Poly(C(Ramp.White, 3), Round(g, w, (w.A + w.B) / 2, (w.Z0 + w.Z1) / 2, 4.8));
                    break;
                case RestaurantThing.Sconce:
                    quad(w.A, w.B, w.Z0, w.Z0 + 3, C(Ramp.Yellow, 1)); quad(w.A - 0.05, w.B + 0.05, w.Z0 + 3, w.Z1, Pal.Night ? Pal.WarmLightDeep : C(Ramp.Cream, 3));
                    break;
                case RestaurantThing.Banner:
                    {
                        quad(w.A, w.B, w.Z0 - 4, w.Z1, C(Ramp.Dark, 1)); quad(w.A + 0.06, w.B - 0.06, w.Z0 - 3, w.Z1 - 3, C(w.Seed == 0 ? Ramp.Red : Ramp.Cream, 2));
                        g.Poly(C(w.Seed == 0 ? Ramp.Cream : Ramp.Red, 3), Round(g, w, (w.A + w.B) / 2, (w.Z0 + w.Z1) / 2 - 2, 5.0));            // a plain disc, no letters
                        break;
                    }
            }
        }

        // ---------- what is drawn every picture ----------

        static void RestaurantLive(Px p, Iso g, RestaurantLife life, AnimFrame f)
        {
            double hour = f.Hour;
            bool night = hour < 6 || hour >= 19.5, dusk = !night && (hour < 7.5 || hour >= 17.5);
            foreach (WallThing w in life.Room.Walls)
            {
                if (w.Kind == RestaurantThing.Window)
                {
                    Outlook(g, w, hour);
                    if (night) continue;
                    int shine = dusk ? 0xFFC080 : 0xFFF4C8, strength = dusk ? 22 : 30;
                    if (w.North) Glaze(p.G, shine, strength, g.Pt(w.A + 0.2, 0.2, 0), g.Pt(w.B + 0.2, 0.2, 0), g.Pt(w.B + 0.9, 2.6, 0), g.Pt(w.A + 0.9, 2.6, 0));
                    else Glaze(p.G, shine, strength, g.Pt(0.2, w.A + 0.2, 0), g.Pt(0.2, w.B + 0.2, 0), g.Pt(2.6, w.B + 0.7, 0), g.Pt(2.6, w.A + 0.7, 0));
                }
                else if (w.Kind == RestaurantThing.Sconce) LampGlow(p.G, w.North ? g.X((w.A + w.B) / 2, 0.2) : g.X(0.2, (w.A + w.B) / 2), w.North ? g.Y((w.A + w.B) / 2, 0.2, 32) : g.Y(0.2, (w.A + w.B) / 2, 32), 46, 52);
            }
            // candles and lanterns: the lamps over the tables
            bool dim = life.Variant < 2 && (night || f.Level < 0.9 || hour >= 17.5);
            foreach (RoomThing t in life.Room.Things)
                if (t.Kind == RestaurantThing.Table && (dim || life.Course(t.Seed) > 0)) LampGlow(p.G, g.X((t.I0 + t.I1) / 2, (t.J0 + t.J1) / 2), g.Y((t.I0 + t.I1) / 2, (t.J0 + t.J1) / 2, 18), life.Variant < 2 ? 38 : 26, life.Variant < 2 ? 46 : 22);
            foreach (RoomThing t in life.Room.Things)
                if (t.Kind == RestaurantThing.Pass || t.Kind == RestaurantThing.Sushi || t.Kind == RestaurantThing.Grill) LampGlow(p.G, g.X((t.I0 + t.I1) / 2, t.J1), g.Y((t.I0 + t.I1) / 2, t.J1, 22), 70, 38);
        }

        // the tables with what lies on them
        static bool RestaurantMoving(List<Item> items, Iso g, RestaurantLife life, RoomThing t, Box3 box, AnimFrame f)
        {
            if (t.Kind != RestaurantThing.Table) return false;
            RoomThing tt = t; int variant = life.Variant;
            Sprite s = RoomSprite("rest" + variant + "t", delegate { return MakeRestaurantThing(variant, tt); });
            int sx = g.X(t.I0, t.J0) - s.Ax, sy = g.Y(t.I0, t.J0, 0) - s.Ay;
            items.Add(Mk(ItemKind.Prop, box, g.X(t.I0, t.J1) - 6, g.Y(t.I0, t.J0, t.Z1 + 12) - 6, g.X(t.I1, t.J0) + 6, g.Y(t.I1, t.J1, 0) + 6, delegate(Px p)
            {
                p.G.DrawImageUnscaled(s.Bmp, sx, sy);
                int course = life.Course(tt.Seed), seated = life.SeatedAt(tt.Seed);
                double ci = (tt.I0 + tt.I1) / 2, cj = (tt.J0 + tt.J1) / 2;
                int[] plate = { Pal.Shift(0xF6F6F0), Pal.Shift(0xD8D8D0) };
                double[][] at = { new[] { 0.0, -0.45 }, new[] { 0.45, 0.0 }, new[] { 0.0, 0.45 }, new[] { -0.45, 0.0 } };
                int[] order = { 0, 2, 1, 3 };
                int[] food = { Pal.Shift(0xC8602A), Pal.Shift(0x6AA04A), Pal.Shift(0xE8C84A), Pal.Shift(0xA03A3A) };
                for (int n = 0; n < Math.Min(4, Math.Max(seated, course > 0 ? 2 : 0)); n++)
                {
                    int seat = order[n];
                    int x = g.X(ci + at[seat][0], cj + at[seat][1]), y = g.Y(ci + at[seat][0], cj + at[seat][1], 11.6);
                    if (course == 0) continue;
                    p.R(x - 3, y - 1, 6, 3, plate[0]); p.R(x - 2, y - 2, 4, 1, plate[1]);
                    if (course == 2) { p.R(x - 2, y - 2, 2, 2, food[(n + tt.Seed) % 4]); p.R(x, y - 1, 2, 2, food[(n + tt.Seed + 1) % 4]); p.P(x + 1, y - 3, Pal.Shift(0x6AA04A)); }
                    if (course == 1) p.R(x + 3, y - 3, 2, 3, Pal.Shift(0xB8D8F0));                                       // a glass of water
                    if (course == 3) p.R(x + 3, y - 2, 2, 2, Pal.Shift(0xA03A3A));
                }
                if (course == 3) p.R(g.X(ci, cj) - 2, g.Y(ci, cj, 11.8) - 1, 4, 2, Pal.Shift(0xF2E8C8));                    // the bill
                if (variant < 2) { int cx = g.X(ci, cj), cy = g.Y(ci, cj, 11.8); p.R(cx - 1, cy - 6, 2, 5, Pal.Shift(0xF6EBC8)); p.P(cx, cy - 7, Pal.Shift(0xFFD060)); p.P(cx, cy - 8, Pal.Shift(0xFF9830)); }          // a candle
            }));
            return true;
        }
    }
}
