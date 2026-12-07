// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

/// <summary>The animals: bones that keep their length, feet on the ground, nothing under it, eight headings, and one animal is always the same one.</summary>
static class AnimalTests
{
    public static void Run(Action<bool, string> check)
    {
        Bodies(check);
        Poses(check);
        Looks(check);
        Headings(check);
    }

    static IEnumerable<AnimalKind> Kinds()
    {
        foreach (AnimalKind k in Enum.GetValues(typeof(AnimalKind))) yield return k;
    }

    static IEnumerable<AnimalPose> AllPoses()
    {
        foreach (AnimalPose p in Enum.GetValues(typeof(AnimalPose))) yield return p;
    }

    static double Lowest(FigureSolid s)
    {
        if (s.Under > -1e8) return s.Under;                     // a ball that is cut below
        double low = s.Points[2] - s.R0;
        if (s.Kind == SolidKind.Limb) low = Math.Min(low, s.Points[5] - s.R1);
        return low;
    }

    static double Top(AnimalBody b)
    {
        double top = 0;
        foreach (FigureSolid s in b.Figure.Solids)
        {
            top = Math.Max(top, s.Points[2] + s.R0);
            if (s.Kind == SolidKind.Limb) top = Math.Max(top, s.Points[5] + s.R1);
        }
        return top;
    }

    static void Bodies(Action<bool, string> check)
    {
        string bones = "", ground = "", under = "", count = "", dry = "", broken = "";
        int built = 0;
        foreach (AnimalKind kind in Kinds())
            foreach (AnimalPose pose in AllPoses())
                for (int who = 0; who < 4; who++)
                    for (int f = 0; f < AnimalMotion.Frames(pose); f++)
                    {
                        AnimalLook look = AnimalLook.Of(kind, who * 7 + 1, who % 2 == 0, who == 3);
                        AnimalBody b = AnimalBuilder.Build(look, pose, f);
                        built++;
                        string where = kind + " " + pose + " " + f + " #" + who;
                        AnimalSpec spec = look.Spec;
                        foreach (AnimalLeg g in b.Legs)
                        {
                            if (Math.Abs((g.Knee - g.Hip).Length - g.Upper) > 0.01 || Math.Abs((g.Foot - g.Knee).Length - g.Lower) > 0.01) bones = where;
                            if (Math.Abs(g.Upper - spec.Upper * look.Size) > 0.001 || Math.Abs(g.Lower - spec.Lower * look.Size) > 0.001) bones = where;
                            if (g.Down && Math.Abs(g.Foot.Z) > 0.2) ground = where + " z " + g.Foot.Z.ToString("0.00");
                            if (g.Foot.Z < -0.01) ground = where + " below " + g.Foot.Z.ToString("0.00");
                        }
                        if (!b.Swimming)
                        {
                            foreach (FigureSolid s in b.Figure.Solids)
                                if (Lowest(s) < -1.0 * Math.Max(1, look.Size)) under = where + " " + s.Part + " " + Lowest(s).ToString("0.0");
                        }
                        else if (Top(b) < 1.5) dry = where;
                        foreach (FigureSolid s in b.Figure.Solids)
                            foreach (double v in s.Points) if (double.IsNaN(v) || double.IsInfinity(v) || Math.Abs(v) > 90) broken = where + " " + s.Part;
                        // somebody who walks stands on enough feet
                        if (pose == AnimalPose.Walk)
                        {
                            int down = 0;
                            foreach (AnimalLeg g in b.Legs) if (g.Down) down++;
                            if (b.Legs.Count == 4 && down < 2 || b.Legs.Count == 2 && down < 1) count = where + " " + down;
                        }
                    }
        check(built > 1500, "animals: every kind is built in every pose (" + built + ")");
        check(bones == "", "animals: the bones of the legs never change their length " + bones);
        check(ground == "", "animals: a foot that bears weight is on the ground, none is under it " + ground);
        check(under == "", "animals: nothing of a body is under the ground " + under);
        check(count == "", "animals: walking, at least two feet of four (one of two) are down " + count);
        check(dry == "", "animals: something of a swimmer is above the water " + dry);
        check(broken == "", "animals: every solid has sound numbers " + broken);
    }

