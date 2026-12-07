// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    // The furniture of the railway station.
    static partial class WorldArt
    {
        static Sprite MakeStationThing(RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            RayScene s = new RayScene();
            RMat steel = RMat.Of(Ramp.Steel, 1), chrome = RMat.Of(Ramp.Steel, 3), dark = RMat.Of(Ramp.Dark, 1), white = RMat.Of(Ramp.White, 3), blue = RMat.Of(Ramp.Blue, 2), deep = RMat.Of(Ramp.Blue, 0), wood = RMat.Of(Ramp.Wood, 2);
            switch (t.Kind)
            {
                case RailThing.Barrier:
                    s.Box(RMat.Glassy(0), 0, w, v / 2 - 0.6, v / 2 + 0.6, 3, h - 2);
                    s.Box(chrome, 0, w, v / 2 - 1.2, v / 2 + 1.2, h - 2, h);
                    for (double a = 0; a <= w - 1.6; a += Math.Max(12, (w - 1.6) / Math.Max(1, (int)(w / 20)))) s.Box(steel, a, a + 1.6, v / 2 - 1, v / 2 + 1, 0, h - 2);
                    break;
                case RailThing.GatePost:
                    s.Box(steel, 0, w, 0, v, 0, h - 2); s.Box(chrome, -0.4, w + 0.4, -0.4, v + 0.4, h - 2, h);
                    s.Box(deep, 0.4, w - 0.4, v - 5, v - 1, h, h + 1.6);
                    break;
                case RailThing.Counter:
                    s.Box(deep, 0, w, 0, v, 0, 12); s.Box(wood, -0.6, w + 1.4, -0.4, v + 0.4, 12, 14);
                    s.Box(RMat.Glassy(1), w * 0.42, w * 0.5, 0, v, 14, 27);                                            // the glass of the windows
                    for (double b = 0; b <= v; b += v / 4) s.Box(steel, w * 0.34, w * 0.58, Math.Min(v - 2, b), Math.Min(v, b + 2), 0, 30);
                    s.Box(blue, w * 0.3, w * 0.62, 0, v, 27, 33);
                    for (int k = 0; k < 4; k++) { double b = v / 4 * k + v / 8; s.Box(white, w * 0.62, w * 0.66, b - 5, b + 5, 28.5, 31.5); s.Box(dark, w * 0.1, w * 0.3, b - 4, b + 4, 14, 19); }
                    break;
                case RailThing.Machine:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Box(RMat.Of(t.Seed % 2 == 0 ? Ramp.Blue : Ramp.Red, 1), 0, w, 0, v, 0, h);
                    s.Box(RMat.Lamp(0xBFE4FF), 3, w - 3, v, v + 0.6, h - 10, h - 3);
                    s.Box(dark, 4, w - 4, v, v + 1.2, h - 16, h - 12); s.Box(chrome, 5, 8, v, v + 1.4, h - 15, h - 13);
                    s.Box(dark, 3, w - 3, v, v + 0.8, 4, 7);
                    s.Box(white, 1, w - 1, 1, v - 1, h, h + 2);
                    break;
                case RailThing.Info:
                    s.Box(white, 0, w, 0, v, 0, h - 2); s.Box(wood, -1, w + 1, -1, v + 1, h - 2, h);
                    s.Box(blue, 0, w, v - 0.4, v + 0.6, 4, 9);
                    s.Box(dark, 6, 16, 4, 8, h, h + 8); s.Box(RMat.Lamp(0x9FE0FF), 7, 15, 3.6, 4.2, h + 1, h + 7);
                    s.Frustum(steel, 'z', w - 8, v / 2, h, 22, 0.9, 0.9, 8);
                    s.Sphere(RMat.Of(Ramp.Yellow, 3), w - 8, v / 2, h + 25, 5.0);                                       // the lit ball of "information"
                    s.Box(dark, w - 8.8, w - 7.2, v / 2 + 4.4, v / 2 + 5.2, h + 22, h + 25.4); s.Box(dark, w - 8.8, w - 7.2, v / 2 + 4.4, v / 2 + 5.2, h + 26.4, h + 28);
                    break;
                case RailThing.Bench:
                    s.Box(wood, 0, w, 0.6, v - 0.6, 5, 7.4);
                    for (double a = 2; a < w - 2; a += (w - 6) / 3) s.Box(steel, a, a + 2, 2, v - 2, 0, 5);
                    for (double a = w / 4; a < w - 4; a += w / 4) s.Box(steel, a - 0.6, a + 0.6, 1, v - 1, 7.4, 10);
                    break;
                case RailThing.BenchBack:
                    s.Box(RMat.Of(Ramp.Wood, 1), 0.4, w - 0.4, 0.6, v - 0.6, 7, h);
                    s.Box(steel, 0, w, 0, v, h - 1.4, h);
                    break;
                case RailThing.CafeBar:
                    s.Box(RMat.Of(Ramp.Wood, 1), 0, w, 0, v, 0, h - 2); s.Box(RMat.Of(Ramp.Wood, 3), -0.8, w + 0.8, -0.8, v + 0.8, h - 2, h);
                    s.Box(RMat.Of(Ramp.Green, 1), 0, w, v - 0.4, v + 0.6, 3, 9);
                    s.Box(RMat.Glassy(0), w - 46, w - 8, 3, v - 3, h, h + 8);
                    for (double a = w - 42; a < w - 14; a += 9) { s.Frustum(RMat.Of(Ramp.Orange, 2), 'z', a + 3, v / 2, h, 3.2, 3.4, 3.0, 8); s.Sphere(RMat.Of(Ramp.Sand, 3), a + 3, v / 2, h + 3.4, 2.4); }
                    s.Box(dark, 8, 26, 3, 12, h, h + 10); s.Box(chrome, 10, 24, 11.6, 13.4, h + 1, h + 4);
                    for (double a = 34; a < 54; a += 6) s.Frustum(white, 'z', a, v / 2, h, 4, 1.8, 2.2, 8);
                    break;
                case RailThing.Table:
                    s.Box(steel, w / 2 - 1.4, w / 2 + 1.4, v / 2 - 1.4, v / 2 + 1.4, 0, 9.4);
                    s.Box(steel, w / 2 - 5, w / 2 + 5, v / 2 - 5, v / 2 + 5, 0, 1.2);
                    s.Frustum(white, 'z', w / 2, v / 2, 9.4, 1.6, w / 2 - 0.5, w / 2 - 0.5, 14);
                    break;
                case RailThing.Chair:
                    foreach (double a in new[] { 1.0, w - 2.2 }) foreach (double b in new[] { 1.0, v - 2.2 }) s.Box(steel, a, a + 1.2, b, b + 1.2, 0, 5);
                    s.Box(Smooth(Ramp.Green, 2), 0.4, w - 0.4, 0.4, v - 0.4, 5, 7);
                    break;
                case RailThing.ChairBack:
                    s.Box(Smooth(Ramp.Green, 1), 0.2, w - 0.2, 0.4, v - 0.4, 6, h);
                    break;
                case RailThing.Kiosk:
                    s.Box(RMat.Of(Ramp.Red, 1), 0, w, 0, v, 0, 12); s.Box(wood, -0.6, w + 0.6, -0.6, v + 0.6, 12, 13.6);
                    s.Box(RMat.Of(Ramp.Red, 0), 0, 3, 0, v, 13.6, h - 5); s.Box(RMat.Of(Ramp.Red, 0), w - 3, w, 0, v, 13.6, h - 5);
                    s.Box(RMat.Of(Ramp.Red, 2), -2, w + 2, -2, v + 2, h - 5, h);
                    for (double a = -2; a < w + 1; a += 8) s.Box(white, a, Math.Min(w + 2, a + 4), v + 2, v + 2.6, h - 5, h);
                    for (double a = 5; a < w - 8; a += 7)
                    {
                        s.Box(white, a, a + 5, 2, 6, 13.6, 19); s.Box(dark, a + 1, a + 4, 6, 6.4, 16, 17.6);               // the papers
                        s.Box(RMat.Of(((int)a % 3 == 0) ? Ramp.Yellow : (((int)a % 3 == 1) ? Ramp.Blue : Ramp.Orange), 2), a, a + 4, v - 7, v - 3, 13.6, 17);
                    }
                    break;
                case RailThing.Arch:
                    s.Box(RMat.Of(Ramp.Stone, 2), 0, w, 0, v, 0, h); s.Box(chrome, -0.4, w + 0.4, -0.4, v + 0.4, 0, 2);
                    s.Box(RMat.Lamp(0x60E090), w - 0.4, w + 0.4, v / 2 - 1, v / 2 + 1, 20, 24);
                    if (t.Seed == 0) s.Box(RMat.Of(Ramp.Stone, 2), 0, 51, v / 2 - 2, v / 2 + 2, h - 2, h + 2);             // the beam over the way through
                    break;
                case RailThing.Scanner:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Box(steel, 0, w, 3, v - 3, 0, 8); s.Box(dark, 1, w - 1, 5, v - 5, 8, 9);                            // the belt
                    s.Box(RMat.Of(Ramp.Concrete, 2), w * 0.3, w * 0.7, 0, v, 6, h + 6); s.Box(dark, w * 0.7, w * 0.7 + 0.6, 5, v - 5, 9, h);
                    s.Box(RMat.Of(Ramp.Brick, 2), 6, 14, 7, v - 7, 9, 14); s.Box(RMat.Of(Ramp.Green, 1), w - 14, w - 5, 7, v - 8, 9, 13);   // bags going through
                    break;
                case RailThing.Plant:
                    s.Frustum(RMat.Of(Ramp.Terra, 2), 'z', w / 2, v / 2, 0, 8, 5.4, 4.2, 10);
                    for (int k = 0; k < 7; k++) { double a = k * 0.9 + t.I0; s.Sphere(RMat.Of(Ramp.Green, k % 2 == 0 ? 2 : 3), w / 2 + Math.Cos(a) * 4.2, v / 2 + Math.Sin(a) * 4.2, 11 + (k * 3) % 11, 3.6); }
                    break;
                case RailThing.Bin:
                    s.Frustum(RMat.Of(Ramp.Steel, 2), 'z', w / 2, v / 2, 0, h - 1.4, w / 2 - 2, w / 2 - 1, 10);
                    s.Frustum(dark, 'z', w / 2, v / 2, h - 1.4, 1.4, w / 2 - 0.6, w / 2 - 0.6, 10);
                    break;
                case RailThing.Vending:
                    s.Box(RMat.Of(t.Seed == 0 ? Ramp.Red : Ramp.Green, 1), 0, w, 0, v, 0, h);
                    s.Box(RMat.Lamp(0xE0F0FA), 2.5, w - 7, v, v + 0.6, 8, h - 3);
                    for (int row = 0; row < 3; row++) for (double a = 4; a < w - 11; a += 4.2) s.Box(RMat.Of(((int)a + row) % 2 == 0 ? Ramp.Orange : Ramp.Blue, 2), a, a + 2.6, v + 0.4, v + 1, 10 + row * 5.4, 14 + row * 5.4);
                    s.Box(dark, w - 5, w - 2, v, v + 0.8, 10, 20);
                    break;
                case RailThing.Help:
                    s.Box(RMat.Of(Ramp.Yellow, 2), 1, w - 1, 1, v - 1, 0, h);
                    s.Box(deep, 3, w - 3, v - 1, v, h - 8, h - 3); s.Box(RMat.Lamp(0xFF5048), w / 2 - 1.4, w / 2 + 1.4, v - 1, v + 0.4, h - 13, h - 10);
                    break;
                default:
                    s.Box(steel, 0, w, 0, v, 0, Math.Max(2, h));
                    break;
            }
            return s.Render(true);
        }
    }
}
