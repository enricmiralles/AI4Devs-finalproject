using IrregularVerbs.Domain.Common.Entities;
using IrregularVerbs.Domain.Common.Events;
using IrregularVerbs.Domain.Clientes.Events;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;

namespace IrregularVerbs.Domain.Clientes
{
    /// <summary>Cliente (agregado de ejemplo de la plantilla): se identifica por un id y tiene un nombre y un estado.</summary>
    public class Cliente : IAggregateRoot<long>, IHasDomainEvents
    {
        public const int NombreLongitudMaxima = 200;

        private readonly List<DomainEvent> eventsList = new();

        // Constructor para EF Core.
        protected Cliente()
        {
        }

        public Cliente(string nombre, EstadoCliente estado)
        {
            this.Nombre = ValidarNombre(nombre);
            this.Estado = ValidarEstado(estado);
            this.AddDomainEvent(new ClienteCambiadoEvent(this, TipoCambioEntidad.Alta));
        }

        public long Id { get; private set; }

        public string Nombre { get; private set; } = string.Empty;

        public EstadoCliente Estado { get; private set; }

        public IReadOnlyList<DomainEvent> Events => this.eventsList;

        public void ClearEvents()
        {
            this.eventsList.Clear();
        }

        public void AddDomainEvent(DomainEvent domainEvent)
        {
            this.eventsList.Add(domainEvent);
        }

        /// <summary>
        /// Un cliente potencial al que se le asigna una tarea pasa a activo. En cualquier otro estado no cambia nada.
        /// </summary>
        /// <returns><c>true</c> si el estado ha cambiado.</returns>
        public bool ActivarSiEsPotencial()
        {
            if (this.Estado != EstadoCliente.Potencial)
            {
                return false;
            }

            this.Estado = EstadoCliente.Activo;
            this.AddDomainEvent(new ClienteCambiadoEvent(this, TipoCambioEntidad.Modificacion));

            return true;
        }

        /// <summary>
        /// Se llama antes de quitar el cliente del contexto: registra el evento con el que otros agregados pueden rechazar el borrado.
        /// </summary>
        public void PrepararBorrado()
        {
            this.AddDomainEvent(new ClienteEliminadoEvent(this.Id));
            this.AddDomainEvent(new ClienteCambiadoEvent(this, TipoCambioEntidad.Baja));
        }

        public void Editar(string nombre, EstadoCliente estado)
        {
            // Se validan los dos antes de asignar: si uno falla, el cliente no cambia.
            string nombreValido = ValidarNombre(nombre);
            EstadoCliente estadoValido = ValidarEstado(estado);

            this.Nombre = nombreValido;
            this.Estado = estadoValido;
            this.AddDomainEvent(new ClienteCambiadoEvent(this, TipoCambioEntidad.Modificacion));
        }

        private static string ValidarNombre(string? nombre)
        {
            string limpio = nombre?.Trim() ?? string.Empty;

            if (limpio.Length == 0)
            {
                throw new ValidationException("ClienteNombreObligatorio", string.Empty, null);
            }

            if (limpio.Length > NombreLongitudMaxima)
            {
                throw new ValidationException("ClienteNombreLongitud", string.Empty, null);
            }

            return limpio;
        }

        private static EstadoCliente ValidarEstado(EstadoCliente estado)
        {
            if (!Enum.IsDefined(estado))
            {
                throw new ValidationException("ClienteEstadoNoValido", string.Empty, null);
            }

            return estado;
        }
    }
}
