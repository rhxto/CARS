using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Api.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Prenotazione : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "prenotazioni",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ViaggioId = table.Column<int>(type: "integer", nullable: false),
                    PasseggeroId = table.Column<int>(type: "integer", nullable: false),
                    PostiPrenotati = table.Column<int>(type: "integer", nullable: false),
                    IdTransazione = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    DataPrenotazione = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prenotazioni", x => x.Id);
                    table.ForeignKey(
                        name: "FK_prenotazioni_utenti_PasseggeroId",
                        column: x => x.PasseggeroId,
                        principalTable: "utenti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_prenotazioni_viaggi_ViaggioId",
                        column: x => x.ViaggioId,
                        principalTable: "viaggi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_prenotazioni_PasseggeroId",
                table: "prenotazioni",
                column: "PasseggeroId");

            migrationBuilder.CreateIndex(
                name: "IX_prenotazioni_ViaggioId",
                table: "prenotazioni",
                column: "ViaggioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "prenotazioni");
        }
    }
}
