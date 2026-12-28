using IrregularVerbs.Application.Cursos.Queries;
using IrregularVerbs.DTO.Cursos;
using IrregularVerbs.DTO.Respuestas;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IrregularVerbsWeb.Controllers;

/// <summary>Cursos de la persona con sesión. No hay gestión de cursos.</summary>
[Route("api/cursos")]
[Authorize(AuthenticationSchemes = "Identity.Application,Bearer")]
public class CursosController : BaseAPIController
{
    private readonly IMediator mediator;

    public CursosController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    /// <summary>Los cursos propios: como profesor y como alumno en activo.</summary>
    /// <remarks>Cualquier persona con sesión; solo ve los suyos.</remarks>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Los cursos y, si procede, al que se salta directamente.</response>
    /// <response code="401">No hay sesión.</response>
    /// <response code="403">La sesión es de una aplicación, no de una persona.</response>
    /// <response code="500">Error inesperado.</response>
    [HttpGet("mios")]
    [ProducesResponseType<RespuestaApi<MisCursosDTO>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi<MisCursosDTO>> ListarMios(CancellationToken cancellationToken)
        => this.Respuesta(await this.mediator.Send(new ListarMisCursosQuery(), cancellationToken));

    /// <summary>Datos de un curso propio.</summary>
    /// <remarks>Su profesor o un alumno en activo.</remarks>
    /// <param name="idCurso">Id del curso.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Datos del curso.</response>
    /// <response code="400">El curso no existe o no es de la persona (<c>CursoNoEncontrado</c>).</response>
    /// <response code="401">No hay sesión.</response>
    /// <response code="403">La sesión es de una aplicación, no de una persona.</response>
    /// <response code="500">Error inesperado.</response>
    [HttpGet("{idCurso:int}")]
    [ProducesResponseType<RespuestaApi<CursoDetalleDTO>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi<CursoDetalleDTO>> Obtener(int idCurso, CancellationToken cancellationToken)
        => this.Respuesta(await this.mediator.Send(new ObtenerCursoQuery(idCurso), cancellationToken));
}
