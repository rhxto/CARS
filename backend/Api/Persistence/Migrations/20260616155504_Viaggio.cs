using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Api.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Viaggio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "viaggi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ConducenteId = table.Column<int>(type: "integer", nullable: false),
                    VeicoloId = table.Column<int>(type: "integer", nullable: false),
                    LuogoPartenza = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    LuogoArrivo = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    DataOraPartenza = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    PostiTotali = table.Column<int>(type: "integer", nullable: false),
                    PostiDisponibili = table.Column<int>(type: "integer", nullable: false),
                    Prezzo = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    InformazioniAggiuntive = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Stato = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_viaggi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_viaggi_utenti_ConducenteId",
                        column: x => x.ConducenteId,
                        principalTable: "utenti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_viaggi_veicoli_VeicoloId",
                        column: x => x.VeicoloId,
                        principalTable: "veicoli",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_viaggi_ConducenteId",
                table: "viaggi",
                column: "ConducenteId");

            migrationBuilder.CreateIndex(
                name: "IX_viaggi_VeicoloId",
                table: "viaggi",
                column: "VeicoloId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "viaggi");
        }
    }
}
