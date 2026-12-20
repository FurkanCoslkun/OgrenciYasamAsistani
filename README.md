# Öğrenci Yaşam Asistanı Otomasyonu

Öğrencinin derslerini, görevlerini, çalışma süresini ve bütçesini takip edeceği C# masaüstü uygulaması. Geliştirme küçük ve çalıştırılabilir adımlarla ilerler.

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
| Veri tablosu | 3 (`Dersler`, `Gorevler`, `GorevTarihleri`) | En az 15 |
| WinForms formu | 7 (ana pencere, ana sayfa, ders ekranı, görev takvimi, haftalık plan, görev silme ve Görevlerim) | En az 15 |

Sol menüdeki sayfalar aynı pencerenin içerik alanında açılır. Sayfa değiştirirken girilen bilgiler korunur. Ana Sayfa bugünkü görevleri ve kaçının tamamlandığını gösterir. Takvimden Ana Sayfa’ya veya Haftalık Plan’a dönünce ilgili liste yenilenir. Haftalık Plan’da **Yenile** düğmesi de kullanılabilir.
