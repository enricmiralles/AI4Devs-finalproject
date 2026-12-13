using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Shared;
using Tests.IrregularVerbs.IntegrationTests.Support;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Cuentas
{
    /// <summary>
    /// Restricción del nombre de usuario (E1 RF-07, RF-22; <c>NombreUsuario</c>): el correo es el nombre de usuario y no
    /// admite acentos ni otros caracteres especiales. El registro y el alta del Administrador lo rechazan con un mensaje propio.
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class CorreoConAcentosTests(IrregularVerbsWebFactory factory)
    {
        private static string CorreoConAcento() => $"josé-{Guid.NewGuid():N}@ejemplo.es";

        private async Task<bool> ExisteAsync(string email)
        {
            using var scope = factory.Services.CreateScope();

            return await scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>().FindByEmailAsync(email) is not null;
        }

        [Fact]
        public async Task El_registro_rechaza_un_correo_con_acentos()
        {
            string email = CorreoConAcento();
            using var cliente = factory.CrearCliente();

            var respuesta = await cliente.EnviarFormularioAsync("/Account/Register", new Dictionary<string, string>
            {
                ["Input.Email"] = email,
                ["Input.Password"] = TestApp.PasswordPorDefecto,
                ["Input.ConfirmPassword"] = TestApp.PasswordPorDefecto,
            });

            Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
            Assert.Contains("no puede tener acentos", WebUtility.HtmlDecode(await respuesta.Content.ReadAsStringAsync()));
            Assert.False(await ExisteAsync(email));
        }

        [Fact]
        public async Task El_alta_del_administrador_rechaza_un_correo_con_acentos()
        {
            string admin = TestApp.EmailUnico("admin-acentos");
            await factory.CrearCuentaAsync(admin, roles: nameof(Rol.Administrador));
            using var cliente = await factory.IniciarSesionAsync(admin);
            string email = CorreoConAcento();

            var respuesta = await cliente.PostAsJsonAsync("/api/usuarios", new CrearUsuarioRequest
            {
                Email = email,
                Nombre = "José",
                Apellidos = "Gil",
                Password = TestApp.PasswordPorDefecto,
                ConfirmarPassword = TestApp.PasswordPorDefecto,
            });

            Assert.Equal("UsuarioEmailConAcentos", (await respuesta.LeerPeticionInvalidaAsync()).CodigoError);
            Assert.False(await ExisteAsync(email));
        }
    }
}
