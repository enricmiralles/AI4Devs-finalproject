namespace Tests.IrregularVerbs.E2E
{
    /// <summary>
    /// IrregularVerbs mínima: carga la home en un navegador real. Requiere la app en ejecución y los
    /// navegadores de Playwright instalados (ver CLAUDE.md, sección Tests).
    /// </summary>
    public class SmokeTests : E2ETestBase
    {
        [Fact]
        public async Task La_home_responde_correctamente()
        {
            var response = await Page.GotoAsync("/");

            Assert.NotNull(response);
            Assert.True(response.Ok, $"GET / devolvió {response.Status}");
        }
    }
}
