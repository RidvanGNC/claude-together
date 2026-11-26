// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
// Checks of the Texture Connection Generator: every pixel near a corner has exactly one owner, rules, symmetry, far from corners nothing changes. No drawing, no window.
using System;
using System.Collections.Generic;
using ClaudeTogether;

static class ConnectTests
{
    static bool Has(Ground[] q, Ground g) { foreach (Ground x in q) if (x == g) return true; return false; }

    public static void Run(Action<bool, string> Check)
    {
        // the table of rules: from a stronger material to a weaker one, never both ways, radii that keep the corners of a tile apart
        bool rulesOk = Connections.Rules.Count > 5 && Connections.MaxRadius < 0.5; string rulesWhy = "";
        foreach (ConnectRule r in Connections.Rules)
        {
            if (Connections.Priority(r.Over) <= Connections.Priority(r.Under)) { rulesOk = false; rulesWhy += r.Over + ">" + r.Under + " priority; "; }
            if (Connections.Radius(r.Under, r.Over) > 0) { rulesOk = false; rulesWhy += r.Over + "<>" + r.Under + " both ways; "; }
            if (r.R <= 0 || r.R > 0.45) { rulesOk = false; rulesWhy += r.Over + ">" + r.Under + " radius; "; }
        }
        foreach (ConnectRule a in Connections.Rules) foreach (ConnectRule b in Connections.Rules)
            if (a != b && a.Over == b.Over && a.Under == b.Under) { rulesOk = false; rulesWhy += "duplicate; "; }
        Check(rulesOk, "connect: the rules go from a stronger to a weaker material, never both ways, with radii under half a tile " + rulesWhy);

        // every arrangement of six materials round a corner, a grid of places: the owner is one of the four materials, far from the corner it is the tile's own,
        // a uniform corner is untouched, and the answer does not depend on how often it is asked
        Ground[] set = { Ground.Water, Ground.Grass, Ground.Path, Ground.Sidewalk, Ground.Road, Ground.Sand };
        bool inSet = true, far = true, uniform = true, mirror = true, edges = true, again = true; string why = "";
        long rounded = 0, places = 0;
        double[] grid = new double[41]; for (int k = 0; k < 41; k++) grid[k] = -0.5 + k * 0.025 + 0.0123;
        Ground[] q = new Ground[4];
        for (int a = 0; a < 6; a++) for (int b = 0; b < 6; b++) for (int c = 0; c < 6; c++) for (int d = 0; d < 6; d++)
        {
            q[0] = set[a]; q[1] = set[b]; q[2] = set[c]; q[3] = set[d];
            foreach (double u in grid) foreach (double v in grid)
            {
                Ground o = Connections.Owner(q[0], q[1], q[2], q[3], u, v);
                Ground own = q[(v < 0 ? 0 : 2) + (u < 0 ? 0 : 1)];
                places++;
                if (!Has(q, o)) { inSet = false; why = "owner not among the four " + a + b + c + d; }
                if ((Math.Abs(u) >= Connections.MaxRadius || Math.Abs(v) >= Connections.MaxRadius) && o != own) { far = false; why = "changed far from the corner " + a + b + c + d + " at " + u + "," + v; }
                if (o != own) rounded++;
                if (a == b && b == c && c == d && o != q[0]) { uniform = false; why = "uniform changed"; }
                if (o != Connections.Owner(q[0], q[1], q[2], q[3], u, v)) again = false;
                // a mirror along i, a mirror along j and the turn of the corner (i and j swapped) give the mirrored answer
                if (o != Connections.Owner(q[1], q[0], q[3], q[2], -u, v)) { mirror = false; why = "mirror i " + a + b + c + d + " at " + u + "," + v; }
                if (o != Connections.Owner(q[2], q[3], q[0], q[1], u, -v)) { mirror = false; why = "mirror j " + a + b + c + d + " at " + u + "," + v; }
                if (o != Connections.Owner(q[0], q[2], q[1], q[3], v, u)) { mirror = false; why = "swap " + a + b + c + d + " at " + u + "," + v; }
                // two neighbouring quarters of one material and two of another: a straight edge, left alone
                if (q[0] == q[1] && q[2] == q[3] && o != own) { edges = false; why = "a straight edge changed " + a + b + c + d; }
                if (q[0] == q[2] && q[1] == q[3] && o != own) { edges = false; why = "a straight edge changed " + a + b + c + d; }
            }
        }
        Check(inSet && uniform && again, "connect: every place near a corner has one owner that is one of the four materials, a uniform corner is untouched (" + places + " places) " + why);
        Check(far, "connect: farther than the radius from a corner every pixel keeps its own tile's material " + why);
        Check(mirror, "connect: mirrored and turned arrangements give mirrored answers " + why);
        Check(edges && rounded > places / 500, "connect: a straight edge between two materials is left alone, and corners are rounded in " + rounded + " places " + why);

        // the shapes: a lawn quarter in a pavement is rounded off at its corner, a pond of three quarters is filled in its fourth, a road meets a kerb with a radius
        Ground W = Ground.Water, G = Ground.Grass, S = Ground.Sidewalk, R = Ground.Road;
        bool shapes = Connections.Owner(S, S, S, G, 0.01, 0.01) == S && Connections.Owner(S, S, S, G, 0.4, 0.4) == G && Connections.Owner(S, S, S, G, 0.4, 0.01) == G;
        shapes = shapes && Connections.Owner(W, W, W, G, 0.01, 0.01) == W && Connections.Owner(W, W, W, G, 0.4, 0.4) == G && Connections.Owner(W, W, W, G, 0.4, 0.01) == G;
        shapes = shapes && Connections.Owner(R, R, R, S, 0.01, 0.01) == R && Connections.Owner(R, R, R, S, 0.4, 0.4) == S;
        shapes = shapes && Connections.Owner(G, S, S, G, -0.01, -0.01) == G && Connections.Owner(G, S, S, G, 0.01, -0.01) == S;       // a checkerboard corner is not rounded
        Check(shapes, "connect: a lawn corner is rounded off, a pond's concave corner is filled, the kerb is rounded");

        // a whole random map of materials: round every corner, every pixel's owner is a material of the tiles round it, and there are as many rounded pixels as the rules give
        Random rng = new Random(11);
        Ground[,] map = new Ground[40, 40];
        Ground[] pool = { Ground.Water, Ground.Grass, Ground.Flowers, Ground.Path, Ground.Plaza, Ground.Sidewalk, Ground.Road, Ground.Sand, Ground.Sea };
        for (int j = 0; j < 40; j++) for (int i = 0; i < 40; i++) map[i, j] = ((i / 4 + j / 4) % 3 == 0) ? pool[rng.Next(pool.Length)] : pool[(i / 4 * 7 + j / 4 * 3) % pool.Length];
        Func<int, int, Ground> at = delegate(int i, int j) { if (i < 0 || j < 0 || i >= 40 || j >= 40) return Ground.Rock; return map[i, j]; };
        bool wholeOk = true; string wholeWhy = ""; int changed = 0, pixels = 0;
        for (double b = 1; b < 39; b += 0.0625) for (double a = 1; a < 39; a += 0.0625)
        {
            Ground o = Connections.OwnerAt(at, a, b);
            Ground own = at((int)Math.Floor(a), (int)Math.Floor(b));
            pixels++;
            bool found = false;
            for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) if (at((int)Math.Floor(a) + di, (int)Math.Floor(b) + dj) == o) found = true;
            if (!found) { wholeOk = false; wholeWhy = "owner of a place is no neighbour " + a + "," + b; }
            double fa = a - Math.Floor(a), fb = b - Math.Floor(b);
            if (Math.Min(fa, 1 - fa) >= Connections.MaxRadius && Math.Min(fb, 1 - fb) >= Connections.MaxRadius && o != own) { wholeOk = false; wholeWhy = "centre of a tile changed " + a + "," + b; }
            if (o != own) changed++;
        }
        Check(wholeOk && changed > 200, "connect: on a map of mixed materials every place is owned by a neighbouring tile's material, tile centres keep their own (" + changed + " of " + pixels + " places rounded) " + wholeWhy);

        // the real city: ponds and lawns exist and are rounded
        CityMap.Use(0);
        Func<int, int, Ground> real = delegate(int i, int j) { return City.GroundAt(i, j); };
        int roundedReal = 0; bool realOk = true;
        for (double b = CityMap.JMin + 1; b < CityMap.JMax - 1; b += 0.125) for (double a = CityMap.IMin + 1; a < CityMap.IMax - 1; a += 0.125)
        {
            Ground o = Connections.OwnerAt(real, a, b);
            Ground own = real((int)Math.Floor(a), (int)Math.Floor(b));
            if (o != own) { roundedReal++; if (Connections.Priority(o) == 0 && !Connections.Takes(o)) realOk = false; }
        }
        Check(realOk && roundedReal > 300, "connect: the city has " + roundedReal + " rounded places (lawns, ponds, kerbs), all from materials with rules");
    }
}
