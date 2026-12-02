namespace IrregularVerbsWeb.InfrastructureWeb
{
    /// <summary>
    /// Las tres direcciones del propio servidor, que en un despliegue normal coinciden pero en Docker no: el navegador entra
    /// por el puerto publicado (7087) y dentro del contenedor Kestrel escucha en otro (8081).
    /// <list type="bullet">
    /// <item><c>Server:BaseURL</c> — dirección pública, la que usa el navegador (Swagger, enlaces de los correos, clientes de OpenIddict).</item>
    /// <item><c>Server:Issuer</c> — emisor de OpenIddict y de los tokens (<c>iss</c>). Por defecto, la dirección pública. Se fija
    /// explícitamente porque, si no, OpenIddict lo deduce del host de cada petición y cambiaría según por dónde se llegue.</item>
    /// <item><c>Server:InternalURL</c> — dirección con la que el servidor se llama a sí mismo (<c>ApiClient</c> del prerender y
    /// metadatos OpenID Connect de JWT bearer). Por defecto, la dirección pública.</item>
    /// </list>
    /// </summary>
    internal static class UrlsServidor
    {
        private const string UrlPublicaPorDefecto = "https://localhost:7087";

        public static string Publica(IConfiguration configuration) =>
            configuration["Server:BaseURL"] ?? UrlPublicaPorDefecto;

        public static string Emisor(IConfiguration configuration) =>
            configuration["Server:Issuer"] ?? Publica(configuration);

        public static string Interna(IConfiguration configuration) =>
            configuration["Server:InternalURL"] ?? Publica(configuration);

        /// <summary>
        /// <c>Server:ClientBaseURL</c>: base de las URI de redirección del cliente <c>irregularverbs-wasm</c> del seed, para un
        /// cliente WebAssembly con tokens desplegado aparte. Por defecto, la dirección pública de esta app.
        /// </summary>
        public static string Cliente(IConfiguration configuration) =>
            string.IsNullOrWhiteSpace(configuration["Server:ClientBaseURL"]) ? Publica(configuration) : configuration["Server:ClientBaseURL"]!;

        /// <summary>
        /// Solo para desarrollo en Docker: el contenedor no confía en el certificado de desarrollo, así que las llamadas a
        /// <see cref="Interna"/> no pueden validarlo. Con <c>Server:InternalAllowUntrustedCertificate = true</c> se acepta.
        /// </summary>
        public static HttpMessageHandler? ManejadorInterno(IConfiguration configuration)
        {
            if (!configuration.GetValue<bool>("Server:InternalAllowUntrustedCertificate"))
            {
                return null;
            }

            return new HttpClientHandler { ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator };
        }
    }
}
