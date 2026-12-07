# Araştırma 2: daire planları, apartman çekirdeği ve eşya yerleşimi

Tarih: 2026-12-07. Kapsam: daire tipleri ve 20 plan şeması, merdiven/asansör/kat sahanlığı, giriş holü, eşya yerleşim kuralları (programla denetlenebilir biçimde). Çizim ajanı bu belgeyle internete bakmadan çalışabilsin diye bütün ölçüler metre cinsindendir.

## 0. En kısa özet

- Bugün bütün daireler aynı plandan çıkıyor; aşağıda 20 ayrı plan var. Kat başına daire sayısı ve her kattaki her dairenin kapısı veriden üretilmeli.
- Merdiven salonun ortasında bir blok olmamalı: uzak (K) duvarda 2,50 m genişliğinde bir açıklık, merdiven duvar çizgisinin arkasında.
- Her eşyanın bir "sırt duvarı" ve bir "ön yüzü" var; ön yüz sırt duvarının karşısına bakar; önünde tipine göre boşluk kalır.
- Pencerenin 30 cm önündeki şeritte denizlikten yüksek eşya duramaz.
- Yatan kişinin yönü başlıktan ayak ucuna doğrudur; oturan kişi kanepenin ön yüzüne bakar; su yalnız kullanılırken çizilir.
- Önce ölçek kararı verilmeli (bölüm 1.3): bugün eşya ile insan aynı ölçekte değil.

## 1. Nasıl okunur

### 1.1 Koordinatlar ve duvar adları

- x doğuya artar (oyundaki i), y güneye artar (oyundaki j). Birim metre.
- **K** (kuzey, y küçük): uzak duvar, `PlanFace.MinusJ`; oyunda görünen arka duvar.
- **B** (batı, x küçük): uzak duvar, `PlanFace.MinusI`; görünen arka duvar.
- **G** (güney) ve **D** (doğu): yakın duvarlar (`PlusJ`, `PlusI`); kesik/alçak çizilir.
- Oda ölçüleri duvar eksenindendir. Net ölçü yaklaşık eksen ölçüsü eksi 0,10 m.
- Bir eşyanın "yüzü" ön yüzünün baktığı yöndür. Motor karşılığı: yüz K = `Heading.North`, yüz G = `Heading.South`, yüz D = `Heading.East`, yüz B = `Heading.West`.

### 1.2 ASCII simgeleri

Ölçek: yatayda 1 karakter = 0,2 m, dikeyde 1 satır = 0,4 m. İnce eşyalar bir karaktere yuvarlanır; kesin yer her planın altındaki eşya listesindedir.

| Simge | Anlamı |
| --- | --- |
| `-` `\|` `+` | duvar |
| `=` / `I` | pencere (yatay / dikey duvarda) |
| `#` | balkon veya teras kapısı (döşemeye kadar cam) |
| `.` | iç kapı |
| `>` | daire giriş kapısı |
| boşluk (duvar çizgisinde) | duvarsız açıklık |
| `~` `:` | balkon/teras kenarı (korkuluk) |
| rakam | oda numarası (plan altındaki tablo) |
| `Y` yatak, `n` komodin, `W` gardırop, `s` şifonyer, `c` çalışma masası, `k` kitaplık | yatak odası eşyası |
| `S` koltuk, `a` tekli koltuk, `h` orta sehpa, `T` TV ünitesi, `m` masa+sandalye, `*` saksı | salon eşyası |
| `F` buzdolabı, `=` tezgâh, `E` evye, `O` ocak | mutfak (oda içinde `=` tezgâhtır, duvarda pencere) |
| `V` küvet, `U` duş, `L` lavabo, `Z` klozet, `C` çamaşır makinesi, `R` raf | ıslak hacim ve kiler |
| `v` vestiyer, `y` ayakkabılık | antre |

### 1.3 Ölçek: karar verilmesi gereken nokta

Kodda ölçülen durum:

- Şehirdeki insan yaklaşık 14 birim boyunda, kapı 18 birim: şehir ölçeği yaklaşık 8 birim = 1 m, yani bir döşeme karosu (24 birim) yaklaşık 3 m.
- Ev içleri ise 1 karo = 1 m gibi döşenmiş: yatak 1,5 x 2,0 karo (uzunluğu insanın 3,4 katı), gardırop yüksekliği 36, buzdolabı 34, duvar 52 birim.
- Sonuç: kanepe minderinin üstü 10,6 birimde, oturan adamın kalçası yaklaşık 6 birimde. "Koltukta ayakta duruyor gibi" görüntüsünün nedeni budur.

