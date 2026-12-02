using IrregularVerbs.Application.Behaviours.LogPerformance;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.DTO.Errores;
using IrregularVerbs.DTO.Respuestas;
using IrregularVerbsWeb.Client;

namespace IrregularVerbsWeb.Controllers;

/// <summary>
/// Rechaza las llamadas a un <see cref="BaseAPIController"/> de un cliente WebAssembly cuya versión (cabecera
/// <see cref="VersionCliente.Cabecera"/>) no está admitida: 400 <c>peticionInvalida</c> con
/// <c>codigoError = "VersionClienteObsoleta"</c> y <c>accion = Recargar</c>, sin ejecutar la acción. Las llamadas sin la
/// cabecera (tokens Bearer, render del servidor, clientes anteriores a esta comprobación) no se comprueban, ni las
/// acciones marcadas con <see cref="SinComprobarVersionAttribute"/> o <see cref="SinContratoApiAttribute"/>.
/// </summary>
/// <remarks>
/// Es un filtro de recurso y no una excepción: <c>ValidationException</c> no admite la acción <c>Recargar</c> y el rechazo no
/// es un error de la operación.
/// </remarks>
public class FiltroVersionCliente : IAsyncResourceFilter
{
    private const string CodigoVersionObsoleta = "VersionClienteObsoleta";

    private readonly IVersionesCliente versiones;
    private readonly ILogPerformanceRequestIdentifier requestIdentifier;
    private readonly ILogger<FiltroVersionCliente> logger;

    public FiltroVersionCliente(
        IVersionesCliente versiones,
        ILogPerformanceRequestIdentifier requestIdentifier,
        ILogger<FiltroVersionCliente> logger)
    {
        this.versiones = versiones;
        this.requestIdentifier = requestIdentifier;
        this.logger = logger;
    }

    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        var metadatos = context.ActionDescriptor.EndpointMetadata;

        if (!context.HttpContext.Request.Headers.TryGetValue(VersionCliente.Cabecera, out var cabecera)
            || metadatos.OfType<SinComprobarVersionAttribute>().Any()
            || metadatos.OfType<SinContratoApiAttribute>().Any())
        {
            await next();

            return;
        }

        string version = cabecera.ToString();

        if (this.versiones.EstaAdmitida(version))
        {
            await next();

            return;
        }

        this.logger.LogWarning(
            "Llamada rechazada a {Ruta}: versión de cliente no admitida '{Version}'",
            context.HttpContext.Request.Path.Value,
            version);

        context.Result = new ObjectResult(new RespuestaApi
        {
            Success = false,
            RequestId = this.requestIdentifier.GetRequestIdentifier(),
            Error = new RespuestaPeticionInvalida(RespuestaPeticionInvalidaAccion.Recargar, CodigoVersionObsoleta, ""),
        })
        {
            StatusCode = StatusCodes.Status400BadRequest,
        };
    }
}
