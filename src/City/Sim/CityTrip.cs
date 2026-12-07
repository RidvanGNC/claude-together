// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // Going places in the city on foot: the buildings one can go to, a way over the pavements from one point to another, and somebody walking along it.
    // Pure rules (no drawing), used by the workers of the office when they go out.

    /// <summary>A building one can go into, and the point in front of its door.</summary>
    sealed class CityPlace
    {
        public InteriorKind Kind;
        public int Variant;                 // which building of its kind (the shop of a market), as the view of its inside knows it
        public CityBuilding Building;
        public double DoorI, DoorJ;         // just outside the door, which looks towards +j
    }

    static class CityPlaces
    {
        /// <summary>The point in front of the door of the office where a way into the city begins.</summary>
        public const double OfficeI = WorldScene.DoorI, OfficeJ = WorldScene.OfficeJ0 + WorldScene.OfficeD + 0.15;

        /// <summary>Which inside a building of the city has, if any: every bank looks the same inside, every market is its own.</summary>
        public static bool InsideOf(CityBuilding b, out InteriorKind kind, out int variant)
        {
            variant = b.Kind == 3 ? b.Seed & 0x7fffffff : (b.Kind == 1 ? (b.Seed & 0x7fffffff) % Apartments.All.Length : 0);
            switch (b.Kind)
            {
                case 1: kind = InteriorKind.Entrance; return true;       // the blocks of flats of the city lead into the same entrances and flats as those of the map of homes
                case 3: kind = InteriorKind.Market; return true;
                case 5: kind = InteriorKind.Bank; return true;
                case 6: kind = InteriorKind.Mosque; return true;
                case 7: kind = InteriorKind.Police; return true;
                case 18: kind = InteriorKind.Library; return true;
                case 21: kind = InteriorKind.Gym; return true;
                case 20: kind = InteriorKind.School; return true;       // the school of the campus
                case 29: kind = InteriorKind.Lobby; return true;
                case 26: kind = InteriorKind.Gates; return true;
                case 15: kind = InteriorKind.Mall; return true;
                default: kind = InteriorKind.Bank; return false;
            }
        }

        /// <summary>The places of a kind on the map, the nearest to the office first.</summary>
        public static List<CityPlace> Of(InteriorKind kind)
        {
            List<CityPlace> list = new List<CityPlace>();
            foreach (CityLot l in City.AllLots())
                foreach (CityBuilding b in l.Buildings)
                {
                    InteriorKind k; int v;
                    if (!InsideOf(b, out k, out v) || k != kind) continue;
                    CityPlace p = new CityPlace();
                    p.Kind = k; p.Variant = v; p.Building = b;
                    p.DoorI = b.DoorI > b.I0 && b.DoorI < b.I0 + b.W ? b.DoorI : b.I0 + b.W / 2;
                    p.DoorJ = b.J0 + b.D + 0.15;
                    list.Add(p);
                }
            list.Sort(delegate(CityPlace a, CityPlace b) { return Far(a).CompareTo(Far(b)); });
            return list;
        }

        static double Far(CityPlace p) { return Math.Abs(p.DoorI - OfficeI) + Math.Abs(p.DoorJ - OfficeJ); }

        /// <summary>Does somebody still set out for such a place at this hour of the day?</summary>
        public static bool Open(InteriorKind kind, double hour)
        {
            switch (kind)
            {
                case InteriorKind.Market: return hour >= 8 && hour < 21.5;
                case InteriorKind.Library: return hour >= 9 && hour < 20.5;
                case InteriorKind.Gym: return hour >= 8 && hour < 20.5;
                case InteriorKind.Mall: return hour >= 10 && hour < 21;
                case InteriorKind.Bank: return hour >= 8 && hour < 17.5;
                case InteriorKind.Mosque: return true;
                default: return false;
            }
        }
    }

    /// <summary>
    /// A way on foot over the city, tile by tile: pavements, walks, paths and paving are good, grass is a last resort, buildings, water and fenced grounds are closed.
    /// A street is crossed only where the people of the city cross it (on the line of a pavement, straight over), and the school campus is entered by its gate.
    /// </summary>
    static class CityRoute
    {
        static bool InStreetAlongI(int j) { return CityMap.AvenueRow(j) || City.Loc(j) < 2; }
        static bool InStreetAlongJ(int i) { return City.Loc(i) < 2 || (i >= CityFlow.TramStripA && i < CityFlow.TramStripB); }

        /// <summary>True for a tile of a street that people cross walking along j (or along i).</summary>
        public static bool Crossing(int i, int j, bool alongJ)
        {
            if (alongJ) return InStreetAlongI(j) && !InStreetAlongJ(i) && (City.Loc(i) == 2 || City.Loc(i) == 8 || i == CityFlow.TramStripA - 1 || i == CityFlow.TramStripB);
            return InStreetAlongJ(i) && !InStreetAlongI(j) && (City.Loc(j) == 2 || City.Loc(j) == 8 || j == (int)CityFlow.AvenueJ0 - 1 || j == (int)CityFlow.AvenueJ1);
        }

        /// <summary>True where cars or trams run.</summary>
        public static bool Street(int i, int j) { Ground g = City.GroundAt(i, j); return g == Ground.Road || g == Ground.Tram; }

        static double Cost(Ground g)
        {
            switch (g)
            {
                case Ground.Sidewalk: case Ground.Walk: case Ground.Path: case Ground.Plaza: case Ground.Boardwalk: return 1;
                case Ground.Road: case Ground.Tram: return 1.3;
                case Ground.Slab: return 1.5;
                case Ground.Parking: return 1.7;
                case Ground.Court: return 2.2;
                case Ground.Grass: return 4;
                case Ground.Sand: return 4;
                case Ground.Flowers: return 7;
                default: return 0;                  // closed
            }
        }

        static bool Closed(int i, int j)
        {
            if (Funfair.Inside(i + 0.5, j + 0.5) || Airport.Inside(i, j)) return true;
            int li = City.Loc(i), lj = City.Loc(j);
            if (li >= 3 && li <= 7 && lj >= 3 && lj <= 7)
            {
                int bi = City.Block(i), bj = City.Block(j);
                if (bi >= CityMap.BiMin && bi <= CityMap.BiMax && bj >= CityMap.BjMin && bj <= CityMap.BjMax && City.Lot(bi, bj).Kind == LotKind.Site) return true;      // building sites are fenced
            }
            return false;
        }

        // one step from a tile to a neighbour
        static bool May(int ai, int aj, int bi, int bj)
        {
            bool alongJ = ai == bi;
            if (Street(ai, aj) && !Crossing(ai, aj, alongJ)) return false;
            if (Street(bi, bj) && !Crossing(bi, bj, alongJ)) return false;
            if (Campus.Inside(ai + 0.5, aj + 0.5) != Campus.Inside(bi + 0.5, bj + 0.5))
                return alongJ && Math.Min(aj, bj) == Campus.J1 - 1 && ai + 0.5 > Campus.PedFrom && ai + 0.5 < Campus.PedTo;
            return true;
        }

        static bool[] Buildings(int w, int h)
        {
            bool[] built = new bool[w * h];
            foreach (CityLot l in City.AllLots())
                foreach (CityBuilding b in l.Buildings)
                {
                    if (b.Z0 > 12) continue;                                                      // raised (a sky bridge): one walks under it
                    for (int j = (int)Math.Floor(b.J0); j <= (int)Math.Floor(b.J0 + b.D); j++)
                        for (int i = (int)Math.Floor(b.I0); i <= (int)Math.Floor(b.I0 + b.W); i++)
                        {
                            double ci = i + 0.5, cj = j + 0.5;
                            if (ci <= b.I0 || ci >= b.I0 + b.W || cj <= b.J0 || cj >= b.J0 + b.D) continue;
                            int x = i - CityMap.IMin, y = j - CityMap.JMin;
                            if (x >= 0 && y >= 0 && x < w && y < h) built[y * w + x] = true;
                        }
                }
            return built;
        }

        /// <summary>
        /// The points of a way from one place to another (tiles), or null when there is none. It begins at the first tile centre after the start and ends exactly at the goal.
        /// A start or goal in front of a door may lie off the walkable tiles: the nearest walkable tile below it is used.
        /// </summary>
        public static List<double[]> Find(double fromI, double fromJ, double toI, double toJ)
        {
            int w = CityMap.IMax - CityMap.IMin, h = (int)CityMap.ShoreJ - CityMap.JMin;
            bool[] built = Buildings(w, h);
            Func<int, int, bool> open = delegate(int i, int j)
            {
                int x = i - CityMap.IMin, y = j - CityMap.JMin;
                return x >= 0 && y >= 0 && x < w && y < h && !built[y * w + x] && Cost(City.GroundAt(i, j)) > 0 && !Closed(i, j);
            };
            int si, sj, ti, tj;
            if (!Near(open, fromI, fromJ, out si, out sj) || !Near(open, toI, toJ, out ti, out tj)) return null;

            double[] best = new double[w * h];
            int[] before = new int[w * h];
            for (int k = 0; k < best.Length; k++) { best[k] = double.MaxValue; before[k] = -1; }
            int start = (sj - CityMap.JMin) * w + (si - CityMap.IMin), goal = (tj - CityMap.JMin) * w + (ti - CityMap.IMin);
            SortedDictionary<double, Queue<int>> todo = new SortedDictionary<double, Queue<int>>();
            Action<int, double> push = delegate(int node, double key)
            {
                Queue<int> q;
                if (!todo.TryGetValue(key, out q)) { q = new Queue<int>(); todo[key] = q; }
                q.Enqueue(node);
            };
            best[start] = 0;
            push(start, 0);
            int[] di = { 1, -1, 0, 0 }, dj = { 0, 0, 1, -1 };
            while (todo.Count > 0)
            {
                double key = 0; Queue<int> first = null;
                foreach (KeyValuePair<double, Queue<int>> kv in todo) { key = kv.Key; first = kv.Value; break; }
                int node = first.Dequeue();
                if (first.Count == 0) todo.Remove(key);
                if (node == goal) break;
                int i = node % w + CityMap.IMin, j = node / w + CityMap.JMin;
                for (int d = 0; d < 4; d++)
                {
                    int ni = i + di[d], nj = j + dj[d];
                    if (!open(ni, nj) || !May(i, j, ni, nj)) continue;
                    int next = (nj - CityMap.JMin) * w + (ni - CityMap.IMin);
                    double cost = best[node] + Cost(City.GroundAt(ni, nj));
                    if (before[node] >= 0 && before[node] % w - node % w != node % w - next % w) cost += 0.05;          // straight on rather than zigzag
                    if (cost >= best[next] - 1e-9) continue;
                    best[next] = cost; before[next] = node;
                    push(next, Math.Round(cost, 3));
                }
            }
            if (goal != start && before[goal] < 0) return null;
            List<double[]> way = new List<double[]>();
            for (int node = goal; node != start && node >= 0; node = before[node]) way.Add(new[] { node % w + CityMap.IMin + 0.5, node / w + CityMap.JMin + 0.5 });
            way.Add(new[] { si + 0.5, sj + 0.5 });
            way.Reverse();
            way.Add(new[] { toI, toJ });
            return way;
        }

        // the walkable tile of a point, or the nearest one in front of it (towards +j, where doors look), a little to either side
        static bool Near(Func<int, int, bool> open, double i, double j, out int ti, out int tj)
        {
            int ci = (int)Math.Floor(i), cj = (int)Math.Floor(j);
            for (int down = 0; down <= 4; down++)
                foreach (int side in new[] { 0, -1, 1 })
                    if (open(ci + side, cj + down) && !Street(ci + side, cj + down)) { ti = ci + side; tj = cj + down; return true; }
            ti = ci; tj = cj;
            return false;
        }
    }

    /// <summary>Somebody walking along a way through the city. At a street they wait until its cars are held long enough to get across.</summary>
    sealed class CityStroller
    {
        readonly List<double[]> way;
        int next;
        bool crossing;                              // has been let go over the street it is at

        public double I, J, Walked;
        public double Di, Dj;                       // the way it looks
        public bool Walking, Waiting;

        public CityStroller(double i, double j, List<double[]> points) { I = i; J = j; way = points; }

        public bool Done { get { return next >= way.Count; } }
        /// <summary>The points still ahead.</summary>
        public IEnumerable<double[]> Ahead { get { for (int k = next; k < way.Count; k++) yield return way[k]; } }

        /// <summary>
        /// Walks on for a moment at a speed (tiles a second). <paramref name="mayCross"/> says whether the cars of the streets along an axis (0 along i) are held
        /// for so many seconds more; null lets everybody go. True once the end of the way is reached.
        /// </summary>
        public bool Step(double seconds, double speed, Func<int, double, bool> mayCross)
        {
            double left = speed * seconds;
            Waiting = false;
            while (left > 1e-9 && next < way.Count)
            {
                double[] to = way[next];
                double di = to[0] - I, dj = to[1] - J, d = Math.Sqrt(di * di + dj * dj);
                bool onStreet = CityRoute.Street((int)Math.Floor(I), (int)Math.Floor(J)), toStreet = CityRoute.Street((int)Math.Floor(to[0]), (int)Math.Floor(to[1]));
                if (!onStreet && !toStreet) crossing = false;
                if (!onStreet && toStreet && !crossing)
                {
                    int tiles = 0;
                    for (int k = next; k < way.Count && CityRoute.Street((int)Math.Floor(way[k][0]), (int)Math.Floor(way[k][1])); k++) tiles++;
                    int carAxis = Math.Abs(dj) > Math.Abs(di) ? 0 : 1;
                    if (mayCross != null && !mayCross(carAxis, (tiles + 0.8) / speed + 0.5)) { Waiting = true; break; }
                    crossing = true;
                }
                double go = Math.Min(left, d);
                if (d > 1e-9) { Di = di / d; Dj = dj / d; I += Di * go; J += Dj * go; }
                left -= go; Walked += go;
                if (d - go < 1e-9) next++;
            }
            Walking = !Waiting && next < way.Count;
            return Done;
        }
    }
}
