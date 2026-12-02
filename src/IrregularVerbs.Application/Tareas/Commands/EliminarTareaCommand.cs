using MediatR;
using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Tareas.IRepositories;
using IrregularVerbs.Shared.Exceptions;

namespace IrregularVerbs.Application.Tareas.Commands
{
    /// <summary>Elimina una tarea. Basta con tener sesión.</summary>
    [RequiereUsuario]
    public class EliminarTareaCommand : IRequest<Unit>
    {
        public EliminarTareaCommand(long id)
        {
            this.Id = id;
        }

        public long Id { get; private set; }
    }

    public class EliminarTareaCommandHandler : IRequestHandler<EliminarTareaCommand, Unit>
    {
        private readonly IRepositoryTarea repositoryTarea;

        public EliminarTareaCommandHandler(IRepositoryTarea repositoryTarea)
        {
            this.repositoryTarea = repositoryTarea;
        }

        public async Task<Unit> Handle(EliminarTareaCommand request, CancellationToken cancellationToken)
        {
            var tarea = await this.repositoryTarea.Obtener(request.Id, cancellationToken)
                ?? throw new ValidationException("TareaNoEncontrada", string.Empty, null);

            await this.repositoryTarea.Delete(tarea, cancellationToken);

            return Unit.Value;
        }
    }
}
