using IrregularVerbs.Domain.Correccion;

namespace Tests.IrregularVerbs.UnitTests.Domain.Correccion
{
    public class NormalizadorRespuestasTests
    {
        [Theory]
        [InlineData("  Went ", "Went")]
        [InlineData("fer \t  mal", "fer mal")]
        [InlineData("went.", "went")]
        [InlineData("went ?!;:, .", "went")]
        [InlineData("asseure’s", "asseure's")]
        [InlineData("asseure‘s", "asseure's")]
        [InlineData("rei\u0301r", "reír")]
        [InlineData("wént", "wént")]
        [InlineData(" . ", "")]
        [InlineData(null, "")]
        public void Quita_las_diferencias_que_no_cuentan(string? respuesta, string esperada) =>
            Assert.Equal(esperada, NormalizadorRespuestas.Normalizar(respuesta));
    }
}
