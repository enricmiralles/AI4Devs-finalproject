using IrregularVerbs.Application.MensajeLog.IRepositories;
using IrregularVerbs.Domain.MensajesLog;
using IrregularVerbs.Infrastructure.Persistence.LogDBContext;

namespace IrregularVerbs.Infrastructure.Persistence.Repositories.MensajeLog
{
    public class RepositoryMensajeLog : IRepositoryMensajeLog
    {
        private LogDbContext _dbContext;

        public RepositoryMensajeLog(LogDbContext dbContext)
        {
            this._dbContext = dbContext;
        }

        public void Dispose()
        {
            this._dbContext.Dispose();
        }

        public async Task<Domain.MensajesLog.MensajeLog> Add(Domain.MensajesLog.MensajeLog mensaje, CancellationToken cancellationToken)
        {
            try
            {
                mensaje = (await _dbContext.MensajesLog.AddAsync(mensaje, cancellationToken)).Entity;
                await _dbContext.SaveChangesAsync(cancellationToken);
                return mensaje;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<EstadisticaUso> Add(EstadisticaUso mensaje, CancellationToken cancellationToken)
        {
            try
            {
                mensaje = (await _dbContext.EstadisticaUso.AddAsync(mensaje, cancellationToken)).Entity;
                await _dbContext.SaveChangesAsync(cancellationToken);
                return mensaje;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
