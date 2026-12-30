namespace IrregularVerbs.Domain.Correccion
{
    /// <summary>
    /// Nota de una prueba: el porcentaje de puntos obtenidos sobre los posibles. Es orientativa y no tiene valor académico.
    /// </summary>
    /// <param name="PuntosObtenidos">Suma de los puntos de las respuestas, sin redondear.</param>
    /// <param name="PuntosPosibles">Uno por cada respuesta que había que completar.</param>
    /// <param name="Exacta">De 0 a 100. Es la que se guarda y se compara.</param>
    /// <param name="Mostrada">La exacta redondeada a un entero, con las medias hacia arriba.</param>
    public sealed record NotaPrueba(decimal PuntosObtenidos, int PuntosPosibles, decimal Exacta, int Mostrada)
    {
        // Los de la nota guardada. Sin este redondeo, los tercios de punto podrían bajar una nota que es justo x,5.
        private const int Decimales = 6;

        /// <summary>
        /// Calcula la nota con las correcciones de todas las respuestas que había que completar, también las que están en
        /// blanco. La pista no se corrige, así que no cuenta.
        /// </summary>
        public static NotaPrueba Calcular(IEnumerable<CorreccionRespuesta> correcciones)
        {
            decimal[] puntos = correcciones.Select(correccion => correccion.Puntos).ToArray();

            if (puntos.Length == 0)
            {
                throw new ArgumentException("No hay ninguna respuesta que puntuar.", nameof(correcciones));
            }

            decimal obtenidos = puntos.Sum();
            decimal exacta = Math.Round(obtenidos * 100 / puntos.Length, Decimales, MidpointRounding.AwayFromZero);
            int mostrada = (int)Math.Round(exacta, 0, MidpointRounding.AwayFromZero);

            return new NotaPrueba(obtenidos, puntos.Length, exacta, mostrada);
        }
    }
}
