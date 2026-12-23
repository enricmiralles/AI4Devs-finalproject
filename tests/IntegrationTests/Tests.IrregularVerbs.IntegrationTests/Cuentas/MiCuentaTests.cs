using System.Net;
using IrregularVerbs.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Support;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Cuentas
{
    /// <summary>E01-HU05: «Mi cuenta» solo cambia la contraseña. Se usa el formulario real.</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class MiCuentaTests(IrregularVerbsWebFactory factory)
    {
        private const string Nueva = "NuevaClave1";
        private const string Pagina = "/Account/Manage";

        private static Task<HttpResponseMessage> CambiarAsync(HttpClient cliente, string actual, string nueva, string? confirmacion = null) =>
            cliente.EnviarFormularioAsync(Pagina, new Dictionary<string, string>
            {
                ["Input.OldPassword"] = actual,
                ["Input.NewPassword"] = nueva,
                ["Input.ConfirmPassword"] = confirmacion ?? nueva,
            });

        private async Task<T> LeerCuentaAsync<T>(string email, Func<UserManager<UsuarioDominio>, UsuarioDominio, Task<T>> lectura)
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();

            return await lectura(userManager, (await userManager.FindByEmailAsync(email))!);
        }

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

        // CA1
        [Fact]
        public async Task Mi_cuenta_solo_ofrece_cambiar_la_contrasena()
        {
            string email = TestApp.EmailUnico("micuenta.ca1");
            await factory.CrearCuentaAsync(email);
            using var cliente = await factory.IniciarSesionAsync(email);

            var respuesta = await cliente.GetAsync(Pagina);
            string html = await respuesta.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.Contains("Input.OldPassword", html);
            Assert.Contains("Input.NewPassword", html);
            Assert.Contains("Input.ConfirmPassword", html);
            foreach (string opcion in new[] { "Manage/Email", "Manage/TwoFactorAuthentication", "Manage/PersonalData", "Manage/ExternalLogins", "PhoneNumber" })
            {
                Assert.DoesNotContain(opcion, html);
            }
        }

        // R5 y design 2: las opciones retiradas no existen ni abriendo su dirección; vincular cuentas externas, hasta E10-HU03.
        [Theory]
        [InlineData("/Account/Manage/Email")]
        [InlineData("/Account/Manage/TwoFactorAuthentication")]
        [InlineData("/Account/Manage/EnableAuthenticator")]
        [InlineData("/Account/Manage/ResetAuthenticator")]
        [InlineData("/Account/Manage/GenerateRecoveryCodes")]
        [InlineData("/Account/Manage/Disable2fa")]
        [InlineData("/Account/Manage/PersonalData")]
        [InlineData("/Account/Manage/DeletePersonalData")]
        [InlineData("/Account/Manage/ExternalLogins")]
        public async Task Las_opciones_retiradas_de_mi_cuenta_responden_404(string ruta)
        {
            string email = TestApp.EmailUnico("micuenta.r5");
            await factory.CrearCuentaAsync(email);
            using var cliente = await factory.IniciarSesionAsync(email);

            Assert.Equal(HttpStatusCode.NotFound, (await cliente.GetAsync(ruta)).StatusCode);
        }

        [Theory]
        [InlineData("/Account/Manage/DownloadPersonalData")]
        [InlineData("/Account/Manage/LinkExternalLogin")]
        public async Task Los_endpoints_retirados_de_mi_cuenta_no_responden(string ruta)
        {
            string email = TestApp.EmailUnico("micuenta.endpoint");
            await factory.CrearCuentaAsync(email);
            using var cliente = await factory.IniciarSesionAsync(email);

            var respuesta = await cliente.PostAsync(ruta, new FormUrlEncodedContent(new Dictionary<string, string> { ["provider"] = "Google" }));

            Assert.True(respuesta.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.MethodNotAllowed or HttpStatusCode.BadRequest, respuesta.StatusCode.ToString());
        }

        // CA2
        [Fact]
        public async Task Un_cambio_correcto_da_confirmacion_y_se_entra_con_la_nueva_y_no_con_la_anterior()
        {
            string email = TestApp.EmailUnico("micuenta");
            await factory.CrearCuentaAsync(email);
            using var cliente = await factory.IniciarSesionAsync(email);

            var respuesta = await CambiarAsync(cliente, TestApp.PasswordPorDefecto, Nueva);

            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/mi-cuenta")).StatusCode);
            using var otro = factory.CrearCliente();
            Assert.True(await otro.IntentarIniciarSesionAsync(email, Nueva));
            using var anterior = factory.CrearCliente();
            Assert.False(await anterior.IntentarIniciarSesionAsync(email, TestApp.PasswordPorDefecto));
        }

        // CA3
        [Fact]
        public async Task Una_contrasena_actual_incorrecta_da_un_mensaje_y_no_cambia_nada()
        {
            string email = TestApp.EmailUnico("micuenta.mala");
            await factory.CrearCuentaAsync(email);
            using var cliente = await factory.IniciarSesionAsync(email);

            var respuesta = await CambiarAsync(cliente, "Equivocada1", Nueva);

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.Contains("alerta-error", await respuesta.Content.ReadAsStringAsync());
            using var otro = factory.CrearCliente();
            Assert.True(await otro.IntentarIniciarSesionAsync(email, TestApp.PasswordPorDefecto));
        }

        // RN3
        [Theory]
        [InlineData("corta", "corta")]
        [InlineData("NuevaClave1", "OtraClave22")]
        public async Task Una_contrasena_nueva_corta_o_que_no_coincide_da_un_mensaje_y_no_cambia(string nueva, string confirmacion)
        {
            string email = TestApp.EmailUnico("micuenta.corta");
            await factory.CrearCuentaAsync(email);
            using var cliente = await factory.IniciarSesionAsync(email);

            var respuesta = await CambiarAsync(cliente, TestApp.PasswordPorDefecto, nueva, confirmacion);

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.Contains("validation-message", await respuesta.Content.ReadAsStringAsync());
            using var otro = factory.CrearCliente();
            Assert.True(await otro.IntentarIniciarSesionAsync(email, TestApp.PasswordPorDefecto));
        }

        // RN5
        [Fact]
        public async Task Cambiar_la_contrasena_quita_la_marca_de_cambio_obligatorio()
        {
            string email = TestApp.EmailUnico("micuenta.marca");
            await factory.CrearCuentaAsync(email);
            using var cliente = await factory.IniciarSesionAsync(email);
            using (var scope = factory.Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
                var cuenta = (await userManager.FindByEmailAsync(email))!;
                cuenta.ExigirCambioPassword();
                Assert.True((await userManager.UpdateAsync(cuenta)).Succeeded);
            }

            // La marca se puso con UserManager sin renovar el sello: la sesión sigue abierta.
            var respuesta = await CambiarAsync(cliente, TestApp.PasswordPorDefecto, Nueva);

            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
            Assert.False(await LeerCuentaAsync(email, (_, c) => Task.FromResult(c.DebeCambiarPassword)));
            using var otro = factory.CrearCliente();
            Assert.True(await otro.IntentarIniciarSesionAsync(email, Nueva));
        }

        // RN7
        [Fact]
        public async Task El_administrador_cambia_su_contrasena_aqui_como_cualquier_persona()
        {
            string email = TestApp.EmailUnico("micuenta.admin");
            await factory.CrearCuentaAsync(email, roles: nameof(Rol.Administrador));
            using var cliente = await factory.IniciarSesionAsync(email);

            var respuesta = await CambiarAsync(cliente, TestApp.PasswordPorDefecto, Nueva);

            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
            using var otro = factory.CrearCliente();
            Assert.True(await otro.IntentarIniciarSesionAsync(email, Nueva));
        }

        // CA11
        [Fact]
        public async Task Cambiar_la_contrasena_cierra_las_demas_sesiones_y_conserva_la_actual()
        {
            string email = TestApp.EmailUnico("micuenta.sesiones");
            await factory.CrearCuentaAsync(email);
            using var otraSesion = await factory.IniciarSesionAsync(email);
            var tokens = await otraSesion.ObtenerTokensAsync(factory);
            using var actual = await factory.IniciarSesionAsync(email);

            var respuesta = await CambiarAsync(actual, TestApp.PasswordPorDefecto, Nueva);
            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);

            // El refresh token de la otra sesión se rechaza al instante.
            using var renovacion = factory.CrearCliente();
            var renovada = await renovacion.PostAsync("/connect/token", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["client_id"] = "irregularverbs-wasm",
                ["refresh_token"] = tokens.RefreshToken!,
            }));
            Assert.Equal(HttpStatusCode.BadRequest, renovada.StatusCode);

            // Su cookie cae en la siguiente revalidación del sello (1 minuto); la sesión actual sigue abierta.
            await ConRelojAsync(async ahora =>
            {
                factory.Reloj.SetUtcNow(ahora.AddMinutes(2));

                Assert.Equal(HttpStatusCode.Unauthorized, (await otraSesion.GetAsync("/api/mi-cuenta")).StatusCode);
                Assert.Equal(HttpStatusCode.OK, (await actual.GetAsync("/api/mi-cuenta")).StatusCode);
            });
        }
    }
}
