// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The frame every piece of home furniture is painted in. A painter works in centimetres in the piece's own frame (u across the front from 0 to Width,
    // v from the back (0) to the front (Depth), z up) and never thinks about the way the piece is turned: the brush turns it. One painting is one part of one piece.
    static partial class WorldArt
    {
        /// <summary>The colours of a flat: its wood, its fabric, a second colour, the fronts of cupboards and the metal.</summary>
        sealed class HomePalette
        {
            public Ramp Wood, Fabric, Accent, Front, Metal, Linen;
            public int WoodBias;

            static HomePalette Of(Ramp wood, int bias, Ramp fabric, Ramp accent, Ramp front, Ramp metal, Ramp linen)
            {
                HomePalette p = new HomePalette(); p.Wood = wood; p.WoodBias = bias; p.Fabric = fabric; p.Accent = accent; p.Front = front; p.Metal = metal; p.Linen = linen;
                return p;
            }

            /// <summary>The eight themes of flats (HomeLayout.Theme).</summary>
            public static readonly HomePalette[] All =
            {
                Of(Ramp.Wood, 1, Ramp.Sea, Ramp.Yellow, Ramp.White, Ramp.Steel, Ramp.Cream),        // light oak and sea green
                Of(Ramp.Wood, -1, Ramp.Terra, Ramp.Cream, Ramp.Cream, Ramp.Yellow, Ramp.White),      // walnut and terracotta, brass
                Of(Ramp.Sand, 0, Ramp.Blue, Ramp.White, Ramp.White, Ramp.Steel, Ramp.White),         // pale scandinavian with blue
                Of(Ramp.Wood, -1, Ramp.Sand, Ramp.Dark, Ramp.Slate, Ramp.Dark, Ramp.Cream),          // dark and sand
                Of(Ramp.Wood, 0, Ramp.Green, Ramp.Orange, Ramp.Green, Ramp.Steel, Ramp.Cream),       // pine and green
                Of(Ramp.Terra, -1, Ramp.Red, Ramp.Sand, Ramp.Wood, Ramp.Yellow, Ramp.Cream),         // cherry and red, classic
                Of(Ramp.Stone, 0, Ramp.Slate, Ramp.Yellow, Ramp.Stone, Ramp.Steel, Ramp.White),      // grey and mustard
                Of(Ramp.Wood, 1, Ramp.Orange, Ramp.Sea, Ramp.Sea, Ramp.Dark, Ramp.White)             // retro: orange, teal fronts
            };
        }

        /// <summary>What a painter of a piece draws with. All numbers are centimetres in the piece's own frame.</summary>
        sealed class HomeBrush
        {
            public RayScene S;
            public HomePiece Piece;
            public string Part;                     // which part is being painted (see the definition of the piece)
            public int Style;                       // which of the shapes of the piece (0 to Variants - 1)
            public int Seed;                        // for small things that differ (books, cushions)
            public int State;                       // bit k set while the place with Side k is used (for pieces with States)
            public bool Night;
            public Heading Front;                   // which way the front looks in the room (only to know which faces are seen: South and East are towards the viewer)
            public HomePalette Colors;

            public double W { get { return Piece.Width; } }
            public double D { get { return Piece.Depth; } }
            public double H { get { return Piece.Height; } }

            public bool Is(string part) { return Part == part; }
            /// <summary>True when the front of the piece can be seen.</summary>
            public bool SeesFront { get { return Front == Heading.South || Front == Heading.East; } }

            const double K = HomeScale.PxPerCm;

            public void Box(RMat m, double u0, double u1, double v0, double v1, double z0, double z1) { S.Box(m, u0 * K, u1 * K, v0 * K, v1 * K, z0 * K, z1 * K); }

            /// <summary>The convex solid round points given as u, v, z one after the other.</summary>
            public void Hull(RMat m, params double[] flat)
            {
                double[] p = new double[flat.Length];
                for (int k = 0; k < p.Length; k++) p[k] = flat[k] * K;
                S.Hull(m, p);
            }

            public void Ball(RMat m, double u, double v, double z, double r) { S.Sphere(m, u * K, v * K, z * K, r * K); }

            /// <summary>An upright round bar or cone: its middle, where it starts, how high it is and the radius below and above.</summary>
            public void Post(RMat m, double u, double v, double z, double high, double r0, double r1) { S.Frustum(m, 'z', u * K, v * K, z * K, high * K, r0 * K, r1 * K, 10); }

            /// <summary>A round bar lying along u ('u') or along v ('v'): its start along that axis, its length, the other two coordinates of its middle and its radius.</summary>
            public void Rod(RMat m, char axis, double start, double len, double a, double b, double r) { S.Frustum(m, axis, a * K, b * K, start * K, len * K, r * K, r * K, 8); }

            /// <summary>A soft shadow on the floor under the whole piece.</summary>
            public void Shadow() { S.Shadow(W * K / 2, D * K / 2 + 0.5, W * K / 2 + 1, D * K / 2 + 1); }

            /// <summary>One pixel of detail (a knob, a light).</summary>
            public void Dot(int rgb, double u, double v, double z) { S.Dot(rgb, u * K, v * K, z * K); }

            public RMat Wood { get { return RMat.Of(Colors.Wood, Colors.WoodBias); } }
            public RMat WoodDark { get { return RMat.Of(Colors.Wood, Colors.WoodBias - 1); } }
            public RMat WoodLight { get { return RMat.Of(Colors.Wood, Colors.WoodBias + 1); } }
            public RMat Fabric { get { return Smooth(Colors.Fabric, 0); } }
            public RMat FabricDark { get { return Smooth(Colors.Fabric, -1); } }
            public RMat FabricLight { get { return Smooth(Colors.Fabric, 1); } }
            public RMat Accent { get { return Smooth(Colors.Accent, 0); } }
            public RMat Front_ { get { return RMat.Of(Colors.Front); } }
            public RMat Metal { get { return RMat.Of(Colors.Metal); } }
            public RMat Linen { get { return RMat.Of(Colors.Linen); } }
            public RMat Of(Ramp r) { return RMat.Of(r); }
            public RMat Of(Ramp r, int bias) { return RMat.Of(r, bias); }
        }

        // each group of pieces is painted in a file of its own (WorldArt.Pieces.*.cs)
        static void PaintHomePiece(HomeBrush b)
        {
            switch (b.Piece.Group)
            {
                case PieceGroup.Seating: PaintSeating(b); break;
                case PieceGroup.Beds: PaintBeds(b); break;
                case PieceGroup.Storage: PaintStorage(b); break;
                case PieceGroup.Kitchen: PaintKitchen(b); break;
                case PieceGroup.Tables: PaintTables(b); break;
                case PieceGroup.Bathroom: PaintBathroom(b); break;
                case PieceGroup.Entrance: PaintEntranceThing(b); break;
                default: PaintLiving(b); break;
            }
        }

        static Sprite MakePiece(Interior r, RoomThing t, HomePiece piece, int state)
        {
            HomeLayout lay = r.Data as HomeLayout;
            RayScene s = new RayScene();
            s.Creases = true; s.LaterWins = true;
            HomeBrush b = new HomeBrush();
            b.S = s; b.Piece = piece; b.Part = piece.Parts[t.Part].Name; b.Style = t.Style; b.Seed = t.Seed; b.State = state; b.Night = roomLight == "n"; b.Front = t.Front;
            b.Colors = HomePalette.All[(lay == null ? 0 : Math.Abs(lay.Theme)) % HomePalette.All.Length];
            double wpx = HomeScale.Px(piece.Width), dpx = HomeScale.Px(piece.Depth);
            double oi = (t.PI - t.I0) * 24, oj = (t.PJ - t.J0) * 24;                       // the corner of the whole piece seen from the corner of this part
            Heading front = t.Front;
            s.Xf = delegate(double u, double v, double z)
            {
                double i, j;
                HomePieces.Turn(front, wpx, dpx, u, v, out i, out j);
                return new[] { oi + i, oj + j, z };
            };
            if (piece.Group == PieceGroup.Seating) return RenderSeating(b, t);          // one scene cut into the parts (WorldArt.Pieces.Seating.cs)
            PaintHomePiece(b);
            return s.Render(true);
        }

        static string PieceKey(Interior r, RoomThing t, int state)
        {
            HomeLayout lay = r.Data as HomeLayout;
            return "h" + t.Kind + "_" + t.Part + "_" + t.Style + "_" + (t.Seed % 16) + "_" + (int)t.Front + "_" + (lay == null ? 0 : lay.Theme) + "_" + state + SeatingKey(t, HomePieces.Get(t.Kind));
        }

        // which places of a piece are in use now: bit k for the place with Side k
        static int PieceState(InteriorLife life, RoomThing t, double hour)
        {
            int state = 0;
            foreach (RoomPerson q in life.People)
            {
                if (!q.Arrived || q.Leaving || q.Spot == null) continue;
                RoomThing o = q.Spot.Owner;
                if (o != null && o.Kind == t.Kind && o.PI == t.PI && o.PJ == t.PJ) state |= 1 << q.Spot.Side;
                // a television is on while somebody sits not far before it
                if (t.Kind == HomeThing.Tv && q.Sitting && q.Spot.Group == "sofa" && Math.Abs(q.I - t.CI) < 3 && Math.Abs(q.J - t.CJ) < 3.5) state |= 1;
            }
            if (t.Kind == HomeThing.Fireplace && (hour >= 18 || hour < 1)) state |= 1;
            return state;
        }
    }
}
