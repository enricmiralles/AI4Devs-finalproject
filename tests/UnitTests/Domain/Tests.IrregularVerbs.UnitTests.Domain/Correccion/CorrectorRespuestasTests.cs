using IrregularVerbs.Domain.Correccion;
using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.Shared;

namespace Tests.IrregularVerbs.UnitTests.Domain.Correccion
{
    public class CorrectorRespuestasTests
    {
        private static Verbo Crear(string infinitivo, string pasado, string participio) => Crear(
            new FormaVerbo(CampoVerbo.Infinitivo, infinitivo),
            new FormaVerbo(CampoVerbo.PasadoSimple, pasado),
            new FormaVerbo(CampoVerbo.Participio, participio));

        private static Verbo Crear(FormaVerbo infinitivo, FormaVerbo pasado, FormaVerbo participio) =>
            new(infinitivo, pasado, participio, ["ir"], new DateTime(2026, 12, 30, 0, 0, 0, DateTimeKind.Utc));

        private static Verbo Go() => Crear("go", "went", "gone");

        private static void Comprobar(CorreccionRespuesta correccion, ResultadoRespuesta resultado, decimal puntos, string correcta)
        {
            Assert.Equal(resultado, correccion.Resultado);
            Assert.Equal(puntos, correccion.Puntos);
            Assert.Equal(correcta, correccion.RespuestaCorrecta.Palabra1);
        }

        [Fact]
        public void CA1_respuesta_correcta() => Comprobar(
            CorrectorRespuestas.CorregirForma(Go(), CampoVerbo.PasadoSimple, "went"), ResultadoRespuesta.Correcta, 1m, "went");

        [Theory]
        [InlineData("  Went ")]
        [InlineData("went.")]
        public void CA2_CA11_las_diferencias_que_no_cuentan_no_restan(string respuesta) => Comprobar(
            CorrectorRespuestas.CorregirForma(Go(), CampoVerbo.PasadoSimple, respuesta), ResultadoRespuesta.Correcta, 1m, "went");

        // CA8: la práctica y la prueba usan esta misma corrección, así que «goed» vale lo mismo en las dos.
        [Theory]
        [InlineData("goed")]
        [InlineData("wént")]
        [InlineData("went goed")]
        public void CA3_CA8_respuesta_incorrecta(string respuesta) => Comprobar(
            CorrectorRespuestas.CorregirForma(Go(), CampoVerbo.PasadoSimple, respuesta), ResultadoRespuesta.Incorrecta, 0m, "went");

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(".")]
        public void CA4_sin_respuesta(string? respuesta) => Comprobar(
            CorrectorRespuestas.CorregirForma(Go(), CampoVerbo.PasadoSimple, respuesta), ResultadoRespuesta.SinResponder, 0m, "went");

        [Fact]
        public void CA5_otra_forma_del_mismo_verbo_es_incorrecta() => Comprobar(
            CorrectorRespuestas.CorregirForma(Crear("sing", "sang", "sung"), CampoVerbo.Participio, "sang"),
            ResultadoRespuesta.Incorrecta, 0m, "sung");

        [Fact]
        public void CA6_formas_iguales_en_el_verbo() => Comprobar(
            CorrectorRespuestas.CorregirForma(Crear("cut", "cut", "cut"), CampoVerbo.Participio, "cut"),
            ResultadoRespuesta.Correcta, 1m, "cut");

        [Theory]
        [InlineData(CombinacionPalabras.Ambas)]
        [InlineData(CombinacionPalabras.Alternativas)]
        public void Una_forma_pedida_de_dos_palabras_no_se_admite(CombinacionPalabras combinacion)
        {
            Verbo verbo = Crear(
                new FormaVerbo(CampoVerbo.Infinitivo, "be"),
                new FormaVerbo(CampoVerbo.PasadoSimple, "was", "were", combinacion),
                new FormaVerbo(CampoVerbo.Participio, "been"));

            Assert.Throws<NotSupportedException>(
                () => CorrectorRespuestas.CorregirForma(verbo, CampoVerbo.PasadoSimple, "was"));
        }

        [Fact]
        public void La_traduccion_no_se_corrige_como_una_forma() => Assert.Throws<ArgumentOutOfRangeException>(
            () => CorrectorRespuestas.CorregirForma(Go(), CampoVerbo.Traduccion, "ir"));

        [Theory]
        [InlineData(CampoVerbo.Infinitivo, new[] { CampoVerbo.PasadoSimple, CampoVerbo.Participio, CampoVerbo.Traduccion })]
        [InlineData(CampoVerbo.PasadoSimple, new[] { CampoVerbo.Infinitivo, CampoVerbo.Participio, CampoVerbo.Traduccion })]
        [InlineData(CampoVerbo.Participio, new[] { CampoVerbo.Infinitivo, CampoVerbo.PasadoSimple, CampoVerbo.Traduccion })]
        [InlineData(CampoVerbo.Traduccion, new[] { CampoVerbo.Infinitivo, CampoVerbo.PasadoSimple, CampoVerbo.Participio })]
        public void CA7_la_pista_no_se_corrige(CampoVerbo pista, CampoVerbo[] esperados) =>
            Assert.Equal(esperados, CorrectorRespuestas.CamposACompletar(pista));
    }
}
