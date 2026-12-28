using IrregularVerbs.Domain.Rondas;
using IrregularVerbs.Shared.Exceptions;

namespace Tests.IrregularVerbs.UnitTests.Domain.Rondas
{
    public class RondaTests
    {
        private static readonly DateOnly Hoy = new(2026, 12, 28);

        private static Ronda Crear(
            string? nombre = "Semana 1", DateOnly? inicio = null, DateOnly? fin = null, int? maximo = null, int[]? verbos = null)
            => new(1, nombre, inicio ?? Hoy, fin ?? Hoy.AddDays(6), maximo, verbos ?? [1, 2]);

        private static string Codigo(Action crear) => Assert.Throws<ValidationException>(crear).Codigo;

        [Fact]
        public void Guarda_el_nombre_recortado_y_normalizado_y_los_verbos_sin_repetir()
        {
            Ronda ronda = Crear("  Semana Última  ", verbos: [3, 3, 4]);

            Assert.Equal("Semana Última", ronda.Nombre);
            Assert.Equal("semana ultima", ronda.NombreNormalizado);
            Assert.Equal([3, 4], ronda.Verbos.Select(v => v.VerboId));
            Assert.Equal(1, ronda.VersionVerbos);
            Assert.Null(ronda.MaximoVerbosPrueba);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void El_nombre_es_obligatorio(string? nombre)
            => Assert.Equal("RondaNombreNoValido", Codigo(() => Crear(nombre)));

        [Fact]
        public void El_nombre_admite_100_caracteres_y_no_101()
        {
            Assert.Equal(100, Crear($" {new string('a', 100)} ").Nombre.Length);
            Assert.Equal("RondaNombreNoValido", Codigo(() => Crear(new string('a', 101))));
        }

        [Fact]
        public void La_ronda_puede_durar_un_dia_y_ser_pasada_pero_no_acabar_antes_de_empezar()
        {
            var pasado = new DateOnly(2000, 1, 1);

            Assert.Equal(pasado, Crear(inicio: pasado, fin: pasado).FechaFin);
            Assert.Equal("RondaFechasNoValidas", Codigo(() => Crear(inicio: Hoy, fin: Hoy.AddDays(-1))));
            Assert.Equal("RondaFechasNoValidas", Codigo(() => new Ronda(1, "a", null, Hoy, null, [1])));
            Assert.Equal("RondaFechasNoValidas", Codigo(() => new Ronda(1, "a", Hoy, null, null, [1])));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-3)]
        public void El_maximo_es_1_o_mas(int maximo)
            => Assert.Equal("RondaMaximoNoValido", Codigo(() => Crear(maximo: maximo)));

        [Fact]
        public void El_maximo_puede_superar_el_numero_de_verbos() => Assert.Equal(50, Crear(maximo: 50).MaximoVerbosPrueba);

        [Fact]
        public void Hace_falta_al_menos_un_verbo() => Assert.Equal("RondaSinVerbos", Codigo(() => Crear(verbos: [])));
    }
}
