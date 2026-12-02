using MediatR;
using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Clientes.IRepositories;
using IrregularVerbs.DTO.Clientes;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;

namespace IrregularVerbs.Application.Clientes.Commands
{
    /// <summary>Cambia el nombre y el estado de un cliente. Solo el Administrador.</summary>
    [AuthorizeActions(Rol.Administrador)]
    public class ActualizarClienteCommand : IRequest<ClienteDTO>
    {
        public ActualizarClienteCommand(long id, GuardarClienteRequest datos)
        {
            this.Id = id;
            this.Datos = datos;
        }

        public long Id { get; private set; }

        public GuardarClienteRequest Datos { get; private set; }
    }

    public class ActualizarClienteCommandHandler : IRequestHandler<ActualizarClienteCommand, ClienteDTO>
    {
        private readonly IRepositoryCliente repositoryCliente;

        public ActualizarClienteCommandHandler(IRepositoryCliente repositoryCliente)
        {
            this.repositoryCliente = repositoryCliente;
        }

        public async Task<ClienteDTO> Handle(ActualizarClienteCommand request, CancellationToken cancellationToken)
        {
            var cliente = await this.repositoryCliente.Obtener(request.Id, cancellationToken)
                ?? throw new ValidationException("ClienteNoEncontrado", string.Empty, null);

            cliente.Editar(request.Datos.Nombre, request.Datos.Estado);

            await this.repositoryCliente.SaveChangesAsync(cancellationToken);

            return cliente.ADto();
        }
    }
}
