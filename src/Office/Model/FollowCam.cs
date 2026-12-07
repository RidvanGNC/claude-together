// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>What the camera is set on: the person, the home of the person, or the office.</summary>
    enum FollowGoal { Person, Home, Office }

    /// <summary>One thing the window does to bring the camera closer to what it follows.</summary>
    enum FollowAct { None, EnterWorld, LeaveWorld, EnterRoom, LeaveRoom, Elevator, LeaveMap }

    /// <summary>Where the camera should be: the floor of the office, the street, or a room (a building of the city, a flat).</summary>
    sealed class FollowTarget
    {
        public WhereKind Kind;
        public int Level;                   // the floor of the office (0 or 1)
        public InteriorKind Room;
        public int Variant;

        /// <summary>The name of the room as the window enters it ("Home:214").</summary>
        public string RoomKey { get { return Room + ":" + Variant; } }
    }

    sealed class FollowStep
    {
        public FollowAct Act;
        public string Room;                 // for EnterRoom
    }

    /// <summary>
    /// The follow camera: where to look to follow somebody (pure rules). The view slides to the person, goes through a door when the person does (the front door of
    /// the office, the door of a building, the elevator) and comes out again when the person does, one step at a time, and stays where it is while it has arrived.
    /// </summary>
    static class FollowCam
    {
        /// <summary>Where the camera should be to follow somebody (or to show their home, or the office).</summary>
        public static FollowTarget Aim(Whereabouts w, FollowGoal goal, int homeKey)
        {
            FollowTarget t = new FollowTarget();
            if (goal == FollowGoal.Office) { t.Kind = WhereKind.Office; t.Level = 0; return t; }
            if (goal == FollowGoal.Home) { t.Kind = WhereKind.Home; t.Room = InteriorKind.Home; t.Variant = homeKey; return t; }
            t.Kind = w.Kind == WhereKind.Nowhere ? WhereKind.Office : w.Kind;
            t.Level = w.Level; t.Room = w.Room; t.Variant = w.Variant;
            return t;
        }

        /// <summary>
        /// The next thing to do for the camera that stands at <paramref name="level"/> (0 the office, 1 the floor above, 2 the street, 3 a room, 4 a map of new places;
        /// <paramref name="roomKind"/> and <paramref name="roomVariant"/> name the room when it is 3).
        /// </summary>
        public static FollowStep Next(int level, InteriorKind roomKind, int roomVariant, FollowTarget t)
        {
            FollowStep s = new FollowStep();
            bool inRoom = t.Kind == WhereKind.Place || t.Kind == WhereKind.Home;
            switch (level)
            {
                case 0: s.Act = t.Kind == WhereKind.Office ? (t.Level == 0 ? FollowAct.None : FollowAct.Elevator) : FollowAct.EnterWorld; break;
                case 1: s.Act = t.Kind == WhereKind.Office && t.Level == 1 ? FollowAct.None : FollowAct.Elevator; break;
                case 2:
                    if (t.Kind == WhereKind.Street) s.Act = FollowAct.None;
                    else if (inRoom) { s.Act = FollowAct.EnterRoom; s.Room = t.RoomKey; }
                    else s.Act = FollowAct.LeaveWorld;
                    break;
                case 3:
                    if (inRoom) { if (roomKind == t.Room && roomVariant == t.Variant) s.Act = FollowAct.None; else { s.Act = FollowAct.EnterRoom; s.Room = t.RoomKey; } }
                    else s.Act = FollowAct.LeaveRoom;
                    break;
                default: s.Act = FollowAct.LeaveMap; break;
            }
            return s;
        }

        /// <summary>True when the camera is where it should be.</summary>
        public static bool Arrived(int level, InteriorKind roomKind, int roomVariant, FollowTarget t) { return Next(level, roomKind, roomVariant, t).Act == FollowAct.None; }

        /// <summary>A value moved towards its aim with a soft start and finish (a fraction of the way each second given by <paramref name="rate"/>); snaps to the aim when very close.</summary>
        public static double Smooth(double now, double aim, double seconds, double rate)
        {
            double d = aim - now;
            if (Math.Abs(d) < 0.6) return aim;
            return now + d * (1 - Math.Exp(-rate * Math.Max(0, seconds)));
        }
    }
}
