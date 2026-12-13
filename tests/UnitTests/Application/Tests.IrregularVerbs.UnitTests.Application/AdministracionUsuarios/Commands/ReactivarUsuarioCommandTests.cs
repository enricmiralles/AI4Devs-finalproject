using IrregularVerbs.Application.AdministracionUsuarios.Commands;
using IrregularVerbs.Shared.Exceptions;
using Microsoft.AspNetCore.Identity;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.UnitTests.Application.AdministracionUsuarios.Commands
{
    public class ReactivarUsuarioCommandTests
    {
        private readonly UserManager<UsuarioDominio> userManager = Substitute.For<UserManager<UsuarioDominio>>(
            Substitute.For<IUserStore<UsuarioDominio>>(), null, null, null, null, null, null, null, null);

        public ReactivarUsuarioCommandTests()
        {
            this.userManager.UpdateAsync(Arg.Any<UsuarioDominio>()).Returns(IdentityResult.Success);
            this.userManager.SetLockoutEndDateAsync(Arg.Any<UsuarioDominio>(), Arg.Any<DateTimeOffset?>()).Returns(IdentityResult.Success);
            this.userManager.ResetAccessFailedCountAsync(Arg.Any<UsuarioDominio>()).Returns(IdentityResult.Success);
        }

        private UsuarioDominio Cuenta(int id)
        {
            var cuenta = new UsuarioDominio($"cuenta{id}@ejemplo.es", $"cuenta{id}@ejemplo.es", DateTime.UtcNow, "", null) { Id = id };
            this.userManager.FindByIdAsync(id.ToString()).Returns(cuenta);

            return cuenta;
        }

        private Task Ejecutar(int id)
            => new ReactivarUsuarioCommandHandler(this.userManager).Handle(new ReactivarUsuarioCommand(id), CancellationToken.None);

        [Fact]
        public async Task Reactiva_la_cuenta_y_levanta_el_bloqueo_y_el_recuento()
        {
            UsuarioDominio cuenta = Cuenta(2);
            cuenta.Desactivar();

            await Ejecutar(2);

            Assert.True(cuenta.Activa);
            await this.userManager.Received(1).UpdateAsync(cuenta);
            await this.userManager.Received(1).SetLockoutEndDateAsync(cuenta, null);
            await this.userManager.Received(1).ResetAccessFailedCountAsync(cuenta);
        }

        [Fact]
        public async Task Una_cuenta_inexistente_es_UsuarioNoEncontrado()
        {
            var ex = await Assert.ThrowsAsync<ValidationException>(() => Ejecutar(99));

            Assert.Equal("UsuarioNoEncontrado", ex.Codigo);
        }
    }
}
