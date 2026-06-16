using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Api.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Iniziale : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "utenti",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Username = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Nome = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Cognome = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Biografia = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ImmagineProfilo = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Voto = table.Column<double>(type: "double precision", nullable: false),
                    NumRecensioni = table.Column<int>(type: "integer", nullable: false),
                    TentativiFalliti = table.Column<int>(type: "integer", nullable: false),
                    BloccatoFinoA = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_utenti", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_utenti_Username",
                table: "utenti",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "utenti");
        }
    }
}
