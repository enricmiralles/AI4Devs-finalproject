using IrregularVerbs.Idioma;
using Microsoft.AspNetCore.Localization;

namespace IrregularVerbsWeb.InfrastructureWeb
{
    /// <summary>
    /// Endpoint con el que el selector de idioma del menú guarda la elección. No es un endpoint de <c>/api/*</c>: es una
    /// redirección de navegador y no sigue el contrato de la API (<c>RespuestaApi</c> y <c>FiltroErroresApi</c>).
    /// </summary>
    internal static class CulturaEndpoints
    {
        /// <summary>
        /// <c>GET /Culture/Set?culture=&lt;c&gt;&amp;redirectUri=&lt;ruta&gt;</c> (anónimo). Es el único sitio que escribe la
        /// cookie de cultura: sin elección del usuario manda el idioma del navegador.
        /// </summary>
        public static IEndpointConventionBuilder MapCulturaEndpoints(this IEndpointRouteBuilder endpoints)
        {
            ArgumentNullException.ThrowIfNull(endpoints);

            return endpoints.MapGet("/Culture/Set", (HttpContext context, TimeProvider timeProvider, string? culture, string? redirectUri) =>
            {
                string? soportada = CulturasPlataforma.Soportadas.FirstOrDefault(
                    c => string.Equals(c, culture, StringComparison.OrdinalIgnoreCase));

                if (soportada is not null)
                {
                    context.Response.Cookies.Append(
                        CookieRequestCultureProvider.DefaultCookieName,
                        CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(soportada)),
                        new CookieOptions
                        {
                            Expires = timeProvider.GetUtcNow().AddYears(1),
                            Secure = true,
                            SameSite = SameSiteMode.Lax,
                            HttpOnly = true,
                            IsEssential = true,
                        });
                }

                // Results.LocalRedirect lanza con una URL externa (500): se valida antes y se cae a la página de inicio.
                return Results.Redirect(EsRutaLocal(redirectUri) ? redirectUri! : "/");
            })
            .AllowAnonymous();
        }

        private static bool EsRutaLocal(string? ruta)
        {
            return !string.IsNullOrEmpty(ruta)
                && ruta[0] == '/'
                && (ruta.Length == 1 || (ruta[1] != '/' && ruta[1] != '\\'));
        }
    }
}
