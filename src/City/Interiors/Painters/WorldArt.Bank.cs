// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The bank inside: its floor, the things on its far walls, its furniture and what moves in it.
    static partial class WorldArt
    {
        sealed class BankStyle : RoomStyle
        {
            public override void Floor(Iso g, Interior r)
            {
                for (int j = 0; j < r.D; j++) for (int i = 0; i < r.W; i++) BankFloor(g, i, j);
                BankFloorAreas(g, r);
            }
            public override void Wall(Iso g, Interior r, WallThing w) { BankWallThing(g, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { BankLiveWalls(p, g, (BankLife)life, f); }
            public override bool Moving(List<Item> items, Iso g, InteriorLife life, RoomThing t, Box3 box, AnimFrame f) { return BankThingItem(items, g, (BankLife)life, t, box, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeBankThing(t); }
            public override int Look(RoomPerson q) { return q.Role == BankLife.Guard ? 3 : (q.Role == BankLife.Boss ? 5 : (q.Role == BankLife.Customer ? 0 : 4)); }
        }

        // ---------- the floor ----------

        /// <summary>Pale marble in two tones with veins.</summary>
        static void BankFloor(Iso g, int i, int j)
        {
            bool dark = ((i + j) & 1) == 1;
            g.Top(i, j, 0, 1, 1, C(dark ? Ramp.Stone : Ramp.Cream, dark ? 2 : 3));
            g.Line(g.X(i, j), g.Y(i, j, 0), g.X(i + 1, j), g.Y(i + 1, j, 0), C(Ramp.Stone, 1), 1);
            g.Line(g.X(i, j), g.Y(i, j, 0), g.X(i, j + 1), g.Y(i, j + 1, 0), C(Ramp.Stone, 1), 1);
            int h = City.Hash(i, j, 91);
            double vi = i + 0.15 + (h % 40) / 100.0, vj = j + 0.2 + ((h >> 8) % 40) / 100.0;
            g.Line(g.X(vi, vj), g.Y(vi, vj, 0), g.X(vi + 0.3, vj + 0.12), g.Y(vi + 0.3, vj + 0.12, 0), C(Ramp.Stone, dark ? 3 : 2), 1);
        }

        /// <summary>The floors that are not marble: boards behind the counter, steel plates in the vault, a carpet for the manager, the mat at the door, and the line one waits behind.</summary>
        static void BankFloorAreas(Iso g, Interior r)
        {
            g.Top(0, 0, 0, 11.0, BankInterior.VaultFrontJ - 0.8, C(Ramp.Wood, 3));
            for (double j = 0.4; j < BankInterior.VaultFrontJ - 0.8; j += 0.45) g.Line(g.X(0, j), g.Y(0, j, 0), g.X(11, j), g.Y(11, j, 0), C(Ramp.Wood, 2), 1);
            for (int k = 0; k < 22; k++) { double i = 0.4 + k * 0.5, j = 0.45 * (1 + City.Hash(k, 3, 5) % 6); if (j < 3.4) g.Line(g.X(i, j), g.Y(i, j, 0), g.X(i, j + 0.45), g.Y(i, j + 0.45, 0), C(Ramp.Wood, 2), 1); }
            g.Top(11.2, 0, 0, 4.8, BankInterior.VaultFrontJ, C(Ramp.Steel, 1));
            for (double i = 11.2; i < 16; i += 0.8)
                for (double j = 0; j < BankInterior.VaultFrontJ - 0.1; j += 0.87)
                {
                    g.Line(g.X(i, j), g.Y(i, j, 0), g.X(Math.Min(16, i + 0.8), j), g.Y(Math.Min(16, i + 0.8), j, 0), C(Ramp.Steel, 0), 1);
                    g.Line(g.X(i, j), g.Y(i, j, 0), g.X(i, j + 0.87), g.Y(i, j + 0.87, 0), C(Ramp.Steel, 0), 1);
                    g.P.P(g.X(i + 0.12, j + 0.12), g.Y(i + 0.12, j + 0.12, 0), C(Ramp.Steel, 3));
                }
            g.Top(11.3, 8.55, 0, 4.7, 3.45, C(Ramp.Red, 0));
            g.Top(11.55, 8.8, 0, 4.2, 2.95, C(Ramp.Red, 1));
            for (double i = 11.9; i < 15.6; i += 0.5) for (double j = 9.1; j < 11.6; j += 0.5) g.P.P(g.X(i, j), g.Y(i, j, 0), C(Ramp.Yellow, 1));
            g.Top(r.DoorFrom, r.D - 0.85, 0, r.DoorTo - r.DoorFrom, 0.85, C(Ramp.Green, 0));
            g.Top(r.DoorFrom + 0.15, r.D - 0.72, 0, r.DoorTo - r.DoorFrom - 0.3, 0.6, C(Ramp.Green, 1));
            foreach (double[] sheet in new[] { new[] { 1.2, 2.15 }, new[] { 3.6, 1.9 }, new[] { 3.95, 1.45 }, new[] { 5.55, 1.7 }, new[] { 7.95, 2.1 }, new[] { 5.2, 1.35 } })       // sheets that fell on the floor
                g.Top(sheet[0], sheet[1], 0, 0.2, 0.28, C(Ramp.White, 3));
            for (double i = 1.7; i < 9.7; i += 0.5) g.Line(g.X(i, 5.55), g.Y(i, 5.55, 0), g.X(i + 0.28, 5.55), g.Y(i + 0.28, 5.55, 0), C(Ramp.Yellow, 2), 2);
        }

        // ---------- the far walls ----------

        static Point[] WallQuad(Iso g, bool north, double a, double b, double z0, double z1)
        {
            return north ? new[] { g.Pt(a, 0, z1), g.Pt(b, 0, z1), g.Pt(b, 0, z0), g.Pt(a, 0, z0) } : new[] { g.Pt(0, a, z1), g.Pt(0, b, z1), g.Pt(0, b, z0), g.Pt(0, a, z0) };
        }

        /// <summary>Writes on a far wall, from the column col of the thing's left end, so many pixels below its top.</summary>
        static void OnWall(Iso g, WallThing w, string text, int col, int down, int rgb, int xs)
        {
            if (w.North) g.WallText(text, g.X(w.A, 0), g.Y(w.A, 0, w.Z1) + down, col, rgb, xs, false);
            else g.WallText(text, g.X(0, w.B), g.Y(0, w.B, w.Z1) + down, col, rgb, xs, true);
        }

        static void BankWallThing(Iso g, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            int cols = (int)Math.Round((w.B - w.A) * Iso.HW);
            switch (w.Kind)
            {
                case BankThing.Window:                                           // the frame; what is outside is drawn every picture
                    quad(w.A - 0.08, w.B + 0.08, w.Z0 - 2, w.Z1 + 2, C(Ramp.White, 2));
                    quad(w.A - 0.15, w.B + 0.15, w.Z0 - 4, w.Z0 - 2, C(Ramp.White, 3));
                    break;
                case BankThing.Sign:
                    quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Yellow, 2));
                    quad(w.A + 0.06, w.B - 0.06, w.Z0 + 1.5, w.Z1 - 1.5, C(Ramp.Blue, 1));
                    OnWall(g, w, Loc.T("BANK"), (cols - PixelFont.Width(Loc.T("BANK")) * 2) / 2, 6, C(Ramp.Yellow, 3), 2);
                    break;
                case BankThing.Display:
                    quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Dark, 2));
                    quad(w.A + 0.05, w.B - 0.05, w.Z0 + 1.5, w.Z1 - 1.5, 0x0C0E14);
                    break;
                case BankThing.Clock:
                    quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Wood, 1));
                    quad(w.A + 0.06, w.B - 0.06, w.Z0 + 1.5, w.Z1 - 1.5, C(Ramp.White, 3));
                    break;
                case BankThing.Poster:
                    quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.White, 3));
                    quad(w.A + 0.08, w.B - 0.08, w.Z0 + 2, w.Z1 - 2, C(Ramp.Orange, 2));
                    quad(w.A + 0.2, w.B - 0.2, w.Z0 + 4, w.Z0 + 9, C(Ramp.White, 2));
                    OnWall(g, w, "%", cols / 2 - 3, 6, C(Ramp.White, 3), 2);
                    break;
                case BankThing.AtmSign:
                    quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Blue, 2));
                    quad(w.A + 0.05, w.B - 0.05, w.Z0 + 1, w.Z1 - 1, C(Ramp.Blue, 1));
                    OnWall(g, w, "ATM", (cols - PixelFont.Width("ATM") * 2) / 2, 3, C(Ramp.White, 3), 2);
                    break;
                case BankThing.Camera:                                           // its red light is drawn every picture
                    quad(w.A, w.B, w.Z0 + 2, w.Z1, C(Ramp.Dark, 1));
                    quad(w.A + 0.1, w.A + 0.2, w.Z0, w.Z0 + 2, C(Ramp.Steel, 1));
                    break;
            }
        }

        static void BankLiveWalls(Px p, Iso g, BankLife bank, AnimFrame f)
        {
            double hour = f.Hour;
            foreach (WallThing w in bank.Room.Walls)
            {
                if (w.Kind == BankThing.Window) Outlook(g, w, hour);
                else if (w.Kind == BankThing.Display)
                {
                    int cols = (int)Math.Round((w.B - w.A) * Iso.HW);
                    bool fresh = bank.Time - bank.CalledAt < 3.0 && (f.Ms / 250) % 2 == 0;
                    string number = bank.CalledTicket == 0 ? "---" : "A" + bank.CalledTicket.ToString("000");
                    string window = bank.CalledTicket == 0 ? Loc.T("QUEUE") : Loc.T("COUNTER") + " " + bank.CalledWindow;
                    OnWall(g, w, number, (cols - PixelFont.Width(number)) / 2, 3, fresh ? 0xFFFFFF : Pal.NeonRed, 1);
                    OnWall(g, w, window, (cols - PixelFont.Width(window)) / 2, 10, Pal.NeonYellow, 1);
                }
                else if (w.Kind == BankThing.Clock) ClockHands(p, g, w, hour);
                else if (w.Kind == BankThing.Camera)
                {
                    bool on = f.Ms % 4000 < 700;                                 // a slow blink
                    int x = g.X(0, w.A + 0.08), y = g.Y(0, w.A + 0.08, w.Z1 - 3);
                    if (on) LampGlow(p.G, x + 1, y + 1, 5, 150);
                    p.R(x, y, 2, 2, on ? Pal.NeonRed : 0x4A1418);
                }
            }
        }

        /// <summary>The hands and the four marks of a clock on a far wall.</summary>
        static void ClockHands(Px p, Iso g, WallThing w, double hour)
        {
            double m = (w.A + w.B) / 2, z = (w.Z0 + w.Z1) / 2;
            int cx = w.North ? g.X(m, 0) : g.X(0, m), cy = w.North ? g.Y(m, 0, z) : g.Y(0, m, z), lean = w.North ? 1 : -1;      // the face lies in its wall
            double ha = (hour % 12) / 12 * Math.PI * 2, ma = (hour * 60 % 60) / 60 * Math.PI * 2;
            g.Line(cx, cy, cx + (int)Math.Round(Math.Sin(ha) * 3), cy - (int)Math.Round(Math.Cos(ha) * 3) + lean * (int)Math.Round(Math.Sin(ha) * 1.5), 0x20242E, 1);
            g.Line(cx, cy, cx + (int)Math.Round(Math.Sin(ma) * 5), cy - (int)Math.Round(Math.Cos(ma) * 5) + lean * (int)Math.Round(Math.Sin(ma) * 2.5), 0x20242E, 1);
            for (int k = 0; k < 4; k++) { double a = k * Math.PI / 2; p.P(cx + (int)Math.Round(Math.Sin(a) * 6), cy - (int)Math.Round(Math.Cos(a) * 6) + lean * (int)Math.Round(Math.Sin(a) * 3), 0x20242E); }
        }

        /// <summary>What one sees through a window: the sky of the hour and the roofs of the city, their windows lit at night.</summary>
        static void Outlook(Iso g, WallThing w, double hour)
        {
            bool night = hour < 6 || hour >= 19.5, dusk = !night && (hour < 7.5 || hour >= 17.5);
            int top = night ? 0x1A2448 : (dusk ? 0xF0A060 : 0x8CC8F0), low = night ? 0x2C3A66 : (dusk ? 0xF8D090 : 0xC4E4F8), city = night ? 0x141A2E : (dusk ? 0x8A5A5A : 0x8FA4BC);
            double mid = w.Z0 + (w.Z1 - w.Z0) * 0.45;
            g.Poly(low, WallQuad(g, w.North, w.A, w.B, w.Z0, mid));
            g.Poly(top, WallQuad(g, w.North, w.A, w.B, mid, w.Z1));
            int n = 0;
            for (double s = w.A; s < w.B - 0.05; s += 0.35, n++)
            {
                double b = Math.Min(w.B, s + 0.32), h = 4 + City.Hash((int)(w.A * 10) + n, w.North ? 1 : 2, 17) % 12;
                g.Poly(city, WallQuad(g, w.North, s, b, w.Z0, w.Z0 + h));
                if (night && n % 2 == 0)
                {
                    double at = s + 0.1;
                    g.P.P(w.North ? g.X(at, 0) : g.X(0, at), (w.North ? g.Y(at, 0, w.Z0 + h - 3) : g.Y(0, at, w.Z0 + h - 3)), Pal.WarmLight);
                }
            }
            for (double s = w.A; s <= w.B + 0.001; s += (w.B - w.A) / 3)
            {
                Point a = w.North ? g.Pt(s, 0, w.Z0) : g.Pt(0, s, w.Z0), b = w.North ? g.Pt(s, 0, w.Z1) : g.Pt(0, s, w.Z1);
                g.Line(a.X, a.Y, b.X, b.Y, C(Ramp.White, 2), 1);
            }
            Point c = w.North ? g.Pt(w.A, 0, mid + 4) : g.Pt(0, w.A, mid + 4), d = w.North ? g.Pt(w.B, 0, mid + 4) : g.Pt(0, w.B, mid + 4);
            g.Line(c.X, c.Y, d.X, d.Y, C(Ramp.White, 2), 1);
        }

        // ---------- the things that are drawn every picture ----------

        static bool BankThingItem(List<Item> items, Iso g, BankLife bank, RoomThing t, Box3 box, AnimFrame f)
        {
            if (t.Kind == BankThing.Counter)
            {
                RoomThing tt = t;
                Sprite s = RoomSprite("bankcounter", delegate { return MakeBankThing(tt); });
                int sx = g.X(t.I0, t.J0) - s.Ax, sy = g.Y(t.I0, t.J0, 0) - s.Ay;
                items.Add(Mk(ItemKind.Prop, box, sx, sy, sx + s.Bmp.Width, sy + s.Bmp.Height, delegate(Px p)
                {
                    p.G.DrawImageUnscaled(s.Bmp, sx, sy);
                    double j = tt.J1 - 2.2 / 24.0;                                                   // the glass at the front of the counter
                    Glaze(p.G, C(Ramp.Glass, 3), 46, g.Pt(tt.I0, j, 23), g.Pt(tt.I1, j, 23), g.Pt(tt.I1, j, 11), g.Pt(tt.I0, j, 11));
                    for (int k = 0; k < 4; k++)
                    {
                        double i = BankInterior.WindowI[k];
                        g.Line(g.X(i - 0.6, j), g.Y(i - 0.6, j, 21), g.X(i - 0.25, j), g.Y(i - 0.25, j, 13), Pal.Light(C(Ramp.Glass, 3), 0.5), 1);                    // a glint
                        bool busy = bank.Serving(k) != null && !bank.Serving(k).Leaving;
                        p.R(g.X(i + 0.28, j) - 1, g.Y(i + 0.28, j, 28) - 1, 3, 3, busy ? Pal.NeonRed : Pal.NeonGreen);
                    }
                }));
                return true;
            }
            if (t.Kind == BankThing.GlassI || t.Kind == BankThing.GlassJ)
            {
                bool alongI = t.Kind == BankThing.GlassI;
                double a0 = alongI ? t.I0 : t.J0, a1 = alongI ? t.I1 : t.J1, across = alongI ? t.CJ : t.CI;
                for (double a = a0; a < a1 - 0.01; a += 1.0)                                          // a pane a tile wide, each sorted by itself
                {
                    double from = a, to = Math.Min(a1, a + 1.0);
                    Box3 bb = alongI ? new Box3(from, to, t.J0, t.J1, 0, t.Z1) : new Box3(t.I0, t.I1, from, to, 0, t.Z1);
                    items.Add(MkBox(g, ItemKind.Prop, bb, delegate(Px p)
                    {
                        Func<double, double, Point> at = delegate(double s, double z) { return alongI ? g.Pt(s, across, z) : g.Pt(across, s, z); };
                        Glaze(p.G, C(Ramp.Glass, 3), 42, at(from, 29), at(to, 29), at(to, 1), at(from, 1));
                        Glaze(p.G, C(Ramp.White, 3), 70, at(from, 14), at(to, 14), at(to, 10), at(from, 10));
                        foreach (double s in new[] { from, to }) g.Line(at(s, 0).X, at(s, 0).Y, at(s, 30).X, at(s, 30).Y, C(Ramp.Steel, 2), 1);
                        g.Line(at(from, 30).X, at(from, 30).Y, at(to, 30).X, at(to, 30).Y, C(Ramp.Steel, 3), 2);
                        g.Line(at(from, 1).X, at(from, 1).Y, at(to, 1).X, at(to, 1).Y, C(Ramp.Steel, 1), 1);
                        g.Line(at(from + 0.2, 24).X, at(from + 0.2, 24).Y, at(from + 0.45, 17).X, at(from + 0.45, 17).Y, Pal.Light(C(Ramp.Glass, 3), 0.5), 1);
                    }));
                }
                return true;
            }
            if (t.Kind == BankThing.VaultDoor)
            {
                RoomThing tt = t; double open = bank.VaultOpen;
                Sprite wall = RoomSprite("bankvaultmouth", delegate { return VaultMouth(tt); });
                int sx = g.X(t.I0, t.J0) - wall.Ax, sy = g.Y(t.I0, t.J0, 0) - wall.Ay;
                items.Add(Mk(ItemKind.Prop, box, sx, sy, sx + wall.Bmp.Width, sy + wall.Bmp.Height, delegate(Px p) { p.G.DrawImageUnscaled(wall.Bmp, sx, sy); }));
                // the door itself, in front of the wall: it swings out over the floor
                int x0 = g.X(t.I0 - 0.9, t.J1) - 6, x1 = g.X(t.I1 + 0.2, t.J0) + 6, y0 = g.Y(t.I0, t.J0, 46), y1 = g.Y(t.I1, t.J1 + 1.2, 0) + 6;
                items.Add(Mk(ItemKind.Prop, new Box3(t.I0, t.I1, t.J1, t.J1 + 0.2, 0, t.Z1), x0, y0, x1, y1, delegate(Px p) { VaultDoorPicture(p, g, tt, open); }));
                return true;
            }
            if (t.Kind == BankThing.GlassDoor)
            {
                RoomThing tt = t; double slid = bank.OfficeDoor * (t.I1 - t.I0 - 0.08);
                // the frame stays: two posts and the head of the opening
                items.Add(MkBox(g, ItemKind.Prop, new Box3(t.I0, t.I1, t.J0, t.J1, 30, 33), delegate(Px p)
                {
                    Point a = g.Pt(tt.I0, tt.CJ, 31), b = g.Pt(tt.I1, tt.CJ, 31);
                    g.Line(a.X, a.Y, b.X, b.Y, C(Ramp.Steel, 3), 3);
                }));
                items.Add(MkBox(g, ItemKind.Prop, new Box3(t.I0 - slid, t.I1 - slid, t.J1, t.J1 + 0.04, 0, 29), delegate(Px p)
                {
                    double from = tt.I0 - slid, to = tt.I1 - slid, across = tt.J1;
                    Func<double, double, Point> at = delegate(double s, double z) { return g.Pt(s, across, z); };
                    Glaze(p.G, C(Ramp.Glass, 2), 66, at(from, 29), at(to, 29), at(to, 1), at(from, 1));
                    foreach (double s in new[] { from, to }) g.Line(at(s, 0).X, at(s, 0).Y, at(s, 29).X, at(s, 29).Y, C(Ramp.Steel, 3), 2);
                    g.Line(at(from, 29).X, at(from, 29).Y, at(to, 29).X, at(to, 29).Y, C(Ramp.Steel, 3), 2);
                    g.Line(at(from, 2).X, at(from, 2).Y, at(to, 2).X, at(to, 2).Y, C(Ramp.Steel, 2), 3);
                    Point h0 = at(to - 0.18, 17), h1 = at(to - 0.18, 9);
                    g.Line(h0.X, h0.Y, h1.X, h1.Y, C(Ramp.Yellow, 3), 2);                                          // the handle
                    g.Line(at(from + 0.2, 25).X, at(from + 0.2, 25).Y, at(from + 0.55, 15).X, at(from + 0.55, 15).Y, Pal.Light(C(Ramp.Glass, 3), 0.5), 1);
                }));
                return true;
            }
            if (t.Kind == BankThing.Atm || t.Kind == BankThing.Copier)
            {
                RoomThing tt = t; BankLife life = bank; AnimFrame frame = f;
                Sprite s = RoomSprite("bank" + t.Kind + "_" + t.Seed, delegate { return MakeBankThing(tt); });
                int sx = g.X(t.I0, t.J0) - s.Ax, sy = g.Y(t.I0, t.J0, 0) - s.Ay;
                items.Add(Mk(ItemKind.Prop, box, sx - 8, sy - 6, sx + s.Bmp.Width + 8, sy + s.Bmp.Height + 6, delegate(Px p)
                {
                    p.G.DrawImageUnscaled(s.Bmp, sx, sy);
                    if (tt.Kind == BankThing.Atm) CashMachineLive(p, g, life, tt, frame); else CopierLive(p, g, tt, frame);
                }));
                return true;
            }
            return false;
        }

        /// <summary>
        /// The screen and the slots of a cash machine (its front is the side towards +i). Nobody there: the screen rolls a slow band. Somebody there: the card goes in,
        /// the secret number is typed, the machine works, the notes come out and last the card.
        /// </summary>
        static void CashMachineLive(Px p, Iso g, BankLife bank, RoomThing t, AnimFrame f)
        {
            double face = t.I1 + 0.8 / 24.0, left = t.J1 - 4.0 / 24.0, right = t.J0 + 4.0 / 24.0, wide = left - right;
            RoomPerson user = bank.People.Find(delegate(RoomPerson q) { return q.Arrived && !q.Leaving && Math.Abs(q.J - t.CJ) < 0.3 && q.I < 1.6 && (q.State == "atm" || q.Guest != null); });
            Func<double, double, Point> at = delegate(double along, double z) { return g.Pt(face, left - along * wide, z); };           // along: 0 at the left of the screen, 1 at the right
            Action<double, double, double, double, int> bar = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, at(a, z1), at(b, z1), at(b, z0), at(a, z0)); };
            if (user == null)
            {
                double roll = (f.Ms / 90 + t.Seed * 13) % 40 / 40.0;
                bar(0.1, 0.9, 14 + roll * 4, 14.8 + roll * 4, 0xE8FFF8);
                bar(0.2, 0.8, 17.6, 18.4, C(Ramp.Blue, 1));
                return;
            }
            double since = user.Stood, left_ = user.Wait;
            bar(0.0, 1.0, 13.5, 19, C(Ramp.Blue, 1));
            double cardJ = t.J1 - 5.2 / 24.0;
            Action<double> card = delegate(double stick)                                                         // the card standing out of its slot
            {
                if (stick <= 0.01) return;
                double to = t.I1 + (0.6 + stick * 4) / 24.0;
                g.Poly(C(Ramp.White, 3), g.Pt(t.I1 + 0.6 / 24, cardJ - 0.05, 11.4), g.Pt(to, cardJ - 0.05, 11.4), g.Pt(to, cardJ + 0.05, 11.4), g.Pt(t.I1 + 0.6 / 24, cardJ + 0.05, 11.4));
                Point tip = g.Pt(to, cardJ, 11.4); p.R(tip.X - 1, tip.Y - 1, 2, 2, C(Ramp.Yellow, 3));
            };
            if (since < 1.4)
            {
                card(1 - since / 1.4);
                bar(0.25, 0.75, 16, 17, 0xE8FFF8);
                bar(0.4, 0.6, 14.2, 15, C(Ramp.Yellow, 3));
            }
            else if (since < 3.6 || left_ <= 0)
            {
                int typed = Math.Min(4, (int)((since - 1.4) / 0.5) + 1);
                bar(0.15, 0.85, 17.2, 18, 0xA8D8FF);
                for (int k = 0; k < typed; k++) { Point dot = at(0.2 + k * 0.2, 15); p.R(dot.X - 1, dot.Y - 1, 2, 2, 0xFFFFFF); }
                if (f.Ms / 160 % 2 == 0) { Point key = g.Pt(t.I1 + 2.6 / 24, t.J0 + (6 + (f.Ms / 320 % 3) * 3) / 24.0, 10.4); p.R(key.X - 1, key.Y - 1, 2, 1, C(Ramp.Yellow, 3)); }
            }
            else if (left_ > 2.8)
            {
                for (int k = 0; k < 5; k++) bar(0.12 + k * 0.16, 0.22 + k * 0.16, 15.4, 16.8, (f.Ms / 150) % 5 == k ? 0xFFFFFF : C(Ramp.Sea, 2));
            }
            else
            {
                bar(0.15, 0.85, 14.4, 18.2, C(Ramp.Green, 1));
                bar(0.3, 0.7, 15.8, 16.8, 0xFFFFFF);
                if (left_ > 1.0)
                {
                    double come = Math.Min(1, (2.8 - left_) / 0.9), to = t.I1 + (0.4 + come * 5.5) / 24.0;         // the notes slide out of the lower slot
                    for (int k = 0; k < 2; k++)
                        g.Poly(C(Ramp.Green, 3 - k), g.Pt(t.I1 + 0.4 / 24, t.J0 + (3.6 + k * 0.7) / 24, 5 - k * 0.7), g.Pt(to, t.J0 + (3.6 + k * 0.7) / 24, 5 - k * 0.7),
                               g.Pt(to, t.J0 + (7.4 + k * 0.7) / 24, 5 - k * 0.7), g.Pt(t.I1 + 0.4 / 24, t.J0 + (7.4 + k * 0.7) / 24, 5 - k * 0.7));
                }
                else card(1 - left_);
            }
        }

        /// <summary>The copier at work every so often: the light runs to and fro under the glass, sheets come out into the tray, the little lamp blinks.</summary>
        static void CopierLive(Px p, Iso g, RoomThing t, AnimFrame f)
        {
            long turn = f.Ms % 11000;
            double h = t.Z1, deep = (t.J1 - t.J0) * 24, len = (t.I1 - t.I0) * 24;
            if (turn >= 6500) return;                                                                            // resting
            double sweep = (turn % 1300) / 1300.0, along = sweep < 0.5 ? sweep * 2 : 2 - sweep * 2;
            double i = t.I0 + (2 + along * (len - 11)) / 24.0;
            Point a = g.Pt(i, t.J0 + 1.5 / 24, h + 0.9), b = g.Pt(i, t.J0 + (deep - 2.5) / 24, h + 0.9);
            LampGlow(p.G, (a.X + b.X) / 2, (a.Y + b.Y) / 2, 8, 130);
            g.Line(a.X, a.Y, b.X, b.Y, 0x9CFFC8, 2);
            double out_ = (turn % 1300) / 1300.0, edge = t.I1 + (-1.5 + out_ * 5) / 24.0;                          // a sheet on its way into the tray
            g.Poly(C(Ramp.White, 3), g.Pt(t.I1 - 2.0 / 24, t.J0 + 3.0 / 24, 11.8), g.Pt(edge, t.J0 + 3.0 / 24, 11.8), g.Pt(edge, t.J0 + (deep - 4) / 24, 11.8), g.Pt(t.I1 - 2.0 / 24, t.J0 + (deep - 4) / 24, 11.8));
            Point lamp = g.Pt(t.I0 + (len - 4.8) / 24, t.J0 + (deep - 1.2) / 24, h + 0.4);
            if (turn / 220 % 2 == 0) p.R(lamp.X - 1, lamp.Y - 1, 2, 2, Pal.NeonYellow);
        }

        /// <summary>
        /// The front wall of the vault where its door is: as high as the rest, with a round mouth the door fits and a collar of steel with bolts round it. It is put
        /// together of upright slices a pixel wide, so the mouth shows the thickness of the wall.
        /// </summary>
        static Sprite VaultMouth(RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            const double zc = 18, mouth = 17.2, collar = 20.4;
            double mid = w / 2;
            RayScene s = new RayScene();
            RMat concrete = RMat.Of(Ramp.Concrete), cap = RMat.Of(Ramp.Stone), steel = RMat.Of(Ramp.Steel), bolt = RMat.Of(Ramp.Steel, -1);
            concrete.NoOutline = cap.NoOutline = true;
            for (double u = 0; u < w - 0.01; u += 1)
            {
                double to = Math.Min(w, u + 1), d = Math.Abs((u + to) / 2 - mid);
                double inner = d < mouth ? Math.Sqrt(mouth * mouth - d * d) : -1, outer = d < collar ? Math.Sqrt(collar * collar - d * d) : -1;
                if (inner < 0) s.Box(concrete, u, to, 0, v, 0, h - 2);
                else
                {
                    if (zc - inner > 0.05) s.Box(concrete, u, to, 0, v, 0, zc - inner);
                    if (zc + inner < h - 2) s.Box(concrete, u, to, 0, v, zc + inner, h - 2);
                }
                s.Box(cap, u, to, -0.4, v + 0.4, h - 2, h);
                if (outer < 0) continue;
                double low = Math.Max(0, zc - outer), high = Math.Min(h - 2, zc + outer);
                if (inner < 0) s.Box(steel, u, to, v, v + 1.2, low, high);
                else
                {
                    if (zc - inner > low + 0.05) s.Box(steel, u, to, v, v + 1.2, low, zc - inner);
                    if (high > zc + inner + 0.05) s.Box(steel, u, to, v, v + 1.2, zc + inner, high);
                }
            }
            for (int k = 0; k < 12; k++)
            {
                double a = k * Math.PI / 6 + Math.PI / 12, u = mid + Math.Cos(a) * (mouth + collar) / 2, z = zc + Math.Sin(a) * (mouth + collar) / 2;
                if (z > 0.5 && z < h - 3) s.Box(bolt, u - 0.8, u + 0.8, v + 1.2, v + 1.8, z - 0.8, z + 0.8);
            }
            return s.Render(true);
        }

        /// <summary>The round steel door of the vault; its wheel turns first, then it swings out on the hinge at its left.</summary>
        static void VaultDoorPicture(Px p, Iso g, RoomThing t, double open)
        {
            double j = t.J1 + 0.02, width = (t.I1 - t.I0) * 24, ac = width / 2, zc = 18, radius = 17.2;
            double swing = Math.Max(0, open - 0.25) / 0.75 * 1.45, hinge = ac - radius;
            Func<double, double, double, Point> at = delegate(double a, double z, double thick)
            {
                double d = a - hinge, ax = hinge + d * Math.Cos(swing), outward = d * Math.Sin(swing) + thick;
                return g.Pt(t.I0 + ax / 24.0, j + outward / 24.0, z);
            };
            Func<double, double, Point[]> disc = delegate(double r, double thick)
            {
                Point[] pts = new Point[24];
                for (int k = 0; k < 24; k++) { double an = k * Math.PI / 12; pts[k] = at(ac + r * Math.Cos(an), zc + r * Math.Sin(an), thick); }
                return pts;
            };
            g.Poly(C(Ramp.Dark, 1), disc(radius, 0));
            g.Poly(C(Ramp.Steel, 1), disc(radius, 2.4));
            g.Poly(C(Ramp.Steel, 2), disc(radius - 2, 2.6));
            g.Poly(C(Ramp.Steel, 3), disc(radius - 5.5, 2.8));
            g.Poly(C(Ramp.Steel, 2), disc(radius - 7, 3.0));
            for (int k = 0; k < 10; k++) { double an = k * Math.PI / 5; Point b = at(ac + (radius - 3.4) * Math.Cos(an), zc + (radius - 3.4) * Math.Sin(an), 3.1); p.R(b.X - 1, b.Y - 1, 2, 2, C(Ramp.Steel, 0)); }
            double turn = Math.Min(1, open / 0.25) * Math.PI * 1.2;
            Point hub = at(ac, zc, 4.4);
            for (int k = 0; k < 3; k++)
            {
                double an = turn + k * Math.PI / 3;
                Point a = at(ac - 7.5 * Math.Cos(an), zc - 7.5 * Math.Sin(an), 4.2), b = at(ac + 7.5 * Math.Cos(an), zc + 7.5 * Math.Sin(an), 4.2);
                g.Line(a.X, a.Y, b.X, b.Y, C(Ramp.Yellow, 2), 1);
                p.R(a.X - 1, a.Y - 1, 2, 2, C(Ramp.Yellow, 3)); p.R(b.X - 1, b.Y - 1, 2, 2, C(Ramp.Yellow, 3));
            }
            p.R(hub.X - 2, hub.Y - 2, 4, 4, C(Ramp.Yellow, 3));
        }

        // ---------- the furniture ----------

        /// <summary>One thing of the bank as a picture of solids; its far corner on the floor is the origin (u along i, v along j, in pixels).</summary>
        static Sprite MakeBankThing(RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            RayScene s = new RayScene();
            RMat wood = RMat.Of(Ramp.Wood), woodDark = RMat.Of(Ramp.Wood, -1), steel = RMat.Of(Ramp.Steel), dark = RMat.Of(Ramp.Dark, 1), white = RMat.Of(Ramp.White),
                 gold = RMat.Of(Ramp.Yellow), blue = RMat.Of(Ramp.Blue), red = RMat.Of(Ramp.Red), stone = RMat.Of(Ramp.Stone), paper = RMat.Of(Ramp.Cream, 1), concrete = RMat.Of(Ramp.Concrete);
            switch (t.Kind)
            {
                case BankThing.Counter:
                    {
                        s.Shadow(w / 2, v / 2 + 2, w / 2, v / 2 + 3);
                        s.Box(wood, 0, w, 4, v - 1, 0, 9);
                        for (double u = 4; u < w - 18; u += 24) s.Box(woodDark, u, u + 18, v - 1, v - 0.3, 2, 7);
                        s.Box(gold, 0, w, v - 1, v - 0.4, 0, 1.2);
                        s.Box(stone, -1, w + 1, 2, v + 1.5, 9, 11);
                        foreach (double wi in BankInterior.WindowI)
                        {
                            double u = (wi - t.I0) * 24;
                            s.Box(dark, u - 6, u + 6, 4, 6, 12, 18); s.Box(steel, u - 1, u + 1, 4.5, 5.5, 11, 12.4);
                            s.Box(paper, u + 7, u + 13, 9, 15, 11, 11.8);
                            s.Box(blue, u - 4, u + 4, v - 3.2, v - 1.8, 24, 31);
                        }
                        foreach (double b in new[] { 0.6, 48.0, 96.0, 144.0, w - 0.6 }) s.Box(steel, b - 0.7, b + 0.7, v - 2.9, v - 1.5, 11, 25);
                        s.Box(steel, 0, w, v - 2.8, v - 1.6, 23, 24.4);
                        Sprite sp = s.Render(true);
                        for (int k = 0; k < 4; k++) { double u = (BankInterior.WindowI[k] - t.I0) * 24; FaceText(sp, (k + 1).ToString(), u - 1.5, v - 1.6, 30, 0xFFFFFF, 1, false); }
                        return sp;
                    }
                case BankThing.Gate:
                    s.Box(wood, 1, w - 1, 0, v, 2, 9); s.Box(gold, 1, w - 1, 0, v, 9, 10);
                    for (double u = 4; u < w - 4; u += 7) s.Box(woodDark, u, u + 4, v, v + 0.5, 3, 7.5);
                    foreach (double u in new[] { 0.0, w - 1.6 }) s.Box(steel, u, u + 1.6, 0, v, 0, 11);
                    break;
                case BankThing.Atm:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 1, w / 2 + 2, v / 2 + 1);
                        s.Box(blue, 0, w, 0.5, v - 0.5, 0, 24); s.Box(dark, -0.2, w + 0.6, 0.2, v - 0.2, 24, 26.5);
                        s.Box(gold, w, w + 0.5, 2, v - 2, 20.5, 23.5);
                        s.Box(dark, w, w + 0.4, 2.5, v - 2.5, 12.5, 20);
                        s.Box(RMat.Lamp(t.Seed == 1 ? 0x8CD8FF : 0x7FE8C8), w + 0.4, w + 0.7, 4, v - 4, 13.5, 19);
                        s.Box(steel, w, w + 2.2, 4, v - 4, 8.5, 10);
                        for (int k = 0; k < 6; k++) s.Box(dark, w + 2.2, w + 2.5, 5 + (k % 3) * 3, 6.6 + (k % 3) * 3, 8.8 + (k / 3) * 0.1, 9.4 + (k / 3) * 0.1);
                        s.Box(RMat.Of(Ramp.Orange), w, w + 0.6, v - 7, v - 3.5, 10.8, 11.8);
                        s.Box(dark, w, w + 0.4, 3, 8, 4, 5.2);
                        Sprite sp = s.Render(true);
                        FaceText(sp, "ATM", w + 0.8, v - 4, 24.4, 0x20242E, 1, true);
                        return sp;
                    }
                case BankThing.Seat:
                    {
                        RMat seat = t.Seed == 1 ? red : blue;
                        s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                        foreach (double u in new[] { 1.0, w - 2.2 }) { s.Box(steel, u, u + 1.2, 1, 2.2, 0, 4); s.Box(steel, u, u + 1.2, v - 2.2, v - 1, 0, 4); }
                        s.Box(seat, 0, w, 0, v, 3.6, 6);
                        break;
                    }
                case BankThing.SeatBack:
                    {
                        RMat seat = t.Seed == 1 ? red : blue;
                        foreach (double u in new[] { 1.0, w - 2.2 }) s.Box(steel, u, u + 1.2, 0.4, v - 0.4, 0, 7);
                        s.Box(seat, 0, w, 0, v, 6.5, 13);
                        break;
                    }
                case BankThing.Kiosk:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 1, w / 2 + 2, v / 2 + 1);
                        s.Box(dark, 0, w, 0, v, 0, 2);
                        s.Box(red, 1.5, w - 1.5, 2, v - 2, 2, 18);
                        s.Box(steel, 1, w - 1, 1.5, v - 1.5, 18, 19.5);
                        s.Box(RMat.Lamp(0xFFF4C0), 3.5, w - 3.5, 3.5, v - 3.5, 19.5, 20.4);
                        s.Box(dark, 3.5, w - 3.5, v - 2, v - 1.6, 7, 8.2); s.Box(white, 5, w - 5, v - 1.7, v - 1.2, 4.5, 7.4);
                        // the face of it: a little lit screen with the picture of a ticket, and a round button
                        s.Box(dark, 2.6, w - 2.6, v - 2, v - 1.5, 10.4, 17);
                        s.Box(RMat.Lamp(0x8CD8FF), 3.4, w - 3.4, v - 1.5, v - 1.2, 11.2, 16.2);
                        s.Box(white, 4.6, w - 4.6, v - 1.2, v - 0.9, 12.2, 15.2); s.Box(red, 5.4, w - 5.4, v - 0.9, v - 0.7, 13.3, 14.1);
                        s.Sphere(gold, w / 2, v - 1.6, 9, 1.1);
                        break;
                    }
                case BankThing.Desk:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                    s.Box(woodDark, 1, 3, 1, v - 1, 0, 8); s.Box(woodDark, w - 3, w - 1, 1, v - 1, 0, 8);
                    s.Box(wood, 3, w - 3, v - 2.6, v - 1.4, 1.5, 8);
                    s.Box(wood, -0.5, w + 0.5, 0, v, 8, 10);
                    s.Box(dark, 6, 17, 3, 5, 11.4, 18.5); s.Box(steel, 10.5, 12.5, 3.4, 4.6, 10, 11.6);
                    s.Box(paper, 20, 27, 7, 13, 10, 10.7);
                    s.Box(RMat.Of(t.Seed == 1 ? Ramp.Green : Ramp.Orange), w - 7, w - 4, 3, 6, 10, 13.5);
                    break;
                case BankThing.Chair:
                    {
                        double mid = w / 2;
                        s.Box(dark, mid - 3.5, mid + 3.5, v + 1.5, v + 8, 0, 1.2);
                        s.Box(steel, mid - 0.8, mid + 0.8, v + 3.5, v + 5.2, 1.2, 5);
                        s.Box(dark, 1, w - 1, v, v + 9, 5, 7);
                        s.Box(steel, mid - 0.8, mid + 0.8, 0.6, v, 5, 9);
                        s.Box(h > 16 ? RMat.Of(Ramp.Red, -1) : dark, 1.5, w - 1.5, 0, v - 0.5, 8, h);
                        break;
                    }
                case BankThing.VaultWallI:
                case BankThing.VaultWallJ:
                    {
                        bool alongI = t.Kind == BankThing.VaultWallI;
                        s.Box(concrete, 0, w, 0, v, 0, h - 2); s.Box(stone, -0.4, w + 0.4, -0.4, v + 0.4, h - 2, h);
                        double len = alongI ? w : v;
                        for (double a = 12; a < len - 4; a += 20)
                        {
                            if (alongI) s.Box(RMat.Of(Ramp.Concrete, -1), a, a + 0.8, v, v + 0.4, 2, h - 4);
                            else s.Box(RMat.Of(Ramp.Concrete, -1), w, w + 0.4, a, a + 0.8, 2, h - 4);
                        }
                        break;
                    }
                case BankThing.Boxes:
                    {
                        s.Box(RMat.Of(Ramp.Steel, -1), 0, w, 0, v - 1, 0, h);
                        for (double u = 2; u < w - 9; u += 9.4)
                            for (double z = 3; z < h - 6; z += 7)
                            {
                                s.Box(steel, u, u + 8, v - 1, v - 0.3, z, z + 5.8);
                                s.Box(gold, u + 5.4, u + 6.8, v - 0.3, v + 0.2, z + 2.2, z + 3.6);
                                s.Box(dark, u + 1.4, u + 3.4, v - 0.3, v + 0.1, z + 2.6, z + 3.2);
                            }
                        break;
                    }
                case BankThing.VaultTable:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                        foreach (double u in new[] { 0.5, w - 2 }) foreach (double q in new[] { 0.5, v - 2 }) s.Box(steel, u, u + 1.5, q, q + 1.5, 0, 7);
                        s.Box(steel, -0.5, w + 0.5, -0.5, v + 0.5, 7, 9);
                        RMat note = RMat.Of(Ramp.Green, 1), band = RMat.Of(Ramp.Cream);
                        for (int k = 0; k < 6; k++)
                        {
                            double u = 2 + (k % 3) * 7.2, q = 2 + (k / 3) * 6, up = 2.2 + (k * 7 % 3);
                            s.Box(note, u, u + 6, q, q + 4, 9, 9 + up); s.Box(band, u + 2.2, u + 3.8, q - 0.1, q + 4.1, 9, 9.2 + up);
                        }
                        for (int k = 0; k < 3; k++) s.Box(gold, w - 6, w - 1.5, 2 + k * 3.8, 5 + k * 3.8, 9, 11);
                        break;
                    }
                case BankThing.Booth:
                    {
                        s.Box(woodDark, 0, w, 0, 2, 0, h); s.Box(woodDark, 0, 2, 2, v - 1, 0, h);
                        s.Box(wood, 2, w - 2, 3, v * 0.45, 7, 9); s.Box(RMat.Lamp(Pal.WarmLight), w / 2 - 1.5, w / 2 + 1.5, 3, 4.5, h - 9, h - 7);
                        s.Box(wood, 0, w, 0, 4, h - 2, h);
                        for (double u = 2.5; u < w * 0.55; u += 2.6) s.Box(RMat.Of(Ramp.Red, (int)(u / 2.6) % 2 == 0 ? 0 : -1), u, u + 2.4, v - 1.4, v - 0.4, 3, h - 5);
                        s.Box(gold, 1, w - 1, v - 1.6, v - 0.2, h - 5, h - 3.8);
                        s.Box(woodDark, w - 2, w, v - 2.5, v, 0, h - 3);
                        break;
                    }
                case BankThing.BossDesk:
                    s.Shadow(w / 2 + 2, v / 2 + 2, w / 2 + 1, v / 2 + 2);
                    s.Box(woodDark, 0, w, 3, v - 1, 0, 9);
                    s.Box(wood, 3, w - 3, v - 1, v - 0.3, 2, 7); s.Box(gold, w / 2 - 6, w / 2 + 6, v - 0.3, v + 0.2, 4.5, 6);
                    s.Box(wood, -1.5, w + 1.5, 1, v + 0.5, 9, 11.4);
                    s.Box(dark, 6, 18, 4, 6, 12.6, 20); s.Box(steel, 11, 13, 4.4, 5.6, 11.4, 12.8);
                    s.Box(paper, 22, 29, 8, 15, 11.4, 12.2);
                    s.Frustum(RMat.Of(Ramp.Green), 'z', w - 7, 7, 15.5, 3, 3.6, 1.8, 8); s.Box(gold, w - 7.6, w - 6.4, 6.4, 7.6, 11.4, 15.6);
                    break;
                case BankThing.Cabinet:
                    s.Shadow(w / 2 + 2, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                    s.Box(woodDark, 0, w, 0, v, 0, h);
                    s.Box(wood, -0.5, w + 0.5, -0.5, v + 0.5, h, h + 1.5);
                    foreach (double z in new[] { 12.0, 18.5 })
                    {
                        s.Box(dark, w - 0.2, w + 0.2, 2, v - 2, z, z + 5);
                        for (double q = 3; q < v - 4; q += 3.2) s.Box(RMat.Of(new[] { Ramp.Red, Ramp.Blue, Ramp.Green, Ramp.Yellow }[(int)(q / 3.2) % 4]), w + 0.2, w + 0.5, q, q + 2.4, z, z + 4 - (int)(q / 3.2) % 2);
                    }
                    foreach (double q in new[] { v / 2 - 2.5, v / 2 + 1.5 }) s.Box(gold, w, w + 0.5, q, q + 1, 5, 7);
                    break;
                case BankThing.Plant:
                    s.Shadow(w / 2 + 1, v / 2 + 1, 6, 5);
                    s.Frustum(RMat.Of(Ramp.Terra), 'z', w / 2, v / 2, 0, 7, 4, 5.4, 10);
                    s.Frustum(RMat.Of(Ramp.Terra, 1), 'z', w / 2, v / 2, 7, 1.4, 6, 6, 10);
                    if (t.Seed == 1) { s.Sphere(RMat.Leaf(Ramp.Pine), w / 2, v / 2, 13, 6); s.Sphere(RMat.Leaf(Ramp.Pine), w / 2, v / 2, 19, 4.2); }
                    else { s.Sphere(RMat.Leaf(Ramp.Leaf), w / 2 - 2, v / 2, 14, 5.2); s.Sphere(RMat.Leaf(Ramp.Leaf), w / 2 + 3, v / 2 + 1, 16, 4.4); s.Sphere(RMat.Leaf(Ramp.Leaf), w / 2, v / 2 - 1, 20, 3.6); }
                    break;
                case BankThing.Water:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Box(white, 1, w - 1, 1, v - 1, 0, 12); s.Box(dark, 3, w - 3, v - 1, v - 0.5, 6, 10);
                    s.Box(blue, 3.5, 5, v - 0.5, v, 8.4, 9.4); s.Box(red, w - 5, w - 3.5, v - 0.5, v, 8.4, 9.4);
                    s.Frustum(RMat.Glassy(1), 'z', w / 2, v / 2, 12, 8, 4, 3.6, 10); s.Frustum(blue, 'z', w / 2, v / 2, 20, 1, 2, 1.5, 8);
                    break;
                case BankThing.SteelFiles: case BankThing.Sideboard: case BankThing.BinderShelf: case BankThing.GlassCabinet:
                case BankThing.Copier: case BankThing.ArchiveBoxes: case BankThing.PaperDesk: case BankThing.PaperPile:
                    return MakeBackOffice(t);
                default:
                    s.Box(stone, 0, w, 0, v, 0, Math.Max(2, h));
                    break;
            }
            return s.Render(true);
        }
    }
}
