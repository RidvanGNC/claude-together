// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// The people of the city: the three bodies, their poses and the figures built from them.
static class PeopleTests
{
    public static void Run(Action<bool, string> Check)
    {
        Bodies(Check);
        Poses(Check);
        Walking(Check);
        Ways(Check);
        Figures(Check);
        Clothes(Check);
        Engine(Check);
        Keeping(Check);
        Words(Check);
        MorePoses(Check);
        Cast(Check);
    }

    static readonly WearSlot[] Slots = { WearSlot.Head, WearSlot.Top, WearSlot.Bottom, WearSlot.Shoes };

    static void Clothes(Action<bool, string> Check)
    {
        string few = "", bad = ""; int built = 0;
        foreach (BodyKind kind in Kinds)
            foreach (WearSlot slot in Slots)
            {
                List<Garment> list = Wardrobe.Choices(kind, slot);
                if (list.Count < 5 || list[0].Kind != 0) few += " " + kind + " " + slot;
                foreach (Garment g in list)
                {
                    CharacterLook l = Outfitter.Person(5, kind);
                    l.Wear(slot, g.Kind); l.Fit();
                    if (l.Worn(slot) != g.Kind) bad = " " + g.Name + " is taken off again";
                    foreach (PoseKind pose in All)
                    {
                        Figure fig = FigureBuilder.Build(l, pose, 2); built++;
                        foreach (FigureSolid s in fig.Solids)
                        {
                            for (int k = 0; k < s.Points.Length; k++) if (double.IsNaN(s.Points[k]) || Math.Abs(s.Points[k]) > 40) bad = " a wild number in " + g.Name;
                            if (s.Kind == SolidKind.Hull && s.Points.Length < 12) bad = " a flat " + s.Part + " of " + g.Name;
                            if ((s.Part == "gown" || s.Part == "skirt") && pose == PoseKind.Stand) for (int k = 2; k < s.Points.Length; k += 3) if (s.Points[k] < -0.01) bad = " " + g.Name + " goes into the ground";
                        }
                    }
                }
            }
        Check(few == "", "people: three bodies and four places make twelve categories, each with nothing first and several garments:" + few);
        Check(bad == "", "people: every garment can be worn in every pose (" + built + " figures):" + bad);

        CharacterLook man = CharacterLook.Bare(BodyKind.Man);
        man.Top = TopKind.Abaya; man.Head = HeadGear.Headscarf; man.Fit();
        Check(man.Top == TopKind.None && man.Head == HeadGear.None && !Wardrobe.Offers(BodyKind.Child, WearSlot.Head, (int)HeadGear.Helmet), "people: a body does not wear what is not made for it");
        CharacterLook scarf = CharacterLook.Bare(BodyKind.Woman); scarf.Hair = HairStyle.Long; scarf.Head = HeadGear.Headscarf;
        bool hidden = true; foreach (FigureSolid s in FigureBuilder.Build(scarf, PoseKind.Stand, 0).Solids) if (s.Part == "hair") hidden = false;
        Check(hidden, "people: a headscarf hides all the hair");
        string same = scarf.Key; scarf.Colour(WearSlot.Head, Wardrobe.Red);
        Check(scarf.Key != same, "people: another colour is another picture");
    }

    static void Words(Action<bool, string> Check)
    {
        List<string> names = new List<string>(Wardrobe.Names);
        names.AddRange(Wardrobe.Bodies); names.AddRange(Wardrobe.Places); names.AddRange(Wardrobe.Hairs); names.AddRange(Outfitter.Settings);
        string before = Loc.Lang, missing = "";
        try { Loc.Lang = "tr"; foreach (string n in names) if (Loc.T(n) == n) missing += " " + n; }
        finally { Loc.Lang = before; }
        Check(missing == "", "people: every name of the wardrobe has a Turkish word:" + missing);
        Check(Wardrobe.Hairs.Length == Enum.GetValues(typeof(HairStyle)).Length && Outfitter.Settings.Length == Enum.GetValues(typeof(Setting)).Length, "people: every hair style and every place has a name");
    }

