using IrregularVerbs.DTO.Clientes;
using ClienteDominio = IrregularVerbs.Domain.Clientes.Cliente;

namespace IrregularVerbs.Application.Clientes
{
    internal static class ClienteMapeo
    {
        public static ClienteDTO ADto(this ClienteDominio cliente) => new()
        {
            Id = cliente.Id,
            Nombre = cliente.Nombre,
            Estado = cliente.Estado,
        };
    }
}
