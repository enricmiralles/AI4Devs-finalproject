using IrregularVerbs.Domain.Rondas;

namespace IrregularVerbs.Application.Rondas.IRepositories
{
    /// <summary>Rondas de los cursos.</summary>
    public interface IRepositoryRonda
    {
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
