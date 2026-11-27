// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>The ball: held by a player, or flying on an arc from one place to another (heights in pixels).</summary>
    sealed class GymBall
    {
        public double I = 10, J = 7.6, Z = 3;
        public RoomPerson Holder;
        public bool Flying;
        public double FromI, FromJ, FromZ, ToI, ToJ, ToZ, Arc, Long, Gone;
    }

    // The ball and the two games: basketball with dribbling, passes, shots at the rings and rebounds; volleyball with serves, three touches, spikes and the rotation.
    sealed partial class GymLife
    {
        public readonly GymBall ball = new GymBall();
        /// <summary>The side that has the ball (basketball) or serves (volleyball).</summary>
        public int Side;
        double think;
        Action landed;                                       // what happens when the flying ball arrives
        int touches;
        readonly int[] turn = new int[2];                    // how far each side has rotated (volleyball)
        RoomPerson jumper;
        double jumpLeft;

        void Throw(double i, double j, double z, double arc, double seconds, Action then)
        {
            GymBall b = ball;
            b.Holder = null; b.Flying = true; b.FromI = b.I; b.FromJ = b.J; b.FromZ = b.Z; b.ToI = i; b.ToJ = j; b.ToZ = z; b.Arc = arc; b.Long = Math.Max(0.15, seconds); b.Gone = 0;
            landed = then;
        }

        void Jump(RoomPerson p) { jumper = p; jumpLeft = 0.55; }

        // the ball is nobody's and whatever was to happen when it arrived is dropped
        void StopBall()
        {
            ball.Holder = null; ball.Flying = false; landed = null;
            if (jumper != null) { jumper.Lift = 0; jumper = null; }
        }

        void Play(double dt)
        {
            if (jumper != null)
            {
                jumpLeft -= dt;
                jumper.Lift = jumpLeft <= 0 ? 0 : 7 * Math.Sin(Math.PI * (0.55 - jumpLeft) / 0.55);
                if (jumpLeft <= 0) jumper = null;
            }
            GymBall b = ball;
            if (b.Flying)
            {
                b.Gone += dt;
                double u = Math.Min(1, b.Gone / b.Long);
                b.I = b.FromI + (b.ToI - b.FromI) * u; b.J = b.FromJ + (b.ToJ - b.FromJ) * u;
                b.Z = Math.Max(2, b.FromZ + (b.ToZ - b.FromZ) * u + b.Arc * 4 * u * (1 - u));
                if (u < 1) return;
                b.Flying = false;
                Action then = landed; landed = null;
                if (then != null) then();
                return;
            }
            if (b.Holder != null)
            {
                RoomPerson h = b.Holder;
                double side = h.Face == Heading.East || h.Face == Heading.South ? 0.3 : -0.3;
                b.I = h.I + side; b.J = h.J + 0.05;
                // dribbled while playing basketball, held at the chest otherwise
                bool dribble = Now == Game.Basketball || Now == Game.Practice;
                b.Z = dribble ? 2 + 8 * Math.Abs(Math.Sin(Time * 8)) : 11 + h.Lift;
            }
            think -= dt;
            if (think > 0) return;
            if (Now == Game.Basketball) Basketball();
            else if (Now == Game.Volleyball) Serve();
            else if (Now == Game.Practice) Practise();
            else think = 0.5;
        }

        // ---------- basketball ----------

        /// <summary>How far from the ring a shot counts three (tiles).</summary>
        public const double ThreeLine = 3.7;

        // where the four of the attacking side stand, from the ring: out and across (tiles)
        static readonly double[][] Attack = { new[] { 1.4, -1.9 }, new[] { 1.5, 2.0 }, new[] { 3.6, -1.2 }, new[] { 4.9, 1.1 } };

        static double RingI(int side) { return side == 0 ? GymInterior.HoopEI : GymInterior.HoopWI; }
        static double Out(int side) { return side == 0 ? -1 : 1; }                       // from the ring into the court

        void StartBasketball()
        {
            for (int s = 0; s < 2; s++)
                for (int k = 0; k < team[s].Count; k++)
                    if (k >= OnCourtBasket) ToBench(team[s][k], s, k);
                    else RunTo(team[s][k], GymInterior.MidI + (s == 0 ? -1 : 1) * (1.0 + (k % 2) * 1.6), 5.4 + k * 1.45);
            Side = Rng.Next(2);
            ball.I = GymInterior.MidI; ball.J = GymInterior.MidJ; ball.Z = 3;
            RoomPerson first = team[Side][1];
            think = 3;
            Throw(GymInterior.MidI, GymInterior.MidJ, 3, 26, 2.2, delegate { Take(first); });
        }

        void Take(RoomPerson p)
        {
            ball.Holder = p; Side = p.Role;
            think = Between(0.7, 1.5);
            Arrange();
        }

        // everybody moves: the side with the ball to its places before the other ring, the other side between them and the ring
        void Arrange()
        {
            if (Now != Game.Basketball) return;
            double ring = RingI(Side), way = Out(Side);
            for (int k = 0; k < OnCourtBasket && k < team[Side].Count; k++)
            {
                double[] at = Attack[(k + (int)(Time / 7)) % Attack.Length];
                double i = ring + way * at[0] + Between(-0.4, 0.4), j = GymInterior.MidJ + at[1] + Between(-0.4, 0.4);
                RunTo(team[Side][k], i, j);
                RoomPerson guard = team[1 - Side][k];
                RunTo(guard, i + (ring - i) * 0.32 + Between(-0.25, 0.25), j + (GymInterior.MidJ - j) * 0.32 + Between(-0.25, 0.25));
            }
        }

        void Basketball()
        {
            RoomPerson h = ball.Holder;
            if (h == null) { if (!ball.Flying) Take(Nearest(Rng.Next(2), ball.I, ball.J, OnCourtBasket)); else think = 0.2; return; }
            double ring = RingI(h.Role), far = Math.Sqrt((h.I - ring) * (h.I - ring) + (h.J - GymInterior.MidJ) * (h.J - GymInterior.MidJ));
            h.Face = ring > h.I ? Heading.East : Heading.West;
            if (h.Way.Count > 0 && far > 5.6) { think = 0.3; return; }                          // brings the ball up
            double roll = Rng.NextDouble();
            if (far < 5.6 && roll < 0.45) { Shoot(h, far); return; }
            // a pass, now and then cut out by the other side
            RoomPerson to = team[h.Role][(team[h.Role].IndexOf(h) + 1 + Rng.Next(OnCourtBasket - 1)) % OnCourtBasket];
            if (Rng.NextDouble() < 0.12) to = Nearest(1 - h.Role, (h.I + to.I) / 2, (h.J + to.J) / 2, OnCourtBasket);
            RoomPerson target = to;
            ball.Z = 12;
            double ti = target.Way.Count > 0 ? target.Way[target.Way.Count - 1][0] : target.I, tj = target.Way.Count > 0 ? target.Way[target.Way.Count - 1][1] : target.J;
            double i2 = target.I + (ti - target.I) * 0.4, j2 = target.J + (tj - target.J) * 0.4;
            think = 1;
            Throw(i2, j2, 11, 6, 0.25 + Math.Abs(i2 - h.I) * 0.07, delegate
            {
                if (target.Role != Side) { Take(target); return; }
                ball.Holder = target; think = Between(0.5, 1.3);
                if (Rng.NextDouble() < 0.4) Arrange();
            });
        }

        void Shoot(RoomPerson h, double far)
        {
            double ring = RingI(h.Role);
            Jump(h);
            ball.Z = 20;
            double chance = far < 2.4 ? 0.74 : (far < ThreeLine ? 0.57 : 0.4);
            bool good = Rng.NextDouble() < chance;
            int worth = far > ThreeLine ? 3 : 2, side = h.Role;
            think = 4;
            double ti = good ? ring : ring + Between(-0.45, 0.45), tj = good ? GymInterior.MidJ : GymInterior.MidJ + (Rng.Next(2) == 0 ? -0.42 : 0.42);
            Throw(ti, tj, GymInterior.RimHigh + (good ? 1 : 3), 22 + far * 2, 0.55 + far * 0.08, delegate
            {
                if (good)
                {
                    Score[side] += worth; Points += worth; Baskets++;
                    CheerUntil = Time + 1.8; Whistle();
                    // down through the net; the other side brings it in from under the ring
                    Throw(ring, GymInterior.MidJ, 3, 0, 0.35, delegate
                    {
                        Side = 1 - side;
                        RoomPerson inbound = Nearest(1 - side, ring, GymInterior.MidJ, OnCourtBasket);
                        RunTo(inbound, ring + Out(side) * 0.3, GymInterior.MidJ + 0.7);
                        Throw(ring + Out(side) * 0.3, GymInterior.MidJ + 0.7, 3, 6, 0.8, delegate { Take(inbound); });
                    });
                    return;
                }
                // off the ring: whoever is nearest where it falls takes it, the defence more often
                double fi = ring + Out(side) * Between(0.4, 2.4), fj = GymInterior.MidJ + Between(-2.2, 2.2);
                RoomPerson catcher = Nearest(Rng.NextDouble() < 0.68 ? 1 - side : side, fi, fj, OnCourtBasket);
                RunTo(catcher, fi, fj);
                Throw(fi, fj, 8, 18, 0.8, delegate { Take(catcher); });
            });
        }

        RoomPerson Nearest(int side, double i, double j, int among)
        {
            RoomPerson best = team[side][0]; double bd = double.MaxValue;
            for (int k = 0; k < among && k < team[side].Count; k++)
            {
                RoomPerson p = team[side][k];
                double d = (p.I - i) * (p.I - i) + (p.J - j) * (p.J - j);
                if (d < bd) { bd = d; best = p; }
            }
            return best;
        }

        // after hours: one shoots, fetches, shoots again; the other waits and takes a turn
        void Practise()
        {
            RoomPerson h = ball.Holder;
            if (h == null) { think = 0.3; return; }
            double ring = GymInterior.HoopEI, far = Math.Sqrt((h.I - ring) * (h.I - ring) + (h.J - GymInterior.MidJ) * (h.J - GymInterior.MidJ));
            if (h.Way.Count > 0) { think = 0.3; return; }
            h.Face = Heading.East;
            Jump(h); ball.Z = 20;
            bool good = Rng.NextDouble() < 0.5;
            think = 9;
            Throw(good ? ring : ring - 0.35, GymInterior.MidJ + (good ? 0 : 0.35), GymInterior.RimHigh + 1, 22 + far * 2, 0.6 + far * 0.08, delegate
            {
                if (good) Baskets++;
                double fi = ring - Between(0.3, 1.8), fj = GymInterior.MidJ + Between(-1.8, 1.8);
                RoomPerson next = team[Rng.Next(2)][0];
                RunTo(next, fi, fj);
                Throw(fi, fj, 6, good ? 2 : 14, 0.9, delegate
                {
                    ball.Holder = next;
                    RunTo(next, ring - Between(1.4, 4.4), GymInterior.MidJ + Between(-2.6, 2.6));
                    think = Between(2.0, 3.5);
                });
            });
        }

        // ---------- volleyball ----------

        // the six places of a side, in the order of the rotation: back right (the server), front right, front middle, front left, back left, back middle
        static readonly double[][] Place = { new[] { 4.8, 2.5 }, new[] { 1.5, 2.5 }, new[] { 1.5, 0 }, new[] { 1.5, -2.5 }, new[] { 4.8, -2.5 }, new[] { 4.8, 0 } };

        static double Half(int side) { return side == 0 ? -1 : 1; }                       // side 0 plays west of the net

        double[] PlaceOf(int side, int place)
        {
            return new[] { GymInterior.MidI + Half(side) * Place[place][0], GymInterior.MidJ + Half(side) * -Place[place][1] };
        }

        /// <summary>The player of a side who stands in a place of the rotation now.</summary>
        public RoomPerson InPlace(int side, int place) { return team[side][(place + turn[side]) % TeamSize]; }

        void BackToPlaces()
        {
            for (int s = 0; s < 2; s++)
                for (int place = 0; place < TeamSize; place++)
                {
                    double[] at = PlaceOf(s, place);
                    RunTo(InPlace(s, place), at[0], at[1]);
                }
        }

        void StartVolleyball()
        {
            turn[0] = turn[1] = 0;
            Side = Rng.Next(2);
            ball.Holder = null; ball.Flying = false; ball.I = GymInterior.MidI + Half(Side) * 5; ball.J = GymInterior.MidJ; ball.Z = 3;
            BackToPlaces();
            think = 4;
        }

        // the server steps behind the end line with the ball and sends it over
        void Serve()
        {
            if (ball.Flying) { think = 0.2; return; }
            RoomPerson server = InPlace(Side, 0);
            double line = GymInterior.MidI + Half(Side) * 6.5, lj = GymInterior.MidJ + Half(Side) * -2.5;
            if (ball.Holder != server)
            {
                BackToPlaces();
                RunTo(server, line, lj);
                ball.Holder = server; think = 2.4;
                return;
            }
            if (server.Way.Count > 0) { think = 0.2; return; }
            server.Face = Side == 0 ? Heading.East : Heading.West;
            Jump(server); ball.Z = 22;
            touches = 0;
            think = 30;
            Over(Side, 0.07, 1.35, 30);
        }

        // a ball hit over the net by a side: it comes down somewhere on the other half (or into the net, or out)
        void Over(int from, double miss, double seconds, double arc)
        {
            int to = 1 - from;
            if (Rng.NextDouble() < miss)
            {
                bool net = Rng.NextDouble() < 0.5;
                double i = net ? GymInterior.MidI + Half(from) * 0.15 : GymInterior.MidI + Half(to) * 7.3, j = GymInterior.MidJ + Between(-3, 3);
                Throw(i, j, 3, net ? 4 : arc, seconds * 0.8, delegate { Point(to); });
                return;
            }
            double ti = GymInterior.MidI + Half(to) * Between(1.0, 6.0), tj = GymInterior.MidJ + Between(-3.2, 3.2);
            RoomPerson receiver = Nearest(to, ti, tj, TeamSize);
            RunTo(receiver, ti, tj);
            Throw(ti, tj, 8, arc, seconds, delegate
            {
                // could it be played? A hard hit is harder to take
                bool taken = Rng.NextDouble() < (seconds < 1 ? 0.66 : 0.88);
                if (!taken) { Throw(ti + Half(to) * 0.4, tj, 2, 4, 0.35, delegate { Point(from); }); return; }
                // first touch: up to the one in the middle at the net
                RoomPerson setter = InPlace(to, 2);
                if (setter == receiver) setter = InPlace(to, 1);
                double[] sat = PlaceOf(to, 2);
                RunTo(setter, sat[0], sat[1]);
                RoomPerson set = setter;
                touches = 1;
                Throw(sat[0], sat[1], 20, 20, 0.9, delegate
                {
                    // second touch: set high for an attacker at the net
                    int place = Rng.Next(2) == 0 ? 1 : 3;
                    RoomPerson hitter = InPlace(to, place);
                    if (hitter == set) hitter = InPlace(to, 4 - place);
                    double[] hat = PlaceOf(to, place);
                    double hi = GymInterior.MidI + Half(to) * 0.7;
                    RunTo(hitter, hi, hat[1]);
                    RoomPerson attacker = hitter;
                    touches = 2;
                    Throw(hi, hat[1], 27, 18, 0.85, delegate
                    {
                        // third touch: the spike
                        touches = 3;
                        attacker.Face = to == 0 ? Heading.East : Heading.West;
                        Jump(attacker);
                        Over(to, 0.1, 0.65, 6);
                    });
                });
            });
        }

        /// <summary>How often the ball has been played on the side that has it.</summary>
        public int Touches { get { return touches; } }

        void Point(int winner)
        {
            Score[winner]++; Points++;
            Whistle(); CheerUntil = Time + 1.8;
            // the side that wins a serve it received moves round one place and serves
            if (winner != Side) { turn[winner] = (turn[winner] + 1) % TeamSize; Side = winner; }
            ball.Holder = null;
            think = 2.0;
        }
    }
}
