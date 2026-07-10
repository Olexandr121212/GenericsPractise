using System;
using System.Collections;
using System.Collections.Generic;

namespace GenericsPractise
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // =====================================
            // |              TASK 1               |
            // =====================================
            Console.WriteLine("Max(3, 7, 5): " + Max(3, 7, 5));

            // =====================================
            // |              TASK 2               |
            // =====================================
            Console.WriteLine("Min(3.2, 7.5, 5.1): " + Min(3.2, 7.5, 5.1));

            // =====================================
            // |              TASK 3               |
            // =====================================
            Console.WriteLine("Sum(1, 2, 3, 4, 5): " + Sum(new int[] { 1, 2, 3, 4, 5 }));

            // =====================================
            // |              TASK 6               |
            // =====================================
            var numbers = new List<int> { 1, 2, 4, 6, 8, 9, 10 };
            var filteredNumbers = FilterByTwoCriteria(numbers, x => x % 2 == 0, x => x > 5);

            Console.WriteLine("Numbers > 5 and even:");
            foreach (var n in filteredNumbers) Console.WriteLine(n);
        }

        static T Max<T>(T a, T b, T c) where T : IComparable<T>
        {
            if (a.CompareTo(b) > 0 && a.CompareTo(c) > 0)
                return a;
            else if (b.CompareTo(a) > 0 && b.CompareTo(c) > 0)
                return b;
            else
                return c;
        }

        static T Min<T>(T a, T b, T c) where T : IComparable<T>
        {
            if (a.CompareTo(b) < 0 && a.CompareTo(c) < 0)
                return a;
            else if (b.CompareTo(a) < 0 && b.CompareTo(c) < 0)
                return b;
            else
                return c;
        }

        static T Sum<T>(T[] array) where T : struct
        {
            dynamic sum = default(T);
            foreach (var item in array)
                sum += (dynamic)item;
            return sum;
        }

        static IEnumerable<T> FilterByTwoCriteria<T>(IEnumerable<T> collection, Func<T, bool> predicate1, Func<T, bool> predicate2)
        {
            foreach (var item in collection)
            {
                if (predicate1(item) && predicate2(item))
                    yield return item;
            }
        }
    }
}
