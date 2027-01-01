# Öğrenci Yaşam Asistanı Otomasyonu

Öğrencinin derslerini, görevlerini, çalışma süresini ve bütçesini takip edeceği C# masaüstü uygulaması. Geliştirme küçük ve çalıştırılabilir adımlarla ilerler.

Yeni bilgisayarda SQL Server kurulumu için [veritabanı kılavuzuna](Veritabani/README.md) bak. [ER diyagramı](Veritabani/ER-Diyagrami.svg) tabloların ilişkilerini, [veri sözlüğü](Veritabani/Veri-Sozlugu.md) sütunları ve kısıtları gösterir.

## Yerel veritabanını güncelleme

SQL Server bağlantısını API'nin yerel geliştirme ayarlarındaki `ConnectionStrings__DefaultConnection` ortam değişkeniyle veya `appsettings.Development.json` içindeki `ConnectionStrings` bölümünün `DefaultConnection` alanıyla tanımla. Bağlantı değerini depoya ekleme.

API kapalıyken çözüm klasöründeki Developer PowerShell'de bekleyen migration'ları uygula.

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet tool restore
dotnet tool run dotnet-ef database update --project .\OgrenciYasamAsistani.Api --startup-project .\OgrenciYasamAsistani.Api
```

## Kullanıcı altyapısı

`KullaniciAltyapisi` migration'ı uygulandığında `Kullanicilar` tablosu ve ona bağlı üç Identity tablosu oluşur. `KullaniciId` her kullanıcıya ait benzersiz numaradır. Aynı e-posta adresi büyük ve küçük harf farkıyla ikinci kez kaydedilemez.

`AspNetUserClaims`, `AspNetUserLogins` ve `AspNetUserTokens` yardımcı tablolardır. Aşağıdaki uygulama tablosu sayısına dahil edilmediler.

### Kayıt, giriş ve profil denemesi

API çalışırken Visual Studio'da `OgrenciYasamAsistani.Api.http` dosyasının başındaki üç isteği sırayla gönder. Örnekler API proje klasöründeki yerel `.env` dosyasından `DENEME_SIFRE` değerini okur. Yeni bir bilgisayarda bu dosyaya `DENEME_SIFRE=` ile başlayan bir satır ekle ve eşittir işaretinden sonra sadece denemede kullanacağın bir şifre yaz. En az 10 karakter, büyük ve küçük harf, rakam ve özel karakter kullan. Şifreyi veya token'ı Git'e ekleme.

1. **Kayıt ol** isteği yeni hesap için `201`, aynı e-posta tekrar kullanılırsa `409` döndürür.
2. **Giriş yap** isteği başarılıysa `200` ve bir erişim token'ı döndürür. Hatalı girişte `401` alırsın.
3. **Profilimi getir** isteği önceki yanıttan token'ı alır ve oturum sahibinin numarasını, adını ve e-postasını gösterir. Geçerli token olmadan `401` döner.

### Dönem ve ders sahipliği

`DersVeDonemSahipligi` migration'ı eski dönem ve dersleri `ogrenci.deneme@example.com` hesabına bağlar. Mevcut örnek kayıtlar varsa bu hesap bulunamadığında güncelleme durur. Boş kurulum için önceden hesap açmak gerekmez.

Her öğrencinin kendi dönemleri ve dersleri vardır. Ders programı, kaynaklar, devamsızlık, çalışma kayıtları ve çalışma hedefleri ilgili ders üzerinden filtrelenir. Bu ekranların API istekleri için önce giriş yap. Yerel HTTP denemelerinde yalnızca örnek bilgiler kullan.

İki hesapla denemek için ilk hesapta bir dönem aç, aktif yap ve ders ekle. Uygulamayı kapatıp yeniden açarak ikinci bir hesap oluştur. Bu hesapta ilk öğrencinin dersleri görünmemeli. İkinci öğrenci aynı adla dönem açıp aktif yapabilmeli. İlk hesaba geri döndüğünde ilk öğrencinin aktif dönemi ve dersleri korunmalı.

### Görev ve finans kayıtlarının sahipliği

`GorevVeFinansSahipligi` güncellemesi derse bağlı görevleri dersin sahibine atar. Önceden ortak olan ders dışı görevleri, finans hesaplarını, özel kategorileri ve bütçeleri `ogrenci.deneme@example.com` hesabına bağlar. Bu kayıtlar varsa ve deneme hesabı bulunamazsa işlem durur. Güncellemeden önce örnek verilerin bu hesaba ait olduğunu kontrol et.

Yeni görevlerin sahibi oturumdan belirlenir. Her tarih, bağlı olduğu görev üzerinden aynı kullanıcıya aittir. Gelir, gider ve birikim kayıtlarının sahibi finans hesabından belirlenir. Transferin iki hesabı da aynı kullanıcıya ait olmalıdır. Hazır kategoriler herkesin kullanımına açıktır. Yalnızca kendi eklediğin kişisel kategorileri düzenleyebilir ve silebilirsin.

İki hesapla kontrol etmek için aşağıdaki adımları izle.

1. İlk hesapta iki güne ders seçmeden görev ekle. Bir günü tamamla. Haftalık planda diğer gün beklemede kalmalı.
2. Bir nakit hesap, kişisel gider kategorisi ve aylık genel bütçe oluştur. Bir gider girip ana sayfadaki bakiyeyi ve kalan bütçeyi kontrol et.
3. Uygulamayı kapatıp ikinci hesapla aç. İlk hesabın görevleri, özel kategorisi ve finans hareketleri görünmemeli. Hazır kategoriler görünmeli. Aynı isimli hesap ve aynı ay için kendi genel bütçeni oluşturabilmelisin.
4. İlk hesaba geri dön. İlk hesabın görev durumları, bakiyesi ve bütçesi aynı kalmalı.

## Uygulamayı çalıştırma

1. Visual Studio'da `OgrenciYasamAsistani.slnx` çözümünü aç.
2. Çözüm klasöründeki terminalde `dotnet run --project .\OgrenciYasamAsistani.Api --launch-profile http` komutuyla API'yi başlat.
3. Başlangıç projesi olarak `OgrenciYasamAsistani` seçiliyken `Ctrl+F5` ile giriş penceresini aç. Hesabın yoksa **Kayıt ol** seçeneğini kullan. Mevcut deneme hesabı için API klasöründeki yerel `.env` dosyasında `DENEME_SIFRE=` sonrasındaki değeri kullan. Oturum süresi dolarsa uygulamayı kapatıp tekrar giriş yap.
4. Sol menüdeki **Takvim** düğmesine bas. Bir günü seçmek için tıkla. Seçime ayrı bir gün eklemek için Ctrl tuşunu basılı tutarak o güne tıkla.
   Sağdaki listede başlıkta yazan günün görevlerini ve tamamlanma durumlarını görebilirsin. **Yenile** ile listeyi tekrar yükleyebilirsin.
   Takvimde turuncu günlerde bekleyen görev vardır. Yeşil günlerde tüm görevler tamamlanmıştır. Seçili günler mavi görünür.
5. Görev başlığını yaz. Dilersen kayıtlı bir ders seç, diğer işler için **Kişisel** seçeneğini bırak. **Görev Ekle** düğmesine basınca kaydedilen gün sayısı takvimin altında görünür ve ders seçimi Kişisel'e döner.
6. **Takvim**, **Ana Sayfa**, **Haftalık Plan** veya **Görevlerim** ekranından bir görev seç. **Tamamla** yalnızca seçilen satırdaki günün durumunu değiştirir. **Geri Al** ile o günü yeniden bekleyen duruma getirebilirsin.
7. **Düzenle** ile seçtiğin görevin başlığını değiştir. Yeni başlık o görevin tüm tarihlerinde görünür. Her günün tamamlanma durumu korunur.
8. **Sil** penceresinde **Sadece bu günü sil** ile seçtiğin tarihi kaldırabilirsin. **Tüm günlerden sil** seçeneği onayından sonra görevi bütün haftalardan kalıcı olarak kaldırır. Tek tarih kaldığında görevi silmek için bu ikinci seçeneği kullan.

## Dönemler, dersler ve devamsızlık

1. **Dönemler** ekranında bir dönem oluştur. Örneğin `2026-2027 Güz`.
2. **Dersler** ekranından bir ders ekle veya mevcut bir dersi seçip **Düzenle** ile dönemini ve devamsızlık limitini belirle. Boş limit, henüz bir sınır belirlenmediği anlamına gelir. Sıfır girilirse hiç devamsızlık hakkı yoktur.
3. **Devamsızlık** tablosunda bir ders seç. Alt bölümde tarihi ve kaçırdığın ders saati sayısını gir. **Kayıt Ekle** ile kaydet. Geçmişten bir satırı seçerek düzeltebilir veya silebilirsin.
4. Örnek kontrol için 14 saat limitli derse 2 ve 3 saatlik iki kayıt ekle. Kullanılan 5, kalan 9 olmalı. İkinci kaydı silince kullanılan 2, kalan 12 olmalı.

Kullanım %80'e ulaşınca durum **Kritik** olur. Limite ulaşınca **Limit doldu** görünür. Aşım varsa kalan hak sıfır gösterilir ve aşım miktarı ayrıca yazılır. Bağlı dersleri olan dönemler, görev veya devamsızlık kaydı bulunan dersler silinemez.

## Haftalık ders programı ve günün özeti

1. **Dönemler** ekranında bir dönem seçip **Aktif Yap** düğmesine bas. İlk kurulumda aktif dönem seçili değildir.
2. **Dersler** ekranında dersleri bu döneme bağla. **Ders Programı** ekranında dönem, ders, gün ve saat aralığını seç. İstersen dersliği de yaz. **Saati Ekle** ile kaydet.
3. Haftanın her günü ayrı bir sütunda gösterilir. Bir derse tıklayıp saatini düzenleyebilir veya o program kaydını silebilirsin. Aynı dönemde ve aynı günde çakışan dersler kaydedilmez. Bir dersin bitişi diğerinin başlangıcı olabilir.
4. **Ana Sayfa** bilgisayarın tarihine göre aktif dönemin bugünkü derslerini listeler. Devam eden ders yeşil renkle vurgulanır. Sonraki dersin saati ve dersliği tablonun altında görünür. Saat kontrolü 15 saniyede bir yapılır. Gün değiştiğinde görevler ve dersler yeniden yüklenir.

Bir dersin programda saati varsa dönemi değiştirmeden önce o dersin saatlerini kaldır. Programa veya kaynaklara bağlı dersler, mevcut kayıtların korunması için silinemez.

## Ders kaynakları

**Ders Kaynakları** ekranında dersi ve türü seç. Başlığı ve içeriği girip kaydet. Listeden seçtiğin notu aynı ekranda okuyabilir, HTTP/HTTPS bağlantılarını ve PDF dosyalarını **Aç** düğmesiyle görüntüleyebilirsin. Yerel PDF için yalnızca dosya yolu saklanır. Dosyayı taşırsan kaynağı düzenleyip yeni yolu seç. Kaynak kaydını silmek bilgisayardaki PDF'yi silmez.

## Çalışma takibi ve hedefler

1. **Çalışma Hedefleri** ekranında haftadan herhangi bir günü seç. Tabloda bir derse tıkla. Saat ve dakikayı girip **Hedef ekle** düğmesine bas. Aynı satırdan hedefi değiştirebilir veya kaldırabilirsin. Her hafta pazartesi başlar ve pazar günü biter.
2. **Çalışma Takibi** ekranında aynı dersi seç. **Başlat** ile süreyi ölç, **Durdur** ile beklet. **Devam et** ile sürdürebilir veya **Kaydet** ile çalışmayı başlangıç gününe yazabilirsin. Sayfa değiştirince süre işlemeye devam eder. **Sıfırla** kaydedilmemiş süreyi temizler.
3. Elle kayıt için tarih ve süreyi girip **Süre ekle** düğmesine bas. Sağdaki geçmişten seçilen kaydın tarihini ve süresini düzenleyebilir veya kaydı silebilirsin. Bir kayıt en az bir saniye, en çok 24 saattir.
4. **Ana Sayfa** bugünün ve haftanın toplamını gösterir. **Çalışma Hedefleri** ders başına kalan süreyi ve ilerlemeyi gösterir. Her dersin hedefe katkısı kendi hedefiyle sınırlıdır. Hedefi olmayan dersler ve hedefi aşan süreler toplam çalışmaya dahildir.

Örnek kontrol için bir derse bu hafta bir saat hedef koy ve bugün 30 dakika kaydet. Başka kaydı olmayan derste %50 ilerleme görünür. Süreyi 45 dakikaya değiştirince %75, kaydı silince %0 görünür. Hedefi silmek çalışma geçmişini etkilemez. Takvimdeki görevler plan olarak kalır.

## Hesaplar, gelir, gider ve transferler

Bu ekranlar TL cinsinden kişisel kayıt tutar, bankaya talimat göndermez. Yerel testlerde yalnızca örnek veriler kullan.

1. **Hesaplarım** ekranında bir nakit ve bir banka hesabı aç. Başlangıç bakiyesi ilk kayıt anındaki paradır. Güncel bakiye için gelirler ve gelen transferler eklenir, giderler ve giden transferler düşülür. Hesap bakiyesi eksiye düşebilir.
2. **Kategoriler** ekranında hazır kategorileri incele veya yeni bir gelir ya da gider kategorisi ekle. Aynı isim iki farklı türde kullanılabilir. İşlem geçmişi bulunan bir kategorinin türü değiştirilemez.
3. **Gelir ve Gider** ekranında hesabı ve kategoriyi seç, tarihi ve pozitif tutarı girip **Ekle** düğmesine bas. Listeyi hesap, kategori ve tarih aralığına göre süzmek için alt satırdaki filtreleri kullan. İki tarih de aralığa dahildir. Özet, listelenen kayıtları toplar.
4. **Hesaplar Arası Transfer** ekranında iki farklı hesap seç. Tek kayıt hem kaynak hem hedef hesaba yansır. Hesap filtresi gelen ve giden transferleri birlikte gösterir. Transferler gelir ve gider toplamlarının dışında kalır.
5. Bir kaydı değiştirmek için tablodan seçip **Düzenle**, ardından **Güncelle** düğmesine bas. **Sil** düğmesi onay ister. Geçmişi olan hesaplar ve kategoriler silinemez.
6. **Ana Sayfa** toplam bakiyeyi, bugünkü harcamayı ve ay başından bugüne kadar olan gelir ve giderleri gösterir.

### Örnek kontrol

Boş bir örnek veritabanında banka hesabına 3.000 TL, cüzdana 500 TL açılış bakiyesi gir. Bankadan cüzdana 500 TL aktar. Bankada 2.500 TL ve cüzdanda 1.000 TL kalmalı. Toplam hâlâ 3.500 TL olmalı. Bugün bankaya 750 TL yatırım getirisi ve cüzdana 150 TL yemek gideri ekle. Ana sayfada toplam 4.100 TL, bugünkü harcama 150 TL, aylık gelir 750 TL ve gider 150 TL görünmeli.

## Bütçeler ve Birikim Hedefleri

**Bütçeler** ekranında ayı seçip genel bir limit veya bir gider kategorisi için limit gir. Aynı ayda her kapsam için tek limit kaydedilir. Kullanım %80'e ulaştığında çubuk turuncu, %100'e ulaştığında kırmızı olur. Ana Sayfa genel bütçede kalan tutarı, uyarıları ve birikim hedeflerini gösterir.

Örneğin ayın tek harcaması 150 TL yemek gideriyse 1.000 TL genel bütçede 850 TL, 180 TL yemek bütçesinde 30 TL kalır. Yemek bütçesi uyarı verir. Toplam gider 150 TL olarak kalır.

**Birikim Hedefleri** ekranında hedef adı, tutar ve hesap seç. Tarih isteğe bağlıdır. Her hesap tek bir hedefe bağlanabilir. Seçtiğin hesabın tüm bakiyesi birikime sayılır. Örneğin 2.000 TL hedefli boş hesaba 500 TL aktardığında ilerleme %25 olur. Bu transfer bütçeden düşmez. Bir hedefi silmek hesabı ve hareketlerini korur.

## Görevlerim

Sol menüden **Görevlerim** ekranını aç. Tarih filtreleri API'nin çalıştığı bilgisayarın tarihini kullanır.

- **Gecikenler** bugünden önceki tamamlanmamış görevleri gösterir.
- **Bugün** bugünün bekleyen ve tamamlanan görevlerini gösterir.
- **Yaklaşanlar** yarından başlayarak yedi gün boyunca bekleyen görevleri gösterir.

Geciken veya yaklaşan bir görevi tamamladığında ilgili satır bu listeden çıkar. İşlemi geri almak için Takvim'de görevin gününü seçebilirsin.

## Veriler

Ders ekranı, ASP.NET Core Web API üzerinden dersleri SQL Server'a kaydeder ve listeler. Görevin başlığı ve isteğe bağlı `DersId` değeri bir kez saklanır. Kişisel görevlerde `DersId` alanı `NULL` kalır. Her seçilen gün için ayrı bir tarih kaydı tutulur. Tüm ekranlar aynı kayıtları kullanır.

## Rapor paylaşımı

Raporlar ekranında haftalık plan, çalışma, devamsızlık, bütçe veya birikim raporu oluştur. **E-posta ile paylaş** düğmesi, önizlemedeki raporu PDF olarak ekler. Alıcıyı, konuyu ve mesajı kontrol ettikten sonra **Gönder** düğmesine basıp alıcıyı onayla.

Gönderim için Gmail adresi ve iki adımlı doğrulama açık olan bir Google hesabında oluşturulan [uygulama şifresi](https://myaccount.google.com/apppasswords) gerekir. Bu seçenek bazı hesaplarda kapalı olabilir. Normal hesap parolanı kullanma. Şifreyi koda veya ayar dosyalarına ekleme. Masaüstü uygulaması PDF'yi bellekte hazırlar ve doğrudan Gmail'e gönderir. Gönderim bilgileri proje veritabanına kaydedilmez.

## İlerleme

| Ölçü | Mevcut | Nihai hedef |
| --- | ---: | ---: |
| Uygulama tablosu | 16 (`Dersler`, `Gorevler`, `GorevTarihleri`, `Donemler`, `DevamsizlikKayitlari`, `DersProgramlari`, `DersKaynaklari`, `CalismaKayitlari`, `CalismaHedefleri`, `FinansHesaplari`, `GelirGiderKategorileri`, `GelirGiderIslemleri`, `HesapTransferleri`, `Butceler`, `BirikimHedefleri`, `Kullanicilar`) | En az 15 |
| WinForms formu | 22 (giriş ve kayıt, ana pencere, ana sayfa, ders ekranı, görev takvimi, haftalık plan, görev silme, Görevlerim, Dönemler, Devamsızlık, Ders Programı, Ders Kaynakları, Çalışma Takibi, Çalışma Hedefleri, Hesaplarım, Kategoriler, Gelir ve Gider, Hesaplar Arası Transfer, Bütçeler, Birikim Hedefleri, Raporlar, Rapor paylaşımı) | En az 15 |

Sol menüdeki sayfalar aynı pencerenin içerik alanında açılır. Sayfa değiştirirken girilen bilgiler korunur. Ana Sayfa bugünkü görevleri ve kaçının tamamlandığını gösterir. Takvimden Ana Sayfa’ya veya Haftalık Plan’a dönünce ilgili liste yenilenir. Haftalık Plan’da **Yenile** düğmesi de kullanılabilir.
