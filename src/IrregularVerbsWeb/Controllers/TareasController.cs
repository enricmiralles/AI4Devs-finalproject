using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IrregularVerbs.Application.Tareas.Commands;
using IrregularVerbs.Application.Tareas.Queries;
using IrregularVerbs.DTO.Tareas;
using IrregularVerbs.DTO.Respuestas;

namespace IrregularVerbsWeb.Controllers;

/// <summary>
/// Tareas: alta, consulta, edición y baja (CRUD de ejemplo de la plantilla). Cada tarea tiene un cliente asignado. Abierto a cualquier usuario autenticado, sin ningún rol.
/// </summary>
[Route("api/tareas")]
[Authorize(AuthenticationSchemes = "Identity.Application,Bearer")]
public class TareasController : BaseAPIController
{
    private readonly IMediator mediator;

    public TareasController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    /// <summary>Todas las tareas, ordenadas por nombre.</summary>
    /// <remarks>Cualquier usuario autenticado; no requiere ningún rol.</remarks>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Tareas.</response>
    /// <response code="400">Timeout de la base de datos (<c>SQL_Error_Timeout</c>); <c>error.codigoError</c> indica la clave a traducir.</response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpGet]
    [ProducesResponseType<RespuestaApi<List<TareaDTO>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi<List<TareaDTO>>> Listar(CancellationToken cancellationToken)
        => this.Respuesta(await this.mediator.Send(new ListarTareasQuery(), cancellationToken));

    /// <summary>Una tarea por su identificador.</summary>
    /// <remarks>Cualquier usuario autenticado; no requiere ningún rol.</remarks>
    /// <param name="id">Identificador de la tarea.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Tarea.</response>
    /// <response code="400">Tarea inexistente (<c>TareaNoEncontrada</c>) o timeout de la base de datos (<c>SQL_Error_Timeout</c>).</response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpGet("{id:long}")]
    [ProducesResponseType<RespuestaApi<TareaDTO>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi<TareaDTO>> Obtener(long id, CancellationToken cancellationToken)
        => this.Respuesta(await this.mediator.Send(new ObtenerTareaQuery(id), cancellationToken));

    /// <summary>Alta de una tarea. Si el cliente asignado era potencial, pasa a activo en la misma operación.</summary>
    /// <remarks>Cualquier usuario autenticado; no requiere ningún rol.</remarks>
    /// <param name="request">Nombre, estado y cliente de la tarea.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Tarea creada, con el identificador asignado.</response>
    /// <response code="400">Nombre vacío (<c>TareaNombreObligatorio</c>) o demasiado largo (<c>TareaNombreLongitud</c>), estado desconocido (<c>TareaEstadoNoValido</c>) o cliente sin indicar o inexistente (<c>ClienteNoEncontrado</c>).</response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpPost]
    [ProducesResponseType<RespuestaApi<TareaDTO>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi<TareaDTO>> Crear([FromBody] GuardarTareaRequest request, CancellationToken cancellationToken)
        => this.Respuesta(await this.mediator.Send(new CrearTareaCommand(request ?? new GuardarTareaRequest()), cancellationToken));

    /// <summary>Cambia el nombre, el estado y el cliente de una tarea.</summary>
    /// <remarks>Cualquier usuario autenticado; no requiere ningún rol.</remarks>
    /// <param name="id">Identificador de la tarea.</param>
    /// <param name="request">Nuevos nombre, estado y cliente.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Tarea actualizada.</response>
    /// <response code="400">Tarea inexistente (<c>TareaNoEncontrada</c>), nombre vacío (<c>TareaNombreObligatorio</c>) o demasiado largo (<c>TareaNombreLongitud</c>), estado desconocido (<c>TareaEstadoNoValido</c>) o cliente sin indicar o inexistente (<c>ClienteNoEncontrado</c>).</response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpPut("{id:long}")]
    [ProducesResponseType<RespuestaApi<TareaDTO>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi<TareaDTO>> Actualizar(long id, [FromBody] GuardarTareaRequest request, CancellationToken cancellationToken)
        => this.Respuesta(await this.mediator.Send(new ActualizarTareaCommand(id, request ?? new GuardarTareaRequest()), cancellationToken));

    /// <summary>Elimina una tarea.</summary>
    /// <remarks>Cualquier usuario autenticado; no requiere ningún rol.</remarks>
    /// <param name="id">Identificador de la tarea.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Tarea eliminada. Sin datos.</response>
    /// <response code="400">Tarea inexistente (<c>TareaNoEncontrada</c>).</response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpDelete("{id:long}")]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi> Eliminar(long id, CancellationToken cancellationToken)
    {
        await this.mediator.Send(new EliminarTareaCommand(id), cancellationToken);

        return this.Respuesta();
    }
}
