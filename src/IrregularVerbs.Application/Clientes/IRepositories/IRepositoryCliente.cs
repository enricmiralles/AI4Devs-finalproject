using IrregularVerbs.Domain.Clientes;

namespace IrregularVerbs.Application.Clientes.IRepositories
{
    public interface IRepositoryCliente
    {
        /// <summary>Todos los clientes, ordenados por nombre. Sin seguimiento de cambios.</summary>
        Task<List<Cliente>> Listar(CancellationToken cancellationToken);

        /// <summary>El cliente con ese id (con seguimiento de cambios), o <c>null</c> si no existe.</summary>
        Task<Cliente?> Obtener(long id, CancellationToken cancellationToken);

        /// <summary>Guarda el cliente nuevo; al terminar tiene el <c>Id</c> que le ha dado la base de datos.</summary>
        Task Add(Cliente cliente, CancellationToken cancellationToken);

        Task Delete(Cliente cliente, CancellationToken cancellationToken);

        Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
