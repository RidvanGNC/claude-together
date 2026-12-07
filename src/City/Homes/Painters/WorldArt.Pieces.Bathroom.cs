// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // Bathtub, shower, toilet, washbasin and washing machine (the sizes, parts and places are in Homes/Model/HomePieces.Bathroom.cs). Painters work in
    // centimetres in the frame of the piece; see WorldArt.HomeKit.cs.
    static partial class WorldArt
    {
        // what hangs on the far walls in a bathroom: the mirror and the towel rail (heights in HomeScale)
        static bool BathroomWall(Iso g, Interior r, WallThing w)
        {
            if (w.Kind != HomeThing.WallMirror && w.Kind != HomeThing.TowelRail) return false;
            WallPatch(g, w, w.A, w.B, w.Z0, w.Z1, C(w.Kind == HomeThing.WallMirror ? Ramp.Glass : Ramp.Steel, 2));
            return true;
        }

        static void BathroomLive(Px p, Iso g, InteriorLife life, AnimFrame f) { }

        static void PaintBathroom(HomeBrush b)
        {
            b.Shadow();
            bool used = (b.State & 1) != 0;
            RMat white = b.Of(Ramp.White);
            if (b.Piece.Kind == HomeThing.Bath)
            {
                // a hollow tub: floor and four sides; water only while somebody uses it
                b.Box(white, 0, b.W, 0, b.D, 0, 20);
                b.Box(white, 0, b.W, 0, 7, 20, b.H); b.Box(white, 0, b.W, b.D - 7, b.D, 20, b.H);
                b.Box(white, 0, 7, 7, b.D - 7, 20, b.H); b.Box(white, b.W - 7, b.W, 7, b.D - 7, 20, b.H);
                if (used) b.Box(b.Of(Ramp.Water, 1), 7, b.W - 7, 7, b.D - 7, 20, 40);
                b.Box(b.Metal, b.W - 18, b.W - 12, 1, 5, b.H, b.H + 18); b.Box(b.Metal, b.W - 18, b.W - 12, 1, 18, b.H + 15, b.H + 18);
                return;
            }
            if (b.Piece.Kind == HomeThing.Shower)
            {
                b.Box(white, 0, b.W, 0, b.D, 0, 10);
                b.Box(b.Metal, 0, 4, 0, 4, 10, b.H); b.Box(b.Metal, b.W - 4, b.W, 0, 4, 10, b.H); b.Box(b.Metal, 0, 4, b.D - 4, b.D, 10, b.H); b.Box(b.Metal, b.W - 4, b.W, b.D - 4, b.D, 10, b.H);
                b.Box(b.Metal, 0, b.W, 0, 3, b.H - 4, b.H);
                if (used) for (double u = 30; u < 62; u += 8) b.Box(RMat.Glassy(1), u, u + 1.5, 18, 19.5, 40, b.H - 10);
                return;
            }
            if (b.Piece.Kind == HomeThing.Toilet)
            {
                b.Box(white, 2, b.W - 2, 0, 18, 38, b.H);
                b.Box(b.Of(Ramp.White, -1), 8, b.W - 8, 20, b.D - 14, 0, 28);
                b.Post(white, b.W / 2, b.D - 24, 28, 14, 15, 19);
                b.Box(b.Metal, b.W / 2 - 5, b.W / 2 + 5, 8, 12, b.H, b.H + 3);
                return;
            }
            if (b.Piece.Kind == HomeThing.Basin)
            {
                b.Box(b.Front_, 2, b.W - 2, 0, b.D - 6, 0, b.H - 16);
                b.Box(white, 0, b.W, 0, b.D, b.H - 16, b.H - 8);
                b.Box(white, 0, b.W, 0, 8, b.H - 8, b.H); b.Box(white, 0, b.W, b.D - 8, b.D, b.H - 8, b.H);
                b.Box(white, 0, 8, 8, b.D - 8, b.H - 8, b.H); b.Box(white, b.W - 8, b.W, 8, b.D - 8, b.H - 8, b.H);
                b.Box(b.Metal, b.W / 2 - 2, b.W / 2 + 2, 2, 7, b.H, b.H + 14); b.Box(b.Metal, b.W / 2 - 2, b.W / 2 + 2, 2, 18, b.H + 11, b.H + 14);
                if (used) b.Box(RMat.Glassy(1), b.W / 2 - 1, b.W / 2 + 1, 16, 18, b.H - 8, b.H + 11);
                return;
            }
            b.Box(white, 0, b.W, 0, b.D, 0, b.H);                // the washing machine
            b.Box(b.Of(Ramp.Steel, 1), b.W / 2 - 20, b.W / 2 + 20, b.D - 1, b.D + 0.6, 18, 58);
            b.Box(used ? RMat.Lamp(0x7FB0E0) : b.Of(Ramp.Dark, 2), b.W / 2 - 14, b.W / 2 + 14, b.D, b.D + 1, 24, 52);
            b.Box(b.Of(Ramp.Dark, 1), 6, 24, b.D - 1, b.D + 0.6, b.H - 12, b.H - 4);
        }
    }
}
