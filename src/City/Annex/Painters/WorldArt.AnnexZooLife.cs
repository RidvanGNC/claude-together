// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;
using System.Drawing;

namespace ClaudeTogether
{
    // What moves in the zoo, drawn from ZooShow: the animals and their food, the keepers, the visitors and the little train (docs/rework/10, phase 20).
    static partial class WorldArt
    {
        static void ZooLife(List<Item> items, Iso g, double seconds, AnimFrame f)
        {
            foreach (ZooAnimal each in ZooShow.Animals) ZooAnimalItem(items, g, each, seconds);
            foreach (Habitat each in ZooSheet.Habitats)
            {
                ZooPerson feeder = ZooShow.Feeder(each, seconds), raker = ZooShow.Raker(each, seconds);
                if (feeder.Shown && ZooSees(g, feeder.I, feeder.J, 40)) ZooKeeperItem(items, g, feeder, seconds);
                if (raker.Shown && ZooSees(g, raker.I, raker.J, 40)) ZooKeeperItem(items, g, raker, seconds);
            }
            for (int party = 0; party < ZooShow.Parties; party++)
                for (int member = 0; member < ZooShow.PartySize(party); member++)
                {
                    ZooPerson p = ZooShow.Visitor(party, member, seconds);
                    if (p.Shown && ZooSees(g, p.I, p.J, 40)) ZooVisitorItem(items, g, p, seconds);
                }
            for (int member = 0; member <= ZooShow.ClassSize; member++)
            {
                ZooPerson p = ZooShow.Pupil(member, seconds);
                if (p.Shown && ZooSees(g, p.I, p.J, 40)) ZooVisitorItem(items, g, p, seconds);
            }
            for (int car = 0; car < ZooShow.Cars; car++) ZooTrainItem(items, g, car, seconds);
        }

        // ---------- the animals ----------

        static void ZooAnimalItem(List<Item> items, Iso g, ZooAnimal a, double seconds)
        {
            ZooBeast b = ZooShow.At(a, seconds);
            if (ZooShow.Feeding(a.Home, seconds) && !b.Moving && ZooSees(g, a.FeedI, a.FeedJ, 40))
            {
                double fj = a.FeedJ + a.Radius * 0.8;
                AnimalKind kind = a.Look.Kind;
                bool predator = a.Home.Predator;
                int fx = g.X(a.FeedI, fj), fy = g.Y(a.FeedI, fj, 0);
                items.Add(MkAt(g, ItemKind.Prop, a.FeedI, fj, delegate(Px q) { ZooFood(q, fx, fy, kind, predator); }));
            }
            if (!ZooSees(g, b.I, b.J, 90)) return;
            AnimalPose pose = b.Pose;
            int frame = AnimalMotion.FrameAt(a.Look.Kind, pose, b.Walked, seconds + a.Radius * 7);
            int heading = Posing.Heading(b.Di, b.Dj);
            Sprite s = AnimalSprite(a.Look, pose, frame, heading);
            int x = g.X(b.I, b.J), y = g.Y(b.I, b.J, 0);
            double r = a.Radius * 0.75;
            bool water = b.InWater;
            AnimalLook look = a.Look;
            double radius = a.Radius;
            items.Add(Mk(ItemKind.Walker, new Box3(b.I - r, b.I + r, b.J - r, b.J + r, 0, Math.Max(8, s.Ay)), x - s.Ax, y - s.Ay, x - s.Ax + s.Bmp.Width, y - s.Ay + s.Bmp.Height + 6, delegate(Px q)
            {
                if (water) ZooRipples(q, x, y, radius, seconds);
                DrawAnimal(q, look, pose, frame, heading, x, y, !water);
            }));
        }

        static void ZooRipples(Px p, int x, int y, double radius, double seconds)
        {
            int light = Pal.C(Ramp.Sea, 3);
            for (int k = 0; k < 2; k++)
            {
                double grow = (seconds * 0.5 + k * 0.5) % 1.0;
                int wide = (int)(radius * 24 * (0.8 + grow * 0.7)), high = wide / 2, alpha = (int)(190 * (1 - grow));
                for (int n = 0; n < 18; n++)
                {
                    double a = n * Math.PI / 9;
                    p.RA(x + (int)(Math.Cos(a) * wide), y + (int)(Math.Sin(a) * high), 2, 1, light, alpha);
                }
            }
        }

