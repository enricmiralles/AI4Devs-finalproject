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
            Crear("reír"), "reir", ResultadoRespuesta.Incorrecta, 0m, "reír");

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

        [Fact]
        public void CA9_apostrofo_del_movil() => Comprobar(
            Crear("asseure's"), "asseure’s", ResultadoRespuesta.Correcta, 1m, "asseure's");
    }
}
