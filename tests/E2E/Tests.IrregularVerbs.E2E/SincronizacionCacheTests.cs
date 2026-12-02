using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Tests.IrregularVerbs.E2E
{
    /// <summary>
    /// ADR-T-0002: cuando otra persona da de alta un cliente, el servidor avisa a las demás pestañas y estas invalidan su caché de
    /// clientes, así que lo ven al navegar sin recargar. Sin el aviso, la pestaña seguiría mostrando el listado que guardó al
    /// cargar <c>/tareas</c>. Se prueba en WebAssembly (aviso por el hub de SignalR) y en Server (canal en memoria). El cambio lo
    /// hace un segundo contexto del navegador (otra sesión) con la API.
    /// </summary>
    public class SincronizacionCacheTests : E2ETestBase
    {
        private const string EnlaceClientes = "nav a.nav-link[href='clientes']";
        private const string EnlaceTareas = "nav a.nav-link[href='tareas']";

        [Fact]
        public async Task En_WebAssembly_un_alta_de_otra_sesion_invalida_la_cache_de_clientes()
        {
            await IniciarSesionAsync(Page);
            await PrepararWebAssemblyAsync();

            // Carga completa de /tareas en WebAssembly: llena la caché de clientes y conecta con el hub.
            // Conectado cuando el hub responde al handshake de SignalR (primer mensaje recibido por el WebSocket).
            var conectado = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            Page.WebSocket += (_, ws) =>
            {
                if (ws.Url.Contains("IrregularVerbsHub"))
                {
                    ws.FrameReceived += (_, _) => conectado.TrySetResult();
                }
            };
            await Page.GotoAsync("/tareas");
            await Expect(Page.Locator(".render-mode-dot.render-webassembly").First).ToBeVisibleAsync();
            await conectado.Task.WaitAsync(TimeSpan.FromSeconds(30));
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            string nombre = await CrearClienteDesdeOtraSesionAsync();

            await Page.Locator(EnlaceClientes).ClickAsync();
            await Expect(Page.Locator("table")).ToContainTextAsync(nombre);
        }

        [Fact]
        public async Task En_Server_un_alta_de_otra_sesion_invalida_la_cache_de_clientes()
        {
            // Contexto nuevo: WebAssembly aún no está descargado y la página es interactiva en Server.
            await IniciarSesionAsync(Page);
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await Expect(Page.Locator(".render-mode-dot.render-server").First).ToBeVisibleAsync();

            await Page.Locator(EnlaceTareas).ClickAsync();
            await Expect(Page).ToHaveURLAsync(new Regex("/tareas$"));
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            string nombre = await CrearClienteDesdeOtraSesionAsync();

            await Page.Locator(EnlaceClientes).ClickAsync();
            await Expect(Page.Locator("table")).ToContainTextAsync(nombre);
        }

        private async Task<string> CrearClienteDesdeOtraSesionAsync()
        {
            await using var otroContexto = await Browser.NewContextAsync(ContextOptions());
            var otraPagina = await otroContexto.NewPageAsync();
            await IniciarSesionAsync(otraPagina);

            string nombre = $"Cliente sincronizado {Guid.NewGuid():N}";
            var alta = await otroContexto.APIRequest.PostAsync("/api/clientes", new() { DataObject = new { nombre } });
            Assert.True(alta.Ok, $"No se pudo crear el cliente: {alta.Status} {await alta.TextAsync()}");

            return nombre;
        }

        private async Task IniciarSesionAsync(IPage pagina)
        {
            await pagina.GotoAsync("/Account/Login");
            await pagina.Locator("#Input\\.Email").FillAsync(CuentaAdministradora.Email);
            await pagina.Locator("#Input\\.Password").FillAsync(CuentaAdministradora.Password);
            await pagina.Locator("button[type=submit]:not([name=provider])").ClickAsync();
            await Expect(pagina).Not.ToHaveURLAsync(new Regex("/Account/Login"));
        }
    }
}
