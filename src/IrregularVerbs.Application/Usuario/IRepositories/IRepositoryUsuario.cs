using Microsoft.AspNetCore.Identity;

namespace IrregularVerbs.Application.Usuario.IRepositories
{
    /// <summary>Datos de una cuenta para la pantalla de administración de usuarios.</summary>
    public record UsuarioParaAdministracion(
        int Id,
        string? Email,
        string Nombre,
        string? Apellidos,
        DateTime FechaAlta,
        bool EmailConfirmado,
        DateTimeOffset? BloqueoHasta,
        bool TienePassword,
        bool DebeCambiarPassword,
        IReadOnlyList<string> Proveedores,
        IReadOnlyList<string> Roles,
        bool Activa = true);

    /// <summary>
    /// Consultas de cuentas que no ofrece <see cref="UserManager{TUser}"/>. Las altas, modificaciones y borrados se hacen con
    /// <see cref="UserManager{TUser}"/> desde los commands.
    /// </summary>
    public interface IRepositoryUsuario : IDisposable
    {
        /// <summary>La cuenta con ese nombre de usuario, o null si no existe.</summary>
        public Task<IrregularVerbs.Domain.Usuario.Usuario?> Get(string userName, CancellationToken cancellationToken);

        /// <summary>Todas las cuentas, en cualquier estado, con sus proveedores externos y sus roles, ordenadas por email.</summary>
        Task<List<UsuarioParaAdministracion>> ListarParaAdministracion(CancellationToken cancellationToken);
    }
}
