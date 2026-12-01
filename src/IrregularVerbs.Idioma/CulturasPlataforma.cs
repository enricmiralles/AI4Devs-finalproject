using System;
using System.Globalization;
using System.Linq;

namespace IrregularVerbs.Idioma
{
    // Culturas en las que se ofrece la plataforma. Es la única lista: la usan el middleware de localización, el
    // endpoint /Culture/Set, el selector del menú, el arranque de WebAssembly y el idioma de los correos. Son culturas
    // neutras porque los recursos (.resx y .ca.resx) también lo son; "ca-ES" cae en "ca" por FallBackToParentCultures.
    public static class CulturasPlataforma
    {
        public const string PorDefecto = "es";

        public static readonly string[] Soportadas = { "es", "ca" };

        /// <summary>
        /// Cabecera con la que el cliente indica a la API (<c>/api/*</c>) el idioma de la persona. Sin ella, o con un idioma
        /// no soportado, la API responde en <see cref="PorDefecto"/>.
        /// </summary>
        public const string CabeceraIdioma = "X-Idioma";

        /// <summary>
        /// Cultura soportada que corresponde a <paramref name="valor"/> ("ca", "ca-ES"...; si es una lista, la primera), o
        /// <see cref="PorDefecto"/> si no hay valor o no corresponde a ninguna.
        /// </summary>
        public static string Resolver(string valor)
        {
            string nombre = valor?.Split(',').First().Split(';').First().Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                return PorDefecto;
            }

            try
            {
                for (CultureInfo cultura = CultureInfo.GetCultureInfo(nombre); !string.IsNullOrEmpty(cultura.Name); cultura = cultura.Parent)
                {
                    string soportada = Soportadas.FirstOrDefault(s => string.Equals(s, cultura.Name, StringComparison.OrdinalIgnoreCase));
                    if (soportada != null)
                    {
                        return soportada;
                    }
                }
            }
            catch (CultureNotFoundException)
            {
                // Etiqueta de idioma no válida: se usa el idioma por defecto.
            }

            return PorDefecto;
        }
    }
}
