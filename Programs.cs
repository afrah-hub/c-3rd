using System;

class Animal
{
    public string name;
    public int age;

    public void speak()
    {
        Console.WriteLine($"Name: {name}, Age: {age}");
    }
}

class Dog : Animal
{
    public string breed;
}

class Cat : Animal
{
    public void meow()
    {
        Console.WriteLine("Meow!");
    }
}

class Program
{
    static void Main()
    {
        Dog dog = new Dog();
        dog.name = "Buddy";
        dog.age = 3;
        dog.breed = "Golden Retriever";

        Cat cat = new Cat();
        cat.name = "Whiskers";
        cat.age = 2;

        dog.speak();
        cat.speak();
        cat.meow();
    }
}
