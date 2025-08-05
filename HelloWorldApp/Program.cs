using System;
class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter your name:");
        string name = Console.ReadLine();
        Console.Write("Enter your age:");
        int age = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter your weight:");
        double weight = Convert.ToDouble(Console.ReadLine());
        Console.Write("Are Student atre not(answer in true /false):");
        Boolean isStudent = Convert.ToBoolean(Console.ReadLine());
        Console.Write("Enter your fav char:");
        char favChar = Convert.ToChar(Console.ReadLine());
        //  string interpolation ---->>> $"Text with {variable}"
        Console.WriteLine();
        Console.Write($"user name is {name}; user age is {age}; user weight is {weight}; user is student:{isStudent}; user fav char is:{favChar}");
    }
}
