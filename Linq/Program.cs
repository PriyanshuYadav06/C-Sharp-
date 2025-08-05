using System;
using System.Collections.Generic;
using System.Linq;  // Required for LINQ
class Program
{
    static void Main()
    {
        List<int> scores =
        [3, 45, 100, 97, 92, 81, 60];
        var ScoresGreaterThanEighty =
        from score in scores
        where score > 80
        orderby score descending
        select score;
        Console.WriteLine("Scores greater than 80:");
        foreach (var item in ScoresGreaterThanEighty)
        {
            Console.Write(item + " ");
        }

    }
}
