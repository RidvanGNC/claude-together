// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // Feelings in the office. A worker has a mood (src/Shared/Talk); what happens to it (a slip, a meal, a queue, finished work) moves the mood and may show a
    // feeling in a bubble above its head, and two free workers who stand near each other talk in feelings. Only the state of an account is used (busy, free,
    // waiting for the user), never what is written in a chat. The talk has a random generator of its own, so the days of the workers do not change.
    sealed partial class Npc : IChatty
    {
        static int madeIds;
        readonly int chatId = ++madeIds;
        public Mood Mood;                   // how the worker feels (made at the first step)
        public Emote Showing = Emote.None;  // the feeling in the bubble now
        public double ShowLeft, ShowAge;    // seconds it is still shown, and how long it has been shown
        internal bool pInit, pBusy, pSlip, pQueue, pLunch, pPray, pDoze, pWait;
        internal Func<Npc, bool> Ready;     // set by the crowd: may this worker talk now

        public int ChatId { get { return chatId; } }
        public double ChatX { get { return X; } }
        public double ChatY { get { return Y; } }
        public bool ChatReady { get { return Ready != null && Ready(this); } }
        public Mood ChatMood { get { return Mood; } }
        public void Say(Emote feeling, double seconds) { Showing = feeling; ShowLeft = seconds; ShowAge = 0; }
    }

    sealed partial class Crowd
    {
        Chatter[] chatters;
        Dice talkDice;
        readonly List<IChatty>[] chatMembers = { new List<IChatty>(), new List<IChatty>() };
        /// <summary>Says whether the chat of an account waits for the user (set by the floor view); null when nobody knows.</summary>
        public Func<string, bool> WaitingOf;

        /// <summary>How long a feeling that an event left is shown.</summary>
        public const double FeelingSeconds = 3.4;

        bool CanTalk(Npc n)
        {
            if (n.Helper || n.Courier || n.Repairman || n.Loader || n.Riding || n.Outside || n.Leaving || n.Walking || n.Dozing) return false;
            if (n.SlipLeft > 0 || n.Meeting != null || n.Praying || n.Queueing || n.Delivery || n.Mopping || n.Picking || n.Cooking) return false;
            if (n.Pose != Pose.Stand && n.Pose != Pose.Sit) return false;
            if (!n.Cleaner && n.Presence == Presence.Busy && n.At != null && n.At.Desk >= 0) return false;      // busy at the desk: working
            return true;
        }

        void StepTalk(double seconds)
        {
            if (chatters == null) { chatters = new Chatter[] { new Chatter(rngSeedForStaff), new Chatter(rngSeedForStaff + 1) }; talkDice = new Dice(rngSeedForStaff, 5521); }
            if (!Emotes.Enabled)
            {
                foreach (Npc n in Npcs) { n.Showing = Emote.None; n.ShowLeft = 0; }
                chatters[0].Step(new List<IChatty>(), seconds); chatters[1].Step(new List<IChatty>(), seconds);
                return;
            }
            double hour = Now == DateTime.MinValue ? 12.0 : Hour;
            chatMembers[0].Clear(); chatMembers[1].Clear();
            foreach (Npc n in Npcs.ToArray())
            {
                if (n.Mood == null) { n.Mood = new Mood((n.Account != null ? Outfitter.SeedOf(n.Account) : 977) * 3 + (n.Helper ? 1 : n.Cleaner ? 2 : 0) + n.Style * 7); n.Ready = CanTalk; }
                n.Mood.Step(seconds, hour);
                n.ShowAge += seconds;
                if (n.ShowLeft > 0) { n.ShowLeft -= seconds; if (n.ShowLeft <= 0) n.Showing = Emote.None; }
                Events(n);
                if (n.ShowLeft <= 0)
                {
                    Emote e = n.Mood.Take();
                    if (e != Emote.None) n.Say(e, FeelingSeconds);
                    else if (CanTalk(n) && talkDice.Next(100000) < (int)(seconds * 1000)) { e = n.Mood.Feeling(); if (e != Emote.None) n.Say(e, FeelingSeconds); }      // about once in a hundred seconds
                }
                else n.Mood.Take();
                if (!n.Helper && !n.Courier && !n.Repairman && !n.Loader && (n.Level == 0 || n.Level == 1)) chatMembers[n.Level].Add(n);
            }
            chatters[0].Step(chatMembers[0], seconds);
            chatters[1].Step(chatMembers[1], seconds);
        }

        // what has just happened to a worker: the change of a flag since the last step
        void Events(Npc n)
        {
            bool busy = n.Presence == Presence.Busy, wait = WaitingOf != null && n.Account != null && !n.Helper && WaitingOf(n.Account);
            if (n.pInit && !n.Helper && !n.Courier && !n.Repairman)
            {
                if (n.pBusy && !busy && n.Presence == Presence.Idle) n.Mood.Happen(MoodEvent.WorkDone);
                else if (!n.pBusy && busy) n.Mood.Happen(MoodEvent.WorkStart);
                else if (!n.pWait && wait) n.Mood.Happen(MoodEvent.Waiting);
                if (!n.pSlip && n.SlipLeft > 0) n.Mood.Happen(MoodEvent.Slipped);
                if (!n.pQueue && n.Queueing) n.Mood.Happen(MoodEvent.Queued);
                if (n.pQueue && !n.Queueing && !n.Leaving) n.Mood.Happen(MoodEvent.QueueOver);
                if (n.pLunch && !n.Lunching && !n.Leaving) n.Mood.Happen(MoodEvent.Meal);
                if (n.pPray && !n.Praying && !n.Leaving) n.Mood.Happen(MoodEvent.Prayed);
                if (!n.pDoze && n.Dozing) n.Mood.Happen(MoodEvent.Slept);
            }
            n.pInit = true; n.pBusy = busy; n.pWait = wait; n.pSlip = n.SlipLeft > 0; n.pQueue = n.Queueing; n.pLunch = n.Lunching; n.pPray = n.Praying; n.pDoze = n.Dozing;
        }
    }
}
