using IrregularVerbs.Application.Rondas.IRepositories;
using IrregularVerbs.Domain.Rondas;
using IrregularVerbs.Infrastructure.Persistence.DBContext.EntitiesConfiguration;
using IrregularVerbs.Shared.Exceptions;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using DbContext = IrregularVerbs.Infrastructure.Persistence.DBContext.DbContext;

namespace IrregularVerbs.Infrastructure.Persistence.Repositories.Rondas
{
    public class RepositoryRonda(DbContext dbContext) : IRepositoryRonda
    {
        public Task<List<Ronda>> ListarPorCursoAsync(int idCurso, CancellationToken cancellationToken)
            => dbContext.Set<Ronda>().AsNoTracking().Include(r => r.Verbos).Where(r => r.CursoId == idCurso).ToListAsync(cancellationToken);

        public Task<Ronda?> ObtenerAsync(int idRonda, CancellationToken cancellationToken)
            => dbContext.Set<Ronda>().AsNoTracking().Include(r => r.Verbos).SingleOrDefaultAsync(r => r.Id == idRonda, cancellationToken);

        public Task<bool> ExisteNombreAsync(int cursoId, string nombreNormalizado, CancellationToken cancellationToken)
            => dbContext.Set<Ronda>().AnyAsync(r => r.CursoId == cursoId && r.NombreNormalizado == nombreNormalizado, cancellationToken);

        public async Task<int> GuardarNuevaAsync(Ronda ronda, CancellationToken cancellationToken)
        {
            dbContext.Set<Ronda>().Add(ronda);

            try
            {
                await dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: RondaEntityConfiguration.IndiceNombre,
            })
            {
                // Sin excepción interna: el filtro de errores respondería con ella.
                throw new ValidationException("RondaNombreRepetido", string.Empty, null);
            }

            return ronda.Id;
        }

        public Task<Dictionary<int, int>> ContarPorCursoAsync(IReadOnlyCollection<int> idsCursos, CancellationToken cancellationToken)
            => dbContext.Set<Ronda>()
                .Where(r => idsCursos.Contains(r.CursoId))
                .GroupBy(r => r.CursoId)
                .ToDictionaryAsync(g => g.Key, g => g.Count(), cancellationToken);
    }
}
