using IrregularVerbs.Application.Behaviours.Transaction;
using MediatR;
using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.MensajeLog.IRepositories;
using IrregularVerbs.DTO.MensajeLog;
using IrregularVerbs.Shared.Exceptions;

namespace IrregularVerbs.Application.MensajeLog.Commands
{
    /// <summary>
    /// Guarda como estadística de uso (<c>EstadisticaUso</c>) la navegación del cliente a una página. Se guarda solo la ruta, sin
    /// consulta ni fragmento. El usuario es el de la sesión, o ninguno si no la hay; nunca se toma de la petición.
    /// </summary>
    // Solo escribe en el contexto de logs: no necesita transacción sobre la BD principal.
    [SinReglasAcceso("Las navegaciones se registran también sin sesión (páginas públicas); el endpoint limita las peticiones por usuario o IP.")]
    [TransactionLevel(Level = TransactionLevel.None)]
    public class RegistrarNavegacionClienteCommand : IRequest<Unit>
    {
        public RegistrarNavegacionClienteCommand(NavegacionClienteDTO navegacion)
        {
            this.Navegacion = navegacion;
        }

        public NavegacionClienteDTO Navegacion { get; private set; }
    }

    public class RegistrarNavegacionClienteCommandHandler : IRequestHandler<RegistrarNavegacionClienteCommand, Unit>
    {
        private readonly IRepositoryMensajeLog repository;
        private readonly TimeProvider timeProvider;
        private readonly ICurrentUser currentUser;

        public RegistrarNavegacionClienteCommandHandler(IRepositoryMensajeLog repository, TimeProvider timeProvider, ICurrentUser currentUser)
        {
            this.repository = repository;
            this.timeProvider = timeProvider;
            this.currentUser = currentUser;
        }

        public async Task<Unit> Handle(RegistrarNavegacionClienteCommand request, CancellationToken cancellationToken)
        {
            // Un cuerpo vacío llega como null (SuppressModelStateInvalidFilter): se trata como una ruta vacía.
            string ruta = NormalizacionLogCliente.Ruta(request.Navegacion?.Direccion);

            if (ruta.Length == 0)
            {
                throw new ValidationException("LogClienteDireccionObligatoria", string.Empty, null);
            }

            string? usuario = this.currentUser.EstaAutenticado ? this.currentUser.GetUserName() : null;

            await this.repository.Add(new Domain.MensajesLog.EstadisticaUso(this.timeProvider.GetLocalNow().DateTime, ruta, usuario), cancellationToken);

            return Unit.Value;
        }
    }
}
