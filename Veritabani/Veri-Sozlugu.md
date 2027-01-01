# Veri sözlüğü

[İnceleme ve kurulum](README.md) · [ER diyagramı](ER-Diyagrami.svg)

EF Core ilişkisel modelinde 19 tablo, 100 sütun, 23 yabancı anahtar ve 11 CHECK kısıtı var. Anahtarların oluşturduğu indeksler dışında 28 indeks bulunuyor. Bunların 10 tanesi benzersiz. EF Core'un kendi migration geçmişi bu sayılara dahil değil.

**PK** birincil anahtarı, **FK** yabancı anahtarı, **AK** ise birleşik referans için tanımlanmış ek benzersiz anahtarı gösterir. Birden fazla alanı kapsayan FK satırlarında sütunlar aynı sırayla eşleşir. **NO ACTION** bağlı kayıt varken silmeyi engeller. **CASCADE** bağlı kayıtları da siler.

## Kullanıcı, ders ve görevler

### Kullanicilar

| Sütun | SQL Server türü | NULL olabilir | Anahtar |
| --- | --- | --- | --- |
| KullaniciId | `int` | Hayır | PK |
| AccessFailedCount | `int` | Hayır | — |
| AdSoyad | `nvarchar(100)` | Hayır | — |
| ConcurrencyStamp | `nvarchar(max)` | Evet | — |
| Email | `nvarchar(256)` | Hayır | — |
| EmailConfirmed | `bit` | Hayır | — |
| LockoutEnabled | `bit` | Hayır | — |
| LockoutEnd | `datetimeoffset` | Evet | — |
| NormalizedEmail | `nvarchar(256)` | Hayır | — |
| NormalizedUserName | `nvarchar(256)` | Evet | — |
| PasswordHash | `nvarchar(max)` | Evet | — |
| PhoneNumber | `nvarchar(max)` | Evet | — |
| PhoneNumberConfirmed | `bit` | Hayır | — |
| SecurityStamp | `nvarchar(max)` | Evet | — |
| TwoFactorEnabled | `bit` | Hayır | — |
| UserName | `nvarchar(256)` | Evet | — |

- **PK** `KullaniciId`
- **Benzersiz indeks** `NormalizedEmail`
- **Benzersiz indeks** `NormalizedUserName` · Filtre `[NormalizedUserName] IS NOT NULL`

### Donemler

| Sütun | SQL Server türü | NULL olabilir | Anahtar |
| --- | --- | --- | --- |
| DonemId | `int` | Hayır | PK |
| AktifMi | `bit` | Hayır | — |
| DonemAdi | `nvarchar(60)` | Hayır | — |
| KullaniciId | `int` | Hayır | FK1 |

- **AK** `DonemId, KullaniciId`
- **PK** `DonemId`
- **FK1** `KullaniciId` → `Kullanicilar(KullaniciId)` · NO ACTION
- **Benzersiz indeks** `KullaniciId` · Filtre `[AktifMi] = 1`
- **Benzersiz indeks** `KullaniciId, DonemAdi`

### Dersler

| Sütun | SQL Server türü | NULL olabilir | Anahtar |
| --- | --- | --- | --- |
| DersId | `int` | Hayır | PK |
| DersAdi | `nvarchar(100)` | Hayır | — |
| DevamsizlikLimiti | `int` | Evet | — |
| DonemId | `int` | Evet | FK1 |
| KullaniciId | `int` | Hayır | FK1, FK2 |

- **AK** `DersId, KullaniciId`
- **PK** `DersId`
- **FK1** `DonemId, KullaniciId` → `Donemler(DonemId, KullaniciId)` · NO ACTION
- **FK2** `KullaniciId` → `Kullanicilar(KullaniciId)` · NO ACTION
- **İndeks** `DonemId, KullaniciId`
- **İndeks** `KullaniciId`
- **CHECK** `[DevamsizlikLimiti] >= 0`

### DersProgramlari

| Sütun | SQL Server türü | NULL olabilir | Anahtar |
| --- | --- | --- | --- |
| DersProgramiId | `int` | Hayır | PK |
| BaslangicSaati | `time` | Hayır | — |
| BitisSaati | `time` | Hayır | — |
| DersId | `int` | Hayır | FK1 |
| Derslik | `nvarchar(80)` | Evet | — |
| Gun | `int` | Hayır | — |

- **PK** `DersProgramiId`
- **FK1** `DersId` → `Dersler(DersId)` · NO ACTION
- **İndeks** `DersId`
- **İndeks** `Gun, BaslangicSaati`
- **CHECK** `[Gun] BETWEEN 0 AND 6 AND [BaslangicSaati] < [BitisSaati]`

### DersKaynaklari

| Sütun | SQL Server türü | NULL olabilir | Anahtar |
| --- | --- | --- | --- |
| DersKaynagiId | `int` | Hayır | PK |
| Baslik | `nvarchar(150)` | Hayır | — |
| DersId | `int` | Hayır | FK1 |
| Icerik | `nvarchar(4000)` | Hayır | — |
| KaynakTuru | `nvarchar(20)` | Hayır | — |

