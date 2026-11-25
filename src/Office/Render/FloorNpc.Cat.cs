// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    /// <summary>
    /// How the office cat looks: an orange tabby, drawn from the side (walking, running, sitting, washing, stretching), from the front and
    /// from behind (walking up and down, eating, drinking, the litter box), curled up asleep with little Z's, and sitting on the robot.
    /// </summary>
    static partial class FloorNpc
    {
        const int CatFur = 0xE0903C, CatDark = 0xA9601C, CatLight = 0xF6CF92, CatWhite = 0xF7EEDC, CatEar = 0xE8909A, CatEye = 0x20232C;

        // a rectangle in the cat's own coordinates: x grows forward (to the right when dir is 1), y up is negative
        static void CR(Px p, int fx, int fy, int dir, int x, int y, int w, int h, int c)
        {
            p.R(dir > 0 ? fx + x : fx - x - w, fy + y, w, h, c);
        }

        static void CP(Px p, int fx, int fy, int dir, int x, int y, int c) { CR(p, fx, fy, dir, x, y, 1, 1, c); }

        public static void DrawCat(Px p, Cat c, Robot bot, long ms)
        {
            int fx = FeetX(c.X), fy = FeetY(c.Y);
            int dir = c.Face == Facing.Left ? -1 : 1;
            int step = (int)((ms / (c.Mode == CatMode.Chase ? 110 : 180)) % 2);
            bool vertical = c.Face == Facing.Up || c.Face == Facing.Down;
            switch (c.Mode)
            {
                case CatMode.Sleep: CatSleep(p, fx, fy, ms); return;
                case CatMode.Stretch: p.RA(fx - 7, fy - 1, 15, 3, 0x000000, 50); CatStretch(p, fx, fy, 1, c.Seen); return;
                case CatMode.Sit: p.RA(fx - 5, fy - 1, 11, 3, 0x000000, 50); CatSit(p, fx, fy, dir, vertical, c.Face == Facing.Up, ms, false); return;
                case CatMode.Groom: p.RA(fx - 5, fy - 1, 11, 3, 0x000000, 50); CatSit(p, fx, fy, dir, false, false, ms, true); return;
                case CatMode.Eat:
                case CatMode.Drink: p.RA(fx - 5, fy - 1, 11, 3, 0x000000, 50); CatBend(p, fx, fy, (int)((ms / 260) % 2), c.Mode == CatMode.Drink); return;
                case CatMode.Litter: CatCrouch(p, fx, fy, ms); return;
                case CatMode.Hop:
                    {
                        double t = 1.0 - Math.Max(0.0, c.HopLeft) / 0.45;
                        int lift = (int)Math.Round(Math.Sin(Math.PI * t) * 7);
                        p.RA(fx - 5, fy - 1, 11, 3, 0x000000, 40);
                        CatSide(p, fx, fy - lift, dir, 1, true);
                        return;
                    }
                case CatMode.Ride:
                    {
                        int lift = 0;
                        if (c.HopLeft > 0) lift = (int)Math.Round(Math.Sin(Math.PI * (1.0 - Math.Max(0.0, c.HopLeft) / 0.45)) * 6);
                        CatSit(p, fx, fy - 6 - lift, dir, bot != null && (bot.Face == Facing.Up || bot.Face == Facing.Down), bot != null && bot.Face == Facing.Up, ms, false);
                        return;
                    }
            }
            // walking or running
            p.RA(fx - 5, fy - 1, 11, 3, 0x000000, 50);
            if (vertical) CatFront(p, fx, fy, c.Face == Facing.Up, step, false);
            else CatSide(p, fx, fy, dir, step, c.Mode == CatMode.Chase);
        }

        /// <summary>The cat from the front or behind, walking or sitting.</summary>
        static void CatFront(Px p, int fx, int fy, bool back, int step, bool sit)
        {
            int top = sit ? -9 : -8;
            p.R(fx - 3, fy + top, 6, sit ? 9 : 6, CatFur);
            p.R(fx - 3, fy + top, 1, sit ? 9 : 6, CatLight);
            p.R(fx + 2, fy + top + 1, 1, sit ? 8 : 5, CatDark);
            if (!back) p.R(fx - 1, fy + top + 2, 2, sit ? 6 : 3, CatWhite);
            p.P(fx - 3, fy + top + 3, CatDark); p.P(fx + 2, fy + top + 4, CatDark);
            if (!sit)
            {
                p.R(fx - 3, fy - 2 - step, 2, 2 + step, CatFur);
                p.R(fx + 1, fy - 3 + step, 2, 3 - step, CatFur);
                p.R(fx - 3, fy - 1, 2, 1, CatLight); p.R(fx + 1, fy - 1, 2, 1, CatLight);
            }
            else
            {
                p.R(fx - 2, fy - 1, 2, 1, CatLight); p.R(fx, fy - 1, 2, 1, CatLight);
                p.R(fx + 3, fy - 2, 3, 1, CatFur); p.P(fx + 5, fy - 3, CatDark);
            }
            int h0 = top - 5;                                       // the head
            p.R(fx - 3, fy + h0, 6, 5, CatFur);
            p.R(fx - 3, fy + h0 - 2, 2, 2, CatFur); p.R(fx + 1, fy + h0 - 2, 2, 2, CatFur);
            p.R(fx - 3, fy + h0, 6, 1, CatLight);
            if (!back)
            {
                p.P(fx - 3, fy + h0 - 1, CatEar); p.P(fx + 2, fy + h0 - 1, CatEar);
                p.P(fx - 2, fy + h0 + 2, CatEye); p.P(fx + 1, fy + h0 + 2, CatEye);
                p.P(fx - 1, fy + h0 + 3, CatEar); p.P(fx, fy + h0 + 3, CatEar);
                p.R(fx - 1, fy + h0 + 4, 2, 1, CatWhite);
                p.P(fx, fy + h0, CatDark);
            }
            else
            {
                p.R(fx - 1, fy + h0 + 1, 2, 1, CatDark);
                p.R(fx + 3, fy + top - 2, 1, 6, CatFur);            // the tail stands up behind it
                p.P(fx + 3, fy + top - 3, CatDark);
            }
        }

        /// <summary>The cat from the side (facing dir): walking on four legs, or running with its body stretched.</summary>
        static void CatSide(Px p, int fx, int fy, int dir, int step, bool run)
        {
            int o = run ? 1 : 0;
            CR(p, fx, fy, dir, -6 - o, -7, 11 + o * 2, 4, CatFur);              // the body
            CR(p, fx, fy, dir, -6 - o, -7, 11 + o * 2, 1, CatLight);
            CR(p, fx, fy, dir, -5 - o, -4, 9 + o * 2, 1, CatWhite);
            CP(p, fx, fy, dir, -2, -6, CatDark); CP(p, fx, fy, dir, 0, -7, CatDark); CP(p, fx, fy, dir, 2, -6, CatDark);
            CR(p, fx, fy, dir, 4 + o, -10, 5, 5, CatFur);                         // the head
            CR(p, fx, fy, dir, 4 + o, -10, 5, 1, CatLight);
            CR(p, fx, fy, dir, 4 + o, -12, 2, 2, CatFur); CR(p, fx, fy, dir, 7 + o, -12, 2, 2, CatFur);
            CP(p, fx, fy, dir, 5 + o, -11, CatEar);
            CP(p, fx, fy, dir, 7 + o, -8, CatEye);
            CP(p, fx, fy, dir, 9 + o, -7, CatEar);
            CR(p, fx, fy, dir, -8 - o, -11 + (step == 0 ? 0 : 1), 2, 6, CatFur);   // the tail, up, swaying
            CP(p, fx, fy, dir, -8 - o, -12 + (step == 0 ? 0 : 1), CatDark);
            int a = step == 0 ? 1 : -1;                                           // the legs
            CR(p, fx, fy, dir, 3 + o + a, -3, 2, 3, CatFur); CR(p, fx, fy, dir, -4 - o - a, -3, 2, 3, CatFur);
            CR(p, fx, fy, dir, 1 + o - a, -3, 2, 2, CatDark); CR(p, fx, fy, dir, -2 - o + a, -3, 2, 2, CatDark);
            CR(p, fx, fy, dir, 3 + o + a, -1, 2, 1, CatLight); CR(p, fx, fy, dir, -4 - o - a, -1, 2, 1, CatLight);
        }

        /// <summary>Sitting (from the side, or from the front or behind) or washing itself: a paw goes up to the face.</summary>
        static void CatSit(Px p, int fx, int fy, int dir, bool front, bool back, long ms, bool groom)
        {
            if (front && !groom) { CatFront(p, fx, fy, back, 0, true); return; }
            CR(p, fx, fy, dir, -3, -9, 6, 9, CatFur);
            CR(p, fx, fy, dir, -3, -9, 1, 9, CatDark);
            CR(p, fx, fy, dir, 2, -7, 1, 6, CatWhite);
            CP(p, fx, fy, dir, -1, -6, CatDark); CP(p, fx, fy, dir, 0, -4, CatDark);
            CR(p, fx, fy, dir, -7, -3, 5, 2, CatFur);                              // the tail round its feet
            CR(p, fx, fy, dir, -8, -4, 2, 2, CatDark);
            CR(p, fx, fy, dir, 2, -1, 3, 1, CatLight);
            int tilt = groom ? 2 : 0;
            CR(p, fx, fy, dir, 1, -14 + tilt, 6, 5, CatFur);                       // the head
            CR(p, fx, fy, dir, 1, -14 + tilt, 6, 1, CatLight);
            CR(p, fx, fy, dir, 1, -16 + tilt, 2, 2, CatFur); CR(p, fx, fy, dir, 5, -16 + tilt, 2, 2, CatFur);
            CP(p, fx, fy, dir, 2, -15 + tilt, CatEar);
            if (groom)
            {
                CR(p, fx, fy, dir, 4, -11, 2, 1, CatDark);                         // eyes shut
                bool up = (ms / 260) % 2 == 0;
                CR(p, fx, fy, dir, 5, up ? -12 : -9, 2, up ? 4 : 3, CatLight);       // the paw, up and down along the face
            }
            else
            {
                CP(p, fx, fy, dir, 5, -12, CatEye);
                bool blink = (ms / 250) % 14 == 0;
                if (blink) CR(p, fx, fy, dir, 5, -12, 1, 1, CatFur);
                CP(p, fx, fy, dir, 7, -10, CatEar);
            }
        }

        /// <summary>Stretching: the front low and forward, the back end up (the picture grows over the first moments).</summary>
        static void CatStretch(Px p, int fx, int fy, int dir, double seen)
        {
            int dip = Math.Min(2, (int)(seen * 4));
            CR(p, fx, fy, dir, -7, -9, 3, 7, CatFur);
            CR(p, fx, fy, dir, -4, -8 + dip, 6, 3, CatFur);
            CR(p, fx, fy, dir, -4, -8 + dip, 6, 1, CatLight);
            CR(p, fx, fy, dir, 1, -5 + dip, 6, 3, CatFur);
            CR(p, fx, fy, dir, 6, -3 + dip, 3, 3, CatLight);
            CR(p, fx, fy, dir, 7, -7 + dip, 5, 4, CatFur);
            CR(p, fx, fy, dir, 7, -9 + dip, 2, 2, CatFur); CR(p, fx, fy, dir, 10, -9 + dip, 2, 2, CatFur);
            CP(p, fx, fy, dir, 10, -6 + dip, CatEye); CP(p, fx, fy, dir, 12, -5 + dip, CatEar);
            CR(p, fx, fy, dir, -9, -12, 2, 7, CatFur); CP(p, fx, fy, dir, -9, -13, CatDark);
            CR(p, fx, fy, dir, -7, -2, 2, 2, CatDark);
        }

        /// <summary>Eating or drinking: seen from behind, the head down in the bowl in front of it.</summary>
        static void CatBend(Px p, int fx, int fy, int bob, bool drink)
        {
            p.R(fx - 3, fy - 7, 6, 4, CatFur);                                     // the back, low
            p.R(fx - 3, fy - 7, 6, 1, CatLight);
            p.R(fx + 2, fy - 6, 1, 3, CatDark);
            p.P(fx - 1, fy - 5, CatDark);
            p.R(fx - 3, fy - 3, 2, 3, CatFur); p.R(fx + 1, fy - 3, 2, 3, CatFur);   // the hind legs
            p.R(fx - 3, fy - 1, 2, 1, CatLight); p.R(fx + 1, fy - 1, 2, 1, CatLight);
            p.R(fx - 2, fy - 3, 4, 5 + bob, CatFur);                               // the shoulders, and the head down in the bowl
            p.R(fx - 2, fy + 2 + bob, 4, 3, CatFur);
            p.R(fx - 2, fy + 2 + bob, 4, 1, CatLight);
            p.P(fx - 3, fy + 1 + bob, CatFur); p.P(fx + 2, fy + 1 + bob, CatFur);   // the ears
            p.P(fx - 3, fy + 2 + bob, CatEar); p.P(fx + 2, fy + 2 + bob, CatEar);
            p.R(fx + 3, fy - 7, 3, 1, CatFur); p.P(fx + 5, fy - 8, CatFur); p.P(fx + 5, fy - 9, CatDark);   // the tail curls out to the side
            if (drink && bob == 1) p.P(fx + 3, fy + 4, 0xDDF6FF);
        }

        /// <summary>In the litter box: crouched, seen from behind, with sand flying up now and then.</summary>
        static void CatCrouch(Px p, int fx, int fy, long ms)
        {
            p.R(fx - 3, fy - 5, 6, 4, CatFur);
            p.R(fx - 3, fy - 5, 6, 1, CatLight);
            p.R(fx + 2, fy - 4, 1, 3, CatDark);
            p.R(fx - 2, fy - 9, 4, 4, CatFur);
            p.R(fx - 2, fy - 11, 1, 2, CatFur); p.R(fx + 1, fy - 11, 1, 2, CatFur);
            p.R(fx + 3, fy - 8, 1, 4, CatFur); p.P(fx + 3, fy - 9, CatDark);
            if ((ms / 300) % 3 != 0)
            {
                int k = (int)((ms / 120) % 4);
                p.P(fx - 5 - k / 2, fy - 3 - k, 0xE7D49C); p.P(fx + 5 + k / 2, fy - 2 - k, 0xCDB97F);
            }
        }

        /// <summary>Asleep in its bed: curled up, the tail round the front, breathing, with Z's that float up.</summary>
        static void CatSleep(Px p, int fx, int fy, long ms)
        {
            int br = (int)((ms / 900) % 2);
            p.E(fx - 8, fy - 8 - br, 16, 9 + br, CatFur);
            p.E(fx - 7, fy - 8 - br, 14, 4, CatLight);
            p.P(fx - 4, fy - 6 - br, CatDark); p.P(fx - 1, fy - 7 - br, CatDark); p.P(fx + 2, fy - 6 - br, CatDark);
            p.R(fx - 6, fy - 3, 12, 2, CatDark);                                    // the tail curled round
            p.R(fx + 4, fy - 6, 5, 4, CatFur);                                      // the head, on its paws
            p.R(fx + 4, fy - 6, 1, 1, CatEar); p.R(fx + 8, fy - 6, 1, 1, CatEar);
            p.R(fx + 4, fy - 8, 2, 2, CatFur); p.R(fx + 7, fy - 8, 2, 2, CatFur);
            p.R(fx + 5, fy - 4, 2, 1, CatEye); p.P(fx + 8, fy - 3, CatEar);
            p.R(fx + 5, fy - 2, 4, 1, CatLight);
            for (int k = 0; k < 2; k++)
            {
                double ph = ((ms / 1600.0) + k * 0.5) % 1.0;
                int zx = fx + 9 + (int)Math.Round(ph * 5), zy = fy - 12 - (int)Math.Round(ph * 9);
                PixelFont.Draw(p, "Z", zx, zy, ph < 0.8 ? 0xE8F0FF : 0xA8B8D8);
            }
        }
    }
}
