using IrregularVerbs.Application.Rondas.Commands;
using IrregularVerbs.Application.Rondas.Queries;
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

    /// <summary>Las rondas de un curso propio, de la más reciente a la más antigua.</summary>
    /// <remarks>Su profesor, que las ve todas, o un alumno en activo, que ve las empezadas y con verbos.</remarks>
    /// <param name="idCurso">Id del curso.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Rondas del curso.</response>
    /// <response code="400">El curso no existe o no es de la persona (<c>CursoNoEncontrado</c>).</response>
    /// <response code="401">No hay sesión.</response>
    /// <response code="403">La sesión es de una aplicación, no de una persona.</response>
    /// <response code="500">Error inesperado.</response>
    [HttpGet("cursos/{idCurso:int}/rondas")]
    [ProducesResponseType<RespuestaApi<List<RondaResumenDTO>>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi<List<RondaResumenDTO>>> Listar(int idCurso, CancellationToken cancellationToken)
        => this.Respuesta(await this.mediator.Send(new ListarRondasCursoQuery(idCurso), cancellationToken));

    /// <summary>Una ronda de un curso propio, con sus verbos y los nuevos señalados.</summary>
    /// <remarks>Profesor del curso.</remarks>
    /// <param name="idRonda">Id de la ronda.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">La ronda.</response>
    /// <response code="400">La ronda no existe o no es de un curso del profesor (<c>RondaNoEncontrada</c>).</response>
    /// <response code="401">No hay sesión.</response>
    /// <response code="403">Sin el perfil de profesor.</response>
    /// <response code="500">Error inesperado.</response>
    [HttpGet("rondas/{idRonda:int}")]
    [ProducesResponseType<RespuestaApi<RondaDetalleDTO>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi<RondaDetalleDTO>> Obtener(int idRonda, CancellationToken cancellationToken)
        => this.Respuesta(await this.mediator.Send(new ObtenerRondaQuery(idRonda), cancellationToken));

    /// <summary>Los verbos de una ronda, en orden alfabético del infinitivo, con los datos de la ronda.</summary>
    /// <remarks>Su profesor, o un alumno en activo del curso si la ronda ha empezado y tiene verbos.</remarks>
    /// <param name="idRonda">Id de la ronda.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">La ronda y sus verbos.</response>
    /// <response code="400">La ronda no existe o la persona no puede verla (<c>RondaNoEncontrada</c>).</response>
    /// <response code="401">No hay sesión.</response>
    /// <response code="403">La sesión es de una aplicación, no de una persona.</response>
    /// <response code="500">Error inesperado.</response>
    [HttpGet("rondas/{idRonda:int}/tarjetas")]
    [ProducesResponseType<RespuestaApi<RondaTarjetasDTO>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi<RondaTarjetasDTO>> ObtenerTarjetas(int idRonda, CancellationToken cancellationToken)
        => this.Respuesta(await this.mediator.Send(new ObtenerTarjetasRondaQuery(idRonda), cancellationToken));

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

    /// <summary>Cambia los datos y los verbos de una ronda de un curso propio.</summary>
    /// <remarks>
    /// Profesor del curso. Si guardar pierde algo y la petición no va confirmada, no guarda nada y devuelve el aviso.
    /// </remarks>
    /// <param name="idRonda">Id de la ronda.</param>
    /// <param name="peticion">Nombre, fechas, máximo (opcional), lista completa de ids de verbos y confirmación.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Guardado, o el aviso de lo que se pierde.</response>
    /// <response code="400">
    /// <c>RondaNoEncontrada</c>, <c>CursoFinalizado</c>, <c>RondaDatosNoValidos</c>, <c>RondaNombreNoValido</c>,
    /// <c>RondaNombreRepetido</c>, <c>RondaFechasNoValidas</c>, <c>RondaMaximoNoValido</c>, <c>RondaSinVerbos</c> o
    /// <c>RondaVerboNoDisponible</c>.
    /// </response>
    /// <response code="401">No hay sesión.</response>
    /// <response code="403">Sin el perfil de profesor.</response>
    /// <response code="500">Error inesperado.</response>
    [HttpPut("rondas/{idRonda:int}")]
    [ProducesResponseType<RespuestaApi<ResultadoRondaDTO>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi<ResultadoRondaDTO>> Editar(
        int idRonda, [FromBody] GuardarRondaRequest? peticion, CancellationToken cancellationToken)
        => this.Respuesta(await this.mediator.Send(new EditarRondaCommand(idRonda, peticion), cancellationToken));

    /// <summary>Borra una ronda de un curso propio, con sus prácticas y pruebas.</summary>
    /// <remarks>Profesor del curso. Si tiene actividad y no va confirmado, no la borra y devuelve el aviso.</remarks>
    /// <param name="idRonda">Id de la ronda.</param>
    /// <param name="confirmado">Ya se ha visto la advertencia de lo que se pierde.</param>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Borrada, o el aviso de lo que se pierde.</response>
    /// <response code="400"><c>RondaNoEncontrada</c> o <c>CursoFinalizado</c>.</response>
    /// <response code="401">No hay sesión.</response>
    /// <response code="403">Sin el perfil de profesor.</response>
    /// <response code="500">Error inesperado.</response>
    [HttpDelete("rondas/{idRonda:int}")]
    [ProducesResponseType<RespuestaApi<ResultadoRondaDTO>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi<ResultadoRondaDTO>> Borrar(
        int idRonda, [FromQuery] bool confirmado, CancellationToken cancellationToken)
        => this.Respuesta(await this.mediator.Send(new BorrarRondaCommand(idRonda, confirmado), cancellationToken));
}
