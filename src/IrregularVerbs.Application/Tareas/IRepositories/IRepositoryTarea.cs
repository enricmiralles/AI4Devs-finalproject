using IrregularVerbs.Domain.Tareas;

namespace IrregularVerbs.Application.Tareas.IRepositories
{
    public interface IRepositoryTarea
    {
        /// <summary>Todas las tareas, ordenadas por nombre. Sin seguimiento de cambios.</summary>
        Task<List<Tarea>> Listar(CancellationToken cancellationToken);

        /// <summary>La tarea con ese id (con seguimiento de cambios), o <c>null</c> si no existe.</summary>
        Task<Tarea?> Obtener(long id, CancellationToken cancellationToken);

        /// <summary>El cliente tiene alguna tarea asignada.</summary>
        Task<bool> ExistenParaCliente(long idCliente, CancellationToken cancellationToken);

        /// <summary>Guarda la tarea nueva; al terminar tiene el <c>Id</c> que le ha dado la base de datos.</summary>
        Task Add(Tarea tarea, CancellationToken cancellationToken);

        Task Delete(Tarea tarea, CancellationToken cancellationToken);

        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
