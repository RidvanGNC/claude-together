# Köprü, ışıklar, hastane, tüneller, okul, lunapark ve AVM

Kullanıcı isteği (2026-11-27): araç ve tramvaylar yaya köprüsünün içinde görünmeyecek; park hâlindeki araçların ve polis arabalarının ışıkları yanmayacak; hangar yolundaki polis kulübelerinde yazı yerine çatıda polis işareti; hastanede dışarı taşmayan bir helikopter pisti ve gerçek bir metal merdiven; daha kabartmalı tünel girişleri; 2x2 kapalı okul (yan yana güvenlikli yaya ve araç kapısı, denize doğru 2x1 okul binası, kapalı spor salonu, kafeterya); 3x2 kapalı lunapark (dört yanda gişeli kapılar, çeşitli oyuncaklar); 2x2 dört katlı kapalı AVM (iki yana yassı çatı, ortası köşeler hariç cam; katlı otopark başka yere). Harita büyütülebilir. Her adımdan sonra commit.

## 1. Hataların kaynağı

| Belirti | Kaynak |
| --- | --- |
| Köprüde araç ve tramvay iç içe | Ayakları içeren güverte parçaları yere kadar uzanıyordu, güney merdiveni ara sokağa taşıyordu, güverte alçaktı. |
| Polis karakolunun önünde araç yok | Köprü için boşaltılan alan karakol aracını da siliyordu. |
| Park hâlinde yanan lambalar | Araç çiziminde far ve tepe lambası her zaman ışık veriyordu. |
| Hastane pisti taşıyor | Pist tramvay sokağı için daraltılan çatıdan büyüktü. |
| Geniş caddedeki nehir köprüsünde korkuluk | Korkuluk yolun içinde, şeridin üstündeydi. |

## 2. Yapılanlar

1. Köprü: güverte 39 piksel, ayaklar ayrı parça, iki merdiven de blok içinde.
2. Park hâlindeki araçlar karanlık; görev dışı polis ve ambulansın tepe lambası sönük. Kulübe çatısında kalkan ve iki lamba. Karakol aracı geri geldi.
3. Hastane çatısı yeniden: küçük sekizgen pist parapet içinde, açık basamaklı metal merdiven, merdiven evi, klima üniteleri.
4. Tünel girişleri: bossajlı ayaklar, kilit taşlı kemer, korniş, isim taşı, fenerler.
5. Harita batıya üç blok büyüdü (`IMin = -36`); havalimanına batı duvarı; tramvay ve uçaklar daha uzaktan gelir. Büyüyen trafikte ortaya çıkan kilitlenmeler giderildi.
6. Okul kampüsü (i -6..8, j -6..8).
7. Lunapark (i -33..-10): on oyuncak, gezen ziyaretçiler.
8. AVM (i 30..43): dört kat, camlı yassı çatı; otopark (3,1) lotuna, kütüphane (4,1) lotuna.

Harita kuralları `RulesVersion` 9; eski harita dosyaları `.old-<zaman>` adıyla kenara alınır ve harita yeniden üretilir (şehirde yapılmış düzenlemeler eski dosyada kalır).

## 3. Doğrulama

- Her adım ekran görüntüsüyle kontrol edildi; testler 365/365.
- Trafik altı-on iki tohumda birer saat denendi: kalıcı tıkanma yok, en uzun bekleme 80 saniye.
- Mono testleri ve MSI derlemesi yerelde çalıştırılamadı.
