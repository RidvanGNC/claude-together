// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;

namespace ClaudeTogether
{
    // Nature and street things: small things on the ground.
    static partial class WorldArt
    {
        // ---------- small things on the ground ----------

        static Sprite MakeProp(int kind, int seed)
        {
            RayScene s = new RayScene();
            switch (kind)
            {
                case 0: Bench(s, seed); break;
                case 1: Lamp(s); break;
                case 2: Hedge(s, true); break;
                case 3: Hedge(s, false); break;
                case 4: Bush(s, seed); break;
                case 5: Bin(s); break;
                case 6: Tub(s, seed); break;
                case 7: return SignSprite(0, seed);
                case 8: TableUmbrella(s, seed); break;
                case 9: return SignSprite(1, seed);
                case 10: return SignSprite(2, seed);
                case 12: Flag(s, seed); break;
                case 13: Fountain(s); break;
                case 14: FlowerBed(s, seed); break;
                case 16: ShrubRow(s, seed); break;
                case 17: FlowerShrub(s, seed); break;
                case 18: Reeds(s, seed); break;
                case 28: return ParkSignSprite();
                case 40: BridgeRail(s); break;
                case 47: StopProp(s); break;
                case 48: break;                                              // drawn in pieces by AddFootbridge
                case 54: Windsock(s, seed); break;
                case 55: FuelTank(s); break;
                case 56: JetBridge(s); break;
                case 57: BaggageTrain(s); break;
                case 58: RiverBarrier(s); break;
                case 59: case 60: case 61: case 62: case 63: return MakeAirportWall(kind - CityMap.WallKind, 24, seed == 1);
                case 64: return MakeAirportGate();
                case 65: break;                                              // not used
                case 66: return MakeAirportWall(0, 12, false);
                case 67: BusShelter(s); break;
                case 68: BufferStop(s); break;
                case 69: return MakeCheckpoint(seed);
                case CityMap.FenceKind: IronFence(s, seed == 1); break;
                case CityMap.PedGateKind: return MakePedGate();
                case CityMap.CarGateKind: return MakeCarGate();
                case CityMap.GuardKind: return MakeGuardHouse();
                case CityMap.ParkedCarKind: break;                          // drawn as a car by AddLots
                case 45: FunGate(s, seed == 1); break;
                case CityMap.FunFenceKind: PicketFence(s, seed == 1); break;
                case CityMap.TicketKind: return MakeTicketBooth(seed);
                case CityMap.PirateKind: PirateStand(s); break;
                case CityMap.DropTowerKind: DropTower(s); break;
                case CityMap.SwingRideKind: SwingRide(s); break;
                case CityMap.BumperKind: BumperRing(s); break;
                case CityMap.TeacupKind: TeacupFloor(s); break;
                case CityMap.HauntedKind: return MakeHauntedHouse();
                default: if (kind >= 29 && kind <= 39) SiteProp(s, kind, seed); else if (kind >= 41 && kind <= 46) FunProp(s, kind, seed); else if (kind >= 49 && kind <= 53) PublicProp(s, kind, seed); else if (kind >= 54 && kind <= 57) { } else if (kind >= 19) BeachProp(s, kind, seed); break;
            }
            return s.Render(true);
        }

        /// <summary>How many looks a kind of prop has (the seed of a prop is taken modulo this).</summary>
        static int PV(int kind) { return kind == 19 ? 5 : (kind == 20 || kind == 24 ? 10 : (kind == 26 || kind == 35 || kind == 36 || kind == 44 ? 2 : (kind == 29 || kind == 33 ? 4 : (kind == 52 ? 2 : ((kind >= CityMap.WallKind && kind < CityMap.GateKind) || kind == CityMap.CheckpointKind || kind == CityMap.FenceKind || kind == CityMap.FunFenceKind || kind == 45 ? 2 : (kind >= 30 ? 1 : 4)))))); }

