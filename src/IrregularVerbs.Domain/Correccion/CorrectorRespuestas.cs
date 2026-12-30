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
        public static CorreccionRespuesta CorregirForma(Verbo verbo, CampoVerbo campo, string? respuesta)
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
                return new CorreccionRespuesta(campo, ResultadoRespuesta.SinResponder, 0m, forma);
            }

            return string.Equals(texto, forma.Palabra1, NormalizadorRespuestas.Comparacion)
                ? new CorreccionRespuesta(campo, ResultadoRespuesta.Correcta, 1m, forma)
                : new CorreccionRespuesta(campo, ResultadoRespuesta.Incorrecta, 0m, forma);
        }
    }
}
