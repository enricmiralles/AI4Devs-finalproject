using IrregularVerbs.Application.Cursos.IRepositories;
using IrregularVerbs.Application.Rondas.IRepositories;
using IrregularVerbs.Domain.Cursos;
using IrregularVerbs.Domain.Rondas;
using IrregularVerbs.Shared.Exceptions;

namespace IrregularVerbs.Application.Rondas.Commands
{
    internal static class RondaModificable
    {
        /// <summary>
        /// La ronda, con seguimiento de cambios, si es de un curso propio sin finalizar. Una ajena se trata como inexistente.
        /// </summary>
        public static async Task<Ronda> ObtenerAsync(
            IRepositoryRonda repositorioRonda,
            IRepositoryCurso repositorioCurso,
            int idRonda,
            int idUsuario,
            CancellationToken cancellationToken)
        {
            Ronda? ronda = await repositorioRonda.ObtenerParaModificarAsync(idRonda, cancellationToken);
            Curso? curso = ronda is null ? null : await repositorioCurso.ObtenerAsync(ronda.CursoId, cancellationToken);

            if (ronda is null || curso is null || curso.ProfesorId != idUsuario)
            {
                throw new ValidationException("RondaNoEncontrada", string.Empty, null);
            }

            if (curso.Finalizado)
            {
                throw new ValidationException("CursoFinalizado", string.Empty, null);
            }

            return ronda;
        }
    }
}
