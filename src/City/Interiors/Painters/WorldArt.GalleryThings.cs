// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    // The furniture of the car gallery, built from solids with the sprite renderer. Every thing has its far corner on the floor as the origin (u along i, v along j, in pixels, 24 to a tile).
    static partial class WorldArt
    {
        static Sprite MakeGalleryThing(RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            RayScene s = new RayScene();
            RMat chrome = RMat.Of(Ramp.Steel, 3), steel = RMat.Of(Ramp.Steel, 1), dark = RMat.Of(Ramp.Dark, 1), wood = RMat.Of(Ramp.Wood, 1), woodLight = RMat.Of(Ramp.Wood, 2), white = RMat.Of(Ramp.White, 3);
            switch (t.Kind)
            {
                case GalleryThing.Turntable:
                    s.Shadow(w / 2, v / 2 + 1, w / 2 + 1, v / 2 + 1);
                    s.Frustum(RMat.Of(Ramp.Steel, 1), 'z', w / 2, v / 2, 0, 3.4, w / 2 - 1, w / 2 - 1, 22);
                    s.Frustum(RMat.Of(Ramp.Slate, 2), 'z', w / 2, v / 2, 3.4, 1.6, w / 2 - 2, w / 2 - 2, 22);
                    s.Frustum(RMat.Of(Ramp.Blue, 2), 'z', w / 2, v / 2, 5.0, 0.8, w / 2 - 3.4, w / 2 - 3.4, 22);
                    break;
                case GalleryThing.Price:
                    s.Shadow(w / 2, v / 2 + 1, w / 2, v / 2);
                    s.Box(steel, w / 2 - 1, w / 2 + 1, v / 2 - 0.6, v / 2 + 0.6, 0, h - 8); s.Box(chrome, 1, w - 1, 0, v, 0, 1.4);
                    s.Box(dark, 0, w, 0, v, h - 12, h - 1);
                    s.Box(white, 1, w - 1, v - 0.4, v + 0.5, h - 11, h - 2);
                    s.Box(RMat.Of(Ramp.Blue, 1), 2.4, w - 2.4, v + 0.2, v + 0.8, h - 10, h - 8.6);
                    s.Box(RMat.Of(Ramp.Dark, 2), 2.4, w - 4.5, v + 0.2, v + 0.8, h - 7, h - 6); s.Box(RMat.Of(Ramp.Dark, 2), 2.4, w - 6.5, v + 0.2, v + 0.8, h - 5, h - 4);
                    break;
                case GalleryThing.Desk:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(RMat.Of(Ramp.Slate, 1), 0, w, 0, v, 0, h - 1.8); s.Box(RMat.Of(Ramp.White, 2), -0.6, w + 0.6, -0.6, v + 0.6, h - 1.8, h);
                    s.Box(dark, w * 0.2, w * 0.2 + 9, v * 0.2, v * 0.2 + 7, h, h + 1); s.Box(dark, w * 0.2 + 1.5, w * 0.2 + 7.5, v * 0.2 + 1, v * 0.2 + 1.6, h + 1, h + 8);      // a screen
                    s.Box(RMat.Of(Ramp.Cream, 2), w * 0.62, w * 0.62 + 7, v * 0.25, v * 0.25 + 9, h, h + 1.2); s.Box(RMat.Of(Ramp.Blue, 2), w * 0.62 + 1, w * 0.62 + 6, v * 0.25 + 1, v * 0.25 + 8, h + 1.2, h + 1.8);
                    break;
                case GalleryThing.Chair:
                    {
                        RMat seat = Smooth(Ramp.Slate, 1), back = Smooth(Ramp.Slate, 0);
                        s.Frustum(chrome, 'z', w / 2, v / 2, 0, 1.2, w * 0.45, w * 0.45, 10); s.Frustum(steel, 'z', w / 2, v / 2, 1.2, 3.4, 1.4, 1.4, 6);
                        s.Box(seat, 0.8, w - 0.8, 0.8, v - 0.8, 4.6, 6.8);
                        if (t.Seed == 0) s.Box(back, 0.8, w - 0.8, 0.4, 2.2, 6.8, 14); else s.Box(back, 0.8, w - 0.8, v - 2.2, v - 0.4, 6.8, 14);
                        break;
                    }
                case GalleryThing.Reception:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(RMat.Of(Ramp.Blue, 1), 0, w, 0, v, 0, h - 1.8); s.Box(RMat.Of(Ramp.White, 2), -0.8, w + 0.8, -0.8, v + 1.4, h - 1.8, h);
                    s.Box(RMat.Of(Ramp.Steel, 3), 3, w - 3, v - 0.4, v + 0.4, 2, 5);
                    s.Box(dark, w * 0.25, w * 0.25 + 9, v * 0.3, v * 0.3 + 7, h, h + 1); s.Box(dark, w * 0.25 + 1.5, w * 0.25 + 7.5, v * 0.3 + 1, v * 0.3 + 1.6, h + 1, h + 8);
                    s.Frustum(RMat.Of(Ramp.Steel, 2), 'z', w * 0.7, v * 0.5, h, 2, 1.5, 1.5, 8); s.Frustum(RMat.Of(Ramp.Red, 2), 'z', w * 0.7, v * 0.5, h + 2, 1.5, 1.0, 1.0, 8);          // a bell
                    break;
                case GalleryThing.Bench:
                    s.Shadow(w / 2, v / 2 + 1, w / 2, v / 2);
                    s.Box(chrome, 2, 4, 1, v - 1, 0, 6); s.Box(chrome, w - 4, w - 2, 1, v - 1, 0, 6);
                    s.Box(Smooth(Ramp.Slate, 0), 0, w, 0, v, 6, h); s.Box(Smooth(Ramp.Slate, 1), 0.8, w - 0.8, 0.8, v - 0.8, h, h + 0.8);
                    break;
                case GalleryThing.Tools:
                    s.Shadow(w / 2, v / 2 + 1, w / 2, v / 2);
                    s.Box(RMat.Of(Ramp.Red, 1), 0, w, 0, v, 3, h - 4);
                    for (int k = 0; k < 4; k++) { s.Box(RMat.Of(Ramp.Red, 2), 1.4, w - 1.4, v - 0.6, v + 0.4, 5 + k * 3.2, 7.6 + k * 3.2); s.Box(chrome, w / 2 - 2, w / 2 + 2, v - 0.4, v + 0.7, 6 + k * 3.2, 6.8 + k * 3.2); }
                    s.Box(RMat.Of(Ramp.Steel, 1), -0.4, w + 0.4, -0.4, v + 0.4, h - 4, h - 3); s.Box(RMat.Of(Ramp.Orange, 2), 5, 9, 3, 7, h - 3, h);
                    s.Frustum(dark, 'z', 2, 2, 0, 3, 1.5, 1.5, 8);
                    for (int k = 0; k < 2; k++) s.Frustum(RMat.Of(Ramp.Dark, 0), 'z', w - 4 - k * 3, v - 2, 0, 3, 3.2, 3.2, 10);
                    break;
                case GalleryThing.Hoist:
                    s.Shadow(w / 2, v / 2 + 1, w / 2 + 1, v / 2 + 1);
                    s.Box(RMat.Of(Ramp.Yellow, 1), 3, 8, 2, v - 2, 0, h - 2); s.Box(RMat.Of(Ramp.Yellow, 1), w - 8, w - 3, 2, v - 2, 0, h - 2);
                    s.Box(RMat.Of(Ramp.Steel, 1), 2, w - 2, 5, 9, 14, 17); s.Box(RMat.Of(Ramp.Steel, 1), 2, w - 2, v - 9, v - 5, 14, 17);
                    s.Box(RMat.Of(Ramp.Dark, 2), 6, w - 6, 3, v - 3, 0, 0.6);
                    break;
                case GalleryThing.Rack:
                    s.Shadow(w / 2, v / 2 + 1, w / 2, v / 2);
                    s.Box(chrome, 0, w, 0, v, 0, 3); s.Box(RMat.Of(Ramp.Steel, 2), 0.6, w - 0.6, 0.6, v - 0.6, 3, h);
                    for (int k = 0; k < 4; k++) { s.Box(RMat.Of(Ramp.White, 3), 1.2, w - 1.2, 1.2, v - 1.2, 6 + k * 4.6, 6.8 + k * 4.6); s.Box(RMat.Of(k % 2 == 0 ? Ramp.Blue : Ramp.Red, 2), 2, w - 2, v - 1.0, v - 0.2, 7 + k * 4.6, 10.4 + k * 4.6); }
                    break;
                case GalleryThing.Plant:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Box(RMat.Of(Ramp.Steel, 2), w / 2 - 5, w / 2 + 5, v / 2 - 5, v / 2 + 5, 0, 9);
                    for (int k = 0; k < 7; k++) { double a = k * 0.9 + t.Seed; s.Sphere(RMat.Of(Ramp.Green, k % 2 == 0 ? 2 : 3), w / 2 + Math.Cos(a) * 4.0, v / 2 + Math.Sin(a) * 4.0, 12 + (k * 3) % 11, 3.6); }
                    s.Sphere(RMat.Of(Ramp.Green, 3), w / 2, v / 2, h - 3, 4.2);
                    break;
                case GalleryThing.Coffee:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Box(RMat.Of(Ramp.Blue, 1), 0, w, 0, v, 0, 14); s.Box(RMat.Of(Ramp.White, 2), -0.5, w + 0.5, -0.5, v + 0.5, 14, 15.5);
                    s.Box(RMat.Of(Ramp.Steel, 2), 6, 20, 3, v - 3, 15.5, h); s.Box(RMat.Of(Ramp.Dark, 2), 9, 17, v - 3.4, v - 2.6, 18, 22);
                    s.Box(RMat.Of(Ramp.White, 3), w - 14, w - 8, 6, 12, 15.5, 19); s.Box(RMat.Of(Ramp.White, 3), w - 22, w - 16, 6, 12, 15.5, 19);        // two cups
                    break;
                default:
                    s.Box(steel, 0, w, 0, v, 0, h);
                    break;
            }
            return s.Render(true);
        }
    }
}
