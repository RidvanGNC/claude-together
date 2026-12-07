// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The hospital inside: pale floors that tell the departments apart (a blue waiting room, marble at the reception, green tiles in the theatre, soft green in the wards), a green
    // line along each corridor, tall windows that show the sky of the hour, charts, a clock and a green cross on the walls, and what moves: the traces on the monitors, the lights
    // of the scanner. The furniture is in WorldArt.HospitalThings.cs.
    static partial class WorldArt
    {
        sealed class HospitalStyle : RoomStyle
        {
            public override Ramp Upper(Interior r) { return Ramp.White; }
            public override Ramp Panel(Interior r) { return Ramp.Sea; }
            public override Ramp Rail(Interior r) { return Ramp.Concrete; }
            public override void Floor(Iso g, Interior r) { HospitalFloor_(g, r); }
            public override void Wall(Iso g, Interior r, WallThing w) { HospitalWallThing(g, w); }
            public override void Live(Px p, Iso g, InteriorLife life, AnimFrame f) { HospitalLive(p, g, life, f); }
            public override bool Moving(List<Item> items, Iso g, InteriorLife life, RoomThing t, Box3 box, AnimFrame f) { return HospitalMoving(items, g, t, box, f); }
            public override Sprite Make(Interior r, RoomThing t) { return MakeHospitalThing(t); }
            public override int Look(RoomPerson q)
            {
                switch (q.Role)
                {
                    case HospitalFloor.Doctor: return Casting.Doctor;
                    case HospitalFloor.Nurse: return Casting.Nurse;
                    case HospitalFloor.Surgeon: return Casting.Surgeon;
                    case HospitalFloor.Orderly: return Casting.Orderly;
                    case HospitalFloor.Paramedic: return Casting.Paramedic;
                    case HospitalFloor.Inpatient: return Casting.Patient;
                    case HospitalFloor.Clerk: case HospitalFloor.Tech: return Casting.Staff;
                    case HospitalFloor.Pharmacist: case HospitalFloor.Barista: return Casting.Assistant;
                    default: return q.Role == HospitalFloor.Patient && q.State != null && q.State.StartsWith("erbed") ? Casting.Patient : 0;
                }
            }
            public override PoseKind Doing(RoomPerson q, long ms, out int frame)
            {
                if (HospitalFloor.Lying(q)) { frame = 0; return PoseKind.Lie; }
                return base.Doing(q, ms, out frame);
            }
            public override int SeatLift(RoomPerson q, PoseKind pose, CharacterLook look)
            {
                if (pose == PoseKind.Lie) return 11;
                return base.SeatLift(q, pose, look);
            }
        }

        // ---------- the floors ----------

        static void HospitalFloor_(Iso g, Interior r)
        {
            BuildingPlan plan = HospitalPlan.Plan;
            g.Top(0, 0, 0, r.W, r.D, C(Ramp.Concrete, 3));
            foreach (int index in plan.RoomsOn(r.Variant))
            {
                PlanRoom h = plan.Rooms[index];
                double w = h.I1 - h.I0, d = h.J1 - h.J0;
                string name = h.Name;
                if (h.Kind == PlanRoomKind.Hall)                                               // the corridor: pale squares and a green line
                {
                    Squares(g, h.I0, h.J0, w, d, 1.0, C(Ramp.Concrete, 3), C(Ramp.White, 2), C(Ramp.Stone, 2));
                    g.Top(h.I0, (h.J0 + h.J1) / 2 - 0.08, 0, w, 0.16, C(Ramp.Green, 1));
                    g.Top(h.I0, (h.J0 + h.J1) / 2 + 0.55, 0, w, 0.1, C(Ramp.Blue, 1));
                }
                else if (name == "Waiting room") { Squares(g, h.I0, h.J0, w, d, 0.75, C(Ramp.Stone, 3), C(Ramp.White, 3), C(Ramp.Stone, 2)); Rug(g, 1.0, 1.4, w - 2.0, d - 2.8, Ramp.Cream, Ramp.Blue); }
                else if (name == "Reception") Squares(g, h.I0, h.J0, w, d, 0.8, C(Ramp.Stone, 3), C(Ramp.White, 3), C(Ramp.Stone, 2));
                else if (name == "Pharmacy") Squares(g, h.I0, h.J0, w, d, 0.5, C(Ramp.White, 3), C(Ramp.Green, 3), C(Ramp.Concrete, 2));
                else if (name == "Cafeteria")
                {
                    g.Top(h.I0, h.J0, 0, w, d, C(Ramp.Wood, 3));
                    for (double j = h.J0; j < h.J1; j += 0.5) g.Line(g.X(h.I0, j), g.Y(h.I0, j, 0), g.X(h.I1, j), g.Y(h.I1, j, 0), C(Ramp.Wood, 2), 1);
                }
                else if (name == "Operating theatre") Squares(g, h.I0, h.J0, w, d, 0.5, C(Ramp.Green, 3), C(Ramp.Sea, 3), C(Ramp.Green, 2));
                else if (name == "Intensive care") Squares(g, h.I0, h.J0, w, d, 0.5, C(Ramp.Blue, 3), C(Ramp.White, 3), C(Ramp.Blue, 2));
                else if (name == "Emergency") { Squares(g, h.I0, h.J0, w, d, 0.5, C(Ramp.White, 3), C(Ramp.Cream, 3), C(Ramp.Concrete, 2)); g.Top(h.I0, h.J0 + 5.6, 0, w, 0.12, C(Ramp.Red, 2)); }
                else if (name == "Radiology") Squares(g, h.I0, h.J0, w, d, 0.5, C(Ramp.Concrete, 3), C(Ramp.White, 2), C(Ramp.Concrete, 2));
                else if (name == "Laboratory") Squares(g, h.I0, h.J0, w, d, 0.5, C(Ramp.White, 3), C(Ramp.Sea, 3), C(Ramp.Sea, 2));
                else if (h.Kind == PlanRoomKind.Ward) { Squares(g, h.I0, h.J0, w, d, 0.75, C(Ramp.Green, 3), C(Ramp.Cream, 3), C(Ramp.Green, 2)); }
                else if (h.Kind == PlanRoomKind.Office) { Squares(g, h.I0, h.J0, w, d, 0.75, C(Ramp.Cream, 3), C(Ramp.White, 3), C(Ramp.Stone, 2)); }
                else Squares(g, h.I0, h.J0, w, d, 0.75, C(Ramp.White, 3), C(Ramp.Concrete, 3), C(Ramp.Concrete, 2));
                if (h.Kind == PlanRoomKind.Stair || h.Kind == PlanRoomKind.Lift) g.Top(h.I0, h.J0, 0, w, d, C(Ramp.Stone, 2));
            }
            if (r.Variant == 0)
            {
                g.Top(r.DoorFrom, r.D - 0.85, 0, r.DoorTo - r.DoorFrom, 0.85, C(Ramp.Blue, 0));            // the mat at the front door
                g.Top(r.DoorFrom + 0.15, r.D - 0.72, 0, r.DoorTo - r.DoorFrom - 0.3, 0.6, C(Ramp.Blue, 1));
            }
        }

        // ---------- the far walls ----------

        static void HospitalWallThing(Iso g, WallThing w)
        {
            Action<double, double, double, double, int> quad = delegate(double a, double b, double z0, double z1, int rgb) { g.Poly(rgb, WallQuad(g, w.North, a, b, z0, z1)); };
            switch (w.Kind)
            {
                case HospitalThing.Window:
                    quad(w.A - 0.1, w.B + 0.1, w.Z0 - 2, w.Z1 + 2, C(Ramp.White, 3));
                    quad(w.A - 0.16, w.B + 0.16, w.Z0 - 4, w.Z0 - 2, C(Ramp.Concrete, 3));
                    break;
                case HospitalThing.Chart:                                            // a board with a chart: bars and a line
                    {
                        quad(w.A - 0.05, w.B + 0.05, w.Z0 - 1, w.Z1 + 1, C(Ramp.Wood, 1));
                        quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.White, 3));
                        double wd = w.B - w.A, ht = w.Z1 - w.Z0;
                        for (int k = 0; k < 5; k++) quad(w.A + wd * (0.1 + k * 0.17), w.A + wd * (0.2 + k * 0.17), w.Z0 + 2, w.Z0 + 2 + ht * (0.2 + 0.14 * ((k * 3 + w.Seed) % 5)), C(k % 2 == 0 ? Ramp.Blue : Ramp.Sea, 2));
                        quad(w.A + 0.05, w.B - 0.05, w.Z1 - 3, w.Z1 - 2, C(Ramp.Red, 2));
                        break;
                    }
                case HospitalThing.Clock:
                    g.Poly(C(Ramp.Dark, 1), Round(g, w, (w.A + w.B) / 2, (w.Z0 + w.Z1) / 2, (w.Z1 - w.Z0) / 2 + 1.5));
                    g.Poly(C(Ramp.White, 3), Round(g, w, (w.A + w.B) / 2, (w.Z0 + w.Z1) / 2, (w.Z1 - w.Z0) / 2));
                    break;
                case HospitalThing.Cross:
                    quad(w.A, w.B, w.Z0, w.Z1, C(Ramp.White, 3));
                    {
                        double wd = w.B - w.A, ht = w.Z1 - w.Z0, ma = (w.A + w.B) / 2, mz = (w.Z0 + w.Z1) / 2;
                        quad(ma - wd * 0.16, ma + wd * 0.16, w.Z0 + ht * 0.14, w.Z1 - ht * 0.14, C(Ramp.Green, 1));
                        quad(w.A + wd * 0.14, w.B - wd * 0.14, mz - ht * 0.16, mz + ht * 0.16, C(Ramp.Green, 1));
                    }
                    break;
            }
        }

        // ---------- what is drawn every picture ----------

        static void HospitalLive(Px p, Iso g, InteriorLife life, AnimFrame f)
        {
            double hour = f.Hour;
            bool night = hour < 6 || hour >= 19.5, dusk = !night && (hour < 7.5 || hour >= 17.5);
            foreach (WallThing w in life.Room.Walls)
            {
                if (w.Kind == HospitalThing.Clock)
                {
                    double mid = (w.A + w.B) / 2, zc = (w.Z0 + w.Z1) / 2, rad = (w.Z1 - w.Z0) / 2;
                    double ma = (f.Hour * 60) % 60 / 60.0 * Math.PI * 2, ha = (f.Hour % 12) / 12.0 * Math.PI * 2;
                    Func<double, double, Point> at = delegate(double s, double z) { return w.North ? g.Pt(s, 0, z) : g.Pt(0, s, z); };
                    Point c = at(mid, zc);
                    Point mh = at(mid + Math.Sin(ma) * rad * 0.8 / 24.0 * (w.North ? 1 : 1), zc + Math.Cos(ma) * rad * 0.8);
                    Point hh = at(mid + Math.Sin(ha) * rad * 0.55 / 24.0, zc + Math.Cos(ha) * rad * 0.55);
                    g.Line(c.X, c.Y, mh.X, mh.Y, C(Ramp.Dark, 1), 1); g.Line(c.X, c.Y, hh.X, hh.Y, C(Ramp.Dark, 1), 1);
                    continue;
                }
                if (w.Kind != HospitalThing.Window) continue;
                Outlook(g, w, hour);
                if (night) continue;
                int shine = dusk ? 0xFFC080 : 0xFFF4C8, strength = dusk ? 22 : 30;
                if (w.North) Glaze(p.G, shine, strength, g.Pt(w.A + 0.2, 0.2, 0), g.Pt(w.B + 0.2, 0.2, 0), g.Pt(w.B + 0.9, 2.4, 0), g.Pt(w.A + 0.9, 2.4, 0));
                else Glaze(p.G, shine, strength, g.Pt(0.2, w.A + 0.2, 0), g.Pt(0.2, w.B + 0.2, 0), g.Pt(2.4, w.B + 0.7, 0), g.Pt(2.4, w.A + 0.7, 0));
            }
        }

        // things drawn anew in every picture: the traces on the monitors, the lights of the scanner and the vending machine at night
        static bool HospitalMoving(List<Item> items, Iso g, RoomThing t, Box3 box, AnimFrame f)
        {
            if (t.Kind != HospitalThing.Monitor && t.Kind != HospitalThing.Scanner && t.Kind != HospitalThing.Vending) return false;
            RoomThing tt = t;
            Sprite s = RoomSprite("hosp" + t.Kind + "_" + t.Seed + "_" + (int)((t.I1 - t.I0) * 24) + "x" + (int)((t.J1 - t.J0) * 24), delegate { return MakeHospitalThing(tt); });
            int sx = g.X(t.I0, t.J0) - s.Ax, sy = g.Y(t.I0, t.J0, 0) - s.Ay;
            bool dim = f.Level < 0.8 || f.Hour < 7 || f.Hour >= 18.5;
            items.Add(Mk(ItemKind.Prop, box, sx - 6, sy - 24, sx + s.Bmp.Width + 6, sy + s.Bmp.Height + 6, delegate(Px p)
            {
                p.G.DrawImageUnscaled(s.Bmp, sx, sy);
                if (tt.Kind == HospitalThing.Monitor)
                {
                    int x = g.X(tt.CI, tt.J0 + 0.1), y = g.Y(tt.CI, tt.J0 + 0.1, tt.Z1 - 4);
                    long ph = f.Ms / 90 + tt.Seed * 7;
                    for (int k = -5; k <= 5; k++)
                    {
                        long at = (ph + k + 20) % 10;
                        int h = at == 3 ? 3 : at == 4 ? -2 : at == 5 ? 1 : 0;
                        p.P(x + k, y - h, 0x6CF08C);
                    }
                }
                else if (tt.Kind == HospitalThing.Scanner)
                {
                    int x = g.X(tt.I0 + 0.9, tt.J1 - 0.9), y = g.Y(tt.I0 + 0.9, tt.J1 - 0.9, 30);
                    bool on = (f.Ms / 500) % 2 == 0;
                    p.R(x, y, 2, 2, on ? 0x58F078 : 0x1A4A24); p.R(x + 4, y + 1, 2, 2, on ? 0x1A2A4A : 0x5898F0);
                }
                else if (dim)
                {
                    int x = g.X(tt.CI, tt.CJ), y = g.Y(tt.CI, tt.CJ, 14);
                    LampGlow(p.G, x, y, 14, 80);
                }
            }));
            return true;
        }
    }
}
