
namespace OVIAXON.Infrastructure.Common.Helpers
{
    public class MyEnumeratorDictionary<TKey, TValue> : IDictionary<TKey, TValue> where TKey : notnull
    {

        Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>();
        List<TKey> indexList = new List<TKey>();

        // ========================================= //

        public MyEnumeratorDictionary()
        {
            dictionary = new Dictionary<TKey, TValue>();
        }

        public ICollection<TKey> Keys => dictionary.Keys;
        public ICollection<TValue> Values => dictionary.Values;


        public bool IsReadOnly { get { return false; } }


        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {

            foreach (var key in indexList)
            {
                yield return new KeyValuePair<TKey, TValue>(key, dictionary[key]);
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        { return GetEnumerator(); }

        //==========================

        //REMOVE
        public bool Remove(TKey key)
        {
            indexList.Remove(key);
            return dictionary.Remove(key);
        }

        public bool Remove(KeyValuePair<TKey, TValue> keyValuePair)
        {

            if (dictionary.TryGetValue(keyValuePair.Key, out var value) &&
EqualityComparer<TValue>.Default.Equals(value, keyValuePair.Value))
            {
                indexList.Remove(keyValuePair.Key);
                dictionary.Remove(keyValuePair.Key);
                return true;
            }

            return false;
        }

        //ADD

        public void Add(TKey key, TValue value)
        {
            dictionary.Add(key, value);
            indexList.Add(key);
        }
        public void Add(KeyValuePair<TKey, TValue> keyValuePair)
        {
            dictionary.Add(keyValuePair.Key, keyValuePair.Value);
            indexList.Add(keyValuePair.Key);
        }


        //COUNT
        public int Count => dictionary.Count;

        //CLEAR
        public void Clear()
        {
            dictionary?.Clear();
            indexList?.Clear();
        }

        //CONTAINS
        public bool ContainsKey(TKey key)
        {
            return dictionary.ContainsKey(key);
        }
        public bool Contains(KeyValuePair<TKey, TValue> keyValuePair)
        {
            if (dictionary.Contains(keyValuePair) &&
EqualityComparer<TValue>.Default.Equals(
dictionary[keyValuePair.Key], keyValuePair.Value))
            { return true; }

            return false;
        }

        //COPY TO
        public void CopyTo(KeyValuePair<TKey, TValue>[] keyValuePairArray, int index)
        {
            foreach (TKey key in indexList)
            {
                keyValuePairArray[index++] = new KeyValuePair<TKey, TValue>(key, dictionary[key]);
            }
        }

        
        public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
        {
            return dictionary.TryGetValue(key, out value);
        }

        public TValue this[TKey key]
        {
            get { return dictionary[key]; }

            set
            {
                if (!dictionary.ContainsKey(key))
                    indexList.Add(key);

                dictionary[key] = value;
            }

        }

        public TValue this[int index]
        {

            get
            {
                if (index < 0 || index >= indexList.Count)
                    throw new IndexOutOfRangeException();

                return dictionary[indexList[index]];
            }
            set
            {
                if (index < 0 || index >= indexList.Count)
                    throw new IndexOutOfRangeException();

                dictionary[indexList[index]] = value;
            }

        }

        // DatabaseHelpers

        public TKey GetKey(int index)
        {
            return indexList[index];
        }

        public void RemoveAt(int index)
        {
            TKey key = indexList[index];
            indexList.RemoveAt(index);
            dictionary.Remove(key);
        }

        public void Insert(int index, TKey key, TValue value)
        {

            dictionary.Add(key, value);
            indexList.Insert(index, key);
        }

        public static bool Equal<T>(T a, T b)
        {
            return EqualityComparer<T>.Default.Equals(a, b);
        }


       


        

    }

}
