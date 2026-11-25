// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web.Script.Serialization;

namespace ClaudeTogether
{
    // What the player can change on the ground floor: the desks of the main office, the decorations in every room (the office, the
    // kitchen, the hall and the game room), and the floor and the wallpaper of each of those rooms.
    // Plain data with no drawing and no file access, so the rules can be tested with Mono.
    // Core.Office.cs saves it as office.json.

    sealed class DeskPos
    {
        public int X, Y;
        public string Account;     // the account that sits here, or null for an empty desk
    }

    sealed class DecorItem
    {
        public PropKind Kind;
        public int X, Y, Variant;
        public int Rot;            // 0, or 1 when turned with the R key
    }

    /// <summary>One thing the player can put in the building.</summary>
    sealed class DecorKind
    {
        public PropKind Kind;
        public int Variant, W, H;
        public bool Blocks, OnWall;
        public string Name;        // English; Loc.T when shown
        public string Group = "furniture";      // the tab of the panel it is in: furniture, games or wall
        public int Max;            // how many may stand in the building (0: as many as you like)
        public int Only = -1;      // the kind of room it must stand in (a RoomKind), or -1 for any room
        public bool Set;           // a table with a chair on each side (made of three props)
        public bool Top;           // may stand on a kitchen counter
        public bool CounterOnly;   // ... and must (a microwave, a toaster, a coffee machine)
        /// <summary>A rug turns a quarter (its footprint swaps); everything else is mirrored.</summary>
        public bool Turns { get { return Kind == PropKind.Rug; } }
        public int Wid(int rot) { return Turns && (rot & 1) == 1 ? H : W; }
        public int Hei(int rot) { return Turns && (rot & 1) == 1 ? W : H; }
        public DecorKind(string name, PropKind kind, int variant, int w, int h, bool blocks, bool onWall)
        {
            Name = name; Kind = kind; Variant = variant; W = w; H = h; Blocks = blocks; OnWall = onWall;
        }
        public DecorKind In(string group) { Group = group; return this; }
        public DecorKind Limit(int max) { Max = max; return this; }
        public DecorKind OnlyIn(RoomKind room) { Only = (int)room; return this; }
        public DecorKind AsSet() { Set = true; return this; }
        public DecorKind OnCounters() { Top = true; return this; }
        public DecorKind OnCountersOnly() { Top = true; CounterOnly = true; return this; }
    }

    static class OfficeStyles
    {
        public static readonly string[] Floors = { "wood", "lightwood", "darkwood", "tiles", "carpetblue", "carpetgreen", "kitchen", "hall", "purple" };
        public static readonly string[] FloorNames = { "Wood", "Light wood", "Dark wood", "Gray tiles", "Blue carpet", "Green carpet", "Cream tiles", "Blue tiles", "Purple carpet" };
        public static readonly string[] Wallpapers = { "cream", "sage", "sky", "brick", "stripes", "mint", "hall", "neon" };
        public static readonly string[] WallpaperNames = { "Cream", "Sage", "Sky blue", "Brick", "Stripes", "Mint tiles", "Teal tiles", "Neon night" };

        /// <summary>The rooms of the ground floor that have a floor and a wallpaper of their own, in the order of the styles below.</summary>
        public static readonly string[] Rooms = { "office", "kitchen", "hall", "game" };
        public static readonly string[] RoomNames = { "Office", "Kitchen", "Hall", "Game room" };
        public static readonly string[] DefaultFloors = { "wood", "kitchen", "hall", "purple" };
        public static readonly string[] DefaultWalls = { "cream", "mint", "hall", "neon" };

        public static bool IsFloor(string s) { return Array.IndexOf(Floors, s) >= 0; }
        public static bool IsWallpaper(string s) { return Array.IndexOf(Wallpapers, s) >= 0; }

        /// <summary>Which of the four rooms a kind of room is (0 to 3), or -1 for a room the player does not decorate.</summary>
        public static int RoomIndex(RoomKind kind)
        {
            switch (kind)
            {
                case RoomKind.Office: return 0;
                case RoomKind.Kitchen: return 1;
                case RoomKind.Hall: return 2;
                case RoomKind.Game: return 3;
                default: return -1;
            }
        }
    }

