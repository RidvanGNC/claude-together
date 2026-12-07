// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // What is seen through the windows of homes: the sky of the hour with clouds, sun or moon and stars, and below it what one sees from that high: the front of
    // the house across the street and its trees from the ground floor, roofs and tree tops a few floors up, the far town with hills and the sea from high up,
    // a garden from a villa. The view runs on from window to window of the same wall. Also the balcony behind a balcony door.
    static partial class WorldArt
    {
        const int ViewNight = 0, ViewDawn = 1, ViewDay = 2, ViewGold = 3, ViewDusk = 4;

        static int ViewTime(double hour)
        {
            if (hour < 5.5 || hour >= 20.5) return ViewNight;
            if (hour < 7.5) return ViewDawn;
            if (hour < 17) return ViewDay;
            if (hour < 19) return ViewGold;
            return ViewDusk;
        }

        // the colours of the things outside are given as by day; the hour moves them
        static int Outside(int rgb, int time)
        {
            if (time == ViewNight) return Outdoor.Mix(rgb, 0x0C1230, 0.74);
            if (time == ViewDusk) return Outdoor.Mix(rgb, 0x4A2450, 0.46);
            if (time == ViewGold) return Outdoor.Mix(rgb, 0xF09040, 0.24);
            if (time == ViewDawn) return Outdoor.Mix(rgb, 0x8868A8, 0.28);
            return rgb;
        }

        static int SkyColour(int time, double up)
        {
            int[][] sky =
            {
                new[] { 0x32406C, 0x232F5A, 0x182246, 0x101834 },      // night, from the horizon up
                new[] { 0xFAC894, 0xE8A8A8, 0xA894C0, 0x7480B8 },      // dawn
                new[] { 0xCCEAFA, 0xAAD8F8, 0x8CC4F4, 0x6EAEEA },      // day
                new[] { 0xFCD48C, 0xF4BC90, 0xC0B0C8, 0x88A4D8 },      // golden
                new[] { 0xF48C60, 0xC86884, 0x78508C, 0x3C3C78 },      // dusk
            };
            return sky[time][Math.Max(0, Math.Min(3, (int)(up * 4)))];
        }

        // whether a window across the way has its light on at this hour
        static bool LitAcross(int a, int b, double hour)
        {
            int part = hour >= 18.5 && hour < 23 ? 55 : hour >= 23 || hour < 1 ? 26 : hour < 5 ? 7 : hour < 7 ? 18 : 0;
            return City.Hash(a, b, 91) % 100 < part;
        }

        // one pixel of the view: u runs along the wall, v up from the foot of the window, high is the height of the window
        static int ViewPixel(int u, int v, int high, int level, double hour)
        {
            int time = ViewTime(hour);
            int c;
            if (level == 3) c = GardenPixel(u, v, high, time, hour);
            else if (level == 2) c = FarPixel(u, v, high, time, hour);
            else if (level == 1) c = RoofPixel(u, v, high, time, hour);
            else c = StreetPixel(u, v, high, time, hour);
            return c >= 0 ? c : SkyPixel(u, v, high, time, hour);
        }

        static int SkyPixel(int u, int v, int high, int time, double hour)
        {
            int sky = SkyColour(time, v / (double)high);
            if (time == ViewNight)
            {
                // the moon, a crescent, once on each wall, and stars
                int mx = (u % 1000) - 31, my = v - (high - 5);
                if (mx * mx + my * my <= 8 && (mx - 2) * (mx - 2) + (my - 1) * (my - 1) > 5) return 0xF4F0D0;
                int star = City.Hash(u, v, 7) % 41;
                if (v > high / 2 && star == 0) return City.Hash(u, v, 9) % 3 == 0 ? 0xFFFFFF : 0x9CA8D8;
                return sky;
            }
            if (time != ViewDusk)
            {
                int sx = (u % 1000) - 52, sy = v - (high - 5);
                if ((time == ViewDawn || time == ViewGold) && sx * sx + sy * sy <= 7) return sx * sx + sy * sy <= 3 ? 0xFFF8D8 : 0xFFE090;
            }
            // clouds drift a little with the hour
            int drift = u + (int)(hour * 9), part = drift / 34;
            int h = City.Hash(part, 3, 23);
            double dx = drift % 34 - 10 - h % 12, dy = v - (high * (0.66 + (h / 13 % 5) * 0.06));
            double body = dx * dx / 42.0 + dy * dy / 3.4, puff = (dx - 3) * (dx - 3) / 12.0 + (dy - 1.8) * (dy - 1.8) / 4.0;
            if (body <= 1 || puff <= 1)
            {
                int white = time == ViewDay ? 0xF6FAFF : time == ViewGold ? 0xFFE8C8 : time == ViewDawn ? 0xFCE0E0 : 0xE0889C;
                return dy < -0.6 ? Outdoor.Mix(white, sky, 0.4) : white;
            }
            return sky;
        }

        // the front of a house over the way: walls with windows, a cornice, a roof; returns -1 above it
        static int HousePixel(int local, int v, int wide, int tall, int house, int time, double hour, int storey)
        {
            if (v > tall + 3) return -1;
            int[] walls = { 0xD8A878, 0xC8705C, 0xE4D8BC, 0x9CB0C0, 0xD8C070, 0xA8BC94, 0xE0B4A8 };
            int wall = walls[house % walls.Length];
            if (v >= tall)                                                           // the roof: tiles with a ridge, or a flat top with things on it
            {
                if (house % 3 != 0)
                {
                    int rise = v - tall, inset = rise * 2;
                    if (local < inset || local >= wide - inset) return -1;
                    return Outside((rise % 2 == 0 ? 0xB04830 : 0xC86040), time);
                }
                if (v == tall) return Outside(0xE8E4DC, time);
                if (local >= 2 && local < 5 && v <= tall + 3) return Outside(v == tall + 3 ? 0xB0B8C4 : 0x78828E, time);      // a water tank
                if (local == wide - 3) return Outside(0x50545C, time);                                                      // an aerial
                return -1;
            }
            if (v == tall - 1) return Outside(0xF0EADC, time);                        // the cornice
            int col = local - 2, row = (tall - 3 - v);
            if (col >= 0 && local < wide - 1 && col % 5 < 3 && row >= 0 && row % storey < 4)
            {
                int flatNo = col / 5 + (row / storey) * 7 + house * 13;
                if (LitAcross(flatNo, house, hour)) return City.Hash(flatNo, house, 4) % 9 == 0 ? 0x8CB8FF : City.Hash(flatNo, house, 5) % 2 == 0 ? Pal.WarmLight : Pal.WarmLightDeep;
                if (row % storey == 3) return Outside(0xF4F0E4, time);                   // the sill
                if (time == ViewNight) return 0x141A30;
                return Outside(col % 5 == 0 && row % storey == 0 ? 0xB8DCF4 : 0x4E6C8C, time);
            }
            if (local == 0) return Outside(Pal.Light(wall, 0.25), time);
            if (local == wide - 1) return Outside(Pal.Shade(wall, 0.35), time);
            return Outside(wall, time);
        }

        static int TreePixel(int u, int v, int spacing, int radius, int foot, int time, int seed)
        {
            int part = (u + spacing * 10) / spacing, h = City.Hash(part, seed, 29);
            if (h % 4 == 0) return -1;
            int x = (u + spacing * 10) % spacing - radius - h % Math.Max(1, spacing - 2 * radius);
            int y = v - (foot + radius + h / 7 % 3);
            if (x * x + y * y <= radius * radius + 1)
            {
                int light = y - x;
                int leaf = h % 5 == 1 ? (light > 1 ? 0xE8A040 : light < -2 ? 0x9A5828 : 0xC87830) : (light > 1 ? 0x68B048 : light < -2 ? 0x2C6030 : 0x448838);
                if (City.Hash(u, v, 3) % 7 == 0) leaf = Pal.Shade(leaf, 0.2);
                return Outside(leaf, time);
            }
            if ((x == 0 || x == 1) && y < 0 && v >= foot - 3) return Outside(x == 0 ? 0x7A5430 : 0x4C3420, time);
            return -1;
        }

        // from the ground floor: the pavement, a fence, trees, a street lamp and the houses across, near and large
        static int StreetPixel(int u, int v, int high, int time, double hour)
        {
            int lamp = (u + 14) % 61;
            if (lamp <= 2 && v >= high * 11 / 20 && v < high * 11 / 20 + 2) return time == ViewNight || time == ViewDusk ? Pal.LampLight : Outside(0x4A5058, time);
            if (lamp == 0 && v < high * 11 / 20 && v >= 2) return Outside(0x3C424C, time);
            if (v < 2) return Outside(v == 1 ? 0xC0BCB0 : 0x8C887C, time);                       // pavement and kerb
            if (v < 5 && (u % 3 == 0 || v == 4)) return Outside(0x3A4048, time);                 // railings
            int tree = TreePixel(u, v, 29, 4, 5, time, 1);
            if (tree >= 0) return tree;
            int part = u / 23, tall = high * 12 / 20 + City.Hash(part, 2, 41) % Math.Max(1, high * 5 / 20);
            int house = HousePixel(u % 23, v - 2, 23, tall - 2, City.Hash(part, 7, 43) % 21, time, hour, 6);
            if (house >= 0) return house;
            return -1;
        }

        // a few floors up: roofs, chimneys and the tops of the trees
        static int RoofPixel(int u, int v, int high, int time, double hour)
        {
            int tree = TreePixel(u, v, 23, 3, -2, time, 5);
            if (tree >= 0) return tree;
            int part = u / 17, tall = high * 5 / 20 + City.Hash(part, 3, 47) % Math.Max(1, high * 6 / 20);
            int near = HousePixel(u % 17, v, 17, tall, City.Hash(part, 5, 53) % 21, time, hour, 5);
            if (near >= 0) return near;
            if (u % 17 >= 11 && u % 17 < 13 && v < tall + 5) return Outside(v == tall + 4 ? 0x40444C : 0xA85844, time);        // a chimney
            int back = (u + 7) / 13, far = high * 8 / 20 + City.Hash(back, 9, 59) % Math.Max(1, high * 5 / 20);
            if (v < far)
            {
                int lx = (u + 7) % 13;
                if (lx % 3 == 1 && v % 4 == 1 && lx < 11) return LitAcross(back * 31 + lx, v, hour) ? Pal.WarmLightDeep : Outside(0x6C88A8, time);
                return Outside(Outdoor.Mix(lx == 0 ? 0xC0C8D4 : 0xA4B0C0, SkyColour(ViewDay, 0.1), 0.25), time);
            }
            return -1;
        }

        // high up: the town far below, then hills or the sea at the horizon
        static int FarPixel(int u, int v, int high, int time, double hour)
        {
            int part = u / 7, tall = high * 2 / 20 + City.Hash(part, 11, 61) % Math.Max(1, high * 5 / 20);
            if (City.Hash(part, 13, 67) % 13 == 0) tall += high * 4 / 20;                     // now and then a tower
            if (v < tall)
            {
                int lx = u % 7;
                int[] walls = { 0xC4B8A8, 0xA8B8C8, 0xC89888, 0xD8D0C0, 0x98A8B0 };
                if (v == tall - 1) return Outside(City.Hash(part, 15, 71) % 3 == 0 ? 0xB86450 : 0xE4E0D8, time);
                if (lx % 2 == 1 && v % 2 == 0 && LitAcross(part * 17 + lx, v, hour)) return Pal.WarmLightDeep;
                if (lx % 2 == 1 && v % 3 == 0) return Outside(0x68809C, time);
                return Outside(lx == 6 ? 0x808890 : walls[City.Hash(part, 17, 73) % walls.Length], time);
            }
            bool sea = (u / 96) % 2 == 0;
            int horizon = high * 8 / 20;
            if (sea)
            {
                if (v < horizon)
                {
                    int boat = u % 96 - 37, by = v - (horizon - 4);
                    if (by == 0 && boat >= 0 && boat < 7) return Outside(0xF0F0F0, time);
                    if (by == -1 && boat >= 1 && boat < 6) return Outside(0xB03830, time);
                    if (by > 0 && by < 4 && boat == 3) return Outside(0xE0E4E8, time);
                    if (City.Hash(u / 2, v, 79) % 11 == 0) return Outside(0xBCE0F0, time);
                    return Outside(v == horizon - 1 ? 0x8CC0E0 : 0x4A90C0, time);
                }
            }
            else
            {
                double ridge = horizon + 1.6 * Math.Sin(u / 9.0) + 1.1 * Math.Sin(u / 4.3);
                if (v < ridge - 3) return Outside(0x6C9470, time);
                if (v < ridge) return Outside(0x88A8A0, time);
            }
            return -1;
        }

        // a villa looks into its garden: lawn, a flower bed, a hedge, a fence and trees
        static int GardenPixel(int u, int v, int high, int time, double hour)
        {
            if (v < high * 4 / 20)
            {
                if (City.Hash(u, v, 83) % 13 == 0) return Outside(City.Hash(u, v, 89) % 3 == 0 ? 0xF0F0A0 : 0x88C858, time);
                return Outside(v < 1 ? 0x488038 : 0x60A048, time);
            }
            if (v < high * 6 / 20)
            {
                int flower = City.Hash(u / 2, v / 2, 97) % 9;
                if (flower == 0) return Outside(0xE85868, time);
                if (flower == 1) return Outside(0xF0D048, time);
                if (flower == 2) return Outside(0xB878D8, time);
                return Outside(0x3C7834, time);
            }
            int tree = TreePixel(u, v, 31, 5, high * 6 / 20 + 1, time, 13);
            if (tree >= 0) return tree;
            if (v < high * 9 / 20 + (City.Hash(u / 3, 1, 101) % 2)) return Outside(City.Hash(u, v, 103) % 5 == 0 ? 0x58903C : 0x2F6430, time);
            int part = u / 41;
            int house = City.Hash(part, 4, 107) % 2 == 0 ? HousePixel(u % 41, v - high * 5 / 20, 19, high * 7 / 20, City.Hash(part, 6, 109) % 21, time, hour, 5) : -1;
            if (u % 41 < 19 && house >= 0) return house;
            return -1;
        }

        /// <summary>The view in the glass of a window, with the shine on the glass over it.</summary>
        static void WinView(WinCanvas c, WinFrame m, WinLook k, double hour, int along)
        {
            int time = ViewTime(hour);
            int high = m.B1 - m.B0, w = m.G1 - m.G0;
            bool frosted = !m.Balcony && k.Type == WinFrosted;
            for (int z = m.B0; z < m.B1; z++)
                for (int x = m.G0; x < m.G1; x++)
                {
                    int u = along + x, v = z - m.B0;
                    // behind a balcony the view starts above the floor of the balcony
                    int colour = ViewPixel(u, v, high, k.Level, hour);
                    if (frosted)
                    {
                        colour = Outdoor.Mix(ViewPixel(u / 4 * 4, v / 4 * 4, high, k.Level, hour), time == ViewNight ? 0x56688C : 0xBCD6DE, 0.66);
                        int grain = City.Hash(x / 2, z / 2, 113) % 6;                          // the pattern pressed into the glass
                        if (grain == 0) colour = Pal.Light(colour, 0.28); else if (grain == 1) colour = Pal.Shade(colour, 0.10);
                    }
                    // two streaks of shine run across the glass, a long broad one and a thin one
                    int slant = (x - m.G0) + (m.B1 - 1 - z);
                    bool broad = slant >= w * 2 / 5 && slant < w * 2 / 5 + 3, thin = slant == w * 2 / 5 + 5;
                    if (broad || thin) colour = Outdoor.Mix(colour, time == ViewNight ? 0xC0A880 : 0xFFFFFF, time == ViewNight ? 0.12 : broad ? 0.30 : 0.42);
                    c.Set(x, z, colour);
                }
        }

        // ---------- the balcony behind a balcony door ----------

        static void BalconyBehind(WinCanvas c, WinFrame m, WinLook k, double hour)
        {
            int time = ViewTime(hour);
            const int deep = 9;                                                      // how far back the railing is seen
            int floorTop = m.B0 + deep, rail = floorTop + 12;
            // the floor of the balcony: tiles whose joints run away from the door
            for (int z = m.B0; z < floorTop; z++)
                for (int x = m.G0; x < m.G1; x++)
                {
                    int run = m.North ? x - (z - m.B0) : x + (z - m.B0);
                    bool joint = z == m.B0 + 3 || z == m.B0 + 6 || ((run % 7) + 7) % 7 == 0;
                    c.Set(x, z, Outside(joint ? 0x8C5844 : z == floorTop - 1 ? 0xA86C50 : 0xC48464, time));
                }
            int iron = Outside(0x2C3038, time), ironLit = Outside(0x6C7480, time);
            switch (k.Rail)
            {
                case 0:                                                              // upright bars
                    for (int x = m.G0 + 1; x < m.G1; x += 3) c.Up(x, floorTop, rail, iron);
                    c.Across(m.G0, m.G1, floorTop + 1, iron);
                    c.Across(m.G0, m.G1, rail - 1, iron); c.Across(m.G0, m.G1, rail, ironLit);
                    break;
                case 1:                                                              // glass with a steel rail
                    for (int z = floorTop; z < rail - 1; z++)
                        for (int x = m.G0; x < m.G1; x++)
                        {
                            int old = c.Get(x, z) & 0xFFFFFF;
                            c.Set(x, z, Outdoor.Mix(old, Outside(0xB8E0E8, time), (x - m.G0 + z) % 13 == 0 ? 0.75 : 0.38));
                        }
                    for (int x = m.G0 + 2; x < m.G1; x += 9) c.Up(x, floorTop, rail, Outside(0xA6B0BC, time));
                    c.Across(m.G0, m.G1, rail - 1, Outside(0x7C8692, time)); c.Across(m.G0, m.G1, rail, Outside(0xE4E8F0, time));
                    break;
                case 2:                                                              // a solid parapet with a box of flowers
                    c.Fill(m.G0, m.G1, floorTop, rail - 3, Outside(0xE4D4B4, time));
                    c.Across(m.G0, m.G1, floorTop, Outside(0xB0A084, time));
                    c.Across(m.G0, m.G1, rail - 3, Outside(0xF8F0DC, time)); c.Across(m.G0, m.G1, rail - 4, Outside(0xC8B898, time));
                    c.Fill(m.G0 + 3, m.G1 - 4, rail - 2, rail + 1, Outside(0xA04830, time)); c.Across(m.G0 + 3, m.G1 - 4, rail, Outside(0xC8684C, time));
                    for (int x = m.G0 + 3; x < m.G1 - 4; x++)
                    {
                        int h = City.Hash(x, k.Seed, 127) % 4;
                        c.Set(x, rail + 1, Outside(0x448838, time));
                        if (h == 0) c.Set(x, rail + 2, Outside(0xE24858, time));
                        else if (h == 1) c.Set(x, rail + 2, Outside(0x68B048, time));
                        else if (h == 2) { c.Set(x, rail + 2, Outside(0x448838, time)); c.Set(x, rail + 3, Outside(0xF08898, time)); }
                    }
                    break;
                default:                                                             // wrought iron: bars with rings between them
                    for (int x = m.G0 + 1; x < m.G1; x += 6) c.Up(x, floorTop, rail, iron);
                    for (int x = m.G0 + 4; x < m.G1; x += 6)
                    {
                        int z = floorTop + 7;
                        for (int a = -1; a <= 1; a++) { c.Set(x + a, z + 3, iron); c.Set(x + a, z - 3, iron); c.Set(x - 2, z + a, iron); c.Set(x + 2, z + a, iron); }
                        c.Set(x - 1, z + 2, iron); c.Set(x + 1, z + 2, iron); c.Set(x - 1, z - 2, iron); c.Set(x + 1, z - 2, iron);
                        c.Up(x, floorTop, z - 3, iron); c.Up(x, z + 4, rail, iron);
                    }
                    c.Across(m.G0, m.G1, floorTop + 1, iron); c.Across(m.G0, m.G1, rail - 1, iron); c.Across(m.G0, m.G1, rail, ironLit);
                    break;
            }
            // something that stands out there: a plant in a pot, a stool or a rack with washing
            int at = m.North ? m.G1 - 10 : m.G0 + 4, foot = m.B0 + 3;
            switch (k.Seed % 3)
            {
                case 0:
                    c.Fill(at, at + 5, foot, foot + 4, Outside(0xB05030, time)); c.Across(at - 1, at + 6, foot + 4, Outside(0xD87850, time));
                    c.Fill(at - 1, at + 6, foot + 5, foot + 8, Outside(0x3C7834, time)); c.Fill(at, at + 5, foot + 8, foot + 10, Outside(0x58A044, time));
                    c.Set(at + 1, foot + 10, Outside(0x80C060, time)); c.Set(at - 1, foot + 7, Outside(0x80C060, time));
                    break;
                case 1:
                    c.Across(at - 1, at + 6, foot + 5, Outside(0xE0C080, time)); c.Across(at - 1, at + 6, foot + 4, Outside(0x8C6C40, time));
                    c.Up(at, foot, foot + 4, Outside(0x5B4026, time)); c.Up(at + 4, foot, foot + 4, Outside(0x5B4026, time));
                    c.Fill(at + 1, at + 3, foot + 6, foot + 9, Outside(0xF0F0F0, time));
                    break;
                default:
                    c.Up(at - 1, foot, foot + 9, Outside(0x9098A4, time)); c.Up(at + 6, foot, foot + 9, Outside(0x9098A4, time));
                    c.Across(at - 1, at + 7, foot + 9, Outside(0xC0C8D0, time));
                    c.Fill(at, at + 3, foot + 4, foot + 9, Outside(0x4C80C8, time)); c.Fill(at + 4, at + 6, foot + 5, foot + 9, Outside(0xF0E0D0, time));
                    break;
            }
        }
    }
}
