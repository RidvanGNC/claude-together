// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>What a flight is doing, as the boards say it.</summary>
    enum FlightStatus { OnTime, CheckIn, Landing, Arrived, Boarding, Closed, Departed }

    /// <summary>One line of the departure boards.</summary>
    sealed class FlightLine
    {
        public int Flight, Gate;                   // the flight of the schedule, and the gate (its stand), from 0
        public string Code, City;
        public double ToDeparture;                 // seconds until it is pushed back
        public double DepartsAt;                   // that moment as seconds of the day
        public FlightStatus Status;
    }

    /// <summary>
    /// The departures of the airport, read from the very schedule the aircraft outside fly by (<see cref="AirTraffic"/>): so the boards, the gates and what is seen
    /// through the windows always agree. The names of the lines are made up.
    /// </summary>
    static class FlightBoard
    {
        static readonly string[] Lines = { "AU", "KM", "ST", "DM", "NV" };
        static readonly string[] Cities = { "ANKARA", "İZMİR", "ANTALYA", "TRABZON", "GAZİANTEP", "VAN" };

        // the gate is shut well before the aircraft is pushed back, and nobody is called to the line shortly before that: whoever goes through is on board before the bridge leaves
        public const double ArrivingFor = 60, Unloading = 8, Closing = 10, LastCall = 16, GoneFor = 40, CheckInFrom = 200;

        /// <summary>When a flight stands at its gate, in seconds from the start of the flight.</summary>
        public static void AtStand(AirTraffic.Flight f, out double from, out double to) { from = f.ParkFrom + 6; to = f.ParkTo - 12; }

        static double Wrap(double t) { t %= AirTraffic.Period; return t < 0 ? t + AirTraffic.Period : t; }

        public static FlightLine Of(AirTraffic.Flight f, double clock)
        {
            double from, to;
            AtStand(f, out from, out to);
            double u = Wrap(clock - f.Start);
            FlightLine line = new FlightLine();
            line.Flight = f.Index; line.Gate = f.Stand;
            line.Code = Lines[f.Airline % Lines.Length] + (101 + f.Index * 14);
            line.City = Cities[f.Index % Cities.Length];
            line.ToDeparture = Wrap(to - u);
            line.DepartsAt = clock + line.ToDeparture;
            if (u >= from && u < to) line.Status = u - from < Unloading ? FlightStatus.Arrived : (to - u > Closing ? FlightStatus.Boarding : FlightStatus.Closed);
            else if (Wrap(u - to) < GoneFor) line.Status = FlightStatus.Departed;
            else if (Wrap(from - u) < ArrivingFor) line.Status = FlightStatus.Landing;
            else line.Status = line.ToDeparture < CheckInFrom ? FlightStatus.CheckIn : FlightStatus.OnTime;
            return line;
        }

        /// <summary>All the flights at a moment (seconds of the day), the next to leave first.</summary>
        public static List<FlightLine> At(double clock)
        {
            List<FlightLine> all = new List<FlightLine>();
            foreach (AirTraffic.Flight f in AirTraffic.Flights) all.Add(Of(f, clock));
            all.Sort(delegate(FlightLine a, FlightLine b) { return a.ToDeparture.CompareTo(b.ToDeparture); });
            return all;
        }
    }

    /// <summary>A line of people before a desk: the places from its head backwards, and who stands in it, the head first.</summary>
    sealed class WaitingLine
    {
        public readonly List<RoomSpot> Places = new List<RoomSpot>();
        public readonly List<RoomPerson> People = new List<RoomPerson>();

        public WaitingLine(params RoomSpot[] places) { Places.AddRange(places); }

        public bool Full { get { return People.Count >= Places.Count; } }
        public RoomPerson Head { get { return People.Count == 0 ? null : People[0]; } }
    }
}