        /// <summary>
        /// A short barrier along the bank of the river (one tile along j, its middle at the origin): a kerb of pale stones, short iron posts with round heads and two chains sagging
        /// between them.
        /// </summary>
        static void RiverBarrier(RayScene s)
        {
            RMat stone = RMat.Of(Ramp.Stone, 1), cap = RMat.Of(Ramp.Concrete), iron = RMat.Of(Ramp.Dark, 1), chain = RMat.Of(Ramp.Steel, -1), band = RMat.Of(Ramp.Yellow);
            s.Shadow(0.5, 0, 2.5, 12);
            for (int k = 0; k < 3; k++) { double v = -12 + 8 * k; s.Box(k % 2 == 0 ? stone : cap, -1.6, 1.6, v + 0.15, v + 7.85, 0, 2.2); }        // the kerb stones
            foreach (double v in new[] { -9.0, 3.0 })
            {
                s.Frustum(iron, 'z', 0, v, 2.2, 6.2, 1.1, 0.9, 8);
                s.Frustum(band, 'z', 0, v, 6.6, 0.9, 1.15, 1.15, 8);
                s.Sphere(iron, 0, v, 8.8, 1.35);
            }
            // the chains from post to post (the last reaches into the next tile's first post)
            foreach (double[] span in new[] { new[] { -9.0, 3.0 }, new[] { 3.0, 15.0 }, new[] { -12.0, -9.0 } })
            {
                double a = span[0], b = span[1];
                if (b > 12) b = 12;
                for (double v = a; v < b - 0.01; v += 1.5)
                {
                    double t = (v + 0.75 - span[0]) / 12.0;                                     // along a span of 12 from post to post
                    if (span[0] < -11) t = (v + 0.75 + 21) / 12.0;
                    double sag = 4 * t * (1 - t) * 1.8;
                    foreach (double z in new[] { 6.6, 4.2 }) s.Box(chain, -0.35, 0.35, v, Math.Min(b, v + 1.5), z - sag * (z > 5 ? 1.0 : 0.6), z - sag * (z > 5 ? 1.0 : 0.6) + 0.8);
                }
            }
        }

        /// <summary>A bench. The seed turns it: 0 faces +j (the usual view), 1 faces -j, 2 faces +i, 3 faces -i.</summary>
        static void Bench(RayScene s, int o)
        {
            if (o == 0) s.Xf = delegate(double u, double v, double z) { return new[] { u, v, z }; };
            else if (o == 1) s.Xf = delegate(double u, double v, double z) { return new[] { u, -v, z }; };
            else if (o == 2) s.Xf = delegate(double u, double v, double z) { return new[] { v, u, z }; };
            else s.Xf = delegate(double u, double v, double z) { return new[] { -v, u, z }; };
            RMat wood = RMat.Of(Ramp.Wood), dark = RMat.Of(Ramp.Dark, 1);
            s.Shadow(0, 0, 11, 5.5);
            foreach (double x in new[] { -7.0, 7.0 }) s.Box(dark, x - 0.5, x + 0.5, -2.8, 2.8, 0, 5.2);
            for (int k = 0; k < 3; k++) s.Box(wood, -9, 9, -2.8 + k * 1.95, -1.4 + k * 1.95, 5.0, 6.4);
            s.Box(wood, -9, 9, -3.2, -2.4, 7.2, 9.0); s.Box(wood, -9, 9, -3.4, -2.6, 9.6, 11.4);
            foreach (double x in new[] { -8.2, 8.2 }) s.Box(dark, x - 0.5, x + 0.5, -3.4, -2.4, 5.0, 11.4);
        }

