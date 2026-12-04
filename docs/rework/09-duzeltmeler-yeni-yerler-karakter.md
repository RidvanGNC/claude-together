# 09 – İç mekân düzeltmeleri, yeni yerler ve karakter motoru (2026-12-04)

Kullanıcının isteği (ekran görüntüsü ve liste ile): iç mekânlardaki hataların düzeltilmesi, ana şehre konmayacak dört yeni yerin ayrı bir haritada tasarlanması ve 8 yönlü yeni bir karakter motoru ile karakter yöneticisi. İstenen yol: fazlara bölünmüş bir plan, toplu değil adım adım, otomatik uygulama; her fazdan sonra commit (push yok, sürüm yükseltme yok).

Her fazın kapanışı: derleme, bütün testler, o fazın ekran görüntüsüyle göz kontrolü, belge, commit.

## Faz 1 – Ortak: iç mekân kapısı (yapıldı)

- Fare ön duvardaki cam kapının üzerine gelince kapı açılır, el imleci ve "Şehre dön" yazısı çıkar; tıklayınca şehre dönülür.
- Cami, banka, market, kütüphane, karakol, spor salonu, havalimanı lobisi ve AVM'nin zemin katı.

## Faz 2 – Cami (yapıldı)

- Kadınlar mahfili kıble duvarına kadar uzar (direk, korkuluk, oturma yerleri ile).
- Mahfil merdiveninin korkuluğu sıklaşır, kesintisiz tırabzan olur; üst bağlantıdaki boşluk kapanır.
- Mahfil direklerinin başları döşemenin altında kalır.
- Mihrap içeri doğru derinlik kazanır (süsler korunur; yazı, ayet, harf yok).
- Minberin iki yanına korkuluk.

Yapılanlar: mahfil j = 0,05'ten merdiven başına (9,4) uzanır, 5 direk döşemenin içinde kalır (mahfil artık kendi yüksekliğinde sıralanır, direkler ondan önce çizilir); mahfil oturma yeri 12'den 16'ya çıktı, kıble duvarındaki sol alt pencere mahfilin üstüne alındı. Merdiven korkuluğu tek parça (`StairRail`: sık çubuklar, eğimli tırabzan, iki baba) ve mahfil korkuluğuna bitişik. Minberde her basamakta ve sahanlıkta iki yanda delikli mermer korkuluk (`MinberRail`). Mihrap, açıklığın her pikseli bakış doğrultusunda girintinin eğri duvarına, tonozuna ya da tabanına kadar izlenerek boyanır (`Niche`): mukarnas sıraları, altın kaburgalar, geometrik çini, iki küçük sütunçe, içeride asılı kandil; yazı yok.

## Faz 3 – Banka (yapıldı)

- Bankamatiklerde ekran animasyonu (kart, şifre, para).
- Personelin arkasındaki fotokopi makinesi çalışır (tarama ışığı, çıkan kâğıt).
- Kameranın kırmızı ışığı uzun aralıklarla yanıp söner.
- Kasa dairesinin ön duvarları tam boy olur; kare çerçeve yerine yuvarlak kapıya uyan yuvarlak açıklık.
- Sıra makinesinin üstündeki taşan "QUEUE" yazısı kalkar.
- Müdürün cam odasına cam kapı (yaklaşan olunca açılır).

Yapılanlar: bankamatik boşken ekranı akar; kullanan varsa kart girer, şifre noktaları, işlem, alt yuvadan para, kart geri (`CashMachineLive`). Fotokopi 11 saniyenin 6,5'inde tarar ve tepsiye kâğıt atar. Kamera ışığı 4 saniyede bir 0,7 saniye yanar. Kasa duvarları 40 piksel; kapının olduğu kısım yuvarlak ağızlı, çelik yakalı ve cıvatalı bir duvar (`VaultMouth`), kare çerçeve kalktı. Sıra makinesinde yazı yerine ışıklı fiş ekranı. Müdür odasına süren cam kapı; kapı kullanılsın diye müdür arada çıkıp danışmanlara bakar ve döner. Sonuç: yüksek duvar yüzünden kasanın içindeki masa ve içeri giren görevli yalnız açık kapıdan ve duvarın üstünden kalan kadarıyla görünür.

## Faz 4 – Market (yapıldı)

