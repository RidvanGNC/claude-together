// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The map of homes: blocks of flats drawn from their BuildingPlan, so a window in the front is the window of a room behind it (the rooms are in HomeInterior).
    static partial class WorldArt
    {
        static void LivingItems(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            foreach (AnnexThing t in annexSheet.Things)
            {
                AnnexThing thing = t;
                if (t.Kind == AnnexKind.Apartment)
                {
                    string key = "apt" + t.Seed + (Pal.Night ? "n" : "d");
                    items.Add(Standing(g, ItemKind.Building, t, AnnexSprite(key, delegate { return MakeApartment(thing); }), null));
                }
            }
        }

        /// <summary>The words in the bubble over a building one can enter.</summary>
        static string AnnexEnterName(AnnexThing t)
        {
            if (t.Kind == AnnexKind.Apartment) return Apartments.Get(t.Seed).Name;
            if (t.Kind == AnnexKind.Villa) return Apartments.Get(Apartments.VillaBase + t.Seed).Name;
            if (t.Kind == AnnexKind.Garage) return t.Seed > 1 ? "Car park" : "Garage";
            if (t.Kind == AnnexKind.Church || t.Kind == AnnexKind.BellTower) return "Church";
            if (t.Kind == AnnexKind.Museum) return "Museum";
            if (t.Kind == AnnexKind.Hospital) return "Hospital";
            if (t.Kind == AnnexKind.Barber) return "Barber";
            if (t.Kind == AnnexKind.Gallery) return "Car gallery";
            if (t.Kind == AnnexKind.Restaurant) return t.Seed == 2 ? "Eatery" : "Restaurant";
            if (t.Kind == AnnexKind.DriveThru) return "Drive-through";
            if (t.Kind == AnnexKind.FuelShop) return "Station shop";
            if (t.Kind == AnnexKind.StationHouse) return "Railway station";
            if (t.Kind == AnnexKind.CoachTerminal) return "Coach terminal";
            if (t.Kind == AnnexKind.FerryHouse) return "Ferry pier";
            if (t.Kind == AnnexKind.ZooHouse) return t.Seed == 0 ? "Reptile house" : t.Seed == 1 ? "Aquarium" : t.Seed == 2 ? "Aviary" : t.Seed == 3 ? "Animal clinic" : "Shop and café";
            return "Enter";
        }

        static RMat FlatWindow(bool lit) { return Pal.Night && lit ? RMat.Lamp(Pal.WarmLightDeep) : RMat.Glassy(0); }

        /// <summary>A block of flats from its plan: a plinth, the floors with the windows of the plan on the two faces one sees, balconies, the way in, a roof by its style.</summary>
        static Sprite MakeApartment(AnnexThing t)
        {
            ApartmentDesign d = Apartments.Get(t.Seed);
            BuildingPlan plan = d.Plan;
            double w = plan.Width * 24, dd = plan.Depth * 24, fh = plan.FloorHeight, top = plan.Floors * fh + 4;
            RayScene s = new RayScene();
            Ramp[] walls = { Ramp.Cream, Ramp.Brick, Ramp.Concrete, Ramp.Slate };
            Ramp[] trims = { Ramp.White, Ramp.Cream, Ramp.Stone, Ramp.Steel };
            RMat wall = RMat.Of(walls[d.Style]), trim = RMat.Of(trims[d.Style]), plinth = RMat.Of(Ramp.Concrete, -1), frame = RMat.Of(Ramp.White), rail = RMat.Of(Ramp.Steel);
            s.Shadow(w / 2 + 7, dd / 2 + 7, w / 2 + 4, dd / 2 + 4);
            s.Box(plinth, 0, w, 0, dd, 0, 4);
            s.Box(wall, 2, w - 2, 2, dd - 2, 4, top);
            if (d.Style == 2) { s.Box(RMat.Of(Ramp.Glass, 1), 2, w - 2, 2, dd - 2, 4, 4 + fh); }              // the tall tower stands on a glass lobby
            for (int fl = 0; fl < plan.Floors; fl++)
            {
                double z0 = 4 + fl * fh;
                if (fl > 0) s.Box(trim, 1.2, w - 1.2, 1.2, dd - 1.2, z0 - 1.2, z0 + 0.4);                    // the belt between floors
                foreach (PlanFace face in new[] { PlanFace.PlusJ, PlanFace.PlusI })
                    foreach (PlanWindow pw in plan.Facade(face, fl))
                    {
                        PlanRoom room = plan.Rooms[pw.Room];
                        bool lit = City.Hash(room.Unit + 3, fl, d.Id + 91) % 3 != 0;
                        double a0 = (pw.Pos - pw.Width / 2) * 24, a1 = (pw.Pos + pw.Width / 2) * 24;
                        bool stairWindow = room.Kind == PlanRoomKind.Stair;
                        double wz0 = z0 + (pw.Balcony ? 2 : (stairWindow ? 10 : 9)), wz1 = z0 + (pw.Balcony ? fh - 7 : (stairWindow ? fh - 6 : fh - 10));
                        if (stairWindow && fl == 0) continue;                                              // the way in stands there
                        RMat glass = FlatWindow(lit);
                        if (face == PlanFace.PlusJ)
                        {
                            s.Box(frame, a0 - 1, a1 + 1, dd - 2, dd - 1.4, wz0 - 1, wz1 + 1);
                            s.Box(glass, a0, a1, dd - 2, dd - 1.0, wz0, wz1);
                            s.Box(frame, (a0 + a1) / 2 - 0.4, (a0 + a1) / 2 + 0.4, dd - 1.4, dd - 0.8, wz0, wz1);
                            if (!pw.Balcony) s.Box(trim, a0 - 2, a1 + 2, dd - 2, dd + 1.2, wz0 - 2.4, wz0 - 1);
                            if (pw.Balcony)
                            {
                                s.Box(trim, a0 - 4, a1 + 4, dd - 2, dd + 11, z0, z0 + 2);
                                s.Box(rail, a0 - 4, a1 + 4, dd + 10, dd + 10.8, z0 + 2, z0 + 3.2);
                                for (double p = a0 - 4; p <= a1 + 4; p += (a1 - a0 + 8) / 6) s.Box(rail, p, p + 0.8, dd + 10, dd + 10.8, z0 + 2, z0 + 9);
                                s.Box(rail, a0 - 4, a1 + 4, dd + 10, dd + 10.8, z0 + 8.4, z0 + 9.6);
                                s.Box(rail, a0 - 4, a0 - 3.2, dd - 2, dd + 10.8, z0 + 8.4, z0 + 9.6); s.Box(rail, a1 + 3.2, a1 + 4, dd - 2, dd + 10.8, z0 + 8.4, z0 + 9.6);
                            }
                        }
                        else
                        {
                            s.Box(frame, w - 2, w - 1.4, a0 - 1, a1 + 1, wz0 - 1, wz1 + 1);
                            s.Box(glass, w - 2, w - 1.0, a0, a1, wz0, wz1);
                            s.Box(trim, w - 2, w + 1.2, a0 - 2, a1 + 2, wz0 - 2.4, wz0 - 1);
                        }
                    }
            }
            // the way in: a door with a canopy, three steps up to it
            double dpos = 7 * 24;
            s.Box(RMat.Of(Ramp.Wood, -1), dpos - 11, dpos + 11, dd - 2, dd - 1.0, 4, 28);
            s.Box(RMat.Lamp(Pal.WarmLight), dpos - 8, dpos - 1, dd - 2, dd - 0.8, 8, 24); s.Box(RMat.Lamp(Pal.WarmLight), dpos + 1, dpos + 8, dd - 2, dd - 0.8, 8, 24);
            s.Box(frame, dpos - 0.5, dpos + 0.5, dd - 1.0, dd - 0.6, 8, 24);
            s.Box(trim, dpos - 15, dpos + 15, dd - 2, dd + 12, 29, 31.4);
            s.Box(plinth, dpos - 15, dpos + 15, dd, dd + 9, 0, 2); s.Box(plinth, dpos - 13, dpos + 13, dd, dd + 6, 2, 4);
            s.Box(rail, dpos - 15, dpos - 14, dd + 10, dd + 11, 31, 31 + 0.1);
            // the roof, by the style of the block
            double rz = top;
            if (d.Style == 1)
            {
                s.Box(RMat.Of(Ramp.Wood, -1), 0, w, 0, dd, rz, rz + 2);
                s.Hull(RMat.Of(Ramp.Terra), -3, -3, rz + 2, w + 3, -3, rz + 2, -3, dd + 3, rz + 2, w + 3, dd + 3, rz + 2, -3, dd / 2, rz + 26, w + 3, dd / 2, rz + 26);
                foreach (double a in new[] { w * 0.3, w * 0.72 }) { s.Box(RMat.Of(Ramp.Brick, -1), a, a + 8, dd / 2 - 4, dd / 2 + 4, rz + 14, rz + 34); s.Box(RMat.Of(Ramp.Dark, 1), a - 1, a + 9, dd / 2 - 5, dd / 2 + 5, rz + 34, rz + 36); }
                s.Box(RMat.Of(Ramp.Stone), w * 0.5 - 7, w * 0.5 + 7, dd - 3, dd - 2, rz + 5, rz + 12);
            }
            else
            {
                s.Box(trim, 0.5, w - 0.5, 0.5, dd - 0.5, rz, rz + 3);
                s.Box(RMat.Of(Ramp.Concrete, 1), 3, w - 3, 3, dd - 3, rz + 2, rz + 3.2);
                s.Box(wall, w * 0.38, w * 0.38 + 30, dd * 0.3, dd * 0.3 + 26, rz + 3, rz + 17);                  // the stair house
                s.Box(RMat.Of(Ramp.Dark, 1), w * 0.38 + 8, w * 0.38 + 20, dd * 0.3 + 26, dd * 0.3 + 26.8, rz + 3, rz + 14);
                s.Box(trim, w * 0.38 - 1, w * 0.38 + 31, dd * 0.3 - 1, dd * 0.3 + 27, rz + 17, rz + 19);
                foreach (double a in new[] { w * 0.1, w * 0.78 }) { s.Box(RMat.Of(Ramp.Steel), a, a + 9, dd * 0.45, dd * 0.45 + 7, rz + 3, rz + 11); s.Frustum(RMat.Of(Ramp.Steel, 1), 'z', a + 4.5, dd * 0.45 + 3.5, rz + 11, 3, 3.5, 3.5, 8); }
                if (d.Style == 3)                                                                                   // the roof garden: beds, a pergola, a bench
                {
                    for (double a = w * 0.08; a < w * 0.34; a += 14) { s.Box(RMat.Of(Ramp.Wood, -1), a, a + 11, dd * 0.55, dd * 0.55 + 14, rz + 3, rz + 6); s.Box(RMat.Of(Ramp.Leaf, 1), a + 0.8, a + 10.2, dd * 0.55 + 0.8, dd * 0.55 + 13.2, rz + 6, rz + 8); }
                    foreach (double a in new[] { w * 0.62, w * 0.62 + 36 }) foreach (double b in new[] { dd * 0.52, dd * 0.52 + 24 }) s.Box(RMat.Of(Ramp.Wood), a, a + 1.8, b, b + 1.8, rz + 3, rz + 21);
                    for (double a = w * 0.62; a < w * 0.62 + 38; a += 6) s.Box(RMat.Of(Ramp.Wood, 1), a, a + 2, dd * 0.52, dd * 0.52 + 26, rz + 21, rz + 22.4);
                    s.Box(RMat.Of(Ramp.Wood, 1), w * 0.62 + 6, w * 0.62 + 30, dd * 0.52 + 10, dd * 0.52 + 14, rz + 3, rz + 8);
                }
                else if (d.Style == 2) { s.Frustum(RMat.Of(Ramp.Steel), 'z', w * 0.55, dd * 0.55, rz + 3, 28, 0.8, 0.5, 6); s.Box(RMat.Lamp(Pal.NeonRed), w * 0.55 - 1, w * 0.55 + 1, dd * 0.55 - 1, dd * 0.55 + 1, rz + 31, rz + 33); }
            }
            Sprite sp = s.Render(true);
            FaceText(sp, (d.Id + 1).ToString(), dpos + 18, dd + 0.4, 22, Pal.C(Ramp.Dark, 1), 1, false);
            return sp;
        }
    }
}
