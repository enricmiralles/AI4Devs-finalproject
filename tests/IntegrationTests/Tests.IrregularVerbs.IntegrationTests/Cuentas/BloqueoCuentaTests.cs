using System.Net;
using System.Text;
using IrregularVerbs.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Support;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Cuentas
{
    /// <summary>
    /// E1.40 y E01-HU02: los intentos fallidos seguidos bloquean temporalmente la cuenta (Autenticacion:Bloqueo, 5 intentos y
    /// 15 minutos por defecto) y el bloqueo se levanta con el paso del tiempo, el desbloqueo del Administrador o una contraseña
    /// nueva. El mensaje de bloqueo solo se ve con la contraseña correcta (E01-HU01 RN6).
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class BloqueoCuentaTests(IrregularVerbsWebFactory factory)
    {
        private const int IntentosMaximos = 5;

        [Fact]
        public async Task Al_superar_los_intentos_fallidos_lleva_a_cuenta_bloqueada_y_ni_la_contrasena_correcta_entra()
        {
            string email = TestApp.EmailUnico("bloqueo");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();

            for (int intento = 1; intento < IntentosMaximos; intento++)
            {
                var fallido = await IniciarSesionAsync(cliente, email, "incorrecta");
                Assert.Equal(HttpStatusCode.OK, fallido.StatusCode);
            }

            // RN6 de E01-HU01: con la contraseña incorrecta siempre el acceso no válido, también en el intento que activa el
            // bloqueo; el bloqueo solo se muestra con la contraseña correcta.
            var ultimo = await IniciarSesionAsync(cliente, email, "incorrecta");
            Assert.Equal(HttpStatusCode.OK, ultimo.StatusCode);

            var correcta = await IniciarSesionAsync(cliente, email, TestApp.PasswordPorDefecto);
            Assert.Contains("Account/Lockout", correcta.Headers.Location?.OriginalString);
        }

        [Fact]
        public async Task Un_inicio_de_sesion_correcto_reinicia_el_recuento_de_intentos()
        {
            string email = TestApp.EmailUnico("recuento");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();

            for (int intento = 1; intento < IntentosMaximos; intento++)
            {
                await IniciarSesionAsync(cliente, email, "incorrecta");
            }

            Assert.True(await cliente.IntentarIniciarSesionAsync(email));

            using var otroCliente = factory.CrearCliente();
            var fallido = await IniciarSesionAsync(otroCliente, email, "incorrecta");
            Assert.Equal(HttpStatusCode.OK, fallido.StatusCode);
        }

        private async Task<T> ConCuentaAsync<T>(string email, Func<UserManager<UsuarioDominio>, UsuarioDominio, Task<T>> accion)
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();

            return await accion(userManager, (await userManager.FindByEmailAsync(email))!);
        }

        private async Task BloquearPorIntentosAsync(HttpClient cliente, string email)
        {
            for (int intento = 0; intento < IntentosMaximos; intento++)
            {
                await IniciarSesionAsync(cliente, email, "incorrecta");
            }

            Assert.True(await ConCuentaAsync(email, (um, c) => um.IsLockedOutAsync(c)));
        }

        // CA2b y RN4: la contraseña incorrecta durante el bloqueo da el acceso no válido y no prorroga el bloqueo.
        [Fact]
        public async Task Con_la_cuenta_bloqueada_una_contrasena_incorrecta_da_acceso_no_valido_y_no_prorroga_el_bloqueo()
        {
            string email = TestApp.EmailUnico("bloqueoincorrecta");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();
            await BloquearPorIntentosAsync(cliente, email);
            var finAntes = await ConCuentaAsync(email, (um, c) => um.GetLockoutEndDateAsync(c));

            var respuesta = await IniciarSesionAsync(cliente, email, "incorrecta");

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.Equal(finAntes, await ConCuentaAsync(email, (um, c) => um.GetLockoutEndDateAsync(c)));
        }

        // CA3: pasado el tiempo del bloqueo vuelve a entrar sin que nadie intervenga (Identity compara con la hora del sistema).
        [Fact]
        public async Task Pasado_el_tiempo_del_bloqueo_la_persona_vuelve_a_entrar()
        {
            string email = TestApp.EmailUnico("bloqueofin");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();
            await BloquearPorIntentosAsync(cliente, email);
            Assert.Contains("Account/Lockout", (await IniciarSesionAsync(cliente, email, TestApp.PasswordPorDefecto)).Headers.Location?.OriginalString);

            await ConCuentaAsync(email, async (um, c) => (await um.SetLockoutEndDateAsync(c, DateTimeOffset.UtcNow.AddMinutes(-1))).Succeeded);

            Assert.True(await cliente.IntentarIniciarSesionAsync(email));
        }

        // R2: el límite de intentos y la duración son ajustes de la instalación.
        [Fact]
        public async Task El_limite_de_intentos_y_la_duracion_son_los_de_la_configuracion()
        {
            using var app = factory.WithWebHostBuilder(b =>
            {
                b.UseSetting("Autenticacion:Bloqueo:IntentosMaximos", "2");
                b.UseSetting("Autenticacion:Bloqueo:MinutosBloqueo", "3");
            });
            string email = TestApp.EmailUnico("bloqueoconfig");
            await factory.CrearCuentaAsync(email);
            using var cliente = app.CrearCliente();

            await IniciarSesionAsync(cliente, email, "incorrecta");
            Assert.False(await ConCuentaAsync(email, (um, c) => um.IsLockedOutAsync(c)));
            await IniciarSesionAsync(cliente, email, "incorrecta");

            Assert.True(await ConCuentaAsync(email, (um, c) => um.IsLockedOutAsync(c)));
            var fin = (await ConCuentaAsync(email, (um, c) => um.GetLockoutEndDateAsync(c)))!.Value;
            Assert.InRange(fin - DateTimeOffset.UtcNow, TimeSpan.FromMinutes(2), TimeSpan.FromMinutes(3.1));
        }

        // CA7: fijar una contraseña nueva con el enlace de recuperación levanta el bloqueo.
        [Fact]
        public async Task Recuperar_la_contrasena_levanta_el_bloqueo_y_la_persona_entra_con_la_nueva()
        {
            string email = TestApp.EmailUnico("bloqueorecupera");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();
            await BloquearPorIntentosAsync(cliente, email);

            string codigo = await ConCuentaAsync(email, async (um, c) =>
                WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(await um.GeneratePasswordResetTokenAsync(c))));
            var envio = await cliente.EnviarFormularioAsync($"/Account/ResetPassword?code={codigo}", new Dictionary<string, string>
            {
                ["Input.Email"] = email,
                ["Input.Password"] = "ClaveNueva123",
                ["Input.ConfirmPassword"] = "ClaveNueva123",
            });
            Assert.Contains("ResetPasswordConfirmation", envio.Headers.Location?.OriginalString);

            Assert.False(await ConCuentaAsync(email, (um, c) => um.IsLockedOutAsync(c)));
            Assert.True(await cliente.IntentarIniciarSesionAsync(email, "ClaveNueva123"));
        }

        // CA7: una contraseña que no cumple las reglas no levanta el bloqueo.
        [Fact]
        public async Task Una_contrasena_nueva_invalida_no_levanta_el_bloqueo()
        {
            string email = TestApp.EmailUnico("bloqueoinvalida");
            await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();
            await BloquearPorIntentosAsync(cliente, email);

            string codigo = await ConCuentaAsync(email, async (um, c) =>
                WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(await um.GeneratePasswordResetTokenAsync(c))));
            await cliente.EnviarFormularioAsync($"/Account/ResetPassword?code={codigo}", new Dictionary<string, string>
            {
                ["Input.Email"] = email,
                ["Input.Password"] = "corta",
                ["Input.ConfirmPassword"] = "corta",
            });

            Assert.True(await ConCuentaAsync(email, (um, c) => um.IsLockedOutAsync(c)));
        }

        // CA8: el Administrador restablece la contraseña de una cuenta bloqueada.
        [Fact]
        public async Task Restablecer_la_contrasena_desde_la_administracion_levanta_el_bloqueo()
        {
            string emailAdmin = TestApp.EmailUnico("adminbloqueo");
            await factory.CrearCuentaAsync(emailAdmin, roles: nameof(Rol.Administrador));
            using var admin = await factory.IniciarSesionAsync(emailAdmin);
            string email = TestApp.EmailUnico("bloqueorestablece");
            int id = await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();
            await BloquearPorIntentosAsync(cliente, email);

            await (await admin.PostAsync($"/api/usuarios/{id}/restablecimiento-password", null)).LeerSinDatosAsync();

            Assert.False(await ConCuentaAsync(email, (um, c) => um.IsLockedOutAsync(c)));
            Assert.Equal(0, await ConCuentaAsync(email, (um, c) => um.GetAccessFailedCountAsync(c)));
            var login = await IniciarSesionAsync(cliente, email, factory.Correo.UltimaPasswordEnviada(email));
            Assert.DoesNotContain("Account/Lockout", login.Headers.Location?.OriginalString);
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
