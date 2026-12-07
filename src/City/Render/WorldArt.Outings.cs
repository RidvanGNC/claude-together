// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // The workers of the office who are out: in the street on their way (each a person of its own, the same one for the same account, with the name over the head), and
    // the same name over them inside a building. The name says whose worker one is looking at.
    static partial class WorldArt
    {
        sealed class Tagged { public Rectangle Box; public string Tip; }

        static readonly List<Tagged> travellers = new List<Tagged>();          // where they were drawn (map pixels): set when the city is drawn

        static void AddOutings(List<Item> items, Iso g, AnimFrame f)
        {
            travellers.Clear();
            if (f.Travellers == null) return;
            foreach (Npc n in f.Travellers)
            {
                Outing o = n.Out;
                if (o == null || o.Walk == null) continue;
                CityStroller w = o.Walk;
                double i = w.I, j = w.J;
                if (i < CityMap.IMin || i >= CityMap.IMax || j < CityMap.JMin) continue;
                int x = g.X(i, j), y = g.Y(i, j, 0) - OnBridge(i, j);
                Tagged t = new Tagged();
                t.Box = new Rectangle(x - 7, y - 28, 14, 31);
                t.Tip = o.Phase == Outing.Returning ? Loc.T("{0}: coming back", n.Account) : Loc.T("{0}: on the way ({1})", n.Account, Loc.T(InteriorName(o.Place.Kind)));
                travellers.Add(t);
                if (!OnScreen(x - 30, y - 34, 60, 40)) continue;
                Npc who = n;
                PoseKind pose = !w.Walking ? PoseKind.Stand : o.Hurry ? PoseKind.Run : PoseKind.Walk;
                double di = w.Di, dj = w.Dj, walked = w.Walked;
                CharacterLook look = Casting.Worker(n.Account, n.Style);
                Box3 box = Box3.Around(i, j, 0.12, 0.12, OnBridge(i, j), OnBridge(i, j) + 16);
                items.Add(MkBox(g, ItemKind.Walker, box, delegate(Px p) { Walker(p, look, x, y, di, dj, walked, pose); }));
                items.Add(Mk(ItemKind.Glow, box, x - 26, y - 29, x + 26, y - 16, delegate(Px p) { NameTag(p, x, y - 17, who.Account); }));
                if (f.Following != null && f.Following.Equals(n.Account, StringComparison.OrdinalIgnoreCase))
                {
                    long ms = f.Ms;
                    items.Add(Mk(ItemKind.Glow, box, x - 8, y - 46, x + 8, y - 30, delegate(Px p) { FollowMark(p, x, y - 29, ms); }));
                }
            }
        }

        /// <summary>A little dark plate with a name, its tick pointing down at (cx, bottom).</summary>
        static void NameTag(Px p, int cx, int bottom, string name)
        {
            if (name.Length > 12) name = name.Substring(0, 11) + ".";
            int w = PixelFont.Width(name) + 5, x = cx - w / 2, y = bottom - 10;
            p.RA(x, y, w, 9, 0x14161E, 215);
            PixelUi.Text(p, name, x + 3, y + 2, 0xF4EFD8);
            p.R(cx - 1, y + 9, 3, 1, 0xE0A040); p.R(cx, y + 10, 1, 1, 0xE0A040);
        }

        static void Pointer(Px p, int cx, int top)
        {
            p.R(cx - 2, top, 5, 1, 0xE0A040); p.R(cx - 1, top + 1, 3, 1, 0xE0A040); p.R(cx, top + 2, 1, 1, 0xE0A040);
        }

        /// <summary>What to say about the worker of the office under a point of the picture of the city, or null.</summary>
        public static string TravellerAt(Point at)
        {
            Rectangle clip = Area.IsEmpty ? FloorArt.Building() : Area;
            if (!clip.Contains(at)) return null;
            int x0, y0, bw, bh;
            ViewOf(out x0, out y0, out bw, out bh);
            int mx = x0 + (int)Math.Floor((at.X - clip.X) / Zoom), my = y0 + (int)Math.Floor((at.Y - clip.Y) / Zoom);
            for (int k = travellers.Count - 1; k >= 0; k--) if (travellers[k].Box.Contains(mx, my)) return travellers[k].Tip;
            return null;
        }

        /// <summary>The name of the worker of the office under a point of the picture of a room, or null.</summary>
        public static string RoomGuestAt(InteriorLife life, Point at)
        {
            Rectangle clip; int z, bw, bh, ox, oy;
            RoomPlace(life.Room, out clip, out z, out bw, out bh, out ox, out oy);
            if (!clip.Contains(at)) return null;
            Iso g = new Iso(null, ox, oy);
            foreach (RoomPerson p in life.People)
            {
                if (p.Guest == null) continue;
                int x = clip.X + g.X(p.I, p.J) * z, y = clip.Y + g.Y(p.I, p.J, p.Lift) * z;
                if (new Rectangle(x - 7 * z, y - 22 * z, 14 * z, 25 * z).Contains(at)) return p.Guest;
            }
            return null;
        }
    }
}
