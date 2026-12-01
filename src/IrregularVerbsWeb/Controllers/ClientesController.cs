using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IrregularVerbs.Application.Clientes.Commands;
using IrregularVerbs.Application.Clientes.Queries;
using IrregularVerbs.DTO.Clientes;
using IrregularVerbs.DTO.Respuestas;

namespace IrregularVerbsWeb.Controllers;

/// <summary>
/// Clientes: alta, consulta, edición y baja (CRUD de ejemplo de la plantilla). Cualquier usuario autenticado puede consultarlos; el alta, la edición y la baja
/// quedan reservadas al Administrador (lo comprueba el pipeline de MediatR). El cambio de estado de un cliente potencial al crear una tarea lo hace el
/// sistema y no requiere ese rol.
/// </summary>
[Route("api/clientes")]
[Authorize(AuthenticationSchemes = "Identity.Application,Bearer")]
public class ClientesController : BaseAPIController
{
    private readonly IMediator mediator;

    public ClientesController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    /// <summary>Todos los clientes, ordenados por nombre.</summary>
    /// <remarks>Cualquier usuario autenticado; no requiere ningún rol.</remarks>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Clientes.</response>
    /// <response code="400">Timeout de la base de datos (<c>SQL_Error_Timeout</c>); <c>error.codigoError</c> indica la clave a traducir.</response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpGet]
    [ProducesResponseType<RespuestaApi<List<ClienteDTO>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi<List<ClienteDTO>>> Listar(CancellationToken cancellationToken)
        => this.Respuesta(await this.mediator.Send(new ListarClientesQuery(), cancellationToken));

    /// <summary>Un cliente por su identificador.</summary>
    /// <remarks>Cualquier usuario autenticado; no requiere ningún rol.</remarks>
    /// <param name="id">Identificador del cliente.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Cliente.</response>
    /// <response code="400">Cliente inexistente (<c>ClienteNoEncontrado</c>) o timeout de la base de datos (<c>SQL_Error_Timeout</c>).</response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpGet("{id:long}")]
    [ProducesResponseType<RespuestaApi<ClienteDTO>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi<ClienteDTO>> Obtener(long id, CancellationToken cancellationToken)
        => this.Respuesta(await this.mediator.Send(new ObtenerClienteQuery(id), cancellationToken));

    /// <summary>Alta de un cliente.</summary>
    /// <remarks>Requiere el rol Administrador.</remarks>
    /// <param name="request">Nombre y estado del cliente.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Cliente creado, con el identificador asignado.</response>
    /// <response code="400">Nombre vacío (<c>ClienteNombreObligatorio</c>) o demasiado largo (<c>ClienteNombreLongitud</c>), o estado desconocido (<c>ClienteEstadoNoValido</c>).</response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="403">La cuenta no tiene el rol Administrador.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpPost]
    [ProducesResponseType<RespuestaApi<ClienteDTO>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi<ClienteDTO>> Crear([FromBody] GuardarClienteRequest request, CancellationToken cancellationToken)
        => this.Respuesta(await this.mediator.Send(new CrearClienteCommand(request ?? new GuardarClienteRequest()), cancellationToken));

    /// <summary>Cambia el nombre y el estado de un cliente.</summary>
    /// <remarks>Requiere el rol Administrador.</remarks>
    /// <param name="id">Identificador del cliente.</param>
    /// <param name="request">Nuevo nombre y estado.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Cliente actualizado.</response>
    /// <response code="400">Cliente inexistente (<c>ClienteNoEncontrado</c>), nombre vacío (<c>ClienteNombreObligatorio</c>) o demasiado largo (<c>ClienteNombreLongitud</c>), o estado desconocido (<c>ClienteEstadoNoValido</c>).</response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="403">La cuenta no tiene el rol Administrador.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpPut("{id:long}")]
    [ProducesResponseType<RespuestaApi<ClienteDTO>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi<ClienteDTO>> Actualizar(long id, [FromBody] GuardarClienteRequest request, CancellationToken cancellationToken)
        => this.Respuesta(await this.mediator.Send(new ActualizarClienteCommand(id, request ?? new GuardarClienteRequest()), cancellationToken));

    /// <summary>Elimina un cliente, siempre que no tenga tareas asignadas.</summary>
    /// <remarks>Requiere el rol Administrador.</remarks>
    /// <param name="id">Identificador del cliente.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Cliente eliminado. Sin datos.</response>
    /// <response code="400">Cliente inexistente (<c>ClienteNoEncontrado</c>) o con tareas asignadas (<c>ClienteConTareas</c>).</response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="403">La cuenta no tiene el rol Administrador.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpDelete("{id:long}")]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi> Eliminar(long id, CancellationToken cancellationToken)
    {
        await this.mediator.Send(new EliminarClienteCommand(id), cancellationToken);

        return this.Respuesta();
    }
}
