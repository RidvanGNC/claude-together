// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// The whole hospital: its three floors live together. Out-patients come in at the front door, register, wait, see a doctor on the first floor or have a scan, collect their
    /// medicine and go; visitors ride the lift to the wards; now and then an ambulance brings somebody who is taken to a bed in the emergency department. Doctors sit in their
    /// consulting rooms or operate, nurses go from bed to bed with their trays, in intensive care and the wards the patients lie in their beds all night. Time only moves forward.
    /// </summary>
    sealed class HospitalBuilding
    {
        public const int MaxVisitors = 22;

        public readonly HospitalFloor[] Floors = new HospitalFloor[HospitalPlan.Floors];
        public readonly List<Away> Elsewhere = new List<Away>();
        public readonly Dictionary<RoomPerson, List<string>> Plans = new Dictionary<RoomPerson, List<string>>();
        public double Time;
        /// <summary>Counted for the tests: registrations, consultations, scans, visits to a bed, medicines handed out, meals, ambulances, rides in the lift, people gone home.</summary>
        public int Registered, Examined, Scanned, Visits, Medicine, Meals, Ambulances, Lifted, Home;
        readonly Random rng;
        double arrival = 0.5, ambulance = 40;

        public HospitalBuilding(int seed)
        {
            rng = new Random(seed);
            for (int k = 0; k < Floors.Length; k++) Floors[k] = new HospitalFloor(this, k, seed * 31 + k);
        }

        /// <summary>True while the out-patient clinics are open.</summary>
        public static bool Clinic(double hour) { return hour >= 8.3 && hour < 16.5; }
        public static bool Day(double hour) { return hour >= 7.0 && hour < 20.0; }

        /// <summary>People who come and go (not the staff, not those who lie in a bed for the night).</summary>
        public int Visitors
        {
            get
            {
                int n = Elsewhere.Count;
                foreach (HospitalFloor f in Floors) foreach (RoomPerson p in f.People) if ((p.Role == HospitalFloor.Patient || p.Role == HospitalFloor.Visitor) && !p.Leaving) n++;
                return n;
            }
        }

        public void Step(double dt, double hour)
        {
            Time += dt;
            arrival -= dt; ambulance -= dt;
            if (arrival <= 0)
            {
                arrival = Day(hour) ? 5 + rng.NextDouble() * 12 : 40 + rng.NextDouble() * 50;
                if (Visitors < MaxVisitors) Arrive(hour);
            }
            if (ambulance <= 0)
            {
                ambulance = 70 + rng.NextDouble() * 110;
                Floors[0].AmbulanceArrives(rng.Next(1 << 20));
            }
            foreach (HospitalFloor f in Floors) f.StepRoom(dt, hour);
            for (int k = Elsewhere.Count - 1; k >= 0; k--)               // those who come out of the lift
            {
                Away a = Elsewhere[k];
                if (Time < a.Until) continue;
                Floors[a.Floor].Adopt(a.Person, HospitalInterior.LiftDoorI + (rng.NextDouble() - 0.5) * 0.8, HospitalInterior.LiftDoorJ);
                a.Person.Face = Heading.South; a.Person.State = "next"; a.Person.Alpha = 0; Lifted++;
                Elsewhere.RemoveAt(k);
            }
        }

        void Arrive(double hour)
        {
            HospitalFloor ground = Floors[0];
            bool visitor = hour >= 10 && hour < 20 && rng.NextDouble() < 0.4;
            RoomPerson p = ground.Newcomer(visitor ? HospitalFloor.Visitor : HospitalFloor.Patient, 100 + rng.Next(1 << 20));
            List<string> plan = new List<string>();
            if (visitor)
            {
                plan.Add("visit");
                if (rng.NextDouble() < 0.3) plan.Add("cafe");
            }
            else
            {
                plan.Add("reg"); plan.Add("wait");
                double roll = rng.NextDouble();
                if (roll < 0.55 && Clinic(hour)) plan.Add("exam");
                else if (roll < 0.85) plan.Add("scan");
                if (rng.NextDouble() < 0.5) plan.Add("pharm");
                if (rng.NextDouble() < 0.2) plan.Add("cafe");
            }
            plan.Add("home");
            Plans[p] = plan;
            p.State = "next";
        }
    }

    /// <summary>One floor of the hospital.</summary>
    sealed class HospitalFloor : InteriorLife
    {
        public const int Patient = 0, Visitor = 1, Doctor = 2, Nurse = 3, Surgeon = 4, Orderly = 5, Clerk = 6, Pharmacist = 7, Barista = 8, Tech = 9, Paramedic = 10, Inpatient = 11;
        public const int Tray = 9, Bag = 2, Box = 3;

        public readonly HospitalBuilding Hosp;
        public readonly int Level;

        sealed class Post
        {
            public string Group; public int Index, Role, Style; public double From, To;
            public RoomPerson Person; public string[] Errands; public int Carry;
            public RoomSpot Home;
        }
        readonly List<Post> posts = new List<Post>();
        readonly Dictionary<RoomPerson, Post> byPerson = new Dictionary<RoomPerson, Post>();
        double acc = 1;

        public HospitalFloor(HospitalBuilding hosp, int level, int seed) : base(HospitalInterior.Make(level), seed)
        {
            Hosp = hosp; Level = level;
            if (level == 0)
            {
                P("regstaff", 0, Clerk, 7, 20, null, 0); P("regstaff", 1, Clerk, 8, 19, null, 0); P("infostaff", 0, Clerk, 8, 18, null, 0);
                P("pharmacist", 0, Pharmacist, 8, 20, null, 0); P("pharmacist", 1, Pharmacist, 9, 17, null, 0);
                P("barista", 0, Barista, 7, 19, null, 0); P("tech", 0, Tech, 8, 20, null, 0);
                P("erwork", 0, Nurse, 0, 24, new[] { "erwork" }, 0); P("erwork", 2, Nurse, 6, 22, new[] { "erwork" }, 0);
                P("triagenurse", 0, Nurse, 0, 24, null, 0); P("orderly", 0, Orderly, 6, 22, new[] { "erwork" }, Box);
            }
            else if (level == 1)
            {
                for (int k = 0; k < 4; k++) P("doc", k, Doctor, 8, 17, null, 0);
                P("surgeon", 0, Surgeon, 8, 19, null, 0); P("surgeon", 1, Surgeon, 8, 19, null, 0); P("anaes", 0, Surgeon, 8, 19, null, 0); P("scrub", 0, Nurse, 8, 19, null, 0);
                P("table", 0, Inpatient, 8, 19, null, 0);
                P("icunurse", 0, Nurse, 0, 24, new[] { "icuside" }, 0); P("icunurse", 1, Nurse, 7, 21, new[] { "icuside" }, 0);
                foreach (int k in new[] { 0, 1, 3 }) P("icu", k, Inpatient, 0, 24, null, 0);
                P("lab", 0, Tech, 7, 20, null, 0); P("lab", 1, Tech, 7, 20, null, 0);
                P("dsit", 0, Doctor, 12, 14, null, 0); P("dsit", 1, Doctor, 12, 15, null, 0);
            }
            else
            {
                int n = Room.SpotsOf("ward").Count;
                for (int k = 0; k < n; k++) if ((k * 7) % 10 < 7) P("ward", k, Inpatient, 0, 24, null, 0);
                P("nurses", 0, Nurse, 0, 24, new[] { "bedfoot" }, Tray); P("nurses", 2, Nurse, 0, 24, new[] { "bedfoot" }, Tray); P("nurses", 3, Nurse, 7, 21, new[] { "bedfoot" }, Tray);
                P("nurses", 1, Doctor, 9, 17, new[] { "bedfoot" }, 0);
            }
        }

        void P(string group, int index, int role, double from, double to, string[] errands, int carry)
        {
            Post q = new Post(); q.Group = group; q.Index = index; q.Role = role; q.From = from; q.To = to; q.Errands = errands; q.Carry = carry;
            q.Style = 6000 + Level * 1000 + posts.Count * 131;
            List<RoomSpot> spots = Room.SpotsOf(group);
            q.Home = index < spots.Count ? spots[index] : null;
            if (q.Home != null) posts.Add(q);
        }

        // looking at one floor lets the whole building live
        public override void Step(double dt, double hour) { Hosp.Step(dt, hour); }

        protected override string[] GuestPlaces { get { return new[] { "wait", "eat", "bench" }; } }
        protected override bool CanTalk(RoomPerson p) { return base.CanTalk(p) && !Lying(p); }

        static bool IsBed(string group) { return group == "erbed" || group == "scan" || group == "table" || group == "icu" || group == "ward"; }

        /// <summary>True for somebody who lies on a bed, a trolley or a table.</summary>
        public static bool Lying(RoomPerson p) { return p.Arrived && p.Spot != null && IsBed(p.Spot.Group); }

        public RoomPerson Newcomer(int role, int style) { return Come(role, style); }

        // ---------- the ambulance ----------

        public void AmbulanceArrives(int style)
        {
            RoomSpot bed = FreeSpot("erbed");
            if (bed == null) return;
            RoomPerson patient = Come(Patient, style);
            if (!GoTo(patient, bed)) { Leave(patient); return; }
            patient.State = "erbed";
            for (int k = 0; k < 2; k++)
            {
                RoomPerson crew = Come(Paramedic, style + 77 + k * 31);
                crew.State = "crew";
                crew.Items = k;
            }
            Hosp.Ambulances++;
        }

        // ---------- the staff ----------

        bool Should(Post q, double hour) { return q.From <= q.To ? hour >= q.From && hour < q.To : hour >= q.From || hour < q.To; }

        protected override void Think(double dt, double hour)
        {
            acc += dt;
            if (acc < 1) return;
            acc = 0;
            foreach (Post q in posts)
            {
                if (q.Person != null && q.Person.Gone) { byPerson.Remove(q.Person); q.Person = null; }
                bool on = Should(q, hour);
                if (on && q.Person == null)
                {
                    if (Holder(q.Home) != null) continue;
                    RoomPerson p;
                    if (Time < 1.5) { p = Staff(q.Role, q.Style, q.Home); p.State = "work"; p.Wait = Between(2, 30); }
                    else
                    {
                        p = Come(q.Role, q.Style);
                        if (Level > 0) { p.I = HospitalInterior.LiftDoorI + Between(-0.4, 0.4); p.J = HospitalInterior.LiftDoorJ; p.Face = Heading.South; }
                        if (!GoTo(p, q.Home)) { Leave(p); continue; }
                        p.State = "walkto";
                    }
                    q.Person = p; byPerson[p] = q;
                }
                else if (!on && q.Person != null && !q.Person.Leaving && q.Person.State != "offduty")
                {
                    RoomPerson p = q.Person;
                    p.Carry = 0;
                    if (Level == 0) { Leave(p); }
                    else
                    {
                        RoomSpot s = FreeSpot("liftwait");
                        if (s != null && GoTo(p, s)) p.State = "offduty"; else Leave(p);
                    }
                }
            }
        }

        void StaffAct(RoomPerson p, double dt)
        {
            Post q;
            if (!byPerson.TryGetValue(p, out q)) return;
            switch (p.State)
            {
                case "offduty":
                    if (p.Arrived) { Remove(p); }
                    return;
                case "walkto":
                    if (p.Arrived) { p.State = "work"; p.Wait = Between(6, 30); }
                    return;
                case "work":
                    if (!p.Arrived || p.Wait > 0 || q.Errands == null) return;
                    {
                        string group = q.Errands[Rng.Next(q.Errands.Length)];
                        RoomSpot s = FreeSpot(group);
                        if (s == null || !GoTo(p, s)) { p.Wait = 8; return; }
                        p.State = "errand"; p.Carry = q.Carry;
                    }
                    return;
                case "errand":
                    if (!p.Arrived) return;
                    if (p.Wait <= 0 && p.Stood < dt * 2) { p.Wait = Between(7, 16); return; }
                    if (p.Wait > 0) return;
                    p.Carry = 0;
                    if (GoTo(p, q.Home)) p.State = "back"; else p.Wait = 5;
                    return;
                case "back":
                    if (!p.Arrived) return;
                    p.State = "work"; p.Wait = Between(12, 45);
                    return;
            }
        }

        // ---------- patients, visitors and the crew of the ambulance ----------

        bool To(RoomPerson p, string group, string state)
        {
            RoomSpot s = FreeSpot(group);
            if (s == null || !GoTo(p, s)) return false;
            p.State = state;
            return true;
        }

        void Done(RoomPerson p)
        {
            List<string> plan;
            if (Hosp.Plans.TryGetValue(p, out plan) && plan.Count > 0) plan.RemoveAt(0);
            p.State = "next"; p.Stood = 0; p.Wait = 0;
        }

        static int FloorOf(string task) { return task == "exam" ? 1 : task == "visit" ? 2 : 0; }

        void Next(RoomPerson p)
        {
            List<string> plan;
            string task = Hosp.Plans.TryGetValue(p, out plan) && plan.Count > 0 ? plan[0] : "home";
            int floor = FloorOf(task);
            if (floor != Level) { Travel(p, floor); return; }
            bool ok = true;
            switch (task)
            {
                case "reg": ok = To(p, "reg", "reg"); break;
                case "wait": ok = To(p, "wait", "wait"); break;
                case "exam": ok = To(p, "exam", "exam") || To(p, "bench", "benchwait"); break;
                case "scan": ok = To(p, "scan", "scan"); break;
                case "pharm": ok = To(p, "pharm", "pharm"); break;
                case "cafe": ok = To(p, "order", "order"); break;
                case "visit": ok = To(p, "visit", "visit"); break;
                default:
                    if (Level == 0) { Hosp.Plans.Remove(p); Hosp.Home++; Leave(p); return; }
                    Travel(p, 0);
                    return;
            }
            if (!ok) { p.Wait = 3; }
        }

        void Travel(RoomPerson p, int floor)
        {
            if (To(p, "liftwait", "liftwait")) { p.Items = floor; return; }
            p.Wait = 2;
        }

        void Flow(RoomPerson p, double dt)
        {
            if (p.State == "next") { if (p.Wait <= 0) Next(p); return; }
            if (p.State == "crew") { if (p.Wait <= 0 && !To(p, p.Items == 0 ? "triage" : "erwork", "crewwait")) p.Wait = 3; return; }
            if (p.Stood > 150 && p.State != "erbed") { Done(p); return; }          // nobody stays for ever
            if (!p.Arrived) return;
            bool fresh = p.Wait <= 0 && p.Stood < dt * 2;
            switch (p.State)
            {
                case "reg":
                    if (fresh) { p.Wait = Between(5, 10); return; }
                    if (p.Wait > 0) return;
                    Hosp.Registered++; Done(p);
                    return;
                case "wait":
                    if (fresh) { p.Wait = Between(10, 26); return; }
                    if (p.Wait > 0) return;
                    Done(p);
                    return;
                case "benchwait":
                    if (fresh) { p.Wait = 2; return; }
                    if (p.Wait > 0) return;
                    if (!To(p, "exam", "exam")) p.Wait = 2;
                    return;
                case "exam":
                    if (fresh) { p.Wait = Between(16, 30); return; }
                    if (p.Wait > 0) return;
                    Hosp.Examined++; Done(p);
                    return;
                case "scan":
                    if (fresh) { p.Wait = Between(14, 24); return; }
                    if (p.Wait > 0) return;
                    Hosp.Scanned++; Done(p);
                    return;
                case "pharm":
                    if (fresh) { p.Wait = Between(5, 9); return; }
                    if (p.Wait > 0) return;
                    p.Carry = Bag; Hosp.Medicine++; Done(p);
                    return;
                case "order":
                    if (fresh) { p.Wait = Between(4, 7); return; }
                    if (p.Wait > 0) return;
                    p.Carry = Tray;
                    if (!To(p, "eat", "eat")) { p.Carry = 0; Done(p); }
                    return;
                case "eat":
                    if (fresh) { p.Wait = Between(18, 36); p.Carry = 0; return; }
                    if (p.Wait > 0) return;
                    Hosp.Meals++; Done(p);
                    return;
                case "visit":
                    if (fresh) { p.Wait = Between(25, 55); return; }
                    if (p.Wait > 0) return;
                    Hosp.Visits++; Done(p);
                    return;
                case "erbed":
                    if (fresh) { p.Wait = Between(50, 90); return; }
                    if (p.Wait > 0) return;
                    Hosp.Home++; Leave(p);
                    return;
                case "crewwait":
                    if (fresh) { p.Wait = Between(6, 12); return; }
                    if (p.Wait > 0) return;
                    Leave(p);
                    return;
                case "liftwait":
                    if (fresh) { p.Wait = Between(0.8, 2.2); return; }
                    if (p.Wait > 0) return;
                    {
                        int target = p.Items;
                        Remove(p);
                        Away ride = new Away(); ride.Person = p; ride.Floor = target; ride.Lift = true; ride.Until = Hosp.Time + 3.2;
                        Hosp.Elsewhere.Add(ride);
                    }
                    return;
            }
        }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving) return;
            switch (p.Role)
            {
                case Patient: case Visitor: case Paramedic: Flow(p, dt); return;
                case Inpatient: return;
                default: StaffAct(p, dt); return;
            }
        }
    }
}
