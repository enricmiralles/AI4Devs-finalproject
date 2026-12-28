using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace IrregularVerbs.Infrastructure.Persistence.DBContext.Migrations
{
    /// <inheritdoc />
    public partial class Rondas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Rondas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CursoId = table.Column<int>(type: "integer", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    NombreNormalizado = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    FechaInicio = table.Column<DateOnly>(type: "date", nullable: false),
                    FechaFin = table.Column<DateOnly>(type: "date", nullable: false),
                    MaximoVerbosPrueba = table.Column<int>(type: "integer", nullable: true),
                    VersionVerbos = table.Column<int>(type: "integer", nullable: false, defaultValue: 1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rondas", x => x.Id);
                    table.CheckConstraint("CK_Rondas_Fechas", "\"FechaFin\" >= \"FechaInicio\"");
                    table.CheckConstraint("CK_Rondas_Maximo", "\"MaximoVerbosPrueba\" > 0");
                    table.ForeignKey(
                        name: "FK_Rondas_Cursos_CursoId",
                        column: x => x.CursoId,
                        principalTable: "Cursos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "RondaVerbos",
                columns: table => new
                {
                    RondaId = table.Column<int>(type: "integer", nullable: false),
                    VerboId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RondaVerbos", x => new { x.RondaId, x.VerboId });
                    table.ForeignKey(
                        name: "FK_RondaVerbos_Rondas_RondaId",
                        column: x => x.RondaId,
                        principalTable: "Rondas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RondaVerbos_Verbos_VerboId",
                        column: x => x.VerboId,
                        principalTable: "Verbos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Rondas_CursoId_NombreNormalizado",
                table: "Rondas",
                columns: new[] { "CursoId", "NombreNormalizado" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RondaVerbos_VerboId",
                table: "RondaVerbos",
                column: "VerboId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RondaVerbos");

            migrationBuilder.DropTable(
                name: "Rondas");
        }
    }
}
