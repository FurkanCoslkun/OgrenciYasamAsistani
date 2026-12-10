# Öğrenci Yaşam Asistanı Otomasyonu

Öğrencinin derslerini, görevlerini, çalışma süresini ve bütçesini takip edeceği C# masaüstü uygulaması. Geliştirme küçük ve çalıştırılabilir adımlarla ilerler.

## Uygulamayı çalıştırma

1. Visual Studio'da `OgrenciYasamAsistani.slnx` çözümünü aç.
2. Çözüm klasöründeki terminalde `dotnet run --project .\OgrenciYasamAsistani.Api --launch-profile http` komutuyla API'yi başlat.
3. Başlangıç projesi olarak `OgrenciYasamAsistani` seçiliyken `Ctrl+F5` ile ders ekranını aç.
4. **Takvim** düğmesine bas. Bir günü seçmek için tıkla. Seçime ayrı bir gün eklemek için Ctrl tuşunu basılı tutarak o güne tıkla.
5. Görev başlığını yaz ve **Görev Ekle** düğmesine bas. Kaydedilen gün sayısı takvimin altında görünür.

## Geliştirme sırası

Ders ekranı, ASP.NET Core Web API üzerinden dersleri SQL Server'a kaydeder ve listeler. Takvimden eklenen görevin başlığı bir kez, seçilen günler ise ayrı tarih kayıtları olarak saklanır. Sonraki adım aynı kayıtları haftalık planda göstermektir.

## İlerleme

| Ölçü | Mevcut | Nihai hedef |
| --- | ---: | ---: |
| Veri tablosu | 3 (`Dersler`, `Gorevler`, `GorevTarihleri`) | En az 15 |
| WinForms formu | 2 (ders ekranı ve görev takvimi) | En az 15 |
