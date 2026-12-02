using IrregularVerbs.DTO.MensajeLog;
using IrregularVerbs.DTO.Respuestas;

namespace IrregularVerbsWeb.Client.Services;

/// <summary>Llamadas a <c>ClientLogsController</c> (<c>/api/logs-cliente</c>). Anónimo, con límite de peticiones.</summary>
public interface IClientLogsService
{
    /// <summary>Registra en el log del servidor un error no controlado de una página. El <c>RequestId</c> identifica el registro.</summary>
    Task<RespuestaApi> RegistrarErrorAsync(ErrorClienteDTO error);

    /// <summary>Guarda como estadística de uso la navegación a una página.</summary>
    Task<RespuestaApi> RegistrarNavegacionAsync(NavegacionClienteDTO navegacion);
}
