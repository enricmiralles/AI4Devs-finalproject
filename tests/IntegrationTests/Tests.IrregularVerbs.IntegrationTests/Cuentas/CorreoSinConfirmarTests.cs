using System.Net;
using Tests.IrregularVerbs.IntegrationTests.Support;

namespace Tests.IrregularVerbs.IntegrationTests.Cuentas
{
    /// <summary>
    /// E1.8.8 / E1.15: quien intenta iniciar sesión sin haber confirmado su email llega a "Confirma tu correo electrónico",
    /// único sitio desde el que puede pedir que se le reenvíe el enlace.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class CorreoSinConfirmarTests(IrregularVerbsWebFactory factory)
    {
        [Fact]
        public async Task La_pantalla_de_inicio_de_sesion_no_ofrece_reenviar_la_confirmacion()
        {
            using var cliente = factory.CrearCliente();

            string html = await (await cliente.GetAsync("/Account/Login")).Content.ReadAsStringAsync();

            Assert.DoesNotContain("ResendEmailConfirmation", html);
            Assert.DoesNotContain("CorreoSinConfirmar", html);
        }

        [Fact]
        public async Task Con_la_contrasena_correcta_lleva_a_la_pagina_de_confirmacion_que_reenvia_el_enlace()
        {
            string email = TestApp.EmailUnico("pendiente");
            await factory.CrearCuentaAsync(email, emailConfirmado: false);
            using var cliente = factory.CrearCliente();

            var login = await IniciarSesionAsync(cliente, email, TestApp.PasswordPorDefecto);

            Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
            string pagina = login.Headers.Location!.OriginalString;
            Assert.Contains("Account/CorreoSinConfirmar", pagina);

            string html = await (await cliente.GetAsync(pagina)).Content.ReadAsStringAsync();
            Assert.Contains(email, html);
            Assert.Empty(factory.Correo.EnviadosA(email));

            var reenvio = await cliente.EnviarFormularioAsync(pagina, []);
            Assert.Equal(HttpStatusCode.OK, reenvio.StatusCode);

            // Al abrir el enlace reenviado, la cuenta queda confirmada y ya puede iniciar sesión. El enlace lleva la vuelta a la
            // página de inicio, que la pantalla ofrece con "Continuar".
            string enlace = factory.Correo.UltimoEnlaceDeConfirmacion(email);
            Assert.Contains("returnUrl=%2F", enlace);
            var confirmacion = await cliente.ConfirmarCorreoAsync(enlace);
            Assert.Equal(HttpStatusCode.OK, confirmacion.StatusCode);
            Assert.Contains("href=\"https://localhost/\"", await confirmacion.Content.ReadAsStringAsync());
            Assert.True(await cliente.IntentarIniciarSesionAsync(email));
        }

        [Fact]
        public async Task Con_la_contrasena_incorrecta_muestra_el_error_generico_sin_revelar_que_falta_confirmar()
        {
            string email = TestApp.EmailUnico("pendienteerror");
            await factory.CrearCuentaAsync(email, emailConfirmado: false);
            using var cliente = factory.CrearCliente();

            var login = await IniciarSesionAsync(cliente, email, "otra-contrasena");

            Assert.Equal(HttpStatusCode.OK, login.StatusCode);
            // Se queda en la pantalla de inicio de sesión con el mensaje de error (el texto depende del idioma de la máquina).
            Assert.Contains("alerta alerta-error", await login.Content.ReadAsStringAsync());
        }

        [Fact]
        public async Task Un_token_manipulado_no_muestra_ningun_email_ni_permite_reenviar()
        {
            using var cliente = factory.CrearCliente();

            string html = await (await cliente.GetAsync("/Account/CorreoSinConfirmar?t=manipulado")).Content.ReadAsStringAsync();

            Assert.DoesNotContain("<form", html);
        }

        private static Task<HttpResponseMessage> IniciarSesionAsync(HttpClient cliente, string email, string password)
        {
            return cliente.EnviarFormularioAsync("/Account/Login", new Dictionary<string, string>
            {
                ["Input.Email"] = email,
                ["Input.Password"] = password,
                ["Input.RememberMe"] = "false",
            });
        }
    }
}
