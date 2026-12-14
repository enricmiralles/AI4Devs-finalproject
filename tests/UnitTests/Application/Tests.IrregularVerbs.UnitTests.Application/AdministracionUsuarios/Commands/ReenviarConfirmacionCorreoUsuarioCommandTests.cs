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
    /// <summary>E01-HU14 R8, R11, R12: reenvío de la confirmación del correo por el Administrador.</summary>
    public class ReenviarConfirmacionCorreoUsuarioCommandTests
    {
        private readonly UserManager<UsuarioDominio> userManager = Substitute.For<UserManager<UsuarioDominio>>(
            Substitute.For<IUserStore<UsuarioDominio>>(), null, null, null, null, null, null, null, null);

        private readonly ICurrentUser currentUser = Substitute.For<ICurrentUser>();
        private readonly IEmailSender<UsuarioDominio> emailSender = Substitute.For<IEmailSender<UsuarioDominio>>();
        private readonly IDireccionPublica direccionPublica = Substitute.For<IDireccionPublica>();
        private readonly UsuarioDominio cuenta = new("ana@ejemplo.es", "ana@ejemplo.es", DateTime.UtcNow, "Ana", "Pérez") { Id = 5, EmailConfirmed = false };

        public ReenviarConfirmacionCorreoUsuarioCommandTests()
        {
            this.currentUser.GetUserId(Arg.Any<CancellationToken>()).Returns(1);
            this.direccionPublica.Base.Returns("https://plataforma.example");
            this.userManager.FindByIdAsync("5").Returns(this.cuenta);
            this.userManager.UpdateSecurityStampAsync(this.cuenta).Returns(IdentityResult.Success);
            this.userManager.GenerateEmailConfirmationTokenAsync(this.cuenta).Returns("codigo");
        }

        private Task Ejecutar(int id, bool exigeConfirmar = true)
        {
            var settings = Options.Create(new AutenticacionSettings { LocalUsers = true, ConfirmarEmail = new ConfirmarEmailSettings { RequiereConfirmarEmail = exigeConfirmar } });

            return new ReenviarConfirmacionCorreoUsuarioCommandHandler(this.userManager, this.currentUser, settings, this.emailSender,
                    this.direccionPublica, TimeProvider.System, Substitute.For<ILogger<ReenviarConfirmacionCorreoUsuarioCommandHandler>>())
                .Handle(new ReenviarConfirmacionCorreoUsuarioCommand(id), CancellationToken.None);
        }

        private static async Task AssertClave(string clave, Task accion)
        {
            var ex = await Assert.ThrowsAsync<ValidationException>(() => accion);
            Assert.Equal(clave, ex.Codigo);
            Assert.Equal(string.Empty, ex.Mensaje);
            Assert.Null(ex.InnerException);
        }

        // CA10
        [Fact]
        public async Task Reenvia_a_una_cuenta_pendiente_con_un_sello_nuevo()
        {
            await Ejecutar(5);

            await this.userManager.Received(1).UpdateSecurityStampAsync(this.cuenta);
            await this.emailSender.Received(1).SendConfirmationLinkAsync(this.cuenta, "ana@ejemplo.es", Arg.Any<string>());
        }

        // R8: también una cuenta inactiva y sin confirmar.
        [Fact]
        public async Task Reenvia_tambien_a_una_cuenta_inactiva()
        {
            this.cuenta.Desactivar();

            await Ejecutar(5);

            await this.emailSender.Received(1).SendConfirmationLinkAsync(this.cuenta, "ana@ejemplo.es", Arg.Any<string>());
        }

        [Fact]
        public async Task Rechaza_una_cuenta_con_el_correo_confirmado()
        {
            this.cuenta.EmailConfirmed = true;

            await AssertClave("UsuarioCorreoNoPendiente", Ejecutar(5));

            await this.emailSender.DidNotReceiveWithAnyArgs().SendConfirmationLinkAsync(default!, default!, default!);
        }

        [Fact]
        public async Task Rechaza_si_la_instalacion_no_exige_confirmar_el_correo()
        {
            await AssertClave("UsuarioCorreoNoPendiente", Ejecutar(5, exigeConfirmar: false));
        }

        // RN6
        [Fact]
        public async Task Rechaza_la_cuenta_propia()
        {
            this.currentUser.GetUserId(Arg.Any<CancellationToken>()).Returns(5);

            await AssertClave("UsuarioNoPuedeGestionarSuCuenta", Ejecutar(5));
        }

        [Fact]
        public async Task Una_cuenta_inexistente_es_UsuarioNoEncontrado()
        {
            await AssertClave("UsuarioNoEncontrado", Ejecutar(99));
        }

        // R11
        [Fact]
        public async Task Si_el_envio_falla_da_UsuarioCorreoNoEnviado()
        {
            this.emailSender.SendConfirmationLinkAsync(Arg.Any<UsuarioDominio>(), Arg.Any<string>(), Arg.Any<string>())
                .Returns(Task.FromException(new InvalidOperationException("smtp")));

            await AssertClave("UsuarioCorreoNoEnviado", Ejecutar(5));
        }
    }
}
