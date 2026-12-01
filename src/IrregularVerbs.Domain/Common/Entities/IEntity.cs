

namespace IrregularVerbs.Domain.Common.Entities
{
    public interface IEntity<TKey> : IEntityClaveManual<TKey>
    {
        TKey Id { get; }
    }
}
