using IrregularVerbs.Application.Usuario.Queries;
using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.DTO.Usuarios;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IrregularVerbsWeb.Controllers;

/// <summary>
/// Cuenta con sesión iniciada. Abierta a cualquier usuario autenticado, sin ningún rol: sirve de ejemplo de endpoint
/// protegido solo por la sesión.
/// </summary>
[Route("api/mi-cuenta")]
[Authorize(AuthenticationSchemes = "Identity.Application,Bearer")]
public class MiCuentaController : BaseAPIController
{
    private readonly IMediator mediator;

    public MiCuentaController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    /// <summary>Email, nombre y roles de la cuenta con sesión iniciada.</summary>
    /// <remarks>Cualquier usuario autenticado; no requiere ningún rol.</remarks>
    /// <param name="cancellationToken">Token de cancelación de la petición.</param>
    /// <response code="200">Datos de la cuenta.</response>
    /// <response code="400">La cuenta ya no existe (<c>UsuarioNoEncontrado</c>) o timeout de la base de datos (<c>SQL_Error_Timeout</c>).</response>
    /// <response code="401">No hay sesión: ni cookie de Identity ni token Bearer válidos.</response>
    /// <response code="500">Error inesperado; el <c>requestId</c> de la respuesta identifica la petición registrada.</response>
    [HttpGet]
    [ProducesResponseType<RespuestaApi<MiCuentaDTO>>(StatusCodes.Status200OK)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<RespuestaApi>(StatusCodes.Status500InternalServerError)]
    public async Task<RespuestaApi<MiCuentaDTO>> Obtener(CancellationToken cancellationToken)
        => this.Respuesta(await this.mediator.Send(new ObtenerMiCuentaQuery(), cancellationToken));
}
