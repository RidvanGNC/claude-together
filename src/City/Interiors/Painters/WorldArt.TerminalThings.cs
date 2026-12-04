// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;

namespace ClaudeTogether
{
    // The furniture of the airport: check-in desks and belts, the news stand, the seats, the kiosks, the security machines, passport booths, the café, and at the gates
    // the podiums, the screen, the buffet, the duty free shelves and the toilets. Every thing is a picture of solids; its far corner on the floor is the origin (u along i,
    // v along j, in pixels).
    static partial class WorldArt
    {
        static Sprite Lettered(RayScene s, string text, double u, double v, double z, int rgb, bool faceRight)
        {
            Sprite sp = s.Render(true);
            FaceText(sp, text, u, v, z, rgb, 1, faceRight);
            return sp;
        }

        static Sprite MakeLobbyThing(RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            switch (t.Kind)
            {
                case LobbyThing.Stool: return MakeLibraryThing(Like(t, LibraryThing.Stool, t.Seed));
                case LobbyThing.Plant: return MakeBankThing(Like(t, BankThing.Plant, t.Seed));
            }
            RayScene s = new RayScene();
            RMat wood = RMat.Of(Ramp.Wood), woodDark = RMat.Of(Ramp.Wood, -1), woodLight = RMat.Of(Ramp.Wood, 1), steel = RMat.Of(Ramp.Steel), shade = RMat.Of(Ramp.Steel, -1),
                 dark = RMat.Of(Ramp.Dark, 1), white = RMat.Of(Ramp.White), blue = RMat.Of(Ramp.Blue), blueDark = RMat.Of(Ramp.Blue, -1), slate = RMat.Of(Ramp.Slate),
                 stone = RMat.Of(Ramp.Stone), gold = RMat.Of(Ramp.Yellow), red = RMat.Of(Ramp.Red);
            switch (t.Kind)
            {
                case LobbyThing.Belt:
                    {
                        s.Shadow(w / 2, v / 2 + 2, w / 2, v / 2);
                        for (double u = 4; u < w - 4; u += 20) s.Box(shade, u, u + 2, 2, v - 2, 0, 4.4);
                        s.Box(steel, 0, w, 0.5, v - 0.5, 4.4, 6);
                        s.Box(dark, 1, w - 1, 2, v - 2, 6, 7);
                        for (double u = 3; u < w - 2; u += 6) s.Box(RMat.Of(Ramp.Dark, 2), u, u + 0.8, 2.4, v - 2.4, 7, 7.2);
                        break;
                    }
                case LobbyThing.Hatch:
                    {
                        // a closed hood over the end of the belt, sloping down into a floor plate edged with warning stripes
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                        s.Box(dark, 0, w + 2, -0.5, v + 1, 0, 0.6);
                        for (double u = 0; u < w + 1; u += 4) { s.Box(gold, u, u + 2, v + 1, v + 2.4, 0, 0.7); s.Box(dark, u + 2, u + 4, v + 1, v + 2.4, 0, 0.7); }
                        s.Hull(slate, 0, 0, 0, 0, v, 0, w, 0, 0, w, v, 0, 0, 0, 16, 0, v, 16, 8, 0, 16, 8, v, 16, w, 0, 4.5, w, v, 4.5);
                        s.Box(steel, -0.8, 1.6, -0.5, v + 0.5, 14.6, 17.4); s.Box(steel, -0.8, 1.6, v - 0.2, v + 0.6, 0, 14.6);
                        s.Box(gold, 1.6, 3.4, -0.5, v + 0.5, 16, 16.8);
                        s.Box(gold, 5.2, 6.8, v, v + 0.4, 7.5, 11.5); s.Box(gold, 3.8, 8.2, v, v + 0.4, 6.2, 7.5); s.Box(gold, 5, 7, v, v + 0.4, 5, 6.2);      // an arrow down
                        for (double u = 10; u < w - 3; u += 2.6) s.Box(dark, u, u + 1.2, v, v + 0.3, 1.6, 5);
                        break;
                    }
                case LobbyThing.Desk:
                    {
                        RMat colour = t.Seed < LobbyInterior.Desks ? blue : RMat.Of(Ramp.Sea), colourDark = t.Seed < LobbyInterior.Desks ? blueDark : RMat.Of(Ramp.Sea, -1);
                        s.Shadow(w / 2, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                        s.Box(stone, 0, w - 8, 2, v - 1.5, 0, 10);
                        s.Box(colour, 2, w - 10, v - 1.5, v - 0.8, 1.5, 8.6); s.Box(colourDark, 2, w - 10, v - 0.8, v - 0.4, 3.4, 4.6);
                        s.Box(white, -0.6, w - 7.4, 1, v + 0.2, 10, 11.6);
                        s.Box(dark, 6, 15, 4, 5.4, 12.6, 18.4); s.Box(steel, 9.6, 11.4, 4.2, 5.2, 11.6, 13);
                        s.Box(shade, w - 8, w - 0.5, 3, v - 3, 0, 3.4); s.Box(dark, w - 7.4, w - 1, 3.6, v - 3.6, 3.4, 4.2);                  // the scale for the case
                        s.Box(steel, 1, 2.4, 1.4, 2.8, 11.6, 24); s.Box(colour, 0, 9, 0.8, 3.4, 22, 30);
                        return Lettered(s, (t.Seed + 1).ToString(), 1.6, 3.6, 28.5, 0xFFFFFF, false);
                    }
                case LobbyThing.Chair:
                    s.Box(steel, w / 2 - 0.8, w / 2 + 0.8, v - 0.5, v + 1.4, 0, 8);
                    s.Box(dark, 1, w - 1, 0, v, 7.4, h);
                    break;
                case LobbyThing.Rope:
                    {
                        double m = w / 2;
                        foreach (double q in new[] { 1.5, v - 2.5 }) { s.Frustum(shade, 'z', m, q, 0, 1, 2.6, 2.2, 10); s.Box(steel, m - 0.6, m + 0.6, q - 0.6, q + 0.6, 1, 9); s.Sphere(gold, m, q, 9.6, 1.1); }
                        s.Box(Smooth(Ramp.Red), m - 0.4, m + 0.4, 2, v - 3, 7.4, 8.4);
                        break;
                    }
                case LobbyThing.News:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                        s.Box(woodDark, 0, w, 0, 3, 0, h - 5);
                        s.Box(wood, 0, 2, 3, v, 0, h - 5); s.Box(wood, w - 2, w, 3, v, 0, h - 5);
                        for (int row = 0; row < 3; row++)
                        {
                            double z = 3 + row * 6.2, q = v - 4 - row * 3;
                            s.Box(wood, 2, w - 2, 3, q + 2, z - 1, z);
                            int n = 0;
                            for (double u = 3.4; u < w - 7; u += 6.4, n++) { s.Box(Smooth(BookCovers[City.Hash(n, row, 381) % BookCovers.Length]), u, u + 5.2, q, q + 1.2, z, z + 5); s.Box(Smooth(Ramp.White), u + 0.8, u + 4.4, q + 1.2, q + 1.4, z + 3.2, z + 4.2); }
                        }
                        s.Box(red, -1.5, w + 1.5, -0.5, v + 2, h - 5, h - 3.6); for (double u = -1; u < w; u += 8) s.Box(white, u, u + 4, -0.6, v + 2.1, h - 3.6, h - 3);
                        s.Box(slate, 4, w - 4, v - 1.5, v - 0.5, h - 3, h + 5);
                        string label = Loc.T("NEWS");
                        return Lettered(s, label, w / 2 - PixelFont.Width(label) / 2.0, v - 0.4, h + 3.6, 0xFFF4D0, false);
                    }
                case LobbyThing.Seat:
                    s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                    s.Box(shade, 1, w - 1, v / 2 - 0.8, v / 2 + 0.8, 1.6, 3); foreach (double u in new[] { 1.0, w - 2.4 }) s.Box(shade, u, u + 1.4, 1.5, v - 1.5, 0, 4.4);
                    s.Box(slate, 0.4, w - 0.4, 0, v, 4.4, 6); s.Box(steel, 0, 0.8, 0.5, v - 0.5, 6, 8.4);
                    break;
                case LobbyThing.SeatBack:
                    foreach (double u in new[] { 1.6, w - 2.8 }) s.Box(shade, u, u + 1.2, 0.6, v - 0.6, 0, 7);
                    s.Box(slate, 0.4, w - 0.4, 0.2, v - 0.2, 6.6, 13);
                    break;
                case LobbyThing.Trolleys:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 1, w / 2, v / 2);
                        for (int k = 0; k < 3; k++)
                        {
                            double u = k * 11, u1 = u + 20;
                            foreach (double a in new[] { u + 2, u1 - 3 }) foreach (double q in new[] { 2.0, v - 3.4 }) { s.Box(dark, a, a + 1.4, q, q + 1.4, 0, 1.8); s.Box(steel, a + 0.3, a + 1.1, q + 0.3, q + 1.1, 1.8, 4); }
                            s.Box(steel, u + 1, u1 - 1, 2, v - 2, 4, 5); s.Box(shade, u + 1, u + 2.2, 2, v - 2, 5, 11); s.Box(red, u + 0.4, u + 2.6, 1.4, v - 1.4, 10.6, 11.8);
                        }
                        break;
                    }
                case LobbyThing.Info:
                    {
                        s.Shadow(w / 2, v / 2 + 3, w / 2 + 1, v / 2 + 1);
                        s.Box(slate, 0, w, 1, v - 1, 0, 10); s.Box(white, 3, w - 3, v - 1, v - 0.5, 2, 9);
                        s.Box(woodLight, -0.8, w + 0.8, 0, v + 0.6, 10, 11.8);
                        s.Box(dark, 8, 16, 3, 4.4, 12.8, 18); s.Box(steel, 11, 13, 3.2, 4.2, 11.8, 13); s.Box(white, 22, 29, 6, 11, 11.8, 12.6);
                        s.Box(steel, w - 7, w - 5.6, 2, 3.4, 11.8, 24); s.Box(blue, w - 11, w - 2, 1.5, 3.8, 22, 31);
                        Sprite sp = s.Render(true);
                        string label = Loc.T("INQUIRIES");
                        FaceText(sp, label, w / 2 - PixelFont.Width(label) / 2.0, v - 0.4, 8, 0x182448, 1, false);
                        FaceText(sp, "İ", w - 7.6, 4, 29, 0xFFFFFF, 1, false);
                        return sp;
                    }
                case LobbyThing.Kiosk:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 2, w / 2 + 1, v / 2);
                        s.Box(dark, 0.5, w - 0.5, 0.5, v - 0.5, 0, 1.5);
                        s.Box(white, 2, w - 2, 3, v - 3, 1.5, 13); s.Box(blue, 0.6, w - 0.6, 2, v - 2, 13, h - 1);
                        s.Box(RMat.Lamp(0x8CD8FF), 2, w - 2, v - 2, v - 1.6, 14.5, 20); s.Box(dark, 4, w - 4, v - 3, v - 2.4, 6, 7.4); s.Box(white, 5, w - 5, v - 2.4, v - 1.8, 4, 6.4);
                        break;
                    }
                case LobbyThing.Table:
                    {
                        s.Shadow(w / 2, v / 2 + 2, w / 2, v / 2);
                        foreach (double u in new[] { 1.0, w - 2.6 }) foreach (double q in new[] { 1.0, v - 2.6 }) s.Box(shade, u, u + 1.6, q, q + 1.6, 0, 7.4);
                        s.Box(steel, 0, w, 0, v, 7.4, 8.6);
                        for (double u = 2; u < w - 1; u += 3.4) s.Box(Smooth(Ramp.Steel, -1), u, u + 1.2, 1, v - 1, 8.6, 9);
                        break;
                    }
                case LobbyThing.XRay:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                        s.Box(shade, 1, w - 1, 1, v - 1, 0, 7.4);
                        s.Box(slate, 3, w - 3, 0, v, 7.4, h - 1.5); s.Box(white, 3, w - 3, v, v + 0.4, 12, 15); s.Box(steel, 2.4, w - 2.4, -0.4, v + 0.4, h - 1.5, h);
                        s.Box(dark, w - 3, w - 2.4, 3, v - 3, 7.4, 14); s.Box(Smooth(Ramp.Dark, 1), w - 2.4, w - 2, 4, v - 4, 8, 13);                  // the way out of the machine, with its curtain
                        for (double q = 5; q < v - 5; q += 2.4) s.Box(Smooth(Ramp.Slate, -1), w - 2, w - 1.7, q, q + 1.2, 9, 13);
                        s.Box(dark, w / 2 - 6, w / 2 + 6, 2, 3.4, h, h + 7); s.Box(RMat.Lamp(0x66E0A0), w / 2 - 5, w / 2 + 5, 1.7, 2, h + 1, h + 6);                // the screen turned to the screener
                        return s.Render(true);
                    }
                case LobbyThing.Arch:
                    {
                        s.Shadow(w / 2 + 1, v / 2, 4, v / 2);
                        s.Box(slate, 1.5, w - 1.5, 0, 3, 0, h - 2); s.Box(slate, 1.5, w - 1.5, v - 3, v, 0, h - 2);
                        s.Box(steel, 1, w - 1, 0, v, h - 2, h + 1);
                        s.Box(Smooth(Ramp.Steel, 1), w - 1.5, w - 1.2, 1, 2, 4, h - 6); s.Box(Smooth(Ramp.Steel, 1), w - 1.5, w - 1.2, v - 2, v - 1, 4, h - 6);
                        break;
                    }
                case LobbyThing.Rail:
                    {
                        double m = w / 2;
                        for (double q = 1.2; q < v - 0.5; q += 12) { s.Frustum(shade, 'z', m, q, 0, 1, 2.2, 1.9, 8); s.Box(steel, m - 0.6, m + 0.6, q - 0.6, q + 0.6, 1, h); }
                        s.Box(Smooth(Ramp.Blue), m - 0.4, m + 0.4, 1.2, v - 0.8, h - 2.2, h - 0.8); s.Box(Smooth(Ramp.Blue, -1), m - 0.4, m + 0.4, 1.2, v - 0.8, 4, 5);
                        break;
                    }
                case LobbyThing.Booth:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                        s.Box(slate, 0, w, 0, v, 0, 10); s.Box(white, 2, w - 2, v, v + 0.4, 3, 7); s.Box(woodLight, -0.6, w + 0.6, -0.3, v + 0.5, 10, 11.4);
                        foreach (double u in new[] { 0.0, w - 1.4 }) foreach (double q in new[] { 0.0, v - 1.4 }) s.Box(steel, u, u + 1.4, q, q + 1.4, 11.4, h);
                        s.Box(blue, -0.6, w + 0.6, v - 2, v + 0.5, h - 1, h + 5);
                        s.Box(dark, 6, 13, 3, 4.4, 12.2, 17); s.Box(white, w - 10, w - 4, v - 7, v - 3, 11.4, 12);
                        string label = Loc.T("PASSPORT");
                        return Lettered(s, label, w / 2 - PixelFont.Width(label) / 2.0, v + 0.7, h + 4, 0xFFFFFF, false);
                    }
                case LobbyThing.Screen:
                    s.Box(steel, 0, w, 0, v, 0, 1);
                    break;
                case LobbyThing.Vending:
                    {
                        s.Shadow(w / 2 + 2, v / 2 + 1, w / 2 + 1, v / 2);
                        s.Box(red, 0, w, 0, v, 0, h); s.Box(dark, w, w + 0.3, 2.5, v - 7, 6, h - 3);
                        for (int row = 0; row < 3; row++) for (double q = 4; q < v - 9; q += 3.6) s.Box(Smooth(Packet(row, (int)q, 382)), w + 0.3, w + 0.6, q, q + 2.2, 8 + row * 5, 11.4 + row * 5);
                        s.Box(RMat.Lamp(0xFFE9A0), w, w + 0.4, v - 5.4, v - 2, 12, 17); s.Box(dark, w, w + 0.5, 4, v - 9, 2, 4.6);
                        break;
                    }
                case LobbyThing.CafeBar:
                    {
                        s.Shadow(w / 2, v / 2 + 3, w / 2 + 1, v / 2 + 1);
                        s.Box(woodDark, 0, w, 1, v - 1, 0, 10.4); for (double u = 4; u < w - 8; u += 12) s.Box(wood, u, u + 8, v - 1, v - 0.5, 2, 8.4);
                        s.Box(woodLight, -0.8, w + 0.8, 0, v + 0.6, 10.4, 12.2);
                        s.Box(steel, 4, 18, 3, 9, 12.2, 21); s.Box(dark, 6, 16, 9, 9.4, 14, 17); s.Box(RMat.Lamp(0xFF8060), 15, 16.4, 9.4, 9.6, 18, 19);
                        for (int k = 0; k < 3; k++) s.Frustum(white, 'z', 24 + k * 4, 9, 12.2, 3, 1.2, 1.5, 8);
                        for (double u = 38; u < w - 8; u += 5) { s.Sphere(Smooth(Ramp.Sand), u, 8, 13.6, 1.8); s.Sphere(Smooth(Ramp.Wood), u + 2.4, 12, 13.2, 1.4); }
                        s.Box(slate, w - 22, w - 2, v - 1, v - 0.4, 3.4, 9);
                        string label = Loc.T("COFFEE");
                        return Lettered(s, label, w - 12 - PixelFont.Width(label) / 2.0, v - 0.3, 8.4, 0xFFF4D0, false);
                    }
                case LobbyThing.CafeTable:
                    {
                        double m = w / 2, q = v / 2;
                        s.Shadow(m + 1, q + 1, m - 1, q - 1);
                        s.Frustum(shade, 'z', m, q, 0, 1, 4, 3.4, 10); s.Box(steel, m - 0.8, m + 0.8, q - 0.8, q + 0.8, 1, 8.4);
                        s.Frustum(white, 'z', m, q, 8.4, 1.4, m - 0.6, m - 0.6, 14);
                        s.Frustum(RMat.Of(Ramp.Red), 'z', m - 2.4, q, 9.8, 2.4, 1.2, 1.4, 8); if (t.Seed == 0) s.Frustum(RMat.Of(Ramp.Blue), 'z', m + 2.6, q + 1, 9.8, 2.4, 1.2, 1.4, 8);
                        break;
                    }
                default:
                    s.Box(stone, 0, w, 0, v, 0, Math.Max(2, h));
                    break;
            }
            return s.Render(true);
        }

        static Sprite MakeGateThing(RoomThing t)
        {
            double w = (t.I1 - t.I0) * 24, v = (t.J1 - t.J0) * 24, h = t.Z1;
            switch (t.Kind)
            {
                case GateThing.Seat: return MakeLobbyThing(Like(t, LobbyThing.Seat, 0));
                case GateThing.SeatBack: return MakeLobbyThing(Like(t, LobbyThing.SeatBack, 0));
                case GateThing.Water: return MakeBankThing(Like(t, BankThing.Water, 0));
                case GateThing.Plant: return MakeBankThing(Like(t, BankThing.Plant, t.Seed));
            }
            RayScene s = new RayScene();
            RMat wood = RMat.Of(Ramp.Wood), woodDark = RMat.Of(Ramp.Wood, -1), woodLight = RMat.Of(Ramp.Wood, 1), steel = RMat.Of(Ramp.Steel), shade = RMat.Of(Ramp.Steel, -1),
                 dark = RMat.Of(Ramp.Dark, 1), white = RMat.Of(Ramp.White), blue = RMat.Of(Ramp.Blue), slate = RMat.Of(Ramp.Slate), stone = RMat.Of(Ramp.Stone),
                 gold = RMat.Of(Ramp.Yellow), purple = RMat.Of(Ramp.Slate, 1);
            switch (t.Kind)
            {
                case GateThing.Podium:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2 + 1, v / 2);
                        s.Box(slate, 0, w, 1, v - 1, 0, 10.6); s.Box(blue, 2, w - 2, v - 1, v - 0.5, 2, 9);
                        s.Box(white, -0.5, w + 0.5, 0, v + 0.4, 10.6, 12.2);
                        s.Box(dark, w - 10, w - 2, 3, 4.4, 13.4, 19); s.Box(steel, w - 7, w - 5.4, 3.2, 4.2, 12.2, 13.6);
                        s.Box(shade, 3, 8, 6, 10, 12.2, 14); s.Box(RMat.Lamp(0x9CE8C0), 3.8, 7.2, 10, 10.4, 12.6, 13.4);                // the reader of the tickets
                        string label = Loc.T("G") + (t.Seed + 1);
                        return Lettered(s, label, w / 2 - PixelFont.Width(label) / 2.0, v - 0.4, 8.4, 0xFFFFFF, false);
                    }
                case GateThing.Board:
                    s.Shadow(w / 2 + 2, v / 2 + 1, w / 2, v / 2 + 1);
                    foreach (double u in new[] { 3.0, w - 5 }) { s.Box(shade, u, u + 2, 2, v - 2, 0, 10); s.Box(dark, u - 2, u + 4, 0, v, 0, 1); }
                    s.Box(steel, 0, w, 1, v - 1, 9, h); s.Box(RMat.Lamp(0x0C1020), 1.4, w - 1.4, v - 1, v - 0.8, 10.4, h - 1.4);
                    break;
                case GateThing.Buffet:
                    {
                        s.Shadow(w / 2, v / 2 + 3, w / 2 + 1, v / 2 + 1);
                        s.Box(woodDark, 0, w, 1, v - 1, 0, 10); s.Box(gold, 0, w, v - 1, v - 0.5, 7, 8.6);
                        s.Box(woodLight, -0.8, w + 0.8, 0, v + 0.6, 10, 11.6);
                        for (double u = 4; u < w * 0.6; u += 6.4)
                        {
                            int roll = City.Hash((int)u, 3, 383) % 3;
                            s.Box(white, u - 0.5, u + 5, 4, v - 3, 11.6, 12.2);
                            for (double q = 5; q < v - 5; q += 3.4)
                                if (roll == 0) { s.Box(Smooth(Ramp.Sand), u + 0.4, u + 4, q, q + 2.4, 12.2, 13); s.Box(Smooth(Ramp.Leaf), u + 0.4, u + 4, q, q + 2.4, 13, 13.4); s.Box(Smooth(Ramp.Sand, 1), u + 0.4, u + 4, q, q + 2.4, 13.4, 14.2); }
                                else if (roll == 1) s.Sphere(Smooth(Ramp.Orange), u + 2, q + 1, 13.4, 1.6);
                                else s.Frustum(RMat.Glassy(1), 'z', u + 2, q + 1, 12.2, 4.4, 1.2, 0.9, 8);
                        }
                        s.Box(steel, w - 16, w - 4, 3, 9, 11.6, 19); s.Box(dark, w - 14, w - 6, 9, 9.4, 13, 16);
                        s.Box(slate, w - 26, w - 4, v - 1, v - 0.4, 1.6, 6.4);
                        string label = Loc.T("BUFFET");
                        return Lettered(s, label, w - 15 - PixelFont.Width(label) / 2.0, v - 0.3, 6, 0xFFF4D0, false);
                    }
                case GateThing.Shelf:
                    {
                        s.Shadow(w / 2 + 1, v / 2 + 2, w / 2 + 1, v / 2);
                        s.Box(white, 0, w, v / 2 - 1, v / 2 + 1, 0, h);
                        foreach (double u in new[] { 0.0, w / 2 - 0.8, w - 1.6 }) s.Box(gold, u, u + 1.6, 0, v, 0, h);
                        for (int row = 0; row < (h > 16 ? 2 : 2); row++)
                        {
                            double z = 2 + row * 6.4;
                            s.Box(steel, 0, w, v / 2 + 1, v, z - 1, z);
                            double u = 3;
                            for (int n = 0; u < w - 5; n++)
                            {
                                int roll = City.Hash(n, row + t.Seed * 3, 384);
                                Ramp c = new[] { Ramp.Red, Ramp.Slate, Ramp.Yellow, Ramp.Green, Ramp.Sea, Ramp.Terra, Ramp.Blue }[roll % 7];
                                if (roll % 3 == 0) { s.Frustum(Smooth(c), 'z', u + 1, v - 4, z, 3.4, 1.4, 1.4, 8); s.Frustum(Smooth(Ramp.Yellow, 1), 'z', u + 1, v - 4, z + 3.4, 1.4, 0.7, 0.7, 6); u += 3.6; }
                                else if (roll % 3 == 1) { s.Box(RMat.Of(c), u, u + 4, v - 6, v - 2, z, z + 4 + roll % 2); s.Box(Smooth(Ramp.Yellow, 1), u + 1, u + 3, v - 2, v - 1.8, z + 1.4, z + 2.8); u += 5; }
                                else { s.Box(Smooth(c), u, u + 2.2, v - 5, v - 3, z, z + 3); s.Box(Smooth(Ramp.Glass, 1), u + 0.4, u + 1.8, v - 4.6, v - 3.4, z + 3, z + 4.4); u += 3; }
                            }
                        }
                        s.Box(slate, -0.4, w + 0.4, 0, v, h - 1.2, h);
                        break;
                    }
                case GateThing.Till:
                    {
                        s.Shadow(w / 2, v / 2 + 2, w / 2 + 1, v / 2 + 1);
                        s.Box(purple, 0, w, 1, v - 1, 0, 10); s.Box(gold, 0, w, v - 1, v - 0.6, 8, 9); s.Box(white, -0.6, w + 0.6, 0, v + 0.4, 10, 11.4);
                        s.Box(dark, 4, 12, 3, 8, 11.4, 15); s.Box(RMat.Lamp(0x9CE8C0), 5, 11, 8, 8.4, 12.6, 14);
                        s.Box(slate, 2, w - 2, v - 1, v - 0.4, 1.4, 6.8);
                        string label = "DUTY FREE";
                        double wide = Math.Min(PixelFont.Width(label), w - 2);
                        return Lettered(s, label, w / 2 - wide / 2.0, v - 0.3, 6.4, 0xFFE08A, false);
                    }
                case GateThing.Toilets:
                    {
                        s.Box(RMat.Of(Ramp.Sea, 1), 0, w, 0, v, 0, h - 1.4);
                        s.Box(slate, -0.4, w + 0.4, -0.4, v + 0.4, h - 1.4, h);
                        for (int k = 0; k < 2; k++)
                        {
                            double u = 6 + k * 28;
                            s.Box(steel, u - 1.4, u + 15.4, v, v + 0.3, 0, 23);
                            s.Box(white, u, u + 14, v + 0.3, v + 0.6, 0, 21.6);
                            s.Box(gold, u + 11, u + 12.4, v + 0.6, v + 0.9, 9, 11);
                            // the figure on the door
                            RMat figure = Smooth(k == 0 ? Ramp.Blue : Ramp.Red);
                            s.Box(figure, u + 5.6, u + 8.4, v + 0.6, v + 0.8, 16.6, 19.4);
                            if (k == 0) { s.Box(figure, u + 5, u + 9, v + 0.6, v + 0.8, 11.4, 16); s.Box(figure, u + 5, u + 6.6, v + 0.6, v + 0.8, 7.6, 11.4); s.Box(figure, u + 7.4, u + 9, v + 0.6, v + 0.8, 7.6, 11.4); }
                            else { s.Box(figure, u + 5.6, u + 8.4, v + 0.6, v + 0.8, 13.4, 16); s.Box(figure, u + 4.6, u + 9.4, v + 0.6, v + 0.8, 10.8, 13.4); s.Box(figure, u + 5.6, u + 6.8, v + 0.6, v + 0.8, 7.6, 10.8); s.Box(figure, u + 7.2, u + 8.4, v + 0.6, v + 0.8, 7.6, 10.8); }
                        }
                        string label = Loc.T("TOILETS");
                        return Lettered(s, label, w / 2 - PixelFont.Width(label) / 2.0, v + 0.6, h - 3, 0x12304A, false);
                    }
                default:
                    s.Box(stone, 0, w, 0, v, 0, Math.Max(2, h));
                    break;
            }
            return s.Render(true);
        }
    }
}
