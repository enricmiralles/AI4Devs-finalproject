using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Identity;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace IrregularVerbs.Application.AdministracionUsuarios.Commands
{
    /// <summary>
    /// Bloquea una cuenta de forma indefinida, hasta que el Administrador la desbloquee. Renueva el sello de seguridad para
    /// que sus sesiones abiertas dejen de valer: sus refresh tokens al instante y su cookie en la siguiente revalidación
    /// (1 minuto). El Administrador no puede bloquearse a sí mismo.
    /// </summary>
    [AuthorizeActions(Rol.Administrador)]
    public class BloquearUsuarioCommand : IRequest<Unit>
    {
        public BloquearUsuarioCommand(int idUsuario)
        {
            this.IdUsuario = idUsuario;
        }

        public int IdUsuario { get; private set; }
    }

    public class BloquearUsuarioCommandHandler : IRequestHandler<BloquearUsuarioCommand, Unit>
    {
        private readonly UserManager<UsuarioDominio> userManager;
        private readonly ICurrentUser currentUser;

        public BloquearUsuarioCommandHandler(UserManager<UsuarioDominio> userManager, ICurrentUser currentUser)
        {
            this.userManager = userManager;
            this.currentUser = currentUser;
        }

        public async Task<Unit> Handle(BloquearUsuarioCommand request, CancellationToken cancellationToken)
        {
            UsuarioDominio cuenta = await CuentaAdministrada.ObtenerAsync(this.userManager, request.IdUsuario);

            if (cuenta.Id == await this.currentUser.GetUserId(cancellationToken))
            {
                throw new ValidationException("UsuarioNoPuedeBloquearseASiMismo", string.Empty, null);
            }

            CuentaAdministrada.Comprobar(await this.userManager.SetLockoutEnabledAsync(cuenta, true));
            CuentaAdministrada.Comprobar(await this.userManager.SetLockoutEndDateAsync(cuenta, DateTimeOffset.MaxValue));
            CuentaAdministrada.Comprobar(await this.userManager.UpdateSecurityStampAsync(cuenta));

            return Unit.Value;
        }
    }
}
