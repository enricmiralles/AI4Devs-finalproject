using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IrregularVerbs.Infrastructure.Persistence.DBContext.Migrations
{
    /// <inheritdoc />
    public partial class BloqueoIndefinidoAInactiva : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // E01-HU13 (ADR-T-0007): desaparece el bloqueo indefinido del Administrador (LockoutEnd = DateTimeOffset.MaxValue); su
            // papel lo cumple la cuenta inactiva. Las cuentas bloqueadas así (fin de bloqueo del año 9000 en adelante) pasan a
            // inactivas, sin bloqueo ni recuento de intentos, para que nadie bloqueado por el Administrador recupere el acceso.
            migrationBuilder.Sql(
                "UPDATE \"Usuarios\" SET \"Activa\" = FALSE, \"LockoutEnd\" = NULL, \"AccessFailedCount\" = 0 " +
                "WHERE \"LockoutEnd\" >= TIMESTAMPTZ '9000-01-01 00:00:00+00';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No se revierte: no se sabe qué cuentas eran inactivas antes de la migración.
        }
    }
}