    enum Why { Ok, Outside, Overlap, Doors, Gap, Blocked, TooMany, Room, Limit, Counter }

    sealed class OfficeState
    {
        public const int MaxItems = 90;
        public const int Version = 2;                     // 2: the whole ground floor (1: the main office only)
        public string[] RoomFloor = (string[])OfficeStyles.DefaultFloors.Clone();
        public string[] RoomWall = (string[])OfficeStyles.DefaultWalls.Clone();
        public List<DeskPos> Desks = new List<DeskPos>();
        public List<DecorItem> Items = new List<DecorItem>();

        /// <summary>The floor and the wallpaper of the main office.</summary>
        public string Floor { get { return RoomFloor[0]; } set { RoomFloor[0] = value; } }
        public string Wallpaper { get { return RoomWall[0]; } set { RoomWall[0] = value; } }

        /// <summary>The floor style of a room, or null for a room that is not decorated (the floor above).</summary>
        public string FloorFor(RoomKind kind) { int i = OfficeStyles.RoomIndex(kind); return i < 0 ? null : RoomFloor[i]; }
        public string WallFor(RoomKind kind) { int i = OfficeStyles.RoomIndex(kind); return i < 0 ? null : RoomWall[i]; }

        public static OfficeState Default()
        {
            OfficeState s = new OfficeState();
            s.ResetDesks();
            s.ResetItems();
            return s;
        }

        public void ResetDesks()
        {
            List<string> keep = Desks.Select(d => d.Account).ToList();
            Desks.Clear();
            foreach (int y in new[] { 5, 11 })
                foreach (int x in new[] { 1, 4, 7, 10, 13 })
                {
                    DeskPos d = new DeskPos();
                    d.X = x; d.Y = y;
                    d.Account = Desks.Count < keep.Count ? keep[Desks.Count] : null;
                    Desks.Add(d);
                }
        }

        public void ResetItems()
        {
            Items.Clear();
            Add(PropKind.Clock, 0, 5, 0);          // not over the elevator (columns 3 and 4)
            Add(PropKind.Whiteboard, 0, 8, 0);
            Add(PropKind.Bookshelf, 0, 12, 1);
            Add(PropKind.Cooler, 0, 5, 1);
            Add(PropKind.Rug, 0, 1, 1);
            Add(PropKind.Plant, 0, 17, 1);
            Add(PropKind.Plant, 0, 16, 6);
            Add(PropKind.Plant, 0, 17, 15);
            Add(PropKind.Plant, 0, 0, 15);
            AddRoomItems();
        }

        /// <summary>The furniture the building starts with outside the main office (an office saved before the whole building could be decorated gets these too).</summary>
        void AddRoomItems()
        {
            Add(PropKind.Microwave, 0, 22, 1);              // the kitchen: on the counters
            Add(PropKind.Toaster, 0, 23, 1);
            Add(PropKind.Coffee, 0, 25, 1);
            Add(PropKind.Cooler, 0, 26, 1);
            Add(PropKind.SmallTable, 0, 19, 3);             // two tables with a chair on each side
            Add(PropKind.SmallTable, 0, 24, 3);
            Add(PropKind.Bin, 0, 29, 8);                    // the hall
            Add(PropKind.NeonSign, 0, 19, 10);              // the game room
            Add(PropKind.Poster, 0, 22, 10);
            Add(PropKind.CueRack, 0, 24, 10);
            Add(PropKind.DartBoard, 0, 29, 10);
            Add(PropKind.Rug, 1, 21, 12);
            Add(PropKind.Sofa, 0, 19, 11);
            Add(PropKind.SideTable, 0, 23, 11);
            Add(PropKind.Arcade, 0, 25, 11);
            Add(PropKind.Arcade, 1, 26, 11);
            Add(PropKind.Arcade, 2, 27, 11);
            Add(PropKind.Vending, 0, 28, 11);               // one tile off the wall, so its right edge shows
            Add(PropKind.Billiard, 0, 22, 13);              // 5 x 2 tiles in the middle of the rug: players can walk all round it
            Add(PropKind.Armchair, 0, 19, 15);
            Add(PropKind.BeanBag, 0, 20, 15);
            Add(PropKind.Bin, 0, 29, 15);
        }

