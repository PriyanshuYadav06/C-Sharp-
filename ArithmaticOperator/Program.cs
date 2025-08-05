using System;
class Program
{
    static void Main(string[] args)
    {
        int x = 10;
        int y = 3;
        Console.WriteLine($"x+y={x + y}");
        Console.WriteLine($"x-y={x - y}");
        Console.WriteLine($"x*y={x * y}");
        Console.WriteLine($"x/y={x / y}");
        Console.WriteLine($"x%y={x % y}");
        Console.WriteLine($"x>y:{x > y}");
        Console.WriteLine($"x>y:{!(x > y)}");
        Console.WriteLine($"x>5 && y<5:{x > 5 && y < 5}");
        Console.WriteLine($"x>5 || y>5:{x > 5 || y > 5}");  
        // MINI-TASk
        Console.Write("Enter num1:");
        int num1 = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter num2:");
        int num2 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($"The Sum:{num1 + num2}");
        Console.WriteLine($"The Sub:{num1 - num2}");
        Console.WriteLine($"The Mul:{num1 * num2}");
        Console.WriteLine($"The Div:{num1 / num2}");
        Console.WriteLine($"The Mod:{num1 % num2}");
        Console.WriteLine($"num1>num2:{num1 > num2}");
        Console.WriteLine($"num1<num2:{num1 < num2}");
        Console.WriteLine($"num1==num2:{num1 == num2}");
        Console.WriteLine($"atleast one number is even:{num1 % 2 == 0 || num2 % 2 == 0}");
        Console.WriteLine($"Whether both number are greater than 0:{num1 > 0 && num2 > 0}");
    }
}
