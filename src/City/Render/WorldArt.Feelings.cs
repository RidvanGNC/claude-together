// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // Feelings in bubbles over the people of the street and of the new places (the people of the office and of the rooms have their own, see Crowd.Talk.cs and
    // InteriorLife). The people here move as pure functions of the time, so what they say is one too (src/Shared/Talk/CrowdChat.cs): nothing is kept between pictures.
    // The bubbles are drawn on the picture itself, like the speech bubbles of the places, so they stay the same size whatever the zoom.
    static partial class WorldArt
    {
        /// <summary>Somebody seen this picture: a number that stays theirs, where they stand (tiles), and on the map the point over their head (pixels, for the street).</summary>
        struct Head
        {
            public int Key;
            public double I, J;
            public int Sx, Sy;
            public Head(int key, double i, double j, int sx, int sy) { Key = key; I = i; J = j; Sx = sx; Sy = sy; }
        }

        static readonly List<Head> annexHeads = new List<Head>();
        static readonly List<Head> cityHeads = new List<Head>();
        static readonly List<int> chatKeys = new List<int>();
        static readonly List<double> chatX = new List<double>(), chatY = new List<double>();
        static readonly List<CrowdChat.Bubble> chatOut = new List<CrowdChat.Bubble>();

        /// <summary>The talk of the people in the list: each bubble comes with the head it belongs to.</summary>
        static void Feel(List<Head> heads, double seconds, double hour, Action<Head, CrowdChat.Bubble> draw)
        {
            if (!Emotes.Enabled || heads.Count == 0) return;
            chatKeys.Clear(); chatX.Clear(); chatY.Clear();
            foreach (Head h in heads) { chatKeys.Add(h.Key); chatX.Add(h.I); chatY.Add(h.J); }
            CrowdChat.Bubbles(chatKeys, chatX, chatY, seconds, hour, chatOut);
            foreach (CrowdChat.Bubble b in chatOut)
            {
                int at = chatKeys.IndexOf(b.Key);
                if (at >= 0) draw(heads[at], b);
            }
        }

        // the people of the new places: the bubbles are put on the picture over each head
        static void AnnexFeelings(Px p, AnimFrame f, Rectangle clip, int ox, int oy, double z, double seconds)
        {
            if (annexSheet != null && annexSheet.Id == "church") { annexHeads.Clear(); return; }          // the church and the cemetery keep to calm behaviour: no bubbles
            Feel(annexHeads, seconds, f.Hour, delegate(Head h, CrowdChat.Bubble b)
            {
                int x = clip.X + (int)Math.Round((ox + (h.I - h.J) * Iso.HW) * z), y = clip.Y + (int)Math.Round((oy + (h.I + h.J) * Iso.HH - 16) * z);
                if (x < clip.X - 10 || x > clip.Right + 10 || y < clip.Y || y > clip.Bottom + 20) return;
                EmoteArt.Draw(p, b.Feeling, x, y, b.Age, b.Left);
            });
        }

        // the people of the street
        static void CityFeelings(Px p, AnimFrame f)
        {
            Feel(cityHeads, f.Epoch / 1000.0, f.Hour, delegate(Head h, CrowdChat.Bubble b)
            {
                Rectangle r = ToPicture(h.Sx, h.Sy, 1, 1);
                EmoteArt.Draw(p, b.Feeling, r.X, r.Y, b.Age, b.Left);
            });
            cityHeads.Clear();
        }
    }
}
