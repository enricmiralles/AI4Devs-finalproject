using Microsoft.AspNetCore.Localization;
using IrregularVerbs.Idioma;

namespace IrregularVerbsWeb.InfrastructureWeb;

/// <summary>
/// Idioma de las peticiones a la API (<c>/api/*</c>): solo lo decide la cabecera
/// <see cref="CulturasPlataforma.CabeceraIdioma"/>, que envían los servicios del cliente con el idioma de la persona. Sin
/// ella, o con un idioma no soportado, la API responde en <see cref="CulturasPlataforma.PorDefecto"/>: no se usan la
/// cookie de cultura ni <c>Accept-Language</c>, para que la respuesta no dependa del navegador. El resto de peticiones
/// sigue con los demás proveedores.
/// </summary>
public sealed class CulturaApiRequestCultureProvider : RequestCultureProvider
{
    public override Task<ProviderCultureResult?> DetermineProviderCultureResult(HttpContext httpContext)
    {
        if (!httpContext.Request.Path.StartsWithSegments("/api"))
        {
            return NullProviderCultureResult;
        }

        string cultura = CulturasPlataforma.Resolver(httpContext.Request.Headers[CulturasPlataforma.CabeceraIdioma].ToString());

        return Task.FromResult<ProviderCultureResult?>(new ProviderCultureResult(cultura));
    }
}
