using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.Shared;

namespace IrregularVerbs.Domain.Correccion
{
    /// <summary>Corrección de lo que responde el alumno, con el mismo criterio en la práctica y en la prueba.</summary>
    public static class CorrectorRespuestas
    {
        private static readonly char[] SeparadoresPalabras = [' ', '/', ','];

        // Escritas sueltas separan palabras y no cuentan como una. Ninguna forma del catálogo es una de ellas.
        private static readonly string[] PalabrasSeparadoras = ["o", "or", "y", "i", "and"];

        /// <summary>Los campos que se completan y se corrigen: todos menos el que se da como pista.</summary>
        public static IReadOnlyList<CampoVerbo> CamposACompletar(CampoVerbo pista) =>
            Enum.GetValues<CampoVerbo>().Where(campo => campo != pista).ToList();

        /// <summary>
        /// Corrige una forma palabra a palabra con el verbo tal como está en el catálogo. Los puntos son las palabras del
        /// catálogo acertadas, una vez cada una, divididas por el mayor de estos dos números: las que pide la forma o las
        /// escritas. La traducción no se admite.
        /// </summary>
        public static CorreccionForma CorregirForma(Verbo verbo, CampoVerbo campo, string? respuesta)
        {
            FormaVerbo forma = campo switch
            {
                CampoVerbo.Infinitivo => verbo.Infinitivo,
                CampoVerbo.PasadoSimple => verbo.PasadoSimple,
                CampoVerbo.Participio => verbo.Participio,
                _ => throw new ArgumentOutOfRangeException(nameof(campo), campo, "No es una forma del verbo."),
            };

            string[] escritas = SepararPalabras(respuesta);

            if (escritas.Length == 0)
            {
                return new CorreccionForma(campo, ResultadoRespuesta.SinResponder, 0m, forma);
            }

            int acertadas = new[] { forma.Palabra1, forma.Palabra2 }
                .Count(palabra => palabra is not null
                    && escritas.Any(escrita => string.Equals(escrita, palabra, NormalizadorRespuestas.Comparacion)));

            // Con dos alternativas se pide una, así que dar las dos (2 de 2 escritas) no resta.
            int pedidas = forma.Combinacion == CombinacionPalabras.Ambas ? 2 : 1;
            decimal puntos = (decimal)acertadas / Math.Max(pedidas, escritas.Length);

            ResultadoRespuesta resultado = puntos switch
            {
                1m => ResultadoRespuesta.Correcta,
                0m => ResultadoRespuesta.Incorrecta,
                _ => ResultadoRespuesta.Parcial,
            };

            return new CorreccionForma(campo, resultado, puntos, forma);
        }

        /// <summary>
        /// Corrige la traducción: vale cualquiera de las del catálogo, sin tener en cuenta el idioma, y se compara la
        /// respuesta entera. Si es correcta se muestra la traducción con la que coincide y, si no, la principal.
        /// </summary>
        public static CorreccionTraduccion CorregirTraduccion(Verbo verbo, string? respuesta)
        {
            string principal = verbo.TraduccionPrincipal!.Texto;
            string texto = NormalizarTraduccion(respuesta);

            if (texto.Length == 0)
            {
                return new CorreccionTraduccion(ResultadoRespuesta.SinResponder, 0m, principal);
            }

            // Si coincide con varias, se muestra la principal y, si no está entre ellas, la de menor id.
            TraduccionVerbo? coincidente = verbo.Traducciones
                .OrderByDescending(t => t.EsPrincipal)
                .ThenBy(t => t.Id)
                .FirstOrDefault(t => string.Equals(texto, NormalizarTraduccion(t.Texto), NormalizadorRespuestas.Comparacion));

            return coincidente is null
                ? new CorreccionTraduccion(ResultadoRespuesta.Incorrecta, 0m, principal)
                : new CorreccionTraduccion(ResultadoRespuesta.Correcta, 1m, coincidente.Texto);
        }

        private static string[] SepararPalabras(string? respuesta) =>
            NormalizadorRespuestas.Normalizar(respuesta)
                .Split(SeparadoresPalabras, StringSplitOptions.RemoveEmptyEntries)
                .Where(palabra => !PalabrasSeparadoras.Contains(palabra, StringComparer.OrdinalIgnoreCase))
                .ToArray();

        // El punto volado se puede escribir como un punto. Solo en la traducción: las formas no llevan ninguno.
        private static string NormalizarTraduccion(string? texto) =>
            NormalizadorRespuestas.Normalizar(texto).Replace('·', '.');
    }
}
