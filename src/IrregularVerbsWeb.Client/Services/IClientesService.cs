using IrregularVerbs.DTO.Clientes;
using IrregularVerbs.DTO.Respuestas;

namespace IrregularVerbsWeb.Client.Services;

/// <summary>
/// Llamadas a <c>ClientesController</c> (<c>/api/clientes</c>). Cualquier usuario con sesión. El listado es un dato maestro
/// (lo usan <c>Clientes</c> y <c>Tareas</c>): se guarda en caché (ver <see cref="IServicioConCache"/>).
/// </summary>
public interface IClientesService : IServicioConCache
{
    /// <summary>Listado de clientes, de la caché si ya se cargó.</summary>
    Task<RespuestaApi<List<ClienteDTO>>> ListarAsync();

    Task<RespuestaApi<ClienteDTO>> ObtenerAsync(long id);

    Task<RespuestaApi<ClienteDTO>> CrearAsync(GuardarClienteRequest datos);

    Task<RespuestaApi<ClienteDTO>> ActualizarAsync(long id, GuardarClienteRequest datos);

    Task<RespuestaApi> EliminarAsync(long id);
}
