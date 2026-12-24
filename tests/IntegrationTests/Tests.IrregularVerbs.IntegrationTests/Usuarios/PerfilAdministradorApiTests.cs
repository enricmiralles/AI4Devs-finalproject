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
    /// E01-HU18 (spec perfiles-de-cuenta): dar y quitar el perfil de administrador (edición de la cuenta, <c>PUT /api/usuarios/{id}</c>), sus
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
            => TestApp.EditarPerfilesAsync(admin, idUsuario, roles);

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

        /// <summary>
        /// La BD se comparte con el resto de tests, que dejan administradores activos: para probar «queda otro administrador activo»
        /// se desactivan todos los demás durante el test y se reactivan al terminar (la colección se ejecuta en serie).
        /// </summary>
        private async Task<IAsyncDisposable> AislarAdministradoresAsync(params int[] conservar)
        {
            var desactivados = new List<int>();
            using (var scope = factory.Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
                foreach (var otro in await userManager.GetUsersInRoleAsync(nameof(Rol.Administrador)))
                {
                    if (!conservar.Contains(otro.Id) && otro.Activa)
                    {
                        otro.Desactivar();
                        Assert.True((await userManager.UpdateAsync(otro)).Succeeded);
                        desactivados.Add(otro.Id);
                    }
                }
            }

            return new Restaurar(factory, desactivados);
        }

        private sealed class Restaurar(IrregularVerbsWebFactory factory, List<int> ids) : IAsyncDisposable
        {
            public async ValueTask DisposeAsync()
            {
                using var scope = factory.Services.CreateScope();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
                foreach (int id in ids)
                {
                    var cuenta = (await userManager.FindByIdAsync(id.ToString()))!;
                    cuenta.Reactivar();
                    await userManager.UpdateAsync(cuenta);
                }
            }
        }

        private async Task<bool> EsAdministradorAsync(int id)
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();

            return await userManager.IsInRoleAsync((await userManager.FindByIdAsync(id.ToString()))!, nameof(Rol.Administrador));
        }

        // CA9, CA10, RN7: B conserva la sesión tras perder el perfil; el único otro administrador (A) no puede quedarse sin él
        [Fact]
        public async Task Un_administrador_desposeido_con_la_sesion_abierta_no_puede_dejar_la_plataforma_sin_administrador_activo()
        {
            var (a, idA, _) = await NuevoAdministradorAsync("admin-a");
            var (b, idB, _) = await NuevoAdministradorAsync("admin-b");
            using var _a = a;
            using var _b = b;
            await using var aislados = await this.AislarAdministradoresAsync(idA, idB);

            Assert.Equal(HttpStatusCode.OK, (await ActualizarRolesAsync(a, idB)).StatusCode);
            Assert.False(await this.EsAdministradorAsync(idB));

            // B no ha vuelto a entrar: su sesión todavía lo autoriza como administrador.
            var respuesta = await ActualizarRolesAsync(b, idA);

            Assert.Equal("SinAdministradorActivo", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
            Assert.True(await this.EsAdministradorAsync(idA));
        }

        // CA9: el otro administrador está inactivo
        [Fact]
        public async Task No_se_quita_el_perfil_si_el_unico_otro_administrador_esta_inactivo()
        {
            var (a, idA, _) = await NuevoAdministradorAsync("admin-a2");
            using var _a = a;
            var (b, idB, _) = await NuevoAdministradorAsync("admin-b2");
            using var _b = b;
            await using var aislados = await this.AislarAdministradoresAsync(idA, idB);

            // A (administrador activo) deja a B sin perfil; después A se desactiva por la base de datos y B, con la sesión aún
            // abierta pero ya sin el perfil en la BD, intenta quitárselo a A: A está inactiva, así que no queda ningún administrador
            // activo.
            Assert.Equal(HttpStatusCode.OK, (await ActualizarRolesAsync(a, idB)).StatusCode);
            using (var scope = factory.Services.CreateScope())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
                var cuentaA = (await userManager.FindByIdAsync(idA.ToString()))!;
                cuentaA.Desactivar();
                Assert.True((await userManager.UpdateAsync(cuentaA)).Succeeded);
            }

            var respuesta = await ActualizarRolesAsync(b, idA);

            Assert.Equal("SinAdministradorActivo", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
            Assert.True(await this.EsAdministradorAsync(idA));
        }

        // Retiradas simultáneas: al menos una cuenta conserva el perfil y ninguna petición sale como error inesperado
        [Fact]
        public async Task Dos_administradores_que_se_quitan_el_perfil_a_la_vez_no_dejan_la_plataforma_sin_administrador()
        {
            var (a, idA, _) = await NuevoAdministradorAsync("admin-a3");
            var (b, idB, _) = await NuevoAdministradorAsync("admin-b3");
            using var _a = a;
            using var _b = b;
            await using var aislados = await this.AislarAdministradoresAsync(idA, idB);

            for (int vuelta = 0; vuelta < 5; vuelta++)
            {
                using (var scope = factory.Services.CreateScope())
                {
                    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
                    foreach (int id in new[] { idA, idB })
                    {
                        var cuenta = (await userManager.FindByIdAsync(id.ToString()))!;
                        if (!await userManager.IsInRoleAsync(cuenta, nameof(Rol.Administrador)))
                        {
                            Assert.True((await userManager.AddToRoleAsync(cuenta, nameof(Rol.Administrador))).Succeeded);
                        }
                    }
                }

                var quitaAB = ActualizarRolesAsync(a, idB);
                var quitaBA = ActualizarRolesAsync(b, idA);
                var respuestas = await Task.WhenAll(quitaAB, quitaBA);

                Assert.All(respuestas, r => Assert.True(r.StatusCode is HttpStatusCode.OK or HttpStatusCode.BadRequest, $"Estado inesperado: {r.StatusCode}"));
                Assert.False(respuestas.All(r => r.StatusCode == HttpStatusCode.OK), "Las dos retiradas han tenido éxito");
                Assert.True(await this.EsAdministradorAsync(idA) || await this.EsAdministradorAsync(idB));
            }
        }

        private Task<HttpResponseMessage> DesactivarAsync(HttpClient admin, int id) => admin.PostAsync($"/api/usuarios/{id}/desactivacion", null);

        private async Task<bool> EsAdministradorActivoAsync(int id)
        {
            using var scope = factory.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
            var cuenta = (await userManager.FindByIdAsync(id.ToString()))!;

            return cuenta.Activa && await userManager.IsInRoleAsync(cuenta, nameof(Rol.Administrador));
        }

        // E01-HU13 CA12, RN5: B conserva la sesión tras ser desactivado; el único otro administrador activo (A) no puede desactivarse
        [Fact]
        public async Task Un_administrador_desactivado_con_la_sesion_abierta_no_puede_desactivar_al_ultimo_administrador_activo()
        {
            var (a, idA, _) = await NuevoAdministradorAsync("admin-a4");
            var (b, idB, _) = await NuevoAdministradorAsync("admin-b4");
            using var _a = a;
            using var _b = b;
            await using var aislados = await this.AislarAdministradoresAsync(idA, idB);

            Assert.Equal(HttpStatusCode.OK, (await DesactivarAsync(a, idB)).StatusCode);

            // B no ha vuelto a entrar: su sesión todavía lo autoriza como administrador.
            var respuesta = await DesactivarAsync(b, idA);

            Assert.Equal("SinAdministradorActivo", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
            Assert.True(await this.EsAdministradorActivoAsync(idA));
        }

        [Fact]
        public async Task Se_puede_desactivar_a_un_administrador_si_queda_otro_activo()
        {
            var (a, idA, _) = await NuevoAdministradorAsync("admin-a5");
            var (b, idB, _) = await NuevoAdministradorAsync("admin-b5");
            using var _a = a;
            using var _b = b;
            await using var aislados = await this.AislarAdministradoresAsync(idA, idB);

            Assert.Equal(HttpStatusCode.OK, (await DesactivarAsync(a, idB)).StatusCode);

            Assert.False(await this.EsAdministradorActivoAsync(idB));
            Assert.True(await this.EsAdministradorActivoAsync(idA));
        }

        // Las dos vías a la vez: A desactiva a B mientras B le quita el perfil a A
        [Fact]
        public async Task Desactivar_y_quitar_el_perfil_a_la_vez_no_dejan_la_plataforma_sin_administrador_activo()
        {
            var (a, idA, _) = await NuevoAdministradorAsync("admin-a6");
            var (b, idB, _) = await NuevoAdministradorAsync("admin-b6");
            using var _a = a;
            using var _b = b;
            await using var aislados = await this.AislarAdministradoresAsync(idA, idB);

            for (int vuelta = 0; vuelta < 5; vuelta++)
            {
                using (var scope = factory.Services.CreateScope())
                {
                    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
                    foreach (int id in new[] { idA, idB })
                    {
                        var cuenta = (await userManager.FindByIdAsync(id.ToString()))!;
                        if (!cuenta.Activa)
                        {
                            cuenta.Reactivar();
                            Assert.True((await userManager.UpdateAsync(cuenta)).Succeeded);
                        }

                        if (!await userManager.IsInRoleAsync(cuenta, nameof(Rol.Administrador)))
                        {
                            Assert.True((await userManager.AddToRoleAsync(cuenta, nameof(Rol.Administrador))).Succeeded);
                        }
                    }
                }

                var respuestas = await Task.WhenAll(DesactivarAsync(a, idB), ActualizarRolesAsync(b, idA));

                Assert.All(respuestas, r => Assert.True(r.StatusCode is HttpStatusCode.OK or HttpStatusCode.BadRequest, $"Estado inesperado: {r.StatusCode}"));
                Assert.False(respuestas.All(r => r.StatusCode == HttpStatusCode.OK), "Las dos retiradas han tenido éxito");
                Assert.True(await this.EsAdministradorActivoAsync(idA) || await this.EsAdministradorActivoAsync(idB));
            }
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
                // Otros tests de la colección usan la cuenta inicial: se le devuelven sus dos perfiles.
                using var scope = factory.Services.CreateScope();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
                var cuenta = (await userManager.FindByIdAsync(idInicial.ToString()))!;
                foreach (string rol in new[] { nameof(Rol.Administrador), nameof(Rol.Profesor) })
                {
                    if (!await userManager.IsInRoleAsync(cuenta, rol))
                    {
                        await userManager.AddToRoleAsync(cuenta, rol);
                    }
                }
            }
        }
    }
}
