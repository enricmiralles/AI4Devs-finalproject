using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace IrregularVerbs.Application.AdministracionUsuarios.Commands
{
    /// <summary>
    /// El Administrador reenvía el correo de confirmación a una cuenta pendiente de confirmar su correo, sea nueva o por un
    /// cambio de correo (E01-HU14 R8). Renueva el sello de seguridad antes de generar el enlace, para que el anterior deje de
    /// valer (R12). No puede reenviarse la confirmación a sí mismo. «Pendiente» es que la instalación exija confirmar el correo
    /// y la cuenta no lo haya hecho, también si está inactiva.
    /// </summary>
    [AuthorizeActions(Rol.Administrador)]
    public class ReenviarConfirmacionCorreoUsuarioCommand : IRequest<Unit>
    {
        public ReenviarConfirmacionCorreoUsuarioCommand(int idUsuario)
        {
            this.IdUsuario = idUsuario;
        }

        public int IdUsuario { get; private set; }
    }

    public class ReenviarConfirmacionCorreoUsuarioCommandHandler : IRequestHandler<ReenviarConfirmacionCorreoUsuarioCommand, Unit>
    {
        private readonly UserManager<UsuarioDominio> userManager;
        private readonly ICurrentUser currentUser;
        private readonly AutenticacionSettings autenticacionSettings;
        private readonly IEmailSender<UsuarioDominio> emailSender;
        private readonly IDireccionPublica direccionPublica;
        private readonly TimeProvider timeProvider;
        private readonly ILogger<ReenviarConfirmacionCorreoUsuarioCommandHandler> logger;

        public ReenviarConfirmacionCorreoUsuarioCommandHandler(
            UserManager<UsuarioDominio> userManager,
            ICurrentUser currentUser,
            IOptions<AutenticacionSettings> autenticacionSettings,
            IEmailSender<UsuarioDominio> emailSender,
            IDireccionPublica direccionPublica,
            TimeProvider timeProvider,
            ILogger<ReenviarConfirmacionCorreoUsuarioCommandHandler> logger)
        {
            this.userManager = userManager;
            this.currentUser = currentUser;
            this.autenticacionSettings = autenticacionSettings.Value;
            this.emailSender = emailSender;
            this.direccionPublica = direccionPublica;
            this.timeProvider = timeProvider;
            this.logger = logger;
        }

        public async Task<Unit> Handle(ReenviarConfirmacionCorreoUsuarioCommand request, CancellationToken cancellationToken)
        {
            if (request.IdUsuario == await this.currentUser.GetUserId(cancellationToken))
            {
                throw new ValidationException("UsuarioNoPuedeGestionarSuCuenta", string.Empty, null);
            }

            UsuarioDominio cuenta = await CuentaAdministrada.ObtenerAsync(this.userManager, request.IdUsuario);

            if (!this.autenticacionSettings.ExigeConfirmarEmail || cuenta.EmailConfirmed)
            {
                throw new ValidationException("UsuarioCorreoNoPendiente", string.Empty, null);
            }

            // Un enlace nuevo con otro sello: el del correo anterior deja de valer. Si el envío falla, el rollback lo deshace.
            CuentaAdministrada.Comprobar(await this.userManager.UpdateSecurityStampAsync(cuenta));

            string email = cuenta.Email ?? string.Empty;
            await CorreoCuenta.EnviarConfirmacionAsync(this.userManager, this.emailSender, this.direccionPublica, this.logger, this.timeProvider, cuenta, email);

            return Unit.Value;
        }
    }
}
