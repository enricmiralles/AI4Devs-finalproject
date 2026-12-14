using IrregularVerbs.Application.AdministracionUsuarios.Commands;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using Microsoft.AspNetCore.Identity;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.UnitTests.Application.AdministracionUsuarios.Commands
{
    public class DesactivarUsuarioCommandTests
    {
        private const int IdPropio = 1;
        private const int IdOtroAdministrador = 3;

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

        private void EsAdministrador(UsuarioDominio cuenta, params UsuarioDominio[] administradores)
        {
            this.userManager.IsInRoleAsync(cuenta, nameof(Rol.Administrador)).Returns(true);
            this.userManager.GetUsersInRoleAsync(nameof(Rol.Administrador)).Returns(administradores.Prepend(cuenta).ToList());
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
            // Quien actúa es el otro administrador activo que queda (E01-HU13 RN5).
            this.EsAdministrador(otroAdministrador, new UsuarioDominio { Id = IdPropio });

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

        // ---- Siempre queda un administrador activo (E01-HU13 RN5) ----

        // CA12: el único otro administrador está inactivo
        [Fact]
        public async Task Desactivar_al_unico_administrador_activo_se_rechaza_sin_escribir()
        {
            UsuarioDominio cuenta = Cuenta(2);
            var inactivo = new UsuarioDominio { Id = IdOtroAdministrador };
            inactivo.Desactivar();
            this.EsAdministrador(cuenta, inactivo);

            var ex = await Assert.ThrowsAsync<ValidationException>(() => Ejecutar(2));

            Assert.Equal("SinAdministradorActivo", ex.Codigo);
            Assert.True(cuenta.Activa);
            await this.userManager.DidNotReceive().UpdateAsync(Arg.Any<UsuarioDominio>());
        }

        [Fact]
        public async Task Desactivar_a_un_administrador_cuando_hay_otro_activo_se_permite()
        {
            UsuarioDominio cuenta = Cuenta(2);
            this.EsAdministrador(cuenta, new UsuarioDominio { Id = IdOtroAdministrador });

            await Ejecutar(2);

            Assert.False(cuenta.Activa);
            await this.userManager.Received(1).UpdateAsync(cuenta);
        }

        [Fact]
        public async Task Desactivar_una_cuenta_que_no_es_administradora_no_consulta_los_administradores()
        {
            UsuarioDominio cuenta = Cuenta(2);

            await Ejecutar(2);

            Assert.False(cuenta.Activa);
            await this.userManager.DidNotReceive().GetUsersInRoleAsync(Arg.Any<string>());
        }

        [Fact]
        public async Task Desactivar_una_cuenta_ya_inactiva_no_comprueba_nada()
        {
            UsuarioDominio cuenta = Cuenta(2);
            cuenta.Desactivar();
            this.EsAdministrador(cuenta);

            await Ejecutar(2);

            await this.userManager.DidNotReceive().GetUsersInRoleAsync(Arg.Any<string>());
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
