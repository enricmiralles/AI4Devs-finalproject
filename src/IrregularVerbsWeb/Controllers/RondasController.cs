using IrregularVerbs.Application.Rondas.Commands;
using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.Rondas;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IrregularVerbsWeb.Controllers;

/// <summary>Rondas de los cursos.</summary>
[Route("api")]
[Authorize(AuthenticationSchemes = "Identity.Application,Bearer")]
public class RondasController : BaseAPIController
{
    private readonly IMediator mediator;

    public RondasController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    /// <summary>Crea una ronda en un curso propio.</summary>
    /// <remarks>Profesor del curso.</remarks>
    /// <param name="idCurso">Id del curso.</param>
    /// <param name="peticion">Nombre, fechas, máximo de verbos de la prueba (opcional) e ids de los verbos.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Id de la ronda creada.</response>
    /// <response code="400">
    /// <c>CursoNoEncontrado</c>, <c>CursoFinalizado</c>, <c>RondaDatosNoValidos</c>, <c>RondaNombreNoValido</c>,
    /// <c>RondaNombreRepetido</c>, <c>RondaFechasNoValidas</c>, <c>RondaMaximoNoValido</c>, <c>RondaSinVerbos</c> o
    /// <c>RondaVerboNoDisponible</c>.
    /// </response>
    /// <response code="401">No hay sesión.</response>
    /// <response code="403">Sin el perfil de profesor.</response>
    /// <response code="500">Error inesperado.</response>
    [HttpPost("cursos/{idCurso:int}/rondas")]
    [ProducesResponseType<RespuestaApi<int>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi<int>> Crear(int idCurso, [FromBody] CrearRondaRequest? peticion, CancellationToken cancellationToken)
        => this.Respuesta(await this.mediator.Send(new CrearRondaCommand(idCurso, peticion), cancellationToken));
}
