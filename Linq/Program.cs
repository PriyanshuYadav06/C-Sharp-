using System;
using System.Collections.Generic;
using System.Linq;  // Required for LINQ
class Person
{
    public string Name;
    public int Age;
}
class Program
{
    static void Display<T>(string str, IEnumerable<T> x)
    {
        Console.WriteLine(str);
        foreach (var item in x)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();
    }
    static void Main()
    {
        List<int> scores =
        [3, 45, 100, 97, 92, 81, 60];
        var ScoresGreaterThanEighty =
        from score in scores
        where score > 80
        orderby score descending
        select score;
        Display("Scores greater than 80:", ScoresGreaterThanEighty);
        List<int> numbers = [5, 8, 2, 7, 1, 9, 6];
        var evenNum = from n in numbers
                      where n % 2 == 0
                      select n;
        Display("Even Numbers are:", evenNum);
        var oddNum = from n in numbers where n % 2 != 0 select n;
        Display("Odd Numbers are:", oddNum);
        var sortingByDesc = from n in numbers orderby n descending select n;
        Display("Sorted by Desc:", sortingByDesc);
        var sortedByAesc = from n in numbers orderby n ascending select n;
        Display("Sorted by Aesc:", sortedByAesc);
        var evenNumButAesc = from n in numbers where n % 2 == 0 orderby n ascending select n;
        Display("Sorted by Aesc even Number:", evenNumButAesc);
        List<Person> people = new List<Person>{
            new Person { Name = "Priyanshu", Age = 22 },
            new Person { Name = "Lisa", Age = 18 },
            new Person { Name = "Daya", Age = 50 },
            new Person { Name = "Anjali", Age = 22 },
            new Person { Name = "Mohan", Age = 50 }
        };
        var names = from p in people select p.Name;
        Display("Names:", names);
        var ages = from p in people select p.Age;
        Display("Ages:", ages);
        var adults = from p in people where p.Age > 20 select p.Name;
        Display("Adults:", adults);
        var sortedPeop = from n in people orderby n.Age descending select n.Name;
        Display("SortedPeop:", sortedPeop);
        var summary = from p in people select new { p.Name, p.Age };
        Display("Summary:", summary);
        var groupedByAge = from p in people group p by p.Age into ageGroup select ageGroup;
        Display("GROUP AGED:", groupedByAge);



        foreach (var group in groupedByAge)
        {
            Console.WriteLine($"Age:{group.Key}");
            foreach (var person in group)
            {
                Console.WriteLine($"-{person.Name}");
            }

        }


    }
}
