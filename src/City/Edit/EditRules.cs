// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections;
using System.Collections.Generic;

namespace ClaudeTogether
{
    enum EditKind { Building, Tree, Prop }

    /// <summary>What an object of the lots is and where it stands: kinds, footprints, copies. Objects are the CityBuilding, CityTree and CityProp of the lots themselves.</summary>
    static class EditGeom
    {
        public static EditKind KindOf(object o) { return o is CityBuilding ? EditKind.Building : (o is CityTree ? EditKind.Tree : EditKind.Prop); }

        /// <summary>The place an object stands at (its back corner for a building).</summary>
        public static void Anchor(object o, out double i, out double j)
        {
            CityBuilding b = o as CityBuilding;
            if (b != null) { i = b.I0; j = b.J0; return; }
            CityTree t = o as CityTree;
            if (t != null) { i = t.I; j = t.J; return; }
            CityProp p = (CityProp)o; i = p.I; j = p.J;
        }

        public static void SetAnchor(object o, double i, double j)
        {
            CityBuilding b = o as CityBuilding;
            if (b != null) { double r = (b.DoorI - b.I0); b.I0 = i; b.J0 = j; b.DoorI = i + r; return; }
            CityTree t = o as CityTree;
            if (t != null) { t.I = i; t.J = j; return; }
            CityProp p = (CityProp)o; p.I = i; p.J = j;
        }

        /// <summary>The ground the object covers, in tiles: the footprint of a building, the box of the asset of a tree or a thing.</summary>
        public static void Footprint(object o, out double i0, out double i1, out double j0, out double j1)
        {
            CityBuilding b = o as CityBuilding;
            if (b != null) { i0 = b.I0; i1 = b.I0 + b.W; j0 = b.J0; j1 = b.J0 + b.D; return; }
            CityTree t = o as CityTree;
            AssetDef a = t != null ? AssetRegistry.Current.Tree(t.Kind) : AssetRegistry.Current.Prop(((CityProp)o).Kind);
            double ai, aj; int seed, kind;
            if (t != null) { ai = t.I; aj = t.J; seed = t.Seed; kind = t.Kind; } else { CityProp p = (CityProp)o; ai = p.I; aj = p.J; seed = p.Seed; kind = p.Kind; }
            if (a == null) { i0 = ai - 0.3; i1 = ai + 0.3; j0 = aj - 0.3; j1 = aj + 0.3; return; }
            AssetFootprint f = a.FootprintOf(seed % Math.Max(1, a.Variants));
            i0 = ai + f.OffsetI - f.HalfI; i1 = ai + f.OffsetI + f.HalfI; j0 = aj + f.OffsetJ - f.HalfJ; j1 = aj + f.OffsetJ + f.HalfJ;
        }

        public static object Clone(object o)
        {
            CityBuilding b = o as CityBuilding;
            if (b != null) { CityBuilding c = new CityBuilding(); CopyInto(b, c); return c; }
            CityTree t = o as CityTree;
            if (t != null) { CityTree c = new CityTree(); CopyInto(t, c); return c; }
            CityProp p = new CityProp(); CopyInto(o, p); return p;
        }

        public static void CopyInto(object src, object dst)
        {
            CityBuilding b = src as CityBuilding;
            if (b != null)
            {
                CityBuilding d = (CityBuilding)dst;
                d.I0 = b.I0; d.J0 = b.J0; d.W = b.W; d.D = b.D; d.Floors = b.Floors; d.FloorH = b.FloorH; d.Kind = b.Kind; d.Z0 = b.Z0; d.Wall = b.Wall; d.Roof = b.Roof; d.Trim = b.Trim;
                d.RidgeAlongI = b.RidgeAlongI; d.Seed = b.Seed; d.Name = b.Name; d.DoorI = b.DoorI;
                return;
            }
            CityTree t = src as CityTree;
            if (t != null) { CityTree d = (CityTree)dst; d.I = t.I; d.J = t.J; d.Kind = t.Kind; d.Seed = t.Seed; return; }
            CityProp p = (CityProp)src; CityProp e = (CityProp)dst; e.I = p.I; e.J = p.J; e.Kind = p.Kind; e.Seed = p.Seed;
        }

        /// <summary>The kinds of thing that belong to how the city works: the parapets and barriers of the river, the tram stops, the footbridges, the jet bridges, the airport's wall, gates, bus stop, buffer stops and police barriers.</summary>
        public static bool IsFixedProp(int kind) { return kind == 40 || kind == 47 || kind == 48 || kind == 56 || kind == CityMap.BarrierKind || (kind >= CityMap.WallKind && kind <= CityMap.GuardKind) || kind == CityMap.FunFenceKind; }

