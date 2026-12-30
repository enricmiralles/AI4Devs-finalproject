using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.Shared;

namespace IrregularVerbs.Domain.Correccion
{
    /// <summary>Corrección de lo que responde el alumno, con el mismo criterio en la práctica y en la prueba.</summary>
    public static class CorrectorRespuestas
    {
        /// <summary>Los campos que se completan y se corrigen: todos menos el que se da como pista.</summary>
        public static IReadOnlyList<CampoVerbo> CamposACompletar(CampoVerbo pista) =>
            Enum.GetValues<CampoVerbo>().Where(campo => campo != pista).ToList();

        /// <summary>
        /// Corrige una forma de una sola palabra con el verbo tal como está en el catálogo. La traducción y las formas de dos
        /// palabras no se admiten.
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

            if (forma.Combinacion != CombinacionPalabras.Una)
            {
                throw new NotSupportedException("Las formas de dos palabras todavía no se corrigen.");
            }

            string texto = NormalizadorRespuestas.Normalizar(respuesta);

            if (texto.Length == 0)
            {
                return new CorreccionForma(campo, ResultadoRespuesta.SinResponder, 0m, forma);
            }

            return string.Equals(texto, forma.Palabra1, NormalizadorRespuestas.Comparacion)
                ? new CorreccionForma(campo, ResultadoRespuesta.Correcta, 1m, forma)
                : new CorreccionForma(campo, ResultadoRespuesta.Incorrecta, 0m, forma);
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

        // El punto volado se puede escribir como un punto. Solo en la traducción: las formas no llevan ninguno.
        private static string NormalizarTraduccion(string? texto) =>
            NormalizadorRespuestas.Normalizar(texto).Replace('·', '.');
    }
}
