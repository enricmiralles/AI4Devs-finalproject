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

        private static void Comprobar(CorreccionForma correccion, ResultadoRespuesta resultado, decimal puntos, string correcta)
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
        public void CA3_CA8_respuesta_incorrecta(string respuesta) => Comprobar(
            CorrectorRespuestas.CorregirForma(Go(), CampoVerbo.PasadoSimple, respuesta), ResultadoRespuesta.Incorrecta, 0m, "went");

        [Theory]
        [InlineData("wént")]
        [InlineData("wënt")]
        [InlineData("wênt")]
        public void HU06_CA6_acento_en_una_forma(string respuesta) => Comprobar(
            CorrectorRespuestas.CorregirForma(Go(), CampoVerbo.PasadoSimple, respuesta), ResultadoRespuesta.Parcial, 0.5m, "went");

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

        private static Verbo Be() => Crear(
            new FormaVerbo(CampoVerbo.Infinitivo, "be"),
            new FormaVerbo(CampoVerbo.PasadoSimple, "was", "were", CombinacionPalabras.Ambas),
            new FormaVerbo(CampoVerbo.Participio, "been"));

        private static Verbo Learn() => Crear(
            new FormaVerbo(CampoVerbo.Infinitivo, "learn"),
            new FormaVerbo(CampoVerbo.PasadoSimple, "learnt", "learned", CombinacionPalabras.Alternativas),
            new FormaVerbo(CampoVerbo.Participio, "learnt", "learned", CombinacionPalabras.Alternativas));

        private static void ComprobarPasado(
            Verbo verbo, string respuesta, ResultadoRespuesta resultado, int numerador, int denominador)
        {
            CorreccionForma correccion = CorrectorRespuestas.CorregirForma(verbo, CampoVerbo.PasadoSimple, respuesta);

            Assert.Equal(resultado, correccion.Resultado);
            Assert.Equal((decimal)numerador / denominador, correccion.Puntos);
            Assert.Same(verbo.PasadoSimple, correccion.RespuestaCorrecta);
        }

        // E05-HU02: CA1, CA2, CA6, CA7 y los ejemplos de RN4 con dos palabras obligatorias.
        [Theory]
        [InlineData("was were", ResultadoRespuesta.Correcta, 1, 1)]
        [InlineData("were, was", ResultadoRespuesta.Correcta, 1, 1)]
        [InlineData("was", ResultadoRespuesta.Parcial, 1, 2)]
        [InlineData("was was", ResultadoRespuesta.Parcial, 1, 2)]
        [InlineData("was were been", ResultadoRespuesta.Parcial, 2, 3)]
        [InlineData("been", ResultadoRespuesta.Incorrecta, 0, 1)]
        public void HU02_dos_palabras_obligatorias(
            string respuesta, ResultadoRespuesta resultado, int numerador, int denominador) =>
            ComprobarPasado(Be(), respuesta, resultado, numerador, denominador);

        // E05-HU02: CA3, CA4, CA9, CA10 y los ejemplos de RN4 con dos alternativas.
        [Theory]
        [InlineData("learned", ResultadoRespuesta.Correcta, 1, 1)]
        [InlineData("learnt / learned", ResultadoRespuesta.Correcta, 1, 1)]
        [InlineData("learnt o learned", ResultadoRespuesta.Correcta, 1, 1)]
        [InlineData("learnt or learned", ResultadoRespuesta.Correcta, 1, 1)]
        [InlineData("learnt went", ResultadoRespuesta.Parcial, 1, 2)]
        [InlineData("learnt learnd", ResultadoRespuesta.Parcial, 3, 4)]
        [InlineData("learnt learnt", ResultadoRespuesta.Parcial, 1, 2)]
        [InlineData("learnt learned went", ResultadoRespuesta.Parcial, 2, 3)]
        public void HU02_dos_alternativas(string respuesta, ResultadoRespuesta resultado, int numerador, int denominador) =>
            ComprobarPasado(Learn(), respuesta, resultado, numerador, denominador);

        // E05-HU02: CA5 y los ejemplos de RN4 con una palabra.
        [Theory]
        [InlineData("went goed", 2)]
        [InlineData("went gone goed", 3)]
        public void HU02_las_palabras_de_mas_restan(string respuesta, int escritas) =>
            ComprobarPasado(Go(), respuesta, ResultadoRespuesta.Parcial, 1, escritas);

        // E05-HU02: R1, RN3 y CA8.
        [Theory]
        [InlineData("was/were")]
        [InlineData("was,were")]
        [InlineData("were / was.")]
        [InlineData("was o were")]
        [InlineData("was OR were")]
        [InlineData("was y were")]
        [InlineData("was i were")]
        [InlineData("was And were")]
        public void HU02_los_separadores_no_cuentan_como_palabras(string respuesta) =>
            ComprobarPasado(Be(), respuesta, ResultadoRespuesta.Correcta, 1, 1);

        [Theory]
        [InlineData("/")]
        [InlineData("y")]
        public void HU02_solo_separadores_es_sin_responder(string respuesta) =>
            ComprobarPasado(Be(), respuesta, ResultadoRespuesta.SinResponder, 0, 1);

        // E05-HU05: CA1 a CA7, CA16, CA17 y CA21.
        [Theory]
        [InlineData("give", "gave", "given", CampoVerbo.Participio, "giben", 0.5, "given")]
        [InlineData("go", "went", "gone", CampoVerbo.PasadoSimple, "wdnt", 0.5, "went")]
        [InlineData("stand", "stood", "stood", CampoVerbo.PasadoSimple, "stod", 0.5, "stood")]
        [InlineData("teach", "taught", "taught", CampoVerbo.PasadoSimple, "taughtt", 0.5, "taught")]
        [InlineData("bring", "brought", "brought", CampoVerbo.Participio, "brougth", 0.5, "brought")]
        [InlineData("bring", "brought", "brought", CampoVerbo.Participio, "brogth", 0, "brought")]
        [InlineData("choose", "chose", "chosen", CampoVerbo.Infinitivo, "chose", 0, "choose")]
        [InlineData("build", "built", "built", CampoVerbo.PasadoSimple, "duilt", 0.5, "built")]
        [InlineData("send", "sent", "sent", CampoVerbo.PasadoSimple, "sant", 0, "sent")]
        [InlineData("send", "sent", "sent", CampoVerbo.PasadoSimple, "cent", 0.5, "sent")]
        public void HU05_errores_leves_en_una_forma(
            string infinitivo, string pasado, string participio, CampoVerbo campo, string respuesta, double puntos, string correcta) =>
            Comprobar(
                CorrectorRespuestas.CorregirForma(Crear(infinitivo, pasado, participio), campo, respuesta),
                puntos == 0 ? ResultadoRespuesta.Incorrecta : ResultadoRespuesta.Parcial,
                (decimal)puntos,
                correcta);

        // E05-HU05: CA8 y CA15, y cada palabra escrita cuenta una sola vez.
        [Theory]
        [InlineData("was wre", 3, 4)]
        [InlineData("wre was", 3, 4)]
        [InlineData("wre", 1, 4)]
        [InlineData("wsa wre", 1, 2)]
        public void HU05_errores_leves_en_dos_palabras(string respuesta, int numerador, int denominador) =>
            ComprobarPasado(Be(), respuesta, ResultadoRespuesta.Parcial, numerador, denominador);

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
