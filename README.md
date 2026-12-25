# Öğrenci Yaşam Asistanı Otomasyonu

Öğrencinin derslerini, görevlerini, çalışma süresini ve bütçesini takip edeceği C# masaüstü uygulaması. Geliştirme küçük ve çalıştırılabilir adımlarla ilerler.

## Yerel veritabanını güncelleme

SQL Server bağlantısını API'nin yerel geliştirme ayarlarındaki `ConnectionStrings__DefaultConnection` ortam değişkeniyle veya `appsettings.Development.json` içindeki `ConnectionStrings` bölümünün `DefaultConnection` alanıyla tanımla. Bağlantı değerini depoya ekleme.

API kapalıyken çözüm klasöründeki Developer PowerShell'de bekleyen migration'ları uygula.

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet tool restore
dotnet tool run dotnet-ef database update --project .\OgrenciYasamAsistani.Api --startup-project .\OgrenciYasamAsistani.Api
```

## Uygulamayı çalıştırma

1. Visual Studio'da `OgrenciYasamAsistani.slnx` çözümünü aç.
2. Çözüm klasöründeki terminalde `dotnet run --project .\OgrenciYasamAsistani.Api --launch-profile http` komutuyla API'yi başlat.
3. Başlangıç projesi olarak `OgrenciYasamAsistani` seçiliyken `Ctrl+F5` ile ana pencereyi aç.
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

## Görevlerim

Sol menüden **Görevlerim** ekranını aç. Tarih filtreleri API'nin çalıştığı bilgisayarın tarihini kullanır.

- **Gecikenler** bugünden önceki tamamlanmamış görevleri gösterir.
- **Bugün** bugünün bekleyen ve tamamlanan görevlerini gösterir.
- **Yaklaşanlar** yarından başlayarak yedi gün boyunca bekleyen görevleri gösterir.

Geciken veya yaklaşan bir görevi tamamladığında ilgili satır bu listeden çıkar. İşlemi geri almak için Takvim'de görevin gününü seçebilirsin.

## Veriler

Ders ekranı, ASP.NET Core Web API üzerinden dersleri SQL Server'a kaydeder ve listeler. Görevin başlığı ve isteğe bağlı `DersId` değeri bir kez saklanır. Kişisel görevlerde `DersId` alanı `NULL` kalır. Her seçilen gün için ayrı bir tarih kaydı tutulur. Tüm ekranlar aynı kayıtları kullanır.

## İlerleme

| Ölçü | Mevcut | Nihai hedef |
| --- | ---: | ---: |
| Veri tablosu | 9 (`Dersler`, `Gorevler`, `GorevTarihleri`, `Donemler`, `DevamsizlikKayitlari`, `DersProgramlari`, `DersKaynaklari`, `CalismaKayitlari`, `CalismaHedefleri`) | En az 15 |
| WinForms formu | 13 (ana pencere, ana sayfa, ders ekranı, görev takvimi, haftalık plan, görev silme, Görevlerim, Dönemler, Devamsızlık, Ders Programı, Ders Kaynakları, Çalışma Takibi ve Çalışma Hedefleri) | En az 15 |

Sol menüdeki sayfalar aynı pencerenin içerik alanında açılır. Sayfa değiştirirken girilen bilgiler korunur. Ana Sayfa bugünkü görevleri ve kaçının tamamlandığını gösterir. Takvimden Ana Sayfa’ya veya Haftalık Plan’a dönünce ilgili liste yenilenir. Haftalık Plan’da **Yenile** düğmesi de kullanılabilir.
