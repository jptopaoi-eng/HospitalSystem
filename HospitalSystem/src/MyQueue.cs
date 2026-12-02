
using System;

namespace HospitalSystem.src
{
    public class MyQueue<T>
    {
        
        private Node<T> front;
        private Node<T> rear;

        public int Count { get; private set; }

        public MyQueue()
        {
            front = null;
            rear = null;
            Count = 0;
        }
        
        public bool IsEmpty()
        {
            return front == null;
        }

        
        public void Enqueue(T item)
        {
            Node<T> newNode = new Node<T>(item);

            if (IsEmpty())
            {
                front = newNode;
                rear = newNode;
            }
            else
            {
                rear.Next = newNode;
                rear = newNode;
            }
            Count++;
        }

        public T Dequeue()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("Queue Underflow: The outpatient line is empty.");
            }

            T value = front.Data;
            front = front.Next;

            if (front == null)
            {
                rear = null;
            }

            Count--;
            return value;
        }

        public T Peek()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("Queue is empty: No patients in line to peek.");
            }

            return front.Data;
        }
    }
}
