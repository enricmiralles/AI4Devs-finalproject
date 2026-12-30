using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.Rondas;

namespace IrregularVerbsWeb.Client.Services;

/// <summary>Llamadas a <c>RondasController</c>.</summary>
public interface IRondasService
{
    Task<RespuestaApi<List<RondaResumenDTO>>> ListarAsync(int idCurso);

    Task<RespuestaApi<RondaDetalleDTO>> ObtenerAsync(int idRonda);

    /// <summary>Los verbos de una ronda con sus datos. Su profesor o un alumno del curso.</summary>
    Task<RespuestaApi<RondaTarjetasDTO>> ObtenerTarjetasAsync(int idRonda);

    /// <summary>Crea una ronda en un curso propio y devuelve su id. Perfil Profesor.</summary>
    Task<RespuestaApi<int>> CrearAsync(int idCurso, CrearRondaRequest peticion);

    /// <summary>Cambia los datos y los verbos de una ronda propia. Perfil Profesor.</summary>
    Task<RespuestaApi<ResultadoRondaDTO>> GuardarAsync(int idRonda, GuardarRondaRequest peticion);

    /// <summary>Borra una ronda propia. Perfil Profesor.</summary>
    Task<RespuestaApi<ResultadoRondaDTO>> BorrarAsync(int idRonda, bool confirmado);
}
