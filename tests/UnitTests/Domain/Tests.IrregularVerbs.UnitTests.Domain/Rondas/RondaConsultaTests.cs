using IrregularVerbs.Domain.Rondas;
using IrregularVerbs.Shared;

namespace Tests.IrregularVerbs.UnitTests.Domain.Rondas
{
    /// <summary>E04-HU03: situación de una ronda y verbos nuevos.</summary>
    public class RondaConsultaTests
    {
        private static readonly DateOnly Dia = new(2026, 12, 28);

        private static Ronda Crear(DateOnly inicio, params int[] verbos) => new(1, "Semana", inicio, inicio.AddDays(6), null, verbos);

        [Theory]
        [InlineData(-1, false, SituacionRonda.NoEmpezada)]
        [InlineData(0, false, SituacionRonda.Activa)]
        [InlineData(6, false, SituacionRonda.Activa)]
        [InlineData(7, false, SituacionRonda.Pasada)]
        [InlineData(-1, true, SituacionRonda.NoAbierta)]
        [InlineData(0, true, SituacionRonda.Pasada)]
        [InlineData(7, true, SituacionRonda.Pasada)]
        public void La_situacion_sale_de_las_fechas_y_del_curso(int dias, bool finalizado, SituacionRonda esperada)
            => Assert.Equal(esperada, Crear(Dia, 1).Situacion(Dia.AddDays(dias), finalizado));

        [Fact]
        public void Una_ronda_sin_verbos_se_muestra_como_sin_verbos()
        {
            Ronda ronda = Crear(Dia, 1);
            // Solo ocurre al desactivar verbos (E12): aquí se prepara vaciando la lista.
            ((List<RondaVerbo>)ronda.Verbos).Clear();

            Assert.Equal(SituacionRonda.SinVerbos, ronda.Situacion(Dia, cursoFinalizado: true));
        }

        [Fact]
        public void Es_nuevo_lo_que_no_estaba_en_ninguna_ronda_anterior()
        {
            const int go = 1, see = 2, eat = 3;
            Ronda primera = Crear(Dia, go, see);
            Ronda segunda = Crear(Dia.AddDays(7), see);
            Ronda tercera = Crear(Dia.AddDays(14), go, see, eat);
            Ronda[] curso = [tercera, primera, segunda];

            Assert.Equal([go, see], primera.VerbosNuevos(curso).Order());
            Assert.Empty(segunda.VerbosNuevos(curso));
            // go reaparece: ya salió en la primera.
            Assert.Equal([eat], tercera.VerbosNuevos(curso));
        }

        [Fact]
        public void Entre_rondas_con_la_misma_fecha_de_inicio_ninguna_es_anterior()
        {
            Ronda una = Crear(Dia, 1);
            Ronda otra = Crear(Dia, 1);

            Assert.Equal([1], una.VerbosNuevos([una, otra]));
            Assert.Equal([1], otra.VerbosNuevos([una, otra]));
        }
    }
}
