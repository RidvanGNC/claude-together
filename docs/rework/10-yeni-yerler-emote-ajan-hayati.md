# 10 – Yeni yerler (ek haritalar), duygu baloncukları ve ajanların şehir hayatı (2026-12-07)

Kullanıcının isteği: ana şehre **konmayacak**, önce görüntü amaçlı dışarıda (ek haritalarda) tasarlanacak yeni yerler; npc'ler ve ajanlar için duygu (emote) baloncukları; ajanların şehirde yaşaması, evleri olması ve üst menüden seçilip takip edilebilmesi.

Çalışma kuralları (09 numaralı planla aynı): fazlara bölünmüş, toplu değil adım adım, otomatik uygulama; **her fazın kapanışı: derleme, bütün testler, o fazın ekran görüntüsüyle göz kontrolü, belge (AGENTS.md ve ilgili README), commit**. Push yok, sürüm yükseltme yok. Araştırma her fazın kendi içindedir: faz başlamadan önce ilgili konu internetten ve gerçek örneklerden araştırılır, bulgular ve kaynaklar fazın "Yapılanlar" bölümüne yazılır; araştırma yapılmadan o yerin tasarımına başlanmaz.

## Değişmeyen kurallar (her faz için)

- C# 5; metinler `Loc.T` ile ve Türkçe karşılıklı; her dosyada telif başlığı; yeni klasöre kısa `README.md`; mantık klasörlerinde WinForms ve System.Drawing yok (`tests/sources.txt`).
- **Ağ kodu yok, telemetri yok.** Araştırmayı ben yaparım, program yapmaz. Emote ve ajan hayatı yalnızca yerel verilerle çalışır; **sohbet içeriği hiçbir yerde görünmez**, yalnızca durum (düşünüyor, bekliyor, bitti).
- Hareket olabildiğince **zamanın saf fonksiyonu** (havalimanı, mekik gibi); her hareketli şey için "hiç kimse bir şeyin içinden geçmez, sıçrama yok, takılıp kalmaz" testi.
- Her yeni yer kodla çizilir (resim dosyası yok), şehrin paleti (`Pal`) ve ışın izleyicisiyle (`WorldRay`), `DepthSorter` ile sıralanır; gece ışıkları ışık motorundan (`AssetLight`).
- İç mekânlar mevcut çatıyı kullanır (`Interior`, `InteriorLife`, `RoomStyle`, `HasInterior`, `Casting`); insanlar yeni karakter motorundan (`src/City/People`) gelir, yeni bir insan çizicisi yazılmaz.
- **Markalar tamamen uydurmadır.** Her isim önce internette aranır; gerçek bir marka, logo ya da ürünle benzerliği varsa değiştirilir (`Brands` listesi, faz 0). Gerçek sanat eseri, logo, bayrak ve portre kopyalanmaz.
- Hız bütçesi: yeni bir yer sürekli çizimde şehirden belirgin ağır olmaz (kare başına ölçülür, eski sürümle karşılaştırılır); sprite'lar parça parça ve yakından uzağa üretilir; ilk resim gecikmesi ölçülüp yazılır.
- Hiçbir kullanıcı verisi silinmez; eski dosyalar son ekle yana alınır.

## Haritalar (varsayılan bölüştürme)

Yeni yerler tek haritaya sığmaz (liman, hayvanat bahçesi, siteler, otogar büyük). Mevcut "Yeni yerler" haritası (saat kulesi, mekik, fabrikalar, askerî bölge) olduğu gibi kalır; yanına beş harita eklenir, hepsine "Yeni yerler" merkezinden girilir.

| Harita | İçindekiler | Fazlar |
| --- | --- | --- |
| A "Yaşam" | apartmanlar, havuzlu siteler, kilise, mezarlık | 2, 3, 7 |
| B "Kamu ve kültür" | müze, şehir hastanesi, okul içi | 8, 9, 10 |
| C "Ticaret ve yemek" | berber, oto galeri, restoranlar, drive-thru, benzin istasyonları, mega binalar | 11 – 14 |
| D "Ulaşım" | tren garı, otogar, vapur iskelesi, liman | 15 – 18 |
| E "Hayvanat bahçesi" | hayvanat bahçesi | 19, 20 |

Her haritanın boyutu kendi araştırma fazında belirlenir (şehir 9'luk bloklarla büyür; ek haritalar sınırlıdır, 44 x 44'ten 96 x 96'ya kadar).

## Faz 0 – Altyapı: harita merkezi, iç mekândan harita'ya dönüş, bina planı (S) (yapıldı)

Araştırma: çok parçalı izometrik haritaların bölge (district) olarak yönetimi; büyük sprite'ların parça parça üretimi; uzun (yüksek) yapıların sıralama sorunları.

- "Yeni yerler" düğmesi bir **merkez** açar: haritaların küçük resimli listesi (şimdilik yalnız mevcut harita; yenileri fazlarla eklenir).
- Ek haritaların ortak iskeleti: harita kaydı (`AnnexMap` gibi, sürüm sürüm çoğaltılmaz; ortak taban ve kayıt), ortak sürükleme, yakınlaştırma, tabela ve "tıkla, yaklaş".
- **İç mekândan çıkınca girilen yere dönüş**: bugün iç mekân yalnız şehre döner; ek haritalardan girilen bir bina kapatılınca aynı haritadaki aynı yere dönülür.
- **Bina planı (`BuildingPlan`)**: bir binanın katları, pencere, balkon ve kapı yerleri tek veridir; dış çizim de iç mekân da ondan okur (apartman ve hastane için dış ve iç uyumu bunun üstüne kurulur).
- `Brands`: uydurma marka kayıt defteri ve benzerlik kontrol listesi (isim, tür, renk, işaret biçimi); kontrol edilmiş isimlerin kaynağı yazılır.
- Hız ölçüm aracı (`tools/dev/*perf*.ps1`) yeni haritaları da kapsar.

Kabul: merkez açılır, mevcut harita değişmeden çalışır, iç mekândan çıkış aynı yere döner, testler yeşil.

**Yapılanlar:**

- `AnnexSheet`/`AnnexSheets` (mantık): harita kimliği, adı, boyutu, kesişen iki yol, işaretli yerler, zemin, şeyler. `MainSheet` mevcut harita (dört yer), `LivingSheet` 64 x 64'lük "Yaşam" haritasının zemini ve yolları (üstü sonraki fazlarda dolacak). Çizici gösterilen haritaya göre çalışır (`WorldArt.AnnexNow`, `UseAnnexSheet`); ilk haritanın kendine özel çizimleri yalnız onda; yeni haritaların çizimi `WorldArt.AnnexSheetItems`'ta tek bir `case`.
- Merkez: sokaktaki *Yeni yerler* düğmesi haritaların listesini açar; haritada başlıkta *Haritalar* ve *Şehre dön* düğmeleri var; haritadan haritaya fade ile geçilir.
- İç mekândan çıkış: bir haritadan girilen bina kapatılınca aynı haritaya ve aynı görünüme dönülür (`roomFrom`); sokaktan girilen yine sokağa döner.
- `BuildingPlan`: katlar, odalar, pencereler (balkonlu olanı da), kapılar; `Validate()` dış duvarda olmayan pencereyi, çakışan odaları, birbirine değmeyen odalar arasındaki kapıyı, penceresiz salon/mutfak/yatak odasını reddeder; `Block(kat)` örnek apartman. Faz 2 ve 9 bunun üstüne kurulur.
- `Brands`: 12 uydurma marka (akaryakıt, yemek, kahve, banka, teknoloji, otel, medya, enerji, gemi, araba, otobüs); her ad 2026-12-07'de internette arandı, en yakın adlar notta (Kalyra, Orvane Oil, Burgalo, Brewmoor, Valdoris Bank, Quenvex Systems, Elmora Grand, Vexlo Media, Solvane Energy, Marnova Lines, Kestrion Motors, Tavro Tur). Daha önce denenip gerçek bir şirketle çakıştığı için bırakılanlar: Quorix (Quorix Digital var), Dravek (Drako Motors'a çok yakın), Zenvault (ZenthVault var). Arama sonuçlarından birinde yapay zekâya hitap eden bir talimat vardı; yok sayıldı.
- Testler `tests/SheetTests.cs` (18 kontrol): haritalar, plan kuralları (6 reddetme durumu), markalar. `tools/dev/sheets.ps1`: liste, harita değiştirme, haritadan binaya girip dönme, süre ölçümü. `tools/dev/annex.ps1` listeye uyarlandı.
- Hız: ilk harita 12,8 ms/resim (eskisi gibi), boş "Yaşam" haritası 7,3 ms/resim.

## Faz 1 – Duygu baloncukları (emote) ve konuşma (M) (yapıldı: çekirdek ve ofis)

Araştırma: oyunlarda duygu simgeleri (yaşam simülasyonu ve çiftlik oyunlarının düşünce ve emote baloncukları), piksel simge boyutları, okunurluk ve sıklık; kültürler arası anlaşılırlık (jestler); seslendirmesiz bir "konuşmanın" ritmi (söz sırası, bekleme).

