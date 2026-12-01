using IrregularVerbs.Application.AdministracionUsuarios.Commands;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Shared.Exceptions;
using Microsoft.AspNetCore.Identity;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.UnitTests.Application.AdministracionUsuarios.Commands
{
    public class EditarUsuarioCommandTests
    {
        private readonly UserManager<UsuarioDominio> userManager = Substitute.For<UserManager<UsuarioDominio>>(
            Substitute.For<IUserStore<UsuarioDominio>>(), null, null, null, null, null, null, null, null);

        private readonly UsuarioDominio cuenta = new("ana@ejemplo.es", "ana@ejemplo.es", DateTime.UtcNow, "Ana", "Pérez", "") { Id = 5 };

        public EditarUsuarioCommandTests()
        {
            this.userManager.FindByIdAsync("5").Returns(this.cuenta);
            this.userManager.UpdateAsync(this.cuenta).Returns(IdentityResult.Success);
        }

        private Task Ejecutar(int id, EditarUsuarioRequest datos)
            => new EditarUsuarioCommandHandler(this.userManager).Handle(new EditarUsuarioCommand(id, datos), CancellationToken.None);

        private static void AssertClave(string clave, ValidationException ex)
        {
            Assert.Equal(clave, ex.Codigo);
            Assert.Equal(string.Empty, ex.Mensaje);
            Assert.Null(ex.InnerException);
        }

        [Fact]
        public async Task Guarda_nombre_apellidos_y_telefono()
        {
            await Ejecutar(5, new EditarUsuarioRequest { Nombre = " Anna ", Apellidos = " Puig ", Telefono = " 600 123 123 " });

            Assert.Equal(("Anna", "Puig", "600 123 123"), (this.cuenta.Nombre, this.cuenta.Apellidos, this.cuenta.PhoneNumber));
            Assert.Equal("ana@ejemplo.es", this.cuenta.Email);
            await this.userManager.Received(1).UpdateAsync(this.cuenta);
        }

        [Fact]
        public async Task Los_campos_vacios_quitan_apellidos_y_telefono()
        {
            this.cuenta.PhoneNumber = "600123123";

            await Ejecutar(5, new EditarUsuarioRequest { Nombre = "Ana", Apellidos = " ", Telefono = "" });

            Assert.Null(this.cuenta.Apellidos);
            Assert.Null(this.cuenta.PhoneNumber);
        }

        [Fact]
        public async Task Rechaza_un_telefono_no_valido_sin_guardar()
        {
            AssertClave("UsuarioTelefonoInvalido", await Assert.ThrowsAsync<ValidationException>(
                () => Ejecutar(5, new EditarUsuarioRequest { Nombre = "Ana", Telefono = "no es un teléfono" })));

            Assert.Equal("Ana", this.cuenta.Nombre);
            await this.userManager.DidNotReceive().UpdateAsync(Arg.Any<UsuarioDominio>());
        }

        [Fact]
        public async Task Rechaza_un_nombre_demasiado_largo()
        {
            AssertClave("UsuarioDatosLongitud", await Assert.ThrowsAsync<ValidationException>(
                () => Ejecutar(5, new EditarUsuarioRequest { Nombre = new string('a', 201) })));
        }

        [Fact]
        public async Task Una_cuenta_inexistente_es_UsuarioNoEncontrado()
        {
            AssertClave("UsuarioNoEncontrado", await Assert.ThrowsAsync<ValidationException>(
                () => Ejecutar(99, new EditarUsuarioRequest { Nombre = "X" })));
        }
    }
}
