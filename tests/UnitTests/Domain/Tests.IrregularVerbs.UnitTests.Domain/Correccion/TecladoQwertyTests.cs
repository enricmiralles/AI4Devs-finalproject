using IrregularVerbs.Domain.Correccion;

namespace Tests.IrregularVerbs.UnitTests.Domain.Correccion
{
    public class TecladoQwertyTests
    {
        [Theory]
        [InlineData('b', 'v')] // Misma fila.
        [InlineData('l', 'ñ')]
        [InlineData('d', 'e')] // Fila de arriba.
        [InlineData('d', 'r')]
        [InlineData('d', 'x')] // Fila de abajo.
        [InlineData('d', 'c')]
        [InlineData('p', 'ñ')]
        public void Vecinas_en_los_dos_sentidos(char una, char otra)
        {
            Assert.True(TecladoQwerty.SonVecinas(una, otra));
            Assert.True(TecladoQwerty.SonVecinas(otra, una));
        }

        [Theory]
        [InlineData('d', 'd')]
        [InlineData('d', 'g')]
        [InlineData('d', 'w')]
        [InlineData('d', 't')]
        [InlineData('q', 'z')]
        [InlineData('e', 'a')]
        [InlineData('e', 'é')]
        public void No_vecinas(char una, char otra) => Assert.False(TecladoQwerty.SonVecinas(una, otra));

        [Theory]
        [InlineData('b', 'd', true)]
        [InlineData('q', 'p', true)]
        [InlineData('p', 'b', true)]
        [InlineData('u', 'n', true)]
        [InlineData('d', 'p', false)]
        [InlineData('b', 'b', false)]
        public void Confusiones_por_la_forma(char una, char otra, bool esperado) =>
            Assert.Equal(esperado, TecladoQwerty.SeConfundenPorForma(una, otra));

        [Theory]
        [InlineData('i', 'í', true)]
        [InlineData('é', 'è', true)]
        [InlineData('ü', 'u', true)]
        [InlineData('í', 'ï', true)]
        [InlineData('e', 'ë', true)]
        [InlineData('o', 'ö', true)]
        [InlineData('a', 'â', true)]
        [InlineData('y', 'ý', true)]
        [InlineData('a', 'é', false)]
        [InlineData('n', 'ñ', false)]
        [InlineData('a', 'a', false)]
        public void Solo_cambia_el_acento(char una, char otra, bool esperado) =>
            Assert.Equal(esperado, TecladoQwerty.SoloCambiaElAcento(una, otra));

        [Fact]
        public void Confusiones_por_el_sonido() => Assert.Equal(
            ["c,ç,s,ss", "ñ,ny,n"],
            TecladoQwerty.GrafiasPorSonido.Select(grupo => string.Join(',', grupo)));
    }
}
