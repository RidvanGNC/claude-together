// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Drawing;

namespace ClaudeTogether
{
    // People in the mosque: men (some with a prayer cap), women with a headscarf and a long coat, the imam in a dark robe and a white turban, the caller in a green one; in
    // socks once their shoes are off; standing, bowing, prostrate, kneeling and sitting. They are drawn calmly and plainly.
    static partial class FloorNpc
    {
        static readonly int[] Scarves = { 0xE8E0D0, 0x8A6A9A, 0x4A7A8A, 0xB86A6A, 0x6A8A5A, 0x3A4A6A, 0xC8A878 };
        static readonly int[] Coats = { 0x6A5A7A, 0x3A5A6A, 0x7A5A4A, 0x4A5A4A, 0x38405A, 0x8A7A68 };

        /// <summary>Somebody in the mosque at (fx, fy), the middle of the feet. kind: 0 a man, 1 a woman, 2 the imam, 3 the caller. posture as in <see cref="Posture"/>.</summary>
        public static void DrawWorshipper(Px p, int style, int kind, int fx, int fy, Facing face, int step, Posture posture, bool socks, long ms)
        {
            Look c = LookOf(style);
            int cover = -1, band = -1;                                       // the head covering and the band of a turban
            if (kind == 1) { c.Shirt = Coats[(style >> 11) % Coats.Length]; c.Pants = Darker(c.Shirt, 0.82); cover = Scarves[(style >> 5) % Scarves.Length]; c.Long = false; }
            else if (kind == 2) { c.Shirt = 0x26282E; c.Pants = 0x1E2026; c.Hair = 0x2B2118; c.Long = false; cover = 0xF6F4EE; band = 0xB89A4A; }
            else if (kind == 3) { c.Shirt = 0x1E5A40; c.Pants = 0x184632; c.Long = false; cover = 0xF0EEE6; }
            else { c.Long = false; if (((style >> 12) & 1) == 0) cover = ((style >> 13) & 1) == 0 ? 0xF0EEE6 : 0x38404A; }
            if (socks) c.Shoes = ((style >> 9) & 1) == 0 ? 0xD8D4CA : 0x5A5E68;
            c.ShirtDark = Darker(c.Shirt, 0.78);
            c = Shifted(c);
            if (cover >= 0) cover = Pal.Shift(cover);
            if (band >= 0) band = Pal.Shift(band);
            p.RA(fx - 4, fy - 2, 9, 3, 0x000000, 45);

            if (posture == Posture.None)
            {
                Standing(p, c, fx, fy, face, step, Pose.Stand, 0);
                int top = fy - 8 - ((step == 1 || step == 3) ? 1 : 0);
                if (kind != 0) { if (face == Facing.Up || face == Facing.Down) p.R(fx - 4, top + 3, 8, 4, c.Shirt); else p.R(fx - 3, top + 3, 6, 4, c.Shirt); }        // the long robe
                Covering(p, c, kind, cover, band, fx, top - 6, face);
                return;
            }
            if (face == Facing.Up) { FromBehind(p, c, kind, cover, band, fx, fy, posture); return; }
            if (face == Facing.Down)
            {
                bool up = posture == Posture.Standing;
                int top = up ? fy - 8 : fy - 7;
                if (up) { p.R(fx - 3, fy - 2, 2, 2, c.Shoes); p.R(fx + 1, fy - 2, 2, 2, c.Shoes); p.R(fx - 4, top, 8, 7, c.Shirt); }
                else { p.R(fx - 5, fy - 3, 10, 3, c.Pants); p.R(fx - 5, fy - 1, 3, 1, c.Shoes); p.R(fx + 2, fy - 1, 3, 1, c.Shoes); p.R(fx - 4, top, 8, 5, c.Shirt); }
                p.R(fx - 5, top + 1, 1, 4, c.ShirtDark); p.R(fx + 4, top + 1, 1, 4, c.ShirtDark);
                if (kind == 2) p.R(fx - 1, top, 2, 5, Pal.Shift(0xE8E4D8));
                HeadFront(p, c, fx, top - 6);
                Covering(p, c, kind, cover, band, fx, top - 6, face);
                return;
            }
            // from the side: sitting on the floor, the legs folded in front
            int dir = face == Facing.Right ? 1 : -1, t = fy - 7;
            p.R(dir > 0 ? fx - 3 : fx - 5, fy - 3, 8, 3, c.Pants); p.R(dir > 0 ? fx + 3 : fx - 5, fy - 1, 2, 1, c.Shoes);
            p.R(fx - 3, t, 6, 5, c.Shirt); p.R(fx - 3, t + 4, 6, 1, c.ShirtDark);
            p.R(dir > 0 ? fx + 1 : fx - 3, t + 2, 3, 2, c.ShirtDark); p.P(dir > 0 ? fx + 4 : fx - 4, t + 3, c.Skin);
            HeadSide(p, c, fx, t - 6, dir);
            Covering(p, c, kind, cover, band, fx, t - 6, face);
        }

