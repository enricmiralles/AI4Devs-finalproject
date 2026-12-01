using MediatR;
using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Clientes.IRepositories;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;

namespace IrregularVerbs.Application.Clientes.Commands
{
    /// <summary>Elimina un cliente. Solo el Administrador.</summary>
    [AuthorizeActions(Rol.Administrador)]
    public class EliminarClienteCommand : IRequest<Unit>
    {
        public EliminarClienteCommand(long id)
        {
            this.Id = id;
        }

        public long Id { get; private set; }
    }

    public class EliminarClienteCommandHandler : IRequestHandler<EliminarClienteCommand, Unit>
    {
        private readonly IRepositoryCliente repositoryCliente;

        public EliminarClienteCommandHandler(IRepositoryCliente repositoryCliente)
        {
            this.repositoryCliente = repositoryCliente;
        }

        public async Task<Unit> Handle(EliminarClienteCommand request, CancellationToken cancellationToken)
        {
            var cliente = await this.repositoryCliente.Obtener(request.Id, cancellationToken)
                ?? throw new ValidationException("ClienteNoEncontrado", string.Empty, null);

            // Otros agregados (las tareas) pueden rechazar el borrado al guardar.
            cliente.PrepararBorrado();

            await this.repositoryCliente.Delete(cliente, cancellationToken);

            return Unit.Value;
        }
    }
}
