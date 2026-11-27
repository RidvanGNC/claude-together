// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The life on the coast, drawn: the parked cars, the people (walking, swimming, lying in the sun, building castles), the sand castles.
    static partial class WorldArt
    {
        static void AddBeach(List<Item> items, Iso g, AnimFrame f)
        {
            if (f.Flow == null || f.Flow.Beach == null) return;
            BeachLife b = f.Flow.Beach;
            long ms = f.Ms;
            foreach (CityCar c in b.Parked)
            {
                int sx = g.X(c.I, c.J), sy = g.Y(c.I, c.J, 0);
                if (!OnScreen(sx - 60, sy - 40, 120, 60)) continue;
                CityCar cc = c;
                items.Add(MkBox(g, ItemKind.BeachCar, CarBox(c), delegate(Px p) { Vehicle(g, cc, ms, true); }));
            }
            foreach (Castle ca in b.Castles)
            {
                if (ca.Built <= 0.02) continue;
                int sx = g.X(ca.I, ca.J), sy = g.Y(ca.I, ca.J, 0);
                if (!OnScreen(sx - 20, sy - 30, 40, 40)) continue;
                Castle cc = ca;
                items.Add(MkAt(g, ItemKind.Castle, ca.I, ca.J, delegate(Px p) { SandCastle(p, sx, sy, cc.Built, cc.Gone > 40 ? 1.0 - (cc.Gone - 40) / 40.0 : 1.0); }));
            }
            foreach (BeachGroup grp in b.Groups)
                foreach (BeachPerson per in grp.People)
                {
                    if (per.State == BState.InCar || per.State == BState.Gone) continue;
                    int sx = g.X(per.X, per.Y), sy = g.Y(per.X, per.Y, 0);
                    if (!OnScreen(sx - 16, sy - 30, 32, 44)) continue;
                    BeachPerson pp = per;
                    switch (per.State)
                    {
                        case BState.Walk:
                            items.Add(MkBox(g, ItemKind.BeachPerson, Box3.Around(per.X, per.Y, 0.12, 0.12, OnBridge(per.X, per.Y), OnBridge(per.X, per.Y) + 16), delegate(Px p)
                            {
                                Facing face = FaceOf(pp.FaceI, pp.FaceJ);
                                int step = (int)(pp.Walked * 2.6) % 4;
                                FloorNpc.DrawBeacher(p, pp.Style, pp.Kid, sx, sy - OnBridge(pp.X, pp.Y), face, step);
                                if (pp.Wade > 0.03) Wading(p, sx, sy, pp.Wade, ms, pp.Phase);
                            }));
                            break;
                        case BState.Swim:
                            items.Add(MkAt(g, ItemKind.BeachPerson, per.X, per.Y, delegate(Px p) { FloorNpc.DrawSwimmer(p, pp.Style, pp.Kid, sx, sy, ms, pp.Phase, pp.FaceI, pp.FaceJ); }));
                            break;
                        case BState.Lie:
                        case BState.Sit:
                            {
                                double z = pp.Seat != null && pp.Seat.Kind == 20 ? 6 : 1.5;
                                int ly = sy - (int)z;
                                items.Add(MkBox(g, ItemKind.BeachLier, Box3.Around(per.X, per.Y, per.AlongJ ? 0.2 : 0.45, per.AlongJ ? 0.45 : 0.2, 0, 8), delegate(Px p)
                                {
                                    if (pp.OnOwnTowel) Towel(p, sx, sy, pp.AlongJ, pp.Style);
                                    FloorNpc.DrawLying(p, pp.Style, pp.Kid, sx, ly, pp.AlongJ, pp.State == BState.Sit, ms);
                                }));
                                break;
                            }
                        case BState.Build:
                            items.Add(MkAt(g, ItemKind.BeachPerson, per.X, per.Y, delegate(Px p) { FloorNpc.DrawBuilder(p, pp.Style, sx, sy, ms); }));
                            break;
                    }
                }
        }

        /// <summary>How high the deck of a bridge over the river is above the ground (pixels) at a place.</summary>
        static int OnBridge(double i, double j)
        {
            return i >= CityMap.RiverI0 + 0.3 && i <= CityMap.RiverI1 + 0.7 && (j <= CityMap.PavJ || (j >= CityMap.PromJ && j < CityMap.SandJ)) ? 3 : 0;
        }

        static Facing FaceOf(double di, double dj)
        {
            if (Math.Abs(di) < 1e-6 && Math.Abs(dj) < 1e-6) return Facing.Down;
            if (Math.Abs(di) >= Math.Abs(dj)) return di > 0 ? Facing.Right : Facing.Up;
            return dj > 0 ? Facing.Left : Facing.Up;
        }

        /// <summary>The water round the legs of somebody who walks into the sea: it comes up the body, with a little foam round the knees.</summary>
        static void Wading(Px p, int x, int y, double depth, long ms, double phase)
        {
            int h = 2 + (int)(depth * 8);
            p.RA(x - 6, y - h, 13, h + 1, Pal.C(Ramp.Sea, 3), 165);
            int ph = (int)((ms / 300 + (int)(phase * 5)) % 3);
            p.RA(x - 7 + ph, y - h, 14 - ph * 2, 1, Pal.Shift(0xE6F6F8), 190);
        }

        /// <summary>A towel a person has spread on the sand: a flat striped strip along i or j, seen on the ground.</summary>
        static void Towel(Px p, int x, int y, bool alongJ, int style)
        {
            int c1 = Pal.C(BeachCols[(style >> 6) % BeachCols.Length], 2), c2 = Pal.C(Ramp.White, 3);
            for (int u = -10; u <= 10; u++)
                for (int v = -3; v <= 3; v++)
                {
                    int px = alongJ ? x + u + v : x + u - v, py = alongJ ? y - u / 2 + v / 2 : y + u / 2 + v / 2;
                    int rgb = (Math.Abs(u) / 3) % 2 == 0 ? c1 : c2;
                    p.R(px, py, 1, 2, rgb);
                }
        }

        /// <summary>A sand castle: a mound with a moat, four towers, a keep with a battlement, a flag when it is finished. It grows as the child builds it (0 to 1).</summary>
        static void SandCastle(Px p, int x, int y, double built, double stand)
        {
            if (stand <= 0.02) return;
            int s1 = Pal.Shade(Pal.C(Ramp.Sand, 1), 0.12), s2 = Pal.Shade(Pal.C(Ramp.Sand, 2), 0.1), s3 = Pal.Light(Pal.C(Ramp.Sand, 3), 0.3), s0 = Pal.Shade(Pal.C(Ramp.Sand, 0), 0.25);
            double k = Math.Max(0.15, built) * stand;
            int w = 5 + (int)(k * 6);                                                   // half width of the mound
            p.E(x - w - 3, y - 3, (w + 3) * 2, 8, s0);                                  // the moat, damp sand
            p.E(x - w, y - 4, w * 2, 8, s2);
            p.R(x - w + 1, y - 2, w * 2 - 2, 2, s1);
            if (built < 0.2) { p.R(x - 3, y - 6, 6, 3, s2); p.R(x - 3, y - 6, 6, 1, s3); return; }
            int th = (int)(2 + built * 7 * stand);                                      // the height of the towers
            foreach (int dx in new[] { -w + 2, w - 5 })
                foreach (int dy in new[] { -1, 2 })
                {
                    int tx = x + dx, ty = y + dy;
                    p.R(tx - 1, ty - th - 1, 6, th + 2, s0); p.R(tx, ty - th, 4, th, s2); p.R(tx + 3, ty - th, 1, th, s1); p.R(tx, ty - th, 4, 1, s3);
                    if (built > 0.7) { p.P(tx, ty - th - 1, s3); p.P(tx + 2, ty - th - 1, s3); }
                }
            int kh = (int)(4 + built * 10 * stand);
            p.R(x - 4, y - 4 - kh, 9, kh + 4, s0); p.R(x - 3, y - 3 - kh, 7, kh + 2, s2); p.R(x + 2, y - 3 - kh, 2, kh + 2, s1); p.R(x - 3, y - 3 - kh, 7, 1, s3);
            if (built > 0.5) { p.R(x - 3, y - 4 - kh, 1, 1, s3); p.R(x - 1, y - 4 - kh, 1, 1, s3); p.R(x + 1, y - 4 - kh, 1, 1, s3); p.R(x + 3, y - 4 - kh, 1, 1, s3); }
            p.R(x - 1, y - 2, 3, 3, s0);                                                // the gate
            if (built > 0.97 && stand > 0.9)
            {
                p.R(x, y - 3 - kh - 5, 1, 5, Pal.C(Ramp.Steel, 2));
                p.R(x + 1, y - 3 - kh - 5, 3, 2, Pal.C(Ramp.Red, 2));
            }
        }
    }
}
