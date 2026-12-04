// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ClaudeTogether
{
    // The people of the city.
    static partial class WorldArt
    {
        // ---------- people ----------

        /// <summary>
        /// A person of the city for a number, in the clothes of a sort (see <see cref="Casting"/>): facing the way (di, dj), walking by the way walked (tiles) or
        /// standing. (fx, fy) is the ground between the feet.
        /// </summary>
        static void Citizen(Px p, int style, int kind, int fx, int fy, double di, double dj, double walked, bool walking)
        {
            Walker(p, Casting.Of(style, kind), fx, fy, di, dj, walked, walking ? PoseKind.Walk : PoseKind.Stand);
        }

        /// <summary>Somebody who stands, walks or runs in the street.</summary>
        static void Walker(Px p, CharacterLook look, int fx, int fy, double di, double dj, double walked, PoseKind pose)
        {
            DrawFigure(p, look, pose, pose == PoseKind.Stand ? 0 : Posing.FrameAt(pose, walked, 0), Posing.Heading(di, dj), fx, fy, true);
        }
    }
}
