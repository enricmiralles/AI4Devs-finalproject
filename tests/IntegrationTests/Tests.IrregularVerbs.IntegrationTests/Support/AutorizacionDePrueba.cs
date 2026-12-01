using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IrregularVerbs.DTO.Respuestas;
using IrregularVerbsWeb.Controllers;

namespace Tests.IrregularVerbs.IntegrationTests.Support
{
    /// <summary>Política de claim de prueba (la registra la factoría) y el claim que exige.</summary>
    public static class PoliticaDePrueba
    {
        public const string Departamento = "DepartamentoDePrueba";

        /// <summary>Tipo del claim de prueba que exige <see cref="Departamento"/> (guardado en la cuenta o calculado).</summary>
        public const string TipoClaimDepartamento = "departamento";
    }

    /// <summary>Request de prueba protegido por una política de claim; devuelve el valor del claim que lee de la persona.</summary>
    [AuthorizeActions(PoliticaDePrueba.Departamento)]
    [TransactionLevel(Level = TransactionLevel.None)]
    public sealed class PruebaDepartamentoQuery : IRequest<string>
    {
    }

    public sealed class PruebaDepartamentoQueryHandler(ICurrentUser currentUser) : IRequestHandler<PruebaDepartamentoQuery, string>
    {
        public Task<string> Handle(PruebaDepartamentoQuery request, CancellationToken cancellationToken)
        {
            return Task.FromResult(currentUser.ObtenerClaim(PoliticaDePrueba.TipoClaimDepartamento) ?? string.Empty);
        }
    }

    public sealed record ClaimDePrueba(string Tipo, string Valor);

    /// <summary>Endpoints solo de prueba (los registra la factoría): la misma autenticación que los controllers reales.</summary>
    [Route("api/pruebas/autorizacion")]
    [Authorize(AuthenticationSchemes = "Identity.Application,Bearer")]
    public sealed class AutorizacionDePruebaController(IMediator mediator) : BaseAPIController
    {
        [HttpGet("departamento")]
        public async Task<RespuestaApi<string>> Departamento(CancellationToken cancellationToken)
            => this.Respuesta(await mediator.Send(new PruebaDepartamentoQuery(), cancellationToken));

        /// <summary>Todos los claims de la persona con la que se ha autenticado la petición.</summary>
        [HttpGet("claims")]
        public Task<RespuestaApi<List<ClaimDePrueba>>> Claims()
            => Task.FromResult(this.Respuesta(this.User.Claims.Select(c => new ClaimDePrueba(c.Type, c.Value)).ToList()));
    }
}
