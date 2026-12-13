using IrregularVerbs.Application.Interfaces;

namespace IrregularVerbsWeb.InfrastructureWeb
{
    /// <summary><see cref="IDireccionPublica"/> con <c>Server:BaseURL</c> (ver <see cref="UrlsServidor"/>).</summary>
    internal sealed class DireccionPublica(IConfiguration configuration) : IDireccionPublica
    {
        public string Base { get; } = UrlsServidor.Publica(configuration).TrimEnd('/');
    }
}
