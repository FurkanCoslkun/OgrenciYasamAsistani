-- Öğrenci Yaşam Asistanı | SQL Server | Yalnızca ilk kurulum
-- SSMS'de dosyanın tamamını tek seferde çalıştırın. Hedef önceden varsa işlem durur.
-- EF Core tarafından oluşturulan her komut yeni veritabanında ayrı derlenir.
-- Son migration: 20261229092459_GorevVeFinansSahipligi
IF @@TRANCOUNT <> 0 OR (@@OPTIONS & 2) = 2
BEGIN
    RAISERROR(N'Yeni bir sorgu penceresinde otomatik işlem modunu kullanın.', 16, 1);
    RETURN;
END;
USE [master];
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;

IF DB_ID(N'OgrenciYasamAsistani_Kurulum') IS NOT NULL
    THROW 51011, N'Hedef zaten var. Mevcut veritabanına kurulum yapılmadı.', 1;

BEGIN TRY
    EXEC(N'CREATE DATABASE [OgrenciYasamAsistani_Kurulum]');
    BEGIN TRANSACTION;

    -- EF Core tarihçe tablosu
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
IF OBJECT_ID(N''[__EFMigrationsHistory]'') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
';

    -- 01 / 20261129100937_DerslerTablosu
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE TABLE [Dersler] (
    [DersId] int NOT NULL IDENTITY,
    [DersAdi] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_Dersler] PRIMARY KEY ([DersId])
);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N''20261129100937_DerslerTablosu'', N''10.0.16'');
';

    -- 02 / 20261209202511_GorevVeGorevTarihleri
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE TABLE [Gorevler] (
    [GorevId] int NOT NULL IDENTITY,
    [Baslik] nvarchar(150) NOT NULL,
    [DersId] int NULL,
    CONSTRAINT [PK_Gorevler] PRIMARY KEY ([GorevId]),
    CONSTRAINT [FK_Gorevler_Dersler_DersId] FOREIGN KEY ([DersId]) REFERENCES [Dersler] ([DersId])
);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE TABLE [GorevTarihleri] (
    [GorevTarihiId] int NOT NULL IDENTITY,
    [GorevId] int NOT NULL,
    [Tarih] date NOT NULL,
    [TamamlandiMi] bit NOT NULL,
    CONSTRAINT [PK_GorevTarihleri] PRIMARY KEY ([GorevTarihiId]),
    CONSTRAINT [FK_GorevTarihleri_Gorevler_GorevId] FOREIGN KEY ([GorevId]) REFERENCES [Gorevler] ([GorevId]) ON DELETE CASCADE
);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE INDEX [IX_Gorevler_DersId] ON [Gorevler] ([DersId]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE UNIQUE INDEX [IX_GorevTarihleri_GorevId_Tarih] ON [GorevTarihleri] ([GorevId], [Tarih]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N''20261209202511_GorevVeGorevTarihleri'', N''10.0.16'');
';

    -- 03 / 20261223193138_DonemVeDevamsizlik
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [Dersler] ADD [DevamsizlikLimiti] int NULL;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [Dersler] ADD [DonemId] int NULL;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE TABLE [DevamsizlikKayitlari] (
    [DevamsizlikKaydiId] int NOT NULL IDENTITY,
    [DersId] int NOT NULL,
    [Tarih] date NOT NULL,
    [DersSaati] int NOT NULL,
    CONSTRAINT [PK_DevamsizlikKayitlari] PRIMARY KEY ([DevamsizlikKaydiId]),
    CONSTRAINT [CK_Devamsizlik_Saat] CHECK ([DersSaati] > 0),
    CONSTRAINT [FK_DevamsizlikKayitlari_Dersler_DersId] FOREIGN KEY ([DersId]) REFERENCES [Dersler] ([DersId]) ON DELETE NO ACTION
);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE TABLE [Donemler] (
    [DonemId] int NOT NULL IDENTITY,
    [DonemAdi] nvarchar(60) NOT NULL,
    CONSTRAINT [PK_Donemler] PRIMARY KEY ([DonemId])
);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE INDEX [IX_Dersler_DonemId] ON [Dersler] ([DonemId]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [Dersler] ADD CONSTRAINT [CK_Ders_Limit] CHECK ([DevamsizlikLimiti] >= 0);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE INDEX [IX_DevamsizlikKayitlari_DersId_Tarih] ON [DevamsizlikKayitlari] ([DersId], [Tarih]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE UNIQUE INDEX [IX_Donemler_DonemAdi] ON [Donemler] ([DonemAdi]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [Dersler] ADD CONSTRAINT [FK_Dersler_Donemler_DonemId] FOREIGN KEY ([DonemId]) REFERENCES [Donemler] ([DonemId]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N''20261223193138_DonemVeDevamsizlik'', N''10.0.16'');
';

    -- 04 / 20261224195644_DersProgramiVeKaynaklar
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [Donemler] ADD [AktifMi] bit NOT NULL DEFAULT CAST(0 AS bit);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE TABLE [DersKaynaklari] (
    [DersKaynagiId] int NOT NULL IDENTITY,
    [DersId] int NOT NULL,
    [Baslik] nvarchar(150) NOT NULL,
    [KaynakTuru] nvarchar(20) NOT NULL,
    [Icerik] nvarchar(4000) NOT NULL,
    CONSTRAINT [PK_DersKaynaklari] PRIMARY KEY ([DersKaynagiId]),
    CONSTRAINT [FK_DersKaynaklari_Dersler_DersId] FOREIGN KEY ([DersId]) REFERENCES [Dersler] ([DersId]) ON DELETE NO ACTION
);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE TABLE [DersProgramlari] (
    [DersProgramiId] int NOT NULL IDENTITY,
    [DersId] int NOT NULL,
    [Gun] int NOT NULL,
    [BaslangicSaati] time NOT NULL,
    [BitisSaati] time NOT NULL,
    [Derslik] nvarchar(80) NULL,
    CONSTRAINT [PK_DersProgramlari] PRIMARY KEY ([DersProgramiId]),
    CONSTRAINT [CK_Program_GunSaat] CHECK ([Gun] BETWEEN 0 AND 6 AND [BaslangicSaati] < [BitisSaati]),
    CONSTRAINT [FK_DersProgramlari_Dersler_DersId] FOREIGN KEY ([DersId]) REFERENCES [Dersler] ([DersId]) ON DELETE NO ACTION
);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE UNIQUE INDEX [IX_Donemler_AktifMi] ON [Donemler] ([AktifMi]) WHERE [AktifMi] = 1;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE INDEX [IX_DersKaynaklari_DersId] ON [DersKaynaklari] ([DersId]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE INDEX [IX_DersProgramlari_DersId] ON [DersProgramlari] ([DersId]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE INDEX [IX_DersProgramlari_Gun_BaslangicSaati] ON [DersProgramlari] ([Gun], [BaslangicSaati]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N''20261224195644_DersProgramiVeKaynaklar'', N''10.0.16'');
';

    -- 05 / 20261225111234_CalismaTakibiVeHedefler
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE TABLE [CalismaHedefleri] (
    [CalismaHedefiId] int NOT NULL IDENTITY,
    [DersId] int NOT NULL,
    [HaftaBaslangici] date NOT NULL,
    [HedefDakika] int NOT NULL,
    CONSTRAINT [PK_CalismaHedefleri] PRIMARY KEY ([CalismaHedefiId]),
    CONSTRAINT [CK_Hedef_Dakika] CHECK ([HedefDakika] BETWEEN 1 AND 10080),
    CONSTRAINT [FK_CalismaHedefleri_Dersler_DersId] FOREIGN KEY ([DersId]) REFERENCES [Dersler] ([DersId]) ON DELETE NO ACTION
);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE TABLE [CalismaKayitlari] (
    [CalismaKaydiId] int NOT NULL IDENTITY,
    [DersId] int NOT NULL,
    [Tarih] date NOT NULL,
    [SureSaniye] int NOT NULL,
    CONSTRAINT [PK_CalismaKayitlari] PRIMARY KEY ([CalismaKaydiId]),
    CONSTRAINT [CK_Calisma_Sure] CHECK ([SureSaniye] BETWEEN 1 AND 86400),
    CONSTRAINT [FK_CalismaKayitlari_Dersler_DersId] FOREIGN KEY ([DersId]) REFERENCES [Dersler] ([DersId]) ON DELETE NO ACTION
);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE UNIQUE INDEX [IX_CalismaHedefleri_DersId_HaftaBaslangici] ON [CalismaHedefleri] ([DersId], [HaftaBaslangici]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE INDEX [IX_CalismaKayitlari_DersId_Tarih] ON [CalismaKayitlari] ([DersId], [Tarih]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N''20261225111234_CalismaTakibiVeHedefler'', N''10.0.16'');
';

    -- 06 / 20261225195515_FinansHesaplariVeHareketler
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE TABLE [FinansHesaplari] (
    [FinansHesabiId] int NOT NULL IDENTITY,
    [HesapAdi] nvarchar(80) NOT NULL,
    [HesapTuru] nvarchar(10) NOT NULL,
    [BaslangicBakiyesi] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_FinansHesaplari] PRIMARY KEY ([FinansHesabiId]),
    CONSTRAINT [CK_Hesap_Tur] CHECK ([HesapTuru] IN (''Nakit'', ''Banka''))
);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE TABLE [GelirGiderKategorileri] (
    [GelirGiderKategoriId] int NOT NULL IDENTITY,
    [KategoriAdi] nvarchar(60) NOT NULL,
    [IslemTuru] nvarchar(5) NOT NULL,
    CONSTRAINT [PK_GelirGiderKategorileri] PRIMARY KEY ([GelirGiderKategoriId]),
    CONSTRAINT [CK_Kategori_Tur] CHECK ([IslemTuru] IN (''Gelir'', ''Gider''))
);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE TABLE [HesapTransferleri] (
    [HesapTransferiId] int NOT NULL IDENTITY,
    [KaynakHesapId] int NOT NULL,
    [HedefHesapId] int NOT NULL,
    [Tutar] decimal(18,2) NOT NULL,
    [Tarih] date NOT NULL,
    [Aciklama] nvarchar(250) NULL,
    CONSTRAINT [PK_HesapTransferleri] PRIMARY KEY ([HesapTransferiId]),
    CONSTRAINT [CK_Transfer_TutarHesap] CHECK ([Tutar] > 0 AND [KaynakHesapId] <> [HedefHesapId]),
    CONSTRAINT [FK_HesapTransferleri_FinansHesaplari_HedefHesapId] FOREIGN KEY ([HedefHesapId]) REFERENCES [FinansHesaplari] ([FinansHesabiId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HesapTransferleri_FinansHesaplari_KaynakHesapId] FOREIGN KEY ([KaynakHesapId]) REFERENCES [FinansHesaplari] ([FinansHesabiId]) ON DELETE NO ACTION
);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE TABLE [GelirGiderIslemleri] (
    [GelirGiderIslemiId] int NOT NULL IDENTITY,
    [FinansHesabiId] int NOT NULL,
    [GelirGiderKategoriId] int NOT NULL,
    [Tutar] decimal(18,2) NOT NULL,
    [Tarih] date NOT NULL,
    [Aciklama] nvarchar(250) NULL,
    CONSTRAINT [PK_GelirGiderIslemleri] PRIMARY KEY ([GelirGiderIslemiId]),
    CONSTRAINT [CK_Islem_Tutar] CHECK ([Tutar] > 0),
    CONSTRAINT [FK_GelirGiderIslemleri_FinansHesaplari_FinansHesabiId] FOREIGN KEY ([FinansHesabiId]) REFERENCES [FinansHesaplari] ([FinansHesabiId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_GelirGiderIslemleri_GelirGiderKategorileri_GelirGiderKategoriId] FOREIGN KEY ([GelirGiderKategoriId]) REFERENCES [GelirGiderKategorileri] ([GelirGiderKategoriId]) ON DELETE NO ACTION
);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N''GelirGiderKategoriId'', N''IslemTuru'', N''KategoriAdi'') AND [object_id] = OBJECT_ID(N''[GelirGiderKategorileri]''))
    SET IDENTITY_INSERT [GelirGiderKategorileri] ON;
INSERT INTO [GelirGiderKategorileri] ([GelirGiderKategoriId], [IslemTuru], [KategoriAdi])
VALUES (1, N''Gelir'', N''Burs''),
(2, N''Gelir'', N''Harçlık''),
(3, N''Gelir'', N''Maaş''),
(4, N''Gelir'', N''Yatırım getirisi''),
(5, N''Gelir'', N''Faiz geliri''),
(6, N''Gelir'', N''Freelance gelir''),
(7, N''Gelir'', N''Ek iş''),
(8, N''Gelir'', N''Diğer''),
(101, N''Gider'', N''Yemek''),
(102, N''Gider'', N''Ulaşım''),
(103, N''Gider'', N''Market''),
(104, N''Gider'', N''Eğitim''),
(105, N''Gider'', N''Eğlence''),
(106, N''Gider'', N''Giyim''),
(107, N''Gider'', N''Kira''),
(108, N''Gider'', N''Faturalar''),
(109, N''Gider'', N''Diğer'');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N''GelirGiderKategoriId'', N''IslemTuru'', N''KategoriAdi'') AND [object_id] = OBJECT_ID(N''[GelirGiderKategorileri]''))
    SET IDENTITY_INSERT [GelirGiderKategorileri] OFF;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE UNIQUE INDEX [IX_FinansHesaplari_HesapAdi] ON [FinansHesaplari] ([HesapAdi]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE INDEX [IX_GelirGiderIslemleri_FinansHesabiId_Tarih] ON [GelirGiderIslemleri] ([FinansHesabiId], [Tarih]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE INDEX [IX_GelirGiderIslemleri_GelirGiderKategoriId] ON [GelirGiderIslemleri] ([GelirGiderKategoriId]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE INDEX [IX_GelirGiderIslemleri_Tarih] ON [GelirGiderIslemleri] ([Tarih]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE UNIQUE INDEX [IX_GelirGiderKategorileri_IslemTuru_KategoriAdi] ON [GelirGiderKategorileri] ([IslemTuru], [KategoriAdi]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE INDEX [IX_HesapTransferleri_HedefHesapId] ON [HesapTransferleri] ([HedefHesapId]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE INDEX [IX_HesapTransferleri_KaynakHesapId] ON [HesapTransferleri] ([KaynakHesapId]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE INDEX [IX_HesapTransferleri_Tarih] ON [HesapTransferleri] ([Tarih]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N''20261225195515_FinansHesaplariVeHareketler'', N''10.0.16'');
';

    -- 07 / 20261226085019_ButcelerVeBirikimHedefleri
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE TABLE [BirikimHedefleri] (
    [BirikimHedefiId] int NOT NULL IDENTITY,
    [HedefAdi] nvarchar(100) NOT NULL,
    [HedefTutar] decimal(18,2) NOT NULL,
    [FinansHesabiId] int NOT NULL,
    [HedefTarihi] date NULL,
    CONSTRAINT [PK_BirikimHedefleri] PRIMARY KEY ([BirikimHedefiId]),
    CONSTRAINT [CK_Birikim_HedefTutar] CHECK ([HedefTutar] > 0),
    CONSTRAINT [FK_BirikimHedefleri_FinansHesaplari_FinansHesabiId] FOREIGN KEY ([FinansHesabiId]) REFERENCES [FinansHesaplari] ([FinansHesabiId]) ON DELETE NO ACTION
);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE TABLE [Butceler] (
    [ButceId] int NOT NULL IDENTITY,
    [GelirGiderKategoriId] int NULL,
    [Yil] int NOT NULL,
    [Ay] int NOT NULL,
    [LimitTutar] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_Butceler] PRIMARY KEY ([ButceId]),
    CONSTRAINT [CK_Butce_AyLimit] CHECK ([Yil] BETWEEN 1 AND 9999 AND [Ay] BETWEEN 1 AND 12 AND [LimitTutar] > 0),
    CONSTRAINT [FK_Butceler_GelirGiderKategorileri_GelirGiderKategoriId] FOREIGN KEY ([GelirGiderKategoriId]) REFERENCES [GelirGiderKategorileri] ([GelirGiderKategoriId]) ON DELETE NO ACTION
);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE UNIQUE INDEX [IX_BirikimHedefleri_FinansHesabiId] ON [BirikimHedefleri] ([FinansHesabiId]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE INDEX [IX_Butceler_GelirGiderKategoriId] ON [Butceler] ([GelirGiderKategoriId]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE UNIQUE INDEX [IX_Butceler_Yil_Ay_GelirGiderKategoriId] ON [Butceler] ([Yil], [Ay], [GelirGiderKategoriId]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N''20261226085019_ButcelerVeBirikimHedefleri'', N''10.0.16'');
';

    -- 08 / 20261227093910_KullaniciAltyapisi
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE TABLE [Kullanicilar] (
    [KullaniciId] int NOT NULL IDENTITY,
    [AdSoyad] nvarchar(100) NOT NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [Email] nvarchar(256) NOT NULL,
    [NormalizedEmail] nvarchar(256) NOT NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_Kullanicilar] PRIMARY KEY ([KullaniciId])
);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE TABLE [AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_Kullanicilar_UserId] FOREIGN KEY ([UserId]) REFERENCES [Kullanicilar] ([KullaniciId]) ON DELETE CASCADE
);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] nvarchar(128) NOT NULL,
    [ProviderKey] nvarchar(128) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] int NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_Kullanicilar_UserId] FOREIGN KEY ([UserId]) REFERENCES [Kullanicilar] ([KullaniciId]) ON DELETE CASCADE
);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE TABLE [AspNetUserTokens] (
    [UserId] int NOT NULL,
    [LoginProvider] nvarchar(128) NOT NULL,
    [Name] nvarchar(128) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_Kullanicilar_UserId] FOREIGN KEY ([UserId]) REFERENCES [Kullanicilar] ([KullaniciId]) ON DELETE CASCADE
);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE UNIQUE INDEX [EmailIndex] ON [Kullanicilar] ([NormalizedEmail]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE UNIQUE INDEX [UserNameIndex] ON [Kullanicilar] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N''20261227093910_KullaniciAltyapisi'', N''10.0.16'');
';

    -- 09 / 20261227154136_DersVeDonemSahipligi
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [Dersler] DROP CONSTRAINT [FK_Dersler_Donemler_DonemId];
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
DROP INDEX [IX_Donemler_AktifMi] ON [Donemler];
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
DROP INDEX [IX_Donemler_DonemAdi] ON [Donemler];
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
DROP INDEX [IX_Dersler_DonemId] ON [Dersler];
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [Donemler] ADD [KullaniciId] int NULL;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [Dersler] ADD [KullaniciId] int NULL;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
IF EXISTS (SELECT 1 FROM [Donemler]) OR EXISTS (SELECT 1 FROM [Dersler])
BEGIN
    DECLARE @Sahip int = (
        SELECT [KullaniciId] FROM [Kullanicilar]
        WHERE [NormalizedEmail] = N''OGRENCI.DENEME@EXAMPLE.COM''
    );
    IF @Sahip IS NULL
        THROW 51000, N''Örnek ders ve dönemler için ogrenci.deneme@example.com hesabı bulunamadı. Güncelleme durduruldu.'', 1;

    UPDATE [Donemler] SET [KullaniciId] = @Sahip WHERE [KullaniciId] IS NULL;
    UPDATE [Dersler] SET [KullaniciId] = @Sahip WHERE [KullaniciId] IS NULL;
END
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
DECLARE @var nvarchar(max);
SELECT @var = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N''[Donemler]'') AND [c].[name] = N''KullaniciId'');
IF @var IS NOT NULL EXEC(N''ALTER TABLE [Donemler] DROP CONSTRAINT '' + @var + '';'');
ALTER TABLE [Donemler] ALTER COLUMN [KullaniciId] int NOT NULL;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
DECLARE @var1 nvarchar(max);
SELECT @var1 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N''[Dersler]'') AND [c].[name] = N''KullaniciId'');
IF @var1 IS NOT NULL EXEC(N''ALTER TABLE [Dersler] DROP CONSTRAINT '' + @var1 + '';'');
ALTER TABLE [Dersler] ALTER COLUMN [KullaniciId] int NOT NULL;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [Donemler] ADD CONSTRAINT [AK_Donemler_DonemId_KullaniciId] UNIQUE ([DonemId], [KullaniciId]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE UNIQUE INDEX [IX_Donemler_KullaniciId] ON [Donemler] ([KullaniciId]) WHERE [AktifMi] = 1;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE UNIQUE INDEX [IX_Donemler_KullaniciId_DonemAdi] ON [Donemler] ([KullaniciId], [DonemAdi]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE INDEX [IX_Dersler_DonemId_KullaniciId] ON [Dersler] ([DonemId], [KullaniciId]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE INDEX [IX_Dersler_KullaniciId] ON [Dersler] ([KullaniciId]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [Dersler] ADD CONSTRAINT [FK_Dersler_Donemler_DonemId_KullaniciId] FOREIGN KEY ([DonemId], [KullaniciId]) REFERENCES [Donemler] ([DonemId], [KullaniciId]) ON DELETE NO ACTION;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [Dersler] ADD CONSTRAINT [FK_Dersler_Kullanicilar_KullaniciId] FOREIGN KEY ([KullaniciId]) REFERENCES [Kullanicilar] ([KullaniciId]) ON DELETE NO ACTION;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [Donemler] ADD CONSTRAINT [FK_Donemler_Kullanicilar_KullaniciId] FOREIGN KEY ([KullaniciId]) REFERENCES [Kullanicilar] ([KullaniciId]) ON DELETE NO ACTION;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N''20261227154136_DersVeDonemSahipligi'', N''10.0.16'');
';

    -- 10 / 20261229092459_GorevVeFinansSahipligi
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [Gorevler] DROP CONSTRAINT [FK_Gorevler_Dersler_DersId];
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
DROP INDEX [IX_Gorevler_DersId] ON [Gorevler];
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
DROP INDEX [IX_GelirGiderKategorileri_IslemTuru_KategoriAdi] ON [GelirGiderKategorileri];
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
DROP INDEX [IX_FinansHesaplari_HesapAdi] ON [FinansHesaplari];
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
DROP INDEX [IX_Butceler_Yil_Ay_GelirGiderKategoriId] ON [Butceler];
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [Gorevler] ADD [KullaniciId] int NULL;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [GelirGiderKategorileri] ADD [KullaniciId] int NULL;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [FinansHesaplari] ADD [KullaniciId] int NULL;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [Butceler] ADD [KullaniciId] int NULL;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
DECLARE @Deneme int = (
    SELECT [KullaniciId] FROM [Kullanicilar]
    WHERE [NormalizedEmail] = N''OGRENCI.DENEME@EXAMPLE.COM''
);

-- Derse bağlı görevler, derse sahip olan öğrencide kalır.
UPDATE g SET [KullaniciId] = d.[KullaniciId]
FROM [Gorevler] g JOIN [Dersler] d ON d.[DersId] = g.[DersId];

-- Eski sürümde hazır kategorilerin adı ve türü değiştirilebiliyordu.
-- Yalnızca özgün hazır satırları ortak bırak.
DECLARE @Hazir TABLE (Id int, Tur nvarchar(5), Ad nvarchar(60));
INSERT INTO @Hazir VALUES
    (1,N''Gelir'',N''Burs''), (2,N''Gelir'',N''Harçlık''), (3,N''Gelir'',N''Maaş''),
    (4,N''Gelir'',N''Yatırım getirisi''), (5,N''Gelir'',N''Faiz geliri''),
    (6,N''Gelir'',N''Freelance gelir''), (7,N''Gelir'',N''Ek iş''), (8,N''Gelir'',N''Diğer''),
    (101,N''Gider'',N''Yemek''), (102,N''Gider'',N''Ulaşım''), (103,N''Gider'',N''Market''),
    (104,N''Gider'',N''Eğitim''), (105,N''Gider'',N''Eğlence''), (106,N''Gider'',N''Giyim''),
    (107,N''Gider'',N''Kira''), (108,N''Gider'',N''Faturalar''), (109,N''Gider'',N''Diğer'');

DECLARE @Kisisel TABLE (Id int PRIMARY KEY);
INSERT INTO @Kisisel
SELECT k.[GelirGiderKategoriId] FROM [GelirGiderKategorileri] k
WHERE NOT EXISTS (SELECT 1 FROM @Hazir h WHERE h.Id = k.[GelirGiderKategoriId]
    AND h.Tur = k.[IslemTuru] AND h.Ad = k.[KategoriAdi]);

IF @Deneme IS NULL AND (
    EXISTS (SELECT 1 FROM [Gorevler] WHERE [DersId] IS NULL)
    OR EXISTS (SELECT 1 FROM [FinansHesaplari])
    OR EXISTS (SELECT 1 FROM [Butceler])
    OR EXISTS (SELECT 1 FROM @Kisisel))
    THROW 51002, N''Eski örnek kayıtlar için ogrenci.deneme@example.com bulunamadı. Güncelleme durduruldu.'', 1;

UPDATE [Gorevler] SET [KullaniciId] = @Deneme WHERE [DersId] IS NULL;
UPDATE [FinansHesaplari] SET [KullaniciId] = @Deneme;
UPDATE [Butceler] SET [KullaniciId] = @Deneme;
UPDATE [GelirGiderKategorileri] SET [KullaniciId] = @Deneme
WHERE [GelirGiderKategoriId] IN (SELECT Id FROM @Kisisel);

-- Silinmiş veya değiştirilmiş hazır seçenekleri eski bağlantıları bozmadan tamamla.
INSERT INTO [GelirGiderKategorileri] ([IslemTuru], [KategoriAdi])
SELECT h.Tur, h.Ad FROM @Hazir h
WHERE NOT EXISTS (SELECT 1 FROM [GelirGiderKategorileri] k
    WHERE k.[KullaniciId] IS NULL AND k.[IslemTuru] = h.Tur AND k.[KategoriAdi] = h.Ad);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
DECLARE @var2 nvarchar(max);
SELECT @var2 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N''[Gorevler]'') AND [c].[name] = N''KullaniciId'');
IF @var2 IS NOT NULL EXEC(N''ALTER TABLE [Gorevler] DROP CONSTRAINT '' + @var2 + '';'');
ALTER TABLE [Gorevler] ALTER COLUMN [KullaniciId] int NOT NULL;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
DECLARE @var3 nvarchar(max);
SELECT @var3 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N''[FinansHesaplari]'') AND [c].[name] = N''KullaniciId'');
IF @var3 IS NOT NULL EXEC(N''ALTER TABLE [FinansHesaplari] DROP CONSTRAINT '' + @var3 + '';'');
ALTER TABLE [FinansHesaplari] ALTER COLUMN [KullaniciId] int NOT NULL;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
DECLARE @var4 nvarchar(max);
SELECT @var4 = QUOTENAME([d].[name])
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N''[Butceler]'') AND [c].[name] = N''KullaniciId'');
IF @var4 IS NOT NULL EXEC(N''ALTER TABLE [Butceler] DROP CONSTRAINT '' + @var4 + '';'');
ALTER TABLE [Butceler] ALTER COLUMN [KullaniciId] int NOT NULL;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [Dersler] ADD CONSTRAINT [AK_Dersler_DersId_KullaniciId] UNIQUE ([DersId], [KullaniciId]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE INDEX [IX_Gorevler_DersId_KullaniciId] ON [Gorevler] ([DersId], [KullaniciId]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE INDEX [IX_Gorevler_KullaniciId] ON [Gorevler] ([KullaniciId]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE UNIQUE INDEX [IX_GelirGiderKategorileri_KullaniciId_IslemTuru_KategoriAdi] ON [GelirGiderKategorileri] ([KullaniciId], [IslemTuru], [KategoriAdi]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE UNIQUE INDEX [IX_FinansHesaplari_KullaniciId_HesapAdi] ON [FinansHesaplari] ([KullaniciId], [HesapAdi]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
CREATE UNIQUE INDEX [IX_Butceler_KullaniciId_Yil_Ay_GelirGiderKategoriId] ON [Butceler] ([KullaniciId], [Yil], [Ay], [GelirGiderKategoriId]);
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [Butceler] ADD CONSTRAINT [FK_Butceler_Kullanicilar_KullaniciId] FOREIGN KEY ([KullaniciId]) REFERENCES [Kullanicilar] ([KullaniciId]) ON DELETE NO ACTION;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [FinansHesaplari] ADD CONSTRAINT [FK_FinansHesaplari_Kullanicilar_KullaniciId] FOREIGN KEY ([KullaniciId]) REFERENCES [Kullanicilar] ([KullaniciId]) ON DELETE NO ACTION;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [GelirGiderKategorileri] ADD CONSTRAINT [FK_GelirGiderKategorileri_Kullanicilar_KullaniciId] FOREIGN KEY ([KullaniciId]) REFERENCES [Kullanicilar] ([KullaniciId]) ON DELETE NO ACTION;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [Gorevler] ADD CONSTRAINT [FK_Gorevler_Dersler_DersId_KullaniciId] FOREIGN KEY ([DersId], [KullaniciId]) REFERENCES [Dersler] ([DersId], [KullaniciId]) ON DELETE NO ACTION;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
ALTER TABLE [Gorevler] ADD CONSTRAINT [FK_Gorevler_Kullanicilar_KullaniciId] FOREIGN KEY ([KullaniciId]) REFERENCES [Kullanicilar] ([KullaniciId]) ON DELETE NO ACTION;
';
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N''20261229092459_GorevVeFinansSahipligi'', N''10.0.16'');
';

    -- Kurulum sonu kontrolü
    EXEC [OgrenciYasamAsistani_Kurulum].[sys].[sp_executesql] N'
DECLARE @Tablo int = (
    SELECT COUNT(*) FROM sys.tables
    WHERE is_ms_shipped = 0 AND name <> N''__EFMigrationsHistory'' AND schema_id = SCHEMA_ID(N''dbo'')
);
DECLARE @Iliski int = (
    SELECT COUNT(*) FROM sys.foreign_keys
    WHERE schema_id = SCHEMA_ID(N''dbo'') AND is_disabled = 0 AND is_not_trusted = 0
);
DECLARE @Kural int = (
    SELECT COUNT(*) FROM sys.check_constraints
    WHERE schema_id = SCHEMA_ID(N''dbo'') AND is_disabled = 0 AND is_not_trusted = 0
);
DECLARE @Gecis int = (SELECT COUNT(*) FROM dbo.__EFMigrationsHistory);
DECLARE @Kategori int = (SELECT COUNT(*) FROM dbo.GelirGiderKategorileri WHERE KullaniciId IS NULL);
IF @Tablo <> 19 OR @Iliski <> 23 OR @Kural <> 11 OR @Gecis <> 10 OR @Kategori <> 17
    THROW 51012, N''Kurulum sonu şema veya kategori kontrolü başarısız.'', 1;
SELECT DB_NAME() AS Veritabani, @Tablo AS Tablo, @Iliski AS YabanciAnahtar,
       @Kural AS KontrolKisiti, @Gecis AS Migration, @Kategori AS OrtakKategori;
';

    COMMIT TRANSACTION;
    PRINT N'Kurulum tamamlandı.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    -- Yeni veritabanı inceleme için kalır. Hiçbir veritabanı otomatik silinmez.
    THROW;
END CATCH;