        // at prayer, seen from behind: the one at prayer faces the niche, away from the viewer
        static void FromBehind(Px p, Look c, int kind, int cover, int band, int fx, int fy, Posture posture)
        {
            switch (posture)
            {
                case Posture.Standing:                                       // upright, the hands folded in front
                    p.R(fx - 3, fy - 2, 2, 2, c.Shoes); p.R(fx + 1, fy - 2, 2, 2, c.Shoes);
                    p.R(fx - 4, fy - 9, 8, 7, c.Shirt); p.R(fx - 4, fy - 3, 8, 1, c.ShirtDark);
                    p.R(fx - 5, fy - 8, 1, 4, c.ShirtDark); p.R(fx + 4, fy - 8, 1, 4, c.ShirtDark);
                    HeadBack(p, c, fx, fy - 15); Covering(p, c, kind, cover, band, fx, fy - 15, Facing.Up);
                    break;
                case Posture.Bowing:                                         // the back level, the head ahead (up and to the right)
                    p.R(fx - 3, fy - 2, 2, 2, c.Shoes); p.R(fx + 1, fy - 2, 2, 2, c.Shoes);
                    p.R(fx - 3, fy - 5, 6, 3, c.Pants);
                    p.R(fx - 3, fy - 9, 8, 4, c.Shirt); p.R(fx - 3, fy - 6, 8, 1, c.ShirtDark);
                    p.R(fx - 4, fy - 7, 1, 4, c.ShirtDark); p.R(fx + 5, fy - 7, 1, 3, c.ShirtDark);
                    HeadBack(p, c, fx + 3, fy - 13); Covering(p, c, kind, cover, band, fx + 3, fy - 13, Facing.Up);
                    break;
                case Posture.Prostrate:                                      // on knees and hands, the forehead on the carpet ahead
                    p.R(fx - 5, fy - 2, 3, 2, c.Shoes); p.R(fx - 1, fy - 1, 3, 1, c.Shoes);
                    p.R(fx - 4, fy - 5, 8, 4, c.Pants);
                    p.R(fx - 2, fy - 7, 8, 5, c.Shirt); p.R(fx - 2, fy - 3, 8, 1, c.ShirtDark);
                    p.R(fx - 3, fy - 4, 1, 3, c.ShirtDark); p.R(fx + 6, fy - 5, 1, 3, c.ShirtDark);
                    HeadBack(p, c, fx + 5, fy - 9); Covering(p, c, kind, cover, band, fx + 5, fy - 9, Facing.Up);
                    break;
                default:                                                     // kneeling, sitting on the heels; at the greeting the head turns
                    p.R(fx - 4, fy - 2, 8, 2, c.Shoes); p.R(fx - 4, fy - 4, 8, 2, c.Pants);
                    p.R(fx - 4, fy - 9, 8, 6, c.Shirt); p.R(fx - 4, fy - 4, 8, 1, c.ShirtDark);
                    p.R(fx - 5, fy - 7, 1, 4, c.ShirtDark); p.R(fx + 4, fy - 7, 1, 4, c.ShirtDark);
                    if (posture == Posture.GreetRight) { HeadSide(p, c, fx, fy - 15, 1); Covering(p, c, kind, cover, band, fx, fy - 15, Facing.Right); }
                    else if (posture == Posture.GreetLeft) { HeadSide(p, c, fx, fy - 15, -1); Covering(p, c, kind, cover, band, fx, fy - 15, Facing.Left); }
                    else { HeadBack(p, c, fx, fy - 15); Covering(p, c, kind, cover, band, fx, fy - 15, Facing.Up); }
                    break;
            }
        }

        // the cap, the turban or the headscarf over a head whose top is at the row top
        static void Covering(Px p, Look c, int kind, int cover, int band, int fx, int top, Facing face)
        {
            if (cover < 0) return;
            int shade = Darker(cover, 0.84);
            if (kind == 1)
            {
                p.R(fx - 4, top - 1, 8, 4, cover);
                if (face == Facing.Up) { p.R(fx - 4, top + 3, 8, 3, cover); p.R(fx - 3, top + 6, 6, 2, shade); }
                else if (face == Facing.Down) { p.R(fx - 4, top + 3, 1, 4, cover); p.R(fx + 3, top + 3, 1, 4, cover); p.R(fx - 3, top + 6, 6, 2, shade); }
                else { int back = face == Facing.Right ? fx - 4 : fx + 1; p.R(back, top + 2, 3, 5, cover); p.R(back, top + 6, 4, 2, shade); }
                return;
            }
            p.R(fx - 3, top - 1, 6, 2, cover);
            if (kind == 2) { p.R(fx - 4, top - 2, 8, 3, cover); p.R(fx - 3, top - 4, 6, 2, band); p.R(fx - 4, top + 1, 8, 1, shade); }
            else p.R(fx - 3, top + 1, 6, 1, shade);
        }
    }
}
