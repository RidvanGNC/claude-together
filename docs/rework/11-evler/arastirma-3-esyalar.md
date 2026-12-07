# Araştırma 3: Ev eşyaları, donatılar ve yüzeyler

Bu belge, bir çizerin web'e bakmadan daire ve apartman girişi eşyalarını, döşemeleri, duvarları, pencere ve kapıları çizebilmesi içindir.
Ölçüler santimetredir (metre = cm / 100). `(g)` işareti: genel bilgi, bu araştırmada bir kaynakla doğrulanamadı.

## 0. Önce okunacaklar

### 0.1 Ölçek: şu anki kök hata

Koddan okunan durum (`HomeInterior.cs`, `WorldArt.HomeThings.cs`, `People/Model/Body.cs`):

- Eşyaların ayak izi "1 karo = yaklaşık 1 m" gibi kurulmuş (çift yatak 1,5 x 2,0 karo, küvet 1,7 karo).
- Eşya yükseklikleri de buna yakın (duvar 52, dolap 36, buzdolabı 34, tezgâh 15 birim).
- İnsan ise yetişkin erkekte yaklaşık **14,3 birim** boyunda; koltuk 17, tezgâh 15 birim. İnsan koltuktan kısa kalıyor.

"Koltuktaki kişi koltuğun üstünde duruyor gibi" şikâyetinin ana nedenlerinden biri budur (diğeri derinlik sırası, bkz. 0.4).

**Önerilen tek ölçek (ev içleri):**

| Yön | Kural |
| --- | --- |
| Yatay | 1 karo = 100 cm = 24 dünya birimi. Karo cinsinden ayak izi = cm / 100 |
| Dikey | 1 z birimi = 5 cm. z = cm / 5 |
| İnsan | Ev içinde figür **yaklaşık 2,45 kat** büyütülür: erkek 14,3 x 2,45 = 35 birim = 175 cm; omuz 4,2 x 2,45 = 10,3 birim = 43 cm (yatayda da tutuyor). Çocuk 11 x 2,2 = 24 birim = 120 cm |

Bu ölçekte mevcut duvar (52) tam 2,60 m eder. Figürü büyütmek istenmezse tek alternatif bütün eşyayı insana indirmektir (z = cm / 12, dolap 18 birim); o durumda aşağıdaki ayrıntıların çoğu çizilemez. Karar planlayıcınındır; bu belgedeki `z` değerleri z = cm / 5 ile verilmiştir.

Hızlı çevrim: 10 cm = 2; 45 = 9; 60 = 12; 75 = 15; 90 = 18; 120 = 24; 180 = 36; 210 = 42; 260 = 52.

En küçük çizilebilen ayrıntı 1 birimdir (dikeyde 5 cm, yatayda 4 cm). Kulp, dikiş, musluk gibi parçalar gerçekten büyük, en az 1 birim çizilir.

### 0.2 Yön sözleşmesi

- Ekran: `x = (i - j) * 24`, `y = (i + j) * 12 - z`. Görünen yüzler: üst, **+i** (sağ alta bakan), **+j** (sol alta bakan). -i ve -j yüzleri hiç görünmez.
- Uzak duvarlar: kuzey (j = 0) ve batı (i = 0). Kuzeye dayanan eşya +j'ye, batıya dayanan +i'ye bakar.
- Her eşya **yerel eksende** kurulsun: `u` = genişlik (önden bakınca soldan sağa), `v` = derinlik (0 = arka, D = ön), `z` = yükseklik. `RayScene.Xf` ile dört yöne (+i, -i, +j, -j) döndürülür. Figürler zaten böyle dönüyor; eşya için de aynı yol kullanılmalı. Yön, ayak izinin en/boy oranından tahmin edilmez; `RoomThing`'de açık bir `Facing` alanı olur.
- Her eşyanın dört görünüşü vardır: **ön** görünüyorsa kapak, kulp, ekran, kapı; **arka** görünüyorsa düz arkalık paneli, dikiş, kablo, ayaklar; **yan** görünüyorsa yan panel profili (kol şekli, süpürgelik girintisi, derinlik).
- Ön ayrıntı iki yüze birden çizilmez (mevcut gardıropta hem +i hem +j yüzünde kapak çizgisi var; bu yüzden yönü okunmuyor).

### 0.3 Gölgeleme (bütün parçalar için)

- Tek ışık: üst en açık, bir yan orta, öteki yan koyu. Aynı rampanın tonları kullanılır (`RMat.Of(ramp, bias)`).
- Her eşyada en az 3 değer katmanı: gövde, kabartma (kapak, minder: 0,5-1 birim dışarı, bias +1), girinti (derz, baza, kulp altı: bias -1).
- Zemine temas: `s.Shadow`. Ayaklı eşyada ayakların arasından zemin görünmeli.
- Komşu iki eşya aynı rampa ve tonda olmaz (silüet kaybolur). Yumuşak "çepeçevre koyu halka" gölgelemesinden kaçınılır; kontur yalnızca dış siluette.

### 0.4 Oturma, yatma, su

**Oturma:** eşya tek kutu olarak değil, ayrı `RoomThing` parçaları olarak verilir: `Taban+minder`, `Arkalık`, `SolKol`, `SağKol`. Her biri kendi kutusuyla derinlik sıralanır.
- Kişinin kalçası minder üst yüzüne oturur: `lift = minderZ - figürOturmaYüksekliği` (2,45 kat figürde `b.Seat` yaklaşık 7,7; minder 9; lift yaklaşık 1-2).
- Koltuk izleyiciye sırtını dönüyorsa arkalık kişinin **önüne** sıralanır (baş ve omuz arkalığın üstünden görünür). İzleyiciye bakıyorsa arkalık kişinin arkasındadır.
- Yakın taraftaki kol her durumda kişinin önündedir.
- Oturma noktası kutunun içindedir, yaklaşma noktası ön yüzün 40-50 cm ilerisindedir.

**Yatma:** baş yastıkta, yastık başlık ucunda. Yatış vektörü ayaktan başa doğru = yatağın merkezinden başlığa doğru. Yorgan, kişinin üstüne çizilen **ayrı bir parçadır** (göğüsten ayağa, kişiden 1-2 birim yüksek hafif tümsek). Yorgan açıkken ayak ucunda katlı durur.

**Su:** küvet, lavabo, evye, duş **boşken susuzdur**.
- Boş küvet/lavabo: kenar (White 3), iç duvarlar bir ton koyu (White 1), taban White 2, bir uçta 1 birimlik gider (Steel 1), altında taşma deliği. Glass/Water rampası kullanılmaz.
- Su yalnızca kullanan biri varken ya da musluk akarken çizilir: iç kenarın 2 birim altında Water 2-3, 2-3 hareketli parlak piksel; akışta musluktan 1 piksel dikey çizgi.
- Ayna ve cam: Glass 3 zemin + iki ince çapraz White 3 şerit. Düz mavi dikdörtgen su gibi okunur.

### 0.5 Yerleşim kuralları (test edilebilir)

1. **Pencere kuralı:** bir eşya pencerenin olduğu duvara dayanıyor, yatayda pencereyle çakışıyor ve `eşya.Z1 > pencere.Z0` ise yerleştirilemez. Pencere önüne yalnızca denizlikten alçak şeyler gelir (koltuk arkalığı en fazla denizlik kadar, radyatör, çalışma masası, şifonyer altı boşsa sehpa). Gardırop, kitaplık, buzdolabı, üst dolap asla.
2. **Balkon kapısı ve iç kapı:** önünde kapı genişliği x 90 cm boş alan; kanat açılma yayı boş.
3. Yürüme yolu en az 60 cm (rahat 75-90).
4. Gardırop, kitaplık, TV ünitesi, mutfak dolabı, buzdolabı, yatak başlığı, klozet, lavabo: **arkası duvarda**.
5. Gardırop kapağı önünde 60-90 cm, sürgülüde 50 cm boş.
6. Yatak: en az bir uzun kenarda 60 cm (çiftte iki yanda); ayak ucu ya da yan, kapıdan geçişi kesmez.
7. Sehpa koltuğa 35-45 cm; yan sehpa koltuk koluna 5-10 cm, yüksekliği kol yüksekliği artı eksi 5 cm.
8. TV oturma yerinin tam karşısında; 55 inç için 2,1-2,7 m (küçük odada en az 1,7 m); pencerenin önünde değil.
9. Klozet: iki yanda 20 cm, önde 60 cm. Lavabo önünde 55 cm. Küvet boyunca 90 x 75 cm boş alan.
10. Ocak: pencere altında ve kapı dibinde olmaz; buzdolabının hemen yanında olmaz (araya en az 30 cm tezgâh) (g). Davlumbaz ocağın tam üstünde.
11. Radyatör pencere altında; önüne en az 10-15 cm boşlukla alçak eşya.
12. Halı koltuk ön ayaklarının altına en az 10 cm girer; duvarla arasında 30-45 cm zemin görünür.

## 1. Stil aileleri

