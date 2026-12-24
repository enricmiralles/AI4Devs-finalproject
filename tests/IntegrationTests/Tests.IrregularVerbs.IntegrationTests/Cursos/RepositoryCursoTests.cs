using IrregularVerbs.Application.Cursos.IRepositories;
using IrregularVerbs.Domain.Cursos;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Verbos;

namespace Tests.IrregularVerbs.IntegrationTests.Cursos
{
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class RepositoryCursoTests(IrregularVerbsWebFactory factory)
    {
        private async Task<T> ConsultarAsync<T>(Func<IRepositoryCurso, Task<T>> consulta)
        {
            using var scope = factory.Services.CreateScope();

            return await consulta(scope.ServiceProvider.GetRequiredService<IRepositoryCurso>());
        }

        private Task<Curso?> ActivoAsync(int alumno)
            => ConsultarAsync(r => r.ObtenerActivoDeAlumnoAsync(alumno, CancellationToken.None));

        [Fact]
        public async Task RN2_cada_profesor_obtiene_solo_sus_cursos_con_sus_alumnos()
        {
            int profesor = await factory.CrearPersonaAsync();
            int alumno = await factory.CrearPersonaAsync();
            int propio = await factory.GuardarCursoAsync(profesor, null, alumno);
            await factory.GuardarCursoAsync(await factory.CrearPersonaAsync(), null, alumno);

            List<Curso> cursos = await ConsultarAsync(r => r.ListarPorProfesorAsync(profesor, CancellationToken.None));

            Curso curso = Assert.Single(cursos);
            Assert.Equal(propio, curso.Id);
            Assert.Equal(alumno, Assert.Single(curso.Alumnos).AlumnoId);
        }

        [Fact]
        public async Task Devuelve_el_curso_activo_del_alumno_y_null_sin_curso()
        {
            int alumno = await factory.CrearPersonaAsync();

            Assert.Null(await ActivoAsync(alumno));

            int id = await factory.GuardarCursoAsync(await factory.CrearPersonaAsync(), null, alumno);

            Assert.Equal(id, (await ActivoAsync(alumno))!.Id);
        }

        [Fact]
        public async Task No_devuelve_un_curso_finalizado()
        {
            int alumno = await factory.CrearPersonaAsync();
            int id = await factory.GuardarCursoAsync(await factory.CrearPersonaAsync(), null, alumno);

            await factory.SqlAsync($"UPDATE \"Cursos\" SET \"Finalizado\" = TRUE WHERE \"Id\" = {id}");

            Assert.Null(await ActivoAsync(alumno));
        }

        [Fact]
        public async Task No_devuelve_el_curso_del_que_el_alumno_es_baja()
        {
            int alumno = await factory.CrearPersonaAsync();
            int id = await factory.GuardarCursoAsync(await factory.CrearPersonaAsync(), null, alumno);

            await factory.SqlAsync($"UPDATE \"CursoAlumnos\" SET \"FechaBaja\" = now() WHERE \"CursoId\" = {id}");

            Assert.Null(await ActivoAsync(alumno));
        }
    }
}
