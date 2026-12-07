// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The entrance of a block: its floor and far walls, stair, lift, mailboxes, porter and bench (the sizes, parts and places are in Homes/Model/HomePieces.Entrance.cs). Painters work in
    // centimetres in the frame of the piece; see WorldArt.HomeKit.cs.
    static partial class WorldArt
    {
        /// <summary>The floor of the entrance hall: marble squares and a runner from the door.</summary>
        static void EntranceFloor(Iso g, Interior r)
        {
            for (int i = 0; i < r.W; i++)
                for (int j = 0; j < r.D; j++)
                    g.Top(i, j, 0, Math.Min(1.0, r.W - i), Math.Min(1.0, r.D - j), C((i + j) % 2 == 0 ? Ramp.Cream : Ramp.Stone, 3));
            g.Top(r.DoorFrom, 2.4, 0, r.DoorTo - r.DoorFrom, r.D - 2.4, C(Ramp.Red, 0));
            g.Top(r.DoorFrom + 0.12, 2.5, 0, r.DoorTo - r.DoorFrom - 0.24, r.D - 2.62, C(Ramp.Red, 1));
            g.Top(r.DoorFrom, r.D - 0.8, 0, r.DoorTo - r.DoorFrom, 0.8, C(Ramp.Dark, 2));
        }

        /// <summary>The far walls of the entrance: true when drawn here.</summary>
        static bool EntranceFarWall(Iso g, Interior r) { return false; }

        // a door of a flat as seen in the entrance or on a landing: Seed tells the number on it
        static void EntranceFlatDoor(Iso g, Interior r, WallThing w) { HomeFlatDoor(g, r, w); }

        // what hangs on the walls of an entrance: the notice board, the sign, the bells of the door phone
        static bool EntranceWall(Iso g, Interior r, WallThing w)
        {
            int cols = (int)Math.Round((w.B - w.A) * Iso.HW);
            switch (w.Kind)
            {
                case HomeThing.Notice:
                    WallPatch(g, w, w.A - 0.05, w.B + 0.05, w.Z0 - 1, w.Z1 + 1, C(Ramp.Wood, 1));
                    WallPatch(g, w, w.A, w.B, w.Z0, w.Z1, C(Ramp.Sand, 2));
                    for (int k = 0; k < 4; k++) WallPatch(g, w, w.A + 0.12 + (k % 2) * 0.62, w.A + 0.5 + (k % 2) * 0.62, w.Z0 + 2 + (k / 2) * 7, w.Z0 + 8 + (k / 2) * 7, C(k % 2 == 0 ? Ramp.White : Ramp.Yellow, 3));
                    return true;
                case HomeThing.SignBoard:
                    {
                        WallPatch(g, w, w.A, w.B, w.Z0, w.Z1, C(Ramp.Pine, 1));
                        WallPatch(g, w, w.A + 0.05, w.B - 0.05, w.Z0 + 1, w.Z1 - 1, C(Ramp.Pine, 0));
                        string text = Loc.T("HOME");
                        OnWall(g, w, text, (cols - PixelFont.Width(text) * 2) / 2, 3, C(Ramp.Yellow, 3), 2);
                        return true;
                    }
                case HomeThing.Intercom:
                    WallPatch(g, w, w.A, w.B, w.Z0, w.Z1, C(Ramp.Steel, 2));
                    return true;
                default: return false;
            }
        }

        static void EntranceLive(Px p, Iso g, InteriorLife life, AnimFrame f) { }

        static void PaintEntranceThing(HomeBrush b)
        {
            b.Shadow();
            switch (b.Piece.Kind)
            {
                case HomeThing.Mailboxes:
                    b.Box(b.Of(Ramp.Steel, -1), 0, b.W, 0, b.D, 50, b.H);
                    for (double u = 5; u < b.W - 20; u += 24)
                        for (double z = 56; z < b.H - 22; z += 25)
                        {
                            b.Box(b.Of(Ramp.Steel), u, u + 20, b.D - 1, b.D + 0.5, z, z + 21);
                            b.Box(b.Of(Ramp.Dark, 1), u + 4, u + 16, b.D, b.D + 1, z + 13, z + 15);
                            b.Box(b.Of(Ramp.Yellow, 2), u + 7, u + 13, b.D, b.D + 1, z + 4, z + 8);
                        }
                    break;
                case HomeThing.Reception:
                    b.Box(b.WoodDark, 0, b.W, 0, b.D, 0, b.H - 6); b.Box(b.Wood, -3, b.W + 3, -3, b.D + 3, b.H - 6, b.H);
                    b.Box(b.Of(Ramp.Dark, 1), b.W - 60, b.W - 22, 8, 14, b.H, b.H + 30); b.Box(RMat.Lamp(0x486AA8), b.W - 57, b.W - 25, 14, 16, b.H + 3, b.H + 27);
                    break;
                case HomeThing.Bench:
                    b.Box(b.Wood, 0, b.W, 0, b.D, 38, 45);
                    foreach (double u in new[] { 8.0, b.W - 14 }) b.Box(b.WoodDark, u, u + 6, 6, b.D - 6, 0, 38);
                    break;
            }
        }

        // the stair and the lift of the entrance (not catalogue pieces)
        static Sprite MakeEntranceThing(Interior r, RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            RayScene s = new RayScene(); s.LaterWins = true;
            RMat dark = RMat.Of(Ramp.Dark, 1);
            if (t.Kind == HomeThing.Stairs)
            {
                int steps = 12;
                s.Box(RMat.Of(Ramp.Concrete, -1), 0, w, 0, v, 0, 2);
                for (int k = 0; k < steps; k++)
                {
                    double a0 = w - 1 - (k + 1) * (w - 2) / steps, a1 = w - 1 - k * (w - 2) / steps;
                    s.Box(RMat.Of(Ramp.Stone, k % 2), a0, a1, 0.5, v - 3, 0, 2 + (k + 1) * (h - 2) / steps);
                }
                s.Box(RMat.Of(Ramp.Steel), 0, w, v - 2.4, v - 1.6, 2, 12);
                s.Box(RMat.Of(Ramp.Wood, -1), 0, w, v - 2.6, v - 1.4, 11, 12.6);
            }
            else if (t.Kind == HomeThing.Lift)
            {
                s.Box(RMat.Of(Ramp.Steel, -1), 0, w, 0, v, 0, h);
                s.Box(RMat.Of(Ramp.Steel, 1), 1.4, w - 1.4, v - 0.4, v, 1, h - 4);
                s.Box(dark, w / 2 - 0.3, w / 2 + 0.3, v - 0.5, v + 0.1, 1, h - 4);
                s.Box(RMat.Lamp(0xFFD070), w / 2 - 2, w / 2 + 2, v - 0.4, v + 0.2, h - 3.2, h - 2.4);
            }
            else s.Box(RMat.Of(Ramp.Stone), 0, w, 0, v, 0, Math.Max(1, h));
            return s.Render(true);
        }
    }
}
