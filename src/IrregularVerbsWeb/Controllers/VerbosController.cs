using IrregularVerbs.Application.Verbos.Queries;
using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.Verbos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IrregularVerbsWeb.Controllers;

/// <summary>Catálogo de verbos.</summary>
[Route("api/verbos")]
[Authorize(AuthenticationSchemes = "Identity.Application,Bearer")]
public class VerbosController : BaseAPIController
{
    private readonly IMediator mediator;

    public VerbosController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    /// <summary>Los verbos activos, ordenados por el infinitivo.</summary>
    /// <remarks>Perfil Profesor.</remarks>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Verbos entre los que elegir los de una ronda.</response>
    /// <response code="401">No hay sesión.</response>
    /// <response code="403">Sin el perfil de profesor.</response>
    /// <response code="500">Error inesperado.</response>
    [HttpGet]
    [ProducesResponseType<RespuestaApi<List<VerboDTO>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi<List<VerboDTO>>> ListarActivos(CancellationToken cancellationToken)
        => this.Respuesta(await this.mediator.Send(new ListarVerbosActivosQuery(), cancellationToken));
}
