using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Shared;
using Tests.IrregularVerbs.IntegrationTests.Support;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Usuarios
{
    /// <summary>
    /// E1.47 / E1.50: el Administrador edita los datos personales de una cuenta (<c>PUT /api/usuarios/{id}</c>) y la elimina
    /// (<c>DELETE /api/usuarios/{id}</c>), como acción independiente del bloqueo.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class EdicionYBorradoUsuariosApiTests(IrregularVerbsWebFactory factory)
    {
        private async Task<HttpClient> NuevoAdministradorAsync()
        {
            string email = TestApp.EmailUnico("admin-edicion");
            await factory.CrearCuentaAsync(email, roles: nameof(Rol.Administrador));

            return await factory.IniciarSesionAsync(email);
        }

        private static async Task<UsuarioAdministracionDTO?> BuscarAsync(HttpClient admin, string email)
        {
            var datos = await (await admin.GetAsync("/api/usuarios")).LeerAsync<AdministracionUsuariosDTO>();

            return datos.Usuarios.SingleOrDefault(u => u.Email == email);
        }

        [Fact]
        public async Task Editar_cambia_nombre_apellidos_y_telefono_y_conserva_el_email()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("editar");
            int id = await factory.CrearCuentaAsync(email, nombre: "Ana");

            await (await admin.PutAsJsonAsync($"/api/usuarios/{id}", new EditarUsuarioRequest
            {
                Nombre = "Anna",
                Apellidos = "Puig",
                Telefono = "600123123",
            })).LeerSinDatosAsync();

            var cuenta = await BuscarAsync(admin, email);
            Assert.NotNull(cuenta);
            Assert.Equal(("Anna Puig", "Anna", "Puig", "600123123"), (cuenta.NombreCompleto, cuenta.Nombre, cuenta.Apellidos, cuenta.Telefono));

            // La persona sigue entrando con el mismo email y contraseña.
            using var cliente = factory.CrearCliente();
            Assert.True(await cliente.IntentarIniciarSesionAsync(email));
        }

        [Fact]
        public async Task Editar_rechaza_un_telefono_no_valido_o_una_cuenta_inexistente()
        {
            using var admin = await NuevoAdministradorAsync();
            int id = await factory.CrearCuentaAsync(TestApp.EmailUnico("editar-mal"));

            var telefono = await admin.PutAsJsonAsync($"/api/usuarios/{id}", new EditarUsuarioRequest { Nombre = "X", Telefono = "no es un teléfono" });
            Assert.Equal("UsuarioTelefonoInvalido", (await telefono.LeerPeticionInvalidaAsync()).CodigoError);

            var inexistente = await admin.PutAsJsonAsync("/api/usuarios/999999999", new EditarUsuarioRequest { Nombre = "X" });
            Assert.Equal("UsuarioNoEncontrado", (await inexistente.LeerPeticionInvalidaAsync()).CodigoError);
        }

        [Fact]
        public async Task Eliminar_borra_la_cuenta_y_sus_tokens_dejan_de_renovarse()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("eliminar");
            int id = await factory.CrearCuentaAsync(email);
            using var sesion = await factory.IniciarSesionAsync(email);
            TokensOidc tokens = await sesion.ObtenerTokensAsync(factory);

            await (await admin.DeleteAsync($"/api/usuarios/{id}")).LeerSinDatosAsync();

            Assert.Null(await BuscarAsync(admin, email));
            using (var scope = factory.Services.CreateScope())
            {
                Assert.Null(await scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>().FindByIdAsync(id.ToString()));
            }

            using var cliente = factory.CrearCliente();
            Assert.False(await cliente.IntentarIniciarSesionAsync(email));

            var renovacion = await cliente.PostAsync("/connect/token", new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "refresh_token",
                ["client_id"] = "irregularverbs-wasm",
                ["refresh_token"] = tokens.RefreshToken!,
            }));
            Assert.Equal(HttpStatusCode.BadRequest, renovacion.StatusCode);
        }

        [Fact]
        public async Task Eliminar_es_independiente_del_bloqueo()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("eliminar-bloqueada");
            int id = await factory.CrearCuentaAsync(email);

            await (await admin.PostAsync($"/api/usuarios/{id}/bloqueo", null)).LeerSinDatosAsync();
            Assert.True((await BuscarAsync(admin, email))!.Bloqueado);

            await (await admin.DeleteAsync($"/api/usuarios/{id}")).LeerSinDatosAsync();

            Assert.Null(await BuscarAsync(admin, email));
        }

        [Fact]
        public async Task El_administrador_no_puede_eliminarse_a_si_mismo()
        {
            using var admin = await NuevoAdministradorAsync();
            var propia = (await (await admin.GetAsync("/api/usuarios")).LeerAsync<AdministracionUsuariosDTO>()).Usuarios.Single(u => u.EsCuentaPropia);

            var respuesta = await admin.DeleteAsync($"/api/usuarios/{propia.IdUsuario}");

            Assert.Equal("UsuarioNoPuedeEliminarseASiMismo", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
        }

        [Fact]
        public async Task Solo_el_administrador_puede_editar_o_eliminar()
        {
            string email = TestApp.EmailUnico("sin-rol");
            await factory.CrearCuentaAsync(email);
            using var persona = await factory.IniciarSesionAsync(email);
            int otra = await factory.CrearCuentaAsync(TestApp.EmailUnico("otra"));

            Assert.Equal(HttpStatusCode.Forbidden, (await persona.PutAsJsonAsync($"/api/usuarios/{otra}", new EditarUsuarioRequest { Nombre = "X" })).StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, (await persona.DeleteAsync($"/api/usuarios/{otra}")).StatusCode);
        }
    }
}
