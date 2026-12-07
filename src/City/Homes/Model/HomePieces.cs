// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// The one scale of homes: 16 pixels to a metre, so a tile (24) is one and a half metres, and a grown-up (drawn twice as large as in the street) is 28 pixels tall.
    /// Every furnishing is given in centimetres.
    /// </summary>
    static class HomeScale
    {
        public const double PxPerCm = 0.16;
        public const int Figure = 2;                          // how many times larger than in the street a person is drawn in a home
        public const double SillCm = 90;                      // how high a window sill is: nothing taller stands before a window

        public static double Px(double cm) { return cm * PxPerCm; }

        // the heights, in cm above the floor, between which things hang on the far walls (a WallThing has Z0 and Z1 in pixels: Px of these)
        public const double WindowTopCm = 220, DoorTopCm = 205, WallCabinetLowCm = 145, WallCabinetTopCm = 215, HoodLowCm = 155, HoodTopCm = 215,
                            WallShelfLowCm = 150, WallShelfTopCm = 180, WallMirrorLowCm = 105, WallMirrorTopCm = 180, TowelLowCm = 95, TowelTopCm = 145,
                            RadiatorLowCm = 15, RadiatorTopCm = 75, PictureLowCm = 130, PictureTopCm = 185, ClockLowCm = 185, ClockTopCm = 225,
                            IntercomLowCm = 120, IntercomTopCm = 160, NoticeLowCm = 100, NoticeTopCm = 190, SignLowCm = 235, SignTopCm = 290;
        public static double Tiles(double cm) { return cm * PxPerCm / 24.0; }
    }

    /// <summary>
    /// A part of a piece of furniture with its own box (cm, in the piece's frame: u across the front from 0 to Width, v from the back (0) to the front (Depth), z up).
    /// Parts of one piece never overlap: each is drawn and sorted by itself, so that somebody sitting or lying is between them.
    /// </summary>
    sealed class PiecePart
    {
        public string Name;
        public double U0, U1, V0, V1, Z0, Z1;
        public bool Solid = true;
    }

    /// <summary>A place somebody uses a piece from. A seat or a bed: (U, V) is where the pelvis is, TopCm the surface; they look the way the piece's front looks.
    /// A place to stand: (U, V) is where they stand, looking back at the piece. (FromU, FromV) is where one walks to first. All in cm in the piece's frame.</summary>
    sealed class PiecePlace
    {
        public string Group;
        public double U, V, TopCm, FromU, FromV;
        public bool Sit, Lie;
        public int Side;                      // which of the places of the piece (bit of the state the painter is told)
        public int Turn;                      // quarter turns, clockwise seen from above, from the way it would look by itself (somebody lying along a bath)
    }

    enum PieceGroup { Seating, Beds, Storage, Kitchen, Tables, Bathroom, Living, Entrance }

    /// <summary>One kind of furnishing: its size, its parts and the places it is used from.</summary>
    sealed class HomePiece
    {
        public int Kind;                      // a number of HomeThing
        public PieceGroup Group;              // which file paints it
        public string Id, Name, NameTr;
        public double Width, Depth, Height;   // cm
        public int Variants = 1;              // how many different shapes it has (the painter draws each)
        public bool AtWall = true;            // it stands with its back to a wall
        public bool States;                   // its picture changes while it is used (water, a blanket over somebody, a screen)
        public bool TurnsToViewer;            // a seat without a back, as deep as wide: put to face away, whoever sits faces the other way
        public readonly List<PiecePart> Parts = new List<PiecePart>();
        public readonly List<PiecePlace> Places = new List<PiecePlace>();

        public bool TallerThanSill { get { return Height > HomeScale.SillCm + 1e-6; } }

        public HomePiece Part(string name, double u0, double u1, double v0, double v1, double z0, double z1) { return Part(name, u0, u1, v0, v1, z0, z1, true); }
        public HomePiece Part(string name, double u0, double u1, double v0, double v1, double z0, double z1, bool solid)
        {
            PiecePart p = new PiecePart(); p.Name = name; p.U0 = u0; p.U1 = u1; p.V0 = v0; p.V1 = v1; p.Z0 = z0; p.Z1 = z1; p.Solid = solid;
            Parts.Add(p);
            return this;
        }

        public HomePiece Seat(string group, double u, double v, double topCm, double fromU, double fromV) { return Place(group, u, v, topCm, fromU, fromV, true, false); }
        public HomePiece Bed(string group, double u, double v, double topCm, double fromU, double fromV) { return Place(group, u, v, topCm, fromU, fromV, false, true); }
        public HomePiece Stand(string group, double u, double v) { return Place(group, u, v, 0, u, v, false, false); }

        HomePiece Place(string group, double u, double v, double topCm, double fromU, double fromV, bool sit, bool lie)
        {
            PiecePlace p = new PiecePlace(); p.Group = group; p.U = u; p.V = v; p.TopCm = topCm; p.FromU = fromU; p.FromV = fromV; p.Sit = sit; p.Lie = lie; p.Side = Places.Count;
            Places.Add(p);
            return this;
        }
    }

    /// <summary>
    /// All the furnishings of homes. Each group is defined in a file of its own (HomePieces.*.cs) and painted in a file of its own (Homes/Painters).
    /// Places keep the group names the day of a flat knows: bed, sofa, eat, cook, wash, dress, desk, shelf, door; bath, shower, toilet.
    /// </summary>
    static partial class HomePieces
    {
        static Dictionary<int, HomePiece> all;

        public static Dictionary<int, HomePiece> All
        {
            get
            {
                if (all == null)
                {
                    List<HomePiece> list = new List<HomePiece>();
                    Action<List<HomePiece>>[] groups = { Seating, Beds, Storage, Kitchen, Tables, Bathroom, LivingThings, EntranceThings };       // in the order of PieceGroup
                    for (int g = 0; g < groups.Length; g++)
                    {
                        int first = list.Count;
                        groups[g](list);
                        for (int k = first; k < list.Count; k++) list[k].Group = (PieceGroup)g;
                    }
                    Dictionary<int, HomePiece> d = new Dictionary<int, HomePiece>();
                    foreach (HomePiece p in list) d.Add(p.Kind, p);
                    all = d;
                }
                return all;
            }
        }

        public static HomePiece Get(int kind) { HomePiece p; return All.TryGetValue(kind, out p) ? p : null; }

        static HomePiece New(List<HomePiece> list, int kind, string id, string name, string nameTr, double width, double depth, double height)
        {
            HomePiece p = new HomePiece(); p.Kind = kind; p.Id = id; p.Name = name; p.NameTr = nameTr; p.Width = width; p.Depth = depth; p.Height = height;
            list.Add(p);
            return p;
        }

        // ---------- turning a piece to face a way ----------

        /// <summary>How wide (along i) and deep (along j) a piece is on the floor when its front looks a way, in tiles.</summary>
        public static void Footprint(HomePiece p, Heading front, out double di, out double dj)
        {
            bool turned = front == Heading.East || front == Heading.West;
            di = HomeScale.Tiles(turned ? p.Depth : p.Width); dj = HomeScale.Tiles(turned ? p.Width : p.Depth);
        }

        /// <summary>A place of the piece's frame (u, v) turned to a front: the offset from the corner of the footprint, in the same unit as given.</summary>
        public static void Turn(Heading front, double width, double depth, double u, double v, out double i, out double j)
        {
            switch (front)
            {
                case Heading.East: i = v; j = width - u; break;
                case Heading.North: i = width - u; j = depth - v; break;
                case Heading.West: i = depth - v; j = u; break;
                default: i = u; j = v; break;                        // South: the front looks at the viewer
            }
        }

        public static Heading Opposite(Heading h) { return (Heading)(((int)h + 2) % 4); }

        /// <summary>
        /// Puts a piece into a room with the corner of its footprint at (i, j) and its front looking a way: one thing for each part, and its places as spots.
        /// Returns the things it added (the first part first).
        /// </summary>
        public static List<RoomThing> Put(Interior r, int kind, double i, double j, Heading front, int style)
        {
            HomePiece p = Get(kind);
            if (p == null) throw new ArgumentException("no piece " + kind);
            List<RoomThing> things = new List<RoomThing>();
            for (int n = 0; n < p.Parts.Count; n++)
            {
                PiecePart q = p.Parts[n];
                double ai, aj, bi, bj;
                Turn(front, p.Width, p.Depth, q.U0, q.V0, out ai, out aj);
                Turn(front, p.Width, p.Depth, q.U1, q.V1, out bi, out bj);
                RoomThing t = r.Add(kind, i + HomeScale.Tiles(Math.Min(ai, bi)), j + HomeScale.Tiles(Math.Min(aj, bj)),
                                    i + HomeScale.Tiles(Math.Max(ai, bi)), j + HomeScale.Tiles(Math.Max(aj, bj)), HomeScale.Px(q.Z1));
                t.Z0 = HomeScale.Px(q.Z0); t.Solid = q.Solid; t.Front = front; t.Part = n; t.Style = Math.Abs(style) % Math.Max(1, p.Variants); t.Seed = Math.Abs(style);
                t.PI = i; t.PJ = j;
                things.Add(t);
            }
            Heading used = p.TurnsToViewer && (front == Heading.North || front == Heading.West) ? Opposite(front) : front;
            foreach (PiecePlace q in p.Places)
            {
                double ai, aj, fi, fj;
                Turn(used, p.Width, p.Depth, q.U, q.V, out ai, out aj);
                Turn(used, p.Width, p.Depth, q.FromU, q.FromV, out fi, out fj);
                Heading look = (Heading)((((int)(q.Sit || q.Lie ? used : Opposite(used)) + q.Turn) % 4 + 4) % 4);
                RoomSpot s = r.Spot(q.Group, i + HomeScale.Tiles(ai), j + HomeScale.Tiles(aj), i + HomeScale.Tiles(fi), j + HomeScale.Tiles(fj), look, q.Sit);
                s.SeatZ = HomeScale.Px(q.TopCm); s.Lie = q.Lie; s.Side = q.Side; s.Owner = things.Count > 0 ? things[0] : null;
            }
            return things;
        }
    }
}
