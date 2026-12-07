// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The sea front: the water with its waves, the quay and the pier, the ferry house, the two-deck ferry with one funnel that comes and goes (FerryShow), its passengers, the lighthouse
    // on its rock, anglers, little boats, gulls and cats. Every name is made up.
    static partial class WorldArt
    {
        // ---------- the water ----------

        // the sea goes on beyond the ground that is kept as a picture
        static void SeaBackdrop(Iso g)
        {
            double q = SeaSheet.Quay;
            g.Poly(Pal.C(Ramp.Sea, 2), g.Pt(-200, q, 0), g.Pt(300, q, 0), g.Pt(300, 300, 0), g.Pt(-200, 300, 0));
        }

        // what is painted once on the ground: the coping and the wall of the quay, the planks and the piles of the pier
        static void SeaMarks(Iso g, Px p)
        {
            double q = SeaSheet.Quay, lo = -annexSheet.Margin, hi = annexSheet.Size + annexSheet.Margin;
            double d0 = SeaSheet.DeckI0, d1 = SeaSheet.DeckI1, end = SeaSheet.DeckJ1;
            int coping = Pal.C(Ramp.Stone, 3), wall = Pal.C(Ramp.Stone, 1), joint = Pal.C(Ramp.Stone, 0), plank = Pal.C(Ramp.Wood, 1), wood = Pal.C(Ramp.Wood, 2), pile = Pal.C(Ramp.Wood, 0);
            PortMarks(g, p);
            foreach (double[] span in new[] { new[] { lo, d0 }, new[] { d1, (double)SeaSheet.PortI0 }, new[] { (double)SeaSheet.PortI1, hi } })
            {
                g.Poly(wall, g.Pt(span[0], q, 0), g.Pt(span[1], q, 0), g.Pt(span[1], q, -8), g.Pt(span[0], q, -8));
                for (double i = Math.Ceiling(span[0]); i < span[1]; i += 1) g.Line(g.X(i, q), g.Y(i, q, 0), g.X(i, q), g.Y(i, q, -8), joint, 1);
                g.Poly(coping, g.Pt(span[0], q - 0.28, 0), g.Pt(span[1], q - 0.28, 0), g.Pt(span[1], q, 0), g.Pt(span[0], q, 0));
            }
            // the pier: wooden planks over it, a beam along its sides, piles into the water
            g.Poly(wood, g.Pt(d0, q - 0.28, 0), g.Pt(d1, q - 0.28, 0), g.Pt(d1, end, 0), g.Pt(d0, end, 0));
            for (double j = q; j < end; j += 0.4) g.Line(g.X(d0, j), g.Y(d0, j, 0), g.X(d1, j), g.Y(d1, j, 0), plank, 1);
            for (double j = q + 1.4; j <= end; j += 2.2) g.Poly(pile, g.Pt(d1, j - 0.14, -4), g.Pt(d1, j + 0.14, -4), g.Pt(d1, j + 0.14, -13), g.Pt(d1, j - 0.14, -13));
            for (double i = d0 + 0.2; i <= d1; i += 1.4) g.Poly(pile, g.Pt(i - 0.14, end, -4), g.Pt(i + 0.14, end, -4), g.Pt(i + 0.14, end, -13), g.Pt(i - 0.14, end, -13));
            g.Poly(plank, g.Pt(d1, q, 0), g.Pt(d1, end, 0), g.Pt(d1, end, -5), g.Pt(d1, q, -5));
            g.Poly(pile, g.Pt(d0, end, 0), g.Pt(d1, end, 0), g.Pt(d1, end, -5), g.Pt(d0, end, -5));
            foreach (double i in new[] { d0 + 0.12, d1 - 0.12 }) g.Line(g.X(i, q), g.Y(i, q, 0), g.X(i, end), g.Y(i, end, 0), Pal.C(Ramp.Wood, 3), 1);
        }

        // the waves, the wake of the ferry, the foam at the quay: drawn over the ground every picture, under everything that stands
        static void SeaGroundLive(Px p, Iso g, double seconds, AnimFrame f, int bw, int bh)
        {
            double q = SeaSheet.Quay;
            int lo = -annexSheet.Margin, hi = annexSheet.Size + annexSheet.Margin;
            int light = Pal.C(Ramp.Sea, 3), shade = Pal.C(Ramp.Sea, 1), white = Pal.Shift(0xE8F4F8);
            for (int i = lo; i < hi; i++)
                for (int j = (int)q; j < hi; j++)
                {
                    if (i >= SeaSheet.DeckI0 - 1 && i < SeaSheet.DeckI1 && j < SeaSheet.DeckJ1) continue;
                    if (SeaSheet.OnPort(i + 0.5, j + 0.5)) continue;
                    int h = City.Hash(i, j, 9911);
                    double a = i + (h % 7) / 7.0, b = j + ((h / 7) % 7) / 7.0;
                    int x = g.X(a, b), y = g.Y(a, b, 0);
                    if (x < -20 || x > bw + 20 || y < -8 || y > bh + 8) continue;
                    double wave = Math.Sin(seconds * (0.9 + (h % 5) * 0.12) + (h % 97) * 0.4 + i * 0.5);
                    if (wave > 0.15) p.RA(x - 4 + (int)(wave * 3), y, 7 + (h % 4), 1, light, 70 + (int)(wave * 120));
                    else if (wave < -0.5) p.RA(x - 3, y + 2, 6, 1, shade, 110);
                    if (h % 11 == 0 && Math.Sin(seconds * 2.3 + h % 31) > 0.9) p.R(x + 2, y - 2, 2, 1, white);
                }
            // foam that laps at the wall of the quay
            for (double i = lo; i < SeaSheet.PortI0; i += 0.6)
            {
                if (i > SeaSheet.DeckI0 - 0.3 && i < SeaSheet.DeckI1) continue;
                double w = Math.Sin(seconds * 1.4 + i * 2.7);
                if (w > 0.2) p.RA(g.X(i, q + 0.12), g.Y(i, q + 0.12, -8), 6, 1, white, (int)(w * 170));
            }
            if (Pal.Night)                                                                     // the lamps of the pier in the water
                foreach (AnnexThing t in annexSheet.Things)
                {
                    if (t.Kind != AnnexKind.Lamp || t.CentreJ < q) continue;
                    int x = g.X(SeaSheet.DeckI1 + 0.5, t.CentreJ), y = g.Y(SeaSheet.DeckI1 + 0.5, t.CentreJ, -6);
                    for (int k = 0; k < 7; k++) p.RA(x - 3 + (int)(Math.Sin(seconds * 3 + k * 1.7 + t.CentreJ) * 2), y + k * 3, 6 - k / 2, 1, Pal.LampLight, 130 - k * 15);
                }
            PortGroundLive(p, g, seconds);
            // the wake
            long n = FerryShow.Current(seconds);
            Ferry ferry = FerryShow.At(n, seconds);
            if (ferry.Visible && ferry.Speed > 0.2)
            {
                double strength = Math.Min(1, ferry.Speed / 3.0);
                bool leaving = ferry.Moored == false && seconds - n * FerryShow.Period >= FerryShow.Leave;
                double from = leaving ? ferry.J - FerryShow.Long / 2 : ferry.J + FerryShow.Long / 2, way = leaving ? -1 : 1;
                for (int k = 0; k < 26; k++)
                {
                    double back = k * 0.42 + (seconds * 1.7) % 0.42, spread = 0.5 + back * 0.17;
                    int alpha = (int)(strength * Math.Max(0, 190 - k * 7));
                    if (alpha <= 6) continue;
                    foreach (double side in new[] { -spread, spread, Math.Sin(k * 2.7 + seconds * 4) * 0.45 })
                    {
                        double a = ferry.I + side, b = from + way * back;
                        if (b < q + 0.2) continue;
                        p.RA(g.X(a, b) - 3, g.Y(a, b, 0), 7, 2, white, alpha);
                    }
                }
            }
        }

        // ---------- what stands and moves ----------

        static void SeaItems(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            SeaSheet sheet = (SeaSheet)annexSheet;
            foreach (AnnexThing t in sheet.Things)
            {
                switch (t.Kind)
                {
                    case AnnexKind.Tree: case AnnexKind.Bench: case AnnexKind.Lamp: case AnnexKind.FlowerBed: case AnnexKind.Fountain: SquareThing(items, g, t, seconds, f); break;
                    case AnnexKind.Stall: case AnnexKind.TableSet: FoodItem(items, g, t, seconds, f); break;
                    default: if (!PortItem(items, g, t, seconds, f)) SeaThing(items, g, t, seconds, f); break;
                }
            }
            for (int k = 0; k < SeaShow.RoadCars; k++) SiteCarItem(items, g, SeaShow.RoadCar(k, seconds), f);
            FerryItems(items, g, seconds, f);
            PortItems(items, g, seconds, f);
            SeaLife(items, g, seconds, f);
            AnnexWalkersOf(items, g, seconds, sheet.Walkers);
        }

        static void SeaThing(List<Item> items, Iso g, AnnexThing t, double seconds, AnimFrame f)
        {
            AnnexThing thing = t;
            string night = Pal.Night ? "n" : "d";
            switch (t.Kind)
            {
                case AnnexKind.FerryHouse:
                    items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("ferryhouse" + night + Loc.Lang, delegate { return MakeFerryHouse(thing); }), delegate(Px q)
                    {
                        if (!Pal.Night) return;
                        Iso qg = new Iso(q, g.Ox, g.Oy);
                        LampGlow(q.G, qg.X(SeaSheet.HouseDoor, thing.J1), qg.Y(SeaSheet.HouseDoor, thing.J1, 24), 80, 70);
                    }));
                    break;
                case AnnexKind.Bollard:
                    items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite("bollard" + night, delegate
                    {
                        RayScene s = new RayScene();
                        s.Shadow(4, 4, 4, 4);
                        s.Frustum(RMat.Of(Ramp.Dark, 2), 'z', 3.6, 3.6, 0, 5, 2.4, 1.8, 8);
                        s.Frustum(RMat.Of(Ramp.Dark, 3), 'z', 3.6, 3.6, 5, 2, 3.2, 2.6, 8);
                        return s.Render(true);
                    }), null));
                    break;
                case AnnexKind.Lighthouse:
                    items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("lighthouse" + night, delegate { return MakeLighthouse(thing); }), delegate(Px q)
                    {
                        Iso qg = new Iso(q, g.Ox, g.Oy);
                        double ci = thing.CentreI, cj = thing.CentreJ;
                        for (int k = 0; k < 18; k++)                                              // surf round the rock
                        {
                            double a = k * Math.PI * 2 / 18, w = Math.Sin(seconds * 1.6 + k * 1.9);
                            if (w < 0) continue;
                            q.RA(qg.X(ci + Math.Cos(a) * 1.55, cj + Math.Sin(a) * 1.55) - 3, qg.Y(ci + Math.Cos(a) * 1.55, cj + Math.Sin(a) * 1.55, 0), 6, 1, Pal.Shift(0xE8F4F8), (int)(w * 190));
                        }
                        if (Pal.Night) LampGlow(q.G, qg.X(ci, cj), qg.Y(ci, cj, 108), 34, 120);
                    }));
                    if (Pal.Night)
                        items.Add(Over(g, thing.CentreI, thing.CentreJ, 108, 260, delegate(Px q)
                        {
                            double ci = thing.CentreI, cj = thing.CentreJ, turn = seconds * 0.7;
                            Point lamp = g.Pt(ci, cj, 108);
                            for (int k = 0; k < 2; k++)
                            {
                                double a = turn + k * Math.PI;
                                Point l = g.Pt(ci + Math.Cos(a - 0.09) * 8, cj + Math.Sin(a - 0.09) * 8, 96), r = g.Pt(ci + Math.Cos(a + 0.09) * 8, cj + Math.Sin(a + 0.09) * 8, 96);
                                Glaze(q.G, 0xFFF0B8, 46, lamp, l, r);
                            }
                        }));
                    break;
                case AnnexKind.Cat:
                    {
                        int seed = t.Seed;
                        items.Add(MovingItem(g, ItemKind.Prop, t.I0, t.I1, t.J0, t.J1, 0, 10, 10, delegate(Px q)
                        {
                            SeaCat(q, g.X(thing.CentreI, thing.CentreJ), g.Y(thing.CentreI, thing.CentreJ, 0), seed, seconds);
                        }));
                        break;
                    }
            }
        }

        // a cat that sits and moves its tail, now and then washing itself
        static void SeaCat(Px p, int x, int y, int seed, double seconds)
        {
            int fur = Pal.Shift(seed % 2 == 0 ? 0xD88A38 : 0x8A8A92), dark = Pal.Shift(seed % 2 == 0 ? 0x9A5A20 : 0x55555E), eye = 0x1B1B22;
            int tail = (int)Math.Round(Math.Sin(seconds * 1.8 + seed) * 2);
            bool wash = (seconds + seed * 11) % 23 < 4;
            p.RA(x - 6, y - 1, 12, 3, 0x000000, 50);
            p.R(x - 4, y - 5, 7, 5, fur); p.R(x - 4, y - 5, 2, 5, dark);                  // the body
            p.R(x - 7, y - 2, 3, 2, dark); p.R(x - 8, y - 3 - Math.Max(0, tail), 2, 2 + Math.Max(0, tail), dark);
            int hy = y - 9 + (wash ? 1 + ((int)(seconds * 5) % 2) : 0);
            p.R(x + 1, hy, 5, 4, fur); p.P(x + 1, hy - 1, dark); p.P(x + 5, hy - 1, dark);
            if (!wash) { p.P(x + 2, hy + 1, eye); p.P(x + 4, hy + 1, eye); }
            p.R(x + 1, y - 1, 2, 1, Pal.Shift(0xF0E8E0)); p.R(x + 3, y - 1, 2, 1, Pal.Shift(0xF0E8E0));
        }

        // ---------- the ferry ----------

        static void FerryItems(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            long n = FerryShow.Current(seconds);
            Ferry ferry = FerryShow.At(n, seconds);
            if (ferry.Visible)
            {
                string night = Pal.Night ? "n" : "d";
                int line = ferry.Line;
                Sprite sp = AnnexSprite("ferry" + line + night + Loc.Lang, delegate { return MakeFerry(line); });
                double i0 = ferry.I - FerryShow.Beam / 2, j0 = ferry.J - FerryShow.Long / 2;
                int bob = ferry.Moored ? (int)Math.Round(Math.Sin(seconds * 1.2) * 0.6) : 0;
                int x = g.X(i0, j0), y = g.Y(i0, j0, 0) + bob;
                Ferry boat = ferry;
                items.Add(Mk(ItemKind.Building, new Box3(i0, i0 + FerryShow.Beam, j0, j0 + FerryShow.Long, 0, 96), x - sp.Ax - 30, y - sp.Ay - 40, x - sp.Ax + sp.Bmp.Width + 40, y - sp.Ay + sp.Bmp.Height + 20, delegate(Px q)
                {
                    Stamp(q, sp, x, y);
                    FerryOnBoard(q, new Iso(q, g.Ox, g.Oy), boat, n, seconds, bob);
                }));
                if (!boat.Moored)                                                              // smoke from the one funnel while it is under way
                {
                    double fi = ferry.I, fj = j0 + 132.0 / 24;
                    items.Add(Over(g, fi, fj, 110, 80, delegate(Px q)
                    {
                        for (int k = 0; k < 7; k++)
                        {
                            double age = (seconds * 0.45 + k / 7.0) % 1.0;
                            Puff(q, g.X(fi, fj) + (int)(age * 30), g.Y(fi, fj, 96) - (int)(age * 44), 3 + (int)(age * 8), 0x9AA0A8, (int)(150 * (1 - age)));
                        }
                    }));
                }
            }
            // those who get off and those who get on
            for (int which = 0; which < 2; which++)
            {
                bool boards = which == 1;
                int count = boards ? SeaShow.On : SeaShow.Off;
                for (int k = 0; k < count; k++)
                {
                    double i, j, di, dj, walked, lift;
                    if (!SeaShow.Passenger(n, k, boards, seconds, out i, out j, out di, out dj, out walked, out lift)) continue;
                    int style = City.Hash((int)(n % 100000), k + which * 40, 9921);
                    double pi = i, pj = j, pdi = di, pdj = dj, w = walked;
                    int up = (int)Math.Round(lift);
                    annexHeads.Add(new Head(style, i, j, 0, 0));
                    items.Add(MkAt(g, ItemKind.Walker, i, j, delegate(Px q) { Citizen(q, style, Casting.Anybody, g.X(pi, pj), g.Y(pi, pj, 0) - up, pdi, pdj, w, true); }));
                }
            }
        }

        // what is on the boat or hangs from it: the ropes and the gangway to the pier, the captain, the crew and the people on the upper deck
        static void FerryOnBoard(Px p, Iso g, Ferry boat, long n, double seconds, int bob)
        {
            double i0 = boat.I - FerryShow.Beam / 2, j0 = boat.J - FerryShow.Long / 2, side = i0 + FerryShow.Beam;
            if (boat.Ropes > 0)
                foreach (double v in new[] { 1.2, FerryShow.Long - 1.0 })
                {
                    Point a = g.Pt(side - 0.15, j0 + v, 12), b = g.Pt(SeaSheet.DeckI0 + 0.3, j0 + v + (v < 5 ? -0.5 : 0.5), 6);
                    a.Y += bob;
                    Point end = new Point(a.X + (int)Math.Round((b.X - a.X) * boat.Ropes), a.Y + (int)Math.Round((b.Y - a.Y) * boat.Ropes));
                    Point mid = new Point((a.X + end.X) / 2, (a.Y + end.Y) / 2 + 3);
                    g.Line(a.X, a.Y, mid.X, mid.Y, Pal.C(Ramp.Cream, 1), 1);
                    g.Line(mid.X, mid.Y, end.X, end.Y, Pal.C(Ramp.Cream, 1), 1);
                }
            if (boat.Gangway > 0)
            {
                double j = FerryShow.StopJ, reach = side - 0.25 + (SeaSheet.DeckI0 + 0.3 - (side - 0.25)) * boat.Gangway;
                g.Poly(Pal.C(Ramp.Wood, 2), g.Pt(side - 0.25, j - 0.55, 10), g.Pt(reach, j - 0.55, 1), g.Pt(reach, j + 0.55, 1), g.Pt(side - 0.25, j + 0.55, 10));
                foreach (double edge in new[] { j - 0.55, j + 0.55 })
                {
                    g.Line(g.X(side - 0.25, edge), g.Y(side - 0.25, edge, 19), g.X(reach, edge), g.Y(reach, edge, 10), Pal.C(Ramp.Steel, 2), 1);
                    g.Line(g.X(side - 0.25, edge), g.Y(side - 0.25, edge, 19), g.X(side - 0.25, edge), g.Y(side - 0.25, edge, 10), Pal.C(Ramp.Steel, 1), 1);
                    g.Line(g.X(reach, edge), g.Y(reach, edge, 10), g.X(reach, edge), g.Y(reach, edge, 1), Pal.C(Ramp.Steel, 1), 1);
                }
            }
            // the people on the open end of the upper deck: the same ones as long as the boat is here
            int riders = 3 + (int)(n % 4);
            for (int k = 0; k < riders; k++)
            {
                int h = City.Hash((int)(n % 100000), k, 9931);
                double a = i0 + (16 + (k * 19) % 44 + h % 4) / 24.0, b = j0 + (194 + (k / 3) * 20 + h % 6) / 24.0;
                DrawFigure(p, Casting.Of(h, Casting.Anybody), PoseKind.Stand, 0, Posing.Heading(k % 3 == 0 ? 0 : 1, k % 3 == 2 ? 0 : 1), g.X(a, b), g.Y(a, b, 38) + bob, false);
            }
            // two of the crew on the main deck aft: they see to the ropes and the gangway
            // the captain at the window of the bridge, looking the way the boat goes
            Point at = g.Pt(i0 + (FerryShow.Beam * 24 - 16.8) / 24.0, j0 + (boat.Moored ? 80 : 72) / 24.0, 68);
            p.R(at.X - 2, at.Y - 1 + bob, 5, 3, Pal.C(Ramp.Blue, 0)); p.R(at.X - 1, at.Y - 4 + bob, 3, 3, Pal.Shift(0xD8A888)); p.R(at.X - 2, at.Y - 6 + bob, 4, 2, Pal.Shift(0xF4F4F0)); p.R(at.X - 2, at.Y - 4 + bob, 4, 1, 0x1B1B22);
            CharacterLook crew = Casting.Of(9941, Casting.Factory);
            bool working = boat.Moored && (boat.Ropes < 1 || (boat.Gangway > 0 && boat.Gangway < 1));
            foreach (double v in new[] { FerryShow.StopJ - 1.15, j0 + FerryShow.Long - 0.9 })
            {
                double a = side - 0.4;
                DrawFigure(p, crew, working ? PoseKind.Stir : PoseKind.Stand, working ? Posing.FrameAt(PoseKind.Stir, 0, seconds) : 0, Posing.Heading(1, 0), g.X(a, v), g.Y(a, v, 12) + bob, false);
            }
        }

        // a two-deck ferry with one funnel; its bow points towards v = 0
        static Sprite MakeFerry(int line)
        {
            double w = FerryShow.Beam * 24, d = FerryShow.Long * 24;
            RayScene s = new RayScene();
            RMat keel = RMat.Of(Ramp.Dark, 1), red = RMat.Of(Ramp.Red, 1), white = RMat.Of(Ramp.White, 3), whiteShade = RMat.Of(Ramp.White, 2), wood = RMat.Of(Ramp.Wood, 2), steel = RMat.Of(Ramp.Steel, 2), dark = RMat.Of(Ramp.Dark, 1);
            Ramp[] colours = { Ramp.Yellow, Ramp.Blue, Ramp.Green, Ramp.Orange };
            RMat band = RMat.Of(colours[line % colours.Length], 2);
            RMat lit = Pal.Night ? RMat.Lamp(Pal.WarmLight) : RMat.Glassy(0);
            Action<RMat, double, double, double> hull = delegate(RMat m, double z0, double z1, double inset)
            {
                double[] us = { w / 2, w - 14, w - 3 - inset, w - 3 - inset, w - 14 - inset, 14 + inset, 3 + inset, 3 + inset, 14 };
                double[] vs = { inset, 26, 62, d - 14, d - 2 - inset, d - 2 - inset, d - 14, 62, 26 };
                double[] flat = new double[us.Length * 6];
                for (int k = 0; k < us.Length; k++)
                {
                    flat[k * 6] = us[k]; flat[k * 6 + 1] = vs[k]; flat[k * 6 + 2] = z0;
                    flat[k * 6 + 3] = us[k]; flat[k * 6 + 4] = vs[k]; flat[k * 6 + 5] = z1;
                }
                s.Hull(m, flat);
            };
            hull(keel, 0, 3, 2);
            hull(red, 3, 5, 1);
            hull(white, 5, 11, 0);
            hull(wood, 11, 12, 1);
            // the rail of the main deck at the bow and the stern
            foreach (double v in new[] { 30.0, 40.0, d - 8 }) s.Box(steel, w - 14, w - 12.8, v, v + 1.2, 12, 21);
            for (double u = 14; u < w - 14; u += 8) s.Box(steel, u, u + 1.2, d - 4, d - 2.8, 12, 21);
            s.Box(whiteShade, 14, w - 14, d - 4.2, d - 2.6, 20, 21.2);
            // the lower saloon
            s.Box(white, 9, w - 9, 50, d - 34, 12, 34);
            s.Box(band, 8.4, w - 8.4, 49.4, d - 33.4, 30, 33);
            for (double v = 56; v < d - 48; v += 16) { s.Box(dark, w - 9.4, w - 8.4, v - 1, v + 11, 17, 29); s.Box(lit, w - 9, w - 7.8, v, v + 10, 18, 28); }
            for (double u = 14; u < w - 20; u += 14) { s.Box(dark, u - 1, u + 10, d - 34.4, d - 33.4, 17, 29); s.Box(lit, u, u + 9, d - 34, d - 32.8, 18, 28); }
            // the upper deck, wider than the saloons, with its open end aft
            s.Box(whiteShade, 5, w - 5, 42, d - 18, 34, 37);
            s.Box(white, 12, w - 12, 56, 180, 37, 56);
            for (double v = 62; v < 170; v += 14) { s.Box(dark, w - 12.4, w - 11.4, v - 1, v + 9, 41, 52); s.Box(lit, w - 12, w - 10.8, v, v + 8, 42, 51); }
            for (double u = 17; u < w - 22; u += 13) { s.Box(dark, u - 1, u + 9, 179.6, 180.6, 41, 52); s.Box(lit, u, u + 8, 180, 181.2, 42, 51); }
            for (double v = 186; v < d - 20; v += 13) { s.Box(steel, w - 6.4, w - 5.2, v, v + 1.2, 37, 46); }
            for (double u = 7; u < w - 6; u += 11) s.Box(steel, u, u + 1.2, d - 19.4, d - 18.2, 37, 46);
            s.Box(whiteShade, w - 6.4, w - 5, 184, d - 18, 45, 46.4);
            s.Box(whiteShade, 5, w - 5, d - 19.6, d - 18, 45, 46.4);
            foreach (double v in new[] { 196.0, 216.0 }) { s.Box(wood, 14, w - 16, v, v + 5, 37, 41); s.Box(wood, 14, w - 16, v - 1.6, v, 41, 46); }
            s.Box(white, 9, w - 9, 52, 186, 56, 59);                                            // its roof
            // the bridge, glazed all round, with a flat cap
            s.Box(white, 18, w - 18, 60, 92, 59, 66);
            s.Box(dark, 17.4, w - 17.4, 59.4, 92.6, 66, 74);
            s.Box(lit, w - 18.4, w - 17, 62, 90, 67, 73);
            s.Box(lit, 20, w - 20, 92, 93.2, 67, 73);
            for (double v = 68; v < 90; v += 8) s.Box(white, w - 18, w - 16.6, v, v + 1.4, 66, 74);
            s.Box(white, 15, w - 15, 56, 96, 74, 77);
            // the one funnel, with the colour of its line and a black top
            s.Frustum(white, 'z', w / 2, 132, 59, 14, 12, 11.4, 14);
            s.Frustum(band, 'z', w / 2, 132, 73, 12, 11.4, 10.8, 14);
            s.Frustum(white, 'z', w / 2, 132, 85, 3, 10.8, 10.6, 14);
            s.Frustum(keel, 'z', w / 2, 132, 88, 8, 10.8, 10.2, 14);
            // mast, boats and lifebuoys
            s.Box(steel, w / 2 - 0.8, w / 2 + 0.8, 106, 107.6, 59, 98);
            s.Box(steel, w / 2 - 8, w / 2 + 8, 106.2, 107.4, 86, 87.4);
            s.Sphere(RMat.Lamp(Pal.Night ? Pal.NeonWhite : 0xE8E8E8), w / 2, 106.8, 99, 2);
            foreach (double v in new[] { 154.0, 100.0 }) s.Hull(RMat.Of(Ramp.Orange, 2), w - 16, v, 63, w - 10, v + 5, 63, w - 10, v + 17, 63, w - 16, v + 22, 63, w - 20, v + 5, 63, w - 20, v + 17, 63, w - 15, v + 6, 59, w - 15, v + 16, 59);
            foreach (double v in new[] { 76.0, 150.0 }) { s.Sphere(RMat.Of(Ramp.Red, 2), w - 8, v, 24, 3.4); s.Sphere(white, w - 6.4, v, 24, 1.8); }
            s.Box(RMat.Lamp(Pal.NeonGreen), w - 12, w - 10, 94, 96, 74, 76);
            Sprite sp = s.Render(true);
            string name = Loc.T(FerryShow.Places[line % FerryShow.Places.Length]);
            FaceText(sp, name, w - 8, 200 + PixelFont.Width(name), 11, 0x1B2A44, 2, true);              // aft of the gangway, which would hide it
            return sp;
        }

        // ---------- the house and the lighthouse ----------

        static Sprite MakeFerryHouse(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24, face = d - 4, dm = (SeaSheet.HouseDoor - t.I0) * 24;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.White, 3), wallShade = RMat.Of(Ramp.White, 2), trim = RMat.Of(Ramp.Sea, 1), plinth = RMat.Of(Ramp.Stone, 1), roof = RMat.Of(Ramp.Terra, 1), roofLight = RMat.Of(Ramp.Terra, 2), dark = RMat.Of(Ramp.Dark, 1);
            RMat lit = Pal.Night ? RMat.Lamp(Pal.WarmLightDeep) : RMat.Glassy(0);
            s.Shadow(w / 2 + 8, d / 2 + 8, w / 2 + 6, d / 2 + 6);
            s.Box(plinth, 0, w, 0, d - 2, 0, 4);
            s.Box(wall, 4, w - 4, 4, face, 4, 52);
            s.Box(trim, 2, w - 2, 2, face + 2, 52, 56);
            // arched windows along the water side and the end
            for (double u = 18; u < w - 24; u += 34)
            {
                if (Math.Abs(u + 11 - dm) < 36) continue;
                Arched(s, trim, lit, u + 11, face, 10, 12, 34, false);
            }
            for (double v = 22; v < face - 24; v += 34)
            {
                s.Box(trim, w - 5.2, w - 3.0, v - 2, v + 18, 10, 42); s.Box(dark, w - 5.4, w - 2.4, v, v + 16, 12, 39); s.Box(lit, w - 4.6, w - 1.8, v + 1.4, v + 14.6, 13, 38);
            }
            // the door: two glass leaves under a canopy
            s.Box(trim, dm - 22, dm + 22, face - 0.5, face + 2.0, 4, 44);
            s.Box(dark, dm - 19, dm + 19, face - 0.4, face + 2.4, 4, 40);
            s.Box(lit, dm - 17, dm - 1, face + 1.4, face + 3.0, 6, 38); s.Box(lit, dm + 1, dm + 17, face + 1.4, face + 3.0, 6, 38);
            s.Box(trim, dm - 30, dm + 30, face, face + 12, 44, 47);
            // a low hipped roof with a deep eave
            s.Hull(roof, -4, -4, 56, w + 4, -4, 56, -4, face + 8, 56, w + 4, face + 8, 56, 26, d / 2, 80, w - 26, d / 2, 80);
            for (double u = 10; u < w - 6; u += 18) s.Box(wallShade, u, u + 2, face + 2, face + 7, 52, 56);
            // the raised middle with a clock face and the name board over the door
            s.Box(wall, dm - 34, dm + 34, face - 20, face + 1, 56, 76);
            s.Hull(roofLight, dm - 38, face - 24, 76, dm + 38, face - 24, 76, dm - 38, face + 4, 76, dm + 38, face + 4, 76, dm - 12, face - 10, 94, dm + 12, face - 10, 94);
            s.Frustum(trim, 'v', dm, 66, face + 0.4, 1.4, 9, 9, 16);
            s.Frustum(RMat.Of(Ramp.White, 3), 'v', dm, 66, face + 1.6, 0.8, 7, 7, 16);
            s.Box(dark, dm - 0.6, dm + 0.6, face + 2.2, face + 2.8, 66, 71); s.Box(dark, dm, dm + 4, face + 2.2, face + 2.8, 65.4, 66.6);
            string name = Loc.T("FERRY PIER");
            double half = PixelFont.Width(name) + 5;
            s.Box(RMat.Of(Ramp.Sea, 0), dm - half, dm + half, face + 11.4, face + 13, 47, 58);
            Sprite sp = s.Render(true);
            FaceText(sp, name, dm - PixelFont.Width(name) + 1, face + 13.2, 56, 0xFFF4D8, 2, false);
            return sp;
        }

        static Sprite MakeLighthouse(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24, c = w / 2, cv = d / 2;
            RayScene s = new RayScene();
            RMat rock = RMat.Of(Ramp.Stone, 1), rockDark = RMat.Of(Ramp.Slate, 1), white = RMat.Of(Ramp.White, 3), red = RMat.Of(Ramp.Red, 2), dark = RMat.Of(Ramp.Dark, 1), steel = RMat.Of(Ramp.Steel, 1);
            s.Frustum(rockDark, 'z', c, cv, 0, 7, c + 2, c - 6, 9);
            s.Frustum(rock, 'z', c, cv, 7, 6, c - 7, c - 14, 8);
            foreach (double[] r in new[] { new[] { 10.0, 52.0, 8.0 }, new[] { 54.0, 14.0, 9.0 }, new[] { 58.0, 50.0, 7.0 }, new[] { 12.0, 16.0, 7.0 } }) s.Sphere(rock, r[0], r[1], 3, r[2]);
            double z = 13, r0 = 15;
            for (int k = 0; k < 5; k++)
            {
                double r1 = r0 - 1.3;
                s.Frustum(k % 2 == 0 ? white : red, 'z', c, cv, z, 16, r0, r1, 16);
                z += 16; r0 = r1;
            }
            s.Box(dark, c - 3, c + 3, cv + 13, cv + 15.4, 13, 26);                              // the door
            s.Box(dark, c - 2, c + 2, cv + 10.6, cv + 12.6, 52, 60);
            s.Frustum(steel, 'z', c, cv, z, 3, 14, 14, 16);                                    // the gallery
            for (int k = 0; k < 12; k++) { double a = k * Math.PI / 6; s.Box(steel, c + Math.Cos(a) * 12.6 - 0.6, c + Math.Cos(a) * 12.6 + 0.6, cv + Math.Sin(a) * 12.6 - 0.6, cv + Math.Sin(a) * 12.6 + 0.6, z + 3, z + 9); }
            s.Frustum(Pal.Night ? RMat.Lamp(Pal.LampLight) : RMat.Glassy(0), 'z', c, cv, z + 3, 13, 8, 8, 12);
            s.Frustum(red, 'z', c, cv, z + 16, 10, 10, 1.4, 12);
            s.Sphere(RMat.Of(Ramp.Yellow, 2), c, cv, z + 28, 2.4);
            return s.Render(true);
        }

        // ---------- anglers, little boats, gulls ----------

        static void SeaLife(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            double hour = (seconds / 3600.0) % 24.0;
            if (hour >= 5.0 && hour < 22.5)
                for (int k = 0; k < SeaShow.Anglers; k++)
                {
                    double i, j, bite;
                    SeaShow.Angler(k, seconds, out i, out j, out bite);
                    int style = 9950 + k * 3;
                    double ai = i, aj = j, under = bite;
                    items.Add(MovingItem(g, ItemKind.Walker, ai - 0.2, ai + 0.2, aj - 0.2, aj + 0.2, 0, 22, 56, delegate(Px q)
                    {
                        Iso qg = new Iso(q, g.Ox, g.Oy);
                        int x = qg.X(ai, aj), y = qg.Y(ai, aj, 0);
                        q.R(x + 6, y - 4, 5, 4, Pal.C(Ramp.Blue, 1)); q.R(x + 6, y - 4, 5, 1, Pal.C(Ramp.Blue, 3));       // the bucket
                        DrawFigure(q, Casting.Of(style, Casting.Anybody), PoseKind.Sit, 0, Posing.Heading(0, 1), x, y + 3, false);
                        Point hand = qg.Pt(ai, aj + 0.3, 9), tip = qg.Pt(ai, aj + 1.4, 36), floats = qg.Pt(ai, aj + 1.9, -7);
                        floats.Y += (int)Math.Round(under * 3 + Math.Sin(seconds * 2 + style) * 0.8);
                        qg.Line(hand.X, hand.Y, tip.X, tip.Y, Pal.C(Ramp.Dark, 1), 1);
                        qg.Line(tip.X, tip.Y, floats.X, floats.Y, Pal.C(Ramp.Steel, 3), 1);
                        if (under < 0.5) q.R(floats.X - 1, floats.Y - 1, 3, 3, Pal.C(Ramp.Red, 2));
                        if (under > 0) { q.RA(floats.X - 5, floats.Y + 1, 4, 1, Pal.Shift(0xE8F4F8), (int)(under * 220)); q.RA(floats.X + 3, floats.Y + 1, 4, 1, Pal.Shift(0xE8F4F8), (int)(under * 220)); }
                    }));
                }
            // people at the tea tables, on the two chairs nearest to the viewer; who sits there changes every few minutes
            if (hour >= 7.0 && hour < 23.0)
                foreach (AnnexThing t in annexSheet.Things)
                {
                    if (t.Kind != AnnexKind.TableSet) continue;
                    for (int chair = 0; chair < 2; chair++)
                    {
                        int h = City.Hash((int)(t.I0 * 10) + chair * 1000, (int)(t.J0 * 10) + (int)(seconds / 240), 9961);
                        if (h % 5 < 2) continue;
                        double a = t.I0 + (chair == 0 ? 22 : 36) / 24.0, b = t.J0 + (chair == 0 ? 36 : 22) / 24.0;
                        int style = h / 5, face = chair == 0 ? Posing.Heading(0, -1) : Posing.Heading(-1, 0);
                        items.Add(MovingItem(g, ItemKind.Walker, a - 0.1, a + 0.1, b - 0.1, b + 0.1, 0, 22, 14, delegate(Px q)
                        {
                            DrawFigure(q, Casting.Of(style, Casting.Anybody), PoseKind.Sit, 0, face, g.X(a, b), g.Y(a, b, 0) - 2, false);
                        }));
                    }
                }
            for (int k = 0; k < SeaShow.Boats; k++)
            {
                double i, j, bob;
                SeaShow.Boat(k, seconds, out i, out j, out bob);
                int colour = k;
                Sprite sp = AnnexSprite("dinghy" + k + (Pal.Night ? "n" : "d"), delegate { return MakeDinghy(colour); });
                int x = g.X(i - 1.2, j - 0.6), y = g.Y(i - 1.2, j - 0.6, 0) + (int)Math.Round(bob);
                items.Add(Mk(ItemKind.Prop, new Box3(i - 1.2, i + 1.2, j - 0.6, j + 0.6, 0, 22), x - sp.Ax, y - sp.Ay, x - sp.Ax + sp.Bmp.Width, y - sp.Ay + sp.Bmp.Height, delegate(Px q) { Stamp(q, sp, x, y); }));
            }
            for (int k = 0; k < SeaShow.Gulls; k++)
            {
                double i, j, h, flap, di, dj;
                SeaShow.Gull(k, seconds, out i, out j, out h, out flap, out di, out dj);
                if (Pal.Night && k >= 3) continue;                                              // most of them sleep
                double gi = i, gj = j, gh = h, beat = flap, hi = di, hj = dj;
                items.Add(Over(g, gi, gj, gh, 12, delegate(Px q)
                {
                    int x = g.X(gi, gj), y = g.Y(gi, gj, gh), wing = (int)Math.Round(beat * 3);
                    int white = Pal.Shift(0xF4F4F0), grey = Pal.Shift(0xA8B0BC), beak = Pal.Shift(0xE8A030);
                    int ahead = (hi - hj) >= 0 ? 1 : -1;
                    q.R(x - 2, y, 5, 2, white);
                    q.P(x + ahead * 3, y, white); q.P(x + ahead * 4, y, beak);
                    for (int a = 1; a <= 5; a++)
                    {
                        int dy = -wing * a / 4;
                        q.P(x - a, y + dy, a > 3 ? grey : white); q.P(x + a, y + dy, a > 3 ? grey : white);
                    }
                }));
            }
        }

        static Sprite MakeDinghy(int colour)
        {
            Ramp[] ramps = { Ramp.Blue, Ramp.Red, Ramp.Green, Ramp.Yellow };
            RayScene s = new RayScene();
            RMat side = RMat.Of(ramps[colour % ramps.Length], 2), inside = RMat.Of(Ramp.Wood, 1), trim = RMat.Of(Ramp.White, 3), wood = RMat.Of(Ramp.Wood, 2);
            double w = 2.4 * 24, d = 1.2 * 24;
            s.Hull(side, 8, d / 2 - 8, 0, 8, d / 2 + 8, 0, w - 18, d / 2 - 8, 0, w - 18, d / 2 + 8, 0, w - 6, d / 2, 0,
                3, 3, 8, 3, d - 3, 8, w - 16, 2, 8, w - 16, d - 2, 8, w, d / 2, 9);
            s.Hull(trim, 3, 3, 8, 3, d - 3, 8, w - 16, 2, 8, w - 16, d - 2, 8, w, d / 2, 9, 3, 3, 9, 3, d - 3, 9, w - 16, 2, 9, w - 16, d - 2, 9, w, d / 2, 10);
            s.Box(inside, 6, w - 16, 6, d - 6, 9, 9.8);
            foreach (double u in new[] { 14.0, 30.0 }) s.Box(wood, u, u + 4, 4, d - 4, 9.8, 11);
            if (colour % 2 == 0) { s.Box(trim, 36, 37.4, d / 2 - 0.7, d / 2 + 0.7, 9, 24); s.Box(RMat.Of(Ramp.Red, 2), 28, 36, d / 2 - 0.4, d / 2 + 0.4, 19, 23); }
            return s.Render(true);
        }
    }
}
