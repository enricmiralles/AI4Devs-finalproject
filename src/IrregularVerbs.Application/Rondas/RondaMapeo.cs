using IrregularVerbs.Domain.Rondas;
using IrregularVerbs.DTO.Rondas;

namespace IrregularVerbs.Application.Rondas
{
    /// <summary>Mapeo del agregado <see cref="Ronda"/> a sus DTO.</summary>
    public static class RondaMapeo
    {
        public static T Rellenar<T>(this T dto, Ronda ronda, DateOnly hoy, bool cursoFinalizado)
            where T : RondaResumenDTO
        {
            dto.Id = ronda.Id;
            dto.Nombre = ronda.Nombre;
            dto.FechaInicio = ronda.FechaInicio;
            dto.FechaFin = ronda.FechaFin;
            dto.Situacion = ronda.Situacion(hoy, cursoFinalizado);
            dto.NumeroVerbos = ronda.Verbos.Count;
            dto.MaximoVerbosPrueba = ronda.MaximoVerbosPrueba;

            return dto;
        }
    }
}
