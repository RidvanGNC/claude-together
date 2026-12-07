// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace ClaudeTogether
{
    // The walls of flats: the two far walls (a finish for each room along them, HomeRoom.Wall), the low walls between rooms, the near walls and the way in.
    // Everything is painted pixel by pixel: along a wall the column counts the pixels from left to right on the screen, z the pixels above the floor.
    static partial class WorldArt
    {
        // ---------- the finishes ----------

        enum WallLook { Paint, Pinstripe, Stripe, Damask, Floral, Scallop, Diamonds, Balloons, Dots, Weave, Brick, Wainscot, Beadboard, Slats, Stone, Subway, SquareTile, Mosaic, Cini, Marble }

        sealed class WallFinish
        {
            public WallLook Look;
            public int Base, Motif, Third;                 // the colours of the covering (of its foot, when it has one)
            public int Upper, UpperMotif;                  // above the foot
            public WallLook UpperLook;                     // Paint, Pinstripe or Dots above a foot
            public int Foot;                               // how high a tiled or panelled foot reaches; 0 when the covering goes all the way up
            public int Rail;                               // the moulding on top of the foot
            public int Skirt;                              // the skirting board

            /// <summary>The colour at column c and height z of a wall that is <paramref name="top"/> pixels high under its cornice or cap and steps by s (see Upright).</summary>
            public int At(int c, int z, int top, int s)
            {
                if (Foot <= 0) return Pattern(Look, c, z, top, s, Base, Motif, Third);
                int foot = Math.Min(Foot, top);
                if (z < foot) return Pattern(Look, c, z, foot, s, Base, Motif, Third);
                if (z == foot) return Pal.Shade(Rail, 0.25);
                if (z == foot + 1) return Pal.Light(Rail, 0.25);
                if (z == foot + 2) return Pal.Shade(Upper, 0.12);
                return Pattern(UpperLook, c, z, top, s, Upper, UpperMotif, UpperMotif);
            }
        }

        static int WallHash(int a, int b)
        {
            unchecked
            {
                int h = a * 374761393 + b * 668265263;
                h = (h ^ (h >> 13)) * 1274126177;
                return (h ^ (h >> 16)) & 0x7FFFFFFF;
            }
        }

        // Ornaments of the wallpapers, the top row first, one character a pixel. They hang upright on the slanting wall (see Upright), so each reads the
        // same from both sides on the screen. '#' the first colour, 'o' the third, 'y' a yellow centre, 'g' the third (leaves).
        static readonly string[] DamaskArt =
        {
            ".....#.....",
            "....###....",
            "....#o#....",
            ".....#.....",
            ".#..###..#.",
            "###.#o#.###",
            "##.##o##.##",
            "##..#o#..##",
            ".##.###.##.",
            "..#######..",
            "....ooo....",
            "..#######..",
            ".##.###.##.",
            ".#...#...#.",
            ".....#....."
        };

        static readonly string[] FlowerArt =
        {
            "...###...",
            ".#.###.#.",
            "####.####",
            ".##yyy##.",
            "###yyy###",
            ".##yyy##.",
            "####.####",
            ".#.###.#.",
            "...###...",
            "....g....",
            ".gg.g.gg.",
            "..ggggg..",
            "....g...."
        };

        static readonly string[] BalloonArt =
        {
            "..###..",
            ".#####.",
            "#o#####",
            "#o#####",
            "#######",
            "#######",
            ".#####.",
            "..###..",
            "...#..."
        };

        // Where a pixel of a slanting wall lies from the middle of an ornament that hangs upright there: x to the right, y up, as seen on the screen.
        // Ornaments stand in columns `apart` pixels wide, every second one at the height zB instead of zA. s is +1 where the wall steps down to the
        // right (one pixel every two columns), -1 where it steps up.
        static void Upright(int c, int z, int s, int apart, int zA, int zB, out int x, out int y, out int column)
        {
            column = c / apart;
            int mid = column * apart + apart / 2;
            x = c - mid;
            y = z - (column % 2 == 0 ? zA : zB) - s * (c / 2 - mid / 2);
        }

        static char ArtAt(string[] art, int x, int y)                  // x from the middle, y from the middle upwards
        {
            int cx = x + art[0].Length / 2, cy = art.Length / 2 - y;
            return cy < 0 || cy >= art.Length || cx < 0 || cx >= art[0].Length ? '.' : art[cy][cx];
        }

        // The veins of marble, in screen terms (x the column, y the height on the screen): vein k wanders aslant, `apart` columns from the next.
        static int VeinColumn(int k, int y, int apart, double slope, int salt)
        {
            int p = y / 6, a = WallHash(k + salt, p) % 7 - 3, b = WallHash(k + salt, p + 1) % 7 - 3;
            return (int)Math.Floor(k * apart + y * slope + a + (b - a) * (y % 6) / 6.0);
        }

        // 0 where no vein runs (or it has broken off), else 1 to 3, how strong it is there. A vein covers the columns from where it is in this
        // row to just before where it is in the next one, so the line holds.
        static int VeinHit(int x, int y, int apart, double slope, int salt)
        {
            int near = (int)Math.Floor((x - y * slope) / apart);
            for (int k = near - 1; k <= near + 1; k++)
            {
                int here = VeinColumn(k, y, apart, slope, salt), next = VeinColumn(k, y + 1, apart, slope, salt);
                if (next > here ? x >= here && x < next : (next < here ? x <= here && x > next : x == here)) return WallHash(k + salt, y / 9 + 77) % 4;
            }
            return 0;
        }

        static int Pattern(WallLook look, int c, int z, int top, int s, int b, int m, int t)
        {
            if (c < 0) c = 0;
            // a low wall is too low for an ornament: only a small sprig repeats on it
            if (top < 20 && (look == WallLook.Damask || look == WallLook.Floral || look == WallLook.Scallop || look == WallLook.Balloons))
                return (c % 12 >= 5 && c % 12 < 7 && z >= 4 && z <= 7) || (c % 12 >= 3 && c % 12 < 9 && (z == 5 || z == 6)) ? Outdoor.Mix(b, m, 0.8) : b;
            switch (look)
            {
                case WallLook.Pinstripe:
                    return c % 8 < 2 ? m : (c % 8 == 4 ? Outdoor.Mix(b, m, 0.35) : b);
                case WallLook.Stripe:
                    {
                        int k = c % 16;
                        return k < 7 ? m : (k == 9 || k == 14 ? t : b);
                    }
                case WallLook.Damask:
                    {
                        // one even row of palmettes, each in its pointed frame, and between two frames a small lozenge above and below
                        int x, y, column;
                        Upright(c, z, s, 24, 24, 24, out x, out y, out column);
                        int ax = Math.Abs(x), far = Math.Abs(y);
                        char k = ArtAt(DamaskArt, x, y);
                        if (k != '.') return k == 'o' ? t : m;
                        if (far <= 12)
                        {
                            int here = (int)Math.Round(9.4 * Math.Cos(Math.PI * far / 24)), next = far == 12 ? 0 : (int)Math.Round(9.4 * Math.Cos(Math.PI * (far + 1) / 24)) + 1;
                            if (ax <= here && ax >= Math.Min(here, next)) return Outdoor.Mix(b, m, 0.8);          // the frame, closed where it steps
                        }
                        int bx, by, between;
                        Upright(c + 12, z, s, 24, 0, 0, out bx, out by, out between);
                        by -= by >= 24 ? 36 : 12;
                        int d = Math.Abs(bx) + Math.Abs(by);
                        if (d == 3) return Outdoor.Mix(b, m, 0.8);
                        return d == 0 ? t : b;
                    }
                case WallLook.Floral:
                    {
                        // blossoms with their leaves, high and low in turn, two whole ones in each column (none cut by the cornice or the skirting)
                        int x, y, column;
                        Upright(c, z, s, 18, 0, 0, out x, out y, out column);
                        int low = column % 2 == 0 ? 18 : 9, high = column % 2 == 0 ? 38 : 29;
                        y -= y >= (low + high) / 2 ? high : low;
                        char k = ArtAt(FlowerArt, x, y);
                        if (k == '#') return m;
                        if (k == 'g') return t;
                        return k == 'y' ? Outdoor.Mix(C(Ramp.Yellow, 2), b, 0.1) : b;
                    }
                case WallLook.Scallop:
                    {
                        // open hand fans, high and low in turn: an arched leaf with ribs, on bare sticks that meet in a rivet
                        int x, y, column;
                        Upright(c, z, s, 28, 0, 0, out x, out y, out column);
                        y -= column % 2 == 0 ? (y >= 21 ? 25 : 5) : (y >= 29 ? 33 : 16);
                        if (Math.Abs(x) <= 1 && y >= -1 && y <= 0) return t;                                  // the rivet
                        double d = Math.Sqrt(x * x + y * y), turn = Math.Atan2(Math.Abs(x), y) * 180 / Math.PI;  // from straight up
                        if (y < 0 || d > 12.4 || turn > 80) return b;
                        if (d > 11.2 || (d > 5.6 && turn > 74)) return t;                                    // the rim and the two guards
                        if (d > 6.6)
                        {
                            double rib = Math.Min(Math.Abs(turn - 25), Math.Min(turn, Math.Abs(turn - 50)));
                            return d * Math.Sin(rib * Math.PI / 180) < 0.55 ? Outdoor.Mix(m, t, 0.7) : m;
                        }
                        if (d > 5.6) return t;                                                                // where the leaf is fixed
                        double stick = Math.Min(turn, Math.Min(Math.Abs(turn - 40), Math.Abs(turn - 76)));
                        return d * Math.Sin(stick * Math.PI / 180) < 0.6 ? t : b;
                    }
                case WallLook.Diamonds:
                    {
                        // tall harlequin diamonds with a stud where four of them meet
                        int x = c % 12 - 6, y = z % 18 - 9, d = Math.Abs(x) * 3 + Math.Abs(y) * 2;
                        if (d <= 3) return t;
                        if (d < 17) return m;
                        if (d <= 19) return Outdoor.Mix(b, t, 0.5);
                        return Math.Abs(x) >= 5 && Math.Abs(y) >= 8 ? t : b;
                    }
                case WallLook.Balloons:
                    {
                        int x, y, column;
                        Upright(c, z, s, 18, 31, 20, out x, out y, out column);
                        char k = ArtAt(BalloonArt, x, y);
                        if (k != '.')
                        {
                            int h = WallHash(column, 5) % 3, body = h == 0 ? m : (h == 1 ? t : Outdoor.Mix(m, t, 0.5));
                            return k == 'o' ? Pal.Light(body, 0.45) : (y == -4 ? Pal.Shade(body, 0.2) : body);
                        }
                        return y <= -5 && y >= -12 && x == (y >= -8 ? 0 : 1) ? Pal.Shade(b, 0.28) : b;     // the string
                    }
                case WallLook.Dots:
                    {
                        // round dots, high and low in turn; they too hang upright, so they stay round on the slanting wall
                        int x, y, column;
                        Upright(c, z, s, 10, 0, 5, out x, out y, out column);
                        y = ((y % 10) + 10) % 10;
                        // the height on the wall of the middle of this dot, the same for all its pixels: a dot is whole or not there at all
                        int whole = z - y + 4 - s * (c / 2 - (column * 10 + 5) / 2);
                        if (x < -2 || x > 1 || y < 3 || y > 6 || whole < 5 || whole > top - 4) return b;
                        return (x == -2 || x == 1) && (y == 3 || y == 6) ? b : m;
                    }
                case WallLook.Weave:
                    {
                        // basket weave: squares of strands lying across and standing up, in turn; quiet, so that a room does not buzz
                        bool across = (c / 8 + z / 8) % 2 == 0;
                        int along = across ? c % 8 : z % 8, over = (across ? z : c) % 4;
                        int gap = Outdoor.Mix(b, m, 0.5);
                        if (over == 0) return gap;                                      // the gap between two strands
                        int face = over == 2 ? Outdoor.Mix(b, t, 0.42) : b;
                        return along == 0 || along == 7 ? Outdoor.Mix(face, gap, 0.6) : face;      // it dips under at both ends
                    }
                case WallLook.Brick:
                    {
                        int row = z / 5, off = (row % 2) * 6, k = (c + off) / 12, x = (c + off) % 12, y = z % 5;
                        if (y == 0 || x == 0) return Outdoor.Mix(b, m, 0.7);
                        int h = WallHash(k, row) % 7;
                        int face = h == 0 ? Outdoor.Mix(b, t, 0.4) : (h == 1 ? Pal.Shade(b, 0.06) : (h == 2 ? Pal.Light(b, 0.04) : b));
                        return y == 4 ? Pal.Light(face, 0.07) : face;
                    }
                case WallLook.Wainscot:
                    {
                        if (z < 5 || z > top - 3) return b;
                        int x = c % 18;
                        if (x < 3 || x > 15) return b;
                        if (x == 3 || z == top - 3) return Pal.Shade(b, 0.3);          // the sunk edge above and left
                        if (x == 15 || z == 5) return Pal.Light(b, 0.28);
                        if (x == 5 || z == top - 5) return Pal.Light(m, 0.18);          // the raised field
                        if (x == 13 || z == 7) return Pal.Shade(m, 0.2);
                        return m;
                    }
                case WallLook.Beadboard:
                    {
                        int x = c % 5;
                        if (z == top - 1) return Pal.Shade(b, 0.18);
                        return x == 0 ? m : (x == 1 ? t : b);
                    }
                case WallLook.Slats:
                    {
                        int k = c / 6, x = c % 6;
                        if (x == 5) return Outdoor.Mix(b, t, 0.6);                      // the shadow gap
                        int face = WallHash(k, 3) % 3 == 0 ? Outdoor.Mix(b, m, 0.6) : b;
                        if (x == 0) return Pal.Light(face, 0.09);
                        if (x == 4) return Pal.Shade(face, 0.09);
                        return WallHash(k, z / 3) % 7 == 0 && x == 2 ? Pal.Shade(face, 0.08) : face;
                    }
                case WallLook.Stone:
                    {
                        int row = z / 8, off = WallHash(row, 5) % 17, k = (c + off) / 17, x = (c + off) % 17, y = z % 8;
                        int cut = 5 + WallHash(k, row) % 9;                              // each length of two stones of a different size
                        if (y == 0 || x == 0 || x == cut) return Outdoor.Mix(b, m, 0.4);
                        int h = WallHash(k * 2 + (x > cut ? 1 : 0), row) % 4;
                        int face = h == 0 ? Outdoor.Mix(b, t, 0.5) : (h == 1 ? Pal.Shade(b, 0.04) : b);
                        return y == 7 || x == 1 || x == cut + 1 ? Pal.Light(face, 0.07) : face;
                    }
                case WallLook.Subway:
                    {
                        int row = z / 5, off = (row % 2) * 6, k = (c + off) / 12, x = (c + off) % 12, y = z % 5;
                        if (y == 0 || x == 0) return m;
                        int face = WallHash(k, row) % 7 == 0 ? Outdoor.Mix(b, t, 0.45) : b;
                        if ((y == 4 && x < 5) || (y == 3 && x == 1)) return Pal.Light(face, 0.35);
                        if (y == 1) return Pal.Shade(face, 0.07);
                        return face;
                    }
                case WallLook.SquareTile:
                    {
                        int x = c % 9, y = z % 8;
                        if (z >= 24 && z < 31)                                           // a border of small diamonds
                        {
                            if (z == 24 || z == 30) return t;
                            int dx = Math.Abs(c % 8 - 4), dy = Math.Abs(z - 27);
                            return dx / 2 + dy <= 2 ? t : b;
                        }
                        if (x == 0 || y == 0) return Outdoor.Mix(b, m, 0.7);
                        if ((y == 7 && x > 0 && x < 4) || (x == 1 && y > 4)) return Pal.Light(b, 0.4);
                        return WallHash(c / 9, z / 8) % 5 == 0 ? Pal.Shade(b, 0.05) : b;
                    }
                case WallLook.Mosaic:
                    {
                        int x = c % 5, y = z % 4;
                        if (x == 0 || y == 0) return Pal.Light(b, 0.28);
                        int h = WallHash(c / 5, z / 4) % 9;
                        return h == 0 ? Outdoor.Mix(b, t, 0.5) : (h < 3 ? Outdoor.Mix(b, m, 0.45) : b);
                    }
                case WallLook.Cini:
                    {
                        // glazed tiles: joints that run with the wall, in each tile an upright rosette (see Upright), small squares at the corners
                        int x = c % 12, y = z % 11;
                        if (x == 0 || y == 0) return Pal.Shade(b, 0.09);
                        if (top < 20) return (x == 5 || x == 6) && (y == 4 || y == 5) ? Outdoor.Mix(b, t, 0.75) : b;      // low: a small square
                        int ux = x - 6, uy = y - 5 - s * (c / 2 - (c - ux) / 2);
                        int d = Math.Abs(ux) + Math.Abs(uy);
                        if (d <= 1) return Outdoor.Mix(b, t, 0.75);
                        if (d == 3) return Outdoor.Mix(b, m, 0.6);
                        return (x <= 1 || x == 11) && (y == 1 || y == 10) ? Outdoor.Mix(b, m, 0.4) : b;
                    }
                case WallLook.Marble:
                    {
                        if (c % 32 == 0 || z % 23 == 0) return Pal.Shade(b, 0.08);        // the joints of the slabs
                        int tone = WallHash((c + z) / 6, (z * 2 - c + 400) / 8) % 6 == 0 ? Outdoor.Mix(b, m, 0.05) : b;       // faint clouds
                        // thin pale veins that grow stronger and weaker and break off, and between them a few fainter warm ones
                        int up = z - s * (c / 2) + 4000;
                        int vein = VeinHit(c, up, 31, 0.8, 5011);
                        if (vein > 0) return Outdoor.Mix(tone, m, vein == 1 ? 0.18 : (vein == 2 ? 0.28 : 0.42));
                        return VeinHit(c + 14, up, 53, 1.5, 7207) > 1 ? Outdoor.Mix(tone, t, 0.34) : tone;
                    }
                default: return b;
            }
        }

        // the warm white of mouldings, casings and the caps of the low walls: 3 the lightest
        static int Trim(int tone) { return Outdoor.Mix(C(Ramp.White, tone), C(Ramp.Cream, tone), 0.55); }

        static WallFinish Finish(WallLook look, int b, int m, int t, int skirt)
        {
            WallFinish f = new WallFinish(); f.Look = look; f.Base = b; f.Motif = m; f.Third = t; f.Skirt = skirt;
            return f;
        }

        static WallFinish Footed(WallLook look, int b, int m, int t, int foot, int rail, int upper, WallLook upperLook, int upperMotif, int skirt)
        {
            WallFinish f = Finish(look, b, m, t, skirt);
            f.Foot = foot; f.Rail = rail; f.Upper = upper; f.UpperLook = upperLook; f.UpperMotif = upperMotif;
            return f;
        }

        /// <summary>How many finishes there are (see WallPreset).</summary>
        const int WallPresets = 31;

        // the colours are taken at the light of the moment, so a finish is made anew for every picture
        static WallFinish WallPreset(int id)
        {
            int white = C(Ramp.White, 3), cream = C(Ramp.Cream, 3), sand = C(Ramp.Sand, 3);
            int oak = C(Ramp.Wood, 3), walnut = C(Ramp.Wood, 1), dark = C(Ramp.Wood, 0), trim = Trim(2);
            int sage = Outdoor.Mix(C(Ramp.Grass, 3), cream, 0.62), sky = Outdoor.Mix(C(Ramp.Glass, 3), white, 0.55), rose = Outdoor.Mix(C(Ramp.Terra, 3), cream, 0.64);
            int butter = Outdoor.Mix(C(Ramp.Yellow, 3), cream, 0.55), mint = Outdoor.Mix(C(Ramp.Sea, 3), white, 0.6), navy = Outdoor.Mix(C(Ramp.Blue, 1), C(Ramp.Slate, 2), 0.5);
            int grout = Outdoor.Mix(C(Ramp.Stone, 3), C(Ramp.White, 1), 0.5);
            switch (id)
            {
                case 0: return Finish(WallLook.Paint, cream, cream, cream, walnut);
                case 1: return Finish(WallLook.Paint, sage, sage, sage, trim);
                case 2: return Finish(WallLook.Paint, sky, sky, sky, trim);
                case 3: return Finish(WallLook.Paint, rose, rose, rose, trim);
                case 4: { int petrol = Outdoor.Mix(C(Ramp.Sea, 1), C(Ramp.Slate, 2), 0.35); return Finish(WallLook.Paint, petrol, petrol, petrol, trim); }
                case 5: return Finish(WallLook.Pinstripe, Outdoor.Mix(sky, white, 0.55), Outdoor.Mix(C(Ramp.Blue, 3), white, 0.5), white, trim);
                case 6: return Finish(WallLook.Stripe, cream, Outdoor.Mix(sand, C(Ramp.Sand, 2), 0.75), Outdoor.Mix(C(Ramp.Terra, 3), cream, 0.55), walnut);
                case 7: { int olive = Outdoor.Mix(C(Ramp.Grass, 2), cream, 0.55); return Finish(WallLook.Damask, olive, Outdoor.Mix(olive, cream, 0.62), Outdoor.Mix(olive, C(Ramp.Yellow, 2), 0.6), walnut); }
                case 8: { int wine = Outdoor.Mix(C(Ramp.Red, 2), C(Ramp.Cream, 2), 0.38); return Finish(WallLook.Damask, wine, Outdoor.Mix(wine, C(Ramp.Red, 0), 0.5), Outdoor.Mix(wine, C(Ramp.Yellow, 2), 0.55), dark); }
                case 9: return Finish(WallLook.Floral, cream, Outdoor.Mix(C(Ramp.Red, 3), cream, 0.35), Outdoor.Mix(C(Ramp.Leaf, 3), cream, 0.3), trim);
                case 10: return Finish(WallLook.Floral, Outdoor.Mix(white, sky, 0.3), Outdoor.Mix(C(Ramp.Blue, 3), white, 0.25), Outdoor.Mix(C(Ramp.Sea, 3), white, 0.25), trim);
                case 11: return Finish(WallLook.Scallop, sage, Outdoor.Mix(sage, white, 0.6), Outdoor.Mix(sage, C(Ramp.Leaf, 2), 0.55), walnut);
                case 12: return Finish(WallLook.Diamonds, butter, Outdoor.Mix(butter, C(Ramp.Yellow, 1), 0.24), Outdoor.Mix(butter, C(Ramp.Orange, 2), 0.28), walnut);
                case 13: return Finish(WallLook.Balloons, Outdoor.Mix(C(Ramp.Glass, 3), white, 0.65), Outdoor.Mix(C(Ramp.Red, 3), white, 0.35), Outdoor.Mix(C(Ramp.Yellow, 2), white, 0.2), trim);
                case 14: return Finish(WallLook.Dots, mint, Outdoor.Mix(mint, C(Ramp.Sea, 2), 0.45), mint, trim);
                case 15: return Finish(WallLook.Weave, Outdoor.Mix(sand, C(Ramp.Sand, 2), 0.5), Outdoor.Mix(C(Ramp.Sand, 2), C(Ramp.Sand, 1), 0.3), Outdoor.Mix(sand, white, 0.3), walnut);
                case 16: return Finish(WallLook.Brick, C(Ramp.Brick, 2), Outdoor.Mix(C(Ramp.Sand, 1), C(Ramp.Stone, 2), 0.4), C(Ramp.Terra, 3), dark);
                case 17: return Finish(WallLook.Brick, Outdoor.Mix(C(Ramp.White, 2), white, 0.6), C(Ramp.White, 1), Outdoor.Mix(C(Ramp.Cream, 2), white, 0.3), C(Ramp.Stone, 1));
                case 18: return Footed(WallLook.Wainscot, C(Ramp.Wood, 2), Outdoor.Mix(oak, C(Ramp.Wood, 2), 0.5), 0, 19, oak, sage, WallLook.Paint, sage, dark);
                case 19: return Footed(WallLook.Wainscot, C(Ramp.White, 2), white, 0, 19, white, navy, WallLook.Pinstripe, Outdoor.Mix(navy, C(Ramp.Blue, 2), 0.4), C(Ramp.White, 1));
                case 20: return Footed(WallLook.Beadboard, white, Outdoor.Mix(white, C(Ramp.White, 1), 0.45), trim, 22, white, butter, WallLook.Dots, Outdoor.Mix(butter, white, 0.55), C(Ramp.White, 1));
                case 21: return Finish(WallLook.Slats, C(Ramp.Wood, 2), Outdoor.Mix(C(Ramp.Wood, 2), oak, 0.5), C(Ramp.Wood, 0), dark);
                case 22: return Finish(WallLook.Stone, Outdoor.Mix(C(Ramp.Stone, 3), C(Ramp.Concrete, 2), 0.5), C(Ramp.Stone, 1), Outdoor.Mix(C(Ramp.Cream, 2), C(Ramp.Stone, 3), 0.4), C(Ramp.Stone, 1));
                case 23: return Footed(WallLook.Subway, white, grout, Outdoor.Mix(white, sky, 0.3), 27, C(Ramp.White, 2), sand, WallLook.Paint, sand, C(Ramp.Stone, 2));
                case 24: return Footed(WallLook.Cini, white, Outdoor.Mix(C(Ramp.Blue, 2), white, 0.15), C(Ramp.Sea, 2), 23, Outdoor.Mix(C(Ramp.Blue, 2), white, 0.35), cream, WallLook.Paint, cream, Outdoor.Mix(C(Ramp.Blue, 2), white, 0.3));
                case 25: return Finish(WallLook.SquareTile, Outdoor.Mix(white, C(Ramp.White, 2), 0.35), grout, Outdoor.Mix(C(Ramp.Blue, 3), white, 0.35), C(Ramp.Stone, 2));
                case 26: return Footed(WallLook.SquareTile, mint, Outdoor.Mix(mint, white, 0.55), C(Ramp.Sea, 2), 23, Outdoor.Mix(C(Ramp.Sea, 2), white, 0.35), white, WallLook.Paint, white, Outdoor.Mix(C(Ramp.Sea, 2), white, 0.3));
                case 27: return Finish(WallLook.Mosaic, Outdoor.Mix(C(Ramp.Glass, 3), white, 0.25), Outdoor.Mix(C(Ramp.Sea, 3), white, 0.2), Outdoor.Mix(C(Ramp.Water, 2), white, 0.15), Outdoor.Mix(C(Ramp.Water, 2), white, 0.3));
                case 28: return Finish(WallLook.Marble, Outdoor.Mix(white, C(Ramp.Cream, 3), 0.25), C(Ramp.Stone, 1), C(Ramp.Sand, 1), C(Ramp.Stone, 1));
                case 29: { int green = Outdoor.Mix(C(Ramp.Green, 3), white, 0.5); return Finish(WallLook.Subway, green, Outdoor.Mix(white, green, 0.25), Outdoor.Mix(green, C(Ramp.Green, 2), 0.35), Outdoor.Mix(C(Ramp.Green, 2), white, 0.3)); }
                default: return Footed(WallLook.SquareTile, Outdoor.Mix(C(Ramp.Terra, 3), cream, 0.3), cream, C(Ramp.Terra, 1), 23, Outdoor.Mix(C(Ramp.Terra, 2), cream, 0.25), cream, WallLook.Paint, cream, Outdoor.Mix(C(Ramp.Terra, 2), cream, 0.2));
            }
        }

        static readonly int[] LivingWalls = { 0, 7, 6, 18, 21, 16, 11, 15, 1, 8, 22, 12, 4 };
        static readonly int[] BedroomWalls = { 9, 2, 5, 3, 10, 20, 1, 19, 15, 12 };
        static readonly int[] ChildWalls = { 13, 14, 20, 10 };
        static readonly int[] KitchenWalls = { 23, 24, 30, 29, 17, 20, 0 };
        static readonly int[] BathWalls = { 25, 27, 26, 28, 29 };
        static readonly int[] HallWalls = { 0, 19, 6, 18, 22, 15, 1 };

        // a child's room is told by what stands in it: a cot, a bunk bed or a toy chest, and no double bed
        static bool ChildRoom(Interior r, HomeRoom h)
        {
            if (h.Kind != PlanRoomKind.Bedroom) return false;
            bool child = false;
            foreach (RoomThing t in r.Things)
            {
                if (t.CI < h.I0 || t.CI >= h.I1 || t.CJ < h.J0 || t.CJ >= h.J1) continue;
                if (t.Kind == HomeThing.Bed) return false;
                if (t.Kind == HomeThing.Crib || t.Kind == HomeThing.BunkBed || t.Kind == HomeThing.ToyChest) child = true;
            }
            return child;
        }

        // the finish of a room: HomeRoom.Wall (modulo the choice for its kind), shifted by the flat so that flats differ
        static int WallPresetOf(Interior r, HomeLayout lay, HomeRoom h)
        {
            int[] list = h.Kind == PlanRoomKind.Living ? LivingWalls : h.Kind == PlanRoomKind.Bedroom ? (ChildRoom(r, h) ? ChildWalls : BedroomWalls) : h.Kind == PlanRoomKind.Kitchen ? KitchenWalls
                : h.Kind == PlanRoomKind.Bath ? BathWalls : HallWalls;
            int n = Math.Abs(h.Wall) + Math.Abs(lay.Theme) + Math.Abs(lay.Design) * 3;
            if (h.Wall == 0)                                          // two rooms of a kind still differ when nobody chose
                foreach (HomeRoom o in lay.Rooms) { if (o == h) break; if (o.Kind == h.Kind) n += 5; }
            return list[n % list.Length];
        }

        static WallFinish WallOf(Interior r, HomeLayout lay, HomeRoom h) { return h == null ? WallPreset(0) : WallPreset(WallPresetOf(r, lay, h)); }

        static HomeRoom RoomAt(HomeLayout lay, double i, double j)
        {
            foreach (HomeRoom h in lay.Rooms) if (i >= h.I0 && i < h.I1 && j >= h.J0 && j < h.J1) return h;
            return null;
        }

        // ---------- the far walls ----------

        const int Cornice = 6;                                        // the moulding under the ceiling, pixels

        /// <summary>The two far walls of a flat: true when drawn here (false leaves the plain walls of every room).</summary>
        static bool HomeFarWalls(Iso g, Interior r)
        {
            HomeLayout lay = r.Data as HomeLayout;
            if (r.Kind != InteriorKind.Home || lay == null) return false;
            for (int side = 0; side < 2; side++) FarWall(g, r, lay, side == 0);
            // the tops of the walls, so they look thick, their outer ends and the corner between them
            g.Poly(Trim(2), g.Pt(-0.2, -0.2, WallH), g.Pt(r.W, -0.2, WallH), g.Pt(r.W, 0, WallH), g.Pt(0, 0, WallH));
            g.Poly(Trim(1), g.Pt(-0.2, -0.2, WallH), g.Pt(0, 0, WallH), g.Pt(0, r.D, WallH), g.Pt(-0.2, r.D, WallH));
            g.FaceR(r.W, 0, 0, 0.2, WallH, C(Ramp.Stone, 1));
            g.FaceL(-0.2, r.D, 0, 0.2, WallH, C(Ramp.Stone, 2));
            Action<Point, Point, int> line = delegate(Point a, Point b, int rgb) { g.Line(a.X, a.Y, b.X, b.Y, rgb, 1); };
            line(g.Pt(-0.2, -0.2, WallH), g.Pt(r.W, -0.2, WallH), C(Ramp.Stone, 1));
            line(g.Pt(-0.2, -0.2, WallH), g.Pt(-0.2, r.D, WallH), C(Ramp.Stone, 1));
            line(g.Pt(0, 0, WallH), g.Pt(r.W, 0, WallH), Trim(3));
            line(g.Pt(0, 0, WallH), g.Pt(0, r.D, WallH), Trim(3));
            return true;
        }

        static void FarWall(Iso g, Interior r, HomeLayout lay, bool north)
        {
            int len = north ? r.W : r.D, cols = len * Iso.HW;
            HomeRoom[] room = new HomeRoom[cols];
            int[] start = new int[cols];
            WallFinish[] finish = new WallFinish[cols];
            WallFinish plain = WallPreset(0);
            for (int c = 0; c < cols; c++)
            {
                double along = north ? (c + 0.5) / Iso.HW : r.D - (c + 0.5) / Iso.HW;
                foreach (HomeRoom h in lay.Rooms)
                    if (north ? h.J0 < 0.01 && along >= h.I0 && along < h.I1 : h.I0 < 0.01 && along >= h.J0 && along < h.J1) { room[c] = h; break; }
                if (c > 0 && room[c] == room[c - 1]) { start[c] = start[c - 1]; finish[c] = finish[c - 1]; }
                else { start[c] = c; finish[c] = room[c] == null ? plain : WallOf(r, lay, room[c]); }
            }
            int top = WallH - Cornice;
            int corniceLight = Trim(3), corniceMid = Trim(2), corniceDark = Trim(1);
            Func<int, int, int> tex = delegate(int c, int row)
            {
                if (c < 0 || c >= cols) return -1;
                int z = WallH - 1 - row, col;
                WallFinish f = finish[c];
                if (z >= top)                                          // the cornice: a bead below, a broad face, a groove and the lip under the ceiling
                {
                    int k = z - top;
                    col = k >= 5 ? corniceLight : k == 4 ? corniceDark : k >= 2 ? corniceLight : k == 1 ? corniceMid : corniceDark;
                }
                else if (z < 3) col = z == 2 ? Pal.Light(f.Skirt, 0.3) : (z == 0 ? Pal.Shade(f.Skirt, 0.3) : f.Skirt);
                else
                {
                    col = f.At(c - (start[c] & ~1), z, top, north ? 1 : -1);            // from an even column, where the wall steps down
                    if (z == top - 1) col = Pal.Shade(col, 0.2);            // the shadow under the cornice
                    else if (z == top - 2) col = Pal.Shade(col, 0.09);
                    else if (z == 3) col = Pal.Shade(col, 0.07);
                }
                // where one room ends and the next begins, and in the corner of the two walls
                if (c > 0 && room[c - 1] != room[c]) col = Pal.Shade(col, 0.3);
                else if (c + 1 < cols && room[c + 1] != room[c]) col = Pal.Light(col, 0.18);
                int corner = north ? c : cols - 1 - c;
                if (corner < 2) col = Pal.Shade(col, 0.22);
                else if (corner < 5) col = Pal.Shade(col, 0.12);
                else if (corner < 9) col = Pal.Shade(col, 0.05);
                return north ? col : Pal.Shade(col, 0.1);              // the left wall is turned from the light
            };
            if (north) g.FaceL(0, 0, 0, r.W, WallH, 0, tex);
            else g.FaceR(0, r.D, 0, r.D, WallH, 0, tex);
        }

        // ---------- doors ----------

        const int DoorHigh = 32;                                      // a door leaf, pixels (two metres)

        /// <summary>The colours of one of the four kinds of front door.</summary>
        sealed class DoorLook
        {
            public int Style, Leaf, Light, Dark, Metal, Frame, FrameDark;

            public static DoorLook Of(int style)
            {
                DoorLook d = new DoorLook(); d.Style = ((style % 4) + 4) % 4;
                switch (d.Style)
                {
                    case 0: d.Leaf = C(Ramp.Wood, 1); d.Light = C(Ramp.Wood, 3); d.Dark = C(Ramp.Wood, 0); d.Metal = C(Ramp.Yellow, 3); d.Frame = Trim(3); d.FrameDark = Trim(1); break;
                    case 1: d.Leaf = C(Ramp.Slate, 2); d.Light = C(Ramp.Slate, 3); d.Dark = C(Ramp.Slate, 0); d.Metal = C(Ramp.White, 3); d.Frame = C(Ramp.Steel, 2); d.FrameDark = C(Ramp.Steel, 0); break;
                    case 2: d.Leaf = C(Ramp.White, 2); d.Light = C(Ramp.White, 3); d.Dark = C(Ramp.White, 0); d.Metal = C(Ramp.Steel, 1); d.Frame = C(Ramp.Wood, 2); d.FrameDark = C(Ramp.Wood, 0); break;
                    default: d.Leaf = C(Ramp.Terra, 1); d.Light = C(Ramp.Terra, 3); d.Dark = C(Ramp.Terra, 0); d.Metal = C(Ramp.Yellow, 2); d.Frame = C(Ramp.Cream, 2); d.FrameDark = C(Ramp.Cream, 0); break;
                }
                return d;
            }

            // a panel: 0 not on it, else the colour (sunk: shadow above and left, light below and right)
            int Panel(int x, int z, int x0, int x1, int z0, int z1)
            {
                if (x < x0 || x > x1 || z < z0 || z > z1) return 0;
                if (x == x0 || z == z1) return Dark;
                if (x == x1 || z == z0) return Light;
                if (x == x0 + 1 || z == z1 - 1) return Pal.Shade(Leaf, 0.12);
                return Pal.Light(Leaf, 0.07);
            }

            /// <summary>The colour of the leaf at x (0 at the left edge as seen, w - 1 at the right) and z; the handle is near the left edge when asked.</summary>
            public int At(int x, int z, int w, bool handleLeft, bool[,] number)
            {
                int h = handleLeft ? w - 1 - x : x;                    // 0 at the hinges, w - 1 at the lock
                if (x == 0 || x == w - 1 || z == DoorHigh - 1) return Dark;
                if (z == 0) return Pal.Shade(Metal, 0.35);
                // the number screwed on above the spy hole
                if (number != null)
                {
                    int tx = x - (w - number.GetLength(0)) / 2, ty = 28 - z;
                    if (tx >= 0 && ty >= 0 && tx < number.GetLength(0) && ty < number.GetLength(1) && number[tx, ty])
                        return Style == 2 ? Pal.Shade(Metal, 0.5) : Pal.Light(Metal, 0.4);
                }
                // the spy hole
                if ((x == w / 2 || x == w / 2 - 1) && z >= 20 && z <= 21) return x == w / 2 - 1 && z == 21 ? Pal.Light(Metal, 0.6) : Dark;
                // the handle on its rose, and the lock under it
                if (h >= w - 7 && h <= w - 3)
                {
                    if (z == 16) return h == w - 3 ? Pal.Light(Metal, 0.6) : Pal.Light(Metal, 0.15);
                    if (z == 15) return h == w - 3 ? Metal : Dark;
                    if (h == w - 3 && z == 17) return Metal;
                    if (h == w - 4 && z == 12) return Metal;
                    if (h == w - 4 && z == 11) return Dark;
                }
                // the hinges
                if (h == 1 && ((z >= 5 && z <= 7) || (z >= 24 && z <= 26))) return Pal.Shade(Metal, 0.45);
                int p = 0;
                if (Style == 0) { p = Panel(x, z, 3, w - 4, 19, 28); if (p == 0) p = Panel(x, z, 3, w - 4, 3, 13); }
                else if (Style == 1)
                {
                    int strip = handleLeft ? w - 7 : 6;                  // one upright strip of bright steel and fine grooves across
                    if (x == strip) return Metal;
                    if (x == strip + 1) return Pal.Shade(Metal, 0.3);
                    if (z % 6 == 3 && x > 1 && x < w - 2) return Pal.Shade(Leaf, 0.2);
                    if (z % 6 == 4 && x > 1 && x < w - 2) return Pal.Light(Leaf, 0.08);
                }
                else if (Style == 2) { p = Panel(x, z, 3, w / 2 - 1, 17, 28); if (p == 0) p = Panel(x, z, w / 2, w - 4, 17, 28); if (p == 0) p = Panel(x, z, 3, w / 2 - 1, 3, 13); if (p == 0) p = Panel(x, z, w / 2, w - 4, 3, 13); }
                else
                {
                    for (int row = 0; row < 3 && p == 0; row++)
                    {
                        int z0 = row == 0 ? 2 : row == 1 ? 11 : 20, z1 = row == 0 ? 8 : row == 1 ? 18 : 29;
                        p = Panel(x, z, 2, w / 2 - 1, z0, z1); if (p == 0) p = Panel(x, z, w / 2 + 1, w - 3, z0, z1);
                    }
                }
                if (p != 0) return p;
                if (x == 1) return Pal.Light(Leaf, 0.14);
                if (Style != 1 && Style != 2 && (x * 7 + z / 5) % 11 == 0) return Pal.Shade(Leaf, 0.09);     // the grain
                return Leaf;
            }
        }

        static bool[,] PlateNumber(string text)
        {
            bool[,] on = new bool[Math.Max(1, PixelFont.Width(text)) * 2, 5];
            PixelFont.Each(text, delegate(int x, int y)
            {
                if (x < 0 || y < 0 || x * 2 + 1 >= on.GetLength(0) || y >= on.GetLength(1)) return;
                if (y == 4 && x % 4 != 1 && x / 4 < text.Length && text[x / 4] == '1') return;     // no foot under a one: on a slanted door it reads as a cross
                on[x * 2, y] = on[x * 2 + 1, y] = true;
            });
            return on;
        }

        // a rectangle of a far wall painted pixel by pixel: x from its left edge as seen, z above the floor; -2 leaves what is there
        static void WallPaint(Iso g, bool north, double a, int cols, int high, Func<int, int, int> at)
        {
            Func<int, int, int> tex = delegate(int c, int row) { return c < 0 || c >= cols ? -2 : at(c, high - 1 - row); };
            double w = cols / (double)Iso.HW;
            if (north) g.FaceL(a, 0, 0, w, high, 0, tex);
            else g.FaceR(0, a + w, 0, w, high, 0, tex);
        }

        // a door in a far wall (in an entrance the doors of the flats are drawn by the entrance file)
        static bool DoorWall(Iso g, Interior r, WallThing w)
        {
            if (w.Kind != HomeThing.Door) return false;
            if (r.Kind == InteriorKind.Entrance) { EntranceFlatDoor(g, r, w); return true; }
            HomeFlatDoor(g, r, w);
            return true;
        }

        static void HomeFlatDoor(Iso g, Interior r, WallThing w)
        {
            HomeLayout lay = r.Data as HomeLayout;
            DoorLook d = DoorLook.Of(lay == null ? 0 : lay.Design + (r.Kind == InteriorKind.Entrance ? 0 : lay.Theme));
            int cols = Math.Max(14, (int)Math.Round((w.B - w.A) * Iso.HW));
            int high = DoorHigh + 4, leaf = cols - 4;
            bool[,] number = PlateNumber((w.Seed + 1).ToString(System.Globalization.CultureInfo.InvariantCulture));
            double a = w.A;
            int shade = w.North ? 0 : 1;
            // the frame round the door, its shadow on the wall, the leaf set back in it and the step
            WallPaint(g, w.North, a - 2.0 / Iso.HW, cols + 6, high, delegate(int c, int z)
            {
                int x = c - 2, col;
                if (x >= cols) { if (x > cols + 1 || z >= high - 2) return -2; col = C(Ramp.Dark, 3); return x == cols ? Pal.Light(col, 0.2) : -2; }
                if (x < -2) return -2;
                int lx = x - 2, lz = z - 1;
                if (lx >= 0 && lx < leaf && z >= 1 && lz < DoorHigh) col = lx == 0 || lz == DoorHigh - 1 ? d.Dark : d.At(lx, lz, leaf, false, number);
                else if (z == 0) col = C(Ramp.Stone, 1);
                else if (x == -2 || x == cols - 1 || z == high - 1) col = d.FrameDark;
                else if (x == -1 || z == high - 2) col = Pal.Light(d.Frame, 0.2);
                else col = d.Frame;
                return shade == 0 ? col : Pal.Shade(col, 0.1);
            });
            // the bell beside the door
            WallPaint(g, w.North, w.B + 4.0 / Iso.HW, 4, 22, delegate(int c, int z)
            {
                if (z < 16) return -2;
                if (c == 0 || c == 3 || z == 16 || z == 21) return C(Ramp.Steel, 1);
                return (z == 18 || z == 19) ? C(Ramp.Yellow, 3) : C(Ramp.White, 3);
            });
        }

        // ---------- the low walls ----------

        // a box of the low walls, in pixels of the floor (24 to a tile)
        sealed class LowBox
        {
            public int U0, U1, V0, V1, Z0, Z1;
            public int Type;                       // 0 between rooms, 1 outer (near) wall, 2 the casing of an opening, 3 the frame of the front door, 4 its lock side
            public Box3 Sort;
        }

        const int LowHigh = (int)HomeInterior.Wall, NearHigh = 10, NearThick = 5, FrameHigh = DoorHigh + 4;

        // a stretch of wall cut into short pieces, so that each is sorted well against what stands beside it
        static void Run(List<LowBox> list, bool alongI, int a, int b, int c0, int c1, int z0, int z1, int type, double sortC0, double sortC1)
        {
            for (int s = a; s < b; )
            {
                int e = Math.Min(b, (s / 12 + 1) * 12);
                LowBox x = new LowBox(); x.Type = type; x.Z0 = z0; x.Z1 = z1;
                if (alongI) { x.U0 = s; x.U1 = e; x.V0 = c0; x.V1 = c1; x.Sort = new Box3(s / 24.0, e / 24.0, sortC0, sortC1, z0, z1); }
                else { x.U0 = c0; x.U1 = c1; x.V0 = s; x.V1 = e; x.Sort = new Box3(sortC0, sortC1, s / 24.0, e / 24.0, z0, z1); }
                list.Add(x);
                s = e;
            }
        }

        // a stretch of a near wall: everything inside is behind it, so each of its pieces is sorted by the whole stretch (a short piece beside a piece of
        // furniture would be ambiguous to the sorter, and the furniture would cover a corner of the wall)
        static void NearRun(List<LowBox> list, bool alongI, int a, int b, int c0, double edge)
        {
            int first = list.Count;
            Run(list, alongI, a, b, c0, c0 + NearThick, 0, NearHigh, 1, edge, edge + NearThick / 24.0);
            Box3 whole = alongI ? new Box3(a / 24.0, b / 24.0, edge, edge + NearThick / 24.0, 0, NearHigh)
                                : new Box3(edge, edge + NearThick / 24.0, a / 24.0, b / 24.0, 0, NearHigh);
            for (int k = first; k < list.Count; k++) list[k].Sort = whole;
        }

        // all the low walls of a flat as boxes that do not overlap: between the rooms (with a casing at each opening), the two near walls and the frame of the front door
        static List<LowBox> LowWalls(Interior r)
        {
            List<LowBox> list = new List<LowBox>();
            List<RoomThing> parts = r.Things.FindAll(delegate(RoomThing t) { return t.Kind == HomeThing.Partition; });
            // walls along i first; walls along j are cut where they cross one of them
            for (int pass = 0; pass < 2; pass++)
                foreach (RoomThing t in parts)
                {
                    bool alongI = t.I1 - t.I0 > t.J1 - t.J0;
                    if (alongI != (pass == 0)) continue;
                    double line = alongI ? t.CJ : t.CI, from = alongI ? t.I0 : t.J0, to = alongI ? t.I1 : t.J1, far = alongI ? r.W : r.D;
                    bool[] joined = new bool[2], opening = new bool[2];
                    for (int end = 0; end < 2; end++)
                    {
                        double s = end == 0 ? from : to;
                        if (s < 0.02 || s > far - 0.02) continue;                  // it runs into an outer wall
                        double pi = alongI ? s : line, pj = alongI ? line : s;
                        joined[end] = parts.Exists(delegate(RoomThing o) { return o != t && pi > o.I0 - 0.09 && pi < o.I1 + 0.09 && pj > o.J0 - 0.09 && pj < o.J1 + 0.09; });
                        opening[end] = !joined[end];
                    }
                    int c = (int)Math.Round(line * 24), a = (int)Math.Round(from * 24), b = (int)Math.Round(to * 24);
                    if (joined[0]) a -= 1;
                    if (joined[1]) b += 2;
                    if (b - a < 1) continue;
                    if (opening[0] && b - a >= 2) { Run(list, alongI, a, a + 2, c - 1, c + 3, 0, LowHigh + 1, 2, line - 0.06, line + 0.06); a += 2; }
                    if (opening[1] && b - a >= 2) { Run(list, alongI, b - 2, b, c - 1, c + 3, 0, LowHigh + 1, 2, line - 0.06, line + 0.06); b -= 2; }
                    if (alongI) { Run(list, true, a, b, c - 1, c + 2, 0, LowHigh, 0, line - 0.06, line + 0.06); continue; }
                    List<int[]> free = new List<int[]>();
                    free.Add(new[] { a, b });
                    foreach (LowBox o in list.ToArray())
                    {
                        if (o.U0 >= c + 2 || o.U1 <= c - 1) continue;
                        for (int k = free.Count - 1; k >= 0; k--)
                        {
                            int[] f = free[k];
                            if (o.V1 <= f[0] || o.V0 >= f[1]) continue;
                            free.RemoveAt(k);
                            if (o.V0 > f[0]) free.Add(new[] { f[0], o.V0 });
                            if (o.V1 < f[1]) free.Add(new[] { o.V1, f[1] });
                        }
                    }
                    foreach (int[] f in free) Run(list, false, f[0], f[1], c - 1, c + 2, 0, LowHigh, 0, line - 0.06, line + 0.06);
                }
            // the near walls: along the front and along the right side, with the way in left open
            int w = r.W * 24, d = r.D * 24;
            bool door = r.DoorTo > r.DoorFrom;
            int g0 = door ? (int)Math.Round(r.DoorFrom * 24) : 0, g1 = door ? (int)Math.Round(r.DoorTo * 24) : 0;
            double thick = NearThick / 24.0;
            if (door && !r.SideDoor)
            {
                NearRun(list, true, 0, g0, d, r.D);
                NearRun(list, true, g1, w + NearThick, d, r.D);
            }
            else NearRun(list, true, 0, w + NearThick, d, r.D);
            if (door && r.SideDoor)
            {
                NearRun(list, false, 0, g0, w, r.W);
                NearRun(list, false, g1, d, w, r.W);
                // the frame of the front door: the post with the hinges, the wider one with the bell, the head over them
                Run(list, false, g0, g0 + 3, w, w + NearThick + 1, 0, FrameHigh, 3, r.W, r.W + thick);
                Run(list, false, g1 - 5, g1, w, w + NearThick + 1, 0, FrameHigh, 4, r.W, r.W + thick);
                LowBox head = new LowBox(); head.Type = 3; head.U0 = w; head.U1 = w + NearThick + 1; head.V0 = g0 + 3; head.V1 = g1 - 5; head.Z0 = DoorHigh + 1; head.Z1 = FrameHigh;
                head.Sort = new Box3(r.W, r.W + thick, head.V0 / 24.0, head.V1 / 24.0, head.Z0, head.Z1);
                list.Add(head);
            }
            else NearRun(list, false, 0, d, w, r.W);
            return list;
        }

        static bool WallCovers(List<LowBox> boxes, double u, double v, int high)
        {
            foreach (LowBox b in boxes) if (b.Z0 == 0 && b.Z1 >= high && u >= b.U0 && u < b.U1 && v >= b.V0 && v < b.V1) return true;
            return false;
        }

        // the walls are rendered all together (so that they join without seams) and then each box gets the pixels where it is seen as its own picture
        static Sprite[] RenderLowWalls(Interior r, HomeLayout lay, List<LowBox> boxes)
        {
            int x0 = int.MaxValue, y0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue;
            foreach (LowBox b in boxes)
            {
                x0 = Math.Min(x0, b.U0 - b.V1); x1 = Math.Max(x1, b.U1 - b.V0);
                y0 = Math.Min(y0, (b.U0 + b.V0) / 2 - b.Z1); y1 = Math.Max(y1, (b.U1 + b.V1 + 1) / 2 - b.Z0);
            }
            x0 -= 2; y0 -= 2; x1 += 2; y1 += 2;
            int width = x1 - x0, height = y1 - y0;
            int[] owner = new int[width * height], face = new int[width * height], colour = new int[width * height];
            double[] near = new double[width * height], hu = new double[width * height], hv = new double[width * height], hz = new double[width * height];
            for (int k = 0; k < owner.Length; k++) { owner[k] = -1; near[k] = -1e18; }
            for (int n = 0; n < boxes.Count; n++)
            {
                LowBox b = boxes[n];
                int bx0 = b.U0 - b.V1 - 1, bx1 = b.U1 - b.V0 + 1, by0 = (b.U0 + b.V0) / 2 - b.Z1 - 1, by1 = (b.U1 + b.V1) / 2 - b.Z0 + 2;
                for (int py = by0; py <= by1; py++)
                    for (int px = bx0; px <= bx1; px++)
                    {
                        if (px < x0 || py < y0 || px >= x1 || py >= y1) continue;
                        double X = px + 0.5, Y = py + 0.5, best = -1e18, fu = 0, fv = 0, fz = 0;
                        int side = -1;
                        double sum = 2 * (Y + b.Z1), u = (sum + X) / 2, v = (sum - X) / 2;                 // the top
                        if (u >= b.U0 && u < b.U1 && v >= b.V0 && v < b.V1) { best = u + v + b.Z1; side = 0; fu = u; fv = v; fz = b.Z1; }
                        u = X + b.V1; double z = (u + b.V1) / 2 - Y;                                       // the face towards +j
                        if (u >= b.U0 && u < b.U1 && z >= b.Z0 && z < b.Z1 && u + b.V1 + z > best) { best = u + b.V1 + z; side = 1; fu = u; fv = b.V1; fz = z; }
                        v = b.U1 - X; z = (b.U1 + v) / 2 - Y;                                              // the face towards +i
                        if (v >= b.V0 && v < b.V1 && z >= b.Z0 && z < b.Z1 && b.U1 + v + z > best) { best = b.U1 + v + z; side = 2; fu = b.U1; fv = v; fz = z; }
                        if (side < 0) continue;
                        int at = (py - y0) * width + (px - x0);
                        if (best <= near[at]) continue;
                        near[at] = best; owner[at] = n; face[at] = side; hu[at] = fu; hv[at] = fv; hz[at] = fz;
                    }
            }

            Dictionary<HomeRoom, WallFinish> finishes = new Dictionary<HomeRoom, WallFinish>();
            WallFinish plain = WallPreset(0);
            DoorLook door = DoorLook.Of(lay.Design + lay.Theme);
            int capTop = Trim(3), capFront = Trim(2), capLine = Trim(0);
            if (lay.Theme % 2 == 1) { capTop = C(Ramp.Wood, 3); capFront = C(Ramp.Wood, 2); capLine = C(Ramp.Wood, 0); }
            int casing = Outdoor.Mix(C(Ramp.Wood, 3), Trim(2), lay.Theme % 2 == 1 ? 0.15 : 0.8);          // painted, or stained wood
            Ramp[] outsides = { Ramp.Stone, Ramp.Sand, Ramp.Concrete, Ramp.Slate };
            Ramp outside = outsides[Math.Abs(lay.Design) % outsides.Length];

            for (int at = 0; at < owner.Length; at++)
            {
                if (owner[at] < 0) continue;
                LowBox b = boxes[owner[at]];
                int side = face[at], col;
                double u = hu[at], v = hv[at];
                int z = (int)Math.Floor(hz[at]);
                if (b.Type == 1)
                {
                    if (side == 0)                                     // the cut through the outer wall: its two skins and what is between them
                    {
                        bool inner = (u < r.W * 24 + 1 && v < r.D * 24 + 1);
                        bool outer = u >= r.W * 24 + NearThick - 1 || v >= r.D * 24 + NearThick - 1;
                        col = inner ? C(Ramp.White, 3) : outer ? C(outside, 3) : C(Ramp.Stone, 1);
                        if (!inner && !outer && (int)Math.Floor(u + v) % 5 == 0) col = C(Ramp.Stone, 2);
                    }
                    else
                    {
                        int tone = side == 1 ? 2 : 1;
                        col = C(outside, tone);
                        if (z >= NearHigh - 2) col = z == NearHigh - 2 ? C(outside, 0) : C(outside, tone + 1);
                        else if (z < 2) col = C(outside, tone - 1);
                        else if (((int)Math.Floor(side == 1 ? u : v)) % 24 == 0) col = Pal.Shade(col, 0.12);
                    }
                }
                else if (b.Type >= 2)
                {
                    bool frame = b.Type >= 3;
                    int main = frame ? door.Frame : casing, light = frame ? Pal.Light(door.Frame, 0.25) : Pal.Light(casing, 0.25), dark = frame ? door.FrameDark : Pal.Shade(casing, 0.35);
                    int high = frame ? FrameHigh : LowHigh + 1;
                    if (side == 0) col = light;
                    else
                    {
                        col = side == 1 ? main : Pal.Shade(main, 0.13);
                        if (z == high - 1) col = light;
                        else if (z == high - 2 && !frame) col = dark;
                        else if (z < 2) col = dark;
                        else if (side == 2)
                        {
                            double s = v - b.V0, wide = b.V1 - b.V0;
                            if (b.U1 - b.U0 > 3 && wide >= 3 && frame && (s < 1 || s >= wide - 1)) col = dark;
                            if (b.Type == 4 && s >= 1 && s < 4 && z >= 18 && z <= 23)             // the bell
                                col = z == 18 || z == 23 ? C(Ramp.Steel, 1) : (z == 20 || z == 21) && s >= 2 && s < 3 ? C(Ramp.Yellow, 3) : C(Ramp.White, 3);
                        }
                    }
                }
                else if (side == 0)
                {
                    col = capTop;
                    if (!WallCovers(boxes, u + 1, v, LowHigh) || !WallCovers(boxes, u, v + 1, LowHigh)) col = Pal.Light(capTop, 0.35);
                    else if (!WallCovers(boxes, u - 1, v, LowHigh) || !WallCovers(boxes, u, v - 1, LowHigh)) col = capFront;
                }
                else
                {
                    HomeRoom room = side == 1 ? RoomAt(lay, u / 24, (b.V1 + 1.5) / 24) : RoomAt(lay, (b.U1 + 1.5) / 24, v / 24);
                    WallFinish f = plain;
                    if (room != null && !finishes.TryGetValue(room, out f)) { f = WallOf(r, lay, room); finishes[room] = f; }
                    if (z >= LowHigh - 2) col = z == LowHigh - 2 ? capLine : capFront;
                    else if (z < 2) col = z == 0 ? Pal.Shade(f.Skirt, 0.35) : f.Skirt;
                    else
                    {
                        int c = side == 1 ? (int)Math.Floor(u - (room == null ? 0 : room.I0 * 24)) : (int)Math.Floor((room == null ? 0 : room.J1 * 24) - v);
                        col = f.At(c, z, LowHigh - 2, side == 1 ? 1 : -1);
                        if (z == LowHigh - 3) col = Pal.Shade(col, 0.16);
                    }
                    if (side == 2) col = Pal.Shade(col, 0.14);
                }
                colour[at] = col;
            }

            // a dark line where the wall ends against the floor behind it, or stands clearly before another wall
            int[] done = new int[owner.Length];
            for (int py = 0; py < height; py++)
                for (int px = 0; px < width; px++)
                {
                    int at = py * width + px;
                    if (owner[at] < 0) continue;
                    int col = colour[at];
                    bool edge = py == 0 || owner[at - width] < 0 || px == 0 || owner[at - 1] < 0 || px == width - 1 || owner[at + 1] < 0;
                    if (edge) col = Pal.Shade(col, 0.42);
                    else if (py > 0 && near[at] - near[at - width] > 6) col = Pal.Shade(col, 0.3);
                    done[at] = unchecked((int)0xFF000000) | col;
                }

            Sprite[] sprites = new Sprite[boxes.Count];
            int[] lx = new int[boxes.Count], ly = new int[boxes.Count], hx = new int[boxes.Count], hy = new int[boxes.Count];
            for (int n = 0; n < boxes.Count; n++) { lx[n] = ly[n] = int.MaxValue; hx[n] = hy[n] = int.MinValue; }
            for (int py = 0; py < height; py++)
                for (int px = 0; px < width; px++)
                {
                    int n = owner[py * width + px];
                    if (n < 0) continue;
                    lx[n] = Math.Min(lx[n], px); ly[n] = Math.Min(ly[n], py); hx[n] = Math.Max(hx[n], px); hy[n] = Math.Max(hy[n], py);
                }
            for (int n = 0; n < boxes.Count; n++)
            {
                if (hx[n] < lx[n]) continue;                              // hidden altogether
                int bw = hx[n] - lx[n] + 1, bh = hy[n] - ly[n] + 1;
                int[] bits = new int[bw * bh];
                for (int py = 0; py < bh; py++)
                    for (int px = 0; px < bw; px++)
                    {
                        int at = (py + ly[n]) * width + px + lx[n];
                        if (owner[at] == n) bits[py * bw + px] = done[at];
                    }
                sprites[n] = SpriteOf(bits, bw, bh, -(x0 + lx[n]), -(y0 + ly[n]));
            }
            return sprites;
        }

        static Sprite SpriteOf(int[] bits, int w, int h, int ax, int ay)
        {
            Sprite s = new Sprite(); s.Ax = ax; s.Ay = ay;
            s.Bmp = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
            BitmapData data = s.Bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppPArgb);
            try { for (int y = 0; y < h; y++) Marshal.Copy(bits, y * w, new IntPtr(data.Scan0.ToInt64() + y * data.Stride), w); }
            finally { s.Bmp.UnlockBits(data); }
            return s;
        }

        static void AddSprite(List<Item> items, Iso g, Box3 box, Sprite s)
        {
            int sx = g.Ox - s.Ax, sy = g.Oy - s.Ay;
            items.Add(Mk(ItemKind.Prop, box, sx, sy, sx + s.Bmp.Width, sy + s.Bmp.Height, delegate(Px p) { p.G.DrawImageUnscaled(s.Bmp, sx, sy); }));
        }

        // ---------- the front door of a flat ----------

        /// <summary>How far the front door stands open for the people near it (0 shut, 1 open): for one who is going out, or has just come in.</summary>
        static double FrontDoorOpen(InteriorLife life)
        {
            Interior r = life.Room;
            double open = 0;
            foreach (RoomPerson q in life.People)
            {
                if (Math.Abs(q.J - r.DoorI) > 0.9 || q.I < r.W - 1.8) continue;
                if (q.Leaving) open = Math.Max(open, Math.Min(1, (q.I - (r.W - 1.8)) / 0.6));
                else if (!q.Arrived && q.Walked < 1.5) open = Math.Max(open, Math.Min(1, (1.5 - q.Walked) / 0.5));
            }
            return open;
        }

        const int SwingSteps = 8;

        // the leaf of the front door swung into the flat on its hinges (at the far end of the opening); the side seen is the one towards the stair
        static Sprite MakeFrontLeaf(HomeLayout lay, int hu, int hv, int len, int step)
        {
            DoorLook d = DoorLook.Of(lay.Design + lay.Theme);
            bool[,] number = PlateNumber((lay.Unit + 1).ToString(System.Globalization.CultureInfo.InvariantCulture));
            double a = step * (80.0 * Math.PI / 180) / SwingSteps, sin = Math.Sin(a), cos = Math.Cos(a);
            double reach = sin + cos;
            int x0 = (int)Math.Floor(hu - hv - len * reach) - 2, x1 = hu - hv + 2;
            int y0 = (int)Math.Floor((hu + hv - len) / 2.0) - DoorHigh - 2, y1 = (int)Math.Ceiling((hu + hv + len) / 2.0) + 2;
            int w = x1 - x0, h = y1 - y0;
            int[] bits = new int[w * h];
            for (int px = 0; px < w; px++)
            {
                double s = (hu - hv - (x0 + px + 0.5)) / reach;          // how far from the hinges along the leaf
                if (s < 0 || s >= len) continue;
                int x = len - 1 - (int)Math.Floor(s);                  // from the left edge as seen: the lock side
                for (int py = 0; py < h; py++)
                {
                    int z = (int)Math.Floor((hu + hv + s * (cos - sin)) / 2 - (y0 + py + 0.5));
                    if (z < 0 || z >= DoorHigh) continue;
                    int col = d.At(x, z, len, true, number);
                    col = Pal.Shade(col, 0.1 * (1 - sin));
                    if (step > 0 && x == 0) col = d.Dark;
                    bits[py * w + px] = unchecked((int)0xFF000000) | col;
                }
            }
            return SpriteOf(bits, w, h, -x0, -y0);
        }

        static void AddFrontDoor(List<Item> items, Iso g, InteriorLife life, HomeLayout lay, double opened, string keyBase)
        {
            Interior r = life.Room;
            int g0 = (int)Math.Round(r.DoorFrom * 24), g1 = (int)Math.Round(r.DoorTo * 24);
            int hu = r.W * 24 + 3, hv = g0 + 3, len = g1 - 5 - hv;
            if (len < 4) return;
            int step = (int)Math.Round(Math.Max(0, Math.Min(1, Math.Max(opened, FrontDoorOpen(life)))) * SwingSteps);
            Sprite s = RoomSprite(keyBase + "d" + step, delegate { return MakeFrontLeaf(lay, hu, hv, len, step); });
            double a = step * (80.0 * Math.PI / 180) / SwingSteps;
            Box3 box = new Box3((hu - len * Math.Sin(a)) / 24, (hu + 0.5) / 24, hv / 24.0, (hv + Math.Max(0.5, len * Math.Cos(a))) / 24, 0, DoorHigh);
            AddSprite(items, g, box, s);
        }

        /// <summary>The near walls and the front door of a flat or an entrance: true when drawn here.</summary>
        static bool HomeNearWalls(List<Item> items, Iso g, InteriorLife life, double opened)
        {
            Interior r = life.Room;
            HomeLayout lay = r.Data as HomeLayout;
            if (r.Kind != InteriorKind.Home || lay == null) return false;
            List<LowBox> boxes = LowWalls(r);
            string key = "hw" + r.Variant + "_" + r.W + "x" + r.D + "_" + lay.Theme + "_";
            if (!roomSprites.ContainsKey(key + "0" + roomLight))
            {
                Sprite[] made = RenderLowWalls(r, lay, boxes);
                for (int n = 0; n < made.Length; n++) roomSprites[key + n + roomLight] = made[n];
            }
            for (int n = 0; n < boxes.Count; n++)
            {
                Sprite s;
                if (roomSprites.TryGetValue(key + n + roomLight, out s) && s != null) AddSprite(items, g, boxes[n].Sort, s);
            }
            if (r.SideDoor && r.DoorTo > r.DoorFrom) AddFrontDoor(items, g, life, lay, opened, key);
            return true;
        }

        /// <summary>A low wall between two rooms of a flat: none of its own, they are drawn together with the near walls (HomeNearWalls) so that they join.</summary>
        static Sprite MakePartition(Interior r, RoomThing t) { return null; }
    }
}
