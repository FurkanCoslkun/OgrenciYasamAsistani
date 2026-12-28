using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OgrenciYasamAsistani.Api.Migrations
{
    /// <inheritdoc />
    public partial class DersVeDonemSahipligi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dersler_Donemler_DonemId",
                table: "Dersler");

            migrationBuilder.DropIndex(
                name: "IX_Donemler_AktifMi",
                table: "Donemler");

            migrationBuilder.DropIndex(
                name: "IX_Donemler_DonemAdi",
                table: "Donemler");

            migrationBuilder.DropIndex(
                name: "IX_Dersler_DonemId",
                table: "Dersler");

            // Önce eski satırlara sahip atayabilmek için sütunları boş bırakıyoruz.
            migrationBuilder.AddColumn<int>("KullaniciId", "Donemler", nullable: true);
            migrationBuilder.AddColumn<int>("KullaniciId", "Dersler", nullable: true);

            // Boş kurulumda kullanıcı gerekmiyor. Örnek verileri rastgele bir hesaba vermeyiz.
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM [Donemler]) OR EXISTS (SELECT 1 FROM [Dersler])
                BEGIN
                    DECLARE @Sahip int = (
                        SELECT [KullaniciId] FROM [Kullanicilar]
                        WHERE [NormalizedEmail] = N'OGRENCI.DENEME@EXAMPLE.COM'
                    );
                    IF @Sahip IS NULL
                        THROW 51000, N'Örnek ders ve dönemler için ogrenci.deneme@example.com hesabı bulunamadı. Güncelleme durduruldu.', 1;

                    UPDATE [Donemler] SET [KullaniciId] = @Sahip WHERE [KullaniciId] IS NULL;
                    UPDATE [Dersler] SET [KullaniciId] = @Sahip WHERE [KullaniciId] IS NULL;
                END
                """);

            // Bundan sonra her yeni dönem ve dersin bir sahibi olmak zorunda.
            migrationBuilder.AlterColumn<int>("KullaniciId", "Donemler", nullable: false,
                oldClrType: typeof(int), oldNullable: true);
            migrationBuilder.AlterColumn<int>("KullaniciId", "Dersler", nullable: false,
                oldClrType: typeof(int), oldNullable: true);

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Donemler_DonemId_KullaniciId",
                table: "Donemler",
                columns: new[] { "DonemId", "KullaniciId" });

            migrationBuilder.CreateIndex(
                name: "IX_Donemler_KullaniciId",
                table: "Donemler",
                column: "KullaniciId",
                unique: true,
                filter: "[AktifMi] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Donemler_KullaniciId_DonemAdi",
                table: "Donemler",
                columns: new[] { "KullaniciId", "DonemAdi" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Dersler_DonemId_KullaniciId",
                table: "Dersler",
                columns: new[] { "DonemId", "KullaniciId" });

            migrationBuilder.CreateIndex(
                name: "IX_Dersler_KullaniciId",
                table: "Dersler",
                column: "KullaniciId");

            migrationBuilder.AddForeignKey(
                name: "FK_Dersler_Donemler_DonemId_KullaniciId",
                table: "Dersler",
                columns: new[] { "DonemId", "KullaniciId" },
                principalTable: "Donemler",
                principalColumns: new[] { "DonemId", "KullaniciId" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Dersler_Kullanicilar_KullaniciId",
                table: "Dersler",
                column: "KullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Donemler_Kullanicilar_KullaniciId",
                table: "Donemler",
                column: "KullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Eski şema farklı hesapların kayıtlarını birbirinden ayıramaz.
            migrationBuilder.Sql("""
                IF (SELECT COUNT(*) FROM (
                    SELECT [KullaniciId] FROM [Donemler] UNION SELECT [KullaniciId] FROM [Dersler]
                ) AS Sahipler) > 1
                    THROW 51001, N'Birden fazla öğrencinin kayıtları olduğu için sahiplik kaldırılamaz.', 1;
                """);

            migrationBuilder.DropForeignKey(
                name: "FK_Dersler_Donemler_DonemId_KullaniciId",
                table: "Dersler");

            migrationBuilder.DropForeignKey(
                name: "FK_Dersler_Kullanicilar_KullaniciId",
                table: "Dersler");

            migrationBuilder.DropForeignKey(
                name: "FK_Donemler_Kullanicilar_KullaniciId",
                table: "Donemler");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Donemler_DonemId_KullaniciId",
                table: "Donemler");

            migrationBuilder.DropIndex(
                name: "IX_Donemler_KullaniciId",
                table: "Donemler");

            migrationBuilder.DropIndex(
                name: "IX_Donemler_KullaniciId_DonemAdi",
                table: "Donemler");

            migrationBuilder.DropIndex(
                name: "IX_Dersler_DonemId_KullaniciId",
                table: "Dersler");

            migrationBuilder.DropIndex(
                name: "IX_Dersler_KullaniciId",
                table: "Dersler");

            migrationBuilder.DropColumn(
                name: "KullaniciId",
                table: "Donemler");

            migrationBuilder.DropColumn(
                name: "KullaniciId",
                table: "Dersler");

            migrationBuilder.CreateIndex(
                name: "IX_Donemler_AktifMi",
                table: "Donemler",
                column: "AktifMi",
                unique: true,
                filter: "[AktifMi] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Donemler_DonemAdi",
                table: "Donemler",
                column: "DonemAdi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Dersler_DonemId",
                table: "Dersler",
                column: "DonemId");

            migrationBuilder.AddForeignKey(
                name: "FK_Dersler_Donemler_DonemId",
                table: "Dersler",
                column: "DonemId",
                principalTable: "Donemler",
                principalColumn: "DonemId");
        }
    }
}
