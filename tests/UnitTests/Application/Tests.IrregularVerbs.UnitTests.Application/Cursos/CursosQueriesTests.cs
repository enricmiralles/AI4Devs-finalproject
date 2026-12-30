using IrregularVerbs.Application.Cursos.IRepositories;
using IrregularVerbs.Application.Cursos.Queries;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Rondas.IRepositories;
using IrregularVerbs.Domain.Cursos;
using IrregularVerbs.DTO.Cursos;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;

namespace Tests.IrregularVerbs.UnitTests.Application.Cursos
{
    public class CursosQueriesTests
    {
        private const int Yo = 7;
        private const int Otro = 8;

        private readonly IRepositoryCurso repositorio = Substitute.For<IRepositoryCurso>();
        private readonly IRepositoryRonda rondas = Substitute.For<IRepositoryRonda>();
        private readonly ICurrentUser usuario = Substitute.For<ICurrentUser>();

        public CursosQueriesTests()
        {
            usuario.GetUserId(Arg.Any<CancellationToken>()).Returns(Yo);
            repositorio.ListarPorProfesorAsync(Yo, Arg.Any<CancellationToken>()).Returns(new List<Curso>());
            rondas.ContarPorCursoAsync(Arg.Any<IReadOnlyCollection<int>>(), Arg.Any<CancellationToken>())
                .Returns(new Dictionary<int, int> { [1] = 3 });
        }

        private void ConPerfiles(params Rol[] perfiles)
        {
            foreach (Rol rol in perfiles)
            {
                usuario.CumplePoliticaAsync(rol.ToString()).Returns(true);
            }
        }

        private static Curso Crear(int id, int profesorId, params int[] alumnos)
        {
            var curso = new Curso($"Curso {id}", profesorId, DateTime.UtcNow);
            typeof(Curso).GetProperty(nameof(Curso.Id))!.SetValue(curso, id);

            foreach (int alumno in alumnos)
            {
                curso.AnadirAlumno(alumno, DateTime.UtcNow);
            }

            return curso;
        }

        private void DaClaseEn(params Curso[] cursos)
            => repositorio.ListarPorProfesorAsync(Yo, Arg.Any<CancellationToken>()).Returns(cursos.ToList());

        private void EsAlumnoDe(Curso curso)
            => repositorio.ObtenerActivoDeAlumnoAsync(Yo, Arg.Any<CancellationToken>()).Returns(curso);

        private Task<MisCursosDTO> ListarAsync()
            => new ListarMisCursosQueryHandler(repositorio, rondas, usuario).Handle(new ListarMisCursosQuery(), CancellationToken.None);

        private Task<CursoDetalleDTO> ObtenerAsync(Curso? curso)
        {
            repositorio.ObtenerAsync(1, Arg.Any<CancellationToken>()).Returns(curso);

            return new ObtenerCursoQueryHandler(repositorio, usuario).Handle(new ObtenerCursoQuery(1), CancellationToken.None);
        }

        [Fact]
        public async Task El_profesor_ve_sus_cursos_con_el_numero_de_alumnos_y_no_salta()
        {
            ConPerfiles(Rol.Profesor);
            DaClaseEn(Crear(1, Yo, Otro, 9));

            MisCursosDTO resultado = await ListarAsync();

            CursoResumenDTO curso = Assert.Single(resultado.Cursos);
            Assert.True(curso.EsProfesor);
            Assert.Equal(2, curso.NumeroAlumnos);
            Assert.Equal(3, curso.NumeroRondas);
            Assert.Null(resultado.EntrarEnCursoId);
        }

        [Fact]
        public async Task El_alumno_con_un_curso_salta_a_el_y_no_ve_el_numero_de_alumnos()
        {
            EsAlumnoDe(Crear(1, Otro, Yo));

            MisCursosDTO resultado = await ListarAsync();

            Assert.Equal(1, resultado.EntrarEnCursoId);
            Assert.False(Assert.Single(resultado.Cursos).EsProfesor);
            Assert.Null(resultado.Cursos[0].NumeroAlumnos);
        }

        [Fact]
        public async Task El_administrador_no_salta()
        {
            ConPerfiles(Rol.Administrador);
            EsAlumnoDe(Crear(1, Otro, Yo));

            MisCursosDTO resultado = await ListarAsync();

            Assert.Single(resultado.Cursos);
            Assert.Null(resultado.EntrarEnCursoId);
        }

        [Fact]
        public async Task El_curso_del_que_es_profesor_y_alumno_sale_una_vez_como_profesor()
        {
            ConPerfiles(Rol.Profesor);
            Curso curso = Crear(1, Yo, Yo);
            DaClaseEn(curso);
            EsAlumnoDe(curso);

            Assert.True(Assert.Single((await ListarAsync()).Cursos).EsProfesor);
        }

        [Fact]
        public async Task Sin_cursos_la_lista_esta_vacia_y_no_salta()
        {
            MisCursosDTO resultado = await ListarAsync();

            Assert.Empty(resultado.Cursos);
            Assert.Null(resultado.EntrarEnCursoId);
        }

        [Fact]
        public async Task Sin_el_perfil_de_profesor_no_cuentan_los_cursos_que_daba()
        {
            DaClaseEn(Crear(1, Yo));

            Assert.Empty((await ListarAsync()).Cursos);
        }

        [Fact]
        public async Task El_curso_propio_se_obtiene_como_profesor_o_como_alumno()
        {
            ConPerfiles(Rol.Profesor);

            Assert.True((await ObtenerAsync(Crear(1, Yo))).EsProfesor);
            Assert.False((await ObtenerAsync(Crear(1, Otro, Yo))).EsProfesor);
        }

        [Fact]
        public async Task Un_curso_ajeno_o_inexistente_no_se_encuentra()
        {
            ConPerfiles(Rol.Profesor, Rol.Administrador);

            foreach (Curso? curso in new[] { Crear(1, Otro, 9), null })
            {
                var error = await Assert.ThrowsAsync<ValidationException>(() => ObtenerAsync(curso));
                Assert.Equal("CursoNoEncontrado", error.Codigo);
            }
        }
    }
}
