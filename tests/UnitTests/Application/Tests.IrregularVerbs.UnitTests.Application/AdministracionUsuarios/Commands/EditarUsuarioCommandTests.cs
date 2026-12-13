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

        private readonly UsuarioDominio cuenta = new("ana@ejemplo.es", "ana@ejemplo.es", DateTime.UtcNow, "Ana", "Pérez") { Id = 5 };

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
        public async Task Guarda_nombre_y_apellidos()
        {
            await Ejecutar(5, new EditarUsuarioRequest { Nombre = " Anna ", Apellidos = " Puig " });

            Assert.Equal(("Anna", "Puig"), (this.cuenta.Nombre, this.cuenta.Apellidos));
            Assert.Equal("ana@ejemplo.es", this.cuenta.Email);
            await this.userManager.Received(1).UpdateAsync(this.cuenta);
        }

        [Fact]
        public async Task Los_apellidos_vacios_se_quitan()
        {
            await Ejecutar(5, new EditarUsuarioRequest { Nombre = "Ana", Apellidos = " " });

            Assert.Null(this.cuenta.Apellidos);
        }

        // E01-HU05 R6: la edición no toca el teléfono, que la plataforma no guarda.
        [Fact]
        public async Task La_edicion_no_guarda_ningun_telefono()
        {
            await Ejecutar(5, new EditarUsuarioRequest { Nombre = "Ana" });

            Assert.Null(this.cuenta.PhoneNumber);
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
