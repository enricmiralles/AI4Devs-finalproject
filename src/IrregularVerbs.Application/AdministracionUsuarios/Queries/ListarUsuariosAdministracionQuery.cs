using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Configuration;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Usuario;
using IrregularVerbs.Application.Usuario.IRepositories;
using IrregularVerbs.DTO.Usuarios;
using IrregularVerbs.Shared;
using MediatR;
using Microsoft.Extensions.Options;

namespace IrregularVerbs.Application.AdministracionUsuarios.Queries
{
    /// <summary>
    /// Todas las cuentas para la pantalla de administración de usuarios, en cualquier estado (bloqueadas, con el email sin
    /// confirmar, sin contraseña...), junto con la configuración que condiciona la pantalla.
    /// </summary>
    [AuthorizeActions(Rol.Administrador)]
    [TransactionLevel(Level = TransactionLevel.None)]
    public class ListarUsuariosAdministracionQuery : IRequest<AdministracionUsuariosDTO>
    {
    }

    public class ListarUsuariosAdministracionQueryHandler : IRequestHandler<ListarUsuariosAdministracionQuery, AdministracionUsuariosDTO>
    {
        /// <summary>A partir de este año el bloqueo se considera indefinido (el del Administrador acaba en DateTimeOffset.MaxValue).</summary>
        private const int AnyoBloqueoIndefinido = 9000;

        private readonly IRepositoryUsuario repositoryUsuario;
        private readonly ICurrentUser currentUser;
        private readonly TimeProvider timeProvider;
        private readonly AutenticacionSettings autenticacionSettings;

        private readonly ICorreoCredenciales correoCredenciales;

        public ListarUsuariosAdministracionQueryHandler(
            IRepositoryUsuario repositoryUsuario,
            ICurrentUser currentUser,
            TimeProvider timeProvider,
            IOptions<AutenticacionSettings> autenticacionSettings,
            ICorreoCredenciales correoCredenciales)
        {
            this.repositoryUsuario = repositoryUsuario;
            this.currentUser = currentUser;
            this.timeProvider = timeProvider;
            this.autenticacionSettings = autenticacionSettings.Value;
            this.correoCredenciales = correoCredenciales;
        }

        public async Task<AdministracionUsuariosDTO> Handle(ListarUsuariosAdministracionQuery request, CancellationToken cancellationToken)
        {
            int idPropio = await this.currentUser.GetUserId(cancellationToken);
            DateTimeOffset ahora = this.timeProvider.GetUtcNow();
            List<UsuarioParaAdministracion> cuentas = await this.repositoryUsuario.ListarParaAdministracion(cancellationToken);

            return new AdministracionUsuariosDTO
            {
                UsuariosLocales = this.autenticacionSettings.LocalUsers,
                EnvioCorreoDisponible = this.autenticacionSettings.LocalUsers && this.correoCredenciales.Disponible,
                RolesDisponibles = RolesPlataforma.Todos.ToList(),
                Usuarios = cuentas
                    .Select(c =>
                    {
                        bool bloqueado = c.BloqueoHasta > ahora;

                        return new UsuarioAdministracionDTO
                        {
                            IdUsuario = c.Id,
                            Email = c.Email ?? string.Empty,
                            NombreCompleto = NombrePersona.Mostrar(c.Nombre, c.Apellidos, c.Email),
                            Nombre = c.Nombre ?? string.Empty,
                            Apellidos = c.Apellidos,
                            Telefono = c.Telefono,
                            FechaAlta = c.FechaAlta,
                            EmailConfirmado = c.EmailConfirmado,
                            Bloqueado = bloqueado,
                            BloqueadoHasta = bloqueado && c.BloqueoHasta!.Value.Year < AnyoBloqueoIndefinido ? c.BloqueoHasta : null,
                            TienePassword = c.TienePassword,
                            DebeCambiarPassword = c.DebeCambiarPassword,
                            Proveedores = c.Proveedores.ToList(),
                            Roles = c.Roles.ToList(),
                            EsCuentaPropia = c.Id == idPropio,
                        };
                    })
                    .ToList(),
            };
        }
    }
}
