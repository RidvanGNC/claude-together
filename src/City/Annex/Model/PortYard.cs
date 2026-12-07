// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // The container yard of the port (docs/rework/10, phase 18b): three great cranes between ship and quay, an automatic carrier under each, a yard crane on tyres over each stack;
    // a straddle carrier and a reach stacker working on their own. Everything is a pure function of the seconds of the day, and a container is always in exactly one place. Pure logic.

    /// <summary>What hangs from a crane at a moment: where its trolley is, how high the bottom of the container (or of the one it will take) is, and whether it holds one.</summary>
    struct Hoist
    {
        public double I, Z;
        public bool Loaded;
        public int Colour;
    }

    /// <summary>An automatic carrier at a moment.</summary>
    struct Carrier
    {
        public double I;
        public bool Loaded;
        public int Colour;
    }

    /// <summary>The straddle carrier or the reach stacker at a moment: where it is, how high it holds, and whether it holds a container.</summary>
    struct Lifter
    {
        public double At, Z;
        public bool Loaded;
        public int Colour;
    }

    static class PortYard
    {
        public const int Lanes = 3, Slots = 14, Rows = 6, ShipRows = 8, ShipTiers = 3, Colours = 8;
        public const double SlotLong = 19.7, LaneStagger = 6.5;                    // one move of a crane; how long after the first crane the next one starts
        public const double LandI = SeaSheet.PortI0 + 3.5, TransferI = 70.8;       // where the carrier stands under the great crane, and under the yard crane
        public const double WaterRailI = SeaSheet.PortI0 + 1.0, LandRailI = SeaSheet.PortI0 + 6.0, YardWestI = 69.8, YardEastI = 77.4;
        public const int ShipDeck = 32, Tier = 18, Deck = 10, ShipTravel = 104, YardTravel = 58, BoomZ = 138;
        public const double BoxWide = 0.72, BoxDeep = 3.52;                        // a container, in tiles; it lies along j
        static readonly int[] baseHeight = { 2, 1, 2, 2, 1, 2 };

        /// <summary>Where along j bay `bay` of the ship at the berth begins.</summary>
        public static double BayJ(int bay) { return PortShow.StopJ - PortShow.Long / 2 + 4 + 3.75 * bay; }
        /// <summary>The middle of crane lane k: it works bay 2k.</summary>
        public static double LaneJ(int k) { return BayJ(2 * k) + 0.02 + BoxDeep / 2; }
        public static double ShipRowI(int row) { return PortShow.BerthI - PortShow.Beam / 2 + 0.5 + 0.02 + BoxWide / 2 + 0.75 * row; }
        public static double YardRowI(int row) { return 72.26 + 0.8 * row; }

        static double Clamp(double u) { return u < 0 ? 0 : u > 1 ? 1 : u; }
        static double Ease(double u) { u = Clamp(u); return u * u * (3 - 2 * u); }
        static double Go(double a, double b, double u, double from, double to) { return a + (b - a) * Ease((u - from) / (to - from)); }

        /// <summary>Which move crane k is making (0 .. 13) and how far through it; false when it has nothing to do.</summary>
        public static bool SlotAt(int k, double seconds, out int slot, out double u)
        {
            slot = 0; u = 0;
            long n = PortShow.Current(seconds);
            if (PortShow.KindOf(n) != PortShow.Container) return false;
            double t = seconds - n * PortShow.Period - PortShow.RopesDone - k * LaneStagger;
            if (t < 0 || t >= Slots * SlotLong) return false;
            slot = (int)(t / SlotLong);
            if (slot >= Slots) slot = Slots - 1;
            u = t / SlotLong - slot;
            return true;
        }

        static bool Done(int slot, double u, int move, double at) { return slot > move || (slot == move && u >= at); }

        /// <summary>The colour of the container that belongs in a place of the ship that is in: half are its line's own.</summary>
        public static int ShipColour(double seconds, int bay, int index)
        {
            long n = PortShow.Current(seconds);
            long day = (long)(86400 / PortShow.Period);
            int visit = (int)(((n % day) + day) % day);
            int h = City.Hash(visit % 997 * 31 + bay * 7, index, 9971);
            return h % 2 == 0 ? PortShow.LineOf(n) : (h / 2) % Colours;
        }

        /// <summary>Whether container `index` (tier * 8 + row) of a bay is on board.</summary>
        public static bool ShipHas(double seconds, int bay, int index)
        {
            if (bay % 2 != 0 || bay / 2 >= Lanes) return true;
            int n = ShipTiers * ShipRows - 1 - index;
            if (n < 0 || n >= Rows) return true;
            int slot; double u;
            if (!SlotAt(bay / 2, seconds, out slot, out u)) return true;
            return !Done(slot, u, n, 0.35) || Done(slot, u, Slots - 1 - n, 0.65);
        }

        /// <summary>The containers that stand in a row of the stack under yard crane k.</summary>
        public static int YardHeight(double seconds, int k, int row)
        {
            int slot; double u;
            bool extra = SlotAt(k, seconds, out slot, out u) && Done(slot, u, row + 1, 0.8) && !Done(slot, u, Slots - 2 - row, 0.22);
            return baseHeight[row] + (extra ? 1 : 0);
        }

        public static int YardColour(double seconds, int k, int row, int tier)
        {
            if (tier < baseHeight[row]) return City.Hash(k * 11 + row, tier, 4177) % Colours;
            return ShipColour(seconds, 2 * k, ShipTiers * ShipRows - 1 - row);
        }

        /// <summary>How far down the boom of the great cranes is: 0 raised, 1 over the ship.</summary>
        public static double BoomDown(double seconds)
        {
            long n = PortShow.Current(seconds);
            if (PortShow.KindOf(n) != PortShow.Container) return 0;
            double t = seconds - n * PortShow.Period;
            return Math.Min(Ease((t - 72) / 14.0), 1 - Ease((t - 381) / 16.0));
        }

        /// <summary>The great crane of lane k: moves 0 to 5 take containers off, moves 8 to 13 put them back.</summary>
        public static Hoist Crane(int k, double seconds)
        {
            Hoist h = new Hoist();
            h.I = LandI; h.Z = ShipTravel;
            int slot; double u;
            if (!SlotAt(k, seconds, out slot, out u)) return h;
            if (slot < Rows)
            {
                int n = slot, index = ShipTiers * ShipRows - 1 - n;
                double over = ShipRowI(index % ShipRows), z = ShipDeck + Tier * (index / ShipRows);
                h.Colour = ShipColour(seconds, 2 * k, index);
                if (u < 0.2) h.I = Go(LandI, over, u, 0, 0.2);
                else if (u < 0.35) { h.I = over; h.Z = Go(ShipTravel, z, u, 0.2, 0.35); }
                else if (u < 0.5) { h.I = over; h.Z = Go(z, ShipTravel, u, 0.35, 0.5); h.Loaded = true; }
                else if (u < 0.7) { h.I = Go(over, LandI, u, 0.5, 0.7); h.Loaded = true; }
                else if (u < 0.85) { h.Z = Go(ShipTravel, Deck, u, 0.7, 0.85); h.Loaded = true; }
                else h.Z = Go(Deck, ShipTravel, u, 0.85, 1);
            }
            else if (slot >= Slots - Rows)
            {
                int n = Slots - 1 - slot, index = ShipTiers * ShipRows - 1 - n;
                double over = ShipRowI(index % ShipRows), z = ShipDeck + Tier * (index / ShipRows);
                h.Colour = ShipColour(seconds, 2 * k, index);
                if (u < 0.15) h.Z = Go(ShipTravel, Deck, u, 0, 0.15);
                else if (u < 0.3) { h.Z = Go(Deck, ShipTravel, u, 0.15, 0.3); h.Loaded = true; }
                else if (u < 0.5) { h.I = Go(LandI, over, u, 0.3, 0.5); h.Loaded = true; }
                else if (u < 0.65) { h.I = over; h.Z = Go(ShipTravel, z, u, 0.5, 0.65); h.Loaded = true; }
                else if (u < 0.8) { h.I = over; h.Z = Go(z, ShipTravel, u, 0.65, 0.8); }
                else h.I = Go(over, LandI, u, 0.8, 1);
            }
            return h;
        }

        /// <summary>The automatic carrier of lane k, which shuttles between the great crane and the yard crane.</summary>
        public static Carrier Shuttle(int k, double seconds)
        {
            Carrier c = new Carrier();
            c.I = LandI;
            int slot; double u;
            if (!SlotAt(k, seconds, out slot, out u)) return c;
            int n = 0;
            if (slot <= Rows)
            {
                // taking containers to the yard: set down under the great crane at 0.85, driven across, lifted off at 0.35 of the next move
                if (slot >= 1 && u < 0.45)
                {
                    c.I = u < 0.25 ? Go(LandI, TransferI, u + 0.1, 0, 0.35) : TransferI;
                    c.Loaded = u < 0.35; n = slot - 1;
                }
                else if (slot >= 1 && u < 0.75) c.I = Go(TransferI, LandI, u, 0.45, 0.75);
                else if (slot < Rows)
                {
                    c.Loaded = u >= 0.85; n = slot;
                    if (u >= 0.9) c.I = Go(LandI, TransferI, u - 0.9, 0, 0.35);
                }
            }
            else
            {
                // bringing them back: filled by the yard crane at 0.45 of one move, emptied by the great crane at 0.15 of the next
                if (slot > Slots - Rows - 1 && u < 0.15) { c.Loaded = true; n = Slots - 1 - slot; }
                else if (slot < Slots - 1)
                {
                    n = Slots - 2 - slot;
                    if (u < 0.18) c.I = LandI;
                    else if (u < 0.38) c.I = Go(LandI, TransferI, u, 0.18, 0.38);
                    else if (u < 0.55) { c.I = TransferI; c.Loaded = u >= 0.45; }
                    else { c.I = Go(TransferI, LandI, u, 0.55, 0.9); c.Loaded = true; }
                }
            }
            if (c.Loaded) c.Colour = ShipColour(seconds, 2 * k, ShipTiers * ShipRows - 1 - n);
            return c;
        }

        /// <summary>The yard crane of lane k.</summary>
        public static Hoist YardCrane(int k, double seconds)
        {
            Hoist h = new Hoist();
            h.I = TransferI; h.Z = YardTravel;
            int slot; double u;
            if (!SlotAt(k, seconds, out slot, out u)) return h;
            if (slot >= 1 && slot <= Rows)
            {
                int n = slot - 1;
                double over = YardRowI(n), z = Tier * baseHeight[n];
                h.Colour = ShipColour(seconds, 2 * k, ShipTiers * ShipRows - 1 - n);
                if (u < 0.25) return h;
                if (u < 0.35) h.Z = Go(YardTravel, Deck, u, 0.25, 0.35);
                else if (u < 0.45) { h.Z = Go(Deck, YardTravel, u, 0.35, 0.45); h.Loaded = true; }
                else if (u < 0.65) { h.I = Go(TransferI, over, u, 0.45, 0.65); h.Loaded = true; }
                else if (u < 0.8) { h.I = over; h.Z = Go(YardTravel, z, u, 0.65, 0.8); h.Loaded = true; }
                else if (u < 0.9) { h.I = over; h.Z = Go(z, YardTravel, u, 0.8, 0.9); }
                else h.I = Go(over, TransferI, u, 0.9, 1);
            }
            else if (slot > Rows && slot < Slots - 1)
            {
                int n = Slots - 2 - slot;
                double over = YardRowI(n), z = Tier * baseHeight[n];
                h.Colour = ShipColour(seconds, 2 * k, ShipTiers * ShipRows - 1 - n);
                if (u < 0.15) h.I = Go(TransferI, over, u, 0, 0.15);
                else if (u < 0.22) { h.I = over; h.Z = Go(YardTravel, z, u, 0.15, 0.22); }
                else if (u < 0.28) { h.I = over; h.Z = Go(z, YardTravel, u, 0.22, 0.28); h.Loaded = true; }
                else if (u < 0.38) { h.I = Go(over, TransferI, u, 0.28, 0.38); h.Loaded = true; }
                else if (u < 0.45) { h.Z = Go(YardTravel, Deck, u, 0.38, 0.45); h.Loaded = true; }
                else if (u < 0.52) h.Z = Go(Deck, YardTravel, u, 0.45, 0.52);
            }
            return h;
        }

        // ---------- the straddle carrier: two containers and three places in a row, moved round and round ----------

        public const double StraddleI = 81.0, StraddleMove = 30;
        public const int StraddleLift = 24;
        public static readonly double[] StraddleSpot = { 46, 58, 70 };
        static readonly int[] from = { 1, 0, 2 }, to = { 2, 1, 0 };

        // Where the two stand before move `move`: after three moves they are back at the first two places but have changed places, after six all is as at first.
        static int[] StraddlePhase(double seconds, out int move, out double t)
        {
            double r = seconds % (6 * StraddleMove);
            if (r < 0) r += 6 * StraddleMove;
            int step = (int)(r / StraddleMove);
            if (step > 5) step = 5;
            t = r - step * StraddleMove;
            move = step % 3;
            int[] held = step < 3 ? new[] { 6, 1, -1 } : new[] { 1, 6, -1 };
            for (int k = 0; k < move; k++) { held[to[k]] = held[from[k]]; held[from[k]] = -1; }
            return held;
        }

        public static Lifter Straddle(double seconds)
        {
            int move; double t;
            int[] held = StraddlePhase(seconds, out move, out t);
            Lifter m = new Lifter();
            double start = StraddleSpot[to[(move + 2) % 3]], a = StraddleSpot[from[move]], b = StraddleSpot[to[move]];
            m.Z = StraddleLift;
            m.Colour = held[from[move]];
            if (t < 10) m.At = Go(start, a, t, 0, 10);
            else if (t < 13) { m.At = a; m.Z = Go(StraddleLift, 0, t, 10, 13); }
            else if (t < 16) { m.At = a; m.Z = Go(0, StraddleLift, t, 13, 16); m.Loaded = true; }
            else if (t < 26) { m.At = Go(a, b, t, 16, 26); m.Loaded = true; }
            else if (t < 28) { m.At = b; m.Z = Go(StraddleLift, 0, t, 26, 28); m.Loaded = true; }
            else { m.At = b; m.Z = Go(0, StraddleLift, t, 28, 30); }
            return m;
        }

        /// <summary>The colour of the container that stands on the ground at a place of the straddle carrier's row, or -1.</summary>
        public static int StraddleGround(double seconds, int spot)
        {
            int move; double t;
            int[] held = StraddlePhase(seconds, out move, out t);
            int moving = held[from[move]];
            if (t >= 13) held[from[move]] = -1;
            if (t >= 28) held[to[move]] = moving;
            return held[spot];
        }

        // ---------- the reach stacker: takes the top box off the end of a stack, carries it out, and later puts it back ----------

        public const double StackerJ = 74, StackerReach = 1.9, StackerLong = 2.4, StackerCycle = 40;
        public const double StackerAtStack = 68.34, StackerAtGround = 72.8, StackerBack = 74.4;
        public const int StackerColour = 4;

        public static Lifter Stacker(double seconds)
        {
            double t = seconds % StackerCycle;
            if (t < 0) t += StackerCycle;
            Lifter m = new Lifter();
            m.At = StackerBack; m.Colour = StackerColour;
            double p = StackerAtStack, g = StackerAtGround, b = StackerBack;
            if (t < 20)
            {
                m.Z = 22;
                if (t < 3) m.At = Go(b, p, t, 0, 3);
                else if (t < 4.5) { m.At = p; m.Z = Go(22, Tier, t, 3, 4.5); }
                else if (t < 6) { m.At = p; m.Z = Go(Tier, 22, t, 4.5, 6); m.Loaded = true; }
                else if (t < 9) { m.At = Go(p, b, t, 6, 9); m.Loaded = true; }
                else if (t < 10.5) { m.Z = Go(22, 4, t, 9, 10.5); m.Loaded = true; }
                else if (t < 13) { m.At = Go(b, g, t, 10.5, 13); m.Z = 4; m.Loaded = true; }
                else if (t < 14.5) { m.At = g; m.Z = Go(4, 0, t, 13, 14.5); m.Loaded = true; }
                else if (t < 16) { m.At = g; m.Z = Go(0, 4, t, 14.5, 16); }
                else if (t < 18) { m.At = Go(g, b, t, 16, 18); m.Z = 4; }
                else m.Z = 4;
            }
            else
            {
                double s = t - 20;
                m.Z = 4;
                if (s < 2) m.At = Go(b, g, s, 0, 2);
                else if (s < 3.5) { m.At = g; m.Z = Go(4, 0, s, 2, 3.5); }
                else if (s < 5) { m.At = g; m.Z = Go(0, 4, s, 3.5, 5); m.Loaded = true; }
                else if (s < 8) { m.At = Go(g, b, s, 5, 8); m.Loaded = true; }
                else if (s < 11) { m.Z = Go(4, 22, s, 8, 11); m.Loaded = true; }
                else if (s < 14) { m.At = Go(b, p, s, 11, 14); m.Z = 22; m.Loaded = true; }
                else if (s < 15.5) { m.At = p; m.Z = Go(22, Tier, s, 14, 15.5); m.Loaded = true; }
                else if (s < 17) { m.At = p; m.Z = Go(Tier, 22, s, 15.5, 17); }
                else if (s < 19) { m.At = Go(p, b, s, 17, 19); m.Z = 22; }
                else m.Z = 22;
            }
            return m;
        }

        /// <summary>Whether the reach stacker's box stands on its stack (else it may stand on the ground before it, see <see cref="StackerOnGround"/>).</summary>
        public static bool StackerOnStack(double seconds)
        {
            double t = seconds % StackerCycle;
            if (t < 0) t += StackerCycle;
            return t < 4.5 || t >= 35.5;
        }

        public static bool StackerOnGround(double seconds)
        {
            double t = seconds % StackerCycle;
            if (t < 0) t += StackerCycle;
            return t >= 14.5 && t < 23.5;
        }

        // ---------- the stacks that wait ----------

        /// <summary>How many containers stand in a row of a waiting stack.</summary>
        public static int StackHeight(int seed, int row) { return 1 + City.Hash(seed, row, 613) % 3; }
        public static int StackColour(int seed, int row, int tier) { return City.Hash(seed * 7 + row, tier, 1493) % Colours; }
    }
}
