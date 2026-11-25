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
        /// A person of the city: the very same little worker as in the office (big head, round belly, short legs), seen from the side while walking
        /// toward the street and from behind while walking away. (fx, fy) is the middle of the feet. kind: 0 a citizen, 1 a refuse collector, 2 the cleaner.
        /// </summary>
        static void Citizen(Px p, int style, int kind, int fx, int fy, double di, double dj, double walked, bool walking)
        {
            Facing face;
            if (di < 0 || dj < 0) face = Facing.Up;
            else face = di > 0 ? Facing.Right : Facing.Left;
            if (di == 0 && dj == 0) face = Facing.Down;
            FloorNpc.DrawCitizen(p, style, kind, fx, fy, face, walking ? (int)(walked * 2.6) % 4 : 0);
        }
    }
}
