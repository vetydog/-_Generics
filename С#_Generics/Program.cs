using System;
using System.Collections.Generic;
using System.Numerics;

namespace C__Generics
{
    internal class Program
    {

        // Task 1
        static T Max<T>(T a, T b, T c) where T : IComparable<T>
        {
            T max = a;

            if (b.CompareTo(max) > 0)
                max = b;

            if (c.CompareTo(max) > 0)
                max = c;

            return max;
        }



        // Task 2
        static T Min<T>(T a, T b, T c) where T : IComparable<T>
        {
            T min = a;

            if (b.CompareTo(min) < 0)
                min = b;

            if (c.CompareTo(min) < 0)
                min = c;

            return min;
        }



        // Task 3
        static T SearchSum<T>(T[] array) where T : INumber<T>
        {
            T sum = T.Zero;

            foreach (T item in array)
            {
                sum += item;
            }

            return sum;
        }



        // Task 4
        class Stack<T>
        {
            private List<T> list = new List<T>();

            public void Push(T value)
            {
                list.Add(value);
            }

            public T Pop()
            {
                if (list.Count == 0)
                    throw new InvalidOperationException();

                T value = list[list.Count - 1];

                list.RemoveAt(list.Count - 1);

                return value;
            }

            public T Peek()
            {
                if (list.Count == 0)
                    throw new InvalidOperationException();

                return list[list.Count - 1];
            }

            public int Count
            {
                get { return list.Count; }
            }
        }



        // Task 5
        class Queue<T>
        {
            private List<T> list = new List<T>();

            public void Enqueue(T value)
            {
                list.Add(value);
            }

            public T Dequeue()
            {
                if (list.Count == 0)
                    throw new InvalidOperationException();

                T value = list[0];

                list.RemoveAt(0);

                return value;
            }

            public T Peek()
            {
                if (list.Count == 0)
                    throw new InvalidOperationException();

                return list[0];
            }

            public int Count
            {
                get { return list.Count; }
            }
        }



        // Task 6
        static List<int> FilterByTwoCriteria(
     List<int> collection,
     int minValue,
     bool even)
        {
            List<int> result = new List<int>();

            foreach (int item in collection)
            {
                if (item > minValue && item % 2 == 0)
                {
                    result.Add(item);
                }
            }

            return result;
        }



        static void Main(string[] args)
        {

            Console.WriteLine(Max(5, 10, 3));

            Console.WriteLine(Min(5, 10, 3));


            int[] numbers = { 1, 2, 3, 4, 5 };

            Console.WriteLine(SearchSum(numbers));



            Stack<int> stack = new Stack<int>();

            stack.Push(10);
            stack.Push(20);
            stack.Push(30);

            Console.WriteLine(stack.Peek());
            Console.WriteLine(stack.Pop());
            Console.WriteLine(stack.Count);



            Queue<string> queue = new Queue<string>();

            queue.Enqueue("One");
            queue.Enqueue("Two");
            queue.Enqueue("Three");

            Console.WriteLine(queue.Peek());
            Console.WriteLine(queue.Dequeue());
            Console.WriteLine(queue.Count);



            List<int> nums = new List<int>()
            {
                1,2,3,4,5,6,7,8,9,10
            };



            List<int> result = FilterByTwoCriteria(
                nums,
                5,
                true
            );


            foreach (int item in result)
            {
                Console.WriteLine(item);
            }
        }
    }
}