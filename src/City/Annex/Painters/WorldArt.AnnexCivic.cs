// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The map of the museum: a stone museum with a portico of eight columns and a glass roof over its great hall, a square with two fountains and a café terrace, a garden of
    // made-up sculptures, a park with a pond, the road with its cars and the school bus that now and then brings a class. Nothing here copies a real building or work.
    static partial class WorldArt
    {
        static void CivicItems(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            CivicSheet sheet = (CivicSheet)annexSheet;
            string night = Pal.Night ? "n" : "d";
            foreach (AnnexThing t in sheet.Things)
            {
                AnnexThing thing = t;
                switch (t.Kind)
                {
                    case AnnexKind.Museum:
                        items.Add(Standing(g, ItemKind.Building, t, AnnexSprite("museum" + night, delegate { return MakeMuseumBody(thing); }), null));
                        break;
                    case AnnexKind.Sculpture:
                        items.Add(Standing(g, ItemKind.Prop, t, AnnexSprite("sculpt" + t.Seed, delegate { return MakeSculpture(thing.Seed); }), null));
                        break;
                    case AnnexKind.Hospital: case AnnexKind.Wing: case AnnexKind.Canopy: case AnnexKind.CarPark: case AnnexKind.ParkedCar: HospitalThings(items, g, t, seconds, f); break;
                    case AnnexKind.Tree: case AnnexKind.Bench: case AnnexKind.Lamp: case AnnexKind.FlowerBed: case AnnexKind.Fountain: case AnnexKind.Cafe: SquareThing(items, g, t, seconds, f); break;
                }
            }
            for (int k = 0; k < CivicShow.RoadCars; k++) SiteCarItem(items, g, CivicShow.RoadCar(k, seconds), f);
            SiteCar bus = CivicShow.Bus(seconds);
            if (bus.Visible) SiteCarItem(items, g, bus, f);
            for (int k = 0; k < CivicShow.Pupils; k++)
            {
                Excursionist m = CivicShow.Pupil(k, seconds);
                if (m.Visible) AnnexPerson(items, g, m.At, m.Style, m.Kind);
            }
            HospitalShowItems(items, g, seconds, f);
            AnnexWalkersOf(items, g, seconds, sheet.Walkers);
        }

        static RMat MuseumGlass(int n) { return Pal.Night && n % 3 == 0 ? RMat.Lamp(Pal.WarmLightDeep) : RMat.Glassy(0); }

        // a tall window with a stone surround on a wall that faces +j (onU: it lies along u at v = pos) or +i (it lies along v at u = pos)
        static void MuseumWindow(RayScene s, bool onU, double pos, double a, double b, double z0, double z1, int n)
        {
            RMat trim = RMat.Of(Ramp.Stone, 3), sill = RMat.Of(Ramp.Stone, 2);
            Action<RMat, double, double, double, double, double, double> box = delegate(RMat m, double d0, double d1, double a0, double a1, double c0, double c1)
            {
                if (onU) s.Box(m, a0, a1, pos + d0, pos + d1, c0, c1); else s.Box(m, pos + d0, pos + d1, a0, a1, c0, c1);
            };
            box(trim, -0.2, 1.4, a - 3, b + 3, z0 - 3, z1 + 4);
            box(MuseumGlass(n), 0.6, 1.9, a, b, z0, z1);
            box(sill, -0.2, 2.8, a - 4, b + 4, z0 - 5, z0 - 2.5);
            box(RMat.Of(Ramp.White, 2), 1.2, 2.2, (a + b) / 2 - 0.5, (a + b) / 2 + 0.5, z0, z1);
            box(RMat.Of(Ramp.White, 2), 1.2, 2.2, a, b, (z0 + z1) / 2 - 0.5, (z0 + z1) / 2 + 0.5);
        }

        static Sprite MakeMuseumBody(AnnexThing t)
        {
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RayScene s = new RayScene();
            RMat wall = RMat.Of(Ramp.Cream, 2), wallShade = RMat.Of(Ramp.Cream, 1), trim = RMat.Of(Ramp.Stone, 3), plinth = RMat.Of(Ramp.Stone, 1), slate = RMat.Of(Ramp.Slate, 0), dark = RMat.Of(Ramp.Dark, 1), brass = RMat.Of(Ramp.Yellow, 1);
            double front = d - 70, top = 100;
            s.Shadow(w / 2 + 12, d / 2 + 10, w / 2 + 10, d / 2 + 8);
            s.Box(plinth, 0, w, 0, d, 0, 4);                                                        // the podium
            s.Box(wall, 6, w - 6, 6, front, 4, top);                                                // the body of the building: two floors
            s.Box(wallShade, 190, w - 190, 6, front, top, 124);                                     // the higher block of the great hall
            s.Box(trim, 4, w - 4, 4, front + 2, top - 2, top + 3);                                  // the cornice of the wings
            s.Box(trim, 186, w - 186, 4, front + 2, 123, 128);
            for (double z = 4; z < top - 2; z += 46) s.Box(trim, 5, w - 5, 5, front + 1, z, z + 2.4); // belts of stone between the floors
            // the glass roof over the great hall: a low pyramid in a frame
            s.Box(RMat.Of(Ramp.Steel, 1), 206, w - 206, 20, front - 14, 128, 131);
            s.Hull(MuseumGlass(0), 210, 24, 131, w - 210, 24, 131, 210, front - 18, 131, w - 210, front - 18, 131, w / 2 - 30, 70, 150, w / 2 + 30, 70, 150, w / 2 - 30, front - 70, 150, w / 2 + 30, front - 70, 150);
            // windows: four on each wing, two floors, and a row on the east side
            for (int wing = 0; wing < 2; wing++)
                for (int k = 0; k < 4; k++)
                {
                    double a = wing == 0 ? 22 + k * 40 : w - 22 - 28 - k * 40;
                    MuseumWindow(s, true, front, a, a + 28, 14, 46, k + wing * 4);
                    MuseumWindow(s, true, front, a, a + 28, 58, 90, k + wing * 4 + 1);
                    s.Box(trim, a + 31, a + 37, front - 0.2, front + 2.4, 6, top);                      // the pilaster between two windows
                }
            for (int k = 0; k < 8; k++)
            {
                double a = 24 + k * 48;
                if (a + 28 > front - 6) break;
                MuseumWindow(s, false, w - 6, a, a + 28, 14, 46, k + 2);
                MuseumWindow(s, false, w - 6, a, a + 28, 58, 90, k + 5);
            }
            // the portico: eight columns carrying a beam and a pediment, a wide flight of steps
            double pu0 = 196, pu1 = w - 196;
            s.Box(trim, pu0, pu1, front, d - 14, 4, 10);
            for (int k = 0; k < 8; k++)
            {
                double u = pu0 + 22 + k * (pu1 - pu0 - 44) / 7.0;
                s.Frustum(RMat.Of(Ramp.Stone, 3), 'z', u, d - 28, 10, 92, 8.4, 7.4, 14);
                s.Box(trim, u - 10, u + 10, d - 38, d - 18, 10, 13); s.Box(trim, u - 10.5, u + 10.5, d - 38.5, d - 17.5, 100, 106);
            }
            s.Box(trim, pu0 - 4, pu1 + 4, d - 40, d - 12, 106, 116);                               // the beam
            s.Hull(trim, pu0 - 6, d - 41, 116, pu1 + 6, d - 41, 116, pu0 - 6, d - 11, 116, pu1 + 6, d - 11, 116, w / 2, d - 41, 146, w / 2, d - 11, 146);
            s.Hull(wallShade, pu0 + 12, d - 38, 118, pu1 - 12, d - 38, 118, pu0 + 12, d - 36, 118, pu1 - 12, d - 36, 118, w / 2, d - 38, 139, w / 2, d - 36, 139);   // the face of the pediment, set back
            s.Frustum(brass, 'v', w / 2, 126, d - 38.5, 1.6, 9, 9, 18);                           // a plain golden disc in it
            // the doors: a tall opening in the wall behind the columns with bronze frames; a lit lobby at night
            double dm = w / 2;
            s.Box(dark, dm - 34, dm + 34, front - 0.4, front + 1.8, 10, 74);
            s.Box(Pal.Night ? RMat.Lamp(Pal.WarmLightDeep) : RMat.Glassy(0), dm - 31, dm + 31, front + 0.6, front + 2.4, 11, 72);
            foreach (double a in new[] { dm - 31, dm - 10, dm + 10, dm + 30 }) s.Box(RMat.Of(Ramp.Yellow, 0), a - 0.8, a + 0.8, front + 1.4, front + 3.0, 10, 72);
            s.Box(RMat.Of(Ramp.Yellow, 0), dm - 31, dm + 31, front + 1.4, front + 3.0, 40, 41.5);
            s.Box(trim, dm - 38, dm + 38, front - 0.5, front + 3.2, 74, 80);
            foreach (double a in new[] { dm - 50, dm + 50 }) { s.Frustum(RMat.Of(Ramp.Dark, 1), 'z', a, front + 6, 10, 28, 1.0, 1.0, 6); s.Sphere(RMat.Lamp(Pal.WarmLight), a, front + 6, 40, 3.2); }
            // the steps
            s.Box(trim, pu0 - 20, pu1 + 20, d - 14, d - 8, 4, 7); s.Box(trim, pu0 - 30, pu1 + 30, d - 8, d - 3, 4, 5.8); s.Box(trim, pu0 - 40, pu1 + 40, d - 3, d, 4, 4.8);
            // banners that hang on the wings, one each side of the portico
            foreach (double a in new[] { 150.0, w - 162 }) { s.Box(RMat.Of(Ramp.Red, 1), a, a + 12, front + 1.0, front + 2.6, 30, 84); s.Box(RMat.Of(Ramp.Yellow, 2), a + 4, a + 8, front + 2.4, front + 3.0, 40, 70); }
            return s.Render(true);
        }

        // six made-up sculptures of the garden
        static Sprite MakeSculpture(int seed)
        {
            RayScene s = new RayScene();
            double c = 16.8;
            RMat stone = RMat.Of(Ramp.Stone, 3), bronze = RMat.Of(Ramp.Orange, 1), steel = RMat.Of(Ramp.Steel, 2), copper = RMat.Of(Ramp.Terra, 1);
            s.Shadow(c, c, c, c);
            s.Box(RMat.Of(Ramp.Stone, 2), c - 11, c + 11, c - 11, c + 11, 0, 4);
            switch (seed % 6)
            {
                case 0:                                                                   // rings of bronze, one above the other
                    for (int k = 0; k < 5; k++) s.Frustum(bronze, 'z', c, c, 4 + k * 8, 3.4, 11 - k * 1.7, 11 - k * 1.7, 20);
                    s.Sphere(RMat.Of(Ramp.Yellow, 2), c, c, 46, 3.6);
                    break;
                case 1:                                                                   // a great ball on a short stem
                    s.Frustum(steel, 'z', c, c, 4, 10, 3.4, 2.4, 10); s.Sphere(RMat.Of(Ramp.Steel, 3), c, c, 27, 15);
                    break;
                case 2:                                                                   // a ribbon that climbs and turns
                    for (int k = 0; k < 16; k++) { double a = k * 0.55, z = 6 + k * 2.6; s.Box(copper, c + Math.Cos(a) * 8 - 5, c + Math.Cos(a) * 8 + 5, c + Math.Sin(a) * 8 - 1.2, c + Math.Sin(a) * 8 + 1.2, z, z + 3.4); }
                    break;
                case 3:                                                                   // a tall arch of steel
                    s.Box(steel, c - 12, c - 7, c - 3, c + 3, 4, 34); s.Box(steel, c + 7, c + 12, c - 3, c + 3, 4, 28);
                    for (int k = 0; k <= 10; k++) { double a = Math.PI * k / 10; s.Sphere(steel, c + Math.Cos(a) * -9.5, c, 32 + Math.Sin(a) * 12, 3.2); }
                    s.Sphere(RMat.Lamp(0xFFD890), c, c, 30, 2.4);
                    break;
                case 4:                                                                   // cubes balanced on a corner
                    {
                        double[] pts = new double[24]; int n = 0;
                        for (int q = 0; q < 2; q++) for (int b = 0; b < 2; b++) for (int a = 0; a < 2; a++)
                        {
                            double x = (a == 0 ? -1 : 1) * 8, y = (b == 0 ? -1 : 1) * 8, rx = x * 0.7 - y * 0.7, ry = x * 0.7 + y * 0.7;
                            pts[n++] = c + rx; pts[n++] = c + ry; pts[n++] = 4 + q * 14;
                        }
                        s.Hull(RMat.Of(Ramp.Blue, 2), pts);
                        s.Box(RMat.Of(Ramp.Red, 2), c - 5, c + 5, c - 5, c + 5, 18, 28); s.Box(RMat.Of(Ramp.Yellow, 2), c - 3, c + 3, c - 3, c + 3, 28, 36);
                        break;
                    }
                default:                                                                  // a spiral of balls that grow
                    for (int k = 0; k < 14; k++) { double a = k * 0.8, r = 9 - k * 0.3; s.Sphere(RMat.Of(k % 2 == 0 ? Ramp.Green : Ramp.Sea, 2), c + Math.Cos(a) * r, c + Math.Sin(a) * r, 8 + k * 2.6, 2.2 + k * 0.17); }
                    break;
            }
            return s.Render(true);
        }
    }
}
