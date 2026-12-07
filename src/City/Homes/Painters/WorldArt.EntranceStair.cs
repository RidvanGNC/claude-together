// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace ClaudeTogether
{
    // The stair in its recess behind the far wall of an entrance or a landing, its banisters, and the lift beside it (the places are in HomeInterior.Entrance.cs).
    static partial class WorldArt
    {
        // ---------- the recess with the stair ----------

        const double StairRise = HomeInterior.LandingZ / HomeInterior.FlightSteps;
        const double WellDeep = 15;                                      // how far down the well of the flight below is drawn (pixels)

        static RMat Darkened(Ramp r, int tone, double dark) { return RMat.Fix(Outdoor.Mix(Pal.Raw(r, tone), 0x16121C, Math.Max(0, Math.Min(0.92, dark)))); }

        // everything behind the wall, as one picture: floor, walls, first flight, half landing, second flight, the well with the flight down
        static Sprite MakeStairWell(Interior r, EntranceLook k)
        {
            int floor = HomeInterior.EntranceFloorOf(r.Variant), floors = HomeInterior.EntranceFloors(HomeInterior.EntranceDesignOf(r.Variant));
            bool up = floor < floors - 1, down = floor > 0;
            RayScene s = new RayScene(); s.LaterWins = true; s.Creases = true;
            double a = HomeInterior.StairA * 24, b = HomeInterior.StairB * 24, deep = HomeInterior.StairDepth * 24, high = HomeInterior.StairWallH;
            double wide = HomeInterior.FlightWide * 24, from = HomeInterior.FlightFrom * 24, to = HomeInterior.FlightTo * 24, land = HomeInterior.LandingZ;
            double wa = HomeInterior.WellA * 24, wb = HomeInterior.WellB * 24, wf = HomeInterior.WellFrom * 24, wt = HomeInterior.WellTo * 24;
            // (u, v, z) here: u = i in pixels, v = how far behind the wall (so j = -v)
            s.Xf = delegate(double u, double v, double z) { return new[] { u, -v, z }; };

            // the floor of the recess: tiles, with the hole of the well
            for (double u = a; u < b - 0.01; u += 12)
                for (double v = 0; v < deep - 0.01; v += 12)
                {
                    double u1 = Math.Min(b, u + 12), v1 = Math.Min(deep, v + 12);
                    RMat tile = RMat.Of((((int)((u - a) / 12) + (int)(v / 12)) & 1) == 0 ? k.FloorA : k.FloorB, -1);
                    if (!down) { s.Box(tile, u, u1, v, v1, -2, 0); continue; }
                    StairTileAround(s, tile, u, u1, v, v1, wa, wb, wf, wt);
                }

            if (down)
            {
                // the sides of the well and the dark below
                RMat side = Darkened(k.Wall, 1, 0.25);
                s.Box(side, wa - 3, wa, wf, wt + 3, -WellDeep, -2);
                s.Box(Darkened(k.Wall, 2, 0.45), wa - 3, wb + 3, wt, wt + 3, -WellDeep, -2);
                s.Box(Darkened(k.Wall, 1, 0.5), wb, wb + 3, wf, wt, -WellDeep, -2);
                s.Box(RMat.Fix(0x0C0A12), wa, wb, wf, wt, -WellDeep - 2, -WellDeep);
                // the flight to the floor below: down and away from the hall, darker step by step
                int steps = 5;
                double run = (wt - wf) / steps, rise = (WellDeep - 2) / steps;
                for (int n = 0; n < steps; n++)
                {
                    double v0 = wf + n * run, top = -(n + 1) * rise, dim = 0.08 + n * 0.17;
                    s.Box(Darkened(k.Riser, 1, dim + 0.1), wa, wb, v0, v0 + run, -WellDeep, top - 1.2);
                    s.Box(Darkened(k.Tread, 3, dim), wa, wb, v0, v0 + run, top - 1.2, top);
                    s.Box(Darkened(k.Nosing, 3, dim * 0.8), wa, wb, v0 - 0.4, v0 + 1.3, top - 0.6, top + 0.35);
                }
                // the edge of the hole: a strip of metal
                s.Box(RMat.Of(k.Metal, 1), wa - 1.5, wb, wf - 1.5, wf, -1, 0.4);
            }

            // the walls of the recess: left (seen from inside), back, and the right one, whose outside is seen above the wall of the hall
            RMat left = RMat.Of(k.Wall), back = RMat.Of(k.Wall), cap = RMat.Of(k.Trim, 0), dado = RMat.Of(k.Dado, k.DadoBias + 1);
            s.Box(left, a - 4, a, 0, deep + 4, -WellDeep, high);
            s.Box(back, a - 4, b + 4, deep, deep + 4, -WellDeep, high);
            double low = HomeInterior.StairSideH;                       // the right wall is cut low, so that one looks over it at the flight that climbs
            s.Box(RMat.Of(k.Wall, 1), b, b + 4, 0, deep, -WellDeep, low);
            s.Box(cap, a - 4.5, a + 0.5, 0, deep + 4.5, high, high + 2);
            s.Box(cap, a - 4.5, b + 4.5, deep - 0.5, deep + 4.5, high, high + 2);
            s.Box(cap, b - 0.5, b + 4.5, 0, deep, low, low + 2);

            // the dado of the recess climbs with the stair
            if (up)
            {
                s.Hull(dado, a - 3, from, 0, a + 0.4, from, 0, a - 3, from, 17, a + 0.4, from, 17, a - 3, to, 0, a + 0.4, to, 0, a - 3, to, land + 17, a + 0.4, to, land + 17);
                s.Box(dado, a - 3, a + 0.4, to, deep, 0, land + 17);
                s.Box(dado, a, b, deep - 0.4, deep + 3, 0, 17);
                s.Box(dado, a, a + wide, deep - 0.4, deep + 3, land, land + 17);
                // the moulding on top of the dado and the joints of its slabs
                RMat mould = RMat.Of(k.Trim, 0);
                SlopedBar(s, mould, a - 1, a + 0.9, from, 16, to, land + 16, 1.4);
                s.Box(mould, a - 1, a + 0.9, to, deep, land + 16, land + 17.4);
                s.Box(mould, a, a + wide, deep - 0.9, deep + 1, land + 16, land + 17.4);
                for (int n = 1; n < 4; n++)
                {
                    double v = from + n * (to - from) / 4, z = n / 4.0 * land;
                    s.Box(RMat.Of(k.Dado, k.DadoBias), a - 1, a + 0.7, v, v + 0.8, z + 2, z + 15);
                }
            }
            else
            {
                s.Box(dado, a - 3, a + 0.4, 0, deep, 0, 17);
                s.Box(dado, a, b, deep - 0.4, deep + 3, 0, 17);
            }

            if (up)
            {
                // the first flight: solid steps with a tread that sticks out a little over the riser
                double run = (to - from) / HomeInterior.FlightSteps;
                for (int n = 0; n < HomeInterior.FlightSteps; n++)
                {
                    double v0 = from + n * run, top = (n + 1) * StairRise;
                    s.Box(RMat.Of(k.Riser, k.Riser == Ramp.Terra ? 0 : -1), a, a + wide, v0, to, 0, top - 1);
                    s.Box(RMat.Of(k.Tread), a, a + wide + 0.5, v0, v0 + run, top - 1, top);
                    s.Box(RMat.Of(k.Nosing, 1), a, a + wide + 0.5, v0 - 1, v0 + 0.8, top - 0.9, top);
                    if (k.Runner)
                    {
                        s.Box(RMat.Of(Ramp.Red, -1), a + 8, a + wide - 8, v0 - 1.1, v0 + run, top - 0.9, top + 0.3);
                        s.Box(RMat.Of(Ramp.Yellow), a + 8, a + 9.2, v0 - 1.1, v0 + run, top - 0.9, top + 0.35);
                        s.Box(RMat.Of(Ramp.Yellow), a + wide - 9.2, a + wide - 8, v0 - 1.1, v0 + run, top - 0.9, top + 0.35);
                        s.Box(RMat.Of(Ramp.Red, -2), a + 8, a + wide - 8, v0 - 0.2, v0 + 0.4, Math.Max(0, top - StairRise), top - 0.9);
                    }
                    // the side of the step towards the well
                    s.Box(RMat.Of(k.Stringer, k.StringerBias), a + wide - 1.5, a + wide + 0.4, v0, v0 + run, Math.Max(0, top - 7), top - 1);
                }
                // the side under the flight: a sloping board along the steps and, below it, the cupboard under the stair
                SlopedBar(s, RMat.Of(k.Trim, -1), a + wide - 1, a + wide + 0.9, from + 6, 0, to, land - 8.6, 1.5);
                if (!down)
                {
                    double v0 = 29, v1 = 44;
                    s.Box(RMat.Of(k.Trim, 0), a + wide - 1, a + wide + 0.9, v0 - 1.4, v1 + 1.4, 0, 14.4);
                    s.Box(RMat.Of(k.Door, k.DoorBias), a + wide - 1, a + wide + 1.2, v0, v1, 0, 13);
                    s.Box(RMat.Of(k.Door, k.DoorBias - 1), a + wide - 1, a + wide + 1.4, (v0 + v1) / 2 - 0.4, (v0 + v1) / 2 + 0.4, 1, 12);
                    foreach (double v in new[] { (v0 + v1) / 2 - 2.2, (v0 + v1) / 2 + 1.4 }) s.Box(RMat.Of(Ramp.Yellow, 1), a + wide - 1, a + wide + 2, v, v + 1, 7, 9);
                }
                // the half landing
                s.Box(RMat.Of(k.Riser, -1), a, b, to, deep, land - 4, land - 1.4);
                s.Box(RMat.Of(k.Tread), a, b, to, deep, land - 1.4, land);
                if (k.Runner) s.Box(RMat.Of(Ramp.Red, -1), a + 8, a + wide - 8, to, deep - 8, land - 1.3, land + 0.3);
                // the second flight, right of the half landing: up and away again, like the first, so that its risers and treads are seen; it is lost in the dark
                double s0 = HomeInterior.SecondA * 24, sFrom = HomeInterior.SecondFrom * 24, run2 = HomeInterior.SecondRun * 24, rise2 = HomeInterior.SecondRise;
                for (int n = 0; n < HomeInterior.SecondSteps; n++)
                {
                    double v0 = sFrom + n * run2, top = land + (n + 1) * rise2, dim = Math.Max(0, n - 1) * 0.15;
                    s.Box(Darkened(k.Riser, k.Riser == Ramp.Terra ? 1 : 0, dim), s0, b, v0, deep, land, top - 1.4);          // the riser and the side
                    s.Box(Darkened(k.Tread, 3, dim), s0 - 0.5, b, v0, v0 + run2, top - 1.4, top);                            // the tread
                    s.Box(Darkened(k.Nosing, k.Nosing == Ramp.White ? 3 : 2, dim), s0 - 0.5, b, v0 - 1, v0 + 1, top - 1.6, top + 0.1);     // its front edge
                    if (k.Runner) s.Box(Darkened(Ramp.Red, 1, dim), s0 + 9, b - 9, v0 - 1.1, v0 + run2, top - 1, top + 0.35);
                }
                // the dark at the head of the flight, where it goes on into the floor above
                double head = land + HomeInterior.SecondSteps * rise2;
                s.Box(RMat.Fix(0x1A1622), s0, b, deep - 0.8, deep + 0.4, head, high);
                // the handrail on the left wall, with its brackets
                RMat rail = RMat.Of(k.Rail, k.RailBias);
                s.Hull(rail, a + 0.5, from - 1, 13, a + 2.4, from - 1, 13, a + 0.5, from - 1, 14.8, a + 2.4, from - 1, 14.8,
                              a + 0.5, to, land + 13, a + 2.4, to, land + 13, a + 0.5, to, land + 14.8, a + 2.4, to, land + 14.8);
                for (int n = 1; n < 4; n++)
                {
                    double t = n / 4.0, v = from + t * (to - from), z = 13 + t * land;
                    s.Box(RMat.Of(Ramp.Dark, 2), a, a + 1.4, v - 0.7, v + 0.7, z - 2.2, z);
                }
            }
            else
            {
                // the top floor: a ladder to the hatch of the roof on the left wall, and the door of the roof at the back
                RMat iron = RMat.Of(Ramp.Steel, -1);
                foreach (double v in new[] { 30.0, 40.0 }) s.Box(iron, a, a + 2.4, v, v + 1.4, 0, high - 6);
                for (double z = 6; z < high - 8; z += 6) s.Box(RMat.Of(Ramp.Steel, 1), a + 0.4, a + 2.2, 31.4, 40, z, z + 1.2);
                s.Box(RMat.Of(Ramp.Yellow, -1), a, a + 1.2, 27, 45, high - 8, high - 2);
                s.Box(RMat.Of(Ramp.Dark, 2), a + 0.2, a + 1.4, 29, 43, high - 7, high - 3);
                double d0 = a + 12, d1 = a + 32;
                s.Box(RMat.Of(k.Trim, -1), d0 - 2, d1 + 2, deep - 1, deep + 1, 0, 36);
                s.Box(RMat.Of(Ramp.Steel, 0), d0, d1, deep - 1.6, deep, 0, 34);
                s.Box(RMat.Of(Ramp.Steel, 1), d0 + 2.5, d1 - 2.5, deep - 2.2, deep - 1, 4, 15);
                s.Box(RMat.Of(Ramp.Glass, 1), d0 + 5, d1 - 5, deep - 2.2, deep - 1, 21, 30);
                s.Box(RMat.Of(Ramp.Dark, 1), d1 - 5, d1 - 2, deep - 3, deep - 1.6, 17, 18.6);
            }

            // the window of the stair, high over the half landing (over the door of the roof on the top floor)
            {
                double u0 = a + 7, u1 = a + 29, z0 = up ? land + 12 : 40, z1 = up ? land + 31 : 58;
                bool night = roomLight == "n";
                s.Box(RMat.Of(Ramp.White, 0), u0 - 2, u1 + 2, deep - 1, deep + 1, z0 - 2, z1 + 2);
                s.Box(RMat.Lamp(night ? 0x2A3560 : 0x9ED2F2), u0, u1, deep - 1.6, deep, z0, z1);
                s.Box(RMat.Lamp(night ? 0x222B50 : 0xC4E6FA), u0, u1, deep - 1.7, deep, z0 + (z1 - z0) * 0.55, z1);
                if (night) { s.Dot(0xF4F0D8, u0 + 5, deep - 2, z1 - 4); s.Dot(0xF4F0D8, u1 - 6, deep - 2, z1 - 9); s.Dot(0xD8D4B8, u0 + 13, deep - 2, z0 + 5); }
                else { s.Box(RMat.Lamp(0x7CB86A), u0, u1, deep - 1.8, deep, z0, z0 + 4); s.Box(RMat.Lamp(0x5E9A55), u0 + 3, u0 + 9, deep - 1.9, deep, z0 + 3, z0 + 6); }
                s.Box(RMat.Of(Ramp.White, 1), (u0 + u1) / 2 - 0.7, (u0 + u1) / 2 + 0.7, deep - 2.4, deep, z0, z1);
                s.Box(RMat.Of(Ramp.White, 1), u0, u1, deep - 2.4, deep, (z0 + z1) / 2 - 0.7, (z0 + z1) / 2 + 0.7);
                s.Box(RMat.Of(k.Trim, 0), u0 - 3, u1 + 3, deep - 3.5, deep, z0 - 3.4, z0 - 2);
            }

            // a lamp on the left wall, over the half landing
            s.Box(RMat.Of(Ramp.Yellow, -1), a, a + 1.2, deep - 11, deep - 7, 52, 58);                      // its plate on the wall
            s.Box(RMat.Of(Ramp.Yellow, 0), a + 1, a + 4, deep - 10, deep - 8, 54, 55.5);                   // the arm
            s.Box(RMat.Lamp(roomLight == "n" ? 0xFFE9A8 : 0xF2EBD4), a + 2, a + 6, deep - 12, deep - 6, 55.5, 60);
            s.Box(RMat.Of(Ramp.Yellow, -1), a + 2, a + 6, deep - 12, deep - 6, 60, 61);                    // its cap

            if (!down && up)
            {
                // under the half landing on the ground floor: the door of the cellar and things put by
                double d0 = a + wide + 8, d1 = d0 + 18;
                s.Box(RMat.Of(k.Trim, -1), d0 - 1.6, d1 + 1.6, deep - 1, deep + 1, 0, 22.5);
                s.Box(RMat.Of(Ramp.Wood, -1), d0, d1, deep - 1.6, deep, 0, 21);
                for (double u = d0 + 4.5; u < d1 - 1; u += 4.5) s.Box(RMat.Of(Ramp.Wood, -2), u, u + 1, deep - 2.2, deep - 1, 1, 20);
                s.Box(RMat.Of(Ramp.Yellow, 1), d1 - 3.4, d1 - 1.8, deep - 3, deep - 1.6, 10, 11.6);
                // two cardboard boxes
                s.Box(RMat.Of(Ramp.Sand, -1), wb - 14, wb - 2, deep - 20, deep - 9, 0, 8);
                s.Box(RMat.Of(Ramp.Wood, 1), wb - 9, wb - 7, deep - 20.3, deep - 9, 7.6, 8.3);
                s.Box(RMat.Of(Ramp.Sand), wb - 12, wb - 4, deep - 18, deep - 11, 8, 13);
            }
            return s.Render(true);
        }

        // a floor tile of the recess with the hole of the well cut out of it
        static void StairTileAround(RayScene s, RMat m, double u0, double u1, double v0, double v1, double wa, double wb, double wf, double wt)
        {
            if (u1 <= wa || u0 >= wb || v1 <= wf || v0 >= wt) { s.Box(m, u0, u1, v0, v1, -2, 0); return; }
            if (u0 < wa) s.Box(m, u0, wa, v0, v1, -2, 0);
            if (u1 > wb) s.Box(m, wb, u1, v0, v1, -2, 0);
            if (v0 < wf) s.Box(m, Math.Max(u0, wa), Math.Min(u1, wb), v0, wf, -2, 0);
            if (v1 > wt) s.Box(m, Math.Max(u0, wa), Math.Min(u1, wb), wt, v1, -2, 0);
        }

        // puts the recess into the picture of the room, cut at the line of the floor so that the well does not show through the floor of the hall
        static void DrawStairWell(Iso g, Interior r, EntranceLook k)
        {
            double a = HomeInterior.StairA - 0.2, b = HomeInterior.StairB + 0.22, deep = -HomeInterior.StairDepth - 0.24, high = HomeInterior.StairWallH + 4;
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddPolygon(new[] { g.Pt(a, 0, 0), g.Pt(a, 0, high), g.Pt(a, deep, high), g.Pt(b, deep, high), g.Pt(b, deep, 0), g.Pt(b, 0, 0) });
                GraphicsState keep = g.P.G.Save();
                g.P.G.SetClip(path, CombineMode.Intersect);
                Sprite s = MakeStairWell(r, k);
                g.P.G.DrawImageUnscaled(s.Bmp, g.Ox - s.Ax, g.Oy - s.Ay);
                s.Free();
                g.P.G.Restore(keep);
            }
        }

        // ---------- the banisters (things of the room: somebody on the stair is behind them) ----------

        // a bar between two points, as thick as given
        static void SlopedBar(RayScene s, RMat m, double u0, double u1, double va, double za, double vb, double zb, double thick)
        {
            s.Hull(m, u0, va, za, u1, va, za, u0, va, za + thick, u1, va, za + thick, u0, vb, zb, u1, vb, zb, u0, vb, zb + thick, u1, vb, zb + thick);
        }

        // the banister between the first flight and the well. Style 0 or 1: along the flight; 2: a level rail (top floor)
        static Sprite MakeStairBanister(Interior r, RoomThing t, EntranceLook k)
        {
            RayScene s = new RayScene(); s.LaterWins = true;
            double len = (t.J1 - t.J0) * 24;
            RMat post = RMat.Of(k.Metal, k.MetalBias), rail = RMat.Of(k.Rail, k.RailBias);
            if (t.Style == 2)
            {
                for (double v = 2; v < len - 2; v += 6) s.Box(post, 0.6, 1.9, v, v + 1.3, 0, 13);
                s.Box(rail, 0, 2.6, 0, len, 13, 15);
                s.Box(post, 0.2, 2.4, len - 3, len, 0, 17);
                s.Sphere(RMat.Of(k.Knob, 1), 1.3, len - 1.5, 18, 1.9);
                return s.Render(true);
            }
            // local v runs towards the hall: the foot of the flight is at v = len, the head at v = 0
            double j0 = t.J0, from = HomeInterior.FlightFrom, to = HomeInterior.FlightTo, run = (to - from) / HomeInterior.FlightSteps;
            Func<double, double> stepAt = delegate(double v)
            {
                double d = -(j0 + v / 24);
                int n = (int)Math.Floor((d - from) / run);
                return Math.Max(0, Math.Min(HomeInterior.FlightSteps, n + 1)) * StairRise;
            };
            Func<double, double> line = delegate(double v) { double d = -(j0 + v / 24); return (d - from) / (to - from) * HomeInterior.LandingZ + 14; };
            for (double v = 3; v < len - 5; v += 6)
            {
                double z0 = stepAt(v), z1 = line(v) + 0.5;
                if (k.Glassy) { if (((int)(v / 6)) % 3 == 0) s.Box(post, 0.5, 2.1, v, v + 1.6, z0, z1); continue; }
                s.Box(post, 0.7, 1.9, v, v + 1.2, z0, z1);
                if (k.Ornate && z1 - z0 > 7) s.Box(RMat.Of(k.Metal, 1), 0.4, 2.2, v - 0.5, v + 1.7, z0 + (z1 - z0) * 0.45, z0 + (z1 - z0) * 0.45 + 1.6);
            }
            if (k.Glassy) { SlopedBar(s, RMat.Of(Ramp.Glass, 1), 0.9, 1.7, 0, line(0) - 7, len - 2, line(len - 2) - 7, 1); SlopedBar(s, RMat.Of(Ramp.Glass, 2), 0.9, 1.7, 0, line(0) - 4, len - 2, line(len - 2) - 4, 1); }
            SlopedBar(s, rail, 0, 2.6, 0, line(0), len - 2, line(len - 2), 1.9);
            // the newel posts at the foot and the head, with their caps
            s.Box(post, 0, 2.6, len - 3, len, 0, line(len - 2) + 4);
            s.Sphere(RMat.Of(k.Knob, 1), 1.3, len - 1.5, line(len - 2) + 5.4, 2);
            s.Box(post, 0, 2.6, 0, 2.6, stepAt(1), line(0) + 4);
            return s.Render(true);
        }

        // the banister on the left side of the second flight: it climbs away with the steps
        static Sprite MakeSecondRail(Interior r, RoomThing t, EntranceLook k)
        {
            RayScene s = new RayScene(); s.LaterWins = true;
            double len = (t.J1 - t.J0) * 24, land = HomeInterior.LandingZ, run = HomeInterior.SecondRun * 24, rise = HomeInterior.SecondRise;
            RMat post = RMat.Of(k.Metal, k.MetalBias), rail = RMat.Of(k.Rail, k.RailBias);
            // local v runs towards the hall: the foot of the flight is at v = len, its head near v = 0
            Func<double, double> line = delegate(double v) { return land + rise * ((len - v) / run + 0.5) + 13; };
            for (int n = 0; n < HomeInterior.SecondSteps; n++)
            {
                double v = len - n * run - run / 2 - 0.7;
                if (v < 0.5 || (k.Glassy && n % 2 == 1)) continue;
                s.Box(post, 0.4, 1.8, v, v + 1.4, land + (n + 1) * rise, line(v) + 0.5);
            }
            SlopedBar(s, rail, 0, 2.4, 1, line(1), len - 1, line(len - 1), 2.2);
            s.Box(post, 0, 2.6, len - 3, len, land, line(len - 1) + 4);                                                        // the post at its foot
            s.Sphere(RMat.Of(k.Knob, 1), 1.3, len - 1.5, line(len - 1) + 5.4, 1.9);
            return s.Render(true);
        }

        // ---------- the lift ----------

        // the frame of the lift, standing a little out of the wall; the doors and the car are drawn every picture under it
        static Sprite MakeLiftFrame(Interior r, RoomThing t, EntranceLook k)
        {
            RayScene s = new RayScene(); s.LaterWins = true;
            double w = (t.I1 - t.I0) * 24, h = HomeInterior.LiftDoorH;
            RMat frame = RMat.Of(k.LiftFrame, k.LiftBias), light = RMat.Of(k.LiftFrame, k.LiftBias + 1), dark = RMat.Of(Ramp.Dark, 2);
            s.Box(frame, 0, 2.6, 0, 1.8, 0, h + 3);
            s.Box(frame, w - 2.6, w, 0, 1.8, 0, h + 3);
            s.Box(frame, 0, w, 0, 1.8, h, h + 4);
            s.Box(light, 0.4, 1.4, 1.2, 2.2, 0, h + 3);
            s.Box(light, 0, w, 1.2, 2.4, h + 3, h + 4.4);
            s.Box(dark, 2.6, 3.2, 0, 1.4, 0, h);
            s.Box(dark, w - 3.2, w - 2.6, 0, 1.4, 0, h);
            s.Box(RMat.Of(Ramp.Steel, 1), 2.6, w - 2.6, 0.2, 2.4, 0, 0.9);
            return s.Render(true);
        }

        // the car and the doors seen through the frame, in every picture
        static void LiftLive(Px p, Iso g, InteriorLife life, EntranceLook k, AnimFrame f)
        {
            EntranceLife e = life as EntranceLife;
            double open = e != null ? e.LiftOpen : 0;
            double a = HomeInterior.LiftA + 0.11, b = HomeInterior.LiftB - 0.11, h = HomeInterior.LiftDoorH, deep = -0.85;
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddPolygon(new[] { g.Pt(a, 0, h), g.Pt(b, 0, h), g.Pt(b, 0, 0), g.Pt(a, 0, 0) });
                GraphicsState keep = p.G.Save();
                p.G.SetClip(path, CombineMode.Intersect);
                if (open > 0.001)
                {
                    // the car: floor, left side, back with a mirror and a rail, light from above
                    g.Poly(C(Ramp.Slate, 1), g.Pt(a, 0, 0), g.Pt(b, 0, 0), g.Pt(b, deep, 0), g.Pt(a, deep, 0));
                    g.Poly(C(Ramp.Slate, 2), g.Pt(a + 0.12, -0.1, 0), g.Pt(b - 0.1, -0.1, 0), g.Pt(b - 0.1, deep + 0.12, 0), g.Pt(a + 0.12, deep + 0.12, 0));
                    g.Poly(C(k.Cabin, 1), g.Pt(a, 0, 0), g.Pt(a, 0, h + 12), g.Pt(a, deep, h + 12), g.Pt(a, deep, 0));
                    g.Poly(C(k.Cabin, 2), g.Pt(a, deep, h + 12), g.Pt(b, deep, h + 12), g.Pt(b, deep, 0), g.Pt(a, deep, 0));
                    g.Poly(C(Ramp.Glass, 2), g.Pt(a + 0.1, deep, h - 3), g.Pt(b - 0.28, deep, h - 3), g.Pt(b - 0.28, deep, 14), g.Pt(a + 0.1, deep, 14));
                    g.Poly(C(Ramp.Glass, 3), g.Pt(a + 0.2, deep, h - 5), g.Pt(a + 0.36, deep, h - 5), g.Pt(a + 0.22, deep, 17), g.Pt(a + 0.14, deep, 17));
                    Point r0 = g.Pt(a, deep, 12), r1 = g.Pt(b, deep, 12), r2 = g.Pt(a, -0.1, 12);
                    g.Line(r0.X, r0.Y, r1.X, r1.Y, C(Ramp.Steel, 3), 1); g.Line(r0.X, r0.Y, r2.X, r2.Y, C(Ramp.Steel, 2), 1);
                    // the buttons of the car
                    g.Poly(C(Ramp.Steel, 3), g.Pt(b - 0.22, deep, 24), g.Pt(b - 0.04, deep, 24), g.Pt(b - 0.04, deep, 8), g.Pt(b - 0.22, deep, 8));
                    for (int n = 0; n < 4; n++) { Point q = g.Pt(b - 0.13, deep, 11 + n * 3.4); p.R(q.X, q.Y, 2, 2, n == 2 ? Pal.WarmLightDeep : C(Ramp.Dark, 3)); }
                    Glaze(p.G, 0xFFF2C0, 60, g.Pt(a, deep, h + 12), g.Pt(b, deep, h + 12), g.Pt(b, deep, h - 4), g.Pt(a, deep, h - 4));
                }
                // the two leaves slide apart
                double half = (b - a) / 2, gap = half * open;
                foreach (int leaf in new[] { 0, 1 })
                {
                    double from = leaf == 0 ? a : a + half + gap, to = leaf == 0 ? a + half - gap : b;
                    if (to - from < 0.02) continue;
                    g.Poly(C(k.LiftDoor, 2), g.Pt(from, -0.06, h), g.Pt(to, -0.06, h), g.Pt(to, -0.06, 0), g.Pt(from, -0.06, 0));
                    double edge = leaf == 0 ? to : from, far = leaf == 0 ? from : to, in_ = leaf == 0 ? -1 : 1;
                    Action<double, double, int> upright = delegate(double s, double top, int rgb) { Point x0 = g.Pt(s, -0.06, top), x1 = g.Pt(s, -0.06, 1); g.Line(x0.X, x0.Y, x1.X, x1.Y, rgb, 1); };
                    if (to - from > 0.2)
                    {
                        upright(far - in_ * 0.12, h - 3, C(k.LiftDoor, 3));
                        upright(far - in_ * 0.16, h - 3, C(k.LiftDoor, 1));
                        for (double z = 8; z < h - 4; z += 9) { Point x0 = g.Pt(from + 0.08, -0.06, z), x1 = g.Pt(to - 0.08, -0.06, z); g.Line(x0.X, x0.Y, x1.X, x1.Y, C(k.LiftDoor, 1), 1); }
                    }
                    upright(edge, h, C(Ramp.Dark, 3));
                    Point t0 = g.Pt(from, -0.06, 3), t1 = g.Pt(to, -0.06, 3);
                    g.Line(t0.X, t0.Y, t1.X, t1.Y, C(k.LiftDoor, 1), 1);
                }
                p.G.Restore(keep);
            }

            // above the doors: which floor the car is at, and which way it goes
            int going = 0, floor = e != null ? e.LiftShows(out going) : HomeInterior.EntranceFloorOf(life.Room.Variant);
            double mid = (HomeInterior.LiftA + HomeInterior.LiftB) / 2;
            WallThing sign = new WallThing(); sign.North = true; sign.A = mid - 0.42; sign.B = mid + 0.42; sign.Z0 = HomeInterior.LiftDoorH + 5; sign.Z1 = HomeInterior.LiftDoorH + 13;
            WallPatch(g, sign, sign.A - 0.04, sign.B + 0.04, sign.Z0 - 0.5, sign.Z1 + 0.5, C(k.LiftFrame, 1));
            WallPatch(g, sign, sign.A, sign.B, sign.Z0, sign.Z1, 0x14161E);
            string text = floor == 0 ? Loc.T("GF") : floor.ToString();
            OnWall(g, sign, text, 3, 1, 0xFF9A3C, 1);
            Point arrow = g.Pt(sign.B - 0.2, 0, sign.Z0 + 4);
            int lit = open > 0.9 ? 0x5CFFA0 : (going != 0 ? 0xFFB040 : 0x4A4030);
            int dir = going != 0 ? going : (floor == 0 ? 1 : -1);
            p.R(arrow.X - 1, arrow.Y - (dir > 0 ? 3 : -1), 1, 1, lit); p.R(arrow.X - 2, arrow.Y - (dir > 0 ? 2 : 0), 3, 1, lit); p.R(arrow.X - 3, arrow.Y - 1, 5, 1, lit);

            // the buttons beside the doors light up while the lift is wanted
            bool wanted = e != null && (open > 0 || e.People.Exists(delegate(RoomPerson q) { return q.State == "wait-lift"; }));
            foreach (WallThing w in life.Room.Walls)
            {
                if (w.Kind != HomeThing.CallPanel) continue;
                double c = (w.A + w.B) / 2;
                WallPatch(g, w, c - 0.04, c + 0.045, w.Z0 + 6, w.Z0 + 8.5, wanted ? 0xFFB040 : C(Ramp.Dark, 3));
            }
        }
    }
}
