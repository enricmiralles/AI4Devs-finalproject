using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Infrastructure.Persistence.LogDBContext;
using IrregularVerbs.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Support;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Usuarios
{
    /// <summary>
    /// E01-HU15 (spec contrasena-de-cuentas-por-administrador): restablecer, fijar o exigir el cambio de la contraseña de una
    /// cuenta por el administrador. Cada test crea sus propias cuentas.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ContrasenaCuentasApiTests(IrregularVerbsWebFactory factory)
    {
        private const string PasswordFijada = "FijadaPorAdmin1";

        private async Task<(HttpClient Cliente, int Id, string Email)> NuevoAdministradorAsync()
        {
            string email = TestApp.EmailUnico("admin-pass");
            int id = await factory.CrearCuentaAsync(email, roles: nameof(Rol.Administrador));

            return (await factory.IniciarSesionAsync(email), id, email);
        }

        private static Task<HttpResponseMessage> AplicarAsync(HttpClient admin, string accion, int id, bool exigirCambio = true) => accion switch
        {
            "restablecer" => admin.PostAsync($"/api/usuarios/{id}/restablecimiento-password", null),
            "fijar" => admin.PostAsJsonAsync($"/api/usuarios/{id}/password", new FijarPasswordUsuarioRequest { Password = PasswordFijada, ExigirCambio = exigirCambio }),
            "exigir" => admin.PostAsync($"/api/usuarios/{id}/cambio-password", null),
            _ => throw new ArgumentOutOfRangeException(nameof(accion)),
        };

        private async Task<T> ConCuentaAsync<T>(int id, Func<UserManager<UsuarioDominio>, UsuarioDominio, Task<T>> accion)
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();

            return await accion(userManager, (await userManager.FindByIdAsync(id.ToString()))!);
        }

        private Task BloquearAsync(int id) => ConCuentaAsync(id, async (um, c) =>
        {
            Assert.True((await um.SetLockoutEndDateAsync(c, factory.Reloj.GetUtcNow().AddMinutes(15))).Succeeded);

            return true;
        });

        /// <summary>Envía el formulario de inicio de sesión y devuelve la dirección a la que redirige.</summary>
        private static async Task<string> IniciarSesionAsync(HttpClient cliente, string email, string password)
        {
            var login = await cliente.EnviarFormularioAsync("/Account/Login", new Dictionary<string, string>
            {
                ["Input.Email"] = email,
                ["Input.Password"] = password,
                ["Input.RememberMe"] = "false",
            });

            Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);

            return login.Headers.Location!.OriginalString;
        }

        private async Task<string> RenovarErrorAsync(string refreshToken)
        {
            using var cliente = factory.CrearCliente();
            var respuesta = await cliente.PostAsync("/connect/token", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["client_id"] = "irregularverbs-wasm",
                ["refresh_token"] = refreshToken,
            }));
            using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());

            return json.RootElement.TryGetProperty("error", out var error) ? error.GetString() ?? string.Empty : string.Empty;
        }

        private async Task<HttpStatusCode> MiCuentaTrasUnMinutoAsync(HttpClient sesion)
        {
            DateTimeOffset ahora = factory.Reloj.GetUtcNow();
            try
            {
                factory.Reloj.SetUtcNow(ahora.AddMinutes(2));

                return (await sesion.GetAsync("/api/mi-cuenta")).StatusCode;
            }
            finally
            {
                factory.Reloj.SetUtcNow(ahora);
            }
        }

        // CA6, R7, RN4
        [Fact]
        public async Task Fijar_con_cambio_obligatorio_no_envia_correo_invalida_la_anterior_y_pide_cambiarla()
        {
            using var admin = (await NuevoAdministradorAsync()).Cliente;
            string email = TestApp.EmailUnico("fijar-cambio");
            int id = await factory.CrearCuentaAsync(email);
            int enviadosAntes = factory.Correo.EnviadosA(email).Count;

            Assert.Equal(HttpStatusCode.OK, (await AplicarAsync(admin, "fijar", id, exigirCambio: true)).StatusCode);

            Assert.Equal(enviadosAntes, factory.Correo.EnviadosA(email).Count);
            using (var anterior = factory.CrearCliente())
            {
                Assert.False(await anterior.IntentarIniciarSesionAsync(email, TestApp.PasswordPorDefecto));
            }

            using var cliente = factory.CrearCliente();
            Assert.Contains("Account/CambioPasswordObligatorio", await IniciarSesionAsync(cliente, email, PasswordFijada));
        }

        // R7: sin cambio obligatorio entra directamente y quita una marca anterior
        [Fact]
        public async Task Fijar_sin_cambio_obligatorio_permite_entrar_directamente_con_la_nueva()
        {
            using var admin = (await NuevoAdministradorAsync()).Cliente;
            string email = TestApp.EmailUnico("fijar-directo");
            int id = await factory.CrearCuentaAsync(email);
            Assert.Equal(HttpStatusCode.OK, (await AplicarAsync(admin, "exigir", id)).StatusCode);

            Assert.Equal(HttpStatusCode.OK, (await AplicarAsync(admin, "fijar", id, exigirCambio: false)).StatusCode);

            Assert.False(await ConCuentaAsync(id, (_, c) => Task.FromResult(c.DebeCambiarPassword)));
            using var cliente = factory.CrearCliente();
            Assert.True(await cliente.IntentarIniciarSesionAsync(email, PasswordFijada));
        }

        // CA7, RN5
        [Theory]
        [InlineData("12345")]
        [InlineData("a")]
        public async Task Fijar_una_contrasena_de_menos_de_6_caracteres_se_rechaza_y_no_cambia_nada(string password)
        {
            using var admin = (await NuevoAdministradorAsync()).Cliente;
            string email = TestApp.EmailUnico("fijar-corta");
            int id = await factory.CrearCuentaAsync(email);

            var respuesta = await admin.PostAsJsonAsync($"/api/usuarios/{id}/password", new FijarPasswordUsuarioRequest { Password = password });

            Assert.Equal("UsuarioPasswordLongitud", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
            using var cliente = factory.CrearCliente();
            Assert.True(await cliente.IntentarIniciarSesionAsync(email, TestApp.PasswordPorDefecto));
        }

        // RN5: solo se exige la longitud
        [Fact]
        public async Task Fijar_una_contrasena_de_6_caracteres_sin_mayusculas_ni_digitos_se_admite()
        {
            using var admin = (await NuevoAdministradorAsync()).Cliente;
            string email = TestApp.EmailUnico("fijar-simple");
            int id = await factory.CrearCuentaAsync(email);

            var respuesta = await admin.PostAsJsonAsync($"/api/usuarios/{id}/password", new FijarPasswordUsuarioRequest { Password = "aaaaaa", ExigirCambio = false });

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            using var cliente = factory.CrearCliente();
            Assert.True(await cliente.IntentarIniciarSesionAsync(email, "aaaaaa"));
        }

        // CA3, R3, R10: el sello cambia (cierra las sesiones y deja sin valor los enlaces de recuperación anteriores)
        [Theory]
        [InlineData("restablecer")]
        [InlineData("fijar")]
        [InlineData("exigir")]
        public async Task Las_tres_acciones_cierran_las_sesiones_de_la_cuenta(string accion)
        {
            using var admin = (await NuevoAdministradorAsync()).Cliente;
            string email = TestApp.EmailUnico($"sesion-{accion}");
            int id = await factory.CrearCuentaAsync(email);
            using var sesion = await factory.IniciarSesionAsync(email);
            TokensOidc tokens = await sesion.ObtenerTokensAsync(factory);
            string selloAntes = await ConCuentaAsync(id, (um, c) => um.GetSecurityStampAsync(c));

            Assert.Equal(HttpStatusCode.OK, (await AplicarAsync(admin, accion, id)).StatusCode);

            Assert.NotEqual(selloAntes, await ConCuentaAsync(id, (um, c) => um.GetSecurityStampAsync(c)));
            Assert.Equal("invalid_grant", await RenovarErrorAsync(tokens.RefreshToken!));
            Assert.Equal(HttpStatusCode.Unauthorized, await MiCuentaTrasUnMinutoAsync(sesion));
        }

        // CA8, RN6; R7 de E01-HU18: otro administrador sí
        [Theory]
        [InlineData("restablecer")]
        [InlineData("fijar")]
        [InlineData("exigir")]
        public async Task Las_tres_acciones_se_rechazan_sobre_la_cuenta_propia_y_funcionan_sobre_otro_administrador(string accion)
        {
            var (admin, idPropio, _) = await NuevoAdministradorAsync();
            using var _ = admin;
            string otro = TestApp.EmailUnico($"otro-admin-{accion}");
            int idOtro = await factory.CrearCuentaAsync(otro, roles: nameof(Rol.Administrador));

            var propia = await AplicarAsync(admin, accion, idPropio);

            Assert.Equal("UsuarioNoPuedeGestionarSuCuenta", (await propia.LeerPeticionInvalidaAsync()).CodigoError);
            Assert.False(await ConCuentaAsync(idPropio, (_, c) => Task.FromResult(c.DebeCambiarPassword)));
            Assert.Equal(HttpStatusCode.OK, (await AplicarAsync(admin, accion, idOtro)).StatusCode);
        }

        // R8, CA9: restablecer y fijar levantan el bloqueo temporal; exigir el cambio no
        [Theory]
        [InlineData("restablecer", false)]
        [InlineData("fijar", false)]
        [InlineData("exigir", true)]
        public async Task Solo_restablecer_y_fijar_levantan_el_bloqueo_temporal(string accion, bool sigueBloqueada)
        {
            using var admin = (await NuevoAdministradorAsync()).Cliente;
            string email = TestApp.EmailUnico($"bloqueo-{accion}");
            int id = await factory.CrearCuentaAsync(email);
            await BloquearAsync(id);
            Assert.True(await ConCuentaAsync(id, (um, c) => um.IsLockedOutAsync(c)));

            Assert.Equal(HttpStatusCode.OK, (await AplicarAsync(admin, accion, id)).StatusCode);

            Assert.Equal(sigueBloqueada, await ConCuentaAsync(id, (um, c) => um.IsLockedOutAsync(c)));
        }

        // CA10, R9
        [Fact]
        public async Task Si_el_correo_de_restablecimiento_no_se_puede_enviar_la_contrasena_no_cambia_y_el_administrador_ve_el_error()
        {
            using var admin = (await NuevoAdministradorAsync()).Cliente;
            string email = TestApp.EmailUnico("restablecer-falla");
            int id = await factory.CrearCuentaAsync(email);
            factory.Correo.FallarEnviosA(email);

            var respuesta = await AplicarAsync(admin, "restablecer", id);

            Assert.Equal("UsuarioPasswordCorreoNoEnviado", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
            Assert.False(await ConCuentaAsync(id, (_, c) => Task.FromResult(c.DebeCambiarPassword)));
            using var cliente = factory.CrearCliente();
            Assert.True(await cliente.IntentarIniciarSesionAsync(email, TestApp.PasswordPorDefecto));
        }

        // RN8, CA11: restablecer confirma el correo de una cuenta pendiente; fijar y exigir no
        [Fact]
        public async Task Restablecer_confirma_el_correo_de_una_cuenta_pendiente_y_entra_con_la_temporal_hasta_el_cambio()
        {
            using var admin = (await NuevoAdministradorAsync()).Cliente;
            string email = TestApp.EmailUnico("pendiente-restablecer");
            int id = await factory.CrearCuentaAsync(email, emailConfirmado: false);

            Assert.Equal(HttpStatusCode.OK, (await AplicarAsync(admin, "restablecer", id)).StatusCode);

            Assert.True(await ConCuentaAsync(id, (um, c) => um.IsEmailConfirmedAsync(c)));
            using var cliente = factory.CrearCliente();
            string destino = await IniciarSesionAsync(cliente, email, factory.Correo.UltimaPasswordEnviada(email));
            Assert.Contains("Account/CambioPasswordObligatorio", destino);
        }

        [Theory]
        [InlineData("fijar")]
        [InlineData("exigir")]
        public async Task Fijar_y_exigir_el_cambio_no_confirman_el_correo_de_una_cuenta_pendiente(string accion)
        {
            using var admin = (await NuevoAdministradorAsync()).Cliente;
            string email = TestApp.EmailUnico($"pendiente-{accion}");
            int id = await factory.CrearCuentaAsync(email, emailConfirmado: false);

            Assert.Equal(HttpStatusCode.OK, (await AplicarAsync(admin, accion, id)).StatusCode);

            Assert.False(await ConCuentaAsync(id, (um, c) => um.IsEmailConfirmedAsync(c)));
            using var cliente = factory.CrearCliente();
            string password = accion == "fijar" ? PasswordFijada : TestApp.PasswordPorDefecto;
            Assert.Contains("Account/CorreoSinConfirmar", await IniciarSesionAsync(cliente, email, password));
        }

        // RN3: una cuenta inactiva sigue inactiva
        [Theory]
        [InlineData("restablecer")]
        [InlineData("fijar")]
        [InlineData("exigir")]
        public async Task Las_tres_acciones_no_reactivan_una_cuenta_inactiva(string accion)
        {
            using var admin = (await NuevoAdministradorAsync()).Cliente;
            string email = TestApp.EmailUnico($"inactiva-{accion}");
            int id = await factory.CrearCuentaAsync(email);
            Assert.Equal(HttpStatusCode.OK, (await admin.PostAsync($"/api/usuarios/{id}/desactivacion", null)).StatusCode);

            Assert.Equal(HttpStatusCode.OK, (await AplicarAsync(admin, accion, id)).StatusCode);

            Assert.False(await ConCuentaAsync(id, (_, c) => Task.FromResult(c.Activa)));
            string password = accion switch
            {
                "fijar" => PasswordFijada,
                "restablecer" => factory.Correo.UltimaPasswordEnviada(email),
                _ => TestApp.PasswordPorDefecto,
            };
            using var cliente = factory.CrearCliente();
            Assert.False(await cliente.IntentarIniciarSesionAsync(email, password));
        }

        // La contraseña fijada no acaba en el log de errores aunque la petición se rechace
        [Fact]
        public async Task Una_peticion_de_fijar_rechazada_no_guarda_la_contrasena_en_el_log_de_errores()
        {
            var (admin, idPropio, _) = await NuevoAdministradorAsync();
            using var _ = admin;
            string secreta = $"Secreta-{Guid.NewGuid():N}";

            // La propia cuenta se rechaza (ValidationException), que el log de errores registra con el contenido de la petición.
            var respuesta = await admin.PostAsJsonAsync($"/api/usuarios/{idPropio}/password", new FijarPasswordUsuarioRequest { Password = secreta });
            Assert.Equal("UsuarioNoPuedeGestionarSuCuenta", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);

            using var scope = factory.Services.CreateScope();
            var logs = scope.ServiceProvider.GetRequiredService<LogDbContext>();
            Assert.True(await logs.LogAcciones.AnyAsync(l => l.Accion == "FijarPasswordUsuarioCommand"), "El rechazo no se ha registrado");
            Assert.False(await logs.LogAcciones.AnyAsync(l => l.RequestBody.Contains(secreta) || l.ActionObject.Contains(secreta) || l.Error.Contains(secreta)));
        }

        // RN5 de E01-HU18 y autorización
        [Fact]
        public async Task Sin_el_rol_administrador_fijar_la_contrasena_da_403_y_sin_sesion_401()
        {
            string email = TestApp.EmailUnico("sin-rol-fijar");
            int id = await factory.CrearCuentaAsync(email);
            using var sinRol = await factory.IniciarSesionAsync(email);
            using var anonimo = factory.CrearCliente();

            Assert.Equal(HttpStatusCode.Forbidden, (await AplicarAsync(sinRol, "fijar", id)).StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, (await AplicarAsync(anonimo, "fijar", id)).StatusCode);
        }
    }
}
