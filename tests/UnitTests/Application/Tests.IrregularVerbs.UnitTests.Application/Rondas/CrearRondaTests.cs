using IrregularVerbs.Application.Cursos.IRepositories;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Rondas.Commands;
using IrregularVerbs.Application.Rondas.IRepositories;
using IrregularVerbs.Application.Verbos.IRepositories;
using IrregularVerbs.Domain.Cursos;
using IrregularVerbs.Domain.Rondas;
using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.DTO.Rondas;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;

namespace Tests.IrregularVerbs.UnitTests.Application.Rondas
{
    public class CrearRondaTests
    {
        private const int Yo = 7;

        private readonly IRepositoryCurso cursos = Substitute.For<IRepositoryCurso>();
        private readonly IRepositoryVerbo verbos = Substitute.For<IRepositoryVerbo>();
        private readonly IRepositoryRonda rondas = Substitute.For<IRepositoryRonda>();
        private readonly ICurrentUser usuario = Substitute.For<ICurrentUser>();

        public CrearRondaTests()
        {
            usuario.GetUserId(Arg.Any<CancellationToken>()).Returns(Yo);
            Curso(Yo);
            Verbos(Verbo(1), Verbo(2));
            rondas.GuardarNuevaAsync(Arg.Any<Ronda>(), Arg.Any<CancellationToken>()).Returns(33);
        }

        private Curso Curso(int profesorId)
        {
            var curso = new Curso("Curso", profesorId, DateTime.UtcNow);
            cursos.ObtenerAsync(1, Arg.Any<CancellationToken>()).Returns(curso);

            return curso;
        }

        private static Verbo Verbo(int id, bool activo = true)
        {
            var verbo = new Verbo(
                new FormaVerbo(CampoVerbo.Infinitivo, "go"),
                new FormaVerbo(CampoVerbo.PasadoSimple, "went"),
                new FormaVerbo(CampoVerbo.Participio, "gone"),
                ["ir"],
                DateTime.UtcNow);
            typeof(Verbo).GetProperty(nameof(global::IrregularVerbs.Domain.Verbos.Verbo.Id))!.SetValue(verbo, id);
            typeof(Verbo).GetProperty(nameof(global::IrregularVerbs.Domain.Verbos.Verbo.Activo))!.SetValue(verbo, activo);

            return verbo;
        }

        private void Verbos(params Verbo[] lista)
            => verbos.ListarPorIdsAsync(Arg.Any<IReadOnlyCollection<int>>(), Arg.Any<CancellationToken>()).Returns(lista.ToList());

        private static CrearRondaRequest Datos() => new()
        {
            Nombre = "Semana 1",
            FechaInicio = new DateOnly(2026, 12, 28),
            FechaFin = new DateOnly(2027, 1, 3),
            IdsVerbos = [1, 2],
        };

        private Task<int> CrearAsync(CrearRondaRequest? datos)
            => new CrearRondaCommandHandler(cursos, verbos, rondas, usuario)
                .Handle(new CrearRondaCommand(1, datos), CancellationToken.None);

        private async Task<string> CodigoAsync(CrearRondaRequest? datos)
        {
            var error = await Assert.ThrowsAsync<ValidationException>(() => CrearAsync(datos));
            await rondas.DidNotReceive().GuardarNuevaAsync(Arg.Any<Ronda>(), Arg.Any<CancellationToken>());

            return error.Codigo;
        }

        [Fact]
        public async Task Crea_la_ronda_en_el_curso_propio_y_devuelve_su_id() => Assert.Equal(33, await CrearAsync(Datos()));

        [Fact]
        public async Task Un_curso_de_otro_profesor_no_se_encuentra()
        {
            Curso(Yo + 1);

            Assert.Equal("CursoNoEncontrado", await CodigoAsync(Datos()));
        }

        [Fact]
        public async Task En_un_curso_finalizado_no_se_crean_rondas()
        {
            Curso curso = Curso(Yo);
            typeof(Curso).GetProperty(nameof(global::IrregularVerbs.Domain.Cursos.Curso.Finalizado))!.SetValue(curso, true);

            Assert.Equal("CursoFinalizado", await CodigoAsync(Datos()));
        }

        [Fact]
        public async Task Un_verbo_inactivo_o_inexistente_rechaza_la_ronda()
        {
            Verbos(Verbo(1), Verbo(2, activo: false));
            Assert.Equal("RondaVerboNoDisponible", await CodigoAsync(Datos()));

            Verbos(Verbo(1));
            Assert.Equal("RondaVerboNoDisponible", await CodigoAsync(Datos()));
        }

        [Fact]
        public async Task El_nombre_no_se_repite_en_el_curso()
        {
            rondas.ExisteNombreAsync(Arg.Any<int>(), "semana 1", Arg.Any<CancellationToken>()).Returns(true);

            Assert.Equal("RondaNombreRepetido", await CodigoAsync(Datos()));
        }

        [Fact]
        public async Task Sin_datos_legibles_no_se_crea() => Assert.Equal("RondaDatosNoValidos", await CodigoAsync(null));
    }
}
