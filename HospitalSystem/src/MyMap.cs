#nullable disable
using System;

namespace HospitalSystem
{
    public class MyMap<K, V>
    {
        private class Entry
        {
            public K Key { get; set; }
            public V Value { get; set; }
            public Entry Next { get; set; }

            public Entry(K key, V value)
            {
                Key = key;
                Value = value;
                Next = null;
            }
        }

        private Entry[] _buckets;
        private int _capacity;
        public int Count { get; private set; }

        public MyMap(int capacity = 16)
        {
            _capacity = capacity;
            _buckets = new Entry[_capacity];
            Count = 0;
        }


        private int GetBucketIndex(K key)
        {
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key), "Key cannot be null.");
            }


            int hash = key.GetHashCode() & 0x7FFFFFFF;
            return hash % _capacity;
        }

        public void Put(K key, V value)
        {
            int index = GetBucketIndex(key);
            Entry current = _buckets[index];

            while (current != null)
            {
                if (current.Key.Equals(key))
                {
                    current.Value = value; 
                    return;
                }
                current = current.Next;
            }

            Entry newEntry = new Entry(key, value);
            newEntry.Next = _buckets[index];
            _buckets[index] = newEntry;
            Count++;
        }


        public V Get(K key)
        {
            int index = GetBucketIndex(key);
            Entry current = _buckets[index];

            while (current != null)
            {
                if (current.Key.Equals(key))
                {
                    return current.Value;
                }
                current = current.Next;
            }

            throw new Exception($"Key '{key}' was not found in the map.");
        }


        public bool ContainsKey(K key)
        {
            int index = GetBucketIndex(key);
            Entry current = _buckets[index];

            while (current != null)
            {
                if (current.Key.Equals(key))
                {
                    return true;
                }
                current = current.Next;
            }

            return false;
        }


        public bool Remove(K key)
        {
            int index = GetBucketIndex(key);
            Entry current = _buckets[index];
            Entry previous = null;

            while (current != null)
            {
                if (current.Key.Equals(key))
                {
                    if (previous == null)
                    {

                        _buckets[index] = current.Next;
                    }
                    else
                    {

                        previous.Next = current.Next;
                    }

                    Count--;
                    return true;
                }

                previous = current;
                current = current.Next;
            }

            return false;


        }
        public K[] GetKeys()
        {
            K[] keys = new K[Count];
            int index = 0;

            for (int i = 0; i < _capacity; i++)
            {
                Entry current = _buckets[i];
                while (current != null)
                {
                    keys[index++] = current.Key;
                    current = current.Next;
                }
            }
            return keys;
        }
    }
}
