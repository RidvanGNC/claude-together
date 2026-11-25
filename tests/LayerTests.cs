// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
// Checks of the layer table and the depth sorter of the city picture: no drawing, no window.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using ClaudeTogether;

static class LayerTests
{
    // where a box lies on the screen (pixels of the map picture): x = (i - j) * 24, y = (i + j) * 12 - z
    static SortItem Item(ItemKind kind, Box3 b, int margin)
    {
        int x0 = int.MaxValue, y0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue;
        foreach (double i in new[] { b.I0, b.I1 })
            foreach (double j in new[] { b.J0, b.J1 })
                foreach (double z in new[] { b.Z0, b.Z1 })
                {
                    int x = (int)Math.Round((i - j) * 24), y = (int)Math.Round((i + j) * 12 - z);
                    x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y);
                }
        return new SortItem(kind, b, x0 - margin, y0 - margin, x1 + margin, y1 + margin);
    }

    static int IndexIn(List<SortItem> order, SortItem it) { return order.IndexOf(it); }

    static List<SortItem> Sort(params SortItem[] items)
    {
        List<SortItem> res = new List<SortItem>();
        DepthSorter.Order(new List<SortItem>(items), res);
        return res;
    }

    // strongly connected components (Tarjan) of the relation graph of the overlapping things, to tell which pairs may break the order (a cycle)
    static int[] Components(List<SortItem> items, out int count)
    {
        int n = items.Count;
        List<int>[] adj = new List<int>[n];
        for (int a = 0; a < n; a++) adj[a] = new List<int>();
        for (int a = 0; a < n; a++)
            for (int b = a + 1; b < n; b++)
            {
                SortItem x = items[a], y = items[b];
                if (x.Sx0 >= y.Sx1 || y.Sx0 >= x.Sx1 || x.Sy0 >= y.Sy1 || y.Sy0 >= x.Sy1) continue;
                if (DepthSorter.Compare(x, y) < 0) adj[a].Add(b); else adj[b].Add(a);
            }
        int[] idx = new int[n], low = new int[n], comp = new int[n];
        bool[] on = new bool[n];
        for (int k = 0; k < n; k++) { idx[k] = -1; comp[k] = -1; }
        Stack<int> st = new Stack<int>();
        int counter = 0, cnt = 0;
        Action<int> dfs = null;
        dfs = delegate(int v)
        {
            idx[v] = low[v] = counter++; st.Push(v); on[v] = true;
            foreach (int w in adj[v])
            {
                if (idx[w] < 0) { dfs(w); low[v] = Math.Min(low[v], low[w]); }
                else if (on[w]) low[v] = Math.Min(low[v], idx[w]);
            }
            if (low[v] == idx[v])
            {
                int w;
                do { w = st.Pop(); on[w] = false; comp[w] = cnt; } while (w != v);
                cnt++;
            }
        };
        for (int v = 0; v < n; v++) if (idx[v] < 0) dfs(v);
        count = cnt;
        return comp;
    }

    public static void Run(Action<bool, string> Check)
    {
        // the table: every kind has a rule, the layers are the ones meant
        bool tableOk = true;
        foreach (ItemKind k in Enum.GetValues(typeof(ItemKind))) { KindRule r = LayerTable.Of(k); if (r.MarginX < 0 || r.MarginUp < 0 || r.Height < 0) tableOk = false; }
        Check(tableOk && LayerTable.Of(ItemKind.Mountain).Layer == RenderLayer.Backdrop && LayerTable.Of(ItemKind.Car).Layer == RenderLayer.World && LayerTable.Of(ItemKind.Glow).Layer == RenderLayer.Overlay && LayerTable.Of(ItemKind.GroundDecal).Layer == RenderLayer.Decal,
            "layers: every kind of thing has a rule (layer, bias, size) and the backdrop, decal, world and overlay layers hold the kinds they should");

        // the layers: backdrop, decal, world, overlay, whatever the depth
        SortItem glow = Item(ItemKind.Glow, Box3.Around(0, 0, 0, 0, 0, 0), 5), car = Item(ItemKind.Car, Box3.Around(30, 30, 0.7, 0.3, 0, 15), 5), mtn = Item(ItemKind.Mountain, Box3.Around(80, 80, 0, 0, 0, 0), 5), decal = Item(ItemKind.GroundDecal, Box3.Around(60, 60, 0.3, 0.3, 0, 0), 5);
        List<SortItem> ord = Sort(glow, car, mtn, decal);
        Check(ord[0] == mtn && ord[1] == decal && ord[2] == car && ord[3] == glow, "layers: the backdrop is drawn first, then the decals, then the world, then what floats over it, whatever their depth");

        // a long building and what stands round it: in front of its long faces (south and east) things come after it, behind it before it
        SortItem house = Item(ItemKind.Building, new Box3(10, 15, 10, 13, 0, 50), 10);
        SortItem engine = Item(ItemKind.Prop, Box3.Around(11.4, 14.1, 1.1, 0.4, 0, 20), 4);       // at the door, in front of the face towards +j
        SortItem tree = Item(ItemKind.Tree, Box3.Around(15.6, 11.0, 0.3, 0.3, 0, 36), 12);         // beside the east face
        SortItem back = Item(ItemKind.Tree, Box3.Around(12, 9.4, 0.3, 0.3, 0, 36), 12);           // behind it
        ord = Sort(tree, back, engine, house);
        Check(IndexIn(ord, house) < IndexIn(ord, engine) && IndexIn(ord, house) < IndexIn(ord, tree) && IndexIn(ord, back) < IndexIn(ord, house), "sort: things in front of the long faces of a building come after it, things behind it before it, wherever their points lie");

        // a deck high over the lanes: cars and trams below it are drawn before it, a person on it after it
        SortItem deck = Item(ItemKind.BridgePiece, new Box3(6.1, 6.9, 20.25, 20.75, 24, 38), 4);
        SortItem under = Item(ItemKind.Car, Box3.Around(6.5, 20.5, 0.7, 0.3, 0, 15), 4);
        SortItem walker = Item(ItemKind.Commuter, Box3.Around(6.5, 20.5, 0.12, 0.12, 28, 44), 4);
        ord = Sort(walker, deck, under);
        Check(IndexIn(ord, under) < IndexIn(ord, deck) && IndexIn(ord, deck) < IndexIn(ord, walker), "sort: a car under a deck is drawn before the deck, somebody on the deck after it");

        // a tram and a car in the next lane: the tram is behind whatever the position along its length
        bool tramOk = true;
        for (double dx = -1.5; dx <= 1.5; dx += 0.25)
        {
            SortItem tram = Item(ItemKind.Tram, Box3.Around(5.5, 19.6, 1.3, 0.3, 0, 21), 6);
            SortItem car2 = Item(ItemKind.Car, Box3.Around(5.5 + dx, 20.5, 0.7, 0.3, 0, 15), 6);
            ord = Sort(car2, tram);
            if (IndexIn(ord, tram) > IndexIn(ord, car2)) tramOk = false;
        }
        Check(tramOk, "sort: a tram is drawn before a car in the lane in front of it at every place along the tram, and the other way round for the lane behind it");

        // two things with the same box: the bias of their kind decides (a motion drawn over its prop)
        SortItem prop = Item(ItemKind.Prop, Box3.Around(20, 20, 0.5, 0.5, 0, 30), 8), motion = Item(ItemKind.PropMotion, Box3.Around(20, 20, 0.5, 0.5, 0, 30), 8);
        ord = Sort(motion, prop);
        Check(ord[0] == prop && ord[1] == motion, "sort: two things with the same box are drawn by the bias of their kind (the motion of a ride over the ride)");

        // empty and single lists
        List<SortItem> none = new List<SortItem>();
        DepthSorter.Order(new List<SortItem>(), none);
        Check(none.Count == 0 && Sort(car).Count == 1, "sort: an empty list and a list with one thing are no trouble");

        // random scenes of things that do not overlap on the ground: the order keeps every certain relation (but inside a cycle), is the same for any input order, and no thing is lost
        Random rng = new Random(5);
        int scenes = 0, violations = 0, notSame = 0, lost = 0, cycles = 0;
        for (int sc = 0; sc < 120; sc++)
        {
            int n = 20 + rng.Next(160);
            List<SortItem> items = new List<SortItem>();
            bool[,] used = new bool[40, 40];
            for (int k = 0; k < n; k++)
            {
                int ci = rng.Next(0, 38), cj = rng.Next(0, 38), wi = 1 + rng.Next(3), wj = 1 + rng.Next(3);
                bool free = true;
                for (int a = ci; a < ci + wi && a < 40; a++) for (int b = cj; b < cj + wj && b < 40; b++) if (used[a, b]) free = false;
                if (!free) continue;
                for (int a = ci; a < ci + wi && a < 40; a++) for (int b = cj; b < cj + wj && b < 40; b++) used[a, b] = true;
                double h = rng.Next(0, 4) == 0 ? rng.Next(10, 60) : rng.Next(4, 24);
                items.Add(Item(rng.Next(2) == 0 ? ItemKind.Building : ItemKind.Prop, new Box3(ci + 0.05, ci + wi - 0.05, cj + 0.05, cj + wj - 0.05, 0, h), rng.Next(0, 30)));
            }
            // distinct keys so that the result does not depend on the input order
            for (int k = 0; k < items.Count; k++) items[k].Key += k * 1e-6;
            List<SortItem> res = new List<SortItem>();
            DepthSorter.Order(items, res);
            if (res.Count != items.Count || res.Distinct().Count() != items.Count) lost++;
            int comps; int[] comp = Components(items, out comps);
            if (comps < items.Count) cycles++;
            Dictionary<SortItem, int> pos = new Dictionary<SortItem, int>();
            for (int k = 0; k < res.Count; k++) pos[res[k]] = k;
            for (int a = 0; a < items.Count; a++)
                for (int b = a + 1; b < items.Count; b++)
                {
                    SortItem x = items[a], y = items[b];
                    if (x.Sx0 >= y.Sx1 || y.Sx0 >= x.Sx1 || x.Sy0 >= y.Sy1 || y.Sy0 >= x.Sy1) continue;
                    if (comp[a] == comp[b]) continue;
                    int want = DepthSorter.Compare(x, y);
                    if ((want < 0) != (pos[x] < pos[y])) violations++;
                }
            List<SortItem> shuffled = items.OrderBy(q => rng.Next()).ToList();
            List<SortItem> res2 = new List<SortItem>();
            DepthSorter.Order(shuffled, res2);
            if (comps == items.Count)
                for (int k = 0; k < res.Count; k++) if (res[k] != res2[k]) { notSame++; break; }
            scenes++;
        }
        Check(violations == 0 && lost == 0, "sort: over " + scenes + " random scenes every certain relation between things that overlap on the screen is kept (outside cycles) and nothing is lost (" + violations + " violations, " + lost + " lost, " + cycles + " scenes with a cycle)");
        Check(notSame == 0, "sort: the order does not depend on the order in which the things were put in (" + notSame + " scenes differ)");

        // many identical things (the worst case for the pairs) and a big scene: no crash, all things come out, and it is fast enough
        List<SortItem> same = new List<SortItem>();
        for (int k = 0; k < 500; k++) same.Add(Item(ItemKind.Prop, Box3.Around(10, 10, 0.5, 0.5, 0, 20), 6));
        List<SortItem> sameOut = new List<SortItem>();
        DepthSorter.Order(same, sameOut);
        List<SortItem> big = new List<SortItem>();
        for (int k = 0; k < 4000; k++) big.Add(Item(ItemKind.Car, Box3.Around(rng.NextDouble() * 70, rng.NextDouble() * 90, 0.7, 0.3, 0, 15), 20));
        List<SortItem> bigOut = new List<SortItem>();
        Stopwatch sw = Stopwatch.StartNew();
        DepthSorter.Order(big, bigOut);
        DepthSorter.Order(big, bigOut);
        long ms = sw.ElapsedMilliseconds / 2;
        Check(sameOut.Count == 500 && bigOut.Count == 4000 && ms < 400, "sort: 500 things with the same box and a scene of 4000 things are sorted completely, the big one in " + ms + " ms");
    }
}