        void Add(PropKind kind, int variant, int x, int y)
        {
            DecorItem it = new DecorItem();
            it.Kind = kind; it.Variant = variant; it.X = x; it.Y = y;
            Items.Add(it);
        }

        public OfficeState Clone()
        {
            OfficeState c = new OfficeState();
            c.RoomFloor = (string[])RoomFloor.Clone(); c.RoomWall = (string[])RoomWall.Clone();
            foreach (DeskPos d in Desks) { DeskPos n = new DeskPos(); n.X = d.X; n.Y = d.Y; n.Account = d.Account; c.Desks.Add(n); }
            foreach (DecorItem i in Items) { DecorItem n = new DecorItem(); n.Kind = i.Kind; n.Variant = i.Variant; n.X = i.X; n.Y = i.Y; n.Rot = i.Rot; c.Items.Add(n); }
            return c;
        }

        public int DeskOf(string account)
        {
            for (int i = 0; i < Desks.Count; i++)
                if (Desks[i].Account != null && Desks[i].Account.Equals(account, StringComparison.OrdinalIgnoreCase)) return i;
            return -1;
        }

        /// <summary>
        /// Keeps the desks in step with the accounts: desks of accounts that are gone become empty, accounts without
        /// a desk take the first empty one. Returns true when something changed.
        /// </summary>
        public bool Sync(IEnumerable<string> accounts)
        {
            List<string> list = accounts.ToList();
            bool changed = false;
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (DeskPos d in Desks)
            {
                if (d.Account == null) continue;
                bool gone = !list.Any(a => a.Equals(d.Account, StringComparison.OrdinalIgnoreCase));
                if (gone || !seen.Add(d.Account)) { d.Account = null; changed = true; }
            }
            foreach (string a in list)
            {
                if (DeskOf(a) >= 0) continue;
                DeskPos free = Desks.FirstOrDefault(d => d.Account == null);
                if (free == null) break;
                free.Account = a;
                changed = true;
            }
            return changed;
        }

        // ---------- saving ----------

        public string ToJson()
        {
            List<object> desks = new List<object>();
            foreach (DeskPos d in Desks)
            {
                Dictionary<string, object> o = new Dictionary<string, object>();
                o["x"] = d.X; o["y"] = d.Y; o["account"] = d.Account ?? "";
                desks.Add(o);
            }
            List<object> items = new List<object>();
            foreach (DecorItem i in Items)
            {
                Dictionary<string, object> o = new Dictionary<string, object>();
                o["kind"] = i.Kind.ToString(); o["variant"] = i.Variant; o["x"] = i.X; o["y"] = i.Y; if (i.Rot != 0) o["rot"] = i.Rot;
                items.Add(o);
            }
            Dictionary<string, object> rooms = new Dictionary<string, object>();
            for (int r = 1; r < OfficeStyles.Rooms.Length; r++)
            {
                Dictionary<string, object> o = new Dictionary<string, object>();
                o["floor"] = RoomFloor[r]; o["wallpaper"] = RoomWall[r];
                rooms[OfficeStyles.Rooms[r]] = o;
            }
            Dictionary<string, object> root = new Dictionary<string, object>();
            root["version"] = Version;
            root["floor"] = Floor; root["wallpaper"] = Wallpaper; root["rooms"] = rooms; root["desks"] = desks; root["items"] = items;
            return new JavaScriptSerializer().Serialize(root);
        }

        static string Str(Dictionary<string, object> d, string key)
        {
            object v;
            return d.TryGetValue(key, out v) && v != null ? v.ToString() : "";
        }

