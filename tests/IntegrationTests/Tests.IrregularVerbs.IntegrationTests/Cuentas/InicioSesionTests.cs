using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using IrregularVerbs.Idioma.Recursos;
using IrregularVerbs.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Support;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Cuentas
{
    /// <summary>
    /// E01-HU01: inicio y cierre de sesión con correo y contraseña. Los escenarios CA2, CA3 y CA5 a CA14 de orden de mensajes
    /// están cubiertos con más detalle en <c>LoginHandlerTests</c>; aquí se comprueban por el formulario real.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class InicioSesionTests(IrregularVerbsWebFactory factory)
    {
        private static string Texto(string clave, string cultura) =>
            Textos.ResourceManager.GetString(clave, new CultureInfo(cultura))!;

        /// <summary>HTML de la respuesta con las entidades decodificadas, para compararlo con los textos de los recursos.</summary>
        private static async Task<string> HtmlAsync(HttpResponseMessage respuesta) =>
            WebUtility.HtmlDecode(await respuesta.Content.ReadAsStringAsync());

        private static HttpClient ConIdioma(HttpClient cliente, string cultura)
        {
            cliente.DefaultRequestHeaders.AcceptLanguage.ParseAdd(cultura);
            return cliente;
        }

        private static Task<HttpResponseMessage> IniciarSesionAsync(HttpClient cliente, string email, string password, bool recordarme = false) =>
            cliente.EnviarFormularioAsync("/Account/Login", new Dictionary<string, string>
            {
                ["Input.Email"] = email,
                ["Input.Password"] = password,
                ["Input.RememberMe"] = recordarme ? "true" : "false",
            });

        private async Task CambiarCuentaAsync(string email, Action<UsuarioDominio> cambio)
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
            var cuenta = (await userManager.FindByEmailAsync(email))!;
            cambio(cuenta);
            Assert.True((await userManager.UpdateAsync(cuenta)).Succeeded);
        }

        // CA1
        [Fact]
        public async Task Una_cuenta_activa_con_su_correo_y_contrasena_entra()
        {
            string email = TestApp.EmailUnico("acceso");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();

            Assert.True(await cliente.IntentarIniciarSesionAsync(email));
            Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/mi-cuenta")).StatusCode);
        }

        // CA9
        [Fact]
        public async Task El_correo_con_espacios_y_mayusculas_entra_por_el_formulario()
        {
            string email = TestApp.EmailUnico("espacios");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();

            Assert.True(await cliente.IntentarIniciarSesionAsync($"  {email.ToUpperInvariant()} "));
        }

        // CA4 (la factoría activa el autorregistro para probar el registro; aquí se prueba el valor por defecto).
        [Fact]
        public async Task Con_el_autorregistro_desactivado_el_inicio_de_sesion_no_ofrece_registro()
        {
            using var app = factory.WithWebHostBuilder(b => b.UseSetting("Autenticacion:UserRegistration", "false"));
            using var cliente = app.CrearCliente();

            string html = await cliente.GetStringAsync("/Account/Login");

            Assert.DoesNotContain("Account/Register", html);
        }

        [Fact]
        public async Task Con_el_autorregistro_activado_el_enlace_de_registro_sigue_apareciendo()
        {
            using var cliente = factory.CrearCliente();

            Assert.Contains("Account/Register", await cliente.GetStringAsync("/Account/Login"));
        }

        // CA2, CA3
        [Fact]
        public async Task Contrasena_incorrecta_y_correo_sin_cuenta_dan_el_mismo_mensaje()
        {
            string email = TestApp.EmailUnico("rechazo");
            await factory.CrearCuentaAsync(email);
            using var cliente = ConIdioma(factory.CrearCliente(), "es");
            string esperado = Auth.ResourceManager.GetString("ErrorInvalidLoginAttempt", new CultureInfo("es"))!;

            var contrasena = await IniciarSesionAsync(cliente, email, "incorrecta");
            var sinCuenta = await IniciarSesionAsync(cliente, TestApp.EmailUnico("nadie"), "incorrecta");

            Assert.Equal(HttpStatusCode.OK, contrasena.StatusCode);
            Assert.Equal(HttpStatusCode.OK, sinCuenta.StatusCode);
            Assert.Contains(esperado, await HtmlAsync(contrasena));
            Assert.Contains(esperado, await HtmlAsync(sinCuenta));
        }

        // CA5, CA13
        [Fact]
        public async Task Una_cuenta_inactiva_solo_ve_el_mensaje_de_inactiva_con_la_contrasena_correcta()
        {
            string email = TestApp.EmailUnico("inactiva");
            await factory.CrearCuentaAsync(email);
            await CambiarCuentaAsync(email, c => c.Desactivar());
            using var cliente = ConIdioma(factory.CrearCliente(), "es");
            string inactiva = Texto("LoginCuentaInactiva", "es");

            var correcta = await IniciarSesionAsync(cliente, email, TestApp.PasswordPorDefecto);
            var incorrecta = await IniciarSesionAsync(cliente, email, "incorrecta");

            Assert.Equal(HttpStatusCode.OK, correcta.StatusCode);
            Assert.Contains(inactiva, await HtmlAsync(correcta));
            Assert.Equal(HttpStatusCode.OK, incorrecta.StatusCode);
            Assert.DoesNotContain(inactiva, await HtmlAsync(incorrecta));
            Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync("/api/mi-cuenta")).StatusCode);
        }

        // CA8
        [Fact]
        public async Task El_mensaje_de_cuenta_inactiva_sale_en_el_idioma_elegido()
        {
            string email = TestApp.EmailUnico("inactivaca");
            await factory.CrearCuentaAsync(email);
            await CambiarCuentaAsync(email, c => c.Desactivar());
            using var cliente = ConIdioma(factory.CrearCliente(), "ca");

            string html = await HtmlAsync(await IniciarSesionAsync(cliente, email, TestApp.PasswordPorDefecto));

            Assert.Contains(Texto("LoginCuentaInactiva", "ca"), html);
            Assert.DoesNotContain(Texto("LoginCuentaInactiva", "es"), html);
        }

        // CA6
        [Fact]
        public async Task Una_cuenta_sin_confirmar_con_la_contrasena_correcta_llega_a_la_pagina_de_pendiente()
        {
            string email = TestApp.EmailUnico("sinconfirmar");
            await factory.CrearCuentaAsync(email, emailConfirmado: false);
            using var cliente = factory.CrearCliente();

            var login = await IniciarSesionAsync(cliente, email, TestApp.PasswordPorDefecto);

            Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
            Assert.Contains("Account/CorreoSinConfirmar", login.Headers.Location!.OriginalString);
        }

        // 3.3 / CA7
        [Fact]
        public async Task Las_paginas_con_sesion_no_se_guardan_en_cache_y_las_anonimas_si_pueden()
        {
            string email = TestApp.EmailUnico("nocache");
            await factory.CrearCuentaAsync(email);
            using var anonimo = factory.CrearCliente();
            using var conSesion = await factory.IniciarSesionAsync(email);

            var paginaAnonima = await anonimo.GetAsync("/Account/Login");
            var paginaConSesion = await conSesion.GetAsync("/");
            var api = await conSesion.GetAsync("/api/mi-cuenta");

            Assert.Equal("no-store", paginaConSesion.Headers.CacheControl?.ToString());
            Assert.NotEqual("no-store", paginaAnonima.Headers.CacheControl?.ToString());
            Assert.NotEqual("no-store", api.Headers.CacheControl?.ToString());
        }

        // CA7
        [Fact]
        public async Task Tras_cerrar_la_sesion_las_pantallas_protegidas_piden_iniciar_sesion()
        {
            string email = TestApp.EmailUnico("cierre");
            await factory.CrearCuentaAsync(email);
            using var cliente = await factory.IniciarSesionAsync(email);
            Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/")).StatusCode);

            string html = await cliente.GetStringAsync("/");
            string token = WebUtility.HtmlDecode(Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]*)\"").Groups[1].Value);
            var cierre = await cliente.PostAsync("/Account/Logout", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token,
                ["ReturnUrl"] = "/",
            }));
            Assert.Equal(HttpStatusCode.Redirect, cierre.StatusCode);

            Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync("/api/mi-cuenta")).StatusCode);
            var pantalla = await cliente.GetAsync("/usuarios");
            Assert.Equal(HttpStatusCode.Redirect, pantalla.StatusCode);
            Assert.Contains("Account/Login", pantalla.Headers.Location!.OriginalString);
        }

        // CA10 y 3.1: «recordarme» deja una cookie persistente, pero se revalida: una cuenta desactivada la pierde.
        [Fact]
        public async Task Con_recordarme_la_cookie_es_persistente_y_una_cuenta_desactivada_pierde_la_sesion()
        {
            string email = TestApp.EmailUnico("recordarme");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();

            var login = await IniciarSesionAsync(cliente, email, TestApp.PasswordPorDefecto, recordarme: true);
            Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
            Assert.Contains(login.Headers.GetValues("Set-Cookie"), c => c.StartsWith(".AspNetCore.Identity.Application=", StringComparison.Ordinal)
                && c.Contains("expires=", StringComparison.OrdinalIgnoreCase));
            Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/mi-cuenta")).StatusCode);

            await CambiarCuentaAsync(email, c => c.Desactivar());

            DateTimeOffset ahora = factory.Reloj.GetUtcNow();
            try
            {
                factory.Reloj.SetUtcNow(ahora.AddMinutes(2));

                Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync("/api/mi-cuenta")).StatusCode);
            }
            finally
            {
                factory.Reloj.SetUtcNow(ahora);
            }
        }

        // CA10: con «recordarme» se vuelven a leer los perfiles: a quien se le quita el rol no le sirve la sesión antigua.
        [Fact]
        public async Task Con_recordarme_quien_pierde_un_perfil_no_conserva_el_acceso_que_daba()
        {
            string email = TestApp.EmailUnico("perfil");
            await factory.CrearCuentaAsync(email, roles: nameof(Rol.Administrador));
            using var cliente = factory.CrearCliente();
            await IniciarSesionAsync(cliente, email, TestApp.PasswordPorDefecto, recordarme: true);
            Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/usuarios")).StatusCode);

            using (var scope = factory.Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
                var cuenta = (await userManager.FindByEmailAsync(email))!;
                Assert.True((await userManager.RemoveFromRoleAsync(cuenta, nameof(Rol.Administrador))).Succeeded);
            }

            DateTimeOffset ahora = factory.Reloj.GetUtcNow();
            try
            {
                factory.Reloj.SetUtcNow(ahora.AddMinutes(2));

                var respuesta = await cliente.GetAsync("/api/usuarios");
                Assert.True(respuesta.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden, $"Llegó {(int)respuesta.StatusCode}");
            }
            finally
            {
                factory.Reloj.SetUtcNow(ahora);
            }
        }

        // 3.1: el refresh token de una cuenta desactivada se rechaza.
        [Fact]
        public async Task Una_cuenta_desactivada_no_renueva_su_refresh_token()
        {
            string email = TestApp.EmailUnico("refresco");
            await factory.CrearCuentaAsync(email);
            using var sesion = await factory.IniciarSesionAsync(email);
            var tokens = await sesion.ObtenerTokensAsync(factory);

            await CambiarCuentaAsync(email, c => c.Desactivar());

            using var cliente = factory.CrearCliente();
            var respuesta = await cliente.PostAsync("/connect/token", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["client_id"] = "irregularverbs-wasm",
                ["refresh_token"] = tokens.RefreshToken!,
            }));

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        }
    }
}
