# Öğrenci Yaşam Asistanı · Veritabanı

[ER diyagramını aç](ER-Diyagrami.svg) · [Veri sözlüğü](Veri-Sozlugu.md) · [SQL Server kurulum betiği](Kurulum.sql)

**16 uygulama tablosu**, en az 15 tablo koşulunu karşılıyor. Bu sayıya kullanıcı profillerinin tutulduğu `Kullanicilar` dahil. Identity'nin üç yardımcı tablosu ve EF Core'un migration geçmişi ayrı tutuluyor. İnceleme, API'nin EF Core modeli ile `20261229092459_GorevVeFinansSahipligi` dahil 10 migration'ı kapsıyor. Çalışan SQL Server örneğinin yapısı ayrıca okunmadı.

## Yeni bilgisayarda ilk kurulum

Mevcut projenin veritabanını kullanmaya devam ediyorsan bu betiği çalıştırmana gerek yok. Mevcut kurulumların güncelleme adımları [ana proje kılavuzunda](../README.md).

1. SQL Server Management Studio'da veritabanı oluşturma yetkin olan SQL Server örneğine bağlan. Yeni bir sorgu penceresinde `Kurulum.sql` dosyasını aç.
2. Otomatik işlem modunda hiçbir bölümü seçmeden **F5** ile dosyanın tamamını çalıştır. Betik yalnızca `OgrenciYasamAsistani_Kurulum` adlı yeni veritabanını oluşturur. Bu ad kullanımdaysa işlem durur.
3. Sonuç satırını aşağıdaki tabloyla karşılaştır ve **Mesajlar** bölümünde “Kurulum tamamlandı.” yazısını kontrol et.
4. API'yi yeni veritabanıyla kullanmak için yerel `ConnectionStrings__DefaultConnection` bağlantısında kendi sunucunu ve `Database=OgrenciYasamAsistani_Kurulum` değerini kullan. Bağlantı bilgilerini depoya ekleme. API'yi ve masaüstü uygulamasını başlatıp yeni hesap oluştur.

| Model tablosu | Yabancı anahtar | CHECK | Migration | Ortak kategori |
| ---: | ---: | ---: | ---: | ---: |
| 19 | 23 | 11 | 10 | 17 |

Nesne Gezgini'nde 19 model tablosuna ek olarak `__EFMigrationsHistory` görünür. Kurulum kişisel verileri taşımaz. Migration'lardaki eski deneme hesabı kontrolleri boş kurulumda hesap açılmasını gerektirmez.

Veritabanı oluşturulduktan sonraki adımlar tek işlemde çalışır. Hata durumunda şema değişiklikleri geri alınır. Oluşturulan veritabanı inceleme için kalabilir. Betik hiçbir veritabanını silmez. Yeniden denemeden önce hata mesajını ve hedefi kontrol et.

## İlişkileri okuma

![Ders, görev ve finans tablolarının ilişkileri](ER-Diyagrami.svg)

| Örnek | SQL Server'ın uyguladığı kural |
| --- | --- |
| Dönem → ders → görev | Dersin dönemi, görevin dersi boş olabilir. Bağlantı kurulduğunda birleşik FK, iki kaydın kullanıcı numarasını eşleştirir. |
| Görev → görev tarihleri | Bir görev birden çok güne bağlanabilir. Aynı görev ve tarih ikinci kez yazılamaz. Görev silinirse tarihleri de silinir. |
| Finans hesabı → birikim hedefi | Her hedef tek hesaba bağlıdır. Benzersiz `FinansHesabiId` indeksi nedeniyle hesabın sıfır veya bir hedefi olabilir. |
| Hesap → transfer | Kaynak ve hedef iki ayrı FK ile aynı hesap tablosuna bağlanır. Tutar pozitif, iki hesap farklı olmalıdır. |
| Kategori → bütçe | Kategori boşsa genel bütçedir. Kullanıcı, yıl, ay ve kategori birleşimi benzersizdir. |
| Kullanıcı → dönem | Filtreli benzersiz indeks bir kullanıcıya en fazla bir aktif dönem izni verir. |

