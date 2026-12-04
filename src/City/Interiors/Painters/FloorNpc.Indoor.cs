// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Drawing;

namespace ClaudeTogether
{
    static partial class FloorNpc
    {
        /// <summary>The clothes of people at work indoors: 4 staff in a blue shirt, 5 a manager in a dark suit, 6 a shop assistant in green, 7 a baker, 8 a butcher in white, 9 a police officer, 10 the chief of the station, 11 and 12 the two sides of a game, 13 the referee; in the new places 14 a soldier, 15 an engineer of the launch site and 16 a factory worker.</summary>
        static void Uniform(Look c, int kind)
        {
            if (kind == 4) { c.Shirt = 0x2E6AAE; c.Pants = 0x2A2F44; }
            if (kind == 5) { c.Shirt = 0x2C303C; c.Pants = 0x22252E; c.Long = false; }
            if (kind == 6) { c.Shirt = 0x2F8A58; c.Pants = 0x2A2F44; }
            if (kind == 7) { c.Shirt = 0xF2EEE4; c.Pants = 0x6A6A74; }
            if (kind == 8) { c.Shirt = 0xF2F2EE; c.Pants = 0x33384A; c.Long = false; }
            if (kind == 9) { c.Shirt = 0x3A6AB0; c.Pants = 0x1E2438; c.Long = false; }
            if (kind == 10) { c.Shirt = 0x243252; c.Pants = 0x1A2034; c.Long = false; }
            if (kind == 11) { c.Shirt = 0xD8382E; c.Pants = 0x8A1E1A; c.Shoes = 0xF2F2EE; }
            if (kind == 12) { c.Shirt = 0x2E6AD0; c.Pants = 0x1A3A7A; c.Shoes = 0xF2F2EE; }
            if (kind == 13) { c.Shirt = 0xE8E8E4; c.Pants = 0x22242C; c.Long = false; }
            if (kind == 14) { c.Shirt = 0x6A7442; c.Pants = 0x4E5632; c.Shoes = 0x2A2418; c.Long = false; }
            if (kind == 15) { c.Shirt = 0xEEF0F2; c.Pants = 0x5A6A84; c.Long = false; }
            if (kind == 16) { c.Shirt = 0x4A6A9A; c.Pants = 0x34405A; c.Shoes = 0x2A2418; c.Long = false; }
        }

        /// <summary>What is worn over the clothes: the aprons and white hats of the bakery and the butcher. The top of the body at the row top.</summary>
        static void WorkWear(Px p, int kind, int fx, int top, Facing face)
        {
            if (kind == 9 || kind == 10) { PoliceCap(p, kind, fx, top, face); return; }
            if (kind == 11 || kind == 12)                                                        // the number on the shirt
            {
                if (face == Facing.Up || face == Facing.Down) { int number = Pal.Shift(0xFAFAF4); p.R(fx - 1, top + 2, 2, 3, number); p.P(fx - 2, top + 2, number); }
                return;
            }
            if (kind == 13)                                                                      // the referee's stripes
            {
                int stripe = Pal.Shift(0x22242C);
                for (int k = -3; k <= 3; k += 2) p.R(fx + k, top, 1, 5, stripe);
                return;
            }
            if (kind >= 14 && kind <= 16) { HardHat(p, kind, fx, top, face); return; }
            if (kind != 6 && kind != 7 && kind != 8) return;
            bool front = face == Facing.Down;
            int apron = Pal.Shift(kind == 6 ? 0x1E5A3A : (kind == 7 ? 0xC89A5A : 0xB83A38));
            if (front) { p.R(fx - 2, top + 2, 4, 4, apron); p.P(fx - 2, top + 1, apron); p.P(fx + 1, top + 1, apron); }
            else if (face == Facing.Up) { p.R(fx - 3, top + 3, 6, 1, apron); p.R(fx - 1, top + 4, 2, 1, apron); }
            else p.R(face == Facing.Right ? fx : fx - 3, top + 2, 3, 4, apron);
            if (kind == 6) return;
            int white = Pal.Shift(0xFAFAF6), shade = Pal.Shift(0xD8D8D0);
            if (kind == 7) { p.R(fx - 3, top - 7, 6, 2, white); p.R(fx - 4, top - 10, 8, 3, white); p.R(fx - 4, top - 8, 8, 1, shade); }
            else { p.R(fx - 3, top - 7, 6, 2, white); p.R(fx - 3, top - 6, 6, 1, shade); }
        }

