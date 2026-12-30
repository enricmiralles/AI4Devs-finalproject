using System.Text.RegularExpressions;

namespace Tests.IrregularVerbs.E2E
{
    /// <summary>E04-HU04, E04-HU05 y E04-HU06: editar y borrar una ronda desde sus pantallas.</summary>
    public class EdicionRondaTests : E2ETestBase
    {
        private async Task<(string IdCurso, int IdRonda)> EntrarConUnaRondaAsync()
        {
            await Page.GotoAsync("/Account/Login");
            await Page.Locator("#Input\\.Email").FillAsync(CuentaAdministradora.Email);
            await Page.Locator("#Input\\.Password").FillAsync(CuentaAdministradora.Password);
            await Page.Locator("button[type=submit]:not([name=provider])").ClickAsync();
            await Expect(Page).ToHaveURLAsync(new Regex("/mis-cursos$"));
            string href = (await Page.Locator("a[href^='mis-cursos/']").First.GetAttributeAsync("href"))!;
            string idCurso = href.Split('/')[^1];

            var catalogo = await (await Page.Context.APIRequest.GetAsync("/api/verbos")).JsonAsync();
            int[] verbos = catalogo!.Value.GetProperty("data").EnumerateArray().Take(2).Select(v => v.GetProperty("id").GetInt32()).ToArray();
            var alta = await Page.Context.APIRequest.PostAsync($"/api/cursos/{idCurso}/rondas", new()
            {
                DataObject = new { nombre = $"Editar {Guid.NewGuid():N}", fechaInicio = "2026-12-01", fechaFin = "2026-12-07", idsVerbos = verbos },
            });
            Assert.True(alta.Ok, await alta.TextAsync());
            int idRonda = (await alta.JsonAsync())!.Value.GetProperty("data").GetInt32();

            return (idCurso, idRonda);
        }

        private async Task IrAAsync(string url)
        {
            await Page.GotoAsync(url);
            await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.NetworkIdle);
        }

        [Fact]
        public async Task El_profesor_cambia_el_nombre_las_fechas_y_los_verbos()
        {
            var (_, idRonda) = await EntrarConUnaRondaAsync();
            await IrAAsync($"/mis-cursos/rondas/{idRonda}");
            await Page.Locator($"a[href$='/rondas/{idRonda}/editar']").ClickAsync();
            await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.NetworkIdle);
            var elegidos = Page.Locator("#verbosElegidos li");
            await Expect(elegidos).ToHaveCountAsync(2);

            string nombre = $"Editada {Guid.NewGuid():N}";
            await Page.Locator("#rondaNombre").FillAsync(nombre);
            await Page.Locator("#rondaFin").FillAsync("2027-01-10");
            await Page.Locator("#listaVerbos input[type=checkbox]").Nth(4).CheckAsync();
            await Expect(elegidos).ToHaveCountAsync(3);
            await Page.Locator("button[form=formularioRonda]").ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex($"/mis-cursos/rondas/{idRonda}\\?guardada=true$"));
            await Expect(Page.Locator("h1")).ToHaveTextAsync(nombre);
            await Expect(Page.Locator("table tbody tr")).ToHaveCountAsync(3);
        }

        [Fact]
        public async Task El_profesor_cancela_el_borrado_y_despues_borra_la_ronda()
        {
            var (idCurso, idRonda) = await EntrarConUnaRondaAsync();
            await IrAAsync($"/mis-cursos/rondas/{idRonda}");

            await Page.Locator(".boton-contorno-peligro").ClickAsync();
            await Page.Locator(".modal-pie .boton-secundario").ClickAsync();
            await Expect(Page.Locator(".modal")).ToHaveCountAsync(0);

            await Page.Locator(".boton-contorno-peligro").ClickAsync();
            await Page.Locator(".modal-pie .boton-peligro").ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex($"/mis-cursos/{idCurso}\\?borrada=true$"));
            await Expect(Page.Locator($"a[href='mis-cursos/rondas/{idRonda}']")).ToHaveCountAsync(0);
        }

        [Fact]
        public async Task La_edicion_de_una_ronda_que_no_es_suya_no_muestra_nada()
        {
            await EntrarConUnaRondaAsync();

            // Responde igual que una que no existe.
            await IrAAsync("/mis-cursos/rondas/2147483647/editar");

            await Expect(Page.Locator(".alerta-error")).ToBeVisibleAsync();
            await Expect(Page.Locator("#formularioRonda")).ToHaveCountAsync(0);
        }
    }
}
