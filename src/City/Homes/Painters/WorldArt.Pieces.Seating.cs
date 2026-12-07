// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // Sofas, corner sofa, armchair, pouffe, divan and rocking chair (the sizes, parts and places are in Homes/Model/HomePieces.Seating.cs). Painters work in
    // centimetres in the frame of the piece; see WorldArt.HomeKit.cs.
    //
    // A seat is rendered as one scene and cut into the sprites of its parts (RenderSeating), so the parts join without double lines and somebody who sits is still
    // drawn between them. Seams, piping, buttons and patterns are lines of single pixels laid on the faces (Stitch); a face that looks away hides them by itself.
    static partial class WorldArt
    {
        // ---------- the heights ----------

        // The painters are written for a seat at 46 and backs of about 90. The figure is large, so on the way into the scene the seat is brought down (to 41) and
        // what stands above it is drawn out: backs by SeatBackRise so that they end well above the shoulders, arms a little. seatWide and seatDeep stretch a chair
        // drawn 100 wide or a pouffe drawn 60 across to the size of the piece.
        static double seatRise = 1, seatWide = 1, seatDeep = 1;
        const double SeatLine = 46, SeatSunk = 0.9;

        static double SeatBackRise(HomeBrush b)
        {
            // the height the highest part of the back should end at, over what it is drawn at
            double top, drawn;
            switch (b.Piece.Kind)
            {
                case HomeThing.Armchair:
                    top = new double[] { 128, 122, 122, 118, 121 }[b.Style % 5];
                    drawn = new double[] { 106, 98, 103, 81, 90 }[b.Style % 5];
                    break;
                case HomeThing.Divan: top = b.Style == 2 ? 118 : 115; drawn = b.Style == 2 ? 88 : 79; break;
                case HomeThing.RockingChair: top = 124; drawn = 108; break;
                case HomeThing.Pouffe: return 1;
                case HomeThing.LSofa: top = 119; drawn = b.Style == 1 ? 94 : 90; break;
                default: top = 119; drawn = new double[] { 90, 94, 95, 90, 90, 86 }[b.Style % 6]; break;
            }
            return (top - SeatLine * SeatSunk) / (drawn - SeatLine);
        }

        static double SeatRiseOf(HomeBrush b, string part)
        {
            if (part == "back" || part == "cushions" || part == "side" || part == "side-cushions" || part == "pad") return SeatBackRise(b);
            if (part == "side-left" || part == "side-right") return 1.45;                 // the arms of the rocking chair
            if (part == "arm-left" || part == "arm-right")
            {
                // rolled leather arms and the shell and barrel chairs are drawn high already
                bool high = (b.Piece.Kind == HomeThing.Sofa || b.Piece.Kind == HomeThing.Sofa3 || b.Piece.Kind == HomeThing.LSofa) && b.Style == 1
                            || b.Piece.Kind == HomeThing.Armchair && (b.Style == 2 || b.Style == 3 || b.Style == 4);
                return high ? 1.2 : 1.45;
            }
            return 1;
        }

        // ---------- the whole piece in one scene, cut into its parts ----------

        static Sprite RenderSeating(HomeBrush b, RoomThing t)
        {
            // the scene is drawn from the corner of the whole piece, so every part is sampled on the same pixels and no line is left open between two parts
            double wpx = HomeScale.Px(b.Piece.Width), dpx = HomeScale.Px(b.Piece.Depth);
            Heading front = t.Front;
            double line = HomeScale.Px(SeatLine);
            seatWide = b.Piece.Kind == HomeThing.Armchair && (b.Style == 2 || b.Style == 3) ? b.Piece.Width / 100 : b.Piece.Kind == HomeThing.Pouffe ? b.Piece.Width / 60 : 1;
            seatDeep = b.Piece.Kind == HomeThing.Pouffe ? b.Piece.Depth / 60 : 1;
            b.S.Xf = delegate(double u, double v, double z)
            {
                double i, j;
                HomePieces.Turn(front, wpx, dpx, u * seatWide, v * seatDeep, out i, out j);
                return new[] { i, j, z <= line ? z * SeatSunk : line * SeatSunk + (z - line) * seatRise };
            };
            for (int n = 0; n < b.Piece.Parts.Count; n++)
            {
                b.S.BeginGroup(n);
                b.Part = b.Piece.Parts[n].Name;
                seatRise = SeatRiseOf(b, b.Part);
                PaintSeating(b);
            }
            Sprite[] all = b.S.RenderGroups(true, b.Piece.Parts.Count);
            for (int n = 0; n < all.Length; n++) if (n != t.Part) all[n].Free();
            // the room puts a sprite at the corner of its part, rounded to whole pixels: move the anchor by the difference to the corner of the piece
            int dx, dy;
            SeatingShift(t, out dx, out dy);
            all[t.Part].Ax += dx; all[t.Part].Ay += dy;
            return all[t.Part];
        }

        static void SeatingShift(RoomThing t, out int dx, out int dy)
        {
            dx = (int)Math.Round((t.I0 - t.J0) * 24) - (int)Math.Round((t.PI - t.PJ) * 24);
            dy = (int)Math.Round((t.I0 + t.J0) * 12) - (int)Math.Round((t.PI + t.PJ) * 12);
        }

        // two pieces that stand on other fractions of a pixel need other pictures
        static string SeatingKey(RoomThing t, HomePiece piece)
        {
            if (piece == null || piece.Group != PieceGroup.Seating) return "";
            int dx, dy;
            SeatingShift(t, out dx, out dy);
            return "_" + dx + "_" + dy;
        }

        static void PaintSeating(HomeBrush b)
        {
            switch (b.Piece.Kind)
            {
                case HomeThing.Pouffe: PaintPouffe(b); break;
                case HomeThing.Divan: PaintDivan(b); break;
                case HomeThing.RockingChair: PaintRockingChair(b); break;
                case HomeThing.Armchair: PaintArmchair(b); break;
                case HomeThing.LSofa: PaintCornerSofa(b); break;
                default: PaintSofa(b); break;
            }
        }

        // ---------- helpers ----------

        // the faces of a piece in its own frame, for the tone of a line on them
        static readonly double[] FaceFront = { 0, 1, 0 }, FaceBack = { 0, -1, 0 }, FaceLeft = { -1, 0, 0 }, FaceRight = { 1, 0, 0 }, FaceTop = { 0, 0, 1 };

        // the tone (0 to 3) the renderer gives a face of the piece, from the way it looks in the room
        static int ToneOfFace(HomeBrush b, double[] n)
        {
            double oi, oj, pi, pj;
            HomePieces.Turn(b.Front, 0, 0, 0, 0, out oi, out oj);
            HomePieces.Turn(b.Front, 0, 0, n[0], n[1], out pi, out pj);
            double light = (pi - oi) * 0.15 + (pj - oj) * 0.65 + n[2] * 0.75;
            return light >= 0.70 ? 3 : (light >= 0.40 ? 2 : (light >= -0.05 ? 1 : 0));
        }

        static int Ink(HomeBrush b, Ramp ramp, double[] face, int shift) { return Pal.C(ramp, Math.Max(0, Math.Min(3, ToneOfFace(b, face) + shift))); }

        // a line of single pixels between two places: "on" pixels drawn, "off" left out, one after the other along the screen
        static void Stitch(HomeBrush b, int rgb, double u0, double v0, double z0, double u1, double v1, double z1, int on, int off)
        {
            const double K = HomeScale.PxPerCm;
            double[] a = b.S.Xf(u0 * K, v0 * K, z0 * K), c = b.S.Xf(u1 * K, v1 * K, z1 * K);
            double dx = (c[0] - c[1]) - (a[0] - a[1]), dy = ((c[0] + c[1]) * 0.5 - c[2]) - ((a[0] + a[1]) * 0.5 - a[2]);
            int n = (int)Math.Max(1, Math.Round(Math.Max(Math.Abs(dx), Math.Abs(dy))));
            for (int k = 0; k < n; k++)
            {
                if (off > 0 && k % (on + off) >= on) continue;
                double t = (k + 0.5) / n;
                b.Dot(rgb, u0 + (u1 - u0) * t, v0 + (v1 - v0) * t, z0 + (z1 - z0) * t);
            }
        }

        static void Stitch(HomeBrush b, int rgb, double u0, double v0, double z0, double u1, double v1, double z1) { Stitch(b, rgb, u0, v0, z0, u1, v1, z1, 1, 0); }

        // a button drawn into the upholstery: a dark pixel with a light one under it
        static void Tuft(HomeBrush b, Ramp cloth, double[] face, int bias, double u, double v, double z)
        {
            b.Dot(Ink(b, cloth, face, bias - 2), u, v, z);
            b.Dot(Ink(b, cloth, face, bias + 1), u, v, z - 6.3);
        }

        // a cushion lying flat: its top edges are rounded off
        static void Cushion(HomeBrush b, RMat m, double u0, double u1, double v0, double v1, double z0, double z1, double c)
        {
            b.Hull(m, u0, v0, z0, u1, v0, z0, u1, v1, z0, u0, v1, z0,
                      u0, v0, z1 - c, u1, v0, z1 - c, u1, v1, z1 - c, u0, v1, z1 - c,
                      u0 + c, v0 + c, z1, u1 - c, v0 + c, z1, u1 - c, v1 - c, z1, u0 + c, v1 - c, z1);
        }

        // a block whose upper front and side edges are cut, for frames, arms and backs
        static void Padded(HomeBrush b, RMat m, double u0, double u1, double v0, double v1, double z0, double z1, double c) { Cushion(b, m, u0, u1, v0, v1, z0, z1, c); }

        // a back cushion: it stands on the seat, is thick below and leans back above (front face at foot, then at head)
        static void BackPad(HomeBrush b, RMat m, double u0, double u1, double back, double foot, double head, double z0, double z1)
        {
            b.Hull(m, u0 + 1, back, z0, u1 - 1, back, z0, u0 + 1, foot - 3, z0, u1 - 1, foot - 3, z0,
                      u0, foot, z0 + 8, u1, foot, z0 + 8, u0, back, z0 + 8, u1, back, z0 + 8,
                      u0, head, z1 - 7, u1, head, z1 - 7, u0, back, z1 - 5, u1, back, z1 - 5,
                      u0 + 5, head - 4, z1, u1 - 5, head - 4, z1, u0 + 5, back, z1, u1 - 5, back, z1);
        }

        // where the front face of a back pad is at a height
        static double PadFront(double foot, double head, double z0, double z1, double z)
        {
            double t = Math.Max(0, Math.Min(1, (z - (z0 + 8)) / Math.Max(1, (z1 - 7) - (z0 + 8))));
            return foot + (head - foot) * t;
        }

        // the soft shadow on the floor under a rectangle of the piece
        static void FloorShade(HomeBrush b, double u0, double u1, double v0, double v1)
        {
            b.Hull(RMat.Shade(), u0 + 6, v0, 0, u1 - 6, v0, 0, u1, v0 + 6, 0, u1, v1 - 6, 0, u1 - 6, v1, 0, u0 + 6, v1, 0, u0, v1 - 6, 0, u0, v0 + 6, 0,
                                 u0 + 6, v0, 0.8, u1 - 6, v0, 0.8, u1, v0 + 6, 0.8, u1, v1 - 6, 0.8, u1 - 6, v1, 0.8, u0 + 6, v1, 0.8, u0, v1 - 6, 0.8, u0, v0 + 6, 0.8);
        }

        // a leg under a seat. kind: 0 a wooden block, 1 a round bun, 2 turned, 3 pale wood splayed, 4 splayed with a metal shoe, 5 a metal bar
        static void SeatLeg(HomeBrush b, int kind, double u, double v, double high, double outU, double outV)
        {
            RMat wood = b.WoodDark, pale = b.Wood, metal = b.Metal;
            switch (kind)
            {
                case 1:
                    b.Post(wood, u, v, 0, high * 0.45, 3.4, 5.5);
                    b.Post(wood, u, v, high * 0.45, high * 0.55, 5.5, 3.6);
                    break;
                case 2:
                    b.Post(wood, u, v, 0, high * 0.3, 3.2, 3.2);
                    b.Ball(wood, u, v, high * 0.42, 4.2);
                    b.Post(wood, u, v, high * 0.5, high * 0.5, 3.2, 5);
                    break;
                case 3:
                case 4:
                    b.Hull(pale, u + outU - 3, v + outV - 3, 0, u + outU + 3, v + outV - 3, 0, u + outU + 3, v + outV + 3, 0, u + outU - 3, v + outV + 3, 0,
                                 u - 4.5, v - 4.5, high, u + 4.5, v - 4.5, high, u + 4.5, v + 4.5, high, u - 4.5, v + 4.5, high);
                    if (kind == 4) b.Box(metal, u + outU - 3.4, u + outU + 3.4, v + outV - 3.4, v + outV + 3.4, 0, 4);
                    break;
                case 5:
                    b.Box(metal, u - 3.2, u + 3.2, v - 3.2, v + 3.2, 0, high);
                    b.Dot(Pal.C(b.Colors.Metal, 3), u + 3.3, v + 3.3, high * 0.5);
                    break;
                default:
                    b.Box(wood, u - 4, u + 4, v - 4, v + 4, 0, high);
                    break;
            }
        }

        // a throw pillow standing from (ua, va) to (ub, vb); its face looks forward and its top leans back by "lean"
        static void ThrowPillow(HomeBrush b, Ramp ramp, int look, Ramp second, double ua, double va, double ub, double vb, double z0, double z1, double lean)
        {
            double du = ub - ua, dv = vb - va, len = Math.Sqrt(du * du + dv * dv);
            double nu = -dv / len, nv = du / len;
            if (nv < 0) { nu = -nu; nv = -nv; }                 // the face looks forward
            double high = z1 - z0;
            double[] zs = { z0 + 4, z0, z0, z0 + 4, z1 - 4, z1, z1 - 3, z1 - 4 };            // an eight-cornered cushion: the way across and the height of each corner
            double[] ts = { 0, 0.18, 0.82, 1, 1, 0.8, 0.2, 0 };
            List<double> p = new List<double>();
            for (int k = 0; k < 8; k++)
            {
                double u = ua + du * ts[k], v = va + dv * ts[k];
                double back = lean * (zs[k] - z0) / high;
                p.Add(u); p.Add(v - back); p.Add(zs[k]);
                p.Add(u - nu * 7); p.Add(v - nv * 7 - back); p.Add(zs[k]);
            }
            b.Hull(RMat.Of(ramp), p.ToArray());
            double[] face = { nu, nv, 0 };
            Func<double, double, int, bool> dot = delegate(double t, double z, int rgb) { b.Dot(rgb, ua + du * t + nu * 0.4, va + dv * t + nv * 0.4 - lean * (z - z0) / high, z); return true; };
            double zm = z0 + high / 2;
            switch (look)
            {
                case 0:                                          // one button with creases running into it
                    dot(0.5, zm, Ink(b, ramp, face, -2)); dot(0.32, zm + 6, Ink(b, ramp, face, -1)); dot(0.68, zm + 6, Ink(b, ramp, face, -1));
                    dot(0.32, zm - 6, Ink(b, ramp, face, -1)); dot(0.68, zm - 6, Ink(b, ramp, face, -1));
                    break;
                case 1:                                          // a diamond woven into it, tassels at the corners
                    dot(0.5, zm + 7, Pal.C(second, 2)); dot(0.5, zm - 7, Pal.C(second, 2)); dot(0.28, zm, Pal.C(second, 2)); dot(0.72, zm, Pal.C(second, 2)); dot(0.5, zm, Pal.C(second, 3));
                    dot(0.05, z1 - 2, Pal.C(second, 3)); dot(0.95, z1 - 2, Pal.C(second, 3)); dot(0.05, z0 + 2, Pal.C(second, 1)); dot(0.95, z0 + 2, Pal.C(second, 1));
                    break;
                case 2:                                          // two stripes across
                    double hiBack = lean * (zm + 5 - z0) / high, loBack = lean * (zm - 6 - z0) / high;
                    Stitch(b, Pal.C(second, 3), ua + du * 0.12 + nu * 0.4, va + dv * 0.12 + nv * 0.4 - hiBack, zm + 5, ua + du * 0.88 + nu * 0.4, va + dv * 0.88 + nv * 0.4 - hiBack, zm + 5);
                    Stitch(b, Pal.C(second, 2), ua + du * 0.12 + nu * 0.4, va + dv * 0.12 + nv * 0.4 - loBack, zm - 6, ua + du * 0.88 + nu * 0.4, va + dv * 0.88 + nv * 0.4 - loBack, zm - 6);
                    break;
                default:                                         // small flowers
                    foreach (double[] f in new[] { new[] { 0.3, zm + 5 }, new[] { 0.7, zm - 1 }, new[] { 0.34, zm - 7 } })
                    { dot(f[0], f[1], Pal.C(second, 3)); dot(f[0] + 0.14, f[1], Pal.C(second, 2)); dot(f[0] + 0.07, f[1] + 5, Pal.C(second, 2)); }
                    break;
            }
            // the piping round its top
            Stitch(b, Ink(b, ramp, face, 1), ua + du * 0.2, va + dv * 0.2 - lean, z1, ua + du * 0.8, va + dv * 0.8 - lean, z1);
        }

        // a pillow in the corner at an arm whose inner face is at "arm"; "way" is +1 towards the right
        static void CornerPillow(HomeBrush b, Ramp ramp, int look, double arm, double way, bool tucked)
        {
            if (tucked) ThrowPillow(b, ramp, look, PillowSecond(b, ramp), arm + way * 1, 56, arm + way * 17, 48, 45, 75, 7);
            else ThrowPillow(b, ramp, look, PillowSecond(b, ramp), arm + way * 1, 60, arm + way * 32, 49, 44, 79, 9);
        }

        // the two throw pillows of a sofa take the second colour of the flat; one of them may be pale
        static Ramp PillowRamp(HomeBrush b, bool right)
        {
            Ramp a = b.Colors.Accent;
            if (a == b.Colors.Fabric) a = b.Colors.Linen;
            if (right && (b.Seed & 1) == 1) a = b.Colors.Linen;
            return a;
        }

        static Ramp PillowSecond(HomeBrush b, Ramp first)
        {
            Ramp s = first == b.Colors.Linen ? b.Colors.Accent : b.Colors.Linen;
            if (s == first) s = b.Colors.Fabric;
            return s;
        }

        // ---------- upholstery: the shapes sofas, corner sofas and armchairs are made of ----------

        // how one sort of upholstered seat looks
        sealed class Cover
        {
            public Ramp Ramp;                  // the cloth or leather
            public int Bias;
            public double LegHigh;
            public int Legs;                   // see SeatLeg
            public int Arms;                   // 0 square, 1 rolled as high as the back, 2 low rolls, 3 slim, 4 open wooden, 5 none
            public double ArmTop;
            public int Back;                   // 0 loose cushions, 1 buttoned, 2 humped, 3 two buttons in loose cushions, 4 channels, 5 a folding back
            public double BackTop;             // top of the frame of the back
            public double PadTop;              // top of the back cushions
            public double SeatLow;             // where the seat cushions start
            public int Pattern;                // 0 plain, 1 flowers, 2 stripes
            public int Pillow;                 // see ThrowPillow; -1 none
            public bool Studs, Leather;

            public RMat Body { get { return RMat.Of(Ramp, Bias); } }
            public RMat Deep { get { return RMat.Of(Ramp, Bias - 1); } }
        }

        static Cover SofaCover(HomeBrush b, int style)
        {
            Cover c = new Cover();
            c.Ramp = b.Colors.Fabric; c.ArmTop = 72; c.BackTop = 91; c.PadTop = 90; c.SeatLow = 30; c.Pillow = 0; c.LegHigh = 14; c.Legs = 5;
            switch (style)
            {
                case 1:                                       // chesterfield: buttoned leather, arms as high as the back
                    c.Bias = c.Ramp == Ramp.Sand || c.Ramp == Ramp.Orange ? -1 : 0; c.Leather = true; c.Legs = 1; c.LegHigh = 13; c.Arms = 1; c.ArmTop = 78; c.Back = 1; c.BackTop = 92; c.PadTop = 92; c.Studs = true; c.Pillow = 1;
                    break;
                case 2:                                       // classic: a humped back, low rolled arms, turned legs, a flowered cover
                    c.Legs = 2; c.LegHigh = 15; c.Arms = 2; c.ArmTop = 72; c.Back = 2; c.BackTop = 92; c.Pattern = 1; c.Pillow = 1; c.SeatLow = 30;
                    break;
                case 3:                                       // northern: pale splayed legs, a wooden rail, thin arms, loose cushions
                    c.Legs = 3; c.LegHigh = 19; c.Arms = 3; c.ArmTop = 70; c.Back = 3; c.BackTop = 91; c.PadTop = 90; c.SeatLow = 30; c.Pillow = 2;
                    break;
                case 4:                                       // retro: open wooden arms, channelled back, brass-shod legs, a lace cloth
                    c.Legs = 4; c.LegHigh = 18; c.Arms = 4; c.ArmTop = 72; c.Back = 4; c.BackTop = 91; c.SeatLow = 32; c.Pillow = 3;
                    break;
                case 5:                                       // a folding sofa bed (çekyat): no arms, a straight back
                    c.Legs = 5; c.LegHigh = 11; c.Arms = 5; c.Back = 5; c.BackTop = 86; c.PadTop = 86; c.SeatLow = 28; c.Pillow = 2; c.Pattern = 2;
                    break;
            }
            return c;
        }

        // one seat cushion from u0 to u1; the one somebody sits on is pressed down and shaded where they are
        static void SeatCushion(HomeBrush b, Cover c, double u0, double u1, double v0, double v1, bool used, double centre)
        {
            double top = used ? 42.5 : 46, low = c.SeatLow;
            Cushion(b, c.Body, u0 + 0.6, u1 - 0.6, v0, v1, low, top, c.Arms == 1 ? 7 : 5);
            // the seam to the next cushion, the piping above the front and the welt below it
            Stitch(b, Ink(b, c.Ramp, FaceTop, c.Bias - 2), u0 + 0.6, v0 + 2, top, u0 + 0.6, v1 - 5, top);
            Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias - 2), u0 + 0.6, v1, low + 1, u0 + 0.6, v1, top - 5);
            Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias + 1), u0 + 4, v1, top - 5, u1 - 4, v1, top - 5);
            Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias - 1), u0 + 4, v1, low + 2, u1 - 4, v1, low + 2);
            Stitch(b, Ink(b, c.Ramp, FaceTop, c.Bias - 2), u0 + 3, 46, top, u1 - 3, 46, top);
            if (c.Pattern == 2) for (double u = u0 + 12; u < u1 - 6; u += 19) Stitch(b, Pal.C(b.Colors.Accent, ToneOfFace(b, FaceTop)), u, v0 + 3, top, u, v1 - 6, top);
            if (c.Back == 4) for (double u = u0 + (u1 - u0) / 3; u < u1 - 6; u += (u1 - u0) / 3) Stitch(b, Ink(b, c.Ramp, FaceTop, c.Bias - 1), u, v0 + 3, top, u, v1 - 6, top);
            if (c.Back == 5) Stitch(b, Ink(b, c.Ramp, FaceTop, c.Bias - 1), u0 + 3, (v0 + v1) / 2 + 6, top, u1 - 3, (v0 + v1) / 2 + 6, top);
            if (used)
            {
                // the dent round a sitter: a shaded oval pressed into the cushion
                double a = Math.Max(u0 + 4, centre - 27), z = Math.Min(u1 - 4, centre + 27);
                b.Hull(RMat.Of(c.Ramp, c.Bias - 2), a + 7, v0 + 5, top, z - 7, v0 + 5, top, z, v0 + 14, top, z, v1 - 14, top, z - 7, v1 - 5, top, a + 7, v1 - 5, top, a, v1 - 14, top, a, v0 + 14, top,
                                                      a + 7, v0 + 5, top + 0.4, z - 7, v0 + 5, top + 0.4, z, v0 + 14, top + 0.4, z, v1 - 14, top + 0.4, z - 7, v1 - 5, top + 0.4, a + 7, v1 - 5, top + 0.4, a, v1 - 14, top + 0.4, a, v0 + 14, top + 0.4);
            }
        }

        // the colours of a flower of a printed cover: on a pale cover warm with a green heart, on a strong one pale with a heart of the second colour
        static void FlowerInk(HomeBrush b, Cover c, double[] face, out int petal, out int heart)
        {
            bool pale = c.Ramp == Ramp.Sand || c.Ramp == Ramp.Cream || c.Ramp == Ramp.White;
            Ramp middle = pale ? Ramp.Green : b.Colors.Accent == c.Ramp || b.Colors.Accent == Ramp.Dark ? Ramp.Yellow : b.Colors.Accent;
            petal = Pal.C(pale ? Ramp.Terra : Ramp.Cream, Math.Max(1, ToneOfFace(b, face)));
            heart = Pal.C(middle, ToneOfFace(b, face));
        }

        // a few whole flowers (a heart with four petals), well apart, on a face that looks forward or back
        static void Flowers(HomeBrush b, Cover c, double[] face, double u0, double u1, double v0, double v1, double z0, double z1)
        {
            int petal, heart;
            FlowerInk(b, c, face, out petal, out heart);
            for (double u = u0; u <= u1; u += 44)
            {
                b.Dot(heart, u, v0, z0);
                b.Dot(petal, u - 6.3, v0, z0); b.Dot(petal, u + 6.3, v0, z0);
                b.Dot(petal, u, v0, z0 + 5); b.Dot(petal, u, v0, z0 - 5);
            }
        }

        // the frame of the back from u0 to u1 with what is seen of it from behind
        static void SeatBack(HomeBrush b, Cover c, double u0, double u1)
        {
            double low = c.LegHigh, top = c.BackTop;
            if (c.Back == 2)
            {
                // the humped line of a classic back
                double w = u1 - u0;
                b.Hull(c.Body, u0, 0, low, u1, 0, low, u1, 24, low, u0, 24, low,
                               u0, 2, top - 11, u1, 2, top - 11, u1, 22, top - 11, u0, 22, top - 11,
                               u0 + 6, 6, top - 12, u1 - 6, 6, top - 12, u1 - 6, 18, top - 12, u0 + 6, 18, top - 12,
                               u0 + w * 0.3, 4, top - 2, u1 - w * 0.3, 4, top - 2, u1 - w * 0.3, 20, top - 2, u0 + w * 0.3, 20, top - 2,
                               u0 + w * 0.42, 7, top + 3, u1 - w * 0.42, 7, top + 3, u1 - w * 0.42, 17, top + 3, u0 + w * 0.42, 17, top + 3);
                Stitch(b, Pal.C(b.Colors.Wood, 2), u0 + 7, 12, top - 11, u0 + w * 0.3, 12, top - 1);
                Stitch(b, Pal.C(b.Colors.Wood, 2), u0 + w * 0.3, 12, top - 1, u0 + w * 0.42, 12, top + 3);
                Stitch(b, Pal.C(b.Colors.Wood, 3), u0 + w * 0.42, 12, top + 3, u1 - w * 0.42, 12, top + 3);
                Stitch(b, Pal.C(b.Colors.Wood, 2), u1 - w * 0.42, 12, top + 3, u1 - w * 0.3, 12, top - 1);
                Stitch(b, Pal.C(b.Colors.Wood, 2), u1 - w * 0.3, 12, top - 1, u1 - 7, 12, top - 11);
            }
            else if (c.Back == 1)
            {
                Padded(b, c.Body, u0, u1, 2, 24, low, top - 8, 3);
                b.Rod(c.Body, 'u', u0, u1 - u0, 12, top - 9, 11);
                Stitch(b, Ink(b, c.Ramp, FaceBack, c.Bias + 1), u0 + 2, 1, top - 9, u1 - 2, 1, top - 9);
            }
            else if (c.Back == 3)
            {
                // a low frame of cloth on a wooden rail, a wooden bar above the cushions
                Padded(b, c.Body, u0, u1, 4, 22, low + 9, top, 4);
                b.Box(b.Wood, u0, u1, 2, 24, low, low + 9);
                Stitch(b, Pal.C(b.Colors.Wood, ToneOfFace(b, FaceBack) + 1), u0 + 3, 2, low + 8, u1 - 3, 2, low + 8);
            }
            else Padded(b, c.Body, u0, u1, 2, 24, low, top, c.Back == 4 || c.Back == 5 ? 7 : 5);

            // the back of the back: a plinth at its foot, the piping round it, a seam down the middle, studs or channels
            if (c.Back != 3) b.Box(c.Deep, u0 + 0.5, u1 - 0.5, 1, 2.4, low, low + 9);
            double bv = 2, hi = c.Back == 2 ? top - 18 : c.Back == 1 ? top - 22 : c.Back == 3 ? top - 6 : top - 6;
            if (c.Back == 3) bv = 4;
            Stitch(b, Ink(b, c.Ramp, FaceBack, c.Bias + 1), u0 + 3, bv, hi, u1 - 3, bv, hi);
            Stitch(b, Ink(b, c.Ramp, FaceBack, c.Bias - 1), u0 + 3, bv, hi - 6.3, u1 - 3, bv, hi - 6.3);
            if (c.Back != 3) Stitch(b, Ink(b, c.Ramp, FaceBack, c.Bias + 1), u0 + 4, 1, low + 9, u1 - 4, 1, low + 9);
            Stitch(b, Ink(b, c.Ramp, FaceBack, c.Bias - 1), u0 + 3, bv, low + 12, u0 + 3, bv, hi - 3);
            Stitch(b, Ink(b, c.Ramp, FaceBack, c.Bias - 1), u1 - 3, bv, low + 12, u1 - 3, bv, hi - 3);
            int panels = u1 - u0 > 200 ? 3 : u1 - u0 > 130 ? 2 : 1;
            for (int k = 1; k < panels; k++) { double u = u0 + (u1 - u0) * k / panels; Stitch(b, Ink(b, c.Ramp, FaceBack, c.Bias - 1), u, bv, low + (c.Back == 3 ? 12 : 8), u, bv, hi - 7); }
            if (c.Back == 4) for (double u = u0 + 16; u < u1 - 8; u += 19) Stitch(b, Ink(b, c.Ramp, FaceBack, c.Bias - 1), u, bv, low + 10, u, bv, hi - 8);
            if (c.Pattern == 1) Flowers(b, c, FaceBack, u0 + 24, u1 - 18, bv, bv, (low + hi) / 2 + 3, (low + hi) / 2 + 3);
            if (c.Pattern == 2) for (double u = u0 + 14; u < u1 - 8; u += 25) Stitch(b, Pal.C(b.Colors.Accent, ToneOfFace(b, FaceBack)), u, bv, low + 9, u, bv, hi - 8);
            if (c.Studs) for (double u = u0 + 5; u < u1 - 3; u += 12.6) b.Dot(Pal.C(Ramp.Yellow, ToneOfFace(b, FaceBack)), u, bv, low + 3);
            // the back legs
            SeatLeg(b, c.Legs, u0 + 6, 5, c.LegHigh, -3, -3);
            SeatLeg(b, c.Legs, u1 - 6, 5, c.LegHigh, 3, -3);
        }

        // the face of the back one leans on, from u0 to u1, one cushion for each seat
        static void BackCushions(HomeBrush b, Cover c, double u0, double u1, int seats)
        {
            double each = (u1 - u0) / seats;
            if (c.Back == 1)
            {
                // a buttoned wall of leather with a roll on top
                Padded(b, c.Body, u0, u1, 24, 43, 40, c.PadTop - 6, 4);
                b.Rod(c.Body, 'u', u0, u1 - u0, 35, c.PadTop - 7, 8);
                Quilting(b, c, u0 + 8, u1 - 6, 43, 54, c.PadTop - 14);
                return;
            }
            if (c.Back == 2)
            {
                double w = u1 - u0, top = c.PadTop;
                b.Hull(c.Body, u0, 22, 40, u1, 22, 40, u1, 45, 40, u0, 45, 40,
                               u0, 22, top - 9, u1, 22, top - 9, u1, 40, top - 9, u0, 40, top - 9,
                               u0 + w * 0.2, 22, top - 3, u1 - w * 0.2, 22, top - 3, u1 - w * 0.2, 37, top - 3, u0 + w * 0.2, 37, top - 3,
                               u0 + w * 0.4, 22, top + 1, u1 - w * 0.4, 22, top + 1, u1 - w * 0.4, 34, top + 1, u0 + w * 0.4, 34, top + 1);
                Flowers(b, c, FaceFront, u0 + 22, u1 - 14, 44 - (top - 62) * 4 / (top - 58), 44 - (top - 62) * 4 / (top - 58), top - 22, top - 22);
                Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias + 1), u0 + 4, 40, top - 12, u1 - 4, 40, top - 12);
                return;
            }
            for (int k = 0; k < seats; k++)
            {
                double a = u0 + each * k + 0.5, z = u0 + each * (k + 1) - 0.5, mid = (a + z) / 2;
                double foot = 45, head = c.Back == 4 || c.Back == 5 ? 41 : 39, top = c.PadTop;
                if (c.Back == 5) { foot = 42; head = 40; }
                BackPad(b, c.Body, a, z, 20, foot, head, 40, top);
                // the seam to the next one and the piping under the top
                Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias - 2), a, PadFront(foot, head, 40, top, 48), 47, a, head, top - 8);
                Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias - 2), z, PadFront(foot, head, 40, top, 48), 47, z, head, top - 8);
                Stitch(b, Ink(b, c.Ramp, FaceTop, c.Bias - 2), a + 1, head - 2, top - 2, a + 1, 20, top);
                Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias + 1), a + 4, head, top - 7, z - 4, head, top - 7);
                if (c.Back == 0)
                {
                    // a soft hollow where backs have rested
                    Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias - 1), mid - 12, PadFront(foot, head, 40, top, 66), 66, mid + 12, PadFront(foot, head, 40, top, 66), 66, 2, 1);
                }
                else if (c.Back == 3)
                {
                    Tuft(b, c.Ramp, FaceFront, c.Bias, mid - 13, PadFront(foot, head, 40, top, 68), 68);
                    Tuft(b, c.Ramp, FaceFront, c.Bias, mid + 13, PadFront(foot, head, 40, top, 68), 68);
                }
                else if (c.Back == 4)
                {
                    for (double u = a + (z - a) / 4; u < z - 4; u += (z - a) / 4)
                    {
                        Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias - 1), u, PadFront(foot, head, 40, top, 50), 50, u, head, top - 8);
                        Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias + 1), u + 6.3, PadFront(foot, head, 40, top, 50), 50, u + 6.3, head, top - 8);
                    }
                }
                else if (c.Back == 5)
                {
                    Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias - 2), a + 2, PadFront(foot, head, 40, top, 64), 64, z - 2, PadFront(foot, head, 40, top, 64), 64);
                    for (double u = a + 12; u < z - 6; u += 19) Stitch(b, Pal.C(b.Colors.Accent, ToneOfFace(b, FaceFront)), u, PadFront(foot, head, 40, top, 66), 69, u, head, top - 9);
                }
            }
        }

        // diamond buttoning: staggered rows of buttons with the folds that run between them
        static void Quilting(HomeBrush b, Cover c, double u0, double u1, double v, double z0, double z1)
        {
            int row = 0;
            for (double z = z0; z <= z1; z += 12, row++)
                for (double u = u0 + (row % 2) * 9; u <= u1; u += 18)
                {
                    Tuft(b, c.Ramp, FaceFront, c.Bias, u, v, z);
                    if (z + 12 <= z1)
                    {
                        if (u + 9 <= u1) Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias - 1), u + 4, v, z + 5, u + 8, v, z + 10);
                        if (u - 9 >= u0) Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias - 1), u - 4, v, z + 5, u - 8, v, z + 10);
                    }
                }
        }

        // one arm: its outer edge is at "outer", its inner at "inner"; it reaches from v0 to v1
        static void SeatArm(HomeBrush b, Cover c, double outer, double inner, double v0, double v1)
        {
            double lo = Math.Min(outer, inner), hi = Math.Max(outer, inner), mid = (lo + hi) / 2, low = c.LegHigh, top = c.ArmTop;
            bool left = outer < inner;
            double[] outFace = left ? FaceLeft : FaceRight, inFace = left ? FaceRight : FaceLeft;
            int ink = Ink(b, c.Ramp, FaceFront, c.Bias - 1), light = Ink(b, c.Ramp, FaceTop, c.Bias);
            if (c.Arms == 5) return;                                  // no arm: the seat goes on (painted with the part)
            SeatLeg(b, c.Legs, left ? lo + 6 : hi - 6, v1 - 5, low, left ? -3 : 3, 3);
            if (c.Arms == 4)
            {
                // a wooden frame: a post at each end, a bar below, and a flat board to rest an elbow on
                double pu = left ? lo + 6 : hi - 6;
                b.Box(b.Wood, pu - 3.5, pu + 3.5, v1 - 12, v1 - 5, low, top - 5);
                b.Box(b.Wood, pu - 3.5, pu + 3.5, v0, v0 + 7, low, top - 5);
                b.Box(b.WoodDark, pu - 3, pu + 3, v0 + 7, v1 - 12, low + 8, low + 14);
                b.Box(b.Wood, lo + 1, hi - 1, v0, v1 - 2, top - 6, top);
                b.Box(b.WoodLight, lo + 3, hi - 3, v0, v1 - 4, top - 0.5, top + 0.5);
                Stitch(b, Pal.C(b.Colors.Wood, 3), lo + 2, v1 - 2, top - 1, hi - 2, v1 - 2, top - 1);
                // a cushion hung inside the arm: it covers the hips of whoever sits
                Padded(b, c.Body, left ? hi - 5 : lo, left ? hi : lo + 5, v0, v1 - 13, 28, top - 6, 3);
                Stitch(b, Ink(b, c.Ramp, FaceTop, c.Bias + 1), left ? hi - 2.5 : lo + 2.5, v0 + 2, top - 6, left ? hi - 2.5 : lo + 2.5, v1 - 17, top - 6);
                return;
            }
            if (c.Arms == 3)
            {
                double a = left ? hi - 13 : lo, z = left ? hi : lo + 13;
                Padded(b, c.Body, a, z, v0, v1 - 1, low + 9, top, 5);
                b.Box(b.Wood, left ? lo + 3 : lo, left ? hi : hi - 3, v0, v1 - 1, low, low + 9);
                Stitch(b, Pal.C(b.Colors.Wood, ToneOfFace(b, FaceFront) + 1), left ? lo + 4 : lo + 1, v1 - 1, low + 8, left ? hi - 1 : hi - 4, v1 - 1, low + 8);
                Stitch(b, Ink(b, c.Ramp, FaceTop, c.Bias - 1), (a + z) / 2, v0 + 2, top, (a + z) / 2, v1 - 7, top);
                Stitch(b, ink, a + 3, v1 - 1, low + 12, a + 3, v1 - 1, top - 6);
                return;
            }
            if (c.Arms == 1)
            {
                // a rolled arm of leather: the side below, the roll along the top and its round end with a row of studs
                Padded(b, c.Body, lo + 1, hi - 1, v0, v1 - 3, low, top - 9, 2);
                b.Rod(c.Body, 'v', v0, v1 - v0, mid, top - 9, 9.6);
                b.Rod(c.Deep, 'v', v1, 1, mid, top - 9, 6);
                b.Dot(Pal.C(Ramp.Yellow, 3), mid, v1 + 1.2, top - 9);
                for (double z = low + 6; z < top - 18; z += 9) { b.Dot(Pal.C(Ramp.Yellow, ToneOfFace(b, FaceFront)), lo + 4, v1 - 3, z); b.Dot(Pal.C(Ramp.Yellow, ToneOfFace(b, FaceFront)), hi - 4, v1 - 3, z); }
                Stitch(b, ink, lo + 4, v1 - 3, low + 3, hi - 4, v1 - 3, low + 3);
                for (double v = v0 + 6; v < v1 - 6; v += 16) { Tuft(b, c.Ramp, outFace, c.Bias, left ? lo + 1 : hi - 1, v, top - 22); }
                Stitch(b, light, mid, v0 + 2, top + 0.6, mid, v1 - 3, top + 0.6, 3, 2);
                return;
            }
            if (c.Arms == 2)
            {
                // a low arm with a soft roll that turns outward
                Padded(b, c.Body, lo + 2, hi - 2, v0, v1 - 4, low, top - 8, 2);
                b.Rod(c.Body, 'v', v0, v1 - v0 - 1, mid + (left ? -0.5 : 0.5), top - 8, 9);
                b.Rod(c.Deep, 'v', v1 - 1.5, 1, mid + (left ? -0.5 : 0.5), top - 8, 5.5);
                b.Dot(Ink(b, c.Ramp, FaceFront, c.Bias + 1), mid, v1 + 0.2, top - 8);
                Stitch(b, ink, mid - 4, v1 - 4, low + 2, mid - 4, v1 - 4, top - 18);
                Stitch(b, ink, mid + 4, v1 - 4, low + 2, mid + 4, v1 - 4, top - 18);
                if (c.Pattern == 1) { double fz = (low + top) / 2 - 4; int petal, heart; FlowerInk(b, c, outFace, out petal, out heart); b.Dot(heart, outer, 58, fz); b.Dot(petal, outer, 51.7, fz); b.Dot(petal, outer, 64.3, fz); b.Dot(petal, outer, 58, fz + 6.3); b.Dot(petal, outer, 58, fz - 6.3); }
                Stitch(b, Pal.C(b.Colors.Wood, 2), lo + 3, v1 - 4, low + 1, hi - 3, v1 - 4, low + 1);
                return;
            }
            // a square arm with rounded edges and a seamed panel on its front
            Padded(b, c.Body, lo, hi, v0, v1, low, top, 6);
            Stitch(b, ink, lo + 3.5, v1, low + 4, lo + 3.5, v1, top - 8);
            Stitch(b, ink, hi - 3.5, v1, low + 4, hi - 3.5, v1, top - 8);
            Stitch(b, ink, lo + 4, v1, low + 4, hi - 4, v1, low + 4);
            Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias + 1), lo + 4, v1, top - 7, hi - 4, v1, top - 7);
            Stitch(b, Ink(b, c.Ramp, FaceTop, c.Bias - 1), left ? lo + 6 : hi - 6, v0 + 2, top, left ? lo + 6 : hi - 6, v1 - 7, top);
            Stitch(b, Ink(b, c.Ramp, outFace, c.Bias - 1), outer, v0 + 4, top - 12, outer, v1 - 5, top - 12);
            Stitch(b, Ink(b, c.Ramp, outFace, c.Bias - 1), outer, v0 + 4, low + 6, outer, v1 - 5, low + 6);
        }

        // the frame under the seat cushions, between the arms
        static void SeatFrame(HomeBrush b, Cover c, double u0, double u1, double v0, double v1)
        {
            if (c.Legs == 3)
            {
                // a wooden rail all round
                b.Box(b.Wood, u0, u1, v0, v1 - 3, c.LegHigh, c.LegHigh + 9);
                Padded(b, c.Deep, u0, u1, v0, v1 - 6, c.LegHigh + 9, c.SeatLow + 2, 1);
                Stitch(b, Pal.C(b.Colors.Wood, ToneOfFace(b, FaceFront) + 1), u0, v1 - 3, c.LegHigh + 8, u1, v1 - 3, c.LegHigh + 8);
                return;
            }
            Padded(b, c.Deep, u0, u1, v0, v1 - 3, c.LegHigh, c.SeatLow + 2, 1);
            Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias + 0), u0 + 2, v1 - 3, c.LegHigh + 5, u1 - 2, v1 - 3, c.LegHigh + 5);
            if (c.Studs) for (double u = u0 + 4; u < u1 - 2; u += 12.6) b.Dot(Pal.C(Ramp.Yellow, ToneOfFace(b, FaceFront)), u, v1 - 3, c.LegHigh + 3);
            if (c.Legs == 2)
            {
                // a carved wooden apron
                b.Box(b.Wood, u0, u1, v1 - 8, v1 - 2.4, c.LegHigh, c.LegHigh + 6);
                Stitch(b, Pal.C(b.Colors.Wood, 3), u0 + 4, v1 - 2.4, c.LegHigh + 3, u1 - 4, v1 - 2.4, c.LegHigh + 3, 1, 2);
            }
            if (c.Legs == 5) Stitch(b, Pal.C(b.Colors.Metal, 3), u0 + 2, v1 - 3, c.LegHigh + 1, u1 - 2, v1 - 3, c.LegHigh + 1);
        }

        static void PaintSofa(HomeBrush b)
        {
            Cover c = SofaCover(b, b.Style);
            const double a = 20;
            double w = b.W, d = b.D;
            int seats = b.Piece.Places.Count;
            double each = (w - 2 * a) / seats;
            if (b.Is("base"))
            {
                FloorShade(b, -3, w + 3, 0, d + 3);
                SeatFrame(b, c, a, w - a, 22, d);
                for (int k = 0; k < seats; k++) SeatCushion(b, c, a + each * k, a + each * (k + 1), 36, d, (b.State & (1 << k)) != 0, b.Piece.Places[k].U);
                if (c.Legs != 1 && w > 200) SeatLeg(b, c.Legs, w / 2, d - 12, c.LegHigh, 0, 3);
                return;
            }
            if (b.Is("back"))
            {
                SeatBack(b, c, c.Arms == 1 ? 1 : 0, c.Arms == 1 ? w - 1 : w);
                if (b.Style == 4)
                {
                    // a lace cloth over the middle of the back
                    RMat lace = RMat.Of(b.Colors.Linen);
                    b.Box(lace, w / 2 - 22, w / 2 + 22, 1, 25, c.BackTop - 1, c.BackTop + 2);
                    b.Box(lace, w / 2 - 20, w / 2 + 20, 0.6, 2, c.BackTop - 14, c.BackTop);
                    for (double u = w / 2 - 18; u <= w / 2 + 18; u += 9) { b.Dot(Pal.C(b.Colors.Linen, 0), u, 0.4, c.BackTop - 8); b.Dot(Pal.C(b.Colors.Linen, 2), u, 0.4, c.BackTop - 17); }
                }
                return;
            }
            if (b.Is("cushions"))
            {
                if (c.Arms == 5) BackCushions(b, c, a, w - a, seats);
                else BackCushions(b, c, a - 13, w - a + 13, seats);                  // over the arms: from behind nobody shows round the ends
                return;
            }
            bool left = b.Is("arm-left");
            if (left || b.Is("arm-right"))
            {
                if (c.Arms != 5) { SeatArm(b, c, left ? 0 : w, left ? a : w - a, 24, d); return; }
                // a sofa bed has no arms: frame, seat and back go on to the end
                double u0 = left ? 0 : w - a, u1 = left ? a : w;
                SeatFrame(b, c, u0, u1, 22, d);
                SeatCushion(b, c, u0, u1, 36, d, false, 0);
                seatRise = SeatBackRise(b);
                BackPad(b, c.Body, u0, u1, 20, 42, 40, 40, c.PadTop);
                Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias - 2), u0 + 2, PadFront(42, 40, 40, c.PadTop, 64), 64, u1 - 2, PadFront(42, 40, 40, c.PadTop, 64), 64);
                seatRise = 1;
                SeatLeg(b, c.Legs, left ? 8 : w - 8, d - 9, c.LegHigh, 0, 0);
                // a round bolster lies at the end instead of an arm
                RMat roll = RMat.Of(PillowRamp(b, !left));
                double mid = left ? 9 : w - 9;
                seatRise = 1.45;
                b.Rod(roll, 'v', 30, 54, mid, 60, 10.5);
                b.Rod(RMat.Of(PillowRamp(b, !left), -1), 'v', 84, 1.5, mid, 60, 7);
                b.Dot(Pal.C(PillowSecond(b, PillowRamp(b, !left)), 3), mid, 86, 60);
                Stitch(b, Pal.C(PillowSecond(b, PillowRamp(b, !left)), 2), mid, 52, 70.5, mid, 76, 70.5, 2, 4);
                seatRise = 1;
                return;
            }
            // the throw pillows in the two corners
            if (c.Pillow < 0 || c.Arms == 5) return;
            bool r = b.Is("pillow-right");
            Ramp pr = PillowRamp(b, r);
            bool beside = (b.State & (1 << (r ? seats - 1 : 0))) != 0;
            int look = r && (b.Seed & 2) != 0 ? (c.Pillow + 1) % 4 : c.Pillow;
            CornerPillow(b, pr, look, r ? w - a : a, r ? -1 : 1, beside);
        }

        // ---------- the corner sofa ----------

        static void PaintCornerSofa(HomeBrush b)
        {
            // 0 square arms, 1 buttoned leather, 2 northern with a wooden rail, 3 channelled modular with metal feet
            Cover c = SofaCover(b, b.Style == 0 ? 0 : b.Style == 1 ? 1 : b.Style == 2 ? 3 : 4);
            if (b.Style == 3) { c.Legs = 5; c.LegHigh = 9; c.Arms = 0; c.SeatLow = 28; c.Pillow = 2; }
            double w = b.W, end = w - 18;                  // where the arm at the right begins
            if (b.Is("base"))
            {
                FloorShade(b, -3, w + 3, 0, 98);
                SeatFrame(b, c, 105, end, 22, 95);
                SeatCushion(b, c, 105, 174, 36, 95, (b.State & 1) != 0, b.Piece.Places[0].U);
                SeatCushion(b, c, 174, end, 36, 95, (b.State & 2) != 0, b.Piece.Places[1].U);
                return;
            }
            if (b.Is("corner"))
            {
                Padded(b, c.Deep, 20, 105, 22, 95, c.LegHigh, c.SeatLow + 2, 1);
                SeatCushion(b, c, 40, 105, 36, 97, false, 0);
                return;
            }
            if (b.Is("chaise"))
            {
                FloorShade(b, -3, 108, 90, 178);
                if (c.Legs == 3)
                {
                    b.Box(b.Wood, 22, 105, 95, 172, c.LegHigh, c.LegHigh + 9);
                    Padded(b, c.Deep, 22, 102, 95, 169, c.LegHigh + 9, c.SeatLow + 2, 1);
                }
                else Padded(b, c.Deep, 22, 103, 95, 172, c.LegHigh, c.SeatLow + 2, 1);
                Cushion(b, c.Body, 40, 105, 97, 175, c.SeatLow, 46, 6);
                Stitch(b, Ink(b, c.Ramp, FaceTop, c.Bias - 2), 43, 96, 46, 102, 96, 46);
                Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias + 1), 45, 175, 41, 100, 175, 41);
                Stitch(b, Ink(b, c.Ramp, FaceRight, c.Bias + 1), 105, 40, 41, 105, 170, 41);
                Stitch(b, Ink(b, c.Ramp, FaceRight, c.Bias - 1), 105, 98, c.SeatLow + 2, 105, 170, c.SeatLow + 2);
                if (c.Back == 1) for (double u = 56; u < 95; u += 22) for (double v = 112; v < 168; v += 24) Tuft(b, c.Ramp, FaceTop, c.Bias, u, v, 46);
                if (c.Back == 4) for (double v = 117; v < 165; v += 20) Stitch(b, Ink(b, c.Ramp, FaceTop, c.Bias - 1), 43, v, 46, 101, v, 46);
                SeatLeg(b, c.Legs, 96, 166, c.LegHigh, 3, 3);
                SeatLeg(b, c.Legs, 32, 166, c.LegHigh, -3, 3);
                // a folded blanket across the foot of the long seat
                Ramp pl = PillowRamp(b, false);
                Cushion(b, RMat.Of(pl), 36, 107, 142, 166, 44, 50, 3);
                b.Box(RMat.Of(pl, -1), 104, 107.5, 142, 166, 28, 47);
                Stitch(b, Pal.C(PillowSecond(b, pl), 2), 38, 150, 50.4, 104, 150, 50.4);
                Stitch(b, Pal.C(PillowSecond(b, pl), 2), 38, 158, 50.4, 104, 158, 50.4);
                for (double v = 144; v < 166; v += 7) b.Dot(Pal.C(pl, 3), 108, v, 27);
                return;
            }
            if (b.Is("side"))
            {
                // the back along the left side of the corner
                double top = c.Back == 2 || c.Back == 1 ? 80 : c.Back == 3 ? 70 : c.BackTop;
                Padded(b, c.Body, 2, 24, 22, 175, c.LegHigh, top, 6);
                Stitch(b, Ink(b, c.Ramp, FaceLeft, c.Bias + 1), 2, 26, top - 8, 2, 171, top - 8);
                Stitch(b, Ink(b, c.Ramp, FaceLeft, c.Bias - 1), 2, 26, c.LegHigh + 8, 2, 171, c.LegHigh + 8);
                Stitch(b, Ink(b, c.Ramp, FaceLeft, c.Bias - 1), 2, 98, c.LegHigh + 10, 2, 98, top - 10);
                Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias - 1), 6, 175, c.LegHigh + 4, 6, 175, top - 8);
                Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias + 1), 6, 175, top - 7, 20, 175, top - 7);
                if (c.Back == 1) b.Rod(c.Body, 'v', 22, 153, 13, top - 8, 10);
                SeatLeg(b, c.Legs, 8, 168, c.LegHigh, -3, 3);
                SeatLeg(b, c.Legs, 8, 95, c.LegHigh, -3, 0);
                return;
            }
            if (b.Is("back")) { SeatBack(b, c, 0, w); return; }
            if (b.Is("cushions"))
            {
                double top = c.PadTop;
                if (c.Back == 1) { BackCushions(b, c, 24, end, 3); return; }
                BackCushions(b, c, 105, end, 2);
                BackPad(b, c.Body, 40, 105, 20, 45, c.Back == 4 ? 41 : 39, 40, top);
                Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias + 1), 46, c.Back == 4 ? 41 : 39, top - 7, 100, c.Back == 4 ? 41 : 39, top - 7);
                return;
            }
            if (b.Is("side-cushions"))
            {
                double top = c.Back == 1 ? 74 : c.PadTop - 2;
                foreach (double[] s in new[] { new[] { 36.0, 98.0 }, new[] { 99.0, 160.0 } })
                {
                    // as a back cushion, turned to face right
                    b.Hull(c.Body, 18, s[0], 40, 38, s[0] + 1, 40, 38, s[1] - 1, 40, 18, s[1], 40,
                                   18, s[0], 48, 44, s[0], 48, 44, s[1], 48, 18, s[1], 48,
                                   18, s[0], top - 7, 34, s[0], top - 7, 34, s[1], top - 7, 18, s[1], top - 7,
                                   18, s[0] + 5, top, 30, s[0] + 5, top, 30, s[1] - 5, top, 18, s[1] - 5, top);
                    Stitch(b, Ink(b, c.Ramp, FaceRight, c.Bias + 1), 34, s[0] + 3, top - 7, 34, s[1] - 3, top - 7);
                    Stitch(b, Ink(b, c.Ramp, FaceRight, c.Bias - 1), 44, s[0], 49, 34, s[0], top - 8);
                    if (c.Back == 1) for (double z = 52; z < top - 12; z += 12) for (double v = s[0] + 10; v < s[1] - 6; v += 18) Tuft(b, c.Ramp, FaceRight, c.Bias, 44 - (z - 48) * 10 / 26, v, z);
                    else if (c.Back == 3) Tuft(b, c.Ramp, FaceRight, c.Bias, 38, (s[0] + s[1]) / 2, 66);
                    else if (c.Back == 4) for (double v = s[0] + 16; v < s[1] - 6; v += 16) Stitch(b, Ink(b, c.Ramp, FaceRight, c.Bias - 1), 43, v, 50, 34, v, top - 8);
                }
                return;
            }
            if (b.Is("arm-right")) { SeatArm(b, c, w, end, 24, 95); return; }
            bool right = b.Is("pillow-right");
            Ramp pr = PillowRamp(b, right);
            if (right) CornerPillow(b, pr, c.Pillow, end, -1, (b.State & 2) != 0);
            else ThrowPillow(b, pr, (c.Pillow + 1) % 4, PillowSecond(b, pr), 46, 66, 76, 46, 44, 82, 6);
        }

        // ---------- the armchair ----------

        static void PaintArmchair(HomeBrush b)
        {
            // 0 winged and buttoned, 1 a northern wooden frame, 2 a round shell on one foot, 3 a barrel (tub) chair, 4 a deep leather club chair
            if (b.Style == 2) { ShellChair(b); return; }
            if (b.Style == 3) { BarrelChair(b); return; }
            Cover c = SofaCover(b, b.Style == 1 ? 3 : b.Style == 4 ? 1 : 2);
            if (b.Style == 0) { c.Pattern = 0; c.Back = 1; c.BackTop = 100; c.PadTop = 96; c.ArmTop = 72; c.Studs = true; c.Pillow = -1; }
            if (b.Style == 1) { c.Arms = 4; c.ArmTop = 72; c.BackTop = 80; c.PadTop = 96; }
            if (b.Style == 4) { c.ArmTop = 76; c.BackTop = 90; c.PadTop = 90; c.LegHigh = 11; c.Back = 0; c.Pillow = -1; }
            double w = b.W, d = b.D;
            const double a = 18;
            if (b.Is("base"))
            {
                FloorShade(b, -2, w + 2, 0, d + 3);
                SeatFrame(b, c, a, w - a, 22, d);
                SeatCushion(b, c, a, w - a, 36, d, (b.State & 1) != 0, w / 2);
                return;
            }
            if (b.Is("back"))
            {
                if (b.Style == 1)
                {
                    // two wooden uprights with slats, the cushions rest against them
                    b.Box(b.Wood, 4, 11, 4, 13, 0, 98);
                    b.Box(b.Wood, w - 11, w - 4, 4, 13, 0, 98);
                    b.Box(b.Wood, 11, w - 11, 5, 11, 86, 96);
                    b.Box(b.Wood, 11, w - 11, 5, 11, 40, 48);
                    for (double u = 22; u < w - 20; u += 18.6) b.Box(b.WoodDark, u, u + 7, 6, 10, 48, 86);
                    Stitch(b, Pal.C(b.Colors.Wood, 3), 5, 4, 97, w - 5, 4, 97);
                    SeatLeg(b, 3, 10, 10, c.LegHigh, -3, -3);
                    SeatLeg(b, 3, w - 10, 10, c.LegHigh, 3, -3);
                    return;
                }
                SeatBack(b, c, b.Style == 0 ? 8 : 1, b.Style == 0 ? w - 8 : w - 1);
                return;
            }
            if (b.Is("cushions"))
            {
                if (b.Style == 0)
                {
                    Padded(b, c.Body, a, w - a, 24, 43, 40, 88, 4);
                    b.Rod(c.Body, 'u', a - 4, w - 2 * a + 8, 33, 90, 9);
                    Quilting(b, c, a + 6, w - a - 4, 43, 54, 80);
                    return;
                }
                if (b.Style == 4) { BackCushions(b, c, a - 13, w - a + 13, 1); return; }
                // two loose pillows, one above the other
                BackPad(b, c.Body, a - 9, w - a + 9, 20, 45, 41, 40, 74);
                BackPad(b, c.Body, a - 7, w - a + 7, 18, 41, 39, 70, 96);
                Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias - 2), a + 4, 43, 72, w - a - 4, 43, 72);
                Tuft(b, c.Ramp, FaceFront, c.Bias, w / 2, 44, 58);
                return;
            }
            bool left = b.Is("arm-left");
            SeatArm(b, c, left ? 0 : w, left ? a : w - a, 24, d);
            if (b.Style == 0)
            {
                // the wing: it comes forward beside the head
                seatRise = SeatBackRise(b);
                double lo = left ? 0 : w - 15, hi = left ? 15 : w;
                b.Hull(c.Body, lo, 14, 55, hi, 14, 55, lo, 44, 62, hi, 44, 62, lo, 55, 80, hi, 55, 80, lo, 50, 96, hi, 50, 96, lo, 38, 106, hi, 38, 106, lo, 14, 106, hi, 14, 106);
                double face = left ? hi : lo;
                Stitch(b, Ink(b, c.Ramp, left ? FaceRight : FaceLeft, c.Bias - 1), face, 32, 66, face, 32, 92);
                double edge = (lo + hi) / 2;
                Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias + 1), edge, 44, 62, edge, 55, 80);
                Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias + 1), edge, 55, 80, edge, 50, 96);
                Stitch(b, Ink(b, c.Ramp, FaceFront, c.Bias + 1), edge, 50, 96, edge, 38, 106);
                seatRise = 1;
            }
        }

        // a shell chair: a curved shell with a pad in it on one slim foot
        static void ShellChair(HomeBrush b)
        {
            Ramp shell = b.Colors.Fabric, pad = PillowRamp(b, false);
            RMat m = RMat.Of(shell), cloth = RMat.Of(pad);
            if (b.Is("base"))
            {
                FloorShade(b, 18, 82, 28, 92);
                b.Post(b.Metal, 50, 60, 0, 4, 28, 24);
                b.Post(b.Metal, 50, 60, 4, 28, 7, 6);
                b.Post(b.Metal, 50, 60, 28, 6, 12, 16);
                // the bowl of the seat
                b.Hull(m, 34, 38, 32, 66, 38, 32, 72, 58, 32, 62, 76, 32, 38, 76, 32, 28, 58, 32,
                          20, 22, 40, 80, 22, 40, 88, 56, 40, 76, 92, 40, 24, 92, 40, 12, 56, 40);
                bool used = (b.State & 1) != 0;
                Cushion(b, used ? RMat.Of(pad, -1) : cloth, 22, 78, 36, 91, 38, used ? 43 : 46, 5);
                Stitch(b, Ink(b, shell, FaceFront, 1), 26, 92, 39, 74, 92, 39);
                Stitch(b, Ink(b, pad, FaceTop, -1), 28, 84, used ? 43 : 46, 72, 84, used ? 43 : 46);
                return;
            }
            if (b.Is("back"))
            {
                // the shell behind: a middle panel and two that turn forward, with a rounded head
                b.Hull(m, 28, 8, 42, 72, 8, 42, 28, 24, 42, 72, 24, 42, 12, 2, 70, 88, 2, 70, 12, 22, 70, 88, 22, 70, 12, 2, 94, 88, 2, 94, 12, 20, 94, 88, 20, 94, 28, 4, 103, 72, 4, 103, 28, 16, 103, 72, 16, 103);
                b.Hull(m, 8, 20, 44, 28, 8, 44, 28, 20, 44, 14, 36, 44, 0, 18, 66, 16, 2, 74, 16, 18, 74, 8, 36, 66, 4, 16, 90, 18, 4, 96, 18, 14, 96, 10, 32, 90);
                b.Hull(m, 92, 20, 44, 72, 8, 44, 72, 20, 44, 86, 36, 44, 100, 18, 66, 84, 2, 74, 84, 18, 74, 92, 36, 66, 96, 16, 90, 82, 4, 96, 82, 14, 96, 90, 32, 90);
                Stitch(b, Ink(b, shell, FaceBack, 1), 32, 2, 90, 68, 2, 90);
                Stitch(b, Ink(b, shell, FaceBack, -1), 50, 3, 44, 50, 2, 88);
                return;
            }
            if (b.Is("cushions"))
            {
                BackPad(b, cloth, 18, 82, 22, 44, 40, 40, 90);
                for (double z = 58; z <= 78; z += 20) { Tuft(b, pad, FaceFront, 0, 40, PadFront(44, 40, 40, 90, z), z); Tuft(b, pad, FaceFront, 0, 60, PadFront(44, 40, 40, 90, z), z); }
                Tuft(b, pad, FaceFront, 0, 50, PadFront(44, 40, 40, 90, 68), 68);
                return;
            }
            bool left = b.Is("arm-left");
            double o = left ? 3 : 97, i = left ? 17 : 83;
            // the lips of the shell that run down to the front
            b.Hull(m, o, 22, 36, i, 22, 36, o, 22, 80, i, 22, 80, o, 52, 70, i, 52, 70, o, 84, 54, i, 84, 54, o, 84, 36, i, 84, 36);
            Stitch(b, Ink(b, shell, FaceTop, -1), (o + i) / 2, 26, 79, (o + i) / 2, 50, 71);
            Stitch(b, Ink(b, shell, FaceTop, -1), (o + i) / 2, 52, 70, (o + i) / 2, 82, 55);
        }

        // a barrel chair: arms and back one rounded band, channelled inside, on short tapered legs
        static void BarrelChair(HomeBrush b)
        {
            Ramp cloth = b.Colors.Fabric;
            RMat m = RMat.Of(cloth), deep = RMat.Of(cloth, -1);
            Cover c = SofaCover(b, 0);
            c.LegHigh = 14; c.Legs = 3; c.SeatLow = 28;
            if (b.Is("base"))
            {
                FloorShade(b, 0, 100, 4, 97);
                Padded(b, deep, 18, 82, 22, 90, 14, 32, 3);
                SeatCushion(b, c, 18, 82, 36, 93, (b.State & 1) != 0, 50);
                Stitch(b, Pal.C(b.Colors.Metal, 3), 18, 90, 16, 82, 90, 16);
                return;
            }
            if (b.Is("back"))
            {
                b.Hull(m, 18, 2, 14, 82, 2, 14, 100, 24, 14, 0, 24, 14, 18, 2, 72, 82, 2, 72, 100, 24, 72, 0, 24, 72, 22, 8, 78, 78, 8, 78, 92, 24, 78, 8, 24, 78);
                Stitch(b, Ink(b, cloth, FaceBack, 1), 20, 2, 70, 80, 2, 70);
                for (double u = 30; u <= 72; u += 13.4) { Stitch(b, Ink(b, cloth, FaceBack, -1), u, 2, 18, u, 2, 68); Stitch(b, Ink(b, cloth, FaceBack, 1), u + 6.3, 2, 18, u + 6.3, 2, 68); }
                SeatLeg(b, 3, 22, 12, 14, -3, -3);
                SeatLeg(b, 3, 78, 12, 14, 3, -3);
                return;
            }
            if (b.Is("cushions"))
            {
                Padded(b, m, 18, 82, 24, 42, 40, 76, 4);
                for (double u = 26; u < 78; u += 13.4) b.Rod(m, 'v', 36, 1, u + 3, 74, 6);
                for (double u = 31.4; u < 78; u += 13.4) { Stitch(b, Ink(b, cloth, FaceFront, -2), u, 42, 48, u, 42, 74); Stitch(b, Ink(b, cloth, FaceFront, 1), u + 6.3, 42, 48, u + 6.3, 42, 72); }
                // a small round-cornered cushion for the small of the back
                Ramp pr = PillowRamp(b, false);
                Cushion(b, RMat.Of(pr), 28, 72, 40, 46, 45, 60, 4);
                Stitch(b, Pal.C(PillowSecond(b, pr), 2), 34, 46, 52, 66, 46, 52, 2, 1);
                return;
            }
            bool left = b.Is("arm-left");
            double o = left ? 0 : 100, i = left ? 18 : 82, near = left ? 5 : 95;
            b.Hull(m, o, 24, 14, i, 24, 14, o, 76, 14, i, 90, 14, near, 90, 14,
                      o, 24, 72, i, 24, 72, o, 76, 68, i, 90, 66, near, 90, 66,
                      left ? 6 : 94, 24, 77, i, 24, 77, left ? 6 : 94, 74, 73, i, 84, 71);
            Stitch(b, Ink(b, cloth, FaceTop, -1), (o + i) / 2, 26, 77, (o + i) / 2, 78, 73);
            Stitch(b, Ink(b, cloth, FaceFront, 1), left ? 6 : 82, 90, 62, left ? 18 : 94, 90, 62);
            for (double v = 36; v < 76; v += 13) Stitch(b, Ink(b, cloth, left ? FaceLeft : FaceRight, -1), o, v, 18, o, v, 66);
            SeatLeg(b, 3, left ? 10 : 90, 80, 14, left ? -3 : 3, 3);
        }

        // ---------- the pouffe ----------

        // a round slice of a drum around the middle of the pouffe
        static void Drum(HomeBrush b, RMat m, double z0, double z1, double r0, double r1)
        {
            const double K = HomeScale.PxPerCm, c = 30;
            b.S.Frustum(m, 'z', c * K, c * K, z0 * K, (z1 - z0) * K, r0 * K, r1 * K, 16);
        }

        // a line over the surface of a round pouffe at the angle "an", through places given as radius and height
        static void Meridian(HomeBrush b, Ramp cloth, int bias, double an, params double[] rz)
        {
            const double c = 30;
            double cu = Math.Cos(an), sv = Math.Sin(an);
            for (int k = 0; k + 3 < rz.Length; k += 2)
            {
                double[] face = rz[k + 1] == rz[k + 3] ? FaceTop : new[] { cu, sv, 0.3 };
                Stitch(b, Ink(b, cloth, face, bias), c + cu * rz[k], c + sv * rz[k], rz[k + 1], c + cu * rz[k + 2], c + sv * rz[k + 2], rz[k + 3]);
            }
        }

        static void PaintPouffe(HomeBrush b)
        {
            // 0 round stitched leather, 1 buttoned square on legs, 2 knitted, 3 a bean bag, 4 a kilim cube
            bool used = (b.State & 1) != 0;
            Ramp cloth = b.Colors.Fabric, other = PillowRamp(b, false);
            if (other == cloth) other = Ramp.Cream;
            double top = used ? 42 : 45.5;
            RMat m = RMat.Of(cloth), deep = RMat.Of(cloth, -1), trim = RMat.Of(other);
            const double c = 30;
            FloorShade(b, 0, 60, 1, 61);
            switch (b.Style)
            {
                case 1:
                    {
                        foreach (double u in new[] { 8.0, 52.0 }) foreach (double v in new[] { 8.0, 52.0 }) SeatLeg(b, 2, u, v, 16, 0, 0);
                        b.Box(b.Wood, 4, 56, 4, 56, 14, 21);
                        Cushion(b, m, 3, 57, 3, 57, 21, top, 7);
                        Stitch(b, Ink(b, cloth, FaceFront, 1), 8, 57, top - 8, 52, 57, top - 8);
                        Stitch(b, Ink(b, cloth, FaceRight, 1), 57, 8, top - 8, 57, 52, top - 8);
                        foreach (double u in new[] { 17.0, 30.0, 43.0 }) foreach (double v in new[] { 17.0, 30.0, 43.0 }) { b.Dot(Ink(b, cloth, FaceTop, -2), u, v, top); b.Dot(Ink(b, cloth, FaceTop, -1), u + 6, v, top); b.Dot(Ink(b, cloth, FaceTop, -1), u, v + 6, top); }
                        for (double u = 8; u < 55; u += 9) { b.Dot(Pal.C(Ramp.Yellow, ToneOfFace(b, FaceFront)), u, 57, 24); b.Dot(Pal.C(Ramp.Yellow, ToneOfFace(b, FaceRight)), 57, u, 24); }
                        Stitch(b, Pal.C(b.Colors.Wood, 3), 5, 56, 20, 55, 56, 20);
                        return;
                    }
                case 2:
                    {
                        double[] radius = { 24, 29, 30, 29.5, 26, 20 };
                        for (int k = 0; k < 5; k++) Drum(b, k % 2 == 0 ? m : trim, k * (top - 4) / 5, (k + 1) * (top - 4) / 5, radius[k], radius[k + 1]);
                        Drum(b, m, top - 4, top, 20, 14);
                        // the knit: stitches lie in ribs that go round, light and dark one after the other
                        for (int ring = 0; ring < 5; ring++)
                        {
                            double z = (ring + 0.5) * (top - 4) / 5, rr = (radius[ring] + radius[ring + 1]) / 2 + 0.3;
                            Ramp r = ring % 2 == 0 ? cloth : other;
                            for (int k = 0; k < 32; k++)
                            {
                                double an = (k + (ring % 2) * 0.5) * Math.PI / 16, cu = Math.Cos(an), sv = Math.Sin(an);
                                double[] face = { cu, sv, 0 };
                                b.Dot(Ink(b, r, face, k % 2 == 0 ? -1 : 1), c + cu * rr, c + sv * rr, z + (k % 2 == 0 ? -2 : 2));
                            }
                        }
                        for (int k = 0; k < 24; k++)
                        {
                            double an = k * Math.PI / 12, cu = Math.Cos(an), sv = Math.Sin(an);
                            b.Dot(Ink(b, other, FaceTop, k % 2 == 0 ? -1 : 0), c + cu * 13, c + sv * 13, top);
                            if (k % 2 == 0) b.Dot(Ink(b, cloth, FaceTop, -1), c + cu * 6, c + sv * 6, top);
                        }
                        return;
                    }
                case 3:
                    {
                        // a sack of beads: wide and slumped at the foot, a soft dome above, the neck tied at the back
                        Drum(b, deep, 0, 5, 26, 30);
                        Drum(b, m, 5, 17, 31, 30);
                        Drum(b, m, 17, 29, 30, 25);
                        Drum(b, m, 29, 38, 25, 18);
                        Drum(b, m, 38, top, 18, 9);
                        b.Box(trim, 8, 17, c - 5, c + 5, 38, top + 2);
                        b.Box(m, 6, 14, c - 8, c + 8, top + 2, top + 6);
                        for (int k = 0; k < 6; k++) Meridian(b, cloth, -2, Math.PI / 3 * k + 0.5, 9, top, 18, 38, 25.2, 29, 30.2, 17, 31.2, 6);
                        // a patch on its side and a loop to carry it by
                        Stitch(b, Pal.C(other, 3), c + 6, c + 27.5, 24, c + 14, c + 24, 24);
                        Stitch(b, Pal.C(other, 2), c + 6, c + 27.5, 17, c + 14, c + 24, 17);
                        Stitch(b, Pal.C(other, 2), 10, c - 7, top + 6, 10, c + 7, top + 6, 2, 1);
                        return;
                    }
                case 4:
                    {
                        Ramp red = cloth == Ramp.Red || cloth == Ramp.Terra ? cloth : Ramp.Terra, dark = b.Colors.Wood == Ramp.Terra ? Ramp.Blue : Ramp.Slate;
                        Cushion(b, RMat.Of(red), 4, 56, 4, 56, 2, top, 4);
                        // woven bands round it with a row of diamonds between them, fringe at the floor
                        b.Box(RMat.Of(dark), 3.6, 56.4, 3.6, 56.4, 7, 13);
                        b.Box(trim, 3.6, 56.4, 3.6, 56.4, 33, 38);
                        for (double s = 6; s < 56; s += 9)
                        {
                            b.Box(RMat.Of(Ramp.Cream), s, s + 4, 54, 58, 0, 3);
                            b.Box(RMat.Of(Ramp.Cream), 54, 58, s, s + 4, 0, 3);
                            b.Box(RMat.Of(Ramp.Cream), 2, 6, s, s + 4, 0, 3);
                            b.Box(RMat.Of(Ramp.Cream), s, s + 4, 2, 6, 0, 3);
                        }
                        foreach (double[] face in new[] { FaceFront, FaceRight, FaceLeft, FaceBack })
                        {
                            for (double s = 16; s <= 46; s += 29)
                            {
                                double u = face == FaceFront || face == FaceBack ? s : face == FaceRight ? 56.2 : 3.8;
                                double v = face == FaceRight || face == FaceLeft ? s : face == FaceFront ? 56.2 : 3.8;
                                double du = face == FaceFront || face == FaceBack ? 6.3 : 0, dv = du > 0 ? 0 : 6.3;
                                int pale = Pal.C(Ramp.Cream, ToneOfFace(b, face)), gold = Pal.C(Ramp.Yellow, ToneOfFace(b, face));
                                b.Dot(gold, u, v, 23); b.Dot(pale, u, v, 29); b.Dot(pale, u, v, 17);
                                b.Dot(pale, u - du, v - dv, 23); b.Dot(pale, u + du, v + dv, 23);
                                b.Dot(gold, u - du * 2, v - dv * 2, 23); b.Dot(gold, u + du * 2, v + dv * 2, 23);
                            }
                        }
                        Stitch(b, Pal.C(Ramp.Cream, 3), 6, 56.2, 40, 54, 56.2, 40, 1, 1);
                        Stitch(b, Pal.C(Ramp.Cream, 2), 56.2, 6, 40, 56.2, 54, 40, 1, 1);
                        for (double s = 10; s < 52; s += 8.9) { b.Dot(Pal.C(dark, 2), s, 18, top); b.Dot(Pal.C(Ramp.Cream, 3), s, 30, top); b.Dot(Pal.C(dark, 2), s, 42, top); }
                        return;
                    }
                default:
                    {
                        // round leather: a darker foot, a welt of the second colour round its middle and seamed wedges on top
                        Drum(b, deep, 0, 6, 24, 28);
                        Drum(b, m, 6, 20, 29, 30);
                        Drum(b, trim, 20, 24, 30.6, 30.6);
                        Drum(b, m, 24, 36, 30, 27);
                        Drum(b, m, 36, top, 27, 20);
                        for (int k = 0; k < 6; k++)
                        {
                            double an = Math.PI / 3 * k + 0.5;
                            Meridian(b, cloth, -2, an, 3, top, 20, top, 27, 36, 30, 25);
                            Meridian(b, cloth, -1, an, 30, 19, 29, 7);
                        }
                        for (int k = 0; k < 20; k++)
                        {
                            double an = k * Math.PI / 10, cu = Math.Cos(an), sv = Math.Sin(an);
                            b.Dot(Ink(b, cloth, FaceTop, 0), c + cu * 17, c + sv * 17, top);
                        }
                        b.Dot(Pal.C(other, 3), c, c, top); b.Dot(Pal.C(other, 2), c + 6, c, top); b.Dot(Pal.C(other, 2), c, c + 6, top); b.Dot(Pal.C(other, 1), c + 6, c + 6, top);
                        return;
                    }
            }
        }

        // ---------- the divan ----------

        static void PaintDivan(HomeBrush b)
        {
            // 0 kilim cover, 1 a lace valance and flowered cushions, 2 carved wood with a spindle back, 3 plain velvet with tassels
            Ramp cloth = b.Colors.Fabric;
            Ramp cover = b.Style == 0 ? (cloth == Ramp.Terra ? Ramp.Red : Ramp.Terra) : b.Style == 2 ? b.Colors.Linen : cloth;
            Ramp second = b.Style == 0 ? (cloth == Ramp.Terra || cloth == Ramp.Red || cloth == Ramp.Sand ? Ramp.Blue : cloth) : PillowRamp(b, false);
            if (second == cover) second = Ramp.Slate;
            double w = b.W, d = b.D;
            RMat mat = RMat.Of(cover);
            int pale = Pal.C(Ramp.Cream, 3), gold = Pal.C(Ramp.Yellow, 3);

            if (b.Is("base"))
            {
                FloorShade(b, -3, w + 3, 0, d + 3);
                DivanBench(b, 22, w - 22, cover, second);
                for (int k = 0; k < b.Piece.Places.Count; k++)
                    if ((b.State & (1 << k)) != 0)
                    {
                        double u = b.Piece.Places[k].U;
                        b.Box(RMat.Of(cover, -2), u - 30, u + 30, 34, d - 12, 43.6, 44.8);
                    }
                return;
            }
            if (b.Is("back"))
            {
                DivanBench(b, 0, w, cover, second);
                if (b.Style == 2)
                {
                    // a wooden back: posts with knobs, turned spindles and a carved rail
                    foreach (double u in new[] { 3.0, w - 9 }) { b.Box(b.Wood, u, u + 6, 2, 9, 0, 82); b.Ball(b.WoodLight, u + 3, 5.5, 85, 4.4); }
                    b.Box(b.Wood, w / 2 - 3, w / 2 + 3, 2, 9, 0, 80);
                    b.Box(b.Wood, 9, w - 9, 3, 8, 70, 80);
                    for (double u = 16; u < w - 12; u += 12.6) b.Post(b.Wood, u, 5.5, 44, 26, 3.2, 3.2);
                    Stitch(b, Pal.C(b.Colors.Wood, 3), 14, 8, 75, w - 14, 8, 75, 2, 2);
                    Stitch(b, Pal.C(b.Colors.Wood, 3), 14, 3, 75, w - 14, 3, 75, 2, 2);
                    return;
                }
                // a board along the wall behind the cushions, a runner woven or laid over its top
                Padded(b, RMat.Of(b.Colors.Wood, b.Colors.WoodBias - 1), 0, w, 2, 12, 20, 58, 1);
                Padded(b, mat, 2, w - 2, 6, 24, 44, 60, 4);
                b.Box(b.Wood, 0, w, 1, 12.5, 55, 59);
                for (double u = 8; u < w - 30; u += 58)
                {
                    int dark = Pal.C(b.Colors.Wood, 0), lit = Pal.C(b.Colors.Wood, ToneOfFace(b, FaceBack) + 1);
                    Stitch(b, dark, u, 2, 50, u + 49, 2, 50); Stitch(b, dark, u, 2, 26, u, 2, 50);
                    Stitch(b, lit, u, 2, 26, u + 49, 2, 26); Stitch(b, lit, u + 49, 2, 26, u + 49, 2, 50);
                }
                return;
            }
            if (b.Is("cushions"))
            {
                // a row of square cushions leaning against the wall
                int n = 4;
                double each = (w - 16) / n;
                for (int k = 0; k < n; k++)
                {
                    double u0 = 8 + each * k + 1.2, u1 = 8 + each * (k + 1) - 1.2, mid = (u0 + u1) / 2;
                    Ramp r = b.Style == 2 ? (k % 2 == 0 ? cloth : second) : b.Style == 3 ? (k % 2 == 0 ? cover : second) : (k % 2 == 0 ? second : cover);
                    double top = 79 - (k % 2) * 2;
                    BackPad(b, RMat.Of(r), u0, u1, 16, 45, 40, 42, top);
                    Func<double, double> face = delegate(double z) { return PadFront(45, 40, 42, top, z) + 0.3; };
                    Stitch(b, Ink(b, r, FaceFront, 1), u0 + 4, 40.3, top - 7, u1 - 4, 40.3, top - 7);
                    if (b.Style == 0)
                    {
                        // one woven band across
                        Stitch(b, pale, u0 + 3, face(64), 64, u1 - 3, face(64), 64);
                        Stitch(b, Pal.C(Ramp.Cream, 2), u0 + 3, face(57), 57, u1 - 3, face(57), 57);
                    }
                    else if (b.Style == 1)
                    {
                        foreach (double[] f in new[] { new[] { -7.0, 66 }, new[] { 8.0, 54 } })
                        { b.Dot(gold, mid + f[0], face(f[1]), f[1]); b.Dot(pale, mid + f[0] + 6.3, face(f[1]), f[1]); b.Dot(pale, mid + f[0], face(f[1] + 6), f[1] + 6); b.Dot(pale, mid + f[0] - 6.3, face(f[1]), f[1]); b.Dot(pale, mid + f[0], face(f[1] - 6), f[1] - 6); }
                    }
                    else if (b.Style == 3)
                    {
                        Tuft(b, r, FaceFront, 0, mid, face(61), 61);
                        b.Dot(gold, u0 + 3, face(top - 6), top - 5); b.Dot(gold, u1 - 3, face(top - 6), top - 5); b.Dot(gold, u0 + 3, face(48), 48); b.Dot(gold, u1 - 3, face(48), 48);
                    }
                    else Stitch(b, Ink(b, r, FaceFront, -1), u0 + 6, face(60), 60, u1 - 6, face(60), 60, 2, 1);
                }
                return;
            }
            bool left = b.Is("end-left");
            double a = left ? 0 : w - 22, e = left ? 22 : w;
            DivanBench(b, a, e, cover, second);
            if (b.Style == 2)
            {
                // a low wooden side with turned knob
                double u = left ? 1 : w - 8;
                b.Box(b.Wood, u, u + 7, 24, 90, 44, 62);
                b.Ball(b.WoodLight, u + 3.5, 86, 66, 4.4);
                Stitch(b, Pal.C(b.Colors.Wood, 3), u + 3.5, 28, 62, u + 3.5, 78, 62, 3, 2);
            }
            // the bolster: a roll with a button at its end
            double m0 = left ? 12 : w - 12;
            Ramp br = b.Style == 2 ? cloth : second;
            b.Rod(RMat.Of(br), 'v', 24, 62, m0, 54, 10);
            b.Rod(RMat.Of(br, -1), 'v', 86, 1.5, m0, 54, 7);
            b.Dot(gold, m0, 88, 54);
            if (b.Style == 0) foreach (double v in new[] { 36.0, 70.0 }) b.Rod(RMat.Of(Ramp.Cream), 'v', v, 7, m0, 54, 10.5);
            else foreach (double v in new[] { 34.0, 76.0 })
                for (int k = 1; k < 6; k++) { double an = k * Math.PI / 6; b.Dot(Pal.C(Ramp.Yellow, k < 3 ? 2 : 3), m0 + Math.Cos(an) * 10.2, v, 54 + Math.Sin(an) * 10.2); }
            if (b.Style == 3) { Stitch(b, gold, m0, 88, 52, m0, 88, 42); b.Dot(gold, m0 - 3, 88.4, 41); b.Dot(gold, m0 + 3, 88.4, 41); }
        }

        // the wooden bench of a divan with its mattress and cover, from u0 to u1
        static void DivanBench(HomeBrush b, double u0, double u1, Ramp cover, Ramp second)
        {
            double d = b.D;
            bool back = u1 - u0 > 100 && u0 <= 0;                  // the strip behind the cushions
            double v0 = back ? 4 : 22, v1 = back ? 24 : d;
            bool endL = u0 <= 0 && !back, endR = u1 >= b.W && !back;
            // the bench and its feet
            b.Box(b.Wood, u0 + (endL ? 2 : 0), u1 - (endR ? 2 : 0), v0, v1 - 5, 8, 28);
            if (back || endL) { b.Box(b.WoodDark, u0 + 3, u0 + 11, back ? 5 : v1 - 14, back ? 12 : v1 - 6, 0, 8); }
            if (back || endR) { b.Box(b.WoodDark, u1 - 11, u1 - 3, back ? 5 : v1 - 14, back ? 12 : v1 - 6, 0, 8); }
            if (!back && !endL && !endR)
            {
                // panels carved into its front
                int n = 4;
                double each = (u1 - u0) / n;
                for (int k = 0; k < n; k++)
                {
                    double a = u0 + each * k + 6, z = u0 + each * (k + 1) - 6;
                    b.Box(b.WoodDark, a, z, v1 - 8, v1 - 4.4, 12, 24);
                    Stitch(b, Pal.C(b.Colors.Wood, 3), a + 2, v1 - 4, 13, z - 2, v1 - 4, 13);
                    b.Dot(Pal.C(b.Style == 2 ? Ramp.Yellow : b.Colors.Wood, 3), (a + z) / 2, v1 - 4, 19);
                    b.Dot(Pal.C(b.Colors.Wood, 2), (a + z) / 2 - 6.3, v1 - 4, 19); b.Dot(Pal.C(b.Colors.Wood, 2), (a + z) / 2 + 6.3, v1 - 4, 19);
                }
                b.Box(b.WoodDark, u0 + 3, u0 + 9, v1 - 14, v1 - 6, 0, 8);
                b.Box(b.WoodDark, u1 - 9, u1 - 3, v1 - 14, v1 - 6, 0, 8);
            }
            // the mattress under its cover
            RMat m = RMat.Of(cover);
            Cushion(b, m, u0, u1, v0, v1, 28, 44, back ? 1 : 5);
            if (back) return;
            int pale = Pal.C(Ramp.Cream, ToneOfFace(b, FaceFront));
            if (b.Style == 0)
            {
                // the kilim hangs over the front: two broad bands and a fringe, and one band runs over the seat
                b.Box(RMat.Of(cover), u0, u1, v1 - 4, v1 + 0.8, 20, 40);
                RMat band = RMat.Of(second);
                b.Box(band, u0, u1, v1 - 3, v1 + 1.4, 27, 35);
                Stitch(b, pale, u0 + 2, v1 + 1.6, 31, u1 - 2, v1 + 1.6, 31);
                for (double u = u0 + 3; u < u1 - 2; u += 12.6) b.Box(RMat.Of(Ramp.Cream), u, u + 6.3, v1 - 3, v1, 14, 20);
                b.Box(band, u0, u1, d - 18, d - 8, 43.4, 44.5);
            }
            else if (b.Style == 1)
            {
                // a pale valance with a scalloped lace edge
                RMat lace = RMat.Of(Ramp.Cream);
                b.Box(lace, u0, u1, v1 - 4, v1 + 0.8, 17, 31);
                for (double u = u0 + 3; u < u1 - 3; u += 12.6) { b.Box(lace, u, u + 8, v1 - 3, v1 + 0.6, 12, 18); b.Dot(Pal.C(Ramp.Cream, 0), u + 4, v1 + 1, 22); }
                Stitch(b, Pal.C(Ramp.Cream, 1), u0 + 1, v1 + 1, 27, u1 - 1, v1 + 1, 27);
                Stitch(b, Ink(b, cover, FaceFront, 1), u0 + 3, v1, 39, u1 - 3, v1, 39);
                for (double u = u0 + 14; u < u1 - 10; u += 36) { b.Dot(Pal.C(Ramp.Yellow, 3), u, 62, 44); b.Dot(Pal.C(Ramp.Cream, 3), u + 6.3, 62, 44); b.Dot(Pal.C(Ramp.Cream, 3), u - 6.3, 62, 44); b.Dot(Pal.C(Ramp.Cream, 3), u, 56, 44); b.Dot(Pal.C(Ramp.Cream, 3), u, 68, 44); }
            }
            else
            {
                Stitch(b, Ink(b, cover, FaceFront, 1), u0 + 3, v1, 39, u1 - 3, v1, 39);
                Stitch(b, Ink(b, cover, FaceFront, -1), u0 + 3, v1, 31, u1 - 3, v1, 31);
                if (b.Style == 3)
                {
                    int gold = Pal.C(Ramp.Yellow, ToneOfFace(b, FaceFront));
                    for (double u = u0 + 5; u < u1 - 3; u += 9.4) { b.Box(RMat.Of(Ramp.Yellow), u, u + 3.4, v1 - 4, v1 - 0.6, 20, 28); b.Dot(gold, u + 1.7, v1, 19); }
                    Stitch(b, gold, u0 + 2, v1, 30, u1 - 2, v1, 30);
                }
                for (double u = u0 + (u1 - u0) / 3; u < u1 - 10; u += (u1 - u0) / 3) Stitch(b, Ink(b, cover, FaceTop, -1), u, 30, 44, u, d - 6, 44);
            }
        }

        // ---------- the rocking chair ----------

        static void PaintRockingChair(HomeBrush b)
        {
            // 0 turned spindles, 1 bentwood and cane, 2 upholstered, 3 wicker with a blanket
            double w = b.W;
            bool wicker = b.Style == 3;
            // its members are only a pixel or two thick: a dark line round them would leave nothing else, so they have none and a colour that stands off the floor
            Ramp woodRamp = wicker ? Ramp.Sand : b.Style == 0 ? (b.Colors.Front == Ramp.Wood ? Ramp.Cream : b.Colors.Front) : Ramp.Terra;
            RMat wood = RMat.Of(woodRamp, wicker ? -1 : b.Style == 2 ? -1 : 0);
            wood.NoOutline = true;
            Ramp cloth = b.Style == 2 ? b.Colors.Fabric : PillowRamp(b, false);
            int high = Pal.C(woodRamp, wicker ? 2 : 3), low = Pal.C(woodRamp, 0);
            bool left = b.Is("side-left");
            if (left || b.Is("side-right"))
            {
                double u0 = left ? 0 : w - 11, u1 = u0 + 11;
                // the curved runner
                for (double v = 1; v < 92; v += 7)
                {
                    double za = RunnerAt(v), zb = RunnerAt(v + 7);
                    b.Hull(wood, u0 + 1, v, za, u1 - 1, v, za, u0 + 1, v + 7.8, zb, u1 - 1, v + 7.8, zb, u0 + 1, v, za + 9, u1 - 1, v, za + 9, u0 + 1, v + 7.8, zb + 9, u1 - 1, v + 7.8, zb + 9);
                }
                // the two legs, the armrest and what fills the side
                b.Box(wood, u0 + 1.5, u1 - 1.5, 71, 80, RunnerAt(75) + 6, 62);
                b.Box(wood, u0 + 1.5, u1 - 1.5, 15, 24, RunnerAt(19) + 6, 62);
                b.Box(wood, u0 + 1, u1 - 1, 23, 72, 22, 28);
                if (b.Style == 2)
                {
                    Cushion(b, RMat.Of(cloth), u0 - 1, u1 + 1, 18, 80, 58, 68, 4);
                    Stitch(b, Pal.C(cloth, 3), (u0 + u1) / 2, 24, 68, (u0 + u1) / 2, 74, 68, 3, 2);
                    Padded(b, RMat.Of(cloth, -1), u0 + 2, u1 - 2, 23, 72, 28, 48, 1);
                }
                else if (b.Style == 1)
                {
                    // one bent rod from the back down to the front of the runner
                    b.Rod(wood, 'v', 14, 56, (u0 + u1) / 2, 62, 4);
                    for (double v = 70; v < 86; v += 4) b.Box(wood, u0 + 1.5, u1 - 1.5, v, v + 5, 60 - (v - 70) * 1.4, 66 - (v - 70) * 1.4);
                    b.Rod(wood, 'v', 30, 40, (u0 + u1) / 2, 44, 3.2);
                }
                else
                {
                    b.Box(wood, u0, u1, 14, 86, 60, 68);
                    Stitch(b, high, (u0 + u1) / 2, 18, 68, (u0 + u1) / 2, 82, 68);
                    if (wicker)
                    {
                        b.Box(wood, u0 + 3, u1 - 3, 23, 72, 28, 60);
                        for (double z = 34; z < 60; z += 8)
                        {
                            double[] face = left ? FaceLeft : FaceRight;
                            double u = left ? u0 + 3 : u1 - 3;
                            Stitch(b, Pal.C(Ramp.Wood, 2), u, 25, z, u, 70, z, 1, 1);
                            Stitch(b, Ink(b, Ramp.Sand, face, 1), u, 28, z + 4, u, 70, z + 4, 1, 1);
                        }
                    }
                    else foreach (double v in new[] { 38.0, 55.0 }) b.Post(wood, (u0 + u1) / 2, v, 28, 32, 3.2, 3.2);
                }
                Stitch(b, high, (u0 + u1) / 2, 4, RunnerAt(4) + 9, (u0 + u1) / 2, 30, RunnerAt(30) + 9);
                Stitch(b, high, (u0 + u1) / 2, 62, RunnerAt(62) + 9, (u0 + u1) / 2, 90, RunnerAt(90) + 9);
                return;
            }
            if (b.Is("seat"))
            {
                FloorShade(b, 4, w - 4, 4, 92);
                b.Box(wood, 10, w - 10, 24, 80, 34, 40);
                b.Box(wood, 8, w - 8, 72, 78, 18, 24);                    // the front stretcher
                Stitch(b, high, 10, 80, 39, w - 10, 80, 39);
                bool used = (b.State & 1) != 0;
                if (b.Style == 1)
                {
                    // a cane seat
                    b.Box(RMat.Of(Ramp.Sand), 13, w - 13, 27, 77, 39, 41);
                    for (double u = 16; u < w - 14; u += 9) for (double v = 32; v < 74; v += 9) b.Dot(Pal.C(Ramp.Sand, 1), u, v, 41);
                    return;
                }
                Cushion(b, RMat.Of(cloth), 11, w - 11, 26, 81, 39, used ? 43 : 46.5, 4);
                Stitch(b, Pal.C(cloth, ToneOfFace(b, FaceFront) + 1), 15, 81, used ? 40 : 43, w - 15, 81, used ? 40 : 43);
                if (!used) Tuft(b, cloth, FaceTop, 0, w / 2, 54, 46.5);
                // the ties at the back corners
                b.Box(RMat.Of(cloth, -1), 10, 13, 24, 28, 30, 40); b.Box(RMat.Of(cloth, -1), w - 13, w - 10, 24, 28, 30, 40);
                return;
            }
            if (b.Is("back"))
            {
                // the two uprights lean back from the seat to the head
                foreach (double u in new[] { 3.0, w - 10 })
                    b.Hull(wood, u, 18, 30, u + 7, 18, 30, u, 25, 30, u + 7, 25, 30, u, 5, 104, u + 7, 5, 104, u, 12, 104, u + 7, 12, 104);
                if (b.Style == 1)
                {
                    // a bent hoop with cane inside it
                    b.Hull(wood, 6, 5, 100, w - 6, 5, 100, 6, 11, 100, w - 6, 11, 100, 18, 4, 108, w - 18, 4, 108, 18, 9, 108, w - 18, 9, 108);
                    b.Hull(RMat.Of(Ramp.Sand), 9, 17, 44, w - 9, 17, 44, 9, 21, 44, w - 9, 21, 44, 9, 8, 100, w - 9, 8, 100, 9, 12, 100, w - 9, 12, 100);
                    for (double z = 56; z < 94; z += 9) for (double u = 15; u < w - 11; u += 9) { b.Dot(Pal.C(Ramp.Sand, 0), u, 21 - (z - 48) * 9 / 48 + 0.4, z); b.Dot(Pal.C(Ramp.Sand, 1), u, 17 - (z - 48) * 9 / 48 - 0.4, z); }
                    b.Hull(wood, 8, 16, 44, w - 8, 16, 44, 8, 22, 44, w - 8, 22, 44, 8, 15, 50, w - 8, 15, 50, 8, 21, 50, w - 8, 21, 50);
                    Stitch(b, high, 27, 9, 108, w - 27, 9, 108);
                    return;
                }
                if (wicker)
                {
                    b.Hull(RMat.Of(Ramp.Sand, -1), 7, 18, 40, w - 7, 18, 40, 7, 23, 40, w - 7, 23, 40, 4, 7, 96, w - 4, 7, 96, 4, 12, 96, w - 4, 12, 96, 18, 5, 108, w - 18, 5, 108, 18, 10, 108, w - 18, 10, 108);
                    // rows of weave across both faces
                    for (double z = 52; z < 98; z += 13)
                    {
                        double v = 23 - (z - 40) * 11 / 56;
                        Stitch(b, Pal.C(Ramp.Sand, 0), 8, v + 0.4, z, w - 8, v + 0.4, z);
                        Stitch(b, Pal.C(Ramp.Sand, 0), 8, v - 5.4, z, w - 8, v - 5.4, z);
                    }
                    Stitch(b, high, 25, 10, 108, w - 25, 10, 108);
                    return;
                }
                // a panel of cloth stretched behind the spindles, a shaped head rail and turned spindles
                Ramp panel = b.Style == 2 ? b.Colors.Fabric : cloth;
                double rear = b.Style == 2 ? 15 : 19;
                b.Hull(RMat.Of(panel, b.Style == 2 ? 0 : -1), 7, rear, 46, w - 7, rear, 46, 7, 22, 46, w - 7, 22, 46, 7, rear - 10, 96, w - 7, rear - 10, 96, 7, 12, 96, w - 7, 12, 96);
                if (b.Style == 2)
                {
                    // seen from behind: a seam round it and one down the middle
                    Stitch(b, Ink(b, panel, FaceBack, 1), 11, 5.4, 92, w - 11, 5.4, 92);
                    Stitch(b, Ink(b, panel, FaceBack, -1), w / 2, 13.6, 56, w / 2, 6, 90);
                }
                b.Hull(wood, 2, 5, 92, w - 2, 5, 92, 2, 13, 92, w - 2, 13, 92, 2, 3, 102, w - 2, 3, 102, 2, 10, 102, w - 2, 10, 102, 20, 3, 108, w - 20, 3, 108, 20, 8, 108, w - 20, 8, 108);
                b.Hull(wood, 8, 18, 46, w - 8, 18, 46, 8, 23, 46, w - 8, 23, 46, 8, 16, 52, w - 8, 16, 52, 8, 21, 52, w - 8, 21, 52);
                if (b.Style != 2) for (double u = 15; u < w - 11; u += 13.4)
                    b.Hull(wood, u - 2.4, 17, 56, u + 2.4, 17, 56, u - 2.4, 21, 56, u + 2.4, 21, 56, u - 2.4, 7, 94, u + 2.4, 7, 94, u - 2.4, 11, 94, u + 2.4, 11, 94);
                Stitch(b, high, 14, 13, 98, w - 14, 13, 98);
                Stitch(b, high, 14, 3, 100, w - 14, 3, 100);
                b.Dot(low, w / 2, 3, 104); b.Dot(low, w / 2, 11, 104);
                b.Ball(wood, 6.5, 8.5, 106, 4); b.Ball(wood, w - 6.5, 8.5, 106, 4);
                return;
            }
            // the pad one leans on: it follows the lean of the back
            if (b.Style == 1)
            {
                Ramp pr = PillowRamp(b, false);
                BackPad(b, RMat.Of(pr), 18, w - 18, 22, 39, 37, 40, 66);
                Stitch(b, Pal.C(PillowSecond(b, pr), 2), 24, 38, 54, w - 24, 38, 54, 2, 1);
                return;
            }
            if (b.Style == 2)
            {
                b.Hull(RMat.Of(cloth), 6, 20, 40, w - 6, 20, 40, 6, 36, 40, w - 6, 36, 40, 6, 12, 90, w - 6, 12, 90, 6, 28, 90, w - 6, 28, 90, 16, 10, 100, w - 16, 10, 100, 16, 22, 100, w - 16, 22, 100);
                for (double z = 58; z <= 82; z += 24) foreach (double u in new[] { 26.0, w / 2, w - 26 }) Tuft(b, cloth, FaceFront, 0, u, 36 - (z - 40) * 8 / 48, z);
                Stitch(b, Pal.C(cloth, 3), 21, 22, 100, w - 21, 22, 100);
                return;
            }
            if (b.Style == 0)
            {
                // a thin cushion tied to the spindles
                b.Hull(RMat.Of(cloth), 17, 21, 60, w - 17, 21, 60, 17, 28, 60, w - 17, 28, 60, 17, 13, 86, w - 17, 13, 86, 17, 20, 86, w - 17, 20, 86);
                for (double u = 24; u < w - 18; u += 12.6) Stitch(b, Pal.C(PillowSecond(b, cloth), 2), u, 28, 62, u, 20.4, 84);
                b.Dot(Pal.C(cloth, 0), 17, 21, 87); b.Dot(Pal.C(cloth, 0), w - 17, 21, 87);
                return;
            }
            // wicker: a knitted blanket thrown over one corner of the back, a cushion in the seat's angle
            Ramp wool = b.Colors.Fabric;
            BackPad(b, RMat.Of(cloth), 18, w - 20, 20, 39, 37, 42, 64);
            b.Hull(RMat.Of(wool), w - 34, 20, 54, w - 12, 20, 54, w - 34, 28, 54, w - 12, 28, 54, w - 34, 8, 100, w - 12, 8, 100, w - 34, 16, 100, w - 12, 16, 100);
            b.Box(RMat.Of(wool, -1), w - 34, w - 12, 2, 12, 80, 104);
            for (double z = 60; z < 98; z += 12) Stitch(b, Pal.C(Ramp.Cream, 3), w - 33, 28 - (z - 54) * 12 / 46 + 0.4, z, w - 13, 28 - (z - 54) * 12 / 46 + 0.4, z);
            for (double u = w - 32; u < w - 12; u += 6.4) b.Dot(Pal.C(Ramp.Cream, 3), u, 28.4, 51);
        }

        // how high a rocking runner is above the floor at a place along it: it touches the floor under the seat and curls up behind
        static double RunnerAt(double v)
        {
            double t = v - 54;
            return t * t * (t < 0 ? 0.0042 : 0.0030);
        }
    }
}
