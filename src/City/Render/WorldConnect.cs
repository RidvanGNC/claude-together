// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    static partial class WorldArt
    {
        /// <summary>True for a tile that is drawn as a bridge over the river (water below, the deck a little higher): it is its own thing and takes no part in the connections.</summary>
        static bool BridgeTile(int i, int j, Ground k)
        {
            return i >= CityMap.RiverI0 && i <= CityMap.RiverI1 && (j <= CityMap.PavJ || (j >= CityMap.PromJ && j < CityMap.SandJ)) && (k == Ground.Road || k == Ground.Walk || k == Ground.Sidewalk || k == Ground.Tram || k == Ground.Boardwalk);
        }

        /// <summary>The ground of a tile as the connections see it: a bridge is a neutral material (no rule) so nothing rounds into it.</summary>
        static Ground ConnectGround(int i, int j)
        {
            Ground k = City.GroundAt(i, j);
            return BridgeTile(i, j, k) ? Ground.Tram : k;
        }

        /// <summary>The colour of a material where it rounds into a neighbouring tile (the same tones the tile itself is painted with).</summary>
        static int ConnectColor(Ground m, int i, int j)
        {
            int seed = City.Hash(i, j, 9);
            switch (m)
            {
                case Ground.Water: return C(Ramp.Water, 2);
                case Ground.Grass: return C(Ramp.Grass, 1 + seed % 2);
                case Ground.Flowers: return C(Ramp.Grass, seed % 3);
                case Ground.Path: return C(Ramp.Cream, 2);
                case Ground.Plaza: return ((i + j) & 1) == 0 ? C(Ramp.Concrete, 2) : C(Ramp.Stone, 3);
                case Ground.Walk: return ((i + j) & 1) == 0 ? C(Ramp.Cream, 3) : C(Ramp.Concrete, 3);
                case Ground.Sidewalk: return C(Ramp.Concrete, 2);
                case Ground.Road: return C(Ramp.Asphalt, 2);
                default: return C(Ramp.Grass, 1);
            }
        }

        /// <summary>
        /// After a tile is painted: the pixels near its corners that a neighbouring material owns (a rounded pond, a rounded lawn, the kerb at a junction) are painted in that material.
        /// Only tiles that touch a material with a rule are looked at.
        /// </summary>
        static void ConnectPass(Px p, int i, int j, int cx, int cy)
        {
            Ground[,] n = new Ground[3, 3];
            bool need = false;
            for (int y = 0; y < 3; y++)
                for (int x = 0; x < 3; x++) n[x, y] = ConnectGround(i - 1 + x, j - 1 + y);
            Ground me = n[1, 1];
            for (int y = 0; y < 3 && !need; y++)
                for (int x = 0; x < 3; x++) if (Connections.Meet(me, n[x, y])) { need = true; break; }
            if (!need) return;
            double rmax = Connections.MaxRadius;
            for (int r = 0; r < Iso.HH * 2; r++)
            {
                int hw = r < Iso.HH ? 2 * r + 2 : 2 * (Iso.HH * 2 - 1 - r) + 2;
                for (int x = -hw; x < hw; x++)
                {
                    // the place of the pixel's middle in tile coordinates inside this tile
                    double dx = (x + 0.5) / Iso.HW, dy = (r + 0.5) / Iso.HH;
                    double ta = (dx + dy) / 2, tb = (dy - dx) / 2;
                    ta = Math.Max(0, Math.Min(0.9999, ta)); tb = Math.Max(0, Math.Min(0.9999, tb));      // the pixels on the rim of the diamond belong to the tile too
                    if (Math.Min(ta, 1 - ta) >= rmax || Math.Min(tb, 1 - tb) >= rmax) continue;
                    int vi = ta < 0.5 ? 0 : 1, vj = tb < 0.5 ? 0 : 1;                    // the nearest corner of the tile
                    Ground o = Connections.Owner(n[vi, vj], n[vi + 1, vj], n[vi, vj + 1], n[vi + 1, vj + 1], ta - vi, tb - vj);
                    if (o != me) p.P(cx + x, cy + r, ConnectColor(o, i, j));
                }
            }
        }
    }
}
