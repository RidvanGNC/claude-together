// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    // The furniture of the restaurants, built from solids with the sprite renderer. Origin: the near corner (I0, J0) of the thing; u along i, v along j, in pixels (24 to a tile).
    static partial class WorldArt
    {
        static Sprite MakeRestaurantThing(int variant, RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            RayScene s = new RayScene();
            Ramp woodRamp = variant == 1 ? Ramp.Dark : Ramp.Wood;
            RMat wood = RMat.Of(woodRamp, 1), woodLight = RMat.Of(woodRamp, 2), steel = RMat.Of(Ramp.Steel, 1), chrome = RMat.Of(Ramp.Steel, 3), dark = RMat.Of(Ramp.Dark, 1), white = RMat.Of(Ramp.White, 3);
            RMat cloth = RMat.Of(variant == 0 ? Ramp.White : (variant == 1 ? Ramp.Dark : Ramp.Cream), variant == 1 ? 2 : 3);
            switch (t.Kind)
            {
                case RestaurantThing.Table:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(RMat.Of(Ramp.Steel, 2), w / 2 - 1.5, w / 2 + 1.5, v / 2 - 1.5, v / 2 + 1.5, 0, 9);
                    s.Box(RMat.Of(Ramp.Steel, 2), w / 2 - 6, w / 2 + 6, v / 2 - 6, v / 2 + 6, 0, 1.2);
                    s.Box(cloth, 1, w - 1, 1, v - 1, 8, 11.6);
                    if (variant == 2) for (double a = 3; a < w - 2; a += 6) for (double b = 3; b < v - 2; b += 6) if (((int)(a / 6) + (int)(b / 6)) % 2 == 0) s.Box(RMat.Of(Ramp.Red, 2), a, Math.Min(a + 6, w - 1), b, Math.Min(b + 6, v - 1), 11.6, 11.8);
                    if (variant == 0) s.Box(RMat.Of(Ramp.Brick, 2), 1, w - 1, v / 2 - 2, v / 2 + 2, 11.6, 11.9);                    // a runner across the cloth
                    break;
                case RestaurantThing.Chair:
                    {
                        RMat seat = Smooth(variant == 0 ? Ramp.Brick : (variant == 1 ? Ramp.Dark : Ramp.Red), 2);
                        s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                        foreach (double a in new[] { 1.0, w - 2.2 }) foreach (double b in new[] { 1.0, v - 2.2 }) s.Box(wood, a, a + 1.2, b, b + 1.2, 0, 4.6);
                        s.Box(seat, 0.4, w - 0.4, 0.4, v - 0.4, 4.6, 6.6);
                        break;
                    }
                case RestaurantThing.ChairBack:
                    {
                        RMat back = Smooth(variant == 0 ? Ramp.Brick : (variant == 1 ? Ramp.Dark : Ramp.Red), 1);
                        if (t.Seed == 0) { s.Box(back, 0.4, w - 0.4, 0.2, v - 0.2, 0, h - 6.6); s.Box(wood, 0.4, 1.6, 0.2, v - 0.2, h - 6.6 - 1, h - 6.6); s.Box(wood, w - 1.6, w - 0.4, 0.2, v - 0.2, h - 6.6 - 1, h - 6.6); }
                        else { s.Box(back, 0.2, w - 0.2, 0.4, v - 0.4, 0, h - 6.6); }
                        break;
                    }
                case RestaurantThing.Bar:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(RMat.Of(Ramp.Brick, 1), 0, w, 0, v, 0, h - 2); s.Box(RMat.Of(Ramp.Stone, 3), -1, w + 1.5, -1, v + 1, h - 2, h);
                    for (double b = 5; b < v - 8; b += 14) { s.Box(RMat.Of(Ramp.Yellow, 1), 1, 1.8, b, b + 9, 4, 12); }
                    for (double b = 4; b < v - 4; b += 9) { s.Frustum(RMat.Of(Ramp.Green, 2), 'z', w * 0.55, b, h, 6, 1.5, 1.2, 8); s.Frustum(RMat.Of(Ramp.Brick, 3), 'z', w * 0.3, b + 3, h, 5, 1.4, 1.1, 8); }
                    break;
                case RestaurantThing.Stool:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Frustum(chrome, 'z', w / 2, v / 2, 0, 1, w * 0.45, w * 0.45, 8);
                    s.Frustum(steel, 'z', w / 2, v / 2, 1, 6, 1.2, 1.2, 6);
                    s.Frustum(Smooth(variant == 1 ? Ramp.Dark : Ramp.Brick, 2), 'z', w / 2, v / 2, 7, 2.4, w * 0.5, w * 0.5, 10);
                    break;
                case RestaurantThing.Pass:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(steel, 0, w, 0, v, 0, h - 1.5); s.Box(chrome, -0.6, w + 0.6, -0.6, v + 0.6, h - 1.5, h);
                    for (double a = 6; a < w - 8; a += 11) { s.Box(RMat.Of(Ramp.Steel, 2), a, a + 6, 2, v - 2, h, h + 1.2); s.Box(white, a + 1, a + 5, 3, v - 3, h + 1.2, h + 1.8); }
                    s.Box(dark, 1, w - 1, 1.5, 2.5, h + 12, h + 13.5);
                    foreach (double a in new[] { 2.0, w - 3.0 }) s.Box(chrome, a, a + 1, 1.5, 2.5, h, h + 12);
                    for (double a = 8; a < w - 8; a += 14) s.Box(RMat.Lamp(0xFFB050), a, a + 7, 1.8, 2.4, h + 11, h + 12);                   // heat lamps
                    break;
                case RestaurantThing.Stove:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Box(steel, 0, w, 0, v, 0, h - 4); s.Box(chrome, -0.4, w + 0.4, -0.4, v + 0.4, h - 4, h - 3);
                    s.Frustum(dark, 'z', w * 0.3, v * 0.5, h - 3, 3, 4.6, 4.6, 12); s.Frustum(RMat.Of(Ramp.Steel, 0), 'z', w * 0.7, v * 0.5, h - 3, 2, 4.2, 4.2, 12);
                    s.Box(RMat.Of(Ramp.Steel, 2), w * 0.12, w * 0.88, 0, v * 0.32, h + 2, h + 14);                                       // the hood
                    break;
                case RestaurantThing.Fridge:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Box(RMat.Of(Ramp.Steel, 2), 0, w, 0, v, 0, h); s.Box(chrome, w - 3, w - 1.5, v - 1.0, v + 0.6, 8, h - 8); s.Box(dark, 1, w - 1, v - 0.4, v + 0.4, h * 0.5, h * 0.5 + 0.8);
                    break;
                case RestaurantThing.Host:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Box(wood, 1, w - 1, 1, v - 1, 0, h - 2); s.Box(woodLight, 0, w, 0, v, h - 2, h);
                    s.Box(RMat.Of(Ramp.Cream, 3), w * 0.2, w * 0.8, v * 0.25, v * 0.75, h, h + 1); s.Box(RMat.Lamp(0xFFD890), w - 4, w - 2.6, v / 2 - 0.7, v / 2 + 0.7, h, h + 3);
                    break;
                case RestaurantThing.Piano:
                    s.Shadow(w / 2 + 2, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                    for (int k = 0; k < 3; k++) { double a = k == 0 ? 3 : (k == 1 ? w - 5 : w - 5), b = k == 2 ? v - 5 : 3; if (k == 1) b = 3; s.Box(RMat.Of(Ramp.Dark, 0), a, a + 2, b, b + 2, 0, 8); }
                    s.Box(RMat.Of(Ramp.Dark, 1), 0, w, 0, v, 8, h - 3); s.Box(RMat.Of(Ramp.Dark, 3), 0, w, v - 4, v, h - 3, h - 2);
                    s.Box(RMat.Of(Ramp.Dark, 2), 1, w - 1, 1, v - 6, h - 3, h + 5);                                                      // the lid raised
                    s.Box(white, 3, w - 3, v - 5, v - 1, h - 2, h - 1);                                                                  // the keys
                    break;
                case RestaurantThing.PianoBench:
                    s.Box(wood, 1, w - 1, 1, v - 1, 3, h); foreach (double a in new[] { 2.0, w - 3.0 }) s.Box(wood, a, a + 1, 2, 3, 0, 3);
                    break;
                case RestaurantThing.Plant:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Frustum(RMat.Of(Ramp.Terra, 2), 'z', w / 2, v / 2, 0, 8, 5.4, 4.2, 10);
                    for (int k = 0; k < 7; k++) { double a = k * 0.9 + t.Seed; s.Sphere(RMat.Of(Ramp.Green, k % 2 == 0 ? 2 : 3), w / 2 + Math.Cos(a) * 4.2, v / 2 + Math.Sin(a) * 4.2, 12 + (k * 3) % 12, 3.8); }
                    s.Sphere(RMat.Of(Ramp.Green, 3), w / 2, v / 2, h - 3, 4.4);
                    break;
                case RestaurantThing.Cashier:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Box(RMat.Of(Ramp.Red, 1), 0, w, 0, v, 0, h - 1.8); s.Box(RMat.Of(Ramp.Cream, 3), -0.6, w + 0.6, -0.6, v + 0.6, h - 1.8, h);
                    s.Box(dark, w * 0.2, w * 0.2 + 8, v * 0.3, v * 0.3 + 6, h, h + 4); s.Box(RMat.Of(Ramp.Green, 2), w * 0.2 + 1, w * 0.2 + 7, v * 0.3 + 5.6, v * 0.3 + 6.2, h + 1, h + 3.4);
                    s.Frustum(RMat.Of(Ramp.Yellow, 2), 'z', w * 0.7, v * 0.5, h, 3, 3, 3, 8);                                                // a jar of sweets
                    break;
                case RestaurantThing.Sushi:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(RMat.Of(Ramp.Dark, 1), 0, w, 0, v, 0, h - 5); s.Box(RMat.Of(Ramp.Wood, 3), -1, w + 1, -1, v + 3, h - 5, h - 3.4);
                    s.Box(RMat.Of(Ramp.Steel, 0), 0.6, w - 0.6, v * 0.35, v - 1, h - 3.4, h - 2.6);                                       // the case: a glass front over the fish
                    for (double a = 4; a < w - 6; a += 7) { s.Box(white, a, a + 5, v * 0.45, v * 0.45 + 4, h - 2.6, h - 1.4); s.Box(RMat.Of(a % 14 < 7 ? Ramp.Red : Ramp.Orange, 2), a, a + 5, v * 0.45 + 0.4, v * 0.45 + 3.6, h - 1.4, h - 0.2); }
                    s.Box(RMat.Glassy(0), 0.6, w - 0.6, v - 2.6, v - 1.4, h - 2.6, h + 3.4);
                    break;
                case RestaurantThing.Grill:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Box(steel, 0, w, 0, v, 0, h - 5); s.Box(RMat.Of(Ramp.Dark, 0), 3, w - 3, 3, v - 3, h - 5, h - 3);
                    for (double a = 5; a < w - 8; a += 5) { s.Box(RMat.Of(Ramp.Steel, 3), a, a + 0.8, 4, v - 4, h - 3, h - 2); s.Box(RMat.Of(Ramp.Brick, 1), a + 1, a + 3.4, 6, v - 6, h - 2, h - 0.6); }   // skewers and the meat on them
                    s.Box(RMat.Lamp(0xFF6A20), 4, w - 4, 4, v - 4, h - 3.6, h - 3);
                    s.Box(RMat.Of(Ramp.Steel, 2), w * 0.1, w * 0.9, 0, v * 0.35, h + 4, h + 16);
                    break;
                case RestaurantThing.Wine:
                    s.Shadow(w / 2, v / 2 + 1, w / 2, v / 2);
                    s.Box(RMat.Of(Ramp.Wood, 1), 0, w, 0, v, 0, h);
                    for (int row = 0; row < 4; row++) for (double a = 3; a < w - 3; a += 5) s.Box(RMat.Of(row % 2 == 0 ? Ramp.Green : Ramp.Brick, 2), a, a + 3, v - 1.2, v + 0.6, 4 + row * 8, 8 + row * 8);
                    break;
                default:
                    s.Box(steel, 0, w, 0, v, 0, h);
                    break;
            }
            return s.Render(true);
        }
    }
}
