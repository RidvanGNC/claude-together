# Araştırma 4: İzometrik piksel art tekniği ve iç mekân okunurluğu

Bu belge, evleri ve apartman girişlerini yeniden çizecek ajan içindir. Web'e bakmadan uygulanabilsin diye ölçüler, tonlar, parça adları ve denetim soruları verilmiştir.

Üç tür bilgi vardır ve ayrı tutulmuştur:

- **Doğrulandı (kod)**: bu depodaki kod okunarak ve `tools/dev/homes.ps1` ile alınan görüntülerle (commit bd010a9) görüldü.
- **Kaynak**: sondaki bağlantılardan özetlendi.
- **Öneri**: bu belgenin tasarım kararı ya da geometri hesabı; denenerek ayarlanmalıdır.

## 0. Önce kök nedenler (doğrulandı)

Kullanıcının şikâyetlerinin çoğu "zevk" değil, belirli kod nedenleridir. Çizime başlamadan bunlar düzeltilmeli.

| Şikâyet | Kök neden | Çözüm |
| --- | --- | --- |
| Eşyalar çok az detaylı | `RayScene` bir yüzle aynı düzlemde biten, sonradan eklenen katıyı **hiç çizmez** (`tIn >= best` olanı atlar). Gri kutuya hizalı kırmızı panel eklenip denendi: 0 piksel; 0,5 birim dışarı alınınca 823 piksel. Gardırop kapakları, fırın kapağı, buzdolabı ek yeri, çamaşır makinesi camı, lavabo altı kapağı, komodin çekmecesi, TV ünitesi çekmecesi bu yüzden görünmüyor. | 13.1 |
| Kitaplık düz kahverengi dolap gibi | `BookRowSimple` kitapları dolu gövde kutusunun **içine** koyuyor; hiçbiri görünmüyor. | 8.5 |
| Yastık, kolçak, açık renk parçalar düz | `RMat` `Bias = +1` olunca üst (3) ve sol yüz (2+1=3) aynı renge kırpılıyor; `+2` olunca üç yüz de aynı. | 2.3 |
| Koltuktaki kişi koltuğun üstünde | Kanepe tek kutu. Kişinin kutusu onunla üç eksende de örtüşünce `DepthSorter.Compare` alt kenarı (Z0) küçük olanı önce çizer: kişi sırtlığın da üstüne çizilir. | 9.1 |
| Yatakta ters yatılıyor | `PoseKind.Lie` içinde baş `-u` yönündedir. Yatak noktası `Heading.North` (yön 6) olduğundan baş `+j`'ye, yani ayak ucuna gider. Başlık `-j` ucundaysa kişi `Heading.South` (yön 2) olmalı. | 9.3 |
| Yorganın üstünde yatıyor | Kişi `SeatLift = 11` ile yorganın (z 10,6 - 11,4) üstüne kaldırılıyor; üstünü örten katman yok. | 9.3 |
| Küvet ve lavabo hep dolu | Su, eşyanın sabit görüntüsünün parçası (`Ramp.Glass` kutusu). | 8.9 |
| Dolap/kitaplık camın önünde | `HomeInterior.Furnish` pencere aralıklarına bakmadan koyuyor. | 10.2 |
| Oyuncak boyunda insan, dev yatak | Eşya ayak izleri kabaca "1 karo = 1 m", figür ise şehir ölçeğinde (14 px; 1 karo yaklaşık 3 m). Yatak 48 birim, yatan insan 14 birim. | 1 |
| Merdiven halının üstünde | Merdiven, giriş holünde serbest duran dolu bir basamak bloğu; yolluk altından geçiyor, hiçbir yere varmıyor. | 10.6 |
| Pencere çok alçak | Pencere `Z0 = 7`; aşağıdaki ölçekle denizlik 18 px olmalı. | 10.3 |

## 1. Ölçek: ilk verilecek karar

### 1.1 Projeksiyonun geometrisi

`x = i - j`, `y = (i + j) / 2 - z`; karo 24 dünya birimi (ekranda 48x24). 2:1 izometride 30 derece yerine yaklaşık 26,57 derecelik "2 yatay 1 dikey" basamak kullanılır, çünkü pikselde temiz çizgi verir (kaynak). Bu bakışta bir küpün dikey kenarı, yatay birimin yaklaşık 1,22 katı piksel eder (hesap): `px_dikey = yatay_birim x 1,22`.

### 1.2 Önerilen ev ölçeği (öneri)

- **Yatay: 1 m = 16 birim** (1 karo = 1,5 m).
- **Dikey: 1 m = 20 px**.
- **Figür: `BodyShape` ölçülerinin tümü 2,3 ile çarpılır** ve ışın izleyiciyle yeniden çizilir. Sprite büyütülmez (büyütülmüş piksel karışımı, "mixel", amatör hatasıdır).

Sonuç boylar: erkek yaklaşık 33 px, kadın 32 px, çocuk 25 px; oturan yetişkinin kalçası 9 px, omzu yaklaşık 19 px, tepesi yaklaşık 30 px; yatan yetişkin yaklaşık 33 birim boyunda.

Neden bu sayılar:

- Mevcut `WallH = 52` tam 2,6 m eder.
- Mevcut eşya yükseklikleri (kanepe sırtı 17, buzdolabı 34, gardırop 36) zaten bu ölçeğe yakın; küçük olan insandır.
- Ayak izleri ise küçültülmeli: **karo cinsinden ayak izi = metre / 1,5**.

Reddedilen seçenek: figürü 14 px bırakıp eşyayı ona küçültmek. 1 m = 8 birim olur; komodin 4 birim kalır, kapak, kulp, desen çizilemez.

Referans: piksel oyunlarında karakter boyu karoya bağlanır ve her eşya aynı katsayıyla ölçülür (kaynak). Habbo'da 64 px genişliğindeki karoya karşı yaklaşık 64x110 px'lik bir avatar bildiriliyor (ikincil kaynak, doğrulanmadı): yani insan, karo genişliğinden belirgin biçimde uzundur. Burada 33 px / 48 px oranı hâlâ ondan mütevazıdır.

Dikkat: bu karar diğer iç mekânları da ilgilendirir. Önce yalnızca `Home` ve `Entrance` odalarında uygulanıp görüntüyle onaylanması önerilir.

### 1.3 Ölçü tablosu (en x derinlik x yükseklik)

Sütunlar: gerçek ölçü (m), sonra çizim ölçüsü (en birimi x derinlik birimi x z pikseli). Gerçek ölçüler tipik değerlerdir, zorunlu standart değildir.

