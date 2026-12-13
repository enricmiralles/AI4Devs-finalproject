using IrregularVerbs.Application.AdministracionUsuarios.Commands;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Shared.Exceptions;
using Microsoft.AspNetCore.Identity;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.UnitTests.Application.AdministracionUsuarios.Commands
{
    public class DesactivarUsuarioCommandTests
    {
        private const int IdPropio = 1;

        private readonly UserManager<UsuarioDominio> userManager = Substitute.For<UserManager<UsuarioDominio>>(
            Substitute.For<IUserStore<UsuarioDominio>>(), null, null, null, null, null, null, null, null);

        private readonly ICurrentUser currentUser = Substitute.For<ICurrentUser>();

        public DesactivarUsuarioCommandTests()
        {
            this.currentUser.GetUserId(Arg.Any<CancellationToken>()).Returns(IdPropio);
            this.userManager.UpdateAsync(Arg.Any<UsuarioDominio>()).Returns(IdentityResult.Success);
        }

        private UsuarioDominio Cuenta(int id)
        {
            var cuenta = new UsuarioDominio($"cuenta{id}@ejemplo.es", $"cuenta{id}@ejemplo.es", DateTime.UtcNow, "", null) { Id = id };
            this.userManager.FindByIdAsync(id.ToString()).Returns(cuenta);

            return cuenta;
        }

        private Task Ejecutar(int id)
            => new DesactivarUsuarioCommandHandler(this.userManager, this.currentUser).Handle(new DesactivarUsuarioCommand(id), CancellationToken.None);

        [Fact]
        public async Task Desactiva_otra_cuenta_sin_renovar_el_sello()
        {
            UsuarioDominio cuenta = Cuenta(2);

            await Ejecutar(2);

            Assert.False(cuenta.Activa);
            await this.userManager.Received(1).UpdateAsync(cuenta);
            await this.userManager.DidNotReceive().UpdateSecurityStampAsync(Arg.Any<UsuarioDominio>());
        }

        [Fact]
        public async Task Puede_desactivar_la_cuenta_de_otro_administrador()
        {
            UsuarioDominio otroAdministrador = Cuenta(3);
            this.userManager.IsInRoleAsync(otroAdministrador, "Administrador").Returns(true);

            await Ejecutar(3);

            Assert.False(otroAdministrador.Activa);
        }

        [Fact]
        public async Task No_puede_desactivar_su_propia_cuenta()
        {
            UsuarioDominio cuenta = Cuenta(IdPropio);

            var ex = await Assert.ThrowsAsync<ValidationException>(() => Ejecutar(IdPropio));

            Assert.Equal("UsuarioNoPuedeDesactivarseASiMismo", ex.Codigo);
            Assert.True(cuenta.Activa);
            await this.userManager.DidNotReceive().UpdateAsync(Arg.Any<UsuarioDominio>());
        }

        [Fact]
        public async Task Una_cuenta_inexistente_es_UsuarioNoEncontrado()
        {
            var ex = await Assert.ThrowsAsync<ValidationException>(() => Ejecutar(99));

            Assert.Equal("UsuarioNoEncontrado", ex.Codigo);
        }

        [Fact]
        public async Task Desactivar_una_cuenta_ya_inactiva_no_da_error()
        {
            UsuarioDominio cuenta = Cuenta(2);
            cuenta.Desactivar();

            await Ejecutar(2);

            Assert.False(cuenta.Activa);
        }
    }
}
