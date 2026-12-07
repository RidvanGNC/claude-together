// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Linq;

namespace ClaudeTogether
{
    // The follow camera: the view slides to one of the people of the accounts, goes through the doors they go through (the front door, a building, the elevator)
    // and comes out again with them. The rules are in FollowCam (pure); this is the window part. Any move by the user (dragging the map, a button, Escape) lets go.
    partial class FloorView
    {
        string following;                  // the account that is followed, or null
        FollowGoal followGoal;
        bool followDriving;                // the camera itself is going through a door (that is not the user leaving)

        /// <summary>The account that is followed (null: none).</summary>
        public string Following { get { return following; } }

        /// <summary>Follows the person of an account: the camera goes where they go.</summary>
        public void Follow(string account)
        {
            if (crowd == null || crowd.WhereIs(account).Kind == WhereKind.Nowhere) return;
            following = account; followGoal = FollowGoal.Person;
            CloseCardQuietly();
            Compose(); Invalidate();
        }

        /// <summary>Shows the home of an account: the camera goes into its flat.</summary>
        public void FollowHome(string account)
        {
            if (crowd == null || crowd.HomeFor(account) == null) return;
            following = account; followGoal = FollowGoal.Home;
            CloseCardQuietly();
            Compose(); Invalidate();
        }

        /// <summary>The camera goes back to the office (the ground floor) and lets go.</summary>
        public void BackToOffice()
        {
            if (level == 0 && following == null) return;
            following = following ?? "";
            followGoal = FollowGoal.Office;
            CloseCardQuietly();
        }

        /// <summary>Lets go: the view stays where it is.</summary>
        public void StopFollow()
        {
            if (following == null) return;
            following = null;
            Compose(); Invalidate();
        }

        // a move of the user: the camera lets go
        void UserNav() { if (!followDriving && following != null) following = null; }

        void StepFollow(double seconds)
        {
            if (following == null || crowd == null || editing || cedit != null || fadePhase != 0) return;
            if (followGoal == FollowGoal.Office && level == 0) { following = null; return; }
            Whereabouts w = followGoal == FollowGoal.Office ? new Whereabouts() : crowd.WhereIs(following);
            if (followGoal != FollowGoal.Office && w.Kind == WhereKind.Nowhere) { following = null; return; }
            int home = 0;
            if (followGoal == FollowGoal.Home) { HomeSpot h = crowd.HomeFor(following); if (h == null) { following = null; return; } home = h.Key; }
            FollowTarget t = FollowCam.Aim(w, followGoal, home);
            FollowStep s = FollowCam.Next(level, roomKind, roomVariant, t);
            followDriving = true;
            try
            {
                switch (s.Act)
                {
                    case FollowAct.EnterWorld: EnterWorld(); break;
                    case FollowAct.LeaveWorld: LeaveWorld(); break;
                    case FollowAct.Elevator: UseElevator(); break;
                    case FollowAct.EnterRoom: EnterRoom(s.Room); break;
                    case FollowAct.LeaveRoom: LeaveRoom(); break;
                    case FollowAct.LeaveMap: LeaveNewPlaces(); break;
                    default:
                        double i, j;
                        if (level == 2 && t.Kind == WhereKind.Street && crowd.StreetPosition(following, out i, out j)) WorldArt.FollowPoint(i, j, seconds);
                        break;
                }
            }
            finally { followDriving = false; }
        }

        /// <summary>The list of the accounts, each with where it is now, as a pixel menu: choosing one follows it.</summary>
        void ShowFollowMenu()
        {
            if (crowd == null || accounts == null) return;
            List<MenuEntry> list = new List<MenuEntry>();
            list.Add(MenuEntry.Head(Loc.T("Follow")));
            foreach (Account a in accounts)
            {
                Whereabouts w = crowd.WhereIs(a.Name);
                if (w.Kind == WhereKind.Nowhere) continue;
                string name = a.Name;
                list.Add(MenuEntry.Toggle(PixelUi.Fit(name, 14) + "  " + w.Text(), following != null && followGoal == FollowGoal.Person && following.Equals(name, StringComparison.OrdinalIgnoreCase), delegate { Follow(name); }));
            }
            if (list.Count == 1) list.Add(MenuEntry.Head(Loc.T("Nobody to follow")));
            list.Add(MenuEntry.Line());
            if (following != null && following.Length > 0)
            {
                string who = following;
                list.Add(MenuEntry.Item(Loc.T("Show the home of {0}", who), delegate { FollowHome(who); }));
                list.Add(MenuEntry.Item(Loc.T("Stop following"), delegate { StopFollow(); }));
            }
            if (level != 0 || following != null) list.Add(MenuEntry.Item(Loc.T("Back to the office"), delegate { BackToOffice(); }));
            ShowMenu(list);
        }
    }
}
