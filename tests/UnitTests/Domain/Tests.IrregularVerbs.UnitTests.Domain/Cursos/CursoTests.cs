using IrregularVerbs.Domain.Cursos;
using IrregularVerbs.Shared.Exceptions;

namespace Tests.IrregularVerbs.UnitTests.Domain.Cursos
{
    public class CursoTests
    {
        private static readonly DateTime Fecha = new(2026, 12, 24, 10, 0, 0, DateTimeKind.Utc);

        private static Curso Nuevo(string nombre = "Curso de pruebas", int profesorId = 1) => new(nombre, profesorId, Fecha);

        [Fact]
        public void Nace_sin_finalizar_y_sin_alumnos()
        {
            Curso curso = Nuevo(profesorId: 7);

            Assert.False(curso.Finalizado);
            Assert.Empty(curso.Alumnos);
            Assert.Equal((7, Fecha), (curso.ProfesorId, curso.FechaCreacion));
        }

        [Fact]
        public void Recorta_el_nombre_y_lo_normaliza_sin_mayusculas_ni_acentos()
        {
            Curso curso = Nuevo("  Inglés Básico  ");

            Assert.Equal("Inglés Básico", curso.Nombre);
            Assert.Equal("ingles basico", curso.NombreNormalizado);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Rechaza_un_nombre_vacio(string? nombre)
        {
            var error = Assert.Throws<ValidationException>(() => Nuevo(nombre!));

            Assert.Equal("CursoNombreNoValido", error.Codigo);
        }

        [Fact]
        public void Admite_100_caracteres_y_rechaza_101()
        {
            Assert.Equal(100, Nuevo(new string('a', 100)).Nombre.Length);
            Assert.Equal("CursoNombreNoValido", Assert.Throws<ValidationException>(() => Nuevo(new string('a', 101))).Codigo);
        }

        [Fact]
        public void Anade_un_alumno_con_su_fecha_y_sin_baja()
        {
            Curso curso = Nuevo();

            curso.AnadirAlumno(5, Fecha.AddDays(1));

            CursoAlumno alumno = Assert.Single(curso.Alumnos);
            Assert.Equal((5, Fecha.AddDays(1)), (alumno.AlumnoId, alumno.FechaAlta));
            Assert.Null(alumno.FechaBaja);
        }

        [Fact]
        public void Rechaza_al_alumno_repetido()
        {
            Curso curso = Nuevo();
            curso.AnadirAlumno(5, Fecha);

            var error = Assert.Throws<ValidationException>(() => curso.AnadirAlumno(5, Fecha));

            Assert.Equal("CursoAlumnoRepetido", error.Codigo);
            Assert.Single(curso.Alumnos);
        }

        [Fact]
        public void Admite_como_alumno_a_su_propio_profesor()
        {
            Curso curso = Nuevo(profesorId: 3);

            curso.AnadirAlumno(3, Fecha);

            Assert.Equal(3, Assert.Single(curso.Alumnos).AlumnoId);
        }
    }
}
