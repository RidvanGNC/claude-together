// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The floors of flats: each room has a floor covering (HomeRoom.Floor, its kind and the flat). Painted into the kept picture of the room.
    // A pattern is a function of the place on the floor, worked out for every pixel: the place is counted in floor units, 48 to a tile (about 3 cm), u along i and
    // v along j. A line of constant u or v that is 2 units wide is then exactly the clean two-to-one pixel line of the picture, whatever the size of the tiles, so
    // grids never break into bands. Slanted lines of herringbone and tiles laid cornerwise fall on whole rows (u + v) and columns (u - v).
    static partial class WorldArt
    {
        static readonly Ramp[] HomeFabrics = { Ramp.Blue, Ramp.Terra, Ramp.Green, Ramp.Slate, Ramp.Red, Ramp.Sand, Ramp.Sea, Ramp.Orange };

        // the coverings
        const int FlStrip = 0, FlWide = 1, FlHerring = 2, FlChevron = 3, FlMosaicWood = 4, FlBasket = 5, FlVersailles = 6, FlLath = 7,
                  FlLoop = 8, FlDotCarpet = 9, FlRibCarpet = 10,
                  FlMarble = 11, FlStone = 12, FlTerrazzo = 13,
                  FlBigTile = 14, FlSmallTile = 15, FlChecker = 16, FlCorner = 17, FlBrick = 18, FlTiny = 19, FlHexagon = 20, FlOctagon = 21,
                  FlCementFlower = 22, FlCementStar = 23, FlCementDiamond = 24, FlTerracotta = 25, FlWoodTile = 26, FlDeck = 27;
        const int FloorStyles = 28;

        static readonly string[] FloorNames =
        {
            "strip parquet", "wide planks", "herringbone", "chevron", "mosaic parquet", "basket weave", "versailles panels", "short laths",
            "loop carpet", "dotted carpet", "ribbed carpet",
            "marble", "stone slabs", "terrazzo",
            "large tiles", "square tiles", "checker", "cornerwise tiles", "brick bond", "small mosaic", "hexagons", "octagon and dot",
            "cement flower", "cement star", "cement diamond", "terracotta", "wood-look tiles", "terrace deck"
        };

        // what a room of a kind can have; HomeRoom.Floor counts through the list (the dry rooms of a flat that share a number share their wood)
        static readonly int[] LivingFloors = { FlStrip, FlHerring, FlWide, FlMosaicWood, FlChevron, FlStrip, FlBasket, FlWide, FlVersailles, FlLath, FlMarble, FlHerring };
        static readonly int[] BedroomFloors = { FlStrip, FlHerring, FlWide, FlLoop, FlChevron, FlStrip, FlDotCarpet, FlWide, FlRibCarpet, FlLath, FlLoop, FlHerring };
        static readonly int[] HallFloors = { FlStrip, FlCementStar, FlWide, FlTerrazzo, FlChevron, FlCorner, FlBasket, FlMarble, FlVersailles, FlStone, FlMarble, FlCementFlower };
        static readonly int[] KitchenFloors = { FlChecker, FlBigTile, FlCementFlower, FlTerrazzo, FlWoodTile, FlTerracotta, FlBrick, FlSmallTile, FlCementDiamond, FlCorner, FlCementStar, FlStone };
        static readonly int[] BathFloors = { FlHexagon, FlTiny, FlOctagon, FlSmallTile, FlChecker, FlTerrazzo, FlCorner, FlBrick, FlMarble, FlTiny, FlCementDiamond, FlBigTile };
        static readonly int[] TerraceFloors = { FlDeck, FlTerracotta, FlStone };

        /// <summary>The covering of one room, its colours and where its pattern begins.</summary>
        sealed class FloorLook
        {
            public int Style, Tone, Seed;
        }

        static int CoverMod(int a, int n) { int m = a % n; return m < 0 ? m + n : m; }
        static int CoverDiv(int a, int n) { return (a - CoverMod(a, n)) / n; }
        static int CoverHash(int a, int b, int s) { return City.Hash(a, b, s) & 0x7fffffff; }

        static bool IsTerrace(HomeRoom h) { return h.Name != null && (h.Name.IndexOf("Terrace", StringComparison.OrdinalIgnoreCase) >= 0 || h.Name.IndexOf("Balcony", StringComparison.OrdinalIgnoreCase) >= 0); }

        static int[] FloorsFor(HomeRoom h)
        {
            if (IsTerrace(h)) return TerraceFloors;
            switch (h.Kind)
            {
                case PlanRoomKind.Living: return LivingFloors;
                case PlanRoomKind.Bedroom: return BedroomFloors;
                case PlanRoomKind.Kitchen: return KitchenFloors;
                case PlanRoomKind.Bath: return BathFloors;
                default: return HallFloors;
            }
        }

        // the covering of a room: HomeRoom.Floor when somebody chose one, else by the flat, the kind of the room and which of that kind it is
        static FloorLook FloorOf(HomeLayout lay, HomeRoom h)
        {
            int[] list = FloorsFor(h);
            int n = Math.Abs(h.Floor);
            if (n == 0)
            {
                n = Math.Abs(lay.Design) * 5 + Math.Abs(lay.Unit) * 3 + Math.Abs(lay.Theme) * 7 + (int)h.Kind;
                foreach (HomeRoom o in lay.Rooms) { if (o == h) break; if (o.Kind == h.Kind) n += 5; }
            }
            FloorLook look = new FloorLook();
            look.Style = list[n % list.Length];
            look.Tone = Math.Abs(lay.Theme) * 3 + Math.Abs(lay.Design) + Math.Abs(h.Floor);
            look.Seed = CoverHash(lay.Design, lay.Unit, 17);
            return look;
        }

        static bool IsWood(int style) { return style <= FlLath; }

        // patterns that run on from room to room are counted from the corner of the flat, laid ones from the corner of their own room
        static bool RunsThrough(int style) { return style <= FlRibCarpet || style == FlDeck; }

        // ---------- colours ----------

        /// <summary>The colours of a covering: the ground, a darker and a lighter piece, the joint and an accent.</summary>
        sealed class FloorInk
        {
            public int Base, Dark, Light, Seam, Accent, Deep;

            public static FloorInk Of(int b, int dark, int light, int seam, int accent, int deep)
            {
                FloorInk k = new FloorInk(); k.Base = b; k.Dark = dark; k.Light = light; k.Seam = seam; k.Accent = accent; k.Deep = deep;
                return k;
            }
        }

        static int Blend(Ramp a, int at, Ramp b, int bt, double t) { return Outdoor.Mix(C(a, at), C(b, bt), t); }

        // a wood floor in a ground colour: its other boards, its joints and its grain
        static FloorInk Boards(int b, int seamTo)
        {
            return FloorInk.Of(b, Outdoor.Mix(b, seamTo, 0.13), Pal.Light(b, 0.07), Outdoor.Mix(b, seamTo, 0.40), Outdoor.Mix(b, seamTo, 0.24), Outdoor.Mix(b, seamTo, 0.70));
        }

        // the woods that go with the furniture of a theme: pale furniture stands on a darker floor, dark furniture on a pale one
        static readonly int[][] WoodsOfTheme =
        {
            new[] { 2, 3, 5 }, new[] { 0, 4, 3 }, new[] { 3, 1, 2 }, new[] { 4, 0, 3 }, new[] { 4, 3, 2 }, new[] { 0, 4, 3 }, new[] { 1, 0, 5 }, new[] { 2, 5, 3 }
        };

        static FloorInk WoodInk(HomeLayout lay, FloorLook look)
        {
            int[] woods = WoodsOfTheme[Math.Abs(lay.Theme) % WoodsOfTheme.Length];
            int seam = C(Ramp.Wood, 0);
            switch (woods[(Math.Abs(lay.Design) + Math.Abs(lay.Unit) / 2) % woods.Length])
            {
                case 0: return Boards(Blend(Ramp.Sand, 1, Ramp.Wood, 3, 0.45), seam);                  // light oak
                case 1: return Boards(Blend(Ramp.Wood, 3, Ramp.Sand, 1, 0.12), seam);                  // honey
                case 2: return Boards(Blend(Ramp.Wood, 1, Ramp.Wood, 2, 0.55), seam);                  // walnut
                case 3: return Boards(Blend(Ramp.Stone, 2, Ramp.Sand, 1, 0.55), C(Ramp.Slate, 2));     // grey
                case 4: return Boards(Blend(Ramp.Sand, 2, Ramp.Concrete, 1, 0.62), seam);              // pale ash
                default: return Boards(Blend(Ramp.Wood, 2, Ramp.Terra, 2, 0.34), seam);                // cherry
            }
        }

        static FloorInk InkOf(HomeLayout lay, FloorLook look)
        {
            if (IsWood(look.Style)) return WoodInk(lay, look);
            int white = C(Ramp.White, 3), cream = C(Ramp.Cream, 3);
            int k = look.Tone;
            switch (look.Style)
            {
                case FlLoop:
                case FlDotCarpet:
                case FlRibCarpet:
                    {
                        int[] cloth =
                        {
                            Blend(Ramp.Sand, 1, Ramp.Cream, 2, 0.4), Blend(Ramp.Glass, 2, Ramp.Stone, 2, 0.55), Blend(Ramp.Green, 2, Ramp.Stone, 2, 0.62),
                            Blend(Ramp.Terra, 3, Ramp.Sand, 1, 0.52), Blend(Ramp.Stone, 2, Ramp.Concrete, 1, 0.5), Blend(Ramp.Red, 2, Ramp.Cream, 1, 0.58)
                        };
                        int b = cloth[k % cloth.Length];
                        return FloorInk.Of(b, Pal.Shade(b, 0.09), Pal.Light(b, 0.11), Pal.Shade(b, 0.18), Outdoor.Mix(b, cream, 0.3), Pal.Shade(b, 0.28));
                    }
                case FlMarble:
                    switch (k % 4)
                    {
                        case 0: return FloorInk.Of(Blend(Ramp.White, 2, Ramp.White, 3, 0.45), Blend(Ramp.White, 2, Ramp.White, 3, 0.1), white, C(Ramp.White, 1), Blend(Ramp.Stone, 2, Ramp.White, 2, 0.35), C(Ramp.Stone, 3));
                        case 1: return FloorInk.Of(Blend(Ramp.Cream, 2, Ramp.Cream, 3, 0.6), C(Ramp.Cream, 2), cream, C(Ramp.Cream, 1), Blend(Ramp.Sand, 0, Ramp.Cream, 2, 0.45), Blend(Ramp.Sand, 1, Ramp.Cream, 2, 0.5));
                        case 2: return FloorInk.Of(Blend(Ramp.Concrete, 3, Ramp.Terra, 3, 0.16), Blend(Ramp.Concrete, 2, Ramp.Terra, 3, 0.16), C(Ramp.Cream, 3), C(Ramp.Concrete, 1), Blend(Ramp.Terra, 2, Ramp.Concrete, 2, 0.5), C(Ramp.White, 3));
                        default: return FloorInk.Of(Blend(Ramp.Concrete, 1, Ramp.Pine, 3, 0.32), Blend(Ramp.Concrete, 0, Ramp.Pine, 3, 0.36), Blend(Ramp.Concrete, 2, Ramp.Pine, 3, 0.3), Blend(Ramp.Concrete, 0, Ramp.Pine, 2, 0.4), Blend(Ramp.Concrete, 3, Ramp.White, 2, 0.5), Blend(Ramp.Pine, 1, Ramp.Concrete, 1, 0.45));
                    }
                case FlStone:
                    {
                        int b = k % 3 == 0 ? Blend(Ramp.Sand, 1, Ramp.Concrete, 2, 0.55) : k % 3 == 1 ? Blend(Ramp.Stone, 2, Ramp.Concrete, 1, 0.5) : Blend(Ramp.Slate, 3, Ramp.Stone, 2, 0.5);
                        return FloorInk.Of(b, Pal.Shade(b, 0.08), Pal.Light(b, 0.08), Pal.Shade(b, 0.24), Pal.Shade(b, 0.13), Pal.Light(b, 0.16));
                    }
                case FlTerrazzo:
                    {
                        int b = k % 3 == 0 ? Blend(Ramp.Cream, 2, Ramp.Concrete, 2, 0.4) : k % 3 == 1 ? Blend(Ramp.Concrete, 3, Ramp.White, 2, 0.5) : Blend(Ramp.Concrete, 2, Ramp.Stone, 3, 0.4);
                        int chip = k % 3 == 1 ? Outdoor.Mix(b, C(Ramp.Pine, 2), 0.5) : Outdoor.Mix(b, C(Ramp.Terra, 2), 0.5);
                        return FloorInk.Of(b, Outdoor.Mix(b, C(Ramp.Slate, 1), 0.34), Outdoor.Mix(b, white, 0.6), Outdoor.Mix(b, C(Ramp.Steel, 1), 0.45), chip, Outdoor.Mix(b, C(Ramp.Stone, 1), 0.42));
                    }
                case FlBigTile:
                    {
                        int b = k % 3 == 0 ? Blend(Ramp.Cream, 2, Ramp.White, 2, 0.45) : k % 3 == 1 ? Blend(Ramp.Concrete, 2, Ramp.Stone, 3, 0.35) : Blend(Ramp.Sand, 2, Ramp.Concrete, 2, 0.55);
                        return FloorInk.Of(b, Pal.Shade(b, 0.045), Pal.Light(b, 0.16), Pal.Shade(b, 0.17), Pal.Shade(b, 0.1), Pal.Shade(b, 0.24));
                    }
                case FlSmallTile:
                    {
                        int b = k % 3 == 0 ? Blend(Ramp.White, 2, Ramp.White, 3, 0.4) : k % 3 == 1 ? Blend(Ramp.Glass, 3, Ramp.White, 2, 0.6) : Blend(Ramp.Cream, 2, Ramp.Sand, 2, 0.35);
                        return FloorInk.Of(b, Pal.Shade(b, 0.05), Pal.Light(b, 0.2), Pal.Shade(b, 0.19), Pal.Shade(b, 0.12), Pal.Shade(b, 0.3));
                    }
                case FlChecker:
                case FlCorner:
                    {
                        // two tones of one family, never a hard contrast
                        int a, b;
                        switch (k % 5)
                        {
                            case 0: a = Blend(Ramp.White, 2, Ramp.Cream, 3, 0.5); b = Blend(Ramp.Green, 3, Ramp.Concrete, 2, 0.68); break;
                            case 1: a = Blend(Ramp.Cream, 3, Ramp.Cream, 2, 0.5); b = Blend(Ramp.Terra, 3, Ramp.Sand, 1, 0.45); break;
                            case 2: a = Blend(Ramp.White, 2, Ramp.White, 3, 0.4); b = Blend(Ramp.Glass, 2, Ramp.White, 1, 0.55); break;
                            case 3: a = Blend(Ramp.Concrete, 3, Ramp.White, 2, 0.4); b = Blend(Ramp.Stone, 1, Ramp.Stone, 2, 0.55); break;
                            default: a = Blend(Ramp.Cream, 2, Ramp.White, 2, 0.5); b = Blend(Ramp.Sand, 0, Ramp.Sand, 1, 0.55); break;
                        }
                        b = Outdoor.Mix(b, a, 0.18);
                        return FloorInk.Of(a, b, Pal.Light(a, 0.18), Outdoor.Mix(b, a, 0.35), Pal.Light(b, 0.14), Pal.Shade(b, 0.2));
                    }
                case FlBrick:
                    {
                        int b = k % 3 == 0 ? Blend(Ramp.Concrete, 3, Ramp.White, 2, 0.5) : k % 3 == 1 ? Blend(Ramp.Sea, 3, Ramp.White, 2, 0.66) : Blend(Ramp.Slate, 3, Ramp.Stone, 3, 0.5);
                        return FloorInk.Of(b, Pal.Shade(b, 0.07), Pal.Light(b, 0.16), Pal.Shade(b, 0.2), Pal.Shade(b, 0.13), Pal.Shade(b, 0.3));
                    }
                case FlTiny:
                    {
                        int b = k % 4 == 0 ? Blend(Ramp.Sea, 3, Ramp.White, 2, 0.5) : k % 4 == 1 ? Blend(Ramp.Glass, 3, Ramp.White, 2, 0.45) : k % 4 == 2 ? Blend(Ramp.Sand, 2, Ramp.Concrete, 2, 0.4) : Blend(Ramp.Stone, 3, Ramp.White, 1, 0.5);
                        return FloorInk.Of(b, Pal.Shade(b, 0.1), Pal.Light(b, 0.2), Blend(Ramp.White, 2, Ramp.Concrete, 3, 0.5), Pal.Shade(b, 0.2), Pal.Shade(b, 0.3));
                    }
                case FlHexagon:
                case FlOctagon:
                    {
                        int b = Blend(Ramp.White, 2, Ramp.White, 3, k % 2 == 0 ? 0.55 : 0.2);
                        int dot = k % 3 == 0 ? Blend(Ramp.Slate, 2, Ramp.Stone, 2, 0.5) : k % 3 == 1 ? Blend(Ramp.Sea, 1, Ramp.Sea, 3, 0.45) : Blend(Ramp.Terra, 2, Ramp.Sand, 1, 0.4);
                        if (look.Style == FlHexagon && k % 2 == 1) b = Blend(Ramp.Glass, 3, Ramp.White, 2, 0.62);
                        return FloorInk.Of(b, Pal.Shade(b, 0.05), Pal.Light(b, 0.2), Blend(Ramp.Stone, 3, Ramp.Concrete, 2, 0.5), dot, Pal.Shade(dot, 0.25));
                    }
                case FlCementFlower:
                case FlCementStar:
                case FlCementDiamond:
                    {
                        int b = Blend(Ramp.Cream, 2, Ramp.Cream, 3, 0.55), a, d;
                        switch (k % 4)
                        {
                            case 0: a = Blend(Ramp.Terra, 2, Ramp.Cream, 2, 0.28); d = Blend(Ramp.Slate, 2, Ramp.Cream, 1, 0.2); break;
                            case 1: a = Blend(Ramp.Sea, 2, Ramp.Cream, 2, 0.28); d = Blend(Ramp.Blue, 0, Ramp.Slate, 2, 0.5); break;
                            case 2: a = Blend(Ramp.Green, 1, Ramp.Cream, 2, 0.34); d = Blend(Ramp.Wood, 1, Ramp.Cream, 1, 0.2); break;
                            default: a = Blend(Ramp.Blue, 2, Ramp.Cream, 2, 0.36); d = Blend(Ramp.Slate, 1, Ramp.Cream, 1, 0.2); break;
                        }
                        return FloorInk.Of(b, Pal.Shade(b, 0.05), Pal.Light(b, 0.15), Pal.Shade(b, 0.14), a, d);
                    }
                case FlTerracotta:
                    {
                        int b = k % 2 == 0 ? Blend(Ramp.Terra, 3, Ramp.Sand, 1, 0.32) : Blend(Ramp.Orange, 1, Ramp.Sand, 1, 0.45);
                        return FloorInk.Of(b, Pal.Shade(b, 0.1), Pal.Light(b, 0.1), Blend(Ramp.Sand, 1, Ramp.Concrete, 1, 0.5), Pal.Shade(b, 0.18), Pal.Shade(b, 0.28));
                    }
                case FlWoodTile:
                    {
                        FloorInk w = WoodInk(lay, look);
                        w.Seam = Outdoor.Mix(w.Base, C(Ramp.Concrete, 3), 0.32);
                        return w;
                    }
                case FlDeck:
                    {
                        int b = Blend(Ramp.Wood, 2, Ramp.Sand, 0, 0.45);
                        return Boards(b, C(Ramp.Dark, 3));
                    }
                default:
                    return FloorInk.Of(C(Ramp.Stone, 3), C(Ramp.Stone, 2), white, C(Ramp.Stone, 1), C(Ramp.Slate, 2), C(Ramp.Slate, 1));
            }
        }

        // ---------- patterns ----------

        // boards laid in rows: wide across, long along, the joints of every row moved by an amount of its own; across = v and along = u
        static int Planks(FloorInk k, int u, int v, int wide, int length, int seed, bool grain, bool knots)
        {
            int row = CoverDiv(v, wide), lv = v - row * wide;
            int at = u + CoverHash(row, seed, 3) % length;
            int n = CoverDiv(at, length), lu = at - n * length;
            if (lv < 2 || lu < 2) return k.Seam;
            int h = CoverHash(row, n, seed + 5);
            int tone = h % 100 < 18 ? k.Dark : h % 100 < 34 ? k.Light : k.Base;
            if (grain)
            {
                // short broken strokes of grain along the board
                int line = wide / 2 + (h / 7) % 2 * 2 - 1;
                if (h % 3 != 0 && (lv == line || lv == line + 1) && CoverMod(lu + h, 22) < 11 && lu > 4) return Outdoor.Mix(tone, k.Seam, 0.28);
                if (wide >= 10 && h % 4 == 1 && (lv == wide - 3 || lv == wide - 2) && CoverMod(lu + h / 11, 30) < 9) return Outdoor.Mix(tone, k.Seam, 0.22);
            }
            if (knots && h % 7 == 2)
            {
                int ku = 12 + (h / 13) % Math.Max(1, length - 24), kv = wide / 2;
                int du = Math.Abs(lu - ku), dv = Math.Abs(lv - kv);
                if (du + dv * 2 < 5) return k.Accent;
                if (du + dv * 2 < 8) return Outdoor.Mix(tone, k.Seam, 0.2);
            }
            if (lv < 4) return Outdoor.Mix(tone, k.Light, 0.45);                 // the lit edge of a board
            return tone;
        }

        // how far a vein of marble has strayed at x: from one knee to the next every 7 units
        static int Vein(int x, int seed)
        {
            int n = x / 7, a = CoverHash(n, seed, 12) % 11 - 5, b = CoverHash(n + 1, seed, 12) % 11 - 5;
            return a + (b - a) * (x - n * 7) / 7;
        }

        static int HerringPiece(int u, int v, int w)
        {
            int x = CoverDiv(u, w), y = CoverDiv(v, w), m = CoverMod(x - y, 8);
            return m < 4 ? ((x - m) * 977 + y) * 2 : (x * 977 + (y - (7 - m))) * 2 + 1;
        }

        static int PatternAt(FloorInk k, FloorLook look, int u, int v, int wide, int deep)
        {
            int seed = look.Seed;
            switch (look.Style)
            {
                case FlStrip: return Planks(k, u, v, 10, 62, seed, true, false);
                case FlWide: return Planks(k, u, v, 13, 92, seed + 1, true, true);
                case FlLath: return Planks(k, u, v, 8, 28, seed + 2, false, false);
                case FlDeck:
                    {
                        if (CoverMod(v, 9) < 2) return k.Deep;
                        int c = Planks(k, u, v, 9, 80, seed + 3, true, false);
                        return CoverMod(u, 40) >= 6 && CoverMod(u, 40) < 8 && (CoverMod(v, 9) == 4 || CoverMod(v, 9) == 5) ? k.Deep : c;      // the screws
                    }
                case FlHerring:
                    {
                        const int w = 9;
                        // counted with v turned round, so that the spines of the pattern run across the picture
                        int back = 100000 - v;
                        int id = HerringPiece(u, back, w);
                        if (id != HerringPiece(u - 2, back, w) || id != HerringPiece(u, back + 2, w)) return k.Seam;
                        // the blocks of one direction catch the light a little more than those of the other
                        int h = CoverHash(id, seed, 9) % 100;
                        int tone = (id & 1) == 0 ? Outdoor.Mix(k.Base, k.Light, 0.35) : Outdoor.Mix(k.Base, k.Dark, 0.8);
                        return h < 16 ? Outdoor.Mix(tone, k.Light, 0.55) : h < 28 ? Outdoor.Mix(tone, k.Dark, 0.7) : tone;
                    }
                case FlChevron:
                    {
                        // short blocks, one tone and quiet joints: long bands or two tones make it read as the steps of a stair
                        const int band = 16, strip = 12;
                        int n = CoverDiv(u, band), t = u - n * band;
                        bool even = (n & 1) == 0;
                        int q = even ? v + t : v + band - t;
                        int joint = Outdoor.Mix(k.Base, k.Seam, 0.62);
                        if (t < 2) return joint;
                        if (CoverMod(q, strip) < (even ? 4 : 2)) return joint;
                        int h = CoverHash(n, CoverDiv(q, strip), seed + 4) % 100;
                        return h < 16 ? Outdoor.Mix(k.Base, k.Light, 0.6) : h < 30 ? Outdoor.Mix(k.Base, k.Dark, 0.55) : k.Base;
                    }
                case FlMosaicWood:
                    {
                        const int sq = 24, lath = 6;
                        int a = CoverDiv(u, sq), b = CoverDiv(v, sq), lu = u - a * sq, lv = v - b * sq;
                        if (lu < 2 || lv < 2) return k.Seam;
                        bool along = ((a + b) & 1) == 0;
                        int across = along ? lv : lu, n = across / lath;
                        int tone = CoverHash(a * 31 + n, b, seed + 6) % 100 < 28 ? k.Dark : k.Base;
                        if (!along) tone = Outdoor.Mix(tone, k.Light, 0.55);
                        return across % lath < 2 ? Outdoor.Mix(tone, k.Seam, 0.55) : tone;
                    }
                case FlBasket:
                    {
                        // squares of three boards, alternately one way and the other, with a small dark block where four meet
                        const int sq = 24;
                        int a = CoverDiv(u, sq), b = CoverDiv(v, sq), lu = u - a * sq, lv = v - b * sq;
                        int cu = CoverMod(u + 4, sq), cv = CoverMod(v + 4, sq);
                        if (cu < 10 && cv < 10) return cu < 2 || cv < 2 ? k.Seam : k.Accent;
                        if (lu < 2 || lv < 2) return k.Seam;
                        bool along = ((a + b) & 1) == 0;
                        int across = along ? lv : lu;
                        if (across == 8 || across == 9 || across == 16 || across == 17) return k.Seam;
                        int tone = CoverHash(a * 7 + across / 8, b, seed + 7) % 100 < 24 ? k.Dark : k.Base;
                        return along ? tone : Outdoor.Mix(tone, k.Light, 0.6);
                    }
                case FlVersailles:
                    {
                        const int panel = 40;
                        int a = CoverDiv(u, panel), b = CoverDiv(v, panel), lu = u - a * panel, lv = v - b * panel;
                        if (lu < 2 || lv < 2) return k.Seam;
                        if (lu < 7 || lv < 7) return Outdoor.Mix(k.Dark, k.Seam, 0.22);                       // the frame round the panel
                        if (lu < 9 || lv < 9) return k.Light;
                        // inside: short boards laid cornerwise, woven
                        int x = lu - 9, y = lv - 9;
                        int s = CoverDiv(x + y, 16), t = CoverDiv(x - y, 16);
                        bool turn = ((s + t) & 1) == 0;
                        int across = turn ? CoverMod(x + y, 16) : CoverMod(x - y, 16), along = turn ? CoverMod(x - y, 16) : CoverMod(x + y, 16);
                        if (along < (turn ? 2 : 4) || across < (turn ? 4 : 2) || (across >= 8 && across < (turn ? 12 : 10))) return k.Seam;
                        return turn ? k.Base : Outdoor.Mix(k.Base, k.Dark, 0.8);
                    }
                case FlLoop:
                    {
                        int h = CoverHash(u / 3, v / 3, seed + 8) % 100;
                        if (CoverMod(u, 8) < 2 && CoverMod(v, 8) < 4) return k.Light;
                        if (CoverMod(u + 4, 8) < 2 && CoverMod(v + 4, 8) < 4) return k.Dark;
                        return h < 7 ? k.Light : h < 14 ? k.Dark : k.Base;
                    }
                case FlDotCarpet:
                    {
                        const int p = 18;
                        int du = Math.Abs(CoverMod(u, p) - p / 2), dv = Math.Abs(CoverMod(v, p) - p / 2);
                        if (du + dv < 4) return k.Accent;
                        if (du + dv >= p - 3) return k.Seam;
                        return CoverHash(u / 3, v / 3, seed + 9) % 100 < 10 ? k.Dark : k.Base;
                    }
                case FlRibCarpet:
                    {
                        int rib = CoverMod(v, 8);
                        if (CoverMod(v, 48) < 4) return k.Accent;
                        if (rib < 2) return k.Dark;
                        return CoverHash(u / 4, v / 2, seed + 10) % 100 < 9 ? k.Light : rib < 4 ? Outdoor.Mix(k.Base, k.Light, 0.4) : k.Base;
                    }
                case FlMarble:
                    {
                        const int slab = 38;
                        int a = CoverDiv(u, slab), b = CoverDiv(v, slab), lu = u - a * slab, lv = v - b * slab;
                        if (lu < 2 || lv < 2) return k.Seam;
                        int h = CoverHash(a, b, seed + 11);
                        int ground = h % 5 == 0 ? k.Dark : k.Base;
                        // two bending veins with a side branch, mirrored from slab to slab
                        int x = ((a + b) & 1) == 0 ? lu : lv, y = ((a + b) & 1) == 0 ? lv : slab - 1 - lu;
                        int main = Vein(x, h % 997) + 8 + h % 12 - x / 4;
                        if (y - main >= 0 && y - main < 2) return Outdoor.Mix(ground, k.Accent, 0.62);
                        if (y - main >= 2 && y - main < 5 && x % 17 > 6) return Outdoor.Mix(ground, k.Accent, 0.22);
                        int from = 10 + h % 11;
                        int branch = Vein(from, h % 997) + 8 + h % 12 - from / 4 + (x - from) * 5 / 4 + CoverHash(x / 4, h % 61, 13) % 3;
                        if (x > from && x < from + 14 && y - branch >= 0 && y - branch < 2) return Outdoor.Mix(ground, k.Accent, 0.45);
                        int other = Vein(x, h % 877 + 3) + 25 - x / 6;
                        if (h % 3 != 0 && y - other >= 0 && y - other < 2) return Outdoor.Mix(ground, k.Deep, 0.5);
                        return lu < 4 || lv < 4 ? Outdoor.Mix(ground, k.Light, 0.55) : ground;
                    }
                case FlStone:
                    {
                        const int high = 30;
                        int row = CoverDiv(v, high), lv = v - row * high;
                        int length = 34 + CoverHash(row, 2, seed + 14) % 18;
                        int at = u + CoverHash(row, 5, seed + 15) % length;
                        int n = CoverDiv(at, length), lu = at - n * length;
                        if (lv < 2 || lu < 2) return k.Seam;
                        int h = CoverHash(row, n, seed + 16) % 100;
                        int tone = h < 24 ? k.Dark : h < 44 ? k.Light : k.Base;
                        int fleck = CoverHash(u / 3, v / 3, seed + 17) % 100;
                        if (fleck < 6) return k.Accent;
                        if (fleck < 9) return k.Deep;
                        return lv < 4 || lu < 4 ? Outdoor.Mix(tone, k.Deep, 0.5) : tone;
                    }
                case FlTerrazzo:
                    {
                        bool border = wide > 0 && (u < 8 || v < 8 || u >= wide - 8 || v >= deep - 8);
                        if (wide > 0 && !border && (u < 10 || v < 10 || u >= wide - 10 || v >= deep - 10)) return k.Seam;     // the metal strip inside the border
                        if (!border && (CoverMod(u - 10, 48) < 2 || CoverMod(v - 10, 48) < 2)) return k.Seam;
                        int h = CoverHash(u / 3, v / 3, seed + 18) % 100;
                        int ground = border ? Outdoor.Mix(k.Base, k.Dark, 0.55) : k.Base;
                        if (h < 8) return Outdoor.Mix(ground, k.Dark, 0.55);
                        if (h < 15) return Outdoor.Mix(ground, k.Light, 0.65);
                        if (h < 19) return Outdoor.Mix(ground, k.Accent, 0.75);
                        if (h < 26) return Outdoor.Mix(ground, k.Deep, 0.45);
                        return ground;
                    }
                case FlBigTile: return Square(k, u, v, 22, seed, 16, false);
                case FlSmallTile: return Square(k, u, v, 13, seed, 18, false);
                case FlTerracotta: return Square(k, u, v, 15, seed, 45, true);
                case FlChecker:
                    {
                        const int p = 15;
                        int a = CoverDiv(u, p), b = CoverDiv(v, p), lu = u - a * p, lv = v - b * p;
                        bool dark = ((a + b) & 1) != 0;
                        int tone = dark ? k.Dark : k.Base;
                        if (lu < 2 || lv < 2) return Outdoor.Mix(tone, k.Seam, 0.55);
                        if (lu < 4 && lv < 9) return dark ? k.Accent : k.Light;                              // a glint on the glaze
                        return CoverHash(u / 3, v / 3, seed + 19) % 100 < 4 ? Outdoor.Mix(tone, k.Seam, 0.45) : tone;
                    }
                case FlCorner:
                    {
                        // squares turned half a right angle: their joints are the rows and columns of the picture
                        const int p = 32;
                        int s = u + v, t = u - v;
                        if (CoverMod(s, p) < 4 || CoverMod(t, p) < 2) return k.Seam;
                        bool dark = ((CoverDiv(s, p) + CoverDiv(t, p)) & 1) != 0;
                        int tone = dark ? k.Dark : k.Base;
                        return CoverHash(u / 3, v / 3, seed + 20) % 100 < 4 ? Outdoor.Mix(tone, k.Seam, 0.5) : tone;
                    }
                case FlBrick:
                    {
                        const int high = 12, length = 24;
                        int row = CoverDiv(v, high), lv = v - row * high;
                        int at = u + ((row & 1) == 0 ? 0 : length / 2);
                        int n = CoverDiv(at, length), lu = at - n * length;
                        if (lv < 2 || lu < 2) return k.Seam;
                        int tone = CoverHash(row, n, seed + 21) % 100 < 26 ? k.Dark : k.Base;
                        return lv < 4 && lu > 3 && lu < 14 ? k.Light : tone;
                    }
                case FlTiny:
                    {
                        const int p = 9;
                        int a = CoverDiv(u, p), b = CoverDiv(v, p);
                        if (u - a * p < 2 || v - b * p < 2) return Outdoor.Mix(k.Seam, k.Base, 0.45);
                        int h = CoverHash(a, b, seed + 22) % 100;
                        return h < 14 ? k.Dark : h < 17 ? k.Accent : h < 30 ? k.Light : k.Base;
                    }
                case FlHexagon: return Hexagon(k, u, v, seed);
                case FlOctagon:
                    {
                        const int p = 18;
                        int nu = Math.Abs(CoverMod(u + p / 2, p) - p / 2), nv = Math.Abs(CoverMod(v + p / 2, p) - p / 2);       // from the nearest crossing
                        if (nu + nv < 5) return k.Accent;
                        if (nu + nv < 7) return k.Seam;
                        if (CoverMod(u + 1, p) < 2 || CoverMod(v + 1, p) < 2) return k.Seam;
                        return CoverHash(CoverDiv(u, p), CoverDiv(v, p), seed + 23) % 100 < 20 ? k.Dark : k.Base;
                    }
                case FlCementFlower:
                case FlCementStar:
                case FlCementDiamond:
                    return Cement(k, look.Style, u, v, wide, deep, seed);
                case FlWoodTile:
                    {
                        int c = Planks(k, u, v, 11, 52, seed + 24, true, false);
                        return c;
                    }
                default: return k.Base;
            }
        }

        // square tiles with a joint, a lit edge and a few shades
        static int Square(FloorInk k, int u, int v, int p, int seed, int odd, bool rustic)
        {
            int a = CoverDiv(u, p), b = CoverDiv(v, p), lu = u - a * p, lv = v - b * p;
            if (lu < 2 || lv < 2) return k.Seam;
            int h = CoverHash(a, b, seed + 25);
            int tone = h % 100 < odd ? k.Dark : rustic && h % 100 < odd + 20 ? k.Light : k.Base;
            if (rustic)
            {
                int fleck = CoverHash(u / 3, v / 3, seed + 26) % 100;
                if (fleck < 5) return k.Accent;
                return lu >= p - 2 || lv >= p - 2 ? Outdoor.Mix(tone, k.Deep, 0.35) : tone;
            }
            if (lv < 4 && lu >= 3 && lu < p - 2) return Outdoor.Mix(tone, k.Light, 0.75);
            if (h % 3 == 0 && lv - lu / 2 >= 5 && lv - lu / 2 < 7 && lu > 4 && lu < p - 4) return Outdoor.Mix(tone, k.Accent, 0.4);        // a faint streak
            return tone;
        }

        static int HexCell(int u, int v, out int cu, out int cv)
        {
            // two lattices of centres, the second half a step away both ways
            const int w = 14, h = 24;
            int a = CoverDiv(u + w / 2, w), b = CoverDiv(v + h / 2, h);
            int c = CoverDiv(u, w), d = CoverDiv(v, h);
            double u1 = a * w, v1 = b * h, u2 = c * w + w / 2, v2 = d * h + h / 2;
            double d1 = (u - u1) * (u - u1) + (v - v1) * (v - v1), d2 = (u - u2) * (u - u2) + (v - v2) * (v - v2);
            if (d1 <= d2) { cu = a * 2; cv = b * 2; }
            else { cu = c * 2 + 1; cv = d * 2 + 1; }
            return cu * 977 + cv;
        }

        static int Hexagon(FloorInk k, int u, int v, int seed)
        {
            int cu, cv, a, b;
            int id = HexCell(u, v, out cu, out cv);
            if (id != HexCell(u - 2, v, out a, out b) || id != HexCell(u, v - 2, out a, out b)) return k.Seam;
            // here and there a flower: a dark heart with six pale petals round it
            int pu = (cu & 1) == 0 ? cu / 2 * 14 : CoverDiv(cu, 2) * 14 + 7, pv = (cv & 1) == 0 ? cv / 2 * 24 : CoverDiv(cv, 2) * 24 + 12;
            int du = CoverMod(pu - 14 + 35, 70) - 35, dv = CoverMod(pv - 24 + 36, 72) - 36;
            if (du == 0 && dv == 0) return Outdoor.Mix(k.Accent, k.Base, 0.15);
            if (du * du + dv * dv <= 14 * 14 + 10) return Outdoor.Mix(k.Accent, k.Base, 0.68);
            return CoverHash(cu, cv, seed + 27) % 100 < 14 ? k.Dark : k.Base;
        }

        static int Cement(FloorInk k, int style, int u, int v, int wide, int deep, int seed)
        {
            if (wide > 0)
            {
                // a border round the room: a dark band, a light one and a row of small teeth
                int edge = Math.Min(Math.Min(u, v), Math.Min(wide - 1 - u, deep - 1 - v));
                if (edge < 4) return k.Base;
                if (edge < 8) return Outdoor.Mix(k.Deep, k.Base, 0.18);
                if (edge < 10) return k.Base;
                int along = Math.Min(v, deep - 1 - v) < Math.Min(u, wide - 1 - u) ? u : v;
                if (edge < 14) return edge - 10 < 4 - Math.Abs(CoverMod(along, 8) - 4) ? Outdoor.Mix(k.Accent, k.Base, 0.2) : k.Base;
                if (edge < 16) return Outdoor.Mix(k.Deep, k.Base, 0.25);
                u -= 16; v -= 16;
            }
            const int p = 32;
            int lu = CoverMod(u, p), lv = CoverMod(v, p);
            if (lu < 1 || lv < 1) return k.Seam;
            int a = Math.Abs(lu - p / 2), b = Math.Abs(lv - p / 2), ca = p / 2 - a, cb = p / 2 - b;
            int soft = Outdoor.Mix(k.Accent, k.Base, 0.3), line = Outdoor.Mix(k.Deep, k.Base, 0.3);
            int colour = k.Base;
            if (style == FlCementFlower)
            {
                // quarter rounds in the corners that make a flower where four tiles meet, four leaves in the middle
                int r = ca * ca + cb * cb;
                if (r < 20) colour = line;
                else if (r < 90) colour = Math.Abs(ca - cb) < 2 ? k.Base : soft;
                else if (r >= 126 && r < 168) colour = line;
                int near = Math.Min(a, b), far = Math.Max(a, b);
                if (far < 10 && near * 3 < Math.Min(far, 10 - far) * 3 && far >= 2) colour = soft;
                if (a + b < 3) colour = line;
            }
            else if (style == FlCementStar)
            {
                int star = Math.Min(Math.Max(a, b) * 2 + Math.Min(a, b), (a + b) * 3 / 2 + 3);        // eight points
                if (star < 8) colour = line;
                else if (star < 12) colour = k.Base;
                else if (star < 22) colour = soft;
                if (ca + cb < 8) colour = line;
            }
            else
            {
                if (a + b < 15) colour = soft;
                if (a + b < 10) colour = k.Base;
                if (a + b < 5) colour = line;
                if (ca + cb < 8) colour = line;
                else if (ca + cb >= 11 && ca + cb < 13) colour = soft;
            }
            return CoverHash(u / 3, v / 3, seed + 28) % 100 < 5 ? Outdoor.Mix(colour, k.Base, 0.35) : colour;
        }

        // ---------- laying a floor ----------

        /// <summary>Paints a rectangle of the floor pixel by pixel: at(U, V) gives the colour at a place counted in floor units from the corner of the flat.</summary>
        static void FloorRaster(Iso g, double i0, double j0, double i1, double j1, Func<int, int, int> at)
        {
            int cw = (int)Math.Round((i1 - i0) * Iso.HW), cd = (int)Math.Round((j1 - j0) * Iso.HW);
            if (cw <= 0 || cd <= 0) return;
            Point n = g.Pt(i0, j0, 0);
            int bu = (int)Math.Round(i0 * 48), bv = (int)Math.Round(j0 * 48);
            int rows = (cw + cd) / 2, wl = cd / 2, wr = cw / 2;
            for (int t = 0; t < rows; t++)
            {
                int xl = t < wl ? -2 * t : -cd + 2 * (t - wl);
                int xr = t < wr ? 2 * t : cw - 2 * (t - wr);
                int from = xl, run = 0;
                for (int x = xl; x < xr; x++)
                {
                    int col = at(bu + x + 2 * t, bv + 2 * t - x - 1);
                    if (x == xl) run = col;
                    else if (col != run) { g.P.R(n.X + from, n.Y + t, x - from, 1, run); from = x; run = col; }
                }
                if (xr > xl) g.P.R(n.X + from, n.Y + t, xr - from, 1, run);
            }
        }

        // the shade at the foot of the walls: under the two far walls and beside the faces of the low walls that look towards us
        static int FloorShade(Interior r, List<RoomThing> parts, int u, int v)
        {
            int shade = 0;
            if (u < 4 || v < 4) shade = 2;
            else if (u < 9 || v < 9) shade = 1;
            foreach (RoomThing t in parts)
            {
                int u0 = (int)Math.Round(t.I0 * 48), u1 = (int)Math.Round(t.I1 * 48), v0 = (int)Math.Round(t.J0 * 48), v1 = (int)Math.Round(t.J1 * 48);
                bool alongI = t.I1 - t.I0 > t.J1 - t.J0;
                int far = alongI ? v - v1 : u - u1, along = alongI ? u : v;
                if (along < (alongI ? u0 : v0) || along >= (alongI ? u1 : v1) + 4) continue;
                if (far >= 0 && far < 4) shade = Math.Max(shade, 2);
                else if (far >= 4 && far < 9) shade = Math.Max(shade, 1);
            }
            return shade;
        }

        static void LayRoom(Iso g, Interior r, HomeLayout lay, HomeRoom h, FloorLook look, List<RoomThing> parts)
        {
            FloorInk ink = InkOf(lay, look);
            int ou = 0, ov = 0, wide = 0, deep = 0;
            if (!RunsThrough(look.Style))
            {
                // tiles are laid from the face of the wall, so that the first row is a whole one
                ou = (int)Math.Round(h.I0 * 48) + (h.I0 > 0.01 ? 3 : 0);
                ov = (int)Math.Round(h.J0 * 48) + (h.J0 > 0.01 ? 3 : 0);
                wide = (int)Math.Round(h.I1 * 48) - (h.I1 < r.W - 0.01 ? 3 : 0) - ou;
                deep = (int)Math.Round(h.J1 * 48) - (h.J1 < r.D - 0.01 ? 3 : 0) - ov;
            }
            // a border runs round a room of its own only: a room open to another one is laid without
            if (OpenOnASide(lay, h, parts)) { wide = 0; deep = 0; }
            Dictionary<int, int> one = new Dictionary<int, int>(), two = new Dictionary<int, int>();
            Func<int, int, int> laid = delegate(int u, int v)
            {
                int col = PatternAt(ink, look, u - ou, v - ov, wide, deep);
                int shade = FloorShade(r, parts, u, v);
                if (shade == 0) return col;
                Dictionary<int, int> kept = shade == 2 ? two : one;
                int dim;
                if (!kept.TryGetValue(col, out dim)) { dim = Pal.Shade(col, shade == 2 ? 0.2 : 0.09); kept[col] = dim; }
                return dim;
            };
            FloorRaster(g, h.I0, h.J0, h.I1, h.J1, laid);
            if (h.J0 < 0.01) UnderRightWall(g, h.I0, h.I1, laid);
        }

        // the columns of the right-hand far wall end one pixel above the first row of the floor: that row is floor too, or the dark behind the room shows through
        static void UnderRightWall(Iso g, double i0, double i1, Func<int, int, int> laid)
        {
            for (int c = (int)Math.Round(i0 * Iso.HW); c < (int)Math.Round(i1 * Iso.HW); c++)
            {
                int t = c / 2 + 1;                                         // the first row of the floor in this column, counted from the far corner
                g.P.P(g.Ox + c, g.Oy + c / 2, laid(c + 2 * t, 2 * t - c - 1));
            }
        }

        // ---------- where rooms meet ----------

        // the line two rooms share, and how far it runs
        static bool SharedLine(HomeRoom a, HomeRoom b, out bool alongJ, out double line, out double from, out double to)
        {
            alongJ = false; line = from = to = 0;
            if (Math.Abs(a.I1 - b.I0) < 1e-6 || Math.Abs(b.I1 - a.I0) < 1e-6)
            {
                alongJ = true; line = Math.Abs(a.I1 - b.I0) < 1e-6 ? a.I1 : a.I0; from = Math.Max(a.J0, b.J0); to = Math.Min(a.J1, b.J1);
                if (to - from > 0.1) return true;
            }
            if (Math.Abs(a.J1 - b.J0) < 1e-6 || Math.Abs(b.J1 - a.J0) < 1e-6)
            {
                alongJ = false; line = Math.Abs(a.J1 - b.J0) < 1e-6 ? a.J1 : a.J0; from = Math.Max(a.I0, b.I0); to = Math.Min(a.I1, b.I1);
                if (to - from > 0.1) return true;
            }
            return false;
        }

        // the stretches of a shared line that no low wall stands on
        static List<double[]> Openings(List<RoomThing> parts, bool alongJ, double line, double from, double to)
        {
            List<double[]> free = new List<double[]>();
            free.Add(new[] { from, to });
            foreach (RoomThing t in parts)
            {
                if (alongJ ? Math.Abs(t.CI - line) > 0.1 || t.J1 - t.J0 < t.I1 - t.I0 : Math.Abs(t.CJ - line) > 0.1 || t.I1 - t.I0 < t.J1 - t.J0) continue;
                double a = alongJ ? t.J0 : t.I0, b = alongJ ? t.J1 : t.I1;
                for (int n = free.Count - 1; n >= 0; n--)
                {
                    double[] f = free[n];
                    if (b <= f[0] || a >= f[1]) continue;
                    free.RemoveAt(n);
                    if (a > f[0]) free.Add(new[] { f[0], a });
                    if (b < f[1]) free.Add(new[] { b, f[1] });
                }
            }
            free.RemoveAll(delegate(double[] f) { return f[1] - f[0] < 0.2; });
            return free;
        }

        static bool OpenOnASide(HomeLayout lay, HomeRoom h, List<RoomThing> parts)
        {
            foreach (HomeRoom o in lay.Rooms)
            {
                bool alongJ; double line, from, to;
                if (o == h || !SharedLine(h, o, out alongJ, out line, out from, out to)) continue;
                foreach (double[] f in Openings(parts, alongJ, line, from, to)) if (f[1] - f[0] > 1.3) return true;
            }
            return false;
        }

        // a strip across every opening where one covering ends and another begins: marble at a bathroom, wood elsewhere
        static void Thresholds(Iso g, Interior r, HomeLayout lay, List<RoomThing> parts)
        {
            for (int a = 0; a < lay.Rooms.Count; a++)
                for (int b = a + 1; b < lay.Rooms.Count; b++)
                {
                    HomeRoom x = lay.Rooms[a], y = lay.Rooms[b];
                    bool alongJ; double line, from, to;
                    if (!SharedLine(x, y, out alongJ, out line, out from, out to)) continue;
                    FloorLook lx = FloorOf(lay, x), ly = FloorOf(lay, y);
                    bool same = lx.Style == ly.Style && RunsThrough(lx.Style);
                    bool wet = x.Kind == PlanRoomKind.Bath || y.Kind == PlanRoomKind.Bath;
                    int mid = wet ? Blend(Ramp.White, 2, Ramp.Concrete, 3, 0.4) : Blend(Ramp.Wood, 2, Ramp.Wood, 3, 0.4);
                    int lit = Pal.Light(mid, 0.2), low = Pal.Shade(mid, 0.3);
                    foreach (double[] f in Openings(parts, alongJ, line, from, to))
                    {
                        if (same && f[1] - f[0] > 1.3) continue;                // one floor running on through a wide opening
                        int centre = (int)Math.Round(line * 48);
                        Func<int, int, int> strip = delegate(int u, int v)
                        {
                            int across = (alongJ ? u : v) - centre;
                            return across < -2 ? low : across < 0 ? lit : across < 2 ? mid : low;
                        };
                        double half = 2.0 / Iso.HW;
                        if (alongJ) FloorRaster(g, line - half, f[0], line + half, f[1], strip);
                        else FloorRaster(g, f[0], line - half, f[1], line + half, strip);
                    }
                }
        }

        // ---------- the doorstep ----------

        // The mat lies on a stone step outside the front door: inside, the closed door and the near wall would hide it.
        // how far the doorstep of a flat reaches out from the end of the floor, in tiles (RoomDoorAt takes a click on it too)
        const double DoorStepDeep = 1.0;

        // the way in from the stair: the sill through the thickness of the near wall and the doorstep outside it, one slab in the stone of the outer wall,
        // level with the floor of the flat, with sides lit like the wall above them, and the mat on it between the posts of the frame
        static void DoorStep(Iso g, Interior r, HomeLayout lay)
        {
            // in the units of the low walls (24 to a tile): posts of 3 and 5 stand in the opening g0..g1, so the middle of what is between them is one short of the middle
            int g0 = (int)Math.Round(r.DoorFrom * 24), g1 = (int)Math.Round(r.DoorTo * 24);
            int u0 = r.W * 24, v0 = g0 - 2, v1 = g1;
            int u1 = u0 + (int)(DoorStepDeep * 24);
            const int high = 4;
            u1 = Math.Min(u1, Math.Min((r.W + r.D) * 24 + 2 * (8 - high) - v1, u0 + 8 + v0));          // not past the picture of the shell
            Ramp[] outsides = { Ramp.Stone, Ramp.Sand, Ramp.Concrete, Ramp.Slate };                   // as the outer face of the near walls
            Ramp outside = outsides[Math.Abs(lay.Design) % outsides.Length];
            int top = Blend(outside, 2, outside, 3, 0.35), nose = C(outside, 3), joint = C(outside, 1), sill = Blend(outside, 3, Ramp.White, 2, 0.35);
            double i0 = u0 / 24.0, j0 = v0 / 24.0, w = (u1 - u0) / 24.0, d = (v1 - v0) / 24.0;
            g.FaceL(i0, j0 + d, -high, w, high, C(outside, 2));
            g.FaceR(i0 + w, j0 + d, -high, d, high, C(outside, 1));
            g.FaceL(i0, j0 + d, -high, w, 1, C(outside, 0));                                           // the dark line along its foot
            g.FaceR(i0 + w, j0 + d, -high, d, 1, C(outside, 0));
            FloorRaster(g, i0, j0, i0 + w, j0 + d, delegate(int u, int v)
            {
                int out_ = u - u0 * 2;                                                                // from the end of the floor, 48 to a tile
                if (out_ < 2) return joint;
                if (out_ < 10) return sill;                                                           // the sill under the leaf
                if (out_ < 12) return joint;
                if (u >= u1 * 2 - 2 || v >= v1 * 2 - 2) return nose;                                  // the rounded edge of the slab
                return top;
            });
            int[] mats =
            {
                Blend(Ramp.Wood, 2, Ramp.Sand, 0, 0.55), Blend(Ramp.Slate, 2, Ramp.Stone, 1, 0.5), Blend(Ramp.Pine, 1, Ramp.Stone, 1, 0.3), Blend(Ramp.Terra, 1, Ramp.Wood, 2, 0.35)
            };
            int body = mats[(Math.Abs(lay.Theme) + Math.Abs(lay.Unit)) % mats.Length];
            int rim = Pal.Shade(body, 0.45), bristle = Pal.Light(body, 0.16), word = Outdoor.Mix(body, C(Ramp.Cream, 3), 0.65);
            int mu0 = (u0 + 7) * 2, mu1 = (u1 - 2) * 2, mv0 = (g0 + 4) * 2, mv1 = (g1 - 6) * 2;
            FloorRaster(g, mu0 / 48.0, mv0 / 48.0, mu1 / 48.0, mv1 / 48.0, delegate(int u, int v)
            {
                int eu = Math.Min(u - mu0, mu1 - 1 - u), ev = Math.Min(v - mv0, mv1 - 1 - v), edge = Math.Min(eu, ev);
                if (edge < 4) return rim;
                if (edge >= 6 && edge < 8) return word;
                if (CoverMod(u, 4) < 2 && CoverMod(v, 8) < 4) return bristle;
                return body;
            });
        }

        // ---------- the floor of a flat ----------

        static void HomeFloor(Iso g, Interior r)
        {
            HomeLayout lay = (HomeLayout)r.Data;
            g.Top(0, 0, 0, r.W, r.D, C(Ramp.Stone, 3));
            List<RoomThing> parts = r.Things.FindAll(delegate(RoomThing t) { return t.Kind == HomeThing.Partition; });
            bool entrance = false;
            foreach (HomeRoom h in lay.Rooms)
            {
                if (h.Kind == PlanRoomKind.Lobby) { EntranceFloor(g, r); entrance = true; continue; }
                LayRoom(g, r, lay, h, FloorOf(lay, h), parts);
            }
            if (!entrance) Thresholds(g, r, lay, parts);
            if (r.SideDoor) DoorStep(g, r, lay);
        }

        // ---------- every covering side by side, to look at (tools/dev/floorsheet.ps1) ----------

        /// <summary>A swatch of every covering with its number and name; theme: the colours of the furniture the woods go with; tone: another set of colours of the tiles.</summary>
        public static Bitmap HomeFloorSheet(int theme, int tone, double hour, int zoom)
        {
            const int cols = 4, cellW = 156, cellH = 94;
            int rows = (FloorStyles + cols - 1) / cols;
            double keepLevel = Pal.Level, keepWarm = Pal.Warmth;
            bool evening = hour < 7 || hour >= 19;
            Pal.Level = evening ? 0.88 : 1.0; Pal.Warmth = evening ? 0.35 : 0;
            try
            {
                using (Bitmap small = new Bitmap(cols * cellW, rows * cellH))
                {
                    using (Graphics gr = Graphics.FromImage(small))
                    using (Px p = new Px(gr))
                    using (Font font = new Font("Consolas", 9, GraphicsUnit.Pixel))
                    using (Brush white = new SolidBrush(Color.FromArgb(255, 0xE8, 0xE8, 0xF0)))
                    {
                        gr.Clear(Color.FromArgb(255, 0x1C, 0x1E, 0x2A));
                        gr.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit;
                        HomeLayout lay = new HomeLayout(); lay.Theme = theme;
                        for (int s = 0; s < FloorStyles; s++)
                        {
                            int x = (s % cols) * cellW, y = (s / cols) * cellH;
                            Iso g = new Iso(p, x + cellW / 2, y + 4);
                            FloorLook look = new FloorLook(); look.Style = s; look.Tone = tone; look.Seed = 7;
                            FloorInk ink = InkOf(lay, look);
                            int wide = RunsThrough(s) ? 0 : 144;
                            FloorRaster(g, 0, 0, 3, 3, delegate(int u, int v) { return PatternAt(ink, look, u, v, wide, wide); });
                            gr.DrawString(s + " " + FloorNames[s], font, white, x + 4, y + cellH - 15);
                        }
                    }
                    Bitmap big = new Bitmap(small.Width * zoom, small.Height * zoom);
                    using (Graphics gr = Graphics.FromImage(big))
                    {
                        gr.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                        gr.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
                        gr.DrawImage(small, new Rectangle(0, 0, big.Width, big.Height), 0, 0, small.Width, small.Height, GraphicsUnit.Pixel);
                    }
                    return big;
                }
            }
            finally { Pal.Level = keepLevel; Pal.Warmth = keepWarm; }
        }
    }
}
