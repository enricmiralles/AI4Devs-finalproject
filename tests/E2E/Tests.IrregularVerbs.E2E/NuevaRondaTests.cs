using System.Text.RegularExpressions;

namespace Tests.IrregularVerbs.E2E
{
    /// <summary>E04-HU01: crear una ronda buscando y marcando verbos, en escritorio y en móvil.</summary>
    public class NuevaRondaTests : E2ETestBase
    {
        [Theory]
        [InlineData(1280, 800)]
        [InlineData(390, 780)]
        public async Task El_profesor_crea_una_ronda_y_los_marcados_se_conservan_al_buscar(int ancho, int alto)
        {
            await Page.SetViewportSizeAsync(ancho, alto);
            await Page.GotoAsync("/Account/Login");
            await Page.Locator("#Input\\.Email").FillAsync(CuentaAdministradora.Email);
            await Page.Locator("#Input\\.Password").FillAsync(CuentaAdministradora.Password);
            await Page.Locator("button[type=submit]:not([name=provider])").ClickAsync();
            // Pulsar antes de que la página sea interactiva deja la dirección nueva con la pantalla anterior.
            await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.NetworkIdle);
            await Page.Locator("a[href^='mis-cursos/']").First.ClickAsync();
            await Page.Locator("a[href$='/rondas/nueva']").ClickAsync();
            await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.NetworkIdle);

            await Page.Locator("#rondaNombre").FillAsync($"E2E {Guid.NewGuid():N}");
            await Page.Locator("#rondaInicio").FillAsync("2026-12-28");
            await Page.Locator("#rondaFin").FillAsync("2027-01-03");

            var buscador = Page.Locator("#buscarVerbo");
            var casillas = Page.Locator("#listaVerbos input[type=checkbox]");
            await buscador.FillAsync("SW");
            await Expect(Page.Locator("#listaVerbos")).ToContainTextAsync("swim");
            await casillas.First.CheckAsync();
            await buscador.FillAsync("eat");
            await casillas.First.CheckAsync();
            await Expect(Page.Locator("#verbosElegidos li")).ToHaveCountAsync(2);

            await Page.Locator("button[form=formularioRonda]").ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex("/mis-cursos/[0-9]+\\?creada=true$"));
        }
    }
}
