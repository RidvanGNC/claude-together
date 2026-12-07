// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The animals (docs/rework/10, phase 19): the kinds, their measures, how one differs from the next, and how fast their frames go. Pure logic.

    enum AnimalKind { Elephant, Giraffe, Lion, Zebra, Hippo, Monkey, Penguin, Flamingo, Crocodile, Tiger, Bear, Camel, Deer, Tortoise }

    enum AnimalPose { Stand, Walk, Run, Eat, Drink, Sleep, Sit, Swim }

    /// <summary>What sort of body a kind has: it decides how it stands and walks.</summary>
    enum AnimalBodyClass { Hoofed, Big, Cat, LongNeck, Primate, Wader, Penguin, Crawler, Shell }

    /// <summary>The measures of a kind, in world pixels (a tile is 24; a person is about 14 high).</summary>
    sealed class AnimalSpec
    {
        public AnimalKind Kind;
        public AnimalBodyClass Class;
        public string Name;                          // English; the interface translates it
        public double Length;                        // from the rump to the chest
        public double Chest, Rump, Width;            // the radius of the body in front and behind, and half the distance between the legs of a pair
        public double Upper, Lower;                  // the two bones of a leg
        public double Neck, Head;                    // the length of the neck and the radius of the head
        public int Coat, Dark, Belly, Accent;        // colours
        public double Stride;                        // tiles of way in one round of the legs
        public bool CanSwim;

        static readonly Dictionary<AnimalKind, AnimalSpec> all = Make();

        public static AnimalSpec Of(AnimalKind kind) { return all[kind]; }

        static Dictionary<AnimalKind, AnimalSpec> Make()
        {
            Dictionary<AnimalKind, AnimalSpec> d = new Dictionary<AnimalKind, AnimalSpec>();
            Add(d, AnimalKind.Elephant, AnimalBodyClass.Big, "Elephant", 14, 9.0, 8.4, 4.8, 9.0, 8.2, 4, 6.6, 0x92969E, 0x6A6E78, 0xA8ACB2, 0xF2EAD0, 1.5, true);
            Add(d, AnimalKind.Giraffe, AnimalBodyClass.LongNeck, "Giraffe", 9, 5.4, 4.4, 2.6, 10.5, 10.0, 20, 2.8, 0xE4B866, 0x8A5628, 0xF0DCA8, 0x4A3020, 1.6, false);
            Add(d, AnimalKind.Lion, AnimalBodyClass.Cat, "Lion", 9.5, 4.0, 3.4, 2.4, 4.4, 4.4, 3.5, 3.0, 0xDCAC5E, 0x8A5A2A, 0xEED6A2, 0x6A4020, 1.0, false);
            Add(d, AnimalKind.Zebra, AnimalBodyClass.Hoofed, "Zebra", 8.5, 4.3, 4.2, 2.3, 5.6, 5.6, 6.5, 2.6, 0xEDEDE8, 0x25252A, 0xF6F6F2, 0x25252A, 1.1, false);
            Add(d, AnimalKind.Hippo, AnimalBodyClass.Big, "Hippopotamus", 11, 7.0, 7.2, 4.2, 5.0, 4.6, 2.5, 5.0, 0x8C7078, 0x6A525C, 0xC4949C, 0xE8A0A8, 0.9, true);
            Add(d, AnimalKind.Monkey, AnimalBodyClass.Primate, "Monkey", 4.5, 2.3, 2.0, 1.4, 2.5, 2.5, 1.2, 2.1, 0x7E5C40, 0x50382A, 0xC8A888, 0xDCAE92, 0.55, false);
            Add(d, AnimalKind.Penguin, AnimalBodyClass.Penguin, "Penguin", 3, 2.7, 3.0, 1.3, 1.1, 1.1, 1.2, 1.9, 0x22283A, 0x141826, 0xF4F4EE, 0xF0A030, 0.3, true);
            Add(d, AnimalKind.Flamingo, AnimalBodyClass.Wader, "Flamingo", 5, 2.4, 1.8, 0.9, 3.4, 3.6, 9, 1.3,0xF4909E, 0xD8687C, 0xF8B4BC, 0x26222A, 0.7, true);
            Add(d, AnimalKind.Crocodile, AnimalBodyClass.Crawler, "Crocodile", 15, 3.0, 2.8, 2.8, 2.4, 2.4, 1, 2.4, 0x55723E, 0x39502C, 0xBEBC82, 0xF0EEDA, 0.8, true);
            Add(d, AnimalKind.Tiger, AnimalBodyClass.Cat, "Tiger", 10.5, 4.0, 3.6, 2.5, 4.3, 4.3, 3.2, 3.0, 0xE67E2A, 0x241A14, 0xF4EEE0, 0x241A14, 1.0, true);
            Add(d, AnimalKind.Bear, AnimalBodyClass.Cat, "Bear", 8.5, 5.4, 5.6, 3.3, 4.5, 4.4, 2.8, 3.4, 0x74502F, 0x503620, 0x8E6A44, 0xC89A68, 0.9, true);
            Add(d, AnimalKind.Camel, AnimalBodyClass.Hoofed, "Camel", 10.5, 5.0, 4.4, 2.6, 8.0, 7.8, 9, 2.6, 0xCCA46C, 0x9A7444, 0xDCBC88, 0x6A4A2A, 1.4, false);
            Add(d, AnimalKind.Deer, AnimalBodyClass.Hoofed, "Deer", 7, 3.3, 3.1, 1.7, 4.8, 4.8, 5.5, 2.1, 0xAE743E, 0x7A4E28, 0xEAD8B8, 0x8A6A46, 1.0, false);
            Add(d, AnimalKind.Tortoise, AnimalBodyClass.Shell, "Tortoise", 8, 4.6, 4.6, 3.4, 1.5, 1.5, 3.0, 1.7, 0x7C6C3C, 0x544826, 0xA8985C, 0x8C8E60, 0.35, false);
            return d;
        }

        static void Add(Dictionary<AnimalKind, AnimalSpec> d, AnimalKind kind, AnimalBodyClass cls, string name, double length, double chest, double rump, double width, double upper, double lower, double neck, double head,
            int coat, int dark, int belly, int accent, double stride, bool swims)
        {
            AnimalSpec s = new AnimalSpec();
            s.Kind = kind; s.Class = cls; s.Name = name; s.Length = length; s.Chest = chest; s.Rump = rump; s.Width = width; s.Upper = upper; s.Lower = lower; s.Neck = neck; s.Head = head;
            s.Coat = coat; s.Dark = dark; s.Belly = belly; s.Accent = accent; s.Stride = stride; s.CanSwim = swims;
            d[kind] = s;
        }
    }

    /// <summary>One animal: its kind, whether it is male, whether it is young, and the small differences its number gives it.</summary>
    sealed class AnimalLook
    {
        public AnimalKind Kind;
        public int Seed;
        public bool Male, Young;
        public double Size;                          // how large beside others of its kind
        public double Shade;                         // a little darker or lighter

        public AnimalSpec Spec { get { return AnimalSpec.Of(Kind); } }

        /// <summary>Everything that decides the picture.</summary>
        public string Key { get { return (int)Kind + ":" + Seed + (Male ? "m" : "f") + (Young ? "y" : ""); } }

        /// <summary>The animal of a number: always the same one. There are 24 different ones of each sex and age.</summary>
        public static AnimalLook Of(AnimalKind kind, int number, bool male, bool young)
        {
            AnimalLook l = new AnimalLook();
            l.Kind = kind;
            l.Seed = ((number % 24) + 24) % 24;
            l.Male = male; l.Young = young;
            Dice d = new Dice(l.Seed * 31 + (int)kind, 61);
            l.Size = (young ? 0.58 : 1.0) * (0.93 + d.Next(15) / 100.0);
            l.Shade = (d.Next(13) - 6) / 100.0;
            return l;
        }

        /// <summary>A colour of the kind as this one wears it.</summary>
        public int Tint(int rgb)
        {
            int r = Channel(rgb >> 16), g = Channel(rgb >> 8), b = Channel(rgb);
            return (r << 16) | (g << 8) | b;
        }

        int Channel(int c) { return Math.Max(0, Math.Min(255, (int)Math.Round((c & 255) * (1 + Shade)))); }
    }

    /// <summary>How the frames of the poses go.</summary>
    static class AnimalMotion
    {
        public static int Frames(AnimalPose pose)
        {
            switch (pose)
            {
                case AnimalPose.Walk: return 8;
                case AnimalPose.Run: return 6;
                case AnimalPose.Eat: case AnimalPose.Drink: case AnimalPose.Swim: return 4;
                case AnimalPose.Sleep: case AnimalPose.Stand: return 2;
                default: return 2;
            }
        }

        /// <summary>Which frame to show: walking and running go by the way walked (tiles), everything else by the clock (seconds).</summary>
        public static int FrameAt(AnimalKind kind, AnimalPose pose, double walked, double seconds)
        {
            int n = Frames(pose);
            double turns;
            if (pose == AnimalPose.Walk) turns = walked / AnimalSpec.Of(kind).Stride;
            else if (pose == AnimalPose.Run) turns = walked / (AnimalSpec.Of(kind).Stride * 1.8);
            else turns = seconds / (pose == AnimalPose.Sleep ? 3.2 : pose == AnimalPose.Stand ? 2.6 : pose == AnimalPose.Sit ? 3.0 : 1.4);
            double part = turns - Math.Floor(turns);
            return Math.Min(n - 1, (int)(part * n));
        }
    }
}
