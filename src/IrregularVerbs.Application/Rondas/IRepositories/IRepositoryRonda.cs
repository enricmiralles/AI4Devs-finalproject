using IrregularVerbs.Domain.Rondas;

namespace IrregularVerbs.Application.Rondas.IRepositories
{
    /// <summary>Rondas de los cursos.</summary>
    public interface IRepositoryRonda
    {
        /// <summary>Las rondas del curso con sus verbos, sin seguimiento de cambios ni orden garantizado.</summary>
        Task<List<Ronda>> ListarPorCursoAsync(int idCurso, CancellationToken cancellationToken);

        /// <summary>La ronda con sus verbos, sin seguimiento de cambios, o null.</summary>
        Task<Ronda?> ObtenerAsync(int idRonda, CancellationToken cancellationToken);

        Task<bool> ExisteNombreAsync(int cursoId, string nombreNormalizado, CancellationToken cancellationToken);

        /// <summary>
        /// Guarda una ronda nueva y devuelve su id. Si otra petición ha guardado a la vez el mismo nombre en el curso, lanza
        /// <c>RondaNombreRepetido</c>.
        /// </summary>
        Task<int> GuardarNuevaAsync(Ronda ronda, CancellationToken cancellationToken);

        /// <summary>Número de rondas de cada curso; los que no tienen ninguna no aparecen.</summary>
        Task<Dictionary<int, int>> ContarPorCursoAsync(IReadOnlyCollection<int> idsCursos, CancellationToken cancellationToken);
    }
}
