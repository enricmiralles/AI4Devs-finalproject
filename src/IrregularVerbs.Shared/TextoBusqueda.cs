using System.Globalization;
using System.Text;

namespace IrregularVerbs.Shared
{
    /// <summary>
    /// Comparación de texto para las búsquedas de la plataforma: no distingue mayúsculas de minúsculas ni palabras con o sin
    /// acento («nuria» encuentra «Núria» y al revés). Es lógica pura: la usan tanto el servidor como el cliente.
    /// </summary>
    public static class TextoBusqueda
    {
        private const CompareOptions Opciones = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;

        /// <summary>
        /// True si <paramref name="texto"/> contiene <paramref name="buscado"/>. Un texto buscado vacío o nulo coincide con
        /// todo; un <paramref name="texto"/> nulo solo coincide con un texto buscado vacío.
        /// </summary>
        public static bool Contiene(string texto, string buscado)
        {
            if (string.IsNullOrEmpty(buscado))
            {
                return true;
            }

            if (string.IsNullOrEmpty(texto))
            {
                return false;
            }

            return CultureInfo.InvariantCulture.CompareInfo.IndexOf(texto, buscado, Opciones) >= 0;
        }

        /// <summary>
        /// Forma normalizada de un texto para guardarlo y compararlo con el mismo criterio que <see cref="Contiene"/>: sin
        /// espacios al principio ni al final, en minúsculas y sin acentos. Un texto nulo da una cadena vacía.
        /// </summary>
        public static string Normalizar(string texto)
        {
            var normalizado = new StringBuilder();

            foreach (char caracter in (texto ?? string.Empty).Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(caracter) != UnicodeCategory.NonSpacingMark)
                {
                    normalizado.Append(caracter);
                }
            }

            return normalizado.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}
