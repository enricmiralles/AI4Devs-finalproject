using Microsoft.AspNetCore.Identity;
using IrregularVerbs.Application.Usuario.Auth.PasswordRecovery;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.UnitTests.Application.Usuario.Auth.PasswordRecovery
{
    /// <summary>E01-HU02 (R8, CA7): fijar una contraseña nueva con el enlace de recuperación levanta el bloqueo temporal.</summary>
    public class ResetPasswordHandlerTests
    {
        private const string Email = "laura@centro.org";

        private readonly UserManager<UsuarioDominio> userManager = Substitute.For<UserManager<UsuarioDominio>>(
            Substitute.For<IUserStore<UsuarioDominio>>(), null, null, null, null, null, null, null, null);

        private readonly UsuarioDominio cuenta = new() { Id = 7, Email = Email };

        public ResetPasswordHandlerTests()
        {
            this.userManager.FindByEmailAsync(Email).Returns(this.cuenta);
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
            Assert.Equal(["corta"], resultado.Errors);
            await this.userManager.DidNotReceive().SetLockoutEndDateAsync(Arg.Any<UsuarioDominio>(), Arg.Any<DateTimeOffset?>());
            await this.userManager.DidNotReceive().ResetAccessFailedCountAsync(Arg.Any<UsuarioDominio>());
        }

        [Fact]
        public async Task Una_cuenta_inexistente_no_revela_nada_ni_toca_ningun_bloqueo()
        {
            this.userManager.FindByEmailAsync("nadie@centro.org").Returns((UsuarioDominio?)null);

            var resultado = await Ejecutar("nadie@centro.org");

            Assert.False(resultado.UserFound);
            await this.userManager.DidNotReceive().SetLockoutEndDateAsync(Arg.Any<UsuarioDominio>(), Arg.Any<DateTimeOffset?>());
        }
    }
}
