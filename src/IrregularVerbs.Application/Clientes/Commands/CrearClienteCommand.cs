using MediatR;
using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Clientes.IRepositories;
using IrregularVerbs.DTO.Clientes;
using IrregularVerbs.Shared;
using ClienteDominio = IrregularVerbs.Domain.Clientes.Cliente;

namespace IrregularVerbs.Application.Clientes.Commands
{
    /// <summary>Da de alta un cliente. Solo el Administrador.</summary>
    [AuthorizeActions(Rol.Administrador)]
    public class CrearClienteCommand : IRequest<ClienteDTO>
    {
        public CrearClienteCommand(GuardarClienteRequest datos)
        {
            this.Datos = datos;
        }

        public GuardarClienteRequest Datos { get; private set; }
    }

    public class CrearClienteCommandHandler : IRequestHandler<CrearClienteCommand, ClienteDTO>
    {
        private readonly IRepositoryCliente repositoryCliente;

        public CrearClienteCommandHandler(IRepositoryCliente repositoryCliente)
        {
            this.repositoryCliente = repositoryCliente;
        }

        public async Task<ClienteDTO> Handle(CrearClienteCommand request, CancellationToken cancellationToken)
        {
            // Las reglas (nombre obligatorio y longitud, estado válido) las comprueba la entidad.
            var cliente = new ClienteDominio(request.Datos.Nombre, request.Datos.Estado);

            await this.repositoryCliente.Add(cliente, cancellationToken);

            return cliente.ADto();
        }
    }
}
