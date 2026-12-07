// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;
using WinTimer = System.Windows.Forms.Timer;

namespace ClaudeTogether
{
    /// <summary>
    /// The pixel office floor, scaled by a whole number. Every desk is always there: a desk with an account, or an empty
    /// one with a small plus. In decorating mode the main office can be changed: desks and things are dragged, new things
    /// are placed, floor and wallpaper are chosen in a panel. The rules live in Decorating; this control only asks them.
    /// </summary>
    partial class FloorView : Control
    {
        OfficeState office = OfficeState.Default();
        Layout layout;
        Bitmap staticLayer, composite;
        FloorArt.LightSet lights;
        double toiletFade = 0.0;           // 0 = lights off, 1 = on; follows whether somebody is in the toilets
        List<Account> accounts = new List<Account>();
        Dictionary<string, CardState> states = new Dictionary<string, CardState>();
        int hover = -1;
        string tipText = "";
        readonly ToolTip tip = new ToolTip();

        // decorating
        bool editing;
        FloorPanel panel;
        DecorKind placing;
        int dragDesk = -1, dragItem = -1;
        int grabX, grabY;
        int ghostX, ghostY;
        Why ghostWhy = Why.Ok;
        int selDesk = -1, selItem = -1;
        int turn;                          // 0 or 1: the turn of the thing being placed or dragged (R key)
        Point lastEdit;                    // the last mouse position while decorating
        OfficeState without;               // while an item is dragged: the office without it, for the fixed picture
        Bitmap dragStatic;                 // the fixed picture of that office, drawn once when the drag starts
        int styleRoom;                     // the room whose floor and wallpaper the panel changes (0 office, 1 kitchen, 2 hall, 3 game room)

        // time: the animation clock, the system clock, the doors and the things people are using
        static readonly DateTime Epoch0 = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        readonly System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
        readonly WinTimer anim = new WinTimer();
        readonly ActiveProps active = new ActiveProps();
        Swing[] swings = new Swing[0];
        DateTime clockNow = DateTime.Now;
        long clockMs, lastMs;
        bool frozen;
        Point? mouseLogical;
        int lightStep = -1;
        Crowd crowd;                                        // the little workers (made again whenever the floor is rebuilt)
        Dictionary<string, Presence> presence = new Dictionary<string, Presence>();
        bool presenceKnown;

        // the doors of the elevator on each floor: how far open (0 to 1); they open for a worker and when the mouse comes to them
        readonly double[] liftProgress = new double[2];
        bool liftHover;

        // a window too small for the whole building shows only the office: the rooms on the right are hidden (the workers in them go on)
        bool compact;

        // the two floors: 0 the office (where the workers are), 1 the floor above (lobby, meeting rooms, prayer room, tea house, storage)
        int level;
        CityFlow flow;                     // the traffic of the city outside
        bool panning, panMoved;            // the map is being dragged
        Point panLast, panStart;
        string worldHover;                 // in the street: what the mouse is over ("office" or "bin")
        long binLidUntil;                  // the dumpster lid stays open until this time (a click on it)
        int rotBeforeStairs;               // the view the office had before going up (the floor above is only shown in the usual view)
        Layout upper = FloorPlan.BuildUpper();
        Swing[] upperSwings;
        Bitmap upperStatic;
        FloorArt.LightSet upperLights;
        int upperLightStep = -1;
        int fadePhase;                     // 0 none, 1 going dark, 2 coming back
        double fadeT;                      // 0 to 1 within a phase
        int fadeTarget;
        const double FadeSeconds = 0.35;

        // the optional online features: the weather in the windows, the prayer times
        WeatherNow weather;
        PrayerDay prayerDay;
        int prayerLast = -1;

        // what the chats do: the card of a worker, and the "!" over a worker whose chat waits for the user
        Dictionary<string, List<ChatState>> chats = new Dictionary<string, List<ChatState>>(StringComparer.OrdinalIgnoreCase);
        bool tracking;                     // the hooks are switched on
        DateTime chatsAt = DateTime.UtcNow;
        AgentCard card;
        Rectangle cardAnchor;