        /// <summary>The things that are part of how the city works are not moved or deleted: our office, the tram stops and the footbridges, the parapets of the bridges, the walls and fences with their gates.</summary>
        public static bool Locked(object o)
        {
            CityBuilding b = o as CityBuilding;
            if (b != null) return b.Name == "office" || b.Kind == 26 || b.Kind == 29 || b.Kind == 30;
            CityProp p = o as CityProp;
            return p != null && IsFixedProp(p.Kind);
        }

        /// <summary>The lot an object belongs to: the one that holds the place it stands at (the last row of lots holds the whole coast).</summary>
        public static CityLot LotAt(double i, double j)
        {
            int bi = Math.Max(CityMap.BiMin, Math.Min(CityMap.BiMax, City.Block((int)Math.Floor(i))));
            int bj = Math.Max(CityMap.BjMin, Math.Min(CityMap.BeachBj, City.Block((int)Math.Floor(j))));
            return City.Lot(bi, bj);
        }

        public static IList ListOf(CityLot l, EditKind k) { return k == EditKind.Building ? (IList)l.Buildings : (k == EditKind.Tree ? (IList)l.Trees : (IList)l.Props); }

        /// <summary>The lot that holds an object now, or null.</summary>
        public static CityLot Holder(object o)
        {
            for (int bi = CityMap.BiMin; bi <= CityMap.BiMax; bi++)
                for (int bj = CityMap.BjMin; bj <= CityMap.BeachBj; bj++)
                {
                    CityLot l = City.Lot(bi, bj);
                    IList list = ListOf(l, KindOf(o));
                    for (int k = 0; k < list.Count; k++) if (ReferenceEquals(list[k], o)) return l;
                }
            return null;
        }
    }

    /// <summary>
    /// Whether a thing may stand where it is: inside the map, on ground it may stand on, with its door free, not over another building, not on top of another thing. Pure; the tests
    /// try it with thousands of random edits.
    /// </summary>
    static class EditRules
    {
        const double Eps = 1e-6;

        static bool Hard(Ground g) { return g == Ground.Road || g == Ground.Tram || g == Ground.Water || g == Ground.Sea || g == Ground.WetSand || g == Ground.Rock || g == Ground.Pit || g == Ground.Runway || g == Ground.Taxiway || g == Ground.Apron; }

        static bool BuildingGround(Ground g) { return !Hard(g) && g != Ground.Walk && g != Ground.Parking && g != Ground.Boardwalk && g != Ground.Sand && g != Ground.Sidewalk; }

        static bool PointGround(Ground g, int kind, bool tree)
        {
            if (g == Ground.Water && !tree && kind == 18) return true;               // reeds stand in the water
            return !Hard(g) && g != Ground.Parking;
        }

        static int Tile(double v, bool upper) { return upper ? (int)Math.Floor(v - Eps) : (int)Math.Floor(v + Eps); }

