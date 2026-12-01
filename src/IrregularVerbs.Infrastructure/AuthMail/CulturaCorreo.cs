using System.Globalization;
using IrregularVerbs.Idioma;

namespace IrregularVerbs.Infrastructure.AuthMail
{
    /// <summary>
    /// Ámbito en el que los textos salen en el idioma por defecto de la plataforma (<see cref="CulturasPlataforma.PorDefecto"/>):
    /// los correos se redactan siempre en él, sea cual sea el idioma de quien provoca el envío. Fija la cultura del hilo y la
    /// restaura al terminar. Debe envolver solo la construcción (síncrona) de asunto y cuerpo, no el <c>await</c> del envío.
    /// </summary>
    internal sealed class CulturaCorreo : IDisposable
    {
        private readonly CultureInfo culturaAnterior;
        private readonly CultureInfo culturaUIAnterior;

        private CulturaCorreo()
        {
            culturaAnterior = CultureInfo.CurrentCulture;
            culturaUIAnterior = CultureInfo.CurrentUICulture;

            var porDefecto = CultureInfo.GetCultureInfo(CulturasPlataforma.PorDefecto);
            CultureInfo.CurrentCulture = porDefecto;
            CultureInfo.CurrentUICulture = porDefecto;
        }

        public static CulturaCorreo PorDefecto() => new CulturaCorreo();

        public void Dispose()
        {
            CultureInfo.CurrentCulture = culturaAnterior;
            CultureInfo.CurrentUICulture = culturaUIAnterior;
        }
    }
}