        /// <summary>Set by whatever moves people around (later the little workers): somebody is in the toilets.</summary>
        public bool ToiletInUse { get; set; }

        /// <summary>The weather outside (null: not known or switched off).</summary>
        public void SetWeather(WeatherNow w)
        {
            weather = w;
            if (composite != null) { Compose(); Invalidate(); }
        }

        /// <summary>The prayer times of today (null: not known or switched off). At each one the workers go to the prayer room.</summary>
        public void SetPrayerDay(PrayerDay d)
        {
            if (d == null || prayerDay == null || prayerDay.Date != d.Date) prayerLast = -1;
            prayerDay = d;
        }

        public bool HasPrayerDayFor(DateTime date) { return prayerDay != null && prayerDay.Date == date.Date; }

        void StepPrayer()
        {
            if (prayerDay == null || crowd == null) return;
            if (prayerDay.Date != clockNow.Date) return;
            int due = Online.PrayerDue(prayerDay, clockNow, prayerLast);
            if (due < 0) return;
            prayerLast = due;
            crowd.CallToPrayer();
        }

        /// <summary>True while the floor above is shown.</summary>
        public bool Upstairs { get { return level == 1; } }
        /// <summary>True while the street outside is shown.</summary>
        public bool Outside { get { return level == 2; } }
        public int Level { get { return level; } }

        /// <summary>The layout of the floor that is shown.</summary>
        Layout Shown { get { return level == 1 ? upper : layout; } }

        /// <summary>Called with the account and "open", "login" or "menu".</summary>
        public Action<Account, string> Act;
        /// <summary>Called with the desk number when an empty desk is clicked.</summary>
        public Action<int> AddRequested;
        /// <summary>Called after every change of the office, to save it.</summary>
        public Action Changed;
        public Action EditEnded;
        /// <summary>Called with "run", "menu", "view" or "decorate" when a button of the header is clicked.</summary>
        public Action<string> HudAction;

        // the view: how many quarter turns the office is turned, and the size and place of the picture that belongs to it
        int rot, rotBeforeEdit;
        ViewGeo geo = ViewGeo.Of(0);
        /// <summary>Called when the office has been turned (or turned back by decorating), so the window can fit it.</summary>
        public Action ViewTurned;

        HudModel hud = new HudModel();
        string hudHover;
        const int WallBoard = 14;          // width of one board of the wall that fills the window round the office, in picture pixels

        /// <summary>Sets what the header shows (see HudModel).</summary>
        public void SetHud(HudModel model)
        {
            hud = model;
            if (composite != null) { Compose(); Invalidate(); }
        }

        List<HudButton> HudButtons()
        {
            hud.ShowFollow = crowd != null && accounts != null && accounts.Count > 0 && !compact && cedit == null;
            hud.FollowText = following != null ? Loc.T("Following") : Loc.T("Follow");
            if (level == 0) return FloorHud.Buttons(hud, editing, geo, compact);
            HudModel m = new HudModel();             // upstairs there is nothing to decorate and the view cannot be turned
            m.Sub = hud.Sub; m.Status = hud.Status; m.Busy = hud.Busy; m.RunText = hud.RunText; m.ViewText = hud.ViewText; m.DecorateText = hud.DecorateText;
            m.ShowView = hud.ShowView; m.ShowFollow = hud.ShowFollow; m.FollowText = hud.FollowText;
            if (level == 2) { m.ShowBack = true; m.BackText = Loc.T("Back to the office"); m.ShowEdit = fadePhase == 0; m.CityEditing = cedit != null; m.EditText = cedit != null ? Loc.T("Done") : Loc.T("Edit city"); m.ShowPlaces = cedit == null; m.PlacesText = Loc.T("New places"); }
            if (level == 3) { m.ShowBack = true; m.BackText = roomFrom == 4 ? Loc.T("Back to the map") : Loc.T("Back to the city"); }
            if (level == 4) { m.ShowBack = true; m.BackText = Loc.T("Back to the city"); m.ShowMaps = AnnexSheets.All.Count > 1; m.MapsText = Loc.T("Maps"); }
            return FloorHud.Buttons(m, editing, geo, compact);
        }

