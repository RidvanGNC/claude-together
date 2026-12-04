// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>What is played in the hall now.</summary>
    enum Game { Practice, Basketball, Break, Volleyball }

    /// <summary>
    /// A day in the sports hall. While the school is open two sides play basketball, rest, put up the net and play volleyball, rest, and so on; the teacher referees and
    /// whistles, the scorer keeps the board, pupils come to watch from the seats and cheer. Outside those hours a couple of players practise at a hoop. The ball and the
    /// games are in GymLife.Games.cs.
    /// </summary>
    sealed partial class GymLife : InteriorLife
    {
        public const int TeamA = 0, TeamB = 1, Referee = 2, Scorer = 3, Spectator = 4;
        public const int TeamSize = 6, OnCourtBasket = 4, MaxSpectators = 30;
        public const double GameLong = 240, BreakLong = 45;

        public Game Now = Game.Practice;
        /// <summary>The game that follows the break.</summary>
        public Game Next = Game.Basketball;
        /// <summary>Seconds left of the game or the break.</summary>
        public double Left;
        public readonly int[] Score = new int[2];
        /// <summary>Counted for the tests: points scored, games played, whistles, balls that went through a ring.</summary>
        public int Points, Games, Whistles, Baskets;
        /// <summary>True while the volleyball net hangs between its posts.</summary>
        public bool NetUp { get { return Now == Game.Volleyball || (Now == Game.Break && Next == Game.Volleyball && Left < BreakLong - 15) || (Now == Game.Break && Next == Game.Basketball && Left > BreakLong - 15); } }

        readonly List<RoomPerson>[] team = { new List<RoomPerson>(), new List<RoomPerson>() };
        RoomPerson referee, scorer;
        double arrival = 1;
        bool opened;
        public double CheerUntil = -1, WhistleUntil = -1;

        public GymLife(int seed) : base(GymInterior.Make(), seed) { }

        /// <summary>True while games are played (school hours and the evening).</summary>
        public static bool Open(double hour) { return hour >= 8.0 && hour < 21.0; }

        protected override double SpeedOf(RoomPerson p) { return p.Role == TeamA || p.Role == TeamB ? (p.State == "play" ? 2.4 : 1.3) : (p.Role == Referee ? 1.4 : Speed); }

        protected override string[] GuestPlaces { get { return new[] { "seat" }; } }

        protected override void Think(double dt, double hour)
        {
            bool open = Open(hour);
            if (!opened || open != (Now != Game.Practice)) { if (open) OpenUp(); else Close(); opened = true; }
            if (Now != Game.Practice)
            {
                Left -= dt;
                if (Left <= 0) NextPart();
                arrival -= dt;
                if (arrival <= 0)
                {
                    arrival = Between(1.5, 5);
                    if (People.FindAll(delegate(RoomPerson p) { return p.Role == Spectator && !p.Leaving; }).Count < MaxSpectators) Watch();
                }
            }
            Play(dt);
            Referees();
            foreach (RoomPerson p in People)
            {
                // arms up for a moment after a point
                if (p.Role == Spectator) p.Posture = p.Arrived && Time < CheerUntil && (p.Id + (int)(Time * 3)) % 3 != 0 ? 1 : 0;
                else if (p.Role == Referee) p.Posture = Time < WhistleUntil ? 2 : 0;
                else if ((p.Role == TeamA || p.Role == TeamB) && p.State == "bench") p.Posture = 0;
            }
        }

        // ---------- opening and closing ----------

        void Clear()
        {
            foreach (RoomPerson p in People.FindAll(delegate(RoomPerson q) { return true; })) Remove(p);
            team[0].Clear(); team[1].Clear(); referee = null; scorer = null; StopBall();
        }

        // the sides on their benches, the teacher at the line, the scorer at the table, some already watching
        void OpenUp()
        {
            Clear();
            for (int side = 0; side < 2; side++)
            {
                List<RoomSpot> bench = Room.SpotsOf(side == 0 ? "benchA" : "benchB");
                for (int k = 0; k < TeamSize; k++)
                {
                    RoomPerson p = Staff(side == 0 ? TeamA : TeamB, 3000 + side * 911 + k * 173, bench[k]);
                    p.State = "bench"; p.Items = k; team[side].Add(p);
                }
            }
            referee = Staff(Referee, 7411, Room.SpotsOf("referee")[0]);
            scorer = Staff(Scorer, 5119, Room.SpotsOf("scorer")[0]);
            for (int n = 0; n < 12; n++) { RoomSpot s = FreeSpot("seat"); if (s == null) break; RoomPerson w = Staff(Spectator, 100 + Rng.Next(1 << 20), s); w.State = "watch"; w.Lift = Height(s); w.Wait = Between(30, 200); }
            Now = Game.Break; Next = Game.Basketball; Left = 6;
        }

        // after hours: two who practise at the east hoop
        void Close()
        {
            Clear();
            Now = Game.Practice; Left = 0; Score[0] = Score[1] = 0;
            for (int k = 0; k < 2; k++)
            {
                RoomPerson p = Come(k == 0 ? TeamA : TeamB, 8100 + k * 317);
                p.I = 12.5 + k * 1.6; p.J = 6.2 + k * 2.6; p.Alpha = 1; p.State = "play"; team[k].Add(p);
            }
            ball.Holder = team[0][0]; think = 1.5;
        }

        // the game or the break is over
        void NextPart()
        {
            if (Now == Game.Break)
            {
                Now = Next; Left = GameLong; Score[0] = Score[1] = 0; Games++;
                Whistle();
                if (Now == Game.Basketball) StartBasketball(); else StartVolleyball();
                return;
            }
            Next = Now == Game.Basketball ? Game.Volleyball : Game.Basketball;
            Now = Game.Break; Left = BreakLong;
            Whistle(); CheerUntil = Time + 3;
            StopBall(); ball.I = GymInterior.MidI; ball.J = 11.6; ball.Z = 3;
            for (int side = 0; side < 2; side++)
                for (int k = 0; k < team[side].Count; k++) ToBench(team[side][k], side, k);
        }

        void ToBench(RoomPerson p, int side, int k)
        {
            RoomSpot s = Room.SpotsOf(side == 0 ? "benchA" : "benchB")[k];
            if (p.Spot == s) return;
            List<double[]> way = new List<double[]>();
            way.Add(new[] { s.FromI, Math.Min(s.FromJ, 11.9) });
            way.Add(new[] { s.FromI, s.FromJ });
            p.Lift = 0; p.Sitting = false;
            Claim(p, s, way);
            p.State = "bench";
        }

        /// <summary>Sends a player running to a place on the floor of the game.</summary>
        void RunTo(RoomPerson p, double i, double j)
        {
            if (p.Spot != null) Release(p);
            p.State = "play"; p.Sitting = false;
            p.Way.Clear(); p.Way.Add(new[] { Math.Max(0.6, Math.Min(Room.W - 0.6, i)), Math.Max(2.8, Math.Min(12.0, j)) });
            p.Walking = true;
        }

        void Whistle() { WhistleUntil = Time + 1.2; Whistles++; }

        // the teacher goes along the side with the ball
        void Referees()
        {
            if (referee == null || Now == Game.Practice) return;
            double want = Now == Game.Break ? 10.0 : (Now == Game.Volleyball ? GymInterior.MidI : Math.Max(5.0, Math.Min(15.0, ball.I)));
            if (Math.Abs(referee.I - want) > 0.6 && referee.Way.Count == 0)
            {
                if (referee.Spot != null) Release(referee);
                referee.Way.Add(new[] { want, 11.95 }); referee.Walking = true;
            }
            if (referee.Way.Count == 0) referee.Face = Heading.North;
        }

        // ---------- those who watch ----------

        static double Height(RoomSpot seat) { return GymInterior.RowHigh((int)Math.Round((seat.J - GymInterior.RowJ(0)) / 0.8)); }

        void Watch()
        {
            RoomSpot s = FreeSpot("seat");
            if (s == null) return;
            RoomPerson p = Come(Spectator, 100 + Rng.Next(1 << 20));
            List<double[]> way = Room.Path(p.I, p.J, s.FromI, s.FromJ);
            if (way == null) { Leave(p); return; }
            // from the foot of the seats up row by row to the place
            int row = (int)Math.Round((s.J - GymInterior.RowJ(0)) / 0.8);
            for (int k = GymInterior.Rows - 1; k >= row; k--) way.Add(new[] { s.I, GymInterior.RowJ(k), GymInterior.RowHigh(k) });
            Claim(p, s, way);
            p.State = "up";
        }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving || p.Role != Spectator) return;
            switch (p.State)
            {
                case "up":
                    if (!p.Arrived) return;
                    p.State = "watch"; p.Wait = Between(40, 220);
                    return;
                case "watch":
                    if (p.Wait > 0) return;
                    List<double[]> way = new List<double[]>();
                    int row = (int)Math.Round((p.J - GymInterior.RowJ(0)) / 0.8);
                    for (int k = row + 1; k < GymInterior.Rows; k++) way.Add(new[] { p.I, GymInterior.RowJ(k), GymInterior.RowHigh(k) });
                    way.Add(new[] { p.I, 2.9, 0 });
                    Release(p);
                    Claim(p, null, way);
                    p.State = "down"; p.Posture = 0;
                    return;
                case "down":
                    if (p.Way.Count > 0) return;
                    p.Lift = 0;
                    Leave(p);
                    return;
            }
        }
    }
}
