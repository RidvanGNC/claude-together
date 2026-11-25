// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>The colour ramps of the city. Every ramp has four tones: 0 shadow, 1 shade (walls turned from the light), 2 base (walls in the light), 3 light (tops and edges).</summary>
    enum Ramp { Grass, Leaf, Pine, Autumn, Asphalt, Concrete, Brick, Cream, Stone, Slate, Terra, Wood, Water, Glass, Steel, Red, Blue, Yellow, Green, Orange, White, Dark, Sand, Sea }

    /// <summary>
    /// The one palette of the city: 24 ramps of 4 tones (96 colours) and a few fixed lights. Everything in the city is drawn from it; the time of
    /// day moves all the tones together (bluer and darker at night, orange in the evening), so the picture stays one picture.
    /// </summary>
    static class Pal
    {
        static readonly int[][] T =
        {
            new[] { 0x3A6B35, 0x4C8441, 0x5F9C48, 0x7BB556 },     // Grass
            new[] { 0x1F4D2E, 0x2D6B3B, 0x3F8C49, 0x62B05A },     // Leaf
            new[] { 0x153A2B, 0x1E5A3E, 0x2B7A53, 0x45996B },     // Pine
            new[] { 0x7A2E1E, 0xA8472A, 0xD0682E, 0xEE9A3C },     // Autumn
            new[] { 0x2A2E37, 0x3A3F4A, 0x4A4F5A, 0x606674 },     // Asphalt
            new[] { 0x8E8A80, 0xAAA598, 0xC6C1B4, 0xDDD8CB },     // Concrete
            new[] { 0x5A281F, 0x84382C, 0xB05642, 0xCF7C5C },     // Brick
            new[] { 0x9A8866, 0xC2AD84, 0xE2CFA6, 0xF3E5C2 },     // Cream
            new[] { 0x4A4E58, 0x6A6F7C, 0x8E93A0, 0xB4B9C4 },     // Stone
            new[] { 0x242638, 0x34384E, 0x4A4F6C, 0x696F92 },     // Slate
            new[] { 0x56211E, 0x7E3228, 0xA64638, 0xCB664E },     // Terra
            new[] { 0x3A2818, 0x5B4026, 0x7E5836, 0xA27A4C },     // Wood
            new[] { 0x1F4F7A, 0x2F70A4, 0x4A92C6, 0x7CB8E0 },     // Water
            new[] { 0x264462, 0x3C6B92, 0x5C94BA, 0x8EC0DE },     // Glass
            new[] { 0x383E46, 0x58606A, 0x7C8692, 0xA6B0BC },     // Steel
            new[] { 0x56141E, 0x8A202E, 0xBA3040, 0xE2525A },     // Red
            new[] { 0x1C2C66, 0x2C48A0, 0x3F68CC, 0x6C96E6 },     // Blue
            new[] { 0x866610, 0xBC9020, 0xEEC030, 0xF8DE68 },     // Yellow
            new[] { 0x18482E, 0x24704A, 0x38A068, 0x62CC8C },     // Green
            new[] { 0x7A300E, 0xB04A16, 0xE07020, 0xF69C44 },     // Orange
            new[] { 0x888C96, 0xB2B6C2, 0xD8DCE4, 0xF4F6FA },     // White
            new[] { 0x0C0E12, 0x16181E, 0x22262E, 0x363C48 },     // Dark
            new[] { 0xA38B58, 0xC6AE78, 0xE8D49E, 0xF6E8BE },     // Sand
            new[] { 0x0E4F66, 0x187690, 0x2C9FB4, 0x62CCD2 },     // Sea
        };

        public static double Level = 1.0, Warmth = 0.0;

        public static int Raw(Ramp r, int tone) { return T[(int)r][Math.Max(0, Math.Min(3, tone))]; }

        /// <summary>The colour at this time of day.</summary>
        public static int C(Ramp r, int tone) { return Shift(Raw(r, tone)); }

        /// <summary>Any colour moved the way the palette moves with the light.</summary>
        public static int Shift(int rgb) { return Outdoor.Dim(Outdoor.Mix(rgb, 0xFFB070, Warmth * 0.3), Level); }

        public static int Light(int rgb, double t) { return Outdoor.Mix(rgb, 0xFFFFFF, t); }
        public static int Shade(int rgb, double t) { return Outdoor.Mix(rgb, 0x000000, t); }

        /// <summary>Colours that give light themselves (windows at night, signs, lamps): they are not darkened.</summary>
        public static readonly int WarmLight = 0xFFE3A0, WarmLightDeep = 0xF0B860, LampLight = 0xFFF0B8, NeonRed = 0xFF5A4A, NeonGreen = 0x5CFFA0, NeonBlue = 0x6CC8FF, NeonYellow = 0xFFE860, NeonWhite = 0xFFF4E0;

        public static bool Night { get { return Level < 0.55; } }
    }
}
