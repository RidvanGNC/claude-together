// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;

namespace ClaudeTogether
{
    // The art of the office: desks.
    static partial class FloorArt
    {
        // ---------- desks ----------

        /// <summary>
        /// The office chair seen from behind: the seat, armrests and the back rest in front. A seated worker is drawn between the
        /// seat and the back rest (FloorNpc calls <see cref="ChairBack"/> again after drawing it). (x, y) is the top left of the desk.
        /// </summary>
        static void Chair(Px p, int x, int y, bool empty)
        {
            p.R(x + 3, y + 19, 10, 8, empty ? 0x35405E : 0x3C4A6B);                 // seat
            p.R(x + 3, y + 19, 10, 1, empty ? 0x4A5880 : 0x4F5F86);
            p.R(x + 2, y + 21, 1, 5, 0x2A3550); p.R(x + 13, y + 21, 1, 5, 0x2A3550);   // armrests
            ChairBack(p, x, y, empty);
            p.R(x + 7, y + 31, 2, 1, 0x1B2235);                                     // stem
        }

        /// <summary>The low part of the back rest, drawn in front of a seated worker.</summary>
        public static void ChairBackLow(Px p, int x, int y)
        {
            p.R(x + 2, y + 28, 12, 3, 0x34415F);
            p.R(x + 2, y + 28, 12, 1, 0x52628A);
            p.R(x + 4, y + 29, 8, 1, 0x3C4A6B);
        }

        public static void ChairBack(Px p, int x, int y, bool empty)
        {
            p.R(x + 2, y + 26, 12, 5, empty ? 0x2E3954 : 0x34415F);                 // back rest, a little wider than the seat
            p.R(x + 2, y + 26, 12, 1, empty ? 0x45537A : 0x52628A);
            p.R(x + 3, y + 27, 10, 3, empty ? 0x273149 : 0x2C3852);
            p.R(x + 4, y + 27, 8, 1, empty ? 0x34415F : 0x3C4A6B);
        }

        /// <summary>
        /// An account's desk. The screen only moves while its worker sits at the desk (<paramref name="inUse"/>); when the worker
        /// has got up the screen shows the same text without moving.
        /// </summary>
        public static void DrawDesk(Px p, Slot s, CardState state, string name, bool hover, long ms, bool inUse)
        {
            int x = X(s.X), y = Y(s.Y);
            p.RA(x + 1, y + 16, 30, 3, 0x000000, 45);
            Chair(p, x, y, false);
            // desk
            p.R(x, y + 4, 32, 10, 0xD9A66B);
            p.R(x, y + 4, 32, 1, 0xE8BE86);
            p.R(x, y + 13, 32, 6, 0x8A5A33);
            // monitor
            p.R(x + 3, y - 5, 14, 11, 0x2B2F3A);
            p.R(x + 8, y + 6, 4, 3, 0x3C414E);
            bool blink = (ms / 600) % 2 == 0;
            bool live = state == CardState.Running && inUse;
            int screen = state == CardState.Running ? (inUse ? 0x7FE3FF : 0x3E7C94) : (state == CardState.NeedLogin ? (blink ? 0x8A2F2F : 0x5A1F1F) : 0x1B2230);
            p.R(x + 4, y - 4, 12, 8, screen);
            if (state == CardState.Running)
            {
                // lines of text; they keep changing, with a blinking cursor, only while somebody sits there
                p.G.SetClip(new Rectangle(x + 4, y - 4, 12, 8));      // nothing may run over the edge of the screen
                int step = live ? (int)(ms / 320) : 0;
                for (int line = 0; line < 3; line++)
                {
                    int len = 3 + Hash(step + line * 7, 3) % 6;
                    p.R(x + 5, y - 3 + line * 2, len, 1, live ? 0x2A9DD6 : 0x2A6A86);
                    if (live && line == 2 && (ms / 500) % 2 == 0) p.R(x + 5 + len + 1, y - 3 + line * 2, 1, 1, 0xFFFFFF);
                }
                p.G.ResetClip();
                if (live) p.RA(x + 2, y + 6, 16, 5, 0x7FE3FF, 24);    // the screen lights the desk
            }
            else if (state == CardState.NeedLogin) PixelFont.Draw(p, "!", x + 9, y - 3, 0xFFFFFF);
            else p.P(x + 15, y + 5, 0x6B7380);
            // keyboard, mouse, mug
            p.R(x + 19, y + 7, 9, 3, 0xCBD0D8);
            p.R(x + 29, y + 8, 2, 2, 0xAEB4BE);
            p.R(x + 22, y + 4, 3, 3, live ? 0xD97757 : 0xF3E7C9);
            // name plate on the front edge
            string label = name.Length > 7 ? name.Substring(0, 7) : name;
            PixelFont.Draw(p, label, x + (32 - PixelFont.Width(label)) / 2, y + 14, 0xF1E3C6);
            if (hover) p.Frame(x - 2, y - 8, 36, 40, 0xFFD27F);
        }

