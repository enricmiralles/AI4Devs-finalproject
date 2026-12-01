using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.Version;

namespace IrregularVerbsWeb.Client.Services;

/// <summary>Llamadas a <c>VersionController</c> (<c>/api/version</c>). Anónimo.</summary>
public interface IVersionService
{
    /// <summary>Versión del cliente que sirve el despliegue y si la de este cliente está admitida.</summary>
    Task<RespuestaApi<VersionClienteDTO>> ObtenerAsync();
}
