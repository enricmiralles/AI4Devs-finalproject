using Microsoft.AspNetCore.TestHost;

namespace Tests.IrregularVerbs.IntegrationTests.Support
{
    /// <summary>
    /// Manejador HTTP que atiende las peticiones con el <see cref="TestServer"/> de la app. La validación del token Bearer
    /// pide los metadatos OpenID Connect (y las claves) a la propia app por HTTPS; en los tests no escucha en ningún puerto,
    /// así que esa petición se redirige al servidor de pruebas.
    /// </summary>
    public sealed class ManejadorServidorDePrueba(Func<TestServer> servidor) : HttpMessageHandler
    {
        private HttpMessageInvoker? invocador;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            this.invocador ??= new HttpMessageInvoker(servidor().CreateHandler());

            return this.invocador.SendAsync(request, cancellationToken);
        }
    }
}