        static int Num(Dictionary<string, object> d, string key, int fallback)
        {
            object v;
            try { return d.TryGetValue(key, out v) && v != null ? Convert.ToInt32(v) : fallback; }
            catch (Exception) { return fallback; }
        }

        static IEnumerable<Dictionary<string, object>> Rows(Dictionary<string, object> root, string key)
        {
            object v;
            if (!root.TryGetValue(key, out v) || v == null || v is string || !(v is IEnumerable)) yield break;
            foreach (object o in (IEnumerable)v)
            {
                Dictionary<string, object> d = o as Dictionary<string, object>;
                if (d != null) yield return d;
            }
        }

        /// <summary>
        /// Reads a saved office. Anything unreadable or against the rules is repaired: unknown styles fall back to the
        /// defaults, desks that cannot stand where they were saved go back to their default place, and decorations
        /// that do not fit are dropped. It never throws. An office saved before the whole building could be decorated has only
        /// the things of the main office: the furniture of the other rooms is added as it was.
        /// </summary>
        public static OfficeState FromJson(string json)
        {
            OfficeState s = Default();
            try
            {
                Dictionary<string, object> root = new JavaScriptSerializer().DeserializeObject(json) as Dictionary<string, object>;
                if (root == null) return s;
                string floor = Str(root, "floor"), wall = Str(root, "wallpaper");
                if (OfficeStyles.IsFloor(floor)) s.Floor = floor;
                if (OfficeStyles.IsWallpaper(wall)) s.Wallpaper = wall;
                object roomsObj;
                Dictionary<string, object> rooms = root.TryGetValue("rooms", out roomsObj) ? roomsObj as Dictionary<string, object> : null;
                if (rooms != null)
                    for (int r = 1; r < OfficeStyles.Rooms.Length; r++)
                    {
                        object one;
                        Dictionary<string, object> o = rooms.TryGetValue(OfficeStyles.Rooms[r], out one) ? one as Dictionary<string, object> : null;
                        if (o == null) continue;
                        string f = Str(o, "floor"), w = Str(o, "wallpaper");
                        if (OfficeStyles.IsFloor(f)) s.RoomFloor[r] = f;
                        if (OfficeStyles.IsWallpaper(w)) s.RoomWall[r] = w;
                    }

                OfficeState read = new OfficeState();
                read.RoomFloor = (string[])s.RoomFloor.Clone(); read.RoomWall = (string[])s.RoomWall.Clone();
                int n = 0;
                foreach (Dictionary<string, object> d in Rows(root, "desks"))
                {
                    if (n >= s.Desks.Count) break;
                    DeskPos p = new DeskPos();
                    p.X = Num(d, "x", s.Desks[n].X); p.Y = Num(d, "y", s.Desks[n].Y);
                    string acc = Str(d, "account");
                    p.Account = acc.Length > 0 ? acc : null;
                    read.Desks.Add(p);
                    n++;
                }
                for (; n < s.Desks.Count; n++)
                {
                    DeskPos p = new DeskPos();
                    p.X = s.Desks[n].X; p.Y = s.Desks[n].Y;
                    read.Desks.Add(p);
                }
                if (root.ContainsKey("items"))
                {
                    foreach (Dictionary<string, object> d in Rows(root, "items"))
                    {
                        PropKind kind;
                        if (!Enum.TryParse<PropKind>(Str(d, "kind"), out kind)) continue;
                        DecorItem it = new DecorItem();
                        it.Kind = kind; it.Variant = Num(d, "variant", 0); it.X = Num(d, "x", 0); it.Y = Num(d, "y", 0); it.Rot = Num(d, "rot", 0) & 1;
                        DecorKind found = Decorating.Find(it.Kind, it.Variant);
                        if (found != null && !Decorating.OnElevator(it, found)) read.Items.Add(it);
                    }
                    if (Num(root, "version", 1) < 2)
                    {
                        OfficeState start = new OfficeState();
                        start.AddRoomItems();
                        read.Items.AddRange(start.Items);
                    }
                }
                else read.Items = s.Items;
                return read.Repaired();
            }
            catch (Exception) { return s; }
        }