    static void Engine(Action<bool, string> Check)
    {
        string wrong = "", rules = ""; bool steady = true, kept = true;
        HashSet<string> tops = new HashSet<string>(), heads = new HashSet<string>(), keys = new HashSet<string>();
        int women = 0, men = 0, children = 0, scarves = 0;
        for (int seed = 1; seed <= 700; seed++)
        {
            CharacterLook street = Outfitter.Make(seed, Setting.Street);
            foreach (Setting where in (Setting[])Enum.GetValues(typeof(Setting)))
            {
                CharacterLook l = Outfitter.Make(seed, street.Body, where);
                if (l.Key != Outfitter.Make(seed, street.Body, where).Key) steady = false;
                if (l.Body != street.Body || l.Skin != street.Skin || l.Hair != street.Hair || l.HairColour != street.HairColour) kept = false;
                foreach (WearSlot s in Slots) if (!Wardrobe.Offers(l.Body, s, l.Worn(s))) wrong = " " + l.Body + " in " + where + " wears " + s + " " + l.Worn(s);
                bool child = l.Body == BodyKind.Child;
                if (where != Setting.Beach && (l.Top == TopKind.None || l.Bottom == BottomKind.None || l.Bottom == BottomKind.Swim || l.Top == TopKind.Swimsuit)) rules = " undressed in " + where;
                if (where == Setting.Mosque)
                {
                    bool legs = l.Bottom == BottomKind.Trousers || l.Bottom == BottomKind.Jeans || l.Bottom == BottomKind.LongSkirt;
                    bool arms = l.Top == TopKind.Shirt || l.Top == TopKind.Sweater || l.Top == TopKind.Jacket || l.Top == TopKind.Coat || l.Top == TopKind.Hoodie || l.Top == TopKind.Abaya;
                    if (!legs || !arms || l.Shoes != ShoeKind.Socks) rules = " not modest in the mosque";
                    if (l.Body == BodyKind.Woman && (l.Head != HeadGear.Headscarf || (l.Bottom != BottomKind.LongSkirt))) rules = " a woman in the mosque without scarf or long skirt";
                }
                if (where == Setting.Sport && (l.Shoes != ShoeKind.Sneakers || (l.Bottom != BottomKind.Shorts && l.Bottom != BottomKind.Track))) rules = " not dressed for sport";
                if (!child && where == Setting.Police && (l.Top != TopKind.Uniform || l.TopColour != Wardrobe.Navy)) rules = " police without uniform";
                if (!child && where == Setting.Works && l.Head != HeadGear.HardHat) rules = " a worker without a hard hat";
                if (!child && where == Setting.Military && (l.Top != TopKind.Uniform || l.Shoes != ShoeKind.Boots)) rules = " a soldier without uniform";
                if (where == Setting.Beach && (l.Shoes == ShoeKind.Boots || l.Bottom == BottomKind.Trousers)) rules = " boots or trousers at the beach";
            }
            tops.Add(street.Top.ToString()); heads.Add(street.Head.ToString()); keys.Add(street.Key);
            if (street.Body == BodyKind.Man) men++; else if (street.Body == BodyKind.Woman) { women++; if (street.Head == HeadGear.Headscarf) scarves++; } else children++;
        }
        Check(wrong == "", "people: the creation engine only gives what a body is offered:" + wrong);
        Check(rules == "", "people: the places are dressed for:" + rules);
        Check(steady && kept, "people: a number is always the same person, whatever the place asks them to wear");
        Check(tops.Count >= 7 && heads.Count >= 6 && keys.Count > 650, "people: the street is varied (" + tops.Count + " tops, " + heads.Count + " headgear, " + keys.Count + " different people of 700)");
        Check(men > 250 && women > 250 && children > 30 && children < 130 && scarves > women / 8 && scarves < women / 2, "people: men, women, a few children, and some women with a scarf (" + men + ", " + women + " of them " + scarves + ", " + children + ")");
        Check(Outfitter.SeedOf("work") == Outfitter.SeedOf("work") && Outfitter.SeedOf("work") != Outfitter.SeedOf("personal") && Outfitter.SeedOf("a") == unchecked((int)0xE40C292C), "people: a name gives the same number everywhere");
    }

