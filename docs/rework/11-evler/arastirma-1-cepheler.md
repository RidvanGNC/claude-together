# Araştırma 1: Konut yapılarının dış görünüşü ve birbirine bağlanışı (2026-12-07)

Bu belge, çizer ajanın web'e bakmadan apartman ve ev dışı çizebilmesi için yazıldı. İçindekiler:

0. Okuma kılavuzu (ölçek, yön, işaretler, renk)
1. Bugün neden hepsi aynı görünüyor
2. Parça sözlüğü (pencere, balkon, korkuluk, zemin kat, çatı, çatı ekipmanı, cephe detayı)
3. Apartman cephe tipleri (21 tip)
4. Müstakil ev ve villa tipleri (13 tip)
5. Yapıların birbirine ve zemine bağlanışı
6. Çeşitlilik yöntemleri
7. Uygulama önerisi ve kontrol listesi
8. Emin olunmayan noktalar
9. Kaynaklar

## 0. Okuma kılavuzu

### 0.1 Ölçek

Projedeki referanslar: insan 14 piksel, kapı 18 piksel, karo 24 dünya birimi. Buradan **1 m = 8 piksel (dünya birimi)**, **1 karo = 3 m** kabul edildi. Belgedeki bütün ölçüler metredir; çevirmek için 8 ile çarpın.

| Eleman | Metre | Piksel |
| --- | --- | --- |
| Konut katı (döşemeden döşemeye) | 2.8 – 3.2 | 22 – 26 |
| Yüksek tavanlı eski yapı katı | 3.4 – 3.8 | 27 – 30 |
| Dükkânlı zemin kat | 4.0 – 4.5 | 32 – 36 |
| Kapı yüksekliği (en az 2.10) | 2.1 – 2.4 | 17 – 19 |
| Bina giriş kapısı genişliği | 1.5 – 2.0 | 12 – 16 |
| Standart pencere (en x boy) | 1.2 x 1.4 | 10 x 11 |
| Fransız penceresi / balkon kapısı | 1.0 x 2.3 | 8 x 18 |
| Pencere denizliği döşemeden | 0.9 | 7 |
| Korkuluk / parapet (en az 1.10) | 1.1 | 9 |
| Balkon derinliği | 1.0 – 1.5 | 8 – 12 |
| Cumba çıkması | 0.6 – 1.2 | 5 – 10 |
| Döşeme / silme kalınlığı | 0.15 – 0.25 | 1.2 – 2 |
| Bahçe duvarı | 0.6 – 1.8 | 5 – 14 |
| Ön bahçe (imar: en az 5 m) | 5 | 40 (1.7 karo) |
| Yan bahçe (imar: en az 3 m) | 3 | 24 (1 karo) |

Not: Mevcut kodda `BuildingPlan.FloorHeight` 30 – 40 piksel, yani bu ölçekte 3.8 – 5 m. Konut katı için 24 – 28 piksel önerilir; pencereler katın içinde daha dolu görünür. Bu bir tasarım kararıdır (sprite yüksekliklerini ve tavanlı iç mekânı etkileyebilir), değiştirilmeden önce karar verilmeli.

### 0.2 Hangi yüzler görünür

Yansıtma: ekran x = i − j, ekran y = (i + j)/2 − z. Yalnız **+j yüzü** (sol ön, ana cephe) ve **+i yüzü** (sağ ön, yan cephe) görünür; −i ve −j yüzlerine ayrıntı çizilmez. Çatıda her şey görünür.

### 0.3 Piksel sınırları

- Okunabilir en küçük parça 1 piksel; doğrama ve kayıt 0.8 – 1 birim.
- Korkuluk dikmeleri en az 2.5 birim aralıklı (daha sık olursa titreşimli desen oluşur); gerçek aralık 10 cm olsa da çizimde 3 birimde bir dikme koyulur.
- Pencereye derinlik: cam duvar yüzeyinden 1 – 2 birim geride; söve ve denizlik 1 birim önde.
- Tuğla, taş sırası, ahşap kaplama gibi dokular 3 – 4 pikselde bir tek ton farklı yatay (ya da dikey) çizgiyle verilir; her taş tek tek çizilmez.
- Kemer: `RayScene` dışbükey katılarla çalışır; kemer, üstte 3 kademeli daralan ince kutularla (ör. genişlik 10, 8, 4) yapılır.
- Eğik çatı: yükselme = yarım açıklık x eğim katsayısı. 20°: 0.36; 30°: 0.58; 35°: 0.70; 45°: 1.0; 60°: 1.73.

### 0.4 İşaretler

- **(K)**: kaynaklardan doğrulanmış bilgi (Bölüm 9).
- İşaretsiz ölçü ve renkler: kaynak vermeyen yerde çizim için önerilen tipik değerdir; mimari kural gibi alınmamalı.

### 0.5 Renk

`Pal` rampaları (4 ton: gölge, gölgeli yüz, ışıklı yüz, kenar) çoğu tipe yeter. Eksik duvar renkleri için yeni rampa önerisi (gölge, gölgeli, taban, açık):

| Ad | Tonlar |
| --- | --- |
| Pembe | #8A4A58 #B46C74 #DC9A9A #F0C2BA |
| Aşı boyası (okra, hardal) | #7A4E1C #A8742A #CE9A3E #E8C06A |
| Somon | #8A4234 #B8604A #DE8A68 #F2B290 |
| Nane yeşili | #3E6A66 #5E948A #8CC0AE #BCE0CC |
| Uçuk mavi (boya) | #3C5A7A #5A82A4 #86AECB #B8D4E6 |
| Zeytin | #3E4426 #5A6234 #7E8648 #A6AC66 |
| Bordo | #3A1420 #5C2030 #843044 #A84A5C |

Gölge tonları biraz maviye, açık tonlar biraz sarıya kaydırılır (hue shifting (K)); yalnız parlaklık değiştirmek renkleri çamurlu gösterir.

Aşağıdaki "Renk" satırlarında her tip için en az üç seçenek verilir: `duvar / söve-silme / vurgu (doğrama, korkuluk) / çatı`.

## 1. Bugün neden hepsi aynı görünüyor

Kodda görülen (`BuildingPlan.Block`, `Apartments`, `MakeApartment`):

- Dört tasarımın dördü de aynı 14 x 8 plan; pencereler aynı yerde, aynı boyda.
- Her tasarımda aynı balkon kutusu, aynı korkuluk, aynı pencere kaydı, aynı denizlik, aynı kat silmesi.
- Giriş kapısı, saçağı ve basamağı hep aynı yerde (i = 7 karo) ve aynı biçimde.
- Dört tasarımdan üçünde aynı düz çatı, aynı merdiven evi, aynı iki kutu.
- Fark yalnızca duvar rampası; kütle (siluet), ritim, zemin kat ve çatı katı değişmiyor.

Çözümün özü: tip yalnız renk değil, **parça seçimidir** (pencere + balkon + korkuluk + zemin + çatı + detay) ve **kütledir** (genişlik, kat sayısı, çıkma, geri çekme).

## 2. Parça sözlüğü

Tipler bu kodlara başvurur.

### 2.1 Pencereler

| Kod | Ad | Ölçü (en x boy, m) | Nasıl çizilir |
| --- | --- | --- | --- |
| P1 | İki kanatlı düz pencere | 1.2 x 1.4 | çerçeve, orta dikey kayıt, 1 birim çıkan denizlik |
| P2 | Dikey uzun (eski kâgir) | 1.0 x 2.0 | T kayıt: üstte 0.5 m vasistas, altta iki dar kanat |
| P3 | Giyotin (sürme düşey) | 1.0 x 1.7 | ortada yatay kalın kayıt; üst ve altta 1 – 2 ince dikey çubuk |
| P4 | Bant pencere | 2.4 – 6.0 x 1.1 | kesintisiz yatay cam, 1.2 m'de bir ince dikme |
| P5 | Geniş sürme (modern) | 2.4 x 2.3 | iki büyük cam, koyu ince çerçeve, denizlik yok |
| P6 | Kemerli | 1.0 x 2.1 | üstte 3 kademeli kemer, kilit taşı 1 piksel açık |
| P7 | Küçük kare (banyo, tavan arası) | 0.6 x 0.6 | tek cam |
| P8 | Yuvarlak (lomboz) | çap 0.8 | 6 – 8 kenarlı `Frustum` |
| P9 | Merdiven penceresi (dikey şerit) | 1.0 x kat boyunca | katlar arasında yarım kat kaydırılmış, ya da zeminden çatıya kesintisiz |
| P10 | Kafesli / küçük bölmeli | 0.8 x 1.3 | 2 x 3 küçük cam; alt yarıda çapraz ahşap kafes |

Pencere başlığı (K: Viyana kataloğu): düz lento, üçgen alınlık, kavisli (segment) alınlık, kırık alınlık. Alt kat daha süslü, yukarı çıktıkça sadeleşir.

Kepenk ve gölgelik:

- **S1 Panjurlu kanat** (Akdeniz): pencerenin her yanında yarım pencere genişliğinde, 2 birimde bir yatay çizgili levha; açıkken duvara yaslı, bazen biri yarı kapalı.
- **S2 Dolu ahşap kepenk** (taş ev, köy): düz levha, 2 yatay kuşak.
- **S3 Makaralı panjur**: pencere üstünde 2 birim kutu, aşağı inmiş düz çizgili perde (rastgele %0 – 100).
- **S4 Kumaş tente**: pencere ya da balkon üstünden öne eğik levha, düz ya da çizgili, ön kenarda 1 birim saçak.
- **S5 Güneş kırıcı**: düşey ya da yatay beton/ahşap lameller; ya da petek biçimli beton pano (K: 1950 – 80 İzmir).

### 2.2 Balkonlar

