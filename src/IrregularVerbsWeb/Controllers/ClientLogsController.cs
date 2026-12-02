using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using IrregularVerbs.Application.MensajeLog.Commands;
using IrregularVerbs.DTO.MensajeLog;
using IrregularVerbs.DTO.Respuestas;
using IrregularVerbsWeb.InfrastructureWeb;

namespace IrregularVerbsWeb.Controllers;

/// <summary>
/// Registro en el servidor de lo que ocurre en el navegador: los errores no controlados de las páginas
/// (<c>ErrorBoundaryPlataforma</c>), que si no solo quedarían en la consola del navegador, y las navegaciones entre páginas
/// (<c>RegistroNavegacion</c>) como estadística de uso.
/// </summary>
/// <remarks>
/// Anónimo, para registrar también las páginas públicas, y con un límite de peticiones por usuario o IP
/// (<see cref="LimitePeticionesLogsCliente"/>). Con <c>[Authorize]</c> y <c>[AllowAnonymous]</c> a la vez se autentica la
/// cookie o el token Bearer si los hay (el usuario del log sale de la sesión, nunca del cuerpo) sin exigirlos.
/// </remarks>
[Route("api/logs-cliente")]
[Authorize(AuthenticationSchemes = "Identity.Application,Bearer")]
[AllowAnonymous]
[EnableRateLimiting(LimitePeticionesLogsCliente.Politica)]
public class ClientLogsController : BaseAPIController
{
    private readonly IMediator mediator;

    public ClientLogsController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    /// <summary>Registra en el log un error no controlado de una página del cliente.</summary>
    /// <remarks>
    /// Anónimo. Se guarda en <c>LogMensajes</c> con tipo <c>Error</c> y el prefijo <c>[Cliente]</c>; la dirección se guarda sin
    /// consulta ni fragmento y los textos demasiado largos se recortan.
    /// </remarks>
    /// <param name="error">Mensaje, detalle técnico y página del error.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Error registrado. Sin datos; el <c>requestId</c> identifica el registro.</response>
    /// <response code="400">Mensaje vacío (<c>LogClienteMensajeObligatorio</c>), versión del cliente no admitida
    /// (<c>VersionClienteObsoleta</c>) o timeout de la base de datos (<c>SQL_Error_Timeout</c>).</response>
    /// <response code="429">Se ha superado el límite de peticiones por minuto. Sin cuerpo.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpPost("errores")]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi> RegistrarError([FromBody] ErrorClienteDTO error, CancellationToken cancellationToken)
    {
        await this.mediator.Send(new RegistrarErrorClienteCommand(error), cancellationToken);

        return this.Respuesta();
    }

    /// <summary>Guarda como estadística de uso la navegación del cliente a una página.</summary>
    /// <remarks>Anónimo. Se guarda en <c>EstadisticaUso</c> solo la ruta, sin consulta ni fragmento.</remarks>
    /// <param name="navegacion">Ruta de la página a la que se ha navegado.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Navegación registrada. Sin datos.</response>
    /// <response code="400">Ruta vacía (<c>LogClienteDireccionObligatoria</c>), versión del cliente no admitida
    /// (<c>VersionClienteObsoleta</c>) o timeout de la base de datos (<c>SQL_Error_Timeout</c>).</response>
    /// <response code="429">Se ha superado el límite de peticiones por minuto. Sin cuerpo.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpPost("navegaciones")]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi> RegistrarNavegacion([FromBody] NavegacionClienteDTO navegacion, CancellationToken cancellationToken)
    {
        await this.mediator.Send(new RegistrarNavegacionClienteCommand(navegacion), cancellationToken);

        return this.Respuesta();
    }
}
