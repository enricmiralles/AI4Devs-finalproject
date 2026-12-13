using DireccionPublica = global::IrregularVerbs.Application.Interfaces.IDireccionPublica;
using System.Net;
using System.Net.Http.Json;
using IrregularVerbs.Application.AdministracionUsuarios;
using IrregularVerbs.Application.AdministracionUsuarios.Commands;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Tests.IrregularVerbs.IntegrationTests.Support;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Usuarios
{
    /// <summary>
    /// E1.50 / E1.51: pantalla de administración de usuarios (<c>/api/usuarios</c>) y cambio de contraseña obligatorio.
    /// Cada test usa su propio administrador para no tocar el administrador inicial.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class UsuariosApiTests(IrregularVerbsWebFactory factory)
    {
        private async Task<HttpClient> NuevoAdministradorAsync()
        {
            string email = TestApp.EmailUnico("admin");
            await factory.CrearCuentaAsync(email, roles: nameof(Rol.Administrador));

            return await factory.IniciarSesionAsync(email);
        }

        private static Task<HttpResponseMessage> CrearAsync(HttpClient admin, string email, string? password = TestApp.PasswordPorDefecto, bool exigirCambio = false)
        {
            return admin.PostAsJsonAsync("/api/usuarios", new CrearUsuarioRequest
            {
                Email = email,
                Nombre = "Ana",
                Apellidos = "Pérez",
                Password = password,
                ExigirCambioPassword = exigirCambio,
            });
        }

        private static async Task<UsuarioAdministracionDTO> BuscarAsync(HttpClient admin, string email)
        {
            var datos = await (await admin.GetAsync("/api/usuarios")).LeerAsync<AdministracionUsuariosDTO>();

            return Assert.Single(datos.Usuarios, u => u.Email == email);
        }

        [Fact]
        public async Task Solo_el_administrador_puede_usar_la_administracion_de_usuarios()
        {
            string email = TestApp.EmailUnico("noadmin");
            await factory.CrearCuentaAsync(email);
            using var cliente = await factory.IniciarSesionAsync(email);

            Assert.Equal(HttpStatusCode.Forbidden, (await cliente.GetAsync("/api/usuarios")).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await CrearAsync(cliente, TestApp.EmailUnico("x"))).StatusCode);
        }

        [Fact]
        public async Task El_listado_incluye_las_cuentas_en_cualquier_estado()
        {
            string sinConfirmar = TestApp.EmailUnico("listadosinconfirmar");
            await factory.CrearCuentaAsync(sinConfirmar, emailConfirmado: false);
            using var admin = await NuevoAdministradorAsync();

            var datos = await (await admin.GetAsync("/api/usuarios")).LeerAsync<AdministracionUsuariosDTO>();

            Assert.True(datos.UsuariosLocales);
            var cuenta = Assert.Single(datos.Usuarios, u => u.Email == sinConfirmar);
            Assert.False(cuenta.EmailConfirmado);
            Assert.True(cuenta.TienePassword);
            Assert.Contains(datos.Usuarios, u => u.EsCuentaPropia && u.Roles.Contains(nameof(Rol.Administrador)));
        }

        [Fact]
        public async Task El_alta_crea_la_cuenta_sin_confirmar_con_su_contrasena_y_la_persona_entra_tras_confirmar()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("alta");

            var alta = await (await CrearAsync(admin, email)).LeerAsync<CrearUsuarioResultadoDTO>();

            var cuenta = await BuscarAsync(admin, email);
            Assert.Equal(alta.IdUsuario, cuenta.IdUsuario);
            Assert.Equal("Ana Pérez", cuenta.NombreCompleto);
            Assert.False(cuenta.EmailConfirmado);
            Assert.True(cuenta.TienePassword);

            using var cliente = factory.CrearCliente();
            Assert.False(await cliente.IntentarIniciarSesionAsync(email));
            await ConfirmarEmailAsync(email);
            Assert.True(await cliente.IntentarIniciarSesionAsync(email));
        }

        [Fact]
        public async Task El_alta_rechaza_email_invalido_o_repetido_y_contrasena_ausente_o_corta()
        {
            using var admin = await NuevoAdministradorAsync();
            string existente = TestApp.EmailUnico("existente");
            await factory.CrearCuentaAsync(existente);

            Assert.Equal("UsuarioEmailInvalido", (await (await CrearAsync(admin, "no-es-un-email")).LeerPeticionInvalidaAsync()).CodigoError);
            Assert.Equal("UsuarioEmailEnUso", (await (await CrearAsync(admin, existente.ToUpperInvariant())).LeerPeticionInvalidaAsync()).CodigoError);
            Assert.Equal("UsuarioPasswordObligatoria", (await (await CrearAsync(admin, TestApp.EmailUnico("sinpwd"), null)).LeerPeticionInvalidaAsync()).CodigoError);
            Assert.Equal("UsuarioPasswordLongitud", (await (await CrearAsync(admin, TestApp.EmailUnico("corta"), "abc")).LeerPeticionInvalidaAsync()).CodigoError);
        }

        [Fact]
        public async Task Bloquear_impide_entrar_incluso_con_la_contrasena_correcta_y_desbloquear_lo_permite_de_nuevo()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("bloqueo");
            int id = await factory.CrearCuentaAsync(email);

            await (await admin.PostAsync($"/api/usuarios/{id}/bloqueo", null)).LeerSinDatosAsync();

            var cuenta = await BuscarAsync(admin, email);
            Assert.True(cuenta.Bloqueado);
            Assert.Null(cuenta.BloqueadoHasta);
            using (var cliente = factory.CrearCliente())
            {
                Assert.False(await cliente.IntentarIniciarSesionAsync(email));
            }

            await (await admin.DeleteAsync($"/api/usuarios/{id}/bloqueo")).LeerSinDatosAsync();

            Assert.False((await BuscarAsync(admin, email)).Bloqueado);
            using (var cliente = factory.CrearCliente())
            {
                Assert.True(await cliente.IntentarIniciarSesionAsync(email));
            }
        }

        [Fact]
        public async Task El_administrador_no_puede_bloquearse_a_si_mismo()
        {
            using var admin = await NuevoAdministradorAsync();
            var propia = (await (await admin.GetAsync("/api/usuarios")).LeerAsync<AdministracionUsuariosDTO>()).Usuarios.Single(u => u.EsCuentaPropia);

            var respuesta = await admin.PostAsync($"/api/usuarios/{propia.IdUsuario}/bloqueo", null);

            Assert.Equal("UsuarioNoPuedeBloquearseASiMismo", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
        }

        [Fact]
        public async Task Desbloquear_tambien_levanta_el_bloqueo_por_intentos_fallidos()
        {
            // Identity fija el fin del bloqueo con la hora real y la pantalla lo compara con el reloj de la app: el reloj
            // compartido, que otros tests dejan en otra fecha, tiene que volver a la hora real.
            factory.Reloj.SetUtcNow(DateTimeOffset.UtcNow);

            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("intentos");
            int id = await factory.CrearCuentaAsync(email);
            using var cliente = factory.CrearCliente();
            for (int i = 0; i < 5; i++)
            {
                await cliente.IntentarIniciarSesionAsync(email, "incorrecta");
            }

            var bloqueada = await BuscarAsync(admin, email);
            Assert.True(bloqueada.Bloqueado);
            Assert.NotNull(bloqueada.BloqueadoHasta);

            await admin.DeleteAsync($"/api/usuarios/{id}/bloqueo");

            Assert.True(await cliente.IntentarIniciarSesionAsync(email));
        }

        [Fact]
        public async Task Exigir_el_cambio_lleva_a_cambiar_la_contrasena_antes_de_entrar_y_despues_entra_con_la_nueva()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("cambio");
            int id = await factory.CrearCuentaAsync(email);

            await (await admin.PostAsync($"/api/usuarios/{id}/cambio-password", null)).LeerSinDatosAsync();
            Assert.True((await BuscarAsync(admin, email)).DebeCambiarPassword);

            using var cliente = factory.CrearCliente();
            var login = await IniciarSesionAsync(cliente, email, TestApp.PasswordPorDefecto);
            Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
            string pagina = login.Headers.Location!.OriginalString;
            Assert.Contains("Account/CambioPasswordObligatorio", pagina);

            // Todavía no hay sesión: la contraseña antigua no basta.
            Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync("/api/mi-cuenta")).StatusCode);

            const string nueva = "NuevaClave1";
            var cambio = await cliente.EnviarFormularioAsync(pagina, new Dictionary<string, string>
            {
                ["Input.NewPassword"] = nueva,
                ["Input.ConfirmPassword"] = nueva,
            });

            Assert.Equal(HttpStatusCode.Redirect, cambio.StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/mi-cuenta")).StatusCode);
            Assert.False((await BuscarAsync(admin, email)).DebeCambiarPassword);

            using var otro = factory.CrearCliente();
            Assert.False(await otro.IntentarIniciarSesionAsync(email, TestApp.PasswordPorDefecto));
            Assert.True(await otro.IntentarIniciarSesionAsync(email, nueva));
        }

        [Fact]
        public async Task El_alta_puede_exigir_el_cambio_de_la_contrasena_inicial()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("altacambio");
            await (await CrearAsync(admin, email, exigirCambio: true)).LeerAsync<CrearUsuarioResultadoDTO>();
            await ConfirmarEmailAsync(email);

            using var cliente = factory.CrearCliente();
            var login = await IniciarSesionAsync(cliente, email, TestApp.PasswordPorDefecto);

            Assert.Contains("Account/CambioPasswordObligatorio", login.Headers.Location?.OriginalString);
        }

        [Fact]
        public async Task Con_la_contrasena_incorrecta_no_se_llega_a_la_pagina_de_cambio()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("cambioerror");
            int id = await factory.CrearCuentaAsync(email);
            await admin.PostAsync($"/api/usuarios/{id}/cambio-password", null);
            using var cliente = factory.CrearCliente();

            var login = await IniciarSesionAsync(cliente, email, "incorrecta");

            Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        }

        [Fact]
        public async Task Sin_usuarios_locales_el_alta_es_sin_contrasena_y_no_se_puede_exigir_el_cambio()
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
            var sinLocales = Options.Create(new AutenticacionSettings { LocalUsers = false });
            var crear = new CrearUsuarioCommandHandler(
                userManager, sinLocales, scope.ServiceProvider.GetRequiredService<GeneradorPassword>(), factory.Correo, factory.Reloj,
                factory.Correo, scope.ServiceProvider.GetRequiredService<DireccionPublica>(),
                scope.ServiceProvider.GetRequiredService<Microsoft.Extensions.Logging.ILogger<CrearUsuarioCommandHandler>>());
            string email = TestApp.EmailUnico("solosexterno");

            var conPassword = await Assert.ThrowsAsync<ValidationException>(() => crear.Handle(
                new CrearUsuarioCommand(new CrearUsuarioRequest { Email = email, Nombre = "Ana", Apellidos = "Gil", Password = TestApp.PasswordPorDefecto }), CancellationToken.None));
            Assert.Equal("UsuarioPasswordNoAdmitida", conPassword.Codigo);

            var alta = await crear.Handle(new CrearUsuarioCommand(new CrearUsuarioRequest { Email = email, Nombre = "Ana", Apellidos = "Gil" }), CancellationToken.None);
            var cuenta = (await userManager.FindByIdAsync(alta.IdUsuario.ToString()))!;
            Assert.False(await userManager.HasPasswordAsync(cuenta));

            var exigir = await Assert.ThrowsAsync<ValidationException>(() => new ExigirCambioPasswordCommandHandler(userManager, sinLocales)
                .Handle(new ExigirCambioPasswordCommand(alta.IdUsuario), CancellationToken.None));
            Assert.Equal("UsuarioSinPasswordLocal", exigir.Codigo);
        }

        private async Task ConfirmarEmailAsync(string email)
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
            var cuenta = (await userManager.FindByEmailAsync(email))!;

            Assert.True((await userManager.ConfirmEmailAsync(cuenta, await userManager.GenerateEmailConfirmationTokenAsync(cuenta))).Succeeded);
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
