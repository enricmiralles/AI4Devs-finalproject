using IrregularVerbs.Domain.Cursos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Tests.IrregularVerbs.IntegrationTests.Verbos;
using DbContext = IrregularVerbs.Infrastructure.Persistence.DBContext.DbContext;

namespace Tests.IrregularVerbs.IntegrationTests.Cursos
{
    [Collection(IntegrationCollection.Name)]
    [Trait("Category", "Integration")]
    public class PersistenciaCursosTests(IrregularVerbsWebFactory factory)
    {
        [Fact]
        public async Task Guarda_y_lee_un_curso_con_su_alumno()
        {
            int profesor = await factory.CrearPersonaAsync();
            int alumno = await factory.CrearPersonaAsync();
            int id = await factory.GuardarCursoAsync(profesor, "Inglés 1", alumno);

            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DbContext>();
            Curso curso = await db.Cursos.AsNoTracking().Include(c => c.Alumnos).SingleAsync(c => c.Id == id);

            Assert.Equal(("Inglés 1", "ingles 1", profesor, false), (curso.Nombre, curso.NombreNormalizado, curso.ProfesorId, curso.Finalizado));
            Assert.Equal(CursosDePrueba.Fecha, curso.FechaCreacion);
            CursoAlumno fila = Assert.Single(curso.Alumnos);
            Assert.Equal((alumno, CursosDePrueba.Fecha, (DateTime?)null), (fila.AlumnoId, fila.FechaAlta, fila.FechaBaja));
        }

        [Theory]
        [InlineData("Inglés básico")]
        [InlineData("INGLES BASICO")]
        public async Task La_base_de_datos_rechaza_el_nombre_repetido_del_mismo_profesor(string repetido)
        {
            int profesor = await factory.CrearPersonaAsync();
            await factory.GuardarCursoAsync(profesor, "Inglés básico");

            var error = await Assert.ThrowsAsync<DbUpdateException>(() => factory.GuardarCursoAsync(profesor, repetido));

            Assert.Equal(PostgresErrorCodes.UniqueViolation, ((PostgresException)error.InnerException!).SqlState);
        }

        [Fact]
        public async Task Admite_el_mismo_nombre_para_otro_profesor()
        {
            await factory.GuardarCursoAsync(await factory.CrearPersonaAsync(), "Inglés 2");

            Assert.True(await factory.GuardarCursoAsync(await factory.CrearPersonaAsync(), "Inglés 2") > 0);
        }

        [Fact]
        public async Task La_base_de_datos_rechaza_borrar_un_curso_con_alumnos()
        {
            int id = await factory.GuardarCursoAsync(await factory.CrearPersonaAsync(), null, await factory.CrearPersonaAsync());

            var error = await Assert.ThrowsAsync<PostgresException>(
                () => factory.SqlAsync($"DELETE FROM \"Cursos\" WHERE \"Id\" = {id}"));

            Assert.Equal(PostgresErrorCodes.RestrictViolation, error.SqlState);
        }

        [Fact]
        public async Task La_base_de_datos_rechaza_un_alumno_repetido_en_un_curso()
        {
            int alumno = await factory.CrearPersonaAsync();
            int id = await factory.GuardarCursoAsync(await factory.CrearPersonaAsync(), null, alumno);

            var error = await Assert.ThrowsAsync<PostgresException>(() => factory.SqlAsync(
                $"INSERT INTO \"CursoAlumnos\" (\"CursoId\", \"AlumnoId\", \"FechaAlta\") VALUES ({id}, {alumno}, now())"));

            Assert.Equal(PostgresErrorCodes.UniqueViolation, error.SqlState);
        }
    }
}
