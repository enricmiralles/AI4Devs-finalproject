using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using IrregularVerbs.Application.Usuario.Auth.ManagePassword;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.UnitTests.Application.Usuario.Auth.ManagePassword
{
    /// <summary>E01-HU05: cambio de contraseña desde «Mi cuenta» (R2, RN5).</summary>
    public class ChangePasswordHandlerTests
    {
        private readonly UserManager<UsuarioDominio> userManager = Substitute.For<UserManager<UsuarioDominio>>(
            Substitute.For<IUserStore<UsuarioDominio>>(), null, null, null, null, null, null, null, null);

        private readonly SignInManager<UsuarioDominio> signInManager;
        private readonly UsuarioDominio cuenta = new() { Id = 7, UserName = "laura@centro.org" };
        private readonly ClaimsPrincipal principal = new(new ClaimsIdentity());

        public ChangePasswordHandlerTests()
        {
            this.signInManager = Substitute.For<SignInManager<UsuarioDominio>>(
                this.userManager,
                new HttpContextAccessor { HttpContext = new DefaultHttpContext() },
                Substitute.For<IUserClaimsPrincipalFactory<UsuarioDominio>>(),
                Options.Create(new IdentityOptions()),
                Substitute.For<ILogger<SignInManager<UsuarioDominio>>>(),
                Substitute.For<Microsoft.AspNetCore.Authentication.IAuthenticationSchemeProvider>(),
                Substitute.For<IUserConfirmation<UsuarioDominio>>());

            this.userManager.GetUserAsync(this.principal).Returns(this.cuenta);
            this.userManager.ChangePasswordAsync(this.cuenta, "Actual1", "NuevaClave1").Returns(IdentityResult.Success);
            this.userManager.UpdateAsync(this.cuenta).Returns(IdentityResult.Success);
        }

        private Task<ChangePasswordResult> Cambiar(string actual = "Actual1", string nueva = "NuevaClave1") =>
            new ChangePasswordHandler(this.userManager, this.signInManager)
                .Handle(new ChangePasswordCommand(this.principal, actual, nueva), CancellationToken.None);

        [Fact]
        public async Task Un_cambio_correcto_quita_la_marca_y_refresca_la_sesion()
        {
            this.cuenta.ExigirCambioPassword();

            var resultado = await this.Cambiar();

            Assert.True(resultado.Succeeded);
            Assert.False(this.cuenta.DebeCambiarPassword);
            await this.userManager.Received(1).UpdateAsync(this.cuenta);
            await this.signInManager.Received(1).RefreshSignInAsync(this.cuenta);
        }

        [Fact]
        public async Task Un_cambio_correcto_sin_marca_refresca_la_sesion_sin_actualizar_la_cuenta()
        {
            var resultado = await this.Cambiar();

            Assert.True(resultado.Succeeded);
            await this.userManager.DidNotReceive().UpdateAsync(Arg.Any<UsuarioDominio>());
            await this.signInManager.Received(1).RefreshSignInAsync(this.cuenta);
        }

        // CA3
        [Fact]
        public async Task Una_contrasena_actual_incorrecta_no_toca_la_marca_ni_la_sesion()
        {
            this.cuenta.ExigirCambioPassword();
            this.userManager.ChangePasswordAsync(this.cuenta, "Mala", "NuevaClave1")
                .Returns(IdentityResult.Failed(new IdentityError { Description = "incorrecta" }));

            var resultado = await this.Cambiar("Mala");

            Assert.True(resultado.UserFound);
            Assert.False(resultado.Succeeded);
            Assert.True(this.cuenta.DebeCambiarPassword);
            await this.userManager.DidNotReceive().UpdateAsync(Arg.Any<UsuarioDominio>());
            await this.signInManager.DidNotReceive().RefreshSignInAsync(Arg.Any<UsuarioDominio>());
        }

        [Fact]
        public async Task Sin_cuenta_devuelve_UserFound_false()
        {
            this.userManager.GetUserAsync(this.principal).Returns((UsuarioDominio?)null);

            var resultado = await this.Cambiar();

            Assert.False(resultado.UserFound);
            await this.userManager.DidNotReceive().ChangePasswordAsync(Arg.Any<UsuarioDominio>(), Arg.Any<string>(), Arg.Any<string>());
        }
    }
}
