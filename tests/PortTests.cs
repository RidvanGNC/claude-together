// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using ClaudeTogether;

// The cargo port (docs/rework/10, phase 18): the quay on the sea front; one berth where a container ship, a bulk carrier and a tanker take turns; the tugs and the pilot's boat that
// bring them in and see them off, without meeting the ship, each other, the little boats or the lighthouse, and without jumping.
static class PortTests
{
    static string Cap(string s) { return s.Length > 170 ? s.Substring(0, 170) + " ..." : s; }
    static string N(double v) { return v.ToString("0.0"); }

    public static void Run(Action<bool, string> Check0)
    {
        Action<bool, string> Check = delegate(bool ok, string text) { Check0(ok, Cap(text)); };
        Quay(Check);
        Ships(Check);
        Boats(Check);
    }

    static void Quay(Action<bool, string> Check)
    {
        SeaSheet sheet = (SeaSheet)AnnexSheets.Get("sea");
        int masts = 0, arms = 0, bollards = 0;
        string off = "";
        foreach (AnnexThing t in sheet.Things)
        {
            bool port = SeaSheet.OnPort(t.CentreI, t.CentreJ);
            if (t.Kind == AnnexKind.FloodMast) masts++;
            if (t.Kind == AnnexKind.LoadingArm) arms++;
            if (t.Kind == AnnexKind.Bollard && port) bollards++;
            if (port && sheet.GroundAt((int)t.CentreI, (int)t.CentreJ) == AnnexGround.Water && off == "") off = " " + t.Kind;
        }
        Check(masts >= 3 && arms == 1 && bollards >= 5 && off == "", "port: a quay with floodlights, bollards and a loading arm, all on firm ground" + off);
        Check(sheet.GroundAt(SeaSheet.PortI0 + 1, 70) == AnnexGround.Concrete && sheet.GroundAt(SeaSheet.PortI0 - 1, 70) == AnnexGround.Water && sheet.GroundAt(70, SeaSheet.PortJ1 + 1) == AnnexGround.Water, "port: it is built out into the water");
        bool brands = PortShow.Line.Length == PortShow.Lines;
        foreach (string id in PortShow.Line) { Brand b = Brands.Find(id); if (b == null || b.Sector != BrandSector.Shipping || b.Seen == "") brands = false; }
        Check(brands, "port: four made-up shipping lines, each searched for first");
    }

    static void Ships(Action<bool, string> Check)
    {
        string over = "", jump = "", order = "";
        Ship last = new Ship(); long lastN = -1;
        int[] kinds = new int[3];
        int moored = 0, samples = 0;
        const double dt = 0.1;
        for (double t = 0; t < 8 * PortShow.Period; t += dt)
        {
            long n = PortShow.Current(t);
            Ship s = PortShow.At(t);
            samples++;
            if (n != lastN) { lastN = n; kinds[s.Kind]++; last = new Ship(); }
            if (!s.Visible) { last = s; continue; }
            if ((s.I + PortShow.Beam / 2 > SeaSheet.PortI0 - 0.1 || s.J - PortShow.Long / 2 < SeaSheet.Quay + 1) && over == "") over = " " + N(s.I) + "," + N(s.J);
            if (last.Visible && Math.Abs(s.J - last.J) > s.Speed * dt + 0.6 && jump == "") jump = " " + N(last.J) + " to " + N(s.J);
            if (!last.Visible && s.J - PortShow.Long / 2 < AnnexSheets.Get("sea").Size + 4 && jump == "") jump = " appears at " + N(s.J);
            if (s.Moored) { moored++; if (Math.Abs(s.J - PortShow.StopJ) > 1e-6 && order == "") order = " moored at " + N(s.J); }
            if (s.Working && (!s.Moored || s.Ropes < 0.999) && order == "") order = " working with ropes " + N(s.Ropes);
            if (!s.Moored && s.Ropes > 0 && order == "") order = " ropes under way";
            last = s;
        }
        Check(kinds[PortShow.Container] == 4 && kinds[PortShow.Bulk] == 2 && kinds[PortShow.Tanker] == 2, "port: container ships, bulk carriers and tankers take turns (" + kinds[0] + ", " + kinds[1] + ", " + kinds[2] + ")");
        Check(over == "", "port: no ship lies over the quay or the promenade" + over);
        Check(jump == "", "port: ships come from beyond the map and move without jumps" + jump);
        Check(order == "" && moored > samples / 2, "port: ropes first, then the cargo; most of the time a ship lies at the berth" + order);
    }

