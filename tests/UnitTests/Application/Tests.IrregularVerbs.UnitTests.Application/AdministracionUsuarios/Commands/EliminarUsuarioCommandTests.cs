using IrregularVerbs.Application.AdministracionUsuarios.Commands;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Domain.Usuario.Events;
using IrregularVerbs.Shared.Exceptions;
using Microsoft.AspNetCore.Identity;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.UnitTests.Application.AdministracionUsuarios.Commands
{
    public class EliminarUsuarioCommandTests
    {
        private const int IdPropio = 1;

        private readonly UserManager<UsuarioDominio> userManager = Substitute.For<UserManager<UsuarioDominio>>(
            Substitute.For<IUserStore<UsuarioDominio>>(), null, null, null, null, null, null, null, null);

        private readonly ICurrentUser currentUser = Substitute.For<ICurrentUser>();

        public EliminarUsuarioCommandTests()
        {
            this.currentUser.GetUserId(Arg.Any<CancellationToken>()).Returns(IdPropio);
            this.userManager.DeleteAsync(Arg.Any<UsuarioDominio>()).Returns(IdentityResult.Success);
        }

        private UsuarioDominio Cuenta(int id)
        {
            var cuenta = new UsuarioDominio($"cuenta{id}@ejemplo.es", $"cuenta{id}@ejemplo.es", DateTime.UtcNow, "", null, "") { Id = id };
            this.userManager.FindByIdAsync(id.ToString()).Returns(cuenta);

            return cuenta;
        }

        private Task Ejecutar(int id)
            => new EliminarUsuarioCommandHandler(this.userManager, this.currentUser).Handle(new EliminarUsuarioCommand(id), CancellationToken.None);

        [Fact]
        public async Task Borra_la_cuenta_y_registra_el_evento_de_borrado()
        {
            UsuarioDominio cuenta = Cuenta(2);

            await Ejecutar(2);

            Assert.IsType<UsuarioEliminadoEvent>(Assert.Single(cuenta.Events));
            await this.userManager.Received(1).DeleteAsync(cuenta);
        }

        [Fact]
        public async Task El_administrador_no_puede_eliminarse_a_si_mismo()
        {
            Cuenta(IdPropio);

            var ex = await Assert.ThrowsAsync<ValidationException>(() => Ejecutar(IdPropio));

            Assert.Equal("UsuarioNoPuedeEliminarseASiMismo", ex.Codigo);
            await this.userManager.DidNotReceive().DeleteAsync(Arg.Any<UsuarioDominio>());
        }

        [Fact]
        public async Task Una_cuenta_inexistente_es_UsuarioNoEncontrado()
        {
            var ex = await Assert.ThrowsAsync<ValidationException>(() => Ejecutar(99));

            Assert.Equal("UsuarioNoEncontrado", ex.Codigo);
        }
    }
}
