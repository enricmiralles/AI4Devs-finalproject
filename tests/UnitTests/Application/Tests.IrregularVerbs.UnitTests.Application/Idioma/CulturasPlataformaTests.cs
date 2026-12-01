using IrregularVerbs.Idioma;

namespace Tests.IrregularVerbs.UnitTests.Application.Idioma
{
    /// <summary>Hallazgo 15: idioma que se usa a partir del valor de la cabecera <c>X-Idioma</c>.</summary>
    public class CulturasPlataformaTests
    {
        [Theory]
        [InlineData(null, "es")]
        [InlineData("", "es")]
        [InlineData("es", "es")]
        [InlineData("ca", "ca")]
        [InlineData("CA", "ca")]
        [InlineData("ca-ES", "ca")]
        [InlineData("es-ES", "es")]
        [InlineData("en", "es")]
        [InlineData("en-US", "es")]
        [InlineData("ca-ES, es;q=0.8", "ca")]
        [InlineData("no es un idioma", "es")]
        public void Resolver_devuelve_una_cultura_soportada_o_la_de_por_defecto(string? valor, string esperado)
        {
            Assert.Equal(esperado, CulturasPlataforma.Resolver(valor));
        }
    }
}
