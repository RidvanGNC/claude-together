// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The map of trade and food, the drive-through: the red house of Burgalo (made up, Brands) with its two windows towards the lane and a see-through roof over them, the two menu boards of
    // the order lanes, a tall sign, the marks on the asphalt, and the queue of cars (DriveShow, a pure function of the time).
    static partial class WorldArt
    {
        static bool DriveItem(List<Item> items, Iso g, AnnexThing t, double seconds, AnimFrame f)
        {
            AnnexThing thing = t;
            string night = Pal.Night ? "n" : "d";
            switch (t.Kind)
            {
                case AnnexKind.DriveThru:
                    items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("drivehouse" + night, delegate { return MakeDriveHouse(thing); }), delegate(Px q)
                    {
                        if (Pal.Night) { Iso qg = new Iso(q, g.Ox, g.Oy); LampGlow(q.G, qg.X(thing.CentreI, thing.J1), qg.Y(thing.CentreI, thing.J1, 18), 54, 70); LampGlow(q.G, qg.X(thing.I1, thing.CentreJ), qg.Y(thing.I1, thing.CentreJ, 16), 44, 60); }
                    }));
                    return true;
                case AnnexKind.DriveCanopy:
                    {
                        // see-through, so that the cars at the windows stay in sight
                        Sprite sp = AnnexSprite("drivecanopy" + night, delegate { return MakeDriveCanopy(thing); });
                        int x = g.X(t.I0, t.J0), y = g.Y(t.I0, t.J0, 0);
                        items.Add(Mk(ItemKind.Prop, new Box3(t.I0, t.I1, t.J0, t.J1, 22, t.Height), x - sp.Ax, y - sp.Ay, x - sp.Ax + sp.Bmp.Width, y - sp.Ay + sp.Bmp.Height, delegate(Px q)
                        {
                            Iso qg = new Iso(q, g.Ox, g.Oy);
                            Glaze(q.G, Pal.Night ? 0x7A3430 : 0xF08A60, Pal.Night ? 66 : 58, qg.Pt(thing.I0, thing.J0, 27), qg.Pt(thing.I1, thing.J0, 27), qg.Pt(thing.I1, thing.J1, 27), qg.Pt(thing.I0, thing.J1, 27));
                            Stamp(q, sp, x, y);
                        }));
                        return true;
                    }
                case AnnexKind.OrderBoard:
                    {
                        int lane = t.Seed;
                        bool ordering = DriveShow.AtBoard(lane, seconds) >= 0;
                        Sprite sp = AnnexSprite("driveboard" + night, delegate { return MakeOrderBoard(); });
                        int x = g.X(t.I0, t.J0), y = g.Y(t.I0, t.J0, 0);
                        items.Add(Standing(g, ItemKind.Prop, t, sp, delegate(Px q)
                        {
                            // the little lamp of the speaker: green while somebody orders
                            int lx = x + 6, ly = y - 24;
                            q.R(lx, ly, 3, 3, ordering ? (Math.Floor(seconds * 2) % 2 == 0 ? 0x60FF80 : 0x2AA850) : Pal.Shift(0x6A2A26));
                            if (ordering && Pal.Night) LampGlow(q.G, lx + 1, ly + 1, 12, 70);
                        }));
                        return true;
                    }
                case AnnexKind.DriveSign:
                    items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite("drivesign" + night + Loc.Lang, delegate { return MakeDriveSign(); }), delegate(Px q)
                    {
                        if (Pal.Night) { Iso qg = new Iso(q, g.Ox, g.Oy); LampGlow(q.G, qg.X(thing.CentreI, thing.CentreJ), qg.Y(thing.CentreI, thing.CentreJ, 84), 40, 90); }
                    }));
                    return true;
            }
            return false;
        }

        static void DriveCars(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            foreach (SiteCar c in DriveShow.Cars(seconds)) SiteCarItem(items, g, c, f);
        }

        // the lane lines, the arrows and the stop lines
        static void DriveMarks(Iso g, Px p)
        {
            int white = Pal.Shift(0xE8E8E0), yellow = Pal.Shift(0xE8B83A);
            foreach (double lane in new[] { DriveShow.LaneA, DriveShow.LaneB })
            {
                g.Top(lane - 1.15, 52.0, 0, 0.09, 6.2, white); g.Top(lane + 1.06, 52.0, 0, 0.09, 6.2, white);
                DriveArrow(g, lane, 52.6, false, white);
                g.Top(lane - 0.9, DriveShow.OrderJ + 0.85, 0, 1.8, 0.1, yellow);
            }
            g.Top(DriveShow.LaneB - 1.15, 60.0, 0, 0.09, 12.0, yellow); g.Top(DriveShow.LaneB + 1.06, 60.0, 0, 0.09, 12.0, yellow);
            g.Top(DriveShow.LaneB - 0.9, DriveShow.PayJ + 0.85, 0, 1.8, 0.1, white); g.Top(DriveShow.LaneB - 0.9, DriveShow.PickJ + 0.85, 0, 1.8, 0.1, white);
            for (double i = 28; i < 42; i += 6) DriveArrow(g, i, DriveShow.LoopJ, true, white);
            g.Top(DriveShow.StopI + 0.9, DriveShow.LoopJ - 0.9, 0, 0.14, 1.8, white);                    // stop before the road
            for (double i = 30; i < 44; i += 6) DriveArrowWest(g, i, DriveShow.EntryJ, white);
        }

        static void DriveArrow(Iso g, double i, double j, bool east, int rgb)
        {
            if (!east)
            {
                g.Top(i - 0.07, j, 0, 0.14, 0.9, rgb);
                g.Poly(rgb, new[] { g.Pt(i - 0.35, j + 0.9, 0), g.Pt(i + 0.35, j + 0.9, 0), g.Pt(i, j + 1.45, 0) });
            }
            else
            {
                g.Top(i, j - 0.07, 0, 0.9, 0.14, rgb);
                g.Poly(rgb, new[] { g.Pt(i + 0.9, j - 0.35, 0), g.Pt(i + 0.9, j + 0.35, 0), g.Pt(i + 1.45, j, 0) });
            }
        }

        static void DriveArrowWest(Iso g, double i, double j, int rgb)
        {
            g.Top(i, j - 0.07, 0, 0.9, 0.14, rgb);
            g.Poly(rgb, new[] { g.Pt(i, j - 0.35, 0), g.Pt(i, j + 0.35, 0), g.Pt(i - 0.55, j, 0) });
        }

        // ---------- the house ----------

        static Sprite MakeDriveHouse(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24, top = 44, face = d - 4, side = w - 4;
            Brand brand = Brands.Find("burgalo");
            RayScene s = new RayScene();
            RMat red = RMat.Of(Ramp.Red, 2), redDeep = RMat.Of(Ramp.Red, 1), cream = RMat.Of(Ramp.Cream, 3), yellow = RMat.Of(Ramp.Yellow, 2), plinth = RMat.Of(Ramp.Stone, 1), dark = RMat.Of(Ramp.Dark, 1), steel = RMat.Of(Ramp.Steel, 2);
            RMat lit = Pal.Night ? RMat.Lamp(Pal.WarmLight) : RMat.Glassy(0);
            s.Shadow(w / 2 + 8, d / 2 + 8, w / 2 + 6, d / 2 + 6);
            s.Box(plinth, 0, w - 2, 0, d - 2, 0, 3);
            s.Box(cream, 4, side, 4, face, 3, top - 12);
            s.Box(red, 4, side, 4, face, top - 12, top);
            s.Box(yellow, 3, side + 1, 3, face + 1, top - 13.6, top - 12);                                   // a yellow band round
            s.Box(redDeep, 2, side + 2, 2, face + 2, top, top + 3);                                          // the roof edge
            s.Box(RMat.Of(Ramp.Slate, 2), 8, side - 4, 8, face - 4, top + 3, top + 4);
            // a parapet round the flat roof, seams on it
            foreach (double v in new[] { 2.0, face - 3.0 }) s.Box(redDeep, 2, side + 2, v, v + 4, top + 3, top + 8);
            foreach (double u in new[] { 2.0, side - 2.0 }) s.Box(redDeep, u, u + 4, 2, face + 2, top + 3, top + 8);
            for (double u = 40; u < side - 20; u += 38) s.Box(RMat.Of(Ramp.Slate, 1), u, u + 1.2, 8, face - 24, top + 4, top + 4.4);
            // the front: a door in the middle, glass on both sides under a red awning
            double dm = (CommerceSheet.DriveDoor - t.I0) * 24;
            s.Box(redDeep, dm - 17, dm + 17, face - 0.4, face + 1.6, 3, top - 8);
            s.Box(dark, dm - 13, dm + 13, face + 0.4, face + 1.9, 3, top - 15);
            s.Box(lit, dm - 11, dm - 1, face + 1.2, face + 2.4, 5, top - 17); s.Box(lit, dm + 1, dm + 11, face + 1.2, face + 2.4, 5, top - 17);
            foreach (double[] span in new[] { new[] { 16.0, dm - 28 }, new[] { dm + 28, side - 14 } })
            {
                s.Box(dark, span[0] - 2, span[1] + 2, face - 0.4, face + 1.2, 8, 30);
                s.Box(lit, span[0], span[1], face + 0.4, face + 1.7, 10, 28);
                for (double u = span[0] + 20; u < span[1] - 8; u += 22) s.Box(steel, u, u + 1.4, face + 1.2, face + 2.1, 10, 28);
            }
            for (int k = 0; 8 + k * 12 < side - 8; k++)
            {
                double a = 8 + k * 12, b = Math.Min(side - 4, a + 12);
                RMat m = k % 2 == 0 ? red : cream;
                s.Hull(m, a, face + 0.5, 35, b, face + 0.5, 35, a, face + 11, 30, b, face + 11, 30, a, face + 0.5, 36.4, b, face + 0.5, 36.4);
            }
            // the two windows towards the lane, on the +i side: a frame that stands out, a shelf, a lamp over each (yellow to pay, green to pick up)
            double[] at = { (DriveShow.PayJ - t.J0) * 24, (DriveShow.PickJ - t.J0) * 24 };
            for (int k = 0; k < 2; k++)
            {
                double v = at[k];
                s.Box(redDeep, side - 0.4, side + 4, v - 17, v + 17, 6, 31);
                s.Box(dark, side + 3.4, side + 4.6, v - 13, v + 13, 11, 27);
                s.Box(lit, side + 4.0, side + 5.2, v - 11, v - 0.8, 13, 25); s.Box(lit, side + 4.0, side + 5.2, v + 0.8, v + 11, 13, 25);
                s.Box(steel, side + 3, side + 9, v - 15, v + 15, 9, 11);                                       // the shelf
                s.Box(RMat.Lamp(k == 0 ? 0xFFD040 : 0x50E070), side + 4.4, side + 5.6, v - 8, v + 8, 28, 30.4);
            }
            // a window at the far end of that side
            s.Box(dark, side - 0.6, side + 0.8, 24, 78, 10, 30); s.Box(lit, side + 0.2, side + 1.4, 26, 76, 12, 28);
            // on the roof: a yellow fin over the door that carries the name, machines behind
            string text = brand.Name.ToUpperInvariant();
            s.Box(yellow, dm - 52, dm + 52, face - 16, face - 12, top + 3, top + 26);
            s.Box(yellow, dm - 40, dm + 40, face - 16, face - 12, top + 26, top + 31);
            SignBoard(s, RMat.Of(Ramp.Red, 1), text, dm, face - 10, top + 20);
            s.Box(steel, 24, 74, 34, 80, top + 4, top + 20); s.Box(dark, 30, 68, 79, 81, top + 8, top + 16);                  // an air unit with its grille
            s.Box(steel, side - 78, side - 40, 70, 112, top + 4, top + 16); s.Frustum(dark, 'z', side - 59, 91, top + 16, 2, 13, 13, 12);   // another with a fan
            s.Frustum(dark, 'z', side - 34, 36, top + 4, 22, 5, 5, 8); s.Frustum(steel, 'z', side - 34, 36, top + 26, 3, 8, 8, 8);   // the flue of the kitchen
            foreach (double v in new[] { 110.0, 140.0 }) s.Box(RMat.Glassy(0), 40, 90, v, v + 18, top + 4, top + 8);          // two skylights
            Sprite sp = s.Render(true);
            SignText(sp, text, dm, face - 10, top + 20, brand.Accent);
            return sp;
        }

        // the roof over the windows: only its beams and the two posts are solid, the rest is glazed where it is drawn
        static Sprite MakeDriveCanopy(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat red = RMat.Of(Ramp.Red, 1), yellow = RMat.Of(Ramp.Yellow, 2), steel = RMat.Of(Ramp.Steel, 2);
            foreach (double v in new[] { 1.0, d - 4.0 }) { s.Box(steel, w - 6, w - 3, v + 0.5, v + 3.5, 0, 25); s.Box(red, 0, w, v, v + 3, 25, 28); }
            s.Box(red, w - 3, w, 0, d, 24, 29);
            s.Box(yellow, w - 0.2, w + 0.8, 0, d, 25, 27);
            s.Box(red, 0, w, d / 2 - 1, d / 2 + 1, 26, 28);
            return s.Render(true);
        }

        static Sprite MakeOrderBoard()
        {
            RayScene s = new RayScene();
            RMat steel = RMat.Of(Ramp.Steel, 2), dark = RMat.Of(Ramp.Dark, 1), red = RMat.Of(Ramp.Red, 2);
            RMat screen = Pal.Night ? RMat.Lamp(0x3A5080) : RMat.Of(Ramp.Slate, 1);
            s.Shadow(9, 18, 9, 16);
            s.Box(RMat.Of(Ramp.Stone, 1), 2, 15, 4, 30, 0, 2);
            s.Box(steel, 6, 9, 10, 13, 2, 12); s.Box(steel, 6, 9, 22, 25, 2, 12);
            s.Box(dark, 4, 11, 3, 32, 12, 30);
            s.Box(red, 3.4, 11.6, 2.4, 32.6, 30, 33);
            // what is on offer: rows of small coloured pictures and lines, no words
            for (int row = 0; row < 2; row++)
                for (int k = 0; k < 3; k++)
                {
                    double v = 5 + k * 9, z = 14 + row * 8;
                    s.Box(screen, 10.6, 11.6, v, v + 7.4, z, z + 6.6);
                    s.Box(RMat.Lamp(k == 0 ? 0xE8A040 : (k == 1 ? 0xD85040 : 0x70C060)), 11.4, 12.2, v + 1.4, v + 5.6, z + 2.4, z + 5.4);
                    s.Box(RMat.Lamp(0xF0F0E8), 11.4, 12.0, v + 1.2, v + 5.8, z + 0.8, z + 1.6);
                }
            s.Box(steel, 6, 11, 33, 36, 2, 22); s.Box(dark, 10.6, 11.8, 33.4, 35.6, 13, 20);                // the speaker on its own post
            return s.Render(true);
        }

        static Sprite MakeDriveSign()
        {
            Brand brand = Brands.Find("burgalo");
            RayScene s = new RayScene();
            s.Shadow(12, 12, 14, 14);
            s.Box(RMat.Of(Ramp.Stone, 1), 5, 19, 5, 19, 0, 6);
            s.Box(RMat.Of(Ramp.Steel, 2), 10, 14, 10, 14, 6, 74);
            string name = brand.Name.ToUpperInvariant(), way = Loc.T("DRIVE-THRU");
            SignBoard(s, RMat.Of(Ramp.Red, 2), name, 12, 21, 90);
            SignBoard(s, RMat.Of(Ramp.Dark, 1), way, 12, 21, 62);
            // a bun drawn from solids over the name: the mark of the house
            s.Sphere(RMat.Of(Ramp.Orange, 2), 12, 12, 95, 8.5);
            s.Box(RMat.Of(Ramp.Green, 2), 2.5, 21.5, 2.5, 21.5, 93, 95);
            s.Box(RMat.Of(Ramp.Brick, 1), 3.5, 20.5, 3.5, 20.5, 90.4, 93);
            Sprite sp = s.Render(true);
            SignText(sp, name, 12, 21, 90, brand.Accent);
            SignText(sp, way, 12, 21, 62, 0xF6F2E0);
            return sp;
        }
    }
}
