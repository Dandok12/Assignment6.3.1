using System;
using System.Collections;
using System.Collections.Generic;

namespace CallQueueDemo
{
    
    
    public class Caller  //"caller" class 
    {
        public string Name { get; }
        public string Phone { get; }

        public Caller(string name, string phone)
        {
            Name = name;
            Phone = phone;
        }

        public override string ToString() => $"{Name} ({Phone})";
    }

    //Singly linked node
    internal class Node<T>
    {
        public T Value;
        public Node<T> Next;  //point to next node
        public Node(T value) { Value = value; Next = null; } //mmext to null
    }

    //Queue
    public class LinkedQueue<T>
    {
        private Node<T> _head; //front 
        private Node<T> _tail; //back 
        private int _count;

        public int Count => _count;
        public bool IsEmpty => _count == 0;

        public void Enqueue(T item)
        {
            var n = new Node<T>(item);
            if (_tail == null)
            {
                //head and tail both become n
                _head = n;
                _tail = n;
            }
            else
            {
                _tail.Next = n;
                _tail = n;
            }
            _count++;
        }

        public T Dequeue()
        {
            if (_head == null) throw new InvalidOperationException("Queue is empty.");

            var value = _head.Value;
            _head = _head.Next;
            if (_head == null) _tail = null; //empty
            _count--;
            return value;
        }

        public T Peek()
        {
            if (_head == null) throw new InvalidOperationException("Queue is empty.");
            return _head.Value;
        }

        //traversal
        public void Traverse(Action<T> visit)
        {
            var cur = _head;
            while (cur != null)
            {
                visit(cur.Value);
                cur = cur.Next;
            }
        }
    }

    class Program
    {
        static void Main()
        {
            var callQueue = new LinkedQueue<Caller>();

            //Enqueue callers
            callQueue.Enqueue(new Caller("Dan C", "111-1111"));
            callQueue.Enqueue(new Caller("Dan Ch", "000-0000"));
            callQueue.Enqueue(new Caller("Brian C", "152-1534"));
            callQueue.Enqueue(new Caller("Diego C", "123-1234"));

            Console.WriteLine("=== Current Call Queue===");
            callQueue.Traverse(caller => Console.WriteLine(caller));

            Console.WriteLine();
            Console.WriteLine($"Next to serve (peek): {callQueue.Peek()}");
            Console.WriteLine();

            Console.WriteLine("Serving Callers");
            while (!callQueue.IsEmpty)
            {
                var served = callQueue.Dequeue();
                Console.WriteLine($"Served: {served}  |  Remaining: {callQueue.Count}");
            }

           
        }
    }
}