| Kod | Ad | Ölçü (m) | Bağlanış |
| --- | --- | --- | --- |
| B1 | Açık konsol balkon | 2.4 – 3.6 geniş, 1.0 – 1.4 derin | döşeme plağı duvardan çıkar; kalınlık 2 birim; altında 1 birim koyu gölge |
| B2 | Bant (kesintisiz) balkon | bütün cephe | tek uzun plak; daire sınırında ince ayırma duvarı ya da cam |
| B3 | Fransız balkonu | pencere eni, 0.1 – 0.2 derin | çıkma yok; kapı boyu pencerenin önünde yalnız korkuluk (K) |
| B4 | Loca (gömme balkon) | 2.4 x 1.2 | cephe içine oyuk: arka duvar koyu ton, tavan gölgesi; yan duvarlar görünür (K) |
| B5 | Yarı gömme | yarısı içeride yarısı dışarıda | 0.6 oyuk + 0.6 çıkma |
| B6 | Köşe balkon | iki yüzü sarar | tek L biçimli plak; köşede korkuluk dikmesi ya da yuvarlatılmış köşe |
| B7 | Yuvarlak uçlu balkon | uç yarıçapı 0.8 | köşe 2 – 3 kademeyle ya da `Frustum` ile yuvarlanır |
| B8 | Cumba (kapalı çıkma) | 1.8 – 3.0 geniş, 0.6 – 1.2 çıkma | duvar öne çıkar; üç yüzünde pencere; altında 2 – 3 eğik destek (eli böğründe / konsol) |
| B9 | Çıkma pencere (bay window) | 2.0 geniş, 0.6 çıkma | trapez plan (yan yüzler eğik, `Hull`); zeminden başlayıp 1 – 2 kat çıkar, üstünde küçük çatı (K: Viktorya) |
| B10 | Ahşap galeri balkon | bütün cephe, 0.9 derin | ahşap dikmeler döşemeden üst saçağa kadar; torna korkuluk (K: Cartagena) |
| B11 | Kapatılmış balkon (cam balkon, PVC) | B1/B2 üstü | korkuluktan tavana cam, 0.6 – 0.8 m'de bir dikme; rastgele dairelerde |

Balkon altı gölgesi her zaman çizilir; balkonu duvara "yapışık" gösteren budur.

### 2.3 Korkuluklar (en az 1.10 m (K))

| Kod | Ad | Görünüş |
| --- | --- | --- |
| R1 | İnce düşey demir | 3 birimde bir dikme + üst küpeşte; arkası görünür (K: İzmir, beyaz boyalı, kahve küpeşte) |
| R2 | Yatay borulu | 2 – 3 yatay boru + seyrek dikme |
| R3 | Dolu beton / sıvalı parapet | tek kutu, üstünde 1 birim açık renk harpuşta |
| R4 | Parapet + üst boru | 0.8 m dolu + 0.3 m boşluk + boru |
| R5 | Dövme demir süslü | küpeşte + alt kayıt + her 4 birimde bir "S" ya da baklava pikseli |
| R6 | Torna ahşap | 3 birimde bir kalın dikme, kalın küpeşte |
| R7 | Cam korkuluk | yarı saydam açık mavi levha + ince alüminyum üst profil |
| R8 | Taş balüstrad | küpeşte ve taban arasında 3 birimde bir şişkin dikme |
| R9 | Çiçeklikli | R1 ya da R3 + köşede öne taşan beton saksı kutusu ya da korkuluğa asılı ince raf (K: Bağdat Caddesi) |

### 2.4 Zemin kat düzenleri

| Kod | Ad | Parçalar |
| --- | --- | --- |
| Z1 | Basamaklı giriş | 2 – 4 basamak, küçük sahanlık, kapı üstünde saçak |
| Z2 | Camlı apartman holü | 2 – 3 kanatlı cam kapı (biri sabit), yanında mermer/traverten pano, kapı üstü camda bina adı ve numarası (K: İzmir) |
| Z3 | Dükkânlar + yan konut kapısı | 3 – 4 m'lik vitrin birimleri, üstünde tabela bandı ve tente; konut kapısı dar ve kenarda |
| Z4 | Pilotis (kolonlar üstünde) | zemin boş; 3 m'de bir kolon, arkada geri çekilmiş cam giriş, park eden araba, bisiklet |
| Z5 | Araba geçidi (porte-cochère) | 2.5 – 3 m genişlik, 3 m yükseklik, kemerli koyu boşluk; avluya açılır |
| Z6 | Yarı bodrum + yüksek giriş | bodrum pencereleri kaldırım hizasında (0.5 m), giriş 5 – 9 basamak yukarıda (K: stoop) |
| Z7 | Kemeraltı (portik/arkad) | 3.5 m yüksek, 2.5 – 3.5 m derin yürüyüş yolu, sıralı kemer ya da kare ayak |
| Z8 | Ön bahçeli daire | alçak duvar + demir parmaklık + 1 kapı; giriş katta teras |
| Z9 | Taş/rustik kaide | zemin kat farklı malzeme: derin derzli taş sıraları |

Giriş kapısı çevresinden ayrı renkle belli edilir (K: imar yönetmeliği bunu ister).

### 2.5 Çatılar

| Kod | Ad | Ölçü | Ne zaman |
| --- | --- | --- | --- |
| Ç1 | Kırma (dört yöne eğimli) | 25 – 35°, saçak 0.4 – 0.8 m | ayrık yapı (K) |
| Ç2 | Beşik, mahya cepheye paralel | 25 – 45° | iki yanı bitişik sıra (K) |
| Ç3 | Beşik, kalkan duvar cephede | 35 – 55° | Hollanda, İskandinav, dağ evi |
| Ç4 | Mansart | alt yüz 65 – 70°, 2.5 m; üst 20° | Paris, Viyana; alt yüzde çatı pencereleri |
| Ç5 | Düz + parapet | parapet 1.1 m (K), harpuşta | modern, 1960 sonrası, Akdeniz |
| Ç6 | Teras çatı (kullanılan) | korkuluk 1.1 m, pergola, saksılar | modern, Yunan, Bauhaus |
| Ç7 | Geri çekilmiş çatı katı | üst kat her yönden 1.5 – 3 m içeride, önünde teras | Atina, site blokları |
| Ç8 | Tek eğimli (sundurma) | 10 – 20° | modern villa, ek yapı |
| Ç9 | Geniş saçaklı az eğimli | 18 – 25°, saçak 0.8 – 1.2 m, altında ahşap mertek uçları | bungalov, dağ evi, Japon |
| Ç10 | Gizli çatı (cephe alınlığı/korniş arkasında) | parapet 0.8 – 1.5 m | İngiliz, New York, art deco |

Ayrık yapıda kırma, ikili blokta ortak kırma, iki yanı bitişikte beşik çatı: yönetmelik yükseklik hesabında bunları varsayar (K), zorunlu biçim değildir.

Kurallar: eğik çatı parapetin üstüne oturtulmaz (K); çatı ya saçaklıdır ya parapetin arkasındadır. Mahya, saçaktan en çok 5 m yukarıdadır (K). Kiremit: 3 birimde bir yatay sıra çizgisi + mahyada 2 birim açık sırt.

### 2.6 Çatı ekipmanı ve cephe ekleri

| Kod | Eleman | Ölçü (m) | Not |
| --- | --- | --- | --- |
| E1 | Güneş kolektörü + depo | panel 1.1 x 2.1 (K), 35 – 45° eğik; üstünde yatay silindir depo 0.6 çap, 1.5 boy | hepsi aynı yöne (güneye) bakar (K); sıra halinde; Akdeniz/Ege Türkiye |
| E2 | Su deposu | silindir çap 1.2, boy 1.5; beyaz, gri ya da paslanmaz; 0.6 ayak | düz çatıda |
| E3 | Klima dış ünitesi | 0.8 x 0.6 x 0.3 | duvarda 1 – 2 konsol üstünde ya da balkonda; önünde yuvarlak fan izi (koyu 3 piksel) |
| E4 | Çanak anten | çap 0.6 – 0.9 | balkon köşesinde ya da çatıda; hepsi aynı yöne |
| E5 | TV anteni | 1.5 – 2.5 direk + 3 çubuk | eski yapılar |
| E6 | Baca | tuğla 0.5 x 0.5 – 0.5 x 1.5, boy 1 – 1.8; başlık + 1 – 4 küçük künk | bitişik sırada ortak duvarın üstünde (K) |
| E7 | Asansör / merdiven kulesi | 3 x 3, boy 2.5 | kapısı ve küçük penceresi var; merdivenin tam üstünde |
| E8 | Pergola / teras mobilyası | 3 x 3, boy 2.4 | Ç6 |
| E9 | Çatı penceresi (lucarne) | 1 x 1.2, kendi küçük beşik ya da düz kapağı | Ç4, Ç2, Ç3 |
| E10 | Havalandırma borusu, paratoner | 0.2 çap; paratoner 2 | yüksek bloklar |
| E11 | Çamaşır | balkonda ip ya da askı; 3 – 5 renkli küçük dikdörtgen | rastgele, yalnız gündüz |
| E12 | Yağmur borusu | 1 birim koyu düşey çizgi, saçaktan kaideye; üstte hazne, altta dirsek | cephe köşesine 0.3 m içeride; bitişik yapılarda sınır çizgisinde |

### 2.7 Cephe detayları

- **Kaide (subasman):** 0.4 – 1.0 m, duvardan 1 birim önde, koyu taş/beton. Her yapıda olur.
- **Kat silmesi:** kat döşemesi hizasında 1 birim çıkan bant. Her kata koymak yerine tipe göre seç (yalnız zemin üstü / her kat / hiç).
- **Korniş (saçak altı):** 2 – 4 birim, 1 – 3 birim çıkıntılı; altında 4 birimde bir diş ya da konsol.
- **Söve:** pencereyi çevreleyen 1 birimlik farklı renk çerçeve.
- **Denizlik:** pencereden iki yana 1 birim taşan alt çizgi.
- **Köşe taşı (quoin):** köşede sırayla uzun-kısa açık bloklar (her biri 3 birim yüksek).
- **Lizen / pilastr:** düşey 2 – 3 birimlik hafif çıkma şerit; cepheyi bölmelere ayırır.
- **Denizlik altı panosu:** üst üste pencereleri düşey bağlar (K: Viyana).

