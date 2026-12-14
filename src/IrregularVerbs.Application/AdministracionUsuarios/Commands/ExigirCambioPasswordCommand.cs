using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace IrregularVerbs.Application.AdministracionUsuarios.Commands
{
    /// <summary>
    /// Exige a una cuenta cambiar su contraseña: en su próximo inicio de sesión con contraseña no entra hasta elegir una
    /// nueva. Renueva el sello de seguridad para cerrar sus sesiones abiertas. Solo tiene sentido con usuarios locales y si
    /// la cuenta tiene contraseña.
    /// </summary>
    [AuthorizeActions(Rol.Administrador)]
    public class ExigirCambioPasswordCommand : IRequest<Unit>
    {
        public ExigirCambioPasswordCommand(int idUsuario)
        {
            this.IdUsuario = idUsuario;
        }

        public int IdUsuario { get; private set; }
    }

    public class ExigirCambioPasswordCommandHandler : IRequestHandler<ExigirCambioPasswordCommand, Unit>
    {
        private readonly UserManager<UsuarioDominio> userManager;
        private readonly ICurrentUser currentUser;
        private readonly AutenticacionSettings autenticacionSettings;

        public ExigirCambioPasswordCommandHandler(UserManager<UsuarioDominio> userManager, ICurrentUser currentUser, IOptions<AutenticacionSettings> autenticacionSettings)
        {
            this.userManager = userManager;
            this.currentUser = currentUser;
            this.autenticacionSettings = autenticacionSettings.Value;
        }

        public async Task<Unit> Handle(ExigirCambioPasswordCommand request, CancellationToken cancellationToken)
        {
            // E01-HU15 RN6: el Administrador cambia su contraseña desde «Mi cuenta».
            await CuentaAdministrada.RechazarCuentaPropiaAsync(this.currentUser, request.IdUsuario, cancellationToken);

            UsuarioDominio cuenta = await CuentaAdministrada.ObtenerAsync(this.userManager, request.IdUsuario);

            if (!this.autenticacionSettings.LocalUsers || !await this.userManager.HasPasswordAsync(cuenta))
            {
                throw new ValidationException("UsuarioSinPasswordLocal", string.Empty, null);
            }

            cuenta.ExigirCambioPassword();
            CuentaAdministrada.Comprobar(await this.userManager.UpdateAsync(cuenta));
            CuentaAdministrada.Comprobar(await this.userManager.UpdateSecurityStampAsync(cuenta));

            return Unit.Value;
        }
    }
}
