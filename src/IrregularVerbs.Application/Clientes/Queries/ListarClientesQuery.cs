using IrregularVerbs.Application.Behaviours.Transaction;
using MediatR;
using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Clientes.IRepositories;
using IrregularVerbs.DTO.Clientes;

namespace IrregularVerbs.Application.Clientes.Queries
{
    /// <summary>Todos los clientes, ordenados por nombre. Basta con tener sesión.</summary>
    [RequiereUsuario]
    [TransactionLevel(Level = TransactionLevel.None)]
    public class ListarClientesQuery : IRequest<List<ClienteDTO>>
    {
    }

    public class ListarClientesQueryHandler : IRequestHandler<ListarClientesQuery, List<ClienteDTO>>
    {
        private readonly IRepositoryCliente repositoryCliente;

        public ListarClientesQueryHandler(IRepositoryCliente repositoryCliente)
        {
            this.repositoryCliente = repositoryCliente;
        }

        public async Task<List<ClienteDTO>> Handle(ListarClientesQuery request, CancellationToken cancellationToken)
        {
            return (await this.repositoryCliente.Listar(cancellationToken)).Select(c => c.ADto()).ToList();
        }
    }
}
