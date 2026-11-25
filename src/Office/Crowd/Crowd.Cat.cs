// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Linq;

namespace ClaudeTogether
{
    enum CatMode { Sleep, Stretch, Sit, Groom, Walk, Eat, Drink, Litter, Hop, Ride, Chase }

    /// <summary>
    /// The office cat. It mostly sleeps in its bed in the corner of the office, now and then wakes, stretches, eats, drinks, uses the litter
    /// box in the hall, sits and washes itself or wanders about. It has needs (hunger, thirst, the litter box) and the bowls and the box
    /// have levels that the cleaner keeps up. When the robot comes close it may ride on it or run after it. (X, Y) are in tiles.
    /// </summary>
    sealed class Cat
    {
        public double X, Y;
        public Facing Face = Facing.Down;
        public CatMode Mode = CatMode.Sleep;
        public double Timer;
        public List<double[]> Way;
        public int WayIndex;
        public CatMode Then;                  // what to do when the walk is over
        public bool OnBed = true;
        public double Hunger = 0.3, Thirst = 0.3, Bladder = 0.2;
        public double Food = 1, Water = 1, Dirt = 0;      // food and water in the bowls (1 full), and how dirty the litter box is (1 very)
        public double Sulk;                   // seconds during which an empty food bowl is not tried again
        public double Cool = 20;              // seconds before the robot is looked at again
        public double Replan, Left;           // a chase: seconds to the next look at the robot, seconds left of the ride or chase
        public double HopFromX, HopFromY, HopLeft;
        public double Seen;                   // seconds since the mode began (for the pictures)
    }

    sealed partial class Crowd
    {
        public Cat Pet;
        Random cRng;

        public const double CatSpeed = 1.25, CatRun = 2.2;
        // the places of the cat: where it stands to eat, to drink and in front of the litter box, the bed, the inside of the box
        public static readonly double[] CatFoodAt = { 13.5, 14.95 }, CatWaterAt = { 14.5, 14.95 }, CatBedAt = { 16.0, 15.55 }, CatBedFront = { 15.5, 14.7 };
        public static readonly double[] CatBoxIn = { 28.5, 8.55 }, CatBoxFront = { 28.5, 7.6 };

        double CBetween(double a, double b) { return a + cRng.NextDouble() * (b - a); }

        void EnsureCat()
        {
            if (Pet != null || layout == null) return;
            if (!layout.Props.Any(p => p.Kind == PropKind.CatBed)) return;
            cRng = new Random(rngSeedForStaff + 99);
            Cat c = new Cat();
            c.X = CatBedAt[0]; c.Y = CatBedAt[1];
            c.Timer = CBetween(40, 120);
            Pet = c;
        }

        /// <summary>True when the cat is within a distance (in tiles) of a point: it opens the doors it comes to.</summary>
        public bool PetNear(double x, double y, double reach)
        {
            if (Pet == null) return false;
            double dx = Pet.X - x, dy = Pet.Y - y;
            return dx * dx + dy * dy < reach * reach;
        }

        bool CatCareDue() { return Pet != null && (Pet.Food < 0.3 || Pet.Water < 0.3 || Pet.Dirt > 0.7); }

        void SetMode(Cat c, CatMode m, double timer)
        {
            c.Mode = m; c.Timer = timer; c.Seen = 0;
        }

