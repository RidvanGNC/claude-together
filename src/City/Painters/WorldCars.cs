// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    /// <summary>
    /// The cars of the city. Each model is built from a few solids (a body with a sloping bonnet and boot, a glass cabin held by pillars, bumpers, lamps,
    /// door seams, mirrors and four round wheels that sit in their arches), turned to the four ways a car can drive, and drawn once as a sprite. The
    /// sprite is put on the picture at a whole pixel, so a moving car moves as one piece and nothing in it shivers. Only the lights that change
    /// (brake lights, the police bar) make another sprite, and what shines at night is added on top.
    /// </summary>
    static partial class WorldArt
    {
        static readonly Ramp[] CarRamps = { Ramp.Red, Ramp.Blue, Ramp.Yellow, Ramp.Green, Ramp.White, Ramp.Steel, Ramp.Orange, Ramp.Dark };

        static bool carDark;                                                // while the sprite of a parked car is made: none of its lamps shines
        static bool barDark;                                                // while the lamp bar of a police car or an ambulance that is not on duty is made

        /// <summary>A lamp of a car: it shines, but on a parked car it is only a dull piece of coloured glass (shaded by the time of day like the paint).</summary>
        static RMat CarLamp(int rgb) { return carDark ? RMat.Fix((rgb >> 1) & 0x7F7F7F) : RMat.Lamp(rgb); }

        /// <summary>One lamp of the bar on the roof of a police car or an ambulance.</summary>
        static RMat BarLamp(bool lit, int light, int dull) { return lit && !barDark && !carDark ? RMat.Lamp(light) : RMat.Fix(dull); }

        static string CarKey(int kind, int style, int axis, int dir, bool brake, bool flash)
        {
            return "v" + kind + "_" + style + "_" + axis + "_" + dir + (brake ? "b" : "") + (flash ? "f" : "");
        }

        public static readonly double[] CarLen = AssetLights.CarLen;

        /// <summary>How many looks a kind has: the cars made like saloons also come with a dark or a white roof; the taxi, the police car and the ambulance have one.</summary>
        public static int StylesFor(int kind) { return (kind == 3 || kind == 4 || kind == 11) ? 1 : ((kind == 0 || kind == 1 || kind == 7 || kind == 8 || kind == 9 || kind == 10) ? 24 : 8); }

        static Ramp PaintOf(int kind, int style)
        {
            if (kind == 3) return Ramp.Yellow;
            if (kind == 4 || kind == 11) return Ramp.White;
            if (kind == 5) return new[] { Ramp.Orange, Ramp.Blue, Ramp.Red, Ramp.Green }[style % 4];
            return CarRamps[style % 8];
        }

        /// <summary>Where a point of the car (u forward, v across, z up) lies on the picture, relative to the middle of the car on the ground.</summary>
        static void CarPoint(int axis, int dir, double u, double v, double z, out int dx, out int dy)
        {
            double di = axis == 0 ? dir * u : v, dj = axis == 0 ? v : dir * u;
            dx = (int)Math.Round(di - dj); dy = (int)Math.Round((di + dj) * 0.5 - z);
        }

        // ---------- parts that every car has ----------

        /// <summary>
        /// The wheels: round tyres a little inside the wall of the body, a hub, and behind each a dark wheel well. The body is cut round every wheel
        /// (see <see cref="CarBodyS"/>) so the upper part of the tyre stays under the mudguard and only the lower part shows.
        /// </summary>
        static void CarWheels(RayScene s, double hwB, double rw, params double[] us)
        {
            RMat tyre = RMat.Of(Ramp.Dark, 1), hub = RMat.Of(Ramp.Steel), well = RMat.Of(Ramp.Dark, 0); well.NoOutline = true;
            double azc = rw - 0.9, ra = rw + 0.2;
            foreach (double u in us)
                foreach (int sd in new[] { -1, 1 })
                {
                    double vo = sd * (hwB - 0.35), vi = sd * (hwB - 3.2);
                    s.Frustum(tyre, 'v', u, rw, Math.Min(vo, vi), Math.Abs(vo - vi), rw, rw, 12);
                    s.Frustum(hub, 'v', u, rw, Math.Min(vo - sd * 0.1, vo + sd * 0.25), 0.35, rw * 0.5, rw * 0.5, 8);
                    List<double> f = new List<double>();
                    double vw = sd * (hwB - 2.4);
                    for (int k = 0; k <= 8; k++)
                    {
                        double an = Math.PI * k / 8.0;
                        f.Add(u + ra * Math.Cos(an)); f.Add(vw); f.Add(azc + ra * Math.Sin(an));
                        f.Add(u + ra * Math.Cos(an)); f.Add(vw + sd * 0.35); f.Add(azc + ra * Math.Sin(an));
                    }
                    s.Hull(well, f.ToArray());
                }
        }

        /// <summary>
        /// The body of a car from its side outline (u, z, half width, three numbers per corner), made of thin slices so that a round hole can be left
        /// for each wheel: the arch of the wheel well (centre of the wheel at u in archUs, tyre radius rw).
        /// </summary>
        static void CarBodyS(RayScene s, RMat m, Func<double, double> hw, double rw, double[] archUs, params double[] uzh)
        {
            int n = uzh.Length / 3;
            double azc = rw - 0.9, ra = rw + 0.2, uMin = double.MaxValue, uMax = double.MinValue;
            for (int k = 0; k < n; k++) { uMin = Math.Min(uMin, uzh[k * 3]); uMax = Math.Max(uMax, uzh[k * 3]); }
            for (double ua = uMin; ua < uMax - 0.01; ua += 1.0)
            {
                double ub = Math.Min(uMax, ua + 1.0), um = (ua + ub) / 2;
                double zMin, zMax, zA, zB, dummy;
                if (!ClipOutline(uzh, um, out zMin, out zMax)) continue;
                ClipOutline(uzh, ua + 0.001, out dummy, out zA); ClipOutline(uzh, ub - 0.001, out dummy, out zB);
                foreach (double uc in archUs)
                {
                    double d = ra * ra - (um - uc) * (um - uc);
                    if (d > 0) zMin = Math.Max(zMin, azc + Math.Sqrt(d));
                }
                if (zMax - zMin < 0.6) continue;
                double hb = hw(zMin), ha = hw(zA), hb2 = hw(zB);
                s.Hull(m, ua, -hb, zMin, ub, -hb, zMin, ua, -ha, Math.Max(zA, zMin + 0.2), ub, -hb2, Math.Max(zB, zMin + 0.2),
                          ua, hb, zMin, ub, hb, zMin, ua, ha, Math.Max(zA, zMin + 0.2), ub, hb2, Math.Max(zB, zMin + 0.2));
            }
        }

        static bool ClipOutline(double[] uzh, double u, out double zMin, out double zMax)
        {
            zMin = double.MaxValue; zMax = double.MinValue;
            int n = uzh.Length / 3;
            for (int k = 0; k < n; k++)
            {
                int j = (k + 1) % n;
                double u0 = uzh[k * 3], z0 = uzh[k * 3 + 1], u1 = uzh[j * 3], z1 = uzh[j * 3 + 1];
                if ((u < Math.Min(u0, u1)) || (u > Math.Max(u0, u1)) || Math.Abs(u1 - u0) < 1e-9) continue;
                double z = z0 + (z1 - z0) * (u - u0) / (u1 - u0);
                zMin = Math.Min(zMin, z); zMax = Math.Max(zMax, z);
            }
            return zMax > zMin;
        }

        /// <summary>A thin panel on both sides of a body: from u0 to u1 and z0 to z1, standing proud of the wall (which is hw(z) from the middle).</summary>
        static void CarSide(RayScene s, RMat m, double u0, double u1, double z0, double z1, Func<double, double> hw, double inset, double proud)
        {
            foreach (int sd in new[] { -1, 1 })
                s.Hull(m, u0, sd * (hw(z0) + proud), z0, u1, sd * (hw(z0) + proud), z0, u0, sd * (hw(z1) + proud), z1, u1, sd * (hw(z1) + proud), z1,
                          u0, sd * (hw(z0) - inset), z0, u1, sd * (hw(z0) - inset), z0, u0, sd * (hw(z1) - inset), z1, u1, sd * (hw(z1) - inset), z1);
        }

        /// <summary>A side panel that stops short of the wheel arches: nothing runs across a wheel.</summary>
        static void CarSideSkip(RayScene s, RMat m, double u0, double u1, double z0, double z1, Func<double, double> hw, double inset, double proud, double rw, params double[] archUs)
        {
            double ra = rw + 0.2, top = rw - 0.9 + ra + 0.5;
            List<double[]> segs = new List<double[]>();
            segs.Add(new[] { u0, u1 });
            if (z0 < top)
                foreach (double uc in archUs)
                {
                    List<double[]> next = new List<double[]>();
                    foreach (double[] sg in segs)
                    {
                        double a = uc - ra - 0.5, b = uc + ra + 0.5;
                        if (sg[1] <= a || sg[0] >= b) { next.Add(sg); continue; }
                        if (sg[0] < a) next.Add(new[] { sg[0], a });
                        if (sg[1] > b) next.Add(new[] { b, sg[1] });
                    }
                    segs = next;
                }
            foreach (double[] sg in segs) if (sg[1] - sg[0] > 0.8) CarSide(s, m, sg[0], sg[1], z0, z1, hw, inset, proud);
        }

        /// <summary>A solid made from a side outline (u, z, half width) mirrored to both sides.</summary>
        static void CarBody(RayScene s, RMat m, params double[] uzh)
        {
            double[] f = new double[uzh.Length * 2];
            for (int k = 0; k < uzh.Length / 3; k++)
            {
                f[k * 6] = uzh[k * 3]; f[k * 6 + 1] = -uzh[k * 3 + 2]; f[k * 6 + 2] = uzh[k * 3 + 1];
                f[k * 6 + 3] = uzh[k * 3]; f[k * 6 + 4] = uzh[k * 3 + 2]; f[k * 6 + 5] = uzh[k * 3 + 1];
            }
            s.Hull(m, f);
        }

        static void CarEnds(RayScene s, double hl, double hw, double zHead, double zTail, bool brake, double plateZ) { CarEnds(s, hl, hw, zHead, zTail, brake, plateZ, 3.3); }

        static void CarEnds(RayScene s, double hl, double hw, double zHead, double zTail, bool brake, double plateZ, double bz)
        {
            RMat head = CarLamp(0xFFF1B8), bump = RMat.Of(Ramp.Steel, -1), plate = RMat.Of(Ramp.White), grille = RMat.Of(Ramp.Dark, 1);
            RMat tail = brake ? CarLamp(0xFF4A38) : RMat.Fix(0x9A1F26);
            foreach (int sd in new[] { -1, 1 })
            {
                s.Box(head, hl - 0.4, hl + 0.35, sd * (hw - 4.2), sd * (hw - 1.4), zHead - 1.1, zHead + 1.0);
                s.Box(tail, -hl - 0.35, -hl + 0.4, sd * (hw - 4.6), sd * (hw - 1.1), zTail - 1.0, zTail + 1.2);
            }
            s.Box(grille, hl - 0.1, hl + 0.3, -2.8, 2.8, zHead - 1.4, zHead + 0.6);
            s.Box(bump, hl - 0.9, hl + 0.7, -(hw - 0.5), hw - 0.5, bz, bz + 1.4);
            s.Box(bump, -hl - 0.7, -hl + 0.9, -(hw - 0.5), hw - 0.5, bz, bz + 1.4);
            s.Box(plate, -hl - 0.5, -hl + 0.05, -2.4, 2.4, plateZ, plateZ + 1.5);
        }

        /// <summary>A glass cabin with pillars and a roof: base outline from u0 to u1 at z0, top from t0 to t1 at z1.</summary>
        static void CarCabin(RayScene s, RMat paint, double u0, double u1, double t0, double t1, double z0, double z1, double hw0, double hw1, double pillarRear, bool lightFront)
        {
            RMat glass = RMat.Glassy(0);
            s.Hull(glass, u0, -hw0, z0, u1, -hw0, z0, t0, -hw1, z1, t1, -hw1, z1, u0, hw0, z0, u1, hw0, z0, t0, hw1, z1, t1, hw1, z1);
            double pw = 0.35;
            Action<double, double, double, double> pillar = delegate(double ba, double bb, double ta, double tb)
            {
                foreach (int sd in new[] { -1, 1 })                                  // one pillar on each side (a solid across the car would cover the windscreen)
                    s.Hull(paint, ba, sd * (hw0 - 0.3), z0, bb, sd * (hw0 - 0.3), z0, ta, sd * (hw1 - 0.3), z1, tb, sd * (hw1 - 0.3), z1,
                                  ba, sd * (hw0 + pw), z0, bb, sd * (hw0 + pw), z0, ta, sd * (hw1 + pw), z1, tb, sd * (hw1 + pw), z1);
            };
            pillar(u1 - 1.3, u1 + 0.1, t1 - 1.3, t1 + 0.1);
            pillar(u0 - 0.1, u0 + pillarRear, t0 - 0.1, t0 + pillarRear);
            double bm = (u0 + u1) / 2, tm = (t0 + t1) / 2;
            pillar(bm - 0.5, bm + 0.5, tm - 0.5, tm + 0.5);
            // the roof: a panel that overhangs the glass a little
            s.Hull(paint, t0 - 0.5, -(hw1 + pw), z1 - 0.5, t1 + 0.5, -(hw1 + pw), z1 - 0.5, t0 - 0.5, hw1 + pw, z1 - 0.5, t1 + 0.5, hw1 + pw, z1 - 0.5,
                          t0 - 0.2, -(hw1 + pw), z1 + 0.7, t1 + 0.2, -(hw1 + pw), z1 + 0.7, t0 - 0.2, hw1 + pw, z1 + 0.7, t1 + 0.2, hw1 + pw, z1 + 0.7);
        }

        static void CarMirrorsAndSeams(RayScene s, RMat paint, double uMirror, double zMirror, double hwMirror, double seamFront, double seamMid, double seamRear, double z0, double z1, double hw)
        {
            RMat seam = RMat.Of(Ramp.Dark, 1); seam.NoOutline = true;
            RMat handle = RMat.Of(Ramp.Steel, 1); handle.NoOutline = true;
            foreach (int sd in new[] { -1, 1 })
            {
                s.Box(paint, uMirror - 1.0, uMirror + 0.7, sd > 0 ? hwMirror - 0.4 : -hwMirror - 1.0, sd > 0 ? hwMirror + 1.0 : -hwMirror + 0.4, zMirror, zMirror + 1.6);
                foreach (double us in new[] { seamFront, seamMid, seamRear })
                    s.Box(seam, us - 0.18, us + 0.18, sd > 0 ? hw - 0.1 : -hw - 0.12, sd > 0 ? hw + 0.12 : -hw + 0.1, z0, z1);
                foreach (double uh in new[] { seamMid - 3.0, seamMid + 4.0 })
                    s.Box(handle, uh - 0.9, uh + 0.9, sd > 0 ? hw - 0.1 : -hw - 0.2, sd > 0 ? hw + 0.2 : -hw + 0.1, z1 - 1.6, z1 - 0.9);
            }
        }

        // ---------- the models ----------

        /// <summary>
        /// The cars made like a saloon: the saloon, the hatchback, the taxi, the police car, the coupe (low, with a long windscreen and a sloping back
        /// and a spoiler), the SUV (tall, with rails on the roof), the estate (a long cabin with a steep back) and the mini (short, with round lamps).
        /// <paramref name="roofRamp"/> is the colour of the roof and the pillars (a dark or a white roof on a coloured car).
        /// </summary>
        static void Saloon(RayScene s, int kind, Ramp col, Ramp roofRamp, double L, double W, bool brake, bool flash)
        {
            bool hatch = kind == 1 || kind == 10, coupe = kind == 7, suv = kind == 8, wagon = kind == 9, mini = kind == 10;
            double hl = L / 2, hwB = W / 2 - 0.25, hwT = W / 2 - 1.0;
            double rw = suv ? 4.6 : (mini ? 3.6 : 4.0), sill = suv ? 4.0 : 3.0, belt = suv ? 11.0 : 9.0;
            double roofZ = coupe ? 13.4 : (suv ? 19.0 : (wagon ? 15.6 : (mini ? 15.0 : 14.8)));
            double wf = hl - (mini ? 5.4 : 6.8), wr = -hl + (mini ? 5.6 : 7.0);
            RMat paint = RMat.Of(col), roofM = RMat.Of(roofRamp);
            Func<double, double> hw = delegate(double z) { return z <= belt - 2.0 ? hwB : Math.Max(hwT, hwB - (z - (belt - 2.0)) * 0.55); };
            CarBodyS(s, paint, hw, rw, new[] { wf, wr }, -hl + 1.2, sill, hwB - 0.4, hl - 1.2, sill, hwB - 0.4, hl, sill + 1.4, hwB, hl, belt - 2.0, hwB, hl - 2.2, belt - 0.5, hwT + 0.2, hl - (mini ? 5.5 : 8.5), belt, hwT,
                              -hl + ((hatch || wagon) ? 4.0 : 8.0), belt, hwT, -hl + 2.0, belt - 0.3, hwT + 0.2, -hl, belt - 1.7, hwB, -hl, sill + 1.4, hwB);
            CarWheels(s, hwB, rw, wf, wr);
            s.Shadow(0, 0, hl + 3.5, W / 2 + 2.5);
            CarEnds(s, hl, hwB, sill + 3.0, sill + 3.7, brake, sill + 1.9, sill + 0.3);
            double cb1 = hl - (coupe ? 9.6 : (mini ? 6.0 : 8.2)), cb0 = -hl + (coupe ? 6.4 : (wagon ? 2.4 : (hatch ? (mini ? 3.0 : 3.6) : 7.4)));
            double t1 = cb1 - (coupe ? 6.4 : (suv ? 4.2 : 5.2)), t0 = cb0 + (coupe ? 5.6 : (wagon ? 0.9 : (hatch ? 2.2 : 4.0)));
            CarCabin(s, roofM, cb0, cb1, t0, t1, belt, roofZ, hwT - 0.1, hwT - 1.1, (hatch || wagon) ? 2.8 : (coupe ? 2.4 : 2.0), true);
            double mid = (cb0 + cb1) / 2, ra = rw + 0.2;
            double[] arches = { wf, wr };
            bool fourDoors = !(hatch || coupe);
            double sf = fourDoors ? wf - ra - 0.7 : mid, sr = fourDoors ? wr + ra + 0.7 : mid;
            CarMirrorsAndSeams(s, paint, cb1 - 3.2, belt + 0.8, hwT, sf, mid, sr, sill + 1.5, belt - 0.2, hwB);
            RMat skirt = RMat.Of(col, -1); skirt.NoOutline = true;
            CarSideSkip(s, skirt, -hl + 4, hl - 4, sill + 0.6, sill + 1.9, hw, 0.2, 0.06, rw, arches);
            if (coupe)                                                            // a spoiler on the boot
            {
                s.Box(roofM, -hl + 0.2, -hl + 3.8, -(hwT - 0.6), hwT - 0.6, belt + 0.9, belt + 2.0);
                foreach (int sd in new[] { -1, 1 }) s.Box(roofM, -hl + 1.2, -hl + 2.4, sd * (hwT - 1.6) - 0.4, sd * (hwT - 1.6) + 0.4, belt - 0.2, belt + 1.0);
            }
            if (suv || wagon)                                                     // rails on the roof
            {
                RMat rail = RMat.Of(Ramp.Dark, 2); rail.NoOutline = true;
                foreach (int sd in new[] { -1, 1 }) s.Box(rail, t0 + 0.5, t1 - 0.5, sd * (hwT - 1.6) - 0.35, sd * (hwT - 1.6) + 0.35, roofZ + 0.7, roofZ + 1.5);
            }
            if (mini)                                                             // big round headlamps
                foreach (int sd in new[] { -1, 1 }) s.Sphere(CarLamp(0xFFF1B8), hl - 0.2, sd * (hwB - 3.0), sill + 3.4, 1.7);
            if (kind == 3)                                                        // a taxi: the roof sign and a checker line
            {
                s.Box(RMat.Of(Ramp.Yellow, 1), mid - 2.6, mid + 2.6, -3.0, 3.0, roofZ + 0.7, roofZ + 3.2);
                s.Box(CarLamp(0xFFEFA0), mid - 2.0, mid + 2.0, -3.1, 3.1, roofZ + 1.2, roofZ + 2.6);
                RMat chk = RMat.Of(Ramp.Dark, 1); chk.NoOutline = true;
                CarSideSkip(s, chk, cb0 - 1, cb1 + 1.4, 6.0, 6.9, hw, 0.2, 0.08, rw, arches);
            }
            if (kind == 4)                                                        // a police car: a blue band and a light bar
            {
                RMat band = RMat.Of(Ramp.Blue); band.NoOutline = true;
                CarSideSkip(s, band, cb0 - 1.5, cb1 + 2.0, 4.9, 7.9, hw, 0.2, 0.1, rw, arches);
                s.Box(RMat.Of(Ramp.Dark), mid - 3.4, mid + 3.4, -3.8, 3.8, roofZ + 0.7, roofZ + 1.6);
                s.Box(BarLamp(flash, 0xFF4040, 0x8A2020), mid - 3.2, mid, -3.6, 3.6, roofZ + 1.6, roofZ + 3.6);
                s.Box(BarLamp(!flash, 0x4C86FF, 0x203C8A), mid, mid + 3.2, -3.6, 3.6, roofZ + 1.6, roofZ + 3.6);
            }
        }

        static void Van(RayScene s, Ramp col, double L, double W, bool brake) { Van(s, col, L, W, brake, false, false); }

        static void Van(RayScene s, Ramp col, double L, double W, bool brake, bool ambulance, bool flash)
        {
            double hl = L / 2, hwB = W / 2 - 0.25, hwT = W / 2 - 0.8;
            RMat paint = RMat.Of(col);
            Func<double, double> hw = delegate(double z) { return z <= 9.0 ? hwB : Math.Max(hwT, hwB - (z - 9.0) * 0.12); };
            CarBodyS(s, paint, hw, 4.2, new[] { hl - 7.0, -hl + 7.4 }, -hl + 1.0, 3.0, hwB - 0.4, hl - 1.2, 3.0, hwB - 0.4, hl, 4.6, hwB, hl, 9.0, hwB, hl - 2.4, 12.0, hwB - 0.5, hl - 8.2, 19.0, hwT,
                              -hl + 1.0, 19.6, hwT, -hl, 18.5, hwB - 0.2, -hl, 4.6, hwB);
            CarWheels(s, hwB, 4.2, hl - 7.0, -hl + 7.4);
            s.Shadow(0, 0, hl + 3.5, W / 2 + 2.5);
            CarEnds(s, hl, hwB, 6.2, 8.2, brake, 5.0);
            RMat glass = RMat.Glassy(0);
            s.Hull(glass, hl - 2.9, -(hwB - 1.6), 12.3, hl - 7.9, -(hwB - 1.6), 18.2, hl - 2.9, hwB - 1.6, 12.3, hl - 7.9, hwB - 1.6, 18.2,
                          hl - 2.5, -(hwB - 1.6), 12.7, hl - 7.5, -(hwB - 1.6), 18.6, hl - 2.5, hwB - 1.6, 12.7, hl - 7.5, hwB - 1.6, 18.6);
            CarSide(s, glass, hl - 11.5, hl - 4.6, 12.6, 17.6, hw, 0.4, 0.12);
            RMat band = RMat.Of(Ramp.White); band.NoOutline = true;
            CarSide(s, band, -hl + 2, hl - 13, 11.0, 14.5, hw, 0.2, 0.1);
            CarMirrorsAndSeams(s, paint, hl - 7.0, 12.4, hwB, hl - 12.1, -2.0, -hl + 2.0, 4.6, 10.5, hwB);
            if (ambulance)                                                        // a red band, a red cross on the side and a light bar
            {
                RMat red = RMat.Of(Ramp.Red); red.NoOutline = true;
                CarSide(s, red, -hl + 2, hl - 13, 6.0, 8.2, hw, 0.2, 0.14);
                CarSide(s, red, -hl + 9.0, -hl + 15.0, 14.6, 16.4, hw, 0.2, 0.14);
                CarSide(s, red, -hl + 11.1, -hl + 12.9, 12.8, 18.2, hw, 0.2, 0.14);
                s.Box(RMat.Of(Ramp.Dark), hl - 14.5, hl - 8.5, -4.0, 4.0, 19.5, 20.4);
                s.Box(BarLamp(flash, 0xFF4040, 0x8A2020), hl - 14.5, hl - 11.5, -3.8, 3.8, 20.4, 22.4);
                s.Box(BarLamp(!flash, 0x4C86FF, 0x203C8A), hl - 11.5, hl - 8.5, -3.8, 3.8, 20.4, 22.4);
            }
        }

        /// <summary>A delivery truck: a small cab and a big white box with a coloured band, rear doors and a step.</summary>
        static void BoxTruck(RayScene s, Ramp col, double L, double W, bool brake)
        {
            double hl = L / 2, hwB = W / 2 - 0.25, hwT = W / 2 - 0.8, boxEnd = hl - 16.5;
            RMat paint = RMat.Of(col), box = RMat.Of(Ramp.White);
            Func<double, double> hw = delegate(double z) { return z <= 9.0 ? hwB : (z <= 25 ? hwB - 0.1 : hwT); };
            double[] arches = { hl - 7.5, -hl + 9.0 };
            s.Box(RMat.Of(Ramp.Dark, 1), -hl + 2, hl - 2, -(hwB - 1.6), hwB - 1.6, 4.0, 8.8);
            CarBodyS(s, paint, hw, 4.6, arches, boxEnd + 0.6, 4.2, 0, hl - 1.0, 4.2, 0, hl, 5.6, 0, hl, 16.0, 0, hl - 4.6, 23.4, 0, boxEnd + 0.6, 23.4, 0);
            CarBodyS(s, box, hw, 4.6, arches, -hl, 9.0, 0, boxEnd, 9.0, 0, boxEnd, 26.5, 0, -hl, 26.5, 0);
            CarWheels(s, hwB, 4.6, arches);
            s.Shadow(0, 0, hl + 3.5, W / 2 + 2.5);
            CarEnds(s, hl, hwB, 7.0, 10.5, brake, 6.0, 4.2);
            RMat glass = RMat.Glassy(0);
            s.Hull(glass, hl - 4.9, -(hwB - 1.4), 15.6, hl - 4.9 - 3.4, -(hwB - 1.4), 22.4, hl - 4.9, hwB - 1.4, 15.6, hl - 4.9 - 3.4, hwB - 1.4, 22.4,
                          hl - 4.5, -(hwB - 1.4), 16.0, hl - 8.7, -(hwB - 1.4), 22.8, hl - 4.5, hwB - 1.4, 16.0, hl - 8.7, hwB - 1.4, 22.8);
            CarSide(s, glass, hl - 13.2, hl - 5.2, 15.0, 22.2, hw, 0.4, 0.12);
            RMat band = RMat.Of(col); band.NoOutline = true;
            CarSide(s, band, -hl + 1, boxEnd - 0.5, 14.0, 18.0, hw, 0.2, 0.12);
            RMat seam = RMat.Of(Ramp.Stone, 1); seam.NoOutline = true;
            s.Box(seam, -hl - 0.35, -hl + 0.3, -0.35, 0.35, 10.0, 25.5);
            CarSide(s, seam, boxEnd - 0.2, boxEnd + 0.4, 9.5, 26.0, hw, 0.3, 0.12);
            s.Box(RMat.Of(Ramp.Steel), -hl - 1.6, -hl + 0.4, -(hwB - 1.5), hwB - 1.5, 5.2, 6.4);
            CarMirrorsAndSeams(s, paint, hl - 4.6, 15.6, hwB, hl - 12.0, hl - 13.2, hl - 13.6, 5.6, 14.0, hwB);
        }


        static void Pickup(RayScene s, Ramp col, double L, double W, bool brake)
        {
            double hl = L / 2, hwB = W / 2 - 0.25, hwT = W / 2 - 1.0;
            RMat paint = RMat.Of(col);
            Func<double, double> hw = delegate(double z) { return z <= 7.0 ? hwB : Math.Max(hwT, hwB - (z - 7.0) * 0.5); };
            // the front and the bed floor, one low body
            CarBodyS(s, paint, hw, 4.4, new[] { hl - 7.2, -hl + 8.0 }, -hl + 1.0, 3.0, hwB - 0.4, hl - 1.2, 3.0, hwB - 0.4, hl, 4.4, hwB, hl, 7.2, hwB, hl - 2.2, 8.6, hwT + 0.2, hl - 9.0, 9.2, hwT,
                              -hl + 1.0, 9.0, hwT + 0.2, -hl, 8.0, hwB, -hl, 4.6, hwB);
            CarWheels(s, hwB, 4.4, hl - 7.2, -hl + 8.0);
            s.Shadow(0, 0, hl + 3.5, W / 2 + 2.5);
            CarEnds(s, hl, hwB, 6.2, 7.0, brake, 5.0);
            double cb1 = hl - 8.8, cb0 = hl - 20.0, t1 = cb1 - 4.6, t0 = cb0 + 3.0;
            CarCabin(s, paint, cb0, cb1, t0, t1, 9.2, 16.0, hwT - 0.1, hwT - 1.2, 2.2, true);
            // the open bed: a dark floor with low walls
            RMat inside = RMat.Of(Ramp.Dark, 1);
            s.Box(inside, -hl + 1.0, cb0 - 0.2, -(hwT - 0.8), hwT - 0.8, 9.3, 9.6);
            double bw = 1.2;
            foreach (int sd in new[] { -1, 1 })
                s.Box(paint, -hl, cb0 - 0.2, sd > 0 ? hwT - bw : -hwT, sd > 0 ? hwT : -hwT + bw, 8.4, 13.2);
            s.Box(paint, -hl, -hl + bw, -hwT, hwT, 8.4, 12.6);
            s.Box(paint, cb0 - 1.6, cb0 - 0.2, -hwT, hwT, 8.4, 13.2);
            CarMirrorsAndSeams(s, paint, cb1 - 3.4, 10.4, hwT, hl - 12.5, 4.8, cb0 - 0.6, 4.6, 9.0, hwB);
        }

        static void Bus(RayScene s, Ramp col, double L, double W, bool brake)
        {
            double hl = L / 2, hwB = W / 2 - 0.2, hwT = W / 2 - 0.9;
            RMat paint = RMat.Of(col);
            Func<double, double> hw = delegate(double z) { return z <= 27.0 ? hwB : hwT; };
            CarBodyS(s, paint, hw, 5.0, new[] { hl - 11.5, -hl + 12.0 }, -hl + 1.0, 3.6, hwB - 0.5, hl - 1.0, 3.6, hwB - 0.5, hl, 5.0, hwB, hl, 27.0, hwB, hl - 1.5, 29.0, hwT, -hl + 1.5, 29.0, hwT, -hl, 27.0, hwB, -hl, 5.0, hwB);
            CarWheels(s, hwB, 5.0, hl - 11.5, -hl + 12.0);
            s.Shadow(0, 0, hl + 3.5, W / 2 + 2.5);
            RMat glass = RMat.Glassy(0);
            for (double u = -hl + 5; u < hl - 15; u += 9.4) CarSide(s, glass, u, u + 7.6, 15.5, 24.5, hw, 0.4, 0.12);
            RMat doorGlass = RMat.Fix(0x23384C);
            CarSide(s, doorGlass, hl - 14.5, hl - 7.0, 10.6, 24.5, hw, 0.4, 0.12);
            RMat seam = RMat.Of(Ramp.Dark, 1); seam.NoOutline = true;
            CarSide(s, seam, hl - 11.0, hl - 10.4, 10.6, 24.5, hw, 0.3, 0.18);
            RMat band = RMat.Of(Ramp.White); band.NoOutline = true;
            CarSide(s, band, -hl + 1, hl - 1, 10.6, 12.8, hw, 0.2, 0.1);
            s.Box(glass, hl - 0.1, hl + 0.35, -(hwB - 1.3), hwB - 1.3, 14.8, 25.5);
            s.Box(CarLamp(0xFFB030), hl - 0.1, hl + 0.4, -(hwB - 3.0), hwB - 3.0, 26.2, 27.8);
            s.Box(RMat.Of(Ramp.Steel), -hl + 15, -hl + 31, -4.5, 4.5, 29.0, 32.0);
            RMat head = CarLamp(0xFFF1B8), tail = brake ? CarLamp(0xFF4A38) : RMat.Fix(0x9A1F26), bump = RMat.Of(Ramp.Steel, -1);
            foreach (int sd in new[] { -1, 1 })
            {
                s.Box(head, hl - 0.3, hl + 0.35, sd * (hwB - 3.6), sd * (hwB - 1.2), 6.4, 8.4);
                s.Box(tail, -hl - 0.35, -hl + 0.3, sd * (hwB - 3.6), sd * (hwB - 1.2), 7.0, 9.6);
            }
            s.Box(bump, hl - 0.9, hl + 0.7, -(hwB - 0.5), hwB - 0.5, 3.8, 5.4);
            s.Box(bump, -hl - 0.7, -hl + 0.9, -(hwB - 0.5), hwB - 0.5, 3.8, 5.4);
            s.Box(RMat.Of(Ramp.White), -hl - 0.5, -hl + 0.05, -2.6, 2.6, 6.0, 7.6);
            CarMirrorsAndSeams(s, paint, hl - 1.6, 17.5, hwB, 8.0, 0.0, -8.0, 10.6, 14.0, hwB);
        }

        /// <summary>
        /// The garbage truck without the parts that move (the beacon, the lights while braking, the cab door, the arms): a green compactor body with a
        /// dark loading hopper at the back, an orange cab, a yellow band, a white panel with "CITY", three axles whose wheels sit in their arches.
        /// It drives towards -i, so its rear faces +i.
        /// </summary>
        static Sprite MakeTruckBody()
        {
            RayScene s = new RayScene();
            s.Xf = delegate(double u, double v, double z) { return new[] { -u, v, z }; };
            double hl = WorldScene.TruckLength * 12, hw = WorldScene.TruckWidth * 12;
            double[] arches = { -20.4, 8.4, 24.0 };
            RMat green = RMat.Of(Ramp.Green), orange = RMat.Of(Ramp.Orange), dark = RMat.Of(Ramp.Dark, 1), steel = RMat.Of(Ramp.Steel);
            Func<double, double> side = delegate(double z) { return z > 35 ? hw - 1.4 : hw - 0.2; };
            s.Shadow(0, 0, hl + 4, hw + 3);
            s.Box(dark, -hl + 2, hl - 2, -(hw - 1.6), hw - 1.6, 4.5, 9.5);
            CarBodyS(s, green, side, 6.0, arches, -hl, 8.0, 0, 11.0, 8.0, 0, 11.0, 35.0, 0, 9.0, 37.0, 0, -hl + 3, 37.0, 0, -hl, 35.0, 0);
            Func<double, double> cabSide = delegate(double z) { return z > 28 ? hw - 1.2 : hw - 0.2; };
            CarBodyS(s, orange, cabSide, 6.0, arches, 11.3, 8.0, 0, hl - 0.8, 8.0, 0, hl, 10.0, 0, hl, 24.0, 0, hl - 7.0, 30.5, 0, 12.0, 30.5, 0, 11.3, 29.0, 0);
            CarWheels(s, hw - 0.3, 6.0, arches);
            // the back: the hopper door, a rim on top, a yellow and black stripe, lights and a plate
            s.Box(dark, -hl - 0.4, -hl + 1.0, -(hw - 1.2), hw - 1.2, 13.5, 34.5);
            s.Box(steel, -hl - 0.5, -hl + 1.2, -(hw - 0.8), hw - 0.8, 12.4, 13.5);
            s.Box(steel, -hl - 0.5, -hl + 13, -hw, hw, 35.0, 41.0);
            s.Box(RMat.Of(Ramp.Dark), -hl + 0.5, -hl + 12.2, -(hw - 1.2), hw - 1.2, 41.0, 41.5);
            double vw = (hw - 1.0) * 2 / 6;
            for (int k = 0; k < 6; k++) s.Box(k % 2 == 0 ? RMat.Of(Ramp.Yellow) : RMat.Of(Ramp.Dark, 2), -hl - 0.5, -hl + 0.3, -(hw - 1.0) + k * vw, -(hw - 1.0) + (k + 1) * vw, 9.6, 12.4);
            foreach (int sd in new[] { -1, 1 }) s.Box(RMat.Fix(0x8A2020), -hl - 0.5, -hl + 0.3, sd * (hw - 3.6) - 1.2, sd * (hw - 3.6) + 1.2, 19.0, 22.5);
            s.Box(RMat.Of(Ramp.White), -hl - 0.6, -hl + 0.1, -3.5, 3.5, 14.5, 17.3);
            // the sides of the body
            RMat band = RMat.Of(Ramp.Yellow); band.NoOutline = true;
            CarSide(s, band, -hl, 11.0, 13.0, 16.5, side, 0.2, 0.1);
            RMat seam = RMat.Of(Ramp.Green, 0); seam.NoOutline = true;
            CarSide(s, seam, -hl + 12.0, -hl + 12.6, 12.5, 35.0, side, 0.3, 0.12);
            CarSide(s, seam, 1.6, 2.2, 12.5, 35.0, side, 0.3, 0.12);
            CarSide(s, RMat.Of(Ramp.White), -26.0, -8.0, 21.0, 28.5, side, 0.2, 0.12);
            CarSide(s, RMat.Glassy(0), 16.0, 26.5, 18.0, 28.0, cabSide, 0.4, 0.12);
            RMat cabSeam = RMat.Of(Ramp.Orange, 0); cabSeam.NoOutline = true;
            CarSide(s, cabSeam, 15.0, 15.6, 12.0, 29.0, cabSide, 0.3, 0.14);
            CarSide(s, cabSeam, 27.6, 28.2, 12.0, 27.0, cabSide, 0.3, 0.14);
            Sprite sp = s.Render(true);
            FaceText(sp, "CITY", 9.5, hw + 0.2, 27.0, Pal.Shift(Pal.Raw(Ramp.Green, 1)), 1, false);
            return sp;
        }

        static Sprite MakeCar(int kind, int style, int axis, int dir, bool brake, bool flash) { return MakeCar(kind, style, axis, dir, brake, flash, false, false); }

        static Sprite MakeCar(int kind, int style, int axis, int dir, bool brake, bool flash, bool parked, bool offDuty)
        {
            carDark = parked; barDark = offDuty;
            RayScene s = new RayScene();
            int d = dir;
            if (axis == 0) s.Xf = delegate(double u, double v, double z) { return new[] { d * u, v, z }; };
            else s.Xf = delegate(double u, double v, double z) { return new[] { v, d * u, z }; };
            double L = CarLen[kind], W = kind == 5 ? 17.3 : (kind == 12 ? 16.2 : 14.9);
            Ramp col = PaintOf(kind, style % 8);
            int variant = StylesFor(kind) == 24 ? (style / 8) % 3 : 0;
            Ramp roof = variant == 1 ? Ramp.Dark : (variant == 2 ? Ramp.White : col);
            if (kind == 2) Van(s, col, L, W, brake);
            else if (kind == 11) Van(s, col, L, W, brake, true, flash);
            else if (kind == 12) BoxTruck(s, col, L, W, brake);
            else if (kind == 5) Bus(s, col, L, W, brake);
            else if (kind == 6) Pickup(s, col, L, W, brake);
            else Saloon(s, kind, col, roof, L, W, brake, flash);
            return s.Render(true);
        }

        static void Vehicle(Iso g, CityCar c, long ms) { Vehicle(g, c, ms, false); }

        /// <summary>A car on the road, or a parked one: a parked car stands dark, with no headlights, no brake lights and no flashing lamps.</summary>
        static void Vehicle(Iso g, CityCar c, long ms, bool parked)
        {
            Px p = g.P;
            int kind = c.Kind;
            bool emergency = kind == 4 || kind == 11, offDuty = emergency && (parked || c.OffDuty);
            bool flash = emergency && !offDuty && (ms / 220) % 2 == 0, brake = !parked && c.Braking;
            int style = c.Style % StylesFor(kind);
            string key = CarKey(kind, style, c.Axis, c.Dir, brake, flash) + (parked ? "p" : (offDuty ? "o" : ""));
            int a = c.Axis, dr = c.Dir;
            Sprite sp = GetSprite(key, delegate { return MakeCar(kind, style, a, dr, brake, flash, parked, offDuty); }, true);
            int cx = g.X(c.I, c.J), cy = g.Y(c.I, c.J, 0);
            p.G.DrawImageUnscaled(sp.Bmp, cx - sp.Ax, cy - sp.Ay);
            AssetDef ca = AssetRegistry.Current.Car(kind);
            if (!parked && ca != null && ca.Lights.Count > 0) DrawLights(p, ca.Lights, cx, cy, CarTurns(a, dr), brake, ms, (int)(c.I * 7 + c.J * 13), offDuty ? NoFlash : (flash ? Pal.NeonRed : Pal.NeonBlue));
        }
    }
}
