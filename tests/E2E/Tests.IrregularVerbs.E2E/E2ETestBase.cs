using Microsoft.Playwright;
using Microsoft.Playwright.Xunit.v3;

namespace Tests.IrregularVerbs.E2E
{
    /// <summary>
    /// Base de los tests E2E. Hereda de PageTest (Microsoft.Playwright.Xunit.v3): cada test recibe un
    /// <c>Page</c> nuevo y aislado. La aplicación debe estar ya en ejecución (<c>docker-compose.tests.yml</c>); la URL se
    /// toma de la variable <c>E2E_BASE_URL</c>, del entorno o del fichero <c>.env.tests</c> (por defecto
    /// <c>https://localhost:7187</c>, el puerto que publica <c>docker-compose.tests.yml</c>).
    /// </summary>
    [Trait("Category", "E2E")]
    public abstract class E2ETestBase : PageTest
    {
        protected static string BaseUrl { get; } = LeerBaseUrl();

        public override BrowserNewContextOptions ContextOptions() => new()
        {
            // El certificado de desarrollo de localhost no es de confianza para el navegador de Playwright.
            IgnoreHTTPSErrors = true,
            BaseURL = BaseUrl
        };

        /// <summary>
        /// Deja la pestaña con WebAssembly descargado y en marcha. Con el router en <c>InteractiveAuto</c>, la primera carga de un
        /// contexto nuevo es interactiva en Server (WebAssembly se descarga mientras tanto) y solo las cargas completas siguientes
        /// se ejecutan en WebAssembly. Recarga la página de inicio hasta que el punto de <c>HeaderRenderInfo</c> del menú indica
        /// WebAssembly. Al terminar, la siguiente carga completa (<c>GotoAsync</c>) también se ejecuta en WebAssembly.
        /// </summary>
        protected async Task PrepararWebAssemblyAsync()
        {
            const int intentos = 10;

            await Page.GotoAsync("/");

            for (int i = 0; i < intentos; i++)
            {
                await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await Page.ReloadAsync();

                try
                {
                    await Page.Locator(".render-mode-dot.render-webassembly").First.WaitForAsync(new() { Timeout = 15_000 });
                    return;
                }
                catch (TimeoutException)
                {
                    // Aún en Server: WebAssembly no ha terminado de descargarse.
                }
            }

            throw new InvalidOperationException($"La página no se ejecuta en WebAssembly tras {intentos} recargas.");
        }

        private static string LeerBaseUrl()
        {
            FicheroEnvTests.Cargar();

            var url = Environment.GetEnvironmentVariable("E2E_BASE_URL");
            return (string.IsNullOrWhiteSpace(url) ? "https://localhost:7187" : url).TrimEnd('/');
        }
    }
}