- **PK** `DersKaynagiId`
- **FK1** `DersId` → `Dersler(DersId)` · NO ACTION
- **İndeks** `DersId`

### DevamsizlikKayitlari

| Sütun | SQL Server türü | NULL olabilir | Anahtar |
| --- | --- | --- | --- |
| DevamsizlikKaydiId | `int` | Hayır | PK |
| DersId | `int` | Hayır | FK1 |
| DersSaati | `int` | Hayır | — |
| Tarih | `date` | Hayır | — |

- **PK** `DevamsizlikKaydiId`
- **FK1** `DersId` → `Dersler(DersId)` · NO ACTION
- **İndeks** `DersId, Tarih`
- **CHECK** `[DersSaati] > 0`

### CalismaKayitlari

| Sütun | SQL Server türü | NULL olabilir | Anahtar |
| --- | --- | --- | --- |
| CalismaKaydiId | `int` | Hayır | PK |
| DersId | `int` | Hayır | FK1 |
| SureSaniye | `int` | Hayır | — |
| Tarih | `date` | Hayır | — |

- **PK** `CalismaKaydiId`
- **FK1** `DersId` → `Dersler(DersId)` · NO ACTION
- **İndeks** `DersId, Tarih`
- **CHECK** `[SureSaniye] BETWEEN 1 AND 86400`

### CalismaHedefleri

| Sütun | SQL Server türü | NULL olabilir | Anahtar |
| --- | --- | --- | --- |
| CalismaHedefiId | `int` | Hayır | PK |
| DersId | `int` | Hayır | FK1 |
| HaftaBaslangici | `date` | Hayır | — |
| HedefDakika | `int` | Hayır | — |

- **PK** `CalismaHedefiId`
- **FK1** `DersId` → `Dersler(DersId)` · NO ACTION
- **Benzersiz indeks** `DersId, HaftaBaslangici`
- **CHECK** `[HedefDakika] BETWEEN 1 AND 10080`

### Gorevler

| Sütun | SQL Server türü | NULL olabilir | Anahtar |
| --- | --- | --- | --- |
| GorevId | `int` | Hayır | PK |
| Baslik | `nvarchar(150)` | Hayır | — |
| DersId | `int` | Evet | FK1 |
| KullaniciId | `int` | Hayır | FK1, FK2 |

- **PK** `GorevId`
- **FK1** `DersId, KullaniciId` → `Dersler(DersId, KullaniciId)` · NO ACTION
- **FK2** `KullaniciId` → `Kullanicilar(KullaniciId)` · NO ACTION
- **İndeks** `DersId, KullaniciId`
- **İndeks** `KullaniciId`

### GorevTarihleri

| Sütun | SQL Server türü | NULL olabilir | Anahtar |
| --- | --- | --- | --- |
| GorevTarihiId | `int` | Hayır | PK |
| GorevId | `int` | Hayır | FK1 |
| TamamlandiMi | `bit` | Hayır | — |
| Tarih | `date` | Hayır | — |

- **PK** `GorevTarihiId`
- **FK1** `GorevId` → `Gorevler(GorevId)` · CASCADE
- **Benzersiz indeks** `GorevId, Tarih`

## Finans

### FinansHesaplari

| Sütun | SQL Server türü | NULL olabilir | Anahtar |
| --- | --- | --- | --- |
| FinansHesabiId | `int` | Hayır | PK |
| BaslangicBakiyesi | `decimal(18,2)` | Hayır | — |
| HesapAdi | `nvarchar(80)` | Hayır | — |
| HesapTuru | `nvarchar(10)` | Hayır | — |
| KullaniciId | `int` | Hayır | FK1 |

- **PK** `FinansHesabiId`
- **FK1** `KullaniciId` → `Kullanicilar(KullaniciId)` · NO ACTION
- **Benzersiz indeks** `KullaniciId, HesapAdi`
- **CHECK** `[HesapTuru] IN ('Nakit', 'Banka')`

### GelirGiderKategorileri

| Sütun | SQL Server türü | NULL olabilir | Anahtar |
| --- | --- | --- | --- |
| GelirGiderKategoriId | `int` | Hayır | PK |
| IslemTuru | `nvarchar(5)` | Hayır | — |
| KategoriAdi | `nvarchar(60)` | Hayır | — |
| KullaniciId | `int` | Evet | FK1 |

- **PK** `GelirGiderKategoriId`
- **FK1** `KullaniciId` → `Kullanicilar(KullaniciId)` · NO ACTION
- **Benzersiz indeks** `KullaniciId, IslemTuru, KategoriAdi`
- **CHECK** `[IslemTuru] IN ('Gelir', 'Gider')`

### GelirGiderIslemleri

| Sütun | SQL Server türü | NULL olabilir | Anahtar |
| --- | --- | --- | --- |
| GelirGiderIslemiId | `int` | Hayır | PK |
| Aciklama | `nvarchar(250)` | Evet | — |
| FinansHesabiId | `int` | Hayır | FK1 |
| GelirGiderKategoriId | `int` | Hayır | FK2 |
| Tarih | `date` | Hayır | — |
| Tutar | `decimal(18,2)` | Hayır | — |

