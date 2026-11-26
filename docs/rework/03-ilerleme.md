# 03 – İlerleme günlüğü

Kurallar: her adım bitince burada işaretlenir; token bittiğinde/oturum değiştiğinde **buradan** devam edilir (bkz. "Nereden devam" bölümü).
Commit: küçük düzeltmeler için ayrı commit atılmaz; her aşama (veya anlamlı bir parça) bitince bir commit.

## Nereden devam

**5a, 5b, 5c bitti**: harita modeli, arazi halkası (tek yükseklik alanı, chunk boyama, tünel ağızları) ve `.map` dosyası (`src/City/Bake`). Sıradaki: **aşama 6 – Texture Connection Generator**. Plan: (1) ayrık malzemeler (yol/kaldırım/çim/su/kum…) için köşe sahipliği (dual-grid ya da öncelik tablosu): iki karenin kesiştiği köşede hangi malzemenin çizileceği kuralla belirlenir, çakışma ve boşluk kalmaz; (2) `WorldGround` chunk boyama bu kuralı kullanır; (3) testler: her köşede tek sahip, simetri, boşluk/çakışma yok, rastgele haritalarda. İsteğe bağlı: arazi chunk'larını `GetReady` listesine ekleyip sprite belirmesini azalt.
Hızlı komutlar: `powershell -File tools/dev/floorcheck.ps1` (testler), `tools/dev/build.ps1`, `tools/dev/shot.ps1`, `tools/dev/assetui.ps1`.

## Yapılacaklar

- [x] 0 Hazırlık: taban commit (mevcut çalışma), test düzeneği betikleri repoya (`tools/dev/`, `tests/FloorCheck.cs`), docs/rework
- [x] 1 Klasörleme ve parçalama (davranış değişmeden)
- [x] 2 Katman sistemi (LayerTable, DepthSorter, sıralama testleri) – statik sıra önbelleği (chunk'a pişirme) aşama 5/6'da, ölçüm gerekirse
- [x] 3 Asset modeli, kayıt, doğrulayıcı, kod/CLI erişimi (121 hazır asset kayıtta; PropBox/TreeBox/CarBox kayıttan okuyor)
- [x] 4 Asset Manager arayüzü (Geliştirici modunda; `AssetEditSession` ortak mantık)
- [x] 5 Harita modeli, üretici, pişirme (.map), doğrulayıcı
  - [x] 5a MapModel (zemin ızgarası + kavşaklar + direkler), MapGenerator, MapValidator; trafik ışığı direkleri kavşaklardan türetilir (harita dışı direk hatası çözüldü)
  - [x] 5b arazi halkası: tek yükseklik alanı (kuzey/batı/doğu), chunk chunk boyama, tünel ağızları yol uçlarından; duvar parçaları ve tepe spritelerinin kaldırılması
  - [x] 5c `.map` dosyası (ikili): zemin + parseller + kavşak + arazi, sürüm başlığı, CRC, bozuksa yeniden üretme
- [ ] 6 Texture Connection Generator + dağ halkası chunk boyama
- [ ] 7 Düzenleme modu (araçlar, geri al/yinele, fuzz)
- [ ] 8 Işık motoru
- [ ] 9 Cilalama, belgeler

## Yapılanlar

- 2026-11-26: araştırma (`01-arastirma.md`), kök neden analizi ve mimari taslak (`02-mimari-plan.md`).
- 2026-11-26: kullanıcı kararları K1–K9 alındı; dev betikleri repoya taşındı (`tools/dev/build.ps1`, `floorcheck.ps1`, `shot.ps1`, `tests/FloorCheck.cs`); `floorcheck.ps1` ALL PASS.
- 2026-11-26: aşama 1: dosyalar `src/Office|City|Shared|App` altına taşındı (git mv, davranış aynı); `tests/sources.txt` ile test kaynak listesi; WorldArt, City, FloorView, FloorArt, Npcs/Crowd, WorldBuildings, WorldNature bölüm bölüm parçalandı; her klasöre README; AGENTS.md ve README güncellendi. Testler ALL PASS, derleme tamam.
- 2026-11-26: aşama 2: `src/City/Layers` (RenderLayer/LayerTable/Box3/SortItem/DepthSorter), `WorldArt.Items.cs` (Item, Mk/MkBox/MkAt, PropBox, CarBox), 36 emit yeri dönüştürüldü, `InFrontOf` ve elle anahtarlar kaldırıldı; `tests/LayerTests.cs` (tablo, katmanlar, bina yüzü, köprü altı, tramvay/araç, rastgele sahneler, karıştırma, hız). ALL PASS; ekran görüntüleri (itfaiye, köprü) doğru sırada.
- 2026-11-26: aşama 3: `src/City/Assets/` (AssetTypes, AssetCategories, AssetValidator, AssetRegistry, AssetBuiltins), `src/Cli.Assets.cs` (assets komutları), Paths.AssetsDir, 67 yeni Türkçe metin, `tests/AssetTests.cs` (doğrulayıcı kuralları, legacy mantığı, PNG içe aktarma, silme/geri getirme, kategoriler, bozuk dosya, 600 rastgele değişiklik + yeniden başlatma eşitliği). Yan ürünler: `tools/dev/missing-turkish.py`; JSON dizileri `object[]` olarak gelir (AssetDef.Items).
- 2026-11-26: aşama 4: `src/App/AssetManagerForm.cs` (PicturePanel + form), `src/City/Assets/AssetEditing.cs` (AssetEditing.Apply/Read + AssetEditSession), `src/City/Render/WorldArt.Preview.cs` (AssetPicture), Geliştirici modu ayarı + menü girişleri, 65 Türkçe metin, `tests/AssetTests.cs` oturum testleri (3000 rastgele düzenleme: CanSave ise kayıt kabul eder), `tools/dev/assetui.ps1`. CLI ve pencere aynı `AssetEditing.Apply`'ı kullanır.
- 2026-11-26: aşama 5a: `src/City/Gen/` (MapModel, MapGenerator, MapValidator, README), `City.GroundAt` modelden okur (`GroundAtRaw` kuraldan), `CityMap.Stamp`, `AddLights` kavşak direklerini modelden alır, `tests/MapTests.cs` (40 harita: model = kural, doğrulayıcı, deterministik, direkler harita içinde, negatif testler), `tests/FloorCheck.cs` kontrol sayısını yazar (292).
- 2026-11-26: aşama 5b: `src/City/Gen/Terrain.cs` (TerrainModel: tek yükseklik alanı, uçurum, tepeler, güneyde denize iniş, tünel ağızları), `WorldMountain.cs` dünya-koordinatlı chunk boyayıcı (8x8 kare, piksel sanat: dither, çim/toprak/kaya, katmanlı uçurum, çalı/çakıl/ağaç, tünel ağızları), `ItemKind.TerrainFront`, eski duvar/tepe sprite kodu kaldırıldı, `tests/MapTests.cs` arazi testleri.
- 2026-11-26: aşama 5c: `src/City/Bake/` (MapFile ikili biçim + CRC, MapStore tohum başına dosya, atomik yazma), `MapGenerator.Obtain` önce dosyayı okur, `City.AllLots/InstallLots`, `MapGenerator.RulesVersion`, `Paths.MapsDir`; testler: gidiş-dönüş eşitliği (5 harita), bozuk/kesik/yabancı dosya reddi + rastgele bozma (exception yok), bozuk dosyada yeniden üretim. ALL PASS (302).
