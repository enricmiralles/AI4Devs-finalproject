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
    /// E1 RF-09, RF-15: las opciones que envían un enlace por correo solo se ofrecen con un proveedor de correo real.
    /// "¿Has olvidado tu contraseña?" y cambiar el correo, con proveedor; el botón de verificar el correo, con proveedor y
    /// exigiendo la confirmación. La factoría tiene proveedor (<c>factory.Correo</c>) y exige la confirmación.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ProveedorCorreoTests(IrregularVerbsWebFactory factory)
    {
        private const string EnlaceRecuperacion = "href=\"Account/ForgotPassword\"";
        private const string BotonVerificacion = "form=\"send-verification-form\"";
        private const string CampoCorreoNuevo = "id=\"Input.NewEmail\"";

        /// <summary>Otra instancia de la app sin proveedor de correo real (y, por tanto, sin exigir la confirmación).</summary>
        private WebApplicationFactory<Program> SinProveedor() => factory.WithWebHostBuilder(b =>
        {
            b.UseSetting("Autenticacion:RequiereConfirmarEmail", "false");
            b.ConfigureTestServices(services =>
            {
                services.RemoveAll<IEmailSender<UsuarioDominio>>();
                services.AddScoped<IEmailSender<UsuarioDominio>, IdentityNoOpEmailSender>();
            });
        });

        /// <summary>Inicia sesión en la app indicada con una cuenta nueva con el correo sin confirmar.</summary>
        private async Task<HttpClient> SesionSinConfirmarAsync(WebApplicationFactory<Program> app)
        {
            string email = TestApp.EmailUnico("correo");
            await factory.CrearCuentaAsync(email, emailConfirmado: false);
            HttpClient cliente = app.CrearCliente();

            Assert.True(await cliente.IntentarIniciarSesionAsync(email));

            return cliente;
        }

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

        [Fact]
        public async Task Sin_proveedor_no_se_ofrece_verificar_ni_cambiar_el_correo()
        {
            using var app = SinProveedor();
            using var cliente = await SesionSinConfirmarAsync(app);

            string html = await HtmlAsync(cliente, "/Account/Manage/Email");

            Assert.DoesNotContain(BotonVerificacion, html);
            Assert.DoesNotContain(CampoCorreoNuevo, html);
        }

        [Fact]
        public async Task Con_proveedor_sin_exigir_la_confirmacion_se_puede_cambiar_el_correo_pero_no_se_ofrece_verificarlo()
        {
            using var app = factory.WithWebHostBuilder(b => b.UseSetting("Autenticacion:RequiereConfirmarEmail", "false"));
            using var cliente = await SesionSinConfirmarAsync(app);

            string html = await HtmlAsync(cliente, "/Account/Manage/Email");

            Assert.DoesNotContain(BotonVerificacion, html);
            Assert.Contains(CampoCorreoNuevo, html);
        }

        [Fact]
        public async Task Con_proveedor_y_exigiendo_la_confirmacion_se_ofrece_verificar_y_cambiar_el_correo()
        {
            // Con la confirmación exigida, una cuenta sin confirmar no puede iniciar sesión: se entra confirmada y se deja
            // sin confirmar después (como una sesión abierta antes de cambiar la configuración).
            string email = TestApp.EmailUnico("verificar");
            await factory.CrearCuentaAsync(email);
            using var cliente = await factory.IniciarSesionAsync(email);
            using (var scope = factory.Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
                UsuarioDominio cuenta = (await userManager.FindByEmailAsync(email))!;
                cuenta.EmailConfirmed = false;
                Assert.True((await userManager.UpdateAsync(cuenta)).Succeeded);
            }

            string html = await HtmlAsync(cliente, "/Account/Manage/Email");

            Assert.Contains(BotonVerificacion, html);
            Assert.Contains(CampoCorreoNuevo, html);
        }
    }
}
