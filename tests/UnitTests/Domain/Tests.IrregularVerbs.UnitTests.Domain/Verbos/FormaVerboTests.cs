using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;

namespace Tests.IrregularVerbs.UnitTests.Domain.Verbos
{
    public class FormaVerboTests
    {
        [Fact]
        public void Una_palabra()
        {
            var forma = new FormaVerbo(CampoVerbo.Participio, "been");

            Assert.Equal(("been", null, CombinacionPalabras.Una), (forma.Palabra1, forma.Palabra2, forma.Combinacion));
        }

        [Theory]
        [InlineData(CombinacionPalabras.Ambas, "was", "were")]
        [InlineData(CombinacionPalabras.Alternativas, "learnt", "learned")]
        public void Dos_palabras(CombinacionPalabras combinacion, string primera, string segunda)
        {
            var forma = new FormaVerbo(CampoVerbo.PasadoSimple, primera, segunda, combinacion);

            Assert.Equal((primera, segunda, combinacion), (forma.Palabra1, forma.Palabra2, forma.Combinacion));
        }

        [Fact]
        public void Recorta_los_espacios()
        {
            var forma = new FormaVerbo(CampoVerbo.PasadoSimple, "  was ", " were  ", CombinacionPalabras.Ambas);

            Assert.Equal(("was", "were"), (forma.Palabra1, forma.Palabra2));
        }

        [Theory]
        [InlineData("go", "went", CombinacionPalabras.Una)]
        [InlineData("go", null, CombinacionPalabras.Ambas)]
        [InlineData("go", "  ", CombinacionPalabras.Alternativas)]
        [InlineData("", null, CombinacionPalabras.Una)]
        [InlineData("nadá", null, CombinacionPalabras.Una)]
        [InlineData("go1", null, CombinacionPalabras.Una)]
        [InlineData("go out", null, CombinacionPalabras.Una)]
        [InlineData("go", "we-nt", CombinacionPalabras.Ambas)]
        public void Rechaza_una_forma_no_valida(string primera, string? segunda, CombinacionPalabras combinacion)
        {
            var error = Assert.Throws<ValidationException>(() => new FormaVerbo(CampoVerbo.PasadoSimple, primera, segunda, combinacion));

            Assert.Equal("VerboFormaNoValida", error.Codigo);
        }

        [Fact]
        public void La_palabra_admite_hasta_50_caracteres()
        {
            _ = new FormaVerbo(CampoVerbo.Infinitivo, new string('a', 50));

            Assert.Throws<ValidationException>(() => new FormaVerbo(CampoVerbo.Infinitivo, new string('a', 51)));
        }

        [Fact]
        public void La_traduccion_no_es_una_forma()
        {
            Assert.Throws<ValidationException>(() => new FormaVerbo(CampoVerbo.Traduccion, "go"));
        }

        [Fact]
        public void Rechaza_dos_palabras_iguales_con_distintas_mayusculas()
        {
            var error = Assert.Throws<ValidationException>(
                () => new FormaVerbo(CampoVerbo.PasadoSimple, "was", "WAS", CombinacionPalabras.Ambas));

            Assert.Equal("VerboFormaPalabrasRepetidas", error.Codigo);
        }
    }
}
