// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The city outside the office: roads, pavements and lots in a regular grid, what stands on each lot (houses, flats, offices, shops,
    // parks), and the cars and people that move through it. Plain data; the cars and people are functions of the time, so the city goes on
    // flowing whether or not anybody looks at it. WorldArt.cs draws it (isometric: i to the lower right, j to the lower left).

    static partial class City
    {
        public const int P = 9;                          // one block: 2 tiles of road, 1 of pavement, 5 of lot, 1 of pavement
        public const int OursBi = 1, OursBj = 1;

        public static int Block(int k) { return k >= 0 ? k / P : -((-k + P - 1) / P); }
        public static int Loc(int k) { int m = k % P; return m < 0 ? m + P : m; }

        public static int Hash(int a, int b, int s)
        {
            unchecked
            {
                int h = a * 374761393 + b * 668265263 + s * 1274126177;
                h = (h ^ (h >> 13)) * 1274126177;
                return (h ^ (h >> 16)) & 0x7fffffff;
            }
        }

        static readonly Dictionary<long, CityLot> lots = new Dictionary<long, CityLot>();

        /// <summary>The lots of the map in use, in a fixed order (what a map file keeps).</summary>
        public static List<CityLot> AllLots()
        {
            List<CityLot> l = new List<CityLot>();
            for (int bi = CityMap.BiMin; bi <= CityMap.BiMax; bi++)
                for (int bj = CityMap.BjMin; bj <= CityMap.BeachBj; bj++) l.Add(Lot(bi, bj));
            return l;
        }

        /// <summary>Puts the lots of a map file in place of the ones made from the rules.</summary>
        public static void InstallLots(IEnumerable<CityLot> list)
        {
            foreach (CityLot l in list) lots[((long)l.Bi << 32) ^ (uint)l.Bj] = l;
        }

        /// <summary>Forgets every lot (a new map is made).</summary>
        public static void Reset() { lots.Clear(); }

        static int HS(int a, int b, int s) { return Hash(a, b, s + CityMap.Seed * 131); }

        public static CityLot Lot(int bi, int bj)
        {
            CityMap.Ensure();
            MapGenerator.Prepare();
            long key = ((long)bi << 32) ^ (uint)bj;
            CityLot l;
            if (lots.TryGetValue(key, out l)) return l;
            l = Make(bi, bj);
            ClampToTramStreet(l);
            ClearFootbridges(l);
            ShowPatrolCar(l);
            lots[key] = l;
            return l;
        }

        /// <summary>The tram street is as wide as the avenue and takes the pavement column of each side: the buildings of the two lots beside it keep one column free, and no tree stands on that pavement.</summary>
        static void ClampToTramStreet(CityLot l)
        {
            if ((l.Bi != CityFlow.TramStreet - 1 && l.Bi != CityFlow.TramStreet) || l.Bj >= CityMap.BeachBj || l.Kind == LotKind.River || l.Kind == LotKind.Part || l.Kind == LotKind.Airport || l.Kind == LotKind.Forecourt) return;
            bool west = l.Bi == CityFlow.TramStreet - 1;                                   // the lot on the west side (its last column, i = 43) or on the east side (its first, i = 48)
            bool tooWide = false;
            foreach (CityBuilding b in l.Buildings)
                if (b.Kind != 13 && (west ? b.I0 + b.W > l.A + 4.0 + 1e-6 : b.I0 < l.A + 1.0 - 1e-6)) tooWide = true;
            if (tooWide)                                                                   // the whole row of buildings is squeezed into the four columns that are left (so nothing overlaps)
                foreach (CityBuilding b in l.Buildings)
                {
                    if (b.Kind == 13) continue;
                    double old = b.DoorI, o = l.A + (west ? 0 : 1), f = 0.8;
                    b.I0 = o + (b.I0 - l.A) * f; b.W = b.W * f;
                    if (west && b.I0 + b.W > l.A + 4.0) b.W = l.A + 4.0 - b.I0;
                    b.DoorI = o + (old - l.A) * f;
                    int di = (int)Math.Floor(b.DoorI) - l.A, dj = (int)Math.Ceiling(b.J0 + b.D) - l.B;
                    if (di >= 0 && di < 5 && dj >= 0 && dj < 5) l.Tiles[di, dj] = Ground.Path;
                }
            l.Trees.RemoveAll(delegate(CityTree t) { return west ? t.I >= l.A + 4.0 : t.I < l.A + 1.0; });
        }

        /// <summary>
        /// True where a footbridge over the avenue stands (its deck and its two stairs along the pavements), made wider by a margin on every side. Nothing else may stand there:
        /// a lamp or a tree inside the bridge is drawn through its steps and rails.
        /// </summary>
        public static bool NearFootbridge(double i, double j, double margin)
        {
            for (int n = 0; n < CityFlow.StopI.Length; n++)
            {
                double ib = CityFlow.BridgeI(n);
                if (InBox(i, j, ib - 0.4, ib + 0.4, 16.2, 21.8, margin)) return true;                         // the deck over the avenue
                if (InBox(i, j, ib - 3.45, ib - 0.35, 16.05, 16.65, margin)) return true;                     // the stair on the north pavement
                if (InBox(i, j, ib + 0.35, ib + 3.45, 21.35, 21.95, margin)) return true;                     // the stair on the south pavement
            }
            return false;
        }

        static bool InBox(double i, double j, double i0, double i1, double j0, double j1, double m) { return i > i0 - m && i < i1 + m && j > j0 - m && j < j1 + m; }

        /// <summary>No tree and no post stands round the patrol car in front of the police station or between it and the viewer, so one can see it.</summary>
        static void ShowPatrolCar(CityLot l)
        {
            CityProp car = l.Props.Find(delegate(CityProp p) { return p.Kind == 11; });
            if (car == null) return;
            double i = car.I, j = car.J;
            l.Trees.RemoveAll(delegate(CityTree t) { return InBox(t.I, t.J, i - 1.2, i + 1.8, j - 0.5, j + 1.6, 0); });
            l.Props.RemoveAll(delegate(CityProp p) { return p.Kind != 11 && p.Kind != 12 && InBox(p.I, p.J, i - 1.2, i + 1.8, j - 0.5, j + 1.6, 0); });
        }

        /// <summary>Takes away the trees and things that would stand in a footbridge (a tree needs more room than a post: its crown is wide).</summary>
        static void ClearFootbridges(CityLot l)
        {
            l.Trees.RemoveAll(delegate(CityTree t) { return NearFootbridge(t.I, t.J, 1.0); });
            l.Props.RemoveAll(delegate(CityProp p) { return p.Kind != 47 && p.Kind != 48 && NearFootbridge(p.I, p.J, 0.6); });
        }

        static readonly LotKind[] Table = { LotKind.House, LotKind.Houses, LotKind.Apartment, LotKind.Park, LotKind.House, LotKind.Office, LotKind.Houses, LotKind.Shop, LotKind.Apartment, LotKind.Pond, LotKind.House, LotKind.Office };

        static readonly int[] HouseWalls = { 0xC8765A, 0xE0B860, 0xE8DCC0, 0x8FA8C0, 0xB86A6A, 0xD9A066 };
        static readonly int[] HouseRoofs = { 0x4A4658, 0x6B4A3A, 0x3F6B6B, 0x7A3B34, 0x56506A };
        static readonly int[] FlatWalls = { 0x7A6E8A, 0xA89C8A, 0x6E7A6A, 0xB08A70, 0x8A8AA0 };
        static readonly int[] OfficeWalls = { 0x9AA6B4, 0xC9C2B0, 0xA9B4A0 };
        static readonly int[] ShopWalls = { 0xC7A58A, 0xB8C4A0, 0xD0B08A };

        /// <summary>The lots round our office are the ones people look for: a bank, a mosque, a police station, a doner place and a coffee house.</summary>
        static LotKind Special(int bi, int bj, LotKind other)
        {
            if (bi == 0 && bj == 1) return LotKind.Bank;
            if (bi == 1 && bj == 0) return LotKind.Mosque;
            if (bi == 2 && bj == 1) return LotKind.Police;
            if (bi == 1 && bj == 2) return LotKind.Doner;
            if (bi == 2 && bj == 2) return LotKind.Coffee;
            return other;
        }

        /// <summary>What a lot would be without the long complexes: the lots round our office are fixed, the others come from the seed.</summary>
        internal static LotKind BaseKind(int bi, int bj)
        {
            int h = HS(bi, bj, 1);
            LotKind k = (bi == OursBi && bj == OursBj) ? LotKind.Ours : Special(bi, bj, Table[h % Table.Length]);
            if (k == LotKind.Office && (h >> 4) % 3 == 0) k = LotKind.Plaza;
            if (bi == CityMap.RiverBi) return LotKind.River;
            if (Airport.LotIn(bi, bj)) return LotKind.Airport;
            if (Forecourt.LotIn(bi, bj)) return LotKind.Forecourt;
            if (k == LotKind.Ours || k == LotKind.Bank || k == LotKind.Mosque || k == LotKind.Police || k == LotKind.Doner || k == LotKind.Coffee) return k;
            // the big places of the city are in the same lots on every map; the edge to the north is one big building site
            if (bi == 0 && bj == 0) return LotKind.School;                   // the school with its yard (to the west) and its gym (to the north), side by side across walks
            if (bi == -1 && bj == 0) return LotKind.Yard;
            if (bi == 0 && bj == -1) return LotKind.Gym;
            if (bi == 2 && bj == 0) return LotKind.Post;
            if (bi == 5 && bj == 1) return LotKind.Fire;
            if (bi == 5 && bj == 0) return LotKind.Hospital;
            if (bi == 3 && bj == 1) return LotKind.Mall;
            if (bi == 4 && bj == 1) return LotKind.Garage;
            if (bi == 3 && bj == 0) return LotKind.Library;
            if (bi == 4 && (bj == 0 || bj == -1)) return LotKind.Funfair;
            if (bj <= -3 || (bj == -2 && HS(bi, bj, 3) % 100 < 55)) return LotKind.Site;
            return k;
        }
    }
}
