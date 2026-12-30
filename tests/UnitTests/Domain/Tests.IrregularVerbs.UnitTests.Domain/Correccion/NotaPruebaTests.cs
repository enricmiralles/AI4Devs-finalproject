using IrregularVerbs.Domain.Correccion;
using IrregularVerbs.Shared;

namespace Tests.IrregularVerbs.UnitTests.Domain.Correccion
{
    public class NotaPruebaTests
    {
        private static CorreccionRespuesta Respuesta(decimal puntos) => new CorreccionTraduccion(
            puntos switch
            {
                1m => ResultadoRespuesta.Correcta,
                0m => ResultadoRespuesta.Incorrecta,
                _ => ResultadoRespuesta.Parcial,
            },
            puntos,
            "ir");

        /// <summary>Una prueba con las respuestas dadas y el resto, hasta los puntos posibles, sin acertar.</summary>
        private static NotaPrueba Calcular(int posibles, params decimal[] puntos) => NotaPrueba.Calcular(
            puntos.Concat(Enumerable.Repeat(0m, posibles - puntos.Length)).Select(Respuesta));

        private static decimal[] Veces(int cantidad, decimal puntos) => Enumerable.Repeat(puntos, cantidad).ToArray();

        [Fact]
        public void CA1_todo_correcto() =>
            Assert.Equal(new NotaPrueba(9m, 9, 100m, 100), Calcular(9, Veces(9, 1m)));

        [Fact]
        public void CA2_nota_con_decimales() =>
            Assert.Equal(new NotaPrueba(8.5m, 9, 94.444444m, 94), Calcular(9, [.. Veces(8, 1m), 0.5m]));

        [Fact]
        public void CA3_las_respuestas_en_blanco_cuentan_como_posibles() =>
            Assert.Equal(new NotaPrueba(3m, 6, 50m, 50), Calcular(6, Veces(3, 1m)));

        [Fact]
        public void CA4_casi_todo_correcto_se_muestra_como_100()
        {
            NotaPrueba nota = Calcular(150, [.. Veces(149, 1m), 0.5m]);

            Assert.Equal(99.666667m, nota.Exacta);
            Assert.Equal(100, nota.Mostrada);
        }

        [Fact]
        public void CA5_casi_nada_correcto_se_muestra_como_0()
        {
            NotaPrueba nota = Calcular(150, 0.5m);

            Assert.Equal(0.333333m, nota.Exacta);
            Assert.Equal(0, nota.Mostrada);
        }

        [Fact]
        public void CA6_nada_correcto() => Assert.Equal(new NotaPrueba(0m, 6, 0m, 0), Calcular(6));

        // 2,5 sobre 4 es 62,5: con el redondeo al par saldría 62.
        [Fact]
        public void Las_medias_se_redondean_hacia_arriba() =>
            Assert.Equal(63, Calcular(4, 1m, 1m, 0.5m).Mostrada);

        // Tres veces 1/3 es 1 punto de 40: un 2,5 exacto, aunque la suma en decimal quede justo por debajo de 1.
        [Fact]
        public void Los_tercios_no_bajan_una_media() =>
            Assert.Equal(3, Calcular(40, Veces(3, 1m / 3)).Mostrada);

        [Fact]
        public void Sin_respuestas_no_hay_nota() => Assert.Throws<ArgumentException>(() => NotaPrueba.Calcular([]));
    }
}