        /// <summary>A desk nobody sits at yet: dark monitor, empty chair and a small plus on the right part of the desk. Clicking it adds an account.</summary>
        public static void DrawEmptyDesk(Px p, Slot s, bool hover)
        {
            int x = X(s.X), y = Y(s.Y);
            p.RA(x + 1, y + 16, 30, 3, 0x000000, 45);
            Chair(p, x, y, true);
            p.R(x, y + 4, 32, 10, 0xD9A66B);                           // desk
            p.R(x, y + 4, 32, 1, 0xE8BE86);
            p.R(x, y + 13, 32, 6, 0x8A5A33);
            p.R(x + 3, y - 5, 14, 11, 0x2B2F3A);                       // monitor, switched off
            p.R(x + 8, y + 6, 4, 3, 0x3C414E);
            p.R(x + 4, y - 4, 12, 8, 0x1B2230);
            p.P(x + 15, y + 5, 0x6B7380);
            int plus = hover ? 0xFFD27F : 0xF0956E;                    // the small plus, in the right third of the desk: centre x + 26, y + 8
            p.R(x + 23, y + 7, 7, 3, 0xB07A45);
            p.R(x + 25, y + 6, 3, 5, 0xB07A45);
            p.R(x + 24, y + 8, 5, 1, plus);
            p.R(x + 26, y + 6, 1, 5, plus);
            if (hover) p.Frame(x - 2, y - 8, 36, 40, 0xFFD27F);
        }

        /// <summary>
        /// Desks are drawn after the fixed picture, so a tall thing standing in front of a desk (south of it) would end up
        /// behind it. Those things are drawn again, on top of the desks.
        /// </summary>
        public static void RedrawInFront(Px p, Layout l)
        {
            foreach (Prop pr in l.Props.Where(q => !q.OnWall && q.Kind != PropKind.Rug).OrderBy(q => q.Y + q.H).ThenBy(q => q.X).ThenBy(q => q.Top ? 1 : 0))
            {
                Rectangle sprite = new Rectangle(X(pr.X), Y(pr.Y) - 12, pr.W * 16, pr.H * 16 + 12);
                foreach (Slot sl in l.Slots)
                    if (pr.Y > sl.Y && sprite.IntersectsWith(new Rectangle(X(sl.X) - 2, Y(sl.Y) - 8, 36, 40))) { DrawProp(p, pr); break; }
            }
        }

        /// <summary>
        /// The glass of a window is drawn after the fixed picture (it shows the moving street), so a tall thing in front of a window
        /// (a bookcase, a water cooler) would end up behind it. Those things are drawn again, on top of the glass.
        /// </summary>
        public static void RedrawOverWindows(Px p, Layout l)
        {
            foreach (Prop pr in l.Props.Where(q => !q.OnWall && q.Kind != PropKind.Rug).OrderBy(q => q.Y + q.H).ThenBy(q => q.X).ThenBy(q => q.Top ? 1 : 0))
            {
                Rectangle sprite = new Rectangle(X(pr.X), Y(pr.Y) - 12, pr.W * 16, pr.H * 16 + 12);
                foreach (Prop wd in l.Props)
                    if (wd.Kind == PropKind.Window && sprite.IntersectsWith(new Rectangle(X(wd.X), Y(wd.Y), wd.W * 16, 16))) { DrawProp(p, pr); break; }
            }
        }
    }
}
