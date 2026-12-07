// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    // The furniture and the machines of the hospital, built from solids with the sprite renderer. Every thing has its far corner on the floor as the origin (u along i, v along j,
    // in pixels, 24 to a tile).
    static partial class WorldArt
    {
        static readonly Ramp[] HospitalCloth = { Ramp.Blue, Ramp.Green, Ramp.Sea, Ramp.Slate, Ramp.Orange };

        static Sprite MakeHospitalThing(RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            RayScene s = new RayScene();
            Ramp cloth = HospitalCloth[Math.Abs(t.Seed) % HospitalCloth.Length];
            RMat white = RMat.Of(Ramp.White, 3), cream = RMat.Of(Ramp.Cream, 2), steel = RMat.Of(Ramp.Steel, 1), steelLight = RMat.Of(Ramp.Steel, 2), dark = RMat.Of(Ramp.Dark, 1),
                 wood = RMat.Of(Ramp.Wood, 0), woodDark = RMat.Of(Ramp.Wood, -1), mat = Smooth(cloth, 1), matDark = Smooth(cloth, 0), sheet = Smooth(Ramp.White, 0);
            switch (t.Kind)
            {
                case HospitalThing.Partition:
                    s.Box(RMat.Of(Ramp.Cream, 3), 0, w, 0, v, 0, h - 1.5);
                    s.Box(RMat.Of(Ramp.Sea, 1), -0.2, w + 0.2, -0.2, v + 0.2, 0, 3);
                    s.Box(RMat.Of(Ramp.Concrete, 2), -0.3, w + 0.3, -0.3, v + 0.3, h - 1.5, h);
                    break;
                case HospitalThing.Desk:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(wood, 0, w, 0, v, 0, h - 1.8); s.Box(white, -0.6, w + 0.6, -0.6, v + 0.6, h - 1.8, h);
                    s.Box(woodDark, 2, w * 0.38, v - 1.4, v + 0.1, 2, h - 3); s.Box(woodDark, w * 0.62, w - 2, v - 1.4, v + 0.1, 2, h - 3);
                    s.Box(RMat.Of(Ramp.Cream, 1), w * 0.7, w * 0.7 + 7, v * 0.25, v * 0.25 + 5, h, h + 0.8);                     // papers
                    break;
                case HospitalThing.Chair:
                    {
                        int face = Math.Abs(t.Seed) & 3, colour = Math.Abs(t.Seed) >> 2;
                        RMat seat = Smooth(HospitalCloth[colour % HospitalCloth.Length], 1);
                        s.Box(steel, 1.2, w - 1.2, 1.2, v - 1.2, 0, 4); s.Box(seat, 0, w, 0, v, 4, 7);
                        if (face == (int)Heading.South) s.Box(Smooth(HospitalCloth[colour % HospitalCloth.Length], 0), 0, w, 0, 1.6, 7, 15);
                        else if (face == (int)Heading.East) s.Box(Smooth(HospitalCloth[colour % HospitalCloth.Length], 0), 0, 1.6, 0, v, 7, 15);
                        break;
                    }
                case HospitalThing.Bed:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2 + 1, v / 2);
                        s.Box(steel, 1, w - 1, 1, v - 1, 1, 6);
                        foreach (double a in new[] { 1.5, w - 3.5 }) foreach (double b in new[] { 1.5, v - 3.5 }) s.Box(dark, a, a + 2, b, b + 2, 0, 1.4);
                        s.Box(sheet, 0.5, w - 0.5, 0.5, v - 0.5, 6, 9.4);
                        s.Box(Smooth(Ramp.White, 2), 2.5, w - 2.5, 1.5, 9, 9.4, 11);                                             // the pillow
                        s.Box(matDark, 0.3, w - 0.3, v * 0.38, v - 0.6, 9.4, 11.2);                                               // the blanket over the legs
                        s.Box(steelLight, 0, w, 0, 1.2, 6, 15); s.Box(steelLight, 0, w, v - 1.2, v, 6, 12);                      // head and foot
                        break;
                    }
                case HospitalThing.Trolley:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2 + 1, v / 2);
                        s.Box(steel, 2, w - 2, 2, v - 2, 2, 6);
                        foreach (double a in new[] { 2.0, w - 4.0 }) foreach (double b in new[] { 2.0, v - 4.0 }) { s.Box(dark, a, a + 2, b, b + 2, 0, 2); }
                        s.Box(sheet, 0.5, w - 0.5, 0.5, v - 0.5, 6, 9); s.Box(mat, 0.8, w - 0.8, v * 0.3, v - 1, 9, 10.6); s.Box(Smooth(Ramp.White, 2), 2.5, w - 2.5, 1.5, 8, 9, 11);
                        s.Box(steelLight, 0.2, 1.2, 0.5, v - 0.5, 9, 13); s.Box(steelLight, w - 1.2, w - 0.2, 0.5, v - 0.5, 9, 13);        // rails
                        break;
                    }
                case HospitalThing.Couch:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(steel, 2, w - 2, 2, v - 2, 0, 5); s.Box(cream, 0, w, 0, v, 5, 9.2); s.Box(RMat.Of(Ramp.White, 2), 1, w - 1, 0.6, v * 0.28, 9.2, 10);
                    s.Box(Smooth(Ramp.Blue, 2), 1.4, w - 1.4, v - 3, v - 1, 9.2, 9.8);
                    break;
                case HospitalThing.Scanner:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 2, w / 2 + 2, v / 2);
                        double c0 = w * 0.2, c1 = w * 0.8, m0 = v * 0.34, m1 = v * 0.66;
                        s.Box(white, c0, c1, m0, m1, 0, h);                                                                         // the gantry
                        s.Box(RMat.Of(Ramp.Concrete, 3), c0 - 0.6, c1 + 0.6, m0 - 0.6, m1 + 0.6, h - 4, h);
                        s.Frustum(dark, 'v', w / 2, m0 - 0.2, 15, m1 - m0 + 0.4, 12, 12, 16);                                      // the hole the table slides through
                        s.Frustum(RMat.Of(Ramp.Sea, 2), 'v', w / 2, m0 - 0.5, 15, 0.8, 15, 15, 16);
                        s.Box(steel, w / 2 - 9, w / 2 + 9, 2, v - 2, 8, 11.4);                                                      // the table
                        s.Box(Smooth(Ramp.Blue, 2), w / 2 - 8, w / 2 + 8, 3, v * 0.3, 11.4, 12.4);
                        break;
                    }
                case HospitalThing.Console:
                    s.Box(RMat.Of(Ramp.Concrete, 2), 0, w, 0, v, 0, h - 1.5); s.Box(white, -0.6, w + 0.6, -0.6, v + 0.6, h - 1.5, h);
                    foreach (double a in new[] { w * 0.25, w * 0.7 }) { s.Box(dark, a - 5, a + 5, v * 0.5, v * 0.5 + 1.6, h, h + 8); s.Box(RMat.Lamp(0x7AC0FF), a - 4.2, a + 4.2, v * 0.5 + 1.6, v * 0.5 + 2.1, h + 1, h + 7); }
                    break;
                case HospitalThing.Table:
                    s.Shadow(w / 2 + 2, v / 2 + 2, w / 2 + 2, v / 2);
                    s.Box(dark, 0, w, 0, v, 0, 1); s.Frustum(steel, 'z', w / 2, v / 2, 1, 7, 3.4, 2.4, 10);
                    s.Box(RMat.Of(Ramp.Green, 3), 1, w - 1, 0.5, v - 0.5, 8, 11.4); s.Box(sheet, 3, w - 3, 2, v - 2, 11.4, 12);
                    break;
                case HospitalThing.Lamp:
                    s.Box(steel, w / 2 - 1, w / 2 + 1, v / 2 - 1, v / 2 + 1, 56, h);
                    s.Frustum(white, 'z', w / 2 - 6, v / 2, 50, 4, 11, 12, 16); s.Frustum(white, 'z', w / 2 + 8, v / 2, 51, 3.6, 8, 9, 14);
                    s.Frustum(RMat.Lamp(0xFFFBE0), 'z', w / 2 - 6, v / 2, 49.6, 0.6, 9, 9, 16); s.Frustum(RMat.Lamp(0xFFFBE0), 'z', w / 2 + 8, v / 2, 50.6, 0.6, 6.4, 6.4, 14);
                    break;
                case HospitalThing.Monitor:
                    s.Box(steel, w / 2 - 0.8, w / 2 + 0.8, v / 2 - 0.8, v / 2 + 0.8, 0, h - 8); s.Box(dark, 1, w - 1, 0, v, h - 9, h);
                    s.Box(RMat.Of(Ramp.Dark, 2), 2, w - 2, v - 0.8, v, h - 8, h - 1);
                    break;
                case HospitalThing.Cabinet:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Box(RMat.Of(Ramp.Concrete, 3), 0, w, 0, v, 0, h);
                    for (int lv = 0; lv < 3; lv++)
                    {
                        double z = 2 + lv * (h - 4) / 3;
                        s.Box(RMat.Of(Ramp.Steel, 0), w - 1.6, w, 1, v - 1, z, z + 0.7);
                        for (int k = 0; k < 4; k++) s.Box(RMat.Of(k % 2 == 0 ? Ramp.Green : Ramp.White, 2), w - 1.5, w - 0.1, 1.5 + k * (v - 3) / 4.0, 1.5 + k * (v - 3) / 4.0 + (v - 3) / 4.0 - 0.5, z + 0.7, z + 4);
                    }
                    break;
                case HospitalThing.Counter:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(RMat.Of(Ramp.Sea, 1), 0, w, 0, v, 0, h - 1.6); s.Box(white, -0.6, w + 0.6, -0.6, v + 0.6, h - 1.6, h);
                    for (double a = 6; a < w - 6; a += 18) s.Box(RMat.Of(Ramp.Sea, 2), a, a + 11, v - 0.6, v + 0.1, 3, h - 4);
                    break;
                case HospitalThing.Shelf:
                    {
                        s.Box(RMat.Of(Ramp.Concrete, 2), 0, w, 0, v, 0, h);
                        Ramp[] boxes = { Ramp.White, Ramp.Green, Ramp.Blue, Ramp.Orange, Ramp.Cream, Ramp.Sea, Ramp.Red };
                        bool alongI = w > v;
                        for (int lv = 0; lv < 4; lv++)
                        {
                            double z = 3 + lv * (h - 5) / 4.0;
                            double len = alongI ? w : v;
                            for (int k = 0; k < (int)(len / 5); k++)
                            {
                                int pick = City.Hash(lv, k, 457);
                                RMat m = RMat.Of(boxes[pick % boxes.Length], 2);
                                double a = 1.5 + k * 5.0;
                                if (alongI) s.Box(m, a, a + 3.8, v - 1.2, v + 0.3, z, z + 4 + pick % 3);
                                else s.Box(m, w - 1.2, w + 0.3, a, a + 3.8, z, z + 4 + pick % 3);
                            }
                            if (alongI) s.Box(steel, 0, w, v - 1.5, v + 0.2, z - 0.8, z); else s.Box(steel, w - 1.5, w + 0.2, 0, v, z - 0.8, z);
                        }
                        break;
                    }
                case HospitalThing.Plant:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Frustum(RMat.Of(Ramp.Terra, 1), 'z', w / 2, v / 2, 0, 8, 6, 5, 12);
                    for (int k = 0; k < 7; k++) { double a = k * 0.9; s.Sphere(RMat.Of(Ramp.Green, 2 + (k % 2)), w / 2 + Math.Cos(a) * 4.5, v / 2 + Math.Sin(a) * 4.5, 13 + (k % 3) * 4, 4.5); }
                    break;
                case HospitalThing.Vending:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(RMat.Of(Ramp.Blue, 0), 0, w, 0, v, 0, h); s.Box(dark, 2, w - 2, v - 0.6, v + 0.2, 8, h - 3);
                    for (int k = 0; k < 4; k++) for (int q = 0; q < 3; q++) s.Box(RMat.Of(new[] { Ramp.Red, Ramp.Yellow, Ramp.Green, Ramp.Orange }[(k + q) % 4], 2), 3.5 + k * 4.6, 3.5 + k * 4.6 + 3.2, v - 0.8, v + 0.4, 10 + q * 6, 13.6 + q * 6);
                    s.Box(RMat.Of(Ramp.Dark, 2), 2, w - 2, v - 0.8, v + 0.3, 3, 6);
                    break;
                case HospitalThing.CafeTable:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Frustum(steel, 'z', w / 2, v / 2, 0, h - 1.5, 1.4, 1.4, 8); s.Frustum(cream, 'z', w / 2, v / 2, h - 1.5, 1.5, w / 2 + 1.5, w / 2 + 1.5, 16);
                    s.Frustum(dark, 'z', w / 2, v / 2, 0, 1, 5, 5, 8);
                    break;
                case HospitalThing.LabBench:
                    s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                    s.Box(RMat.Of(Ramp.Sea, 1), 0, w, 0, v, 0, h - 1.5); s.Box(RMat.Of(Ramp.Concrete, 3), -0.5, w + 0.5, -0.5, v + 0.5, h - 1.5, h);
                    for (int k = 0; k < 5; k++) s.Frustum(k % 2 == 0 ? RMat.Glassy(0) : RMat.Of(Ramp.Orange, 2), 'z', 4 + k * (w - 8) / 5.0, v * 0.5, h, 6, 1.4, 1.4, 8);
                    s.Box(steel, w - 12, w - 4, v * 0.5 - 3, v * 0.5 + 3, h, h + 8); s.Frustum(dark, 'z', w - 8, v * 0.5, h + 8, 4, 1.4, 1.4, 8);   // a microscope
                    break;
                case HospitalThing.Stairs:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2, v / 2);
                        int steps = 12;
                        s.Box(RMat.Of(Ramp.Concrete, -1), 0, w, 0, v, 0, 2);
                        for (int k = 0; k < steps; k++)
                        {
                            double a0 = w - 1 - (k + 1) * (w - 2) / steps, a1 = w - 1 - k * (w - 2) / steps;
                            s.Box(RMat.Of(Ramp.Stone, k % 2), a0, a1, 0.5, v - 3, 0, 2 + (k + 1) * (h - 2) / steps);
                        }
                        s.Box(RMat.Of(Ramp.Steel), 0, w, v - 2.4, v - 1.6, 2, 12); s.Box(RMat.Of(Ramp.Wood, -1), 0, w, v - 2.6, v - 1.4, 11, 12.6);
                        break;
                    }
                case HospitalThing.Lift:
                    s.Box(RMat.Of(Ramp.Steel, -1), 0, w, 0, v, 0, h);
                    s.Box(RMat.Of(Ramp.Steel, 1), 1.4, w - 1.4, v - 0.4, v, 1, h - 4);
                    s.Box(dark, w / 2 - 0.3, w / 2 + 0.3, v - 0.5, v + 0.1, 1, h - 4);
                    s.Box(RMat.Of(Ramp.Steel), -0.4, w + 0.4, -0.4, v + 0.4, h - 4, h - 2);
                    s.Box(RMat.Lamp(0xFFD070), w / 2 - 2, w / 2 + 2, v - 0.4, v + 0.2, h - 3.2, h - 2.4);
                    s.Box(dark, w - 3, w - 1.4, v - 0.4, v + 0.4, 14, 22); s.Box(RMat.Lamp(0xE86040), w - 2.6, w - 1.8, v - 0.5, v + 0.5, 16, 17);
                    break;
                case HospitalThing.Sink:
                    s.Box(white, 0, w, 0, v, 0, h - 3); s.Box(steelLight, 1.5, w - 1.5, 1.5, v - 1.5, h - 3, h - 1.6);
                    s.Frustum(steel, 'z', w / 2, 2.2, h - 3, 8, 0.8, 0.8, 8); s.Box(steel, w / 2 - 0.6, w / 2 + 0.6, 2.2, 6, h + 4, h + 5.2);
                    break;
                case HospitalThing.Bench:
                    s.Box(steel, 1, w - 1, 1, v - 1, 0, 5); s.Box(Smooth(Ramp.Blue, 1), 0, w, 0, v, 5, 7);
                    s.Box(Smooth(Ramp.Blue, 0), 0, w, 0, 1.8, 7, 15);
                    break;
                case HospitalThing.Screen:
                    s.Box(steel, 0, w, 0, v, 24, 26); s.Box(Smooth(Ramp.Sea, 2), 0.2, w - 0.2, 0.3, v - 0.3, 5, 24);
                    foreach (double b in new[] { 0.5, v - 1.5 }) s.Box(steelLight, 0, w, b, b + 1.0, 0, 26);
                    break;
                case HospitalThing.Cart:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Box(steel, 1, w - 1, 1, v - 1, 2, 3); s.Box(white, 0, w, 0, v, h - 6, h - 4.4);
                    foreach (double a in new[] { 1.0, w - 2.0 }) foreach (double b in new[] { 1.0, v - 2.0 }) s.Box(steel, a, a + 1, b, b + 1, 0, h - 4);
                    s.Box(RMat.Of(Ramp.Red, 2), 3, 8, 3, 8, h - 4.4, h - 1); s.Box(RMat.Of(Ramp.Green, 2), 9, 14, 3, 8, h - 4.4, h - 2);
                    break;
                case HospitalThing.IvStand:
                    s.Box(steel, w / 2 - 0.5, w / 2 + 0.5, v / 2 - 0.5, v / 2 + 0.5, 0, h); s.Frustum(dark, 'z', w / 2, v / 2, 0, 1, 3, 3, 8);
                    s.Box(Smooth(Ramp.White, 2), w / 2 - 2, w / 2 + 2, v / 2 - 1, v / 2 + 1, h - 8, h - 1); s.Box(Smooth(Ramp.Sea, 1), w / 2 - 1.6, w / 2 + 1.6, v / 2 - 1.2, v / 2 - 0.4, h - 7, h - 3);
                    break;
                case HospitalThing.Dispenser:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Box(white, 0, w, 0, v, 0, h - 11); s.Frustum(Smooth(Ramp.Blue, 3), 'z', w / 2, v / 2, h - 11, 11, 4, 3.4, 10);
                    s.Box(Smooth(Ramp.Blue, 0), w / 2 - 1.6, w / 2 + 1.6, v - 1.4, v + 0.2, 6, 9);
                    break;
                default:
                    s.Box(RMat.Of(Ramp.Stone), 0, w, 0, v, 0, Math.Max(1, h));
                    break;
            }
            return s.Render(true);
        }
    }
}
