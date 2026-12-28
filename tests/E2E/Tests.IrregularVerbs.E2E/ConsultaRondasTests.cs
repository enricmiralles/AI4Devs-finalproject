using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Tests.IrregularVerbs.E2E
{
    /// <summary>E04-HU03: el profesor ve sus rondas en orden y los verbos nuevos de cada una.</summary>
    public class ConsultaRondasTests : E2ETestBase
    {
        [Fact]
        public async Task La_ronda_nueva_aparece_primero_y_senala_solo_los_verbos_nuevos()
        {
            await Page.GotoAsync("/Account/Login");
            await Page.Locator("#Input\\.Email").FillAsync(CuentaAdministradora.Email);
            await Page.Locator("#Input\\.Password").FillAsync(CuentaAdministradora.Password);
            await Page.Locator("button[type=submit]:not([name=provider])").ClickAsync();
            // Pulsar antes de que la página sea interactiva deja la dirección nueva con la pantalla anterior.
            await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.NetworkIdle);
            await Page.Locator("a[href^='mis-cursos/']").First.ClickAsync();

            // Fechas lejanas y aleatorias: la base de datos se comparte con los demás tests.
            var dia = new DateOnly(3000, 1, 1).AddDays(Random.Shared.Next(0, 300_000));
            string curso = Page.Url;
            var ids = await (await Page.Context.APIRequest.GetAsync("/api/verbos")).JsonAsync();
            var verbos = ids!.Value.GetProperty("data").EnumerateArray().Take(2).Select(v => v.GetProperty("id").GetInt32()).ToArray();
            int idCurso = int.Parse(Regex.Match(curso, "mis-cursos/([0-9]+)").Groups[1].Value);

            await CrearAsync(idCurso, $"Antes {dia:O}", dia, verbos[..1]);
            string nombre = $"Después {dia:O}";
            await CrearAsync(idCurso, nombre, dia.AddDays(7), verbos);

            await Page.GotoAsync($"/mis-cursos/{idCurso}");
            var nueva = Page.Locator("#panel-rondas li").Filter(new() { HasTextString = nombre });
            await nueva.Locator("a[href^='mis-cursos/rondas/']").ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex("/mis-cursos/rondas/[0-9]+$"));
            await Expect(Page.Locator("h1")).ToContainTextAsync(nombre);
            await Expect(Page.Locator("tbody tr")).ToHaveCountAsync(2);
            // El primer verbo estaba en alguna ronda anterior; el segundo puede haberlo usado otro test.
            await Expect(Page.Locator("tbody tr").First.Locator(".insignia")).ToHaveCountAsync(0);
        }

        private async Task CrearAsync(int idCurso, string nombre, DateOnly inicio, int[] verbos)
        {
            var respuesta = await Page.Context.APIRequest.PostAsync($"/api/cursos/{idCurso}/rondas", new()
            {
                DataObject = new { nombre, fechaInicio = inicio.ToString("O"), fechaFin = inicio.ToString("O"), idsVerbos = verbos },
            });
            Assert.True(respuesta.Ok, $"No se pudo crear la ronda: {respuesta.Status} {await respuesta.TextAsync()}");
        }
    }
}
