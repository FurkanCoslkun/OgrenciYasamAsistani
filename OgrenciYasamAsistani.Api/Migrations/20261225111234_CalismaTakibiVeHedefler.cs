using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OgrenciYasamAsistani.Api.Migrations
{
    /// <inheritdoc />
    public partial class CalismaTakibiVeHedefler : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CalismaHedefleri",
                columns: table => new
                {
                    CalismaHedefiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DersId = table.Column<int>(type: "int", nullable: false),
                    HaftaBaslangici = table.Column<DateOnly>(type: "date", nullable: false),
                    HedefDakika = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalismaHedefleri", x => x.CalismaHedefiId);
                    table.CheckConstraint("CK_Hedef_Dakika", "[HedefDakika] BETWEEN 1 AND 10080");
                    table.ForeignKey(
                        name: "FK_CalismaHedefleri_Dersler_DersId",
                        column: x => x.DersId,
                        principalTable: "Dersler",
                        principalColumn: "DersId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CalismaKayitlari",
                columns: table => new
                {
                    CalismaKaydiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DersId = table.Column<int>(type: "int", nullable: false),
                    Tarih = table.Column<DateOnly>(type: "date", nullable: false),
                    SureSaniye = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalismaKayitlari", x => x.CalismaKaydiId);
                    table.CheckConstraint("CK_Calisma_Sure", "[SureSaniye] BETWEEN 1 AND 86400");
                    table.ForeignKey(
                        name: "FK_CalismaKayitlari_Dersler_DersId",
                        column: x => x.DersId,
                        principalTable: "Dersler",
                        principalColumn: "DersId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CalismaHedefleri_DersId_HaftaBaslangici",
                table: "CalismaHedefleri",
                columns: new[] { "DersId", "HaftaBaslangici" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CalismaKayitlari_DersId_Tarih",
                table: "CalismaKayitlari",
                columns: new[] { "DersId", "Tarih" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CalismaHedefleri");

            migrationBuilder.DropTable(
                name: "CalismaKayitlari");
        }
    }
}
