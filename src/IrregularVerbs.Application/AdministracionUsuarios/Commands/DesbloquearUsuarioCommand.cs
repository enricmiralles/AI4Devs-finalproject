using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace IrregularVerbs.Application.AdministracionUsuarios.Commands
{
    /// <summary>
    /// Desbloquea una cuenta, tanto si la bloqueó el Administrador como si se bloqueó por intentos fallidos, y pone a cero
    /// el recuento de intentos.
    /// </summary>
    [AuthorizeActions(Rol.Administrador)]
    public class DesbloquearUsuarioCommand : IRequest<Unit>
    {
        public DesbloquearUsuarioCommand(int idUsuario)
        {
            this.IdUsuario = idUsuario;
        }

        public int IdUsuario { get; private set; }
    }

    public class DesbloquearUsuarioCommandHandler : IRequestHandler<DesbloquearUsuarioCommand, Unit>
    {
        private readonly UserManager<UsuarioDominio> userManager;

        public DesbloquearUsuarioCommandHandler(UserManager<UsuarioDominio> userManager)
        {
            this.userManager = userManager;
        }

        public async Task<Unit> Handle(DesbloquearUsuarioCommand request, CancellationToken cancellationToken)
        {
            UsuarioDominio cuenta = await CuentaAdministrada.ObtenerAsync(this.userManager, request.IdUsuario);

            CuentaAdministrada.Comprobar(await this.userManager.SetLockoutEndDateAsync(cuenta, null));
            CuentaAdministrada.Comprobar(await this.userManager.ResetAccessFailedCountAsync(cuenta));

            return Unit.Value;
        }
    }
}
