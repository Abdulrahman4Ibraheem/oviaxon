
namespace OVIAXON.Infrastructure.Services.OrderingItems
{

    public sealed class SortOrderCollection<TItem, TKey> where TItem : class,
            IOrderedItem<TKey> where TKey : notnull
    {

        private readonly Dictionary<TKey, TItem> _byID = new();
        private readonly List<TItem> _ordered = new();

        public const decimal DefaultStart = 1000m;
        public const decimal DefaultStep = 1000m;
        public const int DecimalPlaces = 6;

        public int Count => _ordered.Count;
        public IReadOnlyList<TItem> Items => _ordered;

        public bool Contains(TKey id) => _byID.ContainsKey(id);

        public TItem? Get(TKey id)
            => _byID.TryGetValue(id, out var item) ? item : null;

        public void AddLast(TItem item)
        {
            ValidateNewItem(item);

            decimal sortOrder = _ordered.Count == 0
                ? DefaultStart
                : Round(_ordered[^1].SortOrder + DefaultStep);

            item.SortOrder = sortOrder;
            InsertSorted(item);
        }

        public void AddFirst(TItem item)
        {
            ValidateNewItem(item);

            decimal sortOrder = _ordered.Count == 0
                ? DefaultStart
                : Round(_ordered[0].SortOrder - DefaultStep);

            item.SortOrder = sortOrder;
            InsertSorted(item);
        }

        public void InsertBefore(TKey referenceId, TItem item)
        {
            ValidateNewItem(item);

            var reference = Require(referenceId);
            int refIndex = _ordered.IndexOf(reference);

            if (refIndex == 0)
            {
                item.SortOrder = Round(reference.SortOrder - DefaultStep);
            }
            else
            {
                var left = _ordered[refIndex - 1];
                item.SortOrder = GetBetween(left, reference);
            }

            InsertSorted(item);
        }

        public void InsertAfter(TKey referenceId, TItem item)
        {
            ValidateNewItem(item);

            var reference = Require(referenceId);
            int refIndex = _ordered.IndexOf(reference);

            if (refIndex == _ordered.Count - 1)
            {
                item.SortOrder = Round(reference.SortOrder + DefaultStep);
            }
            else
            {
                var right = _ordered[refIndex + 1];
                item.SortOrder = GetBetween(reference, right);
            }

            InsertSorted(item);
        }

        public void MoveBefore(TKey movingId, TKey referenceId)
        {
            if (EqualityComparer<TKey>.Default.Equals(movingId, referenceId))
                return;

            var moving = Require(movingId);
            var reference = Require(referenceId);

            RemoveInternal(moving);

            int refIndex = _ordered.IndexOf(reference);

            if (refIndex == 0)
            {
                moving.SortOrder = Round(reference.SortOrder - DefaultStep);
            }
            else
            {
                var left = _ordered[refIndex - 1];
                moving.SortOrder = GetBetween(left, reference);
            }

            InsertSorted(moving);
        }

        public void MoveAfter(TKey movingId, TKey referenceId)
        {
            if (EqualityComparer<TKey>.Default.Equals(movingId, referenceId))
                return;

            var moving = Require(movingId);
            var reference = Require(referenceId);

            RemoveInternal(moving);

            int refIndex = _ordered.IndexOf(reference);

            if (refIndex == _ordered.Count - 1)
            {
                moving.SortOrder = Round(reference.SortOrder + DefaultStep);
            }
            else
            {
                var right = _ordered[refIndex + 1];
                moving.SortOrder = GetBetween(reference, right);
            }

            InsertSorted(moving);
        }

        public bool Remove(TKey id)
        {
            if (!_byID.TryGetValue(id, out var item))
                return false;

            RemoveInternal(item);
            return true;
        }

        public void RenumberSortOrders(decimal start = DefaultStart, decimal step = DefaultStep)
        {
            _ordered.Sort((a, b) => a.SortOrder.CompareTo(b.SortOrder));

            decimal current = start;
            for (int i = 0; i < _ordered.Count; i++)
            {
                _ordered[i].SortOrder = Round(current);
                current += step;
            }
        }

        public IReadOnlyList<TItem> ToOrderedList()
            => _ordered.ToList();

        private void ValidateNewItem(TItem item)
        {
            if (item is null)
                throw new ArgumentNullException(nameof(item));

            if (_byID.ContainsKey(item.ID))
                throw new InvalidOperationException($"Item with ID '{item.ID}' already exists.");
        }

        private TItem Require(TKey id)
        {
            if (!_byID.TryGetValue(id, out var item))
                throw new KeyNotFoundException($"Item with ID '{id}' was not found.");

            return item;
        }

        private void InsertSorted(TItem item)
        {
            _byID.Add(item.ID, item);

            int index = FindInsertIndex(item.SortOrder);
            _ordered.Insert(index, item);
        }

        private void RemoveInternal(TItem item)
        {
            _byID.Remove(item.ID);
            _ordered.Remove(item);
        }

        private int FindInsertIndex(decimal sortOrder)
        {
            int low = 0;
            int high = _ordered.Count;

            while (low < high)
            {
                int mid = low + ((high - low) / 2);
                decimal midValue = _ordered[mid].SortOrder;

                if (midValue < sortOrder)
                    low = mid + 1;
                else
                    high = mid;
            }

            return low;
        }

        private decimal GetBetween(TItem left, TItem right)
        {
            if (left.SortOrder >= right.SortOrder)
                throw new InvalidOperationException("Invalid order: left must be smaller than right.");

            decimal mid = Round((left.SortOrder + right.SortOrder) / 2m);

            if (mid <= left.SortOrder || mid >= right.SortOrder)
            {
                RenumberSortOrders();

                // بعد إعادة الترقيم، نفس الكائنات صار لها SortOrder جديد
                decimal newMid = Round((left.SortOrder + right.SortOrder) / 2m);

                if (newMid <= left.SortOrder || newMid >= right.SortOrder)
                    throw new InvalidOperationException("No room between orders even after normalization.");

                return newMid;
            }

            return mid;
        }

        private static decimal Round(decimal value)
            => decimal.Round(value, DecimalPlaces, MidpointRounding.AwayFromZero);

    }


}
