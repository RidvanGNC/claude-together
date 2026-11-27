// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The footbridges over the avenue at the tram stops: an open deck with rails of posts and bars, stairs with hand rails that stand on the steps, a middle stair down
    // to the platform. The bridge is one scene, rendered once with one outline and cut into pieces (a half tile of deck, two steps of a stair), each in two layers: what
    // lies behind a person who walks over it (the steps, the far rail) and what stands in front of him (the near rail). Every piece is sorted by itself with the
    // cars, the trams and the people, so a tram or a car that passes under the deck is covered by it and a person on the deck stands between its rails.
    static partial class WorldArt
    {
        const int DeckParts = 11, StairParts = 6, PillarParts = 2, BridgeParts = DeckParts + StairParts * 3 + PillarParts;
        // heights in pixels: the deck hangs high enough that every bus, lorry and tram passes clearly under it (the tallest, a tram with its pantograph, reaches 27)
        const double DeckBottom = CityFlow.DeckZ - 2, DeckTop = CityFlow.DeckZ + 1, RailTop = DeckTop + 11;
        const double SideStep = 6, MiddleStep = 5, PillarV = 50;
        static Sprite[] fbSprites;
        static int fbStep = int.MinValue;

        static double SideStepTop(int k) { return DeckBottom - 1 - k * (DeckBottom - 4) / 11.0; }                    // the tread of step k of a side stair, from the deck down
        static double MiddleStepTop(int k) { return DeckBottom - (k + 1) * (DeckBottom - 4.5) / 12.0; }               // and of the stair down to the platform
        static double StairTop(double len) { return RailTop - len * (RailTop - 14) / (12 * SideStep); }                // the height of a hand rail at a distance (pixels) from the deck
        static double MiddleTop(double len) { return RailTop - len * (RailTop - 15) / (12 * MiddleStep); }

        static void RailV(RayScene s, RMat rail, double u, double va, double vb)
        {
            if (vb <= va + 0.01) return;
            s.Box(rail, u - 0.6, u + 0.6, va, vb, RailTop - 2, RailTop);
            s.Box(rail, u - 0.4, u + 0.4, va, vb, DeckTop + 4, DeckTop + 5);
            for (double v = va + 3; v < vb; v += 6) s.Box(rail, u - 0.5, u + 0.5, v - 0.5, v + 0.5, DeckTop, RailTop - 2);
        }

        static void RailU(RayScene s, RMat rail, double v)
        {
            s.Box(rail, -9, 9, v - 0.6, v + 0.6, RailTop - 2, RailTop);
            s.Box(rail, -9, 9, v - 0.4, v + 0.4, DeckTop + 4, DeckTop + 5);
            foreach (double u in new[] { -8.5, -3.0, 3.0, 8.5 }) s.Box(rail, u - 0.5, u + 0.5, v - 0.5, v + 0.5, DeckTop, RailTop - 2);
        }

        /// <summary>A hand rail along a stair between two distances from the deck: a thin sloping bar, and a post on every step down to its tread.</summary>
        static void StairRail(RayScene s, RMat rail, int side, double a, double b, double v, bool middle, int k0, int k1)
        {
            double sg = side;                                                              // -1 the north stair (towards -i), +1 the others
            const double off = 9;
            Func<double, double> top = middle ? (Func<double, double>)MiddleTop : (Func<double, double>)StairTop;
            double za = top(a - off), zb = top(b - off);
            s.Hull(rail, sg * a, v - 0.6, za, sg * b, v - 0.6, zb, sg * a, v + 0.6, za, sg * b, v + 0.6, zb, sg * a, v - 0.6, za - 1.6, sg * b, v - 0.6, zb - 1.6, sg * a, v + 0.6, za - 1.6, sg * b, v + 0.6, zb - 1.6);
            for (int k = k0; k <= k1; k++)
            {
                double len = middle ? MiddleStep : SideStep, uc = off + len * k + len / 2;
                double bottom = middle ? MiddleStepTop(k) : SideStepTop(k);
                s.Box(rail, sg * uc - 0.5, sg * uc + 0.5, v - 0.5, v + 0.5, bottom, top(uc - off) - 1.0);
            }
        }

        static void FbDeck(RayScene s, int d, int layer)
        {
            RMat deck = RMat.Of(Ramp.Concrete), rail = RMat.Of(Ramp.Steel);
            double v0 = -66 + 12 * d, v1 = v0 + 12, vc = (v0 + v1) / 2;
            if (layer == 0)
            {
                s.Shadow(0, vc, 12, 8);
                s.Box(deck, -9, 9, v0, v1, DeckBottom, DeckTop);
                RailV(s, rail, -8.6, Math.Max(v0, -58), v1);                                  // the west rail (it stops where the north stair comes in)
                if (d == 0) RailU(s, rail, -65.4);
            }
            else
            {
                RailV(s, rail, 8.6, Math.Max(v0, -66), Math.Min(v1, -4.5));                    // the east rail has gaps for the middle stair and the south stair
                RailV(s, rail, 8.6, Math.Max(v0, 4.5), Math.Min(v1, 58));
                if (d == DeckParts - 1) RailU(s, rail, 65.4);
            }
        }

        /// <summary>A pillar under one end of the deck: a thing of its own, so that the deck above it is never taken for something that reaches the ground.</summary>
        static void FbPillar(RayScene s, int n, int layer)
        {
            if (layer != 0) return;
            RMat post = RMat.Of(Ramp.Steel, -1), deck = RMat.Of(Ramp.Concrete);
            double pv = n == 0 ? -PillarV : PillarV;
            s.Shadow(0, pv, 7, 5);
            s.Box(post, -4, 4, pv - 2, pv + 2, 0, DeckBottom - 3);
            s.Box(deck, -7, 7, pv - 2.6, pv + 2.6, DeckBottom - 3, DeckBottom);
        }

        static void FbStair(RayScene s, int type, int n, int layer)                         // type 0 north, 1 south, 2 middle
        {
            RMat rail = RMat.Of(Ramp.Steel), step = RMat.Of(Ramp.Concrete, 1);
            bool middle = type == 2;
            int k0 = 2 * n, k1 = 2 * n + 1;
            double sg = type == 0 ? -1 : 1, len = middle ? MiddleStep : SideStep;
            double vBack = type == 0 ? -69.5 : (type == 1 ? 58.5 : -4.0), vFront = type == 0 ? -58.5 : (type == 1 ? 69.5 : 4.0);
            double va = type == 0 ? -70 : (type == 1 ? 58 : -4.5), vb = type == 0 ? -58 : (type == 1 ? 70 : 4.5);
            double a = 9 + len * k0, b = 9 + len * (k1 + 1);
            if (layer == 0)
            {
                s.Shadow(sg * (a + b) / 2, (va + vb) / 2, (b - a) / 2 + 3, 8);
                for (int k = k0; k <= k1; k++)
                {
                    double ua = 9 + len * k, ub = ua + len, h = middle ? MiddleStepTop(k) : SideStepTop(k);
                    if (sg < 0) s.Box(step, -ub, -ua, va, vb, 0, h); else s.Box(step, ua, ub, va, vb, 0, h);
                }
                StairRail(s, rail, (int)sg, a, b, vBack, middle, k0, k1);
            }
            else StairRail(s, rail, (int)sg, a, b, vFront, middle, k0, k1);
        }

        /// <summary>Makes the pieces of the bridge (once for every light).</summary>
        static Sprite[] MakeBridgePieces()
        {
            RayScene s = new RayScene();
            for (int d = 0; d < DeckParts; d++) { s.BeginGroup(d * 2); FbDeck(s, d, 0); s.BeginGroup(d * 2 + 1); FbDeck(s, d, 1); }
            for (int t = 0; t < 3; t++)
                for (int n = 0; n < StairParts; n++)
                {
                    int p = DeckParts + t * StairParts + n;
                    s.BeginGroup(p * 2); FbStair(s, t, n, 0); s.BeginGroup(p * 2 + 1); FbStair(s, t, n, 1);
                }
            for (int n = 0; n < PillarParts; n++)
            {
                int p = BridgeParts - PillarParts + n;
                s.BeginGroup(p * 2); FbPillar(s, n, 0); s.BeginGroup(p * 2 + 1); FbPillar(s, n, 1);
            }
            return s.RenderGroups(true, BridgeParts * 2);
        }

        /// <summary>The box of a piece of the bridge in one of its two layers (the solid part with the far rail, or the near rail).</summary>
        static Box3 BridgePieceBox(int p, int layer, double ib, double jb)
        {
            if (p >= BridgeParts - PillarParts)
            {
                double pj = jb + (p == BridgeParts - PillarParts ? -PillarV : PillarV) / 24.0;
                return new Box3(ib - 0.29, ib + 0.29, pj - 0.11, pj + 0.11, 0, DeckBottom);
            }
            if (p < DeckParts)
            {
                double j0 = jb + (-66 + 12 * p) / 24.0, j1 = j0 + 0.5;
                return layer == 0 ? new Box3(ib - 0.375, ib + 0.375, j0, j1, DeckBottom, RailTop) : new Box3(ib + 0.33, ib + 0.40, j0, j1, DeckTop, RailTop);
            }
            int t = (p - DeckParts) / StairParts, n = (p - DeckParts) % StairParts;
            double len = t == 2 ? MiddleStep : SideStep, a = (9 + len * 2 * n) / 24.0, b = (9 + len * 2 * (n + 1)) / 24.0;
            double high = (t == 2 ? MiddleStepTop(2 * n) : SideStepTop(2 * n)) + 1, low = t == 2 ? MiddleStepTop(2 * n + 1) : SideStepTop(2 * n + 1);
            double rail = t == 2 ? MiddleTop(len * 2 * n) : StairTop(len * 2 * n);
            if (t == 0)
                return layer == 0 ? new Box3(ib - b, ib - a, jb - 70 / 24.0, jb - 58 / 24.0, 0, high) : new Box3(ib - b, ib - a, jb - 58.5 / 24 - 0.03, jb - 58.5 / 24 + 0.03, low, rail);
            if (t == 1)
                return layer == 0 ? new Box3(ib + a, ib + b, jb + 58 / 24.0, jb + 70 / 24.0, 0, high) : new Box3(ib + a, ib + b, jb + 69.5 / 24 - 0.03, jb + 69.5 / 24 + 0.03, low, rail);
            return layer == 0 ? new Box3(ib + a, ib + b, jb - 4.5 / 24.0, jb + 4.5 / 24.0, 0, high) : new Box3(ib + a, ib + b, jb + 4.0 / 24 - 0.03, jb + 4.0 / 24 + 0.03, low, rail);
        }

        /// <summary>Puts the pieces of the footbridge whose middle (on the avenue) is at tile (ib, jb) among the things to draw.</summary>
        static void AddFootbridge(List<Item> items, Iso g, double ib, double jb)
        {
            int sx0 = g.X(ib, jb), sy0 = g.Y(ib, jb, 0);
            if (!OnScreen(sx0 - 200, sy0 - 140, 400, 280)) return;
            if (fbSprites == null || (fbStep != cacheStep && frameWatch.ElapsedMilliseconds < 12))
            {
                if (fbSprites != null) foreach (Sprite o in fbSprites) if (o != null) o.Free();
                fbSprites = MakeBridgePieces(); fbStep = cacheStep;
            }
            Sprite[] sp = fbSprites;
            for (int p = 0; p < BridgeParts; p++)
            {
                double ic, jc, k0, k1;                                                                          // where the piece stands, and the depth of its two layers
                if (p >= BridgeParts - PillarParts) { jc = jb + (p == BridgeParts - PillarParts ? -PillarV : PillarV) / 24; k0 = k1 = ib + jc; }
                else if (p < DeckParts) { double vc = -66 + 12 * p + 6; ic = ib; jc = jb + vc / 24; k0 = ic + jc - 0.02; k1 = ic + 0.36 + jc; }
                else
                {
                    int t = (p - DeckParts) / StairParts, n = (p - DeckParts) % StairParts;
                    double len = t == 2 ? MiddleStep : SideStep, uc = 9 + len * (2 * n) + len;
                    if (t == 0) { ic = ib - uc / 24; jc = jb - 64.0 / 24; k0 = ic + jc - 0.03; k1 = ic + jb - 58.5 / 24; }
                    else if (t == 1) { ic = ib + uc / 24; jc = jb + 64.0 / 24; k0 = ic + jb + 58.5 / 24 + 0.02; k1 = ic + jb + 69.5 / 24; }
                    else { ic = ib + uc / 24; jc = jb; k0 = ic + jc - 0.05; k1 = ic + jc + 4.0 / 24; }
                }
                for (int layer = 0; layer < 2; layer++)
                {
                    Sprite q = sp[p * 2 + layer];
                    if (q == null || q.Bmp.Width <= 1) continue;
                    int bx = sx0 - q.Ax, by = sy0 - q.Ay;
                    Item it = Mk(ItemKind.BridgePiece, BridgePieceBox(p, layer, ib, jb), bx, by, bx + q.Bmp.Width, by + q.Bmp.Height, delegate(Px px) { px.G.DrawImageUnscaled(q.Bmp, bx, by); });
                    it.Key = layer == 0 ? k0 : k1;                                                       // where the boxes do not decide, the depth of the piece does
                    items.Add(it);
                }
            }
        }
    }
}