- "Stockroom" tabelasındaki taşma düzelir (iki dilde de sığar).
- Kasadan geçen ürün sayısı müşterinin topladığı ürün sayısı kadar olur.

Yapılanlar: depo tabelası yazının genişliğine göre yapılır. Müşterinin `Items` değeri her uğradığı yerde 1 (bazen 2) artar; kasada ürünler sepetten tek tek banda konur, 1,1 saniyede biri okuyucudan geçip torbaya girer (`MarketLife.Scanned`), sonra kart okuyucuda ödeme. Ödeme süresi ürün sayısına bağlı.

## Faz 5 – Spor salonu (yapıldı)

- Seyirciler bir takımı tutar (atkı/renk); takımı sayı alınca ayağa fırlayıp sevinir; kollar gövdenin kendi kolları olarak kalkar.
- Maç sırasında ara ara tezahürat (alkış, dalga).
- Skor tablosundaki süre ile oyunun bitişi aynı an olur.
- Soyunma odaları: iki küçük oda tasarımı; salondaki kapılardan girilir, kapıdan salona dönülür; takımlar maç arasında oraya gider.

Yapılanlar: her seyirci bir takımı tutar (kırmızılar solda, maviler sağda oturur; boyunlarında takım atkısı). Tuttukları takım sayı alınca ayağa fırlayıp zıplar; kollar gövdenin kendi kolları olarak omuzdan kalkar (hakemin düdük kolu ve kazanan oyuncular da aynı çizimi kullanır). Maç sırasında 16–32 saniyede bir tezahürat: birlikte alkış, atkıları başın üstünde tutma ya da tribünü gezen dalga. Süre tam saniyeleri yukarı yuvarlar; 0:00'da son düdük çalar ve 6 saniye "MAÇ BİTTİ" yazar, oyuncular oldukları yerde kalır (kazananlar sevinir), ancak ondan sonra 70 saniyelik mola başlar ve takımlar soyunma odalarına gider; mola sayacı yeşil ve başlığı "MOLA"/sıradaki oyun. İki oda (`InteriorKind.Changing`, `ChangingInterior`, `ChangingLife`): kırmızıların odasında karşı duvarda dolaplar, askıda formalar, iki bank ve perdeli duş köşesi; mavilerin odasında soldaki duvarda dolaplar, uzun aynalı lavabolar, üç duş bölmesi, iki bank ve masaj masası. Salondaki iki kapıdan girilir, odadaki "SALON" kapısından dönülür. Odalar salonla birlikte yaşar; oyuncular maçtan önce banklarına dönmüş olur.

## Faz 6 – Havalimanı giriş lobisi (yapıldı)

- "Gates" geçidine açılıp kapanan kapı animasyonu.
- Yolcunun elindeki valizin rengi ile bant üstündeki valizin rengi aynı.
- Bandın sonunda yere inen kapalı bir ağız; valizler birden yok olmaz.
- Güvenlikten sonra alınan çantalar yolcunun elinde görünür.

Yapılanlar: "Kapılar" geçidinin iki cam kanadı yolcu yaklaşınca ve fare üzerine gelince çerçeveye doğru kayarak açılır, arkada ışıklı geçit görünür; geçenler kapının içinde silinir, uçaktan inenler kapı açıldıktan sonra teker teker çıkar (bekleme salonundan lobiye dönen kapı da fare ile açılır). Valizin rengi tek kuraldan gelir (`LobbyLife.BagColour`): elde, bantta ve tepside aynı. Her check-in bandı, yere uyarı şeritli bir levhaya oturan eğimli kapalı bir ağızda biter; valiz içine girip aşağı iner. Check-in'den sonra yolcuda el çantası kalır; güvenlikte tepsiye koyar, tepsi cihazdan geçip masanın ucunda sahibini bekler, yolcu alınca çanta yeniden elindedir ve pasaporttan kapıya kadar taşınır.

## Faz 7 – Havalimanı bekleme salonu (yapıldı)

- Camlardaki dış görünüm tek bir görünümdür: camlar birbiriyle ve dışarıdaki uçakla uyumlu.
- Yolcular binerken uçak kalkmaz; kalkış biniş bitince.
- Tuvaletler duvarlı, arkası olan bir bölüm olarak yeniden tasarlanır.
- Giriş lobisine dönen kapı sağ alttaki ön duvara taşınır.
- Uçak kapılarına (gate) tıklayınca şehir görünümüne geçilir.