        OfficeState Repaired()
        {
            OfficeState s = this;
            if (Decorating.Check(s) == Why.Ok) return s;
            s = Clone();
            s.ResetDesks();
            for (int i = 0; i < Desks.Count && i < s.Desks.Count; i++) s.Desks[i].Account = Desks[i].Account;
            // drop what does not fit, one thing at a time, starting with the one that was added last
            while (s.Items.Count > 0 && Decorating.Check(s) != Why.Ok)
            {
                int bad = Decorating.FirstBad(s);
                for (int i = s.Items.Count - 1; i >= 0 && bad < 0; i--)       // nothing stands in a wrong place: the way is blocked; find what blocks it
                {
                    OfficeState t = s.Clone();
                    t.Items.RemoveAt(i);
                    if (Decorating.Check(t) == Why.Ok) bad = i;
                }
                s.Items.RemoveAt(bad >= 0 ? bad : s.Items.Count - 1);
            }
            if (Decorating.Check(s) == Why.Ok) return s;
            OfficeState d = Default();
            d.RoomFloor = (string[])RoomFloor.Clone(); d.RoomWall = (string[])RoomWall.Clone();
            for (int i = 0; i < d.Desks.Count && i < Desks.Count; i++) d.Desks[i].Account = Desks[i].Account;
            return d;
        }
    }

    /// <summary>The rules for what may stand where on the ground floor, and the list of things that can be added.</summary>
    static class Decorating
    {
        public static readonly DecorKind[] Catalog =
        {
            // furniture
            new DecorKind("Plant", PropKind.Plant, 0, 1, 1, true, false),
            new DecorKind("Bookshelf", PropKind.Bookshelf, 0, 2, 1, true, false),
            new DecorKind("Water cooler", PropKind.Cooler, 0, 1, 1, true, false).OnCounters(),
            new DecorKind("Armchair", PropKind.Armchair, 0, 1, 1, true, false),
            new DecorKind("Bean bag", PropKind.BeanBag, 0, 1, 1, true, false),
            new DecorKind("Floor lamp", PropKind.Lamp, 0, 1, 1, true, false),
            new DecorKind("Bin", PropKind.Bin, 0, 1, 1, true, false),
            new DecorKind("Side table", PropKind.SideTable, 0, 1, 1, true, false),
            new DecorKind("Sofa", PropKind.Sofa, 0, 4, 1, true, false),
            new DecorKind("Kitchen table", PropKind.SmallTable, 0, 4, 1, true, false).AsSet().OnlyIn(RoomKind.Kitchen),
            new DecorKind("Microwave", PropKind.Microwave, 0, 1, 1, true, false).OnCountersOnly().Limit(1),
            new DecorKind("Toaster", PropKind.Toaster, 0, 1, 1, true, false).OnCountersOnly().Limit(1),
            new DecorKind("Coffee machine", PropKind.Coffee, 0, 1, 1, true, false).OnCountersOnly().Limit(1),
            new DecorKind("Mat", PropKind.Rug, 0, 2, 2, false, false),
            new DecorKind("Large rug", PropKind.Rug, 2, 4, 3, false, false),
            new DecorKind("Game rug", PropKind.Rug, 1, 7, 4, false, false),
            // games and vending
            new DecorKind("Pool table", PropKind.Billiard, 0, 5, 2, true, false).In("games").Limit(1),
            new DecorKind("Racing game", PropKind.Arcade, 0, 1, 1, true, false).In("games").Limit(1),
            new DecorKind("Shooting game", PropKind.Arcade, 1, 1, 1, true, false).In("games").Limit(1),
            new DecorKind("Puzzle game", PropKind.Arcade, 2, 1, 1, true, false).In("games").Limit(1),
            new DecorKind("Vending machine", PropKind.Vending, 0, 1, 1, true, false).In("games").Limit(1),
            // on the wall
            new DecorKind("Clock", PropKind.Clock, 0, 1, 1, false, true).In("wall"),
            new DecorKind("Whiteboard", PropKind.Whiteboard, 0, 2, 1, false, true).In("wall"),
            new DecorKind("Picture", PropKind.Poster, 1, 2, 1, false, true).In("wall"),
            new DecorKind("Poster", PropKind.Poster, 0, 2, 1, false, true).In("wall"),
            new DecorKind("Neon sign", PropKind.NeonSign, 0, 3, 1, false, true).In("wall"),
            new DecorKind("Cue rack", PropKind.CueRack, 0, 1, 1, false, true).In("wall").Limit(1),
            new DecorKind("Dart board", PropKind.DartBoard, 0, 1, 1, false, true).In("wall"),
        };

