using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using Tests.IrregularVerbs.IntegrationTests.Support;

namespace Tests.IrregularVerbs.IntegrationTests.Idioma
{
    /// <summary>GET /Culture/Set: guarda la cookie de cultura (solo con un idioma soportado) y vuelve a una ruta local.</summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class CambioIdiomaTests(IrregularVerbsWebFactory factory)
    {
        [Fact]
        public async Task Elegir_un_idioma_sin_sesion_guarda_la_cookie_un_ano_y_vuelve_a_la_ruta()
        {
            using var cliente = factory.CrearCliente();

            var respuesta = await cliente.GetAsync("/Culture/Set?culture=ca&redirectUri=%2Fusuarios");

            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
            Assert.Equal("/usuarios", respuesta.Headers.Location?.OriginalString);

            string cookie = Assert.Single(CookiesDeCultura(respuesta));
            Assert.Contains("c%3Dca%7Cuic%3Dca", cookie);

            var caducidad = DateTimeOffset.Parse(
                Regex.Match(cookie, "expires=([^;]+)", RegexOptions.IgnoreCase).Groups[1].Value,
                CultureInfo.InvariantCulture);
            Assert.InRange((caducidad - DateTimeOffset.UtcNow).TotalDays, 364, 367);
            Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("samesite=lax", cookie, StringComparison.OrdinalIgnoreCase);

            // La petición siguiente, con la cookie guardada por el cliente, sale en catalán.
            Assert.Equal("ca", await ResolucionIdiomaTests.IdiomaDeLaPaginaAsync(await cliente.GetAsync("/Account/Login")));
        }

        [Fact]
        public async Task Un_idioma_no_disponible_no_guarda_ninguna_cookie()
        {
            using var cliente = factory.CrearCliente();

            var respuesta = await cliente.GetAsync("/Culture/Set?culture=en&redirectUri=%2Fusuarios");

            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
            Assert.Equal("/usuarios", respuesta.Headers.Location?.OriginalString);
            Assert.Empty(CookiesDeCultura(respuesta));
        }

        [Theory]
        [InlineData("https://ejemplo.com/x")]
        [InlineData("//ejemplo.com")]
        [InlineData("/\\ejemplo.com")]
        [InlineData("usuarios")]
        public async Task Una_ruta_de_vuelta_no_local_lleva_al_inicio_y_guarda_el_idioma(string redirectUri)
        {
            using var cliente = factory.CrearCliente();

            var respuesta = await cliente.GetAsync($"/Culture/Set?culture=ca&redirectUri={Uri.EscapeDataString(redirectUri)}");

            Assert.Equal(HttpStatusCode.Redirect, respuesta.StatusCode);
            Assert.Equal("/", respuesta.Headers.Location?.OriginalString);
            Assert.Single(CookiesDeCultura(respuesta));
        }

        private static List<string> CookiesDeCultura(HttpResponseMessage respuesta)
        {
            return respuesta.Headers.TryGetValues("Set-Cookie", out var valores)
                ? valores.Where(v => v.StartsWith(".AspNetCore.Culture=", StringComparison.Ordinal)).ToList()
                : [];
        }
    }
}
