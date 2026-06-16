using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Api.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Profilo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "dati_amministrativi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UtenteId = table.Column<int>(type: "integer", nullable: false),
                    CodiceFiscale = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    NumeroPatente = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    DataScadenzaPatente = table.Column<DateOnly>(type: "date", nullable: false),
                    Iban = table.Column<string>(type: "character varying(34)", maxLength: 34, nullable: false),
                    IndirizzoResidenza = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dati_amministrativi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_dati_amministrativi_utenti_UtenteId",
                        column: x => x.UtenteId,
                        principalTable: "utenti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "preferenze_viaggio",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UtenteId = table.Column<int>(type: "integer", nullable: false),
                    Animali = table.Column<bool>(type: "boolean", nullable: false),
                    Fumo = table.Column<bool>(type: "boolean", nullable: false),
                    Musica = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_preferenze_viaggio", x => x.Id);
                    table.ForeignKey(
                        name: "FK_preferenze_viaggio_utenti_UtenteId",
                        column: x => x.UtenteId,
                        principalTable: "utenti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "veicoli",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UtenteId = table.Column<int>(type: "integer", nullable: false),
                    Targa = table.Column<string>(type: "character(7)", fixedLength: true, maxLength: 7, nullable: false),
                    Marca = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Modello = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Tipo = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    Posti = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_veicoli", x => x.Id);
                    table.ForeignKey(
                        name: "FK_veicoli_utenti_UtenteId",
                        column: x => x.UtenteId,
                        principalTable: "utenti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_dati_amministrativi_UtenteId",
                table: "dati_amministrativi",
                column: "UtenteId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_preferenze_viaggio_UtenteId",
                table: "preferenze_viaggio",
                column: "UtenteId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_veicoli_UtenteId",
                table: "veicoli",
                column: "UtenteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "dati_amministrativi");

            migrationBuilder.DropTable(
                name: "preferenze_viaggio");

            migrationBuilder.DropTable(
                name: "veicoli");
        }
    }
}
