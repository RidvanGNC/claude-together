// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace ClaudeTogether
{
    // The floor control: the insides of the buildings of the city (the view of level 3).
    partial class FloorView : Control
    {
        InteriorKind roomKind;
        int roomFrom = 2;                                                         // where one came into the building from: the street (2) or a map of the new places (4)
        int roomVariant;                                                          // which building of the kind
        InteriorLife room;                                                        // the room being shown (level 3)
        readonly Dictionary<string, InteriorLife> rooms = new Dictionary<string, InteriorLife>();
        MallBuilding mall;                                                        // the four floors of the mall live together
        HospitalBuilding hospital;                                                // so do the three floors of the hospital
        StationBuilding station;                                                  // and the hall and platforms of the railway station
        bool doorWanted;                                                          // the mouse is on the way out of the room
        double doorOpened;                                                        // how far that door has slid open for it, 0 to 1
        WallThing portalWanted, portalHeld;                                       // the door into another room the mouse is on, and the one that is open for it
        double portalOpened;

        /// <summary>True while the inside of a building is shown.</summary>
        public bool Indoors { get { return level == 3; } }

        /// <summary>The life of a building's inside: made the first time it is looked at (with some minutes already lived), and kept.</summary>
        InteriorLife RoomOf(InteriorKind kind, int variant)
        {
            // the changing rooms belong to the sports hall and live with it
            if (kind == InteriorKind.Changing) return ((GymLife)RoomOf(InteriorKind.Gym, 0)).Rooms[variant == 1 ? 1 : 0];
            InteriorLife life;
            string key = kind.ToString() + ":" + variant;
            if (rooms.TryGetValue(key, out life)) return life;
            if (kind == InteriorKind.Mall)
            {
                if (mall == null)
                {
                    mall = new MallBuilding(20268);
                    mall.Floors[0].WarmUp(150, clockNow.TimeOfDay.TotalHours - 150.0 / 3600);
                }
                return mall.Floors[Math.Max(0, Math.Min(MallInterior.Floors - 1, variant))];
            }
            if (kind == InteriorKind.Hospital)
            {
                if (hospital == null)
                {
                    hospital = new HospitalBuilding(20340);
                    for (double t = 0; t < 150; t += 0.5) hospital.Step(0.5, clockNow.TimeOfDay.TotalHours - 150.0 / 3600 + t / 3600.0);
                }
                return hospital.Floors[Math.Max(0, Math.Min(HospitalPlan.Floors - 1, variant))];
            }
            if (kind == InteriorKind.Station)
            {
                if (station == null)
                {
                    station = new StationBuilding(20410);
                    for (double t = 0; t < 150; t += 0.25) station.Step(0.25, clockNow.TimeOfDay.TotalHours - 150.0 / 3600 + t / 3600.0);
                }
                return station.Floors[Math.Max(0, Math.Min(StationInterior.Floors - 1, variant))];
            }
            if (kind == InteriorKind.Market) life = new MarketLife(variant, 20261 + variant % 100000);
            else if (kind == InteriorKind.Library) life = new LibraryLife(20262);
            else if (kind == InteriorKind.Mosque) life = new MosqueLife(20263);
            else if (kind == InteriorKind.Police) life = new PoliceLife(20264);
            else if (kind == InteriorKind.Gym) life = new GymLife(20265);
            else if (kind == InteriorKind.Lobby) life = new LobbyLife(20266);
            else if (kind == InteriorKind.Gates) life = new GatesLife(20267);
            else if (kind == InteriorKind.Home) life = new HomeLife(variant, 20300 + variant);
            else if (kind == InteriorKind.Entrance) life = new EntranceLife(variant, 20290 + variant);
            else if (kind == InteriorKind.Garage) life = new GarageLife(variant, 20310 + variant);
            else if (kind == InteriorKind.Church) life = new ChurchLife(20320);
            else if (kind == InteriorKind.Museum) life = new MuseumLife(20330);
            else if (kind == InteriorKind.School) life = new SchoolLife(20350);
            else if (kind == InteriorKind.Barber) life = new BarberLife(20360);
            else if (kind == InteriorKind.Gallery) life = new GalleryLife(20370);
            else if (kind == InteriorKind.Restaurant) life = new RestaurantLife(variant, 20380 + variant);
            else if (kind == InteriorKind.DriveThru) life = new DriveLife(20390);
            else if (kind == InteriorKind.FuelShop) life = new FuelLife(variant, 20400 + variant);
            else if (kind == InteriorKind.CoachHall) life = new CoachHallLife(20420);
            else if (kind == InteriorKind.Pier) life = new PierLife(20430);
            else if (kind == InteriorKind.ZooHouse) life = new ZooHouseLife(variant, 20440 + variant);
            else life = new BankLife(20260);
            TellPrayerTimes(life);
            life.WarmUp(90, clockNow.TimeOfDay.TotalHours - 90.0 / 3600);          // the minute and a half before now, so it ends at the present
            rooms[key] = life;
            return life;
        }

        // the mosque knows the prayer times of the day when the optional online feature gives them (never otherwise)
        void TellPrayerTimes(InteriorLife life)
        {
            SchoolLife school = life as SchoolLife;
            if (school != null) school.Closed = SchoolLife.ShutOn(clockNow);
            MosqueLife mosque = life as MosqueLife;
            if (mosque == null) return;
            double[] hours = null;
            if (prayerDay != null && prayerDay.Date == clockNow.Date)
            {
                hours = new double[prayerDay.Times.Length];
                for (int k = 0; k < hours.Length; k++) hours[k] = prayerDay.Times[k].TimeOfDay.TotalHours;
            }
            mosque.Times = hours;
            mosque.Friday = clockNow.DayOfWeek == DayOfWeek.Friday;
        }

        // "market:1234": the kind of the building and which one it is
        void ChooseRoom(string which)
        {
            string[] parts = which.Split(':');
            roomKind = (InteriorKind)Enum.Parse(typeof(InteriorKind), parts[0], true);
            roomVariant = 0;
            doorWanted = false; doorOpened = 0;
            portalWanted = portalHeld = null; portalOpened = 0;
            if (parts.Length > 1) int.TryParse(parts[1], out roomVariant);
        }

        /// <summary>Goes into a building from the street: the picture goes dark and comes back inside.</summary>
        public void EnterRoom(string which)
        {
            UserNav();
            if (fadePhase != 0 || (level != 2 && level != 3 && level != 4) || cedit != null) return;      // from the street or a map, or through a door from another room
            if (level != 3) roomFrom = level;
            ChooseRoom(which);
            fadeTarget = 3;
            fadePhase = 1;
            fadeT = 0;
        }

        /// <summary>Goes back out into the street, where one came from.</summary>
        public void LeaveRoom()
        {
            UserNav();
            if (fadePhase != 0 || level != 3) return;
            fadeTarget = roomFrom;
            fadePhase = 1;
            fadeT = 0;
        }

        /// <summary>Shows the inside of a building at once (for tests and screenshots): "bank", or "market:" and the number of the shop.</summary>
        public void ShowRoom(string which)
        {
            ChooseRoom(which);
            if (level != 2) SetFloor(2);
            SetFloor(3);
        }

        void StepRoom(double seconds)
        {
            if (level != 3 || room == null) return;
            double step = seconds / 0.3;
            doorOpened = doorWanted ? Math.Min(1, doorOpened + step) : Math.Max(0, doorOpened - step);
            if (portalWanted != null && portalWanted != portalHeld) { portalHeld = portalWanted; portalOpened = 0; }
            portalOpened = portalWanted != null ? Math.Min(1, portalOpened + step) : Math.Max(0, portalOpened - step);
            double hour = clockNow.TimeOfDay.TotalHours;
            TellPrayerTimes(room);
            SyncVisitors();
            for (double left = seconds; left > 0.001; left -= 0.1) room.Step(Math.Min(0.1, left), hour);
        }

        // the visitors from the office in a building, with how each looks in the city (a saved character of the account's name, or its office colours)
        List<RoomGuest> Visitors(InteriorKind kind, int variant)
        {
            List<RoomGuest> list = crowd.GuestsAt(kind, variant);
            foreach (RoomGuest g in list) g.Woman = Casting.Worker(g.Name, g.Style).Body == BodyKind.Woman;
            return list;
        }

        // the workers of the office who are in the building shown (the mall lets them in on the ground floor)
        void SyncVisitors()
        {
            if (room == null || crowd == null) return;
            if (room is MallFloor) mall.Floors[0].SyncGuests(Visitors(InteriorKind.Mall, 0));
            else if (room is HospitalFloor) hospital.Floors[0].SyncGuests(Visitors(InteriorKind.Hospital, 0));
            else if (room is StationFloor) station.Floors[0].SyncGuests(Visitors(InteriorKind.Station, 0));
            else room.SyncGuests(Visitors(roomKind, roomVariant));
        }

        void ComposeRoom()
        {
            SyncVisitors();
            Bitmap bmp = new Bitmap(geo.W, geo.H, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Px p = new Px(g))
            {
                AnimFrame f = Frame(swings, true);
                f.Hour = clockNow.TimeOfDay.TotalHours;
                f.RoomDoor = doorOpened;
                f.PortalHover = portalHeld; f.PortalOpen = portalOpened;
                WorldArt.DrawRoom(p, f, room);
                DrawFloorButtons(p);
                DrawFade(p);
                List<HudButton> buttons = HudButtons();
                FloorHud.Draw(p, hud, buttons, hudHover, clockMs, geo, compact);
                FloorHud.DrawButtons(p, buttons, hudHover);
                if (menu != null) DrawMenu(p);
            }
            if (composite != null) composite.Dispose();
            composite = bmp;
        }

        // ---------- the mouse inside ----------

        // a click (not a drag) on a door goes through it
        void RoomClick(Point at)
        {
            if (room == null || fadePhase != 0) return;
            int floor = FloorButtonAt(at);
            if (floor >= 0) { if (floor != roomVariant) EnterRoom((room is HospitalFloor ? "hospital:" : room is StationFloor ? "station:" : "mall:") + floor); return; }
            RoomPortal portal = WorldArt.RoomPortalAt(room.Room, at);
            if (portal != null) { GoThrough(portal); return; }
            if (WorldArt.RoomDoorAt(room.Room, at)) GoThrough(WayIn(room.Room));     // out by the way in: into the street, or where it leads
        }

        // where the way in of a room leads when it is not the street
        static RoomPortal WayIn(Interior r) { return r.Portals.Find(delegate(RoomPortal p) { return p.Door; }); }

        void GoThrough(RoomPortal portal)
        {
            if (portal == null || portal.Street) LeaveRoom();
            else EnterRoom(portal.To.ToString().ToLowerInvariant() + ":" + portal.Variant);
        }

        // where a door of a room leads
        string PortalName(RoomPortal portal)
        {
            if (portal == null || portal.Street) return roomFrom == 4 ? Loc.T("Back to the map") : Loc.T("Back to the city");
            if (portal.To == InteriorKind.Mall || portal.To == InteriorKind.Hospital) return FloorName(portal.Variant);
            if (portal.To == InteriorKind.Station) return portal.Variant == 0 ? Loc.T("To the station hall") : Loc.T("To the platforms");
            if (portal.To == InteriorKind.Changing) return Loc.T("To the changing room");
            if (portal.To == InteriorKind.Gym) return Loc.T("Back to the hall");
            if (portal.To == InteriorKind.Entrance) return Loc.T("To the entrance");
            if (portal.To == InteriorKind.Home) return Loc.T("To the flat");
            return Loc.T(portal.To == InteriorKind.Gates ? "To the departure gates" : "To the lobby");
        }

        // ---------- the floors of the mall ----------

        static string FloorName(int floor) { return floor == 0 ? Loc.T("Ground floor") : Loc.T("Floor {0}", floor); }

        // four little buttons in the corner of the picture of the mall, the top floor first
        Rectangle FloorButton(int floor)
        {
            Rectangle area = WorldArt.Area.IsEmpty ? FloorArt.Building() : WorldArt.Area;
            return new Rectangle(area.X + 6, area.Bottom - 6 - (floor + 1) * (PixelUi.ButtonH + 3), 18, PixelUi.ButtonH);
        }

        // how many floors the building shown has (0 for a room that is all on one level)
        int FloorsHere() { return room is MallFloor ? MallInterior.Floors : room is HospitalFloor ? HospitalPlan.Floors : room is StationFloor ? StationInterior.Floors : 0; }

        int FloorButtonAt(Point at)
        {
            int n = FloorsHere();
            for (int k = 0; k < n; k++) if (FloorButton(k).Contains(at)) return k;
            return -1;
        }

        void DrawFloorButtons(Px p)
        {
            int n = FloorsHere();
            if (n == 0) return;
            int level = room is MallFloor ? ((MallFloor)room).Level : room is StationFloor ? ((StationFloor)room).Level : ((HospitalFloor)room).Level;
            for (int k = 0; k < n; k++)
            {
                Rectangle b = FloorButton(k);
                bool on = k == level;
                p.R(b.X, b.Y, b.Width, b.Height, 0x14161E);
                p.R(b.X + 1, b.Y + 1, b.Width - 2, b.Height - 2, on ? 0xE0A040 : 0x3A3E52);
                p.R(b.X + 1, b.Y + 1, b.Width - 2, 1, on ? 0xFFD080 : 0x5A6078);
                string label = k == 0 ? Loc.T("GF") : room is StationFloor ? "-1" : k.ToString();          // the platforms are below the hall
                PixelUi.Text(p, label, b.X + (b.Width - PixelFont.Width(label)) / 2, b.Y + (b.Height - PixelUi.TextH) / 2, on ? 0x1B1B22 : 0xE8ECF4);
            }
        }

        void RoomMove(MouseEventArgs e)
        {
            if (panning && e.Button == MouseButtons.Left)
            {
                if (!panMoved && (Math.Abs(mouseLogical.Value.X - panStart.X) > 3 || Math.Abs(mouseLogical.Value.Y - panStart.Y) > 3)) { panMoved = true; UserNav(); }
                if (panMoved)
                {
                    WorldArt.DragRoom(room.Room, mouseLogical.Value.X - panLast.X, mouseLogical.Value.Y - panLast.Y);
                    Cursor = Cursors.SizeAll;
                    if (watch.ElapsedMilliseconds - lastDragDraw >= 16) { lastDragDraw = watch.ElapsedMilliseconds; Compose(); Invalidate(); }
                }
                panLast = mouseLogical.Value;
                return;
            }
            int floor = fadePhase == 0 && menu == null ? FloorButtonAt(mouseLogical.Value) : -1;
            RoomPortal portal = floor < 0 && fadePhase == 0 && menu == null && room != null ? WorldArt.RoomPortalAt(room.Room, mouseLogical.Value) : null;
            portalWanted = portal != null ? portal.Wall : null;
            doorWanted = floor < 0 && portal == null && fadePhase == 0 && menu == null && room != null && WorldArt.RoomDoorAt(room.Room, mouseLogical.Value);
            Cursor = portal != null || floor >= 0 || doorWanted ? Cursors.Hand : Cursors.Default;
            string guest = floor < 0 && portal == null && !doorWanted && fadePhase == 0 && menu == null && room != null ? WorldArt.RoomGuestAt(room, mouseLogical.Value) : null;
            string st = guest != null ? guest : doorWanted ? PortalName(WayIn(room.Room)) : floor >= 0 ? (room is StationFloor ? (floor == 0 ? Loc.T("Station hall") : Loc.T("Platforms")) : FloorName(floor)) : (portal == null ? "" : PortalName(portal));
            if (st != tipText) { tipText = st; tip.SetToolTip(this, st); }
        }
    }
}
