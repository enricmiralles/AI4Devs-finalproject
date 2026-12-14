using IrregularVerbs.Application.AdministracionUsuarios.Commands;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Shared.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.UnitTests.Application.AdministracionUsuarios.Commands
{
    /// <summary>E01-HU15 (spec contrasena-de-cuentas-por-administrador): exigir el cambio de la contraseña.</summary>
    public class ExigirCambioPasswordCommandTests
    {
        private const int IdPropio = 1;
        private const int IdOtro = 2;

        private readonly UserManager<UsuarioDominio> userManager = Substitute.For<UserManager<UsuarioDominio>>(
            Substitute.For<IUserStore<UsuarioDominio>>(), null, null, null, null, null, null, null, null);

        private readonly ICurrentUser currentUser = Substitute.For<ICurrentUser>();
        private readonly UsuarioDominio cuenta = new("otra@ejemplo.es", "otra@ejemplo.es", DateTime.UtcNow, "Otra", null) { Id = IdOtro, EmailConfirmed = false };

        public ExigirCambioPasswordCommandTests()
        {
            this.currentUser.GetUserId(Arg.Any<CancellationToken>()).Returns(IdPropio);
            this.userManager.FindByIdAsync(IdOtro.ToString()).Returns(this.cuenta);
            this.userManager.HasPasswordAsync(this.cuenta).Returns(true);
            this.userManager.UpdateAsync(Arg.Any<UsuarioDominio>()).Returns(IdentityResult.Success);
            this.userManager.UpdateSecurityStampAsync(Arg.Any<UsuarioDominio>()).Returns(IdentityResult.Success);
        }

        private Task Ejecutar(int id, bool localUsers = true)
        {
            var settings = Options.Create(new AutenticacionSettings { LocalUsers = localUsers });

            return new ExigirCambioPasswordCommandHandler(this.userManager, this.currentUser, settings)
                .Handle(new ExigirCambioPasswordCommand(id), CancellationToken.None);
        }

        private static async Task AssertClave(string clave, Task accion)
        {
            var ex = await Assert.ThrowsAsync<ValidationException>(() => accion);
            Assert.Equal(clave, ex.Codigo);
            Assert.Equal(string.Empty, ex.Mensaje);
            Assert.Null(ex.InnerException);
        }

        // CA2, R2, R3
        [Fact]
        public async Task Pone_la_marca_sin_cambiar_la_contrasena_y_renueva_el_sello()
        {
            await Ejecutar(IdOtro);

            Assert.True(this.cuenta.DebeCambiarPassword);
            await this.userManager.Received(1).UpdateSecurityStampAsync(this.cuenta);
            await this.userManager.DidNotReceive().ResetPasswordAsync(Arg.Any<UsuarioDominio>(), Arg.Any<string>(), Arg.Any<string>());
            await this.userManager.DidNotReceive().AddPasswordAsync(Arg.Any<UsuarioDominio>(), Arg.Any<string>());
        }

        // R8: exigir el cambio no levanta el bloqueo temporal
        [Fact]
        public async Task No_levanta_el_bloqueo_temporal()
        {
            await Ejecutar(IdOtro);

            await this.userManager.DidNotReceive().SetLockoutEndDateAsync(Arg.Any<UsuarioDominio>(), Arg.Any<DateTimeOffset?>());
            await this.userManager.DidNotReceive().ResetAccessFailedCountAsync(Arg.Any<UsuarioDominio>());
        }

        // RN3, RN8: ni reactiva ni confirma el correo
        [Fact]
        public async Task No_cambia_la_situacion_de_la_cuenta_ni_confirma_el_correo()
        {
            this.cuenta.Desactivar();

            await Ejecutar(IdOtro);

            Assert.False(this.cuenta.Activa);
            Assert.False(this.cuenta.EmailConfirmed);
        }

        // CA8, RN6
        [Fact]
        public async Task La_cuenta_propia_se_rechaza_antes_que_nada()
        {
            await AssertClave("UsuarioNoPuedeGestionarSuCuenta", Ejecutar(IdPropio));

            await this.userManager.DidNotReceive().FindByIdAsync(Arg.Any<string>());
            await this.userManager.DidNotReceive().UpdateAsync(Arg.Any<UsuarioDominio>());
        }

        [Fact]
        public async Task Una_cuenta_sin_contrasena_o_sin_usuarios_locales_se_rechaza()
        {
            this.userManager.HasPasswordAsync(this.cuenta).Returns(false);
            await AssertClave("UsuarioSinPasswordLocal", Ejecutar(IdOtro));

            this.userManager.HasPasswordAsync(this.cuenta).Returns(true);
            await AssertClave("UsuarioSinPasswordLocal", Ejecutar(IdOtro, localUsers: false));
        }

        [Fact]
        public async Task Una_cuenta_inexistente_es_UsuarioNoEncontrado()
        {
            await AssertClave("UsuarioNoEncontrado", Ejecutar(99));
        }
    }
}
