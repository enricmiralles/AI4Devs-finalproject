using IrregularVerbs.Application.Behaviours.LogPerformance;
using IrregularVerbs.Application.Behaviours.LogPerformance.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Npgsql;
using Microsoft.EntityFrameworkCore;
using IrregularVerbs.DTO.Errores;
using IrregularVerbs.DTO.Respuestas;
using IrregularVerbs.Shared.Exceptions;

namespace IrregularVerbsWeb.Controllers;

/// <summary>
/// Convierte en la respuesta del contrato de la API (<see cref="RespuestaApi"/>) cualquier excepción de una acción de un
/// <see cref="BaseAPIController"/>, para que las acciones no necesiten <c>try</c>/<c>catch</c>. No actúa sobre las acciones
/// marcadas con <see cref="SinContratoApiAttribute"/>.
/// </summary>
/// <remarks>
/// No ve las excepciones de la ejecución del resultado (serialización): esas siguen llegando a <c>UseExceptionHandler</c>.
/// </remarks>
public class FiltroErroresApi : IAsyncExceptionFilter
{
    private const string CodigoTimeout = "SQL_Error_Timeout";

    private readonly ILogger<FiltroErroresApi> logger;
    private readonly ISender sender;
    private readonly ILogPerformanceRequestIdentifier requestIdentifier;
    private readonly TimeProvider timeProvider;

    public FiltroErroresApi(
        ILogger<FiltroErroresApi> logger,
        ISender sender,
        ILogPerformanceRequestIdentifier requestIdentifier,
        TimeProvider timeProvider)
    {
        this.logger = logger;
        this.sender = sender;
        this.requestIdentifier = requestIdentifier;
        this.timeProvider = timeProvider;
    }

    public async Task OnExceptionAsync(ExceptionContext context)
    {
        if (context.ActionDescriptor.EndpointMetadata.OfType<SinContratoApiAttribute>().Any())
        {
            return;
        }

        var excepcion = context.Exception;
        var registrada = excepcion is RegisterdException;
        var causa = registrada ? excepcion.GetBaseException() : excepcion;

        context.Result = causa switch
        {
            UnauthorizedAccessException => SinCuerpo(context, StatusCodes.Status401Unauthorized),
            ForbidenException => SinCuerpo(context, StatusCodes.Status403Forbidden),
            ValidationException validacion => Error(
                StatusCodes.Status400BadRequest,
                new RespuestaPeticionInvalida(RespuestaPeticionInvalidaAccion.Mensaje, validacion.Codigo, validacion.Message)),
            _ when EsTimeoutOInterbloqueo(causa) => Error(
                StatusCodes.Status400BadRequest,
                new RespuestaPeticionInvalida(RespuestaPeticionInvalidaAccion.Mensaje, CodigoTimeout, "")),
            _ => await ErrorInesperadoAsync(context, excepcion, registrada),
        };

        context.ExceptionHandled = true;
    }

    private async Task<IActionResult> ErrorInesperadoAsync(ExceptionContext context, Exception excepcion, bool registrada)
    {
        if (!registrada)
        {
            await RegistrarAsync(context, excepcion);
        }

        return Error(StatusCodes.Status500InternalServerError, new RespuestaError());
    }

    /// <summary>Registra en el log una excepción que no pasó por MediatR (y por tanto no está registrada todavía).</summary>
    private async Task RegistrarAsync(ExceptionContext context, Exception excepcion)
    {
        try
        {
            var entidad = new LogPerformanceEntity(
                nameof(FiltroErroresApi),
                this.requestIdentifier.GetRequestIdentifier(),
                context.HttpContext.Request.Path.Value ?? "",
                "", "",
                this.timeProvider.GetLocalNow().DateTime, 0, excepcion.ToString(),
                context.HttpContext.User?.Identity?.Name ?? "");

            await this.sender.Send(new LogPerformanceAdd(entidad), CancellationToken.None);
        }
        catch (Exception errorLog)
        {
            this.logger.LogCritical(errorLog, "No se pudo registrar el error no tratado");
            this.logger.LogCritical(excepcion, "Error inicial no tratado");
        }
    }

    /// <summary>
    /// Respuesta sin cuerpo. No se usa <c>StatusCodeResult</c>: <c>[ApiController]</c> convierte un 4xx sin cuerpo en un
    /// <c>ProblemDetails</c>.
    /// </summary>
    private static EmptyResult SinCuerpo(ExceptionContext context, int estado)
    {
        context.HttpContext.Response.StatusCode = estado;

        return new EmptyResult();
    }

    private ObjectResult Error(int estado, ErrorApi error)
    {
        var respuesta = new RespuestaApi
        {
            Success = false,
            RequestId = this.requestIdentifier.GetRequestIdentifier(),
            Error = error,
        };

        return new ObjectResult(respuesta) { StatusCode = estado };
    }

    /// <summary>
    /// Un timeout (de la conexión o del comando: Npgsql lo envuelve con un <see cref="TimeoutException"/> interno, o
    /// <c>statement_timeout</c> del servidor), un interbloqueo o un fallo de serialización de PostgreSQL (conflicto con otra
    /// operación simultánea en una transacción serializable), directo o como causa de un <see cref="DbUpdateException"/>.
    /// </summary>
    private static bool EsTimeoutOInterbloqueo(Exception excepcion)
    {
        var candidata = excepcion is DbUpdateException actualizacion ? actualizacion.InnerException : excepcion;

        return candidata is PostgresException { SqlState: PostgresErrorCodes.DeadlockDetected or PostgresErrorCodes.QueryCanceled or PostgresErrorCodes.SerializationFailure }
            || candidata is NpgsqlException { InnerException: TimeoutException };
    }
}
