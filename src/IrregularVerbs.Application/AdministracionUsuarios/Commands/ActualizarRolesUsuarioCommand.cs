using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Identity;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace IrregularVerbs.Application.AdministracionUsuarios.Commands
{
    /// <summary>
    /// Fija el conjunto de roles de una cuenta: asigna los que no tenía y retira los que ya no figuran. Todas las
    /// reglas se comprueban antes de escribir nada, así que un rechazo deja la cuenta como estaba. Si cambia algún
    /// rol se renueva el sello de seguridad: las sesiones de la cuenta se cierran (ver "Revocación de sesiones") y la
    /// persona tiene los roles nuevos al volver a entrar.
    /// </summary>
    [AuthorizeActions(Rol.Administrador)]
    public class ActualizarRolesUsuarioCommand : IRequest<RolesUsuarioDTO>
    {
        public ActualizarRolesUsuarioCommand(int idUsuario, IReadOnlyCollection<string> roles)
        {
            this.IdUsuario = idUsuario;
            this.Roles = roles;
        }

        public int IdUsuario { get; private set; }

        public IReadOnlyCollection<string> Roles { get; private set; }
    }

    public class ActualizarRolesUsuarioCommandHandler : IRequestHandler<ActualizarRolesUsuarioCommand, RolesUsuarioDTO>
    {
        private readonly UserManager<UsuarioDominio> userManager;
        private readonly ICurrentUser currentUser;

        public ActualizarRolesUsuarioCommandHandler(
            UserManager<UsuarioDominio> userManager,
            ICurrentUser currentUser)
        {
            this.userManager = userManager;
            this.currentUser = currentUser;
        }

        public async Task<RolesUsuarioDTO> Handle(ActualizarRolesUsuarioCommand request, CancellationToken cancellationToken)
        {
            UsuarioDominio cuenta = await CuentaAdministrada.ObtenerAsync(this.userManager, request.IdUsuario);

            // Cada rol pedido se lleva a su nombre canónico (sin distinguir mayúsculas); uno desconocido rechaza todo.
            List<string> deseados = RolesSolicitados.Normalizar(request.Roles);

            IList<string> actuales = await this.userManager.GetRolesAsync(cuenta);

            List<string> aAsignar = deseados.Where(r => !actuales.Contains(r, StringComparer.OrdinalIgnoreCase)).ToList();
            List<string> aRetirar = actuales.Where(r => !deseados.Contains(r, StringComparer.OrdinalIgnoreCase)).ToList();

            if (aRetirar.Contains(nameof(Rol.Administrador), StringComparer.OrdinalIgnoreCase)
                && cuenta.Id == await this.currentUser.GetUserId(cancellationToken))
            {
                throw new ValidationException("RolAdministradorPropio", string.Empty, null);
            }

            if (aRetirar.Count > 0)
            {
                CuentaAdministrada.Comprobar(await this.userManager.RemoveFromRolesAsync(cuenta, aRetirar));
            }

            if (aAsignar.Count > 0)
            {
                CuentaAdministrada.Comprobar(await this.userManager.AddToRolesAsync(cuenta, aAsignar));
            }

            // E01-HU09 R3: un cambio de roles cierra las sesiones de la cuenta; sin cambios no se toca nada.
            if (aRetirar.Count > 0 || aAsignar.Count > 0)
            {
                CuentaAdministrada.Comprobar(await this.userManager.UpdateSecurityStampAsync(cuenta));
            }

            return new RolesUsuarioDTO { Roles = deseados.OrderBy(r => r, StringComparer.Ordinal).ToList() };
        }
    }
}
