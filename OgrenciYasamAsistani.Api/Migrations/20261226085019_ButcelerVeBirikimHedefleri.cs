using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OgrenciYasamAsistani.Api.Migrations
{
    /// <inheritdoc />
    public partial class ButcelerVeBirikimHedefleri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BirikimHedefleri",
                columns: table => new
                {
                    BirikimHedefiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HedefAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    HedefTutar = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    FinansHesabiId = table.Column<int>(type: "int", nullable: false),
                    HedefTarihi = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BirikimHedefleri", x => x.BirikimHedefiId);
                    table.CheckConstraint("CK_Birikim_HedefTutar", "[HedefTutar] > 0");
                    table.ForeignKey(
                        name: "FK_BirikimHedefleri_FinansHesaplari_FinansHesabiId",
                        column: x => x.FinansHesabiId,
                        principalTable: "FinansHesaplari",
                        principalColumn: "FinansHesabiId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Butceler",
                columns: table => new
                {
                    ButceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GelirGiderKategoriId = table.Column<int>(type: "int", nullable: true),
                    Yil = table.Column<int>(type: "int", nullable: false),
                    Ay = table.Column<int>(type: "int", nullable: false),
                    LimitTutar = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Butceler", x => x.ButceId);
                    table.CheckConstraint("CK_Butce_AyLimit", "[Yil] BETWEEN 1 AND 9999 AND [Ay] BETWEEN 1 AND 12 AND [LimitTutar] > 0");
                    table.ForeignKey(
                        name: "FK_Butceler_GelirGiderKategorileri_GelirGiderKategoriId",
                        column: x => x.GelirGiderKategoriId,
                        principalTable: "GelirGiderKategorileri",
                        principalColumn: "GelirGiderKategoriId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BirikimHedefleri_FinansHesabiId",
                table: "BirikimHedefleri",
                column: "FinansHesabiId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Butceler_GelirGiderKategoriId",
                table: "Butceler",
                column: "GelirGiderKategoriId");

            migrationBuilder.CreateIndex(
                name: "IX_Butceler_Yil_Ay_GelirGiderKategoriId",
                table: "Butceler",
                columns: new[] { "Yil", "Ay", "GelirGiderKategoriId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BirikimHedefleri");

            migrationBuilder.DropTable(
                name: "Butceler");
        }
    }
}
