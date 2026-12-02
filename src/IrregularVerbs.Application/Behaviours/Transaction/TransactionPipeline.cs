using IrregularVerbs.Application.Interfaces;
using MediatR;
using System.Reflection;

namespace IrregularVerbs.Application.Behaviours.Transaction
{
    /// <summary>
    /// Envuelve cada request en una transacción de <see cref="IGenericApplicationDbContext"/>. Solo el request raíz hace
    /// commit/rollback y ejecuta las acciones post-commit; los anidados se unen a su transacción. Dos requests raíz del mismo
    /// scope no se ejecutan a la vez: el segundo espera a que termine el primero (ver <see cref="ICoordinadorTransacciones"/>).
    /// </summary>
    public class TransactionPipeline<TRequest, TResponse>(
        IGenericApplicationDbContext context,
        IAccionesPostCommit accionesPostCommit,
        ICoordinadorTransacciones coordinador)
        : IPipelineBehavior<TRequest, TResponse> where TRequest
            : IRequest<TResponse>
    {
        protected readonly IGenericApplicationDbContext _dbContext = context;

        protected readonly IAccionesPostCommit _accionesPostCommit = accionesPostCommit;

        protected readonly ICoordinadorTransacciones _coordinador = coordinador;

        public async Task<TResponse> Handle(TRequest request,
                                            RequestHandlerDelegate<TResponse> next,
                                            CancellationToken cancellationToken)
        {
            TResponse response;
            bool esRaiz;

            if (_coordinador.EnAmbito)
            {
                // Anidado: lo envía el handler de un request raíz en curso (mismo flujo asíncrono) y se une a su transacción.
                (response, esRaiz) = await EjecutarEnTransaccionAsync(request, next, cancellationToken);
            }
            else
            {
                // Raíz: espera a que termine cualquier otro request raíz del mismo scope, para no compartir su transacción.
                await _coordinador.EsperarTurnoAsync(cancellationToken);
                AmbitoTransaccion ambito = _coordinador.Abrir();
                try
                {
                    (response, esRaiz) = await EjecutarEnTransaccionAsync(request, next, cancellationToken);
                }
                finally
                {
                    // Antes de las acciones post-commit: los requests que lancen son raíces nuevas y no deben bloquearse.
                    _coordinador.Cerrar(ambito);
                }
            }

            // Ya fuera de la transacción (y por tanto sin mantener bloqueos en base de datos)
            // se ejecutan las acciones diferidas: llamadas a servicios externos, notificaciones, etc.
            if (esRaiz)
            {
                await _accionesPostCommit.EjecutarPendientesAsync(cancellationToken);
            }

            return response;
        }

        private async Task<(TResponse Response, bool EsRaiz)> EjecutarEnTransaccionAsync(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            TransactionLevel level = TransactionLevel.ReadCommitted;

            List<TransactionLevelAttribute> transactionAttributes = request.GetType().GetCustomAttributes<TransactionLevelAttribute>().ToList();

            if ((transactionAttributes?.Count ?? 0) > 0)
            {

                level = transactionAttributes.First().Level;
            }

            var tx = await _dbContext.BeginTransactionAsync(level, cancellationToken);
            TResponse response;
            try
            {
                response = await next();
                if (tx.MustCommit && tx.CurrentTransaction != null)
                {
                    await tx.CurrentTransaction.CommitAsync(cancellationToken);
                }
            }
            catch (Exception ex)
            {
                if (tx.MustCommit && tx.CurrentTransaction != null)
                {
                    try
                    {
                        await tx.CurrentTransaction.RollbackAsync(cancellationToken);
                    }
                    catch (Exception exRolback)
                    {
                        throw new Exception("Error en el Rolbak "+exRolback.Message , ex);
                    }
                }

                if (tx.EsRaiz)
                {
                    // No se ha confirmado nada: las acciones diferidas no deben ejecutarse.
                    _accionesPostCommit.Descartar();
                }

                throw;
            }

            return (response, tx.EsRaiz);
        }
    }
}