        // the cap with its badge, the dark belt and, for the chief, golden marks on the shoulders
        static void PoliceCap(Px p, int kind, int fx, int top, Facing face)
        {
            int cap = Pal.Shift(0x182448), edge = Pal.Shift(0x0E1630), badge = Pal.Shift(kind == 10 ? 0xFFD24A : 0xE8EEF4);
            p.R(fx - 3, top - 8, 6, 2, cap); p.R(fx - 4, top - 6, 8, 1, edge);
            if (face == Facing.Down) { p.R(fx - 1, top - 7, 2, 1, badge); p.P(fx - 2, top + 1, badge); }
            else if (face == Facing.Right) p.R(fx + 3, top - 6, 2, 1, edge);
            else if (face == Facing.Left) p.R(fx - 5, top - 6, 2, 1, edge);
            if (face == Facing.Up || face == Facing.Down) p.R(fx - 4, top + 5, 8, 1, edge); else p.R(fx - 3, top + 5, 6, 1, edge);
            if (kind == 10) { p.R(fx - 4, top, 2, 1, badge); p.R(fx + 2, top, 2, 1, badge); }
        }

        // the helmet of a soldier, the white hat of an engineer, the yellow one of a worker, who also wears a bright vest
        static void HardHat(Px p, int kind, int fx, int top, Facing face)
        {
            int hat = Pal.Shift(kind == 14 ? 0x56602E : (kind == 15 ? 0xF8F8F4 : 0xF2C230)), edge = Pal.Shift(kind == 14 ? 0x3C4422 : (kind == 15 ? 0xBCC0C4 : 0xB88A18));
            p.R(fx - 3, top - 9, 6, 1, hat); p.R(fx - 4, top - 8, 8, 2, hat); p.R(fx - 4, top - 6, 8, 1, edge);
            if (face == Facing.Right) p.R(fx + 3, top - 6, 2, 1, edge); else if (face == Facing.Left) p.R(fx - 5, top - 6, 2, 1, edge);
            if (kind == 16) { int vest = Pal.Shift(0xF08A28); p.R(fx - 3, top + 1, 2, 4, vest); p.R(fx + 1, top + 1, 2, 4, vest); }
            if (kind == 14 && face != Facing.Down) { int pack = Pal.Shift(0x4A4A2C); p.R(face == Facing.Right ? fx - 5 : (face == Facing.Left ? fx + 3 : fx - 2), top + 1, face == Facing.Up ? 5 : 2, 4, pack); }
        }

        /// <summary>A child indoors, in everyday clothes: standing, walking, or sitting low on a stool or a cushion.</summary>
        public static void DrawIndoorChild(Px p, int style, int fx, int fy, Facing face, int step, bool sit)
        {
            Look c = Shifted(LookOf(style));
            c.ShirtDark = Darker(c.Shirt, 0.78);
            if (!sit) { p.RA(fx - 3, fy - 2, 7, 3, 0x000000, 50); Child(p, c, fx, fy, face, step); return; }
            int t = fy - 5;
            if (face == Facing.Up || face == Facing.Down)
            {
                p.R(fx - 3, t, 7, 4, c.Shirt); p.R(fx - 3, t + 3, 7, 1, c.ShirtDark);
                if (face == Facing.Down) p.R(fx - 3, t + 4, 7, 2, c.Pants);
                p.R(fx - 3, t - 5, 7, 5, face == Facing.Down ? c.Skin : c.Hair); p.R(fx - 3, t - 5, 7, 2, c.Hair);
                if (face == Facing.Down) { p.P(fx - 1, t - 2, 0x20232C); p.P(fx + 2, t - 2, 0x20232C); }
            }
            else
            {
                int dir = face == Facing.Right ? 1 : -1;
                p.R(fx - 2, t, 5, 4, c.Shirt); p.R(dir > 0 ? fx + 1 : fx - 4, t + 3, 4, 2, c.Pants);
                p.R(fx - 3, t - 5, 6, 5, c.Skin); p.R(fx - 3, t - 5, 6, 2, c.Hair); p.R(dir > 0 ? fx - 3 : fx + 1, t - 3, 2, 3, c.Hair);
                p.P(dir > 0 ? fx + 1 : fx - 2, t - 2, 0x20232C);
            }
        }

        // ---------- those who watch a game, and those who win it ----------

        static readonly int[] Hops = { 0, 2, 3, 2 };

        // the clothes of somebody indoors, in the light of the moment
        static Look Indoor(int style, int kind)
        {
            Look c = LookOf(style);
            Uniform(c, kind);
            c.ShirtDark = Darker(c.Shirt, 0.78);
            return Shifted(c);
        }

