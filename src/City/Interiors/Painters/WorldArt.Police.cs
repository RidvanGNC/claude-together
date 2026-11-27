// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The police station inside: its floor, the screens and notices on its far walls and what moves in it (the furniture is in WorldArt.PoliceThings.cs).
    static partial class WorldArt
    {
        sealed class PoliceStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return Ramp.White; }
            public override Ramp Panel(Interior r) { return Ramp.Blue; }
            public override Ramp Rail(Interior r) { return Ramp.Slate; }
            public override void Floor(Iso g, Interior r) { PoliceFloor(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { PoliceWallThing(g, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { PoliceLive(p, g, (PoliceLife)life, f); }
            public override bool Moving(List<Item> items, Iso g, InteriorLife life, RoomThing t, Box3 box, AnimFrame f) { return PoliceThingItem(items, g, (PoliceLife)life, t, box, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakePoliceThing(t); }
            public override int Look(RoomPerson q) { return q.Role == PoliceLife.Citizen ? 0 : (q.Role == PoliceLife.Chief ? 10 : 9); }
        }

        static void PoliceFloor(Iso g, Interior r)
        {
            Squares(g, 0, 0, r.W, r.D, 0.9, C(Ramp.Stone, 3), C(Ramp.Concrete, 3), C(Ramp.Stone, 1));
            Squares(g, 0, 0, 4.2, 3.9, 0.6, C(Ramp.Slate, 2), C(Ramp.Slate, 2), C(Ramp.Slate, 1));                     // the room for statements
            g.Top(4.35, 0, 0, 4.25, 3.85, C(Ramp.Wood, 3));
            for (double j = 0.45; j < 3.85; j += 0.45) g.Line(g.X(4.35, j), g.Y(4.35, j, 0), g.X(8.6, j), g.Y(8.6, j, 0), C(Ramp.Wood, 2), 1);
            Rug(g, 5.1, 1.0, 2.7, 2.2, Ramp.Blue, Ramp.Cream);
            Squares(g, PoliceInterior.CellI0, PoliceInterior.CellJ0, PoliceInterior.CellI1 - PoliceInterior.CellI0, PoliceInterior.CellJ1 - PoliceInterior.CellJ0, 0.45, C(Ramp.Concrete, 2), C(Ramp.Concrete, 2), C(Ramp.Concrete, 1));
            for (double i = 3.5; i < 8.1; i += 0.5) g.Line(g.X(i, 8.75), g.Y(i, 8.75, 0), g.X(i + 0.28, 8.75), g.Y(i + 0.28, 8.75, 0), C(Ramp.Yellow, 2), 2);          // wait behind the line
            g.Top(r.DoorFrom, r.D - 0.85, 0, r.DoorTo - r.DoorFrom, 0.85, C(Ramp.Blue, 0));
            g.Top(r.DoorFrom + 0.15, r.D - 0.72, 0, r.DoorTo - r.DoorFrom - 0.3, 0.6, C(Ramp.Blue, 1));
        }

        static void PoliceWallThing(Iso g, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            int cols = (int)Math.Round((w.B - w.A) * Iso.HW);
            switch (w.Kind)
            {
                case PoliceThing.Padding:                                          // squares of padding that keep the sound in, a small camera above
                    {
                        int n = 0;
                        for (double s = w.A; s < w.B - 0.2; s += 0.6, n++)
                            for (int k = 0; k < 3; k++)
                            {
                                double z = w.Z0 + k * (w.Z1 - w.Z0) / 3;
                                quad(s + 0.04, s + 0.56, z + 0.8, z + (w.Z1 - w.Z0) / 3 - 0.8, C(Ramp.Slate, (n + k) % 2 == 0 ? 2 : 1));
                                quad(s + 0.12, s + 0.48, z + 3, z + 3.8, C(Ramp.Slate, (n + k) % 2 == 0 ? 3 : 2));
                            }
                        quad(w.B - 0.42, w.B - 0.1, w.Z1 + 1, w.Z1 + 6, C(Ramp.Dark, 1));
                        break;
                    }
                case PoliceThing.Sign:
                    {
                        bool police = w.Seed == PoliceThing.PoliceSign;
                        string text = Loc.T(police ? "POLICE" : (w.Seed == PoliceThing.ChiefSign ? "CHIEF" : "EVIDENCE"));
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.White, 3));
                        quad(w.A + 0.05, w.B - 0.05, w.Z0 + 1, w.Z1 - 1, C(police ? Ramp.Blue : Ramp.Slate, police ? 1 : 0));
                        int xs = police && PixelFont.Width(text) * 2 <= cols - 6 ? 2 : 1;
                        OnWall(g, w, text, (cols - PixelFont.Width(text) * xs) / 2, 3, C(Ramp.White, 3), xs);
                        break;
                    }
                case PoliceThing.Map:                                              // a map of the town with pins
                    {
                        quad(w.A - 0.08, w.B + 0.08, w.Z0 - 1.5, w.Z1 + 1.5, C(Ramp.Wood, 0));
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Leaf, 3));
                        for (double s = w.A + 0.3; s < w.B - 0.1; s += 0.36) quad(s, s + 0.07, w.Z0, w.Z1, C(Ramp.White, 2));
                        for (double z = w.Z0 + 4; z < w.Z1 - 2; z += 5) quad(w.A, w.B, z, z + 1, C(Ramp.White, 2));
                        quad(w.B - 0.45, w.B - 0.22, w.Z0, w.Z1, C(Ramp.Sea, 2));
                        foreach (double[] at in new[] { new[] { 0.45, 6.0 }, new[] { 0.95, 11.0 }, new[] { 0.7, 3.0 } })
                        {
                            Point q = OnFar(g, w, w.A + at[0], w.Z0 + at[1]);
                            g.P.R(q.X - 1, q.Y - 1, 3, 3, C(Ramp.Red, 2)); g.P.P(q.X, q.Y - 1, C(Ramp.Red, 3));
                        }
                        break;
                    }
                case PoliceThing.Screen:                                           // the frames of the screens; their picture is drawn every time
                    quad(w.A - 0.08, w.B + 0.08, w.Z0 - 1.5, w.Z1 + 1.5, C(Ramp.Dark, 2));
                    quad(w.A, w.B, w.Z0, w.Z1, 0x0C1424);
                    break;
                case PoliceThing.Board:                                            // cork with notices pinned to it
                    {
                        quad(w.A - 0.08, w.B + 0.08, w.Z0 - 1.5, w.Z1 + 1.5, C(Ramp.Wood, 0));
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Sand, 1));
                        int n = 0;
                        for (double s = w.A + 0.12; s < w.B - 0.35; s += 0.5)
                            for (double z = w.Z0 + 2; z < w.Z1 - 8; z += 11, n++)
                            {
                                double high = 7 + City.Hash(n, 3, 351) % 3;
                                quad(s, s + 0.36, z, z + high, C(n % 4 == 1 ? Ramp.Yellow : Ramp.White, 3));
                                for (int line = 0; line < 3; line++) quad(s + 0.05, s + 0.3, z + 1.4 + line * 1.8, z + 2 + line * 1.8, C(Ramp.Stone, 0));
                                Point pin = OnFar(g, w, s + 0.18, z + high - 0.5);
                                g.P.R(pin.X - 1, pin.Y - 1, 2, 2, C(Ramp.Red, 2));
                            }
                        break;
                    }
                case PoliceThing.Window:
                    quad(w.A - 0.08, w.B + 0.08, w.Z0 - 2, w.Z1 + 2, C(Ramp.White, 2));
                    quad(w.A - 0.15, w.B + 0.15, w.Z0 - 4, w.Z0 - 2, C(Ramp.White, 3));
                    break;
                case PoliceThing.Clock:
                    quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Slate, 0));
                    quad(w.A + 0.06, w.B - 0.06, w.Z0 + 1.5, w.Z1 - 1.5, C(Ramp.White, 3));
                    break;
            }
        }

        /// <summary>The windows and the clock; on the screens the streets of the town, the places that call and the patrol car moving about while it is out.</summary>
        static void PoliceLive(Px p, Iso g, PoliceLife station, AnimFrame f)
        {
            foreach (WallThing w in station.Room.Walls)
            {
                if (w.Kind == PoliceThing.Window) Outlook(g, w, f.Hour);
                else if (w.Kind == PoliceThing.Clock) ClockHands(p, g, w, f.Hour);
                else if (w.Kind == PoliceThing.Screen)
                {
                    double span = w.B - w.A, split = w.A + span * 0.68;
                    for (double s = w.A + 0.25; s < split - 0.1; s += 0.45) g.Poly(0x1E3A5A, WallQuad(g, true, s, s + 0.05, w.Z0 + 1, w.Z1 - 1));
                    for (double z = w.Z0 + 5; z < w.Z1 - 2; z += 6) g.Poly(0x1E3A5A, WallQuad(g, true, w.A + 0.05, split - 0.05, z, z + 0.8));
                    g.Poly(C(Ramp.Dark, 2), WallQuad(g, true, split, split + 0.1, w.Z0, w.Z1));
                    Point home = g.Pt(w.A + 1.15, 0, w.Z0 + 11.4);
                    p.R(home.X - 1, home.Y - 1, 3, 3, 0xFFFFFF);
                    double away = Patrol.Away(station.Clock);
                    if (Patrol.Out(station.Clock) && away > 0)
                    {
                        double t = station.Clock * 0.07, a = w.A + 0.25 + 0.45 * ((int)(t * 1.3) % 5) , z = w.Z0 + 5.4 + 6 * ((int)(t) % 3);
                        Point car = g.Pt(a + (t * 1.3 % 1) * 0.45, 0, z);
                        p.R(car.X - 1, car.Y - 1, 3, 3, (f.Ms / 250) % 2 == 0 ? Pal.NeonBlue : Pal.NeonRed);
                    }
                    if ((f.Ms / 600) % 3 != 0) { Point call = g.Pt(w.A + 0.5 + (City.Hash((int)(station.Clock / 37), 1, 352) % 10) / 7.0, 0, w.Z0 + 6 + City.Hash((int)(station.Clock / 37), 2, 353) % 12); p.R(call.X - 1, call.Y - 1, 2, 2, Pal.NeonYellow); }
                    int cols = (int)Math.Round((w.B - split) * Iso.HW);
                    WallThing side = new WallThing(); side.North = true; side.A = split; side.B = w.B; side.Z0 = w.Z0; side.Z1 = w.Z1;
                    OnWall(g, side, "112", (cols - PixelFont.Width("112")) / 2 + 1, 4, Pal.NeonGreen, 1);
                    for (int k = 0; k < 4; k++)
                    {
                        double len = 0.2 + (City.Hash((int)(f.Ms / 900) + k, k, 354) % 8) / 20.0;
                        g.Poly(k % 2 == 0 ? 0x3A7AB0 : 0x2E5A86, WallQuad(g, true, split + 0.2, Math.Min(w.B - 0.1, split + 0.2 + len), w.Z0 + 3 + k * 3, w.Z0 + 4.4 + k * 3));
                    }
                }
            }
        }

        // ---------- the things that are drawn every picture ----------

        static bool PoliceThingItem(List<Item> items, Iso g, PoliceLife station, RoomThing t, Box3 box, AnimFrame f)
        {
            if (t.Kind == PoliceThing.Glass)
            {
                bool alongI = t.Seed != 1;
                double from = alongI ? t.I0 : t.J0, to = alongI ? t.I1 : t.J1, across = alongI ? t.CJ : t.CI;
                items.Add(MkBox(g, ItemKind.Prop, box, delegate(Px p)
                {
                    Func<double, double, Point> at = delegate(double s, double z) { return alongI ? g.Pt(s, across, z) : g.Pt(across, s, z); };
                    g.Poly(C(Ramp.Slate, 1), at(from, 8), at(to, 8), at(to, 0), at(from, 0));                       // the solid foot
                    Glaze(p.G, C(Ramp.Glass, 3), 40, at(from, 21), at(to, 21), at(to, 8), at(from, 8));
                    foreach (double s in new[] { from, to }) g.Line(at(s, 0).X, at(s, 0).Y, at(s, 22).X, at(s, 22).Y, C(Ramp.Steel, 2), 1);
                    g.Line(at(from, 22).X, at(from, 22).Y, at(to, 22).X, at(to, 22).Y, C(Ramp.Steel, 3), 2);
                    g.Line(at(from, 8).X, at(from, 8).Y, at(to, 8).X, at(to, 8).Y, C(Ramp.Steel, 1), 1);
                    g.Line(at(from + 0.2, 19).X, at(from + 0.2, 19).Y, at(from + 0.45, 13).X, at(from + 0.45, 13).Y, Pal.Light(C(Ramp.Glass, 3), 0.5), 1);
                }));
                return true;
            }
            if (t.Kind != PoliceThing.MirrorWall && t.Kind != PoliceThing.Counter && t.Kind != PoliceThing.RadioDesk && t.Kind != PoliceThing.Desk && t.Kind != PoliceThing.Dog) return false;
            RoomThing tt = t;
            Sprite sp = RoomSprite("pol" + t.Kind + "_" + t.Seed, delegate { return MakePoliceThing(tt); });
            int sx = g.X(t.I0, t.J0) - sp.Ax, sy = g.Y(t.I0, t.J0, 0) - sp.Ay;
            items.Add(Mk(ItemKind.Prop, box, sx - 6, sy - 14, sx + sp.Bmp.Width + 6, sy + sp.Bmp.Height + 4, delegate(Px p)
            {
                p.G.DrawImageUnscaled(sp.Bmp, sx, sy);
                if (tt.Kind == PoliceThing.MirrorWall)
                {
                    // a lamp over the mirror, red while a statement is taken
                    bool busy = station.People.Exists(delegate(RoomPerson q) { return q.State == "telling"; });
                    p.R(g.X(tt.I1 - 0.3, tt.J1) - 1, g.Y(tt.I1 - 0.3, tt.J1, 25) - 2, 3, 3, busy ? Pal.NeonRed : C(Ramp.Dark, 2));
                    g.Line(g.X(0.5, tt.J1), g.Y(0.5, tt.J1, 17), g.X(1.0, tt.J1), g.Y(1.0, tt.J1, 12), Pal.Light(C(Ramp.Glass, 3), 0.4), 1);
                }
                else if (tt.Kind == PoliceThing.Counter)
                {
                    double j = tt.J1 - 2.0 / 24.0;
                    Glaze(p.G, C(Ramp.Glass, 3), 44, g.Pt(tt.I0, j, 23), g.Pt(tt.I1, j, 23), g.Pt(tt.I1, j, 12), g.Pt(tt.I0, j, 12));
                    for (double i = tt.I0 + 0.5; i < tt.I1 - 0.4; i += 1.2) g.Line(g.X(i, j), g.Y(i, j, 21), g.X(i + 0.3, j), g.Y(i + 0.3, j, 14), Pal.Light(C(Ramp.Glass, 3), 0.5), 1);
                }
                else if (tt.Kind == PoliceThing.RadioDesk)
                {
                    if (!station.OnTheRadio) return;
                    int x = g.X(15.4, 1.9), y = g.Y(15.4, 1.9, 24);
                    for (int k = 0; k < 3; k++)
                        if ((f.Ms / 220) % 4 > k) { p.R(x + 7 + k * 3, y - 3 - k, 1, 3 + k * 2, Pal.NeonYellow); p.R(x - 8 - k * 3, y - 3 - k, 1, 3 + k * 2, Pal.NeonYellow); }
                }
                else if (tt.Kind == PoliceThing.Desk)
                {
                    // the lamp of the screen while somebody works there
                    bool at = station.People.Exists(delegate(RoomPerson q) { return q.Arrived && q.Spot != null && q.Spot.Group == "desk" && q.Spot.Index == tt.Seed; });
                    if (at && (f.Ms / 300 + tt.Seed) % 5 != 0) p.R(g.X(tt.I0 + 0.55, tt.J0 + 0.28), g.Y(tt.I0 + 0.55, tt.J0 + 0.28, 21), 2, 1, Pal.NeonGreen);
                }
                else
                {
                    // the tail of the dog moves now and then
                    long beat = (f.Ms / 180) % 24;
                    int wag = beat < 6 ? (int)(beat % 2) * 2 : 0;
                    int x = g.X(tt.I0 + 0.12, tt.J1 - 0.35), y = g.Y(tt.I0 + 0.12, tt.J1 - 0.35, 3);
                    p.R(x - 3, y - wag, 4, 2, C(Ramp.Wood, 0)); p.R(x - 4, y - 1 - wag, 2, 2, C(Ramp.Dark, 1));
                }
            }));
            return true;
        }
    }
}