        static void ZooFood(Px p, int x, int y, AnimalKind kind, bool predator)
        {
            for (int k = 0; k < 9; k++)
            {
                int dx = (City.Hash(k, (int)kind, 83) % 13) - 6, dy = (City.Hash((int)kind, k, 89) % 7) - 3;
                if (kind == AnimalKind.Penguin) { p.R(x + dx, y + dy, 4, 2, Pal.Shift(0xC8D4DE)); p.R(x + dx + 4, y + dy, 1, 2, Pal.Shift(0x7E8C99)); }
                else if (predator) p.R(x + dx / 2, y + dy / 2, 4, 3, Pal.Shift(k % 3 == 0 ? 0xE8DCC8 : 0xB4463C));
                else if (kind == AnimalKind.Monkey) p.R(x + dx, y + dy, 3, 3, Pal.Shift(k % 3 == 0 ? 0xF2C230 : k % 3 == 1 ? 0xD8503C : 0x86B842));
                else if (kind == AnimalKind.Flamingo) p.R(x + dx, y + dy, 2, 2, Pal.Shift(0xE88A74));
                else p.R(x + dx, y + dy, 5, 2, Pal.Shift(k % 2 == 0 ? 0xC8A84C : 0x9CA83C));
            }
        }

        // ---------- the people ----------

        static void ZooKeeperItem(List<Item> items, Iso g, ZooPerson m, double seconds)
        {
            ZooPerson p = m;
            int x = g.X(p.I, p.J), y = g.Y(p.I, p.J, 0);
            PoseKind pose = p.Doing == 3 ? PoseKind.Dig : p.Doing == 2 ? PoseKind.ArmsUp : p.Doing == 1 && p.Moving ? PoseKind.Carry : p.Moving ? PoseKind.Walk : PoseKind.Stand;
            int frame = pose == PoseKind.Stand ? 0 : Posing.FrameAt(pose, p.Walked, seconds + p.Style % 7);
            int heading = Posing.Heading(p.Di, p.Dj);
            items.Add(MkAt(g, ItemKind.Walker, p.I, p.J, delegate(Px q)
            {
                DrawFigure(q, Casting.Of(p.Style, p.Sort), pose, frame, heading, x, y, true);
                if (p.Doing == 1) { q.R(x + 3, y - 8, 5, 4, Pal.Shift(0x8C98A4)); q.R(x + 3, y - 9, 5, 1, Pal.Shift(0x5A6470)); }
                else if (p.Doing == 2)
                {
                    // what flies over the barrier
                    double t = (seconds % 1.6) / 1.6;
                    q.R(x + 2, y - 22 - (int)(Math.Sin(t * Math.PI) * 9) + (int)(t * 12), 3, 2, Pal.Shift(0xC89A4C));
                }
                else if (p.Doing == 3) { q.R(x + (p.Di > 0 ? 6 : -9), y - 2, 4, 1, Pal.Shift(0x6A5038)); }
            }));
        }

        static void ZooVisitorItem(List<Item> items, Iso g, ZooPerson m, double seconds)
        {
            ZooPerson p = m;
            int x = g.X(p.I, p.J), y = g.Y(p.I, p.J, 0);
            PoseKind pose = p.Moving ? PoseKind.Walk : p.Doing == 5 ? PoseKind.Cheer : PoseKind.Stand;
            int frame = pose == PoseKind.Stand ? 0 : Posing.FrameAt(pose, p.Walked, seconds + p.Style % 5);
            annexHeads.Add(new Head(p.Style, p.I, p.J, 0, 0));
            items.Add(MkAt(g, ItemKind.Walker, p.I, p.J, delegate(Px q) { DrawFigure(q, Casting.Of(p.Style, p.Sort), pose, frame, Posing.Heading(p.Di, p.Dj), x, y, true); }));
        }

        // ---------- the little train ----------

        static void ZooTrainItem(List<Item> items, Iso g, int car, double seconds)
        {
            double i, j, di, dj;
            ZooShow.TrainCar(car, seconds, out i, out j, out di, out dj);
            if (!ZooSees(g, i, j, 60)) return;
            bool engine = car == 0 || car == ZooShow.Cars - 1, along = Math.Abs(di) > 0.5, riders = ZooShow.TrainRuns(seconds);
            // the nose of an engine points away from the train
            int nose = (along ? di : dj) * (car == 0 ? 1 : -1) > 0 ? 1 : -1;
            string key = "zoo:train:" + (engine ? "e" + nose : "w" + car + (riders ? "r" : "")) + (along ? "i" : "j") + (Pal.Night ? "n" : "d");
            Sprite s = AnnexSprite(key, delegate { return engine ? MakeZooEngine(along, nose) : MakeZooWagon(along, car, riders); });
            int x = g.X(i, j), y = g.Y(i, j, 0);
            double hi = along ? 0.68 : 0.4, hj = along ? 0.4 : 0.68;
            items.Add(Mk(ItemKind.Car, new Box3(i - hi, i + hi, j - hj, j + hj, 0, 24), x - s.Ax, y - s.Ay, x - s.Ax + s.Bmp.Width, y - s.Ay + s.Bmp.Height, delegate(Px q) { Stamp(q, s, x, y); }));
        }

