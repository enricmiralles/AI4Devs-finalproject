using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using IrregularVerbs.Application.Usuario.IRepositories;
using Tests.IrregularVerbs.IntegrationTests.Support;
using DbContext = IrregularVerbs.Infrastructure.Persistence.DBContext.DbContext;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Cuentas
{
    /// <summary>
    /// Las columnas de texto usan la collation de la base de datos (determinista: distingue mayúsculas, acentos y la ñ). Las
    /// búsquedas de cuentas no distinguen mayúsculas (Identity busca por las columnas normalizadas y los repositorios usan
    /// <c>lower()</c>), pero sí acentos (spec <c>politica-cuentas</c>).
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ComparacionTextoTests(IrregularVerbsWebFactory factory)
    {
        [Fact]
        public async Task Las_columnas_de_texto_de_DbContext_usan_la_collation_de_la_base_de_datos()
        {
            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DbContext>();
            string[] tablas = db.Model.GetEntityTypes().Select(e => e.GetTableName()).OfType<string>().Distinct().ToArray();

            var conCollationPropia = await db.Database
                .SqlQuery<string>(
                    $"""
                    SELECT table_name || '.' || column_name AS "Value" FROM information_schema.columns
                    WHERE table_schema = 'public' AND collation_name IS NOT NULL AND table_name = ANY({tablas})
                    """)
                .ToListAsync();
            var distingue = await db.Database
                .SqlQueryRaw<bool>("SELECT ('José' <> 'jose') AND ('JOSE' <> 'jose') AND ('Muñoz' <> 'Munoz') AS \"Value\"")
                .SingleAsync();

            Assert.Empty(conCollationPropia);
            Assert.True(distingue);
        }

        [Fact]
        public async Task El_login_trata_un_email_con_otras_mayusculas_como_el_mismo()
        {
            string sufijo = Guid.NewGuid().ToString("N");
            await factory.CrearCuentaAsync($"jose.{sufijo}@centro.es");
            using var cliente = factory.CrearCliente();

            Assert.True(await cliente.IntentarIniciarSesionAsync($"Jose.{sufijo}@Centro.ES"));
        }

        [Fact]
        public async Task El_login_distingue_un_email_con_otros_acentos()
        {
            string sufijo = Guid.NewGuid().ToString("N");
            await factory.CrearCuentaAsync($"jose.{sufijo}@centro.es");
            using var cliente = factory.CrearCliente();

            Assert.False(await cliente.IntentarIniciarSesionAsync($"José.{sufijo}@centro.es"));
        }

        [Fact]
        public async Task El_registro_con_el_mismo_email_con_otros_acentos_se_rechaza()
        {
            string sufijo = Guid.NewGuid().ToString("N");
            await factory.CrearCuentaAsync($"jose.{sufijo}@centro.es");
            using var cliente = factory.CrearCliente();

            var respuesta = await cliente.EnviarFormularioAsync("/Account/Register", new Dictionary<string, string>
            {
                ["Input.Email"] = $"José.{sufijo}@centro.es",
                ["Input.Password"] = TestApp.PasswordPorDefecto,
                ["Input.ConfirmPassword"] = TestApp.PasswordPorDefecto,
            });

            // Lo rechaza la restricción del nombre de usuario (sin acentos), antes de llegar a la BD.
            Assert.NotEqual(HttpStatusCode.Redirect, respuesta.StatusCode);

            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
            Assert.Equal(1, await userManager.Users.CountAsync(u => u.NormalizedEmail!.Contains(sufijo.ToUpperInvariant())));
        }

        [Fact]
        public async Task Crear_una_cuenta_directamente_con_el_mismo_email_con_otras_mayusculas_lo_rechaza_Identity()
        {
            string sufijo = Guid.NewGuid().ToString("N");
            await factory.CrearCuentaAsync($"jose.{sufijo}@centro.es");

            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
            var duplicada = new UsuarioDominio($"otro-{sufijo}", $"JOSE.{sufijo}@Centro.es", DateTime.UtcNow, "", null, "");

            var resultado = await userManager.CreateAsync(duplicada, TestApp.PasswordPorDefecto);

            Assert.False(resultado.Succeeded);
            Assert.Contains(resultado.Errors, e => e.Code == "DuplicateEmail");
        }

        [Fact]
        public async Task El_repositorio_busca_el_nombre_de_usuario_sin_distinguir_mayusculas()
        {
            string sufijo = Guid.NewGuid().ToString("N");
            string email = $"jose.{sufijo}@centro.es";
            await factory.CrearCuentaAsync(email);

            using var scope = factory.Services.CreateScope();
            var repositorio = scope.ServiceProvider.GetRequiredService<IRepositoryUsuario>();

            var encontrada = await repositorio.Get(email.ToUpperInvariant(), CancellationToken.None);

            Assert.NotNull(encontrada);
            Assert.Equal(email, encontrada.UserName);
        }
    }
}
