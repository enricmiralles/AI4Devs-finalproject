using IrregularVerbs.Domain.Rondas;
using IrregularVerbs.Domain.Rondas.Events;
using IrregularVerbs.Shared.Exceptions;

namespace Tests.IrregularVerbs.UnitTests.Domain.Rondas
{
    /// <summary><see cref="Ronda.Editar"/> y los eventos de la ronda.</summary>
    public class RondaEdicionTests
    {
        private static readonly DateOnly Hoy = new(2026, 12, 28);
        private static readonly DateOnly Manana = Hoy.AddDays(1);

        private static Ronda Crear(DateOnly? inicio = null) => new(1, "Semana 1", inicio ?? Hoy, Hoy.AddDays(6), 10, [1, 2]);

        private static CambiosRonda Editar(
            Ronda ronda, int[] verbos, DateOnly? inicio = null, DateOnly? fin = null, string nombre = "Semana 1", int? maximo = 10,
            params int[] desactivados)
            => ronda.Editar(nombre, inicio ?? ronda.FechaInicio, fin ?? ronda.FechaFin, maximo, verbos, Hoy, desactivados.ToHashSet());

        private static int[] Ids(Ronda ronda) => ronda.Verbos.Select(v => v.VerboId).Order().ToArray();

        [Fact]
        public void Cambia_los_datos_sin_tocar_la_version_ni_registrar_eventos()
        {
            Ronda ronda = Crear();

            CambiosRonda cambios = Editar(ronda, [2, 1], fin: Hoy.AddDays(20), nombre: "  Última ", maximo: null);

            Assert.Equal(("Última", "ultima", Hoy.AddDays(20)), (ronda.Nombre, ronda.NombreNormalizado, ronda.FechaFin));
            Assert.Null(ronda.MaximoVerbosPrueba);
            Assert.False(cambios.ListaCambiada);
            Assert.Equal(1, ronda.VersionVerbos);
            Assert.Empty(ronda.Events);
        }

        [Theory]
        [InlineData("", 0, 10, "RondaNombreNoValido")]
        [InlineData("a", -1, 10, "RondaFechasNoValidas")]
        [InlineData("a", 0, 0, "RondaMaximoNoValido")]
        public void Aplica_las_validaciones_del_alta_sin_cambiar_nada(string nombre, int dias, int maximo, string codigo)
        {
            Ronda ronda = Crear();

            var error = Assert.Throws<ValidationException>(
                () => Editar(ronda, [3], fin: Hoy.AddDays(dias), nombre: nombre, maximo: maximo));

            Assert.Equal(codigo, error.Codigo);
            Assert.Equal("Semana 1", ronda.Nombre);
            Assert.Equal([1, 2], Ids(ronda));
        }

        [Fact]
        public void No_puede_quedar_sin_verbos()
            => Assert.Equal("RondaSinVerbos", Assert.Throws<ValidationException>(() => Editar(Crear(), [])).Codigo);

        [Theory]
        [InlineData(new[] { 1, 2, 3 })]
        [InlineData(new[] { 1 })]
        [InlineData(new[] { 1, 3 })]
        public void Cambiar_la_lista_sube_la_version_y_lo_registra(int[] verbos)
        {
            Ronda ronda = Crear();

            Assert.True(Editar(ronda, verbos).ListaCambiada);
            Assert.Equal(verbos, Ids(ronda));
            Assert.Equal(2, ronda.VersionVerbos);
            Assert.IsType<VerbosRondaCambiadosEvent>(Assert.Single(ronda.Events));
        }

        [Fact]
        public void Al_volver_a_no_empezada_se_retiran_los_desactivados_sin_contar_como_cambio_de_quien_edita()
        {
            Ronda ronda = Crear();

            CambiosRonda cambios = Editar(ronda, [1, 2], inicio: Manana, desactivados: [2]);

            Assert.False(cambios.ListaCambiada);
            Assert.False(cambios.QuedaSinVerbos);
            Assert.Equal([2], cambios.VerbosRetirados);
            Assert.Equal([1], Ids(ronda));
            Assert.Equal(2, ronda.VersionVerbos);
            Assert.Empty(ronda.Events);
        }

        [Fact]
        public void Si_la_retirada_la_deja_sin_verbos_lo_registra_y_despues_se_pueden_cambiar_sus_datos()
        {
            Ronda ronda = Crear();

            Assert.True(Editar(ronda, [1, 2], inicio: Manana, desactivados: [1, 2]).QuedaSinVerbos);
            Assert.Empty(ronda.Verbos);
            Assert.IsType<RondaSinVerbosEvent>(Assert.Single(ronda.Events));

            Editar(ronda, [], nombre: "Otra");
            Assert.Equal("Otra", ronda.Nombre);
        }

        [Theory]
        [InlineData(5)] // Todavía no había empezado.
        [InlineData(0)] // Sigue empezada.
        public void Los_desactivados_solo_se_retiran_al_pasar_de_empezada_a_no_empezada(int diasHastaInicio)
        {
            Ronda ronda = Crear(Hoy.AddDays(diasHastaInicio));
            DateOnly nuevo = diasHastaInicio == 0 ? Hoy : Hoy.AddDays(3);

            Assert.Empty(Editar(ronda, [1, 2], inicio: nuevo, desactivados: [2]).VerbosRetirados);
            Assert.Equal([1, 2], Ids(ronda));
        }

        [Fact]
        public void Antes_de_borrarse_lo_registra()
        {
            Ronda ronda = Crear();

            ronda.PrepararBorrado();

            Assert.IsType<RondaBorradaEvent>(Assert.Single(ronda.Events));
        }
    }
}
