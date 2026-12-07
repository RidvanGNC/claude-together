// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// Feelings in bubbles: the feelings, the mood, the answers and the talks of people near each other.
static class TalkTests
{
    sealed class Person : IChatty
    {
        public int Id; public double X, Y; public bool Ready = true; public Mood Mood;
        public Emote Shown; public double Left; public int Said; public double Spoken; public List<Emote> Log = new List<Emote>();
        public int ChatId { get { return Id; } }
        public double ChatX { get { return X; } }
        public double ChatY { get { return Y; } }
        public bool ChatReady { get { return Ready; } }
        public Mood ChatMood { get { return Mood; } }
        public void Say(Emote feeling, double seconds) { Shown = feeling; Left = seconds; Said++; Spoken += seconds; Log.Add(feeling); }
        public Person(int id, double x, double y) { Id = id; X = x; Y = y; Mood = new Mood(id * 17 + 3); }
    }

    public static void Run(Action<bool, string> Check)
    {
        Feelings(Check);
        Moods(Check);
        Answers(Check);
        Talks(Check);
        Office(Check);
    }

    static void Feelings(Action<bool, string> Check)
    {
        bool ok = Emotes.Count == 24, named = true, range = true;
        foreach (Emote e in (Emote[])Enum.GetValues(typeof(Emote)))
        {
            if (e == Emote.None) continue;
            if (Emotes.Name(e) == "") named = false;
            double v = Emotes.Valence(e);
            if (v < -1 || v > 1) range = false;
        }
        Check(ok && named && range, "talk: there are 24 feelings, each with a name and a lean between bad and good");
        Check(Emotes.StyleOf(Emote.Angry) == BubbleStyle.Shout && Emotes.StyleOf(Emote.Think) == BubbleStyle.Think && Emotes.StyleOf(Emote.Greet) == BubbleStyle.Speak, "talk: shouted, thought and said feelings have their own bubbles");
    }

    static void Moods(Action<bool, string> Check)
    {
        Mood a = new Mood(5), b = new Mood(5), c = new Mood(6);
        a.Happen(MoodEvent.Slipped); b.Happen(MoodEvent.Slipped);
        Check(a.Value == b.Value && a.Take() == b.Take() && a.Cheer == b.Cheer && (a.Cheer != c.Cheer || a.Calm != c.Calm), "talk: the same person always reacts the same way, and people differ");
        a.Happen(MoodEvent.Meal);
        Emote first = a.Take();
        Check(first == Emote.Happy && a.Take() == Emote.None, "talk: what an event leaves one with is shown once");
        bool every = true;
        foreach (MoodEvent e in (MoodEvent[])Enum.GetValues(typeof(MoodEvent)))
        {
            Mood m = new Mood(11);
            m.Happen(e);
            if (m.Take() == Emote.None) every = false;
        }
        Check(every, "talk: every event gives a feeling to show");
        Mood s = new Mood(21); double low = s.Baseline;
        s.Happen(MoodEvent.Slipped); s.Happen(MoodEvent.Slipped);
        double down = s.Value;
        for (int k = 0; k < 600; k++) s.Step(1, 12);
        Check(down < low - 0.3 && Math.Abs(s.Value - low) < 0.05, "talk: a bad moment passes and the feeling sinks back to the habit");
        Mood night = new Mood(3);
        for (int k = 0; k < 4000; k++) night.Step(1, 2);
        Mood day = new Mood(3);
        for (int k = 0; k < 4000; k++) day.Step(1, 11);
        Check(night.Energy < 0.35 && day.Energy > 0.75 && night.Feeling() == Emote.Sleepy, "talk: at night people are sleepy and by day they are not");
    }