        public static readonly string[] Groups = { "furniture", "games", "wall" };
        public static readonly string[] GroupNames = { "Furniture", "Games", "Wall" };

        /// <summary>
        /// True when an item sits where the elevator (added to the building later) hangs or where people stand to call it. Saved offices
        /// from before the elevator may have something there; it is left out when the office is read.
        /// </summary>
        public static bool OnElevator(DecorItem it, DecorKind k)
        {
            TileRect r = new TileRect(it.X, it.Y, k.Wid(it.Rot), k.Hei(it.Rot));
            if (k.OnWall) return r.Overlaps(FloorPlan.ElevatorWall) || r.Overlaps(FloorPlan.PhoneWall);
            if (k.Blocks && r.Overlaps(FloorPlan.CatCorner)) return true;            // the cat's corner (a rug may lie under it)
            return k.Blocks && (r.Overlaps(FloorPlan.ElevatorFront) || r.Overlaps(FloorPlan.PhoneFront) || r.Overlaps(FloorPlan.CatFront));
        }

        public static DecorKind Find(PropKind kind, int variant)
        {
            return Catalog.FirstOrDefault(k => k.Kind == kind && k.Variant == variant);
        }

        static bool Decorated(RoomKind kind) { return OfficeStyles.RoomIndex(kind) >= 0; }

        /// <summary>
        /// Where a thing may stand: a wall thing hangs on the back wall of a room, anything else stands on the floor of one room (not on
        /// its back wall row, not on its last row, not across a wall), and some things only belong in a certain room.
        /// </summary>
        static Why Where(Layout l, DecorKind k, TileRect r)
        {
            if (k.OnWall)
            {
                foreach (TileRect b in l.BackRows)
                {
                    if (r.Y != b.Y || r.X < b.X || r.X + r.W > b.X + b.W) continue;
                    Room room = l.RoomAt(b.X, b.Y);
                    if (room == null || !Decorated(room.Kind)) return Why.Outside;
                    return k.Only >= 0 && (int)room.Kind != k.Only ? Why.Room : Why.Ok;
                }
                return Why.Outside;
            }
            Room at = l.RoomAt(r.X, r.Y);
            if (at == null || !Decorated(at.Kind)) return Why.Outside;
            for (int x = r.X; x < r.X + r.W; x++)
                for (int y = r.Y; y < r.Y + r.H; y++)
                {
                    if (l.RoomAt(x, y) != at) return Why.Outside;
                    foreach (TileRect b in l.BackRows) if (b.Contains(x, y)) return Why.Outside;
                    foreach (TileRect e in l.LastRows) if (e.Contains(x, y)) return Why.Outside;
                    if (x > r.X && l.IsWallEdge(false, x, y)) return Why.Outside;
                    if (y > r.Y && l.IsWallEdge(true, x, y)) return Why.Outside;
                }
            if (k.Only >= 0 && (int)at.Kind != k.Only) return Why.Room;
            if (k.CounterOnly)                 // it stands on the worktop: every tile of it is on a kitchen counter
                for (int x = r.X; x < r.X + r.W; x++)
                    for (int y = r.Y; y < r.Y + r.H; y++)
                    {
                        bool onCounter = false;
                        foreach (Prop c in l.Props) if (c.Kind == PropKind.Counter && c.Rect.Contains(x, y)) onCounter = true;
                        if (!onCounter) return Why.Counter;
                    }
            return Why.Ok;
        }