| Parça | Metre | Çizim |
| --- | --- | --- |
| İç kapı | 0,9 x - x 2,1 | 14 x - x 42; kulp z 21 |
| Pencere | 1,2-1,5 en; denizlik 0,9; üst 2,15 | 20-24 en; z 18 - 43 |
| Balkon kapısı | 0,9-1,6 en; 0 - 2,15 | 14-26; z 0 - 43 |
| Tek kişilik yatak | 1,0 x 2,1 x 0,55 | 16 x 34 x 11 |
| Çift kişilik yatak | 1,6 x 2,1 x 0,55 | 26 x 34 x 11 |
| Yatak başlığı | 1,05 | z 21 |
| Yastık | 0,6 x 0,4 | 10 x 6, şilteden 2 px yukarı |
| Komodin | 0,45 x 0,45 x 0,5 | 7 x 7 x 10 |
| Gardırop | 1,2-2,4 x 0,6 x 2,1-2,35 | 20-38 x 10 x 42-47 |
| Şifonyer | 1,0 x 0,5 x 0,85 | 16 x 8 x 17 |
| Üçlü kanepe | 2,2 x 0,9; oturma 0,45; kolçak 0,62; sırt 0,85 | 36 x 14; z 9 / 12 / 17 |
| İkili kanepe | 1,6 x 0,9 | 26 x 14 |
| Berjer | 0,9 x 0,9 x 0,9 | 14 x 14 x 18 |
| Orta sehpa | 1,1 x 0,6 x 0,4 | 18 x 10 x 8 |
| TV ünitesi / ekran | 1,6 x 0,45 x 0,5 / 1,2 x 0,7 | 26 x 7 x 10 / 20 en, 14 px |
| Kitaplık | 0,8 x 0,3 x 1,8 | 13 x 5 x 36 |
| Yemek masası | 1,4 x 0,8 x 0,75 | 22 x 13 x 15 |
| Sandalye | 0,45 x 0,45; oturma 0,45; sırt 0,9 | 7 x 7; z 9 / 18 |
| Mutfak tezgâh modülü | 0,6 x 0,6 x 0,9 | 10 x 10 x 18 |
| Üst dolap | derinlik 0,35; alt 1,45; üst 2,15 | 6; z 29 - 43 |
| Buzdolabı | 0,65 x 0,65 x 1,85 | 10 x 10 x 37 |
| Ocak / davlumbaz | 0,6 x 0,6 x 0,9 / alt kenar 1,55 | 10 x 10 x 18 / z 31 |
| Küvet | 1,7 x 0,75 x 0,55 | 28 x 12 x 11 |
| Klozet | 0,4 x 0,65; oturma 0,42; rezervuar 0,8 | 6 x 10; z 8 / 16 |
| Lavabo ve ayna | 0,6 x 0,45 x 0,85; ayna 1,1-1,9 | 10 x 7 x 17; z 22 - 38 |
| Çamaşır makinesi | 0,6 x 0,6 x 0,85 | 10 x 10 x 17 |
| Çalışma masası | 1,2 x 0,6 x 0,75 | 20 x 10 x 15 |
| Radyatör (pencere altı) | 1,0 x 0,1 x 0,6 | 16 x 2 x 12 |
| Ayaklı lamba | 1,6 | z 32 |
| Basamak | rıht 0,17; basamak 0,28; kol 1,2; korkuluk 0,9 | 3 px; 4 birim; 20 birim; z 18 |
| Asansör kapısı | 0,9 x 2,1 | 14 x 42 |

Geçiş payı: eşyanın önünde en az 0,6 m (10 birim), yatağın ayak ucunda 0,75 m (12 birim) boş yer.

## 2. Işık, üç yüz tonu, renk

### 2.1 Tek ışık (doğrulandı: `WorldRay.cs`)

Işık vektörü `(i 0.15, j 0.65, z 0.75)`: yukarıdan ve soldan.

| Yüz | Ekranda | Ton |
| --- | --- | --- |
| Üst (+z) | baklava | 3 (açık) |
| +j yüzü | sol alt yüz | 2 (temel) |
| +i yüzü | sağ alt yüz | 1 (gölge) |
| Dış çizgi, yarık | - | 0 |

Kurallar:

- Kamera yalnızca **üst, +i, +j** yüzlerini görür. `-i` ve `-j` yüzlerine ayrıntı koymak boşa emektir.
- Aynı ışık her şeye uygulanır: eşya, karakter, duvar, el ile çizilen `Px` ayrıntıları. Uzak duvarlarda kuzey duvarı (+j'ye bakar) açık, batı duvarı (+i'ye bakar) bir ton koyudur.
- Her kutuda üç yüz **farklı** görünmelidir. Düz yüz tek tondur; yüzün içine kenardan ortaya yumuşatma ("yastık gölgeleme") yapılmaz (kaynak).
- Yuvarlak biçimde (saksı, lamba, klozet) tonlar eğri boyunca 3 kademede değişir.

### 2.2 Palet

- `Pal` rampaları 4 tonludur; yeni şeyler rampalardan çizilir (AGENTS.md).
- Yeni rampa gerekirse (ör. meşe, ceviz, keten, adaçayı yeşili) gölge tonu hafif maviye/mora, açık ton hafif sarıya kaydırılır ("hue shift"); sayı değil gözle ayarlanır (kaynak). Yumuşak yüzeyde kayma az tutulur.
- Bir odada: duvar ve zemin **düşük doygunluk ve düşük iç kontrast**, eşya orta, karakter ve küçük vurgular en yüksek kontrast. Denetim: görüntü gri tonlamaya çevrilince karakter ve her büyük eşya seçilebilmeli (kaynak).
- Bir odada en fazla 1 ana vurgu rengi ve 1 yardımcı vurgu (yastık, perde, halı, nevresim aynı aileden).

### 2.3 `Bias` tuzağı

`Bias` tüm yüzleri kaydırır ve 0-3'e kırpar. `+1`: üst = sol = 3. `-1`: sağ yüz = dış çizgi rengi. Parçaları ayırmak için `Bias` yerine **ayrı rampa** kullanın ya da yalnız `-1` (arkadaki, içerideki parçalar için) kullanın. `Bias = +1` yalnızca 2 px'ten ince şeritlerde (kenar çıtası) kabul edilebilir.

## 3. Dış çizgi, selout, kenar vurgusu

Kaynaklardan ortak ilkeler: dış çizgi nesnenin kendi renginin koyusudur, siyah şart değildir; ışık alan kenarda daha açık, gölgede daha koyu olur ("selout"); yere basan nesnenin alt çizgisi yumuşatılır, yoksa havada durur gibi görünür; iç çizgi yüzeyden yalnız bir ton koyu olur.

Uygulama kuralları (öneri):

