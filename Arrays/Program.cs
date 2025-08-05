using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Learning Arrays");
        // Declare and intialize together
        string[] names = { "Priyanshu", "Ravi", "Aman" };
        char[] vowels = { 'a', 'e', 'i', 'o', 'u' };
        bool[] flags = { true, false, true };


        int[] arr = { 1, 2, 3, 4, 5 };
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();
        // Declare Arrays Without values 
        int[] numbers = new int[10];
        Console.WriteLine("Taking inputs from users....");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write($"numbers[{i}]:");
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }
        Console.WriteLine("Displaying the value of numbers....");
        int sum = 0;
        int maxi = int.MinValue;
        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] >= maxi) maxi = numbers[i];
            sum += numbers[i];
            Console.WriteLine($"numbers[{i}]:{numbers[i]}");
        }
        Console.WriteLine($"The sum of element:{sum}");
        Console.WriteLine($"The maximum element:{maxi}");
        Console.Write("Printing only even numbers from array:");
        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] % 2 == 0) Console.Write($"{numbers[i]} ");
        }
    }
}
