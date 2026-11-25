# 02 – Mimari plan (taslak, onay bekliyor)

Durum: **taslak**. Kullanıcının cevapları alınmadan koda başlanmayacak. Cevaplar gelince bu dosya güncellenir, değişen kararlar
"Karar günlüğü" bölümüne yazılır.

## 1. Bugünkü sorunların kökü (kod okuyarak)

| Belirti (ekran görüntüsü) | Kök neden | Kalıcı çözüm |
| --- | --- | --- |
| Nesneler birbirinin önünde/arkasında yanlış | `WorldArt*.cs` içinde ~40 yerde elle yazılmış tek sayılık `Item.Key` (`i + j + 0.45` …). Uzun nesneler (bina, tramvay, köprü, dağ duvarı) için tek nokta anahtarı yapısal olarak yanlış; her düzeltme başka bir yeri bozuyor. | Katman tablosu + her asset'te ayak izi/sıralama kipi + uzun nesneler için dilim; sıra başlangıçta derlenir, karede yalnız dinamik nesneler yerleştirilir. |
| Haritanın sağ üst köşesinde köşeler üst üste binmiş | Dağ duvarı kenar başına bağımsız 9 karelik parçalar; köşeler iki kenarın parçalarıyla ayrı ayrı çiziliyor, birbirini bilmiyor. | Dağ = tek bir dünya yükseklik alanı (halka), chunk'lar taşma payıyla boyanır; kenar parçası kavramı yok. |
| Haritada olmaması gereken yerde trafik ışığı | `AddLights` her (sokak, sokak) çifti için köşe direği koyuyor; kavşağın var olup olmadığına/harita içinde olup olmadığına bakmıyor. | Işıklar kavşak grafiğinden **üretilir** (kavşak yoksa ışık yok); doğrulayıcı "ışık = geçerli kavşağın köşesi" kuralını sınar. |
| Dağ bir yerde kesilmiş, arkası bozuk | Duvar parçaları `k <= 11` gibi sabit aralıkla çiziliyor, dağ tepeleri yalnızca belli noktalarda; sonda "kapak" yok. | Yükseklik alanı kıyıya doğru kendiliğinden alçalır (deniz seviyesi), kesme yok. |
| Diğer köşelerde dağların arkası boş | Tepe yerleri elle seçilmiş iki sıra; arkası için sıra yok. | Halka yükseklik alanı, haritanın ötesinde yeterli derinliğe kadar bir kez üretilir (görüş sınırına göre). |
| Kod büyük partial sınıflarda (WorldArt 764, FloorView 1790 satır …) | Ayrım yok: zemin, sprite önbelleği, sıralama, ışık, kenar işleri aynı sınıfta. | Klasör/sorumluluk ayrımı (aşağıda). |

## 2. Hedef mimari (modüller)

Kök: `src/City/` (şehir dünyası). Ofis (`src/Ui/Floor*`, `src/World/Crowd*`, `FloorPlan`) şimdilik yerinde kalır; asset manager sonradan ofis varlıklarını da kapsayabilir (soru S3).

