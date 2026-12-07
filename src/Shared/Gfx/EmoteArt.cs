// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    /// <summary>
    /// The pictures of the feelings (9 by 9 pixels, drawn from letters) and the bubble they sit in: said (a tail), thought (two small circles) or shouted (spikes).
    /// A bubble pops in, bobs a little and shrinks away. Nothing here is a word; a feeling reads from the face or the sign alone.
    /// </summary>
    static class EmoteArt
    {
        public const int Icon = 9, BubbleW = 13, BubbleH = 13;

        static readonly Dictionary<char, int> ink = new Dictionary<char, int>
        {
            { 'k', 0x2A2230 }, { 'y', 0xFFD84A }, { 'Y', 0xE8A91E }, { 'r', 0xE0483C }, { 'R', 0xA82A2A }, { 'b', 0x4A86E0 }, { 'B', 0x2B5BA8 },
            { 'c', 0x7FD8F0 }, { 'w', 0xFFFFFF }, { 'p', 0xFF8FB0 }, { 'g', 0x58C070 }, { 'G', 0x2F8A4A }, { 'o', 0xF39A3A }, { 'n', 0xC98A4B }, { 'N', 0x6A3F22 },
            { 's', 0xB9B3C8 }, { 'v', 0xB58AE0 }
        };

        static readonly string[] disc =
        {
            "..kkkkk..",
            ".kyyyyyk.",
            "kyyyyyyyk",
            "kyyyyyyyk",
            "kyyyyyyyk",
            "kyyyyyyyk",
            "kyyyyyyyk",
            ".kyyyyyk.",
            "..kkkkk.."
        };

        // overlays for a face: eyes (rows 1 to 4), mouths (rows 5 to 7) and extras; '.' leaves what is under it
        static readonly string[] eyesOpen = { ".........", ".........", ".........", "...k.k...", "...k.k...", ".........", ".........", ".........", "........." };
        static readonly string[] eyesJoy = { ".........", ".........", ".........", "..k...k..", ".k.k.k.k.", ".........", ".........", ".........", "........." };
        static readonly string[] eyesLine = { ".........", ".........", ".........", ".........", "..kk.kk..", ".........", ".........", ".........", "........." };
        static readonly string[] eyesWide = { ".........", ".........", ".........", "..kk.kk..", "..kk.kk..", ".........", ".........", ".........", "........." };
        static readonly string[] eyesCross = { ".........", ".........", "..k...k..", "...k.k...", "..k.k.k..", ".........", ".........", ".........", "........." };
        static readonly string[] eyesAside = { ".........", ".........", ".........", "..k..k...", "..k..k...", ".........", ".........", ".........", "........." };
        static readonly string[] browsAngry = { ".........", ".........", "..k...k..", "...k.k...", "...k.k...", ".........", ".........", ".........", "........." };
        static readonly string[] browsSad = { ".........", ".........", "...k.k...", "..k...k..", "...k.k...", ".........", ".........", ".........", "........." };
        static readonly string[] mouthSmile = { ".........", ".........", ".........", ".........", ".........", "..k...k..", "...kkk...", ".........", "........." };
        static readonly string[] mouthGrin = { ".........", ".........", ".........", ".........", ".........", "..kkkkk..", "...krk...", "....r....", "........." };
        static readonly string[] mouthFrown = { ".........", ".........", ".........", ".........", ".........", "...kkk...", "..k...k..", ".........", "........." };
        static readonly string[] mouthFlat = { ".........", ".........", ".........", ".........", ".........", ".........", "...kkk...", ".........", "........." };
        static readonly string[] mouthO = { ".........", ".........", ".........", ".........", "....k....", "...k.k...", "....k....", ".........", "........." };
        static readonly string[] mouthWave = { ".........", ".........", ".........", ".........", ".........", "..k.k.k..", "...k.k...", ".........", "........." };
        static readonly string[] mouthOval = { ".........", ".........", ".........", ".........", "...kkk...", "...kkk...", "...kkk...", ".........", "........." };
        static readonly string[] cheeks = { ".........", ".........", ".........", ".........", ".........", ".pp...pp.", ".........", ".........", "........." };
        static readonly string[] tears = { ".........", ".........", ".........", ".........", ".........", "..c...c..", "..c...c..", ".c.....c.", "........." };
        static readonly string[] sweat = { ".........", ".........", ".......c.", "......ccc", ".......c.", ".........", ".........", ".........", "........." };
        static readonly string[] zed = { ".........", ".....bbb.", ".......b.", "......b..", ".....bbb.", ".........", ".........", ".........", "........." };
        static readonly string[] spark = { ".......w.", "......www", ".......w.", ".........", ".........", ".........", ".........", ".........", "........." };

        // the signs that are not faces
        static readonly string[] heart = { ".........", ".rr...rr.", "rrrr.rrrr", "rprrrrrrr", "rrrrrrrrr", ".rrrrrrr.", "..rrrrr..", "...rrr...", "....r...." };
        static readonly string[] burger = { "..nnnnn..", ".nnwnnwn.", "nnnnnnnnn", "ggggggggg", "rrrrrrrrr", "NNNNNNNNN", "nnnnnnnnn", ".nnnnnnn.", "........." };
        static readonly string[] hot = { "...kkk...", "...kwk...", "...krk...", "...krk...", "...krk...", "..kkrkk..", ".krrrrrk.", ".krrrrrk.", "..kkkkk.." };
        static readonly string[] cold = { "....c....", ".c..c..c.", "..c.c.c..", "...ccc...", "ccccccccc", "...ccc...", "..c.c.c..", ".c..c..c.", "....c...." };
        static readonly string[] bulb = { "..kkkkk..", ".kyyyyyk.", "kyywyyyyk", "kyywyyyyk", "kyyyyyyyk", ".kyyyyyk.", "..kkkkk..", "..ksksk..", "...kkk..." };
        static readonly string[] music = { "...kkkkk.", "...kvvvk.", "...k...k.", "...k...k.", "..kk..kk.", ".kvk.kvk.", ".kkk.kkk.", ".........", "........." };
        static readonly string[] think = { ".........", ".........", ".........", ".........", ".kk.kk.kk", ".kk.kk.kk", ".........", ".........", "........." };
        static readonly string[] doubt = { "..bbbbb..", ".bbbbbbb.", ".bb...bb.", ".....bbb.", "....bbb..", "...bbb...", "...bb....", ".........", "...bb...." };
        static readonly string[] hand = { "..k.k.k..", ".kykykyk.", ".kykykyk.", ".kykykyk.", "kkyyyyyyk", "kyyyyyyyk", ".kyyyyyk.", "..kyyyk..", "...kkk..." };

        static Dictionary<Emote, string[]> art;

        static string[] Face(char body, params string[][] layers)
        {
            char[][] g = new char[Icon][];
            for (int y = 0; y < Icon; y++) g[y] = disc[y].Replace('y', body).ToCharArray();
            foreach (string[] layer in layers)
                for (int y = 0; y < Icon; y++)
                    for (int x = 0; x < Icon; x++)
                        if (layer[y][x] != '.') g[y][x] = layer[y][x];
            string[] rows = new string[Icon];
            for (int y = 0; y < Icon; y++) rows[y] = new string(g[y]);
            return rows;
        }

        static void Build()
        {
            art = new Dictionary<Emote, string[]>();
            art[Emote.Happy] = Face('y', eyesOpen, mouthSmile);
            art[Emote.Laugh] = Face('y', eyesJoy, mouthGrin);
            art[Emote.Thanks] = Face('y', eyesJoy, mouthSmile, cheeks);
            art[Emote.Sad] = Face('y', browsSad, mouthFrown);
            art[Emote.Cry] = Face('y', browsSad, mouthFrown, tears);
            art[Emote.Angry] = Face('o', browsAngry, mouthFrown);
            art[Emote.Surprised] = Face('y', eyesWide, mouthO);
            art[Emote.Sleepy] = Face('y', eyesLine, mouthO, zed);
            art[Emote.Bored] = Face('y', eyesLine, mouthFlat);
            art[Emote.Sick] = Face('g', eyesCross, mouthWave);
            art[Emote.Worried] = Face('y', browsSad, mouthWave, sweat);
            art[Emote.Proud] = Face('y', eyesJoy, mouthSmile, spark);
            art[Emote.Shy] = Face('y', eyesAside, mouthSmile, cheeks);
            art[Emote.Scared] = Face('c', eyesWide, mouthOval, sweat);
            art[Emote.Sorry] = Face('y', browsSad, mouthFlat, sweat);
            art[Emote.Love] = heart; art[Emote.Hungry] = burger; art[Emote.Hot] = hot; art[Emote.Cold] = cold; art[Emote.Idea] = bulb;
            art[Emote.Music] = music; art[Emote.Think] = think; art[Emote.Doubt] = doubt; art[Emote.Greet] = hand;
        }

        /// <summary>The rows of a feeling's picture (9 letters each), for the tests and the sheet.</summary>
        public static string[] Rows(Emote e)
        {
            if (art == null) Build();
            string[] rows;
            return art.TryGetValue(e, out rows) ? rows : null;
        }

        /// <summary>Draws just the picture of a feeling, its top left corner at (x, y), each pixel <paramref name="scale"/> big.</summary>
        public static void DrawIcon(Px p, Emote e, int x, int y, int scale)
        {
            string[] rows = Rows(e);
            if (rows == null) return;
            for (int j = 0; j < Icon; j++)
                for (int i = 0; i < Icon; i++)
                {
                    int rgb;
                    if (ink.TryGetValue(rows[j][i], out rgb)) p.R(x + i * scale, y + j * scale, scale, scale, rgb);
                }
        }

        /// <summary>
        /// Draws a bubble with a feeling in it over a head: <paramref name="cx"/> is the middle and <paramref name="tipY"/> the point of the tail (just over the head).
        /// <paramref name="age"/> is how long it has been there and <paramref name="left"/> how long it will stay, in seconds.
        /// </summary>
        public static void Draw(Px p, Emote e, int cx, int tipY, double age, double left)
        {
            if (e == Emote.None || Rows(e) == null) return;
            BubbleStyle style = Emotes.StyleOf(e);
            bool small = age < 0.1 || left < 0.15;                                // pops in and shrinks away
            int bob = style == BubbleStyle.Think ? (int)Math.Round(Math.Sin(age * 4.0)) : 0;
            int w = small ? 9 : BubbleW, h = small ? 9 : BubbleH;
            int top = tipY - 3 - h + bob, x = cx - w / 2;
            int line = 0x2A2230, fill = 0xFFFFFF;
            // the body: a rounded box
            p.R(x + 1, top, w - 2, h, line); p.R(x, top + 1, w, h - 2, line);
            p.R(x + 1, top + 1, w - 2, h - 2, fill); p.R(x + 2, top + 1, w - 4, h - 2, fill);
            if (style == BubbleStyle.Speak)
            {
                p.R(cx - 1, top + h, 3, 1, line); p.R(cx, top + h + 1, 1, 2, line);
                p.R(cx, top + h - 1, 1, 1, fill); p.R(cx - 1, top + h, 2, 1, fill); p.R(cx, top + h + 1, 1, 1, fill);
            }
            else if (style == BubbleStyle.Think)
            {
                p.R(cx - 1, top + h + 1, 3, 2, line); p.R(cx, top + h + 1, 1, 1, fill);
                p.R(cx + 1, top + h + 3, 1, 1, line);
            }
            else
            {
                foreach (int[] s in new[] { new[] { x - 1, top - 1 }, new[] { x + w, top - 1 }, new[] { x - 1, top + h }, new[] { x + w, top + h } }) p.R(s[0], s[1], 1, 1, line);
                p.R(cx - 1, top + h, 3, 1, line); p.R(cx, top + h + 1, 1, 2, line);
                p.R(cx, top + h, 1, 1, fill);
            }
            if (!small) DrawIcon(p, e, x + 2, top + 2, 1);
        }
    }
}