Yapılanlar: bütün camlar artık tek bir apron manzarasını paylaşır (gökyüzü, tepeler, pist ve taksi yolu camdan cama ve köşeden sol duvara devam eder); camlardaki uçak şehirdeki uçağın o anki yeri, yönü ve yüksekliğidir ve camlar arasında kesintisiz geçer, kapıları açıkken körük yanaşır. Kuyruk uçak kapıya gelirken oluşur, bilet yalnız biniş sırasında okunur, biniş uçak geri itilmeden kapanır; geçemeyen yolcular gider. Her kapının sürgülü kanatları vardır, yalnız o kapıdan geçen ya da inen olunca açılır, arkasında körüğün koridoru görünür; kapıya tıklamak şehre döner. Tuvaletler sol duvarda iki gerçek kapı oldu (açılınca içeride lavabo ve ayna, dolu/boş lambası, üstte tabela). Giriş lobisine dönen kapı sağ alttaki ön duvarda sürgülü cam kapıdır, yanında "LOBİ" tabelası; eski sol alttaki sokak kapısı kalktı (şehre kapılardan çıkılır).

## Faz 8 – Ek harita: dört yeni yer (yapıldı)

Ana şehre konmaz. Şehir görünümünden açılan ayrı bir "Yeni yerler" haritası; sürükleme, yakınlaştırma, gece ve gündüz. Önce kısa bir internet araştırması.

- **Saat kulesi:** gerçek saati gösteren dört yüzlü kule, meydan.
- **Uzay mekiği istasyonu:** fırlatma rampası, mekik, servis kulesi, kontrol binası, yakıt tankları; geri sayım ve kalkış.
- **Fabrikalar:** birbirinden farklı tasarımlar (tuğla bacalı, testere dişi çatılı, rafineri, silolu gıda fabrikası), duman ve hareketli parçalar.
- **Askerî bölge:** tel örgü, nöbet kuleleri, kışlalar, radar, hangar, araçlar, helikopter pisti. Bayrak ve portre kullanılmaz (karakol kararıyla uyumlu).

Araştırma: fırlatma alanının yerleşimi (rampa, alev hendeği, paletli taşıyıcının yolu, montaj binası, yıldırım direkleri, küresel yakıt tankları) için NASA'nın LC-39 bilgi sayfaları (https://www3.nasa.gov/centers/kennedy/pdf/167416main_LC39-08.pdf, https://www3.nasa.gov/centers/kennedy/pdf/146677main_LC39-2004a.pdf); testere dişi çatı için https://en.wikipedia.org/wiki/Saw-tooth_roof; saat kulesi için https://en.wikipedia.org/wiki/Clocktower; askerî bölgenin düzeni için bir oyun varlığı tanıtımındaki yaygın dizilim (https://www.summerengine.com/asset-store/desert-military-base-compound-d3d8f834; özel bir planlama kaynağı bulunamadı).

Yapılanlar: şehir görünümünde üstte "Yeni yerler" düğmesi 44 x 44 karelik ayrı bir haritaya götürür (geri düğmesi ya da Esc şehre döner). İki yol ortada kesişir, dört köşede dört yer; harita sürüklenir, tekerlekle yakınlaşır, tabelaya tıklamak o yeri yaklaştırır; gece pencereler, lambalar, projektörler yanar. Saat kulesi gerçek saati gösterir, saat başı çanları saat kadar vurur, çan başlayınca güvercinler havalanır; meydanda dükkânlar, iki fıskiye, banklar, kafe masaları, dolaşan insanlar. Mekik istasyonunda beş dakikada bir fırlatma: geri sayım panosu, mürettebat kolunun ve kapağın çekilmesi, buhar, motor ve roket alevleri, hendekten yayılan duman, gökte iz; sonra montaj binasının kapısı açılır ve yeni mekik platformla rampaya getirilir. Dört ayrı fabrika: iki bacalı tuğla fabrikası, testere dişi çatılı motor parçaları atölyesi (forklift yük taşır), kuleleri, tankları, boru hattı ve alevli bacasıyla rafineri, silolu ve bantlı bisküvi fabrikası (kutular kamyona gider). Askerî bölge: tel örgü ve dört nöbet kulesi (gece dönen projektör), bariyerli kapıya gidip gelen kamyon, talim yapan manga, iki kışla, karargâh, hangar, dönen radar ve beyaz kubbe, araç parkı, kalkıp tur atan helikopter. Askerler, mühendisler ve işçiler için üç yeni kıyafet.

