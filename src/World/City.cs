// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The city outside the office: roads, pavements and lots in a regular grid, what stands on each lot (houses, flats, offices, shops,
    // parks), and the cars and people that move through it. Plain data; the cars and people are functions of the time, so the city goes on
    // flowing whether or not anybody looks at it. WorldArt.cs draws it (isometric: i to the lower right, j to the lower left).

    enum Ground { Grass, Road, Sidewalk, Path, Plaza, Water, Flowers, Walk, Parking, Boardwalk, Sand, WetSand, Sea, Rock, Dirt, Pit, Slab, Tram, Court }

    enum LotKind { Ours, House, Houses, Apartment, Office, Shop, Park, Pond, Bank, Mosque, Police, Doner, Coffee, Wing, Plaza, Beach, Part, Site, Mall, Garage, Funfair, Library, River, School, Yard, Gym, Fire, Hospital, Post, Station }

    /// <summary>A building. (I0, J0) is its back corner (the smallest i and j), W along i, D along j; its front and door look towards +j.</summary>
    sealed class CityBuilding
    {
        public double I0, J0, W, D;
        public int Floors;
        public double FloorH;
        public int Kind;                 // 0 house, 1 flats, 2 office, 3 shop, 4 ours, 5 bank, 6 mosque, 7 police station, 8 doner place, 9 coffee house, 10 wing of a long complex of flats, 11 glass tower, 12 glass pavilion, 13 sky bridge
        public double Z0;                // a building that is raised (a sky bridge) starts this high above the ground (pixels)
        public int Wall, Roof, Trim;
        public bool RidgeAlongI;
        public int Seed;
        public string Name;              // set for the buildings one can click
        public double DoorI;
    }

    sealed class CityTree { public double I, J; public int Kind, Seed; }

    /// <summary>Something small on the ground: 0 bench, 1 street lamp, 2 hedge along i (one tile), 3 hedge along j, 4 bush, 5 bin, 6 flower tub, 7 stop sign, 8 table with a sunshade, 9 speed limit sign, 10 crossing sign, 11 parked police car, 12 flag pole, 13 fountain, 14 flower bed, 16 row of shrubs, 17 flowering shrub, 18 reeds; on the coast 19 sunshade, 20 lounger, 21 lifeguard chair, 22 lifeguard hut, 24 towel, 25 beach shower, 26 kiosk, 27 volleyball net, 28 car park sign.</summary>
    sealed class CityProp { public double I, J; public int Kind, Seed; }

    sealed class CityLot
    {
        public LotKind Kind;
        public int Bi, Bj, A, B;         // the lot covers a..a+4 and b..b+4
        public List<CityBuilding> Buildings = new List<CityBuilding>();
        public List<CityTree> Trees = new List<CityTree>();
        public List<CityProp> Props = new List<CityProp>();
        public Ground[,] Tiles = new Ground[5, 5];
    }

    static class City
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

        /// <summary>Forgets every lot (a new map is made).</summary>
        public static void Reset() { lots.Clear(); }

        static int HS(int a, int b, int s) { return Hash(a, b, s + CityMap.Seed * 131); }

        public static CityLot Lot(int bi, int bj)
        {
            CityMap.Ensure();
            long key = ((long)bi << 32) ^ (uint)bj;
            CityLot l;
            if (lots.TryGetValue(key, out l)) return l;
            l = Make(bi, bj);
            ClampToTramStreet(l);
            lots[key] = l;
            return l;
        }

        /// <summary>The tram street is as wide as the avenue and takes the pavement column of each side: the buildings of the two lots beside it keep one column free, and no tree stands on that pavement.</summary>
        static void ClampToTramStreet(CityLot l)
        {
            if ((l.Bi != CityFlow.TramStreet - 1 && l.Bi != CityFlow.TramStreet) || l.Bj >= CityMap.BeachBj || l.Kind == LotKind.River || l.Kind == LotKind.Part) return;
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
            if (k == LotKind.Ours || k == LotKind.Bank || k == LotKind.Mosque || k == LotKind.Police || k == LotKind.Doner || k == LotKind.Coffee) return k;
            // the big places of the city are in the same lots on every map; the edge to the north is one big building site
            if (bi == 0 && bj == 0) return LotKind.School;                   // the school with its yard (to the west) and its gym (to the north), side by side across walks
            if (bi == -1 && bj == 0) return LotKind.Yard;
            if (bi == 0 && bj == -1) return LotKind.Gym;
            if (bi == 2 && bj == 0) return LotKind.Post;
            if (bi == 5 && bj == 1) return LotKind.Fire;
            if (bi == 5 && bj == 0) return LotKind.Hospital;
            if (bj == -4 && bi == 5) return LotKind.Station;                                              // the train station (the lines run below the city; one will go down into the station)
            if (bi == 3 && bj == 1) return LotKind.Mall;
            if (bi == 4 && bj == 1) return LotKind.Garage;
            if (bi == 3 && bj == 0) return LotKind.Library;
            if (bi == 4 && (bj == 0 || bj == -1)) return LotKind.Funfair;
            if (bj <= -3 || (bj == -2 && HS(bi, bj, 3) % 100 < 55)) return LotKind.Site;
            return k;
        }

        static CityLot Make(int bi, int bj)
        {
            CityLot l = new CityLot();
            l.Bi = bi; l.Bj = bj; l.A = bi * P + 3; l.B = bj * P + 3;
            int h = HS(bi, bj, 1);
            for (int x = 0; x < 5; x++) for (int y = 0; y < 5; y++) l.Tiles[x, y] = Ground.Grass;
            if (bj == CityMap.BeachBj)                                              // the things of the coast
            {
                l.Kind = LotKind.Beach; l.A = bi * P; l.B = CityMap.PavJ;
                CityMap.FillBeachLot(l, bi);
                return l;
            }
            if (bi < CityMap.BiMin || bi > CityMap.BiMax || bj < CityMap.BjMin || bj > CityMap.BjMax) { l.Kind = LotKind.Part; return l; }
            MapWing wing = CityMap.WingAt(bi, bj);
            l.Kind = wing != null ? LotKind.Wing : BaseKind(bi, bj);
            int a = l.A, b = l.B;
            switch (l.Kind)
            {
                case LotKind.School:
                    {
                        CityBuilding sc = new CityBuilding();
                        sc.I0 = a + 0.1; sc.J0 = b + 0.5; sc.W = 4.8; sc.D = 3.2; sc.Floors = 3; sc.FloorH = 12; sc.Kind = 20;
                        sc.Wall = 0xB05642; sc.Roof = 0x5A5560; sc.Trim = 0xF2EEE6; sc.Seed = h; sc.DoorI = sc.I0 + 2.4;
                        l.Buildings.Add(sc);
                        FrontPlaza(l, sc);
                        AddProp(l, a + 0.4, b + 4.4, 12, 1); AddTree(l, a + 4.7, b + 4.5, 0, h); AddProp(l, a + 4.1, b + 4.3, 0, 0); AddProp(l, a + 1.0, b + 4.5, 6, h);
                        break;
                    }
                case LotKind.Yard:
                    // the school yard: a court with lines, hoops, a climbing frame and swings, a low fence, trees
                    for (int x = 0; x < 5; x++) for (int y = 0; y < 5; y++) l.Tiles[x, y] = (x >= 1 && x <= 3 && y >= 1 && y <= 3) ? Ground.Court : Ground.Grass;
                    AddProp(l, a + 1.1, b + 2.0, 49, 0); AddProp(l, a + 3.9, b + 2.0, 49, 1); AddProp(l, a + 0.5, b + 0.6, 50, 0); AddProp(l, a + 4.4, b + 0.7, 51, 0);
                    AddTree(l, a + 0.4, b + 4.4, 0, h); AddTree(l, a + 4.6, b + 4.4, 4, h >> 2); AddProp(l, a + 2.5, b + 4.5, 0, 0);
                    for (int x = 0; x < 5; x++) AddProp(l, a + x + 0.5, b + 4.75, 2, h + x);
                    break;
                case LotKind.Gym:
                    {
                        CityBuilding gy = new CityBuilding();
                        gy.I0 = a + 0.2; gy.J0 = b + 0.3; gy.W = 4.6; gy.D = 4.0; gy.Floors = 1; gy.FloorH = 28; gy.Kind = 21;
                        gy.Wall = 0xC9C2B0; gy.Roof = 0x3F68CC; gy.Trim = 0xF2EEE6; gy.Seed = h; gy.DoorI = gy.I0 + 2.3;
                        l.Buildings.Add(gy);
                        for (int x = 0; x < 5; x++) l.Tiles[x, 4] = Ground.Plaza;
                        l.Tiles[2, 4] = Ground.Path;
                        AddTree(l, a + 0.3, b + 4.5, 3, h); AddTree(l, a + 4.7, b + 4.5, 3, h >> 3); AddProp(l, a + 4.0, b + 4.5, 0, 0);
                        break;
                    }
                case LotKind.Fire:
                    {
                        CityBuilding fs = new CityBuilding();
                        fs.I0 = a + 0.2; fs.J0 = b + 0.3; fs.W = 4.6; fs.D = 3.2; fs.Floors = 2; fs.FloorH = 14; fs.Kind = 22;
                        fs.Wall = 0xB05642; fs.Roof = 0x5A5560; fs.Trim = 0xF2EEE6; fs.Seed = h; fs.DoorI = fs.I0 + 2.3;
                        l.Buildings.Add(fs);
                        for (int x = 0; x < 5; x++) { l.Tiles[x, 3] = Ground.Slab; l.Tiles[x, 4] = Ground.Slab; }
                        AddProp(l, a + 1.4, b + 4.1, 52, 0); AddProp(l, a + 4.5, b + 4.4, 12, 0); AddProp(l, a + 3.3, b + 4.6, 38, 0);
                        break;
                    }
                case LotKind.Hospital:
                    {
                        CityBuilding hp = new CityBuilding();
                        hp.I0 = a + 0.1; hp.J0 = b + 0.3; hp.W = 4.8; hp.D = 3.7; hp.Floors = 5; hp.FloorH = 10; hp.Kind = 23;
                        hp.Wall = 0xE8ECEE; hp.Roof = 0x6A7078; hp.Trim = 0xF2EEE6; hp.Seed = h; hp.DoorI = hp.I0 + 2.4;
                        l.Buildings.Add(hp);
                        FrontPlaza(l, hp);
                        AddProp(l, a + 4.5, b + 4.4, 52, 1); AddTree(l, a + 0.4, b + 4.5, 5, h); AddProp(l, a + 1.1, b + 4.3, 0, 0);
                        break;
                    }
                case LotKind.Post:
                    {
                        CityBuilding po = new CityBuilding();
                        po.I0 = a + 0.6; po.J0 = b + 0.6; po.W = 3.8; po.D = 3.0; po.Floors = 2; po.FloorH = 12; po.Kind = 24;
                        po.Wall = 0xE2CFA6; po.Roof = 0x7A3B34; po.Trim = 0xF2EEE6; po.Seed = h; po.DoorI = po.I0 + 1.9;
                        l.Buildings.Add(po);
                        FrontPlaza(l, po);
                        AddProp(l, a + 0.4, b + 4.2, 53, 0); AddProp(l, a + 4.5, b + 4.2, 53, 1); AddTree(l, a + 0.3, b + 0.3, 0, h); AddTree(l, a + 4.7, b + 0.4, 3, h >> 3);
                        break;
                    }
                case LotKind.Station:
                    {
                        for (int x = 0; x < 5; x++) for (int y = 0; y < 5; y++) l.Tiles[x, y] = Ground.Plaza;
                        CityBuilding st = new CityBuilding();
                        st.I0 = a + 0.1; st.J0 = b + 0.1; st.W = 4.8; st.D = 3.9; st.Floors = 2; st.FloorH = 15; st.Kind = 25;
                        st.Wall = 0xC9C2B0; st.Roof = 0x6A7078; st.Trim = 0xF2EEE6; st.Seed = h; st.DoorI = st.I0 + 2.4;
                        l.Buildings.Add(st);
                        for (int x = 0; x < 5; x++) l.Tiles[x, 4] = Ground.Plaza;
                        l.Tiles[2, 4] = Ground.Path;
                        AddProp(l, a + 0.4, b + 4.5, 12, 0); AddProp(l, a + 4.6, b + 4.5, 0, 0); AddTree(l, a + 1.0, b + 4.6, 0, h);
                        break;
                    }
                case LotKind.River:
                    // the parapets of the bridges where the streets along i cross the river
                    for (int kk = bj + 1; kk >= (bj == CityMap.BjMin ? bj : bj + 1); kk--)
                        for (int x = CityMap.RiverI0; x <= CityMap.RiverI1; x++) { AddProp(l, x, kk * P - 0.85, 40, 0); AddProp(l, x, kk * P + 2.85, 40, 0); }
                    AddProp(l, a - 0.3, b + 0.5, 18, h); AddProp(l, a + 5.4, b + 3.5, 18, h >> 3);
                    break;
                case LotKind.Site:
                    MakeSite(l, a, b, h);
                    break;
                case LotKind.Mall:
                    {
                        CityBuilding m = new CityBuilding();
                        m.I0 = a + 0.1; m.J0 = b + 0.3; m.W = 4.8; m.D = 4.1; m.Floors = 3; m.FloorH = 15; m.Kind = 15;
                        m.Wall = 0xC9C2B0; m.Roof = 0x6A7078; m.Trim = 0xF2EEE6; m.Seed = h; m.DoorI = m.I0 + 2.4;
                        l.Buildings.Add(m);
                        CityBuilding br = new CityBuilding();
                        br.I0 = m.I0 + m.W; br.J0 = m.J0 + 1.2; br.W = P - m.W; br.D = 1.6; br.Floors = 1; br.Z0 = 30; br.FloorH = 40; br.Kind = 13; br.Wall = m.Wall; br.Roof = 0x6A7078; br.Trim = 0xE8ECEE; br.Seed = h; br.DoorI = br.I0;
                        l.Buildings.Add(br);
                        for (int x = 0; x < 5; x++) { l.Tiles[x, 4] = Ground.Plaza; }
                        l.Tiles[2, 4] = l.Tiles[2, 3] = Ground.Path;
                        AddProp(l, a + 0.4, b + 4.4, 12, 0); AddProp(l, a + 4.6, b + 4.4, 12, 1); AddProp(l, a + 1.3, b + 4.5, 6, h); AddProp(l, a + 3.7, b + 4.5, 6, h >> 2);
                        break;
                    }
                case LotKind.Garage:
                    {
                        CityBuilding gg = new CityBuilding();
                        gg.I0 = a + 0.2; gg.J0 = b + 0.4; gg.W = 4.6; gg.D = 4.2; gg.Floors = 6; gg.FloorH = 9; gg.Kind = 16;
                        gg.Wall = 0xA8A8A0; gg.Roof = 0x6A7078; gg.Trim = 0xE8ECEE; gg.Seed = h; gg.DoorI = gg.I0 + 2.3;
                        l.Buildings.Add(gg);
                        for (int x = 0; x < 5; x++) l.Tiles[x, 4] = Ground.Parking;
                        AddProp(l, a + 4.8, b + 4.5, 1, 0); AddTree(l, a + 0.3, b + 4.6, 3, h);
                        break;
                    }
                case LotKind.Library:
                    {
                        CityBuilding lb = new CityBuilding();
                        lb.I0 = a + 0.3; lb.J0 = b + 0.3; lb.W = 4.4; lb.D = 3.4; lb.Floors = 2; lb.FloorH = 20; lb.Kind = 18;
                        lb.Wall = 0xE6DCC4; lb.Roof = 0x7A7F8C; lb.Trim = 0xF2EEE6; lb.Seed = h; lb.DoorI = lb.I0 + 2.2;
                        l.Buildings.Add(lb);
                        for (int x = 0; x < 5; x++) { l.Tiles[x, 4] = Ground.Plaza; l.Tiles[x, 3] = Ground.Plaza; }
                        l.Tiles[2, 3] = l.Tiles[2, 4] = Ground.Path;
                        AddTree(l, a + 0.3, b + 4.5, 0, h); AddTree(l, a + 4.7, b + 4.5, 0, h >> 3); AddProp(l, a + 1.1, b + 4.3, 0, 0); AddProp(l, a + 3.9, b + 4.3, 0, 0);
                        AddProp(l, a + 2.5, b + 4.9, 6, h);
                        break;
                    }
                case LotKind.Funfair:
                    MakeFunfair(l, a, b, bj, h);
                    break;
                case LotKind.Wing:
                    {
                        // a long complex of flats: wings in the same colour, side by side with a walk between them and a bridge over the walk
                        int hw = HS(wing.Bi0, wing.Bj0, 5);
                        CityBuilding f = new CityBuilding();
                        if (wing.AlongI) { f.I0 = a + 0.1; f.J0 = b + 1.2; f.W = 4.8; f.D = 2.6; }
                        else { f.I0 = a + 0.2; f.J0 = b + 0.3; f.W = 4.6; f.D = 4.4; }
                        f.Floors = 6 + (hw >> 4) % 3 + (wing.Index == 1 ? 1 : 0); f.FloorH = 9; f.Kind = 10;
                        f.Wall = FlatWalls[(hw >> 3) % FlatWalls.Length]; f.Roof = 0x5A5560; f.Trim = 0xDDD6C8; f.Seed = hw + wing.Index * 17; f.DoorI = f.I0 + f.W / 2;
                        l.Buildings.Add(f);
                        FrontPlaza(l, f);
                        if (wing.Index < wing.Count - 1)
                        {
                            CityBuilding br = new CityBuilding();
                            if (wing.AlongI) { br.I0 = f.I0 + f.W; br.J0 = f.J0 + 0.5; br.W = P - f.W; br.D = 1.6; }
                            else { br.I0 = f.I0 + 1.5; br.J0 = f.J0 + f.D; br.W = 1.6; br.D = P - f.D; }
                            br.Floors = 1; br.Z0 = 27; br.FloorH = 37; br.Kind = 13; br.Wall = f.Wall; br.Roof = 0x6A7078; br.Trim = 0xE8ECEE; br.Seed = hw; br.DoorI = br.I0;
                            l.Buildings.Add(br);
                        }
                        AddTree(l, a + 0.4, b + 4.4, 1, h); AddTree(l, a + 4.6, b + 4.4, 0, h >> 3);
                        AddProp(l, a + 2.6, b + 4.5, 6, h);
                        break;
                    }
                case LotKind.Plaza:
                    {
                        // a glass tower with a low glass pavilion beside it, and a paved square with a fountain in front
                        CityBuilding t = new CityBuilding();
                        t.I0 = a + 0.3; t.J0 = b + 0.2; t.W = 2.8; t.D = 2.8; t.Floors = 11 + (h >> 3) % 6; t.FloorH = 9; t.Kind = 11;
                        t.Wall = 0x5C94BA; t.Roof = 0x6A7078; t.Trim = 0xE8ECEE; t.Seed = h; t.DoorI = t.I0 + 1.4;
                        l.Buildings.Add(t);
                        CityBuilding pv = new CityBuilding();
                        pv.I0 = a + 3.3; pv.J0 = b + 1.0; pv.W = 1.6; pv.D = 2.0; pv.Floors = 2; pv.FloorH = 11; pv.Kind = 12;
                        pv.Wall = 0x8EC0DE; pv.Roof = 0x6A7078; pv.Trim = 0xE8ECEE; pv.Seed = h >> 2; pv.DoorI = pv.I0 + 0.8;
                        l.Buildings.Add(pv);
                        for (int x = 0; x < 5; x++) { l.Tiles[x, 3] = Ground.Plaza; l.Tiles[x, 4] = Ground.Plaza; }
                        l.Tiles[3, 3] = l.Tiles[3, 4] = Ground.Path;
                        AddProp(l, a + 1.5, b + 3.9, 13, 0);
                        AddTree(l, a + 0.4, b + 4.5, 0, h); AddTree(l, a + 4.6, b + 4.5, 3, h >> 3);
                        AddProp(l, a + 2.9, b + 4.5, 0, 0);
                        break;
                    }
                case LotKind.Ours:
                    {
                        CityBuilding o = new CityBuilding();
                        o.I0 = WorldScene.OfficeI0; o.J0 = WorldScene.OfficeJ0; o.W = WorldScene.OfficeW; o.D = WorldScene.OfficeD;
                        o.Floors = WorldScene.OfficeFloors; o.FloorH = WorldScene.FloorHeight; o.Kind = 4;
                        o.Wall = 0xE3CFA6; o.Roof = 0x8A4B3A; o.Trim = 0xF2EEE6; o.Seed = 4; o.Name = "office"; o.DoorI = WorldScene.DoorI;
                        l.Buildings.Add(o);
                        for (int x = 0; x < 5; x++) { l.Tiles[x, 3] = Ground.Plaza; l.Tiles[x, 4] = Ground.Plaza; }
                        l.Tiles[1, 3] = l.Tiles[1, 4] = Ground.Path;
                        l.Tiles[4, 0] = l.Tiles[4, 1] = l.Tiles[4, 2] = Ground.Flowers;
                        AddTree(l, a + 0.3, b - 0.25, 0, 7);
                        AddProp(l, a + 0.2, b + 4.2, 6, 1); AddProp(l, a + 2.9, b + 3.75, 6, 2);
                        break;
                    }
                case LotKind.House:
                    AddHouse(l, a + 1.0, b + 0.5, 2, 2, h, 0);
                    AddYard(l, h);
                    break;
                case LotKind.Houses:
                    AddHouse(l, a, b + 0.5, 2, 2, h, 1);
                    AddHouse(l, a + 3, b + 1.0, 2, 2, h >> 5, 2);
                    AddYard(l, h);
                    break;
                case LotKind.Apartment:
                    {
                        CityBuilding f = new CityBuilding();
                        f.I0 = a + 1; f.J0 = b + 0.5; f.W = 3; f.D = 3; f.Floors = 5 + h % 3; f.FloorH = 9; f.Kind = 1;
                        f.Wall = FlatWalls[(h >> 3) % FlatWalls.Length]; f.Roof = 0x5A5560; f.Trim = 0xDDD6C8; f.Seed = h; f.DoorI = f.I0 + 1.5;
                        l.Buildings.Add(f);
                        FrontPlaza(l, f);
                        AddTree(l, a + 0.4, b + 4.4, 1, h); AddTree(l, a + 4.6, b + 4.3, 0, h >> 3); AddTree(l, a + 4.5, b + 0.4, 3, h >> 5);
                        AddProp(l, a + 0.3, b + 1.5, 4, h);
                        break;
                    }
                case LotKind.Office:
                    {
                        CityBuilding f = new CityBuilding();
                        f.I0 = a + 0.5; f.J0 = b + 0.3; f.W = 4; f.D = 3; f.Floors = 3 + h % 2; f.FloorH = 10; f.Kind = 2;
                        f.Wall = OfficeWalls[(h >> 3) % OfficeWalls.Length]; f.Roof = 0x6A7078; f.Trim = 0xE8ECEE; f.Seed = h; f.DoorI = f.I0 + 2;
                        l.Buildings.Add(f);
                        FrontPlaza(l, f);
                        AddTree(l, a + 0.3, b + 4.3, 0, h); AddTree(l, a + 4.6, b + 4.4, 2, h >> 4);
                        AddProp(l, a + 2.7, b + 4.4, 0, h);
                        break;
                    }
                case LotKind.Shop:
                    {
                        CityBuilding f = new CityBuilding();
                        f.I0 = a; f.J0 = b + 0.8; f.W = 5; f.D = 2; f.Floors = 1 + h % 2; f.FloorH = 12; f.Kind = 3;
                        f.Wall = ShopWalls[(h >> 3) % ShopWalls.Length]; f.Roof = 0x7A5A4A; f.Trim = 0xF0E8D8; f.Seed = h; f.DoorI = f.I0 + 3.5;
                        l.Buildings.Add(f);
                        for (int x = 0; x < 5; x++) { l.Tiles[x, 3] = Ground.Plaza; l.Tiles[x, 4] = Ground.Plaza; }
                        AddTree(l, a + 0.4, b + 0.2, 0, h); AddTree(l, a + 4.5, b + 0.3, 3, h >> 3);
                        AddProp(l, a + 1.3, b + 3.7, 0, h); AddProp(l, a + 4.6, b + 4.5, 6, h);
                        break;
                    }
                case LotKind.Bank:
                    AddPublic(l, 5, a + 0.3, b + 0.4, 4.4, 3.0, 2, 30, 0xB8B4A8, 0x6A6F7C, h, 2.2);
                    AddTree(l, a + 0.2, b + 4.4, 0, h); AddTree(l, a + 4.7, b + 4.3, 3, h >> 3);
                    AddProp(l, a + 4.85, b + 4.5, 12, 0); AddProp(l, a + 0.5, b + 4.2, 6, h);
                    break;
                case LotKind.Mosque:
                    AddPublic(l, 6, a + 0.4, b + 0.5, 4.0, 3.0, 1, 24, 0xEADFC4, 0x2E8A62, h, 1.5);
                    for (int x = 0; x < 5; x++) l.Tiles[x, 4] = Ground.Plaza;
                    for (int x = 1; x < 4; x++) l.Tiles[x, 3] = Ground.Plaza;
                    AddTree(l, a + 0.2, b + 4.5, 1, h); AddTree(l, a + 4.7, b + 4.4, 0, h >> 2); AddTree(l, a + 0.3, b + 0.15, 1, h >> 4);
                    AddProp(l, a + 4.6, b + 3.4, 0, h);
                    break;
                case LotKind.Police:
                    AddPublic(l, 7, a + 0.4, b + 0.3, 4.0, 3.0, 2, 24, 0xDDE3EE, 0x3A56A0, h, 2.0);
                    AddTree(l, a + 0.2, b + 4.4, 3, h); AddTree(l, a + 4.7, b + 4.4, 3, h >> 3);
                    AddProp(l, a + 3.4, b + 4.0, 11, 1); AddProp(l, a + 4.5, b + 3.5, 12, 1);
                    break;
                case LotKind.Doner:
                    AddPublic(l, 8, a + 0.8, b + 0.7, 3.2, 2.4, 1, 26, 0xD8B890, 0xB8342E, h, 1.6);
                    AddTree(l, a + 0.3, b + 0.3, 0, h); AddTree(l, a + 4.7, b + 0.4, 3, h >> 3);
                    AddProp(l, a + 1.3, b + 3.9, 8, 1); AddProp(l, a + 2.7, b + 4.1, 8, 2); AddProp(l, a + 4.4, b + 3.6, 6, 3);
                    break;
                case LotKind.Coffee:
                    AddPublic(l, 9, a + 0.6, b + 0.7, 3.4, 2.4, 1, 26, 0xB8845A, 0x7A4A2A, h, 1.7);
                    AddTree(l, a + 0.3, b + 0.3, 2, h); AddTree(l, a + 4.7, b + 0.5, 0, h >> 3);
                    AddProp(l, a + 1.2, b + 3.8, 8, 3); AddProp(l, a + 2.6, b + 4.1, 8, 0); AddProp(l, a + 4.2, b + 3.6, 6, 1);
                    break;
                case LotKind.Park:
                    // a cross of paths round a fountain on a small plaza, flower beds, a bench in each quarter turned towards its path, a tree in each corner
                    for (int x = 0; x < 5; x++) { l.Tiles[x, 2] = Ground.Path; l.Tiles[2, x] = Ground.Path; }
                    l.Tiles[2, 2] = Ground.Plaza;
                    l.Tiles[1, 0] = l.Tiles[3, 0] = l.Tiles[1, 4] = l.Tiles[3, 4] = Ground.Flowers;
                    AddTree(l, a + 0.55, b + 0.5, 0, h); AddTree(l, a + 4.45, b + 0.55, 2, h >> 3); AddTree(l, a + 0.5, b + 4.4, 3, h >> 5); AddTree(l, a + 4.5, b + 4.45, 0, h >> 7);
                    AddProp(l, a + 2.5, b + 2.5, 13, 0);
                    AddProp(l, a + 1.15, b + 1.45, 0, 2); AddProp(l, a + 3.85, b + 1.45, 0, 3); AddProp(l, a + 1.5, b + 3.55, 0, 1); AddProp(l, a + 3.5, b + 3.55, 0, 1);
                    AddProp(l, a + 1.0, b + 0.55, 14, 1); AddProp(l, a + 3.9, b + 0.55, 14, 3); AddProp(l, a + 1.0, b + 4.45, 14, 2); AddProp(l, a + 4.0, b + 4.45, 14, 0);
                    AddProp(l, a + 0.45, b + 2.5, 17, 1); AddProp(l, a + 4.55, b + 2.5, 17, 3); AddTree(l, a + 2.5, b + 0.45, 5, h >> 2); AddTree(l, a + 2.5, b + 4.55, 5, h >> 4);
                    break;
                case LotKind.Pond:
                    // a pond with a path all round it, benches on the path looking at the water, trees on the lawn behind
                    for (int x = 0; x < 5; x++) { l.Tiles[x, 0] = Ground.Path; l.Tiles[x, 4] = Ground.Path; l.Tiles[0, x] = Ground.Path; l.Tiles[4, x] = Ground.Path; }
                    for (int x = 1; x < 4; x++) for (int y = 1; y < 3; y++) l.Tiles[x, y] = Ground.Water;
                    AddTree(l, a + 0.5, b + 0.5, 2, h); AddTree(l, a + 4.5, b + 0.5, 0, h >> 3); AddTree(l, a + 1.5, b + 3.5, 3, h >> 5); AddTree(l, a + 3.5, b + 3.55, 0, h >> 7);
                    AddProp(l, a + 2.5, b + 0.5, 0, 0); AddProp(l, a + 2.5, b + 4.5, 0, 1); AddProp(l, a + 0.5, b + 2.5, 0, 2); AddProp(l, a + 4.5, b + 2.5, 0, 3);
                    AddProp(l, a + 0.55, b + 4.45, 4, 0); AddProp(l, a + 1.5, b + 1.0, 18, 1); AddProp(l, a + 3.4, b + 2.9, 18, 2); AddProp(l, a + 3.8, b + 1.05, 18, 3);
                    break;
            }
            if (bj == 1) for (int sn = 0; sn < CityFlow.StopI.Length; sn++) if (Block((int)Math.Floor(CityFlow.StopI[sn] + 1.0)) == bi) AddProp(l, CityFlow.BridgeI(sn), 19.0, 48, 0);
            if (bj == 1) foreach (double st in CityFlow.StopI) if (Block((int)Math.Floor(st)) == bi) { AddProp(l, st + 0.5, 19.0, 47, 0); }        // the platforms in the middle of the avenue
            if (bj == 2) foreach (CityBuilding bd in l.Buildings) if (bd.J0 < b + 1.0 && bd.Kind != 13) bd.J0 = b + 1.0;      // the first row of the lots south of the avenue is its pavement
            if (l.Kind == LotKind.Site || l.Kind == LotKind.River) return l;                  // no gardens, lamps or street trees on a building site or in the river
            // gardens: shrubs and flowers at the front corners and flower beds along the front, on every lot but ours
            if (l.Kind != LotKind.Ours)
            {
                int g1 = HS(bi, bj, 70), g2 = HS(bi, bj, 71);
                AddProp(l, a + 0.55, b + 4.55, g1 % 2 == 0 ? 17 : 16, g1 >> 3);
                AddProp(l, a + 4.45, b + 4.55, g2 % 2 == 0 ? 16 : 17, g2 >> 3);
                if (l.Kind != LotKind.Park && l.Kind != LotKind.Pond)
                {
                    AddProp(l, a + 1.5, b + 4.62, 14, g1 >> 5);
                    if ((g2 >> 6) % 3 != 0) AddProp(l, a + 3.5, b + 4.62, 14, g2 >> 5);
                    AddTree(l, a + 4.7, b + 2.4 + (g1 % 3) * 0.3, (g2 >> 4) % 2 == 0 ? 5 : 6, g1);
                    if ((g1 >> 6) % 2 == 0) AddTree(l, a + 0.3, b + 2.2, 4, g2);
                }
            }
            // street lamps along the pavements: one on each of the two sides that face a road
            AddProp(l, l.Kind == LotKind.Ours ? a + 4.7 : a + 2.5, bj == 1 ? b + 4.55 : b + 5.2, 1, 0);
            AddProp(l, a + 5.2, b + 2.5, 1, 0);
            // a few traffic signs on the corners (not too many; only where there are cars)
            if (l.Kind != LotKind.Ours && bj != 2 && CityMap.IsCarLine(1, bi) && CityMap.IsCarLine(0, bj))
            {
                int sg = HS(bi, bj, 60) % 100;
                if (sg < 18) AddProp(l, a - 0.65, b - 0.7, 7, (h & 1) == 0 ? 3 : 1);
                else if (sg < 32) AddProp(l, a + 5.65, b - 0.7, 10, (h & 1) == 0 ? 2 : 1);
                else if (sg < 42) AddProp(l, a + 2.2, b + 5.2, 9, (h & 1) == 0 ? 0 : 2);
            }
            // beside a walk (a street without cars): benches looking at it, flower tubs and trees on the pavements
            if (l.Kind != LotKind.Ours)
            {
                int w1 = HS(bi, bj, 90);
                if (!CityMap.IsCarLine(0, bj + 1)) { AddProp(l, a + 3.6, b + 5.46, 0, 0); AddProp(l, a + 1.3, b + 5.5, 6, w1); }
                if (!CityMap.IsCarLine(0, bj)) { AddProp(l, a + 1.4, b - 0.46, 0, 1); AddProp(l, a + 3.8, b - 0.5, 6, w1 >> 3); }
                if (!CityMap.IsCarLine(1, bi + 1)) { AddProp(l, a + 5.46, b + 1.6, 0, 2); AddProp(l, a + 5.5, b + 3.7, 6, w1 >> 5); }
                if (!CityMap.IsCarLine(1, bi)) { AddProp(l, a - 0.46, b + 3.2, 0, 3); AddProp(l, a - 0.5, b + 1.0, 6, w1 >> 7); }
            }
            // street trees on the pavements round the lot (not where our own path crosses)
            if (l.Kind != LotKind.Ours)
            {
                for (int k = 0; k < 2; k++)
                {
                    if (CityMap.IsCarLine(0, bj + 1) && bj != 1 && HS(bi, bj, 20 + k) % 100 < 85) AddTree(l, a + 1.2 + k * 2.6, b + 5.25, StreetKind(bi, bj, k), Hash(k, bi, bj));
                    if (CityMap.IsCarLine(1, bi + 1) && HS(bi, bj, 30 + k) % 100 < 85) AddTree(l, a + 5.25, b + 0.9 + k * 2.4, StreetKind(bj, bi, k + 2), Hash(bj, k, bi));
                }
            }
            return l;
        }


        /// <summary>
        /// A building site at the edge of the city: one of four kinds, all fenced: a pit with an excavator and a dump truck; a tower that is only a concrete
        /// frame with a crane; foundations with a concrete mixer and a crane; a yard with containers, pipes, sand and a bulldozer. (Props: 29 excavator, 30 dump
        /// truck, 31 bulldozer, 32 tower crane, 33 container, 34 mixer truck, 35 fence, 36 heap of sand, 37 pipes, 38 cones, 39 site cabin.)
        /// </summary>
        static void MakeSite(CityLot l, int a, int b, int h)
        {
            int v = (h >> 2) % 4;
            for (int x = 0; x < 5; x++) for (int y = 0; y < 5; y++) l.Tiles[x, y] = Ground.Dirt;
            for (int x = 0; x < 5; x++) AddProp(l, a + x + 0.5, b + 4.78, 35, 0);
            for (int y = 0; y < 4; y++) { AddProp(l, a + 5.0, b + y + 0.5, 35, 1); }
            switch (v)
            {
                case 0:
                    for (int x = 1; x < 4; x++) for (int y = 0; y < 4; y++) l.Tiles[x, y] = Ground.Pit;
                    AddProp(l, a + 0.7, b + 1.2, 29, h); AddProp(l, a + 4.1, b + 3.6, 30, h); AddProp(l, a + 0.6, b + 4.2, 38, 0); AddProp(l, a + 4.4, b + 0.5, 36, h);
                    break;
                case 1:
                    {
                        for (int x = 1; x < 4; x++) for (int y = 0; y < 3; y++) l.Tiles[x, y] = Ground.Slab;
                        CityBuilding f = new CityBuilding();
                        f.I0 = a + 1.0; f.J0 = b + 0.3; f.W = 3.0; f.D = 2.6; f.Floors = 3 + (h >> 4) % 7; f.FloorH = 9; f.Kind = 14; f.Wall = 0xA8A8A0; f.Roof = 0x6A7078; f.Trim = 0xE8ECEE; f.Seed = h; f.DoorI = f.I0 + 1.5;
                        l.Buildings.Add(f);
                        AddProp(l, a + 4.4, b + 1.6, 32, h); AddProp(l, a + 0.5, b + 3.9, 33, h); AddProp(l, a + 3.2, b + 3.8, 36, h); AddProp(l, a + 0.4, b + 0.6, 38, 1);
                        break;
                    }
                case 2:
                    for (int x = 0; x < 3; x++) for (int y = 1; y < 4; y++) l.Tiles[x, y] = (x + y) % 2 == 0 ? Ground.Slab : Ground.Pit;
                    AddProp(l, a + 4.0, b + 0.9, 32, h); AddProp(l, a + 3.2, b + 3.8, 34, h); AddProp(l, a + 3.7, b + 1.9, 37, h); AddProp(l, a + 0.4, b + 0.4, 38, 0);
                    break;
                default:
                    AddProp(l, a + 0.9, b + 0.9, 33, h); AddProp(l, a + 2.6, b + 0.9, 33, h >> 3); AddProp(l, a + 3.8, b + 1.0, 39, h); AddProp(l, a + 1.0, b + 2.6, 31, h);
                    AddProp(l, a + 2.5, b + 2.6, 36, h); AddProp(l, a + 3.8, b + 3.0, 37, h); AddProp(l, a + 2.0, b + 4.0, 38, 1);
                    break;
            }
        }

        /// <summary>
        /// The funfair of two lots (bj = -1 and 0, one behind the other across a walk): a gate with an arch, a big wheel, a carousel, a roller coaster, a big top, stalls.
        /// (Props: 41 big wheel, 42 carousel, 43 roller coaster, 44 stall, 45 gate arch, 46 big top.)
        /// </summary>
        static void MakeFunfair(CityLot l, int a, int b, int bj, int h)
        {
            for (int x = 0; x < 5; x++) for (int y = 0; y < 5; y++) l.Tiles[x, y] = (x + y) % 2 == 0 ? Ground.Plaza : Ground.Path;
            if (bj == -1)
            {
                AddProp(l, a + 2.5, b + 2.2, 41, 0); AddProp(l, a + 0.7, b + 0.8, 42, 0); AddProp(l, a + 4.2, b + 0.9, 44, h); AddProp(l, a + 4.3, b + 3.3, 44, h >> 2);
                AddProp(l, a + 0.7, b + 3.7, 44, h >> 4); AddTree(l, a + 4.7, b + 4.6, 4, h); AddTree(l, a + 0.3, b + 4.6, 4, h >> 3);
            }
            else
            {
                AddProp(l, a + 2.5, b + 1.8, 43, 0); AddProp(l, a + 0.9, b + 3.9, 46, 0); AddProp(l, a + 4.2, b + 3.9, 44, h); AddProp(l, a + 2.6, b + 4.6, 45, 0);
                AddTree(l, a + 4.7, b + 0.4, 4, h); AddProp(l, a + 0.4, b + 0.5, 1, 0);
            }
        }

        /// <summary>The trees along the pavements: mostly the street tree, now and then a poplar or a flowering tree.</summary>
        static int StreetKind(int a, int b, int k) { int h = Hash(a, b, 80 + k) % 10; return h < 6 ? 3 : (h < 8 ? 4 : 5); }

        static void AddTree(CityLot l, double i, double j, int kind, int seed)
        {
            foreach (CityBuilding b in l.Buildings)                                  // never inside a building
                if (i > b.I0 - 0.3 && i < b.I0 + b.W + 0.3 && j > b.J0 - 0.3 && j < b.J0 + b.D + 0.3) return;
            CityTree t = new CityTree(); t.I = i; t.J = j; t.Kind = kind; t.Seed = seed & 0xffff;
            l.Trees.Add(t);
        }

        static void AddProp(CityLot l, double i, double j, int kind, int seed)
        {
            CityProp p = new CityProp(); p.I = i; p.J = j; p.Kind = kind; p.Seed = seed & 0xffff;
            l.Props.Add(p);
        }

        /// <summary>A public building (bank, mosque, police station, doner place, coffee house) with paving in front of it and a path to its door.</summary>
        static void AddPublic(CityLot l, int kind, double i0, double j0, double w, double d, int floors, double floorH, int wall, int roof, int h, double doorAt)
        {
            CityBuilding f = new CityBuilding();
            f.I0 = i0; f.J0 = j0; f.W = w; f.D = d; f.Floors = floors; f.FloorH = floorH; f.Kind = kind;
            f.Wall = wall; f.Roof = roof; f.Trim = 0xF2EEE6; f.Seed = h; f.DoorI = i0 + doorAt;
            l.Buildings.Add(f);
            int front = (int)Math.Ceiling(j0 + d) - l.B;
            for (int y = Math.Max(0, front); y < 5; y++) for (int x = 0; x < 5; x++) l.Tiles[x, y] = Ground.Plaza;
            int ti = (int)Math.Floor(f.DoorI) - l.A;
            if (ti >= 0 && ti < 5) for (int y = Math.Max(0, front); y < 5; y++) l.Tiles[ti, y] = Ground.Path;
        }

        static void AddHouse(CityLot l, double i0, double j0, double w, double d, int h, int salt)
        {
            CityBuilding f = new CityBuilding();
            f.I0 = i0; f.J0 = j0; f.W = w; f.D = d; f.Floors = 2; f.FloorH = 9; f.Kind = 0;
            f.Wall = HouseWalls[(h >> (3 + salt)) % HouseWalls.Length]; f.Roof = HouseRoofs[(h >> (5 + salt)) % HouseRoofs.Length]; f.Trim = 0xF2EEE6;
            f.RidgeAlongI = ((h >> (7 + salt)) & 1) == 0; f.Seed = h + salt * 31; f.DoorI = i0 + w / 2;
            l.Buildings.Add(f);
        }

        /// <summary>The yard of a house: grass, a path from each door to the pavement, some flowers, a hedge along the front, trees.</summary>
        static void AddYard(CityLot l, int h)
        {
            foreach (CityBuilding f in l.Buildings)
            {
                int ti = (int)Math.Floor(f.DoorI) - l.A, tj = (int)Math.Ceiling(f.J0 + f.D) - l.B;
                for (int y = Math.Max(0, tj); y < 5; y++) if (ti >= 0 && ti < 5) l.Tiles[ti, y] = Ground.Path;
            }
            for (int x = 0; x < 5; x++)
                for (int y = 0; y < 5; y++)
                    if (l.Tiles[x, y] == Ground.Grass && Hash(x + l.A, y + l.B, 40) % 100 < 28) l.Tiles[x, y] = Ground.Flowers;
            for (int x = 0; x < 5; x++)
                if (l.Tiles[x, 4] != Ground.Path) AddProp(l, l.A + x, l.B + 4.72, 2, h + x);
            AddTree(l, l.A + 0.35, l.B + 3.6, h % 3 == 0 ? 2 : 0, h); AddTree(l, l.A + 4.55, l.B + 3.2, 1, h >> 4); AddTree(l, l.A + 0.5, l.B + 0.3, 3, h >> 6);
            AddProp(l, l.A + 4.6, l.B + 0.2, 4, h);
        }

        static void FrontPlaza(CityLot l, CityBuilding f)
        {
            int ti = (int)Math.Floor(f.DoorI) - l.A;
            for (int x = 0; x < 5; x++) { l.Tiles[x, 3] = Ground.Plaza; l.Tiles[x, 4] = Ground.Plaza; }
            if (ti >= 0 && ti < 5) { l.Tiles[ti, 3] = Ground.Path; l.Tiles[ti, 4] = Ground.Path; }
        }

        public static Ground GroundAt(int i, int j)
        {
            CityMap.Ensure();
            if (j >= CityMap.JMax) return Ground.Sea;                                                       // the sea goes on beyond the coast
            if (i < CityMap.IMin || i >= CityMap.IMax) return Ground.Rock;                                  // the mountains round the map
            if (j >= CityMap.PavJ) return CityMap.BeachGround(i, j);                                         // the coast
            if (i < CityMap.IMin || i >= CityMap.IMax || j < CityMap.JMin) return Ground.Rock;
            int li = Loc(i), lj = Loc(j), bi = Block(i), bj = Block(j);
            if (CityMap.AvenueRow(j))                                                                         // the main avenue: lanes, the tracks of the tram between them
            {
                if (li < 2) return Ground.Road;
                return (j == 18 || j == 19) && i < CityFlow.TramStripA ? Ground.Tram : Ground.Road;          // the tracks end where the line turns into its street
            }
            if (i >= CityFlow.TramStripA && i < CityFlow.TramStripB)                                          // the tram street, as wide as the avenue: a lane at each side, between them the gravel with the two tracks
            {
                if (lj < 2 || lj == 2 || lj == 8) return Ground.Road;                                         // the junctions with the streets along i and the crossings of the people
                return i == CityFlow.TramStripA || i == CityFlow.TramStripB - 1 ? Ground.Road : Ground.Tram;
            }
            bool stripI = li < 2, stripJ = lj < 2;
            if (stripI && stripJ) return CityMap.IsCarLine(1, bi) || CityMap.IsCarLine(0, bj) ? Ground.Road : Ground.Walk;
            if (stripI) return CityMap.IsCarLine(1, bi) ? Ground.Road : Ground.Walk;
            if (stripJ) return CityMap.IsCarLine(0, bj) ? Ground.Road : Ground.Walk;                       // (over the river it is a bridge)
            if (i >= CityMap.RiverI0 && i <= CityMap.RiverI1) return lj == 2 || lj == 8 || j == 16 || j == 21 ? Ground.Sidewalk : Ground.Water;
            if (li == 2 || li == 8 || lj == 2 || lj == 8) return Ground.Sidewalk;
            CityLot l = Lot(bi, bj);
            Ground tg = l.Tiles[li - 3, lj - 3];
            if ((j == 16 || j == 21 || i == CityFlow.TramStripA - 1 || i == CityFlow.TramStripB) && (tg == Ground.Grass || tg == Ground.Flowers || tg == Ground.Dirt)) return Ground.Sidewalk;       // the pavements of the avenue and of the tram street
            return tg;
        }

        public static bool IsIntersection(int i, int j) { return Loc(i) < 2 && Loc(j) < 2; }
    }
}
