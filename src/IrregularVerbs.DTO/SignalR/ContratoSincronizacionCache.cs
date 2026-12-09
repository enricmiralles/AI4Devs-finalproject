namespace IrregularVerbs.DTO.SignalR
{
    /// <summary>
    /// Nombres que comparten el servidor y el cliente para la sincronización de la caché por SignalR (ADR-T-0003).
    /// </summary>
    public static class ContratoSincronizacionCache
    {
        /// <summary>Ruta del hub de SignalR de la aplicación.</summary>
        public const string RutaHub = "/IrregularVerbsHub";

        /// <summary>Método del hub que reciben los clientes con un <see cref="CambioEntidadDto"/>.</summary>
        public const string MetodoEntidadCambiada = "EntidadCambiada";

        /// <summary>
        /// Cabecera con la que el cliente identifica su conexión de sincronización en cada llamada a <c>/api/*</c>: el servidor
        /// no le envía el aviso de los cambios que hace él mismo (ya ha invalidado su caché al recibir la respuesta).
        /// </summary>
        public const string CabeceraConexion = "X-Conexion-Sincronizacion";
    }
}
