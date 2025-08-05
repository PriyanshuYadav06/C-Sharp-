using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
class Program
{
    static void SayHello(string name = "Lisa Yadav")
    {
        Console.WriteLine($"Hello {name}");
    }
    static void PrintTable(int num)
    {
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"{num}*{i}={num * i}");
        }
    }
    static double Power(int num, int exp)
    {
        return Math.Pow(num, exp);
    }
    static bool IsEven(int num)
    {
        return num % 2 == 0;
    }
    static void Display(int[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();
    }
    // Function-Overloading
    static int Add(int x, int y)
    {
        return x + y;
    }
    static int Add(int x, int y, int z)
    {
        return x + y + z;
    }
    // Returning Multiple Values Using Out
    static void Calculate(double num1, double num2, out double sum, out double sub, out double mul, out double div, out double mod)
    {
        sum = num1 + num2;
        sub = num1 - num2;
        mul = num1 * num2;
        if (num2 != 0)
        {
            div = num1 / num2;
        }
        else
        {
            div = -1;
        }
        mod = num1 % num2;
    }
    // Passing by reference
    static void Swap(ref int x, ref int y)
    {
        int temp = x;
        x = y;
        y = temp;
    }
    static double CalculateAverage(params double[] numbers)
    {
        double avg = 0;
        int n = numbers.Length;
        for (int i = 0; i < n; i++)
        {
            avg += numbers[i];
        }
        return avg / Convert.ToDouble(n);
    }
    static void Main(string[] args)
    {

        SayHello();
        PrintTable(25);
        Console.WriteLine(Power(25, 2));
        Console.WriteLine(IsEven(3));
        int[] arr = { 10, 20, 30, 40, 50, 60, 70, 80 };
        Display(arr);
        Console.WriteLine(Add(10, 20));
        Console.WriteLine(Add(10, 2, 3));
        double sum, sub, mul, div, mod;
        Calculate(10, 20, out sum, out sub, out mul, out div, out mod);
        Console.WriteLine(
            $"sum:{sum}"
        );
        Console.WriteLine(
            $"sub:{sub}"
        );
        Console.WriteLine(
            $"mul:{mul}"
        );
        Console.WriteLine(
            $"div:{div}"
        );
        Console.WriteLine(
            $"mod:{mod}"
        );
        int x = 100;
        int y = 200;
        Console.WriteLine("before swap value of x And y");
        Console.WriteLine($"x:{x}");
        Console.WriteLine($"y:{y}");
        Swap(ref x, ref y);
        Console.WriteLine("After swap value of x And y");
        Console.WriteLine($"x:{x}");
        Console.WriteLine($"y:{y}");
        Console.WriteLine(CalculateAverage(10, 20, 30, 40));
        Console.WriteLine(
        CalculateAverage(50, 50));
        Console.WriteLine(
        CalculateAverage(1, 5, 4));
    }
}
