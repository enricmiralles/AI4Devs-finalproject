namespace IrregularVerbs.DTO.MensajeLog
{
    /// <summary>
    /// Navegación del cliente a una página (la envía <c>RegistroNavegacion</c>) para guardarla como estadística de uso. No lleva
    /// el usuario: el servidor lo toma de la sesión.
    /// </summary>
    public class NavegacionClienteDTO
    {
        /// <summary>Ruta de la página, relativa a la raíz de la aplicación y sin consulta ni fragmento (p. ej. <c>/usuarios</c>).</summary>
        public string Direccion { get; set; } = string.Empty;
    }
}
