using System.Text.RegularExpressions;

namespace Tests.IrregularVerbs.E2E
{
    /// <summary>E04-HU02: crear una ronda partiendo de otra, con verbos ya marcados.</summary>
    public class CopiaRondaTests : E2ETestBase
    {
        [Fact]
        public async Task La_copia_sustituye_lo_marcado_solo_si_se_confirma()
        {
            await Page.GotoAsync("/Account/Login");
            await Page.Locator("#Input\\.Email").FillAsync(CuentaAdministradora.Email);
            await Page.Locator("#Input\\.Password").FillAsync(CuentaAdministradora.Password);
            await Page.Locator("button[type=submit]:not([name=provider])").ClickAsync();
            await Expect(Page).ToHaveURLAsync(new Regex("/mis-cursos$"));
            string href = (await Page.Locator("a[href^='mis-cursos/']").First.GetAttributeAsync("href"))!;
            string idCurso = href.Split('/')[^1];

            // Ronda de origen: dos verbos y un máximo, creada por la API.
            var catalogo = await (await Page.Context.APIRequest.GetAsync("/api/verbos")).JsonAsync();
            int[] verbos = catalogo!.Value.GetProperty("data").EnumerateArray().Take(2).Select(v => v.GetProperty("id").GetInt32()).ToArray();
            string nombre = $"Origen {Guid.NewGuid():N}";
            var alta = await Page.Context.APIRequest.PostAsync($"/api/cursos/{idCurso}/rondas", new()
            {
                DataObject = new { nombre, fechaInicio = "2026-12-01", fechaFin = "2026-12-07", maximoVerbosPrueba = 7, idsVerbos = verbos },
            });
            Assert.True(alta.Ok, await alta.TextAsync());

            await Page.GotoAsync($"/mis-cursos/{idCurso}/rondas/nueva");
            await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.NetworkIdle);
            await Page.Locator("#listaVerbos input[type=checkbox]").Nth(4).CheckAsync();
            var elegidos = Page.Locator("#verbosElegidos li");
            var selector = Page.Locator("#rondaOrigen");

            await selector.SelectOptionAsync(new Microsoft.Playwright.SelectOptionValue { Label = nombre });
            await Page.Locator(".modal-pie .boton-secundario").ClickAsync();
            await Expect(elegidos).ToHaveCountAsync(1);
            await Expect(selector).ToHaveValueAsync("");

            await selector.SelectOptionAsync(new Microsoft.Playwright.SelectOptionValue { Label = nombre });
            await Page.Locator(".modal-pie .boton-principal").ClickAsync();
            await Expect(elegidos).ToHaveCountAsync(2);
            await Expect(Page.Locator("#rondaMaximo")).ToHaveValueAsync("7");

            await Page.Locator("#rondaNombre").FillAsync($"Copia {Guid.NewGuid():N}");
            await Page.Locator("#rondaInicio").FillAsync("2026-12-08");
            await Page.Locator("#rondaFin").FillAsync("2026-12-14");
            await Page.Locator("button[form=formularioRonda]").ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex("\\?creada=true$"));
        }
    }
}