## 3. Apartman cephe tipleri

Her tipte "İmza" satırı, küçük ölçekte tipi tanıtan 3 işarettir; bunlar çizilmezse tip anlaşılmaz.

### A1 – İstanbul cumbalı sıra apartman (1880 – 1930, Beyoğlu, Galata, Kadıköy çevresi)

- Kütle: dar (6 – 10 m), derin, bitişik nizam; zemin + 3 – 5 kat; kat 3.4 – 3.6.
- Pencere: P2, cephede 3 – 4 aks, cumbada üç yüzde pencere; kat kat farklı başlık (düz, üçgen, kavisli).
- Balkon: ortada ya da yanda B8 (taş/demir konsollu), 1. – 3. katlar boyunca; en üstte cumbanın üstü balkon (R5). Bazılarında B3.
- Zemin: Z6 ya da Z1; yüksek çift kanatlı ahşap/demir kapı (2.8 m) üstünde demir parmaklıklı tepe penceresi; yanında dükkân olabilir.
- Çatı: Ç2 ya da Ç10 (parapet arkası); E6, E5, E4.
- Detay: kat silmeleri, söve, kemerli üst kat, konsollar. Giriş üstünde yapım yılı ya da ad panosu (soyut desen, yazı yoksa da olur).
- Malzeme/renk: sıva + taş zemin. `Krem / beyaz / koyu yeşil / kiremit`; `Somon / krem / bordo / kiremit`; `Aşı boyası / taş / koyu kahve / kiremit`.
- Not: erken dönem örneklerde cephe bütünüyle batılı bezemelidir (K).
- İmza: cumba + dar yüksek pencereler + büyük kapı.

### A2 – Art deco apartman (1930'lar, Cihangir, Şişli türü)

- Kütle: 10 – 16 m, zemin + 4 – 6; kat 3.2; köşede yuvarlatılmış dönüş.
- Pencere: P1/P2 üçlü gruplar, köşeyi dönen pencere; merdivende P9, girişte P8; tepe camının köşeleri kırık (K).
- Balkon: B7 yuvarlak uçlu, R4 ya da R2.
- Zemin: Z2; basamaklı kapı çerçevesi (içe doğru 2 kademe), düz ince saçak.
- Çatı: Ç10; parapet ortada kademeli yükselen alınlık, geometrik ve ışınsal bezeme (K).
- Detay: düşey ince çıtalar, yatay hız çizgileri (3 paralel 1 piksel).
- Renk: `Krem / beyaz / koyu mavi`; `Gri-beyaz / taş / siyah`; `Uçuk pembe / krem / yeşil`.
- İmza: kademeli alınlık + yuvarlak köşe + lomboz.

### A3 – 1960 – 80 bant balkonlu yap-sat apartman (Türkiye'nin her yeri)

- Kütle: 10 – 18 m, zemin + 4 – 6; kat 2.8 – 3.0; bitişik ya da küçük yan bahçeli. Üst katlar zemine göre 1 – 1.5 m öne çıkık (kapalı çıkma).
- Pencere: P1 ve geniş üçlü pencere; balkon kapısı + yan pencere birleşik doğrama.
- Balkon: B2 ya da cephenin iki ucunda B1; R3/R4 ya da R1. %40 dairede B11, %50'sinde S4, S3.
- Zemin: Z3 (dükkân) ya da Z2 + Z8. Girişte düz beton saçak, mermer kaplı yan duvar, posta kutuları camdan görünür.
- Çatı: Ç1 (alçak kiremit) ya da Ç5; E1, E4, E5, E6.
- Detay: yan cephe sade boya, az pencere; yağmur ve doğalgaz boruları (sarı ince çizgi); E3.
- Malzeme/renk: sıva boya, ön yüzde küçük mozaik ya da seramik bant. `Krem / beyaz / kahve`; `Uçuk yeşil / beyaz / yeşil`; `Somon / krem / gri`; `Sarı / kahve / beyaz`. Her bina farklı, her katta aynı.
- Not: bu dönemde planlar aynı, fark girişte ve balkon korkuluğundadır (K). Bu yüzden korkuluk biçimi tohuma bağlı seçilmeli.
- İmza: yatay balkon bantları + karışık kapatılmış balkonlar + çatıda çanak ve kolektör.

### A4 – Geç modern nitelikli apartman (1960 – 75, Bağdat Caddesi, İzmir Kordon ve Karşıyaka)

- Kütle: ayrık, bahçe içinde, 4 – 7 kat (K); 16 – 24 m; simetrik küp ya da açılı (kırıklı) balkon hattı (K).
- Pencere: geniş sürme, balkonla bütün; arkada ahşap kanatlı panjur (kahve tonları) (K).
- Balkon: B2 boydan boya ya da açılı; R1 ince, beyaz, kahve küpeşte (K); R9 köşe saksıları (K).
- Zemin: Z2; bej traverten/mermer giriş yüzü, cam + demir ya da kahve alüminyum kapı (K); önünde bahçe duvarı.
- Çatı: Ç5 + beton pergola (K), ya da alçak Ç1.
- Detay: S5 güneş kırıcı, seramik/mozaik duvar panosu (soyut desen), traverten kaplama yalnız cadde yüzünde, yan ve arka boya (K).
- Renk: `Traverten bej / beyaz / kahve ahşap`; `Açık gri traverten / beyaz / hardal saksı`; saksı vurguları açık turuncu, gri, hardal ya da yeşil (K).
- İmza: köşede taşan saksı kutuları + kesintisiz ince korkuluk + güneş kırıcı.

### A5 – Yeni site bloğu (2005 sonrası Türkiye)

- Kütle: ayrık yüksek blok, 8 – 20 kat, 18 – 26 m; plan girintili çıkıntılı (H ya da artı); kat 3.0 – 3.2. Bir sitede 2 – 6 blok aynı aile, yükseklikleri farklı.
- Pencere: P5 ve P1; yerden tavana; koyu antrasit doğrama.
- Balkon: B4/B5 ve köşe B6; R7 cam. Klima için duvarda lamelli niş (E3 görünmez).
- Zemin: çift yükseklikli camlı lobi (6 m), geniş metal saçak, peyzaj, güvenlik kulübesi.
- Çatı: Ç5/Ç7; E7, E10; tepede ince çerçeve "taç" (düşey duvarların çatının 3 m üstüne uzaması).
- Detay: düşey renk şeritleri (2 – 3 m genişlikte, birkaç kat boyunca), ahşap görünümlü panel, kompozit levha derzleri.
- Renk: `Beyaz / antrasit / ahşap`; `Bej / kahve / bakır turuncu`; `Açık gri / antrasit / bordo`.
- Not: 7 ve üstü katlı binalarda kapalı çıkma yapılamaz (K); yüksek blokta cumba çizme, loca ve açık balkon kullan.
- İmza: düşey renk şeritleri + cam korkuluk + tepede taç.

### A6 – Ligurya / Akdeniz boyalı sıva apartman

- Kütle: 6 – 12 m, 4 – 6 kat, bitişik; her yapı ayrı renk, saçak yükseklikleri 1 – 2 m farklı.
- Pencere: P2, düzgün 3 – 4 aks, S1 yeşil panjur; bazı akslar gerçek pencere yerine **boyanmış sahte pencere** (K).
- Balkon: seyrek, küçük B1 ya da B3; R5. Çamaşır ipleri.
- Zemin: kemerli dükkân kapıları, dar yüksek konut kapısı, S4 tente.
- Çatı: Ç1/Ç2 alçak, kiremit; bazılarında küçük teras; E6.
- Detay: boyayla yapılmış söve, alınlık ve köşe taşları (1 – 2 ton açık/koyu çizgi) (K).
- Renk: `Pembe / krem / koyu yeşil panjur`; `Aşı boyası / beyaz / yeşil`; `Kiremit kırmızısı / krem / koyu yeşil`; `Sarı / beyaz / kahve`.
- İmza: parlak ve komşudan farklı renk + yeşil panjur + çamaşır.

### A7 – Paris Haussmann tipi

