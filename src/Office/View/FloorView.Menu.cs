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
    // The floor control: the pixel menu.
    partial class FloorView : Control
    {
        // ---------- the menu ----------

        List<MenuEntry> menu;
        Rectangle menuBox;
        int menuHover = -1;
        const int MenuRow = 12, MenuLine = 5;

        /// <summary>Shows a pixel menu under the menu button of the header.</summary>
        public void ShowMenu(List<MenuEntry> entries)
        {
            menu = entries;
            menuHover = -1;
            int w = 0;
            foreach (MenuEntry m in entries) if (!m.Separator) w = Math.Max(w, PixelFont.Width(m.Text));
            w += 8 + 9 + 8;                                              // room for the check box and the margins
            int h = 8;
            foreach (MenuEntry m in entries) h += m.Separator ? MenuLine : MenuRow;
            int right = geo.HeaderRight;
            int top = (geo.Portrait ? geo.Oy + 1 : 8) + PixelUi.ButtonH + 2;
            menuBox = new Rectangle(Math.Max(2, right - w), top, w, h);
            Cursor = Cursors.Default;
            Compose();
            Invalidate();
        }

        void CloseMenu()
        {
            menu = null;
            menuHover = -1;
            Compose();
            Invalidate();
        }

        int MenuIndexAt(Point at)
        {
            if (!menuBox.Contains(at)) return -1;
            int y = menuBox.Y + 4;
            for (int i = 0; i < menu.Count; i++)
            {
                int h = menu[i].Separator ? MenuLine : MenuRow;
                if (at.Y >= y && at.Y < y + h) return menu[i].Separator || menu[i].Header ? -1 : i;
                y += h;
            }
            return -1;
        }

        void MoveMenu(Point at)
        {
            int i = MenuIndexAt(at);
            Cursor = i >= 0 ? Cursors.Hand : Cursors.Default;
            if (i == menuHover) return;
            menuHover = i;
            Compose();
            Invalidate();
        }

        void ClickMenu(Point at)
        {
            int i = MenuIndexAt(at);
            MenuEntry chosen = i >= 0 ? menu[i] : null;
            CloseMenu();
            if (chosen != null && chosen.Run != null) chosen.Run();
        }

        void DrawMenu(Px p)
        {
            PixelUi.Panel(p, menuBox);
            int y = menuBox.Y + 4;
            for (int i = 0; i < menu.Count; i++)
            {
                MenuEntry m = menu[i];
                if (m.Separator)
                {
                    p.R(menuBox.X + 6, y + MenuLine / 2, menuBox.Width - 12, 1, 0x4A3B33);
                    y += MenuLine;
                    continue;
                }
                if (i == menuHover) p.R(menuBox.X + 4, y, menuBox.Width - 8, MenuRow, 0x4A3B33);
                int ty = y + (MenuRow - PixelUi.TextH) / 2;
                if (m.Checkable)
                {
                    p.R(menuBox.X + 7, ty, 5, 5, 0x171210);
                    p.R(menuBox.X + 7, ty, 5, 1, 0x6E5E52); p.R(menuBox.X + 7, ty, 1, 5, 0x6E5E52); p.R(menuBox.X + 11, ty, 1, 5, 0x6E5E52); p.R(menuBox.X + 7, ty + 4, 5, 1, 0x6E5E52);
                    if (m.Checked) { p.R(menuBox.X + 8, ty + 2, 1, 2, PixelUi.Gold); p.R(menuBox.X + 9, ty + 3, 1, 1, PixelUi.Gold); p.R(menuBox.X + 10, ty + 1, 1, 2, PixelUi.Gold); }
                }
                PixelUi.Text(p, m.Text, menuBox.X + 8 + (m.Header ? 0 : 9), ty, m.Header ? PixelUi.Gold : (i == menuHover ? 0xFFFFFF : PixelUi.Ink));
                y += MenuRow;
            }
        }
    }
}
