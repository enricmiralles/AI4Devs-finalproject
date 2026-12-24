using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace IrregularVerbs.Infrastructure.Persistence.DBContext.Migrations
{
    /// <inheritdoc />
    public partial class CatalogoVerbos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Verbos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Imagen = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModificadoPor = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Verbos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FormasVerbo",
                columns: table => new
                {
                    Forma = table.Column<short>(type: "smallint", nullable: false),
                    VerboId = table.Column<int>(type: "integer", nullable: false),
                    Palabra1 = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Palabra2 = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Combinacion = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormasVerbo", x => new { x.VerboId, x.Forma });
                    table.CheckConstraint("CK_FormasVerbo_Combinacion", "(\"Combinacion\" = 1) = (\"Palabra2\" IS NULL)");
                    table.ForeignKey(
                        name: "FK_FormasVerbo_Verbos_VerboId",
                        column: x => x.VerboId,
                        principalTable: "Verbos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TraduccionesVerbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Texto = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    EsPrincipal = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    VerboId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TraduccionesVerbo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TraduccionesVerbo_Verbos_VerboId",
                        column: x => x.VerboId,
                        principalTable: "Verbos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TraduccionesVerbo_VerboId",
                table: "TraduccionesVerbo",
                column: "VerboId",
                unique: true,
                filter: "\"EsPrincipal\"");

            // Índices sobre lower(), que el modelo de EF no puede declarar: el infinitivo no se repite (solo cuenta la primera
            // palabra) y un verbo no tiene dos traducciones iguales, sin distinguir mayúsculas.
            migrationBuilder.Sql(
                "CREATE UNIQUE INDEX \"IX_FormasVerbo_Infinitivo\" ON \"FormasVerbo\" (lower(\"Palabra1\")) WHERE \"Forma\" = 1;");
            migrationBuilder.Sql(
                "CREATE UNIQUE INDEX \"IX_TraduccionesVerbo_VerboId_Texto\" ON \"TraduccionesVerbo\" (\"VerboId\", lower(\"Texto\"));");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FormasVerbo");

            migrationBuilder.DropTable(
                name: "TraduccionesVerbo");

            migrationBuilder.DropTable(
                name: "Verbos");
        }
    }
}