        /// <summary>
        /// Somebody who watches from a seat whose ground is at (fx, fy), facing the viewer. act: 0 sits, 1 jumps up for joy, 2 claps, 3 holds the scarf up over the
        /// head, 4 stands up with the arms up (a wave). The arms are the figure's own: when they go up they leave its sides. scarf: the colour of the side, -1 none.
        /// </summary>
        public static void DrawFan(Px p, int style, int fx, int fy, int act, long ms, int scarf)
        {
            Look c = Indoor(style, 0);
            int cloth = scarf < 0 ? -1 : Pal.Shift(scarf), white = Pal.Shift(0xF6F6F0);
            if (act == 1 || act == 4)
            {
                int hop = act == 1 ? Hops[(ms / 110) % 4] : 0, up = fy - 12 - hop;
                Upright(p, c, fx, up, 4, true, true);
                if (act == 1) p.R(fx - 1, up - 1, 2, 1, Pal.Shift(0x7A2A2A));            // shouting
                if (cloth >= 0) Scarf(p, fx, up, Facing.Down, scarf);
                return;
            }
            int top = fy - 11;                                                            // the top of the body of one who sits
            p.R(fx - 4, top, 8, 6, c.Shirt); p.R(fx - 4, top + 5, 8, 1, c.ShirtDark);
            p.R(fx - 3, top + 6, 6, 2, c.Pants);
            HeadFront(p, c, fx, top - 6);
            if (act == 3 && cloth >= 0)
            {
                // both hands high with the scarf stretched between them, swaying
                int sway = (int)((ms / 330) % 2) * 2 - 1;
                RaisedArm(p, c, fx, top, -1); RaisedArm(p, c, fx, top, 1);
                p.R(fx - 7 + sway, top - 10, 14, 3, cloth); p.R(fx - 7 + sway, top - 9, 14, 1, white);
                p.R(fx - 7 + sway, top - 7, 2, 1, cloth); p.R(fx + 5 + sway, top - 7, 2, 1, cloth);
                return;
            }
            if (cloth >= 0) Scarf(p, fx, top, Facing.Down, scarf);
            if (act == 2 || act == 3)
            {
                // clapping: the hands meet before the chest and part again
                bool together = (ms / 220) % 2 == 0;
                p.R(fx - 5, top + 1, 1, 3, c.ShirtDark); p.R(fx + 4, top + 1, 1, 3, c.ShirtDark);
                if (together) { p.R(fx - 4, top + 3, 3, 1, c.ShirtDark); p.R(fx + 1, top + 3, 3, 1, c.ShirtDark); p.R(fx - 1, top + 1, 2, 3, c.Skin); }
                else { p.R(fx - 6, top + 2, 2, 2, c.Skin); p.R(fx + 4, top + 2, 2, 2, c.Skin); }
                return;
            }
            p.R(fx - 5, top + 1, 1, 4, c.ShirtDark); p.R(fx + 4, top + 1, 1, 4, c.ShirtDark);
            p.P(fx - 5, top + 5, c.Skin); p.P(fx + 4, top + 5, c.Skin);
        }

        /// <summary>Somebody on the floor who jumps with both arms up (a side that has won), in the clothes of a kind, feet at (fx, fy).</summary>
        public static void DrawCheering(Px p, int style, int kind, int fx, int fy, long ms)
        {
            Look c = Indoor(style, kind);
            int top = fy - 8 - Hops[(ms / 120) % 4];
            p.RA(fx - 4, fy - 2, 9, 3, 0x000000, 55);
            Upright(p, c, fx, top, 2, true, true);
            WorkWear(p, kind, fx, top, Facing.Down);
        }

        /// <summary>The referee with the whistle at the mouth and one arm straight up.</summary>
        public static void DrawWhistling(Px p, int style, int fx, int fy)
        {
            Look c = Indoor(style, 13);
            p.RA(fx - 4, fy - 2, 9, 3, 0x000000, 55);
            Upright(p, c, fx, fy - 8, 2, false, true);
            WorkWear(p, 13, fx, fy - 8, Facing.Down);
            p.R(fx - 1, fy - 9, 3, 1, Pal.Shift(0xF2C84A));
        }

