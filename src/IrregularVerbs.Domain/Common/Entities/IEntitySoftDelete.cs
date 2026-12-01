

namespace IrregularVerbs.Domain.Common.Entities
{
    public interface IEntitySoftDelete<TKey> : IEntity<TKey>
    {
        DateTime? DeletedOn { get; set; }
        string DeletedBy { get; set; }
    }

}