        /// <summary>True for a counter and something standing on it (the one rests on the other).</summary>
        static bool OnCounter(Prop a, Prop b)
        {
            return a != null && b != null && ((a.Top && b.Kind == PropKind.Counter) || (b.Top && a.Kind == PropKind.Counter));
        }

        /// <summary>The row of the back wall that a wall thing hangs on when the mouse is over tile (tx, ty): the back wall of the room there.</summary>
        public static int WallRowAt(Layout l, int tx, int ty)
        {
            Room room = l.RoomAt(tx, ty);
            int best = -1;
            foreach (TileRect b in l.BackRows)
            {
                if (tx < b.X || tx >= b.X + b.W || b.Y > ty) continue;
                if (room != null && l.RoomAt(b.X, b.Y) != room) continue;
                if (b.Y > best) best = b.Y;
            }
            if (best >= 0) return best;
            foreach (TileRect b in l.BackRows) if (tx >= b.X && tx < b.X + b.W && (best < 0 || Math.Abs(b.Y - ty) < Math.Abs(best - ty))) best = b.Y;
            return best < 0 ? 0 : best;
        }

        /// <summary>True when the thing lies inside the 30 x 17 tiles of the floor (the layout cannot be built from one that does not).</summary>
        static bool InGrid(DecorItem it, DecorKind k)
        {
            return it.X >= 0 && it.Y >= 0 && it.X + k.Wid(it.Rot) <= FloorPlan.Cols && it.Y + k.Hei(it.Rot) <= FloorPlan.Rows;
        }

        /// <summary>The first item (in the order of the list) that does not stand where it may, or -1.</summary>
        public static int FirstBad(OfficeState st)
        {
            for (int i = 0; i < st.Items.Count; i++)
            {
                DecorKind k0 = Find(st.Items[i].Kind, st.Items[i].Variant);
                if (k0 == null || !InGrid(st.Items[i], k0)) return i;
            }
            Layout l = FloorPlan.Build(st);
            Dictionary<string, int> count = new Dictionary<string, int>();
            for (int i = 0; i < st.Items.Count; i++)
            {
                DecorItem it = st.Items[i];
                DecorKind k = Find(it.Kind, it.Variant);
                if (k == null) return i;
                string key = it.Kind + ":" + it.Variant;
                int c;
                count.TryGetValue(key, out c);
                count[key] = ++c;
                if (k.Max > 0 && c > k.Max) return i;
                if (Where(l, k, new TileRect(it.X, it.Y, k.Wid(it.Rot), k.Hei(it.Rot))) != Why.Ok) return i;
            }
            return -1;
        }

