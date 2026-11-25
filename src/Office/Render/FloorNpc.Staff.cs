// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace ClaudeTogether
{
    /// <summary>
    /// What the cleaning staff and the rest of the building's upkeep look like: rubbish, wet floors, the sign, the robot, a worker who
    /// has slipped, the cleaner with her mop and jugs.
    /// </summary>
    static partial class FloorNpc
    {
        static int FeetX(double x) { return FloorArt.Ox + (int)Math.Round(x * 16); }
        static int FeetY(double y) { return FloorArt.Oy + (int)Math.Round(y * 16); }

        /// <summary>The things on the floor of the office that are not furniture: wet tiles, rubbish, the signs and the robot.</summary>
        public static void DrawGround(Px p, Crowd crowd, long ms)
        {
            foreach (WetPatch w in crowd.Wet)
            {
                // a round puddle that shrinks and fades as the floor dries, never all at once
                int px = FloorArt.X(w.Tx), py = FloorArt.Y(w.Ty);
                double life = Math.Max(0.0, Math.Min(1.0, w.Left / Crowd.WetSeconds));
                int alpha = (int)Math.Round(20 + 70 * life);
                double scale = 0.55 + 0.45 * Math.Min(1.0, life * 2.2);
                int rx = (int)Math.Round(7.2 * scale), ry = (int)Math.Round(5.2 * scale);
                for (int dy = -ry; dy <= ry; dy++)
                {
                    int hw = (int)Math.Round(rx * Math.Sqrt(1.0 - (dy * dy) / (double)(ry * ry + 1)));
                    if (hw > 0) p.RA(px + 8 - hw, py + 9 + dy, hw * 2, 1, 0x9AD0F0, alpha);
                }
                p.RA(px + 8 - rx / 2, py + 9 - ry / 2, Math.Max(1, rx / 2), 1, 0xFFFFFF, Math.Min(150, alpha + 40));
            }
            foreach (Litter l in crowd.Litters) DrawLitter(p, FeetX(l.X), FeetY(l.Y), l.Kind);
            foreach (WetSign s in crowd.Signs) DrawWetSign(p, FloorArt.X(s.Tx), FloorArt.Y(s.Ty));
            if (crowd.Bot != null) DrawRobot(p, crowd.Bot, ms);
            if (crowd.Pet != null) DrawCat(p, crowd.Pet, crowd.Bot, ms);
        }

        /// <summary>
        /// The "wet floor" sign: the yellow folding sign of a cleaner, seen at an angle, with a hole in the top to carry it, a warning
        /// triangle with a person slipping, and the word WET.
        /// </summary>
        static void DrawWetSign(Px p, int px, int py)
        {
            p.RA(px + 2, py + 14, 12, 2, 0x000000, 55);
            p.R(px + 3, py + 13, 2, 2, 0x5A3A00); p.R(px + 11, py + 13, 2, 2, 0x5A3A00);          // the feet
            for (int r = 0; r < 16; r++)                                                           // the body: narrow at the top, wider at the bottom
            {
                int w = 8 + r * 4 / 15, x0 = px + 8 - w / 2, y = py - 2 + r;
                p.R(x0 - 1, y, w + 2, 1, 0x7A4A00);                                                // the outline
                p.R(x0, y, w, 1, 0xF5B800);
                p.P(x0, y, 0xFFD54A);                                                              // the lit side
                p.P(x0 + w - 1, y, 0xC98A00);                                                      // the shaded side
            }
            p.R(px + 5, py - 1, 6, 1, 0xFFD54A);
            p.R(px + 6, py - 1, 4, 2, 0x7A4A00);                                                   // the hole in the top
            p.R(px + 7, py, 2, 1, 0x3A2400);
            for (int r = 0; r < 7; r++)                                                            // the warning triangle
            {
                int half = r;
                p.R(px + 8 - half - 1, py + 2 + r, half * 2 + 2, 1, 0x5A3A00);
                if (half > 0) p.R(px + 8 - half, py + 2 + r, half * 2, 1, 0xFFE48A);
            }
            p.R(px + 8 - 3, py + 8, 7, 1, 0x5A3A00);
            p.P(px + 8, py + 4, 0x3A2400);                                                         // the person, head down
            p.R(px + 7, py + 5, 2, 1, 0x3A2400); p.P(px + 6, py + 6, 0x3A2400); p.P(px + 9, py + 6, 0x3A2400); p.P(px + 7, py + 7, 0x3A2400);
            PixelFont.Draw(p, "WET", px + 3, py + 10, 0x5A3A00);
        }

        static void DrawLitter(Px p, int x, int y, int kind)
        {
            p.RA(x - 1, y + 1, 5, 2, 0x000000, 40);
            switch (kind)
            {
                case 0: p.R(x - 1, y - 2, 3, 3, 0xF4F1E8); p.P(x - 1, y - 2, 0xFFFFFF); p.P(x + 1, y, 0xC9C5BA); break;
                case 1: p.R(x - 1, y - 3, 2, 4, 0xB8C0C8); p.P(x - 1, y - 3, 0xE6EBEF); p.P(x, y, 0x7C8793); break;
                case 2: p.R(x - 2, y - 1, 4, 2, 0xF0D060); p.P(x - 2, y - 2, 0xF0D060); p.P(x + 1, y - 2, 0xB88A2C); break;
                default: p.R(x - 1, y - 1, 3, 2, 0xE0617A); p.P(x + 1, y - 2, 0xF2A0B0); break;
            }
        }

        /// <summary>The cleaning robot seen from above at an angle: a pale disc with a dome, a light that blinks (it turns round on a wet floor).</summary>
        static void DrawRobot(Px p, Robot r, long ms)
        {
            int fx = FeetX(r.X), fy = FeetY(r.Y);
            p.RA(fx - 6, fy - 1, 13, 3, 0x000000, 55);
            p.E(fx - 6, fy - 6, 12, 7, 0x6B7380);
            p.E(fx - 6, fy - 7, 12, 7, 0xC9D0D7);
            p.E(fx - 5, fy - 7, 10, 5, 0xE6EBF0);
            double a = r.Sliding ? r.Angle : 0.0;
            int lx = fx + (int)Math.Round(Math.Cos(a) * 3.0), ly = fy - 5 + (int)Math.Round(Math.Sin(a) * 1.4);
            bool blink = (ms / 400) % 2 == 0;
            p.R(lx - 1, ly, 2, 1, r.Sliding ? 0xFFB347 : (blink ? 0x66FF99 : 0x2B7A4A));
            p.R(fx - 3, fy - 4, 6, 1, 0xA9B2BC);
            if (r.Sliding) { p.P(fx - 8, fy - 3, 0xDDF2FC); p.P(fx + 8, fy - 5, 0xDDF2FC); p.P(fx - 2, fy - 9, 0xFFFFFF); }
        }

        /// <summary>
        /// A worker who has slipped: it goes down, lies there with stars over its head, and gets up again (the last seconds of
        /// <paramref name="left"/>).
        /// </summary>
        static void Fall(Px p, Look c, int fx, int fy, Facing face, double left, long ms)
        {
            double t = 2.6 - left;
            int dir = face == Facing.Left ? -1 : 1;
            p.RA(fx - 8, fy - 2, 16, 3, 0x000000, 50);
            if (t < 0.45)                                              // going down: arms out, the head back
            {
                p.R(fx - 4, fy - 7, 8, 5, c.Shirt);
                p.R(fx - 3, fy - 2, 2, 1, c.Pants); p.R(fx + 1, fy - 3, 2, 1, c.Pants);
                p.R(fx - 8, fy - 9, 4, 1, c.ShirtDark); p.R(fx + 4, fy - 8, 4, 1, c.ShirtDark);
                HeadFront(p, c, fx, fy - 13);
                return;
            }
            if (t > 1.9)                                               // getting up: on its knees
            {
                p.R(fx - 3, fy - 3, 6, 2, c.Pants);
                p.R(fx - 3, fy - 1, 6, 1, c.Shoes);
                p.R(fx - 4, fy - 9, 8, 6, c.Shirt); p.R(fx - 4, fy - 4, 8, 1, c.ShirtDark);
                p.R(fx - 5, fy - 6, 1, 4, c.ShirtDark); p.R(fx + 4, fy - 6, 1, 4, c.ShirtDark);
                HeadFront(p, c, fx, fy - 14);
                return;
            }
            p.R(fx - 6 * dir - (dir > 0 ? 0 : 4), fy - 4, 4, 2, c.Pants);             // lying: the legs, the shoes, the body, the head
            p.R(fx - 9 * dir - (dir > 0 ? 0 : 2), fy - 4, 2, 2, c.Shoes);
            p.R(fx - 5, fy - 5, 10, 4, c.Shirt);
            p.R(fx - 5, fy - 2, 10, 1, c.ShirtDark);
            p.R(fx + 5 * dir - (dir > 0 ? 0 : 5), fy - 6, 6, 5, c.Skin);
            p.R(fx + 5 * dir - (dir > 0 ? 0 : 5), fy - 6, 6, 2, c.Hair);
            p.P(fx + 8 * dir - (dir > 0 ? 0 : 2), fy - 4, 0x20232C);
            p.R(fx - 2, fy - 7, 4, 2, c.ShirtDark);                                     // an arm across the chest
            for (int k = 0; k < 3; k++)                                                // stars going round over the head
            {
                double a = ms / 220.0 + k * 2.1;
                int sx = fx + 8 * dir + (int)Math.Round(Math.Cos(a) * 4), sy = fy - 11 + (int)Math.Round(Math.Sin(a) * 1.5);
                p.P(sx, sy, 0xFFE066);
                p.P(sx + 1, sy, 0xFFF4B0);
            }
        }

        /// <summary>What the cleaner adds to the worker: her apron and scarf, the mop in her hands, a dustpan when she bends down, a jug in her arms.</summary>
        static void CleanerLook(Look c)
        {
            c.Shirt = 0x3FA39A; c.ShirtDark = Darker(c.Shirt, 0.78); c.Hair = 0x5B3F7A; c.Long = false; c.Pants = 0x2F3A55;
        }

        static void CleanerExtras(Px p, Npc n, int fx, int fy, Facing face, long ms, int top)
        {
            if (face == Facing.Up || face == Facing.Down) p.R(fx - 3, top + 2, 6, 4, 0xEFE8D8);
            else p.R(fx - 2, top + 2, 4, 4, 0xEFE8D8);
            if (n.Mopping)
            {
                int sway = (int)((ms / 300) % 2) * 2 - 1;
                int dir = face == Facing.Left ? -1 : 1;
                int hx = fx + dir * (7 + sway), hy = fy - 1;
                Line(p, fx + dir * 3, top + 4, hx, hy - 1, i => 0x8A5E34);
                p.R(hx - 3, hy, 7, 2, 0xC9C5BA);
                p.R(hx - 3, hy + 1, 7, 1, 0x9AD0F0);
            }
            else if (n.Picking && n.Carry == 0)
            {
                p.R(fx + 4, top + 3, 1, 7, c0(n));                       // an arm down to the floor
                p.R(fx + 4, fy - 3, 5, 2, 0x8A929C);                     // the dustpan
                p.R(fx + 8, fy - 3, 1, 1, 0xC9D0D7);
            }
            if (n.Carry == 3)                                                        // a stack of trays in her arms
            {
                for (int k = 0; k < 4; k++) { p.R(fx - 5, top + 6 - k * 2, 10, 2, 0x9AA2AA); p.R(fx - 5, top + 6 - k * 2, 10, 1, 0xC3CAD2); }
                p.R(fx - 6, top + 4, 2, 4, 0x3FA39A); p.R(fx + 4, top + 4, 2, 4, 0x3FA39A);
            }
            else if (n.Cooking)                                                      // cooking: a ladle going round a big pot, and steam
            {
                int sw = (int)((ms / 350) % 4);
                p.R(fx - 6, top - 3, 12, 4, 0xB0B8C1); p.R(fx - 6, top - 3, 12, 1, 0xE2E7EC);
                p.R(fx - 5 + sw, top - 4, 3, 1, 0xD8782B);
                Line(p, fx + 1, top + 3, fx - 3 + sw, top - 4, i => 0x8A5E34);
                for (int k = 0; k < 3; k++) p.RA(fx - 4 + k * 3, top - 7 - (int)((ms / 140 + k * 2) % 5), 1, 1, 0xFFFFFF, 190);
            }
            if (n.Carry == 1 || n.Carry == 2)
            {
                int body = n.Carry == 1 ? 0x9ED4F0 : 0xDDE6EA;
                p.R(fx - 3, top + 1, 6, 8, body);
                p.R(fx - 3, top + 1, 2, 8, n.Carry == 1 ? 0xC8E8FA : 0xF2F6F8);
                p.R(fx - 2, top - 1, 4, 2, 0x7FBDE0);
                p.R(fx - 2, top - 2, 4, 1, 0x2F5DA8);
                p.R(fx - 5, top + 3, 2, 4, 0x3FA39A); p.R(fx + 3, top + 3, 2, 4, 0x3FA39A);
            }
        }

        static int c0(Npc n) { return 0x2D7F78; }

        /// <summary>A tray held at the chest, with food on it (or empty).</summary>
        static void HeldTray(Px p, int fx, int top, Facing face, bool full)
        {
            int dir = face == Facing.Left ? -1 : (face == Facing.Right ? 1 : 0);
            int x = fx - 5 + dir * 3;
            p.R(x, top + 6, 10, 2, 0x8E97A1);
            p.R(x, top + 6, 10, 1, 0xC3CAD2);
            if (full) { p.R(x + 1, top + 4, 3, 2, 0xD8782B); p.R(x + 5, top + 4, 3, 2, 0xE8D888); p.R(x + 4, top + 3, 2, 3, 0x58B97B); p.P(x + 8, top + 5, 0xF4F1E8); }
            p.R(x - 1, top + 5, 1, 3, 0xE8B890); p.R(x + 10, top + 5, 1, 3, 0xE8B890);          // the hands
        }

        /// <summary>The tray on the table in front of a worker who is eating: food while it eats, crumbs afterwards.</summary>
        public static void DrawTrayOnTable(Px p, Npc n)
        {
            int fx = FeetX(n.X);
            int rowTop = FloorArt.Y(13);
            int y = n.Face == Facing.Down ? rowTop + 1 : rowTop + 8;                 // the near half of the table for each side
            p.R(fx - 5, y, 10, 5, 0x8E97A1);
            p.R(fx - 5, y, 10, 1, 0xC3CAD2);
            p.R(fx - 4, y + 1, 8, 3, 0x6C7480);
            if (n.TrayFull) { p.R(fx - 4, y + 1, 3, 3, 0xD8782B); p.R(fx, y + 1, 3, 3, 0xE8D888); p.R(fx + 2, y + 1, 2, 2, 0x58B97B); }
            else { p.P(fx - 3, y + 2, 0xB5753A); p.P(fx + 1, y + 3, 0xC8A44A); }
            p.R(fx + 4, y - 2, 2, 3, 0xF4F1E8);                                       // a glass beside it
        }
    }
}
