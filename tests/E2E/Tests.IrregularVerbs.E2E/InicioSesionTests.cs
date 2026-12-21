using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace Tests.IrregularVerbs.E2E
{
    /// <summary>
    /// E01-HU01: inicio y cierre de sesión con correo y contraseña. Los selectores no dependen del texto de los recursos: se
    /// apoyan en los identificadores del formulario, en las direcciones y en comparar textos entre idiomas.
    /// </summary>
    public class InicioSesionTests : E2ETestBase
    {
        private async Task RellenarYEnviarAsync(string email, string password)
        {
            await Page.GotoAsync("/Account/Login");
            await Page.Locator("#Input\\.Email").FillAsync(email);
            await Page.Locator("#Input\\.Password").FillAsync(password);
            await Page.Locator("button[type=submit]:not([name=provider])").ClickAsync();
        }

        // CA1
        [Fact]
        public async Task Con_el_correo_y_la_contrasena_correctos_entra_y_puede_cerrar_la_sesion_desde_la_pantalla_de_inicio()
        {
            await RellenarYEnviarAsync(CuentaAdministradora.Email, CuentaAdministradora.Password);

            await Expect(Page).Not.ToHaveURLAsync(new Regex("/Account/Login"));
            await Expect(Page.Locator("form[action='Account/Logout'] button[type=submit]")).ToHaveCountAsync(1);
        }

        // CA9: correo con espacios y en mayúsculas
        [Fact]
        public async Task El_correo_con_espacios_y_mayusculas_tambien_entra()
        {
            await RellenarYEnviarAsync($"  {CuentaAdministradora.Email.ToUpperInvariant()}  ", CuentaAdministradora.Password);

            await Expect(Page).Not.ToHaveURLAsync(new Regex("/Account/Login"));
        }

        // CA2, CA3
        [Fact]
        public async Task Con_datos_incorrectos_se_queda_en_el_inicio_de_sesion_con_el_mismo_mensaje_en_los_dos_casos()
        {
            await RellenarYEnviarAsync(CuentaAdministradora.Email, "contrasena-incorrecta");
            await Expect(Page).ToHaveURLAsync(new Regex("/Account/Login"));
            string contrasenaIncorrecta = (await Page.Locator(".alerta-error").First.InnerTextAsync()).Trim();

            await RellenarYEnviarAsync($"nadie.{Guid.NewGuid():N}@ejemplo.es", "contrasena-incorrecta");
            await Expect(Page).ToHaveURLAsync(new Regex("/Account/Login"));
            string sinCuenta = (await Page.Locator(".alerta-error").First.InnerTextAsync()).Trim();

            Assert.False(string.IsNullOrWhiteSpace(contrasenaIncorrecta));
            Assert.Equal(contrasenaIncorrecta, sinCuenta);
        }

        // CA4 (la app de docker-compose.tests.yml trae el autorregistro desactivado, que es el valor por defecto)
        [Fact]
        public async Task La_pagina_de_inicio_de_sesion_no_ofrece_registro()
        {
            await Page.GotoAsync("/Account/Login");

            await Expect(Page.Locator("#Input\\.Email")).ToHaveCountAsync(1);
            await Expect(Page.Locator("a[href*='Account/Register']")).ToHaveCountAsync(0);
        }

        // CA7: tras cerrar la sesión, el botón Atrás no muestra la pantalla protegida
        [Fact]
        public async Task Tras_cerrar_la_sesion_el_boton_atras_no_vuelve_a_mostrar_una_pantalla_protegida()
        {
            await RellenarYEnviarAsync(CuentaAdministradora.Email, CuentaAdministradora.Password);
            await Expect(Page).Not.ToHaveURLAsync(new Regex("/Account/Login"));

            // Carga completa de una pantalla protegida (HTML con sesión: no se guarda en caché).
            await Page.GotoAsync("/usuarios");
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            await Expect(Page).ToHaveURLAsync(new Regex("/usuarios$"));

            await Page.Locator("form[action='Account/Logout'] button[type=submit]").ClickAsync();
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            await Page.GoBackAsync();
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            // Sin sesión, la pantalla protegida pide iniciar sesión en lugar de mostrarse desde la caché del navegador.
            await Expect(Page.Locator("#Input\\.Email")).ToHaveCountAsync(1);
            await Expect(Page.Locator("form[action='Account/Logout']")).ToHaveCountAsync(0);
        }

        // CA8
        [Fact]
        public async Task La_pagina_de_inicio_de_sesion_se_ve_en_catalan_si_se_ha_elegido()
        {
            await Page.GotoAsync("/Account/Login");
            await Expect(Page.Locator("html")).ToHaveAttributeAsync("lang", "es");
            string titularEspanol = (await Page.Locator("h1").First.InnerTextAsync()).Trim();

            await Page.GotoAsync("/Culture/Set?culture=ca&redirectUri=%2FAccount%2FLogin");

            await Expect(Page.Locator("html")).ToHaveAttributeAsync("lang", "ca");
            string titularCatalan = (await Page.Locator("h1").First.InnerTextAsync()).Trim();
            Assert.NotEqual(titularEspanol, titularCatalan);
        }
    }
}
