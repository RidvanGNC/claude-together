// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace ClaudeTogether
{
    /// <summary>
    /// The panel of the decorating mode, in pixel art like the rest of the floor: it is drawn into the picture over the building and reacts to
    /// the mouse in picture pixels. The floor view asks it where the mouse is and what was clicked. The whole ground floor can be decorated,
    /// so the panel can be moved (drag its title), folded to a small strip (the button in its corner, or the Tab key), and folds by itself
    /// while something is being placed or moved, so nothing is hidden behind it.
    /// </summary>
    sealed class FloorPanel : IDisposable
    {
        sealed class Area
        {
            public Rectangle R;
            public string Kind;       // tab, room, floor, wall, thing, fold, remove, reset, done, title
            public int Index;
            public string Name;       // what the mouse shows when it is over it
        }

        readonly FloorView owner;
        readonly List<Bitmap> floors = new List<Bitmap>(), walls = new List<Bitmap>(), things = new List<Bitmap>();
        string hover = "";            // "kind:index" of the area under the mouse
        string message = "";
        string tab = "furniture";     // furniture, games, wall or style
        bool folded;                  // folded by the player
        Point pos = new Point(int.MinValue, FloorArt.Oy - 2);
        bool moving;
        Point grab;

        const int Inner = 200, Width = Inner + 16, StripWidth = 176, Cell = 26, PerRow = 7;
        static readonly string[] Tabs = { "furniture", "games", "wall", "style" };
        static readonly string[] TabNames = { "Furniture", "Games", "Wall", "Style" };

        /// <summary>Folded to a strip: by the player, or while something is being placed or moved.</summary>
        bool Strip { get { return folded || owner.Placing != null || owner.Dragging; } }

        int PanelWidth { get { return Strip ? StripWidth : Width; } }

        /// <summary>Folded by the player and nothing to say: only the title row shows.</summary>
        bool Quiet { get { return folded && message.Length == 0 && owner.Placing == null && !owner.Dragging; } }

        Point Pos
        {
            get
            {
                int x = pos.X == int.MinValue ? FloorArt.W - Width - 4 : pos.X;
                int h = Height;
                x = Math.Max(0, Math.Min(FloorArt.W - PanelWidth, x));
                int y = Math.Max(0, Math.Min(FloorArt.H - h, pos.Y));
                return new Point(x, y);
            }
        }

        int Height { get { int a, b, bottom; Layout(out a, out b, out bottom, Point.Empty); return bottom; } }

        /// <summary>The frame of the panel: as tall as what is in it.</summary>
        public Rectangle Bounds
        {
            get
            {
                int a, b, bottom;
                Layout(out a, out b, out bottom, Point.Empty);
                Point at = Pos;
                return new Rectangle(at.X, at.Y, PanelWidth, bottom);
            }
        }

        public FloorPanel(FloorView view)
        {
            owner = view;
            foreach (string f in OfficeStyles.Floors) floors.Add(FloorArt.FloorSwatch(f));
            foreach (string w in OfficeStyles.Wallpapers) walls.Add(FloorArt.WallSwatch(w));
            foreach (DecorKind k in Decorating.Catalog) things.Add(Thumb(FloorArt.Icon(k)));
        }

        /// <summary>A thing's picture made small enough for its cell (smoothed, since it is only a preview).</summary>
        static Bitmap Thumb(Bitmap big)
        {
            double scale = Math.Min(1.0, Math.Min(24.0 / big.Width, 24.0 / big.Height));
            int w = Math.Max(1, (int)Math.Round(big.Width * scale)), h = Math.Max(1, (int)Math.Round(big.Height * scale));
            Bitmap small = new Bitmap(24, 24, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(small))
            {
                g.InterpolationMode = scale < 1.0 ? InterpolationMode.HighQualityBicubic : InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.DrawImage(big, new Rectangle((24 - w) / 2, (24 - h) / 2, w, h), 0, 0, big.Width, big.Height, GraphicsUnit.Pixel);
            }
            big.Dispose();
            return small;
        }

        public bool Contains(Point logical) { return Bounds.Contains(logical); }

        string Hint()
        {
            switch (tab)
            {
                case "style": return Loc.T("Choose a room, then its floor and its wallpaper. Clicking a room in the picture chooses it too.");
                default: return Loc.T("Pick something to add it. Drag things to move them, right-click removes, R turns. Stripes stay empty.");
            }
        }

        // ---------- where everything is ----------

        /// <summary>Lays the panel out from its top left corner (when <paramref name="origin"/> is empty: from (0, 0), only the size matters).</summary>
        List<Area> Layout(out int selectedY, out int messageY, out int bottom, Point origin)
        {
            List<Area> areas = new List<Area>();
            int ox = origin.IsEmpty ? 0 : origin.X, oy = origin.IsEmpty ? 0 : origin.Y;
            int x0 = ox + 8, y = oy + 8;
            string done = Loc.T("Done");
            int dw = PixelUi.ButtonWidth(done, false);
            int w = PanelWidth - 16;
            if (Strip)
            {
                // the title, the fold button and Done in one row; the thing in hand under it
                areas.Add(new Area { R = new Rectangle(x0, y, w - dw - 18, 13), Kind = "title", Name = "" });
                areas.Add(new Area { R = new Rectangle(x0 + w - dw - 14, y, 13, 13), Kind = "fold", Name = folded ? Loc.T("Show the panel") : Loc.T("Fold the panel") });
                areas.Add(new Area { R = new Rectangle(x0 + w - dw, y, dw, 13), Kind = "done", Name = "" });
                y += 15;
                selectedY = y;
                messageY = y;
                if (!Quiet)
                {
                    y += 9;
                    messageY = y;
                    y += message.Length > 0 ? 16 : 0;
                }
                bottom = y + 4;
                return areas;
            }
            // the title, with the button that folds the panel
            areas.Add(new Area { R = new Rectangle(x0, y, w - 15, 13), Kind = "title", Name = "" });
            areas.Add(new Area { R = new Rectangle(x0 + w - 13, y, 13, 13), Kind = "fold", Name = Loc.T("Fold the panel") });
            y += 14;
            y += PixelUi.Wrap(Hint(), w / 4).Count * 7 + 5;
            int tw = w / Tabs.Length;
            for (int i = 0; i < Tabs.Length; i++)
                areas.Add(new Area { R = new Rectangle(x0 + i * tw, y, tw - 2, 13), Kind = "tab", Index = i, Name = "" });
            y += 13 + 4;
            if (tab == "style")
            {
                int rx = x0;
                for (int i = 0; i < OfficeStyles.Rooms.Length; i++)
                {
                    int bw = PixelUi.ButtonWidth(Loc.T(OfficeStyles.RoomNames[i]), false);
                    areas.Add(new Area { R = new Rectangle(rx, y, bw, 13), Kind = "room", Index = i, Name = "" });
                    rx += bw + 3;
                }
                y += 13 + 5 + 8;                                                    // "Floor"
                for (int i = 0; i < floors.Count; i++) areas.Add(new Area { R = new Rectangle(x0 + i * 22, y, 22, 22), Kind = "floor", Index = i, Name = Loc.T(OfficeStyles.FloorNames[i]) });
                y += 22 + 5 + 8;                                                    // "Wallpaper"
                for (int i = 0; i < walls.Count; i++) areas.Add(new Area { R = new Rectangle(x0 + i * 22, y, 22, 16), Kind = "wall", Index = i, Name = Loc.T(OfficeStyles.WallpaperNames[i]) });
                y += 16 + 6;
            }
            else
            {
                int n = 0;
                for (int i = 0; i < Decorating.Catalog.Length; i++)
                {
                    if (Decorating.Catalog[i].Group != tab) continue;
                    areas.Add(new Area { R = new Rectangle(x0 + (n % PerRow) * Cell, y + (n / PerRow) * Cell, Cell, Cell), Kind = "thing", Index = i, Name = Loc.T(Decorating.Catalog[i].Name) });
                    n++;
                }
                y += Math.Max(1, (n + PerRow - 1) / PerRow) * Cell + 6;
            }
            selectedY = y;
            y += 9;
            messageY = y;
            y += 16;
            string remove = Loc.T("Remove"), reset = Loc.T("Reset the building");
            int rw = PixelUi.ButtonWidth(reset, false), mw = PixelUi.ButtonWidth(remove, false);
            int right = x0 + Inner;
            areas.Add(new Area { R = new Rectangle(right - dw, y, dw, PixelUi.ButtonH), Kind = "done", Name = "" });
            right -= dw + 4;
            areas.Add(new Area { R = new Rectangle(right - rw, y, rw, PixelUi.ButtonH), Kind = "reset", Name = "" });
            right -= rw + 4;
            areas.Add(new Area { R = new Rectangle(right - mw, y, mw, PixelUi.ButtonH), Kind = "remove", Name = "" });
            bottom = y + PixelUi.ButtonH + 10;
            return areas;
        }

        List<Area> Areas(out int selectedY, out int messageY, out int bottom)
        {
            return Layout(out selectedY, out messageY, out bottom, Pos);
        }

        Area Find(Point logical)
        {
            int a, b, c;
            foreach (Area ar in Areas(out a, out b, out c)) if (ar.R.Contains(logical)) return ar;
            return null;
        }

        // ---------- the mouse ----------

        /// <summary>The mouse moved over the panel. True when something to redraw changed.</summary>
        public bool Move(Point logical)
        {
            Area a = Find(logical);
            string now = a == null ? "" : a.Kind + ":" + a.Index;
            if (a != null && a.Kind == "remove" && !owner.CanRemoveSelected) now = "";
            if (a != null && a.Kind == "title") now = "";
            if (now == hover) return false;
            hover = now;
            return true;
        }

        public bool Clickable(Point logical)
        {
            Area a = Find(logical);
            return a != null && a.Kind != "title" && !(a.Kind == "remove" && !owner.CanRemoveSelected);
        }

        public void Leave() { hover = ""; }

        /// <summary>True when the title is under the mouse: pressing there picks the panel up.</summary>
        public bool OnTitle(Point logical)
        {
            Area a = Find(logical);
            return a != null && a.Kind == "title";
        }

        public void BeginMove(Point logical)
        {
            moving = true;
            Point at = Pos;
            grab = new Point(logical.X - at.X, logical.Y - at.Y);
        }

        /// <summary>The panel follows the mouse while it is held.</summary>
        public bool MoveTo(Point logical)
        {
            if (!moving) return false;
            pos = new Point(logical.X - grab.X, logical.Y - grab.Y);
            return true;
        }

        public bool Moving { get { return moving; } }
        public void EndMove() { moving = false; }

        /// <summary>The Tab key: folds the panel or opens it again.</summary>
        public void ToggleFold() { folded = !folded; }

        public void Click(Point logical)
        {
            Area a = Find(logical);
            if (a == null) return;
            message = "";
            switch (a.Kind)
            {
                case "tab": tab = Tabs[a.Index]; break;
                case "room": owner.StyleRoom = a.Index; break;
                case "floor": owner.SetFloor(OfficeStyles.Floors[a.Index]); break;
                case "wall": owner.SetWallpaper(OfficeStyles.Wallpapers[a.Index]); break;
                case "thing": owner.StartPlacing(Decorating.Catalog[a.Index]); break;
                case "fold": folded = !folded; break;
                case "remove": if (owner.CanRemoveSelected) owner.RemoveSelected(); break;
                case "reset": owner.AskReset(); break;
                case "done": owner.EndEdit(); break;
            }
        }

        /// <summary>A room was clicked in the picture: the style tab then works on that room.</summary>
        public void ChooseRoom(int room) { if (tab == "style" && room >= 0) owner.StyleRoom = room; }

        public bool StyleTab { get { return tab == "style"; } }

        // ---------- what the panel says ----------

        /// <summary>The selection changed: an old message is no longer true.</summary>
        public void RefreshSelection() { message = ""; }

        /// <summary>Tells the player why something cannot go where they tried.</summary>
        public void Say(Why why)
        {
            switch (why)
            {
                case Why.Outside: message = Loc.T("Nothing can stand there."); break;
                case Why.Overlap: message = Loc.T("Something is already there."); break;
                case Why.Doors: message = Loc.T("Nothing can stand in front of the doors."); break;
                case Why.Gap: message = Loc.T("Leave a gap so people can walk between the desks."); break;
                case Why.Blocked: message = Loc.T("That would block the way."); break;
                case Why.TooMany: message = Loc.T("The building is full of decorations."); break;
                case Why.Room: message = Loc.T("That does not belong in this room."); break;
                case Why.Limit: message = Loc.T("There can be only one of those."); break;
                case Why.Counter: message = Loc.T("That has to stand on a kitchen counter."); break;
                default: message = ""; break;
            }
        }

        // ---------- drawing ----------

        void Label(Px p, string text, int x, int y) { PixelUi.Text(p, text, x, y, PixelUi.Dim); }

        public void Draw(Px p)
        {
            Rectangle b = Bounds;
            PixelUi.Panel(p, b);
            int selectedY, messageY, bottomY;
            List<Area> areas = Areas(out selectedY, out messageY, out bottomY);
            int x0 = b.X + 8, y = b.Y + 8;
            bool strip = Strip;
            if (strip) PixelUi.Text(p, Loc.T("Decorate"), x0 + 1, y + 3, PixelUi.Ink);
            else
            {
                PixelUi.Text(p, Loc.T("Decorate the building"), x0 + 1, y + 1, 0x241A15, 1);
                PixelUi.Text(p, Loc.T("Decorate the building"), x0, y, 0xF4E9D8, 1);
                y += 14;
                foreach (string line in PixelUi.Wrap(Hint(), (Inner) / 4))
                {
                    PixelUi.Text(p, line, x0, y, PixelUi.Dim);
                    y += 7;
                }
            }
            if (!strip && tab == "style")
            {
                Label(p, Loc.T("Floor"), x0, FirstOf(areas, "floor").R.Y - 8);
                Label(p, Loc.T("Wallpaper"), x0, FirstOf(areas, "wall").R.Y - 8);
            }
            string hoverName = null;
            p.G.InterpolationMode = InterpolationMode.NearestNeighbor;
            int room = owner.StyleRoom;
            foreach (Area a in areas)
            {
                bool over = hover == a.Kind + ":" + a.Index;
                if (over && a.Name.Length > 0) hoverName = a.Name;
                switch (a.Kind)
                {
                    case "tab": PixelUi.Button(p, a.R, Loc.T(TabNames[a.Index]), Tabs[a.Index] == tab ? PixelStyle.Primary : PixelStyle.Secondary, over, true, false); break;
                    case "room": PixelUi.Button(p, a.R, Loc.T(OfficeStyles.RoomNames[a.Index]), a.Index == room ? PixelStyle.Primary : PixelStyle.Secondary, over, true, false); break;
                    case "floor":
                        PixelUi.Cell(p, a.R, OfficeStyles.Floors[a.Index] == owner.Office.RoomFloor[room], over);
                        p.G.DrawImage(floors[a.Index], new Rectangle(a.R.X + 2, a.R.Y + 2, 18, 18), 3, 3, 18, 18, GraphicsUnit.Pixel);
                        break;
                    case "wall":
                        PixelUi.Cell(p, a.R, OfficeStyles.Wallpapers[a.Index] == owner.Office.RoomWall[room], over);
                        p.G.DrawImage(walls[a.Index], new Rectangle(a.R.X + 2, a.R.Y + 2, 18, 12), 3, 2, 18, 12, GraphicsUnit.Pixel);
                        break;
                    case "thing":
                        PixelUi.Cell(p, a.R, owner.Placing == Decorating.Catalog[a.Index], over);
                        p.G.DrawImageUnscaled(things[a.Index], a.R.X + 1, a.R.Y + 1);
                        break;
                    case "fold":
                        PixelUi.Button(p, a.R, folded ? "+" : "-", PixelStyle.Secondary, over, true, false);
                        break;
                    case "remove": PixelUi.Button(p, a.R, Loc.T("Remove"), PixelStyle.Secondary, over, owner.CanRemoveSelected, false); break;
                    case "reset": PixelUi.Button(p, a.R, Loc.T("Reset the building"), PixelStyle.Secondary, over, true, false); break;
                    case "done": PixelUi.Button(p, a.R, Loc.T("Done"), PixelStyle.Primary, over, true, false); break;
                }
            }

            if (Quiet) return;
            string name = owner.SelectionName();
            string line1 = hoverName ?? (name.Length > 0 ? Loc.T("Selected: {0}", name) : Loc.T("Nothing is selected."));
            if (strip && owner.Placing != null) line1 = Loc.T("Click to place: {0}", Loc.T(owner.Placing.Name));
            PixelUi.Text(p, PixelUi.Fit(line1, (PanelWidth - 16) / 4), x0, selectedY, hoverName != null ? PixelUi.Gold : PixelUi.Ink);
            int my = messageY;
            List<string> lines = PixelUi.Wrap(message, (PanelWidth - 16) / 4);
            for (int i = 0; i < lines.Count && i < 2; i++) { PixelUi.Text(p, lines[i], x0, my, PixelUi.Bad); my += 7; }
        }

        static Area FirstOf(List<Area> areas, string kind)
        {
            foreach (Area a in areas) if (a.Kind == kind) return a;
            return areas[0];
        }

        public void Dispose()
        {
            foreach (Bitmap bmp in floors) bmp.Dispose();
            foreach (Bitmap bmp in walls) bmp.Dispose();
            foreach (Bitmap bmp in things) bmp.Dispose();
            floors.Clear(); walls.Clear(); things.Clear();
        }
    }
}
