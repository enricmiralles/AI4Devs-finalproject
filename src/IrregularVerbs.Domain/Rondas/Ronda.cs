using IrregularVerbs.Domain.Common.Entities;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;

namespace IrregularVerbs.Domain.Rondas
{
    /// <summary>Unidad de estudio de un curso: entre qué días está activa y qué verbos entran.</summary>
    public class Ronda : IAggregateRoot<int>
    {
        public const int NombreLongitudMaxima = 100;

        private readonly List<RondaVerbo> verbos = new();

        // Constructor para EF Core.
        protected Ronda()
        {
        }

        /// <summary>
        /// Crea una ronda. Las fechas son días completos, ambos incluidos, y pueden ser pasadas. Los ids de verbo repetidos se
        /// ignoran; que existan y estén activos lo comprueba quien la crea.
        /// </summary>
        public Ronda(
            int cursoId,
            string? nombre,
            DateOnly? fechaInicio,
            DateOnly? fechaFin,
            int? maximoVerbosPrueba,
            IEnumerable<int>? idsVerbos)
        {
            string recortado = nombre?.Trim() ?? string.Empty;

            if (recortado.Length is 0 or > NombreLongitudMaxima)
            {
                throw Error("RondaNombreNoValido");
            }

            if (fechaInicio is not DateOnly inicio || fechaFin is not DateOnly fin || fin < inicio)
            {
                throw Error("RondaFechasNoValidas");
            }

            if (maximoVerbosPrueba < 1)
            {
                throw Error("RondaMaximoNoValido");
            }

            List<int> ids = (idsVerbos ?? []).Distinct().ToList();

            if (ids.Count == 0)
            {
                throw Error("RondaSinVerbos");
            }

            this.CursoId = cursoId;
            this.Nombre = recortado;
            this.NombreNormalizado = TextoBusqueda.Normalizar(recortado);
            this.FechaInicio = inicio;
            this.FechaFin = fin;
            this.MaximoVerbosPrueba = maximoVerbosPrueba;
            this.VersionVerbos = 1;
            this.verbos.AddRange(ids.Select(id => new RondaVerbo(id)));
        }

        public int Id { get; private set; }

        public int CursoId { get; private set; }

        public string Nombre { get; private set; } = string.Empty;

        /// <summary>El nombre sin mayúsculas ni acentos: un curso no puede tener dos rondas con el mismo.</summary>
        public string NombreNormalizado { get; private set; } = string.Empty;

        public DateOnly FechaInicio { get; private set; }

        public DateOnly FechaFin { get; private set; }

        /// <summary>Sin valor, la prueba incluye todos los verbos.</summary>
        public int? MaximoVerbosPrueba { get; private set; }

        /// <summary>Sube cada vez que cambia la lista de verbos.</summary>
        public int VersionVerbos { get; private set; }

        public IReadOnlyCollection<RondaVerbo> Verbos => this.verbos;

        /// <summary>
        /// Situación el día <paramref name="hoy"/>. En un curso finalizado es pasada, o no abierta si no había empezado.
        /// </summary>
        public SituacionRonda Situacion(DateOnly hoy, bool cursoFinalizado)
        {
            if (this.verbos.Count == 0)
            {
                return SituacionRonda.SinVerbos;
            }

            if (hoy < this.FechaInicio)
            {
                return cursoFinalizado ? SituacionRonda.NoAbierta : SituacionRonda.NoEmpezada;
            }

            return cursoFinalizado || hoy > this.FechaFin ? SituacionRonda.Pasada : SituacionRonda.Activa;
        }

        /// <summary>Un alumno solo ve las rondas ya empezadas y con verbos.</summary>
        public bool VisibleParaAlumno(DateOnly hoy, bool cursoFinalizado)
            => this.Situacion(hoy, cursoFinalizado) is SituacionRonda.Activa or SituacionRonda.Pasada;

        /// <summary>
        /// Los verbos de esta ronda que no están en ninguna ronda anterior del curso. Anterior es la que empieza antes: entre
        /// rondas con la misma fecha de inicio, ninguna lo es.
        /// </summary>
        public IReadOnlySet<int> VerbosNuevos(IEnumerable<Ronda> rondasDelCurso)
        {
            HashSet<int> nuevos = this.verbos.Select(v => v.VerboId).ToHashSet();
            nuevos.ExceptWith(rondasDelCurso
                .Where(r => r.CursoId == this.CursoId && r.FechaInicio < this.FechaInicio)
                .SelectMany(r => r.verbos)
                .Select(v => v.VerboId));

            return nuevos;
        }

        private static ValidationException Error(string codigo) => new(codigo, string.Empty, null);
    }
}