        public FloorView()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            TabStop = true;
            BackColor = Theme.Bg;
            CityMap.Use(Updates.MapSeed());
            layout = FloorPlan.Build(office);
            NewSwings();
            NewUpperSwings();
            anim.Interval = 66;                     // about 15 pictures a second
            anim.Tick += OnTick;
        }

        /// <summary>Makes another map of the city outside (the old one is forgotten, the traffic and the people start again).</summary>
        public void NewMap(int seed)
        {
            CityMap.Use(seed);
            WorldArt.NewMap();
            if (crowd != null) crowd.EndOutings();                 // the streets they were on are no more
            flow = null;
            Invalidate();
        }

        /// <summary>Puts the city back as the rules made it: the file with the changes is kept aside, the map is made again.</summary>
        public void ResetMapEdits()
        {
            EndCityEdit(false);
            int seed = Updates.MapSeed();
            MapStore.MoveAside(seed);
            CityMap.Use(seed);
            CityMap.Reload();
            MapGenerator.Reset();
            WorldArt.NewMap();
            if (crowd != null) crowd.EndOutings();                 // the streets they were on are no more
            flow = null;
            Invalidate();
        }

        void NewUpperSwings()
        {
            upperSwings = new Swing[upper.Doors.Count];
            for (int i = 0; i < upperSwings.Length; i++) upperSwings[i] = new Swing();
        }

        void NewSwings()
        {
            swings = new Swing[layout.Doors.Count];
            for (int i = 0; i < swings.Length; i++) swings[i] = new Swing();
        }

        /// <summary>Stops the clock at the given time (for tests and screenshots). The picture then no longer moves by itself.</summary>
        public void Freeze(DateTime when, long ms)
        {
            frozen = true;
            clockNow = when;
            clockMs = ms;
            lastMs = ms;
            anim.Enabled = false;
        }