        /// <summary>Checks the whole ground floor against the rules. Ok when everything may stand where it is.</summary>
        public static Why Check(OfficeState st)
        {
            if (st.Items.Count > OfficeState.MaxItems) return Why.TooMany;
            foreach (DeskPos d in st.Desks)
                if (d.X < 0 || d.X + 2 > 18 || d.Y < 1 || d.Y + 2 > 16) return Why.Outside;
            foreach (DecorItem it in st.Items)
            {
                DecorKind k0 = Find(it.Kind, it.Variant);
                if (k0 == null || !InGrid(it, k0)) return Why.Outside;
            }

            Layout l = FloorPlan.Build(st);
            Dictionary<string, int> count = new Dictionary<string, int>();
            foreach (DecorItem it in st.Items)
            {
                DecorKind k = Find(it.Kind, it.Variant);
                if (k == null) return Why.Outside;
                string key = it.Kind + ":" + it.Variant;
                int c;
                count.TryGetValue(key, out c);
                count[key] = ++c;
                if (k.Max > 0 && c > k.Max) return Why.Limit;
                Why where = Where(l, k, new TileRect(it.X, it.Y, k.Wid(it.Rot), k.Hei(it.Rot)));
                if (where != Why.Ok) return where;
            }

            // desks (the desk and the chair) and blocking furniture must not overlap
            List<TileRect> solids = new List<TileRect>();
            List<Prop> owners = new List<Prop>();                // what each solid belongs to (null: a desk or a chair)
            foreach (Slot s in l.Slots) { solids.Add(new TileRect(s.X, s.Y, 2, 1)); owners.Add(null); solids.Add(new TileRect(s.ChairX, s.ChairY, 1, 1)); owners.Add(null); }
            foreach (Prop p in l.Props) if (p.Blocks && !p.OnWall) { solids.Add(p.Rect); owners.Add(p); }
            for (int a = 0; a < solids.Count; a++)
                for (int b = a + 1; b < solids.Count; b++)
                    if (solids[a].Overlaps(solids[b]) && !OnCounter(owners[a], owners[b])) return Why.Overlap;
            // things hung on the wall must not overlap each other or the windows and the entrance
            List<TileRect> hung = new List<TileRect>();
            foreach (Prop p in l.Props) if (p.OnWall) hung.Add(p.Rect);
            foreach (Door d in l.Doors) if (d.Kind == DoorKind.Main) hung.Add(new TileRect(d.X, d.Y, d.Len, 1));
            for (int a = 0; a < hung.Count; a++)
                for (int b = a + 1; b < hung.Count; b++)
                    if (hung[a].Overlaps(hung[b])) return Why.Overlap;
            // the space in front of the doors stays free
            foreach (TileRect r in solids)
                foreach (TileRect z in l.KeepClear) if (r.Overlaps(z)) return Why.Doors;
            // desks leave a gap so that people can walk between them
            for (int a = 0; a < l.Slots.Count; a++)
                for (int b = a + 1; b < l.Slots.Count; b++)
                    if (Math.Abs(l.Slots[a].X - l.Slots[b].X) < 3 && Math.Abs(l.Slots[a].Y - l.Slots[b].Y) < 3) return Why.Gap;
            // and everyone can still walk from the entrance to every chair, every door and every place that is used (a basin, the stove, the sofa, a side of the pool table ...)
            HashSet<int> reach = l.Reach(1, 1);
            foreach (Slot s in l.Slots) if (!l.ReachedTile(reach, s.ChairX, s.ChairY)) return Why.Blocked;
            foreach (Door d in l.Doors)
                if (d.Kind == DoorKind.Opening)
                    for (int i = 0; i < d.Len; i++)
                        if (!l.ReachedTile(reach, d.X - 1, d.Y + i) || !l.ReachedTile(reach, d.X, d.Y + i)) return Why.Blocked;
            foreach (Spot sp in Spots.Errands(l)) if (!l.ReachedTile(reach, sp.Tx, sp.Ty)) return Why.Blocked;
            return Why.Ok;
        }

        /// <summary>Would the office stay valid with a desk moved to (x, y)?</summary>
        public static Why CanMoveDesk(OfficeState st, int desk, int x, int y)
        {
            OfficeState c = st.Clone();
            c.Desks[desk].X = x; c.Desks[desk].Y = y;
            return Check(c);
        }

        public static Why CanMoveItem(OfficeState st, int item, int x, int y)
        {
            OfficeState c = st.Clone();
            c.Items[item].X = x; c.Items[item].Y = y;
            return Check(c);
        }

        /// <summary>Would the office stay valid with an item moved to (x, y) and turned (rot)?</summary>
        public static Why CanPlaceItem(OfficeState st, int item, int x, int y, int rot)
        {
            OfficeState c = st.Clone();
            c.Items[item].X = x; c.Items[item].Y = y; c.Items[item].Rot = rot & 1;
            return Check(c);
        }

        public static Why CanAdd(OfficeState st, DecorKind kind, int x, int y) { return CanAdd(st, kind, x, y, 0); }

        public static Why CanAdd(OfficeState st, DecorKind kind, int x, int y, int rot)
        {
            OfficeState c = st.Clone();
            DecorItem it = new DecorItem();
            it.Kind = kind.Kind; it.Variant = kind.Variant; it.X = x; it.Y = y; it.Rot = rot & 1;
            c.Items.Add(it);
            return Check(c);
        }
    }
}
