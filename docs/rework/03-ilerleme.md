# 03 – İlerleme günlüğü

Kurallar: her adım bitince burada işaretlenir; token bittiğinde/oturum değiştiğinde **buradan** devam edilir (bkz. "Nereden devam" bölümü).
Commit: küçük düzeltmeler için ayrı commit atılmaz; her aşama (veya anlamlı bir parça) bitince bir commit.

## Nereden devam

**5a bitti** (commit'li): harita modeli + kavşaklar + direkler + doğrulayıcı + testler (`tests/MapTests.cs`). Sıradaki: **5b – arazi halkası**. Plan: (1) `src/City/Gen/Terrain.cs` (pure): `TerrainModel` = haritanın kuzey/batı/doğu dışındaki yükseklik alanı, kaba örnekleme (6 px'te bir) + `short[]`; harita kenarında sabit uçurum yüksekliği, uzaklaştıkça tepeler, güneyde (kıyı) alçalıp denize iner (kesik yok); yükseklik = tek global fonksiyon (dünya koordinatından), dikiş yok. (2) `WorldMountain.PaintTerrain`'i dünya-koordinatlı chunk boyamaya çevir (chunk = 12×12 karelik bölge, taşma payı, komşu yükseklikler gradyan için), chunk sprite'ları Backdrop katmanında derinliğe göre; eski `MakeEdgeWall`/`MakeMountain`/`AddEdges`/`AddMountains` kalkar. (3) Tünel ağızları `MapModel`de yol uçlarından (Junction/Street ucu) türetilir ve uçurum yüzüne boyanır (`PaintTunnel`). (4) Testler: yükseklik sürekliliği (komşu chunk sınırında fark 0), harita kenarında uçurum yüksekliği sabit, her yol ucunda tünel, kıyıda yükseklik 0'a iner, boş/kesik tarayıcı (tüm kenar boyunca görünür alan şeffaf delik yok).
Hızlı komutlar: `powershell -File tools/dev/floorcheck.ps1` (testler), `tools/dev/build.ps1`, `tools/dev/shot.ps1`, `tools/dev/assetui.ps1`.

## Yapılacaklar

- [x] 0 Hazırlık: taban commit (mevcut çalışma), test düzeneği betikleri repoya (`tools/dev/`, `tests/FloorCheck.cs`), docs/rework
- [x] 1 Klasörleme ve parçalama (davranış değişmeden)
- [x] 2 Katman sistemi (LayerTable, DepthSorter, sıralama testleri) – statik sıra önbelleği (chunk'a pişirme) aşama 5/6'da, ölçüm gerekirse
- [x] 3 Asset modeli, kayıt, doğrulayıcı, kod/CLI erişimi (121 hazır asset kayıtta; PropBox/TreeBox/CarBox kayıttan okuyor)
- [x] 4 Asset Manager arayüzü (Geliştirici modunda; `AssetEditSession` ortak mantık)
- [ ] 5 Harita modeli, üretici, pişirme (.map), doğrulayıcı
  - [x] 5a MapModel (zemin ızgarası + kavşaklar + direkler), MapGenerator, MapValidator; trafik ışığı direkleri kavşaklardan türetilir (harita dışı direk hatası çözüldü)
  - [ ] 5b arazi halkası: tek yükseklik alanı (kuzey/batı/doğu), chunk chunk boyama, tünel ağızları yol uçlarından; duvar parçaları ve tepe spritelerinin kaldırılması
  - [ ] 5c `.map` dosyası (ikili): zemin + kavşak + arazi yükseklikleri, sürüm başlığı, yeniden üretme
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
