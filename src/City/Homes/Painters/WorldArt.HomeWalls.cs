// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The walls of flats: the two far walls (a finish for each room along them, HomeRoom.Wall), the low walls between rooms, the near walls and the way in.
    static partial class WorldArt
    {
        // a door in a far wall (in an entrance the doors of the flats are drawn by the entrance file)
        static bool DoorWall(Iso g, Interior r, WallThing w)
        {
            if (w.Kind != HomeThing.Door) return false;
            if (r.Kind == InteriorKind.Entrance) { EntranceFlatDoor(g, r, w); return true; }
            HomeFlatDoor(g, r, w);
            return true;
        }

        static void HomeFlatDoor(Iso g, Interior r, WallThing w)
        {
            int cols = (int)Math.Round((w.B - w.A) * Iso.HW);
            WallPatch(g, w, w.A - 0.08, w.B + 0.08, w.Z0, w.Z1 + 2, C(Ramp.White, 2));
            WallPatch(g, w, w.A, w.B, w.Z0, w.Z1, C(w.Seed == 0 ? Ramp.Wood : Ramp.Terra, 1));
            WallPatch(g, w, w.A + 0.12, w.B - 0.12, w.Z0 + 3, w.Z0 + 14, C(Ramp.Wood, 2));
            WallPatch(g, w, w.A + 0.12, w.B - 0.12, w.Z0 + 17, w.Z1 - 3, C(Ramp.Wood, 2));
            WallPatch(g, w, w.B - 0.2, w.B - 0.14, w.Z0 + 15, w.Z0 + 17, C(Ramp.Yellow, 3));
            OnWall(g, w, (w.Seed + 1).ToString(), cols - 10, 3, C(Ramp.Dark, 1), 1);
        }

        /// <summary>The two far walls of a flat: true when drawn here (false leaves the plain walls of every room).</summary>
        static bool HomeFarWalls(Iso g, Interior r) { return false; }

        /// <summary>The near walls and the front door of a flat or an entrance: true when drawn here.</summary>
        static bool HomeNearWalls(List<Item> items, Iso g, InteriorLife life, double opened) { return false; }

        /// <summary>A low wall between two rooms of a flat (a thing of the room, so people pass in front of and behind it).</summary>
        static Sprite MakePartition(Interior r, RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            RayScene s = new RayScene(); s.LaterWins = true;
            Ramp[] wall = { Ramp.Cream, Ramp.Sand, Ramp.Stone, Ramp.Cream };
            s.Box(RMat.Of(wall[Math.Abs(t.Seed) % wall.Length]), 0, w, 0, v, 0, h - 1.5);
            s.Box(RMat.Of(Ramp.Wood, -1), -0.3, w + 0.3, -0.3, v + 0.3, h - 1.5, h);
            return s.Render(true);
        }
    }
}
