// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>A worker who is out: on the way to a place of the city, inside it, or on the way back.</summary>
    sealed class Outing
    {
        public const int ToDoor = 0, Going = 1, There = 2, Returning = 3;
        public CityPlace Place;
        public int Phase;
        public CityStroller Walk;           // on the way (going or returning)
        public double Left, Since;          // seconds still to stay there, and seconds already there
        public bool Hurry;                  // the work calls: it runs
        public bool ForPrayer;
        internal Spot Door;                 // where it steps out of the office
    }

    // The workers go out: a free worker now and then leaves by the front door, walks to a shop, the library, the sports hall, the mall or the bank (at a call to
    // prayer, perhaps the mosque), stays a while and walks back. A worker whose account gets busy comes back at once, running.
    sealed partial class Crowd
    {
        public const double CityPace = 0.95, CityRun = 1.9;     // tiles per second in the street
        /// <summary>The chance that the next thing a free worker does is going out (0 keeps everybody in).</summary>
        public double OutingChance = 0.15;
        public int MaxOutings = 2;
        /// <summary>Whether the cars of the streets along an axis are held for so many seconds more (the lights of the city); null lets everybody cross.</summary>
        public Func<int, double, bool> MayCross;
        public int OutingsMade;

        Random outRng;
        Random OutRng { get { if (outRng == null) outRng = new Random(rngSeedForStaff * 31 + 5); return outRng; } }

        bool OutingsOn { get { return upperLayout != null && ClockSet && entrance != null; } }

        public int OutCount { get { int c = 0; foreach (Npc n in Npcs) if (n.Out != null) c++; return c; } }

        bool MayStartOuting(Npc n)
        {
            if (n.Repairman || n.Helper || n.Cleaner || n.Courier || n.Leaving || n.Out != null || n.Meeting != null || n.Riding) return false;
            if (n.Praying || n.Delivery || n.Lunching || n.HasCue || n.HasTray || n.HasFood || n.HasDoc || n.Queueing) return false;
            return !Orders.Exists(delegate(Order q) { return q.Account == n.Account; });
        }

        // somewhere that is open now: a shop most often, among the nearest of its kind
        CityPlace PickPlace()
        {
            InteriorKind[] kinds = { InteriorKind.Market, InteriorKind.Library, InteriorKind.Mall, InteriorKind.Gym, InteriorKind.Bank };
            double[] w = { 3.0, 2.0, 2.0, 1.5, 0.6 };
            double total = 0;
            List<CityPlace>[] places = new List<CityPlace>[kinds.Length];
            for (int k = 0; k < kinds.Length; k++)
            {
                if (CityPlaces.Open(kinds[k], Hour)) places[k] = CityPlaces.Of(kinds[k]);
                if (places[k] == null || places[k].Count == 0) w[k] = 0;
                total += w[k];
            }
            if (total <= 0) return null;
            double roll = OutRng.NextDouble() * total;
            for (int k = 0; k < kinds.Length; k++)
            {
                if (w[k] <= 0) continue;
                roll -= w[k];
                if (roll <= 0) return places[k][OutRng.Next(Math.Min(3, places[k].Count))];
            }
            return null;
        }

        bool StartOuting(Npc n, CityPlace place, bool prayer)
        {
            if (place == null || entrance == null) return false;
            Outing o = new Outing();
            o.Place = place; o.ForPrayer = prayer;
            o.Door = Dyn(0, entrance.X, entrance.Y, entrance.X + 0.5, entrance.Y + 0.2, Facing.Up, Pose.Stand);
            n.Plan.Clear();
            n.Dozing = false;
            n.WantsTalk = false;
            n.Out = o;
            if (!GoTo(n, o.Door)) { n.Out = null; return false; }
            return true;
        }

        /// <summary>Sends the worker of an account out to the nearest place of a kind (for tests and screenshots).</summary>
        public bool SendOut(string account, InteriorKind kind)
        {
            Npc n = Find(account);
            if (n == null || !OutingsOn || !MayStartOuting(n)) return false;
            List<CityPlace> places = CityPlaces.Of(kind);
            return places.Count > 0 && StartOuting(n, places[0], false);
        }

        /// <summary>One moment of a worker that is going out and has no way left to walk in the office. False when the outing is off.</summary>
        bool StepOuting(Npc n, double seconds)
        {
            Outing o = n.Out;
            bool busy = n.Presence == Presence.Busy;
            if (o.Phase == Outing.ToDoor)
            {
                if (n.At != o.Door) { n.Out = null; return false; }                 // never got to the door
                List<double[]> way = CityRoute.Find(CityPlaces.OfficeI, CityPlaces.OfficeJ, o.Place.DoorI, o.Place.DoorJ);
                if (way == null) { n.Out = null; return false; }
                way.Insert(0, new[] { CityPlaces.OfficeI, CityPlaces.OfficeJ + 0.9 });                  // out of the door and down the path
                n.Outside = true; n.Walking = false; n.At = null;
                o.Walk = new CityStroller(CityPlaces.OfficeI, CityPlaces.OfficeJ, way);
                o.Phase = Outing.Going;
                OutingsMade++;
                return true;
            }
            if (busy) o.Hurry = true;
            double speed = o.Hurry ? CityRun : CityPace;
            if (o.Phase == Outing.Going)
            {
                if (busy) { TurnBack(n, o.Walk.I, o.Walk.J); return true; }
                if (o.Walk.Step(seconds, speed, MayCross))
                {
                    o.Phase = Outing.There;
                    o.Since = 0;
                    o.Left = o.ForPrayer ? Between(200, 300) : Between(150, 380);
                }
                return true;
            }
            if (o.Phase == Outing.There)
            {
                o.Since += seconds; o.Left -= seconds;
                if (busy || o.Left <= 0) TurnBack(n, o.Place.DoorI, o.Place.DoorJ);
                return true;
            }
            if (o.Walk.Step(seconds, speed, MayCross)) ComeHome(n);
            return true;
        }

        void TurnBack(Npc n, double i, double j)
        {
            Outing o = n.Out;
            List<double[]> way = CityRoute.Find(i, j, CityPlaces.OfficeI, CityPlaces.OfficeJ + 0.9);
            if (way == null) { ComeHome(n); return; }
            way.Add(new[] { CityPlaces.OfficeI, CityPlaces.OfficeJ });
            double walked = o.Walk != null ? o.Walk.Walked : 0;
            o.Walk = new CityStroller(i, j, way);
            o.Walk.Walked = walked;
            o.Phase = Outing.Returning;
        }

        // back in by the front door
        void ComeHome(Npc n)
        {
            n.Out = null;
            n.Outside = false;
            n.Level = 0;
            n.X = entrance.X + 0.5; n.Y = entrance.Y + 0.4;
            n.Face = Facing.Down;
            n.At = null; n.Goal = null; n.Way = null; n.Walking = false; n.Pose = Pose.Stand;
            n.Wait = 0;
            n.Plan.Clear();
            n.OutAgain = Time + Between(600, 1500);
        }

        /// <summary>Brings everybody who is out back in at once (the city has been made anew).</summary>
        public void EndOutings()
        {
            ResetResidents();
            foreach (Npc n in Npcs.ToArray())
                if (n.Out != null) { if (n.Outside) ComeHome(n); else n.Out = null; }
        }

        /// <summary>The workers who are in the street, going somewhere or coming back.</summary>
        public List<Npc> Travellers()
        {
            List<Npc> list = Npcs.FindAll(delegate(Npc n) { return n.Out != null && n.Outside && (n.Out.Phase == Outing.Going || n.Out.Phase == Outing.Returning); });
            list.AddRange(ResidentsWalking());
            return list;
        }

        /// <summary>The workers who are inside a building of the city.</summary>
        public List<RoomGuest> GuestsAt(InteriorKind kind, int variant)
        {
            List<RoomGuest> list = new List<RoomGuest>();
            foreach (Npc n in Npcs)
            {
                Outing o = n.Out;
                if (o == null || o.Phase != Outing.There || o.Place.Kind != kind || o.Place.Variant != variant) continue;
                RoomGuest g = new RoomGuest(); g.Name = n.Account; g.Style = n.Style; g.Since = o.Since;
                list.Add(g);
            }
            ResidentGuests(kind, variant, list);
            return list;
        }
    }
}
