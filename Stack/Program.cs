using System;
using System.Collections;
using System.Collections.Generic;
class Program
{
    static void DisplayStack(Stack<int> x)
    {
        int[] arr = x.ToArray();
        Array.Reverse(arr);
        foreach (var item in arr)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();
    }
    static void Main()
    {
        Stack<int> x = new Stack<int>();
        x.Push(10);
        x.Push(20);
        x.Push(30);
        x.Push(40);
        x.Push(50);
        DisplayStack(x);
        x.Pop();
        DisplayStack(x);
        Console.WriteLine(x.Count);
        Console.WriteLine(x.Contains(50));

    }
}
