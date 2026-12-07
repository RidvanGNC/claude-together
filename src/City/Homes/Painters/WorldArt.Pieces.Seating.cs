// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // Sofas, armchair and pouffe (the sizes, parts and places are in Homes/Model/HomePieces.Seating.cs). Painters work in
    // centimetres in the frame of the piece; see WorldArt.HomeKit.cs.
    static partial class WorldArt
    {
        static void PaintSeating(HomeBrush b)
        {
            bool arm = b.Piece.Kind == HomeThing.Armchair;
            double side = arm ? 15 : 18;
            if (b.Is("back")) { b.Box(b.FabricDark, 0, b.W, 0, 20, 0, b.H); return; }
            if (b.Is("arm-left")) { b.Box(b.FabricDark, 0, side, 20, arm ? 88 : 90, arm ? 0 : 44, 62); return; }
            if (b.Is("arm-right")) { b.Box(b.FabricDark, b.W - side, b.W, 20, arm ? 88 : 90, arm ? 0 : 44, 62); return; }
            if (b.Is("chaise")) { b.Box(b.WoodDark, 4, 81, 90, 166, 0, 12); b.Box(b.Fabric, 0, 85, 90, 170, 12, 44); return; }
            bool pouffe = b.Piece.Kind == HomeThing.Pouffe;
            double u0 = arm ? 15 : 0, u1 = arm ? 75 : b.W;
            double v0 = pouffe ? 0 : 20, v1 = pouffe ? b.D : arm ? 88 : 90;
            b.Shadow();
            b.Box(b.WoodDark, u0 + 4, u1 - 4, v0 + 2, v1 - 4, 0, 12);
            b.Box(b.Fabric, u0, u1, v0, v1, 12, 34);
            b.Box(b.FabricLight, u0 + 2, u1 - 2, v0 + 2, v1 - 2, 34, 44);
        }
    }
}
