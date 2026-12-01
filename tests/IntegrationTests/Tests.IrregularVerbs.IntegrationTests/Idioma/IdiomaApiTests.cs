using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.DependencyInjection;
using IrregularVerbsWeb.InfrastructureWeb;
using Tests.IrregularVerbs.IntegrationTests.Support;
using UsuarioDominio = IrregularVerbs.Domain.Usuario.Usuario;

namespace Tests.IrregularVerbs.IntegrationTests.Idioma
{
    /// <summary>
    /// Hallazgo 15: la API usa el idioma de la cabecera <c>X-Idioma</c> y, sin ella, español (no se usan la cookie de cultura
    /// ni <c>Accept-Language</c>; ver <c>CulturaApiRequestCultureProvider</c>). Los errores de Identity salen traducidos
    /// (<c>IdentityErrorDescriberTraducido</c>).
    /// </summary>
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class IdiomaApiTests(IrregularVerbsWebFactory factory)
    {
        private static async Task<string?> CulturaDeAsync(string ruta, params (string Cabecera, string Valor)[] cabeceras)
        {
            var contexto = new DefaultHttpContext();
            contexto.Request.Path = ruta;
            foreach (var (cabecera, valor) in cabeceras)
            {
                contexto.Request.Headers[cabecera] = valor;
            }

            ProviderCultureResult? resultado = await new CulturaApiRequestCultureProvider().DetermineProviderCultureResult(contexto);

            return resultado?.UICultures.Single().Value;
        }

        [Theory]
        [InlineData("ca-ES", "ca")]
        [InlineData("ca", "ca")]
        [InlineData("es", "es")]
        [InlineData("en", "es")]
        public async Task En_la_API_el_idioma_sale_de_la_cabecera_X_Idioma(string idioma, string esperado)
        {
            Assert.Equal(esperado, await CulturaDeAsync("/api/usuarios", ("X-Idioma", idioma)));
        }

        [Fact]
        public async Task En_la_API_sin_la_cabecera_es_espanol_aunque_el_navegador_pida_otro_idioma()
        {
            Assert.Equal("es", await CulturaDeAsync("/api/usuarios", ("Accept-Language", "ca"),
                ("Cookie", ".AspNetCore.Culture=c%3Dca%7Cuic%3Dca")));
        }

        [Fact]
        public async Task Fuera_de_la_API_la_cabecera_no_decide_el_idioma()
        {
            Assert.Null(await CulturaDeAsync("/Account/Login", ("X-Idioma", "ca")));
        }

        [Theory]
        [InlineData("es", "La contraseña debe tener al menos 6 caracteres.")]
        [InlineData("ca", "La contrasenya ha de tenir almenys 6 caràcters.")]
        public async Task Los_errores_de_Identity_salen_en_el_idioma_en_uso(string idioma, string esperado)
        {
            CultureInfo anterior = CultureInfo.CurrentUICulture;
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(idioma);
            try
            {
                using var scope = factory.Services.CreateScope();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<UsuarioDominio>>();
                string email = TestApp.EmailUnico("identity-idioma");

                var resultado = await userManager.CreateAsync(new UsuarioDominio(email, email, DateTime.UtcNow, "", null, ""), "abc");

                var error = Assert.Single(resultado.Errors);
                Assert.Equal("PasswordTooShort", error.Code);
                Assert.Equal(esperado, error.Description);
            }
            finally
            {
                CultureInfo.CurrentUICulture = anterior;
            }
        }
    }
}
