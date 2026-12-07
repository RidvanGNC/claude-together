// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// Feelings for people whose way is a pure function of the time (the people of the new places, the walkers of the street): nothing is kept between two pictures.
    /// Two people who are near each other may talk in a slot of the clock (<see cref="Pair"/>: they take turns, the first from how they feel, the others answering),
    /// and now and then somebody shows a feeling alone (<see cref="Solo"/>). The same two people at the same second always say the same things.
    /// </summary>
    static class CrowdChat
    {
        public const double Range = 2.3;           // tiles between two who talk
        public const double Slot = 18;             // seconds of a slot of the clock; a pair may talk once in a slot
        public const double TurnSeconds = 2.8;
        public const int TalkPercent = 30;         // the chance that a pair who are near each other talk in a slot
        public const double SoloEvery = 53;        // seconds between two moments at which somebody may show a feeling alone
        public const double SoloSeconds = 3.2;

        static readonly Dictionary<int, Mood> moods = new Dictionary<int, Mood>();

        /// <summary>A number made from three: the same for the same three, mixed well.</summary>
        public static int Mix(int a, int b, int c)
        {
            unchecked
            {
                uint h = (uint)a * 73856093u ^ (uint)b * 19349663u ^ (uint)c * 83492791u;
                h ^= h >> 15; h *= 0x85EBCA6Bu; h ^= h >> 13; h *= 0xC2B2AE35u; h ^= h >> 16;
                return (int)(h & 0x7FFFFFFF);
            }
        }

        /// <summary>The habit of somebody (cheerful, calm, nervous), from their number.</summary>
        public static Mood MoodOf(int key)
        {
            lock (moods)
            {
                Mood m;
                if (moods.TryGetValue(key, out m)) return m;
                if (moods.Count > 8000) moods.Clear();
                m = new Mood(key); moods[key] = m;
                return m;
            }
        }

        /// <summary>
        /// Whether two people who stand near each other are talking at this second, and then who speaks, what the bubble shows, how long it has been shown and how
        /// long it stays. <paramref name="speaker"/> is one of the two keys.
        /// </summary>
        public static bool Pair(int ka, int kb, double seconds, out int speaker, out Emote feeling, out double age, out double left)
        {
            speaker = 0; feeling = Emote.None; age = 0; left = 0;
            if (!Emotes.Enabled || ka == kb) return false;
            int lo = Math.Min(ka, kb), hi = Math.Max(ka, kb);
            int slot = (int)Math.Floor(seconds / Slot);
            int h = Mix(lo, hi, slot);
            if (h % 100 >= TalkPercent) return false;
            double since = seconds - slot * Slot - (h >> 8) % 3;
            if (since < 0) return false;
            int turns = 4 + (h >> 12) % 2, turn = (int)(since / TurnSeconds);
            if (turn >= turns) return false;
            age = since - turn * TurnSeconds; left = TurnSeconds * 0.92 - age;
            if (left <= 0) return false;
            Dice d = new Dice(h, 9301);
            Emote last = Emote.None, e = Emote.None;
            for (int k = 0; k <= turn; k++)
            {
                Mood m = MoodOf(k % 2 == 0 ? lo : hi);
                e = k == 0 ? Talk.Open(m, d) : k == turns - 1 ? Talk.Goodbye(m, d) : Talk.Answer(last, m, d);
                last = e;
            }
            speaker = turn % 2 == 0 ? lo : hi;
            feeling = e;
            return true;
        }

        /// <summary>Whether somebody shows a feeling by themselves at this second (how the hour feels to them), what it is and for how long.</summary>
        public static bool Solo(int key, double seconds, double hour, out Emote feeling, out double age, out double left)
        {
            feeling = Emote.None; age = 0; left = 0;
            if (!Emotes.Enabled) return false;
            double shifted = seconds + Mix(key, 0, 11) % (int)SoloEvery;
            int window = (int)Math.Floor(shifted / SoloEvery);
            int h = Mix(key, window, 12);
            if (h % 100 >= 28) return false;
            double since = shifted - window * SoloEvery - (h >> 8) % 40;
            if (since < 0 || since >= SoloSeconds) return false;
            age = since; left = SoloSeconds - since;
            Mood m = MoodOf(key);
            Dice d = new Dice(h, 4411);
            hour = ((hour % 24) + 24) % 24;
            if (hour >= 23 || hour < 6) feeling = Emote.Sleepy;
            else if (hour < 9) feeling = m.Cheer > 0.6 ? d.Pick(Emote.Greet, Emote.Happy, Emote.Music) : d.Pick(Emote.Sleepy, Emote.Greet, Emote.Hungry);
            else if (hour >= 11.5 && hour < 13.5) feeling = d.Pick(Emote.Hungry, Emote.Happy, Emote.Idea);
            else if (hour >= 17 && hour < 21) feeling = m.Cheer > 0.5 ? d.Pick(Emote.Music, Emote.Happy, Emote.Love) : d.Pick(Emote.Sleepy, Emote.Bored, Emote.Think);
            else if (m.Nerve > 0.7) feeling = d.Pick(Emote.Worried, Emote.Doubt, Emote.Think);
            else if (m.Cheer > 0.6) feeling = d.Pick(Emote.Happy, Emote.Music, Emote.Laugh);
            else feeling = d.Pick(Emote.Think, Emote.Doubt, Emote.Bored, Emote.Idea);
            return true;
        }

        /// <summary>One bubble to show over somebody.</summary>
        public struct Bubble
        {
            public int Key;
            public Emote Feeling;
            public double Age, Left;
        }

        /// <summary>
        /// The bubbles of a crowd at this second: each pair of people near each other may talk, and anyone not talking may show a feeling alone.
        /// <paramref name="keys"/> are the numbers of the people, <paramref name="x"/> and <paramref name="y"/> where they stand (tiles).
        /// </summary>
        public static void Bubbles(IList<int> keys, IList<double> x, IList<double> y, double seconds, double hour, List<Bubble> into)
        {
            into.Clear();
            if (!Emotes.Enabled) return;
            int n = keys.Count;
            bool[] talking = new bool[n];
            for (int a = 0; a < n; a++)
                for (int b = a + 1; b < n; b++)
                {
                    double dx = x[a] - x[b], dy = y[a] - y[b];
                    if (dx * dx + dy * dy > Range * Range) continue;
                    int who; Emote e; double age, left;
                    if (!Pair(keys[a], keys[b], seconds, out who, out e, out age, out left)) continue;
                    if (talking[a] || talking[b]) continue;
                    talking[a] = talking[b] = true;
                    Bubble bub = new Bubble(); bub.Key = who; bub.Feeling = e; bub.Age = age; bub.Left = left;
                    into.Add(bub);
                }
            for (int a = 0; a < n; a++)
            {
                if (talking[a]) continue;
                Emote e; double age, left;
                if (Solo(keys[a], seconds, hour, out e, out age, out left)) { Bubble bub = new Bubble(); bub.Key = keys[a]; bub.Feeling = e; bub.Age = age; bub.Left = left; into.Add(bub); }
            }
        }
    }
}
