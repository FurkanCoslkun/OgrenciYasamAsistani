using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OgrenciYasamAsistani.Api.Migrations
{
    /// <inheritdoc />
    public partial class GorevVeFinansSahipligi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Gorevler_Dersler_DersId",
                table: "Gorevler");

            migrationBuilder.DropIndex(
                name: "IX_Gorevler_DersId",
                table: "Gorevler");

            migrationBuilder.DropIndex(
                name: "IX_GelirGiderKategorileri_IslemTuru_KategoriAdi",
                table: "GelirGiderKategorileri");

            migrationBuilder.DropIndex(
                name: "IX_FinansHesaplari_HesapAdi",
                table: "FinansHesaplari");

            migrationBuilder.DropIndex(
                name: "IX_Butceler_Yil_Ay_GelirGiderKategoriId",
                table: "Butceler");

            // Önce eski kayıtları sahiplerine bağla, ardından zorunlu alanları kapat.
            foreach (var tablo in new[] { "Gorevler", "GelirGiderKategorileri", "FinansHesaplari", "Butceler" })
                migrationBuilder.AddColumn<int>("KullaniciId", tablo, nullable: true);

            migrationBuilder.Sql("""
                DECLARE @Deneme int = (
                    SELECT [KullaniciId] FROM [Kullanicilar]
                    WHERE [NormalizedEmail] = N'OGRENCI.DENEME@EXAMPLE.COM'
                );

                -- Derse bağlı görevler, derse sahip olan öğrencide kalır.
                UPDATE g SET [KullaniciId] = d.[KullaniciId]
                FROM [Gorevler] g JOIN [Dersler] d ON d.[DersId] = g.[DersId];

                -- Eski sürümde hazır kategorilerin adı ve türü değiştirilebiliyordu.
                -- Yalnızca özgün hazır satırları ortak bırak.
                DECLARE @Hazir TABLE (Id int, Tur nvarchar(5), Ad nvarchar(60));
                INSERT INTO @Hazir VALUES
                    (1,N'Gelir',N'Burs'), (2,N'Gelir',N'Harçlık'), (3,N'Gelir',N'Maaş'),
                    (4,N'Gelir',N'Yatırım getirisi'), (5,N'Gelir',N'Faiz geliri'),
                    (6,N'Gelir',N'Freelance gelir'), (7,N'Gelir',N'Ek iş'), (8,N'Gelir',N'Diğer'),
                    (101,N'Gider',N'Yemek'), (102,N'Gider',N'Ulaşım'), (103,N'Gider',N'Market'),
                    (104,N'Gider',N'Eğitim'), (105,N'Gider',N'Eğlence'), (106,N'Gider',N'Giyim'),
                    (107,N'Gider',N'Kira'), (108,N'Gider',N'Faturalar'), (109,N'Gider',N'Diğer');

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
                    THROW 51002, N'Eski örnek kayıtlar için ogrenci.deneme@example.com bulunamadı. Güncelleme durduruldu.', 1;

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
                """);

            foreach (var tablo in new[] { "Gorevler", "FinansHesaplari", "Butceler" })
                migrationBuilder.AlterColumn<int>("KullaniciId", tablo, nullable: false,
                    oldClrType: typeof(int), oldNullable: true);

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Dersler_DersId_KullaniciId",
                table: "Dersler",
                columns: new[] { "DersId", "KullaniciId" });

            migrationBuilder.CreateIndex(
                name: "IX_Gorevler_DersId_KullaniciId",
                table: "Gorevler",
                columns: new[] { "DersId", "KullaniciId" });

            migrationBuilder.CreateIndex(
                name: "IX_Gorevler_KullaniciId",
                table: "Gorevler",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_GelirGiderKategorileri_KullaniciId_IslemTuru_KategoriAdi",
                table: "GelirGiderKategorileri",
                columns: new[] { "KullaniciId", "IslemTuru", "KategoriAdi" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FinansHesaplari_KullaniciId_HesapAdi",
                table: "FinansHesaplari",
                columns: new[] { "KullaniciId", "HesapAdi" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Butceler_KullaniciId_Yil_Ay_GelirGiderKategoriId",
                table: "Butceler",
                columns: new[] { "KullaniciId", "Yil", "Ay", "GelirGiderKategoriId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Butceler_Kullanicilar_KullaniciId",
                table: "Butceler",
                column: "KullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FinansHesaplari_Kullanicilar_KullaniciId",
                table: "FinansHesaplari",
                column: "KullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GelirGiderKategorileri_Kullanicilar_KullaniciId",
                table: "GelirGiderKategorileri",
                column: "KullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Gorevler_Dersler_DersId_KullaniciId",
                table: "Gorevler",
                columns: new[] { "DersId", "KullaniciId" },
                principalTable: "Dersler",
                principalColumns: new[] { "DersId", "KullaniciId" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Gorevler_Kullanicilar_KullaniciId",
                table: "Gorevler",
                column: "KullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Eski sürümde kişisel görev ve finans kayıtları tüm hesaplara açılırdı.
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM [Gorevler] WHERE [DersId] IS NULL)
                    OR EXISTS (SELECT 1 FROM [FinansHesaplari])
                    OR EXISTS (SELECT 1 FROM [Butceler])
                    OR EXISTS (SELECT 1 FROM [GelirGiderKategorileri] WHERE [KullaniciId] IS NOT NULL)
                    THROW 51003, N'Kişisel veriler ortak hale geleceği için geri alma durduruldu.', 1;
                """);
            migrationBuilder.DropForeignKey(
                name: "FK_Butceler_Kullanicilar_KullaniciId",
                table: "Butceler");

            migrationBuilder.DropForeignKey(
                name: "FK_FinansHesaplari_Kullanicilar_KullaniciId",
                table: "FinansHesaplari");

            migrationBuilder.DropForeignKey(
                name: "FK_GelirGiderKategorileri_Kullanicilar_KullaniciId",
                table: "GelirGiderKategorileri");

            migrationBuilder.DropForeignKey(
                name: "FK_Gorevler_Dersler_DersId_KullaniciId",
                table: "Gorevler");

            migrationBuilder.DropForeignKey(
                name: "FK_Gorevler_Kullanicilar_KullaniciId",
                table: "Gorevler");

            migrationBuilder.DropIndex(
                name: "IX_Gorevler_DersId_KullaniciId",
                table: "Gorevler");

            migrationBuilder.DropIndex(
                name: "IX_Gorevler_KullaniciId",
                table: "Gorevler");

            migrationBuilder.DropIndex(
                name: "IX_GelirGiderKategorileri_KullaniciId_IslemTuru_KategoriAdi",
                table: "GelirGiderKategorileri");

            migrationBuilder.DropIndex(
                name: "IX_FinansHesaplari_KullaniciId_HesapAdi",
                table: "FinansHesaplari");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Dersler_DersId_KullaniciId",
                table: "Dersler");

            migrationBuilder.DropIndex(
                name: "IX_Butceler_KullaniciId_Yil_Ay_GelirGiderKategoriId",
                table: "Butceler");

            migrationBuilder.DropColumn(
                name: "KullaniciId",
                table: "Gorevler");

            migrationBuilder.DropColumn(
                name: "KullaniciId",
                table: "GelirGiderKategorileri");

            migrationBuilder.DropColumn(
                name: "KullaniciId",
                table: "FinansHesaplari");

            migrationBuilder.DropColumn(
                name: "KullaniciId",
                table: "Butceler");

            migrationBuilder.CreateIndex(
                name: "IX_Gorevler_DersId",
                table: "Gorevler",
                column: "DersId");

            migrationBuilder.CreateIndex(
                name: "IX_GelirGiderKategorileri_IslemTuru_KategoriAdi",
                table: "GelirGiderKategorileri",
                columns: new[] { "IslemTuru", "KategoriAdi" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FinansHesaplari_HesapAdi",
                table: "FinansHesaplari",
                column: "HesapAdi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Butceler_Yil_Ay_GelirGiderKategoriId",
                table: "Butceler",
                columns: new[] { "Yil", "Ay", "GelirGiderKategoriId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Gorevler_Dersler_DersId",
                table: "Gorevler",
                column: "DersId",
                principalTable: "Dersler",
                principalColumn: "DersId");
        }
    }
}
