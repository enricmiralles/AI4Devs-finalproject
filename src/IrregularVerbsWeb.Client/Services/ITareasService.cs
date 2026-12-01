using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.Tareas;

namespace IrregularVerbsWeb.Client.Services;

/// <summary>Llamadas a <c>TareasController</c> (<c>/api/tareas</c>). Cualquier usuario con sesión.</summary>
public interface ITareasService
{
    Task<RespuestaApi<List<TareaDTO>>> ListarAsync();

    Task<RespuestaApi<TareaDTO>> ObtenerAsync(long id);

    Task<RespuestaApi<TareaDTO>> CrearAsync(GuardarTareaRequest datos);

    Task<RespuestaApi<TareaDTO>> ActualizarAsync(long id, GuardarTareaRequest datos);

    Task<RespuestaApi> EliminarAsync(long id);
}
