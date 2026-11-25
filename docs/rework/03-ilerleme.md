# 03 – İlerleme günlüğü

Kurallar: her adım bitince burada işaretlenir; token bittiğinde/oturum değiştiğinde **buradan** devam edilir (bkz. "Nereden devam" bölümü).
Commit: küçük düzeltmeler için ayrı commit atılmaz; her aşama (veya anlamlı bir parça) bitince bir commit.

## Nereden devam

Aşama **2 bitti** (katman tablosu + kutu tabanlı DepthSorter, tüm `new Item(key…)` yerleri `Mk*` ile kutulu hale geldi, testler yeşil). Sıradaki: **aşama 3 – asset modeli** (AssetDef, kategori ağacı, AssetRegistry, AssetValidator, kod/CLI erişimi; mevcut sprite'ların kayda alınması).
Aşama 3'ten önce karar verilecek: asset dosyalarının yeri (bkz. 02 plan §11), kategorilerin ilk doldurulması (`AssetCatalog` taslağı).
Hızlı komutlar: `powershell -File tools/dev/floorcheck.ps1` (testler), `tools/dev/build.ps1` (derleme), `tools/dev/shot.ps1` (ekran görüntüsü).

## Yapılacaklar

- [x] 0 Hazırlık: taban commit (mevcut çalışma), test düzeneği betikleri repoya (`tools/dev/`, `tests/FloorCheck.cs`), docs/rework
- [x] 1 Klasörleme ve parçalama (davranış değişmeden)
- [x] 2 Katman sistemi (LayerTable, DepthSorter, sıralama testleri) – statik sıra önbelleği (chunk'a pişirme) aşama 5/6'da, ölçüm gerekirse
- [ ] 3 Asset modeli, kayıt, doğrulayıcı, kod/CLI erişimi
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
