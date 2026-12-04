# İç mekânlar: araştırma ve tasarım planı

Kullanıcı isteği (2026-11-27): Cami, alışveriş merkezi, okulun kapalı spor salonu, havalimanı lobisi ve bekleme bloğu, market, kütüphane, polis karakolu ve banka için iç tasarım. İç kısımlar ofisteki gibi düz (üstten) değil, dış haritadaki gibi **izometrik düzlemde** olacak. Önce geniş internet araştırması.

**Durum: onaylandı (2026-11-27). Bütün aşamalar yapıldı (2026-11-28)**; ayrıntılar en altta. Planlardaki görseller yalnız yerleşim taslağıdır, nihai piksel çizimi değildir.

## 1. Ortak yaklaşım

### Araştırmadan çıkanlar

- Bazı izometrik oyun geliştiricileri iç mekânı şehirden ayrı bir sahne olarak açıyor; böylece her binanın içini şehir resminin içinde çizmek gerekmiyor ([Fallen Worlds geliştirici günlüğü](https://precipice-games.itch.io/fallen-worlds/devlog/144628/interior-inception), [Shadows of Doubt geliştirici günlüğü](https://colepowered.com/?p=34059)).
- Görüşü kapatan duvarlar için yaygın çözüm "kesit" görünümüdür: kameraya yakın duvarlar indirilir, uzaktakiler tam boy kalır (The Sims'in duvar kipleri, [oyuncu forumu](https://forums.ea.com/discussions/the-sims-4-feedback-en/add-walls-cutaway-view-by-room/12291321); [yalnız arka duvar çizen düzen](https://gamedev.net/forums/topic/542174/)).
- Piksel izometride 2:1 çizgi temeldir ([Pixel Parmesan](https://pixelparmesan.com/fundamentals-of-isometric-pixel-art/)); şehrimiz zaten 48 x 24 piksel karo kullanıyor.

### Tasarım kararları (öneri)

| Konu | Öneri |
| --- | --- |
| Giriş | Şehirde binanın üstüne gelince balon çıkar, tıklayınca ekran kararıp içeri geçer; üstte **Şehre dön** düğmesi. |
| Görünüm | Şehirle aynı açı ve aynı karo ölçüsü, varsayılan 2x yakınlaştırma; fareyle sürükleme ve tekerlek aynı. Açı sabit. |
| Duvarlar | İki arka duvar tam boy (pencere, tabela, tablo buraya); iki ön duvar bel hizasının altında kesik, giriş boşluğu açık. İç bölmeler yarım boy ya da cam. |
| Boyut | İçerisi dışarıdaki binadan büyük olabilir (oyunlarda olağan). Her mekânın ölçüsü aşağıda. |
| İnsanlar | Şehir insanlarıyla aynı karakterler; her mekânda kendi işlerini yapar. Saat ve hava şehirle aynıdır. |
| Işık | Gündüz pencerelerden renkli ışık lekeleri, gece mevcut ışık motoruyla lambalar. |
| Düzenleme | İlk sürümde iç mekân düzenlenmez (ofisteki gibi dekorasyon sonraki iş). |

### Teknik plan

- `src/City/Interiors/Model/`: yalnız mantık (oda ızgarası, eşyalar, kapılar, yürüme yolları, insanların gün akışı). Mono'da test edilir.
- `src/City/Interiors/Painters/`: eşyalar mevcut `RayScene` ve `Iso` araçlarıyla, yalnız `Pal` renkleriyle kodla çizilir. Görsel dosya eklenmez.
- Sıralama için `DepthSorter` ve `Box3`, ışık için `LightMath`, insanlar için şehir vatandaşı, asset yöneticisinde yeni `interior/...` kategorileri.
- Her mekân için testler: eşyalar çakışmaz, girişten her kullanılan noktaya yol vardır, insanlar duvardan geçmez, uzun süre çalıştırınca takılan olmaz.

## 2. Mekânlar

### 2.1 Cami (16 x 16)

![Cami](08-planlar/01-cami.png)

Araştırma: harim ana ibadet alanıdır; mihrap kıble duvarının ortasında, çini veya mermer, çerçeveli bir niştir; minber basamaklı, kapılı ve üstü köşklü; vaaz kürsüsü merdivenle çıkılan küçük bir sedirdir; müezzin, kadınlar ve (tarihî camilerde) hünkâr mahfilleri yükseltilmiş, kafes ya da şebekeli bölümlerdir; arkada son cemaat yeri bulunur ([caminin bölümleri](https://www.islamveihsan.com/caminin-bolumleri.html), [TDV İslâm Ansiklopedisi: Mihrap](https://islamansiklopedisi.org.tr/mihrap)). Osmanlı camilerinde merkezî kubbeden sarkan avizeler ([Dolmabahçe Camii rehberi](https://www.youraudiotour.com/tours/dolmabahce-mosque-audio-guide/stops/31005)) ve çinili mihrap ([Muradiye Camii](https://smarthistory.org/muradiye-mosque)) öne çıkar. Diyanet kılavuzu cami içine sıra konulmamasını önerir ([haber](https://www.turkiyegazetesi.com.tr/gundem/diyanetten-uyari-cami-iclerine-sira-koymayin-805997)); ölçü veren metne ulaşılamadı.

- **Eşyalar:** çinili mihrap, minber, vaaz kürsüsü, saf çizgili halı, dört paye, halka avize, müezzin ve kadınlar mahfili, Kur'an rafı, rahleler, tesbihlik, ayakkabılıklar, renkli camlı pencereler.
- **İnsanlar:** ayakkabısını çıkarıp rafa koyar; namaz kılar, rahlede okur, sessizce oturur. Namaz vaktinde (çevrimiçi özellik açıksa) saflar dolar, imam mihrapta, cuma günü hatip minberde.
- **Saygı kuralı:** ayet ve kutsal isimler piksel yazıyla çizilmez; madalyon ve yazı kuşakları soyut hat deseni olur. Konuşma balonu, oyun ya da şaka davranışı yoktur.

### 2.2 Alışveriş merkezi (22 x 18, dört kat)

![AVM](08-planlar/02-avm.png)

Araştırma: atrium yön bulmayı kolaylaştırır; büyük mağazalar dolaşımın uçlarına konur; yürüyen merdivenler insanları mağazaların önünden geçirecek biçimde yerleştirilir; yemek alanı üst katta ya da uçta, sinemaya yakın olur ([illustrarch](https://illustrarch.com/articles/architectural-diagrams/112312-bubble-diagram-shopping-mall.html), [Homestyler](https://www.homestyler.com/article/reimagining-retail-spaces), [atrium sunumu](https://www.scribd.com/presentation/496322894/Presentation2)).

- **Zemin:** süs havuzlu atrium, çapraz yürüyen merdivenler, camlı asansör, vitrinli mağazalar, danışma, stantlar, banklar.
- **1. kat:** mağazalar (kitap, oyuncak, kozmetik), atrium boşluğunu çeviren korkuluk; boşluktan alt kat görünür.
- **2. kat:** yemek katı (4 - 5 tezgâh, masalar), çocuk oyun alanı.
- **3. kat:** sinema gişesi ve salon kapıları, mısır tezgâhı, oyun salonu.
- Kat değiştirme: yürüyen merdiven ya da asansöre tıklama (ofis asansörü gibi). Çatıdaki cam ışıklık atriuma gün ışığı verir.
- **İnsanlar:** vitrin bakar, torbayla yürür, yürüyen merdivene biner, bankta oturur, yemek yer.

### 2.3 Okul kapalı spor salonu (20 x 14)

![Spor salonu](08-planlar/03-spor-salonu.png)

Araştırma: okul salonu bir basketbol ve bir voleybol sahası alır; saha ortada boyuna durur, tribün bir ya da iki uzun kenardadır; soyunma odaları sahaya ve dışarıya kolay ulaşmalı; potalar katlanıp depoya alınabilir ([DoDEA okul şartnamesi](https://webarchive.library.unt.edu/web/20121025063632/http:/www.dodea.edu/EdSpec/pdf/Section4/4-3e-C-Gymnasium-ES-MS-HS.pdf), [sportscotland](https://sportscotland.org.uk/facilities/design-guidance/school-sport/design-guidance-for-secondary-school-sports-facilities-sports-hall), [Sport England](https://production.sportengland.org/guidance-and-support/facilities-and-planning/design-and-cost-guidance/sports-halls)). MEB'e ait ölçülü bir salon şartnamesine ulaşılamadı.

- **Eşyalar:** parke, saha çizgileri, iki pota, voleybol filesi, üç sıralı tribün, skorbord, jimnastik merdivenleri, hakem masası, yedek bankları, malzeme deposu, soyunma kapıları, yüksek pencereler, okul flamaları.
- **İnsanlar:** öğrenciler maç yapar (bilardodaki gibi küçük bir top fiziği, skor tabelaya yansır), öğretmen düdük çalar, tribünde izleyenler, ders dışında antrenman.

### 2.4 Havalimanı: ana lobi (32 x 14) ve bekleme bloğu (32 x 11)

![Lobi](08-planlar/04-havalimani-lobi.png)

![Bekleme](08-planlar/05-havalimani-bekleme.png)

Araştırma: yolcu akışı check-in, güvenlik, (dış hatta) pasaport ve kapı sırasıyla ilerler; güvenlik kara ile hava tarafının sınırı ve başlıca darboğazdır; uçuş ekranları sefer, kapı ve durum gösterir; kapı önünde biniş bankosu ve oturma alanı bulunur ([National Academies rehberi](https://www.nationalacademies.org/read/22964/chapter/7), [FAA AC 150/5360-9](https://www.faa.gov/documentLibrary/media/Advisory_Circular/AC_150_5360-9.pdf), [archgyan](https://archgyan.com/how-to-design-an-airport/)).

- **Lobi:** kalkış tabelaları, iki check-in adası ve bagaj bandı, sıra şeritleri, kiosklar, danışma, iki güvenlik hattı (bant, röntgen, kapı dedektörü), pasaport kabinleri, kafe.
- **Bekleme bloğu:** apron camları, dört kapı (banko ve köprü kapısı), koltuk sıraları, duty free, büfe, tuvalet, uçuş ekranı.
- **Canlı bağ:** pencerelerin dışında şehirdeki **gerçek uçak tarifesi** görünür; uçak kapıya yanaşınca yolcular kalkar ve köprüden biner, tabela durumu değişir.

### 2.5 Market (16 x 12)

![Market](08-planlar/06-market.png)

Araştırma: manav ve fırın girişe yakın; süt, et ve dondurulmuş ürünler çevre duvarlarda; kuru gıda orta reyonlarda; kasalar önde ([itretail](https://www.itretail.com/blog/how-are-grocery-stores-organized), [Shopify](https://www.shopify.com/blog/store-floor-plan), [Penn State Extension](https://extension.psu.edu/layout-and-design-for-retail-agricultural-businesses)).

- **Eşyalar:** sepet ve arabalar, eğik manav kasaları, ekmek rafı, süt ve içecek dolapları, sandık dondurucular, dört reyon, kasap ve şarküteri tezgâhı, üç kasa, depo kapısı.
- **İnsanlar:** sepet alır, reyon gezer, tartar, kasada sıra bekler; görevli raf doldurur.
- Hangi market: şehirde "MARKET" tabelalı dükkân sıraları var. Öneri: hepsi girilebilir olsun, ürün ve renk dizilişi binaya göre değişsin.

### 2.6 Kütüphane (18 x 14)

![Kütüphane](08-planlar/07-kutuphane.png)

Araştırma: ödünç bankosu giriş ve çıkışa yakın, salonu gören yerde; okuma ve çalışma alanları dolaşımdan ayrılır; dikkati dağılanlar için bölmeli masalar; çocuk bölümü açık ama ayrı; raf, dolaşım ve okuma için ayrı aydınlatma ([WBDG](https://www.wbdg.org/node/1297), [Chicago okul kütüphanesi standardı](https://www.cps.edu/link/cd174ea51cb24937aadafd914d839596.aspx), [Library Journal](https://libraryjournal.com/story/upclose-designing-21st-century-libraries-library-by-design-spring-2014)).

- **Eşyalar:** duvar boyu kitaplıklar, raf sıraları, yeşil lambalı okuma masaları, çalışma bölmeleri, ödünç ve iade bankosu, iade kutusu, katalog bilgisayarları, çocuk köşesi, dergi standı, yüksek pencereler.
- **İnsanlar:** raftan kitap seçer, masada okur, geri götürür; görevli damga basar, rafa dizer. Sessiz mekân.

### 2.7 Polis karakolu (18 x 13)

![Karakol](08-planlar/08-karakol.png)

Araştırma: danışma ve bekleme girişte; ifade odaları halk alanına yakın ama birbirini görmeyecek ve duymayacak biçimde; nezarethane ve delil bölümü kontrollü alanda ([Dewberry](https://www.dewberry.com/insights-news/post/blog/2012/10/04/Police-Environments-Protecting-Privacy-and-Propriety), [College of Policing](https://www.college.police.uk/app/detention-and-custody/buildings-and-facilities), [Portsmouth ihtiyaç raporu](https://portsmouthnh.gov/sites/default/files/2025-02/2023-PD-interior-space-needs-isometric-view.pdf)). İnceleme raporlarında nezarethaneler giriş ya da bodrum katta, kimi yerde kadın ve erkek için ayrı odalar olarak geçiyor ([TİHEK](https://www.tihek.gov.tr/public/images/kararlar/lm2mbf.pdf), [TİHEK](https://www.tihek.gov.tr/public/images/kararlar/6oyeva.pdf)); resmî bir karakol yerleşim standardına ulaşılamadı.

- **Eşyalar:** camlı nöbet bankosu, bekleme bankları, ilan panosu, aynalı ifade odası, amir odası, memur masaları, telsiz ve ekran masası, iki nezarethane, delil dolabı, soyunma dolapları.
- **İnsanlar:** vatandaş bankoda başvurur, bekler; memur yazı yazar, telsizle konuşur; devriye çıkınca dışarıdaki polis aracı yola çıkar. Nezarethaneler varsayılan olarak boş.

### 2.8 Banka (16 x 12)

![Banka](08-planlar/09-banka.png)

Araştırma: şube halka açık, denetimli hizmet ve kısıtlı (kasa, nakit) bölgelere ayrılır; hizmet masaları girişten tampon bırakılarak konur; kuyruk lobiyi kesmemeli; kasa dairesi en arkada, kiralık kasa inceleme kabini kasa dairesinin dışında olur; sıramatik müşteriyi yönlendirir ([Coohom: şube yerleşimi](https://www.coohom.com/article/optimizing-bank-branch-layouts-for-customer-experience), [Homestyler](https://www.homestyler.com/article/optimizing-bank-branch-interior-design), [Akbank projesi](https://architizer.com/projects/akbank/), [BankersOnline](https://bankersonline.com/qa/locating-safe-deposit-customer-viewing-area-vault)). Bu kaynakların çoğu tasarım firması yazısıdır; Türkçe bir şube standardı bulunamadı.

- **Eşyalar:** ATM'ler, güvenlik, sıramatik, bekleme koltukları, numara ekranı, dört camlı gişe, müşteri temsilcisi masaları, müdür odası, yuvarlak kapılı kasa dairesi, kiralık kasalar, inceleme kabini.
- **İnsanlar:** numara alır, bekler, numarası yanınca gişeye gider; ATM kullanan olur; kasa kapısı ara sıra açılıp kapanır; güvenlik görevlisi dolaşır.

## 3. Önerilen sıra

Her aşama ayrı commit olur, ekran görüntüsüyle doğrulanır ve onaya sunulur.

| Aşama | İçerik | Neden bu sırada |
| --- | --- | --- |
| 0 + 1 | İç mekân altyapısı (giriş, görünüm, duvarlar, yürüme, insanlar) ve **banka** | Küçük ama bölme, banko, sıra ve ışık gibi her temel öğeyi dener. |
| 2 | Market ve kütüphane | Raf ve tezgâh ailesi ortak. |
| 3 | Cami | Ayrı bir sanat dili ister; namaz vakti bağlantısı. |
| 4 | Karakol | Banka altyapısını kullanır; dışarıdaki araçla bağ. |
| 5 | Spor salonu | Top fiziği ve maç. |
| 6 | Havalimanı (lobi ve bekleme) | Uçuş tarifesine bağlanır. |
| 7 | AVM, dört kat | En büyük iş; öncekilerin parçalarını kullanır. |

## 4. Onayda karar verilecekler

1. Giriş yöntemi, görünüm ve duvar düzeni (bölüm 1) uygun mu?
2. Sıra bu mu olsun, yoksa önce görmek istediğin bir mekân var mı?
3. Market: tüm "MARKET" dükkânları mı, tek bir özel market mi?
4. Ofisteki çalışanlar (hesapların küçük insanları) boş zamanlarında ve namaz vaktinde bu mekânlara gitsin mi? Öneri: mekânlar bittikten sonra ayrı iş.
5. Karakol ve okulda Türk bayrağı ve Atatürk portresi olsun mu? Şehirdeki bayraklar şu an temsilî.

## 5. Aşama 0 + 1: altyapı ve banka (2026-11-27)

- Onaylanan kararlar: giriş, görünüm ve duvar düzeni bölüm 1'deki gibi; sıra bölüm 3'teki gibi; "MARKET" dükkânlarının hepsi girilebilir olacak; ofis çalışanlarının mekânlara gitmesi sonraki iş; camide soyut hat deseni. Karakol ve okul için Türk bayrağı ve Atatürk portresi sorusu karakol aşamasında sorulacak.
- Yapıldı: şehirde bankanın üstünde "Banka" balonu; tıklayınca içeri, **Şehre dön** ya da Esc ile geri (şehir aynı yerde kalır); sürükleme ve tekerlekle yakınlaştırma; alçak kesik ön duvarlar, açılıp kapanan cam kapı; gece sıcak iç ışık ve pencerelerde gece gökyüzü; sıramatik, bekleme koltukları, sıra tabelası, dört gişe, ATM'ler, müşteri temsilcileri, müdür odası, güvenlik turu, açılan kasa kapısı.
- Planın bir farkı: asset yöneticisinde `interior/...` kategorileri bu aşamada yoktu (sonradan eklendi, bölüm 14).
- Testler: `tests/InteriorTests.cs` (yerleşim, her noktaya yol, bir saatlik gün: kimse eşyanın içinden geçmiyor, numaralar sırayla, kasa açılıyor, gece yalnız ATM).

## 6. Aşama 2'nin ilk yarısı: market (2026-11-27)

- Yapıldı: şehirdeki her "MARKET" dükkânının üstünde balon; her birinin kendi rengi, malları ve içeride süren kendi günü var. Fırın ve ekmek bankosu, süt ve içecek dolapları, depo kapısı, iki dondurucu, dört raf sırası, manav kasaları ve tartı, kasap tezgâhı, üç kasa (hareketli bant, kasa lambası), sepetler, arabalar, indirim standı, su paleti.
- İnsanlar: müşteriler sepet alır, 2-5 yeri dolaşır, manavdan aldığını tartar, en kısa sıraya girer, sıra sırayla ilerler, öder ve kese kâğıdıyla çıkar; üç kasiyer, fırıncı, iki kasap, depodan koli taşıyan bir reyon görevlisi. 08-22 dışında müşteri azalır.
- Planın farkları: raflar insanlar görünsün diye iki katlı ve alçak; kasabın arkasında yüksek raf yerine alçak çalışma tezgâhı (yüksek olsaydı kasapları kapatırdı).
- Testler: `tests/InteriorTests.cs` ("market:"): yerleşim, her noktaya yol, üç markette birer saatlik gün, gece sakinliği, aynı tohum aynı gün.
- Sırada: kütüphane.

## 7. Aşama 2'nin ikinci yarısı: kütüphane (2026-11-27)

- Yapıldı: şehirdeki kütüphanenin üstünde "Kütüphane" balonu. İki duvar boyunca yüksek kitaplıklar, numaralı dört raf sırası, yeşil lambalı dört okuma masası (halı üstünde), dört çalışma bölmesi, ödünç ve iade bankosu, ayırtılan kitaplar rafı, iade kutusu, iki katalog bilgisayarı, dergi standı, iki koltuk, sehpa, ayaklı lamba, küre; çocuk köşesi (alçak raflar, küçük masa, tabureler, minderler, sallanan at, duvar resmi); kemerli yüksek pencereler, gündüz yere vuran ışık, gece masa lambaları.
- İnsanlar: okurlar kitap iade eder, katalogdan bakar, raftan kitap alır, masada, bölmede ya da koltukta okur, geri koyar ya da ödünç alır; gazete okuyanlar; kendi köşesinde oturan çocuklar (yeni küçük karakter); iki kütüphane görevlisi (damga basar) ve kitapları raflara dizen bir görevli. 09-21 dışında neredeyse boştur.
- Planın farkları: raf sıraları insanlar görünsün diye alçak (yine de iki sıra arasında yürüyen biri kısmen arkada kalır).
- Testler: `tests/InteriorTests.cs` ("library:").
- Sırada: cami.

## 8. Aşama 3: cami (2026-11-27)

- Yapıldı: caminin üstünde "Cami" balonu. Çinili mihrap, kubbeli minber (basamakları çıkılır), vaaz kürsüsü, dört paye, zincirle asılı halka avize, saf çizgili ve yer işaretli halı, renkli camlı kemerli pencereler (gündüz halıya renkli ışık), soyut ve geometrik süslemeli madalyonlar ile yazısız bordür, mahfil direkleri, kafesi ve merdiveniyle kadınlar mahfili, müezzin mahfili, son cemaat yerini ayıran alçak kafesler, ayakkabılıklar (çıkarılan her çift görünür), Kur'an rafı, rahleler, tesbihlik.
- İnsanlar: ayakkabı çıkarıp rafa koyar, çıkarken giyer; halıda herkes çoraplıdır. Vakit arasında birkaç kişi tek başına namaz kılar, rahlede okur, sessizce oturur. Namaz vakitleri biliniyorsa (yalnız isteğe bağlı çevrimiçi özellik açıkken; yeni istek yok) saflar önden ve imamın arkasından dolar, imam mihraba geçer, herkes onunla kıyam, rükû, secde, oturuş ve selamı yapar; cuma öğlesi imam minberde hutbe okur, cemaat oturup dinler. Namazdan sonra bir süre oturup dağılırlar. Kadınlar mahfilde.
- Namazın uzunluğu oyun için kısaltılmıştır; rekât sayıları farz namazların sayılarıdır (2, 4, 4, 3, 4; cuma 2).
- Planın farkları: Kur'an rafı sağ duvar yerine mihrap duvarının sağ köşesinde (sağ duvar bakış yönünde kesik); vaaz kürsüsü şimdilik kullanılmıyor.
- Testler: `tests/InteriorTests.cs` ("mosque:").
- Sırada: polis karakolu (Türk bayrağı ve Atatürk portresi sorusu sorulacak).

## 9. Aşama 4: polis karakolu (2026-11-27)

- Kullanıcı kararı: karakolda **Türk bayrağı ve Atatürk portresi olmayacak** (dışarıdaki temsilî bayraklar olduğu gibi).
- Yapıldı: karakolun üstünde "Karakol" balonu. Camlı danışma bankosu ve bekleme bankları, ilan panosu, soyunma dolapları, aynalı ifade odası (ifade sürerken kırmızı lamba), camlı amirlik odası ve şehir haritası, delil rafları, operasyon ekranları (112, harita, devriye çıkınca hareket eden nokta) altında telsiz masası, dört memur masası, iki boş nezarethane, kahve köşesi, fotokopi, minderinde uyuyan polis köpeği.
- İnsanlar: vatandaşlar bankoda başvurur, bekler, kimi ifade verir (bir memur karşısına oturur); memurlar yazar, rafa, kahveye, fotokopiye, amire ve nezarethaneye gider; telsizci konuşur; iki devriye memuru araç yola çıkarken kapıdan çıkar, dönünce girer.
- Dışarıyla bağ: karakolun önündeki polis aracı yedi dakikada bir ışıklarıyla yola çıkıp gözden kaybolur, birkaç dakika sonra döner (saatin saf bir fonksiyonu; şehir ve içerisi aynı anı görür).
- Planın farkı: amir odasında bayrak direği yok; delil dolabı arka duvarda.
- Testler: `tests/InteriorTests.cs` ("police:").
- Sırada: okulun kapalı spor salonu.

## 10. Aşama 5: okulun kapalı spor salonu (2026-11-27)

- Yapıldı: kampüsteki spor salonunun üstünde "Spor salonu" balonu. Parke zeminde basketbol (boyalı alanlar, üçlük çizgisi) ve sarı voleybol çizgileri, iki pota (pano, çember, file), voleybol direkleri ve yalnız voleybolda gerilen file, üç sıralı tribün, soyunma odası kapıları, jimnastik merdivenleri, skorbord, yüksek pencereler, flamalar, yedek bankları, skor masası, parmaklıklı malzeme köşesi (top arabası, minderler, kasa).
- Maç: 08-21 arasında altışar kişilik iki takım sırayla basketbol ve voleybol oynar (her biri 4 dakika, arada 45 saniye mola). Basketbolda top sürme, pas, top kapma, çemberden geçen atışlar (uzaktan üçlük), ribaunt; voleybolda servis, karşılama, pas, smaç, her rallide sayı ve servis kazanınca dönüş. Skorbord oyunu, sayıyı ve süreyi gösterir; öğretmen düdük çalar; öğrenciler tribüne çıkıp sayılarda ellerini kaldırır. Gece iki kişi antrenman yapar.
- Karar: bayrak ve portre sorusu karakol için "hayır" diye yanıtlandı; spor salonuna da eklenmedi.
- Planın farkları: soyunma kapıları sağ duvar yerine arka duvarın sağ ucunda (sağ duvar bakış yönünde kesik); basketbol dörder kişiyle oynanır (kalan ikisi yedek bankında).
- Testler: `tests/InteriorTests.cs` ("gym:").
- Sırada: havalimanı lobisi ve bekleme bloğu.

## 11. Aşama 6: havalimanı lobisi ve bekleme bloğu (2026-11-27)

- Yapıldı: şehirde ana lobinin üstünde "Havalimanı", yolcu salonunun üstünde "Bekleme salonu" balonu; uzun binalarda balon çatının ortasında durur. İki mekân arasında cam kapılara tıklayarak geçilir.
- Lobi (32 x 14): kara tarafı pencereleri, bekleme koltukları, gazete büfesi, bagaj arabaları, iki check-in adası (12 banko) ve bagaj bantları, sıra şeritleri, kiosklar, danışma, kafe; iki güvenlik hattı (tepsi bantta röntgenden, yolcu kapı dedektöründen geçer), pasaport kabinleri, cam paravan ve kapılara geçiş.
- Bekleme bloğu (32 x 11): apron pencereleri, dört kapı (banko ve köprü kapısı), kapı önü koltukları, ayaklı uçuş ekranı, büfe, duty free, tuvaletler.
- Canlı bağ: tabelalar (`FlightBoard`) şehirdeki uçak tarifesini okur; uçak kapıya yanaşınca pencerede görünür, köprü uzanır, inenler kapıdan çıkar, biniş başlayınca o uçuşun yolcuları sıraya girip biletini gösterir; yetişemeyen lobiye döner. Sefer kodları ve havayolu adları kurgusaldır.
- Planın farkları: lobide bekleme bloğuna geçiş sağ duvar yerine arka duvarın sağ ucunda; pencere uçakları yandan çizilir.
- Testler: `tests/InteriorTests.cs` ("airport:").
- Sırada: alışveriş merkezi (dört kat).

## 12. Aşama 7: alışveriş merkezi (2026-11-28)

- Yapıldı: AVM'nin üstünde "Alışveriş merkezi" balonu. Dört kat, her biri 22 x 18; sol alt köşede kat düğmeleri (ZK, 1, 2, 3), yürüyen merdivene ya da asansöre tıklayınca da kat değişir ve görünüm yerinde kalır.
- Zemin: süs havuzlu atrium, yedi vitrinli mağaza (giyim, ayakkabı, takı, telefon, çanta, gözlük, hediye), danışma, stant, dondurma arabası, banklar.
- 1. kat: yedi mağaza (kitap, oyuncak, kozmetik, spor, ev, müzik, şeker), atrium boşluğu ve korkuluk; boşluktan alttaki havuz ve insanlar görünür.
- 2. kat: yemek katı (döner, burger, pizza, tatlı, kumpir tezgâhları, 12 masa), çocuk oyun köşesi (top havuzu, kaydırak).
- 3. kat: sinema gişesi, mısır tezgâhı, üç salon (kapıları seans saatinde açılır), oyun makineleri, vinç oyunu, hava hokeyi.
- İnsanlar: bir alışveriş listesiyle gelir; vitrine bakar, mağazaya girer, torbayla çıkar, bankta oturur, sıraya girip tepsiyle masaya oturur, filme girer, oyun oynar, yürüyen merdivene ve cam asansöre biner ve gider. Dört kat birlikte yaşar; bakmadığınız katta da gün sürer. Çocuklar oyun köşesine gider.
- Planın farkları: yürüyen merdivenler izometrik açıda yukarı çıktıkları görülsün diye sağdan sola yükselir; atrium boşluğundan alt katın yalnız ortası görünür.
- Testler: `tests/InteriorTests.cs` ("mall:").
- Planın bütün aşamaları tamam. Sonraki iş olarak onayda ayrılanlar: ofis çalışanlarının mekânlara gitmesi, asset yöneticisinde iç mekân kategorileri.

## 13. Sonraki iş: ofis çalışanları mekânlara gidiyor (2026-12-04)

Kullanıcı, her parçadan sonra commit atıp sormadan sonraki aşamaya geçmemi istedi; onayda ayrılan iş yapıldı.

- Boştaki çalışan (meşgul olan asla) ara sıra ön kapıdan çıkar, markete, kütüphaneye, AVM'ye, spor salonuna ya da bankaya yürür; namaz vaktinde (isteğe bağlı özellik açıksa) boştakilerin bir kısmı şehirdeki camiye gider. Aynı anda en çok iki kişi; gece kimse çıkmaz.
- Yol: kaldırım ve yaya yollarından, sokağı yalnız yaya geçidinden ve ışık izin verince; okula yaya kapısından.
- Hesap meşgul olunca koşarak döner; hesap kapanırsa dışarıdaki çalışan geri gelmez.
- Görünüm: sokakta ve mekân içinde adı başının üstünde; camide yalnız küçük bir işaret (ad fare ile üzerine gelince).
- Testler: `tests/OutingTests.cs` ("outing:"). Resim: `tools/dev/outing.ps1`.
- Yapılmayanlar: polis karakolu ve havalimanına gidilmez; AVM'de yalnız zemin katta dolaşırlar; ofiste "nerede" yazısı yoktur.

## 14. Sonraki iş: asset yöneticisinde iç mekân grubu (2026-12-04)

- Yeni üst grup **İç mekân** (`interior/...`): banka, market, kütüphane, cami, polis karakolu, spor salonu, havalimanı, AVM. 157 eşya; her birinin adı (İngilizce ve Türkçe), oda planından okunan ölçüsü ve odanın kendi boyacısıyla çizilen resmi var.
- Bu bir **katalog**: odalar planlarından kurulur, asset kayıt defterini okumaz. Bu yüzden bu girişler kaydedilemez, kapatılamaz, silinemez (durum: "kodda"); eksik sayılmaz. Odadaki bir eşyayı yöneticiden değiştirmek sonraki bir iş olur.
- Duvarlar, cam bölmelerin bazıları, zemin alanları ve duvara asılı olanlar odanın parçasıdır, listede yoktur.
- Testler: `tests/AssetTests.cs` (her oda planındaki her eşya katalogda, ölçüler plandan, değiştirilemez).
