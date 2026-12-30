using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.Verbos;

namespace IrregularVerbsWeb.Client.Services;

/// <summary>Llamadas a <c>VerbosController</c> (<c>/api/verbos</c>). Perfil Profesor. El catálogo se guarda en caché.</summary>
public interface IVerbosService
{
    /// <summary>Los verbos activos, ordenados por el infinitivo.</summary>
    Task<RespuestaApi<List<VerboDTO>>> ListarActivosAsync();
}
