using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.Rondas;

namespace IrregularVerbsWeb.Client.Services;

/// <summary>Llamadas a <c>RondasController</c>.</summary>
public interface IRondasService
{
    Task<RespuestaApi<List<RondaResumenDTO>>> ListarAsync(int idCurso);

    Task<RespuestaApi<RondaDetalleDTO>> ObtenerAsync(int idRonda);

    /// <summary>Crea una ronda en un curso propio y devuelve su id. Perfil Profesor.</summary>
    Task<RespuestaApi<int>> CrearAsync(int idCurso, CrearRondaRequest peticion);
}
