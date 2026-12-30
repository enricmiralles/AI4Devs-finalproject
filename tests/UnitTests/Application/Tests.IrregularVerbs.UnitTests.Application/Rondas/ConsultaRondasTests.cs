using IrregularVerbs.Application.Cursos.IRepositories;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Rondas;
using IrregularVerbs.Application.Rondas.IRepositories;
using IrregularVerbs.Application.Rondas.Queries;
using IrregularVerbs.Application.Verbos.IRepositories;
using IrregularVerbs.Domain.Cursos;
using IrregularVerbs.Domain.Rondas;
using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;

namespace Tests.IrregularVerbs.UnitTests.Application.Rondas
{
    public class ConsultaRondasTests
    {
        private const int Yo = 7;

        private readonly IRepositoryCurso cursos = Substitute.For<IRepositoryCurso>();
        private readonly IRepositoryRonda rondas = Substitute.For<IRepositoryRonda>();
        private readonly IRepositoryVerbo verbos = Substitute.For<IRepositoryVerbo>();
        private readonly ICurrentUser usuario = Substitute.For<ICurrentUser>();
        private readonly IFechaPlataforma fecha = Substitute.For<IFechaPlataforma>();

        public ConsultaRondasTests()
        {
            usuario.GetUserId(Arg.Any<CancellationToken>()).Returns(Yo);
            fecha.Hoy().Returns(new DateOnly(2026, 12, 28));
            usuario.CumplePoliticaAsync(nameof(Rol.Profesor)).Returns(true);
        }

        private void CursoDe(int profesorId)
            => cursos.ObtenerAsync(1, Arg.Any<CancellationToken>()).Returns(new Curso("Curso", profesorId, DateTime.UtcNow));

        private static Ronda Crear(int id, DateOnly inicio)
        {
            var ronda = new Ronda(1, $"Ronda {id}", inicio, inicio, null, [1]);
            typeof(Ronda).GetProperty(nameof(Ronda.Id))!.SetValue(ronda, id);

            return ronda;
        }

        [Fact]
        public async Task La_lista_va_de_la_mas_reciente_a_la_mas_antigua_y_a_igualdad_la_creada_despues_primero()
        {
            CursoDe(Yo);
            var dia = new DateOnly(2026, 12, 21);
            rondas.ListarPorCursoAsync(Arg.Any<int>(), Arg.Any<CancellationToken>())
                .Returns(new List<Ronda> { Crear(1, dia), Crear(2, dia.AddDays(7)), Crear(3, dia) });

            var lista = await new ListarRondasCursoQueryHandler(cursos, rondas, usuario, fecha)
                .Handle(new ListarRondasCursoQuery(1), CancellationToken.None);

            Assert.Equal([2, 3, 1], lista.Select(r => r.Id));
        }

        [Theory]
        [InlineData(0, 0, 0)]
        [InlineData(2, 14, 7)]
        public async Task El_detalle_suma_la_actividad_de_todos_los_proveedores(int proveedores, int practicas, int pruebas)
        {
            CursoDe(Yo);
            rondas.ObtenerAsync(5, Arg.Any<CancellationToken>()).Returns(Crear(5, new DateOnly(2026, 12, 28)));
            rondas.ListarPorCursoAsync(Arg.Any<int>(), Arg.Any<CancellationToken>()).Returns(new List<Ronda>());
            verbos.ListarPorIdsAsync(Arg.Any<IReadOnlyCollection<int>>(), Arg.Any<CancellationToken>()).Returns(new List<Verbo>());
            var proveedor = Substitute.For<IProveedorActividadRonda>();
            proveedor.ContarAsync(5, Arg.Any<CancellationToken>()).Returns(new ActividadRonda(7, 0, 0), new ActividadRonda(7, 7, 2));

            var detalle = await new ObtenerRondaQueryHandler(
                    cursos, rondas, verbos, Enumerable.Repeat(proveedor, proveedores), usuario, fecha)
                .Handle(new ObtenerRondaQuery(5), CancellationToken.None);

            Assert.Equal((practicas, pruebas), (detalle.TotalPracticas, detalle.TotalPruebas));
        }

        [Fact]
        public async Task No_se_ven_las_rondas_de_otro_profesor()
        {
            CursoDe(Yo + 1);
            rondas.ObtenerAsync(5, Arg.Any<CancellationToken>()).Returns(Crear(5, new DateOnly(2026, 12, 28)));

            var lista = await Assert.ThrowsAsync<ValidationException>(() => new ListarRondasCursoQueryHandler(cursos, rondas, usuario, fecha)
                .Handle(new ListarRondasCursoQuery(1), CancellationToken.None));
            var detalle = await Assert.ThrowsAsync<ValidationException>(() => new ObtenerRondaQueryHandler(cursos, rondas, verbos, [], usuario, fecha)
                .Handle(new ObtenerRondaQuery(5), CancellationToken.None));

            Assert.Equal("CursoNoEncontrado", lista.Codigo);
            Assert.Equal("RondaNoEncontrada", detalle.Codigo);
        }
    }
}
