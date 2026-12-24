using IrregularVerbs.Application.Verbos.IRepositories;
using IrregularVerbs.Domain.Verbos;
using Microsoft.EntityFrameworkCore;
using DbContext = IrregularVerbs.Infrastructure.Persistence.DBContext.DbContext;

namespace IrregularVerbs.Infrastructure.Persistence.Repositories.Verbos
{
    public class RepositoryVerbo(DbContext dbContext) : IRepositoryVerbo
    {
        public Task<List<Verbo>> ListarActivosAsync(CancellationToken cancellationToken)
            => Listar(dbContext.Verbos.Where(v => v.Activo), cancellationToken);

        public Task<List<Verbo>> ListarPorIdsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken)
            => Listar(dbContext.Verbos.Where(v => ids.Contains(v.Id)), cancellationToken);

        private static async Task<List<Verbo>> Listar(IQueryable<Verbo> consulta, CancellationToken cancellationToken)
        {
            // Las formas y las traducciones son entidades dependientes: se cargan siempre con el verbo.
            List<Verbo> verbos = await consulta.AsNoTracking().AsSplitQuery().ToListAsync(cancellationToken);

            // Son poco más de un centenar: se ordenan en memoria.
            return verbos.OrderBy(v => v.Infinitivo.Palabra1, StringComparer.OrdinalIgnoreCase).ToList();
        }
    }
}
