// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>The kind of a great tower: each of the seven is built differently.</summary>
    enum TowerType { Twist, Setback, Hotel, Needle, Twin, Taper, Sail }

    /// <summary>
    /// One tower of the district: whose it is, where it stands and how it is built. A tower is a stack of storeys; every storey has its own floor plate (a convex outline in pixels,
    /// from the near corner of its box), so that a tower can turn, step back, taper or bow. The painter stamps one slice for every storey; the numbers here are the one source for both.
    /// </summary>
    sealed class TowerSpec
    {
        public TowerType Type;
        public string Brand;
        public double I0, J0, I1, J1;
        public int Floors, FloorH, Crown;           // Crown: how high what stands on the top storey reaches (pixels)

        public double Width { get { return (I1 - I0) * 24; } }
        public double Depth { get { return (J1 - J0) * 24; } }
        public int LobbyH { get { return 24; } }                    // the tall ground floor with the way in
        public int Roof { get { return LobbyH + Floors * FloorH; } }
        public int Height { get { return Roof + Crown; } }

        /// <summary>The outline of storey k (0 is the first above the lobby): u, v, u, v ... in pixels, going round.</summary>
        public double[] Plate(int k)
        {
            double cu = Width / 2, cv = Depth / 2;
            double t = Floors <= 1 ? 0 : k / (double)(Floors - 1);
            switch (Type)
            {
                case TowerType.Twist:                       // a square plate that turns a little at every storey
                    {
                        double half = Math.Min(cu, cv) / 1.42, a = t * Math.PI / 2;
                        double c = Math.Cos(a) * half, s = Math.Sin(a) * half;
                        return new[] { cu - c + s, cv - s - c, cu + c + s, cv + s - c, cu + c - s, cv + s + c, cu - c - s, cv - s + c };
                    }
                case TowerType.Setback:                     // three tiers, each smaller than the one below
                    {
                        double inset = k < Floors * 5 / 12 ? 4 : (k < Floors * 9 / 12 ? 18 : 33);
                        return Rect(inset, inset, Width - inset, Depth - inset);
                    }
                case TowerType.Hotel: return Rect(6, 14, Width - 6, Depth - 14);
                case TowerType.Needle: return Chamfered(cu, cv, Math.Min(cu, cv) - 6, 11);
                case TowerType.Twin: return Chamfered(cu, cv, Math.Min(cu, cv) - 4, 16);
                case TowerType.Taper:                       // narrows evenly to the top
                    {
                        double half = (Math.Min(cu, cv) - 4) * (1 - 0.46 * t);
                        return Rect(cu - half, cv - half, cu + half, cv + half);
                    }
                default:                                    // the sail: the front bows out and the plate gets shallower towards the top
                    {
                        double front = Depth - 8 - (Depth - 38) * t * t, back = 8;
                        double bow = 10 * (1 - t * 0.6), left = 8 + 26 * t * t, right = Width - 8;
                        double span = right - left;
                        return new[] { left, back, right, back, right, front - bow, left + span * 0.72, front, left + span * 0.38, front, left, front - bow };
                    }
            }
        }

        static double[] Rect(double u0, double v0, double u1, double v1) { return new[] { u0, v0, u1, v0, u1, v1, u0, v1 }; }

        static double[] Chamfered(double cu, double cv, double half, double cut)
        {
            return new[] { cu - half + cut, cv - half, cu + half - cut, cv - half, cu + half, cv - half + cut, cu + half, cv + half - cut,
                           cu + half - cut, cv + half, cu - half + cut, cv + half, cu - half, cv + half - cut, cu - half, cv - half + cut };
        }

        /// <summary>True when the window of a storey is lit in the evening: the same window is lit all evening.</summary>
        public static bool Lit(int tower, int floor, int face, int window, double hour)
        {
            if (hour >= 6.5 && hour < 17.5) return false;
            int h = City.Hash(tower * 131 + floor, face * 17 + window, 7411) % 100;
            if (h < 0) h = -h;
            int share = hour >= 17.5 && hour < 21 ? 62 : (hour >= 21 && hour < 23.5 ? 38 : 14);
            return h < share;
        }
    }

    /// <summary>
    /// The district of the great towers (docs/rework/10, phase 14b): in the north strip of the map of trade and food, seven very tall buildings of made-up companies, each of a
    /// different kind, on paved squares with trees, lamps and water. Pure logic; every name is made up.
    /// </summary>
    sealed partial class CommerceSheet
    {
        static readonly TowerSpec[] towers = MakeTowers();
        public static TowerSpec[] Towers { get { return towers; } }

        public const double TwinGap = 2.0;                 // between the two towers of the energy company, spanned by a bridge
        public const int BridgeFloor = 13;

        static TowerSpec Tower(TowerType type, string brand, double i0, double j0, double i1, double j1, int floors, int floorH, int crown)
        {
            TowerSpec t = new TowerSpec();
            t.Type = type; t.Brand = brand; t.I0 = i0; t.J0 = j0; t.I1 = i1; t.J1 = j1; t.Floors = floors; t.FloorH = floorH; t.Crown = crown;
            return t;
        }

        static TowerSpec[] MakeTowers()
        {
            return new[]
            {
                Tower(TowerType.Twist, "quenvex", 5, 12, 10.5, 17.5, 21, 13, 34),
                Tower(TowerType.Setback, "valdoris", 16, 10, 22, 16, 24, 13, 62),
                Tower(TowerType.Hotel, "elmora", 27, 14, 35, 18, 19, 13, 40),
                Tower(TowerType.Needle, "vexlo", 39, 9, 43, 13, 27, 13, 96),
                Tower(TowerType.Twin, "solvane", 54, 11, 58, 15, 20, 13, 30),
                Tower(TowerType.Twin, "solvane", 60, 11, 64, 15, 20, 13, 30),
                Tower(TowerType.Taper, "ardovex", 70, 9, 75.5, 14.5, 24, 13, 58),
                Tower(TowerType.Sail, "marnova", 82, 12, 88, 17, 21, 13, 44),
            };
        }

        void TowerDistrict()
        {
            for (int k = 0; k < towers.Length; k++)
            {
                TowerSpec t = towers[k];
                Fill((int)Math.Floor(t.I0) - 1, (int)Math.Floor(t.J0) - 1, (int)Math.Ceiling(t.I1) + 1, (int)Math.Ceiling(t.J1) + 2, AnnexGround.Pavement);
                Fill((int)Math.Floor((t.I0 + t.I1) / 2) - 1, (int)Math.Ceiling(t.J1), (int)Math.Floor((t.I0 + t.I1) / 2) + 1, 24, AnnexGround.Path);      // the way from the door to the path
                Put(AnnexKind.Tower, t.I0, t.J0, t.I1, t.J1, t.Height, k, true);
            }
            // the bridge between the two towers: it hangs high, so it is not in anybody's way
            TowerSpec a = towers[4], b = towers[5];
            Put(AnnexKind.SkyBridge, a.I1, a.J0 + 1.4, b.I0, a.J0 + 2.6, a.LobbyH + (BridgeFloor + 2) * a.FloorH, 4, false);

            // squares in front: fountains, benches, flower beds and lamps
            Fill(11, 17, 15, 22, AnnexGround.Plaza); Spot(AnnexKind.Fountain, 13, 19.4, 2.2, 24, 0);
            Fill(65, 16, 69, 22, AnnexGround.Plaza); Spot(AnnexKind.Fountain, 67, 18.8, 2.2, 24, 1);
            foreach (double[] at in new[] { new[] { 11.5, 17.6 }, new[] { 14.5, 17.6 }, new[] { 65.5, 16.6 }, new[] { 68.5, 16.6 } }) Spot(AnnexKind.FlowerBed, at[0], at[1], 1.2, 8, (int)at[0]);
            foreach (double[] at in new[] { new[] { 13.0, 21.4 }, new[] { 67.0, 21.0 } }) Spot(AnnexKind.Bench, at[0], at[1], 1.2, 14, 3);
            for (double i = 4; i < 45; i += 8) Spot(AnnexKind.Lamp, i, 23.6, 0.4, 44, 0);
            for (double i = 53; i < 94; i += 8) Spot(AnnexKind.Lamp, i, 23.6, 0.4, 44, 0);
            Trees(3, 3, 45, 22, 4, 1, -1);
            Trees(53, 3, 93, 22, 4, 2, -1);
            Place("Tower district", 19, 19, 40);
            Place("Company towers", 73, 18, 40);
        }

        static void TowerWalkers(List<AnnexWalker> l)
        {
            // people of the offices: along the path behind the shops and across the squares
            Walk(l, Way(4, 23.0, 44, 23.0), 4, 0.6, Casting.Anybody, 9901, 7, 21);
            Walk(l, Way(54, 23.0, 92, 23.0), 4, 0.6, Casting.Anybody, 9911, 7, 21);
            Walk(l, Way(11.4, 20.6, 14.6, 20.6), 2, 0.12, Casting.Manager, 9921, 8, 19);
            Walk(l, Way(65.4, 19.8, 68.6, 19.8), 2, 0.12, Casting.Manager, 9931, 8, 19);
        }
    }
}
