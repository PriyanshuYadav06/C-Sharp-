using System;
using System.Collections.Generic;
class Program
{
    static void Main()
    {
        // syntax
        Dictionary<string, int> studentMarks = new Dictionary<string, int>();

        // Adding key-value pairs
        studentMarks["Priyanshu"] = 90;
        studentMarks["Aman"] = 85;
        studentMarks["Daya"] = 95;

        // Accessing values by key
        Console.WriteLine(studentMarks["Priyanshu"]); // 90

        // Check if a key exists
        if (studentMarks.ContainsKey("Aman"))
        {
            Console.WriteLine("Aman's marks: " + studentMarks["Aman"]);
        }

        // Loop through Dictionary
        foreach (var pair in studentMarks)
        {
            Console.WriteLine($"{pair.Key} got {pair.Value} marks.");
        }

        // Remove a key
        studentMarks.Remove("Aman");

        // Count of items
        Console.WriteLine("Total Students: " + studentMarks.Count);
    }
}
