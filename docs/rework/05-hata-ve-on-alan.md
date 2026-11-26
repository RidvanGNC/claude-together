# Ekran görüntülerindeki hatalar ve havalimanı ön alanı

Kullanıcı isteği (2026-11-27): sekiz ekran görüntüsündeki hataların kaynağı bulunacak, düzeltilecek ve görüntüyle doğrulanacak; havalimanı duvarı düz olacak (tünel ağzı yok); nehir kıyısına kaldırım taşı ve kısa bariyer; havalimanı ile şehir arasına 1x7 lotluk yeni bir ön alan.

## 1. Hataların kaynağı

| Görüntü | Belirti | Kaynak |
| --- | --- | --- |
| 1, 2 | Lamba, ağaç ve çalılar yaya köprüsünün içinden geçiyor | `City.Make` lot süslerini köprüden habersiz koyuyor (cadde kaldırımları j = 16 ve 21, merdivenlerin olduğu satırlar). Kutular iç içe geçince derinlik sıralayıcı karar veremiyor. |
| 3 | Araç doğu kenarında çimene gömülüyor, insanlar dağda yürüyor | Doğu uçurumunda tünel ağzı çizilmiyor (yüzü kameraya bakmıyor); kenar kırpması yalnız zemin çokgeni olduğu için harita dışındaki gövdelerin üst kısmı görünüyor. |
| 4 | Hastane çatısında kare kare saydam kutular | Pencere ve tabela parıltıları (`Halo`) eksene hizalı dikdörtgen; eğik duvardaki tabelanın kutusu çatıya taşıyor. |
| 5, 6, 7 | Araçların üstü çapraz bir çizgiyle kesiliyor | `ClipToMap` ekran uzayında zemin çokgeniyle kesiyor: kenara (ve havalimanı duvarına) yakın aracın yüksek pikselleri çokgenin dışına düşüp siliniyor. |
| 8 | Nehir kıyısında çimen ve kum doğrudan suya iniyor | `CityMap.BeachGround` kıyı karolarında yol/kaldırım üretmiyor, bariyer nesnesi yok. |

## 2. Çözüm kararları

1. **Kırpma 3B olur:** yalnız harita dışına taşan nesne kırpılır; kırpma bölgesi nesnenin harita içinde kalan kutusunun ekrana izdüşümüdür. Havalimanı kırpması kalkar (oraya araç girmiyor).
2. **Doğu tünelleri:** doğu kenarındaki her yolun ağzına, uçurum parçasının üstüne boyanan beton tünel başlığı.
3. **Köprü boşluğu:** yaya köprüsünün ayak izi (güverte ve iki merdiven, payıyla) ayrılır; oraya ağaç ve eşya konmaz, düzenleme modu da izin vermez.
4. **Parıltılar:** her parıltı duvarın eğimini taşır; sprite başına bir kez eğik biçimde hazırlanır.
5. **Nehir:** kıyı karoları (i = 56 ve 62) boydan boya kaldırım; suyun açıkta kalan her satırına kısa bariyer (yeni asset), yol, tahta yol ve yaya geçişlerinde boşluk.
6. **Havalimanı bir blok (9 karo) kuzeye kayar** (`j ∈ [-45, -27)`), araya 1x7 **ön alan** lotu (`j ∈ [-27, -18)`) girer. Şehrin geri kalanı aynı kalır.
   - Duvar düz, ağız yok; `airport_wall1` … `airport_wall5` asset'leri (çoğu boş, ara sıra grafiti), üstünde tel.
   - Duvar önünde geniş kaldırım, **ana yaya girişi** (cam kapılı yapı), hangarların önünde **tel örgülü araç kapısı** (kapalı, trafik yok).
   - **Tramvay** ön alana girip girişin önünde son durak yapar ve döner.
   - **Otobüs durağı** ön alanın güneyindeki cadde (k = -2) üzerinde; otobüsler orada durur, yolcular girişe yürür.
   - Kuzey-güney sokakları o caddede biter: kuzeye giden araç doğuya döner, güneye inenler caddeden sağa dönerek girer. Havalimanına giren çıkan araç yoktur.
7. Harita kuralları değiştiği için `RulesVersion` 3.

## 3. Aşamalar

A çizim hataları (1–7) → B nehir kıyısı → C harita kayması ve ön alan zemini → D duvar, giriş, kapı, duraklar → E trafik, tramvay, yolcular → F testler, görüntüler, belgeler. Her aşama ekran görüntüsüyle doğrulanır ve ayrı commit olur.

## 4. Yapılanlar (2026-11-27)

- Aşama A–E tamamlandı; testler 358/358. Mono testleri ve MSI derlemesi yerelde çalıştırılamadı.
- Kullanıcının ek isteği: giriş daha dışarı alındı, üstüne düz yağmurluk ve ucunda iki demir kolon eklendi (örnek görsel: cam ızgaralı cephe, geniş saçak).
- Doğrulama sırasında bulunan eski hatalar da düzeltildi: gece, gündüz hazırlanan pencere kabartmaları parlak kalıyordu (`BlitRelief`); sahilde yürüyüş sokağındaki yayalar tramvay sokağı kuralıyla trafiğin içine kayıyordu; otoparktan çıkan araçla sahil yolundaki araç birbirini bekleyip kavşakta kalabiliyordu.
- Tren istasyonu artık yeraltında değil: tramvayın son durağı ön alanda, girişin önünde.

