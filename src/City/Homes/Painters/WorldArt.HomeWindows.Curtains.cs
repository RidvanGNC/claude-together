// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // What hangs before the windows of homes: drapes with a net behind them, pleats under a valance, curtains on rings, roller and Roman blinds, slats, a short
    // kitchen curtain, a lace valance and upright strips. Open by day; at night the windows of bedrooms and of some other rooms are closed.
    static partial class WorldArt
    {
        const int CurNone = 0, CurDrapes = 1, CurPleats = 2, CurEyelet = 3, CurRoller = 4, CurSlats = 5, CurRoman = 6, CurCafe = 7, CurLace = 8, CurStrips = 9;

        const int CurOut = 2;                       // how far a curtain hangs before the wall

        /// <summary>Writes onto the plane the curtains hang in, before the wall: c and z are as on the wall.</summary>
        struct CurtainPen
        {
            public WinCanvas C; public bool North;
            int X(int c) { return North ? c - CurOut : c + CurOut; }
            public void Set(int c, int z, int rgb) { C.Set(X(c), z - CurOut, rgb); }
            public void Veil(int c, int z, int rgb, double t) { C.Veil(X(c), z - CurOut, rgb, t); }
            public void Fill(int c0, int c1, int z0, int z1, int rgb) { for (int z = z0; z < z1; z++) for (int c = c0; c < c1; c++) Set(c, z, rgb); }
            public void Across(int c0, int c1, int z, int rgb) { Fill(c0, c1, z, z + 1, rgb); }
        }

        // the tone of a column of folds: a ridge catches the light, the hollow beside it lies in shadow
        static int Fold(Ramp r, int x, int period, bool pale)
        {
            int n = ((x % period) + period) % period;
            int tone = period == 3 ? (n == 0 ? 3 : n == 1 ? 2 : 1) : period == 4 ? (n == 0 ? 2 : n == 1 ? 3 : n == 2 ? 2 : 1) : (n == 0 ? 2 : n == 1 ? 3 : n == 2 ? 3 : n == 3 ? 2 : n == 4 ? 1 : 0);
            if (pale) tone = Math.Max(1, tone);
            return C(r, tone);
        }

        static void Rod(CurtainPen p, int x0, int x1, int z, Ramp r)
        {
            p.Across(x0, x1, z, C(r, 3)); p.Across(x0, x1, z - 1, C(r, 1));
            foreach (int end in new[] { x0 - 2, x1 }) { p.Fill(end, end + 2, z - 1, z + 2, C(r, 2)); p.Set(end, z + 1, C(r, 3)); }
        }

        // how much white a column of a fine net lays over what is behind: nearly none, with a soft fold now and then
        static double NetShade(int x)
        {
            int n = ((x % 7) + 7) % 7;
            return n == 2 ? 0.52 : n == 1 || n == 3 ? 0.30 : n == 5 ? 0.07 : 0.15;
        }

        // a net inside the opening, from z0 up to z1: only over what is there, so it keeps the shape of an arched window
        static void NetInOpening(WinCanvas c, int n, int z0, int z1)
        {
            for (int x = 0; x < n; x++)
                for (int z = z0; z < z1; z++)
                    if (c.Get(x, z) != 0) c.Veil(x, z, C(Ramp.White, 3), z == z0 || z >= z1 - 2 ? 0.6 : NetShade(x));     // a hem below, a gathered head above
        }

        // at a balcony door the net is pushed to the sides, behind the drapes: two narrow straight falls, so that the door and the railing stay clear
        static void NetAside(CurtainPen p, int from, int to, int z0, int z1)
        {
            for (int x = from; x < to; x++)
                for (int z = z0; z < z1; z++)
                {
                    int fold = (x - from) % 3;                                   // ridges white, the hollows a little grey, so it reads on a white frame too
                    p.Veil(x, z, C(Ramp.White, fold == 2 ? 0 : 3), z == z0 ? 0.65 : fold == 0 ? 0.6 : fold == 1 ? 0.36 : 0.3);
                }
        }

        // a short curtain gathered on a rod across the middle of the glass, inside the frame, with a waved hem; the sill stays bare below it
        static void CafeCurtain(WinCanvas c, WinFrame m, WinLook k)
        {
            int rod = m.Z0 + (m.Z1 - m.Z0) / 2 + 1;
            Ramp cloth = k.Cloth == Ramp.Dark ? Ramp.Red : k.Cloth;
            for (int x = 0; x < m.N; x++)
            {
                int fold = x % 6;
                int tone = fold == 0 ? 2 : fold == 1 || fold == 2 ? 3 : fold == 3 ? 2 : fold == 4 ? 1 : 0;
                int hem = m.Z0 + 1 + (fold == 1 || fold == 2 ? 0 : fold == 0 || fold == 3 ? 1 : 2);
                for (int z = hem; z < rod; z++) c.Set(x, z, C(cloth, z == rod - 2 ? Math.Max(0, tone - 1) : tone));
                c.Set(x, hem, C(Ramp.White, fold >= 4 ? 2 : 3));                                        // the lace along the hem
                if (fold < 3) c.Set(x, rod + 1, C(cloth, tone));                                        // the little ruffle over the rod
                c.Veil(x, hem - 1, 0x201810, 0.22);
            }
            c.Across(-1, m.N + 1, rod, C(Ramp.Yellow, 3));
            foreach (int end in new[] { -2, m.N }) { c.Fill(end, end + 2, rod - 1, rod + 2, C(Ramp.Yellow, 2)); c.Set(end, rod + 1, C(Ramp.Yellow, 3)); }
        }

        /// <summary>What hangs inside the opening, behind whatever stands on the sill: the net, the lace and the kitchen curtain.</summary>
        static void CurtainsBehind(WinCanvas c, WinFrame m, WinLook k, bool closed)
        {
            if (m.Balcony || closed) return;
            bool drapes = k.Curtain == CurDrapes || k.Curtain == CurPleats || k.Curtain == CurEyelet;
            if (drapes && k.Sheer) NetInOpening(c, m.N, m.Z0 + 1, m.Z1);                                // it ends at the sill
            if (k.Curtain == CurLace) NetInOpening(c, m.N, m.Z0 + (m.Z1 - m.Z0) / 2, m.Z1);
            if (k.Curtain == CurCafe) CafeCurtain(c, m, k);
        }

        // a tie in a pale colour would be lost against the wall: those are gold
        static Ramp Band(Ramp r) { return r == Ramp.Cream || r == Ramp.White || r == Ramp.Sand ? Ramp.Yellow : r; }

        /// <summary>One drape from the rod to z0: w columns wide at the top, gathered to a waist by a band when it is open. dir is 1 for the left one, -1 for the right.</summary>
        static void Drape(CurtainPen p, int edge, int w, int dir, int z0, int z1, Ramp r, Ramp band, bool tied)
        {
            int waist = z0 + (z1 - z0) * 2 / 5;
            for (int z = z0; z < z1; z++)
            {
                int wide = w;
                if (tied)
                {
                    double up = z > waist ? (z - waist) / (double)Math.Max(1, z1 - waist) : (waist - z) / (double)Math.Max(1, waist - z0);
                    double narrow = Math.Max(3, w * 0.5);
                    wide = (int)Math.Round(narrow + (w - narrow) * Math.Pow(up, 0.7));
                }
                for (int n = 0; n < wide; n++)
                {
                    int x = edge + n * dir;
                    int colour = Fold(r, n * 4 / Math.Max(1, wide) + n * (w - wide) / Math.Max(1, wide) + n, 4, false);
                    if (n == wide - 1) colour = C(r, 0);                                              // the edge of the cloth
                    if (z == z0) colour = C(r, n % 3 == 0 ? 0 : 1);                                   // the hem
                    if (z == z1 - 1) colour = C(r, 1);
                    p.Set(x, z, colour);
                }
                if (tied && (z == waist || z == waist + 1))
                    for (int n = 0; n < wide; n++) p.Set(edge + n * dir, z, C(Band(band), z == waist ? 1 : 3));
            }
            if (tied) p.Set(edge + (int)Math.Round(Math.Max(3, w * 0.5)) * dir, waist, C(Band(band), 1));      // the knot
        }

        static void Curtains(WinCanvas c, WinFrame m, WinLook k, double hour, bool closed)
        {
            int kind = k.Curtain;
            if (kind == CurNone) return;
            CurtainPen p = new CurtainPen(); p.C = c; p.North = m.North;
            int n = m.N;
            int ml = Math.Max(1, m.MarginL), mr = Math.Max(1, m.MarginR);
            int top = m.Z1 + 5;                                                      // the rod, above the casing
            bool toFloor = m.Balcony || k.Floor;
            int bottom = toFloor ? 0 : m.Z0 - 6;
            int x0 = -ml, x1 = n + mr;
            Ramp cloth = k.Cloth, trim = k.Trim;
            // over a balcony door the things that lie in the opening hang from its top and reach down
            int low = m.Balcony ? 3 : m.Z0;

            switch (kind)
            {
                case CurDrapes:
                case CurPleats:
                case CurLace:
                case CurEyelet:
                {
                    bool lace = kind == CurLace, pleats = kind == CurPleats, rings = kind == CurEyelet;
                    if (lace) { bottom = m.Balcony ? 0 : m.Z0 - 4; cloth = Ramp.White; trim = k.Cloth; }
                    if (k.Sheer && !closed && m.Balcony && !lace)
                    {
                        NetAside(p, -1, 6, 1, top - 1);
                        NetAside(p, n - 6, n + 1, 1, top - 1);
                    }
                    if (closed)
                    {
                        int half = (x1 - x0) / 2;
                        for (int z = bottom; z < top; z++)
                            for (int x = x0; x < x1; x++)
                            {
                                int colour = Fold(cloth, x - x0, rings ? 6 : 4, lace);
                                if (x == x0 + half) colour = C(cloth, 0);
                                if (x == x0 + half - 1 || x == x0 + half + 1) colour = C(cloth, lace ? 2 : 3);
                                if (z == bottom) colour = C(cloth, (x - x0) % 3 == 0 ? 0 : 1);
                                p.Set(x, z, colour);
                            }
                    }
                    else
                    {
                        int wl = Math.Min(ml + 5, lace ? 7 : 11), wr = Math.Min(mr + 5, lace ? 7 : 11);
                        Drape(p, x0, wl, 1, bottom, top, cloth, trim, !rings);
                        Drape(p, x1 - 1, wr, -1, bottom, top, cloth, trim, !rings);
                    }
                    if (pleats)
                    {
                        // a valance with pleats and a fringe
                        for (int x = x0 - 1; x < x1 + 1; x++)
                        {
                            int place = ((x - x0 + 1) % 6 + 6) % 6;
                            int drop = place == 0 || place == 5 ? 4 : place == 1 || place == 4 ? 5 : 6;
                            for (int z = top + 1 - drop; z < top + 1; z++) p.Set(x, z, Fold(cloth, x - x0 + 1, 6, false));
                            p.Set(x, top + 1 - drop, C(trim, x % 2 == 0 ? 3 : 1));
                            if (x % 2 == 0) p.Set(x, top - drop, C(trim, 2));
                        }
                        p.Across(x0 - 1, x1 + 1, top + 1, C(Ramp.Wood, 2)); p.Across(x0 - 1, x1 + 1, top + 2, C(Ramp.Wood, 3));
                    }
                    else if (lace)
                    {
                        for (int x = x0; x < x1; x++)
                        {
                            int place = ((x - x0) % 6 + 6) % 6;
                            int drop = place == 0 ? 3 : place == 1 || place == 5 ? 4 : place == 2 || place == 4 ? 5 : 6;
                            for (int z = top - drop; z < top; z++) p.Set(x, z, C(Ramp.White, (x + z) % 4 == 0 ? 1 : 3));
                            p.Set(x, top - drop, C(Ramp.White, 2));
                            if (place == 3) { p.Set(x, top - 3, C(trim, 2)); p.Set(x, top - 5, C(trim, 2)); }
                        }
                        Rod(p, x0, x1, top, Ramp.Wood);
                    }
                    else if (rings)
                    {
                        Rod(p, x0, x1, top, Ramp.Steel);
                        for (int x = x0 + 1; x < x1 - 1; x += 4)
                        {
                            bool onCloth = closed || x < x0 + Math.Min(ml + 5, 11) || x >= x1 - Math.Min(mr + 5, 11);
                            if (!onCloth) continue;
                            p.Set(x, top, C(Ramp.Steel, 0)); p.Set(x + 1, top, C(Ramp.Steel, 0)); p.Set(x, top + 1, C(Ramp.Steel, 3)); p.Set(x + 1, top + 1, C(Ramp.Steel, 3));
                        }
                    }
                    else Rod(p, x0, x1, top, k.Casing == Ramp.Wood ? Ramp.Wood : Ramp.Yellow);
                    break;
                }

                case CurRoller:
                {
                    int head = m.Z1 + 3;
                    double part = closed ? 1.0 : 0.22 + (k.Seed % 3) * 0.13;
                    int end = (int)Math.Round(head - 2 - (head - 2 - low) * part);
                    for (int z = end; z < head - 2; z++)
                        for (int x = -1; x < n + 1; x++)
                        {
                            int colour = C(cloth, 2);
                            if (x == -1) colour = C(cloth, 3);
                            if (x == n) colour = C(cloth, 1);
                            if ((head - z) % 7 == 3) colour = C(trim, 2);                              // woven stripes
                            if (z == head - 3) colour = C(cloth, 1);                                   // in the shadow of the box
                            p.Set(x, z, colour);
                        }
                    p.Across(-1, n + 1, end - 1, C(Ramp.Steel, 3)); p.Across(-1, n + 1, end - 2, C(Ramp.Steel, 1));      // the bottom bar
                    p.Fill(-2, n + 2, head - 2, head + 1, C(cloth, 1)); p.Across(-2, n + 2, head, C(cloth, 3));
                    p.Fill(-3, -2, head - 2, head + 1, C(Ramp.Steel, 2)); p.Fill(n + 2, n + 3, head - 2, head + 1, C(Ramp.Steel, 2));
                    int cord = n - 1;
                    for (int z = low + 3; z < head - 2; z++) p.Set(cord, z, C(Ramp.White, z % 2 == 0 ? 3 : 1));
                    p.Fill(cord - 1, cord + 1, low + 1, low + 3, C(Ramp.Wood, 2));
                    break;
                }

                case CurSlats:
                {
                    int head = m.Z1 + 3;
                    Ramp slat = k.Seed % 3 == 0 ? Ramp.Wood : k.Seed % 3 == 1 ? Ramp.White : trim;
                    int drop = closed ? low : low + (k.Seed / 7 % 2 == 0 ? 0 : (m.Z1 - low) / 3);
                    for (int z = head - 3; z >= drop; z--)
                    {
                        int row = (head - 3 - z) % 3;
                        for (int x = -1; x < n + 1; x++)
                        {
                            if (row == 0) p.Set(x, z, C(slat, 3));
                            else if (row == 1) p.Set(x, z, C(slat, closed ? 2 : 1));
                            else if (closed) p.Set(x, z, C(slat, 1));
                        }
                    }
                    p.Across(-1, n + 1, drop - 1, C(slat, 1));
                    foreach (int x in new[] { 3, n - 4 }) for (int z = drop; z < head - 2; z++) p.Set(x, z, C(slat, 0));     // the ladder tapes
                    p.Fill(-2, n + 2, head - 2, head + 1, C(slat, 2)); p.Across(-2, n + 2, head, C(slat, 3)); p.Across(-2, n + 2, head - 2, C(slat, 0));
                    for (int z = low + 5; z < head - 2; z++) p.Set(1, z, C(Ramp.Steel, 3));                                  // the wand
                    p.Fill(0, 2, low + 3, low + 5, C(Ramp.Steel, 1));
                    break;
                }

                case CurRoman:
                {
                    // wide soft folds that droop between their cords; open, they are stacked under the head
                    int head = m.Z1 + 3;
                    int end = closed ? low + 1 : head - 11;
                    for (int x = -1; x < n + 1; x++)
                    {
                        double across = Math.Max(0, Math.Min(1, (x - 1) / (double)Math.Max(1, n - 3)));
                        int sag = (int)Math.Round(Math.Sin(across * Math.PI) * (closed ? 2.4 : 2.0));
                        for (int z = end - sag; z < head - 1; z++)
                        {
                            int depth = head - 2 - z - sag, tone;
                            if (depth < 0) tone = 2;
                            else if (closed) { int step = depth % 8; tone = step == 0 ? 0 : step == 1 ? 1 : step < 5 ? 2 : step < 7 ? 3 : 2; }
                            else if (depth < 3) tone = depth == 0 ? 1 : 2;                                     // the flat part under the head
                            else { int step = (depth - 3) % 4; tone = step == 0 ? 0 : step == 1 ? 2 : 3; }      // two thick rolls of cloth
                            if (x == -1) tone = Math.Min(3, tone + 1);
                            if (x == n) tone = Math.Max(0, tone - 1);
                            p.Set(x, z, C(cloth, tone));
                        }
                        p.Set(x, end - sag, C(trim, x == n ? 1 : 2));                                   // a bound hem
                        p.Set(x, end - sag - 1, C(cloth, 0));
                    }
                    p.Across(-1, n + 1, head - 1, C(Ramp.Wood, 2)); p.Across(-1, n + 1, head, C(Ramp.Wood, 3));
                    break;
                }

                case CurStrips:
                {
                    int head = m.Z1 + 4;
                    int end = m.Balcony || toFloor ? 1 : m.Z0 - 3;
                    // broad upright slats, each with its lit and shaded edge; open, they are drawn half way back and stand a little apart
                    int first = closed ? x0 : x0 + (x1 - x0) / 2;
                    for (int x = first; x < x1; x++)
                    {
                        int part = (x - first) % 4;
                        if (!closed && part == 3 && x < x1 - 6) continue;                    // the gap between two slats
                        for (int z = end; z < head - 2; z++) p.Set(x, z, C(cloth, part == 0 ? 3 : part == 3 ? 0 : part == 1 ? 2 : 1));
                        if (part == 1) { p.Set(x, end - 1, C(Ramp.Steel, 1)); p.Set(x, end, C(Ramp.Steel, 3)); }                // its weight
                    }
                    p.Fill(x0 - 1, x1 + 1, head - 2, head, C(Ramp.Steel, 2)); p.Across(x0 - 1, x1 + 1, head, C(Ramp.Steel, 3));
                    break;
                }
            }
        }
    }
}
