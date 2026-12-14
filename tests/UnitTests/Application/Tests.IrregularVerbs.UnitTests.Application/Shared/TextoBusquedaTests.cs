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
    }
}