    static void Answers(Action<bool, string> Check)
    {
        Dice d = new Dice(1, 2);
        Mood cheerful = new Mood(1);
        bool kind = true, glad = true;
        Emote[] bad = { Emote.Sad, Emote.Cry, Emote.Sick, Emote.Scared, Emote.Worried, Emote.Angry };
        for (int k = 0; k < 300; k++)
            foreach (Emote e in bad)
            {
                Emote r = Talk.Answer(e, cheerful, d);
                if (r == Emote.Laugh || r == Emote.Happy || r == Emote.Music || r == Emote.Proud) kind = false;
            }
        for (int k = 0; k < 300; k++)
            foreach (Emote e in new[] { Emote.Happy, Emote.Laugh, Emote.Music })
                if (Emotes.Valence(Talk.Answer(e, cheerful, d)) < 0) glad = false;
        Check(kind, "talk: bad news is never met with a laugh");
        Check(glad, "talk: good news is met with something good");
        bool all = true;
        foreach (Emote e in (Emote[])Enum.GetValues(typeof(Emote)))
            if (e != Emote.None && Talk.Answer(e, cheerful, d) == Emote.None) all = false;
        Check(all && Talk.Open(cheerful, d) != Emote.None && Talk.Goodbye(cheerful, d) != Emote.None, "talk: every feeling has an answer, and a talk can begin and end");
    }

