using IrregularVerbs.Shared;

namespace Tests.IrregularVerbs.UnitTests.Application.Shared
{
    public class TextoBusquedaTests
    {
        [Theory]
        [InlineData("Núria", "nuria")]
        [InlineData("Nuria", "núria")]
        [InlineData("LAURA", "laura")]
        [InlineData("Laura Pérez", "perez")]
        [InlineData("laura@ejemplo.es", "EJEMPLO")]
        [InlineData("Laura", "aur")]
        [InlineData("Laura", "")]
        [InlineData("Laura", null)]
        [InlineData(null, null)]
        [InlineData(null, "")]
        public void Contiene_coincide(string? texto, string? buscado)
        {
            Assert.True(TextoBusqueda.Contiene(texto, buscado));
        }

        [Theory]
        [InlineData("Laura", "marta")]
        [InlineData(null, "a")]
        [InlineData("", "a")]
        public void Contiene_no_coincide(string? texto, string? buscado)
        {
            Assert.False(TextoBusqueda.Contiene(texto, buscado));
        }

        [Theory]
        [InlineData("  Curso de Pruebas  ", "curso de pruebas")]
        [InlineData("NÚRIA Façana", "nuria facana")]
        [InlineData("col·locar", "col·locar")]
        [InlineData(null, "")]
        public void Normalizar_recorta_pasa_a_minusculas_y_quita_los_acentos(string? texto, string esperado)
        {
            Assert.Equal(esperado, TextoBusqueda.Normalizar(texto));
        }

        [Theory]
        [InlineData("Núria", "nuria")]
        [InlineData("Inglés 1ºA", "INGLES 1ºa")]
        [InlineData("Año", "ano")]
        public void Normalizar_iguala_los_textos_que_Contiene_considera_iguales(string uno, string otro)
        {
            Assert.True(TextoBusqueda.Contiene(uno, otro) && TextoBusqueda.Contiene(otro, uno));
            Assert.Equal(TextoBusqueda.Normalizar(uno), TextoBusqueda.Normalizar(otro));
        }
    }
}