    static void Keeping(Action<bool, string> Check)
    {
        string dir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "ct-people-" + Guid.NewGuid().ToString("N"));
        try
        {
            CharacterStore store = new CharacterStore(dir);
            string why;
            CharacterLook a = Outfitter.Make(11, BodyKind.Woman, Setting.Street), b = Outfitter.Make(12, BodyKind.Man, Setting.Police);
            Check(store.All.Count == 0 && store.Save("  work ", a, out why) && store.Save("guard", b, out why), "people: characters are saved under a name");
            Check(!store.Save("   ", a, out why) && why.Length > 0, "people: a character without a name is not saved");
            CharacterStore again = new CharacterStore(dir);
            Check(again.All.Count == 2 && again.Find("WORK") != null && again.Find("work").Look.Key == a.Key && again.Find("guard").Look.Key == b.Key, "people: saved characters are read back as they were");
            Check(again.Save("work", b, out why) && again.All.Count == 2 && again.RemovedCount == 1, "people: saving over a name keeps the old one among the removed");
            Check(again.Delete("guard", out why) && new CharacterStore(dir).All.Count == 1 && new CharacterStore(dir).RemovedCount == 2 && System.IO.File.Exists(again.FilePath + ".old"), "people: a deleted character is moved aside, not thrown away");
            System.IO.File.WriteAllText(again.FilePath, "{ not json");
            CharacterStore broken = new CharacterStore(dir);
            Check(broken.All.Count == 0 && broken.LoadIssue.Length > 0, "people: a damaged file is read without failing");
            Check(broken.Save("new", a, out why) && System.IO.Directory.GetFiles(dir, "characters.json.old-*").Length == 1, "people: and is moved aside before anything is written");
            System.IO.File.WriteAllText(broken.FilePath, "{\"characters\":[{\"name\":\"odd\",\"body\":\"Man\",\"top\":\"Abaya\",\"head\":\"Crown\",\"skin\":\"x\",\"topColour\":\"zz\"},5,{\"name\":\"\"}]}");
            CharacterStore odd = new CharacterStore(dir);
            Check(odd.All.Count == 1 && odd.All[0].Look.Top == TopKind.None && odd.All[0].Look.Head == HeadGear.None && odd.All[0].Look.Skin == 1, "people: strange values in the file become ordinary ones");
        }
        finally { try { System.IO.Directory.Delete(dir, true); } catch (Exception) { } }
    }

    static readonly BodyKind[] Kinds = { BodyKind.Man, BodyKind.Woman, BodyKind.Child };
    static readonly PoseKind[] All = (PoseKind[])Enum.GetValues(typeof(PoseKind));
    // the poses that stand or sit on the feet: kneeling, lying and swimming rest on something else
    static readonly PoseKind[] OnTheFeet = { PoseKind.Stand, PoseKind.Walk, PoseKind.Run, PoseKind.Sit, PoseKind.Carry, PoseKind.Cheer, PoseKind.Fold, PoseKind.ArmsUp, PoseKind.Whistle, PoseKind.Clap, PoseKind.Scarf, PoseKind.Scissors, PoseKind.Razor, PoseKind.Towel, PoseKind.Stir };

    static double Far(P3 a, P3 b) { return (a - b).Length; }

    static void Bodies(Action<bool, string> Check)
    {
        double man = BodyShape.Of(BodyKind.Man).Height, woman = BodyShape.Of(BodyKind.Woman).Height, child = BodyShape.Of(BodyKind.Child).Height;
        Check(man > woman && woman > child + 2, "people: a man is a little taller than a woman and both are clearly taller than a child");
        Check(man >= 13 && man <= 16.5 && child >= 9, "people: the measures fit the city, where a door is 18 high (" + man + ", " + woman + ", " + child + ")");
    }

    static void Poses(Action<bool, string> Check)
    {
        string bones = "", ground = "";
        foreach (BodyKind kind in Kinds)
        {
            BodyShape b = BodyShape.Of(kind);
            foreach (PoseKind pose in All)
                for (int f = 0; f < Posing.Frames(pose); f++)
                {
                    Skeleton k = Posing.Of(b, pose, f);
                    for (int s = 0; s < 2; s++)
                        if (Math.Abs(Far(k.Hip[s], k.Knee[s]) - b.Thigh) > 1e-6 || Math.Abs(Far(k.Knee[s], k.Ankle[s]) - b.Shin) > 1e-6
                            || Math.Abs(Far(k.Shoulder[s], k.Elbow[s]) - b.Upper) > 1e-6 || Math.Abs(Far(k.Elbow[s], k.Hand[s]) - b.Fore) > 1e-6)
                            bones = " " + kind + " " + pose + " " + f;
                    if (Array.IndexOf(OnTheFeet, pose) < 0) continue;
                    double low = Math.Min(k.Ankle[0].Z, k.Ankle[1].Z) - b.Foot;
                    if (Math.Abs(low - k.Hop) > 1e-6) ground += " " + kind + " " + pose + " " + f + " (" + low.ToString("0.00") + ")";
                    if (pose != PoseKind.Run && pose != PoseKind.Cheer && k.Hop != 0) ground += " " + kind + " " + pose + " hops";
                }
        }
        Check(bones == "", "people: no bone grows or shrinks in any pose:" + bones);
        Check(ground == "", "people: in every frame the lower foot rests on the ground, unless it jumps:" + ground);

        BodyShape man = BodyShape.Of(BodyKind.Man);
        Skeleton sit = Posing.Of(man, PoseKind.Sit, 0), stand = Posing.Of(man, PoseKind.Stand, 0), up = Posing.Of(man, PoseKind.Cheer, 3);
        Check(sit.Head.Z < stand.Head.Z - 1.5 && sit.Knee[0].U > man.Thigh * 0.9, "people: sitting brings the head down and the knees forward");
        Check(up.Hand[0].Z > up.Head.Z && up.Hand[1].Z > up.Head.Z && up.Hop > 1, "people: who cheers jumps with both hands over the head");
        Check(Posing.Of(man, PoseKind.Carry, 0).Hand[0].U > 1 && Posing.Of(man, PoseKind.Carry, 4).Hand[0].U > 1, "people: who carries holds the arms in front in every step");
    }

    static void Walking(Action<bool, string> Check)
    {
        bool mirrored = true; string jumps = "";
        foreach (BodyKind kind in Kinds)
        {
            BodyShape b = BodyShape.Of(kind);
            foreach (PoseKind pose in new[] { PoseKind.Walk, PoseKind.Run, PoseKind.Carry })
            {
                int n = Posing.Frames(pose);
                for (int f = 0; f < n; f++)
                {
                    Skeleton a = Posing.Of(b, pose, f), half = Posing.Of(b, pose, f + n / 2), next = Posing.Of(b, pose, f + 1);
                    if (Math.Abs(a.Ankle[0].U - half.Ankle[1].U) > 1e-6 || Math.Abs(a.Ankle[0].Z - half.Ankle[1].Z) > 1e-6) mirrored = false;
                    for (int s = 0; s < 2; s++)
                    {
                        double most = pose == PoseKind.Run ? 4.2 : 2.4;
                        if (Far(a.Ankle[s], next.Ankle[s]) > most || Far(a.Hand[s], next.Hand[s]) > most) jumps = " " + kind + " " + pose + " " + f + " " + Far(a.Ankle[s], next.Ankle[s]).ToString("0.0") + "/" + Far(a.Hand[s], next.Hand[s]).ToString("0.0");
                    }
                }
            }
        }
        Check(mirrored, "people: the right leg does in the second half of a step what the left did in the first");
        Check(jumps == "", "people: from frame to frame and round the loop nothing jumps:" + jumps);

        List<int> seen = new List<int>();
        for (double way = 0; way < 0.95; way += 0.01) { int f = Posing.FrameAt(PoseKind.Walk, way, 0); if (!seen.Contains(f)) seen.Add(f); }
        Check(seen.Count == 8 && Posing.FrameAt(PoseKind.Walk, 0.3, 0) == Posing.FrameAt(PoseKind.Walk, 0.3, 77), "people: the steps follow the way walked, all eight frames in a stride, and not the clock");
        Check(Posing.FrameAt(PoseKind.Cheer, 0, 0.1) != Posing.FrameAt(PoseKind.Cheer, 0, 0.5) && Posing.FrameAt(PoseKind.Sit, 3, 9) == 0, "people: cheering goes by the clock and sitting is still");
    }

    static void Ways(Action<bool, string> Check)
    {
        int[][] want = { new[] { 1, 0, 0 }, new[] { 1, 1, 1 }, new[] { 0, 1, 2 }, new[] { -1, 1, 3 }, new[] { -1, 0, 4 }, new[] { -1, -1, 5 }, new[] { 0, -1, 6 }, new[] { 1, -1, 7 }, new[] { 0, 0, 1 } };
        bool right = true;
        foreach (int[] w in want) if (Posing.Heading(w[0], w[1]) != w[2]) right = false;
        Check(right, "people: eight ways to face, and who stands still looks at the viewer");
        bool turns = true;
        for (int h = 0; h < 8; h++)
        {
            double i, j, z;
            Posing.ToWorld(h, new P3(3, 0, 2), out i, out j, out z);
            if (Posing.Heading(i, j) != h || Math.Abs(Math.Sqrt(i * i + j * j) - 3) > 1e-9 || z != 2) turns = false;
        }
        Check(turns, "people: turning a body keeps its measures and its height");
    }

    static void Figures(Action<bool, string> Check)
    {
        string bad = ""; HashSet<string> keys = new HashSet<string>(); int looks = 0;
        foreach (BodyKind kind in Kinds)
        {
            List<CharacterLook> list = new List<CharacterLook>();
            list.Add(CharacterLook.Bare(kind));
            foreach (HairStyle hair in CharacterLook.HairOf(kind))
            {
                if (hair == HairStyle.None) continue;
                CharacterLook l = CharacterLook.Bare(kind); l.Hair = hair; l.Skin = (int)hair % CharacterLook.Skins.Length; list.Add(l);
            }
            foreach (CharacterLook l in list)
            {
                looks++; keys.Add(l.Key);
                foreach (PoseKind pose in All)
                    for (int f = 0; f < Posing.Frames(pose); f++)
                    {
                        Figure fig = FigureBuilder.Build(l, pose, f);
                        bool hair = false, load = false;
                        foreach (FigureSolid s in fig.Solids)
                        {
                            if (s.Part == "hair") hair = true;
                            if (s.Part == "burden") load = true;
                            for (int k = 0; k < s.Points.Length; k++) if (double.IsNaN(s.Points[k]) || Math.Abs(s.Points[k]) > 40) bad = " a wild number in " + s.Part;
                            if (s.Kind == SolidKind.Hull && s.Points.Length < 12) bad = " a flat " + s.Part;
                            if (s.Kind != SolidKind.Hull && s.R0 <= 0) bad = " an empty " + s.Part;
                            if (s.Part == "foot") for (int k = 2; k < s.Points.Length; k += 3) if (s.Points[k] < -0.01) bad = " a foot under the ground in " + pose;
                        }
                        if (hair != (l.Hair != HairStyle.None)) bad = " " + kind + " " + l.Hair + " has the wrong hair";
                        if (load != (pose == PoseKind.Carry)) bad = " a load in " + pose;
                        if (fig.Eyes.Count != 2) bad = " not two eyes";
                    }
            }
        }
        Check(bad == "", "people: every body, hair and pose builds a whole figure:" + bad);
        Check(keys.Count == looks, "people: looks that differ have keys that differ (" + keys.Count + " of " + looks + ")");
    }

    // where the head of a whole figure ends up (after the upper body has been tipped)
    static double HeadHeight(BodyKind kind, PoseKind pose)
    {
        Figure f = FigureBuilder.Build(CharacterLook.Bare(kind), pose, 0);
        foreach (FigureSolid s in f.Solids) if (s.Part == "head") return s.Points[2];
        return double.NaN;
    }

    static void MorePoses(Action<bool, string> Check)
    {
        string bad = "";
        foreach (BodyKind kind in Kinds)
        {
            double stand = HeadHeight(kind, PoseKind.Stand), bow = HeadHeight(kind, PoseKind.Bow), down = HeadHeight(kind, PoseKind.Prostrate);
            double kneel = HeadHeight(kind, PoseKind.Kneel), lie = HeadHeight(kind, PoseKind.Lie), up = HeadHeight(kind, PoseKind.SitUp), swim = HeadHeight(kind, PoseKind.Swim);
            if (!(bow < stand - 2 && kneel < stand - 2 && down < kneel - 2 && down < stand * 0.45)) bad = " prayer of a " + kind + " " + stand + " " + bow + " " + kneel + " " + down;
            if (!(lie < stand * 0.35 && up > lie + 1.5)) bad = " lying of a " + kind + " " + lie + " " + up;
            if (!(swim > 0 && swim < stand * 0.45)) bad = " swimming of a " + kind + " " + swim;
            BodyShape b = BodyShape.Of(kind);
            Skeleton arms = Posing.Of(b, PoseKind.ArmsUp, 0);
            if (!(arms.Hand[0].Z > arms.Shoulder[0].Z && arms.Hand[1].Z > arms.Shoulder[1].Z)) bad = " arms up of a " + kind;
        }
        Check(bad == "", "people: bowing, kneeling and prostrating bring the head down step by step, lying and swimming bring it near the ground:" + bad);
    }

    static bool Covered(CharacterLook l)
    {
        bool legs = l.Top == TopKind.Abaya || l.Top == TopKind.Robe || l.Bottom == BottomKind.Trousers || l.Bottom == BottomKind.Jeans || l.Bottom == BottomKind.Track || l.Bottom == BottomKind.LongSkirt;
        bool arms = l.Top != TopKind.None && l.Top != TopKind.Tee && l.Top != TopKind.Jersey && l.Top != TopKind.Swimsuit;
        return legs && arms && (l.Body != BodyKind.Woman || l.Head == HeadGear.Headscarf);
    }

    static void Cast(Action<bool, string> Check)
    {
        string bad = "";
        for (int n = -40; n < 300; n++)
        {
            CharacterLook p = Casting.Of(n, Casting.Police), red = Casting.Of(n, Casting.RedTeam), cook = Casting.Of(n, Casting.Baker), soldier = Casting.Of(n, Casting.Soldier);
            if (p.Top != TopKind.Uniform || p.Body == BodyKind.Child) bad = " a police officer without uniform";
            if (red.Top != TopKind.Jersey || red.Bottom != BottomKind.Shorts || cook.Head != HeadGear.ChefHat || soldier.Head != HeadGear.Helmet) bad = " a wrong uniform";
            if (Casting.Child(n).Body != BodyKind.Child || Casting.Beach(n, true).Body != BodyKind.Child || Casting.Beach(n, false).Body == BodyKind.Child) bad = " a wrong age";
            if (Casting.Pupil(n, 0xE8362C).Scarf != 0xE8362C || Casting.Pupil(n, -1).Scarf != -1) bad = " a pupil without its scarf";
            for (int role = 0; role < 4; role++)
            {
                CharacterLook m = Casting.Worshipper(n, role, true);
                if (!Covered(m) || m.Shoes != ShoeKind.Socks || (role == 1) != (m.Body == BodyKind.Woman)) bad = " immodest at prayer, role " + role;
            }
            CharacterLook street = Casting.Of(n, Casting.Anybody), before = street.Copy(), calm = Casting.Modest(street, true);
            if (!Covered(calm) || calm.Skin != street.Skin || calm.Body != street.Body || street.Key != before.Key) bad = " modest dress changes who somebody is";
        }
        Check(bad == "", "people: every sort of the cast is dressed for its place, and at prayer everybody is covered:" + bad);
        Check(Casting.Of(7, Casting.Anybody).Key == Casting.Of(7 + Casting.Pool, Casting.Anybody).Key && Casting.Of(7, Casting.Police) == Casting.Of(7, Casting.Police), "people: the same number is the same person, and its look is made once");

        bool office = true;
        for (int n = 0; n < 200; n++)
        {
            int style = n * 7919 + 13, skin, hair, shirt, trousers; bool longHair;
            WorkerColours.Of(style, out skin, out hair, out shirt, out trousers, out longHair);
            CharacterLook l = Casting.FromOffice(style);
            if (l.TopColour != shirt || l.BottomColour != trousers || (l.Body == BodyKind.Woman) != longHair) office = false;
        }
        Check(office, "people: a worker who goes out wears the colours of its figure in the office");

        string why;
        CharacterStore.ResetShared(); Casting.ForgetWorkers();
        CharacterLook usual = Casting.Worker("cast-test", 12345);
        CharacterLook own = Outfitter.Person(99, BodyKind.Child);
        bool saved = CharacterStore.Current.Save("cast-test", own, out why);
        bool taken = Casting.Worker("Cast-Test", 12345).Key == own.Key;
        CharacterStore.Current.Delete("cast-test", out why);
        bool back = Casting.Worker("cast-test", 12345).Key == usual.Key;
        Check(saved && usual.Key == Casting.FromOffice(12345).Key && taken && back, "people: a character saved under the name of an account is how its worker looks, until it is deleted");
    }
}
