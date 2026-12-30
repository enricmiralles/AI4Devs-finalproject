using IrregularVerbs.Application.Cursos.IRepositories;
using IrregularVerbs.Domain.Cursos;
using Microsoft.EntityFrameworkCore;
using DbContext = IrregularVerbs.Infrastructure.Persistence.DBContext.DbContext;

namespace IrregularVerbs.Infrastructure.Persistence.Repositories.Cursos
{
    public class RepositoryCurso(DbContext dbContext) : IRepositoryCurso
    {
        public Task<List<Curso>> ListarPorProfesorAsync(int profesorId, CancellationToken cancellationToken)
            => dbContext.Cursos
                .AsNoTracking()
                .Include(c => c.Alumnos)
                .Where(c => c.ProfesorId == profesorId)
                .OrderBy(c => c.NombreNormalizado)
                .ToListAsync(cancellationToken);

        public Task<Curso?> ObtenerActivoDeAlumnoAsync(int alumnoId, CancellationToken cancellationToken)
            => dbContext.Cursos
                .AsNoTracking()
                .Include(c => c.Alumnos)
                .Where(c => !c.Finalizado && c.Alumnos.Any(a => a.AlumnoId == alumnoId && a.FechaBaja == null))
                .FirstOrDefaultAsync(cancellationToken);

        public Task<Curso?> ObtenerParaModificarAsync(int profesorId, string nombreNormalizado, CancellationToken cancellationToken)
            => dbContext.Cursos
                .Include(c => c.Alumnos)
                .SingleOrDefaultAsync(c => c.ProfesorId == profesorId && c.NombreNormalizado == nombreNormalizado, cancellationToken);

        public Task<Curso?> ObtenerAsync(int idCurso, CancellationToken cancellationToken)
            => dbContext.Cursos
                .AsNoTracking()
                .Include(c => c.Alumnos)
                .SingleOrDefaultAsync(c => c.Id == idCurso, cancellationToken);

        public Task<bool> ExisteAlgunoAsync(CancellationToken cancellationToken) => dbContext.Cursos.AnyAsync(cancellationToken);

        public void Add(Curso curso) => dbContext.Cursos.Add(curso);
    }
}