        void StepCat(double seconds)
        {
            Cat c = Pet;
            c.Hunger = Math.Min(1.0, c.Hunger + seconds / 1200.0);
            c.Thirst = Math.Min(1.0, c.Thirst + seconds / 700.0);
            c.Bladder = Math.Min(1.0, c.Bladder + seconds / 1500.0);
            if (c.Sulk > 0) c.Sulk -= seconds;
            if (c.Cool > 0) c.Cool -= seconds;
            c.Seen += seconds;

            if (c.Cool <= 0 && Bot != null && (c.Mode == CatMode.Sleep || c.Mode == CatMode.Sit || c.Mode == CatMode.Groom))
            {
                double dx = Bot.X - c.X, dy = Bot.Y - c.Y;
                if (dx * dx + dy * dy < 2.3 * 2.3) CatMeetsRobot(cRng.NextDouble());
            }

            switch (c.Mode)
            {
                case CatMode.Sleep:
                    c.Timer -= seconds;
                    if (c.Timer <= 0) SetMode(c, CatMode.Stretch, 1.8);
                    break;
                case CatMode.Stretch:
                    c.Timer -= seconds;
                    if (c.Timer <= 0) CatDecide(c);
                    break;
                case CatMode.Sit:
                case CatMode.Groom:
                    c.Timer -= seconds;
                    if (c.Timer <= 0) CatDecide(c);
                    break;
                case CatMode.Walk:
                    if (CatWalk(c, seconds, CatSpeed)) CatArrived(c);
                    break;
                case CatMode.Eat:
                case CatMode.Drink:
                case CatMode.Litter:
                    c.Timer -= seconds;
                    if (c.Timer <= 0) CatFinishedUsing(c);
                    break;
                case CatMode.Hop:
                    c.HopLeft -= seconds;
                    double t = 1.0 - Math.Max(0.0, c.HopLeft) / 0.45;
                    c.X = c.HopFromX + (CatBedAt[0] - c.HopFromX) * t;
                    c.Y = c.HopFromY + (CatBedAt[1] - c.HopFromY) * t;
                    if (c.HopLeft <= 0)
                    {
                        c.X = CatBedAt[0]; c.Y = CatBedAt[1]; c.OnBed = true;
                        SetMode(c, CatMode.Sleep, CBetween(100, 300));
                    }
                    break;
                case CatMode.Ride: StepRide(c, seconds); break;
                case CatMode.Chase: StepChase(c, seconds); break;
            }
        }

        // ---------- what to do next ----------

        void CatLeaveBed(Cat c)
        {
            if (!c.OnBed) return;
            c.OnBed = false;
            c.X = CatBedFront[0]; c.Y = CatBedFront[1];
        }

        void CatDecide(Cat c)
        {
            CatLeaveBed(c);
            if (c.Bladder > 0.8 && c.Dirt < 0.98) { CatGo(c, CatBoxFront[0], CatBoxFront[1], CatMode.Litter); return; }
            if (c.Hunger > 0.6 && c.Sulk <= 0) { CatGo(c, CatFoodAt[0], CatFoodAt[1], CatMode.Eat); return; }
            if (c.Thirst > 0.6) { CatGo(c, CatWaterAt[0], CatWaterAt[1], CatMode.Drink); return; }
            double r = cRng.NextDouble();
            if (r < 0.55) { CatGo(c, CatBedFront[0], CatBedFront[1], CatMode.Hop); return; }
            if (r < 0.85)
            {
                Spot t = RandomFloorTile(cRng);
                if (t != null && CatGo(c, t.Tx + 0.5, t.Ty + 0.6, cRng.NextDouble() < 0.5 ? CatMode.Groom : CatMode.Sit)) return;
            }
            SetMode(c, cRng.NextDouble() < 0.5 ? CatMode.Groom : CatMode.Sit, CBetween(6, 16));
        }

        /// <summary>Sends the cat walking to a place; false (and it sits down) when there is no way.</summary>
        bool CatGo(Cat c, double x, double y, CatMode then)
        {
            c.Way = null;
            int sx = (int)Math.Floor(c.X), sy = (int)Math.Floor(c.Y), tx = (int)Math.Floor(x), ty = (int)Math.Floor(y);
            List<double[]> way = new List<double[]>();
            if (sx != tx || sy != ty)
            {
                List<int[]> tiles = layout.Path(sx, sy, tx, ty);
                if (tiles == null || tiles.Count == 0) { SetMode(c, CatMode.Sit, CBetween(4, 8)); return false; }
                foreach (int[] t in tiles) way.Add(new[] { t[0] + 0.5, t[1] + 0.5 });
            }
            way.Add(new[] { x, y });
            c.Way = way; c.WayIndex = 0; c.Then = then;
            SetMode(c, CatMode.Walk, 0);
            return true;
        }

