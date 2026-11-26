// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The front of the airport: its flat wall (five looks, airport_wall1 to airport_wall5), the wire gates for vehicles in front of the hangars, the main entrance for people and the
    // shelter of the bus stop. A piece of the wall has its middle at the origin, along i; its face looks towards +j (the city).
    static partial class WorldArt
    {
        const double WallHalf = (Airport.FaceJ - Airport.WallJ) * 12;          // half the thickness of the wall (pixels)
        const int WallTop = 27;

        /// <summary>A pixel on a face that looks towards +j: u along i, z up, v the depth of the face.</summary>
        static void OnFace(Px p, Sprite sp, double u, double v, double z, int rgb)
        {
            p.R(sp.Ax + (int)Math.Round(u - v), sp.Ay + (int)Math.Floor((u + v) * 0.5 - z), 1, 1, rgb);
        }

        /// <summary>The solid part of the wall between two places along it: a plinth, the flat face and a coping, with the posts of the wire fence on top.</summary>
        static void WallBody(RayScene s, double u0, double u1)
        {
            RMat wall = RMat.Of(Ramp.Concrete), plinth = RMat.Of(Ramp.Concrete, -1), cap = RMat.Of(Ramp.Stone), post = RMat.Of(Ramp.Steel, -1);
            double h = WallHalf;
            s.Box(plinth, u0, u1, -h - 0.4, h + 0.4, 0, 3);
            s.Box(wall, u0, u1, -h, h, 3, WallTop);
            s.Box(cap, u0, u1, -h - 0.9, h + 0.9, WallTop, WallTop + 1.8);
            for (double u = u0 + 4; u < u1 - 1; u += 16) s.Box(post, u - 0.5, u + 0.5, -0.5, 0.5, WallTop + 1.8, WallTop + 9);
        }

        /// <summary>The barbed wire along the top of the wall: three strands with a barb now and then.</summary>
        static void Wire(Px p, Sprite sp, double u0, double u1, double z0)
        {
            int steel = Pal.C(Ramp.Steel, 2), barb = Pal.C(Ramp.Steel, 3);
            foreach (double z in new[] { z0 + 2.5, z0 + 4.8, z0 + 7.0 })
                for (double u = u0; u < u1; u += 1)
                {
                    OnFace(p, sp, u, 0, z, steel);
                    if (((int)Math.Floor(u + z * 3) % 7 + 7) % 7 == 0) { OnFace(p, sp, u, 0, z + 1, barb); OnFace(p, sp, u, 0, z - 1, barb); }
                }
        }

        /// <summary>A piece of the wall two tiles long. look 0 and 1 are blank (a joint between panels; grooves and a stain), 2 to 4 carry graffiti.</summary>
        static Sprite MakeAirportWall(int look, double halfLength)
        {
            RayScene s = new RayScene();
            s.Shadow(0, WallHalf + 2, halfLength, 3);
            WallBody(s, -halfLength, halfLength);
            Sprite sp = s.Render(true);
            double v = WallHalf + 0.2;
            using (Graphics gr = Graphics.FromImage(sp.Bmp))
            using (Px p = new Px(gr))
            {
                int dark = Pal.C(Ramp.Concrete, 0), mid = Pal.C(Ramp.Concrete, 1), light = Pal.C(Ramp.Concrete, 3);
                if (look == 1)
                {
                    foreach (double z in new[] { 10.0, 19.0 })
                        for (double u = -halfLength + 1; u < halfLength - 1; u += 1) { OnFace(p, sp, u, v, z, mid); OnFace(p, sp, u, v, z - 1, light); }
                    for (double z = 4; z < 10; z += 1) { OnFace(p, sp, 7, v, z, mid); if (z < 7) OnFace(p, sp, 8, v, z, mid); }          // where the rain has run down
                }
                else
                {
                    for (double z = 4; z < WallTop - 1; z += 1) { OnFace(p, sp, 0, v, z, mid); OnFace(p, sp, 1, v, z, light); }                // the joint between two panels
                    foreach (double u in new[] { -halfLength + 4, -4.0, 5.0, halfLength - 4 })
                        if (Math.Abs(u) < halfLength) foreach (double z in new[] { 7.0, 22.0 }) OnFace(p, sp, u, v, z, dark);                  // the holes of the ties
                }
                Wire(p, sp, -halfLength, halfLength, WallTop);
                if (look == 2) { GraffitiWord(p, sp, v, "FLY!", -16, 19, 0xF25C9A, 0xF2A23C); Star(p, sp, v, 17, 18, 0xF2D640); Splash(p, sp, v, -20, 8, 0x4FC3E8); }
                else if (look == 3) { GraffitiWord(p, sp, v, "SKY", -13, 20, 0x62D7F2, 0x3A6BE0); Cloud(p, sp, v, 14, 10); Splash(p, sp, v, 16, 21, 0xF25C9A); }
                else if (look == 4) { Heart(p, sp, v, -14, 20, 0xE8433F); GraffitiWord(p, sp, v, "JET", -2, 16, 0xC6E84A, 0x2FA86A); ArrowTag(p, sp, v, -19, 7, 0xB58CF2); }
            }
            return sp;
        }

        /// <summary>Sprayed letters: twice the size of the small letters, a dark outline, two colours from top to bottom and a glint.</summary>
        static void GraffitiWord(Px p, Sprite sp, double v, string text, double u0, double zTop, int top, int bottom)
        {
            List<int[]> dots = new List<int[]>();
            PixelFont.Each(text, delegate(int tx, int ty)
            {
                for (int a = 0; a < 2; a++)
                    for (int b = 0; b < 2; b++) dots.Add(new[] { tx * 2 + a, ty * 2 + b });
            });
            int ink = Pal.Shift(0x16121C), white = Pal.Shift(0xF6F4EE);
            foreach (int[] d in dots)                                                       // the outline first, so that the colours lie over it
                for (int a = -1; a <= 1; a++)
                    for (int b = -1; b <= 1; b++) OnFace(p, sp, u0 + d[0] + a, v, zTop - d[1] - b - d[0] / 11, ink);
            foreach (int[] d in dots) OnFace(p, sp, u0 + d[0], v, zTop - d[1] - d[0] / 11, Pal.Shift(d[1] < 5 ? top : bottom));
            foreach (int[] d in dots) if (d[1] == 1 && d[0] % 4 == 1) OnFace(p, sp, u0 + d[0], v, zTop - d[1] - d[0] / 11, white);
        }

        static void Picture(Px p, Sprite sp, double v, double u0, double zTop, int rgb, params string[] rows)
        {
            for (int y = 0; y < rows.Length; y++)
                for (int x = 0; x < rows[y].Length; x++)
                {
                    char c = rows[y][x];
                    if (c == '.') continue;
                    OnFace(p, sp, u0 + x, v, zTop - y, c == '#' ? Pal.Shift(rgb) : (c == 'o' ? Pal.Shift(0x16121C) : Pal.Shift(0xF6F4EE)));
                }
        }

        static void Star(Px p, Sprite sp, double v, double u, double z, int rgb) { Picture(p, sp, v, u - 3, z + 3, rgb, "...o...", "..o#o..", "ooo#ooo", "o##*##o", ".o###o.", ".o#o#o.", ".oo.oo."); }

        static void Heart(Px p, Sprite sp, double v, double u, double z, int rgb) { Picture(p, sp, v, u - 4, z + 2, rgb, ".oo...oo.", "o##o.o##o", "o#*##o##o", "o#######o", ".o#####o.", "..o###o..", "...o#o...", "....o...."); }

        static void Cloud(Px p, Sprite sp, double v, double u, double z) { Picture(p, sp, v, u - 6, z + 3, 0xE8F4FA, "....ooo.....", "..oo###oo...", ".o#######oo.", "o##########o", "o##########o", ".oooooooooo."); }

        static void Splash(Px p, Sprite sp, double v, double u, double z, int rgb) { Picture(p, sp, v, u - 3, z + 2, rgb, ".#....#", "...##..", ".####..", "..###.#", "...#...", "#..#...", "...#..."); }

        static void ArrowTag(Px p, Sprite sp, double v, double u, double z, int rgb) { Picture(p, sp, v, u, z + 2, rgb, "........#....", "........##...", "############.", "#############", "........##...", "........#...."); }

        /// <summary>A gate for vehicles in the wall, shut: two concrete posts with red lamps, two leaves of wire netting in steel frames, signs, barbed wire above.</summary>
        static Sprite MakeAirportGate()
        {
            RayScene s = new RayScene();
            double half = Forecourt.GateWidth * 12, h = WallHalf;
            RMat post = RMat.Of(Ramp.Concrete, 1), cap = RMat.Of(Ramp.Stone), frame = RMat.Of(Ramp.Steel), red = RMat.Of(Ramp.Red), white = RMat.Of(Ramp.White), yellow = RMat.Of(Ramp.Yellow), ink = RMat.Of(Ramp.Dark, 0);
            s.Shadow(0, 3, half, 3);
            foreach (double side in new[] { -1.0, 1.0 })
            {
                double a = side < 0 ? -half : half - 7, b = a + 7;
                s.Box(post, a, b, -h - 0.8, h + 0.8, 0, 31);
                s.Box(cap, a - 0.6, b + 0.6, -h - 1.5, h + 1.5, 31, 33);
                s.Sphere(RMat.Lamp(0xFF5A4A), (a + b) / 2, h * 0.3, 35, 2);
            }
            foreach (double z in new[] { 2.0, 15.0, 25.0 }) s.Box(frame, -half + 7, half - 7, -0.7, 0.7, z, z + 1.6);          // the rails of the leaves
            foreach (double u in new[] { -half + 7, -2.4, 0.8, half - 8.6 }) s.Box(frame, u, u + 1.6, -0.8, 0.8, 1, 28);        // their stiles
            s.Box(red, -29, -13, 0.6, 1.4, 11, 22); s.Box(white, -27, -15, 1.4, 1.8, 15.5, 17.5);                                // no entry
            s.Hull(yellow, 13, 0.9, 11, 29, 0.9, 11, 21, 0.9, 23, 13, 1.6, 11, 29, 1.6, 11, 21, 1.6, 23);                         // a warning
            s.Box(ink, 20.4, 21.8, 1.6, 2.0, 15, 20); s.Box(ink, 20.4, 21.8, 1.6, 2.0, 12.4, 13.8);
            Sprite sp = s.Render(true);
            using (Graphics gr = Graphics.FromImage(sp.Bmp))
            using (Px p = new Px(gr))
            {
                int net = Pal.C(Ramp.Steel, 2);
                for (double u = -half + 9; u < half - 9; u += 1)
                {
                    if (Math.Abs(u) < 2.5 || (u > -30 && u < -12) || (u > 13 && u < 29)) continue;
                    for (int z = 4; z < 25; z++) { int k = (int)Math.Floor(u); if (((k + z) % 5 + 5) % 5 == 0 || ((k - z) % 5 + 5) % 5 == 0) OnFace(p, sp, u, 0, z, net); }
                }
                Wire(p, sp, -half + 7, half - 7, 26);
            }
            return sp;
        }

        // ---------- the main entrance ----------

        // Its measures (pixels from the origin of a wall piece in the same place: u along i, v towards the city, z up). The hall stands out of the wall; in front of it the flat
        // canopy over the way in reaches far forward and rests on two iron columns at its end.
        const double HallHalf = 60, HallFront = 34, HallTop = 70;
        const double CanopyHalf = 72, CanopyEnd = 62, CanopyZ = 43, CanopyTop = 46.5;            // high enough that the doors are seen under it
        const double ColumnU = 66, ColumnV = 58;

        /// <summary>
        /// The hall of the main entrance: a tall front of dark glass in a steel grid standing out of the wall, doors in the middle, a flat roof that overhangs it, the wall running on at
        /// both sides. The canopy and its columns are pictures of their own (people walk between them and the doors).
        /// </summary>
        static Sprite MakeAirportEntrance()
        {
            RayScene s = new RayScene();
            double half = (Forecourt.EntranceI1 - Forecourt.EntranceI0) * 12, h = WallHalf, f = HallFront;
            RMat frame = RMat.Of(Ramp.Steel, 1), body = RMat.Of(Ramp.Steel, -1), roof = RMat.Of(Ramp.Stone, -1), edge = RMat.Of(Ramp.White), mat = RMat.Of(Ramp.Stone, 1);
            bool night = Pal.Night;
            RMat low = night ? RMat.Lamp(Pal.WarmLightDeep) : RMat.Glassy(-1), high = night ? RMat.Lamp(Pal.Shift(0xC89048)) : RMat.Glassy(0), door = night ? RMat.Lamp(Pal.WarmLight) : RMat.Glassy(1);
            s.Shadow(0, f + 14, CanopyHalf, 20);                                                  // the shade under the canopy
            WallBody(s, -half, -HallHalf); WallBody(s, HallHalf, half);
            s.Box(body, -HallHalf, HallHalf, -h, f, 0, HallTop);
            s.Box(mat, -34, 34, f, f + 18, 0, 1.0);                                               // the stone floor before the doors
            // the front: panes in a grid, two floors
            for (double u = -HallHalf + 2; u < HallHalf - 2; u += 11.6)
            {
                s.Box(high, u, u + 10.4, f, f + 0.6, 49, 57.4); s.Box(high, u, u + 10.4, f, f + 0.6, 58.6, 68);
                if (u + 10.4 < -23 || u > 23) { s.Box(low, u, u + 10.4, f, f + 0.6, 3, 19.4); s.Box(low, u, u + 10.4, f, f + 0.6, 20.6, 38); }
                else s.Box(low, u, u + 10.4, f, f + 0.6, 33, 38);
            }
            for (double u = -HallHalf; u <= HallHalf; u += 11.6) s.Box(frame, u + 0.4, u + 1.6, f, f + 1.2, Math.Abs(u + 1) < 23 ? 31 : 0, HallTop);
            s.Box(frame, -HallHalf, HallHalf, f, f + 1.2, 39, 48);                                 // the band behind the canopy
            // the side that one sees: the same glass, in the same grid
            for (double v = 1; v < f - 5; v += 11)
            {
                s.Box(low, HallHalf, HallHalf + 0.6, v, v + 9.6, 3, 19.4); s.Box(low, HallHalf, HallHalf + 0.6, v, v + 9.6, 20.6, 38);
                s.Box(high, HallHalf, HallHalf + 0.6, v, v + 9.6, 49, 57.4); s.Box(high, HallHalf, HallHalf + 0.6, v, v + 9.6, 58.6, 68);
            }
            for (double v = 0; v < f; v += 11) s.Box(frame, HallHalf, HallHalf + 1.2, v - 0.2, v + 1.0, 0, HallTop);
            s.Box(frame, HallHalf, HallHalf + 1.2, -h, f, 39, 48);
            // three doors in steel frames
            s.Box(frame, -22, 22, f, f + 1.4, 0, 31);
            foreach (double u in new[] { -14.0, 0.0, 14.0 })
            {
                s.Box(door, u - 6, u + 6, f + 1.4, f + 2.0, 1, 28); s.Box(frame, u - 0.6, u + 0.6, f + 2.0, f + 2.6, 1, 28);
                s.Box(RMat.Of(Ramp.Yellow), u - 3, u - 1.6, f + 2.0, f + 2.8, 11, 16); s.Box(RMat.Of(Ramp.Yellow), u + 1.6, u + 3, f + 2.0, f + 2.8, 11, 16);     // the handles
            }
            // the roof: a flat slab that overhangs the glass, a pale line along its edge
            s.Box(roof, -HallHalf - 7, HallHalf + 7, -h - 3, f + 7, HallTop, HallTop + 3.6);
            s.Box(edge, -HallHalf - 7.4, HallHalf + 7.4, f + 6.4, f + 7.4, HallTop + 2.4, HallTop + 3.6);
            s.Box(frame, -34, -16, 2, 14, HallTop + 3.6, HallTop + 7.6); s.Box(frame, 18, 34, 4, 12, HallTop + 3.6, HallTop + 6.4);          // things on the roof
            Sprite sp = s.Render(true);
            using (Graphics gr = Graphics.FromImage(sp.Bmp))
            using (Px p = new Px(gr)) { Wire(p, sp, -half, -HallHalf - 6, WallTop); Wire(p, sp, HallHalf + 6, half, WallTop); }
            return sp;
        }

        /// <summary>The flat canopy over the way in: a wide thin roof with a blue edge, lamps under it and the name of the airport standing on its front.</summary>
        static Sprite MakeEntranceCanopy()
        {
            RayScene s = new RayScene();
            bool night = Pal.Night;
            RMat top = RMat.Of(Ramp.White, -1), blue = RMat.Of(Ramp.Blue, 1), steel = RMat.Of(Ramp.Steel), board = RMat.Of(Ramp.Blue, -1), edge = RMat.Of(Ramp.White);
            s.Box(top, -CanopyHalf, CanopyHalf, HallFront + 0.8, CanopyEnd, CanopyZ + 1.2, CanopyTop);
            s.Box(steel, -CanopyHalf + 2, CanopyHalf - 2, HallFront + 0.8, CanopyEnd - 1, CanopyZ, CanopyZ + 1.2);
            s.Box(blue, -CanopyHalf - 0.6, CanopyHalf + 0.6, CanopyEnd, CanopyEnd + 1.2, CanopyZ - 0.6, CanopyTop + 0.6);            // the front edge
            s.Box(blue, CanopyHalf, CanopyHalf + 1.2, HallFront + 0.8, CanopyEnd + 1.2, CanopyZ - 0.6, CanopyTop + 0.6);            // the end edge
            for (double u = -CanopyHalf + 18; u < CanopyHalf - 12; u += 18) s.Box(steel, u - 0.4, u + 0.4, HallFront + 0.8, CanopyEnd, CanopyTop, CanopyTop + 0.5);   // the seams
            foreach (double u in new[] { -44.0, -15.0, 15.0, 44.0 }) s.Sphere(RMat.Lamp(night ? Pal.WarmLight : 0xF4EEDC), u, CanopyEnd - 5, CanopyZ - 0.4, 1.5);
            string name = Loc.T("AIRPORT");
            int w = PixelFont.Width(name) * 2;
            double hw = w / 2.0 + 5;
            s.Box(board, -hw, hw, CanopyEnd - 3, CanopyEnd - 1, CanopyTop, CanopyTop + 11);
            s.Box(edge, -hw, hw, CanopyEnd - 3, CanopyEnd - 1, CanopyTop + 11, CanopyTop + 12);
            Sprite sp = s.Render(true);
            FaceText(sp, name, -w / 2.0, CanopyEnd - 0.8, CanopyTop + 8, night ? Pal.NeonWhite : Pal.Shift(0xF6F4EE), 2, false);
            return sp;
        }

        /// <summary>One of the two iron columns that carry the end of the canopy: a base plate, the round post and its head. Its origin is the foot of the column.</summary>
        static Sprite MakeEntranceColumn()
        {
            RayScene s = new RayScene();
            RMat iron = RMat.Of(Ramp.Dark, 1), plate = RMat.Of(Ramp.Steel, -1);
            s.Shadow(0, 0, 4, 3.5);
            s.Box(plate, -3, 3, -3, 3, 0, 1.6);
            s.Frustum(iron, 'z', 0, 0, 1.6, CanopyZ - 3.6, 1.9, 1.9, 8);
            s.Frustum(plate, 'z', 0, 0, 5, 1.4, 2.5, 2.5, 8);
            s.Box(plate, -3.2, 3.2, -3.2, 3.2, CanopyZ - 2, CanopyZ - 0.6);
            return s.Render(true);
        }

        /// <summary>The whole entrance in one picture (the hall, the canopy and its columns), for the asset manager.</summary>
        static Bitmap EntrancePicture()
        {
            Sprite hall = MakeAirportEntrance(), canopy = MakeEntranceCanopy(), column = MakeEntranceColumn();
            List<Sprite> parts = new List<Sprite> { hall, canopy };
            List<Point> at = new List<Point> { new Point(-hall.Ax, -hall.Ay), new Point(-canopy.Ax, -canopy.Ay) };
            foreach (double u in new[] { -ColumnU, ColumnU })                                   // in front of the canopy's shade, under its edge
            {
                parts.Insert(parts.Count - 1, column);
                at.Insert(at.Count - 1, new Point((int)Math.Round(u - ColumnV) - column.Ax, (int)Math.Round((u + ColumnV) * 0.5) - column.Ay));
            }
            int x0 = int.MaxValue, y0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue;
            for (int k = 0; k < parts.Count; k++) { x0 = Math.Min(x0, at[k].X); y0 = Math.Min(y0, at[k].Y); x1 = Math.Max(x1, at[k].X + parts[k].Bmp.Width); y1 = Math.Max(y1, at[k].Y + parts[k].Bmp.Height); }
            Bitmap bmp = new Bitmap(x1 - x0, y1 - y0, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp)) for (int k = 0; k < parts.Count; k++) g.DrawImageUnscaled(parts[k].Bmp, at[k].X - x0, at[k].Y - y0);
            hall.Free(); canopy.Free(); column.Free();
            return bmp;
        }

        /// <summary>The canopy and the columns of the entrance, things of their own beside the hall: the canopy lies above the people, the columns stand among them.</summary>
        static void AddEntranceParts(List<Item> items, Iso g, CityProp pr)
        {
            int ox = g.X(pr.I, pr.J), oy = g.Y(pr.I, pr.J, 0);
            Sprite canopy = GetSprite("entcanopy", MakeEntranceCanopy), column = GetSprite("entcolumn", MakeEntranceColumn);
            double t = Iso.HW;
            if (canopy != null)
            {
                int x = ox - canopy.Ax, y = oy - canopy.Ay;
                items.Add(Mk(ItemKind.Prop, new Box3(pr.I - (CanopyHalf + 1) / t, pr.I + (CanopyHalf + 1) / t, pr.J + (HallFront + 0.8) / t, pr.J + (CanopyEnd + 1.2) / t, CanopyZ - 0.6, CanopyTop + 12),
                    x, y, x + canopy.Bmp.Width, y + canopy.Bmp.Height, delegate(Px p) { p.G.DrawImageUnscaled(canopy.Bmp, x, y); }));
            }
            if (column != null)
                foreach (double u in new[] { -ColumnU, ColumnU })
                {
                    double ci = pr.I + u / t, cj = pr.J + ColumnV / t;
                    int x = g.X(ci, cj) - column.Ax, y = g.Y(ci, cj, 0) - column.Ay;
                    items.Add(Mk(ItemKind.Prop, Box3.Around(ci, cj, 0.12, 0.12, 0, CanopyZ - 0.7), x, y, x + column.Bmp.Width, y + column.Bmp.Height, delegate(Px p) { p.G.DrawImageUnscaled(column.Bmp, x, y); }));
                }
        }

        /// <summary>The shelter of the bus stop: a glass back, a blue roof on posts, a bench, and a post with the sign of the stop.</summary>
        static void BusShelter(RayScene s)
        {
            RMat post = RMat.Of(Ramp.Steel), glass = RMat.Glassy(0), blue = RMat.Of(Ramp.Blue, 1), wood = RMat.Of(Ramp.Wood), white = RMat.Of(Ramp.White), yellow = RMat.Of(Ramp.Yellow);
            s.Shadow(0, 0, 28, 8);
            foreach (double u in new[] { -24.0, 18.0 }) foreach (double v in new[] { -6.5, 3.5 }) s.Box(post, u - 0.6, u + 0.6, v - 0.6, v + 0.6, 0, 23);
            s.Box(glass, -23, 17, -6.9, -6.1, 5, 20);
            s.Box(blue, -26, 20, -8, 5.5, 23, 25.5); s.Box(white, -26.3, 20.3, 5.2, 5.9, 22.8, 24);
            s.Box(wood, -18, 10, -5.6, -2.6, 5, 7); s.Box(wood, -18, 10, -6, -5.2, 7, 12);
            foreach (double u in new[] { -16.0, 8.0 }) s.Box(post, u - 0.5, u + 0.5, -4.6, -3.4, 0, 5);
            s.Frustum(post, 'z', 26, 3, 0, 28, 0.7, 0.6, 5);
            s.Box(yellow, 22, 30, 2.4, 3.4, 27, 35); s.Box(blue, 23, 29, 3.4, 3.8, 29, 33.4);
            s.Box(white, 24, 28, 3.8, 4.2, 30.4, 32.6);
        }
    }
}
