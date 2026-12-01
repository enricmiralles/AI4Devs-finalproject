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
    /// El Administrador elimina definitivamente una cuenta (independiente de bloquearla). Las entidades que la referencian
    /// por trazabilidad guardan su nombre de usuario como texto, sin clave foránea, así que no impiden el
    /// borrado. Un agregado con una relación real puede rechazarlo atendiendo <c>UsuarioEliminadoEvent</c>. El Administrador no
    /// puede eliminarse a sí mismo.
    /// </summary>
    [AuthorizeActions(Rol.Administrador)]
    public class EliminarUsuarioCommand : IRequest<Unit>
    {
        public EliminarUsuarioCommand(int idUsuario)
        {
            this.IdUsuario = idUsuario;
        }

        public int IdUsuario { get; private set; }
    }

    public class EliminarUsuarioCommandHandler : IRequestHandler<EliminarUsuarioCommand, Unit>
    {
        private readonly UserManager<UsuarioDominio> userManager;
        private readonly ICurrentUser currentUser;

        public EliminarUsuarioCommandHandler(UserManager<UsuarioDominio> userManager, ICurrentUser currentUser)
        {
            this.userManager = userManager;
            this.currentUser = currentUser;
        }

        public async Task<Unit> Handle(EliminarUsuarioCommand request, CancellationToken cancellationToken)
        {
            UsuarioDominio cuenta = await CuentaAdministrada.ObtenerAsync(this.userManager, request.IdUsuario);

            if (cuenta.Id == await this.currentUser.GetUserId(cancellationToken))
            {
                throw new ValidationException("UsuarioNoPuedeEliminarseASiMismo", string.Empty, null);
            }

            // Otros agregados pueden rechazar el borrado al guardar.
            cuenta.PrepararBorrado();

            CuentaAdministrada.Comprobar(await this.userManager.DeleteAsync(cuenta));

            return Unit.Value;
        }
    }
}