Öneri (A): ev içlerinde **1 karo = 1 m, yükseklikte 24 birim = 1 m**, iç mekân insanı yaklaşık 2,9 kat büyük çizilir (yetişkin 1,75 m = 42 birim). Yürüme ızgarası 0,5 yerine 0,25 karo olmalı (0,9 m kapı ve 0,55 m geçiş 0,5'lik ızgarada kaybolur).

Seçenek (B): 1 karo = 1,5 m (16 birim = 1 m), insan yaklaşık 2 kat. Plan ölçüleri 2/3 ile çarpılır; daha az piksel, daha az ayrıntı.

| Öge (m) | A: 24 birim/m | B: 16 birim/m |
| --- | --- | --- |
| Duvar yüksekliği 2,70 | 65 | 43 |
| Kapı 2,10 | 50 | 34 |
| Gardırop 2,20 | 53 | 35 |
| Buzdolabı 1,85 | 44 | 30 |
| Tezgâh 0,90 | 22 | 14 |
| Yemek masası 0,75 | 18 | 12 |
| Koltuk oturma yüzeyi 0,45 | 11 | 7 |
| Yatak üstü 0,50 | 12 | 8 |
| Pencere denizliği 0,90 | 22 | 14 |
| Yetişkin 1,75 | 42 | 28 |

Plan ve kurallar metre olduğu için hangi seçenek alınırsa alınsın geçerlidir.

## 2. Önce düzeltilmesi gereken kod sorunları

Kod okunarak doğrulandı (ekran görüntüsüyle ayrıca bakılmadı). Dosyalar: `src/City/Interiors/Model/HomeInterior.cs` (HI), `src/City/Interiors/Painters/WorldArt.HomeThings.cs` (HT).

| No | Belirti | Neden | Düzeltme |
| --- | --- | --- | --- |
| 1 | Yatakta ters yatıyor | HI: yatak noktaları `Heading.North`; `Lie` pozu başı yönün tersine (-u) koyar, başlık ise K tarafında (J0). Baş ayak ucuna gelir. | `Heading.South`. Genel kural: yatma yönü = başlıktan ayak ucuna. |
| 2 | Tekli koltuk duvara bakıyor | HI: `ArmBack` batı yanında, oturma noktası `Heading.East`, yanında D duvarı. | Koltuğu odaya (sehpaya) döndür: sırt D tarafında, `Heading.West`. |
| 3 | Kanepede ayakta duruyor | Ölçek uyumsuzluğu (1.3) ve kanepenin tek parça çizilmesi. | Ölçek + kanepeyi arka ve ön parçaya böl (bölüm 9). |
| 4 | Küvet ve lavabo boşken su dolu | HT: `Bath` ve `Basin` her zaman `Ramp.Glass` yüzey çiziyor. | Boşken beyaz/açık gri iç çanak; su yalnız kullanımda. |
| 5 | Gardırop yanlış yöne bakıyor gibi | HT: `Wardrobe` kapak panelini hem +i hem +j yüzüne çiziyor (dar yan yüz de kapak gibi). | Kapak, kulp ve ayna yalnız ön yüzde; yanlar düz. |
| 6 | Eşya pencerenin önünde | HI: sol dairede yatak başlığı (h16) K penceresinin (denizlik 7) önünde; gardırop (h36) B penceresiyle y ekseninde çakışıyor. | Bölüm 8, R20-R23. |
| 7 | Mutfakta tezgâh yok | HI: ocak, evye, buzdolabı bitişik; ocak köşeye yapışık. | Buzdolabı - tezgâh - evye - tezgâh - ocak - tezgâh sırası. |
| 8 | Merdiven halının üstünde blok | HI `Entrance`: `Stairs` odanın içinde (3,0..6,4 x 0,05..1,8), h28. | Bölüm 6.3 (duvar nişi). |
| 9 | 4 daireden fazlasına girilemiyor | HI `Entrance`: yalnız iki zemin kapısı, merdiven bir daireye, asansör bir daireye gidiyor. | Her kat için sahanlık odası, o kattaki her daireye kapı (bölüm 6.6). |
| 10 | Bütün daireler aynı | `Apartments` içindeki 4 tasarımın hepsi `BuildingPlan.Block` kullanıyor. | Bölüm 5 planları. |

## 3. Temel ölçüler

### 3.1 Asgari oda ölçüleri (Türkiye, Planlı Alanlar İmar Yönetmeliği, md. 29)

| Mekân | En dar net kenar | En az net alan |
| --- | --- | --- |
| Oturma odası | 3,00 m | 12 m² |
| Yatak odası | 2,50 m | 9 m² |
| Yatak nişi (yatak odası yerine, dairelerin en çok %20'sinde) | 2,50 m | 9 m² |
| Mutfak veya yemek pişirme yeri | 1,50 m | 3,3 m² |
| Banyo | 1,50 m | 3 m² |
| Tuvalet | 1,00 m | 1,2 m² |
| Antre, hol, koridor | 1,20 m | - |

- Birleşik mekânda (salon + açık mutfak) alanlar toplanır.
- Karşılaştırma (İngiltere ulusal alan standardı): tek kişilik yatak odası en az 7,5 m² ve 2,15 m; çift kişilik en az 11,5 m² ve 2,75/2,55 m; toplam daire 1 oda 1 kişi 39 m², 2 oda 4 kişi 70 m², 3 oda 5 kişi 86 m².
- Net kat yüksekliği en az 2,60 m (ıslak hacim 2,20); konut katı en çok 3,60 m. Oyunda kat yüksekliği 3,00 m alınması önerilir.
- Salon ve yatak odaları doğrudan gün ışığı almalıdır (md. 32).

### 3.2 Kapılar ve pencereler

| Öge | Genişlik | Yükseklik / denizlik |
| --- | --- | --- |
| Bina giriş kapısı | en az 1,50 | en az 2,10 |
| Daire giriş kapısı | 1,00 | 2,10 |
| İç kapı | 0,90 | 2,10 |
| Oda penceresi | 1,2 - 2,4 | denizlik 0,90 (aralık 0,75-0,90) |
| Mutfak penceresi | 1,0 - 1,4 | denizlik 1,05 (1,05-1,20) |
| Banyo/WC penceresi | 0,6 - 0,8 | denizlik 1,50 (1,20-1,50) |
| Balkon kapısı | 1,2 - 2,4 | denizlik yok; önünde 0,60 boş |

Kapı odanın içine açılır; kanadın çarpacağı bir armatür veya dolap varsa yön değiştirilir ya da sürgü yapılır. Planlarda kapının açıldığı tarafta 0,90 m, öbür tarafta 0,60 m boş bölge bırakıldı.

## 4. Eşya katalogu

Ölçüler: genişlik (sırt duvarı boyunca) x derinlik x yükseklik. "Ön boşluk": ön yüzün önünde boş kalacak en az mesafe. Renk adları öneridir.

| Kod | Eşya | Ölçü (m) | Ön boşluk | Parçalar (çizilecekler) | Renk / malzeme seçenekleri |
| --- | --- | --- | --- | --- | --- |
| YT | Tek yatak | 1,0 x 2,1 x 0,9 | yanlardan en az biri 0,55 | başlık (duvarda), baza, şilte, 1 yastık, yorgan (üstte katlı kenar), ayak ucu | ahşap meşe/ceviz/beyaz; nevresim mavi, hardal, yeşil, mercan |
| YC | Çift yatak | 1,7 x 2,1 x 1,0 | iki yan 0,55 | döşemeli ya da ahşap başlık, 2 yastık, yorgan, ayak ucu örtüsü | gri kumaş, krem, koyu yeşil başlık; beyaz çarşaf |
| KM | Komodin | 0,45 x 0,4 x 0,55 | - | 1-2 çekmece, kulp, abajur | yatakla aynı ahşap |
| GD1/2/3 | Gardırop | 0,9 / 1,5 / 2,0 x 0,6 x 2,2 | 0,70 | 2/3/4 kapak çizgisi, kulplar, isteğe bağlı boy aynası, süpürgelik, üst taç | beyaz mat, meşe, antrasit, adaçayı yeşili; sürgülü tip |
| SF | Şifonyer | 1,0 x 0,45 x 0,85 | 0,60 | 3 çekmece sırası, üstte kutu/çerçeve | ahşap, beyaz |
| CM | Çalışma masası + sandalye | 1,2 x 0,6 x 0,75 | 0,60 | tabla, 4 ayak ya da çekmece bloğu, ekran, lamba, ayrı sandalye | açık ahşap, siyah ayak |
| KT | Kitaplık | 0,8 x 0,3 x 1,8 | 0,60 | 4-5 raf, farklı boy kitaplar, biblo | ahşap, beyaz |
| K3/K2/K1 | Üçlü / ikili / tekli koltuk | 2,2 / 1,6 / 0,85 x 0,9 (K1 0,85) x 0,85 | 0,35 | ayak, oturma gövdesi, sırt, iki kol, ayrı minderler, 1-2 kırlent | kumaş gri, lacivert, kiremit, zeytin; deri kahve |
| SH | Orta sehpa | 1,0 x 0,55 x 0,45 | - | tabla, 4 ayak, dergi/fincan | ahşap, cam, mermer görünümü |
| TV | TV ünitesi + ekran | 1,5 x 0,4 x 1,1 | 0,30 | alçak dolap (0,45), ayaklı ya da duvara asılı ekran | koyu ahşap, beyaz; ekran kapalıyken koyu gri |
| YM2/4/6 | Masa + sandalyeler (kaplanan alan) | 0,8x1,4 / 1,2x1,6 / 1,8x1,7 x 0,75 (sandalye sırtı 0,9) | sandalye çekme payı 0,45-0,60 | tabla, ayaklar, sandalyeler ayrı parça (sırt dışarıda), tabak/vazo | ahşap, beyaz tabla + ahşap ayak |
| TZ / TZk | Tezgâh dolabı / dar tezgâh | 0,6 / 0,4 x 0,6 x 0,9 | 0,90 | dolap kapağı, çekmece, tezgâh tablası (taşkın), arkada fayans | kapak beyaz, adaçayı, lacivert, ahşap; tabla gri taş, ahşap |
| EV | Evye dolabı | 0,6 x 0,6 x 0,9 | 0,90 | çelik göz, kıvrık batarya, damlalık | çelik, beyaz seramik |
| OC | Ocak + fırın | 0,6 x 0,6 x 0,9 | 0,90 | 4 göz, düğmeler, fırın camı, kulp; üstünde davlumbaz | siyah cam, çelik |
| BZ | Buzdolabı | 0,6 x 0,65 x 1,85 | 0,90 | alt-üst kapak çizgisi, iki dikey kulp, magnet | beyaz, çelik, pastel retro |
| CAM | Çamaşır makinesi | 0,6 x 0,6 x 0,85 | 0,60 | yuvarlak cam kapak, deterjan gözü, düğme | beyaz, gri |
| KL | Kiler rafı / dolabı | 0,8 x 0,4 x 2,1 | 0,60 | raflar, kavanoz, koli, süpürge | ahşap, metal |
| KV | Küvet | 1,7 x 0,75 x 0,55 | 0,55 | dış panel, kalın kenar, iç çanak (boşken kuru), batarya, gider | beyaz; panel fayans veya ahşap |
| DS | Duş kabini | 0,9 x 0,9 x 2,0 | 0,55 | tekne, iki cam yüz (saydam), duş başlığı, gider | cam açık mavi-gri, çelik |
| LV | Lavabo + ayna | 0,6 x 0,45 x 1,9 | 0,55 | dolap veya ayak, çanak (boşken kuru), batarya, üstte ayna | beyaz seramik, ahşap dolap |
| KZ | Klozet | 0,4 x 0,7 x 0,8 | 0,55 | rezervuar duvarda, oval oturak, kapak, basma düğmesi | beyaz |
| VS | Vestiyer | 0,9 x 0,4 x 2,0 | 0,60 | askılar, asılı mont, üst raf, ayna | ahşap, siyah metal |
| AY | Ayakkabılık | 0,8 x 0,35 x 1,0 | 0,50 | eğik kapaklar, üstte anahtar tabağı | beyaz, ahşap |
| BT | Saksı bitkisi | 0,4 x 0,4 x 1,2 | - | saksı, gövde, yaprak kümeleri | terakota, beyaz; koyu ve açık yeşil |

Halı eşya değildir: kanepe-TV arasına, kanepenin ön ayakları üstüne gelecek biçimde, duvardan en az 0,2 m içeride serilir; kapı açılma bölgesine, merdiven nişine ve ıslak hacme serilmez.

### 4.1 Planlarda kullanılan bakış yönleri

Aşağıdaki tablo 20 planın yerleşiminden sayıldı. Yüz G veya D ise kamera eşyanın önünü, yüz K veya B ise arkasını görür; arka yüz de ayrıca çizilmelidir.

| Kod | Yüz G (önü görünür) | Yüz D (önü görünür) | Yüz K (arkası görünür) | Yüz B (arkası görünür) |
| --- | --- | --- | --- | --- |
| YT | - | 22 | - | - |
| YC | - | 2 | 3 | 14 |
| KM | - | 26 | 6 | 27 |
| GD | 6 | 36 | - | - |
| SF | 1 | 1 | 13 | 2 |
| CM | 4 | 2 | 9 | 9 |
| KT | 26 | 5 | - | - |
| K3 | 1 | 4 | - | 12 |
| K2 | - | 2 | 1 | 2 |
| K1 | 14 | 1 | 1 | 1 |
| SH | 1 | 6 | - | 13 |
| TV | - | 13 | 1 | 6 |
| TZ | 12 | 33 | 10 | - |
| EV | 4 | 10 | 5 | - |
| OC | 4 | 10 | 5 | - |
| BZ | 4 | 15 | - | - |
| CAM | 2 | 1 | 17 | - |
| KL | 11 | 10 | - | - |
| KV | 8 | 12 | - | - |
| DS | 3 | 2 | - | - |
| LV | 13 | 7 | - | 14 |
| KZ | 24 | - | 7 | 3 |
| VS | 5 | 10 | - | - |
| AY | - | 3 | 9 | 7 |

## 5. Daire planları

### 5.1 Plan listesi ve blok içindeki yeri

| Plan | Tip | Dış ölçü (m) | Kapalı m² | Pencereli duvarlar | Giriş duvarı | Konum |
| --- | --- | --- | --- | --- | --- | --- |
| P01 | Stüdyo, tek cephe, dar-derin | 4.6 x 9.2 | 42 | K | D | ara (iki komşu arası) |
| P02 | Stüdyo, yatak nişli, geniş cephe | 7.4 x 7.6 | 51 | K, B | G | sol köşe |
| P03 | 1+1, kapalı mutfaklı | 8.0 x 7.8 | 62 | K, B | G | sol köşe |
| P04 | 1+1, açık (Amerikan) mutfaklı | 8.6 x 7.4 | 61 | K, B | G | sol köşe |
| P05 | 1+1, köşe daire | 8.4 x 7.2 | 58 | K, B | G | sol köşe |
| P06 | 2+1, klasik koridorlu, kapalı mutfak | 11.8 x 8.4 | 99 | K, B | G | sol köşe |
| P07 | 2+1, açık mutfaklı, geniş cephe | 12.2 x 7.4 | 83 | K, B | G | sol köşe |
| P08 | 2+1, köşe daire | 11.8 x 8.2 | 90 | K, B | G | sol köşe |
| P09 | 2+1, orta koridorlu derin plan (Japon 'dört gözlü' plan uyarlaması) | 7.6 x 12.4 | 88 | K, G, B | D | sol uç, tam derinlik |
| P10 | 2+1, L planlı (L biçimli yaşama alanı) | 10.4 x 11.2 | 92 | K, G, B | D | sol uç, tam derinlik |
| P11 | 3+1, ebeveyn banyolu, kapalı mutfak | 12.8 x 9.6 | 113 | K, G | B | ara, boydan boya |
| P12 | 3+1, açık mutfaklı, geniş cephe | 13.6 x 10.2 | 115 | K, G, B | G | sol uç, tam derinlik |
| P13 | 3+1, köşe daire, salon köşede | 11.6 x 11.0 | 109 | K, B | G | sol köşe |
| P14 | 3+1, uzun koridorlu eski apartman tipi | 14.4 x 8.8 | 122 | K, G, B | G | sol uç, tam derinlik |
| P15 | 4+1, ebeveyn süiti ve giyinme odalı | 14.6 x 10.4 | 141 | K, G | B | ara, boydan boya |
| P16 | 4+2, köşe daire, iki salonlu (misafir salonu + oturma odası) | 13.6 x 13.2 | 153 | K, G, B | D | sol uç, tam derinlik |
| P17 | Çatı dubleksi, alt kat (gündüz katı) | 10.8 x 7.6 | 76 | K, G, B | G | çatı dubleksi |
| P18 | Çatı dubleksi, üst kat (gece katı + teras) | 10.8 x 7.6 | 71 | K, G, B | - | çatı dubleksi |
| P19 | Teras katı (geri çekilmiş en üst kat), 2+1 | 10.2 x 8.2 | 75 | K, B | G | teras katı |
| P20 | Kapıcı dairesi (zemin kat) | 10.0 x 6.8 | 68 | K, B | G | zemin kat |

"Konum" sütunu: yalnız K penceresi olan plan iki komşu arasına girebilir; K+B penceresi olan sol köşeye; K+G(+B) penceresi olan katın bütün derinliğini kaplayan uca gelir. Sağ köşe için plan x ekseninde aynalanır (x yerine genişlik - x, B yerine D). **Aynalanan planda eşya listesi aynalanmaz**: uzak/yakın duvar değiştiği için yerleşim kuralları (bölüm 8) yeniden çalıştırılır.

### 5.2 `BuildingPlan` ile eşleme

- Oda türleri: salon, yemek köşesi -> `Living`; mutfak -> `Kitchen`; yatak odası, niş -> `Bedroom`; banyo, tuvalet -> `Bath` (tuvalet için "yalnız klozet + lavabo" işareti gerekir); antre, koridor -> `Hall`; kiler, giyinme -> `Service`; çalışma odası -> `Office`; merdiven -> `Stair`; balkon ve teras için yeni bir tür gerekir.
- Pencere: duvar K/G/B/D -> `MinusJ/PlusJ/MinusI/PlusI`, merkez -> `Pos`, genişlik -> `Width`.
- Kapı: tablodaki merkez koordinatı -> `PlanDoor.At`.
- `PlanRoom` tek dikdörtgendir. İki parçalı odalar (tabloda `+` ile yazılanlar: P03 Antre-hol, P05 Antre-hol, P06 Antre, P08 Koridor, P09 Orta koridor, P09 Banyo, P11 Koridor, P13 Koridor, P15 Mutfak + kahvaltı, P15 Koridor, P16 Antre, P17 Mutfak, P18 Üst hol, P19 Antre-hol, P20 Hol) ya iki oda olarak girilip aradaki duvar hiç çizilmez, ya da `PlanRoom` dikdörtgen listesi alacak biçimde genişletilir.
- Daire girişi bu planlarda G, D veya B duvarındadır; bugünkü motor yalnız sağ duvardan (D) giriş kabul ediyor, G ve B de desteklenmelidir.

### 5.3 Planlar

Her plan aynı denetleyiciden geçti: odalar çakışmaz, asgari ölçüler sağlanır, her odaya kapıdan ulaşılır, pencereler dış duvardadır, bölüm 8'de "D" işaretli kurallar tutar. Eşya yerleşimi kural tabanlı bir yerleştiriciyle üretildi; oyunda henüz görülmedi ve "T" (tercih) işaretli kurallar her planda tutmayabilir.

Eşya listesindeki `KOD@B+1.2`: eşyanın sırtı B duvarında, o duvar boyunca odanın en küçük x (K/G duvarı) veya y (B/D duvarı) değerinden 1,2 m sonra başlar. `KOD@(2.6,1.4) yüz B`: serbest duran eşya, odanın sol üst köşesinden x=2,6 y=1,4, ön yüzü B'ye bakar.

### P01. Stüdyo, tek cephe, dar-derin

1 kişi. Bloğun ara dairesi (yalnız ön cephe). Dış ölçü 4.6 x 9.2 m (kapalı alan 42 m²). Penceresi olan (dış) duvarlar: K. Giriş kapısı: D duvarında, 3 odasına açılır, merkez y = 8.0 m.

```text
:~~~~~~~~~~~~~~~~~~~~~~:
:          4           :
:                      :
+--#####----========---+
|WW     SSSSS        TT|
|WW     SSSSS  hhh   TT|
|WW     SSSSS  hhh   TT|
|WW     SSSSS        TT|
|                    nn|
|           YYYYYYYYYYY|
|           YYYYYYYYYYY|
|FF        1YYYYYYYYYYY|
|FF         YYYYYYYYYYY|
|==         YYYYYYYYYYY|
|EE                  nn|
|EE                    |
|==             mmmmmm |
|OO             mmmmmm |
|OO                    |
|==                    |
+-----------+------....+
|VVV      ZZ|          |
|VVV        |          |
|VVV  2     .    3     >
|        CCC|          |
|        CCC|yyy       |
+-----------+----------+
```

| No | Oda | Ölçü (x * y, m) | m² | Köşeler (x0,y0 - x1,y1) | Açıldığı yer |
| --- | --- | --- | --- | --- | --- |
| 1 | Tek oda: yatak + oturma + mutfak | 4.6*6.8 | 31.3 | 0.0,0.0 - 4.6,6.8 | 3 (kapı x=4.1, buraya açılır) |
| 2 | Banyo | 2.4*2.4 | 5.8 | 0.0,6.8 - 2.4,9.2 | 3 (kapı y=8.0, buraya açılır) |
| 3 | Antre | 2.2*2.4 | 5.3 | 2.4,6.8 - 4.6,9.2 | 1 (kapı x=4.1); 2 (kapı y=8.0); dış (giriş y=8.0) |
| 4 | Balkon | 4.6*1.2 | 5.5 | 0.0,-1.2 - 4.6,0.0 | - |

Pencereler (oda:duvar merkez genişlik): 1:K x=1.0 g=1.2 (balkon kapısı) · 1:K x=3.1 g=1.6.

Eşya (kod@sırt duvarı+kaçıklık; serbest olanlarda @(x,y) oda köşesinden ve yüzün baktığı yön):

- **1** Tek oda: yatak + oturma + mutfak: BZ@B+3.4, TZ@B+4.0, EV@B+4.6, TZ@B+5.2, OC@B+5.8, TZk@B+6.4, YC@D+2.5, KM@D+2.05, KM@D+4.2, GD2@B+0.6, TV@D+0.4, K2@(1.7,0.35) yüz D, SH@(3.0,0.65) yüz D, YM2@(3.1,5.1) 1.4x0.8
- **2** Banyo: KV@B+0.0, KZ@K+2.0, LV@K+1.3, CAM@G+1.8
- **3** Antre: VS@K+0.0, AY@G+0.0

### P02. Stüdyo, yatak nişli, geniş cephe

1-2 kişi. Yatak nişte; salona 3.4 m genişlikte duvarsız açılır. Dış ölçü 7.4 x 7.6 m (kapalı alan 51 m²). Penceresi olan (dış) duvarlar: K, B. Giriş kapısı: G duvarında, 4 odasına açılır, merkez x = 6.85 m.

```text
+-----=========------+----======-----+
|==                                nn|
|==                        YYYYYYYYYY|
IEE                        YYYYYYYYYY|
I==                       2YYYYYYYYYY|
I==                        YYYYYYYYYY|
|OO                                nn|
|OO                   ssss           |
|T=       1  SSSSS   +---------------+
|T      hhh  SSSSS   |VVV   LL     ZZ|
|T      hhh  SSSSS   |VVV            |
|T      hhh  SSSSS   |VVV    3       |
|                    |VVV            |
|*                   |               |
|mmmmmmm             +------...------+
|mmmmmmm                     4       |
+---------+---....---+yyy            |
          |CC  5     +----------->>>>+
          |          |
          +----------+
```

| No | Oda | Ölçü (x * y, m) | m² | Köşeler (x0,y0 - x1,y1) | Açıldığı yer |
| --- | --- | --- | --- | --- | --- |
| 1 | Salon + açık mutfak | 4.2*6.4 | 26.9 | 0.0,0.0 - 4.2,6.4 | 2 (açık); 4 (açık); 5 (kapı x=3.1) |
| 2 | Yatak nişi | 3.2*3.4 | 10.9 | 4.2,0.0 - 7.4,3.4 | 1 (açık) |
| 3 | Banyo | 3.2*2.0 | 6.4 | 4.2,3.4 - 7.4,5.4 | 4 (kapı x=5.8, buraya açılır) |
| 4 | Antre | 3.2*1.4 | 4.5 | 4.2,5.4 - 7.4,6.8 | 1 (açık); 3 (kapı x=5.8); dış (giriş x=6.85) |
| 5 | Çamaşır-dolap | 2.2*1.2 | 2.6 | 2.0,6.4 - 4.2,7.6 | 1 (kapı x=3.1, buraya açılır) |

Pencereler (oda:duvar merkez genişlik): 1:K x=2.0 g=2.0 · 1:B y=1.8 g=1.4 · 2:K x=5.8 g=1.4.

Eşya (kod@sırt duvarı+kaçıklık; serbest olanlarda @(x,y) oda köşesinden ve yüzün baktığı yön):

- **1** Salon + açık mutfak: BZ@B+0.0, TZ@B+0.6, EV@B+1.2, TZ@B+1.8, OC@B+2.4, TZk@B+3.0, TV@B+3.4, K2@(2.6,3.35) yüz B, SH@(1.65,3.65) yüz B, YM2@(0.1,5.5) 1.4x0.8, KT@K+3.4, BT@B+5.1
- **2** Yatak nişi: YC@D+0.8, KM@D+0.35, KM@D+2.5, GD1@K+0.0, SF@G+0.1
- **3** Banyo: KV@B+0.0, KZ@K+2.8, LV@K+1.3
- **4** Antre: VS@K+0.0, AY@G+0.0
- **5** Çamaşır-dolap: CAM@K+0.05

### P03. 1+1, kapalı mutfaklı

1-2 kişi. Bütün odalar holden açılır. Dış ölçü 8.0 x 7.8 m (kapalı alan 62 m²). Penceresi olan (dış) duvarlar: K, B. Giriş kapısı: G duvarında, 4 odasına açılır, merkez x = 4.2 m.

```text
+------=========------+-----=======-----+
|aaa                  |WW             nn|
I                     |WW     YYYYYYYYYY|
I                     |WW     YYYYYYYYYY|
I         SSSS        |WW    2YYYYYYYYYY|
|T       1SSSS        |       YYYYYYYYYY|
|T   hhh  SSSS        |       YYYYYYYYYY|
|T   hhh  SSSS        |               nn|
|T        SSSS        |        sssss    |
|         SSSS        +....+------------+
|*                    |    |VVVVVVVV  ZZ|
+--------------+....--+  yy|            |
|FF            |         yy|     5      |
|==            |           |          LL|
IEE            |           .    CC      |
IEE    3       .     4     |    CC      |
I==            .           +------------+
|OO     mmmmmm |v          .            |
|OO     mmmmmm |v          .     6      |
|              |           |            |
+--------------+--->>>>>---+------------+
```

| No | Oda | Ölçü (x * y, m) | m² | Köşeler (x0,y0 - x1,y1) | Açıldığı yer |
| --- | --- | --- | --- | --- | --- |
| 1 | Salon | 4.4*4.6 | 20.2 | 0.0,0.0 - 4.4,4.6 | 4 (kapı x=3.5, buraya açılır) |
| 2 | Yatak odası | 3.6*3.8 | 13.7 | 4.4,0.0 - 8.0,3.8 | 4 (kapı x=4.9, buraya açılır) |
| 3 | Mutfak | 3.0*3.2 | 9.6 | 0.0,4.6 - 3.0,7.8 | 4 (kapı y=6.2, buraya açılır) |
| 4 | Antre-hol | 2.4*3.2 + 1.0*0.8 | 8.5 | 3.0,4.6 - 5.4,7.8 ; 4.4,3.8 - 5.4,4.6 | 1 (kapı x=3.5); 3 (kapı y=6.2); 2 (kapı x=4.9); 5 (kapı y=5.7); 6 (kapı y=7.0); dış (giriş x=4.2) |
| 5 | Banyo | 2.6*2.4 | 6.2 | 5.4,3.8 - 8.0,6.2 | 4 (kapı y=5.7, buraya açılır) |
| 6 | Kiler | 2.6*1.6 | 4.2 | 5.4,6.2 - 8.0,7.8 | 4 (kapı y=7.0, buraya açılır) |

Pencereler (oda:duvar merkez genişlik): 1:K x=2.2 g=2.0 · 1:B y=1.5 g=1.2 · 2:K x=6.2 g=1.6 · 3:B y=6.2 g=1.2.

Eşya (kod@sırt duvarı+kaçıklık; serbest olanlarda @(x,y) oda köşesinden ve yüzün baktığı yön):

- **1** Salon: TV@B+2.1, K3@(2.0,1.75) yüz B, SH@(1.05,2.35) yüz B, K1@K+0.0, KT@K+3.6, BT@B+4.2
- **2** Yatak odası: YC@D+1.0, KM@D+0.55, KM@D+2.7, GD3@B+0.0, SF@G+1.75
- **3** Mutfak: BZ@B+0.0, TZ@B+0.6, EV@B+1.2, TZ@B+1.8, OC@B+2.4, YM2@(1.5,2.3) 1.4x0.8
- **4** Antre-hol: VS@B+2.85, AY@D+0.65
- **5** Banyo: KV@K+0.0, KZ@K+2.2, LV@D+1.3, CAM@G+0.9
- **6** Kiler: KL@K+1.8, KL@K+1.0

### P04. 1+1, açık (Amerikan) mutfaklı

1-2 kişi. Salon, yemek ve mutfak tek hacim. Dış ölçü 8.6 x 7.4 m (kapalı alan 61 m²). Penceresi olan (dış) duvarlar: K, B. Giriş kapısı: G duvarında, 3 odasına açılır, merkez x = 4.1 m.

```text
:~~~~~~~~~~~~~~~~~~~~~~~:
:           7           :
:                       :
+---#####----========---+-----========-----+
|           aaaammmmmmmm|WW                |
|               mmmmmmmm|WW              nn|
I                       |WW     YYYYYYYYYYY|
I                       |WW     YYYYYYYYYYY|
I                       |      4YYYYYYYYYYY|
|T          1SSSSS      |       YYYYYYYYYYY|
|T      hhh  SSSSS      |                nn|
|T      hhh  SSSSS      |                  |
|T      hhh  SSSSS      .   ssssss         |
|            SSSSS      +-----------+-....-+
|*                      |VVVVVVV  ZZ|      |
+                +      +           |      |
|                |v     |         LL|WW    |
|                |y     |     5   LL|WW6   |
|FF     2        |y 3   .           |WW    |
|==EEE===OOO==   |      |CC         |WW    |
|==EEE===OOO==   |      |CC         |WW    |
+----------------+      +-----------+------+
                 +->>>>-+
```

| No | Oda | Ölçü (x * y, m) | m² | Köşeler (x0,y0 - x1,y1) | Açıldığı yer |
| --- | --- | --- | --- | --- | --- |
| 1 | Salon + yemek | 4.8*4.6 | 22.1 | 0.0,0.0 - 4.8,4.6 | 2 (açık); 3 (açık); 4 (kapı y=3.5) |
| 2 | Açık mutfak | 3.4*2.4 | 8.2 | 0.0,4.6 - 3.4,7.0 | 1 (açık) |
| 3 | Antre | 1.4*2.8 | 3.9 | 3.4,4.6 - 4.8,7.4 | 1 (açık); 5 (kapı y=5.8); dış (giriş x=4.1) |
| 4 | Yatak odası | 3.8*4.0 | 15.2 | 4.8,0.0 - 8.6,4.0 | 1 (kapı y=3.5, buraya açılır); 6 (kapı x=7.9) |
| 5 | Banyo | 2.4*3.0 | 7.2 | 4.8,4.0 - 7.2,7.0 | 3 (kapı y=5.8, buraya açılır) |
| 6 | Giyinme nişi | 1.4*3.0 | 4.2 | 7.2,4.0 - 8.6,7.0 | 4 (kapı x=7.9, buraya açılır) |
| 7 | Balkon | 4.8*1.3 | 6.2 | 0.0,-1.3 - 4.8,0.0 | - |

Pencereler (oda:duvar merkez genişlik): 1:K x=1.2 g=1.2 (balkon kapısı) · 1:K x=3.3 g=1.8 · 1:B y=1.8 g=1.4 · 4:K x=6.7 g=1.8.

Eşya (kod@sırt duvarı+kaçıklık; serbest olanlarda @(x,y) oda köşesinden ve yüzün baktığı yön):

- **1** Salon + yemek: TV@B+2.5, K3@(2.6,2.15) yüz B, SH@(1.65,2.75) yüz B, YM2@(3.3,0.1) 1.4x0.8, K1@K+2.4, KT@B+0.0, BT@B+4.2
- **2** Açık mutfak: BZ@B+1.2, TZ@B+1.8, EV@G+0.65, TZ@G+1.25, OC@G+1.85, TZk@G+2.45
- **3** Antre: VS@B+0.0, AY@B+0.9
- **4** Yatak odası: YC@D+1.1, KM@D+0.65, KM@D+2.8, GD3@B+0.0, SF@G+0.9
- **5** Banyo: KV@K+0.0, KZ@K+2.0, LV@D+1.3, CAM@G+0.0
- **6** Giyinme nişi: GD3@B+1.0

### P05. 1+1, köşe daire

1-2 kişi. K ve B cepheleri dış duvar. Dış ölçü 8.4 x 7.2 m (kapalı alan 58 m²). Penceresi olan (dış) duvarlar: K, B. Giriş kapısı: G duvarında, 4 odasına açılır, merkez x = 4.2 m.

```text
                  :~~~~~~~~~~~~~~~~~~~~~~~:
                  :           6           :
                  :                       :
+------=====------+--#####-----=========--+
|WW               |k       aaaa    mmmmmmm|
|WW             nn|                mmmmmmm|
I       YYYYYYYYYY|            SSSSmmmmmmm|
I       YYYYYYYYYY|T      hhh  SSSSmmmmmmm|
I      1YYYYYYYYYY|T      hhh 2SSSS       |
|       YYYYYYYYYY|T      hhh  SSSS       |
|                 |            SSSS       |
|                 |                       |
|   sssss         |                       |
+------------+....+*                      |
|==          |    +---....---+------------+
|==          |               |    VVVVVVVV|
IEE          .               |            |
I==   3      |v      4       .     5      |
I==          |v              |            |
|OO          |v         yyyy |CC          |
|==          +----->>>>>-----+CC      ZZZZ|
+------------+               +------------+
```

| No | Oda | Ölçü (x * y, m) | m² | Köşeler (x0,y0 - x1,y1) | Açıldığı yer |
| --- | --- | --- | --- | --- | --- |
| 1 | Yatak odası | 3.6*3.8 | 13.7 | 0.0,0.0 - 3.6,3.8 | 4 (kapı x=3.1, buraya açılır) |
| 2 | Salon (balkonlu) | 4.8*4.4 | 21.1 | 3.6,0.0 - 8.4,4.4 | 4 (kapı x=4.7, buraya açılır) |
| 3 | Mutfak | 2.6*3.4 | 8.8 | 0.0,3.8 - 2.6,7.2 | 4 (kapı y=5.2, buraya açılır) |
| 4 | Antre-hol | 3.2*2.2 + 1.0*0.6 | 7.6 | 2.6,4.4 - 5.8,6.6 ; 2.6,3.8 - 3.6,4.4 | 1 (kapı x=3.1); 3 (kapı y=5.2); 2 (kapı x=4.7); 5 (kapı y=5.5); dış (giriş x=4.2) |
| 5 | Banyo | 2.6*2.6 | 6.8 | 5.8,4.4 - 8.4,7.0 | 4 (kapı y=5.5, buraya açılır) |
| 6 | Balkon | 4.8*1.3 | 6.2 | 3.6,-1.3 - 8.4,0.0 | - |

Pencereler (oda:duvar merkez genişlik): 1:K x=1.8 g=1.4 · 1:B y=1.9 g=1.2 · 2:K x=4.7 g=1.2 (balkon kapısı) · 2:K x=7.0 g=1.8 · 3:B y=5.6 g=1.2.

Eşya (kod@sırt duvarı+kaçıklık; serbest olanlarda @(x,y) oda köşesinden ve yüzün baktığı yön):

- **1** Yatak odası: YC@D+1.0, KM@D+0.55, GD1@B+0.0, SF@G+0.8
- **2** Salon (balkonlu): TV@B+1.4, K3@(2.6,1.05) yüz B, SH@(1.65,1.65) yüz B, YM4@(3.5,0.1) 1.2x1.6, K1@K+1.7, KT@B+0.0, BT@B+4.0
- **3** Mutfak: BZ@B+0.0, TZ@B+0.6, EV@B+1.2, TZ@B+1.8, OC@B+2.4, TZk@B+3.0
- **4** Antre-hol: VS@B+1.85, AY@G+2.1
- **5** Banyo: KV@K+0.9, KZ@D+2.2, LV@K+0.3, CAM@G+0.0

### P06. 2+1, klasik koridorlu, kapalı mutfak

3 kişilik aile. Gece bölümü koridorun sağında. Dış ölçü 11.8 x 8.4 m (kapalı alan 99 m²). Penceresi olan (dış) duvarlar: K, B. Giriş kapısı: G duvarında, 5 odasına açılır, merkez x = 4.8 m.

```text
:~~~~~~~~~~~~~~~~~~~~~~~~:
:          10            :
:                        :
+----####------=======---+-----=======-----+-----=====-----+
|                    aaaa|WW               |YYYYYYYYY      |
|                        |WW             nn|YYYYYYYYY      |
|       SSSS             |WW    YYYYYYYYYYY|n              |
I       SSSS           TT|WW    YYYYYYYYYYY|               |
I       SSSS  hhh      TT|     2YYYYYYYYYYY|WW     3       |
I       SSSS1 hhh      TT|      YYYYYYYYYYY|WW             |
|mmmmm  SSSS           TT|      YYYYYYYYYYY|WW             |
|mmmmm  SSSS             |               nn|WW             |
|mmmmm                   |                 |               |
|mmmmm                   |        sssss    |    cccccc     |
|                        +....-------------+....-----------+
+-----------------+-....-+                                 |
|==       mmmmmmmm|                       4                |
|==               |                                        |
IEE               |      +    +-----...-----+-....-+--...--+
I==      6        .  5      yy|VVV     ZZ   |      |       |
I==               .           |VVV        LL|      |R      |
|OO               |v          |VVV   7    LL|L 8   |R  9   |
|==               |v          |             | ZZ   |R      |
|                 |           |       CCCC  | ZZ   |R      |
+-----------------+--->>>>----+-------------+------+-------+
```

| No | Oda | Ölçü (x * y, m) | m² | Köşeler (x0,y0 - x1,y1) | Açıldığı yer |
| --- | --- | --- | --- | --- | --- |
| 1 | Salon | 5.0*4.6 | 23.0 | 0.0,0.0 - 5.0,4.6 | 5 (kapı x=4.3, buraya açılır) |
| 2 | Ana yatak odası | 3.6*4.4 | 15.8 | 5.0,0.0 - 8.6,4.4 | 4 (kapı x=5.5, buraya açılır) |
| 3 | Çocuk odası | 3.2*4.4 | 14.1 | 8.6,0.0 - 11.8,4.4 | 4 (kapı x=9.1, buraya açılır) |
| 4 | Koridor | 6.8*1.4 | 9.5 | 5.0,4.4 - 11.8,5.8 | 5 (açık); 2 (kapı x=5.5); 3 (kapı x=9.1); 7 (kapı x=7.4); 8 (kapı x=9.5); 9 (kapı x=11.0) |
| 5 | Antre | 1.4*3.8 + 1.0*2.6 | 7.9 | 3.6,4.6 - 5.0,8.4 ; 5.0,5.8 - 6.0,8.4 | 4 (açık); 1 (kapı x=4.3); 6 (kapı y=6.5); dış (giriş x=4.8) |
| 6 | Mutfak | 3.6*3.8 | 13.7 | 0.0,4.6 - 3.6,8.4 | 5 (kapı y=6.5, buraya açılır) |
| 7 | Banyo | 2.8*2.6 | 7.3 | 6.0,5.8 - 8.8,8.4 | 4 (kapı x=7.4, buraya açılır) |
| 8 | Tuvalet | 1.4*2.6 | 3.6 | 8.8,5.8 - 10.2,8.4 | 4 (kapı x=9.5, buraya açılır) |
| 9 | Kiler | 1.6*2.6 | 4.2 | 10.2,5.8 - 11.8,8.4 | 4 (kapı x=11.0, buraya açılır) |
| 10 | Balkon | 5.0*1.3 | 6.5 | 0.0,-1.3 - 5.0,0.0 | - |

Pencereler (oda:duvar merkez genişlik): 1:K x=1.3 g=1.2 (balkon kapısı) · 1:K x=3.6 g=1.8 · 1:B y=2.2 g=1.4 · 2:K x=6.9 g=1.6 · 3:K x=10.2 g=1.4 · 6:B y=6.5 g=1.2.

Eşya (kod@sırt duvarı+kaçıklık; serbest olanlarda @(x,y) oda köşesinden ve yüzün baktığı yön):

- **1** Salon: TV@D+1.5, K3@(1.5,1.15) yüz D, SH@(2.8,1.75) yüz D, YM4@(0.1,2.9) 1.2x1.6, K1@K+4.15, KT@K+1.9, BT@B+0.0
- **2** Ana yatak odası: YC@D+1.3, KM@D+0.85, KM@D+3.0, GD3@B+0.0, SF@G+1.75
- **3** Çocuk odası: YT@B+0.0, KM@B+1.0, GD2@B+2.0, CM@G+0.95, KT@K+2.4
- **5** Antre: VS@B+2.35, AY@D+1.2
- **6** Mutfak: BZ@B+0.0, TZ@B+0.6, EV@B+1.2, TZ@B+1.8, OC@B+2.4, TZk@B+3.0, YM2@(2.1,0.1) 1.4x0.8
- **7** Banyo: KV@B+0.0, KZ@K+1.85, LV@D+1.0, CAM@G+1.7
- **8** Tuvalet: KZ@G+0.5, LV@B+1.3
- **9** Kiler: KL@B+1.8, KL@B+1.0

### P07. 2+1, açık mutfaklı, geniş cephe

Çift veya küçük aile. İki oda salonun iki yanında. Dış ölçü 12.2 x 7.4 m (kapalı alan 83 m²). Penceresi olan (dış) duvarlar: K, B. Giriş kapısı: G duvarında, 5 odasına açılır, merkez x = 7.5 m.

```text
                 :~~~~~~~~~~~~~~~~~~~~~~~~~:
                 :            9            :
                 :                         :
+-----======-----+---#######----========---+-----=======-----+
|YYYYYYYYY cccccc|                     aaaa|WW               |
|YYYYYYYYY       |                     aaaa|WW             nn|
|n               |*                        |WW    YYYYYYYYYYY|
I                |            SSSS         |WW    YYYYYYYYYYY|
I       1        |T      hhh  SSSS         |     3YYYYYYYYYYY|
|                |T      hhh 2SSSS         |      YYYYYYYYYYY|
|WW              |T      hhh  SSSS         |      YYYYYYYYYYY|
|WW              |            SSSS         |               nn|
|WW              |mmmmmmm                  |                 |
|WW              |mmmmmmm                  .      ssss       |
+--------+--...--+mmmmmmm                  +-------------+---+
|        |       +              +          +VVVVVVV    ZZ|
|        |       |              |v         |             |
|   8    .   7   .              |v         |      6      |
|        |       .      4       |    5     .             |
|        |       |FF            |        yy|          CCC|
+--------+-------+==EEE===OOO== |        yy+-------------+
                 |==EEE===OOO== |          |
                 +--------------+--->>>>---+
```

| No | Oda | Ölçü (x * y, m) | m² | Köşeler (x0,y0 - x1,y1) | Açıldığı yer |
| --- | --- | --- | --- | --- | --- |
| 1 | Oda / çalışma | 3.4*4.2 | 14.3 | 0.0,0.0 - 3.4,4.2 | 7 (kapı x=2.6, buraya açılır) |
| 2 | Salon + yemek | 5.2*4.8 | 25.0 | 3.4,0.0 - 8.6,4.8 | 4 (açık); 5 (açık); 3 (kapı y=3.7) |
| 3 | Ana yatak odası | 3.6*4.2 | 15.1 | 8.6,0.0 - 12.2,4.2 | 2 (kapı y=3.7, buraya açılır) |
| 4 | Açık mutfak | 3.0*2.6 | 7.8 | 3.4,4.8 - 6.4,7.4 | 2 (açık); 7 (kapı y=5.6, buraya açılır) |
| 5 | Antre | 2.2*2.6 | 5.7 | 6.4,4.8 - 8.6,7.4 | 2 (açık); 6 (kapı y=5.8); dış (giriş x=7.5) |
| 6 | Banyo | 2.8*2.6 | 7.3 | 8.6,4.2 - 11.4,6.8 | 5 (kapı y=5.8, buraya açılır) |
| 7 | Oda önü holü | 1.6*2.2 | 3.5 | 1.8,4.2 - 3.4,6.4 | 1 (kapı x=2.6); 8 (kapı y=5.3); 4 (kapı y=5.6) |
| 8 | Çamaşır odası | 1.8*2.2 | 4.0 | 0.0,4.2 - 1.8,6.4 | 7 (kapı y=5.3, buraya açılır) |
| 9 | Balkon | 5.2*1.4 | 7.3 | 3.4,-1.4 - 8.6,0.0 | - |

Pencereler (oda:duvar merkez genişlik): 1:K x=1.7 g=1.4 · 1:B y=1.9 g=1.0 · 2:K x=4.8 g=1.4 (balkon kapısı) · 2:K x=7.1 g=1.8 · 3:K x=10.4 g=1.8.

Eşya (kod@sırt duvarı+kaçıklık; serbest olanlarda @(x,y) oda köşesinden ve yüzün baktığı yön):

- **1** Oda / çalışma: YT@B+0.0, KM@B+1.0, GD2@B+2.7, CM@K+2.2
- **2** Salon + yemek: TV@B+1.6, K3@(2.6,1.25) yüz B, SH@(1.65,1.85) yüz B, YM4@(0.1,3.5) 1.6x1.2, K1@K+4.35, KT@B+0.0, BT@B+0.8
- **3** Ana yatak odası: YC@D+1.2, KM@D+0.75, KM@D+2.9, GD3@B+0.0, SF@G+1.3
- **4** Açık mutfak: BZ@B+1.4, TZ@B+2.0, EV@G+0.65, TZ@G+1.25, OC@G+1.85, TZk@G+2.45
- **5** Antre: VS@B+0.0, AY@D+1.45
- **6** Banyo: KV@K+0.0, KZ@K+2.4, LV@K+1.7, CAM@G+2.2
- **8** Çamaşır odası: KL@K+0.0, KL@K+1.0

### P08. 2+1, köşe daire

Aile. Salon köşede, iki cepheden ışık alır. Dış ölçü 11.8 x 8.2 m (kapalı alan 90 m²). Penceresi olan (dış) duvarlar: K, B. Giriş kapısı: G duvarında, 5 odasına açılır, merkez x = 4.8 m.

```text
:~~~~~~~~~~~~~~~~~~~~~~~~~:
:            9            :
:                         :
+----####-------======----+-----=======-----+----======----+
I                     aaaa|WW               |YYYYYYYYY     |
I                         |WW             nn|YYYYYYYYY     |
I       SSSSS             |WW     YYYYYYYYYY|n             |
I       SSSSS           TT|WW     YYYYYYYYYY|              |
|       SSSSS  hhh      TT|      2YYYYYYYYYY|      3       |
|       SSSSS1 hhh      TT|       YYYYYYYYYY|WW            |
I       SSSSS           TT|               nn|WW         ccc|
Immmmm  SSSSS             |                 |WW         ccc|
Immmmm                    |        sssss    |WW         ccc|
|mmmmm                    +....-------------+-----....-----+
|mmmmm                    |                 4              |
+-----------------+....---+   +                            |
|FF       mmmmmmmm|         yy -----...-----+--...--+------+
|==       mmmmmmmm|         yy|VVV     ZZ   |       |
|EE               |           |VVV          |       |
IEE      6        .     5     |VVV   7    LL|R  8   |
I==               |v          |             |R      |
IOO               |v          |       CCCC  |R      |
|OO               |           |       CCCC  |R      |
|==               +--->>>>----+-------------+-------+
+-----------------+
```

| No | Oda | Ölçü (x * y, m) | m² | Köşeler (x0,y0 - x1,y1) | Açıldığı yer |
| --- | --- | --- | --- | --- | --- |
| 1 | Salon (köşe) | 5.2*4.8 | 25.0 | 0.0,0.0 - 5.2,4.8 | 5 (kapı x=4.1, buraya açılır) |
| 2 | Ana yatak odası | 3.6*3.8 | 13.7 | 5.2,0.0 - 8.8,3.8 | 4 (kapı x=5.7, buraya açılır) |
| 3 | Çocuk odası | 3.0*3.8 | 11.4 | 8.8,0.0 - 11.8,3.8 | 4 (kapı x=10.3, buraya açılır) |
| 4 | Koridor | 5.8*1.4 + 0.8*1.0 | 8.9 | 6.0,3.8 - 11.8,5.2 ; 5.2,3.8 - 6.0,4.8 | 5 (açık); 2 (kapı x=5.7); 3 (kapı x=10.3); 7 (kapı x=7.4); 8 (kapı x=9.6) |
| 5 | Antre | 2.4*3.0 | 7.2 | 3.6,4.8 - 6.0,7.8 | 4 (açık); 1 (kapı x=4.1); 6 (kapı y=6.3); dış (giriş x=4.8) |
| 6 | Mutfak | 3.6*3.4 | 12.2 | 0.0,4.8 - 3.6,8.2 | 5 (kapı y=6.3, buraya açılır) |
| 7 | Banyo | 2.8*2.6 | 7.3 | 6.0,5.2 - 8.8,7.8 | 4 (kapı x=7.4, buraya açılır) |
| 8 | Kiler | 1.6*2.6 | 4.2 | 8.8,5.2 - 10.4,7.8 | 4 (kapı x=9.6, buraya açılır) |
| 9 | Balkon | 5.2*1.3 | 6.8 | 0.0,-1.3 - 5.2,0.0 | - |

Pencereler (oda:duvar merkez genişlik): 1:K x=1.3 g=1.2 (balkon kapısı) · 1:K x=3.7 g=1.6 · 1:B y=1.2 g=1.4 · 1:B y=3.4 g=1.4 · 2:K x=7.0 g=1.6 · 3:K x=10.3 g=1.4 · 6:B y=6.9 g=1.2.

Eşya (kod@sırt duvarı+kaçıklık; serbest olanlarda @(x,y) oda köşesinden ve yüzün baktığı yön):

- **1** Salon (köşe): TV@D+1.6, K3@(1.7,1.25) yüz D, SH@(3.0,1.85) yüz D, YM4@(0.1,3.1) 1.2x1.6, K1@K+4.35, KT@K+1.9, BT@B+0.0
- **2** Ana yatak odası: YC@D+1.0, KM@D+0.55, KM@D+2.7, GD3@B+0.0, SF@G+1.75
- **3** Çocuk odası: YT@B+0.0, KM@B+1.0, GD2@B+2.3, CM@D+2.6, KT@K+2.2
- **5** Antre: VS@B+1.95, AY@D+0.4
- **6** Mutfak: BZ@B+-0.0, TZ@B+0.6, EV@B+1.2, TZ@B+1.8, OC@B+2.4, TZk@B+3.0, YM2@(2.1,0.1) 1.4x0.8
- **7** Banyo: KV@B+0.0, KZ@K+1.85, LV@D+1.0, CAM@G+1.7
- **8** Kiler: KL@B+1.8, KL@B+1.0

### P09. 2+1, orta koridorlu derin plan (Japon 'dört gözlü' plan uyarlaması)

Dar cepheli blok. Salon+yatak ön cephede, üçüncü oda arka (G) cephede. Dış ölçü 7.6 x 12.4 m (kapalı alan 88 m²). Penceresi olan (dış) duvarlar: K, G, B. Giriş kapısı: D duvarında, 10 odasına açılır, merkez y = 10.1 m.

```text
:~~~~~~~~~~~~~~~~~~~~:
:        11          :
:                    :
+---####-----======--+-----=======----+
|           mmmmmmmm |WW              |
|aaa        mmmmmmmm |WW              |
|aaa                 |WW            nn|
I                    |WW    YYYYYYYYYY|
I                    |      YYYYYYYYYY|
I         1SSSSS     |     2YYYYYYYYYY|
|T    hhh  SSSSS     |      YYYYYYYYYY|
|T    hhh  SSSSS     |              nn|
|T    hhh  SSSSS     |                |
|          SSSSS     |                |
|                    |       sssss    |
+--------------+-...-+....+-----------+
|              |          |VVVVVVV  ZZ|
I              |          |           |
I              |      +---+         LL|
I      4       .      |             LL|
|FF            |      .       6       |
|==EEE===OOO== |      |               |
|==EEE===OOO== |  3   +-------+-------+
+--------------+      |       |       |
|      5       .      .   7   |   8   |
|              .      |    ZZZ|       |
+--------------+-+    +-------+--...--+
|YYYYYYYYY       |                    |
IYYYYYYYYY       .        10          >
In               .                    >
|WW     9        |yyy                 |
|WW              +--------------------+
|WW              |
|WW        cccccc|
+-----======-----+
```

| No | Oda | Ölçü (x * y, m) | m² | Köşeler (x0,y0 - x1,y1) | Açıldığı yer |
| --- | --- | --- | --- | --- | --- |
| 1 | Salon + yemek | 4.2*4.8 | 20.2 | 0.0,0.0 - 4.2,4.8 | 3 (kapı x=3.6, buraya açılır) |
| 2 | Yatak odası | 3.4*4.8 | 16.3 | 4.2,0.0 - 7.6,4.8 | 3 (kapı x=4.7, buraya açılır) |
| 3 | Orta koridor | 1.4*3.3 + 2.2*1.1 | 7.0 | 3.0,5.9 - 4.4,9.2 ; 3.0,4.8 - 5.2,5.9 | 10 (açık); 1 (kapı x=3.6); 2 (kapı x=4.7); 4 (kapı y=6.3); 5 (kapı y=8.5); 6 (kapı y=6.75); 7 (kapı y=8.4) |
| 4 | Mutfak | 3.0*3.0 | 9.0 | 0.0,4.8 - 3.0,7.8 | 3 (kapı y=6.3, buraya açılır) |
| 5 | Kiler | 3.0*1.4 | 4.2 | 0.0,7.8 - 3.0,9.2 | 3 (kapı y=8.5, buraya açılır) |
| 6 | Banyo | 3.2*1.7 + 2.4*1.1 | 8.1 | 4.4,5.9 - 7.6,7.6 ; 5.2,4.8 - 7.6,5.9 | 3 (kapı y=6.75, buraya açılır) |
| 7 | Tuvalet | 1.7*1.6 | 2.7 | 4.4,7.6 - 6.1,9.2 | 3 (kapı y=8.4, buraya açılır) |
| 8 | Çamaşır | 1.5*1.6 | 2.4 | 6.1,7.6 - 7.6,9.2 | 10 (kapı x=6.85, buraya açılır) |
| 9 | Oda (arka cephe) | 3.4*3.2 | 10.9 | 0.0,9.2 - 3.4,12.4 | 10 (kapı y=10.1, buraya açılır) |
| 10 | Antre | 4.2*1.8 | 7.6 | 3.4,9.2 - 7.6,11.0 | 3 (açık); 8 (kapı x=6.85); 9 (kapı y=10.1); dış (giriş y=10.1) |
| 11 | Balkon | 4.2*1.3 | 5.5 | 0.0,-1.3 - 4.2,0.0 | - |

Pencereler (oda:duvar merkez genişlik): 1:K x=1.1 g=1.2 (balkon kapısı) · 1:K x=3.1 g=1.4 · 1:B y=2.0 g=1.2 · 2:K x=5.9 g=1.6 · 4:B y=6.0 g=1.0 · 9:G x=1.7 g=1.4 · 9:B y=10.4 g=1.0.

Eşya (kod@sırt duvarı+kaçıklık; serbest olanlarda @(x,y) oda köşesinden ve yüzün baktığı yön):

- **1** Salon + yemek: TV@B+2.6, K3@(2.2,2.25) yüz B, SH@(1.25,2.85) yüz B, YM4@(2.5,0.1) 1.6x1.2, K1@B+0.6, BT@B+0.0
- **2** Yatak odası: YC@D+1.5, KM@D+1.05, KM@D+3.2, GD3@B+0.0, SF@G+1.65
- **4** Mutfak: BZ@B+1.8, TZ@B+2.4, EV@G+0.65, TZ@G+1.25, OC@G+1.85, TZk@G+2.45
- **5** Kiler: CAM@K+0.0, KL@K+0.6
- **6** Banyo: KV@K+0.8, KZ@K+2.8, LV@D+1.3
- **7** Tuvalet: LV@K+1.1, KZ@D+1.2
- **8** Çamaşır: KL@K+0.0
- **9** Oda (arka cephe): YT@B+0.0, KM@B+1.0, GD2@B+1.7, CM@G+2.2, KT@K+2.6
- **10** Antre: VS@K+1.0, AY@G+0.0

### P10. 2+1, L planlı (L biçimli yaşama alanı)

Yemek köşesi L'nin kısa kolunda; kuzeydoğu köşesi binanın çentiği (aydınlık). Dış ölçü 10.4 x 11.2 m (kapalı alan 92 m²). Penceresi olan (dış) duvarlar: K, G, B. Giriş kapısı: D duvarında, 5 odasına açılır, merkez y = 7.1 m.

```text
+------=========-----+
|aaa                 |
|                    |
|                    |
I                    |
I                    |
I            SSSSS   |
|T           SSSSS   |
|T      hhh1 SSSSS   +---=======---+-----======-----+
|T      hhh  SSSSS                  FF===EEE===OOO==|
|T           SSSSS                                  |
|            SSSSS                                  |
|                           2              3        |
|                     mmmmmmmm                      |
|                     mmmmmmmm                      |
|*                    mmmmmmmm                      |
+--------....--------+-------------+----+....-------+
|                                                   >
|                   4                         5     >
|                                        yyy        |
+--------------....+------...------+....+-----------+
|                  |WW          ccc|                |
I                ss|WW             |       8        |
I    YYYYYYYYY   ss|               |              LL|
I   6YYYYYYYYY   ss|n      7       |CC              |
|    YYYYYYYYY     |YYYYYYYYYY     +-------==-------+
|    YYYYYYYYY     |YYYYYYYYYY     |
|  nnYYYYYYYYYnn   |YYYYYYYYYY     |
+------------------+-----=====-----+
```

| No | Oda | Ölçü (x * y, m) | m² | Köşeler (x0,y0 - x1,y1) | Açıldığı yer |
| --- | --- | --- | --- | --- | --- |
| 1 | Salon (uzun kol) | 4.2*6.4 | 26.9 | 0.0,0.0 - 4.2,6.4 | 2 (açık); 4 (kapı x=2.1, buraya açılır) |
| 2 | Yemek köşesi (kısa kol) | 2.8*3.0 | 8.4 | 4.2,3.4 - 7.0,6.4 | 1 (açık); 3 (açık) |
| 3 | Mutfak | 3.4*3.0 | 10.2 | 7.0,3.4 - 10.4,6.4 | 2 (açık); 5 (kapı x=8.5, buraya açılır) |
| 4 | Hol | 8.0*1.4 | 11.2 | 0.0,6.4 - 8.0,7.8 | 5 (açık); 1 (kapı x=2.1); 6 (kapı x=3.3); 7 (kapı x=5.4); 8 (kapı x=7.5) |
| 5 | Antre | 2.4*1.4 | 3.4 | 8.0,6.4 - 10.4,7.8 | 4 (açık); 3 (kapı x=8.5); dış (giriş y=7.1) |
| 6 | Ana yatak odası | 3.8*3.4 | 12.9 | 0.0,7.8 - 3.8,11.2 | 4 (kapı x=3.3, buraya açılır) |
| 7 | Oda | 3.2*3.4 | 10.9 | 3.8,7.8 - 7.0,11.2 | 4 (kapı x=5.4, buraya açılır) |
| 8 | Banyo | 3.4*2.4 | 8.2 | 7.0,7.8 - 10.4,10.2 | 4 (kapı x=7.5, buraya açılır) |

Pencereler (oda:duvar merkez genişlik): 1:K x=2.1 g=2.0 · 1:B y=2.2 g=1.4 · 2:K x=5.6 g=1.6 · 3:K x=8.7 g=1.4 · 6:B y=9.5 g=1.4 · 7:G x=5.4 g=1.4 · 8:G x=8.7 g=0.6 (küçük, yüksek).

Eşya (kod@sırt duvarı+kaçıklık; serbest olanlarda @(x,y) oda köşesinden ve yüzün baktığı yön):

- **1** Salon (uzun kol): TV@B+2.9, K3@(2.6,2.55) yüz B, SH@(1.65,3.15) yüz B, K1@K+0.0, KT@K+3.4, BT@B+6.0
- **2** Yemek köşesi (kısa kol): YM4@(0.1,1.7) 1.6x1.2
- **3** Mutfak: BZ@K+0.0, TZ@K+0.6, EV@K+1.2, TZ@K+1.8, OC@K+2.4, TZk@K+3.0
- **5** Antre: AY@G+0.0
- **6** Ana yatak odası: YC@G+1.0, KM@G+0.55, KM@G+2.7, GD3@K+0.0, SF@D+1.2
- **7** Oda: YT@B+2.4, KM@B+1.95, GD2@B+0.0, CM@D+0.0
- **8** Banyo: KV@K+0.95, KZ@K+3.0, LV@D+1.3, CAM@G+0.0

### P11. 3+1, ebeveyn banyolu, kapalı mutfak

4 kişilik aile. Ebeveyn odasının kendi banyosu var. Dış ölçü 12.8 x 9.6 m (kapalı alan 113 m²). Penceresi olan (dış) duvarlar: K, G. Giriş kapısı: B duvarında, 4 odasına açılır, merkez y = 5.3 m.

```text
:~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~:
:                    11                     :
:                                           :
+------====------+---#####-----=========----+------========-----+
|FF       mmmmmm |        aaaa    mmmmmmmmm |WW                 |
|==       mmmmmm |        aaaa    mmmmmmmmm |WW               nn|
|EE       mmmmmm |                mmmmmmmmm |WW       YYYYYYYYYY|
|EE       mmmmmm |            SSSSmmmmmmmmm |WW       YYYYYYYYYY|
|==              |T      hhh  SSSS          |        3YYYYYYYYYY|
|OO     1        |T      hhh 2SSSS          |         YYYYYYYYYY|
|OO              |T      hhh  SSSS          |         YYYYYYYYYY|
|==              |            SSSS          |                 nn|
|                |                          |                   |
|                |                          |     sssss         |
|                |*                         +-....-+----....----+
+------------....+-----------....-----------+      |        ZZ  |
|                                                  |     6      |
>       4                     5                    |UUU         |
|yyy                                               |UUU         |
+------....------+------...------+-....-+---....---+--+----==---+
|WW              |WW          ccc|      |       ZZ    |
|WW              |WW          ccc|      |VVV          |
|WW              |WW             |L 9   |VVV  10      |
|       7        |       8       |L     |VVV          |
|n               |n              | ZZZ  |VVV       CCC|
|YYYYYYYYY       |YYYYYYYYYY     | ZZZ  |VVV       CCC|
|YYYYYYYYY       |YYYYYYYYYY     +------+-----==------+
|YYYYYYYYY       |YYYYYYYYYY     |
+-----======-----+----======-----+
```

| No | Oda | Ölçü (x * y, m) | m² | Köşeler (x0,y0 - x1,y1) | Açıldığı yer |
| --- | --- | --- | --- | --- | --- |
| 1 | Mutfak | 3.4*4.4 | 15.0 | 0.0,0.0 - 3.4,4.4 | 4 (kapı x=2.9, buraya açılır) |
| 2 | Salon | 5.4*4.8 | 25.9 | 3.4,0.0 - 8.8,4.8 | 5 (kapı x=6.1, buraya açılır) |
| 3 | Ebeveyn yatak odası | 4.0*4.2 | 16.8 | 8.8,0.0 - 12.8,4.2 | 5 (kapı x=9.5, buraya açılır); 6 (kapı x=11.5) |
| 4 | Antre | 3.4*1.8 | 6.1 | 0.0,4.4 - 3.4,6.2 | 5 (açık); 1 (kapı x=2.9); 7 (kapı x=1.7); dış (giriş y=5.3) |
| 5 | Koridor | 5.4*1.4 + 1.4*2.0 | 10.4 | 3.4,4.8 - 8.8,6.2 ; 8.8,4.2 - 10.2,6.2 | 4 (açık); 2 (kapı x=6.1); 3 (kapı x=9.5); 8 (kapı x=5.0); 10 (kapı x=9.1); 9 (kapı x=7.3) |
| 6 | Ebeveyn banyosu | 2.6*2.0 | 5.2 | 10.2,4.2 - 12.8,6.2 | 3 (kapı x=11.5, buraya açılır) |
| 7 | Çocuk odası 1 | 3.4*3.4 | 11.6 | 0.0,6.2 - 3.4,9.6 | 4 (kapı x=1.7, buraya açılır) |
| 8 | Çocuk odası 2 | 3.2*3.4 | 10.9 | 3.4,6.2 - 6.6,9.6 | 5 (kapı x=5.0, buraya açılır) |
| 9 | Tuvalet | 1.4*2.6 | 3.6 | 6.6,6.2 - 8.0,8.8 | 5 (kapı x=7.3, buraya açılır) |
| 10 | Aile banyosu + çamaşır | 2.8*2.6 | 7.3 | 8.0,6.2 - 10.8,8.8 | 5 (kapı x=9.1, buraya açılır) |
| 11 | Balkon | 8.8*1.4 | 12.3 | 0.0,-1.4 - 8.8,0.0 | - |

Pencereler (oda:duvar merkez genişlik): 6:G x=11.8 g=0.6 (küçük, yüksek) · 1:K x=1.7 g=1.2 · 2:K x=4.6 g=1.2 (balkon kapısı) · 2:K x=7.1 g=2.0 · 3:K x=10.9 g=1.8 · 7:G x=1.7 g=1.4 · 8:G x=5.0 g=1.4 · 10:G x=9.4 g=0.6 (küçük, yüksek).

Eşya (kod@sırt duvarı+kaçıklık; serbest olanlarda @(x,y) oda köşesinden ve yüzün baktığı yön):

- **1** Mutfak: BZ@B+0.0, TZ@B+0.6, EV@B+1.2, TZ@B+1.8, OC@B+2.4, TZk@B+3.0, YM4@(2.1,0.1) 1.2x1.6
- **2** Salon: TV@B+1.6, K3@(2.6,1.25) yüz B, SH@(1.65,1.85) yüz B, YM6@(3.5,0.1) 1.8x1.7, K1@K+1.8, KT@B+0.0, BT@B+4.4
- **3** Ebeveyn yatak odası: YC@D+1.2, KM@D+0.75, KM@D+2.9, GD3@B+0.0, SF@G+1.15
- **4** Antre: VS@K+0.0, AY@G+0.0
- **6** Ebeveyn banyosu: DS@B+1.1, KZ@K+1.75, LV@K+0.1
- **7** Çocuk odası 1: YT@B+2.4, KM@B+1.95, GD2@B+0.0, CM@K+2.15
- **8** Çocuk odası 2: YT@B+2.4, KM@B+1.95, GD2@B+0.0, CM@D+0.0
- **9** Tuvalet: KZ@G+0.5, LV@B+1.3
- **10** Aile banyosu + çamaşır: KV@B+0.9, KZ@K+1.55, LV@K+1.95, CAM@G+2.2

### P12. 3+1, açık mutfaklı, geniş cephe

Salon-mutfak ortada, yatak odaları iki kanatta (ebeveyn ayrı kanat). Dış ölçü 13.6 x 10.2 m (kapalı alan 115 m²). Penceresi olan (dış) duvarlar: K, G, B. Giriş kapısı: G duvarında, 7 odasına açılır, merkez x = 8.3 m.

```text
                  :~~~~~~~~~~~~~~~~~~~~~~~~~~~~~:
                  :                             :
                  :             12              :
                  :                             :
+------=====------+---########------=========---+-----========------+
|YYYYYYYYY        |                   mmmmmmmmmm|WW                 |
|n                |            SSSS   mmmmmmmmmm|WW               nn|
|                 |T           SSSS   mmmmmmmmmm|WW       YYYYYYYYYY|
I                 |T      hhh  SSSS             |WW       YYYYYYYYYY|
I        1        |T      hhh  SSSS             |        3YYYYYYYYYY|
|WW               |T           SSSS2            |         YYYYYYYYYY|
|WW               |            SSSS             |                 nn|
|WW               |                             |                   |
|WW               |                             |     sssss         |
+-------...-------+                         aaaa+-....-+----....----+
|        4        .                         aaaa|      |        ZZ  |
|                 +                +            +      |     9      |
+-------...-------+                |v           |      |UUUU        |
|WW        cccccc |                |            |  8   |UUUU        |
|WW               |       6        |     7      |      +------------+
I                 |FF              |            .      |    VVVVVVVV|
I        5        |FF              |            |      .            |
In                |==EEE===OOO==   |yyy         |      |    10    LL|
|YYYYYYYYY        +------====------+---->>>>----+-....-+          LL|
|YYYYYYYYY        |                             |      |CC          |
+-----------------+                             |      |CC      ZZZZ|
                                                |L11   +------------+
                                                |L     |
                                                | ZZ   |
                                                +------+
```

| No | Oda | Ölçü (x * y, m) | m² | Köşeler (x0,y0 - x1,y1) | Açıldığı yer |
| --- | --- | --- | --- | --- | --- |
| 1 | Çocuk odası | 3.6*4.0 | 14.4 | 0.0,0.0 - 3.6,4.0 | 4 (kapı x=1.8, buraya açılır) |
| 2 | Salon + yemek | 6.0*5.0 | 30.0 | 3.6,0.0 - 9.6,5.0 | 6 (açık); 7 (açık); 4 (kapı y=4.5, buraya açılır) |
| 3 | Ebeveyn yatak odası | 4.0*4.2 | 16.8 | 9.6,0.0 - 13.6,4.2 | 8 (kapı x=10.3, buraya açılır); 9 (kapı x=12.3) |
| 4 | Sol hol | 3.6*1.4 | 5.0 | 0.0,4.0 - 3.6,5.4 | 1 (kapı x=1.8); 5 (kapı x=1.8); 2 (kapı y=4.5) |
| 5 | Oda 3 | 3.6*3.2 | 11.5 | 0.0,5.4 - 3.6,8.6 | 4 (kapı x=1.8, buraya açılır) |
| 6 | Açık mutfak | 3.4*2.8 | 9.5 | 3.6,5.0 - 7.0,7.8 | 2 (açık) |
| 7 | Antre | 2.6*2.8 | 7.3 | 7.0,5.0 - 9.6,7.8 | 2 (açık); 8 (kapı y=6.4); dış (giriş x=8.3) |
| 8 | Sağ hol | 1.4*3.6 | 5.0 | 9.6,4.2 - 11.0,7.8 | 7 (kapı y=6.4, buraya açılır); 3 (kapı x=10.3); 10 (kapı y=7.0); 11 (kapı x=10.3) |
| 9 | Ebeveyn banyosu | 2.6*2.0 | 5.2 | 11.0,4.2 - 13.6,6.2 | 3 (kapı x=12.3, buraya açılır) |
| 10 | Aile banyosu | 2.6*2.6 | 6.8 | 11.0,6.2 - 13.6,8.8 | 8 (kapı y=7.0, buraya açılır) |
| 11 | Misafir tuvaleti | 1.4*2.4 | 3.4 | 9.6,7.8 - 11.0,10.2 | 8 (kapı x=10.3, buraya açılır) |
| 12 | Balkon | 6.0*1.5 | 9.0 | 3.6,-1.5 - 9.6,0.0 | - |

Pencereler (oda:duvar merkez genişlik): 1:K x=1.8 g=1.4 · 1:B y=2.0 g=1.0 · 2:K x=5.1 g=1.8 (balkon kapısı) · 2:K x=8.1 g=2.0 · 3:K x=11.6 g=1.8 · 5:B y=7.0 g=1.4 · 6:G x=5.3 g=1.2.

Eşya (kod@sırt duvarı+kaçıklık; serbest olanlarda @(x,y) oda köşesinden ve yüzün baktığı yön):

- **1** Çocuk odası: YT@B+0.0, KM@B+1.0, GD2@B+2.5, CM@K+2.4
- **2** Salon + yemek: TV@B+1.3, K3@(2.6,0.95) yüz B, SH@(1.65,1.55) yüz B, YM6@(4.1,0.1) 1.8x1.7, K1@D+4.15, KT@K+2.4, BT@B+0.0
- **3** Ebeveyn yatak odası: YC@D+1.2, KM@D+0.75, KM@D+2.9, GD3@B+0.0, SF@G+1.15
- **5** Oda 3: YT@B+2.2, KM@B+1.75, GD1@B+0.0, CM@K+2.25
- **6** Açık mutfak: BZ@B+1.6, TZ@B+2.2, EV@G+0.65, TZ@G+1.25, OC@G+1.85, TZk@G+2.45
- **7** Antre: VS@B+0.0, AY@G+0.0
- **9** Ebeveyn banyosu: DS@B+1.1, KZ@K+1.75, LV@K+0.1
- **10** Aile banyosu: KV@K+0.9, KZ@D+2.2, LV@D+1.3, CAM@G+0.0
- **11** Misafir tuvaleti: KZ@G+0.5, LV@B+1.1

### P13. 3+1, köşe daire, salon köşede

K ve B cepheleri pencereli; ebeveyn süiti batı cephede. Dış ölçü 11.6 x 11.0 m (kapalı alan 109 m²). Penceresi olan (dış) duvarlar: K, B. Giriş kapısı: G duvarında, 7 odasına açılır, merkez x = 6.25 m.

```text
:~~~~~~~~~~~~~~~~~~~~~~~~~~~:
:            11             :
:                           :
+---######-------========---+----======----+----======----+
|             aaaammmmmmmmmm|YYYYYYYYY     |YYYYYYYYY     |
|             aaaammmmmmmmmm|YYYYYYYYY     |YYYYYYYYY     |
|                 mmmmmmmmmm|n             |n             |
I                 mmmmmmmmmm|              |              |
I                           |WW    2       |      3       |
I             1             |WW            |              |
I            SSSSS          |WW            |WW         ccc|
|T           SSSSS          |              |WW         ccc|
|T      hhh  SSSSS          |    cccccc    |WW         ccc|
|T      hhh  SSSSS          |    cccccc    |WW         ccc|
|T           SSSSS          +....----------+-----....-----+
|*           SSSSS          |                 6           |
+------------------+--....--+     +                       |
|FF===EEE===OOO==  |               -----...-----+-....-+--+
I                  |              |VVV     ZZ   |      |
I        4         .              |VVV          |      |
|  mmmmmmm         |y     7       |VVV   9    LL|L10   |
|  mmmmmmm         |y             |             |L     |
+------------------+              |       CCC   | ZZ   |
|WWWWWWWWW         .              |       CCC   | ZZ   |
I                  +--------+->>>>+-------------+------+
I        5         |Z  UUUUU|
I    YYYYYYYYY     |   UUUUU|
I    YYYYYYYYY     |   8    |
|    YYYYYYYYY     .      LL|
|    YYYYYYYYY     |      LL|
|  nnYYYYYYYYYnn   |        |
+------------------+--------+
```

| No | Oda | Ölçü (x * y, m) | m² | Köşeler (x0,y0 - x1,y1) | Açıldığı yer |
| --- | --- | --- | --- | --- | --- |
| 1 | Salon (köşe) | 5.6*5.0 | 28.0 | 0.0,0.0 - 5.6,5.0 | 7 (kapı x=4.7, buraya açılır) |
| 2 | Çocuk odası 1 | 3.0*4.0 | 12.0 | 5.6,0.0 - 8.6,4.0 | 6 (kapı x=6.1, buraya açılır) |
| 3 | Çocuk odası 2 | 3.0*4.0 | 12.0 | 8.6,0.0 - 11.6,4.0 | 6 (kapı x=10.1, buraya açılır) |
| 4 | Mutfak | 3.8*2.4 | 9.1 | 0.0,5.0 - 3.8,7.4 | 7 (kapı y=6.2, buraya açılır) |
| 5 | Ebeveyn yatak odası | 3.8*3.6 | 13.7 | 0.0,7.4 - 3.8,11.0 | 7 (kapı y=7.9, buraya açılır); 8 (kapı y=9.7) |
| 6 | Koridor | 4.8*1.4 + 1.2*1.0 | 7.9 | 6.8,4.0 - 11.6,5.4 ; 5.6,4.0 - 6.8,5.0 | 7 (açık); 2 (kapı x=6.1); 3 (kapı x=10.1); 9 (kapı x=8.2); 10 (kapı x=10.3) |
| 7 | Antre | 3.0*3.4 | 10.2 | 3.8,5.0 - 6.8,8.4 | 6 (açık); 1 (kapı x=4.7); 4 (kapı y=6.2); 5 (kapı y=7.9); dış (giriş x=6.25) |
| 8 | Ebeveyn banyosu | 1.8*2.6 | 4.7 | 3.8,8.4 - 5.6,11.0 | 5 (kapı y=9.7, buraya açılır) |
| 9 | Aile banyosu | 2.8*2.6 | 7.3 | 6.8,5.4 - 9.6,8.0 | 6 (kapı x=8.2, buraya açılır) |
| 10 | Tuvalet | 1.4*2.6 | 3.6 | 9.6,5.4 - 11.0,8.0 | 6 (kapı x=10.3, buraya açılır) |
| 11 | Balkon | 5.6*1.4 | 7.8 | 0.0,-1.4 - 5.6,0.0 | - |

Pencereler (oda:duvar merkez genişlik): 1:K x=1.4 g=1.4 (balkon kapısı) · 1:K x=4.1 g=1.8 · 1:B y=2.2 g=1.8 · 2:K x=7.1 g=1.4 · 3:K x=10.1 g=1.4 · 5:B y=9.2 g=1.6 · 4:B y=6.2 g=1.0.

Eşya (kod@sırt duvarı+kaçıklık; serbest olanlarda @(x,y) oda köşesinden ve yüzün baktığı yön):

- **1** Salon (köşe): TV@B+3.1, K3@(2.6,2.75) yüz B, SH@(1.65,3.35) yüz B, YM6@(3.7,0.1) 1.8x1.7, K1@K+2.8, KT@B+0.0, BT@B+4.6
- **2** Çocuk odası 1: YT@B+0.0, KM@B+1.0, GD2@B+1.6, CM@G+0.95, KT@K+2.2
- **3** Çocuk odası 2: YT@B+0.0, KM@B+1.0, GD2@B+2.5, CM@D+2.8, KT@K+2.2
- **4** Mutfak: BZ@K+0.0, TZ@K+0.6, EV@K+1.2, TZ@K+1.8, OC@K+2.4, TZk@K+3.0, YM2@(0.7,1.5) 1.4x0.8
- **5** Ebeveyn yatak odası: YC@G+1.0, KM@G+0.55, KM@G+2.7, GD3@K+0.0
- **7** Antre: AY@B+1.65
- **8** Ebeveyn banyosu: DS@K+0.9, KZ@K+0.0, LV@D+1.5
- **9** Aile banyosu: KV@B+0.0, KZ@K+1.85, LV@D+1.0, CAM@G+1.7
- **10** Tuvalet: KZ@G+0.5, LV@B+1.3

### P14. 3+1, uzun koridorlu eski apartman tipi

Odalar tek koridora dizilir; kapalı mutfak + kiler + küçük misafir odası. Dış ölçü 14.4 x 8.8 m (kapalı alan 122 m²). Penceresi olan (dış) duvarlar: K, G, B. Giriş kapısı: G duvarında, 6 odasına açılır, merkez x = 3.7 m.

```text
+------===========------+-----=======-----+----======----+----======----+
|aaa                    |WW               |YYYYYYYYY     |YYYYYYYYYY    |
|                       |WW             nn|n             |n             |
|     SSSSS             |WW     YYYYYYYYYY|n             |n             |
I     SSSSS  hhh      TT|WW     YYYYYYYYYY|              |              |
I     SSSSS 1hhh      TT|      2YYYYYYYYYY|      3       |      4       |
I     SSSSS  hhh      TT|       YYYYYYYYYY|              |              |
|mmmmmSSSSS             |               nn|WW            |WW            |
|mmmmm                  |                 |WW         ccc|WW         ccc|
|mmmmm                  |        sssss    |WW         ccc|WW         ccc|
|mmmmm                  +....-------------+-----....-----+-----....-----+
+------------+---....---+                                               |
|cc          |v                                 5                       |
|cc          |                                                          |
|            |        yy+-------....-------+-....-+-----...-----+--...--+
|            |        yy|             mmmm |      |VVV     ZZ   |       |
I     7      .    6     |             mmmm |      |VVV        LL|       |
I            |          |             mmmm |      |VVV  10    LL|L 11   |
|            |          |        8         |R 9   |             |L      |
| SSSSSSSS   |          |FF                |R     |       CCC   |  ZZ   |
| SSSSSSSS   |          |==EEE===OOO==     |R     +-------------+-------+
+------------+--->>>>---+==EEE===OOO==     |R     |
                        +------=======-----+------+
```

| No | Oda | Ölçü (x * y, m) | m² | Köşeler (x0,y0 - x1,y1) | Açıldığı yer |
| --- | --- | --- | --- | --- | --- |
| 1 | Salon | 4.8*4.4 | 21.1 | 0.0,0.0 - 4.8,4.4 | 6 (kapı x=3.7, buraya açılır) |
| 2 | Yatak odası 1 | 3.6*4.2 | 15.1 | 4.8,0.0 - 8.4,4.2 | 5 (kapı x=5.3, buraya açılır) |
| 3 | Yatak odası 2 | 3.0*4.2 | 12.6 | 8.4,0.0 - 11.4,4.2 | 5 (kapı x=9.9, buraya açılır) |
| 4 | Yatak odası 3 | 3.0*4.2 | 12.6 | 11.4,0.0 - 14.4,4.2 | 5 (kapı x=12.9, buraya açılır) |
| 5 | Uzun koridor | 9.6*1.4 | 13.4 | 4.8,4.2 - 14.4,5.6 | 6 (açık); 2 (kapı x=5.3); 3 (kapı x=9.9); 4 (kapı x=12.9); 8 (kapı x=6.7); 9 (kapı x=9.3); 10 (kapı x=11.4); 11 (kapı x=13.6) |
| 6 | Antre | 2.2*4.0 | 8.8 | 2.6,4.4 - 4.8,8.4 | 5 (açık); 1 (kapı x=3.7); 7 (kapı y=6.4); dış (giriş x=3.7) |
| 7 | Misafir köşesi | 2.6*4.0 | 10.4 | 0.0,4.4 - 2.6,8.4 | 6 (kapı y=6.4, buraya açılır) |
| 8 | Mutfak | 3.8*3.2 | 12.2 | 4.8,5.6 - 8.6,8.8 | 5 (kapı x=6.7, buraya açılır) |
| 9 | Kiler | 1.4*3.2 | 4.5 | 8.6,5.6 - 10.0,8.8 | 5 (kapı x=9.3, buraya açılır) |
| 10 | Banyo | 2.8*2.6 | 7.3 | 10.0,5.6 - 12.8,8.2 | 5 (kapı x=11.4, buraya açılır) |
| 11 | Tuvalet | 1.6*2.6 | 4.2 | 12.8,5.6 - 14.4,8.2 | 5 (kapı x=13.6, buraya açılır) |

Pencereler (oda:duvar merkez genişlik): 1:K x=2.4 g=2.4 · 1:B y=2.2 g=1.4 · 2:K x=6.6 g=1.6 · 3:K x=9.9 g=1.4 · 4:K x=12.9 g=1.4 · 8:G x=6.8 g=1.4 · 7:B y=6.8 g=1.2.

Eşya (kod@sırt duvarı+kaçıklık; serbest olanlarda @(x,y) oda köşesinden ve yüzün baktığı yön):

- **1** Salon: TV@D+1.4, K3@(1.3,1.05) yüz D, SH@(2.6,1.65) yüz D, YM4@(0.1,2.7) 1.2x1.6, K1@K+0.0, KT@K+4.0, BT@K+3.6
- **2** Yatak odası 1: YC@D+1.2, KM@D+0.75, KM@D+2.9, GD3@B+0.0, SF@G+1.75
- **3** Yatak odası 2: YT@B+0.0, KM@B+1.0, GD2@B+2.7, CM@D+3.0, KT@K+2.2
- **4** Yatak odası 3: YT@B+0.0, KM@B+1.0, GD2@B+2.7, CM@D+3.0, KT@K+2.2
- **6** Antre: VS@B+0.0, AY@D+1.2
- **7** Misafir köşesi: CM@B+0.0, K2@G+0.5, KT@K+1.8
- **8** Mutfak: BZ@B+2.0, TZ@B+2.6, EV@G+0.65, TZ@G+1.25, OC@G+1.85, TZk@G+2.45, YM2@(2.9,0.1) 0.8x1.4
- **9** Kiler: KL@B+2.4, KL@B+1.6
- **10** Banyo: KV@B+0.0, KZ@K+1.85, LV@D+1.0, CAM@G+1.7
- **11** Tuvalet: KZ@G+0.6, LV@B+1.3

### P15. 4+1, ebeveyn süiti ve giyinme odalı

Geniş aile. Süit = yatak + giyinme + banyo. Dış ölçü 14.6 x 10.4 m (kapalı alan 141 m²). Penceresi olan (dış) duvarlar: K, G. Giriş kapısı: B duvarında, 4 odasına açılır, merkez y = 5.9 m.

```text
                   :~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~:
                   :                              :
                   :             13               :
                   :                              :
+------======------+---#########-----===========--+------=========-------+
|==         mmmmmm |                aaaammmmmmmmmm|                      |
|==         mmmmmm |                    mmmmmmmmmm|n                     |
|EE         mmmmmm |            SSSS    mmmmmmmmmm|YYYYYYYYY             |
|==      1         |T           SSSS              |YYYYYYYYY             |
|==                |T      hhh  SSSS              |YYYYYYYYY 3           |
|OO                |T      hhh  SSSS2             |YYYYYYYYY             |
|==                |T           SSSS              |n                     |
|          +-------+            SSSS              |                      |
|          |     ZZ|                              |                      |
|          |   8   |                              |                      |
|          |       |                              +-...-+--...--+--....--+
+....------+--...--+                              |     |       |        |
|                  +-------------....-------------+     |WW     |        |
>        4                                              |WW 6   |VVV7  LL|
>                                    5                  |WW     |VVV     |
|yyy                                                    |WW     |VVV     |
+------------....+-+----....----+-----...-----+---...---+--+----+VVV     |
|YYYYYYYYY       |WW         ccc|WW        ccc|            |    +---==---+
|n               |WW         ccc|WW        ccc|            |
|                |              |             |VVV 12      |
|       9        |     10       |     11      |VVV         |
|WW              |n             |n            |VVV         |
|WW              |YYYYYYYYYY    |YYYYYYYYY    |VVV      CCC|
|WW        cccccc|YYYYYYYYYY    |YYYYYYYYY    +-----==-----+
|WW        cccccc|YYYYYYYYYY    |YYYYYYYYY    |
+-----======-----+----======----+---======----+
```

| No | Oda | Ölçü (x * y, m) | m² | Köşeler (x0,y0 - x1,y1) | Açıldığı yer |
| --- | --- | --- | --- | --- | --- |
| 1 | Mutfak + kahvaltı | 3.8*3.4 + 2.2*1.6 | 16.4 | 0.0,0.0 - 3.8,3.4 ; 0.0,3.4 - 2.2,5.0 | 4 (kapı x=0.5, buraya açılır) |
| 2 | Salon | 6.2*5.2 | 32.2 | 3.8,0.0 - 10.0,5.2 | 5 (kapı x=6.9, buraya açılır) |
| 3 | Ebeveyn yatak odası | 4.6*4.4 | 20.2 | 10.0,0.0 - 14.6,4.4 | 5 (kapı x=10.6, buraya açılır); 6 (kapı x=12.0); 7 (kapı x=13.7) |
| 4 | Antre | 3.8*1.8 | 6.8 | 0.0,5.0 - 3.8,6.8 | 5 (açık); 1 (kapı x=0.5); 9 (kapı x=2.9); 8 (kapı x=3.0); dış (giriş y=5.9) |
| 5 | Koridor | 7.4*1.6 + 1.2*0.8 | 12.8 | 3.8,5.2 - 11.2,6.8 ; 10.0,4.4 - 11.2,5.2 | 4 (açık); 2 (kapı x=6.9); 3 (kapı x=10.6); 10 (kapı x=5.1); 11 (kapı x=7.8); 12 (kapı x=10.2) |
| 6 | Giyinme odası | 1.6*2.4 | 3.8 | 11.2,4.4 - 12.8,6.8 | 3 (kapı x=12.0, buraya açılır) |
| 7 | Ebeveyn banyosu | 1.8*3.0 | 5.4 | 12.8,4.4 - 14.6,7.4 | 3 (kapı x=13.7, buraya açılır) |
| 8 | Misafir tuvaleti | 1.6*1.6 | 2.6 | 2.2,3.4 - 3.8,5.0 | 4 (kapı x=3.0, buraya açılır) |
| 9 | Oda 2 | 3.4*3.6 | 12.2 | 0.0,6.8 - 3.4,10.4 | 4 (kapı x=2.9, buraya açılır) |
| 10 | Oda 3 | 3.0*3.6 | 10.8 | 3.4,6.8 - 6.4,10.4 | 5 (kapı x=5.1, buraya açılır) |
| 11 | Oda 4 (misafir/çalışma) | 2.8*3.6 | 10.1 | 6.4,6.8 - 9.2,10.4 | 5 (kapı x=7.8, buraya açılır) |
| 12 | Aile banyosu | 2.6*3.0 | 7.8 | 9.2,6.8 - 11.8,9.8 | 5 (kapı x=10.2, buraya açılır) |
| 13 | Balkon | 6.2*1.5 | 9.3 | 3.8,-1.5 - 10.0,0.0 | - |

Pencereler (oda:duvar merkez genişlik): 1:K x=1.9 g=1.4 · 2:K x=5.4 g=1.8 (balkon kapısı) · 2:K x=8.4 g=2.2 · 3:K x=12.3 g=2.0 · 9:G x=1.7 g=1.4 · 10:G x=4.9 g=1.4 · 11:G x=7.8 g=1.4 · 12:G x=10.5 g=0.6 (küçük, yüksek) · 7:G x=13.7 g=0.6 (küçük, yüksek).

Eşya (kod@sırt duvarı+kaçıklık; serbest olanlarda @(x,y) oda köşesinden ve yüzün baktığı yön):

- **1** Mutfak + kahvaltı: BZ@B+0.0, TZ@B+0.6, EV@B+1.2, TZ@B+1.8, OC@B+2.4, TZk@B+3.0, YM4@(2.5,0.1) 1.2x1.6
- **2** Salon: TV@B+1.8, K3@(2.6,1.45) yüz B, SH@(1.65,2.05) yüz B, YM6@(4.3,0.1) 1.8x1.7, K1@K+3.4, KT@K+2.5, BT@B+0.0
- **3** Ebeveyn yatak odası: YC@B+1.3, KM@B+0.85, KM@B+3.0, SF@K+1.8
- **4** Antre: VS@K+0.95, AY@G+0.0
- **6** Giyinme odası: GD2@B+0.9
- **7** Ebeveyn banyosu: KV@B+1.3, KZ@K+0.05, LV@D+1.2
- **8** Misafir tuvaleti: LV@K+0.0, KZ@K+1.2
- **9** Oda 2: YT@B+0.0, KM@B+1.0, GD2@B+2.1, CM@G+2.2
- **10** Oda 3: YT@B+2.6, KM@B+2.15, GD2@B+0.0, CM@D+0.0
- **11** Oda 4 (misafir/çalışma): YT@B+2.6, KM@B+2.15, GD2@B+0.0, CM@D+0.0
- **12** Aile banyosu: KV@B+1.3, KZ@K+0.0, LV@K+1.75, CAM@G+2.0

### P16. 4+2, köşe daire, iki salonlu (misafir salonu + oturma odası)

Geniş aile. Köşede misafir salonu, ortada günlük oturma odası. Dış ölçü 13.6 x 13.2 m (kapalı alan 153 m²). Penceresi olan (dış) duvarlar: K, G, B. Giriş kapısı: D duvarında, 6 odasına açılır, merkez y = 5.1 m.

```text
:~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~:
:                      15                       :
:                                               :
+---######-------=======---+-----=========------+-----========------+
|                      aaaa|aaa                 |WW                 |
|                      aaaa|aaa                 |WW                 |
|                          |            SSSS    |WW               nn|
I        SSSSS             |T           SSSS    |WW       YYYYYYYYYY|
I        SSSSS  hhh      TT|T      hhh  SSSS    |         YYYYYYYYYY|
I        SSSSS1 hhh      TT|T      hhh2 SSSS    |        3YYYYYYYYYY|
I        SSSSS  hhh      TT|T           SSSS    |         YYYYYYYYYY|
ImmmmmmmmSSSSS             |            SSSS    |                 nn|
|mmmmmmmm                  |                    |                   |
|mmmmmmmm                  |                    | ssss              |
|mmmmmmmm                  |*                   | ssss              |
|mmmmmmmm                  +-+-------....-------+--------...--------+
+------------------+--...--+                    6                   >
|FF     mmmmmm     |                                                >
I==     mmmmmm     |       yy+-....-+-....-+----....----+-------....+
IEE     mmmmmm     |       yy|      |      |VVV     ZZ  |UUU ZZ     |
I==      4         .    5    |R     |      |VVV       LL|         LL|
I==                |v        |R 7   |L 8   |VVV  9    LL|    10   LL|
|OO                |v        |R     |L     |            |           |
|==                |v        |R     | ZZ   |      CCC   |           |
+------------------+         +----+-+------+--------+---+-----------+
|YYYYYYYYY         |              |         WWWWWWWW|
|YYYYYYYYY         .     11       .                 |
In                 |              |YYYYYYYYY        |
I       12         +-----....-----+YYYYYYYYY14      |
I                  |WW         ccc|YYYYYYYYY        |
|                  |WW         ccc|n                |
|WW                |WW            |           cccccc|
|WW          cccccc|     13       +-----======------+
+------------------+n             |
                   |YYYYYYYYYY    |
                   |YYYYYYYYYY    |
                   +----======----+
```

| No | Oda | Ölçü (x * y, m) | m² | Köşeler (x0,y0 - x1,y1) | Açıldığı yer |
| --- | --- | --- | --- | --- | --- |
| 1 | Misafir salonu (köşe) | 5.4*5.0 | 27.0 | 0.0,0.0 - 5.4,5.0 | 5 (kapı x=4.6, buraya açılır) |
| 2 | Oturma odası | 4.2*4.4 | 18.5 | 5.4,0.0 - 9.6,4.4 | 6 (kapı x=7.7, buraya açılır) |
| 3 | Ebeveyn yatak odası | 4.0*4.4 | 17.6 | 9.6,0.0 - 13.6,4.4 | 6 (kapı x=11.6, buraya açılır) |
| 4 | Mutfak | 3.8*3.4 | 12.9 | 0.0,5.0 - 3.8,8.4 | 5 (kapı y=6.7, buraya açılır) |
| 5 | Antre | 2.0*3.4 + 0.4*0.6 | 7.0 | 3.8,5.0 - 5.8,8.4 ; 5.4,4.4 - 5.8,5.0 | 6 (açık); 11 (açık); 1 (kapı x=4.6); 4 (kapı y=6.7) |
| 6 | Koridor | 7.8*1.4 | 10.9 | 5.8,4.4 - 13.6,5.8 | 5 (açık); 2 (kapı x=7.7); 3 (kapı x=11.6); 7 (kapı x=6.5); 8 (kapı x=7.9); 9 (kapı x=9.9); 10 (kapı x=13.1); dış (giriş y=5.1) |
| 7 | Kiler | 1.4*2.6 | 3.6 | 5.8,5.8 - 7.2,8.4 | 6 (kapı x=6.5, buraya açılır) |
| 8 | Tuvalet | 1.4*2.6 | 3.6 | 7.2,5.8 - 8.6,8.4 | 6 (kapı x=7.9, buraya açılır) |
| 9 | Aile banyosu | 2.6*2.6 | 6.8 | 8.6,5.8 - 11.2,8.4 | 6 (kapı x=9.9, buraya açılır) |
| 10 | Ebeveyn banyosu | 2.4*2.6 | 6.2 | 11.2,5.8 - 13.6,8.4 | 6 (kapı x=13.1, buraya açılır) |
| 11 | Arka hol | 3.0*1.4 | 4.2 | 3.8,8.4 - 6.8,9.8 | 5 (açık); 12 (kapı y=9.1); 13 (kapı x=5.3); 14 (kapı y=9.1) |
| 12 | Oda 2 | 3.8*3.4 | 12.9 | 0.0,8.4 - 3.8,11.8 | 11 (kapı y=9.1, buraya açılır) |
| 13 | Oda 3 | 3.0*3.4 | 10.2 | 3.8,9.8 - 6.8,13.2 | 11 (kapı x=5.3, buraya açılır) |
| 14 | Oda 4 | 3.6*3.2 | 11.5 | 6.8,8.4 - 10.4,11.6 | 11 (kapı y=9.1, buraya açılır) |
| 15 | Balkon | 9.6*1.4 | 13.4 | 0.0,-1.4 - 9.6,0.0 | - |

Pencereler (oda:duvar merkez genişlik): 1:K x=1.4 g=1.4 (balkon kapısı) · 1:K x=4.0 g=1.8 · 1:B y=2.5 g=2.0 · 2:K x=7.5 g=2.0 · 3:K x=11.6 g=1.8 · 4:B y=6.7 g=1.4 · 12:B y=10.1 g=1.4 · 13:G x=5.3 g=1.4 · 14:G x=8.6 g=1.4.

Eşya (kod@sırt duvarı+kaçıklık; serbest olanlarda @(x,y) oda köşesinden ve yüzün baktığı yön):

- **1** Misafir salonu (köşe): TV@D+1.7, K3@(1.9,1.35) yüz D, SH@(3.2,1.95) yüz D, YM6@(0.1,3.1) 1.7x1.8, K1@K+4.55, KT@K+2.1, BT@B+0.0
- **2** Oturma odası: TV@B+1.4, K3@(2.6,1.05) yüz B, SH@(1.65,1.65) yüz B, K1@K+0.0, KT@K+3.4, BT@B+4.0
- **3** Ebeveyn yatak odası: YC@D+1.3, KM@D+0.85, KM@D+3.0, GD3@B+0.0, SF@G+0.3
- **4** Mutfak: BZ@B+0.0, TZ@B+0.6, EV@B+1.2, TZ@B+1.8, OC@B+2.4, TZk@B+3.0, YM4@(1.7,0.1) 1.2x1.6
- **5** Antre: VS@B+2.75, AY@D+1.4
- **7** Kiler: KL@B+1.8, KL@B+1.0
- **8** Tuvalet: KZ@G+0.5, LV@B+1.3
- **9** Aile banyosu: KV@B+0.0, KZ@K+1.75, LV@D+1.0, CAM@G+1.5
- **10** Ebeveyn banyosu: DS@K+0.0, KZ@K+1.05, LV@D+1.0
- **12** Oda 2: YT@B+0.0, KM@B+1.0, GD1@B+2.5, CM@G+2.6, KT@K+2.1
- **13** Oda 3: YT@B+2.4, KM@B+1.95, GD2@B+0.0, CM@D+0.0
- **14** Oda 4: YT@B+1.15, KM@B+2.15, GD2@K+2.1, CM@G+2.4, KT@K+0.9

### P17. Çatı dubleksi, alt kat (gündüz katı)

Aile. İç merdivene açık salon-mutfak tarafından (kovanın K ucundan) çıkılır; dönüş sahanlığı G ucunda, pencereli. Üst kat P18 aynı koordinatları kullanır. Dış ölçü 10.8 x 7.6 m (kapalı alan 76 m²). Penceresi olan (dış) duvarlar: K, G, B. Giriş kapısı: G duvarında, 4 odasına açılır, merkez x = 4.4 m.

```text
:~~~~~~~~~~~~~~~~~~~~~~~~~~~:
:             8             :
:                           :
+----######------========---+------=====------+
|             aaaammmmmmmmmm FF===EEE===OOO== |
|             aaaammmmmmmmmm                  |
|                 mmmmmmmmmm                  |
|                 mmmmmmmmmm         2        |
I     SSSSSSSSSSS                             |
I     SSSSSSSSSSS                             |
I             1                               |
I        hhhhh                                |
|        hhhhh                         +-....-+-------+
|                                      |              |
|                                      |              |
|                           +          +              |
|*      TTTTTTT             |          |          SSSS|
+--....--+------+           +          |      7   SSSS|
|R       |      |         yy|    3     |          SSSS|
|R  6    |  5   |     4     |          |cc        SSSS|
|R       |      .           |          |cc            |
|CC      |ZZ    |           |          |cc            |
+--------+------+---->>>----+---====---+----======----+
```

| No | Oda | Ölçü (x * y, m) | m² | Köşeler (x0,y0 - x1,y1) | Açıldığı yer |
| --- | --- | --- | --- | --- | --- |
| 1 | Salon + yemek | 5.6*5.4 | 30.2 | 0.0,0.0 - 5.6,5.4 | 4 (açık); 2 (açık); 6 (kapı x=0.9) |
| 2 | Mutfak | 3.6*3.6 + 2.2*0.8 | 14.7 | 5.6,0.0 - 9.2,3.6 ; 5.6,3.6 - 7.8,4.4 | 1 (açık); 3 (açık); 7 (kapı x=8.5) |
| 3 | İç merdiven (U, kol 1.0 m) | 2.2*3.2 | 7.0 | 5.6,4.4 - 7.8,7.6 | 2 (açık) |
| 4 | Antre | 2.4*2.2 | 5.3 | 3.2,5.4 - 5.6,7.6 | 1 (açık); 5 (kapı y=6.5); dış (giriş x=4.4) |
| 5 | Tuvalet | 1.4*2.2 | 3.1 | 1.8,5.4 - 3.2,7.6 | 4 (kapı y=6.5, buraya açılır) |
| 6 | Kiler-çamaşır | 1.8*2.2 | 4.0 | 0.0,5.4 - 1.8,7.6 | 1 (kapı x=0.9, buraya açılır) |
| 7 | Çalışma odası | 3.0*4.0 | 12.0 | 7.8,3.6 - 10.8,7.6 | 2 (kapı x=8.5, buraya açılır) |
| 8 | Balkon | 5.6*1.4 | 7.8 | 0.0,-1.4 - 5.6,0.0 | - |

Pencereler (oda:duvar merkez genişlik): 1:K x=1.5 g=1.4 (balkon kapısı) · 1:K x=4.1 g=1.8 · 1:B y=2.7 g=1.8 · 2:K x=7.4 g=1.4 · 7:G x=9.3 g=1.4 · 3:G x=6.7 g=0.8.

Eşya (kod@sırt duvarı+kaçıklık; serbest olanlarda @(x,y) oda köşesinden ve yüzün baktığı yön):

- **1** Salon + yemek: TV@G+1.55, K3@(1.2,1.9) yüz G, SH@(1.8,3.2) yüz G, YM6@(3.7,0.1) 1.8x1.7, K1@K+2.8, KT@K+0.0, BT@B+5.0
- **2** Mutfak: BZ@K+0.0, TZ@K+0.6, EV@K+1.2, TZ@K+1.8, OC@K+2.4, TZk@K+3.0
- **4** Antre: AY@D+0.0
- **5** Tuvalet: KZ@G+0.1, LV@B+0.0
- **6** Kiler-çamaşır: CAM@B+1.6, KL@B+0.0, KL@B+0.8
- **7** Çalışma odası: CM@B+2.8, K2@D+1.2, KT@K+1.15

### P18. Çatı dubleksi, üst kat (gece katı + teras)

P17'nin üstü. Daire kapısı yok; kata iç merdivenden çıkılır. Dış ölçü 10.8 x 7.6 m (kapalı alan 71 m²). Penceresi olan (dış) duvarlar: K, G, B. Daire giriş kapısı yok (iç merdivenden çıkılır).

```text
:~~~~~~~~~~~~~~~+-------=========-------+-----===-----+
:               |s                      |   ZZ    UUUU|
:               |s                      .      2      |
:               |         YYYYYYYYY     .             |
:       9       .        1YYYYYYYYY     |             |
:               |         YYYYYYYYY     +-------------+
:               |         YYYYYYYYY     |      3      |
:               |         YYYYYYYYY     .             |
+---------------+....------------------++-------------+
|VVV  LLL ZZ    |                      |              |
|VVV            .                      .              |
IVVV    6       |           +          +YYYYYYYYYY    |
|VVV            |                      |YYYYYYYYYY    |
|            CCC|     4                |n     8       |
+---------------+                      |n             |
|RRRRRRR        |                5     |WW            |
|       7       .                      |WW            |
|               |                      |WW            |
|               |                      |WW      cccccc|
+---------------+-----------+----------+----======----+
```

| No | Oda | Ölçü (x * y, m) | m² | Köşeler (x0,y0 - x1,y1) | Açıldığı yer |
| --- | --- | --- | --- | --- | --- |
| 1 | Ebeveyn yatak odası | 4.8*3.4 | 16.3 | 3.2,0.0 - 8.0,3.4 | 4 (kapı x=3.7, buraya açılır); 3 (kapı y=2.7); 2 (kapı y=1.0); 9 (kapı y=1.7) |
| 2 | Ebeveyn banyosu | 2.8*2.0 | 5.6 | 8.0,0.0 - 10.8,2.0 | 1 (kapı y=1.0, buraya açılır) |
| 3 | Giyinme | 2.8*1.4 | 3.9 | 8.0,2.0 - 10.8,3.4 | 1 (kapı y=2.7, buraya açılır) |
| 4 | Üst hol | 2.4*4.2 + 2.2*1.0 | 12.3 | 3.2,3.4 - 5.6,7.6 ; 5.6,3.4 - 7.8,4.4 | 5 (açık); 1 (kapı x=3.7); 6 (kapı y=3.9); 7 (kapı y=6.3); 8 (kapı y=3.9) |
| 5 | Merdiven boşluğu (korkuluklu) | 2.2*3.2 | 7.0 | 5.6,4.4 - 7.8,7.6 | 4 (açık) |
| 6 | Banyo | 3.2*2.4 | 7.7 | 0.0,3.4 - 3.2,5.8 | 4 (kapı y=3.9, buraya açılır) |
| 7 | Depo | 3.2*1.8 | 5.8 | 0.0,5.8 - 3.2,7.6 | 4 (kapı y=6.3, buraya açılır) |
| 8 | Oda | 3.0*4.2 | 12.6 | 7.8,3.4 - 10.8,7.6 | 4 (kapı y=3.9, buraya açılır) |
| 9 | Teras | 3.2*3.4 | 10.9 | 0.0,0.0 - 3.2,3.4 | 1 (kapı y=1.7, buraya açılır) |

Pencereler (oda:duvar merkez genişlik): 1:K x=5.6 g=2.0 · 8:G x=9.3 g=1.4 · 2:K x=9.4 g=0.8 (küçük, yüksek) · 6:B y=4.6 g=0.6 (küçük, yüksek).

Eşya (kod@sırt duvarı+kaçıklık; serbest olanlarda @(x,y) oda köşesinden ve yüzün baktığı yön):

- **1** Ebeveyn yatak odası: YC@G+2.05, KM@G+1.6, KM@G+3.75, SF@B+0.1
- **2** Ebeveyn banyosu: DS@K+1.9, KZ@K+0.9, LV@K+0.3
- **3** Giyinme: GD2@K+1.3
- **6** Banyo: KV@B+0.0, KZ@K+1.9, LV@K+1.3, CAM@G+2.6
- **7** Depo: KL@K+0.0, KL@K+0.8
- **8** Oda: YT@B+0.95, KM@B+1.95, GD2@B+2.7, CM@G+1.8, KT@K+2.2
- **9** Teras: BT@B+0.0

### P19. Teras katı (geri çekilmiş en üst kat), 2+1

Küçük daire, büyük L teras (K ve B). Bina cephesinden içeri çekilmiş. Dış ölçü 10.2 x 8.2 m (kapalı alan 75 m²). Penceresi olan (dış) duvarlar: K, B. Giriş kapısı: G duvarında, 4 odasına açılır, merkez x = 6.05 m.

```text
:~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~:
:                                                              :
:                                                              :
:                              7                               :
:                                                              :
:                                                              :
:~~~~~~~~~~~+--###########------========-----+-----#######-----+
:*          |*              FFF===EEE===OOO==|WW               |
:           #                                |WW             nn|
:           #                                |WW    YYYYYYYYYYY|
:           #                                |WW    YYYYYYYYYYY|
:           #                                |     2YYYYYYYYYYY|
:           #            SSSSS1              |      YYYYYYYYYYY|
:           |T           SSSSS               |      YYYYYYYYYYY|
:           |T      hhh  SSSSS     mmmmmmm   |               nn|
:           |T      hhh  SSSSS     mmmmmmm   .     sssss       |
:     8     |T  aaaa     SSSSS     mmmmmmm   +------------+----+
:           |   aaaa     SSSSS     mmmmmmm   |VVVVVVV   ZZ|
:           +---------------+                +            |
:           |YYYYYYYYY      |                |     5      |
:           |YYYYYYYYY      |       4        |          LL|
:           In              .                .      CCC   |
:           I       3       |                |      CCC   |
:           I               +....-----+y     +------------+
:           |               |         |y     |
:           |WW       cccccc|    6    |      |
:           |WW       cccccc|         |      |
:~~~~~~~~~~~+---------------+---------+-->>>>+
```

| No | Oda | Ölçü (x * y, m) | m² | Köşeler (x0,y0 - x1,y1) | Açıldığı yer |
| --- | --- | --- | --- | --- | --- |
| 1 | Salon + açık mutfak | 6.6*4.8 | 31.7 | 0.0,0.0 - 6.6,4.8 | 4 (açık); 2 (kapı y=3.5) |
| 2 | Yatak odası | 3.6*4.0 | 14.4 | 6.6,0.0 - 10.2,4.0 | 1 (kapı y=3.5, buraya açılır) |
| 3 | Oda | 3.2*3.4 | 10.9 | 0.0,4.8 - 3.2,8.2 | 4 (kapı y=5.7, buraya açılır) |
| 4 | Antre-hol | 3.4*1.8 + 1.4*1.6 | 8.4 | 3.2,4.8 - 6.6,6.6 ; 5.2,6.6 - 6.6,8.2 | 1 (açık); 3 (kapı y=5.7); 5 (kapı y=5.7); 6 (kapı x=3.7); dış (giriş x=6.05) |
| 5 | Banyo | 2.6*2.6 | 6.8 | 6.6,4.0 - 9.2,6.6 | 4 (kapı y=5.7, buraya açılır) |
| 6 | Kiler | 2.0*1.6 | 3.2 | 3.2,6.6 - 5.2,8.2 | 4 (kapı x=3.7, buraya açılır) |
| 7 | Kuzey teras | 12.6*2.6 | 32.8 | -2.4,-2.6 - 10.2,0.0 | - |
| 8 | Batı teras | 2.4*8.2 | 19.7 | -2.4,0.0 - 0.0,8.2 | - |

Pencereler (oda:duvar merkez genişlik): 1:K x=1.6 g=2.4 (balkon kapısı) · 1:K x=4.8 g=1.8 · 1:B y=1.6 g=2.0 (balkon kapısı) · 2:K x=8.4 g=1.8 (balkon kapısı) · 3:B y=6.5 g=1.4.

Eşya (kod@sırt duvarı+kaçıklık; serbest olanlarda @(x,y) oda köşesinden ve yüzün baktığı yön):

- **1** Salon + açık mutfak: BZ@K+3.2, TZ@K+3.8, EV@K+4.4, TZ@K+5.0, OC@K+5.6, TZk@K+6.2, TV@B+2.6, K3@(2.6,2.25) yüz B, SH@(1.65,2.85) yüz B, YM4@(4.7,3.1) 1.2x1.6, K1@G+0.7, BT@B+0.0
- **2** Yatak odası: YC@D+1.1, KM@D+0.65, KM@D+2.8, GD3@B+0.0, SF@G+1.3
- **3** Oda: YT@B+0.0, KM@B+1.0, GD1@B+2.5, CM@G+2.0, KT@K+2.4
- **4** Antre-hol: AY@B+1.8
- **5** Banyo: KV@K+0.0, KZ@K+2.2, LV@D+1.3, CAM@G+1.5
- **6** Kiler: KL@K+0.95
- **7** Kuzey teras: BT@B+0.0
- **8** Batı teras: BT@B+0.0

### P20. Kapıcı dairesi (zemin kat)

Yönetmelik: brüt en az 50 m², 2 yatak odası (her biri en az 9 m²), oturma en az 12 m². Dış ölçü 10.0 x 6.8 m (kapalı alan 68 m²). Penceresi olan (dış) duvarlar: K, B. Giriş kapısı: G duvarında, 5 odasına açılır, merkez x = 3.7 m.

```text
+------=======------+----=====-----+-----====-----+
|mmmmmmm            |n             |YYYYYYYYY     |
|                   |YYYYYYYYY     |n             |
I SSSSS  hhh      TT|YYYYYYYYY     |n             |
I SSSSS 1hhh      TT|YYYYYYYYY2    |WW    3       |
I SSSSS  hhh      TT|YYYYYYYYY     |WW            |
| SSSSS             |n           ss|WW            |
|                   |n           ss|              |
|*                  |            ss|    cccccc    |
+-------------+-...-+-----....-----+....+---------+
|FF           |                         |       ZZ|
|==           |                         .         |
IEE           |        +------....------+VVV      |
IEE    4      .   5    |RRR       RRRR  |VVV 6    |
I==           |v       |       7        |VVV      |
|OO           |v       |                |VVV      |
|OO           |v       |                |      CCC|
+-------------+-->>>>--+----------------+---------+
```

| No | Oda | Ölçü (x * y, m) | m² | Köşeler (x0,y0 - x1,y1) | Açıldığı yer |
| --- | --- | --- | --- | --- | --- |
| 1 | Oturma odası | 4.0*3.8 | 15.2 | 0.0,0.0 - 4.0,3.8 | 5 (kapı x=3.4, buraya açılır) |
| 2 | Yatak odası 1 | 3.0*3.6 | 10.8 | 4.0,0.0 - 7.0,3.6 | 5 (kapı x=5.5, buraya açılır) |
| 3 | Yatak odası 2 | 3.0*3.6 | 10.8 | 7.0,0.0 - 10.0,3.6 | 5 (kapı x=7.5, buraya açılır) |
| 4 | Mutfak | 2.8*3.0 | 8.4 | 0.0,3.8 - 2.8,6.8 | 5 (kapı y=5.3, buraya açılır) |
| 5 | Hol | 1.8*3.0 + 3.4*1.4 + 0.6*0.2 | 10.3 | 2.8,3.8 - 4.6,6.8 ; 4.6,3.6 - 8.0,5.0 ; 4.0,3.6 - 4.6,3.8 | 1 (kapı x=3.4); 2 (kapı x=5.5); 3 (kapı x=7.5); 4 (kapı y=5.3); 6 (kapı y=4.3); 7 (kapı x=6.3); dış (giriş x=3.7) |
| 6 | Banyo | 2.0*3.2 | 6.4 | 8.0,3.6 - 10.0,6.8 | 5 (kapı y=4.3, buraya açılır) |
| 7 | Depo | 3.4*1.8 | 6.1 | 4.6,5.0 - 8.0,6.8 | 5 (kapı x=6.3, buraya açılır) |

Pencereler (oda:duvar merkez genişlik): 1:K x=2.0 g=1.6 · 1:B y=1.9 g=1.2 · 2:K x=5.5 g=1.2 · 3:K x=8.5 g=1.2 · 4:B y=5.4 g=1.0.

Eşya (kod@sırt duvarı+kaçıklık; serbest olanlarda @(x,y) oda köşesinden ve yüzün baktığı yön):

- **1** Oturma odası: TV@D+1.1, K2@(0.5,1.05) yüz D, SH@(1.8,1.35) yüz D, YM2@(0.1,0.1) 1.4x0.8, KT@K+3.2, BT@B+3.4
- **2** Yatak odası 1: YC@B+0.9, KM@B+0.45, KM@B+2.6, GD1@K+2.1, SF@D+2.6
- **3** Yatak odası 2: YT@B+0.0, KM@B+1.0, GD1@B+1.8, CM@G+0.95, KT@K+2.2
- **4** Mutfak: BZ@B+0.0, TZ@B+0.6, EV@B+1.2, TZ@B+1.8, OC@B+2.4
- **5** Hol: VS@B+2.15, AY@G+1.8
- **6** Banyo: KV@B+1.15, KZ@K+1.6, LV@K+0.9, CAM@G+1.4
- **7** Depo: KL@K+0.0, KL@K+2.15

## 6. Apartman çekirdeği

### 6.1 Merdiven ölçüleri

| Konu | Değer |
| --- | --- |
| Ortak merdiven kolu ve sahanlık genişliği (TR md. 31) | en az 1,20 m |
| Daire içi merdiven | en az 1,00 m |
| Basamak yüksekliği (rıht) a | asansörsüz en çok 0,16; asansörlü en çok 0,18 |
| Basamak genişliği b | en az 0,27 |
| Formül | 2a + b = 0,60 - 0,64 |
| Döner basamak | dar uçta en az 0,10, yürüme çizgisinde 0,27 |
| Bir koldaki basamak (ders notu) | en çok 12 basamak ya da 2 m yükseliş; dönel merdivende 16 |
| Baş yüksekliği | en az 2,00 m |
| Korkuluk | ortak alanda 1,10 m (TR); tutamak 0,90-1,00 m |
| Merdiven altı | 1,80 m'den alçak kısım kapatılır (dolap) |

3,00 m kat yüksekliği için hazır takımlar:

- Asansörlü bina: 18 rıht x 0,167, basamak 0,28 (2a+b = 0,614). İki kol, her kol 9 rıht = 8 basamak yüzeyi.
- Asansörsüz bina: 19 rıht x 0,158, basamak 0,29 (0,606). Kollar 10 + 9 rıht.
- Sık ama sınırda: 17 rıht x 0,176, basamak 0,27 (0,622).

Avrupa karşılaştırması: İngiltere konut içinde rıht en çok 0,22, basamak en az 0,22; ortak merdivende rıht en çok 0,17, basamak en az 0,25.

### 6.2 Merdiven tipleri

**U (iki kollu, "dog-leg")**: apartman için varsayılan. Kova 2,50 x 4,64 m (iki kol 1,20 + ortada 0,10 boşluk; kat sahanlığı 1,20 + 8 x 0,28 = 2,24 + ara sahanlık 1,20).

```text
        0          1.20 1.30        2.50
  0.00  +------------=====-------------+   dış duvar, merdiven penceresi
        |        ARA SAHANLIK          |   (+1,50 kotu)
  1.20  +-------------+--+-------------+
        | ----------- |  | ----------- |
        | ----------- |  | ----------- |   8 basamak x 0,28
        | İNEN KOL    |  |  ÇIKAN KOL  |
        | ----------- |  | ----------- |
  3.44  +-------------+--+-------------+
        |        KAT SAHANLIĞI         |   (0,00 kotu)
  4.64  +------------------------------+
```

**L (çeyrek dönüşlü)**: köşeye dayanır; kova yaklaşık 3,44 x 3,44 m (kol 1,20 + 8 basamak 2,24).

```text
  +----------------+-------------------+
  |   SAHANLIK     | |  |  |  |  |  |  |  2. kol (1,20 geniş, doğuya yükselir)
  |   1,20 x 1,20  | |  |  |  |  |  |  |
  +----------------+-------------------+
  | -------------- |
  | -------------- |   1. kol (kuzeye yükselir)
  | -------------- |
  | -------------- |
  +----------------+
```

**Düz kol**: dar ve uzun yer; 3,00 m için ortada 1,20 m ara sahanlık şarttır: 1,20 + 8 x 0,28 + 1,20 + 8 x 0,28 + 1,20 = yaklaşık 8,1 m uzunluk. Apartmanda önerilmez; daire içinde (dubleks) 1,00 m genişlikte kullanılabilir.

**Döner (spiral)**: çap en az 1,50 m (net geçiş en az 0,66). Yalnız dubleks/teras daire içinde; ortak apartman merdiveni olarak kullanılmaz.

**Dubleks iç merdiveni (P17/P18)**: kova 2,20 x 3,20; iki kol 1,00 + 0,20 boşluk; 18 rıht x 0,167, her kolda 8 basamak x 0,27 = 2,16 + dönüş sahanlığı 1,00.

### 6.3 Merdiven nişi: oyunda merdiven nereye çizilir

Merdiven odanın döşemesine konmaz; **uzak (K) duvarda bir açıklık** olur ve merdiven duvar çizgisinin arkasında (y < 0) yaşar. Böylece hiçbir eşyayla çakışamaz.

```text
             |<-------- 2,50 -------->|
             +-----------=====--------+  y = -3,4  (nişin dibi, pencere)
             |     ara sahanlık       |
             |-----------+-+----------|
             |  çıkan    | |  merdiven|
             |  basamak  | |  altı    |
             |  (8 adet) | |  dolabı  |
  K duvarı --+---#   açıklık 2,50   #-+--------  y = 0
             |<----- 1,20 boş döşeme ----->|     y = 1,2
```

- Açıklık 2,50 m geniş, 2,40 m yüksek; iki yanında 10-15 cm söve (taş ya da koyu ahşap).
- Sol yarı: yukarı çıkan kol. Her basamak bir öncekinden 0,17 yukarıda ve 0,28 geride; basamak üstü açık, rıht koyu; kenarda 3 cm burun çizgisi çizmeyin (TR'de basamak burnu yasak), yalnız ton farkı verin.
- Sağ yarı: zemin katta merdiven altı dolabı ya da bodruma inen 2-3 görünen basamak; ara katlarda aşağı inen kol (basamaklar aşağı ve geriye).
- Ortada korkuluk: dikmeler 0,25 aralıkla, küpeşte 0,95 m.
- Açıklığın önünde en az 1,20 m derinlikte hiçbir eşya, halı, paspas yok. Döşeme nişte taş karoya döner (eşik çizgisi).
- Çıkan kişi nişe yürür, yüksekliği basamakla artar (istasyon merdivenindeki `RoomPerson.Lift` yöntemi), söve arkasında kaybolur.
- Merdiven kovasının penceresi binanın dışında her kat arasında (yarım kat kaydırılmış) görünür: dış cephe çizen ajan için önemli bir ayrım ögesi.

### 6.4 Asansör

- 3 katlı binada yeri ayrılır, 4 ve üstü katta zorunlu; 10 kat ve üstünde ya da zemin üstünde 20'den fazla dairede iki asansör (biri sedye taşıyan, kabin en az 2,52 m²).
- Kabin: dar kenar en az 1,20, alan en az 1,80 m² (örnek 1,20 x 1,50); kapı en az 0,90 net.
- Kuyu: yaklaşık 1,80 x 2,00 m; altta çukur yaklaşık 1,0 m, üstte boşluk yaklaşık 3,4 m (çatıda makine çıkıntısı olarak görülebilir).
- Kapı önü: sürgülü kapıda en az 1,20, çarpma kapıda 1,50 m derinlik.
- Çağrı düğmesi kapının sağında, 0,85-1,05 m yüksekte, köşeden en az 0,50 m uzakta; üstünde kat göstergesi.
- Asansör kapısı inen merdiven kolunun ağzına bakmaz: ya kol ağzından en az 3,00 m uzakta ya da merdiven boşluğunun ekseni karşısında. Bu yüzden şemalarda asansör çıkan kolun yanındadır.

### 6.5 Kat sahanlığı düzenleri

Genel kurallar: her daire kapısının önünde yaklaşık 1,50 x 1,50 m boş yer; iki kapının kanadı birbirine ve asansör önüne çarpmaz; sahanlık net derinliği 2,00 m; bir merdiven genellikle en çok 3-4 daireye hizmet eder.

**Kat başı 2 daire, yan girişli** (D girişli sol daire + B girişli sağ daire; P01, P09, P10, P16 solda, P11, P15 sağda doğrudan oturur):

```text
              |<--- 2,50 --->|<-- 1,80 -->|
  +-----------+----=====-----+------------+-----------+
  |           | ara sahanlık |            |           |
  |           |------+-+-----|  asansör   |           |
  |  DAİRE 1  | iner | |çıkar|  kuyusu    |  DAİRE 2  |
  |           |      | |     +---[0,90]---+           |
  |           |      kat sahanlığı (2,00 derin)       |
  |          >|                                       |<
  +-----------+---------------------------------------+-----------+
```

**Kat başı 2 daire, arka çekirdek** (G girişli planlar; iki daire de ön cepheye bakar):

```text
  +-------------------------+-------------------------+   ön cephe (pencereler K)
  |         DAİRE 1         |         DAİRE 2         |
  |               giriş  v  |  v  giriş               |
  +---------------+---------+---------+---------------+
                  |    kat sahanlığı  |
                  +----------+--------+
                  | merdiven | asansör|
                  +---=====--+--------+                   arka cephe
```

**Kat başı 3 daire**:

```text
  +----------------+----------------+----------------+   ön cephe
  |                |     DAİRE 2    |                |
  |    DAİRE 1     |  (G girişli)   |    DAİRE 3     |
  |   (köşe)       +-------v--------+    (köşe)      |
  |               >|  kat sahanlığı |<               |
  |                +----------+-----+                |
  |                | merdiven |asan.|                |
  +----------------+---=====--+-----+----------------+   arka cephe
```

**Kat başı 4 daire** (ortada boydan boya çekirdek şeridi; derinlik: merdiven 4,64 + sahanlık 2,0 + asansör 2,0 = yaklaşık 8,6 m):

```text
  +-----------------+---=====---+-----------------+
  |    DAİRE 1      | merdiven  |    DAİRE 2      |
  |  (ışık K + B)  >| 2,50      |<  (ışık K + D)  |
  +-----------------+ kat holü  +-----------------+
  |    DAİRE 3     >| 2,00      |<  DAİRE 4       |
  |  (ışık G + B)   | asansör   |   (ışık G + D)  |
  +-----------------+-----------+-----------------+
```

Arka dairelerde (3 ve 4) planın K/G'si ters çevrilir; eşya yeniden yerleştirilir.

**İç koridorlu ve galerili tipler** (kat başı 5+): iç koridor en az 1,50 m, iki yanında daireler, merdiven koridor ucunda; galeri tipinde koridor dış cephede açık balkon gibidir ve dairelerin mutfak/banyo pencereleri galeriye bakar. Dışarıdan bakınca bu, diğer bloklardan hemen ayrılan bir cephe verir.

### 6.6 Kat yığma kuralı (her kata daire)

- Bir blok = zemin kat + N normal kat + isteğe bağlı çatı katı. Her normal katta n daire (2, 3 ya da 4); daire numarası = kat * n + sıra. `design * 100 + unit` anahtarı 100 daireye kadar yeter.
- Her katın kendi sahanlık odası vardır: merdiven nişi (iner + çıkar), asansör kapısı, n daire kapısı (numaralı). Kat düğmeleri hastane/AVM gibi: Z, 1, 2, ... Böylece girilebilir daire sayısı = kat sayısı x n.
- Aynı hizadaki daireler aynı planı kullanır (gerçekte böyledir), farklı katta eşya ve renk tohumdan değişir. Zemin katta bir daire yerine giriş holü ve kapıcı dairesi (P20) bulunur; en üst katta P17+P18 dubleks ya da P19 teras katı.
- Çeşitlilik için örnek bloklar (kat başına): (a) P03 + P04; (b) P06 + P08 aynalanmış; (c) P05 + P01 + P05 aynalanmış; (d) 2 x P05 + 2 x P05 (K/G ve x aynalı); (e) tek büyük daire P15 ya da P16; (f) P13 + P14.
- Kapıcı dairesi yönetmeliğe göre 60'tan fazla bağımsız bölümde zorunlu: brüt en az 50 m², 2 yatak odası, oturma en az 12 m².

### 6.7 Giriş holü

Öneri ölçü 7,0 x 4,5 m. Uzak duvarlara (K, B) görünmesi gereken her şey; yakın duvara bina kapısı.

```text
        0          1,5            4,0   4,3  5,2           7,0
  0,0   +------------[ merdiven nişi ]----[asansör]---------+   K
        | posta   |   2,50 açıklık          0,90   düğme    |
        | kutuları|                                  saksı  |
        | (B duv.)|        1,20 boş                         |
        |         |                          kapıcı masası  |
        | sayaç   |                          1,4 x 0,7      |
        | dolabı  |                          yüzü kapıya    |
  4,5   +-----------------[ bina kapısı 1,50 ]--------------+   G
                     ^ paspas 1,5 x 0,9       zil paneli dışta
        B                                                     D
```

| Öge | Yer | Ölçü ve yükseklik | Görünüş |
| --- | --- | --- | --- |
| Posta kutuları | B duvarı, kapıya yakın, merdivene giden yolda | daire sayısı kadar göz; göz 0,30 x 0,12; ağızlar 0,70-1,70 m arasında | çelik gri ya da pirinç; her gözde numara, ağız çizgisi, küçük kilit |
| Sayaç dolabı | B duvarı, posta kutularının ötesinde; ayrıca her katta sahanlıkta ince dolap olabilir | 0,9-1,2 geniş x 2,0 yüksek, duvara gömme; önü 0,9 boş | iki kapaklı gri metal, havalandırma çizgileri, uyarı üçgeni (yazısız) |
| İnterkom / zil | bina kapısının dışında, kolun tarafında; içeride kapı otomatiği düğmesi | panel 0,3 x 0,4; düğmeler 1,0-1,4 m | metal plaka, küçük ızgara, daire başına düğme, gece ışıklı |
| Kapıcı / danışma masası | kapıyı, merdiven nişini ve asansörü aynı anda gören köşe | 1,4 x 0,7 x 1,1 (ön siper); arkasında 0,8 sandalye payı | ahşap, anahtar dolabı, defter, küçük ekran; yanında kargo rafı |
| Pano | asansör ya da posta kutusu yanında | 0,8 x 0,6, orta 1,5 m | mantar pano, kâğıt dikdörtgenleri (yazısız) |
| Yangın tüpü | asansör yanı | 0,2 x 0,6 | kırmızı silindir |
| Paspas | yalnız bina kapısının iç tarafı | 1,5 x 0,9 | koyu; merdiven nişine uzanmaz |

Sayaç dolabının yeri için bağlayıcı bir yerleşim kaynağı bulunamadı; yukarıdaki yer tasarım önerisidir (sayaçlar kazan dairesinde olmaz, ana pano kolay erişilir olur).

## 7. Oda oda yerleşim kuralları

### 7.1 Yatak odası

- Yatak: başlık dolu duvara (tercih sırası B, K, D, G: uzak duvarda yatanın başı görünür), ayak ucu odaya. Başlık yakın duvara (D, G) düşerse 0,6 m'den yüksek çizilmez, yoksa yastığı ve başı örter. Pencere altına başlık konmaz (başlık 0,9-1,0 m, denizlik 0,9). Kapı açılma bölgesine girmez.
- **Planlarda başlık çoğunlukla D duvarındadır.** Nedeni geometri: odaların çoğunda K duvarı pencereli, gardırop ise (yüksek eşya yalnız uzak duvarda, R15) tek dolu uzak duvar olan B'yi alıyor. Bu yüzden R33'teki alçak başlık gerekir. Başka bir yol seçilirse (yakın duvarda yarı saydam ya da arkadan alçaltılmış gardırop) R15 gevşetilip yatak B'ye alınabilir.
- Çift yatakta iki yan 0,55 m (engelsiz tasarımda 0,90-1,20); tek yatak bir yanıyla duvara dayanabilir. Ayak ucunda tercihen 0,45+.
- Komodin başlığın yanında, aynı duvarda.
- Gardırop yalnız dolu K ya da B duvarında, kapakları odaya; önünde 0,70 m. Pencere, kapı, radyatör önüne gelmez.
- Çalışma masası pencereye dik (ışık yandan); sandalye masanın önünde, sırtı odaya.

### 7.2 Salon

- Önce TV duvarı seçilir (tercihen pencereye dik bir duvar: ekranda yansıma olmaz). TV ünitesinin ekranı kanepeye bakar.
- Kanepe TV'nin tam karşısında, ön yüzü TV'ye: arası 1,6-3,0 m (tercih 2,2; ekran köşegeninin 1,5-2,5 katı). Eksen kayması en çok 0,6 m.
- Sehpa kanepenin 0,35-0,45 m önünde. Tekli koltuk sehpaya dönük, asla duvara dönük değil.
- Ana geçiş 0,70-0,90 m; balkon kapısına giden yol açık.
- Yemek masası mutfağa yakın uçta; çevresinde 0,90 m (arkasından geçiliyorsa 1,2), duvar tarafında sandalye çekme payı 0,45-0,60.
- Kitaplık dolu K/B duvarında; saksı pencere yanı köşede (pencerenin önünde değil, yanında).
- Radyatör pencere altındadır: önüne büyük eşya yaslanmaz, en az 0,10-0,15 m boşluk.

### 7.3 Mutfak

- Sıra: buzdolabı - hazırlık tezgâhı - evye - tezgâh - ocak - tezgâh. Düz, L, U ya da paralel.
- Üçgen (buzdolabı, evye, ocak merkezleri): her kenar 1,2-2,7 m, toplam en çok 7,9 m.
- Evye yanında bir tarafta 0,60, öbür tarafta 0,45 m tezgâh; hazırlık tezgâhı en az 0,90 x 0,60; ocak ve buzdolabı yanında en az 0,38 m.
- Ocak pencere önüne, kapı dibine ve duvar köşesine yapışık konmaz; evye pencere altına tercih edilir.
- Önünde 1,07 m (tek kişi) / 1,22 m (iki kişi); yerleşim denetleyicisi alt sınır olarak 0,90 kullandı. Geçiş en az 0,91. U düzeninde kollar arası en az 1,52 m.
- Üst dolaplar tezgâhtan 0,55-0,60 yukarıda; pencere olan kesimde üst dolap yok.

### 7.4 Banyo ve tuvalet

- Kapıdan içeri sıra (tercih): lavabo (en yakın, görünür), klozet, en uzakta küvet/duş. Klozet kapının tam karşısında olmasın.
- Her armatürün önünde en az 0,53 m (tercih 0,76). Klozet ekseni yan duvara 0,38 (tercih 0,46), lavabo ekseni 0,30 (0,46).
- Duş en az 0,81 x 0,81 (tercih 0,91 x 1,07); küvet 1,70 x 0,70-0,75 kısa duvarlar arasına.
- Ayna lavabonun üstünde, aynı eksende. Çamaşır makinesi lavabo yanında ya da ayrı çamaşır odasında; küvetin/duşun içine değil.
- Küçük yüksek pencere (denizlik 1,5) armatürlerin üstünde kalabilir.
- Lavabo yakın duvardaysa (D, G) ayna kesik duvar hizasında alçaltılır ya da çizilmez.

### 7.5 Antre, hol, kiler, balkon

- Vestiyer ve ayakkabılık giriş kapısının yanında, kanadın açılmadığı tarafta; antre net genişliği 1,20'nin altına düşmez (0,40 derin dolap için antre en az 1,60).
- Koridora eşya konmaz (en fazla duvar rafı, ayna).
- Kiler: raflar yan duvarlarda, ortada 0,60 geçiş.
- Balkon: saksı, küçük masa, 2 sandalye, çamaşır askısı; kapının açıldığı yerde değil.

### 7.6 Pencere önüne ne konur, ne konmaz

| Konur | Konmaz |
| --- | --- |
| denizlikten alçak sehpa, puf, alçak bank, yatağın ayak ucu, sırtı denizlikten alçak koltuk (radyatörden 0,15 uzak), pencere altı çalışma masası (0,75 < 0,90), evye ve tezgâh (mutfakta denizlik 1,05 ise) | gardırop, buzdolabı, kitaplık, yüksek raf, yatak başlığı, duş kabini, vestiyer, ocak; balkon kapısının önüne hiçbir şey |

## 8. Programla denetlenebilir kurallar

"D" = 20 planın üretiminde denetlendi (sert kural). "T" = tercih (puanlama ya da uyarı). "M" = motor tarafında yeni denetim.

| No | Tür | Kural |
| --- | --- | --- |
| R01 | D | Odalar üst üste binmez. |
| R02 | D | Oda net ölçüleri bölüm 3.1'in altında olmaz; holün ana dikdörtgeninde net genişlik >= 1,20. |
| R03 | D | Her iç mekâna girişten (dubleks üst katta merdivenden) kapı ya da açıklıkla ulaşılır. |
| R04 | D | Salon, yatak odası, mutfak, niş penceresizse, pencereli bir mekâna duvarsız açık olmalıdır. |
| R05 | D | Pencere yalnız dış duvarda (arkasında kapalı oda olmayan) ve duvar parçasının içinde. |
| R06 | D | Kapı için ortak duvar >= 1,00 m; giriş kapısı için >= 1,10 m dış duvar. |
| R10 | D | Eşya odanın içindedir; iki eşyanın ayak izi çakışmaz. |
| R11 | D | Sırtı duvarda olan eşyanın ön yüzü karşı yöne bakar (sırt K -> yüz G, sırt B -> yüz D, ...). |
| R12 | D | Ön boşluk dikdörtgeni (bölüm 4) oda içinde (açık komşu dahil) ve boştur. |
| R13 | D | Kapı bölgesi boştur: açıldığı tarafta 0,90, öbür tarafta 0,60 m derinlik, kapı genişliğince. |
| R14 | D | Yürüme denetimi: 0,1 m ızgarada, duvardan 0,22 ve eşyadan 0,18 m uzaklıkla, her kapı bölgesi ve her ön boşluk tek bir bağlı alandadır. |
| R15 | D | Yüksekliği 1,20 m'den fazla eşya yakın duvara (G, D) sırtını veremez; lavabo aynası ve cam duş kabini ayrıktır. |
| R20 | D | Yüksekliği denizlikten fazla eşya, pencere genişliğince 0,30 m'lik şeride giremez (denizlik: oda 0,90; mutfak 1,05; küçük 1,50). |
| R21 | D | Balkon kapısı önünde 0,60 m derinliğinde hiçbir eşya olamaz. |
| R22 | D | Gardırop yalnız K ya da B duvarında durur. |
| R23 | M | Radyatör çizilirse pencere altındadır ve önündeki 0,10 m boştur. |
| R30 | D | Çift yatağın iki yanında, tek yatağın en az bir yanında 0,55 m boşluk vardır (başlıktan 0,5 m sonrası). |
| R31 | M | Yatma yönü = yatağın yüzü (başlıktan ayak ucuna); baş yastığın üstündedir. |
| R32 | T | Başlık duvarında kapı yoktur; ayak ucunda >= 0,45 m. |
| R33 | T | Başlık uzak duvardadır (B, K); yakın duvardaysa başlık <= 0,6 m çizilir. |
| R40 | D | Kanepe TV'ye bakar; arası 1,6-3,0 m; eksen kayması <= 0,6 m. |
| R41 | T | Sehpa kanepeden 0,35-0,45 m; TV duvarı penceresiz ya da pencereye dik. |
| R42 | M | Oturma noktasının yönü eşyanın yüzüdür; oturma yüzeyi yüksekliği pozun kalça yüksekliğine eşittir (fark <= 1 birim). |
| R43 | T | Masa çevresinde sandalye çekme payı >= 0,45; arkasından geçiliyorsa >= 0,90. |
| R50 | D | Mutfak sırası buzdolabı, tezgâh, evye, tezgâh, ocak(, tezgâh); düz ya da L; her birimin önünde 0,90 (L köşesindeki bir dolap hariç). |
| R51 | M | Üçgen kenarları 1,2-2,7 m, toplam <= 7,9 m. L biçimli P04, P07, P09, P12, P14 mutfaklarında buzdolabı-evye kenarı 0,87 m çıktı; motor denetimi eklenirse bu dizilerde evye bir dolap ileri alınmalı. |
| R52 | T | Ocak köşeden >= 0,40 ve pencere/kapı önünde değil; evye tercihen pencere altında. |
| R60 | D | Klozet, lavabo, küvet/duş, çamaşır makinesinin önü bölüm 4'teki kadar boştur. |
| R61 | T | Kapıdan uzaklık sırası: lavabo < klozet < küvet/duş. |
| R62 | M | Küvet, lavabo ve evyede su yalnız o noktayı kullanan biri varken çizilir. |
| R70 | M | Merdiven oda döşemesinde ayak izi kaplamaz; açıklığın önünde 1,20 m boştur. |
| R71 | M | Her normal katta her dairenin sahanlıkta bir kapısı vardır ve açılır. |
| R72 | M | 2a + b 0,60-0,64; rıht <= 0,18; basamak >= 0,27. |
| R73 | M | Asansör kapısı önünde >= 1,20 m; hiçbir daire kapısı kanadı bu alanı süpürmez. |
| R80 | M | Halı kapı bölgesine, merdiven nişine, banyoya girmez. |
| R81 | M | Dış cephedeki pencereler planın pencereleriyle aynı yerdedir (`BuildingPlan` tek kaynak). |

Önerilen yerleştirme sırası (planlar böyle üretildi): kapı bölgeleri -> mutfak dizisi -> banyo armatürleri -> yatak -> gardırop -> TV + kanepe çifti -> yemek takımı -> küçükler. Her adımda R14 yeniden denetlenir; sığmayan küçük eşya atlanır, sığmayan büyük eşya planın hatasıdır.

## 9. Kullanım durumu: oturma, yatma, su, ışık

- **İki parçalı çizim.** Kanepe, koltuk, sandalye, yatak ve küvet arka parça + ön parça olarak çizilir; kişi ikisinin arasına sıralanır. Yüz G/D (önü bize): sırt ve minder arkada, ön kol kişinin önünde. Yüz K/B (arkası bize): minder önce, kişi, sonra sırtlık; kişinin yalnız başı ve omzu sırtlığın üstünden görünür.
- **Oturma.** Kalça minder üstüne gelir, dizler minderin ön kenarında kırılır, ayaklar döşemede. Spot, eşyanın ön yarısında, yönü eşyanın yüzü.
- **Yatma.** Kişi yorganın altındadır: yalnız baş (yastıkta) ve omuz görünür; yorgan kişinin üstünde 2-3 birimlik bir kabarıklık yapar. Çift yatakta iki nokta, her biri kendi yarısında.
- **Su.** Boş küvet ve lavabo: beyaz çanak, bir ton koyu iç yüz, gider noktası. Kullanımda: su yüzeyi, 2-3 köpük, bataryadan damla. Duşta yalnız kullanımda su çizgileri ve camda buğu.
- **Diğer.** TV ekranı yalnız izleyen varken parlar; ocakta alev ve tencere yalnız pişirirken; buzdolabı kapağı yalnız açan varken açık; çamaşır tamburu yalnız çalışırken döner; lambalar gece ve odada biri varken.

## 10. Emin olunmayan noktalar

- Mutfak ölçüleri (NKBA) ikincil kaynaklardan; asıl PDF indirilemedi.
- İmar yönetmeliği, Resmî Gazete'den değil bir yayıncının 1/7/2026 değişikliklerini içeren kopyasından okundu.
- İnterkom yüksekliği için güçlü kaynak yok (0,85-1,05 ile 1,20-1,45 arası farklı bilgiler); sayaç dolabı yeri için kaynak bulunamadı.
- Planlar tasarım şemasıdır, yapı projesi değildir: taşıyıcı sistem, tesisat şaftı ve yangın merdiveni şartları işlenmedi. Şaft isteniyorsa banyo ve mutfakların ortak duvarında 0,4 x 0,4 m ayrılır ve katlar boyunca aynı yerde kalır.
- P09, P11, P15, P18'de bazı küçük mekânlar yönetmelik sınırına yakın; ölçek B seçilirse yeniden denetlenmelidir.
- L biçimli beş mutfakta (P04, P07, P09, P12, P14) üçgenin bir kenarı 1,2 m kuralının altında (0,87 m).
- Yatak başlığının çoğunlukla yakın duvara düşmesi (7.1) bir görsel tasarım kararıdır; oyunda denenmeden hangisinin daha iyi göründüğü bilinmiyor.
- Örnek blok birleşimleri (6.6) ölçü uyumu açısından programla denetlenmedi.

## Kaynaklar

Yönetmelik ve standartlar

- [Planlı Alanlar İmar Yönetmeliği (1/7/2026 değişiklikli kopya)](https://www.alomaliye.com/wp-content/uploads/2017/07/planli-alanlar-01-07-2026.pdf)
- [Emlak Kulisi: imar yönetmeliği merdiven](https://emlakkulisi.com/imar-yonetmeligi-merdiven/208097)
- [OMÜ ders notu: merdiven](https://avys.omu.edu.tr/storage/app/public/mihriban.mikayilova/120617/DERS%20NOTU%20KONU%2011.%20MERD%C4%B0VEN.pdf)
- [GOV.UK: Nationally described space standard](https://www.gov.uk/government/publications/technical-housing-standards-nationally-described-space-standard/technical-housing-standards-nationally-described-space-standard)
- [Designing Buildings: stair design](https://www.designingbuildings.co.uk/wiki/Stair%20design)
- [Gov.scot: stairs and ramps](https://gov.scot/publications/building-standards-2017-domestic/4-safety/43-stairs-and-ramps)
- [RICS: stair construction](https://ww3.rics.org/uk/en/journals/built-environment-journal/getting-stair-construction-right-is-crucial.html)
- [London Plan: housing design standards](https://www.london.gov.uk/programmes-strategies/planning/implementing-london-plan/london-plan-guidance/housing-design-standards-lpg)
- [Kingston: residential design guidelines](https://www.kingston.gov.uk/downloads/file/1553/design-guidelines-april-2021-part18)

Plan tipleri ve apartman erişimi

- [Luxury Estate Turkey: 1+1, 2+1 sistemi](https://luxuryestateturkey.com/en/blog/understanding-plus-1-property-system-turkey)
- [SeLoger: T3 daire](https://edito.seloger.com/conseils-d-experts/reglementations/qu-qu-un-appartement-t3-article-21091.html)
- [Mansion Review: Japon plan tipleri](https://www.mansion-review.jp/knowhow/column/buy_flow/madorizu/)
- [Planète Déco: 27 m² stüdyo](https://planete-deco.fr/2026/06/19/a-27sqm-studio-smartly-designed-with-a-real-bedroom-area/)
- [Architektenkammer Berlin: erişim tipleri](https://www.ak-berlin.de/fileadmin/user_upload/Faltblaetter/Arbeitshilfe_Wohnungsneubau_Erschliessung_2026.pdf)
- [HUD Cityscape: point access blocks](https://www.huduser.gov/PORTAL/periodicals/cityscape/vol26num1/ch25.pdf)
- [Auckland Design Manual: building access](https://www.aucklanddesignmanual.co.nz/sites-and-buildings/apartments/guidance/the-building/Apartment-building-types/building-access-arrangements)
- [Verbraucherzentrale RLP: engelsiz konut](https://www.verbraucherzentrale-rlp.de/sites/default/files/2023-06/lbs_flyer_wohnen_2023_web_2.pdf)
- [IRB: konutta hareket alanları](https://www.irbnet.de/daten/rswb/83079030040.pdf)

Merdiven, asansör, giriş holü

- [InterNACHI / homeinspector: stairs](https://www.homeinspector.org/?p=11342)
- [Sweets: spiral stair verileri](https://sweets.construction.com/swts_content_files/2754/P92436.htm)
- [Meiser: merdiven tekniği](https://meiser.de/en/technique.html)
- [TK Elevator: kuyu ölçüleri](https://digital.brochure.tkelevator.com/tke/brochure/eox1b/shaft-dimensions-8)
- [Deutsche Post: bina posta kutusu](https://www.deutschepost.de/de/h/hausbriefkasten.html)
- [Knobloch: posta kutusu montajı](https://baustoffshop.de/media/pdf/knobloch/Montageanleitung_BKA_Auflage_17.pdf)
- [BAS-IP: interkom montaj yüksekliği](https://bas-ip.com/articles/how-to-find-the-best-intercom-mounting-height/)
- [Habitat Magazine: lobi yerleşimi](https://habitatmag.com/Archive2/408-March-2023/Lobby-Location-Putting-Everything-In-Its-Place)

Mutfak, banyo, salon, yatak odası

- [NKBA planlama kuralları (arama özetinden)](https://kb.nkba.org/uploads/2022/05/Kitchen-Planning-Guidelines.pdf)
- [InspectApedia: kitchen design](https://inspectapedia.com/BestPractices/Kitchen_Design_Principles.php)
- [JLC: kitchens field guide](https://www.jlconline.com/how-to/interiors/kitchens/kitchens-field-guide)
- [JLC: baths field guide](https://www.jlconline.com/how-to/interiors/baths/baths-field-guide)
- [Siemens TR: mutfak planlama](https://www.siemens-home.bsh-group.com/tr/siemens-dunyasi/mutfak-planlama-rehberi)
- [IKEA TR: mutfak düzeni](https://www.ikea.com.tr/iyi-fikirler/en-iyi-is-akisi-icin-mutfak-duzeni-fikirleri)
- [IKEA TR: yatak ölçüleri](https://www.ikea.com.tr/iyi-fikirler/tek-kisilik-yatak-olculeri-nelerdir)
- [Bob Vila: bathroom design](https://www.bobvila.com/articles/15445-the-basics-of-bathroom-design)
- [Bathroom Mountain: bathroom sizes](https://www.bathroommountain.co.uk/inspiration-and-advice/bathroom-size/)
- [Victoria Plum: bath sizes](https://victoriaplum.com/blog/posts/what-is-a-standard-bath-size)
- [Coolblue: washing machine dimensions](https://www.coolblue.nl/en/advice/dimensions-washing-machine.html)
- [Homes & Gardens: kitchen distances](https://www.homesandgardens.com/kitchens/kitchen-space-distance-rules)
- [Homes & Gardens: living room clearances](https://www.homesandgardens.com/interior-design/living-rooms/a-guide-to-living-room-clearances-measurements-and-spacing)
- [Homes & Gardens: bed placement](https://www.homesandgardens.com/uk/interior-design/bedrooms/where-should-a-bed-be-placed-in-a-room)
- [Livingetc: walking space](https://www.livingetc.com/advice/how-much-space-between-furniture-for-walking)
- [Livingetc: radiator](https://www.livingetc.com/advice/should-you-put-furniture-in-front-of-a-radiator)
- [Livingetc: TV and windows](https://www.livingetc.com/us/advice/where-to-put-your-tv-in-a-living-room-with-lots-of-light)
- [Livingetc: bathroom door swing](https://livingetc.com/advice/should-a-bathroom-door-open-in-or-out)
- [Hunker: door swing](https://www.hunker.com/13401814/which-way-should-a-door-swing/)
- [Apartment Therapy: furniture in front of windows](https://www.apartmenttherapy.com/furniture-in-front-of-window-268695)
- [Castlery: TV distance](https://www.castlery.com/uk/blog/distance-from-tv-to-sofa)
- [Philips: TV placement](https://www.philips.co.uk/c-e/tv-buying-guide/room-design/tv-room-design-and-placement)
- [Room & Board: dining space](https://www.roomandboard.com/ideas-advice/design-your-space/dining-kitchen/how-to-measure-your-dining-space)
- [Brick&Bolt: sill heights](https://www.bricknbolt.com/blogs-and-articles/construction-guide/sill-level-heights)

Oyun, yerleştirme algoritmaları, izometrik çizim

- [Mod The Sims: SLOT kaydı](https://db.modthesims.info/wiki.php?title=SLOT)
- [GameDev.net: kesit görünümde merdiven açıklığı tartışması](https://gamedev.net/forums/topic/542174/)
- [Godot Q&A: izometrik katman sırası](https://godotengine.org/qa/140461/implement-correct-layer-drawing-sprites-isometric-based-game)
- [arXiv 1711.10939: iç mekân yerleşimi](https://arxiv.org/pdf/1711.10939)
- [arXiv 2406.11824](https://arxiv.org/html/2406.11824v1)
- [arXiv 2509.00543](https://arxiv.org/pdf/2509.00543)
- [SLYNYRD: isometric pixel art](https://www.slynyrd.com/blog/2022/11/28/pixelblog-41-isometric-pixel-art)
- [Pixel Parmesan: isometric fundamentals](https://pixelparmesan.com/fundamentals-of-isometric-pixel-art/)
