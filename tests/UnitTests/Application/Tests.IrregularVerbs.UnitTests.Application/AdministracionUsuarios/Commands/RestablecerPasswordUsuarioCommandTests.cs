using IrregularVerbs.Application.AdministracionUsuarios;
using IrregularVerbs.Application.AdministracionUsuarios.Commands;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Shared.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.UnitTests.Application.AdministracionUsuarios.Commands
{
    /// <summary>E01-HU15 (spec contrasena-de-cuentas-por-administrador): restablecer la contraseña con una temporal por correo.</summary>
    public class RestablecerPasswordUsuarioCommandTests
    {
        private const int IdPropio = 1;
        private const int IdOtro = 2;

        private readonly UserManager<UsuarioDominio> userManager = Substitute.For<UserManager<UsuarioDominio>>(
            Substitute.For<IUserStore<UsuarioDominio>>(), null, null, null, null, null, null, null, null);

        private readonly ICurrentUser currentUser = Substitute.For<ICurrentUser>();
        private readonly ICorreoCredenciales correo = Substitute.For<ICorreoCredenciales>();
        private readonly UsuarioDominio cuenta = new("otra@ejemplo.es", "otra@ejemplo.es", DateTime.UtcNow, "Otra", null) { Id = IdOtro, EmailConfirmed = false };

        public RestablecerPasswordUsuarioCommandTests()
        {
            this.currentUser.GetUserId(Arg.Any<CancellationToken>()).Returns(IdPropio);
            this.correo.Disponible.Returns(true);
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

        private Task Ejecutar(int id, bool localUsers = true)
        {
            var settings = Options.Create(new AutenticacionSettings { LocalUsers = localUsers });
            var generador = new GeneradorPassword(Options.Create(new IdentityOptions()));

            return new RestablecerPasswordUsuarioCommandHandler(this.userManager, this.currentUser, settings, generador, this.correo, Substitute.For<ILogger<RestablecerPasswordUsuarioCommandHandler>>())
                .Handle(new RestablecerPasswordUsuarioCommand(id), CancellationToken.None);
        }

        private static async Task AssertClave(string clave, Task accion)
        {
            var ex = await Assert.ThrowsAsync<ValidationException>(() => accion);
            Assert.Equal(clave, ex.Codigo);
            Assert.Equal(string.Empty, ex.Mensaje);
            Assert.Null(ex.InnerException);
        }

        // CA1, RN2, R4
        [Fact]
        public async Task Fija_una_temporal_la_envia_por_correo_y_exige_cambiarla()
        {
            string? enviada = null;
            this.correo.When(c => c.EnviarPasswordRestablecidaAsync("otra@ejemplo.es", Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>()))
                .Do(llamada => enviada = llamada.ArgAt<string>(2));

            await Ejecutar(IdOtro);

            Assert.NotNull(enviada);
            await this.userManager.Received(1).ResetPasswordAsync(this.cuenta, "token", enviada!);
            Assert.True(this.cuenta.DebeCambiarPassword);
            await this.userManager.Received(1).UpdateSecurityStampAsync(this.cuenta);
        }

        // RN8, CA11
        [Fact]
        public async Task Confirma_el_correo_de_una_cuenta_pendiente()
        {
            Assert.False(this.cuenta.EmailConfirmed);

            await Ejecutar(IdOtro);

            Assert.True(this.cuenta.EmailConfirmed);
        }

        // R8, CA9
        [Fact]
        public async Task Levanta_el_bloqueo_temporal_y_el_recuento_de_intentos()
        {
            await Ejecutar(IdOtro);

            await this.userManager.Received(1).SetLockoutEndDateAsync(this.cuenta, null);
            await this.userManager.Received(1).ResetAccessFailedCountAsync(this.cuenta);
        }

        // RN3: una cuenta inactiva sigue inactiva
        [Fact]
        public async Task No_reactiva_una_cuenta_inactiva()
        {
            this.cuenta.Desactivar();

            await Ejecutar(IdOtro);

            Assert.False(this.cuenta.Activa);
        }

        // RN1
        [Fact]
        public async Task Sin_proveedor_de_correo_se_rechaza()
        {
            this.correo.Disponible.Returns(false);

            await AssertClave("UsuarioEnvioCorreoNoDisponible", Ejecutar(IdOtro));

            await this.userManager.DidNotReceive().ResetPasswordAsync(Arg.Any<UsuarioDominio>(), Arg.Any<string>(), Arg.Any<string>());
        }

        // CA8, RN6
        [Fact]
        public async Task La_cuenta_propia_se_rechaza_antes_que_nada()
        {
            await AssertClave("UsuarioNoPuedeGestionarSuCuenta", Ejecutar(IdPropio));

            await this.userManager.DidNotReceive().FindByIdAsync(Arg.Any<string>());
            await this.correo.DidNotReceive().EnviarPasswordRestablecidaAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Sin_usuarios_locales_se_rechaza()
        {
            await AssertClave("UsuarioSinPasswordLocal", Ejecutar(IdOtro, localUsers: false));
        }

        [Fact]
        public async Task Una_cuenta_inexistente_es_UsuarioNoEncontrado()
        {
            await AssertClave("UsuarioNoEncontrado", Ejecutar(99));
        }

        // R9, CA10: el envío va dentro de la transacción; si falla, el error sale traducido a una clave y la transacción
        // deshace el cambio de la contraseña
        [Fact]
        public async Task Si_el_correo_no_se_puede_enviar_lanza_un_error_entendible_para_que_la_transaccion_lo_deshaga()
        {
            this.correo.EnviarPasswordRestablecidaAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
                .Returns(Task.FromException(new InvalidOperationException("SMTP caído")));

            await AssertClave("UsuarioPasswordCorreoNoEnviado", Ejecutar(IdOtro));
        }
    }
}