        /// <summary>Moves along the way; true when it has come to the end.</summary>
        bool CatWalk(Cat c, double seconds, double speed)
        {
            if (c.Way == null) return true;
            double left = speed * seconds;
            while (left > 0 && c.Way != null)
            {
                double[] to = c.Way[c.WayIndex];
                double dx = to[0] - c.X, dy = to[1] - c.Y, d = Math.Sqrt(dx * dx + dy * dy);
                if (d > 0.001)
                {
                    if (Math.Abs(dx) > Math.Abs(dy)) c.Face = dx > 0 ? Facing.Right : Facing.Left; else c.Face = dy > 0 ? Facing.Down : Facing.Up;
                }
                double move = Math.Min(left, d);
                if (d > 0.001) { c.X += dx / d * move; c.Y += dy / d * move; }
                left -= move;
                if (move < d) break;
                c.WayIndex++;
                if (c.WayIndex >= c.Way.Count) { c.Way = null; return true; }
            }
            return false;
        }

        void CatArrived(Cat c)
        {
            switch (c.Then)
            {
                case CatMode.Eat:
                    c.Face = Facing.Down;
                    if (c.Food < 0.02) { c.Sulk = 60; SetMode(c, CatMode.Sit, 10); }      // an empty bowl: it waits a little, and tries later
                    else SetMode(c, CatMode.Eat, 7);
                    break;
                case CatMode.Drink:
                    c.Face = Facing.Down;
                    if (c.Water < 0.02) { c.Thirst = 0.5; SetMode(c, CatMode.Sit, 10); }
                    else SetMode(c, CatMode.Drink, 6);
                    break;
                case CatMode.Litter:
                    c.X = CatBoxIn[0]; c.Y = CatBoxIn[1]; c.Face = Facing.Up;
                    SetMode(c, CatMode.Litter, 8);
                    break;
                case CatMode.Hop:
                    c.HopFromX = c.X; c.HopFromY = c.Y; c.HopLeft = 0.45;
                    c.Face = Facing.Right;
                    SetMode(c, CatMode.Hop, 0);
                    break;
                default:
                    SetMode(c, c.Then == CatMode.Groom ? CatMode.Groom : CatMode.Sit, CBetween(8, 22));
                    break;
            }
        }

        void CatFinishedUsing(Cat c)
        {
            if (c.Mode == CatMode.Eat) { c.Hunger = 0; c.Food = Math.Max(0, c.Food - 0.2); }
            else if (c.Mode == CatMode.Drink) { c.Thirst = 0; c.Water = Math.Max(0, c.Water - 0.2); }
            else if (c.Mode == CatMode.Litter)
            {
                c.Bladder = 0; c.Dirt = Math.Min(1.0, c.Dirt + 0.25);
                c.X = CatBoxFront[0]; c.Y = CatBoxFront[1]; c.Face = Facing.Down;     // out of the box again
            }
            CatDecide(c);
        }

        // ---------- the cleaner looks after the cat ----------

        // phase 0: choose; 1: at the bowls, filling them; 2: at the litter box, cleaning it
        void StepCatCareTask(Npc n, double seconds)
        {
            Cat c = Pet;
            if (c == null) { GoRest(n); return; }
            if (cleanPhase == 0)
            {
                if (c.Food < 0.3 || c.Water < 0.3)
                {
                    if (!GoTo(n, Dyn(0, 14, 14, 14.5, 14.5, Facing.Down, Pose.Stand))) { GoRest(n); return; }
                    cleanPhase = 1; cleanTimer = 2.6;
                }
                else if (c.Dirt > 0.7)
                {
                    if (!GoTo(n, Dyn(0, 28, 7, 28.5, 7.45, Facing.Down, Pose.Stand))) { GoRest(n); return; }
                    cleanPhase = 2; cleanTimer = 3.4;
                }
                else GoRest(n);
                return;
            }
            n.Picking = true;
            cleanTimer -= seconds;
            if (cleanTimer > 0) return;
            if (cleanPhase == 1) { c.Food = 1; c.Water = 1; cleanPhase = 0; return; }
            c.Dirt = 0;
            CleanerBag += 2;                                      // the used litter goes into the bag
            GoRest(n);
        }

