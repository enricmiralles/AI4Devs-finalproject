using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Usuario.Auth.PasswordRecovery;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.UnitTests.Application.Usuario.Auth.PasswordRecovery
{
    /// <summary>E01-HU04: pedir el enlace de recuperación (R3, R4, R9, RN5, RN6).</summary>
    public class ForgotPasswordHandlerTests
    {
        private const string Email = "laura@centro.org";
        private const string Sello = "sello-1";

        private readonly UserManager<UsuarioDominio> userManager = Substitute.For<UserManager<UsuarioDominio>>(
            Substitute.For<IUserStore<UsuarioDominio>>(), null, null, null, null, null, null, null, null);

        private readonly IEmailSender<UsuarioDominio> emailSender = Substitute.For<IEmailSender<UsuarioDominio>>();
        private readonly IDireccionPublica direccion = Substitute.For<IDireccionPublica>();
        private readonly TimeProvider reloj = Substitute.For<TimeProvider>();
        private readonly UsuarioDominio cuenta = new() { Id = 7, Email = Email };
        private DateTimeOffset ahora = new(2026, 12, 13, 10, 0, 0, TimeSpan.Zero);
        private string? tokenGuardado;

        public ForgotPasswordHandlerTests()
        {
            this.direccion.Base.Returns("https://app.ejemplo.es");
            this.reloj.GetUtcNow().Returns(_ => this.ahora);
            this.userManager.FindByEmailAsync(Email).Returns(this.cuenta);
            this.userManager.GetSecurityStampAsync(this.cuenta).Returns(Sello);
            this.userManager.GeneratePasswordResetTokenAsync(this.cuenta).Returns("token");
            this.userManager.GetAuthenticationTokenAsync(this.cuenta, Arg.Any<string>(), Arg.Any<string>()).Returns(_ => this.tokenGuardado);
            this.userManager.SetAuthenticationTokenAsync(this.cuenta, Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>())
                .Returns(llamada =>
                {
                    this.tokenGuardado = llamada.ArgAt<string>(3);
                    return IdentityResult.Success;
                });
        }

        private Task<ForgotPasswordResult> Ejecutar(string email = Email) =>
            new ForgotPasswordHandler(
                this.userManager,
                this.emailSender,
                this.direccion,
                Options.Create(new AutenticacionSettings()),
                this.reloj).Handle(new ForgotPasswordCommand(email), CancellationToken.None);

        [Fact]
        public async Task Una_cuenta_inexistente_no_envia_ni_registra_nada()
        {
            this.userManager.FindByEmailAsync("nadie@centro.org").Returns((UsuarioDominio?)null);

            var resultado = await Ejecutar("nadie@centro.org");

            Assert.False(resultado.EnlaceVigente);
            await this.emailSender.DidNotReceiveWithAnyArgs().SendPasswordResetLinkAsync(default!, default!, default!);
            await this.userManager.DidNotReceiveWithAnyArgs().SetAuthenticationTokenAsync(default!, default!, default!, default!);
        }

        [Fact]
        public async Task Una_cuenta_pendiente_de_confirmar_el_correo_no_recibe_nada()
        {
            this.userManager.Options.SignIn.RequireConfirmedAccount = true;
            this.userManager.IsEmailConfirmedAsync(this.cuenta).Returns(false);

            var resultado = await Ejecutar();

            Assert.False(resultado.EnlaceVigente);
            await this.emailSender.DidNotReceiveWithAnyArgs().SendPasswordResetLinkAsync(default!, default!, default!);
            await this.userManager.DidNotReceiveWithAnyArgs().SetAuthenticationTokenAsync(default!, default!, default!, default!);
        }

        [Fact]
        public async Task Con_cuenta_envia_el_enlace_con_la_direccion_publica_y_registra_el_envio()
        {
            var resultado = await Ejecutar();

            Assert.False(resultado.EnlaceVigente);
            await this.emailSender.Received(1).SendPasswordResetLinkAsync(
                this.cuenta, Email, Arg.Is<string>(url => url.StartsWith("https://app.ejemplo.es/Account/ResetPassword?code=")));
            Assert.NotNull(this.tokenGuardado);
        }

        [Fact]
        public async Task Con_un_enlace_vigente_no_envia_otro()
        {
            await Ejecutar();
            this.emailSender.ClearReceivedCalls();
            this.ahora = this.ahora.AddMinutes(10);

            var resultado = await Ejecutar();

            Assert.True(resultado.EnlaceVigente);
            await this.emailSender.DidNotReceiveWithAnyArgs().SendPasswordResetLinkAsync(default!, default!, default!);
        }

        [Fact]
        public async Task Con_el_enlace_anterior_caducado_envia_otro()
        {
            await Ejecutar();
            this.emailSender.ClearReceivedCalls();
            this.ahora = this.ahora.AddMinutes(31);

            var resultado = await Ejecutar();

            Assert.False(resultado.EnlaceVigente);
            await this.emailSender.ReceivedWithAnyArgs(1).SendPasswordResetLinkAsync(default!, default!, default!);
        }

        [Fact]
        public async Task Con_el_sello_cambiado_el_enlace_anterior_ya_no_esta_vigente_y_envia_otro()
        {
            await Ejecutar();
            this.emailSender.ClearReceivedCalls();
            this.userManager.GetSecurityStampAsync(this.cuenta).Returns("sello-2");

            var resultado = await Ejecutar();

            Assert.False(resultado.EnlaceVigente);
            await this.emailSender.ReceivedWithAnyArgs(1).SendPasswordResetLinkAsync(default!, default!, default!);
        }

        [Fact]
        public async Task Si_el_envio_falla_no_queda_registrado_como_vigente()
        {
            this.emailSender.SendPasswordResetLinkAsync(this.cuenta, Email, Arg.Any<string>())
                .Returns(Task.FromException(new InvalidOperationException("SMTP caído")));

            await Assert.ThrowsAsync<InvalidOperationException>(() => Ejecutar());

            Assert.Null(this.tokenGuardado);
        }
    }
}