```
src/City/
  Model/        harita modeli: ızgaralar (zemin, yükseklik, bölge), yol grafiği, kavşaklar, lotlar, yerleşim örnekleri; saf veri, çizim yok
  Gen/          harita üreticisi (tohum -> Model): yollar, geçitler, ışıklar, lotlar, dağ halkası; Validate (kurallar)
  Bake/         Model <-> dosya (ikili), sürüm/özet kontrolü, chunk önbellek dosyaları
  Assets/       AssetDef (şema), AssetRegistry, AssetValidator, kategori ağacı, kod API'si (+ CLI), asset dosyaları
  Layers/       LayerTable (ad, sıra, SortMode, grup/bileşik kuralları, özel durumlar) -> başlangıçta derlenen RenderPlan
  Connect/      Texture Connection Generator: bağlantı kuralları, dual-grid + öncelik + köşe sahipliği, sürekli alan boyama
  Painters/     piksel boyayıcılar (arazi/yükseklik alanı, ışın sprite, bina, araç, bitki ...) – "tarif" asset'lerinin kodu
  Render/       sahne çizimi: chunk bitmap önbelleği, dinamik nesne yerleştirme, yakınlaştırma, ışık geçişi
  Light/        ışık tanımları, ışık dokuları (nicelenmiş gradyan), ışık tamponu, far/koni
  Sim/          trafik, yaya, tramvay, plaj yaşamı (bugünkü CityFlow*, CityBeach, CarPath); düzenleme modunda çalışmaz
  Editing/      düzenleme modu: araçlar, komut yığını (geri al/yinele), doğrulama, "kirli chunk" bildirimi
  Tools/        Asset Manager arayüzü (WinForms, piksel arayüz stili), harita denetçisi
tests/          saf mantık testleri (Mono ile de koşar) + otomatik deney takımları (fuzz) + piksel dikiş testleri
docs/rework/    bu belgeler
```

Kurallar: her klasörün kısa bir `README.md`'si olur (ne girer, ne girmez); bir dosyada tek sorumluluk; 400 satırı aşan dosya bölünür;
`AGENTS.md` "Repository map" bölümü her adımda güncellenir.

## 3. Asset Manager

