// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>The places that ask something of what is worn.</summary>
    enum Setting { Street, Office, Mosque, Sport, Police, Works, Military, Beach }

    /// <summary>A small random number maker that gives the same numbers everywhere for the same seed.</summary>
    sealed class Dice
    {
        uint s;
        public Dice(int seed, int salt)
        {
            unchecked { s = (uint)seed * 2654435761u + (uint)salt * 40503u + 12345u; }
            Next(1); Next(1); Next(1);
        }

        /// <summary>A number from 0 to n - 1.</summary>
        public int Next(int n)
        {
            unchecked { s ^= s << 13; s ^= s >> 17; s ^= s << 5; if (s == 0) s = 88675123u; }
            return n <= 1 ? 0 : (int)(s % (uint)n);
        }

        /// <summary>True with a chance of so many in a hundred.</summary>
        public bool Chance(int percent) { return Next(100) < percent; }

        public T Pick<T>(params T[] of) { return of[Next(of.Length)]; }
    }

    /// <summary>
    /// The creation engine: makes a person out of a number. Who somebody is (body, skin, hair) comes from the seed alone; what they wear comes
    /// from the seed and the place, in colours that go together. The same number in the same place is always the same person in the same clothes.
    /// </summary>
    static class Outfitter
    {
        public static readonly string[] Settings = { "Street", "Office", "Mosque", "Sports", "Police", "Workers", "Military", "Beach" };       // English, for Loc.T

        static readonly int[] TopColours = { Wardrobe.White, Wardrobe.Cream, Wardrobe.Grey, Wardrobe.Navy, Wardrobe.Blue, Wardrobe.LightBlue, Wardrobe.Teal, Wardrobe.Green, Wardrobe.Olive, Wardrobe.Yellow, Wardrobe.Orange, Wardrobe.Red, Wardrobe.Burgundy, Wardrobe.Pink, Wardrobe.Purple, Wardrobe.Charcoal, Wardrobe.Black };
        static readonly int[] Plain = { Wardrobe.Denim, Wardrobe.Navy, Wardrobe.Charcoal, Wardrobe.Black, Wardrobe.Grey, Wardrobe.Beige, Wardrobe.Olive, Wardrobe.Brown };
        static readonly int[] Quiet = { Wardrobe.White, Wardrobe.Cream, Wardrobe.Grey, Wardrobe.Charcoal, Wardrobe.Navy, Wardrobe.Olive, Wardrobe.Brown, Wardrobe.Burgundy, Wardrobe.Teal, Wardrobe.Beige };
        static readonly int[] ShoeColours = { Wardrobe.Black, Wardrobe.Charcoal, Wardrobe.Brown, Wardrobe.White, Wardrobe.Navy, Wardrobe.Red };

        /// <summary>The number of a name: the same on every computer.</summary>
        public static int SeedOf(string name)
        {
            unchecked
            {
                uint h = 2166136261u;
                foreach (char c in name ?? "") { h ^= c; h *= 16777619u; }
                return (int)h;
            }
        }

        /// <summary>Somebody for a number, of any body: mostly men and women, now and then a child.</summary>
        public static CharacterLook Make(int seed, Setting where)
        {
            int roll = new Dice(seed, 1).Next(100);
            BodyKind body = roll < 45 ? BodyKind.Man : roll < 90 ? BodyKind.Woman : BodyKind.Child;
            if (body == BodyKind.Child && (where == Setting.Office || where == Setting.Police || where == Setting.Works || where == Setting.Military)) body = roll % 2 == 0 ? BodyKind.Man : BodyKind.Woman;
            return Make(seed, body, where);
        }

        public static CharacterLook Make(int seed, BodyKind body, Setting where)
        {
            CharacterLook l = Person(seed, body);
            Dress(l, seed, where);
            return l;
        }

        /// <summary>Who somebody is, without clothes: body, skin and hair.</summary>
        public static CharacterLook Person(int seed, BodyKind body)
        {
            Dice d = new Dice(seed, 2);
            CharacterLook l = CharacterLook.Bare(body);
            l.Skin = d.Pick(0, 0, 1, 1, 1, 2, 2, 3, 4);
            l.HairColour = d.Pick(0, 0, 1, 1, 1, 2, 2, 3, 4, 5, 6, 7);
            if (body == BodyKind.Man) l.Hair = d.Pick(HairStyle.Short, HairStyle.Short, HairStyle.Short, HairStyle.Parted, HairStyle.Parted, HairStyle.Curly, HairStyle.None);
            else if (body == BodyKind.Woman) l.Hair = d.Pick(HairStyle.Short, HairStyle.Bob, HairStyle.Long, HairStyle.Long, HairStyle.Bun, HairStyle.Ponytail, HairStyle.Curly);
            else
            {
                l.Hair = d.Pick(HairStyle.Short, HairStyle.Parted, HairStyle.Curly, HairStyle.Bob, HairStyle.Pigtails);
                if (l.HairColour == 7) l.HairColour = 2;
            }
            return l;
        }

        /// <summary>Puts clothes for a place on somebody; who they are stays.</summary>
        public static void Dress(CharacterLook l, int seed, Setting where)
        {
            Dice d = new Dice(seed, 100 + (int)where);
            l.Head = HeadGear.None; l.Top = TopKind.Tee; l.Bottom = BottomKind.Trousers; l.Shoes = ShoeKind.Sneakers;
            l.TopColour = d.Pick(TopColours); l.BottomColour = d.Pick(Plain); l.ShoeColour = d.Pick(ShoeColours); l.HeadColour = d.Pick(TopColours);
            bool man = l.Body == BodyKind.Man, woman = l.Body == BodyKind.Woman, child = l.Body == BodyKind.Child;
            bool girl = child && (l.Hair == HairStyle.Bob || l.Hair == HairStyle.Pigtails);
            if (child && (where == Setting.Police || where == Setting.Works || where == Setting.Military || where == Setting.Office)) where = Setting.Street;
            switch (where)
            {
                case Setting.Street:
                case Setting.Office:
                {
                    bool office = where == Setting.Office;
                    bool covered = woman && new Dice(seed, 3).Chance(28);          // whether a woman wears a scarf is part of who she is
                    if (man)
                    {
                        l.Top = office ? d.Pick(TopKind.Shirt, TopKind.Shirt, TopKind.Jacket, TopKind.Sweater) : d.Pick(TopKind.Tee, TopKind.Tee, TopKind.Shirt, TopKind.Sweater, TopKind.Hoodie, TopKind.Jacket, TopKind.Coat);
                        l.Bottom = office ? BottomKind.Trousers : d.Pick(BottomKind.Jeans, BottomKind.Jeans, BottomKind.Trousers, BottomKind.Trousers, BottomKind.Shorts, BottomKind.Track);
                        l.Shoes = office ? ShoeKind.Formal : d.Pick(ShoeKind.Sneakers, ShoeKind.Sneakers, ShoeKind.Formal, ShoeKind.Boots, ShoeKind.Sandals);
                        if (!office && d.Chance(30)) l.Head = d.Pick(HeadGear.Cap, HeadGear.Cap, HeadGear.Beanie, HeadGear.Hat, HeadGear.Headphones, HeadGear.Taqiyah);
                    }
                    else if (woman)
                    {
                        if (covered)
                        {
                            l.Head = HeadGear.Headscarf;
                            l.Top = d.Pick(TopKind.Shirt, TopKind.Sweater, TopKind.Jacket, TopKind.Coat, TopKind.Abaya);
                            l.Bottom = d.Pick(BottomKind.Trousers, BottomKind.Jeans, BottomKind.LongSkirt, BottomKind.LongSkirt);
                        }
                        else
                        {
                            l.Top = office ? d.Pick(TopKind.Shirt, TopKind.Jacket, TopKind.Sweater, TopKind.Dress) : d.Pick(TopKind.Tee, TopKind.Tee, TopKind.Shirt, TopKind.Sweater, TopKind.Hoodie, TopKind.Jacket, TopKind.Coat, TopKind.Dress, TopKind.Dress);
                            l.Bottom = office ? d.Pick(BottomKind.Trousers, BottomKind.Skirt, BottomKind.LongSkirt) : d.Pick(BottomKind.Jeans, BottomKind.Jeans, BottomKind.Trousers, BottomKind.Skirt, BottomKind.LongSkirt, BottomKind.Shorts);
                            if (!office && d.Chance(18)) l.Head = d.Pick(HeadGear.Hat, HeadGear.Cap, HeadGear.Beanie, HeadGear.Headphones);
                        }
                        l.Shoes = office ? ShoeKind.Formal : d.Pick(ShoeKind.Sneakers, ShoeKind.Sneakers, ShoeKind.Formal, ShoeKind.Boots, ShoeKind.Sandals);
                    }
                    else
                    {
                        l.Top = d.Pick(TopKind.Tee, TopKind.Tee, TopKind.Shirt, TopKind.Sweater, TopKind.Hoodie, TopKind.Jacket);
                        if (girl && d.Chance(35)) l.Top = TopKind.Dress;
                        l.Bottom = girl ? d.Pick(BottomKind.Jeans, BottomKind.Skirt, BottomKind.Trousers, BottomKind.Shorts) : d.Pick(BottomKind.Jeans, BottomKind.Trousers, BottomKind.Shorts, BottomKind.Track);
                        l.Shoes = d.Pick(ShoeKind.Sneakers, ShoeKind.Sneakers, ShoeKind.Sandals, ShoeKind.Boots);
                        if (d.Chance(22)) l.Head = d.Pick(HeadGear.Cap, HeadGear.Beanie, HeadGear.Headphones);
                    }
                    break;
                }
                case Setting.Mosque:
                    // modest: long sleeves, long trousers or skirts, no shoes (they stand in the racks)
                    l.TopColour = d.Pick(Quiet); l.HeadColour = d.Pick(Quiet); l.Shoes = ShoeKind.Socks; l.ShoeColour = d.Pick(Wardrobe.White, Wardrobe.Grey, Wardrobe.Charcoal, Wardrobe.Black);
                    if (man)
                    {
                        l.Top = d.Pick(TopKind.Shirt, TopKind.Shirt, TopKind.Sweater, TopKind.Jacket);
                        l.Bottom = d.Pick(BottomKind.Trousers, BottomKind.Trousers, BottomKind.Jeans);
                        if (d.Chance(55)) { l.Head = HeadGear.Taqiyah; l.HeadColour = d.Pick(Wardrobe.White, Wardrobe.White, Wardrobe.Cream, Wardrobe.Charcoal); }
                    }
                    else if (woman)
                    {
                        l.Head = HeadGear.Headscarf;
                        if (d.Chance(45)) { l.Top = TopKind.Abaya; l.Bottom = BottomKind.LongSkirt; }
                        else { l.Top = d.Pick(TopKind.Shirt, TopKind.Sweater, TopKind.Coat); l.Bottom = BottomKind.LongSkirt; l.BottomColour = d.Pick(Quiet); }
                    }
                    else
                    {
                        l.Top = d.Pick(TopKind.Shirt, TopKind.Sweater, TopKind.Hoodie);
                        l.Bottom = BottomKind.Trousers;
                        if (girl && d.Chance(55)) { l.Head = HeadGear.Headscarf; l.Bottom = BottomKind.LongSkirt; }
                        else if (!girl && d.Chance(45)) { l.Head = HeadGear.Taqiyah; l.HeadColour = Wardrobe.White; }
                    }
                    break;
                case Setting.Sport:
                    l.Top = d.Pick(TopKind.Jersey, TopKind.Jersey, TopKind.Tee);
                    l.Bottom = d.Pick(BottomKind.Shorts, BottomKind.Shorts, BottomKind.Track);
                    l.Shoes = ShoeKind.Sneakers; l.ShoeColour = d.Pick(Wardrobe.White, Wardrobe.White, Wardrobe.Red, Wardrobe.Black);
                    if (woman && new Dice(seed, 3).Chance(28)) { l.Head = HeadGear.Headscarf; l.Bottom = BottomKind.Track; l.Top = TopKind.Hoodie; l.HeadColour = d.Pick(Wardrobe.Black, Wardrobe.Navy, Wardrobe.Charcoal); }
                    break;
                case Setting.Police:
                    l.Top = TopKind.Uniform; l.TopColour = Wardrobe.Navy; l.Bottom = BottomKind.Trousers; l.BottomColour = Wardrobe.Navy; l.Shoes = ShoeKind.Boots; l.ShoeColour = Wardrobe.Black;
                    l.HeadColour = Wardrobe.Navy;
                    if (woman && new Dice(seed, 3).Chance(28)) l.Head = HeadGear.Headscarf; else if (d.Chance(70)) l.Head = HeadGear.PeakCap;
                    break;
                case Setting.Works:
                    l.Top = d.Pick(TopKind.HiVis, TopKind.HiVis, TopKind.Uniform);
                    l.TopColour = l.Top == TopKind.HiVis ? d.Pick(Wardrobe.Orange, Wardrobe.Yellow) : d.Pick(Wardrobe.Denim, Wardrobe.Grey);
                    l.Bottom = BottomKind.Trousers; l.BottomColour = d.Pick(Wardrobe.Navy, Wardrobe.Charcoal, Wardrobe.Denim);
                    l.Shoes = ShoeKind.Boots; l.ShoeColour = d.Pick(Wardrobe.Brown, Wardrobe.Black);
                    l.Head = HeadGear.HardHat; l.HeadColour = d.Pick(Wardrobe.Yellow, Wardrobe.Yellow, Wardrobe.White, Wardrobe.Orange);
                    break;
                case Setting.Military:
                    l.Top = TopKind.Uniform; l.TopColour = Wardrobe.Olive; l.Bottom = BottomKind.Trousers; l.BottomColour = 0x585C36; l.Shoes = ShoeKind.Boots; l.ShoeColour = Wardrobe.Black;
                    l.Head = d.Chance(60) ? HeadGear.Helmet : HeadGear.Cap; l.HeadColour = 0x5C6038;
                    break;
                case Setting.Beach:
                    l.Shoes = d.Chance(35) ? ShoeKind.Sandals : ShoeKind.None;
                    l.BottomColour = d.Pick(Wardrobe.Red, Wardrobe.Blue, Wardrobe.Teal, Wardrobe.Navy, Wardrobe.Green, Wardrobe.Orange);
                    if (man) { l.Top = TopKind.None; l.Bottom = BottomKind.Swim; }
                    else if (woman || girl)
                    {
                        if (d.Chance(75)) { l.Top = TopKind.Swimsuit; l.Bottom = BottomKind.Swim; l.BottomColour = l.TopColour; }
                        else { l.Top = TopKind.Tee; l.Bottom = BottomKind.Shorts; }
                    }
                    else { l.Top = d.Chance(60) ? TopKind.None : TopKind.Tee; l.Bottom = BottomKind.Swim; }
                    if (d.Chance(25)) { l.Head = woman ? HeadGear.Hat : HeadGear.Cap; l.HeadColour = d.Pick(Wardrobe.Cream, Wardrobe.White, Wardrobe.Beige, Wardrobe.Red); }
                    break;
            }
            if (l.Top == TopKind.Abaya) l.TopColour = d.Pick(Wardrobe.Black, Wardrobe.Navy, Wardrobe.Charcoal, Wardrobe.Burgundy, Wardrobe.Brown, Wardrobe.Teal);
            if (l.Top == TopKind.Apron) l.TopColour = d.Pick(Wardrobe.Green, Wardrobe.Red, Wardrobe.Navy);
            // the top must stand out from what is worn below
            if (where != Setting.Police && where != Setting.Military && l.Top != TopKind.Swimsuit && l.BottomColour == l.TopColour)
                l.BottomColour = l.TopColour == Wardrobe.Charcoal ? Wardrobe.Beige : Wardrobe.Charcoal;
        }
    }
}
