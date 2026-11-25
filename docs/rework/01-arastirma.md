# 01 – Araştırma notları

Tarih: 2026-11-26. Bu dosya, "asset manager, katmanlar, texture bağlantı üreticisi, harita üretimi ve düzenleme modu, ışık motoru"
yeniden tasarımı için yapılan araştırmanın özetidir. Kaynakların çoğunda sadece arama özeti okundu; ayrıntısına inilmesi gereken
yerler "doğrulanacak" diye işaretlendi.

## 1. Derinlik sıralaması (kim kimin önünde?) – izometrik oyunlar

Bulgular:
- İzometrik izdüşümde z-buffer yok, çizim sırasını motor bulmak zorunda. Tek bir hazır "derinlik değeri" farklı boyuttaki nesneler için
  çalışmaz; doğru yöntem ikili (pairwise) "önünde/arkasında" ilişkisinden bir yönlü çizge kurup **topolojik sıralama** yapmaktır.
  Üç ya da daha fazla nesne birbirinin önünde döngü oluşturabilir; döngü keyfi bir yerden kırılır, ya da nesneler bölünür.
  ([Depth Sorting](https://jayteealao.github.io/Isometric/concepts/depth-sorting/), [GameDev.net: Developing an Isometric Plugin](https://gamedev.net/tutorials/5046/))
- **Çok hücreli nesneler**: en yaygın çözüm nesneyi tek hücrelik şeritlere bölüp şeritleri sıralamak.
  ([GameDev.net](https://gamedev.net/tutorials/5046/)) Sweet Transit (2B izometrik şehir/ulaşım yapımı) de sprite'ı kendi tam konumuna
  göre dilimliyor; köprü gibi üst üste binen dikdörtgenlerde tren-köprü sırası için **ikinci bir sıralama geçişi** gerekmiş.
  ([Game Developer](https://gamedeveloper.com/programming/deep-dive-designing-sweet-transit-and-the-unique-challenges-of-programming-in-2d))
- Pratik hat: görünür nesneleri süz → sınırlardan bağımlılık listeleri çıkar → topolojik sırala. Büyük sahnede önce ızgara kovası
  (broad-phase), sonra AABB çakışma testi. ([Unity örnek uygulaması](https://gist.github.com/CharlieHess/ae59e5d268176391375d5014e4e3db8c))
- Unity: Sorting Layer → Order in Layer → render kuyruğu → kameraya uzaklık → Sorting Group sırası; izometrik Tilemap'te "özel sıralama ekseni".
  Tilemap **chunk modunda** tüm blok tek parti olarak çizilir ama diğer nesnelerle dinamik sıralanamaz (ya hep önünde ya hep arkasında);
  **individual modunda** her sprite kendi konumuna göre sıralanır ama pahalıdır.
  ([Unity 2D sorting](https://docs.unity3d.com/Manual/2DSorting.html), [özel eksen](https://docs.unity3d.com/Manual/tilemaps/work-with-tilemaps/isometric-tilemaps/renderer/sort-sprites-custom-sorting-axis.html), [Isometric Tilemap blog](https://unity.com/blog/engine-platform/isometric-2d-environments-with-tilemap))
- Godot: `z_index` (üstte yüksek değer) + aynı z içinde Y-sort; Y-sort yalnızca aynı z_index'teki düğümler arasında çalışır.
  ([Godot forum](https://forum.godotengine.org/t/y-sorting-with-multiple-z-layers/65782), [taslak](https://uhiyama-lab.com/en/notes/godot/2d-draw-order-zindex-ysort/))

Bize çıkarımı:
- Bizdeki hata kaynağı: ~40 yerde elle yazılmış tek sayılık anahtar (`i + j + 0.45` gibi). Uzun nesneler (bina, tramvay, köprü, dağ duvarı) için
  tek nokta anahtarı **yapısal olarak yanlış**. Bunu yamayla değil, katman + ayak izi + sıralama kipi ile çözmeliyiz.
- Statik dünya (zemin, bina, dağ) ile dinamik nesneler (araç, yaya, tramvay) ayrılmalı: statik kısmın sırası **başlangıçta** hesaplanır,
  her karede yalnızca dinamik nesneler statik sıraya yerleştirilir.

## 2. Birbirine bağlanan texture'lar (autotile)

- **Blob/47 maske**: 8 komşu → 256 durum → döndürme/yansıtmayla 47 eşsiz parça. Maskeden parça dizinine hazır tablo kullanılır
  (Godot, Tiled, RPG Maker böyle). ([Red Blob Games autotile](https://www.redblobgames.com/articles/autotile/claude/) – bu sayfanın yazarı/doğruluğu net değil, temkinli oku)
- **Dual-grid (çift ızgara)**: parçalar, boyanan hücrelere göre yarım hücre kaymış ikinci bir ızgaraya çizilir; her parça, köşesinde buluşan
  4 hücrenin durumuna göre seçilir → 2⁴ = 16 (boş hariç 15) parça. Marching squares ile aynı fikir.
  ([Excalibur: Dual Tilemap Autotiling](https://excaliburjs.com/blog/Dual%20Tilemap%20Autotiling%20Technique), [Godot forum](https://forum.godotengine.org/t/i-made-a-16-tile-autotiler-dual-grid-because-why-not/141382))
- **Quarter-tile**: her hücre 4 çeyreğe bölünür, çeyrek kendisi + 3 komşusuna göre seçilir; 14–20 parça, ama yarı boyuttan büyük yay çizilemez.
  ([Boris the Brave](https://www.boristhebrave.com/2023/05/31/quarter-tile-autotiling/)) Belirsiz köşeler için "Resolving Ambiguities in Marching Squares" yazısı var (doğrulanacak).
- **Wang tile**: kenar renkleriyle eşleştirme; sanatçı için zor ama çeşit çok. Araçlar var (15'lik Wang → 42'lik blob).
- Elle çizilmiş parçalar yerine **sürekli alan** yaklaşımı (yükseklik alanı, mesafe alanı) dağ/kıyı/nehir gibi şeklin kendisi doğal olan şeyler için
  parçalar arasındaki dikişi ortadan kaldırır: her piksel dünya koordinatından hesaplandığı için parça sınırı yoktur.

Bize çıkarımı:
- Bugünkü hatalar (köşelerin üst üste binmesi, dağın bir yerde kesilmesi) "parça bazlı" üretimin sonucu: her kenar parçası kendi başına, komşusunu bilmeden çiziliyor.
- İki aile gerekir: (a) ayrık malzemeler (zemin türleri, yol/kaldırım, su kıyısı) için **köşe/kenar sahipliği kuralı olan dual-grid + öncelik**;
  (b) şekli sürekli olan şeyler (dağ, kıyı, nehir) için **dünya koordinatından boyayan sürekli alan** ve parçaların (chunk) taşma payıyla çizilmesi.
- Her malzeme çifti için "üst üste biniyor mu / boşluk var mı" testi piksel düzeyinde otomatik yazılabilir.

## 3. Asset yönetimi ve doğrulama

- Unreal: **Data Validation** eklentisi, varlıkları betiklenmiş kurallarla doğrular (adlandırma, döngüsel bağımlılık vb.); metadata anahtar/değer
  etiketleriyle tutulur ve **Asset Registry** etiketleri sayesinde varlıkları yüklemeden filtrelenebilir.
  ([Data Validation](https://dev.epicgames.com/documentation/unreal-engine/data-validation-in-unreal-engine), [Asset Metadata](https://dev.epicgames.com/documentation/unreal-engine/asset-metadata-in-unreal-engine))
- Unity: yerleşik asset boru hattı genişletilip içe aktarmadan önce **ad doğrulama** gibi adımlar eklenebilir
  ([InnoGames](https://blog.innogames.com/building-a-custom-asset-pipeline-for-a-unity-project/)); Unity Asset Manager tipli özel metadata alanları kullanır.
- Tiled: **zorunlu özellik denetimi yok**; doğrulama oyun kodunda yükleme anında yapılıyor
  ([Custom properties](https://doc.mapeditor.org/en/latest/manual/custom-properties/)). LDtk ise **tanım (definitions)** ile **örnek (instances)** ayrımı yapar:
  katman/varlık/tileset/enum şemaları ayrı, seviye verisi ayrı; kural tabanlı otomatik katmanların sonucu önceden hesaplanıp dosyaya yazılır, oyun kuralları yeniden çalıştırmaz.
  ([LDtk JSON overview](https://ldtk.io/docs/game-dev/json-overview/))
- Doğrulanmadı: Unity Addressables ve Godot kaynak sistemi ayrıntıları (arama sonuç vermedi).

Bize çıkarımı:
- LDtk modeli bize en yakın: **tanımlar** (asset şeması, katman tablosu, bağlantı kuralları, ışık tanımları) + **örnekler** (haritadaki yerleşim).
- Zorunlu alanlar (örneğin "iki yöne bakan görünüm") için doğrulayıcı hem arayüzde "Kaydet"i kapatır hem kodda `AssetRegistry.Save` içinde reddeder;
  yani tek bir doğrulayıcı, iki yol (arayüz + kod/CLI).

## 4. Işık

- Unity URP 2B: dört ışık türü (Sprite, Spot, Global, Freeform), falloff için iç/dış yarıçap ve "falloff strength", normal harita opsiyonel ve **pahalı**,
  karışım stilleri ışık dokusu sayısını artırır; piksel sanatı için piksel-mükemmel kamera önerilir. Işıklar ve gölgeler nesnelerden önce ayrı dokulara çizilir.
  ([Light 2D](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@14.0/manual/Lights-2D-intro.html), [özellikler](https://docs.unity3d.com/Manual/urp/2DLightProperties.html), [blend modları](https://docs.unity3d.com/Manual/urp/2d-light-blend-modes.html))
- Godot: ışık bir **doku**dur (boyut = ışığın boyutu, farklı falloff için gradyan dokusu); gölgeler occluder'lardan üretilen mesafe alanından; piksel sanatı için
  "filtre yok" en hızlı ve uygun. ([Godot 2D lights](https://docs.godotengine.org/en/stable/tutorials/2d/2d_lights_and_shadows.html))
- Ortak desen: ışığı ayrı bir tampona topla (additive), sonra sahneyle birleştir (multiply/screen). Cone (far) = yön + açı + gradyan.

Bize çıkarımı (bizim sentezimiz, kaynak yok): bugünkü kodda ışıklar `Glow()` çağrılarıyla elle serpiştirilmiş (sokak lambası, far, pencere, tabela).
Işık motoru: **ışık tanımı** (tür, kaynak noktası, renk, çekirdek yarıçapı, dış parlama, kesilme biçimi, zaman çizelgesi) asset'in parçası olur;
çalışma zamanında bir **ışık tamponu** (yarım çözünürlük) statik ışıklar için gece adımında bir kez, dinamik ışıklar (farlar) her karede eklenir;
piksel görünümü korumak için gradyan 4–6 basamağa nicelenir.

## 5. Harita üretimi → dosyaya yazma → düzenleme

- Tohumdan deterministik üretip **bir kez kaydetme** modeli yaygın (chunk dosyaları; JSON ya da ikili; ikili 3–5× küçük ve hızlı yüklenir; bölge dışına çıkan
  chunk'lar diske yazılabilir). Karşı görüş: "prosedürel olmanın anlamı tohumla yeniden üretebilmek". Aradaki gerilim: **delta mı, tam kayıt mı**.
  ([Linefire procgen](https://pkg.go.dev/github.com/crgimenes/linefire@v0.0.12/procgen), [Hytopia harita sıkıştırma](https://awesome.ecosyste.ms/projects/github.com%2Fweb3dev1337%2Fhytopia-map-compression), [bellek yönetimi rehberi](https://app.studyraid.com/en/read/73607/3524219/managing-memory-for-large-scale-maps))
- Chunk önbelleği: sadece değişen chunk "dirty" işaretlenir, yalnızca o yeniden kurulur; bir düzenleme tek chunk'ı kirletmeli (test edilebilir).
  ([game-toolkit-gfx](https://docs.rs/crate/game-toolkit-gfx/latest/source/src/tilemap.rs), [bevy_entitiles](https://docs.rs/crate/bevy_entitiles/0.11.0/source/src/render/chunk.rs))
- Düzenleyici: **komut deseni** ile geri al/yinele (komut = yap + geri al mantığı, yönetici = geri al/yinele yığınları, yeni eylemde yinele yığını silinir;
  geri alırken imleç/yakınlaştırma durumunu da geri yüklemek iyi). ([Unity komut deseni](https://learn.unity.com/tutorial/use-the-command-pattern-for-flexible-and-extensible-game-systems), [Kodeco](https://kodeco.com/3067863-implementing-the-command-pattern-in-unity/page/3?page=1))
- Doğrulanmadı: şehir kurma oyunlarında "düzenleme modu = simülasyon donuk" ayrıntıları (arama sonuç vermedi); bizdeki karşılığı basit: düzenleme modunda
  `CityFlow.Step`/yaya/araç çizimi/ışık hesabı **hiç çalışmaz**.

## 6. Sonuç: yeniden tasarım için ilkeler

1. **Önce veri, sonra çizim**: harita bir *model* (ızgaralar + grafikler + örnekler) olarak üretilir, doğrulanır, dosyaya yazılır; çizim modeli okur.
2. **Kurallar çalışma anında sorgulanmaz, başlangıçta derlenir** (katman tablosu, bağlantı tabloları, sıralama anahtarları).
3. **Sürekli şekiller dünya koordinatından boyanır**, ayrık malzemeler köşe sahipliği kurallı bağlantı üreticisinden geçer.
4. **Tek doğrulayıcı, iki kapı**: arayüz ve kod aynı kuralları uygular.
5. **Her şey otomatik denenir**: üretim, düzenleme (rastgele işlem dizileri), geri al, kayıt/yükleme, sıralama, bağlantı dikişleri.
