// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // Beds, the cot and the bedside table (the sizes, parts and places are in Homes/Model/HomePieces.Beds.cs). Painters work in
    // centimetres in the frame of the piece; see WorldArt.HomeKit.cs.
    static partial class WorldArt
    {
        static void PaintBeds(HomeBrush b)
        {
            if (b.Piece.Kind == HomeThing.Nightstand)
            {
                b.Box(b.Wood, 0, b.W, 0, b.D, 0, 55);
                b.Box(b.WoodDark, 4, b.W - 4, b.D - 2, b.D, 12, 48);
                b.Box(b.Metal, b.W / 2 - 2, b.W / 2 + 2, b.D / 2 - 2, b.D / 2 + 2, 55, 70);
                b.Post(b.Of(Ramp.Cream, 2), b.W / 2, b.D / 2, 68, 20, 16, 10);
                return;
            }
            if (b.Piece.Kind == HomeThing.Crib)
            {
                b.Box(b.WoodLight, 0, b.W, 0, b.D, 25, 38);
                for (double u = 0; u < b.W; u += 14) { b.Box(b.Wood, u, u + 4, 0, 4, 0, 95); b.Box(b.Wood, u, u + 4, b.D - 4, b.D, 0, 95); }
                for (double v = 0; v < b.D; v += 14) { b.Box(b.Wood, 0, 4, v, v + 4, 0, 95); b.Box(b.Wood, b.W - 4, b.W, v, v + 4, 0, 95); }
                return;
            }
            double top = b.Piece.Kind == HomeThing.Bed ? 50 : b.Piece.Kind == HomeThing.SingleBed ? 46 : 36;
            if (b.Is("headboard")) { b.Box(b.WoodDark, 0, b.W, 0, 10, 0, b.H); return; }
            if (b.Is("frame") || b.Is("lower"))
            {
                b.Shadow();
                b.Box(b.WoodDark, 0, b.W, 10, b.D, 0, top - 22);
                b.Box(b.Linen, 3, b.W - 3, 10, b.D - 3, top - 22, top);
                b.Box(b.Of(Ramp.White), 10, b.W - 10, 14, 50, top, top + 8);
                return;
            }
            if (b.Is("upper")) { b.Box(b.WoodDark, 0, b.W, 8, b.D, 110, 122); b.Box(b.Linen, 3, b.W - 3, 10, b.D - 3, 122, 130); return; }
            double z = b.Is("upper-blanket") ? 130 : top;
            double from = 70;
            b.Box(b.Fabric, 1, b.W - 1, from, b.D, z, z + 6);
            b.Box(b.FabricLight, 1, b.W - 1, from, from + 14, z + 6, z + 9);
            for (int side = 0; side < b.Piece.Places.Count; side++)          // a rise where somebody lies under it
                if ((b.State & (1 << side)) != 0) b.Box(b.Fabric, b.Piece.Places[side].U - 22, b.Piece.Places[side].U + 22, from + 6, b.D - 20, z + 6, z + 18);
        }
    }
}
