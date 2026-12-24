using IrregularVerbs.Domain.Cursos;
using Microsoft.Extensions.DependencyInjection;
using Tests.IrregularVerbs.IntegrationTests.Support;
using DbContext = IrregularVerbs.Infrastructure.Persistence.DBContext.DbContext;

namespace Tests.IrregularVerbs.IntegrationTests.Cursos
{
    internal static class CursosDePrueba
    {
        public static readonly DateTime Fecha = new(2026, 12, 24, 10, 0, 0, DateTimeKind.Utc);

        public static Task<int> CrearPersonaAsync(this IrregularVerbsWebFactory factory)
            => factory.CrearCuentaAsync(TestApp.EmailUnico("curso"));

        /// <summary>Guarda un curso de ese profesor con esos alumnos.</summary>
        public static async Task<int> GuardarCursoAsync(
            this IrregularVerbsWebFactory factory, int profesorId, string? nombre = null, params int[] alumnos)
        {
            var curso = new Curso(nombre ?? $"Curso {Guid.NewGuid():N}", profesorId, Fecha);

            foreach (int alumno in alumnos)
            {
                curso.AnadirAlumno(alumno, Fecha);
            }

            using var scope = factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DbContext>();
            db.Cursos.Add(curso);
            await db.SaveChangesAsync();

            return curso.Id;
        }
    }
}
