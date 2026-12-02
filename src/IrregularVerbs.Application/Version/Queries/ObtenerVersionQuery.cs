using IrregularVerbs.Application.Behaviours.Transaction;
using MediatR;
using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.DTO.Version;

namespace IrregularVerbs.Application.Version.Queries
{
    /// <summary>
    /// Versión del cliente que sirve el despliegue y si la que indica el llamante está admitida. Consulta pública (la usa el
    /// aviso de versión nueva incluso sin sesión).
    /// </summary>
    /// <param name="VersionLlamante">Versión que indica el llamante (cabecera <c>X-Version-Cliente</c>), si la indica.</param>
    [SinReglasAcceso("Consulta pública de la versión vigente del cliente: la usa el aviso de versión nueva, también sin sesión.")]
    [TransactionLevel(Level = TransactionLevel.None)]
    public record ObtenerVersionQuery(string? VersionLlamante) : IRequest<VersionClienteDTO>;

    public class ObtenerVersionQueryHandler : IRequestHandler<ObtenerVersionQuery, VersionClienteDTO>
    {
        private readonly IVersionesCliente versiones;

        public ObtenerVersionQueryHandler(IVersionesCliente versiones)
        {
            this.versiones = versiones;
        }

        public Task<VersionClienteDTO> Handle(ObtenerVersionQuery request, CancellationToken cancellationToken)
            => Task.FromResult(new VersionClienteDTO
            {
                VersionActual = this.versiones.VersionActual,
                Admitida = this.versiones.EstaAdmitida(request.VersionLlamante),
            });
    }
}
