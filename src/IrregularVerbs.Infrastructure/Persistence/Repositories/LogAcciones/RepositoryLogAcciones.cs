using IrregularVerbs.Application.Behaviours.LogPerformance;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Infrastructure.Persistence.LogDBContext;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OpenIddict.Abstractions;

namespace IrregularVerbs.Infrastructure.Persistence.Repositories.LogAcciones
{
    internal class RepositoryLogAcciones : ILogAccionesRepositoryEF
    {
        private readonly LogDbContext _logDbContext;
        private readonly IServiceProvider _serviceProvider;

        public RepositoryLogAcciones(LogDbContext logDbContext, IServiceProvider serviceProvider)
        {
            _logDbContext = logDbContext;
            _serviceProvider = serviceProvider;
        }


        public void Dispose()
        {
            this._logDbContext.Dispose();
        }

        public async Task LogAccionesAñadirAsync(LogPerformanceEntity logEntity, CancellationToken cancellationToken)
        {
            try
            {
                logEntity = (await _logDbContext.LogAcciones.AddAsync(logEntity, cancellationToken)).Entity;
                await _logDbContext.SaveChangesAsync(cancellationToken);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task LogAccionesAñadirErrorAsync(LogPerformanceEntity logEntity, CancellationToken cancellationToken)
        {
            try
            {
                await using var scope = _serviceProvider.CreateAsyncScope();

                //Genera un nuevo dbContext independiente, porque si ha dado error, es posibble que al hacer un nuveo dbContext.SaveChange intente guardar de nuevo la entidad que ha fallado, por loq ue repetirá el error.
                //Al generar un nuevo dbcontext independiente, no tiene ninguna entidad pendiente de guardar y puede guardar la nueva entidad de Log sin problemas.
                LogDbContext newDBContext = scope.ServiceProvider.GetRequiredService<LogDbContext>();

                logEntity = (await newDBContext.LogAcciones.AddAsync(logEntity, cancellationToken)).Entity;
                await newDBContext.SaveChangesAsync(cancellationToken);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
