using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.Usuarios;

namespace IrregularVerbsWeb.Client.Services;

/// <summary>Llamadas a <c>UsuariosController</c> (<c>/api/usuarios</c>). Solo el Administrador.</summary>
public interface IUsuariosService
{
    Task<RespuestaApi<AdministracionUsuariosDTO>> ListarAsync();

    Task<RespuestaApi<CrearUsuarioResultadoDTO>> CrearAsync(CrearUsuarioRequest datos);

    Task<RespuestaApi> EditarAsync(int idUsuario, EditarUsuarioRequest datos);

    Task<RespuestaApi> ReenviarConfirmacionCorreoAsync(int idUsuario);

    Task<RespuestaApi> DesactivarAsync(int idUsuario);

    Task<RespuestaApi> ReactivarAsync(int idUsuario);

    Task<RespuestaApi> DesbloquearAsync(int idUsuario);

    Task<RespuestaApi> ExigirCambioPasswordAsync(int idUsuario);

    Task<RespuestaApi> RestablecerPasswordAsync(int idUsuario);

    Task<RespuestaApi> FijarPasswordAsync(int idUsuario, FijarPasswordUsuarioRequest datos);

    /// <summary>Fija el conjunto de roles de la cuenta y devuelve los roles resultantes.</summary>
    Task<RespuestaApi<RolesUsuarioDTO>> ActualizarRolesAsync(int idUsuario, IReadOnlyCollection<string> roles);
}