- **PK** `GelirGiderIslemiId`
- **FK1** `FinansHesabiId` → `FinansHesaplari(FinansHesabiId)` · NO ACTION
- **FK2** `GelirGiderKategoriId` → `GelirGiderKategorileri(GelirGiderKategoriId)` · NO ACTION
- **İndeks** `FinansHesabiId, Tarih`
- **İndeks** `GelirGiderKategoriId`
- **İndeks** `Tarih`
- **CHECK** `[Tutar] > 0`

### HesapTransferleri

| Sütun | SQL Server türü | NULL olabilir | Anahtar |
| --- | --- | --- | --- |
| HesapTransferiId | `int` | Hayır | PK |
| Aciklama | `nvarchar(250)` | Evet | — |
| HedefHesapId | `int` | Hayır | FK1 |
| KaynakHesapId | `int` | Hayır | FK2 |
| Tarih | `date` | Hayır | — |
| Tutar | `decimal(18,2)` | Hayır | — |

- **PK** `HesapTransferiId`
- **FK1** `HedefHesapId` → `FinansHesaplari(FinansHesabiId)` · NO ACTION
- **FK2** `KaynakHesapId` → `FinansHesaplari(FinansHesabiId)` · NO ACTION
- **İndeks** `HedefHesapId`
- **İndeks** `KaynakHesapId`
- **İndeks** `Tarih`
- **CHECK** `[Tutar] > 0 AND [KaynakHesapId] <> [HedefHesapId]`

### Butceler

| Sütun | SQL Server türü | NULL olabilir | Anahtar |
| --- | --- | --- | --- |
| ButceId | `int` | Hayır | PK |
| Ay | `int` | Hayır | — |
| GelirGiderKategoriId | `int` | Evet | FK1 |
| KullaniciId | `int` | Hayır | FK2 |
| LimitTutar | `decimal(18,2)` | Hayır | — |
| Yil | `int` | Hayır | — |

- **PK** `ButceId`
- **FK1** `GelirGiderKategoriId` → `GelirGiderKategorileri(GelirGiderKategoriId)` · NO ACTION
- **FK2** `KullaniciId` → `Kullanicilar(KullaniciId)` · NO ACTION
- **İndeks** `GelirGiderKategoriId`
- **Benzersiz indeks** `KullaniciId, Yil, Ay, GelirGiderKategoriId`
- **CHECK** `[Yil] BETWEEN 1 AND 9999 AND [Ay] BETWEEN 1 AND 12 AND [LimitTutar] > 0`

### BirikimHedefleri

| Sütun | SQL Server türü | NULL olabilir | Anahtar |
| --- | --- | --- | --- |
| BirikimHedefiId | `int` | Hayır | PK |
| FinansHesabiId | `int` | Hayır | FK1 |
| HedefAdi | `nvarchar(100)` | Hayır | — |
| HedefTarihi | `date` | Evet | — |
| HedefTutar | `decimal(18,2)` | Hayır | — |

- **PK** `BirikimHedefiId`
- **FK1** `FinansHesabiId` → `FinansHesaplari(FinansHesabiId)` · NO ACTION
- **Benzersiz indeks** `FinansHesabiId`
- **CHECK** `[HedefTutar] > 0`

## Identity yardımcı tabloları

### AspNetUserClaims

| Sütun | SQL Server türü | NULL olabilir | Anahtar |
| --- | --- | --- | --- |
| Id | `int` | Hayır | PK |
| ClaimType | `nvarchar(max)` | Evet | — |
| ClaimValue | `nvarchar(max)` | Evet | — |
| UserId | `int` | Hayır | FK1 |

- **PK** `Id`
- **FK1** `UserId` → `Kullanicilar(KullaniciId)` · CASCADE
- **İndeks** `UserId`

### AspNetUserLogins

| Sütun | SQL Server türü | NULL olabilir | Anahtar |
| --- | --- | --- | --- |
| LoginProvider | `nvarchar(128)` | Hayır | PK |
| ProviderKey | `nvarchar(128)` | Hayır | PK |
| ProviderDisplayName | `nvarchar(max)` | Evet | — |
| UserId | `int` | Hayır | FK1 |

- **PK** `LoginProvider, ProviderKey`
- **FK1** `UserId` → `Kullanicilar(KullaniciId)` · CASCADE
- **İndeks** `UserId`

### AspNetUserTokens

| Sütun | SQL Server türü | NULL olabilir | Anahtar |
| --- | --- | --- | --- |
| UserId | `int` | Hayır | PK, FK1 |
| LoginProvider | `nvarchar(128)` | Hayır | PK |
| Name | `nvarchar(128)` | Hayır | PK |
| Value | `nvarchar(max)` | Evet | — |

- **PK** `UserId, LoginProvider, Name`
- **FK1** `UserId` → `Kullanicilar(KullaniciId)` · CASCADE
