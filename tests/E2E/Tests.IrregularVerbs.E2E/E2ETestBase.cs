using Microsoft.Playwright;
using Microsoft.Playwright.Xunit.v3;

namespace Tests.IrregularVerbs.E2E
{
    /// <summary>
    /// Base de los tests E2E. Hereda de PageTest (Microsoft.Playwright.Xunit.v3): cada test recibe un
    /// <c>Page</c> nuevo y aislado. La aplicación debe estar ya en ejecución (<c>docker-compose.tests.yml</c>); la URL se
    /// toma de la variable <c>E2E_BASE_URL</c>, del entorno o del fichero <c>.env.tests</c> (por defecto
    /// <c>https://localhost:7087</c>).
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

        private static string LeerBaseUrl()
        {
            FicheroEnvTests.Cargar();

            var url = Environment.GetEnvironmentVariable("E2E_BASE_URL");
            return (string.IsNullOrWhiteSpace(url) ? "https://localhost:7087" : url).TrimEnd('/');
        }
    }
}
