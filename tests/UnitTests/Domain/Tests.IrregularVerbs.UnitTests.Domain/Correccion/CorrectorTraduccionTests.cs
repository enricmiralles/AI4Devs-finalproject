using IrregularVerbs.Domain.Correccion;
using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.Shared;

namespace Tests.IrregularVerbs.UnitTests.Domain.Correccion
{
    public class CorrectorTraduccionTests
    {
        // La primera traducción es la principal.
        private static Verbo Crear(params string[] traducciones) => new(
            new FormaVerbo(CampoVerbo.Infinitivo, "take"),
            new FormaVerbo(CampoVerbo.PasadoSimple, "took"),
            new FormaVerbo(CampoVerbo.Participio, "taken"),
            traducciones,
            new DateTime(2026, 12, 30, 0, 0, 0, DateTimeKind.Utc));

        private static void Comprobar(
            Verbo verbo, string? respuesta, ResultadoRespuesta resultado, decimal puntos, string correcta) => Assert.Equal(
            new CorreccionTraduccion(resultado, puntos, correcta),
            CorrectorRespuestas.CorregirTraduccion(verbo, respuesta));

        [Theory]
        [InlineData("coger", "coger")]
        [InlineData("agafar", "agafar")]
        [InlineData(" AGAFAR. ", "agafar")]
        public void CA1_CA2_vale_cualquiera_de_las_traducciones(string respuesta, string correcta) => Comprobar(
            Crear("coger", "agafar"), respuesta, ResultadoRespuesta.Correcta, 1m, correcta);

        [Fact]
        public void CA3_traduccion_con_varias_palabras() => Comprobar(
            Crear("posar-se d'acord"), "Posar-se  d'acord", ResultadoRespuesta.Correcta, 1m, "posar-se d'acord");

        [Theory]
        [InlineData("comer")]
        [InlineData("coger, agafar")]
        public void CA4_CA5_traduccion_incorrecta(string respuesta) => Comprobar(
            Crear("coger", "agafar"), respuesta, ResultadoRespuesta.Incorrecta, 0m, "coger");

        [Fact]
        public void CA6_sin_el_acento() => Comprobar(
            Crear("reír"), "reir", ResultadoRespuesta.Parcial, 0.5m, "reír");

        // E05-HU06: CA1 a CA4.
        [Theory]
        [InlineData("reir", "reír", "riure")]
        [InlineData("cóger", "coger", "agafar")]
        [InlineData("conéixer", "conèixer", "saber")]
        [InlineData("arguir", "argüir", "discutir")]
        public void HU06_un_error_de_acento(string respuesta, string correcta, string otra) => Comprobar(
            Crear(correcta, otra), respuesta, ResultadoRespuesta.Parcial, 0.5m, correcta);

        // E05-HU06: CA5 y CA7.
        [Fact]
        public void HU06_acento_y_otro_error() => Comprobar(
            Crear("reír"), "rier", ResultadoRespuesta.Incorrecta, 0m, "reír");

        [Fact]
        public void HU06_las_mayusculas_no_cambian_nada() => Comprobar(
            Crear("reír"), "REÍR", ResultadoRespuesta.Correcta, 1m, "reír");

        [Theory]
        [InlineData(null)]
        [InlineData("   ")]
        public void CA7_sin_respuesta(string? respuesta) => Comprobar(
            Crear("coger", "agafar"), respuesta, ResultadoRespuesta.SinResponder, 0m, "coger");

        [Theory]
        [InlineData("il.luminar")]
        [InlineData("il·luminar")]
        public void CA8_punto_volado_escrito_como_punto(string respuesta) => Comprobar(
            Crear("il·luminar"), respuesta, ResultadoRespuesta.Correcta, 1m, "il·luminar");

        // E05-HU05: CA9, CA11, CA12, CA18 a CA20 y CA22.
        [Theory]
        [InlineData("conseguri", "conseguir")]
        [InlineData("illuminar", "il·luminar")]
        [InlineData("fermal", "fer mal")]
        [InlineData("sonyar", "soñar")]
        [InlineData("ensenar", "enseñar")]
        [InlineData("comenssar", "començar")]
        [InlineData("comencar", "començar")]
        public void HU05_un_error_leve_en_la_traduccion(string respuesta, string correcta) => Comprobar(
            Crear(correcta), respuesta, ResultadoRespuesta.Parcial, 0.5m, correcta);

        // E05-HU05: CA10 y CA13.
        [Theory]
        [InlineData("posra-se d'acrod", "posar-se d'acord")]
        [InlineData("r", "ir")]
        public void HU05_traduccion_que_no_es_un_error_leve(string respuesta, string correcta) => Comprobar(
            Crear(correcta), respuesta, ResultadoRespuesta.Incorrecta, 0m, correcta);

        // E05-HU05: CA14.
        [Fact]
        public void HU05_parecida_a_dos_traducciones_muestra_la_principal() => Comprobar(
            Crear("aprendre", "aprender"), "aprende", ResultadoRespuesta.Parcial, 0.5m, "aprendre");

        [Theory]
        [InlineData("asseure’s")]
        [InlineData("asseure‘s")]
        [InlineData("asseure´s")]
        [InlineData("asseure`s")]
        [InlineData("asseureʼs")]
        [InlineData("asseure′s")]
        public void CA9_apostrofo_del_movil(string respuesta) => Comprobar(
            Crear("asseure's"), respuesta, ResultadoRespuesta.Correcta, 1m, "asseure's");
    }
}
