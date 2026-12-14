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
    /// E1.47: el Administrador edita los datos de una cuenta (<c>PUT /api/usuarios/{id}</c>). Las cuentas no se
    /// eliminan (E01-HU13 R9): ese endpoint ya no existe.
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
        public async Task Editar_cambia_nombre_y_apellidos_y_conserva_el_email()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("editar");
            int id = await factory.CrearCuentaAsync(email, nombre: "Ana");

            await (await admin.PutAsJsonAsync($"/api/usuarios/{id}", new EditarUsuarioRequest
            {
                Email = email,
                Nombre = "Anna",
                Apellidos = "Puig",
            })).LeerSinDatosAsync();

            var cuenta = await BuscarAsync(admin, email);
            Assert.NotNull(cuenta);
            Assert.Equal(("Anna Puig", "Anna", "Puig"), (cuenta.NombreCompleto, cuenta.Nombre, cuenta.Apellidos));

            // La persona sigue entrando con el mismo email y contraseña.
            using var cliente = factory.CrearCliente();
            Assert.True(await cliente.IntentarIniciarSesionAsync(email));
        }

        [Fact]
        public async Task Editar_rechaza_una_cuenta_inexistente()
        {
            using var admin = await NuevoAdministradorAsync();

            var inexistente = await admin.PutAsJsonAsync("/api/usuarios/999999999", new EditarUsuarioRequest { Email = "x@ejemplo.es", Nombre = "X", Apellidos = "Y" });
            Assert.Equal("UsuarioNoEncontrado", (await inexistente.LeerPeticionInvalidaAsync()).CodigoError);
        }

        [Fact]
        public async Task Solo_el_administrador_puede_editar()
        {
            string email = TestApp.EmailUnico("sin-rol");
            await factory.CrearCuentaAsync(email);
            using var persona = await factory.IniciarSesionAsync(email);
            int otra = await factory.CrearCuentaAsync(TestApp.EmailUnico("otra"));

            Assert.Equal(HttpStatusCode.Forbidden, (await persona.PutAsJsonAsync($"/api/usuarios/{otra}", new EditarUsuarioRequest { Email = "x@ejemplo.es", Nombre = "X", Apellidos = "Y" })).StatusCode);
        }

        // E01-HU13 CA11: no hay endpoint para eliminar una cuenta.
        [Fact]
        public async Task Eliminar_una_cuenta_ya_no_existe_en_la_api()
        {
            using var admin = await NuevoAdministradorAsync();
            string email = TestApp.EmailUnico("noeliminar");
            int id = await factory.CrearCuentaAsync(email);

            var respuesta = await admin.DeleteAsync($"/api/usuarios/{id}");

            Assert.True(respuesta.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.MethodNotAllowed);
            Assert.NotNull(await BuscarAsync(admin, email));
        }
    }
}
