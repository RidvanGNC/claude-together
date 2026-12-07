// Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
using System;
using System.Collections.Generic;

namespace ClaudeTogether
{
    /// <summary>A category of assets (a top group such as "decor", or a sub-group such as "decor/street").</summary>
    sealed class AssetCategory
    {
        public string Id = "", Name = "", NameTr = "";
        public bool Builtin;

        public AssetCategory() { }
        public AssetCategory(string id, string name, string nameTr) { Id = id; Name = name; NameTr = nameTr; Builtin = true; }

        public bool IsTop { get { return Id.IndexOf('/') < 0; } }
        public string Parent { get { int k = Id.IndexOf('/'); return k < 0 ? "" : Id.Substring(0, k); } }
        public string DisplayName(string lang) { return lang == "tr" && NameTr.Length > 0 ? NameTr : Name; }
    }

    /// <summary>The categories the registry starts with (more can be added in the manager).</summary>
    static class AssetCategories
    {
        public static List<AssetCategory> Default()
        {
            List<AssetCategory> l = new List<AssetCategory>();
            Action<string, string, string> a = delegate(string id, string en, string tr) { l.Add(new AssetCategory(id, en, tr)); };
            a("ground", "Ground", "Zemin");
            a("ground/natural", "Natural", "Doğal"); a("ground/water", "Water", "Su"); a("ground/paving", "Paving", "Kaldırım ve döşeme"); a("ground/terrain", "Building ground", "Yapı zemini");
            a("road", "Roads", "Yol");
            a("road/asphalt", "Asphalt", "Asfalt"); a("road/marking", "Markings", "Yol çizgileri"); a("road/rail", "Rails", "Ray");
            a("building", "Buildings", "Bina");
            a("building/residential", "Homes", "Konut"); a("building/commercial", "Shops and offices", "Ticaret ve ofis"); a("building/public", "Public", "Kamu"); a("building/special", "Special", "Özel"); a("building/construction", "Construction", "İnşaat"); a("building/part", "Parts", "Bina parçası");
            a("vehicle", "Vehicles", "Araç");
            a("vehicle/car", "Cars", "Otomobil"); a("vehicle/heavy", "Trucks and buses", "Kamyon ve otobüs"); a("vehicle/air", "Aircraft", "Hava taşıtı"); a("vehicle/emergency", "Emergency", "Acil durum"); a("vehicle/rail", "Rail", "Raylı"); a("vehicle/construction", "Construction", "İş makinesi");
            a("living", "Living", "Canlı");
            a("living/people", "People", "İnsan"); a("living/animal", "Animals", "Hayvan");
            a("plant", "Plants", "Bitki");
            a("plant/tree", "Trees", "Ağaç"); a("plant/bush", "Bushes", "Çalı"); a("plant/flower", "Flowers", "Çiçek");
            a("decor", "Decor", "Dekor");
            a("decor/street", "Street", "Sokak"); a("decor/garden", "Garden", "Bahçe"); a("decor/beach", "Beach", "Plaj"); a("decor/construction", "Building site", "Şantiye"); a("decor/fun", "Funfair", "Lunapark"); a("decor/playground", "Playground", "Oyun alanı"); a("decor/airport", "Airport", "Havalimanı");
            a("landform", "Land", "Arazi");
            a("landform/mountain", "Mountains", "Dağ"); a("landform/edge", "Edge of the map", "Harita kenarı");
            a("structure", "Structures", "Yapı");
            a("structure/bridge", "Bridges", "Köprü"); a("structure/transit", "Transit", "Ulaşım"); a("structure/school", "Fences and gates", "Çit ve kapılar");
            a("light", "Lights", "Işık");
            a("light/lamp", "Lamps", "Lamba"); a("light/vehicle", "Vehicle lights", "Araç farı");
            a("effect", "Effects", "Efekt");
            a("effect/weather", "Weather", "Hava");
            a("interior", "Interiors", "İç mekân");
            a("interior/bank", "Bank", "Banka"); a("interior/market", "Market", "Market"); a("interior/library", "Library", "Kütüphane"); a("interior/mosque", "Mosque", "Cami");
            a("interior/home", "Flat", "Daire"); a("interior/garage", "Garage", "Garaj"); a("interior/church", "Church", "Kilise"); a("interior/museum", "Museum", "Müze"); a("interior/hospital", "Hospital", "Hastane"); a("interior/station", "Railway station", "Tren garı"); a("interior/coachhall", "Coach terminal", "Otogar"); a("interior/pier", "Ferry pier", "Vapur iskelesi"); a("interior/zoohouse", "Zoo house", "Hayvanat bahçesi evi"); a("interior/school", "School", "Okul"); a("interior/barber", "Barber", "Berber"); a("interior/gallery", "Car gallery", "Oto galeri"); a("interior/restaurant", "Restaurant", "Restoran"); a("interior/drivethru", "Drive-through", "Arabaya servis"); a("interior/fuelshop", "Station shop", "İstasyon dükkânı"); a("interior/entrance", "Block entrance", "Apartman girişi"); a("interior/police", "Police station", "Polis karakolu"); a("interior/gym", "Sports hall", "Spor salonu"); a("interior/airport", "Airport", "Havalimanı"); a("interior/mall", "Mall", "Alışveriş merkezi");
            return l;
        }
    }
}