Uygulamanın 20 yabancı anahtarından 19'unda silme kuralı `NO ACTION`. Örneğin bağlı çalışma kaydı olan ders silinemez. Tek `CASCADE` ilişkisi görevden tarihlerine gider. Üç Identity yardımcı tablosunda ise kullanıcıya bağlı kayıtlar `CASCADE` ile silinir.

## Normalizasyonu sunarken

**1NF · Her alanda tek değer.** Pazartesi, çarşamba ve cuma yapılacak ödev için `Gorevler` tablosunda bir başlık, `GorevTarihleri` tablosunda üç ayrı satır vardır. Her günün tamamlanma durumu ayrı tutulur. Takvim ile haftalık plan aynı kayıtları okur.

**2NF · Anahtarın tamamına bağımlılık.** Uygulama tablolarının birincil anahtarları tek sütunlu. Doğal birleşik anahtarlara da bakılır. Örneğin çalışma hedefinde dakika miktarı hem derse hem haftaya bağlıdır. Bir derse farklı haftalarda farklı hedefler verilebilir. `(DersId, HaftaBaslangici)` birleşimi benzersizdir.

**3NF · Dolaylı bağımlılıklar.** Çalışma kaydında dersin adı, gelir gider hareketinde kategorinin adı tekrarlanmaz. Bu bilgiler ilgili tablodan alınır. Bakiye ve kalan devamsızlık hakkı kayıtlardan hesaplanır.

**Sahiplik istisnası.** Döneme bağlı bir dersin sahibi dönemden, derse bağlı bir görevin sahibi dersten bulunabilir. Dönemsiz dersler ve ders dışı görevler de bir kullanıcıya ait olduğundan `KullaniciId` ayrıca saklanır. Bağlı satırlardaki bu tekrar birleşik FK ile denetlenir. Identity ayrıca arama için normalleştirilmiş alanlar tutar. Bu nedenle bütün şema için koşulsuz 3NF iddiası yerine bu tasarım kararlarını açıklamak daha doğru olur.

## İnceleme bulguları

- **Ders adı** · API aynı kullanıcı ve dönemde yinelenen ders adını denetliyor. Eşzamanlı iki istek bu kontrolü birlikte geçebilir. İleride mevcut tekrarlar incelendikten sonra `(KullaniciId, DonemId, DersAdi)` için benzersiz indeks değerlendirilebilir. Dönemsiz dersler için NULL davranışı ayrıca korunmalı.
- **Finans sahipliği** · API hesap ve kategori erişimini kullanıcıya göre filtreliyor. Transfer FK'leri tek başına iki hesabın aynı kişiye ait olduğunu kanıtlamaz. Benzer şekilde özel kategori sahipliği yalnızca kategori FK'siyle doğrulanmaz. Doğrudan SQL ile veri girilirse bu kontroller atlanabilir.
- **Türler ve sınırlar** · Para alanları `decimal(18,2)`, takvim tarihleri `date`, ders saatleri `time` türündedir. Çalışma süreleri saniye, haftalık hedefler dakika cinsindendir. [Veri sözlüğü](Veri-Sozlugu.md) her sütunun türünü, boş değer iznini, anahtarları, indeksleri ve CHECK koşullarını gösterir.

## Doğrulama kapsamı

Yerel model testleri son migration ile uyumu ve iki kullanıcı için sorgu üretimini kontrol etti. Kurulumdaki EF Core komutları migration çıktısıyla karşılaştırıldı. Ana betik ve dinamik SQL komutları ScriptDom ile ayrıştırıldı. Canlı SQL Server üzerinde bu betikle yeni veritabanı oluşturma işlemi denenmedi. Yeni migration eklendiğinde betik, son kontrol sayıları, diyagram ve veri sözlüğü birlikte güncellenmeli.
