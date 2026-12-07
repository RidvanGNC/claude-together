// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// A day in the church. By day a few people come in quietly: they light a small candle, sit in a pew, look at the font and go. A caretaker tidies the candle stands and the
    /// flowers. Before each service (three a day, <see cref="ChurchShow.ServiceHours"/>) the organist and the people of the parish come in and take their seats; the priest
    /// reads from the lectern, speaks, prays at the altar and blesses them; they stand to sing, sit to listen and kneel to pray; afterwards they leave in no hurry. Everything
    /// here is calm: nobody speaks in a bubble, plays or hurries.
    /// </summary>
    sealed class ChurchLife : InteriorLife
    {
        /// <summary>The church keeps to calm behaviour only: no bubbles, no talk.</summary>
        protected override bool Chatty { get { return false; } }

        public const int Visitor = 0, Caretaker = 1, Priest = 2, Organist = 3, Member = 4;
        public const double Gather = 420, End = 480, Done = 560;            // seconds before the time that people begin to come; when the service ends; when it is all over
        static readonly int[] Crowds = { 14, 9, 12 };

        /// <summary>The service being held (0 to 2), or -1; and the seconds since its time (negative while people gather).</summary>
        public int Service = -1;
        public double Since;
        /// <summary>Counted for the tests: services held to the end, candles lit, people who sat quietly.</summary>
        public int Held, Candles, Sat;

        int lastService = -2, toCome;
        double visitorGap = 4.0, tidyGap = 30.0, gatherGap;
        RoomPerson priest, organist, caretaker;
        readonly Dictionary<RoomPerson, double> goes = new Dictionary<RoomPerson, double>();

        public ChurchLife(int seed) : base(ChurchInterior.Make(), seed)
        {
            priest = Staff(Priest, 5151, Room.SpotsOf("lectern")[0]);
        }

        /// <summary>True while the music is played: from a little before the service until it ends.</summary>
        public bool Playing { get { return organist != null && !organist.Leaving && organist.Arrived && Service >= 0 && Since > -30 && Since < End; } }

        // ---------- the order of a service ----------

        /// <summary>What everybody does so many seconds into a service: 0 sit, 1 stand and sing, 2 kneel and pray.</summary>
        public static int Phase(double since)
        {
            if (since < 0) return 0;
            if (since < 50) return 1;                    // the first hymn
            if (since < 130) return 0;                   // the reading
            if (since < 330) return 0;                   // the sermon
            if (since < 390) return 2;                   // the prayer
            if (since < 440) return 1;                   // the last hymn
            if (since < 470) return 1;                   // the blessing
            return 0;
        }

        /// <summary>Where the priest is at that moment of the service.</summary>
        static string PriestAt(double since)
        {
            if (since < 330) return "lectern";
            if (since < 390) return "altar";
            if (since < 440) return "lectern";
            return since < 470 ? "bless" : "door";
        }

        // ---------- the day ----------

        int Count(int role) { return People.FindAll(delegate(RoomPerson p) { return p.Role == role && !p.Leaving; }).Count; }

        protected override string[] GuestPlaces { get { return new[] { "pew", "candle", "font" }; } }

        /// <summary>How many quiet visitors there are at an hour: none while the church is shut.</summary>
        public int Wanted(double hour)
        {
            if (hour < 8 || hour >= 20) return 0;
            if (Service >= 0) return 0;
            return (hour >= 10 && hour < 12.5) || (hour >= 15 && hour < 17.5) ? 3 : 2;
        }

        void Update(double hour)
        {
            int now = -1; double since = 0;
            for (int k = 0; k < ChurchShow.ServiceHours.Length; k++)
            {
                double s = (hour - ChurchShow.ServiceHours[k]) * 3600;
                if (s > -Gather && s < Done) { now = k; since = s; break; }
            }
            Service = now; Since = since;
            if (now == lastService) return;
            if (lastService >= 0 && now < 0) Held++;
            lastService = now;
            if (now < 0) { toCome = 0; return; }
            // a service begins (or is already on when the room is first looked at): those who would have come by now are in their seats
            toCome = Crowds[now]; gatherGap = 4;
            double progress = Math.Max(0, Math.Min(1, (since + Gather) / (Gather - 20)));
            int early = (int)Math.Round(toCome * progress);
            for (int n = 0; n < early && since < End; n++) { RoomSpot s = TakeSeat(); if (s == null) break; RoomPerson p = Staff(Member, 300 + Rng.Next(1 << 20), s); p.State = "sit"; toCome--; }
            if (early > 0 && since >= -Gather + 60 && organist == null && since < End) { RoomPerson o = Staff(Organist, 5252, Room.SpotsOf("organist")[0]); organist = o; }
        }

        RoomSpot TakeSeat()
        {
            List<RoomSpot> free = Room.SpotsOf("pew").FindAll(delegate(RoomSpot s) { return Holder(s) == null; });
            if (free.Count == 0) return null;
            int filled = Room.SpotsOf("pew").Count - free.Count;
            int rows = Math.Min(ChurchInterior.RowJ.Length, 2 + filled / 5);          // the front rows fill first, then the ones behind them
            List<RoomSpot> near = free.FindAll(delegate(RoomSpot s) { return (int)Math.Round((s.J - 0.25 - ChurchInterior.RowJ[0]) / 1.5) < rows; });
            if (near.Count > 0) free = near;
            return free[Rng.Next(free.Count)];
        }

        protected override void Think(double dt, double hour)
        {
            Update(hour);
            if (Service >= 0)
            {
                // the organist comes in with the first of the parish
                if (organist == null && Since > -Gather + 40 && Since < End) { organist = Come(Organist, 5252); if (!GoTo(organist, Room.SpotsOf("organist")[0])) Leave(organist); }
                gatherGap -= dt;
                if (Since < 0 && toCome > 0 && gatherGap <= 0)
                {
                    gatherGap = Between(4, 2 * (Gather - 40) / Math.Max(1, Crowds[Service]));
                    RoomSpot s = TakeSeat();
                    if (s != null) { RoomPerson p = Come(Member, 300 + Rng.Next(1 << 20)); if (GoTo(p, s)) { p.State = "sit"; toCome--; } else Leave(p); }
                    else toCome = 0;
                }
                if (Since >= End + 30 && organist != null && !organist.Leaving) { Leave(organist); organist = null; }
                // after the service everybody goes, one after the other
                if (Since >= End)
                    foreach (RoomPerson p in People)
                        if (p.Role == Member && !p.Leaving && p.State != "leave" && !goes.ContainsKey(p)) goes[p] = Since + Between(0, 60);
                return;
            }
            if (organist != null && !organist.Leaving) { Leave(organist); organist = null; }
            // between the services: the caretaker in the working day, quiet visitors by day
            visitorGap -= dt; tidyGap -= dt;
            if (visitorGap <= 0)
            {
                visitorGap = Between(12, 40);
                if (Count(Visitor) < Wanted(hour))
                {
                    RoomPerson p = Come(Visitor, 700 + Rng.Next(1 << 20)); p.Woman = Rng.Next(2) == 0;
                    if (!Next(p)) Leave(p);
                }
            }
            if (caretaker == null || caretaker.Gone) caretaker = null;
            if (caretaker == null && hour >= 8 && hour < 17.5 && tidyGap <= 0 && Count(Caretaker) == 0)
            {
                caretaker = Come(Caretaker, 9191);
                if (!GoTo(caretaker, FreeSpot("tidy") ?? Room.SpotsOf("tidy")[0])) Leave(caretaker);
                caretaker.State = "tidy"; caretaker.Wait = Between(20, 50);
            }
        }

        static readonly string[] Wants = { "candle", "pew", "pew", "font", "pew", "offering" };

        bool Next(RoomPerson p)
        {
            for (int tries = 0; tries < 6; tries++)
            {
                string group = Wants[Rng.Next(Wants.Length)];
                RoomSpot s = FreeSpot(group);
                if (s != null && GoTo(p, s)) { p.State = group; p.Wait = group == "pew" ? Between(40, 120) : Between(15, 40); return true; }
            }
            return false;
        }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving) { p.Posture = 0; return; }
            switch (p.Role)
            {
                case Priest: ActPriest(p); break;
                case Member: ActMember(p); break;
                case Organist: ActOrganist(p); break;
                case Caretaker: ActCaretaker(p, hour); break;
                default: ActVisitor(p, hour); break;
            }
        }

        // ---------- the people of the parish ----------

        void Posed(RoomPerson p, int phase)
        {
            p.Sitting = phase == 0 && p.Spot != null && p.Spot.Sit;
            p.Posture = phase == 1 ? (int)Posture.Standing : (phase == 2 ? (int)Posture.Kneeling : 0);
        }

        void ActMember(RoomPerson p)
        {
            if (p.Way.Count > 0 || (p.Spot != null && !p.Arrived)) { p.Posture = 0; return; }
            if (Service >= 0 && Since < End)
            {
                if (p.Arrived && p.Spot != null) Posed(p, Phase(Since));
                return;
            }
            if (Service < 0 || Since >= End)
            {
                double at; if (!goes.TryGetValue(p, out at)) { if (Service < 0) { goes[p] = 0; at = 0; } else return; }
                if (Service < 0 || Since >= at) { goes.Remove(p); p.Posture = 0; Leave(p); }
            }
        }

        void ActPriest(RoomPerson p)
        {
            if (p.Way.Count > 0 || (p.Spot != null && !p.Arrived)) { p.Posture = 0; return; }
            if (Service >= 0 && Since > -90 && Since < End + 40)
            {
                string group = Since < 0 ? "tidy" : PriestAt(Since);
                if (p.Spot == null || p.Spot.Group != group)
                {
                    RoomSpot s = FreeSpot(group);
                    if (s != null && GoTo(p, s)) { p.Posture = 0; return; }
                }
                if (p.Arrived && p.Spot != null && p.Spot.Group == group)
                {
                    int phase = Phase(Since);
                    p.Posture = group == "altar" ? (int)Posture.Kneeling : (phase == 1 ? (int)Posture.Standing : 0);
                    p.Sitting = false;
                }
                return;
            }
            // between the services he walks from place to place and sits in a pew now and then
            p.Posture = 0;
            if (p.Arrived && p.Wait > 0) return;
            string[] ways = { "lectern", "altar", "tidy", "pew", "candle" };
            string pick = ways[Rng.Next(ways.Length)];
            RoomSpot next = FreeSpot(pick);
            if (next != null && GoTo(p, next)) { p.State = pick; p.Wait = Between(25, 80); }
            else p.Wait = 10;
        }

        void ActOrganist(RoomPerson p)
        {
            if (p.Way.Count > 0 || (p.Spot != null && !p.Arrived)) { p.Posture = 0; return; }
            p.Posture = 0;
            if (Service < 0 && p.State != "leave") Leave(p);
        }

        // ---------- the quiet ones ----------

        void ActCaretaker(RoomPerson p, double hour)
        {
            if (p.Way.Count > 0 || (p.Spot != null && !p.Arrived)) return;
            if (Service >= 0 || hour >= 17.5) { Leave(p); caretaker = null; return; }
            if (p.Arrived && p.Wait > 0) return;
            if (Rng.Next(5) == 0) { Leave(p); caretaker = null; tidyGap = Between(300, 900); return; }
            string[] ways = { "tidy", "tidy", "candle", "pew", "font" };
            RoomSpot s = FreeSpot(ways[Rng.Next(ways.Length)]);
            if (s != null && GoTo(p, s)) { p.State = "tidy"; p.Wait = Between(18, 45); }
            else p.Wait = 8;
        }

        void ActVisitor(RoomPerson p, double hour)
        {
            if (p.Way.Count > 0 || (p.Spot != null && !p.Arrived)) { p.Posture = 0; return; }
            if (p.Arrived && p.Spot != null)
            {
                if (p.Spot.Group == "pew") p.Posture = p.Wait > 25 ? (int)Posture.Kneeling : 0;
                if (p.Spot.Group == "pew") p.Sitting = p.Posture == 0;
                if (p.Wait > 0) return;
                if (p.Spot.Group == "candle") Candles++;
                if (p.Spot.Group == "pew") Sat++;
            }
            if (Service >= 0 || Wanted(hour) == 0 || Rng.Next(3) == 0 || !Next(p)) { p.Posture = 0; Leave(p); }
        }

        // a worker of the office who visits sits quietly in a pew, looks at the font or lights a candle
        protected override void ActGuest(RoomPerson p, double dt)
        {
            base.ActGuest(p, dt);
            if (p.Leaving || p.Way.Count > 0 || !p.Arrived || p.Spot == null) { if (p.Way.Count > 0) p.Posture = 0; return; }
            if (p.Spot.Group == "pew")
            {
                int phase = Service >= 0 && Since >= 0 && Since < End ? Phase(Since) : 0;
                Posed(p, phase);
            }
        }
    }
}
