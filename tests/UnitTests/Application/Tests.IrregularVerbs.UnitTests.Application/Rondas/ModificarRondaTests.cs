using IrregularVerbs.Application.Cursos.IRepositories;
using IrregularVerbs.Application.Interfaces;
using IrregularVerbs.Application.Rondas;
using IrregularVerbs.Application.Rondas.Commands;
using IrregularVerbs.Application.Rondas.IRepositories;
using IrregularVerbs.Application.Verbos.IRepositories;
using IrregularVerbs.Domain.Cursos;
using IrregularVerbs.Domain.Rondas;
using IrregularVerbs.Domain.Rondas.Events;
using IrregularVerbs.Domain.Verbos;
using IrregularVerbs.DTO.Rondas;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;

namespace Tests.IrregularVerbs.UnitTests.Application.Rondas
{
    /// <summary><see cref="EditarRondaCommand"/> y <see cref="BorrarRondaCommand"/>.</summary>
    public class ModificarRondaTests
    {
        private const int Yo = 7;
        private static readonly DateOnly Hoy = new(2026, 12, 28);

        private readonly IRepositoryCurso cursos = Substitute.For<IRepositoryCurso>();
        private readonly IRepositoryVerbo verbos = Substitute.For<IRepositoryVerbo>();
        private readonly IRepositoryRonda rondas = Substitute.For<IRepositoryRonda>();
        private readonly ICurrentUser usuario = Substitute.For<ICurrentUser>();
        private readonly IFechaPlataforma fecha = Substitute.For<IFechaPlataforma>();
        private readonly IProveedorActividadRonda proveedor = Substitute.For<IProveedorActividadRonda>();
        private readonly Ronda ronda = new(1, "Semana 1", Hoy, Hoy.AddDays(6), null, [1, 2]);

        public ModificarRondaTests()
        {
            usuario.GetUserId(Arg.Any<CancellationToken>()).Returns(Yo);
            fecha.Hoy().Returns(Hoy);
            Curso(Yo);
            Verbos(Verbo(1), Verbo(2), Verbo(3));
            Actividad(0, 0, 0);
            rondas.ObtenerParaModificarAsync(5, Arg.Any<CancellationToken>()).Returns(ronda);
        }

