using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Usuario;
using IrregularVerbs.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace IrregularVerbs.Application.AdministracionUsuarios.Commands
{
    /// <summary>
    /// Reactiva una cuenta inactiva (E01-HU13): la persona vuelve a entrar con su contraseña y conserva sus datos. También
    /// levanta el bloqueo temporal que tuviera y pone a cero el recuento de intentos. Es idempotente.
    /// </summary>
    [AuthorizeActions(Rol.Administrador)]
    public class ReactivarUsuarioCommand : IRequest<Unit>
    {
        public ReactivarUsuarioCommand(int idUsuario)
        {
            this.IdUsuario = idUsuario;
        }

        public int IdUsuario { get; private set; }
    }

    public class ReactivarUsuarioCommandHandler : IRequestHandler<ReactivarUsuarioCommand, Unit>
    {
        private readonly UserManager<UsuarioDominio> userManager;

        public ReactivarUsuarioCommandHandler(UserManager<UsuarioDominio> userManager)
        {
            this.userManager = userManager;
        }

        public async Task<Unit> Handle(ReactivarUsuarioCommand request, CancellationToken cancellationToken)
        {
            UsuarioDominio cuenta = await CuentaAdministrada.ObtenerAsync(this.userManager, request.IdUsuario);

            cuenta.Reactivar();
            CuentaAdministrada.Comprobar(await this.userManager.UpdateAsync(cuenta));
            CuentaAdministrada.Comprobar(await LevantarBloqueo.AplicarAsync(this.userManager, cuenta));

            return Unit.Value;
        }
    }
}
