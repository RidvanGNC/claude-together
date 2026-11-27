// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    // The furniture of the sports hall: the rows of seats, the posts and boards of the hoops, the posts of the net, the wall bars, benches, the scorer's table, the fence,
    // balls, mats, the vaulting box. Every thing is a picture of solids; its far corner on the floor is the origin (u along i, v along j, in pixels).
    static partial class WorldArt
    {
        static Sprite MakeGymThing(RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            switch (t.Kind)
            {
                case GymThing.Court: return null;
                case GymThing.Chair: return MakeLibraryThing(Like(t, LibraryThing.Seat, 1));
                case GymThing.ChairBack: return MakeLibraryThing(Like(t, LibraryThing.SeatBack, 1));
                case GymThing.Water: return MakeBankThing(Like(t, BankThing.Water, 0));
            }
            RayScene s = new RayScene();
            RMat wood = RMat.Of(Ramp.Wood), woodDark = RMat.Of(Ramp.Wood, -1), woodLight = RMat.Of(Ramp.Wood, 1), steel = RMat.Of(Ramp.Steel), shade = RMat.Of(Ramp.Steel, -1),
                 dark = RMat.Of(Ramp.Dark, 1), white = RMat.Of(Ramp.White), blue = RMat.Of(Ramp.Blue), red = RMat.Of(Ramp.Red), concrete = RMat.Of(Ramp.Concrete), orange = RMat.Of(Ramp.Orange);
            switch (t.Kind)
            {
                case GymThing.Stand:
                    {
                        // a step of concrete with a plank to sit on, a gap between the pieces
                        s.Box(concrete, 0, w, 0, v, 0, h - 1.6);
                        s.Box(RMat.Of(Ramp.Concrete, -1), 0, w, v - 0.6, v, 0, h - 1.6);
                        s.Box(t.Seed == 1 ? RMat.Of(Ramp.Blue, 1) : blue, 0.6, w - 0.6, 4, v - 1, h - 1.6, h);
                        break;
                    }
                case GymThing.HoopPost:
                    {
                        bool east = t.Seed == 1;
                        s.Shadow(w / 2 + 2, v / 2 + 2, w / 2 + 2, v / 2 + 1);
                        s.Box(dark, 0, w, 0, v, 0, 3);
                        s.Box(blue, 1.5, w - 1.5, 1.5, v - 1.5, 3, 18);
                        s.Box(shade, w / 2 - 1.6, w / 2 + 1.6, v / 2 - 1.6, v / 2 + 1.6, 18, h);
                        // the arm reaching to the board
                        if (east) s.Box(steel, -7, w / 2, v / 2 - 1, v / 2 + 1, h - 2.4, h - 0.4); else s.Box(steel, w / 2, w + 8, v / 2 - 1, v / 2 + 1, h - 2.4, h - 0.4);
                        break;
                    }
                case GymThing.Board:
                    {
                        bool east = t.Seed == 1;
                        s.Box(shade, 0, w, 0, v, t.Z0, h);
                        if (!east)
                        {
                            // its face towards the court (and towards the viewer): white with the red square over the ring
                            s.Box(white, w, w + 0.3, 1.2, v - 1.2, t.Z0 + 1.2, h - 1.2);
                            s.Box(Smooth(Ramp.Red), w + 0.3, w + 0.5, v / 2 - 6, v / 2 + 6, t.Z0 + 2, t.Z0 + 9);
                            s.Box(Smooth(Ramp.White), w + 0.5, w + 0.7, v / 2 - 4.6, v / 2 + 4.6, t.Z0 + 3.2, t.Z0 + 7.8);
                        }
                        else for (double q = 5; q < v - 4; q += 11) s.Box(steel, w, w + 0.4, q, q + 1.4, t.Z0 + 1, h - 1);
                        break;
                    }
                case GymThing.NetPost:
                    s.Shadow(w / 2 + 1, v / 2 + 1, 4, 3.4);
                    s.Frustum(dark, 'z', w / 2, v / 2, 0, 1.4, 3.6, 3, 10);
                    s.Box(steel, w / 2 - 1.1, w / 2 + 1.1, v / 2 - 1.1, v / 2 + 1.1, 1.4, h);
                    s.Box(red, w / 2 - 1.6, w / 2 + 1.6, v / 2 - 1.6, v / 2 + 1.6, 4, 12);
                    break;
                case GymThing.Ladder:
                    {
                        // wall bars: two slim uprights and round rungs, the wall seen between them
                        s.Box(woodDark, w - 3.4, w - 1.6, 0.2, 1.8, 0, h); s.Box(woodDark, w - 3.4, w - 1.6, v - 1.8, v - 0.2, 0, h);
                        for (double z = 2.6; z < h - 0.6; z += 3.6) s.Box(Smooth(Ramp.Wood, 1), w - 2.2, w - 1, 1.8, v - 1.8, z, z + 0.9);
                        foreach (double z in new[] { 6.0, h - 4 }) { s.Box(shade, 0, w - 3.4, 0.4, 1.4, z, z + 1); s.Box(shade, 0, w - 3.4, v - 1.4, v - 0.4, z, z + 1); }
                        break;
                    }
                case GymThing.Bench:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    foreach (double u in new[] { 2.0, w / 2 - 0.8, w - 3.6 }) { s.Box(shade, u, u + 1.6, 2, v - 2, 0, 4.4); s.Box(shade, u - 1, u + 2.6, 1, v - 1, 0, 1); }
                    s.Box(t.Seed == 0 ? RMat.Of(Ramp.Red, -1) : RMat.Of(Ramp.Blue, -1), 0, w, 0.6, v - 0.6, 4.4, 6);
                    break;
                case GymThing.Table:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                        s.Box(blue, 1, w - 1, 1, v - 0.6, 0, 9.4);
                        s.Box(white, 1, w - 1, v - 0.6, v, 5, 7);
                        s.Box(woodLight, -0.5, w + 0.5, -0.2, v + 0.5, 9.4, 11);
                        s.Box(dark, 8, 17, 3, 6, 11, 16); s.Box(RMat.Lamp(0x7FE8A0), 9, 16, 6, 6.4, 12, 15);                       // the little clock of the game
                        s.Box(white, 22, 29, 4, 11, 11, 11.8); s.Frustum(orange, 'z', w - 9, 7, 11, 4, 2.4, 1.2, 10); s.Sphere(orange, w - 20, 7, 13.4, 2.6);
                        break;
                    }
                case GymThing.Fence:
                    {
                        bool alongV = t.Seed == 1;
                        double len = alongV ? v : w;
                        Action<RMat, double, double, double, double> bar = delegate(RMat m, double a0, double a1, double z0, double z1)
                        {
                            if (alongV) s.Box(m, 0.8, w - 0.8, a0, a1, z0, z1); else s.Box(m, a0, a1, 0.8, v - 0.8, z0, z1);
                        };
                        bar(shade, 0, len, h - 1.2, h); bar(shade, 0, len, 1, 2.2);
                        for (double a = 0; a < len - 0.8; a += 4) bar(Smooth(Ramp.Steel), a, a + 0.8, 2.2, h - 1.2);
                        bar(steel, 0, 1.6, 0, h + 1); bar(steel, len - 1.6, len, 0, h + 1);
                        break;
                    }
                case GymThing.BallRack:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 1, w / 2 + 1, v / 2);
                        foreach (double u in new[] { 0.0, w - 1.4 }) foreach (double q in new[] { 0.5, v - 1.9 }) s.Box(shade, u, u + 1.4, q, q + 1.4, 0, h);
                        foreach (double z in new[] { 4.0, 10.0 })
                        {
                            s.Box(steel, 0, w, 0.5, 1.9, z - 1, z); s.Box(steel, 0, w, v - 1.9, v - 0.5, z - 1, z);
                            int n = 0;
                            for (double u = 5; u < w - 3; u += 7.2, n++)
                                s.Sphere(z > 8 && n % 2 == 1 ? white : (z < 8 && n % 3 == 2 ? RMat.Of(Ramp.Yellow) : orange), u, v / 2, z + 2.6, 3.2);
                        }
                        break;
                    }
                case GymThing.Mats:
                    s.Shadow(w / 2 + 2, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                    for (int k = 0; k < 4; k++)
                    {
                        double off = (k % 2) * 1.4;
                        s.Box(k % 2 == 0 ? blue : red, off, w - 1.4 + off, 0.5 + off * 0.4, v - 0.5, k * 2, k * 2 + 1.8);
                    }
                    break;
                case GymThing.Vault:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2 + 1, v / 2 + 1);
                    for (int k = 0; k < 4; k++) { double in_ = k * 0.45; s.Box(k % 2 == 0 ? wood : woodLight, in_, w - in_, in_, v - in_, k * 2.6, (k + 1) * 2.6 - 0.3); }
                    s.Box(RMat.Of(Ramp.Terra), 1.4, w - 1.4, 1.4, v - 1.4, 10.4, h);
                    break;
                default:
                    s.Box(concrete, 0, w, 0, v, 0, Math.Max(2, h));
                    break;
            }
            return s.Render(true);
        }
    }
}
