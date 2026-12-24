using IrregularVerbs.Domain.Verbos;

namespace IrregularVerbs.Application.Verbos.IRepositories
{
    /// <summary>Lectura del catálogo de verbos. Los verbos se devuelven sin seguimiento de cambios.</summary>
    public interface IRepositoryVerbo
    {
        /// <summary>Los verbos activos, en orden alfabético del infinitivo.</summary>
        Task<List<Verbo>> ListarActivosAsync(CancellationToken cancellationToken);

        /// <summary>Los verbos con esos ids, activos o no, en orden alfabético del infinitivo. Ignora los inexistentes.</summary>
        Task<List<Verbo>> ListarPorIdsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);
    }
}
