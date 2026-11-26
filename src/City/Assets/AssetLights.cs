// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// The lights the built-in assets are made with. A car's lights are in the car's own frame: i along its length (forward is +i), j to its side; the picture turns them with the car.
    /// A light that is not part of an asset (the signal lamps of the traffic lights, the flash of a police car) is made here too, so every light of the city is one kind of thing.
    /// </summary>
    static class AssetLights
    {
        /// <summary>The length of every kind of car in pixels (the lights, the pictures and the boxes all read it).</summary>
        public static readonly double[] CarLen = { 32.4, 28.8, 36.0, 32.4, 33.6, 72.0, 42.0, 30.0, 34.0, 36.0, 25.0, 36.0, 50.0 };

        static AssetLight Make(LightShape shape, double si, double sj, double sz, int color, double core, double outer, double strength, int steps, LightWhen when)
        {
            AssetLight l = new AssetLight();
            l.Shape = shape; l.SourceI = si; l.SourceJ = sj; l.SourceZ = sz; l.Color = color; l.CoreRadius = core; l.OuterRadius = outer; l.Strength = strength; l.Steps = steps; l.When = when;
            l.Dir = ViewDir.PlusI;
            return l;
        }

        /// <summary>The lights of a built-in asset of the given table and number (empty for most).</summary>
        public static List<AssetLight> Defaults(string table, int kind)
        {
            List<AssetLight> l = new List<AssetLight>();
            if (table == "prop" && kind == 1)
            {
                // a street lamp: the glow round the lamp, and a pool of light on the pavement below
                l.Add(Make(LightShape.Point, 11.3, 0, 49, 0xFFF0B8, 2, 10, 0.55, 0, LightWhen.Night));
                l.Add(Make(LightShape.Point, 11.3, 0, 49, 0xFFF0B8, 2, 20, 0.18, 0, LightWhen.Night));
                l.Add(Make(LightShape.Point, 14.25, 2.95, 0, 0xFFF0B8, 6, 27, 0.14, 4, LightWhen.Night));
            }
            if (table == "building" && kind == 26)
            {
                // the terminal: floodlights on the apron behind it, by the stands (its front looks at the wall)
                foreach (double i in new[] { 5.0, 14.0, 23.0 })
                {
                    AssetLight pool = Make(LightShape.Point, i * 24, -2.2 * 24, 0, 0xFFE3A0, 24, 80, 0.2, 5, LightWhen.Night);
                    l.Add(pool);
                }
            }
            if (table == "building" && kind == 29)
            {
                // the lamps under the canopy of the main lobby light the way in (pixels from the back corner of the lobby)
                double front = (Airport.FaceJ + 36) * 24;
                foreach (double i in new[] { 60.0, 156.0, 252.0, 348.0, 444.0 }) l.Add(Make(LightShape.Point, i, front + 30, 0, 0xFFE3A0, 18, 52, 0.17, 5, LightWhen.Night));
                foreach (double i in new[] { 72.0, 168.0, 264.0, 360.0, 456.0 }) l.Add(Make(LightShape.Point, i, front + 33, 50, 0xFFF0C8, 1, 8, 0.4, 0, LightWhen.Night));
            }
            if (table == "prop" && kind == CityMap.BufferKind) l.Add(Make(LightShape.Point, 5, 0, 16, 0xFF4A3A, 1, 7, 0.6, 0, LightWhen.Night));
            if (table == "prop" && kind == CityMap.CheckpointKind) { l.Add(Make(LightShape.Point, -37, -1, 31, 0x4A8CFF, 1, 9, 0.6, 0, LightWhen.Night)); l.Add(Make(LightShape.Point, -37, 14, 0, 0xFFF0C8, 6, 24, 0.22, 4, LightWhen.Night)); }
            if (table == "prop" && kind == CityMap.GateKind) foreach (double i in new[] { -44.5, 44.5 }) l.Add(Make(LightShape.Point, i, 2, 35, 0xFF5A4A, 1, 8, 0.6, 0, LightWhen.Night));
            if (table == "prop" && kind == CityMap.BusStopKind) { l.Add(Make(LightShape.Point, -3, 0, 22, 0xE8F4FF, 3, 16, 0.4, 0, LightWhen.Night)); l.Add(Make(LightShape.Area, -3, 4, 0, 0xE8F4FF, 12, 34, 0.2, 4, LightWhen.Night)); }
            if (table == "building" && kind == 27) l.Add(Make(LightShape.Point, 24, 24, 95, 0xFF5A4A, 1, 9, 0.7, 0, LightWhen.Night));      // the red lamp on the mast of the tower
            if (table == "aircraft")
            {
                double span = kind == 0 ? 39 : 34, back = kind == 0 ? -40 : -33, nose = kind == 0 ? 40 : 30;
                l.Add(Make(LightShape.Point, kind == 0 ? -12 : 1, -span, kind == 0 ? 9.5 : 14, 0xFF3020, 1, 7, 0.6, 0, LightWhen.Night));         // the red light on the left wing tip
                l.Add(Make(LightShape.Point, kind == 0 ? -12 : 1, span, kind == 0 ? 9.5 : 14, 0x30FF70, 1, 7, 0.6, 0, LightWhen.Night));          // the green one on the right
                AssetLight strobe = Make(LightShape.Point, back, 0, kind == 0 ? 30 : 24, 0xFFFFFF, 1, 8, 0.7, 0, LightWhen.Night); strobe.Flicker = 0.85; l.Add(strobe);       // the white strobe on the tail
                AssetLight beacon = Make(LightShape.Point, 0, 0, 14.5, 0xFF3020, 1, 6, 0.7, 0, LightWhen.Night); beacon.Flicker = 0.9; l.Add(beacon);                          // the beacon on top
                AssetLight landing = Make(LightShape.Cone, nose, 0, 6, 0xFFF3C0, 3, 70, 0.3, 5, LightWhen.Night); landing.ConeAngle = 24; l.Add(landing);                      // the landing light
            }
            if (table == "car")
            {
                double hl = CarLen[kind] / 2, hw = kind == 5 ? 8.65 : (kind == 12 ? 8.1 : 7.45);
                double side = hw * 0.55;
                foreach (double s in new[] { -side, side })
                {
                    AssetLight head = Make(LightShape.Cone, hl, s, 6, 0xFFF3B0, 3, 60, 0.38, 5, LightWhen.Night);
                    head.ConeAngle = 46; head.Falloff = 1.2;
                    l.Add(head);
                    l.Add(Make(LightShape.Point, hl, s, 6, 0xFFF3B0, 1, 7, 0.45, 0, LightWhen.Night));
                    l.Add(Make(LightShape.Point, -hl, s, kind == 5 ? 8 : 7, 0xFF4030, 1, 7, 0.45, 0, LightWhen.Braking));
                }
                if (kind == 3) l.Add(Make(LightShape.Point, -1, 0, 17, 0xFFE860, 1, 6, 0.5, 0, LightWhen.Night));                     // the sign on a taxi roof
                if (kind == 4) l.Add(Make(LightShape.Point, 0, 0, 18, 0xFF5A4A, 2, 10, 0.4, 0, LightWhen.Always));                    // the flash of a police car (red and blue by turns)
                if (kind == 11) l.Add(Make(LightShape.Point, hl - 11.5, 0, 23, 0xFF5A4A, 2, 10, 0.4, 0, LightWhen.Always));          // and of an ambulance
            }
            return l;
        }

        /// <summary>The lamp of a traffic signal (the colour is set by the state of the signal).</summary>
        public static readonly AssetLight Signal = Make(LightShape.Point, 0, 0, 0, 0x5CFFA0, 1, 5, 0.36, 0, LightWhen.Night);

        /// <summary>The lamps of the airfield by kind (see <see cref="Airport.Lamp"/>): runway edge, threshold, runway end, centre line, taxiway edge, taxiway centre.</summary>
        public static readonly AssetLight[] AirfieldLamps =
        {
            Make(LightShape.Point, 0, 0, 1, 0xFFFFFF, 0.5, 5, 0.42, 0, LightWhen.Night), Make(LightShape.Point, 0, 0, 1, 0x30FF70, 0.5, 5, 0.5, 0, LightWhen.Night), Make(LightShape.Point, 0, 0, 1, 0xFF3020, 0.5, 5, 0.5, 0, LightWhen.Night),
            Make(LightShape.Point, 0, 0, 0, 0xFFFFFF, 0.4, 3.5, 0.34, 0, LightWhen.Night), Make(LightShape.Point, 0, 0, 1, 0x3070FF, 0.5, 4.5, 0.5, 0, LightWhen.Night), Make(LightShape.Point, 0, 0, 0, 0x30FF70, 0.4, 3.5, 0.3, 0, LightWhen.Night)
        };

        /// <summary>The headlight of a tram: a wide cone ahead and a glow at the lamp.</summary>
        public static readonly AssetLight TramHeadCone = Cone(0xFFF2C0, 70, 60, 0.30);

        public static readonly AssetLight TramHeadGlow = Make(LightShape.Point, 0, 0, 0, 0xFFF2C0, 1, 9, 0.4, 0, LightWhen.Night);

        public static readonly AssetLight TramBrake = Make(LightShape.Point, 0, 0, 0, 0xFF4030, 1, 5, 0.4, 0, LightWhen.Braking);

        static AssetLight Cone(int color, double outer, double angle, double strength)
        {
            AssetLight c = Make(LightShape.Cone, 0, 0, 6, color, 4, outer, strength, 5, LightWhen.Night);
            c.ConeAngle = angle;
            return c;
        }
    }
}
