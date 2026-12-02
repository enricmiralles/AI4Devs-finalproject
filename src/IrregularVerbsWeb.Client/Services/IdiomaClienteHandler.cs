using System.Globalization;
using IrregularVerbs.Idioma;

namespace IrregularVerbsWeb.Client.Services;

/// <summary>
/// Añade el idioma de la persona (<see cref="CultureInfo.CurrentUICulture"/>) en la cabecera
/// <see cref="CulturasPlataforma.CabeceraIdioma"/> de cada llamada del <c>"ApiClient"</c>, para que la API responda en ese
/// idioma (sin la cabecera responde en el idioma por defecto). En WebAssembly es la cultura que se leyó de
/// <c>&lt;html lang&gt;</c> al arrancar; en el servidor, la de la petición que se está renderizando.
/// </summary>
public sealed class IdiomaClienteHandler : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        request.Headers.Remove(CulturasPlataforma.CabeceraIdioma);
        request.Headers.Add(CulturasPlataforma.CabeceraIdioma, CultureInfo.CurrentUICulture.Name);

        return base.SendAsync(request, cancellationToken);
    }
}
