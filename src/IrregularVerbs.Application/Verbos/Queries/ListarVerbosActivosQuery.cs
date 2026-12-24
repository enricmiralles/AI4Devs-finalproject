using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Behaviours.Transaction;
using IrregularVerbs.Application.Verbos.IRepositories;
using IrregularVerbs.DTO.Verbos;
using IrregularVerbs.Shared;
using MediatR;

namespace IrregularVerbs.Application.Verbos.Queries
{
    /// <summary>Los verbos entre los que un profesor elige los de una ronda: los activos, ordenados por el infinitivo.</summary>
    [AuthorizeActions(Rol.Profesor)]
    [TransactionLevel(Level = TransactionLevel.None)]
    public class ListarVerbosActivosQuery : IRequest<List<VerboDTO>>
    {
    }

    public class ListarVerbosActivosQueryHandler(IRepositoryVerbo repositorio)
        : IRequestHandler<ListarVerbosActivosQuery, List<VerboDTO>>
    {
        public async Task<List<VerboDTO>> Handle(ListarVerbosActivosQuery request, CancellationToken cancellationToken)
        {
            var verbos = await repositorio.ListarActivosAsync(cancellationToken);

            return verbos.Select(v => v.ADto()).ToList();
        }
    }
}
