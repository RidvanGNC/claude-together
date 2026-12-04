// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// A day in the library. Readers bring books back, look in the catalogue, take a book from a shelf and read it at a table, at a study desk or in an armchair, put it back
    /// or borrow it at the desk; some only read the papers. Children sit in their corner. The librarians are at the desk and one of the staff carries books to the shelves.
    /// </summary>
    sealed class LibraryLife : InteriorLife
    {
        public const int Reader = 0, Librarian = 1, Shelver = 2, Child = 3;
        public const int MaxReaders = 18, MaxChildren = 4;
        public const int Book = 4, Paper = 5;                       // what is carried

        /// <summary>Counted for the tests: books borrowed, brought back, put back on a shelf by readers, put away by the staff, times somebody sat down to read.</summary>
        public int Borrowed, Returned, PutBack, Shelved, Read;

        double arrival = 0.5, childArrival = 6;

        public LibraryLife(int seed) : base(LibraryInterior.Make(), seed)
        {
            foreach (RoomSpot s in Room.SpotsOf("desk")) Staff(Librarian, 5200 + s.Index * 743, s);
            Staff(Shelver, 9911, Room.SpotsOf("sorting")[0]).State = "sort";
        }

        /// <summary>True while the library is open (more people come then).</summary>
        public static bool Open(double hour) { return hour >= 9.0 && hour < 21.0; }

        int Count(int role) { return People.FindAll(delegate(RoomPerson p) { return p.Role == role; }).Count; }

        protected override string[] GuestPlaces { get { return new[] { "table", "lounge", "carrel", "magazine", "case" }; } }

        protected override void Think(double dt, double hour)
        {
            arrival -= dt;
            if (arrival <= 0)
            {
                arrival = Open(hour) ? Between(3.5, 8) : Between(45, 80);
                if (Count(Reader) < MaxReaders) Arrive();
            }
            childArrival -= dt;
            if (childArrival <= 0)
            {
                childArrival = Between(14, 28);
                if (Open(hour) && hour < 19 && Count(Child) < MaxChildren) ArriveChild();
            }
        }

        void Arrive()
        {
            RoomPerson p = Come(Reader, 100 + Rng.Next(1 << 20));
            double roll = Rng.NextDouble();
            if (roll < 0.18) { p.Carry = Book; if (To(p, "return", "return")) return; p.Carry = 0; }
            else if (roll < 0.34) { if (To(p, "catalog", "catalog")) return; }
            else if (roll < 0.48) { if (To(p, "magazine", "magazine")) return; }
            Pick(p);
        }

        void ArriveChild()
        {
            RoomPerson p = Come(Child, 100 + Rng.Next(1 << 20));
            p.Kid = true;
            if (!To(p, "kids", "kid")) Leave(p);
        }

        // to a free place of a group; false when there is none
        bool To(RoomPerson p, string group, string state)
        {
            RoomSpot s = FreeSpot(group);
            if (s == null || !GoTo(p, s)) return false;
            p.State = state;
            return true;
        }

        void Pick(RoomPerson p)
        {
            bool wall = Rng.NextDouble() < 0.3;
            if (To(p, wall ? "case" : "stack", "pick") || To(p, wall ? "stack" : "case", "pick")) return;
            Leave(p);
        }

        // somewhere to sit and read: mostly a table, else a study desk or an armchair, whichever is free
        bool SitDown(RoomPerson p, string state)
        {
            double roll = Rng.NextDouble();
            string first = roll < 0.55 ? "table" : (roll < 0.82 ? "carrel" : "lounge");
            return To(p, first, state) || To(p, "table", state) || To(p, "carrel", state) || To(p, "lounge", state);
        }

        protected override void Act(RoomPerson p, double dt, double hour)
        {
            if (p.Leaving) return;
            if (p.Role == Shelver) { Shelve(p); return; }
            if (p.Role != Reader && p.Role != Child) return;
            if (p.Stood > 150) { Leave(p); return; }                    // nobody stays for ever in one state
            if (!p.Arrived) return;
            bool fresh = p.Wait <= 0 && p.Stood < dt * 2;
            switch (p.State)
            {
                case "return":
                    if (fresh) { p.Wait = Between(1.5, 3); return; }
                    if (p.Wait > 0) return;
                    p.Carry = 0; Returned++;
                    if (Rng.NextDouble() < 0.4) Leave(p); else Pick(p);
                    return;
                case "catalog":
                    if (fresh) { p.Wait = Between(4, 9); return; }
                    if (p.Wait > 0) return;
                    Pick(p);
                    return;
                case "magazine":
                    if (fresh) { p.Wait = Between(2, 4); return; }
                    if (p.Wait > 0) return;
                    p.Carry = Paper;
                    if (!To(p, "lounge", "read") && !SitDown(p, "read")) Leave(p);
                    return;
                case "pick":
                    if (fresh) { p.Wait = Between(3, 8); return; }
                    if (p.Wait > 0) return;
                    p.Carry = Book;
                    if (Rng.NextDouble() < 0.72 && SitDown(p, "read")) return;
                    if (!To(p, "loan", "loan") && !SitDown(p, "read")) { p.Carry = 0; Leave(p); }
                    return;
                case "read":
                    if (fresh) { p.Wait = Between(25, 60); p.Items++; Read++; return; }
                    if (p.Wait > 0) return;
                    if (p.Carry == Paper) { p.Carry = 0; Leave(p); return; }
                    double roll = Rng.NextDouble();
                    if (roll < 0.45 && To(p, Rng.NextDouble() < 0.3 ? "case" : "stack", "putback")) return;
                    if (roll < 0.75 && To(p, "loan", "loan")) return;
                    p.Carry = 0; Leave(p);
                    return;
                case "putback":
                    if (fresh) { p.Wait = Between(2, 4); return; }
                    if (p.Wait > 0) return;
                    p.Carry = 0; PutBack++;
                    if (p.Items < 2 && Rng.NextDouble() < 0.3) Pick(p); else Leave(p);
                    return;
                case "loan":
                    if (fresh) { p.Wait = Between(3, 6); return; }
                    if (p.Wait > 0) return;
                    Borrowed++;
                    Leave(p);
                    return;
                case "kid":
                    if (fresh) { p.Wait = Between(25, 55); p.Carry = Rng.NextDouble() < 0.65 ? Book : 0; return; }
                    if (p.Wait > 0) return;
                    p.Carry = 0; p.Items++;
                    if (p.Items < 2 && Rng.NextDouble() < 0.5 && To(p, "kids", "kid")) return;
                    Leave(p);
                    return;
            }
        }

        void Shelve(RoomPerson p)
        {
            if (!p.Arrived) return;
            bool fresh = p.Wait <= 0 && p.Stood < 0.25;
            if (p.State == "shelve")
            {
                if (fresh) { p.Wait = Between(4, 8); return; }
                if (p.Wait > 0) return;
                Shelved++;
                if (Rng.NextDouble() < 0.5 && To(p, Rng.NextDouble() < 0.4 ? "case" : "stack", "shelve")) return;
                p.Carry = 0;
                if (GoTo(p, Room.SpotsOf("sorting")[0])) p.State = "sort";
                return;
            }
            if (fresh) { p.Wait = Between(6, 14); return; }
            if (p.Wait > 0) return;
            p.Carry = Book;
            if (!To(p, Rng.NextDouble() < 0.4 ? "case" : "stack", "shelve")) p.Carry = 0;
        }
    }
}
