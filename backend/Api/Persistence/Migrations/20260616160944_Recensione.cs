using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Api.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Recensione : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "recensioni",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ViaggioId = table.Column<int>(type: "integer", nullable: false),
                    AutoreId = table.Column<int>(type: "integer", nullable: false),
                    DestinatarioId = table.Column<int>(type: "integer", nullable: false),
                    Voto = table.Column<int>(type: "integer", nullable: false),
                    Commento = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    DataRecensione = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recensioni", x => x.Id);
                    table.ForeignKey(
                        name: "FK_recensioni_utenti_AutoreId",
                        column: x => x.AutoreId,
                        principalTable: "utenti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_recensioni_utenti_DestinatarioId",
                        column: x => x.DestinatarioId,
                        principalTable: "utenti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_recensioni_viaggi_ViaggioId",
                        column: x => x.ViaggioId,
                        principalTable: "viaggi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_recensioni_AutoreId",
                table: "recensioni",
                column: "AutoreId");

            migrationBuilder.CreateIndex(
                name: "IX_recensioni_DestinatarioId",
                table: "recensioni",
                column: "DestinatarioId");

            migrationBuilder.CreateIndex(
                name: "IX_recensioni_ViaggioId",
                table: "recensioni",
                column: "ViaggioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "recensioni");
        }
    }
}