        /// <summary>
        /// The fountain of the park: a round stone basin with a scalloped rim and water in it, a pedestal with a big bowl, a stem and a small bowl, a stone
        /// finial with a gold ball, a ring of flowers round it. The water that moves is drawn over it every picture (see <see cref="FountainSpray"/>).
        /// </summary>
        /// <summary>A flat ring (a rim) between two radii, made of short solid pieces so that the inside stays open.</summary>
        static void Ring(RayScene s, RMat m, double cx, double cy, double r0, double r1, double z0, double z1, int segs)
        {
            for (int k = 0; k < segs; k++)
            {
                double a0 = k * 2 * Math.PI / segs, a1 = (k + 1) * 2 * Math.PI / segs + 0.02;
                s.Hull(m, cx + Math.Cos(a0) * r0, cy + Math.Sin(a0) * r0, z0, cx + Math.Cos(a1) * r0, cy + Math.Sin(a1) * r0, z0, cx + Math.Cos(a0) * r1, cy + Math.Sin(a0) * r1, z0, cx + Math.Cos(a1) * r1, cy + Math.Sin(a1) * r1, z0,
                          cx + Math.Cos(a0) * r0, cy + Math.Sin(a0) * r0, z1, cx + Math.Cos(a1) * r0, cy + Math.Sin(a1) * r0, z1, cx + Math.Cos(a0) * r1, cy + Math.Sin(a0) * r1, z1, cx + Math.Cos(a1) * r1, cy + Math.Sin(a1) * r1, z1);
            }
        }

        static void Fountain(RayScene s)
        {
            RMat stone = RMat.Of(Ramp.Stone), pale = RMat.Of(Ramp.Stone, 1), water = RMat.Of(Ramp.Water, 1), gold = RMat.Of(Ramp.Yellow);
            s.Shadow(3, 3, 25, 17);
            s.Frustum(RMat.Of(Ramp.Concrete), 'z', 0, 0, 0, 1.4, 20.5, 20.5, 14);
            // the basin: a wall, the water, a rim round the water with a scalloped edge
            s.Frustum(stone, 'z', 0, 0, 1.4, 5.0, 17.2, 16.6, 14);
            s.Frustum(water, 'z', 0, 0, 5.8, 0.8, 16.2, 16.2, 14);
            Ring(s, pale, 0, 0, 15.8, 18.2, 6.0, 7.8, 14);
            for (int k = 0; k < 14; k++)
            {
                double an = k * 2 * Math.PI / 14;
                s.Sphere(pale, Math.Cos(an) * 17.8, Math.Sin(an) * 17.8, 8.2, 1.3);
            }
            // the pedestal and the big bowl
            s.Frustum(stone, 'z', 0, 0, 5.8, 4.4, 4.6, 3.2, 10);
            s.Frustum(pale, 'z', 0, 0, 9.8, 0.9, 4.2, 4.2, 10);
            s.Frustum(stone, 'z', 0, 0, 10.7, 2.4, 3.6, 9.4, 14);
            s.Frustum(water, 'z', 0, 0, 12.6, 0.6, 8.4, 8.4, 14);
            Ring(s, pale, 0, 0, 8.2, 10.2, 12.6, 13.6, 12);
            // the stem and the small bowl
            s.Frustum(stone, 'z', 0, 0, 12.8, 5.0, 2.2, 1.6, 8);
            s.Frustum(pale, 'z', 0, 0, 16.4, 1.0, 3.0, 3.0, 8);
            s.Frustum(stone, 'z', 0, 0, 17.4, 2.0, 2.0, 6.0, 12);
            s.Frustum(water, 'z', 0, 0, 19.2, 0.5, 5.2, 5.2, 12);
            Ring(s, pale, 0, 0, 5.0, 6.6, 19.0, 20.0, 10);
            // the finial
            s.Frustum(stone, 'z', 0, 0, 19.6, 5.6, 1.3, 0.9, 8);
            s.Sphere(gold, 0, 0, 25.8, 1.7);
            // the spouts on the rim and a ring of flowers
            for (int k = 0; k < 8; k++)
            {
                double an = k * Math.PI / 4 + Math.PI / 8;
                s.Sphere(gold, Math.Cos(an) * 17.2, Math.Sin(an) * 17.2, 8.7, 1.1);
            }
            Ramp[] fl = { Ramp.Red, Ramp.Yellow, Ramp.White, Ramp.Orange };
            for (int k = 0; k < 16; k++)
            {
                double an = k * 2 * Math.PI / 16 + 0.2, r = 22.2;
                s.Sphere(RMat.Leaf(Ramp.Leaf), Math.Cos(an) * r, Math.Sin(an) * r, 1.6, 2.1);
                s.Sphere(RMat.Of(fl[k % 4]), Math.Cos(an) * r, Math.Sin(an) * r, 3.7, 1.15);
            }
        }

