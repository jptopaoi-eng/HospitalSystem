#nullable disable
using System;

namespace HospitalSystem
{
    public class MySet<T>
    {
        private MyMap<T, bool> _map;

        public int Count => _map.Count;

        public MySet()
        {
            _map = new MyMap<T, bool>();
        }

        public bool Add(T item)
        {
            if (_map.ContainsKey(item))
            {
                return false;
            }

            _map.Put(item, true);
            return true;
        }

        public bool Contains(T item)
        {
            return _map.ContainsKey(item);
        }

        public bool Remove(T item)
        {
            return _map.Remove(item);
        }

        public bool IsEmpty()
        {
            return Count == 0;
        }

        public T[] ToArray()
        {
            return _map.GetKeys();
        }

        public MySet<T> Union(MySet<T> otherSet)
        {
            if (otherSet == null) throw new ArgumentNullException(nameof(otherSet));

            MySet<T> result = new MySet<T>();

            foreach (T item in this.ToArray())
            {
                result.Add(item);
            }

            foreach (T item in otherSet.ToArray())
            {
                result.Add(item);
            }

            return result;
        }
        public MySet<T> Intersection(MySet<T> otherSet)
        {
            if (otherSet == null) throw new ArgumentNullException(nameof(otherSet));

            MySet<T> result = new MySet<T>();

            foreach (T item in this.ToArray())
            {
                if (otherSet.Contains(item))
                {
                    result.Add(item);
                }
            }

            return result;
        }

        public MySet<T> Difference(MySet<T> otherSet)
        {
            if (otherSet == null) throw new ArgumentNullException(nameof(otherSet));

            MySet<T> result = new MySet<T>();

            foreach (T item in this.ToArray())
            {
                if (!otherSet.Contains(item))
                {
                    result.Add(item);
                }
            }

            return result;
        }
    }
}
