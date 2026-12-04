<div align="center">

# My Little Agent Universe

**Tek Windows bilgisayarda birden fazla Claude hesabını yan yana çalıştırın. Ayrı pencere, ayrı giriş, ortak ayarlar.**

🌐 [English](../README.md) · **Türkçe**

[![Lisans: MIT](https://img.shields.io/badge/lisans-MIT-blue.svg)](../LICENSE)
![Platform](https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-informational)
![Çalışma ortamı](https://img.shields.io/badge/ortam-.NET%20Framework%204.x%20(Windows'ta%20hazır)-lightgrey)
![Bağımlılık](https://img.shields.io/badge/ba%C4%9F%C4%B1ml%C4%B1l%C4%B1k-yok-success)

<img src="../docs/images/home-tr.png" alt="My Little Agent Universe ana ekranı" width="760">

</div>

> **Kullanım amacı**
> My Little Agent Universe, **kendi bilgisayarınızdaki kendi Claude ve ChatGPT hesaplarınız** içindir. Birden fazla hesabı yan yana çalıştırabilir, ortak ayarları paylaşabilir ve kendi işinizi bu hesaplar arasında elle ya da yönlendirdiğiniz bir yapay zekâ ajanıyla bölüp devredebilirsiniz.
> Hesap satmak, kiralamak ya da paylaşmak veya başkalarına hesaplarınızda erişim vermek için **değildir**. Otomatik güncelleme denetimi ve açabileceğiniz iki isteğe bağlı özellik hariç ağ kodu yoktur (bkz. [Gizlilik](#gizlilik)); hakkınızda hiçbir veriyi dışarıya göndermez ve uzaktan erişim özelliği yoktur.

## Neden

Claude Masaüstü, Windows kullanıcısı başına tek bir oturum tutar. İş ve kişisel hesabınız varsa gün boyu çıkış yapıp giriş yaparsınız. Yarım kalan bir çıkış da verilerinizi karışık bir durumda bırakabilir.

My Little Agent Universe her hesaba kendi Claude Masaüstü penceresini ve kendi girişini verir. Ortak olmasını istediğiniz parçalar (ayarlar, `CLAUDE.md`, skill'ler, eklentiler, konuşma geçmişi) paylaşılır.

## Özellikler

- **Ana ekran piksel bir ofis.** Her hesabın küçük bir ofis katında (mutfak, tuvaletler ve oyun odasıyla) kendi masası vardır. Masaya tıklayınca hesabı açılır, sağ tık menüsünü getirir, boş masaya (küçük **+**) tıklayınca o masada yeni hesap eklenir. Başlık (logo, durum, **Tümünü çalıştır**, menü, **Klasik görünüm**, **Dekore et**), ayarlar menüsü ve dekorasyon paneli ofisle aynı piksel çizimle yapılmıştır; duvarlar pencereyi dolduracak şekilde büyür, pencere tam resmin boyutunda açılır. Klasik kartlar tek tık uzakta, pencere küçükse otomatik devreye girer.
- **Canlı bir ofis.** Pencerelerde gerçek saate göre sokak (şafak, akşam ve gece dahil) ve geçen arabalar ile yayalar görünür, saatler gerçek saati gösterir, biri yaklaşınca kapılar açılır, tıklayınca musluklar, kahve makinesi, ocak, fırın, mikrodalga, ekmek kızartma makinesi, buzdolabı, atari oyunları ve içecek otomatı çalışır.
- **Açık her hesap için küçük bir çalışan.** Hesap meşgulken masasında yazar, uzun çalışmadan sonra uyuklar, ara sıra mantıklı bir sırayla mola verir: yemek (ellerini yıka, buzdolabı, ocak, fırın, mikrodalga veya ekmek kızartma makinesi, sonra masada ye), içecek, tuvalet (ve sonra el yıkama), bilardo (deliklere gerçekten nişan alır, masanın etrafında yürür) veya atari, kanepede dinlenme. Çalışan ön kapıdan yalnızca hesabı açıldığında girer, kapandığında çıkar. Biri içerideyken tuvalet ışıkları yanar, ara sıra bir kabin tamirci gelene kadar hizmet dışı kalır. Kat yalnızca yerel bilgiyi okur: Claude Desktop'ın çalışıp çalışmadığını ve Claude Code'un tuttuğu canlı oturumların durumunu; hiçbir şey bir yere gönderilmez.
- **Zemin katın tamamını dekore et.** **Dekore et** düğmesi bir panel açar: her odada (ofis, mutfak, koridor ve oyun odası) masaları taşıyabilir, eşya ekleyip taşıyıp kaldırabilir (masalar, kanepe, bilardo, atari makineleri, mutfak tezgâhının üstündekiler, tablolar ve neon tabelalar) ve her odanın zemin ile duvar kağıdını seçebilirsiniz. Yapıya ait olanlar yerinde kalır: tuvalet kabinleri, lavabo mermeri, mutfak dolapları, ocak, evye ve buzdolabı. **R** tuşu seçili şeyi döndürür (halı öbür yöne yatar, diğer eşyalar öbür yöne bakar). Panel başlığından tutup sürüklenir, bir şeride katlanır (köşedeki düğme ya da **Tab** tuşu) ve bir şey yerleştirirken ya da taşırken kendiliğinden katlanır. Kapıların, kabin kapılarının, lavaboların ve insanların kullandığı hiçbir yerin önü kapatılamaz; herkes her yere yürüyebilir kalır. Seçimleriniz bilgisayarınıza kaydedilir.
- **Ofisi döndür.** Menünün yanındaki döndür düğmesi (ya da **R** tuşu) tüm binayı yarım tur çevirir: öbür yönden, her mobilya, masa ve çalışan yeni yönden yeniden çizilir (yalnız ön yüz değil, arkalar ve yanlar da). Görünüm hatırlanır; dekorasyon her zaman olağan görünümde yapılır.
- **Küçük pencere yalnız ofisi gösterir.** Pencere tüm binayı okunur boyutta alamıyorsa yandaki odalar gizlenir (içindeki çalışanlar yaşamaya devam eder), yalnız ofis kalır ve başlık kısalır; bundan da küçük bir pencere klasik kartlara geçer.
- **Claude ve ChatGPT hesapları.** **+** hesabın hangi ajan için olduğunu sorar. Claude hesabı kendi Claude Masaüstü penceresini alır; ChatGPT hesabı bir terminalde [Codex](https://developers.openai.com/codex) olarak, kendi `CODEX_HOME` klasörü ve kendi girişiyle çalışır (`claude-together add work-gpt --provider chatgpt`, sonra `login`). ChatGPT hesapları oturumlarını, becerilerini ve istemlerini paylaşır; bir hesapla başlayan sohbet diğeriyle sürdürülebilir. Önce Codex kurulmalıdır (`npm install -g @openai/codex`); My Little Agent Universe hiçbir şey kurmaz.
- **Her sohbetin ne yaptığını görün.** Bir çalışana tıklayın: bir kart, hesabının sohbetlerini ve her birinin şu an ne yaptığını (düşünüyor, komut çalıştırıyor, dosya düzenliyor, sizi bekliyor, boşta), ne kadar süredir olduğunu ve kaç yardımcısı (alt ajanı) bulunduğunu listeler. Sohbeti sizi bekleyen çalışanın üstünde yanıp sönen bir **!** görünür. Bunun için ajanların kancaları gerekir: menüden **Ajanların ne yaptığını göster** seçeneğini açın (ya da `claude-together hooks install` çalıştırın). Bu, ajanlarınızın ayarlarına tek bir komut ekler (değişen her dosyanın bir kopyası saklanır, kendi ayarlarınız ve kancalarınız durur, kapatınca yalnızca bizimkiler çıkar); ajan sohbetin her adımında bilgisayarınıza küçük bir dosya yazar. Hiçbir şey bir yere gönderilmez. ChatGPT için Codex'i bir kez açın, `/hooks` yazın ve kancaya güvenin.
- **İki kat.** Ön kapının yanındaki asansör sizi üst kata çıkarır: bir lobi, ekranlı ve masalı iki toplantı odası, raflar ve damacanalarla bir depo, seccadeler ve bir mihrap nişiyle bir mescit, çay ocağı ve küçük masalarla bir çayhane; hepsi bir koridorla bağlıdır. Asansöre tıklayınca resim kararır ve öbür katta geri açılır. Üst kat olağan görünümde gösterilir (döndür ve dekore et düğmeleri orada yoktur).
- **Dışarıdaki şehir, ve onu değiştirebilirsiniz.** Ön kapı; trafiği, tramvayları, insanları, otoparklı ve plajlı bir kıyısı, kenarında her sokak için tüneli olan dağları ve gece-gündüzü (sokak lambası, far, stop ve sinyal ışıkları asset'lerden gelir) olan izometrik bir piksel şehre açılır. Sokaktaki **Şehri düzenle** her şeyi durdurur; piksel araç çubuğuyla bina, ağaç ve eşyaları seçip taşıyabilir, döndürebilir, kopyalayıp yapıştırabilir, değiştirebilir, silebilir ve yerleştirebilirsiniz; geri al ve yinele vardır, her değişiklik yerleşim kurallarından geçer ve harita ile birlikte kaydedilir. Her tohumun haritası `%APPDATA%\claude-together\maps` altında bir dosyada tutulur. Geliştirici modunda asset yöneticisi şehrin her asset'ini listeler; görünümlerini, boyutunu ve ışıklarını düzenler.
- **Şehrin tepesinde bir havalimanı.** Numaraları ve işaretleriyle uzun bir pist, paralel taksi yolu, dört park yerli ve jet köprülü apron, yolcuların beklediği salon, tonoz çatılı ve kapılarının üstünde saçak olan büyük bir ana lobi, kontrol kulesi, hangarlar, yakıt tankları ve otopark; hepsi yer yer grafitili düz duvarlarla çevrilidir. Önünde araba ve taksilerin yolcu indirdiği bir şerit, tampon bloklarda biten iki tramvay hattı, bir otobüs durağı ve polis bariyerli hangar yolları vardır; valizli yolcular gelip gider. Uçaklar batıdan inip bir park yerine taksi yapar, bekler, geri itilir ve tarifeye göre yeniden kalkar; başka uçaklar şehrin yüksek göğünden gölgeleriyle geçer; geceleri pist ve taksi yolu ışıkları, kanat ışıkları ve terminalin camı parlar.
- **Okul, lunapark ve alışveriş merkezi.** Okul kampüsü kapalıdır; yan yana bir yaya kapısı ve bir araç kapısı, aralarında güvenlik görevlisi vardır; içinde okul binası, kapalı spor salonu, kafeterya, saha ve oyun alanı bulunur. Lunapark da kapalıdır; dört yanında gişeli giriş kapıları ve hız treni, serbest düşüş kulesi, dönme dolap, korsan gemisi, sirk çadırı, dönen fincanlar, korku evi, atlıkarınca, uçan sandalyeler ve çarpışan arabalar vardır; hepsi hareket eder, aralarında ziyaretçiler dolaşır. Alışveriş merkezi, çatısı boyunca camlı ışıklığı olan dört katlı tek bir kapalı yapıdır; katlı otoparkı karşı sokaktadır.
- **İçeri girin.** Üstünde konuşma balonu olan binalara girilir: banka, marketler, kütüphane, cami, karakol, okulun kapalı spor salonu, havalimanı ve alışveriş merkezi. İçerisi şehirle aynı açıdan, ön duvarları alçak kesilmiş olarak görünür. Bankada müşteriler sıra numarası alıp koltuklarda bekler ve tabela onları dört camlı gişeden birine çağırır, kimi ATM kullanır, kimi müşteri temsilcisiyle oturur, güvenlik görevlisi dolaşır, ara sıra görevli kasa dairesinin yuvarlak kapısını açar. Marketlerde insanlar sepet alır; rafları, soğuk dolapları, tartılı manavı, fırını ve kasabı dolaşır, üç kasadan birinde sıraya girip kese kâğıdıyla çıkar, bir görevli de depodan raflara koli taşır; her marketin rengi ve malları kendine göredir. Kütüphanede okurlar raflardan kitap alıp yeşil lambalı masalarda, çalışma bölmelerinde ya da koltuklarda okur, bankodan ödünç alıp iade eder; çocuklar küçük masalı, minderli köşelerinde oturur. Camide insanlar ayakkabılarını rafa koyup halka avizenin altında namaz kılar, okur ya da sessizce oturur; isteğe bağlı namaz vakitleri açıksa her vakitten önce saflar önden dolar ve cemaat imamla birlikte hareket eder, cuma günü imam önce minberde hutbe okur; kadınlar mahfilde namaz kılar. Karakolda vatandaşlar camlı danışma bankosunda başvurur ve aynalı duvarın arkasındaki odada ifade verir; memurlar operasyon ekranlarının altında çalışır, ara sıra ikisi dışarıda park hâlinde gördüğünüz devriye aracıyla çıkar. Spor salonunda iki takım sırayla basketbol ve voleybol oynar, skorbord sayıları tutar, öğretmen düdük çalar, tribündeki öğrenciler tezahürat yapar; akşam iki kişi antrenmana kalır. Havalimanında yolcular lobide check-in yapar, güvenlik ve pasaport kontrolünden geçip dört kapıda bekler; kalkış tabelaları ve pencereden görünen uçaklar şehirde gördüğünüz uçaklarla aynı tarifeye uyar. Lobiden kapılara ve geri, cam kapılara tıklayarak geçilir. Alışveriş merkezi dört katlıdır: süs havuzlu atriumun çevresinde mağazalar, üstünde yeni mağazalar, oyun köşeli yemek katı ve oyun salonlu sinema; insanlar yürüyen merdivene ve cam asansöre biner, siz de köşedeki düğmelerle ya da merdivene veya asansöre tıklayarak kat değiştirirsiniz. Sürükleyerek bakın, tekerlekle yaklaşın; **Şehre dön** (ya da Esc) ile çıkın.
- **Çalışanlarınız dışarı çıkar.** Hesabı boşta olan bir çalışan ara sıra ön kapıdan çıkar; kaldırımlardan ve yaya geçitlerinden yürüyüp markete, kütüphaneye, AVM'ye, spor salonuna ya da bankaya (namaz vakitleri açıksa vakit gelince belki camiye) gider, birkaç dakika kalıp döner. Sokakta da içeride de adı başının üstünde yazar; izleyip bulabilirsiniz. O hesap yeniden meşgul olunca koşarak masasına döner.
- **Hareketli bir bina.** Aynı iş üzerinde çalışanlar (ve bir sohbetin alt ajanları) bir toplantı odasında toplanır: biri ekranda sunum yapar, diğerleri masanın çevresinde oturur ve ara sıra sandalyelerinde döner. Çalışanlar çay ocağında ayakta çay içer, duvar telefonundan yemek söyler (kurye yemeği ön kapıya getirir, sonra mutfakta yiyip ellerini yıkarlar) ve tuvalet için sıra bekler, çok beklerse yüzleri kızarır (kabin boşken kapı kolu yeşil, doluyken kırmızıdır). Bir temizlikçi çayhanede oturur, çöp toplar, yer siler (bazen "kaygan zemin" tabelasıyla; ıslak zeminde yürüyen biri kayabilir) ve beş kullanımda boşalan damacanaları değiştirir; bir robot dolaşır ve ıslak zeminde dönerek kayar. Bir çöp kutusuna çok basarsanız çöpler dökülür. Öğlen yemekhane açılır: temizlikçi yemeği pişirmiştir, çalışanlar tepsiyle sıraya girer, uzun masalarda yer ve tepsileri yıkanmak üzere geri getirir. Ofisin kedisi köşedeki yatağında uyur, yemek yer, su içer ve koridordaki kum kabını kullanır (temizlikçi kapları dolu, kabı temiz tutar); robot yaklaşınca onun üstüne binebilir ya da peşinden koşabilir. Ön kapıya tıklarsanız şehirdesiniz: evler, apartmanlar, ofisler, dükkânlar, banka, cami, polis karakolu, döner salonu, kahveci, parklar ve ağaçlarla dolu izometrik bir kasaba; arabalar ışıklarda durur ve kuyruk olur, insanlar kaldırımda bekler ve yaya geçitlerinden geçer, geceleri sokak lambaları ve tabelalar yanar, siz bakarken de hepsi akmaya devam eder; geri kalanını görmek için haritayı fareyle sürükleyin. Konuşma balonları nelere tıklayabileceğinizi gösterir: ofisiniz (içeri dönmek için) ve temizlikçinin torbalarla doldurduğu, çöp kamyonunun günde iki kez kaldırıp arkasına boşalttığı çöp konteyneri.
- **Hava durumu ve namaz vakitleri (isteğe bağlı, varsayılan olarak kapalı).** Menüde **İnternet (isteğe bağlı)** altından açın: pencereler bulunduğunuz yerin gerçek hava durumunu gösterir (bulut, yağmur, kar, sis, fırtına), her namaz vaktinde çalışanlar mescide gidip namaz kılar. Tam olarak ne gönderildiği için bkz. [Gizlilik](#gizlilik).
- Küçük, koyu temalı bir arayüzde **hesap başına tek tık** ya da **Tümünü çalıştır**. **+** ile hesap ekleyin.
- **Adım adım ilk kurulum**: Yedekle → Dağıt → Çalıştır → Hazır. Hiçbir şey silinmez.
- **Varsayılan olarak ortak**: ayarlar, `CLAUDE.md`, skill'ler, eklentiler, komutlar, ajanlar, hook'lar, geçmiş. Giriş bilgisi hesaba özel kalır.
- **Komut satırı da var**: terminali sevenler için `claude-together list`, `open`, `login`, `run` ve daha fazlası.
- **Ajan modu**: bir yapay zekâ ajanı diğer hesaplarınızı bulabilir (`scan`, `whoami`) ve birine görev devredebilir (`delegate`). Yalnızca yerelde. Bkz. [Hesaplar arasında çalışma](#hesaplar-arasında-çalışma).
- **Güvenli**: her giriş geri alınabilir bir adımla sarılıdır. Yarım kalan işlem bir sonraki açılışta geri alınır.
- **Kolay kurulum**: tek bir MSI, yalnızca Windows kullanıcınız için kurulur. Yönetici hakkı yok, bağımlılık yok. Arayüz Türkçe ve İngilizce.
- **Uygulamanın içinden güncelleme**: pencere açılırken bu projenin GitHub sayfasında daha yeni bir sürüm yayımlanmış mı diye bir kez bakar; varsa yenilikleri gösterir ve sorar. **Şimdi güncelle** MSI'yi (taşınabilir dosyaları kullanıyorsanız taşınabilir zip'i) indirir, aynı sürümün `SHA256SUMS.txt` dosyasıyla doğrular, uygulamayı kapatır, kurar ve yeni sürümü başlatır. **Bu sürümü atla** ve ayarlar menüsündeki **Uygulama açılırken güncellemeleri ara** seçeneği de var, menüdeki **Güncellemeleri denetle** ise istendiğinde sorar.

<details open>
<summary>Ofis katının ekran görüntüsü</summary>
<br>
<img src="../docs/images/floor-tr.png" alt="Piksel ofis: düğmeli başlık, beş masalı ana ofis, mutfak, tuvaletler ve çalışanlarla oyun odası" width="900">
</details>

<details>
<summary>Dekorasyon panelinin ekran görüntüsü</summary>
<br>
<img src="../docs/images/decorate-tr.png" alt="Ana ofisin yanındaki dekorasyon paneli" width="700">
</details>

<details>
<summary>Kurulum sihirbazının ekran görüntüsü</summary>
<br>
<img src="../docs/images/wizard-tr.png" alt="Kurulum sihirbazı" width="760">
</details>

## İndirme

1. [Releases](https://github.com/RidvanGNC/claude-together/releases) sayfasından **`ClaudeTogether-<sürüm>.msi`** dosyasını indirin.
2. Çift tıklayın. Windows SmartScreen bilinmeyen yayıncı uyarısı verirse **Ek bilgi → Yine de çalıştır** seçin.
3. Başlat menüsünden **My Little Agent Universe**'ı açın. Yeni bir terminalde `claude-together` komutu da çalışır.

Kurulum yönetici hakkı istemez. Kurulumu çalıştıran Windows kullanıcısı için `%LOCALAPPDATA%\Programs\ClaudeTogether` klasörüne kurulur, bu klasörü kullanıcı `PATH`'inize ekler ve Başlat menüsüne kısayol koyar. Güncellemek için yeni MSI'yı çalıştırın. Kaldırmak için **Ayarlar → Uygulamalar**'ı kullanın; hesaplarınıza ve Claude verilerinize dokunulmaz. Sessiz kurulum: `msiexec /i ClaudeTogether-<sürüm>.msi /qn`.

Kurulum istemiyorsanız her sürümde iki `.exe` dosyasını içeren bir `-portable.zip` de var. Dosyalar herhangi bir klasörden çalışır. İsterseniz bir kez `claude-together install` çalıştırın: iki dosyayı `%LOCALAPPDATA%\Programs\ClaudeTogether` klasörüne kopyalar, bu klasörü kullanıcı `PATH`'inize ekler ve Başlat menüsüne kısayol koyar; bunun için de yönetici hakkı gerekmez. `claude-together uninstall`, `PATH` kaydını ve kısayolu kaldırır. MSI kuruluysa iki komut da hiçbir şeye dokunmaz. Sağlama toplamları `SHA256SUMS.txt` dosyasındadır.

## Hızlı başlangıç (arayüz)

1. **My Little Agent Universe**'ı açın. İlk açılışta sihirbaz gelir.
2. **Hesaplar**: şu an Claude'a giriş yapılmış hesaba (normal Claude penceresini o kullanır) ve ikinci hesaba ad verin.
3. **Yedekle**: mevcut verileriniz yedek klasörlere kopyalanır. Bunun için Claude Masaüstü kapatılır.
4. **Dağıt**: ortak parçalar tek klasörde toplanır ve her hesaba bağlanır.
5. **Çalıştır**: ikinci hesap için Claude açılır. Orada giriş yapın, sonra Claude'u tepsideki simgeden kapatın. Oturum o hesap için kaydedilir.
6. **Hazır**: hesapları tek tek ya da hepsini birden açın. İstediğiniz zaman **+** kutucuğuyla yeni hesap ekleyin.

## Hızlı başlangıç (komut satırı)

```bat
claude-together setup work personal     :: yedekle ve ortak verileri paylaştır; "work" şu an giriş yapılı hesap
claude-together login personal          :: ikinci hesaba giriş yap
claude-together open --all              :: her hesap için Claude Masaüstü'nü aç
claude-together list                    :: kim giriş yapmış, kim çalışıyor
claude-together run work -- claude      :: bu terminalde "work" hesabıyla Claude Code
```

### Komutlar

| Komut | Ne yapar |
| --- | --- |
| `ui` | Grafik arayüzü açar |
| `setup <ana> [<diğer>...]` | İlk kurulum: yedekler, sonra ortak verileri paylaştırır. `<ana>` şu an Claude Masaüstü'nde giriş yapılı hesaptır |
| `list` | Hesapları gösterir: mod, giriş durumu, çalışma durumu (`--json` kendi yazdığınız betikler için) |
| `add <ad>` | Hesap ekler, ardından `login <ad>` çalıştırın |
| `remove <ad>` | Hesabı listeden çıkarır (verisi korunur) |
| `login <ad>` | Hesaba Claude Masaüstü'nde giriş yapar |
| `open [<ad>...] [--all]` | Hesaplar için Claude Masaüstü'nü açar, açıksa öne getirir |
| `close [<ad>...] [--all]` | Hesaplar için Claude Masaüstü'nü kapatır |
| `run <ad> [-- <komut>]` | Komutu hesabın Claude Code yapılandırma klasörüyle çalıştırır (varsayılan komut: `claude`) |
| `env <ad>` | Hesabın ortam değişkenlerini yazdırır (`--shell cmd\|powershell\|json`) |
| `scan` | Bilgisayardaki hesapları bulur, kayıtlı olmayan klasörleri de gösterir |
| `whoami` | Bu oturumun hangi hesapla çalıştığını ve devredip devredemeyeceğini gösterir |
| `delegate <ad> [seçenekler]` | Başka bir hesapla tek bir başsız Claude Code oturumu çalıştırır ve sonucu bekler |
| `skill install\|remove` | Ajan skill'ini ortak skill klasörüne ekler ya da kaldırır |
| `backup` | Mevcut Claude verisini yedek klasörlere kopyalar |
| `recover` | Yarım kalan girişin kenara aldığı veriyi geri koyar |
| `install` / `uninstall` | MSI olmadan kullanıcı bazlı kurulum: `PATH` kaydı ve Başlat menüsü kısayolu |
| `version`, `help` | |

| Seçenek | Anlamı |
| --- | --- |
| `-y`, `--yes` | Onayları atlar (gerektiğinde Claude Masaüstü kapatılır) |
| `--all` | Tüm hesaplara uygular (`open`, `close`) |
| `--json` | `list`, `scan`, `whoami` ve `delegate` için JSON çıktısı |
| `--shell cmd\|powershell\|json` | `env` çıktı biçimi (varsayılan `cmd`) |
| `--lang en\|tr` | Mesaj dili. Varsayılan: Windows görüntü dili ya da `CLAUDE_TOGETHER_LANG` değişkeni |

Çıkış kodları: `0` tamam · `1` hata · `2` kullanım hatası · `3` işlem gerekli (örneğin bir hesabın giriş yapması gerekir).

> Komut yardımı (`claude-together help`) İngilizcedir; çalışma sırasındaki mesajlar dil ayarını izler.

## Hesaplar arasında çalışma

Claude Code'un yerleşik alt ajanları her zaman mevcut oturumun hesabında çalışır. Görevi *başka* bir hesabınıza vermek için `claude-together`, o hesabın yapılandırma klasörüyle ayrı bir başsız Claude Code oturumu (`claude -p`) başlatır. Her şey bilgisayarınızda kalır.

**1. Ajanın hesaplarınızı bulmasını sağlayın**

```bat
claude-together scan --json       :: bilgisayardaki hesaplar: kayıtlı mı, Claude Code ve Masaüstü girişi var mı
claude-together whoami --json     :: bu oturum hangi hesapla çalışıyor, devredebilir mi
claude-together skill install     :: ortak skill klasörüne ajan skill'i koyar, her hesabın ajanı yukarıdakileri bilir
```

`scan`, hesap gibi görünen ama kayıtlı olmayan klasörleri de listeler. Bunlar yalnızca ipucudur. Eklemek için `claude-together add <ad>` kullanın.

**2. Görevi başka bir hesaba verin**

```bat
claude-together delegate personal --prompt-file brief.md --cwd C:\src\app --json
claude-together delegate personal --prompt "Bu klasördeki diff'i incele" --max-turns 5
claude-together delegate personal --prompt-file brief.md --allow-edits -- --model sonnet
```

| Seçenek | Anlamı |
| --- | --- |
| `--prompt <metin>` ya da `--prompt-file <dosya>` | Görev. `--prompt-file -` standart girdiyi okur |
| `--cwd <klasör>` | Diğer oturumun çalışma klasörü (varsayılan: geçerli klasör) |
| `--max-turns <n>` | Ajan tur sayısını sınırlar |
| `--timeout <saniye>` | Oturumu bu süreden sonra durdurur (varsayılan 1800) |
| `--allow-edits` | Diğer oturumun dosya düzenlemesine izin verir. Verilmezse oturum salt okunurdur |
| `-- <seçenekler>` | Ek Claude Code seçenekleri, örneğin `-- --model sonnet --output-format json` |

`--json` ile sonuç tek bir nesnedir: `account`, `exitCode`, `timedOut`, `seconds`, `output`, `error`. Olmadan oturumun çıktısı geldikçe gösterilir. `delegate` başarıda `0`, oturum başarısız olursa ya da zaman aşımına uğrarsa `1`, hedef hesabın Claude Code girişi yoksa `3` ile çıkar (`claude-together run <ad>` çalıştırıp `/login` kullanın).

Bilinmesi gerekenler:

- Diğer oturum konuşmanızın hiçbirini görmez, bu yüzden görev eksiksiz olmalı: amaç, klasör, dosyalar, beklenen sonuç.
- Dosya düzenleyecekse ona ayrı bir git worktree ya da klasör verin. Aynı klasördeki iki oturum birbirinin üzerine yazar.
- Tek seviye: devredilmiş bir oturum tekrar devredemez.
- Hedef kendi girişiyle çalışır. `ANTHROPIC_API_KEY`, `ANTHROPIC_AUTH_TOKEN` ve `CLAUDE_CODE_OAUTH_TOKEN` ortamından çıkarılır; ilk hesap için tanımlı bir değişken devralamaz.
- Yalnızca kendi hesaplarınız için ve onlara uygulanan koşullar içinde ([Sınırlamalar](#sınırlamalar)).

## Nasıl çalışır

```
%USERPROFILE%\AGENT_BASE\CLAUDE_BASE\<hesap>\      yeni bir hesabın Claude Code klasörü (ortak klasöre bağlantılar içerir)
%USERPROFILE%\AGENT_BASE\CHATGPT_BASE\<hesap>\     ChatGPT hesabının Codex klasörü (CODEX_HOME)
%USERPROFILE%\AGENT_BASE\CHATGPT_BASE\shared\      ChatGPT hesaplarının ortak verisi: sessions, skills, prompts, AGENTS.md
%USERPROFILE%\.claude-shared\            ortak: projects, skills, plugins, settings.json, CLAUDE.md, ...
%USERPROFILE%\.claude-<hesap>\           eski sürümle yapılmış hesabın Claude Code klasörü (olduğu yerde kalır)
%APPDATA%\Claude\                        ana hesabın Claude Masaüstü verisi (normal pencere)
%APPDATA%\Claude-<hesap>\                diğer her hesabın Claude Masaüstü verisi
%APPDATA%\claude-together\               bu uygulama: profiles.json, app.log, activity\ (sohbetlerin ne yaptığı)
```

- **Ayrı pencereler.** Claude Masaüstü bir Electron uygulamasıdır. Kendi girişi olan ikinci pencere `--user-data-dir` ile başlatılır; her hesabın Claude Code'u kendi `CLAUDE_CONFIG_DIR` klasörünü kullanır.
- **Paylaşım.** Klasörler dizin bağlantısıyla (junction), dosyalar sembolik bağlantıyla paylaşılır (olmazsa sabit bağlantı ya da kopya). Yönetici hakkı gerekmez; Windows Geliştirici Modu dosya bağlantılarını daha güvenilir yapar.
- **Varsayılan klasör de paylaşılır.** My Little Agent Universe olmadan açtığınız bir Claude'un hesap klasörü yoktur, `%USERPROFILE%\.claude` klasörünü kullanır. Bu klasörün ortak parçaları da aynı ortak klasöre bağlanır; böylece sohbetleri ortak yere yazılır ve her hesap onları bulur. İçindekiler önce birleştirilir: yalnızca ortak klasörde olmayan dosyalar kopyalanır, hiçbir şeyin üzerine yazılmaz ve eski klasör `.pre-share-…` soneğiyle yanında kalır. Bu, kurulumda ve bir hesabı açarken, Claude Masaüstü çalışmıyorken yapılır.
- **"Giriş istasyonu" neden var?** Tarayıcıda giriş yaptıktan sonra Claude bir `claude://` bağlantısıyla açılır ve Windows bu bağlantıyı her zaman *normal* Claude penceresine verir. İkinci pencere girişi kendi başına tamamlayamaz. My Little Agent Universe bunu şöyle aşar: normal veri klasörünü kenara alır, temiz bir Claude açar, girişi yapmanızı bekler, sonucu hesabın kendi klasörüne kopyalar ve kenara alınan veriyi geri koyar. Arada yarıda kalırsa bir sonraki açılış her şeyi geri yükler.
- **Verileriniz asla silinmez.** Kenara alınan klasörler sonek alır: `.backup-…`, `.old-…`, `.parked-…`, `.station-…`, `.pre-share-…`. Tam yedek `%USERPROFILE%\claude-backup-<zaman>` klasörüdür. Memnun kalınca kendiniz silebilirsiniz.

## Sınırlamalar

- Yalnızca Windows 10/11. Claude Masaüstü uygulaması gerekir. macOS ve Linux denenmedi (aşağıya bakın: [macOS ve Linux](#macos-ve-linux-denenmedi-destek-bekliyoruz)).
- Tüm Claude pencereleri görev çubuğunda aynı ad ve simgeyle görünür.
- Cowork'ün sanal makinesi aynı anda tek pencerede çalışır.
- `delegate` yalnızca Claude Code ile çalışır (Claude Masaüstü ya da Cowork ile değil) ve hedef hesabın kendi Claude Code girişi olmalıdır.
- Giriş için tarayıcıda claude.ai, eklediğiniz hesapla açık olmalıdır. "Yanlış hesap" sorununun olağan nedeni, tarayıcıda önce başka hesaba giriş yapmış olmaktır.
- Giriş yaparken ya da oturum yenilerken tüm Claude Masaüstü pencereleri kısa süre kapanır.
- Resmî değildir. Anthropic ile bağlantılı değildir ve onun onayını taşımaz; "Claude" Anthropic'in ticari markasıdır. Birden fazla hesap kullanımı hesaplarınız için geçerli koşullara uymalıdır. Bu sizin sorumluluğunuzdadır.

## macOS ve Linux: denenmedi, destek bekliyoruz

My Little Agent Universe yalnızca Windows 10/11 üzerinde yazıldı ve denendi. macOS'ta ya da herhangi bir Linux kabuğunda **denemedik**; bu alanda destek arıyoruz.

- Windows'a özgü parçalar (WMI ile süreç tespiti, `mklink` bağlantıları, robocopy, Appx sorgusu, MSI kurulumu) bu sistemlerde olduğu gibi çalışmaz.
- Temel fikirler (`CLAUDE_CONFIG_DIR`, `--user-data-dir`, giriş istasyonu) taşınabilir, yani bir port mümkün görünüyor. macOS'ta kimlik bilgisi saklama farklıdır; bunun ayrıca kontrol edilmesi gerekir.
- Derleme ve çekirdek testler Linux'ta Mono ile çalışır, ama yalnızca dosya mantığını sahte bir kabukla sınar. Uygulamanın kendisi orada çalıştırılmadı.

macOS ya da Linux kullanıyorsanız denemenize ve gördüklerinizi bir issue olarak yazmanıza, ya da pull request göndermenize bekleriz. Her port için aynı kullanım amacı geçerlidir: kendi bilgisayarınızdaki kendi hesaplarınız.

## Gizlilik

Her şey bilgisayarınızda kalır. Otomatik güncelleme denetimi hariç ağ kodu yoktur: pencere açılırken bu projenin GitHub'daki sürüm listesine tek bir istek (ayarlar menüsünden kapatabilirsiniz, o zaman hiç istek yapılmaz; betikler için `CLAUDE_TOGETHER_NO_UPDATE_CHECK=1` aynı işi görür) ve **Şimdi güncelle**'yi seçtiğinizde bir sürümün indirilmesi. İstek, GitHub'ın istediği gibi User-Agent içinde programın sürümünü taşır, başka hiçbir şey taşımaz: hesap adı, klasör, kimlik yok. Seçiminiz ve atlanan sürüm `%APPDATA%\claude-together\settings.json` içinde tutulur. Bunun dışında `delegate` yalnızca yerel `claude` programını başlatır, o da Anthropic ile her zamanki gibi konuşur. Yukarıdaki klasörleri okur ve yazar, yerel bir günlük tutar: `%APPDATA%\claude-together\app.log`. Claude Masaüstü'nü başlatmak için kurulum klasörünü yerel bir PowerShell sorgusuyla (`Get-AppxPackage`) bulur. **Pencerelerde hava durumu** ya da **Namaz vakitlerinde namaz kıl** seçeneğini açarsanız (ikisi de varsayılan olarak kapalı) program şehrinizi bir kez sorar (ad, koordinatlarını bulmak için open-meteo.com'a gönderilir; yalnızca yaklaşık bir kilometreye yuvarlanmış koordinatlar saklanır). Sonra hava durumu için her yarım saatte open-meteo.com'a, namaz vakitleri için günde bir kez aladhan.com'a tek bir istek yapılır (koordinatlar ve tarih); başka hiçbir şey yoktur, hesap, klasör ya da sohbet de yoktur. `CLAUDE_TOGETHER_NO_ONLINE=1` ikisini de tamamen kapatır. **Ajanların ne yaptığını göster** seçeneğini açarsanız ajanlar sohbetin her adımında `claude-together hook` çalıştırır; o da `%APPDATA%\claude-together\activity` altına sohbet başına küçük bir dosya yazar (durum, kullanılan komut ya da dosya, isteminizin ilk sözcükleri sohbetin adı olarak); program kartları çizmek için bu dosyaları okur. Hiçbir yere gönderilmezler.

## Derleme

Windows'tan başka bir şeye ihtiyacınız yok. .NET Framework ile gelen C# derleyicisi yeterlidir (C# 5, paket yok):

```bat
build.cmd
```

Aynı kaynaklardan `bin\ClaudeTogether.exe` (pencereli) ve `bin\claude-together.exe` (konsol) üretilir. Linux ya da macOS'ta Mono ile `sh build.sh` aynı dosyaları derler, `sh tests/run.sh` çekirdek testlerini çalıştırır.

```
src/        Program.cs, Cli.cs, Installer.cs, Localization.cs
src/Core/   yollar, yapılandırma, yedek, paylaşım, süreç, giriş ve ajan modu mantığı (arayüzsüz)
src/App/    uygulamanın sayfaları (ana ekran, sihirbaz, güncelleme); src/Shared/Ui: denetimler ve pencereler
src/Office/ piksel ofis (model, çalışanlar, çizim, kat denetimi)
src/City/   izometrik şehir (model, trafik, resimler); src/Shared/Gfx: piksel çizimi ve palet
tests/      çekirdek testleri (Mono)
installer/  MSI kaynağı (WiX) ve lisans metni
.github/    derleme, test ve sürüm iş akışı
assets/     uygulama simgesi
```

Çeviriler `src/Localization.cs` içindedir: anahtar İngilizce metin, değer Türkçesidir.

### Kurucu ve sürümler

MSI, `installer/ClaudeTogether.wxs` dosyasından [WiX](https://wixtoolset.org) v5 ile, kullanıcı bazlı bir paket olarak üretilir. Her push'ta [iş akışı](../.github/workflows/build.yml) iki exe'yi derler, çekirdek testleri çalıştırır, MSI'yı üretir, kurar, kurulu CLI ve uygulamayı duman testinden geçirir, kaldırır, taşınabilir dosyalarla `install` ve `uninstall` komutlarını sınar ve dosyaları derleme çıktısı olarak yükler. MSI'yı kendiniz üretmek için (.NET SDK gerekir; `<sürüm>` yerine `src/Cli.cs` içindeki `Version` değerini yazın):

```bat
dotnet tool install --global wix --version 5.0.2
wix extension add --global WixToolset.UI.wixext/5.0.2
build.cmd
wix build installer\ClaudeTogether.wxs -ext WixToolset.UI.wixext -arch x64 ^
  -d Version=<sürüm> -d BinDir=bin -d IconFile=assets\app.ico -d LicenseFile=installer\license.rtf -d LicenseText=LICENSE ^
  -o dist\ClaudeTogether-<sürüm>.msi
```

Sürüm yayınlamak için `src/Cli.cs` içindeki `Version` değerini artırın (sürüm yalnızca burada yazılır; exe'ler ve MSI sürümü buradan alır), commit'leyip `main`'e gönderin. Derleme yeşil olduğunda ve `v<sürüm>` etiketi henüz yoksa iş akışı bu etiketi test edilen commit üzerinde, ardından MSI, taşınabilir zip ve sağlama toplamlarıyla GitHub Release'i kendisi oluşturur. Sürümü değişmeyen push'lar bir şey yayınlamaz. Etiketi elle göndermek de çalışır; iş akışı etiketin sürümle eşleştiğini denetler.

## Katkı

Sorunlar ve pull request'ler memnuniyetle karşılanır. Önce [AGENTS.md](../AGENTS.md) dosyasını okuyun; hem insanlar hem yapay zekâ asistanları için kuralları içerir. Her kaynak dosyanın başındaki telif başlığını koruyun.

## Lisans

[MIT](../LICENSE) © 2026 Rıdvan Gonca. Özel ya da ticari amaçla kullanabilir, değiştirebilir ve paylaşabilirsiniz. Telif bildirimini ("Rıdvan Gonca" adı) kaynak dosyalarda ve lisans metninde koruyun.
