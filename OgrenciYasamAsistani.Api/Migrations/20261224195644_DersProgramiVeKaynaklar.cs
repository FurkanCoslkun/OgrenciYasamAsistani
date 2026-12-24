using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OgrenciYasamAsistani.Api.Migrations
{
    /// <inheritdoc />
    public partial class DersProgramiVeKaynaklar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AktifMi",
                table: "Donemler",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "DersKaynaklari",
                columns: table => new
                {
                    DersKaynagiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DersId = table.Column<int>(type: "int", nullable: false),
                    Baslik = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    KaynakTuru = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Icerik = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DersKaynaklari", x => x.DersKaynagiId);
                    table.ForeignKey(
                        name: "FK_DersKaynaklari_Dersler_DersId",
                        column: x => x.DersId,
                        principalTable: "Dersler",
                        principalColumn: "DersId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DersProgramlari",
                columns: table => new
                {
                    DersProgramiId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DersId = table.Column<int>(type: "int", nullable: false),
                    Gun = table.Column<int>(type: "int", nullable: false),
                    BaslangicSaati = table.Column<TimeOnly>(type: "time", nullable: false),
                    BitisSaati = table.Column<TimeOnly>(type: "time", nullable: false),
                    Derslik = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DersProgramlari", x => x.DersProgramiId);
                    table.CheckConstraint("CK_Program_GunSaat", "[Gun] BETWEEN 0 AND 6 AND [BaslangicSaati] < [BitisSaati]");
                    table.ForeignKey(
                        name: "FK_DersProgramlari_Dersler_DersId",
                        column: x => x.DersId,
                        principalTable: "Dersler",
                        principalColumn: "DersId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Donemler_AktifMi",
                table: "Donemler",
                column: "AktifMi",
                unique: true,
                filter: "[AktifMi] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_DersKaynaklari_DersId",
                table: "DersKaynaklari",
                column: "DersId");

            migrationBuilder.CreateIndex(
                name: "IX_DersProgramlari_DersId",
                table: "DersProgramlari",
                column: "DersId");

            migrationBuilder.CreateIndex(
                name: "IX_DersProgramlari_Gun_BaslangicSaati",
                table: "DersProgramlari",
                columns: new[] { "Gun", "BaslangicSaati" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DersKaynaklari");

            migrationBuilder.DropTable(
                name: "DersProgramlari");

            migrationBuilder.DropIndex(
                name: "IX_Donemler_AktifMi",
                table: "Donemler");

            migrationBuilder.DropColumn(
                name: "AktifMi",
                table: "Donemler");
        }
    }
}
