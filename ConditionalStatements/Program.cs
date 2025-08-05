using System;
class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter a number:");
        int num = Convert.ToInt32(Console.ReadLine());
        if (num > 0)
        {
            Console.WriteLine($"{num} is greater than {0}");
        }
        else if (num < 0)
        {
            Console.WriteLine($"{num} is less than {0}");

        }
        else
        {
            Console.WriteLine($"{num} is equal {0}");
        }
        // Checking even or odd
        if (num % 2 == 0)
        {
            Console.WriteLine($"{num} is even");
        }
        else
        {
            Console.WriteLine($"{num} is Odd");
        }
        // Switch Statemnet
        Console.Write("Enter a Day(1-7):");
        int day = Convert.ToInt32(Console.ReadLine());
        switch (day)
        {
            case 1:
                Console.Write("Sunday");
                break;
            case 2:
                Console.Write("Monday");
                break;
            case 3:
                Console.Write("Tuesday");
                break;
            case 4:
                Console.Write("Wednesday");
                break;
            case 5:
                Console.Write("Thursday");
                break;
            case 6:
                Console.Write("Friday");
                break;
            case 7:
                Console.Write("Saturday");
                break;
            default:
                Console.Write("Invalid Number");
                break;
        }
    }
}
