# 03 – İlerleme günlüğü

Kurallar: her adım bitince burada işaretlenir; token bittiğinde/oturum değiştiğinde **buradan** devam edilir (bkz. "Nereden devam" bölümü).
Commit: küçük düzeltmeler için ayrı commit atılmaz; her aşama (veya anlamlı bir parça) bitince bir commit.

## Nereden devam

Aşama **3 bitti** (AssetDef/Registry/Validator/Builtins + CLI + testler). Sıradaki: **aşama 4 – Asset Manager arayüzü** (ana uygulamada, "Geliştirici modu" açıkken, piksel arayüz stilinde: kategori ağacı, liste/arama, ayrıntı + düzenleme formu, eksik alan göstergesi ve Kaydet'in kapanması, önizleme, PNG ekleme, silme/geri getirme).
Önce bakılacak: `src/Shared/Gfx/PixelUi.cs` (piksel arayüz kiti), `src/App/HomePage.cs` + `src/Office/View/FloorView.Menu.cs` (menüye giriş), `src/App/StationPage.cs` (sayfa örneği). Önizleme için `WorldArt.GetSprite`/`MakeProp`/`MakeBuilding` kullanılabilir (tarif asset'leri `legacy.<tablo>.<tür>` anahtarıyla).
Hızlı komutlar: `powershell -File tools/dev/floorcheck.ps1` (testler), `tools/dev/build.ps1` (derleme), `tools/dev/shot.ps1` (ekran görüntüsü), `python tools/dev/missing-turkish.py` (Türkçesi eksik metinler).

## Yapılacaklar

- [x] 0 Hazırlık: taban commit (mevcut çalışma), test düzeneği betikleri repoya (`tools/dev/`, `tests/FloorCheck.cs`), docs/rework
- [x] 1 Klasörleme ve parçalama (davranış değişmeden)
- [x] 2 Katman sistemi (LayerTable, DepthSorter, sıralama testleri) – statik sıra önbelleği (chunk'a pişirme) aşama 5/6'da, ölçüm gerekirse
- [x] 3 Asset modeli, kayıt, doğrulayıcı, kod/CLI erişimi (121 hazır asset kayıtta; PropBox/TreeBox/CarBox kayıttan okuyor)
- [ ] 4 Asset Manager arayüzü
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
