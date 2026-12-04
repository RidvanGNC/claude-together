// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>The four places of a person where something is worn.</summary>
    enum WearSlot { Head, Top, Bottom, Shoes }

    enum HeadGear { None, Cap, Beanie, Hat, Headphones, Headscarf, Taqiyah, HardHat, Helmet, PeakCap, ChefHat, Turban }
    enum TopKind { None, Tee, Shirt, Sweater, Hoodie, Jacket, Coat, Jersey, Uniform, HiVis, Apron, Dress, Abaya, Swimsuit, Striped, Robe }
    enum BottomKind { None, Trousers, Jeans, Shorts, Skirt, LongSkirt, Track, Swim }
    enum ShoeKind { None, Sneakers, Formal, Boots, Sandals, Socks }

    /// <summary>One thing of the wardrobe: where it is worn, which it is, its name and who it is made for.</summary>
    sealed class Garment
    {
        public readonly WearSlot Slot;
        public readonly int Kind;
        public readonly string Name;                    // English, for Loc.T
        public readonly bool Man, Woman, Child;

        public Garment(WearSlot slot, int kind, string name, string who)
        {
            Slot = slot; Kind = kind; Name = name;
            Man = who.IndexOf('m') >= 0; Woman = who.IndexOf('w') >= 0; Child = who.IndexOf('c') >= 0;
        }

        public bool For(BodyKind body) { return body == BodyKind.Man ? Man : body == BodyKind.Woman ? Woman : Child; }
    }

    /// <summary>
    /// The wardrobe. Three bodies times four places make the twelve categories of clothes: <see cref="Choices"/> gives one of them. The first
    /// choice of every category is "nothing there".
    /// </summary>
    static class Wardrobe
    {
        static readonly Garment[] all =
        {
            H(HeadGear.None, "No headgear", "mwc"), H(HeadGear.Cap, "Cap", "mwc"), H(HeadGear.Beanie, "Beanie", "mwc"), H(HeadGear.Hat, "Hat", "mw"),
            H(HeadGear.Headphones, "Headphones", "mwc"), H(HeadGear.Headscarf, "Headscarf", "wc"), H(HeadGear.Taqiyah, "Prayer cap", "mc"),
            H(HeadGear.HardHat, "Hard hat", "mw"), H(HeadGear.Helmet, "Helmet", "mw"), H(HeadGear.PeakCap, "Peaked cap", "mw"),
            H(HeadGear.ChefHat, "Chef's hat", "mw"), H(HeadGear.Turban, "Turban", "m"),

            T(TopKind.None, "Nothing on top", "mwc"), T(TopKind.Tee, "T-shirt", "mwc"), T(TopKind.Shirt, "Shirt", "mwc"), T(TopKind.Sweater, "Sweater", "mwc"),
            T(TopKind.Hoodie, "Hoodie", "mwc"), T(TopKind.Jacket, "Jacket", "mwc"), T(TopKind.Coat, "Coat", "mw"), T(TopKind.Jersey, "Jersey", "mwc"),
            T(TopKind.Uniform, "Uniform", "mw"), T(TopKind.HiVis, "High-visibility vest", "mw"), T(TopKind.Apron, "Apron", "mwc"),
            T(TopKind.Dress, "Dress", "wc"), T(TopKind.Abaya, "Long robe", "w"), T(TopKind.Swimsuit, "Swimsuit", "wc"),
            T(TopKind.Striped, "Striped shirt", "mwc"), T(TopKind.Robe, "Man's robe", "m"),

            B(BottomKind.None, "Underwear only", "mwc"), B(BottomKind.Trousers, "Trousers", "mwc"), B(BottomKind.Jeans, "Jeans", "mwc"),
            B(BottomKind.Shorts, "Shorts", "mwc"), B(BottomKind.Skirt, "Skirt", "wc"), B(BottomKind.LongSkirt, "Long skirt", "wc"),
            B(BottomKind.Track, "Track bottoms", "mwc"), B(BottomKind.Swim, "Swimming shorts", "mwc"),

            S(ShoeKind.None, "Barefoot", "mwc"), S(ShoeKind.Sneakers, "Sneakers", "mwc"), S(ShoeKind.Formal, "Smart shoes", "mwc"),
            S(ShoeKind.Boots, "Boots", "mwc"), S(ShoeKind.Sandals, "Sandals", "mwc"), S(ShoeKind.Socks, "Socks", "mwc"),
        };

        static Garment H(HeadGear k, string name, string who) { return new Garment(WearSlot.Head, (int)k, name, who); }
        static Garment T(TopKind k, string name, string who) { return new Garment(WearSlot.Top, (int)k, name, who); }
        static Garment B(BottomKind k, string name, string who) { return new Garment(WearSlot.Bottom, (int)k, name, who); }
        static Garment S(ShoeKind k, string name, string who) { return new Garment(WearSlot.Shoes, (int)k, name, who); }

        /// <summary>The names of the bodies and of the places, English for Loc.T.</summary>
        public static readonly string[] Bodies = { "Man", "Woman", "Child" };
        public static readonly string[] Places = { "Headgear", "Top", "Bottom", "Shoes" };
        public static readonly string[] Hairs = { "Bald", "Short hair", "Side parting", "Curly hair", "Bob", "Long hair", "Bun", "Ponytail", "Pigtails" };

        /// <summary>The colours clothes come in.</summary>
        public static readonly int[] Colours =
        {
            0xEEEEF0, 0xE8DCC0, 0x9A9CA4, 0x464854, 0x26262E, 0x2A3A66, 0x3A6CC0, 0x86B8E4, 0x2E8C86, 0x4A8C4A,
            0x6C7040, 0xE8C440, 0xE8842C, 0xC0403A, 0x7A2A3C, 0xE084A0, 0x7A58A8, 0x7A5030, 0xC8AC84, 0x4A6490,
        };

        public const int White = 0xEEEEF0, Cream = 0xE8DCC0, Grey = 0x9A9CA4, Charcoal = 0x464854, Black = 0x26262E, Navy = 0x2A3A66, Blue = 0x3A6CC0, LightBlue = 0x86B8E4,
            Teal = 0x2E8C86, Green = 0x4A8C4A, Olive = 0x6C7040, Yellow = 0xE8C440, Orange = 0xE8842C, Red = 0xC0403A, Burgundy = 0x7A2A3C, Pink = 0xE084A0,
            Purple = 0x7A58A8, Brown = 0x7A5030, Beige = 0xC8AC84, Denim = 0x4A6490;

        /// <summary>One category: what a body may wear in a place.</summary>
        public static List<Garment> Choices(BodyKind body, WearSlot slot)
        {
            List<Garment> list = new List<Garment>();
            foreach (Garment g in all) if (g.Slot == slot && g.For(body)) list.Add(g);
            return list;
        }

        public static bool Offers(BodyKind body, WearSlot slot, int kind)
        {
            foreach (Garment g in all) if (g.Slot == slot && g.Kind == kind) return g.For(body);
            return false;
        }

        /// <summary>The names of every garment (for the tests of the translations).</summary>
        public static IEnumerable<string> Names { get { foreach (Garment g in all) yield return g.Name; } }
    }

    sealed partial class CharacterLook
    {
        public HeadGear Head = HeadGear.None;
        public TopKind Top = TopKind.None;
        public BottomKind Bottom = BottomKind.None;
        public ShoeKind Shoes = ShoeKind.None;
        public int HeadColour = Wardrobe.Charcoal, TopColour = Wardrobe.Blue, BottomColour = Wardrobe.Denim, ShoeColour = Wardrobe.Charcoal;       // 0xRRGGBB

        string WornKey
        {
            get { return "." + (int)Head + ":" + HeadColour.ToString("X6") + "." + (int)Top + ":" + TopColour.ToString("X6") + "." + (int)Bottom + ":" + BottomColour.ToString("X6") + "." + (int)Shoes + ":" + ShoeColour.ToString("X6"); }
        }

        public int Worn(WearSlot slot) { return slot == WearSlot.Head ? (int)Head : slot == WearSlot.Top ? (int)Top : slot == WearSlot.Bottom ? (int)Bottom : (int)Shoes; }

        public void Wear(WearSlot slot, int kind)
        {
            if (slot == WearSlot.Head) Head = (HeadGear)kind; else if (slot == WearSlot.Top) Top = (TopKind)kind; else if (slot == WearSlot.Bottom) Bottom = (BottomKind)kind; else Shoes = (ShoeKind)kind;
        }

        public int ColourOf(WearSlot slot) { return slot == WearSlot.Head ? HeadColour : slot == WearSlot.Top ? TopColour : slot == WearSlot.Bottom ? BottomColour : ShoeColour; }

        public void Colour(WearSlot slot, int rgb)
        {
            rgb &= 0xFFFFFF;
            if (slot == WearSlot.Head) HeadColour = rgb; else if (slot == WearSlot.Top) TopColour = rgb; else if (slot == WearSlot.Bottom) BottomColour = rgb; else ShoeColour = rgb;
        }

        /// <summary>Takes off what this body is not offered, and gives it a hair style of its own.</summary>
        public void Fit()
        {
            foreach (WearSlot s in new[] { WearSlot.Head, WearSlot.Top, WearSlot.Bottom, WearSlot.Shoes }) if (!Wardrobe.Offers(Body, s, Worn(s))) Wear(s, 0);
            if (Hair != HairStyle.None && Array.IndexOf(HairOf(Body), Hair) < 0) Hair = HairStyle.Short;
        }

        public CharacterLook Copy() { return (CharacterLook)MemberwiseClone(); }
    }
}
