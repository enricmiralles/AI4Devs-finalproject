using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Tests.IrregularVerbs.E2E
{
    /// <summary>E04-HU08: el alumno ve sus rondas activas y pasadas, no la próxima, y abre sus verbos.</summary>
    public class PanelAlumnoTests : E2ETestBase
    {
        [Fact]
        public async Task El_alumno_ve_la_activa_y_la_pasada_y_abre_los_verbos()
        {
            string marca = Guid.NewGuid().ToString("N")[..8];
            string activa = $"Activa {marca}", pasada = $"Pasada {marca}", futura = $"Futura {marca}";
            var alumno = AlumnoDePruebas.Primero;

            // La cuenta administradora, profesora del curso de pruebas, prepara las rondas.
            await IniciarSesionAsync(CuentaAdministradora.Email, CuentaAdministradora.Password);
            var api = Page.Context.APIRequest;
            var cursos = await (await api.GetAsync("/api/cursos/mios")).JsonAsync();
            int curso = cursos!.Value.GetProperty("data").GetProperty("cursos")[0].GetProperty("id").GetInt32();
            var catalogo = await (await api.GetAsync("/api/verbos")).JsonAsync();
            int[] verbos = catalogo!.Value.GetProperty("data").EnumerateArray().Take(3).Select(v => v.GetProperty("id").GetInt32()).ToArray();
            var hoy = DateOnly.FromDateTime(DateTime.UtcNow);

            await CrearAsync(curso, activa, hoy.AddDays(-2), verbos);
            await CrearAsync(curso, pasada, hoy.AddDays(-20), verbos);
            await CrearAsync(curso, futura, hoy.AddDays(10), verbos);
            await Page.Context.ClearCookiesAsync();

            await Page.SetViewportSizeAsync(390, 844);
            await IniciarSesionAsync(alumno.Email, alumno.Password);

            await Expect(Page).ToHaveURLAsync(new Regex("/mis-cursos/[0-9]+$"));
            await Expect(Page.Locator("#rondas-activas article").Filter(new() { HasTextString = activa })).ToBeVisibleAsync();
            await Expect(Page.Locator("#rondas-pasadas li").Filter(new() { HasTextString = pasada })).ToBeVisibleAsync();
            await Expect(Page.Locator("#panel-rondas")).Not.ToContainTextAsync(futura);
            await CapturarAsync("panel");

            // Pulsar antes de que la página sea interactiva deja la dirección nueva con la pantalla anterior.
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await Page.Locator("#rondas-activas article").Filter(new() { HasTextString = activa }).Locator("a").ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex("/mis-cursos/[0-9]+/rondas/[0-9]+$"));
            await Expect(Page.Locator("h1")).ToContainTextAsync(activa);
            await Expect(Page.Locator("tbody tr")).ToHaveCountAsync(3);
            await CapturarAsync("verbos");
        }

        /// <summary>Captura para revisar la maquetación, solo si se pide con <c>E2E_CAPTURAS</c>.</summary>
        private async Task CapturarAsync(string nombre)
        {
            if (Environment.GetEnvironmentVariable("E2E_CAPTURAS") is { Length: > 0 } carpeta)
            {
                await Page.ScreenshotAsync(new() { Path = Path.Combine(carpeta, $"{nombre}.png"), FullPage = true });
            }
        }

        private async Task CrearAsync(int curso, string nombre, DateOnly inicio, int[] verbos)
        {
            var respuesta = await Page.Context.APIRequest.PostAsync($"/api/cursos/{curso}/rondas", new()
            {
                DataObject = new { nombre, fechaInicio = inicio.ToString("O"), fechaFin = inicio.AddDays(4).ToString("O"), idsVerbos = verbos },
            });
            Assert.True(respuesta.Ok, $"No se pudo crear la ronda: {respuesta.Status} {await respuesta.TextAsync()}");
        }

        private async Task IniciarSesionAsync(string email, string password)
        {
            await Page.GotoAsync("/Account/Login");
            await Page.Locator("#Input\\.Email").FillAsync(email);
            await Page.Locator("#Input\\.Password").FillAsync(password);
            await Page.Locator("button[type=submit]:not([name=provider])").ClickAsync();
            await Expect(Page).Not.ToHaveURLAsync(new Regex("/Account/Login"));
        }
    }
}
