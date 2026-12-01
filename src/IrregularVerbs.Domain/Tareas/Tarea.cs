using IrregularVerbs.Domain.Common.Entities;
using IrregularVerbs.Domain.Common.Events;
using IrregularVerbs.Domain.Tareas.Events;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;

namespace IrregularVerbs.Domain.Tareas
{
    /// <summary>
    /// Tarea (agregado de ejemplo de la plantilla): tiene un nombre, un estado y un cliente asignado, que referencia solo por su id
    /// porque Cliente es otro agregado.
    /// </summary>
    public class Tarea : IAggregateRoot<long>, IHasDomainEvents
    {
        public const int NombreLongitudMaxima = 200;

        private readonly List<DomainEvent> eventsList = new();

        // Constructor para EF Core.
        protected Tarea()
        {
        }

        public Tarea(string nombre, EstadoTarea estado, long idCliente)
        {
            this.Nombre = ValidarNombre(nombre);
            this.Estado = ValidarEstado(estado);
            this.IdCliente = ValidarCliente(idCliente);

            this.AddDomainEvent(new TareaCreadaEvent(this.IdCliente));
        }

        public long Id { get; private set; }

        public string Nombre { get; private set; } = string.Empty;

        public EstadoTarea Estado { get; private set; }

        public long IdCliente { get; private set; }

        public IReadOnlyList<DomainEvent> Events => this.eventsList;

        public void ClearEvents()
        {
            this.eventsList.Clear();
        }

        public void AddDomainEvent(DomainEvent domainEvent)
        {
            this.eventsList.Add(domainEvent);
        }

        public void Editar(string nombre, EstadoTarea estado, long idCliente)
        {
            // Se validan los tres antes de asignar: si uno falla, la tarea no cambia.
            string nombreValido = ValidarNombre(nombre);
            EstadoTarea estadoValido = ValidarEstado(estado);
            long clienteValido = ValidarCliente(idCliente);

            this.Nombre = nombreValido;
            this.Estado = estadoValido;
            this.IdCliente = clienteValido;
        }

        private static string ValidarNombre(string? nombre)
        {
            string limpio = nombre?.Trim() ?? string.Empty;

            if (limpio.Length == 0)
            {
                throw new ValidationException("TareaNombreObligatorio", string.Empty, null);
            }

            if (limpio.Length > NombreLongitudMaxima)
            {
                throw new ValidationException("TareaNombreLongitud", string.Empty, null);
            }

            return limpio;
        }

        private static EstadoTarea ValidarEstado(EstadoTarea estado)
        {
            if (!Enum.IsDefined(estado))
            {
                throw new ValidationException("TareaEstadoNoValido", string.Empty, null);
            }

            return estado;
        }

        private static long ValidarCliente(long idCliente)
        {
            if (idCliente <= 0)
            {
                throw new ValidationException("ClienteNoEncontrado", string.Empty, null);
            }

            return idCliente;
        }
    }
}
