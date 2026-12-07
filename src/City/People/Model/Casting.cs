// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// Who plays whom: the person for a number in the street, in a uniform, at prayer, on the beach or in the stands, and the person a worker of the office is when it
    /// goes out. The same question always gets the same person. A number is one of <see cref="Pool"/> people of its sort, so that their pictures are made once. What
    /// is handed out is shared: whoever wants to change a look takes a copy.
    /// </summary>
    static class Casting
    {
        // the sorts of clothes the places ask for
        public const int Anybody = 0, Refuse = 1, Cleaner = 2, Guard = 3, Staff = 4, Manager = 5, Assistant = 6, Baker = 7, Butcher = 8, Police = 9, Chief = 10,
            RedTeam = 11, BlueTeam = 12, Referee = 13, Soldier = 14, Engineer = 15, Factory = 16, Doctor = 17, Nurse = 18, Surgeon = 19, Paramedic = 20, Patient = 21, Orderly = 22, Barber = 23, Mechanic = 24, Salesman = 25, Cook = 26, Waiter = 27, Docker = 28, Seafarer = 29, Keeper = 30;

        /// <summary>How many different people a sort has.</summary>
        public const int Pool = 96;

        /// <summary>The sort number of a child in everyday clothes (a place that has only sorts to ask for uses it).</summary>
        public const int Kid = 99;

        static readonly Dictionary<long, CharacterLook> cast = new Dictionary<long, CharacterLook>();
        static readonly Dictionary<string, CharacterLook> workers = new Dictionary<string, CharacterLook>(StringComparer.OrdinalIgnoreCase);
        static int workersAt = -1;

        static int One(int style) { return (int)((uint)style % (uint)Pool); }

        static CharacterLook Kept(int sort, int one, Func<int, CharacterLook> make)
        {
            long key = ((long)sort << 32) | (uint)one;
            CharacterLook l;
            if (!cast.TryGetValue(key, out l)) { l = make(Outfitter.SeedOf("p" + one + "." + sort)); cast[key] = l; }
            return l;
        }

        /// <summary>Somebody of a sort of clothes for a number.</summary>
        public static CharacterLook Of(int style, int sort)
        {
            if (sort == Kid) return Child(style);
            int one = One(style);
            return Kept(sort, one, delegate(int seed)
            {
                int roll = new Dice(seed, 7).Next(100);
                if (sort <= Anybody || sort > Keeper) return Outfitter.Make(Outfitter.SeedOf("street" + one), Setting.Street);
                BodyKind body = roll < 62 ? BodyKind.Man : BodyKind.Woman;
                if (sort == RedTeam || sort == BlueTeam || sort == Referee || sort == Baker || sort == Butcher || sort == Refuse) body = BodyKind.Man;
                if (sort == Cleaner) body = BodyKind.Woman;
                if (sort == Soldier) body = roll < 85 ? BodyKind.Man : BodyKind.Woman;
                CharacterLook l = Outfitter.Person(seed, body);
                Uniform(l, sort, seed);
                return l;
            });
        }

        // puts the clothes of a sort on somebody
        static void Uniform(CharacterLook l, int sort, int seed)
        {
            Dice d = new Dice(seed, 8);
            bool scarf = l.Body == BodyKind.Woman && new Dice(seed, 3).Chance(24);
            l.Head = HeadGear.None; l.Top = TopKind.Shirt; l.Bottom = BottomKind.Trousers; l.Shoes = ShoeKind.Formal; l.ShoeColour = Wardrobe.Black;
            switch (sort)
            {
                case Refuse: Wear(l, TopKind.HiVis, 0xF08A1E, 0x2A3A52); l.Shoes = ShoeKind.Boots; l.Head = HeadGear.Cap; l.HeadColour = 0xF08A1E; break;
                case Cleaner: Wear(l, TopKind.Apron, 0x3FA39A, 0x2F3A55); l.Shoes = ShoeKind.Sneakers; l.Hair = HairStyle.Bun; l.HairColour = 6; scarf = false; break;
                case Guard: Wear(l, TopKind.Uniform, 0x2A3A6A, 0x1E2233); l.Shoes = ShoeKind.Boots; l.Head = HeadGear.PeakCap; l.HeadColour = 0x1C2A55; break;
                case Staff: Wear(l, TopKind.Shirt, 0x2E6AAE, 0x2A2F44); break;
                case Manager: Wear(l, TopKind.Jacket, 0x2C303C, 0x22252E); break;
                case Assistant: Wear(l, TopKind.Apron, 0x2F8A58, 0x2A2F44); l.Shoes = ShoeKind.Sneakers; break;
                case Baker: Wear(l, TopKind.Apron, 0xC89A5A, 0x6A6A74); l.Head = HeadGear.ChefHat; l.HeadColour = 0xF6F6F0; break;
                case Butcher: Wear(l, TopKind.Apron, 0xB83A38, 0x33384A); l.Head = HeadGear.Cap; l.HeadColour = 0xF2F2EE; break;
                case Police: Wear(l, TopKind.Uniform, 0x3A6AB0, 0x1E2438); l.Shoes = ShoeKind.Boots; l.Head = HeadGear.PeakCap; l.HeadColour = 0x182448; break;
                case Chief: Wear(l, TopKind.Uniform, 0x243252, 0x1A2034); l.Head = HeadGear.PeakCap; l.HeadColour = 0x182448; l.Trim = 0xFFD24A; break;
                case RedTeam: Wear(l, TopKind.Jersey, 0xD8382E, 0x8A1E1A); l.Bottom = BottomKind.Shorts; l.Shoes = ShoeKind.Sneakers; l.ShoeColour = 0xF2F2EE; break;
                case BlueTeam: Wear(l, TopKind.Jersey, 0x2E6AD0, 0x1A3A7A); l.Bottom = BottomKind.Shorts; l.Shoes = ShoeKind.Sneakers; l.ShoeColour = 0xF2F2EE; break;
                case Referee: Wear(l, TopKind.Striped, 0xE8E8E4, 0x22242C); l.Shoes = ShoeKind.Sneakers; break;
                case Soldier: Wear(l, TopKind.Uniform, 0x6A7442, 0x4E5632); l.Shoes = ShoeKind.Boots; l.ShoeColour = 0x2A2418; l.Head = HeadGear.Helmet; l.HeadColour = 0x56602E; l.Pack = 0x4A4A2C; scarf = false; break;
                case Engineer: Wear(l, TopKind.Shirt, 0xEEF0F2, 0x5A6A84); l.Head = HeadGear.HardHat; l.HeadColour = 0xF8F8F4; scarf = false; break;
                case Doctor: Wear(l, TopKind.Coat, 0xF4F6F8, 0x3A4458); l.Shoes = ShoeKind.Sneakers; l.ShoeColour = 0xF2F2EE; scarf = false; break;
                case Nurse: Wear(l, TopKind.Shirt, 0x3FB0A8, 0x2E8A88); l.Shoes = ShoeKind.Sneakers; l.ShoeColour = 0xF2F2EE; break;
                case Surgeon: Wear(l, TopKind.Shirt, 0x2E9A6A, 0x287A58); l.Head = HeadGear.Cap; l.HeadColour = 0x2E9A6A; l.Shoes = ShoeKind.Sneakers; l.ShoeColour = 0xF2F2EE; scarf = false; break;
                case Paramedic: Wear(l, TopKind.Uniform, 0xD84A2A, 0x2A3042); l.Shoes = ShoeKind.Boots; l.Head = HeadGear.Cap; l.HeadColour = 0xD84A2A; scarf = false; break;
                case Patient: Wear(l, TopKind.Robe, 0xB6D2E8, 0xB6D2E8); l.Shoes = ShoeKind.Socks; l.ShoeColour = 0xE8EEF2; scarf = false; break;
                case Orderly: Wear(l, TopKind.Shirt, 0x7A90AA, 0x3A4458); l.Shoes = ShoeKind.Sneakers; scarf = false; break;
                case Barber: Wear(l, TopKind.Apron, 0x1F2430, 0x2A2A34); l.Shoes = ShoeKind.Formal; scarf = false; break;
                case Mechanic: Wear(l, TopKind.Uniform, 0x2E5A9A, 0x2E5A9A); l.Shoes = ShoeKind.Boots; l.ShoeColour = 0x2A2418; l.Head = HeadGear.Cap; l.HeadColour = 0x2E5A9A; scarf = false; break;
                case Salesman: Wear(l, TopKind.Jacket, 0x2A3550, 0x222838); l.Shoes = ShoeKind.Formal; break;
                case Cook: Wear(l, TopKind.Coat, 0xF6F6F0, 0x3A3F52); l.Head = HeadGear.ChefHat; l.HeadColour = 0xF6F6F0; l.Shoes = ShoeKind.Sneakers; l.ShoeColour = 0xF2F2EE; scarf = false; break;
                case Waiter: Wear(l, TopKind.Shirt, 0xF2F2EE, 0x1E2230); l.Shoes = ShoeKind.Formal; break;
                case Docker: Wear(l, TopKind.HiVis, 0xC8E03A, 0x2E3446); l.Shoes = ShoeKind.Boots; l.ShoeColour = 0x2A2418; l.Head = HeadGear.HardHat; l.HeadColour = 0xF8F8F4; scarf = false; break;
                case Seafarer: Wear(l, TopKind.Uniform, 0x1C2440, 0x1A1E30); l.Shoes = ShoeKind.Formal; l.Head = HeadGear.PeakCap; l.HeadColour = 0xF4F6F8; l.Trim = 0xFFD24A; scarf = false; break;
                case Keeper: Wear(l, TopKind.Shirt, 0x6E7A3A, 0x4A4430); l.Shoes = ShoeKind.Boots; l.ShoeColour = 0x3A2A18; l.Head = HeadGear.PeakCap; l.HeadColour = 0x4E5A2A; l.Trim = 0xE8D070; scarf = false; break;
                case Factory: Wear(l, TopKind.HiVis, 0xF08A28, 0x34405A); l.Shoes = ShoeKind.Boots; l.ShoeColour = 0x2A2418; l.Head = HeadGear.HardHat; l.HeadColour = 0xF2C230; scarf = false; break;
            }
            if (scarf && (sort == Guard || sort == Staff || sort == Manager || sort == Assistant || sort == Police || sort == Chief))
            {
                l.Head = HeadGear.Headscarf;
                l.HeadColour = d.Pick(Wardrobe.Black, Wardrobe.Navy, Wardrobe.Charcoal);
            }
        }

        static void Wear(CharacterLook l, TopKind top, int topColour, int bottomColour) { l.Top = top; l.TopColour = topColour; l.BottomColour = bottomColour; }

        /// <summary>A child in everyday clothes for a number.</summary>
        public static CharacterLook Child(int style)
        {
            int one = One(style);
            return Kept(100, one, delegate(int seed) { return Outfitter.Make(seed, BodyKind.Child, Setting.Street); });
        }

        /// <summary>A pupil in the stands with the scarf of a side (-1 none) round the neck.</summary>
        public static CharacterLook Pupil(int style, int scarf)
        {
            int one = One(style);
            return Kept(101 + (scarf < 0 ? 0 : (scarf & 0xFFFFFF) + 1) * 8, one, delegate
            {
                CharacterLook l = Child(one).Copy();
                l.Scarf = scarf;
                if (l.Head == HeadGear.Headphones) l.Head = HeadGear.None;
                return l;
            });
        }

        /// <summary>Somebody on the beach, in swimwear.</summary>
        public static CharacterLook Beach(int style, bool kid)
        {
            int one = One(style);
            return Kept(kid ? 103 : 102, one, delegate(int seed)
            {
                BodyKind body = kid ? BodyKind.Child : new Dice(seed, 7).Next(100) < 50 ? BodyKind.Man : BodyKind.Woman;
                return Outfitter.Make(seed, body, Setting.Beach);
            });
        }

        /// <summary>The roles of the mosque as <c>MosqueLife</c> numbers them.</summary>
        public static CharacterLook Worshipper(int style, int role, bool socks)
        {
            int one = One(style);
            return Kept(110 + role * 2 + (socks ? 1 : 0), one, delegate
            {
                int seed = Outfitter.SeedOf("m" + one + "." + role);
                CharacterLook l = Outfitter.Person(seed, role == 1 ? BodyKind.Woman : BodyKind.Man);
                Outfitter.Dress(l, seed, Setting.Mosque);
                if (role == 2)
                {
                    // the imam: a long dark robe and a white turban with its gold crown
                    l.Hair = HairStyle.Short; l.HairColour = 0;
                    l.Top = TopKind.Robe; l.TopColour = 0x2A2C34; l.Bottom = BottomKind.Trousers; l.BottomColour = 0x1E2026;
                    l.Head = HeadGear.Turban; l.HeadColour = 0xF6F4EE;
                }
                else if (role == 3)
                {
                    l.Top = TopKind.Robe; l.TopColour = 0x1E5A40; l.Bottom = BottomKind.Trousers; l.BottomColour = 0x184632;
                    l.Head = HeadGear.Taqiyah; l.HeadColour = 0xF0EEE6;
                }
                if (!socks) l.Shoes = ShoeKind.Formal;
                return l;
            });
        }

        /// <summary>The people of a church: a parishioner or a visitor in tidy clothes, the caretaker in work clothes, the priest in a long dark robe, the organist in a jacket.</summary>
        public static CharacterLook Churchgoer(int style, int role)
        {
            int one = One(style);
            return Kept(130 + role, one, delegate
            {
                int seed = Outfitter.SeedOf("c" + one + "." + role);
                BodyKind body = role == 2 ? BodyKind.Man : (new Dice(seed, 5).Next(100) < 56 ? BodyKind.Woman : BodyKind.Man);
                CharacterLook l = Outfitter.Person(seed, body);
                Outfitter.Dress(l, seed, role == 1 ? Setting.Works : Setting.Office);
                if (role == 2)
                {
                    l.Hair = HairStyle.Short; l.HairColour = 0x6E6A66;
                    l.Top = TopKind.Robe; l.TopColour = 0x1E2026; l.Bottom = BottomKind.Trousers; l.BottomColour = 0x16181C; l.Head = HeadGear.None;
                    l.Shoes = ShoeKind.Formal; l.ShoeColour = Wardrobe.Black;
                }
                return l;
            });
        }

        /// <summary>
        /// The same person as they are in the mosque: covered arms and legs, a headscarf for a woman, socks when the shoes are off. A copy; who they are stays.
        /// </summary>
        public static CharacterLook Modest(CharacterLook look, bool socks)
        {
            CharacterLook l = look.Copy();
            bool woman = l.Body == BodyKind.Woman;
            if (l.Top == TopKind.None || l.Top == TopKind.Tee || l.Top == TopKind.Jersey || l.Top == TopKind.Swimsuit || l.Top == TopKind.Dress || l.Top == TopKind.Apron || l.Top == TopKind.HiVis)
            {
                l.Top = TopKind.Shirt;
                if (look.Top == TopKind.None || look.Top == TopKind.Swimsuit) l.TopColour = Wardrobe.Grey;
            }
            if (l.Top != TopKind.Abaya && l.Top != TopKind.Robe)
            {
                if (woman) { if (l.Bottom != BottomKind.Trousers && l.Bottom != BottomKind.Jeans && l.Bottom != BottomKind.LongSkirt) l.Bottom = BottomKind.LongSkirt; }
                else if (l.Bottom != BottomKind.Trousers && l.Bottom != BottomKind.Jeans && l.Bottom != BottomKind.Track) l.Bottom = BottomKind.Trousers;
            }
            if (woman) { if (l.Head != HeadGear.Headscarf) { l.Head = HeadGear.Headscarf; l.HeadColour = l.TopColour == Wardrobe.Black ? Wardrobe.Grey : Wardrobe.Charcoal; } }
            else if (l.Head != HeadGear.Taqiyah) l.Head = HeadGear.None;
            if (socks) { l.Shoes = ShoeKind.Socks; l.ShoeColour = Wardrobe.Grey; }
            else if (l.Shoes == ShoeKind.None) l.Shoes = ShoeKind.Sneakers;
            return l;
        }

        /// <summary>
        /// A worker of the office when it is out, by the name of its account and the number the office draws it with: the character the user saved under that name, if
        /// there is one; else somebody in the colours of its office figure (skin, hair, shirt and trousers; long hair makes a woman).
        /// </summary>
        public static CharacterLook Worker(string name, int officeStyle)
        {
            if (workersAt != CharacterStore.Version) { workers.Clear(); workersAt = CharacterStore.Version; }
            string key = name ?? "";
            CharacterLook l;
            if (workers.TryGetValue(key, out l)) return l;
            SavedCharacter saved = null;
            try { saved = CharacterStore.Current.Find(key); }
            catch (Exception) { }                                  // no folder of ours: the office colours will do
            l = saved != null ? saved.Look.Copy() : FromOffice(officeStyle);
            workers[key] = l;
            return l;
        }

        /// <summary>Forgets the workers that were handed out (the characters may have been read anew).</summary>
        public static void ForgetWorkers() { workers.Clear(); workersAt = -1; }

        /// <summary>Somebody in the colours of a figure of the office.</summary>
        public static CharacterLook FromOffice(int style)
        {
            int skin, hair, shirt, trousers;
            bool longHair;
            WorkerColours.Of(style, out skin, out hair, out shirt, out trousers, out longHair);
            CharacterLook l = CharacterLook.Bare(longHair ? BodyKind.Woman : BodyKind.Man);
            l.Skin = Nearest(CharacterLook.Skins, skin);
            l.HairColour = Nearest(CharacterLook.HairColours, hair);
            int pick = (style >> 19) & 3;
            l.Hair = longHair ? (pick == 0 ? HairStyle.Bob : pick == 1 ? HairStyle.Ponytail : HairStyle.Long) : (pick == 0 ? HairStyle.Parted : HairStyle.Short);
            l.Top = ((style >> 21) & 3) == 0 ? TopKind.Sweater : TopKind.Shirt; l.TopColour = shirt;
            l.Bottom = BottomKind.Trousers; l.BottomColour = trousers;
            l.Shoes = ShoeKind.Sneakers; l.ShoeColour = 0x1B1B22;
            return l;
        }

        static int Nearest(int[] of, int rgb)
        {
            int best = 0;
            long far = long.MaxValue;
            for (int k = 0; k < of.Length; k++)
            {
                int r = ((of[k] >> 16) & 255) - ((rgb >> 16) & 255), g = ((of[k] >> 8) & 255) - ((rgb >> 8) & 255), b = (of[k] & 255) - (rgb & 255);
                long d = (long)r * r + (long)g * g + (long)b * b;
                if (d < far) { far = d; best = k; }
            }
            return best;
        }
    }
}
