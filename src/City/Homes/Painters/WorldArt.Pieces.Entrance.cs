// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ClaudeTogether
{
    // The entrance of a block and its landings: floor, far walls, doors of the flats, what hangs on the walls, the porter's desk, the bench, the mailboxes and the
    // other things, and the door of the building. The stair and the lift are in WorldArt.EntranceStair.cs. The pieces that are used from are painted in
    // centimetres in their own frame (see WorldArt.HomeKit.cs; sizes, parts and places in Homes/Model/HomePieces.Entrance.cs).
    static partial class WorldArt
    {
        // ---------- the four looks of entrances (by design) ----------

        sealed class EntranceLook
        {
            public int Id;                          // 0 marble, 1 terrazzo and green paint, 2 patterned cement tiles, 3 dark stone and wood
            public Ramp Upper, Wall, Trim, Dado, FloorA, FloorB, Tread, Riser, Nosing, Metal, Rail, Knob, Stringer, LiftFrame, LiftDoor, Cabin, Door, Box;
            public int DadoBias, MetalBias, RailBias, StringerBias, LiftBias, DoorBias;
            public bool Runner, Glassy, Ornate;
        }

        static EntranceLook[] entranceLooks;

        static EntranceLook LookOfEntrance(Interior r)
        {
            if (entranceLooks == null)
            {
                entranceLooks = new[]
                {
                    new EntranceLook { Id = 0, Upper = Ramp.Cream, Wall = Ramp.Cream, Trim = Ramp.White, Dado = Ramp.White, DadoBias = -1, FloorA = Ramp.White, FloorB = Ramp.Cream,
                        Tread = Ramp.White, Riser = Ramp.Stone, Nosing = Ramp.White, Metal = Ramp.Dark, MetalBias = 1, Rail = Ramp.Wood, Knob = Ramp.Yellow, Stringer = Ramp.Stone, Ornate = true,
                        LiftFrame = Ramp.Yellow, LiftBias = -1, LiftDoor = Ramp.Sand, Cabin = Ramp.Wood, Door = Ramp.Wood, Box = Ramp.Yellow },
                    new EntranceLook { Id = 1, Upper = Ramp.White, Wall = Ramp.Cream, Trim = Ramp.Concrete, Dado = Ramp.Green, DadoBias = -1, FloorA = Ramp.Concrete, FloorB = Ramp.Concrete,
                        Tread = Ramp.Concrete, Riser = Ramp.Stone, Nosing = Ramp.Yellow, Metal = Ramp.Dark, MetalBias = 1, Rail = Ramp.Wood, RailBias = -1, Knob = Ramp.Wood, Stringer = Ramp.Green, StringerBias = -1,
                        LiftFrame = Ramp.Steel, LiftDoor = Ramp.Steel, Cabin = Ramp.Steel, Door = Ramp.Wood, DoorBias = -1, Box = Ramp.Wood },
                    new EntranceLook { Id = 2, Upper = Ramp.Sand, Wall = Ramp.Sand, Trim = Ramp.Cream, Dado = Ramp.Terra, FloorA = Ramp.Cream, FloorB = Ramp.Sand,
                        Tread = Ramp.Cream, Riser = Ramp.Terra, Nosing = Ramp.Wood, Metal = Ramp.Dark, MetalBias = 1, Rail = Ramp.Wood, Knob = Ramp.Yellow, Stringer = Ramp.Terra, Runner = true, Ornate = true,
                        LiftFrame = Ramp.Steel, LiftBias = -1, LiftDoor = Ramp.Steel, Cabin = Ramp.Terra, Door = Ramp.Sea, DoorBias = -1, Box = Ramp.Dark },
                    new EntranceLook { Id = 3, Upper = Ramp.Concrete, Wall = Ramp.Concrete, Trim = Ramp.Slate, Dado = Ramp.Wood, DadoBias = -1, FloorA = Ramp.Slate, FloorB = Ramp.Slate,
                        Tread = Ramp.Slate, Riser = Ramp.Stone, Nosing = Ramp.White, Metal = Ramp.Steel, Rail = Ramp.Steel, RailBias = 1, Knob = Ramp.Steel, Stringer = Ramp.Slate, StringerBias = -1, Glassy = true,
                        LiftFrame = Ramp.Dark, LiftBias = 1, LiftDoor = Ramp.Steel, Cabin = Ramp.Slate, Door = Ramp.Slate, Box = Ramp.Steel }
                };
            }
            return entranceLooks[HomeInterior.EntranceDesignOf(r.Variant) % entranceLooks.Length];
        }

        static int Speck(int x, int y, int salt)
        {
            unchecked { int h = x * 73856093 ^ y * 19349663 ^ salt * 83492791; h ^= h >> 13; h *= 1274126177; return (h ^ (h >> 15)) & 0x7fffffff; }
        }

        // ---------- the floor ----------

        /// <summary>The floor of the entrance hall or the landing, pixel by pixel, with the mats at the doors and the way in.</summary>
        static void EntranceFloor(Iso g, Interior r)
        {
            EntranceLook k = LookOfEntrance(r);
            int left = -r.D * Iso.HW, right = r.W * Iso.HW, bottom = (r.W + r.D) * Iso.HH;
            for (int y = 0; y < bottom; y++)
            {
                int run = 0, runX = 0, runColor = 0;
                for (int x = left; x <= right; x++)
                {
                    double i = (x + 0.5) / 48.0 + (y + 0.5) / 24.0, j = (y + 0.5) / 24.0 - (x + 0.5) / 48.0;
                    bool in_ = x < right && i >= 0 && j >= 0 && i < r.W && j < r.D;
                    int color = in_ ? EntranceTile(k, r, i, j, x, y) : -1;
                    if (run > 0 && color != runColor) { g.P.R(g.Ox + runX, g.Oy + y, run, 1, runColor); run = 0; }
                    if (color >= 0) { if (run == 0) { runX = x; runColor = color; } run++; }
                }
            }
            // a shade at the foot of the far walls
            Glaze(g.P.G, 0x10081C, 50, g.Pt(0, 0, 0), g.Pt(r.W, 0, 0), g.Pt(r.W, 0.14, 0), g.Pt(0.14, 0.14, 0));
            Glaze(g.P.G, 0x10081C, 50, g.Pt(0, 0, 0), g.Pt(0.14, 0.14, 0), g.Pt(0.14, r.D, 0), g.Pt(0, r.D, 0));
            // a mat before every door of a flat
            foreach (WallThing w in r.Walls)
            {
                if (w.Kind != HomeThing.Door) continue;
                Ramp mat = new[] { Ramp.Wood, Ramp.Dark, Ramp.Red, Ramp.Slate }[(w.Seed + k.Id) % 4];
                if (w.North) DoorMat(g, w.A + 0.04, 0.08, w.B - 0.04, 0.5, mat);
                else DoorMat(g, 0.08, w.A + 0.04, 0.5, w.B - 0.04, mat);
            }
            // the iron grid at the foot of the stair
            if (r.Spots.Exists(delegate(RoomSpot s) { return s.Group == "up"; }))
            {
                double a = HomeInterior.StairA + 0.1, b = HomeInterior.StairA + HomeInterior.FlightWide - 0.1;
                g.Poly(C(Ramp.Dark, 2), g.Pt(a, 0.03, 0), g.Pt(b, 0.03, 0), g.Pt(b, 0.3, 0), g.Pt(a, 0.3, 0));
                for (double s = a + 0.08; s < b - 0.05; s += 0.16) { Point p0 = g.Pt(s, 0.06, 0), p1 = g.Pt(s, 0.27, 0); g.Line(p0.X, p0.Y, p1.X, p1.Y, C(Ramp.Steel, 2), 1); }
            }
            // the brass edge before the lift, and the mat inside the door of the building
            g.Poly(C(Ramp.Steel, 1), g.Pt(HomeInterior.LiftA, 0.02, 0), g.Pt(HomeInterior.LiftB, 0.02, 0), g.Pt(HomeInterior.LiftB, 0.2, 0), g.Pt(HomeInterior.LiftA, 0.2, 0));
            if (r.DoorTo > r.DoorFrom)
            {
                DoorMat(g, r.DoorFrom + 0.15, r.D - 1.05, r.DoorTo - 0.15, r.D - 0.2, Ramp.Dark);
            }
        }

        static void DoorMat(Iso g, double i0, double j0, double i1, double j1, Ramp mat)
        {
            g.Poly(C(mat, 0), g.Pt(i0, j0, 0), g.Pt(i1, j0, 0), g.Pt(i1, j1, 0), g.Pt(i0, j1, 0));
            g.Poly(C(mat, 2), g.Pt(i0 + 0.06, j0 + 0.05, 0), g.Pt(i1 - 0.06, j0 + 0.05, 0), g.Pt(i1 - 0.06, j1 - 0.05, 0), g.Pt(i0 + 0.06, j1 - 0.05, 0));
            for (double i = i0 + 0.14; i < i1 - 0.1; i += 0.12)
                for (double j = j0 + 0.11; j < j1 - 0.08; j += 0.12) { Point p = g.Pt(i + ((int)(j * 25) % 2) * 0.04, j, 0); g.P.R(p.X, p.Y, 1, 1, C(mat, 1)); }
        }

        // the colour of the floor at a place (tiles), for the look; x and y are the pixel, for speckles
        static int EntranceTile(EntranceLook k, Interior r, double i, double j, int x, int y)
        {
            double edge = Math.Min(i, j);
            edge = Math.Min(edge, Math.Min(r.W - i, r.D - j));
            switch (k.Id)
            {
                case 0:                 // marble slabs with veins and a dark band round the walls
                {
                    if (edge > 0.34 && edge < 0.5) return C(Ramp.Slate, 2);
                    if (edge > 0.56 && edge < 0.62) return C(Ramp.Slate, 2);
                    double fi = i - Math.Floor(i), fj = j - Math.Floor(j);
                    if (fi < 0.045 || fj < 0.045) return C(Ramp.Concrete, 2);
                    int cell = (int)Math.Floor(i) * 7 + (int)Math.Floor(j) * 13;
                    bool odd = (((int)Math.Floor(i) + (int)Math.Floor(j)) & 1) == 0;
                    double vein = Math.Abs(((fi * (1 + cell % 3) + fj * 1.7 + 0.16 * Math.Sin(fi * 9 + cell) + (cell % 5) * 0.21) % 1.0) - 0.5);
                    if (vein < 0.03) return C(odd ? Ramp.Concrete : Ramp.Cream, odd ? 2 : 1);
                    return C(odd ? Ramp.White : Ramp.Cream, odd ? (Speck(x, y, 3) % 11 == 0 ? 2 : 3) : (Speck(x, y, 4) % 11 == 0 ? 2 : 3));
                }
                case 1:                 // terrazzo with brass joints and a border
                {
                    if (edge > 0.42 && edge < 0.47) return C(Ramp.Yellow, 1);
                    if (Math.Abs((i + 0.02) % 2.0) < 0.05 || Math.Abs((j + 0.02) % 2.0) < 0.05) return C(Ramp.Yellow, 1);
                    Ramp ground = edge <= 0.42 ? Ramp.Stone : Ramp.Concrete;
                    int h = Speck(x / 2, y, 11) % 100;
                    if (h < 4) return C(Ramp.Stone, 3);
                    if (h < 6) return C(Ramp.Terra, 3);
                    if (h < 11) return C(Ramp.White, 3);
                    if (h < 12) return C(Ramp.Sea, 3);
                    return C(ground, edge <= 0.42 ? 2 : 3);
                }
                case 2:                 // cement tiles with a star in each, and a checked border
                {
                    if (edge < 0.5)
                    {
                        if (edge > 0.44) return C(Ramp.Wood, 1);
                        return C((((int)Math.Floor(i * 4) + (int)Math.Floor(j * 4)) & 1) == 0 ? Ramp.Terra : Ramp.Cream, 2);
                    }
                    double u = i * 1.15 - Math.Floor(i * 1.15), v = j * 1.15 - Math.Floor(j * 1.15), du = Math.Abs(u - 0.5), dv = Math.Abs(v - 0.5);
                    if (u < 0.035 || v < 0.035) return C(Ramp.Sand, 1);
                    if (du + dv < 0.1) return C(Ramp.Terra, 2);
                    if (du + dv < 0.3 || Math.Max(du, dv) < 0.19) return C(Ramp.Sand, 2);
                    if (du + dv < 0.36) return C(Ramp.Terra, 3);
                    double cu = 0.5 - du, cv = 0.5 - dv;
                    if (cu * cu + cv * cv < 0.05) return C(Ramp.Sea, 2);
                    if (cu * cu + cv * cv < 0.075) return C(Ramp.Sand, 3);
                    return C(Ramp.Cream, 3);
                }
                default:                // big slabs of dark stone, polished
                {
                    double s = 1.6, u = i / s - Math.Floor(i / s), v = j / s - Math.Floor(j / s);
                    if (u < 0.03 || v < 0.03) return C(Ramp.Dark, 3);
                    int cell = (int)Math.Floor(i / s) + (int)Math.Floor(j / s);
                    int h = Speck(x, y, 17) % 100;
                    if (edge > 0.4 && edge < 0.46) return C(Ramp.Steel, 2);
                    if (h < 3) return C(Ramp.Stone, 3);
                    if (h < 7) return C(Ramp.Slate, 2);
                    if (((i - j + 40) % 4.1) < 0.1 && h < 55) return C(Ramp.Stone, 2);                // the shine of polished stone
                    return C(Ramp.Stone, (((cell & 1) == 0) == (h % 7 != 0)) ? 1 : 2);
                }
            }
        }

        // ---------- the far walls ----------

        // the colour of a far wall at a place: s along it (tiles), z up from the floor (pixels); the left wall one tone darker
        static int EntranceWallAt(EntranceLook k, bool north, double s, int z)
        {
            int dim = north ? 0 : -1, c = (int)(s * 24);
            if (z >= 50) return C(k.Trim, 3 + dim);
            if (z >= 48) return C(k.Trim, 2 + dim);
            if (z == 47) return C(k.Trim, 1 + dim);
            if (k.Id == 3 && z == 46) return roomLight == "n" ? Pal.LampLight : C(Ramp.White, 3);
            if (z < 3) return C(k.Id == 1 ? Ramp.Stone : (k.Id == 3 ? Ramp.Dark : Ramp.Slate), (z == 2 ? 3 : 2) + dim);
            switch (k.Id)
            {
                case 0:                 // marble panels, a brass rail, cream plaster with raised frames
                {
                    if (z == 19) return C(Ramp.Yellow, 2 + dim);
                    if (z == 18) return C(Ramp.Yellow, 1 + dim);
                    if (z < 18)
                    {
                        if (c % 24 == 0) return C(Ramp.Concrete, 1 + dim);
                        if (Math.Abs((c * 2 + z * 3 + 7 * (c / 24) + (int)(3 * Math.Sin(c * 0.4 + z * 0.2))) % 23) < 2) return C(Ramp.Concrete, 2 + dim);
                        return C(Ramp.White, 3 + dim);
                    }
                    int m = c % 36;
                    if (z > 22 && z < 44 && m > 4 && m < 32 && (m == 5 || z == 43)) return C(k.Upper, 3);
                    if (z > 22 && z < 44 && m > 4 && m < 32 && (m == 31 || z == 23)) return C(k.Upper, 1 + dim);
                    return C(k.Upper, 3 + dim);
                }
                case 1:                 // green oil paint to shoulder height with a stencil above it
                {
                    if (z == 20 || z == 19) return C(Ramp.Wood, (z == 20 ? 2 : 0) + dim + (north ? 0 : 1));
                    if (z < 19) return C(Ramp.Green, (z == 18 ? 3 : 2) + dim);
                    if (z == 23 && c % 4 < 2) return C(Ramp.Green, 2 + dim);
                    if (z == 25 && c % 8 == 3) return C(Ramp.Green, 1 + dim);
                    return C(k.Upper, 3 + dim - (Speck(c, z, 5) % 37 == 0 ? 1 : 0));
                }
                case 2:                 // glazed tiles, a moulding, warm plaster
                {
                    if (z == 20) return C(Ramp.Cream, 3 + dim);
                    if (z == 19) return C(Ramp.Cream, 1 + dim);
                    if (z < 19)
                    {
                        int tu = c % 6, tv = (z - 3) % 6;
                        if (tu == 0 || tv == 0) return C(Ramp.Cream, 2 + dim);
                        bool teal = z >= 15;
                        if (tu == 1 && tv == 5) return C(teal ? Ramp.Sea : Ramp.Terra, 3);
                        return C(teal ? Ramp.Sea : Ramp.Terra, ((c / 6 + (z - 3) / 6) % 2 == 0 ? 2 : 1) + (north ? 0 : -1) + (teal ? 0 : 0));
                    }
                    if (z == 44 && c % 6 < 3) return C(Ramp.Terra, 2 + dim);
                    return C(k.Upper, 2 - (north ? 0 : 1) + (Speck(c, z, 7) % 29 == 0 ? 1 : 0));
                }
                default:                // upright slats of wood, a dark rail, grey plaster
                {
                    if (z == 21 || z == 20) return C(Ramp.Dark, (z == 21 ? 3 : 2));
                    if (z < 20)
                    {
                        int m = c % 4;
                        if (m == 0) return C(Ramp.Dark, 2);
                        return C(Ramp.Wood, (m == 1 ? 3 : 2) + dim);
                    }
                    return C(k.Upper, (north ? 2 : 1) + (Speck(c / 2, z / 2, 9) % 23 == 0 ? 1 : 0));
                }
            }
        }

        // a stretch of a far wall from a to b along it
        static void EntranceWallStretch(Iso g, Interior r, EntranceLook k, bool north, double a, double b)
        {
            Func<int, int, int> tex = delegate(int c, int row)
            {
                double s = north ? a + (c + 0.5) / 24.0 : b - (c + 0.5) / 24.0;
                return EntranceWallAt(k, north, s, WallH - 1 - row);
            };
            if (north) g.FaceL(a, 0, 0, b - a, WallH, C(k.Upper, 3), tex);
            else g.FaceR(0, b, 0, b - a, WallH, C(k.Upper, 2), tex);
        }

        /// <summary>The far walls of the entrance with the stair recess cut into the one on the right: true, as they are drawn here.</summary>
        static bool EntranceFarWall(Iso g, Interior r)
        {
            EntranceLook k = LookOfEntrance(r);
            DrawStairWell(g, r, k);
            EntranceWallStretch(g, r, k, false, 0, r.D);
            EntranceWallStretch(g, r, k, true, 0, HomeInterior.StairA);
            EntranceWallStretch(g, r, k, true, HomeInterior.StairB, r.W);
            // the thickness of the walls on top
            int top = C(k.Trim, 3), side = C(k.Trim, 2);
            g.Poly(top, g.Pt(-0.2, -0.2, WallH), g.Pt(HomeInterior.StairA, -0.2, WallH), g.Pt(HomeInterior.StairA, 0, WallH), g.Pt(0, 0, WallH));
            g.Poly(top, g.Pt(HomeInterior.StairB, -0.2, WallH), g.Pt(r.W, -0.2, WallH), g.Pt(r.W, 0, WallH), g.Pt(HomeInterior.StairB, 0, WallH));
            g.Poly(side, g.Pt(-0.2, -0.2, WallH), g.Pt(0, 0, WallH), g.Pt(0, r.D, WallH), g.Pt(-0.2, r.D, WallH));
            g.Line(g.X(0, 0), g.Y(0, 0, 0), g.X(0, 0), g.Y(0, 0, WallH), C(k.Trim, 0), 1);
            // the two sides of the opening of the stair: a moulding with its light and shade
            foreach (double s in new[] { HomeInterior.StairA, HomeInterior.StairB })
            {
                bool left = s == HomeInterior.StairA;
                double from = left ? s - 0.12 : s, to = left ? s : s + 0.12;
                WallThing jamb = new WallThing(); jamb.North = true; jamb.A = from; jamb.B = to;
                WallPatch(g, jamb, from, to, 0, WallH, C(k.Trim, left ? 3 : 2));
                Point p0 = g.Pt(left ? to : from, 0, 0), p1 = g.Pt(left ? to : from, 0, WallH);
                g.Line(p0.X, p0.Y, p1.X, p1.Y, C(k.Trim, 0), 1);
                WallPatch(g, jamb, from - 0.03, to + 0.03, 0, 4, C(k.Trim, 1));
            }
            return true;
        }

        // ---------- the doors of the flats ----------

        // a door of a flat as seen in the entrance or on a landing: Seed is the number of the flat in its block
        static void EntranceFlatDoor(Iso g, Interior r, WallThing w)
        {
            EntranceLook k = LookOfEntrance(r);
            int dim = w.North ? 0 : -1, tone = 2 + dim + k.DoorBias;
            double a = w.A, b = w.B, mid = (a + b) / 2, h = w.Z1;
            // the frame, its shadow and the leaf
            WallPatch(g, w, a - 0.1, b + 0.1, 0, h + 3, C(k.Trim, 3 + dim));
            WallPatch(g, w, a - 0.1, b + 0.1, h + 2, h + 3, C(k.Trim, 1));
            WallPatch(g, w, a - 0.025, b + 0.025, 0, h + 1, C(Ramp.Dark, 2));
            WallPatch(g, w, a, b, 1, h, C(k.Door, tone));
            // two raised panels: light above and to the left, shade below and to the right
            foreach (double[] z in new[] { new[] { 3.0, 12.0 }, new[] { 18.0, h - 3 } })
            {
                WallPatch(g, w, a + 0.11, b - 0.11, z[0], z[1], C(k.Door, tone + 1));
                WallPatch(g, w, a + 0.15, b - 0.15, z[0], z[1] - 1, C(k.Door, tone - 1));
                WallPatch(g, w, a + 0.19, b - 0.19, z[0] + 1, z[1] - 2, C(k.Door, tone));
            }
            // the peephole, the plate with the name, the handle and the keyhole, the sill
            Func<double, double, Point> at = delegate(double s, double z) { return w.North ? g.Pt(s, 0, z) : g.Pt(0, s, z); };
            Point eye = at(mid, 24); g.P.R(eye.X - 1, eye.Y, 2, 2, C(Ramp.Yellow, 3)); g.P.R(eye.X, eye.Y, 1, 1, C(Ramp.Dark, 1));
            WallPatch(g, w, mid - 0.16, mid + 0.16, 13.5, 16.5, C(Ramp.White, 3));
            WallPatch(g, w, mid - 0.1, mid + 0.1, 14.5, 15.5, C(Ramp.Stone, 1));
            double hand = w.North ? b - 0.13 : a + 0.13;                       // the handle on the right as one looks at the door
            double lever = w.North ? -0.12 : 0.12;
            Point knob = at(hand, 17), tip = at(hand + lever, 17);
            g.Line(knob.X, knob.Y, tip.X, tip.Y, C(Ramp.Yellow, 3), 1);
            g.P.R(knob.X - 1, knob.Y - 1, 2, 3, C(Ramp.Yellow, 2));
            Point key = at(hand, 13); g.P.R(key.X, key.Y, 1, 2, C(Ramp.Yellow, 2));
            WallPatch(g, w, a - 0.04, b + 0.04, 0, 1.5, C(Ramp.Stone, 2));
            // the number on a plate above the door
            string number = (w.Seed + 1).ToString();
            double wide = (number.Length * 8 + 2) / 24.0;
            WallPatch(g, w, mid - wide / 2 - 0.03, mid + wide / 2 + 0.03, h + 3, h + 16, C(Ramp.Dark, 2));
            WallPatch(g, w, mid - wide / 2, mid + wide / 2, h + 4, h + 15, C(Ramp.Yellow, 3));
            BigNumber(g, w, number, mid, h + 9.5, 2, 2, C(Ramp.Dark, 0));
            // the bell beside it
            double bell = w.North ? b + 0.2 : a - 0.2;
            WallPatch(g, w, bell - 0.05, bell + 0.05, 19, 23, C(Ramp.White, 3));
            Point dot = at(bell, 21); g.P.R(dot.X, dot.Y, 1, 1, C(Ramp.Red, 2));
        }

        // ---------- what hangs on the walls ----------

        // large figures for the number of a floor, in the face of the wall (rows of three pixels, five rows)
        static readonly string[] Figures = { "111101101101111", "010110010010111", "111001111100111", "111001111001111", "101101111001001", "111100111001111", "111100111101111", "111001001001001", "111101111101111", "111101111001111" };

        // the figures are laid pixel column by pixel column with the slope of the wall, so that their holes stay open; middle is where along the wall and how high
        static void BigNumber(Iso g, WallThing w, string text, double s, double middle, int cellWide, int cellHigh, int rgb)
        {
            Point c = w.North ? g.Pt(s, 0, middle) : g.Pt(0, s, middle);
            int wide = (text.Length * 4 - 1) * cellWide, left = c.X - wide / 2, top = c.Y - 5 * cellHigh / 2;
            for (int n = 0; n < text.Length; n++)
            {
                if (text[n] < '0' || text[n] > '9') continue;
                string f = Figures[text[n] - '0'];
                for (int x = 0; x < 3 * cellWide; x++)
                {
                    int px = left + n * 4 * cellWide + x, off = px - c.X, shear = (int)Math.Floor((w.North ? off : -off) / 2.0);
                    for (int y = 0; y < 5; y++)
                        if (f[y * 3 + x / cellWide] == '1') g.P.R(px, top + y * cellHigh + shear, 1, cellHigh, rgb);
                }
            }
        }

        static bool EntranceWall(Iso g, Interior r, WallThing w)
        {
            if (r.Kind != InteriorKind.Entrance) return false;
            EntranceLook k = LookOfEntrance(r);
            int cols = (int)Math.Round((w.B - w.A) * Iso.HW), dim = w.North ? 0 : -1;
            double len = w.B - w.A, mid = (w.A + w.B) / 2;
            Func<double, double, Point> at = delegate(double s, double z) { return w.North ? g.Pt(s, 0, z) : g.Pt(0, s, z); };
            Action<double, double, double, double, int> line = delegate(double s0, double z0, double s1, double z1, int rgb) { Point p0 = at(s0, z0), p1 = at(s1, z1); g.Line(p0.X, p0.Y, p1.X, p1.Y, rgb, 1); };
            switch (w.Kind)
            {
                case HomeThing.Notice:                  // a cork board with pinned notes
                {
                    WallPatch(g, w, w.A - 0.06, w.B + 0.06, w.Z0 - 1, w.Z1 + 1, C(Ramp.Wood, 1 + dim));
                    WallPatch(g, w, w.A, w.B, w.Z0, w.Z1, C(Ramp.Orange, 1));
                    for (double s = w.A + 0.04; s < w.B - 0.02; s += 0.09) for (double z = w.Z0 + 1; z < w.Z1 - 1; z += 3) if (Speck((int)(s * 24), (int)z, 21) % 3 == 0) { Point p = at(s, z); g.P.R(p.X, p.Y, 1, 1, C(Ramp.Wood, 2)); }
                    double[][] notes = { new[] { 0.06, 0.4, 0.5, 0.95 }, new[] { 0.52, 0.94, 0.56, 0.9 }, new[] { 0.1, 0.46, 0.08, 0.4 }, new[] { 0.56, 0.9, 0.1, 0.46 } };
                    Ramp[] paper = { Ramp.White, Ramp.Yellow, Ramp.Sea, Ramp.White };
                    for (int n = 0; n < notes.Length; n++)
                    {
                        double s0 = w.A + notes[n][0] * len, s1 = w.A + notes[n][1] * len, z0 = w.Z0 + notes[n][2] * (w.Z1 - w.Z0), z1 = w.Z0 + notes[n][3] * (w.Z1 - w.Z0);
                        WallPatch(g, w, s0, s1, z0, z1, C(paper[n], 3));
                        for (double z = z1 - 2.5; z > z0 + 1; z -= 2) line(s0 + 0.05, z, s1 - (n % 2 == 0 ? 0.1 : 0.05), z, C(Ramp.Stone, 1));
                        Point pin = at((s0 + s1) / 2, z1 - 0.5); g.P.R(pin.X, pin.Y - 1, 2, 2, C(n % 2 == 0 ? Ramp.Red : Ramp.Blue, 2));
                    }
                    return true;
                }
                case HomeThing.Intercom:                // the plate of the door phone: camera, grille and a button with a name for each flat
                {
                    WallPatch(g, w, w.A - 0.04, w.B + 0.04, w.Z0 - 1, w.Z1 + 1, C(Ramp.Steel, 0));
                    WallPatch(g, w, w.A, w.B, w.Z0, w.Z1, C(k.Box == Ramp.Yellow ? Ramp.Yellow : Ramp.Steel, 2 + dim));
                    WallPatch(g, w, mid - 0.07, mid + 0.07, w.Z1 - 4, w.Z1 - 1, C(Ramp.Dark, 1));
                    Point lens = at(mid, w.Z1 - 2.5); g.P.R(lens.X, lens.Y, 1, 1, C(Ramp.Glass, 3));
                    for (int n = 0; n < 3; n++) line(w.A + 0.07, w.Z1 - 6 - n * 1.5, w.B - 0.07, w.Z1 - 6 - n * 1.5, C(Ramp.Dark, 2));
                    for (double z = w.Z0 + 1; z < w.Z1 - 11; z += 2.6)
                    {
                        WallPatch(g, w, w.A + 0.04, w.B - 0.14, z, z + 1.4, C(Ramp.White, 3));
                        Point b = at(w.B - 0.08, z + 1); g.P.R(b.X, b.Y, 2, 1, C(Ramp.Dark, 1));
                    }
                    return true;
                }
                case HomeThing.HallClock:               // a round clock; its hands are drawn every picture (EntranceLive)
                {
                    g.Poly(C(k.Id == 3 ? Ramp.Steel : Ramp.Wood, 1), Dial(g, w, 7.5));
                    g.Poly(C(k.Id == 0 ? Ramp.Yellow : Ramp.Steel, 2), Dial(g, w, 6.5));
                    g.Poly(C(Ramp.White, 3), Dial(g, w, 5.3));
                    for (int n = 0; n < 4; n++) { Point q = OnDial(g, w, n * Math.PI / 2, 4.2); g.P.R(q.X, q.Y, 1, 1, C(Ramp.Dark, 2)); }
                    return true;
                }
                case HomeThing.SignBoard:               // the name of the house over the porter
                {
                    WallPatch(g, w, w.A, w.B, w.Z0, w.Z1, C(Ramp.Yellow, 1));
                    WallPatch(g, w, w.A + 0.04, w.B - 0.04, w.Z0 + 1, w.Z1 - 1, C(k.Id == 3 ? Ramp.Dark : Ramp.Pine, 1));
                    string text = Loc.T("HOME");
                    int wide = PixelFont.Width(text) * 2;
                    OnWall(g, w, text, Math.Max(1, (cols - wide) / 2), 2, C(Ramp.Yellow, 3), 2);
                    foreach (double s in new[] { w.A + 0.14, w.B - 0.14 }) { Point p = at(s, (w.Z0 + w.Z1) / 2); g.P.R(p.X - 1, p.Y - 1, 3, 3, C(Ramp.Yellow, 3)); }
                    return true;
                }
                case HomeThing.KeyBoard:                // rows of hooks with keys and their tags
                {
                    WallPatch(g, w, w.A - 0.05, w.B + 0.05, w.Z0 - 1, w.Z1 + 1, C(Ramp.Wood, 0));
                    WallPatch(g, w, w.A, w.B, w.Z0, w.Z1, C(Ramp.Wood, 2));
                    for (int row = 0; row < 3; row++)
                        for (int n = 0; n < 5; n++)
                        {
                            Point p = at(w.A + 0.08 + n * (len - 0.16) / 4.0, w.Z1 - 3 - row * 4.3);
                            g.P.R(p.X, p.Y, 1, 1, C(Ramp.Dark, 1));
                            if ((n * 3 + row * 7) % 5 == 0) continue;
                            g.P.R(p.X, p.Y + 1, 1, 2, C(Ramp.Yellow, 3));
                            g.P.R(p.X - 1, p.Y + 3, 2, 1, C(new[] { Ramp.Red, Ramp.Blue, Ramp.White }[(n + row) % 3], 3));
                        }
                    return true;
                }
                case HomeThing.MeterBox:                // the cupboard of the meters: two doors, little windows, a warning sign
                {
                    WallPatch(g, w, w.A - 0.04, w.B + 0.04, w.Z0 - 1, w.Z1 + 1, C(Ramp.Steel, 0));
                    WallPatch(g, w, w.A, w.B, w.Z0, w.Z1, C(Ramp.Concrete, 2 + dim));
                    WallPatch(g, w, w.A + 0.03, mid - 0.02, w.Z0 + 1, w.Z1 - 1, C(Ramp.Concrete, 3 + dim));
                    WallPatch(g, w, mid + 0.02, w.B - 0.03, w.Z0 + 1, w.Z1 - 1, C(Ramp.Concrete, 3 + dim));
                    WallPatch(g, w, mid - 0.012, mid + 0.012, w.Z0, w.Z1, C(Ramp.Steel, 0));            // the seam between the doors
                    foreach (double s in new[] { w.A + len * 0.25, w.A + len * 0.75 })
                    {
                        // a pane with two rows of counters behind it, and slots for air below
                        WallPatch(g, w, s - 0.13, s + 0.13, w.Z1 - 9, w.Z1 - 2.5, C(Ramp.Glass, 1));
                        for (int row = 0; row < 2; row++)
                            for (int n = 0; n < 3; n++)
                            {
                                Point q = at(s - 0.09 + n * 0.08, w.Z1 - 4 - row * 3);
                                g.P.R(q.X, q.Y, 1, 2, C(Ramp.White, 3)); g.P.R(q.X + 1, q.Y + 1, 1, 1, C(row == 0 ? Ramp.Dark : Ramp.Red, 2));
                            }
                        for (double z = w.Z0 + 2.5; z < w.Z0 + 6; z += 1.6) line(s - 0.1, z, s + 0.1, z, C(Ramp.Concrete, 1));
                    }
                    foreach (double s in new[] { mid - 0.06, mid + 0.06 }) { Point p = at(s, (w.Z0 + w.Z1) / 2 - 1); g.P.R(p.X, p.Y, 1, 3, C(Ramp.Dark, 2)); }
                    Point sign = at(w.A + len * 0.25, w.Z0 + 8.5);
                    g.P.R(sign.X, sign.Y - 2, 1, 1, C(Ramp.Yellow, 2)); g.P.R(sign.X - 1, sign.Y - 1, 3, 1, C(Ramp.Yellow, 2)); g.P.R(sign.X - 2, sign.Y, 5, 1, C(Ramp.Yellow, 2)); g.P.R(sign.X, sign.Y - 1, 1, 2, C(Ramp.Dark, 1));
                    return true;
                }
                case HomeThing.Extinguisher:            // the red bottle on its bracket, with the sign over it
                {
                    Point foot = at(mid, w.Z0);
                    int x = foot.X, y = foot.Y;
                    g.P.R(x - 3, y - 11, 6, 11, C(Ramp.Red, 2)); g.P.R(x - 3, y - 11, 2, 11, C(Ramp.Red, 3)); g.P.R(x + 2, y - 10, 1, 10, C(Ramp.Red, 1));
                    g.P.R(x - 2, y - 12, 4, 1, C(Ramp.Red, 3)); g.P.R(x - 2, y, 4, 1, C(Ramp.Dark, 2));
                    g.P.R(x - 1, y - 14, 2, 2, C(Ramp.Dark, 3)); g.P.R(x - 3, y - 15, 5, 1, C(Ramp.Dark, 2));
                    g.P.R(x + 2, y - 14, 2, 1, C(Ramp.Dark, 1)); g.P.R(x + 3, y - 13, 1, 7, C(Ramp.Dark, 1));
                    g.P.R(x - 2, y - 7, 4, 3, C(Ramp.White, 3));
                    // the sign: a white bottle with its lever and hose on a red plate
                    g.P.R(x - 4, y - 25, 9, 9, C(Ramp.Red, 2));
                    g.P.R(x - 2, y - 24, 3, 1, C(Ramp.White, 3)); g.P.R(x - 1, y - 23, 1, 1, C(Ramp.White, 3)); g.P.R(x - 2, y - 22, 3, 5, C(Ramp.White, 3));
                    g.P.R(x + 1, y - 23, 2, 1, C(Ramp.White, 3)); g.P.R(x + 2, y - 22, 1, 3, C(Ramp.White, 3));
                    return true;
                }
                case HomeThing.Sconce:                  // a wall lamp: its plate, arm and glass bowl (the glow is drawn every picture)
                {
                    Point p = at(mid, w.Z0);
                    bool lit = roomLight == "n";
                    Ramp brass = k.Id == 3 ? Ramp.Steel : Ramp.Yellow;
                    g.P.R(p.X - 2, p.Y - 1, 5, 4, C(brass, 0)); g.P.R(p.X - 1, p.Y, 3, 2, C(brass, 2));       // the plate on the wall
                    g.P.R(p.X, p.Y - 3, 1, 3, C(brass, 1));                                                   // the arm
                    g.P.R(p.X - 3, p.Y - 4, 7, 1, C(brass, 2));                                               // the cup
                    int glass = lit ? Pal.LampLight : C(Ramp.White, 3), shade = lit ? Pal.WarmLightDeep : C(Ramp.Concrete, 2);
                    int edge = C(Ramp.Stone, 1);                                                              // an outline, so the bowl shows on a pale wall too
                    g.P.R(p.X - 6, p.Y - 7, 13, 3, edge); g.P.R(p.X - 5, p.Y - 9, 11, 2, edge); g.P.R(p.X - 4, p.Y - 11, 9, 2, edge); g.P.R(p.X - 2, p.Y - 12, 5, 1, edge);
                    g.P.R(p.X - 5, p.Y - 6, 11, 2, glass); g.P.R(p.X - 4, p.Y - 8, 9, 2, glass); g.P.R(p.X - 3, p.Y - 10, 7, 2, glass); g.P.R(p.X - 1, p.Y - 11, 3, 1, glass);
                    g.P.R(p.X + 3, p.Y - 8, 2, 4, shade); g.P.R(p.X + 4, p.Y - 6, 2, 2, shade);
                    g.P.R(p.X - 6, p.Y - 4, 13, 1, C(brass, 1));
                    g.P.R(p.X, p.Y - 13, 1, 2, C(brass, 2));
                    return true;
                }
                case HomeThing.FloorSign:               // the number of the floor, large
                {
                    WallPatch(g, w, w.A - 0.04, w.B + 0.04, w.Z0 - 1, w.Z1 + 1, C(Ramp.Dark, 2));
                    WallPatch(g, w, w.A, w.B, w.Z0, w.Z1, C(k.Id == 3 ? Ramp.Slate : (k.Id == 1 ? Ramp.Green : Ramp.Blue), 1));
                    BigNumber(g, w, w.Seed.ToString(), mid, w.Z0 + 10.5, w.Seed < 10 ? 3 : 2, 2, C(Ramp.White, 3));
                    line(w.A + 0.08, w.Z0 + 2.5, w.B - 0.08, w.Z0 + 2.5, C(Ramp.Yellow, 2));
                    return true;
                }
                case HomeThing.CallPanel:               // the plate with the button of the lift
                {
                    WallPatch(g, w, w.A, w.B, w.Z0, w.Z1, C(Ramp.Steel, 1));
                    WallPatch(g, w, w.A + 0.03, w.B - 0.03, w.Z0 + 1, w.Z1 - 1, C(Ramp.Steel, 3));
                    Point p = at(mid, w.Z0 + 7); g.P.R(p.X - 1, p.Y - 2, 3, 3, C(Ramp.Dark, 3));
                    Point u = at(mid, w.Z0 + 4); g.P.R(u.X - 1, u.Y, 3, 1, C(Ramp.Steel, 0));
                    return true;
                }
                default: return false;
            }
        }

        // ---------- what moves, under what stands ----------

        // a place on a round dial that lies in a far wall: the angle from twelve o'clock, clockwise, and how far from the middle (pixels)
        static Point OnDial(Iso g, WallThing w, double angle, double far)
        {
            double along = (w.A + w.B) / 2 + (w.North ? 1 : -1) * Math.Sin(angle) * far / Iso.HW, z = (w.Z0 + w.Z1) / 2 + Math.Cos(angle) * far;
            return w.North ? g.Pt(along, 0, z) : g.Pt(0, along, z);
        }

        static Point[] Dial(Iso g, WallThing w, double radius)
        {
            Point[] round = new Point[20];
            for (int n = 0; n < round.Length; n++) round[n] = OnDial(g, w, n * Math.PI * 2 / round.Length, radius);
            return round;
        }

        static void EntranceLive(Px p, Iso g, InteriorLife life, AnimFrame f)
        {
            if (life.Room.Kind != InteriorKind.Entrance) return;
            EntranceLook k = LookOfEntrance(life.Room);
            LiftLive(p, g, life, k, f);
            foreach (WallThing w in life.Room.Walls)
            {
                if (w.Kind != HomeThing.HallClock) continue;
                Point middle = OnDial(g, w, 0, 0), hour = OnDial(g, w, (f.Hour % 12) / 12 * Math.PI * 2, 2.8), minute = OnDial(g, w, (f.Hour - Math.Floor(f.Hour)) * Math.PI * 2, 4.4);
                g.Line(middle.X, middle.Y, hour.X, hour.Y, C(Ramp.Dark, 1), 1);
                g.Line(middle.X, middle.Y, minute.X, minute.Y, C(Ramp.Dark, 2), 1);
                g.P.R(middle.X, middle.Y, 1, 1, C(Ramp.Red, 2));
            }
            if (roomLight != "n") return;
            // the wall lamps throw their light up and down the wall and onto the floor
            foreach (WallThing w in life.Room.Walls)
            {
                if (w.Kind != HomeThing.Sconce) continue;
                double mid = (w.A + w.B) / 2;
                Func<double, double, Point> at = delegate(double s, double z) { return w.North ? g.Pt(s, 0, z) : g.Pt(0, s, z); };
                Glaze(p.G, 0xFFD890, 55, at(mid - 0.12, w.Z0 - 1), at(mid + 0.12, w.Z0 - 1), at(mid + 0.6, w.Z0 - 22), at(mid - 0.6, w.Z0 - 22));
                Glaze(p.G, 0xFFD890, 45, at(mid - 0.12, w.Z1), at(mid + 0.12, w.Z1), at(mid + 0.4, WallH - 1), at(mid - 0.4, WallH - 1));
                if (w.North) Glaze(p.G, 0xFFD890, 34, g.Pt(mid - 0.5, 0.05, 0), g.Pt(mid + 0.5, 0.05, 0), g.Pt(mid + 0.9, 1.5, 0), g.Pt(mid - 0.9, 1.5, 0));
                else Glaze(p.G, 0xFFD890, 34, g.Pt(0.05, mid - 0.5, 0), g.Pt(0.05, mid + 0.5, 0), g.Pt(1.5, mid + 0.9, 0), g.Pt(1.5, mid - 0.9, 0));
            }
        }

        // ---------- the near walls and the door of the building ----------

        static bool EntranceNearWalls(List<Item> items, Iso g, InteriorLife life, double opened)
        {
            Interior r = life.Room;
            EntranceLook k = LookOfEntrance(r);
            const double t = 0.14, high = 9;
            Action<double, double, double, double> stub = delegate(double i0, double i1, double j0, double j1)
            {
                items.Add(MkBox(g, ItemKind.Prop, new Box3(i0, i1, j0, j1, 0, high), delegate(Px p)
                {
                    g.Box(i0, j0, 0, i1 - i0, j1 - j0, (int)high - 2, k.Dado);
                    g.Box(i0, j0, high - 2, i1 - i0, j1 - j0, 2, k.Trim);
                }));
            };
            bool door = r.DoorTo > r.DoorFrom;
            double gapFrom = door ? r.DoorFrom : r.W, gapTo = door ? r.DoorTo : r.W;
            for (double a = 0; a < gapFrom - 0.01; a += 2) stub(a, Math.Min(gapFrom, a + 2), r.D, r.D + t);
            for (double a = gapTo; a < r.W - 0.01; a += 2) stub(a, Math.Min(r.W, a + 2), r.D, r.D + t);
            for (double a = 0; a < r.D - 0.01; a += 2) stub(r.W, r.W + t, a, Math.Min(r.D, a + 2));
            if (!door) return true;

            bool near = life.People.Exists(delegate(RoomPerson q) { return q.J > r.D - 1.3 && Math.Abs(q.I - r.DoorI) < 1.6; });
            double open = Math.Max(near ? 0.9 : 0.0, opened * 0.9);
            Ramp frame = k.Id == 3 ? Ramp.Dark : (k.Id == 2 ? Ramp.Sea : (k.Id == 1 ? Ramp.Wood : Ramp.Wood));
            const double doorHigh = 34;
            // the two posts with a lamp on each
            foreach (double post in new[] { r.DoorFrom, r.DoorTo })
            {
                double s = post;
                Box3 box = new Box3(s - 0.09, s + 0.09, r.D, r.D + t, 0, doorHigh + 3);
                items.Add(MkBox(g, ItemKind.Prop, box, delegate(Px p)
                {
                    g.Box(box.I0, box.J0, 0, box.I1 - box.I0, box.J1 - box.J0, (int)doorHigh, frame);
                    g.Box(box.I0 - 0.02, box.J0 - 0.02, 0, box.I1 - box.I0 + 0.04, box.J1 - box.J0 + 0.04, 3, Ramp.Stone);
                    g.Box(box.I0 + 0.02, box.J0 + 0.02, doorHigh, box.I1 - box.I0 - 0.04, box.J1 - box.J0 - 0.04, 3, Ramp.Yellow);
                }));
            }
            // two glazed leaves that swing into the hall
            double half = (r.DoorTo - r.DoorFrom - 0.18) / 2, angle = open * 1.35;
            for (int leaf = 0; leaf < 2; leaf++)
            {
                double hinge = leaf == 0 ? r.DoorFrom + 0.09 : r.DoorTo - 0.09, dir = leaf == 0 ? 1 : -1;
                double endI = hinge + dir * half * Math.Cos(angle), endJ = r.D + 0.06 - half * Math.Sin(angle);
                Box3 box = new Box3(Math.Min(hinge, endI), Math.Max(hinge, endI) + 0.001, Math.Min(r.D + 0.06, endJ), r.D + 0.07, 0, doorHigh - 4);
                items.Add(MkBox(g, ItemKind.Prop, box, delegate(Px p)
                {
                    Func<double, double, Point> on = delegate(double u, double z) { return g.Pt(hinge + (endI - hinge) * u, r.D + 0.06 + (endJ - r.D - 0.06) * u, z); };
                    Action<double, double, double, double, int> quad = delegate(double u0, double u1, double z0, double z1, int rgb) { g.Poly(rgb, on(u0, z1), on(u1, z1), on(u1, z0), on(u0, z0)); };
                    Glaze(p.G, C(Ramp.Glass, 3), 80, on(0.1, 29), on(0.9, 29), on(0.9, 8), on(0.1, 8));
                    Glaze(p.G, 0xFFFFFF, 80, on(0.2, 28), on(0.34, 28), on(0.18, 11), on(0.12, 11));
                    quad(0, 0.1, 0, 31, C(frame, 2)); quad(0.9, 1, 0, 31, C(frame, 2));          // the stiles
                    quad(0.1, 0.9, 29, 31, C(frame, 3)); quad(0.1, 0.9, 0, 8, C(frame, 2));     // the rails and the kick plate
                    quad(0.16, 0.84, 2, 6, C(frame, 1)); quad(0.1, 0.9, 18, 19, C(frame, 2));
                    Point h0 = on(0.78, 23), h1 = on(0.78, 13);
                    g.Line(h0.X, h0.Y, h1.X, h1.Y, C(Ramp.Yellow, 3), 2);                      // the long handle
                }));
            }
            return true;
        }

        // ---------- the pieces one uses ----------

        static void PaintEntranceThing(HomeBrush b)
        {
            int look = b.Style % 4;
            Ramp wood = Ramp.Wood;                                                          // wood stands out against every floor
            RMat body = b.Of(wood, look == 1 ? -1 : look == 3 ? 1 : 0), dark = b.Of(wood, look == 1 ? -2 : look == 3 ? 0 : -1), light = b.Of(wood, look == 3 ? 2 : 1);
            Ramp[] cloth = { Ramp.Red, Ramp.Green, Ramp.Sea, Ramp.Orange };
            RMat fabric = b.Of(cloth[look]), fabricDark = b.Of(cloth[look], -1);
            RMat iron = b.Of(Ramp.Dark, 1), steel = b.Of(Ramp.Steel);
            switch (b.Piece.Kind)
            {
                case HomeThing.Reception:
                    if (b.Is("chair-back"))
                    {
                        b.Shadow();
                        b.Box(iron, 86, 94, 3, 9, 8, 52);                                       // the stem of the back
                        b.Box(fabricDark, 70, 110, 2, 10, 52, 90); b.Box(fabric, 73, 107, 9, 12, 55, 87);
                        b.Box(fabricDark, 73, 107, 11, 12.5, 70, 71.5);
                    }
                    else if (b.Is("chair-seat"))
                    {
                        b.Post(iron, 90, 31, 6, 32, 4, 4);
                        b.Box(iron, 68, 112, 28, 34, 3, 8); b.Box(iron, 87, 93, 13, 49, 3, 8);
                        foreach (double[] foot in new[] { new[] { 70.0, 31 }, new[] { 110.0, 31 }, new[] { 90.0, 15 }, new[] { 90.0, 47 } }) b.Ball(steel, foot[0], foot[1], 3, 3.5);
                        b.Box(fabricDark, 69, 111, 13, 49, 36, 42); b.Box(fabric, 72, 108, 15, 48, 42, 46);
                        b.Box(iron, 66, 70, 20, 42, 56, 61); b.Box(iron, 110, 114, 20, 42, 56, 61);          // arms
                        b.Box(iron, 66, 70, 28, 34, 40, 56); b.Box(iron, 110, 114, 28, 34, 40, 56);
                    }
                    else
                    {
                        // the counter: a front with raised fields, a top that overhangs, and the porter's things on it
                        b.Box(dark, 4, 176, 66, 121, 0, 8);
                        b.Box(body, 0, 180, 64, 122, 8, 92);
                        for (int n = 0; n < 3; n++)
                        {
                            double u = 9 + n * 57;
                            b.Box(light, u, u + 48, 121.5, 123, 20, 80);
                            b.Box(body, u + 5, u + 43, 122, 124, 26, 74);
                        }
                        b.Box(b.Of(Ramp.Yellow), 70, 110, 123, 125, 82, 89);                    // the brass plate
                        // the porter's side: the hole for the knees, and drawers beside it
                        b.Box(b.Of(Ramp.Dark, 1), 62, 118, 63, 64.5, 8, 80);
                        foreach (double u in new[] { 8.0, 126.0 })
                            for (int n = 0; n < 3; n++)
                            {
                                double z = 16 + n * 24;
                                b.Box(light, u, u + 46, 63, 64.5, z, z + 20);
                                b.Box(body, u + 2, u + 44, 62.5, 64, z + 2, z + 18);
                                b.Box(b.Of(Ramp.Yellow, 0), u + 16, u + 30, 61.5, 63, z + 12, z + 15);
                            }
                        b.Box(look >= 2 ? b.Of(Ramp.White, 0) : light, -3, 183, 60, 127, 92, 100);          // the top: stone or wood
                        b.Box(b.Of(Ramp.Yellow, -1), -3, 183, 125, 127.5, 93, 97);
                        // a screen turned to the porter (we see its back), a ledger, a bell, a lamp and a cup of pens
                        b.Box(iron, 128, 142, 76, 82, 100, 106); b.Box(iron, 133, 137, 78, 80, 106, 112);
                        b.Box(b.Of(Ramp.Dark, 2), 116, 156, 76, 81, 110, 140); b.Box(b.Of(Ramp.Steel), 132, 140, 80.5, 82, 122, 128);
                        b.Box(b.Of(Ramp.White, 1), 70, 108, 70, 96, 100, 103); b.Box(b.Of(Ramp.Blue), 70, 74, 70, 96, 100, 104.5);
                        b.Box(b.Of(Ramp.White), 78, 104, 74, 92, 102, 104.5);
                        b.Post(iron, 56, 108, 100, 3, 8, 8); b.Ball(b.Of(Ramp.Yellow, 1), 56, 108, 105, 7); b.Ball(b.Of(Ramp.Yellow), 56, 108, 113, 2.4);
                        b.Post(iron, 20, 80, 100, 4, 10, 10); b.Box(iron, 18.5, 21.5, 78.5, 81.5, 104, 132); b.Post(b.Of(cloth[look], 1), 24, 82, 126, 14, 14, 7);
                        b.Box(RMat.Lamp(Pal.LampLight), 20, 30, 80, 86, 125, 127);
                        b.Post(b.Of(Ramp.Sea), 160, 104, 100, 13, 6, 6.5);
                        b.Box(b.Of(Ramp.Red), 158, 160, 102, 104, 108, 122); b.Box(b.Of(Ramp.Yellow), 162, 164, 105, 107, 108, 120);
                    }
                    break;
                case HomeThing.Bench:
                    if (b.Is("back"))
                    {
                        b.Shadow();
                        foreach (double u in new[] { 3.0, 72.0, 141.0 }) b.Box(iron, u, u + 6, 0, 7, 0, 86);
                        if (look == 0 || look == 2)
                        {
                            b.Box(fabricDark, 2, 148, 3, 9, 56, 86);                            // an upholstered back, buttoned
                            b.Box(fabric, 6, 144, 8, 10, 60, 82);
                            for (double u = 20; u < 140; u += 22) b.Dot(Pal.C(cloth[look], 0), u, 10.5, 71);
                        }
                        else for (double z = 58; z < 86; z += 11) { b.Box(body, 0, 150, 5, 9, z, z + 8); b.Box(light, 0, 150, 8.5, 10, z + 6, z + 8); }
                    }
                    else
                    {
                        foreach (double u in new[] { 4.0, 71.0, 138.0 }) { b.Box(iron, u, u + 7, 12, 18, 0, 36); b.Box(iron, u, u + 7, 42, 48, 0, 36); b.Box(iron, u + 1, u + 6, 12, 48, 12, 16); }
                        b.Box(dark, 0, 150, 10, 50, 34, 39);
                        if (look == 0 || look == 2) { b.Box(fabric, 2, 148, 11, 49, 39, 46); b.Box(fabricDark, 74, 76, 11, 49.5, 40, 46.5); }
                        else for (double v = 11; v < 46; v += 13) { b.Box(body, 0, 150, v, v + 11, 39, 45); b.Box(light, 0, 150, v + 10, v + 11, 44, 45.2); }
                        b.Box(iron, 0, 5, 14, 48, 54, 60); b.Box(iron, 145, 150, 14, 48, 54, 60);                        // armrests
                        b.Box(iron, 0, 5, 42, 48, 45, 54); b.Box(iron, 145, 150, 42, 48, 45, 54);
                    }
                    break;
            }
        }

        // ---------- the other things ----------

        // what stands in an entrance and is not used as a piece: mailboxes, banisters, the frame of the lift, a bicycle, a stroller, umbrellas, shoes
        static Sprite MakeEntranceThing(Interior r, RoomThing t)
        {
            EntranceLook k = LookOfEntrance(r);
            switch (t.Kind)
            {
                case HomeThing.StairHitUp:
                case HomeThing.StairHitDown: return null;                       // only something to click
                case HomeThing.Stairs: return MakeStairBanister(r, t, k);
                case HomeThing.StairRail: return MakeSecondRail(r, t, k);
                case HomeThing.Lift: return MakeLiftFrame(r, t, k);
                case HomeThing.Mailboxes: return MakeMailboxes(r, t, k);
                case HomeThing.Bicycle: return MakeBicycle(t);
                case HomeThing.Stroller: return MakeStroller(t);
                case HomeThing.Umbrellas: return MakeUmbrellas(t);
                case HomeThing.Shoes: return MakeShoes(t);
                case HomeThing.ShoeRack: return MakeShoeRack(t);
                default:
                {
                    RayScene s = new RayScene();
                    s.Box(RMat.Of(Ramp.Stone), 0, (t.I1 - t.I0) * 24, 0, (t.J1 - t.J0) * 24, 0, Math.Max(1, t.Z1));
                    return s.Render(true);
                }
            }
        }

        // as many boxes as there are flats (Seed), on the left wall: each with its slot, name and lock
        static Sprite MakeMailboxes(Interior r, RoomThing t, EntranceLook k)
        {
            RayScene s = new RayScene(); s.LaterWins = true;
            int units = Math.Max(1, t.Seed);
            // the rows that leave no hole and keep the boxes wide
            double len = (t.J1 - t.J0) * 24;
            int rows = 5, best = int.MaxValue;
            for (int n = 2; n <= 5; n++)
            {
                int c = (units + n - 1) / n;
                int cost = (c * n - units) * 20 + (len / c < 9 ? 1000 - (int)(len / c * 10) : 0) + n;
                if (cost < best) { best = cost; rows = n; }
            }
            int cols = (units + rows - 1) / rows;
            double wide = Math.Min(13, len / cols), tall = Math.Min(11, 30.0 / rows);
            double used = wide * cols, v0 = (len - used) / 2, top = t.Z0 + tall * rows + 1;
            RMat shell = RMat.Of(k.Box, k.Box == Ramp.Dark ? 0 : -2), door = RMat.Of(k.Box, k.Box == Ramp.Dark ? 1 : 0), shine = RMat.Of(k.Box, k.Box == Ramp.Dark ? 2 : 1);
            s.Box(shell, 0, 2.6, v0 - 1.5, v0 + used + 1.5, t.Z0 - 1, top);
            if (rows * cols > units)
            {
                // blank plates where a short row leaves room
                double gap = (cols - (units - cols * (rows - 1))) * wide / 2.0, z = top - rows * tall;
                s.Box(door, 2, 3.2, v0 + 0.7, v0 + gap - 0.7, z + 0.6, z + tall - 0.6);
                s.Box(door, 2, 3.2, v0 + used - gap + 0.7, v0 + used - 0.7, z + 0.6, z + tall - 0.6);
            }
            s.Box(shine, 0, 3.8, v0 - 2, v0 + used + 2, top, top + 1.8);
            for (int n = 0; n < units; n++)
            {
                int col = n % cols, row = n / cols;
                int inRow = row < rows - 1 ? cols : units - cols * (rows - 1);          // a short last row stands in the middle
                double a = v0 + (cols - 1 - col) * wide - (cols - inRow) * wide / 2.0, z = top - 1 - (row + 1) * tall + 1;
                s.Box(door, 2, 3.4, a + 0.7, a + wide - 0.7, z + 0.6, z + tall - 0.6);
                s.Box(shine, 2.4, 3.6, a + 0.7, a + wide - 0.7, z + tall - 1.6, z + tall - 0.6);
                s.Box(k.Box == Ramp.Dark ? RMat.Of(Ramp.Steel, 1) : RMat.Fix(0x14121A), 2.6, 3.8, a + 2, a + wide - 2, z + tall - 3, z + tall - 2);       // the slot
                if (tall >= 7) s.Box(RMat.Of(Ramp.White), 2.6, 3.8, a + 2.2, a + wide - 3.4, z + 2, z + 3.6);               // the name
                s.Dot(Pal.C(k.Box == Ramp.Yellow ? Ramp.Dark : Ramp.Yellow, 3), 4, a + 1.8, z + 2.6);                        // the keyhole
            }
            // a shelf below for the parcels, with one waiting
            s.Box(shine, 0, 4.6, v0 - 1, v0 + used + 1, t.Z0 - 3, t.Z0 - 1.4);
            return s.Render(true);
        }

        // a bar from one point to another, square in section
        static void Strut(RayScene s, RMat m, double u0, double v0, double z0, double u1, double v1, double z1, double th)
        {
            double h = th / 2;
            List<double> pts = new List<double>();
            foreach (double[] c in new[] { new[] { u0, v0, z0 }, new[] { u1, v1, z1 } })
                foreach (double du in new[] { -h, h }) foreach (double dv in new[] { -h, h }) foreach (double dz in new[] { -h, h }) pts.AddRange(new[] { c[0] + du, c[1] + dv, c[2] + dz });
            s.Hull(m, pts.ToArray());
        }

        // a bicycle leaning at the side, its length along j, painted line by line so that the two wheels, the frame, the saddle and the handlebar stay clear
        static Sprite MakeBicycle(RoomThing t)
        {
            int wide = (int)Math.Round((t.I1 - t.I0) * 24), deep = (int)Math.Round((t.J1 - t.J0) * 24);
            const int high = 28, edge = 5;
            Sprite sp = new Sprite();
            sp.Bmp = new Bitmap(wide + deep + edge * 2, (wide + deep) / 2 + high + edge * 2, PixelFormat.Format32bppPArgb);
            sp.Ax = deep + edge; sp.Ay = high + edge;
            Ramp[] paint = { Ramp.Red, Ramp.Blue, Ramp.Green, Ramp.Orange, Ramp.Sea };
            Ramp frame = paint[Math.Abs(t.Seed) % paint.Length];
            using (Graphics gr = Graphics.FromImage(sp.Bmp))
            using (Px p = new Px(gr))
            {
                Iso g = new Iso(p, sp.Ax, sp.Ay);
                double u = wide / 2.0, len = deep;
                const double radius = 8.4;
                // a place in the upright plane of the bicycle: how far along it and how high
                Func<double, double, Point> at = delegate(double v, double z) { return g.Pt(u / 24, v / 24, z); };
                Action<double, double, double, double, int, int> bar = delegate(double v0, double z0, double v1, double z1, int rgb, int th) { Point a = at(v0, z0), b = at(v1, z1); g.Line(a.X, a.Y, b.X, b.Y, rgb, th); };
                // the shadow on the floor
                Glaze(gr, 0x10081C, 55, g.Pt((u - 5) / 24, 2.0 / 24, 0), g.Pt((u + 3) / 24, 2.0 / 24, 0), g.Pt((u + 3) / 24, (len - 2) / 24, 0), g.Pt((u - 5) / 24, (len - 2) / 24, 0));

                double front = radius + 0.5, rear = len - radius - 0.5, hub = radius + 0.5;            // the front wheel at the far end
                foreach (double v in new[] { front, rear })
                {
                    Action<double, int, int> ring = delegate(double rr, int rgb, int th)
                    {
                        for (int n = 0; n < 28; n++)
                        {
                            double a0 = n * Math.PI / 14, a1 = (n + 1) * Math.PI / 14;
                            bar(v + rr * Math.Cos(a0), hub + rr * Math.Sin(a0), v + rr * Math.Cos(a1), hub + rr * Math.Sin(a1), rgb, th);
                        }
                    };
                    for (int n = 0; n < 4; n++) { double a = n * Math.PI / 4 + 0.35; bar(v - 6 * Math.Cos(a), hub - 6 * Math.Sin(a), v + 6 * Math.Cos(a), hub + 6 * Math.Sin(a), C(Ramp.Steel, 1), 1); }
                    ring(radius - 1.8, C(Ramp.Steel, 3), 1);                        // the rim
                    ring(radius, C(Ramp.Dark, 1), 2);                               // the tyre
                    Point h = at(v, hub); p.R(h.X - 1, h.Y - 1, 3, 3, C(Ramp.Dark, 2)); p.R(h.X, h.Y, 1, 1, C(Ramp.Steel, 3));
                }
                // the frame: v runs from the front wheel (small) to the back wheel (large)
                double crankV = len * 0.54, crankZ = 7.5, seatV = len * 0.66, seatZ = 19.5, headV = len * 0.3, headZ = 19;
                // the stays to the back wheel are thin, the three tubes of the middle and the head thicker: an open frame, so that the triangle is seen
                bar(rear, hub, crankV, crankZ, C(frame, 1), 1);
                bar(rear, hub, seatV, seatZ - 1, C(frame, 1), 1);
                bar(crankV, crankZ, seatV, seatZ + 0.5, C(frame, 2), 2);
                bar(crankV, crankZ, headV + 0.8, headZ - 3.5, C(frame, 2), 2);
                bar(seatV, seatZ - 1, headV, headZ - 0.5, C(frame, 3), 2);
                bar(headV - 0.4, headZ + 1, headV + 1.2, headZ - 5, C(frame, 1), 2);
                bar(headV + 1.2, headZ - 5, front, hub, C(Ramp.Steel, 0), 3); bar(headV + 1.2, headZ - 5, front, hub, C(Ramp.Steel, 3), 1);          // the fork
                // the saddle on its pin
                bar(seatV, seatZ, seatV + 0.6, seatZ + 3, C(Ramp.Steel, 2), 1);
                Point seat = at(seatV + 0.8, seatZ + 3.5);
                p.R(seat.X - 4, seat.Y - 1, 8, 2, C(Ramp.Dark, 1)); p.R(seat.X - 4, seat.Y + 1, 4, 1, C(Ramp.Dark, 1)); p.R(seat.X - 3, seat.Y - 2, 5, 1, C(Ramp.Wood, 2));
                // the stem, and the handlebar across with its grips
                bar(headV - 0.4, headZ + 1, headV - 1, headZ + 5, C(Ramp.Steel, 2), 2);
                Point l = g.Pt((u - 4.5) / 24, (headV - 1) / 24, headZ + 5), r0 = g.Pt((u + 4.5) / 24, (headV - 1) / 24, headZ + 5);
                g.Line(l.X, l.Y, r0.X, r0.Y, C(Ramp.Dark, 1), 2);
                p.R(l.X - 2, l.Y - 1, 3, 3, C(Ramp.Wood, 1)); p.R(r0.X, r0.Y - 1, 3, 3, C(Ramp.Wood, 1));
                // the chain, the chain wheel and the crank with its pedals
                bar(crankV, crankZ + 1.6, rear, hub + 1, C(Ramp.Dark, 3), 1);
                bar(crankV, crankZ - 2, rear, hub - 1, C(Ramp.Dark, 3), 1);
                Point c = at(crankV, crankZ); p.R(c.X - 2, c.Y - 2, 5, 5, C(Ramp.Dark, 2)); p.R(c.X - 1, c.Y - 1, 3, 3, C(Ramp.Steel, 2));
                bar(crankV - 1.8, crankZ - 3.5, crankV + 1.8, crankZ + 3.5, C(Ramp.Steel, 3), 1);
                foreach (double[] k in new[] { new[] { crankV - 1.8, crankZ - 3.5 }, new[] { crankV + 1.8, crankZ + 3.5 } }) { Point q = at(k[0], k[1]); p.R(q.X - 2, q.Y, 4, 2, C(Ramp.Dark, 1)); }
                // a lamp at the front
                Point lamp = at(headV - 2.5, headZ - 1); p.R(lamp.X, lamp.Y - 1, 3, 3, Pal.LampLight);
            }
            return sp;
        }

        // a pushchair: wheels, a crossed frame, the tub with its hood and the handle
        static Sprite MakeStroller(RoomThing t)
        {
            const double big = 1.3;
            RayScene s = new RayScene(); s.LaterWins = true;
            s.Xf = delegate(double a, double b, double z) { return new[] { a * big, b * big, z * big }; };
            double w = (t.I1 - t.I0) * 24 / big, d = (t.J1 - t.J0) * 24 / big;
            Ramp[] cloth = { Ramp.Blue, Ramp.Terra, Ramp.Green, Ramp.Slate };
            Ramp c = cloth[Math.Abs(t.Seed) % cloth.Length];
            RMat steel = RMat.Of(Ramp.Steel), dark = RMat.Of(Ramp.Dark, 1);
            foreach (double u in new[] { 3.0, w - 3 })
                foreach (double v in new[] { 2.4, d - 2.4 })
                {
                    s.Box(dark, u - 2.6, u + 2.6, v - 1, v + 1, 1.2, 4);
                    s.Box(dark, u - 1.4, u + 1.4, v - 1, v + 1, 0, 5.2);
                    s.Box(RMat.Of(Ramp.Steel, 1), u - 0.8, u + 0.8, v - 1.2, v + 1.2, 1.8, 3.4);
                }
            foreach (double v in new[] { 2.4, d - 2.4 })
            {
                Strut(s, steel, 3, v, 3, w - 5, v, 8, 1.1);
                Strut(s, steel, w - 3, v, 3, 5, v, 8, 1.1);
            }
            s.Hull(RMat.Of(c), 2, 1.5, 11, w - 2, 1.5, 11, 2, d - 1.5, 11, w - 2, d - 1.5, 11, 4, 3, 7, w - 4, 3, 7, 4, d - 3, 7, w - 4, d - 3, 7);
            s.Box(RMat.Of(c, 1), 1.8, w - 1.8, 1.3, d - 1.3, 11, 12);
            s.Box(RMat.Of(Ramp.White), 6, w - 3, 3, d - 3, 11.6, 12.4);                                          // the little blanket
            // the hood at the left end, and the handle behind it
            s.Hull(RMat.Of(c, -1), 2, 1.5, 12, 2, d - 1.5, 12, 8, 1.5, 12, 8, d - 1.5, 12, 3, 2, 17, 3, d - 2, 17, 6.5, 2, 16, 6.5, d - 2, 16);
            s.Box(RMat.Of(c, 0), 7.2, 8.2, 1.6, d - 1.6, 12, 15);
            Strut(s, steel, 2.4, 2.4, 11, 0.4, 2.4, 17, 1.1);
            Strut(s, steel, 2.4, d - 2.4, 11, 0.4, d - 2.4, 17, 1.1);
            s.Box(dark, -0.2, 1.2, 2, d - 2, 16.6, 18);
            return s.Render(true);
        }

        // a low open rack for shoes: two shelves and a top, with pairs on each
        static Sprite MakeShoeRack(RoomThing t)
        {
            RayScene s = new RayScene(); s.LaterWins = true; s.Creases = true;
            double w = (t.I1 - t.I0) * 24, d = (t.J1 - t.J0) * 24;
            RMat wood = RMat.Of(Ramp.Wood), side = RMat.Of(Ramp.Wood, -1), back = RMat.Of(Ramp.Wood, -2);
            s.Box(back, 0, w, 0, 1, 0, 13);
            s.Box(side, 0, 1.4, 0, d, 0, 14);
            s.Box(side, w - 1.4, w, 0, d, 0, 14);
            s.Box(wood, 0, w, 0, d, 1.2, 2.4);
            s.Box(wood, 0, w, 0, d, 7.2, 8.4);
            s.Box(RMat.Of(Ramp.Wood, 1), -0.4, w + 0.4, 0, d + 0.6, 13.2, 14.8);
            Ramp[] leather = { Ramp.Dark, Ramp.Red, Ramp.Blue, Ramp.White, Ramp.Sand };
            for (int shelf = 0; shelf < 2; shelf++)
                for (int pair = 0; pair < 2; pair++)
                {
                    Ramp c = leather[(Math.Abs(t.Seed) + shelf * 3 + pair) % leather.Length];
                    double u = 2.4 + pair * (w - 3) / 2, z = shelf == 0 ? 2.4 : 8.4;
                    for (int shoe = 0; shoe < 2; shoe++)
                    {
                        double a = u + shoe * 4;
                        s.Box(RMat.Of(c, 0), a, a + 3, 2, d - 0.4, z, z + 2);
                        s.Box(RMat.Of(c, 1), a, a + 3, 2, d - 3, z + 2, z + 3.6);
                    }
                }
            // a bowl on top
            s.Box(RMat.Of(Ramp.Sea, 1), w / 2 - 3, w / 2 + 3, d / 2 - 2, d / 2 + 2, 14.8, 16.4);
            return s.Render(true);
        }

        // a round stand with furled umbrellas
        static Sprite MakeUmbrellas(RoomThing t)
        {
            RayScene s = new RayScene(); s.LaterWins = true;
            double c = (t.I1 - t.I0) * 12;
            s.Shadow(c, c, 4.4, 4.4);
            s.Frustum(RMat.Of(Ramp.Steel, -1), 'z', c, c, 0, 8, 3.4, 4.2, 10);
            s.Frustum(RMat.Of(Ramp.Yellow, 0), 'z', c, c, 6.8, 1.4, 4.5, 4.5, 10);
            Ramp[] cloth = { Ramp.Red, Ramp.Blue, Ramp.Dark };
            double[][] lean = { new[] { -2.2, -1.0, -3.4, -1.6 }, new[] { 1.8, -1.6, 2.8, -2.4 }, new[] { 0.4, 1.8, 0.8, 3.2 } };
            for (int n = 0; n < 3; n++)
            {
                double u0 = c + lean[n][0] * 0.4, v0 = c + lean[n][1] * 0.4, u1 = c + lean[n][2], v1 = c + lean[n][3];
                Strut(s, RMat.Of(cloth[n], n == 2 ? 1 : 0), u0, v0, 5, u1, v1, 15, 1.8);
                Strut(s, RMat.Of(Ramp.Wood, 1), u1, v1, 15, u1, v1, 20, 0.9);
                s.Box(RMat.Of(Ramp.Wood, 1), u1 - 0.4, u1 + 1.8, v1 - 0.5, v1 + 0.5, 19.4, 20.6);
            }
            return s.Render(true);
        }

        // two pairs of shoes by a door, side by side along the wall
        static Sprite MakeShoes(RoomThing t)
        {
            RayScene s = new RayScene(); s.LaterWins = true;
            bool west = t.Style == 1;                     // by a door of the left wall: they run along j
            if (west) s.Xf = delegate(double u, double v, double z) { return new[] { v, u, z }; };
            Ramp[] leather = { Ramp.Wood, Ramp.Dark, Ramp.Red, Ramp.Blue, Ramp.White };
            for (int pair = 0; pair < 2; pair++)
            {
                Ramp c = leather[(Math.Abs(t.Seed) * 3 + pair * 2) % leather.Length];
                double size = pair == 0 ? 1.0 : 0.8;
                for (int shoe = 0; shoe < 2; shoe++)
                {
                    double u = 0.4 + pair * 6.2 + shoe * 2.7, long_ = 5.6 * size;
                    s.Box(RMat.Of(Ramp.Stone, 0), u, u + 2.1, 0.6, 0.6 + long_, 0, 0.8);
                    s.Box(RMat.Of(c, 0), u, u + 2.1, 0.6, 0.6 + long_ - 0.4, 0.8, 1.8);
                    s.Box(RMat.Of(c, 1), u, u + 2.1, 0.6, 0.6 + long_ * 0.45, 1.8, 3);
                    s.Box(RMat.Fix(0x14121A), u + 0.4, u + 1.7, 1, 0.6 + long_ * 0.32, 2.8, 3.1);
                }
            }
            return s.Render(true);
        }
    }
}
