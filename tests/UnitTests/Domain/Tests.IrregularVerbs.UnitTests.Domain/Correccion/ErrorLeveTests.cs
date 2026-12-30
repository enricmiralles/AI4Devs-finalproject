using IrregularVerbs.Domain.Correccion;

namespace Tests.IrregularVerbs.UnitTests.Domain.Correccion
{
    public class ErrorLeveTests
    {
        [Theory]
        [InlineData("giben", "given")] // Letra cambiada.
        [InlineData("GIBEN", "given")]
        [InlineData("stod", "stood")] // Falta.
        [InlineData("sto", "stop")]
        [InlineData("taughtt", "taught")] // Sobra.
        [InlineData("wwent", "went")]
        [InlineData("brougth", "brought")] // Cambiadas de orden.
        [InlineData("comenssar", "començar")] // Grafías.
        [InlineData("començar", "comenssar")]
        [InlineData("comensar", "comencar")]
        [InlineData("sonyar", "soñar")]
        [InlineData("anyo", "año")]
        [InlineData("soñar", "sonyar")]
        [InlineData("despertar se", "despertar-se")] // Signos.
        public void Un_solo_error_leve(string escrita, string esperada) => Assert.True(ErrorLeve.Es(escrita, esperada));

        [Theory]
        [InlineData("went", "went")]
        [InlineData("WENT", "went")]
        [InlineData("sant", "sent")] // Letra que no es vecina ni se confunde.
        [InlineData("fer-mal", "feramal")] // Un signo por una letra.
        [InlineData("brogth", "brought")] // Dos errores.
        [InlineData("comenssa", "començar")]
        [InlineData("r", "ir")] // Una sola letra.
        [InlineData("", "a")]
        public void No_es_un_error_leve(string escrita, string esperada) => Assert.False(ErrorLeve.Es(escrita, esperada));
    }
}
