using System.Security.Claims;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using IrregularVerbs.Application.Usuario.Auth.Login;
using IrregularVerbs.Application.Usuario.Auth.Registration;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.UnitTests.Application.Usuario.Auth.Login
{
    /// <summary>
    /// E2 RF-08 (hallazgo 10): una identidad externa sin vincular solo se vincula a la cuenta con su email si el proveedor
    /// ha verificado ese email (<c>email_verified</c> en Google, <c>xms_edov</c> en Microsoft).
    /// </summary>
    public class ExternalLoginSignInCommandTests
    {
        private const string Email = "persona@ejemplo.es";

        private readonly UserManager<UsuarioDominio> userManager = Substitute.For<UserManager<UsuarioDominio>>(
            Substitute.For<IUserStore<UsuarioDominio>>(), null, null, null, null, null, null, null, null);

        private readonly SignInManager<UsuarioDominio> signInManager;

        private readonly UsuarioDominio cuenta = new() { Id = 7, Email = Email };

        public ExternalLoginSignInCommandTests()
        {
            this.signInManager = Substitute.For<SignInManager<UsuarioDominio>>(
                this.userManager,
                new HttpContextAccessor { HttpContext = new DefaultHttpContext() },
                Substitute.For<IUserClaimsPrincipalFactory<UsuarioDominio>>(),
                Options.Create(new IdentityOptions()),
                Substitute.For<ILogger<SignInManager<UsuarioDominio>>>(),
                Substitute.For<Microsoft.AspNetCore.Authentication.IAuthenticationSchemeProvider>(),
                Substitute.For<IUserConfirmation<UsuarioDominio>>());

            // La identidad externa todavía no está vinculada a ninguna cuenta.
            this.signInManager.ExternalLoginSignInAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<bool>(), Arg.Any<bool>())
                .Returns(SignInResult.Failed);
            this.userManager.FindByEmailAsync(Email).Returns(this.cuenta);
            this.userManager.AddLoginAsync(this.cuenta, Arg.Any<UserLoginInfo>()).Returns(IdentityResult.Success);
        }

        private void IdentidadExterna(string proveedor, params (string Tipo, string Valor)[] claims)
        {
            var principal = new ClaimsPrincipal(new ClaimsIdentity(
                claims.Select(c => new Claim(c.Tipo, c.Valor)).Append(new Claim(ClaimTypes.Email, Email)), "ExternalLogin"));
            this.signInManager.GetExternalLoginInfoAsync().Returns(new ExternalLoginInfo(principal, proveedor, "clave-externa", proveedor));
        }

        private Task<ExternalLoginSignInResult> Ejecutar(string proveedor) => new ExternalLoginSignInHandler(
                this.signInManager, this.userManager, new TokenCorreoSinConfirmar(new EphemeralDataProtectionProvider()))
            .Handle(new ExternalLoginSignInCommand(proveedor, "clave-externa"), CancellationToken.None);

        [Theory]
        [InlineData("Google")]
        [InlineData("Microsoft")]
        public async Task Sin_el_email_verificado_no_se_vincula_a_la_cuenta_existente(string proveedor)
        {
            IdentidadExterna(proveedor);

            ExternalLoginSignInResult resultado = await Ejecutar(proveedor);

            Assert.False(resultado.Succeeded);
            Assert.True(resultado.CorreoNoVerificado);
            await this.userManager.DidNotReceive().AddLoginAsync(Arg.Any<UsuarioDominio>(), Arg.Any<UserLoginInfo>());
        }

        [Theory]
        [InlineData("Google", "email_verified")]
        [InlineData("Microsoft", "xms_edov")]
        public async Task Con_el_email_verificado_se_vincula_a_la_cuenta_existente(string proveedor, string claimVerificado)
        {
            IdentidadExterna(proveedor, (claimVerificado, "true"));

            ExternalLoginSignInResult resultado = await Ejecutar(proveedor);

            Assert.False(resultado.CorreoNoVerificado);
            await this.userManager.Received(1).AddLoginAsync(this.cuenta, Arg.Any<UserLoginInfo>());
        }
    }
}
