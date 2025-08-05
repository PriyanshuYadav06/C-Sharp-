using System;
using System.Collections.Generic;
class Program
{
    static void DisplayQueue(Queue<string> q)
    {
        foreach (string item in q)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();
    }
    static void Main()
    {
        Queue<string> q = new Queue<string>();

        // Add elements to the queue
        q.Enqueue("A");
        q.Enqueue("B");
        q.Enqueue("C");
        q.Enqueue("D");

        Console.WriteLine("Initial Queue:");
        DisplayQueue(q);  // Output: A B C D

        // Peek returns front element without removing
        Console.WriteLine("Front item: " + q.Peek());  // Output: A

        // Remove one item from front
        q.Dequeue(); // Removes "A"

        Console.WriteLine("Queue after one Dequeue:");
        DisplayQueue(q);  // Output: B C D

        // Count
        Console.WriteLine("Total Items: " + q.Count); // Output: 3
    }
}
