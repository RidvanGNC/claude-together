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
            int seed = Hash(name.Length * 31 + (name.Length > 0 ? name[0] : 0), name.Length > 1 ? name[1] : 3);
            DeskSurface(p, x, y, seed, true);
            // monitor
            p.R(x + 3, y - 5, 14, 11, 0x2B2F3A);
            p.R(x + 3, y - 5, 14, 1, 0x464C5A); p.R(x + 3, y - 5, 1, 11, 0x3A404D); p.R(x + 16, y - 4, 1, 10, 0x1E222B); p.R(x + 4, y + 5, 12, 1, 0x1E222B);          // the bezel: lit on top and left, dark below and right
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

        /// <summary>
        /// The desk itself, with its relief: the top with wood grain and a lit front edge, the end in shade, the front panel with a lit left side, the legs; and, on a desk in
        /// use, the things people leave on it (which ones depends on the seed): a pen cup, a stack of papers, a sticky note on the screen, a small plant.
        /// </summary>
        static void DeskSurface(Px p, int x, int y, int seed, bool things)
        {
            const int top = 0xD9A66B, front = 0x8A5A33;
            p.R(x, y + 4, 32, 10, top);
            for (int i = 0; i < 6; i++) p.R(x + 1 + (Hash(seed, i) % 28), y + 5 + (i * 3 + seed % 3) % 8, 2 + Hash(i, seed) % 3, 1, Tone(top, -10));   // the grain
            p.R(x, y + 4, 32, 1, 0xE8BE86);
            p.R(x, y + 4, 1, 10, Tone(top, 14)); p.R(x + 31, y + 5, 1, 9, Tone(top, -28));              // the left end catches the light, the right end is in shade
            p.R(x, y + 13, 32, 6, front);
            p.R(x, y + 13, 32, 1, Tone(front, 34));                                                      // the front edge of the top
            p.R(x, y + 14, 1, 5, Tone(front, 26)); p.R(x + 31, y + 14, 1, 5, Tone(front, -30));
            p.R(x + 2, y + 15, 28, 3, Tone(front, -14)); p.R(x + 2, y + 15, 28, 1, Tone(front, -30));   // the sunk panel
            p.R(x + 3, y + 17, 26, 1, Tone(front, 10));
            p.R(x + 1, y + 18, 2, 1, Tone(front, -44)); p.R(x + 29, y + 18, 2, 1, Tone(front, -44));    // the feet
            if (!things) return;
            int pick = seed % 4;
            p.R(x + 1, y + 7, 3, 4, 0xB9C4CC); p.R(x + 1, y + 7, 3, 1, 0xDDE4E9); p.P(x + 1, y + 5, 0xD04040); p.P(x + 2, y + 6, 0x3A6EC8); p.P(x + 3, y + 5, 0x2F9A52);   // pen cup with pens
            if (pick == 0 || pick == 2) { p.R(x + 26, y + 5, 5, 3, 0xF4F1E8); p.R(x + 26, y + 5, 5, 1, 0xFFFFFF); p.R(x + 26, y + 7, 5, 1, 0xC8C2B2); p.R(x + 27, y + 6, 3, 1, 0xA8B4C8); }   // a stack of papers
            if (pick == 1 || pick == 3) { p.R(x + 28, y + 1, 4, 4, 0xB5654A); p.R(x + 28, y + 1, 4, 1, 0xCC7B5C); p.R(x + 29, y - 1, 2, 3, 0x3E8E41); p.R(x + 28, y, 1, 2, 0x4FA654); p.R(x + 31, y + 1, 1, 2, 0x4FA654); }   // a small plant
            p.R(x + 13, y - 5, 3, 3, 0xF2D660); p.R(x + 13, y - 5, 3, 1, 0xFFF2A0); p.P(x + 14, y - 3, 0xC8B040);                                                       // a sticky note on the screen
        }

        /// <summary>A desk nobody sits at yet: dark monitor, empty chair and a small plus on the right part of the desk. Clicking it adds an account.</summary>
        public static void DrawEmptyDesk(Px p, Slot s, bool hover)
        {
            int x = X(s.X), y = Y(s.Y);
            p.RA(x + 1, y + 16, 30, 3, 0x000000, 45);
            Chair(p, x, y, true);
            DeskSurface(p, x, y, 0, false);                            // desk
            p.R(x + 3, y - 5, 14, 11, 0x2B2F3A);                       // monitor, switched off
            p.R(x + 3, y - 5, 14, 1, 0x464C5A); p.R(x + 3, y - 5, 1, 11, 0x3A404D); p.R(x + 16, y - 4, 1, 10, 0x1E222B); p.R(x + 4, y + 5, 12, 1, 0x1E222B);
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
