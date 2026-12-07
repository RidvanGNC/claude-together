// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // Dining table, chairs, stool and desk (the sizes, parts and places are in Homes/Model/HomePieces.Tables.cs). Painters work in
    // centimetres in the frame of the piece; see WorldArt.HomeKit.cs.
    static partial class WorldArt
    {
        static void PaintTables(HomeBrush b)
        {
            if (b.Is("back")) { b.Box(b.WoodDark, 3, 8, 1, 7, 46, b.H); b.Box(b.WoodDark, b.W - 8, b.W - 3, 1, 7, 46, b.H); b.Box(b.Wood, 3, b.W - 3, 1, 7, b.H - 14, b.H); return; }
            if (b.Is("seat"))
            {
                b.Box(b.Wood, 0, b.W, 8, b.D, 40, 46);
                foreach (double u in new[] { 2.0, b.W - 7 }) foreach (double v in new[] { 10.0, b.D - 7 }) b.Box(b.WoodDark, u, u + 5, v, v + 5, 0, 40);
                return;
            }
            b.Shadow();
            if (b.Piece.Kind == HomeThing.Stool) { b.Post(b.Wood, b.W / 2, b.D / 2, b.H - 6, 6, 17, 17); b.Post(b.Metal, b.W / 2, b.D / 2, 0, b.H - 6, 12, 4); return; }
            b.Box(b.WoodLight, 0, b.W, 0, b.D, b.H - 6, b.H);
            foreach (double u in new[] { 4.0, b.W - 11 }) foreach (double v in new[] { 4.0, b.D - 11 }) b.Box(b.WoodDark, u, u + 7, v, v + 7, 0, b.H - 6);
            if (b.Piece.Kind == HomeThing.Desk)
            {
                b.Box(b.Of(Ramp.Dark, 1), b.W / 2 - 28, b.W / 2 + 28, 10, 15, b.H + 8, b.H + 44);
                b.Box((b.State & 1) != 0 ? RMat.Lamp(0x486AA8) : b.Of(Ramp.Dark, 0), b.W / 2 - 25, b.W / 2 + 25, 15, 17, b.H + 11, b.H + 41);
                b.Box(b.Of(Ramp.Dark, 2), b.W / 2 - 4, b.W / 2 + 4, 10, 14, b.H, b.H + 8);
                b.Box(b.Of(Ramp.Slate, 1), b.W / 2 - 20, b.W / 2 + 20, 36, 50, b.H, b.H + 3);
            }
        }
    }
}
