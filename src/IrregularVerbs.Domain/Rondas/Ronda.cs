using IrregularVerbs.Domain.Common.Entities;
using IrregularVerbs.Domain.Common.Events;
using IrregularVerbs.Domain.Rondas.Events;
using IrregularVerbs.Shared;
using IrregularVerbs.Shared.Exceptions;

namespace IrregularVerbs.Domain.Rondas
{
    /// <summary>Unidad de estudio de un curso: entre qué días está activa y qué verbos entran.</summary>
    public class Ronda : IAggregateRoot<int>, IHasDomainEvents
    {
        public const int NombreLongitudMaxima = 100;

        private readonly List<RondaVerbo> verbos = new();
        private readonly List<DomainEvent> eventos = new();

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
            (string recortado, DateOnly inicio, DateOnly fin) = Validar(nombre, fechaInicio, fechaFin, maximoVerbosPrueba);
            List<int> ids = (idsVerbos ?? []).Distinct().ToList();

            if (ids.Count == 0)
            {
                throw Error("RondaSinVerbos");
            }

            this.CursoId = cursoId;
            this.AsignarDatos(recortado, inicio, fin, maximoVerbosPrueba);
            this.VersionVerbos = 1;
            this.verbos.AddRange(ids.Select(id => new RondaVerbo(id)));
        }

        /// <summary>
        /// Cambia los datos y la lista de verbos de una vez. Si la ronda ya había empezado y deja de estarlo, retira además
        /// los verbos desactivados (<paramref name="verbosDesactivados"/>). La lista pedida no puede quedar vacía, salvo que
        /// la ronda ya no tuviera verbos. Que los verbos añadidos existan y estén activos lo comprueba quien la edita.
        /// </summary>
        public CambiosRonda Editar(
            string? nombre,
            DateOnly? fechaInicio,
            DateOnly? fechaFin,
            int? maximoVerbosPrueba,
            IEnumerable<int>? idsVerbos,
            DateOnly hoy,
            IReadOnlySet<int> verbosDesactivados)
        {
            (string recortado, DateOnly inicio, DateOnly fin) = Validar(nombre, fechaInicio, fechaFin, maximoVerbosPrueba);
            HashSet<int> guardados = this.verbos.Select(v => v.VerboId).ToHashSet();
            List<int> pedidos = (idsVerbos ?? []).Distinct().ToList();

            if (pedidos.Count == 0 && guardados.Count > 0)
            {
                throw Error("RondaSinVerbos");
            }

            // El cambio de quien edita se mide antes de la retirada automática, que no cuenta como suyo (ADR-N-0028).
            bool listaCambiada = !guardados.SetEquals(pedidos);
            bool vuelveANoEmpezada = hoy >= this.FechaInicio && hoy < inicio;
            List<int> retirados = vuelveANoEmpezada ? pedidos.Where(verbosDesactivados.Contains).ToList() : [];
            HashSet<int> finales = pedidos.Except(retirados).ToHashSet();
            bool quedaSinVerbos = retirados.Count > 0 && finales.Count == 0;

            this.AsignarDatos(recortado, inicio, fin, maximoVerbosPrueba);

            if (!guardados.SetEquals(finales))
            {
                this.verbos.RemoveAll(v => !finales.Contains(v.VerboId));
                this.verbos.AddRange(finales.Where(id => !guardados.Contains(id)).Select(id => new RondaVerbo(id)));
                this.VersionVerbos++;
            }

            if (listaCambiada)
            {
                this.AddDomainEvent(new VerbosRondaCambiadosEvent(this.Id));
            }

            if (quedaSinVerbos)
            {
                this.AddDomainEvent(new RondaSinVerbosEvent(this.Id));
            }

            return new CambiosRonda(listaCambiada, retirados, quedaSinVerbos);
        }

        /// <summary>Se llama antes de borrar la ronda, para que se borre lo que depende de ella.</summary>
        public void PrepararBorrado() => this.AddDomainEvent(new RondaBorradaEvent(this.Id));

        public IReadOnlyList<DomainEvent> Events => this.eventos;

        public void AddDomainEvent(DomainEvent domainEvent) => this.eventos.Add(domainEvent);

        public void ClearEvents() => this.eventos.Clear();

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

        private static (string Nombre, DateOnly Inicio, DateOnly Fin) Validar(
            string? nombre, DateOnly? fechaInicio, DateOnly? fechaFin, int? maximoVerbosPrueba)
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

            return (recortado, inicio, fin);
        }

        private void AsignarDatos(string nombre, DateOnly inicio, DateOnly fin, int? maximoVerbosPrueba)
        {
            this.Nombre = nombre;
            this.NombreNormalizado = TextoBusqueda.Normalizar(nombre);
            this.FechaInicio = inicio;
            this.FechaFin = fin;
            this.MaximoVerbosPrueba = maximoVerbosPrueba;
        }

        private static ValidationException Error(string codigo) => new(codigo, string.Empty, null);
    }
}
