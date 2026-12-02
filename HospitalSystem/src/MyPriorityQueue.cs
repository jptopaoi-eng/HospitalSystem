#nullable disable
using System;

namespace HospitalSystem
{
    public class MyPriorityQueue<T>
    {
        
        private class PriorityNode
        {
            public T Item { get; set; }
            public int Priority { get; set; }

            public PriorityNode(T item, int priority)
            {
                Item = item;
                Priority = priority;
            }
        }

        private PriorityNode[] _heap;
        private const int DefaultCapacity = 10;
        public int Count { get; private set; }

        public MyPriorityQueue(int initialCapacity = DefaultCapacity)
        {
            if (initialCapacity <= 0)
            {
                initialCapacity = DefaultCapacity;
            }
            _heap = new PriorityNode[initialCapacity];
            Count = 0;
        }

        public bool IsEmpty()
        {
            return Count == 0;
        }

        
        public void Enqueue(T item, int priority)
        {
            if (Count == _heap.Length)
            {
                Resize(_heap.Length * 2);
            }

            _heap[Count] = new PriorityNode(item, priority);
            SiftUp(Count);
            Count++;
        }

        
        public T Dequeue()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("Priority Queue Underflow: Triage queue is empty.");
            }

            T rootItem = _heap[0].Item;
            Count--;
            _heap[0] = _heap[Count];
            _heap[Count] = null; 

            if (Count > 0)
            {
                SiftDown(0);
            }

            return rootItem;
        }

        
        public T Peek()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("Priority Queue is empty.");
            }

            return _heap[0].Item;
        }

        
        private void SiftUp(int index)
        {
            while (index > 0)
            {
                int parentIndex = (index - 1) / 2;

                
                if (_heap[index].Priority >= _heap[parentIndex].Priority)
                {
                    break;
                }

                Swap(index, parentIndex);
                index = parentIndex;
            }
        }

        
        private void SiftDown(int index)
        {
            while (index * 2 + 1 < Count)
            {
                int leftChild = index * 2 + 1;
                int rightChild = index * 2 + 2;
                int smallest = leftChild;

                
                if (rightChild < Count && _heap[rightChild].Priority < _heap[leftChild].Priority)
                {
                    smallest = rightChild;
                }

                
                if (_heap[index].Priority <= _heap[smallest].Priority)
                {
                    break;
                }

                Swap(index, smallest);
                index = smallest;
            }
        }

        private void Swap(int i, int j)
        {
            PriorityNode temp = _heap[i];
            _heap[i] = _heap[j];
            _heap[j] = temp;
        }

        private void Resize(int newCapacity)
        {
            PriorityNode[] newHeap = new PriorityNode[newCapacity];
            Array.Copy(_heap, newHeap, Count);
            _heap = newHeap;
        }
    }
}
