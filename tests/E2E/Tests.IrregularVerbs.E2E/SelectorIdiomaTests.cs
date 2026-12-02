using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Tests.IrregularVerbs.E2E
{
    /// <summary>
    /// specs/idioma: el selector del menú cambia el idioma de la página y lo guarda; las páginas de autenticación lo aplican
    /// sin mostrar el selector; una página interactiva no cambia de idioma al pasar de servidor a WebAssembly. Los selectores
    /// no dependen del texto de los recursos, solo de <c>html[lang]</c> y de la dirección de los enlaces.
    /// </summary>
    public class SelectorIdiomaTests : E2ETestBase
    {
        private static string EmailAdmin => CuentaAdministradora.Email;
        private static string PasswordAdmin => CuentaAdministradora.Password;

        [Fact]
        public async Task Elegir_catalan_en_el_menu_recarga_la_misma_ruta_en_catalan_y_el_login_lo_conserva()
        {
            // /not-found es una página anónima con el menú superior.
            await Page.GotoAsync("/not-found");
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await Expect(Page.Locator("html")).ToHaveAttributeAsync("lang", "es");

            // El navegador de Playwright envía Accept-Language en inglés: sin elección guardada la plataforma sale en español.
            await Page.Locator("nav a.dropdown-toggle[aria-label]").ClickAsync();
            await Page.Locator("a.dropdown-item[href*='culture=ca']").ClickAsync();

            await Expect(Page).ToHaveURLAsync(new Regex("/not-found$"));
            await Expect(Page.Locator("html")).ToHaveAttributeAsync("lang", "ca");
            await Expect(Page.Locator("a.dropdown-item.active[aria-current=true][href*='culture=ca']")).ToHaveCountAsync(1);

            // La página de inicio de sesión aplica la cookie y no muestra el selector.
            await Page.GotoAsync("/Account/Login");
            await Expect(Page.Locator("html")).ToHaveAttributeAsync("lang", "ca");
            await Expect(Page.Locator("a[href*='Culture/Set']")).ToHaveCountAsync(0);
        }

        [Fact]
        public async Task La_eleccion_sobrevive_al_cierre_de_la_sesion()
        {
            await IniciarSesionAsync();
            await Page.GotoAsync("/Culture/Set?culture=ca&redirectUri=%2Fusuarios");
            await Expect(Page).ToHaveURLAsync(new Regex("/usuarios$"));
            await Expect(Page.Locator("html")).ToHaveAttributeAsync("lang", "ca");

            await Page.Locator("form[action='Account/Logout'] button[type=submit]").ClickAsync();
            await Page.GotoAsync("/Account/Login");

            await Expect(Page.Locator("html")).ToHaveAttributeAsync("lang", "ca");
        }

        [Fact]
        public async Task Una_pagina_interactiva_en_catalan_no_cambia_de_idioma_al_pasar_a_WebAssembly()
        {
            await IniciarSesionAsync();

            var espanol = await CargarUsuariosInteractivaAsync("es");
            var catalan = await CargarUsuariosInteractivaAsync("ca");

            // El título sale ya en el prerender del servidor y no cambia al pasar a WebAssembly; el resto del contenido solo lo
            // pinta la parte interactiva, y tiene que salir en catalán (distinto del español) para que WebAssembly use la
            // misma cultura que el servidor. Se compara el texto entero de la página y no un aviso concreto: el listado de
            // cuentas depende de los datos que crean otros tests. (Sin depender del texto de los recursos.)
            Assert.Equal(catalan.TituloPrerenderizado, catalan.TituloInteractivo);
            Assert.NotEqual(espanol.TituloInteractivo, catalan.TituloInteractivo);
            Assert.NotEqual(espanol.TextoInteractivo, catalan.TextoInteractivo);
            Assert.Equal("ca", catalan.Lang);
        }

        private sealed record PaginaCargada(string TituloPrerenderizado, string TituloInteractivo, string TextoInteractivo, string Lang);

        /// <summary>
        /// Elige el idioma, descarga el runtime de WebAssembly y vuelve a abrir /usuarios con el runtime ya en la caché: esa carga
        /// se prerenderiza en el servidor y pasa a ser interactiva en WebAssembly.
        /// </summary>
        private async Task<PaginaCargada> CargarUsuariosInteractivaAsync(string cultura)
        {
            await Page.GotoAsync($"/Culture/Set?culture={cultura}&redirectUri=%2Fusuarios");
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            Assert.True(
                await Page.EvaluateAsync<bool>("() => performance.getEntriesByType('resource').some(r => /dotnet\\.native.*\\.wasm/.test(r.name))"),
                "El runtime de WebAssembly no se ha descargado");

            await Page.GotoAsync("/usuarios", new() { WaitUntil = WaitUntilState.DOMContentLoaded });
            string tituloPrerenderizado = await Page.Locator("main h1").InnerTextAsync();
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await Page.WaitForTimeoutAsync(2000);

            return new PaginaCargada(
                tituloPrerenderizado,
                await Page.Locator("main h1").InnerTextAsync(),
                await Page.Locator("main").InnerTextAsync(),
                await Page.Locator("html").GetAttributeAsync("lang") ?? "");
        }

        private async Task IniciarSesionAsync()
        {
            await Page.GotoAsync("/Account/Login");
            await Page.Locator("#Input\\.Email").FillAsync(EmailAdmin);
            await Page.Locator("#Input\\.Password").FillAsync(PasswordAdmin);
            await Page.Locator("button[type=submit]:not([name=provider])").ClickAsync();
            await Expect(Page).Not.ToHaveURLAsync(new Regex("/Account/Login"));
        }
    }
}
