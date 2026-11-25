# 03 – İlerleme günlüğü

Kurallar: her adım bitince burada işaretlenir; token bittiğinde/oturum değiştiğinde **buradan** devam edilir (bkz. "Nereden devam" bölümü).
Commit: küçük düzeltmeler için ayrı commit atılmaz; her aşama (veya anlamlı bir parça) bitince bir commit.

## Nereden devam

Aşama: **0 tamamlanıyor** – araştırma + plan + kullanıcı kararları (K1–K9) yazıldı; dev betikleri `tools/dev/` altına alındı; taban commit atılacak.
Bir sonraki iş: aşama 1 (klasörleme ve parçalama, davranış değişmeden).
Hızlı komutlar: `powershell -File tools/dev/floorcheck.ps1` (testler), `tools/dev/build.ps1` (derleme), `tools/dev/shot.ps1` (ekran görüntüsü).

## Yapılacaklar

- [x] 0 Hazırlık: taban commit (mevcut çalışma), test düzeneği betikleri repoya (`tools/dev/`, `tests/FloorCheck.cs`), docs/rework
- [ ] 1 Klasörleme ve parçalama (davranış değişmeden)
- [ ] 2 Katman sistemi (LayerTable, RenderPlan, sıralama testleri)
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
