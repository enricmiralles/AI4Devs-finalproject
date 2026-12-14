using System.Globalization;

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
    }
}
