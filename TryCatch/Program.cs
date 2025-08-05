using System;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
class Program
{
    static void Main(string[] args)
    {
        Console.Write("enter a num1:");
        int num1 = Convert.ToInt32(Console.ReadLine());
        Console.Write("enter a num2:");
        int num2 = Convert.ToInt32(Console.ReadLine());
        try
        {
            int result = num1 / num2;
            Console.WriteLine(result);
        }
        catch (Exception e)
        {
            Console.Write(e.Message);
        }
        finally
        {
            Console.Write("Always Runs....");
        }

    }
}
