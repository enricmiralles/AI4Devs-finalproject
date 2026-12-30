using System.Text.RegularExpressions;

namespace Tests.IrregularVerbs.E2E
{
    /// <summary>E04-HU09: el profesor pasa por «Mis cursos» y quien solo es alumno salta a su curso.</summary>
    public class MisCursosTests : E2ETestBase
    {
        [Fact]
        public async Task La_cuenta_administradora_pasa_por_la_lista_y_entra_en_su_curso()
        {
            await IniciarSesionAsync(CuentaAdministradora.Email, CuentaAdministradora.Password);

            await Expect(Page).ToHaveURLAsync(new Regex("/mis-cursos$"));
            // Pulsar antes de que la página sea interactiva deja la dirección nueva con la pantalla anterior.
            await Page.WaitForLoadStateAsync(Microsoft.Playwright.LoadState.NetworkIdle);
            await Page.Locator("a[href^='mis-cursos/']").First.ClickAsync();
            await Expect(Page).ToHaveURLAsync(new Regex("/mis-cursos/[0-9]+$"));
            await Expect(Page.Locator("[role=tab][aria-selected=true]")).ToHaveCountAsync(1);
        }

        [Fact]
        public async Task El_alumno_salta_a_su_curso()
        {
            var alumno = AlumnoDePruebas.Primero;

            await IniciarSesionAsync(alumno.Email, alumno.Password);

            await Expect(Page).ToHaveURLAsync(new Regex("/mis-cursos/[0-9]+$"));
            await Expect(Page.Locator("[role=tab][aria-selected=true]")).ToHaveCountAsync(1);
            await Expect(Page.Locator("#panel-rondas")).Not.ToBeEmptyAsync();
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
