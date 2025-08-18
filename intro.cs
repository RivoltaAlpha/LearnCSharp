using System;

class FirstProgram 
{
    static void Main(string[] args) 
    {
        Console.WriteLine("Hello World!");
    }
}
class DataTypes
{
    static void Main()
    {
        int age = 25;
        string name = "Tiffany";

        Console.WriteLine("Name:" + name);
        Console.WriteLine("Age:" + age);
    }
}

class ConditionalStatements
{
    static void Main(string[] args)
    {
        int number = 10;

        if (number > 5)
        {
            Console.WriteLine("Number is greater than 5");
        }
        else
        {
            Console.WriteLine("Number is 5 or less");
        }
    }
}

class CanYouVote
{
    static void Main()
    {
        Console.Write("Enter your age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        if (age >= 18)
            Console.WriteLine("You are eligible to vote!");
        else
            Console.WriteLine("Sorry, you must be 18+ to vote.");
    }
}

class ForLoop
{
    static void Main()
    {
        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine("Loop iteration: " + i);
        }
    }
}

class WritingFunctions
{
    static void Greetings(string name)
    {
        Console.WriteLine("Hello " + name + ", how are you doing??");
    }

    static void Main()
    {
        Greetings("Tiffany");
        Greetings("Mwaniki");
    }

}

// oop

class Car
{
    public string Brand;
    public void ShowCarBrand()
    {
        Console.WriteLine("Car Brand: " + Brand);
    }
}

class UseCar
{
    static void Main()
    {
        Car mycar = new Car();
        mycar.Brand = "Audi";
        mycar.ShowCarBrand();
    }
}