        /// <summary>The reason the thing may not stand as it is (the thing is not in a list: a copy of how it would be), or null when it may. <paramref name="ignore"/> is the live object it replaces.</summary>
        public static string Check(object cand, object ignore)
        {
            double i0, i1, j0, j1;
            EditGeom.Footprint(cand, out i0, out i1, out j0, out j1);
            if (!(i0 >= CityMap.IMin && i1 <= CityMap.IMax && j0 >= CityMap.JMin && j1 <= CityMap.ShoreJ)) return Loc.T("Outside the map");
            CityBuilding b = cand as CityBuilding;
            double ai, aj; EditGeom.Anchor(cand, out ai, out aj);
            if (b != null)
            {
                if (b.W < 1 || b.D < 1 || b.Floors < 1) return Loc.T("Too small");
                for (int y = Tile(j0, false); y <= Tile(j1, true); y++)
                    for (int x = Tile(i0, false); x <= Tile(i1, true); x++)
                        if (!BuildingGround(City.GroundAt(x, y))) return Loc.T("A building needs firm ground (not road, water, sand or pavement)");
                if (b.DoorI < b.I0 || b.DoorI > b.I0 + b.W) return Loc.T("The door is not in the front");
                int fx = (int)Math.Floor(b.DoorI), fy = (int)Math.Floor(b.J0 + b.D);
                if (fx >= b.I0 + b.W) fx--;
                Ground fg = City.GroundAt(fx, fy);
                if (Hard(fg)) return Loc.T("The door must not open onto road or water");
                if (b.Z0 <= 0 && OtherBuildingAt(cand, ignore, fx + 0.5, fy + 0.5)) return Loc.T("The door is blocked by another building");
            }
            else
            {
                CityTree t = cand as CityTree; CityProp p = cand as CityProp;
                int kind = t != null ? t.Kind : p.Kind;
                if (!PointGround(City.GroundAt((int)Math.Floor(ai), (int)Math.Floor(aj)), kind, t != null)) return Loc.T("It cannot stand on road or water");
                if ((p == null || !EditGeom.IsFixedProp(p.Kind)) && City.NearFootbridge(ai, aj, t != null ? 1.0 : 0.6)) return Loc.T("The footbridge needs that room");
            }
            // against the others, the lots round it
            // the lots round it; a building belongs to the lot of its back corner and may be 30 tiles wide (the terminal), so the scan reaches that far to the west and the north
            int bi0 = Math.Max(CityMap.BiMin, City.Block((int)Math.Floor(i0 - 30))), bi1 = Math.Min(CityMap.BiMax, City.Block((int)Math.Floor(i1 + 1)));
            int bj0 = Math.Max(CityMap.BjMin, City.Block((int)Math.Floor(j0 - 30))), bj1 = Math.Min(CityMap.BeachBj, City.Block((int)Math.Floor(j1 + 1)));
            if (bj1 < CityMap.BeachBj && j1 > CityMap.BeachBj * City.P) bj1 = CityMap.BeachBj;
            if (j0 >= CityMap.BeachBj * City.P) bj0 = CityMap.BeachBj;
            for (int bi = bi0; bi <= bi1; bi++)
                for (int bj = bj0; bj <= bj1; bj++)
                {
                    CityLot l = City.Lot(bi, bj);
                    foreach (CityBuilding o in l.Buildings)
                    {
                        if (ReferenceEquals(o, ignore) || o.Z0 > 0) continue;
                        if (b != null && b.Z0 <= 0)
                        {
                            if (i0 < o.I0 + o.W - Eps && o.I0 < i1 - Eps && j0 < o.J0 + o.D - Eps && o.J0 < j1 - Eps) return Loc.T("It overlaps another building");
                        }
                        else if (b == null && ai > o.I0 - 0.05 && ai < o.I0 + o.W + 0.05 && aj > o.J0 - 0.05 && aj < o.J0 + o.D + 0.05) return Loc.T("A building stands there");
                    }
                    if (b != null)
                    {
                        foreach (CityTree t in l.Trees) if (!ReferenceEquals(t, ignore) && t.I > i0 - 0.05 && t.I < i1 + 0.05 && t.J > j0 - 0.05 && t.J < j1 + 0.05) return Loc.T("A tree stands there");
                        foreach (CityProp p in l.Props) if (!ReferenceEquals(p, ignore) && p.I > i0 - 0.05 && p.I < i1 + 0.05 && p.J > j0 - 0.05 && p.J < j1 + 0.05) return Loc.T("Something stands there");
                    }
                    else
                    {
                        foreach (CityTree t in l.Trees) if (!ReferenceEquals(t, ignore) && Math.Abs(t.I - ai) < 0.15 && Math.Abs(t.J - aj) < 0.15) return Loc.T("Too close to a tree");
                        foreach (CityProp p in l.Props) if (!ReferenceEquals(p, ignore) && Math.Abs(p.I - ai) < 0.15 && Math.Abs(p.J - aj) < 0.15) return Loc.T("Too close to another thing");
                    }
                }
            return null;
        }

        static bool OtherBuildingAt(object cand, object ignore, double i, double j)
        {
            int bi = Math.Max(CityMap.BiMin, Math.Min(CityMap.BiMax, City.Block((int)Math.Floor(i)))), bj = Math.Max(CityMap.BjMin, Math.Min(CityMap.BeachBj, City.Block((int)Math.Floor(j))));
            for (int x = Math.Max(CityMap.BiMin, bi - 4); x <= Math.Min(CityMap.BiMax, bi + 1); x++)
                for (int y = Math.Max(CityMap.BjMin, bj - 4); y <= Math.Min(CityMap.BeachBj, bj + 1); y++)
                    foreach (CityBuilding o in City.Lot(x, y).Buildings)
                    {
                        if (ReferenceEquals(o, ignore) || o.Z0 > 0) continue;
                        if (i > o.I0 && i < o.I0 + o.W && j > o.J0 && j < o.J0 + o.D) return true;
                    }
            return false;
        }
    }
}
