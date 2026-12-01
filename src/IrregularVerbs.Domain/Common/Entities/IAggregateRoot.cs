

namespace IrregularVerbs.Domain.Common.Entities
{
    public interface IAggregateRoot<T>: IEntity<T>, IAggregateRootClaveManual<T>
    {
    }
}
