using IrregularVerbs.Application.Behaviours.Transaction;
using MediatR;
using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Clientes.IRepositories;
using IrregularVerbs.DTO.Clientes;
using IrregularVerbs.Shared.Exceptions;

namespace IrregularVerbs.Application.Clientes.Queries
{
    /// <summary>Un cliente por su id. Basta con tener sesión.</summary>
    [RequiereUsuario]
    [TransactionLevel(Level = TransactionLevel.None)]
    public class ObtenerClienteQuery : IRequest<ClienteDTO>
    {
        public ObtenerClienteQuery(long id)
        {
            this.Id = id;
        }

        public long Id { get; private set; }
    }

    public class ObtenerClienteQueryHandler : IRequestHandler<ObtenerClienteQuery, ClienteDTO>
    {
        private readonly IRepositoryCliente repositoryCliente;

        public ObtenerClienteQueryHandler(IRepositoryCliente repositoryCliente)
        {
            this.repositoryCliente = repositoryCliente;
        }

        public async Task<ClienteDTO> Handle(ObtenerClienteQuery request, CancellationToken cancellationToken)
        {
            var cliente = await this.repositoryCliente.Obtener(request.Id, cancellationToken)
                ?? throw new ValidationException("ClienteNoEncontrado", string.Empty, null);

            return cliente.ADto();
        }
    }
}
