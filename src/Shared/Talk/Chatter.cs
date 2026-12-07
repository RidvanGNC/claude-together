// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>Somebody who can talk: in the office, in a room of a building, in the street. Each place makes its people look like this.</summary>
    interface IChatty
    {
        /// <summary>A number that stays the same for this person.</summary>
        int ChatId { get; }
        double ChatX { get; }
        double ChatY { get; }
        /// <summary>Standing or sitting about, not hurrying anywhere, not busy with something that cannot be interrupted.</summary>
        bool ChatReady { get; }
        Mood ChatMood { get; }
        /// <summary>Shows a feeling in a bubble for so many seconds.</summary>
        void Say(Emote feeling, double seconds);
    }

    /// <summary>What one says to another, as feelings: how a talk begins and what is answered to what. Pure.</summary>
    static class Talk
    {
        /// <summary>The first thing somebody says to somebody next to them, from how they feel.</summary>
        public static Emote Open(Mood m, Dice d)
        {
            if (m.Energy < 0.3 && d.Chance(60)) return Emote.Sleepy;
            if (m.Value > 0.4) return d.Pick(Emote.Happy, Emote.Laugh, Emote.Greet, Emote.Music, Emote.Idea);
            if (m.Value < -0.4) return d.Pick(Emote.Sad, Emote.Angry, Emote.Worried, Emote.Bored, Emote.Sick);
            return d.Pick(Emote.Greet, Emote.Think, Emote.Doubt, Emote.Surprised, Emote.Hungry, Emote.Hot, Emote.Cold, Emote.Greet);
        }

        /// <summary>What is said back to a feeling: good news is met with joy, bad news with care, never with a laugh.</summary>
        public static Emote Answer(Emote said, Mood m, Dice d)
        {
            switch (said)
            {
                case Emote.Happy: case Emote.Laugh: case Emote.Music: return d.Pick(Emote.Laugh, Emote.Happy, Emote.Proud, Emote.Music);
                case Emote.Sad: case Emote.Cry: case Emote.Sick: case Emote.Scared: case Emote.Worried: return m.Cheer > 0.6 && d.Chance(40) ? Emote.Love : d.Pick(Emote.Worried, Emote.Sorry, Emote.Sad);
                case Emote.Angry: return d.Pick(Emote.Surprised, Emote.Sorry, Emote.Doubt, Emote.Worried);
                case Emote.Surprised: return d.Pick(Emote.Surprised, Emote.Doubt, Emote.Laugh);
                case Emote.Doubt: case Emote.Think: return d.Pick(Emote.Idea, Emote.Think, Emote.Doubt);
                case Emote.Idea: return d.Pick(Emote.Surprised, Emote.Happy, Emote.Thanks);
                case Emote.Love: return d.Pick(Emote.Shy, Emote.Happy, Emote.Love);
                case Emote.Greet: return d.Pick(Emote.Greet, Emote.Happy);
                case Emote.Thanks: return d.Pick(Emote.Happy, Emote.Greet);
                case Emote.Sorry: return d.Pick(Emote.Thanks, Emote.Happy);
                case Emote.Proud: return d.Pick(Emote.Happy, Emote.Surprised, Emote.Thanks);
                case Emote.Hungry: return d.Pick(Emote.Hungry, Emote.Happy, Emote.Idea);
                case Emote.Hot: case Emote.Cold: return d.Pick(Emote.Hot == said ? Emote.Hot : Emote.Cold, Emote.Sorry, Emote.Doubt);
                case Emote.Sleepy: case Emote.Bored: return d.Pick(Emote.Sleepy, Emote.Bored, Emote.Doubt);
                case Emote.Shy: return d.Pick(Emote.Happy, Emote.Greet);
                default: return d.Pick(Emote.Greet, Emote.Think);
            }
        }

        /// <summary>How a talk ends: a greeting or a small thanks.</summary>
        public static Emote Goodbye(Mood m, Dice d) { return m.Value >= 0 ? d.Pick(Emote.Greet, Emote.Happy, Emote.Thanks) : Emote.Greet; }
    }

    /// <summary>
    /// Lets the people of one place talk: two who stand near each other and are free start a talk now and then, they take turns showing a feeling in a bubble
    /// (the first from how they feel, the others answering), and the talk ends when one goes away. A pair talks again only after a pause; nobody talks all the time.
    /// </summary>
    sealed class Chatter
    {
        public double Range = 2.4;                 // tiles between two who talk
        public double TurnSeconds = 2.8;           // how long one turn takes
        public double Pause = 100;                 // seconds before the same two talk again
        public double Rest = 30;                   // seconds before somebody talks again at all
        public double Rate = 0.08;                 // the chance per second that two who could talk start to

        sealed class Talking
        {
            public IChatty A, B;
            public int Turn, Turns;
            public double Left;
            public Emote Last;
        }

        readonly List<Talking> talks = new List<Talking>();
        readonly Dictionary<long, double> pairAt = new Dictionary<long, double>();      // when a pair last talked
        readonly Dictionary<int, double> restUntil = new Dictionary<int, double>();
        readonly Dice dice;
        double time;

        public Chatter(int seed) { dice = new Dice(seed, 9301); }

        public int Active { get { return talks.Count; } }

        static long Key(int a, int b) { return a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a; }

        bool In(IChatty who) { foreach (Talking t in talks) if (t.A == who || t.B == who) return true; return false; }

        static double Dist(IChatty a, IChatty b) { double dx = a.ChatX - b.ChatX, dy = a.ChatY - b.ChatY; return Math.Sqrt(dx * dx + dy * dy); }

        /// <summary>Moves time on: the talks go on or end, new ones may begin. <paramref name="members"/> is everybody who may talk now (those who are not there are simply missing).</summary>
        public void Step(IList<IChatty> members, double seconds)
        {
            time += seconds;
            if (!Emotes.Enabled) { talks.Clear(); return; }
            for (int k = talks.Count - 1; k >= 0; k--)
            {
                Talking t = talks[k];
                if (!members.Contains(t.A) || !members.Contains(t.B) || !t.A.ChatReady || !t.B.ChatReady || Dist(t.A, t.B) > Range * 1.35) { End(t, k); continue; }
                t.Left -= seconds;
                if (t.Left > 0) continue;
                if (t.Turn >= t.Turns) { End(t, k); continue; }
                IChatty speaker = t.Turn % 2 == 0 ? t.A : t.B, other = t.Turn % 2 == 0 ? t.B : t.A;
                Emote e = t.Turn == 0 ? Talk.Open(speaker.ChatMood, dice) : t.Turn == t.Turns - 1 ? Talk.Goodbye(speaker.ChatMood, dice) : Talk.Answer(t.Last, speaker.ChatMood, dice);
                speaker.Say(e, TurnSeconds * 0.92);
                t.Last = e; t.Turn++; t.Left = TurnSeconds;
            }
            double chance = 1 - Math.Exp(-Rate * seconds);
            for (int a = 0; a < members.Count; a++)
            {
                IChatty x = members[a];
                if (!x.ChatReady || In(x) || Rested(x)) continue;
                IChatty best = null; double bestD = Range;
                for (int b = a + 1; b < members.Count; b++)
                {
                    IChatty y = members[b];
                    if (!y.ChatReady || In(y) || Rested(y)) continue;
                    double d = Dist(x, y);
                    double since;
                    if (d < bestD && !(pairAt.TryGetValue(Key(x.ChatId, y.ChatId), out since) && time - since < Pause)) { best = y; bestD = d; }
                }
                if (best == null || dice.Next(10000) >= (int)(chance * 10000)) continue;
                Talking t = new Talking();
                t.A = x; t.B = best; t.Turns = 4 + dice.Next(3); t.Left = 0;
                talks.Add(t);
            }
        }

        bool Rested(IChatty who) { double until; return restUntil.TryGetValue(who.ChatId, out until) && time < until; }

        void End(Talking t, int index)
        {
            talks.RemoveAt(index);
            pairAt[Key(t.A.ChatId, t.B.ChatId)] = time;
            restUntil[t.A.ChatId] = time + Rest; restUntil[t.B.ChatId] = time + Rest;
        }
    }
}