    static void Poses(Action<bool, string> check)
    {
        string drink = "", sleep = "", legs = "", moves = "";
        foreach (AnimalKind kind in Kinds())
        {
            AnimalLook look = AnimalLook.Of(kind, 3, true, false);
            AnimalSpec spec = look.Spec;
            AnimalBody stand = AnimalBuilder.Build(look, AnimalPose.Stand, 0);
            AnimalBody down = AnimalBuilder.Build(look, AnimalPose.Drink, 0);
            AnimalBody asleep = AnimalBuilder.Build(look, AnimalPose.Sleep, 0);
            if (spec.Class != AnimalBodyClass.Big && spec.Class != AnimalBodyClass.Crawler && down.Head.Z > stand.Head.Z - 0.3) drink += " " + kind;
            if (Top(asleep) > Top(stand) + 0.01) sleep += " " + kind;
            int want = spec.Class == AnimalBodyClass.Penguin || spec.Class == AnimalBodyClass.Wader ? 2 : 4;
            if (stand.Legs.Count != want) legs += " " + kind + " " + stand.Legs.Count;
            // the walk really moves the feet
            AnimalBody a = AnimalBuilder.Build(look, AnimalPose.Walk, 0), b = AnimalBuilder.Build(look, AnimalPose.Walk, 4);
            double most = 0;
            for (int k = 0; k < a.Legs.Count; k++) most = Math.Max(most, (a.Legs[k].Foot - b.Legs[k].Foot).Length);
            if (most < spec.Upper * 0.2) moves += " " + kind;
        }
        check(drink == "", "animals: to drink the head goes down" + drink);
        check(sleep == "", "animals: asleep nobody is taller than standing" + sleep);
        check(legs == "", "animals: two or four legs on the ground" + legs);
        check(moves == "", "animals: walking moves the feet" + moves);

        double giraffe = Top(AnimalBuilder.Build(AnimalLook.Of(AnimalKind.Giraffe, 3, true, false), AnimalPose.Stand, 0));
        double highest = 0;
        foreach (AnimalKind kind in Kinds()) if (kind != AnimalKind.Giraffe) highest = Math.Max(highest, Top(AnimalBuilder.Build(AnimalLook.Of(kind, 3, true, false), AnimalPose.Stand, 0)));
        check(giraffe > highest + 5, "animals: the giraffe is the tallest (" + giraffe.ToString("0") + " over " + highest.ToString("0") + ")");
        check(HasPart(AnimalKind.Lion, true, false, "mane") && !HasPart(AnimalKind.Lion, false, false, "mane") && !HasPart(AnimalKind.Lion, true, true, "mane"), "animals: only a grown male lion has a mane");
        check(HasPart(AnimalKind.Deer, true, false, "antler") && !HasPart(AnimalKind.Deer, false, false, "antler"), "animals: only a stag has antlers");
        check(HasPart(AnimalKind.Elephant, true, false, "trunk") && HasPart(AnimalKind.Camel, false, false, "hump") && HasPart(AnimalKind.Tortoise, false, false, "shell")
            && HasPart(AnimalKind.Crocodile, false, false, "snout") && HasPart(AnimalKind.Giraffe, false, false, "patch"), "animals: each kind has what it is known by");

        bool frames = true;
        foreach (AnimalKind kind in Kinds())
            foreach (AnimalPose pose in AllPoses())
                for (double t = 0; t < 20; t += 0.17) { int f = AnimalMotion.FrameAt(kind, pose, t, t); if (f < 0 || f >= AnimalMotion.Frames(pose)) frames = false; }
        check(frames, "animals: the frame asked for is always one there is");
    }

    static bool HasPart(AnimalKind kind, bool male, bool young, string part)
    {
        foreach (FigureSolid s in AnimalBuilder.Build(AnimalLook.Of(kind, 3, male, young), AnimalPose.Stand, 0).Figure.Solids) if (s.Part == part) return true;
        return false;
    }

    static void Looks(Action<bool, string> check)
    {
        bool same = true, differ = true, small = true;
        foreach (AnimalKind kind in Kinds())
        {
            AnimalLook a = AnimalLook.Of(kind, 5, true, false), b = AnimalLook.Of(kind, 29, true, false);
            if (a.Key != b.Key || a.Size != b.Size || a.Shade != b.Shade) same = false;
            HashSet<string> seen = new HashSet<string>();
            for (int n = 0; n < 12; n++) { AnimalLook l = AnimalLook.Of(kind, n, true, false); seen.Add(l.Size.ToString("0.00") + "/" + l.Shade.ToString("0.00")); }
            if (seen.Count < 6) differ = false;
            if (AnimalLook.Of(kind, 5, true, true).Size > a.Size * 0.7) small = false;
        }
        check(same, "animals: the same number is the same animal (24 of a sort)");
        check(differ, "animals: animals of one kind differ in size and shade");
        check(small, "animals: the young are smaller");
    }

    static void Headings(Action<bool, string> check)
    {
        HashSet<string> ways = new HashSet<string>();
        bool keeps = true;
        P3 head = AnimalBuilder.Build(AnimalLook.Of(AnimalKind.Zebra, 3, true, false), AnimalPose.Stand, 0).Head;
        double len = head.Length;
        for (int h = 0; h < 8; h++)
        {
            double i, j, z;
            Posing.ToWorld(h, head, out i, out j, out z);
            ways.Add(Math.Round(i, 1) + ":" + Math.Round(j, 1));
            if (Math.Abs(Math.Sqrt(i * i + j * j + z * z) - len) > 0.01 || Math.Abs(z - head.Z) > 0.01) keeps = false;
        }
        check(ways.Count == 8, "animals: eight headings, eight different ways to look");
        check(keeps, "animals: turning changes neither size nor height");
    }
}
