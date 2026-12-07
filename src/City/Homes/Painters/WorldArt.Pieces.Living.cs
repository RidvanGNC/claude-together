// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // Television, tables, lamp, plants, fireplace and rug (the sizes, parts and places are in Homes/Model/HomePieces.Living.cs). Painters work in
    // centimetres in the frame of the piece; see WorldArt.HomeKit.cs.
    static partial class WorldArt
    {
        // what hangs on the far walls of any room: pictures, the clock, radiators (heights in HomeScale)
        static bool LivingWall(Iso g, Interior r, WallThing w)
        {
            switch (w.Kind)
            {
                case HomeThing.Picture:
                    {
                        WallPatch(g, w, w.A - 0.06, w.B + 0.06, w.Z0 - 1, w.Z1 + 1, C(Ramp.Wood, 1));
                        Ramp sky = HomeFabrics[Math.Abs(w.Seed) % HomeFabrics.Length];
                        WallPatch(g, w, w.A, w.B, w.Z0, w.Z1, C(Ramp.Cream, 3));
                        WallPatch(g, w, w.A + 0.05, w.B - 0.05, w.Z0 + 1, w.Z0 + (w.Z1 - w.Z0) * 0.55, C(sky, 2));
                        WallPatch(g, w, w.A + 0.05, w.B - 0.05, w.Z0 + (w.Z1 - w.Z0) * 0.55, w.Z1 - 1, C(Ramp.Leaf, 2));
                        return true;
                    }
                case HomeThing.Clock:
                    WallPatch(g, w, w.A, w.B, w.Z0, w.Z1, C(Ramp.Wood, 0));
                    WallPatch(g, w, w.A + 0.04, w.B - 0.04, w.Z0 + 1, w.Z1 - 1, C(Ramp.White, 3));
                    return true;
                case HomeThing.Radiator:
                    WallPatch(g, w, w.A, w.B, w.Z0, w.Z1, C(Ramp.White, 2));
                    return true;
                default: return false;
            }
        }

        static void LivingLive(Px p, Iso g, InteriorLife life, AnimFrame f)
        {
            foreach (WallThing w in life.Room.Walls) if (w.Kind == HomeThing.Clock) ClockHands(p, g, w, f.Hour);
        }

        static void PaintLiving(HomeBrush b)
        {
            if (b.Piece.Kind == HomeThing.Rug)
            {
                b.Box(b.FabricDark, 0, b.W, 0, b.D, 0, 0.6);
                b.Box(b.Linen, 10, b.W - 10, 10, b.D - 10, 0, 0.8);
                b.Box(b.Fabric, 18, b.W - 18, 18, b.D - 18, 0, 1);
                return;
            }
            b.Shadow();
            switch (b.Piece.Kind)
            {
                case HomeThing.Tv:
                    b.Box(b.Wood, 0, b.W, 0, b.D, 8, 48); b.Box(b.WoodDark, 4, b.W - 4, b.D - 1, b.D + 0.5, 14, 42);
                    foreach (double u in new[] { 6.0, b.W - 12 }) b.Box(b.WoodDark, u, u + 6, 6, b.D - 6, 0, 8);
                    b.Box(b.Of(Ramp.Dark, 2), b.W / 2 - 10, b.W / 2 + 10, 14, 28, 48, 54);
                    b.Box(b.Of(Ramp.Dark, 1), 22, b.W - 22, 18, 24, 52, b.H);
                    b.Box((b.State & 1) != 0 ? RMat.Lamp(0x6A90D8) : b.Of(Ramp.Dark, 0), 26, b.W - 26, 24, 25.5, 56, b.H - 4);
                    break;
                case HomeThing.CoffeeTable:
                    b.Box(b.Wood, 0, b.W, 0, b.D, b.H - 6, b.H);
                    foreach (double u in new[] { 4.0, b.W - 9 }) foreach (double v in new[] { 4.0, b.D - 9 }) b.Box(b.WoodDark, u, u + 5, v, v + 5, 0, b.H - 6);
                    b.Box(b.Accent, 20, 52, 18, 40, b.H, b.H + 5);
                    break;
                case HomeThing.SideTable:
                    b.Post(b.Wood, b.W / 2, b.D / 2, b.H - 5, 5, 22, 22); b.Post(b.WoodDark, b.W / 2, b.D / 2, 0, b.H - 5, 8, 4);
                    break;
                case HomeThing.Lamp:
                    b.Post(b.Of(Ramp.Dark, 1), b.W / 2, b.D / 2, 0, 5, 18, 14); b.Post(b.Metal, b.W / 2, b.D / 2, 5, 125, 2.5, 2.5);
                    b.Post(b.Night ? RMat.Lamp(0xFFE0A0) : b.Of(Ramp.Cream, 2), b.W / 2, b.D / 2, 128, 36, 20, 12);
                    break;
                case HomeThing.Plant:
                    b.Post(b.Of(Ramp.Terra, 1), b.W / 2, b.D / 2, 0, 38, 14, 20);
                    b.Ball(b.Of(Ramp.Leaf, 1), b.W / 2, b.D / 2, 62, 24); b.Ball(b.Of(Ramp.Pine, 1), b.W / 2 - 8, b.D / 2 + 8, 82, 18); b.Ball(b.Of(Ramp.Leaf, 2), b.W / 2 + 8, b.D / 2 - 4, 94, 15);
                    break;
                case HomeThing.Fireplace:
                    b.Box(b.Of(Ramp.Brick), 0, b.W, 0, b.D, 0, b.H - 8); b.Box(b.WoodDark, -3, b.W + 3, 0, b.D + 3, b.H - 8, b.H);
                    b.Box(b.Of(Ramp.Dark, 0), 28, b.W - 28, b.D - 1, b.D + 0.5, 8, 62);
                    if ((b.State & 1) != 0) { b.Box(RMat.Lamp(0xFF9030), 46, b.W - 46, b.D, b.D + 1, 10, 34); b.Box(RMat.Lamp(0xFFD060), 56, b.W - 56, b.D + 0.5, b.D + 1.4, 10, 24); }
                    break;
            }
        }
    }
}
