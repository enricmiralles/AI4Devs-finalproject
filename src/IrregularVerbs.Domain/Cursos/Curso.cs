using IrregularVerbs.Domain.Common.Entities;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;

namespace IrregularVerbs.Domain.Cursos
{
    /// <summary>Curso de un profesor, con sus alumnos.</summary>
    public class Curso : IAggregateRoot<int>
    {
        public const int NombreLongitudMaxima = 100;

        private readonly List<CursoAlumno> alumnos = new();

        // Constructor para EF Core.
        protected Curso()
        {
        }

        /// <summary>Crea un curso sin finalizar y sin alumnos. La fecha (UTC) la informa quien lo crea.</summary>
        public Curso(string nombre, int profesorId, DateTime fechaCreacion)
        {
            string recortado = nombre?.Trim() ?? string.Empty;

            if (recortado.Length is 0 or > NombreLongitudMaxima)
            {
                throw new ValidationException("CursoNombreNoValido", string.Empty, null);
            }

            this.Nombre = recortado;
            this.NombreNormalizado = TextoBusqueda.Normalizar(recortado);
            this.ProfesorId = profesorId;
            this.FechaCreacion = fechaCreacion;
        }

        public int Id { get; private set; }

        public string Nombre { get; private set; } = string.Empty;

        /// <summary>El nombre sin mayúsculas ni acentos: un profesor no puede tener dos cursos con el mismo.</summary>
        public string NombreNormalizado { get; private set; } = string.Empty;

        public int ProfesorId { get; private set; }

        public bool Finalizado { get; private set; }

        public DateTime FechaCreacion { get; private set; }

        /// <summary>Alumnos que están o han estado en el curso.</summary>
        public IReadOnlyCollection<CursoAlumno> Alumnos => this.alumnos;

        /// <summary>Añade un alumno, que puede ser el propio profesor. La fecha (UTC) la informa quien llama.</summary>
        public void AnadirAlumno(int alumnoId, DateTime fechaAlta)
        {
            if (this.alumnos.Any(a => a.AlumnoId == alumnoId))
            {
                throw new ValidationException("CursoAlumnoRepetido", string.Empty, null);
            }

            this.alumnos.Add(new CursoAlumno(alumnoId, fechaAlta));
        }
    }
}
