using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("While Loop");
        int i = 1;
        while (i <= 10)
        {
            if (i == 7) break;
            if (i == 5)
            {
                i++;
                continue;
            }
            Console.WriteLine(i);
            i++;
        }

        Console.WriteLine("Do-While Loop");
        int j = 1;
        do
        {
            Console.WriteLine($"{j}:Priyanshu Yadav");
            j++;
        } while (j <= 20);
        Console.WriteLine("For Loop");
        for (int k = 1; k <= 10; k++)
        {
            Console.WriteLine($"{13}*{k}={13 * k}");
        }

        // MINI-TASK
        Console.Write("Enter number:");
        int n = Convert.ToInt32(Console.ReadLine());
        int sum = 0;
        int product = 1;
        for (int l = 1; l <= n; l++)
        {
            if (l % 2 == 0)
            {
                sum += l;
            }
            else
            {
                product *= l;
            }

        }
        Console.WriteLine($"even sum:{sum}");
        Console.WriteLine($"odd product:{product}");
        // Nexted Loop->print the below pattern
        // 1
        // 1 2
        // 1 2 3
        // 1 2 3 4
        // 1 2 3 4 5
        for (int k = 0; k <= 5; k++)
        {
            for (int l = 1; l < k + 1; l++)
            {
                Console.Write(l);
            }
            Console.WriteLine();

        }

    }
}
