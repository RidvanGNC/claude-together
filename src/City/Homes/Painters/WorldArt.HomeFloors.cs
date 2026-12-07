// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The floors of flats: each room has a floor covering (HomeRoom.Floor and its kind). Painted into the kept picture of the room.
    static partial class WorldArt
    {
        static readonly Ramp[] HomeFabrics = { Ramp.Blue, Ramp.Terra, Ramp.Green, Ramp.Slate, Ramp.Red, Ramp.Sand, Ramp.Sea, Ramp.Orange };

        static void HomeFloor(Iso g, Interior r)
        {
            HomeLayout lay = (HomeLayout)r.Data;
            g.Top(0, 0, 0, r.W, r.D, C(Ramp.Stone, 3));
            foreach (HomeRoom h in lay.Rooms)
            {
                double w = h.I1 - h.I0, d = h.J1 - h.J0;
                switch (h.Kind)
                {
                    case PlanRoomKind.Living:
                    case PlanRoomKind.Bedroom:
                        g.Top(h.I0, h.J0, 0, w, d, C(Ramp.Wood, 3));
                        for (double j = h.J0; j < h.J1 - 1e-6; j += 0.25)
                        {
                            g.Line(g.X(h.I0, j), g.Y(h.I0, j, 0), g.X(h.I1, j), g.Y(h.I1, j, 0), C(Ramp.Wood, 2), 1);
                            for (double i = h.I0 + ((int)(j * 4) % 2) * 0.6 + 0.3; i < h.I1; i += 1.2) g.Line(g.X(i, j), g.Y(i, j, 0), g.X(i, Math.Min(h.J1, j + 0.25)), g.Y(i, Math.Min(h.J1, j + 0.25), 0), C(Ramp.Wood, 1), 1);
                        }
                        break;
                    case PlanRoomKind.Kitchen:
                    case PlanRoomKind.Bath:
                        for (double i = h.I0; i < h.I1 - 1e-6; i += 0.4)
                            for (double j = h.J0; j < h.J1 - 1e-6; j += 0.4)
                            {
                                bool a = ((int)Math.Round(i * 2.5) + (int)Math.Round(j * 2.5)) % 2 == 0;
                                g.Top(i, j, 0, Math.Min(0.4, h.I1 - i), Math.Min(0.4, h.J1 - j), h.Kind == PlanRoomKind.Bath ? C(a ? Ramp.Glass : Ramp.White, 3) : C(a ? Ramp.White : Ramp.Terra, a ? 3 : 2));
                            }
                        break;
                    case PlanRoomKind.Hall:
                        g.Top(h.I0, h.J0, 0, w, d, C(Ramp.Stone, 2));
                        for (double j = h.J0; j < h.J1 - 1e-6; j += 0.4) g.Line(g.X(h.I0, j), g.Y(h.I0, j, 0), g.X(h.I1, j), g.Y(h.I1, j, 0), C(Ramp.Stone, 1), 1);
                        break;
                    case PlanRoomKind.Lobby:
                        EntranceFloor(g, r);
                        break;
                }
            }
            if (r.SideDoor)                                              // the mat before the front door of the flat
            {
                g.Top(r.W - 0.55, r.DoorFrom + 0.15, 0, 0.5, r.DoorTo - r.DoorFrom - 0.3, C(Ramp.Orange, 1));
                g.Top(r.W - 0.5, r.DoorFrom + 0.2, 0, 0.4, r.DoorTo - r.DoorFrom - 0.4, C(Ramp.Orange, 2));
            }
        }
    }
}
