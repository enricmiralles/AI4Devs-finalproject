using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.Usuarios;

namespace IrregularVerbsWeb.Client.Services;

/// <summary>Llamadas a <c>MiCuentaController</c> (<c>/api/mi-cuenta</c>). Cualquier usuario autenticado.</summary>
public interface IMiCuentaService
{
    Task<RespuestaApi<MiCuentaDTO>> ObtenerAsync();
}
