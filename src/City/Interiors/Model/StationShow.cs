// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>One train at a platform track: where its near end is, how far the doors are open, and which run of the day it is.</summary>
    struct StationTrain
    {
        public bool Here;                       // somewhere in sight or about to be
        public double I;                        // the left end of the train, tiles along the platform
        public double Doors;                    // 0 shut, 1 open
        public bool Boarding;                   // doors fully open: people may get on and off
        public int Run;                         // counts the trains of this track
        public int Destination;                 // which of the six places it goes to
    }

    /// <summary>One line of the departure board.</summary>
    struct StationRow
    {
        public int Track, Destination;
        public double Wait;                     // seconds until it leaves
        public bool Boarding;
    }

    /// <summary>
    /// The trains of the station: a train comes to each of the two tracks every eighty seconds, the two tracks half a round apart. All of it is a pure function of the seconds
    /// the building has lived, so the board, the platforms and the people agree. Trains run from five in the morning until half past midnight.
    /// </summary>
    static class StationShow
    {
        public const double Period = 80, In = 10, DoorsOpenAt = 11.5, DoorsShutAt = 35, Out = 38, Gone = 48;
        public const int Cars = 4;
        public const double CarLen = 6.4, CarGap = 0.3, StopI = 4.9, Travel = 40;
        public const double TrainLen = Cars * CarLen + (Cars - 1) * CarGap;

        /// <summary>The places the trains go to; plain words, no real town.</summary>
        public static readonly string[] Places = { "NORTH", "AIRPORT", "SEASIDE", "UNIVERSITY", "OLD TOWN", "HARBOUR" };

        public static bool Running(double hour) { double h = hour % 24; if (h < 0) h += 24; return h >= 5.0 || h < 0.5; }

        static double Offset(int track) { return track * Period / 2; }

        static int Dest(int track, int run) { int d = (run * 2 + track * 3) % Places.Length; return d < 0 ? d + Places.Length : d; }

        /// <summary>Where the train of a track is at a moment. The track nearer the far wall (0) is run right to left, the other left to right.</summary>
        public static StationTrain Train(int track, double time, double hour)
        {
            StationTrain t = new StationTrain();
            double s = time - Offset(track);
            int run = (int)Math.Floor(s / Period);
            double p = s - run * Period;
            t.Run = run; t.Destination = Dest(track, run);
            if (p >= Gone || !Running(hour - p / 3600.0)) return t;
            t.Here = true;
            double away = 0;                                  // how far short of the stop (or beyond it)
            if (p < In) { double u = 1 - p / In; away = Travel * u * u; }
            else if (p > Out) { double u = (p - Out) / (Gone - Out); away = -Travel * u * u; }
            t.I = track == 0 ? StopI + away : StopI - away;
            if (p >= DoorsOpenAt && p < DoorsShutAt) t.Doors = Math.Min(1, Math.Min((p - DoorsOpenAt) / 1.2, (DoorsShutAt - p) / 1.2));
            t.Boarding = t.Doors >= 0.999;
            return t;
        }

        /// <summary>Where door n (0 to 7) of a train that stands at the platform is, tiles along it.</summary>
        public static double DoorI(int n) { return StopI + (n / 2) * (CarLen + CarGap) + (n % 2 == 0 ? 1.7 : 4.7); }
        public const int Doors = Cars * 2;

        /// <summary>The next departures, soonest first.</summary>
        public static List<StationRow> Board(double time, double hour, int rows)
        {
            List<StationRow> list = new List<StationRow>();
            for (int track = 0; track < 2; track++)
            {
                int first = (int)Math.Floor((time - Offset(track) - Out) / Period) + 1;
                for (int run = first; run < first + rows; run++)
                {
                    StationRow r = new StationRow();
                    r.Track = track; r.Destination = Dest(track, run);
                    r.Wait = Offset(track) + run * Period + Out - time;
                    double p = time - Offset(track) - run * Period;
                    r.Boarding = p >= DoorsOpenAt && p < DoorsShutAt;
                    if (Running(hour + (r.Wait - Out) / 3600.0)) list.Add(r);
                }
            }
            list.Sort(delegate(StationRow a, StationRow b) { return a.Wait.CompareTo(b.Wait); });
            if (list.Count > rows) list.RemoveRange(rows, list.Count - rows);
            return list;
        }

        /// <summary>The time of day of a departure, "07:42".</summary>
        public static string Clock(double hour, double wait)
        {
            double h = (hour + wait / 3600.0) % 24; if (h < 0) h += 24;
            int m = (int)Math.Round(h * 60) % (24 * 60);
            return (m / 60).ToString("00") + ":" + (m % 60).ToString("00");
        }

        /// <summary>True while lift k (of six) stands open on both floors' side.</summary>
        public static bool LiftOpen(int k, double time) { double p = (time + k * 3.7) % 11.0; return p < 4.0; }
    }
}
