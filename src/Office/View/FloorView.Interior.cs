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
        int roomVariant;                                                          // which building of the kind
        InteriorLife room;                                                        // the room being shown (level 3)
        readonly Dictionary<string, InteriorLife> rooms = new Dictionary<string, InteriorLife>();

        /// <summary>True while the inside of a building is shown.</summary>
        public bool Indoors { get { return level == 3; } }

        /// <summary>The life of a building's inside: made the first time it is looked at (with some minutes already lived), and kept.</summary>
        InteriorLife RoomOf(InteriorKind kind, int variant)
        {
            InteriorLife life;
            string key = kind.ToString() + ":" + variant;
            if (rooms.TryGetValue(key, out life)) return life;
            if (kind == InteriorKind.Market) life = new MarketLife(variant, 20261 + variant % 100000);
            else if (kind == InteriorKind.Library) life = new LibraryLife(20262);
            else if (kind == InteriorKind.Mosque) life = new MosqueLife(20263);
            else if (kind == InteriorKind.Police) life = new PoliceLife(20264);
            else if (kind == InteriorKind.Gym) life = new GymLife(20265);
            else if (kind == InteriorKind.Lobby) life = new LobbyLife(20266);
            else if (kind == InteriorKind.Gates) life = new GatesLife(20267);
            else life = new BankLife(20260);
            TellPrayerTimes(life);
            life.WarmUp(90, clockNow.TimeOfDay.TotalHours - 90.0 / 3600);          // the minute and a half before now, so it ends at the present
            rooms[key] = life;
            return life;
        }

        // the mosque knows the prayer times of the day when the optional online feature gives them (never otherwise)
        void TellPrayerTimes(InteriorLife life)
        {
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
            if (parts.Length > 1) int.TryParse(parts[1], out roomVariant);
        }

        /// <summary>Goes into a building from the street: the picture goes dark and comes back inside.</summary>
        public void EnterRoom(string which)
        {
            if (fadePhase != 0 || (level != 2 && level != 3) || cedit != null) return;      // from the street, or through a door from another room
            ChooseRoom(which);
            fadeTarget = 3;
            fadePhase = 1;
            fadeT = 0;
        }

        /// <summary>Goes back out into the street, where one came from.</summary>
        public void LeaveRoom()
        {
            if (fadePhase != 0 || level != 3) return;
            fadeTarget = 2;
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
            double hour = clockNow.TimeOfDay.TotalHours;
            TellPrayerTimes(room);
            for (double left = seconds; left > 0.001; left -= 0.1) room.Step(Math.Min(0.1, left), hour);
        }

        void ComposeRoom()
        {
            Bitmap bmp = new Bitmap(geo.W, geo.H, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Px p = new Px(g))
            {
                AnimFrame f = Frame(swings, true);
                f.Hour = clockNow.TimeOfDay.TotalHours;
                WorldArt.DrawRoom(p, f, room);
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
            RoomPortal portal = WorldArt.RoomPortalAt(room.Room, at);
            if (portal != null) EnterRoom(portal.To.ToString().ToLowerInvariant());
        }

        void RoomMove(MouseEventArgs e)
        {
            if (panning && e.Button == MouseButtons.Left)
            {
                if (!panMoved && (Math.Abs(mouseLogical.Value.X - panStart.X) > 3 || Math.Abs(mouseLogical.Value.Y - panStart.Y) > 3)) panMoved = true;
                if (panMoved)
                {
                    WorldArt.DragRoom(room.Room, mouseLogical.Value.X - panLast.X, mouseLogical.Value.Y - panLast.Y);
                    Cursor = Cursors.SizeAll;
                    if (watch.ElapsedMilliseconds - lastDragDraw >= 16) { lastDragDraw = watch.ElapsedMilliseconds; Compose(); Invalidate(); }
                }
                panLast = mouseLogical.Value;
                return;
            }
            RoomPortal portal = fadePhase == 0 && menu == null && room != null ? WorldArt.RoomPortalAt(room.Room, mouseLogical.Value) : null;
            Cursor = portal != null ? Cursors.Hand : Cursors.Default;
            string st = portal == null ? "" : Loc.T(portal.To == InteriorKind.Gates ? "To the departure gates" : "To the lobby");
            if (st != tipText) { tipText = st; tip.SetToolTip(this, st); }
        }
    }
}
