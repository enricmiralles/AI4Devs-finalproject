using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using IrregularVerbs.Application.Usuario.Auth.ManagePassword;
using IrregularVerbs.Application.Usuario.Auth.Registration;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.UnitTests.Application.Usuario.Auth.ManagePassword
{
    /// <summary>E01-HU03: cambio obligatorio de contraseña (R3, R4, R5) y rechazo de cuentas que ya no pueden entrar.</summary>
    public class CambiarPasswordObligatorioHandlerTests
    {
        private readonly UserManager<UsuarioDominio> userManager = Substitute.For<UserManager<UsuarioDominio>>(
            Substitute.For<IUserStore<UsuarioDominio>>(), null, null, null, null, null, null, null, null);

        private readonly SignInManager<UsuarioDominio> signInManager;
        private readonly TokenCambioPassword token = new(new EphemeralDataProtectionProvider());
        private readonly UsuarioDominio cuenta = new() { Id = 7, UserName = "laura@centro.org" };

        public CambiarPasswordObligatorioHandlerTests()
        {
            this.signInManager = Substitute.For<SignInManager<UsuarioDominio>>(
                this.userManager,
                new HttpContextAccessor { HttpContext = new DefaultHttpContext() },
                Substitute.For<IUserClaimsPrincipalFactory<UsuarioDominio>>(),
                Options.Create(new IdentityOptions()),
                Substitute.For<ILogger<SignInManager<UsuarioDominio>>>(),
                Substitute.For<Microsoft.AspNetCore.Authentication.IAuthenticationSchemeProvider>(),
                Substitute.For<IUserConfirmation<UsuarioDominio>>());

            this.cuenta.ExigirCambioPassword();
            this.userManager.FindByIdAsync("7").Returns(this.cuenta);
            this.userManager.GeneratePasswordResetTokenAsync(this.cuenta).Returns("codigo");
            this.signInManager.CanSignInAsync(this.cuenta).Returns(true);
            this.userManager.ResetPasswordAsync(this.cuenta, "codigo", "NuevaClave1").Returns(IdentityResult.Success);
            this.signInManager.PasswordSignInAsync(this.cuenta, "NuevaClave1", false, false).Returns(SignInResult.Success);
        }

        private string Token => this.token.Emitir("7");

        private Task<CambiarPasswordObligatorioResult> Cambiar(string? token = null, string password = "NuevaClave1") =>
            new CambiarPasswordObligatorioHandler(this.userManager, this.signInManager, this.token)
                .Handle(new CambiarPasswordObligatorioCommand(token ?? this.Token, password, false), CancellationToken.None);

        private Task<bool> Validar(string? token = null) =>
            new ValidarTokenCambioPasswordHandler(this.userManager, this.signInManager, this.token)
                .Handle(new ValidarTokenCambioPasswordQuery(token ?? this.Token), CancellationToken.None);

        [Fact]
        public async Task Un_cambio_correcto_quita_la_marca_e_inicia_la_sesion()
        {
            var resultado = await this.Cambiar();

            Assert.True(resultado.Succeeded);
            Assert.False(this.cuenta.DebeCambiarPassword);
            await this.signInManager.Received(1).PasswordSignInAsync(this.cuenta, "NuevaClave1", false, false);
        }

        // R3: no se exige que sea distinta de la actual.
        [Fact]
        public async Task Repetir_la_contrasena_actual_se_acepta_y_quita_la_marca()
        {
            this.userManager.CheckPasswordAsync(this.cuenta, "NuevaClave1").Returns(true);

            var resultado = await this.Cambiar();

            Assert.True(resultado.Succeeded);
            Assert.False(this.cuenta.DebeCambiarPassword);
        }

        // CA3
        [Fact]
        public async Task Una_contrasena_rechazada_por_Identity_conserva_la_marca()
        {
            this.userManager.ResetPasswordAsync(this.cuenta, "codigo", "corta")
                .Returns(IdentityResult.Failed(new IdentityError { Description = "corta" }));

            var resultado = await this.Cambiar(password: "corta");

            Assert.True(resultado.TokenValido);
            Assert.False(resultado.Succeeded);
            Assert.Equal(["corta"], resultado.Errores);
            Assert.True(this.cuenta.DebeCambiarPassword);
        }

        [Fact]
        public async Task Un_token_no_valido_no_cambia_nada()
        {
            var resultado = await this.Cambiar(token: "falso");

            Assert.False(resultado.TokenValido);
            Assert.False(await this.Validar("falso"));
            await this.userManager.DidNotReceiveWithAnyArgs().ResetPasswordAsync(default!, default!, default!);
        }

        // R5
        [Fact]
        public async Task Una_cuenta_sin_la_marca_no_tiene_nada_que_cambiar()
        {
            this.cuenta.PasswordCambiada();

            Assert.False((await this.Cambiar()).TokenValido);
            Assert.False(await this.Validar());
        }

        [Fact]
        public async Task Una_cuenta_que_no_puede_entrar_no_cambia_la_contrasena()
        {
            this.signInManager.CanSignInAsync(this.cuenta).Returns(false);

            var resultado = await this.Cambiar();

            Assert.False(resultado.TokenValido);
            Assert.False(await this.Validar());
            Assert.True(this.cuenta.DebeCambiarPassword);
            await this.userManager.DidNotReceiveWithAnyArgs().ResetPasswordAsync(default!, default!, default!);
        }

        [Fact]
        public async Task Una_cuenta_bloqueada_no_cambia_la_contrasena()
        {
            this.userManager.IsLockedOutAsync(this.cuenta).Returns(true);

            Assert.False((await this.Cambiar()).TokenValido);
            Assert.False(await this.Validar());
            await this.userManager.DidNotReceiveWithAnyArgs().ResetPasswordAsync(default!, default!, default!);
        }

        [Fact]
        public async Task Una_cuenta_que_puede_entrar_y_tiene_la_marca_ve_el_formulario()
        {
            Assert.True(await this.Validar());
        }
    }
}
