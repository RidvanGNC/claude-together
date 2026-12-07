// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // Wardrobe, shelves, chest of drawers and the things of the hall (the sizes, parts and places are in Homes/Model/HomePieces.Storage.cs). Painters work in
    // centimetres in the frame of the piece; see WorldArt.HomeKit.cs.
    static partial class WorldArt
    {
        static void PaintStorage(HomeBrush b)
        {
            b.Shadow();
            if (b.Piece.Kind == HomeThing.CoatStand) { b.Post(b.WoodDark, b.W / 2, b.D / 2, 0, b.H, 3, 3); b.Box(b.WoodDark, 4, b.W - 4, b.D / 2 - 2, b.D / 2 + 2, 160, 164); return; }
            b.Box(b.Wood, 0, b.W, 0, b.D, 0, b.H);
            b.Box(b.WoodDark, 0, b.W, 0, b.D, b.H - 4, b.H);
            if (b.Piece.Kind == HomeThing.Shelf)
            {
                for (double z = 20; z < b.H - 30; z += 40)
                {
                    b.Box(b.WoodDark, 5, b.W - 5, b.D - 1, b.D + 0.5, z, z + 32);
                    for (double u = 8; u < b.W - 14; u += 9) b.Box(b.Of(HomeFabrics[Math.Abs((int)(u + z) + b.Seed) % HomeFabrics.Length]), u, u + 7, b.D - 6, b.D + 1, z + 2, z + 24 + (u % 3) * 3);
                }
                return;
            }
            b.Box(b.WoodDark, 3, b.W - 3, b.D - 1, b.D + 0.6, 6, b.H - 8);
            b.Box(b.Wood, b.W / 2 - 1, b.W / 2 + 1, b.D - 1, b.D + 1.2, 6, b.H - 8);
            b.Box(b.Metal, b.W / 2 - 9, b.W / 2 - 5, b.D, b.D + 3, b.H / 2 - 8, b.H / 2 + 8);
            b.Box(b.Metal, b.W / 2 + 5, b.W / 2 + 9, b.D, b.D + 3, b.H / 2 - 8, b.H / 2 + 8);
        }
    }
}
