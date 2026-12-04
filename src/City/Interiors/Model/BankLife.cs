// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// A day in the bank. Customers come in, take a number at the machine and wait in a seat until a window calls it; some only use a cash machine, some sit down with an
    /// adviser. The tellers and the advisers are at their places, the manager now and then steps out of the glass room to look over the advisers, the guard walks round,
    /// and now and then the officer opens the vault, goes in and comes out.
    /// </summary>
    sealed class BankLife : InteriorLife
    {
        public const int Customer = 0, Teller = 1, Adviser = 2, Boss = 3, Guard = 4, Officer = 5;
        public const int MaxCustomers = 16;

        /// <summary>The number called last and the window it was called to (0 for none yet).</summary>
        public int CalledTicket, CalledWindow;
        public double CalledAt = -100;
        /// <summary>How far the vault door stands open (0 shut, 1 open).</summary>
        public double VaultOpen;
        /// <summary>How far the glass door of the manager's room has slid open (0 shut, 1 open).</summary>
        public double OfficeDoor;
        /// <summary>Counted for the tests: customers served at a window, trips into the vault, rounds of the manager.</summary>
        public int Served, VaultVisits, ManagerRounds;

        readonly RoomPerson[] window = new RoomPerson[4];                    // who each window is serving
        int nextTicket = 1;
        double arrival = 1.0, vaultIn = 25, guardWait = 3;
        int vaultStep, guardAt;
        RoomPerson officer, guard, manager;
        double managerIn = 18;
        bool managerOut;

        public BankLife(int seed) : base(BankInterior.Make(), seed)
        {
            foreach (RoomSpot s in Room.SpotsOf("teller")) Staff(Teller, 7001 + s.Index * 131, s);
            foreach (RoomSpot s in Room.SpotsOf("adviser")) Staff(Adviser, 9203 + s.Index * 577, s);
            manager = Staff(Boss, 4481, Room.SpotsOf("boss")[0]);
            officer = Staff(Officer, 3319, Room.SpotsOf("officer")[0]);
            guard = Staff(Guard, 5150, Room.SpotsOf("guard")[0]);
        }

        public RoomPerson Serving(int w) { return window[w]; }

        /// <summary>True while the bank is open (more people come then).</summary>
        public static bool Open(double hour) { return hour >= 8.0 && hour < 18.0; }

        protected override string[] GuestPlaces { get { return new[] { "wait", "atm" }; } }

        protected override void Think(double dt, double hour)
        {
            arrival -= dt;
            if (arrival <= 0)
            {
                arrival = Open(hour) ? Between(2.2, 5.0) : Between(15, 30);
                if (People.FindAll(delegate(RoomPerson p) { return p.Role == Customer; }).Count < MaxCustomers) Arrive(hour);
            }
            CallNext();
            Vault(dt);
            Manager(dt);
            Door(dt);
        }

        // out of the glass room to look over the advisers, a while there, and back to the desk
        void Manager(double dt)
        {
            if (!manager.Arrived) return;
            managerIn -= dt;
            if (managerIn > 0) return;
            if (!GoTo(manager, Room.SpotsOf(managerOut ? "boss" : "look")[0])) return;
            managerOut = !managerOut;
            if (managerOut) { ManagerRounds++; managerIn = Between(6, 11); }
            else managerIn = Between(35, 70);
        }

        // the glass door slides aside for somebody walking near it
        void Door(double dt)
        {
            double middle = (BankInterior.OfficeDoorFrom + BankInterior.OfficeDoorTo) / 2;
            bool near = People.Exists(delegate(RoomPerson p) { return p.Walking && Math.Abs(p.I - middle) < 0.9 && Math.Abs(p.J - BankInterior.OfficeDoorJ) < 0.9; });
            OfficeDoor = near ? Math.Min(1, OfficeDoor + dt * 3) : Math.Max(0, OfficeDoor - dt * 2);
        }

        void Arrive(double hour)
        {
            RoomPerson c = Come(Customer, 100 + Rng.Next(1 << 20));
            double roll = Rng.NextDouble();
            if (!Open(hour) || roll < 0.27) { RoomSpot atm = FreeSpot("atm"); if (atm != null && GoTo(c, atm)) { c.State = "atm"; return; } if (!Open(hour)) { Leave(c); return; } }
            else if (roll < 0.40) { RoomSpot a = FreeSpot("advice"); if (a != null && GoTo(c, a)) { c.State = "advice"; return; } }
            RoomSpot t = FreeSpot("ticket");
            if (t != null && GoTo(c, t)) c.State = "ticket";
            else if (Seat(c)) c.State = "queue-ticket";                          // somebody is at the machine: sit down and come back to it
            else Leave(c);
        }

        bool Seat(RoomPerson c)
        {
            RoomSpot s = FreeSpot("wait") ?? FreeSpot("stand");
            return s != null && GoTo(c, s);
        }

        /// <summary>A window that is free calls the lowest number that is waiting.</summary>
        void CallNext()
        {
            for (int w = 0; w < window.Length; w++)
            {
                if (window[w] != null && !window[w].Gone && !window[w].Leaving) continue;
                window[w] = null;
                if (Time - CalledAt < 2.0) return;                           // one number at a time, so the board can be read
                RoomPerson next = null;
                foreach (RoomPerson p in People) if (p.State == "waiting" && (next == null || p.Ticket < next.Ticket)) next = p;
                if (next == null || !next.Arrived) return;                  // the numbers go in order: wait until they have sat down
                if (!GoTo(next, Room.SpotsOf("window")[w])) continue;
                next.State = "teller";
                window[w] = next; CalledTicket = next.Ticket; CalledWindow = w + 1; CalledAt = Time;
                return;
            }
        }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving) return;
            if (p == guard) { Patrol(p, dt); return; }
            if (p.Role != Customer) return;
            switch (p.State)
            {
                case "atm":
                    if (!p.Arrived) return;
                    if (p.Wait <= 0 && p.Stood < dt * 2) p.Wait = Between(5, 10);
                    else if (p.Wait <= 0) Leave(p);
                    return;
                case "advice":
                    if (!p.Arrived) return;
                    if (p.Wait <= 0 && p.Stood < dt * 2) p.Wait = Between(20, 40);
                    else if (p.Wait <= 0) Leave(p);
                    return;
                case "ticket":
                    if (!p.Arrived) return;
                    if (p.Wait <= 0 && p.Stood < dt * 2) { p.Wait = 1.5; return; }
                    if (p.Wait > 0) return;
                    p.Ticket = nextTicket; nextTicket = nextTicket % 999 + 1;
                    if (Seat(p)) p.State = "waiting"; else Leave(p);
                    return;
                case "queue-ticket":                                          // waits in a seat until the machine is free
                    if (!p.Arrived) return;
                    RoomSpot t = FreeSpot("ticket");
                    if (t != null && p.Stood > 1.0 && GoTo(p, t)) p.State = "ticket";
                    return;
                case "teller":
                    if (!p.Arrived) return;
                    if (p.Wait <= 0 && p.Stood < dt * 2) p.Wait = Between(12, 26);
                    else if (p.Wait <= 0) { Served++; Leave(p); }
                    return;
                case "waiting":
                    if (p.Stood > 240) Leave(p);                              // nobody waits for ever
                    return;
            }
        }

        void Patrol(RoomPerson g, double dt)
        {
            if (!g.Arrived) return;
            guardWait -= dt;
            if (guardWait > 0) return;
            List<RoomSpot> round = Room.SpotsOf("guard");
            guardAt = (guardAt + 1) % round.Count;
            if (GoTo(g, round[guardAt])) guardWait = Between(5, 12);
        }

        // the officer's way into the vault is walked straight through the open door
        void Vault(double dt)
        {
            RoomSpot home = Room.SpotsOf("officer")[0];
            double doorI = (BankInterior.VaultDoorFrom + BankInterior.VaultDoorTo) / 2, front = BankInterior.VaultFrontJ + 0.55;
            switch (vaultStep)
            {
                case 0:
                    vaultIn -= dt;
                    if (vaultIn > 0 || !officer.Arrived) return;
                    List<double[]> way = Room.Path(home.FromI, home.FromJ, doorI, front);
                    if (way == null) return;
                    officer.Arrived = false; officer.Walking = true; officer.Way.Clear(); officer.Way.AddRange(way); officer.Spot = null; vaultStep = 1;
                    return;
                case 1:                                                       // at the door: it swings open
                    if (officer.Way.Count > 0) return;
                    officer.Face = Heading.North;
                    VaultOpen = Math.Min(1, VaultOpen + dt / 2.0);
                    if (VaultOpen < 1) return;
                    officer.Way.Add(new[] { doorI, 3.0 }); officer.Way.Add(new[] { 12.7, 2.75 }); officer.Walking = true; vaultStep = 2;
                    return;
                case 2:
                    if (officer.Way.Count > 0) return;
                    officer.Face = Heading.North; officer.Wait = Between(6, 10); vaultStep = 3; VaultVisits++;
                    return;
                case 3:
                    if (officer.Wait > 0) return;
                    officer.Way.Add(new[] { doorI, 3.0 }); officer.Way.Add(new[] { doorI, front }); officer.Walking = true; vaultStep = 4;
                    return;
                case 4:
                    if (officer.Way.Count > 0) return;
                    VaultOpen = Math.Max(0, VaultOpen - dt / 2.0);
                    if (VaultOpen > 0) return;
                    if (!GoTo(officer, home)) return;
                    vaultStep = 0; vaultIn = Between(45, 80);
                    return;
            }
        }
    }
}
