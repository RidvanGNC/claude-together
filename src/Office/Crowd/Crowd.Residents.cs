// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>A flat in a block of flats of the city that is somebody's home: the building and which flat of it.</summary>
    sealed class HomeSpot
    {
        public CityPlace Place;
        public int Unit;
        /// <summary>The number of the flat as the inside of a flat knows it (<see cref="Apartments.Key"/>).</summary>
        public int Key { get { return Apartments.Key(Place.Variant, Unit); } }
        /// <summary>What is kept in the settings: where the building stands and which flat.</summary>
        public string Id { get { return (int)Math.Round(Place.Building.I0) + "," + (int)Math.Round(Place.Building.J0) + "," + Unit; } }
    }

    enum WhereKind { Nowhere, Office, Street, Place, Home }

    /// <summary>Where the person of an account is right now: always exactly one place.</summary>
    sealed class Whereabouts
    {
        public WhereKind Kind;
        public int Level;                   // the floor of the office (0 or 1)
        public InteriorKind Room;           // the kind of building when inside one
        public int Variant;

        /// <summary>A few words for a list: where the person is.</summary>
        public string Text()
        {
            switch (Kind)
            {
                case WhereKind.Office: return Loc.T("In the office: floor {0}", Level + 1);
                case WhereKind.Street: return Loc.T("In the city, walking");
                case WhereKind.Place: return Loc.T("In the city: {0}", Loc.T(Where(Room)));
                case WhereKind.Home: return Loc.T("At home");
                default: return "";
            }
        }

        static string Where(InteriorKind k)
        {
            switch (k)
            {
                case InteriorKind.Market: return "Market";
                case InteriorKind.Library: return "Library";
                case InteriorKind.Mosque: return "Mosque";
                case InteriorKind.Police: return "Police station";
                case InteriorKind.Gym: return "Gym";
                case InteriorKind.Mall: return "Shopping mall";
                case InteriorKind.Bank: return "Bank";
                default: return "Building";
            }
        }
    }

    /// <summary>
    /// The person of an account while it is not at work: it walks home, lives in its flat, goes out to the shops and back, sleeps, and when its account opens it
    /// walks to the office from wherever it is. It is the same <see cref="Npc"/> as at the office, kept out of <see cref="Crowd.Npcs"/> meanwhile.
    /// </summary>
    sealed class Resident
    {
        public const int AtHome = 0, Going = 1, There = 2, Coming = 3;
        public string Account;
        public Npc Body;
        public HomeSpot Home;
        public int Mode;
        public double Left;                 // seconds until it does the next thing at home
        public double Wake, Bed;            // the hours it gets up and goes to bed
    }

    // The people of the accounts always are somewhere: in the office, in the street, in a building of the city or at home. Nobody is made or lost on the way: a
    // worker whose account closes walks out of the office and home (or on from the street or the building it is in), lives its evening, and walks back to the
    // office when its account opens again. Everything uses the ways, the lights and the places of the outings (Crowd.Outings.cs).
    sealed partial class Crowd
    {
        readonly Dictionary<string, Resident> residents = new Dictionary<string, Resident>(StringComparer.OrdinalIgnoreCase);
        List<CityPlace> flats;
        Random resRng;
        Random ResRng { get { if (resRng == null) resRng = new Random(rngSeedForStaff * 17 + 3); return resRng; } }

        /// <summary>Gives the home saved for an account (see <see cref="HomeSpot.Id"/>), or null; set by the floor view from the settings.</summary>
        public Func<string, string> HomeLoad;
        /// <summary>Keeps the home of an account (called when one is given or changed).</summary>
        public Action<string, string> HomeSave;
        /// <summary>False keeps the old way: a closed account's worker walks out of the door and is gone.</summary>
        public bool ResidentsOn = true;

        bool ResidentsActive { get { return ResidentsOn && OutingsOn; } }

        public int ResidentCount { get { return residents.Count; } }

        List<CityPlace> Flats()
        {
            if (flats == null) flats = CityPlaces.Of(InteriorKind.Entrance);
            return flats;
        }

        /// <summary>The home of an account: the saved one when it is still a flat of the city, otherwise one that comes from its name (and is saved).</summary>
        public HomeSpot HomeFor(string account)
        {
            List<CityPlace> list = Flats();
            if (list.Count == 0) return null;
            string saved = HomeLoad != null ? HomeLoad(account) : null;
            HomeSpot h = ParseHome(saved, list);
            if (h != null) return h;
            int style = StyleOf(account);
            CityPlace p = list[(style >> 3) % Math.Min(24, list.Count)];
            h = new HomeSpot();
            h.Place = p;
            h.Unit = (style >> 11) % Math.Max(1, Apartments.All[p.Variant].Units);
            if (HomeSave != null) HomeSave(account, h.Id);
            return h;
        }

        static HomeSpot ParseHome(string id, List<CityPlace> list)
        {
            if (string.IsNullOrEmpty(id)) return null;
            string[] part = id.Split(',');
            int i0, j0, unit;
            if (part.Length != 3 || !int.TryParse(part[0], out i0) || !int.TryParse(part[1], out j0) || !int.TryParse(part[2], out unit)) return null;
            foreach (CityPlace p in list)
                if ((int)Math.Round(p.Building.I0) == i0 && (int)Math.Round(p.Building.J0) == j0)
                {
                    if (unit < 0 || unit >= Apartments.All[p.Variant].Units) return null;
                    HomeSpot h = new HomeSpot(); h.Place = p; h.Unit = unit;
                    return h;
                }
            return null;
        }

        /// <summary>Gives an account another home: the next flat of the city after its present one (the nearest ones first). False when there is none.</summary>
        public bool MoveHome(string account)
        {
            List<CityPlace> list = Flats();
            if (list.Count == 0) return false;
            HomeSpot now = HomeFor(account);
            int at = now == null ? -1 : list.IndexOf(now.Place);
            CityPlace p = list[(at + 1) % Math.Min(24, list.Count)];
            HomeSpot h = new HomeSpot(); h.Place = p; h.Unit = 0;
            if (HomeSave != null) HomeSave(account, h.Id);
            Resident r;
            if (residents.TryGetValue(account, out r))
            {
                r.Home = h;
                if (r.Mode == Resident.Coming || r.Mode == Resident.AtHome) { r.Mode = Resident.AtHome; r.Body.Out = null; r.Body.Outside = false; r.Left = Between(60, 400); }
            }
            return true;
        }

        // ---------- where somebody is ----------

        /// <summary>Where the person of an account is. Never nowhere for an account the crowd knows (a closed account has a home to be at).</summary>
        public Whereabouts WhereIs(string account)
        {
            Whereabouts w = new Whereabouts();
            Npc n = Find(account);
            if (n != null)
            {
                if (n.Out != null && n.Outside) { w.Kind = n.Out.Phase == Outing.There ? WhereKind.Place : WhereKind.Street; w.Room = n.Out.Place.Kind; w.Variant = n.Out.Place.Variant; }
                else { w.Kind = WhereKind.Office; w.Level = n.Level; }
                return w;
            }
            Resident r;
            if (!residents.TryGetValue(account, out r)) return w;
            if (r.Mode == Resident.AtHome) { w.Kind = WhereKind.Home; w.Room = InteriorKind.Home; w.Variant = r.Home.Key; }
            else if (r.Mode == Resident.There) { w.Kind = WhereKind.Place; w.Room = r.Body.Out.Place.Kind; w.Variant = r.Body.Out.Place.Variant; }
            else w.Kind = WhereKind.Street;
            return w;
        }

        /// <summary>The number of places somebody is in at once: always 1 for an account the crowd knows, 0 for one it does not (for tests).</summary>
        public int PlacesOf(string account)
        {
            int c = 0;
            if (Find(account) != null) c++;
            if (residents.ContainsKey(account)) c++;
            return c;
        }

        /// <summary>Where somebody is on the map of the city, when they are in the street.</summary>
        public bool StreetPosition(string account, out double i, out double j)
        {
            i = j = 0;
            Npc n = Find(account);
            Resident r;
            Outing o = n != null ? (n.Outside ? n.Out : null) : (residents.TryGetValue(account, out r) && r.Mode != Resident.AtHome ? r.Body.Out : null);
            if (o == null) return false;
            if (o.Walk != null) { i = o.Walk.I; j = o.Walk.J; return true; }
            i = o.Place.DoorI; j = o.Place.DoorJ;
            return true;
        }

        // ---------- leaving the office for home ----------

        double Wake(string account) { return 6.3 + (StyleOf(account) % 21) / 10.0; }
        double Bed(string account) { return 22.2 + ((StyleOf(account) >> 5) % 15) / 10.0; }

        /// <summary>A worker of an account is going for good (the account closed): its person goes home. Called by <see cref="Remove"/> before it forgets the worker.</summary>
        void BecomeResident(Npc n)
        {
            if (!ResidentsActive || n.Account == null || n.Helper || n.Cleaner || n.Courier || n.Repairman || n.Loader || residents.ContainsKey(n.Account)) return;
            HomeSpot home = HomeFor(n.Account);
            if (home == null) return;
            Resident r = new Resident();
            r.Account = n.Account; r.Body = n; r.Home = home; r.Wake = Wake(n.Account); r.Bed = Bed(n.Account);
            double fi = CityPlaces.OfficeI, fj = CityPlaces.OfficeJ;
            bool fromOffice = true;
            if (n.Out != null && n.Outside)
            {
                fromOffice = false;
                if (n.Out.Walk != null) { fi = n.Out.Walk.I; fj = n.Out.Walk.J; }
                else { fi = n.Out.Place.DoorI; fj = n.Out.Place.DoorJ; }
            }
            Reset(n);
            residents[n.Account] = r;
            if (!StartWalk(r, fi, fj, home.Place, fromOffice, Resident.Coming)) GoIndoors(r);
        }

        // the body of somebody who leaves the office: nothing of its day there goes with it
        void Reset(Npc n)
        {
            n.Plan.Clear();
            n.Leaving = false; n.Walking = false; n.Way = null; n.Goal = null; n.At = null; n.Wait = 0; n.Dozing = false; n.Level = 0; n.Pose = Pose.Stand;
            n.Presence = Presence.Away;
            n.Praying = false; n.Trip = null; n.SpinLeft = 0; n.Delivery = false; n.HasFood = false; n.Queueing = false; n.HasDoc = false; n.Lunching = false; n.HasTray = false; n.TrayFull = false;
            n.Meeting = null; n.Riding = false;
        }

        // starts walking from a point of the street (or from the door of the office) to the door of a place
        bool StartWalk(Resident r, double fi, double fj, CityPlace to, bool fromOffice, int mode)
        {
            List<double[]> way = CityRoute.Find(fi, fj, to.DoorI, to.DoorJ);
            if (way == null) return false;
            if (fromOffice) way.Insert(0, new[] { CityPlaces.OfficeI, CityPlaces.OfficeJ + 0.9 });
            Outing o = new Outing();
            o.Place = to; o.Phase = mode == Resident.Coming ? Outing.Returning : Outing.Going;
            o.Walk = new CityStroller(fi, fj, way);
            r.Body.Out = o; r.Body.Outside = true;
            r.Mode = mode;
            return true;
        }

        // in the flat, out of sight in the street
        void GoIndoors(Resident r)
        {
            r.Mode = Resident.AtHome;
            r.Body.Out = null; r.Body.Outside = false;
            r.Left = Between(900, 3000);
        }

        // somebody whose account is closed when the program starts: asleep or at home, or already out in the city
        void EnsureResident(string account)
        {
            if (!ResidentsActive || residents.ContainsKey(account) || Find(account) != null) return;
            HomeSpot home = HomeFor(account);
            if (home == null) return;
            Npc b = new Npc();
            b.Account = account; b.Style = StyleOf(account); b.Presence = Presence.Away;
            Resident r = new Resident();
            r.Account = account; r.Body = b; r.Home = home; r.Wake = Wake(account); r.Bed = Bed(account);
            residents[account] = r;
            double h = Hour;
            bool asleep = h >= r.Bed || h < r.Wake;
            CityPlace p = asleep || ResRng.NextDouble() < 0.55 ? null : PickPlace();
            if (p == null) { r.Mode = Resident.AtHome; r.Left = Between(30, 2000); return; }
            Outing o = new Outing();
            o.Place = p; o.Phase = Outing.There; o.Since = Between(0, 150); o.Left = Between(80, 300);
            b.Out = o; b.Outside = true;
            r.Mode = Resident.There;
        }

        // ---------- the account opens: the person walks to the office ----------

        /// <summary>The person of an account that has just opened, taken out of its evening (or null when it has none): it walks to the office from where it is.</summary>
        Npc AdoptResident(string account)
        {
            Resident r;
            if (!residents.TryGetValue(account, out r)) return null;
            residents.Remove(account);
            Npc n = r.Body;
            n.Leaving = false; n.AwayFor = 0; n.Level = 0;
            n.DozeAt = Between(150, 260);
            Npcs.Add(n); byName[account] = n;
            double fi, fj;
            if (r.Mode == Resident.AtHome)
            {
                fi = r.Home.Place.DoorI; fj = r.Home.Place.DoorJ;
                Outing o = new Outing();
                o.Place = r.Home.Place; o.Phase = Outing.Returning;
                List<double[]> way = CityRoute.Find(fi, fj, CityPlaces.OfficeI, CityPlaces.OfficeJ + 0.9);
                if (way == null) { n.Out = o; n.Outside = true; ComeHome(n); return n; }
                way.Add(new[] { CityPlaces.OfficeI, CityPlaces.OfficeJ });
                o.Walk = new CityStroller(fi, fj, way);
                n.Out = o; n.Outside = true;
            }
            else if (r.Mode == Resident.There) { n.Out.Phase = Outing.There; TurnBack(n, n.Out.Place.DoorI, n.Out.Place.DoorJ); }
            else TurnBack(n, n.Out.Walk.I, n.Out.Walk.J);
            return n;
        }

        // ---------- their evenings ----------

        void StepResidents(double seconds)
        {
            if (residents.Count == 0) return;
            foreach (Resident r in new List<Resident>(residents.Values)) StepResident(r, seconds);
        }

        void StepResident(Resident r, double dt)
        {
            Npc b = r.Body;
            Outing o = b.Out;
            double hour = Hour;
            switch (r.Mode)
            {
                case Resident.AtHome:
                    r.Left -= dt;
                    if (hour >= r.Bed || hour < r.Wake) { if (r.Left < 30) r.Left = 30; return; }            // asleep
                    if (r.Left > 0) return;
                    if (hour < 21 && ResRng.NextDouble() < 0.65)
                    {
                        CityPlace p = PickPlace();
                        if (p != null && StartWalk(r, r.Home.Place.DoorI, r.Home.Place.DoorJ, p, false, Resident.Going)) return;
                    }
                    r.Left = Between(900, 2400);
                    return;
                case Resident.Going:
                    if (o.Walk.Step(dt, CityPace, MayCross)) { r.Mode = Resident.There; o.Phase = Outing.There; o.Since = 0; o.Left = Between(200, 420); }
                    return;
                case Resident.There:
                    o.Since += dt; o.Left -= dt;
                    if (o.Left <= 0 || hour >= 21.6 || hour < r.Wake || !CityPlaces.Open(o.Place.Kind, hour))
                        if (!StartWalk(r, o.Place.DoorI, o.Place.DoorJ, r.Home.Place, false, Resident.Coming)) GoIndoors(r);
                    return;
                default:
                    if (o.Walk.Step(dt, CityPace, MayCross)) GoIndoors(r);
                    return;
            }
        }

        // those who are no longer accounts are forgotten
        void ForgetResidents(Dictionary<string, Presence> presence)
        {
            if (residents.Count == 0) return;
            foreach (string account in new List<string>(residents.Keys))
                if (!presence.ContainsKey(account)) residents.Remove(account);
        }

        /// <summary>The people who are walking in the street while their accounts are closed.</summary>
        List<Npc> ResidentsWalking()
        {
            List<Npc> list = new List<Npc>();
            foreach (Resident r in residents.Values) if (r.Mode == Resident.Going || r.Mode == Resident.Coming) list.Add(r.Body);
            return list;
        }

        // the people of closed accounts who are inside a building of the city (or in their flat)
        void ResidentGuests(InteriorKind kind, int variant, List<RoomGuest> into)
        {
            foreach (Resident r in residents.Values)
            {
                bool inPlace = r.Mode == Resident.There && r.Body.Out.Place.Kind == kind && r.Body.Out.Place.Variant == variant;
                bool inFlat = r.Mode == Resident.AtHome && kind == InteriorKind.Home && r.Home.Key == variant && Hour >= r.Wake && Hour < r.Bed;
                if (!inPlace && !inFlat) continue;
                RoomGuest g = new RoomGuest(); g.Name = r.Account; g.Style = r.Body.Style; g.Since = inPlace ? r.Body.Out.Since : 30;
                into.Add(g);
            }
        }

        /// <summary>Puts the people of closed accounts right again after the city has been made anew: their homes are checked, and whoever was outside goes in.</summary>
        void ResetResidents()
        {
            flats = null;
            foreach (Resident r in residents.Values)
            {
                r.Home = HomeFor(r.Account) ?? r.Home;
                GoIndoors(r);
            }
        }
    }
}
