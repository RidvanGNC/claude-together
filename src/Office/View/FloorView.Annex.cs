// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace ClaudeTogether
{
    // The floor control: the map of new places, a map of its own beside the city (level 4). It is opened from the header in the street.
    partial class FloorView : Control
    {
        /// <summary>True while the map of new places is shown.</summary>
        public bool AtNewPlaces { get { return level == 4; } }

        string pendingSheet;                       // the map the picture is going dark for

        /// <summary>Goes from the street to the maps of new places: with one map straight there, with more the list of them opens.</summary>
        public void EnterNewPlaces()
        {
            if (fadePhase != 0 || level != 2 || cedit != null) return;
            if (AnnexSheets.All.Count > 1) { ShowMapMenu(); return; }
            EnterSheet(AnnexSheets.All[0].Id);
        }

        /// <summary>Goes to a map of the new places, from the street or from another map: the picture goes dark and comes back there.</summary>
        public void EnterSheet(string id)
        {
            UserNav();
            if (fadePhase != 0 || (level != 2 && level != 4) || cedit != null) return;
            if (level == 4 && id == WorldArt.AnnexNow.Id) return;
            pendingSheet = id;
            fadeTarget = 4;
            fadePhase = 1;
            fadeT = 0;
            CloseCardQuietly();
        }

        /// <summary>The list of the maps as a pixel menu: the one shown is ticked.</summary>
        void ShowMapMenu()
        {
            List<MenuEntry> list = new List<MenuEntry>();
            list.Add(MenuEntry.Head(Loc.T("Maps")));
            foreach (AnnexSheet s in AnnexSheets.All)
            {
                string id = s.Id;
                list.Add(MenuEntry.Toggle(Loc.T(s.Title), level == 4 && WorldArt.AnnexNow.Id == id, delegate { EnterSheet(id); }));
            }
            ShowMenu(list);
        }

        /// <summary>Goes back into the city, where one came from.</summary>
        public void LeaveNewPlaces()
        {
            UserNav();
            if (fadePhase != 0 || level != 4) return;
            fadeTarget = 2;
            fadePhase = 1;
            fadeT = 0;
            CloseCardQuietly();
        }

        /// <summary>Shows the map of new places at once (for tests and screenshots).</summary>
        public void ShowNewPlaces() { ShowSheet(AnnexSheets.All[0].Id); }

        /// <summary>Shows one map of the new places at once (for tests and screenshots).</summary>
        public void ShowSheet(string id)
        {
            if (level != 2 && level != 4) SetFloor(2);
            pendingSheet = id;
            SetFloor(4);
            pendingSheet = null;
        }

        void ComposeAnnex()
        {
            Bitmap bmp = new Bitmap(geo.W, geo.H, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Px p = new Px(g))
            {
                AnimFrame f = Frame(swings, true);
                f.Hour = clockNow.TimeOfDay.TotalHours;
                f.Hover = worldHover;
                WorldArt.DrawAnnex(p, f);
                DrawFade(p);
                List<HudButton> buttons = HudButtons();
                FloorHud.Draw(p, hud, buttons, hudHover, clockMs, geo, compact);
                FloorHud.DrawButtons(p, buttons, hudHover);
                if (menu != null) DrawMenu(p);
            }
            if (composite != null) composite.Dispose();
            composite = bmp;
        }

        // the sign of a place under a point of the picture, as the name its bubble is highlighted by
        static string SignAt(Point at)
        {
            string enter = WorldArt.AnnexEnterAt(at);
            if (enter != null) return "annexin:" + enter;
            int place = WorldArt.AnnexSignAt(at);
            return place < 0 ? null : "annex:" + place;
        }

        void AnnexMove(MouseEventArgs e)
        {
            Point at = mouseLogical.Value;
            if (panning && e.Button == MouseButtons.Left)
            {
                if (!panMoved && (Math.Abs(at.X - panStart.X) > 3 || Math.Abs(at.Y - panStart.Y) > 3)) { panMoved = true; UserNav(); }
                if (panMoved)
                {
                    WorldArt.DragAnnex(at.X - panLast.X, at.Y - panLast.Y);
                    Cursor = Cursors.SizeAll;
                    if (watch.ElapsedMilliseconds - lastDragDraw >= 16)
                    {
                        lastDragDraw = watch.ElapsedMilliseconds;
                        Compose();
                        Invalidate();
                    }
                }
                panLast = at;
                return;
            }
            string hot = fadePhase == 0 && menu == null ? SignAt(at) : null;
            if (hot != worldHover) { worldHover = hot; Compose(); Invalidate(); }
            Cursor = hot != null ? Cursors.Hand : Cursors.Default;
            string text = hot != null ? (hot.StartsWith("annexin:") ? Loc.T("Go inside") : Loc.T("Look closer")) : "";
            if (text != tipText) { tipText = text; tip.SetToolTip(this, text); }
        }

        void AnnexClick(Point at)
        {
            if (fadePhase != 0) return;
            string enter = WorldArt.AnnexEnterAt(at);
            if (enter != null) { EnterRoom(enter); return; }
            int place = WorldArt.AnnexSignAt(at);
            if (place < 0) return;
            WorldArt.ShowAnnexPlace(place);
            Compose();
            Invalidate();
        }

        void AnnexWheel(int delta, Point at)
        {
            WorldArt.ZoomAnnex(delta > 0 ? 1 : -1, at);
            mouseLogical = at;
            Compose();
            worldHover = SignAt(at);
            Invalidate();
        }
    }
}
