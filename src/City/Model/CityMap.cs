// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>A wing of a long complex of flats: two or three of them stand side by side, with a sky bridge over the walkway between them.</summary>
    sealed class MapWing
    {
        public bool AlongI;                  // the wings follow each other along i (end to end), or along j (side by side)
        public int Index, Count;             // which wing of the complex this is
        public int Bi0, Bj0;                 // the first cell of the complex
    }

    /// <summary>A place in the car park.</summary>
    sealed class Bay
    {
        public int Id, Tile, Row;            // the tile column along i; row 0 is the one on the north side of the aisle (the cars look towards -j), row 1 the south
        public double Cx, Cy;                // where the middle of a parked car is
        public int Dir;                      // the way a parked car looks along j: -1 or 1
    }

    /// <summary>
    /// The generator of the map. A seed makes a whole city: which streets carry cars and which are walkways for people only (so that buildings can
    /// stand side by side with a walk between them, not a road), where flats stand in long complexes joined by sky bridges, and the coast with its
    /// car park, boardwalk, sand and sea. The same seed always makes the same map; the lots round our office never change.
    ///
    /// The ground south of the city (towards +j, where the door of our office looks) is the coast: the road along the coast, a pavement, a car park
    /// (the streets of the city go on through it as walks), a boardwalk, the sand, and the sea.
    /// </summary>
    static class CityMap
    {
        public const int IMin = -36, IMax = 63, JMin = -54, JMax = 92;       // the map, in tiles
        public const int BiMin = -4, BiMax = 6, BjMin = -6, BjMax = 4;      // the lots of the city (the airport fills the columns -1 to 5 of the rows -6 to -4, its forecourt is the row -3; the column 6 is the river)
        public const int RiverBi = 6, RiverI0 = 57, RiverI1 = 61;          // the river along the east edge: tiles i = 57 to 61 (56 and 62 are its banks); the streets along i cross it on bridges
        public const int CoastK = 5;                                         // the road along the coast: the road along i with index 5 (j = 45 and 46)
        public const int BeachBj = 5;                                        // the row of lots that hold the things of the coast
        public const int PavJ = 47, BayAJ = 48, AisleJ = 50, BayBJ = 52, PromJ = 54, SandJ = 57;
        public const int ParkBi0 = 1, ParkBi1 = 5;                           // the blocks in front of which the car park lies
        public const int EntI = 14, ExitI = 48;                              // the driveway columns of the car park (in at the west end, out at the east end)
        public const double ShoreJ = 71.0;                                   // the line where the sea meets the sand (it moves a little with the waves)
        public const double BuoyJ = 78.0;                                    // the line of buoys: one may not swim beyond it
        public const double MergeI = 50.1;                                   // where a car coming out of the car park is back in its lane (the middle of the car)
        public const double AisleLaneJ = 51.5;                               // the lane of the car park's aisle (one way, towards +i)

        static int seed;
        static bool built;
        static bool[] carJ, carI;                                            // car roads along i (index k - MinK) and along j
        public const int MinKI = -4, MinKJ = -6;
        static readonly Dictionary<long, MapWing> wings = new Dictionary<long, MapWing>();
        static readonly List<CityProp> beachProps = new List<CityProp>();
        static readonly List<CityTree> beachTrees = new List<CityTree>();
        static Bay[] bays;

        public static int Seed { get { return seed; } }
        /// <summary>Changes every time the map is made again (the model of the map is made again when it differs).</summary>
        public static int Stamp { get; private set; }

        /// <summary>Makes the map of this seed (0 is the map that comes with the program).</summary>
        public static void Use(int s)
        {
            if (built && s == seed) return;
            seed = s; built = false;
            City.Reset();
            Ensure();
        }

        /// <summary>Makes the map of the current seed again from scratch (its lots are forgotten and read or made again).</summary>
        public static void Reload()
        {
            built = false;
            City.Reset();
            Ensure();
        }

        public static void Ensure()
        {
            if (built) return;
            built = true; Stamp++;
            wings.Clear(); beachProps.Clear(); beachTrees.Clear(); bays = null;
            carJ = new bool[CoastK - MinKJ + 1]; carI = new bool[BiMax - MinKI + 1];
            for (int k = MinKJ; k <= CoastK; k++) carJ[k - MinKJ] = LineIsCar(0, k);
            for (int m = MinKI; m <= BiMax; m++) carI[m - MinKI] = LineIsCar(1, m);
            MakeWings();
            MakeBeach();
        }

        // ---------- which streets carry cars ----------

        static int H(int a, int b, int s) { return City.Hash(a, b, s + seed * 131); }

        static bool LineIsCar(int axis, int k)
        {
            // no street along i runs through the airport or its forecourt
            if (axis == 0 && k < Forecourt.RoadK) return false;
            // the road in front of the forecourt, the streets round our office (the garbage truck drives there) and the coast road always carry cars
            if (axis == 0 && (k == Forecourt.RoadK || k == -1 || k == 1 || k == 2 || k == CoastK)) return true;
            if (axis == 1 && (k == MinKI || k == -1 || k == 1 || k == 2 || k == BiMax)) return true;
            if (axis == 1 && (k == -3 || k == -2)) return false;                            // the funfair lies across these two
            // the mall and its car park stand side by side across a walk, and so do the two halves of the funfair
            if (axis == 1) { if (k == 4 || k == 0) return false; if (k == 3 || k == 5) return true; }
            if (axis == 0 && k == 0) return false;
            // the others are walks for people only, now and then; never two walks side by side
            bool walk = H(k, axis, 100) % 100 < (axis == 0 ? 42 : 45);
            if (walk && k > (axis == 0 ? Forecourt.RoadK : MinKI))
            {
                bool before = axis == 0 ? !carJ[k - 1 - MinKJ] : !carI[k - 1 - MinKI];
                if (before) walk = false;
            }
            return !walk;
        }

        /// <summary>True when cars drive on this street: axis 0 is the street along i (at j = 9k), axis 1 the street along j (at i = 9k).</summary>
        /// <summary>The rows of the main avenue (the street along i with index 2): two lanes for cars at the sides, the tracks of the tram in the middle.</summary>
        public static bool AvenueRow(int j) { return j >= 17 && j < 21; }

        public static bool IsCarLine(int axis, int k)
        {
            Ensure();
            if (axis == 0) return k > CoastK ? true : (k < MinKJ ? false : carJ[k - MinKJ]);
            return k < MinKI || k > BiMax ? true : carI[k - MinKI];
        }

        // ---------- long complexes of flats ----------

        static long Key(int bi, int bj) { return ((long)bi << 32) ^ (uint)bj; }

        public static MapWing WingAt(int bi, int bj)
        {
            Ensure();
            MapWing w;
            return wings.TryGetValue(Key(bi, bj), out w) ? w : null;
        }

        static bool Free(int bi, int bj)
        {
            if (bi < BiMin || bi > BiMax || bj < BjMin || bj > BjMax) return false;
            if (wings.ContainsKey(Key(bi, bj))) return false;
            LotKind k = City.BaseKind(bi, bj);
            return k == LotKind.House || k == LotKind.Houses || k == LotKind.Apartment || k == LotKind.Office || k == LotKind.Shop;
        }

        static void AddComplex(bool alongI, int bi, int bj, int n)
        {
            for (int x = 0; x < n; x++)
            {
                MapWing w = new MapWing(); w.AlongI = alongI; w.Index = x; w.Count = n; w.Bi0 = bi; w.Bj0 = bj;
                wings[Key(alongI ? bi + x : bi, alongI ? bj : bj + x)] = w;
            }
        }

        static void MakeWings()
        {
            // flats side by side along a street that is a walk: two or three wings, end to end, joined by bridges over the walk
            for (int bj = BjMin; bj <= BjMax; bj++)
                for (int bi = BiMin; bi < BiMax; bi++)
                {
                    if (IsCarLine(1, bi + 1) || !Free(bi, bj) || !Free(bi + 1, bj) || H(bi, bj, 201) % 100 >= 55) continue;
                    int n = 2;
                    if (bi + 2 <= BiMax && !IsCarLine(1, bi + 2) && Free(bi + 2, bj) && H(bi, bj, 202) % 100 < 40) n = 3;
                    AddComplex(true, bi, bj, n);
                }
            // or one behind the other (parallel rows) along a walk
            for (int bi = BiMin; bi <= BiMax; bi++)
                for (int bj = BjMin; bj < BjMax; bj++)
                {
                    if (IsCarLine(0, bj + 1) || !Free(bi, bj) || !Free(bi, bj + 1) || H(bi, bj, 203) % 100 >= 45) continue;
                    AddComplex(false, bi, bj, 2);
                }
        }

        // ---------- the coast ----------

        /// <summary>The ground of the coast (j from 47 on): pavement, car park, boardwalk, sand, sea.</summary>
        public static Ground BeachGround(int i, int j)
        {
            if (j < PavJ) return Ground.Grass;
            if (i >= RiverI0 && i <= RiverI1) return j == PavJ ? Ground.Sidewalk : (j >= PromJ && j < SandJ ? Ground.Boardwalk : (j < ShoreJ ? Ground.Water : Ground.Sea));     // the river flows into the sea; the boardwalk crosses it on a bridge
            if (j == PavJ) return i == EntI || i == ExitI ? Ground.Road : Ground.Sidewalk;
            if ((i == RiverI0 - 1 || i == RiverI1 + 1) && (j < PromJ || (j >= SandJ && j < ShoreJ))) return Ground.Sidewalk;       // the banks of the river are paved down to the sea
            if (j < PromJ)
            {
                int bi = City.Block(i), li = City.Loc(i);
                if (bi < ParkBi0 || bi > ParkBi1 || i < EntI || i > ExitI) return (i + j) % 7 == 0 && j >= 52 ? Ground.Flowers : Ground.Grass;
                if (j >= AisleJ && j < BayBJ) return Ground.Road;                                  // the aisle (the walks cross it)
                if (li >= 3 && li <= 7)
                {
                    if ((i == EntI && j < AisleJ) || (i == ExitI && j < AisleJ)) return Ground.Road;   // the driveways
                    return Ground.Parking;
                }
                return Ground.Walk;                                                                  // the streets go on as walks between the blocks of bays
            }
            if (j < SandJ) return Ground.Boardwalk;
            if (j < ShoreJ - 2) return Ground.Sand;
            if (j < ShoreJ) return Ground.WetSand;
            return Ground.Sea;
        }

        /// <summary>The way a point of the car park can be reached by foot (the walks and the pavement), not the bays.</summary>
        public static bool ParkWalk(int i, int j) { Ground g = BeachGround(i, j); return g == Ground.Walk || g == Ground.Sidewalk || g == Ground.Boardwalk || g == Ground.Sand || g == Ground.Grass; }

        public static Bay[] Bays
        {
            get
            {
                Ensure();
                if (bays != null) return bays;
                List<Bay> list = new List<Bay>();
                for (int i = EntI; i <= ExitI; i++)
                    for (int row = 0; row < 2; row++)
                    {
                        int j = row == 0 ? BayAJ : BayBJ;
                        if (BeachGround(i, j) != Ground.Parking) continue;
                        Bay b = new Bay(); b.Id = list.Count; b.Tile = i; b.Row = row; b.Cx = i + 0.5; b.Cy = row == 0 ? BayAJ + 1.0 : BayBJ + 1.0; b.Dir = row == 0 ? -1 : 1;
                        list.Add(b);
                    }
                bays = list.ToArray();
                return bays;
            }
        }

        // lifeguard chairs, huts and the places where children build castles (pure data, the same for every seed so that the picture and the people agree)
        public static readonly double[] ChairI = { 15.5, 39.5 };
        public static readonly double[] HutI = { 27.5, 51.5 };

        /// <summary>True where the river is (and its banks): nothing stands there on the coast.</summary>
        static bool InRiver(double i) { return i >= RiverI0 - 0.8 && i <= RiverI1 + 1.8; }

        static void AddBeachProp(double i, double j, int kind, int s)
        {
            if (InRiver(i) && j > PavJ - 0.5 && !(j >= PromJ - 0.3 && j <= SandJ + 0.3 && kind == 40)) return;
            CityProp p = new CityProp(); p.I = i; p.J = j; p.Kind = kind; p.Seed = s & 0xffff;
            beachProps.Add(p);
        }

        /// <summary>The short barriers along both banks of the river beside the row j (the water of that row is open: no road or walk crosses it there).</summary>
        public static void AddRiverBarriers(List<CityProp> list, int j)
        {
            foreach (double i in new[] { RiverI0 - BarrierIn, RiverI1 + 1 + BarrierIn })
            {
                CityProp p = new CityProp(); p.I = i; p.J = j + 0.5; p.Kind = BarrierKind; p.Seed = j & 0xffff;
                list.Add(p);
            }
        }

        public const int BarrierKind = 58;
        /// <summary>The things of the airport's wall and its forecourt (kind numbers of props): the five looks of the wall (airport_wall1 to airport_wall5), the gate for vehicles, a one tile pier, the bus stop, the buffer stop of a track, the police barrier.</summary>
        public const int WallKind = 59, GateKind = 64, PierKind = 66, BusStopKind = 67, BufferKind = 68, CheckpointKind = 69;
        /// <summary>The fence round a ground (variant 0 along i, 1 along j), its gate for people and its gate for cars, the guard house, a parked car (the seed picks the car).</summary>
        public const int FenceKind = 70, PedGateKind = 71, CarGateKind = 72, GuardKind = 73, ParkedCarKind = 74;
        /// <summary>The funfair: its fence, the ticket booth, and its rides beside the older ones (41 big wheel, 42 carousel, 43 roller coaster, 46 big top).</summary>
        public const int FunFenceKind = 75, TicketKind = 76, PirateKind = 77, DropTowerKind = 78, SwingRideKind = 79, BumperKind = 80, TeacupKind = 81, HauntedKind = 82;
        public const double BarrierIn = 0.1;                    // how far from the water's edge a barrier stands, on the paving

        static void AddBeachTree(double i, double j, int kind, int s)
        {
            if (InRiver(i)) return;
            CityTree t = new CityTree(); t.I = i; t.J = j; t.Kind = kind; t.Seed = s & 0xffff;
            beachTrees.Add(t);
        }

        /// <summary>The sunshades with their loungers, towels and so on are the places where people lie in the sun.</summary>
        public static readonly List<CityProp> Loungers = new List<CityProp>();
        public static readonly List<CityProp> Towels = new List<CityProp>();
        public static readonly List<double[]> CastleSites = new List<double[]>();

        static void MakeBeach()
        {
            Loungers.Clear(); Towels.Clear(); CastleSites.Clear();
            // the big things first: lifeguard chairs and huts, the volleyball net in a free place; the sunshades keep away from them
            for (int x = RiverI0; x <= RiverI1; x++) { AddBeachProp(x, PromJ - 0.2, 40, 0); AddBeachProp(x, SandJ + 0.2, 40, 0); }       // the parapets of the boardwalk bridge
            for (int j = PavJ; j < (int)ShoreJ; j++) if (BeachGround(RiverI0, j) == Ground.Water) AddRiverBarriers(beachProps, j);
            foreach (double ci in ChairI) AddBeachProp(ci, 66.6, 21, 0);
            foreach (double hi in HutI) AddBeachProp(hi, 59.2, 22, 0);
            double netI = 34.5;
            for (double ni = 22.5; ni < 46; ni += 2.0)
            {
                bool free = true;
                foreach (double ci in ChairI) if (Math.Abs(ci - ni) < 7) free = false;
                foreach (double hi in HutI) if (Math.Abs(hi - ni) < 6) free = false;
                if (free && H((int)ni, 5, 211) % 3 != 0) { netI = ni; break; }
            }
            AddBeachProp(netI, 65.4, 27, 0);
            for (int k = 0; k < 2; k++) AddBeachProp(4.5 + k * 48.0, 54.4, 28, 0);   // the signs of the car park
            for (int bi = BiMin; bi <= BiMax; bi++)
            {
                double a = bi * City.P;
                int h = H(bi, 5, 210);
                // along the boardwalk: a lamp, a bench looking at the sea, palms, now and then a shower or a kiosk
                AddBeachProp(a + 2.5, 54.5, 1, 0);
                AddBeachProp(a + 6.2, 55.9, 0, 0);
                AddBeachTree(a + 4.3 + (h % 3) * 0.4, 56.45, 7, h);
                AddBeachTree(a + 8.2, 56.5, 7, h >> 4);
                if (h % 3 == 0) AddBeachProp(a + 0.6, 57.6, 25, h);
                if (h % 4 == 1) AddBeachProp(a + 7.6, 54.4, 26, h);
                // the pocket parks beside the car park
                if (bi < ParkBi0 || bi > ParkBi1)
                {
                    AddBeachTree(a + 2.2, 49.8, bi % 2 == 0 ? 0 : 4, h); AddBeachTree(a + 6.5, 51.6, 5, h >> 3); AddBeachTree(a + 4.5, 52.8, 3, h >> 5);
                    AddBeachProp(a + 4.6, 49.2, 0, 0); AddBeachProp(a + 1.2, 53.0, 17, h); AddBeachProp(a + 7.8, 49.0, 14, h >> 2); AddBeachProp(a + 6.4, 53.3, 16, h >> 4);
                }
                else
                {
                    AddBeachProp(a + 2.5, 47.5, 1, 0);                        // lamps on the pavement along the car park
                    AddBeachProp(a + 8.5, 53.6, 6, h);                        // a flower tub where the walk meets the boardwalk
                    AddBeachProp(a + 2.5, 53.6, 6, h >> 3);
                }
                // sunshades with two loungers each, towels, in rows
                for (int k = 0; k < 2; k++)
                {
                    int s = H(bi, k, 220);
                    if (s % 100 < 25) continue;
                    double ui = a + 1.4 + k * 4.3 + (s >> 4) % 10 * 0.12, uj = 60.3 + (s >> 8) % 4 * 0.5 + k * 0.8;
                    if (NearBig(ui, uj, 4.6)) continue;
                    if (InRiver(ui)) continue;
                    AddBeachProp(ui, uj, 19, s);
                    if (InRiver(ui + 0.6) || InRiver(ui - 0.6)) continue;
                    CityProp l1 = new CityProp(); l1.I = ui - 0.55; l1.J = uj + 0.55; l1.Kind = 20; l1.Seed = s & 0xffff;
                    CityProp l2 = new CityProp(); l2.I = ui + 0.55; l2.J = uj + 0.55; l2.Kind = 20; l2.Seed = (s >> 3) & 0xffff;
                    beachProps.Add(l1); beachProps.Add(l2); Loungers.Add(l1); Loungers.Add(l2);
                }
                for (int k = 0; k < 2; k++)
                {
                    int s = H(bi, k, 230);
                    if (s % 100 < 45) continue;
                    if (NearBig(a + 2.0 + k * 4.6, 65.0 + (s >> 9) % 3 * 0.55, 3.2)) continue;
                    AddBeachProp(a + 2.0 + k * 4.6 + (s >> 5) % 6 * 0.15, 65.0 + (s >> 9) % 3 * 0.55, 24, s);
                    Towels.Add(beachProps[beachProps.Count - 1]);
                }
                // the places where the children build their castles, on the damp sand
                if (!InRiver(a + 2.5 + (h % 4) * 0.4)) CastleSites.Add(new[] { a + 2.5 + (h % 4) * 0.4, 67.2 + (h >> 5) % 3 * 0.35 });
                if (!InRiver(a + 6.7 + ((h >> 3) % 4) * 0.3)) CastleSites.Add(new[] { a + 6.7 + ((h >> 3) % 4) * 0.3, 68.0 + (h >> 7) % 2 * 0.4 });
            }
        }

        static bool NearBig(double i, double j, double r)
        {
            foreach (CityProp p in beachProps)
                if ((p.Kind == 21 || p.Kind == 22 || p.Kind == 27) && Math.Abs(p.I - i) < r && Math.Abs(p.J - j) < r * 0.75) return true;
            return false;
        }

        /// <summary>The things of the coast that belong to one lot of the row of lots by the sea (the lot of block bi).</summary>
        public static void FillBeachLot(CityLot l, int bi)
        {
            Ensure();
            double a = bi * City.P;
            foreach (CityProp p in beachProps) if (p.I >= a && p.I < a + City.P) l.Props.Add(p);
            foreach (CityTree t in beachTrees) if (t.I >= a && t.I < a + City.P) l.Trees.Add(t);
        }
    }
}
