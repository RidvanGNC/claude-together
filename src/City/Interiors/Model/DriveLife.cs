// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// A day in the drive-through's house. The cooks work the fryers and the grill while orders are waiting, the packer carries trays from the prep table to the counter, the two at the windows
    /// reach out when a car stands there (the cars are those of the street, <see cref="DriveShow"/>, read from the same clock), a manager looks on; people who walk in order at a till, wait,
    /// eat at a table or take a bag away. Counted for the tests: orders at the counter, trays eaten, bags taken away, payments and bags at the windows.
    /// </summary>
    sealed class DriveLife : InteriorLife
    {
        public const int Customer = 0, Cook = 1, Packer = 2, Cashier = 3, PayWindow = 4, PickWindow = 5, Manager = 6;
        public const int PostureStir = 1, PostureReach = 2;
        public const int Tray = 9, Bag = 12;
        public const int MaxCustomers = 9;

        public int Orders, Eaten, TakenAway, Payments, Bags;

        readonly RoomPerson[] cooks = new RoomPerson[3], tills = new RoomPerson[2];
        RoomPerson packer, payer, picker, manager;
        readonly List<RoomPerson> waiting = new List<RoomPerson>();            // customers who have ordered and wait for the food, in the order they ordered
        double arrival = 2.0, packTimer;
        int packStep;
        long lastPay = -1, lastBag = -1;
        bool primed;

        public DriveLife(int seed) : base(DriveInterior.Make(), seed) { }

        public bool Open(double hour) { return DriveShow.Open(hour); }
        public bool Staffed(double hour) { return hour >= 6.5 && hour < 23.95; }

        protected override string[] GuestPlaces { get { return new[] { "wait" }; } }

        static bool Dead(RoomPerson p) { return p == null || p.Gone || p.Leaving; }
        int Customers() { return People.FindAll(delegate(RoomPerson p) { return p.Role == Customer && p.Guest == null && !p.Leaving; }).Count; }

        RoomPerson Keep(RoomPerson p, bool on, int role, string group, int index, int style)
        {
            if (Dead(p)) p = null;
            if (!on) { if (p != null) { p.Posture = 0; p.Carry = 0; Leave(p); } return null; }
            if (p != null) return p;
            RoomSpot s = Room.SpotsOf(group)[index];
            if (Holder(s) != null) return null;
            if (Time < 1.0) return Staff(role, style, s);
            RoomPerson q = Come(role, style);
            if (!GoTo(q, s)) { Leave(q); return null; }
            return q;
        }

        void KeepStaff(double hour)
        {
            bool on = Staffed(hour), night = hour >= 22.0 || hour < 9.0;
            for (int k = 0; k < cooks.Length; k++) cooks[k] = Keep(cooks[k], on && !(night && k == 2), Cook, "cook", k, 7100 + k * 31);
            for (int k = 0; k < tills.Length; k++) tills[k] = Keep(tills[k], on && !(night && k == 1), Cashier, "till", k, 7200 + k * 37);
            packer = Keep(packer, on, Packer, "pack", 0, 7301);
            payer = Keep(payer, on, PayWindow, "paywin", 0, 7401);
            picker = Keep(picker, on, PickWindow, "pickwin", 0, 7501);
            manager = Keep(manager, on && !night, Manager, "boss", 0, 7601);
        }

        void WorkWindows(double hour)
        {
            double seconds = hour * 3600.0;
            long pay = Open(hour) ? DriveShow.AtWindow(DriveShow.Pay, seconds) : -1, bag = Open(hour) ? DriveShow.AtWindow(DriveShow.Pickup, seconds) : -1;
            if (payer != null && payer.Arrived) { payer.Posture = pay >= 0 ? PostureReach : 0; if (pay >= 0 && pay != lastPay) { lastPay = pay; Payments++; } }
            if (picker != null && picker.Arrived)
            {
                picker.Posture = bag >= 0 ? PostureReach : 0;
                picker.Carry = bag >= 0 ? Bag : 0;
                if (bag >= 0 && bag != lastBag) { lastBag = bag; Bags++; }
            }
            bool busy = DriveShow.Waiting(seconds) > 0 && Open(hour) || waiting.Count > 0;
            for (int k = 0; k < cooks.Length; k++)
                if (cooks[k] != null && cooks[k].Arrived) cooks[k].Posture = busy && (k < 2 || DriveShow.Waiting(seconds) > 2) ? PostureStir : 0;
        }

        // the packer: waits at the prep table, takes a tray, carries it to the counter, hands it over and goes back
        void WorkPacker(double dt)
        {
            if (packer == null) { packStep = 0; return; }
            waiting.RemoveAll(delegate(RoomPerson p) { return Dead(p); });
            if (packStep == 0)
            {
                if (packer.Arrived && waiting.Count > 0) { packStep = 1; packTimer = Between(3, 7); }
            }
            else if (packStep == 1)
            {
                packTimer -= dt;
                if (packTimer > 0) return;
                packer.Carry = Tray;
                if (GoTo(packer, Room.SpotsOf("serve")[0])) packStep = 2; else packStep = 0;
            }
            else if (packStep == 2)
            {
                if (!packer.Arrived) return;
                packer.Carry = 0;
                if (waiting.Count > 0) { Serve(waiting[0]); waiting.RemoveAt(0); }
                if (GoTo(packer, Room.SpotsOf("pack")[0])) packStep = 3; else packStep = 0;
            }
            else if (packer.Arrived) packStep = 0;
        }

        // a customer gets the food: to a table with a tray, or out of the door with a bag
        void Serve(RoomPerson p)
        {
            if (p.Items == 0)
            {
                int start = Rng.Next(DriveInterior.Tables);
                for (int n = 0; n < DriveInterior.Tables; n++)
                {
                    int t = (start + n) % DriveInterior.Tables;
                    List<RoomSpot> seats = Room.SpotsOf("t" + t);
                    if (Holder(seats[0]) != null || Holder(seats[1]) != null) continue;
                    p.Carry = Tray;
                    if (GoTo(p, seats[Rng.Next(2)])) { p.State = "totable"; return; }
                }
            }
            p.Carry = Bag; TakenAway++; p.State = "gone"; Leave(p);
        }

        void Arrive()
        {
            if (Customers() >= MaxCustomers) return;
            int lane = Rng.Next(2);
            RoomSpot s = Room.SpotsOf("order")[lane];
            if (Holder(s) != null) s = Room.SpotsOf("order")[1 - lane];
            if (Holder(s) != null) s = Holder(Room.SpotsOf("queue")[lane]) == null ? Room.SpotsOf("queue")[lane] : FreeSpot("queue");
            if (s == null) return;
            RoomPerson p = Come(Customer, 300 + Rng.Next(1 << 20));
            p.Items = Rng.Next(100) < 38 ? 1 : 0;                        // 1 takes it away
            if (!GoTo(p, s)) { Leave(p); return; }
            p.State = s.Group == "order" ? "toorder" : "queue";
        }

        protected override void Think(double dt, double hour)
        {
            KeepStaff(hour);
            if (!primed) Prime(hour);
            WorkWindows(hour);
            WorkPacker(dt);
            arrival -= dt;
            if (arrival <= 0)
            {
                bool rush = hour >= 11.5 && hour < 14.5 || hour >= 17.5 && hour < 21.0;
                arrival = rush ? Between(4, 9) : Between(9, 20);
                if (Open(hour)) Arrive();
            }
        }

        void Prime(double hour)
        {
            primed = true;
            if (!Open(hour)) return;
            for (int t = 0; t < DriveInterior.Tables; t++)
            {
                if (Rng.Next(100) >= 45) continue;
                RoomPerson p = Staff(Customer, 300 + Rng.Next(1 << 20), Room.SpotsOf("t" + t)[Rng.Next(2)]);
                p.State = "eat"; p.Wait = Between(6, 30);
            }
        }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Role != Customer || p.Leaving) return;
            switch (p.State)
            {
                case "toorder":
                    if (p.Arrived) { p.State = "ordering"; p.Wait = Between(4, 8); }
                    break;
                case "ordering":
                    if (p.Wait > 0) return;
                    {
                        RoomSpot s = FreeSpot("wait");
                        if (s == null || !GoTo(p, s)) { p.Wait = 1.5; return; }
                        Orders++; p.State = "waiting"; waiting.Add(p);
                    }
                    break;
                case "queue":
                    if (p.Arrived)
                    {
                        RoomSpot s = FreeSpot("order");
                        if (s != null && GoTo(p, s)) p.State = "toorder";
                        else if (p.Stood > 60) { p.State = "gone"; Leave(p); }
                    }
                    break;
                case "waiting":
                    if (p.Stood > 90) { waiting.Remove(p); p.State = "gone"; Leave(p); }
                    break;
                case "totable":
                    if (p.Arrived) { p.State = "eat"; p.Carry = 0; p.Wait = Between(14, 32); }
                    break;
                case "eat":
                    if (p.Wait > 0) return;
                    {
                        RoomSpot s = Room.SpotsOf("bin")[0];
                        if (Holder(s) == null && GoTo(p, s)) { p.State = "tobin"; p.Carry = Tray; Eaten++; }
                        else p.Wait = 2;
                    }
                    break;
                case "tobin":
                    if (p.Arrived) { p.Carry = 0; p.State = "gone"; Leave(p); }
                    break;
                case "visit": case "walk": break;
                default:
                    if (p.Stood > 60) { p.State = "gone"; Leave(p); }
                    break;
            }
        }
    }
}