1. Silüet, üstü boşluğa bakan üst yüzde: ton 1. Sağ ve alt silüet: ton 0. Sol silüet: ton 0.
2. Zemine değen alt kenar: çizgi yerine temas gölgesi (4. bölüm).
3. **Üst-ön kenar vurgusu**: üst yüzün sol/sağ yüze döndüğü 1 px'lik sıra `Pal.Light(renk, 0.2)`. Ton 3 zaten en açık olduğundan vurgu rampanın dışından gelir.
4. **Ön dikey köşe**: sol yüzle sağ yüzün birleştiği sütun 1 px açık.
5. **Yarık çizgisi** (kapak arası, çekmece arası, minder arası): 1 px, yüzeyden 1 ton koyu; ton 0 yalnızca gerçek boşluk (eşya altı, rafın içi).
6. Aynı renkte iki parça üst üste geliyorsa araya mutlaka vurgu ya da yarık çizgisi girer.
7. Çizgi üstüne çizgi (2 px'lik koyu şerit) olmaz. İki eşya yan yana ise kenarları ya 1 birim aralıklı ya tam bitişik olur; "neredeyse değen" kenarlar (teğet) okumayı bozar (kaynak).

## 4. Gölge ve temas gölgesi

Doğrulandı: şimdiki `Shadow()` ayak izinin içine oturan bir elips; köşeler boş kalır, büyük kısmı eşyanın altında kaybolur ve `(+1, +2)` kayması ışığın geldiği yöne doğrudur.

Öneri:

- **Temas gölgesi**: ayak izine uyan dikdörtgen baklava, her yöne 1 birim taşan, `%22` siyah (`0x38000000` uygundur). Yuvarlak nesnede elips.
- **Dip çizgisi**: eşyanın gölgeli (+i) yüzünün dibinde zeminde 1 px daha koyu (`%35`).
- **Ayaklı eşya** (masa, sandalye, kanepe ayaklı): gölge gövdenin izi kadar, ayaklar arasından görünür; altta ton 0 boşluk eşyayı "kaldırır".
- **Duvar dibi**: uzak duvarların önünde zeminde 3 px'lik, 2 kademeli gölge bandı.
- **Duvara asılan** (ayna, tablo, üst dolap, raf): altında ve sağında 1 px koyu.
- Gölge kademelidir (en çok 2 alfa değeri); bulanık geçiş ve her yerde dama dithering yoktur.
- Yön tutarlılığı: uzun düşen gölge çizilecekse tüm sahnede aynı yöne (ışığın tersine) düşer. İç mekânda yalnız temas gölgesi çoğu zaman daha temiz görünür.

## 5. Malzeme tarifleri

Genel: parlaklık vurgusu pürüzsüz yüzeyde küçük ve keskin, metalde yanında koyu bantla, mat yüzeyde yok denecek kadar azdır (kaynak). Aşağıdaki doku kuralları öneridir; ekranda 8x4 px'ten küçük yüze doku konmaz.

- **Ahşap**: damar parçanın uzun ekseni boyunca; her 3 birimde bir, 1 px, 1 ton koyu, **kesik** çizgi (5-9 px dolu, 2-4 px boş; faz tahtadan tahtaya `City.Hash` ile kayar). Büyük üst yüzeyde 1-2 budak (2 px). Tahta/panel eki tam çizgi. Uç damarı (kesit) yüzü 1 ton koyu.
- **Kumaş (döşeme)**: mat; spekülar yok. Minder sınırında 1 px dikiş; ön üst kenarda 1 px açık biye; büyük yüzde (12x8 üstü) seyrek tek piksel dokuma (her 4 pikselde bir, çapraz ızgara) ya da 2 px'lik iki şerit. Yastık: köşeleri 1 px kırpık (pahlı), ortada 1 px koyu çukur.
- **Metal / çelik / krom**: yüzün üçte birinde 1 px dikey açık şerit, hemen yanında 1 px koyu; musluk ucunda tek beyaza yakın nokta.
- **Cam (pencere, vitrin, duş)**: sol üstte biri uzun biri kısa iki paralel çapraz parıltı; pencerede üst açık, alt koyu. `RMat.Glassy` eğik parıltıyı yalnız 12 px'ten geniş katıda çizer.
- **Seramik / porselen**: beyaz rampa; ağız kenarının ışık alan köşesinde 1-2 px parlak; iç çanak 1 ton koyu, dibinde gider (1 px koyu).
- **Ayna**: açık mavi-gri, tek geniş çapraz bant; 1 px çerçeve gölgesi.
- **Ekran**: kapalıyken neredeyse siyah + 1 çapraz yansıma; açıkken `RMat.Lamp` ve 2-3 renk bloğu. Yalnız izleyen varsa açık.
- **Su**: yalnız kullanımda; düz açık mavi + 2-3 hareketli açık piksel; kenarla su arasında 1 px porselen görünür.
- **Halı**: düz zemin, 2 kademeli bordür, kısa kenarlarda 1 px saçak (1 dolu 1 boş), ortada tek motif. Desen kontrastı mobilyadan düşük.
- **Bitki**: `RMat.Leaf` küreleri + saksı ağzında 1 px kenar + toprak (koyu üst).
- **Taş / mozaik tezgâh**: seyrek 1 px açık ve koyu benek (yüzeyin %5'inden az).

## 6. Dithering sınırları

Kaynak: dithering küçük ve hareketli sprite'larda gürültü olur; büyük yüzeylerde ve az renkli geçişlerde işe yarar; doku aracı olarak kötüye kullanılması sık hatadır.

İzin verilen: merdiven boşluğunun derine kararması, gece ışık havuzunun en dış halkası, 20x20 px'ten büyük duvar geçişi. Yasak: mobilya yüzleri, karakterler, hareket eden şeyler, dış çizgi, 16x16'dan küçük her şey. Yalnız 2x2 dama; üç rengi birlikte karıştırma.

## 7. Küçük ölçekte ayrıntı hiyerarşisi

Her eşyada sırayla (üsttekiler olmadan alttakilere geçilmez):

1. **Silüet**: bir bakışta ne olduğu belli (kanepe = iki kolçak + yüksek sırt; yatak = başlık + yastık + yorgan).
2. **Ana kütleler**: gövde, üst tabla, ayak/baza ayrı ton ya da ayrı rampa.
3. **Bölümler**: kapak, çekmece, minder ekleri (yarık çizgisi).
4. **İşlev parçası**: kulp, düğme, musluk, ocak gözü.
5. **Vurgu ve doku**: kenar ışığı, damar, parıltı.
6. **Yaşam izi**: üstünde 1-2 küçük nesne (kitap, bardak, vazo, kumanda).

Piksel bütçesi (ekran boyu): 20x20 üstü yüz 1-6; 8-20 arası 1-4 ve kenar ışığı; 8'in altı yalnız silüet + 1 vurgu. Tek başına duran, çevresiyle ilişkisiz piksel gürültü sayılır; ayrıntı en az 2 px'lik kümeler hâlinde verilir (kulp noktası gibi bilinçli istisnalar dışında).

Net olmak ayrıntıdan önce gelir: sığmayan parça çizilmez.

## 8. Eşya tarifleri ve yönleri

**Yön kuralı (hepsi için):** eşyanın ön yüzü odanın içine bakar. Kuzey (j=0) duvarına dayanan eşyanın önü `+j`, batı (i=0) duvarına dayananın önü `+i`. Yakın (kesik) duvarlara dayanan eşyanın önü `-i`/`-j` olur ve **görünmez**: oraya yalnız alçak, arkası da anlamlı şeyler konur (kanepe sırtı, yatak ayak ucu, alçak konsol, bitki). Kapaklı, çekmeceli, ekranlı hiçbir şey oraya konmaz. Ön ayrıntı yalnız ön yüze çizilir; yan yüz sade kalır.

Aşağıda `u` eşyanın eni, `v` derinliği boyuncadır.

### 8.1 Kanepe ve berjer
Parçalar: 4 kısa ayak (3 px, koyu ahşap) ya da 2 px içeride baza; oturma kasası (z 3-7); her kişi için ayrı oturma minderi (z 7-9, aralarında 1 birim boşluk); sırt kasası (z 3-17); ayrı sırt minderleri; iki kolçak (en 4, z 12, üstü pahlı); 1-2 kırlent; isteğe bağlı kola atılmış battaniye. Çeşit: düz kollu, yuvarlak kollu (kolçak üstüne yatay frustum), L köşe, ahşap ayaklı iskandinav, kapitone (sırtta 1 px nokta ızgarası).

### 8.2 Yatak
Baza (z 0-5, 1 birim içeride), şilte (z 5-10, krem), çarşaf kenarı, yastık(lar), yorgan (şiltenin iki yanından 1 birim sarkar, 2 px aşağı), göğüs hizasında 3 birimlik katlanmış beyaz çarşaf bandı, başlık (z 21; ahşap panelli, döşemeli ya da metal parmaklıklı), isteğe bağlı ayak ucu. Başlık **uzak duvara** dayanır (kuzeyde `-j`, batıda `-i`). Ayak ucunda battaniye ya da puf çeşit sağlar.

### 8.3 Gardırop
Baza (z 0-2, içeride); 2-4 kapak, her biri gövdeden **1 birim dışarıda ayrı kutu**, aralarında 1 birim gövde görünür (otomatik yarık); kapak başına dikey çubuk kulp (1x1x6, 1 birim daha dışarıda); üstte 1 birim taşan korniş. Çeşit: aynalı orta kapak, alt çekmeceli, sürgülü (iki kanat farklı derinlikte, gömme kulp), açık raflı yan modül. Pencere ve kapı önüne konmaz; yalnız tam yükseklikte uzak duvara dayanır.

### 8.4 Komodin ve şifonyer
Gövde + ince ayak + 1 birim taşan tabla + her biri ayrı çıkıntılı kutu olan 2-4 çekmece + `Dot` ya da 1x3 kulp. Üstünde abajur (frustum), kitap, saat.

### 8.5 Kitaplık
Dolu kutu **çizilmez**. İki yan tahta (en 1), arka tahta (öne bakan yüzün tam gerisinde, 1 birim, koyu), 4 raf tahtası, üst ve baza. Kitaplar arka tahtanın önünde, ön yüzden 1 birim içeride durur: en 1-2 birim, boy değişken, 5-6 renk, ara sıra yatık yığın, vazo ya da boşluk.

### 8.6 TV ünitesi ve televizyon
Alçak gövde, 2-3 çıkıntılı kapak/çekmece, ayaklar; ekran ince (v 1-2), 1 birim çerçeve, ayak ya da duvara asılı. Ekran oturanlara bakar. Pencereyi kapatmaz.

### 8.7 Masalar ve sandalyeler
Tabla (kalınlık 2, 1 birim taşan), tabla altında 1 px etek, 4 ayak (1x1, köşeden 1 içeride) ya da orta ayak; üstünde örtü/runner, tabak, bardak. Sandalye: oturak, 4 ayak, sırtta 2 dikme + 1-2 yatay çıta (dolu levha değil); sırt masadan uzak tarafta. Çalışma masasında monitör arkası görünür yüzse kablo ve ayak çizilir.

### 8.8 Mutfak
Tek sıra modül: baza 2 px içeride koyu; her modülde çıkıntılı kapak + üstte çekmece + yatay çubuk kulp; tezgâh 2 px kalın, 1 birim taşan, taş rengi; arkasında fayans (z 18-29, 1 px derz); üstte dolap dizisi ve davlumbaz. **Fırın**: kapak ayrı kutu, içinde koyu cam, üstünde yatay kulp, 3-4 düğme (`Dot`); tezgâhta 4 göz. **Eviye**: tezgâhta koyu çanak (içeri bakış için ton 1-0), yaylı musluk. **Buzdolabı**: iki ayrı çıkıntılı kapak (aralarında gölge yarığı), dikey kulplar, üstte 1-2 magnet. Pencere alt dolapların üstüne denk gelebilir (denizlik 18 = tezgâh); üst dolap ve buzdolabı pencere önüne gelmez.

### 8.9 Banyo
**Küvet**: dış gövde + 4 kenar kutusu (ağız genişliği 2) + içeride 3 px aşağıda taban; **boşken** beyaz-gri iç ve gider; musluk ve duş başlığı kısa kenarda; isteğe bağlı perde. Dolu kutu üstüne su plakası koyma. **Lavabo**: ayaklı ya da dolaplı; çanak 4 kenar + alçak taban; ayna, raf, diş fırçası bardağı, yanda havlu. **Klozet**: duvara bitişik rezervuar, oval oturak (8 kenarlı frustum), kapak; yanında kâğıtlık. **Çamaşır makinesi**: önde yuvarlak kapak (dışarıda ince frustum, içinde koyu cam), üstte panel ve düğmeler. Su, buhar, tambur dönüşü yalnız `life` kullanımda dediğinde ve her karede ayrı çizilir.

### 8.10 Giriş holü
**Posta kutuları**: duvara gömük panel, 5x5 gözler, her gözde 1 px yarık ve daire numarası plakası; zemine değil z 18-38 arasına asılı. **Asansör**: duvara gömülü (10.6'daki niş mantığı): 1-2 birim dışarı taşan metal söve, geride iki kanat, ortada 1 px yarık, yanda çağrı paneli, üstte kat göstergesi. Duvarın önünde duran dolap gibi olmamalı.

### 8.11 Çeşitlilik (parametrik)
Her tür için eksenler: malzeme/rampa, ayak tipi (blok, konik, metal, baza), ön yüz (düz kapak, camlı, çekmeceli, açık raf), kulp (nokta, çubuk, gömme), üst süs, oran (en/boy). Daire tohumundan **bir tema** seçilir (ör. açık meşe + adaçayı; ceviz + hardal; beyaz + lacivert; vişne + krem; metal + antrasit) ve dairedeki tüm eşyalar ona uyar. Duvar rengi, zemin tipi, perde ve halı da temadan gelir; iki komşu daire aynı temayı almaz. Eşyaya "yaşam izi" nesneleri tohumla eklenir.

## 9. Karakter ve eşya katmanları

### 9.1 Oturma
Kaynak: Habbo'da eşya "dilimlere" ayrılır, ör. sandalye kolu avatarın önünde çizilsin diye ayrı katmandır; The Sims 1 sprite'larında piksel başına derinlik (z-buffer) vardır. Bu projede karşılığı: eşyayı parçalara bölüp her birine **kişinin kutusuyla en az bir eksende ayrık** bir `Box3` vermek.

Kural: kişiden **büyük i ya da büyük j** tarafında duran parça kişiden sonra çizilir.

| Oturan nereye bakıyor | Önce (arkada) | Sonra (önde) |
| --- | --- | --- |
| +j (izleyiciye, sol) | sırtlık, -i kolçak, oturak | +i kolçak |
| +i (izleyiciye, sağ) | sırtlık, -j kolçak, oturak | +j kolçak |
| -j (sırtı bize) | -i kolçak, oturak | sırtlık, +i kolçak |
| -i (sırtı bize) | -j kolçak, oturak | sırtlık, +j kolçak |

- Parça kutusu ile kişi kutusu örtüşmemeli: ör. sırtı bize dönük kanepede sırtlık `J0 >= kişi.J1`.
- Oturak kutusunun `Z1` değeri kişinin kutusunun `Z0` değerinden küçük olmalı.
- `RayScene.BeginGroup` + `RenderGroups(true, n)` tam bunun içindir: kanepe tek sahne olarak bir kez çizilir (tek dış çizgi, dikiş izi yok), parçalara ayrılır.
- Kalça oturma yüzeyinde (z 9), kişinin ayakları zeminde ve oturağın **dışında/önünde**; sırtı bize dönükse sırtlık (z 17) belden omuz altına kadar örter, omuz ve baş görünür.
- Kişi oturağın derinliğinin sırtlığa yakın yarısında oturur; kenarda tünemez, sırtlığın içine girmez.
- Oturulan minder 1 px çökük çizilirse temas hissi artar.

### 9.2 Ayakta kullanım
Tezgâh, lavabo, ocak önünde kişi eşyadan 0,3-0,4 m uzakta, ona dönük; elleri tezgâh hizasında (z 18). Kapak açma, su, buhar kişinin yanında ayrı çizilir.

### 9.3 Yatma
Katman sırası: (1) baza, şilte, başlık, yastık; (2) kişi; (3) yorgan.

- Baş başlık tarafında: başlık `-j` ucundaysa yön 2 (`Heading.South`), başlık `-i` ucundaysa yön 0 (`Heading.East`). Başın `-u`'da olduğunu unutma.
- Baş yastığın üstünde (şilteden 2 px yukarıda), gözler kapalı.
- Yorgan omuz hizasından ayak ucuna; üstünde **beden kabartısı**: gövde boyunca 2-3 px yükselen, bacaklarda daralan yumuşak sırt (2-3 pahlı hull), ayak ucunda küçük tepe. Kabartının +i yanı 1 ton koyu. Kenarda 3 birimlik katlanmış çarşaf bandı, kollar istenirse bandın üstünde.
- Yorgan altındaki gövde ve bacaklar hiç çizilmez (yalnız baş/omuz parçaları çizilsin ya da yorgan bunları tamamen örtsün).
- Yorgan kutusunun `Z0` değeri kişi kutusunun `Z0` değerinden büyük olmalı ki sonra çizilsin.
- Boş yatakta kabartı yok; yorgan düz ya da bir köşesi açık (yeni kalkmış).
- Benzer oyun paketlerinde "şişkin yorgan" ayrı hazır parça olarak çizilir (kaynak).

### 9.4 Küvet ve klozet
Küvette kişi: önce küvetin arka kenarları ve iç taban, sonra kişi (yalnız su üstü: baş, omuz), sonra su yüzeyi ve ön kenarlar. Klozet ve duş mahremiyet için sade tutulur (kapalı perde, silüet).

## 10. Duvar, pencere, kapı, niş

### 10.1 Kesit görünüm
Arkadaki iki duvar tam yükseklikte, öndeki iki duvar alçak kesilir (The Sims'teki duvar görünümü mantığı, kaynak). Mevcut: yakın duvar z 9, bölmeler z 12 ve farklı başlık renkleri.

Bölme ve köşe kuralları (öneri):

- Tüm alçak duvarlar **aynı yükseklik** (11 px), **aynı kalınlık** (3 birim), **aynı başlık rengi**.
- Parçalar duvar ağından üretilir: düğüm = köşe/T/artı noktası. Her parça iki uçta yarım kalınlık uzatılır ya da düğüme 3x3'lük köşe bloğu konur; köşede çentik ya da çift çizgi kalmaz.
- Aynı doğrultudaki bitişik parçalar tek parça yapılır (sıralama için en çok 2 karoluk kesilse de aynı sahnede `RenderGroups` ile).
- Bölme dış duvara kadar uzanır ve oraya aynı başlıkla bağlanır.
- Kapı boşluğu 0,9 m (14 birim; şimdi 24): iki yanda 2 px daha yüksek söve, zeminde 1 px eşik.
- İsteğe bağlı: arkasında hiçbir şey saklamayan bölme tam boy yapılabilir; aksi hâlde alçak kalır.

### 10.2 Eşya ve duvar ilişkisi
- **Boyu 12 px'i çok aşan eşya (gardırop, buzdolabı, kitaplık, üst dolap, ayna, tablo) yalnız iki uzak duvara dayanır.** Alçak bölmeye dayanan yüksek eşya boşlukta durur gibi görünür.
- Her uzak duvar için dolu aralık listesi tutulur: pencere, kapı, niş. Yüksekliği pencere denizliğini (18) aşan eşya, pencere aralığı + 2 birim payla çakışamaz. Kapı önünde ve kapı kanadının süpürdüğü yerde hiçbir şey olmaz.
- Pencere altı: radyatör, alçak konsol, kanepe sırtı, yatak başlığı (denizliği az geçebilir).

### 10.3 Pencere
Derinlik şart (kaynak: pencere duvara 2 px kadar geri itilir, denizlik çıkıntı yapar).

- Cam, duvar yüzünden 2 birim geride: kuzey duvarında ekranda `(+2, -1)` kaydır, batı duvarında `(-2, -1)`.
- Görünen iç yanak: kuzeyde köşeye yakın (küçük i) yanak, ton 1; batıda küçük j yanağı, ton 2. Denizlik üstü ton 3, altında 1 px gölge, duvardan 1-2 birim taşar. Üst iç yüz görünmez.
- Kasa 1-2 px; kayıtlar 1 px; yatay kayıt duvarın 2:1 eğimini izler; cam gözü en az 6x8 px.
- Çeşit: iki kanatlı, üç bölmeli, sürme balkon kapısı, kemerli olmayan yüksek dar, denizlikte saksı.
- Gündüz camın ardında gök ve karşı bina silüeti; gece koyu lacivert ve 2-4 sarı komşu penceresi.

### 10.4 Perde
Duvardan 1-2 birim önde korniş çubuğu (pencereden iki yana 3 birim taşar); iki kanat, her biri 4-6 birim, toplanmış. Kıvrım: dikey şeritler 2-1-2-1 px, tonlar 2-1-3 dönüşümlü; kıvrım outline ile değil tonla anlatılır. 1/3 yükseklikte bağ bandı; etek 1 px koyu ve dalgalı; boy ya denizlik altı 3 px ya zemine. Tül: camın önünde yarı saydam beyaz (`Glaze` alfa 60-80) ve 3 px'te bir dikey çizgi. Perde dolap ve başka eşyayla çakışmaz.

### 10.5 Kapı
Söve 1-2 birim dışarı taşan 3 parça; kanat 1 birim geride; 2 gömme panel (üst/sol kenarı koyu, alt/sağ kenarı açık: içeri basık okunur); kulp z 21; altta eşik, önünde paspas. Daire kapısında göz deliği, numara, zil.

### 10.6 Merdiven boşluğu ve niş (derinlikli)
Geometri (hesap, `x = i - j`, `y = (i+j)/2 - z` için): bakış ışını içeri doğru `(-1,-1,-1)` gider. Kuzey duvarındaki bir açıklıktan bakınca:

- **Sol iç yan** (küçük i, +i'ye bakar) ve **niş tabanı/basamaklar** görünür; sağ yan ve tavan görünmez.
- Görülebilen derinlik en çok **açıklık eni** kadar ve noktanın tabandan yüksekliği kadardır. 14 birimlik açıklıkta derinliği 50 birim yapmanın faydası yoktur.
- Uzağa doğru **yükselen** basamakların rıht (+j) ve basamak yüzleri görünür; çok iyi okunur.
- Uzağa doğru **inen** basamakların yalnız ince bir şeridi görünür (4 birim basamak, 3 px rıhtta yaklaşık dörtte biri).

Tarif (öneri):

- Açıklık: eni 40 birim (iki kol; tek kolda en az 24), yüksekliği 44 px; kuzey duvarında, kapı ve pencereden uzak, kendi aralığında.
- Sol yarı **çıkan kol**: uzağa yükselir; basamak başına 3 px rıht, 4 birim derinlik; rıht ton 2, basamak ton 3, her basamakta 1 px açık burun çizgisi. 5-6 basamak yeter. Sol iç duvarda küpeşte.
- Sağ yarı **inen kol**: karanlığa giden boşluk; 3 basamak burnu çizgisi giderek koyulaşır; önünde korkuluk.
- Derinlik tonu: her basamakta koyu renge %10-12 daha karıştır; son bölümde 2x2 dithering ile siyaha.
- İki kol arasında dikme ve 18 px küpeşte (eğimli ince hull).
- Açıklık çevresinde 2 px söve; zeminde niş ağzı boyunca taş eşik.
- Önünde en az 20 birim (1,2 m) **boş sahanlık**: yolluk, halı, saksı, posta kutusu, kişi bekleme noktası yok.
- Çizim: niş içi kabuk (`RoomShell`) resminin parçası, açıklık çokgenine kırpılır. Merdivendeki kişi `-j` yönünde ilerlerken basamak başına `Lift += 3`, aynı çokgene kırpılır, 5. basamaktan sonra solarak kaybolur.

Türkiye ve Almanya kaynaklarında konut basamağı için rıht kabaca 16-18 cm, `2 x rıht + basamak = 60-65 cm` kuralı geçer; yukarıdaki 3 px / 4 birim buna yakındır.

## 11. Zemin

- Tüm derz ve tahta çizgileri `i` ya da `j` eksenine paralel (2:1). Uçlar tam sayı olmalı ki basamak düzeni bozulmasın.
- **Parke**: tahta eni 4 birim, boyu 20-28, şaşırtmalı ek; taban ton 3, derz ton 2; tahtaların %15-20'si bir tık farklı. Balıksırtı yalnız salonda ve düşük kontrastla.
- **Seramik**: banyo 6 birim, mutfak 8 birim, giriş holü 10 birim (şimdi 24 birim, yani 1,5 m'lik dev karo). Derz 1 px, 1 ton koyu. Dama deseni istenirse **aynı rampanın** 3 ve 2 tonu; kırmızı-beyaz gibi sert kontrast kullanılmaz.
- **Halıfleks**: düz + seyrek benek; kenarda 1 px süpürgelik gölgesi.
- Oda değişiminde 1 px eşik çizgisi.
- Halı eşya grubunun altında ortalanır (salon: kanepe önü ayakları halıda); merdiven, ıslak hacim ve kapı süpürme alanına girmez.
- Zemin her zaman eşyadan daha sakin görünür.

Uzak duvarlar: süpürgelik 2 px, köşede 1 px koyu dikey çizgi, üstte 4 px başlık; duvar kâğıdı yalnız 1 ton farkla (ince çizgili, küçük motif) ve odaya göre değişir; banyoda z 0-36 fayans; mutfakta tezgâh arkası fayans. Konutta her odaya aynı lambri konmaz.

## 12. Gündüz ve gece ışığı

Doğrulandı: gece `Pal.Level = 0.88`, `Warmth = 0.35`; gündüzle farkı çok az, lamba havuzu yok.

Öneri:

| Durum | Taban | Ek |
| --- | --- | --- |
| Gündüz | Level 1.0 | pencereden zemine düşen açık yama (var), lambalar kapalı |
| Akşam | Level 0.92, sıcak | yama turuncu, lambalar yanık |
| Gece, odada uyanık biri | Level 0.72, hafif mavi | lamba havuzları |
| Gece, uyunan/boş oda | Level 0.6, mavi | yalnız ay ışığı yaması, belki gece lambası |

- Lamba havuzu: zeminde 2:1 elips, 3 kademe (iç yarıçap sırasıyla yaklaşık 8 / 16 / 24 birim; alfa 44 / 28 / 14; renk `Pal.WarmLight`). Kademeler keskin; bulanık geçiş yok.
- Lamba yakınındaki duvarda aynı renkte yarım elips; abajur `RMat.Lamp`.
- Işık havuzu oda sınırına (alçak duvara) kırpılır, yan odaya taşmaz.
- Sıcak ışık / soğuk gölge karşıtlığı geceyi okutur (kaynak). Her şeyi eşit karartmak okumayı bozar; karakterler en az bir kademe aydınlık kalır.
- TV ve bilgisayar ışığı soğuk mavi, yalnız açıkken.
- Dinamik ışık eşya sprite'ını yeniden üretmeden, üstüne saydam çokgenle (`Glaze`) verilir. Eşya parlayacaksa gece sürümü ayrı anahtarla önbelleğe alınır (mevcut `roomLight`).

## 13. Işın izleyicide ayrıntı kazandırma

### 13.1 Altın kural: hiçbir ayrıntı yüzle aynı düzlemde olmasın
Yüze eklenen her şey o yüzden **en az 0,5 (tercihen 1) birim dışarıda** biter:

```csharp
// yanlış: gövde yüzü v'de, panel de v'de biter -> panel hiç görünmez
s.Box(body, 0, w, 0, v, 0, h);
s.Box(door, 1, w - 1, v - 0.5, v, 3, h - 3);
// doğru: panel 1 birim dışarıda
s.Box(door, 1, w - 1, v - 0.5, v + 1, 3, h - 3);
```

Ayak izini aşmamak için gövdeyi 1 birim geri çek (`0..v-1`), ön parçaları `v`'de bitir. Aynı kural üst yüz için de geçerli.

### 13.2 Girinti yalnız çevresini yükselterek yapılır
Katılar dışbükeydir, çıkarma yoktur. Çukur (lavabo, küvet, raf) = alçak taban + 4 kenar kutusu. Çekmece yarığı = aralıklı ön kutular, arada geride kalan koyu gövde.

### 13.3 İnce katı sınırları
Piksel başına tek ışın atılır. Kalınlığı 1 birimden az katı kaybolur ya da kesik görünür: en az 1; koordinatları tam sayıya oturt; `j` boyunca uzayan parçalarda çift sayı uzunluk 2:1 basamağı temiz verir. Tek piksellik düğme/göz için `Dot()`.

### 13.4 Pahlı kutu (yumuşak eşya silüeti)

```csharp
public void Bevel(RMat m, double u0, double u1, double v0, double v1, double z0, double z1, double c)
{
    List<double> p = new List<double>();
    for (int a = 0; a < 2; a++) for (int b = 0; b < 2; b++) for (int d = 0; d < 2; d++)
    {
        double u = a == 0 ? u0 : u1, v = b == 0 ? v0 : v1, z = d == 0 ? z0 : z1;
        double su = a == 0 ? c : -c, sv = b == 0 ? c : -c, sz = d == 0 ? c : -c;
        p.AddRange(new[] { u + su, v, z + sz,  u, v + sv, z + sz,  u + su, v + sv, z });
    }
    Hull(m, p.ToArray());
}
```

Not: bu nokta kümesi 12 kenarın hepsini pahlar; `c` 1-2 tutulmalı ve sonuç görüntüde kontrol edilmeli. Pah silüeti yumuşatır ama kenar vurgusu **vermez** (üst zaten ton 3); vurgu 13.6'dan gelir. Eğik parçalar (konik ayak, eğimli sırtlık, küpeşte) doğrudan `Hull` noktalarıyla, yuvarlaklar `Frustum` (8 kenar) ile yapılır.

### 13.5 Yüzeye desen (damar, dikiş, derz)
`RMat`'a isteğe bağlı bir işlev eklenir; vurulan nokta ışından bellidir:

```csharp
public Func<double, double, double, int, int> Pattern;   // i, j, z, yüz (0 üst, 1 +j, 2 +i, 3 diğer) -> ton farkı

// Raster içinde, ton hesaplandıktan sonra:
double hi = oi - best, hj = oj - best, hz = oz - best;
int face = bnz > 0.9 ? 0 : bny > 0.9 ? 1 : bnx > 0.9 ? 2 : 3;
if (m.Pattern != null) tone = Math.Max(0, Math.Min(3, tone + m.Pattern(hi, hj, hz, face)));
```

Böylece yüzlerce incecik katı yerine tek katıda temiz 1 px çizgiler çıkar ve çizgiler izometriye kendiliğinden uyar.

### 13.6 Kenar geçişi (vurgu ve temas)
Yayımlanmış piksel-3B boru hatları derinlik ve normal farkından kenar bulur: derinlik farkı dış sınırı, normal farkı iç kırığı verir; vurgu yalnız dışbükey kenara uygulanır (kaynak). Burada karşılığı, her piksel için yüz kodunu ve vurulan noktayı saklayıp bir geçiş yapmaktır:

- İki komşu pikselin vuruş noktaları arasındaki uzaklık 2,5 birimden küçükse yüzey sürekli sayılır.
- Sürekli + üstteki piksel "üst yüz", alttaki "yan yüz": üstteki pikseli `Pal.Light(c, 0.2)` yap.
- Sürekli + soldaki "+j", sağdaki "+i": soldakini açıklaştır.
- Süreksiz ve üstteki/soldaki komşu daha yakınsa (`i + j + z` büyük): bu pikseli `Pal.Shade(c, 0.22)` yap (temas/AO çizgisi).
- Kapatma bayrağı olsun (`NoEdge`): küçük kitaplar, yapraklar, karakterler için.
- Sıra: renklendirme, kenar geçişi, dış çizgi, `Dot`.

Bu geçiş yalnız ev eşyalarında açılmalı; şehir sprite'larını değiştirmemeli.

### 13.7 Gruplar
`BeginGroup`/`RenderGroups`: oturma (9.1), yorgan (9.3), küvet (9.4), niş korkuluğu için.

### 13.8 Çalışma yöntemi
Her eşya için: parçaları gerçek ölçüyle listele; 3-12 katıyla kur; sprite'ı tek başına 6x büyüterek bak; sonra sahnede 1x ve 2x'te karakterle yan yana bak; 14. bölümdeki soruları yanıtla. `tools/dev/homes.ps1` ev görüntülerini üretir. Ayrıca bir "eşya tabakası" (tüm türler ve çeşitler yan yana) üreten betik tavsiye edilir.

## 14. Amatör görünüm denetim listesi

Her soru bir görüntüye bakılarak yanıtlanır. **"Hayır" ise hata vardır.**

| No | Hata | Denetim sorusu |
| --- | --- | --- |
| 1 | Ölçek kopukluğu | Ayakta yetişkin kapının yaklaşık dörtte üçü boyunda mı (33/42)? |
| 2 | Dev ya da oyuncak eşya | Yatak boyu yatan insandan en çok birkaç birim uzun mu? |
| 3 | Üstüne çizilmiş oturan | Kalça oturma yüzeyinde ve sırtı bize dönükse sırtlık gövdenin önünde mi? |
| 4 | Ters yatma | Baş başlık tarafında, yastığın üstünde mi? |
| 5 | Örtüsüz uyku | Omuzdan aşağısı yorganın altında ve yorganda kabartı var mı? |
| 6 | Yanlış yön | Kapaklı/ekranlı her eşyanın önü odaya (görünür tarafa) bakıyor mu? |
| 7 | Cam önü eşya | Tüm pencereler yüksek eşyadan tamamen açık mı? |
| 8 | Boşlukta duran dolap | Her yüksek eşya tam boy bir duvara dayanıyor mu? |
| 9 | Düz kutu | Her kutu parçada üst, sol, sağ yüz ayrı tonda mı? |
| 10 | Ayrıntısız yüz | 20x20'den büyük her ön yüzde en az bir bölüm çizgisi ve bir işlev parçası görünüyor mu? |
| 11 | Erimiş parçalar | Bitişik aynı renk parçalar vurgu ya da yarıkla ayrılıyor mu? |
| 12 | Havada duran eşya | Her eşyanın tabanında temas gölgesi görünüyor mu? |
| 13 | Çelişen ışık | Sahnedeki her nesnede sol yüz sağ yüzden açık mı? |
| 14 | Yastık gölgeleme | Düz yüzler tek ton mu (kenardan ortaya geçiş yok mu)? |
| 15 | Kirli çizgi | 2:1 kenarlarda basamaklar düzenli, çift piksel ve kopukluk yok mu? |
| 16 | Gürültü | Anlamsız tek pikseller ve mobilyada dithering yok mu? |
| 17 | Bağıran zemin | Gri tonlamada eşya ve insan zeminden hemen ayrılıyor mu? |
| 18 | Dev karo | Zemin karosu bir insanın omuz genişliğinden çok büyük değil mi? |
| 19 | Kendiliğinden su/ışık | Su, buhar, ekran yalnız kullanan varken mi görünüyor? |
| 20 | Kopuk duvar | Alçak duvarların her köşe ve T birleşimi çentiksiz, aynı yükseklikte mi? |
| 21 | Yassı pencere | Pencerede iç yanak ve denizlik derinliği görünüyor mu? |
| 22 | Eğimsiz duvar öğesi | Duvardaki her yatay çizgi duvarın eğimini izliyor mu? |
| 23 | Yapıştırma merdiven | Merdiven duvarın içine giriyor, önü boş ve altında halı yok mu? |
| 24 | Çakışma | Hiçbir eşya başka eşyanın, duvarın ya da perdenin içinden geçmiyor mu? |
| 25 | Mixel | Her şey aynı piksel boyunda mı (büyütülmüş sprite yok mu)? |
| 26 | Kopya daireler | İki farklı daire görüntüsü yan yana konunca renk teması ve en az 3 eşya tasarımı farklı mı? |
| 27 | Boş vitrin | Her odada en az 3 küçük yaşam izi (kitap, bardak, havlu, terlik) var mı? |
| 28 | Gece aynı gündüz | Gece görüntüsü küçük önizlemede gündüzden ayırt ediliyor mu? |

## 15. Emin olunamayanlar

- 2,3 figür katsayısı ve 16 birim/m ölçeği hesapla seçildi, çizilip görülmedi; ilk iş bir deneme odası olmalı. Diğer araştırma belgelerindeki daire planı ölçüleriyle birlikte karara bağlanmalı.
- 13.4 ve 13.6'daki kod taslakları derlenip denenmedi.
- Habbo avatar ölçüsü ikincil bir kaynaktan; The Sims karo boyu yalnız oyuncu tahmini. Project Zomboid ve Stardew wiki sayfaları erişimi reddetti.
- Türkiye merdiven ölçüleri arama özetinden alındı, resmî yönetmelik metninden doğrulanmadı.
- Lamba havuzu alfa değerleri ve gece taban seviyeleri gözle ayarlanmalı.
- Perde, yorgan kabartısı ve niş merdiveni için piksel art'a özgü güvenilir öğretici az bulundu; tarifler geometri ve genel ilkelerden türetildi.

## Kaynaklar

Yıldızlı (*) bağlantıların sayfası açılmadı; yalnız arama özetindeki bilgi kullanıldı.

İzometri ve piksel tekniği
- [Pixel Parmesan: Fundamentals of Isometric Pixel Art](https://pixelparmesan.com/fundamentals-of-isometric-pixel-art/)
- [Pixel Parmesan: Dithering for Pixel Artists](https://pixelparmesan.com/dithering-for-pixel-artists)
- [Lospec: Pixel art outlines, part 2](https://lospec.com/articles/pixel-art-outlines-part-2-using-color)
- [Arne Niklas Jansson: pixel art tutorial](https://www.androidarts.com/pixtut/pixelart.htm)
- [SLYNYRD Pixelblog 41](https://www.slynyrd.com/blog/2022/11/28/pixelblog-41-isometric-pixel-art), [Pixelblog 54](https://www.slynyrd.com/blog/2025/1/23/pixelblog-54-isometric-pixel-art)
- [Pixel Grimoire (Medium)](https://medium.com/pixel-grimoire/how-to-start-making-pixel-art-4-f57f51dcfa02)*
- [OpenGameArt: shadow and light](https://opengameart.org/content/chapter-4-shadow-and-light)*
- [Türkçe piksel art ders notları](https://gusanmaz.github.io/comp-graphs/pixel-art/video-notes.html)
- [Shazoo: Punch Club sanat kılavuzu (Rusça)](https://shazoo.ru/2016/12/07/46717/shikarnoe-rukovodstvo-po-piksel-artu-ot-razrabotchika-punch-club)
- [DTF: izometride çizim (Rusça)](https://dtf.ru/id94357/959144-risuem-kamen-v-izometrii-podrobnyi-gaid)*
- [PixelJoint forumu: renk rampaları](https://pixeljoint.com/forum/forum_posts.asp?TID=15138)*

Oda, pencere, eşya
- [Clip Studio: isometric pixel room](https://tips.clip-studio.com/en-us/articles/4969), [cozy room](https://tips.clip-studio.com/en-us/articles/7070)
- [Tuts+: isometric pixel room](https://design.tutsplus.com/tutorials/how-to-create-an-isometric-pixel-art-room-in-adobe-photoshop--cms-28573), [apartment building](https://design.tutsplus.com/tutorials/create-an-isometric-pixel-art-apartment-building-in-adobe-photoshop--cms-23006), [coffee shop](https://design.tutsplus.com/tutorials/create-an-isometric-pixel-art-coffee-shop-in-adobe-photoshop--cms-23828)*
- [Teletype: izometrik oda (Rusça)](https://teletype.in/@kill_god/3GTUbiLz4)
- [Modern Interiors devlog: yatak ve şişkin yorgan](https://limezu.itch.io/moderninteriors/devlog/248378/259th-update-bedroom-revamp-3)*

Ölçek, katman, oyunlar
- [Neta: izometrik oran tuzakları](https://neta.art/blog/isometric-pixel-art-proportion-traps)
- [Sprixen: karo ve karakter boyları](https://sprixen.com/blog/isometric-pixel-art-tile-and-building-sizes)
- [Habbo figürü ölçümü aktaran bir GitHub kaydı](https://github.com/Luckystrike561/terrarium/issues/38)
- [HabboLife: eşya dilimleri soru-cevabı](https://habbolifeforum.com/t35375-com-summer-school-qa-feat-notmiceelf-part-4)
- [Blake Crosley: pixel art rooms](https://blakecrosley.com/blog/pixel-art-rooms-people-decorate)
- [The Sims Wiki: Wall](https://www.thesimswiki.com/wiki/Wall), [EA forumu: duvar görünümleri](https://forums.ea.com/discussions/the-sims-4-gameplay-en/inner-walls-wont-cut-away-anymore/8694620)*
- [The Sims 1 nesne yapımı notları (renk, z-buffer, alfa)](https://cyndersanity.github.io/sims-legacy-mod-guide/object-creation.html)*
- [Isometric Sprite Editor: parçalayıp sıralama](https://seanrich92.github.io/tools/isometric-sprite-editor)*
- [Godot forumu: izometrik merdiven](https://forum.godotengine.org/t/stairs-in-2d-isometric-game/112389)*

3B'den piksele
- [Alexander Ameye: edge detection outlines](https://ameye.dev/notes/edge-detection-outlines/)
- [David Holland: 3D pixel art rendering](https://davidholland.netlify.app/articles/3d-pixel-art-rendering)
- [ProPixelizer: outlines](https://propixelizer.github.io/docs/usage/outlines)*

Okunurluk, ışık, ölçüler
- [Game Developer: reducing visual confusion](https://gamedeveloper.com/design/how-to-reduce-visual-confusion-in-your-game)*
- [Bugnet: clarity over detail](https://bugnet.io/blog/readable-game-art-why-clarity-beats-detail)*
- [Adobe: pixel art colour palette](https://www.adobe.com/uk/products/firefly/discover/pixel-art-colour-palette.html)*
- [Studio Matrx: mobilya ölçüleri](https://www.studiomatrx.org/guides/furniture-ergonomics-guide-india)*, [Bassett: standart ölçüler](https://www.bassettfurniture.com/blog/standard-furniture-dimensions.aspx)*
- [BauNetz Wissen: basamak kuralları](https://www.baunetzwissen.de/treppen/fachwissen/treppenelemente/stufen-definition-begriffe-und-regeln-3352555)*
- [Emlak Kulisi: imar yönetmeliği merdiven maddesi](https://emlakkulisi.com/imar-yonetmeligi-merdiven/208097)*
