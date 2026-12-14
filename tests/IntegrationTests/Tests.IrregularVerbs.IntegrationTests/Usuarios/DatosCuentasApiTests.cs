using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Support;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Usuarios
{
    /// <summary>
    /// E01-HU14: el Administrador corrige el nombre, los apellidos y el correo de una cuenta (<c>PUT /api/usuarios/{id}</c>) y
    /// reenvía la confirmación del correo (<c>POST /api/usuarios/{id}/confirmacion-correo</c>). La factoría exige confirmar el
    /// correo; las pruebas sin esa exigencia usan <c>WithWebHostBuilder</c>.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class DatosCuentasApiTests(IrregularVerbsWebFactory factory)
    {
        private async Task<(int Id, HttpClient Cliente, string Email)> NuevoAdministradorAsync()
        {
            string email = TestApp.EmailUnico("admin-datos");
            int id = await factory.CrearCuentaAsync(email, roles: nameof(Rol.Administrador));

            return (id, await factory.IniciarSesionAsync(email), email);
        }

        private static EditarUsuarioRequest Datos(string email, string nombre = "Ana", string? apellidos = "Puig")
            => new() { Email = email, Nombre = nombre, Apellidos = apellidos };

        private static async Task<UsuarioAdministracionDTO?> BuscarAsync(HttpClient admin, string email)
        {
            var datos = await (await admin.GetAsync("/api/usuarios")).LeerAsync<AdministracionUsuariosDTO>();

            return datos.Usuarios.SingleOrDefault(u => u.Email == email);
        }

        private async Task<T> ConCuentaAsync<T>(int id, Func<UserManager<UsuarioDominio>, UsuarioDominio, Task<T>> accion)
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();

            return await accion(userManager, (await userManager.FindByIdAsync(id.ToString()))!);
        }

        private async Task<(HttpStatusCode Estado, string? Error)> RenovarAsync(string refreshToken)
        {
            using var cliente = factory.CrearCliente();
            var respuesta = await cliente.PostAsync("/connect/token", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["client_id"] = "irregularverbs-wasm",
                ["refresh_token"] = refreshToken,
            }));

            using var json = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());

            return (respuesta.StatusCode, json.RootElement.TryGetProperty("error", out var error) ? error.GetString() : null);
        }

        private static async Task<HttpResponseMessage> IniciarSesionFormularioAsync(HttpClient cliente, string email)
            => await cliente.EnviarFormularioAsync("/Account/Login", new Dictionary<string, string>
            {
                ["Input.Email"] = email,
                ["Input.Password"] = TestApp.PasswordPorDefecto,
                ["Input.RememberMe"] = "false",
            });

        // CA4
        [Fact]
        public async Task Corregir_el_nombre_y_los_apellidos_se_ve_en_el_listado()
        {
            var (_, admin, _) = await NuevoAdministradorAsync();
            using var _admin = admin;
            string email = TestApp.EmailUnico("corregir");
            int id = await factory.CrearCuentaAsync(email, nombre: "Aan");

            await (await admin.PutAsJsonAsync($"/api/usuarios/{id}", Datos(email, "Ana", "Puig"))).LeerSinDatosAsync();

            var cuenta = await BuscarAsync(admin, email);
            Assert.Equal(("Ana", "Puig"), (cuenta!.Nombre, cuenta.Apellidos));
        }

        // CA16
        [Theory]
        [InlineData("", "Puig", "UsuarioDatosObligatorios")]
        [InlineData("Ana", "", "UsuarioDatosObligatorios")]
        [InlineData("Ana", null, "UsuarioDatosObligatorios")]
        [InlineData("tooLong", "Puig", "UsuarioDatosLongitud")]
        public async Task Nombre_o_apellidos_no_validos_no_guardan_nada(string nombre, string? apellidos, string clave)
        {
            var (_, admin, _) = await NuevoAdministradorAsync();
            using var _admin = admin;
            string email = TestApp.EmailUnico("invalidos");
            int id = await factory.CrearCuentaAsync(email, nombre: "Original");
            if (nombre == "tooLong")
            {
                nombre = new string('a', 201);
            }

            var respuesta = await admin.PutAsJsonAsync($"/api/usuarios/{id}", Datos(email, nombre, apellidos));

            Assert.Equal(clave, (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
            Assert.Equal("Original", (await BuscarAsync(admin, email))!.Nombre);
        }

        // CA11, RN6: el administrador corrige su nombre y apellidos y se da el perfil de profesor, pero no cambia su correo ni se reenvía la confirmación.
        [Fact]
        public async Task El_administrador_edita_su_nombre_y_perfiles_pero_no_su_correo_ni_se_reenvia_la_confirmacion()
        {
            var (id, admin, email) = await NuevoAdministradorAsync();
            using var _admin = admin;

            var cambioCorreo = await admin.PutAsJsonAsync($"/api/usuarios/{id}", Datos(TestApp.EmailUnico("otro")));
            Assert.Equal("UsuarioNoPuedeGestionarSuCuenta", (await cambioCorreo.LeerPeticionInvalidaAsync()).CodigoError);

            var edicion = await admin.PutAsJsonAsync($"/api/usuarios/{id}", new EditarUsuarioRequest
            {
                Email = email,
                Nombre = "Anna",
                Apellidos = "Puig",
                Roles = [nameof(Rol.Administrador), nameof(Rol.Profesor)],
            });
            Assert.Equal(HttpStatusCode.OK, edicion.StatusCode);

            var propia = (await (await admin.GetAsync("/api/usuarios")).LeerAsync<AdministracionUsuariosDTO>()).Usuarios.Single(u => u.EsCuentaPropia);
            Assert.Equal(("Anna", "Puig"), (propia.Nombre, propia.Apellidos));
            Assert.Equal([nameof(Rol.Administrador), nameof(Rol.Profesor)], propia.Roles.OrderBy(r => r).ToList());

            var reenvio = await admin.PostAsync($"/api/usuarios/{id}/confirmacion-correo", null);
            Assert.Equal("UsuarioNoPuedeGestionarSuCuenta", (await reenvio.LeerPeticionInvalidaAsync()).CodigoError);
        }

        // E01-HU14 R13, CA18: datos y perfiles se guardan juntos; si uno falla, no se guarda ninguno.
        [Fact]
        public async Task Datos_y_perfiles_se_guardan_juntos_y_un_perfil_rechazado_no_guarda_tampoco_los_datos()
        {
            var (_, admin, _) = await NuevoAdministradorAsync();
            using var _admin = admin;
            string email = TestApp.EmailUnico("juntos");
            int id = await factory.CrearCuentaAsync(email);

            var rechazada = await admin.PutAsJsonAsync($"/api/usuarios/{id}", new EditarUsuarioRequest { Email = email, Nombre = "Nuevo", Apellidos = "Apellido", Roles = [nameof(Rol.Profesor), "Director"] });
            Assert.Equal("RolDesconocido", (await rechazada.LeerPeticionInvalidaAsync()).CodigoError);
            Assert.NotEqual("Nuevo", (await BuscarAsync(admin, email))!.Nombre);

            var guardada = await admin.PutAsJsonAsync($"/api/usuarios/{id}", new EditarUsuarioRequest { Email = email, Nombre = "Nuevo", Apellidos = "Apellido", Roles = [nameof(Rol.Profesor)] });
            Assert.Equal(HttpStatusCode.OK, guardada.StatusCode);

            var cuenta = (await BuscarAsync(admin, email))!;
            Assert.Equal(("Nuevo", "Apellido"), (cuenta.Nombre, cuenta.Apellidos));
            Assert.Equal([nameof(Rol.Profesor)], cuenta.Roles);
        }

        // CA11: otro administrador sí.
        [Fact]
        public async Task Otro_administrador_si_se_puede_editar()
        {
            var (_, admin, _) = await NuevoAdministradorAsync();
            using var _admin = admin;
            string email = TestApp.EmailUnico("otro-admin");
            int id = await factory.CrearCuentaAsync(email, roles: nameof(Rol.Administrador));

            await (await admin.PutAsJsonAsync($"/api/usuarios/{id}", Datos(email, "Otra", "Gil"))).LeerSinDatosAsync();

            Assert.Equal("Otra", (await BuscarAsync(admin, email))!.Nombre);
        }

        [Fact]
        public async Task El_listado_informa_de_si_se_exige_confirmar_el_correo()
        {
            var (_, admin, _) = await NuevoAdministradorAsync();
            using var _admin = admin;

            var datos = await (await admin.GetAsync("/api/usuarios")).LeerAsync<AdministracionUsuariosDTO>();

            Assert.True(datos.ExigeConfirmarEmail);
        }

        // CA6
        [Fact]
        public async Task Cambiar_el_correo_sin_confirmacion_se_aplica_enseguida_y_la_persona_entra_con_el_nuevo()
        {
            using var app = factory.WithWebHostBuilder(b => b.UseSetting("Autenticacion:ConfirmarEmail:RequiereConfirmarEmail", "false"));
            string adminEmail = TestApp.EmailUnico("admin-cambio");
            await factory.CrearCuentaAsync(adminEmail, roles: nameof(Rol.Administrador));
            using var admin = app.CrearCliente();
            Assert.True(await admin.IntentarIniciarSesionAsync(adminEmail));
            string anterior = TestApp.EmailUnico("anterior");
            string nuevo = TestApp.EmailUnico("nuevo").ToUpperInvariant().Replace("@EJEMPLO.ES", "@ejemplo.es");
            int id = await factory.CrearCuentaAsync(anterior, nombre: "Ana");

            await (await admin.PutAsJsonAsync($"/api/usuarios/{id}", Datos($" {nuevo} "))).LeerSinDatosAsync();

            nuevo = nuevo.ToLowerInvariant();
            Assert.NotNull(await BuscarAsync(admin, nuevo));
            Assert.Empty(factory.Correo.EnviadosA(nuevo));
            Assert.Empty(factory.Correo.EnviadosA(anterior));
            using var conNuevo = app.CrearCliente();
            Assert.True(await conNuevo.IntentarIniciarSesionAsync(nuevo));
            using var conAnterior = app.CrearCliente();
            Assert.False(await conAnterior.IntentarIniciarSesionAsync(anterior));
        }

        // CA7
        [Fact]
        public async Task Cambiar_el_correo_con_confirmacion_deja_la_cuenta_pendiente_y_envia_la_confirmacion_al_correo_nuevo()
        {
            var (_, admin, _) = await NuevoAdministradorAsync();
            using var _admin = admin;
            string anterior = TestApp.EmailUnico("conf-anterior");
            string nuevo = TestApp.EmailUnico("conf-nuevo");
            int id = await factory.CrearCuentaAsync(anterior, nombre: "Ana");

            await (await admin.PutAsJsonAsync($"/api/usuarios/{id}", Datos(nuevo))).LeerSinDatosAsync();

            var cuenta = await BuscarAsync(admin, nuevo);
            Assert.Equal(SituacionCuenta.PendienteConfirmarCorreo, cuenta!.Situacion);
            Assert.Single(factory.Correo.EnviadosA(nuevo), c => c.Tipo == CorreoDePrueba.Confirmacion);
            Assert.Empty(factory.Correo.EnviadosA(anterior));

            using var persona = factory.CrearCliente();
            var intento = await IniciarSesionFormularioAsync(persona, nuevo);
            Assert.Contains("Account/CorreoSinConfirmar", intento.Headers.Location!.OriginalString);

            Assert.Equal(HttpStatusCode.OK, (await persona.ConfirmarCorreoAsync(factory.Correo.UltimoEnlaceDeConfirmacion(nuevo))).StatusCode);
            Assert.True(await persona.IntentarIniciarSesionAsync(nuevo));
        }

        // CA9
        [Fact]
        public async Task El_correo_de_otra_cuenta_se_rechaza_aunque_cambien_las_mayusculas()
        {
            var (_, admin, _) = await NuevoAdministradorAsync();
            using var _admin = admin;
            string ocupado = TestApp.EmailUnico("ocupado");
            string propio = TestApp.EmailUnico("propio");
            await factory.CrearCuentaAsync(ocupado);
            int id = await factory.CrearCuentaAsync(propio);

            var respuesta = await admin.PutAsJsonAsync($"/api/usuarios/{id}", Datos(ocupado.ToUpperInvariant()));

            Assert.Equal("UsuarioEmailEnUso", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
            Assert.NotNull(await BuscarAsync(admin, propio));
        }

        [Theory]
        [InlineData("sin-arroba", "UsuarioEmailInvalido")]
        [InlineData("núria@ejemplo.es", "UsuarioEmailConAcentos")]
        public async Task Un_correo_con_formato_no_valido_no_cambia(string nuevo, string clave)
        {
            var (_, admin, _) = await NuevoAdministradorAsync();
            using var _admin = admin;
            string propio = TestApp.EmailUnico("formato");
            int id = await factory.CrearCuentaAsync(propio);

            var respuesta = await admin.PutAsJsonAsync($"/api/usuarios/{id}", Datos(nuevo));

            Assert.Equal(clave, (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
            Assert.NotNull(await BuscarAsync(admin, propio));
        }

        // CA12, R10
        [Fact]
        public async Task Guardar_sin_cambiar_el_correo_no_envia_nada_ni_toca_la_confirmacion()
        {
            var (_, admin, _) = await NuevoAdministradorAsync();
            using var _admin = admin;
            string email = TestApp.EmailUnico("sincambio");
            int id = await factory.CrearCuentaAsync(email, nombre: "Ana");

            await (await admin.PutAsJsonAsync($"/api/usuarios/{id}", Datos($" {email.ToUpperInvariant().Replace("@EJEMPLO.ES", "@ejemplo.es")} ", "Anna"))).LeerSinDatosAsync();

            Assert.Empty(factory.Correo.EnviadosA(email));
            Assert.True(await ConCuentaAsync(id, (_, c) => Task.FromResult(c.EmailConfirmed)));
            Assert.Equal(SituacionCuenta.Activa, (await BuscarAsync(admin, email))!.Situacion);
        }

        // CA13
        [Fact]
        public async Task Cambiar_el_correo_cierra_las_sesiones_de_la_cuenta()
        {
            var (_, admin, _) = await NuevoAdministradorAsync();
            using var _admin = admin;
            string anterior = TestApp.EmailUnico("sesion");
            int id = await factory.CrearCuentaAsync(anterior);
            using var sesion = await factory.IniciarSesionAsync(anterior);
            var tokens = await sesion.ObtenerTokensAsync(factory);

            await (await admin.PutAsJsonAsync($"/api/usuarios/{id}", Datos(TestApp.EmailUnico("sesion-nuevo")))).LeerSinDatosAsync();

            var renovacion = await RenovarAsync(tokens.RefreshToken!);
            Assert.Equal(HttpStatusCode.BadRequest, renovacion.Estado);
            Assert.Equal("invalid_grant", renovacion.Error);

            // La cookie cae en la siguiente revalidación del sello (1 minuto), no antes.
            DateTimeOffset ahora = factory.Reloj.GetUtcNow();
            try
            {
                factory.Reloj.SetUtcNow(ahora.AddMinutes(2));

                Assert.Equal(HttpStatusCode.Unauthorized, (await sesion.GetAsync("/api/mi-cuenta")).StatusCode);
            }
            finally
            {
                factory.Reloj.SetUtcNow(ahora);
            }
        }

        // CA14
        [Fact]
        public async Task Los_enlaces_de_confirmacion_y_de_recuperacion_anteriores_al_cambio_dejan_de_valer()
        {
            var (_, admin, _) = await NuevoAdministradorAsync();
            using var _admin = admin;
            string anterior = TestApp.EmailUnico("enlaces");
            string nuevo = TestApp.EmailUnico("enlaces-nuevo");
            int id = await factory.CrearCuentaAsync(anterior);

            // Enlace de recuperación vigente.
            using var persona = factory.CrearCliente();
            await persona.EnviarFormularioAsync("/Account/ForgotPassword", new Dictionary<string, string> { ["Input.Email"] = anterior });
            string enlaceRecuperacion = new Uri(WebUtility.HtmlDecode(
                factory.Correo.EnviadosA(anterior).Last(c => c.Tipo == CorreoDePrueba.Restablecimiento).Contenido)).PathAndQuery;

            await (await admin.PutAsJsonAsync($"/api/usuarios/{id}", Datos(nuevo))).LeerSinDatosAsync();

            // El enlace de confirmación del cambio es el único válido; uno anterior (reenvío previo al cambio) no lo es.
            string enlaceNuevo = factory.Correo.UltimoEnlaceDeConfirmacion(nuevo);
            await (await admin.PostAsync($"/api/usuarios/{id}/confirmacion-correo", null)).LeerSinDatosAsync();
            await persona.ConfirmarCorreoAsync(enlaceNuevo);
            Assert.False(await ConCuentaAsync(id, (_, c) => Task.FromResult(c.EmailConfirmed)));

            var reset = await persona.EnviarFormularioAsync(enlaceRecuperacion, new Dictionary<string, string>
            {
                ["Input.Email"] = nuevo,
                ["Input.Password"] = "OtraClave456",
                ["Input.ConfirmPassword"] = "OtraClave456",
            });
            Assert.Contains("Account/InvalidPasswordReset", reset.Headers.Location?.OriginalString);
            Assert.True(await ConCuentaAsync(id, (um, c) => um.CheckPasswordAsync(c, TestApp.PasswordPorDefecto)));
        }

        // CA15, R11
        [Fact]
        public async Task Si_la_confirmacion_no_se_puede_enviar_el_correo_no_cambia()
        {
            var (_, admin, _) = await NuevoAdministradorAsync();
            using var _admin = admin;
            string anterior = TestApp.EmailUnico("fallo");
            string nuevo = TestApp.EmailUnico("fallo-nuevo");
            int id = await factory.CrearCuentaAsync(anterior, nombre: "Original");
            factory.Correo.FallarEnviosA(nuevo);

            var respuesta = await admin.PutAsJsonAsync($"/api/usuarios/{id}", Datos(nuevo, "Cambiado"));

            Assert.Equal("UsuarioCorreoNoEnviado", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
            var cuenta = await BuscarAsync(admin, anterior);
            Assert.Equal(("Original", SituacionCuenta.Activa), (cuenta!.Nombre, cuenta.Situacion));
            Assert.Null(await BuscarAsync(admin, nuevo));
            using var persona = factory.CrearCliente();
            Assert.True(await persona.IntentarIniciarSesionAsync(anterior));
        }

        // CA10
        [Fact]
        public async Task Reenviar_la_confirmacion_invalida_el_enlace_anterior_y_el_nuevo_permite_entrar()
        {
            var (_, admin, _) = await NuevoAdministradorAsync();
            using var _admin = admin;
            string email = TestApp.EmailUnico("reenvio");
            int id = await factory.CrearCuentaAsync(email, emailConfirmado: false);

            await (await admin.PostAsync($"/api/usuarios/{id}/confirmacion-correo", null)).LeerSinDatosAsync();
            string primero = factory.Correo.UltimoEnlaceDeConfirmacion(email);
            await (await admin.PostAsync($"/api/usuarios/{id}/confirmacion-correo", null)).LeerSinDatosAsync();
            string segundo = factory.Correo.UltimoEnlaceDeConfirmacion(email);

            Assert.NotEqual(primero, segundo);
            using var persona = factory.CrearCliente();
            await persona.ConfirmarCorreoAsync(primero);
            Assert.False(await ConCuentaAsync(id, (_, c) => Task.FromResult(c.EmailConfirmed)));
            Assert.False(await persona.IntentarIniciarSesionAsync(email));

            Assert.Equal(HttpStatusCode.OK, (await persona.ConfirmarCorreoAsync(segundo)).StatusCode);
            Assert.True(await persona.IntentarIniciarSesionAsync(email));
        }

        [Fact]
        public async Task Reenviar_a_una_cuenta_con_el_correo_confirmado_se_rechaza()
        {
            var (_, admin, _) = await NuevoAdministradorAsync();
            using var _admin = admin;
            int id = await factory.CrearCuentaAsync(TestApp.EmailUnico("confirmada"));

            var respuesta = await admin.PostAsync($"/api/usuarios/{id}/confirmacion-correo", null);

            Assert.Equal("UsuarioCorreoNoPendiente", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
        }

        [Fact]
        public async Task Reenviar_a_una_cuenta_inexistente_es_UsuarioNoEncontrado()
        {
            var (_, admin, _) = await NuevoAdministradorAsync();
            using var _admin = admin;

            var respuesta = await admin.PostAsync("/api/usuarios/999999999/confirmacion-correo", null);

            Assert.Equal("UsuarioNoEncontrado", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
        }

        // R11
        [Fact]
        public async Task Si_el_reenvio_falla_se_ve_un_error_y_no_se_envia_nada()
        {
            var (_, admin, _) = await NuevoAdministradorAsync();
            using var _admin = admin;
            string email = TestApp.EmailUnico("reenvio-fallo");
            int id = await factory.CrearCuentaAsync(email, emailConfirmado: false);
            factory.Correo.FallarEnviosA(email);

            var respuesta = await admin.PostAsync($"/api/usuarios/{id}/confirmacion-correo", null);

            Assert.Equal("UsuarioCorreoNoEnviado", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
            Assert.Empty(factory.Correo.EnviadosA(email));
        }

        [Fact]
        public async Task Solo_el_administrador_puede_reenviar_la_confirmacion()
        {
            string email = TestApp.EmailUnico("sin-rol-datos");
            await factory.CrearCuentaAsync(email);
            using var persona = await factory.IniciarSesionAsync(email);
            int otra = await factory.CrearCuentaAsync(TestApp.EmailUnico("otra-datos"), emailConfirmado: false);

            Assert.Equal(HttpStatusCode.Forbidden, (await persona.PostAsync($"/api/usuarios/{otra}/confirmacion-correo", null)).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await persona.PutAsJsonAsync($"/api/usuarios/{otra}", Datos("x@ejemplo.es"))).StatusCode);
        }
    }
}
