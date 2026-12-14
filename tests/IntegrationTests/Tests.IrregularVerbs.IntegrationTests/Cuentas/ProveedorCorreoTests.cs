using System.Net;
using IrregularVerbsWeb.Infrastructure.AuthMail;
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
    /// E1 RF-09: la opción que envía un enlace por correo ("¿Has olvidado tu contraseña?") solo se ofrece con un proveedor de
    /// correo real. La factoría tiene proveedor (<c>factory.Correo</c>) y exige la confirmación.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ProveedorCorreoTests(IrregularVerbsWebFactory factory)
    {
        private const string EnlaceRecuperacion = "href=\"Account/ForgotPassword\"";

        /// <summary>Otra instancia de la app sin proveedor de correo real (y, por tanto, sin exigir la confirmación).</summary>
        private WebApplicationFactory<Program> SinProveedor() => factory.WithWebHostBuilder(b =>
        {
            b.UseSetting("Autenticacion:ConfirmarEmail:RequiereConfirmarEmail", "false");
            b.ConfigureTestServices(services =>
            {
                services.RemoveAll<IEmailSender<UsuarioDominio>>();
                services.AddScoped<IEmailSender<UsuarioDominio>, IdentityNoOpEmailSender>();
            });
        });

        private static async Task<string> HtmlAsync(HttpClient cliente, string ruta)
        {
            var respuesta = await cliente.GetAsync(ruta);
            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);

            return await respuesta.Content.ReadAsStringAsync();
        }

        [Fact]
        public async Task Con_proveedor_se_ofrece_recuperar_la_contrasena()
        {
            using var cliente = factory.CrearCliente();

            Assert.Contains(EnlaceRecuperacion, await HtmlAsync(cliente, "/Account/Login"));
            Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/Account/ForgotPassword")).StatusCode);
        }

        [Fact]
        public async Task Sin_proveedor_no_se_ofrece_recuperar_la_contrasena_ni_por_su_direccion()
        {
            using var app = SinProveedor();
            using var cliente = app.CrearCliente();

            Assert.DoesNotContain(EnlaceRecuperacion, await HtmlAsync(cliente, "/Account/Login"));

            foreach (string ruta in new[] { "/Account/ForgotPassword", "/Account/ForgotPasswordConfirmation", "/Account/ResetPassword" })
            {
                var respuesta = await cliente.GetAsync(ruta);
                Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
                Assert.Equal("/Account/Login", respuesta.Headers.Location?.OriginalString);
            }
        }
    }
}
