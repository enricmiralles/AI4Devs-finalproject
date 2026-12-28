using System.Collections.Generic;

namespace IrregularVerbs.DTO.Cursos
{
    /// <summary>Los cursos de la persona con sesión («Mis cursos»).</summary>
    public class MisCursosDTO
    {
        public List<CursoResumenDTO> Cursos { get; set; } = new();

        /// <summary>Curso al que se salta sin pasar por la lista, o null si la persona ve la lista.</summary>
        public int? EntrarEnCursoId { get; set; }
    }

    /// <summary>Un curso de la lista.</summary>
    public class CursoResumenDTO
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public bool Finalizado { get; set; }

        /// <summary>La persona lo ve como profesora; si no, como alumna.</summary>
        public bool EsProfesor { get; set; }

        /// <summary>Alumnos que están en el curso. Solo en los cursos de los que la persona es profesora.</summary>
        public int? NumeroAlumnos { get; set; }

        /// <summary>Solo en los cursos de los que la persona es profesora.</summary>
        public int? NumeroRondas { get; set; }
    }

    /// <summary>Datos de un curso propio.</summary>
    public class CursoDetalleDTO
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public bool Finalizado { get; set; }

        /// <summary>La persona lo ve como profesora; si no, como alumna.</summary>
        public bool EsProfesor { get; set; }
    }
}
