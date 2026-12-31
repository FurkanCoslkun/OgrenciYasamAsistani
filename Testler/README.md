# Öğrenci Yaşam Asistanı testleri

Çözümün bulunduğu klasörde Windows ve .NET 10 SDK ile çalıştırılır. Uygulamanın açık olması gerekmez. Test projeleri normal uygulama başlangıcına dahil değildir.

## SQL Express ile API testi

```powershell
dotnet run --project .\Testler\Api
```

Windows hesabı yerel `.\SQLEXPRESS` üzerinde veritabanı oluşturabilmeli. Test kendi rastgele isimli `OyaTest_` veritabanını oluşturur, migration'ları uygular ve API'yi boş bir yerel portta çalıştırır. İki örnek öğrenciyle giriş, kayıt ayrımı, ekleme, düzenleme, silme ve hesaplama senaryolarını sınar. Uygulamanın kendi veritabanı kullanılmaz.

Normal çalışmada ve test hatalarında geçici veritabanı sonunda kaldırılır. İşlem zorla kapatılırsa geçici veritabanı kalabilir. Tamamlandığında geçici veritabanının kaldırıldığına ilişkin satırı kontrol et.

## SQL bağlantısı olmadan

```powershell
dotnet run --project .\Testler\Api -- --yerel
```

Hesap hareketleri, bütçe, birikim, iki kullanıcı için sorgu üretimi ve migration uyumunu kontrol eder. SQL Server'a kayıt yazmaz.

## Masaüstü hesaplamaları ve raporlar

```powershell
dotnet run --project .\Testler\Masaustu
```

Projedeki DevExpress paketlerini kullanır. Kronometreyi test saatiyle sınar. Hedef ilerlemesi ve devamsızlık uyarılarını doğrular. Beş rapor türünü ve boş haftalık planı PDF olarak bellekte üretir. E-postayı geçici bir klasöre yazar, eki üretilen PDF ile karşılaştırır ve test klasörünü kaldırır. Gmail'e bağlanmaz.

Her test programı hata durumunda ayrıntıyı terminale yazıp çıkış kodu 1 ile sonlanır.
