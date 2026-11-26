// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ClaudeTogether
{
    // Buildings: reliefs that stand out of the walls.
    static partial class WorldArt
    {
        // ---------- reliefs: things that stand out of the walls ----------

        /// <summary>
        /// A frame for a window, drawn once for each size and wall: a lintel above, a sill below that stands out further, and a jamb at each side. The
        /// model's u runs along the wall, v out of it, z up; its origin is the bottom left corner of the window.
        /// </summary>
        static Sprite MakeWindowFrame(bool left, int ww, int hh)
        {
            RayScene s = new RayScene();
            if (left) s.Xf = delegate(double u, double v, double z) { return new[] { u, v, z }; };
            else s.Xf = delegate(double u, double v, double z) { return new[] { v, -u, z }; };
            RMat trim = RMat.Of(Ramp.White); trim.NoOutline = true;
            RMat under = RMat.Of(Ramp.White, -1); under.NoOutline = true;
            s.Box(trim, -1.6, ww + 1.6, 0, 1.9, hh, hh + 2.4);
            s.Box(under, -1.1, ww + 1.1, 0, 1.2, hh - 0.2, hh);
            s.Box(trim, -1.3, ww + 1.3, 0, 2.5, -1.9, 0);
            s.Box(trim, -1.2, 0.3, 0, 1.2, 0, hh);
            s.Box(trim, ww - 0.3, ww + 1.2, 0, 1.2, 0, hh);
            return s.Render(false);
        }

        /// <summary>The same for a door: jambs, a lintel and a small cornice over it.</summary>
        static Sprite MakeDoorFrame(int ww, int hh)
        {
            RayScene s = new RayScene();
            s.Xf = delegate(double u, double v, double z) { return new[] { u, v, z }; };
            RMat trim = RMat.Of(Ramp.White); trim.NoOutline = true;
            s.Box(trim, -1.8, 0.4, 0, 1.6, 0, hh);
            s.Box(trim, ww - 0.4, ww + 1.8, 0, 1.6, 0, hh);
            s.Box(trim, -2.2, ww + 2.2, 0, 2.0, hh, hh + 2.2);
            s.Box(trim, -3.0, ww + 3.0, 0, 3.0, hh + 2.2, hh + 3.6);
            return s.Render(false);
        }

        /// <summary>
        /// Puts a relief on a wall. A relief is part of the picture of its building, so it must be in the light the building is painted for: one kept from another time of day is made
        /// again at once (it is tiny), never taken as it is because the time for sprites has run out.
        /// </summary>
        static void BlitRelief(Iso g, string key, Func<Sprite> make, int x, int y)
        {
            Sprite sp;
            if (!sprites.TryGetValue(key, out sp) || sp.Step != cacheStep)
            {
                if (sp != null) sp.Free();
                sp = make(); sp.Step = cacheStep; sprites[key] = sp;
            }
            g.P.G.DrawImageUnscaled(sp.Bmp, x - sp.Ax, y - sp.Ay);
        }

        /// <summary>
        /// What stands out of the walls of a building: a plinth, a belt of stone between the floors, ribs between the windows, stones at the corners and a
        /// cornice under the roof. Drawn as solids in the light and shade of the walls; <paramref name="ribsL"/> and <paramref name="ribsR"/> are the numbers of
        /// equal parts the two walls are divided into by ribs (0 for none).
        /// </summary>
        static void WallRelief(Iso g, CityBuilding b, double H, Ramp wall, int ribsL, int ribsR, bool cornice)
        {
            RayScene s = new RayScene();
            double W = b.W * Iso.HW, D = b.D * Iso.HW;
            RMat trim = RMat.Of(Ramp.White, -1); trim.NoOutline = true;
            RMat plinth = RMat.Of(Ramp.Stone, 1); plinth.NoOutline = true;
            RMat belt = RMat.Of(wall, 1); belt.NoOutline = true;
            for (int side = 0; side < 2; side++)
            {
                double len = side == 0 ? W : D;
                int ribs = side == 0 ? ribsL : ribsR;
                if (side == 0) s.Xf = delegate(double u, double v, double z) { return new[] { u, D + v, z }; };
                else s.Xf = delegate(double u, double v, double z) { return new[] { W + v, D - u, z }; };
                s.Box(plinth, -0.8, len + 0.8, 0, 1.5, 0, 3.5);
                for (int f = 1; f < b.Floors; f++) { double z = f * b.FloorH; s.Box(belt, 0, len, 0, 0.9, z - 0.8, z + 0.8); }
                if (cornice) { s.Box(trim, -1.2, len + 1.2, 0, 2.4, H - 2.2, H - 0.4); s.Box(trim, -1.6, len + 1.6, 0, 3.0, H - 0.4, H + 0.8); }
                for (int k = 1; k < ribs; k++) { double u = len * k / ribs; s.Box(belt, u - 1.0, u + 1.0, 0, 0.8, 3.5, H - (cornice ? 2.2 : 0.5)); }
                for (double z = 3.5, n = 0; z < H - 3; z += 5.0, n++)                // stones at the corners: long and short, one after the other
                {
                    double l = (n % 2 == 0) ? 3.6 : 2.4;
                    s.Box(belt, 0, l, 0, 0.8, z, z + 4.2);
                    if (side == 0) s.Box(belt, len - l, len, 0, 0.8, z, z + 4.2);
                }
            }
            Sprite sp = s.Render(false);
            g.P.G.DrawImageUnscaled(sp.Bmp, g.X(b.I0, b.J0) - sp.Ax, g.Y(b.I0, b.J0, 0) - sp.Ay);
            sp.Bmp.Dispose();
        }
    }
}