- **Emote kümesi** (yaklaşık 24, 12 x 12 piksel simgeler, kodla çizilir): mutlu, gülme, üzgün, ağlama, kızgın, şaşkın, şüphe, aşk, uykulu, aç, sıcak, üşüyen, hasta, sıkılmış, düşünüyor, fikir, müzik, selam, teşekkür, özür, endişeli, gururlu, utangaç, korkmuş. Balonun biçimi duyguya göre (konuşma, düşünce, bağırma).
- **Duygu durumu (`Mood`)**: tohumdan gelen kişilik eğilimi + olaylar (ıslak zeminde kayma, yağmur, öğle yemeği, kuyruk, gol, kedi, çay molası, geç kalma); zamanla söner. Saf mantık, test edilir.
- **Konuşma (`Talk`)**: yan yana duran iki kişi (çay, toplantı, bank, kuyruk, masa) sırayla balonla yanıtlaşır; ilk emote bir olaya ya da ruh haline bağlı, yanıt uyumludur (sevindi → tebrik, üzüldü → teselli). Hızı sınırlıdır (kalabalık gürültü olmasın), ayarlardan kapatılır ("Duyguları göster").
- **Ajanlar**: iki ajan çalışanı karşılaşınca konuşur; **bir ajanın kendi duygusu kendi durumundan** gelir (düşünüyor → düşünce balonu, kullanıcıyı bekliyor → "!" ile birlikte soru, iş bitti → gururlu). Hiçbir sohbet metni kullanılmaz.
- Çizim: ofis katında (`FloorNpc.Bubble` genişler), şehirde (`WorldArt.BubbleOver`), iç mekânlarda ve yeni haritalarda ortak balon çizicisi.

Kabul: aynı tohum aynı konuşmayı verir, hız sınırı çalışır, ayar kapatınca hiç balon çıkmaz, ağ isteği yok, ekran görüntüleri dört yerde (ofis, sokak, iç mekân, yeni harita).

**Yapılanlar (2026-12-07):** `src/Shared/Talk` (24 duygu, `Mood`, `Talk`, `Chatter`; saf mantık, `tests/TalkTests.cs`), `src/Shared/Gfx/EmoteArt.cs` (9 x 9 simgeler, konuşma, düşünce ve bağırma balonu, açılış ve kapanış animasyonu; `tools/dev/emotes.ps1` hepsini bir levhada çizer), ofis: `Crowd.Talk.cs` (her çalışanın ruh hali; kayma, kuyruk, yemek, namaz, uyuklama, iş başladı, iş bitti, kullanıcıyı bekliyor olayları; boştaki iki çalışan aynı katta yakınsa duyguyla yanıtlaşır; kendi zar atışı olduğu için çalışanların günü değişmedi), `FloorNpc.Emoting` (masadaki çalışanın yanında, ayaktakinin başının üstünde), ayar "Duyguları konuşma baloncuklarında göster" (`AppSettings.ShowEmotes`, `Emotes.Enabled`), `tools/dev/emoteshot.ps1` ofis resmi. Ajanın duygusu yalnız durumundan gelir. Sokak, iç mekân ve yeni haritalardaki bağlama **Faz 4**'te yapılır (orada sakinler var; çatı hazır: `IChatty`, `Chatter`, `EmoteArt.Draw`).

## Faz 2 – Apartmanlar: dış tasarımlar ve daire içleri (L) — Harita A başlar (yapıldı)

Araştırma: Türkiye'de ve dünyada apartman tipleri (çok katlı blok, rezidans, kule, eski sıra apartman), kat planları (1+1, 2+1, 3+1, dubleks, çatı katı), merdiven boşluğu, asansör, kapıcı dairesi, posta kutuları, otopark ve sığınak katı, cephede pencere ve balkon düzeni ile iç oda düzeni arasındaki ilişki; ev eşyası ve yerleşim ölçüleri.

- Üç dört apartman tasarımı; her biri bir `BuildingPlan`'dan çizilir (cephedeki her pencere ve balkon içeride bir odaya denk gelir).
- **Apartman içi**: giriş holü, posta kutuları, merdiven, asansör, kat sahanlıkları, kapıcı odası, otopark katı; kapılar dairelere açılır.
- **Daire içi**: salon, mutfak, yatak odaları, banyo, balkon; her daire tipi için döşeme (tek kişi, çift, aile, yaşlı, öğrenci); pencerelerden dışarısı o cephenin gördüğü manzaradır.
- Sakinlerin günü: uyanma, kahvaltı, çıkış, dönüş, akşam yemeği, televizyon, uyku (gece pencerede ışık).
- Dış ve iç uyum testi: cephedeki pencere sayısı ve yerleri ile odaların pencereleri birebir.
- **Karar (varsayılan evet):** aynı daire içleri ana şehirdeki mevcut daire ve ev binalarına da bağlanır; ajan evleri (Faz 5) bunun üstüne kurulur.

**Yapılanlar (2026-12-07):** `Apartments` (dört tasarım: sıvalı blok 5 kat, tuğla sıra apartman 4 kat, kule 9 kat, bahçeli rezidans 6 kat; hepsi `BuildingPlan.Block` ailesinden, farklı yükseklik, cephe, çatı: sivri çatı ve bacalar, cam lobi, çatı bahçesi). `WorldArt.AnnexPlan.cs`: bina plandan çizilir (planın pencereleri cephede, balkonlar, giriş kapısı ve sundurma); Evler haritasında (`LivingSheet`) dört blok, üstlerinde "içeri gir" balonu (`AnnexThing.Enter`, `WorldArt.AnnexEnterAt`). İç mekân: `HomeInterior.Flat(anahtar)` planın bir birimini (daire) alır, odaları alçak duvarlarla ayırır (planın kapılarında açıklık), uzak duvarlara planın pencerelerini koyar, odaya göre döşer (salon, mutfak, yatak odası, banyo, hol; aşağıdaki yeni `InteriorKind.Home`), `HomeInterior.Entrance(tasarım)` bina girişi (posta kutuları, merdiven, asansör, kapıcı, banklar, zemin kat dairelerine kapılar; merdiven ve asansör üst katlara götürür), `HomeLife` (sakinler: uyku, kahvaltı, çıkış ve dönüş, yemek, televizyon, banyo, yatağa gidiş; yaşlı evde kalır; oda ilk bakıldığında insanlar saatin gösterdiği yerde), `EntranceLife` (komşular). Ana şehirdeki daire blokları (bina türü 1) aynı girişlere açılır. Testler: `tests/HomeTests.cs` ("homes:"), resimler: `tools/dev/homes.ps1`. Not: daire iç duvarları "bebek evi" gibi alçak çizilir (üst duvarlar kesik); yakın duvarlardaki pencereler planda var ama resimde yalnız iki uzak duvar görünür.

## Faz 3 – Havuzlu güvenli siteler (L) — Harita A (yapıldı)

Araştırma: kapalı sitelerin yerleşimi (giriş kapısı ve güvenlik kulübesi, bariyer, iç yol, otopark, havuz alanı, çocuk parkı, spor alanı, yeşil alan), villa ve apartman karışımı, site ölçekleri, güvenlik turu, garaj ve çok katlı otopark çözümleri.

- Büyük bir site: çevre duvarı ve çit, kontrollü giriş (kulübe, bariyer, ziyaretçi şeridi), iç yollar, villalar ve apartman blokları, ortak **havuz** (şezlonglar, güneşlenen ve yüzen sakinler, duş, bekçi), çocuk parkı, spor sahası, kafe, çevre düzeni.
- **Garajlar**: her villanın kendi garajı (kapı açılır, araç girer çıkar), bloklarda yeraltı otoparkı (rampa), misafir park yeri; araçlar giriş kapısından geçer, güvenlik denetler.
- İkinci bir site tasarımı (daha küçük, bloklu) karşılaştırma için.
- Villa içi (Faz 2 daire parçaları üstüne), garaj içi (araçlar, atölye köşesi).
- Sakinler ve güvenlik görevlileri: devriye, kapı nöbeti, bahçıvan, havuz bakımcısı.

