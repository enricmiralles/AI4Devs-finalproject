using IrregularVerbs.Application.Behaviours.LogPerformance;


namespace IrregularVerbs.Application.Interfaces
{
    public interface ILogAccionesRepositoryEF : IDisposable
    {
        Task LogAccionesAñadirAsync(LogPerformanceEntity logEntity, CancellationToken cancellationToken);

        Task LogAccionesAñadirErrorAsync(LogPerformanceEntity logEntity, CancellationToken cancellationToken);
    }
}
