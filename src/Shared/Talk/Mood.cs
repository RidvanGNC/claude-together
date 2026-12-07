// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    /// <summary>Things that happen to somebody and change how they feel.</summary>
    enum MoodEvent
    {
        Slipped, Soaked, Meal, Hungry, Queued, QueueOver, Goal, Pet, Tea, WorkDone, WorkStart, Waiting, Late, Slept, Friend, Sun, Cold, Hot, Prayed
    }

    /// <summary>
    /// How somebody feels: three habits that come from their number (cheerful, calm, nervous), a feeling that leans good or bad and sinks back to their habit with time,
    /// and the feeling an event left them with, which they show once. Pure and seeded: the same person reacts the same way.
    /// </summary>
    sealed class Mood
    {
        public readonly double Cheer, Calm, Nerve;     // 0 to 1
        public double Value;                           // -1 to 1
        public double Energy = 0.8;                    // 0 (worn out) to 1
        Emote pending = Emote.None;
        readonly Dice dice;

        public Mood(int seed)
        {
            Dice d = new Dice(seed, 7117);
            Cheer = 0.2 + d.Next(81) / 100.0; Calm = 0.1 + d.Next(81) / 100.0; Nerve = 0.1 + d.Next(81) / 100.0;
            Value = Baseline;
            dice = new Dice(seed, 7118);
        }

        /// <summary>Where the feeling sinks back to.</summary>
        public double Baseline { get { return (Cheer - 0.5) * 0.7; } }

        /// <summary>The feeling sinks back to the habit (about a minute and a half) and the energy to the level the hour allows.</summary>
        public void Step(double seconds, double hour)
        {
            double k = 1 - Math.Exp(-seconds / 90.0);
            Value += (Baseline - Value) * k;
            double want = hour >= 23 || hour < 6 ? 0.25 : hour >= 21 ? 0.5 : hour >= 14 && hour < 16 ? 0.6 : 0.85;
            Energy += (want - Energy) * (1 - Math.Exp(-seconds / 600.0));
        }

        double Shift(double by) { Value = Math.Max(-1, Math.Min(1, Value + by)); return Value; }

        /// <summary>Something happened: the feeling moves and the person has something to show.</summary>
        public void Happen(MoodEvent e)
        {
            Emote show = Emote.None;
            switch (e)
            {
                case MoodEvent.Slipped: Shift(-0.35); show = Nerve > 0.55 ? Emote.Shy : Cheer < 0.35 ? Emote.Angry : Emote.Laugh; break;
                case MoodEvent.Soaked: Shift(-0.3); show = Cheer > 0.6 ? Emote.Laugh : Emote.Cold; break;
                case MoodEvent.Meal: Shift(0.3); show = Emote.Happy; break;
                case MoodEvent.Hungry: Shift(-0.15); show = Emote.Hungry; break;
                case MoodEvent.Queued: Shift(-0.2); show = Calm > 0.5 ? Emote.Bored : Emote.Worried; break;
                case MoodEvent.QueueOver: Shift(0.15); show = Emote.Thanks; break;
                case MoodEvent.Goal: Shift(0.4); show = Cheer > 0.5 ? Emote.Laugh : Emote.Happy; break;
                case MoodEvent.Pet: Shift(0.3); show = Emote.Love; break;
                case MoodEvent.Tea: Shift(0.2); show = Emote.Happy; break;
                case MoodEvent.WorkDone: Shift(0.3); show = Emote.Proud; break;
                case MoodEvent.WorkStart: show = Emote.Think; break;
                case MoodEvent.Waiting: Shift(-0.05); show = Calm > 0.6 ? Emote.Doubt : Emote.Worried; break;
                case MoodEvent.Late: Shift(-0.3); show = Emote.Sorry; break;
                case MoodEvent.Slept: Shift(0.1); Energy = Math.Min(1, Energy + 0.2); show = Emote.Sleepy; break;
                case MoodEvent.Friend: Shift(0.25); show = Emote.Greet; break;
                case MoodEvent.Sun: Shift(0.15); show = Emote.Music; break;
                case MoodEvent.Cold: Shift(-0.15); show = Emote.Cold; break;
                case MoodEvent.Hot: Shift(-0.15); show = Emote.Hot; break;
                case MoodEvent.Prayed: Shift(0.1); show = Emote.Thanks; break;
            }
            pending = show;
        }

        /// <summary>The feeling the last event left, once; then nothing.</summary>
        public Emote Take() { Emote e = pending; pending = Emote.None; return e; }

        /// <summary>How they feel now as a picture, when it is strong enough to show (nothing when they are just so-so).</summary>
        public Emote Feeling()
        {
            if (Energy < 0.3) return Emote.Sleepy;
            if (Value > 0.55) return dice.Pick(Emote.Happy, Emote.Music, Emote.Love, Emote.Proud);
            if (Value > 0.3) return dice.Pick(Emote.Happy, Emote.Music);
            if (Value < -0.55) return dice.Pick(Emote.Sad, Emote.Worried, Emote.Angry);
            if (Value < -0.3) return dice.Pick(Emote.Sad, Emote.Bored, Emote.Worried);
            return Emote.None;
        }
    }
}
