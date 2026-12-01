using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IrregularVerbs.Application.Version.Queries;
using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.Version;
using IrregularVerbsWeb.Client;

namespace IrregularVerbsWeb.Controllers;

/// <summary>
/// Versión vigente del cliente WebAssembly. Anónimo y nunca rechazado por versión: es la consulta con la que un cliente
/// averigua que está obsoleto.
/// </summary>
[Route("api/version")]
[AllowAnonymous]
[SinComprobarVersion]
public class VersionController : BaseAPIController
{
    private readonly IMediator mediator;

    public VersionController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    /// <summary>Versión del cliente que sirve el despliegue y si la del llamante (cabecera <c>X-Version-Cliente</c>) está admitida.</summary>
    /// <remarks>Anónimo. Sin la cabecera, <c>admitida</c> es <c>false</c>.</remarks>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Versión vigente y estado de la del llamante.</response>
    /// <response code="400">Timeout de la base de datos (<c>SQL_Error_Timeout</c>).</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpGet]
    [ProducesResponseType<RespuestaApi<VersionClienteDTO>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi<VersionClienteDTO>> Obtener(CancellationToken cancellationToken)
    {
        string? versionLlamante = this.Request.Headers[VersionCliente.Cabecera].FirstOrDefault();

        return this.Respuesta(await this.mediator.Send(new ObtenerVersionQuery(versionLlamante), cancellationToken));
    }
}
