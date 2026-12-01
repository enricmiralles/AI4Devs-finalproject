using IrregularVerbs.Application.Behaviours.Transaction;
using MediatR;
using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Tareas.IRepositories;
using IrregularVerbs.DTO.Tareas;

namespace IrregularVerbs.Application.Tareas.Queries
{
    /// <summary>Todas las tareas, ordenadas por nombre. Basta con tener sesión.</summary>
    [RequiereUsuario]
    [TransactionLevel(Level = TransactionLevel.None)]
    public class ListarTareasQuery : IRequest<List<TareaDTO>>
    {
    }

    public class ListarTareasQueryHandler : IRequestHandler<ListarTareasQuery, List<TareaDTO>>
    {
        private readonly IRepositoryTarea repositoryTarea;

        public ListarTareasQueryHandler(IRepositoryTarea repositoryTarea)
        {
            this.repositoryTarea = repositoryTarea;
        }

        public async Task<List<TareaDTO>> Handle(ListarTareasQuery request, CancellationToken cancellationToken)
        {
            return (await this.repositoryTarea.Listar(cancellationToken)).Select(t => t.ADto()).ToList();
        }
    }
}
