using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OgrenciYasamAsistani.Api.Migrations
{
    /// <inheritdoc />
    public partial class FinansHesaplariVeHareketler : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FinansHesaplari",
                columns: table => new
                {
                    FinansHesabiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HesapAdi = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    HesapTuru = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    BaslangicBakiyesi = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FinansHesaplari", x => x.FinansHesabiId);
                    table.CheckConstraint("CK_Hesap_Tur", "[HesapTuru] IN ('Nakit', 'Banka')");
                });

            migrationBuilder.CreateTable(
                name: "GelirGiderKategorileri",
                columns: table => new
                {
                    GelirGiderKategoriId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KategoriAdi = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    IslemTuru = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GelirGiderKategorileri", x => x.GelirGiderKategoriId);
                    table.CheckConstraint("CK_Kategori_Tur", "[IslemTuru] IN ('Gelir', 'Gider')");
                });

            migrationBuilder.CreateTable(
                name: "HesapTransferleri",
                columns: table => new
                {
                    HesapTransferiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KaynakHesapId = table.Column<int>(type: "int", nullable: false),
                    HedefHesapId = table.Column<int>(type: "int", nullable: false),
                    Tutar = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Tarih = table.Column<DateOnly>(type: "date", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HesapTransferleri", x => x.HesapTransferiId);
                    table.CheckConstraint("CK_Transfer_TutarHesap", "[Tutar] > 0 AND [KaynakHesapId] <> [HedefHesapId]");
                    table.ForeignKey(
                        name: "FK_HesapTransferleri_FinansHesaplari_HedefHesapId",
                        column: x => x.HedefHesapId,
                        principalTable: "FinansHesaplari",
                        principalColumn: "FinansHesabiId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HesapTransferleri_FinansHesaplari_KaynakHesapId",
                        column: x => x.KaynakHesapId,
                        principalTable: "FinansHesaplari",
                        principalColumn: "FinansHesabiId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GelirGiderIslemleri",
                columns: table => new
                {
                    GelirGiderIslemiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FinansHesabiId = table.Column<int>(type: "int", nullable: false),
                    GelirGiderKategoriId = table.Column<int>(type: "int", nullable: false),
                    Tutar = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Tarih = table.Column<DateOnly>(type: "date", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GelirGiderIslemleri", x => x.GelirGiderIslemiId);
                    table.CheckConstraint("CK_Islem_Tutar", "[Tutar] > 0");
                    table.ForeignKey(
                        name: "FK_GelirGiderIslemleri_FinansHesaplari_FinansHesabiId",
                        column: x => x.FinansHesabiId,
                        principalTable: "FinansHesaplari",
                        principalColumn: "FinansHesabiId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GelirGiderIslemleri_GelirGiderKategorileri_GelirGiderKategoriId",
                        column: x => x.GelirGiderKategoriId,
                        principalTable: "GelirGiderKategorileri",
                        principalColumn: "GelirGiderKategoriId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "GelirGiderKategorileri",
                columns: new[] { "GelirGiderKategoriId", "IslemTuru", "KategoriAdi" },
                values: new object[,]
                {
                    { 1, "Gelir", "Burs" },
                    { 2, "Gelir", "Harçlık" },
                    { 3, "Gelir", "Maaş" },
                    { 4, "Gelir", "Yatırım getirisi" },
                    { 5, "Gelir", "Faiz geliri" },
                    { 6, "Gelir", "Freelance gelir" },
                    { 7, "Gelir", "Ek iş" },
                    { 8, "Gelir", "Diğer" },
                    { 101, "Gider", "Yemek" },
                    { 102, "Gider", "Ulaşım" },
                    { 103, "Gider", "Market" },
                    { 104, "Gider", "Eğitim" },
                    { 105, "Gider", "Eğlence" },
                    { 106, "Gider", "Giyim" },
                    { 107, "Gider", "Kira" },
                    { 108, "Gider", "Faturalar" },
                    { 109, "Gider", "Diğer" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_FinansHesaplari_HesapAdi",
                table: "FinansHesaplari",
                column: "HesapAdi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GelirGiderIslemleri_FinansHesabiId_Tarih",
                table: "GelirGiderIslemleri",
                columns: new[] { "FinansHesabiId", "Tarih" });

            migrationBuilder.CreateIndex(
                name: "IX_GelirGiderIslemleri_GelirGiderKategoriId",
                table: "GelirGiderIslemleri",
                column: "GelirGiderKategoriId");

            migrationBuilder.CreateIndex(
                name: "IX_GelirGiderIslemleri_Tarih",
                table: "GelirGiderIslemleri",
                column: "Tarih");

            migrationBuilder.CreateIndex(
                name: "IX_GelirGiderKategorileri_IslemTuru_KategoriAdi",
                table: "GelirGiderKategorileri",
                columns: new[] { "IslemTuru", "KategoriAdi" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HesapTransferleri_HedefHesapId",
                table: "HesapTransferleri",
                column: "HedefHesapId");

            migrationBuilder.CreateIndex(
                name: "IX_HesapTransferleri_KaynakHesapId",
                table: "HesapTransferleri",
                column: "KaynakHesapId");

            migrationBuilder.CreateIndex(
                name: "IX_HesapTransferleri_Tarih",
                table: "HesapTransferleri",
                column: "Tarih");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GelirGiderIslemleri");

            migrationBuilder.DropTable(
                name: "HesapTransferleri");

            migrationBuilder.DropTable(
                name: "GelirGiderKategorileri");

            migrationBuilder.DropTable(
                name: "FinansHesaplari");
        }
    }
}
