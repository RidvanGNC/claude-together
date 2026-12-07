// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The houses of the zoo inside: floors and walls, and what lives behind the glass of the walls (terrariums, the great window of the aquarium with its fish and its diver).
    static partial class WorldArt
    {
        sealed class ZooHouseStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return r.Variant == 0 ? Ramp.Sand : r.Variant == 1 ? Ramp.Slate : r.Variant == 2 ? Ramp.Glass : r.Variant == 3 ? Ramp.White : Ramp.Cream; }
            public override Ramp Panel(Interior r) { return r.Variant == 0 ? Ramp.Wood : r.Variant == 1 ? Ramp.Blue : r.Variant == 2 ? Ramp.Stone : r.Variant == 3 ? Ramp.Green : Ramp.Terra; }
            public override Ramp Rail(Interior r) { return r.Variant == 1 ? Ramp.Steel : Ramp.Wood; }
            public override void Floor(Iso g, Interior r) { ZooRoomFloor(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { ZooRoomWallThing(g, r, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { ZooRoomLive(p, g, (ZooHouseLife)life, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeZooRoomThing(r, t); }
            public override bool Moving(List<Item> items, Iso g, InteriorLife life, RoomThing t, Box3 box, AnimFrame f) { return ZooRoomMoving(items, g, (ZooHouseLife)life, t, box, f); }
            public override int Look(RoomPerson q)
            {
                switch (q.Role)
                {
                    case ZooHouseLife.Keeper: return Casting.Keeper;
                    case ZooHouseLife.Vet: return Casting.Doctor;
                    case ZooHouseLife.Helper: return Casting.Nurse;
                    case ZooHouseLife.Cashier: return Casting.Assistant;
                    case ZooHouseLife.Barista: return Casting.Waiter;
                    case ZooHouseLife.Teacher: return Casting.Manager;
                    default: return 0;
                }
            }
            public override void Held(Px p, RoomPerson who, int fx, int fy, Facing face)
            {
                int dx = face == Facing.Left ? -5 : 3;
                if (who.Role == ZooHouseLife.Keeper && who.Carry == ZooHouseLife.Bucket) { p.R(fx + dx, fy - 8, 5, 4, C(Ramp.Steel, 2)); p.R(fx + dx, fy - 9, 5, 1, C(Ramp.Steel, 0)); return; }
                if (who.Carry == ZooHouseLife.Cup) { p.R(fx + dx, fy - 8, 2, 3, C(Ramp.Orange, 1)); p.R(fx + dx, fy - 8, 2, 1, C(Ramp.White, 3)); return; }
                base.Held(p, who, fx, fy, face);
            }
        }

        // ---------- the floor ----------

        static void ZooRoomFloor(Iso g, Interior r)
        {
            switch (r.Variant)
            {
                case ZooHouseInterior.Reptiles:
                    // dim clay tiles, a path of pale stones past the cases and prints that lead along it
                    Squares(g, 0, 0, r.W, r.D, 1.0, C(Ramp.Wood, 1), C(Ramp.Wood, 0), C(Ramp.Dark, 1));
                    g.Top(1.4, 1.5, 0, 21.2, 1.4, C(Ramp.Stone, 1));
                    g.Top(1.4, 8.1, 0, 21.2, 1.4, C(Ramp.Stone, 1));
                    g.Top(1.4, 2.9, 0, 1.4, 5.2, C(Ramp.Stone, 1)); g.Top(21.2, 2.9, 0, 1.4, 5.2, C(Ramp.Stone, 1)); g.Top(11.2, 9.5, 0, 1.6, 6.5, C(Ramp.Stone, 1));
                    for (int k = 0; k < 220; k++)
                    {
                        double i = 1.5 + (City.Hash(k, 11, 207) % 209) / 10.0, j = (k % 2 == 0 ? 1.55 : 8.15) + (City.Hash(k, 12, 207) % 12) / 10.0;
                        g.Top(i, j, 0, 0.16, 0.08, C(Ramp.Stone, k % 4 < 2 ? 0 : 2));
                    }
                    for (double j = 10.0; j < 15.2; j += 0.7)
                    {
                        double i = 11.6 + ((int)((j - 10) / 0.7) % 2) * 0.6;
                        g.Top(i, j, 0, 0.22, 0.2, C(Ramp.Yellow, 1)); g.Top(i - 0.1, j - 0.14, 0, 0.08, 0.08, C(Ramp.Yellow, 1)); g.Top(i + 0.2, j - 0.14, 0, 0.08, 0.08, C(Ramp.Yellow, 1));
                    }
                    break;
                case ZooHouseInterior.Aquarium:
                    Squares(g, 0, 0, r.W, r.D, 1.0, C(Ramp.Blue, 0), C(Ramp.Slate, 1), C(Ramp.Dark, 1));
                    for (int k = 0; k < 90; k++) { double i = (City.Hash(k, 1, 201) % 230) / 10.0, j = (City.Hash(k, 2, 201) % 80) / 10.0; g.Top(i, j, 0, 0.5, 0.12, C(Ramp.Blue, 1)); }          // light that comes through the water
                    break;
                case ZooHouseInterior.Aviary:
                    g.Top(0, 0, 0, r.W, r.D, C(Ramp.Grass, 2));
                    for (int k = 0; k < 420; k++)
                    {
                        double i = (City.Hash(k, 3, 203) % 238) / 10.0, j = (City.Hash(k, 4, 203) % 158) / 10.0;
                        g.Top(i, j, 0, 0.14, 0.06, C(Ramp.Grass, k % 2 == 0 ? 1 : 3));
                    }
                    for (int k = 0; k < 70; k++)
                    {
                        // little heaps of flowers in the grass
                        double i = (City.Hash(k, 7, 209) % 232) / 10.0, j = (City.Hash(k, 8, 209) % 152) / 10.0;
                        int bloom = C(k % 3 == 0 ? Ramp.Red : k % 3 == 1 ? Ramp.Yellow : Ramp.White, 3);
                        g.Top(i, j, 0, 0.09, 0.09, bloom); g.Top(i + 0.22, j + 0.06, 0, 0.09, 0.09, bloom); g.Top(i + 0.08, j + 0.24, 0, 0.09, 0.09, bloom);
                    }
                    // the path: in at the door, round the pond
                    g.Top(10.5, 11.6, 0, 3.0, 4.4, C(Ramp.Sand, 3));
                    g.Top(3.0, 10.6, 0, 18.0, 2.0, C(Ramp.Sand, 3));
                    g.Top(6.4, 6.8, 0, 11.4, 1.6, C(Ramp.Sand, 3));
                    g.Top(6.4, 8.4, 0, 1.8, 2.2, C(Ramp.Sand, 3)); g.Top(16.0, 8.4, 0, 1.8, 2.2, C(Ramp.Sand, 3));
                    for (int k = 0; k < 160; k++) { double i = 3 + (City.Hash(k, 5, 205) % 178) / 10.0, j = 10.7 + (City.Hash(k, 6, 205) % 17) / 10.0; g.Top(i, j, 0, 0.1, 0.06, C(Ramp.Sand, 1)); }
                    break;
                case ZooHouseInterior.Clinic:
                    Squares(g, 0, 0, r.W, 12.5, 0.8, C(Ramp.White, 3), C(Ramp.White, 2), C(Ramp.Stone, 2));
                    g.Top(0, 12.5, 0, r.W, r.D - 12.5, C(Ramp.Wood, 2));
                    for (double j = 12.9; j < r.D; j += 0.5) g.Line(g.X(0, j), g.Y(0, j, 0), g.X(r.W, j), g.Y(r.W, j, 0), C(Ramp.Wood, 1), 1);
                    g.Top(8.6, 5.0, 0, 4.4, 3.4, C(Ramp.Green, 3));
                    break;
                default:
                    g.Top(0, 0, 0, 12.0, r.D, C(Ramp.Wood, 3));
                    for (double j = 0.45; j < r.D; j += 0.45) g.Line(g.X(0, j), g.Y(0, j, 0), g.X(12, j), g.Y(12, j, 0), C(Ramp.Wood, 2), 1);
                    Squares(g, 12.0, 0, r.W - 12.0, r.D, 1.0, C(Ramp.Cream, 3), C(Ramp.Terra, 3), C(Ramp.Terra, 2));
                    break;
            }
            double doorW = r.DoorTo - r.DoorFrom;
            g.Top(r.DoorFrom, r.D - 0.7, 0, doorW, 0.7, C(Ramp.Dark, 1));
            g.Top(r.DoorFrom + 0.15, r.D - 0.58, 0, doorW - 0.3, 0.45, C(Ramp.Green, 1));
        }

        // ---------- the far walls ----------

        static void ZooRoomWallThing(Iso g, Interior r, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            double m = (w.A + w.B) / 2;
            switch (w.Kind)
            {
                case ZooRoomWall.Tank:
                case ZooRoomWall.GreatTank:
                    quad(w.A - 0.18, w.B + 0.18, w.Z0 - 3, w.Z1 + 3, C(r.Variant == 1 ? Ramp.Steel : Ramp.Wood, 0));
                    quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Dark, 1));
                    quad(w.A - 0.22, w.B + 0.22, w.Z0 - 5, w.Z0 - 3, C(r.Variant == 1 ? Ramp.Steel : Ramp.Wood, 2));
                    break;
                case ZooRoomWall.Net:
                    {
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Glass, 3));
                        // leaves of the world outside, then the wires
                        for (int k = 0; k < 16; k++)
                        {
                            double s = w.A + 0.3 + (City.Hash(k, w.Seed, 207) % 100) / 100.0 * (w.B - w.A - 0.6), z = w.Z0 + 3 + City.Hash(w.Seed, k, 209) % 14;
                            g.Poly(C(Ramp.Leaf, k % 2 + 1), Round(g, w, s, z, 3.5 + k % 3));
                        }
                        for (double s = w.A; s <= w.B + 0.01; s += 0.45) { Point a = OnFar(g, w, s, w.Z0), b = OnFar(g, w, s, w.Z1); g.Line(a.X, a.Y, b.X, b.Y, C(Ramp.Steel, 1), 1); }
                        for (double z = w.Z0; z <= w.Z1 + 0.01; z += 8) { Point a = OnFar(g, w, w.A, z), b = OnFar(g, w, w.B, z); g.Line(a.X, a.Y, b.X, b.Y, C(Ramp.Steel, 1), 1); }
                        quad(w.A - 0.12, w.A, w.Z0 - 2, w.Z1 + 1, C(Ramp.Wood, 1));
                        break;
                    }
                case ZooRoomWall.Window:
                    quad(w.A - 0.12, w.B + 0.12, w.Z0 - 2.5, w.Z1 + 2.5, C(Ramp.White, 3)); quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Glass, 3));
                    quad(w.A, w.B, w.Z0, w.Z0 + 7, C(Ramp.Grass, 2));
                    quad(m - 0.03, m + 0.03, w.Z0, w.Z1, C(Ramp.White, 3));
                    break;
                case ZooRoomWall.Poster:
                    quad(w.A - 0.08, w.B + 0.08, w.Z0 - 1.5, w.Z1 + 1.5, C(Ramp.Wood, 1)); quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Yellow, 3));
                    quad(w.A, w.B, w.Z0, w.Z0 + 8, C(Ramp.Grass, 2));
                    g.Poly(C(Ramp.Orange, 2), Round(g, w, m, w.Z0 + 12, 5)); g.Poly(C(Ramp.Orange, 2), Round(g, w, m + 0.18, w.Z0 + 18, 3.2));
                    break;
                case ZooRoomWall.Board:
                    quad(w.A - 0.1, w.B + 0.1, w.Z0 - 2, w.Z1 + 2, C(Ramp.Wood, 0)); quad(w.A, w.B, w.Z0, w.Z1, r.Variant == 3 ? C(Ramp.White, 3) : C(Ramp.Pine, 0));
                    for (int k = 0; k < 5; k++)
                    {
                        double z = w.Z1 - 5 - k * 4.4;
                        if (z < w.Z0 + 2) break;
                        int ink = r.Variant == 3 ? C(k % 2 == 0 ? Ramp.Blue : Ramp.Red, 1) : C(Ramp.Cream, 2);
                        quad(w.A + 0.2, w.A + 0.5 + (City.Hash(k, 1, 211) % 12) / 10.0, z, z + 1.4, ink);
                        quad(w.B - 0.7, w.B - 0.2, z, z + 1.4, ink);
                    }
                    break;
                case ZooRoomWall.Door:
                    quad(w.A - 0.1, w.B + 0.1, 0, w.Z1 + 2, C(Ramp.Steel, 2)); quad(w.A, w.B, 0, w.Z1, C(Ramp.Pine, 1));
                    quad(w.B - 0.3, w.B - 0.16, 16, 22, C(Ramp.Steel, 3));
                    quad(m - 0.3, m + 0.3, 24, 31, C(Ramp.Glass, 2));
                    break;
                case ZooRoomWall.Shelves:
                    quad(w.A, w.B, w.Z0 - 2, w.Z1 + 2, C(Ramp.Wood, 1));
                    for (int row = 0; row < 3; row++)
                    {
                        double z = w.Z0 + row * 10.4;
                        quad(w.A, w.B, z, z + 1.6, C(Ramp.Wood, 3));
                        for (double s = w.A + 0.25; s < w.B - 0.3; s += 0.5)
                        {
                            int h = City.Hash((int)(s * 10), row + w.Seed * 7, 213);
                            Ramp toy = h % 5 == 0 ? Ramp.Orange : h % 5 == 1 ? Ramp.Yellow : h % 5 == 2 ? Ramp.Sea : h % 5 == 3 ? Ramp.White : Ramp.Red;
                            g.Poly(C(toy, 2), Round(g, w, s + 0.1, z + 4.4, 3.2)); g.Poly(C(toy, 2), Round(g, w, s + 0.1, z + 7.6, 2.2));
                        }
                    }
                    break;
                case ZooRoomWall.Clock:
                    g.Poly(C(Ramp.Dark, 1), Round(g, w, m, (w.Z0 + w.Z1) / 2, 8.5));
                    g.Poly(C(Ramp.White, 3), Round(g, w, m, (w.Z0 + w.Z1) / 2, 7.0));
                    break;
            }
        }

        // ---------- what lives behind the glass of the walls ----------

        static void ZooRoomLive(Px p, Iso g, ZooHouseLife life, AnimFrame f)
        {
            double t = f.Ms / 1000.0;
            foreach (WallThing w in life.Room.Walls)
            {
                if (w.Kind == ZooRoomWall.GreatTank) GreatTank(g, w, t, ZooHouseLife.Feeding(life.Now, f.Hour));
                else if (w.Kind == ZooRoomWall.Tank && life.Variant == ZooHouseInterior.Aquarium) SmallTank(g, w, t);
                else if (w.Kind == ZooRoomWall.Tank) Terrarium(g, w, t);
                else if (w.Kind == ZooRoomWall.Clock)
                {
                    double m = (w.A + w.B) / 2, mid = (w.Z0 + w.Z1) / 2, ha = (f.Hour % 12) * Math.PI / 6, ma = ((f.Hour * 60) % 60) * Math.PI / 30;
                    Point c = OnFar(g, w, m, mid), hp = OnFar(g, w, m + Math.Sin(ha) * 3.5 / 24.0, mid + Math.Cos(ha) * 3.5), mp = OnFar(g, w, m + Math.Sin(ma) * 5.5 / 24.0, mid + Math.Cos(ma) * 5.5);
                    g.Line(c.X, c.Y, hp.X, hp.Y, 0x14141C, 2); g.Line(c.X, c.Y, mp.X, mp.Y, 0x14141C, 1);
                }
            }
        }

        // a fish on a far wall: where its middle is, half its length (pixels) and half its height, and the way it swims (+1 along the wall)
        static void WallFish(Iso g, WallThing w, double s, double z, double len, double high, int way, int body, int fin)
        {
            double a = len / 24.0 * way;
            g.Poly(body, OnFar(g, w, s - a, z), OnFar(g, w, s - a * 0.3, z + high), OnFar(g, w, s + a * 0.5, z + high * 0.8), OnFar(g, w, s + a, z), OnFar(g, w, s + a * 0.5, z - high * 0.8), OnFar(g, w, s - a * 0.3, z - high));
            g.Poly(fin, OnFar(g, w, s - a * 0.8, z), OnFar(g, w, s - a * 1.5, z + high), OnFar(g, w, s - a * 1.5, z - high));
            if (len >= 4) { Point eye = OnFar(g, w, s + a * 0.6, z + high * 0.2); g.P.R(eye.X, eye.Y, 1, 1, 0x101018); }
        }

        // goes to and fro in a stretch: the place, and the way
        static double ToAndFro(double t, double long_, out int way)
        {
            double s = t % (long_ * 2);
            way = s < long_ ? 1 : -1;
            return s < long_ ? s : long_ * 2 - s;
        }

        static void Water(Iso g, WallThing w)
        {
            double high = w.Z1 - w.Z0;
            g.Poly(C(Ramp.Sea, 2), WallQuad(g, w.North, w.A, w.B, w.Z0 + high * 0.66, w.Z1));
            g.Poly(C(Ramp.Sea, 1), WallQuad(g, w.North, w.A, w.B, w.Z0 + high * 0.33, w.Z0 + high * 0.66));
            g.Poly(C(Ramp.Sea, 0), WallQuad(g, w.North, w.A, w.B, w.Z0, w.Z0 + high * 0.33));
        }

        static void Weeds(Iso g, WallThing w, double s, double z, double tall, double t, int rgb)
        {
            Point from = OnFar(g, w, s, z);
            for (int k = 1; k <= 4; k++)
            {
                Point to = OnFar(g, w, s + Math.Sin(t * 1.3 + s * 3 + k) * 0.07 * k / 2, z + tall * k / 4);
                g.Line(from.X, from.Y, to.X, to.Y, rgb, 2);
                from = to;
            }
        }

        static void GreatTank(Iso g, WallThing w, double t, bool feeding)
        {
            Water(g, w);
            double z0 = w.Z0, z1 = w.Z1, long_ = w.B - w.A;
            // beams of light from above
            for (double s = w.A + 2; s < w.B - 2; s += 4.6)
                Glaze(g.P.G, 0xCFF2FF, 26, OnFar(g, w, s + Math.Sin(t * 0.3 + s) * 0.3, z1), OnFar(g, w, s + 0.7 + Math.Sin(t * 0.3 + s) * 0.3, z1), OnFar(g, w, s + 1.9, z0), OnFar(g, w, s + 0.6, z0));
            // the bottom: sand, rocks, corals and weeds
            g.Poly(C(Ramp.Sand, 1), WallQuad(g, w.North, w.A, w.B, z0, z0 + 4));
            for (int k = 0; k < 14; k++)
            {
                double s = w.A + 0.6 + (City.Hash(k, 1, 215) % 1000) / 1000.0 * (long_ - 1.2);
                if (k % 3 == 0) { g.Poly(C(Ramp.Slate, 1), Round(g, w, s, z0 + 4, 5 + k % 4)); g.Poly(C(Ramp.Slate, 2), Round(g, w, s - 0.05, z0 + 6, 3)); }
                else if (k % 3 == 1) { Ramp coral = k % 2 == 0 ? Ramp.Red : Ramp.Orange; for (int b = -1; b <= 1; b++) { Point a = OnFar(g, w, s, z0 + 3), c = OnFar(g, w, s + b * 0.22, z0 + 10 + Math.Abs(b) * -2 + k % 4); g.Line(a.X, a.Y, c.X, c.Y, C(coral, 2), 2); g.P.R(c.X - 1, c.Y - 1, 3, 3, C(coral, 3)); } }
                else Weeds(g, w, s, z0 + 3, 12 + k % 9, t, C(Ramp.Pine, 2));
            }
            // three schools of small fish
            int[][] school = { new[] { C(Ramp.Yellow, 2), C(Ramp.Orange, 2) }, new[] { C(Ramp.Steel, 3), C(Ramp.Steel, 1) }, new[] { C(Ramp.Orange, 2), C(Ramp.White, 3) } };
            for (int n = 0; n < 3; n++)
            {
                int way;
                double centre = w.A + 2.0 + ToAndFro(t * (0.7 + n * 0.23) + n * 7, long_ - 4.0, out way), high = z0 + 15 + n * 8 + Math.Sin(t * 0.5 + n * 2) * 3;
                for (int k = 0; k < 13; k++)
                {
                    double ds = ((City.Hash(n, k, 217) % 100) - 50) / 40.0, dz = (City.Hash(k, n, 219) % 100 - 50) / 8.0;
                    WallFish(g, w, centre + ds, high + dz + Math.Sin(t * 3 + k) * 0.7, 3.2, 1.6, way, school[n][0], school[n][1]);
                }
            }
            // a shark that takes its time, a ray, a turtle
            int dir;
            double shark = w.A + 1.6 + ToAndFro(t * 0.55 + 3, long_ - 3.2, out dir);
            double sz = z0 + 27 + Math.Sin(t * 0.23) * 4, sl = 20.0 / 24.0 * dir;
            WallFish(g, w, shark, sz, 20, 5, dir, C(Ramp.Slate, 2), C(Ramp.Slate, 1));
            g.Poly(C(Ramp.Slate, 1), OnFar(g, w, shark - sl * 0.1, sz + 4.5), OnFar(g, w, shark - sl * 0.35, sz + 11), OnFar(g, w, shark + sl * 0.25, sz + 4));
            g.Poly(C(Ramp.White, 2), OnFar(g, w, shark - sl * 0.4, sz - 3), OnFar(g, w, shark + sl * 0.8, sz - 2), OnFar(g, w, shark + sl * 0.1, sz - 4.4));
            double ray = w.A + 1.4 + ToAndFro(t * 0.4 + 14, long_ - 2.8, out dir), rz = z0 + 11 + Math.Sin(t * 0.4 + 1) * 2, flap = Math.Sin(t * 2.4) * 4;
            g.Poly(C(Ramp.Slate, 3), OnFar(g, w, ray - 0.7, rz), OnFar(g, w, ray, rz + 2 + flap), OnFar(g, w, ray + 0.55, rz), OnFar(g, w, ray, rz - 2 - flap * 0.4));
            Point tail = OnFar(g, w, ray - 0.7 * dir, rz), tip = OnFar(g, w, ray - 1.6 * dir, rz - 1);
            g.Line(tail.X, tail.Y, tip.X, tip.Y, C(Ramp.Slate, 2), 1);
            double turtle = w.A + 1.2 + ToAndFro(t * 0.3 + 31, long_ - 2.4, out dir), tz = z0 + 33 + Math.Sin(t * 0.31) * 3, paddle = Math.Sin(t * 2) * 2.5;
            g.Poly(C(Ramp.Pine, 2), Round(g, w, turtle, tz, 5)); g.Poly(C(Ramp.Pine, 3), Round(g, w, turtle, tz + 1, 3));
            g.Poly(C(Ramp.Grass, 3), Round(g, w, turtle + 0.28 * dir, tz, 2.4));
            g.Poly(C(Ramp.Grass, 2), OnFar(g, w, turtle + 0.1 * dir, tz - 2), OnFar(g, w, turtle + 0.35 * dir, tz - 7 - paddle), OnFar(g, w, turtle - 0.05 * dir, tz - 4));
            // the diver who feeds them
            if (feeding)
            {
                double d = w.A + long_ * 0.62 + Math.Sin(t * 0.35) * 1.2, dz = z0 + 21 + Math.Sin(t * 0.9) * 2;
                g.Poly(C(Ramp.Dark, 1), OnFar(g, w, d - 0.5, dz - 1), OnFar(g, w, d + 0.2, dz + 3), OnFar(g, w, d + 0.35, dz - 3), OnFar(g, w, d - 0.45, dz - 5));
                g.Poly(C(Ramp.Sand, 3), Round(g, w, d + 0.38, dz + 3, 3.2)); g.Poly(C(Ramp.Glass, 3), Round(g, w, d + 0.46, dz + 3, 1.6));
                g.Poly(C(Ramp.Yellow, 2), OnFar(g, w, d - 0.25, dz + 2), OnFar(g, w, d + 0.1, dz + 4), OnFar(g, w, d + 0.05, dz + 1));
                for (int leg = 0; leg < 2; leg++)
                {
                    double kick = Math.Sin(t * 4 + leg * Math.PI) * 3;
                    Point a = OnFar(g, w, d - 0.45, dz - 3), b = OnFar(g, w, d - 0.95, dz - 5 + kick), c = OnFar(g, w, d - 1.2, dz - 6 + kick * 1.4);
                    g.Line(a.X, a.Y, b.X, b.Y, C(Ramp.Dark, 1), 3); g.Line(b.X, b.Y, c.X, c.Y, C(Ramp.Yellow, 2), 2);
                }
                for (int k = 0; k < 9; k++)
                {
                    double fall = (t * 0.45 + k * 0.17) % 1.0;
                    Point crumb = OnFar(g, w, d + 0.7 + fall * 0.8 + Math.Sin(k * 2.0) * 0.4, dz + 2 - fall * 14);
                    g.P.R(crumb.X, crumb.Y, 2, 2, C(Ramp.Orange, 3));
                }
            }
            // bubbles, then the frames of the panes over everything
            for (int k = 0; k < 26; k++)
            {
                double s = w.A + 0.4 + (City.Hash(k, 3, 221) % 1000) / 1000.0 * (long_ - 0.8), up = (t * (6 + k % 5) + City.Hash(k, 4, 221) % 40) % (z1 - z0 - 3);
                Point b = OnFar(g, w, s + Math.Sin(t * 2 + k) * 0.05, z0 + 2 + up);
                g.P.RA(b.X, b.Y, 1 + k % 2, 1 + k % 2, 0xE8FAFF, 170);
            }
            for (double s = w.A + long_ / 4; s < w.B - 1; s += long_ / 4) g.Poly(C(Ramp.Steel, 1), WallQuad(g, w.North, s - 0.05, s + 0.05, z0, z1));
            Glaze(g.P.G, 0xFFFFFF, 20, OnFar(g, w, w.A + 1.0, z1), OnFar(g, w, w.A + 2.2, z1), OnFar(g, w, w.A + 0.6, z0), OnFar(g, w, w.A + 0.1, z0));
        }

        static void SmallTank(Iso g, WallThing w, double t)
        {
            Water(g, w);
            double z0 = w.Z0, mid = (w.A + w.B) / 2;
            g.Poly(C(Ramp.Sand, 1), WallQuad(g, w.North, w.A, w.B, z0, z0 + 3));
            if (w.Seed == 0)
            {
                // jellyfish that open and close
                for (int k = 0; k < 4; k++)
                {
                    double beat = 0.5 + 0.5 * Math.Sin(t * 1.8 + k * 1.7), s = w.A + 0.45 + k * 0.68 + Math.Sin(t * 0.3 + k) * 0.12, z = z0 + 9 + (k * 7) % 14 + Math.Sin(t * 0.45 + k * 2) * 3;
                    double wide = 4.5 - beat * 1.2, tall = 3 + beat * 1.5;
                    int colour = C(k % 2 == 0 ? Ramp.Red : Ramp.White, 3);
                    g.Poly(colour, OnFar(g, w, s - wide / 24.0, z), OnFar(g, w, s - wide / 40.0, z + tall), OnFar(g, w, s + wide / 40.0, z + tall), OnFar(g, w, s + wide / 24.0, z));
                    for (int n = -1; n <= 1; n++) { Point a = OnFar(g, w, s + n * 0.09, z), b = OnFar(g, w, s + n * 0.09 + Math.Sin(t * 2 + n + k) * 0.05, z - 7); g.Line(a.X, a.Y, b.X, b.Y, colour, 1); }
                }
            }
            else if (w.Seed == 1)
            {
                // clownfish over their anemone
                for (int k = 0; k < 9; k++) Weeds(g, w, mid - 0.45 + k * 0.11, z0 + 2, 8 + (k * 3) % 5, t * 1.4, C(k % 2 == 0 ? Ramp.Orange : Ramp.Yellow, 3));
                for (int k = 0; k < 4; k++)
                {
                    int way;
                    double s = w.A + 0.4 + ToAndFro(t * (0.5 + k * 0.13) + k, w.B - w.A - 0.8, out way), z = z0 + 11 + k * 4 + Math.Sin(t * 2 + k) * 1.5;
                    WallFish(g, w, s, z, 5, 2.6, way, C(Ramp.Orange, 2), C(Ramp.Orange, 1));
                    g.Poly(C(Ramp.White, 3), WallQuad(g, w.North, s - 0.02, s + 0.03, z - 2.2, z + 2.2));
                }
            }
            else
            {
                // seahorses that hold on to weeds
                for (int k = 0; k < 3; k++)
                {
                    double s = w.A + 0.6 + k * 0.9;
                    Weeds(g, w, s + 0.15, z0 + 2, 18 + k * 2, t, C(Ramp.Pine, 2));
                    double z = z0 + 11 + k * 3 + Math.Sin(t * 0.8 + k * 2) * 1.5;
                    int colour = C(k == 1 ? Ramp.Orange : Ramp.Yellow, 2);
                    Point head = OnFar(g, w, s, z + 7), neck = OnFar(g, w, s - 0.07, z + 4), belly = OnFar(g, w, s + 0.02, z), curl = OnFar(g, w, s - 0.06, z - 4), end = OnFar(g, w, s + 0.04, z - 3), snout = OnFar(g, w, s + 0.2, z + 6);
                    g.Line(head.X, head.Y, neck.X, neck.Y, colour, 3); g.Line(neck.X, neck.Y, belly.X, belly.Y, colour, 4); g.Line(belly.X, belly.Y, curl.X, curl.Y, colour, 2); g.Line(curl.X, curl.Y, end.X, end.Y, colour, 1);
                    g.Line(head.X, head.Y, snout.X, snout.Y, colour, 2);
                }
            }
            for (int k = 0; k < 6; k++)
            {
                Point b = OnFar(g, w, w.A + 0.2 + k * 0.45, z0 + 2 + (t * 5 + k * 9) % (w.Z1 - z0 - 3));
                g.P.RA(b.X, b.Y, 1, 1, 0xE8FAFF, 170);
            }
        }

        // one terrarium: rock behind, earth below, a branch, a lamp, and who lives there
        static void Terrarium(Iso g, WallThing w, double t)
        {
            double z0 = w.Z0, z1 = w.Z1, mid = (w.A + w.B) / 2, long_ = w.B - w.A;
            bool damp = w.Seed % 3 == 1;
            g.Poly(C(damp ? Ramp.Pine : Ramp.Wood, 0), WallQuad(g, w.North, w.A, w.B, z0, z1));
            for (int k = 0; k < 9; k++) g.Poly(C(damp ? Ramp.Pine : Ramp.Wood, 1), Round(g, w, w.A + 0.3 + (City.Hash(k, w.Seed, 223) % 100) / 100.0 * (long_ - 0.6), z0 + 8 + City.Hash(w.Seed, k, 225) % 14, 4 + k % 3));
            g.Poly(C(Ramp.Sand, damp ? 0 : 2), WallQuad(g, w.North, w.A, w.B, z0, z0 + 5));
            Glaze(g.P.G, 0xFFE6A0, 40, OnFar(g, w, mid - 0.2, z1), OnFar(g, w, mid + 0.2, z1), OnFar(g, w, mid + 0.9, z0 + 4), OnFar(g, w, mid - 0.9, z0 + 4));
            g.Poly(C(Ramp.Dark, 2), WallQuad(g, w.North, mid - 0.3, mid + 0.3, z1 - 2.5, z1));
            Point a = OnFar(g, w, w.A + 0.2, z0 + 4), b = OnFar(g, w, mid, z0 + 13), c = OnFar(g, w, w.B - 0.2, z0 + 16);
            g.Line(a.X, a.Y, b.X, b.Y, C(Ramp.Wood, 3), 3); g.Line(b.X, b.Y, c.X, c.Y, C(Ramp.Wood, 3), 2);
            for (int k = 0; k < (damp ? 6 : 2); k++) Weeds(g, w, w.A + 0.25 + k * 0.5, z0 + 4, 7 + (k * 4) % 9, t * 0.2, C(Ramp.Leaf, 2));
            switch (w.Seed % 8)
            {
                case 0: case 6:
                    {
                        // a snake along the branch; its head moves to and fro
                        int colour = C(w.Seed == 0 ? Ramp.Orange : Ramp.Grass, 2), mark = C(w.Seed == 0 ? Ramp.Dark : Ramp.Yellow, 2);
                        Point last = OnFar(g, w, mid - 1.1, z0 + 6);
                        for (int k = 1; k <= 22; k++)
                        {
                            double s = mid - 1.1 + k * 0.09, z = z0 + 7 + k * 0.32 + Math.Sin(k * 0.75) * 2.6 + (k > 18 ? Math.Sin(t * 0.9) * (k - 18) * 0.6 : 0);
                            Point next = OnFar(g, w, s, z);
                            g.Line(last.X, last.Y, next.X, next.Y, k % 4 == 0 ? mark : colour, 3);
                            last = next;
                        }
                        g.P.R(last.X - 1, last.Y - 2, 4, 3, colour); g.P.R(last.X + 1, last.Y - 2, 1, 1, 0x101018);
                        if ((int)(t * 2) % 7 == 0) g.P.R(last.X + 3, last.Y, 3, 1, 0xE03030);
                        break;
                    }
                case 1: case 5:
                    {
                        // a lizard that climbs a little and waits
                        double move = Math.Sin(t * 0.25 + w.Seed) * 0.35, s = mid + move, z = z0 + 15 + move * 7;
                        int colour = C(w.Seed == 1 ? Ramp.Grass : Ramp.Sand, 3);
                        g.Poly(colour, Round(g, w, s, z, 3.2)); g.Poly(colour, Round(g, w, s + 0.22, z + 1.6, 2.4));
                        Point root = OnFar(g, w, s - 0.1, z - 0.5), tip = OnFar(g, w, s - 0.8, z - 5);
                        g.Line(root.X, root.Y, tip.X, tip.Y, colour, 2);
                        foreach (double leg in new[] { -0.08, 0.14 }) { Point hip = OnFar(g, w, s + leg, z - 1), foot = OnFar(g, w, s + leg + 0.08, z - 5); g.Line(hip.X, hip.Y, foot.X, foot.Y, colour, 1); }
                        Point eye = OnFar(g, w, s + 0.26, z + 2.4); g.P.R(eye.X, eye.Y, 1, 1, 0x101018);
                        break;
                    }
                case 2:
                    {
                        // a chameleon with a curled tail that shoots out its tongue now and then
                        double s = mid - 0.2, z = z0 + 15;
                        int colour = C(Ramp.Leaf, 3);
                        g.Poly(colour, Round(g, w, s, z, 4.6)); g.Poly(colour, Round(g, w, s + 0.26, z + 1.8, 3));
                        g.Poly(C(Ramp.Yellow, 3), Round(g, w, s + 0.3, z + 2.2, 1.4));
                        for (int k = 0; k < 10; k++) { double ang = k * 0.65, rad = 5.2 - k * 0.45; Point q = OnFar(g, w, s - 0.34 + Math.Cos(ang + 2.4) * rad / 24.0, z - 3 + Math.Sin(ang + 2.4) * rad); g.P.R(q.X - 1, q.Y - 1, 2, 2, colour); }
                        if (t % 9 < 0.5) { Point from = OnFar(g, w, s + 0.36, z + 1), to = OnFar(g, w, s + 1.1, z + 3); g.Line(from.X, from.Y, to.X, to.Y, C(Ramp.Red, 3), 1); g.P.R(to.X - 1, to.Y - 1, 3, 2, C(Ramp.Red, 3)); }
                        break;
                    }
                case 3:
                    // bright frogs that sit and now and then hop
                    for (int k = 0; k < 3; k++)
                    {
                        double hop = (t + k * 3.1) % 8.0, up = hop < 0.6 ? Math.Sin(hop / 0.6 * Math.PI) * 6 : 0, s = w.A + 0.5 + k * 0.9, z = z0 + 6 + up;
                        Ramp skin = k == 0 ? Ramp.Blue : k == 1 ? Ramp.Yellow : Ramp.Red;
                        g.Poly(C(skin, 2), Round(g, w, s, z, 2.8)); g.Poly(C(skin, 3), Round(g, w, s + 0.08, z + 2.2, 1.6));
                        Point eye = OnFar(g, w, s + 0.1, z + 3); g.P.R(eye.X, eye.Y, 1, 1, 0x101018);
                        Point hip = OnFar(g, w, s - 0.05, z - 1), foot = OnFar(g, w, s - 0.2, z - 2.5); g.Line(hip.X, hip.Y, foot.X, foot.Y, C(skin, 1), 2);
                    }
                    break;
                case 4:
                    {
                        // an iguana on the branch with a ridge down its back
                        double s = mid, z = z0 + 14, nod = Math.Max(0, Math.Sin(t * 0.7)) * 1.5;
                        int colour = C(Ramp.Pine, 3);
                        g.Poly(colour, OnFar(g, w, s - 0.45, z - 1), OnFar(g, w, s - 0.2, z + 3), OnFar(g, w, s + 0.3, z + 4), OnFar(g, w, s + 0.45, z + 1), OnFar(g, w, s, z - 1.5));
                        g.Poly(colour, Round(g, w, s + 0.55, z + 4 + nod, 2.8));
                        Point root = OnFar(g, w, s - 0.4, z), tip = OnFar(g, w, s - 1.15, z - 6);
                        g.Line(root.X, root.Y, tip.X, tip.Y, colour, 2);
                        for (int k = 0; k < 6; k++) { Point q = OnFar(g, w, s - 0.25 + k * 0.13, z + 4.6); g.P.R(q.X, q.Y - 1, 1, 2, C(Ramp.Orange, 3)); }
                        Point eye = OnFar(g, w, s + 0.6, z + 4.6 + nod); g.P.R(eye.X, eye.Y, 1, 1, 0x101018);
                        break;
                    }
                default:
                    {
                        // a terrapin in a shallow dish of water
                        g.Poly(C(Ramp.Sea, 2), WallQuad(g, w.North, mid - 0.9, mid + 0.9, z0 + 1, z0 + 6));
                        int way;
                        double s = mid - 0.5 + ToAndFro(t * 0.12, 1.0, out way);
                        g.Poly(C(Ramp.Leaf, 1), Round(g, w, s, z0 + 7, 4)); g.Poly(C(Ramp.Leaf, 2), Round(g, w, s, z0 + 8, 2.4)); g.Poly(C(Ramp.Yellow, 1), Round(g, w, s + 0.2 * way, z0 + 8, 1.8));
                        break;
                    }
            }
            // the glass
            Glaze(g.P.G, 0xFFFFFF, 26, OnFar(g, w, w.A + 0.3, z1), OnFar(g, w, w.A + 0.8, z1), OnFar(g, w, w.A + 0.35, z0), OnFar(g, w, w.A + 0.05, z0));
        }
    }
}
