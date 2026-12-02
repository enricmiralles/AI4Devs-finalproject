using Microsoft.Extensions.Logging;

namespace IrregularVerbs.Application.Behaviours.Transaction
{
    /// <inheritdoc cref="IAccionesPostCommit"/>
    public sealed class AccionesPostCommit : IAccionesPostCommit
    {
        private readonly Queue<Func<CancellationToken, Task>> pendientes = new();
        private readonly ILogger<AccionesPostCommit> logger;
        private bool ejecutando;

        public AccionesPostCommit(ILogger<AccionesPostCommit> logger)
        {
            this.logger = logger;
        }

        public void Encolar(Func<CancellationToken, Task> accion)
        {
            ArgumentNullException.ThrowIfNull(accion);

            this.pendientes.Enqueue(accion);
        }

        public async Task EjecutarPendientesAsync(CancellationToken cancellationToken)
        {
            if (this.ejecutando)
            {
                // Una acción post-commit ha lanzado otro request y el pipeline ha vuelto a entrar aquí.
                return;
            }

            this.ejecutando = true;
            try
            {
                while (this.pendientes.Count > 0)
                {
                    Func<CancellationToken, Task> accion = this.pendientes.Dequeue();
                    try
                    {
                        await accion(cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        // Los datos ya están confirmados en base de datos: un fallo aquí (p.ej. Graph no
                        // responde) no puede tumbar la petición ni deshacer el commit. Se registra y se
                        // continúa con el resto de acciones.
                        this.logger.LogError(ex, "Error ejecutando una acción post-commit.");
                    }
                }
            }
            finally
            {
                this.ejecutando = false;
            }
        }

        public void Descartar()
        {
            if (this.ejecutando)
            {
                return;
            }

            this.pendientes.Clear();
        }
    }
}
