namespace IrregularVerbs.Application.MensajeLog
{
    /// <summary>
    /// Limpieza de los datos que envía el cliente a los commands de log (<c>RegistrarErrorClienteCommand</c>,
    /// <c>RegistrarNavegacionClienteCommand</c>). Los envía el navegador sin pasar por ningún formulario, así que se recortan
    /// en lugar de rechazarlos: un error demasiado largo se sigue registrando.
    /// </summary>
    internal static class NormalizacionLogCliente
    {
        /// <summary>Longitud máxima de una ruta.</summary>
        public const int LongitudMaximaRuta = 500;

        /// <summary>Longitud máxima del mensaje de error.</summary>
        public const int LongitudMaximaMensaje = 2000;

        /// <summary>Longitud máxima del detalle técnico (traza de la pila).</summary>
        public const int LongitudMaximaDetalle = 8000;

        /// <summary>El texto sin espacios en los extremos y como mucho con <paramref name="longitudMaxima"/> caracteres.</summary>
        public static string Recortar(string? texto, int longitudMaxima)
        {
            string limpio = (texto ?? string.Empty).Trim();

            return limpio.Length <= longitudMaxima ? limpio : limpio[..longitudMaxima];
        }

        /// <summary>
        /// Ruta relativa a la raíz de la aplicación, empezando por <c>/</c> y sin consulta ni fragmento: la consulta puede llevar
        /// datos personales o códigos de un solo uso (p. ej. <c>returnUrl</c> o el código de confirmación de una cuenta).
        /// Cadena vacía si no hay ruta.
        /// </summary>
        public static string Ruta(string? direccion)
        {
            string ruta = (direccion ?? string.Empty).Trim();
            int corte = ruta.IndexOfAny(['?', '#']);

            if (corte >= 0)
            {
                ruta = ruta[..corte];
            }

            if (ruta.Length == 0)
            {
                return string.Empty;
            }

            return Recortar(ruta.StartsWith('/') ? ruta : "/" + ruta, LongitudMaximaRuta);
        }
    }
}
