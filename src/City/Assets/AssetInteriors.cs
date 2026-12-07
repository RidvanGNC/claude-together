// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>One piece of furnishing of a room: the number the painter knows it by, the numbers that belong to it (the back of a seat), and its names.</summary>
    sealed class InteriorPiece
    {
        public InteriorKind Room;
        public int Kind;
        public int[] With;                       // other numbers of the same room that are part of it when they touch it
        public string Slug, Name, NameTr;
    }

    /// <summary>
    /// The furnishings of the rooms one can walk into, as a catalogue in the asset registry (category <c>interior/...</c>): their names, their sizes (taken from the room
    /// plans) and a picture. They are painted in code and the rooms are built from their plans, not from the registry, so these entries can be looked at but not changed
    /// (<see cref="AssetDef.InCode"/>). Walls, glass partitions, floors and what hangs on the far walls belong to the rooms themselves and are not listed.
    /// </summary>
    static class AssetInteriors
    {
        static List<InteriorPiece> pieces;

        public static List<InteriorPiece> Pieces { get { if (pieces == null) pieces = Make(); return pieces; } }

        /// <summary>The table name (as in <see cref="AssetDef.LegacyTable"/>) of a kind of room.</summary>
        public static string Table(InteriorKind room) { return "room." + room.ToString().ToLowerInvariant(); }

        /// <summary>The piece an asset of the catalogue stands for, or null.</summary>
        public static InteriorPiece Of(AssetDef d)
        {
            if (d == null || !d.InCode) return null;
            return Pieces.Find(delegate(InteriorPiece p) { return p.Kind == d.LegacyKind && Table(p.Room) == d.LegacyTable; });
        }

        /// <summary>What belongs to a room itself and is no piece of furnishing: its inner walls, glass partitions and floor areas.</summary>
        public static bool IsStructure(InteriorKind room, int kind)
        {
            if (room == InteriorKind.Bank) return kind == BankThing.GlassI || kind == BankThing.GlassJ || kind == BankThing.GlassDoor || kind == BankThing.VaultWallI || kind == BankThing.VaultWallJ;
            if (room == InteriorKind.Police) return kind == PoliceThing.MirrorWall || kind == PoliceThing.Glass;
            if (room == InteriorKind.Gym) return kind == GymThing.Court;
            if (room == InteriorKind.Mall) return kind == MallThing.Void || kind == MallThing.Partition;
            if (room == InteriorKind.Home) return kind == HomeThing.Partition;
            if (room == InteriorKind.Church) return kind == ChurchThing.Step || kind == ChurchThing.PewBack;
            if (room == InteriorKind.Hospital) return kind == HospitalThing.Partition;
            if (room == InteriorKind.School) return kind == SchoolThing.Partition;
            if (room == InteriorKind.Barber) return kind == BarberThing.ChairBack;
            if (room == InteriorKind.Restaurant) return kind == RestaurantThing.ChairBack;
            if (room == InteriorKind.DriveThru) return kind == DriveThing.ChairBack;
            if (room == InteriorKind.FuelShop) return kind == FuelThing.ChairBack;
            if (room == InteriorKind.Station) return kind == RailThing.Track || kind == RailThing.BenchBack || kind == RailThing.ChairBack;
            if (room == InteriorKind.CoachHall) return kind == CoachThing.BenchBack || kind == CoachThing.ChairBack;
            if (room == InteriorKind.Pier) return kind == PierThing.BenchBack || kind == PierThing.ChairBack;
            if (room == InteriorKind.ZooHouse) return kind == ZooThing.ChairBack;
            return false;
        }

        /// <summary>The plan of a kind of room (for the mall: of one of its floors).</summary>
        public static Interior Plan(InteriorKind room, int floor)
        {
            switch (room)
            {
                case InteriorKind.Market: return MarketInterior.Make(0);
                case InteriorKind.Library: return LibraryInterior.Make();
                case InteriorKind.Mosque: return MosqueInterior.Make();
                case InteriorKind.Police: return PoliceInterior.Make();
                case InteriorKind.Gym: return GymInterior.Make();
                case InteriorKind.Lobby: return LobbyInterior.Make();
                case InteriorKind.Gates: return GatesInterior.Make();
                case InteriorKind.Mall: return MallInterior.Make(floor);
                case InteriorKind.Changing: return ChangingInterior.Make(floor);
                case InteriorKind.Home: return HomeInterior.Flat(0);
                case InteriorKind.Entrance: return HomeInterior.Entrance(0);
                case InteriorKind.Garage: return GarageInterior.Make(4);
                case InteriorKind.Church: return ChurchInterior.Make();
                case InteriorKind.Museum: return MuseumInterior.Make();
                case InteriorKind.Hospital: return HospitalInterior.Make(floor);
                case InteriorKind.School: return SchoolInterior.Make();
                case InteriorKind.Barber: return BarberInterior.Make();
                case InteriorKind.Gallery: return GalleryInterior.Make();
                case InteriorKind.Restaurant: return RestaurantInterior.Make(floor);
                case InteriorKind.DriveThru: return DriveInterior.Make();
                case InteriorKind.FuelShop: return FuelInterior.Make(floor);
                case InteriorKind.Station: return StationInterior.Make(floor);
                case InteriorKind.CoachHall: return CoachInterior.Make();
                case InteriorKind.Pier: return PierInterior.Make();
                case InteriorKind.ZooHouse: return ZooHouseInterior.Make(floor);
                default: return BankInterior.Make();
            }
        }

        public static int Floors(InteriorKind room) { return room == InteriorKind.Mall ? MallInterior.Floors : (room == InteriorKind.Hospital ? HospitalPlan.Floors : (room == InteriorKind.Changing ? 2 : (room == InteriorKind.Restaurant ? RestaurantInterior.Variants : (room == InteriorKind.FuelShop ? FuelInterior.Variants : (room == InteriorKind.Station ? StationInterior.Floors : (room == InteriorKind.ZooHouse ? ZooHouseInterior.Variants : 1)))))); }          // the two changing rooms count as floors

        /// <summary>The things of a plan that make up one example of a piece: the first of its kind and, with it, whatever of its other numbers is close and in line with it (the back of this seat, not of the one beside it). Empty when the plan has none.</summary>
        public static List<RoomThing> Example(Interior plan, InteriorPiece p)
        {
            List<RoomThing> group = new List<RoomThing>();
            RoomThing first = plan.Things.Find(delegate(RoomThing t) { return t.Kind == p.Kind; });
            if (first == null) return group;
            group.Add(first);
            const double near = 0.35, line = 0.05;
            for (int k = 0; k < group.Count; k++)
                foreach (RoomThing t in plan.Things)
                {
                    if (group.Contains(t) || Array.IndexOf(p.With, t.Kind) < 0) continue;
                    RoomThing g = group[k];
                    bool close = t.I0 <= g.I1 + near && t.I1 >= g.I0 - near && t.J0 <= g.J1 + near && t.J1 >= g.J0 - near;
                    bool inLine = t.CI >= first.I0 - line && t.CI <= first.I1 + line || t.CJ >= first.J0 - line && t.CJ <= first.J1 + line;
                    if (close && inLine) group.Add(t);
                }
            return group;
        }

        /// <summary>The example of a piece and the floor it was found on.</summary>
        public static List<RoomThing> Find(InteriorPiece p, out int floor)
        {
            for (floor = 0; floor < Floors(p.Room); floor++)
            {
                List<RoomThing> g = Example(Plan(p.Room, floor), p);
                if (g.Count > 0) return g;
            }
            floor = 0;
            return new List<RoomThing>();
        }

        public static string Category(InteriorKind room)
        {
            return "interior/" + (room == InteriorKind.Lobby || room == InteriorKind.Gates ? "airport" : (room == InteriorKind.Changing ? "gym" : room.ToString().ToLowerInvariant()));
        }

        public static void Register(AssetRegistry r)
        {
            Dictionary<string, Interior> plans = new Dictionary<string, Interior>();
            foreach (InteriorPiece p in Pieces)
            {
                List<RoomThing> group = null;
                for (int floor = 0; floor < Floors(p.Room) && (group == null || group.Count == 0); floor++)
                {
                    Interior plan;
                    string key = p.Room + ":" + floor;
                    if (!plans.TryGetValue(key, out plan)) { plan = Plan(p.Room, floor); plans[key] = plan; }
                    group = Example(plan, p);
                }
                if (group.Count == 0) continue;                                       // a test keeps the catalogue and the plans in step
                double i0 = double.MaxValue, i1 = double.MinValue, j0 = double.MaxValue, j1 = double.MinValue, z0 = double.MaxValue, z1 = double.MinValue;
                foreach (RoomThing t in group) { i0 = Math.Min(i0, t.I0); i1 = Math.Max(i1, t.I1); j0 = Math.Min(j0, t.J0); j1 = Math.Max(j1, t.J1); z0 = Math.Min(z0, t.Z0); z1 = Math.Max(z1, t.Z1); }
                AssetDef d = new AssetDef();
                d.Id = "interior." + p.Room.ToString().ToLowerInvariant() + "." + p.Slug; d.Name = p.Name; d.NameTr = p.NameTr; d.Category = Category(p.Room); d.ItemKind = "Prop";
                d.Source = AssetSource.Recipe; d.LegacyTable = Table(p.Room); d.LegacyKind = p.Kind; d.Recipe = "legacy." + d.LegacyTable + "." + p.Kind;
                d.Footprint.HalfI = Math.Min(6, Math.Max(0.01, (i1 - i0) / 2)); d.Footprint.HalfJ = Math.Min(6, Math.Max(0.01, (j1 - j0) / 2)); d.Footprint.Height = Math.Max(0, z1 - z0);
                d.Quantize();
                d.InCode = true;
                d.Tags.Add("interior");
                r.AddBuiltin(d);
            }
        }

        static List<InteriorPiece> Make()
        {
            List<InteriorPiece> l = new List<InteriorPiece>();
            InteriorKind room = InteriorKind.Bank;
            Action<int, string, string, string, int[]> add = delegate(int kind, string slug, string en, string tr, int[] with)
            {
                InteriorPiece p = new InteriorPiece(); p.Room = room; p.Kind = kind; p.Slug = slug; p.Name = en; p.NameTr = tr; p.With = with ?? new int[0]; l.Add(p);
            };

            add(BankThing.Counter, "counter", "Teller counter", "Gişe bankosu", null);
            add(BankThing.Gate, "counter-gate", "Counter gate", "Banko kapağı", null);
            add(BankThing.Atm, "cash-machine", "Cash machine", "Bankamatik", null);
            add(BankThing.Seat, "waiting-seat", "Waiting seat", "Bekleme koltuğu", new[] { BankThing.SeatBack });
            add(BankThing.Kiosk, "ticket-machine", "Ticket machine", "Sıra numarası makinesi", null);
            add(BankThing.Desk, "adviser-desk", "Adviser's desk", "Danışman masası", null);
            add(BankThing.Chair, "staff-chair", "Staff chair", "Personel sandalyesi", null);
            add(BankThing.VaultDoor, "vault-door", "Vault door", "Kasa dairesi kapısı", null);
            add(BankThing.Boxes, "deposit-boxes", "Safe deposit boxes", "Kiralık kasalar", null);
            add(BankThing.VaultTable, "vault-table", "Vault table", "Kasa dairesi masası", null);
            add(BankThing.Booth, "safe-booth", "Safe box booth", "Kasa inceleme kabini", null);
            add(BankThing.BossDesk, "manager-desk", "Manager's desk", "Müdür masası", null);
            add(BankThing.Cabinet, "cabinet", "Cabinet", "Dolap", null);
            add(BankThing.SteelFiles, "steel-files", "Steel filing cabinet", "Çelik evrak dolabı", null);
            add(BankThing.Sideboard, "sideboard", "Sideboard", "Alçak dolap", null);
            add(BankThing.BinderShelf, "binder-shelf", "Binder shelf", "Klasör rafı", null);
            add(BankThing.GlassCabinet, "glass-cabinet", "Glass cabinet", "Camlı dolap", null);
            add(BankThing.Copier, "copier", "Copier", "Fotokopi makinesi", null);
            add(BankThing.ArchiveBoxes, "archive-boxes", "Archive boxes", "Arşiv kutuları", null);
            add(BankThing.PaperDesk, "paper-desk", "Desk heaped with papers", "Evrak yığılı masa", null);
            add(BankThing.PaperPile, "paper-pile", "Bundle of papers", "Evrak destesi", null);
            add(BankThing.Water, "water", "Water dispenser", "Su sebili", null);
            add(BankThing.Plant, "plant", "Potted plant", "Saksı bitkisi", null);

            room = InteriorKind.Market;
            add(MarketThing.BreadRack, "bread-rack", "Bread rack", "Ekmek rafı", null);
            add(MarketThing.BreadCounter, "bread-counter", "Bakery counter", "Fırın tezgâhı", null);
            add(MarketThing.Fridge, "cold-shelf", "Cold shelf", "Soğutucu dolap", null);
            add(MarketThing.ChestFreezer, "chest-freezer", "Chest freezer", "Dondurucu", null);
            add(MarketThing.Aisle, "aisle", "Row of shelves", "Reyon rafı", null);
            add(MarketThing.Crates, "crates", "Greengrocer's crates", "Manav kasaları", null);
            add(MarketThing.Island, "fruit-stand", "Greengrocer's stand", "Meyve sebze standı", null);
            add(MarketThing.Scale, "scale", "Weighing table", "Tartı masası", null);
            add(MarketThing.DeliCounter, "deli-counter", "Butcher's counter", "Kasap tezgâhı", null);
            add(MarketThing.DeliShelf, "deli-shelf", "Butcher's wall", "Kasap rafı", null);
            add(MarketThing.Checkout, "till", "Till", "Kasa bankosu", null);
            add(MarketThing.Chair, "cashier-chair", "Cashier's chair", "Kasiyer sandalyesi", null);
            add(MarketThing.Baskets, "baskets", "Stack of baskets", "Alışveriş sepetleri", null);
            add(MarketThing.Carts, "carts", "Shopping carts", "Alışveriş arabaları", null);
            add(MarketThing.Promo, "promo", "Promotion stand", "Kampanya standı", null);
            add(MarketThing.Water, "water-bottles", "Water bottles", "Su şişeleri", null);
            add(MarketThing.Plant, "plant", "Potted plant", "Saksı bitkisi", null);

            room = InteriorKind.Home;
            add(HomeThing.Sofa, "sofa", "Sofa", "Kanepe", null);
            add(HomeThing.Tv, "tv-unit", "Television on its unit", "Televizyon ünitesi", null);
            add(HomeThing.CoffeeTable, "coffee-table", "Coffee table", "Orta sehpa", null);
            add(HomeThing.Dining, "dining-table", "Dining table", "Yemek masası", null);
            add(HomeThing.Chair, "dining-chair", "Dining chair", "Yemek sandalyesi", new[] { HomeThing.ChairBack });
            add(HomeThing.Bed, "bed", "Bed", "Yatak", null);
            add(HomeThing.Wardrobe, "wardrobe", "Wardrobe", "Gardırop", null);
            add(HomeThing.Nightstand, "nightstand", "Bedside table with a lamp", "Komodin", null);
            add(HomeThing.Stove, "cooker", "Cooker", "Ocak", null);
            add(HomeThing.Sink, "kitchen-sink", "Kitchen sink", "Mutfak evyesi", null);
            add(HomeThing.Fridge, "fridge", "Fridge", "Buzdolabı", null);
            add(HomeThing.Bath, "bathtub", "Bathtub", "Küvet", null);
            add(HomeThing.Toilet, "toilet", "Toilet", "Klozet", null);
            add(HomeThing.Basin, "basin", "Washbasin with a mirror", "Lavabo", null);
            add(HomeThing.Plant, "plant", "Potted plant", "Saksı bitkisi", null);
            add(HomeThing.Shelf, "bookshelf", "Bookshelf", "Kitaplık", null);
            add(HomeThing.Desk, "desk", "Desk with a screen", "Çalışma masası", null);
            add(HomeThing.Armchair, "armchair", "Armchair", "Berjer koltuk", new[] { HomeThing.ArmBack });
            add(HomeThing.Washer, "washer", "Washing machine", "Çamaşır makinesi", null);

            room = InteriorKind.Garage;
            add(GarageThing.Car, "parked-car", "Parked car", "Park halindeki araba", null);
            add(GarageThing.Bench, "workbench", "Workbench with a vice", "Çalışma tezgâhı", null);
            add(GarageThing.Shelf, "steel-shelves", "Steel shelves", "Çelik raflar", null);
            add(GarageThing.Chest, "tool-trolley", "Tool trolley", "Alet arabası", null);
            add(GarageThing.Bike, "bicycle", "Bicycle", "Bisiklet", null);
            add(GarageThing.Boxes, "boxes", "Stack of boxes", "Koli yığını", null);
            add(GarageThing.Washer, "washer", "Washing machine", "Çamaşır makinesi", null);
            add(GarageThing.Freezer, "chest-freezer", "Chest freezer", "Derin dondurucu", null);
            add(GarageThing.Mower, "lawn-mower", "Lawn mower", "Çim biçme makinesi", null);
            add(GarageThing.Barrel, "barrel", "Barrel", "Varil", null);

            room = InteriorKind.Church;
            add(ChurchThing.Pew, "pew", "Pew", "Kilise sırası", new[] { ChurchThing.PewBack });
            add(ChurchThing.Altar, "altar", "Altar table", "Sunak masası", null);
            add(ChurchThing.Lectern, "lectern", "Lectern", "Okuma kürsüsü", null);
            add(ChurchThing.Pulpit, "pulpit", "Preaching pulpit", "Vaaz kürsüsü", null);
            add(ChurchThing.Organ, "organ", "Pipe organ", "Org", null);
            add(ChurchThing.OrganBench, "organ-bench", "Organ bench", "Org taburesi", null);
            add(ChurchThing.CandleStand, "candle-stand", "Tall candle stand", "Yüksek mumluk", null);
            add(ChurchThing.Font, "font", "Stone font", "Taş vaftiz teknesi", null);
            add(ChurchThing.Pillar, "pillar", "Pillar", "Sütun", null);
            add(ChurchThing.Rail, "rail", "Rail before the sanctuary", "Sunak korkuluğu", null);
            add(ChurchThing.Chandelier, "chandelier", "Hanging lamp", "Sarkıt avize", null);
            add(ChurchThing.Flowers, "flowers", "Vase of flowers", "Çiçek vazosu", null);
            add(ChurchThing.Votive, "votive-stand", "Stand of small candles", "Küçük mum standı", null);
            add(ChurchThing.Offering, "offering-box", "Box for gifts", "Bağış kutusu", null);

            room = InteriorKind.Museum;
            add(MuseumThing.Skeleton, "skeleton", "Skeleton of a made-up animal", "Uydurma bir hayvanın iskeleti", null);
            add(MuseumThing.Rope, "rope", "Rope between posts", "Direkli halat", null);
            add(MuseumThing.Case, "display-case", "Glass display case", "Cam vitrin", null);
            add(MuseumThing.Plinth, "plinth", "Plinth with a sculpture", "Heykel kaidesi", null);
            add(MuseumThing.Panel, "painting-board", "Board painted on both sides", "İki yüzü resimli pano", null);
            add(MuseumThing.Bench, "gallery-bench", "Gallery bench", "Salon bankı", null);
            add(MuseumThing.Desk, "ticket-desk", "Ticket desk", "Bilet gişesi", null);
            add(MuseumThing.Cloak, "cloak-counter", "Cloakroom counter", "Vestiyer tezgâhı", null);
            add(MuseumThing.Rack, "coat-rack", "Rack of coats", "Mont askılığı", null);
            add(MuseumThing.ShopShelf, "gift-shelf", "Shelf of gifts", "Hediye rafı", null);
            add(MuseumThing.ShopTable, "gift-table", "Table of gifts", "Hediye masası", null);
            add(MuseumThing.ShopCounter, "shop-counter", "Shop counter", "Mağaza kasası", null);
            add(MuseumThing.CafeCounter, "cafe-counter", "Café counter", "Kafe tezgâhı", null);
            add(MuseumThing.CafeTable, "cafe-table", "Café table", "Kafe masası", null);
            add(MuseumThing.Stool, "cafe-stool", "Café stool", "Kafe taburesi", null);
            add(MuseumThing.Machine, "gear-machine", "Machine of gears", "Dişli makinesi", null);
            add(MuseumThing.Plant, "gallery-plant", "Plant in a pot", "Saksıda bitki", null);

            room = InteriorKind.Hospital;
            add(HospitalThing.Desk, "desk", "Desk with a screen", "Ekranlı masa", null);
            add(HospitalThing.Chair, "chair", "Chair", "Sandalye", null);
            add(HospitalThing.Bed, "ward-bed", "Hospital bed", "Hastane yatağı", null);
            add(HospitalThing.Trolley, "trolley", "Trolley bed", "Sedyeli yatak", null);
            add(HospitalThing.Couch, "couch", "Examination couch", "Muayene yatağı", null);
            add(HospitalThing.Scanner, "scanner", "Scanner", "Tarayıcı cihaz", null);
            add(HospitalThing.Console, "scanner-console", "Scanner console", "Cihaz konsolu", null);
            add(HospitalThing.Table, "operating-table", "Operating table", "Ameliyat masası", null);
            add(HospitalThing.Lamp, "operating-lamp", "Operating lamp", "Ameliyat lambası", null);
            add(HospitalThing.Monitor, "monitor", "Bedside monitor", "Başucu monitörü", null);
            add(HospitalThing.Cabinet, "cabinet", "Medicine cabinet", "İlaç dolabı", null);
            add(HospitalThing.Counter, "counter", "Counter", "Tezgâh", null);
            add(HospitalThing.Shelf, "shelf", "Shelf of boxes", "Kutu rafı", null);
            add(HospitalThing.Plant, "plant", "Plant in a pot", "Saksıda bitki", null);
            add(HospitalThing.Vending, "vending", "Vending machine", "Otomat", null);
            add(HospitalThing.CafeTable, "canteen-table", "Canteen table", "Kantin masası", null);
            add(HospitalThing.LabBench, "lab-bench", "Laboratory bench", "Laboratuvar tezgâhı", null);
            add(HospitalThing.Stairs, "stairs", "Stair", "Merdiven", null);
            add(HospitalThing.Lift, "lift", "Lift", "Asansör", null);
            add(HospitalThing.Sink, "sink", "Hand basin", "El lavabosu", null);
            add(HospitalThing.Bench, "waiting-bench", "Waiting bench", "Bekleme bankı", null);
            add(HospitalThing.Screen, "bed-screen", "Screen between beds", "Yatak paravanı", null);
            add(HospitalThing.Cart, "cart", "Cart of supplies", "Malzeme arabası", null);
            add(HospitalThing.IvStand, "drip-stand", "Drip stand", "Serum askısı", null);
            add(HospitalThing.Dispenser, "dispenser", "Water dispenser", "Su sebili", null);

            room = InteriorKind.School;
            add(SchoolThing.Desk, "pupil-desk", "Double desk for two pupils", "İki öğrencilik sıra", null);
            add(SchoolThing.Chair, "pupil-chair", "Pupil's chair", "Öğrenci sandalyesi", null);
            add(SchoolThing.TeacherDesk, "teacher-desk", "Teacher's desk", "Öğretmen masası", null);
            add(SchoolThing.Cupboard, "cupboard", "Tall cupboard", "Boy dolabı", null);
            add(SchoolThing.Locker, "lockers", "Row of lockers", "Dolap sırası", null);
            add(SchoolThing.Bench, "corridor-bench", "Corridor bench", "Koridor bankı", null);
            add(SchoolThing.Table, "table", "Table", "Masa", null);
            add(SchoolThing.LabBench, "lab-bench", "Laboratory bench", "Laboratuvar tezgâhı", null);
            add(SchoolThing.Stool, "lab-stool", "Laboratory stool", "Laboratuvar taburesi", null);
            add(SchoolThing.Shelf, "bookshelf", "Wall bookshelf", "Duvar kitaplığı", null);
            add(SchoolThing.Stack, "book-stack", "Row of bookshelves", "Kitap rafı sırası", null);
            add(SchoolThing.Counter, "counter", "Counter", "Tezgâh", null);
            add(SchoolThing.Couch, "couch", "Examination couch", "Muayene yatağı", null);
            add(SchoolThing.Plant, "plant", "Plant in a pot", "Saksıda bitki", null);
            add(SchoolThing.Fountain, "drinking-fountain", "Drinking fountain", "Çeşme", null);
            add(SchoolThing.Coffee, "coffee-corner", "Coffee corner", "Kahve köşesi", null);
            add(SchoolThing.Trophy, "trophy-case", "Case of cups", "Kupa dolabı", null);
            add(SchoolThing.Bin, "bin", "Waste bin", "Çöp kutusu", null);
            add(SchoolThing.Scale, "scale", "Scale with a height rod", "Boy ölçerli baskül", null);
            add(SchoolThing.DemoBench, "demo-bench", "Demonstration bench", "Gösteri tezgâhı", null);
            add(SchoolThing.ReturnBox, "book-return", "Box for returned books", "Kitap iade kutusu", null);

            room = InteriorKind.Barber;
            add(BarberThing.Counter, "counter", "Counter with a till", "Kasalı tezgâh", null);
            add(BarberThing.Chair, "barber-chair", "Barber's chair", "Berber koltuğu", new[] { BarberThing.ChairBack });
            add(BarberThing.Basin, "basin", "Wash basin", "Yıkama lavabosu", null);
            add(BarberThing.WashChair, "wash-chair", "Chair at the basin", "Lavabo koltuğu", null);
            add(BarberThing.Sofa, "sofa", "Waiting sofa", "Bekleme kanepesi", null);
            add(BarberThing.Table, "table", "Low table with magazines", "Dergili sehpa", null);
            add(BarberThing.Desk, "desk", "Owner's desk", "Sahibin masası", null);
            add(BarberThing.Steamer, "towel-steamer", "Hot towel steamer", "Sıcak havlu makinesi", null);
            add(BarberThing.TeaStand, "tea-stand", "Tea stand", "Çay ocağı", null);
            add(BarberThing.Stool, "stool", "Stool", "Tabure", null);
            add(BarberThing.Plant, "plant", "Plant in a pot", "Saksıda bitki", null);
            add(BarberThing.Bin, "bin", "Waste bin", "Çöp kutusu", null);
            add(BarberThing.Rack, "towel-rack", "Rack of clean towels", "Temiz havlu rafı", null);

            room = InteriorKind.Gallery;
            add(GalleryThing.Turntable, "turntable", "Turntable with a car", "Döner platformlu araç", null);
            add(GalleryThing.Car, "show-car", "Car on show", "Sergilenen araç", null);
            add(GalleryThing.Price, "price-stand", "Price stand", "Fiyat panosu", null);
            add(GalleryThing.Desk, "sales-desk", "Sales desk", "Satış masası", null);
            add(GalleryThing.Chair, "chair", "Chair", "Sandalye", null);
            add(GalleryThing.Reception, "reception", "Reception desk", "Karşılama masası", null);
            add(GalleryThing.Bench, "lounge-bench", "Lounge bench", "Bekleme bankı", null);
            add(GalleryThing.Hoist, "hoist", "Car hoist", "Araç lifti", null);
            add(GalleryThing.Tools, "tool-trolley", "Tool trolley", "Alet arabası", null);
            add(GalleryThing.Rack, "brochure-rack", "Brochure rack", "Broşür rafı", null);
            add(GalleryThing.Plant, "plant", "Plant in a pot", "Saksıda bitki", null);
            add(GalleryThing.Coffee, "coffee-corner", "Coffee corner", "Kahve köşesi", null);

            room = InteriorKind.Restaurant;
            add(RestaurantThing.Table, "table", "Table with a cloth", "Örtülü masa", null);
            add(RestaurantThing.Chair, "chair", "Dining chair", "Yemek sandalyesi", new[] { RestaurantThing.ChairBack });
            add(RestaurantThing.Bar, "bar", "Bar counter", "Bar tezgâhı", null);
            add(RestaurantThing.Stool, "bar-stool", "Bar stool", "Bar taburesi", null);
            add(RestaurantThing.Pass, "pass", "Pass with heat lamps", "Isıtıcı lambalı servis tezgâhı", null);
            add(RestaurantThing.Stove, "stove", "Stove with a hood", "Davlumbazlı ocak", null);
            add(RestaurantThing.Fridge, "fridge", "Tall fridge", "Boy buzdolabı", null);
            add(RestaurantThing.Host, "host-stand", "Host's stand", "Karşılama kürsüsü", null);
            add(RestaurantThing.Piano, "grand-piano", "Grand piano", "Kuyruklu piyano", null);
            add(RestaurantThing.PianoBench, "piano-bench", "Piano bench", "Piyano taburesi", null);
            add(RestaurantThing.Plant, "plant", "Plant in a pot", "Saksıda bitki", null);
            add(RestaurantThing.Cashier, "cashier", "Cashier's desk", "Kasa masası", null);
            add(RestaurantThing.Sushi, "sushi-counter", "Sushi counter with a glass case", "Camlı suşi tezgâhı", null);
            add(RestaurantThing.Grill, "grill", "Charcoal grill", "Mangal", null);
            add(RestaurantThing.Wine, "wine-rack", "Rack of bottles", "Şişe rafı", null);

            room = InteriorKind.DriveThru;
            add(DriveThing.Fryer, "fryer", "Fryer with a basket", "Sepetli fritöz", null);
            add(DriveThing.Grill, "flat-grill", "Flat grill with a hood", "Davlumbazlı ızgara plakası", null);
            add(DriveThing.Fridge, "fridge", "Tall fridge", "Boy buzdolabı", null);
            add(DriveThing.Drinks, "drinks-machine", "Drinks machine", "İçecek makinesi", null);
            add(DriveThing.Prep, "prep-table", "Prep table with heat lamps", "Isıtıcı lambalı hazırlık tezgâhı", null);
            add(DriveThing.Hatch, "serving-window", "Serving window to the cars", "Arabaya servis penceresi", null);
            add(DriveThing.Counter, "order-counter", "Order counter with tills", "Kasalı sipariş tezgâhı", null);
            add(DriveThing.Table, "table", "Small table", "Küçük masa", null);
            add(DriveThing.Chair, "chair", "Red chair", "Kırmızı sandalye", new[] { DriveThing.ChairBack });
            add(DriveThing.Bin, "tray-bin", "Bin with trays on top", "Tepsili çöp kutusu", null);
            add(DriveThing.Plant, "plant", "Plant in a pot", "Saksıda bitki", null);

            room = InteriorKind.FuelShop;
            add(FuelThing.Counter, "till-counter", "Counter with tills", "Kasalı tezgâh", null);
            add(FuelThing.Shelf, "shelf", "Shelf of packets", "Paket rafı", null);
            add(FuelThing.Fridge, "drinks-fridge", "Glass-fronted fridge", "Cam kapaklı dolap", null);
            add(FuelThing.Coffee, "coffee-machine", "Coffee machine", "Kahve makinesi", null);
            add(FuelThing.CafeBar, "cafe-bar", "Café bar with cakes", "Pastalı kafe tezgâhı", null);
            add(FuelThing.HotFood, "hot-case", "Hot-food case", "Sıcak yemek dolabı", null);
            add(FuelThing.Table, "table", "Round table", "Yuvarlak masa", null);
            add(FuelThing.Chair, "chair", "Café chair", "Kafe sandalyesi", new[] { FuelThing.ChairBack });
            add(FuelThing.Rack, "snack-rack", "Snack rack", "Atıştırmalık rafı", null);
            add(FuelThing.Plant, "plant", "Plant in a pot", "Saksıda bitki", null);

            room = InteriorKind.Station;
            add(RailThing.Barrier, "gate-rail", "Glass rail beside the turnstiles", "Turnike yanı cam korkuluk", null);
            add(RailThing.GatePost, "turnstile", "Turnstile post", "Turnike direği", null);
            add(RailThing.Counter, "ticket-windows", "Row of ticket windows", "Bilet gişeleri", null);
            add(RailThing.Machine, "ticket-machine", "Ticket machine", "Bilet makinesi", null);
            add(RailThing.Info, "information-desk", "Information desk", "Danışma masası", null);
            add(RailThing.Bench, "waiting-bench", "Waiting bench", "Bekleme bankı", new[] { RailThing.BenchBack });
            add(RailThing.CafeBar, "cafe-bar", "Café bar", "Kafe tezgâhı", null);
            add(RailThing.Table, "table", "Round table", "Yuvarlak masa", null);
            add(RailThing.Chair, "chair", "Café chair", "Kafe sandalyesi", new[] { RailThing.ChairBack });
            add(RailThing.Kiosk, "newsstand", "Newsstand", "Gazete büfesi", null);
            add(RailThing.Arch, "security-arch", "Security arch", "Güvenlik kapısı", null);
            add(RailThing.Scanner, "bag-scanner", "Bag scanner", "Bagaj tarama cihazı", null);
            add(RailThing.Plant, "plant", "Plant in a pot", "Saksıda bitki", null);
            add(RailThing.Bin, "bin", "Litter bin", "Çöp kutusu", null);
            add(RailThing.EscDown, "escalator-down", "Escalator going down", "Aşağı yürüyen merdiven", null);
            add(RailThing.EscUp, "escalator-up", "Escalator going up", "Yukarı yürüyen merdiven", null);
            add(RailThing.Stair, "stairs", "Stair", "Merdiven", null);
            add(RailThing.LiftShaft, "glass-lift", "Glass lift shaft", "Cam asansör kuyusu", null);
            add(RailThing.Board, "platform-screen", "Platform screen", "Peron ekranı", null);
            add(RailThing.Vending, "vending", "Vending machine", "Otomat", null);
            add(RailThing.Help, "help-point", "Help point", "Yardım noktası", null);

            room = InteriorKind.CoachHall;
            add(CoachThing.Counter, "ticket-office", "Ticket office of a coach company", "Otobüs firması gişesi", null);
            add(CoachThing.Bench, "waiting-bench", "Waiting bench", "Bekleme bankı", new[] { CoachThing.BenchBack });
            add(CoachThing.Bar, "tea-bar", "Tea bar", "Çay ocağı tezgâhı", null);
            add(CoachThing.Table, "table", "Tea table", "Çay masası", null);
            add(CoachThing.Chair, "chair", "Tea house chair", "Çay bahçesi sandalyesi", new[] { CoachThing.ChairBack });
            add(CoachThing.Kiosk, "newsstand", "Newsstand", "Gazete büfesi", null);
            add(CoachThing.Info, "information-desk", "Information desk", "Danışma masası", null);
            add(CoachThing.Machine, "ticket-machine", "Ticket machine", "Bilet makinesi", null);
            add(CoachThing.Luggage, "left-luggage", "Left-luggage counter", "Emanet bankosu", null);
            add(CoachThing.Shelves, "luggage-shelves", "Shelves of cases", "Bavul rafları", null);
            add(CoachThing.Cases, "cases", "Pile of suitcases", "Bavul yığını", null);
            add(CoachThing.Vending, "vending", "Vending machine", "Otomat", null);
            add(CoachThing.Plant, "plant", "Plant in a pot", "Saksıda bitki", null);
            add(CoachThing.Bin, "bin", "Litter bin", "Çöp kutusu", null);

            room = InteriorKind.Pier;
            add(PierThing.Counter, "token-office", "Token office", "Jeton gişesi", null);
            add(PierThing.Machine, "ticket-machine", "Ticket machine", "Bilet makinesi", null);
            add(PierThing.Rail, "queue-rail", "Rail of the turnstiles", "Turnike korkuluğu", null);
            add(PierThing.Post, "turnstile", "Turnstile", "Turnike", null);
            add(PierThing.Bench, "waiting-bench", "Waiting bench", "Bekleme bankı", new[] { PierThing.BenchBack });
            add(PierThing.Bar, "tea-bar", "Tea bar", "Çay ocağı tezgâhı", null);
            add(PierThing.Table, "table", "Tea table", "Çay masası", null);
            add(PierThing.Chair, "chair", "Tea house chair", "Çay bahçesi sandalyesi", new[] { PierThing.ChairBack });
            add(PierThing.Kiosk, "newsstand", "Newsstand", "Gazete büfesi", null);
            add(PierThing.Simit, "simit-cart", "Simit cart", "Simit arabası", null);
            add(PierThing.Lifebuoy, "lifebuoy", "Lifebuoy on a stand", "Can simidi", null);
            add(PierThing.Cat, "cat", "Cat of the pier", "İskele kedisi", null);
            add(PierThing.Plant, "plant", "Plant in a pot", "Saksıda bitki", null);
            add(PierThing.Bin, "bin", "Litter bin", "Çöp kutusu", null);

            room = InteriorKind.ZooHouse;
            add(ZooThing.Tank, "glass-case", "Glass case with a snake", "Yılanlı cam dolap", null);
            add(ZooThing.Pool, "animal-pool", "Pool with animals", "Hayvanlı havuz", null);
            add(ZooThing.Column, "round-tank", "Round fish tank", "Silindir akvaryum", null);
            add(ZooThing.Tree, "indoor-tree", "Tree of the aviary", "Kuşhane ağacı", null);
            add(ZooThing.Perch, "bird-perch", "Perch with parrots", "Papağan tüneği", null);
            add(ZooThing.Rock, "rock", "Rock", "Kaya", null);
            add(ZooThing.Sign, "information-sign", "Information sign", "Bilgi levhası", null);
            add(ZooThing.Bench, "bench", "Bench", "Bank", null);
            add(ZooThing.Rail, "viewing-rail", "Viewing rail", "Seyir korkuluğu", null);
            add(ZooThing.ExamTable, "examining-table", "Examining table", "Muayene masası", null);
            add(ZooThing.Pen, "recovery-pen", "Recovery pen", "Bakım bölmesi", null);
            add(ZooThing.Scale, "animal-scale", "Animal scale", "Hayvan kantarı", null);
            add(ZooThing.Cabinet, "medicine-cabinet", "Medicine cabinet", "İlaç dolabı", null);
            add(ZooThing.Desk, "vet-desk", "Vet's desk", "Veteriner masası", null);
            add(ZooThing.FoodBench, "food-bench", "Food preparation bench", "Yem hazırlama tezgâhı", null);
            add(ZooThing.Shelf, "toy-shelf", "Shelf of soft animals", "Peluş hayvan rafı", null);
            add(ZooThing.Rack, "card-rack", "Postcard rack", "Kartpostal standı", null);
            add(ZooThing.Till, "till", "Shop till", "Dükkân kasası", null);
            add(ZooThing.Toy, "soft-giraffe", "Great soft giraffe", "Dev peluş zürafa", null);
            add(ZooThing.Bar, "cafe-bar", "Café bar", "Kafe tezgâhı", null);
            add(ZooThing.Table, "table", "Café table", "Kafe masası", null);
            add(ZooThing.Chair, "chair", "Café chair", "Kafe sandalyesi", new[] { ZooThing.ChairBack });
            add(ZooThing.Plant, "plant", "Plant in a pot", "Saksıda bitki", null);
            add(ZooThing.Bin, "bin", "Litter bin", "Çöp kutusu", null);

            room = InteriorKind.Entrance;
            add(HomeThing.Mailboxes, "mailboxes", "Wall of mailboxes", "Posta kutuları", null);
            add(HomeThing.Stairs, "stairs", "Stair", "Merdiven", null);
            add(HomeThing.Lift, "lift", "Lift", "Asansör", null);
            add(HomeThing.Reception, "porter-desk", "Porter's desk", "Kapıcı masası", null);
            add(HomeThing.Bench, "waiting-bench", "Bench", "Bekleme bankı", null);
            add(HomeThing.Plant, "plant", "Potted plant", "Saksı bitkisi", null);

            room = InteriorKind.Library;
            add(LibraryThing.WallCase, "bookcase", "Tall bookcase", "Yüksek kitaplık", null);
            add(LibraryThing.Stack, "stack", "Row of bookshelves", "Kitap rafı sırası", null);
            add(LibraryThing.Table, "reading-table", "Reading table", "Okuma masası", null);
            add(LibraryThing.Seat, "chair", "Reading chair", "Okuma sandalyesi", new[] { LibraryThing.SeatBack });
            add(LibraryThing.Carrel, "study-desk", "Study desk", "Çalışma masası", null);
            add(LibraryThing.Counter, "loan-desk", "Loan desk", "Ödünç masası", null);
            add(LibraryThing.HoldShelf, "hold-shelf", "Shelf of held books", "Ayırtılan kitap rafı", null);
            add(LibraryThing.ReturnBox, "return-box", "Return box", "İade kutusu", null);
            add(LibraryThing.Catalog, "catalogue", "Catalogue computers", "Katalog bilgisayarları", null);
            add(LibraryThing.Magazines, "magazines", "Magazine stand", "Dergilik", null);
            add(LibraryThing.ArmSeat, "armchair", "Armchair", "Berjer koltuk", new[] { LibraryThing.ArmBack });
            add(LibraryThing.LowTable, "low-table", "Low table", "Sehpa", null);
            add(LibraryThing.KidShelf, "kid-shelf", "Children's shelf", "Çocuk kitaplığı", null);
            add(LibraryThing.KidTable, "kid-table", "Children's table", "Çocuk masası", null);
            add(LibraryThing.Stool, "kid-stool", "Child's stool", "Çocuk taburesi", null);
            add(LibraryThing.BeanBag, "bean-bag", "Bean bag", "Armut koltuk", null);
            add(LibraryThing.Horse, "rocking-horse", "Rocking horse", "Sallanan at", null);
            add(LibraryThing.Globe, "globe", "Globe", "Yerküre", null);
            add(LibraryThing.FloorLamp, "floor-lamp", "Floor lamp", "Lambader", null);
            add(LibraryThing.Plant, "plant", "Potted plant", "Saksı bitkisi", null);

            room = InteriorKind.Mosque;
            add(MosqueThing.Pillar, "pillar", "Pier of the dome", "Kubbe ayağı", null);
            add(MosqueThing.MinberStep, "minbar", "Minbar", "Minber", new[] { MosqueThing.MinberStep, MosqueThing.MinberCap, MosqueThing.MinberRail });
            add(MosqueThing.Pulpit, "pulpit", "Preaching pulpit", "Vaaz kürsüsü", null);
            add(MosqueThing.Gallery, "gallery", "Women's gallery", "Kadınlar mahfili", new[] { MosqueThing.GalleryPost, MosqueThing.GalleryRail });
            add(MosqueThing.Stair, "gallery-stair", "Gallery stair", "Mahfil merdiveni", new[] { MosqueThing.Stair, MosqueThing.StairRail });
            add(MosqueThing.Muezzin, "muezzin-platform", "Muezzin's platform", "Müezzin mahfili", null);
            add(MosqueThing.Partition, "partition", "Low partition", "Alçak bölme", null);
            add(MosqueThing.ShoeRack, "shoe-rack", "Shoe rack", "Ayakkabılık", null);
            add(MosqueThing.QuranShelf, "quran-shelf", "Shelf of Qurans", "Mushaf rafı", null);
            add(MosqueThing.BookStand, "book-stand", "Book stand", "Rahle", null);
            add(MosqueThing.Beads, "beads", "Prayer beads stand", "Tesbihlik", null);
            add(MosqueThing.Chandelier, "chandelier", "Ring of lamps", "Kandilli avize", null);

            room = InteriorKind.Police;
            add(PoliceThing.Table, "statement-table", "Statement table", "İfade masası", null);
            add(PoliceThing.Seat, "chair", "Chair", "Sandalye", new[] { PoliceThing.SeatBack });
            add(PoliceThing.ChiefDesk, "chief-desk", "Chief's desk", "Amir masası", null);
            add(PoliceThing.Cabinet, "cabinet", "Cabinet", "Dolap", null);
            add(PoliceThing.Bookcase, "bookcase", "Bookcase", "Kitaplık", null);
            add(PoliceThing.Evidence, "evidence-shelves", "Evidence shelves", "Delil rafları", null);
            add(PoliceThing.RadioDesk, "radio-desk", "Radio desk", "Telsiz masası", null);
            add(PoliceThing.Desk, "desk", "Officer's desk", "Memur masası", null);
            add(PoliceThing.Lockers, "lockers", "Lockers", "Soyunma dolapları", null);
            add(PoliceThing.Counter, "duty-counter", "Duty counter", "Nöbetçi bankosu", null);
            add(PoliceThing.Bench, "bench", "Waiting bench", "Bekleme bankı", new[] { PoliceThing.BenchBack });
            add(PoliceThing.Bars, "bars", "Cell bars", "Nezarethane parmaklığı", null);
            add(PoliceThing.CellBench, "cell-bench", "Cell bench", "Nezarethane bankı", null);
            add(PoliceThing.Coffee, "coffee", "Coffee corner", "Çay kahve köşesi", null);
            add(PoliceThing.Printer, "printer", "Printer", "Yazıcı", null);
            add(PoliceThing.Water, "water", "Water dispenser", "Su sebili", null);
            add(PoliceThing.Plant, "plant", "Potted plant", "Saksı bitkisi", null);
            add(PoliceThing.Dog, "dog", "Sleeping dog", "Uyuyan köpek", null);

            room = InteriorKind.Gym;
            add(GymThing.Stand, "stand", "Row of seats", "Tribün sırası", null);
            add(GymThing.HoopPost, "hoop", "Basketball hoop", "Basketbol potası", new[] { GymThing.Board, GymThing.Rim });
            add(GymThing.NetPost, "volleyball-net", "Volleyball net", "Voleybol filesi", new[] { GymThing.NetPost, GymThing.Net });
            add(GymThing.Ladder, "wall-bars", "Wall bars", "Jimnastik merdiveni", null);
            add(GymThing.Bench, "team-bench", "Team bench", "Yedek sırası", null);
            add(GymThing.Table, "scorer-table", "Scorer's table", "Yazı hakemi masası", null);
            add(GymThing.Chair, "scorer-chair", "Scorer's chair", "Hakem sandalyesi", new[] { GymThing.ChairBack });
            add(GymThing.Fence, "fence", "Equipment fence", "Malzeme köşesi çiti", null);
            add(GymThing.BallRack, "ball-rack", "Ball rack", "Top rafı", null);
            add(GymThing.Mats, "mats", "Mats", "Minderler", null);
            add(GymThing.Vault, "vault-box", "Vaulting box", "Atlama kasası", null);
            add(GymThing.Water, "water", "Water dispenser", "Su sebili", null);

            room = InteriorKind.Changing;
            add(ChangingThing.Locker, "lockers", "Changing room locker", "Soyunma odası dolabı", null);
            add(ChangingThing.Bench, "bench", "Changing room bench", "Soyunma odası bankı", null);
            add(ChangingThing.Partition, "shower-screen", "Shower screen", "Duş bölmesi", null);
            add(ChangingThing.Sinks, "basins", "Wash basins", "Lavabo tezgâhı", null);
            add(ChangingThing.Physio, "physio-table", "Physiotherapy table", "Masaj masası", null);
            add(ChangingThing.Towels, "towel-shelf", "Towel shelf", "Havlu rafı", null);
            add(ChangingThing.KitBag, "kit-bag", "Kit bag", "Spor çantası", null);
            add(ChangingThing.Balls, "ball-basket", "Ball basket", "Top sepeti", null);
            add(ChangingThing.Water, "water", "Changing room water", "Soyunma odası sebili", null);
            add(ChangingThing.Laundry, "laundry", "Laundry basket", "Çamaşır sepeti", null);

            room = InteriorKind.Lobby;
            add(LobbyThing.Belt, "baggage-belt", "Baggage belt", "Bagaj bandı", null);
            add(LobbyThing.Hatch, "baggage-hatch", "Baggage hatch", "Bagaj bandı ağzı", null);
            add(LobbyThing.Desk, "check-in-desk", "Check-in desk", "Check-in bankosu", null);
            add(LobbyThing.Chair, "agent-chair", "Agent's chair", "Görevli sandalyesi", null);
            add(LobbyThing.Rope, "queue-rope", "Queue rope", "Sıra şeridi", null);
            add(LobbyThing.News, "news-stand", "News stand", "Gazete büfesi", null);
            add(LobbyThing.Seat, "waiting-seat", "Waiting seat", "Bekleme koltuğu", new[] { LobbyThing.SeatBack });
            add(LobbyThing.Trolleys, "trolleys", "Luggage trolleys", "Bagaj arabaları", null);
            add(LobbyThing.Info, "information", "Information desk", "Danışma bankosu", null);
            add(LobbyThing.Kiosk, "kiosk", "Check-in kiosk", "Check-in kioskı", null);
            add(LobbyThing.Table, "security-table", "Security table", "Güvenlik tezgâhı", null);
            add(LobbyThing.XRay, "x-ray", "X-ray machine", "X-ray cihazı", null);
            add(LobbyThing.Arch, "detector-arch", "Detector arch", "Metal dedektör kapısı", null);
            add(LobbyThing.Rail, "barrier", "Barrier", "Bariyer", null);
            add(LobbyThing.Booth, "passport-booth", "Passport booth", "Pasaport kabini", null);
            add(LobbyThing.Screen, "glass-screen", "Glass screen", "Cam bölme", null);
            add(LobbyThing.Vending, "vending", "Vending machine", "Otomat", null);
            add(LobbyThing.CafeBar, "cafe-bar", "Café bar", "Kafe bankosu", null);
            add(LobbyThing.CafeTable, "cafe-table", "Café table", "Kafe masası", null);
            add(LobbyThing.Stool, "cafe-stool", "Café stool", "Kafe taburesi", null);
            add(LobbyThing.Plant, "plant", "Potted plant", "Saksı bitkisi", null);

            room = InteriorKind.Gates;
            add(GateThing.Podium, "gate-desk", "Gate desk", "Kapı bankosu", null);
            add(GateThing.Seat, "seat", "Gate seat", "Kapı bekleme koltuğu", new[] { GateThing.SeatBack });
            add(GateThing.Board, "departure-screen", "Departure screen", "Kalkış panosu", null);
            add(GateThing.Buffet, "buffet", "Buffet", "Büfe", null);
            add(GateThing.Shelf, "duty-free-shelf", "Duty free shelf", "Gümrüksüz mağaza rafı", null);
            add(GateThing.Till, "duty-free-till", "Duty free till", "Gümrüksüz mağaza kasası", null);
            add(GateThing.LobbySign, "lobby-sign", "Lobby door sign", "Lobi kapısı tabelası", null);
            add(GateThing.Water, "water", "Water dispenser", "Su sebili", null);
            add(GateThing.Plant, "plant", "Potted plant", "Saksı bitkisi", null);

            room = InteriorKind.Mall;
            add(MallThing.Fountain, "fountain", "Atrium fountain", "Avlu havuzu", null);
            add(MallThing.Bench, "bench", "Mall bench", "Oturma bankı", new[] { MallThing.BenchBack });
            add(MallThing.Plant, "plant", "Potted plant", "Saksı bitkisi", null);
            add(MallThing.Info, "information", "Information desk", "Danışma bankosu", null);
            add(MallThing.Stand, "stand", "Sales stand", "Satış standı", null);
            add(MallThing.Cart, "ice-cream-cart", "Ice cream cart", "Dondurma arabası", null);
            add(MallThing.EscUp, "escalator-up", "Escalator going up", "Çıkan yürüyen merdiven", null);
            add(MallThing.EscDown, "escalator-down", "Escalator going down", "İnen yürüyen merdiven", null);
            add(MallThing.Lift, "glass-lift", "Glass lift", "Cam asansör", null);
            add(MallThing.Rail, "railing", "Atrium railing", "Galeri korkuluğu", null);
            add(MallThing.Shelf, "shop-shelf", "Shop shelf", "Mağaza rafı", null);
            add(MallThing.ShopGlass, "shop-window", "Shop window", "Vitrin camı", null);
            add(MallThing.Display, "display", "Shop display", "Vitrin standı", null);
            add(MallThing.ShopSign, "shop-sign", "Shop sign", "Mağaza tabelası", null);
            add(MallThing.FoodCounter, "food-counter", "Food counter", "Yemek bankosu", null);
            add(MallThing.Kitchen, "kitchen", "Food court kitchen", "Yemek katı mutfağı", null);
            add(MallThing.Table, "food-table", "Food court table", "Yemek masası", null);
            add(MallThing.Stool, "stool", "Food court stool", "Yemek katı taburesi", null);
            add(MallThing.PlayFence, "play-fence", "Play corner fence", "Oyun alanı çiti", null);
            add(MallThing.Slide, "slide", "Slide", "Kaydırak", null);
            add(MallThing.BallPit, "ball-pit", "Ball pit", "Top havuzu", null);
            add(MallThing.TicketBooth, "cinema-booth", "Cinema ticket booth", "Sinema gişesi", null);
            add(MallThing.Popcorn, "popcorn", "Popcorn counter", "Patlamış mısır tezgâhı", null);
            add(MallThing.Arcade, "arcade", "Arcade machine", "Atari makinesi", null);
            add(MallThing.Claw, "claw", "Claw machine", "Vinç oyunu", null);
            add(MallThing.Hockey, "air-hockey", "Air hockey table", "Hava hokeyi masası", null);
            return l;
        }
    }
}
