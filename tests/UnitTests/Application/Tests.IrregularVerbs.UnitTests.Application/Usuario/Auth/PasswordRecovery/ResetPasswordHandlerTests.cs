using Microsoft.AspNetCore.Identity;
using IrregularVerbs.Application.Usuario.Auth.PasswordRecovery;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.UnitTests.Application.Usuario.Auth.PasswordRecovery
{
    /// <summary>
    /// Fijar una contraseña nueva con el enlace de recuperación: levanta el bloqueo temporal (E01-HU02, R8, CA7) y quita la marca
    /// de cambio obligatorio (E01-HU04, RN3); un enlace que no vale no cambia nada (CA5, CA9).
    /// </summary>
    public class ResetPasswordHandlerTests
    {
        private const string Email = "laura@centro.org";

        private readonly UserManager<UsuarioDominio> userManager = Substitute.For<UserManager<UsuarioDominio>>(
            Substitute.For<IUserStore<UsuarioDominio>>(), null, null, null, null, null, null, null, null);

        private readonly UsuarioDominio cuenta = new() { Id = 7, Email = Email };

        public ResetPasswordHandlerTests()
        {
            this.userManager.FindByEmailAsync(Email).Returns(this.cuenta);
            this.userManager.VerifyUserTokenAsync(this.cuenta, Arg.Any<string>(), Arg.Any<string>(), "codigo").Returns(true);
            this.cuenta.ExigirCambioPassword();
            this.userManager.UpdateAsync(this.cuenta).Returns(IdentityResult.Success);
            this.userManager.SetLockoutEndDateAsync(this.cuenta, null).Returns(IdentityResult.Success);
            this.userManager.ResetAccessFailedCountAsync(this.cuenta).Returns(IdentityResult.Success);
        }

        private Task<ResetPasswordResult> Ejecutar(string email = Email) =>
            new ResetPasswordHandler(this.userManager).Handle(new ResetPasswordCommand(email, "codigo", "NuevaClave1"), CancellationToken.None);

        [Fact]
        public async Task Con_la_contrasena_nueva_correcta_levanta_el_bloqueo_y_reinicia_el_recuento()
        {
            this.userManager.ResetPasswordAsync(this.cuenta, "codigo", "NuevaClave1").Returns(IdentityResult.Success);

            var resultado = await Ejecutar();

            Assert.True(resultado.Succeeded);
            await this.userManager.Received(1).SetLockoutEndDateAsync(this.cuenta, null);
            await this.userManager.Received(1).ResetAccessFailedCountAsync(this.cuenta);
        }

        [Fact]
        public async Task Con_una_contrasena_rechazada_mantiene_el_bloqueo()
        {
            this.userManager.ResetPasswordAsync(this.cuenta, "codigo", "NuevaClave1")
                .Returns(IdentityResult.Failed(new IdentityError { Code = "PasswordTooShort", Description = "corta" }));

            var resultado = await Ejecutar();

            Assert.False(resultado.Succeeded);
            Assert.True(resultado.EnlaceValido);
            Assert.True(this.cuenta.DebeCambiarPassword);
            await this.userManager.DidNotReceive().RemoveAuthenticationTokenAsync(Arg.Any<UsuarioDominio>(), Arg.Any<string>(), Arg.Any<string>());
            Assert.Equal(["corta"], resultado.Errors);
            await this.userManager.DidNotReceive().SetLockoutEndDateAsync(Arg.Any<UsuarioDominio>(), Arg.Any<DateTimeOffset?>());
            await this.userManager.DidNotReceive().ResetAccessFailedCountAsync(Arg.Any<UsuarioDominio>());
        }

        [Fact]
        public async Task Una_cuenta_inexistente_no_revela_nada_ni_toca_ningun_bloqueo()
        {
            this.userManager.FindByEmailAsync("nadie@centro.org").Returns((UsuarioDominio?)null);

            var resultado = await Ejecutar("nadie@centro.org");

            Assert.False(resultado.EnlaceValido);
            await this.userManager.DidNotReceive().SetLockoutEndDateAsync(Arg.Any<UsuarioDominio>(), Arg.Any<DateTimeOffset?>());
        }

        [Fact]
        public async Task Un_enlace_que_no_vale_no_cambia_nada()
        {
            this.userManager.VerifyUserTokenAsync(this.cuenta, Arg.Any<string>(), Arg.Any<string>(), "codigo").Returns(false);

            var resultado = await Ejecutar();

            Assert.False(resultado.EnlaceValido);
            Assert.False(resultado.Succeeded);
            await this.userManager.DidNotReceiveWithAnyArgs().ResetPasswordAsync(default!, default!, default!);
            Assert.True(this.cuenta.DebeCambiarPassword);
        }

        [Fact]
        public async Task Con_la_contrasena_nueva_correcta_quita_la_marca_borra_el_registro_y_no_toca_Activa()
        {
            this.userManager.ResetPasswordAsync(this.cuenta, "codigo", "NuevaClave1").Returns(IdentityResult.Success);
            var activa = this.cuenta.Activa;

            var resultado = await Ejecutar();

            Assert.True(resultado.EnlaceValido);
            Assert.True(resultado.Succeeded);
            Assert.False(this.cuenta.DebeCambiarPassword);
            Assert.Equal(activa, this.cuenta.Activa);
            await this.userManager.Received(1).UpdateAsync(this.cuenta);
            await this.userManager.Received(1).RemoveAuthenticationTokenAsync(this.cuenta, Arg.Any<string>(), Arg.Any<string>());
        }
    }
}
