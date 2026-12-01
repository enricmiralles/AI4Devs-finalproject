using IrregularVerbs.DTO.Clientes;
using IrregularVerbs.DTO.Respuestas;

namespace IrregularVerbsWeb.Client.Services;

/// <summary>Llamadas a <c>ClientesController</c> (<c>/api/clientes</c>). Cualquier usuario con sesión.</summary>
public interface IClientesService
{
    Task<RespuestaApi<List<ClienteDTO>>> ListarAsync();

    Task<RespuestaApi<ClienteDTO>> ObtenerAsync(long id);

    Task<RespuestaApi<ClienteDTO>> CrearAsync(GuardarClienteRequest datos);

    Task<RespuestaApi<ClienteDTO>> ActualizarAsync(long id, GuardarClienteRequest datos);

    Task<RespuestaApi> EliminarAsync(long id);
}