**Yapılanlar (2026-12-07):** üçüncü harita "Gated sites" (`SitesSheet`, 96 x 96 karo): üç site. A "Villa park" (iki villa, iki garaj, ortak havuz ve havuz evi, tenis sahası, çocuk parkı), B "Garden residence" (iki apartman bloğu, havuz, dört araçlık otopark garajı, saha, çocuk parkı), C "Townhouse court" (üç villa, üç araçlık garaj, havuz, çocuk parkı). Her sitenin duvarı, kapısı, bariyerli güvenlik kulübesi ve iç yolu var (`SiteRoute`). `SiteShow` (saf zaman fonksiyonu, 96 s'lik döngü): giriş ve çıkış yapan arabalar bariyerde durur, garaj kapıları açılır, havuzda yüzenler ve şezlongda güneşlenenler, tenis topu; `AnnexWalker` ile güvenlikçiler (kapı nöbeti), sakinler, bahçıvan, çocuklar, tenisçiler (`Away` artık saat aralığı alır). Villalar: `Apartments.Villas` (3 tasarım, tek katlı), `BuildingPlan.Villa()`, içi `HomeInterior.Flat` ile (ön kapı). Garaj içi: `GarageInterior`/`GarageLife` (`InteriorKind.Garage`; araçlar, tezgâh, raflar, kutular, çim biçme makinesi, bisiklet; sahibi gelir gider). Havuz evi ve bloklar mevcut giriş iç mekânlarına açılır. Testler: `tests/SiteTests.cs` ("sites:"), resimler: `tools/dev/sites.ps1`. Sınırlar: villalar tek katlı; garajdan eve iç kapı yok; arabalar harita kenarından belirir; harita büyük olduğu için 0.5 yakınlaştırma hepsini küçük resimde sığdırmaz.

## Faz 4 – Duygu ve konuşma yaşam alanlarında (yeniden kullanım, S) (yapıldı)

Faz 1'in çatısı (ofis dışındaki yerler de: sokak yürüyenleri, iç mekân kişileri, yeni haritalardaki kişiler) Faz 2 ve 3'teki sakinlere bağlanır (komşular, havuz başı sohbeti, kapı önü selamlaşması). Yalnız bağlama ve ince ayar; yeni sistem yoktur.

**Yapılanlar (2026-12-07):** `CrowdChat` (`src/Shared/Talk/CrowdChat.cs`, saf, durumsuz): yolu zamanın saf fonksiyonu olan kişiler (yeni haritaların yürüyenleri, sokağın yayaları) için konuşma. Yakın iki kişi 18 saniyelik bir dilimde %30 olasılıkla konuşur, sırayla 4-5 balon (ilki ruh halinden `Talk.Open`, sonrakiler `Talk.Answer`, sonuncusu `Talk.Goodbye`); tek başına olan da arada bir günün saatine göre bir duygu gösterir. Aynı iki kişi aynı saniyede hep aynı şeyi söyler. Odalar: `RoomPerson` artık `IChatty`; `InteriorLife.StepTalk` her odada bir `Chatter` çalıştırır (yerinde duran, yolda olmayan kişiler); **cami hiç konuşmaz** (`Chatty` = false, kullanıcının kuralı), spor salonunda yalnız izleyiciler konuşur (oyuncular ve hakem oyunla meşgul). Çizim: `WorldArt.Feelings.cs` (harita ve sokak balonları resmin üstüne, yakınlaştırmadan bağımsız aynı boyda; odalarda ad etiketi gibi oda resmine). Ayar kapalıyken hiçbiri bir şey göstermez. Testler: `tests/TalkTests.cs` ("talk:" 11 yeni kontrol), resimler: `tools/dev/talkshot.ps1`. Not: evlerde sakinler ve bina girişinde komşular aynı oda motoruyla, havuz başı ve kapı önü yürüyenleri `CrowdChat` ile konuşur; ayrı bir sistem yoktur.

## Faz 5 – Ajanların şehir hayatı: evler ve "asla kaybolmama" (L) (yapıldı)

Araştırma: mevcut `CityTrip`, `Crowd.Outings`, `CityStroller`, `CityRoute` kodunun sınırları (şimdi yalnız boşta olan çalışan kısa süre dışarı çıkar, hesap kapanınca çalışan kaybolur); simülasyonlarda sürekli kimlik ve konum bütünlüğü (bir kişi her an tam olarak bir yerdedir).

- **Ev**: her kayıtlı hesabın bir evi vardır (Faz 2'nin daire içleri; ana şehirdeki bir daire ya da ev). Atama hesap adından deterministik gelir, kullanıcı ayarlarında saklanır (`settings.json`), şehir düzenlense bile doğrulanır; gerekirse yeni ev atanır. Evin sahibi ofiste bir masadan çok bir "adres"e de sahip olur.
- **Konum durumu (`Whereabouts`)**: ofis (kat 0 ya da 1), sokak, bir yerin içi, ev. Her ajan **her an tam olarak bir yerdedir**; geçişler kapılardan ve yollardan olur, ışınlanma yok.
- Günlük düzen: meşgul hesap → ev ya da şehirden ofise yürür, masaya oturur; hesap kapanınca ya da boşta kalınca ofisten **çıkıp şehre karışır** (market, kütüphane, sahil, kafe, bank, park, durak), akşam eve döner, gece evde uyur; her biri kendi ritminde (tohumdan gelen alışkanlık).
- `Crowd.MaxOutings` sınırı kalkar; yerine toplam ajan sayısına göre ölçek; kalabalık şehirde hız bütçesi ölçülür.
- Şehirde ajanın görünüşü: hesabın kayıtlı karakteri, yoksa ofis renkleri (`Casting.Worker`); başının üstünde adı ve duygu baloncuğu.
- Eski kayıtlar bozulmaz: ev ataması yoksa ilk açılışta sessizce yapılır.

Kabul: yüzlerce simüle edilmiş saat boyunca her ajan her an bir yerdedir, hiç sıçrama yok, hesap açılıp kapanınca kimse kaybolmaz, evine döner; testler ve ekran görüntüleri.

**Yapılanlar (2026-12-07):** `Crowd.Residents.cs`: her kayıtlı hesabın bir evi (`HomeSpot`: ana şehirdeki bir apartman bloğundan bir daire; hesap adından deterministik, `settings.json` içinde `homes` altında saklanır, kayıtlı ev artık yoksa ya da şehir yenilendiyse sessizce yenisi atanır, `MoveHome` bir sonrakini verir) ve **her an tek bir yeri** (`Whereabouts`: ofiste hangi kat, sokakta, bir binanın içinde, evde; `Crowd.WhereIs`). Hesap kapanınca çalışan ofisin kapısından çıkar, sokaktan eve yürür (`Resident`, aynı `Npc` gövdesi `Npcs` dışında tutulur: `BecomeResident`, `Remove` içinden); sokakta ya da bir binadayken kapanırsa oradan eve döner. Evde saatine göre uyanır (6.3-8.3) ve yatar (22.2-23.6), akşam market, kütüphane, avm, spor salonu ve bankaya (açık saatlerinde) gider, 21.6'dan sonra eve döner; evdeyken kendi dairesinde misafirdir (`HomeLife.GuestPlaces`: kanepe, raf, yemek masası). Hesap açılınca (`AdoptResident`) bulunduğu yerden (evden, sokaktan ya da binadan) ofise yürür, kapıdan girer, masasına oturur. `Crowd.MaxOutings` artık hesap sayısına göre ölçeklenir (`Math.Max(MaxOutings, Npcs.Count / 3)`). Testler: `tests/ResidentTests.cs` ("residents:" 11 kontrol: ev ataması, 32 saatlik rastgele açılıp kapanma boyunca her hesap tam bir yerde, sokakta sıçrama yok, gece herkes evde, ev içinde misafir), resimler: `tools/dev/residents.ps1`. Sınırlar: uyuyan kişi evde yatakta gösterilmez (odada görünmez); ev seçimi için arayüz Faz 6'daki Takip menüsüne bırakıldı (`MoveHome` hazır).

## Faz 6 – Ajan takip kamerası (M) (yapıldı)

Araştırma: simülasyon oyunlarında "kişiyi takip et" kameraları (yumuşak takip, katman geçişleri, takibi bırakma), iç mekân geçişlerinde bağlam kaybı.

- Üst menüde **Takip** düğmesi: kayıtlı ajanların listesi, her birinin şu anki yeri ("evde", "ofiste: 1. kat", "şehirde: market"), tıklayınca seçilir.
- **Takip kamerası**: görünüm ajana yumuşakça kayar; ajan kapıdan girince kamera da o iç mekâna geçer (ya da ev ya da ofis katı), çıkınca şehre döner; yakınlaştırma korunur. Fare ile sürükleme ya da Esc takibi bırakır; takip sürerken şehirde ajanın başında belirgin bir işaret görünür.
- Ajan kartı: ne yaptığı (yalnız durum), nerede olduğu, duygusu; "Hesabı aç" düğmesi.
- Ayrıca "Evine git" ve "Ofise dön" kısayolları.

Kabul: takibi başlat → ajan ofisten çıkar, şehirde yürür, bir binaya girer, kamera da girer ve çıkar; ev gecesi; testler (kamera mantığı saf: hedef seçimi, geçişler), ekran görüntüleri.

**Yapılanlar (2026-12-07):** `FollowCam` (`src/Office/Model/FollowCam.cs`, saf): hedef seçimi (`Aim`: kişi, kişinin evi ya da ofis), geçiş planlayıcı (`Next`: bulunduğu görünümden hedefe tek tek kapılar: ofisin ön kapısı, asansör, binanın kapısı, haritadan çıkış; vardığında yerinde kalır) ve yumuşak kayma (`Smooth`). Pencere tarafı `FloorView.Follow.cs`: başlıkta **Takip** düğmesi (her görünümde; takipteyken "Takipte"), menüde her hesap ve nerede olduğu (`Whereabouts.Text`), "{0} hesabının evini göster", "Takibi bırak", "Ofise dön"; ajan kartında artık nerede olduğu ve **Takip** düğmesi var; şehirde kamera kişiye yumuşakça kayar (`WorldArt.FollowPoint`, yakınlaştırma korunur), kişi binaya girince kamera da girer (aynı hesap evine girince evine), çıkınca çıkar; kişinin başında altın bir ok (`WorldArt.FollowMark`: sokakta, odada ve ofiste). Haritayı sürüklemek, Esc, geri düğmesi ya da herhangi bir kapı/asansör tıklaması takibi bırakır (`UserNav`). Testler: `tests/FollowTests.cs` ("follow:": her görünümden her yere en çok 4 adımda varır ve kalır, kapılar sırayla, kayma tam oturur, altı saat boyunca bir hesabı izlerken kamera hiç takılmaz), resimler: `tools/dev/follow.ps1` (ajan marketine gider, kamera ofisten sokağa, binaya, çıkışta sokağa, eve ve ofise). Ev seçimi arayüzü (`Crowd.MoveHome`) menüye eklenmedi; ayar dosyası `homes` ile elle de değişir.

## Faz 7 – Kilise ve mezarlık (M) — Harita A (yapıldı)

Araştırma: kilise planları (nef, yan nef, sunak, kürsü, vaftizhane, çan kulesi), düzen ve ölçüler, ayinlerin zamanı ve sakin davranış; mezarlık düzeni (yollar, parseller, selvi, çeşme, mezar taşı biçimleri, cenaze törenlerinin akışı).

- **Karar (varsayılan; camideki kuralların aynısı):** süs soyut ve geometriktir (vitray geometrik desenli); kutsal kişi ve yazı resmedilmez; davranış sakindir, konuşma balonu, oyun ve şaka yok; doğruluk önemlidir. Mezar taşlarında gerçek isim ve yazı yoktur, yalnız biçim ve simge. Korku ögeleri (hayalet vb.) yoktur.
- **Kilise** (dış + iç): çan kulesi, ön kapı, nef ve yan neflerde sıralar, sunak, kürsü, org, mumluk, vaftizhane, vitray ışığı gün içinde döner; ayin saatinde cemaat (yaşlı, aile, çocuk), ayin dışında sessiz ziyaretçi ve bakıcı.
- **Mezarlık**: parsel ve yollar, selviler, çeşme, bakım binası, mezar taşı çeşitleri, ziyaretçiler çiçek bırakır, bahçıvan; ara sıra sade bir cenaze töreni (araç, yürüyüş, kısa duruş).

**Yapılanlar (2026-12-07):** Yeni harita `ChurchSheet` (id "church", 64 x 64, `Church.cs`): solda kilise bahçesi (taş kilise, canlı sallanan çanlı çan kulesi, yollar, sıralar, çiçek yatakları, selviler), sağda duvarlı ve demir parmaklıklı mezarlık (kapı, ana yol, çapraz yol, başta çeşmeli meydan, bakım binası, dört parselde sekiz mezar biçimi: yuvarlak, levha, dikilitaş, lahit, haç, çift, taze toprak, kerpiç kenar; yazı ve isim yok), güneybatıda anma bahçesi ve güneydoğuda otopark. Hareket saf zaman işlevidir (`ChurchShow`): çan (ayin saatlerinde), her 45 dakikada bir sade cenaze (cenaze arabası ve aile arabası gelir, altı yas tutan kapıdan mezara yürür, kısa durur, geri döner, araçlar gider), yoldaki arabalar. Yürüyenler (`MakeWalkers`): bakıcı, bahçıvan, ziyaretçiler, ayinden önce gelen cemaat. İç mekân `InteriorKind.Church` (`ChurchInterior`: 12 sıra, 48 koltuk, sunak, kürsü, org, mumluklar, vaftiz kabı, adak kutusu, sütunlar, avizeler; `ChurchLife`: 9, 12 ve 18'de ayin; ayakta, diz çökmüş, oturmuş evreler, rahip, org çalan, cemaat, sakin ziyaretçi ve bakıcı; konuşma balonu yok). Ressam: `WorldArt.Church.cs` (taş döşeme, kırmızı halı, sivri vitray pencereler geometrik desenli, gül pencere, gün içinde dönen renkli ışık lekeleri, org boruları çalarken parlar) ve `WorldArt.AnnexChurch.cs`. Haritada ve içeride duygu balonları kapalı (camideki gibi). Testler: `tests/ChurchTests.cs` ("church:" harita, insanlar, cenaze, oda, gün), resimler: `tools/dev/church.ps1`. Sınırlar: tek nef (yan nef yok), cenaze töreni uzaktan gösterilir (içeride tabut yok).

## Faz 8 – Müze (M) — Harita B (yapıldı)

Araştırma: müze yerleşimi (bilet ve vestiyer, ana hol, sergi salonları, gezi yönü, vitrinler, güvenlik, mağaza ve kafe), eser tanıtım ölçüleri, ışık ve cam; tur grupları ve rehberler.

- Dış tasarım (heybetli girişli bir müze) ve bir iç: karşılama, bilet, vestiyer, birkaç salon (tarih öncesi, heykel, resim, çağdaş), merkezde büyük bir sergi (iskelet ya da makine), vitrinler, bankı, rehber ve öğrenci grupları, güvenlik, mağaza ve kafe.
- **Eserler tamamen uydurma ve kodla çizilir** (gerçek eser kopyalanmaz); açıklama levhaları kısa ve uydurma.
- Işık: spotlar ve vitrin ışığı; gece kapalı, içeride yalnız bekçi.

**Yapılanlar (2026-12-07):** Yeni harita `CivicSheet` (id "civic", 96 x 96, `Civic.cs`, sekizinci sıradaki harita B): batı yarısında heybetli müze (podyum, iki katlı gövde, cam çatılı büyük salon, sekiz sütunlu alınlıklı giriş, bayraklar yerine geometrik bannerlar) kendi meydanında (iki çeşme, kafe masaları, bankılar, çiçek yatakları), doğu uçta heykel bahçesi (altı uydurma eser), güneyde gölet, iskele ve çeşmeli park; doğu yarı Faz 9'un hastane arsası (şimdilik çimen). Hareket saf zaman işlevi (`CivicShow`): 9.6–15.6 arası her 30 dakikada okul otobüsü gelir, öğretmen ve yedi öğrenci kapıya yürür, 7 dakika sonra geri döner, otobüs gider; yoldaki arabalar. İç mekân `InteriorKind.Museum` (`MuseumInterior`: bilet masası, vestiyer, mağaza, kafe, ortada ipli büyük iskelet, tarih öncesi vitrinleri ve mağara resimleri, resim panoları, heykel kaideleri, çağdaş salonda dönen dişli makine, bankılar; `MuseumLife`: bilet, vestiyer, gezi, dinlenme, kafe, mağaza ve çıkış; gezi grupları rehberle iskelet başında dinler, sonra ikinci salona geçer; bekçiler turlar, geceleri tek bekçi). Eserler ve levha yazıları uydurmadır. Ressamlar: `WorldArt.Museum.cs`, `WorldArt.MuseumThings.cs`, `WorldArt.AnnexCivic.cs`. Testler: `tests/MuseumTests.cs` ("museum:" harita, insanlar, otobüs ve gezi, oda, gün), resimler: `tools/dev/museum.ps1`. Sınırlar: tek iç salon düzeni, açıklama levhaları yok (yalnız bannerlar), tur grubu dışında rehber konuşması yok.

## Faz 9 – Şehir hastanesi (XL: iki alt faz) — Harita B (yapıldı)

Araştırma: şehir hastanesi örnekleri (çok kanatlı kompleks, acil girişi, poliklinik, yataklı servis, ameliyathane, yoğun bakım, radyoloji, eczane, otopark, ambulans yolu, helikopter pisti), hasta akışı, personel tipleri ve kıyafetleri; iç mekânda koridor ve oda düzeni.

- **9a – Dış**: büyük kompleks (ana bina, kanatlar, acil girişi, ambulans bölümü, helikopter pisti, kapalı otopark, bahçe); ambulanslar, kapıda bekleyenler.
- **9b – İç** (çok katlı, AVM gibi): kayıt ve bekleme, poliklinik koridoru ve muayene odaları, acil servis, yataklı servis odaları, ameliyathane, yoğun bakım, radyoloji, eczane, kafeterya, kat asansörleri; doktor, hemşire, hasta, ziyaretçi, hademe; rutinler (vizit, ilaç, sedye taşıma, ambulans geldi).
- Dış ve iç **bina planından** (Faz 0) okunur.

**Yapılanlar (2026-12-07):** Harita B'nin ("civic", şimdi "Kent hizmetleri") doğu yarısında şehir hastanesi. Dış (9a): `HospitalPlan` (32 x 20 fayans, üç kat, her katta koridor ile kuzey ve güney sıra odalar, `BuildingPlan`) ana binayı çizer (planın pencereleri +j ve +i yüzlerinde, mavi kuşaklar, çatı, ön girişin saçağı ve HASTANE levhası, ACİL kapısı ve levhası), arkasında iki kanat cam bağlantılarla, acil için cam çatılı saçak (altındaki ambulans görünür kalır), helikopter pisti (halka ve H çizgileri), kapalı otopark, yüzey otoparkı (park etmiş arabalar), çeşmeli bahçe. Hareket saf zaman işlevi (`HospitalShow`, çevrim 600 sn): her dört turdan üçünde ambulans yoldan gelir, acil kapısında durur, ekip (iki sağlıkçı ve hasta) kapıya yürür, ambulans ikinci şeritten çıkar (mavi lambalar durunca söner); taksi (bir tur getirir, bir tur alır, yolcu ön kapıya yürür), her 30 dakikada kurtarma helikopteri iner, rotor durur, kalkar (mavi-beyaz, kırmızı kuyruk); bahçede doktor, hemşire, hasta ve ziyaretçiler. İç (9b): `InteriorKind.Hospital`, üç kat ayrı `HospitalInterior.Make(kat)` (AVM gibi kat düğmeleri ZK/1/2; asansör ve merdiven öbür kata götürür): zemin (bekleme, kayıt, eczane, kafeterya, radyoloji ve tarayıcı, acil servis yatakları), 1. kat (dört muayene odası, ameliyathane, yoğun bakım, laboratuvar, doktor odası), 2. kat (beş koğuş, hemşire istasyonu). `HospitalBuilding` üç katı birlikte yaşatır (`HospitalFloor`): hasta kayıt, bekleme, muayene ya da tarama, eczane, kafeterya; ziyaretçiler koğuşa; doktor, hemşire, cerrah, hademe, memur, eczacı, kafeci, teknisyen nöbet saatlerinde (poliklinik 8.3–16.5, gündüz 7–20, geceleri yalnız servis ve yoğun bakım); ambulansla gelen hasta acil yatağına yatar, sağlıkçılar çıkar; personel katlar arası asansörle gider. Yeni insan türleri `Casting`: doktor, hemşire, cerrah, sağlıkçı, hasta, hademe. Ressamlar: `WorldArt.AnnexHospital.cs`, `WorldArt.Hospital.cs`, `WorldArt.HospitalThings.cs`. Testler: `tests/HospitalTests.cs` ("hospital:" plan, harita, hareket, katlar, gün), resimler: `tools/dev/hospital.ps1`. Sınırlar: ambulansla gelen hasta da ön kapıdan girer (ayrı acil iç kapısı yok), sedye taşıma çizilmedi (hasta yürüyerek götürülür), ambulansın dönüşü şerit değiştirme (U dönüşü değil), arabanın dört yönü var, ameliyat ekibi sabit düzende.

## Faz 10 – Okul içi (M) — Harita B (yapıldı)

Araştırma: okul iç düzeni (giriş, idare, koridor, sınıflar, fen laboratuvarı, kütüphane, öğretmenler odası, kantin, bahçe), zil çizelgesi, ders ve teneffüs.

- Şehirdeki mevcut okul (bina türü 20) **içine girilebilir** olur (**varsayılan karar:** okul zaten şehirde olduğu için içi doğrudan ona bağlanır); haritada ayrıca gösterilmez.
- İç: koridor ve dolaplar, sınıflar (sıralar, tahta, öğretmen, ders ve etkinlik çeşitleri), laboratuvar, kütüphane, öğretmenler odası, müdür odası, revir; zil çizelgesi (ders, teneffüs, öğle), teneffüste koridor ve bahçe dolar, hafta sonu ve gece boş.

**Yapılanlar (2026-12-07):** Şehirdeki okul (bina türü 20, kampüs) `CityPlaces.InsideOf` ile `InteriorKind.School`a bağlandı: çatısında "Okul" balonu çıkar, tıklanınca içeri girilir; çıkınca şehirde aynı yere dönülür. İç `SchoolInterior.Make()` (36 x 22 fayans, tek kat): bütün binayı boydan boya geçen koridor (dolaplar, bankılar, çeşme, saat), kuzeyde üç sınıf (her birinde dış duvarda yeşil tahta, 18 kişilik 9 ikili sıra, öğretmen masası, dolaplar) ve fen laboratuvarı (iki sıra tezgâh ve 12 tabure, demonstrasyon tezgâhı, element tablosu), güneyde öğretmenler odası (uzun masa, kahve köşesi), revir (yatak, baskül, ilaç dolabı), ortada açık giriş holü (sekreter tezgâhı, kupa dolabı, bekleyenler için bank, ön kapı), müdür odası ve iki okuma masalı (12 yer) kütüphane. `SchoolLife`: zil çizelgesi (`LessonFrom/To`: beş ders 8.30–13.15, 10 ve 15 dakikalık teneffüsler, 45 dakikalık öğle arası); 7.40'ta öğretmenler, 8.00–8.30 arası öğrenciler gelir; her sınıf (10 öğrenci) her derste bir yere gider (sınıf, lab, kütüphane ya da bahçe/beden eğitimi: aynı anda labda ve kütüphanede bir sınıf); derste öğretmen tahtada yer değiştirir, ara sıra bir öğrenci tahtaya kalkar; teneffüste öğrenciler koridorda (dolap, bank, çeşme) ya da bahçede (kapıdan çıkar, zilden önce döner; öğlen çoğu bahçede); biri rahatsızlanıp revire gider, veli sekretere (bazen müdüre) gelir; müdür ve bekçi turlar atar, kütüphaneci raf düzeltir; 13.15'ten sonra öğrenciler gider, öğretmenler 14.30'a kadar odada, temizlikçi koridoru siler; hafta sonu, Temmuz–Ağustos ve geceleri bina boştur (`SchoolLife.ShutOn`, pencere takvimden `Closed` verir). Saat atlarsa (oda uzun süre bakılmamışsa) gün yeni saate göre kurulur. Ressamlar: `WorldArt.School.cs`, `WorldArt.SchoolThings.cs` (lab brülörlerinin alevi yalnız sınıf labdayken yanar). Testler: `tests/SchoolTests.cs` ("school:" plan, zil, gün, ilk bakış, saat atlaması), resimler: `tools/dev/school.ps1`. Sınırlar: ayrı kantin ve bahçe iç mekânı yok (bahçe = binanın dışı, öğrenciler kapıdan çıkıp girer; öğle yemeği koridorda), beden eğitimi bahçede yapılır (spor salonuna gitmez), ders içeriği yazılı değil (tahtada çizgiler), tatil günleri yalnız hafta sonu ve Temmuz–Ağustos.

## Faz 11 – Berber ve oto galeri (M) — Harita C başlar (yapıldı)

Araştırma: berber dükkânı düzeni ve gelenekleri (koltuk, ayna, lavabo, tabure, bekleme, çay, ustanın tıraşı, ensede sıcak havlu, dönen direk), oto galeri düzeni (cam cephe, döner platform, ofis, servis köşesi, fiyat panoları, satış görüşmesi).

- **Berber**: dış cephe (dönen direk animasyonu), iç: iki üç koltuk, aynalar, tarak ve makas rafı, lavabo, bekleme köşesi, çay; saç kesme, tıraş ve havlu animasyonları (yeni pozlar: makas, ustura, havlu), müşteri akışı.
- **Oto galeri**: geniş cam cephe, içeride döner platformda araç, sıralı araçlar, satış temsilcisi ve müşteri görüşmesi, ofis, dışarıda park alanı ve pano; araçlar şehrin araç çizimlerinin iç ölçeği, **uydurma markalar**.

**Yapılanlar (2026-12-07):** Harita C'nin ("commerce", "Ticaret ve yemek", 96 x 96, yollar 47..48'de) ilk köşesi: alışveriş sokağı. Araştırma: berber planları için [Nebraska Berber Kurulu kroki formu](https://barbers.nebraska.gov/pdfs/Barber_Shop_Floor_Plan.pdf) ve satıcı yazıları (koltuklar arası yaklaşık 2 m, koltuk başına 1,5 bekleme yeri, lavabo arkada, bekleme önde), galeri için bayi tasarımı yazıları ([CBT News](https://www.cbtnews.com/5-trends-dealership-facility-design/), [Auto Raptor](https://www.autoraptor.com/auto-showroom-design-ideas-sell-cars/): vitrin, satış masası, servis ve bekleme salonunun birbirini görmesi, döner platform tek parça vitrin olarak). Markalar uydurma, adları aranıp `Brand.Seen`e yazıldı: Valtessa (berber, bordo) ve Dorvane Auto (arabalar, mavi). Dış: berber (tuğla dükkân, çizgili tente, VALTESSA BARBER tabelası, dönen berber direği: dükkân açıkken 6 sn'lik çevrim, kapalıyken durur, geceleri pencere ışığı), oto galeri (geniş cam cephe ve saçak, içeride döner platformda araba, önünde asfalt avlu ve 6 sergi arabası, direk tabela), bankolar, ağaçlar, çiçeklikler, yol arabaları, yayalar. Plaka çeyrek turlar halinde 3,5 sn'de döner (`CommerceShow.Turn`, saf zaman işlevi). Yeni insan türleri `Casting`: berber, tamirci, satış danışmanı, aşçı, garson (son ikisi Faz 12 için); yeni pozlar: makas (`Scissors`), ustura (`Razor`), havlu (`Towel`). İç berber (`InteriorKind.Barber`, 18 x 15): üç koltuk (aynalı tezgâh, makas ve tarak rafı, fiyat tahtası), yıkama lavabosu, bekleme köşesi (kanepe, sehpa, dergi), çay ocağı, havlu buharlayıcı, sahibin masası ve kasa. `BarberLife`: 9–20 arası açık, müşteri sıra bekler, çırak yıkar ve çay getirir, usta saç keser (makas), sıcak havlu ve ustura ile tıraş (havlu, ustura, son havlu), ödeme; üçüncü koltuk 11–18.30 arası. İç galeri (`InteriorKind.Gallery`, 28 x 18): dört araba duvar boyunca, ortada döner platform, fiyat panoları, satış ofisi, karşılama, bekleme köşesi, kahve köşesi, servis köşesi (lift üstünde araba, alet arabası). `GalleryLife`: müşteri arabaları gezer, broşür okur, satışçı yanına gelip konuşur, ofiste anlaşma, kahve; karşılama masası, tamirci servis köşesinde. Ressamlar: `WorldArt.AnnexCommerce.cs`, `WorldArt.Barber.cs`, `WorldArt.BarberThings.cs`, `WorldArt.Gallery.cs`, `WorldArt.GalleryThings.cs`. Testler: `tests/CommerceTests.cs` ("commerce:" harita, yürüyenler, direk ve plaka, planlar, berber günü, galeri günü), resimler: `tools/dev/commerce.ps1`. Harita C'nin öbür köşeleri `CommerceSheet.MoreQuarters/MoreWalkers` ve `CommerceMoreItems/CommerceLifeItems` kancalarıyla sonraki fazlara bırakıldı. Sınırlar: müşteriye pelerin giydirilmedi, test sürüşü gösterilmiyor, plaka çeyrek adımla döner (akıcı dönüş yok), berber kapısı yalnız balonla içeri götürür, galeri camı gerçek şeffaf değil (çerçeve ve üstüne cam boyası), arabalar şehir arabalarıyla aynı modelden.

## Faz 12 – Restoranlar: lüks ve sokak (L) — Harita C (yapıldı)

Araştırma: farklı mutfakların düzeni (Türk lokantası ve kebapçı, pide ve lahmacun, balık, pizzeria, uzak doğu (suşi ve noodle), meksika, hamburger, pastane ve kahve), lüks restoranın (şef mutfağı, garsonlar, sommelier, müzik) ve sokak lezzetlerinin (tezgâh, döner, simit, kokoreç, balık ekmek) düzeni; yemek ve tabak ölçüleri.

- **Lüks restoranlar** (iki üç farklı konsept): giriş ve karşılama, masalar, bar, açık mutfak ya da cam mutfak, garsonlar, şef, müşteriler, mum ışığı, canlı müzik; her konseptin kendi mutfağı, tabakları ve dekoru.
- **Sokak restoranları** (dört beş tezgâh ve küçük lokanta): açık tezgâh, ocak ve ızgara, sandalye ve masalar, tabela ve menü panosu; yemek yapma animasyonları.
- Yemek ve tabaklar küçük sprite'lar (kodla); aşçı ve garson kıyafetleri (Casting'e yeni türler).
- Çalışan akışı: sipariş → mutfak → servis → yeme → hesap.

**Yapılanlar (2026-12-07):** Harita C'nin kuzeydoğu köşesi: yemek sokağı. Araştırma: lüks ve sıradan lokantaların planı için genel yerleşim ilkeleri (açık mutfak ve servis tezgâhı arkada, masalar ortada, bar yanda, karşılama kürsüsü kapıda; suşi tezgâhında şefin müşteriye bakması; lokantada vitrin tezgâhı ve kasa kapıda) ve sokak lezzetleri (döner dikey şiş, simit tezgâhı, balık ekmek, kokoreç ızgarası, mısır ve kestane arabası). Markalar uydurma, adları aranıp `Brand.Seen`e yazıldı: Aurelle, Hanabe (benzer adlar: bir Fransız han, Hanabi/Hanano) ve Sofra (sıradan sözcük, zincir yok). Dış: üç restoran (`AnnexKind.Restaurant`, `Enter` "restaurant:0/1/2"): Aurelle (koyu cephe, altın şerit, kapıda siyah saçak ve topiary saksılar), Hanabe (tahta çıtalı cephe, derin kiremit saçak, kapıda perde ve üç kırmızı fener), Sofra (beyaz badanalı lokanta, kırmızı beyaz çizgili tente, tebeşir tahta); önlerinde beş sokak tezgâhı (`AnnexKind.Stall`: döner, simit, balık ekmek, kokoreç, mısır; tezgâhın arkası ve önü iki ayrı sprite, aradan satıcı çizilir; dönerin şişi dönen bantlarla, ızgaralar duman, mısır buhar çıkarır; 9.30–22 arası açık) ve Sofra'nın şemsiyeli iki masa takımı (`TableSet`), kuyruktaki müşteriler, gezen yayalar, lokanta garsonu, kapıcı. İç (`InteriorKind.Restaurant`, `Interior.Variant` = restoran): `RestaurantInterior.Make(0)` Aurelle (26 x 19: açık mutfak ve servis tezgâhı, sekiz masa, beş taburelik bar, kuyruklu piyano, karşılama), `Make(1)` Hanabe (22 x 16: camlı suşi tezgâhı, arkasında üç şef, altı tabure, beş masa), `Make(2)` Sofra (22 x 14: mangal, vitrinli servis tezgâhı, sekiz masa, kasa). Her masanın dört yeri (`t<k>`) ve garsonun köşe yeri (`svc<k>`) var. `RestaurantLife`: grup (1–4 kişi) gelir, masaya oturur, menüyü okur, garson siparişi alır, mutfağa bilet gider, aşçı tavayı karıştırır (yeni poz `Stir`), garson servis tezgâhından tabakları alıp masaya getirir, grup yer, hesap ister, öder, çıkar; masa tabak ve mum ile (`Course`) gösterilir; yalnız gelenler bara oturur ve içki alır; akşamları Aurelle'de piyanist; öğleden önce ve geceleri boş. Yeni pozlar `Stir` (kaşık ve tava). Ressamlar: `WorldArt.AnnexFood.cs`, `WorldArt.Restaurant.cs`, `WorldArt.RestaurantThings.cs`. Testler: `tests/FoodTests.cs` ("food:" harita, planlar, her restoranda bir gün), resimler: `tools/dev/food.ps1`. Not: Faz 11'in Türkçe metinleri bu fazda eklendi (önceki commit'te eksikti). Sınırlar: ağır tabak ve tepsi yok (garson tepsi taşır), mutfak sesi ve canlı müzik yok (piyanist çalar ama poz değişmez), kaldırımdaki tezgâh müşterileri yürüyerek sipariş vermez (kuyrukta durur), yemek ve tabaklar küçük noktalarla, masa takımı şemsiyesi büyük bir disk, içeride masa başında konuşma baloncukları genel emote motoruna bağlı.

## Faz 13 – Drive-thru restoranı (M) — Harita C (yapıldı)

Araştırma: drive-thru yerleşimi (sipariş panosu ve hoparlör, ödeme ve teslim penceresi, kuyruk uzunluğu, çift şerit), mutfak akışı.

- Küçük bir bina, çift şeritli sıra, menü panosu, pencereler, çıkış; mutfak içi (kızartma, ızgara, paketleme); arabalar sırayla gelir, sipariş verir, ödeme ve teslim penceresinden geçer; uydurma marka.

**Yapılanlar (2026-12-07):** Harita C'nin güneybatı köşesi: Burgalo (uydurma, `Brands`te aranmış) arabaya servis restoranı. Araştırma: drive-thru yerleşimi için tasarım ve işletme yazıları ([Toast](https://pos.toasttab.com/blog/on-the-line/drive-through-restaurants), [WebstaurantStore](https://www.webstaurantstore.com/blog/3264/how-to-optimize-your-drivethru-service.html), [QSR Magazine](https://www.qsrmagazine.com/ordering/how-do-drive-thru): sipariş noktasında kuyruk yeri, darboğaz sipariş panosu olduğu için iki pano, ayrı ödeme ve teslim penceresi, aralarında bir araba boyu) ve mutfak akışı ([FESMag](https://fesmag.com/topics/trends/17798-functional-by-design-expediting-stations), [Supy](https://supy.io/blog/designing-an-efficient-qsr-kitchen-stations-flow-and-throughput): her çalışana bir istasyon, kızartma ve ızgara arkada, hazırlık tezgâhı ve paketleme tek yönde pencereye); bu sayılar sektör kuralı olarak yazılmış, resmi ölçü değil. Dış: kırmızı beyaz tenteli küçük bina (çatıda BURGALO tabelası, havalandırma, baca), yan cephede ödeme (sarı lamba) ve teslim (yeşil lamba) pencereleri, üstlerinde camlı saçak, iki menü panosu (sipariş sürerken hoparlör lambası yeşil yanıp söner), yüksek yol tabelası (ARABAYA SERVİS), asfaltta şerit, ok ve durma çizgileri, otopark, iki masa. Arabalar (`DriveShow`, saf zaman işlevi): 11 sn'de bir gelir (öğün dışında bazıları gelmez), sırayla iki sipariş şeridinden birine girer, bekleme → pano (iki periyot) → birleşme → ödeme → teslim → arka yoldan çıkış, yola katılmadan önce durur; herkes periyot başında birlikte ilerler, çarpışma ve zıplama yok (test). 7.00–23.54 arası. İç (`InteriorKind.DriveThru`, `DriveInterior`, 18 x 14): üç fritöz, ızgara, buzdolabı, içecek makinesi, ısıtıcı lambalı hazırlık tezgâhı, sağda iki servis penceresi, iki kasalı sipariş tezgâhı, dört küçük masa, tepsili çöp kutusu. `DriveLife`: sipariş varken aşçılar çalışır, paketçi tepsiyi tezgâha taşır, pencere görevlileri sokaktaki arabayla aynı saatten (`DriveShow.AtWindow`) uzanır, teslimde paket tutar; içeri giren müşteri sipariş verir, bekler, masada yer ya da paketle gider. Ressamlar: `WorldArt.AnnexDrive.cs`, `WorldArt.Drive.cs`. Testler: `tests/DriveTests.cs` ("drive:"), resimler: `tools/dev/drive.ps1`. Sınırlar: arabaların dört yönü var (köşede bir anda döner, birleşirken yana kayar), sürücüyle personel arasında el teslimi gösterilmiyor, escape şeridi yok, iç mekândaki pencerelerden araba görünmüyor, paket çantası müze hediye çantasıyla aynı çizim.

## Faz 14 – Benzin istasyonları ve mega binalar (L: iki alt faz) — Harita C (yapıldı)

**14a – Benzin istasyonları** — Araştırma: istasyon çeşitleri, pompa adaları, tavan (kanopi), tanklar, mağaza, yıkama, elektrikli şarj.
- **Küçük**: iki pompa, küçük mağaza. **Orta/Büyük**: 6–8 pompa, büyük mağaza (market kısmı, kafe, tuvalet), kanopi, yıkama, tırlar için ayrı şerit. Araçlar sıra olur, yakıt alır, mağazaya girer; mağaza içi (iç mekân); uydurma marka.

**14a yapıldı (2026-12-07):** Büyük istasyon Kalyra (güneydoğu köşesi) ve küçük istasyon Orvane Oil (güneybatı uç); ikisi de uydurma ve `Brands`te aranmış. Araştırma: istasyon yönetmelik ve tasarım yazıları ([Ottawa benzin istasyonu tasarım rehberi](https://ottawa.ca/en/urban-design-guidelines-gas-stations/design-guidelines): yıkama ve mağaza için ayrı bekleme şeritleri; [AZ Big Media](https://azbigmedia.com/business/what-developers-need-to-plan-before-building-a-modern-gas-station/): kanopi ve pompa aralığının küçük arabadan tıra kadar dönüşe uyması); şerit genişliği ve yeraltı tankı ölçüsü bulunamadı, kullanılmadı (tank çizilmedi). Büyük: altı pompa yeri (üç ada), camlı saçak (KALYRA yazılı), tır için sarı dizel adası, fırçaları dönen ve su sıçratan oto yıkama tüneli, üç şarj direği (ikisinde araba), fiyat totemi, geniş mağaza (MARKET). Küçük: bir ada iki pompa, saçak, büfe, totem. Arabalar (`FuelShow`, saf zaman işlevi): sabit aralıkla doğu (büyük) ya da batı (küçük) kenarından gelir, şeritleri sırayla alır, pompada durur ya da yıkamada yavaşça ilerler, çıkış yolunda aynı aralıkla döner; sürücü pompada durur, dükkâna yürür (giriş yolunu yalnız arabaların arasında geçer), öder, geri döner; gece daha az araba. İç (`InteriorKind.FuelShop`, `FuelInterior`: 0 büfe 14 x 10, 1 büyük mağaza 24 x 15): raflar, cam kapaklı dolaplar, kasalar, sıcak yemek dolabı, kafe tezgâhı ve masalar, tuvalet kapısı; `FuelLife`: alışveriş, ödeme, kahve, tuvalet, raf dolduran görevli, 24 saat açık. Ressamlar: `WorldArt.AnnexFuel.cs`, `WorldArt.Fuel.cs`. Testler: `tests/FuelTests.cs` ("fuel:"), resimler: `tools/dev/fuel.ps1`. Sınırlar: yakıt tankı ve tanker dolumu yok, tabancayı arabaya takma gösterilmiyor (sürücü pompanın yanında durur), sürücü dükkâna girince içerideki canlandırmada ayrıca görünmez, yıkama tünelinin duvarları iskelet halinde.

**14b – Kurumsal mega binalar** — Araştırma: gökdelen tipleri (cam perde, kademeli, bükülmüş, çift kule ve gökyüzü köprüsü, ince iğne, otel ve ofis karışımı), taç aydınlatması, yüksek yapı yerleşimi; çok yüksek sprite'ların üretimi.
- **Uydurma markalarla** altı yedi çok uzun (çok yüksek) bina; her biri farklı tür (teknoloji kampüsü, banka kulesi, otel, medya, enerji, holding); cephede marka yazısı (`ShearText`), gece ışığı ve tepe aydınlatması, lobi girişleri; yüksek binalar yatay "kat dilimi" olarak parça parça sprite'lanır (bellek ve hız bütçesi).

**14b yapıldı (2026-12-07):** Harita C'nin kuzey şeridine yedi farklı türde sekiz çok yüksek bina: bükülen kule (Quenvex Systems), kademeli geri çekilen banka kulesi ve altın taç (Valdoris Bank), balkonlu otel (Elmora Grand), cephesinde hareketli ekranlı ve antenli iğne kule (Vexlo Media), gökyüzü köprülü ikiz kuleler (Solvane Energy), yukarı doğru incelen koyu holding kulesi (Ardovex Holding; ad web'de arandı, bu adda şirket bulunmadı, en yakın adlar Ardova, Ardix, Ardivo) ve yelken biçimli denizcilik kulesi (Marnova Lines). Her kulenin yüksek camlı lobisi, kanopili girişi, marka adı ve işareti, akşam yanan pencereleri, tepe aydınlatması ve yanıp sönen uyarı ışıkları var; önlerinde meydanlar, havuzlar, yürüyen çalışanlar. Kat planları `TowerSpec`'te (mantık), çizim kat kat tek resme yapılır; ayrı "kat dilimi" sprite'ı gerekmedi: sekiz resim birlikte 8 MB'ın altında, ilk kare 70 ms dolayında. Araştırma notu: cam perde cephe, geri çekilme (1916 New York imar kuralı), bükülen kule (rüzgâr girdabını bozar), ikiz kule ve gökyüzü köprüsü; taç aydınlatması için kaynaklarda ayrıntı bulunmadı, tasarım kendi kararımız. Kaynaklar (arama özetleri): [Dezeen, supertall](https://www.dezeen.com/2022/06/14/supertall-skyscrapers-stefan-al/), [Dezeen, tasarım eğilimleri](https://www.dezeen.com/2021/09/09/911-anniversary-skyscraper-design-trends/), [Architect, twisting tower](https://www.architectmagazine.com/?p=339295), [Britannica](https://britannica.com/topic/skyscraper). Sınırlar: kulelerin içine girilmiyor; harita tümüyle uzaklaştırıldığında kule tepeleri için yukarı kaydırmak gerekir.

## Faz 15 – Tren garı (XL) — Harita D başlar (yapıldı)

Araştırma: gerçek gar düzeni (giriş holü, bilet gişeleri ve makineleri, bilgi panoları, turnikeler, bekleme, kafe ve bakkal, tuvalet, güvenlik), yeraltı perron katları, yürüyen merdiven, asansör, merdiven ve engelli erişimi ölçüleri, perron emniyet çizgisi, tabelalar, anonslar, tren geliş gidiş çizelgesi.

- **Dış**: yalnız binanın dış tasarımı; **dışarıda ray yok** (hatlar şehrin altından geçer, çizilmez).
- **İç — iki aşama** (AVM kat sistemi gibi, giriş katı ve alt kat):
  - **Giriş katı**: kapının devamı olan hol, gişeler ve makineler, bilgi panoları, turnikeler. Turnikelerden biraz sonra yer altına inen merdiven.
  - **İniş düzeni 2 – 1 – 2**: sağda iki, solda iki **yürüyen merdiven**, ortada geniş düz **merdiven**; iniş yanlarında **3 – 3 asansör** (üç sağda, üç solda).
  - **Alt kat (perron)**: tren hatları, perron numaraları, sarı emniyet çizgisi, bankı, panolar; trenler çizelgeye göre gelir ve gider (saf zaman fonksiyonu, havalimanındaki gibi), kapılar açılır, yolcu iner biner; görevliler ve anonslar (yazılı pano).
- Yolcular: bilet alan, turnikeden geçen, yürüyen merdivende duran, asansör bekleyen, valizli, öğrenci, görevli; kuyruklar.

**Yapılanlar (2026-12-07):** Yeni harita "Ulaşım" (`TransportSheet`, 64 x 64). Dışta büyük gar binası: kaburgalı camlı tonoz, alınlığında dev kemerli pencere, kemerli pencereli iki kanat, iki köşe kulesi, demir direkli cam saçak, gerçek saati gösteren saat kulesi, taksi durağı (taksiler sırayla ilerler, öndeki yolcu alıp gider), kapılardan girip çıkan yolcular, yanında park. **Dışarıda ray yok.** İç (`InteriorKind.Station`, iki kat): giriş katında güvenlik kapısı ve bagaj cihazı, bilet gişeleri ve makineleri, danışma, bekleme bankları, kafe, gazete büfesi, tuvalet, gidiş panosu, turnikeler; ardından yer altına iniş: ortada geniş merdiven, iki yanda ikişer yürüyen merdiven (2 – 1 – 2), köşelerde üçer asansör (3 – 3). Alt katta ada peron ve iki hat, sarı bekleme çizgisi, peron ekranları, bankı, otomatlar, yardım noktası, cam asansör kuyuları. Trenler (`StationShow`, saf zaman işlevi, 5.00–00.30): dört vagonlu, gelir, durur, kapılar açılır, gider; panodaki saatler aynı çizelgeden. Yakın hattaki tren peron görünsün diye üstü açık (kesit) çizilir. Yaşam (`StationBuilding`): yolcu bilet alır, kahve içer ya da bekler, turnikeden geçer, yürüyen merdivende durarak, merdivenden yürüyerek ya da asansörle iner, kendi hattında bekler ve biner; inenler aynı yollardan çıkar. Sabah ve akşam kalabalık, gece yalnız görevli.

Araştırma: [LTA Singapur istasyon mimari ölçütleri](https://www.lta.gov.sg/content/dam/ltagov/industry_innovations/industry_matters/development_construction_resources/architectural_standards/pdf/ADC%20Section%202_Architectural%20Design%20Requirements.pdf) (düşey dolaşım, turnike yerleşimi), [TfL peron standardı S1131](https://foi.tfl.gov.uk/FOI-2043-1617/S1131%20R.pdf) (peron kenarında boş şerit), [AccessAble](https://www.accessable.co.uk/tottenham-court-road-underground-station/access-guides/tottenham-court-road-underground-station-alighting-and-transferring-from-the-northern-line) (turnike genişlikleri: biri geniş), [İngiltere erişilebilir istasyon ölçütleri](https://assets.publishing.service.gov.uk/media/5f622d658fa8f51068e0be5d/design-standards-accessible-stations.pdf). Gidiş panosu düzeni, merdiven yerleşim kuralı ve Türkiye YHT turnike/sarı çizgi kuralları bulunamadı; o kısımlar kendi kararımız. Sınırlar: sesli anons yok (yalnız yazılı pano), tuvaletin içi yok, öğrenci için ayrı kıyafet yok, trene binenler vagon içinde görünmez. Testler: `tests/StationTests.cs` ("station:"), resimler: `tools/dev/station.ps1`.

## Faz 16 – Otogar (L) — Harita D (yapıldı)

Araştırma: Türkiye otogarlarının düzeni (perrons, firma gişeleri, bekleme, bagaj, mescit, büfe, yolcu servisleri, taksi durağı, ring seferi), otobüs çeşitleri, park ve manevra.

- Havalimanı kadar büyük bir kompleks: **uydurma otobüs firmaları**, peron şeridi (bay'lar), gişeler, bekleme salonu, bagaj bölümü, mescit, büfeler, tuvalet, danışma, taksi ve servis durağı, yolcu inen biner; otobüsler çizelgeye göre gelir ve peronda durur, bagaj yüklenir, kalkar (saf zaman fonksiyonu, çarpışma yok).
- İç (iç mekân): bekleme salonu ve gişeler; yolcular, görevliler.

**Yapılanlar (2026-12-07):** Otogar, "Ulaşım" haritasının güney yarısında, gar ile aynı haritada. Dışta uzun terminal binası (dört uydurma firmanın adı peron yüzünde: Tavro Tur, Yelvora, Menzora, Karvelin), numaralı on peronlu kapalı saçak, otobüslerin döndüğü asfalt alan; yolun karşısında yıkama kapılı otobüs garajı, dinlenen otobüsler, şehir içi servis minibüsleri ve taksiler. **Otobüsler saf zaman işlevi** (`CoachShow`, 36 saniyede bir peron değişir): duran otobüs geri geri çıkar ve doğuya gider, sonra yenisi batıdan gelip dönerek burnuyla perona girer; alanda aynı anda yalnız bir otobüs hareket eder. Gece 00.30–05.30 arası seferlerin yaklaşık üçte biri çalışır. İnen yolcular salona yürür, binecekler salondan valizle çıkar, görevli bagaj gözünün başında durur. İç (`InteriorKind.CoachHall`): dört firma gişesi ve fiyat listeleri, aynı çizelgeden okunan kalkış panosu (saat, peron, şehir, firma), emanet, tuvalet ve mescit kapıları, sırt sırta bekleme bankları, çay ocağı ve masaları, gazete büfesi, danışma, bilet makineleri. Yaşam (`CoachHallLife`): yolcu kendi firmasının gişesinden (doluysa sıraya girer) ya da makineden bilet alır, bankta bekler, çay içer, valizini emanete bırakır, tuvalete ya da mescide gider ve otobüsü kalkmadan perona çıkar; yeni inenler salondan geçip gider.

Araştırma: [Balıkesir Üniversitesi otogar proje föyü](https://baunwebapi.balikesir.edu.tr/uploads/1770712831661.pdf) (peronlar, manevra ve ring yolları, bekleme, bilet ofisleri, bakım), [KTÜ Trabzon terminal projesi](https://www.ktu.edu.tr/dosyalar/peyzaj_b12ea.pdf) (lokanta, dükkân, firma bankoları, emanet, kargo, tuvalet), [New Paltz teknik notu](https://uctc.ulstercountyny.gov/wp-content/uploads/2023/11/New-Paltz-Tech-Memo-Two-Final.pdf) (peronda korunaklı sıra, kapalı bekleme), [NZTA durak kapasitesi](https://nzta.govt.nz/walking-cycling-and-public-transport/public-transport/public-transport-design-guidance/bus-stop/bus-stop-capacity/). Peron sayısı ve alan için bağlayıcı ölçüt ile burunla yanaşıp geri çıkma ayrıntıları bulunamadı; o kısımlar kendi kararımız. Firma adları eklenmeden önce arandı (not `Brand.Seen`). Sınırlar: tuvaletin ve mescidin içi yok (yalnız kapı), servis minibüsleri ve taksiler duruyor (sefer yapmaz), kargo bölümü yok, binen yolcu otobüsün yanında gözden kaybolur (içinde görünmez), bagajın yüklenişi canlandırılmaz. Testler: `tests/CoachTests.cs` ("coach:"), resimler: `tools/dev/coach.ps1`.

**Harita notu:** Ulaşım haritası doldu (kuzey gar, güney otogar). Vapur iskelesi ve liman (Faz 17 ve 18) ayrı bir deniz haritasına konacak.

## Faz 17 – Vapur iskelesi ve deniz altyapısı (M) — Harita D

Araştırma: İstanbul tipi vapur iskeleleri (iskele binası, kule, yolcu rampası, turnike, simitçi ve çay), vapur tipleri ve yanaşma sırası (halat, palamar, iskele köprüsü), martılar; çizelgeli sefer.

- Haritaya **deniz** (şehrin sahil denizi çizimi yeniden kullanılır, `DrawSea`): bir iskele, iskele binası (bilet, turnike, bekleme, büfe), yolcu iskelesi (rampa), çay ve simit tezgâhı, balıkçılar, martılar, kediler.
- **Vapur** (çift katlı, tek bacalı): çizelgeyle gelir, yanaşır, halat, köprü kurulur, yolcular iner biner, ayrılır (saf zaman fonksiyonu). Kaptan, tayfa, yolcular.

## Faz 18 – Liman (XL: üç alt faz) — Harita D

Araştırma: konteyner terminali düzeni (rıhtım, gemiden-kıyıya vinçler, saha (yard) ve yığınlar, RTG ya da straddle taşıyıcılar, reach stacker, gate (tır kapısı) ve kuyruk, gümrük, bakım atölyesi, ofisler), gemi türleri (konteyner, dökme yük, tanker, RO-RO, römorkör, kılavuz botu), konteyner boyutları (20/40 ft), renk ve hat işaretleri, personel (vinç operatörü, kilitleme, yaya güvenliği, kılavuz kaptan).

- **18a – Rıhtım ve gemiler**: büyük konteyner gemisi (yüzlerce konteyner), dökme yük gemisi, tanker, römorkörler; **gemiler çizelgeyle gelir, yanaşır, yük alır verir, ayrılır** (saf zaman fonksiyonu; tek yanaşma yeri tek gemi); su, dalga, gece ışıkları.
- **18b – Konteyner alanı**: devasa **gemi–kıyı vinçleri** (kolu iner, yük alır), saha içinde yığınlar (uydurma hatların renkli konteynerleri), **devasa konteyner taşıma makineleri** (RTG, straddle, reach stacker), konteyner çift raylı ve tekerli taşıyıcılar.
- **18c – Kara bağlantısı ve insanlar**: tır giriş kapısı ve kuyruğu, tartı, gümrük, kamyon ve tırlar (konteyner römorklu), depolar, ofis ve kontrol kulesi, personel (vinç operatörü, işçi, güvenlik, kaptan, kılavuz) ve ortak koruyucu giyim (`Casting` yeni türler).
- Hız: yüzlerce konteyner tek tek çizilmez; bloklar halinde sprite'lanır, hareket eden yalnız seçilen parçalardır.

## Faz 19 – Hayvan motoru (L)

Araştırma: hayvanat bahçesi türleri (büyük memeliler, otçullar, yırtıcılar, primatlar, kuşlar, sürüngenler, su hayvanları), her sınıfın vücut oranları ve yürüyüş döngüleri (dört ayak yürüyüşü, kuş yürüyüşü ve uçuş, sürüngen sürünmesi, yüzme), piksel hayvan çizimi referansları.

- Karakter motorunun hayvan karşılığı (`src/City/Animals`, mantık + çizim ayrı): vücut sınıfları (dört ayaklı küçük, büyük, uzun boyunlu, sürüngen, kuş, yüzücü, primat), eklemler kare kare, sekiz yön, pozlar (dur, yürü, koş, ye, iç, uyu, otur), her tür tohumdan renk ve desen değişimi.
- İlk tür grubu bu fazda çizilir (tahmini 14 tür: fil, zürafa, aslan, zebra, su aygırı, maymun, penguen, flamingo, timsah, kaplan, ayı, deve, geyik, kaplumbağa); tür listesi araştırmadan sonra kesinleşir.
- Karakter yöneticisi benzeri bir **hayvan önizleme penceresi** (geliştirici modu).
- Testler: kemikler uzamaz, ayaklar zemine basar, sekiz yönde dönüş.

## Faz 20 – Hayvanat bahçesi (XL: iki alt faz) — Harita E

Araştırma: modern hayvanat bahçelerinin yerleşimi (coğrafi bölgelendirme: Afrika savanı, Asya ormanı, kutup, tropikal yağmur ormanı, çiftlik, kuşhane, sürüngen evi, akvaryum), hayvan refahı ve gerçekçi yaşam alanları (kafes yerine hendek, cam, doğal engel), ziyaretçi yolu, kafe, hediye, küçük tren, bakım ve besleme.

- **20a – Çok büyük alan**: giriş meydanı ve bilet, ana yol ve dallar, bölgeler, doğal engellerle (hendek, su, cam) ayrılmış geniş yaşam alanları; çok sayıda tür ve sürüler; bakıcılar, veteriner, besleme saatleri (saf zaman), temizlik; küçük ziyaretçi treni.
- **20b – İç mekânlar ve ziyaretçiler**: sürüngen evi, akvaryum (balık sürüleri, camın altında), kuşhane (içeri girilen kafes), bakım binası ve klinik, hediye dükkânı, kafe; ziyaretçi grupları (aile, öğrenci turu), çocuklar ve okul geziler.
- Hız: büyük alan, çok hayvan; hayvan sprite'ları ve yaşam alanı zemini parça parça, uzaktaki hayvanlar basit.

## Faz 21 – Birleştirme, hız ve son kontrol (M)

- Bütün haritalar ve ajan hayatı birlikte: hız ölçümü, bellek, açılış süresi, uzun süreli (saat saat) simülasyon testleri, "kimse sıkışıp kalmaz" taraması.
- Belgeler: AGENTS.md ana bölümleri, depo haritası, README'ler; Türkçe metin denetimi (`missing-turkish.py`).
- Karar: hangi yerlerin sonradan ana şehre taşınacağı (kullanıcıya).

## Bağımlılıklar ve sıra

```
0 altyapı → 1 emote → 2 apartman → 3 siteler → 4 yaşam alanlarında konuşma
                    ↘ 5 ajan hayatı (2'ye bağlı) → 6 takip kamerası
0 → 7 kilise/mezarlık, 8 müze, 9 hastane, 10 okul içi        (birbirinden bağımsız)
0 → 11 berber/oto, 12 restoran, 13 drive-thru, 14 benzin + mega bina
0 → 15 tren garı, 16 otogar, 17 iskele → 18 liman              (17'deki deniz 18'e gider)
19 hayvan motoru → 20 hayvanat bahçesi
21 son
```

Önerilen uygulama sırası yukarıdaki numaralarla gider; Faz 5 ve 6 (ajanlar) Faz 2'den hemen sonra gelebilir, çünkü kullanıcıya doğrudan değer verir. İstenirse harita gruplarının sırası değiştirilebilir (her grup birbirinden bağımsızdır).

## Onay bekleyen kararlar (varsayılanlar yazılıdır; değiştirmezsen böyle yaparım)

1. **Beş yeni harita** (A–E) ve mevcut "Yeni yerler" haritası olduğu gibi kalır.
2. **Daire ve ev içleri ana şehirdeki mevcut binalara da bağlanır** (ajan evleri için gerekli); okulun içi de şehirdeki mevcut okula bağlanır.
3. **Kilise ve mezarlık kuralları** camideki gibi (soyut süs, figür ve yazı yok, sakin davranış, gerçek ad yok).
4. **Hayvanlar** gerçek türlerdir, kodla çizilir; yaşam alanları kafes değil gerçekçi ve geniş; tür listesi araştırmadan sonra kesinleşir.
5. **Markalar** tamamen uydurma; ismi internette aranır, benzerlik varsa değiştirilir.
6. **Ajanlar** yalnızca durumlarıyla (düşünüyor, bekliyor, bitti) duygu gösterir; sohbet içeriği hiçbir yerde görünmez; her şey yereldir.
7. **Ev ataması** hesap adından ve kullanıcı ayarlarından gelir; ayarlardan değiştirilebilir.

Büyüklük işaretleri: S küçük, M orta, L büyük, XL çok büyük (iki ya da üç alt faza bölünür; her alt faz kendi commit'iyle kapanır).
