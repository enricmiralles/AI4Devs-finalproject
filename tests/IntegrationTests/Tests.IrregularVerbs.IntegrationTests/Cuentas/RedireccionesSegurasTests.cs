using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Support;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Cuentas
{
    /// <summary>
    /// E1 RF-11.3 / E1.42 (hallazgo 13): tras iniciar o cerrar sesión solo se va a direcciones del propio sitio
    /// (<c>DireccionLocal</c>). Una dirección de otro sitio, incluida <c>//otro.com</c>, lleva a la página de inicio sin
    /// error. La vuelta de una aplicación cliente (<c>/connect/authorize?...</c>) es local y se conserva.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class RedireccionesSegurasTests(IrregularVerbsWebFactory factory)
    {
        private async Task<HttpResponseMessage> IniciarSesionConVueltaAsync(string returnUrl)
        {
            string email = TestApp.EmailUnico("vuelta");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();

            return await cliente.EnviarFormularioAsync($"/Account/Login?ReturnUrl={Uri.EscapeDataString(returnUrl)}", new Dictionary<string, string>
            {
                ["Input.Email"] = email,
                ["Input.Password"] = TestApp.PasswordPorDefecto,
            });
        }

        private static void AssertRedirigeA(HttpResponseMessage respuesta, string rutaEsperada)
        {
            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
            Uri destino = respuesta.Headers.Location!;
            Assert.True(destino.IsAbsoluteUri, $"Se esperaba una dirección absoluta y llegó {destino}");
            Assert.Equal("localhost", destino.Host);
            Assert.Equal(rutaEsperada, destino.PathAndQuery);
        }

        [Theory]
        [InlineData("/clientes", "/clientes")]
        [InlineData("clientes", "/clientes")]
        [InlineData("https://localhost/clientes", "/clientes")]
        [InlineData("/connect/authorize?client_id=app&redirect_uri=miapp%3A%2F%2Fcallback", "/connect/authorize?client_id=app&redirect_uri=miapp%3A%2F%2Fcallback")]
        public async Task Tras_iniciar_sesion_va_a_la_direccion_del_propio_sitio(string returnUrl, string esperada)
        {
            AssertRedirigeA(await IniciarSesionConVueltaAsync(returnUrl), esperada);
        }

        [Theory]
        [InlineData("//evil.com/login")]
        [InlineData("https://evil.com/login")]
        [InlineData("///evil.com")]
        [InlineData("javascript:alert(1)")]
        public async Task Tras_iniciar_sesion_una_direccion_de_otro_sitio_lleva_a_la_pagina_de_inicio(string returnUrl)
        {
            AssertRedirigeA(await IniciarSesionConVueltaAsync(returnUrl), "/");
        }

        [Fact]
        public async Task Tras_iniciar_sesion_una_ruta_con_barra_invertida_no_sale_del_sitio()
        {
            var respuesta = await IniciarSesionConVueltaAsync("/\\evil.com");

            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
            Assert.Equal("localhost", respuesta.Headers.Location!.Host);
        }

        [Theory]
        [InlineData("clientes", "/clientes")]
        [InlineData("//evil.com", "/")]
        [InlineData("https://evil.com", "/")]
        public async Task Al_cerrar_sesion_solo_se_vuelve_a_una_direccion_del_propio_sitio(string returnUrl, string esperada)
        {
            string email = TestApp.EmailUnico("cierre");
            await factory.CrearCuentaAsync(email);
            using var cliente = await factory.IniciarSesionAsync(email);

            // El formulario de cierre de sesión está en la barra de navegación: de ahí sale el token antifalsificación.
            string html = await cliente.GetStringAsync("/");
            string token = WebUtility.HtmlDecode(Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]*)\"").Groups[1].Value);
            Assert.False(string.IsNullOrEmpty(token));

            var respuesta = await cliente.PostAsync("/Account/Logout", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["ReturnUrl"] = returnUrl,
            }));

            AssertRedirigeA(respuesta, esperada);
        }

        /// <summary>Crea una cuenta sin confirmar y devuelve su enlace de confirmación con la dirección de vuelta indicada.</summary>
        private async Task<string> EnlaceConfirmacionAsync(string email, string returnUrl)
        {
            await factory.CrearCuentaAsync(email, emailConfirmado: false);
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
            UsuarioDominio cuenta = (await userManager.FindByEmailAsync(email))!;
            string codigo = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(await userManager.GenerateEmailConfirmationTokenAsync(cuenta)));

            return $"/Account/ConfirmEmail?userId={cuenta.Id}&code={codigo}&returnUrl={Uri.EscapeDataString(returnUrl)}";
        }

        [Fact]
        public async Task Tras_confirmar_el_correo_se_ofrece_continuar_a_la_direccion_de_vuelta_si_es_del_propio_sitio()
        {
            string email = TestApp.EmailUnico("confirmar-vuelta");
            using var cliente = factory.CrearCliente();
            string vuelta = "/connect/authorize?client_id=app&redirect_uri=miapp%3A%2F%2Fcallback";
            string html = WebUtility.HtmlDecode(await (await cliente.ConfirmarCorreoAsync(await EnlaceConfirmacionAsync(email, vuelta))).Content.ReadAsStringAsync());

            Assert.Contains($"href=\"https://localhost{vuelta}\"", html);
        }

        [Fact]
        public async Task Tras_confirmar_el_correo_no_se_ofrece_continuar_a_otro_sitio()
        {
            string email = TestApp.EmailUnico("confirmar-ajena");
            using var cliente = factory.CrearCliente();
            string html = WebUtility.HtmlDecode(await (await cliente.ConfirmarCorreoAsync(await EnlaceConfirmacionAsync(email, "//evil.com"))).Content.ReadAsStringAsync());

            Assert.DoesNotContain("evil.com", html);
        }
    }
}
