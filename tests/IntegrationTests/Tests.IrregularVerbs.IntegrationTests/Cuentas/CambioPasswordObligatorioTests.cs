using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Support;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Cuentas
{
    /// <summary>E01-HU03: cambio obligatorio de contraseña, por el formulario real. La marca se pone con <c>UserManager</c> sin renovar el sello.</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class CambioPasswordObligatorioTests(IrregularVerbsWebFactory factory)
    {
        private const string Nueva = "NuevaClave1";

        private async Task<string> CuentaConMarcaAsync(string prefijo)
        {
            string email = TestApp.EmailUnico(prefijo);
            await factory.CrearCuentaAsync(email);
            await CambiarCuentaAsync(email, c => c.ExigirCambioPassword());

            return email;
        }

        private async Task CambiarCuentaAsync(string email, Action<UsuarioDominio> cambio)
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
            var cuenta = (await userManager.FindByEmailAsync(email))!;
            cambio(cuenta);
            Assert.True((await userManager.UpdateAsync(cuenta)).Succeeded);
        }

        private async Task<T> LeerCuentaAsync<T>(string email, Func<UserManager<UsuarioDominio>, UsuarioDominio, Task<T>> lectura)
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();

            return await lectura(userManager, (await userManager.FindByEmailAsync(email))!);
        }

        private static Task<HttpResponseMessage> IniciarSesionAsync(HttpClient cliente, string email, string password) =>
            cliente.EnviarFormularioAsync("/Account/Login", new Dictionary<string, string>
            {
                ["Input.Email"] = email,
                ["Input.Password"] = password,
                ["Input.RememberMe"] = "false",
            });

        private static async Task<string> IrALaPaginaDeCambioAsync(HttpClient cliente, string email, string password = TestApp.PasswordPorDefecto)
        {
            var login = await IniciarSesionAsync(cliente, email, password);
            Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
            string pagina = login.Headers.Location!.OriginalString;
            Assert.Contains("Account/CambioPasswordObligatorio", pagina);

            return pagina;
        }

        private static Task<HttpResponseMessage> CambiarAsync(HttpClient cliente, string pagina, string nueva, string? confirmacion = null) =>
            cliente.EnviarFormularioAsync(pagina, new Dictionary<string, string>
            {
                ["Input.NewPassword"] = nueva,
                ["Input.ConfirmPassword"] = confirmacion ?? nueva,
            });

        // CA1
        [Fact]
        public async Task Con_la_marca_se_pide_una_contrasena_nueva_y_no_se_abre_la_sesion()
        {
            string email = await CuentaConMarcaAsync("ca1");
            using var cliente = factory.CrearCliente();

            await IrALaPaginaDeCambioAsync(cliente, email);

            Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync("/api/mi-cuenta")).StatusCode);
        }

        // CA2
        [Fact]
        public async Task Sin_cambiarla_no_se_usa_ninguna_pantalla_y_al_volver_a_entrar_se_vuelve_a_pedir()
        {
            string email = await CuentaConMarcaAsync("ca2");
            using var cliente = factory.CrearCliente();
            await IrALaPaginaDeCambioAsync(cliente, email);

            var pantalla = await cliente.GetAsync("/usuarios");
            Assert.Equal(HttpStatusCode.Redirect, pantalla.StatusCode);
            Assert.Contains("Account/Login", pantalla.Headers.Location!.OriginalString);

            await IrALaPaginaDeCambioAsync(cliente, email);
            Assert.True(await LeerCuentaAsync(email, (_, c) => Task.FromResult(c.DebeCambiarPassword)));
        }

        // CA3
        [Theory]
        [InlineData("corta", "corta")]
        [InlineData("NuevaClave1", "OtraClave22")]
        public async Task Una_contrasena_corta_o_que_no_coincide_da_un_mensaje_y_conserva_la_marca(string nueva, string confirmacion)
        {
            string email = await CuentaConMarcaAsync("ca3");
            using var cliente = factory.CrearCliente();
            string pagina = await IrALaPaginaDeCambioAsync(cliente, email);

            var respuesta = await CambiarAsync(cliente, pagina, nueva, confirmacion);

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.Contains("validation-message", await respuesta.Content.ReadAsStringAsync());
            Assert.True(await LeerCuentaAsync(email, (_, c) => Task.FromResult(c.DebeCambiarPassword)));
            Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync("/api/mi-cuenta")).StatusCode);
        }

        // CA4
        [Fact]
        public async Task Un_cambio_correcto_quita_la_marca_entra_y_no_se_vuelve_a_pedir()
        {
            string email = await CuentaConMarcaAsync("ca4");
            using var cliente = factory.CrearCliente();
            string pagina = await IrALaPaginaDeCambioAsync(cliente, email);

            var cambio = await CambiarAsync(cliente, pagina, Nueva);

            Assert.Equal(HttpStatusCode.Redirect, cambio.StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/mi-cuenta")).StatusCode);
            Assert.False(await LeerCuentaAsync(email, (_, c) => Task.FromResult(c.DebeCambiarPassword)));

            using var otro = factory.CrearCliente();
            Assert.True(await otro.IntentarIniciarSesionAsync(email, Nueva));
        }

        // R3: no se exige que sea distinta de la actual.
        [Fact]
        public async Task Se_admite_repetir_la_contrasena_actual()
        {
            string email = await CuentaConMarcaAsync("repite");
            using var cliente = factory.CrearCliente();
            string pagina = await IrALaPaginaDeCambioAsync(cliente, email);

            var cambio = await CambiarAsync(cliente, pagina, TestApp.PasswordPorDefecto);

            Assert.Equal(HttpStatusCode.Redirect, cambio.StatusCode);
            Assert.False(await LeerCuentaAsync(email, (_, c) => Task.FromResult(c.DebeCambiarPassword)));
        }

        // CA5
        [Fact]
        public async Task Sin_la_marca_entra_directamente()
        {
            string email = TestApp.EmailUnico("ca5");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();

            Assert.True(await cliente.IntentarIniciarSesionAsync(email));
        }

        // Cuenta que deja de poder entrar mientras tiene el enlace de cambio.
        [Fact]
        public async Task Una_cuenta_desactivada_con_el_enlace_abierto_no_cambia_la_contrasena()
        {
            string email = await CuentaConMarcaAsync("inactivacambio");
            using var cliente = factory.CrearCliente();
            string pagina = await IrALaPaginaDeCambioAsync(cliente, email);
            await CambiarCuentaAsync(email, c => c.Desactivar());

            // La página ya no ofrece el formulario y, aunque se envíe, no se cambia nada.
            string html = await cliente.GetStringAsync(pagina);
            Assert.DoesNotContain("Input.NewPassword", html);
            var respuesta = await cliente.PostAsync(pagina, new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["Input.NewPassword"] = Nueva,
                ["Input.ConfirmPassword"] = Nueva,
            }));

            Assert.NotEqual(HttpStatusCode.Redirect, respuesta.StatusCode);
            Assert.True(await LeerCuentaAsync(email, (um, c) => um.CheckPasswordAsync(c, TestApp.PasswordPorDefecto)));
            Assert.False(await LeerCuentaAsync(email, (um, c) => um.CheckPasswordAsync(c, Nueva)));
            Assert.True(await LeerCuentaAsync(email, (_, c) => Task.FromResult(c.DebeCambiarPassword)));
        }

        // CA8
        [Fact]
        public async Task Al_cambiarla_se_cierran_las_demas_sesiones()
        {
            string email = TestApp.EmailUnico("ca8");
            await factory.CrearCuentaAsync(email);
            using var otroDispositivo = await factory.IniciarSesionAsync(email);
            var tokens = await otroDispositivo.ObtenerTokensAsync(factory);
            Assert.Equal(HttpStatusCode.OK, (await otroDispositivo.GetAsync("/api/mi-cuenta")).StatusCode);

            // La marca se pone sin renovar el sello: la sesión abierta sigue valiendo hasta que se cambie la contraseña.
            await CambiarCuentaAsync(email, c => c.ExigirCambioPassword());
            Assert.Equal(HttpStatusCode.OK, (await otroDispositivo.GetAsync("/api/mi-cuenta")).StatusCode);

            using var cliente = factory.CrearCliente();
            string pagina = await IrALaPaginaDeCambioAsync(cliente, email);
            Assert.Equal(HttpStatusCode.Redirect, (await CambiarAsync(cliente, pagina, Nueva)).StatusCode);

            // Los refresh tokens caen al instante; la cookie, en la siguiente revalidación (1 minuto).
            using var renovacion = factory.CrearCliente();
            var renovado = await renovacion.PostAsync("/connect/token", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["client_id"] = "irregularverbs-wasm",
                ["refresh_token"] = tokens.RefreshToken!,
            }));
            Assert.Equal(HttpStatusCode.BadRequest, renovado.StatusCode);

            DateTimeOffset ahora = factory.Reloj.GetUtcNow();
            try
            {
                factory.Reloj.SetUtcNow(ahora.AddMinutes(2));

                Assert.Equal(HttpStatusCode.Unauthorized, (await otroDispositivo.GetAsync("/api/mi-cuenta")).StatusCode);
                Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/mi-cuenta")).StatusCode);
            }
            finally
            {
                factory.Reloj.SetUtcNow(ahora);
            }
        }
    }
}