Her daireye tohumdan **bir ana stil** verilir; bütün eşyaları o aileden seçilir, en fazla 1-2 "miras" parça (ör. İskandinav salonda klasik berjer) karışır. Her eşyanın en az 3 biçimi + 3 renk seçeneği olmalı.

| Stil | Biçim | Ayak / kulp | Renk (rampa, ton) | Desen |
| --- | --- | --- | --- | --- |
| Modern | Düz kenar, alçak, kalın kol yok ya da kutu kol | Gizli ayak (girintili baza), kulpsuz ya da uzun ince çelik | Slate 1-2, White 2-3, Dark 3, tek vurgu Orange 2 | Düz, tek renk blok |
| Klasik | Kıvrık kol, kapitone, silmeli kapak, taç | Tornalı koyu ahşap ayak, pirinç (Yellow 2) topuz | Wood 0-1, Terra 0-1, Cream 2, Green 0 | Damask, ince çizgi |
| İskandinav | İnce kollu, hafif, yuvarlatılmış köşe | Konik açık ahşap ayak (Wood 3 / Sand 1) | White 3, Cream 3, Sand 2, Stone 3, vurgu Sea 3 ya da Terra 3 | Ekose, iri nokta, düz keten |
| Retro (1960-80 salonu) | Alçak, ince arkalık, açık ahşap kol, vitrin/büfe, formika | Dışa açılı konik ayak, uçta çelik pabuç | Orange 1-2, Yellow 1, Green 0, Wood 2, Terra 2 | Daire, dalga, dantel örtü (beyaz küçük kare noktalar) |
| Anadolu / geleneksel | Sedir, minder, yastık dizisi, ahşap dolap nişi, bakır tepsi | Kısa kalın ahşap ayak ya da ayaksız; ahşap mandal, demir halka | Terra 1-2, Red 1, Blue 0, Cream 1, Wood 1; bakır Orange 1 + Yellow 3 parıltı | Kilim: basamaklı baklava, koçboynuzu, göz, su yolu bordür |
| Genç / çocuk | Yuvarlak köşe, kutu raf, renkli kapak | Büyük renkli yuvarlak kulp | White 3 + iki canlı (Blue 2, Yellow 2, Red 2, Green 2) | Yıldız, bulut, çizgi, harfsiz posterler |

Geleneksel Türk odasında oturma ve depolama duvarlar boyunca sabittir (sedir, dolap, raf), odanın ortası boş kalır; ahşap çoğunlukla boyasız bırakılır. Anadolu stilinde yerleşim de böyle yapılmalı.

## 2. Salon

Her tabloda "iz" = genişlik x derinlik (karo), "z" = üst yükseklik (birim).

### 2.1 Kanepe (ikili, üçlü, L)

| Tip | Genişlik x derinlik x yükseklik (cm) | İz | z |
| --- | --- | --- | --- |
| İkili | 150-180 x 85-95 x 75-90 | 1,65 x 0,9 | 17 |
| Üçlü | 200-230 x 90-95 x 76-85 | 2,15 x 0,9 | 17 |
| L köşe | 230-300 x 85-95, şezlong kolu 150-180 uzun | 2,6 x 0,9 + 0,9 x 0,7 ek | 16 |

Oturma yüzeyi 41-46 cm (z 9); oturma derinliği 53-60 cm (0,55 karo); kol üstü 60-66 cm (z 12-13); arkalık üstü 80-90 cm (z 17); kol genişliği 10-25 cm; ayak 5-15 cm (z 1-3).

**Tanıtan parçalar:** ayaklar, baza kirişi, **kişi sayısı kadar** ayrı oturma minderi (aralarında 1 birim koyu derz), minder ön kenarında açık "biye" çizgisi, ayrı sırt minderleri (arkalıktan 1 birim öne, üstleri hafif düzensiz), iki kol, 1-2 kırlent (farklı renk, köşesi eğik).

- **Ön:** ayaklar, baza, minder ön yüzleri, sırt minderleri, kol ön uçları (şekli stil belirler).
- **Arka:** tek düz döşemelik yüz; üst kenarda dikiş çizgisi, altta ayaklar; kırlent görünmez, sırt minderlerinin yalnız tepesi 1 birim taşar.
- **Yan:** kolun yan profili (kare, yuvarlak ya da alçak), arkalığın kola göre yükselişi, ön ve arka ayak.
- **L:** kısa kol (şezlong) ayrı `RoomThing`; köşe minderi kare; şezlong ucunda kol yok.

**Biçimler:**
1. Modern kutu kol: kol düz, 15 cm, arkalıkla köşeli; ayak gizli.
2. Chesterfield (klasik): kol ve arkalık **aynı yükseklik**, ikisi de dışa kıvrık; arkalıkta baklava düzeninde kapitone düğmeleri (1 piksellik koyu noktalar, çapraz sıra); deri: Wood 0 / Red 0 / Green 0.
3. İngiliz kıvrık kol (klasik): yüksek arkalık, alçak yuvarlak kol, tornalı ayak.
4. Camelback (klasik): arkalık üst çizgisi ortada kambur (3 basamaklı yükselti).
5. İskandinav: ince kol (8-10 cm), 15 cm konik ahşap ayak, Stone 3 / Cream 2 / Sea 3.
6. Retro: açık ahşap kol (kolun üstü ince Wood 2 tahta, altı boş), dışa açılı ayak, Orange / Yellow / Green; kolda dantel örtü.
7. Anadolu sedir: duvar boyunca 70-90 derin, 35-45 yüksek (g) ahşap seki, üstünde ince döşek, kilim örtü, sırtta duvara dayalı **4-6 kare yastık dizisi**, önde saçak/dantel etek. Kol yok, uçlarda silindir yastık. Köşe dönebilir (L).
8. Genç: yekpare köpük blok (çekyat), kol yok, düz sırt.

### 2.2 Berjer / tekli koltuk

70-85 x 70-90 x 90-110 cm (iz 0,75 x 0,8; z 20); oturma 42-45 (z 9); kol 60-65.

Parçalar: yüksek arkalık, klasikte iki "kulak" (arkalık üstünde öne dönen yan kanat, 2 birim), kol, tek kalın minder, 4 ayak, bel yastığı.

Ön/arka/yan: kanepe kuralıyla aynı; yandan kulak + kol + eğik arka ayak okunur.

Biçimler: kulaklı klasik (Green 0, kapitone); İskandinav ahşap iskelet (kol açık, minder iki ayrı yastık); retro kabuk (yuvarlak sırt, tek orta ayak ya da 4 açılı ayak, Orange 2); puflu modern (önünde 45 x 45 x 40 puf); çocuk armut puf (Sphere + basık, Blue 2 / Red 2).

### 2.3 Orta sehpa ve yan sehpa

- Orta: 90-120 x 50-60 x 40-45 cm (iz 1,05 x 0,55; z 8-9). Üstü koltuk minderinden 2-10 cm alçak. Uzunluk kanepenin yaklaşık 2/3'ü.
- Yan: 40-55 x 40-55 x 50-60 cm (iz 0,45 x 0,45; z 11).

Parçalar: tabla (1-1,5 birim), tabla altı kayıt, 4 ayak ya da orta ayak, alt raf, üstünde dergi/kumanda/bardak/vazo (en fazla 2 nesne).

Biçimler: modern beyaz kutu; cam tabla + çelik ayak (altı görünür); İskandinav yuvarlak, 3 konik ayak; retro böbrek biçimli; klasik oymalı, kıvrık ayak; Anadolu yer sofrası/bakır sini (yuvarlak, z 5, ahşap kafes altlık, çay tepsisi); zigon sehpa takımı (iç içe 3 boy).

### 2.4 TV ünitesi ve TV

- Ünite: 150-200 x 40-45 x 45-60 cm (iz 1,7 x 0,45; z 10-11).
- 55 inç ekran: 122 x 68 cm (genişlik 1,2 karo, yükseklik 14 birim), kalınlık 1 birim. Ekran merkezi yerden 100-120 cm (z 20-24); ünite üstünde z 11'den z 25'e.

Parçalar: 3 göz (iki yanda kapak, ortada açık raf + cihaz, 1 piksel ışık), kısa ayak ya da askı, TV ince koyu çerçeve, alt ortada marka **olmayan** tek LED, ince ayak; kapalıyken Dark 1 + çapraz Dark 3 yansıma, açıkken `RMat.Lamp` ve değişen 3-4 renk blok.

- **Arka** (oda ortasındaysa): TV arkası düz Dark 2 + havalandırma çizgileri + kablo; ünite arkası düz panel.
- **Yan:** TV 1 birimlik ince profil.

Biçimler: modern alçak asma (altı boş, duvara monteli TV); İskandinav ahşap çubuk kapaklı, konik ayak; klasik vitrinli üniteli duvar (iki yanda camlı yüksek dolap; pencere kuralına dikkat); retro tüplü TV (derin kasa 50 cm, yuvarlatılmış ekran, 2 düğme, üstünde dantel + biblo); genç (oyun konsolu kutusu, hoparlörler).