        /// <summary>A scarf in the colour of a side round the neck of a body whose top is at the row top, one end hanging.</summary>
        public static void Scarf(Px p, int fx, int top, Facing face, int rgb)
        {
            if (rgb < 0) return;
            int cloth = Pal.Shift(rgb), white = Pal.Shift(0xF6F6F0);
            bool side = face == Facing.Left || face == Facing.Right;
            p.R(fx - 3, top, 6, 2, cloth);
            if (face == Facing.Up) return;
            int at = side ? (face == Facing.Right ? fx : fx - 2) : fx + 1;
            p.R(at, top + 2, 2, 3, cloth); p.R(at, top + 3, 2, 1, white);
        }

        // a body standing and seen from the front: legs of so many rows (the last is the shoe), each arm hanging or raised
        static void Upright(Px p, Look c, int fx, int top, int legs, bool leftUp, bool rightUp)
        {
            p.R(fx - 3, top + 6, 2, legs - 1, c.Pants); p.R(fx + 1, top + 6, 2, legs - 1, c.Pants);
            p.R(fx - 3, top + 5 + legs, 2, 1, c.Shoes); p.R(fx + 1, top + 5 + legs, 2, 1, c.Shoes);
            p.R(fx - 4, top, 8, 6, c.Shirt); p.R(fx - 4, top + 5, 8, 1, c.ShirtDark);
            for (int side = -1; side <= 1; side += 2)
            {
                if (side < 0 ? leftUp : rightUp) { RaisedArm(p, c, fx, top, side); continue; }
                int x = side < 0 ? fx - 5 : fx + 4;
                p.R(x, top + 1, 1, 4, c.ShirtDark); p.P(x, top + 5, c.Skin);
            }
            HeadFront(p, c, fx, top - 6);
        }

        // an arm up from the shoulder, a little outwards, with the hand at its end (side: -1 left, 1 right)
        static void RaisedArm(Px p, Look c, int fx, int top, int side)
        {
            int x = side < 0 ? fx - 5 : fx + 4;
            p.R(x, top - 2, 1, 4, c.ShirtDark);
            p.R(x + side, top - 5, 1, 3, c.ShirtDark);
            p.R(x + side, top - 7, 1, 2, c.Skin);
        }

        /// <summary>Somebody who sits (on a chair or a bench), their seat at (fx, fy). Facing up one sees the back; the chair draws its own back before or after.</summary>
        public static void DrawSeated(Px p, int style, int kind, int fx, int fy, Facing face, long ms)
        {
            Look c = LookOf(style);
            if (kind == 3) { c.Shirt = 0x2A3A6A; c.Pants = 0x1E2233; c.Hair = 0x2B2118; c.Long = false; }
            Uniform(c, kind);
            c.ShirtDark = Darker(c.Shirt, 0.78);
            c.Skin = Pal.Shift(c.Skin); c.Hair = Pal.Shift(c.Hair); c.Shirt = Pal.Shift(c.Shirt); c.ShirtDark = Pal.Shift(c.ShirtDark); c.Pants = Pal.Shift(c.Pants); c.Shoes = Pal.Shift(c.Shoes);
            int top = fy - 7;                                                   // the top of the body
            if (face == Facing.Up || face == Facing.Down)
            {
                p.R(fx - 4, top, 8, 6, c.Shirt); p.R(fx - 4, top + 5, 8, 1, c.ShirtDark);
                bool tap = face == Facing.Down && (ms / 600 + style) % 7 == 0;      // a hand moving on the desk now and then
                p.R(fx - 5, top + 1, 1, 4, c.ShirtDark); p.R(fx + 4, top + 1 - (tap ? 1 : 0), 1, 4, c.ShirtDark);
                if (face == Facing.Down) { p.R(fx - 3, top + 6, 6, 2, c.Pants); HeadFront(p, c, fx, top - 6); p.P(fx - 5, top + 5, c.Skin); p.P(fx + 4, top + 5 - (tap ? 1 : 0), c.Skin); }
                else HeadBack(p, c, fx, top - 6);
                WorkWear(p, kind, fx, top, face);
                if (kind == 5 && face == Facing.Down) { p.R(fx - 1, top, 2, 1, Pal.Shift(0xF4F4F0)); p.R(fx, top + 1, 1, 4, Pal.Shift(0xC0383E)); }
            }
            else
            {
                int dir = face == Facing.Right ? 1 : -1;
                p.R(fx - 3, top, 6, 6, c.Shirt); p.R(fx - 3, top + 5, 6, 1, c.ShirtDark);
                p.R(dir > 0 ? fx : fx - 5, top + 5, 5, 2, c.Pants);
                p.R(fx - 1 + dir, top + 1, 2, 4, c.ShirtDark);
                HeadSide(p, c, fx, top - 6, dir);
                WorkWear(p, kind, fx, top, face);
            }
        }
    }
}
