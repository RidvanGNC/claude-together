// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The car gallery inside: a polished floor with the colour of the make along it, big windows that show the street, banners and price stands, cars drawn as the city draws its cars
    // (they stand along the wall, one turns on its plate, one is lifted on a hoist in the service corner). The furniture is in WorldArt.GalleryThings.cs.
    static partial class WorldArt
    {
        sealed class GalleryStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return Ramp.Concrete; }
            public override Ramp Panel(Interior r) { return Ramp.Blue; }
            public override Ramp Rail(Interior r) { return Ramp.Steel; }
            public override void Floor(Iso g, Interior r) { GalleryFloor(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { GalleryWallThing(g, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { GalleryLive(p, g, life, f); }
            public override bool Moving(List<Item> items, Iso g, InteriorLife life, RoomThing t, Box3 box, AnimFrame f) { return GalleryMoving(items, g, t, box, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeGalleryThing(t); }
            public override int Look(RoomPerson q)
            {
                switch (q.Role)
                {
                    case GalleryLife.Sales: return Casting.Salesman;
                    case GalleryLife.Reception: return Casting.Staff;
                    case GalleryLife.Mechanic: return Casting.Mechanic;
                    default: return 0;
                }
            }
        }

        static void GalleryFloor(Iso g, Interior r)
        {
            Squares(g, 0, 0, r.W, r.D, 2.0, C(Ramp.Concrete, 3), C(Ramp.White, 2), C(Ramp.Stone, 2));
            Brand b = Brands.Find("dorvane");
            g.Top(0, 11.6, 0, r.W, 0.18, C(Ramp.Blue, 1));                                                              // the line of the make along the showroom
            g.Top(0, 11.78, 0, r.W, 0.06, C(Ramp.Steel, 3));
            Rug(g, 22.4, 3.6, 5.2, 6.4, Ramp.Slate, Ramp.Steel);                                                         // the sales office
            double c = GalleryInterior.TurnI, d = GalleryInterior.TurnJ;
            g.Top(c - 2.0, d - 2.0, 0, 4.0, 4.0, C(Ramp.Blue, 2)); g.Top(c - 1.9, d - 1.9, 0, 3.8, 3.8, C(Ramp.Concrete, 3));                  // a square under the turntable
            g.Top(1.0, 8.9, 0, 6.4, 3.6, C(Ramp.Dark, 3));                                                               // the service corner is marked in yellow
            foreach (double[] e in new[] { new[] { 1.0, 8.9, 6.4, 0.1 }, new[] { 1.0, 12.4, 6.4, 0.1 } }) g.Top(e[0], e[1], 0, e[2], e[3], C(Ramp.Yellow, 3));
            g.Top(1.0, 8.9, 0, 0.1, 3.6, C(Ramp.Yellow, 3)); g.Top(7.3, 8.9, 0, 0.1, 3.6, C(Ramp.Yellow, 3));
            g.Top(r.DoorFrom, r.D - 0.85, 0, r.DoorTo - r.DoorFrom, 0.85, C(Ramp.Blue, 0));
            g.Top(r.DoorFrom + 0.15, r.D - 0.72, 0, r.DoorTo - r.DoorFrom - 0.3, 0.6, C(Ramp.Steel, 2));
        }

        // ---------- the far walls ----------

        static void GalleryWallThing(Iso g, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            int cols = (int)Math.Round((w.B - w.A) * Iso.HW);
            Brand brand = Brands.Find("dorvane");
            switch (w.Kind)
            {
                case GalleryThing.Window:
                    quad(w.A - 0.1, w.B + 0.1, w.Z0 - 2, w.Z1 + 2, C(Ramp.Steel, 2));
                    quad(w.A + (w.B - w.A) / 2 - 0.04, w.A + (w.B - w.A) / 2 + 0.04, w.Z0, w.Z1, C(Ramp.Steel, 2));
                    break;
                case GalleryThing.Screen:
                    {
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Dark, 1));
                        quad(w.A + 0.06, w.B - 0.06, w.Z0 + 1.5, w.Z1 - 1.5, C(Ramp.Blue, 1));
                        quad(w.A + 0.06, w.B - 0.06, w.Z0 + 1.5, w.Z0 + 4.5, C(Ramp.Steel, 3));
                        string text = brand.Name.ToUpperInvariant();
                        OnWall(g, w, text, Math.Max(0, (cols - PixelFont.Width(text) * 2) / 2), 8, C(Ramp.White, 3), 2);
                        // a swoosh of the make: two slanted stripes
                        g.Poly(C(Ramp.Steel, 3), WallQuad(g, w.North, w.A + 0.4, w.B - 0.4, w.Z0 + 20, w.Z0 + 22));
                        break;
                    }
                case GalleryThing.Board:
                    {
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Dark, 1)); quad(w.A + 0.04, w.B - 0.04, w.Z0 + 1, w.Z1 - 1, C(Ramp.White, 3));
                        OnWall(g, w, Loc.T("OFFERS"), 3, 4, C(Ramp.Red, 1), 1);
                        for (int k = 0; k < 4; k++) quad(w.A + 0.1, w.B - 0.1 - (k % 2) * 0.25, w.Z1 - 12 - k * 4, w.Z1 - 10.4 - k * 4, C(Ramp.Slate, 2));
                        break;
                    }
                case GalleryThing.Poster:
                    {
                        quad(w.A - 0.06, w.B + 0.06, w.Z0 - 1.5, w.Z1 + 1.5, C(Ramp.Steel, 2)); quad(w.A, w.B, w.Z0, w.Z1, C(w.Seed == 0 ? Ramp.Slate : Ramp.Cream, 3));
                        // a made-up car in outline: body, cabin, two wheels
                        double s0 = w.A + 0.12, s1 = w.B - 0.12, zc = (w.Z0 + w.Z1) / 2 - 3;
                        quad(s0, s1, zc, zc + 6, C(w.Seed == 0 ? Ramp.Red : Ramp.Blue, 1));
                        quad(s0 + (s1 - s0) * 0.25, s1 - (s1 - s0) * 0.25, zc + 6, zc + 11, C(w.Seed == 0 ? Ramp.Red : Ramp.Blue, 2));
                        g.Poly(C(Ramp.Dark, 1), Round(g, w, s0 + (s1 - s0) * 0.25, zc, 2.8)); g.Poly(C(Ramp.Dark, 1), Round(g, w, s1 - (s1 - s0) * 0.25, zc, 2.8));
                        break;
                    }
                case GalleryThing.Clock:
                    g.Poly(C(Ramp.Dark, 1), Round(g, w, (w.A + w.B) / 2, (w.Z0 + w.Z1) / 2, 6.2));
                    g.Poly(C(Ramp.White, 3), Round(g, w, (w.A + w.B) / 2, (w.Z0 + w.Z1) / 2, 5.0));
                    break;
            }
        }

        // ---------- what is drawn every picture ----------

        static void GalleryLive(Px p, Iso g, InteriorLife life, AnimFrame f)
        {
            double hour = f.Hour;
            bool night = hour < 6 || hour >= 19.5, dusk = !night && (hour < 7.5 || hour >= 17.5);
            foreach (WallThing w in life.Room.Walls)
            {
                if (w.Kind != GalleryThing.Window) continue;
                Outlook(g, w, hour);
                if (night) continue;
                int shine = dusk ? 0xFFC080 : 0xFFF4C8, strength = dusk ? 26 : 34;
                if (w.North) Glaze(p.G, shine, strength, g.Pt(w.A + 0.2, 0.2, 0), g.Pt(w.B + 0.2, 0.2, 0), g.Pt(w.B + 0.9, 2.6, 0), g.Pt(w.A + 0.9, 2.6, 0));
                else Glaze(p.G, shine, strength, g.Pt(0.2, w.A + 0.2, 0), g.Pt(0.2, w.B + 0.2, 0), g.Pt(2.6, w.B + 0.7, 0), g.Pt(2.6, w.A + 0.7, 0));
            }
            if (night || f.Level < 0.8)
                foreach (double ci in GalleryInterior.CarI) LampGlow(p.G, g.X(ci, 3.0), g.Y(ci, 3.0, 40), 60, 60);
        }

        // the cars: along the wall they stand; on the plate one turns a quarter in 3.5 seconds; on the hoist one is lifted
        static bool GalleryMoving(List<Item> items, Iso g, RoomThing t, Box3 box, AnimFrame f)
        {
            if (t.Kind != GalleryThing.Car && t.Kind != GalleryThing.Turntable && t.Kind != GalleryThing.Hoist) return false;
            RoomThing tt = t;
            Sprite s = t.Kind == GalleryThing.Car ? null : RoomSprite("gal" + t.Kind + "_" + t.Seed, delegate { return MakeGalleryThing(tt); });
            int sx = s == null ? 0 : g.X(t.I0, t.J0) - s.Ax, sy = s == null ? 0 : g.Y(t.I0, t.J0, 0) - s.Ay;
            int x0 = g.X(t.I0, t.J1) - 30, y0 = g.Y(t.I0, t.J0, t.Z1 + 8) - 30, x1 = g.X(t.I1, t.J0) + 30, y1 = g.Y(t.I1, t.J1, 0) + 30;
            items.Add(Mk(ItemKind.Prop, box, x0, y0, x1, y1, delegate(Px p)
            {
                CityCar c = new CityCar();
                c.I = tt.CI; c.J = tt.CJ;
                if (tt.Kind == GalleryThing.Car)
                {
                    c.Axis = 0; c.Dir = tt.Seed % 2 == 0 ? 1 : -1; c.Kind = new[] { 0, 7, 8, 9 }[tt.Seed % 4]; c.Style = tt.Seed * 9 + 4;
                    c.Len = AssetLights.CarLen[c.Kind] / Iso.HW;
                    Vehicle(new Iso(p, g.Ox, g.Oy - 1), c, f.Ms, true);
                    return;
                }
                p.G.DrawImageUnscaled(s.Bmp, sx, sy);
                int turn = CommerceShow.Turn(f.Ms / 1000.0);
                bool alongI = turn % 2 == 0;
                c.Axis = alongI ? 0 : 1; c.Dir = turn < 2 ? 1 : -1; c.Kind = tt.Kind == GalleryThing.Turntable ? 1 : 10; c.Style = tt.Kind == GalleryThing.Turntable ? 11 : 6;
                c.Len = AssetLights.CarLen[c.Kind] / Iso.HW;
                if (tt.Kind == GalleryThing.Hoist) { c.Axis = 0; c.Dir = 1; c.Kind = 0; c.Len = AssetLights.CarLen[0] / Iso.HW; c.Style = 5; }
                Vehicle(new Iso(p, g.Ox, g.Oy - (tt.Kind == GalleryThing.Turntable ? 8 : 15)), c, f.Ms, true);
                if (tt.Kind == GalleryThing.Hoist) { p.R(g.X(tt.I0 + 0.4, tt.J1) - 1, g.Y(tt.I0 + 0.4, tt.J1, 0) - 14, 3, 14, C(Ramp.Yellow, 2)); p.R(g.X(tt.I1 - 0.4, tt.J1) - 1, g.Y(tt.I1 - 0.4, tt.J1, 0) - 14, 3, 14, C(Ramp.Yellow, 2)); }
            }));
            return true;
        }
    }
}
