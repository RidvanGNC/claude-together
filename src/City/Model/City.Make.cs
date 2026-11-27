// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    // Making a lot: what stands on it, by kind.
    static partial class City
    {
        static CityLot Make(int bi, int bj)
        {
            CityLot l = new CityLot();
            l.Bi = bi; l.Bj = bj; l.A = bi * P + 3; l.B = bj * P + 3;
            int h = HS(bi, bj, 1);
            for (int x = 0; x < 5; x++) for (int y = 0; y < 5; y++) l.Tiles[x, y] = Ground.Grass;
            if (bj == CityMap.BeachBj)                                              // the things of the coast
            {
                l.Kind = LotKind.Beach; l.A = bi * P; l.B = CityMap.PavJ;
                CityMap.FillBeachLot(l, bi);
                return l;
            }
            if (bi < CityMap.BiMin || bi > CityMap.BiMax || bj < CityMap.BjMin || bj > CityMap.BjMax) { l.Kind = LotKind.Part; return l; }
            MapWing wing = CityMap.WingAt(bi, bj);
            l.Kind = wing != null ? LotKind.Wing : BaseKind(bi, bj);
            if (l.Kind == LotKind.Airport) { FillAirport(l); return l; }
            if (l.Kind == LotKind.Forecourt) { FillForecourt(l); return l; }
            int a = l.A, b = l.B;
            switch (l.Kind)
            {
                case LotKind.School:
                    {
                        CityBuilding sc = new CityBuilding();
                        sc.I0 = a + 0.1; sc.J0 = b + 0.5; sc.W = 4.8; sc.D = 3.2; sc.Floors = 3; sc.FloorH = 12; sc.Kind = 20;
                        sc.Wall = 0xB05642; sc.Roof = 0x5A5560; sc.Trim = 0xF2EEE6; sc.Seed = h; sc.DoorI = sc.I0 + 2.4;
                        l.Buildings.Add(sc);
                        FrontPlaza(l, sc);
                        AddProp(l, a + 0.4, b + 4.4, 12, 1); AddTree(l, a + 4.7, b + 4.5, 0, h); AddProp(l, a + 4.1, b + 4.3, 0, 0); AddProp(l, a + 1.0, b + 4.5, 6, h);
                        break;
                    }
                case LotKind.Yard:
                    // the school yard: a court with lines, hoops, a climbing frame and swings, a low fence, trees
                    for (int x = 0; x < 5; x++) for (int y = 0; y < 5; y++) l.Tiles[x, y] = (x >= 1 && x <= 3 && y >= 1 && y <= 3) ? Ground.Court : Ground.Grass;
                    AddProp(l, a + 1.1, b + 2.0, 49, 0); AddProp(l, a + 3.9, b + 2.0, 49, 1); AddProp(l, a + 0.5, b + 0.6, 50, 0); AddProp(l, a + 4.4, b + 0.7, 51, 0);
                    AddTree(l, a + 0.4, b + 4.4, 0, h); AddTree(l, a + 4.6, b + 4.4, 4, h >> 2); AddProp(l, a + 2.5, b + 4.5, 0, 0);
                    for (int x = 0; x < 5; x++) AddProp(l, a + x + 0.5, b + 4.75, 2, h + x);
                    break;
                case LotKind.Gym:
                    {
                        CityBuilding gy = new CityBuilding();
                        gy.I0 = a + 0.2; gy.J0 = b + 0.3; gy.W = 4.6; gy.D = 4.0; gy.Floors = 1; gy.FloorH = 28; gy.Kind = 21;
                        gy.Wall = 0xC9C2B0; gy.Roof = 0x3F68CC; gy.Trim = 0xF2EEE6; gy.Seed = h; gy.DoorI = gy.I0 + 2.3;
                        l.Buildings.Add(gy);
                        for (int x = 0; x < 5; x++) l.Tiles[x, 4] = Ground.Plaza;
                        l.Tiles[2, 4] = Ground.Path;
                        AddTree(l, a + 0.3, b + 4.5, 3, h); AddTree(l, a + 4.7, b + 4.5, 3, h >> 3); AddProp(l, a + 4.0, b + 4.5, 0, 0);
                        break;
                    }
                case LotKind.Fire:
                    {
                        CityBuilding fs = new CityBuilding();
                        fs.I0 = a + 0.2; fs.J0 = b + 0.3; fs.W = 4.6; fs.D = 3.2; fs.Floors = 2; fs.FloorH = 14; fs.Kind = 22;
                        fs.Wall = 0xB05642; fs.Roof = 0x5A5560; fs.Trim = 0xF2EEE6; fs.Seed = h; fs.DoorI = fs.I0 + 2.3;
                        l.Buildings.Add(fs);
                        for (int x = 0; x < 5; x++) { l.Tiles[x, 3] = Ground.Slab; l.Tiles[x, 4] = Ground.Slab; }
                        AddProp(l, a + 1.4, b + 4.1, 52, 0); AddProp(l, a + 4.5, b + 4.4, 12, 0); AddProp(l, a + 3.3, b + 4.6, 38, 0);
                        break;
                    }
                case LotKind.Hospital:
                    {
                        CityBuilding hp = new CityBuilding();
                        hp.I0 = a + 0.1; hp.J0 = b + 0.3; hp.W = 4.8; hp.D = 3.7; hp.Floors = 5; hp.FloorH = 10; hp.Kind = 23;
                        hp.Wall = 0xE8ECEE; hp.Roof = 0x6A7078; hp.Trim = 0xF2EEE6; hp.Seed = h; hp.DoorI = hp.I0 + 2.4;
                        l.Buildings.Add(hp);
                        FrontPlaza(l, hp);
                        AddProp(l, a + 4.5, b + 4.4, 52, 1); AddTree(l, a + 0.4, b + 4.5, 5, h); AddProp(l, a + 1.1, b + 4.3, 0, 0);
                        break;
                    }
                case LotKind.Post:
                    {
                        CityBuilding po = new CityBuilding();
                        po.I0 = a + 0.6; po.J0 = b + 0.6; po.W = 3.8; po.D = 3.0; po.Floors = 2; po.FloorH = 12; po.Kind = 24;
                        po.Wall = 0xE2CFA6; po.Roof = 0x7A3B34; po.Trim = 0xF2EEE6; po.Seed = h; po.DoorI = po.I0 + 1.9;
                        l.Buildings.Add(po);
                        FrontPlaza(l, po);
                        AddProp(l, a + 0.4, b + 4.2, 53, 0); AddProp(l, a + 4.5, b + 4.2, 53, 1); AddTree(l, a + 0.3, b + 0.3, 0, h); AddTree(l, a + 4.7, b + 0.4, 3, h >> 3);
                        break;
                    }
                case LotKind.Station:
                    {
                        for (int x = 0; x < 5; x++) for (int y = 0; y < 5; y++) l.Tiles[x, y] = Ground.Plaza;
                        CityBuilding st = new CityBuilding();
                        st.I0 = a + 0.1; st.J0 = b + 0.1; st.W = 4.8; st.D = 3.9; st.Floors = 2; st.FloorH = 15; st.Kind = 25;
                        st.Wall = 0xC9C2B0; st.Roof = 0x6A7078; st.Trim = 0xF2EEE6; st.Seed = h; st.DoorI = st.I0 + 2.4;
                        l.Buildings.Add(st);
                        for (int x = 0; x < 5; x++) l.Tiles[x, 4] = Ground.Plaza;
                        l.Tiles[2, 4] = Ground.Path;
                        AddProp(l, a + 0.4, b + 4.5, 12, 0); AddProp(l, a + 4.6, b + 4.5, 0, 0); AddTree(l, a + 1.0, b + 4.6, 0, h);
                        break;
                    }
                case LotKind.River:
                    // the parapets of the bridges where the streets along i cross the river
                    for (int kk = bj + 1; kk >= (bj == CityMap.BjMin ? bj : bj + 1); kk--)
                        {
                            double ra, rb; CityFlow.StripOf(1, kk, out ra, out rb);                   // beside the road, also beside the wide avenue
                            for (int x = CityMap.RiverI0; x <= CityMap.RiverI1; x++) { AddProp(l, x, ra - 0.85, 40, 0); AddProp(l, x, rb + 0.85, 40, 0); }
                        }
                    for (int jj = bj * P; jj < bj * P + P; jj++) if (GroundAtRaw(CityMap.RiverI0, jj) == Ground.Water) CityMap.AddRiverBarriers(l.Props, jj);
                    AddProp(l, CityMap.RiverI0 + 0.35, b + 0.5, 18, h); AddProp(l, CityMap.RiverI1 + 0.65, b + 3.5, 18, h >> 3);       // reeds in the water
                    break;
                case LotKind.Site:
                    MakeSite(l, a, b, h);
                    break;
                case LotKind.Mall:
                    {
                        CityBuilding m = new CityBuilding();
                        m.I0 = a + 0.1; m.J0 = b + 0.3; m.W = 4.8; m.D = 4.1; m.Floors = 3; m.FloorH = 15; m.Kind = 15;
                        m.Wall = 0xC9C2B0; m.Roof = 0x6A7078; m.Trim = 0xF2EEE6; m.Seed = h; m.DoorI = m.I0 + 2.4;
                        l.Buildings.Add(m);
                        CityBuilding br = new CityBuilding();
                        br.I0 = m.I0 + m.W; br.J0 = m.J0 + 1.2; br.W = P - m.W; br.D = 1.6; br.Floors = 1; br.Z0 = 30; br.FloorH = 40; br.Kind = 13; br.Wall = m.Wall; br.Roof = 0x6A7078; br.Trim = 0xE8ECEE; br.Seed = h; br.DoorI = br.I0;
                        l.Buildings.Add(br);
                        for (int x = 0; x < 5; x++) { l.Tiles[x, 4] = Ground.Plaza; }
                        l.Tiles[2, 4] = l.Tiles[2, 3] = Ground.Path;
                        AddProp(l, a + 0.4, b + 4.4, 12, 0); AddProp(l, a + 4.6, b + 4.4, 12, 1); AddProp(l, a + 1.3, b + 4.5, 6, h); AddProp(l, a + 3.7, b + 4.5, 6, h >> 2);
                        break;
                    }
                case LotKind.Garage:
                    {
                        CityBuilding gg = new CityBuilding();
                        gg.I0 = a + 0.2; gg.J0 = b + 0.4; gg.W = 4.6; gg.D = 4.2; gg.Floors = 6; gg.FloorH = 9; gg.Kind = 16;
                        gg.Wall = 0xA8A8A0; gg.Roof = 0x6A7078; gg.Trim = 0xE8ECEE; gg.Seed = h; gg.DoorI = gg.I0 + 2.3;
                        l.Buildings.Add(gg);
                        for (int x = 0; x < 5; x++) l.Tiles[x, 4] = Ground.Parking;
                        AddProp(l, a + 4.8, b + 4.5, 1, 0); AddTree(l, a + 0.3, b + 4.6, 3, h);
                        break;
                    }
                case LotKind.Library:
                    {
                        CityBuilding lb = new CityBuilding();
                        lb.I0 = a + 0.3; lb.J0 = b + 0.3; lb.W = 4.4; lb.D = 3.4; lb.Floors = 2; lb.FloorH = 20; lb.Kind = 18;
                        lb.Wall = 0xE6DCC4; lb.Roof = 0x7A7F8C; lb.Trim = 0xF2EEE6; lb.Seed = h; lb.DoorI = lb.I0 + 2.2;
                        l.Buildings.Add(lb);
                        for (int x = 0; x < 5; x++) { l.Tiles[x, 4] = Ground.Plaza; l.Tiles[x, 3] = Ground.Plaza; }
                        l.Tiles[2, 3] = l.Tiles[2, 4] = Ground.Path;
                        AddTree(l, a + 0.3, b + 4.5, 0, h); AddTree(l, a + 4.7, b + 4.5, 0, h >> 3); AddProp(l, a + 1.1, b + 4.3, 0, 0); AddProp(l, a + 3.9, b + 4.3, 0, 0);
                        AddProp(l, a + 2.5, b + 4.9, 6, h);
                        break;
                    }
                case LotKind.Funfair:
                    MakeFunfair(l, a, b, bj, h);
                    break;
                case LotKind.Wing:
                    {
                        // a long complex of flats: wings in the same colour, side by side with a walk between them and a bridge over the walk
                        int hw = HS(wing.Bi0, wing.Bj0, 5);
                        CityBuilding f = new CityBuilding();
                        if (wing.AlongI) { f.I0 = a + 0.1; f.J0 = b + 1.2; f.W = 4.8; f.D = 2.6; }
                        else { f.I0 = a + 0.2; f.J0 = b + 0.3; f.W = 4.6; f.D = 4.4; }
                        f.Floors = 6 + (hw >> 4) % 3 + (wing.Index == 1 ? 1 : 0); f.FloorH = 9; f.Kind = 10;
                        f.Wall = FlatWalls[(hw >> 3) % FlatWalls.Length]; f.Roof = 0x5A5560; f.Trim = 0xDDD6C8; f.Seed = hw + wing.Index * 17; f.DoorI = f.I0 + f.W / 2;
                        l.Buildings.Add(f);
                        FrontPlaza(l, f);
                        if (wing.Index < wing.Count - 1)
                        {
                            CityBuilding br = new CityBuilding();
                            if (wing.AlongI) { br.I0 = f.I0 + f.W; br.J0 = f.J0 + 0.5; br.W = P - f.W; br.D = 1.6; }
                            else { br.I0 = f.I0 + 1.5; br.J0 = f.J0 + f.D; br.W = 1.6; br.D = P - f.D; }
                            br.Floors = 1; br.Z0 = 27; br.FloorH = 37; br.Kind = 13; br.Wall = f.Wall; br.Roof = 0x6A7078; br.Trim = 0xE8ECEE; br.Seed = hw; br.DoorI = br.I0;
                            l.Buildings.Add(br);
                        }
                        AddTree(l, a + 0.4, b + 4.4, 1, h); AddTree(l, a + 4.6, b + 4.4, 0, h >> 3);
                        AddProp(l, a + 2.6, b + 4.5, 6, h);
                        break;
                    }
                case LotKind.Plaza:
                    {
                        // a glass tower with a low glass pavilion beside it, and a paved square with a fountain in front
                        CityBuilding t = new CityBuilding();
                        t.I0 = a + 0.3; t.J0 = b + 0.2; t.W = 2.8; t.D = 2.8; t.Floors = 11 + (h >> 3) % 6; t.FloorH = 9; t.Kind = 11;
                        t.Wall = 0x5C94BA; t.Roof = 0x6A7078; t.Trim = 0xE8ECEE; t.Seed = h; t.DoorI = t.I0 + 1.4;
                        l.Buildings.Add(t);
                        CityBuilding pv = new CityBuilding();
                        pv.I0 = a + 3.3; pv.J0 = b + 1.0; pv.W = 1.6; pv.D = 2.0; pv.Floors = 2; pv.FloorH = 11; pv.Kind = 12;
                        pv.Wall = 0x8EC0DE; pv.Roof = 0x6A7078; pv.Trim = 0xE8ECEE; pv.Seed = h >> 2; pv.DoorI = pv.I0 + 0.8;
                        l.Buildings.Add(pv);
                        for (int x = 0; x < 5; x++) { l.Tiles[x, 3] = Ground.Plaza; l.Tiles[x, 4] = Ground.Plaza; }
                        l.Tiles[3, 3] = l.Tiles[3, 4] = Ground.Path;
                        AddProp(l, a + 1.5, b + 3.9, 13, 0);
                        AddTree(l, a + 0.4, b + 4.5, 0, h); AddTree(l, a + 4.6, b + 4.5, 3, h >> 3);
                        AddProp(l, a + 2.9, b + 4.5, 0, 0);
                        break;
                    }
                case LotKind.Ours:
                    {
                        CityBuilding o = new CityBuilding();
                        o.I0 = WorldScene.OfficeI0; o.J0 = WorldScene.OfficeJ0; o.W = WorldScene.OfficeW; o.D = WorldScene.OfficeD;
                        o.Floors = WorldScene.OfficeFloors; o.FloorH = WorldScene.FloorHeight; o.Kind = 4;
                        o.Wall = 0xE3CFA6; o.Roof = 0x8A4B3A; o.Trim = 0xF2EEE6; o.Seed = 4; o.Name = "office"; o.DoorI = WorldScene.DoorI;
                        l.Buildings.Add(o);
                        for (int x = 0; x < 5; x++) { l.Tiles[x, 3] = Ground.Plaza; l.Tiles[x, 4] = Ground.Plaza; }
                        l.Tiles[1, 3] = l.Tiles[1, 4] = Ground.Path;
                        l.Tiles[4, 0] = l.Tiles[4, 1] = l.Tiles[4, 2] = Ground.Flowers;
                        AddTree(l, a + 0.3, b - 0.25, 0, 7);
                        AddProp(l, a + 0.2, b + 4.2, 6, 1); AddProp(l, a + 2.9, b + 3.75, 6, 2);
                        break;
                    }
                case LotKind.House:
                    AddHouse(l, a + 1.0, b + 0.5, 2, 2, h, 0);
                    AddYard(l, h);
                    break;
                case LotKind.Houses:
                    AddHouse(l, a, b + 0.5, 2, 2, h, 1);
                    AddHouse(l, a + 3, b + 1.0, 2, 2, h >> 5, 2);
                    AddYard(l, h);
                    break;
                case LotKind.Apartment:
                    {
                        CityBuilding f = new CityBuilding();
                        f.I0 = a + 1; f.J0 = b + 0.5; f.W = 3; f.D = 3; f.Floors = 5 + h % 3; f.FloorH = 9; f.Kind = 1;
                        f.Wall = FlatWalls[(h >> 3) % FlatWalls.Length]; f.Roof = 0x5A5560; f.Trim = 0xDDD6C8; f.Seed = h; f.DoorI = f.I0 + 1.5;
                        l.Buildings.Add(f);
                        FrontPlaza(l, f);
                        AddTree(l, a + 0.4, b + 4.4, 1, h); AddTree(l, a + 4.6, b + 4.3, 0, h >> 3); AddTree(l, a + 4.5, b + 0.4, 3, h >> 5);
                        AddProp(l, a + 0.3, b + 1.5, 4, h);
                        break;
                    }
                case LotKind.Office:
                    {
                        CityBuilding f = new CityBuilding();
                        f.I0 = a + 0.5; f.J0 = b + 0.3; f.W = 4; f.D = 3; f.Floors = 3 + h % 2; f.FloorH = 10; f.Kind = 2;
                        f.Wall = OfficeWalls[(h >> 3) % OfficeWalls.Length]; f.Roof = 0x6A7078; f.Trim = 0xE8ECEE; f.Seed = h; f.DoorI = f.I0 + 2;
                        l.Buildings.Add(f);
                        FrontPlaza(l, f);
                        AddTree(l, a + 0.3, b + 4.3, 0, h); AddTree(l, a + 4.6, b + 4.4, 2, h >> 4);
                        AddProp(l, a + 2.7, b + 4.4, 0, h);
                        break;
                    }
                case LotKind.Shop:
                    {
                        CityBuilding f = new CityBuilding();
                        f.I0 = a; f.J0 = b + 0.8; f.W = 5; f.D = 2; f.Floors = 1 + h % 2; f.FloorH = 12; f.Kind = 3;
                        f.Wall = ShopWalls[(h >> 3) % ShopWalls.Length]; f.Roof = 0x7A5A4A; f.Trim = 0xF0E8D8; f.Seed = h; f.DoorI = f.I0 + 3.5;
                        l.Buildings.Add(f);
                        for (int x = 0; x < 5; x++) { l.Tiles[x, 3] = Ground.Plaza; l.Tiles[x, 4] = Ground.Plaza; }
                        AddTree(l, a + 0.4, b + 0.2, 0, h); AddTree(l, a + 4.5, b + 0.3, 3, h >> 3);
                        AddProp(l, a + 1.3, b + 3.7, 0, h); AddProp(l, a + 4.6, b + 4.5, 6, h);
                        break;
                    }
                case LotKind.Bank:
                    AddPublic(l, 5, a + 0.3, b + 0.4, 4.4, 3.0, 2, 30, 0xB8B4A8, 0x6A6F7C, h, 2.2);
                    AddTree(l, a + 0.2, b + 4.4, 0, h); AddTree(l, a + 4.7, b + 4.3, 3, h >> 3);
                    AddProp(l, a + 4.85, b + 4.5, 12, 0); AddProp(l, a + 0.5, b + 4.2, 6, h);
                    break;
                case LotKind.Mosque:
                    AddPublic(l, 6, a + 0.4, b + 0.5, 4.0, 3.0, 1, 24, 0xEADFC4, 0x2E8A62, h, 1.5);
                    for (int x = 0; x < 5; x++) l.Tiles[x, 4] = Ground.Plaza;
                    for (int x = 1; x < 4; x++) l.Tiles[x, 3] = Ground.Plaza;
                    AddTree(l, a + 0.2, b + 4.5, 1, h); AddTree(l, a + 4.7, b + 4.4, 0, h >> 2); AddTree(l, a + 0.3, b + 0.15, 1, h >> 4);
                    AddProp(l, a + 4.6, b + 3.4, 0, h);
                    break;
                case LotKind.Police:
                    AddPublic(l, 7, a + 0.4, b + 0.3, 4.0, 3.0, 2, 24, 0xDDE3EE, 0x3A56A0, h, 2.0);
                    AddTree(l, a + 0.2, b + 4.4, 3, h); AddTree(l, a + 4.7, b + 4.4, 3, h >> 3);
                    AddProp(l, a + 4.2, b + 3.65, 11, 1); AddProp(l, a + 4.8, b + 2.8, 12, 1);          // beside the footbridge stair, clear of it
                    break;
                case LotKind.Doner:
                    AddPublic(l, 8, a + 0.8, b + 0.7, 3.2, 2.4, 1, 26, 0xD8B890, 0xB8342E, h, 1.6);
                    AddTree(l, a + 0.3, b + 0.3, 0, h); AddTree(l, a + 4.7, b + 0.4, 3, h >> 3);
                    AddProp(l, a + 1.3, b + 3.9, 8, 1); AddProp(l, a + 2.7, b + 4.1, 8, 2); AddProp(l, a + 4.4, b + 3.6, 6, 3);
                    break;
                case LotKind.Coffee:
                    AddPublic(l, 9, a + 0.6, b + 0.7, 3.4, 2.4, 1, 26, 0xB8845A, 0x7A4A2A, h, 1.7);
                    AddTree(l, a + 0.3, b + 0.3, 2, h); AddTree(l, a + 4.7, b + 0.5, 0, h >> 3);
                    AddProp(l, a + 1.2, b + 3.8, 8, 3); AddProp(l, a + 2.6, b + 4.1, 8, 0); AddProp(l, a + 4.2, b + 3.6, 6, 1);
                    break;
                case LotKind.Park:
                    // a cross of paths round a fountain on a small plaza, flower beds, a bench in each quarter turned towards its path, a tree in each corner
                    for (int x = 0; x < 5; x++) { l.Tiles[x, 2] = Ground.Path; l.Tiles[2, x] = Ground.Path; }
                    l.Tiles[2, 2] = Ground.Plaza;
                    l.Tiles[1, 0] = l.Tiles[3, 0] = l.Tiles[1, 4] = l.Tiles[3, 4] = Ground.Flowers;
                    AddTree(l, a + 0.55, b + 0.5, 0, h); AddTree(l, a + 4.45, b + 0.55, 2, h >> 3); AddTree(l, a + 0.5, b + 4.4, 3, h >> 5); AddTree(l, a + 4.5, b + 4.45, 0, h >> 7);
                    AddProp(l, a + 2.5, b + 2.5, 13, 0);
                    AddProp(l, a + 1.15, b + 1.45, 0, 2); AddProp(l, a + 3.85, b + 1.45, 0, 3); AddProp(l, a + 1.5, b + 3.55, 0, 1); AddProp(l, a + 3.5, b + 3.55, 0, 1);
                    AddProp(l, a + 1.0, b + 0.55, 14, 1); AddProp(l, a + 3.9, b + 0.55, 14, 3); AddProp(l, a + 1.0, b + 4.45, 14, 2); AddProp(l, a + 4.0, b + 4.45, 14, 0);
                    AddProp(l, a + 0.45, b + 2.5, 17, 1); AddProp(l, a + 4.55, b + 2.5, 17, 3); AddTree(l, a + 2.5, b + 0.45, 5, h >> 2); AddTree(l, a + 2.5, b + 4.55, 5, h >> 4);
                    break;
                case LotKind.Pond:
                    // a pond with a path all round it, benches on the path looking at the water, trees on the lawn behind
                    for (int x = 0; x < 5; x++) { l.Tiles[x, 0] = Ground.Path; l.Tiles[x, 4] = Ground.Path; l.Tiles[0, x] = Ground.Path; l.Tiles[4, x] = Ground.Path; }
                    for (int x = 1; x < 4; x++) for (int y = 1; y < 3; y++) l.Tiles[x, y] = Ground.Water;
                    AddTree(l, a + 0.5, b + 0.5, 2, h); AddTree(l, a + 4.5, b + 0.5, 0, h >> 3); AddTree(l, a + 1.5, b + 3.5, 3, h >> 5); AddTree(l, a + 3.5, b + 3.55, 0, h >> 7);
                    AddProp(l, a + 2.5, b + 0.5, 0, 0); AddProp(l, a + 2.5, b + 4.5, 0, 1); AddProp(l, a + 0.5, b + 2.5, 0, 2); AddProp(l, a + 4.5, b + 2.5, 0, 3);
                    AddProp(l, a + 0.55, b + 4.45, 4, 0); AddProp(l, a + 1.5, b + 1.0, 18, 1); AddProp(l, a + 3.4, b + 2.9, 18, 2); AddProp(l, a + 3.8, b + 1.05, 18, 3);
                    break;
            }
            if (bj == 1) for (int sn = 0; sn < CityFlow.StopI.Length; sn++) if (Block((int)Math.Floor(CityFlow.StopI[sn] + 1.0)) == bi) AddProp(l, CityFlow.BridgeI(sn), 19.0, 48, 0);
            if (bj == 1) foreach (double st in CityFlow.StopI) if (Block((int)Math.Floor(st)) == bi) { AddProp(l, st + 0.5, 19.0, 47, 0); }        // the platforms in the middle of the avenue
            if (bj == 2) foreach (CityBuilding bd in l.Buildings) if (bd.J0 < b + 1.0 && bd.Kind != 13) bd.J0 = b + 1.0;      // the first row of the lots south of the avenue is its pavement
            if (l.Kind == LotKind.Site || l.Kind == LotKind.River) return l;                  // no gardens, lamps or street trees on a building site or in the river
            // gardens: shrubs and flowers at the front corners and flower beds along the front, on every lot but ours
            if (l.Kind != LotKind.Ours)
            {
                int g1 = HS(bi, bj, 70), g2 = HS(bi, bj, 71);
                AddProp(l, a + 0.55, b + 4.55, g1 % 2 == 0 ? 17 : 16, g1 >> 3);
                AddProp(l, a + 4.45, b + 4.55, g2 % 2 == 0 ? 16 : 17, g2 >> 3);
                if (l.Kind != LotKind.Park && l.Kind != LotKind.Pond)
                {
                    AddProp(l, a + 1.5, b + 4.62, 14, g1 >> 5);
                    if ((g2 >> 6) % 3 != 0) AddProp(l, a + 3.5, b + 4.62, 14, g2 >> 5);
                    AddTree(l, a + 4.7, b + 2.4 + (g1 % 3) * 0.3, (g2 >> 4) % 2 == 0 ? 5 : 6, g1);
                    if ((g1 >> 6) % 2 == 0) AddTree(l, a + 0.3, b + 2.2, 4, g2);
                }
            }
            // street lamps along the pavements: one on each of the two sides that face a road
            AddProp(l, l.Kind == LotKind.Ours ? a + 4.7 : a + 2.5, bj == 1 ? b + 4.55 : b + 5.2, 1, 0);
            AddProp(l, a + 5.2, b + 2.5, 1, 0);
            // a few traffic signs on the corners (not too many; only where there are cars)
            if (l.Kind != LotKind.Ours && bj != 2 && CityMap.IsCarLine(1, bi) && CityMap.IsCarLine(0, bj))
            {
                int sg = HS(bi, bj, 60) % 100;
                if (sg < 18) AddProp(l, a - 0.65, b - 0.7, 7, (h & 1) == 0 ? 3 : 1);
                else if (sg < 32) AddProp(l, a + 5.65, b - 0.7, 10, (h & 1) == 0 ? 2 : 1);
                else if (sg < 42) AddProp(l, a + 2.2, b + 5.2, 9, (h & 1) == 0 ? 0 : 2);
            }
            // beside a walk (a street without cars): benches looking at it, flower tubs and trees on the pavements
            if (l.Kind != LotKind.Ours)
            {
                int w1 = HS(bi, bj, 90);
                if (!CityMap.IsCarLine(0, bj + 1)) { AddProp(l, a + 3.6, b + 5.46, 0, 0); AddProp(l, a + 1.3, b + 5.5, 6, w1); }
                if (!CityMap.IsCarLine(0, bj)) { AddProp(l, a + 1.4, b - 0.46, 0, 1); AddProp(l, a + 3.8, b - 0.5, 6, w1 >> 3); }
                if (!CityMap.IsCarLine(1, bi + 1)) { AddProp(l, a + 5.46, b + 1.6, 0, 2); AddProp(l, a + 5.5, b + 3.7, 6, w1 >> 5); }
                if (!CityMap.IsCarLine(1, bi)) { AddProp(l, a - 0.46, b + 3.2, 0, 3); AddProp(l, a - 0.5, b + 1.0, 6, w1 >> 7); }
            }
            // street trees on the pavements round the lot (not where our own path crosses)
            if (l.Kind != LotKind.Ours)
            {
                for (int k = 0; k < 2; k++)
                {
                    if (CityMap.IsCarLine(0, bj + 1) && bj != 1 && HS(bi, bj, 20 + k) % 100 < 85) AddTree(l, a + 1.2 + k * 2.6, b + 5.25, StreetKind(bi, bj, k), Hash(k, bi, bj));
                    if (CityMap.IsCarLine(1, bi + 1) && HS(bi, bj, 30 + k) % 100 < 85) AddTree(l, a + 5.25, b + 0.9 + k * 2.4, StreetKind(bj, bi, k + 2), Hash(bj, k, bi));
                }
            }
            return l;
        }
    }
}
