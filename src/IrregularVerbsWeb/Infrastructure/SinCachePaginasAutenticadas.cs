using Microsoft.Net.Http.Headers;

namespace IrregularVerbsWeb.InfrastructureWeb;

/// <summary>
/// Añade <c>Cache-Control: no-store</c> a las páginas (HTML) que se sirven a una persona con sesión, para que el navegador
/// no las guarde en su caché ni en la de «atrás/adelante»: tras cerrar la sesión, el botón Atrás no puede volver a mostrar
/// una pantalla protegida (R7 de E01-HU01). No toca los recursos estáticos ni las respuestas de la API (no son HTML), para no
/// penalizarlos. Debe ir después de <c>UseAuthentication</c>.
/// </summary>
public static class SinCachePaginasAutenticadas
{
    public static IApplicationBuilder UseSinCachePaginasAutenticadas(this IApplicationBuilder app)
    {
        return app.Use(async (contexto, siguiente) =>
        {
            if (contexto.User.Identity?.IsAuthenticated == true)
            {
                contexto.Response.OnStarting(() =>
                {
                    var respuesta = contexto.Response;
                    if (respuesta.ContentType?.StartsWith("text/html", StringComparison.OrdinalIgnoreCase) == true)
                    {
                        respuesta.Headers[HeaderNames.CacheControl] = "no-store";
                        respuesta.Headers[HeaderNames.Pragma] = "no-cache";
                    }

                    return Task.CompletedTask;
                });
            }

            await siguiente();
        });
    }
}
