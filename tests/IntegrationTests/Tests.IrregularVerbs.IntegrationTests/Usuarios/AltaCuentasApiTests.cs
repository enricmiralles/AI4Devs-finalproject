using System.Net;
using System.Net.Http.Json;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Shared;
using Microsoft.AspNetCore.Identity;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbsWeb.Infrastructure.AuthMail;
using IrregularVerbs.Infrastructure.AuthMail;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Tests.IrregularVerbs.IntegrationTests.Support;
using DireccionPublica = global::IrregularVerbs.Application.Interfaces.IDireccionPublica;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Usuarios
{
    /// <summary>
    /// E01-HU06 y E01-HU07: el Administrador crea una cuenta por invitación o con contraseña permanente (<c>POST /api/usuarios</c>).
    /// La factoría exige confirmar el correo.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class AltaCuentasApiTests(IrregularVerbsWebFactory factory)
    {
        private async Task<HttpClient> NuevoAdministradorAsync()
        {
            string email = TestApp.EmailUnico("admin-alta");
            await factory.CrearCuentaAsync(email, roles: nameof(Rol.Administrador));

            return await factory.IniciarSesionAsync(email);
        }

        private static CrearUsuarioRequest Invitacion(string email, string nombre = "Marta", string? apellidos = "Gil") => new()
        {
            Email = email,
            Nombre = nombre,
            Apellidos = apellidos,
            EnviarCredencialesPorCorreo = true,
        };

        private async Task<T> LeerCuentaAsync<T>(string email, Func<UserManager<UsuarioDominio>, UsuarioDominio?, Task<T>> lectura)
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();

            return await lectura(userManager, await userManager.FindByEmailAsync(email));
        }

        private async Task<UsuarioAdministracionDTO?> EnListadoAsync(HttpClient admin, string email)
        {
            var datos = await (await admin.GetAsync("/api/usuarios")).LeerAsync<AdministracionUsuariosDTO>();

            return datos.Usuarios.SingleOrDefault(u => u.Email == email);
        }

        // CA1, R2, R4, R6, RN2
        [Fact]
        public async Task Una_invitacion_crea_la_cuenta_sin_perfiles_y_envia_la_contrasena_sin_mostrarla()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("invitada");

            var respuesta = await admin.PostAsJsonAsync("/api/usuarios", Invitacion(email));
            string cuerpo = await respuesta.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            var cuenta = await EnListadoAsync(admin, email);
            Assert.NotNull(cuenta);
            Assert.Empty(cuenta.Roles);
            Assert.Equal("Marta Gil", cuenta.NombreCompleto);
            string password = factory.Correo.UltimaPasswordEnviada(email);
            Assert.DoesNotContain(password, cuerpo);
        }

        // CA2, CA8, R3, R7
        [Fact]
        public async Task Con_confirmacion_obligatoria_no_entra_hasta_confirmar_y_despues_se_le_pide_cambiar_la_contrasena()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("confirma");
            await admin.PostAsJsonAsync("/api/usuarios", Invitacion(email));
            string password = factory.Correo.UltimaPasswordEnviada(email);
            Assert.Contains(factory.Correo.EnviadosA(email), c => c.Tipo == CorreoDePrueba.Confirmacion);

            using var cliente = factory.CrearCliente();
            var antes = await cliente.EnviarFormularioAsync("/Account/Login", new Dictionary<string, string>
            {
                ["Input.Email"] = email, ["Input.Password"] = password, ["Input.RememberMe"] = "false",
            });
            Assert.Contains("Account/CorreoSinConfirmar", antes.Headers.Location!.OriginalString);
            Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync("/api/mi-cuenta")).StatusCode);

            Assert.Equal(HttpStatusCode.OK, (await cliente.ConfirmarCorreoAsync(factory.Correo.UltimoEnlaceDeConfirmacion(email))).StatusCode);
            var despues = await cliente.EnviarFormularioAsync("/Account/Login", new Dictionary<string, string>
            {
                ["Input.Email"] = email, ["Input.Password"] = password, ["Input.RememberMe"] = "false",
            });
            Assert.Contains("Account/CambioPasswordObligatorio", despues.Headers.Location!.OriginalString);
        }

        // Los enlaces de los correos de alta usan Server:BaseURL aunque la petición llegue con otra cabecera Host (ADR-T-0006).
        [Fact]
        public async Task Los_enlaces_de_los_correos_de_alta_usan_la_direccion_publica_aunque_cambie_el_host()
        {
            using var admin = await NuevoAdministradorAsync();
            admin.DefaultRequestHeaders.Host = "otro-sitio.example";
            string email = TestApp.EmailUnico("host");

            await admin.PostAsJsonAsync("/api/usuarios", Invitacion(email));

            string baseUrl = factory.Services.GetRequiredService<DireccionPublica>().Base.TrimEnd('/');
            var confirmacion = factory.Correo.EnviadosA(email).Single(c => c.Tipo == CorreoDePrueba.Confirmacion);
            Assert.StartsWith(baseUrl + "/Account/ConfirmEmail", WebUtility.HtmlDecode(confirmacion.Contenido));
            Assert.DoesNotContain("otro-sitio.example", confirmacion.Contenido);
        }

        // CA4
        [Fact]
        public async Task Los_datos_obligatorios_y_su_longitud_se_validan_en_el_servidor()
        {
            using var admin = await NuevoAdministradorAsync();
            string largo = new('a', 201);
            var casos = new (CrearUsuarioRequest Datos, string Clave)[]
            {
                (Invitacion(TestApp.EmailUnico("sinnombre"), nombre: ""), "UsuarioNombreObligatorio"),
                (Invitacion(TestApp.EmailUnico("sinapellidos"), apellidos: null), "UsuarioApellidosObligatorios"),
                (Invitacion(TestApp.EmailUnico("largo"), nombre: largo), "UsuarioDatoDemasiadoLargo"),
                (Invitacion("no-es-un-correo"), "UsuarioEmailInvalido"),
                (Invitacion(""), "UsuarioEmailInvalido"),
            };

            foreach (var (datos, clave) in casos)
            {
                var respuesta = await admin.PostAsJsonAsync("/api/usuarios", datos);
                Assert.Equal(clave, (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
                Assert.Null(await EnListadoAsync(admin, datos.Email));
            }
        }

        // CA10, RN7, RN8
        [Fact]
        public async Task El_correo_se_trata_sin_espacios_ni_mayusculas_y_admite_alias()
        {
            using var admin = await NuevoAdministradorAsync();
            string sufijo = Guid.NewGuid().ToString("N");
            string existente = $"laura.{sufijo}@centro.org";
            await factory.CrearCuentaAsync(existente);

            var repetida = await admin.PostAsJsonAsync("/api/usuarios", Invitacion($" LAURA.{sufijo}@centro.org "));
            Assert.Equal("UsuarioEmailEnUso", (await repetida.LeerPeticionInvalidaAsync()).CodigoError);

            var nueva = await admin.PostAsJsonAsync("/api/usuarios", Invitacion($" Marta.{sufijo}@Centro.org "));
            Assert.Equal(HttpStatusCode.OK, nueva.StatusCode);
            Assert.NotNull(await EnListadoAsync(admin, $"marta.{sufijo}@centro.org"));

            var alias = await admin.PostAsJsonAsync("/api/usuarios", Invitacion($"ana+ingles.{sufijo}@centro.org"));
            Assert.Equal(HttpStatusCode.OK, alias.StatusCode);
        }

        // CA3, RN1
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Un_correo_que_ya_tiene_cuenta_no_cambia_nada_ni_envia_ningun_correo(bool inactiva)
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("existente");
            await factory.CrearCuentaAsync(email);
            string hashAntes = await LeerCuentaAsync(email, (_, c) => Task.FromResult(c!.PasswordHash!));
            if (inactiva)
            {
                using var scope = factory.Services.CreateScope();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
                var cuenta = (await userManager.FindByEmailAsync(email))!;
                cuenta.Desactivar();
                Assert.True((await userManager.UpdateAsync(cuenta)).Succeeded);
            }

            var respuesta = await admin.PostAsJsonAsync("/api/usuarios", Invitacion(email));

            Assert.Equal("UsuarioEmailEnUso", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
            Assert.Empty(factory.Correo.EnviadosA(email));
            Assert.Equal(inactiva, await LeerCuentaAsync(email, (_, c) => Task.FromResult(!c!.Activa)));
            Assert.Equal(hashAntes, await LeerCuentaAsync(email, (_, c) => Task.FromResult(c!.PasswordHash!)));
        }

        // R10, CA9, CA11
        [Fact]
        public async Task Si_un_correo_no_se_puede_enviar_la_cuenta_no_se_crea_y_se_explica()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("falla");
            factory.Correo.FallarEnviosA(email);

            var respuesta = await admin.PostAsJsonAsync("/api/usuarios", Invitacion(email));

            var error = await respuesta.LeerPeticionInvalidaAsync();
            Assert.Equal("UsuarioCorreoNoEnviado", error.CodigoError);
            Assert.DoesNotContain("Fallo simulado", error.Mensaje ?? string.Empty);
            Assert.Null(await EnListadoAsync(admin, email));
            Assert.Null(await LeerCuentaAsync(email, (_, c) => Task.FromResult(c)));
        }

        private static CrearUsuarioRequest Permanente(string email, string password = "Permanente1", string? confirmar = null) => new()
        {
            Email = email,
            Nombre = "Marta",
            Apellidos = "Gil",
            Password = password,
            ConfirmarPassword = confirmar ?? password,
        };

        private static Task<HttpResponseMessage> IniciarSesionAsync(HttpClient cliente, string email, string password) =>
            cliente.EnviarFormularioAsync("/Account/Login", new Dictionary<string, string>
            {
                ["Input.Email"] = email, ["Input.Password"] = password, ["Input.RememberMe"] = "false",
            });

        // E01-HU07 CA1, R2, R4, RN4
        [Fact]
        public async Task Una_contrasena_permanente_crea_la_cuenta_sin_perfiles_y_sin_enviar_la_contrasena()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("permanente");

            var respuesta = await admin.PostAsJsonAsync("/api/usuarios", Permanente(email));

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            var cuenta = await EnListadoAsync(admin, email);
            Assert.NotNull(cuenta);
            Assert.Empty(cuenta.Roles);
            Assert.False(cuenta.DebeCambiarPassword);
            Assert.DoesNotContain(factory.Correo.EnviadosA(email), c => c.Tipo == CorreoDePrueba.CuentaCreada);
            Assert.DoesNotContain(factory.Correo.EnviadosA(email), c => c.Contenido.Contains("Permanente1"));
        }

        // E01-HU07 R2, R3, CA2: con la confirmación obligatoria recibe el correo de confirmación y, confirmado, entra sin cambiarla.
        [Fact]
        public async Task Con_contrasena_permanente_se_confirma_el_correo_y_se_entra_sin_que_se_pida_cambiarla()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("permanente.entra");
            await admin.PostAsJsonAsync("/api/usuarios", Permanente(email));
            using var cliente = factory.CrearCliente();

            var antes = await IniciarSesionAsync(cliente, email, "Permanente1");
            Assert.Contains("Account/CorreoSinConfirmar", antes.Headers.Location!.OriginalString);

            Assert.Equal(HttpStatusCode.OK, (await cliente.ConfirmarCorreoAsync(factory.Correo.UltimoEnlaceDeConfirmacion(email))).StatusCode);
            var despues = await IniciarSesionAsync(cliente, email, "Permanente1");

            Assert.DoesNotContain("Account/", despues.Headers.Location!.OriginalString);
            Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/mi-cuenta")).StatusCode);
        }

        // E01-HU07 RN2, CA3
        [Theory]
        [InlineData("abcde", "UsuarioPasswordLongitud")]
        [InlineData("", "UsuarioPasswordObligatoria")]
        public async Task Una_contrasena_permanente_demasiado_corta_o_vacia_no_crea_la_cuenta(string password, string clave)
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("permanente.corta");

            var respuesta = await admin.PostAsJsonAsync("/api/usuarios", Permanente(email, password));

            Assert.Equal(clave, (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
            Assert.Null(await EnListadoAsync(admin, email));
        }

        // E01-HU07 RN3, CA4
        [Fact]
        public async Task Con_contrasena_permanente_un_correo_existente_conserva_su_contrasena()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("permanente.existe");
            await factory.CrearCuentaAsync(email);

            var respuesta = await admin.PostAsJsonAsync("/api/usuarios", Permanente(email));

            Assert.Equal("UsuarioEmailEnUso", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
            using var otro = factory.CrearCliente();
            Assert.True(await otro.IntentarIniciarSesionAsync(email, TestApp.PasswordPorDefecto));
            Assert.False(await factory.CrearCliente().IntentarIniciarSesionAsync(email, "Permanente1"));
        }

        // E01-HU07 R5, RN6: los mismos datos obligatorios y el mismo tratamiento del correo.
        [Fact]
        public async Task Con_contrasena_permanente_se_aplican_los_datos_obligatorios_y_el_correo_en_minusculas()
        {
            using var admin = await NuevoAdministradorAsync();
            string sufijo = Guid.NewGuid().ToString("N");

            var sinApellidos = Permanente($"sinap.{sufijo}@centro.org");
            sinApellidos.Apellidos = null;
            Assert.Equal("UsuarioApellidosObligatorios", (await (await admin.PostAsJsonAsync("/api/usuarios", sinApellidos)).LeerPeticionInvalidaAsync()).CodigoError);

            var alta = await admin.PostAsJsonAsync("/api/usuarios", Permanente($" Perm.{sufijo}@Centro.org "));
            Assert.Equal(HttpStatusCode.OK, alta.StatusCode);
            Assert.NotNull(await EnListadoAsync(admin, $"perm.{sufijo}@centro.org"));
        }

        // E01-HU07 RN5, CA1: sin proveedor de correo (y sin confirmación obligatoria) se puede crear con contraseña permanente.
        [Fact]
        public async Task Sin_envio_de_correo_se_puede_crear_una_cuenta_con_contrasena_permanente()
        {
            using var app = factory.WithWebHostBuilder(b =>
            {
                b.UseSetting("Autenticacion:ConfirmarEmail:RequiereConfirmarEmail", "false");
                b.ConfigureTestServices(services =>
                {
                    services.RemoveAll<ICorreoCredenciales>();
                    services.AddScoped<ICorreoCredenciales, CorreoCredencialesNoDisponible>();
                    services.RemoveAll<IEmailSender<UsuarioDominio>>();
                    services.AddScoped<IEmailSender<UsuarioDominio>, IdentityNoOpEmailSender>();
                });
            });
            string admin = TestApp.EmailUnico("admin-sincorreo");
            await factory.CrearCuentaAsync(admin, roles: nameof(Rol.Administrador));
            using var cliente = app.CrearCliente();
            Assert.True(await cliente.IntentarIniciarSesionAsync(admin));
            string email = TestApp.EmailUnico("permanente.sincorreo");

            var respuesta = await cliente.PostAsJsonAsync("/api/usuarios", Permanente(email));

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            using var nuevo = app.CrearCliente();
            Assert.True(await nuevo.IntentarIniciarSesionAsync(email, "Permanente1"));
        }

        // E01-HU07 R2, CA6
        [Fact]
        public async Task Si_la_confirmacion_de_una_contrasena_permanente_no_se_puede_enviar_la_cuenta_no_se_crea()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("permanente.falla");
            factory.Correo.FallarEnviosA(email);

            var respuesta = await admin.PostAsJsonAsync("/api/usuarios", Permanente(email));

            Assert.Equal("UsuarioCorreoNoEnviado", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
            Assert.Null(await EnListadoAsync(admin, email));
            Assert.Null(await LeerCuentaAsync(email, (_, c) => Task.FromResult(c)));
        }

        // E01-HU08: elección de perfiles en el alta
        private static CrearUsuarioRequest PermanenteConRoles(string email, params string[] roles)
        {
            var datos = Permanente(email);
            datos.Roles = roles.ToList();

            return datos;
        }

        private async Task<List<string>> RolesEnListadoAsync(HttpClient admin, string email) =>
            (await EnListadoAsync(admin, email))!.Roles.OrderBy(r => r, StringComparer.Ordinal).ToList();

        // CA1, CA9
        [Fact]
        public async Task Con_el_perfil_profesor_la_cuenta_sale_con_ese_rol_en_el_listado()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("profesor");

            Assert.Equal(HttpStatusCode.OK, (await admin.PostAsJsonAsync("/api/usuarios", PermanenteConRoles(email, nameof(Rol.Profesor)))).StatusCode);

            Assert.Equal([nameof(Rol.Profesor)], await RolesEnListadoAsync(admin, email));
            var datos = await (await admin.GetAsync("/api/usuarios")).LeerAsync<AdministracionUsuariosDTO>();
            Assert.Contains(nameof(Rol.Profesor), datos.RolesDisponibles);
        }

        // CA6
        [Fact]
        public async Task Con_el_perfil_administrador_la_cuenta_sale_con_ese_rol()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("otroadmin");

            await admin.PostAsJsonAsync("/api/usuarios", PermanenteConRoles(email, nameof(Rol.Administrador)));

            Assert.Equal([nameof(Rol.Administrador)], await RolesEnListadoAsync(admin, email));
        }

        // CA7
        [Fact]
        public async Task Sin_perfiles_la_cuenta_nace_sin_roles()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("sinperfiles");

            await admin.PostAsJsonAsync("/api/usuarios", PermanenteConRoles(email));

            Assert.Empty(await RolesEnListadoAsync(admin, email));
        }

        // R1
        [Fact]
        public async Task Con_los_dos_perfiles_la_cuenta_los_tiene_a_la_vez()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("losdos");

            await admin.PostAsJsonAsync("/api/usuarios", PermanenteConRoles(email, nameof(Rol.Profesor), nameof(Rol.Administrador)));

            Assert.Equal([nameof(Rol.Administrador), nameof(Rol.Profesor)], await RolesEnListadoAsync(admin, email));
        }

        // La invitación también asigna los perfiles elegidos
        [Fact]
        public async Task La_invitacion_con_perfiles_los_asigna()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("invitada.profesor");
            var datos = Invitacion(email);
            datos.Roles = [nameof(Rol.Profesor)];

            await admin.PostAsJsonAsync("/api/usuarios", datos);

            Assert.Equal([nameof(Rol.Profesor)], await RolesEnListadoAsync(admin, email));
        }

        // CA2, R7
        [Fact]
        public async Task Un_correo_con_cuenta_no_cambia_nada_aunque_se_elijan_perfiles()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("existente.perfiles");
            await factory.CrearCuentaAsync(email, nombre: "Original", roles: nameof(Rol.Administrador));
            int enviadosAntes = factory.Correo.EnviadosA(email).Count();

            var respuesta = await admin.PostAsJsonAsync("/api/usuarios", PermanenteConRoles(email, nameof(Rol.Profesor)));

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal("UsuarioEmailEnUso", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
            Assert.Equal([nameof(Rol.Administrador)], await RolesEnListadoAsync(admin, email));
            Assert.Equal("Original", (await EnListadoAsync(admin, email))!.NombreCompleto);
            Assert.Equal(enviadosAntes, factory.Correo.EnviadosA(email).Count());
            Assert.True(await factory.CrearCliente().IntentarIniciarSesionAsync(email));
        }

        // Rol desconocido
        [Fact]
        public async Task Un_perfil_desconocido_rechaza_el_alta_sin_crear_la_cuenta()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("rolmalo");

            var respuesta = await admin.PostAsJsonAsync("/api/usuarios", PermanenteConRoles(email, "Inventado"));

            Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
            Assert.Equal("RolDesconocido", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
            Assert.Null(await EnListadoAsync(admin, email));
        }

        // CA4, CA8
        [Fact]
        public async Task La_cuenta_de_profesor_no_entra_sin_confirmar_y_despues_tiene_el_rol_en_su_sesion()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("profesor.entra");
            await admin.PostAsJsonAsync("/api/usuarios", PermanenteConRoles(email, nameof(Rol.Profesor)));
            using var cliente = factory.CrearCliente();

            var antes = await IniciarSesionAsync(cliente, email, "Permanente1");
            Assert.Contains("Account/CorreoSinConfirmar", antes.Headers.Location!.OriginalString);

            await cliente.ConfirmarCorreoAsync(factory.Correo.UltimoEnlaceDeConfirmacion(email));
            await IniciarSesionAsync(cliente, email, "Permanente1");

            var miCuenta = await (await cliente.GetAsync("/api/mi-cuenta")).LeerAsync<MiCuentaDTO>();
            Assert.Contains(nameof(Rol.Profesor), miCuenta.Roles);
        }
    }
}