        static readonly int[] DropTone = { 0xBFE4FA, 0xE6F6FF, 0xFFFFFF };

        /// <summary>The moving water of the fountain, over its sprite: a jet from the finial, sheets over the rims of the bowls, little arcs from the spouts, rings on the water.</summary>
        static void FountainSpray(Px p, Iso g, double ci, double cj, long ms)
        {
            double t = ms / 1000.0;
            double ox = ci * Iso.HW, oy = cj * Iso.HW;
            Action<double, double, double, int> drop = delegate(double r, double an, double z, int tone)
            {
                Point q = g.Pt3(ox + Math.Cos(an) * r, oy + Math.Sin(an) * r, z);
                p.R(q.X, q.Y, 1, tone == 2 ? 2 : 1, Pal.Shift(DropTone[tone]));
            };
            // the jet: drops go up from the finial and fall back into the small bowl
            for (int k = 0; k < 9; k++)
            {
                double u = (t * 0.85 + k / 9.0) % 1.0, an = k * 2.4;
                drop(u * 4.5, an, 26.5 + 10.0 * 4 * u * (1 - u) * 0.9 - 6.0 * u, k % 3);
            }
            // over the rim of the small bowl into the big bowl
            for (int s2 = 0; s2 < 8; s2++)
                for (int k = 0; k < 2; k++)
                {
                    double u = (t * 1.3 + k * 0.5 + s2 * 0.13) % 1.0, an = s2 * Math.PI / 4;
                    drop(6.6 + 2.4 * u, an, 19.8 - 6.6 * u * u, 1);
                }
            // over the rim of the big bowl into the basin
            for (int s2 = 0; s2 < 10; s2++)
                for (int k = 0; k < 2; k++)
                {
                    double u = (t * 1.5 + k * 0.5 + s2 * 0.11) % 1.0, an = s2 * 2 * Math.PI / 10 + 0.2;
                    drop(10.4 + 3.2 * u, an, 13.4 - 6.8 * u * u, 0);
                }
            // the spouts on the rim throw an arc into the basin
            for (int s2 = 0; s2 < 8; s2++)
                for (int k = 0; k < 3; k++)
                {
                    double u = (t * 0.9 + k / 3.0 + s2 * 0.17) % 1.0, an = s2 * Math.PI / 4 + Math.PI / 8;
                    drop(17.0 - 6.0 * u, an, 8.6 + 4.0 * 4 * u * (1 - u) - 2.2 * u, 2 - k % 3);
                }
            // rings spreading on the water where the water lands
            for (int s2 = 0; s2 < 7; s2++)
            {
                double u = (t * 0.7 + s2 / 7.0) % 1.0, an = s2 * 2 * Math.PI / 7 + 0.4, rr = 12.5 + (s2 % 2) * 1.8;
                double cx = Math.Cos(an) * rr, cy = Math.Sin(an) * rr, rad = 1.0 + u * 3.6;
                int alpha = (int)(150 * (1 - u));
                for (int k = 0; k < 10; k++)
                {
                    double a2 = k * Math.PI / 5;
                    Point q = g.Pt3(ox + cx + Math.Cos(a2) * rad, oy + cy + Math.Sin(a2) * rad, 6.7);
                    p.RA(q.X, q.Y, 1, 1, 0xE6F6FF, alpha);
                }
            }
            // sparkles on the water
            for (int k = 0; k < 9; k++)
            {
                long ph = ms / 260 + k * 7;
                int h = City.Hash((int)ph, k, 91);
                double an = (h % 628) / 100.0, rr = 11 + (h / 7 % 100) * 0.045;
                Point q = g.Pt3(ox + Math.Cos(an) * rr, oy + Math.Sin(an) * rr, 6.7);
                p.P(q.X, q.Y, Pal.Shift(0xFFFFFF));
            }
        }

