// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // Counters, cooker, sink, fridge, dishwasher and island (the sizes, parts and places are in Homes/Model/HomePieces.Kitchen.cs).
    // Here all numbers are picture pixels of the home in the frame of the piece (1 = 6.25 cm): u across the front, v from the back to the front, z up.
    // A pixel is large for a kitchen, so the solids only give the shape; the doors, handles, knobs, burners, grain and the like are painted pixel by
    // pixel on the faces with KitchenPen. What hangs on the walls and what moves is in WorldArt.Pieces.KitchenWall.cs.
    static partial class WorldArt
    {
        // ---------- the look of a kitchen: one for each theme of flats, so that a whole run always matches ----------

        const int DoorFlat = 0, DoorGroove = 1, DoorShaker = 2, DoorRaised = 3, DoorBead = 4, DoorRetro = 5;
        const int TopWood = 0, TopMarble = 1, TopGranite = 2, TopFormica = 4;

        sealed class KitchenLook
        {
            public int Door, TopKind;
            public Ramp Front, Top, Handle, Tap, Appliance, Enamel;

            static KitchenLook Of(int door, Ramp front, Ramp handle, int topKind, Ramp top, Ramp tap, Ramp appliance, Ramp enamel)
            {
                KitchenLook k = new KitchenLook(); k.Door = door; k.Front = front; k.Handle = handle; k.TopKind = topKind; k.Top = top; k.Tap = tap; k.Appliance = appliance; k.Enamel = enamel;
                return k;
            }

            /// <summary>The same kitchen with fronts of another colour (the sides of an appliance that stands in the run).</summary>
            public KitchenLook With(Ramp front) { KitchenLook k = (KitchenLook)MemberwiseClone(); k.Front = front; return k; }

            // in the order of HomePalette.All
            public static readonly KitchenLook[] All =
            {
                Of(DoorShaker, Ramp.White, Ramp.Steel, TopWood, Ramp.Sand, Ramp.Steel, Ramp.White, Ramp.Sea),
                Of(DoorRaised, Ramp.Cream, Ramp.Yellow, TopGranite, Ramp.Slate, Ramp.Yellow, Ramp.Steel, Ramp.Terra),
                Of(DoorGroove, Ramp.White, Ramp.Steel, TopMarble, Ramp.White, Ramp.Steel, Ramp.Steel, Ramp.Blue),
                Of(DoorFlat, Ramp.Slate, Ramp.White, TopWood, Ramp.Sand, Ramp.Dark, Ramp.Dark, Ramp.Slate),
                Of(DoorBead, Ramp.Green, Ramp.Yellow, TopWood, Ramp.Wood, Ramp.Steel, Ramp.White, Ramp.Cream),
                Of(DoorRaised, Ramp.Wood, Ramp.Yellow, TopGranite, Ramp.Stone, Ramp.Yellow, Ramp.Cream, Ramp.Red),
                Of(DoorFlat, Ramp.Stone, Ramp.White, TopGranite, Ramp.Dark, Ramp.Steel, Ramp.Steel, Ramp.Dark),
                Of(DoorRetro, Ramp.Sea, Ramp.White, TopFormica, Ramp.Cream, Ramp.Steel, Ramp.Cream, Ramp.Red)
            };
        }

        static KitchenLook KitchenLookOf(HomePalette colors)
        {
            int at = Array.IndexOf(HomePalette.All, colors);
            return KitchenLook.All[Math.Max(0, at) % KitchenLook.All.Length];
        }

        // ---------- solids that the pen knows about ----------

        // The renderer lets a single pixel be painted over whatever stands a little in front of it. So every solid of the kitchen is added through these,
        // which remember its box (u0, u1, v0, v1, z0, z1): the pen then leaves out the pixels where something stands before the face it paints.
        static readonly List<double[]> kitchenSolids = new List<double[]>();

        static void KitchenRemember(double u0, double u1, double v0, double v1, double z0, double z1) { kitchenSolids.Add(new[] { u0, u1, v0, v1, z0, z1 }); }

        static void KBox(HomeBrush b, RMat m, double u0, double u1, double v0, double v1, double z0, double z1)
        {
            b.S.Box(m, u0, u1, v0, v1, z0, z1);
            KitchenRemember(u0, u1, v0, v1, z0, z1);
        }

        static void KBall(HomeBrush b, RMat m, double u, double v, double z, double r)
        {
            b.S.Sphere(m, u, v, z, r);
            KitchenRemember(u - r * 0.8, u + r * 0.8, v - r * 0.8, v + r * 0.8, z - r * 0.8, z + r * 0.8);
        }

        static void KHull(HomeBrush b, RMat m, params double[] flat)
        {
            b.S.Hull(m, flat);
            double[] box = { 1e9, -1e9, 1e9, -1e9, 1e9, -1e9 };
            for (int k = 0; k < flat.Length; k++)
            {
                int axis = k % 3;
                box[axis * 2] = Math.Min(box[axis * 2], flat[k]); box[axis * 2 + 1] = Math.Max(box[axis * 2 + 1], flat[k]);
            }
            kitchenSolids.Add(box);
        }

        // a round bar or cone, as RayScene.Frustum
        static void KRound(HomeBrush b, RMat m, char axis, double a, double c, double s, double len, double r0, double r1, int sides)
        {
            b.S.Frustum(m, axis, a, c, s, len, r0, r1, sides);
            double r = Math.Max(r0, r1) * 0.85;
            if (axis == 'z') KitchenRemember(a - r, a + r, c - r, c + r, s, s + len);
            else if (axis == 'u') KitchenRemember(s, s + len, a - r, a + r, c - r, c + r);
            else KitchenRemember(a - r, a + r, s, s + len, c - r, c + r);
        }

        // ---------- the pen: pixels on the faces of the solids ----------

        const int KitchenFaceFront = 0, KitchenFaceBack = 1, KitchenFaceRight = 2, KitchenFaceLeft = 3, KitchenFaceTop = 4;

        /// <summary>Paints pixel by pixel on a flat face of a piece, whichever way it is turned (a face that cannot be seen is left out).</summary>
        sealed class KitchenPen
        {
            readonly RayScene s;
            readonly double oi, oj, ui, uj, vi, vj;      // where the piece's frame lies in the scene

            public KitchenPen(RayScene scene)
            {
                s = scene;
                double[] o = s.Xf(0, 0, 0), a = s.Xf(1, 0, 0), b = s.Xf(0, 1, 0);
                oi = o[0]; oj = o[1]; ui = a[0] - o[0]; uj = a[1] - o[1]; vi = b[0] - o[0]; vj = b[1] - o[1];
            }

            void Normal(int face, out double ni, out double nj, out double nz)
            {
                ni = nj = nz = 0;
                switch (face)
                {
                    case KitchenFaceFront: ni = vi; nj = vj; break;
                    case KitchenFaceBack: ni = -vi; nj = -vj; break;
                    case KitchenFaceRight: ni = ui; nj = uj; break;
                    case KitchenFaceLeft: ni = -ui; nj = -uj; break;
                    default: nz = 1; break;
                }
            }

            public bool Sees(int face) { double ni, nj, nz; Normal(face, out ni, out nj, out nz); return ni + nj + nz > 0.5; }

            /// <summary>The tone the light gives this face: 3 on top, 2 turned to the lower left, 1 turned to the lower right.</summary>
            public int Tone(int face) { double ni, nj, nz; Normal(face, out ni, out nj, out nz); return nz > 0.5 ? 3 : (nj > 0.5 ? 2 : 1); }

            /// <summary>
            /// Paints the rectangle from a0 to a1 and b0 to b1 of a face that lies at 'at' (front and back: v = at, a is u, b is z; sides: u = at, a is v, b is z; top: z = at,
            /// a is u, b is v). The colour of each pixel is asked at its place; a negative answer leaves it.
            /// </summary>
            public void Paint(int face, double at, double a0, double a1, double b0, double b1, Func<double, double, int> colour)
            {
                if (!Sees(face) || a1 <= a0 || b1 <= b0) return;
                int xmin = int.MaxValue, xmax = int.MinValue, ymin = int.MaxValue, ymax = int.MinValue;
                for (int k = 0; k < 4; k++)
                {
                    double u, v, z;
                    Local(face, at, (k & 1) == 0 ? a0 : a1, (k & 2) == 0 ? b0 : b1, out u, out v, out z);
                    double i = oi + u * ui + v * vi, j = oj + u * uj + v * vj;
                    double sx = i - j, sy = (i + j) * 0.5 - z;
                    xmin = Math.Min(xmin, (int)Math.Floor(sx)); xmax = Math.Max(xmax, (int)Math.Ceiling(sx));
                    ymin = Math.Min(ymin, (int)Math.Floor(sy)); ymax = Math.Max(ymax, (int)Math.Ceiling(sy));
                }
                double ni, nj, nz;
                Normal(face, out ni, out nj, out nz);
                double pu, pv, pz;
                Local(face, at, 0, 0, out pu, out pv, out pz);
                double planeI = oi + pu * ui + pv * vi, planeJ = oj + pu * uj + pv * vj, plane = ni * planeI + nj * planeJ + nz * pz;
                for (int py = ymin - 1; py <= ymax; py++)
                    for (int px = xmin - 1; px <= xmax; px++)
                    {
                        // the points of the pixel's ray are (dy + dx / 2 + t, dy - dx / 2 + t, t)
                        double dx = px + 0.5, dy = py + 0.5;
                        double t = (plane - ni * (dy + dx / 2) - nj * (dy - dx / 2)) / (ni + nj + nz);
                        double i = dy + dx / 2 + t - oi, j = dy - dx / 2 + t - oj;
                        double u = i * ui + j * uj, v = i * vi + j * vj;
                        double a = face == KitchenFaceFront || face == KitchenFaceBack ? u : (face == KitchenFaceTop ? u : v);
                        double b = face == KitchenFaceTop ? v : t;
                        if (a < a0 - 1e-6 || a >= a1 - 1e-6 || b < b0 - 1e-6 || b >= b1 - 1e-6) continue;
                        if (Hidden(u, v, face == KitchenFaceTop ? at : t)) continue;
                        int c = colour(a, b);
                        if (c < 0) continue;
                        s.Dot(c, u, v, face == KitchenFaceTop ? at : t);
                    }
            }

            // does something stand between the viewer and this place? (going towards the viewer i, j and z grow alike)
            bool Hidden(double u, double v, double z)
            {
                double du = ui + uj, dv = vi + vj;
                foreach (double[] q in kitchenSolids)
                {
                    double from = 0.05, to = 1e9;
                    if (Slab(u, du, q[0], q[1], ref from, ref to) && Slab(v, dv, q[2], q[3], ref from, ref to) && Slab(z, 1, q[4], q[5], ref from, ref to) && to > from + 0.05) return true;
                }
                return false;
            }

            static bool Slab(double p, double d, double lo, double hi, ref double from, ref double to)
            {
                if (Math.Abs(d) < 1e-9) return p > lo && p < hi;
                double a = (lo - p) / d, b = (hi - p) / d;
                if (a > b) { double k = a; a = b; b = k; }
                from = Math.Max(from, a); to = Math.Min(to, b);
                return to > from;
            }

            static void Local(int face, double at, double a, double b, out double u, out double v, out double z)
            {
                if (face == KitchenFaceFront || face == KitchenFaceBack) { u = a; v = at; z = b; }
                else if (face == KitchenFaceTop) { u = a; v = b; z = at; }
                else { u = at; v = a; z = b; }
            }

            public void Fill(int face, double at, double a0, double a1, double b0, double b1, int rgb) { Paint(face, at, a0, a1, b0, b1, delegate(double a, double b) { return rgb; }); }
        }

        // a solid of the kitchen without the dark ring of the renderer: pieces of a run then meet without a seam
        static RMat Flat(Ramp r) { return Flat(r, 0); }
        static RMat Flat(Ramp r, int bias) { RMat m = RMat.Of(r, bias); m.NoOutline = true; return m; }

        static int K(Ramp r, int tone) { return Pal.C(r, tone); }

        static bool KitchenPale(Ramp r) { return r == Ramp.White || r == Ramp.Cream || r == Ramp.Stone || r == Ramp.Sand; }

        // the shade of a moulding (a pale front needs a deeper one than its ramp gives) and the gap round a door
        static int KitchenShadow(Ramp front, int tone) { int c = K(front, Math.Max(0, tone - 1)); return KitchenPale(front) ? Pal.Shade(c, 0.14) : c; }
        static int KitchenGap(Ramp front, int tone) { return Pal.Shade(K(front, 0), tone >= 2 ? (KitchenPale(front) ? 0.18 : 0.1) : 0.34); }

        // handles stand out from their front: dark metal on pale doors, bright on dark ones (0 the grip, 1 its shade)
        static int KitchenGrip(Ramp metal, Ramp front, int part)
        {
            if (metal == Ramp.Yellow) return K(Ramp.Yellow, KitchenPale(front) ? (part == 0 ? 1 : 0) : (part == 0 ? 3 : 1));
            if (KitchenPale(front) && front != Ramp.Stone) return K(Ramp.Steel, part == 0 ? 0 : 1);       // grey stone fronts take bright handles, apart from their gaps
            return K(metal == Ramp.Dark ? Ramp.Dark : Ramp.White, metal == Ramp.Dark ? (part == 0 ? 0 : 1) : (part == 0 ? 3 : 1));
        }

        // ---------- doors, drawers and handles ----------

        const int PullNone = 0, PullDrawer = 1, PullRight = 2, PullLeft = 3, PullLong = 4;

        // one door or drawer front in [a0, a1] x [z0, z1] of the face at v. Every leaf has a dark gap on its left and above it, so that doors can be counted;
        // the profile of the style lies inside that, and the handle says where it opens.
        static void KitchenLeaf(KitchenPen pen, double v, double a0, double a1, double z0, double z1, KitchenLook look, int pull)
        {
            int t = pen.Tone(KitchenFaceFront);
            Ramp f = look.Front;
            double w = a1 - a0, h = z1 - z0;
            int line = KitchenGap(f, t), shade = KitchenShadow(f, t), light = K(f, t + 1), body = K(f, t);
            int door = look.Door;
            bool framed = w >= 4.9 && h >= 4.9 && (door == DoorShaker || door == DoorRaised || door == DoorBead);
            pen.Paint(KitchenFaceFront, v, a0, a1, z0, z1, delegate(double a, double z)
            {
                double x = a - a0, y = z - z0;
                if (x < 1 || y >= h - 1) return line;
                if (door == DoorGroove && y >= h - 2) return K(Ramp.Steel, 3);                 // the metal lip one pulls at
                if (door == DoorRetro && h >= 5 && y >= h - 2) return K(Ramp.White, 3);        // a chrome strip (on low drawers it would only make stripes)
                if (framed)
                {
                    double x1 = w - 1, y1 = h - 2;
                    if (x < 2 || x >= x1 || y < 1 || y >= y1) return body;                      // the frame of the door
                    // a narrow shaker door gets a quietly sunk panel: lines there would run together into a maze
                    if (door == DoorShaker && w < 7) return Pal.Shade(body, 0.09);
                    bool upperLeft = x < 3 || y >= y1 - 1, lowerRight = x >= x1 - 1 || y < 2;
                    if (upperLeft) return door == DoorRaised ? light : shade;
                    if (lowerRight && door != DoorBead) return door == DoorRaised ? shade : light;      // boards get no second line
                    if (door == DoorBead && (int)Math.Floor(x) % 4 == 3) return Pal.Shade(body, 0.1);    // boards: few and faint
                    return body;
                }
                if (h < 5) return body;                                                          // a drawer: the gaps and the handle say enough
                if (x < 2 || y >= h - 2) return light;                                           // a slab catches the light on two edges
                if (y < 1) return shade;
                return body;
            });
            if (pull == PullNone) return;
            double ha, hz;
            if (door == DoorGroove)
            {
                if (pull == PullDrawer)
                {
                    ha = Math.Floor((a0 + a1) / 2 - 1);                                        // a drawer: a notch in the middle of its lip
                    pen.Fill(KitchenFaceFront, v, ha, ha + 3, z1 - 2, z1 - 1, K(Ramp.Steel, 0));
                    return;
                }
                if (h < 6) return;
                ha = pull == PullLeft ? a0 + 1 : a1 - 3;                                       // a notch in the lip at the side that opens
                pen.Fill(KitchenFaceFront, v, ha, ha + 2, z1 - 4, z1 - 2, K(Ramp.Steel, 0));
                return;
            }
            int metal = KitchenGrip(look.Handle, f, 0), cast = KitchenGrip(look.Handle, f, 1);
            if (pull == PullDrawer)
            {
                double len = Math.Max(2, Math.Min(4, Math.Floor(w / 2) - 1));
                if (w >= 10) len = 4;
                ha = Math.Floor((a0 + a1) / 2 - len / 2 + 0.5); hz = Math.Floor(z0 + (h - 1) / 2);
                pen.Fill(KitchenFaceFront, v, ha, ha + len, hz, hz + 1, metal);
                if (h >= 5) pen.Fill(KitchenFaceFront, v, ha, ha + len, hz - 1, hz, shade);    // on a low drawer a shadow would fill it with stripes
                return;
            }
            ha = pull == PullLeft ? a0 + 2 : a1 - 2;
            double tall = pull == PullLong ? h - 4 : Math.Min(3, h - 2);
            hz = z1 - 2 - tall;
            pen.Fill(KitchenFaceFront, v, ha, ha + 1, hz, hz + tall, metal);
            pen.Fill(KitchenFaceFront, v, ha, ha + 1, hz - 1, hz, cast);
        }

        // ---------- the run: plinth, carcass, worktop, upstand ----------

        const double RunD = 10, RunH = 14, Kick = 2, TopLow = 12, FaceV = 9, Bleed = 0.3;

        static void KitchenShade(HomeBrush b, double w) { RMat m = RMat.Shade(); KBox(b, m, 0.6, w - 0.4, 8.5, 11, 0, 0.2); }

        // the plinth (set back) and the box under the worktop
        static void KitchenCarcass(HomeBrush b, KitchenLook look, double w)
        {
            KitchenShade(b, w);
            KBox(b, Flat(Ramp.Dark, 1), -Bleed, w + Bleed, 0, 8, 0, Kick);
            KBox(b, Flat(look.Front), -Bleed, w + Bleed, 0, FaceV, Kick, TopLow);
        }

        static void KitchenTopSlab(HomeBrush b, KitchenLook look, double u0, double u1, double v0, double v1)
        {
            KBox(b, Flat(look.Top), u0, u1, v0, v1, TopLow, RunH);
        }

        // grain, veins or speckles on a worktop, and the edge in front; skip says where something stands or the worktop is cut out
        static void KitchenTopFace(KitchenPen pen, KitchenLook look, double w, double d, Func<double, double, bool> skip, int salt)
        {
            Ramp top = look.Top;
            pen.Paint(KitchenFaceTop, RunH, 0, w, 0, d, delegate(double u, double v)
            {
                if (skip != null && skip(u, v)) return -1;
                if (v >= d - 1) return look.TopKind == TopFormica ? K(Ramp.White, 3) : (look.TopKind == TopMarble ? K(Ramp.White, 2) : K(top, 3));
                int iu = (int)Math.Floor(u), iv = (int)Math.Floor(v);
                switch (look.TopKind)
                {
                    case TopWood:
                        if (iv % 3 == 1 && (iu + iv * 7 + salt * 3) % 9 < 4) return K(top, 2);
                        return K(top, 3);
                    case TopMarble:
                        int vein = (iu + 2 * iv + salt * 3) % 13;
                        if (vein == 0 || (vein == 1 && iv % 3 == 0)) return K(Ramp.Stone, 3);
                        return K(Ramp.White, 3);
                    case TopGranite:                                            // polished: only a faint grain
                        int stone = K(top, top == Ramp.Dark ? 3 : 2);
                        return City.Hash(iu, iv, salt) % 13 == 0 ? Pal.Light(stone, 0.1) : stone;
                    default:
                        return K(top, 3);
                }
            });
            pen.Paint(KitchenFaceFront, d, 0, w, TopLow, RunH, delegate(double a, double z)
            {
                bool lower = z < RunH - 1;
                if (look.TopKind == TopFormica) return lower ? K(Ramp.Steel, 1) : K(Ramp.White, 3);
                if (look.TopKind == TopMarble) return lower ? K(Ramp.Stone, 2) : K(Ramp.White, 2);
                if (look.TopKind == TopGranite) return lower ? K(top, top == Ramp.Dark ? 0 : 1) : K(top, 2);
                return lower ? K(top, 1) : K(top, 2);
            });
        }

        // the low upstand behind the worktop: tiles behind wooden and formica tops, the same stone behind stone ones
        static void KitchenUpstand(HomeBrush b, KitchenPen pen, KitchenLook look, double w)
        {
            bool tiles = look.TopKind == TopWood || look.TopKind == TopFormica;
            Ramp r = tiles ? Ramp.White : look.Top;
            KBox(b, Flat(r), -Bleed, w + Bleed, 0, 1, RunH, RunH + 2);
            pen.Paint(KitchenFaceFront, 1, 0, w, RunH, RunH + 2, delegate(double a, double z)
            {
                if (!tiles) return z >= RunH + 1 ? K(r, 3) : -1;
                return ((int)Math.Floor(a)) % 4 == 3 ? K(Ramp.Stone, 3) : -1;
            });
        }

        // the end of a run and its back, when they can be seen
        static void KitchenCarcassSides(KitchenPen pen, KitchenLook look, double w)
        {
            foreach (int face in new[] { KitchenFaceRight, KitchenFaceLeft })
            {
                int t = pen.Tone(face);
                pen.Paint(face, face == KitchenFaceRight ? w + Bleed : -Bleed, 0, FaceV, Kick, TopLow, delegate(double v, double z)
                {
                    if (v >= FaceV - 1) return KitchenGap(look.Front, t);
                    if (z >= TopLow - 1) return KitchenShadow(look.Front, t);
                    if (v >= 1 && v < FaceV - 2 && z >= Kick + 1 && z < TopLow - 2)
                    {
                        if (v < 2 || z >= TopLow - 3) return KitchenShadow(look.Front, t);
                        if (v >= FaceV - 3 || z < Kick + 2) return K(look.Front, t + 1);
                    }
                    return -1;
                });
            }
            int tb = pen.Tone(KitchenFaceBack);
            pen.Paint(KitchenFaceBack, 0, 0, w, Kick, TopLow, delegate(double a, double z)
            {
                if (z >= TopLow - 1 || z < Kick + 1) return K(look.Front, tb - 1);
                if (a < 1 || a >= w - 1 || (a >= w / 2 - 0.5 && a < w / 2 + 0.5)) return K(look.Front, tb - 1);
                return -1;
            });
        }

        // ---------- things that stand on a worktop (their foot at height z) ----------

        static bool KitchenDarkTop(KitchenLook look) { return look.Top == Ramp.Dark || look.Top == Ramp.Slate || look.Top == Ramp.Stone; }

        // a colour for a thing on this worktop: nothing dark on a dark one, nothing pale on a pale one
        static Ramp KitchenSeen(KitchenLook look, Ramp wanted)
        {
            if (KitchenDarkTop(look)) return wanted == Ramp.Dark || wanted == Ramp.Slate || wanted == Ramp.Stone || wanted == Ramp.Steel ? Ramp.White : wanted;
            if (wanted == Ramp.White || wanted == Ramp.Cream || wanted == Ramp.Sand) return look.Enamel == Ramp.Cream || look.Enamel == Ramp.White ? Ramp.Red : (look.Enamel == Ramp.Dark ? Ramp.Slate : look.Enamel);
            return wanted;
        }

        // a cutting board with a loaf and the slice cut from it
        static void KitchenBoard(HomeBrush b, KitchenLook look, double u, double v, double z)
        {
            Ramp board = look.Top == Ramp.Sand || look.Top == Ramp.White || look.Top == Ramp.Cream ? Ramp.Wood : Ramp.Sand;
            KBox(b, RMat.Of(board), u - 3.6, u + 3.6, v - 2.4, v + 2.4, z, z + 1);
            RMat crust = RMat.Of(Ramp.Orange, -1);                                    // a golden crust, apart from either board
            KHull(b, crust, u - 3, v - 1.2, z + 1, u + 0.8, v - 1.2, z + 1, u - 3, v + 1.2, z + 1, u + 0.8, v + 1.2, z + 1,
                     u - 3.2, v - 1.5, z + 2.4, u + 1, v - 1.5, z + 2.4, u - 3.2, v + 1.5, z + 2.4, u + 1, v + 1.5, z + 2.4,
                     u - 2.5, v - 0.6, z + 3.6, u + 0.3, v - 0.6, z + 3.6, u - 2.5, v + 0.6, z + 3.6, u + 0.3, v + 0.6, z + 3.6);       // a loaf
            foreach (double du in new[] { -2.0, -0.5 }) KBox(b, RMat.Of(Ramp.Cream), u + du, u + du + 0.7, v - 0.7, v + 0.7, z + 3.6, z + 4);      // the cuts in the crust
            KBox(b, RMat.Of(Ramp.Cream), u + 2, u + 3, v - 1.2, v + 1.2, z + 1, z + 3);                                                // the slice
            KBox(b, crust, u + 2, u + 3, v - 1.2, v + 1.2, z + 3, z + 3.6);
        }

        static void KitchenKnives(HomeBrush b, KitchenLook look, double u, double v, double z)
        {
            Ramp wood = KitchenDarkTop(look) || look.Top == Ramp.Wood ? Ramp.Sand : Ramp.Wood;
            KHull(b, RMat.Of(wood, -1), u - 2, v - 1.8, z, u + 2, v - 1.8, z, u - 2, v + 1.8, z, u + 2, v + 1.8, z, u - 2, v - 1.8, z + 5.4, u + 2, v - 1.8, z + 5.4, u - 2, v + 0.8, z + 3.4, u + 2, v + 0.8, z + 3.4);
            foreach (double du in new[] { -1.3, 0.1, 1.5 })
            {
                KBox(b, RMat.Of(Ramp.White), u + du - 0.5, u + du + 0.4, v - 1.4, v - 0.2, z + 4.4, z + 5.6);          // the steel under each grip
                KBox(b, RMat.Of(Ramp.Dark, 2), u + du - 0.5, u + du + 0.4, v - 1.4, v - 0.2, z + 5.6, z + 8);
            }
        }

        // a jar with a pale label round it and a lid
        static void KitchenJar(HomeBrush b, double u, double v, double z, double high, Ramp content)
        {
            double band = z + Math.Max(0.8, high * 0.3);
            KRound(b, RMat.Of(content), 'z', u, v, z, high, 1.5, 1.5, 8);
            KRound(b, RMat.Of(content == Ramp.White || content == Ramp.Cream ? Ramp.Wood : Ramp.White), 'z', u, v, band, 1.1, 1.6, 1.6, 8);
            KRound(b, RMat.Of(content == Ramp.Wood || content == Ramp.Sand ? Ramp.Steel : Ramp.Sand), 'z', u, v, z + high, 1.2, 1.2, 1.2, 8);
        }

        // three canisters of one set, the tallest first
        static void KitchenCanisters(HomeBrush b, KitchenLook look, double z)
        {
            Ramp r = KitchenSeen(look, look.Enamel == Ramp.Dark ? Ramp.White : look.Enamel);
            KitchenJar(b, 2.1, 3.2, z, 5.2, r); KitchenJar(b, 6.1, 3.2, z, 4.2, r); KitchenJar(b, 10.1, 3.2, z, 3.2, r);
        }

        static void KitchenKettle(HomeBrush b, double u, double v, double z, Ramp body)
        {
            KRound(b, RMat.Of(Ramp.Steel), 'z', u, v, z, 0.9, 2.5, 2.5, 12);
            KRound(b, RMat.Of(body), 'z', u, v, z + 0.9, 4, 2.6, 1.7, 12);
            KRound(b, RMat.Of(Ramp.Dark, 2), 'z', u, v, z + 4.9, 1.1, 0.9, 0.6, 8);
            KHull(b, RMat.Of(body, -1), u + 1.8, v - 0.6, z + 2.6, u + 1.8, v + 0.6, z + 2.6, u + 4.1, v - 0.4, z + 5, u + 4.1, v + 0.4, z + 5, u + 1.8, v - 0.6, z + 4.2, u + 1.8, v + 0.6, z + 4.2);     // spout
            KBox(b, RMat.Of(Ramp.Dark, 1), u - 3.8, u - 2.4, v - 0.5, v + 0.5, z + 1.4, z + 6);                                                                                             // handle
            KBox(b, RMat.Of(Ramp.Dark, 1), u - 2.4, u - 1, v - 0.5, v + 0.5, z + 4.8, z + 6);
        }

        static void KitchenToaster(HomeBrush b, double u, double v, double z, Ramp body)
        {
            KBox(b, RMat.Of(Ramp.Dark, 2), u - 3, u + 3, v - 1.7, v + 1.7, z, z + 0.8);                            // its feet
            KBox(b, RMat.Of(body), u - 3.3, u + 3.3, v - 2, v + 2, z + 0.8, z + 4.4);
            KBox(b, RMat.Of(Ramp.White), u - 2.7, u + 2.7, v - 1.5, v + 1.5, z + 4.4, z + 5.2);                    // the chrome top
            KBox(b, RMat.Of(Ramp.Sand), u - 1.9, u + 1.9, v - 0.6, v + 0.6, z + 5.2, z + 7);                       // a slice of bread: crumb
            KBox(b, RMat.Of(Ramp.Wood, 1), u - 1.9, u + 1.9, v - 0.6, v + 0.6, z + 7, z + 7.9);                    // and crust
            KBox(b, RMat.Of(Ramp.Dark, 2), u + 3.3, u + 4.3, v - 0.7, v + 0.7, z + 2.2, z + 3.4);                  // the lever
            new KitchenPen(b.S).Fill(KitchenFaceFront, v + 2, u - 1.8, u - 0.6, z + 1.8, z + 3, K(Ramp.White, 3));        // the dial
        }

        static void KitchenFruit(HomeBrush b, double u, double v, double z, Ramp bowl)
        {
            KRound(b, RMat.Of(bowl), 'z', u, v, z, 2.2, 1.8, 3.6, 12);
            KBall(b, RMat.Of(Ramp.Yellow), u + 1.5, v - 0.9, z + 3.1, 1.6);
            KBall(b, RMat.Of(Ramp.Green), u - 0.2, v - 1.3, z + 3.6, 1.5);
            KBall(b, RMat.Of(Ramp.Red), u - 1.5, v + 0.5, z + 3.1, 1.7);
            KBall(b, RMat.Of(Ramp.Orange), u + 0.8, v + 1.2, z + 3, 1.6);
        }

        static void KitchenCoffee(HomeBrush b, double u, double v, double z, Ramp body)
        {
            KBox(b, RMat.Of(body), u - 2.6, u + 2.6, v - 2.2, v + 0.2, z, z + 7.4);             // the tower
            KBox(b, RMat.Of(body), u - 2.6, u + 2.6, v + 0.2, v + 2.4, z + 4.8, z + 7.4);        // the head
            KBox(b, RMat.Of(Ramp.Steel), u - 2.6, u + 2.6, v + 0.2, v + 2.8, z, z + 1);          // the drip tray
            KRound(b, RMat.Of(body == Ramp.White ? Ramp.Red : Ramp.White), 'z', u, v + 1.5, z + 1, 2.4, 1.1, 1.3, 8);
            KBox(b, RMat.Of(Ramp.Dark, 2), u - 0.7, u + 0.7, v + 0.9, v + 2.1, z + 3.8, z + 4.8);
            KBox(b, RMat.Of(Ramp.Steel), u - 1.8, u + 1.8, v + 2.4, v + 2.8, z + 5.6, z + 6.6);  // the panel
        }

        static void KitchenHerbs(HomeBrush b, double u, double v, double z)
        {
            KRound(b, RMat.Of(Ramp.Terra), 'z', u, v, z, 2.4, 1.3, 1.9, 8);
            KRound(b, RMat.Of(Ramp.Terra, 1), 'z', u, v, z + 2.4, 0.8, 2.1, 2.1, 8);
            RMat leaf = RMat.Leaf(Ramp.Leaf);
            KBall(b, leaf, u - 0.9, v, z + 4.4, 1.7); KBall(b, leaf, u + 0.9, v - 0.3, z + 5, 1.6); KBall(b, leaf, u + 0.1, v + 0.4, z + 5.9, 1.3);
        }

        // plates drying in a wire rack
        static void KitchenRack(HomeBrush b, double u, double v, double z)
        {
            KBox(b, RMat.Of(Ramp.Steel, -1), u - 2.4, u + 2.4, v - 2.2, v + 2.2, z, z + 0.8);
            for (int n = 0; n < 3; n++)          // three thin plates on edge, white and coloured in turn, so that they can be told apart
                KRound(b, RMat.Of(n == 1 ? Ramp.Blue : Ramp.White), 'u', v, z + 2.8, u - 2.1 + n * 1.8, 0.7, 2.3, 2.3, 12);
            KBox(b, RMat.Of(Ramp.Steel, -1), u - 2.4, u - 1.9, v + 1.7, v + 2.2, z, z + 2.6);
            KBox(b, RMat.Of(Ramp.Steel, -1), u + 1.9, u + 2.4, v + 1.7, v + 2.2, z, z + 2.6);
        }

        const int OnNothing = 0, OnKnives = 1, OnCanisters = 2, OnKettle = 3, OnFruit = 4, OnCoffee = 5, OnBoard = 6, OnToaster = 7, OnHerbs = 8;

        // what stands on a counter, by its style (two rounds of eight): one thing at most, and often none, so that each is seen for what it is
        static readonly int[] KitchenOnCounter = { OnKnives, OnNothing, OnKettle, OnNothing, OnToaster, OnFruit, OnNothing, OnBoard,
                                                   OnCanisters, OnNothing, OnNothing, OnCoffee, OnNothing, OnBoard, OnHerbs, OnNothing };

        static void KitchenOnTop(HomeBrush b, KitchenLook look, int what)
        {
            double z = RunH;
            Ramp enamel = look.Enamel == Ramp.Dark ? Ramp.White : look.Enamel;
            switch (what)
            {
                case OnKnives: KitchenKnives(b, look, 4.4, 3.6, z); break;
                case OnCanisters: KitchenCanisters(b, look, z); break;
                case OnKettle: KitchenKettle(b, 6, 4.4, z, KitchenSeen(look, enamel)); break;
                case OnFruit: KitchenFruit(b, 6, 5, z, KitchenSeen(look, Ramp.Cream)); break;
                case OnCoffee: KitchenCoffee(b, 5.6, 3.6, z, KitchenSeen(look, look.Appliance == Ramp.White ? Ramp.Red : look.Appliance)); break;
                case OnBoard: KitchenBoard(b, look, 6, 5, z); break;
                case OnToaster: KitchenToaster(b, 5.6, 4.2, z, KitchenSeen(look, enamel)); break;
                case OnHerbs: KitchenHerbs(b, 4.4, 4, z); break;
            }
        }

        // ---------- the counter ----------

        // the shelves of an open counter: back board, sides, a shelf and what is kept there
        static void KitchenOpenShelves(HomeBrush b, KitchenPen pen, KitchenLook look, double w)
        {
            KitchenShade(b, w);
            KBox(b, Flat(Ramp.Dark, 1), -Bleed, w + Bleed, 0, 8, 0, Kick);
            KBox(b, Flat(look.Front, -1), -Bleed, w + Bleed, 0, 2, Kick, TopLow);                   // the back of the niche
            KBox(b, Flat(look.Front), -Bleed, 1, 2, FaceV, Kick, TopLow);
            KBox(b, Flat(look.Front), w - 1, w + Bleed, 2, FaceV, Kick, TopLow);
            KBox(b, Flat(look.Front), 1, w - 1, 2, FaceV, Kick, Kick + 1);
            KBox(b, Flat(look.Front), 1, w - 1, 2, FaceV, 7, 8);
            KBox(b, Flat(look.Front), 1, w - 1, 2, FaceV, TopLow - 1, TopLow);
            // a basket and pots below, jars and plates above
            KBox(b, RMat.Of(Ramp.Sand, -1), 2, 6, 4, 8.4, Kick + 1, Kick + 3.6);
            pen.Paint(KitchenFaceFront, 8.4, 2, 6, Kick + 1, Kick + 3.6, delegate(double a, double z) { return z >= Kick + 2.6 ? K(Ramp.Wood, 3) : ((int)Math.Floor(z - Kick) % 2 == 0 ? K(Ramp.Wood, 2) : K(Ramp.Sand, 1)); });
            KRound(b, RMat.Of(Ramp.Steel), 'z', 8.6, 6, Kick + 1, 2.6, 1.9, 1.9, 8);
            KBox(b, RMat.Of(Ramp.Dark, 2), 10.2, 11, 5.6, 6.4, Kick + 2.4, Kick + 3.2);
            KRound(b, RMat.Of(Ramp.White), 'z', 3.4, 6.4, 8, 1.4, 2, 2, 10);
            KRound(b, RMat.Of(Ramp.Brick), 'z', 7, 6, 8, 2.6, 1.1, 1.1, 8);
            KRound(b, RMat.Of(Ramp.Yellow), 'z', 9.4, 6, 8, 2.0, 1.0, 1.0, 8);
            pen.Paint(KitchenFaceFront, FaceV, 0, w, Kick, TopLow, delegate(double a, double z) { return z >= TopLow - 0.9 || z < Kick + 0.9 ? K(look.Front, pen.Tone(KitchenFaceFront)) : -1; });
        }

        static void PaintKitchenCounter(HomeBrush b, KitchenLook look)
        {
            const double w = 12;
            KitchenPen pen = new KitchenPen(b.S);
            int s = b.Style;
            bool open = s == 4;
            if (open) KitchenOpenShelves(b, pen, look, w);
            else
            {
                KitchenCarcass(b, look, w);
                bool towel = s == 5 && pen.Sees(KitchenFaceFront);     // a tea towel over the door (added first, so the door is not painted over it)
                if (towel) KBox(b, RMat.Of(b.Colors.Accent == Ramp.Dark ? Ramp.Red : b.Colors.Accent), 3, 7, FaceV, FaceV + 1, 4, 9);
                switch (s)
                {
                    case 1: case 7:                     // three drawers
                        KitchenLeaf(pen, FaceV, 0, w, 9, TopLow, look, PullDrawer);
                        KitchenLeaf(pen, FaceV, 0, w, 6, 9, look, PullDrawer);
                        KitchenLeaf(pen, FaceV, 0, w, Kick, 6, look, PullDrawer);
                        break;
                    case 2: case 6:                     // two tall doors
                        KitchenLeaf(pen, FaceV, 0, w / 2, Kick, TopLow, look, PullRight);
                        KitchenLeaf(pen, FaceV, w / 2, w, Kick, TopLow, look, PullLeft);
                        break;
                    case 3:                             // a drawer over two doors
                        KitchenLeaf(pen, FaceV, 0, w, 9, TopLow, look, PullDrawer);
                        KitchenLeaf(pen, FaceV, 0, w / 2, Kick, 9, look, PullRight);
                        KitchenLeaf(pen, FaceV, w / 2, w, Kick, 9, look, PullLeft);
                        break;
                    default:                            // a drawer over one door
                        KitchenLeaf(pen, FaceV, 0, w, 9, TopLow, look, PullDrawer);
                        KitchenLeaf(pen, FaceV, 0, w, Kick, 9, look, s == 5 ? PullLeft : PullRight);
                        break;
                }
                KitchenCarcassSides(pen, look, w);
                if (towel) pen.Paint(KitchenFaceFront, FaceV + 1, 3, 7, 4, 9, delegate(double a, double z) { return z < 5 || (z >= 6 && z < 7) ? K(Ramp.White, 3) : -1; });
            }
            KitchenTopSlab(b, look, -Bleed, w + Bleed, 0, RunD);
            KitchenOnTop(b, look, KitchenOnCounter[s % 8 + 8 * ((b.Seed % 16) / 8)]);
            KitchenUpstand(b, pen, look, w);
            KitchenTopFace(pen, look, w, RunD, null, s);
        }

        // ---------- the cooker ----------

        // where the burners are on a hob (u, v, radius): two large and two small, the small ones at the back
        static readonly double[][] KitchenBurners = { new[] { 3.4, 6.6, 1.9 }, new[] { 8.8, 6.8, 1.4 }, new[] { 3.2, 2.8, 1.4 }, new[] { 8.6, 2.8, 1.9 } };

        static void KitchenHob(KitchenPen pen, double z, int kind, bool on, Ramp plate)
        {
            pen.Paint(KitchenFaceTop, z, 0.6, 11.4, 0.8, 9.2, delegate(double u, double v)
            {
                for (int n = 0; n < KitchenBurners.Length; n++)
                {
                    double du = u - KitchenBurners[n][0], dv = v - KitchenBurners[n][1], r = KitchenBurners[n][2], d = Math.Sqrt(du * du + dv * dv);
                    if (kind == 1)                       // black glass with rings
                    {
                        if (Math.Abs(d - r) < 0.55) return on && n == 0 ? 0xFF6A30 : K(Ramp.Stone, 2);
                        if (on && n == 0 && d < r) return 0xB83018;
                        continue;
                    }
                    // a gas burner: the cap in the middle and the iron cross over it
                    if (d < 0.85) return K(Ramp.Stone, 1);
                    if ((Math.Abs(du) < 0.55 && Math.Abs(dv) < r) || (Math.Abs(dv) < 0.55 && Math.Abs(du) < r)) return K(Ramp.Dark, 1);
                }
                // the glass has a steel trim and a slanting glint
                if (kind == 1 && (u < 1.4 || u >= 10.6 || v < 1.6 || v >= 8.4)) return K(Ramp.Steel, 3);
                if (kind == 1) return Math.Abs(u - v - 3.5) < 0.6 ? K(Ramp.Dark, 3) : K(Ramp.Dark, 0);
                return u < 1.4 || u >= 10.6 || v < 1.6 || v >= 8.4 ? K(plate, 2) : K(plate, 3);
            });
        }

        // the pan on the first burner and what is cooking: only while somebody cooks
        static void KitchenPot(HomeBrush b, KitchenPen pen, double z, bool gas, Ramp pot)
        {
            double u = KitchenBurners[0][0], v = KitchenBurners[0][1];
            if (gas) for (int k = 0; k < 10; k++)
                {
                    double a = k * Math.PI / 5;
                    KBox(b, RMat.Lamp(k % 2 == 0 ? 0x58B8FF : 0x2870F0), u + 2.5 * Math.Cos(a) - 0.5, u + 2.5 * Math.Cos(a) + 0.5, v + 2.5 * Math.Sin(a) - 0.5, v + 2.5 * Math.Sin(a) + 0.5, z, z + 1);
                }
            KRound(b, RMat.Of(pot), 'z', u, v, z + 0.6, 3.4, 2.1, 2.3, 10);
            KBox(b, RMat.Of(Ramp.Dark, 1), u - 3.4, u - 2, v - 0.5, v + 0.5, z + 2.8, z + 3.8);
            KBox(b, RMat.Of(Ramp.Dark, 1), u + 2, u + 3.4, v - 0.5, v + 0.5, z + 2.8, z + 3.8);
            KRound(b, RMat.Of(Ramp.Brick), 'z', u, v, z + 4, 0.4, 1.8, 1.8, 10);                  // what is in it
            KBox(b, RMat.Of(Ramp.Wood, 1), u + 0.2, u + 1, v - 1.2, v - 0.4, z + 4.4, z + 7);       // the spoon
            // a frying pan on the back burner
            double fu = KitchenBurners[3][0], fv = KitchenBurners[3][1];
            KRound(b, RMat.Of(Ramp.Dark, 2), 'z', fu, fv, z + 0.3, 1.2, 1.9, 2.3, 10);
            KBox(b, RMat.Of(Ramp.Wood, -1), fu + 2, fu + 4.4, fv - 0.5, fv + 0.5, z + 0.8, z + 1.6);
            KRound(b, RMat.Of(Ramp.White), 'z', fu, fv, z + 1.5, 0.3, 1.5, 1.5, 10);                // an egg
            KBall(b, RMat.Of(Ramp.Yellow), fu, fv, z + 1.9, 0.7);
            // seen from behind, the steam is part of the picture (towards the viewer it is drawn moving, under the picture)
            if (!pen.Sees(KitchenFaceFront))
            {
                RMat steam = RMat.Fix(0xE8ECF4); steam.Soft = true; steam.NoOutline = true;
                KBall(b, steam, u - 0.6, v, z + 7, 0.9); KBall(b, steam, u + 0.7, v, z + 9.4, 0.8); KBall(b, steam, u - 0.2, v, z + 11.6, 0.65);
            }
        }

        // the front of an oven: the handle, the window and what is behind it
        static void KitchenOvenDoor(KitchenPen pen, double v, Ramp body, bool on, double z0, double z1)
        {
            int t = pen.Tone(KitchenFaceFront);
            bool dark = body == Ramp.Dark || body == Ramp.Slate;
            pen.Paint(KitchenFaceFront, v, 0, 12, z0, z1, delegate(double a, double z)
            {
                if (a < 1 || z >= z1 - 1 || z < z0 + 1) return dark ? K(Ramp.Steel, 1) : K(body, t - 1);
                if (z >= z1 - 2 && a >= 2 && a < 10) return K(Ramp.White, 3);                              // the bar of the handle
                double wz1 = z1 - 2, wz0 = z0 + 1;
                if (a >= 2 && a < 10 && z >= wz0 && z < wz1)
                {
                    if (on)
                    {
                        if (z < wz0 + 1) return 0x5A2A10;                                                    // the tray
                        if (z < wz0 + 2 && a >= 4 && a < 8) return 0x8A4A18;                                  // what bakes
                        return a >= 3 && a < 9 && z < wz1 - 0.5 ? 0xFFB040 : 0xE07820;
                    }
                    if (z >= wz1 - 1) return K(Ramp.Dark, 0);                                              // the shade of the handle
                    if (((int)Math.Floor(a) + (int)Math.Floor(z)) % 5 == 0 && a < 7) return K(Ramp.Steel, 2);
                    return K(Ramp.Dark, 2);
                }
                return K(body, t);
            });
        }

        static void KitchenKnobs(KitchenPen pen, double v, double z, Ramp knob, Ramp cap, double[] at, bool on)
        {
            for (int n = 0; n < at.Length; n++)
            {
                double a = at[n];
                pen.Fill(KitchenFaceFront, v, a, a + 1, z, z + 1, on && n == 0 ? 0xFF7040 : K(knob, 3));
                pen.Fill(KitchenFaceFront, v, a, a + 1, z - 1, z, K(cap, 0));
            }
        }

        static void PaintKitchenStove(HomeBrush b, KitchenLook look)
        {
            const double w = 12;
            KitchenPen pen = new KitchenPen(b.S);
            bool on = (b.State & 1) != 0;
            int s = b.Style, t = pen.Tone(KitchenFaceFront);
            if (s == 2) { PaintKitchenRange(b, pen, look, on); return; }
            Ramp body = s == 3 ? Ramp.Steel : look.Appliance;
            KitchenShade(b, w);
            KBox(b, Flat(Ramp.Dark, 1), -Bleed, w + Bleed, 0, 8, 0, Kick);
            KBox(b, Flat(body), -Bleed, w + Bleed, 0, FaceV, Kick, TopLow);
            // the control panel
            Ramp panel = s == 1 ? Ramp.Dark : (body == Ramp.Dark ? Ramp.Slate : Ramp.Steel);
            pen.Paint(KitchenFaceFront, FaceV, 0, w, 9, TopLow, delegate(double a, double z)
            {
                if (a < 1) return K(body, t - 1);
                if (z >= TopLow - 1 || z < 10) return K(panel, 1);
                return K(panel, panel == Ramp.Dark ? 2 : t);
            });
            if (s == 1)
            {
                pen.Fill(KitchenFaceFront, FaceV, 4, 8, 10, 11, on ? 0x50E090 : K(Ramp.Dark, 0));               // a display
                pen.Fill(KitchenFaceFront, FaceV, 2, 3, 10, 11, K(Ramp.Steel, 3)); pen.Fill(KitchenFaceFront, FaceV, 9, 10, 10, 11, K(Ramp.Steel, 3));
            }
            else KitchenKnobs(pen, FaceV, 10, Ramp.White, Ramp.Dark, s == 3 ? new[] { 1.0, 3, 5, 7, 9 } : new[] { 2.0, 4, 7, 9 }, on);
            KitchenOvenDoor(pen, FaceV, body, on, Kick, 9);
            KitchenCarcassSides(pen, look.With(body), w);
            // the hob in the worktop
            KitchenTopSlab(b, look, -Bleed, w + Bleed, 0, RunD);
            if (on) KitchenPot(b, pen, RunH, s != 1, look.Enamel == Ramp.Dark ? Ramp.Steel : look.Enamel);
            else if (s == 3) KitchenKettle(b, KitchenBurners[3][0] - 0.4, KitchenBurners[3][1] + 0.8, RunH, look.Enamel == Ramp.Dark ? Ramp.White : look.Enamel);
            KitchenUpstand(b, pen, look, w);
            KitchenTopFace(pen, look, w, RunD, delegate(double u, double v) { return u >= 0.6 && u < 11.4 && v >= 0.8 && v < 9.2; }, 3);
            KitchenHob(pen, RunH, s == 1 ? 1 : 0, on, s == 3 ? Ramp.Steel : (look.Appliance == Ramp.Dark ? Ramp.Slate : Ramp.Steel));
        }

        // the free standing range of old kitchens: enamel, legs, a back panel with a dial, brass or chrome knobs
        static void PaintKitchenRange(HomeBrush b, KitchenPen pen, KitchenLook look, bool on)
        {
            const double w = 12;
            Ramp enamel = look.Enamel, trim = look.Handle == Ramp.Yellow ? Ramp.Yellow : Ramp.White;
            int t = pen.Tone(KitchenFaceFront);
            KitchenShade(b, w);
            foreach (double u in new[] { 0.2, 10.6 }) foreach (double v in new[] { 0.5, 7.6 }) KBox(b, RMat.Of(Ramp.Dark, 2), u, u + 1.2, v, v + 1.2, 0, 2);
            KBox(b, RMat.Of(enamel), 0, w, 0, FaceV, 1.6, 12.8);
            KBox(b, RMat.Of(trim), 0, w, 0, FaceV + 0.8, 12.8, RunH);                                   // the rim of the top
            KitchenOvenDoor(pen, FaceV, enamel, on, 3, 9);
            pen.Paint(KitchenFaceFront, FaceV, 0, w, 9, 12.8, delegate(double a, double z) { return z >= 12 || z < 10 ? K(enamel, t - 1) : K(enamel, t + 1); });
            KitchenKnobs(pen, FaceV, 11, trim, Ramp.Dark, new[] { 2.0, 4, 7, 9 }, on);
            // the back panel with a dial
            KBox(b, RMat.Of(enamel), 0, w, 0, 1, RunH, RunH + 5);
            KBox(b, RMat.Of(trim), -0.2, w + 0.2, 0, 1.2, RunH + 5, RunH + 6);
            pen.Paint(KitchenFaceFront, 1, 0, w, RunH + 1, RunH + 5, delegate(double a, double z)
            {
                double du = a - 6, dz = z - (RunH + 3), d = du * du + dz * dz * 1.4;
                if (d < 1.2) return K(Ramp.Dark, 1);
                if (d < 4.4) return K(Ramp.White, 3);
                return z >= RunH + 2 && z < RunH + 3 && (a < 3 || a >= 9) ? K(trim, 3) : -1;
            });
            foreach (int face in new[] { KitchenFaceRight, KitchenFaceLeft })
                pen.Paint(face, face == KitchenFaceRight ? w : 0, 1, FaceV - 1, 4, 11, delegate(double v, double z) { return z < 5 || z >= 10 ? K(enamel, pen.Tone(face) - 1) : -1; });
            pen.Paint(KitchenFaceBack, 0, 2, w - 2, 4, 11, delegate(double a, double z)
            {
                if (z >= 8 && a >= 3 && a < w - 3) return ((int)Math.Floor(z)) % 2 == 0 ? K(Ramp.Dark, 3) : -1;
                return z < 5 ? K(Ramp.Dark, 3) : -1;
            });
            if (on) KitchenPot(b, pen, RunH, true, Ramp.Steel);
            else KitchenKettle(b, KitchenBurners[3][0] - 0.4, KitchenBurners[3][1] + 0.4, RunH, trim == Ramp.Yellow ? Ramp.Orange : Ramp.Steel);
            KitchenHob(pen, RunH, 0, on, enamel);
        }

        // ---------- the sink ----------

        const double SinkW = 14, BowlFloor = 11;

        static void PaintKitchenSink(HomeBrush b, KitchenLook look)
        {
            const double w = SinkW;
            KitchenPen pen = new KitchenPen(b.S);
            bool on = (b.State & 1) != 0;
            int s = b.Style, t = pen.Tone(KitchenFaceFront);
            // the bowls: u0, u1, v0, v1
            double[][] bowls = s == 1 ? new[] { new[] { 1.0, 6.5, 2.0, 8.5 }, new[] { 7.5, 13.0, 2.0, 8.5 } }
                             : s == 2 ? new[] { new[] { 2.0, 12.0, 2.0, 8.8 } }
                             : s == 3 ? new[] { new[] { 5.5, 13.0, 2.0, 8.5 } }
                             : new[] { new[] { 1.0, 8.5, 2.0, 8.5 } };
            // the fireclay of a farmhouse sink is cream where the doors are white, so that it stands apart from them
            Ramp clay = look.Front == Ramp.White ? Ramp.Cream : Ramp.White;
            // the stone sink is grey on a pale worktop and white on a dark one, so that its edge is always seen
            Ramp stone = KitchenDarkTop(look) ? Ramp.White : Ramp.Stone;
            Ramp basin = s == 2 ? clay : (s == 3 ? stone : Ramp.Steel);
            KitchenShade(b, w);
            KBox(b, Flat(Ramp.Dark, 1), -Bleed, w + Bleed, 0, 8, 0, Kick);
            KBox(b, Flat(look.Front), -Bleed, w + Bleed, 0, FaceV, Kick, BowlFloor);
            // the worktop and the carcass above the floor of the bowls, built round the holes
            List<double> cuts = new List<double>();
            cuts.Add(-Bleed);
            foreach (double[] bw in bowls) { cuts.Add(bw[0]); cuts.Add(bw[1]); }
            cuts.Add(w + Bleed);
            double v0 = bowls[0][2], v1 = bowls[0][3];
            for (int k = 0; k < cuts.Count; k += 2)                             // between and beside the bowls
            {
                KBox(b, Flat(look.Front), cuts[k], cuts[k + 1], v0, Math.Min(v1, FaceV), BowlFloor, TopLow);
                KitchenTopSlab(b, look, cuts[k], cuts[k + 1], v0, v1);
            }
            KBox(b, Flat(look.Front), -Bleed, w + Bleed, 0, v0, BowlFloor, TopLow);
            KitchenTopSlab(b, look, -Bleed, w + Bleed, 0, v0);
            KBox(b, Flat(look.Front), -Bleed, w + Bleed, v1, Math.Max(v1, FaceV), BowlFloor, TopLow);
            KitchenTopSlab(b, look, -Bleed, w + Bleed, v1, RunD);
            // the tap: an upright, a neck over the bowl and the spout; a lever beside it
            double tu = s == 3 ? 9.5 : (s == 2 ? 7 : (s == 1 ? 7 : 5));
            Ramp metal = look.Tap == Ramp.Steel || (look.Tap == Ramp.Dark && (s == 3 || KitchenDarkTop(look))) ? Ramp.White : look.Tap;       // chrome is bright
            RMat tap = RMat.Of(metal, metal == Ramp.Dark ? 1 : (metal == Ramp.Yellow ? -1 : 0));
            KBox(b, tap, tu - 1, tu + 1, 0.4, 2.2, RunH, RunH + 1.4);
            KBox(b, tap, tu - 0.5, tu + 0.5, 0.8, 1.8, RunH + 1.4, RunH + 7.4);
            KBox(b, tap, tu - 0.5, tu + 0.5, 1.8, 5.4, RunH + 6.4, RunH + 7.4);
            KBox(b, tap, tu - 0.5, tu + 0.5, 4.4, 5.4, RunH + 5, RunH + 6.4);
            KBox(b, tap, tu + 0.5, tu + 2.4, 0.8, 1.8, RunH + 2.4, RunH + 3.2);
            if (on)
            {
                KBox(b, RMat.Lamp(0xCFEAFF), tu - 0.4, tu + 0.4, 4.5, 5.3, BowlFloor, RunH + 5);
                
            }
            // soap on the rim, plates in a drainer
            double su = s == 3 ? 5.6 : (s == 2 || s == 1 ? 11 : 11.6);
            KRound(b, RMat.Of(b.Colors.Accent == Ramp.Dark ? Ramp.Sea : b.Colors.Accent), 'z', su, 1.4, RunH, 3, 1.1, 1.1, 8);
            KBox(b, RMat.Of(Ramp.White), su - 0.5, su + 0.5, 1, 2.4, RunH + 3, RunH + 4.2);
            if (s == 0 && (b.Seed % 16) / 4 % 2 == 0) KitchenRack(b, 11.8, 5.2, RunH);
            if (s == 2) KBox(b, RMat.Of(clay), 1, 13, FaceV - 0.2, RunD, 7, RunH);       // the apron of a farmhouse sink
            // the fronts below
            if (s == 2)
            {
                KitchenLeaf(pen, FaceV, 0, w / 2, Kick, 7, look, PullRight);
                KitchenLeaf(pen, FaceV, w / 2, w, Kick, 7, look, PullLeft);
            }
            else
            {
                pen.Paint(KitchenFaceFront, FaceV, 0, w, 10, TopLow, delegate(double a, double z) { return a < 1 || z >= TopLow - 1 ? K(look.Front, t - 1) : K(look.Front, t); });
                KitchenLeaf(pen, FaceV, 0, w / 2, Kick, 10, look, PullRight);
                KitchenLeaf(pen, FaceV, w / 2, w, Kick, 10, look, PullLeft);
            }
            KitchenCarcassSides(pen, look, w);
            // the worktop round the holes
            Func<double, double, bool> hole = delegate(double u, double v)
            {
                foreach (double[] bw in bowls) if (u >= bw[0] - 1 && u < bw[1] + 1 && v >= bw[2] - 1 && v < bw[3] + 1 && v < 9) return true;
                return false;
            };
            KitchenTopFace(pen, look, w, RunD, hole, 5);
            // inside the bowls: walls, floor, rim and drain
            foreach (double[] bw in bowls)
            {
                double a0 = bw[0], a1 = bw[1], c0 = bw[2], c1 = bw[3];
                // a stone bowl, grey or white, is a clearly darker hole inside its pale rim
                bool grey = basin == Ramp.Stone, white = s == 3 && !grey;
                int wallL = grey ? K(Ramp.Stone, 0) : K(basin, white ? 0 : 1);
                int wallR = grey ? K(Ramp.Dark, 3) : (white ? K(Ramp.Stone, 1) : K(basin, 0));
                int floor = K(basin, grey || white ? 1 : 2);
                int water = K(Ramp.Water, 2), waterLight = K(Ramp.Water, 3);
                pen.Paint(KitchenFaceTop, BowlFloor, a0, a1, c0, c1, delegate(double u, double v)
                {
                    double cu = (a0 + a1) / 2, cv = (c0 + c1) / 2;
                    if (on)
                    {
                        double d = Math.Sqrt((u - cu) * (u - cu) + (v - 4.8) * (v - 4.8));
                        if (d < 1.2) return K(Ramp.White, 3);
                        if (Math.Abs(d - 2.6) < 0.45) return waterLight;
                        return water;
                    }
                    if (Math.Abs(u - cu) < 0.9 && Math.Abs(v - cv) < 0.9) return K(Ramp.Dark, 2);       // the drain
                    if (Math.Abs(u - cu) < 1.8 && Math.Abs(v - cv) < 1.8) return K(basin, basin == Ramp.White && !white ? 2 : (white ? 0 : 1));
                    return floor;
                });
                foreach (double[] side in new[] { new[] { (double)KitchenFaceFront, c0 }, new[] { (double)KitchenFaceBack, c1 }, new[] { (double)KitchenFaceRight, a0 }, new[] { (double)KitchenFaceLeft, a1 } })
                {
                    int face = (int)side[0];
                    bool along = face == KitchenFaceFront || face == KitchenFaceBack;
                    int col = pen.Tone(face) >= 2 ? wallL : wallR;
                    pen.Paint(face, side[1], along ? a0 : c0, along ? a1 : c1, BowlFloor, RunH, delegate(double a, double z)
                    {
                        if (z >= RunH - 1) return K(basin, 3);
                        if (on && z < BowlFloor + 1) return water;
                        return col;
                    });
                }
                pen.Paint(KitchenFaceTop, RunH, a0 - 1, a1 + 1, c0 - 1, Math.Min(9, c1 + 1), delegate(double u, double v)
                {
                    if (u >= a0 && u < a1 && v >= c0 && v < c1) return -1;
                    return K(basin, 3);
                });
            }
            if (s == 2)                                   // the face of the apron
            {
                pen.Paint(KitchenFaceFront, RunD, 1, 13, 7, RunH, delegate(double a, double z)
                {
                    if (z >= RunH - 1) return K(clay, 3);
                    if (z < 8) return K(clay, 0);
                    if (a < 2 || a >= 12) return K(clay, t - 1);
                    return K(clay, t);
                });
                pen.Paint(KitchenFaceFront, FaceV, 0, w, 6, 7, delegate(double a, double z) { return K(look.Front, 0); });      // its shadow on the doors
            }
            // the drainer beside a single bowl
            if (s == 0 || s == 3)
            {
                double d0 = s == 0 ? 9.8 : 0.6, d1 = s == 0 ? 13.4 : 4.4;
                Ramp drain = s == 3 ? stone : Ramp.Steel;
                pen.Paint(KitchenFaceTop, RunH, d0, d1, 1.6, 8.8, delegate(double u, double v)
                {
                    if (u < d0 + 0.5 || u >= d1 - 0.5 || v < 2.2 || v >= 8.2) return K(drain, 3);                 // its raised edge
                    return K(drain, (u - d0 + 0.5) % 2 < 0.9 ? (s == 3 ? 2 : 1) : (s == 3 ? 3 : 2));                                         // grooves running to the front
                });
            }
            KitchenUpstand(b, pen, look, w);
        }

        // ---------- the fridge ----------

        static void PaintKitchenFridge(HomeBrush b, KitchenLook look)
        {
            const double w = 12, d = 11, h = 30, face = 10;
            KitchenPen pen = new KitchenPen(b.S);
            int s = b.Style, t = pen.Tone(KitchenFaceFront);
            Ramp body = s == 1 ? look.Enamel : (s == 2 ? Ramp.Steel : (s == 4 ? look.Front : (look.Appliance == Ramp.Dark ? Ramp.Slate : (look.Appliance == Ramp.Steel ? Ramp.White : look.Appliance))));
            if (s == 1 && (body == Ramp.Dark || body == Ramp.Slate)) body = Ramp.Red;
            b.Shadow();
            if (s == 1) { PaintKitchenRetroFridge(b, pen, body); return; }
            KBox(b, RMat.Of(Ramp.Dark, 1), 0.5, w - 0.5, 0.5, face - 0.8, 0, 1.2);
            KBox(b, RMat.Of(body), 0, w, 0, face, 1.2, h);
            // the doors: where they part
            double split = s == 3 ? 21 : 11;
            // handles standing out of the doors
            bool pale = body == Ramp.White || body == Ramp.Cream;
            RMat grip = s == 4 && !pale ? RMat.Of(look.Handle) : (pale ? RMat.Of(Ramp.Slate) : RMat.Of(Ramp.White));
            if (s == 2)
            {
                KBox(b, grip, 3.4, 4.4, face, d, 9, 24);
                KBox(b, grip, 7.6, 8.6, face, d, 9, 24);
            }
            else if (s == 3)
            {
                KBox(b, grip, 1.8, 2.8, face, d, split + 2, h - 3);
                KBox(b, grip, 1.8, 2.8, face, d, 11, split - 2);
            }
            else
            {
                KBox(b, grip, w - 3, w - 2, face, d, split + 3, split + 13);
                KBox(b, grip, w - 3, w - 2, face, d, 3.8, split - 1.5);
            }
            pen.Paint(KitchenFaceFront, face, 0, w, 1.2, h, delegate(double a, double z)
            {
                if (z < 3) return ((int)Math.Floor(a)) % 2 == 0 && a >= 1 && a < w - 1 ? K(Ramp.Dark, 3) : K(body, t - 1);      // the grille at the foot
                if (a < 1 || a >= w - 1 || z >= h - 1) return K(body, t - 1);
                if (s == 2)                              // two doors side by side
                {
                    if (a >= 5 && a < 6) return K(Ramp.Dark, 2);
                    if (a >= 6 && a < 7) return K(body, t + 1);
                }
                else
                {
                    if (z >= split && z < split + 1) return K(Ramp.Dark, 3);
                    if (z >= split - 1 && z < split) return K(body, t + 1);
                }
                if (s == 4)                              // the fronts of the kitchen
                {
                    bool upper = z > split;
                    double z0 = upper ? split + 2 : 4, z1 = upper ? h - 2 : split - 2;
                    if (a >= 2 && a < w - 2 && z >= z0 && z < z1 && look.Door != DoorFlat && look.Door != DoorGroove)
                    {
                        if (a < 3 || z >= z1 - 1) return K(body, t - 1);
                        if (a >= w - 3 || z < z0 + 1) return K(body, t + 1);
                        if (look.Door == DoorBead && ((int)Math.Floor(a)) % 3 == 0) return K(body, t - 1);
                    }
                }
                if (a >= 1 && a < 2 && s != 4) return K(body, t + 1);
                return K(body, t);
            });
            if (s == 2)
            {
                // the water and ice hatch
                pen.Paint(KitchenFaceFront, face, 1, 3.2, 15, 22, delegate(double a, double z) { return z >= 21 ? K(Ramp.Dark, 3) : (z >= 20 ? K(Ramp.Water, 3) : (z < 16 ? K(Ramp.Steel, 1) : K(Ramp.Dark, 1))); });
            }
            // a drawing held by a magnet
            int k = b.Seed % 16;
            if (s == 0 || s == 3)
            {
                double mu = s == 3 ? 5 : 2.5, mz = s == 3 ? 15 : 21;
                pen.Fill(KitchenFaceFront, face, mu, mu + 4, mz - 5, mz, K(Ramp.White, 3));
                pen.Fill(KitchenFaceFront, face, mu + 1, mu + 3, mz - 4, mz - 2, K(k % 2 == 0 ? Ramp.Blue : Ramp.Green, 2));
                pen.Fill(KitchenFaceFront, face, mu + 1, mu + 3, mz, mz + 1, K(Ramp.Red, 3));
            }
            else if (s == 4)
            {
                for (int n = 0; n < 3; n++) pen.Fill(KitchenFaceFront, face, 3, w - 3, h - 4 - n * 1.5, h - 3.5 - n * 1.5, K(body, t - 1));
            }
            // the sides: the thickness of the doors; the back: the coils
            foreach (int side in new[] { KitchenFaceRight, KitchenFaceLeft })
            {
                int ts = pen.Tone(side);
                pen.Paint(side, side == KitchenFaceRight ? w : 0, 0, face, 1.2, h, delegate(double v, double z)
                {
                    if (v >= face - 1) return K(body, ts + 1);
                    if (v >= face - 2) return K(body, ts - 1);
                    if (s != 2 && z >= split && z < split + 1 && v >= face - 3) return K(body, ts - 1);
                    return -1;
                });
            }
            int tb = pen.Tone(KitchenFaceBack);
            pen.Paint(KitchenFaceBack, 0, 1, w - 1, 3, h - 3, delegate(double a, double z)
            {
                if (z < 8) return a >= 2 && a < w - 2 && z >= 4 ? K(Ramp.Dark, 2) : -1;
                if (a >= 2 && a < w - 2 && ((int)Math.Floor(z)) % 3 == 0 && z < h - 4) return K(Ramp.Dark, 3);
                return a < 2 || a >= w - 2 ? K(body, tb - 1) : -1;
            });
            if (s != 4 && k % 4 == 0) KitchenHerbs(b, 4.4, 5, h);          // a pot kept on top
        }

        // the fridge of the fifties: round shoulders, one tall door, a chrome lever
        static void PaintKitchenRetroFridge(HomeBrush b, KitchenPen pen, Ramp body)
        {
            const double w = 12, face = 10, h = 30;
            int t = pen.Tone(KitchenFaceFront);
            foreach (double u in new[] { 0.8, 10 }) foreach (double v in new[] { 1.0, 8 }) KBox(b, RMat.Of(Ramp.Steel), u, u + 1.2, v, v + 1.2, 0, 2);
            List<double> p = new List<double>();
            foreach (double v in new[] { 0.0, face })
                foreach (double[] c in new[] { new[] { 0.0, 3.0 }, new[] { 1.0, 1.6 }, new[] { w - 1, 1.6 }, new[] { w, 3.0 }, new[] { w, h - 3.2 }, new[] { w - 1, h - 1 }, new[] { w - 3.2, h }, new[] { 3.2, h }, new[] { 1.0, h - 1 }, new[] { 0.0, h - 3.2 } })
                { p.Add(c[0]); p.Add(v); p.Add(c[1]); }
            KHull(b, RMat.Of(body), p.ToArray());
            KBox(b, RMat.Of(Ramp.White), 7, 11, face, face + 1, 18, 19.6);                    // the lever
            KBox(b, RMat.Of(Ramp.Steel), 9.8, 11, face, face + 1, 14, 19.6);
            KBox(b, RMat.Of(Ramp.White), 8, 11, face, face + 1, 24.4, 25.6);
            pen.Paint(KitchenFaceFront, face, 1, w - 1, 2.6, h - 2, delegate(double a, double z)
            {
                if (z >= 22 && z < 23) return K(Ramp.Dark, 3);                      // the freezer door
                if (z >= 21 && z < 22) return K(body, t + 1);
                if (a < 2) return K(body, t + 1);
                if (a >= w - 2) return K(body, t - 1);
                if (z >= 4 && z < 5 && a >= 2 && a < w - 2) return K(Ramp.White, 3);        // a chrome band at the foot
                if (z >= h - 4 && z < h - 3 && a >= 4 && a < 8) return K(Ramp.White, 3);    // the badge
                return K(body, t);
            });
            foreach (int side in new[] { KitchenFaceRight, KitchenFaceLeft })
                pen.Paint(side, side == KitchenFaceRight ? w : 0, face - 2, face - 1, 4, h - 5, delegate(double v, double z) { return K(body, pen.Tone(side) - 1); });
            int tb = pen.Tone(KitchenFaceBack);
            pen.Paint(KitchenFaceBack, 0, 2, w - 2, 5, h - 6, delegate(double a, double z) { return ((int)Math.Floor(z)) % 3 == 0 ? K(Ramp.Dark, 3) : (a < 3 || a >= w - 3 ? K(body, tb - 1) : -1); });
        }

        // ---------- the dishwasher ----------

        static void PaintKitchenDishwasher(HomeBrush b, KitchenLook look)
        {
            const double w = 10;
            KitchenPen pen = new KitchenPen(b.S);
            int s = b.Style, t = pen.Tone(KitchenFaceFront);
            Ramp body = s == 0 ? look.Front : (s == 1 ? Ramp.Steel : Ramp.White);
            Ramp panel = s == 2 ? Ramp.Stone : Ramp.Dark;
            KitchenShade(b, w);
            KBox(b, Flat(Ramp.Dark, 1), -Bleed, w + Bleed, 0, 8, 0, Kick);
            KBox(b, Flat(body), -Bleed, w + Bleed, 0, FaceV, Kick, TopLow);
            KBox(b, RMat.Of(KitchenPale(body) || body == Ramp.Steel ? Ramp.Slate : Ramp.White), 1.4, w - 0.6, FaceV, FaceV + 0.9, 6, 7.2);      // the handle
            pen.Paint(KitchenFaceFront, FaceV, 0, w, Kick, TopLow, delegate(double a, double z)
            {
                if (a < 1 || z >= TopLow - 1) return KitchenGap(body, t);
                if (z >= 8) return K(panel, panel == Ramp.Dark ? 2 : 1);                  // the control panel
                if (z >= 7) return KitchenShadow(body, t);
                if (z >= 5 && z < 6) return KitchenShadow(body, t);                       // what the handle casts
                if (a < 2) return K(body, t + 1);
                if (s != 0 && z >= Kick + 1 && z < Kick + 2 && a >= 3 && a < w - 2) return K(Ramp.Dark, 3);          // the vent
                if (z < Kick + 1) return KitchenShadow(body, t);
                return K(body, t);
            });
            pen.Fill(KitchenFaceFront, FaceV, 2, 4, 9, 10, 0x50E090);                             // the lamp
            pen.Fill(KitchenFaceFront, FaceV, 5, 8, 9, 10, K(Ramp.Water, 3));                     // the time left
            KitchenCarcassSides(pen, look.With(body), w);
            KitchenTopSlab(b, look, -Bleed, w + Bleed, 0, RunD);
            int k = (b.Seed % 16) % 4;
            if (k == 0) KitchenRack(b, 5, 4, RunH);
            else if (k == 2) KitchenHerbs(b, 4, 4, RunH);
            KitchenUpstand(b, pen, look, w);
            KitchenTopFace(pen, look, w, RunD, null, 7);
        }

        // ---------- the island ----------

        static void PaintKitchenIsland(HomeBrush b, KitchenLook look)
        {
            const double w = 24, d = 14, face = 13, back = 4;
            KitchenPen pen = new KitchenPen(b.S);
            int s = b.Style, t = pen.Tone(KitchenFaceFront);
            bool on = (b.State & 1) != 0;
            b.S.Shadow(w / 2, d / 2 + 1, w / 2 + 0.6, d / 2);
            if (s == 3)                                        // a butcher's table on legs with a shelf below
            {
                foreach (double u in new[] { 0.6, w - 2.6 }) foreach (double v in new[] { 1.0, face - 2 }) KBox(b, b.Wood, u, u + 2, v, v + 2, 0, TopLow);
                KBox(b, b.Wood, 1.4, w - 1.4, 1.8, face - 0.8, 3, 4.2);
                KBox(b, b.WoodDark, 2.6, w - 2.6, face - 2, face - 0.8, 9, TopLow);
                KBox(b, b.WoodDark, 2.6, w - 2.6, 1.4, 2.6, 9, TopLow);
                KBox(b, b.WoodDark, 1, 2.2, 3, face - 2, 9, TopLow); KBox(b, b.WoodDark, w - 2.2, w - 1, 3, face - 2, 9, TopLow);
                KBox(b, RMat.Of(Ramp.Sand, -1), 3.5, 10, 4, 11, 4.2, 8);                               // a basket
                pen.Paint(KitchenFaceFront, 11, 3.5, 10, 4.2, 8, delegate(double a, double z) { return z >= 7 ? K(Ramp.Sand, 2) : (((int)Math.Floor(a) + (int)Math.Floor(z)) % 2 == 0 ? K(Ramp.Wood, 2) : -1); });
                KRound(b, RMat.Of(Ramp.Steel), 'z', 14.5, 7, 4.2, 3.4, 2.6, 2.6, 10);
                KRound(b, RMat.Of(look.Enamel == Ramp.Dark ? Ramp.Terra : look.Enamel), 'z', 19.5, 7, 4.2, 2.4, 2.4, 2.8, 10);
                pen.Paint(KitchenFaceFront, face - 0.8, 2.6, w - 2.6, 9, TopLow, delegate(double a, double z) { return Math.Abs(a - w / 2) < 1.5 && z >= 10 && z < 11 ? K(look.Handle, 3) : -1; });
            }
            else
            {
                double e0 = s == 1 ? 1.4 : 0.8, e1 = w - e0;
                KBox(b, Flat(Ramp.Dark, 1), e0 + 0.6, e1 - 0.6, back + 0.6, face - 1, 0, Kick);
                double open = s == 2 ? 15 : e1;
                KBox(b, RMat.Of(look.Front), e0, open, back, face, Kick, TopLow);
                KitchenLeaf(pen, face, e0, e0 + (open - e0) / 2, 9, TopLow, look, PullDrawer);
                KitchenLeaf(pen, face, e0 + (open - e0) / 2, open, 9, TopLow, look, PullDrawer);
                if (s == 2)
                {
                    for (int n = 0; n < 2; n++) KitchenLeaf(pen, face, e0 + n * (open - e0) / 2, e0 + (n + 1) * (open - e0) / 2, Kick, 9, look, n == 0 ? PullRight : PullLeft);
                    // open shelves at the end: back, sides, shelves, books and a bowl
                    KBox(b, RMat.Of(look.Front, -1), open, e1, back, back + 1.5, Kick, TopLow);
                    KBox(b, RMat.Of(look.Front), e1 - 1, e1, back + 1.5, face, Kick, TopLow);
                    foreach (double z in new[] { Kick, 6.8 }) KBox(b, RMat.Of(look.Front), open, e1 - 1, back + 1.5, face, z, z + 1);
                    KBox(b, RMat.Of(look.Front), open, e1 - 1, back + 1.5, face, TopLow - 0.6, TopLow);
                    Ramp[] spines = { Ramp.Red, Ramp.Cream, Ramp.Blue, Ramp.Green };
                    for (int n = 0; n < 4; n++) KBox(b, RMat.Of(spines[n]), open + 0.6 + n * 1.5, open + 1.9 + n * 1.5, 8, face - 0.4, 7.8, n % 2 == 0 ? 11 : 10);
                    KRound(b, RMat.Of(Ramp.Orange), 'z', open + 2.6, 11, 3, 2.4, 1.6, 2.2, 10);
                    KRound(b, RMat.Of(Ramp.Sea), 'z', open + 6, 11, 3, 3.2, 1.2, 1.2, 8);
                    // the shade inside, so that what stands there is seen
                    pen.Paint(KitchenFaceFront, back + 1.5, open, e1 - 1, Kick, TopLow, delegate(double a, double z) { return K(Ramp.Dark, 3); });
                    pen.Paint(KitchenFaceRight, open, back + 1.5, face, Kick, TopLow, delegate(double v, double z) { return v < face - 1 ? K(Ramp.Dark, 2) : -1; });
                }
                else
                {
                    // few and wide doors: many narrow ones read as a fence
                    double mid = (e0 + e1) / 2;
                    KitchenLeaf(pen, face, e0, mid, Kick, 9, look, PullRight);
                    if (s == 0)
                    {
                        KitchenLeaf(pen, face, mid, e1, 5.5, 9, look, PullDrawer);
                        KitchenLeaf(pen, face, mid, e1, Kick, 5.5, look, PullDrawer);
                    }
                    else KitchenLeaf(pen, face, mid, e1, Kick, 9, look, PullLeft);
                }
                // the side towards the people on stools: boards under the overhang
                int tb = pen.Tone(KitchenFaceBack);
                pen.Paint(KitchenFaceBack, back, e0, e1, Kick, TopLow, delegate(double a, double z)
                {
                    if (z >= TopLow - 2) return K(look.Front, tb - 1);
                    return ((int)Math.Floor(a)) % 4 == 0 || z < Kick + 1 ? K(look.Front, tb - 1) : K(look.Front, tb);
                });
                foreach (int side in new[] { KitchenFaceRight, KitchenFaceLeft })
                {
                    int ts = pen.Tone(side);
                    pen.Paint(side, side == KitchenFaceRight ? e1 : e0, back, face, Kick, TopLow, delegate(double v, double z)
                    {
                        if (v < back + 1 || v >= face - 1 || z < Kick + 1 || z >= TopLow - 1) return -1;
                        if (v < back + 2 || z >= TopLow - 2) return K(look.Front, ts - 1);
                        if (v >= face - 2 || z < Kick + 2) return K(look.Front, ts + 1);
                        return -1;
                    });
                }
                if (s != 1) foreach (double u in new[] { e0, e1 - 1.2 }) KBox(b, RMat.Of(look.Front), u, u + 1.2, 0.6, 1.8, 0, TopLow);       // legs under the overhang
            }
            // the worktop
            RMat top = RMat.Of(look.Top);
            KBox(b, top, s == 1 ? 1.4 : 0, s == 1 ? w - 1.4 : w, 0, d, TopLow, RunH);
            if (s == 1)                                        // the worktop falls down to the floor at both ends
            {
                KBox(b, top, 0, 1.4, 0, d, 0, RunH);
                KBox(b, top, w - 1.4, w, 0, d, 0, RunH);
                if (look.TopKind == TopMarble)
                    foreach (int side in new[] { KitchenFaceRight, KitchenFaceLeft })
                        pen.Paint(side, side == KitchenFaceRight ? w : 0, 0, d, 0, RunH, delegate(double v, double z) { return ((int)Math.Floor(v) + (int)Math.Floor(z) * 2) % 13 == 0 ? K(Ramp.Stone, 2) : -1; });
            }
            // on top: a bowl of fruit at one end or a plant at the other, and the board where the cooking is done
            if (s % 2 == 0) KitchenFruit(b, 19.6, 5.5, RunH, KitchenSeen(look, Ramp.Cream));
            else KitchenHerbs(b, 4, 4.6, RunH);
            if (!on) KitchenBoard(b, look, 12, 10.2, RunH);      // idle: a loaf on it, so that it is not taken for a mat
            else
            {
                KBox(b, RMat.Of(look.Top == Ramp.Sand || look.Top == Ramp.White || look.Top == Ramp.Cream ? Ramp.Wood : Ramp.Sand), 8.5, 15.5, 8, 12.4, RunH, RunH + 1);
                // chopping: half a carrot, the slices cut from it and the knife
                KRound(b, RMat.Of(Ramp.Orange), 'u', 10.4, RunH + 2, 9, 3, 0.9, 1.2, 8);
                KBall(b, RMat.Of(Ramp.Green), 9, 10.4, RunH + 2, 1.2);
                KBox(b, RMat.Of(Ramp.Orange, 1), 12.4, 14, 9.6, 11.4, RunH + 1, RunH + 2);
                KBox(b, RMat.Of(Ramp.Steel, 1), 14, 15, 8.4, 11.4, RunH + 1.8, RunH + 3.2);
                KBox(b, RMat.Of(Ramp.Dark, 2), 14, 15, 11.4, 13.2, RunH + 1.8, RunH + 3.2);
            }
            KitchenTopFace(pen, look, w, d, null, 9);          // last, so that nothing standing on it is painted over
        }

        static void PaintKitchen(HomeBrush b)
        {
            KitchenLook look = KitchenLookOf(b.Colors);
            kitchenSolids.Clear();
            switch (b.Piece.Kind)
            {
                case HomeThing.Stove: PaintKitchenStove(b, look); break;
                case HomeThing.Sink: PaintKitchenSink(b, look); break;
                case HomeThing.Fridge: PaintKitchenFridge(b, look); break;
                case HomeThing.Dishwasher: PaintKitchenDishwasher(b, look); break;
                case HomeThing.Island: PaintKitchenIsland(b, look); break;
                default: PaintKitchenCounter(b, look); break;
            }
        }
    }
}
