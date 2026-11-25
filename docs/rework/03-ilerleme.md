# 03 – İlerleme günlüğü

Kurallar: her adım bitince burada işaretlenir; token bittiğinde/oturum değiştiğinde **buradan** devam edilir (bkz. "Nereden devam" bölümü).
Commit: küçük düzeltmeler için ayrı commit atılmaz; her aşama (veya anlamlı bir parça) bitince bir commit.

## Nereden devam

Aşama **4 bitti** (asset yöneticisi penceresi, geliştirici modu, `AssetEditSession`, `tools/dev/assetui.ps1`). Sıradaki: **aşama 5 – harita modeli, üretici, pişirme**: `City.Model`'i veri modeline çevir (zemin/yükseklik ızgaraları, yol grafiği, kavşaklar, lotlar, yerleşim örnekleri), kavşaklardan yaya geçidi + trafik ışığı üret (kullanıcının gördüğü haritanın dışındaki ışık hatasının kaynağı), dağ halkasını tek yükseklik alanı olarak üret (kesik/boş arka sorunları), `.map` dosyası (ikili, sürüm başlığı) + doğrulayıcı + testler.
Başlamadan önce oku: `src/City/Model/City*.cs`, `CityMap.cs`, `src/City/Render/WorldGround.cs` (zemin chunk'ları), `WorldSky.cs` + `WorldMountain.cs` (dağlar), `WorldArt.Flow.cs` (`AddLights`).
Aşama 5 notu: ilk küçük adım olarak "kavşak grafiği" + ışıkların kavşaktan türetilmesi ve doğrulayıcı kuralı (ışık = geçerli kavşağın köşesi, harita içinde) yapılabilir; dağ halkası için global yükseklik fonksiyonu `WorldMountain.cs`'ten model katmanına taşınacak.
Hızlı komutlar: `powershell -File tools/dev/floorcheck.ps1` (testler), `tools/dev/build.ps1`, `tools/dev/shot.ps1`, `tools/dev/assetui.ps1`, `python tools/dev/missing-turkish.py <dosyalar>`.

## Yapılacaklar

- [x] 0 Hazırlık: taban commit (mevcut çalışma), test düzeneği betikleri repoya (`tools/dev/`, `tests/FloorCheck.cs`), docs/rework
- [x] 1 Klasörleme ve parçalama (davranış değişmeden)
- [x] 2 Katman sistemi (LayerTable, DepthSorter, sıralama testleri) – statik sıra önbelleği (chunk'a pişirme) aşama 5/6'da, ölçüm gerekirse
- [x] 3 Asset modeli, kayıt, doğrulayıcı, kod/CLI erişimi (121 hazır asset kayıtta; PropBox/TreeBox/CarBox kayıttan okuyor)
- [x] 4 Asset Manager arayüzü (Geliştirici modunda; `AssetEditSession` ortak mantık)
- [ ] 5 Harita modeli, üretici, pişirme (.map), doğrulayıcı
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
