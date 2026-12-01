namespace IrregularVerbs.DTO.Version
{
    /// <summary>Respuesta de <c>GET /api/version</c>: versión del cliente que sirve el despliegue y estado de la del llamante.</summary>
    public class VersionClienteDTO
    {
        /// <summary>Versión del cliente WebAssembly que sirve el despliegue actual.</summary>
        public string VersionActual { get; set; } = string.Empty;

        /// <summary>
        /// <c>true</c> si la versión que indica el llamante está en la lista de versiones admitidas; <c>false</c> si no está
        /// o el llamante no indica ninguna.
        /// </summary>
        public bool Admitida { get; set; }
    }
}
