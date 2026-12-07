// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The little workers: one per account that is running. Plain data and rules, no drawing: they walk on the Layout with
    // its own pathfinding, so everything here is tested without a window (see tests/FloorTests.cs).

    /// <summary>What an account is doing, as far as the floor shows it.</summary>
    enum Presence { Away, Idle, Busy }

    enum Facing { Down, Up, Left, Right }

    enum Pose { Stand, Sit, Work, Pool, Play, Wash, Tea, Present, Pray, Phone, Read }

    /// <summary>A place where a worker can stay for a while: at a desk, at the coffee machine, at a washbasin, on the sofa.</summary>
    sealed class Spot
    {
        public int Level;               // the floor: 0 the office, 1 the floor above
        public int Room = -1;           // for a seat or a place to present: which meeting room (0 or 1)
        public string Group;            // desk, kitchen, table, basin, cabin, arcade, pool, sofa, vending, rack, lift, tea, stool, pray, seat, present, phone, pickup, queue
        public string Id;               // what the place is: desk, ksink, hbasin, fridge, stove, oven, micro, toaster, cooler, coffee, vending, table, cabin, arcade, pool, sofa, rack
        public int Tx, Ty;              // the tile to walk to
        public double Fx, Fy;           // where the feet end up (in tiles)
        public Facing Face;
        public Pose Pose;
        public string Key;              // the thing that runs while somebody uses it (ActiveProps key), or null
        public double Min, Max;         // seconds to stay
        public int Desk = -1;           // the desk (slot index) when this is a desk
        public int ClipRow = -1;        // seated in something that hides the legs: nothing is drawn below this line
        public int ClipPx;              // ... which is ClipPx pixels below the top of tile row ClipRow
        public bool Inside;             // a closed cabin: the worker is out of sight
        public bool Dynamic;            // made on the spot (a place at the pool table behind the white ball), not found on the floor
        public bool Chair;              // a kitchen chair that can be pulled out from the table
        public int Dir;                 // for a chair: +1 when the table is on its right, -1 when it is on its left
        public double Pull, PullTarget; // for a chair: 0 pushed in under the table, 1 pulled out
        public bool Broken;             // for a cabin: out of service until the repairman has been
        public bool Dispatched;         // ... and the repairman is on his way
        public double RepairAt;         // ... and comes at this time (Crowd.Time)
    }

    static class Spots
    {
        static Spot Make(string group, string id, int tx, int ty, double fx, double fy, Facing face, Pose pose, string key, double min, double max)
        {
            Spot s = new Spot();
            s.Group = group; s.Id = id; s.Tx = tx; s.Ty = ty; s.Fx = fx; s.Fy = fy; s.Face = face; s.Pose = pose; s.Key = key; s.Min = min; s.Max = max;
            return s;
        }

        /// <summary>The seat at a desk: the chair below it, pulled out so that the head stays below the name plate. A free worker stays here for minutes.</summary>
        public static Spot DeskSpot(Slot s)
        {
            Spot sp = Make("desk", "desk", s.ChairX, s.ChairY, s.X + 0.5, s.Y + 2.19, Facing.Up, Pose.Work, null, 90, 240);
            sp.Desk = s.Index;
            return sp;
        }

        /// <summary>Every place outside the desks, found from the things on the floor.</summary>
        public static List<Spot> Errands(Layout l)
        {
            List<Spot> list = new List<Spot>();
            foreach (Prop pr in l.Props)
            {
                if (pr.Kind == PropKind.CueRack)       // hangs on the wall: a worker takes a cue from it and puts it back
                {
                    list.Add(Make("rack", "rack", pr.X, pr.Y + 1, pr.X + 0.5, pr.Y + 1.45, Facing.Up, Pose.Stand, null, 1.4, 1.6));
                    continue;
                }
                if (pr.Kind == PropKind.Phone)           // hangs on the wall: a worker rings up to order a meal
                {
                    list.Add(Make("phone", "phone", pr.X, pr.Y + 1, pr.X + 0.5, pr.Y + 1.45, Facing.Up, Pose.Phone, "phone", 8, 12));
                    continue;
                }
                if (pr.OnWall) continue;
                int below = pr.Y + pr.H;                 // the row of tiles in front of the thing
                switch (pr.Kind)
                {
                    case PropKind.Coffee: list.Add(Make("kitchen", "coffee", pr.X, below, pr.X + 0.5, below + 0.45, Facing.Up, Pose.Stand, "coffee", 7.5, 8)); break;
                    case PropKind.Bookshelf: list.Add(Make("shelf", "shelf", pr.X, below, pr.X + pr.W / 2.0, below + 0.45, Facing.Up, Pose.Read, null, 9, 13)); break;
                    case PropKind.Cooler: list.Add(Make("kitchen", "cooler", pr.X, below, pr.X + 0.5, below + 0.45, Facing.Up, Pose.Stand, "cooler:" + pr.X + "," + pr.Y, 2.8, 3)); break;
                    case PropKind.Fridge: list.Add(Make("kitchen", "fridge", pr.X, below, pr.X + 0.5, below + 0.45, Facing.Up, Pose.Stand, "fridge", 2.8, 3)); break;
                    case PropKind.Stove:                 // the left half is the hob, the right half the oven
                        list.Add(Make("kitchen", "stove", pr.X, below, pr.X + 0.5, below + 0.45, Facing.Up, Pose.Stand, "stove", 8.5, 9));
                        list.Add(Make("kitchen", "oven", pr.X + 1, below, pr.X + 1.5, below + 0.45, Facing.Up, Pose.Stand, "oven", 8.5, 9));
                        break;
                    case PropKind.Sink:
                        if (pr.Variant == 1) list.Add(Make("kitchen", "ksink", pr.X, below, pr.X + 0.9, below + 0.4, Facing.Up, Pose.Wash, "ksink", 4, 4.4));
                        break;
                    case PropKind.Microwave: list.Add(Make("kitchen", "micro", pr.X, below, pr.X + 0.5, below + 0.45, Facing.Up, Pose.Stand, "micro", 5.5, 6)); break;
                    case PropKind.Toaster: list.Add(Make("kitchen", "toaster", pr.X, below, pr.X + 0.5, below + 0.45, Facing.Up, Pose.Stand, "toaster", 4.8, 5)); break;
                    case PropKind.SinkCounter:
                        for (int i = 0; i < pr.W / 2; i++)
                            list.Add(Make("basin", "hbasin", pr.X + 2 * i + 1, below, pr.X + 2 * i + 1.2, below + 0.4, Facing.Up, Pose.Wash, "sink:" + i, 4, 4.4));
                        break;
                    case PropKind.Arcade:
                        list.Add(Make("arcade", "arcade", pr.X, below, pr.X + 0.5, below + 0.4, Facing.Up, Pose.Play, "arcade:" + pr.Variant, 7.5, 8));
                        break;
                    case PropKind.Vending:
                        list.Add(Make("vending", "vending", pr.X, below, pr.X + 0.5, below + 0.45, Facing.Up, Pose.Stand, "vending", 2.8, 3));
                        break;
                    case PropKind.Sofa:
                        for (int x = pr.X; x < pr.X + pr.W; x++)
                        {
                            Spot s = Make("sofa", "sofa", x, below, x + 0.5, pr.Y + 0.78, Facing.Down, Pose.Sit, null, 10, 24);
                            s.ClipRow = pr.Y; s.ClipPx = 13;
                            list.Add(s);
                        }
                        break;
                    case PropKind.Billiard:       // a way in on each side; once playing, the player walks round to the right place
                        list.Add(Make("pool", "pool", pr.X - 1, pr.Y, pr.X - 0.4, pr.Y + 0.9, Facing.Right, Pose.Pool, null, 1e6, 1e6));
                        list.Add(Make("pool", "pool", pr.X + pr.W, pr.Y, pr.X + pr.W + 0.4, pr.Y + 0.9, Facing.Left, Pose.Pool, null, 1e6, 1e6));
                        list.Add(Make("pool", "pool", pr.X + 2, pr.Y - 1, pr.X + 2.5, pr.Y - 0.2, Facing.Down, Pose.Pool, null, 1e6, 1e6));
                        list.Add(Make("pool", "pool", pr.X + 2, pr.Y + pr.H, pr.X + 2.5, pr.Y + pr.H + 0.45, Facing.Up, Pose.Pool, null, 1e6, 1e6));
                        break;
                    case PropKind.Chair:
                        Room r = l.RoomAt(pr.X, pr.Y);
                        if (r != null && r.Kind == RoomKind.Kitchen)
                        {
                            Spot cs = Make("table", "table", pr.X, pr.Y, pr.X + 0.5, pr.Y + 0.95, pr.Variant == 1 ? Facing.Right : Facing.Left, Pose.Sit, null, 18, 32);
                            cs.Chair = true;
                            cs.Dir = pr.Variant == 1 ? 1 : -1;
                            list.Add(cs);
                        }
                        break;
                }
            }
            foreach (Room r in l.Rooms)
            {
                if (r.Kind != RoomKind.Cabin) continue;
                TileRect part = r.Parts[0];
                Spot s = Make("cabin", "cabin", part.X + 1, part.Y + part.H - 1, part.X + 1.5, part.Y + part.H - 0.5, Facing.Down, Pose.Stand, null, 7, 14);
                s.Inside = true;
                list.Add(s);
            }
            return list;
        }
    }

    /// <summary>One little worker (or the repairman).</summary>
    sealed partial class Npc
    {
        public string Account;
        public int Style;               // from the name: the same account always looks the same
        public double X, Y;             // feet, in tiles
        public Facing Face = Facing.Down;
        public Pose Pose = Pose.Stand;
        public bool Walking;
        public double Walked;           // tiles walked so far: drives the walking steps
        public Presence Presence;
        public bool WantsTalk;              // an idle worker who chose to listen to a talk: it waits for others who want the same
        public Spot Goal;               // where the worker is going, or where it stays
        public Spot At;                 // the spot it stays at now (null while walking)
        public bool Leaving;
        public bool Repairman;          // comes to mend a cabin; belongs to no account
        public bool HasCue;             // carries a pool cue taken from the rack on the wall
        public int ShotsLeft;           // strokes this player still wants to take before leaving the table
        public bool Dozing;             // fell asleep at the desk after a long time of work
        public int Level;               // the floor the worker is on
        public bool Riding;             // in the elevator (out of sight)
        public double RideLeft;         // seconds until the elevator arrives
        public Spot Trip;               // where the worker is really going when it walks to the elevator first
        public double LiftDoorLeft;     // (unused)
        public int LiftStage;           // 1 the door opens and the worker steps in, 2 the ride (out of sight), 3 the door opens on the other floor and the worker steps out
        public double LiftWait;         // seconds left in stage 1 or 3
        public bool Helper;             // a sub-agent of the account: comes to meetings with it, belongs to no desk
        public string Parent;           // for a helper: the account it helps
        public bool RemoveOnArrival;    // a helper that is back at its parent's desk is gone
        public Meeting Meeting;         // the meeting the worker is in
        public bool Praying;            // on the way to pray, praying, or on the way back
        public int PrayedFor;           // the call to prayer this worker has answered
        public double SpinLeft;         // spinning on its chair for this many more seconds
        public bool FaceScreen;         // for the presenter: turned to the screen (not to the others)
        public bool Cleaner;            // the cleaner: belongs to no account and no desk
        public bool Loader;            // a man of the garbage truck (only drawn in the street)
        public bool Outside;            // out in the street: the cleaner with the rubbish, a worker who has gone out (not in the office, not on the floor above)
        public Outing Out;              // a worker who is going out into the city (see Crowd.Outings)
        public double OutAgain;         // ... and does not go again before this time
        public bool Mopping;            // the cleaner is mopping as she walks
        public bool Picking;            // the cleaner is bending down (picking something up, lifting a jug)
        public int Carry;               // the cleaner carries a jug: 1 a full one, 2 an empty one
        public double SlipLeft;         // fallen on a wet floor: for this many more seconds
        public int WetX, WetY;          // the wet tile this worker last stepped on (so that it slips at most once per tile)
        public bool Courier;            // brings the meal that was ordered by phone
        public bool HasBox;             // the courier still has the meal
        public bool Delivery;           // has ordered a meal: goes to the door, then eats it
        public bool HasFood;            // carries the meal
        public bool HasDoc;             // carries papers about its work, taken from a bookshelf
        public bool Lunching;           // on the way through its lunch (keeps a busy worker from being sent back to the desk)
        public bool HasTray;            // carries a tray (or eats from it)
        public bool TrayFull;           // ... with food on it
        public bool Cooking;            // the cleaner is cooking at the stove
        public string QueueId = "";     // what the worker waits in line for (cabin, tray, serve)
        public string StepId = "";      // the step of its plan the worker is on (shelf:take, shelf:put, shelf:read ...)
        public bool Queueing;           // waits in the hall for a toilet cabin
        public double QueuedFor;        // seconds spent in that line
        public double Blush;            // 0 to 1: red in the face from waiting too long
        public List<string> Plan = new List<string>();     // the places of the current errand still to visit (ids of Spot.Id), the desk last

        internal List<double[]> Way;
        internal int WayIndex;
        internal double Wait;
        internal double AwayFor;        // seconds the account has been closed (the worker leaves after a few)
        internal double WorkedFor, DozeAt, DozeLeft;
        internal Spot Mending;
    }

    /// <summary>
    /// All the workers of the floor. A worker is at its desk while the account is open; it only gets up now and then, for a task
    /// that has a sensible order: a meal (wash the hands, the fridge, the hob or oven or microwave or toaster, perhaps water, then
    /// eat at a table), a visit to the toilet (and then wash the hands), a game, a break on the sofa. A worker walks in through the
    /// front door only when its account opens while the floor is being watched; it leaves the same way, a little after the
    /// account has closed. Sometimes a cabin goes out of service and a repairman comes. Everything is decided with a seeded random
    /// generator, so a test can replay a day.
    /// </summary>
    sealed partial class Crowd
    {
        public const double Speed = 2.2;       // tiles per second
        public const double LeaveDelay = 10.0; // seconds an account must stay closed before its worker walks out

        readonly Layout layout;
        readonly List<Spot> errands;
        readonly Spot[] desks;
        readonly Random rng;
        readonly Door entrance;
        readonly Dictionary<string, Npc> byName = new Dictionary<string, Npc>(StringComparer.OrdinalIgnoreCase);
        public readonly List<Npc> Npcs = new List<Npc>();
        readonly Spot rack;
        bool seeded;

        /// <summary>Seconds since the crowd was made.</summary>
        public double Time;
        /// <summary>The chance that a cabin is out of service after somebody used it.</summary>
        public double BreakChance = 0.05;
        /// <summary>Called when a worker arrives at a place (for tests and for the log).</summary>
        public Action<Npc, Spot> Visited;

        /// <summary>The game on the pool table, with its balls. Table pixels; (TableX, TableY) is where the table lies on the floor.</summary>
        public readonly PoolGame Pool;
        public readonly double TableX, TableY;        // top left of the table, in floor pixels (16 per tile)
        public Npc Shooter;                           // the player whose turn it is
        Spot stance;                                  // where the shooter must stand for the planned stroke
        bool planned;
        PoolGame.Stage lastStage = PoolGame.Stage.Waiting;

        public Crowd(Layout l, int seed) : this(l, null, seed) { }

        /// <summary>The workers of a building with two floors: <paramref name="upper"/> is the floor above (or null: only the office).</summary>
        public Crowd(Layout l, Layout upper, int seed)
        {
            layout = l;
            rngSeedForStaff = seed * 13 + 1;
            InitFloors(upper);
            rng = new Random(seed);
            errands = Spots.Errands(l);
            desks = new Spot[l.Slots.Count];
            for (int i = 0; i < desks.Length; i++) desks[i] = Spots.DeskSpot(l.Slots[i]);
            foreach (Door d in l.Doors) if (d.Kind == DoorKind.Main) { entrance = d; break; }
            foreach (Spot s in errands) if (s.Group == "rack") { rack = s; break; }
            AddPickupSpots();
            Pool = new PoolGame(seed * 31 + 7);
            foreach (Prop pr in l.Props) if (pr.Kind == PropKind.Billiard) { TableX = pr.X * 16.0; TableY = pr.Y * 16.0; break; }
        }

        public List<Spot> Errands { get { return errands; } }
        public Npc Find(string account) { Npc n; return byName.TryGetValue(account, out n) ? n : null; }

        public static int StyleOf(string name)
        {
            unchecked
            {
                int h = (int)2166136261;
                foreach (char c in name.ToLowerInvariant()) h = (h ^ c) * 16777619;
                return h & 0x7fffffff;
            }
        }

        /// <summary>True while somebody is out of sight in a cabin.</summary>
        public bool IsHidden(Npc n)
        {
            if (n.Riding && n.LiftStage == 2) return true;                 // in the elevator with the door shut
            if (n.Outside) return true;                                    // out in the street
            Room r = LayoutOf(n.Level).RoomAt((int)Math.Floor(n.X), (int)Math.Floor(n.Y));
            return r != null && r.Hidden;
        }

        /// <summary>True while somebody is in the toilets (a cabin, the hall or at a basin).</summary>
        public bool AnyoneInToilets()
        {
            foreach (Npc n in Npcs)
            {
                if (n.Level != 0 || n.Riding) continue;
                int tx = (int)Math.Floor(n.X), ty = (int)Math.Floor(n.Y);
                if (tx >= 18 && ty >= 5 && ty < 10) return true;
            }
            return false;
        }

        /// <summary>
        /// True when somebody is within the given distance (in tiles) of a point (in tiles). Somebody sitting in a closed
        /// cabin does not count: the door of the cabin shuts behind them.
        /// </summary>
        public bool Near(double x, double y, double reach) { return Near(0, x, y, reach); }

        /// <summary>The same for a floor (0 the office, 1 the floor above).</summary>
        public bool Near(int level, double x, double y, double reach)
        {
            foreach (Npc n in Npcs)
            {
                if (n.Level != level || n.Riding) continue;
                if (!n.Walking && IsHidden(n)) continue;
                double dx = n.X - x, dy = n.Y - y;
                if (dx * dx + dy * dy < reach * reach) return true;
            }
            return false;
        }

        /// <summary>True when the cabin whose door is on this tile column is out of service.</summary>
        public bool CabinBroken(int doorX)
        {
            foreach (Spot s in errands) if (s.Group == "cabin" && s.Tx == doorX) return s.Broken;
            return false;
        }

        /// <summary>
        /// Moves time forward. <paramref name="presence"/> says who is there, <paramref name="deskOf"/> gives each account its
        /// desk, <paramref name="use"/> is called with the key of a thing a worker starts to use. The first call puts the workers
        /// whose accounts are open at their desks, as they would already be when the floor is first looked at.
        /// </summary>
        public void Update(double seconds, Dictionary<string, Presence> presence, Dictionary<string, int> deskOf, Action<string> use)
        {
            if (seconds > 0.25) seconds = 0.25;
            if (seconds < 0) seconds = 0;
            Time += seconds;
            bool first = !seeded;
            seeded = true;
            foreach (KeyValuePair<string, Presence> kv in presence)
            {
                Npc n = Find(kv.Key);
                if (kv.Value == Presence.Away)
                {
                    if (n != null && !n.Leaving) { n.AwayFor += seconds; if (n.AwayFor >= LeaveDelay) Leave(n); }
                    else if (n == null) EnsureResident(kv.Key);
                    continue;
                }
                int desk;
                if (!deskOf.TryGetValue(kv.Key, out desk) || desk < 0 || desk >= desks.Length) continue;
                bool created = n == null;
                if (n == null) n = AdoptResident(kv.Key) ?? (first ? Seat(kv.Key, desk) : Arrive(kv.Key));
                n.AwayFor = 0;
                if (n.Presence == Presence.Busy && kv.Value == Presence.Idle) n.Wait = Math.Min(n.Wait, Between(2, 15));       // the work is done: it gets up from the desk soon
                n.Presence = kv.Value;
                if (created && first && kv.Value == Presence.Idle) n.Wait = Between(3, 30);                                    // not at the desk for minutes with nothing to do
                if (n.Leaving) { n.Leaving = false; n.Goal = null; n.Way = null; n.Wait = 0; }
            }
            foreach (Npc n in Npcs.ToArray())
                if (!n.Repairman && !n.Helper && !n.Cleaner && !n.Courier && !presence.ContainsKey(n.Account) && !n.Leaving) Leave(n);
            ForgetResidents(presence);
            StepResidents(seconds);
            StepFloors(seconds, presence, deskOf);
            StepStaff(seconds);
            StepOrders(seconds);
            StepCanteen(seconds, deskOf);
            foreach (Npc n in Npcs.ToArray())
            {
                if (n.Repairman) StepRepairman(n, seconds, use);
                else if (n.Helper) StepHelper(n, seconds, use);
                else if (n.Cleaner) StepCleaner(n, seconds, use);
                else if (n.Courier) StepCourier(n, seconds, use);
                else Step(n, seconds, deskOf, use);
            }
            PoolTurn(seconds);
            DispatchRepairman();
            StepTalk(seconds);
            // the chairs of the kitchen slide in and out
            foreach (Spot c in errands)
                if (c.Chair)
                {
                    double d = c.PullTarget - c.Pull, step = 3.0 * seconds;
                    c.Pull = Math.Abs(d) <= step ? c.PullTarget : c.Pull + Math.Sign(d) * step;
                }
        }

        /// <summary>How far the kitchen chair on a tile is pulled out (0 pushed in under the table, 1 pulled out).</summary>
        public double ChairPullAt(int tx, int ty)
        {
            foreach (Spot s in errands) if (s.Chair && s.Tx == tx && s.Ty == ty) return s.Pull;
            return 0.0;
        }

        /// <summary>How many workers stand at the pool table with a cue.</summary>
        public int PlayersAtTable()
        {
            int c = 0;
            foreach (Npc n in Npcs) if (!n.Walking && n.HasCue && n.At != null && n.At.Group == "pool") c++;
            return c;
        }

        /// <summary>How many cues are out of the rack.</summary>
        public int CuesTaken()
        {
            int c = 0;
            foreach (Npc n in Npcs) if (n.HasCue) c++;
            return c;
        }

        /// <summary>True while the worker of this account sits at its desk and is awake (its screen is in use).</summary>
        public bool SeatedAtDesk(string account)
        {
            Npc n = Find(account);
            return n != null && !n.Walking && n.At != null && n.At.Desk >= 0 && !n.Leaving && !n.Dozing;
        }
    }
}
