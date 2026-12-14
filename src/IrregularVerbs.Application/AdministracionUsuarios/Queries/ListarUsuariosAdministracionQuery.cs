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
    /// Todas las cuentas para la pantalla de administración de usuarios, en cualquier estado (inactivas, bloqueadas, con el email sin
    /// confirmar, sin contraseña...), junto con la configuración que condiciona la pantalla.
    /// </summary>
    [AuthorizeActions(Rol.Administrador)]
    [TransactionLevel(Level = TransactionLevel.None)]
    public class ListarUsuariosAdministracionQuery : IRequest<AdministracionUsuariosDTO>
    {
    }

    public class ListarUsuariosAdministracionQueryHandler : IRequestHandler<ListarUsuariosAdministracionQuery, AdministracionUsuariosDTO>
    {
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
                ExigeConfirmarEmail = this.autenticacionSettings.ExigeConfirmarEmail,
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
                            FechaAlta = c.FechaAlta,
                            EmailConfirmado = c.EmailConfirmado,
                            Situacion = SituacionDe(c, bloqueado, this.autenticacionSettings.ExigeConfirmarEmail),
                            BloqueadoHasta = bloqueado ? c.BloqueoHasta : null,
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

        /// <summary>Mismo orden que el inicio de sesión: inactiva, pendiente de confirmar (si se exige), bloqueada, activa.</summary>
        private static SituacionCuenta SituacionDe(UsuarioParaAdministracion cuenta, bool bloqueada, bool exigeConfirmarEmail)
        {
            if (!cuenta.Activa)
            {
                return SituacionCuenta.Inactiva;
            }

            if (exigeConfirmarEmail && !cuenta.EmailConfirmado)
            {
                return SituacionCuenta.PendienteConfirmarCorreo;
            }

            return bloqueada ? SituacionCuenta.BloqueadaTemporalmente : SituacionCuenta.Activa;
        }
    }
}
