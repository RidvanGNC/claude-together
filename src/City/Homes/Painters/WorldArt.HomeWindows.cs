// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // Windows: their frames and sills, curtains, what is seen through them and the daylight they let in. WallThing.Seed 0 is a window, 1 a door to a balcony.
    static partial class WorldArt
    {
        static bool WindowWall(Iso g, Interior r, WallThing w)
        {
            if (w.Kind != HomeThing.Window) return false;
            WallPatch(g, w, w.A - 0.07, w.B + 0.07, w.Z0 - 2, w.Z1 + 2, C(Ramp.White, 3));
            WallPatch(g, w, w.A - 0.12, w.B + 0.12, w.Z0 - 4, w.Z0 - 2, C(Ramp.Cream, 2));
            WallPatch(g, w, w.A, w.B, w.Z0, w.Z1, C(Ramp.Glass, 3));              // the sky is drawn every picture
            return true;
        }

        static void WindowLive(Px p, Iso g, InteriorLife life, AnimFrame f)
        {
            double hour = f.Hour;
            bool night = hour < 6 || hour >= 19.5, dusk = !night && (hour < 7.5 || hour >= 17.5);
            foreach (WallThing w in life.Room.Walls)
            {
                if (w.Kind != HomeThing.Window) continue;
                Outlook(g, w, hour);
                double mid = (w.A + w.B) / 2, midZ = (w.Z0 + w.Z1) / 2;
                Point foot = w.North ? g.Pt(mid, 0, w.Z0) : g.Pt(0, mid, w.Z0), head = w.North ? g.Pt(mid, 0, w.Z1) : g.Pt(0, mid, w.Z1);
                g.Line(foot.X, foot.Y, head.X, head.Y, C(Ramp.White, 3), 1);
                Point l = w.North ? g.Pt(w.A, 0, midZ) : g.Pt(0, w.A, midZ), m = w.North ? g.Pt(w.B, 0, midZ) : g.Pt(0, w.B, midZ);
                g.Line(l.X, l.Y, m.X, m.Y, C(Ramp.White, 3), 1);
                if (night) continue;
                int shine = dusk ? 0xFFC080 : 0xFFF4C8, strength = dusk ? 30 : 36;
                if (w.North) Glaze(p.G, shine, strength, g.Pt(w.A + 0.1, 0.6, 0), g.Pt(w.B + 0.1, 0.6, 0), g.Pt(w.B + 0.8, 2.2, 0), g.Pt(w.A + 0.8, 2.2, 0));
                else Glaze(p.G, shine, strength, g.Pt(0.6, w.A + 0.1, 0), g.Pt(0.6, w.B + 0.1, 0), g.Pt(2.1, w.B + 0.5, 0), g.Pt(2.1, w.A + 0.5, 0));
            }
        }
    }
}
