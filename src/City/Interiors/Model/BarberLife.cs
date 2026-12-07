// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// A day in the barber's shop. It is open from nine to eight: a barber at each of two chairs (a third joins at the busy hours), the owner at the desk and an apprentice who brings
    /// the tea and washes hair. A customer comes in, waits on the sofa (and is brought tea) when the chairs are taken, sits down and has a haircut; one in three has the
    /// hot towel and the razor after it; one in four has the hair washed at the basin first; then they pay at the desk and go.
    /// </summary>
    sealed class BarberLife : InteriorLife
    {
        public const int Customer = 0, Barber = 1, Apprentice = 2, Owner = 3;
        public const int Tray = 9, Gift = 12;                               // what is carried: a glass of tea, a small bag
        public const int PostureCut = 1, PostureRazor = 2, PostureTowel = 3;   // the barber's work (a posture of the person)
        public const int MaxWaiting = 5;

        /// <summary>Counted for the tests: cuts, shaves, hair washed, glasses of tea brought, customers who paid.</summary>
        public int Cuts, Shaves, Washes, Teas, Paid;

        sealed class Seat { public RoomPerson Barber, Customer; public int Stage, Sub; public double Timer; public bool Shave, Wash; }
        readonly Seat[] seats = { new Seat(), new Seat(), new Seat() };
        readonly List<RoomPerson> queue = new List<RoomPerson>();
        RoomPerson owner, apprentice;
        int washSeat = -1;                                                // the seat whose customer the apprentice is washing, or -1
        string appWork = "";
        double arrival = 1.0;
        bool primed;

        public BarberLife(int seed) : base(BarberInterior.Make(), seed) { }

        public static bool Open(double hour) { return hour >= 9.0 && hour < 20.0; }
        public static bool Staffed(double hour) { return hour >= 8.7 && hour < 20.4; }
        static bool ThirdChair(double hour) { return hour >= 11.0 && hour < 18.5; }

        protected override string[] GuestPlaces { get { return new[] { "wait" }; } }

        /// <summary>What the person in a chair is having now: 0 nothing, 1 a haircut, 2 the hot towel, 3 the razor, 4 the finishing towel, 5 the hair washed.</summary>
        public int Doing(int seat) { Seat s = seats[seat]; return s.Customer == null ? 0 : (s.Stage == 2 ? 1 : (s.Stage == 3 ? (s.Sub == 0 ? 2 : 3) : (s.Stage == 4 ? 4 : (s.Stage == 7 ? 5 : 0)))); }

        int Count(int role) { return People.FindAll(delegate(RoomPerson p) { return p.Role == role && !p.Leaving; }).Count; }

        // ---------- the staff ----------

        RoomPerson Post(int role, string group, int style, int index)
        {
            RoomSpot s = Room.SpotsOf(group)[index];
            if (Holder(s) != null) return null;
            if (Time < 1.0) return Staff(role, style, s);
            RoomPerson p = Come(role, style);
            if (!GoTo(p, s)) { Leave(p); return null; }
            return p;
        }

        void KeepStaff(double hour)
        {
            bool on = Staffed(hour);
            for (int c = 0; c < BarberInterior.Stations; c++)
            {
                Seat s = seats[c];
                if (s.Barber != null && (s.Barber.Gone || s.Barber.Leaving)) s.Barber = null;
                bool wanted = on && (c < 2 || ThirdChair(hour));
                if (wanted && s.Barber == null) s.Barber = Post(Barber, "barber" + c, 5101 + c * 37, 0);
                else if (!wanted && s.Barber != null && s.Stage == 0) { Leave(s.Barber); s.Barber = null; }
            }
            if (owner != null && (owner.Gone || owner.Leaving)) owner = null;
            if (on && owner == null) owner = Post(Owner, "owner", 5201, 0);
            else if (!on && owner != null) { Leave(owner); owner = null; }
            if (apprentice != null && (apprentice.Gone || apprentice.Leaving)) { apprentice = null; washSeat = -1; appWork = ""; }
            if (on && apprentice == null) { apprentice = Post(Apprentice, "teamaker", 5301, 0); appWork = ""; }
            else if (!on && apprentice != null && washSeat < 0) { Leave(apprentice); apprentice = null; }
        }

        // ---------- the customers ----------

        void Arrive()
        {
            RoomPerson p = Come(Customer, 200 + Rng.Next(1 << 20));
            if (!Take(p) && !SitDown(p)) Leave(p);
        }

        // a free chair with its barber at hand: the customer goes to it (or first to the basin)
        bool Take(RoomPerson p)
        {
            if (queue.Count > 0 && !queue.Contains(p)) return false;
            for (int c = 0; c < BarberInterior.Stations; c++)
            {
                Seat s = seats[c];
                if (s.Customer != null || s.Barber == null || !s.Barber.Arrived || s.Barber.Leaving) continue;
                RoomSpot chair = Room.SpotsOf("chair" + c)[0];
                if (Holder(chair) != null) continue;
                bool wash = apprentice != null && apprentice.Arrived && Rng.Next(100) < 25 && FreeSpot("wash") != null && washSeat < 0 && appWork == "";
                RoomSpot to = wash ? FreeSpot("wash") : chair;
                if (!GoTo(p, to)) continue;
                queue.Remove(p);
                s.Customer = p; s.Wash = wash; s.Shave = Rng.Next(100) < 32; s.Sub = 0; s.Timer = 0;
                s.Stage = wash ? 7 : 1;
                p.State = wash ? "wash" : "tochair"; p.Carry = 0;
                if (wash) { washSeat = c; appWork = "towash"; GoTo(apprentice, Room.SpotsOf("washer")[0]); }
                return true;
            }
            return false;
        }

        // to the sofa or a stool while the chairs are taken
        bool SitDown(RoomPerson p)
        {
            if (queue.Count >= MaxWaiting) return false;
            RoomSpot s = FreeSpot("wait");
            if (s == null || !GoTo(p, s)) return false;
            p.State = "wait"; p.Ticket = 0;
            if (!queue.Contains(p)) queue.Add(p);
            return true;
        }

        void Prime(double hour)
        {
            primed = true;
            if (!Open(hour)) return;
            for (int c = 0; c < BarberInterior.Stations; c++)
            {
                Seat s = seats[c];
                if (s.Barber == null || Rng.Next(100) >= (c < 2 ? 75 : 45)) continue;
                RoomSpot chair = Room.SpotsOf("chair" + c)[0];
                if (Holder(chair) != null) continue;
                RoomPerson p = Staff(Customer, 200 + Rng.Next(1 << 20), chair);
                s.Customer = p; s.Stage = 2; s.Timer = Between(8, 50); s.Shave = Rng.Next(100) < 32; s.Barber.Posture = PostureCut; p.State = "cut";
            }
            int waiting = hour >= 10 && hour < 19 ? Rng.Next(0, 3) : 0;
            for (int k = 0; k < waiting; k++)
            {
                RoomSpot w = FreeSpot("wait");
                if (w == null) break;
                RoomPerson p = Staff(Customer, 200 + Rng.Next(1 << 20), w);
                p.State = "wait"; queue.Add(p);
            }
        }

        // ---------- the chairs ----------

        void StepSeat(int c, double dt)
        {
            Seat s = seats[c];
            if (s.Customer != null && (s.Customer.Gone || s.Customer.Leaving)) { s.Customer = null; s.Stage = 0; if (s.Barber != null) s.Barber.Posture = 0; if (washSeat == c) washSeat = -1; return; }
            if (s.Stage == 0) return;
            if (s.Barber == null || s.Barber.Gone) { if (s.Stage != 7 && s.Stage != 1) return; }
            switch (s.Stage)
            {
                case 7:                                                   // washing at the basin: the apprentice must be at its place and the customer in the seat
                    if (s.Customer == null || !s.Customer.Arrived) return;
                    if (apprentice == null || apprentice.Leaving) { WashDone(c); return; }
                    if (s.Timer <= 0 && appWork == "towash" && apprentice.Arrived) { s.Timer = Between(11, 17); appWork = "washing"; apprentice.Posture = PostureTowel; return; }
                    if (appWork == "washing")
                    {
                        s.Timer -= dt;
                        if (s.Timer <= 0) { Washes++; apprentice.Posture = 0; WashDone(c); }
                    }
                    return;
                case 1:
                    if (s.Customer.Arrived && s.Barber != null && s.Barber.Arrived)
                    {
                        s.Stage = 2; s.Timer = Between(34, 60); s.Barber.Posture = PostureCut; s.Customer.State = "cut"; s.Customer.Wait = 0;
                    }
                    return;
                case 2:
                    s.Timer -= dt;
                    if (s.Timer > 0) return;
                    Cuts++;
                    if (s.Shave) { s.Stage = 3; s.Sub = 0; s.Timer = Between(7, 10); s.Barber.Posture = PostureTowel; }
                    else { s.Stage = 4; s.Timer = Between(5, 8); s.Barber.Posture = PostureTowel; }
                    return;
                case 3:
                    s.Timer -= dt;
                    if (s.Timer > 0) return;
                    if (s.Sub == 0) { s.Sub = 1; s.Timer = Between(20, 30); s.Barber.Posture = PostureRazor; }
                    else { Shaves++; s.Stage = 4; s.Timer = Between(6, 9); s.Barber.Posture = PostureTowel; }
                    return;
                case 4:
                    s.Timer -= dt;
                    if (s.Timer > 0) return;
                    s.Barber.Posture = 0;
                    RoomPerson done = s.Customer;
                    s.Customer = null; s.Stage = 0;
                    RoomSpot ps = FreeSpot("pay");
                    if (ps == null || !GoTo(done, ps)) { Paid++; Leave(done); } else done.State = "pay";
                    return;
            }
        }

        // the hair is washed: on to the chair
        void WashDone(int c)
        {
            Seat s = seats[c];
            washSeat = -1; appWork = "";
            if (apprentice != null && !apprentice.Leaving) { apprentice.Posture = 0; GoTo(apprentice, Room.SpotsOf("teamaker")[0]); }
            if (s.Customer == null) { s.Stage = 0; return; }
            RoomSpot chair = Room.SpotsOf("chair" + c)[0];
            if (GoTo(s.Customer, chair)) { s.Stage = 1; s.Customer.State = "tochair"; s.Timer = 0; }
            else { Leave(s.Customer); s.Customer = null; s.Stage = 0; }
        }

        // ---------- the apprentice: tea for the ones who wait ----------

        void StepApprentice(double dt)
        {
            RoomPerson a = apprentice;
            if (a == null || a.Leaving || washSeat >= 0) return;
            if (a.Way.Count > 0 || (a.Spot != null && !a.Arrived)) return;
            switch (appWork)
            {
                case "totea":
                    appWork = "pouring"; a.Wait = Between(4, 6); a.Posture = PostureTowel; return;
                case "pouring":
                    if (a.Wait > 0) return;
                    a.Posture = 0;
                    foreach (RoomPerson p in queue) if (p.Arrived && p.State == "wait" && p.Carry == 0 && p.Ticket == 0) { p.Carry = Tray; p.Ticket = 1; p.Wait = Between(30, 45); Teas++; break; }
                    appWork = ""; GoTo(a, Room.SpotsOf("teamaker")[0]);
                    return;
                default:
                    if (queue.Exists(delegate(RoomPerson p) { return p.Arrived && p.State == "wait" && p.Carry == 0 && p.Ticket == 0 && p.Stood > 8; }) && GoTo(a, Room.SpotsOf("teaserve")[0])) appWork = "totea";
                    return;
            }
        }

        // ---------- the day ----------

        protected override void Think(double dt, double hour)
        {
            if (!primed) { KeepStaff(hour); Prime(hour); }
            KeepStaff(hour);
            for (int c = 0; c < BarberInterior.Stations; c++) StepSeat(c, dt);
            StepApprentice(dt);
            queue.RemoveAll(delegate(RoomPerson p) { return p.Gone || p.Leaving; });
            // whoever has waited longest goes to a chair that is free
            if (queue.Count > 0) { RoomPerson first = queue[0]; if (first.Arrived) Take(first); }
            arrival -= dt;
            if (arrival <= 0)
            {
                bool busy = hour >= 11 && hour < 19;
                arrival = Open(hour) && hour < 19.4 ? (busy ? Between(18, 40) : Between(35, 80)) : Between(60, 120);
                if (Open(hour) && hour < 19.4 && Count(Customer) < 12) Arrive();
            }
        }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving || p.Role != Customer) return;
            if (p.Way.Count > 0 || (p.Spot != null && !p.Arrived)) return;
            if (!p.Arrived) return;
            switch (p.State)
            {
                case "wait":
                    if (p.Carry == Tray && p.Wait <= 0) p.Carry = 0;             // the glass is empty
                    if (p.Stood > 420) { queue.Remove(p); Leave(p); }
                    return;
                case "pay":
                    if (p.Wait <= 0 && p.Stood < dt * 2) { p.Wait = Between(3, 5); return; }
                    if (p.Wait > 0) return;
                    Paid++;
                    p.Carry = Rng.Next(100) < 22 ? Gift : 0;
                    Leave(p);
                    return;
            }
        }

        // a worker of the office who visits sits on the sofa
        protected override void ActGuest(RoomPerson p, double dt) { base.ActGuest(p, dt); }
    }
}
