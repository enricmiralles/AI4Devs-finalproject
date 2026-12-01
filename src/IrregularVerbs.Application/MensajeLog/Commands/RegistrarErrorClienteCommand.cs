using IrregularVerbs.Application.Behaviours.Transaction;
using MediatR;
using IrregularVerbs.Application.Behaviours.Authorization;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.MensajeLog.IRepositories;
using IrregularVerbs.DTO.MensajeLog;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;

namespace IrregularVerbs.Application.MensajeLog.Commands
{
    /// <summary>
    /// Registra en el log (<c>MensajeLog</c>, tipo <see cref="TipoAviso.Error"/>) un error no controlado de una página del
    /// cliente. El usuario es el de la sesión, o ninguno si no la hay; nunca se toma de la petición.
    /// </summary>
    // Solo escribe en el contexto de logs: no necesita transacción sobre la BD principal.
    [SinReglasAcceso("Los errores del cliente se registran también sin sesión (páginas públicas); el endpoint limita las peticiones por usuario o IP.")]
    [TransactionLevel(Level = TransactionLevel.None)]
    public class RegistrarErrorClienteCommand : IRequest<Unit>
    {
        public RegistrarErrorClienteCommand(ErrorClienteDTO error)
        {
            this.Error = error;
        }

        public ErrorClienteDTO Error { get; private set; }
    }

    public class RegistrarErrorClienteCommandHandler : IRequestHandler<RegistrarErrorClienteCommand, Unit>
    {
        /// <summary>Prefijo que distingue en <c>LogMensajes</c> los errores del navegador de los del servidor.</summary>
        public const string PrefijoCliente = "[Cliente]";

        private readonly IRepositoryMensajeLog repository;
        private readonly TimeProvider timeProvider;
        private readonly ICurrentUser currentUser;

        public RegistrarErrorClienteCommandHandler(IRepositoryMensajeLog repository, TimeProvider timeProvider, ICurrentUser currentUser)
        {
            this.repository = repository;
            this.timeProvider = timeProvider;
            this.currentUser = currentUser;
        }

        public async Task<Unit> Handle(RegistrarErrorClienteCommand request, CancellationToken cancellationToken)
        {
            // Un cuerpo vacío llega como null (SuppressModelStateInvalidFilter): se trata como un mensaje vacío.
            ErrorClienteDTO error = request.Error ?? new ErrorClienteDTO();
            string mensaje = NormalizacionLogCliente.Recortar(error.Mensaje, NormalizacionLogCliente.LongitudMaximaMensaje);

            if (mensaje.Length == 0)
            {
                throw new ValidationException("LogClienteMensajeObligatorio", string.Empty, null);
            }

            string ruta = NormalizacionLogCliente.Ruta(error.Direccion);
            string detalle = NormalizacionLogCliente.Recortar(error.Detalle, NormalizacionLogCliente.LongitudMaximaDetalle);

            string texto = $"{PrefijoCliente} {(ruta.Length == 0 ? "-" : ruta)} - {mensaje}";

            if (detalle.Length > 0)
            {
                texto += Environment.NewLine + detalle;
            }

            string? usuario = this.currentUser.EstaAutenticado ? this.currentUser.GetUserName() : null;

            await this.repository.Add(new Domain.MensajesLog.MensajeLog(this.timeProvider.GetLocalNow().DateTime, TipoAviso.Error, texto, usuario), cancellationToken);

            return Unit.Value;
        }
    }
}
