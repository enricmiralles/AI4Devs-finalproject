using IrregularVerbs.Application.Behaviours.LogPerformance;
using Microsoft.AspNetCore.Mvc;
using IrregularVerbs.DTO.Respuestas;

namespace IrregularVerbsWeb.Controllers;

/// <summary>
/// Base de los controllers de la API propia (<c>/api/*</c>). Toda acción declara <c>Task&lt;RespuestaApi&gt;</c> o
/// <c>Task&lt;RespuestaApi&lt;T&gt;&gt;</c> y construye su resultado con <see cref="Respuesta{T}(T)"/> o
/// <see cref="Respuesta()"/>; las excepciones las trata <see cref="FiltroErroresApi"/>, sin <c>try</c>/<c>catch</c> en las acciones, y
/// <see cref="FiltroVersionCliente"/> rechaza los clientes WebAssembly de una versión no admitida.
/// Una acción cuyo consumidor no puede leer el envoltorio se marca con <see cref="SinContratoApiAttribute"/>.
/// </summary>
[Produces("application/json")]
// Los 401/403 (y el 404 de un fichero servido a un <img>) no llevan cuerpo: sin esto Swagger los documentaría como ProblemDetails.
[ProducesErrorResponseType(typeof(void))]
[ApiController]
[TypeFilter(typeof(FiltroErroresApi))]
[TypeFilter(typeof(FiltroVersionCliente))]
public class BaseAPIController : ControllerBase
{
    /// <summary>Respuesta correcta con datos, con el identificador de la petición.</summary>
    protected RespuestaApi<T> Respuesta<T>(T data) => new()
    {
        Success = true,
        RequestId = IdentificadorPeticion(),
        Data = data,
    };

    /// <summary>Respuesta correcta sin datos, con el identificador de la petición.</summary>
    protected RespuestaApi Respuesta() => new()
    {
        Success = true,
        RequestId = IdentificadorPeticion(),
    };

    // Misma instancia scoped que usan MediatR y el filtro de errores en la petición.
    private string IdentificadorPeticion()
        => this.HttpContext.RequestServices.GetRequiredService<ILogPerformanceRequestIdentifier>().GetRequestIdentifier();
}
