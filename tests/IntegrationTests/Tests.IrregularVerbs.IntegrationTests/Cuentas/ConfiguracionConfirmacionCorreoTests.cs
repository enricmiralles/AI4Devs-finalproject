using System.Net;
using IrregularVerbsWeb.Infrastructure.AuthMail;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Tests.IrregularVerbs.IntegrationTests.Support;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Cuentas
{
    /// <summary>
    /// Autenticacion:ConfirmarEmail:RequiereConfirmarEmail. Cada test levanta otra instancia de la app sobre la misma base de datos con la
    /// configuración que necesita.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ConfiguracionConfirmacionCorreoTests(IrregularVerbsWebFactory factory)
    {
        [Fact]
        public async Task Sin_exigir_la_confirmacion_el_registro_no_envia_correo_e_inicia_la_sesion()
        {
            using var app = factory.WithWebHostBuilder(b => b.UseSetting("Autenticacion:ConfirmarEmail:RequiereConfirmarEmail", "false"));
            using var cliente = app.CrearCliente();
            string email = TestApp.EmailUnico("sinconfirmacion");

            var registro = await cliente.EnviarFormularioAsync("/Account/Register", new Dictionary<string, string>
            {
                ["Input.Email"] = email,
                ["Input.Password"] = TestApp.PasswordPorDefecto,
                ["Input.ConfirmPassword"] = TestApp.PasswordPorDefecto,
            });

            Assert.Equal(HttpStatusCode.Redirect, registro.StatusCode);
            Assert.DoesNotContain("RegisterConfirmation", registro.Headers.Location?.OriginalString);
            Assert.Empty(factory.Correo.EnviadosA(email));
            Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/mi-cuenta")).StatusCode);

            // La cuenta queda con el email sin confirmar: solo la autenticación usa ese dato.
            using var scope = app.Services.CreateScope();
            var cuenta = await scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>().FindByEmailAsync(email);
            Assert.False(cuenta!.EmailConfirmed);
        }

        [Fact]
        public void Exigir_la_confirmacion_sin_proveedor_de_correo_real_impide_arrancar()
        {
            using var app = factory.WithWebHostBuilder(b => b.ConfigureTestServices(services =>
            {
                services.RemoveAll<IEmailSender<UsuarioDominio>>();
                services.AddScoped<IEmailSender<UsuarioDominio>, IdentityNoOpEmailSender>();
            }));

            var error = Assert.ThrowsAny<Exception>(() => app.CreateClient());

            Assert.Contains("RequiereConfirmarEmail", error.GetBaseException().Message);
        }
    }
}