    static double[] BoxOf(Tug u, int k)
    {
        double length = k == 2 ? 2.0 : PortShow.TugLong, beam = k == 2 ? 1.1 : PortShow.TugBeam;
        double w = u.Heading == 2 ? length : beam, d = u.Heading == 2 ? beam : length;
        return new[] { u.I - w / 2, u.I + w / 2, u.J - d / 2, u.J + d / 2 };
    }

    static bool Meet(double[] a, double[] b) { return a[0] < b[1] - 1e-6 && b[0] < a[1] - 1e-6 && a[2] < b[3] - 1e-6 && b[2] < a[3] - 1e-6; }

    static void Boats(Action<bool, string> Check)
    {
        SeaSheet sheet = (SeaSheet)AnnexSheets.Get("sea");
        double[] light = null;
        foreach (AnnexThing t in sheet.Things) if (t.Kind == AnnexKind.Lighthouse) light = new[] { t.I0, t.I1, t.J0, t.J1 };
        string meet = "", jump = "", never = "";
        Tug[] last = new Tug[PortShow.Tugs];
        bool[] pushed = new bool[PortShow.Tugs], went = new bool[PortShow.Tugs];
        int size = sheet.Size + 4;
        const double dt = 0.1;
        for (double t = 5 * PortShow.Period; t < 8 * PortShow.Period; t += dt)
        {
            Ship s = PortShow.At(t);
            double[] ship = s.Visible ? new[] { s.I - PortShow.Beam / 2, s.I + PortShow.Beam / 2, s.J - PortShow.Long / 2, s.J + PortShow.Long / 2 } : null;
            Tug[] now = new Tug[PortShow.Tugs];
            for (int k = 0; k < PortShow.Tugs; k++)
            {
                Tug u = now[k] = PortShow.TugAt(k, t);
                if (u.Visible)
                {
                    double[] box = BoxOf(u, k);
                    string at = " tug " + k + " at " + N(u.I) + "," + N(u.J) + " t " + N(t % PortShow.Period);
                    if (ship != null && Meet(box, ship) && meet == "") meet = at + " meets the ship";
                    if (Meet(box, light) && meet == "") meet = at + " meets the lighthouse";
                    if (box[1] > SeaSheet.PortI0 && box[2] < SeaSheet.PortJ1 && meet == "") meet = at + " meets the quay";
                    if (box[2] < SeaSheet.Quay && meet == "") meet = at + " on the land";
                    for (int b = 0; b < SeaShow.Boats; b++)
                    {
                        double bi, bj, bob;
                        SeaShow.Boat(b, t, out bi, out bj, out bob);
                        if (Meet(box, new[] { bi - 1.2, bi + 1.2, bj - 0.6, bj + 0.6 }) && meet == "") meet = at + " meets a little boat";
                    }
                    for (int other = 0; other < k; other++) if (now[other].Visible && Meet(box, BoxOf(now[other], other)) && meet == "") meet = at + " meets tug " + other;
                    if (u.Pushing) pushed[k] = true;
                    if (u.Heading == 1) went[k] = true;
                    if (last[k].Visible && Math.Abs(u.I - last[k].I) + Math.Abs(u.J - last[k].J) > 0.7 && jump == "") jump = at + " from " + N(last[k].I) + "," + N(last[k].J);
                    if (!last[k].Visible && t > 5 * PortShow.Period + dt && u.J - 2 < size && jump == "") jump = at + " appears";
                }
                else if (last[k].Visible && last[k].J - 2 < size && jump == "") jump = " tug " + k + " vanishes at " + N(last[k].I) + "," + N(last[k].J);
                last[k] = u;
            }
        }
        for (int k = 0; k < 2; k++) if (!pushed[k] || !went[k]) never += " tug " + k;
        Check(never == "" && went[2], "port: two tugs push the ship and draw off; the pilot's boat comes and goes" + never);
        Check(meet == "", "port: the tugs and the pilot meet nothing" + meet);
        Check(jump == "", "port: they come from beyond the map, go there, and never jump" + jump);
    }
}
