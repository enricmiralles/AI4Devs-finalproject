using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Tests.IrregularVerbs.E2E
{
    /// <summary>
    /// specs/autorizacion: la opción de menú y la pantalla de administración de usuarios las protege la política del rol
    /// Administrador, igual en el prerender del servidor y en WebAssembly. Los selectores no dependen del texto de los
    /// recursos: se apoyan en la dirección del enlace y en comparar el encabezado de la pantalla.
    /// </summary>
    public class MenuAdministracionTests : E2ETestBase
    {
        private const string EnlaceUsuarios = "a.dropdown-item[href='usuarios']";

        [Fact]
        public async Task El_administrador_ve_la_opcion_de_usuarios_y_abre_la_pantalla_y_una_cuenta_sin_rol_no_ve_ninguna_de_las_dos()
        {
            await IniciarSesionAsync(CuentaAdministradora.Email, CuentaAdministradora.Password);
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            await Page.GotoAsync("/");
            await Expect(Page.Locator(EnlaceUsuarios)).ToHaveCountAsync(1);

            await Page.GotoAsync("/usuarios");
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await Expect(Page).ToHaveURLAsync(new Regex("/usuarios$"));
            string encabezadoAdministracion = (await Page.Locator("h1").First.InnerTextAsync()).Trim();

            // Cuenta sin rol, creada por la API con la sesión del administrador.
            string email = $"sinrol.{Guid.NewGuid():N}@ejemplo.es";
            const string password = "Prueba123";
            var alta = await Page.Context.APIRequest.PostAsync("/api/usuarios", new()
            {
                DataObject = new { email, nombre = "Sin rol", apellidos = "Prueba", password, confirmarPassword = password },
            });
            Assert.True(alta.Ok, $"No se pudo crear la cuenta de prueba: {alta.Status} {await alta.TextAsync()}");

            await Page.Locator("form[action='Account/Logout'] button[type=submit]").ClickAsync();
            await IniciarSesionAsync(email, password);
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            await Page.GotoAsync("/");
            await Expect(Page.Locator("nav")).ToBeVisibleAsync();
            await Expect(Page.Locator(EnlaceUsuarios)).ToHaveCountAsync(0);

            await Page.GotoAsync("/usuarios");
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await Expect(Page.Locator("h1", new() { HasTextString = encabezadoAdministracion })).ToHaveCountAsync(0);

            var api = await Page.Context.APIRequest.GetAsync("/api/usuarios");
            Assert.Equal(403, api.Status);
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
