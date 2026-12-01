namespace IrregularVerbs.Application.Interfaces
{
    /// <summary>
    /// Versiones del cliente WebAssembly que admite el servidor. La lista sale de la configuración (entrada <c>Version</c>)
    /// y un cambio se aplica sin reiniciar.
    /// </summary>
    public interface IVersionesCliente
    {
        /// <summary>Versión del cliente que sirve el despliegue actual.</summary>
        string VersionActual { get; }

        /// <summary>La versión está en la lista de versiones admitidas (comparación exacta).</summary>
        bool EstaAdmitida(string? version);
    }
}
