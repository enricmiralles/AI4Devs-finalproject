using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IrregularVerbs.DTO.Respuestas;
using IrregularVerbsWeb.Controllers;

namespace Tests.IrregularVerbs.IntegrationTests.Support
{
    /// <summary>Texto de la excepción no prevista de <see cref="ContratoDePruebaController"/>: no debe llegar nunca al cliente.</summary>
    public static class ContratoDePrueba
    {
        public const string DetalleTecnico = "detalle-tecnico-secreto-de-prueba";
    }

    /// <summary>Endpoints solo de prueba (los registra la factoría) para comprobar el contrato de la API.</summary>
    [Route("api/pruebas-contrato")]
    [AllowAnonymous]
    public sealed class ContratoDePruebaController : BaseAPIController
    {
        [HttpGet("ok")]
        public Task<RespuestaApi<string>> Correcta() => Task.FromResult(this.Respuesta("ok"));

        /// <summary>Lanza una excepción no prevista que no pasa por MediatR, así que no está registrada todavía.</summary>
        [HttpGet("error-inesperado")]
        public Task<RespuestaApi> ErrorInesperado() => throw new InvalidOperationException(ContratoDePrueba.DetalleTecnico);

        /// <summary>Operación excluida del contrato: responde con su propio formato.</summary>
        [SinContratoApi]
        [HttpGet("excluida")]
        public IActionResult Excluida() => Content("fichero de prueba", "text/plain");
    }
}
