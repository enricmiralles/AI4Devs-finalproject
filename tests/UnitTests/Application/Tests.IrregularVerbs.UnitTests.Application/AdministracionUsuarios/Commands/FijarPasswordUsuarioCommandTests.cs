using IrregularVerbs.Application.AdministracionUsuarios.Commands;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Shared.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.UnitTests.Application.AdministracionUsuarios.Commands
{
    /// <summary>E01-HU15 (spec contrasena-de-cuentas-por-administrador): fijar una contraseña nueva a mano.</summary>
    public class FijarPasswordUsuarioCommandTests
    {
        private const int IdPropio = 1;
        private const int IdOtro = 2;

        private readonly UserManager<UsuarioDominio> userManager = Substitute.For<UserManager<UsuarioDominio>>(
            Substitute.For<IUserStore<UsuarioDominio>>(), null, null, null, null, null, null, null, null);

        private readonly ICurrentUser currentUser = Substitute.For<ICurrentUser>();
        private readonly UsuarioDominio cuenta = new("otra@ejemplo.es", "otra@ejemplo.es", DateTime.UtcNow, "Otra", null) { Id = IdOtro, EmailConfirmed = false };

        public FijarPasswordUsuarioCommandTests()
        {
            this.currentUser.GetUserId(Arg.Any<CancellationToken>()).Returns(IdPropio);
            this.userManager.FindByIdAsync(IdOtro.ToString()).Returns(this.cuenta);
            this.userManager.HasPasswordAsync(this.cuenta).Returns(true);
            this.userManager.GeneratePasswordResetTokenAsync(this.cuenta).Returns("token");
            this.userManager.ResetPasswordAsync(this.cuenta, "token", Arg.Any<string>()).Returns(IdentityResult.Success);
            this.userManager.AddPasswordAsync(this.cuenta, Arg.Any<string>()).Returns(IdentityResult.Success);
            this.userManager.UpdateAsync(Arg.Any<UsuarioDominio>()).Returns(IdentityResult.Success);
            this.userManager.UpdateSecurityStampAsync(Arg.Any<UsuarioDominio>()).Returns(IdentityResult.Success);
            this.userManager.SetLockoutEndDateAsync(Arg.Any<UsuarioDominio>(), Arg.Any<DateTimeOffset?>()).Returns(IdentityResult.Success);
            this.userManager.ResetAccessFailedCountAsync(Arg.Any<UsuarioDominio>()).Returns(IdentityResult.Success);
        }

        private Task Ejecutar(int id, string? password, bool exigirCambio = true, bool localUsers = true)
        {
            var settings = Options.Create(new AutenticacionSettings { LocalUsers = localUsers });
            var datos = new FijarPasswordUsuarioRequest { Password = password!, ExigirCambio = exigirCambio };

            return new FijarPasswordUsuarioCommandHandler(this.userManager, this.currentUser, settings)
                .Handle(new FijarPasswordUsuarioCommand(id, datos), CancellationToken.None);
        }

        private static async Task AssertClave(string clave, Task accion)
        {
            var ex = await Assert.ThrowsAsync<ValidationException>(() => accion);
            Assert.Equal(clave, ex.Codigo);
            Assert.Equal(string.Empty, ex.Mensaje);
            Assert.Null(ex.InnerException);
        }

        private async Task AssertSinEscrituras()
        {
            await this.userManager.DidNotReceive().ResetPasswordAsync(Arg.Any<UsuarioDominio>(), Arg.Any<string>(), Arg.Any<string>());
            await this.userManager.DidNotReceive().AddPasswordAsync(Arg.Any<UsuarioDominio>(), Arg.Any<string>());
            await this.userManager.DidNotReceive().UpdateAsync(Arg.Any<UsuarioDominio>());
        }

        // CA6
        [Fact]
        public async Task Fija_la_contrasena_y_exige_cambiarla_cuando_se_elige()
        {
            await Ejecutar(IdOtro, "nueva1", exigirCambio: true);

            await this.userManager.Received(1).ResetPasswordAsync(this.cuenta, "token", "nueva1");
            Assert.True(this.cuenta.DebeCambiarPassword);
            await this.userManager.Received(1).UpdateSecurityStampAsync(this.cuenta);
        }

        // R7: sin cambio obligatorio quita una marca anterior
        [Fact]
        public async Task Sin_exigir_el_cambio_quita_la_marca_que_tuviera()
        {
            this.cuenta.ExigirCambioPassword();

            await Ejecutar(IdOtro, "nueva1", exigirCambio: false);

            Assert.False(this.cuenta.DebeCambiarPassword);
        }

        // R7, RN4: la cuenta sin contraseña recibe la nueva
        [Fact]
        public async Task Una_cuenta_sin_contrasena_recibe_la_nueva()
        {
            this.userManager.HasPasswordAsync(this.cuenta).Returns(false);

            await Ejecutar(IdOtro, "nueva1");

            await this.userManager.Received(1).AddPasswordAsync(this.cuenta, "nueva1");
            await this.userManager.DidNotReceive().ResetPasswordAsync(Arg.Any<UsuarioDominio>(), Arg.Any<string>(), Arg.Any<string>());
        }

        // R8, CA9
        [Fact]
        public async Task Levanta_el_bloqueo_temporal_y_el_recuento_de_intentos()
        {
            await Ejecutar(IdOtro, "nueva1");

            await this.userManager.Received(1).SetLockoutEndDateAsync(this.cuenta, null);
            await this.userManager.Received(1).ResetAccessFailedCountAsync(this.cuenta);
        }

        // RN3, RN8: no cambia la situación ni confirma el correo
        [Fact]
        public async Task No_reactiva_una_cuenta_inactiva_ni_confirma_el_correo()
        {
            this.cuenta.Desactivar();

            await Ejecutar(IdOtro, "nueva1");

            Assert.False(this.cuenta.Activa);
            Assert.False(this.cuenta.EmailConfirmed);
        }

        // CA7, RN5
        [Theory]
        [InlineData("12345")]
        [InlineData("a")]
        public async Task Una_contrasena_de_menos_de_6_caracteres_se_rechaza_sin_cambiar_nada(string password)
        {
            await AssertClave("UsuarioPasswordLongitud", Ejecutar(IdOtro, password));

            await this.AssertSinEscrituras();
        }

        [Fact]
        public async Task Una_contrasena_de_mas_de_100_caracteres_se_rechaza()
        {
            await AssertClave("UsuarioPasswordLongitud", Ejecutar(IdOtro, new string('a', 101)));
            await this.AssertSinEscrituras();
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        public async Task Sin_contrasena_se_rechaza(string? password)
        {
            await AssertClave("UsuarioPasswordObligatoria", Ejecutar(IdOtro, password));
            await this.AssertSinEscrituras();
        }

        // RN5: solo se exige la longitud
        [Fact]
        public async Task Solo_se_exige_la_longitud_minima()
        {
            await Ejecutar(IdOtro, "aaaaaa");

            await this.userManager.Received(1).ResetPasswordAsync(this.cuenta, "token", "aaaaaa");
        }

        // CA8, RN6
        [Fact]
        public async Task La_cuenta_propia_se_rechaza_antes_que_nada()
        {
            await AssertClave("UsuarioNoPuedeGestionarSuCuenta", Ejecutar(IdPropio, "12"));

            await this.AssertSinEscrituras();
            await this.userManager.DidNotReceive().FindByIdAsync(Arg.Any<string>());
        }

        [Fact]
        public async Task Sin_usuarios_locales_se_rechaza()
        {
            await AssertClave("UsuarioSinPasswordLocal", Ejecutar(IdOtro, "nueva1", localUsers: false));
            await this.AssertSinEscrituras();
        }

        [Fact]
        public async Task Una_cuenta_inexistente_es_UsuarioNoEncontrado()
        {
            await AssertClave("UsuarioNoEncontrado", Ejecutar(99, "nueva1"));
        }

        [Fact]
        public async Task El_fallo_de_Identity_se_traduce_a_UsuarioNoActualizado()
        {
            this.userManager.ResetPasswordAsync(this.cuenta, "token", Arg.Any<string>())
                .Returns(IdentityResult.Failed(new IdentityError { Code = "X", Description = "No se pudo" }));

            var ex = await Assert.ThrowsAsync<ValidationException>(() => Ejecutar(IdOtro, "nueva1"));

            Assert.Equal("UsuarioNoActualizado", ex.Codigo);
        }
    }
}
