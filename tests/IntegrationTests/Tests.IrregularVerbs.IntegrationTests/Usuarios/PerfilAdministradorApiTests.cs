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
    /// E01-HU18 (spec perfiles-de-cuenta): dar y quitar el perfil de administrador (<c>PUT /api/usuarios/{id}/roles</c>), sus
    /// efectos en las sesiones, el administrador inicial sin protección y la gestión de otro administrador.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class PerfilAdministradorApiTests(IrregularVerbsWebFactory factory)
    {
        private async Task<(HttpClient Cliente, int Id, string Email)> NuevoAdministradorAsync(string prefijo = "admin-hu18")
        {
            string email = TestApp.EmailUnico(prefijo);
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

        private async Task<HttpStatusCode> EstadoDelListadoAsync(string email)
        {
            using var sesion = await factory.IniciarSesionAsync(email);

            return (await sesion.GetAsync("/api/usuarios")).StatusCode;
        }

        // CA1, CA2, R4, RN4
        [Fact]
        public async Task Dar_el_perfil_administrador_a_un_profesor_lo_muestra_cierra_su_sesion_y_conserva_profesor()
        {
            using var admin = (await NuevoAdministradorAsync()).Cliente;
            string email = TestApp.EmailUnico("dar-admin");
            int id = await factory.CrearCuentaAsync(email, roles: nameof(Rol.Profesor));
            using var sesion = await factory.IniciarSesionAsync(email);
            TokensOidc tokens = await sesion.ObtenerTokensAsync(factory);
            Assert.Equal(HttpStatusCode.Forbidden, (await sesion.GetAsync("/api/usuarios")).StatusCode);

            Assert.Equal(HttpStatusCode.OK, (await ActualizarRolesAsync(admin, id, nameof(Rol.Administrador), nameof(Rol.Profesor))).StatusCode);

            Assert.Equal([nameof(Rol.Administrador), nameof(Rol.Profesor)], await RolesDeAsync(admin, email));
            Assert.Equal("invalid_grant", await RenovarErrorAsync(tokens.RefreshToken!));
            Assert.Equal(HttpStatusCode.Unauthorized, await MiCuentaTrasUnMinutoAsync(sesion));
            Assert.Equal(HttpStatusCode.OK, await EstadoDelListadoAsync(email));
        }

        // CA1: cuenta sin ningún perfil
        [Fact]
        public async Task Dar_el_perfil_administrador_a_una_cuenta_sin_perfiles_la_deja_como_administradora()
        {
            using var admin = (await NuevoAdministradorAsync()).Cliente;
            string email = TestApp.EmailUnico("dar-admin-sola");
            int id = await factory.CrearCuentaAsync(email);

            Assert.Equal(HttpStatusCode.OK, (await ActualizarRolesAsync(admin, id, nameof(Rol.Administrador))).StatusCode);

            Assert.Equal([nameof(Rol.Administrador)], await RolesDeAsync(admin, email));
            Assert.Equal(HttpStatusCode.OK, await EstadoDelListadoAsync(email));
        }

        // CA3, R5, RN4
        [Fact]
        public async Task Quitar_el_perfil_administrador_a_otro_cierra_su_sesion_y_conserva_profesor()
        {
            using var admin = (await NuevoAdministradorAsync()).Cliente;
            string email = TestApp.EmailUnico("quitar-admin");
            int id = await factory.CrearCuentaAsync(email, roles: [nameof(Rol.Administrador), nameof(Rol.Profesor)]);
            using var sesion = await factory.IniciarSesionAsync(email);
            TokensOidc tokens = await sesion.ObtenerTokensAsync(factory);

            Assert.Equal(HttpStatusCode.OK, (await ActualizarRolesAsync(admin, id, nameof(Rol.Profesor))).StatusCode);

            Assert.Equal([nameof(Rol.Profesor)], await RolesDeAsync(admin, email));
            Assert.Equal("invalid_grant", await RenovarErrorAsync(tokens.RefreshToken!));
            Assert.Equal(HttpStatusCode.Unauthorized, await MiCuentaTrasUnMinutoAsync(sesion));
            Assert.Equal(HttpStatusCode.Forbidden, await EstadoDelListadoAsync(email));
        }

        // RN6
        [Fact]
        public async Task Se_puede_dar_el_perfil_administrador_a_una_cuenta_inactiva_o_pendiente_y_sigue_sin_entrar()
        {
            using var admin = (await NuevoAdministradorAsync()).Cliente;
            string inactiva = TestApp.EmailUnico("admin-inactiva");
            int idInactiva = await factory.CrearCuentaAsync(inactiva);
            using (var scope = factory.Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
                var cuenta = (await userManager.FindByIdAsync(idInactiva.ToString()))!;
                cuenta.Desactivar();
                Assert.True((await userManager.UpdateAsync(cuenta)).Succeeded);
            }

            string pendiente = TestApp.EmailUnico("admin-pendiente");
            int idPendiente = await factory.CrearCuentaAsync(pendiente, emailConfirmado: false);

            Assert.Equal(HttpStatusCode.OK, (await ActualizarRolesAsync(admin, idInactiva, nameof(Rol.Administrador))).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await ActualizarRolesAsync(admin, idPendiente, nameof(Rol.Administrador))).StatusCode);

            Assert.Equal([nameof(Rol.Administrador)], await RolesDeAsync(admin, inactiva));
            Assert.Equal([nameof(Rol.Administrador)], await RolesDeAsync(admin, pendiente));
            Assert.False(await factory.CrearCliente().IntentarIniciarSesionAsync(inactiva));
            Assert.False(await factory.CrearCliente().IntentarIniciarSesionAsync(pendiente));
        }

        // CA4: el administrador no se quita el perfil ni se desactiva, pero sí puede darse y quitarse el de profesor
        [Fact]
        public async Task El_administrador_no_se_quita_el_perfil_ni_se_desactiva_aunque_conserve_profesor()
        {
            var (admin, id, email) = await NuevoAdministradorAsync();
            using var _ = admin;
            Assert.Equal(HttpStatusCode.OK, (await ActualizarRolesAsync(admin, id, nameof(Rol.Administrador), nameof(Rol.Profesor))).StatusCode);
            using var sesion = await factory.IniciarSesionAsync(email);

            var quitarse = await ActualizarRolesAsync(sesion, id, nameof(Rol.Profesor));
            var desactivarse = await sesion.PostAsync($"/api/usuarios/{id}/desactivacion", null);

            Assert.Equal("RolAdministradorPropio", (await quitarse.LeerPeticionInvalidaAsync()).CodigoError);
            Assert.Equal(HttpStatusCode.BadRequest, desactivarse.StatusCode);
            Assert.Equal([nameof(Rol.Administrador), nameof(Rol.Profesor)], await RolesDeAsync(sesion, email));
        }

        // CA5 y CA7: otro administrador se gestiona como cualquier cuenta
        [Fact]
        public async Task Otro_administrador_se_gestiona_como_cualquier_otra_cuenta()
        {
            using var admin = (await NuevoAdministradorAsync()).Cliente;
            string email = TestApp.EmailUnico("otro-admin");
            int id = await factory.CrearCuentaAsync(email, nombre: "Otro", roles: [nameof(Rol.Administrador), nameof(Rol.Profesor)]);

            // Quitarle el perfil de profesor.
            Assert.Equal(HttpStatusCode.OK, (await ActualizarRolesAsync(admin, id, nameof(Rol.Administrador))).StatusCode);

            // Editar sus datos y su correo.
            string emailNuevo = TestApp.EmailUnico("otro-admin-nuevo");
            var edicion = await admin.PutAsJsonAsync($"/api/usuarios/{id}", new EditarUsuarioRequest { Email = emailNuevo, Nombre = "Otra", Apellidos = "Persona" });
            Assert.Equal(HttpStatusCode.OK, edicion.StatusCode);
            Assert.Equal([nameof(Rol.Administrador)], await RolesDeAsync(admin, emailNuevo));

            // Exigir el cambio de contraseña.
            Assert.Equal(HttpStatusCode.OK, (await admin.PostAsync($"/api/usuarios/{id}/cambio-password", null)).StatusCode);

            // Desactivarla y reactivarla.
            Assert.Equal(HttpStatusCode.OK, (await admin.PostAsync($"/api/usuarios/{id}/desactivacion", null)).StatusCode);
            Assert.False(await factory.CrearCliente().IntentarIniciarSesionAsync(emailNuevo));
            Assert.Equal(HttpStatusCode.OK, (await admin.DeleteAsync($"/api/usuarios/{id}/desactivacion")).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await admin.DeleteAsync($"/api/usuarios/{id}/bloqueo")).StatusCode);
        }

        // R3, CA8: el listado trae qué cuentas son administradoras (el filtro por perfil se aplica en la página)
        [Fact]
        public async Task El_listado_informa_de_las_cuentas_con_el_perfil_administrador()
        {
            var (admin, _, emailAdmin) = await NuevoAdministradorAsync();
            using var _ = admin;
            string emailProfesor = TestApp.EmailUnico("solo-profesor");
            await factory.CrearCuentaAsync(emailProfesor, roles: nameof(Rol.Profesor));

            var datos = await (await admin.GetAsync("/api/usuarios")).LeerAsync<AdministracionUsuariosDTO>();

            Assert.Contains(nameof(Rol.Administrador), datos.RolesDisponibles);
            Assert.Contains(nameof(Rol.Administrador), Assert.Single(datos.Usuarios, u => u.Email == emailAdmin).Roles);
            Assert.DoesNotContain(nameof(Rol.Administrador), Assert.Single(datos.Usuarios, u => u.Email == emailProfesor).Roles);
        }

        // CA6, RN3: el administrador inicial no tiene protección y el seed no se lo devuelve al reiniciar
        [Fact]
        public async Task El_administrador_inicial_pierde_el_perfil_como_cualquier_cuenta_y_el_reinicio_no_se_lo_devuelve()
        {
            using var admin = (await NuevoAdministradorAsync()).Cliente;
            int idInicial;
            using (var scope = factory.Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
                idInicial = (await userManager.FindByNameAsync(IrregularVerbsWebFactory.EmailAdministradorInicial))!.Id;
            }

            try
            {
                Assert.Equal(HttpStatusCode.OK, (await ActualizarRolesAsync(admin, idInicial)).StatusCode);
                Assert.Empty(await RolesDeAsync(admin, IrregularVerbsWebFactory.EmailAdministradorInicial));

                // Otra instancia de la app sobre la misma BD ejecuta de nuevo el seed (OpenIddctWorker).
                using var reinicio = factory.WithWebHostBuilder(_ => { });
                using (var scope = reinicio.Services.CreateScope())
                {
                    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
                    var cuenta = (await userManager.FindByIdAsync(idInicial.ToString()))!;

                    Assert.False(await userManager.IsInRoleAsync(cuenta, nameof(Rol.Administrador)));
                }
            }
            finally
            {
                // Otros tests de la colección usan la cuenta inicial: se le devuelve el perfil.
                using var scope = factory.Services.CreateScope();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
                var cuenta = (await userManager.FindByIdAsync(idInicial.ToString()))!;
                if (!await userManager.IsInRoleAsync(cuenta, nameof(Rol.Administrador)))
                {
                    await userManager.AddToRoleAsync(cuenta, nameof(Rol.Administrador));
                }
            }
        }
    }
}
