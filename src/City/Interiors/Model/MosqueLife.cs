// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>How somebody is at prayer or at rest.</summary>
    enum Posture { None, Standing, Bowing, Prostrate, Kneeling, Sitting, GreetRight, GreetLeft }

    /// <summary>
    /// A day in the mosque. Between the prayers a few people come in, take off their shoes and put them on the rack, pray by themselves, read at a book stand or sit quietly,
    /// and leave. When a prayer time comes near (only when the times of the day are known) the rows fill from the front, the imam goes to the niche and everybody prays
    /// with him; afterwards they sit a while and go. At the noon prayer of a Friday he first speaks from the minbar while all sit and listen. Women pray in the gallery.
    /// Everything here is calm: nobody speaks, plays or hurries.
    /// </summary>
    sealed class MosqueLife : InteriorLife
    {
        /// <summary>The mosque keeps to calm behaviour only: no bubbles, no talk.</summary>
        protected override bool Chatty { get { return false; } }

        public const int Man = 0, Woman = 1, Imam = 2, Caller = 3;
        public const double Gather = 480, After = 45;                   // seconds before the time that people begin to come, and that they sit after the prayer
        static readonly int[] Rakats = { 2, 4, 4, 3, 4 };               // the obligatory cycles of the five prayers
        static readonly int[] Crowds = { 14, 30, 24, 34, 28 };          // how many men come to each
        public const int FridayCrowd = 52;

        /// <summary>The times of the day's five prayers as hours, or null when they are not known.</summary>
        public double[] Times;
        public bool Friday;

        /// <summary>The prayer of the day being held (0 to 4), or -1.</summary>
        public int Prayer = -1;
        /// <summary>Seconds since its time (negative while people gather).</summary>
        public double Since;
        public bool Sermon { get { return Prayer == 1 && Friday && Since >= 0 && Since < SermonEnd; } }
        /// <summary>Counted for the tests: prayers held together, people who prayed alone, readers.</summary>
        public int Held, Alone, Readers;

        const double SermonEnd = 104;
        double doneTime = -1, lastHour = -1;
        double arrival = 1.0;
        int toCome;
        RoomPerson imam, caller;
        int imamStep;
        readonly Dictionary<RoomPerson, double> goes = new Dictionary<RoomPerson, double>();          // after the prayer: when each one rises to leave

        public MosqueLife(int seed) : base(MosqueInterior.Make(), seed)
        {
            imam = Staff(Imam, 1212, Room.SpotsOf("rest")[0]); imam.Posture = (int)Posture.Sitting; imam.Socks = true;
            caller = Staff(Caller, 3434, Room.SpotsOf("caller")[0]); caller.Posture = (int)Posture.Sitting; caller.Socks = true; caller.Lift = MosqueInterior.PlatformHigh;
        }

        /// <summary>True while the whole mosque prays or listens together.</summary>
        public bool Together { get { return Prayer >= 0 && Since >= 0 && Since < End; } }

        /// <summary>Seconds after the time that the prayer itself begins.</summary>
        public double Begins { get { return Prayer == 1 && Friday ? SermonEnd + 6 : 8; } }
        /// <summary>Seconds after the time that the prayer ends.</summary>
        public double End { get { return Begins + Length(Cycles); } }
        int Cycles { get { return Prayer == 1 && Friday ? 2 : (Prayer >= 0 ? Rakats[Prayer] : 2); } }

        // ---------- the movements of the prayer ----------

        static readonly Posture[] Cycle = { Posture.Standing, Posture.Bowing, Posture.Standing, Posture.Prostrate, Posture.Kneeling, Posture.Prostrate };
        static readonly double[] CycleLong = { 8, 3.5, 1.5, 3, 1.5, 3 };

        static List<KeyValuePair<Posture, double>> Order(int cycles)
        {
            List<KeyValuePair<Posture, double>> all = new List<KeyValuePair<Posture, double>>();
            for (int c = 0; c < cycles; c++)
            {
                for (int k = 0; k < Cycle.Length; k++) all.Add(new KeyValuePair<Posture, double>(Cycle[k], CycleLong[k]));
                if (c == cycles - 1) all.Add(new KeyValuePair<Posture, double>(Posture.Kneeling, 8));
                else if (c == 1) all.Add(new KeyValuePair<Posture, double>(Posture.Kneeling, 5));            // the first sitting, after the second cycle
            }
            all.Add(new KeyValuePair<Posture, double>(Posture.GreetRight, 1.6)); all.Add(new KeyValuePair<Posture, double>(Posture.GreetLeft, 1.6));
            return all;
        }

        /// <summary>How long a prayer of so many cycles takes (seconds).</summary>
        public static double Length(int cycles) { double sum = 0; foreach (KeyValuePair<Posture, double> k in Order(cycles)) sum += k.Value; return sum; }

        /// <summary>The posture so many seconds into a prayer of so many cycles; sitting once it is over.</summary>
        public static Posture At(int cycles, double seconds)
        {
            if (seconds < 0) return Posture.Standing;
            foreach (KeyValuePair<Posture, double> k in Order(cycles)) { if (seconds < k.Value) return k.Key; seconds -= k.Value; }
            return Posture.Sitting;
        }

        // ---------- the day ----------

        int Count(int role) { return People.FindAll(delegate(RoomPerson p) { return p.Role == role && !p.Leaving; }).Count; }

        // a worker of the office: prays in a row (with everybody when a prayer is held), or reads and sits quietly
        protected override string[] GuestPlaces { get { return new[] { "row", "quiet", "reading" }; } }

        protected override void GuestSettled(RoomPerson p) { p.Socks = true; if (p.Spot != null && p.Spot.Group == "gallery") p.Lift = MosqueInterior.GalleryHigh; }

        // a woman of the office goes where the women are: up in the gallery
        protected override RoomSpot GuestSpot(RoomGuest g) { return g.Woman ? FreeInOrder("gallery") : base.GuestSpot(g); }

        protected override void SendHome(RoomPerson p)
        {
            if (p.State == "down") return;                              // already on the way down the stair
            if (p.State == "up" && p.Way.Count > 0) return;             // first to the top, then down
            if (p.Lift > 0) { Depart(p); return; }
            base.SendHome(p);
        }

        // from the door up the stair to a place in the gallery, where one stays: with the imam at a prayer, sitting quietly else
        void ActInGallery(RoomPerson p)
        {
            if (p.State == "down") { if (p.Way.Count == 0) { p.Lift = 0; p.State = "visit"; Leave(p); } return; }
            if (p.Way.Count > 0) { p.Posture = (int)Posture.None; return; }
            if (p.State == "up") { p.State = "visit"; p.Socks = true; p.Stood = 0; }
            if (p.Spot == null || p.Spot.Group != "gallery")
            {
                RoomSpot up = FreeInOrder("gallery");
                if (up == null || !Climb(p, up)) p.Posture = (int)Posture.None;
                return;
            }
            if (!p.Arrived) return;
            p.Face = Heading.North;
            p.Posture = (int)(Prayer >= 0 && Together && Since >= Begins ? At(Cycles, Since - Begins) : Posture.Sitting);
        }

        protected override void ActGuest(RoomPerson p, double dt)
        {
            if (p.Leaving) { p.Posture = (int)Posture.None; p.Socks = false; return; }
            if (p.Woman) { ActInGallery(p); return; }
            bool row = p.Arrived && p.Spot != null && p.Spot.Group == "row";
            if (Prayer >= 0 && Since < End && p.Arrived && p.Spot != null)
            {
                // the rows fill: from anywhere else to a free place in them, and there one stays until the prayer is over
                if (!row) { RoomSpot s = FreeInOrder("row"); if (s != null && GoTo(p, s)) { p.State = "walk"; p.Posture = (int)Posture.None; return; } }
                if (row) { p.State = "visit"; p.Socks = true; p.Wait = Math.Max(p.Wait, 10); }
            }
            base.ActGuest(p, dt);
            if (p.Way.Count > 0 || !p.Arrived || p.Spot == null) { p.Posture = (int)Posture.None; return; }
            if (p.Spot.Group != "row") p.Posture = (int)Posture.Sitting;
            else if (Together) p.Posture = (int)(Since >= Begins ? At(Cycles, Since - Begins) : Posture.Sitting);
            else p.Posture = (int)(p.Stood < Length(2) ? At(2, p.Stood) : Posture.Sitting);
        }

        protected override void Think(double dt, double hour)
        {
            // the clock jumped: nobody was looking for a while, and what was going on then is over
            if (lastHour >= 0 && Prayer >= 0 && Math.Abs(hour - lastHour) * 3600 > 150) StartAgain();
            lastHour = hour;
            if (Prayer < 0) CheckTimes(hour); else { Since += dt; Lead(); }
            arrival -= dt;
            if (arrival > 0) return;
            if (Prayer >= 0 && Since < End - 40)
            {
                // the faithful of this prayer, spread over the time that is left
                if (toCome > 0) { Arrive(Rng.NextDouble() < 0.18 ? Woman : Man, true); toCome--; }
                arrival = Math.Max(0.7, Math.Min(12, (Begins - 25 - Since) / Math.Max(1, toCome)));
                return;
            }
            bool day = hour >= 5 && hour < 23;
            arrival = day ? Between(9, 22) : Between(60, 120);
            if (Prayer < 0 && Count(Man) < (day ? 8 : 2)) Arrive(Rng.NextDouble() < 0.22 && Count(Woman) < 3 ? Woman : Man, false);
        }

        void StartAgain()
        {
            foreach (RoomPerson p in People.FindAll(delegate(RoomPerson q) { return q.Role == Man || q.Role == Woman; })) Remove(p);
            imam.Lift = 0; imam.Posture = (int)Posture.Sitting;
            Claim(imam, Room.SpotsOf("rest")[0], new List<double[]>());
            caller.Posture = (int)Posture.Sitting;
            Prayer = -1; toCome = 0; imamStep = 0; doneTime = -1; goes.Clear();
        }

        // is a prayer time near? Then it begins: with those already there if one comes late
        void CheckTimes(double hour)
        {
            if (Times == null) return;
            if (doneTime >= 0 && Math.Abs(hour - doneTime) > 1) doneTime = -1;                     // another day may bring the same minute
            for (int k = 0; k < Times.Length; k++)
            {
                double since = (hour - Times[k]) * 3600;
                if (since < -Gather || since > 120 || Times[k] == doneTime) continue;
                doneTime = Times[k];
                Prayer = k; Since = since; imamStep = 0; Held++; goes.Clear();
                int crowd = k == 1 && Friday ? FridayCrowd : Crowds[k];
                int here = Count(Man) + Count(Woman);
                toCome = Math.Max(0, crowd - here);
                // somebody who looks in shortly before the time, or after it, finds the rows partly filled already
                int seated = (int)(toCome * Math.Max(0, Math.Min(0.9, 1 + (since - 60) / (Gather * 0.7))));
                for (int n = 0; n < seated; n++) { Settled(Rng.NextDouble() < 0.18 ? Woman : Man); toCome--; }
                ImamInPlace();
                arrival = 0.5;
                return;
            }
        }

        // when the prayer is found already near or begun, the imam is where he would be by then
        void ImamInPlace()
        {
            bool friday = Prayer == 1 && Friday;
            if (Since < (friday ? 0 : -25)) return;
            imam.Posture = (int)Posture.None;
            if (friday && Since < SermonEnd - 12)
            {
                Release(imam);
                imam.Way.Clear(); imam.Walking = false; imam.I = MosqueInterior.MinberI; imam.J = 0.8; imam.Lift = 4 * MosqueInterior.Steps;
                imamStep = 2;
                return;
            }
            imam.Lift = 0;
            Claim(imam, Room.SpotsOf("mihrab")[0], new List<double[]>());
            imamStep = 4;
        }

        // somebody who is already at their place
        void Settled(int role)
        {
            RoomSpot s = FreeInOrder(role == Woman ? "gallery" : "row");
            if (s == null) return;
            RoomPerson p = Staff(role, 100 + Rng.Next(1 << 20), s);
            p.Socks = true; p.State = "row"; p.Posture = (int)Posture.Sitting;
            if (role == Woman) p.Lift = MosqueInterior.GalleryHigh;
        }

        RoomSpot FreeInOrder(string group)
        {
            foreach (RoomSpot s in Room.SpotsOf(group)) if (Holder(s) == null) return s;
            return null;
        }

        void Arrive(int role, bool together)
        {
            RoomPerson p = Come(role, 100 + Rng.Next(1 << 20));
            p.State = "come";
            RoomSpot rack = FreeSpot("shoes");
            if (rack != null && GoTo(p, rack)) p.State = "unshoe";
            else { p.Socks = true; TakePlace(p); }                       // every place at the racks is taken: the shoes come off at the door
        }

        /// <summary>Where somebody goes once their shoes are on the rack.</summary>
        void TakePlace(RoomPerson p)
        {
            if (p.Role == Woman)
            {
                RoomSpot up = Prayer >= 0 ? FreeInOrder("gallery") : FreeSpot("gallery");
                if (up != null && Climb(p, up)) return;
                Depart(p);
                return;
            }
            if (Prayer >= 0) { RoomSpot s = FreeInOrder("row"); if (s != null && GoTo(p, s)) { p.State = "row"; return; } }
            double roll = Rng.NextDouble();
            if (roll < 0.2) { RoomSpot s = FreeSpot("reading"); if (s != null && GoTo(p, s)) { p.State = "read"; return; } }
            if (roll < 0.38) { RoomSpot s = FreeSpot("quiet"); if (s != null && GoTo(p, s)) { p.State = "quiet"; return; } }
            RoomSpot row = FreeSpot("row");
            if (row != null && GoTo(p, row)) p.State = "alone"; else Depart(p);
        }

        // to the foot of the stair, up it and along the gallery
        bool Climb(RoomPerson p, RoomSpot up)
        {
            List<double[]> way = Room.Path(p.I, p.J, MosqueInterior.StairI, MosqueInterior.StairFoot + 0.4);
            if (way == null) return false;
            Release(p);
            for (int k = 0; k < MosqueInterior.Steps; k++) way.Add(new[] { MosqueInterior.StairI, MosqueInterior.StairFoot - (k + 0.5) * MosqueInterior.StairStepD, 4.0 * (k + 1) });
            way.Add(new[] { MosqueInterior.StairI + 0.2, 9.0, MosqueInterior.GalleryHigh });
            way.Add(new[] { up.I, up.J, MosqueInterior.GalleryHigh });
            Claim(p, up, way);
            p.State = "up";
            return true;
        }

        // to the rack for the shoes and out
        void Depart(RoomPerson p)
        {
            goes.Remove(p);
            p.Posture = (int)Posture.None;
            if (p.Lift > 0)
            {
                // down from the gallery first
                List<double[]> way = new List<double[]>();
                way.Add(new[] { MosqueInterior.StairI + 0.2, 9.0, MosqueInterior.GalleryHigh });
                for (int k = MosqueInterior.Steps - 1; k >= 0; k--) way.Add(new[] { MosqueInterior.StairI, MosqueInterior.StairFoot - (k + 0.5) * MosqueInterior.StairStepD, 4.0 * (k + 1) });
                way.Add(new[] { MosqueInterior.StairI, MosqueInterior.StairFoot + 0.4, 0 });
                Release(p);
                Claim(p, null, way);
                p.State = "down";
                return;
            }
            if (p.Socks)
            {
                RoomSpot rack = FreeSpot("shoes");
                if (rack != null && GoTo(p, rack)) { p.State = "shoe"; return; }
                p.Socks = false;
            }
            Leave(p);
        }

        // what the imam and the caller do through a prayer
        void Lead()
        {
            double begins = Begins, end = End;
            bool friday = Prayer == 1 && Friday;
            if (friday)
            {
                if (imamStep == 0 && Since >= -12) { if (GoToFoot()) imamStep = 1; }
                else if (imamStep == 1 && Since >= 0 && imam.Way.Count == 0) { ClimbMinbar(true); imamStep = 2; }
                else if (imamStep == 2 && Since >= SermonEnd - 12 && imam.Way.Count == 0) { ClimbMinbar(false); imamStep = 3; }
                else if (imamStep == 3 && imam.Way.Count == 0) { imam.Lift = 0; Release(imam); if (GoTo(imam, Room.SpotsOf("mihrab")[0])) imamStep = 4; }
            }
            else if (imamStep == 0 && Since >= -25 && imam.Way.Count == 0) { imam.Posture = (int)Posture.None; if (GoTo(imam, Room.SpotsOf("mihrab")[0])) imamStep = 4; }
            if (imamStep == 2 && imam.Way.Count == 0) { imam.Face = Heading.South; imam.Posture = (int)Posture.None; }

            if (Since >= end + After && imamStep == 4 && imam.Arrived) { imam.Posture = (int)Posture.None; if (GoTo(imam, Room.SpotsOf("rest")[0])) imamStep = 5; }
            if (imamStep == 4 && imam.Arrived) imam.Posture = (int)(Since < begins - 3 ? Posture.Standing : (Since < end ? At(Cycles, Since - begins) : Posture.Sitting));
            if (imamStep == 5 && imam.Arrived) imam.Posture = (int)Posture.Sitting;
            caller.Posture = (int)(Since < (friday ? 0 : -5) ? Posture.Sitting : (Since < begins ? Posture.Standing : (Since < end ? At(Cycles, Since - begins) : Posture.Sitting)));

            if (Since > end + After + 100) { Prayer = -1; toCome = 0; goes.Clear(); }
        }

        bool GoToFoot()
        {
            List<double[]> way = Room.Path(imam.I, imam.J, MosqueInterior.MinberI, MosqueInterior.MinberFoot + 0.45);
            if (way == null) return false;
            imam.Posture = (int)Posture.None;
            Release(imam);
            Claim(imam, null, way);
            return true;
        }

        void ClimbMinbar(bool up)
        {
            List<double[]> way = new List<double[]>();
            if (up)
            {
                for (int k = 0; k < MosqueInterior.Steps; k++) way.Add(new[] { MosqueInterior.MinberI, MosqueInterior.MinberFoot - (k + 0.5) * MosqueInterior.MinberStepD, 4.0 * (k + 1) });
                way.Add(new[] { MosqueInterior.MinberI, 0.8, 4.0 * MosqueInterior.Steps });
            }
            else
            {
                for (int k = MosqueInterior.Steps - 1; k >= 0; k--) way.Add(new[] { MosqueInterior.MinberI, MosqueInterior.MinberFoot - (k + 0.5) * MosqueInterior.MinberStepD, 4.0 * (k + 1) });
                way.Add(new[] { MosqueInterior.MinberI, MosqueInterior.MinberFoot + 0.45, 0 });
            }
            Claim(imam, null, way);
        }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving || p.Role == Imam || p.Role == Caller) return;
            switch (p.State)
            {
                case "unshoe":
                    if (!p.Arrived) return;
                    if (p.Wait <= 0 && p.Stood < dt * 2) { p.Wait = 1.8; return; }
                    if (p.Wait > 0) return;
                    p.Socks = true;
                    TakePlace(p);
                    return;
                case "up":
                    if (p.Way.Count > 0) return;
                    p.State = Prayer >= 0 ? "row" : "alone";
                    p.Stood = 0;
                    return;
                case "row":                                                     // in a row: with the imam, and after the prayer a while longer
                    if (!p.Arrived) return;
                    p.Face = Heading.North;
                    if (Prayer < 0) { Depart(p); return; }
                    if (Since < Begins - 3) p.Posture = (int)Posture.Sitting;
                    else if (Since < End) p.Posture = (int)At(Cycles, Since - Begins);
                    else
                    {
                        p.Posture = (int)Posture.Sitting;
                        double when;
                        if (!goes.TryGetValue(p, out when)) { when = End + Between(6, After + 40); goes[p] = when; }
                        if (Since >= when) Depart(p);
                    }
                    return;
                case "alone":
                    if (!p.Arrived) return;
                    if (Prayer >= 0 && p.Lift > 0) { p.State = "row"; return; }
                    if (p.Wait <= 0 && p.Stood < dt * 2) { p.Wait = Length(2) + Between(6, 20); Alone++; return; }
                    if (Prayer >= 0) { p.Wait = 0; JoinRows(p); return; }
                    p.Face = Heading.North;
                    p.Posture = (int)At(2, p.Stood - 2);
                    if (p.Wait > 0) return;
                    Depart(p);
                    return;
                case "read":
                case "quiet":
                    if (!p.Arrived) return;
                    if (p.Wait <= 0 && p.Stood < dt * 2) { p.Wait = Between(30, 70); if (p.State == "read") Readers++; return; }
                    if (Prayer >= 0 && Since > -90) { p.Wait = 0; JoinRows(p); return; }
                    p.Posture = (int)Posture.Sitting;
                    if (p.Wait > 0) return;
                    Depart(p);
                    return;
                case "down":
                    if (p.Way.Count > 0) return;
                    p.Lift = 0;
                    Depart(p);
                    return;
                case "shoe":
                    if (!p.Arrived) return;
                    if (p.Wait <= 0 && p.Stood < dt * 2) { p.Wait = 1.8; return; }
                    if (p.Wait > 0) return;
                    p.Socks = false;
                    Leave(p);
                    return;
            }
        }

        void JoinRows(RoomPerson p)
        {
            RoomSpot s = FreeInOrder("row");
            p.Posture = (int)Posture.None;
            if (s != null && GoTo(p, s)) p.State = "row"; else Depart(p);
        }
    }
}
