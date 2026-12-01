namespace IrregularVerbs.DTO.MensajeLog
{
    /// <summary>
    /// Error no controlado de una página del cliente (lo envía <c>ErrorBoundaryPlataforma</c>) para registrarlo en el log del
    /// servidor. No lleva el usuario: el servidor lo toma de la sesión.
    /// </summary>
    public class ErrorClienteDTO
    {
        /// <summary>Mensaje de la excepción.</summary>
        public string Mensaje { get; set; } = string.Empty;

        /// <summary>Detalle técnico de la excepción (tipo y traza de la pila).</summary>
        public string? Detalle { get; set; }

        /// <summary>Dirección de la página en la que se ha producido el error, relativa a la raíz de la aplicación.</summary>
        public string? Direccion { get; set; }
    }
}
