// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// One map of the new places, apart from the city: its size, its ground, the places that have a sign over them and the things that stand on it.
    /// The maps are listed in <see cref="AnnexSheets"/>; the header of the street opens the list, a map of its own is shown at a time.
    /// </summary>
    abstract class AnnexSheet
    {
        /// <summary>A short name that stays the same (saved nowhere, used by tests and tools).</summary>
        public abstract string Id { get; }
        /// <summary>The name of the map as a person reads it (English; the painter and the menu translate it).</summary>
        public abstract string Title { get; }
        /// <summary>One line about what is on it.</summary>
        public abstract string Blurb { get; }
        /// <summary>Tiles along each side.</summary>
        public abstract int Size { get; }
        /// <summary>The ground goes on this far beyond the map.</summary>
        public virtual int Margin { get { return 4; } }
        /// <summary>Two roads cross in the middle: both take the tiles from RoadA to RoadB, along i and along j.</summary>
        public abstract double RoadA { get; }
        public double RoadB { get { return RoadA + 2; } }

        /// <summary>How many places have a sign.</summary>
        public abstract int PlaceCount { get; }
        public abstract string PlaceName(int place);
        /// <summary>The middle of a place: where its sign stands, where the view goes when the sign is clicked, and how high the sign is (pixels).</summary>
        public abstract void PlaceCentre(int place, out double i, out double j, out double height);

        /// <summary>The ground of a tile (its lower corner). Beyond the map there is grass, and the roads go on.</summary>
        public abstract AnnexGround GroundAt(int i, int j);
        public abstract IList<AnnexThing> Things { get; }

        /// <summary>The people who walk about on this map; null when the painter of the map has its own.</summary>
        public virtual IList<AnnexWalker> Walkers { get { return null; } }

        /// <summary>True where a drive or lane goes on beyond the map (it is drawn there and no tree stands in it).</summary>
        public virtual bool LaneBeyond(int i, int j) { return false; }

        /// <summary>From this j on there is only water: the roads stop here, and no tree grows beyond.</summary>
        public virtual double ShoreJ { get { return 1e9; } }

        public bool OnRoad(double i, double j) { return j < ShoreJ && ((i >= RoadA && i < RoadB) || (j >= RoadA && j < RoadB)); }

        public bool Inside(double i, double j) { return i >= 0 && j >= 0 && i < Size && j < Size; }
    }

    /// <summary>The first map: the clock tower, the shuttle station, the factories and the military zone (the numbers are those of <see cref="AnnexMap"/>).</summary>
    sealed class MainSheet : AnnexSheet
    {
        public override string Id { get { return "main"; } }
        public override string Title { get { return "Landmarks"; } }
        public override string Blurb { get { return "Clock tower, shuttle station, factories and a military zone"; } }
        public override int Size { get { return AnnexMap.Size; } }
        public override int Margin { get { return AnnexMap.Margin; } }
        public override double RoadA { get { return AnnexMap.RoadA; } }
        public override int PlaceCount { get { return 4; } }
        public override string PlaceName(int place) { return AnnexMap.Name((AnnexPlace)place); }
        public override void PlaceCentre(int place, out double i, out double j, out double height) { AnnexMap.Centre((AnnexPlace)place, out i, out j, out height); }
        public override AnnexGround GroundAt(int i, int j) { return AnnexMap.GroundAt(i, j); }
        public override IList<AnnexThing> Things { get { return AnnexMap.Things; } }
    }

    /// <summary>
    /// The map of the homes: the apartment blocks, the gated sites with their pools and garages, the church and the cemetery.
    /// It grows with the phases that fill it; the ground and the roads are here from the start.
    /// </summary>
    sealed class LivingSheet : AnnexSheet
    {
        public const int Dim = 64;
        readonly List<AnnexThing> things = new List<AnnexThing>();

        public override string Id { get { return "living"; } }
        public override string Title { get { return "Homes"; } }
        public override string Blurb { get { return "Apartment blocks, gated sites with pools, a church and a cemetery"; } }
        public override int Size { get { return Dim; } }
        public override double RoadA { get { return 31; } }
        public override int PlaceCount { get { return 1; } }
        public override string PlaceName(int place) { return "Homes"; }
        public override void PlaceCentre(int place, out double i, out double j, out double height) { i = 32; j = 32; height = 60; }
        public override IList<AnnexThing> Things { get { if (!built) Build(); return things; } }
        bool built;

        void Build()
        {
            built = true;
            // the four blocks of flats, one in each quarter, their fronts to the roads
            double[][] at = { new[] { 9.0, 12.0 }, new[] { 41.0, 12.0 }, new[] { 9.0, 44.0 }, new[] { 41.0, 44.0 } };
            for (int k = 0; k < Apartments.All.Length; k++)
            {
                ApartmentDesign d = Apartments.All[k];
                AnnexThing t = new AnnexThing();
                t.Kind = AnnexKind.Apartment; t.Seed = d.Id;
                t.I0 = at[k][0]; t.J0 = at[k][1]; t.I1 = t.I0 + d.Plan.Width; t.J1 = t.J0 + d.Plan.Depth; t.Height = d.Plan.Height + 8;
                t.Enter = "entrance:" + d.Id;
                things.Add(t);
            }
        }

        public override AnnexGround GroundAt(int i, int j)
        {
            double ci = i + 0.5, cj = j + 0.5;
            if (OnRoad(ci, cj)) return AnnexGround.Road;
            if (!Inside(ci, cj)) return AnnexGround.Grass;
            if ((ci >= RoadA - 1 && ci < RoadB + 1) || (cj >= RoadA - 1 && cj < RoadB + 1)) return AnnexGround.Pavement;
            return AnnexGround.Grass;
        }
    }

    /// <summary>The list of the maps of new places.</summary>
    static class AnnexSheets
    {
        static readonly List<AnnexSheet> all = new List<AnnexSheet>();

        static AnnexSheets()
        {
            all.Add(new MainSheet());
            all.Add(new LivingSheet());
            all.Add(new SitesSheet());
            all.Add(new ChurchSheet());
            all.Add(new CivicSheet());
            all.Add(new CommerceSheet());
            all.Add(new TransportSheet());
            all.Add(new SeaSheet());
            all.Add(new ZooSheet());
        }

        public static IList<AnnexSheet> All { get { return all; } }

        /// <summary>The map of an id; the first one when there is none of that name.</summary>
        public static AnnexSheet Get(string id)
        {
            foreach (AnnexSheet s in all) if (s.Id == id) return s;
            return all[0];
        }
    }
}
