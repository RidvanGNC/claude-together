// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The look of a flat and of the entrance of a block: this file only joins the parts. Floors are in WorldArt.HomeFloors.cs, walls, partitions and the way in
    // in WorldArt.HomeWalls.cs, windows, wall things and light in WorldArt.HomeWindows.cs, furniture in WorldArt.Pieces.*.cs, the entrance in
    // WorldArt.Pieces.Entrance.cs. People are drawn twice as large here (see HomeScale).
    static partial class WorldArt
    {
        // ---------- things on the far walls and what moves: each group answers for its own (also used by the garages) ----------

        static void HomeWallThing(Iso g, Interior r, WallThing w)
        {
            if (WindowWall(g, r, w) || DoorWall(g, r, w) || KitchenWall(g, r, w) || BathroomWall(g, r, w) || LivingWall(g, r, w) || EntranceWall(g, r, w)) return;
        }

        /// <summary>Drawn over the kept picture of the room in every frame, under what stands in it.</summary>
        static void HomeLive(Px p, Iso g, InteriorLife life, AnimFrame f)
        {
            WindowLive(p, g, life, f);
            KitchenLive(p, g, life, f);
            BathroomLive(p, g, life, f);
            LivingLive(p, g, life, f);
            EntranceLive(p, g, life, f);
        }

        /// <summary>A flat piece of a far wall: from a to b along it and from z0 to z1 up.</summary>
        static void WallPatch(Iso g, WallThing w, double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); }

        sealed class HomeStyle : RoomStyle
        {
            public override int FigureScale { get { return HomeScale.Figure; } }
            public override Ramp Upper(Interior r) { return r.Kind == InteriorKind.Entrance ? Ramp.Stone : Ramp.Cream; }
            public override Ramp Panel(Interior r) { return r.Kind == InteriorKind.Entrance ? Ramp.Stone : Ramp.Sand; }
            public override Ramp Rail(Interior r) { return Ramp.Wood; }
            public override void Floor(Iso g, Interior r) { HomeFloor(g, r); }
            public override bool FarWall(Iso g, Interior r) { return r.Kind == InteriorKind.Entrance ? EntranceFarWall(g, r) : HomeFarWalls(g, r); }
            public override bool NearWalls(List<Item> items, Iso g, InteriorLife life, double opened) { return life.Room.Kind == InteriorKind.Entrance ? EntranceNearWalls(items, g, life, opened) : HomeNearWalls(items, g, life, opened); }
            public override void Wall(Iso g, Interior r, WallThing w) { HomeWallThing(g, r, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { HomeLive(p, g, life, f); }

            public override Sprite Make(Interior r, RoomThing t)
            {
                if (t.Kind == HomeThing.Partition) return MakePartition(r, t);
                HomePiece piece = HomePieces.Get(t.Kind);
                return piece != null ? MakePiece(r, t, piece, 0) : MakeEntranceThing(r, t);
            }

            public override string ThingKey(Interior r, RoomThing t) { return HomePieces.Get(t.Kind) != null ? PieceKey(r, t, 0) : base.ThingKey(r, t); }

            // a piece whose picture changes while it is used (water in the bath, a blanket over a sleeper, a screen)
            public override bool Moving(List<Item> items, Iso g, InteriorLife life, RoomThing t, Box3 box, AnimFrame f)
            {
                HomePiece piece = HomePieces.Get(t.Kind);
                if (piece == null || !piece.States) return false;
                int state = PieceState(life, t, f.Hour);
                if (state == 0) return false;
                Interior r = life.Room;
                RoomThing tt = t;
                Sprite s = RoomSprite(PieceKey(r, t, state), delegate { return MakePiece(r, tt, piece, state); });
                int sx = g.X(t.I0, t.J0) - s.Ax, sy = g.Y(t.I0, t.J0, 0) - s.Ay;
                items.Add(Mk(ItemKind.Prop, box, sx, sy, sx + s.Bmp.Width, sy + s.Bmp.Height, delegate(Px p) { p.G.DrawImageUnscaled(s.Bmp, sx, sy); }));
                return true;
            }

            public override CharacterLook Cast(RoomPerson q) { return HatOff(Bathing(q, base.Cast(q))); }      // bathers: see WorldArt.Pieces.Bathroom.cs

            // indoors nobody keeps a hat, a cap or a helmet on; what is worn for modesty stays, and headphones
            static CharacterLook HatOff(CharacterLook look)
            {
                HeadGear h = look.Head;
                if (h == HeadGear.None || h == HeadGear.Headscarf || h == HeadGear.Taqiyah || h == HeadGear.Turban || h == HeadGear.Headphones) return look;
                CharacterLook bare = look.Copy();
                bare.Head = HeadGear.None;
                return bare;
            }

            public override int Look(RoomPerson q) { return q.Role == EntranceLife.Porter && q.Spot != null && q.Spot.Group == "porter" ? 2 : 0; }

            public override PoseKind Doing(RoomPerson q, long ms, out int frame)
            {
                if (q.Arrived && q.Spot != null && q.Spot.Lie) { frame = 0; return PoseKind.Lie; }
                return base.Doing(q, ms, out frame);
            }

            // on a seat the pelvis rests just above the seat; lying, the back rests on the mattress
            public override int SeatLift(RoomPerson q, PoseKind pose, CharacterLook look)
            {
                if (q.Spot == null) return 0;
                if (pose == PoseKind.Lie) return (int)Math.Round(q.Spot.SeatZ);
                if (!q.Sitting || !Posing.Seated(pose)) return 0;
                BodyShape b = BodyShape.Of(look.Body);
                return (int)Math.Round(q.Spot.SeatZ + (b.Leg - b.Seat) * HomeScale.Figure);
            }

            // what somebody carries, at the same scale as the person
            public override void Held(Px p, RoomPerson who, int fx, int fy, Facing face)
            {
                if (who.Carry == 0) return;
                using (Bitmap b = new Bitmap(32, 32, System.Drawing.Imaging.PixelFormat.Format32bppPArgb))
                {
                    using (Graphics g = Graphics.FromImage(b)) using (Px q = new Px(g)) Carried(q, who.Carry, 16, 24, face, who.Style);
                    System.Drawing.Drawing2D.InterpolationMode keep = p.G.InterpolationMode;
                    System.Drawing.Drawing2D.PixelOffsetMode offset = p.G.PixelOffsetMode;
                    p.G.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                    p.G.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
                    p.G.DrawImage(b, new Rectangle(fx - 32, fy - 48, 64, 64));
                    p.G.InterpolationMode = keep;
                    p.G.PixelOffsetMode = offset;
                }
            }
        }
    }
}
