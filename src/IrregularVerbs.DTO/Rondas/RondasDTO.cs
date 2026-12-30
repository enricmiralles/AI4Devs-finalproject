using System;
using System.Collections.Generic;
using IrregularVerbs.DTO.Verbos;
using IrregularVerbs.Shared;

namespace IrregularVerbs.DTO.Rondas
{
    /// <summary>Una ronda de la lista de un curso.</summary>
    public class RondaResumenDTO
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public DateOnly FechaInicio { get; set; }

        public DateOnly FechaFin { get; set; }

        public SituacionRonda Situacion { get; set; }

        public int NumeroVerbos { get; set; }

        /// <summary>Sin valor, la prueba incluye todos los verbos.</summary>
        public int? MaximoVerbosPrueba { get; set; }

        /// <summary>Prácticas de la persona en la ronda. Sin valor mientras no se registren resultados.</summary>
        public int? NumeroPracticas { get; set; }

        /// <summary>Pruebas de la persona en la ronda. Sin valor mientras no se registren resultados.</summary>
        public int? NumeroPruebas { get; set; }

        /// <summary>Mejor nota de la persona en la ronda, de 0 a 100. Sin valor mientras no se registren resultados.</summary>
        public int? NotaMaxima { get; set; }
    }

    /// <summary>Una ronda con sus verbos para estudiarlos, en orden alfabético del infinitivo.</summary>
    public class RondaTarjetasDTO : RondaResumenDTO
    {
        public int CursoId { get; set; }

        public string CursoNombre { get; set; } = string.Empty;

        public List<VerboDTO> Verbos { get; set; } = new();
    }

    /// <summary>Una ronda con sus verbos, en orden alfabético del infinitivo.</summary>
    public class RondaDetalleDTO : RondaResumenDTO
    {
        public int CursoId { get; set; }

        public string CursoNombre { get; set; } = string.Empty;

        public List<VerboRondaDTO> Verbos { get; set; } = new();

        /// <summary>Si el curso está finalizado, la ronda no se puede cambiar ni borrar.</summary>
        public bool CursoFinalizado { get; set; }

        /// <summary>Prácticas de todos los alumnos en la ronda.</summary>
        public int TotalPracticas { get; set; }

        /// <summary>Pruebas de todos los alumnos en la ronda.</summary>
        public int TotalPruebas { get; set; }
    }

    /// <summary>Un verbo dentro de una ronda.</summary>
    public class VerboRondaDTO
    {
        public VerboDTO Verbo { get; set; } = new();

        /// <summary>No está en ninguna ronda anterior del curso.</summary>
        public bool EsNuevo { get; set; }

        /// <summary>Sigue activo en el catálogo.</summary>
        public bool Activo { get; set; }
    }
}
