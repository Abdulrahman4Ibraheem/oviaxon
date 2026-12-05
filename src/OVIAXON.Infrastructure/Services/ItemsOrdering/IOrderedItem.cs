
namespace OVIAXON.Infrastructure.Services.OrderingItems
{
    public interface IOrderedItem<TKey>
    {
        TKey ID { get; }
        decimal SortOrder { get; set; }
    }
}