    static void Talks(Action<bool, string> Check)
    {
        Emotes.Enabled = true;
        // two next to each other talk, take turns and stop
        Chatter c = new Chatter(4);
        Person a = new Person(1, 5, 5), b = new Person(2, 6, 5);
        List<IChatty> both = new List<IChatty> { a, b };
        double began = -1, ended = -1;
        for (int k = 0; k < 4000; k++)
        {
            c.Step(both, 0.1);
            if (began < 0 && c.Active > 0) began = k * 0.1;
            if (began >= 0 && ended < 0 && c.Active == 0) ended = k * 0.1;
        }
        Check(began >= 0 && began < 200 && a.Said >= 2 && b.Said >= 2, "talk: two people next to each other begin to talk, and each says something");
        Check(a.Log.Count > 0 && Math.Abs(a.Said - b.Said) <= 1 && ended > began, "talk: they take turns and the talk ends");

        // apart: never
        Chatter far = new Chatter(4);
        Person p = new Person(1, 0, 0), q = new Person(2, 20, 0);
        List<IChatty> apart = new List<IChatty> { p, q };
        for (int k = 0; k < 6000; k++) far.Step(apart, 0.1);
        Check(p.Said == 0 && q.Said == 0, "talk: people far from each other never talk");

        // one walks off in the middle
        Chatter cut = new Chatter(9);
        Person r1 = new Person(1, 0, 0), r2 = new Person(2, 1, 0);
        List<IChatty> pair = new List<IChatty> { r1, r2 };
        bool left = false;
        for (int k = 0; k < 6000 && !left; k++)
        {
            cut.Step(pair, 0.1);
            if (cut.Active > 0) { r2.Ready = false; cut.Step(pair, 0.1); left = cut.Active == 0; }
        }
        Check(left, "talk: when one of them goes away the talk ends at once");

        // the same pair does not talk twice in a row, and nobody talks all the time
        Chatter crowd = new Chatter(2);
        List<IChatty> people = new List<IChatty>(); List<Person> all = new List<Person>();
        for (int k = 0; k < 24; k++) { Person x = new Person(100 + k, (k % 6) * 1.3, (k / 6) * 1.3); all.Add(x); people.Add(x); }
        double total = 3600;
        for (double t = 0; t < total; t += 0.2) crowd.Step(people, 0.2);
        double most = 0, sum = 0;
        foreach (Person x in all) { most = Math.Max(most, x.Spoken); sum += x.Spoken; }
        Check(sum > 0 && most / total < 0.4 && sum / all.Count / total < 0.25, "talk: in a crowd they talk now and then, never all the time (" + (sum / all.Count / total).ToString("0.00") + " of the time)");

        // the same seed gives the same talk
        Chatter c1 = new Chatter(77), c2 = new Chatter(77);
        Person m1 = new Person(1, 0, 0), m2 = new Person(2, 1, 0), n1 = new Person(1, 0, 0), n2 = new Person(2, 1, 0);
        List<IChatty> l1 = new List<IChatty> { m1, m2 }, l2 = new List<IChatty> { n1, n2 };
        for (int k = 0; k < 3000; k++) { c1.Step(l1, 0.1); c2.Step(l2, 0.1); }
        bool same = m1.Log.Count == n1.Log.Count && m2.Log.Count == n2.Log.Count && m1.Log.Count > 0;
        for (int k = 0; same && k < m1.Log.Count; k++) if (m1.Log[k] != n1.Log[k]) same = false;
        Check(same, "talk: the same seed gives the same talk");

        // switched off, nobody says anything
        Emotes.Enabled = false;
        Chatter off = new Chatter(4);
        Person o1 = new Person(1, 0, 0), o2 = new Person(2, 1, 0);
        List<IChatty> offPair = new List<IChatty> { o1, o2 };
        for (int k = 0; k < 4000; k++) off.Step(offPair, 0.1);
        Emotes.Enabled = true;
        Check(o1.Said == 0 && o2.Said == 0 && off.Active == 0, "talk: with the feelings switched off nobody says anything");
    }
    static void Office(Action<bool, string> Check)
    {
        Layout fw = FloorPlan.Build(), up = FloorPlan.BuildUpper();
        string[] names = { "a", "b", "c", "d", "e", "f" };
        Dictionary<string, Presence> idle = new Dictionary<string, Presence>();
        Dictionary<string, int> desks = new Dictionary<string, int>();
        for (int i = 0; i < names.Length; i++) { idle[names[i]] = Presence.Idle; desks[names[i]] = i; }
        Crowd c = new Crowd(fw, up, 31);
        c.AutoClock = true; c.Now = new DateTime(2026, 12, 7, 10, 0, 0);
        int shown = 0, bubbles = 0, badLeft = 0;
        Dictionary<Npc, Emote> last = new Dictionary<Npc, Emote>();
        bool jumped = false; double lx = 0, ly = 0;
        for (int k = 0; k < 20 * 900; k++)
        {
            c.Update(0.05, idle, desks, null);
            foreach (Npc n in c.Npcs)
            {
                if (n.Showing != Emote.None) { shown++; if (n.ShowLeft <= 0) badLeft++; Emote o; if (!last.TryGetValue(n, out o) || o != n.Showing) bubbles++; }
                last[n] = n.Showing;
            }
        }
        Check(c.Npcs.Count >= 6 && bubbles > 5 && badLeft == 0, "talk: workers of the office show feelings in bubbles over a day (" + bubbles + " bubbles)");

        // the same day gives the same bubbles, and switching them off shows none
        Crowd d1 = new Crowd(fw, up, 31), d2 = new Crowd(fw, up, 31);
        d1.AutoClock = d2.AutoClock = true; d1.Now = d2.Now = new DateTime(2026, 12, 7, 10, 0, 0);
        int diff = 0;
        for (int k = 0; k < 20 * 300; k++)
        {
            d1.Update(0.05, idle, desks, null); d2.Update(0.05, idle, desks, null);
            for (int i = 0; i < d1.Npcs.Count && i < d2.Npcs.Count; i++) if (d1.Npcs[i].Showing != d2.Npcs[i].Showing || Math.Abs(d1.Npcs[i].X - d2.Npcs[i].X) > 1e-9) diff++;
        }
        Check(diff == 0, "talk: the same seed gives the same day in the office, feelings included");
        Emotes.Enabled = false;
        Crowd e1 = new Crowd(fw, up, 31);
        e1.AutoClock = true; e1.Now = new DateTime(2026, 12, 7, 10, 0, 0);
        int any = 0;
        for (int k = 0; k < 20 * 300; k++) { e1.Update(0.05, idle, desks, null); foreach (Npc n in e1.Npcs) if (n.Showing != Emote.None) any++; }
        Emotes.Enabled = true;
        Check(any == 0, "talk: with the feelings switched off no worker shows one");

        // a worker who slips shows a feeling at once
        Crowd s = new Crowd(fw, up, 9);
        s.AutoClock = true; s.Now = new DateTime(2026, 12, 7, 10, 0, 0);
        s.Update(0.05, idle, desks, null);
        Npc w = s.Find("a");
        for (int k = 0; k < 40; k++) s.Update(0.05, idle, desks, null);
        w.ShowLeft = 0; w.Showing = Emote.None;
        w.SlipLeft = 2.6;
        s.Update(0.05, idle, desks, null);
        Check(w.Showing != Emote.None && w.ShowLeft > 0, "talk: a worker who slips shows how it feels");
        foreach (Npc n in c.Npcs) if (jumped) lx = ly;
    }
}