### 2.5 Kitaplık, büfe/vitrin

- Kitaplık: 60-100 x 28-35 x 180-200 cm (iz 0,8 x 0,32; z 38). Raf aralığı 30-35 cm (6-7 birim), 5 göz.
- Vitrin/büfe: 120-180 x 40-45 x 180-200; alt kısım kapaklı (z 16), üst kısım camlı.

Parçalar: yan dikmeler (1 birim), taç/üst tabla, alt baza (süpürgelik girintisi), raflar, kitaplar farklı boy/renk (birkaçı yatık, biri eğik), biblo, kutu, küçük saksı; boş yer bırakılır.

- **Ön:** açık raflar. **Arka:** düz panel. **Yan:** düz yan tahta, raf görünmez.

Biçimler: açık merdiven raf (yukarı doğru sığlaşır); kutu-kare ızgara (4x4 göz, bazısında sepet); klasik camlı kitaplık (cam kapak + pirinç topuz + taç); retro vitrin (sürgü camlı, içinde fincan takımı, altı ahşap kapak); Anadolu duvar nişi/sergen (duvar boyunca z 36'da ahşap raf, üstünde bakır sahan ve testi); çocuk (ev biçimli, üstü çatı üçgeni).

### 2.6 Lambader

Yükseklik 150-180 cm (z 32-36), taban çapı 25-35, abajur çapı 35-45 (0,4 karo). Parçalar: ağır disk taban, ince gövde, abajur (kesik koni), altından görünen sıcak ışık (akşam `RMat.Lamp` + zeminde ışık havuzu).
Biçimler: düz direk + koni abajur; yaylı (yerden kavis çizip sehpa üstüne sarkan yarım küre); üç ayaklı ahşap + silindir abajur; klasik tornalı pirinç + saçaklı abajur; torşer (yukarı bakan çanak); masa lambası (z üstüne 9-12 birim) komodin ve yan sehpa için.

### 2.7 Halı ve kilim (zemine çizilir)

Boylar: 120 x 170, 160 x 230, 200 x 290, 240 x 330 cm; yolluk 80 x 200-300; paspas 45 x 70.
Parçalar: dış kenar, bordür (1-3 şerit), zemin alanı, göbek ya da desen tekrarı, iki kısa kenarda saçak (1 birimlik aralıklı açık pikseller).
Biçimler: düz tüylü (rastgele %8 piksel bir ton açık); modern geometrik blok; İskandinav baklava ağ (Cream üstüne Dark); retro iç içe daire/yay; **Anadolu kilimi**: 2 bordür (dışta "su yolu" zikzak, içte küçük kare dizisi), zeminde 1-3 basamaklı baklava göbek, göbek içinde göz (4'e bölünmüş küçük baklava), köşelerde koçboynuzu (T'nin iki ucu içe kıvrık), Red 1 + Blue 0 + Cream 2 + Yellow 1; klasik göbekli halı (oval göbek + çeyrek köşeler); çocuk (yol haritası, yuvarlak, yıldız).

### 2.8 Saksı bitkileri

| Bitki | Boy (cm) | z | Silüet |
| --- | --- | --- | --- |
| Deve tabanı (monstera) | 90-150 | 18-30 | İri yürek yapraklar, yarıklı (yaprakta 1-2 piksel boşluk), farklı yönlere saplar |
| Paşa kılıcı | 50-90 | 10-18 | Dik, sivri, 6-9 yaprak, sarı kenar çizgisi |
| Kauçuk | 120-180 | 24-36 | Tek-iki gövde, oval koyu parlak yaprak (Pine 1-2) |
| Salon palmiyesi | 100-170 | 20-34 | İnce gövde, yay çizen tüylü yapraklar |
| Sarkan (salon sarmaşığı) | raf/askı | | Aşağı akan küçük yürek yaprak dizisi |
| Kaktüs / sukulent | 10-40 | 2-8 | Pencere denizliği, raf |
| Sardunya | 25-35 | 5-7 | Kırmızı top çiçekler; denizlik ve balkon |

Saksı çapı 25-45 cm (0,3-0,4 karo), yüksekliği 25-40 (z 5-8). Parçalar: tabak, saksı gövdesi (aşağı daralan), ağız bandı, toprak (Wood 0), gövde, yaprak. Saksı çeşitleri: Terra, beyaz seramik, hasır sepet (çapraz çizgi), bakır, konik ayaklı. Yapraklar `Sphere` yığını yerine ayrı küçük yassı parçalar olarak, 3 yeşil tonla.

## 3. Yatak odası ve çocuk odası

### 3.1 Yataklar

| Tip | Yatak (cm) | İz (karkasla) | Yatma yüzeyi z | Başlık z |
| --- | --- | --- | --- | --- |
| Çift | 160 x 200 (140, 180 de) | 1,7 x 2,1 | 10-12 (50-60 cm) | 20-26 |
| Tek | 90 x 200 (100, 120) | 1,0 x 2,1 | 9-11 | 18-22 |
| Çocuk | 80 x 180 / 90 x 190 | 0,9 x 1,9 | 8-9 | 16 |
| Ranza (g) | 90 x 200 iki kat | 1,05 x 2,1 | alt 8, üst 28-30 | toplam 32-35 |
| Beşik (g) | 60 x 120 | 0,7 x 1,3 | 8-10 | korkuluk 18-20 |

Parçalar: 4 ayak ya da baza, yan tabla, yatak (yan yüzünde dikiş/fitil çizgisi), çarşaf, **başlık**, alçak ayak tahtası, yastık (çiftte 2, ortası hafif çökük), yorgan/nevresim (üst kenarda ters kıvrım şeridi, yanlarda sarkma 3-4 birim), ayak ucunda katlı battaniye.

- **Ön (ayak ucu):** ayak tahtası, yorganın sarkan ucu, geride yastıklar ve başlık.
- **Arka (başlık tarafı):** başlığın düz arka yüzü; yatak başlığın üstünden görünür.
- **Yan:** başlık yüksek, ayak tahtası alçak, aradaki yan tabla + sarkan yorgan + ayaklar. Yön en çok bu profilden okunur.

Biçimler: modern alçak platform + geniş döşemeli başlık (dikey dikişli); klasik kapitone başlık ya da oymalı ahşap, topuzlu 4 köşe direği; İskandinav çıtalı açık ahşap başlık; ferforje (dikey ince demirler + yaylı üst, pirinç topuz); retro dolaplı başlık (raflı); Anadolu **yer yatağı** + yüklük (duvar dolabında katlı yorgan istifi, önünde perde), el işi yorgan: iri baklava dikiş; çocuk araba/ev çerçeveli.

**Ranza:** 4 dikme, üst katta en az 3 yanda korkuluk (yatak üstünden 3-4 birim), kısa kenarda 3-4 basamaklı merdiven (basamak aralığı 5-6 birim), alt katta perde ya da okuma lambası seçeneği. Biçimler: çam ahşap, boyalı metal boru, altı çalışma masalı yüksek yatak. Ranza pencere önüne konmaz.

**Beşik:** dört yanda dikey çıtalar (aralarından arkası görünür), üstte kalın küpeşte, ince yatak, mini yorgan, dönence (direk + 3 renkli nokta). Biçimler: beyaz düz; ahşap sallanır (altı yaylı); hasır sepet beşik; geleneksel boyalı ahşap beşik (üstünde tutma çubuğu ve örtü).

### 3.2 Komodin

40-55 x 35-45 x 45-60 cm (iz 0,45 x 0,4; z 10-12; yatak üstüne yakın). Parçalar: tabla (hafif taşkın), 1-3 çekmece (aralarında derz), kulp, ayak, üstünde abajur/saat/kitap/bardak. Biçimler: kapalı iki çekmece; İskandinav ince ayaklı tek çekmece + açık göz; klasik kıvrık ayak + oval pirinç kulp; asma kutu; yuvarlak tambur; çocuk renkli iki çekmece.

### 3.3 Gardırop

Derinlik 60 cm (sürgülüde 65); yükseklik 200-236 cm; genişlik: kapak başına 40-60, toplam 90-250. İz 1,6 x 0,6; z 40-46.

Ortak parçalar: baza (10 cm, 2 birim, içeri girintili), gövde, taç/üst tabla, kapak derzleri, kulp **yalnızca ön yüzde** ve 100-110 cm'de (z 20-22).

- **Kapaklı:** 2-6 kanat; kulplar derze yakın çift çift. Klasik: her kanatta kabartma pano, taç silmesi, orta kanatta boy aynası. Açılınca kanat öne döner, içeride askı borusu + 5-6 askılı giysi (renkli dar dikdörtgen) + üst raf.
- **Sürgülü:** 2-3 geniş panel, **biri öbürünün 1 birim önünde**; altta ve üstte ray çizgisi; kulp yerine panel kenarında dikey ince profil; bir panel ayna olabilir.
- **Açık:** metal ya da ahşap iskelet, askı borusu, görünen giysiler, altta ayakkabı rafı, yanda kutular. Anadolu karşılığı: yüklük (ahşap kapaklı gömme dolap, göbekli panolar, demir halka).

- **Arka:** düz kontrplak yüz. **Yan:** düz tek panel, kulp ve derz yok.
- Yerleşim: arkası duvarda, ön yüzü odaya; pencerenin önüne ve kapı yayına gelmez; tercihen penceresiz duvar ya da köşe.

### 3.4 Şifonyer, makyaj masası, ayna

- Şifonyer: 80-120 x 45-50 x 75-90 cm (iz 1,0 x 0,48; z 15-18); 3-5 çekmece sırası, her sırada 1 ya da 2 kulp.
- Üst ayna: 60-80 x 80-100, duvarda ya da şifonyer üstünde ayaklı (z 18-38).
- Makyaj masası: 90-120 x 45 x 75 (z 15) + tabure z 9; üstünde oval/yuvarlak ayna, küçük şişeler (1x2 piksel renkli).

Biçimler: modern kulpsuz (çekmece üstünde gölge oluğu); klasik bombeli ön + üç kanatlı ayna; İskandinav konik ayaklı + yuvarlak ayna; retro uzun alçak konsol; Anadolu çeyiz sandığı (kubbeli ya da düz kapak, metal köşelikler, kakma baklava).

### 3.5 Çalışma masası ve sandalye

- Masa: 100-140 x 60-70 x 73-76 cm (iz 1,2 x 0,65; z 15). Çocuk masası 46-71 cm (z 9-14).
- Sandalye oturma 45 (z 9), sırt üstü 85-100.

Parçalar: tabla, ayaklar ya da yan paneller, çekmece bloğu, arka perde panel, monitör/dizüstü, klavye, masa lambası (iki kollu), kalemlik, kitap istifi; duvarda mantar pano. Sandalye: döner tabanlı (5 kollu yıldız + teker + gaz piston + minder + bel destekli sırt) ya da 4 ayaklı ahşap.
- Kullanan kişi masaya **bakar**; monitör ekranı kişiye dönük (izleyici ekranın arkasını da görebilmeli).
Biçimler: modern beyaz + metal U ayak; İskandinav ahşap + eğik ayak; klasik yazı masası (iki yanda çekmece, yeşil örtülü tabla); genç oyuncu (koyu, ışık şeridi, yüksek sırtlı koltuk); katlanır duvar masası.

### 3.6 Oyuncak sandığı ve çocuk eşyaları

Sandık 70-90 x 40-45 x 40-50 cm (iz 0,8 x 0,42; z 9). Parçalar: gövde, hafif aralık kapak, menteşe, tutamak oyuğu, taşan oyuncak (top = Sphere, ayıcık = 3 küre, küp). Biçimler: boyalı ahşap; renkli kumaş kutu; hasır sepet; tekerlekli kutu. Ek: 3x3 renkli kutu rafı, sallanan at, küçük masa (z 10) + iki mini sandalye (z 6), halıda bloklar.

## 4. Mutfak ve yemek

### 4.1 Alt dolap ve tezgâh

Modül genişliği 30/40/60/80 cm; derinlik 60 (0,6 karo); tezgâh üstü 85-92 cm (z 18); tezgâh kalınlığı 3-4 cm (1 birim), öne 2 cm taşar; baza 10-11 cm (z 2), 5 cm içeri; tezgâh arkasında 5 cm süpürgelik.

Parçalar: baza, kapak ve çekmece cepheleri (üstte çekmece sırası + altta kapak), derzler, kulplar, tezgâh, arka süpürgelik, tezgâh üstü nesneler (kesme tahtası, bıçak bloğu, kavanoz, çaydanlık, kettle, ekmek kutusu).
- Mutfak **tek parça tezgâh çizgisi** olarak çizilir: modüller bitişik, aynı yükseklik, tek tabla. Ayrı ayrı kutular arasında boşluk bırakılmaz.
- Düzenler: tek duvar, L (köşe modülü kör kapaklı), karşılıklı, U, ada.
- **Arka** (ada/yarımada): düz panel + öne taşan tabla (tabure için 25-30 cm). **Yan:** yan panel + tezgâh profili + baza girintisi.

Kapak biçimleri: düz kapak (modern, kulpsuz gölge oluğu ya da uzun çelik kulp); shaker (1 birim çerçeve + içerlek orta pano); kabartma pano (klasik, pano dışa, pirinç topuz); retro formika (Yellow 3 / Sea 3 / Red 2 düz kapak, çelik bant kenar); Anadolu/kır (açık raf + kumaş etek perde, bakır kaplar); camlı kapak.
Tezgâh: beyaz mermer, granit (benekli Slate), ahşap (Wood 2), laminat gri.

### 4.2 Ocak, fırın, davlumbaz

- Ocak: 60 x 50 cm (90'lık da var), tezgâh üstünde 1 birim. 4 göz: **iki büyük iki küçük**, ızgara (artı biçimli koyu çubuk), önde 4-5 düğme. Cam ocakta düz siyah + 4 halka.
- Fırın: 60 x 60 cm ön yüz; tezgâh altında. Parçalar: kontrol paneli, düğmeler, yatay kulp, camlı kapak (çalışırken sıcak ışık), alt çekmece.
- Davlumbaz: genişlik 60-90 (ocakla aynı ya da geniş), ocaktan **65 cm** yukarıda (alt kenar z 31). Biçimler: piramit paslanmaz + bacaya giden kare boru; gömme (üst dolap altında ince şerit); klasik ahşap davlumbaz (geniş silme, raf).
- Solo (serbest) ocak: 50-60 genişlik, arka kapaklı cam; retro biçim.
- Kullanımdayken tencere/tava + buhar ya da mavi alev noktaları; boşta yok.

### 4.3 Evye

60-100 x 50 cm; 1 ya da 2 göz, yanda damlalık oluklu yüzey (paralel 1 birim çizgiler); batarya 25-35 cm yüksek (z 5-7), kuğu boyun, tek kol. Boşken içi Steel 1-2 + gider, **su yok**. Biçimler: paslanmaz tek/çift göz; beyaz seramik derin (çiftlik tipi, ön yüzü dolaptan görünür); granit koyu.

### 4.4 Buzdolabı

- Standart: 60 x 65 x 180-200 cm (iz 0,62 x 0,65; z 36-40).
- Gardırop tipi: 90 x 70 x 180 (iz 0,9 x 0,7).
Parçalar: üst/alt ya da yan yana iki kapı derzi, dikey kulplar (açılan tarafta), altta ızgara, ince gövde-kapı derzi (yandan kapı kalınlığı görünür), mıknatıs ve not kâğıdı, üstünde örtü/sepet.
- **Arka:** koyu ızgara. **Yan:** düz; yalnız önde 1 birimlik kapı çizgisi.
Biçimler: no-frost düz (dondurucu altta); retro yuvarlak köşeli (Sea 3 / Red 2 / Cream 3, büyük çelik kol); inox gardırop tipi (su sebili oyuğu); ankastre (dolap kapağıyla aynı).

### 4.5 Bulaşık makinesi ve çamaşır makinesi

- Bulaşık: 60 (dar 45) x 58-60 x 82-85 cm (z 17). Ankastrede tezgâh altında dolap kapağı gibi, üstte ince kontrol şeridi + 2 ışık.
- Çamaşır: 60 x 55-65 x 85 cm (iz 0,6 x 0,6; z 17). Parçalar: üstte deterjan çekmecesi (sol), program düğmesi (yuvarlak), mini ekran, ortada **yuvarlak** kapak (çelik halka + koyu cam; çalışırken içinde dönen renkli pikseller; boşta koyu, mavi ışık yok), altta filtre kapağı, 2 kısa ayak. Kare mavi pencere çizilmez.
Biçimler: beyaz; gri/inox; üstten yüklemeli dar (40 x 90); üstüne kurutucu istifli (z 34); banyoda dolap içinde.

### 4.6 Üst dolap

Alt kenar yerden 140-150 cm (z 28-30), yükseklik 70-90 (z 14-18), derinlik 30-35 (0,33 karo). Tezgâhla arası 55-60 cm fayans. Parçalar: kapaklar, kulp **alt kenarda**, altında ışık şeridi, bir-iki camlı kapak (içinde tabak/bardak), uçta açık raf. Pencere üzerine asılmaz. Ayrı `RoomThing`, `Z0 > 0`: altındaki kişi ve tezgâh doğru sıralanmalı. Kameraya yakın duvarlarda üst dolap çizilmez.

### 4.7 Yemek masaları ve sandalyeler

| Masa | cm | İz | z |
| --- | --- | --- | --- |
| 2 kişilik | 70-80 x 70-80 | 0,75 x 0,75 | 15 |
| 4 kişilik | 120 x 80 | 1,2 x 0,8 | 15 |
| 6 kişilik | 160-180 x 90 | 1,7 x 0,9 | 15 |
| Yuvarlak 4 | çap 90-110 | 1,0 | 15 |

Kişi başı kenar 60 cm; masa uçlarında 40 yeter. Sandalye 45 x 50 cm; oturma 45-46 (z 9); sırt üstü 81-90 (z 17); oturma ile tabla altı arası 25-30 cm. Sandalye çekmek için masa kenarından 75 cm boşluk.

Sandalye parçaları: 4 ayak (arkadakiler yukarı uzayıp sırtı taşır), oturak, sırt dikmeleri + 1-3 yatay lata. Sırt **dolu levha olmaz**; arasından arkası görünür. Sırt, oturanın arkasındaki tarafta, ayrı derinlik parçası.
Biçimler: ahşap yatay latalı; Windsor/tonet (dikey ince çubuklar, yuvarlak sırt); İskandinav kabuk + ahşap çivi ayak; metal-formika retro (krom ayak, renkli vinil); klasik döşemeli yüksek sırt; Anadolu hasır oturaklı kısa tabure; mama sandalyesi.
Masa biçimleri: 4 köşe ayak; orta ayak yuvarlak; formika kalın kenar bantlı; klasik tornalı ayak + dantel/kolalı örtü (tabladan 4 birim sarkan); muşamba kareli örtü.
Masa üstü: 4 amerikan servis, sürahi, ekmek sepeti, meyve; öğün yoksa yalnız vazo/meyvelik.

### 4.8 Ada ve bar tabureleri

| Yükseklik | Tezgâh | Tabure oturağı |
| --- | --- | --- |
| Tezgâh hizası | 90 cm (z 18) | 63-65 (z 13) |
| Bar | 105-110 (z 21-22) | 74-76 (z 15) |

Ada 120-200 x 80-100 cm; çevresinde 90-100 cm geçiş; tabure merkezleri arası 65-75 cm. Tabure parçaları: yuvarlak ya da kare oturak, 4 ayak ya da tek boru + disk taban, **ayak dayama halkası**. Biçimler: ahşap 4 ayak; krom tek ayak + deri; sırtlı döşemeli; traktör selesi metal.

## 5. Banyo

| Donatı | cm | İz | z | Not |
| --- | --- | --- | --- | --- |
| Küvet | 170 x 75 x 55-60 | 1,7 x 0,75 | 11-12 | uzun kenarı duvarda |
| Duş teknesi/kabin | 80 x 80 ya da 90 x 90; yere sıfır en az 100 x 120; cam 190-200 | 0,9 x 0,9 | tekne 2, cam 40 | köşeye |
| Klozet | 37-40 x 65-70; çanak üstü 41-45; rezervuar üstü 75-80 | 0,4 x 0,68 | oturak 9, depo 16 | rezervuar duvarda |
| Lavabo | 55-65 x 45; üst kenar 85-90 | 0,6 x 0,45 | 17-18 | |
| Aynalı dolap | 60-80 geniş, 15 derin; alt kenar 100-125, üst 200-220 (alt kenar lavabonun üstünde) | 0,7 x 0,15 | 23-42 | |
| Havlu askısı | 50-60 geniş, 120-130 yükseklikte | | 24-26 | |
| Havlupan | 50 x 80-120 | | 10-34 | |

**Küvet** parçaları: yuvarlatılmış dış kasa, geniş kenar (rim), iç çanak (bir uç eğimli), gider, taşma deliği, batarya + el duşu hortumu bir uçta, kenarda sabun/şişe, duş perdesi (halkalı, dikey kıvrımlar) ya da cam paravan, önünde paspas. Biçimler: gömme panelli (ön yüzü fayans); aslan ayaklı serbest (4 pirinç ayak, altı boş); modern oval serbest; kısa oturmalı (120 x 70).
**Duş kabini:** alçak tekne, ince metal çerçeve, yarı saydam cam (içindeki kişi görünür), sürgü kulpu, duvarda boru + tepe duşu (yuvarlak), niş şampuan. Biçimler: köşe kare; çeyrek daire; tek cam panel; perdeli.
**Klozet** parçaları: rezervuar (duvara dayalı, üstte basma düğmesi), daralan boyun/ayak, **oval** çanak, oturak + kapak (kapak açıkken rezervuara dayanır). Yanında kâğıtlık (z 13) ve fırça. Yandan profil: arkada yüksek depo, önde alçak oval; yön bundan okunur. Biçimler: ayrı rezervuarlı; yekpare modern; asma (altı boş) + gömme rezervuar düğme paneli; yüksek zincirli klasik; alaturka helâ taşı (zemine gömülü beyaz tekne, iki ayak basma yeri, musluk + ibrik).
**Lavabo:** çanak, gider, batarya arkada, sabunluk, diş fırçalığı; altında ayak/dolap/sifon borusu. Biçimler: ayaklı (kolon); dolaplı (2 kapak); tezgâh üstü çanak; asma ince; Anadolu bakır leğen + işlemeli havlu.
**Aynalı dolap:** 2-3 aynalı kanat (derz + yansıma şeridi), alt raf, üstte aplik. Biçimler: yuvarlak ayna + raf; oval pirinç çerçeve; ışıklı dikdörtgen.
**Havlu:** askıdan iki kat sarkan kumaş, alta yakın 1 birim kontrast şerit; ayrıca kancada bornoz, rafta rulo.
Ek: kirli sepeti (40 x 30 x 60), çöp kovası, gider ızgarası (zeminde), aspiratör ızgarası.

## 6. Antre ve küçük donatılar

| Eşya | cm | z | Parçalar | Biçimler |
| --- | --- | --- | --- | --- |
| Ayakkabılık | 60-100 x 17-35 x 80-120 | 16-24 | yatık açılan kapaklar ya da raflar, üstünde anahtar tabağı | devrilir kapaklı ince; açık raflı + minderli bank; panjur kapaklı; Anadolu seki altı pabuçluk (ahşap göz sırası) |
| Portmanto | 80-120 x 35-40 x 180-200 | 36-40 | askı kancaları (z 34), asılı mont/çanta/atkı, üst raf + şapka, alt oturak, ayna, şemsiyelik | duvar paneli + kanca; ayaklı ağaç askı; klasik aynalı dolaplı; çocuk renkli kanca |
| Boy aynası | 40-60 x 150-180 | 30-36 | çerçeve, yansıma şeridi, ayak ya da askı | yaslanmış ahşap; oval döner ayaklı; çerçevesiz; kemerli |
| Radyatör (panel) | yükseklik 60 (30-90), uzunluk 40-160, derinlik 10; yerden 15 | Z0 3, Z1 15 | dikey nervürler (2 birimde bir koyu çizgi), üst ızgara, vana, iki boru | panel beyaz; döküm dilimli (yuvarlak dilimler, ayaklı); dikey tasarım; üstü ahşap raflı kapak |
| Duvar saati | çap 25-40; merkez 180-210 | 36-42 | çerçeve, kadran, 12 yön noktası, akrep + yelkovan (gerçek saati gösterir) | sade yuvarlak; sarkaçlı ahşap; güneş ışınlı retro; kare modern; guguklu |
| Tablo | 30 x 40 - 100 x 70; merkez 145-155; koltuk arkalığının 15-25 üstünde | merkez 29-31 | çerçeve, paspartu, soyut/manzara dolgu (yazı, portre, bayrak yok) | tek büyük; 3'lü dizi; galeri duvarı; dokuma/kilim askısı; bakır tepsi; çocuk resmi |

Diğer küçükler: priz ve anahtar (anahtar z 21, 1x1 piksel), aplik, tavan sarkıtı (masa üstünde 75-90 cm; oda perspektifinde yalnız kordon + abajur), ayakkabı çifti, terlik, çanta, kapı paspası.

## 7. Apartman girişi

- **Posta kutuları:** duvara blok halinde. Göz 25-35 genişlik x 12-15 yükseklik x 10-25 derin (g), ağız en az 23 x 3 cm. Blok alt kenarı 70-90, üst kenarı 160-170 cm (g) (z 16-34). **Kutu sayısı = daire sayısı.** Her gözde: ağız çizgisi, numara etiketi, anahtar deliği; biri açık ya da zarf sarkmış olabilir. Biçimler: gri metal; ahşap (açık/ceviz, yatay sıra); pirinç klasik; dikey paslanmaz.
- **İnterkom / diafon:** dış kapı yanında 20-30 x 35-60 cm panel, merkez 140-150 cm (g) (z 28-30): hoparlör ızgarası (nokta sırası), kamera merceği, **daire başına bir düğme** + isimliksiz numara şeridi, 1 LED. İçeride daire kapısı yanında el ahizeli ya da ekranlı küçük birim.
- **Kapıcı masası:** 100-140 x 60 x 75 (iz 1,2 x 0,6; z 15) (g) + sandalye; üstünde defter, çay bardağı (ince belli: 1x2 piksel Terra), telefon, küçük radyo; arkasında anahtar panosu (sıra sıra küçük noktalar). Biçimler: sade ahşap masa; yarım yüksek bankolu danışma (110 cm); camlı kapıcı odası penceresi.
- **Bekleme bankı:** 120-160 x 40-45; oturma 45 (z 9). Latalar arası boşluklu. Biçimler: ahşap latalı; mermer seki; döşemeli.
- **Asansör kapısı:** net genişlik 80-90, yükseklik 200-210 cm (z 40-42), çevresinde 8-10 cm kasa. İki sürgü kanat (ortada derz) ya da eski tip menteşeli, dar camlı. Üstte kat göstergesi, yanda 100 cm'de (z 20) çağrı düğmesi, eşikte metal çizgi. Duvarın **içine** oturur (kasa duvar yüzünde, kabin derinliği duvarın arkasında); odanın ortasında kutu olarak durmaz. Biçimler: paslanmaz; boyalı; ahşap kaplama; ferforje kafesli eski.
- **Merdiven ve korkuluk:** rıht 16-18 cm (z 3,4), basamak 27-30 cm (0,28 karo), kol genişliği 110-120 cm (g). Küpeşte basamak burnundan 90-100 cm (z 18-20) (g); balkon korkuluğu 110. Merdiven kendi duvar boşluğunda (kuzey duvarda içeri açılan niş) durur: basamaklar nişin içinde yükselir, ilk basamak önünde en az 1 karo sahanlık, halı/yolluk merdivenin altından geçmez, nişe hiçbir eşya girmez. Parçalar: basamak yüzü + rıht (iki ton), burun çizgisi, süpürgelik basamağı (duvarda testere profili), babalar, dikmeler, küpeşte. Korkuluk biçimleri: demir dikey çubuk + ahşap küpeşte; ferforje kıvrım; paslanmaz yatay boru; cam panel; tornalı ahşap babalar.
- Ek: pano (duyuru), sayaç dolabı, yangın tüpü, paspas, saksı, otomat aydınlatma düğmesi.

## 8. Yer döşemeleri

**Yöntem:** zemin, çizgi çizmek yerine piksel başına desen işlevi ile boyanmalı: ekran pikselinden `(i, j)` bulunur, `FloorAt(i, j, tür, tohum)` renk verir. Derz = bir ton koyu, parça başına tohumlu ton farkı (3 tondan biri), parçanın üst-sol kenarında seyrek açık piksel. Desen odanın duvarlarına hizalanır, oda sınırında kesilir; kapı altında eşik şeridi (0,06 karo, mermer ya da ahşap).

| Tür | Gerçek ölçü | Çizim ölçüsü (karo) | İşlev |
| --- | --- | --- | --- |
| Düz (şaşırtmalı) parke/laminat | lamel 12-20 x 120 cm | en 0,17, boy 1,2 | `sıra = floor(j/0,17)`; `u = i + hash(sıra)*1,2`; derz: `frac(j/0,17)` ve `frac(u/1,2)` eşikte |
| Balıksırtı | blok en:boy 1:5 | en w = 0,12, boy L = 5 w | `x = floor(i/w)`, `y = floor(j/w)`, `m = mod(x - y, 10)`; `m < 5`: i yönünde blok (başlangıç x - m), değilse j yönünde blok (başlangıç y - (9 - m)) |
| Chevron | uçlar 45 derece kesik | bant 0,5, şerit 0,14 | `k = floor(i/0,5)`; `t = i - k*0,5`; `o = k çift ? t : 0,5 - t`; `şerit = floor((j + o)/0,14)`; bant sınırı düz derz |
| Mozaik parke | 4-5 çıtalı kare | kare 0,5, çıta 0,1 | `(floor(i/0,5)+floor(j/0,5))` çift ise çıtalar i yönünde, tek ise j yönünde |
| Sepet örgü | | kare 0,5 + 0,12 koyu orta kare | mozaiğin çerçeveli hali |
| Versay panosu | 80 x 80 | pano 0,8 | koyu çerçeve + içinde 45 derece örgü; yalnız büyük klasik salon |

Parke renkleri: açık meşe (Sand 1-2), bal (Wood 3), ceviz (Wood 1-2), gri (Stone 2). Oturma, yatak odası, antre. Banyo ve balkonda parke yok.

**Seramik/karo (mutfak, banyo, antre, balkon):**
- Kare: 30 x 30, 45 x 45, 60 x 60 (karo 0,3-0,6). Düz ya da 45 derece.
- Dama: 0,33-0,5 karo, iki kontrast ton; her karede 1-2 benek.
- Dikdörtgen şaşırtmalı: 0,3 x 0,6, `sıra % 2` yarım kaydırma.
- Altıgen: kenar s = 0,12 karo. Merkezler iki dikdörtgen ağ (aralık `s*1,732` x `s*3`), ikincisi yarım adım kaydırılmış; piksel en yakın merkeze ait; en yakın iki uzaklığın farkı küçükse derz.
- Sekizgen + küçük kare (nokta) klasik banyo.
- Ahşap görünümlü seramik: parke işlevi, daha belirgin derz.

**Desenli karo mozaik (çimento karo):** gerçek 20 x 20 cm; mat, pigmentli, el yapımı. Eski apartman girişi, mutfak, antre, balkon. Bu ölçekte motif okunsun diye **0,5 karoluk** birim çizilir (abartılı). Motifler karo merkezine göre `a = |u - 0,5|`, `b = |v - 0,5|` ile dört yönlü simetrik: (1) köşelerde çeyrek daire, 4 karo birleşince çiçek; (2) 8 kollu yıldız: `max(a,b) + 0,4*min(a,b) < r`; (3) baklava + merkez kare; (4) dama üçgenleri. Oda çevresinde 0,25 karoluk bordür (düz koyu şerit + zikzak), içte desen alanı. Renk: Cream 3 zemin + Terra 1 + Slate 1; ya da Sea 2 + Cream + Dark; 3 renkten fazlası yok.

**Dökme mozaik / terrazzo (apartman merdiveni, sahanlık, eski mutfak):** düz zemin (Stone 3 / Cream 2) üstünde tohumlu benek: piksellerin %12'si koyu, %8'i açık, %3'ü Terra; her 1-2 karoda ince metal derz; kenarda 0,15 karo koyu bordür.

**Mermer (giriş holü, tezgâh, eşik, denizlik):** karo 0,6-1,0; zemin White 3 / Cream 3; damar: köşeden köşeye gezinen 1 piksel kırıklı çizgi, 1-2 ince dal. Karrara: ince tüylü gri damar; kalın damarlı: 2 piksel ve seyrek; siyah mermer: Dark üstüne White damar; bej: damarsıza yakın benek. Komşu plakalarda damar yönü değişir. Giriş holünde dama ya da koyu çerçeveli düzen.

**Halıfleks (yatak/çocuk odası, merdiven yolu):** duvardan duvara, derzsiz; bukle dokusu: 2 birim aralıklı şaşırtmalı bir ton açık/koyu noktalar. Mevcut "iç çerçeveli" çizim halı gibi okunuyor; halıfleks duvara kadar gider, çerçevesizdir.

**Diğer:** PVC/marley (çocuk odası, düz + iri benek), balkon deck (aralıklı ahşap lama, 0,15 karo), karosiman balkon.

| Oda | Uygun döşeme |
| --- | --- |
| Salon | parke (hepsi), büyük mermer karo (klasik) |
| Yatak | parke, halıfleks |
| Mutfak | seramik, dama, desenli karo, terrazzo |
| Banyo/WC | küçük seramik, altıgen, sekizgen; kaymaz mat |
| Antre | karo, mermer, desenli karo, parke |
| Apartman girişi | mermer, terrazzo, desenli karo, granit; halı yalnız kapı önünde paspas ya da kendi alanında yolluk |

## 9. Duvarlar

Duvar koordinatı: `a` (duvar boyunca, karo), `z` (0-52). `WallAt(a, z)` işlevi. Katmanlar (alttan): süpürgelik (7-10 cm: z 0-2, koyu ahşap/beyaz), (varsa) lambri, korkuluk çıtası, boya/kâğıt, tavan silmesi (z 49-52).

**Boya:** düz ton; köşede iki duvar farklı ton (kuzey açık, batı bir ton koyu). Daire içinde oda başına renk: salon Cream/Sand/Stone 3; yatak Glass 3 ya da Terra 3 tonu; çocuk Yellow 3/Sea 3; vurgu duvarı tek duvarda koyu (Slate 1, Green 0, Terra 1).

**Duvar kâğıdı** (tekrar karo ve birim olarak):
1. Çizgili: 0,12 karo aralıkla iki ton dikey.
2. Damask (klasik): 0,5 x 12 birimlik yarım kaydırmalı ızgarada simetrik soğan/yaprak lekesi.
3. Kafes (trellis): çapraz ince baklava ağ, kesişimde nokta.
4. Çiçekli (kır): şaşırtmalı küçük 3-4 piksel çiçek + yaprak pikseli.
5. Retro geometrik: iç içe yarım daire/dalga, Orange-Yellow-Wood.
6. İskandinav: seyrek yaprak dalı ya da küçük üçgen.
7. Çocuk: yıldız, bulut, balon; ya da z 16'da yatay şerit bordür.
8. Taş/tuğla görünümlü vurgu: şaşırtmalı tuğla (0,25 x 3 birim).
Kâğıt deseni düşük kontrastlı (1 ton fark): eşyanın silüeti öne çıkmalı.

**Lambri:** yüksekliği 90-110 cm (z 18-22; kabaca duvarın üçte biri, **tam yarısı değil**), üstünde 5-8 cm korkuluk çıtası (z 1-2). Tipler: dikey çıta (0,1 karoda bir derz); kabartma pano (0,6 karoluk çerçeveli panolar, üst-sol açık, alt-sağ koyu); düz pano + çıta (board and batten, daha yüksek z 30-36 da olur). Antre, yemek, klasik salon, apartman girişi. Anadolu odasında tam boy ahşap dolap duvarı + üstünde raf.

**Mutfak fayansı:** tezgâh ile üst dolap arası (z 18-29) tezgâh duvarı boyunca; ocak arkasında davlumbaza kadar. Tipler: metro (0,2 karo x 2 birim, şaşırtmalı); kare 0,1-0,15; desenli çini bordürü; dikey istif; mermer tek plaka.
**Banyo fayansı:** z 0-40 (2 m) ya da tavana kadar; yarıya kadar fayans + üstü boya seçeneği. 0,25 karo x 6 birim; z 30'da kontrast bordür; duşta niş. Derz her zaman görünür ama 1 ton fark.

**Apartman girişi duvarı:** altta z 24'e kadar yağlı boya ya da mermer kaplama, üstü açık boya; köşe koruma çıtası.

## 10. Pencere, perde, kapı

### 10.1 Pencere ölçüleri

| Öğe | cm | z |
| --- | --- | --- |
| Denizlik üstü (parapet) | 80-100, öneri 90 (g) | 18 |
| Pencere üstü (lento) | 210-220 (g) | 42-44 |
| Banyo penceresi | alt 140-150, 40-60 geniş | 28-42 |
| Mutfak penceresi | alt 105-110 (tezgâh üstü) | 22-42 |
| Balkon kapısı | 80-90 x 210 (tek kanat), sürme 150-240 | 0-42 |
| Kanat genişliği | 50-80 | |

Mevcut kodda pencere z 7-31, yani denizlik 35 cm: çok alçak; eşyalar bu yüzden camın önünde kalıyor. z 18-44 önerilir.

**Katmanlar:** duvar boşluğunun iç yan yüzü (derinlik 1-2 birimlik koyu/açık iki kenar), kasa (2 birim), kanat çerçevesi (1-2), orta kayıt, cam (gökyüzü + karşı bina silueti + çapraz yansıma), kol (kanadın kayıt tarafında, ortada), **denizlik** (3-5 cm öne çıkık mermer şerit, altında 1 birim gölge; üstünde saksı/kedi olabilir).

Tipler:
1. Tek kanat (açılır / çift açılım): tek çerçeve, bir kol.
2. İki kanatlı: orta kayıt, ortada kol.
3. Sabit + açılır: geniş sabit cam + dar açılır kanat.
4. Üstü vasistaslı: z 36'da yatay kayıt.
5. Sürme: iki panel **üst üste biner** (ortada çift çizgi), kol panel kenarında, altta ray.
6. Eski ahşap bölmeli / dikey sürme (giyotin): küçük kare bölmeler, boyalı ahşap, dar ve yüksek (geleneksel oda penceresi yaklaşık 50-55 x 100-110 cm, yan yana sıra).
7. Kemerli: üstte yarım daire.
8. Balkon kapısı: tam boy camlı, altta 30 cm dolu pano; sürgülü balkon kapısı: 2-4 tam boy panel; dışında korkuluk silueti görünür.

Kasa rengi: beyaz PVC, antrasit alüminyum, ahşap, yeşil/mavi boyalı.

### 10.2 Perde ve güneşlik

| Tür | Nasıl çizilir |
| --- | --- |
| Tül + fon | Korniş (üstte 2 birim bant); tül: camın önünde %40 saydam beyaz, dikey ince çizgiler; fon: iki yanda 0,25-0,35 karo dikey kıvrımlar (2 piksel açık, 2 koyu), yere kadar; ortada bağ (kuşak) ile daralır |
| Pile (klasik) | üstte düzenli pile başları, saçaklı valans |
| Halkalı | görünür çubuk + metal halkalar, geniş yumuşak kıvrım |
| Stor | üstte rulo borusu, tek düz kumaş; %0/50/100 inik; alt çıta + ip |
| Roma | inikken düz, kalkıkken üstte 3 yatay kat |
| Jaluzi | yatay lamel: 2 birim periyot açık/koyu, iki dikey ip, yarı açıkken arası gök |
| Dikey şerit | 0,08 karo dikey şeritler |
| Kafe perde (mutfak) | camın alt yarısında büzgülü kısa perde |
| Dantel/Anadolu | üstte işlemeli valans, alt kenarı fisto (zikzak) |

Perde denizlik boyunda (denizliğin 1 cm üstü), denizlik altında (15 cm) ya da yere kadar. Gece fon kapanabilir; stor ışık durumuna göre iner. Banyo: stor ya da buzlu cam (perde kumaşı değil). Perde yanlara pencere genişliğinin dışına 0,15-0,25 karo taşar; o bölgeye yüksek eşya konmaz.

### 10.3 Kapılar

| Kapı | Kanat (cm) | Karo x z |
| --- | --- | --- |
| Daire giriş (çelik) | 90 x 200; pervazla 110 x 210 | 0,9 (1,1) x 40-42 |
| Oda | 80-90 x 200-210 | 0,85 x 40-42 |
| Banyo/WC | 70-80 x 200-210 | 0,75 x 40-42 |
| Balkon | 80-90 x 210 | 0,85 x 42 |

Mevcut kapı z 24 (1,2 m): 42 olmalı.

Parçalar: pervaz (3 birim, üstte ve iki yanda), kasa gölgesi, kanat, **kol 100 cm'de (z 20)** menteşenin karşı tarafında (kol + rozet + altında anahtar), menteşeler (açıkken), eşik.

- **Daire kapısı:** koyu ahşap desenli ya da düz çelik; yatay/dikey kabartma çizgiler; **dürbün z 30** (150 cm, 1 piksel parlak); kol, çok noktalı kilit rozeti, daire numarası, kapı üstü ya da yanında zil, önünde paspas; dışarıda ayakkabı çifti olabilir. Biçimler: ceviz görünümlü kabartma panolu; antrasit düz + dikey inoks şerit; beyaz panel; klasik 6 panolu pirinç tokmaklı.
- **İç kapı:** (1) düz; (2) 2 panolu (üst büyük, alt küçük); (3) 4-6 panolu klasik; (4) shaker tek içerlek pano; (5) yatay oluklu modern; (6) camlı (salon, mutfak: bölmeli ya da tek boy buzlu cam); (7) banyo: dolu ya da üstte küçük buzlu cam + altta havalandırma ızgarası; (8) sürme kapı (üstte görünür ray); (9) Anadolu: ahşap göbekli panolu, demir halka tokmak.
- Açık kapı: kanat içeri 90 derece döner ve kendi kutusuyla sıralanır; açılma yayına eşya konmaz.

## 11. Çeşitlilik: uygulama önerisi

1. Daire tohumu → ana stil (6) → renk takımı (her stilde en az 3: ana kumaş, ikinci kumaş, ahşap, vurgu).
2. Oda tohumu → döşeme türü (oda tablosundan), duvar kaplaması, perde türü.
3. Eşya tohumu → biçim (en az 3).
4. Aynı apartmanda üst üste iki daire aynı (stil, renk takımı) çiftini almaz.
5. Oda düzeni de değişmeli: kanepe pencere altında / karşı duvarda / L; yatak başlığı kuzey ya da batı duvarında; mutfak tek duvar / L.
6. Yeni her eşya `AssetInteriors` kataloğuna girer (proje kuralı); palet yalnız `Pal` rampalarından.
7. Testler: pencere kuralı (0.5-1), her `Facing` için ön yüzün odaya baktığı (arkası duvara değen eşyalar), oturma noktalarının minder kutusu içinde olduğu, kimse yokken su çizilmediği, kutu sayısı = daire sayısı.

## 12. Emin olunamayanlar

- `(g)` işaretli ölçüler: ranza ve beşik korkuluk ölçüleri (EN 747 / EN 716 metinleri ücretli), merdiven ve küpeşte ölçüleri (güncel imar yönetmeliği maddesi okunamadı), denizlik ve lento yüksekliği, posta kutusu blok yüksekliği, interkom yüksekliği, kapıcı masası, sedir yüksekliği.
- Üretici ve satıcı sayfalarındaki ölçüler "standart" değil, yaygın aralıktır.
- Kaynakların çoğu arama sonucu özetlerinden okundu; yalnızca birkaçının tam sayfası açıldı. Kritik bir ölçü kesin olacaksa bağlantıdan teyit edilmeli.
- Türk evi retro/Anadolu ayrıntılarının (dantel, çekyat, vitrin düzeni, kilim bordür yerleşimi) bir kısmı genel kültür bilgisidir; renk ve düzen önerileri tasarım kararıdır.
- Rampa/ton eşlemeleri öneridir; ekranda görülüp ayarlanmalı. z = cm/5 ve figür ölçeği 2,45 koda bakılarak hesaplandı, ekranda denenmedi.

## Kaynaklar

Mobilya ölçüleri ve biçimler
- [Castlery: kanepe ölçüleri](https://www.castlery.com/us/blog/sofa-sizes-and-dimensions)
- [Livingetc: kanepe ölçüleri](https://www.livingetc.com/us/advice/sofa-dimensions)
- [Wayfair: kanepe ölçü rehberi](https://www.wayfair.co.uk/sca/ideas-and-advice/guides/sofa-dimensions-and-size-guide-T9771)
- [Koçtaş: koltuk takımı ürün ölçüleri](https://www.koctas.com.tr/paris-31-koltuk-takimi-gri/p/5003054115)
- [One Kings Lane: kanepe stilleri](https://blog.onekingslane.com/sofa-styles/)
- [Chairish: kanepe türleri](https://www.chairish.com/blog/sc-types-of-couches-guide/)
- [Castlery: orta sehpa ölçüleri](https://www.castlery.com/us/blog/coffee-table-dimensions)
- [Homes and Gardens: oturma odası boşlukları](https://www.homesandgardens.com/interior-design/living-rooms/a-guide-to-living-room-clearances-measurements-and-spacing)
- [LG: TV ölçüsü](https://www.lg.com/uk/lg-experience/helpful-hints/how-to-measure-and-read-tv-sizes/lgsubscribe/)
- [IKEA: halı boyu](https://www.ikea.com/ca/en/product-guides/how-to-choose-the-right-rug-size-pub2e7f9fb0)
- [MasterClass: uzun salon bitkileri](https://www.masterclass.com/articles/tall-indoor-plants)
- [IKEA Türkiye: tek kişilik yatak ölçüleri](https://www.ikea.com.tr/iyi-fikirler/tek-kisilik-yatak-olculeri-nelerdir)
- [DIN: EN 747-1 ranza standardı](https://www.din.de/en/wdc-beuth:din21:226302882)
- [IKEA: PAX gardırop ölçüleri](https://www.ikea.com/ie/en/customer-service/knowledge/articles/5042fe04-6609-4fdf-96fb-bd2f5e0d385e.html)
- [Asian Paints: gardırop ölçüleri](https://www.beautifulhomes.asianpaints.com/blogs/wardrobe-dimensions-and-measurements)
- [Wayfair: yemek masası yüksekliği](https://www.wayfair.com/sca/ideas-and-advice/guides/how-to-find-the-perfect-dining-table-height-T43)
- [IKEA: bar masası ve tabure](https://www.ikea.com/ch/en/customer-service/knowledge/articles/3gbc7ffd-5023-4c02-bfeb-50d51e204d4g.html)
- [GLS: okul mobilyası ölçüleri (EN 1729)](https://www.glsed.co.uk/blog/classroom-furniture/school-furniture-sizes-and-dimensions-a-visual-guide)
- [Living etc: İskandinav ve yüzyıl ortası farkı](https://www.livingetc.com/advice/scandinavian-vs-mid-century-modern)
- [İTÜ A|Z: Türk salonunda vitrin](https://www.az.itu.edu.tr/jfa/article/view/383)

Mutfak, banyo, donatı
- [Siemens: mutfak planlama](https://www.siemens-home.bsh-group.com/tr/siemens-dunyasi/mutfak-planlama-rehberi/davlumbazlar)
- [Arçelik: ankastre kurulum mesafeleri](https://www.arcelik.com.tr/destek/online-alisveris/sikca-sorulan-sorular/ankastre-set-kurulumu-oncesinde-yapilmasi-gerekenler)
- [Hausjournal: mutfak mobilyası ölçüleri](https://www.hausjournal.net/kuechenmoebel-masse)
- [Coolblue: çamaşır makinesi ölçüleri](https://www.coolblue.de/beratung/abmessungen-waschmaschine.html)
- [Magnet: shaker ve düz kapak](https://www.magnet.co.uk/blog/shaker-vs-flat-panel)
- [Geberit: banyo montaj yükseklikleri](https://www.geberit.co.uk/inspiration/stories/the-perfect-installation-height)
- [Hansgrohe: banyo yerleşimi](https://www.hansgrohe.co.uk/magazine/architecture/bathroom-layout)
- [Roca: banyoda yükseklikler](https://www.export.roca.com/rocalife/discover-the-ideal-height-for-each-element-of-the-bathroom-2)
- [Alarko: panel radyatör kılavuzu](https://www.alarko-carrier.com.tr/Data/Files/Dokumanlar/kullanim-kilavuzu/alarko-panel-radyator-montaj-kk.pdf)
- [Apartment Therapy: tablo asma yüksekliği](https://www.apartmenttherapy.com/how-to-hang-artwork-properly-57-inches-above-the-floor-6174)

Döşeme, duvar, pencere, kapı
- [Designing Buildings: parke desenleri](https://www.designingbuildings.co.uk/wiki/Parquetry)
- [Ted Todd: ahşap döşeme biçimleri](https://tedtodd.co.uk/guides/wood-flooring-designs-and-formats)
- [Wood Floor Business: parke boyu seçimi](https://www.woodfloorbusiness.com/installation/design/article/15746203/how-do-you-choose-the-right-size-of-parquet)
- [Tile Shop: karo dizilişleri](https://www.tileshop.com/blog/tile-patterns-and-layouts/)
- [Karoistanbul: çimento karo kataloğu](https://pdf.archiexpo.com/pdf/karoistanbul/ceramic-tiles-2016-karoistanbul/144696-277396.html)
- [Wikipedia: Cement tile](https://en.wikipedia.org/wiki/Cement_tile)
- [We Love Budapest: eski apartman merdiven karoları](https://welovebudapest.com/en/article/2017/08/07/art-underfoot-gorgeous-floor-tiles-of-budapest-stairwells/)
- [Cle Tile: İtalyan mermer türleri](https://www.cletile.com/blogs/cle-education/types-of-italian-marble-flooring)
- [This Old House: lambri](https://www.thisoldhouse.com/walls/all-about-wainscoting)
- [Graham and Brown: desenli duvar kâğıtları](https://www.grahambrown.com/row/inspiration/best-patterned-wallpapers-for-any-room/)
- [Wikipedia: Window](https://en.wikipedia.org/wiki/Window)
- [Argos: perde ve stor rehberi](https://www.argos.co.uk/features/curtains-and-blinds-guide)
- [Wayfair: pencere örtüleri](https://www.wayfair.com/sca/ideas-and-advice/guides/ultimate-guide-to-window-treatments-T1538)
- [Koçtaş: çelik daire kapısı ölçüsü](https://www.koctas.com.tr/seka-kapi-ic-mekan-celik-kapi/p/5000375519)
- [Castorama: iç kapı seçimi](https://www.castorama.fr/idees-et-conseils/comment-choisir-une-porte-d-interieur/CF_CC_npcart_100538.art)
- [Marvin: iç kapı pano tipleri](https://www.marvin.com/blog/types-of-interior-door-panels)
- [FSM Üniversitesi: doğrama ders notu](https://aluteam.fsm.edu.tr/Upload/WebDosya/Dosya-382-291-ab0e2361-b3eb-4-1196.pdf)

Giriş ve ortak alan
- [Briefkasten Manufaktur: EN 13724 posta kutusu](https://www.briefkasten-manufaktur.de/en/the-company/blog/din-en-13724-and-its-requirements)
- [EMO: asansör ölçüleri metni](https://www.emo.org.tr/ekler/dca364c20011d46_ek.pdf)

Geleneksel ev ve kilim
- [Kültür ve Turizm Bakanlığı: Safranbolu evleri](https://www.ktb.gov.tr/EN-113773/samples-for-the-safranbolu-houses.html)
- [DergiPark: Yörük Köyü (Safranbolu) ev odaları](https://dergipark.org.tr/en/download/article-file/2580837)
- [Wikipedia: Kilim motifs](https://en.wikipedia.org/wiki/Kilim_motifs)

İzometrik piksel art
- [SLYNYRD: Pixelblog 41, izometrik](https://www.slynyrd.com/blog/2022/11/28/pixelblog-41-isometric-pixel-art)
- [Pixel Parmesan: izometrik temeller](https://pixelparmesan.com/fundamentals-of-isometric-pixel-art/)
- [Clip Studio: izometrik oda](https://tips.clip-studio.com/fr-fr/articles/4969?org=1)
- [Tuts+: izometrik piksel oda](https://design.tutsplus.com/tutorials/how-to-create-an-isometric-pixel-art-room-in-adobe-photoshop--cms-28573)
- [Pixnote: gölgeleme](https://pixnote.net/en/learn/shading)
