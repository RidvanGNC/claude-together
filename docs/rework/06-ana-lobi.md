# Ana lobi, indirme yolu, iki tramvay hattı

Kullanıcı isteği (2026-11-27): havalimanı küçük görünüyor; gerçek havalimanları gibi yolla birleşen giriş, ana lobi (bilet, check-in, güvenlik) ve yolcu alanı olacak. Hangar kapılarına polis noktalı, inip kalkan bariyerli yol. Hastanede helikopter pisti çatıdaki gri çıkıntının üstündeydi; merdivenle çıkılan, kapısı olan yükseltilmiş pist istendi. Havalimanı önündeki tramvay hatları birleşmeyecek ve ikisinin ucunda tampon blok olacak. Havalimanının doğu duvarı eksikti.

## 1. Araştırma (ana fikir)

- Terminal alanı üç parçaya ayrılır: hava tarafı, terminal, kara tarafı; güvenlik kontrolü kara ile hava tarafının sınırıdır ([National Academies, Airport Passenger Terminal Planning and Design](https://www.nationalacademies.org/read/22964/chapter/7), [FAA AC 150/5360-9](https://www.faa.gov/documentLibrary/media/Advisory_Circular/AC_150_5360-9.pdf)).
- Kara tarafında araçlar giriş saçağının önündeki şeride gelip yolcu indirir; gidiş salonu bu şeridin düzenine göre yerleşir.
- Gidiş salonu (lobi) yapının en büyük ve en yüksek parçasıdır; sık görülen biçim geniş tonoz çatıdır ([Sabiha Gökçen](https://www.tabanlioglu.com/project/sabiha-gokcen-international-airport/), [Kansai](https://www.rpbw.com/project/kansai-international-airport-terminal)). Yolcu alanı ise uzun ve alçaktır; uçaklar köprülerle buraya bağlanır.

## 2. Onaylanan kararlar

1. Harita bir blok (9 karo) büyür: havalimanı `j ∈ [-54, -27)`.
2. Tek büyük tonoz çatılı lobi (`i 9..31`, güney duvarının içinde), arkasında bağlantı koridoru ve mevcut cam terminal (yolcu alanı). Lobi önünde boydan boya düz saçak, demir kolonlar, "HAVALİMANI" tabelası.
3. Trafikli indirme yolu: araçlar ana caddenin batıya giden şeridinden girer, saçağın önünde durur, yolcu indirir ve geri döner.
4. İki tramvay hattı birleşmez; her hatta aynı anda tek tramvay gider, perona gelir ve aynı raydan geri döner. Her rayın ucunda tampon blok.
5. Güney duvarına ek olarak doğu duvarı; hangar kapılarına polis kulübeli, bariyerli (şimdilik kapalı) iki yol.
6. Hastane: merdiven evi ve kapısı, merdiven, ayaklar üzerinde sekizgen helikopter pisti. Bir önceki turdaki parıltı değişikliği geri alındı.

## 3. Yapılanlar ve notlar

- Testler 361/361. Mono testleri ve MSI derlemesi yerelde çalıştırılamadı.
- Trafik uzun denemelerde (altı tohum, bir saat) kalıcı tıkanma vermedi. Önceki sürümde sahil dönüşü ve tramvay sokağı kalıcı tıkanabiliyordu; bu da giderildi.
- Her rayda tek tramvay olduğu için bir tramvayın gidiş dönüşü yaklaşık sekiz dakika sürer.
