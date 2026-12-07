// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>What is played in the hall now.</summary>
    enum Game { Practice, Basketball, Break, Volleyball }

    /// <summary>
    /// A day in the sports hall. While the school is open two sides play basketball, rest, put up the net and play volleyball, rest, and so on; the teacher referees and
    /// whistles, the scorer keeps the board, pupils come to watch from the seats, each for one of the sides: they jump up when theirs scores and now and then cheer it
    /// on. At the end of a game the clock stands at nought for a moment, then the sides go to their changing rooms (<see cref="ChangingLife"/>) and come back before
    /// the next one. Outside those hours a couple of players practise at a hoop. The ball and the games are in GymLife.Games.cs.
    /// </summary>
    sealed partial class GymLife : InteriorLife
    {
        public const int TeamA = 0, TeamB = 1, Referee = 2, Scorer = 3, Spectator = 4;
        public const int TeamSize = 6, OnCourtBasket = 4, MaxSpectators = 30;
        public const double GameLong = 240, BreakLong = 70, FullTimeLong = 6;
        /// <summary>With this much of a break left the players are called out of the changing rooms.</summary>
        public const double CallBack = 26;
        /// <summary>What one who watches is doing (<see cref="RoomPerson.Posture"/>).</summary>
        public const int FanSits = 0, FanJumps = 1, FanClaps = 2, FanScarf = 3, FanStands = 4;
        /// <summary>The ways the seats cheer a side on.</summary>
        public const int Clapping = 0, Scarves = 1, Wave = 2;

        public Game Now = Game.Practice;
        /// <summary>The game that follows the break.</summary>
        public Game Next = Game.Basketball;
        /// <summary>Seconds left of the game or the break.</summary>
        public double Left;
        /// <summary>Seconds left of the moment after the last whistle of a game, 0 at any other time.</summary>
        public double Ending;
        public readonly int[] Score = new int[2];
        /// <summary>Counted for the tests: points scored, games played, whistles, balls that went through a ring.</summary>
        public int Points, Games, Whistles, Baskets, Chants;
        /// <summary>True while the volleyball net hangs between its posts.</summary>
        public bool NetUp { get { return Now == Game.Volleyball || (Now == Game.Break && Next == Game.Volleyball && Left < BreakLong - 15) || (Now == Game.Break && Next == Game.Basketball && Left > BreakLong - 15); } }

        readonly List<RoomPerson>[] team = { new List<RoomPerson>(), new List<RoomPerson>() };
        RoomPerson referee, scorer;
        double arrival = 1;
        bool opened;
        public double CheerUntil = -1, WhistleUntil = -1, ChantFrom, ChantUntil = -1, chantIn = 12;
        /// <summary>The side whose people jump up now (-1 nobody), the side being cheered on and how.</summary>
        public int CheerSide = -1, ChantSide, ChantKind;
        /// <summary>The two changing rooms, one for each side.</summary>
        public readonly ChangingLife[] Rooms = new ChangingLife[2];

        public GymLife(int seed) : base(GymInterior.Make(), seed)
        {
            for (int side = 0; side < 2; side++) Rooms[side] = new ChangingLife(this, side, seed * 13 + side + 1);
        }

        public override void Step(double dt, double hour)
        {
            StepRoom(dt, hour);
            foreach (ChangingLife room in Rooms) room.StepRoom(dt, hour);
        }

        /// <summary>True when the players belong in the hall: a game is on or about to begin.</summary>
        public bool Calling { get { return Now != Game.Break || Ending > 0 || Left <= CallBack; } }

        /// <summary>The side one who watches is for: pupils sit on the half of their side, a visitor from the office takes one by chance.</summary>
        public static int Backs(RoomPerson p) { return p.Guest != null ? p.Id & 1 : p.Items & 1; }

        /// <summary>The side that has more points, or -1 when they are level.</summary>
        public int Winner { get { return Score[0] > Score[1] ? 0 : (Score[1] > Score[0] ? 1 : -1); } }

        /// <summary>True while games are played (school hours and the evening).</summary>
        public static bool Open(double hour) { return hour >= 8.0 && hour < 21.0; }

        // the players and the referee are busy with the game; only the pupils who watch talk
        protected override bool CanTalk(RoomPerson p) { return base.CanTalk(p) && (p.Role == Spectator || p.Guest != null); }

        protected override double SpeedOf(RoomPerson p) { return p.Role == TeamA || p.Role == TeamB ? (p.State == "play" ? 2.4 : (p.State == "out" || p.State == "back" ? 2.2 : 1.3)) : (p.Role == Referee ? 1.4 : Speed); }

        protected override string[] GuestPlaces { get { return new[] { "seat" }; } }

        protected override void Think(double dt, double hour)
        {
            bool open = Open(hour);
            if (!opened || open != (Now != Game.Practice)) { if (open) OpenUp(); else Close(); opened = true; }
            if (Now != Game.Practice)
            {
                if (Ending > 0)
                {
                    Ending -= dt;
                    if (Ending <= 0) { Ending = 0; StartBreak(); }
                }
                else
                {
                    Left -= dt;
                    if (Left <= 0) { Left = 0; if (Now == Game.Break) StartGame(); else FullTime(); }
                }
                arrival -= dt;
                if (arrival <= 0)
                {
                    arrival = Between(1.5, 5);
                    if (People.FindAll(delegate(RoomPerson p) { return p.Role == Spectator && !p.Leaving; }).Count < MaxSpectators) Watch();
                }
                Chant(dt);
            }
            if (Ending <= 0) Play(dt);
            Referees();
            Players();
            foreach (RoomPerson p in People)
            {
                if (p.Role == Spectator || p.Guest != null) p.Posture = p.Arrived && p.Sitting && !p.Leaving ? Mood(p) : FanSits;
                else if (p.Role == Referee) p.Posture = Time < WhistleUntil ? 2 : 0;
                else if (p.Role == TeamA || p.Role == TeamB) p.Posture = Ending > 0 && p.Role == Winner ? 1 : 0;           // the winners throw their arms up
            }
        }

        // ---------- the seats ----------

        // now and then during a game the seats cheer a side on: they clap together, hold their scarves up, or send a wave along the rows
        void Chant(double dt)
        {
            if (Now == Game.Break || Ending > 0) { ChantUntil = -1; return; }
            chantIn -= dt;
            if (chantIn > 0) return;
            chantIn = Between(16, 32);
            ChantKind = Rng.Next(3); ChantSide = Rng.Next(2); ChantFrom = Time;
            ChantUntil = Time + (ChantKind == Wave ? 4.5 : Between(4, 6.5));
            Chants++;
        }

        /// <summary>How far along the rows the wave has come (tiles along i).</summary>
        public double WaveAt { get { return 2.6 + (Time - ChantFrom) / Math.Max(0.1, ChantUntil - ChantFrom) * 15.4; } }

        int Mood(RoomPerson p)
        {
            if (Time < CheerUntil && Backs(p) == CheerSide) return FanJumps;
            if (Time >= ChantUntil) return FanSits;
            if (ChantKind == Wave) return Math.Abs(p.I - WaveAt) < 1.1 ? FanStands : FanSits;
            if (Backs(p) != ChantSide) return FanSits;
            return ChantKind == Clapping ? FanClaps : FanScarf;
        }

        void Cheer(int side, double seconds) { CheerSide = side; CheerUntil = Time + seconds; }

        // ---------- the players between the games ----------

        void Players()
        {
            if (Now == Game.Practice) return;
            for (int side = 0; side < 2; side++)
                for (int k = 0; k < team[side].Count; k++)
                {
                    RoomPerson p = team[side][k];
                    if (!People.Contains(p)) continue;
                    // one after the other off to the changing room, as long as there is time for it
                    if (p.State == "off" && Now == Game.Break && Ending <= 0 && Left <= BreakLong - 0.5 - k * 0.6) GoToRoom(p);
                    else if (p.State == "out" && p.Way.Count == 0) { Remove(p); Rooms[side].Receive(p); }
                    else if (p.State == "back" && p.Arrived) p.State = "bench";
                }
        }

        // along the front of the court and up the right side, past the end of the seats, to the door of their room
        void GoToRoom(RoomPerson p)
        {
            double fi = p.I, fj = p.J;
            if (p.Spot != null && p.Arrived) { fi = p.Spot.FromI; fj = p.Spot.FromJ; }
            double door = GymInterior.ChangingDoor(p.Role);
            List<double[]> way = new List<double[]>();
            way.Add(new[] { Math.Min(fi, 17.0), 11.85 });
            way.Add(new[] { 17.0, 11.85 }); way.Add(new[] { 18.0, 11.0 }); way.Add(new[] { 18.0, 3.0 });
            way.Add(new[] { door, 1.6 }); way.Add(new[] { door, GymInterior.ChangingFoot });
            Release(p); p.I = fi; p.J = fj; p.Lift = 0;
            Claim(p, null, way);
            p.State = "out";
        }

        /// <summary>A player comes out of a changing room and goes back to the bench of the side.</summary>
        public void TakeBack(RoomPerson p, ChangingLife from)
        {
            from.Give(p);
            double door = GymInterior.ChangingDoor(p.Role);
            Adopt(p, door, GymInterior.ChangingFoot);
            p.Alpha = 0.2; p.Posture = 0; p.Face = Heading.South; p.Lift = 0;
            RoomSpot s = BenchOf(p);
            List<double[]> way = new List<double[]>();
            way.Add(new[] { door, 1.6 }); way.Add(new[] { 18.0, 3.0 }); way.Add(new[] { 18.0, 11.0 }); way.Add(new[] { 17.0, 11.85 });
            way.Add(new[] { s.FromI, 11.85 }); way.Add(new[] { s.FromI, s.FromJ });
            Claim(p, s, way);
            p.State = "back";
        }

        RoomSpot BenchOf(RoomPerson p) { return Room.SpotsOf(p.Role == TeamA ? "benchA" : "benchB")[team[p.Role].IndexOf(p)]; }

        // whoever has not come back in time is simply there; one still behind the seats is put at their end
        void Gather()
        {
            for (int side = 0; side < 2; side++)
                for (int k = 0; k < team[side].Count; k++)
                {
                    RoomPerson p = team[side][k];
                    if (!People.Contains(p)) { Rooms[side].Give(p); Adopt(p, 18.0, 11.0); p.State = "back"; ToBench(p, side, k); }
                    else if (p.J < 3.0 && p.I > 17.0) { Release(p); p.Way.Clear(); p.I = 18.0; p.J = 3.0; ToBench(p, side, k); }
                    else if (p.State == "off" || p.State == "out") ToBench(p, side, k);
                }
        }

        // ---------- opening and closing ----------

        void Clear()
        {
            foreach (RoomPerson p in People.ToArray()) Remove(p);
            foreach (ChangingLife room in Rooms) room.Empty();
            team[0].Clear(); team[1].Clear(); referee = null; scorer = null; StopBall(); Ending = 0; CheerSide = -1; ChantUntil = -1;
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
            for (int n = 0; n < 12; n++) { int side = n & 1; RoomSpot s = FanSeat(side); if (s == null) break; RoomPerson w = Staff(Spectator, 100 + Rng.Next(1 << 20), s); w.Items = side; w.State = "watch"; w.Lift = Height(s); w.Wait = Between(30, 200); }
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

        // the break is over: the next game begins
        void StartGame()
        {
            Gather();
            Now = Next; Left = GameLong; Score[0] = Score[1] = 0; Games++;
            Whistle();
            if (Now == Game.Basketball) StartBasketball(); else StartVolleyball();
        }

        // the last whistle: the ball falls, everybody stands where they are, the seats of the winners jump up
        void FullTime()
        {
            Ending = FullTimeLong;
            Whistle(); WhistleUntil = Time + 2.4; Cheer(Winner, FullTimeLong); ChantUntil = -1;
            StopBall(); ball.Z = 3;
            for (int side = 0; side < 2; side++)
                foreach (RoomPerson p in team[side])
                {
                    if (!p.Arrived) { Release(p); p.Way.Clear(); p.Walking = false; }
                    p.Lift = 0; p.State = "off";
                }
        }

        // the break: the ball is put aside, the sides leave the floor
        void StartBreak()
        {
            Next = Now == Game.Basketball ? Game.Volleyball : Game.Basketball;
            Now = Game.Break; Left = BreakLong; CheerSide = -1;
            ball.I = GymInterior.MidI; ball.J = 11.6; ball.Z = 3;
        }

        void ToBench(RoomPerson p, int side, int k)
        {
            RoomSpot s = Room.SpotsOf(side == 0 ? "benchA" : "benchB")[k];
            if (p.Spot == s) { p.State = p.Arrived ? "bench" : p.State; return; }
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

        // a free seat on the half of a side (the red one sits by its bench on the left), else any
        RoomSpot FanSeat(int side)
        {
            List<RoomSpot> half = Room.SpotsOf("seat").FindAll(delegate(RoomSpot s) { return Holder(s) == null && (s.I < GymInterior.MidI) == (side == 0); });
            return half.Count > 0 ? half[Rng.Next(half.Count)] : FreeSpot("seat");
        }

        void Watch()
        {
            int side = Rng.Next(2);
            RoomSpot s = FanSeat(side);
            if (s == null) return;
            RoomPerson p = Come(Spectator, 100 + Rng.Next(1 << 20));
            p.Items = side;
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