        static void Lamp(RayScene s)
        {
            RMat steel = RMat.Of(Ramp.Dark, 2);
            s.Frustum(RMat.Of(Ramp.Concrete), 'z', 0, 0, 0, 3.0, 2.6, 2.0, 6);
            s.Frustum(steel, 'z', 0, 0, 3, 43, 1.1, 0.8, 6);
            s.Hull(steel, 0, -0.5, 44, 0, 0.5, 44, 0, -0.5, 46.6, 0, 0.5, 46.6, 10.5, -0.5, 48.4, 10.5, 0.5, 48.4, 10.5, -0.5, 49.8, 10.5, 0.5, 49.8);
            s.Box(RMat.Of(Ramp.Steel), 8.2, 14.6, -2.3, 2.3, 47.6, 49.8);
            s.Box(RMat.Lamp(Pal.Night ? Pal.LampLight : 0xF2F2E4), 8.8, 14.0, -1.7, 1.7, 47.0, 47.7);
        }

        static void Hedge(RayScene s, bool alongI)
        {
            if (alongI) s.Xf = delegate(double u, double v, double z) { return new[] { u, v, z }; };
            else s.Xf = delegate(double u, double v, double z) { return new[] { v, u, z }; };
            RMat leaf = RMat.Leaf(Ramp.Leaf);
            s.Hull(leaf, -12, -4.4, 0, 12, -4.4, 0, -12, 4.4, 0, 12, 4.4, 0, -11.4, -3.6, 9.4, 11.4, -3.6, 9.4, -11.4, 3.6, 9.4, 11.4, 3.6, 9.4,
                         -12, -4.4, 6, 12, -4.4, 6, -12, 4.4, 6, 12, 4.4, 6);
        }

        static void Bush(RayScene s, int seed)
        {
            RMat leaf = RMat.Leaf(Ramp.Leaf);
            s.Shadow(0, 1, 10, 7);
            s.Sphere(leaf, -4, 0, 5, 5.2); s.Sphere(leaf, 4, 1.5, 4.6, 4.8); s.Sphere(leaf, 0.5, -3, 6.4, 5.0); s.Sphere(leaf, 0, 3.5, 4.2, 4.2);
            if (seed % 2 == 0)
            {
                s.Sphere(RMat.Of(Ramp.Red), -4.5, 3.5, 7.0, 1.2); s.Sphere(RMat.Of(Ramp.Yellow), 5.5, 2.5, 7.0, 1.2); s.Sphere(RMat.Of(Ramp.Red), 1, -3, 11.2, 1.2);
                s.Sphere(RMat.Of(Ramp.White), 2.5, 4, 5.6, 1.1);
            }
        }

        static readonly int[][] FlowerSets =
        {
            new[] { 0xE2525A, 0xF8DE68 }, new[] { 0xB58CF2, 0xF4F0E0 }, new[] { 0xF28CC8, 0xFFE0EC }, new[] { 0xF69C44, 0xF8DE68 }
        };

        /// <summary>A flower bed along a path: a low border of stones, soil, and rows of flowers in two colours with leaves between them.</summary>
        static void FlowerBed(RayScene s, int seed)
        {
            int[] cols = FlowerSets[seed % 4];
            s.Shadow(0, 0, 14, 6);
            s.Box(RMat.Of(Ramp.Stone), -12.5, 12.5, -5, 5, 0, 2.6);
            s.Box(RMat.Of(Ramp.Wood, -1), -11.2, 11.2, -3.8, 3.8, 2.6, 3.0);
            for (int row = 0; row < 3; row++)
                for (int k = 0; k < 8; k++)
                {
                    double u = -10 + k * 2.9 + (row % 2) * 1.4, v = -2.6 + row * 2.6;
                    s.Sphere(RMat.Leaf(Ramp.Leaf), u, v, 3.8, 1.9);
                    s.Sphere(RMat.Fix(cols[(k + row) % 2]), u, v, 5.4, 1.35);
                }
        }

