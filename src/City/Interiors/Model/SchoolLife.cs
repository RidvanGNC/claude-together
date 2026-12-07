// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// A day at school. The staff come first; from eight the pupils arrive and go to their classroom. The bell (<see cref="LessonFrom"/>) starts five lessons of forty minutes: the teacher
    /// stands at the board while the pupils sit in double desks, now and then one goes to the board; some lessons the class goes to the lab or the library, or out into the yard. In the
    /// breaks the pupils fill the corridor (lockers, benches, the drinking fountain) or go out into the yard and come back before the bell; the long break is the lunch break. After
    /// the last lesson the pupils go home, the teachers mark papers in their room, and the cleaner mops the corridor. Nobody is in the building on weekends, in the summer holidays or at night
    /// (but for the caretaker's round in the evening). A pupil who feels ill goes to the nurse, a parent now and then comes to the secretary and sometimes to the principal.
    /// </summary>
    sealed class SchoolLife : InteriorLife
    {
        public const int Pupil = 0, Teacher = 1, Principal = 2, Secretary = 3, Nurse = 4, Librarian = 5, Cleaner = 6, Caretaker = 7, Parent = 8;
        public const int PerClass = 10;

        /// <summary>The bells: when each of the five lessons begins and ends (hours).</summary>
        public static readonly double[] LessonFrom = { 8.5, 9.4167, 10.3333, 11.1667, 12.5833 };
        public static readonly double[] LessonTo = { 9.1667, 10.0833, 11.0, 11.8333, 13.25 };
        public const double Arrival = 8.0, Early = 7.7, LastBell = 13.25, TeachersGo = 14.3;

        // what each class does in each lesson
        static readonly string[][] Plan =
        {
            new[] { "desk", "desk", "lab", "desk", "yard" },
            new[] { "desk", "library", "desk", "desk", "lab" },
            new[] { "lab", "desk", "yard", "library", "desk" }
        };

        /// <summary>True when the school is shut for the day (a weekend or the summer holidays); set by the window from the calendar.</summary>
        public bool Closed;

        /// <summary>Counted for the tests: pupils sent to the nurse, parents who came, times a pupil went to the board, lessons begun.</summary>
        public int Sick, Parents, Answers, Lessons;

        sealed class Away { public int Style; public double Back; public bool Teacher; }
        sealed class Klass
        {
            public int Index;
            public RoomPerson Teacher;
            public readonly List<RoomPerson> Pupils = new List<RoomPerson>();
            public readonly List<Away> Out = new List<Away>();
            public string Target = "";
            public double BoardTimer = 60;
        }

        readonly Klass[] classes = new Klass[SchoolInterior.Classes];
        readonly Dictionary<RoomPerson, RoomSpot> seats = new Dictionary<RoomPerson, RoomSpot>();
        readonly Dictionary<RoomPerson, RoomSpot> homes = new Dictionary<RoomPerson, RoomSpot>();
        string phase = "";
        double phaseEnd;
        bool primed, enrolled;
        double sickTimer = 700, parentGap = 600, lastHour = -1, settle = 1.0;

        public SchoolLife(int seed) : base(SchoolInterior.Make(), seed) { for (int c = 0; c < classes.Length; c++) { classes[c] = new Klass(); classes[c].Index = c; } }

        // everybody goes at once and the day is set up again for the hour the clock shows
        void Reset()
        {
            foreach (RoomPerson p in People.ToArray()) Remove(p);
            foreach (Klass k in classes) { k.Pupils.Clear(); k.Out.Clear(); k.Teacher = null; k.Target = ""; }
            seats.Clear(); homes.Clear();
            primed = false; enrolled = false; phase = "";
            settle = Time + 1.0;
        }

        // ---------- the bells ----------

        /// <summary>Which part of the school day it is: "" shut, "pre" (the teachers come), "arr" (the pupils come), "L0".."L4" lessons, "B0".."B2" short breaks, "lunch", "end" (the pupils go home).</summary>
        public static string PhaseOf(double hour, out double end)
        {
            if (hour < Early) { end = Early; return ""; }
            if (hour < Arrival) { end = Arrival; return "pre"; }
            if (hour < LessonFrom[0]) { end = LessonFrom[0]; return "arr"; }
            for (int n = 0; n < LessonFrom.Length; n++)
            {
                if (hour < LessonTo[n]) { end = LessonTo[n]; return "L" + n; }
                if (n + 1 < LessonFrom.Length && hour < LessonFrom[n + 1]) { end = LessonFrom[n + 1]; return n == 3 ? "lunch" : "B" + n; }
            }
            if (hour < TeachersGo) { end = TeachersGo; return "end"; }
            end = 24; return "";
        }

        /// <summary>The lesson (0 to 4) that is on at this hour, or -1.</summary>
        public static int LessonAt(double hour) { double e; string p = PhaseOf(hour, out e); return p.Length == 2 && p[0] == 'L' ? p[1] - '0' : -1; }

        /// <summary>What a class does at this moment of the day (the plan for the lesson, or the break).</summary>
        public static string TargetOf(int cls, string ph)
        {
            if (ph == "arr" || ph == "pre") return "desk";
            if (ph.Length == 2 && ph[0] == 'L') return Plan[cls][ph[1] - '0'];
            if (ph == "lunch") return "lunch";
            if (ph.Length == 2 && ph[0] == 'B') return "break";
            if (ph == "end") return "home";
            return "";
        }

        public string Phase { get { return phase; } }

        /// <summary>True on the days the school is shut: weekends and the summer holidays (July and August).</summary>
        public static bool ShutOn(DateTime day) { return day.DayOfWeek == DayOfWeek.Saturday || day.DayOfWeek == DayOfWeek.Sunday || day.Month == 7 || day.Month == 8; }

        /// <summary>True while a class works in the lab (the burners are lit).</summary>
        public bool LabBusy { get { foreach (Klass k in classes) if (k.Target == "lab" && k.Pupils.Exists(delegate(RoomPerson p) { return p.Arrived; })) return true; return false; } }

        static int PupilStyle(int c, int n) { return 300 + c * 211 + n * 29; }
        static int TeacherStyle(int c) { return 900 + c * 131; }

        int Count(int role) { return People.FindAll(delegate(RoomPerson p) { return p.Role == role && !p.Leaving; }).Count; }
        public int CountOf(int role) { return Count(role); }

        protected override string[] GuestPlaces { get { return new[] { "hall", "bench", "drink", "visit", "shelf", "locker" }; } }

        // ---------- the day ----------

        protected override void Think(double dt, double hour)
        {
            if (lastHour >= 0 && Math.Abs(hour - lastHour) > 0.03) Reset();                // the clock jumped (the room was not looked at for a while): begin the moment anew
            lastHour = hour;
            if (!primed) Prime(hour);
            double end;
            string ph = PhaseOf(hour, out end);
            if (Closed) { ph = ""; end = 24; }
            if (ph != phase) OnPhase(ph, end, hour);
            phaseEnd = end;
            KeepStaff(hour);
            if (phase.Length == 0) return;
            foreach (Klass k in classes) StepClass(k, dt, hour);
            StepEvents(dt, hour);
        }

        void OnPhase(string ph, double end, double hour)
        {
            phase = ph;
            if (ph.Length == 2 && ph[0] == 'L') Lessons++;
            if (ph == "")
            {
                foreach (RoomPerson p in new List<RoomPerson>(People)) if ((p.Role == Pupil || p.Role == Teacher || p.Role == Parent) && !p.Leaving) Leave(p);
                foreach (Klass k in classes) { k.Pupils.Clear(); k.Out.Clear(); k.Teacher = null; k.Target = ""; }
                enrolled = false;
                return;
            }
            if (ph == "pre") { Enroll(hour); return; }
            if (!enrolled) Enroll(hour);
            foreach (Klass k in classes) Direct(k, TargetOf(k.Index, ph), end, hour);
        }

        // everybody of a class is on the way to school: the teacher a little before, the pupils during the half hour before the first bell
        void Enroll(double hour)
        {
            enrolled = true;
            foreach (Klass k in classes)
            {
                k.Out.Clear();
                Away t = new Away(); t.Style = TeacherStyle(k.Index); t.Teacher = true; t.Back = Math.Max(0, (Arrival - hour) * 3600 - Between(60, 900)); k.Out.Add(t);
                for (int n = 0; n < PerClass; n++)
                {
                    Away a = new Away(); a.Style = PupilStyle(k.Index, n);
                    a.Back = Math.Max(0, (Arrival - hour) * 3600) + Between(0, 1500);
                    a.Back += Time;
                    k.Out.Add(a);
                }
                t.Back += Time;
            }
        }

        // ---------- where a class is sent ----------

        string GroupFor(Klass k, string target)
        {
            switch (target)
            {
                case "desk": return "seat" + k.Index;
                case "lab": return "labseat";
                case "library": return "readseat";
                default: return "hall";
            }
        }

        string TeacherGroup(Klass k, string target)
        {
            switch (target)
            {
                case "desk": return "teach" + k.Index;
                case "lab": return "labteach";
                case "library": return "libteach";
                default: return "staff";
            }
        }

        static readonly string[] mingle = { "hall", "hall", "hall", "locker", "drink", "bench" };

        void SendPupil(Klass k, RoomPerson p, string target)
        {
            string group = target == "break" || target == "lunch" ? mingle[Rng.Next(mingle.Length)] : GroupFor(k, target);
            RoomSpot s = FreeSpot(group) ?? FreeSpot("hall") ?? FreeSpot("seat" + k.Index);
            if (s != null && GoTo(p, s)) { p.State = target == "break" || target == "lunch" ? "hall" : target; p.Wait = 0; }
            else p.State = "idle";
        }

        void SendTeacher(Klass k, string target)
        {
            RoomPerson t = k.Teacher;
            if (t == null || t.Leaving || t.Gone) return;
            RoomSpot s = FreeSpot(TeacherGroup(k, target)) ?? FreeSpot("hall");
            if (s != null && GoTo(t, s)) { t.State = target; t.Wait = 0; }
        }

        // somebody goes out (into the yard, or home) and comes back after some time
        void GoOut(Klass k, RoomPerson p, double seconds)
        {
            Away a = new Away(); a.Style = p.Style; a.Teacher = p.Role == Teacher; a.Back = Time + Math.Max(25, seconds);
            k.Out.Add(a);
            if (a.Teacher) k.Teacher = null; else k.Pupils.Remove(p);
            seats.Remove(p);
            Leave(p);
        }

        void Direct(Klass k, string target, double end, double hour)
        {
            k.Target = target;
            double left = (end - hour) * 3600;
            if (target == "") return;
            if (target == "home")
            {
                foreach (RoomPerson p in k.Pupils.ToArray()) { seats.Remove(p); Leave(p); }
                k.Pupils.Clear();
                k.Out.RemoveAll(delegate(Away a) { return !a.Teacher; });
                SendTeacher(k, "break");
                return;
            }
            if (target == "yard")
            {
                foreach (RoomPerson p in k.Pupils.ToArray()) GoOut(k, p, left - 70 - Between(0, 40));
                if (k.Teacher != null) GoOut(k, k.Teacher, left - 40);
                return;
            }
            if (target == "break" || target == "lunch")
            {
                double share = target == "lunch" ? 0.65 : 0.4;
                foreach (RoomPerson p in k.Pupils.ToArray())
                {
                    if (p.Leaving) continue;
                    if (left > 240 && Rng.NextDouble() < share) GoOut(k, p, left - 80 - Between(0, 60)); else SendPupil(k, p, target);
                }
                SendTeacher(k, target);
                // one teacher is on duty in the corridor
                if (k.Index == (int)(hour * 7) % classes.Length && k.Teacher != null && k.Teacher.State != "yard")
                {
                    RoomSpot d = FreeSpot("hall");
                    if (d != null && GoTo(k.Teacher, d)) k.Teacher.State = "duty";
                }
                return;
            }
            foreach (RoomPerson p in k.Pupils.ToArray()) if (!p.Leaving) SendPupil(k, p, target);
            SendTeacher(k, target);
            // the ones who are still on their way in (or out in the yard) are sent when they arrive
        }

        // ---------- classes ----------

        void StepClass(Klass k, double dt, double hour)
        {
            k.Pupils.RemoveAll(delegate(RoomPerson p) { return p.Gone; });
            if (k.Teacher != null && k.Teacher.Gone) k.Teacher = null;
            for (int n = k.Out.Count - 1; n >= 0; n--)
            {
                Away a = k.Out[n];
                if (Time < a.Back) continue;
                if (k.Target == "home" && !a.Teacher) { k.Out.RemoveAt(n); continue; }
                k.Out.RemoveAt(n);
                RoomPerson p = Come(a.Teacher ? Teacher : Pupil, a.Style);
                p.Items = k.Index; p.State = "in";
                if (a.Teacher) { k.Teacher = p; SendTeacher(k, k.Target == "yard" || k.Target == "" ? "break" : k.Target); }
                else
                {
                    p.Kid = true; k.Pupils.Add(p);
                    string go = k.Target == "yard" || k.Target == "" ? "break" : k.Target;
                    SendPupil(k, p, go);
                }
            }
            // somebody is asked to the board
            if (k.Target == "desk" && phase.Length == 2 && phase[0] == 'L')
            {
                k.BoardTimer -= dt;
                if (k.BoardTimer <= 0)
                {
                    k.BoardTimer = Between(70, 140);
                    List<RoomPerson> seated = k.Pupils.FindAll(delegate(RoomPerson p) { return p.Arrived && p.Sitting && p.State == "desk" && p.Spot != null; });
                    RoomSpot b = FreeSpot("board" + k.Index);
                    if (seated.Count > 0 && b != null)
                    {
                        RoomPerson who = seated[Rng.Next(seated.Count)];
                        seats[who] = who.Spot;
                        if (GoTo(who, b)) { who.State = "board"; who.Wait = Between(18, 36); Answers++; } else seats.Remove(who);
                    }
                }
            }
        }

        // ---------- the school's own events: a pupil who feels ill, a parent ----------

        void StepEvents(double dt, double hour)
        {
            bool lesson = phase.Length == 2 && phase[0] == 'L';
            sickTimer -= dt;
            if (sickTimer <= 0 && lesson)
            {
                sickTimer = Between(900, 1800);
                Klass k = classes[Rng.Next(classes.Length)];
                List<RoomPerson> seated = k.Pupils.FindAll(delegate(RoomPerson p) { return p.Arrived && p.Sitting && p.State == k.Target; });
                RoomSpot s = FreeSpot("sick");
                if (seated.Count > 0 && s != null && Count(Nurse) > 0)
                {
                    RoomPerson who = seated[Rng.Next(seated.Count)];
                    if (GoTo(who, s)) { k.Pupils.Remove(who); seats.Remove(who); who.State = "sick"; who.Wait = Between(240, 420); Sick++; }
                }
            }
            parentGap -= dt;
            if (parentGap <= 0)
            {
                parentGap = Between(900, 1700);
                if (hour >= 8.3 && hour < 12.8 && Count(Parent) < 2 && !Closed)
                {
                    RoomPerson p = Come(Parent, 7000 + Rng.Next(900));
                    RoomSpot s = FreeSpot("visit");
                    if (s != null && GoTo(p, s)) { p.State = "visit"; p.Wait = 0; Parents++; } else Leave(p);
                }
            }
        }

        // ---------- the staff ----------

        static readonly object[][] posts =
        {
            // role, group, from, to, style
            new object[] { Principal, "principal", 7.7, 16.2, 8101 }, new object[] { Secretary, "secretary", 7.7, 15.0, 8201 }, new object[] { Nurse, "nurse", 8.0, 14.0, 8301 },
            new object[] { Librarian, "librarian", 8.2, 14.0, 8401 }, new object[] { Caretaker, "gate", 7.4, 14.6, 8501 }, new object[] { Cleaner, "mop", 13.3, 16.8, 8601 }
        };

        void KeepStaff(double hour)
        {
            foreach (object[] post in posts)
            {
                int role = (int)post[0];
                bool onDuty = !Closed && hour >= (double)post[2] && hour < (double)post[3];
                int have = Count(role);
                if (onDuty && have == 0)
                {
                    RoomSpot s = FreeSpot((string)post[1]);
                    if (s == null) continue;
                    if (Time < settle) { RoomPerson p = Staff(role, (int)post[4], s); p.Wait = Between(5, 40); p.State = "post"; homes[p] = s; }
                    else { RoomPerson p = Come(role, (int)post[4]); if (GoTo(p, s)) { p.State = "post"; homes[p] = s; p.Wait = 0; } else Leave(p); }
                }
                else if (!onDuty && have > 0)
                    foreach (RoomPerson p in People) if (p.Role == role && !p.Leaving) Leave(p);
            }
        }

        // ---------- the first look ----------

        // somebody who is already there when the room is first looked at
        void Prime(double hour)
        {
            primed = true;
            double end;
            phase = PhaseOf(hour, out end);
            if (Closed) { phase = ""; end = 24; }
            phaseEnd = end;
            if (phase == "") return;
            enrolled = true;
            if (phase == "pre" || phase == "arr")
            {
                Enroll(hour);
                if (phase == "arr") foreach (Klass k in classes) { k.Target = "desk"; foreach (Away a in k.Out) if (!a.Teacher) a.Back = Time + Between(0, Math.Max(10, (end - hour) * 3600 - 60)); else a.Back = Time; }
                else foreach (Klass k in classes) k.Target = "desk";
                return;
            }
            double left = (end - hour) * 3600;
            foreach (Klass k in classes)
            {
                string target = TargetOf(k.Index, phase);
                k.Target = target;
                string tg = TeacherGroup(k, target);
                if (target == "yard")
                {
                    Away t = new Away(); t.Style = TeacherStyle(k.Index); t.Teacher = true; t.Back = Time + Between(20, Math.Max(30, left - 40)); k.Out.Add(t);
                }
                else
                {
                    RoomSpot ts = FreeSpot(tg) ?? FreeSpot("hall");
                    if (ts != null) { RoomPerson t = Staff(Teacher, TeacherStyle(k.Index), ts); t.Items = k.Index; t.State = target; t.Wait = Between(5, 40); k.Teacher = t; }
                }
                if (target == "home") continue;
                for (int n = 0; n < PerClass; n++)
                {
                    int style = PupilStyle(k.Index, n);
                    bool outside = target == "yard" || ((target == "break" || target == "lunch") && left > 240 && Rng.NextDouble() < (target == "lunch" ? 0.65 : 0.4));
                    if (outside) { Away a = new Away(); a.Style = style; a.Back = Time + Between(10, Math.Max(20, left - 70)); k.Out.Add(a); continue; }
                    string group = target == "break" || target == "lunch" ? mingle[Rng.Next(mingle.Length)] : GroupFor(k, target);
                    RoomSpot s = FreeSpot(group) ?? FreeSpot("hall");
                    if (s == null) continue;
                    RoomPerson p = Staff(Pupil, style, s);
                    p.Kid = true; p.Items = k.Index; p.State = target == "break" || target == "lunch" ? "hall" : target; p.Wait = Between(3, 25);
                    k.Pupils.Add(p);
                }
            }
        }

        // ---------- what each person does ----------

        protected override double SpeedOf(RoomPerson p) { return p.Role == Pupil ? 1.15 : Speed; }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving) return;
            switch (p.Role)
            {
                case Pupil: ActPupil(p, dt); return;
                case Teacher: ActTeacher(p, dt); return;
                case Principal: case Caretaker: ActRound(p, dt, "hall", 500, 1100); return;
                case Librarian: ActRound(p, dt, "shelf", 240, 600); return;
                case Cleaner: ActMop(p, dt); return;
                case Parent: ActParent(p, dt); return;
            }
        }

        bool Idle(RoomPerson p) { return p.Way.Count == 0 && (p.Spot == null || p.Arrived); }

        void ActPupil(RoomPerson p, double dt)
        {
            if (!Idle(p) || p.Spot == null) return;
            bool fresh = p.Wait <= 0 && p.Stood < dt * 2;
            switch (p.State)
            {
                case "board":
                    if (p.Wait > 0) return;
                    {
                        RoomSpot seat;
                        if (!seats.TryGetValue(p, out seat) || Holder(seat) != null) seat = FreeSpot("seat" + p.Items);
                        seats.Remove(p);
                        p.State = "desk";
                        if (seat != null) GoTo(p, seat);
                    }
                    return;
                case "sick":
                    if (p.Wait > 0) return;
                    Leave(p);
                    return;
                case "hall":
                    if (fresh) { p.Wait = Between(12, 35); return; }
                    if (p.Wait > 0) return;
                    if (Rng.Next(100) < 55)
                    {
                        RoomSpot s = FreeSpot(mingle[Rng.Next(mingle.Length)]);
                        if (s != null) GoTo(p, s);
                    }
                    p.Wait = Between(12, 35);
                    return;
            }
        }

        void ActTeacher(RoomPerson p, double dt)
        {
            if (!Idle(p) || p.Spot == null) return;
            if (p.State == "desk" || p.State == "lab" || p.State == "library")
            {
                bool fresh = p.Wait <= 0 && p.Stood < dt * 2;
                if (fresh) { p.Wait = Between(25, 60); return; }
                if (p.Wait > 0) return;
                Klass k = classes[Math.Max(0, Math.Min(classes.Length - 1, p.Items))];
                RoomSpot s = FreeSpot(TeacherGroup(k, p.State));
                if (s != null) GoTo(p, s);
                p.Wait = Between(25, 60);
                return;
            }
            if (p.State == "duty" || p.State == "break" || p.State == "lunch")
            {
                if (p.Wait <= 0 && p.Stood < dt * 2) p.Wait = Between(20, 50);
            }
        }

        // a person who stays at a post and now and then walks somewhere and comes back
        void ActRound(RoomPerson p, double dt, string where, double from, double to)
        {
            if (!Idle(p)) return;
            RoomSpot home;
            if (!homes.TryGetValue(p, out home)) return;
            if (p.State == "post")
            {
                if (p.Spot == home && p.Wait <= 0 && p.Stood < dt * 2) { p.Wait = Between(from, to); return; }
                if (p.Wait > 0) return;
                RoomSpot s = FreeSpot(where);
                if (s != null && GoTo(p, s)) { p.State = "round"; p.Wait = 0; }
                else p.Wait = 30;
                return;
            }
            if (p.State == "round")
            {
                if (p.Wait <= 0 && p.Stood < dt * 2) { p.Wait = Between(12, 30); return; }
                if (p.Wait > 0) return;
                if (Holder(home) == null && GoTo(p, home)) p.State = "post"; else Leave(p);
            }
        }

        void ActMop(RoomPerson p, double dt)
        {
            if (!Idle(p) || p.Spot == null) return;
            if (p.Wait <= 0 && p.Stood < dt * 2) { p.Wait = Between(12, 26); return; }
            if (p.Wait > 0) return;
            RoomSpot s = FreeSpot("mop");
            if (s != null) GoTo(p, s);
            p.Wait = Between(12, 26);
        }

        void ActParent(RoomPerson p, double dt)
        {
            if (!Idle(p) || p.Spot == null) return;
            bool fresh = p.Wait <= 0 && p.Stood < dt * 2;
            if (p.State == "visit")
            {
                if (fresh) { p.Wait = Between(25, 50); return; }
                if (p.Wait > 0) return;
                RoomSpot s = Rng.Next(100) < 45 ? FreeSpot("pvisit") : null;
                if (s != null && GoTo(p, s)) { p.State = "principal"; p.Wait = 0; } else Leave(p);
                return;
            }
            if (p.State == "principal")
            {
                if (fresh) { p.Wait = Between(60, 150); return; }
                if (p.Wait > 0) return;
                Leave(p);
            }
        }
    }
}