        // a box of a car of the train: a along the train, c across it
        static void CarBoxOf(RayScene s, bool along, RMat m, double a0, double a1, double c0, double c1, double z0, double z1)
        {
            if (along) s.Box(m, a0, a1, c0, c1, z0, z1); else s.Box(m, c0, c1, a0, a1, z0, z1);
        }

        static void CarWheels(RayScene s, bool along)
        {
            RMat tyre = RMat.Of(Ramp.Dark, 1), hub = RMat.Of(Ramp.Steel, 2);
            foreach (double a in new[] { -10.0, 10.0 })
                foreach (double c in new[] { -8.0, 8.0 })
                {
                    s.Sphere(tyre, along ? a : c, along ? c : a, 3, 3);
                    s.Sphere(hub, along ? a : c * 1.15, along ? c * 1.15 : a, 3, 1.2);
                }
        }

        static Sprite MakeZooEngine(bool along, int nose)
        {
            RayScene s = new RayScene();
            RMat body = RMat.Of(Ramp.Green, 2), trim = RMat.Of(Ramp.Yellow, 2), dark = RMat.Of(Ramp.Dark, 1), roof = RMat.Of(Ramp.Red, 2), glass = Pal.Night ? RMat.Lamp(Pal.WarmLight) : RMat.Of(Ramp.Glass, 1);
            CarWheels(s, along);
            CarBoxOf(s, along, dark, -15, 15, -8, 8, 3, 6);
            CarBoxOf(s, along, body, -13, 13, -7.5, 7.5, 6, 12);
            CarBoxOf(s, along, trim, -13.4, 13.4, -7.9, 7.9, 10.5, 12);
            // the cab behind, the round nose in front
            CarBoxOf(s, along, glass, -nose * 12, -nose * 2, -6.8, 6.8, 12, 19);
            foreach (double a in new[] { -12.0, -2.0 })
                foreach (double c in new[] { -6.8, 6.0 }) CarBoxOf(s, along, body, nose > 0 ? a : -a - 1, nose > 0 ? a + 1 : -a, c, c + 0.8, 12, 19);
            CarBoxOf(s, along, roof, nose > 0 ? -14 : 1, nose > 0 ? -1 : 14, -8.4, 8.4, 19, 21.5);
            s.Sphere(body, along ? nose * 9 : 0, along ? 0 : nose * 9, 12, 5.5);
            s.Frustum(dark, 'z', along ? nose * 5 : 0, along ? 0 : nose * 5, 13, 8, 2, 2.6, 8);
            s.Sphere(Pal.Night ? RMat.Lamp(Pal.WarmLight) : trim, along ? nose * 14.4 : 0, along ? 0 : nose * 14.4, 9, 1.8);
            return s.Render(true);
        }

        static Sprite MakeZooWagon(bool along, int number, bool riders)
        {
            RayScene s = new RayScene();
            Ramp colour = number == 1 ? Ramp.Red : number == 2 ? Ramp.Blue : Ramp.Orange;
            RMat body = RMat.Of(colour, 2), dark = RMat.Of(Ramp.Dark, 1), roof = RMat.Of(Ramp.Cream, 2), post = RMat.Of(Ramp.Steel, 2), skin = RMat.Of(Ramp.Sand, 2);
            CarWheels(s, along);
            CarBoxOf(s, along, dark, -15, 15, -8, 8, 3, 5);
            CarBoxOf(s, along, body, -14, 14, -8, -6.5, 5, 11);
            CarBoxOf(s, along, body, -14, 14, 6.5, 8, 5, 11);
            CarBoxOf(s, along, body, -14, -12.5, -8, 8, 5, 11);
            CarBoxOf(s, along, body, 12.5, 14, -8, 8, 5, 11);
            for (int k = 0; riders && k < 3; k++)
            {
                if (City.Hash(number, k, 97) % 4 == 0) continue;
                double a = -8 + k * 8, c = (City.Hash(k, number, 101) % 3 - 1) * 2.5;
                RMat shirt = RMat.Of(City.Hash(number, k, 103) % 2 == 0 ? Ramp.Yellow : Ramp.Green, 2);
                CarBoxOf(s, along, shirt, a - 2.4, a + 2.4, c - 2.4, c + 2.4, 6, 13);
                s.Sphere(skin, along ? a : c, along ? c : a, 15.5, 2.8);
                s.Sphere(RMat.Of(Ramp.Wood, 0), along ? a : c, along ? c : a, 17, 2.4);
            }
            foreach (double a in new[] { -13.5, 12.7 })
                foreach (double c in new[] { -7.7, 6.9 }) CarBoxOf(s, along, post, a, a + 0.8, c, c + 0.8, 11, 21);
            CarBoxOf(s, along, roof, -15, 15, -8.8, 8.8, 21, 23);
            return s.Render(true);
        }
    }
}
