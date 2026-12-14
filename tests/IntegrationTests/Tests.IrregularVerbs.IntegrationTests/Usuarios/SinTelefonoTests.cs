using System.Net;
using System.Text;
using System.Text.Json;
using IrregularVerbs.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Support;
using DbContext = IrregularVerbs.Infrastructure.Persistence.DBContext.DbContext;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Usuarios
{
    /// <summary>E01-HU05 R6: la plataforma no guarda el teléfono de nadie (ni lo pide en la gestión de cuentas).</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class SinTelefonoTests(IrregularVerbsWebFactory factory)
    {
        private const string MigracionAnterior = "20261213110352_AnadirCuentaActiva";

        private async Task<HttpClient> NuevoAdministradorAsync()
        {
            string email = TestApp.EmailUnico("admin-sin-telefono");
            await factory.CrearCuentaAsync(email, roles: nameof(Rol.Administrador));

            return await factory.IniciarSesionAsync(email);
        }

        [Fact]
        public async Task El_listado_de_cuentas_no_devuelve_telefono()
        {
            using var admin = await NuevoAdministradorAsync();

            string json = await (await admin.GetAsync("/api/usuarios")).Content.ReadAsStringAsync();

            Assert.DoesNotContain("\"telefono\"", json, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task Editar_una_cuenta_con_un_telefono_en_el_cuerpo_no_lo_guarda()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("sin-telefono");
            int id = await factory.CrearCuentaAsync(email, nombre: "Ana");

            var respuesta = await admin.PutAsync($"/api/usuarios/{id}",
                new StringContent($$"""{"email":"{{email}}","nombre":"Anna","apellidos":"Puig","telefono":"600123123"}""", Encoding.UTF8, "application/json"));

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            using var scope = factory.Services.CreateScope();
            var cuenta = (await scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>().FindByIdAsync(id.ToString()))!;
            Assert.Equal("Anna", cuenta.Nombre);
            Assert.Null(cuenta.PhoneNumber);
        }

        // Migración VaciarTelefonoYDosFactores: vacía el teléfono y la verificación en dos pasos de las cuentas existentes.
        [Fact]
        public async Task La_migracion_vacia_el_telefono_y_la_verificacion_en_dos_pasos_de_las_cuentas_existentes()
        {
            string email = TestApp.EmailUnico("migracion");
            int id = await factory.CrearCuentaAsync(email);

            using (var scope = factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<DbContext>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
                var cuenta = (await userManager.FindByIdAsync(id.ToString()))!;

                // Se vuelve a la migración anterior (su Down no toca datos), se deja la cuenta como estaba antes y se reaplica.
                await db.GetInfrastructure().GetRequiredService<Microsoft.EntityFrameworkCore.Migrations.IMigrator>().MigrateAsync(MigracionAnterior);
                await db.Database.ExecuteSqlRawAsync(
                    "UPDATE \"Usuarios\" SET \"PhoneNumber\" = '600123123', \"PhoneNumberConfirmed\" = TRUE, \"TwoFactorEnabled\" = TRUE WHERE \"idUsuario\" = {0}", id);
                await userManager.SetAuthenticationTokenAsync(cuenta, "[AspNetUserStore]", "AuthenticatorKey", "CLAVE");
                await userManager.SetAuthenticationTokenAsync(cuenta, "[AspNetUserStore]", "RecoveryCodes", "A;B");
                await userManager.SetAuthenticationTokenAsync(cuenta, "[IrregularVerbs]", "Otro", "se conserva");

                await db.Database.MigrateAsync();
            }

            using var lectura = factory.Services.CreateScope();
            var um = lectura.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
            var resultado = (await um.FindByIdAsync(id.ToString()))!;
            Assert.Null(resultado.PhoneNumber);
            Assert.False(resultado.PhoneNumberConfirmed);
            Assert.False(resultado.TwoFactorEnabled);
            Assert.Null(await um.GetAuthenticationTokenAsync(resultado, "[AspNetUserStore]", "AuthenticatorKey"));
            Assert.Null(await um.GetAuthenticationTokenAsync(resultado, "[AspNetUserStore]", "RecoveryCodes"));
            Assert.Equal("se conserva", await um.GetAuthenticationTokenAsync(resultado, "[IrregularVerbs]", "Otro"));
        }
    }
}
