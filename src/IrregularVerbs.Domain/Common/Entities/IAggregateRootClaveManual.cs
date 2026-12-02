

namespace IrregularVerbs.Domain.Common.Entities
{
    /// <summary>
    /// Entidad de tipo agregado de DDD donde no sabemos como se va a llamar la clave principal.
    /// Esta interfaz sirve solo de marcado para diferenciar Entidades, Agregados, Calve Valor...
    /// </summary>
    /// <typeparam name="T">Tipo de datos de la clave princpal</typeparam>
    public interface IAggregateRootClaveManual<T> : IEntityClaveManual<T>
    {
    }
}
