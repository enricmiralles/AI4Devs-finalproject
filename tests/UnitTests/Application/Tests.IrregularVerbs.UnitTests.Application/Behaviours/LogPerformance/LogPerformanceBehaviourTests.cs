using IrregularVerbs.Application.Behaviours.LogPerformance;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Shared.Exceptions;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace Tests.IrregularVerbs.UnitTests.Application.Behaviours.LogPerformance
{
    /// <summary>
    /// El contenido de la petición solo se guarda en el log si la configuración lo pide y el request no lleva
    /// <see cref="LogPerformanceExcludeContent"/>, tanto cuando acaba bien como cuando falla.
    /// </summary>
    public class LogPerformanceBehaviourTests
    {
        private const string Cuerpo = "cuerpo-con-contrasena";

        public sealed record PeticionNormal(string Dato) : IRequest<Unit>;

        [LogPerformanceExcludeContent]
        public sealed record PeticionConContrasena(string Password) : IRequest<Unit>;

        private readonly IRepositoryLogAccionesEF repositorio = Substitute.For<IRepositoryLogAccionesEF>();
        private readonly IHttpRequestInfo informacion = Substitute.For<IHttpRequestInfo>();
        private readonly ILogPerformanceRequestIdentifier identificador = Substitute.For<ILogPerformanceRequestIdentifier>();

        public LogPerformanceBehaviourTests()
        {
            this.informacion.GetUrl().Returns("https://localhost/x");
            this.informacion.GetBody().Returns(Cuerpo);
            this.informacion.GetUserName().Returns("persona@ejemplo.es");
            this.identificador.GetRequestIdentifier().Returns("id");
        }

        private LogPerformanceBehaviour<TRequest, Unit> Comportamiento<TRequest>(bool contenidoEnExitos, bool contenidoEnErrores)
            where TRequest : IRequest<Unit>
        {
            IConfiguration config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["LogPerformance:Success:Enabled"] = "true",
                ["LogPerformance:Success:SaveContent"] = contenidoEnExitos.ToString(),
                ["LogPerformance:Errors:Enabled"] = "true",
                ["LogPerformance:Errors:SaveContent"] = contenidoEnErrores.ToString(),
            }).Build();

            return new LogPerformanceBehaviour<TRequest, Unit>(this.informacion, this.repositorio, this.identificador, config, TimeProvider.System);
        }

        private static readonly RequestHandlerDelegate<Unit> Termina = _ => Task.FromResult(Unit.Value);

        private static readonly RequestHandlerDelegate<Unit> Falla = _ => throw new ValidationException("Clave", string.Empty, null);

        private LogPerformanceEntity Registrado(bool error)
        {
            var llamadas = this.repositorio.ReceivedCalls()
                .Where(c => c.GetMethodInfo().Name == (error ? nameof(IRepositoryLogAccionesEF.LogAccionesAñadirErrorAsync) : nameof(IRepositoryLogAccionesEF.LogAccionesAñadirAsync)))
                .ToList();

            return (LogPerformanceEntity)Assert.Single(llamadas).GetArguments()[0]!;
        }

        // Rama de éxito
        [Fact]
        public async Task En_un_exito_se_guarda_el_contenido_de_un_request_normal_si_la_configuracion_lo_pide()
        {
            await this.Comportamiento<PeticionNormal>(true, true).Handle(new PeticionNormal("dato"), Termina, CancellationToken.None);

            LogPerformanceEntity log = this.Registrado(error: false);
            Assert.Equal(Cuerpo, log.RequestBody);
            Assert.Contains("dato", log.ActionObject);
        }

        [Fact]
        public async Task En_un_exito_no_se_guarda_el_contenido_de_un_request_con_contrasena_aunque_la_configuracion_lo_pida()
        {
            await this.Comportamiento<PeticionConContrasena>(true, true).Handle(new PeticionConContrasena("secreta"), Termina, CancellationToken.None);

            LogPerformanceEntity log = this.Registrado(error: false);
            Assert.Equal(string.Empty, log.RequestBody);
            Assert.Equal(string.Empty, log.ActionObject);
        }

        [Fact]
        public async Task En_un_exito_no_se_guarda_contenido_si_la_configuracion_no_lo_pide()
        {
            await this.Comportamiento<PeticionNormal>(false, true).Handle(new PeticionNormal("dato"), Termina, CancellationToken.None);

            Assert.Equal(string.Empty, this.Registrado(error: false).RequestBody);
        }

        // Rama de error
        [Fact]
        public async Task En_un_error_se_guarda_el_contenido_de_un_request_normal_si_la_configuracion_lo_pide()
        {
            await Assert.ThrowsAnyAsync<Exception>(() => this.Comportamiento<PeticionNormal>(true, true).Handle(new PeticionNormal("dato"), Falla, CancellationToken.None));

            Assert.Equal(Cuerpo, this.Registrado(error: true).RequestBody);
        }

        [Fact]
        public async Task En_un_error_no_se_guarda_el_contenido_de_un_request_con_contrasena()
        {
            await Assert.ThrowsAnyAsync<Exception>(() => this.Comportamiento<PeticionConContrasena>(true, true).Handle(new PeticionConContrasena("secreta"), Falla, CancellationToken.None));

            LogPerformanceEntity log = this.Registrado(error: true);
            Assert.Equal(string.Empty, log.RequestBody);
            Assert.Equal(string.Empty, log.ActionObject);
        }
    }
}
