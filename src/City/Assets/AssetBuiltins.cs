// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>
    /// The assets that already existed as numbered kinds in the painters, registered with a name, a category, the kind they are sorted as and their size. They are recipe assets
    /// (the painters paint them); they have no views yet, so they are <em>legacy</em> until someone gives them their two views (or marks them symmetric).
    /// </summary>
    static class AssetBuiltins
    {
        static AssetDef Make(string id, string name, string nameTr, string category, string table, int kind, string itemKind, double hi, double hj, double h, double offI, int variants)
        {
            AssetDef d = new AssetDef();
            d.Id = id; d.Name = name; d.NameTr = nameTr; d.Category = category; d.Source = AssetSource.Recipe;
            d.Recipe = "legacy." + table + "." + kind; d.LegacyTable = table; d.LegacyKind = kind; d.ItemKind = itemKind;
            d.Footprint.HalfI = hi; d.Footprint.HalfJ = hj; d.Footprint.Height = h; d.Footprint.OffsetI = offI;
            d.Variants = variants;
            d.Lights = AssetLights.Defaults(table, kind);
            d.Tags.Add("legacy");
            return d;
        }

        public static void Register(AssetRegistry r)
        {
            // props of the lots (kind numbers as in CityProp): id, name, Turkish name, category, kind, kind of thing, half sides and height, offset along i, variants
            Action<int, string, string, string, string, double, double, double, double, int> prop = delegate(int kind, string id, string en, string tr, string cat, double hi, double hj, double h, double offI, int variants)
            {
                string ik = kind == 1 ? "LightPole" : (kind == 7 || kind == 9 || kind == 10 || kind == 28 ? "Sign" : "Prop");
                r.AddBuiltin(Make(id, en, tr, cat, "prop", kind, ik, hi, hj, h, offI, variants));
            };
            prop(0, "prop.street.bench", "Bench", "Bank", "decor/street", 0.55, 0.55, 14, 0, 4);
            prop(1, "prop.street.lamp", "Street lamp", "Sokak lambası", "decor/street", 0.15, 0.15, 48, 0, 1);
            prop(2, "prop.garden.hedge-i", "Hedge along i", "Çit (i yönünde)", "decor/garden", 0.5, 0.2, 14, 0, 1);
            prop(3, "prop.garden.hedge-j", "Hedge along j", "Çit (j yönünde)", "decor/garden", 0.2, 0.5, 14, 0, 1);
            prop(4, "prop.garden.bush", "Bush", "Çalı", "plant/bush", 0.4, 0.4, 20, 0, 4);
            prop(5, "prop.street.bin", "Bin", "Çöp kutusu", "decor/street", 0.2, 0.2, 12, 0, 1);
            prop(6, "prop.garden.tub", "Flower tub", "Çiçek saksısı", "decor/garden", 0.3, 0.3, 18, 0, 4);
            prop(7, "prop.street.sign-stop", "Stop sign", "Dur levhası", "decor/street", 0.15, 0.15, 30, 0, 4);
            prop(8, "prop.garden.table", "Table with a sunshade", "Şemsiyeli masa", "decor/garden", 0.6, 0.6, 34, 0, 4);
            prop(9, "prop.street.sign-speed", "Speed limit sign", "Hız sınırı levhası", "decor/street", 0.15, 0.15, 30, 0, 4);
            prop(10, "prop.street.sign-crossing", "Crossing sign", "Yaya geçidi levhası", "decor/street", 0.15, 0.15, 30, 0, 4);
            prop(11, "prop.emergency.police-car", "Parked police car", "Park etmiş polis arabası", "vehicle/emergency", 0.7, 0.3, 15, 0, 1);
            prop(12, "prop.street.flag", "Flag pole", "Bayrak direği", "decor/street", 0.15, 0.15, 56, 0, 4);
            prop(13, "prop.garden.fountain", "Fountain", "Çeşme", "decor/garden", 1.4, 1.4, 38, 0, 1);
            prop(14, "prop.garden.flower-bed", "Flower bed", "Çiçek tarhı", "plant/flower", 0.8, 0.8, 8, 0, 4);
            prop(16, "prop.garden.shrub-row", "Row of shrubs", "Çalı sırası", "plant/bush", 1.0, 1.0, 14, 0, 4);
            prop(17, "prop.garden.flower-shrub", "Flowering shrub", "Çiçekli çalı", "plant/bush", 0.35, 0.35, 20, 0, 4);
            prop(18, "prop.garden.reeds", "Reeds", "Kamış", "plant/bush", 0.3, 0.3, 18, 0, 4);
            prop(19, "prop.beach.sunshade", "Beach sunshade", "Plaj şemsiyesi", "decor/beach", 0.6, 0.6, 40, 0, 5);
            prop(20, "prop.beach.lounger", "Lounger", "Şezlong", "decor/beach", 0.7, 0.7, 14, 0, 10);
            prop(21, "prop.beach.lifeguard-chair", "Lifeguard chair", "Cankurtaran sandalyesi", "decor/beach", 0.5, 0.5, 50, 0, 1);
            prop(22, "prop.beach.lifeguard-hut", "Lifeguard hut", "Cankurtaran kulübesi", "decor/beach", 0.9, 0.9, 40, 0, 1);
            prop(24, "prop.beach.towel", "Towel", "Havlu", "decor/beach", 0.6, 0.6, 1, 0, 10);
            prop(25, "prop.beach.shower", "Beach shower", "Plaj duşu", "decor/beach", 0.3, 0.3, 40, 0, 1);
            prop(26, "prop.beach.kiosk", "Kiosk", "Büfe", "decor/beach", 0.7, 0.7, 40, 0, 2);
            prop(27, "prop.beach.volleyball-net", "Volleyball net", "Voleybol filesi", "decor/beach", 1.5, 0.5, 40, 0, 1);
            prop(28, "prop.street.sign-park", "Car park sign", "Otopark levhası", "decor/street", 0.15, 0.15, 30, 0, 1);
            prop(29, "prop.site.excavator", "Excavator", "Ekskavatör", "vehicle/construction", 1.0, 1.0, 30, 0, 4);
            prop(30, "prop.site.dump-truck", "Dump truck", "Damperli kamyon", "vehicle/construction", 1.0, 0.6, 26, 0, 1);
            prop(31, "prop.site.bulldozer", "Bulldozer", "Dozer", "vehicle/construction", 0.9, 0.6, 24, 0, 1);
            prop(32, "prop.site.tower-crane", "Tower crane", "Kule vinç", "decor/construction", 0.6, 0.6, 150, 0, 4);
            prop(33, "prop.site.container", "Container", "Konteyner", "decor/construction", 0.8, 0.5, 24, 0, 4);
            prop(34, "prop.site.mixer-truck", "Concrete mixer", "Beton mikseri", "vehicle/construction", 1.2, 0.5, 30, 0, 1);
            AssetDef fence = Make("prop.site.fence", "Site fence", "Şantiye çiti", "decor/construction", "prop", 35, "Prop", 0.5, 0.05, 16, 0, 2);
            fence.VariantFootprints.Add(new AssetFootprint { HalfI = 0.5, HalfJ = 0.05, Height = 16 });
            fence.VariantFootprints.Add(new AssetFootprint { HalfI = 0.05, HalfJ = 0.5, Height = 16 });
            r.AddBuiltin(fence);
            prop(36, "prop.site.sand-heap", "Heap of sand", "Kum yığını", "decor/construction", 0.55, 0.55, 12, 0, 2);
            prop(37, "prop.site.pipes", "Concrete pipes", "Beton borular", "decor/construction", 0.7, 0.6, 20, 0, 1);
            prop(38, "prop.site.cones", "Traffic cones", "Trafik konileri", "decor/construction", 0.4, 0.4, 10, 0, 1);
            prop(39, "prop.site.cabin", "Site cabin", "Şantiye kulübesi", "decor/construction", 0.8, 0.45, 22, 0, 1);
            prop(40, "prop.bridge.parapet", "Bridge parapet", "Köprü korkuluğu", "structure/bridge", 0.5, 0.05, 14, 0.5, 1);
            prop(41, "prop.fun.big-wheel", "Big wheel", "Dönme dolap", "decor/fun", 1.5, 0.5, 120, 0, 1);
            prop(42, "prop.fun.carousel", "Carousel", "Atlıkarınca", "decor/fun", 1.2, 1.2, 50, 0, 1);
            prop(43, "prop.fun.roller-coaster", "Roller coaster", "Hız treni", "decor/fun", 2.0, 1.5, 90, 0, 1);
            prop(44, "prop.fun.stall", "Stall", "Tezgah", "decor/fun", 0.7, 0.5, 36, 0, 2);
            AssetDef funGate = Make("prop.fun.gate", "Funfair gate", "Lunapark kapısı", "decor/fun", "prop", 45, "Prop", 1.55, 0.3, 70, 0, 2);
            funGate.VariantFootprints.Add(new AssetFootprint { HalfI = 1.55, HalfJ = 0.3, Height = 70 });
            funGate.VariantFootprints.Add(new AssetFootprint { HalfI = 0.3, HalfJ = 1.55, Height = 70 });
            r.AddBuiltin(funGate);
            prop(46, "prop.fun.big-top", "Big top", "Sirk çadırı", "decor/fun", 1.6, 1.6, 80, 0, 1);
            prop(47, "prop.transit.tram-stop", "Tram stop platform", "Tramvay durağı", "structure/transit", 2.67, 0.27, 26, 0.84, 1);
            prop(49, "prop.play.hoop", "Basketball hoop", "Basketbol potası", "decor/playground", 0.2, 0.2, 38, 0, 1);
            prop(50, "prop.play.climbing-frame", "Climbing frame", "Tırmanma çerçevesi", "decor/playground", 0.4, 0.3, 27, 0, 1);
            prop(51, "prop.play.swings", "Swing set", "Salıncak", "decor/playground", 0.55, 0.25, 27, 0, 1);
            prop(52, "prop.emergency.engine", "Fire engine or ambulance", "İtfaiye veya ambulans", "vehicle/emergency", 1.1, 0.4, 24, 0, 2);
            prop(53, "prop.street.post-box", "Post box", "Posta kutusu", "decor/street", 0.2, 0.2, 24, 0, 2);
            prop(54, "prop.airport.windsock", "Windsock", "Rüzgâr tulumu", "decor/airport", 0.3, 0.3, 42, 0, 1);
            prop(55, "prop.airport.fuel-tank", "Fuel tank", "Yakıt tankı", "decor/airport", 0.6, 0.6, 26, 0, 1);
            AssetDef bridge = Make("prop.airport.jet-bridge", "Jet bridge", "Jet köprüsü", "decor/airport", "prop", 56, "Prop", 0.5, 1.2, 20, 0, 1);
            bridge.Footprint.OffsetJ = -1.3;
            r.AddBuiltin(bridge);
            AssetDef train = Make("prop.airport.baggage-train", "Baggage train", "Bagaj treni", "decor/airport", "prop", 57, "Prop", 1.4, 0.3, 14, 0, 1);
            train.Footprint.OffsetI = 1.0;
            r.AddBuiltin(train);
            prop(58, "prop.river.barrier", "Riverside barrier", "Nehir bariyeri", "structure/bridge", 0.05, 0.5, 10, 0, 1);
            // the wall of the airport: five looks (two blank, three with graffiti), each along i (the south wall) or along j (the east wall)
            for (int w = 0; w < 5; w++)
            {
                AssetDef wall = Make("prop.airport.airport_wall" + (w + 1), "airport_wall" + (w + 1), "airport_wall" + (w + 1), "decor/airport", "prop", CityMap.WallKind + w, "Prop", 1.0, 0.23, 36, 0, 2);
                wall.VariantFootprints.Add(new AssetFootprint { HalfI = 1.0, HalfJ = 0.23, Height = 36 });
                wall.VariantFootprints.Add(new AssetFootprint { HalfI = 0.23, HalfJ = 1.0, Height = 36 });
                r.AddBuiltin(wall);
            }
            prop(CityMap.GateKind, "prop.airport.vehicle-gate", "Airport vehicle gate", "Havalimanı araç kapısı", "decor/airport", 2.0, 0.28, 36, 0, 1);
            prop(CityMap.PierKind, "prop.airport.wall-pier", "Airport wall, short piece", "Havalimanı duvarı, kısa parça", "decor/airport", 0.5, 0.23, 36, 0, 1);
            prop(CityMap.BusStopKind, "prop.transit.bus-stop", "Bus stop shelter", "Otobüs durağı", "structure/transit", 1.25, 0.35, 36, 0, 1);
            prop(CityMap.BufferKind, "prop.transit.buffer-stop", "Buffer stop", "Ray sonu tamponu", "structure/transit", 0.4, 0.35, 18, -0.05, 1);
            AssetDef iron = Make("prop.school.fence", "Iron fence", "Demir parmaklık", "structure/school", "prop", CityMap.FenceKind, "Prop", 0.5, 0.08, 18, 0, 2);
            iron.VariantFootprints.Add(new AssetFootprint { HalfI = 0.5, HalfJ = 0.08, Height = 18 });
            iron.VariantFootprints.Add(new AssetFootprint { HalfI = 0.08, HalfJ = 0.5, Height = 18 });
            r.AddBuiltin(iron);
            prop(CityMap.PedGateKind, "prop.school.gate", "School gate for people", "Okul yaya kapısı", "structure/school", 0.78, 0.12, 42, 0, 1);
            prop(CityMap.CarGateKind, "prop.school.car-gate", "School gate for cars", "Okul araç kapısı", "structure/school", 1.55, 0.15, 26, 0, 1);
            prop(CityMap.GuardKind, "prop.school.guard", "Guard house", "Güvenlik kulübesi", "structure/school", 0.5, 0.45, 24, 0, 1);
            prop(CityMap.ParkedCarKind, "prop.street.parked-car", "Parked car", "Park etmiş araba", "vehicle/car", 0.31, 0.72, 15, 0, 4);
            AssetDef pickets = Make("prop.fun.fence", "Funfair fence", "Lunapark çiti", "decor/fun", "prop", CityMap.FunFenceKind, "Prop", 0.5, 0.08, 16, 0, 2);
            pickets.VariantFootprints.Add(new AssetFootprint { HalfI = 0.5, HalfJ = 0.08, Height = 16 });
            pickets.VariantFootprints.Add(new AssetFootprint { HalfI = 0.08, HalfJ = 0.5, Height = 16 });
            r.AddBuiltin(pickets);
            prop(CityMap.TicketKind, "prop.fun.ticket-booth", "Ticket booth", "Bilet gişesi", "decor/fun", 0.45, 0.45, 34, 0, 4);
            prop(CityMap.PirateKind, "prop.fun.pirate-ship", "Pirate ship", "Korsan gemisi", "decor/fun", 1.4, 0.45, 70, 0, 1);
            prop(CityMap.DropTowerKind, "prop.fun.drop-tower", "Drop tower", "Serbest düşüş kulesi", "decor/fun", 0.7, 0.7, 150, 0, 1);
            prop(CityMap.SwingRideKind, "prop.fun.swing-ride", "Swing ride", "Uçan sandalyeler", "decor/fun", 1.3, 1.3, 70, 0, 1);
            prop(CityMap.BumperKind, "prop.fun.bumper-cars", "Bumper cars", "Çarpışan arabalar", "decor/fun", 1.4, 1.1, 36, 0, 1);
            prop(CityMap.TeacupKind, "prop.fun.teacups", "Teacup ride", "Dönen fincanlar", "decor/fun", 1.1, 1.1, 24, 0, 1);
            prop(CityMap.HauntedKind, "prop.fun.haunted-house", "Haunted house", "Korku evi", "decor/fun", 1.1, 0.8, 60, 0, 1);
            prop(CityMap.CheckpointKind, "prop.airport.checkpoint", "Police checkpoint with barrier", "Polis kontrol noktası ve bariyer", "decor/airport", 1.55, 0.5, 34, -0.4, 2);

            // trees (CityTree.Kind)
            string[][] trees =
            {
                new[] { "0", "tree.round", "Round tree", "Yuvarlak ağaç", "36" }, new[] { "1", "tree.pine", "Pine", "Çam", "44" }, new[] { "2", "tree.autumn", "Autumn tree", "Sonbahar ağacı", "36" },
                new[] { "3", "tree.street", "Street tree", "Cadde ağacı", "34" }, new[] { "4", "tree.poplar", "Poplar", "Kavak", "56" }, new[] { "5", "tree.flowering", "Flowering tree", "Çiçekli ağaç", "38" },
                new[] { "6", "tree.garden", "Garden tree", "Bahçe ağacı", "38" }, new[] { "7", "tree.palm", "Palm", "Palmiye", "56" }
            };
            foreach (string[] t in trees)
                r.AddBuiltin(Make("plant." + t[1], t[2], t[3], "plant/tree", "tree", int.Parse(t[0]), "Tree", 0.3, 0.3, double.Parse(t[4]), 0, 3));

            // cars (CityCar.Kind); the length comes from the traffic, the footprint here gives the height
            string[][] cars =
            {
                new[] { "0", "saloon", "Saloon", "Sedan", "vehicle/car", "15" }, new[] { "1", "hatchback", "Hatchback", "Hatchback", "vehicle/car", "15" }, new[] { "2", "van", "Van", "Minibüs", "vehicle/heavy", "20" },
                new[] { "3", "taxi", "Taxi", "Taksi", "vehicle/car", "15" }, new[] { "4", "police", "Police car", "Polis arabası", "vehicle/emergency", "15" }, new[] { "5", "bus", "Bus", "Otobüs", "vehicle/heavy", "24" },
                new[] { "6", "pickup", "Pickup", "Kamyonet", "vehicle/car", "17" }, new[] { "7", "coupe", "Coupe", "Coupe", "vehicle/car", "14" }, new[] { "8", "suv", "SUV", "SUV", "vehicle/car", "18" },
                new[] { "9", "estate", "Estate", "Station wagon", "vehicle/car", "16" }, new[] { "10", "mini", "Mini", "Mini", "vehicle/car", "14" }, new[] { "11", "ambulance", "Ambulance", "Ambulans", "vehicle/emergency", "20" },
                new[] { "12", "delivery", "Delivery truck", "Teslimat kamyonu", "vehicle/heavy", "24" }
            };
            double[] carLen = AssetLights.CarLen;
            foreach (string[] c in cars)
            {
                int k = int.Parse(c[0]);
                r.AddBuiltin(Make("vehicle." + c[1], c[2], c[3], c[4], "car", k, k == 5 ? "Bus" : "Car", carLen[k] / 48.0, 0.3, double.Parse(c[5]), 0, k == 0 || k == 1 || k >= 7 && k != 11 && k != 12 ? 24 : 8));
            }

            // buildings (CityBuilding.Kind); their size comes from every building of the lots
            string[][] buildings =
            {
                new[] { "0", "house", "House", "Ev", "building/residential" }, new[] { "1", "flats", "Block of flats", "Apartman", "building/residential" }, new[] { "2", "office", "Office block", "Ofis binası", "building/commercial" },
                new[] { "3", "shop", "Row of shops", "Dükkanlar", "building/commercial" }, new[] { "4", "ours", "Our office", "Ofisimiz", "building/special" }, new[] { "5", "bank", "Bank", "Banka", "building/public" },
                new[] { "6", "mosque", "Mosque", "Cami", "building/public" }, new[] { "7", "police", "Police station", "Polis karakolu", "building/public" }, new[] { "8", "doner", "Doner place", "Dönerci", "building/commercial" },
                new[] { "9", "coffee", "Coffee house", "Kahvehane", "building/commercial" }, new[] { "10", "wing", "Wing of a complex of flats", "Site kanadı", "building/residential" }, new[] { "11", "glass-tower", "Glass tower", "Cam kule", "building/commercial" },
                new[] { "12", "pavilion", "Glass pavilion", "Cam köşk", "building/commercial" }, new[] { "13", "sky-bridge", "Sky bridge", "Gökyüzü köprüsü", "structure/bridge" }, new[] { "14", "frame-tower", "Concrete frame tower", "Beton iskelet", "building/construction" },
                new[] { "15", "mall", "Mall", "Alışveriş merkezi", "building/commercial" }, new[] { "16", "car-park", "Multi-storey car park", "Katlı otopark", "building/commercial" }, new[] { "18", "library", "Library", "Kütüphane", "building/public" },
                new[] { "20", "school", "School", "Okul", "building/public" }, new[] { "31", "cafeteria", "Cafeteria", "Kafeterya", "building/public" }, new[] { "21", "gym", "Gym", "Spor salonu", "building/public" }, new[] { "22", "fire-station", "Fire station", "İtfaiye", "building/public" },
                new[] { "23", "hospital", "Hospital", "Hastane", "building/public" }, new[] { "24", "post-office", "Post office", "Postane", "building/public" }, new[] { "25", "train-station", "Train station", "Tren garı", "building/public" },
                new[] { "26", "airport-terminal", "Airport terminal", "Havalimanı terminali", "building/public" }, new[] { "27", "control-tower", "Control tower", "Kontrol kulesi", "building/public" }, new[] { "28", "hangar", "Hangar", "Hangar", "building/commercial" },
                new[] { "29", "airport-lobby", "Airport main lobby", "Havalimanı ana lobisi", "building/public" }, new[] { "30", "airport-link", "Airport connecting hall", "Havalimanı bağlantı koridoru", "building/public" }
            };
            foreach (string[] b in buildings)
                r.AddBuiltin(Make("building." + b[1], b[2], b[3], b[4], "building", int.Parse(b[0]), "Building", 2.0, 1.5, 40, 0, 1));

            // the ground (Ground enum), the mountains, the wall of the edge, and the big special things
            string[] ground = { "grass", "road", "sidewalk", "path", "plaza", "water", "flowers", "walk", "parking", "boardwalk", "sand", "wet-sand", "sea", "rock", "dirt", "pit", "slab", "tram", "court", "runway", "taxiway", "apron" };
            string[] groundTr = { "Çim", "Yol", "Kaldırım", "Patika", "Plaza zemini", "Su", "Çiçekli çim", "Yürüyüş yolu", "Otopark", "Sahil yürüyüşü", "Kum", "Islak kum", "Deniz", "Kaya", "Toprak", "Çukur", "Beton zemin", "Tramvay çakılı", "Saha", "Pist", "Taksi yolu", "Apron" };
            string[] groundCat = { "ground/natural", "road/asphalt", "ground/paving", "ground/paving", "ground/paving", "ground/water", "ground/natural", "ground/paving", "road/asphalt", "ground/paving", "ground/natural", "ground/natural", "ground/water", "ground/natural", "ground/natural", "ground/terrain", "ground/terrain", "road/rail", "ground/paving", "road/asphalt", "road/asphalt", "road/asphalt" };
            for (int k = 0; k < ground.Length; k++)
                r.AddBuiltin(Make("ground." + ground[k], char.ToUpper(ground[k][0]) + ground[k].Substring(1).Replace('-', ' '), groundTr[k], groundCat[k], "ground", k, "", 0.5, 0.5, 0, 0, 1));
            r.AddBuiltin(Make("landform.mountain", "Mountain", "Dağ", "landform/mountain", "special", 0, "Mountain", 3.0, 3.0, 200, 0, 6));
            r.AddBuiltin(Make("landform.edge-wall", "Wall of the edge", "Kenar dağ duvarı", "landform/edge", "special", 1, "EdgeWall", 4.5, 3.5, 100, 0, 3));
            r.AddBuiltin(Make("structure.footbridge", "Footbridge", "Yaya köprüsü", "structure/bridge", "special", 2, "BridgePiece", 0.4, 2.8, 38, 0, 1));
            r.AddBuiltin(Make("vehicle.aircraft-jet", "Jet aircraft", "Jet uçak", "vehicle/air", "aircraft", 0, "Aircraft", 1.75, 1.65, 30, 0, 5));
            r.AddBuiltin(Make("vehicle.aircraft-prop", "Propeller aircraft", "Pervaneli uçak", "vehicle/air", "aircraft", 1, "Aircraft", 1.4, 1.35, 28, 0, 5));
            r.AddBuiltin(Make("vehicle.tram", "Tram", "Tramvay", "vehicle/rail", "special", 3, "Tram", 1.3, 0.3, 21, 0, 1));
            r.AddBuiltin(Make("living.citizen", "Citizen", "Vatandaş", "living/people", "special", 4, "Walker", 0.12, 0.12, 16, 0, 24));
            r.AddBuiltin(Make("structure.tunnel", "Tunnel mouth", "Tünel ağzı", "structure/transit", "special", 5, "EdgeWall", 2.0, 0.3, 30, 0, 1));
            AssetInteriors.Register(r);                      // the furnishings of the rooms (a catalogue: painted in code)
        }
    }
}
