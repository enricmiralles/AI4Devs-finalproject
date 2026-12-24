namespace IrregularVerbs.Domain.Cursos
{
    /// <summary>Alumno de un curso. Entidad del agregado <see cref="Curso"/>.</summary>
    public class CursoAlumno
    {
        // Constructor para EF Core.
        protected CursoAlumno()
        {
        }

        internal CursoAlumno(int alumnoId, DateTime fechaAlta)
        {
            this.AlumnoId = alumnoId;
            this.FechaAlta = fechaAlta;
        }

        public int Id { get; private set; }

        public int CursoId { get; private set; }

        public int AlumnoId { get; private set; }

        public DateTime FechaAlta { get; private set; }

        /// <summary>Con fecha de baja, la persona ya no está en el curso.</summary>
        public DateTime? FechaBaja { get; private set; }
    }
}
