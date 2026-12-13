using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IrregularVerbs.Infrastructure.Persistence.DBContext.Migrations
{
    /// <inheritdoc />
    public partial class VaciarTelefonoYDosFactores : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // E01-HU05: la plataforma no guarda el teléfono (R6) y «Mi cuenta» ya no ofrece la verificación en dos pasos (R5):
            // se vacían los datos que quedaban de las cuentas existentes. Las columnas de Identity se conservan.
            migrationBuilder.Sql(
                "UPDATE \"Usuarios\" SET \"PhoneNumber\" = NULL, \"PhoneNumberConfirmed\" = FALSE, \"TwoFactorEnabled\" = FALSE;");
            migrationBuilder.Sql(
                "DELETE FROM \"AspNetUserTokens\" WHERE \"LoginProvider\" = '[AspNetUserStore]' AND \"Name\" IN ('AuthenticatorKey', 'RecoveryCodes');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Los teléfonos y los datos de la verificación en dos pasos borrados no se recuperan.
        }
    }
}
