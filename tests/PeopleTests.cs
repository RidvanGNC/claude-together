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
    }

    static readonly BodyKind[] Kinds = { BodyKind.Man, BodyKind.Woman, BodyKind.Child };
    static readonly PoseKind[] All = { PoseKind.Stand, PoseKind.Walk, PoseKind.Run, PoseKind.Sit, PoseKind.Carry, PoseKind.Cheer };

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
}
