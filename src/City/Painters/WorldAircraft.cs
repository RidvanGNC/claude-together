// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The aircraft: a jet and a propeller aircraft drawn as solids for every heading in sixteenths of a turn, their shadows, their lights.
    static partial class WorldArt
    {
        const int AirHeadings = 16;
        static readonly Ramp[] AirlineRamp = { Ramp.Red, Ramp.Blue, Ramp.Green, Ramp.Orange, Ramp.Yellow };

        /// <summary>The model's own numbers (u forward, v to the right, z up) turned by the pitch (nose up) and the heading to the world (i, j, z).</summary>
        static Func<double, double, double, double[]> AirXf(double heading, double pitch)
        {
            double ch = Math.Cos(heading), sh = Math.Sin(heading), cp = Math.Cos(pitch), sp = Math.Sin(pitch);
            return delegate(double u, double v, double z)
            {
                double zz = z - 9, u2 = u * cp - zz * sp, z2 = zz * cp + u * sp + 9;
                return new[] { u2 * ch - v * sh, u2 * sh + v * ch, z2 };
            };
        }

        static void Jet(RayScene s, int airline, bool gear)
        {
            RMat white = RMat.Of(Ramp.White), tail = RMat.Of(AirlineRamp[airline % AirlineRamp.Length]), wing = RMat.Of(Ramp.Steel, 1), dark = RMat.Of(Ramp.Dark, 1), engine = RMat.Of(Ramp.Steel);
            s.Frustum(white, 'u', 0, 9, -30, 62, 5, 5, 10);                    // the fuselage
            s.Frustum(white, 'u', 0, 9, 32, 10, 5, 2.2, 10);                     // the nose
            s.Frustum(white, 'u', 0, 9, -42, 12, 1.4, 5, 10);                    // the tail cone
            s.Box(dark, 33.5, 37, -3.2, 3.2, 10.5, 12.2);                        // the cockpit windows
            foreach (int side in new[] { -1, 1 }) s.Box(tail, -26, 26, side > 0 ? 4.4 : -5.15, side > 0 ? 5.15 : -4.4, 7.4, 8.8);      // a stripe of the airline's colour along both sides
            for (int side = -1; side <= 1; side += 2)
            {
                s.Hull(wing, 8, side * 4.5, 8, -4, side * 4.5, 8, -9, side * 39, 9, -15, side * 39, 9, 8, side * 4.5, 9.4, -4, side * 4.5, 9.4, -9, side * 39, 10.2, -15, side * 39, 10.2);
                s.Hull(tail, -35, side * 2, 12, -42, side * 2, 12, -45, side * 12, 12.6, -41, side * 12, 12.6, -35, side * 2, 13.4, -42, side * 2, 13.4, -45, side * 12, 13.8, -41, side * 12, 13.8);
                s.Frustum(engine, 'u', side * 15, 6, -2, 9, 3, 3.2, 8);          // the engines under the wings
                s.Frustum(dark, 'u', side * 15, 6, 7, 1.2, 3.0, 2.2, 8);
            }
            s.Hull(tail, -34, -0.6, 13, -42, -0.6, 13, -45, -0.6, 30, -40, -0.6, 30, -34, 0.6, 13, -42, 0.6, 13, -45, 0.6, 30, -40, 0.6, 30);     // the fin
            if (gear)
            {
                s.Box(dark, 25, 27, -0.6, 0.6, 0, 5); s.Box(dark, 24, 28, -2.2, 2.2, 0, 2.2);
                foreach (int side in new[] { -1, 1 }) { s.Box(dark, -4, -1, side * 6 - 0.6, side * 6 + 0.6, 0, 6); s.Box(dark, -5, 0, side * 6 - 2.4, side * 6 + 2.4, 0, 2.6); }
            }
        }

        static void PropPlane(RayScene s, int airline, bool gear)
        {
            RMat white = RMat.Of(Ramp.White), tail = RMat.Of(AirlineRamp[airline % AirlineRamp.Length]), wing = RMat.Of(Ramp.Steel, 1), dark = RMat.Of(Ramp.Dark, 1);
            s.Frustum(white, 'u', 0, 9, -24, 46, 4.2, 4.2, 10);
            s.Frustum(white, 'u', 0, 9, 22, 8, 4.2, 2.2, 10);
            s.Frustum(white, 'u', 0, 9, -34, 10, 1.2, 4.2, 10);
            s.Box(dark, 24, 27, -2.8, 2.8, 10, 11.6);
            s.Box(wing, -3, 7, -34, 34, 13.2, 14.8);                              // the high straight wing
            s.Box(tail, -3, 7, -34, -33.2, 13.2, 14.8); s.Box(tail, -3, 7, 33.2, 34, 13.2, 14.8);
            for (int side = -1; side <= 1; side += 2)
            {
                s.Frustum(RMat.Of(Ramp.Steel), 'u', side * 12, 10.5, 2, 12, 2.6, 2.4, 8);             // the engines on the wing
                s.Frustum(RMat.Of(Ramp.Dark, 2), 'u', side * 12, 10.5, 14, 0.8, 6.6, 6.6, 10);        // the propeller discs
            }
            s.Box(tail, -29, -21, -0.5, 0.5, 13, 24);                                                     // the fin
            s.Box(wing, -32, -26, -9, 9, 22.6, 23.8);                                                      // the tailplane on top of it
            if (gear)
            {
                s.Box(dark, 18, 20, -0.5, 0.5, 0, 5.5); s.Box(dark, 17, 21, -2, 2, 0, 2);
                foreach (int side in new[] { -1, 1 }) { s.Box(dark, 0, 3, side * 8 - 0.6, side * 8 + 0.6, 0, 8); s.Box(dark, -1, 4, side * 8 - 2.2, side * 8 + 2.2, 0, 2.4); }
            }
        }

        /// <summary>An aircraft picture: a kind, the colours of an airline, a heading (sixteenths of a turn), a pitch (0 level, 1 a little nose up, 2 climbing), wheels down or not, and whether its own soft shadow under it is part of the picture (on the ground).</summary>
        static Sprite MakeAircraft(int kind, int airline, int hq, int pq, bool gear, bool shadow)
        {
            RayScene s = new RayScene();
            double heading = hq * 2 * Math.PI / AirHeadings, pitch = pq == 0 ? 0 : (pq == 1 ? 0.07 : 0.17);
            s.Xf = AirXf(heading, pitch);
            if (shadow) { s.Shadow(0, 0, kind == 0 ? 40 : 32, 5); s.Shadow(kind == 0 ? -3 : 2, 0, kind == 0 ? 8 : 6, kind == 0 ? 36 : 31); }
            if (kind == 0) Jet(s, airline, gear); else PropPlane(s, airline, gear);
            return s.Render(true);
        }

        /// <summary>The shadow of an aircraft in the air on the ground: a fuselage and a wing, flat and soft.</summary>
        static Sprite MakeAircraftShadow(int kind, int hq)
        {
            RayScene s = new RayScene();
            s.Xf = AirXf(hq * 2 * Math.PI / AirHeadings, 0);
            s.Shadow(0, 0, kind == 0 ? 40 : 32, 5); s.Shadow(kind == 0 ? -3 : 2, 0, kind == 0 ? 8 : 6, kind == 0 ? 36 : 31);
            return s.Render(false);
        }

        static AssetDef[] aircraftAssets = new AssetDef[2]; static int aircraftAssetsVersion = -1;

        static AssetDef AircraftAsset(int kind)
        {
            AssetRegistry reg = AssetRegistry.Current;
            if (aircraftAssetsVersion != reg.Version) { aircraftAssets[0] = reg.ByLegacy("aircraft", 0); aircraftAssets[1] = reg.ByLegacy("aircraft", 1); aircraftAssetsVersion = reg.Version; }
            return aircraftAssets[kind == 0 ? 0 : 1];
        }

        /// <summary>The aircraft of the airport and of the sky: every one is a thing of the world layer whose box starts at its height (the sorter puts it in front of what lies below), with its shadow on the ground and its lights at night.</summary>
        static void AddAircraft(List<Item> items, Iso g, AnimFrame f)
        {
            double t = f.Hour * 3600.0;
            foreach (AircraftState a in AirTraffic.At(t))
            {
                int sx = g.X(a.I, a.J), sy = g.Y(a.I, a.J, 0), zpx = (int)Math.Round(a.Z);
                if (!OnScreen(sx - 90, sy - zpx - 70, 180, 140 + zpx)) continue;
                int hq = ((int)Math.Round(a.Heading / (2 * Math.PI / AirHeadings)) % AirHeadings + AirHeadings) % AirHeadings;
                int pq = a.Pitch > 0.12 ? 2 : (a.Pitch > 0.03 ? 1 : 0);
                bool gear = a.Z < 60 && a.Phase != AirPhase.Climb || a.OnGround, airborne = a.Z > 0.5;
                int kind = a.Kind, airline = a.Airline;
                string key = "ac" + kind + "_" + airline + "_" + hq + "_" + pq + (gear ? "g" : "") + (airborne ? "a" : "");
                Sprite sp = GetSprite(key, delegate { return MakeAircraft(kind, airline, hq, pq, gear, !airborne); }, true);
                if (sp == null) continue;
                double hl = (kind == 0 ? AirTraffic.Length : 2.8) / 2, hw = (kind == 0 ? AirTraffic.Span : 2.7) / 2, c = Math.Abs(Math.Cos(a.Heading)), sn = Math.Abs(Math.Sin(a.Heading));
                double ci = c * hl + sn * hw, cj = sn * hl + c * hw;
                int x0 = sx - sp.Ax, y0 = sy - zpx - sp.Ay;
                items.Add(Mk(ItemKind.Aircraft, new Box3(a.I - ci, a.I + ci, a.J - cj, a.J + cj, a.Z, a.Z + 16), x0, y0, x0 + sp.Bmp.Width, y0 + sp.Bmp.Height, delegate(Px p) { p.G.DrawImageUnscaled(sp.Bmp, x0, y0); }));
                if (airborne && a.I > CityMap.IMin - 6 && a.I < CityMap.IMax + 6 && a.J > CityMap.JMin - 6 && a.J < CityMap.JMax + 6)
                {
                    // the shadow on the ground, a little to the side of the aircraft, fainter the higher it is
                    double so = a.Z * 0.5 / Iso.HW;
                    int shx = g.X(a.I + so, a.J + so), shy = g.Y(a.I + so, a.J + so, 0);
                    Sprite ss = GetSprite("acs" + kind + "_" + hq, delegate { return MakeAircraftShadow(kind, hq); }, true);
                    if (ss != null)
                    {
                        int alpha = (int)Math.Max(16, 90 - a.Z * 0.3);
                        int sx0 = shx - ss.Ax, sy0 = shy - ss.Ay;
                        items.Add(Mk(ItemKind.AircraftShadow, Box3.Around(a.I + so, a.J + so, 0.3, 0.3, 0, 1), sx0, sy0, sx0 + ss.Bmp.Width, sy0 + ss.Bmp.Height, delegate(Px p)
                        {
                            using (System.Drawing.Imaging.ImageAttributes ia = new System.Drawing.Imaging.ImageAttributes())
                            {
                                System.Drawing.Imaging.ColorMatrix cm = new System.Drawing.Imaging.ColorMatrix(); cm.Matrix33 = alpha / 255f;
                                ia.SetColorMatrix(cm);
                                p.G.DrawImage(ss.Bmp, new Rectangle(sx0, sy0, ss.Bmp.Width, ss.Bmp.Height), 0, 0, ss.Bmp.Width, ss.Bmp.Height, GraphicsUnit.Pixel, ia);
                            }
                        }));
                    }
                }
                AssetDef asset = AircraftAsset(kind);
                if (asset != null && asset.Lights.Count > 0 && Pal.Night)
                {
                    List<AssetLight> lights = asset.Lights; double hd = a.Heading; int ly = sy - zpx; long ms = f.Ms; int seed = a.Flight * 7 + kind;
                    items.Add(Mk(ItemKind.Glow, new Box3(a.I - ci, a.I + ci, a.J - cj, a.J + cj, a.Z, a.Z + 16), sx - 140, ly - 100, sx + 140, ly + 60, delegate(Px p) { DrawLightsAt(p, lights, sx, ly, hd, ms, seed); }));
                }
            }
        }

        /// <summary>The lights of a thing turned by any angle (an aircraft): the places of the sources turn with it, the cones point the nearest of the four ways.</summary>
        static void DrawLightsAt(Px p, List<AssetLight> lights, int ox, int oy, double heading, long ms, int seed)
        {
            double ch = Math.Cos(heading), sh = Math.Sin(heading);
            int turns = (int)Math.Round(heading / (Math.PI / 2));
            for (int k = 0; k < lights.Count; k++)
            {
                AssetLight l = lights[k];
                if (!LightMath.On(l.When, Pal.Level, false)) continue;
                double wi = l.SourceI * ch - l.SourceJ * sh, wj = l.SourceI * sh + l.SourceJ * ch, dx, dy;
                LightMath.GroundToScreen(wi, wj, out dx, out dy);
                double mult = LightMath.Flicker(l.Flicker, ms, seed + k);
                DrawLightAt(p, l, ox + (int)Math.Round(dx), oy + (int)Math.Round(dy - l.SourceZ), LightMath.Turn(l.Dir, turns), -1, mult);
            }
        }
    }
}
