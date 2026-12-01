using Microsoft.Extensions.Localization;
using RecursosApp = IrregularVerbs.Idioma.Textos;

namespace IrregularVerbsWeb.Client.Services;

/// <summary>Texto traducido de un rol de la plataforma.</summary>
public static class TextosRol
{
    /// <summary>
    /// Traduce el rol con la clave <c>Rol{nombre}</c> del recurso (p. ej. <c>RolAdministrador</c>); si no existe, devuelve el
    /// nombre técnico del rol.
    /// </summary>
    public static string Texto(this IStringLocalizer<RecursosApp> localizer, string rol)
    {
        LocalizedString traducido = localizer[$"Rol{rol}"];

        return traducido.ResourceNotFound ? rol : traducido.Value;
    }
}
