// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // Counters, cooker, sink, fridge, dishwasher and island (the sizes, parts and places are in Homes/Model/HomePieces.Kitchen.cs). Painters work in
    // centimetres in the frame of the piece; see WorldArt.HomeKit.cs.
    static partial class WorldArt
    {
        // what hangs on the far walls in a kitchen: wall cupboards, the hood over the cooker, shelves (heights in HomeScale)
        static bool KitchenWall(Iso g, Interior r, WallThing w)
        {
            if (w.Kind != HomeThing.WallCabinet && w.Kind != HomeThing.Hood && w.Kind != HomeThing.WallShelf) return false;
            WallPatch(g, w, w.A, w.B, w.Z0, w.Z1, C(w.Kind == HomeThing.Hood ? Ramp.Steel : Ramp.Wood, 2));
            return true;
        }

        static void KitchenLive(Px p, Iso g, InteriorLife life, AnimFrame f) { }

        static void PaintKitchen(HomeBrush b)
        {
            b.Shadow();
            if (b.Piece.Kind == HomeThing.Fridge)
            {
                b.Box(b.Of(Ramp.White), 0, b.W, 0, b.D, 0, b.H);
                b.Box(b.Of(Ramp.Steel, 1), 1, b.W - 1, b.D - 1, b.D + 0.5, 118, 121);
                b.Box(b.Metal, 8, 13, b.D, b.D + 4, 128, 170); b.Box(b.Metal, 8, 13, b.D, b.D + 4, 60, 108);
                return;
            }
            b.Box(b.Front_, 0, b.W, 0, b.D - 2, 8, b.H - 5);
            b.Box(b.Of(Ramp.Dark, 2), 3, b.W - 3, 0, b.D - 8, 0, 8);
            b.Box(b.Of(Ramp.Stone, 1), 0, b.W, 0, b.D, b.H - 5, b.H);
            b.Box(b.Metal, b.W / 2 - 12, b.W / 2 + 12, b.D - 2, b.D + 2, b.H - 18, b.H - 15);
            if (b.Piece.Kind == HomeThing.Stove)
            {
                b.Box(b.Of(Ramp.Dark, 1), 4, b.W - 4, 6, b.D - 8, b.H, b.H + 1.5);
                foreach (double u in new[] { b.W * 0.3, b.W * 0.7 }) foreach (double v in new[] { 20.0, 42.0 }) b.Post((b.State & 1) != 0 && v > 30 ? RMat.Lamp(0xFF8030) : b.Of(Ramp.Dark, 2), u, v, b.H + 1, 2, 9, 9);
                b.Box(b.Of(Ramp.Dark, 1), 8, b.W - 8, b.D - 2, b.D + 0.4, 18, 62);
            }
            else if (b.Piece.Kind == HomeThing.Sink)
            {
                b.Box(b.Metal, 14, b.W - 14, 14, b.D - 10, b.H, b.H + 1.5);
                b.Box(b.Of(Ramp.Steel, -1), 18, b.W - 18, 18, b.D - 14, b.H + 1, b.H + 2);
                b.Box(b.Metal, b.W / 2 - 2, b.W / 2 + 2, 6, 10, b.H, b.H + 24); b.Box(b.Metal, b.W / 2 - 2, b.W / 2 + 2, 6, 24, b.H + 20, b.H + 24);
                if ((b.State & 1) != 0) b.Box(RMat.Glassy(1), b.W / 2 - 1, b.W / 2 + 1, 21, 23, b.H + 2, b.H + 20);
            }
        }
    }
}
