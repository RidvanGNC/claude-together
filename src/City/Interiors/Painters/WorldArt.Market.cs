// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The market inside: its floor, the signs on its far walls and what moves in it (the furniture is in WorldArt.MarketGoods.cs).
    static partial class WorldArt
    {
        sealed class MarketStyle : RoomStyle
        {
            public override Ramp Panel(Interior r) { return MarketAccent(r.Variant); }
            public override Ramp Rail(Interior r) { return Ramp.Stone; }
            public override void Floor(Iso g, Interior r) { MarketFloor(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { MarketWallThing(g, r, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f)
            {
                foreach (WallThing w in life.Room.Walls)
                {
                    if (w.Kind == MarketThing.Window) Outlook(g, w, f.Hour);
                    else if (w.Kind == MarketThing.Clock) ClockHands(p, g, w, f.Hour);
                }
            }
            public override bool Moving(List<Item> items, Iso g, InteriorLife life, RoomThing t, Box3 box, AnimFrame f) { return MarketThingItem(items, g, (MarketLife)life, t, box, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeMarketThing(r, t); }
            public override int Look(RoomPerson q) { return q.Role == MarketLife.Baker ? 7 : (q.Role == MarketLife.Butcher ? 8 : (q.Role == MarketLife.Customer ? 0 : 6)); }
        }

        static readonly Ramp[] MarketColours = { Ramp.Green, Ramp.Red, Ramp.Blue, Ramp.Orange };

        /// <summary>The colour of a shop: of its walls, its signs and its counters.</summary>
        static Ramp MarketAccent(int variant) { return MarketColours[City.Hash(variant, 5, 77) % MarketColours.Length]; }

        // ---------- the floor ----------

        /// <summary>A patch of the floor in squares of two tones with joints.</summary>
        static void Squares(Iso g, double i0, double j0, double w, double d, double step, int one, int two, int joint)
        {
            int ni = (int)Math.Ceiling(w / step - 0.001), nj = (int)Math.Ceiling(d / step - 0.001);
            for (int b = 0; b < nj; b++)
                for (int a = 0; a < ni; a++)
                    g.Top(i0 + a * step, j0 + b * step, 0, Math.Min(step, w - a * step), Math.Min(step, d - b * step), ((a + b) & 1) == 0 ? one : two);
            for (int a = 0; a <= ni; a++) { double i = i0 + Math.Min(w, a * step); g.Line(g.X(i, j0), g.Y(i, j0, 0), g.X(i, j0 + d), g.Y(i, j0 + d, 0), joint, 1); }
            for (int b = 0; b <= nj; b++) { double j = j0 + Math.Min(d, b * step); g.Line(g.X(i0, j), g.Y(i0, j, 0), g.X(i0 + w, j), g.Y(i0 + w, j, 0), joint, 1); }
        }

        /// <summary>Pale tiles; clay tiles in the bakery, boards under the greengrocer, small tiles at the butcher, a cool strip before the cold shelves, lines at the tills.</summary>
        static void MarketFloor(Iso g, Interior r)
        {
            Ramp accent = MarketAccent(r.Variant);
            Squares(g, 0, 0, r.W, r.D, 1.0, C(Ramp.Cream, 3), C(Ramp.White, 2), C(Ramp.Stone, 2));
            Squares(g, 0, 0, 4.2, 2.8, 0.5, C(Ramp.Terra, 3), C(Ramp.Terra, 2), C(Ramp.Terra, 1));
            g.Top(0, 2.8, 0, 4.35, 5.5, C(Ramp.Wood, 3));
            for (double i = 0.45; i < 4.35; i += 0.45) g.Line(g.X(i, 2.8), g.Y(i, 2.8, 0), g.X(i, 8.3), g.Y(i, 8.3, 0), C(Ramp.Wood, 2), 1);
            for (int k = 0; k < 14; k++) { double i = 0.45 * (City.Hash(k, 7, 13) % 9), j = 3.0 + (City.Hash(k, 8, 13) % 50) / 10.0; g.Line(g.X(i, j), g.Y(i, j, 0), g.X(i + 0.45, j), g.Y(i + 0.45, j, 0), C(Ramp.Wood, 1), 1); }
            Squares(g, 12.5, 3.5, 3.5, 5.0, 0.5, C(Ramp.White, 3), C(Ramp.Slate, 3), C(Ramp.Stone, 1));
            g.Top(4.35, 0.9, 0, 8.1, 0.85, C(Ramp.Glass, 3));
            for (double i = 4.35; i <= 12.46; i += 0.9) g.Line(g.X(i, 0.9), g.Y(i, 0.9, 0), g.X(i, 1.75), g.Y(i, 1.75, 0), C(Ramp.Glass, 2), 1);
            for (int k = 0; k < MarketInterior.Lanes; k++)
            {
                double i = MarketInterior.TillI(k) - 0.92;
                g.Top(i, 7.45, 0, 0.1, 3.0, C(accent, 2));
                g.Top(MarketInterior.TillI(k) - 0.74, 10.35, 0, 0.58, 0.1, C(Ramp.Yellow, 2));
            }
            g.Top(r.DoorFrom, r.D - 0.85, 0, r.DoorTo - r.DoorFrom, 0.85, C(accent, 0));
            g.Top(r.DoorFrom + 0.15, r.D - 0.72, 0, r.DoorTo - r.DoorFrom - 0.3, 0.6, C(accent, 1));
        }

        // ---------- the far walls ----------

        static void MarketWallThing(Iso g, Interior r, WallThing w)
        {
            Ramp accent = MarketAccent(r.Variant);
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            int cols = (int)Math.Round((w.B - w.A) * Iso.HW);
            Action<string, int, int, int> centred = delegate(string text, int down, int rgb, int xs) { OnWall(g, w, text, (cols - PixelFont.Width(text) * xs) / 2, down, rgb, xs); };
            switch (w.Kind)
            {
                case MarketThing.Window:                                           // the frame; what is outside is drawn every picture
                    quad(w.A - 0.08, w.B + 0.08, w.Z0 - 2, w.Z1 + 2, C(Ramp.White, 2));
                    quad(w.A - 0.15, w.B + 0.15, w.Z0 - 4, w.Z0 - 2, C(Ramp.White, 3));
                    break;
                case MarketThing.Sign:
                    quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.White, 3));
                    quad(w.A + 0.07, w.B - 0.07, w.Z0 + 1.5, w.Z1 - 1.5, C(accent, 1));
                    centred(Loc.T("MARKET"), 4, C(Ramp.White, 3), 2);
                    break;
                case MarketThing.Board:
                    {
                        string text = w.Seed == MarketThing.DairyBoard ? Loc.T("DAIRY") : (w.Seed == MarketThing.BakeryBoard ? Loc.T("BAKERY") : Loc.T("GREENGROCER"));
                        Ramp ground = w.Seed == MarketThing.DairyBoard ? Ramp.Blue : (w.Seed == MarketThing.BakeryBoard ? Ramp.Wood : Ramp.Leaf);
                        quad(w.A, w.B, w.Z0, w.Z1, C(ground, 3));
                        quad(w.A + 0.05, w.B - 0.05, w.Z0 + 1.5, w.Z1 - 1.5, C(ground, 0));
                        int xs = PixelFont.Width(text) * 2 <= cols - 6 ? 2 : 1;
                        centred(text, 3, C(Ramp.Cream, 3), xs);
                        break;
                    }
                case MarketThing.Clock:
                    quad(w.A, w.B, w.Z0, w.Z1, C(accent, 1));
                    quad(w.A + 0.06, w.B - 0.06, w.Z0 + 1.5, w.Z1 - 1.5, C(Ramp.White, 3));
                    break;
                case MarketThing.Poster:
                    quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.White, 3));
                    quad(w.A + 0.08, w.B - 0.08, w.Z0 + 2, w.Z1 - 2, C(Ramp.Red, 2));
                    quad(w.A + 0.2, w.B - 0.2, w.Z0 + 4, w.Z0 + 10, C(Ramp.Yellow, 3));
                    centred("%", 4, C(Ramp.White, 3), 2);
                    OnWall(g, w, "-20", (cols - PixelFont.Width("-20")) / 2, 14, C(Ramp.Red, 0), 1);
                    break;
                case MarketThing.Depot:                                            // the swing doors of the store room, each with its round window
                    {
                        double mid = (w.A + w.B) / 2;
                        quad(w.A - 0.1, w.B + 0.1, 0, w.Z1 + 1.5, C(Ramp.Steel, 0));
                        foreach (double from in new[] { w.A, mid })
                        {
                            double to = from + (w.B - w.A) / 2;
                            quad(from + 0.03, to - 0.03, 1, w.Z1, C(Ramp.Steel, 2));
                            quad(from + 0.03, to - 0.03, 1, 9, C(Ramp.Steel, 1));
                            quad(from + 0.14, to - 0.14, 23, 30, C(Ramp.Glass, 1));
                            quad(from + 0.2, from + 0.3, 24.5, 28.5, C(Ramp.Glass, 3));
                        }
                        quad(mid - 0.09, mid - 0.05, 13, 21, C(Ramp.Dark, 1));
                        quad(mid + 0.05, mid + 0.09, 13, 21, C(Ramp.Dark, 1));
                        string label = Loc.T("STOCKROOM");
                        double board = Math.Max(w.B - w.A, (PixelFont.Width(label) + 6) / (double)Iso.HW), left = mid - board / 2;             // as wide as the word needs
                        quad(left, left + board, w.Z1 + 3, w.Z1 + 11, C(Ramp.Dark, 2));
                        g.WallText(label, g.X(left, 0), g.Y(left, 0, w.Z1) - 9, 3, C(Ramp.Yellow, 3), 1, false);
                        break;
                    }
            }
        }

        // ---------- the things that are drawn every picture ----------

        static readonly Ramp[] BeltGoods = { Ramp.Red, Ramp.Yellow, Ramp.Leaf, Ramp.Blue, Ramp.White, Ramp.Orange };

        // is a thing of the shopper at the scanner just now?
        static bool AtScanner(double since, int count)
        {
            double k = since / MarketLife.PerItem;
            int nearest = (int)Math.Round(k);
            return nearest >= 1 && nearest <= count && Math.Abs(since - nearest * MarketLife.PerItem) < 0.15;
        }

        /// <summary>The glass of the cold shelves and counters, the goods on a belt while somebody pays, the light of the scanner.</summary>
        static bool MarketThingItem(List<Item> items, Iso g, MarketLife market, RoomThing t, Box3 box, AnimFrame f)
        {
            if (t.Kind != MarketThing.Fridge && t.Kind != MarketThing.ChestFreezer && t.Kind != MarketThing.DeliCounter && t.Kind != MarketThing.Checkout) return false;
            Interior r = market.Room;
            RoomThing tt = t;
            Sprite s = RoomSprite("m" + r.Variant + "_" + t.Kind + "_" + t.Seed, delegate { return MakeMarketThing(r, tt); });
            int sx = g.X(t.I0, t.J0) - s.Ax, sy = g.Y(t.I0, t.J0, 0) - s.Ay;
            items.Add(Mk(ItemKind.Prop, box, sx, sy, sx + s.Bmp.Width, sy + s.Bmp.Height, delegate(Px p)
            {
                p.G.DrawImageUnscaled(s.Bmp, sx, sy);
                int shine = Pal.Light(C(Ramp.Glass, 3), 0.5);
                if (tt.Kind == MarketThing.Fridge)
                {
                    double j = tt.J1 - 0.02, a = tt.I0 + 0.08, b = tt.I1 - 0.08;
                    Glaze(p.G, C(Ramp.Glass, 3), 34, g.Pt(a, j, 29), g.Pt(b, j, 29), g.Pt(b, j, 5), g.Pt(a, j, 5));
                    g.Line(g.X(a + 0.1, j), g.Y(a + 0.1, j, 27), g.X(a + 0.34, j), g.Y(a + 0.34, j, 18), shine, 1);
                    g.Line(g.X(b - 0.08, j), g.Y(b - 0.08, j, 21), g.X(b - 0.08, j), g.Y(b - 0.08, j, 13), C(Ramp.Steel, 0), 1);          // the handle
                }
                else if (tt.Kind == MarketThing.ChestFreezer)
                {
                    Glaze(p.G, C(Ramp.Glass, 3), 62, g.Pt(tt.I0 + 0.1, tt.J0 + 0.1, 11.5), g.Pt(tt.I1 - 0.1, tt.J0 + 0.1, 11.5), g.Pt(tt.I1 - 0.1, tt.J1 - 0.1, 11.5), g.Pt(tt.I0 + 0.1, tt.J1 - 0.1, 11.5));
                    g.Line(g.X(tt.CI, tt.J0 + 0.1), g.Y(tt.CI, tt.J0 + 0.1, 11.5), g.X(tt.CI, tt.J1 - 0.1), g.Y(tt.CI, tt.J1 - 0.1, 11.5), C(Ramp.Steel, 3), 1);
                    g.Line(g.X(tt.I0 + 0.3, tt.J0 + 0.25), g.Y(tt.I0 + 0.3, tt.J0 + 0.25, 11.5), g.X(tt.I0 + 0.55, tt.J1 - 0.25), g.Y(tt.I0 + 0.55, tt.J1 - 0.25, 11.5), shine, 1);
                }
                else if (tt.Kind == MarketThing.DeliCounter)
                {
                    // the pane over the trays, from the customers' side
                    double a = tt.I0 + 0.04, b = tt.I0 + 0.34;
                    Glaze(p.G, C(Ramp.Glass, 3), 38, g.Pt(a, tt.J0 + 0.1, 17), g.Pt(a, tt.J1 - 0.1, 17), g.Pt(b, tt.J1 - 0.1, 15.5), g.Pt(b, tt.J0 + 0.1, 15.5));
                    g.Line(g.X(a, tt.J0 + 0.1), g.Y(a, tt.J0 + 0.1, 17), g.X(a, tt.J1 - 0.1), g.Y(a, tt.J1 - 0.1, 17), C(Ramp.Steel, 3), 1);
                    for (double q = tt.J0 + 0.5; q < tt.J1 - 0.4; q += 1.2) g.Line(g.X(a + 0.05, q), g.Y(a + 0.05, q, 17), g.X(b, q + 0.15), g.Y(b, q + 0.15, 15.5), shine, 1);
                }
                else
                {
                    RoomPerson buyer = market.Paying(tt.Seed);
                    double belt = tt.J0, scan = tt.J0 + 1.12, bag = tt.J0 + 1.66;
                    if (buyer != null)
                    {
                        // exactly the things of this shopper: put down one after the other, drawn along the belt, past the scanner and into the bag
                        double since = buyer.Stood - MarketLife.PutDown;
                        int packed = 0;
                        bool beep = false;
                        for (int k = buyer.Items - 1; k >= 0; k--)
                        {
                            if (buyer.Stood < MarketLife.PutDown * k / buyer.Items) continue;           // not out of the basket yet
                            double remaining = (k + 1) * MarketLife.PerItem - since;                    // seconds until it is read
                            double q;
                            if (remaining > 0)
                            {
                                q = scan - 0.12 - remaining / MarketLife.PerItem * 0.16;
                                if (q < belt + 0.08) continue;                                          // the belt is full: it waits its turn
                            }
                            else if (remaining > -0.4) { q = scan - 0.12 - remaining / 0.4 * (bag - scan); beep = true; }
                            else { packed++; continue; }
                            Ramp c = BeltGoods[City.Hash(buyer.Style, k, 61) % BeltGoods.Length];
                            int h = 2 + City.Hash(buyer.Style, k, 62) % 3;
                            g.Box(tt.I0 + 0.28, q, 10.5, 0.22, 0.12, h, c);
                        }
                        for (int k = 0; k < packed; k++)                                                // what is in the bag peeks out of it
                        {
                            Ramp c = BeltGoods[City.Hash(buyer.Style, k, 61) % BeltGoods.Length];
                            g.Box(tt.I0 + 0.19 + (k % 3) * 0.08, tt.J0 + 1.6 + (k / 3 % 2) * 0.09, 14.4 + (k / 6) * 1.4, 0.07, 0.08, 2, c);
                        }
                        if (beep || AtScanner(since, buyer.Items))
                        {
                            p.R(g.X(tt.CI, scan) - 3, g.Y(tt.CI, scan, 11) - 1, 7, 1, Pal.NeonRed);
                            p.P(g.X(tt.CI, scan), g.Y(tt.CI, scan, 11) - 2, Pal.NeonRed); p.P(g.X(tt.CI, scan), g.Y(tt.CI, scan, 11) - 3, Pal.NeonRed);
                        }
                        if (since > buyer.Items * MarketLife.PerItem && f.Ms / 260 % 2 == 0)             // the card is held to the reader
                        {
                            Point reader = g.Pt(tt.I0 + 4.5 / 24, tt.J0 + 34.4 / 24, 11.8);
                            p.R(reader.X - 2, reader.Y - 2, 4, 2, Pal.NeonGreen);
                        }
                    }
                    // the lamp of the lane: green when it is free
                    p.R(g.X(tt.I0 + 0.15, tt.J0 + 0.12) - 1, g.Y(tt.I0 + 0.15, tt.J0 + 0.12, 30) - 1, 3, 3, buyer != null ? Pal.NeonRed : Pal.NeonGreen);
                }
            }));
            return true;
        }
    }
}
