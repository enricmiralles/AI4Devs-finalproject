using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.Cursos.IRepositories;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Domain.Cursos;
using IrregularVerbs.DTO.Cursos;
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

            PapelEnCurso papel = await curso.PapelAsync(idUsuario, currentUser);

            if (curso is null || papel == PapelEnCurso.Ninguno)
            {
                throw new ValidationException("CursoNoEncontrado", string.Empty, null);
            }

            return new CursoDetalleDTO
            {
                Id = curso.Id,
                Nombre = curso.Nombre,
                Finalizado = curso.Finalizado,
                EsProfesor = papel == PapelEnCurso.Profesor,
            };
        }
    }
}
