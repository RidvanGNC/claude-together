// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    // The furniture of the barber's shop, built from solids with the sprite renderer. Every thing has its far corner on the floor as the origin (u along i, v along j, in pixels, 24 to a tile).
    static partial class WorldArt
    {
        static Sprite MakeBarberThing(RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            RayScene s = new RayScene();
            RMat chrome = RMat.Of(Ramp.Steel, 3), steel = RMat.Of(Ramp.Steel, 1), dark = RMat.Of(Ramp.Dark, 1), wood = RMat.Of(Ramp.Wood, 1), woodLight = RMat.Of(Ramp.Wood, 2), white = RMat.Of(Ramp.White, 3);
            RMat leather = Smooth(Ramp.Red, 0), leatherLight = Smooth(Ramp.Red, 1);
            switch (t.Kind)
            {
                case BarberThing.Counter:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                        s.Box(wood, 0, w, 0, v, 0, h - 1.5); s.Box(woodLight, -0.5, w + 0.5, -0.5, v + 0.5, h - 1.5, h);
                        s.Box(RMat.Of(Ramp.Wood, 0), 2, w - 2, v - 0.8, v + 0.2, 2, h - 3);
                        // on top: a jar of combs, scissors on a tray, two bottles, a brush; they differ from station to station
                        int k = t.Seed;
                        s.Frustum(RMat.Of(Ramp.Glass, 3), 'z', 6, 8, h, 7, 2.6, 2.6, 8); s.Box(RMat.Of(Ramp.Dark, 2), 5, 7, 7, 9, h + 7, h + 12); s.Box(RMat.Of(Ramp.Dark, 2), 7.4, 9, 7.6, 8.8, h + 7, h + 11);
                        s.Box(steel, 18, 30, 5, 12, h, h + 1); s.Box(chrome, 20, 27, 7.5, 8.5, h + 1, h + 1.6);
                        s.Frustum(RMat.Of(k % 2 == 0 ? Ramp.Blue : Ramp.Green, 2), 'z', 38, 7, h, 7, 2.2, 1.8, 8); s.Frustum(RMat.Of(Ramp.Orange, 2), 'z', 44, 9, h, 5, 2.0, 1.8, 8);
                        s.Box(wood, 50, 56, 5, 11, h, h + 2); s.Box(RMat.Of(Ramp.Cream, 3), 51, 55, 6, 10, h + 2, h + 4);
                        break;
                    }
                case BarberThing.Chair:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2 + 2, v / 2 + 2);
                        s.Frustum(chrome, 'z', w / 2, v / 2, 0, 2.0, 7.5, 7.5, 12);                                // the round foot
                        s.Frustum(steel, 'z', w / 2, v / 2, 2.0, 7, 2.6, 2.6, 8);                                   // the post
                        s.Box(steel, 3, w - 3, 4, v - 4, 8.5, 10.0);
                        s.Box(leather, 2, w - 2, 2, v - 2, 10, 14);                                                 // the seat
                        s.Box(leatherLight, 3.5, w - 3.5, 3.5, v - 3.5, 14, 15);
                        s.Box(chrome, 0, 2.6, 6, v - 3, 14, 21); s.Box(leather, -0.4, 3.0, 6, v - 3, 21, 23);      // the arm rests
                        s.Box(chrome, w - 2.6, w, 6, v - 3, 14, 21); s.Box(leather, w - 3.0, w + 0.4, 6, v - 3, 21, 23);
                        s.Box(chrome, 5, w - 5, -2.5, 0.5, 2.5, 4); s.Box(chrome, w / 2 - 1, w / 2 + 1, -0.5, 4, 2.5, 8);   // the foot rest in front
                        break;
                    }
                case BarberThing.ChairBack:
                    s.Box(steel, 3, 5, 0, v, 8, 22); s.Box(steel, w - 5, w - 3, 0, v, 8, 22);
                    s.Box(leather, 2, w - 2, 0, v, 14, 34); s.Box(leatherLight, 3.5, w - 3.5, 0.2, v + 0.3, 16, 32);
                    s.Box(chrome, w / 2 - 1.2, w / 2 + 1.2, 0.5, v - 0.5, 34, 37);
                    s.Box(leather, 5, w - 5, 0, v, 37, 42); s.Box(leatherLight, 6.5, w - 6.5, 0.2, v + 0.3, 38, 41);   // the head rest
                    break;
                case BarberThing.Basin:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Box(wood, 0, w, 0, v, 0, 12); s.Box(RMat.Of(Ramp.Wood, 2), -0.4, w + 0.4, -0.4, v + 0.4, 12, 14);
                    s.Frustum(white, 'z', w * 0.55, v / 2, 14, 5, 9.5, 7.5, 14); s.Frustum(RMat.Of(Ramp.Glass, 2), 'z', w * 0.55, v / 2, 18.4, 0.8, 6.6, 6.6, 14);
                    s.Box(RMat.Of(Ramp.White, 2), 0, 3, 0, v, 14, h);                                         // the back, against the wall
                    s.Frustum(chrome, 'z', 4, v / 2, 14, 12, 1.1, 1.1, 8); s.Frustum(chrome, 'u', v / 2, 26, 4, 7, 0.9, 0.9, 8);   // the tap
                    break;
                case BarberThing.WashChair:
                    s.Shadow(w / 2, v / 2 + 1, w / 2, v / 2);
                    s.Frustum(chrome, 'z', w / 2, v / 2, 0, 2.0, 7, 7, 12); s.Frustum(steel, 'z', w / 2, v / 2, 2.0, 6, 2.4, 2.4, 8);
                    s.Box(leather, 3, w - 3, 3, v - 3, 8, 11);
                    s.Box(leather, w - 4, w, 3, v - 3, 6, 21); s.Box(leatherLight, w - 3, w - 0.6, 4, v - 4, 8, 19);   // the back leans away from the basin
                    break;
                case BarberThing.Sofa:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                        RMat cloth = Smooth(Ramp.Pine, 1), clothLight = Smooth(Ramp.Pine, 2);
                        s.Box(wood, 1, w - 1, 1, v - 1, 0, 4);
                        s.Box(cloth, 0, w, 0, v, 4, 9);
                        s.Box(cloth, 0, w, 0, 7, 9, h + 6); s.Box(cloth, 0, 5, 0, v, 9, h + 3); s.Box(cloth, w - 5, w, 0, v, 9, h + 3);
                        for (int k = 0; k < 3; k++) s.Box(clothLight, 5 + k * (w - 10) / 3.0, 5 + (k + 1) * (w - 10) / 3.0 - 0.6, 7, v - 0.5, 9, 11.5);
                        break;
                    }
                case BarberThing.Table:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    foreach (double a in new[] { 2.0, w - 3.5 }) foreach (double b in new[] { 2.0, v - 3.5 }) s.Box(dark, a, a + 1.5, b, b + 1.5, 0, h - 1.5);
                    s.Box(wood, 0, w, 0, v, h - 1.6, h);
                    s.Box(RMat.Of(Ramp.Red, 2), 5, 17, 4, 13, h, h + 0.8); s.Box(RMat.Of(Ramp.Blue, 2), 9, 21, 7, 16, h + 0.8, h + 1.6); s.Box(RMat.Of(Ramp.Yellow, 2), 22, 30, 5, 12, h, h + 0.8);
                    break;
                case BarberThing.Desk:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(wood, 0, w, 0, v, 0, h - 1.8); s.Box(woodLight, -0.6, w + 0.6, -0.6, v + 0.6, h - 1.8, h);
                    s.Box(RMat.Of(Ramp.Wood, 0), 2, w - 2, v - 1.4, v + 0.1, 2, h - 3);
                    s.Box(dark, w * 0.2, w * 0.2 + 12, v * 0.2, v * 0.2 + 9, h, h + 3); s.Box(RMat.Of(Ramp.Green, 3), w * 0.2 + 2, w * 0.2 + 10, v * 0.2 + 8.6, v * 0.2 + 9.4, h + 3, h + 8);       // the till
                    s.Frustum(RMat.Of(Ramp.Yellow, 1), 'z', w * 0.65, v * 0.5, h, 4, 2.2, 1.8, 8); s.Box(white, w * 0.78, w * 0.78 + 8, v * 0.3, v * 0.3 + 6, h, h + 0.8);
                    break;
                case BarberThing.Steamer:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Box(steel, 0, w, 0, v, 0, h); s.Box(chrome, -0.4, w + 0.4, -0.4, v + 0.4, h - 1.5, h);
                    s.Box(RMat.Of(Ramp.Glass, 2), 2.5, w - 2.5, v - 0.8, v + 0.2, 8, h - 6);
                    for (int k = 0; k < 4; k++) s.Box(white, 4, w - 4, v - 1.4, v + 0.1, 9 + k * 4.6, 11.6 + k * 4.6);           // the rolled towels
                    s.Box(RMat.Of(Ramp.Red, 2), w - 6, w - 3, v - 1.0, v + 0.6, 4, 6.5);
                    break;
                case BarberThing.TeaStand:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                        s.Box(wood, 0, w, 0, v, 0, h - 8); s.Box(woodLight, -0.5, w + 0.5, -0.5, v + 0.5, h - 8, h - 6.5);
                        s.Frustum(steel, 'z', w * 0.35, v * 0.5, h - 6.5, 11, 6.5, 5.0, 14); s.Frustum(chrome, 'z', w * 0.35, v * 0.5, h + 4.5, 1.5, 5.0, 3.2, 14);        // the urn, with a pot on it
                        s.Frustum(RMat.Of(Ramp.Red, 1), 'z', w * 0.35, v * 0.5, h + 6, 5, 3.8, 3.0, 12); s.Sphere(RMat.Of(Ramp.Yellow, 1), w * 0.35, v * 0.5, h + 11.4, 1.1);
                        s.Box(RMat.Of(Ramp.Steel, 2), w * 0.62, w - 2, 3, v - 3, h - 6.5, h - 5.5);
                        for (int k = 0; k < 4; k++) s.Frustum(RMat.Of(Ramp.Glass, 3), 'z', w * 0.7 + (k % 2) * 4, 8 + (k / 2) * 4.5, h - 5.5, 4, 1.6, 1.9, 8);              // the glasses
                        break;
                    }
                case BarberThing.Stool:
                    s.Frustum(steel, 'z', w / 2, v / 2, 0, 5, 1.0, 1.0, 6); s.Frustum(chrome, 'z', w / 2, v / 2, 0, 1.2, 4.2, 4.2, 8);
                    s.Frustum(leather, 'z', w / 2, v / 2, 5, 4, 5.4, 5.4, 12);
                    break;
                case BarberThing.Plant:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Frustum(RMat.Of(Ramp.Terra, 2), 'z', w / 2, v / 2, 0, 8, 5.2, 4.0, 10);
                    for (int k = 0; k < 7; k++)
                    {
                        double a = k * 0.9 + t.Seed;
                        s.Sphere(RMat.Of(Ramp.Green, k % 2 == 0 ? 2 : 3), w / 2 + Math.Cos(a) * 4.0, v / 2 + Math.Sin(a) * 4.0, 11 + (k * 3) % 11, 3.6);
                    }
                    s.Sphere(RMat.Of(Ramp.Green, 3), w / 2, v / 2, h - 3, 4.2);
                    break;
                case BarberThing.Bin:
                    s.Frustum(RMat.Of(Ramp.Steel, 1), 'z', w / 2, v / 2, 0, h, 4.4, 5.2, 10); s.Frustum(RMat.Of(Ramp.Dark, 1), 'z', w / 2, v / 2, h - 0.6, 0.8, 4.8, 4.8, 10);
                    break;
                case BarberThing.Rack:
                    s.Shadow(w / 2, v / 2 + 1, w / 2, v / 2);
                    s.Box(wood, 0, w, 0, v, 0, 3); s.Box(wood, 0.5, 2.5, 0.5, v - 0.5, 3, h); s.Box(wood, w - 2.5, w - 0.5, 0.5, v - 0.5, 3, h);
                    for (int k = 0; k < 3; k++) { s.Box(woodLight, 0.5, w - 0.5, 0.5, v - 0.5, 6 + k * 7, 7 + k * 7); s.Box(RMat.Of(k == 1 ? Ramp.Blue : Ramp.Red, 2), 2.5, w - 2.5, 3, v - 3, 7 + k * 7, 11 + k * 7); }
                    break;
                default:
                    s.Box(wood, 0, w, 0, v, 0, h);
                    break;
            }
            return s.Render(true);
        }
    }
}
