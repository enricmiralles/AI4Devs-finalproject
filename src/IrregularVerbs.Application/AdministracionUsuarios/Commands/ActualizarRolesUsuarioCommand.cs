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
    /// reglas se comprueban antes de escribir nada, así que un rechazo deja la cuenta como estaba. Los cambios se
    /// aplican en el siguiente inicio de sesión o renovación de token de la persona.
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
        private static readonly IReadOnlyList<string> RolesConocidos = RolesPlataforma.Todos;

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
            var deseados = new List<string>();

            foreach (string rol in request.Roles ?? [])
            {
                string? conocido = RolesConocidos.FirstOrDefault(r => string.Equals(r, rol?.Trim(), StringComparison.OrdinalIgnoreCase));

                if (conocido == null)
                {
                    throw new ValidationException("RolDesconocido", string.Empty, null);
                }

                if (!deseados.Contains(conocido))
                {
                    deseados.Add(conocido);
                }
            }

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

            return new RolesUsuarioDTO { Roles = deseados.OrderBy(r => r, StringComparer.Ordinal).ToList() };
        }
    }
}
