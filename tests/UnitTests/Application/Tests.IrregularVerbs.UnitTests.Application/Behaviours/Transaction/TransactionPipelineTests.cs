using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging.Abstractions;

namespace Tests.IrregularVerbs.UnitTests.Application.Behaviours.Transaction
{
    /// <summary>
    /// <see cref="TransactionPipeline{TRequest, TResponse}"/> con el <see cref="CoordinadorTransacciones"/>: dos requests raíz
    /// concurrentes del mismo scope no comparten transacción, y los anidados y los que lanzan las acciones post-commit no se
    /// bloquean.
    /// </summary>
    public class TransactionPipelineTests
    {
        private static readonly TimeSpan Limite = TimeSpan.FromSeconds(5);

        private readonly ContextoDePrueba contexto = new();
        private readonly AccionesPostCommit acciones = new(NullLogger<AccionesPostCommit>.Instance);
        private readonly CoordinadorTransacciones coordinador = new();

        private TransactionPipeline<RequestDePrueba, int> Pipeline() => new(this.contexto, this.acciones, this.coordinador);

        private Task<int> EnviarAsync(RequestHandlerDelegate<int> handler)
            => this.Pipeline().Handle(new RequestDePrueba(), handler, CancellationToken.None);

        [Fact]
        public async Task Un_request_raiz_concurrente_espera_a_que_termine_el_otro_y_abre_su_propia_transaccion()
        {
            var liberarPrimero = new TaskCompletionSource();
            bool segundoEjecutado = false;

            Task<int> primero = EnviarAsync(async _ =>
            {
                await liberarPrimero.Task;
                return 1;
            });
            Task<int> segundo = Task.Run(() => EnviarAsync(_ =>
            {
                segundoEjecutado = true;
                return Task.FromResult(2);
            }));

            await Task.Delay(200);
            Assert.False(segundoEjecutado);
            Assert.Equal(1, this.contexto.TransaccionesAbiertas);

            liberarPrimero.SetResult();

            Assert.Equal(1, await primero.WaitAsync(Limite));
            Assert.Equal(2, await segundo.WaitAsync(Limite));
            Assert.True(segundoEjecutado);
            Assert.Equal(2, this.contexto.TransaccionesAbiertas);
            Assert.Equal(2, this.contexto.Commits);
        }

        [Fact]
        public async Task Un_request_anidado_se_une_a_la_transaccion_del_raiz_sin_esperar_turno()
        {
            int resultado = await EnviarAsync(async _ => 1 + await EnviarAsync(_ => Task.FromResult(10)))
                .WaitAsync(Limite);

            Assert.Equal(11, resultado);
            Assert.Equal(1, this.contexto.TransaccionesAbiertas);
            Assert.Equal(1, this.contexto.Commits);
        }

        [Fact]
        public async Task Las_acciones_post_commit_pueden_lanzar_requests_sin_bloquearse()
        {
            bool accionEjecutada = false;

            await EnviarAsync(_ =>
            {
                this.acciones.Encolar(async ct =>
                {
                    await EnviarAsync(_ => Task.FromResult(0));
                    accionEjecutada = true;
                });
                return Task.FromResult(0);
            }).WaitAsync(Limite);

            Assert.True(accionEjecutada);
            Assert.Equal(2, this.contexto.TransaccionesAbiertas);
            Assert.Equal(2, this.contexto.Commits);
        }

        [Fact]
        public async Task Un_request_que_falla_hace_rollback_y_cede_el_turno()
        {
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => EnviarAsync(_ => throw new InvalidOperationException("fallo")).WaitAsync(Limite));

            Assert.Equal(1, this.contexto.Rollbacks);
            Assert.False(this.coordinador.EnAmbito);
            Assert.Equal(5, await EnviarAsync(_ => Task.FromResult(5)).WaitAsync(Limite));
        }

        [Fact]
        public async Task Una_tarea_que_sobrevive_al_request_raiz_ya_no_se_considera_anidada()
        {
            var liberarTarea = new TaskCompletionSource();
            Task<bool>? tareaSuelta = null;

            await EnviarAsync(_ =>
            {
                // Lanzada sin esperarla: hereda la marca del flujo, pero se comprueba cuando el raíz ya ha terminado.
                tareaSuelta = Task.Run(async () =>
                {
                    await liberarTarea.Task;
                    return this.coordinador.EnAmbito;
                });
                return Task.FromResult(0);
            }).WaitAsync(Limite);

            liberarTarea.SetResult();

            Assert.False(await tareaSuelta!.WaitAsync(Limite));
        }

        public sealed record RequestDePrueba : IRequest<int>;

        /// <summary>
        /// Imita a <c>DbContext.BeginTransactionAsync</c>: si ya hay una transacción abierta, el request se une a ella; si no,
        /// abre una nueva (raíz) que se cierra al hacer commit o rollback.
        /// </summary>
        private sealed class ContextoDePrueba : IGenericApplicationDbContext
        {
            private IDbContextTransaction? actual;

            public int TransaccionesAbiertas { get; private set; }

            public int Commits { get; private set; }

            public int Rollbacks { get; private set; }

            public Task<TransactionResult> BeginTransactionAsync(TransactionLevel level, CancellationToken cancellationToken)
            {
                if (this.actual is not null)
                {
                    return Task.FromResult(new TransactionResult { CurrentTransaction = this.actual, MustCommit = false, EsRaiz = false });
                }

                var transaccion = Substitute.For<IDbContextTransaction>();
                transaccion.CommitAsync(Arg.Any<CancellationToken>()).Returns(_ =>
                {
                    this.Commits++;
                    this.actual = null;
                    return Task.CompletedTask;
                });
                transaccion.RollbackAsync(Arg.Any<CancellationToken>()).Returns(_ =>
                {
                    this.Rollbacks++;
                    this.actual = null;
                    return Task.CompletedTask;
                });

                this.actual = transaccion;
                this.TransaccionesAbiertas++;

                return Task.FromResult(new TransactionResult { CurrentTransaction = transaccion, MustCommit = true, EsRaiz = true });
            }

            public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => Task.FromResult(0);

            public Task Initialize(CancellationToken cancellationToken) => Task.CompletedTask;
        }
    }
}
