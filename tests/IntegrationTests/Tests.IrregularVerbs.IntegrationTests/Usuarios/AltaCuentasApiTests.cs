using System.Net;
using System.Net.Http.Json;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Support;
using DireccionPublica = global::IrregularVerbs.Application.Interfaces.IDireccionPublica;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Usuarios
{
    /// <summary>E01-HU06: el Administrador crea una cuenta por invitación (<c>POST /api/usuarios</c>). La factoría exige confirmar el correo.</summary>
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

            Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync(factory.Correo.UltimoEnlaceDeConfirmacion(email))).StatusCode);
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
    }
}
