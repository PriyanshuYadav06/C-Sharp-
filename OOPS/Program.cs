using System;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
public class Person

{
    private string name;
    private int age;
    private static int count = 0;
    // DefaultConstructor

    public Person()
    {
        name = "unknown";
        age = 0;
        count++;
    }
    //ParameterizedConstructor
    public Person(string name, int age)
    {
        this.name = name;
        this.age = age;
        count++;
    }
    // Setter and Getter
    public string Name
    {
        get { return name; }
        set { if (value.Length > 0) { name = value; } }
    }
    public int Age
    {
        get { return age; }
        set { if (value > 0) { age = value; } }
    }
    public void SayHello()
    {
        Console.WriteLine($"Hello, my name is {name}, and I am {age} years old");
    }
    public bool IsAdult()
    {
        return age >= 18;
    }
    public static int TotalNumberOfPerson()
    {
        return count;
    }
}
public class Animal
{
    public string name;
    public Animal(string name)
    {
        this.name = name;
        Console.WriteLine($"Animal constructor called. Name: {name}");
    }
    public void Eat()
    {
        Console.WriteLine($"{name} is eating.");
    }
    public virtual void MakeSound()
    {
        Console.WriteLine("Animal makes a sound.");
    }

}
public class Dog : Animal
{
    public string breed;
    public Dog(string name, string breed) : base(name)
    {
        this.breed = breed;
        Console.WriteLine($"Dog constructor called. Breed: {breed}");
    }
    public void Bark()
    {
        Console.WriteLine($"{name} the {breed} barks.");
    }
    public override void MakeSound()
    {
        Console.WriteLine("Dog barks.");
    }

}
public class Cat : Animal
{
    public Cat(string name) : base(name)
    {


    }
    public override void MakeSound()
    {
        Console.WriteLine("Cat Meows.");
    }
}
class Program
{
    static void Main(string[] args)
    {
        // Person p1 = new Person();
        // p1.SayHello();
        // Person p2 = new Person("Priyanshu yadav", 22);
        // p2.SayHello();
        // Person p3 = new Person();
        // p3.Name = "Daya Shankar yadav";
        // p3.Age = 50;
        // Console.WriteLine(p3.Name);
        // Console.WriteLine(p3.Age);
        // Console.WriteLine(p3.IsAdult());
        // Console.WriteLine(Person.TotalNumberOfPerson());

        Dog d = new Dog("Bruno", "Labrador");
        d.Eat();
        d.Bark();
        d.MakeSound();
        Cat c = new Cat("Alexa");
        c.MakeSound();
    }

}
