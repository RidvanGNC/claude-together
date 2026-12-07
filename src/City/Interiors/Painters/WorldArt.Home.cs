// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The inside of a flat and of the entrance of a block: floors by what a room is for, low walls between the rooms, windows that show the hour, the light of a screen
    // in the evening (the furniture is in WorldArt.HomeThings.cs).
    static partial class WorldArt
    {
        static readonly Ramp[] HomeFabrics = { Ramp.Blue, Ramp.Terra, Ramp.Green, Ramp.Slate, Ramp.Red, Ramp.Sand, Ramp.Sea, Ramp.Orange };

        sealed class HomeStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return r.Kind == InteriorKind.Entrance ? Ramp.Stone : Ramp.Cream; }
            public override Ramp Panel(Interior r) { return r.Kind == InteriorKind.Entrance ? Ramp.Stone : Ramp.Sand; }
            public override Ramp Rail(Interior r) { return Ramp.Wood; }
            public override void Floor(Iso g, Interior r) { HomeFloor(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { HomeWallThing(g, r, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { HomeLive(p, g, life, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeHomeThing(r, t); }
            public override int Look(RoomPerson q) { return q.Role == EntranceLife.Porter && q.Spot != null && q.Spot.Group == "porter" ? 2 : 0; }
            public override PoseKind Doing(RoomPerson q, long ms, out int frame)
            {
                if (q.Arrived && q.Spot != null && q.Spot.Group == "bed") { frame = 0; return PoseKind.Lie; }
                return base.Doing(q, ms, out frame);
            }
            public override int SeatLift(RoomPerson q, PoseKind pose, CharacterLook look)
            {
                if (pose == PoseKind.Lie) return 11;
                return base.SeatLift(q, pose, look);
            }
        }

        // ---------- the floors ----------

        static void HomeFloor(Iso g, Interior r)
        {
            HomeLayout lay = (HomeLayout)r.Data;
            g.Top(0, 0, 0, r.W, r.D, C(Ramp.Stone, 3));
            foreach (HomeRoom h in lay.Rooms)
            {
                double w = h.I1 - h.I0, d = h.J1 - h.J0;
                Ramp fabric = HomeFabrics[Math.Abs(h.Seed) % HomeFabrics.Length];
                switch (h.Kind)
                {
                    case PlanRoomKind.Living:
                        g.Top(h.I0, h.J0, 0, w, d, C(Ramp.Wood, 3));
                        for (double j = h.J0; j < h.J1; j += 0.5)
                        {
                            g.Line(g.X(h.I0, j), g.Y(h.I0, j, 0), g.X(h.I1, j), g.Y(h.I1, j, 0), C(Ramp.Wood, 2), 1);
                            for (double i = h.I0 + ((int)(j * 2) % 2) * 0.9 + 0.4; i < h.I1; i += 1.8) g.Line(g.X(i, j), g.Y(i, j, 0), g.X(i, j + 0.5), g.Y(i, j + 0.5, 0), C(Ramp.Wood, 1), 1);
                        }
                        if (w > 2.6 && d > 2.6) Rug(g, h.I0 + w * 0.2, h.J0 + d * 0.28, w * 0.6, d * 0.46, fabric, Ramp.Cream);
                        break;
                    case PlanRoomKind.Bedroom:
                        g.Top(h.I0, h.J0, 0, w, d, C(fabric, 3));
                        g.Top(h.I0 + 0.12, h.J0 + 0.12, 0, w - 0.24, d - 0.24, C(fabric, 2));
                        for (double a = h.I0 + 0.4; a < h.I1 - 0.2; a += 0.45) for (double b = h.J0 + 0.4; b < h.J1 - 0.2; b += 0.45) g.P.P(g.X(a, b), g.Y(a, b, 0), C(fabric, 3));
                        break;
                    case PlanRoomKind.Kitchen:
                    case PlanRoomKind.Bath:
                        for (double i = h.I0; i < h.I1 - 1e-6; i += 0.5)
                            for (double j = h.J0; j < h.J1 - 1e-6; j += 0.5)
                            {
                                bool a = ((int)Math.Round(i * 2) + (int)Math.Round(j * 2)) % 2 == 0;
                                g.Top(i, j, 0, Math.Min(0.5, h.I1 - i), Math.Min(0.5, h.J1 - j), h.Kind == PlanRoomKind.Bath ? C(a ? Ramp.Glass : Ramp.White, 3) : C(a ? Ramp.White : Ramp.Terra, a ? 3 : 2));
                            }
                        break;
                    case PlanRoomKind.Hall:
                        g.Top(h.I0, h.J0, 0, w, d, C(Ramp.Stone, 2));
                        for (double j = h.J0; j < h.J1; j += 0.5) g.Line(g.X(h.I0, j), g.Y(h.I0, j, 0), g.X(h.I1, j), g.Y(h.I1, j, 0), C(Ramp.Stone, 1), 1);
                        break;
                    case PlanRoomKind.Lobby:                             // the entrance of the block: marble squares and a long red runner from the door
                        for (double i = 0; i < h.I1; i += 1.0)
                            for (double j = 0; j < h.J1; j += 1.0)
                                g.Top(i, j, 0, 1.0, 1.0, C(((int)i + (int)j) % 2 == 0 ? Ramp.Cream : Ramp.Stone, 3));
                        g.Top(r.DoorFrom, 0.4, 0, r.DoorTo - r.DoorFrom, r.D - 0.4, C(Ramp.Red, 0));
                        g.Top(r.DoorFrom + 0.12, 0.5, 0, r.DoorTo - r.DoorFrom - 0.24, r.D - 0.62, C(Ramp.Red, 1));
                        break;
                }
            }
            if (r.SideDoor)                                              // the mat before the front door of the flat
            {
                g.Top(r.W - 0.85, r.DoorFrom + 0.1, 0, 0.85, r.DoorTo - r.DoorFrom - 0.2, C(Ramp.Orange, 1));
                g.Top(r.W - 0.75, r.DoorFrom + 0.2, 0, 0.65, r.DoorTo - r.DoorFrom - 0.4, C(Ramp.Orange, 2));
            }
            else if (r.Kind == InteriorKind.Entrance)
            {
                g.Top(r.DoorFrom, r.D - 0.8, 0, r.DoorTo - r.DoorFrom, 0.8, C(Ramp.Dark, 2));
            }
        }

        // ---------- the far walls ----------

        static void HomeWallThing(Iso g, Interior r, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            int cols = (int)Math.Round((w.B - w.A) * Iso.HW);
            switch (w.Kind)
            {
                case HomeThing.Window:                                   // a frame, the sill and the sky behind (drawn every picture)
                    quad(w.A - 0.1, w.B + 0.1, w.Z0 - 3, w.Z1 + 2, C(Ramp.White, 3));
                    quad(w.A - 0.16, w.B + 0.16, w.Z0 - 5, w.Z0 - 3, C(Ramp.Cream, 2));
                    quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Glass, 3));
                    break;
                case HomeThing.Picture:
                    {
                        quad(w.A - 0.06, w.B + 0.06, w.Z0 - 1, w.Z1 + 1, C(Ramp.Wood, 1));
                        Ramp sky = HomeFabrics[Math.Abs(w.Seed) % HomeFabrics.Length];
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Cream, 3));
                        quad(w.A + 0.05, w.B - 0.05, w.Z0 + 1, w.Z0 + (w.Z1 - w.Z0) * 0.55, C(sky, 2));
                        quad(w.A + 0.05, w.B - 0.05, w.Z0 + (w.Z1 - w.Z0) * 0.55, w.Z1 - 1, C(Ramp.Leaf, 2));
                        break;
                    }
                case HomeThing.Clock:
                    quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Wood, 0));
                    quad(w.A + 0.04, w.B - 0.04, w.Z0 + 1, w.Z1 - 1, C(Ramp.White, 3));
                    break;
                case HomeThing.Door:
                    quad(w.A - 0.08, w.B + 0.08, w.Z0, w.Z1 + 2, C(Ramp.White, 2));
                    quad(w.A, w.B, w.Z0, w.Z1, C(w.Seed == 0 ? Ramp.Wood : Ramp.Terra, 1));
                    quad(w.A + 0.12, w.B - 0.12, w.Z0 + 3, w.Z0 + 11, C(Ramp.Wood, 2));
                    quad(w.A + 0.12, w.B - 0.12, w.Z0 + 13, w.Z1 - 3, C(Ramp.Wood, 2));
                    quad(w.B - 0.2, w.B - 0.14, w.Z0 + 10, w.Z0 + 12, C(Ramp.Yellow, 3));
                    OnWall(g, w, (w.Seed + 1).ToString(), cols - 10, 3, C(Ramp.Dark, 1), 1);
                    break;
                case HomeThing.Notice:
                    quad(w.A - 0.05, w.B + 0.05, w.Z0 - 1, w.Z1 + 1, C(Ramp.Wood, 1));
                    quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Sand, 2));
                    for (int k = 0; k < 4; k++) quad(w.A + 0.12 + (k % 2) * 0.62, w.A + 0.5 + (k % 2) * 0.62, w.Z0 + 2 + (k / 2) * 7, w.Z0 + 8 + (k / 2) * 7, C(k % 2 == 0 ? Ramp.White : Ramp.Yellow, 3));
                    break;
                case HomeThing.SignBoard:
                    {
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.Pine, 1));
                        quad(w.A + 0.05, w.B - 0.05, w.Z0 + 1, w.Z1 - 1, C(Ramp.Pine, 0));
                        string text = Loc.T("HOME");
                        OnWall(g, w, text, (cols - PixelFont.Width(text) * 2) / 2, 3, C(Ramp.Yellow, 3), 2);
                        break;
                    }
            }
        }

        /// <summary>The sky through the windows, daylight on the floor, the hands of the clock, and the blue light of a screen when somebody watches it.</summary>
        static void HomeLive(Px p, Iso g, InteriorLife life, AnimFrame f)
        {
            double hour = f.Hour;
            bool night = hour < 6 || hour >= 19.5, dusk = !night && (hour < 7.5 || hour >= 17.5);
            foreach (WallThing w in life.Room.Walls)
            {
                if (w.Kind == HomeThing.Clock) { ClockHands(p, g, w, hour); continue; }
                if (w.Kind != HomeThing.Window) continue;
                Outlook(g, w, hour);
                double mid = (w.A + w.B) / 2, midZ = (w.Z0 + w.Z1) / 2;
                Point foot = w.North ? g.Pt(mid, 0, w.Z0) : g.Pt(0, mid, w.Z0), head = w.North ? g.Pt(mid, 0, w.Z1) : g.Pt(0, mid, w.Z1);
                g.Line(foot.X, foot.Y, head.X, head.Y, C(Ramp.White, 3), 1);
                Point l = w.North ? g.Pt(w.A, 0, midZ) : g.Pt(0, w.A, midZ), m = w.North ? g.Pt(w.B, 0, midZ) : g.Pt(0, w.B, midZ);
                g.Line(l.X, l.Y, m.X, m.Y, C(Ramp.White, 3), 1);
                if (night) continue;
                int shine = dusk ? 0xFFC080 : 0xFFF4C8, strength = dusk ? 30 : 36;
                if (w.North) Glaze(p.G, shine, strength, g.Pt(w.A + 0.1, 0.6, 0), g.Pt(w.B + 0.1, 0.6, 0), g.Pt(w.B + 0.8, 2.2, 0), g.Pt(w.A + 0.8, 2.2, 0));
                else Glaze(p.G, shine, strength, g.Pt(0.6, w.A + 0.1, 0), g.Pt(0.6, w.B + 0.1, 0), g.Pt(2.1, w.B + 0.5, 0), g.Pt(2.1, w.A + 0.5, 0));
            }
            foreach (RoomThing t in life.Room.Things)
            {
                if (t.Kind != HomeThing.Tv) continue;
                bool watched = false;
                foreach (RoomPerson q in life.People) if (q.Arrived && q.Spot != null && q.Spot.Group == "sofa" && !q.Leaving && Math.Abs(q.I - t.CI) < 3 && q.J > t.J1) watched = true;
                if (watched) Glaze(p.G, 0x8CB4FF, night ? 44 : 22, g.Pt(t.I0 - 0.2, t.J1, 0), g.Pt(t.I1 + 0.2, t.J1, 0), g.Pt(t.I1 + 0.9, t.J1 + 2.0, 0), g.Pt(t.I0 - 0.9, t.J1 + 2.0, 0));
            }
        }
    }
}
