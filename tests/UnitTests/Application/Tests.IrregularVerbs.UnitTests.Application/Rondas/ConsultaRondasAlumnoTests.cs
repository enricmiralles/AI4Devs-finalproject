using IrregularVerbs.Application.Cursos.IRepositories;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Rondas.IRepositories;
using IrregularVerbs.Application.Rondas.Queries;
using IrregularVerbs.Application.Verbos.IRepositories;
using IrregularVerbs.Domain.Cursos;
using IrregularVerbs.Domain.Rondas;
using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.DTO.Rondas;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;

namespace Tests.IrregularVerbs.UnitTests.Application.Rondas
{
    /// <summary>E04-HU08: qué rondas puede ver un alumno.</summary>
    public class ConsultaRondasAlumnoTests
    {
        private const int Yo = 7;
        private const int Profesor = 1;
        private static readonly DateOnly Hoy = new(2026, 12, 30);

        private readonly IRepositoryCurso cursos = Substitute.For<IRepositoryCurso>();
        private readonly IRepositoryRonda rondas = Substitute.For<IRepositoryRonda>();
        private readonly IRepositoryVerbo verbos = Substitute.For<IRepositoryVerbo>();
        private readonly ICurrentUser usuario = Substitute.For<ICurrentUser>();
        private readonly IFechaPlataforma fecha = Substitute.For<IFechaPlataforma>();

        public ConsultaRondasAlumnoTests()
        {
            usuario.GetUserId(Arg.Any<CancellationToken>()).Returns(Yo);
            fecha.Hoy().Returns(Hoy);
            verbos.ListarPorIdsAsync(Arg.Any<IReadOnlyCollection<int>>(), Arg.Any<CancellationToken>()).Returns(new List<Verbo>());
        }

        private Curso Curso(bool alumno = true, bool finalizado = false, bool baja = false)
        {
            var curso = new Curso("Curso", Profesor, DateTime.UtcNow);

            if (alumno)
            {
                curso.AnadirAlumno(Yo, DateTime.UtcNow);
            }

            if (finalizado)
            {
                Fijar(curso, nameof(curso.Finalizado), true);
            }

            if (baja)
            {
                Fijar(curso.Alumnos.Single(), nameof(CursoAlumno.FechaBaja), DateTime.UtcNow);
            }

            cursos.ObtenerAsync(1, Arg.Any<CancellationToken>()).Returns(curso);

            return curso;
        }

        private static void Fijar(object objeto, string propiedad, object valor)
            => objeto.GetType().GetProperty(propiedad)!.SetValue(objeto, valor);

        private Ronda Guardar(int id, int dias, int duracion = 1, int? maximo = null)
        {
            var ronda = new Ronda(1, $"Ronda {id}", Hoy.AddDays(dias), Hoy.AddDays(dias + duracion), maximo, [1, 2]);
            Fijar(ronda, nameof(Ronda.Id), id);
            rondas.ObtenerAsync(id, Arg.Any<CancellationToken>()).Returns(ronda);

            return ronda;
        }

        private static Ronda SinVerbos(Ronda ronda)
        {
            var lista = (List<RondaVerbo>)ronda.Verbos;
            lista.Clear();

            return ronda;
        }

        private Task<List<RondaResumenDTO>> ListarAsync()
            => new ListarRondasCursoQueryHandler(cursos, rondas, usuario, fecha)
                .Handle(new ListarRondasCursoQuery(1), CancellationToken.None);

        private Task<RondaTarjetasDTO> TarjetasAsync(int id)
            => new ObtenerTarjetasRondaQueryHandler(cursos, rondas, verbos, usuario, fecha)
                .Handle(new ObtenerTarjetasRondaQuery(id), CancellationToken.None);

        private async Task NoLaVeAsync(int id)
            => Assert.Equal("RondaNoEncontrada", (await Assert.ThrowsAsync<ValidationException>(() => TarjetasAsync(id))).Codigo);

        [Fact]
        public async Task Ve_las_empezadas_con_verbos_de_la_mas_reciente_a_la_mas_antigua()
        {
            Curso();
            List<Ronda> todas = [Guardar(1, -20), Guardar(2, -1), Guardar(3, 7), SinVerbos(Guardar(4, -2))];
            rondas.ListarPorCursoAsync(Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(todas);

            var lista = await ListarAsync();

            Assert.Equal([2, 1], lista.Select(r => r.Id));
            Assert.Equal([SituacionRonda.Activa, SituacionRonda.Pasada], lista.Select(r => r.Situacion));
            Assert.All(lista, r => Assert.Null(r.NumeroPracticas ?? r.NumeroPruebas ?? r.NotaMaxima));
        }

        [Theory]
        [InlineData(false, false, false)]
        [InlineData(true, true, false)]
        [InlineData(true, false, true)]
        public async Task Sin_estar_en_activo_en_el_curso_no_ve_nada(bool alumno, bool finalizado, bool baja)
        {
            Curso(alumno, finalizado, baja);
            Guardar(1, -1);

            var lista = await Assert.ThrowsAsync<ValidationException>(ListarAsync);

            Assert.Equal("CursoNoEncontrado", lista.Codigo);
            await NoLaVeAsync(1);
        }

        [Fact]
        public async Task Abre_una_ronda_empezada_con_todos_sus_verbos_aunque_haya_maximo()
        {
            Curso();
            Guardar(1, -20, maximo: 1);

            var ronda = await TarjetasAsync(1);

            Assert.Equal(SituacionRonda.Pasada, ronda.Situacion);
            Assert.Equal(2, ronda.NumeroVerbos);
            await verbos.Received().ListarPorIdsAsync(
                Arg.Is<IReadOnlyCollection<int>>(ids => ids.Count == 2), Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task No_abre_una_ronda_no_empezada_sin_verbos_o_inexistente()
        {
            Curso();
            Guardar(1, 1);
            SinVerbos(Guardar(2, -1));

            await NoLaVeAsync(1);
            await NoLaVeAsync(2);
            await NoLaVeAsync(99);
        }

        [Fact]
        public async Task Su_profesor_abre_tambien_las_no_empezadas()
        {
            Curso(alumno: false);
            Guardar(1, 7);
            usuario.GetUserId(Arg.Any<CancellationToken>()).Returns(Profesor);
            usuario.CumplePoliticaAsync(nameof(Rol.Profesor)).Returns(true);

            Assert.Equal(SituacionRonda.NoEmpezada, (await TarjetasAsync(1)).Situacion);
        }
    }
}
