using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.Shared;

namespace IrregularVerbs.Domain.Correccion
{
    /// <summary>Corrección de lo que responde el alumno, con el mismo criterio en la práctica y en la prueba.</summary>
    public static class CorrectorRespuestas
    {
        private const decimal ValorConErrorLeve = 0.5m;

        private static readonly char[] SeparadoresPalabras = [' ', '/', ','];

        // Escritas sueltas separan palabras y no cuentan como una. Ninguna forma del catálogo es una de ellas.
        private static readonly string[] PalabrasSeparadoras = ["o", "or", "y", "i", "and"];

        /// <summary>Los campos que se completan y se corrigen: todos menos el que se da como pista.</summary>
        public static IReadOnlyList<CampoVerbo> CamposACompletar(CampoVerbo pista) =>
            Enum.GetValues<CampoVerbo>().Where(campo => campo != pista).ToList();

        /// <summary>
        /// Corrige una forma palabra a palabra con el verbo tal como está en el catálogo. Los puntos son la suma de lo que
        /// vale cada palabra del catálogo (1 bien escrita, 1/2 con un error leve), dividida por el mayor de estos dos
        /// números: las que pide la forma o las escritas. La traducción no se admite.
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

            decimal acertadas = SumarAciertos(verbo, forma, escritas);

            // Con dos alternativas se pide una, así que dar las dos (2 de 2 escritas) no resta.
            int pedidas = forma.Combinacion == CombinacionPalabras.Ambas ? 2 : 1;
            decimal puntos = acertadas / Math.Max(pedidas, escritas.Length);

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
        /// respuesta entera. Con un solo error leve respecto de alguna es parcialmente correcta. Se muestra la traducción
        /// con la que coincide o a la que se parece y, si es incorrecta, la principal.
        /// </summary>
        public static CorreccionTraduccion CorregirTraduccion(Verbo verbo, string? respuesta)
        {
            string principal = verbo.TraduccionPrincipal!.Texto;
            string texto = NormalizarTraduccion(respuesta);

            if (texto.Length == 0)
            {
                return new CorreccionTraduccion(ResultadoRespuesta.SinResponder, 0m, principal);
            }

            // Con varias candidatas se muestra la principal y, si no está entre ellas, la de menor id.
            List<TraduccionVerbo> candidatas = verbo.Traducciones
                .OrderByDescending(t => t.EsPrincipal)
                .ThenBy(t => t.Id)
                .ToList();

            TraduccionVerbo? exacta = candidatas
                .FirstOrDefault(t => string.Equals(texto, NormalizarTraduccion(t.Texto), NormalizadorRespuestas.Comparacion));

            if (exacta is not null)
            {
                return new CorreccionTraduccion(ResultadoRespuesta.Correcta, 1m, exacta.Texto);
            }

            TraduccionVerbo? parecida = candidatas
                .FirstOrDefault(t => ErrorLeve.Es(texto, NormalizarTraduccion(t.Texto)));

            return parecida is null
                ? new CorreccionTraduccion(ResultadoRespuesta.Incorrecta, 0m, principal)
                : new CorreccionTraduccion(ResultadoRespuesta.Parcial, ValorConErrorLeve, parecida.Texto);
        }

        // Cada palabra del catálogo y cada palabra escrita se usan una vez: con dos, se toma el reparto que más suma.
        private static decimal SumarAciertos(Verbo verbo, FormaVerbo forma, string[] escritas)
        {
            // Una palabra que es otra forma del verbo no es un despiste: solo puntúa si está bien escrita.
            string?[] delVerbo = verbo.Formas.SelectMany(f => new[] { f.Palabra1, f.Palabra2 }).ToArray();

            decimal Valor(string palabra, int indice) =>
                string.Equals(escritas[indice], palabra, NormalizadorRespuestas.Comparacion) ? 1m
                : !delVerbo.Contains(escritas[indice], StringComparer.OrdinalIgnoreCase)
                    && ErrorLeve.Es(escritas[indice], palabra) ? ValorConErrorLeve
                : 0m;

            IEnumerable<int> indices = Enumerable.Range(0, escritas.Length);

            if (forma.Palabra2 is null)
            {
                return indices.Max(i => Valor(forma.Palabra1, i));
            }

            // El índice -1 deja la palabra del catálogo sin ninguna escrita.
            int[] repartos = [-1, .. indices];

            return repartos.Max(primera => repartos
                .Where(segunda => segunda != primera || segunda < 0)
                .Max(segunda => (primera < 0 ? 0m : Valor(forma.Palabra1, primera))
                    + (segunda < 0 ? 0m : Valor(forma.Palabra2, segunda))));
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
