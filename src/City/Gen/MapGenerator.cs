// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// Makes the <see cref="MapModel"/> of the current seed: the ground of every tile from the rules of the city, then the junctions of its streets and their light poles (a pole is
    /// put only where it can stand: inside the map, on ground a pole can stand on). The model is made once and kept; <see cref="Current"/> makes it again when the map changes.
    /// </summary>
    static class MapGenerator
    {
        public const int Margin = 4;
        /// <summary>Raised whenever the rules that make a map change (so that map files made by older rules are made again).</summary>
        public const int RulesVersion = 9;

        static MapModel current;

        /// <summary>The model of the map in use (made when asked for, again when another map is chosen).</summary>
        public static MapModel Current
        {
            get
            {
                CityMap.Ensure();
                if (current == null || current.Seed != CityMap.Seed || current.Stamp != CityMap.Stamp)
                {
                    if (working) return current;
                    working = true;
                    try { current = Obtain(); } finally { working = false; }
                }
                return current;
            }
        }

        static bool working;

        /// <summary>Makes sure the map of the current seed is in place (read from its file, or made) before any lot is asked for, so that the lots never depend on which of them was asked for first.</summary>
        public static void Prepare()
        {
            if (working) return;
            MapModel m = Current;
        }

        /// <summary>Forgets the model (it is made again when it is next needed).</summary>
        public static void Reset() { current = null; }

        /// <summary>The model of the current seed: from its file when there is a usable one, else made (and the file written).</summary>
        static MapModel Obtain()
        {
            List<CityLot> lots; string why;
            MapModel m = MapStore.Load(CityMap.Seed, out lots, out why);
            if (m != null) { m.Stamp = CityMap.Stamp; City.InstallLots(lots); LoadedFromFile = true; return m; }
            LoadedFromFile = false;
            MapStore.MoveAside(CityMap.Seed);              // a file that cannot be used (older rules, damaged) may hold the user's changes: it is kept under another name, never written over
            m = Build();
            MapStore.Save(m, City.AllLots());
            return m;
        }

        /// <summary>True when the map in use was read from its file (tests and the status of the program look at it).</summary>
        public static bool LoadedFromFile;

        public static MapModel Build()
        {
            CityMap.Ensure();
            MapModel m = new MapModel();
            m.Seed = CityMap.Seed; m.Stamp = CityMap.Stamp;
            m.I0 = CityMap.IMin - Margin; m.I1 = CityMap.IMax + Margin; m.J0 = CityMap.JMin - Margin; m.J1 = CityMap.JMax + Margin;
            m.Cells = new Ground[(m.I1 - m.I0) * (m.J1 - m.J0)];
            for (int j = m.J0; j < m.J1; j++)
                for (int i = m.I0; i < m.I1; i++) m.Set(i, j, City.GroundAtRaw(i, j));
            MakeJunctions(m);
            return m;
        }

        /// <summary>The strip of the street along j with index m, in i (the junction width): the usual two tiles, four for the tram street.</summary>
        static void StripI(int m, out double a, out double b) { CityFlow.StripOf(0, m, out a, out b); }

        /// <summary>The strip of the street along i with index k, in j: the usual two tiles, four for the avenue.</summary>
        static void StripJ(int k, out double a, out double b) { CityFlow.StripOf(1, k, out a, out b); }

        static void MakeJunctions(MapModel m)
        {
            for (int mi = CityMap.MinKI; mi <= CityMap.BiMax; mi++)
                for (int kj = CityMap.MinKJ; kj <= CityMap.CoastK; kj++)
                {
                    MapJunction j = new MapJunction();
                    j.M = mi; j.K = kj;
                    StripI(mi, out j.I0, out j.I1); StripJ(kj, out j.J0, out j.J1);
                    if (Airport.Inside(j.I0, j.J0) || Forecourt.Inside((int)j.I0, (int)j.J0) || Campus.Inside(j.I0, j.J0) || Funfair.Inside(j.I0, j.J0) || Mall.Inside(j.I0, j.J0)) continue;      // no streets cross in the airport, its forecourt, the campus, the funfair or the mall
                    j.CarAlongJ = CityMap.IsCarLine(1, mi);          // the street along j carries cars
                    j.CarAlongI = CityMap.IsCarLine(0, kj);          // the street along i carries cars
                    if (!j.Signal) { m.Junctions.Add(j); continue; }
                    // two poles: one before the junction (smaller i and j), one after it, a little outside its strip (further out at the wide streets)
                    double dI = j.I1 - j.I0 > 2.5 ? 0.4 : 0.3, dJ = j.J1 - j.J0 > 2.5 ? 0.4 : 0.3;
                    AddPole(m, j, 0, j.I0 - dI, j.J0 - dJ);
                    AddPole(m, j, 1, j.I1 + dI, j.J1 + dJ);
                    m.Junctions.Add(j);
                }
        }

        /// <summary>Whether a light pole may stand at a place of the map: inside the map, on ground that is neither road nor water nor rock.</summary>
        public static bool PoleCanStand(MapModel m, double i, double j)
        {
            if (i < CityMap.IMin + 0.2 || i > CityMap.IMax - 0.2 || j < CityMap.JMin + 0.2 || j > CityMap.JMax - 0.2) return false;
            int ti = (int)Math.Floor(i), tj = (int)Math.Floor(j);
            if (!m.Has(ti, tj) || Airport.Inside(ti, tj)) return false;
            switch (m.At(ti, tj))
            {
                case Ground.Road: case Ground.Water: case Ground.Sea: case Ground.Rock: case Ground.WetSand: case Ground.Pit: case Ground.Tram: case Ground.Parking: return false;
            }
            return true;
        }

        static void AddPole(MapModel m, MapJunction j, int corner, double i, double jj)
        {
            if (!PoleCanStand(m, i, jj)) return;
            MapPole p = new MapPole(); p.I = i; p.J = jj; p.Corner = corner;
            j.Poles.Add(p);
        }
    }

    /// <summary>The rules a map model has to meet.</summary>
    static class MapValidator
    {
        /// <summary>The problems of a model (empty when it is sound).</summary>
        public static List<string> Check(MapModel m)
        {
            List<string> bad = new List<string>();
            foreach (MapJunction j in m.Junctions)
            {
                string at = "junction " + j.M + "," + j.K;
                if (j.I0 < CityMap.IMin || j.I1 > CityMap.IMax || j.J0 < CityMap.JMin || j.J1 > CityMap.JMax) bad.Add(at + " lies outside the map");
                // the tiles of a junction are road (or walk)
                for (int tj = (int)Math.Floor(j.J0); tj < (int)Math.Ceiling(j.J1); tj++)
                    for (int ti = (int)Math.Floor(j.I0); ti < (int)Math.Ceiling(j.I1); ti++)
                    {
                        Ground g = m.At(ti, tj);
                        if (g != Ground.Road && g != Ground.Walk) { bad.Add(at + " has " + g + " at " + ti + "," + tj); ti = 1 << 20; tj = 1 << 20; }
                    }
                foreach (MapPole p in j.Poles)
                    if (!MapGenerator.PoleCanStand(m, p.I, p.J)) bad.Add(at + " has a pole that cannot stand at " + p.I + "," + p.J);
                if (j.Signal && j.Poles.Count == 0 && j.I0 > CityMap.IMin && j.I1 < CityMap.IMax && j.J0 > CityMap.JMin && j.J1 < CityMap.JMax) bad.Add(at + " waits for a light but has no pole");
            }
            for (int a = 0; a < m.Junctions.Count; a++)
                for (int b = a + 1; b < m.Junctions.Count; b++)
                {
                    MapJunction x = m.Junctions[a], y = m.Junctions[b];
                    if (x.I0 < y.I1 && y.I0 < x.I1 && x.J0 < y.J1 && y.J0 < x.J1) bad.Add("junctions " + x.M + "," + x.K + " and " + y.M + "," + y.K + " overlap");
                }
            return bad;
        }
    }
}
