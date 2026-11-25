// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;

namespace ClaudeTogether
{
    // Getting the sprites and the ground ready in the time that is left.
    static partial class WorldArt
    {
        // ---------- getting ready in the time that is left ----------

        sealed class ReadyTask { public double D; public string Key; public Func<Sprite> Make; }

        static List<ReadyTask> readyList;
        static int readyAt, readyStep = int.MinValue;

        static void BuildReadyList()
        {
            List<ReadyTask> list = new List<ReadyTask>();
            HashSet<string> seen = new HashSet<string>();
            for (int bi = CityMap.BiMin; bi <= CityMap.BiMax; bi++)
                for (int bj = CityMap.BjMin; bj <= CityMap.BeachBj; bj++)
                {
                    double d = (bi - 1) * (bi - 1) + (bj - 1) * (bj - 1);
                    CityLot lot = City.Lot(bi, bj);
                    int n = 0;
                    foreach (CityBuilding b in lot.Buildings)
                    {
                        CityBuilding bb = b;
                        ReadyTask rt = new ReadyTask(); rt.D = d; rt.Key = "b" + bi + "_" + bj + "_" + (n++); rt.Make = delegate { return MakeBuilding(bb); };
                        list.Add(rt);
                    }
                    foreach (CityTree tr in lot.Trees)
                    {
                        CityTree tt = tr; string k = "t" + tr.Kind + "_" + tr.Seed % 3;
                        if (seen.Add(k)) { ReadyTask rt = new ReadyTask(); rt.D = d; rt.Key = k; rt.Make = delegate { return MakeTree(tt.Kind, tt.Seed % 3); }; list.Add(rt); }
                    }
                    foreach (CityProp pr in lot.Props)
                    {
                        if (pr.Kind == 11) continue;
                        CityProp pp = pr; string k = "p" + pr.Kind + "_" + pr.Seed % PV(pr.Kind);
                        if (seen.Add(k)) { ReadyTask rt = new ReadyTask(); rt.D = d; rt.Key = k; rt.Make = delegate { return MakeProp(pp.Kind, pp.Seed % PV(pp.Kind)); }; list.Add(rt); }
                    }
                }
            for (int a0 = 0; a0 < 3; a0++)
                for (int a1 = 0; a1 < 3; a1++)
                {
                    int x0 = a0, x1 = a1;
                    ReadyTask rt = new ReadyTask(); rt.D = 0.1; rt.Key = "tl" + a0 + "_" + a1; rt.Make = delegate { return MakeLightPole(x0, x1); };
                    list.Add(rt);
                }
            { ReadyTask rt = new ReadyTask(); rt.D = 0.2; rt.Key = "truck"; rt.Make = delegate { return MakeTruckBody(); }; list.Add(rt); }
            for (int kind = 0; kind < CarLen.Length; kind++)
                for (int style = 0; style < StylesFor(kind); style++)
                    for (int axis = 0; axis < 2; axis++)
                        for (int dir = -1; dir <= 1; dir += 2)
                        {
                            int kk = kind, ss = style, aa = axis, dd = dir;
                            ReadyTask rt = new ReadyTask(); rt.D = 0.3 + kind; rt.Key = CarKey(kind, style, axis, dir, false, false); rt.Make = delegate { return MakeCar(kk, ss, aa, dd, false, false); };
                            list.Add(rt);
                        }
            list.Sort(delegate(ReadyTask x, ReadyTask y) { return x.D.CompareTo(y.D); });
            readyList = list;
        }

        /// <summary>
        /// Called now and then while the office is on the screen: gets the ground and the sprites of the city ready for the light of this time of day,
        /// a few milliseconds at a time, the nearest to our office first. Going out then shows the city at once, and the light changing every quarter
        /// of an hour costs no picture more than a few milliseconds.
        /// </summary>
        public static void GetReady(double hour, double level, double warmth, int ms)
        {
            Pal.Level = level; Pal.Warmth = warmth;
            int step = (int)(hour * 4.0);
            if (step != cacheStep) cacheStep = step;
            frameWatch.Reset(); frameWatch.Start();
            if (!EnsureChunks(ms, false, 1)) return;
            if (readyList == null) BuildReadyList();
            if (readyStep != cacheStep) { readyStep = cacheStep; readyAt = 0; }
            while (readyAt < readyList.Count && frameWatch.ElapsedMilliseconds < ms)
            {
                ReadyTask rt = readyList[readyAt++];
                GetSprite(rt.Key, rt.Make, true);
            }
        }
    }
}
