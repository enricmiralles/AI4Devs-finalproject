using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using IrregularVerbs.Application.Usuario.Auth.ManageExternalLogins;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.UnitTests.Application.Usuario.Auth.ManageExternalLogins
{
    /// <summary>E1 RF-14: vincular un proveedor externo cierra solo su cookie externa, no la sesión de la aplicación.</summary>
    public class LinkExternalLoginCallbackCommandTests
    {
        private readonly UserManager<UsuarioDominio> userManager = Substitute.For<UserManager<UsuarioDominio>>(
            Substitute.For<IUserStore<UsuarioDominio>>(), null, null, null, null, null, null, null, null);

        private readonly IAuthenticationService autenticacion = Substitute.For<IAuthenticationService>();

        private readonly SignInManager<UsuarioDominio> signInManager;

        private readonly UsuarioDominio cuenta = new() { Id = 7, Email = "persona@ejemplo.es" };

        public LinkExternalLoginCallbackCommandTests()
        {
            var contexto = new DefaultHttpContext
            {
                RequestServices = new ServiceCollection().AddSingleton(this.autenticacion).BuildServiceProvider(),
            };

            this.signInManager = Substitute.For<SignInManager<UsuarioDominio>>(
                this.userManager,
                new HttpContextAccessor { HttpContext = contexto },
                Substitute.For<IUserClaimsPrincipalFactory<UsuarioDominio>>(),
                Options.Create(new IdentityOptions()),
                Substitute.For<ILogger<SignInManager<UsuarioDominio>>>(),
                Substitute.For<IAuthenticationSchemeProvider>(),
                Substitute.For<IUserConfirmation<UsuarioDominio>>());

            this.userManager.GetUserAsync(Arg.Any<ClaimsPrincipal>()).Returns(this.cuenta);
            this.userManager.GetUserIdAsync(this.cuenta).Returns("7");
            this.signInManager.GetExternalLoginInfoAsync("7")
                .Returns(new ExternalLoginInfo(new ClaimsPrincipal(), "Microsoft", "clave-externa", "Microsoft"));
        }

        private Task<LinkExternalLoginResult> Ejecutar() => new LinkExternalLoginCallbackHandler(this.userManager, this.signInManager)
            .Handle(new LinkExternalLoginCallbackCommand(new ClaimsPrincipal()), CancellationToken.None);

        [Fact]
        public async Task Al_vincular_solo_se_cierra_la_cookie_externa()
        {
            this.userManager.AddLoginAsync(this.cuenta, Arg.Any<UserLoginInfo>()).Returns(IdentityResult.Success);

            LinkExternalLoginResult resultado = await Ejecutar();

            Assert.True(resultado.Succeeded);
            await this.autenticacion.Received(1).SignOutAsync(Arg.Any<HttpContext>(), IdentityConstants.ExternalScheme, Arg.Any<AuthenticationProperties?>());
            await this.autenticacion.DidNotReceive().SignOutAsync(Arg.Any<HttpContext>(), IdentityConstants.ApplicationScheme, Arg.Any<AuthenticationProperties?>());
            await this.signInManager.DidNotReceive().SignOutAsync();
        }

        [Fact]
        public async Task Si_no_se_puede_vincular_no_se_cierra_nada()
        {
            this.userManager.AddLoginAsync(this.cuenta, Arg.Any<UserLoginInfo>()).Returns(IdentityResult.Failed());

            LinkExternalLoginResult resultado = await Ejecutar();

            Assert.False(resultado.Succeeded);
            await this.autenticacion.DidNotReceive().SignOutAsync(Arg.Any<HttpContext>(), Arg.Any<string?>(), Arg.Any<AuthenticationProperties?>());
        }
    }
}
