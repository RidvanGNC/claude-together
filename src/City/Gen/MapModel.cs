// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>A pole of a traffic light, at a corner of a junction.</summary>
    sealed class MapPole
    {
        public double I, J;
        /// <summary>0: the corner before the junction (smaller i and j), 1: the corner after it.</summary>
        public int Corner;
    }

    /// <summary>The crossing of a street along i (index K) and a street along j (index M): the rectangle of tiles where they meet, and the poles of its lights.</summary>
    sealed class MapJunction
    {
        public int M, K;
        public double I0, I1, J0, J1;
        public bool CarAlongI, CarAlongJ;
        /// <summary>People and cars wait for a light here: at least one of the two streets carries cars.</summary>
        public bool Signal { get { return CarAlongI || CarAlongJ; } }
        public List<MapPole> Poles = new List<MapPole>();
    }

    /// <summary>
    /// The map as data: the ground of every tile (and a ring of tiles round the map), the junctions of its streets with their light poles. Made once for a seed by
    /// <see cref="MapGenerator"/>; read by the picture and the traffic.
    /// </summary>
    sealed class MapModel
    {
        public int Seed, Stamp;
        public int I0, I1, J0, J1;                 // the tiles that are stored: i0 to i1 - 1 and j0 to j1 - 1
        public Ground[] Cells;
        public readonly List<MapJunction> Junctions = new List<MapJunction>();

        TerrainModel terrain;
        /// <summary>The land outside the map (made when it is first needed: it is the biggest part of the model).</summary>
        public TerrainModel Terrain { get { if (terrain == null) terrain = TerrainModel.Build(Seed); return terrain; } set { terrain = value; } }

        public bool Has(int i, int j) { return i >= I0 && i < I1 && j >= J0 && j < J1; }

        public Ground At(int i, int j) { return Cells[(j - J0) * (I1 - I0) + (i - I0)]; }

        public void Set(int i, int j, Ground g) { Cells[(j - J0) * (I1 - I0) + (i - I0)] = g; }

        /// <summary>A short number that is the same for the same map (the tiles, the junctions and the poles).</summary>
        public long Digest()
        {
            unchecked
            {
                long h = 1469598103934665603L;
                foreach (Ground g in Cells) h = (h ^ (long)g) * 1099511628211L;
                foreach (MapJunction j in Junctions)
                {
                    h = (h ^ (j.M * 131 + j.K)) * 1099511628211L;
                    foreach (MapPole p in j.Poles) { h = (h ^ (long)Math.Round(p.I * 100)) * 1099511628211L; h = (h ^ (long)Math.Round(p.J * 100)) * 1099511628211L; }
                }
                return h;
            }
        }
    }
}
