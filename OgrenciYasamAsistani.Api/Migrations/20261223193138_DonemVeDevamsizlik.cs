using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OgrenciYasamAsistani.Api.Migrations
{
    /// <inheritdoc />
    public partial class DonemVeDevamsizlik : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DevamsizlikLimiti",
                table: "Dersler",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DonemId",
                table: "Dersler",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "DevamsizlikKayitlari",
                columns: table => new
                {
                    DevamsizlikKaydiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DersId = table.Column<int>(type: "int", nullable: false),
                    Tarih = table.Column<DateOnly>(type: "date", nullable: false),
                    DersSaati = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DevamsizlikKayitlari", x => x.DevamsizlikKaydiId);
                    table.CheckConstraint("CK_Devamsizlik_Saat", "[DersSaati] > 0");
                    table.ForeignKey(
                        name: "FK_DevamsizlikKayitlari_Dersler_DersId",
                        column: x => x.DersId,
                        principalTable: "Dersler",
                        principalColumn: "DersId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Donemler",
                columns: table => new
                {
                    DonemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DonemAdi = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Donemler", x => x.DonemId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Dersler_DonemId",
                table: "Dersler",
                column: "DonemId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Ders_Limit",
                table: "Dersler",
                sql: "[DevamsizlikLimiti] >= 0");

            migrationBuilder.CreateIndex(
                name: "IX_DevamsizlikKayitlari_DersId_Tarih",
                table: "DevamsizlikKayitlari",
                columns: new[] { "DersId", "Tarih" });

            migrationBuilder.CreateIndex(
                name: "IX_Donemler_DonemAdi",
                table: "Donemler",
                column: "DonemAdi",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Dersler_Donemler_DonemId",
                table: "Dersler",
                column: "DonemId",
                principalTable: "Donemler",
                principalColumn: "DonemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dersler_Donemler_DonemId",
                table: "Dersler");

            migrationBuilder.DropTable(
                name: "DevamsizlikKayitlari");

            migrationBuilder.DropTable(
                name: "Donemler");

            migrationBuilder.DropIndex(
                name: "IX_Dersler_DonemId",
                table: "Dersler");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Ders_Limit",
                table: "Dersler");

            migrationBuilder.DropColumn(
                name: "DevamsizlikLimiti",
                table: "Dersler");

            migrationBuilder.DropColumn(
                name: "DonemId",
                table: "Dersler");
        }
    }
}
