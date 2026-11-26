# Havalimanı – araştırma, kararlar, plan

Kullanıcı isteği (2026-11-26): havalimanı haritanın **en üstündeki 7x2 lotluk alanın tamamını** kaplayacak; pistler büyük; uçaklar iner-kalkar **ve gökyüzünden geçer** (tam canlılık); parçalar asset olacak, zemin kilitli kompleks olacak (binalar düzenleme modunda taşınabilir); yapmadan önce internetten bakılacak.

> **2026-11-27:** duvardaki yol ağızları kaldırıldı, havalimanı bir blok kuzeye alındı ve önüne ön alan eklendi. 2. bölümdeki 1, 2 ve 3. kararların yerini [05-hata-ve-on-alan.md](05-hata-ve-on-alan.md) aldı.

## 1. Araştırma (özet)

- Bileşenler (FAA AC 150/5300-4B, Britannica, ders notları): **pist** (iniş-kalkış), **taksi yolu** (pisti apron/hangar/terminalle bağlar; paralel taksi yolu + çıkış taksi yolları + bekleme noktası), **apron** (park, yolcu bindirme, yakıt, servis), **terminal**, **kontrol kulesi** (tüm saha görüş hattında olmalı), **hangar**, yakıt, itfaiye, yardımcı yollar. Büyük OpenTTD havalimanı 11x9 karo, 4 pist; küçük havalimanları tek pist + paralel taksi yolu.
- Pist işaretleri ([FAA AIM 2-3](https://www.faa.gov/air_traffic/publications/atpubs/aim_html/chap2_section_3.html), [AvWeb](https://avweb.com/features/runway-markings/), [AOPA](https://aopa.org/news-and-media/all-news/2021/march/flight-training-magazine/runway-markings)): her uçta **numara** (manyetik yön / 10: 09 ve 27), **eşik çizgileri**, **ortahat kesik çizgileri** (120 ft çizgi, 80 ft boşluk), **dokunma bölgesi çubukları** (500 ft aralıkla çiftler), **hedef noktası** (eşikten ~1000 ft, iki büyük dikdörtgen), **kenar çizgileri**. Taksi yolunda sarı eksen çizgisi, bekleme çizgisi.
- Işıklar ([Britannica](https://www.britannica.com/technology/airport/Navigational-aids-lighting-and-marking), FAA AIM): **kenar ışıkları** beyaz, eşikte yeşil / pist sonunda kırmızı, **yaklaşma ışıkları** uzatılmış eksende beyaz, **PAPI** (4 ışık, kırmızı-beyaz), taksi yolu kenarında mavi, ortahatta yeşil.
- Oyun örnekleri: OpenTTD'de uçak yolları sabit parçalarla (apron, taksi yolu, pist) kurulur ve ilk sorun tıkanmadır; çözüm tek yönlü, sıralı slotlarla akıştır. Bu projede de **zaman çizelgesi (slot) ile tek-pist, çarpışmasız** akış kuruyoruz.

## 2. Kararlar

1. **Yer:** `bi = -1..5` x `bj = -4..-3` (14 lot), yani `i ∈ [-9, 54)`, `j ∈ [-36, -18)` ("7x2"). Bu alandaki şantiye lotları ve **tren istasyonu lotu (5,-4)** kalkar; havalimanı terminali onun yerini alır. Nehir sütunu (bi=6) ve onun kuzey tüneli kalır.
2. **Duvarlı kompleks:** havalimanı kapalı bir alan, **güney duvarı `j = -19` hattında**. Alana giren sokaklar (j boyunca 7 sokak: m = -1..5, tramvay sokağı dahil) duvardaki **portallardan** (yol tüneli ağzı) girer; araba, yaya ve tramvay duvarın içinde görünmez olur ve oradan çıkar. Trafik/tramvay simülasyonu **değişmez**: araçlar kuzey kenara kadar sürer, ama alan içinde çizilmez (duvarın içinde kırpılır). Kavşak direkleri alan içinde yoktur. Kuzey/batı/doğu kenarındaki bu satırların tünelleri kalkar (arazi, pistin ötesinde dağlarla sürer).
3. **Tramvay:** hat aynen aynı rota (TerminalJ = -31); tramvay portala girer, istasyon **yer altında, terminalin altında** (hat yer altı kuralı ile uyumlu; ileride "istasyona gir" görünümü bu istasyon olabilir).
4. **Yerleşim** (karo): pist `j -35..-33` (3 geniş), `i -6 .. 43` (50 uzun; batı ucu uçurum kenarına yakın, uçaklar dağların üstünden gelir); çim şerit `-32`; **paralel taksi yolu** `j -31..-30` (2 geniş) + çıkış taksi yolları `i ≈ 30..31` ve `i ≈ 3..4` + doğu uçta bekleme noktası; **apron** `j -29..-24`, `i 6..41` (4 park yeri); **terminal** `j -23..-21`, `i 10..38` (cam cepheli, 4 jet köprüsü apron tarafında), önünde **yaya/otobüs meydanı** `j -20..-19` (güney kapı); **kule** doğu uçta, **2 hangar** batıda (`i -6..3`, `j -29..-24`), park alanları (`Parking`) iki yanda, yakıt tankları doğuda, rüzgâr tulumu. Pist yönü batı-doğu; **iniş doğuya doğru** (batıdan, dağların üstünden gelir), **kalkış batıya** (doğu uçtan geri taksiyle girer, batıya kalkar), böylece şehrin üstünden alçak uçuş olmaz; yüksekten geçenler şehrin üstünden geçer.
5. **Zemin:** yeni `Ground` türleri `Runway`, `Taxiway`, `Apron` (asfalt, işaretlerle), mevcut `Grass`, `Parking`, `Plaza`, `Road`, `Walk`. Hepsi `MapModel` zemininde, harita dosyasında; `MapGenerator.RulesVersion` artar.
6. **Asset:** `building.airport-terminal`, `building.control-tower`, `building.hangar`, `prop.airport.*` (rüzgâr tulumu, yakıt tankı, pist ışığı, PAPI, jet köprüsü, bagaj arabası, merdiven), `vehicle.aircraft.jet`, `vehicle.aircraft.prop`, `vehicle.airport-bus`. Her birinin iki zorunlu görünümü ve ışıkları Asset Yöneticisi'nde. Zemin (pist, taksi yolu, apron, işaretler) kodla çizilir ve kilitlidir; kule, hangar, yakıt gibi binalar düzenleme modunda taşınabilir (terminal ve jet köprüleri kilitli).
7. **Uçaklar:** zamana göre saf işlev (çöp kamyonu gibi): sabit **tarife döngüsü** (örn. 6 dakika), her uçuş bir park yeri kullanır; evreler: yaklaşma (alçalır) → iniş koşusu → çıkış taksi yolu → taksi → park (yolcular iner-biner) → itme/taksi → bekleme → kalkış koşusu → tırmanış. Aynı anda pistte tek uçak; testler çarpışma ve pist doluluğunu kanıtlar. **Gökyüzünden geçenler:** yüksek irtifada, haritayı çaprazlayan sabit hatlı uçaklar (gölge, gece yanıp sönen ışık).
8. **Çizim:** `ItemKind.Aircraft` (dünya katmanı, kutusunun z'si irtifa; sıralayıcı havadaki uçağı binaların önüne koyar), `ItemKind.AircraftShadow` (Decal). Uçaklar `WorldRay` ile çizilir; 8 yön x (düz / burun yukarı). Pist ışıkları (kenar, ortahat, eşik, PAPI) ışık motorunun alan/nokta ışıklarıdır; gece yanar.
9. **Düzenleme modu:** hareket durur (uçaklar dahil); havalimanı zemini `Hard` zemin sayılır (üstüne bina/ağaç/eşya konmaz); terminal ve jet köprüleri `Locked`.

## 3. Aşamalar

- **A – Harita modeli:** havalimanı dikdörtgeni (`CityMap.Air*`), yeni zemin türleri, `GroundAtRaw`, lot türü `Airport` (bina/prop listeleri: terminal, kule, hangar…), istasyon kalkar, kavşak direkleri alan içinde yok, kuzey/batı/doğu tünelleri yok, duvar + portallar için işaretler; harita doğrulayıcı ve testler; `RulesVersion` 2.
- **B – Zemin çizimi ve duvar:** pist/taksi/apron boyası, işaretler (numara, eşik, ortahat, dokunma, hedef noktası, kenar), duvar ve portallar, araç/yaya/tramvay kırpma (duvarın içi).
- **C – Binalar ve propslar:** terminal, kule, hangar, rüzgâr tulumu, yakıt, jet köprüsü, pist ışığı varlıkları (asset kaydı + çizim + ışık).
- **D – Uçak modeli ve tarife:** saf mantık (`src/City/Sim/Airport.cs`), yol parçaları (düz + yay, `CarPath` ile), uçuş evreleri, slot tablosu, testler.
- **E – Uçak çizimi:** jet ve pervaneli sprite, gölge, ışıklar, gökyüzünden geçenler.
- **F – Yaşam:** yolcular (apron yürüyüşü), otobüs, bagaj arabası; düzenleme modu kuralları ve kilitler; belgeler.

Her aşamada: testler, ekran görüntüsü, `03-ilerleme.md`, commit.
