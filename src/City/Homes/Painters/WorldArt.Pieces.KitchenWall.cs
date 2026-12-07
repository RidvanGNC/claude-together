// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // What hangs on the far walls in a kitchen (wall cupboards, the hood over the cooker, shelves and rails; heights in HomeScale), the steam over a pan,
    // and the test kitchen of the previews. The wall things are built with the same renderer and pen as the furniture and kept with the walls of the room.
    static partial class WorldArt
    {
        // The layout gives the heights of HomeScale. A thing that sticks out of a wall also hides the wall below it, so cupboards are hung a little higher and
        // shelves clearly higher than that, or what stands on the worktop would run into them.
        const double CupLift = 2, ShelfFloor = 28, PanRailHigh = 36;

        // WallThing.Seed picks the shape: cupboards (bit 0: glass doors, bit 1: open end), hoods (4 shapes), shelves (4 shapes)
        static bool KitchenWall(Iso g, Interior r, WallThing w)
        {
            if (w.Kind != HomeThing.WallCabinet && w.Kind != HomeThing.Hood && w.Kind != HomeThing.WallShelf) return false;
            HomeLayout lay = r.Data as HomeLayout;
            HomePalette colors = HomePalette.All[(lay == null ? 0 : Math.Abs(lay.Theme)) % HomePalette.All.Length];
            KitchenLook look = KitchenLookOf(colors);
            int seed = Math.Abs(w.Seed);
            if (w.Kind == HomeThing.WallCabinet)
            {
                Glaze(g.P.G, 0x000000, 46, WallQuad(g, w.North, w.A + 0.04, w.B + 0.1, w.Z0 + CupLift - 2.5, w.Z0 + CupLift + 3));          // its shadow on the wall
                KitchenOnWall(g, w, colors, delegate(HomeBrush b, double len) { KitchenCupboard(b, look, len, w.Z0, w.Z1, seed); });
            }
            else if (w.Kind == HomeThing.Hood)
            {
                Glaze(g.P.G, 0x000000, 36, WallQuad(g, w.North, w.A + 0.06, w.B + 0.12, w.Z0 - 2, w.Z0 + 3));
                KitchenOnWall(g, w, colors, delegate(HomeBrush b, double len) { KitchenHood(b, look, len, w.Z0, w.Z1, seed % 4); });
            }
            else
            {
                double board = Math.Max(Math.Round(w.Z0), ShelfFloor);
                if (seed % 4 != 2) Glaze(g.P.G, 0x000000, 40, WallQuad(g, w.North, w.A + 0.06, w.B + 0.1, board - 2.2, board));
                KitchenOnWall(g, w, colors, delegate(HomeBrush b, double len) { KitchenShelf(b, look, len, w.Z0, w.Z1, seed); });
            }
            return true;
        }

        // builds a thing in a frame of its own on a far wall (u along it, v out of it, z the height above the floor) and paints it onto the picture of the walls
        static void KitchenOnWall(Iso g, WallThing w, HomePalette colors, Action<HomeBrush, double> paint)
        {
            double len = Math.Round((w.B - w.A) * 24);
            RayScene s = new RayScene(); s.LaterWins = true; s.Creases = true;
            Heading front = w.North ? Heading.South : Heading.East;
            s.Xf = delegate(double u, double v, double z)
            {
                double i, j;
                HomePieces.Turn(front, len, 0, u, v, out i, out j);
                return new[] { i, j, z };
            };
            HomeBrush b = new HomeBrush(); b.S = s; b.Front = front; b.Colors = colors; b.Seed = w.Seed;
            kitchenSolids.Clear();
            paint(b, len);
            Sprite sp = s.Render(true);
            double ci = w.North ? w.A : 0, cj = w.North ? 0 : w.A;
            g.P.G.DrawImageUnscaled(sp.Bmp, g.X(ci, cj) - sp.Ax, g.Y(ci, cj, 0) - sp.Ay);
            sp.Free();
        }

        // ---------- cupboards ----------

        const double CupDeep = 5;

        static void KitchenCupboard(HomeBrush b, KitchenLook look, double len, double z0, double z1, int seed)
        {
            double lo = Math.Round(z0) + CupLift, hi = Math.Round(z1) + CupLift;
            int doors = Math.Max(1, (int)Math.Round(len / 10.0));
            bool openEnd = (seed & 2) != 0 && doors >= 2;
            double each = len / doors, closed = openEnd ? len - each : len;
            KBox(b, RMat.Of(look.Front), 0, closed, 0, CupDeep, lo, hi);
            KBox(b, RMat.Of(look.Front, 1), -0.4, closed + 0.4, 0, CupDeep + 0.4, hi, hi + 1);          // the cornice
            KitchenPen pen = new KitchenPen(b.S);
            int t = pen.Tone(KitchenFaceFront);
            for (int n = 0; n < doors - (openEnd ? 1 : 0); n++)
            {
                double a0 = Math.Round(n * each), a1 = Math.Round((n + 1) * each);
                bool glass = (seed & 1) != 0 && n % 2 == (doors > 2 ? 1 : 0);
                bool leftHinge = n % 2 == 0;
                if (!glass)
                {
                    KitchenLeaf(pen, CupDeep, a0, a1, lo, hi, look, PullNone);
                    if (look.Door != DoorGroove)                     // the handle near the lower edge
                    {
                        double ha = leftHinge ? a1 - 2 : a0 + 2;
                        pen.Fill(KitchenFaceFront, CupDeep, ha, ha + 1, lo + 2, lo + 5, KitchenGrip(look.Handle, look.Front, 0));
                        pen.Fill(KitchenFaceFront, CupDeep, ha, ha + 1, lo + 1, lo + 2, KitchenGrip(look.Handle, look.Front, 1));
                    }
                    else                                             // pulled at the lower edge: a metal lip with a notch
                    {
                        pen.Fill(KitchenFaceFront, CupDeep, a0 + 1, a1, lo + 1, lo + 2, K(Ramp.Steel, 3));
                        double ha = leftHinge ? a1 - 3 : a0 + 1;
                        pen.Fill(KitchenFaceFront, CupDeep, ha, ha + 2, lo + 1, lo + 3, K(Ramp.Steel, 0));
                    }
                    continue;
                }
                int what = seed + n;
                double mid = Math.Round((lo + hi) / 2);
                pen.Paint(KitchenFaceFront, CupDeep, a0, a1, lo, hi, delegate(double a, double z)
                {
                    if (a < a0 + 1 || z >= hi - 1) return KitchenGap(look.Front, t);
                    if (a < a0 + 2 || a >= a1 - 1 || z >= hi - 2 || z < lo + 2) return K(look.Front, t);          // the frame of the door
                    if (z >= mid && z < mid + 1) return K(Ramp.White, 2);                                                                              // the glass shelf
                    int c = (int)Math.Floor(a - a0 - 2);
                    double above = z < mid ? z - (lo + 2) : z - (mid + 1);
                    // a pile of plates below, two cups above
                    if (z < mid && c % 4 < 3 && above < 2) return K(Ramp.White, above < 1 ? 2 : 3);
                    if (z >= mid && c % 3 < 2 && above < 2) return K(what % 2 == 0 ? Ramp.White : Ramp.Sand, above < 1 ? 1 : 3);
                    if (Math.Floor(a - a0) + Math.Floor(z - lo) == 9) return K(Ramp.Glass, 2);                    // one slanting glint
                    return K(Ramp.Glass, 0);
                });
                pen.Fill(KitchenFaceFront, CupDeep, leftHinge ? a1 - 2 : a0 + 1, (leftHinge ? a1 - 2 : a0 + 1) + 1, lo + 2, lo + 5, KitchenGrip(look.Handle, look.Front, 0));
            }
            // under the cupboard: a light rail
            pen.Fill(KitchenFaceFront, CupDeep, 0, closed, lo, lo + 0.9, K(look.Front, t - 1));
            pen.Paint(KitchenFaceRight, closed, 0, CupDeep, lo, hi, delegate(double v, double z) { return v >= CupDeep - 1 ? K(look.Front, pen.Tone(KitchenFaceRight) + 1) : -1; });
            if (!openEnd) return;
            // the open end: a back, a side, two shelves with cups and jars
            double e0 = closed, e1 = len;
            KBox(b, RMat.Of(look.Front, -1), e0, e1, 0, 1, lo, hi);
            KBox(b, RMat.Of(look.Front), e1 - 1, e1, 1, CupDeep, lo, hi);
            double midz = Math.Round((lo + hi) / 2);
            foreach (double z in new[] { lo, midz, hi - 1 }) KBox(b, RMat.Of(look.Front), e0, e1 - 1, 1, CupDeep, z, z + 1);
            KBox(b, RMat.Of(look.Front, 1), closed, len + 0.4, 0, CupDeep + 0.4, hi, hi + 1);
            for (double u = e0 + 1.8; u + 1 < e1 - 1; u += 3.6)             // white cups below, a set of coloured ones above
            {
                KRound(b, RMat.Of(Ramp.White), 'z', u, 3, lo + 1, 2.6, 1.2, 1.2, 8);
                KRound(b, RMat.Of(look.Enamel == Ramp.Dark ? Ramp.Red : look.Enamel), 'z', u, 3, midz + 1, 3, 1.2, 1.2, 8);
            }
        }

        // ---------- hoods ----------

        static void KitchenHood(HomeBrush b, KitchenLook look, double len, double z0, double z1, int shape)
        {
            const double roof = WallH - 3, deep = 8;
            double lo = Math.Round(z0), hi = Math.Round(z1), mid = len / 2;
            KitchenPen pen = new KitchenPen(b.S);
            int t = pen.Tone(KitchenFaceFront);
            Ramp steel = look.Appliance == Ramp.Dark ? Ramp.Dark : Ramp.Steel;
            if (shape == 0)                    // a pyramid of steel with a square chimney
            {
                KBox(b, RMat.Of(steel), 0, len, 0, deep, lo, lo + 2);
                KHull(b, RMat.Of(steel), 0, 0, lo + 2, len, 0, lo + 2, 0, deep, lo + 2, len, deep, lo + 2, mid - 3, 0, hi - 2, mid + 3, 0, hi - 2, mid - 3, 4, hi - 2, mid + 3, 4, hi - 2);
                KBox(b, RMat.Of(steel), mid - 3, mid + 3, 0, 4, hi - 2, roof);
                KBox(b, RMat.Of(steel, -1), mid - 3.3, mid + 3.3, 0, 4.3, hi + 5, hi + 6);
                pen.Paint(KitchenFaceFront, deep, 0, len, lo, lo + 2, delegate(double a, double z)
                {
                    if (z >= lo + 1) return K(steel, 3);
                    return a >= mid - 3 && a < mid + 3 && ((int)Math.Floor(a - mid + 3)) % 2 == 0 ? K(Ramp.Dark, 1) : -1;
                });
                pen.Fill(KitchenFaceFront, 4, mid - 2, mid - 1, hi - 2, roof, K(steel, 3));
            }
            else if (shape == 1)               // built into a cupboard: the cupboard above, a drawn out steel lip below
            {
                lo += CupLift; hi += CupLift;
                KBox(b, RMat.Of(look.Front), 0, len, 0, CupDeep, lo + 3, hi);
                KBox(b, RMat.Of(look.Front, 1), -0.4, len + 0.4, 0, CupDeep + 0.4, hi, hi + 1);
                KitchenLeaf(pen, CupDeep, 0, Math.Round(mid), lo + 3, hi, look, PullNone);
                KitchenLeaf(pen, CupDeep, Math.Round(mid), len, lo + 3, hi, look, PullNone);
                pen.Fill(KitchenFaceFront, CupDeep, mid - 2, mid - 1, lo + 4, lo + 6, KitchenGrip(look.Handle, look.Front, 0));
                pen.Fill(KitchenFaceFront, CupDeep, mid + 2, mid + 3, lo + 4, lo + 6, KitchenGrip(look.Handle, look.Front, 0));
                KBox(b, RMat.Of(steel), 0, len, 0, CupDeep + 2.5, lo, lo + 3);
                pen.Paint(KitchenFaceFront, CupDeep + 2.5, 0, len, lo, lo + 3, delegate(double a, double z)
                {
                    if (z >= lo + 2) return K(steel, 3);
                    if (z >= lo + 1 && a >= 2 && a < len - 2 && ((int)Math.Floor(a)) % 2 == 0) return K(Ramp.Dark, 2);
                    return -1;
                });
            }
            else if (shape == 2)               // a broad canopy of the kitchen's fronts with a shelf for jars
            {
                Ramp r = look.Front;
                KHull(b, RMat.Of(r), 0.5, 0, lo + 2.5, len - 0.5, 0, lo + 2.5, 0.5, deep, lo + 2.5, len - 0.5, deep, lo + 2.5, mid - 4, 0, hi, mid + 4, 0, hi, mid - 4, 4.5, hi, mid + 4, 4.5, hi);
                KBox(b, RMat.Of(r), mid - 4, mid + 4, 0, 4.5, hi, roof);
                KBox(b, RMat.Of(r, 1), mid - 4.6, mid + 4.6, 0, 5.1, hi, hi + 1);
                KBox(b, RMat.Of(Ramp.Wood), -0.6, len + 0.6, 0, deep + 0.8, lo + 1, lo + 2.8);
                KBox(b, RMat.Of(r), 0.5, len - 0.5, 0, deep - 0.5, lo, lo + 1);
                pen.Paint(KitchenFaceFront, 4.5, mid - 4, mid + 4, hi + 2, roof - 2, delegate(double a, double z)
                {
                    bool left = a < mid - 3, right = a >= mid + 3, top = z >= roof - 3, bottom = z < hi + 3;
                    if (a < mid - 3.99 || a >= mid + 3) return right ? K(r, t + 1) : -1;
                    if (left || top) return K(r, t - 1);
                    return bottom ? K(r, t + 1) : -1;
                });
                KitchenJar(b, 2.2, deep - 1, lo + 2.8, 2.4, Ramp.Orange);
                KitchenJar(b, len - 2.4, deep - 1, lo + 2.8, 2.4, Ramp.White);
            }
            else                               // a slanting pane of black glass under a narrow chimney
            {
                KBox(b, RMat.Of(Ramp.Steel), mid - 2.5, mid + 2.5, 0, 3.5, hi - 2, roof);
                KHull(b, RMat.Of(Ramp.Dark, 1), 0, 0, lo, len, 0, lo, 0, deep, lo, len, deep, lo, 0, deep, lo + 1.5, len, deep, lo + 1.5, 0, 0, hi, len, 0, hi, 0, 3, hi, len, 3, hi);
                KBox(b, RMat.Of(Ramp.Steel), -0.2, len + 0.2, deep - 0.5, deep + 0.4, lo, lo + 1.4);
                pen.Fill(KitchenFaceFront, deep + 0.4, mid - 2, mid - 1, lo, lo + 1, K(Ramp.Water, 3));
                pen.Fill(KitchenFaceFront, 3.5, mid - 1.5, mid - 0.5, hi, roof, K(Ramp.Steel, 3));
            }
        }

        // ---------- shelves and rails ----------

        static void KitchenShelf(HomeBrush b, KitchenLook look, double len, double z0, double z1, int seed)
        {
            double lo = Math.Max(Math.Round(z0), ShelfFloor), hi = Math.Max(Math.Round(z1), PanRailHigh);
            int shape = seed % 4;
            KitchenPen pen = new KitchenPen(b.S);
            if (shape == 2)                    // a rail with the pans and tools hanging from it
            {
                KBox(b, RMat.Of(look.Handle == Ramp.Yellow ? Ramp.Yellow : Ramp.Steel), 0, len, 1, 2, hi - 1, hi);
                foreach (double u in new[] { 0.0, len - 1 }) KBox(b, RMat.Of(Ramp.Dark, 2), u, u + 1, 0, 1.4, hi - 1.6, hi + 0.6);
                int n = 0;
                for (double u = 3.5; u + 2.5 < len; u += 6.5, n++)
                {
                    int kind = (n + seed / 4) % 4;
                    KBox(b, RMat.Of(Ramp.Steel, -1), u - 0.5, u + 0.5, 1, 2, hi - 4, hi - 1);
                    if (kind == 0)             // a pan, seen flat
                    {
                        KRound(b, RMat.Of(Ramp.Dark, 2), 'v', u, hi - 7, 1, 1.4, 3, 3, 12);
                        KRound(b, RMat.Of(Ramp.Steel, -1), 'v', u, hi - 7, 2.4, 0.3, 1.9, 1.9, 12);
                    }
                    else if (kind == 1)        // a ladle
                    {
                        KBox(b, RMat.Of(Ramp.Steel), u - 0.5, u + 0.5, 1, 2, hi - 7, hi - 4);
                        KBall(b, RMat.Of(Ramp.Steel), u, 2, hi - 8, 1.4);
                    }
                    else if (kind == 2)        // a wooden spatula
                    {
                        KBox(b, RMat.Of(Ramp.Wood, 1), u - 0.5, u + 0.5, 1, 2, hi - 6, hi - 4);
                        KBox(b, RMat.Of(Ramp.Wood, 1), u - 1.2, u + 1.2, 1, 2, hi - 9.5, hi - 6);
                    }
                    else                       // a copper pot
                    {
                        KRound(b, RMat.Of(Ramp.Orange, -1), 'z', u, 2.6, hi - 8.5, 4, 2.2, 2.4, 10);
                    }
                }
                return;
            }
            // boards well apart (the things of the lower one stay clear of the upper one), each on two brackets that show below it
            double[] boards = shape == 1 ? new[] { lo - 1, lo + 13 } : new[] { lo };
            Ramp wood = shape == 3 && !KitchenPale(look.Front) ? look.Front : Ramp.Wood;
            int part = 0;
            foreach (double z in boards)
            {
                KBox(b, RMat.Of(wood), 0, len, 0, 4.4, z, z + 1.4);
                foreach (double u in new[] { 2.0, len - 3.6 })
                {
                    KBox(b, RMat.Of(Ramp.Dark, 2), u, u + 1.6, 0, 0.8, z - 6, z);                            // the leg on the wall
                    KHull(b, RMat.Of(Ramp.Dark, 2), u, 0, z - 5.5, u + 1.6, 0, z - 5.5, u, 0, z, u + 1.6, 0, z, u, 4, z, u + 1.6, 4, z);
                }
                KitchenShelfThings(b, look, len, z + 1.4, seed / 4 + part * 2, shape == 3);
                part++;
            }
        }

        const int ShelfJar = 0, ShelfCup = 1, ShelfPlant = 2, ShelfPot = 3;

        // two or three large things with bare board between them: a storing jar, a mug, a pot of herbs, a cooking pot (on a spice shelf: jars of spice)
        static void KitchenShelfThings(HomeBrush b, KitchenLook look, double len, double z, int seed, bool spices)
        {
            int count = Math.Max(1, Math.Min(3, (int)(len / 9)));
            int n = Math.Abs(seed);
            Ramp bright = look.Enamel == Ramp.Dark || look.Enamel == Ramp.White || look.Enamel == Ramp.Cream ? Ramp.Red : look.Enamel;
            for (int k = 0; k < count; k++)
            {
                double u = Math.Round(len * (k + 0.5) / count);
                if (spices)
                {
                    Ramp spice = new[] { Ramp.Red, Ramp.Yellow, Ramp.Green }[(n + k) % 3];
                    KRound(b, RMat.Of(spice), 'z', u, 2.4, z, 3.6, 2, 2, 10);
                    KRound(b, RMat.Of(Ramp.White), 'z', u, 2.4, z + 1.2, 1.2, 2.1, 2.1, 10);             // the label
                    KRound(b, RMat.Of(Ramp.Dark, 2), 'z', u, 2.4, z + 3.6, 1.2, 1.7, 1.7, 10);
                    continue;
                }
                switch ((n + k) % 4)
                {
                    case ShelfJar:                         // a tall jar of pasta or coffee with a cork lid and its knob
                        Ramp content = (n / 4 + k) % 2 == 0 ? Ramp.Yellow : Ramp.Orange;
                        KRound(b, RMat.Of(content), 'z', u, 2.4, z, 3.4, 2.4, 2.4, 12);
                        KRound(b, RMat.Of(Ramp.White), 'z', u, 2.4, z + 3.4, 0.8, 2.4, 2.4, 12);          // the glass above what is in it
                        KRound(b, RMat.Of(Ramp.Wood, -1), 'z', u, 2.4, z + 4.2, 1.2, 2, 2, 12);
                        KBall(b, RMat.Of(Ramp.Wood, -1), u, 2.4, z + 5.7, 0.7);
                        break;
                    case ShelfCup:                         // a mug with its handle standing out and coffee in it
                        Ramp mug = bright == Ramp.Red ? Ramp.Blue : Ramp.Red;
                        KRound(b, RMat.Of(mug), 'z', u - 1.2, 2.4, z, 3.8, 1.9, 1.9, 12);
                        KRound(b, RMat.Of(Ramp.White, 1), 'z', u - 1.2, 2.4, z + 3.8, 0.9, 2.1, 2.1, 12);       // a white rim
                        KRound(b, RMat.Of(Ramp.Wood, -2), 'z', u - 1.2, 2.4, z + 4.7, 0.2, 1.3, 1.3, 12);
                        KBox(b, RMat.Of(Ramp.White), u + 0.6, u + 4, 2.1, 2.9, z + 3, z + 3.8);                // and a white handle
                        KBox(b, RMat.Of(Ramp.White), u + 3.1, u + 4, 2.1, 2.9, z + 0.8, z + 3);
                        KBox(b, RMat.Of(Ramp.White), u + 0.6, u + 3.1, 2.1, 2.9, z + 0.8, z + 1.5);
                        break;
                    case ShelfPlant:                       // a clay pot with a rim and leaves that stand out unevenly
                        KRound(b, RMat.Of(Ramp.Terra, 1), 'z', u, 2.4, z, 2.6, 1.5, 2.1, 10);
                        KRound(b, RMat.Of(Ramp.Terra, 2), 'z', u, 2.4, z + 2.6, 0.9, 2.4, 2.4, 10);
                        RMat leaf = RMat.Leaf(Ramp.Leaf);
                        KBall(b, leaf, u - 2, 2.4, z + 5, 1.3); KBall(b, leaf, u + 0.2, 2.4, z + 4.8, 1.5);
                        KBall(b, leaf, u + 2.1, 2.4, z + 4.2, 1.1); KBall(b, leaf, u - 0.4, 2.4, z + 6.8, 1.2); KBall(b, leaf, u + 1.5, 2.4, z + 6.2, 0.9);
                        break;
                    default:                               // a cooking pot with two handles, its lid and knob
                        Ramp pot = (n / 4) % 2 == 0 ? bright : Ramp.Blue;
                        KRound(b, RMat.Of(pot), 'z', u, 2.4, z, 3.4, 2.9, 2.9, 12);
                        KBox(b, RMat.Of(Ramp.Dark, 2), u - 4, u - 2.6, 2, 2.9, z + 2.2, z + 3.2);
                        KBox(b, RMat.Of(Ramp.Dark, 2), u + 2.6, u + 4, 2, 2.9, z + 2.2, z + 3.2);
                        KRound(b, RMat.Of(Ramp.Steel, 1), 'z', u, 2.4, z + 3.4, 1.2, 3, 1.8, 12);
                        KBall(b, RMat.Of(Ramp.Dark, 2), u, 2.4, z + 5.2, 0.8);
                        break;
                }
            }
        }

        // ---------- what moves ----------

        // steam over the pan while somebody cooks; seen from behind it is part of the picture of the cooker instead (see KitchenPot)
        static void KitchenLive(Px p, Iso g, InteriorLife life, AnimFrame f)
        {
            foreach (RoomPerson q in life.People)
            {
                if (!q.Arrived || q.Leaving || q.Spot == null) continue;
                RoomThing t = q.Spot.Owner;
                if (t == null || t.Kind != HomeThing.Stove || (t.Front != Heading.South && t.Front != Heading.East)) continue;
                HomePiece piece = HomePieces.Get(HomeThing.Stove);
                double oi, oj;
                HomePieces.Turn(t.Front, HomeScale.Px(piece.Width), HomeScale.Px(piece.Depth), KitchenBurners[0][0], KitchenBurners[0][1], out oi, out oj);
                int x = g.X(t.PI + oi / 24, t.PJ + oj / 24), y = g.Y(t.PI + oi / 24, t.PJ + oj / 24, RunH + 6);
                int white = Pal.Shift(0xF0F4FA);
                for (int k = 0; k < 3; k++)
                {
                    double phase = ((f.Ms / 90.0 + k * 5) % 15) / 15.0;
                    int up = (int)Math.Round(phase * 13), side = (int)Math.Round(Math.Sin(phase * 6 + k * 2) * 2);
                    int alpha = (int)(230 * (1 - phase * 0.8));
                    p.RA(x + side - 1, y - up - 2, 2, 3, white, alpha);
                    p.RA(x + side, y - up - 4, 2, 2, white, alpha * 3 / 4);
                }
            }
        }

        // ---------- the test kitchen of the previews ("kitchen:<number>" in HomePreview) ----------

        // two runs along the far walls with everything that hangs over them, and an island; numbers from 100 on show every shape of one piece (100 + HomeThing)
        static PreviewLife KitchenPreview(int number, int people)
        {
            if (number >= 100) return KitchenSheet(number - 100, people);
            Interior r = new Interior();
            r.Kind = InteriorKind.Home; r.Variant = 9500 + number; r.W = 5; r.D = 4;
            HomeLayout lay = new HomeLayout(); r.Data = lay; lay.Theme = number % 8;
            HomeRoom h = new HomeRoom(); h.Kind = PlanRoomKind.Kitchen; h.I1 = r.W; h.J1 = r.D; lay.Rooms.Add(h);
            double run = HomeScale.Tiles(HomePieces.KitchenRunDeep);
            // along the north wall
            int[] north = { HomeThing.Counter, HomeThing.Counter, HomeThing.Stove, HomeThing.Counter, HomeThing.Sink, HomeThing.Dishwasher, HomeThing.Counter, HomeThing.Fridge };
            double i = 0.02 + run, stoveAt = 0;
            int n = number * 3;
            double[] starts = new double[north.Length + 1];
            for (int k = 0; k < north.Length; k++)
            {
                double di, dj;
                HomePieces.Footprint(HomePieces.Get(north[k]), Heading.South, out di, out dj);
                starts[k] = i;
                if (north[k] == HomeThing.Stove) stoveAt = i;
                HomePieces.Put(r, north[k], i, 0.02, Heading.South, north[k] == HomeThing.Counter ? n + k * 3 : number + (north[k] == HomeThing.Stove || north[k] == HomeThing.Fridge ? number / 4 : 0));
                i += di;
            }
            starts[north.Length] = i;
            // along the west wall
            double j = 0.02;
            foreach (int styleOf in new[] { n + 1, n + 4, n + 6, n + 5 })
            {
                double di, dj;
                HomePieces.Footprint(HomePieces.Get(HomeThing.Counter), Heading.East, out di, out dj);
                HomePieces.Put(r, HomeThing.Counter, 0.02, j, Heading.East, styleOf);
                j += dj;
            }
            double low = HomeScale.Px(HomeScale.WallCabinetLowCm), top = HomeScale.Px(HomeScale.WallCabinetTopCm);
            r.Wall(HomeThing.WallCabinet, true, starts[0], starts[2], low, top).Seed = number;
            r.Wall(HomeThing.Hood, true, stoveAt, stoveAt + 0.5, HomeScale.Px(HomeScale.HoodLowCm), HomeScale.Px(HomeScale.HoodTopCm)).Seed = number;
            r.Wall(HomeThing.WallCabinet, true, starts[3], starts[4] + 0.1, low, top).Seed = number + 3;
            r.Wall(HomeThing.WallShelf, true, starts[4] + 0.2, starts[7] - 0.55, HomeScale.Px(HomeScale.WallShelfLowCm), HomeScale.Px(HomeScale.WallShelfTopCm)).Seed = number;
            r.Wall(HomeThing.WallCabinet, false, 0.5, 1.4, low, top).Seed = number + 1;
            r.Wall(HomeThing.WallShelf, false, 1.55, 2.4, HomeScale.Px(HomeScale.WallShelfLowCm), HomeScale.Px(HomeScale.WallShelfTopCm)).Seed = number + 2;
            HomePieces.Put(r, HomeThing.Island, 1.7, 1.9, (number / 4) % 2 == 0 ? Heading.South : Heading.North, number);
            PreviewLife life = new PreviewLife(r);
            if (people == 1) life.Stand(3.8, 2.2, Heading.South, 3);
            if (people == 2) { int k = 0; foreach (RoomSpot s in r.Spots) life.Use(s, 17 * ++k); }
            return life;
        }

        static PreviewLife KitchenSheet(int kind, int people)
        {
            HomePiece piece = HomePieces.Get(kind);
            if (piece == null)
            {
                // a wall thing: every shape on both walls
                Interior w = new Interior();
                w.Kind = InteriorKind.Home; w.Variant = 9600 + kind; w.W = 7; w.D = 7;
                HomeLayout wl = new HomeLayout(); w.Data = wl;
                HomeRoom wr = new HomeRoom(); wr.Kind = PlanRoomKind.Kitchen; wr.I1 = w.W; wr.J1 = w.D; wl.Rooms.Add(wr);
                double lowCm = kind == HomeThing.Hood ? HomeScale.HoodLowCm : (kind == HomeThing.WallShelf ? HomeScale.WallShelfLowCm : HomeScale.WallCabinetLowCm);
                double topCm = kind == HomeThing.Hood ? HomeScale.HoodTopCm : (kind == HomeThing.WallShelf ? HomeScale.WallShelfTopCm : HomeScale.WallCabinetTopCm);
                double span = kind == HomeThing.Hood ? 0.5 : 1.2;
                for (int s = 0; s < 4; s++)
                {
                    double at = 0.3 + s * 1.65;
                    w.Wall(kind, true, at, at + span, HomeScale.Px(lowCm), HomeScale.Px(topCm)).Seed = s + (kind == HomeThing.WallShelf ? s * 4 : 0);
                    w.Wall(kind, false, at, at + span, HomeScale.Px(lowCm), HomeScale.Px(topCm)).Seed = s + (kind == HomeThing.WallShelf ? s * 4 + 4 : 0);
                }
                return new PreviewLife(w);
            }
            Interior r = new Interior();
            int cell = piece.Width > 100 ? 3 : 2;
            r.Kind = InteriorKind.Home; r.Variant = 9700 + kind; r.W = cell * 4; r.D = cell * piece.Variants;
            HomeLayout lay = new HomeLayout(); r.Data = lay;
            HomeRoom h = new HomeRoom(); h.Kind = PlanRoomKind.Living; h.I1 = r.W; h.J1 = r.D; lay.Rooms.Add(h);
            PreviewLife life = new PreviewLife(r);
            Heading[] fronts = { Heading.South, Heading.East, Heading.North, Heading.West };
            for (int row = 0; row < piece.Variants; row++)
                for (int col = 0; col < 4; col++)
                {
                    double di, dj;
                    HomePieces.Footprint(piece, fronts[col], out di, out dj);
                    int spots = r.Spots.Count;
                    HomePieces.Put(r, kind, col * cell + (cell - di) / 2, row * cell + (cell - dj) / 2, fronts[col], row);
                    if (people == 2) for (int k = spots; k < r.Spots.Count; k++) life.Use(r.Spots[k], 17 * (k + 1));
                    if (people == 1) life.Stand(col * cell + cell - 0.35, row * cell + 0.45, Heading.South, 3);
                }
            return life;
        }
    }
}