## Faz 9 – Karakter motoru: üç gövde, sekiz yön (yapıldı)

- Üç temel gövde: **erkek, kadın, çocuk**; boş (giysisiz manken) olarak başlar.
- Her biri sekiz yöne döner. Yöntem: gövde küçük katı cisimlerden kurulur ve şehirdeki ışın izleyici ile istenen açıdan çizilir; böylece sekiz yön ve her poz aynı modelden tutarlı çıkar, giysiler de gövdeyle birlikte döner.
- Pozlar ve animasyonlar: durma, yürüme, koşma, oturma, taşıma, sevinme; yerlere özel pozlar (namaz, spor, yatma) Faz 11'de.
- Önce araştırma (izometrik 8 yönlü karakter ölçüleri), sonra boy ve oran denemeleri ekran görüntüsüyle.

**Araştırma:** izometrik karakter setlerinde sekiz yön, 6–8 karelik yürüme döngüsü ve adımda 1–2 piksellik iniş kalkış yaygın ([isometric](https://banado.itch.io/isometric), [64 px şablon](https://pixel-salvaje.itch.io/isometric-character-template-64-pixel-art/devlog/1011688/i-did-a-isometric-character-animation-template), [Pixelblog 55](https://www.slynyrd.com/blog/2025/3/24/pixelblog-55-top-down-character-animation), [taban sprite](https://bladesides.itch.io/isometric-character-sprite-base), [8 yön seti](https://opengameart.org/content/8d-runwalk-idle-sprite-sheet), [8 yön taban](https://mediart.itch.io/8-direction-pixel-character-base)). Görseller alınmadı; her şey kodla çizilir.

**Yapılanlar:**

- `src/City/People/Model`: üç gövdenin ölçüleri (erkek ≈ 14, kadın ≈ 13,5, çocuk ≈ 11 dünya pikseli; kapı 18), eklemler kare kare (durma 4, yürüme / koşma / taşıma 8, sevinme 6, oturma 1), sekiz yön; kemik boyları sabit, ayak yere basar. Ten (5), saç biçimi (9) ve saç rengi (9). Giysisiz hâli gri iç çamaşırlı manken.
- `src/City/People/Painters/WorldArt.Figures.cs`: figür katı cisimlerden kurulur, şehrin ışın izleyicisiyle istenen yönden çizilir, dış çizgisi ve gözleri olur, resimler saklanır (yeni resim ≈ 0,4 ms).
- `WorldRay.cs`: dış çevre çizgisi (`Ring`), derinlik denetimli tek piksel ayrıntı (`Dot`), yumuşak tonlu boya (`RMat.Soft`).
- Testler `tests/PeopleTests.cs` ("people:"), resim sayfaları `tools/dev/figures.ps1`.
- Oyundaki insanlar Faz 11'de bu motora geçti.

## Faz 10 – Giysi kategorileri, oluşturma motoru ve karakter yöneticisi (yapıldı)

- Üç üst kategori (erkek, kadın, çocuk) × dört alt kategori (**başlık, üst giyim, alt giyim, ayakkabı**) = 12 kategori. Başlıkta "boş" da bir seçenek (şapka, kulaklık, başörtüsü, ...).
- Oluşturma motoru: bir tohumdan tutarlı kıyafet ve renk seçer; yerlere göre kurallar (camide uygun giyim, spor salonunda forma, karakolda üniforma).
- Karakter yöneticisi penceresi (geliştirici modunda, asset yöneticisinin yanında): gövde ve giysi seçimi, renkler, sekiz yön ve animasyon önizlemesi, kaydetme (kullanıcının klasörüne; silme yerine yana alma).

**Yapılanlar:**

- Gardırop (`Wardrobe.cs`): erkek / kadın / çocuk × başlık / üst / alt / ayakkabı = **12 kategori**, her birinin ilk seçeneği "boş". Başlık: kep, bere, şapka, kulaklık, başörtüsü, takke, baret, miğfer, kasket. Üst: tişört, gömlek, kazak, kapüşonlu, ceket, palto, forma, üniforma, reflektörlü yelek, önlük, elbise, ferace, mayo. Alt: pantolon, kot, şort, etek, uzun etek, eşofman, deniz şortu. Ayakkabı: spor, klasik, bot, sandalet, çorap, yalın ayak. 20 giysi rengi. Gövdeye göre sunulmayan giysi giyilmez.
- Giysiler eklemlere asılır (`Dressing.cs`): sekiz yönde ve her pozda gövdeyle birlikte döner; etekler bacakları izler, başörtüsü ve miğfer saçı gizler, şapka altında saç dikilmez.
- Oluşturma motoru (`Outfitter.cs`): bir sayıdan kişi (gövde, ten, saç) ve yere göre kıyafet; aynı sayı her bilgisayarda aynı kişiyi verir. Yer kuralları: sokak, ofis, cami (uzun kollu, uzun paça ya da uzun etek, kadınlarda başörtüsü, çorap), spor, polis (lacivert üniforma), işçi (baret), askerî, sahil.
- Karakter yöneticisi (`CharacterManagerForm`, geliştirici modu → ayarlar menüsü): gövde, ten, saç, 12 kategoriden giysi ve renk, ortama göre giydirme, rastgele yeni kişi, soyma; büyük animasyonlu önizleme ve sekiz yön; adla kaydetme. Kayıtlar `assets/characters.json` içinde; silinen ve üzerine yazılan karakterler dosyada "removed" listesine taşınır, eski dosya `.old` olarak kalır, bozuk dosya yana alınır. **Hesap adı verilen karakter, o hesabın çalışanının şehirdeki görünüşü olur** (Faz 11'de bağlandı).
- Testler "people:" (giyim, motor, kayıt, Türkçe adlar); pencere `tools/dev/charui.ps1`, kıyafet sayfaları `tools/dev/figures.ps1`.

## Faz 11 – NPC'lerin yeni karaktere geçişi ve son kontrol (yapıldı)

- Şehirdeki yürüyenler, sahil, iç mekânlar ve yeni harita yeni karakterleri kullanır; dışarı çıkan ofis çalışanı hesabına göre hep aynı görünür.
- Ofis katı düz (karşıdan) bir görünüm olduğu için eski çalışanlarıyla kalır; istenirse sonraki iş olur.
- Hız ölçümü, bütün testler, ekran görüntüleri, derleme.

**Yapılanlar:**

- Sokak, durak ve havalimanı yolcuları, lunapark, okul güvenliği, çöp ekibi ve temizlikçi, sahil (yürüyen, yüzen, uzanan, oturan, kumdan kale yapan), bütün iç mekânlar, AVM asansörü ve yeni yerler haritası yeni karakterlerle çizilir. Eski düz çizimler (`FloorNpc.Citizen`, `Beach`, `Indoor`, `Mosque`) projeden çıkarıldı.
- Yeni pozlar: namazda kıyam, rükû, secde, oturuş ve selam; uzanma, yerde oturma, kazma, yüzme, alkış, atkı kaldırma, kollar havada, düdük. Karakter yöneticisinde hepsi izlenebilir. Yeni giysiler: aşçı şapkası, sarık, çizgili forma, cübbe.
- Kim kimdir (`Casting.cs`): her yerin kendi üniforması; camide herkes örtülü; tribünde takım atkılı öğrenciler. Dışarı çıkan ofis çalışanı, hesabının adıyla kaydedilmiş karakter varsa o, yoksa ofisteki renkleriyle görünür.
- Camiye dışarıdan gelen kadın çalışan mahfile çıkar, orada imama uyar, inip ayrılır.
- Kumdan kaleyi yapan çocuk artık kalenin arkasında kaybolmaz, önünde diz çöküp ona bakar.
- Ofis katı eski çalışanlarıyla kaldı.
- Hız (bu bilgisayarda, eski sürümle karşılaştırma): şehirde sürekli çizimde ölçülebilir fark yok (kare başına yaklaşık 3 ms); kalabalık odalarda kare başına 4 ms'den 5–7 ms'ye, odanın ilk karesi 100 ms civarından en çok 240 ms'ye çıktı.
