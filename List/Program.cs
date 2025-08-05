using System;
using System.Collections.Generic;

class Program
{
    static void DisplayList(List<int> x)
    {
        for (int i = 0; i < x.Count; i++)
        {
            Console.Write(x[i] + " ");
        }
        Console.WriteLine();
    }
    static void Main()
    {
        List<int> numbers = new List<int>();
        numbers.Add(10);
        numbers.Add(20);
        numbers.Add(30);
        DisplayList(numbers);
        numbers.Insert(3, 40);
        DisplayList(numbers);
        // there is no pop method in list but what we hahve is list.RemoveAt(list.Count - 1)
        numbers.RemoveAt(numbers.Count - 1);
        DisplayList(numbers);

    }
}
