using System;
using System.Collections.Generic;
using System.Linq;

class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string City { get; set; }
}

class Program
{
    static void Main()
    {        List<Person> people = new List<Person>()
        {
            new Person { Name = "Afrah", Age = 26, City = "Kochi" },
            new Person { Name = "Rifa", Age = 30, City = "Kochi" },
            new Person { Name = "Anu", Age = 22, City = "Trivandrum" },
            new Person { Name = "fathima", Age = 35, City = "Kochi" },
            new Person { Name = "Meera", Age = 24, City = "Calicut" }
        };

        var result = people
            .Where(p => p.Age > 25 && p.City == "Kochi")
            .Select(p => new
            {
                p.Name,
                p.Age
            });

        Console.WriteLine("People above 25 years old living in Kochi:\n");

        foreach (var person in result)
        {
            Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");
        }
    }
}
