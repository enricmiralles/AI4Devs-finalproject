using System.Net;
using System.Net.Http.Json;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Shared;
using Tests.IrregularVerbs.IntegrationTests.Support;

namespace Tests.IrregularVerbs.IntegrationTests.Usuarios
{
    /// <summary>
    /// specs/roles-usuario: gestión de los roles de una cuenta (<c>PUT /api/usuarios/{id}/roles</c>) y protección del rol
    /// Administrador propio. Cada test usa su propio administrador.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class RolesUsuarioApiTests(IrregularVerbsWebFactory factory)
    {
        private async Task<(HttpClient Cliente, int Id, string Email)> NuevoAdministradorAsync()
        {
            string email = TestApp.EmailUnico("admin");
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

        [Fact]
        public async Task Asignar_un_rol_a_una_cuenta_sin_roles_lo_asigna_y_lo_devuelve()
        {
            string email = TestApp.EmailUnico("cambio");
            int id = await factory.CrearCuentaAsync(email);
            var (admin, _, _) = await NuevoAdministradorAsync();
            using var _ = admin;

            var respuesta = await ActualizarRolesAsync(admin, id, nameof(Rol.Administrador));

            Assert.Equal([nameof(Rol.Administrador)], (await respuesta.LeerAsync<RolesUsuarioDTO>()).Roles);
            Assert.Equal([nameof(Rol.Administrador)], await RolesDeAsync(admin, email));
        }

        [Fact]
        public async Task El_rol_asignado_esta_en_el_siguiente_inicio_de_sesion_y_el_retirado_ya_no()
        {
            string email = TestApp.EmailUnico("futuro");
            int id = await factory.CrearCuentaAsync(email);
            var (admin, _, _) = await NuevoAdministradorAsync();
            using var _ = admin;

            using (var antes = await factory.IniciarSesionAsync(email))
            {
                Assert.Equal(HttpStatusCode.Forbidden, (await antes.GetAsync("/api/usuarios")).StatusCode);
            }

            Assert.Equal(HttpStatusCode.OK, (await ActualizarRolesAsync(admin, id, nameof(Rol.Administrador))).StatusCode);

            using (var conRol = await factory.IniciarSesionAsync(email))
            {
                Assert.Equal(HttpStatusCode.OK, (await conRol.GetAsync("/api/usuarios")).StatusCode);
                Assert.Contains(nameof(Rol.Administrador), (await conRol.ObtenerTokensAsync(factory)).Roles);
            }

            Assert.Equal(HttpStatusCode.OK, (await ActualizarRolesAsync(admin, id)).StatusCode);

            using var sinRol = await factory.IniciarSesionAsync(email);
            Assert.Equal(HttpStatusCode.Forbidden, (await sinRol.GetAsync("/api/usuarios")).StatusCode);
            Assert.DoesNotContain(nameof(Rol.Administrador), (await sinRol.ObtenerTokensAsync(factory)).Roles);
        }

        [Fact]
        public async Task Asignar_un_rol_a_una_cuenta_con_el_email_sin_confirmar_lo_asigna()
        {
            string email = TestApp.EmailUnico("sinconfirmar");
            int id = await factory.CrearCuentaAsync(email, emailConfirmado: false);
            var (admin, _, _) = await NuevoAdministradorAsync();
            using var _ = admin;

            Assert.Equal(HttpStatusCode.OK, (await ActualizarRolesAsync(admin, id, nameof(Rol.Administrador))).StatusCode);

            Assert.Equal([nameof(Rol.Administrador)], await RolesDeAsync(admin, email));
        }

        [Fact]
        public async Task Guardar_el_mismo_conjunto_no_cambia_nada_ni_falla()
        {
            string email = TestApp.EmailUnico("igual");
            int id = await factory.CrearCuentaAsync(email, roles: nameof(Rol.Administrador));
            var (admin, _, _) = await NuevoAdministradorAsync();
            using var _ = admin;

            var respuesta = await ActualizarRolesAsync(admin, id, nameof(Rol.Administrador));

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.Equal([nameof(Rol.Administrador)], await RolesDeAsync(admin, email));
        }

        [Fact]
        public async Task Un_administrador_no_puede_retirarse_su_propio_rol_Administrador()
        {
            var (admin, id, email) = await NuevoAdministradorAsync();
            using var _ = admin;

            var respuesta = await ActualizarRolesAsync(admin, id);

            Assert.Equal("RolAdministradorPropio", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
            Assert.Equal([nameof(Rol.Administrador)], await RolesDeAsync(admin, email));
        }

        [Fact]
        public async Task Un_administrador_puede_retirar_el_rol_Administrador_a_otro_administrador()
        {
            string email = TestApp.EmailUnico("otroadmin");
            int id = await factory.CrearCuentaAsync(email, roles: nameof(Rol.Administrador));
            var (admin, _, _) = await NuevoAdministradorAsync();
            using var _ = admin;

            Assert.Equal(HttpStatusCode.OK, (await ActualizarRolesAsync(admin, id)).StatusCode);

            Assert.Empty(await RolesDeAsync(admin, email));
        }

        [Fact]
        public async Task Un_rol_desconocido_se_rechaza_y_la_cuenta_conserva_sus_roles()
        {
            string email = TestApp.EmailUnico("desconocido");
            int id = await factory.CrearCuentaAsync(email, roles: nameof(Rol.Administrador));
            var (admin, _, _) = await NuevoAdministradorAsync();
            using var _ = admin;

            var respuesta = await ActualizarRolesAsync(admin, id, nameof(Rol.Administrador), "Director");

            Assert.Equal("RolDesconocido", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
            Assert.Equal([nameof(Rol.Administrador)], await RolesDeAsync(admin, email));
        }

        [Fact]
        public async Task Una_cuenta_inexistente_se_rechaza()
        {
            var (admin, _, _) = await NuevoAdministradorAsync();
            using var _ = admin;

            var respuesta = await ActualizarRolesAsync(admin, int.MaxValue, nameof(Rol.Administrador));

            Assert.Equal("UsuarioNoEncontrado", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
        }

        [Fact]
        public async Task Un_usuario_sin_rol_recibe_403_tambien_sobre_su_propia_cuenta()
        {
            string email = TestApp.EmailUnico("sinrol");
            int id = await factory.CrearCuentaAsync(email);
            using var cliente = await factory.IniciarSesionAsync(email);

            var respuesta = await ActualizarRolesAsync(cliente, id, nameof(Rol.Administrador));

            Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
            Assert.Null(respuesta.Headers.Location);
        }

        [Fact]
        public async Task Sin_autenticar_devuelve_401()
        {
            using var cliente = factory.CrearCliente();

            Assert.Equal(HttpStatusCode.Unauthorized, (await ActualizarRolesAsync(cliente, 1, nameof(Rol.Administrador))).StatusCode);
        }
    }
}
