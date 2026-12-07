// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>What a person can show in a bubble over the head: a feeling as a small picture (no words).</summary>
    enum Emote
    {
        None, Happy, Laugh, Sad, Cry, Angry, Surprised, Doubt, Love, Sleepy, Hungry, Hot, Cold, Sick, Bored, Think,
        Idea, Music, Greet, Thanks, Sorry, Worried, Proud, Shy, Scared
    }

    /// <summary>The shape of the bubble: said, thought or shouted.</summary>
    enum BubbleStyle { Speak, Think, Shout }

    /// <summary>What the feelings are like: which way they lean, how the bubble looks. Pure.</summary>
    static class Emotes
    {
        /// <summary>The feelings can be switched off (the settings menu): nothing is then said and nothing is drawn.</summary>
        public static bool Enabled = true;

        public static int Count { get { return Enum.GetValues(typeof(Emote)).Length - 1; } }

        /// <summary>-1 (a bad feeling) to 1 (a good one).</summary>
        public static double Valence(Emote e)
        {
            switch (e)
            {
                case Emote.Happy: return 0.6;
                case Emote.Laugh: return 0.9;
                case Emote.Love: return 0.9;
                case Emote.Proud: return 0.7;
                case Emote.Music: return 0.6;
                case Emote.Idea: return 0.5;
                case Emote.Thanks: return 0.5;
                case Emote.Greet: return 0.4;
                case Emote.Sad: return -0.6;
                case Emote.Cry: return -0.9;
                case Emote.Angry: return -0.8;
                case Emote.Scared: return -0.7;
                case Emote.Sick: return -0.6;
                case Emote.Worried: return -0.5;
                case Emote.Hungry: case Emote.Hot: case Emote.Cold: case Emote.Bored: return -0.3;
                case Emote.Sleepy: case Emote.Sorry: return -0.2;
                case Emote.Doubt: case Emote.Shy: return -0.1;
                default: return 0;
            }
        }

        public static BubbleStyle StyleOf(Emote e)
        {
            switch (e)
            {
                case Emote.Think: case Emote.Doubt: case Emote.Sleepy: case Emote.Bored: case Emote.Hungry: case Emote.Hot: case Emote.Cold: case Emote.Idea: case Emote.Love: case Emote.Music: case Emote.Sick: case Emote.Worried:
                    return BubbleStyle.Think;
                case Emote.Angry: case Emote.Scared: case Emote.Surprised: case Emote.Laugh:
                    return BubbleStyle.Shout;
                default: return BubbleStyle.Speak;
            }
        }

        /// <summary>The English name of a feeling (for a tooltip, through Loc.T).</summary>
        public static string Name(Emote e)
        {
            switch (e)
            {
                case Emote.Happy: return "happy"; case Emote.Laugh: return "laughing"; case Emote.Sad: return "sad"; case Emote.Cry: return "crying";
                case Emote.Angry: return "angry"; case Emote.Surprised: return "surprised"; case Emote.Doubt: return "wondering"; case Emote.Love: return "fond";
                case Emote.Sleepy: return "sleepy"; case Emote.Hungry: return "hungry"; case Emote.Hot: return "hot"; case Emote.Cold: return "cold";
                case Emote.Sick: return "unwell"; case Emote.Bored: return "bored"; case Emote.Think: return "thinking"; case Emote.Idea: return "has an idea";
                case Emote.Music: return "humming"; case Emote.Greet: return "greeting"; case Emote.Thanks: return "thankful"; case Emote.Sorry: return "sorry";
                case Emote.Worried: return "worried"; case Emote.Proud: return "proud"; case Emote.Shy: return "shy"; case Emote.Scared: return "scared";
                default: return "";
            }
        }
    }
}
