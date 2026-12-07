// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;
using WinTimer = System.Windows.Forms.Timer;

namespace ClaudeTogether
{
    // The floor control: composing and painting the picture.
    partial class FloorView : Control
    {
        // ---------- the picture ----------

        void Rebuild()
        {
            layout = FloorPlan.Build(office);
            NewSwings();
            if (staticLayer != null) { staticLayer.Dispose(); staticLayer = null; }
            if (lights != null) { lights.Dispose(); lights = null; }
            crowd = null;
            card = null;
            Compose();
            Invalidate();
        }

        CardState StateOf(Account a)
        {
            CardState s;
            return states.TryGetValue(a.Name, out s) ? s : CardState.Ready;
        }

        Account AccountAt(int desk)
        {
            string name = office.Desks[desk].Account;
            return name == null ? null : accounts.FirstOrDefault(a => a.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        void Compose()
        {
            if (!frozen && clockMs == 0) { clockNow = DateTime.Now; clockMs = watch.ElapsedMilliseconds; }
            if (level == 1) { ComposeUpper(); return; }
            if (level == 2) { ComposeWorld(); return; }
            if (level == 3) { ComposeRoom(); return; }
            if (level == 4) { ComposeAnnex(); return; }
            if (staticLayer == null) staticLayer = rot == 0 ? FloorArt.RenderStatic(layout, office) : FloorArt.RenderStaticTurned(layout, office, rot);
            double hour = Daylight.Hour(clockNow);
            int step = (int)(hour * 4.0);                 // the light is made again every quarter of an hour
            if (lights == null || step != lightStep)
            {
                if (lights != null) lights.Dispose();
                lights = FloorArt.RenderLights(layout, hour, rot);
                lightStep = step;
            }
            Bitmap fixedPicture = dragStatic ?? staticLayer;
            Bitmap bmp = new Bitmap(geo.W, geo.H, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Px p = new Px(g))
            {
                if (rot != 0) DrawTurned(p, fixedPicture);
                else
                {
                    g.DrawImageUnscaled(fixedPicture, 0, 0);
                    FloorAnim.Draw(p, layout, Frame());
                    FloorArt.RedrawOverWindows(p, layout);
                    for (int i = 0; i < layout.Slots.Count; i++)
                    {
                        if (i == dragDesk) continue;
                        DrawDeskAt(p, layout.Slots[i], i);
                    }
                    FloorArt.RedrawInFront(p, layout);
                    if (!editing && crowd != null) FloorNpc.DrawGround(p, crowd, clockMs);
                    if (!editing && crowd != null)
                    {
                        FloorNpc.Stroke stroke = StrokeOf();
                        foreach (Npc n in FloorNpc.InOrder(crowd.Npcs)) if (n.Level == 0 && !crowd.IsHidden(n)) FloorNpc.Draw(p, n, clockMs, n == crowd.Shooter ? stroke : null);
                    }
                    if (editing) DrawEditing(p);
                }
                if (!editing && crowd != null)
                    foreach (Npc n in crowd.Npcs)
                        if (n.Level == level && !n.Repairman && !n.Helper && !crowd.IsHidden(n) && Waiting(n.Account)) FloorNpc.Bubble(p, n, geo, level == 1 ? upper : layout, clockMs);
                if (!editing && crowd != null)
                    foreach (Npc n in crowd.Npcs) if (n.Level == level && !n.Outside && !crowd.IsHidden(n)) FloorNpc.Emoting(p, n, geo, level == 1 ? upper : layout);
                if (!editing && crowd != null && following != null)
                {
                    Npc fw = crowd.Find(following);
                    if (fw != null && fw.Level == level && !fw.Outside && !crowd.IsHidden(fw)) FloorNpc.FollowMark(p, fw, geo, level == 1 ? upper : layout, clockMs);
                }
                g.DrawImageUnscaled(lights.Base, 0, 0);                       // the light is over the office; the interface is over the light
                DrawFaded(g, lights.ToiletOff, lights.Toilet, 1.0 - toiletFade);
                DrawFaded(g, lights.ToiletOn, lights.Toilet, toiletFade);
                DrawFade(p);
                List<HudButton> buttons = HudButtons();
                FloorHud.Draw(p, hud, buttons, hudHover, clockMs, geo, compact);
                FloorHud.DrawButtons(p, buttons, hudHover);
                if (editing && panel != null) panel.Draw(p);
                if (card != null)
                {
                    Account ca = accounts.FirstOrDefault(x => x.Name.Equals(card.Account, StringComparison.OrdinalIgnoreCase));
                    if (ca != null) card.Draw(p, ca, ChatsOf(ca.Name), tracking, chatsAt, CardOpenText(ca), clockMs);
                }
                if (menu != null) DrawMenu(p);
            }
            if (composite != null) composite.Dispose();
            composite = bmp;
        }

        /// <summary>The floor above: its fixed picture, the moving parts (windows, clocks, doors), the light, the header.</summary>
        void ComposeUpper()
        {
            if (upperStatic == null) upperStatic = FloorArt.RenderStatic(upper, office);
            double hour = Daylight.Hour(clockNow);
            int step = (int)(hour * 4.0);
            if (upperLights == null || step != upperLightStep)
            {
                if (upperLights != null) upperLights.Dispose();
                upperLights = FloorArt.RenderLights(upper, hour);
                upperLightStep = step;
            }
            Bitmap bmp = new Bitmap(geo.W, geo.H, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Px p = new Px(g))
            {
                g.DrawImageUnscaled(upperStatic, 0, 0);
                FloorAnim.Draw(p, upper, Frame(upperSwings, false));
                if (crowd != null)
                {
                    foreach (Npc n in FloorNpc.InOrder(crowd.Npcs)) if (n.Level == 1 && !crowd.IsHidden(n)) FloorNpc.Draw(p, n, clockMs, null);
                    FloorArt.RedrawMeetingChairs(p, upper);
                    foreach (Npc n in crowd.Npcs) if (n.Level == 1 && n.HasTray && !n.Walking && n.At != null && n.At.Id == "dine") FloorNpc.DrawTrayOnTable(p, n);
                    foreach (Npc n in crowd.Npcs)
                        if (n.Level == 1 && !n.Helper && !crowd.IsHidden(n) && Waiting(n.Account)) FloorNpc.Bubble(p, n, geo, upper, clockMs);
                    foreach (Npc n in crowd.Npcs) if (n.Level == 1 && !n.Outside && !crowd.IsHidden(n)) FloorNpc.Emoting(p, n, geo, upper);
                }
                g.DrawImageUnscaled(upperLights.Base, 0, 0);
                DrawFade(p);
                List<HudButton> buttons = HudButtons();
                FloorHud.Draw(p, hud, buttons, hudHover, clockMs, geo, compact);
                FloorHud.DrawButtons(p, buttons, hudHover);
                if (menu != null) DrawMenu(p);
            }
            if (composite != null) composite.Dispose();
            composite = bmp;
        }

        /// <summary>The street outside: the sky, the building seen from the front, the road, the dumpster and the garbage truck.</summary>
        void ComposeWorld()
        {
            Bitmap bmp = new Bitmap(geo.W, geo.H, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Px p = new Px(g))
            {
                AnimFrame f = Frame(swings, true);
                f.Hour = clockNow.TimeOfDay.TotalHours;                       // to the millisecond: the truck and the people move smoothly
                f.StreetBags = crowd != null ? crowd.Street.Bags : 0;
                double age;
                f.Truck = GarbageTruck.Slot(f.Hour, out age) >= 0 ? GarbageTruck.At(age) : null;
                f.Trip = crowd != null && crowd.TripAge >= 0 ? DumpsterTrip.At(crowd.TripAge) : null;
                f.Hover = worldHover;
                f.Travellers = crowd != null ? crowd.Travellers() : null;
                f.Flow = flow;
                f.BinLid = clockMs < binLidUntil ? Math.Min(1.0, Math.Min((binLidUntil - clockMs) / 300.0, 1.0)) : 0.0;
                WorldArt.Draw(p, f);
                DrawCityBar(p);
                DrawFade(p);
                List<HudButton> buttons = HudButtons();
                FloorHud.Draw(p, hud, buttons, hudHover, clockMs, geo, compact);
                FloorHud.DrawButtons(p, buttons, hudHover);
                if (menu != null) DrawMenu(p);
            }
            if (composite != null) composite.Dispose();
            composite = bmp;
        }
    }
}
