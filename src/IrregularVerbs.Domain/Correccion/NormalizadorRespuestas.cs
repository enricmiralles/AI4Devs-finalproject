using System.Text;

namespace IrregularVerbs.Domain.Correccion
{
    /// <summary>
    /// Deja una respuesta como se compara: sin las diferencias que no cuentan (espacios de sobra, puntuación final y tipo de
    /// apóstrofo). Los acentos se conservan y las mayúsculas se ignoran al comparar, con <see cref="Comparacion"/>.
    /// </summary>
    public static class NormalizadorRespuestas
    {
        public const StringComparison Comparacion = StringComparison.OrdinalIgnoreCase;

        // Lo que los teclados escriben en lugar del apóstrofo: comillas simples, acentos sueltos, la letra modificadora y
        // la prima.
        private static readonly char[] Apostrofos = ['’', '‘', '´', '`', 'ʼ', '′'];

        private static readonly char[] FinalIgnorado = [' ', '.', ',', ';', ':', '!', '?'];

        public static string Normalizar(string? respuesta)
        {
            // Forma compuesta: una letra acentuada escrita como letra más acento se trata como una sola letra.
            string texto = (respuesta ?? string.Empty).Normalize(NormalizationForm.FormC);

            foreach (char apostrofo in Apostrofos)
            {
                texto = texto.Replace(apostrofo, '\'');
            }

            string sinEspaciosDeSobra = string.Join(' ', texto.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

            return sinEspaciosDeSobra.TrimEnd(FinalIgnorado);
        }
    }
}
