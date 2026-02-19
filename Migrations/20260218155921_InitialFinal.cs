using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PortSpatialProiect.Migrations
{
    /// <inheritdoc />
    public partial class InitialFinal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Docuri",
                columns: table => new
                {
                    DocId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NumeSector = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    CapacitateMaxima = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Docuri", x => x.DocId);
                });

            migrationBuilder.CreateTable(
                name: "Piloti",
                columns: table => new
                {
                    PilotId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    NumeComplet = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Grad = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    AniExperienta = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Piloti", x => x.PilotId);
                });

            migrationBuilder.CreateTable(
                name: "Nave",
                columns: table => new
                {
                    NavaId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nume = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    TipNava = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    DocId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Nave", x => x.NavaId);
                    table.ForeignKey(
                        name: "FK_Nave_Docuri_DocId",
                        column: x => x.DocId,
                        principalTable: "Docuri",
                        principalColumn: "DocId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Misiuni",
                columns: table => new
                {
                    MisiuneId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Destinatie = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    DataLansare = table.Column<DateTime>(type: "TEXT", nullable: false),
                    NavaId = table.Column<int>(type: "INTEGER", nullable: false),
                    PilotId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Misiuni", x => x.MisiuneId);
                    table.ForeignKey(
                        name: "FK_Misiuni_Nave_NavaId",
                        column: x => x.NavaId,
                        principalTable: "Nave",
                        principalColumn: "NavaId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Misiuni_Piloti_PilotId",
                        column: x => x.PilotId,
                        principalTable: "Piloti",
                        principalColumn: "PilotId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pasageri",
                columns: table => new
                {
                    PasagerId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nume = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    IdentificareGalactica = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    AsistentaMedicala = table.Column<bool>(type: "INTEGER", nullable: false),
                    MisiuneId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pasageri", x => x.PasagerId);
                    table.ForeignKey(
                        name: "FK_Pasageri_Misiuni_MisiuneId",
                        column: x => x.MisiuneId,
                        principalTable: "Misiuni",
                        principalColumn: "MisiuneId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Misiuni_NavaId",
                table: "Misiuni",
                column: "NavaId");

            migrationBuilder.CreateIndex(
                name: "IX_Misiuni_PilotId",
                table: "Misiuni",
                column: "PilotId");

            migrationBuilder.CreateIndex(
                name: "IX_Nave_DocId",
                table: "Nave",
                column: "DocId");

            migrationBuilder.CreateIndex(
                name: "IX_Pasageri_MisiuneId",
                table: "Pasageri",
                column: "MisiuneId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pasageri");

            migrationBuilder.DropTable(
                name: "Misiuni");

            migrationBuilder.DropTable(
                name: "Nave");

            migrationBuilder.DropTable(
                name: "Piloti");

            migrationBuilder.DropTable(
                name: "Docuri");
        }
    }
}