        /// <summary>A row of three round shrubs.</summary>
        static void ShrubRow(RayScene s, int seed)
        {
            s.Shadow(0, 1, 15, 6);
            double[] u = { -8, 0, 8 };
            for (int k = 0; k < 3; k++) s.Sphere(RMat.Leaf(seed % 2 == 0 ? Ramp.Leaf : Ramp.Grass), u[k], 0, 4.6 + (k % 2) * 0.8, 5.0);
        }

        /// <summary>A shrub covered with flowers.</summary>
        static void FlowerShrub(RayScene s, int seed)
        {
            int[] cols = FlowerSets[seed % 4];
            RMat leaf = RMat.Leaf(Ramp.Leaf);
            s.Shadow(0, 1, 10, 7);
            s.Sphere(leaf, -3.5, 0, 5, 5.0); s.Sphere(leaf, 3.5, 1, 4.6, 4.6); s.Sphere(leaf, 0, -2.5, 6.4, 4.8);
            for (int k = 0; k < 16; k++)
            {
                double an = k * 2.399, el = 0.25 + (k % 4) * 0.32;
                s.Sphere(RMat.Fix(cols[k % 2]), Math.Cos(an) * 6.2 * Math.Cos(el), Math.Sin(an) * 5.2 * Math.Cos(el), 5.5 + Math.Sin(el) * 5.0, 1.15);
            }
        }

        /// <summary>Reeds and tall grass: slim leaves of different heights, a few with brown heads.</summary>
        static void Reeds(RayScene s, int seed)
        {
            s.Shadow(0, 0, 8, 5);
            for (int k = 0; k < 12; k++)
            {
                double an = k * 2.1 + seed, r = 1.5 + (k % 4) * 1.6, h = 8 + (k * 7 + seed * 3) % 7;
                double x = Math.Cos(an) * r, y = Math.Sin(an) * r;
                s.Frustum(RMat.Of(k % 3 == 0 ? Ramp.Grass : Ramp.Leaf), 'z', x, y, 0, h, 0.9, 0.2, 4);
                if (k % 4 == 1) s.Frustum(RMat.Of(Ramp.Wood), 'z', x, y, h - 4, 3.6, 0.8, 0.8, 5);
            }
        }

        static void Bin(RayScene s)
        {
            s.Shadow(0, 0, 5, 4);
            s.Frustum(RMat.Of(Ramp.Steel), 'z', 0, 0, 0, 9, 2.9, 3.3, 8);
            s.Frustum(RMat.Of(Ramp.Dark, 1), 'z', 0, 0, 9, 1.6, 3.6, 3.6, 8);
            s.Frustum(RMat.Of(Ramp.Steel, -1), 'z', 0, 0, 3.5, 0.7, 3.1, 3.1, 8);
        }

        static void Tub(RayScene s, int seed)
        {
            s.Shadow(0, 0, 8, 6);
            s.Frustum(RMat.Of(Ramp.Wood), 'z', 0, 0, 0, 6.5, 4.4, 5.0, 10);
            s.Frustum(RMat.Of(Ramp.Wood, -1), 'z', 0, 0, 6.5, 0.8, 5.2, 5.2, 10);
            RMat leaf = RMat.Leaf(Ramp.Leaf);
            s.Sphere(leaf, -1.5, 0, 8.5, 3.4); s.Sphere(leaf, 2, 1.2, 8.2, 3.2); s.Sphere(leaf, 0, -2, 8.8, 3.0);
            Ramp[] fl = { Ramp.Red, Ramp.Yellow, Ramp.Blue, Ramp.White };
            for (int k = 0; k < 6; k++)
            {
                double an = k * 1.1 + seed, rr = 2.6 + (k % 2);
                s.Sphere(RMat.Of(fl[(seed + k) % 4]), Math.Cos(an) * rr, Math.Sin(an) * rr, 10.6 + (k % 3) * 0.7, 1.15);
            }
        }
    }
}
