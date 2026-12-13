using System.Globalization;
using System.Net;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Infrastructure.AuthMail;
using IrregularVerbs.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.TestHost;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Tests.IrregularVerbs.IntegrationTests.Support;
using AuthRecursos = IrregularVerbs.Idioma.Recursos.Auth;
using TextosRecursos = IrregularVerbs.Idioma.Recursos.Textos;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Cuentas
{
    /// <summary>
    /// E01-HU04: recuperar la contraseña olvidada. El enlace del correo vale 30 minutos (Autenticacion:RecuperacionPassword), se
    /// usa una sola vez, deja de valer si la contraseña o el correo cambian por otra vía y se construye con la dirección pública.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class RecuperacionPasswordTests(IrregularVerbsWebFactory factory)
    {
        private const string PasswordNueva = "ClaveNueva123";

        /// <summary>Texto del recurso en español, el idioma de las respuestas sin cookie ni cabecera (no el de la cultura del hilo).</summary>
        private static string Texto(Type recurso, string clave)
        {
            var manager = (System.Resources.ResourceManager)recurso.GetProperty("ResourceManager")!.GetValue(null)!;

            return manager.GetString(clave, new CultureInfo("es"))!;
        }

        private static async Task<string> HtmlAsync(HttpResponseMessage respuesta) =>
            WebUtility.HtmlDecode(await respuesta.Content.ReadAsStringAsync());

        /// <summary>Ejecuta la acción con el reloj de la app en la hora real y lo deja así al terminar (es único para la colección).</summary>
        private async Task ConRelojAsync(Func<DateTimeOffset, Task> accion)
        {
            var ahora = DateTimeOffset.UtcNow;
            factory.Reloj.SetUtcNow(ahora);
            try
            {
                await accion(ahora);
            }
            finally
            {
                factory.Reloj.SetUtcNow(DateTimeOffset.UtcNow);
            }
        }

        private static Task<HttpResponseMessage> PedirEnlaceAsync(HttpClient cliente, string email) =>
            cliente.EnviarFormularioAsync("/Account/ForgotPassword", new Dictionary<string, string> { ["Input.Email"] = email });

        private static Task<HttpResponseMessage> FijarPasswordAsync(HttpClient cliente, string enlace, string email, string password) =>
            cliente.EnviarFormularioAsync(enlace, new Dictionary<string, string>
            {
                ["Input.Email"] = email,
                ["Input.Password"] = password,
                ["Input.ConfirmPassword"] = password,
            });

        private IReadOnlyList<CorreoEnviado> Enlaces(string email) =>
            factory.Correo.EnviadosA(email).Where(c => c.Tipo == CorreoDePrueba.Restablecimiento).ToList();

        private static Uri UriDelEnlace(CorreoEnviado correo) => new(WebUtility.HtmlDecode(correo.Contenido));

        /// <summary>Último enlace de recuperación enviado a ese correo, como ruta relativa a la app de pruebas.</summary>
        private string UltimoEnlace(string email) => UriDelEnlace(Enlaces(email).Last()).PathAndQuery;

        private static void AssertRedirige(HttpResponseMessage respuesta, string pagina)
        {
            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
            Assert.Contains(pagina, respuesta.Headers.Location?.OriginalString);
        }

        private async Task<T> ConCuentaAsync<T>(string email, Func<UserManager<UsuarioDominio>, UsuarioDominio, Task<T>> accion)
        {
            using var scope = factory.Services.CreateScope();
            var um = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();

            return await accion(um, (await um.FindByEmailAsync(email))!);
        }

        private Task CambiarCuentaAsync(string email, Action<UsuarioDominio> cambio) =>
            ConCuentaAsync(email, async (um, c) =>
            {
                cambio(c);
                Assert.True((await um.UpdateAsync(c)).Succeeded);

                return true;
            });

        // ---- Caducidad del enlace (R5) ----

        [Fact]
        public async Task El_enlace_vale_antes_de_30_minutos_y_no_despues()
        {
            string email = TestApp.EmailUnico("recuperaduracion");
            await factory.CrearCuentaAsync(email);

            await ConRelojAsync(async ahora =>
            {
                string codigo = await ConCuentaAsync(email, (um, c) => um.GeneratePasswordResetTokenAsync(c));

                factory.Reloj.SetUtcNow(ahora.AddMinutes(29));
                Assert.True(await VerificarAsync(email, codigo));

                factory.Reloj.SetUtcNow(ahora.AddMinutes(31));
                Assert.False(await VerificarAsync(email, codigo));
            });
        }

        private Task<bool> VerificarAsync(string email, string codigo) =>
            ConCuentaAsync(email, (um, c) => um.VerifyUserTokenAsync(
                c, um.Options.Tokens.PasswordResetTokenProvider, UserManager<UsuarioDominio>.ResetPasswordTokenPurpose, codigo));

        // ---- Pedir el enlace ----

        // CA2
        [Fact]
        public async Task Con_cuenta_muestra_el_mensaje_neutro_y_envia_el_enlace_a_la_direccion_publica()
        {
            string email = TestApp.EmailUnico("recuperaenvia");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();

            var respuesta = await PedirEnlaceAsync(cliente, email);

            AssertRedirige(respuesta, "Account/ForgotPasswordConfirmation");
            var confirmacion = await HtmlAsync(await cliente.GetAsync(respuesta.Headers.Location));
            Assert.Contains(Texto(typeof(AuthRecursos), nameof(AuthRecursos.CheckEmailToResetPassword)), confirmacion);
            var enlace = Assert.Single(Enlaces(email));
            string baseUrl = factory.Services.GetRequiredService<IDireccionPublica>().Base;
            Assert.StartsWith($"{baseUrl}/Account/ResetPassword?code=", UriDelEnlace(enlace).AbsoluteUri);
        }

        // CA3
        [Fact]
        public async Task Sin_cuenta_muestra_el_mismo_mensaje_y_no_envia_nada()
        {
            string email = TestApp.EmailUnico("recuperasincuenta");
            using var cliente = factory.CrearCliente();

            var respuesta = await PedirEnlaceAsync(cliente, email);

            AssertRedirige(respuesta, "Account/ForgotPasswordConfirmation");
            Assert.Empty(factory.Correo.EnviadosA(email));
        }

        // CA8
        [Fact]
        public async Task Una_cuenta_pendiente_de_confirmar_el_correo_ve_el_mismo_mensaje_y_no_recibe_nada()
        {
            string email = TestApp.EmailUnico("recuperapendiente");
            await factory.CrearCuentaAsync(email, emailConfirmado: false);
            using var cliente = factory.CrearCliente();

            var respuesta = await PedirEnlaceAsync(cliente, email);

            AssertRedirige(respuesta, "Account/ForgotPasswordConfirmation");
            Assert.Empty(Enlaces(email));
        }

        // Corrección de seguridad: el host de la petición no manda en el enlace.
        [Fact]
        public async Task El_enlace_no_usa_el_host_de_la_peticion()
        {
            string email = TestApp.EmailUnico("recuperahost");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();
            cliente.DefaultRequestHeaders.Host = "atacante.example";

            await PedirEnlaceAsync(cliente, email);

            var uri = UriDelEnlace(Assert.Single(Enlaces(email)));
            Assert.DoesNotContain("atacante.example", uri.Host);
            Assert.StartsWith(factory.Services.GetRequiredService<IDireccionPublica>().Base, uri.AbsoluteUri);
        }

        // CA7
        [Fact]
        public async Task Una_segunda_peticion_con_el_enlace_vigente_avisa_y_no_envia_otro_correo()
        {
            string email = TestApp.EmailUnico("recuperavigente");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();

            await ConRelojAsync(async ahora =>
            {
                AssertRedirige(await PedirEnlaceAsync(cliente, email), "Account/ForgotPasswordConfirmation");

                factory.Reloj.SetUtcNow(ahora.AddMinutes(5));
                var segunda = await PedirEnlaceAsync(cliente, email);

                Assert.Equal(HttpStatusCode.OK, segunda.StatusCode);
                Assert.Contains(Texto(typeof(TextosRecursos), nameof(TextosRecursos.RecuperacionEnlaceVigente)), await HtmlAsync(segunda));
                Assert.Single(Enlaces(email));
            });
        }

        // R9
        [Fact]
        public async Task Con_el_enlace_caducado_se_envia_otro()
        {
            string email = TestApp.EmailUnico("recuperacaducado");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();

            await ConRelojAsync(async ahora =>
            {
                await PedirEnlaceAsync(cliente, email);

                factory.Reloj.SetUtcNow(ahora.AddMinutes(31));
                AssertRedirige(await PedirEnlaceAsync(cliente, email), "Account/ForgotPasswordConfirmation");

                Assert.Equal(2, Enlaces(email).Count);
            });
        }

        // R7: el correo sale en el idioma por defecto de la instalación aunque la página esté en catalán.
        [Fact]
        public async Task El_correo_sale_en_el_idioma_por_defecto_con_la_pagina_en_catalan()
        {
            var captura = new CapturaCorreo();
            using var app = factory.WithWebHostBuilder(b => b.ConfigureTestServices(services =>
            {
                services.RemoveAll<IEmailSender<UsuarioDominio>>();
                services.AddScoped<IEmailSender<UsuarioDominio>, IdentityEmailSender>();
                services.RemoveAll<IEmailClient>();
                services.AddSingleton<IEmailClient>(captura);
            }));
            string email = TestApp.EmailUnico("recuperaidioma");
            await factory.CrearCuentaAsync(email);
            using var cliente = app.CrearCliente();
            await cliente.GetAsync("/Culture/Set?culture=ca&redirectUri=%2F");

            AssertRedirige(await PedirEnlaceAsync(cliente, email), "Account/ForgotPasswordConfirmation");

            var enviado = Assert.Single(captura.Enviados);
            Assert.Equal(email, enviado.Email);
            string asuntoEs = TextosRecursos.ResourceManager.GetString(nameof(TextosRecursos.CorreoRestablecerEnlaceAsunto), new CultureInfo("es"))!;
            string asuntoCa = TextosRecursos.ResourceManager.GetString(nameof(TextosRecursos.CorreoRestablecerEnlaceAsunto), new CultureInfo("ca"))!;
            Assert.Equal(asuntoEs, enviado.Asunto);
            Assert.NotEqual(asuntoCa, enviado.Asunto);
        }

        private sealed class CapturaCorreo : IEmailClient
        {
            public List<(string Email, string Asunto, string Cuerpo)> Enviados { get; } = [];

            public Task SendEmailAsync(string email, string subject, string htmlMessage)
            {
                this.Enviados.Add((email, subject, htmlMessage));

                return Task.CompletedTask;
            }
        }

        // ---- Fijar la contraseña nueva ----

        // CA4 (y R9: tras usar el enlace se puede pedir otro al momento)
        [Fact]
        public async Task Con_el_enlace_entra_con_la_contrasena_nueva_y_la_anterior_no_sirve()
        {
            string email = TestApp.EmailUnico("recuperanueva");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();
            await PedirEnlaceAsync(cliente, email);

            AssertRedirige(await FijarPasswordAsync(cliente, UltimoEnlace(email), email, PasswordNueva), "Account/ResetPasswordConfirmation");

            using var otro = factory.CrearCliente();
            Assert.True(await otro.IntentarIniciarSesionAsync(email, PasswordNueva));
            using var anterior = factory.CrearCliente();
            Assert.False(await anterior.IntentarIniciarSesionAsync(email, TestApp.PasswordPorDefecto));

            // El enlace usado ya no está vigente: se puede pedir otro al momento.
            using var pide = factory.CrearCliente();
            AssertRedirige(await PedirEnlaceAsync(pide, email), "Account/ForgotPasswordConfirmation");
            Assert.Equal(2, Enlaces(email).Count);
        }

        // CA5
        [Fact]
        public async Task Un_enlace_ya_usado_es_no_valido_y_no_cambia_la_contrasena()
        {
            string email = TestApp.EmailUnico("recuperausado");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();
            await PedirEnlaceAsync(cliente, email);
            string enlace = UltimoEnlace(email);
            AssertRedirige(await FijarPasswordAsync(cliente, enlace, email, PasswordNueva), "Account/ResetPasswordConfirmation");

            AssertRedirige(await FijarPasswordAsync(cliente, enlace, email, "OtraClave456"), "Account/InvalidPasswordReset");

            using var otro = factory.CrearCliente();
            Assert.True(await otro.IntentarIniciarSesionAsync(email, PasswordNueva));
        }

        // CA5 (caducado)
        [Fact]
        public async Task Un_enlace_caducado_es_no_valido_y_no_cambia_la_contrasena()
        {
            string email = TestApp.EmailUnico("recuperacaducadouso");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();

            await ConRelojAsync(async ahora =>
            {
                await PedirEnlaceAsync(cliente, email);
                factory.Reloj.SetUtcNow(ahora.AddMinutes(31));

                AssertRedirige(await FijarPasswordAsync(cliente, UltimoEnlace(email), email, PasswordNueva), "Account/InvalidPasswordReset");
            });

            using var otro = factory.CrearCliente();
            Assert.True(await otro.IntentarIniciarSesionAsync(email, TestApp.PasswordPorDefecto));
        }

        // CA9
        [Fact]
        public async Task Un_enlace_anterior_a_un_restablecimiento_del_administrador_es_no_valido()
        {
            string email = TestApp.EmailUnico("recuperaadmin");
            int id = await factory.CrearCuentaAsync(email);
            string emailAdmin = TestApp.EmailUnico("admin-recupera");
            await factory.CrearCuentaAsync(emailAdmin, roles: nameof(Rol.Administrador));
            using var admin = await factory.IniciarSesionAsync(emailAdmin);
            using var cliente = factory.CrearCliente();
            await PedirEnlaceAsync(cliente, email);
            string enlace = UltimoEnlace(email);

            await (await admin.PostAsync($"/api/usuarios/{id}/restablecimiento-password", null)).LeerSinDatosAsync();

            AssertRedirige(await FijarPasswordAsync(cliente, enlace, email, PasswordNueva), "Account/InvalidPasswordReset");
            using var otro = factory.CrearCliente();
            Assert.False(await otro.IntentarIniciarSesionAsync(email, PasswordNueva));
        }

        // R10: cambiar el correo invalida el enlace.
        [Fact]
        public async Task Un_enlace_anterior_a_un_cambio_de_correo_es_no_valido()
        {
            string email = TestApp.EmailUnico("recuperacorreo");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();
            await PedirEnlaceAsync(cliente, email);
            string enlace = UltimoEnlace(email);
            string nuevo = TestApp.EmailUnico("recuperacorreonuevo");
            await ConCuentaAsync(email, async (um, c) =>
            {
                string token = await um.GenerateChangeEmailTokenAsync(c, nuevo);
                Assert.True((await um.ChangeEmailAsync(c, nuevo, token)).Succeeded);

                return true;
            });

            AssertRedirige(await FijarPasswordAsync(cliente, enlace, nuevo, PasswordNueva), "Account/InvalidPasswordReset");
        }

        [Theory]
        [InlineData("")]
        [InlineData("?code=%25%25%25")]
        [InlineData("?code=")]
        public async Task Un_codigo_ausente_o_mal_formado_lleva_a_enlace_no_valido_sin_error(string consulta)
        {
            using var cliente = factory.CrearCliente();

            var respuesta = await cliente.GetAsync("/Account/ResetPassword" + consulta);

            AssertRedirige(respuesta, "Account/InvalidPasswordReset");
        }

        [Fact]
        public async Task La_pagina_de_enlace_no_valido_ofrece_pedir_otro()
        {
            using var cliente = factory.CrearCliente();

            var html = await HtmlAsync(await cliente.GetAsync("/Account/InvalidPasswordReset"));

            Assert.Contains(Texto(typeof(AuthRecursos), nameof(AuthRecursos.InvalidPasswordResetMessage)), html);
            Assert.Contains("Account/ForgotPassword", html);
        }

        // RN2
        [Fact]
        public async Task Una_contrasena_de_menos_de_6_caracteres_se_rechaza_sin_cambiar_nada()
        {
            string email = TestApp.EmailUnico("recuperacorta");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();
            await PedirEnlaceAsync(cliente, email);

            var respuesta = await FijarPasswordAsync(cliente, UltimoEnlace(email), email, "corta");

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            using var otro = factory.CrearCliente();
            Assert.True(await otro.IntentarIniciarSesionAsync(email, TestApp.PasswordPorDefecto));
        }

        // RN3
        [Fact]
        public async Task Fijar_la_contrasena_con_el_enlace_quita_la_marca_de_cambio_obligatorio()
        {
            string email = TestApp.EmailUnico("recuperamarca");
            await factory.CrearCuentaAsync(email);
            await CambiarCuentaAsync(email, c => c.ExigirCambioPassword());
            using var cliente = factory.CrearCliente();
            await PedirEnlaceAsync(cliente, email);

            AssertRedirige(await FijarPasswordAsync(cliente, UltimoEnlace(email), email, PasswordNueva), "Account/ResetPasswordConfirmation");

            Assert.False(await ConCuentaAsync(email, (um, c) => Task.FromResult(c.DebeCambiarPassword)));
            using var otro = factory.CrearCliente();
            Assert.True(await otro.IntentarIniciarSesionAsync(email, PasswordNueva));
        }

        // RN4
        [Fact]
        public async Task Una_cuenta_inactiva_cambia_la_contrasena_pero_sigue_sin_poder_entrar()
        {
            string email = TestApp.EmailUnico("recuperainactiva");
            await factory.CrearCuentaAsync(email);
            await CambiarCuentaAsync(email, c => c.Desactivar());
            using var cliente = factory.CrearCliente();
            await PedirEnlaceAsync(cliente, email);

            AssertRedirige(await FijarPasswordAsync(cliente, UltimoEnlace(email), email, PasswordNueva), "Account/ResetPasswordConfirmation");

            using var otro = factory.CrearCliente();
            var login = await otro.EnviarFormularioAsync("/Account/Login", new Dictionary<string, string>
            {
                ["Input.Email"] = email,
                ["Input.Password"] = PasswordNueva,
                ["Input.RememberMe"] = "false",
            });
            Assert.Equal(HttpStatusCode.OK, login.StatusCode);
            Assert.Contains(Texto(typeof(TextosRecursos), nameof(TextosRecursos.LoginCuentaInactiva)), await HtmlAsync(login));
            Assert.True(await ConCuentaAsync(email, (um, c) => Task.FromResult(!c.Activa)));
        }

        // R11 (ya cubierto con el bloqueo en BloqueoCuentaTests): CA10
        [Fact]
        public async Task Fijar_la_contrasena_cierra_las_demas_sesiones()
        {
            string email = TestApp.EmailUnico("recuperasesion");
            await factory.CrearCuentaAsync(email);
            using var sesion = await factory.IniciarSesionAsync(email);
            var tokens = await sesion.ObtenerTokensAsync(factory);
            using var cliente = factory.CrearCliente();
            await PedirEnlaceAsync(cliente, email);

            AssertRedirige(await FijarPasswordAsync(cliente, UltimoEnlace(email), email, PasswordNueva), "Account/ResetPasswordConfirmation");

            // El refresh token de la otra sesión se rechaza al instante.
            using var renovacion = factory.CrearCliente();
            var respuesta = await renovacion.PostAsync("/connect/token", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["client_id"] = "irregularverbs-wasm",
                ["refresh_token"] = tokens.RefreshToken!,
            }));
            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);

            // Su cookie cae en la siguiente revalidación del sello (1 minuto).
            await ConRelojAsync(async ahora =>
            {
                factory.Reloj.SetUtcNow(ahora.AddMinutes(2));

                Assert.Equal(HttpStatusCode.Unauthorized, (await sesion.GetAsync("/api/mi-cuenta")).StatusCode);
            });
        }
    }
}
