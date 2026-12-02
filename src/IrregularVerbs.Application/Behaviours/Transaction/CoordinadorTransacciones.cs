namespace IrregularVerbs.Application.Behaviours.Transaction
{
    /// <summary>
    /// Coordina los requests de MediatR que comparten el <c>IGenericApplicationDbContext</c> scoped (uno por petición HTTP o
    /// por circuito de Blazor Server), para que dos requests concurrentes nunca compartan transacción.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Un request raíz (el que no se envía desde dentro de otro) espera su turno con <see cref="EsperarTurnoAsync"/> y marca
    /// su flujo asíncrono con <see cref="Abrir"/>: los requests anidados (los que envía su handler, sus eventos de dominio...)
    /// heredan la marca y se unen a su transacción sin esperar. Un request concurrente (p. ej. otro componente de la misma
    /// página de render estático, o otro evento del mismo circuito) no la ve: es otra raíz y espera a que termine la primera.
    /// </para>
    /// <para>
    /// Sin esta coordinación, el segundo request veía la transacción del primero en el <c>DbContext</c>, se unía a ella y,
    /// cuando el primero hacía commit, consultaba con una transacción cerrada (Npgsql: <c>Transaction is already
    /// completed</c>) o usaba el <c>DbContext</c> a la vez que el primero, que no lo admite.
    /// </para>
    /// </remarks>
    public interface ICoordinadorTransacciones
    {
        /// <summary>True si el flujo asíncrono actual pertenece a un request raíz en curso (el request actual es anidado).</summary>
        bool EnAmbito { get; }

        /// <summary>Espera a que no haya ningún otro request raíz en curso en este scope.</summary>
        Task EsperarTurnoAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Marca el flujo asíncrono actual como el de un request raíz. MUST llamarse desde el método que después ejecuta el
        /// request (no desde un método <c>async</c> intermedio: la marca no volvería al llamador) y tras
        /// <see cref="EsperarTurnoAsync"/>.
        /// </summary>
        AmbitoTransaccion Abrir();

        /// <summary>Quita la marca del flujo y cede el turno al siguiente request raíz.</summary>
        void Cerrar(AmbitoTransaccion ambito);
    }

    /// <summary>Marca del flujo asíncrono de un request raíz en curso.</summary>
    public sealed class AmbitoTransaccion
    {
        internal AmbitoTransaccion()
        {
        }

        /// <summary>
        /// False en cuanto el request raíz termina: una tarea que hubiera heredado la marca y siguiera viva después (p. ej.
        /// lanzada sin esperarla) ya no se considera anidada y espera su turno.
        /// </summary>
        public bool Activo { get; internal set; } = true;
    }

    /// <inheritdoc cref="ICoordinadorTransacciones"/>
    public sealed class CoordinadorTransacciones : ICoordinadorTransacciones, IDisposable
    {
        private readonly SemaphoreSlim turno = new(1, 1);

        // Instancia por scope: cada coordinador tiene su propia marca.
        private readonly AsyncLocal<AmbitoTransaccion?> ambitoActual = new();

        public bool EnAmbito => this.ambitoActual.Value is { Activo: true };

        public Task EsperarTurnoAsync(CancellationToken cancellationToken) => this.turno.WaitAsync(cancellationToken);

        // Método síncrono: la asignación de AsyncLocal queda en el flujo del llamador.
        public AmbitoTransaccion Abrir()
        {
            var ambito = new AmbitoTransaccion();
            this.ambitoActual.Value = ambito;

            return ambito;
        }

        public void Cerrar(AmbitoTransaccion ambito)
        {
            ArgumentNullException.ThrowIfNull(ambito);

            ambito.Activo = false;
            if (ReferenceEquals(this.ambitoActual.Value, ambito))
            {
                this.ambitoActual.Value = null;
            }

            this.turno.Release();
        }

        public void Dispose() => this.turno.Dispose();
    }
}
