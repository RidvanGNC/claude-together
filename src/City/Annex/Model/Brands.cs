// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>What a made-up company does (decides where its name and colours are used).</summary>
    enum BrandSector { Fuel, Food, Coffee, Bank, Tech, Hotel, Media, Energy, Shipping, Cars, Bus, Rail, Retail, Holding, Health, Beauty }

    /// <summary>The shape of the small mark of a brand on a sign.</summary>
    enum BrandMark { Circle, Triangle, Bars, Wave, Star, Diamond, Hex, Ring }

    /// <summary>
    /// A brand that does not exist: the name, what it is, the colours and the mark that its signs, vehicles and towers carry.
    /// Every name was searched on the web before it came here; <see cref="Seen"/> says what the search showed.
    /// </summary>
    sealed class Brand
    {
        public string Id, Name;
        public BrandSector Sector;
        public int Main, Accent;               // the two colours of its signs (rgb)
        public BrandMark Mark;
        public string Seen = "";               // what the check found (empty = not checked yet, and it may not be used)
    }

    /// <summary>
    /// The made-up brands of the new places (fuel stations, restaurants, bus companies, towers, ships, cars). None may look like a real company:
    /// before a name is added it is searched on the web, and the note of the search is kept with it. No real name, logo or colour scheme is copied.
    /// </summary>
    static class Brands
    {
        static readonly List<Brand> all = new List<Brand>();

        static Brands()
        {
            const string none = "searched 2026-12-07: no company of this name found";
            Add("kalyra", "Kalyra", BrandSector.Fuel, 0x1F8A70, 0xF4D35E, BrandMark.Wave, none);
            Add("orvane", "Orvane Oil", BrandSector.Fuel, 0x2D4E9B, 0xF28F3B, BrandMark.Hex, none + "; nearest names: Oryx Energies, Orvault (a French town), both clearly different");
            Add("burgalo", "Burgalo", BrandSector.Food, 0xD6452A, 0xFFE08A, BrandMark.Star, none + "; nearest names: Burgs, Burger Machine");
            Add("brewmoor", "Brewmoor", BrandSector.Coffee, 0x5B3A29, 0xE8C79B, BrandMark.Ring, none);
            Add("valdoris", "Valdoris Bank", BrandSector.Bank, 0x23395D, 0xC9A227, BrandMark.Diamond, none + "; nearest names: Valeris, Valovis, Valor Bank");
            Add("quenvex", "Quenvex Systems", BrandSector.Tech, 0x3B2F7F, 0x4CE0D2, BrandMark.Triangle, none + "; nearest names: Quantvex, Quintex");
            Add("elmora", "Elmora Grand", BrandSector.Hotel, 0x6B1F3A, 0xE8D8B0, BrandMark.Diamond, none);
            Add("vexlo", "Vexlo Media", BrandSector.Media, 0xE23D6D, 0x1B1B28, BrandMark.Bars, none + "; nearest names: Vexom Media, Vexteo Media Group, Vexo Africa");
            Add("solvane", "Solvane Energy", BrandSector.Energy, 0xF2A900, 0x1E6091, BrandMark.Circle, none + "; nearest names: Solvent Energy, SOLV Energy");
            Add("marnova", "Marnova Lines", BrandSector.Shipping, 0x0B3C5D, 0xD9B310, BrandMark.Wave, none + "; nearest names: Marinova Freight, Nova Lines");
            Add("corvessa", "Corvessa Line", BrandSector.Shipping, 0x8E2C2C, 0xE8E4D8, BrandMark.Ring, none + "; searched 'Corvessa shipping line container company': no line of this name");
            Add("talvenor", "Talvenor", BrandSector.Shipping, 0x2F7A4D, 0xF4F1E6, BrandMark.Triangle, none + "; searched 'Talvenor shipping container line': nearest is T.V.L. Container Line, clearly different");
            Add("ostravel", "Ostravel Cargo", BrandSector.Shipping, 0xD87A1E, 0x1B1B28, BrandMark.Star, none + "; searched 'Ostravel cargo shipping company': no company of this name, the nearest is a transport firm of Ostrava");
            Add("kestrion", "Kestrion Motors", BrandSector.Cars, 0x8C1C13, 0xBFC0C0, BrandMark.Triangle, none + "; nearest names: Kestrels Motor Company (a used car dealer), Kepler Motors");
            Add("valtessa", "Valtessa", BrandSector.Beauty, 0x7A1F2B, 0xE9E2D0, BrandMark.Ring, none + "; searched for 'Valtessa barber shop': only unrelated shops with other names");
            Add("dorvane", "Dorvane Auto", BrandSector.Cars, 0x1F4E79, 0xD8D8D8, BrandMark.Hex, none + "; searched for 'Dorvane auto gallery car dealer': no dealer of this name, only others called Auto Gallery");
            Add("aurelle", "Aurelle", BrandSector.Food, 0x2A2438, 0xD8B86A, BrandMark.Diamond, none + "; searched for 'Aurelle restaurant chain': no chain, only a family inn in France with a similar family name");
            Add("hanabe", "Hanabe", BrandSector.Food, 0x1C2B2E, 0xC8503A, BrandMark.Circle, none + "; searched for 'Hanabe restaurant japanese': no chain, only Hanabi, Hanabishi and Hanano (other names)");
            Add("sofra", "Sofra", BrandSector.Food, 0x8A2B1E, 0xF2E3C2, BrandMark.Bars, none + "; a plain word (a laid table) that many small eateries use; no chain, no logo copied");
            Add("ardovex", "Ardovex Holding", BrandSector.Holding, 0x1C1F24, 0xD9A441, BrandMark.Hex, none + "; nearest names: Ardova (an oil company), Ardix Holding, Ardivo, all clearly different");
            Add("tavro", "Tavro Tur", BrandSector.Bus, 0x0E7C86, 0xF5F1E3, BrandMark.Bars, none + "; nearest names: Artur Tur, Avrora Tur");
            Add("yelvora", "Yelvora", BrandSector.Bus, 0xB3261E, 0xF6D04D, BrandMark.Triangle, none + "; searched 'Yelvora otobüs turizm': no firm, nearest is Yelken Turizm");
            Add("menzora", "Menzora", BrandSector.Bus, 0xE8E4D8, 0xE06A1B, BrandMark.Circle, none + "; searched 'Menzora otobüs turizm': no firm of this or a close name");
            Add("karvelin", "Karvelin", BrandSector.Bus, 0x1F6B3A, 0xF4F1E6, BrandMark.Star, none + "; searched 'Karvelin seyahat otobüs': no firm of this name");
        }

        static void Add(string id, string name, BrandSector sector, int main, int accent, BrandMark mark, string seen)
        {
            Brand b = new Brand();
            b.Id = id; b.Name = name; b.Sector = sector; b.Main = main; b.Accent = accent; b.Mark = mark; b.Seen = seen;
            all.Add(b);
        }

        public static IList<Brand> All { get { return all; } }

        public static Brand Find(string id)
        {
            foreach (Brand b in all) if (b.Id == id) return b;
            return null;
        }

        /// <summary>The brands of a sector.</summary>
        public static List<Brand> Of(BrandSector sector) { return all.FindAll(delegate(Brand b) { return b.Sector == sector; }); }

        /// <summary>A brand of a sector for a number (the same number gives the same brand); null when the sector has none yet.</summary>
        public static Brand Pick(BrandSector sector, int number)
        {
            List<Brand> list = Of(sector);
            return list.Count == 0 ? null : list[Math.Abs(number) % list.Count];
        }
    }
}
