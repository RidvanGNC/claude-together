// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// Puts the things of a picture in the order they must be drawn, back to front. The things of the backdrop, decal and overlay layers are sorted by their key. The things of the
    /// world layer are sorted by what they are: two things whose pictures overlap on the screen are compared by their boxes (one lies behind the other along i, along j or below it),
    /// those pairs make a graph and the graph is sorted topologically. A point depth is only used where the boxes cannot decide (they overlap, or two directions disagree), and
    /// where the graph has a cycle it is broken at the thing with the smallest key.
    /// </summary>
    static class DepthSorter
    {
        const double Eps = 0.02;
        const int Cell = 96;

        // buffers kept between pictures so that nothing is allocated for every frame
        static int[] head = new int[0], indeg = new int[0], stamp = new int[0];
        static int[] edgeTo = new int[0], edgeNext = new int[0];
        static int edges;
        static readonly Dictionary<long, List<int>> grid = new Dictionary<long, List<int>>();
        static readonly List<List<int>> pool = new List<List<int>>();

        public static void Order(List<SortItem> items, List<SortItem> result)
        {
            result.Clear();
            for (int k = 0; k < items.Count; k++) items[k].Seq = k;
            List<SortItem> back = new List<SortItem>(), decal = new List<SortItem>(), world = new List<SortItem>(), over = new List<SortItem>();
            foreach (SortItem it in items)
            {
                switch (it.Layer) { case RenderLayer.Backdrop: back.Add(it); break; case RenderLayer.Decal: decal.Add(it); break; case RenderLayer.World: world.Add(it); break; default: over.Add(it); break; }
            }
            SortByKey(back); SortByKey(decal); SortByKey(over);
            result.AddRange(back); result.AddRange(decal);
            OrderWorld(world, result);
            result.AddRange(over);
        }

        static void SortByKey(List<SortItem> l)
        {
            l.Sort(delegate(SortItem a, SortItem b) { int c = a.Key.CompareTo(b.Key); return c != 0 ? c : a.Seq.CompareTo(b.Seq); });
        }

        /// <summary>What the boxes say about a and b: -1 a is drawn before b, +1 after, 0 nothing certain.</summary>
        public static int Relate(SortItem a, SortItem b)
        {
            bool aFirst = a.Box.I1 <= b.Box.I0 + Eps || a.Box.J1 <= b.Box.J0 + Eps || a.Box.Z1 <= b.Box.Z0 + Eps;
            bool bFirst = b.Box.I1 <= a.Box.I0 + Eps || b.Box.J1 <= a.Box.J0 + Eps || b.Box.Z1 <= a.Box.Z0 + Eps;
            if (aFirst && !bFirst) return -1;
            if (bFirst && !aFirst) return 1;
            return 0;
        }

        /// <summary>The order of two things that overlap on the screen: by their boxes, else by height when they stand on each other, else by their keys.</summary>
        public static int Compare(SortItem a, SortItem b)
        {
            int r = Relate(a, b);
            if (r != 0) return r;
            bool overI = a.Box.I0 < b.Box.I1 - Eps && b.Box.I0 < a.Box.I1 - Eps, overJ = a.Box.J0 < b.Box.J1 - Eps && b.Box.J0 < a.Box.J1 - Eps;
            if (overI && overJ && Math.Abs(a.Box.Z0 - b.Box.Z0) > 0.5) return a.Box.Z0 < b.Box.Z0 ? -1 : 1;
            int c = a.Key.CompareTo(b.Key);
            if (c != 0) return c < 0 ? -1 : 1;
            return a.Seq < b.Seq ? -1 : 1;
        }

        static void Grow(int n)
        {
            if (head.Length < n) { head = new int[n * 2]; indeg = new int[n * 2]; stamp = new int[n * 2]; }
        }

        static void AddEdge(int from, int to)
        {
            if (edges >= edgeTo.Length) { Array.Resize(ref edgeTo, Math.Max(256, edgeTo.Length * 2)); Array.Resize(ref edgeNext, edgeTo.Length); }
            edgeTo[edges] = to; edgeNext[edges] = head[from]; head[from] = edges++;
            indeg[to]++;
        }

        static void OrderWorld(List<SortItem> w, List<SortItem> result)
        {
            int n = w.Count;
            if (n == 0) return;
            Grow(n);
            for (int k = 0; k < n; k++) { head[k] = -1; indeg[k] = 0; stamp[k] = -1; }
            edges = 0;
            foreach (List<int> l in grid.Values) { l.Clear(); pool.Add(l); }
            grid.Clear();
            for (int a = 0; a < n; a++)
            {
                SortItem ia = w[a];
                int cx0 = FloorDiv(ia.Sx0, Cell), cx1 = FloorDiv(ia.Sx1, Cell), cy0 = FloorDiv(ia.Sy0, Cell), cy1 = FloorDiv(ia.Sy1, Cell);
                for (int cx = cx0; cx <= cx1; cx++)
                    for (int cy = cy0; cy <= cy1; cy++)
                    {
                        long key = ((long)cx << 32) ^ (uint)cy;
                        List<int> cell;
                        if (!grid.TryGetValue(key, out cell))
                        {
                            if (pool.Count > 0) { cell = pool[pool.Count - 1]; pool.RemoveAt(pool.Count - 1); } else cell = new List<int>();
                            grid[key] = cell;
                        }
                        foreach (int b in cell)
                        {
                            if (stamp[b] == a) continue;
                            stamp[b] = a;
                            SortItem ib = w[b];
                            if (ia.Sx0 >= ib.Sx1 || ib.Sx0 >= ia.Sx1 || ia.Sy0 >= ib.Sy1 || ib.Sy0 >= ia.Sy1) continue;
                            if (Compare(ib, ia) < 0) AddEdge(b, a); else AddEdge(a, b);
                        }
                        cell.Add(a);
                    }
            }
            // the topological sort: of the things with nothing before them the one with the smallest key first; a cycle is broken at the smallest key left
            int[] byKey = new int[n];
            for (int k = 0; k < n; k++) byKey[k] = k;
            Array.Sort(byKey, delegate(int x, int y) { int c = w[x].Key.CompareTo(w[y].Key); return c != 0 ? c : x.CompareTo(y); });
            int[] rank = new int[n];
            for (int k = 0; k < n; k++) rank[byKey[k]] = k;
            bool[] done = new bool[n];
            List<int> ready = new List<int>();
            for (int k = 0; k < n; k++) if (indeg[k] == 0) HeapPush(ready, rank[k]);
            int cursor = 0, out_ = 0;
            while (out_ < n)
            {
                int r;
                if (ready.Count > 0) r = HeapPop(ready);
                else
                {
                    while (done[byKey[cursor]]) cursor++;
                    r = cursor;                                                         // a cycle: the smallest key left goes first
                }
                int v = byKey[r];
                if (done[v]) continue;
                done[v] = true; out_++;
                result.Add(w[v]);
                for (int e = head[v]; e >= 0; e = edgeNext[e])
                {
                    int to = edgeTo[e];
                    if (done[to]) continue;
                    if (--indeg[to] == 0) HeapPush(ready, rank[to]);
                }
            }
        }

        static int FloorDiv(int a, int b) { return a >= 0 ? a / b : -((-a + b - 1) / b); }

        static void HeapPush(List<int> h, int v)
        {
            h.Add(v);
            int i = h.Count - 1;
            while (i > 0) { int p = (i - 1) / 2; if (h[p] <= h[i]) break; int t = h[p]; h[p] = h[i]; h[i] = t; i = p; }
        }

        static int HeapPop(List<int> h)
        {
            int top = h[0], last = h[h.Count - 1];
            h.RemoveAt(h.Count - 1);
            if (h.Count > 0)
            {
                h[0] = last;
                int i = 0;
                while (true)
                {
                    int l = i * 2 + 1, r = l + 1, m = i;
                    if (l < h.Count && h[l] < h[m]) m = l;
                    if (r < h.Count && h[r] < h[m]) m = r;
                    if (m == i) break;
                    int t = h[m]; h[m] = h[i]; h[i] = t; i = m;
                }
            }
            return top;
        }
    }
}
