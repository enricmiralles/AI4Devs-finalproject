using IrregularVerbs.Domain.Cursos;

namespace IrregularVerbs.Application.Cursos.IRepositories
{
    /// <summary>
    /// Cursos y sus alumnos. Las lecturas devuelven los cursos con todos sus alumnos y sin seguimiento de cambios, y
    /// filtran por la persona, no por su perfil: la autorización la pone quien las usa.
    /// </summary>
    public interface IRepositoryCurso
    {
        /// <summary>Los cursos de los que la persona es profesora, finalizados o no.</summary>
        Task<List<Curso>> ListarPorProfesorAsync(int profesorId, CancellationToken cancellationToken);

        /// <summary>El curso sin finalizar en el que la persona es alumna y no está de baja, o null.</summary>
        Task<Curso?> ObtenerActivoDeAlumnoAsync(int alumnoId, CancellationToken cancellationToken);

        /// <summary>El curso de ese profesor con ese nombre normalizado, con seguimiento de cambios, o null.</summary>
        Task<Curso?> ObtenerParaModificarAsync(int profesorId, string nombreNormalizado, CancellationToken cancellationToken);

        /// <summary>El curso con ese id, o null.</summary>
        Task<Curso?> ObtenerAsync(int idCurso, CancellationToken cancellationToken);

        Task<bool> ExisteAlgunoAsync(CancellationToken cancellationToken);

        void Add(Curso curso);
    }
}
