using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Tests.IrregularVerbs.IntegrationTests.Support;
using Errores = IrregularVerbs.Idioma.Recursos.Errores;
using RecursosApp = IrregularVerbs.Idioma.Textos;

namespace Tests.IrregularVerbs.IntegrationTests.Idioma
{
    /// <summary>
    /// Resolución del idioma de cada petición: cookie de cultura, después Accept-Language y, si no, español. Se comprueba
    /// con el atributo lang de la página de inicio de sesión (estática y sin selector).
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class ResolucionIdiomaTests(IrregularVerbsWebFactory factory)
    {
        [Theory]
        [InlineData(null, "es")]
        [InlineData("en", "es")]
        [InlineData("ca-ES", "ca")]
        [InlineData("en, ca;q=0.9, es;q=0.8", "ca")]
        public async Task Sin_eleccion_guardada_el_idioma_sale_de_Accept_Language(string? acceptLanguage, string esperado)
        {
            using var cliente = factory.CrearCliente();
            using var peticion = new HttpRequestMessage(HttpMethod.Get, "/Account/Login");

            if (acceptLanguage is not null)
            {
                peticion.Headers.Add("Accept-Language", acceptLanguage);
            }

            var respuesta = await cliente.SendAsync(peticion);

            Assert.Equal(esperado, await IdiomaDeLaPaginaAsync(respuesta));
        }

        [Fact]
        public async Task La_cookie_de_cultura_prevalece_sobre_Accept_Language()
        {
            using var cliente = factory.CrearCliente();
            using var peticion = PeticionConCookieDeCultura("/Account/Login", "ca");
            peticion.Headers.Add("Accept-Language", "es");

            var respuesta = await cliente.SendAsync(peticion);

            Assert.Equal("ca", await IdiomaDeLaPaginaAsync(respuesta));
        }

        [Fact]
        public async Task El_parametro_culture_de_la_url_no_cambia_el_idioma()
        {
            using var cliente = factory.CrearCliente();

            var respuesta = await cliente.GetAsync("/Account/Login?culture=ca");

            Assert.Equal("es", await IdiomaDeLaPaginaAsync(respuesta));
        }

        [Fact]
        public async Task La_gestion_de_la_cuenta_y_la_pagina_no_encontrada_salen_en_catalan()
        {
            string email = TestApp.EmailUnico("idioma");
            await factory.CrearCuentaAsync(email);
            using var cliente = await factory.IniciarSesionAsync(email);
            await cliente.GetAsync("/Culture/Set?culture=ca&redirectUri=%2F");

            string gestion = await TextoDeLaPaginaAsync(cliente, "/Account/Manage");
            // Se pide /not-found y no una dirección inexistente: hoy una dirección inexistente responde 404 con el cuerpo vacío
            // (ya ocurría antes de este cambio) y no llega a mostrar la página.
            string noEncontrada = await TextoDeLaPaginaAsync(cliente, "/not-found");

            // Los valores esperados se leen del recurso en catalán, no se escriben en el test.
            Assert.Contains(TextoDelRecurso("ca", "GestionCuentaTitulo"), gestion);
            Assert.Contains(TextoDelRecurso("ca", "GestionCuentaSubtitulo"), gestion);
            Assert.Contains(TextoDelRecurso("ca", "NoEncontradaMensaje"), noEncontrada);
            Assert.DoesNotContain(TextoDelRecurso("es", "NoEncontradaMensaje"), noEncontrada);
        }

        [Fact]
        public async Task El_email_no_valido_del_login_se_valida_con_el_mensaje_del_idioma_activo()
        {
            using var cliente = factory.CrearCliente();
            await cliente.GetAsync("/Culture/Set?culture=ca&redirectUri=%2F");

            var respuesta = await cliente.EnviarFormularioAsync("/Account/Login", new Dictionary<string, string>
            {
                ["Input.Email"] = "esto-no-es-un-email",
                ["Input.Password"] = TestApp.PasswordPorDefecto,
                ["Input.RememberMe"] = "false",
            });
            string html = WebUtility.HtmlDecode(await respuesta.Content.ReadAsStringAsync());

            // La plantilla del recurso es "{0} ...": se comprueba el texto que sigue al nombre del campo.
            string plantilla = Errores.ResourceManager.GetString("Error_Email", new CultureInfo("ca"))!;
            string cola = plantilla[(plantilla.IndexOf("{0}", StringComparison.Ordinal) + 3)..];
            Assert.Contains(cola, html);
        }

        private static async Task<string> TextoDeLaPaginaAsync(HttpClient cliente, string ruta)
        {
            var respuesta = await cliente.GetAsync(ruta);

            Assert.True(
                respuesta.StatusCode is HttpStatusCode.OK or HttpStatusCode.NotFound,
                $"{ruta} devolvió {(int)respuesta.StatusCode}");

            // Blazor escapa como entidades los caracteres no ASCII ("&#xE0;").
            return WebUtility.HtmlDecode(await respuesta.Content.ReadAsStringAsync());
        }

        private string TextoDelRecurso(string cultura, string clave)
        {
            var anterior = CultureInfo.CurrentUICulture;
            CultureInfo.CurrentUICulture = new CultureInfo(cultura);

            try
            {
                return factory.Services.GetRequiredService<IStringLocalizer<RecursosApp>>()[clave].Value;
            }
            finally
            {
                CultureInfo.CurrentUICulture = anterior;
            }
        }

        internal static HttpRequestMessage PeticionConCookieDeCultura(string ruta, string cultura)
        {
            var peticion = new HttpRequestMessage(HttpMethod.Get, ruta);
            string valor = CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(cultura));
            peticion.Headers.Add("Cookie", $"{CookieRequestCultureProvider.DefaultCookieName}={Uri.EscapeDataString(valor)}");

            return peticion;
        }

        internal static async Task<string> IdiomaDeLaPaginaAsync(HttpResponseMessage respuesta)
        {
            Assert.True(respuesta.IsSuccessStatusCode, $"Se esperaba éxito y llegó {(int)respuesta.StatusCode}");

            string html = await respuesta.Content.ReadAsStringAsync();
            var coincidencia = Regex.Match(html, "<html[^>]*\\slang=\"([^\"]*)\"");

            Assert.True(coincidencia.Success, "La página no declara el atributo lang en <html>");

            return coincidencia.Groups[1].Value;
        }
    }
}