        // ---------- the cat and the robot ----------

        /// <summary>
        /// The cat has seen the robot while it was quiet: a quarter of the time it jumps on the robot, a quarter of the time it runs after
        /// it, otherwise nothing happens. The roll (0 to 1) is a parameter so that tests can pick.
        /// </summary>
        public void CatMeetsRobot(double roll)
        {
            Cat c = Pet;
            if (c == null || Bot == null) return;
            c.Cool = 75;
            if (roll < 0.25)
            {
                c.HopFromX = c.OnBed ? CatBedAt[0] : c.X; c.HopFromY = c.OnBed ? CatBedAt[1] : c.Y;
                c.OnBed = false;
                c.HopLeft = 0.45;
                c.Left = CBetween(9, 16);
                c.Way = null;
                SetMode(c, CatMode.Ride, 0);
            }
            else if (roll < 0.5)
            {
                CatLeaveBed(c);
                c.Left = CBetween(7, 11);
                c.Replan = 0;
                c.Way = null;
                SetMode(c, CatMode.Chase, 0);
            }
        }

        void StepRide(Cat c, double seconds)
        {
            if (Bot == null) { SetMode(c, CatMode.Sit, 3); return; }
            if (c.HopLeft > 0)
            {
                c.HopLeft -= seconds;
                double t = 1.0 - Math.Max(0.0, c.HopLeft) / 0.45;
                c.X = c.HopFromX + (Bot.X - c.HopFromX) * t;
                c.Y = c.HopFromY + (Bot.Y - c.HopFromY) * t;
            }
            else { c.X = Bot.X; c.Y = Bot.Y; c.Face = Bot.Face; }
            c.Left -= seconds;
            if (c.Left > 0) return;
            // jumps off where the robot is now, at the nearest free tile
            int tx = (int)Math.Floor(Bot.X), ty = (int)Math.Floor(Bot.Y);
            if (!layout.Walkable(tx, ty)) { c.X = CatBedFront[0]; c.Y = CatBedFront[1]; }
            else { c.X = Bot.X + 0.35; c.Y = Bot.Y + 0.2; if (!layout.Walkable((int)Math.Floor(c.X), (int)Math.Floor(c.Y))) { c.X = Bot.X; c.Y = Bot.Y; } }
            c.Cool = 90;
            SetMode(c, CatMode.Sit, CBetween(4, 8));
        }

        void StepChase(Cat c, double seconds)
        {
            if (Bot == null) { SetMode(c, CatMode.Sit, 3); return; }
            c.Left -= seconds;
            double dx = Bot.X - c.X, dy = Bot.Y - c.Y;
            bool near = dx * dx + dy * dy < 0.6 * 0.6;
            if (c.Left <= 0 || (near && c.Left < 5))
            {
                c.Way = null; c.Cool = 90;
                SetMode(c, near ? CatMode.Groom : CatMode.Sit, CBetween(4, 9));
                return;
            }
            c.Replan -= seconds;
            if (c.Way == null || c.Replan <= 0)
            {
                c.Replan = 0.8;
                int sx = (int)Math.Floor(c.X), sy = (int)Math.Floor(c.Y), tx = (int)Math.Floor(Bot.X), ty = (int)Math.Floor(Bot.Y);
                List<int[]> tiles = sx == tx && sy == ty ? new List<int[]>() : layout.Path(sx, sy, tx, ty);
                if (tiles == null) { c.Way = null; c.Cool = 90; SetMode(c, CatMode.Sit, 4); return; }
                List<double[]> way = new List<double[]>();
                foreach (int[] t in tiles) way.Add(new[] { t[0] + 0.5, t[1] + 0.5 });
                way.Add(new[] { Bot.X, Bot.Y });
                c.Way = way; c.WayIndex = 0;
            }
            CatWalk(c, seconds, CatRun);
        }
    }
}