        private void Curso(int profesorId, bool finalizado = false)
        {
            var curso = new Curso("Curso", profesorId, DateTime.UtcNow);
            typeof(Curso).GetProperty(nameof(global::IrregularVerbs.Domain.Cursos.Curso.Finalizado))!.SetValue(curso, finalizado);
            cursos.ObtenerAsync(1, Arg.Any<CancellationToken>()).Returns(curso);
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

        private void Actividad(int practicas, int pruebas, int alumnos)
            => proveedor.ContarAsync(Arg.Any<int>(), Arg.Any<CancellationToken>())
                .Returns(new ActividadRonda(practicas, pruebas, alumnos));

        private static GuardarRondaRequest Datos(params int[] ids) => new()
        {
            Nombre = "Semana 1",
            FechaInicio = Hoy,
            FechaFin = Hoy.AddDays(6),
            IdsVerbos = ids.ToList(),
        };

        private Task<ResultadoRondaDTO> EditarAsync(GuardarRondaRequest? datos)
            => new EditarRondaCommandHandler(cursos, verbos, rondas, [proveedor], usuario, fecha)
                .Handle(new EditarRondaCommand(5, datos), CancellationToken.None);

        private Task<ResultadoRondaDTO> BorrarAsync(bool confirmado)
            => new BorrarRondaCommandHandler(cursos, rondas, [proveedor], usuario)
                .Handle(new BorrarRondaCommand(5, confirmado), CancellationToken.None);

        private async Task<string> CodigoAsync(Func<Task> accion)
        {
            var error = await Assert.ThrowsAsync<ValidationException>(accion);
            await rondas.DidNotReceive().GuardarCambiosAsync(Arg.Any<CancellationToken>());
            await rondas.DidNotReceive().BorrarAsync(Arg.Any<Ronda>(), Arg.Any<CancellationToken>());

            return error.Codigo;
        }

        [Theory]
        [InlineData(Yo + 1, false, "RondaNoEncontrada")]
        [InlineData(Yo + 1, true, "RondaNoEncontrada")]
        [InlineData(Yo, true, "CursoFinalizado")]
        public async Task Solo_se_modifica_una_ronda_propia_de_un_curso_sin_finalizar(int profesor, bool finalizado, string codigo)
        {
            Curso(profesor, finalizado);

            Assert.Equal(codigo, await CodigoAsync(() => EditarAsync(Datos(1, 2))));
            Assert.Equal(codigo, await CodigoAsync(() => BorrarAsync(confirmado: true)));
        }

        [Fact]
        public async Task No_se_anade_un_verbo_inactivo_pero_se_conserva_el_que_ya_estaba()
        {
            Verbos(Verbo(1), Verbo(2, activo: false), Verbo(3, activo: false));

            Assert.Equal("RondaVerboNoDisponible", await CodigoAsync(() => EditarAsync(Datos(1, 2, 3))));
            Assert.True((await EditarAsync(Datos(1, 2))).Realizado);
        }

        [Fact]
        public async Task El_nombre_no_coincide_con_el_de_otra_ronda_del_curso()
        {
            rondas.ExisteOtraConNombreAsync(Arg.Any<int>(), Arg.Any<int>(), "semana 1", Arg.Any<CancellationToken>()).Returns(true);

            Assert.Equal("RondaNombreRepetido", await CodigoAsync(() => EditarAsync(Datos(1, 2))));
        }

        [Fact]
        public async Task Con_pruebas_cambiar_los_verbos_se_avisa_y_no_guarda_hasta_confirmar()
        {
            Actividad(10, 5, 3);

            ResultadoRondaDTO resultado = await EditarAsync(Datos(1, 2, 3));

            Assert.False(resultado.Realizado);
            Assert.Equal((0, 5, 3), (resultado.Aviso!.Practicas, resultado.Aviso.Pruebas, resultado.Aviso.AlumnosConPruebas));
            rondas.Received().DescartarCambios();
            await rondas.DidNotReceive().GuardarCambiosAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Confirmado_guarda_sin_avisar()
        {
            Actividad(10, 5, 3);
            GuardarRondaRequest datos = Datos(1, 2, 3);
            datos.Confirmado = true;

            Assert.True((await EditarAsync(datos)).Realizado);
            await rondas.Received().GuardarCambiosAsync(Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task Sin_pruebas_o_sin_cambiar_los_verbos_no_hay_aviso()
        {
            Actividad(10, 0, 0);
            Assert.True((await EditarAsync(Datos(1, 2, 3))).Realizado);

            Actividad(10, 5, 3);
            Assert.True((await EditarAsync(Datos(3, 2, 1))).Realizado);
        }

        [Fact]
        public async Task Sin_actividad_la_ronda_se_borra_sin_confirmar_en_el_servidor()
        {
            Assert.True((await BorrarAsync(confirmado: false)).Realizado);

            await rondas.Received().BorrarAsync(ronda, Arg.Any<CancellationToken>());
            Assert.IsType<RondaBorradaEvent>(Assert.Single(ronda.Events));
        }

        [Theory]
        [InlineData(1, 0)]
        [InlineData(0, 1)]
        public async Task Con_actividad_no_se_borra_sin_confirmar(int practicas, int pruebas)
        {
            Actividad(practicas, pruebas, pruebas);

            ResultadoRondaDTO resultado = await BorrarAsync(confirmado: false);

            Assert.False(resultado.Realizado);
            Assert.Equal((practicas, pruebas), (resultado.Aviso!.Practicas, resultado.Aviso.Pruebas));
            await rondas.DidNotReceive().BorrarAsync(Arg.Any<Ronda>(), Arg.Any<CancellationToken>());
            Assert.True((await BorrarAsync(confirmado: true)).Realizado);
        }
    }
}
