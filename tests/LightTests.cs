// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
// Checks of the light engine's rules: brightness of every shape, steps, reach, turning, when a light is on, the lights of the built-in assets, lights as text. No drawing, no window.
using System;
using System.Collections.Generic;
using System.Linq;
using ClaudeTogether;

static class LightTests
{
    static AssetLight Random_(Random r)
    {
        AssetLight l = new AssetLight();
        l.Shape = (LightShape)r.Next(4);
        l.CoreRadius = r.Next(0, 20); l.OuterRadius = l.CoreRadius + r.Next(1, 80);
        l.Falloff = 0.3 + r.NextDouble() * 3; l.ConeAngle = 10 + r.Next(0, 170); l.Steps = r.Next(0, 9); l.Strength = r.NextDouble();
        l.Flicker = r.NextDouble(); l.SourceI = r.Next(-30, 30); l.SourceJ = r.Next(-30, 30); l.SourceZ = r.Next(0, 60);
        l.Color = r.Next(0, 0x1000000); l.Dir = (ViewDir)r.Next(4); l.When = (LightWhen)r.Next(4);
        return l;
    }

    public static void Run(Action<bool, string> Check)
    {
        Random rng = new Random(81);
        // brightness: always 0..1, full in the core, nothing beyond the outer radius, never brighter further from the source (point and area), steps give at most that many bands
        bool range = true, core = true, outer = true, mono = true, bands = true; string why = "";
        for (int n = 0; n < 400; n++)
        {
            AssetLight l = Random_(rng);
            ViewDir dir = l.Dir;
            HashSet<int> levels = new HashSet<int>();
            for (int k = 0; k < 120; k++)
            {
                double wi = rng.NextDouble() * 200 - 100, wj = rng.NextDouble() * 200 - 100;
                double v = LightMath.Intensity(l, wi, wj, dir);
                if (!(v >= 0 && v <= 1)) { range = false; why = "range " + v; }
                double d = l.Shape == LightShape.Area ? Math.Max(Math.Abs(wi), Math.Abs(wj)) : Math.Sqrt(wi * wi + wj * wj);
                if (d >= l.OuterRadius && v != 0) { outer = false; why = "beyond outer " + v; }
                if (d <= l.CoreRadius && l.Shape != LightShape.Cone && v != 1) { core = false; why = "core " + v + " shape " + l.Shape; }
                if (v > 0 && l.Steps > 0) levels.Add((int)Math.Round(v * l.Steps * 1000));
            }
            if (l.Steps > 0 && levels.Count > l.Steps) { bands = false; why = "steps " + l.Steps + " levels " + levels.Count; }
            if (l.Shape != LightShape.Cone)
            {
                double prev = 2;
                for (double d = 0; d < l.OuterRadius + 10; d += 0.5) { double v = LightMath.Intensity(l, d, 0, dir); if (v > prev + 1e-9) { mono = false; why = "not monotonic " + l.Shape; } prev = v; }
            }
        }
        Check(range && outer && core, "light: brightness is between 0 and 1, full in the core, nothing beyond the outer radius " + why);
        Check(mono && bands, "light: a point or area light is never brighter further out, steps give at most that many bands " + why);

        // a cone: nothing behind, symmetric about its axis, brightest on the axis
        bool cone = true; string coneWhy = "";
        foreach (ViewDir dir in new[] { ViewDir.PlusI, ViewDir.PlusJ, ViewDir.MinusI, ViewDir.MinusJ })
        {
            AssetLight l = new AssetLight(); l.Shape = LightShape.Cone; l.ConeAngle = 50; l.CoreRadius = 2; l.OuterRadius = 60; l.Steps = 0;
            double di, dj; LightMath.DirVector(dir, out di, out dj);
            double ahead = LightMath.Intensity(l, di * 20, dj * 20, dir), behind = LightMath.Intensity(l, -di * 20, -dj * 20, dir), side = LightMath.Intensity(l, dj * 20, -di * 20, dir);
            double a1 = LightMath.Intensity(l, di * 20 + dj * 6, dj * 20 - di * 6, dir), a2 = LightMath.Intensity(l, di * 20 - dj * 6, dj * 20 + di * 6, dir);
            if (!(ahead > 0.3 && behind == 0 && side == 0 && Math.Abs(a1 - a2) < 1e-9 && a1 <= ahead + 1e-9)) { cone = false; coneWhy = "dir " + dir + " ahead " + ahead + " behind " + behind + " side " + side; }
        }
        Check(cone, "light: a cone shines ahead, not behind or to the side, and is the same on both sides of its axis " + coneWhy);

        // reach: nothing is lit outside the box the stamp is made in
        bool reach = true; string reachWhy = "";
        for (int n = 0; n < 150 && reach; n++)
        {
            AssetLight l = Random_(rng);
            int hw, hh; LightMath.Reach(l, out hw, out hh);
            for (int y = -hh - 6; y <= hh + 6 && reach; y++)
                for (int x = -hw - 6; x <= hw + 6; x++)
                {
                    if (Math.Abs(x) <= hw && Math.Abs(y) <= hh) continue;
                    double wi, wj; LightMath.ScreenToGround(x, y, out wi, out wj);
                    if (LightMath.Intensity(l, wi, wj, l.Dir) > 0) { reach = false; reachWhy = "lit outside " + x + "," + y + " " + l.Shape + " outer " + l.OuterRadius; break; }
                }
        }
        Check(reach, "light: nothing is lit outside the box a light's picture is made in " + reachWhy);

        // turning and screen/ground
        bool turning = true;
        foreach (ViewDir d in new[] { ViewDir.PlusI, ViewDir.PlusJ, ViewDir.MinusI, ViewDir.MinusJ })
            for (int k = 0; k < 8; k++)
            {
                double di, dj, ti, tj, ei, ej;
                LightMath.DirVector(d, out di, out dj); LightMath.Turn(di, dj, k, out ti, out tj);
                LightMath.DirVector(LightMath.Turn(d, k), out ei, out ej);
                if (Math.Abs(ti - ei) > 1e-9 || Math.Abs(tj - ej) > 1e-9) turning = false;
                if (LightMath.Turn(LightMath.Turn(d, k), -k) != d) turning = false;
            }
        for (int k = 0; k < 200; k++)
        {
            double wi = rng.NextDouble() * 100 - 50, wj = rng.NextDouble() * 100 - 50, dx, dy, bi, bj;
            LightMath.GroundToScreen(wi, wj, out dx, out dy); LightMath.ScreenToGround(dx, dy, out bi, out bj);
            if (Math.Abs(bi - wi) > 1e-9 || Math.Abs(bj - wj) > 1e-9) turning = false;
        }
        Check(turning, "light: directions and places turn by quarter turns, ground and screen offsets convert back and forth");

        // when a light is on, flicker
        bool on = LightMath.On(LightWhen.Always, 1.0, false) && LightMath.On(LightWhen.Night, 0.2, false) && !LightMath.On(LightWhen.Night, 0.9, false) && LightMath.On(LightWhen.Dark, 0.1, false) && !LightMath.On(LightWhen.Dark, 0.5, false)
            && LightMath.On(LightWhen.Braking, 1.0, true) && !LightMath.On(LightWhen.Braking, 0.1, false);
        bool flick = true;
        for (int k = 0; k < 500; k++) { long ms = rng.Next(0, 1000000); double f = rng.NextDouble(); double v = LightMath.Flicker(f, ms, 5); if (!(v >= 1 - f - 1e-9 && v <= 1) || v != LightMath.Flicker(f, ms, 5)) flick = false; }
        flick = flick && LightMath.Flicker(0, 12345, 1) == 1;
        Check(on && flick, "light: lights are on at night, in the dark, always or while braking; a flicker stays within its depth and is the same for the same time");

        // the lights of the built-in assets
        AssetRegistry reg = AssetRegistry.Current;
        AssetDef lamp = reg.Prop(1);
        bool builtins = lamp != null && lamp.Lights.Count >= 3 && lamp.Lights.All(delegate(AssetLight l) { return l.When == LightWhen.Night; });
        string bwhy = "";
        for (int kind = 0; kind < 13; kind++)
        {
            AssetDef car = reg.Car(kind);
            if (car == null) { builtins = false; bwhy += "no car " + kind + "; "; continue; }
            int cones = car.Lights.Count(delegate(AssetLight l) { return l.Shape == LightShape.Cone && l.Dir == ViewDir.PlusI && l.When == LightWhen.Night; });
            int tails = car.Lights.Count(delegate(AssetLight l) { return l.When == LightWhen.Braking; });
            if (cones != 2 || tails != 2) { builtins = false; bwhy += "car " + kind + " cones " + cones + " tails " + tails + "; "; }
            if ((kind == 4 || kind == 11) && !car.Lights.Any(delegate(AssetLight l) { return l.When == LightWhen.Always; })) { builtins = false; bwhy += "no flash on " + kind + "; "; }
        }
        bool valid = true;
        foreach (AssetDef d in reg.All(true))
            foreach (AssetIssue i in reg.Validate(d)) if (i.Error && i.Code.StartsWith("light.")) { valid = false; bwhy += d.Id + " " + i.Code + "; "; }
        Check(builtins && valid, "light: the street lamp has its glow and pool, every car has two headlight cones and two brake lights, police car and ambulance a flash, every light of every asset meets the rules " + bwhy);

        // lights as text: every light written and read again is the same light; garbage is refused without an exception
        bool roundTrip = true; string rtWhy = "";
        for (int n = 0; n < 300; n++)
        {
            AssetDef d = new AssetDef();
            int count = rng.Next(0, 4);
            for (int k = 0; k < count; k++) { AssetLight l = Random_(rng); d.Lights.Add(l); }
            d.Quantize();
            string text = AssetEditing.LightsText(d);
            List<AssetLight> back; string w;
            if (!AssetEditing.ParseLights(text, out back, out w)) { roundTrip = false; rtWhy = "parse failed: " + w + " in " + text; continue; }
            AssetDef e = new AssetDef(); e.Lights = back; e.Quantize();
            if (AssetEditing.LightsText(e) != text || back.Count != d.Lights.Count) { roundTrip = false; rtWhy = "differs: " + text; }
        }
        Check(roundTrip, "light: lights written as text and read again are the same lights " + rtWhy);
        bool refused = true;
        string[] garbage = { "shape=blob", "src=1,2", "src=a,b,c", "color=XYZ", "core=abc", "steps=1.5", "dir=up", "when=sometimes", "whatever", "=5", "shape=cone core=1 outer=zz", "nope=1" };
        foreach (string g in garbage) { List<AssetLight> o; string w; if (AssetEditing.ParseLights(g, out o, out w) || w.Length == 0) refused = false; }
        for (int k = 0; k < 400; k++)
        {
            char[] chars = new char[rng.Next(0, 60)];
            for (int c = 0; c < chars.Length; c++) chars[c] = "abcdefghijklmnopqrstuvwxyz =,.;-#0123456789\n"[rng.Next(44)];
            try { List<AssetLight> o; string w; AssetEditing.ParseLights(new string(chars), out o, out w); } catch (Exception) { refused = false; }
        }
        Check(refused, "light: words that are not lights are refused with a reason, and random text never throws");

        // editing an asset's lights through the same words as the command line and the window, and the rules refuse bad ones
        AssetDef draft = reg.Get("prop.street.bench").Clone();
        string aw;
        bool set = AssetEditing.Apply(draft, "lights", "shape=area src=0,0,10 color=FF0000 core=4 outer=20 steps=3 strength=0.5 when=always", out aw) && draft.Lights.Count == 1 && draft.Lights[0].Shape == LightShape.Area && draft.Lights[0].Color == 0xFF0000 && AssetEditing.Read(draft, "lights").StartsWith("shape=area");
        bool noError = !reg.Validate(draft).Any(delegate(AssetIssue i) { return i.Code.StartsWith("light."); });
        draft.Lights[0].OuterRadius = 2;                                       // smaller than the core: refused by the rules
        bool badRefused = reg.Validate(draft).Any(delegate(AssetIssue i) { return i.Error && i.Code == "light.radius"; });
        draft.Lights[0].OuterRadius = 20; draft.Lights[0].Strength = 1.5;
        bool badStrength = reg.Validate(draft).Any(delegate(AssetIssue i) { return i.Error && i.Code == "light.strength"; });
        Check(set && noError && badRefused && badStrength, "light: an asset's lights are set from text; a core bigger than the outer radius or a strength above 1 breaks a rule");
    }
}
