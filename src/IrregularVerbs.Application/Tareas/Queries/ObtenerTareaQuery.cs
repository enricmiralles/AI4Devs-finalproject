using IrregularVerbs.Application.Behaviours.Transaction;
using MediatR;
using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Tareas.IRepositories;
using IrregularVerbs.DTO.Tareas;
using IrregularVerbs.Shared.Exceptions;

namespace IrregularVerbs.Application.Tareas.Queries
{
    /// <summary>Una tarea por su id. Basta con tener sesión.</summary>
    [RequiereUsuario]
    [TransactionLevel(Level = TransactionLevel.None)]
    public class ObtenerTareaQuery : IRequest<TareaDTO>
    {
        public ObtenerTareaQuery(long id)
        {
            this.Id = id;
        }

        public long Id { get; private set; }
    }

    public class ObtenerTareaQueryHandler : IRequestHandler<ObtenerTareaQuery, TareaDTO>
    {
        private readonly IRepositoryTarea repositoryTarea;

        public ObtenerTareaQueryHandler(IRepositoryTarea repositoryTarea)
        {
            this.repositoryTarea = repositoryTarea;
        }

        public async Task<TareaDTO> Handle(ObtenerTareaQuery request, CancellationToken cancellationToken)
        {
            var tarea = await this.repositoryTarea.Obtener(request.Id, cancellationToken)
                ?? throw new ValidationException("TareaNoEncontrada", string.Empty, null);

            return tarea.ADto();
        }
    }
}
