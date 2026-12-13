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
    /// E01-HU09: dar y quitar el perfil de profesor a una cuenta existente (<c>PUT /api/usuarios/{id}/roles</c>) y cierre de
    /// sus sesiones cuando cambia algún perfil.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class PerfilesCuentaApiTests(IrregularVerbsWebFactory factory)
    {
        private async Task<(HttpClient Cliente, int Id, string Email)> NuevoAdministradorAsync()
        {
            string email = TestApp.EmailUnico("admin-perfiles");
            int id = await factory.CrearCuentaAsync(email, roles: nameof(Rol.Administrador));

            return (await factory.IniciarSesionAsync(email), id, email);
        }

        private static Task<HttpResponseMessage> ActualizarRolesAsync(HttpClient admin, int idUsuario, params string[] roles)
            => admin.PutAsJsonAsync($"/api/usuarios/{idUsuario}/roles", new ActualizarRolesUsuarioRequest { Roles = roles.ToList() });

        private static async Task<List<string>> RolesDeAsync(HttpClient admin, string email)
        {
            var datos = await (await admin.GetAsync("/api/usuarios")).LeerAsync<AdministracionUsuariosDTO>();

            return Assert.Single(datos.Usuarios, u => u.Email == email).Roles.OrderBy(r => r).ToList();
        }

        private async Task<string> SelloAsync(int id)
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();

            return (await userManager.FindByIdAsync(id.ToString()))!.SecurityStamp!;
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

        // CA5, R2, CA4
        [Fact]
        public async Task Dar_el_perfil_profesor_lo_muestra_cierra_las_sesiones_y_conserva_los_datos()
        {
            using var admin = (await NuevoAdministradorAsync()).Cliente;
            string email = TestApp.EmailUnico("dar-profesor");
            int id = await factory.CrearCuentaAsync(email, nombre: "Marta");
            using var sesion = await factory.IniciarSesionAsync(email);
            TokensOidc tokens = await sesion.ObtenerTokensAsync(factory);
            string selloAntes = await SelloAsync(id);

            Assert.Equal(HttpStatusCode.OK, (await ActualizarRolesAsync(admin, id, nameof(Rol.Profesor))).StatusCode);

            Assert.Equal([nameof(Rol.Profesor)], await RolesDeAsync(admin, email));
            Assert.NotEqual(selloAntes, await SelloAsync(id));
            var renovacion = await RenovarAsync(tokens.RefreshToken!);
            Assert.Equal(HttpStatusCode.BadRequest, renovacion.Estado);
            Assert.Equal("invalid_grant", renovacion.Error);
            Assert.Equal(HttpStatusCode.Unauthorized, await MiCuentaTrasUnMinutoAsync(sesion));

            // Al volver a entrar conserva su contraseña y tiene el perfil nuevo.
            using var nueva = await factory.IniciarSesionAsync(email);
            var miCuenta = await (await nueva.GetAsync("/api/mi-cuenta")).LeerAsync<MiCuentaDTO>();
            Assert.Contains(nameof(Rol.Profesor), miCuenta.Roles);
        }

        // CA1, CA2, CA5 (R2: la cuenta conserva su marca de cambio obligatorio)
        [Fact]
        public async Task Quitar_el_perfil_profesor_cierra_las_sesiones_y_al_volver_a_entrar_ya_no_lo_tiene()
        {
            using var admin = (await NuevoAdministradorAsync()).Cliente;
            string email = TestApp.EmailUnico("quitar-profesor");
            int id = await factory.CrearCuentaAsync(email, roles: nameof(Rol.Profesor));
            using var sesion = await factory.IniciarSesionAsync(email);
            TokensOidc tokens = await sesion.ObtenerTokensAsync(factory);

            Assert.Equal(HttpStatusCode.OK, (await ActualizarRolesAsync(admin, id)).StatusCode);

            Assert.Empty(await RolesDeAsync(admin, email));
            Assert.Equal("invalid_grant", (await RenovarAsync(tokens.RefreshToken!)).Error);
            Assert.Equal(HttpStatusCode.Unauthorized, await MiCuentaTrasUnMinutoAsync(sesion));

            using var nueva = await factory.IniciarSesionAsync(email);
            var miCuenta = await (await nueva.GetAsync("/api/mi-cuenta")).LeerAsync<MiCuentaDTO>();
            Assert.DoesNotContain(nameof(Rol.Profesor), miCuenta.Roles);
        }

        // CA7
        [Fact]
        public async Task Guardar_el_mismo_conjunto_no_cambia_el_sello_ni_cierra_la_sesion()
        {
            using var admin = (await NuevoAdministradorAsync()).Cliente;
            string email = TestApp.EmailUnico("sin-cambios");
            int id = await factory.CrearCuentaAsync(email, roles: nameof(Rol.Profesor));
            using var sesion = await factory.IniciarSesionAsync(email);
            string selloAntes = await SelloAsync(id);

            Assert.Equal(HttpStatusCode.OK, (await ActualizarRolesAsync(admin, id, nameof(Rol.Profesor))).StatusCode);

            Assert.Equal(selloAntes, await SelloAsync(id));
            Assert.Equal(HttpStatusCode.OK, await MiCuentaTrasUnMinutoAsync(sesion));
        }

        // CA3, CA6, RN3, RN4
        [Fact]
        public async Task El_administrador_se_da_y_se_quita_profesor_conservando_administrador_y_cerrando_su_sesion()
        {
            var (admin, id, email) = await NuevoAdministradorAsync();
            using var _ = admin;
            string sello0 = await SelloAsync(id);

            Assert.Equal(HttpStatusCode.OK, (await ActualizarRolesAsync(admin, id, nameof(Rol.Administrador), nameof(Rol.Profesor))).StatusCode);
            string sello1 = await SelloAsync(id);
            Assert.NotEqual(sello0, sello1);

            using var segunda = await factory.IniciarSesionAsync(email);
            Assert.Equal([nameof(Rol.Administrador), nameof(Rol.Profesor)], await RolesDeAsync(segunda, email));

            Assert.Equal(HttpStatusCode.OK, (await ActualizarRolesAsync(segunda, id, nameof(Rol.Administrador))).StatusCode);
            Assert.NotEqual(sello1, await SelloAsync(id));
            using var tercera = await factory.IniciarSesionAsync(email);
            Assert.Equal([nameof(Rol.Administrador)], await RolesDeAsync(tercera, email));
        }

        // CA8, RN5
        [Fact]
        public async Task A_una_cuenta_inactiva_se_le_puede_dar_el_perfil_y_sigue_sin_entrar()
        {
            using var admin = (await NuevoAdministradorAsync()).Cliente;
            string email = TestApp.EmailUnico("inactiva-profesor");
            int id = await factory.CrearCuentaAsync(email);
            using (var scope = factory.Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
                var cuenta = (await userManager.FindByIdAsync(id.ToString()))!;
                cuenta.Desactivar();
                Assert.True((await userManager.UpdateAsync(cuenta)).Succeeded);
            }

            Assert.Equal(HttpStatusCode.OK, (await ActualizarRolesAsync(admin, id, nameof(Rol.Profesor))).StatusCode);

            Assert.Equal([nameof(Rol.Profesor)], await RolesDeAsync(admin, email));
            Assert.False(await factory.CrearCliente().IntentarIniciarSesionAsync(email));
        }
    }
}