- Kütle: bitişik, ada boyunca aynı saçak çizgisi; 18 – 25 m cephe; zemin + asma kat + 4 – 5 + mansart. Yükseklik sokak genişliğine bağlıydı, en çok 6 kat dolayında (K).
- Kat düzeni (K): 0: yüksek dükkân (4 m); 1: alçak asma kat (2.6), derin derzli taş; 2: asıl kat (3.2), boydan boya balkon, en süslü söveler; 3 – 4: sade, giderek alçalan (3.0, 2.9); 5: boydan boya ince balkon (2.8); 6: mansart altı.
- Pencere: P2 kapı boyu, 2 m'de bir aks, kusursuz düzenli.
- Balkon: yalnız 2. ve 5. katta kesintisiz (K); diğer katlarda B3. Korkuluk R5 siyah.
- Zemin: Z3 + ortada araba geçidi büyüklüğünde ana kapı (Z5) (K).
- Çatı: Ç4 (kaynaklar 45° eğimli çatıdan söz eder (K); Ç4'teki dik alt yüz ya da tek 45° yüz ikisi de olur), koyu gri çinko/arduvaz, E9 sıralı çatı pencereleri, uzun baca duvarları üstünde sıra sıra küçük toprak künk.
- Renk: `Krem taş / açık taş / siyah demir / arduvaz`. Renk varyasyonu azdır: iki üç krem tonu; fark dükkân tentelerinde.
- İmza: iki uzun siyah balkon çizgisi + koyu mansart + krem taş.

### A8 – Viyana / Orta Avrupa Gründerzeit kira apartmanı

- Kütle: bitişik, 14 – 24 m, 4 – 6 kat; kat 3.6 – 4.0.
- Üçlü yatay bölüm (K): kaide (zemin + ilk kat, derzli sıva), asıl katlar (2 kat, kornişlerle bağlı), üst katlar (sade). Kuşak silmeleri bu üç bölümü ayırır.
- Pencere: P2 çift doğrama; başlık: asıl katta üçgen/kavisli alınlık, üstte düz lento, en üstte yalnız söve (K).
- Balkon: az; ortada 1 – 2 taş balkon (R8), konsollu.
- Zemin: Z9 + kemerli kapı, yanında Z3.
- Çatı: Ç2/Ç4; derin ana korniş, konsollu (K); ortada küçük alınlık ya da köşede küçük kubbe/kule.
- Detay: denizlik altı panoları, lizenler (K).
- Renk: `Uçuk sarı / beyaz / koyu yeşil`; `Gri-yeşil / beyaz / kahve`; `Uçuk pembe-gri / beyaz / kahve`.
- İmza: ağır korniş + kat kat değişen pencere başlığı + derzli kaide.

### A9 – Hollanda kanal evi sırası

- Kütle: çok dar (5 – 7 m), 3 – 5 kat, bitişik; her ev ayrı yükseklik, ayrı renk, bazıları hafif farklı geri/ileri.
- Pencere: P3 büyük, beyaz çerçeve; cephenin büyük kısmı cam; yukarı çıktıkça pencereler küçülür. 3 aks.
- Balkon: yok.
- Zemin: Z6; dış merdiven (5 – 7 basamak, demir küpeşte) + altında bodrum kapısı.
- Çatı: Ç3, cephede süslü alınlık (K): **basamaklı** (merdiven gibi kademeler), **boyunlu** (dar dik orta kısım, iki yanda kıvrım parçaları), **çan** (boyunlunun yuvarlak köşelisi), **düz kornişli**. Tepede **vinç kirişi** (öne taşan 1 m'lik kiriş + kanca) (K).
- Renk: `Koyu tuğla / beyaz / koyu yeşil`; `Kırmızı tuğla / taş / siyah`; `Siyaha yakın boya / beyaz / bordo`; arada bir krem sıva.
- İmza: alınlık biçimi + vinç kirişi + beyaz büyük pencere.

### A10 – İskandinav ahşap kasaba apartmanı

- Kütle: 8 – 14 m, 2 – 3 kat; ayrık ya da dar aralıklı sıra.
- Pencere: P1/P10, geniş beyaz söve (2 birim) (K), dikdörtgen, düzenli.
- Balkon: küçük ahşap B1 (R6) arka/yan yüzde.
- Zemin: yüksek taş kaide, 2 – 3 ahşap basamak, kapı üstünde küçük beşik saçak.
- Çatı: Ç3 ya da Ç2, 40 – 50°, kiremit ya da koyu sac; E6.
- Detay: dikey ya da yatay ahşap kaplama çizgileri (3 birimde bir), köşe tahtaları beyaz.
- Renk: `Falu kırmızısı #8A2E24 / beyaz / siyah çatı`; `Aşı sarısı / beyaz / kiremit`; `Beyaz / beyaz / gri-mavi kapı` (K: kırmızı, sarı, beyaz; beyaz pahalı olduğundan gösteriş sayılırdı).
- İmza: tek renk ahşap + kalın beyaz söve + dik çatı.

### A11 – İngiliz Viktorya teras dizisi (daire olarak bölünmüş)

- Kütle: her birim 4.5 – 6 m; 2 – 3 kat; 4 – 12 birim yan yana tek sıra; birimler çiftler halinde ayna.
- Pencere: P3; üstte taş ya da tuğla kemer lento.
- Balkon: yok; her birimde B9 çıkma pencere zemin (bazen iki) kat boyunca (K).
- Zemin: Z8: alçak tuğla duvar + demir kapı + 1 – 2 m ön bahçe; kapılar çiftler halinde yan yana, ortak küçük saçak.
- Çatı: Ç2 arduvaz; ortak duvarlarda çatının üstüne taşan yangın duvarı (K) ve E6 geniş baca (4 künk).
- Detay: kat kuşağı (K), kontrast tuğla bant, kapı üstü tepe camı.
- Renk: `Kırmızı tuğla / krem taş / her evde ayrı kapı rengi (mavi, bordo, yeşil, siyah)`; `Sarı-gri tuğla / beyaz`; `Sıvalı pastel (birim başı ayrı renk)`.
- İmza: tekrar eden çıkma pencere + renkli kapılar + baca sırası.

### A12 – New York tipi kahverengi taş sıra apartman

- Kütle: 5 – 7.5 m birim, yarı bodrum + 3 – 4 kat, bitişik.
- Pencere: P3, 3 aks, üstte çıkıntılı taş lento; giriş katında (salon katı) en uzun pencereler (K).
- Balkon: yok; yan/arka yüzde yangın merdiveni (ince siyah zikzak + sahanlıklar) kullanılabilir.
- Zemin: Z6: 6 – 10 basamaklı dik merdiven (stoop), dökme demir küpeşte ve babalar; yanında çukur avlu (areaway) parmaklıklı (K).
- Çatı: Ç10; konsollu ağır korniş (K).
- Renk: `Kahverengi taş #6E4030`; `Kırmızı tuğla / kahve taş`; `Krem kireçtaşı`.
- İmza: dik giriş merdiveni + konsollu korniş.

### A13 – Bauhaus / uluslararası üslup (Tel Aviv, 1930'lar)

- Kütle: ayrık, 3 – 4 kat, asimetrik, birbirine geçen kutular; bazen pilotis (K).
- Pencere: P4 yatay dar bantlar (K); merdivende düşey P9 yatay çizgileri keser (K); küçük açıklık.
- Balkon: uzun, dar, gölge veren B7 yuvarlak uçlu; R3 dolu parapet + üstte boru (R4) (K).
- Zemin: Z4 ya da ince düz saçaklı sade kapı.
- Çatı: Ç6 ortak teras, pergola (K).
- Detay: süs yok (K); yalnız gölge çizgileri.
- Renk: beyaz, açık gri, bej, uçuk pembe sıva (K); vurgu koyu mavi ya da kırmızı kapı.
- İmza: yuvarlak beyaz balkon şeritleri + düşey merdiven camı + düz çatı.

### A14 – Brütalist blok

- Kütle: büyük, 8 – 20 kat ya da uzun alçak kademeli teras; zeminde podyum, ayaklar üstünde; bloklar yüksek yaya yollarıyla bağlı (K).
- Pencere: derinde, koyu; ızgaranın içinde.
- Balkon: derin B4 ızgarası (güneş kırıcı gibi (K)) ya da kalın R3 beton parapetli uzun balkonlar, parapet aynı zamanda saksı (K).
- Zemin: kalın kolonlar (kalıp izli beton (K)), rampalar.
- Çatı: Ç5 + heykelsi merdiven/su kuleleri (E7, büyük).
- Detay: kalıp izli düşey çizgi ya da taraklanmış kaba doku (K): rastgele 1 ton koyu pikseller; döşeme alınları açıkça okunur.
- Renk: `Beton gri / koyu cam`; loca iç yan duvarlarında kırmızı, sarı, mavi vurgular.
- İmza: derin gölgeli ızgara + kalın beton parapet + ağır ayaklar.

### A15 – Prefabrik panel blok (Plattenbau, Hruşçevka)

- Kütle: uzun dikdörtgen dilim; 5, 6, 9 ya da 11 kat; kat 2.8; 6 m'lik modül (K). Her 12 – 18 m'de bir giriş ve merdiven.
- Pencere: P1 kusursuz ızgara; panel derzleri 1 piksel koyu çizgiyle her modülde ve her katta. Merdivende neredeyse kat boyu uzun pencereler (K).
- Balkon: aks atlayarak B1/B4 R3; zemin katta balkon yok (K).
- Zemin: yarım kat yukarıda giriş, küçük beton saçak, önünde bank.
- Çatı: Ç5, merdiven başına bir E7, antenler.
- Renk: küçük mat karo beyaz-gri ya da kırmızı (K); yenilenmiş hali: büyük renk blokları (turuncu, sarı, mavi) giriş aksında ve balkon yüzlerinde.
- İmza: derz ızgarası + eşit aralıklı girişler + düz uzun siluet.

### A16 – Japon "mansion" ve "apart"

- Mansion: betonarme, 4 – 12 kat, kat 2.9 – 3.0 (K: tür ayrımı). Apart: 2 kat, hafif, asansörsüz (K).
- Bir yüz **balkon yüzü**: B2, daireler arasında ince kırılabilir ayırma levhası; R3 (açık renk) ya da buzlu R7; her balkonda E3 yerde, çamaşır askı kolu parapette (K).
- Diğer yüz **açık koridor yüzü**: her katta boydan boya açık koridor (R3), arkasında eşit aralıklı koyu kapılar ve parmaklıklı küçük pencereler (K).
- Dış merdiven: apart türünde yanda çelik merdiven, küçük çatılı.
- Çatı: Ç5 (mansion), Ç8/Ç2 (apart).
- Renk: `Açık bej karo / koyu kahve`; `Beyaz / gri`; `Kiremit rengi karo / krem`.
- İmza: bölmeli kesintisiz balkonlar + açık koridor + her balkonda klima.

### A17 – Atina polikatoikia

- Kütle: bitişik ya da köşe; zemin + 5 – 6; üst 1 – 2 kat kademeli geri çekilir (K).
- Pencere: geniş balkon kapıları, S3.
- Balkon: her katta kesintisiz B2, 1.2 – 1.6 derin; R1/R7; **tenteler** (K): çoğu aynı aile renkte (kirli beyaz, bej, koyu yeşil, çizgili), açıklık derecesi rastgele.
- Zemin: dükkân ya da pilotis (K); mermer giriş.
- Çatı: Ç7 + Ç6 pergola (K); E1.
- Renk: beyaz, kirli beyaz, açık gri; vurgu tentede.
- İmza: tente sıraları + kademeli teraslı tepe.

### A18 – Lizbon çinili apartman

- Kütle: dar (6 – 9 m), 3 – 5 kat, bitişik, yokuşta kademeli.
- Pencere: P2, taş çerçeve; kapı ve pencere çevresindeki taş, çiniyle kaplanmayan tek yerdir (K).
- Balkon: küçük B1/B3, R5, konsollu (K).
- Zemin: taş kaide, yüksek ahşap kapı.
- Çatı: Ç1/Ç2 kiremit, E9.
- Detay: duvar 4 x 4 piksellik tekrar eden çini deseni (iki tonlu damalı/baklava).
- Renk: `Mavi-beyaz çini / krem taş`; `Yeşil çini / beyaz taş`; `Sarı çini / taş`.
- İmza: desenli duvar + açık taş çerçeveler.

### A19 – Latin sömürge renkli apartman/ev dizisi (Cartagena, Valparaíso)

- Kütle: 2 – 3 kat, bitişik, kat 3.6 – 4.0.
- Pencere: uzun, ahşap kepenkli, zemin katta taşan ahşap/demir kafes.
- Balkon: B10 saçaklı ahşap galeri, bitki ve sarmaşık; B1 R6 (K).
- Zemin: büyük, çivi başlı masif ahşap kapı (K): kapıda 3 x 4 koyu nokta.
- Çatı: Ç2 kiremit, geniş saçak.
- Valparaíso çeşidi: oluklu sac kaplama (2 birimde bir düşey çizgi), dişli ahşap saçak süsü, parlak boya (K).
- Renk: aşı boyası, kiremit, turkuaz, koyu sarı (K); beyaz duvar + kırmızı/mavi/yeşil doğrama (K).
- İmza: ahşap saçaklı balkon + çok doygun renk.

### A20 – Barcelona Eixample köşe apartmanı

- Kütle: ada köşesinde 45° pahlı (K); zemin + 5; kat 3.4.
- Pencere: P2, düzenli; birinci katta kapalı taş/ahşap çıkma (tribün) (K).
- Balkon: her aksta B1 küçük, R5 işlenmiş demir (K); avlu yüzünde camlı ahşap galeriler (K).
- Zemin: yüksek dükkân; kapı pahlı köşede ya da cephe ortasında.
- Çatı: Ç6 düz teras; süslü parapet.
- Renk: `Bej taş`; `Toprak sarısı + desenli sıva bezeme`; `Somon + krem`.
- İmza: pahlı köşe + her pencerede küçük demir balkon.

### A21 – Sakız tipi iki-üç katlı cumbalı sıra (İzmir Alsancak, Karşıyaka, Çeşme)

- Kütle: dar birimler (5 – 7 m), 2 kat, yan yana; çıkma pencereli iki katlı evler dizi halinde (K: Karşıyaka'daki Sakız tipi).
- Pencere: P2, kepenkli (S2), üst katta cumbada üçlü.
- Balkon: B8 (taş konsol ya da demir destek), bazılarında cumbanın yanında küçük demir balkon.
- Zemin: 2 – 3 mermer basamak, çift kanatlı demir kapı, yanında demir parmaklıklı pencere.
- Çatı: Ç1/Ç2 kiremit.
- Renk: `Beyaz / taş / mavi`; `Krem / taş / yeşil`; `Gül kurusu / beyaz / kahve`.
- İmza: alçak sıra + tekrar eden cumba + demir kapı.

## 4. Müstakil ev ve villa tipleri

### V1 – Safranbolu türü Türk konağı

- Kütle: 2 – 3 kat; zemin kâgir taş, az pencereli (ahır, depo kullanımı (K)); üst katlar ahşap karkas, beyaz dolgu, **cumbalar** sokağa doğru çıkık (K). Üst kat planı alttakinden büyük; köşede eli böğründe destekler.
- Pencere: P10, dikey (en:boy 1:1.6), yan yana 3 – 5'li dizi, ahşap söve; alt yarıda kafes.
- Çatı: Ç1, 30°, saçak 0.8 – 1.0, alaturka kiremit; birkaç alçak baca.
- Zemin/bahçe: yüksek taş avlu duvarı (2 – 2.5 m), çift kanatlı ahşap kapı; avlu (K).
- Renk: `Beyaz sıva / koyu kahve ahşap / gri taş / kiremit`; `Krem / kızıl kahve ahşap`; `Aşı boyası / kahve`.
- İmza: taş taban + taşan ahşap üst + sık dikey pencere.

### V2 – Bodrum küp evi

- Kütle: 1 – 2 kat küp, düz çatı; ek hacimler farklı yükseklikte yan yana. Yerel türler: musandıralı, kule, sakız (K).
- Pencere: küçük (0.7 x 1.0), mavi doğrama (K), derin söve.
- Çatı: Ç5 çok alçak yuvarlatılmış parapet; silindirik küçük bacalar.
- Ek: dış merdiven, beyaz bahçe duvarı, begonvil (mor-pembe yaprak kümesi), sarnıç (K).
- Renk: badana beyazı + `mavi` doğrama (K); taş çeşidi: bej taş + mavi.
- İmza: beyaz kutu + mavi kapı + begonvil.

### V3 – Ege taş evi (Alaçatı türü)

- Kütle: 1.5 – 2 kat, dikdörtgen; sokağa sıfır ya da avlulu.
- Pencere: P2, kalın taş lento, S2/S1 ahşap kepenk.
- Balkon: üst katta küçük ahşap/demir balkon ya da cumba.
- Çatı: Ç1/Ç2 kiremit, kısa saçak.
- Renk: `Bal rengi taş / beyaz derz / turkuaz ya da lavanta doğrama`.
- İmza: görünür taş dokusu + renkli kepenk.

### V4 – Ada köşkü (ahşap, Büyükada türü)

- Kütle: 2 – 3 kat, hareketli plan, cumba, veranda, bazen küçük kule.
- Pencere: P2 yan yana ikili/üçlü, geniş ahşap pervaz, giyotin.
- Balkon: ahşap veranda (zemin) + üstünde balkon, ince ahşap dikmeler, kafes işi korkuluk.
- Çatı: dik Ç3/Ç1 karışımı; saçak ve alınlıkta oyma süs (S ve C kıvrımları (K)): saçak altında 1 piksellik dantel zikzak.
- Renk: `Beyaz / beyaz / koyu yeşil`; `Uçuk mavi / beyaz`; `Aşı boyası / krem`; `Kahve ham ahşap / beyaz` (renk önerisi, kaynakla doğrulanmadı).
- İmza: saçak danteli + veranda + yatay ahşap kaplama.

### V5 – Akdeniz / İspanyol revival villa

- Kütle: 1 – 2 kat, L planı, küçük kule ya da yuvarlak hacim.
- Pencere: küçük, derin (K), kemerli P6 (K); büyük kemerli salon penceresi.
- Balkon: kemerli loca, demir korkuluk (K).
- Çatı: Ç1 alçak eğimli kil kiremit (K); düz bölümde parapet kenarında kiremit şeridi (K: Monterey).
- Renk: `Beyaz sıva / koyu ahşap / kiremit`; `Krem / yeşil`; `Aşı sarısı / kahve`.
- İmza: kemer + kiremit + beyaz sıva.

### V6 – Modern düz çatılı villa

- Kütle: 2 kat, üst kutu alttakinden 1.5 – 3 m konsol taşar; garaj bitişik; teras.
- Pencere: yerden tavana P5, köşeyi dönen cam; koyu ince doğrama.
- Balkon: R7 cam korkuluklu teras.
- Çatı: Ç5, ince saçak levhası, üstte güneş paneli.
- Detay: dikey ahşap lamel pano, taş kaplı tek düşey duvar, havuz, ahşap deck.
- Renk: `Beyaz / antrasit / sıcak ahşap`; `Açık beton / siyah / ahşap`.
- İmza: konsol kutu + büyük cam + ahşap yüzey.

### V7 – Craftsman bungalov

- Kütle: 1 – 1.5 kat, geniş ve alçak.
- Çatı: Ç9, önde geniş beşik alınlık, görünen mertek uçları ve payandalar (K).
- Veranda: boydan ya da yarım; **aşağıya doğru kalınlaşan** kare kısa kolonlar, taş/tuğla ayaklar üstünde (K).
- Pencere: üstte küçük bölmeli, altta tek cam; üçlü gruplar (K).
- Renk: `Zeytin / krem / kahve`; `Kiremit / krem`; `Gri-mavi / beyaz`; ayaklar taş.
- İmza: derin veranda + konik kolon + payandalı saçak.

### V8 – Dağ evi (chalet)

- Kütle: 2 – 2.5 kat; zemin sıvalı/taş, üstü ahşap.
- Çatı: Ç3/Ç9 az eğimli, çok geniş saçak (1.2 – 1.5 m) (K), büyük payandalar.
- Balkon: üst kat alt kattan taşarak balkon oluşturur (K), oyma tahta korkuluk (delikli dilimler).
- Pencere: P1 kepenkli, altında çiçek kasası (kırmızı pikseller).
- Renk: `Beyaz alt / koyu ahşap üst / kırmızı çiçek`.
- İmza: geniş saçak + boydan ahşap balkon + çiçek kasası.

### V9 – A çatı ev

- Çatı zemine kadar iner (K), 60°; ön yüz bütünüyle üçgen cam + ahşap; önde deck.
- Renk: koyu sac ya da ahşap çatı, açık ahşap ön yüz.
- İmza: dev üçgen siluet.

### V10 – İskandinav kır evi

- 1 – 1.5 kat dikdörtgen, Ç3 40 – 45°, ahşap kaplama, beyaz söve ve köşe tahtası (K), küçük sundurma, bayrak direği **koyulmaz**.
- Renk: falu kırmızısı, aşı sarısı, beyaz (K).

### V11 – Tudor revival

- Kütle: 2 – 3 kat, asimetrik, çok alınlıklı dik çatı (K).
- Duvar: alt tuğla; üst beyaz sıva üzerinde koyu ahşap çatkı (K): dikmeler 4 – 5 birim arayla, arada birkaç çapraz.
- Üst kat taşması (jetty), çıkma pencere (oriel), uzun bacalar, kurşun bölmeli dar uzun pencereler (K).
- İmza: siyah-beyaz çatkı + dik alınlıklar + yüksek baca.

### V12 – Japon müstakil evi

- Geleneksel: 1 kat, geniş saçaklı kawara kiremit çatı (koyu gri), engawa (saçak altında ahşap kenar veranda), sürme cam kapılar, yağmur kepengi kutusu (K).
- Modern dar parsel: 2 – 3 kat, 4 – 6 m cephe, sade kutu, düzensiz küçük pencereler, altta tek araç boşluğu, küçük giriş kapısı.
- Renk: `Koyu ahşap / beyaz / gri kiremit`; modern: `beyaz`, `kömür`, `bej` panel.

### V13 – Kiklad evi

- 1 – 2 kat küpler, düz çatı (K), avlu, kalın duvar, dış merdiven; kireç beyazı + mavi ahşap kepenk (K). Mavi kubbe evde değil, kilisede olur (K): konuta koyma.

Ek tip, istenirse: **ikiz villa** (iki ayna yarım, ortak duvar, ortak kırma çatı (K), iki ayrı kapı ve iki araç yolu; iki yarım iki farklı kapı ve doğrama rengi alabilir).

## 5. Yapıların birbirine ve zemine bağlanışı

### 5.1 Yerleşme düzenleri

| Düzen | Tanım | Çizim kuralı |
| --- | --- | --- |
| Bitişik nizam | yan duvarlar komşuya dayanır (K) | ortak duvarda pencere ve kapı açılmaz (K); cepheler aynı çizgide; saçak yükseklikleri eşit ya da farklı |
| Blok nizam | 2 – 5 yapılık bitişik grup, gruplar arasında boşluk (K) | grubun uç yapıları yan yüzde pencereli |
| İkiz | iki yapı sırt sırta, dış yanlar bahçeli | tek çatı, ayna cephe |
| Ayrık | her yanda bahçe (K) | ön en az 5 m, yan ve arka en az 3 m; 4 katın üstünde her kat için yan/arka +0.5 m (K) |
| Sıra ev | aynı birimin 4 – 12 tekrarı | birim sınırı: yağmur borusu, yangın duvarı ya da renk değişimi |
| Köşe parsel | iki yola cephe | iki yüz de tam cephe; yola bakan yan da ön bahçe mesafesi alır (K) |

### 5.2 Bitişik yapıların birleşimi

1. Her yapı ayrı bir `AnnexThing` ve ayrı sprite olur; ayak izleri **kenar kenara** gelir, üst üste binmez (DepthSorter kutuları kesişmemeli).
2. Sınırda 1 piksellik koyu düşey derz + istenirse açık sac kapama şeridi (deprem derzi hafif malzemeyle kapatılır (K)).
3. +j cephesi i boyunca dizilen sırada, her yapının +i yan yüzü komşunun arkasında kalır: oraya hiçbir şey çizme. Yalnız sıranın sonundaki yapının +i yüzü cephedir.
4. Komşu **alçaksa**, yüksek yapının açıkta kalan yan duvarı **kalkan duvardır**: penceresiz (K), düz ve farklı (koyu ya da eski) tonda sıva; üstünde istenirse eski çatının izi (eğik koyu çizgi), baca kanalı çıkıntısı, yalıtım levhası yaması, duvar sarmaşığı.
5. Silme ve balkon sınırda durur: bir yapının çıkması komşunun hizasını geçmez; sınıra en az 0.3 m kala biter (B8, B2 için de).
6. Saçak: eşit yükseklikte iki Ç2 çatı tek mahya gibi sürer ama kiremit tonu değişir ve araya yangın duvarı (çatıdan 0.3 – 0.5 m yüksek harpuştalı şerit) koyulur (K: 1774'ten beri Londra örneği). İki yanı bitişik yapıda çatı ön ve arkaya akan beşik olarak düşünülür (K); komşuya su akıtan yan eğim çizme.
7. Yükseklik farkı en az 1 m ya da sıfır olsun; 2 – 3 piksellik fark hata gibi görünür.
8. Ön hat farkı: ya sıfır ya en az 0.5 m (4 birim).
9. Köşe yapısı sıranın "vurgusudur": 1 kat yüksek, pahlı (K), yuvarlak ya da kuleli köşe; giriş köşede olabilir.

### 5.3 Kütle biçimleri

- **Kademeli kütle:** yokuşta ya da yüksek yapıda; her kademe cephe boyunca en az 4.5 m, kademeler arası yükselme en çok 3.5 m (K: yokuşta kademelendirme). Alçak kademenin çatısı teras olur.
- **Geri çekme:** üst kat(lar) ön hattan 1.5 – 3 m içeride; alttaki döşeme parapetli terasa dönüşür. Geri çekilen kat daha çok camlıdır.
- **Podyum + kule:** 1 – 2 katlı geniş taban (dükkân, otopark, çatısında bahçe), üstünde 1 – 3 dar kule; kule podyum kenarından en az 3 m içeride. Podyum ve kule ayrı parçalar olarak sıralanmalı.
- **Çıkma bütünü:** zemin geride, üst katlar 1 – 1.5 m önde (A3). Altında koyu gölge bandı ve kolonlar.
- **Avlu:** U ya da kapalı ada; avlu kısa kenarı en az 5 m (K). Izometride avlu için ön kanadı alçak (1 – 2 kat) ya da açık bırak (+j ve +i yanı), yoksa avlu görünmez.
- **Geçit:** zemin katta 2.5 – 3 m'lik kemerli boşluk; içi koyu, dipte avlunun aydınlık dikdörtgeni. Üst katlar geçidin üstünden aynen devam eder.
- **Köprü/koridor:** iki blok arasında üst katlarda camlı geçiş; kendi kutusu ayrı olmalı.
- **Işıklık/girinti:** uzun cephede 1 – 2 m derin düşey girinti kütleyi ikiye böler (girinti dar kenarı en az 1.5 m; 1 – 6 katlı yapıda ışıklık ölçüsü budur (K)).

### 5.4 Zemine oturuş

Sıra, dıştan içe: kaldırım → parsel sınırı (bahçe duvarı) → ön bahçe → basamak/rampa → sahanlık → kapı.

- Bina asla çimene "kesik" oturmaz: kaide + dibinde 1 piksel koyu temas gölgesi.
- Girişe giden döşeli yol kapıdan kaldırıma kesintisiz iner; basamak sayısı kot farkıyla uyumludur (0.17 m = 1 basamak; çizimde 2 birim yükseklik).
- Basamak ve saçak yapının DepthSorter kutusuna dahil edilmeli ya da ayrı parça olmalı.
- **Bahçe duvarı tipleri:** (a) 0.6 m taş duvar + 0.8 m demir parmaklık; (b) 1.2 m sıvalı duvar + harpuşta; (c) 2 – 2.5 m avlu duvarı (V1, V2); (d) çit (yeşil, 1 m); (e) beyaz ahşap kazıklı çit. Kapı yerinde iki yanda 0.3 x 0.3 babalar. 1.1 m'den alçak bahçe duvarında kot farkı varsa korkuluk gerekir (K).
- **Köşede duvar** kesintisiz döner; köşeye kalın baba koyulur.
- Yokuşta duvar kademelidir (her 3 m'de bir seviye iner), eğik çizilmez.

### 5.5 Eleman birleşimleri

- **Balkon döşemesi – duvar:** plak duvarın içine 2 birim gömülü başlar (arada ışık sızmaz); alnı duvardan farklı tonda 2 birim; altına 1 – 2 birim gölge; eski yapılarda altında iki konsol (uçlardan 0.3 m içeride). Balkon kapısının eşiği plak üstünde.
- **Balkon – pencere:** balkon kapısının tamamı plağın genişliği içinde; plak kapıdan iki yana en az 0.4 m taşar.
- **Korkuluk dönüşü:** korkuluk önde ve iki yanda sürer, duvara kadar gider. Yalnız ön çubuk çizilirse balkon "yüzer".
- **Saçak – duvar:** saçak duvardan her yönde eşit taşar; altına duvar üzerinde 2 birim gölge bandı. Alınlıkta saçak eğimi izler.
- **Parapet – çatı:** parapet duvarın devamıdır (aynı düzlem), üstünde 1 birim taşan harpuşta; çatı döşemesi parapetin 2 – 3 birim altında görünür (iç yüzü gölge tonunda).
- **Korniş köşede döner:** +j yüzündeki korniş ve silme +i yüzünde aynı yükseklik ve çıkıntıyla devam eder; köşede iki parça kesişir, boşluk kalmaz. Süslü cephe yalnız sokaktaysa silme yan yüze 0.5 m dönüp biter.
- **Beşik alınlıkta korniş dönüşü:** yatay saçak, alınlık köşesinde 0.4 – 0.6 m içeri kıvrılır (K).
- **Köşe taşları** iki yüzde de görünür ve sırayla uzun/kısa dönüşümlüdür.
- **Malzeme değişimi** iç köşede ya da silme çizgisinde olur, dış köşede değil. Zemin kat malzemesi köşeyi döner.
- **Pencere köşeye bölünmez:** pencere kenarı köşeden en az 0.5 m içeride (yalnız bilinçli köşe penceresi hariç). Oyun örneği: pencereler yapı kurulduktan sonra, sığdığı yere eklenir ki köşede bölünmesin (K: Townscaper).
- **Yağmur borusu** silme ve saçağın önünden geçer, balkonun arkasından; asla pencerenin önünden geçmez.
- **Üst üste hizalama:** pencereler düşey akslarda hizalıdır; her aksın penceresi katlar boyunca aynı eksende. Dükkân vitrini aksları da üsttekilerle uyumlu olsun.

### 5.6 Merdiven kovası cepheden nasıl okunur

- Merdiven pencereleri kat pencerelerinden **yarım kat kaymıştır** (sahanlık hizası): z = kat döşemesi + 0.5 kat.
- En altta pencere yerine giriş kapısı ve saçağı vardır; kapı merdivenin tam altındadır.
- En üstte E7 (merdiven/asansör kulesi) aynı düşey eksendedir.
- Görünüş seçenekleri: (1) ayrı küçük pencereler yarım kat kaymış; (2) kesintisiz düşey cam şerit (K: Bauhaus); (3) cam tuğla şeridi (2 x 2 açık mavi kareler); (4) kat boyu uzun pencere (K: panel blok); (5) cepheden öne ya da geriye 0.5 – 1 m çıkan ayrı renkli düşey kütle; (6) dışta açık merdiven (Japon apart, ada evi).
- Gece merdiven camlarının tümü aynı anda soluk yanar; daire pencereleri tek tek.
- Kat sayısı kadar daire görünmeli: her katta merdivenin iki yanında aynı kapsamda pencere/balkon grubu olur; N katlı blok N x (kat başı daire) sayısını dışarıdan okutur.

## 6. Çeşitlilik yöntemleri

### 6.1 Katmanlar (her yapı için ayrı seçilir)

1. **Tip** (Bölüm 3/4): parça kümesini ve kuralları belirler.
2. **Kütle:** genişlik, kat sayısı (tipin aralığında), geri çekme, çıkma, girinti, kule.
3. **Ritim:** aks deseni. Örnek desenler (P = pencere, B = balkonlu aks, C = cumba, M = merdiven):
   `P B M B P` · `B P M P B` · `C P M P C` · `B B M B B` · `P P B M B P P` · `P C P M` (asimetrik) · `B M P P`.
4. **Renk şeması:** tipin listesinden bir dörtlü (duvar, söve, vurgu, çatı).
5. **Zemin kat:** Z seçenekleri (konut / dükkânlı / pilotis / bahçeli).
6. **Tepe:** çatı türü ve ekipman yerleşimi.
7. **Yaşanmışlık** (daire başına, tohuma bağlı).

### 6.2 Kat bazında fark

Hiçbir yapı "aynı katın N kez kopyası" olmasın. En az üç farklı kat çizilir:

| Kat | Farklılaşma |
| --- | --- |
| Zemin | daha yüksek, farklı malzeme, kapı, dükkân ya da parmaklıklı pencere |
| Birinci | asıl kat süsü, uzun balkon, tente, ya da zeminle bütün kaide |
| Ara katlar | düzenli tekrar; istenirse tek/çift katlarda balkon yeri şaşırtılır (K: shape grammar'da kat indisine göre desen) |
| En üst | alçak ya da kemerli pencere, geri çekme, boydan balkon, korniş |
| Çatı | tür + ekipman |

### 6.3 Daire başına küçük farklar (olasılık önerisi)

- Perde rengi (6 renk) ve açıklığı: her pencere.
- Balkon kapatma (B11): Türkiye tiplerinde %30 – 40, diğerlerinde %0 – 5.
- Tente: %20 – 50 (aynı binada en çok 2 renk).
- Panjur/kepenk açık-yarı-kapalı: üçte bir.
- Klima: %30; çanak: %10; saksı: %25; çamaşır: %10; bisiklet: %3; balkonda sandalye: %15.
- Gece: pencerelerin %55 – 65'i yanık, iki ton sarı + %5 mavi (televizyon).

Aynı daire her çizimde aynı kalmalı: değerler `hash(bina, kat, aks)` ile üretilir.

### 6.4 Komşuluk kuralları

- Yan yana iki yapı aynı tip + aynı renk olamaz; aynı tipse renk, kat sayısı ve zemin kattan en az ikisi farklı.
- Bir sokakta en çok 3 – 4 tip ailesi karışsın (ör. A1 + A2 + A3; A6 + A19; A7 + A8 + A20). Tamamen rastgele karışım şehir gibi değil sergi gibi görünür.
- Site (A5) kendi içinde benzer ama blokların yüksekliği ve renk şeridi farklı.
- Komşu saçak farkı bitişik sırada 0 ya da 1 – 3 m.
- Her 5 – 8 yapıda bir "boşluk": bahçe, ağaç, geçit, alçak dükkân.

### 6.5 Siluet testi

Sprite'ı tek renge boyayıp bak: iki tip aynı lekeyi veriyorsa kütleyi değiştir (çatı biçimi, cumba, geri çekme, baca, kule). Küçük yakınlaştırmada (0.5x) renk ve siluet ayırır; 2x'te detay ayırır.

### 6.6 Oyun ve piksel art kaynaklarından dersler

- Az parçadan çok yapı: uzunluk, kapı yeri, pencere türü, çatı deseni ve rengi değiştirmek yeter (K).
- Önce yapı, sonra süs (K: Townscaper); süs yer uygunsa koyulur.
- Cephe kuralı: sabit yükseklikli zemin + tekrar eden katlar + tepe (K: shape grammar).
- Derinlik: pencere ve kapı 1 – 2 piksel geride; çatı duvardan taşkın (K).
- 2:1 çizgi düzeni bozulmaz (K).
- Bir yapıyı çoğaltıp küçük değişiklik yapmak geçerli bir yöntemdir (K), ama yan yana koyma.

## 7. Uygulama önerisi ve kontrol listesi

### 7.1 Veri biçimi (öneri)

Bir `FacadeStyle` kaydı: `Id, FloorHeightRange, GroundHeight, Floors(min,max), BayPattern[], WindowKind[kat sınıfı], WindowHead[kat sınıfı], Shutter, BalconyKind[kat sınıfı], Railing, Ground, Roof, RoofKit[], Details(bayraklar), Palettes[4'lü], Attach(bitişik|ayrık|blok), Probabilities(perde, tente, kapatma, klima...)`. Boyacı her parça için tek bir yöntem taşır (`DrawWindow(kind, ...)`, `DrawBalcony(kind, ...)`); tip eklemek yalnız veri eklemek olur.

`BuildingPlan` kuralı korunur (dışarıdaki pencere içerideki odanın penceresidir): tip, pencerenin **görünüşünü** değiştirir; yeri ve sayısı plandan gelir. Farklı ritim isteniyorsa planın kendisi de çeşitlenmeli (kat başı 1, 2, 3, 4 daire; cephe genişliği; merdiven yeri ortada/kenarda).

### 7.2 Sprite ve hız

- Anahtar: tip + renk şeması + tohum + gece/gündüz.
- Uzun cephe tek sprite olabilir; geçit, köprü, podyum gibi önünden arkasından geçilen parçalar ayrı sprite ve ayrı kutu.
- Çamaşır, perde, ışık sprite içinde sabit; her karede yeniden çizilmez.

### 7.3 Önerilen yapım sırası

1. Parça yöntemleri (P1 – P5, B1 – B4, B8, R1/R3/R5/R7, Ç1/Ç2/Ç4/Ç5, Z1 – Z4).
2. Birbirinden en uzak altı tip: A3, A7, A9, A1, A13, A5.
3. Bitişik sıra, kalkan duvar, köşe yapısı.
4. Kalan tipler ve villalar V1, V2, V6, V7, V11.

### 7.4 Kontrol listesi (her yeni cephe için)

- [ ] Kaide ve zemin teması var.
- [ ] Kapı 2.1 m'den alçak değil, saçağı ve yolu var.
- [ ] Zemin, ara ve üst kat ayırt ediliyor.
- [ ] Balkonların altında gölge, yanlarında korkuluk dönüşü var.
- [ ] Silme ve korniş köşeyi dönüyor.
- [ ] Merdiven cepheden okunuyor (kaymış pencere ya da şerit).
- [ ] Ortak duvarda pencere yok.
- [ ] Çatıda en az iki ekipman ya da biçim ögesi var; ekipman parapetin içinde.
- [ ] Pencere köşeye, boru pencereye binmiyor.
- [ ] Tipin üç "imza" işareti 1x yakınlaştırmada görülüyor.
- [ ] Gerçek marka, bayrak, yazı, portre yok.

## 8. Emin olunmayan noktalar

- Tip başına verilen genişlik, pencere oranı, balkon derinliği gibi ölçülerin çoğu kaynaklarda sayı olarak bulunamadı; çizim için önerilen tipik değerlerdir.
- Cumba ve pencere oranları için Türkçe kaynaklarda sayısal veri çıkmadı.
- A21'de "Sakız tipi iki katlı, yan yana cumbalı ev" bilgisi kaynaktan; ölçü, kapı ve renk ayrıntıları öneridir.
- Ada köşkü (V4) ve Ege taş evi (V3) renkleri kaynakla doğrulanmadı.
- Haussmann kat yükseklikleri ve izin verilen toplam yükseklik kaynaktan kaynağa değişiyor; ikincil sitelere dayanıyor.
- Klima, su deposu, çanak ve baca ölçüleri kaynaktan değil, tipik değerdir (yalnız güneş kolektörü ölçüsü üretici belgesinden).
- İmar yönetmeliği değerleri genel yönetmeliktendir; belediyeler farklı koyabilir. Burada yalnız oyunda inandırıcılık için kullanılır.
- 1 m = 8 piksel ölçeği kapı ve insan boyundan çıkarıldı; iç mekânların karo ölçüsü bundan farklı davranıyor olabilir.
- Yeni renk rampaları gece/akşam kaydırmasıyla ekranda denenmedi.

## 9. Kaynaklar

Yönetmelik ve planlama

- [Planlı Alanlar İmar Yönetmeliği, güncel metin (PDF, alomaliye)](https://www.alomaliye.com/wp-content/uploads/2017/07/planli-alanlar-01-07-2026.pdf)
- [Planlı Alanlar İmar Yönetmeliği, tanımlar](https://www.alomaliye.com/2017/07/03/planli-alanlar-imar-yonetmeligi/)
- [Planlı Alanlar İmar Yönetmeliği, Resmî Gazete 2018](https://www.resmigazete.gov.tr/eskiler/2018/06/20180608-4.htm)
- [Blok nizam nedir (emlakkulisi)](https://emlakkulisi.com/blok-nizam-nedir/787316)
- [Mersin Büyükşehir imar yönetmeliği (lexpera)](https://www.lexpera.com.tr/mevzuat/yonetmelikler/mersin-buyuksehir-belediyesi-imar-yonetmeligi-1)
- [NYC Landmarks sözlüğü](https://home4.nyc.gov/site/lpc/about/glossary.page)

Türkiye

- [İzmir Karşıyaka apartmanları 1965 – 1980 (İTÜ A|Z)](https://www.az.itu.edu.tr/jfa/article/download/348/327/473)
- [Bağdat Caddesi apartmanlarında çiçeklikler (DergiPark)](https://dergipark.org.tr/en/download/article-file/2352228)
- [Kadıköy 1960 – 80 balkon korkulukları (DergiPark)](https://dergipark.org.tr/tr/download/article-file/2515390)
- [Cihangir art deco apartmanları (gzt)](https://www.gzt.com/arkitekt/cihangir-mahallesindeki-art-deco-konutlar-3713554)
- [İstanbul art deco cephe ve motif analizi (İTÜ)](https://polen.itu.edu.tr/entities/publication/3b6188e6-c274-456a-9226-788e836f6066)
- [Safranbolu evleri (Kültür ve Turizm Bakanlığı)](https://ktb.gov.tr/EN-113772/safranbolu-houses.html)
- [Safranbolu çatkı yapımı](https://ktb.gov.tr/EN-98776/framework-construction-of-safranbolu-houses.html)
- [Bodrum'da beyaz ve mavi (Hürriyet Daily News)](https://hurriyetdailynews.com/bodrums-white-against-insects-blue-against-the-evil-eye-117393)
- [Bodrum evleri (SALT Araştırma)](https://archives.saltresearch.org/handle/123456789/69996)
- [Büyükada ahşap evleri üzerine makale (DergiPark)](https://dergipark.org.tr/en/download/article-file/1773232)
- [Baymak güneş kolektörleri broşürü](https://www.baymak.com.tr/media/6522/baymak-gunes-kolektorleri-brosur-2024.pdf)
- [Bosch güneş kolektörü belgesi](https://docs.bosch-homecomfort.com/download/pdf/file/63029799)

Avrupa

- [Haussmann yapısı nasıl tanınır](https://parispropertygroup.com/news/paris-architecture-how-to-spot-a-hausmannian-building/)
- [Haussmann balkonları (Paris ZigZag)](https://www.pariszigzag.fr/insolite/histoire-insolite-paris/balcons-filants-immeubles-haussmanniens-paris/)
- [Viyana geç Gründerzeit kataloğu (TU Wien)](https://denkmalpflege.tuwien.ac.at/wp-content/uploads/2015/05/Katalog_Sp%C3%A4tgr%C3%BCnderzeit.pdf)
- [Viyana Zinshaus açıklaması](https://www.3si.at/en/apartment-building/)
- [Amsterdam alınlıkları](https://buffaloah.com/a/virtual/hol/amster/amstergables/index.html)
- [Amsterdam: alınlık ve kancalar (Fodor's)](https://www.fodors.com/world/europe/netherlands/amsterdam/experiences/amsterdam-architecture-gables-and-hooks-83465890)
- [İngiltere teras evleri (Wikipedia)](https://en.wikipedia.org/wiki/Terraced_houses_in_the_United_Kingdom)
- [Mimari terimler sözlüğü (Wandsworth)](https://www.wandsworth.gov.uk/media/1549/glossary_of_architectural_and_building_terms.pdf)
- [Norveç evlerinin renkleri](https://www.lifeinnorway.net/norwegian-houses-painted-red-yellow-white/)
- [Portofino'nun boyalı evleri](https://italysegreta.com/portofinos-painted-houses/)
- [Ligurya'da boyanmış pencereler](https://www.immobiliare.it/news/en/real-estate-market/houses-villas-and-apartment-buildings/why-are-some-windows-in-liguria-painted-onto-building-facades-338903/)
- [Lizbon çinileri](https://grandeflanerie.com/lisbontilesstory/)
- [Atina polikatoikia (Bloomberg)](https://www.bloomberg.com/news/features/2020-07-15/the-design-history-of-athens-iconic-apartments)
- [Polykatoikia (Wikipedia)](https://www.wikipedia.org/wiki/Polykatoikia)
- [Eixample (Wikipedia)](https://www.wikipedia.org/wiki/Eixample)
- [Eixample'da galeri (Divisare)](https://divisare.com/projects/341627-bonell-doriga-galeria-in-eixample)
- [Kiklad mimarisi](https://travelaway.me/cycladic-architecture/)
- [WBS 70 (Wikipedia)](https://en.wikipedia.org/wiki/WBS_70)
- [Hruşçevka serileri (novostroy, Rusça)](https://www.novostroy.ru/house-type/hruschevki/)

Modern, Amerika, Asya

- [Tel Aviv Beyaz Şehir (belediye belgesi)](https://www.tel-aviv.gov.il/en/contactus/Documents/%E2%80%9CThe%20White%20City%E2%80%9D%20of%20Tel%20Aviv-Ya%20fo.pdf)
- [Tel Aviv'de 10 Bauhaus konutu (Dezeen)](https://www.dezeen.com/2016/08/24/10-tel-aviv-best-examples-bauhaus-residential-architecture/amp/)
- [Barbican (ArchDaily)](https://archdaily.com/790453/ad-classics-barbican-estate-london-chamberlin-powell-bon)
- [Unité d'Habitation (Dezeen)](https://www.dezeen.com/?p=544427)
- [NYC sıra ev üslupları (Brownstoner)](https://www.brownstoner.com/wp-content/uploads/2016/04/Rowhouse-Styles-.pdf)
- [Cartagena sömürge mimarisi](https://www.nomadotravel.app/en/guides/cartagena-colonial-architecture-guide)
- [Valparaíso mimari rehberi (ArchDaily)](https://www.archdaily.com/946485/valparaiso-architecture-guide-places-to-visit-in-chiles-jewel-of-the-pacific/)
- [Japonya'da "apart" ve "mansion"](https://japanese-wiki-corpus.github.io/building/Apart%20%28Apartment%29.html)
- [Japon konutu (MLIT)](https://www.mlit.go.jp/jutakukentiku/house/content/english.pdf)
- [Hiroşima balkon ve görünüm rehberi (Japonca)](https://www.city.hiroshima.lg.jp/_res/projects/default_project/_page_/001/015/593/168382.pdf)
- [Engawa (Wikipedia)](https://en.wikipedia.org/wiki/Engawa)

Ev tipleri ve eleman ayrıntıları

- [Craftsman/bungalov üslubu (Pennsylvania)](https://www.phmc.state.pa.us/portal/communities/architecture/styles/bungalow.html)
- [Chalet, lodge, bungalov (Old House Online)](https://www.oldhouseonline.com/house-tours/chalet-lodge-bungalow)
- [Tudor revival (Cincinnati)](https://www.cincinnati-oh.gov/buildings/historic-conservation-old/major-architectural-styles/tudor-revival-1910-to-1940/)
- [Spanish revival ögeleri (Houzz)](https://www.houzz.com/magazine/9-architectural-elements-of-spanish-revival-style-stsetivw-vs~275035)
- [Çatı biçimleri (This Old House)](https://www.thisoldhouse.com/roofing/roof-shapes)
- [Korniş dönüşü (Fine Homebuilding)](https://www.finehomebuilding.com/project-guides/siding-exterior-trim/two-styles-of-cornice-return)
- [Balkon türleri (Wikipedia)](https://en.wikipedia.org/wiki/Balcony)
- [Kepenk türleri (Designing Buildings)](https://www.designingbuildings.co.uk/wiki/Types_of_shutters)

Piksel art ve oyun geliştirme

- [SLYNYRD: izometrik piksel art](https://www.slynyrd.com/blog/2022/11/28/pixelblog-41-isometric-pixel-art)
- [SLYNYRD: şehir manzaraları](https://www.slynyrd.com/blog/2019/2/23/pixelblog-14-cityscapes)
- [İzometrik piksel ev öğreticisi (Envato Tuts+)](https://design.tutsplus.com/tutorials/create-an-isometric-pixel-art-house-in-adobe-photoshop--cms-22088)
- [Retro bina karoları](https://videlais.com/category/design/page/12/)
- [Piksel art yapılar ve ölçüler](https://blakecrosley.com/de/blog/pixel-art-structures-on-iphone)
- [Renk rampaları (Pixel Joint)](https://pixeljoint.com/forum/forum_posts.asp?TID=15138)
- [Townscaper nasıl çalışır (Game Developer)](https://www.gamedeveloper.com/game-platforms/how-townscaper-works-a-story-four-games-in-the-making)
- [Shape grammar ile yapı üretimi (GameDev.net)](https://gamedev.net/tutorials/programming/engines-and-middleware/procedural-modeling-of-buildings-with-shape-grammars-r4596)
- [OpenTTD grafik değiştirme notları](https://wiki.openttd.org/en/Archive/Community/Graphics%20Replacement)
