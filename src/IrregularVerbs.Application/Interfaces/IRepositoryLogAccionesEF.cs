using IrregularVerbs.Application.Behaviours.LogPerformance;


namespace IrregularVerbs.Application.Interfaces
{
    public interface IRepositoryLogAccionesEF : IDisposable
    {
        Task LogAccionesAñadirAsync(LogPerformanceEntity logEntity, CancellationToken cancellationToken);

        Task LogAccionesAñadirErrorAsync(LogPerformanceEntity logEntity, CancellationToken cancellationToken);
    }
}
