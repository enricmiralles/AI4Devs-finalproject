using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.Cursos.IRepositories;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Domain.Cursos;
using IrregularVerbs.DTO.Cursos;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;
using MediatR;

namespace IrregularVerbs.Application.Cursos.Queries
{
    /// <summary>
    /// Un curso propio: como profesora (con ese perfil) o como alumna en activo. Un curso ajeno se trata como inexistente.
    /// </summary>
    [RequiereUsuario]
    [TransactionLevel(Level = TransactionLevel.None)]
    public record ObtenerCursoQuery(int IdCurso) : IRequest<CursoDetalleDTO>;

    public class ObtenerCursoQueryHandler(IRepositoryCurso repositorio, ICurrentUser currentUser)
        : IRequestHandler<ObtenerCursoQuery, CursoDetalleDTO>
    {
        public async Task<CursoDetalleDTO> Handle(ObtenerCursoQuery request, CancellationToken cancellationToken)
        {
            int idUsuario = await currentUser.GetUserId(cancellationToken);
            Curso? curso = await repositorio.ObtenerAsync(request.IdCurso, cancellationToken);

            bool esProfesor = curso?.ProfesorId == idUsuario && await currentUser.CumplePoliticaAsync(nameof(Rol.Profesor));
            bool esAlumno = curso is { Finalizado: false }
                && curso.Alumnos.Any(a => a.AlumnoId == idUsuario && a.FechaBaja is null);

            if (curso is null || (!esProfesor && !esAlumno))
            {
                throw new ValidationException("CursoNoEncontrado", string.Empty, null);
            }

            return new CursoDetalleDTO
            {
                Id = curso.Id,
                Nombre = curso.Nombre,
                Finalizado = curso.Finalizado,
                EsProfesor = esProfesor,
            };
        }
    }
}
