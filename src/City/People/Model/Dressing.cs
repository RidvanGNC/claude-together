// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>What the clothes of a person make of the parts of the body: the colour of each part (-1 is bare skin) and what else they need.</summary>
    sealed class Dressing
    {
        public int Thigh = -1, Shin = -1, Shoe = -1, Seat = -1, Body = -1, UpperArm = -1, ForeArm = -1;
        public double LegRoom = 1.0;                // wide trousers are thicker than the leg
        public bool HidesHair;                      // a scarf or a helmet
    }

    sealed partial class CharacterLook
    {
        string WornKey { get { return ""; } }
    }

    static partial class FigureBuilder
    {
        static Dressing DressingOf(CharacterLook look) { return new Dressing(); }

        static void Wear(Figure f, BodyShape b, Skeleton k, CharacterLook look, Dressing d) { }
    }
}
