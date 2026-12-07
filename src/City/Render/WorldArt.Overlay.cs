// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;

namespace ClaudeTogether
{
    // Weather and the speech bubbles over the picture.
    static partial class WorldArt
    {
        // ---------- weather ----------

        static void Weather(Px p, AnimFrame f)
        {
            Rectangle clip = Area.IsEmpty ? FloorArt.Building() : Area;
            switch (f.Sky)
            {
                case Sky.Cloudy: p.RA(clip.X, clip.Y, clip.Width, clip.Height, 0x8A93A0, 36); break;
                case Sky.Fog: p.RA(clip.X, clip.Y, clip.Width, clip.Height, 0xE0E6EA, 80); break;
                case Sky.Rain: p.RA(clip.X, clip.Y, clip.Width, clip.Height, 0x5A6678, 52); break;
                case Sky.Snow: p.RA(clip.X, clip.Y, clip.Width, clip.Height, 0xE6EEF4, 48); break;
                case Sky.Storm: p.RA(clip.X, clip.Y, clip.Width, clip.Height, 0x2C3444, 90); break;
            }
            FloorAnim.WeatherParticles(p, clip.X, clip.Y, clip.Width, clip.Height, f);
        }

        // ---------- the speech bubbles ----------

        static void Bubbles(Px p, AnimFrame f)
        {
            // the bubbles are drawn on the picture itself, so they stay the same size whatever the zoom
            if (!OfficeRect.IsEmpty) BubbleOver(p, f, "office", Loc.T("Office"), OfficeRect.X + OfficeRect.Width / 2 - 8, OfficeRect.Y + 18);
            foreach (Entrance d in entrances)                                  // the buildings one can go into
            {
                int roof = 0, mid = d.Bmp.Width / 2;                           // the highest point of the building over its middle
                while (roof < d.Bmp.Height - 1 && d.Bmp.GetPixel(mid, roof).A <= 40) roof++;
                Rectangle r = d.OnRoof ? ToPicture(d.RoofX - d.Bmp.Width / 2, d.RoofY, d.Bmp.Width, 1) : ToPicture(d.Sx, d.Sy + roof, d.Bmp.Width, 1);
                BubbleOver(p, f, d.Id, Loc.T(InteriorName(d.Kind)), r.X + r.Width / 2, r.Y + 4);
            }
            CityFeelings(p, f);

        }

        static string InteriorName(InteriorKind kind)
        {
            switch (kind)
            {
                case InteriorKind.Market: return "Market";
                case InteriorKind.Library: return "Library";
                case InteriorKind.Mosque: return "Mosque";
                case InteriorKind.Police: return "Police station";
                case InteriorKind.Gym: return "Gym";
                case InteriorKind.Lobby: return "Airport";
                case InteriorKind.Gates: return "Departure gates";
                case InteriorKind.Mall: return "Shopping mall";
                case InteriorKind.Changing: return "Changing room";
                case InteriorKind.Home: return "Flat";
                case InteriorKind.Garage: return "Garage";
                case InteriorKind.Church: return "Church";
                case InteriorKind.Museum: return "Museum";
                case InteriorKind.Hospital: return "Hospital";
                case InteriorKind.School: return "School";
                case InteriorKind.Barber: return "Barber";
                case InteriorKind.Gallery: return "Car gallery";
                case InteriorKind.DriveThru: return "Drive-through";
                case InteriorKind.FuelShop: return "Station shop";
                case InteriorKind.Station: return "Railway station";
                case InteriorKind.CoachHall: return "Coach terminal";
                case InteriorKind.Pier: return "Ferry pier";
                case InteriorKind.ZooHouse: return "Zoo house";
                case InteriorKind.Restaurant: return "Restaurant";
                case InteriorKind.Entrance: return "Entrance";
                default: return "Bank";
            }
        }

        /// <summary>
        /// A white speech bubble with a black border and a pointed tail, over something one can use; it bobs a little, and turns gold when the mouse is
        /// over the thing. The tail points at the middle of the thing, straight down.
        /// </summary>
        static void BubbleOver(Px p, AnimFrame f, string id, string text, int cx, int bottom)
        {
            bool hover = f.Hover == id;
            int tw = PixelFont.Width(text) + 1, w = tw + 10, h = 13;
            int bob = ((f.Ms / 450) % 2 == 0 ? 0 : 1) - (hover ? 2 : 0);
            int x = cx - w / 2, y = bottom - h - 5 + bob;
            int edge = hover ? 0xB87800 : 0x000000, fill = hover ? 0xFFF6D6 : 0xFFFFFF;
            p.R(x + 1, y, w - 2, 1, edge); p.R(x + 1, y + h - 1, w - 2, 1, edge);
            p.R(x, y + 1, 1, h - 2, edge); p.R(x + w - 1, y + 1, 1, h - 2, edge);
            p.R(x + 1, y + 1, w - 2, h - 2, fill);
            p.R(cx - 1, y + h - 1, 3, 1, fill);                                   // the opening of the tail
            p.P(cx - 2, y + h, edge); p.P(cx + 2, y + h, edge); p.R(cx - 1, y + h, 3, 1, fill);
            p.P(cx - 1, y + h + 1, edge); p.P(cx + 1, y + h + 1, edge); p.P(cx, y + h + 1, fill);
            p.P(cx, y + h + 2, edge);
            PixelUi.Text(p, text, x + 5, y + (h - PixelUi.TextH) / 2, 0x1B1B22);
        }
    }
}