        public void SetDoor(int index, double progress) { swings[index].Progress = progress; }
        public void Use(string key) { active.Activate(key, clockMs, FloorAnim.Duration(key)); }
        /// <summary>Sets the toilet lights at once (0 off, 1 on); for tests and screenshots.</summary>
        public void SetToiletLight(double on) { toiletFade = on; }
        public int DoorCount { get { return swings.Length; } }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            anim.Enabled = Visible && !frozen;     // nothing runs while the classic view is shown
        }

        long lastDragDraw;

        void OnTick(object sender, EventArgs e)
        {
            if (frozen || !Visible || !IsHandleCreated) return;
            Form owner = FindForm();
            if (owner != null && owner.WindowState == FormWindowState.Minimized) return;
            Advance();
            if (level != 2 && !editing) GetCityReady();
            Compose();
            Invalidate();
        }

        /// <summary>While the office is shown the city outside is made ready in the time that is left (a few milliseconds a picture).</summary>
        void GetCityReady()
        {
            AnimFrame f = Frame();
            WorldArt.GetReady(clockNow.TimeOfDay.TotalHours, f.Level, f.Warmth, 5);
        }

        void Advance()
        {
            if (!frozen) { clockNow = DateTime.Now; clockMs = watch.ElapsedMilliseconds; }
            double seconds = Math.Min(0.25, (clockMs - lastMs) / 1000.0);
            lastMs = clockMs;
            Tick(seconds);
        }

        /// <summary>Moves the doors, the toilet light and the workers forward.</summary>
        void Tick(double seconds)
        {
            StepCrowd(seconds);
            StepCity(seconds);
            StepFollow(seconds);
            StepRoom(seconds);
            StepPrayer();
            StepFade(seconds);
            for (int lv = 0; lv < 2; lv++)
            {
                bool want = (crowd != null && crowd.LiftOpen(lv)) || (liftHover && level == lv);
                double aim = want ? 1.0 : 0.0, step = seconds / 0.45;
                liftProgress[lv] = aim > liftProgress[lv] ? Math.Min(aim, liftProgress[lv] + step) : Math.Max(aim, liftProgress[lv] - step);
            }
            for (int i = 0; i < swings.Length; i++) swings[i].Step(NearDoor(i), seconds);
            for (int i = 0; i < upperSwings.Length; i++) upperSwings[i].Step(NearUpperDoor(i), seconds);
            double target = ToiletOccupied() ? 1.0 : 0.0;
            if (target > toiletFade) toiletFade = Math.Min(target, toiletFade + 6.0 * seconds);      // on quickly, off slowly
            else toiletFade = Math.Max(target, toiletFade - 3.0 * seconds);
        }

        /// <summary>The traffic of the city goes on all the time; the garbage truck in the lane in front of our office is an obstacle for it.</summary>
        void StepCity(double seconds)
        {
            if (cedit != null) return;                            // nothing moves while the city is edited
            if (flow == null) flow = new CityFlow(20260, 0);
            flow.WarmUp(60);                                      // the first minutes of life, a little in every picture (about 4 seconds) instead of all at once
            double age;
            bool truck = GarbageTruck.Slot(clockNow.TimeOfDay.TotalHours, out age) >= 0;
            TruckPose tp = truck ? GarbageTruck.At(age) : null;
            flow.TruckOn = tp != null && tp.Active;
            if (flow.TruckOn) { flow.TruckS0 = tp.X; flow.TruckS1 = tp.X + WorldScene.TruckLength; }
            flow.Advance(seconds);
        }

        /// <summary>Lets time pass on the frozen clock, with the workers walking about (for tests and screenshots).</summary>
        public void Simulate(double seconds)
        {
            for (double t = 0; t < seconds; t += 0.05)
            {
                clockMs += 50;
                lastMs = clockMs;
                Tick(0.05);
            }
        }

        public IList<Npc> Workers { get { return crowd == null ? new List<Npc>() : (IList<Npc>)crowd.Npcs; } }

        Dictionary<string, Presence> PresenceMap()
        {
            Dictionary<string, Presence> map = new Dictionary<string, Presence>(StringComparer.OrdinalIgnoreCase);
            foreach (Account a in accounts)
            {
                Presence pr;
                if (!presence.TryGetValue(a.Name, out pr)) pr = StateOf(a) == CardState.Running ? Presence.Idle : Presence.Away;
                map[a.Name] = pr;
            }
            return map;
        }

        void StepCrowd(double seconds)
        {
            if (editing || !presenceKnown) return;
            if (crowd == null)
            {
                crowd = new Crowd(layout, upper, 20260);
                crowd.WaitingOf = Waiting;
                crowd.HomeLoad = delegate(string account) { string id; return Updates.LoadSettings().Homes.TryGetValue(account, out id) ? id : null; };
                crowd.HomeSave = delegate(string account, string id) { AppSettings st = Updates.LoadSettings(); st.Homes[account] = id; Updates.SaveSettings(st); };
                crowd.MayCross = delegate(int carAxis, double need) { return flow == null || CityFlow.CrossAllowed(flow.Time, carAxis, need); };       // the workers who go out wait for the lights of the city
            }
            crowd.Now = clockNow;
            Dictionary<string, int> deskOf = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < office.Desks.Count; i++) if (office.Desks[i].Account != null) deskOf[office.Desks[i].Account] = i;
            // what the workers are working on, so that those on the same work can meet
            crowd.Projects.Clear();
            crowd.Helpers.Clear();
            foreach (KeyValuePair<string, List<ChatState>> kv in chats)
            {
                int helpers = 0;
                foreach (ChatState c in kv.Value) helpers += c.Subs.Count;
                if (helpers > 0) crowd.Helpers[kv.Key] = helpers;
                if (kv.Value.Count > 0 && !string.IsNullOrEmpty(kv.Value[0].Cwd)) crowd.Projects[kv.Key] = kv.Value[0].Cwd.Trim().TrimEnd('\\', '/').ToLowerInvariant();
            }
            crowd.Update(seconds, PresenceMap(), deskOf, delegate(string key) { active.Activate(key, clockMs, FloorAnim.Duration(key)); });
        }

        /// <summary>The middle of a door and how close somebody must come to open it, in picture pixels.</summary>
        void DoorCenter(Door d, out double cx, out double cy, out double reach)
        {
            reach = 26;
            if (d.Kind == DoorKind.Room) { cx = FloorArt.X(d.X) + d.Len * 8; cy = FloorArt.Y(d.Y) + 8; reach = 24; }
            else if (d.Kind == DoorKind.Main) { cx = FloorArt.X(d.X) + d.Len * 8; cy = FloorArt.Y(d.Y) + 8; }
            else if (d.Kind == DoorKind.Opening) { cx = FloorArt.X(d.X); cy = FloorArt.Y(d.Y) + d.Len * 8; }
            else { cx = FloorArt.X(d.X) + 8; cy = FloorArt.Y(d.Y - 2) + 25; reach = 18; }
        }

        /// <summary>A door opens when the mouse or a worker comes close to it.</summary>
        bool NearDoor(int i)
        {
            if (editing) return false;
            double cx, cy, reach;
            DoorCenter(layout.Doors[i], out cx, out cy, out reach);
            if (level == 0 && rot == 0 && mouseLogical.HasValue)
            {
                double dx = mouseLogical.Value.X - cx, dy = mouseLogical.Value.Y - cy;
                if (Math.Sqrt(dx * dx + dy * dy) < reach) return true;
            }
            return crowd != null && (crowd.Near((cx - FloorArt.Ox) / 16.0, (cy - FloorArt.Oy) / 16.0, reach / 16.0) || crowd.RobotNear((cx - FloorArt.Ox) / 16.0, (cy - FloorArt.Oy) / 16.0, reach / 16.0) || crowd.PetNear((cx - FloorArt.Ox) / 16.0, (cy - FloorArt.Oy) / 16.0, reach / 16.0));
        }

        /// <summary>A door of the floor above opens when the mouse or a worker comes close to it.</summary>
        bool NearUpperDoor(int i)
        {
            if (i >= upper.Doors.Count) return false;
            double cx, cy, reach;
            DoorCenter(upper.Doors[i], out cx, out cy, out reach);
            if (level == 1 && mouseLogical.HasValue)
            {
                double dx = mouseLogical.Value.X - cx, dy = mouseLogical.Value.Y - cy;
                if (Math.Sqrt(dx * dx + dy * dy) < reach) return true;
            }
            return crowd != null && crowd.Near(1, (cx - FloorArt.Ox) / 16.0, (cy - FloorArt.Oy) / 16.0, reach / 16.0);
        }

        /// <summary>The toilet lights are on while somebody is there: a running tap, an open cabin door, the mouse over it.</summary>
        bool ToiletOccupied()
        {
            if (ToiletInUse) return true;
            for (int i = 0; i < 3; i++) if (active.IsOn("sink:" + i, clockMs)) return true;
            for (int i = 0; i < layout.Doors.Count && i < swings.Length; i++)
                if (layout.Doors[i].Kind == DoorKind.Cabin && swings[i].Progress > 0.3) return true;
            if (crowd != null && !editing && crowd.AnyoneInToilets()) return true;
            if (!editing && rot == 0 && mouseLogical.HasValue)
            {
                Rectangle t = FloorArt.ToiletArea();
                if (t.Contains(mouseLogical.Value)) return true;
            }
            return false;
        }

        AnimFrame Frame() { return Frame(swings, true); }

        AnimFrame Frame(Swing[] doors, bool ground)
        {
            AnimFrame f = new AnimFrame();
            f.Ms = clockMs;
            f.Now = clockNow;
            f.Epoch = (long)(clockNow.ToUniversalTime() - Epoch0).TotalMilliseconds;
            f.Hour = Daylight.Hour(clockNow);
            f.Level = Daylight.Level(f.Hour);
            f.Warmth = Daylight.Warmth(f.Hour);
            f.Doors = doors;
            f.Following = following;
            f.Active = active;
            f.Traffic = Traffic.At(f.Epoch);
            f.Sky = weather != null ? weather.Sky : Sky.Clear;
            if (crowd != null) { f.Serving = crowd.Serving; f.CleanTrays = crowd.CleanTrays; f.DirtyTrays = crowd.DirtyTrays; }
            f.LiftProgress = liftProgress[ground ? 0 : 1];
            if (crowd != null) { f.CoolerEmpty = crowd.JugEmpty; f.CabinBusy = crowd.CabinBusy; }
            if (crowd != null && crowd.Pet != null) { f.CatFood = crowd.Pet.Food; f.CatWater = crowd.Pet.Water; f.CatDirt = crowd.Pet.Dirt; }
            if (ground && crowd != null) { f.Pool = crowd.Pool; f.CuesLeft = 3 - crowd.CuesTaken(); f.ChairPull = delegate(Prop pr) { return crowd.ChairPullAt(pr.X, pr.Y); }; f.CabinBroken = crowd.CabinBroken; }
            return f;
        }

        public OfficeState Office { get { return office; } }
        public bool Editing { get { return editing; } }

        /// <summary>How many times the picture can be enlarged in an area (0 when it does not fit even once).</summary>
        public static int FitScale(Size area) { return FitScale(area, 0); }

        public static int FitScale(Size area, int turns) { return FitScale(area, turns, false); }

        /// <summary>How many times the picture can be enlarged in an area; <paramref name="compact"/>: with only the office shown.</summary>
        public static int FitScale(Size area, int turns, bool compact)
        {
            Rectangle r = ViewGeo.Of(turns).Shown(compact);
            return Math.Min(area.Width / r.Width, area.Height / r.Height);
        }

        /// <summary>True while only the office is shown.</summary>
        public bool Compact { get { return compact; } }

        /// <summary>Shows only the office (the rooms hidden) or the whole building.</summary>
        public void SetCompact(bool on)
        {
            if (compact == on) return;
            compact = on;
            card = null; menu = null; menuHover = -1; hover = -1; hudHover = null;
            if (composite != null) { Compose(); Invalidate(); }
        }

        /// <summary>The part of the picture on the screen.</summary>
        Rectangle ViewRect { get { return geo.Shown(compact); } }

        /// <summary>How many quarter turns clockwise the office is turned (0 to 3).</summary>
        public int Rotation { get { return rot; } }
        /// <summary>The size of the picture as it is now turned.</summary>
        public Size PictureSize { get { return ViewRect.Size; } }

        /// <summary>Turns the office half a turn (the building is shown the usual way up or the other way round; the standing views are gone).</summary>
        public void Turn(int direction) { SetRotation(rot == 0 ? 2 : 0); }

        /// <summary>Turns the office to a view (0 to 3 quarter turns clockwise). Decorating always happens in view 0.</summary>
        public void SetRotation(int turns)
        {
            turns = ViewMap.Norm(turns) & 2;                 // only 0 and 2: a saved 1 or 3 from an earlier version becomes 0 or 2
            if (editing && turns != 0) return;
            if (level != 0 && turns != 0) return;            // the floor above and the street are only shown in the usual view
            if (turns == rot) return;
            rot = turns;
            geo = ViewGeo.Of(turns);
            if (staticLayer != null) { staticLayer.Dispose(); staticLayer = null; }
            if (lights != null) { lights.Dispose(); lights = null; }
            menu = null;
            menuHover = -1;
            card = null;
            hover = -1;
            mouseLogical = null;
            hudHover = null;
            Cursor = Cursors.Default;
            Compose();
            Invalidate();
            if (ViewTurned != null) ViewTurned();
        }

        public void SetOffice(OfficeState st)
        {
            office = st;
            Rebuild();
        }

        public void SetAccounts(List<Account> list, Dictionary<string, CardState> state) { SetAccounts(list, state, new Dictionary<string, Presence>()); }

        /// <summary>
        /// The accounts, their state and what each is doing (busy, idle, away); an account that is open but not listed counts as idle.
        /// <paramref name="doing"/> is null until it is known what is going on: nobody walks in or out before that.
        /// </summary>
        public void SetAccounts(List<Account> list, Dictionary<string, CardState> state, Dictionary<string, Presence> doing)
        {
            accounts = new List<Account>(list);
            states = state;
            presenceKnown = doing != null;
            presence = doing ?? new Dictionary<string, Presence>();
            Compose();
            Invalidate();
        }

        /// <summary>What the chats of each account are doing, and whether the hooks that tell it are on. <paramref name="nowUtc"/> is the time the ages are counted from.</summary>
        public void SetChats(Dictionary<string, List<ChatState>> all, bool trackingOn, DateTime nowUtc)
        {
            chats = new Dictionary<string, List<ChatState>>(all ?? new Dictionary<string, List<ChatState>>(), StringComparer.OrdinalIgnoreCase);
            tracking = trackingOn;
            chatsAt = nowUtc;
            if (card != null) PlaceCard(card.Account, cardAnchor);
            Compose();
            Invalidate();
        }

        List<ChatState> ChatsOf(string account)
        {
            List<ChatState> list;
            return chats.TryGetValue(account, out list) ? list : new List<ChatState>();
        }

        bool Waiting(string account)
        {
            foreach (ChatState c in ChatsOf(account)) if (c.State == ChatStates.Waiting) return true;
            return false;
        }

        string CardOpenText(Account a)
        {
            if (StateOf(a) == CardState.NeedLogin) return Loc.T("Sign in");
            return a.IsClaude ? Loc.T("Open") : Loc.T("Terminal");
        }

        void PlaceCard(string account, Rectangle anchor)
        {
            Account a = accounts.FirstOrDefault(x => x.Name.Equals(account, StringComparison.OrdinalIgnoreCase));
            if (a == null) { card = null; return; }
            cardAnchor = anchor;
            int hover = card != null && card.Account == account ? card.Hover : 0;
            card = AgentCard.Place(a.Name, anchor, geo.W, geo.H, ChatsOf(a.Name), tracking, CardOpenText(a), crowd != null ? crowd.WhereIs(a.Name).Text() : "", Loc.T("Follow"));
            card.Hover = hover;
        }

        /// <summary>Opens the card of the worker of an account (the chats and what each does). For tests and screenshots too.</summary>
        public void OpenCard(string account)
        {
            Npc n = crowd == null ? null : crowd.Find(account);
            if (n == null) return;
            PlaceCard(account, FloorNpc.Hit(n, geo, layout));
            Compose();
            Invalidate();
        }

        public void CloseCard()
        {
            if (card == null) return;
            card = null;
            Cursor = Cursors.Default;
            Compose();
            Invalidate();
        }

        public bool CardOpen { get { return card != null; } }

        /// <summary>The worker under a mouse position (workers of accounts only), the one in front first; null when there is none.</summary>
        Npc WorkerAt(Point m)
        {
            if (editing || crowd == null || level != 0) return null;
            Point l = Logical(m);
            List<Npc> order = new List<Npc>(FloorNpc.InOrder(crowd.Npcs));
            for (int i = order.Count - 1; i >= 0; i--)
            {
                Npc n = order[i];
                if (n.Repairman || n.Helper || n.Level != 0 || crowd.IsHidden(n)) continue;
                if (FloorNpc.Hit(n, geo, layout).Contains(l)) return n;
            }
            return null;
        }

        string WorkerTip(Npc n)
        {
            List<ChatState> list = ChatsOf(n.Account);
            if (list.Count > 0) return n.Account + "  ·  " + Core.ChatStatus(list[0]) + (list.Count > 1 ? "  ·  " + Loc.T("{0} chats", list.Count) : "");
            return n.Account + "  ·  " + (n.Presence == Presence.Busy ? Loc.T("Busy") : Loc.T("Ready"));
        }

        void ClickCard(Point at)
        {
            int b = card.ButtonAt(at);
            if (b == 0) return;
            string name = card.Account;
            Account a = accounts.FirstOrDefault(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            CloseCard();
            if (b == 3) { Follow(name); return; }
            if (b == 1 && a != null && Act != null) Act(a, StateOf(a) == CardState.NeedLogin ? "login" : "open");
        }

        /// <summary>The finished picture at its own size (for tests and screenshots).</summary>
        public Bitmap Picture()
        {
            Compose();
            return (Bitmap)composite.Clone();
        }
    }
}
