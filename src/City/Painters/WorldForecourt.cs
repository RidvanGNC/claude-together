// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The front of the airport: its flat wall (five looks, airport_wall1 to airport_wall5), the wire gates for vehicles in front of the hangars, the police barrier on the road to a
    // gate, the shelter of the bus stop and the buffer stop at the end of a tram track. A piece of the south wall has its middle at the origin, along i, its face towards +j (the city);
    // the same piece of the east wall lies along j with its face towards +i.
    static partial class WorldArt
    {
        const double WallHalf = (Airport.FaceJ - Airport.WallJ) * 12;          // half the thickness of the wall (pixels)
        const int WallTop = 27;

        static bool wallEast;                                                   // while a piece of the east wall is painted

        /// <summary>A pixel on the face of the wall: u along the wall (towards the right of the picture), z up, v the depth of the face.</summary>
        static void OnFace(Px p, Sprite sp, double u, double v, double z, int rgb)
        {
            double x = wallEast ? u + v : u - v, y = wallEast ? (v - u) * 0.5 - z : (u + v) * 0.5 - z;
            p.R(sp.Ax + (int)Math.Round(x), sp.Ay + (int)Math.Floor(y), 1, 1, rgb);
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
        static Sprite MakeAirportWall(int look, double halfLength, bool east)
        {
            RayScene s = new RayScene();
            if (east) s.Xf = delegate(double a, double d, double h) { return new[] { d, -a, h }; };
            wallEast = east;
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
            wallEast = false;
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

        // ---------- the police barrier and the buffer stop ----------

        /// <summary>
        /// A police checkpoint on a road to a gate (its origin is the middle of the road): a white and blue booth with a lamp beside it, and across the road a red and white barrier
        /// on a post. Variant 0 has the arm down, variant 1 raised.
        /// </summary>
        static Sprite MakeCheckpoint(int variant)
        {
            RayScene s = new RayScene();
            RMat white = RMat.Of(Ramp.White), blue = RMat.Of(Ramp.Blue, 1), steel = RMat.Of(Ramp.Steel), dark = RMat.Of(Ramp.Dark, 1), red = RMat.Of(Ramp.Red), glass = Pal.Night ? RMat.Lamp(Pal.WarmLightDeep) : RMat.Glassy(0);
            s.Shadow(-37, -1, 11, 11);
            s.Box(RMat.Of(Ramp.Concrete), -46, -28, -11, 9, 0, 2);                                  // the plinth of the booth
            s.Box(white, -44, -30, -9, 7, 2, 12); s.Box(blue, -44.2, -29.8, -9.2, 7.2, 12, 15);
            s.Box(white, -44, -30, -9, 7, 15, 18); s.Box(glass, -43, -31, 7, 7.6, 16, 25); s.Box(glass, -30, -29.4, -8, 6, 16, 25);
            foreach (double u in new[] { -44.0, -30.8 }) foreach (double v in new[] { -9.0, 6.2 }) s.Box(white, u, u + 0.8, v, v + 0.8, 18, 26);
            s.Box(white, -44, -30, -9, 7, 18, 25.4);
            s.Box(blue, -47, -27, -12, 10, 26, 29); s.Box(white, -47.2, -26.8, 9.6, 10.4, 26.4, 27.6);
            // on the roof, well inside its edges: a lamp at two corners, blue and red, with the police shield standing between them
            s.Box(dark, -43.5, -40.5, 3.5, 6.5, 29, 30); s.Sphere(RMat.Lamp(0x4A8CFF), -42, 5, 31, 1.8);
            s.Box(dark, -33.5, -30.5, -7.5, -4.5, 29, 30); s.Sphere(RMat.Lamp(0xFF5A4A), -32, -6, 31, 1.8);
            s.Box(dark, -37.6, -36.4, -1.6, -0.4, 29, 43);                                           // the post of the shield (it also makes the picture tall enough for it)
            // the barrier: a post with its motor, the arm across the road, a post that carries its end
            s.Box(dark, -27, -22, -3, 3, 0, 15); s.Box(RMat.Of(Ramp.Yellow), -27.2, -21.8, 2.6, 3.4, 5, 9);
            if (variant == 0)
            {
                for (double u = -24; u < 25; u += 7) { s.Box(red, u, Math.Min(25, u + 3.5), -1, 1, 12, 15); s.Box(white, Math.Min(25, u + 3.5), Math.Min(25, u + 7), -1, 1, 12, 15); }
                s.Box(dark, -31, -27, -2, 2, 10, 15);                                                // the counterweight
                s.Box(steel, 24.5, 27, -1.5, 1.5, 0, 11.6);
                foreach (double u in new[] { -8.0, 8.0 }) s.Sphere(RMat.Lamp(0xFF5A4A), u, 1.2, 13.5, 1.1);
            }
            else
            {
                for (int k = 0; k < 14; k++)
                {
                    double u = -24 + k * 0.9, z = 14 + k * 3.2;
                    s.Box(k % 2 == 0 ? red : white, u, u + 1.8, -1, 1, z, z + 3.4);
                }
                s.Box(steel, 24.5, 27, -1.5, 1.5, 0, 11.6);
            }
            Sprite sp = s.Render(true);
            PoliceBadge(sp, -37, -1, 29);
            return sp;
        }

        /// <summary>
        /// The sign of the police standing on a flat roof above the place (u, v) at the height z: a blue shield with a white rim and a gold star, facing the viewer, on a short post.
        /// It is 13 pixels wide, well inside a roof of 20.
        /// </summary>
        static void PoliceBadge(Sprite sp, double u, double v, double z)
        {
            string[] badge =
            {
                "ooooooooooooo", "owwwwwwwwwwwo", "owbbbbbbbbbwo", "owbbbbgbbbbwo", "owbbbgggbbbwo", "owgggggggggwo", "owbgggggggbwo", "owbbgggggbbwo",
                "owbbggbggbbwo", ".owgbbbbbgwo.", "..owbbbbbwo..", "...owbbbwo...", "....owwwo....", ".....ooo.....", ".....ooo....."
            };
            int cx = sp.Ax + (int)Math.Round(u - v), by = sp.Ay + (int)Math.Round((u + v) * 0.5 - z);
            using (Graphics gr = Graphics.FromImage(sp.Bmp))
            using (Px p = new Px(gr))
                for (int y = 0; y < badge.Length; y++)
                    for (int x = 0; x < badge[y].Length; x++)
                    {
                        char c = badge[y][x];
                        if (c == '.') continue;
                        int rgb = c == 'o' ? Pal.Shift(0x16204A) : (c == 'b' ? Pal.Shift(0x2A56C8) : (c == 'g' ? Pal.Shift(0xFFD24A) : Pal.Shift(0xF6F4EE)));
                        p.R(cx - badge[y].Length / 2 + x, by - badge.Length + 1 + y, 1, 1, rgb);
                    }
        }

        /// <summary>
        /// A buffer stop at the end of a track that runs along i (the tram comes from +i): two yellow steel wedges beside the rails, a beam across their heads with two round buffers,
        /// a red lamp on top.
        /// </summary>
        static void BufferStop(RayScene s)
        {
            RMat yellow = RMat.Of(Ramp.Yellow), side = RMat.Of(Ramp.Yellow, -1), dark = RMat.Of(Ramp.Dark, 1), steel = RMat.Of(Ramp.Steel);
            s.Shadow(-1, 0, 10, 8);
            foreach (double v in new[] { -5.6, 4.0 })
            {
                s.Hull(yellow, -10, v, 0, 5, v, 0, 5, v, 11, -10, v, 1.6, -10, v + 1.6, 0, 5, v + 1.6, 0, 5, v + 1.6, 11, -10, v + 1.6, 1.6);
                s.Box(dark, -8, -6.5, v - 0.2, v + 1.8, 0, 1.2); s.Box(dark, 1, 2.5, v - 0.2, v + 1.8, 0, 1.2);        // the clamps on the rail
            }
            s.Box(side, 3.5, 6.5, -7.5, 7.5, 7, 12);
            foreach (double v in new[] { -4.8, 4.8 }) { s.Frustum(steel, 'u', v, 9.5, 6.5, 2.2, 1.3, 1.3, 8); s.Frustum(dark, 'u', v, 9.5, 8.7, 1.2, 2.6, 2.6, 10); }
            s.Box(steel, 4.4, 5.6, -0.5, 0.5, 12, 15);
            s.Sphere(RMat.Lamp(0xFF4A3A), 5, 0, 16.4, 1.6);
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
