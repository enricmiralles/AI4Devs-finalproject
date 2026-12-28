using IrregularVerbs.DTO.Verbos;
using IrregularVerbs.Shared;
using Microsoft.Extensions.Localization;
using RecursosApp = IrregularVerbs.Idioma.Textos;

namespace IrregularVerbsWeb.Client.Services;

/// <summary>Cómo se muestra un verbo en pantalla.</summary>
public static class TextosVerbo
{
    /// <summary>«was / were» si las dos palabras son obligatorias; «learnt o learned» si vale cualquiera.</summary>
    public static string Forma(this IStringLocalizer<RecursosApp> localizer, FormaVerboDTO forma) => forma.Combinacion switch
    {
        CombinacionPalabras.Ambas => $"{forma.Palabra1} / {forma.Palabra2}",
        CombinacionPalabras.Alternativas =>
            localizer[nameof(IrregularVerbs.Idioma.Recursos.Textos.VerboFormaAlternativa), forma.Palabra1, forma.Palabra2 ?? string.Empty],
        _ => forma.Palabra1,
    };

    /// <summary>La traducción principal.</summary>
    public static string Traduccion(this VerboDTO verbo) => verbo.Traducciones.FirstOrDefault(t => t.EsPrincipal)?.Texto ?? string.Empty;
}