**Model (LDtk'deki tanım/örnek ayrımı gibi):**
- `AssetDef`: `Id` (kararlı, `kategori.altgrup.ad`), `Name`, `Category`/`SubCategory` (ağaç), `Source` (tarif/PNG, S1), `Views` (yönlere göre görünüm),
  `Footprint` (kapladığı hücreler), `Anchor` (taban noktası), `Layer` (katman tablosundaki ad), `SortMode`, `Connection` (bağlantı kümesi/maske kuralı, varsa),
  `Lights` (ışık tanımları, asset-yerel koordinat), `Variants`, `Tags`, `Params` (renk/boyut/tohum gibi düzenlenebilir parametreler).
- Kategoriler (başlangıç önerisi, S2'de netleşecek): Zemin (çim, toprak, kum, kaya, su, deniz) · Yol (asfalt, kaldırım, yaya geçidi, ray) · Bina (konut, ofis, kamu, özel, inşaat) ·
  Bina parçası (pencere, kapı, çatı, tabela) · Araç (otomobil, ticari, ağır, raylı) · Canlı (yaya, çalışan, kedi) · Bitki (ağaç, çalı, çiçek) · Dekor/eşya (sokak lambası, bank, çit, işaret) ·
  Dağ/Arazi · Köprü/Yapı (köprü, tünel, üst geçit) · Işık · Efekt (hava, parıltı) · Ofis mobilyası (S3).
- **Zorunlu alanlar** (doğrulayıcı): kimlik/kategori/katman; ayak izi; çapa; **iki yöne bakan görünüm** (S3: hangi ikisi); varsa bağlantı kümesi tam; ışık varsa tam tanım;
  önizleme üretilebiliyor; parametreler sınırlar içinde. Eksikse **Kaydet kapalı** (arayüz) ve `AssetRegistry.Save` hata döner (kod/CLI) – tek doğrulayıcı.
- İşlemler: görüntüle, filtrele (kategori, etiket, eksik alan), düzenle, çoğalt, sil (kullanan yerleşim varsa uyarı/engel), yeni ekle, içe/dışa aktar.
- Kod erişimi: C# `AssetRegistry` API'si + `claude-together assets list|show|validate|add|set|delete --json` komutları. Ben (yardımcı) bu kapıdan, aynı kurallarla çalışırım.

## 4. Katmanlar (render planı)

- `LayerTable` bir dosya (`layers.json`): sıralı katmanlar (örn. `ground`, `ground-decal`, `water`, `road-marks`, `terrain-back`, `static-object`, `dynamic-object`, `overhead`, `light`, `ui`),
  her katman için `SortMode` (`None` sabit sıra | `Painter` ayak izine göre | `Topological` ikili ilişki | `Slices` dilimli), **bileşik (compound) kuralı**
  ("şu asset'ler tek nesne sayılır, birlikte sıralanır"), **özel durumlar** ("tramvay iki yarım", "köprü: arka/ön iki katman", "tünel ağzı: harita kenarına kırpılır").
- Program başlarken derlenir: her asset örneği için tam sayı bir `Order` ve önceden seçilmiş sıralama işlevi; karede sorgu yok.
- Statik taraf (zemin, bina, dağ, bitki, sabit dekor): sırası harita yüklenirken/kirli chunk'ta hesaplanır, chunk bitmap'ine pişer. Dinamik taraf (araç, yaya, tramvay, bulut gölgesi…):
  her karede küçük bir liste, statik sıraya yerleştirilir (kaydırılmış anahtar + ayak izi örtüşme testi; döngü olursa dilimlenmiş asset'in dilimi kullanılır).

## 5. Texture Connection Generator

- Girdi: harita ızgarası (hücre = malzeme) + her malzemenin `Connection` tanımı (öncelik, birleştiği malzemeler, maske kuralı).
- İki mod: **ayrık** (dual-grid, 4 köşe → 15/16 durum; belirsiz köşelerde öncelikle çözüm; köşe/kenar sahipliği: her ortak kenar ve köşeyi tam olarak bir malzeme çizer) ve
  **sürekli** (dünya koordinatından boyayan alan: dağ, kıyı, nehir; chunk'lar taşma payıyla boyanır, dikiş olmaz).
- Çıktı: chunk başına pişmiş bitmap + "hangi hücre hangi parçayı kullandı" tablosu.
- Otomatik deney: her malzeme çifti × 4 yön × komşu düzenleri için piksel testi (üst üste binme = aynı piksele iki sahip, boşluk = sahipsiz piksel → sıfır olmalı).

## 6. Harita üretimi, dosya ve düzenleme

- `Gen`: yollar (ızgara + yürüyüş sokakları + geniş cadde), **kavşaklardan** yaya geçidi ve ışık üretimi, lot düzeni, dağ halkası yükseklik alanı, kıyı/deniz/nehir, tünel ağızları (yolun harita kenarına çıktığı yerde, dağ yüzünde).
- `Validate`: yol ağı bağlı mı; her kavşakta ışık/geçit kuralları; ışık = geçerli kavşak köşesi ve harita içi; bina ayak izleri çakışmıyor ve lot içinde; her kapıdan yola yol var; tünel ağzı yol ucunda;
  dağ halkasında boşluk/kesik yok; her asset kimliği kayıtlı; her yerleşimin katmanı geçerli.
- `Bake`: tek seferde üretim → `%APPDATA%\claude-together\maps\<tohum>.map` (ikili, sürüm + üretici özeti + asset kayıt özeti başlıkta; uyuşmazsa yeniden üretir).
  Çalışma zamanı dosyayı okur, ağır hesap yok. Düzenlemeler (S4) kullanıcı farkı olarak ya da tam harita olarak saklanır.
- **Düzenleme modu**: girince simülasyon (araç, yaya, tramvay, plaj, hava) **durur ve gizlenir**, hesap yapılmaz; araçlar: seç, taşı, döndür, sil, kopyala/yapıştır, değiştir (başka asset), yeni yerleştir (paletten),
  çoklu seçim; her eylem komut nesnesi (geri al/yinele); her eylem `Validate` kurallarından geçer (ayak izi, çakışma, kapı erişimi, yol bağlantısı); yalnız etkilenen chunk kirlenir ve yeniden pişer.

## 7. Işık motoru

- `LightDef` (asset içinde): tür (nokta, koni/far, dikdörtgen alan, sprite maskesi), **kaynak noktası** (asset-yerel), renk, çekirdek yarıçapı (tam parlak), dış parlama yarıçapı ve eğrisi,
  yön/açı (koni), yumuşaklık (nicelenmiş basamak sayısı), zaman çizelgesi (yalnız gece / karanlıkta / her zaman), titreme, katman (asset'in üstüne/altına).
- Çalışma: ışık tamponu (yarım çözünürlük), statik ışıklar gece adımında chunk başına bir kez, farlar/tramvay lambası her karede; birleştirme: karanlık çarpma + ışık additive; gündüz ışık geçişi atlanır.
- Asset Manager'da ışık düzenlenir ve **canlı önizleme** (gündüz/akşam/gece) gösterilir.

## 8. Test stratejisi (otomatik, uç durumlara kadar)

1. **Doğrulayıcı testleri**: kasıtlı bozuk asset/harita üretip her kuralın reddettiğini sına.
2. **Üretici**: 200+ tohum × (boyut/tür kombinasyonları): `Validate` her zaman temiz; deterministik (aynı tohum = aynı özet).
3. **Kayıt/yükleme**: bake → yükle → eşit; bozuk/eski sürüm dosyası güvenle yeniden üretir; kısmi yazma (kesinti) ele alınır.
4. **Düzenleme fuzz**: binlerce rastgele işlem (yerleştir, sil, taşı, döndür, kopyala-yapıştır, değiştir, uzak/ardışık/üst üste, geçersiz yerler, çoklu seçim, geri al/yinele) → her adımdan sonra değişmezler (çakışma yok, kapı erişimi, yol bağlantısı),
   tüm geri almalar = ilk durum (özet eşit), yalnız beklenen chunk'lar kirli.
5. **Sıralama**: rastgele sahneler için hızlı sıralayıcı ile topolojik "oracle" karşılaştırması; bilinen örtüşen çiftlerde ters sıra = 0.
6. **Bağlantı**: malzeme çiftleri için piksel testi (üst üste binme/boşluk = 0); dağ halkasında yırtık/kesik tarayıcısı (kenarlarda şeffaf delik, sınırda yükseklik süreksizliği).
7. **Görüntü**: sabit tohumlarda ekran görüntüsü özetleri (istenmeyen değişiklik yakalama) + elle bakılacak kare setleri.
8. **Performans bütçesi**: kare süresi, chunk yeniden pişirme süresi, bellek; düzenleme modunda simülasyon süresi = 0 doğrulaması.
9. Mevcut `tests/*.cs` yeşil kalır; her adımda `runfloor.ps1`/`tests/run.sh` koşulur.

## 9. Aşamalar (sıra önerisi; her aşama sonunda uygulama çalışır, testler yeşil)

| # | Aşama | Çıktı |
| - | ----- | ----- |
| 0 | Hazırlık | Mevcut çalışmanın taban commit'i; docs/rework; test düzeneğinin betik halinde repoya alınması |
| 1 | Klasörleme ve parçalama | Davranış değişmeden `src/City/*` düzeni, büyük dosyaların bölünmesi, README'ler |
| 2 | Katman sistemi | `LayerTable`, derlenmiş `RenderPlan`; `Item.Key` elle anahtarlarının kaldırılması; sıralama testleri |
| 3 | Asset modeli + kayıt + doğrulayıcı + kod/CLI | mevcut sprite'ların "tarif asset" olarak kayda alınması (kategori kategori) |
| 4 | Asset Manager arayüzü | görüntüle/düzenle/sil/ekle, zorunlu alan denetimi, önizleme |
| 5 | Harita modeli + üretici + pişirme | yol/kavşak/geçit/ışık üretimi, dağ halkası yükseklik alanı, `.map` dosyası, doğrulayıcı |
| 6 | Texture Connection Generator | zemin/yol/su/kaya bağlantıları, dikiş testleri; dağ boyayıcısının chunk'lara taşınması |
| 7 | Düzenleme modu | araçlar, komut yığını, kirli chunk, fuzz testleri |
| 8 | Işık motoru | `LightDef`, ışık tamponu, far/koni, Asset Manager'da ışık düzenleme |
| 9 | Cilalama | performans, belgeler, AGENTS.md, ekran görüntüleri |

Not: 5. aşamadaki dağ/harita işi, 6'daki bağlantı üreticisine bağımlı olduğundan önce harita modeli (yükseklik alanı + kavşak grafiği) yazılır, boyama 6'da bağlanır.

## 10. Riskler

- Büyük değişiklik: sprite önbelleği, anahtarlar ve ekran görüntüleri bir arada değişecek → her aşamada eski görünümle kıyaslama (ekran görüntüsü özetleri) ve küçük adımlar.
- C# 5 / csc kısıtı: yeni kütüphane yok, PNG/JSON için yerleşik sınıflar (`System.Drawing`, `System.Web.Extensions`) yeter.
- "Resim dosyası yok, üçüncü taraf sanat yok" kuralı (AGENTS.md): asset manager PNG kullanacaksa bu kural değişir → S1.
- Ağ kodu yok kuralı aynen geçerli.

## 11. Açık sorular

S1–S5 ve S6–S7 cevaplandı (aşağıdaki karar günlüğü). Kalan ayrıntılar ilgili aşamada kararlaştırılır ve günlüğe yazılır:
- asset dosyalarının yeri (öneri: depodaki `assets/city/*.asset.json` + exe içine kaynak olarak gömülü + kullanıcı katmanı `%APPDATA%/claude-together/assets/`; PNG'ler yanlarında) → aşama 3
- bina yerleşim ızgarası (lot 5×5 mi, serbest hücre mi) ayrıntıları → aşama 5/7

## Karar günlüğü

Tarih 2026-11-26, kullanıcı cevapları:

| # | Karar |
| - | ----- |
| K1 | **Asset kaynağı = karışık.** Her asset `tarif` (kodla boyama + parametre) ya da `PNG` olabilir. Mevcutlar tarif kalır; yeni eklenenler PNG olabilir. Sonuç: AGENTS.md'deki "resim dosyası yok" kuralı gevşer – kural: *depo içindeki hazır sanat kodla boyanır, kullanıcının eklediği asset'ler PNG olabilir*; AGENTS.md aşama 3'te güncellenir. |
| K2 | **İki yön kuralı:** kameranın gördüğü iki yön (+i ve +j'ye bakan) zorunlu; diğer iki yön bunların yansıması sayılır (gerekirse ayrıca tanımlanır). **Kapsam:** ilk aşamada yalnız şehir varlıkları; ofis mobilyası/çalışanlar sonra. |
| K3 | **Harita dosyası:** tam kayıt, tohum başına bir dosya (`maps/<tohum>.map`); düzenlemeler aynı dosyaya işlenir. "Yeni harita yap" yeni tohumla yeni dosya açar, eskisi silinmez. |
| K4 | **Düzenleme kapsamı (hepsi):** bina ve lot düzeni; ağaç/çalı/dekor/eşya; yollar ve kavşaklar (ışık ve geçit otomatik yeniden üretilir); arazi ve dağlar (yükseklik fırçası). |
| K5 | **Asset Manager ana uygulamanın içinde** (piksel arayüz stili, yalnız "Geliştirici modu" açıkken görünür); ayrıca kod/CLI erişimi. |
| K6 | **Işık stili asset başına seçilebilir** (basamaklı piksel / yumuşak); varsayılan basamaklı. |
| K7 | **Çalışma düzeni:** aşama aşama, her aşamada uygulama çalışır, testler yeşil; şehir görünümü yeni üretici gelene kadar büyük ölçüde aynı kalır. |
| K8 | **Kategoriler:** plandaki başlangıç listesiyle başla, Asset Manager'dan genişlet. |
| K9 | Commit: aşama/anlamlı parça bitince; küçük düzeltme başına commit yok. Taban commit (mevcut çalışma) hemen atılır. Çalışma notları `docs/rework/` altında tutulur, token bitince `03-ilerleme.md` "Nereden devam"dan sürülür. |
